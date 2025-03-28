using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace CtCopyTool
{
    /// <summary>
    /// App.xaml の相互作用ロジック
    /// </summary>
    public partial class App : Application
    {
        public const string AppTitle = @"センターTen20" + KEY_REPLACE_CTYEAR + @"コピーツール";  // アプリケーションタイトル
        public const string KEY_REPLACE_CTYEAR = @"$$CTYEAR$$";     // 年度置換キーワード
        public const int SearchYearBegin = 0;                       // 削除or移動対象となる年度データの検索範囲（開始年 - 2000）
        public const int SearchYearEnd = 25;                        // 削除or移動対象となる年度データの検索範囲（終了年 - 2000）
        public static string sAppTitle = @"";                       // アプリケーションタイトル
        public static bool bIsUpdate = false;                       // 版別フラグ（true；追加版，false；完全版）
        public static bool bIsAdminE = false;                       // 認証済フラグ：英語
        public static bool bIsAdminJ = false;                       // 認証済フラグ：国語
        public static bool bIsAdminM = false;                       // 認証済フラグ：数学
        public static bool bIsAdminY = false;                       // 認証済フラグ：理科（2006年度以前）
        public static bool bIsAdminZ = false;                       // 認証済フラグ：社会（2006年度以前）
        public static bool bIsAdminY1 = false;                      // 認証済フラグ：認証済フラグ：理科(1)
        public static bool bIsAdminY2 = false;                      // 認証済フラグ：認証済フラグ：理科(2)
        public static bool bIsAdminZ1 = false;                      // 認証済フラグ：社会(1)
        public static bool bIsAdminZ2 = false;                      // 認証済フラグ：社会(2)
        public static string sCDVolume = @"";                       // センターTenDVD-ROMのボリュームラベル
        public static string sDrive = @"";                          // センターTenDVD-ROMがセットされたドライブパス
        public static string sNendo = @"";                          // センターTenDVD-ROMの年度（"2000","2001"...）
        public static int nNendo = 0;                               // センターTenDVD-ROMの年度
        public static string sKamokuCd = @"";                       // センターTenDVD-ROMの科目コード（"E","J","M","Y","Z1","Z2","PE","PJ","PM","PY","PZ"）
                                                                    // 2007年度以降（"E","J","M","Y1","Y2","Z1","Z2"）
        public static string sKamokuCdJpn = @"";                    // センターTenDVD-ROMの科目：日本語表記（"英語","国語","数学","理科","社会(１)","社会(２)"）
                                                                    // 2007年度以降（"英語","国語","数学","理科(１)","理科(２)","社会(１)","社会(２)"）
        public static string sKamokuCdEng = @"";                    // センターTenDVD-ROMの科目：英語表記（"English","Japanese","Mathematics","Science","Society"）
                                                                    // 2007年度以降（"English","Japanese","Mathematics","Science1","Science2","Society1","Society2"）
        public static long lCopyDataSize = 0;                       // コピーするデータサイズ
        public static string sDstPath = @"";                        // コピー先のパス
        public static string sSrcPath = @"";                        // 移動元のパス
        public static bool bWord = false;                           // Wordチェックフラグ
        public static bool bIchitaro = false;                       // Ichitaroチェックフラグ
        public static bool bPDF = false;                            // PDFチェックフラグ
        public static bool bTXT = false;                            // TXTチェックフラグ
        public static bool bTXT0 = false;                           // TXT0チェックフラグ
        public static bool bINFO = false;                           // INFOチェックフラグ
        public static bool bVOICE = false;                          // VOICEチェックフラグ
        public static long[][] lDataSize;				            // データサイズ（[n][]: 0～；2006年度以前:"E","J","M","Y","Z1","Z2"）
										                            //             （[n][]: 0～；2007年度以降:"E","J","M","Y1","Y2","Z1","Z2"）
										                            //             （[][m]: 0～；Ichitaro,Word,PDF,TXT,TXT0,INFO,VOICE）
        public static string sDataDir = @"";                        // レジストリ：DataDirの値
        public static string sSourceDir = @"";	                    // レジストリ：SourceDirの値
        public static string sRebootProcess = @"";                  // 再起動させるプロセス
        public static string sRebootArgs = @"";                     // 再起動させるプロセスのコマンドライン引数



        //public static string sKamokuCdSub = @"";                    // XamCD-ROMの科目コード補助（"E"：英語・東日本版,"W"：英語・西日本版）
        //public static string sKamoku = @"";                         // XamCD-ROMの科目（"生物","化学","英語"...）
        //public static int nCDVer = 0;                               // XamCD-ROMのバージョン（0：未処理,1：Ver1,2：Ver2）
        //public static string sReqCDVolume = @"";                    // 要求するXamCD-ROMのボリュームラベル


        public static string[] CommandLineArgs { get; private set; }

        private static Mutex mutexObject;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            if (e.Args.Length == 0)
            {
                CommandLineArgs = new string[] { };
                return;
            }
            CommandLineArgs = e.Args;
        }

        [STAThread]
        public static void Main()
        {
            try
            {
                mutexObject = new Mutex(false, @"Global\" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
            }
            catch
            {
                return;
            }

            if (mutexObject.WaitOne(0, false))
            {
                try
                {
                    string pathTemp = Path.GetTempFileName();
                    string args = @"/c net use > """ + pathTemp + @"""";
                    RunAsDesktopUser(System.Environment.GetEnvironmentVariable("ComSpec"), args);

                    char[] separators = new char[] { ' ' };
                    foreach (string line in System.IO.File.ReadLines(pathTemp))
                    {
                        string[] words = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        if ((3 <= words.Length) && (words[0].Equals(@"OK")))
                        {
                            if ((words[1].Substring(1, 1).Equals(@":")) &&
                                (-1 < @"ABCDEFGHIJKLMNOPQRSTUVWXYZ".IndexOf(words[1].Substring(0, 1).ToUpper())) &&
                                (0 < words[2].Length))
                            {
                                string args2 = @"/c net use " + words[1] + @" """ + words[2] + @""" /persistent:yes";
                                System.Diagnostics.Process p = System.Diagnostics.Process.Start(System.Environment.GetEnvironmentVariable("ComSpec"), args2);
                                p.WaitForExit(1);
                            }
                        }
                    }
                    System.IO.File.Delete(pathTemp);
                }
                catch
                {
                    ;
                }

                App app = new App();
                app.InitializeComponent();
                app.Run();

                if (!sRebootProcess.Equals(@""))
                {
                    //System.Diagnostics.Process.Start(sRebootProcess, sRebootArgs);
                    RunAsDesktopUser(sRebootProcess, sRebootArgs);
                }

                mutexObject.ReleaseMutex();
            }

            mutexObject.Close();
        }

        public static void DoEvents()
        {
            DispatcherFrame frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(ExitFrame), frame);

            Dispatcher.PushFrame(frame);
        }

        public static object ExitFrame(object f)
        {
            ((DispatcherFrame)f).Continue = false;
            return null;
        }

        private static void RunAsDesktopUser(string fileName, string commandLineArgs)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Value cannot be null or whitespace.", nameof(fileName));

            // To start process as shell user you will need to carry out these steps:
            // 1. Enable the SeIncreaseQuotaPrivilege in your current token
            // 2. Get an HWND representing the desktop shell (GetShellWindow)
            // 3. Get the Process ID(PID) of the process associated with that window(GetWindowThreadProcessId)
            // 4. Open that process(OpenProcess)
            // 5. Get the access token from that process (OpenProcessToken)
            // 6. Make a primary token with that token(DuplicateTokenEx)
            // 7. Start the new process with that primary token(CreateProcessWithTokenW)

            var hProcessToken = IntPtr.Zero;
            // Enable SeIncreaseQuotaPrivilege in this process.  (This won't work if current process is not elevated.)
            try
            {
                var process = GetCurrentProcess();
                if (!OpenProcessToken(process, 0x0020, ref hProcessToken))
                    return;

                var tkp = new TOKEN_PRIVILEGES
                {
                    PrivilegeCount = 1,
                    Privileges = new LUID_AND_ATTRIBUTES[1]
                };

                if (!LookupPrivilegeValue(null, "SeIncreaseQuotaPrivilege", ref tkp.Privileges[0].Luid))
                    return;

                tkp.Privileges[0].Attributes = 0x00000002;

                if (!AdjustTokenPrivileges(hProcessToken, false, ref tkp, 0, IntPtr.Zero, IntPtr.Zero))
                    return;
            }
            finally
            {
                CloseHandle(hProcessToken);
            }

            // Get an HWND representing the desktop shell.
            // CAVEATS:  This will fail if the shell is not running (crashed or terminated), or the default shell has been
            // replaced with a custom shell.  This also won't return what you probably want if Explorer has been terminated and
            // restarted elevated.
            var hwnd = GetShellWindow();
            if (hwnd == IntPtr.Zero)
                return;

            var hShellProcess = IntPtr.Zero;
            var hShellProcessToken = IntPtr.Zero;
            var hPrimaryToken = IntPtr.Zero;
            try
            {
                // Get the PID of the desktop shell process.
                uint dwPID;
                if (GetWindowThreadProcessId(hwnd, out dwPID) == 0)
                    return;

                // Open the desktop shell process in order to query it (get the token)
                hShellProcess = OpenProcess(ProcessAccessFlags.QueryInformation, false, dwPID);
                if (hShellProcess == IntPtr.Zero)
                    return;

                // Get the process token of the desktop shell.
                if (!OpenProcessToken(hShellProcess, 0x0002, ref hShellProcessToken))
                    return;

                var dwTokenRights = 395U;

                // Duplicate the shell's process token to get a primary token.
                // Based on experimentation, this is the minimal set of rights required for CreateProcessWithTokenW (contrary to current documentation).
                if (!DuplicateTokenEx(hShellProcessToken, dwTokenRights, IntPtr.Zero, SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, TOKEN_TYPE.TokenPrimary, out hPrimaryToken))
                    return;

                // Start the target process with the new token.
                var si = new STARTUPINFO();
                var pi = new PROCESS_INFORMATION();
                if (!CreateProcessWithTokenW(hPrimaryToken, 0, fileName, commandLineArgs, 0, IntPtr.Zero, Path.GetDirectoryName(fileName), ref si, out pi))
                    return;
                WaitForSingleObject(pi.hProcess, INFINITE);
            }
            finally
            {
                CloseHandle(hShellProcessToken);
                CloseHandle(hPrimaryToken);
                CloseHandle(hShellProcess);
            }

        }

        #region Interop

        private const UInt32 INFINITE = 0xFFFFFFFF;
        private struct TOKEN_PRIVILEGES
        {
            public UInt32 PrivilegeCount;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public LUID_AND_ATTRIBUTES[] Privileges;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        private struct LUID_AND_ATTRIBUTES
        {
            public LUID Luid;
            public UInt32 Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LUID
        {
            public uint LowPart;
            public int HighPart;
        }

        [Flags]
        private enum ProcessAccessFlags : uint
        {
            All = 0x001F0FFF,
            Terminate = 0x00000001,
            CreateThread = 0x00000002,
            VirtualMemoryOperation = 0x00000008,
            VirtualMemoryRead = 0x00000010,
            VirtualMemoryWrite = 0x00000020,
            DuplicateHandle = 0x00000040,
            CreateProcess = 0x000000080,
            SetQuota = 0x00000100,
            SetInformation = 0x00000200,
            QueryInformation = 0x00000400,
            QueryLimitedInformation = 0x00001000,
            Synchronize = 0x00100000
        }

        private enum SECURITY_IMPERSONATION_LEVEL
        {
            SecurityAnonymous,
            SecurityIdentification,
            SecurityImpersonation,
            SecurityDelegation
        }

        private enum TOKEN_TYPE
        {
            TokenPrimary = 1,
            TokenImpersonation
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROCESS_INFORMATION
        {
            public IntPtr hProcess;
            public IntPtr hThread;
            public int dwProcessId;
            public int dwThreadId;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct STARTUPINFO
        {
            public Int32 cb;
            public string lpReserved;
            public string lpDesktop;
            public string lpTitle;
            public Int32 dwX;
            public Int32 dwY;
            public Int32 dwXSize;
            public Int32 dwYSize;
            public Int32 dwXCountChars;
            public Int32 dwYCountChars;
            public Int32 dwFillAttribute;
            public Int32 dwFlags;
            public Int16 wShowWindow;
            public Int16 cbReserved2;
            public IntPtr lpReserved2;
            public IntPtr hStdInput;
            public IntPtr hStdOutput;
            public IntPtr hStdError;
        }

        [DllImport("kernel32.dll", ExactSpelling = true)]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr h, int acc, ref IntPtr phtok);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool LookupPrivilegeValue(string host, string name, ref LUID pluid);

        [DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool AdjustTokenPrivileges(IntPtr htok, bool disall, ref TOKEN_PRIVILEGES newst, int len, IntPtr prev, IntPtr relen);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);


        [DllImport("user32.dll")]
        private static extern IntPtr GetShellWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, uint processId);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool DuplicateTokenEx(IntPtr hExistingToken, uint dwDesiredAccess, IntPtr lpTokenAttributes, SECURITY_IMPERSONATION_LEVEL impersonationLevel, TOKEN_TYPE tokenType, out IntPtr phNewToken);

        [DllImport("advapi32", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool CreateProcessWithTokenW(IntPtr hToken, int dwLogonFlags, string lpApplicationName, string lpCommandLine, int dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, [In] ref STARTUPINFO lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

        [DllImport("kernel32.dll")]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);
        #endregion
    }
}
