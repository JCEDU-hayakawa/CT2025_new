using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;

namespace CtCopyTool
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool bBusy = false;                     // true;動作中
        private string sSrcDir = @"";                   // Srcフォルダ
        private string sDstDir = @"";                   // Dstフォルダ
        private bool bDataChanged = false;

        public enum FileFuncFlags : uint
        {
            FO_MOVE = 0x1,
            FO_COPY = 0x2,
            FO_DELETE = 0x3,
            FO_RENAME = 0x4
        }

        [Flags]
        public enum FILEOP_FLAGS : ushort
        {
            FOF_MULTIDESTFILES = 0x1,
            FOF_CONFIRMMOUSE = 0x2,
            FOF_SILENT = 0x4,
            FOF_RENAMEONCOLLISION = 0x8,
            FOF_NOCONFIRMATION = 0x10,
            FOF_WANTMAPPINGHANDLE = 0x20,
            FOF_ALLOWUNDO = 0x40,
            FOF_FILESONLY = 0x80,
            FOF_SIMPLEPROGRESS = 0x100,
            FOF_NOCONFIRMMKDIR = 0x200,
            FOF_NOERRORUI = 0x400,
            FOF_NOCOPYSECURITYATTRIBS = 0x800,
            FOF_NORECURSION = 0x1000,
            FOF_NO_CONNECTED_ELEMENTS = 0x2000,
            FOF_WANTNUKEWARNING = 0x4000,
            FOF_NORECURSEREPARSE = 0x8000
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;
            public FileFuncFlags wFunc;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pFrom;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pTo;
            public FILEOP_FLAGS fFlags;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string lpszProgressTitle;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SHFileOperation([In] ref SHFILEOPSTRUCT lpFileOp);

        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(
                string lpApplicationName,
                string lpKeyName,
                string lpDefault,
                StringBuilder lpReturnedstring,
                int nSize,
                string lpFileName);

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(
                IntPtr hWnd,
                UInt32 bRevert);

        [DllImport("user32.dll")]
        private static extern bool AppendMenu(
                IntPtr hMenu,
                UInt32 uFlags,
                UInt32 uIDNewItem,
                string lpNewItem);

        private const UInt32 MF_BYCOMMAND = 0x00000000;
        private const UInt32 MF_STRING = 0x00000000;
        private const UInt32 MF_SEPARATOR = 0x00000800;
        private const int WM_SYSCOMMAND = 0x112;

        public MainWindow()
        {
            InitializeComponent();

            App.sAppTitle = App.AppTitle.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));
            this.Title = App.sAppTitle;

            string sRegBase = @"Software\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2");

            if (0 < App.CommandLineArgs.Length)
            {
                const string PARAM_SETUP = @"/setup:";
                var cl = String.Join(@" ", App.CommandLineArgs) + @" ";
                if (-1 < cl.ToLower().IndexOf(PARAM_SETUP))
                {
                    this.Topmost = true;
                    if (MessageBoxResult.Yes != MessageBox.Show(@"問題データもインストールしますか？",
                                                                App.sAppTitle,
                                                                MessageBoxButton.YesNo,
                                                                MessageBoxImage.Question,
                                                                MessageBoxResult.Yes,
                                                                MessageBoxOptions.ServiceNotification))
                    {
                        this.Close();
                        return;
                    }
                }

                using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                {
                    // 英語
                    if (-1 < cl.ToLower().IndexOf(@"/e "))
                    {
                        App.sKamokuCd = @"E";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\English\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PE"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\English", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    // 国語
                    else if (-1 < cl.ToLower().IndexOf(@"/j "))
                    {
                        App.sKamokuCd = @"J";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Japanese\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PJ"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Japanese", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    // 数学
                    else if (-1 < cl.ToLower().IndexOf(@"/m "))
                    {
                        App.sKamokuCd = @"M";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Mathematics\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PM"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Mathematics", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    // 理科(1)
                    else if (-1 < cl.ToLower().IndexOf(@"/y1 "))
                    {
                        App.sKamokuCd = @"Y1";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science1\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PY1"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science1", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    // 理科(2)
                    else if (-1 < cl.ToLower().IndexOf(@"/y2 "))
                    {
                        App.sKamokuCd = @"Y2";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science2\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PY2"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science2", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    // 社会(1)
                    else if (-1 < cl.ToLower().IndexOf(@"/z1 "))
                    {
                        App.sKamokuCd = @"Z1";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society1\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PZ1"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society1", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    // 社会(2)
                    else if (-1 < cl.ToLower().IndexOf(@"/z2 "))
                    {
                        App.sKamokuCd = @"Z2";
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society2\INFO", false))
                        {
                            if (regKey != null)
                            {
                                string value = regKey.GetValue(@"ProductID", @"").ToString();
                                regKey.Close();
                                if (value.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PZ2"))
                                {
                                    App.bIsUpdate = true;
                                }
                                else
                                {
                                    App.bIsUpdate = false;
                                }
                            }
                        }
                        using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society2", false))
                        {
                            if (regKey != null)
                            {
                                App.sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                App.sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString();
                                regKey.Close();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(@"コマンドライン引数を指定してください。",
                                        App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        this.Close();
                        return;
                    }
                    baseKey.Close();
                }
            }

            // 認証情報を取得する
            bool bIsOK = false;

            using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32))
            {
                // 英語
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\English", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminE = true;
                        }
                    }
                }
                // 国語
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Japanese", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminJ = true;
                        }
                    }
                }
                // 数学
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Mathematics", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminM = true;
                        }
                    }
                }
                // 理科(1)
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science1", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminY1 = true;
                        }
                    }
                }
                // 理科(2)
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science2", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminY2 = true;
                        }
                    }
                }
                // 社会(1)
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society1", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminZ1 = true;
                        }
                    }
                }
                // 社会(2)
                using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society2", false))
                {
                    if (regKey != null)
                    {
                        string value = regKey.GetValue(@"UserLevel", @"").ToString();
                        regKey.Close();
                        if (value.ToLower().Equals(@"admin"))
                        {
                            bIsOK = App.bIsAdminZ2 = true;
                        }
                    }
                }
                baseKey.Close();
            }
            if (!bIsOK)
            {
                MessageBox.Show(@"先にセンターTen20" + App.SearchYearEnd.ToString(@"D2") + @"のインストールを行ってください。",
                                App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                this.Close();
                return;
            }

            // データサイズを取得する
            StringBuilder sb = new StringBuilder(256);
            string[] pKey1 = new string[] {
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"E",
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"J",
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"M",
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"Y1",
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"Y2",
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"Z1",
                @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"Z2"
            };
            string[] pKey2 = new string[] {
                @"Ichitaro", @"Word", @"PDF", @"TXT", @"TXT0", @"INFO", @"VOICE"
            };
            App.lDataSize = new long[7][];
            for (int n = 0; n < App.lDataSize.Length; n++)
            {
                App.lDataSize[n] = new long[7];
                for (int m = 0; m < App.lDataSize[n].Length; m++)
                {
                    if (0 < GetPrivateProfileString(pKey1[n], pKey2[m], @"0", sb, sb.Capacity,
                                                    System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),
                                                                           @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"CopyTool.ini")))
                    {
                        if (!long.TryParse(sb.ToString(), out App.lDataSize[n][m]))
                        {
                            App.lDataSize[n][m] = -1;
                        }
                    }
                    else
                    {
                        App.lDataSize[n][m] = -1;
                    }
                }
            }

            if (-1 < App.sDataDir.IndexOf(@"TestData"))
            {
                if (App.sDataDir.Equals(App.sSourceDir, StringComparison.CurrentCultureIgnoreCase))
                {
                    btnMove.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                }
            }

            // メニュー画面を表示する
            this.ShowActivated = true;
            this.ShowDialog();

            // /RESTART:指定がある場合、再起動するプロセスをセットする
            if (0 < App.CommandLineArgs.Length)
            {
                const string PARAM_RESTART = @"/restart:";
                var cl = String.Join(@" ", App.CommandLineArgs);
                if (-1 < cl.ToLower().IndexOf(PARAM_RESTART))
                {
                    if ((-1 < cl.ToLower().IndexOf(@"/e ")) ||
                        (-1 < cl.ToLower().IndexOf(@"/j ")) ||
                        (-1 < cl.ToLower().IndexOf(@"/m ")) ||
                        (-1 < cl.ToLower().IndexOf(@"/y1 ")) ||
                        (-1 < cl.ToLower().IndexOf(@"/y2 ")) ||
                        (-1 < cl.ToLower().IndexOf(@"/z1 ")) ||
                        (-1 < cl.ToLower().IndexOf(@"/z2 ")))
                    {
                        for (int n = 0; n < App.CommandLineArgs.Length; n++)
                        {
                            if (-1 < App.CommandLineArgs[n].ToLower().IndexOf(PARAM_RESTART))
                            {
                                App.sRebootProcess = App.CommandLineArgs[n].Substring(App.CommandLineArgs[n].ToLower().IndexOf(PARAM_RESTART) + PARAM_RESTART.Length);
                                if (bDataChanged)
                                {
                                    App.sRebootArgs = (@"20" + App.SearchYearEnd.ToString(@"D2")
                                                    + @" "
                                                    + App.sRebootProcess.Substring(App.sRebootProcess.LastIndexOf(@"CT20" + App.SearchYearEnd.ToString(@"D2")) + 6));
                                    App.sRebootArgs = App.sRebootArgs.Substring(0, App.sRebootArgs.Length - 4);
                                    App.sRebootProcess = App.sRebootProcess.Substring(0, App.sRebootProcess.LastIndexOf(@"CT20" + App.SearchYearEnd.ToString(@"D2"))) + @"ExistFiles.exe";
                                }
                                if ((-1 < cl.ToLower().IndexOf(@"/y1 ")) ||
                                    (-1 < cl.ToLower().IndexOf(@"/y2 ")) ||
                                    (-1 < cl.ToLower().IndexOf(@"/z1 ")) ||
                                    (-1 < cl.ToLower().IndexOf(@"/z2 ")))
                                {
                                    for (++n; n < App.CommandLineArgs.Length; n++)
                                    {
                                        if (bDataChanged)
                                        {
                                            App.sRebootArgs += (@" /R" + App.CommandLineArgs[n]);
                                        }
                                        else
                                        {
                                            App.sRebootArgs += (@" " + App.CommandLineArgs[n]);
                                        }
                                    }
                                }
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void Window_Loaded(object sender, EventArgs e)
        {
            //var wnc = new clsWindowNotClose();
            //wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            var source = HwndSource.FromVisual(this) as HwndSource;
            IntPtr hMenu = GetSystemMenu(source.Handle, 0);
            AppendMenu(hMenu, MF_SEPARATOR, 0, String.Empty);
            AppendMenu(hMenu, MF_STRING, MF_BYCOMMAND, @"バージョン情報");
            source.AddHook((IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) =>
            {
                if (msg == WM_SYSCOMMAND && ((uint)wParam) == MF_BYCOMMAND)
                {

                    var fileVersionInfo = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
                    MessageBox.Show(fileVersionInfo.FileDescription + @"　Version " +
                                    fileVersionInfo.FileVersion + Environment.NewLine + Environment.NewLine +
                                    fileVersionInfo.LegalCopyright, App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    handled = true;
                }
                return IntPtr.Zero;
            });
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            if (this.Topmost == true)
            {
                this.Topmost = false;
                this.WindowState = WindowState.Minimized;
                this.WindowState = WindowState.Normal;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            return;
        }

        private void btnHelp_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder sb = new StringBuilder(256);
            if (0 < GetPrivateProfileString(@"HELP", @"FILE", @"", sb, sb.Capacity,
                                            System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),
                                                                   @"CT20" + App.SearchYearEnd.ToString(@"D2") + @"CopyTool.ini")))
            {
                try
                {
                    Process.Start(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), sb.ToString()));
                }
                catch
                {
                    MessageBox.Show(@"ヘルプファイルが開けません。" + Environment.NewLine + "センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"コピーツールをDVD-ROMから起動している場合は、元のDVD-ROMをセットしてください。",
                                    App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
            else
            {
                MessageBox.Show(@"ヘルプファイル名が取得できません。",
                                App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }

        private void btnCopy_Click(object sender, RoutedEventArgs e)
        {
            btnCopyClick();
        }

        private void btnMove_Click(object sender, RoutedEventArgs e)
        {
            btnMoveClick();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            btnDeleteClick();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            if (!bBusy)
            {
                this.Close();
                return;
            }
        }

        private void btnCopyClick()
        {
            if (bBusy)
            {
                return;
            }

            int nMode = 22;
            int nKamoku = -1;

            App.bIchitaro = false;
            App.bWord = false;
            App.bPDF = false;
            App.bTXT = false;
            App.bTXT0 = false;
            App.bINFO = false;
            App.bVOICE = false;

            do
            {
                var sdw = new ScanDiskWindow(nMode);
                sdw.Owner = this;
                sdw.ShowDialog();
                if (sdw.IsCancel)
                {
                    return;
                }

                Console.WriteLine(@"----------------------------------");
                Console.WriteLine($"[{App.sCDVolume}]");
                Console.WriteLine($"[{App.sDrive}]");
                Console.WriteLine($"[{App.sNendo}]");
                Console.WriteLine($"[{App.sKamokuCd}]");
                Console.WriteLine($"[{App.sKamokuCdJpn}]");
                Console.WriteLine($"[{App.sKamokuCdEng}]");
                Console.WriteLine(@"----------------------------------");

                // コピー元DVD-ROMの認証チェック
                bool bIsAdmin = false;
                if (2007 <= App.nNendo) // ここは年度が変わっても2007のままにする
                {
                    switch (App.sKamokuCd)
                    {
                        case @"E":
                            bIsAdmin = App.bIsAdminE;
                            nKamoku = 0;
                            break;
                        case @"J":
                            bIsAdmin = App.bIsAdminJ;
                            nKamoku = 1;
                            break;
                        case @"M":
                            bIsAdmin = App.bIsAdminM;
                            nKamoku = 2;
                            break;
                        case @"Y1":
                            bIsAdmin = App.bIsAdminY1;
                            nKamoku = 5;
                            break;
                        case @"Y2":
                            bIsAdmin = App.bIsAdminY2;
                            nKamoku = 6;
                            break;
                        case @"Z1":
                            bIsAdmin = App.bIsAdminZ1;
                            nKamoku = 7;
                            break;
                        case @"Z2":
                            bIsAdmin = App.bIsAdminZ2;
                            nKamoku = 8;
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (App.sKamokuCd)
                    {
                        case @"E":
                        case @"PE":
                            bIsAdmin = App.bIsAdminE;
                            nKamoku = 0;
                            break;
                        case @"J":
                        case @"PJ":
                            bIsAdmin = App.bIsAdminJ;
                            nKamoku = 1;
                            break;
                        case @"M":
                        case @"PM":
                            bIsAdmin = App.bIsAdminM;
                            nKamoku = 2;
                            break;
                        case @"Y":
                        case @"PY":
                            bIsAdmin = App.bIsAdminY;
                            nKamoku = 3;
                            break;
                        case @"Z":
                        case @"PZ":
                            bIsAdmin = App.bIsAdminZ;
                            nKamoku = 4;
                            break;
                        default:
                            break;
                    }
                }
                if (!bIsAdmin)
                {
                    if ((2006 <= App.nNendo) && (App.nNendo <= (2000 + App.SearchYearEnd)))
                    {
                        MessageBox.Show($"セットされたDVD-ROMは「センターTen{App.sNendo} {App.sKamokuCdJpn}" + (App.sKamokuCd.Substring(0, 1).Equals(@"P") ? @"(追加版)" : @"") + @"」です。" + Environment.NewLine +
                                        @"このDVD-ROMのデータをコピーする権限がありません。" + Environment.NewLine +
                                        $"センターTen{App.sNendo} {App.sKamokuCdJpn} のインストールを先に行ってください。" + Environment.NewLine +
                                        @"インストールを行った方がこのツールをご利用できます。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                    else if ((2004 <= App.nNendo) && (App.nNendo <= 2005))
                    {
                        MessageBox.Show($"セットされたDVD-ROMは「センターTen{App.sNendo} {App.sKamokuCdJpn}" + (App.sKamokuCd.Substring(0, 1).Equals(@"P") ? @"(追加版)" : @"") + @"」です。" + Environment.NewLine +
                                        @"このDVD-ROMのデータはコピーできません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                    else
                    {
                        MessageBox.Show(@"このDVD-ROMのデータはコピーできません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                    return;
                }
                else
                {
                    // 同一科目の過年度センターTen問題データの存在チェックを行なう
                    string sExistNendo = IsExistCopydata(nKamoku);
                    if (0 < sExistNendo.Replace(@"0", @"").Length)
                    {
                        // 過年度データ削除確認画面を表示する
                        var ad = new AskDeleteWindow(nKamoku, sExistNendo);
                        ad.Owner = this;
                        ad.ShowDialog();
                    }
                }

                long dstAvailableFreeSpace = 0;
                bool bResult;
                int nSync = 0;
                bool bIsDirSelected = false;

                do
                {
                    if (0 == nSync)             // コピー元フォルダを選択する
                    {
                        var csi = new CopySelectItemWindow();
                        csi.Owner = this;
                        csi.ShowDialog();
                        if (csi.IsCancel)
                        {
                            nSync = -2;
                            return;
                        }
                        nSync++;
                    }
                    if (1 == nSync)             // コピー先フォルダを選択する
                    {
                        if (!bIsDirSelected)
                        {
                            var csd = new CopySelectDirWindow();
                            csd.Owner = this;
                            csd.ShowDialog();
                            if (csd.IsCancel)
                            {
                                nSync--;
                                break;
                            }
                            else
                            {
                                bIsDirSelected = true;
                            }
                        }
                        nSync++;
                    }
                    if (2 == nSync)             // ディスク空き容量確認
                    {
                        bBusy = true;
                        System.IO.DriveInfo driveDstPath = new System.IO.DriveInfo(App.sDstPath.Substring(0, 1));
                        if (bResult = driveDstPath.IsReady)
                        {
                            dstAvailableFreeSpace = driveDstPath.AvailableFreeSpace;
                        }
                        bBusy = false;
                        if (!bResult)
                        {
                            MessageBox.Show(@"コピー先フォルダにアクセスできません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                            nSync--;
                            break;
                        }
                        if (dstAvailableFreeSpace <= App.lCopyDataSize)
                        {
                            MessageBox.Show(@"コピー先フォルダの空き容量が足りません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                            nSync--;
                            break;
                        }
                        nSync++;
                    }
                    if (3 == nSync)             // 最終確認
                    {
                        if (MessageBoxResult.No == MessageBox.Show(@"コピーを開始しますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question))
                        {
                            nSync = 0;
                            break;
                        }
                        nSync = -1;
                    }
                } while (0 <= nSync);

                if (-2 != nSync)
                {
                    // コピー開始
                    bDataChanged = true;
                    if (CopyToHD())
                    {
                        try
                        {
                            // 成功した場合はレジストリに登録する
                            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                            {
                                using (RegistryKey regKey = baseKey.OpenSubKey(@"SOFTWARE\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2") + @"\" + App.sKamokuCdEng, RegistryKeyPermissionCheck.ReadWriteSubTree))
                                {
                                    regKey.SetValue(@"DataDir", App.sDstPath);
                                    regKey.Close();
                                }
                                baseKey.Close();
                            }
                            MessageBox.Show(@"コピーを完了しました。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch
                        {
                            MessageBox.Show(@"レジストリに登録できませんでした。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        }
                    }
                    else
                    {
                        MessageBox.Show(@"コピーを中断しました。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                }

            } while (MessageBoxResult.Yes == MessageBox.Show(@"別の教科（科目）のディスクをコピーしますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question));
        }

        private string IsExistCopydata(int nKamoku)
        {
            string sResult = @"";
            string sResultYear = @"";
            string sSourceDir = @"";
            string sDataDir = @"";
            string sRegBase = @"SOFTWARE\JC_EDU\CT";

            try
            {
                using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                {
                    // センターTen20xx（昨年度）～2007
                    for (int n = 2000 + App.SearchYearEnd - 1; n >= 2007; n--)
                    {
                        sResultYear = @"0";
                        sSourceDir = @"";
                        sDataDir = @"";
                        switch (nKamoku)
                        {
                            case 0: // 英語
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\English", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 1: // 国語
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Japanese", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 2: // 数学
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Mathematics", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 5: // 理科(1)
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Science1", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 6: // 理科(2)
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Science2", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 7: // 社会(1)
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Society1", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 8: // 社会(2)
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Society2", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 3:
                            case 4:
                                break;
                            default:
                                throw new Exception();
                        }
                        if ((2 < sDataDir.Length) && (!sDataDir.Equals(sSourceDir, StringComparison.CurrentCultureIgnoreCase)))
                        {
                            sResultYear = @"1";
                        }
                        sResult += sResultYear;
                    }
                    // センターTen2006～2004
                    for (int n = 2006; n >= 2004; n--)
                    {
                        sResultYear = @"0";
                        sSourceDir = @"";
                        sDataDir = @"";
                        switch (nKamoku)
                        {
                            case 0: // 英語
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\English", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 1: // 国語
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Japanese", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 2: // 数学
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Mathematics", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 3: // 理科
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Science", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 4: // 社会
                                using (var regKey = baseKey.OpenSubKey(sRegBase + n.ToString(@"D4") + @"\Society", false))
                                {
                                    if (regKey != null)
                                    {
                                        sSourceDir = regKey.GetValue(@"SourceDir", @"").ToString() + @"TestData";
                                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                                        regKey.Close();
                                    }
                                }
                                break;
                            case 5:
                            case 6:
                            case 7:
                            case 8:
                                break;
                            default:
                                throw new Exception();
                        }
                        if ((2 < sDataDir.Length) && (!sDataDir.Equals(sSourceDir, StringComparison.CurrentCultureIgnoreCase)))
                        {
                            sResultYear = @"1";
                        }
                        sResult += sResultYear;
                    }

                    baseKey.Close();
                }
            }
            catch
            {
                sResult = @"";
            }

            return sResult;
        }

        private bool CopyToHD()
        {
            string sFromBase = @"";
            int nResult = 0;

            bBusy = true;

            sFromBase = App.sDrive + System.IO.Path.VolumeSeparatorChar + System.IO.Path.DirectorySeparatorChar + @"TestData";
            sSrcDir = @"";
            if (App.bIchitaro)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"Ichitaro?");
            }
            if (App.bWord)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"Word?");
            }
            if (App.bPDF)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"PDF?");
            }
            if (App.bTXT)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"TXT?");
            }
            if (App.bTXT0)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"TXT0?");
            }
            if (App.bINFO)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"INFO?");
            }
            if (App.bVOICE)
            {
                sSrcDir += System.IO.Path.Combine(sFromBase, @"VOICE?");
            }
            sSrcDir += @"?";
            sDstDir = App.sDstPath + @"??";

            sSrcDir = sSrcDir.Replace(@"?", "\0");
            sDstDir = sDstDir.Replace(@"?", "\0");

            HwndSource source = HwndSource.FromVisual(this) as HwndSource;
            IntPtr hWnd = source.Handle;

            SHFILEOPSTRUCT shfos;
            shfos.hwnd = hWnd;
            shfos.wFunc = FileFuncFlags.FO_COPY;
            shfos.pFrom = sSrcDir;
            shfos.pTo = sDstDir;
            shfos.fFlags = FILEOP_FLAGS.FOF_ALLOWUNDO | FILEOP_FLAGS.FOF_NOCONFIRMMKDIR;
            shfos.fAnyOperationsAborted = true;
            shfos.hNameMappings = IntPtr.Zero;
            shfos.lpszProgressTitle = null;

            nResult = SHFileOperation(ref shfos);

            bBusy = false;

            return (0 == nResult);
        }

        private void btnMoveClick()
        {
            if (bBusy)
            {
                return;
            }

            do
            {
                long dstAvailableFreeSpace = 0;
                bool bResult;
                int nSync = 0;

                do
                {
                    do
                    {
                        if (0 == nSync)         // 移動元データを選択する
                        {
                            var msi = new MoveSelectDataWindow();
                            msi.Owner = this;
                            msi.ShowDialog();
                            if (msi.IsCancel)
                            {
                                return;
                            }
                            nSync++;
                        }
                        if (1 == nSync)         // 移動先フォルダを選択する
                        {
                            var msd = new MoveSelectDirWindow();
                            msd.Owner = this;
                            msd.ShowDialog();
                            if (msd.IsCancel)
                            {
                                nSync--;
                                break;
                            }
                            nSync++;
                        }
                        if (2 == nSync)             // ディスク空き容量確認
                        {
                            if (!App.sSrcPath.Substring(0,1).Equals(App.sDstPath.Substring(0,1), StringComparison.OrdinalIgnoreCase))
                            {
                                bBusy = true;
                                System.IO.DriveInfo driveDstPath = new System.IO.DriveInfo(App.sDstPath.Substring(0, 1));
                                if (bResult = driveDstPath.IsReady)
                                {
                                    dstAvailableFreeSpace = driveDstPath.AvailableFreeSpace;
                                }
                                bBusy = false;
                                if (!bResult)
                                {
                                    MessageBox.Show(@"移動先フォルダにアクセスできません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                                    nSync--;
                                    break;
                                }
                                if (dstAvailableFreeSpace <= App.lCopyDataSize)
                                {
                                    MessageBox.Show(@"移動先フォルダの空き容量が足りません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                                    nSync--;
                                    break;
                                }
                                nSync++;
                            }
                        }
                        if (3 == nSync)             // 最終確認
                        {
                            if (MessageBoxResult.No == MessageBox.Show(@"移動を開始しますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question))
                            {
                                nSync = 1;
                                break;
                            }
                            nSync = -1;
                        }
                    } while (false);
                } while (0 <= nSync);

                // 移動開始
                bDataChanged = true;
                if (MoveToHD())
                {
                    try
                    {
                        // 成功した場合はレジストリに登録する
                        using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                        {
                            using (RegistryKey regKey = baseKey.OpenSubKey(@"SOFTWARE\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2") + @"\" + App.sKamokuCdEng, RegistryKeyPermissionCheck.ReadWriteSubTree))
                            {
                                regKey.SetValue(@"DataDir", App.sDstPath);
                                regKey.Close();
                            }
                            baseKey.Close();
                        }
                        MessageBox.Show(@"移動を完了しました。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch
                    {
                        MessageBox.Show(@"レジストリに登録できませんでした。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                    }
                }
                else
                {
                    MessageBox.Show(@"移動を中断しました。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    break;
                }
            } while (MessageBoxResult.Yes == MessageBox.Show(@"別のデータを移動しますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question));
        }

        private bool MoveToHD()
        {
            bool bResult = true;

            bBusy = true;

            switch (App.sKamokuCd)
            {
                case @"E":
                case @"PE":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"E")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"E")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"E")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"X")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"E")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"E")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"E")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"VOICE", @"E")))
                    {
                        if (!(bResult = MoveToHDsub(@"VOICE", @"E")))
                        {
                            break;
                        }
                    }
                    break;

                case @"J":
                case @"PJ":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"J")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"J")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"J")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"J")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"J")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"J")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"J")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"J")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"J")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"J")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"J")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"J")))
                        {
                            break;
                        }
                    }
                    break;

                case @"M":
                case @"PM":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"M")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"M")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"M")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"M")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"X")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"M")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"M")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"M")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"M")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"M")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"M")))
                        {
                            break;
                        }
                    }
                    break;

                case @"Y":
                case @"PY":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"X")))
                        {
                            break;
                        }
                    }
                    break;

                case @"Y1":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"B")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"B")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"C")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"C")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"X")))
                        {
                            break;
                        }
                    }
                    break;

                case @"Y2":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"X")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"P")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"P")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"T")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"T")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"X")))
                        {
                            break;
                        }
                    }
                    break;

                case @"Z":
                case @"PZ":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"N")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"G")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"N")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"G")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"G")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"N")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"G")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"N")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"G")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"N")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"G")))
                        {
                            break;
                        }
                    }
                    break;

                case @"Z1":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"N")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"N")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"W")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"N")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"N")))
                        {
                            break;
                        }
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"H")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"H")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"K")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"K")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"L")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"L")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"S")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"S")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"W")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"W")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"N")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"N")))
                        {
                            break;
                        }
                    }
                    break;

                case @"Z2":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"Ichitaro", @"G")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"Word", @"G")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"PDF", @"G")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT", @"G")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"TXT0", @"G")))
                        {
                            break;
                        }
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"G")))
                    {
                        if (!(bResult = MoveToHDsub(@"INFO", @"G")))
                        {
                            break;
                        }
                    }
                    break;

                default:
                    break;
            }

            bBusy = false;
            return bResult;
        }

        private bool MoveToHDsub(string sShubetsu, string sKamoku)
        {
            int nResult = 0;
            string sSrcDir = System.IO.Path.Combine(App.sSrcPath, sShubetsu, sKamoku) + @"?";
            string sDstDir = System.IO.Path.Combine(App.sDstPath, sShubetsu);

            try
            {
                System.IO.Directory.CreateDirectory(sDstDir);
            }
            catch
            {
                ;
            }
            sDstDir += @"?";

            sSrcDir = sSrcDir.Replace(@"?", "\0");
            sDstDir = sDstDir.Replace(@"?", "\0");

            HwndSource source = HwndSource.FromVisual(this) as HwndSource;
            IntPtr hWnd = source.Handle;

            SHFILEOPSTRUCT shfos = new SHFILEOPSTRUCT();
            shfos.hwnd = hWnd;
            shfos.wFunc = FileFuncFlags.FO_MOVE;
            shfos.pFrom = sSrcDir;
            shfos.pTo = sDstDir;
            shfos.fFlags = FILEOP_FLAGS.FOF_ALLOWUNDO | FILEOP_FLAGS.FOF_NOCONFIRMMKDIR;

            nResult = SHFileOperation(ref shfos);

            if (0 == nResult)
            {
                try
                {
                    System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, sShubetsu));
                }
                catch
                {
                    ;
                }
            }

            return (0 == nResult);
        }

        private void btnDeleteClick()
        {
            if (bBusy)
            {
                return;
            }

            do
            {
                int nSync = 0;

                do
                {
                    do
                    {
                        if (0 == nSync)         // 削除データを選択する
                        {
                            var dsi = new DeleteSelectDataWindow();
                            dsi.Owner = this;
                            dsi.ShowDialog();
                            if (dsi.IsCancel)
                            {
                                return;
                            }
                            nSync++;
                        }
                        if (1 == nSync)         // 最終確認
                        {
                            if (MessageBoxResult.No == MessageBox.Show(@"削除を開始しますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question))
                            {
                                nSync = 0;
                                break;
                            }
                            nSync = -1;
                        }
                    } while (false);
                } while (0 <= nSync);

                // 削除開始
                bDataChanged = true;
                if (DeleteHD())
                {
                    try
                    {
                        // 成功した場合はレジストリを削除する
                        using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                        {
                            using (RegistryKey regKey = baseKey.OpenSubKey(@"SOFTWARE\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2") + @"\" + App.sKamokuCdEng, RegistryKeyPermissionCheck.ReadWriteSubTree))
                            {
                                regKey.SetValue(@"DataDir", System.IO.Path.Combine(App.sSourceDir, @"TestData"));
                                regKey.Close();
                            }
                            baseKey.Close();
                        }
                        MessageBox.Show(@"削除を完了しました。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch
                    {
                        MessageBox.Show(@"レジストリを削除できませんでした。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                    }
                }
                else
                {
                    MessageBox.Show(@"削除を中断しました。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    break;
                }
            } while (MessageBoxResult.Yes == MessageBox.Show(@"別のデータを削除しますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question));
        }

        private bool DeleteHD()
        {
            string sSrcDir = @"";
            int nResult = 0;

            bBusy = true;

            switch (App.sKamokuCd)
            {
                case @"E":
                case @"PE":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"VOICE", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"VOICE", @"E?");
                    }
                    break;

                case @"J":
                case @"PJ":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"J?");
                    }
                    break;

                case @"M":
                case @"PM":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"M?");
                    }
                    break;

                case @"Y":
                case @"PY":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X?");
                    }
                    break;

                case @"Y1":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X?");
                    }
                    break;

                case @"Y2":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"X?");
                    }
                    break;

                case @"Z":
                case @"PZ":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"G?");
                    }
                    break;

                case @"Z1":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"W?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"N?");
                    }
                    break;

                case @"Z2":
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Ichitaro", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"Word", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"Word", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"PDF", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"PDF", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"TXT0", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(App.sSrcPath, @"INFO", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(App.sSrcPath, @"INFO", @"G?");
                    }
                    break;

                default:
                    break;
            }

            if (0 < sSrcDir.Length)
            {
                sSrcDir += @"?";
                sSrcDir = sSrcDir.Replace(@"?", "\0");

                HwndSource source = HwndSource.FromVisual(this) as HwndSource;
                IntPtr hWnd = source.Handle;

                SHFILEOPSTRUCT shfos = new SHFILEOPSTRUCT();
                shfos.hwnd = hWnd;
                shfos.wFunc = FileFuncFlags.FO_DELETE;
                shfos.pFrom = sSrcDir;
                shfos.pTo = null;
                shfos.fFlags = FILEOP_FLAGS.FOF_NOCONFIRMATION;

                nResult = SHFileOperation(ref shfos);

                if (shfos.fAnyOperationsAborted)
                {
                    nResult = 1;
                }
                else
                {
                    if (0 == nResult)
                    {
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"Ichitaro"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"Word"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"PDF"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"TXT"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"TXT0"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"INFO"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(App.sSrcPath, @"VOICE"));
                        }
                        catch
                        {
                            ;
                        }
                    }
                }
            }

            bBusy = false;

            return (0 == nResult);
        }
    }
}
