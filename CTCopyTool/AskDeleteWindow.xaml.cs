using Microsoft.Win32;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace CtCopyTool
{
    /// <summary>
    /// AskDeleteWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class AskDeleteWindow : Window
    {
        private int nStoreKamoku = 0;
        private string sStoreExistNendo = @"";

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

        public AskDeleteWindow(int nKamoku, string sExistNendo)
        {
            InitializeComponent();

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            nStoreKamoku = nKamoku;
            sStoreExistNendo = sExistNendo;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            return;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            for (int n = 0; n < sStoreExistNendo.Length; n++)
            {
                if (sStoreExistNendo.Substring(n, 1).Equals(@"1"))
                {
                    if (!DeleteHD(2000 + App.SearchYearEnd - (n + 1)))
                    {
                        this.Close();
                        return;
                    }
                }
            }

            this.Close();
        }
        private bool DeleteHD(int nNendo)
        {
            string sSrcDir = @"";
            string sDataDir = @"";
            string sRegBase = @"SOFTWARE\JC_EDU\CT" + nNendo.ToString(@"D4");
            int nResult = 0;

            using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
            {
                switch (nStoreKamoku)
                {
                    case 0: // 英語
                        sRegBase += @"\English";
                        break;
                    case 1: // 国語
                        sRegBase += @"\Japanese";
                        break;
                    case 2: // 数学
                        sRegBase += @"\Mathematics";
                        break;
                    case 3: // 理科
                        sRegBase += @"\Science";
                        break;
                    case 4: // 社会
                        sRegBase += @"\Society";
                        break;
                    case 5: // 理科(1)
                        sRegBase += @"\Science1";
                        break;
                    case 6: // 理科(2)
                        sRegBase += @"\Science2";
                        break;
                    case 7: // 社会(1)
                        sRegBase += @"\Society1";
                        break;
                    case 8: // 社会(2)
                        sRegBase += @"\Society2";
                        break;
                }
                using (var regKey = baseKey.OpenSubKey(sRegBase, false))
                {
                    if (regKey != null)
                    {
                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                        regKey.Close();
                    }
                }
                if (sDataDir.Equals(@""))
                {
                    MessageBox.Show(@"レジストリにアクセスできません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    return false;
                }

            }

            switch (nStoreKamoku)
            {
                case 0: // 英語
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"X?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"E?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"VOICE", @"E")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"VOICE", @"E?");
                    }
                    break;

                case 1: // 国語
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"J?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"J")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"J?");
                    }
                    break;

                case 2: // 数学
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"X?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"M?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"M")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"M?");
                    }
                    break;

                case 3: // 理科
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"X?");
                    }
                    break;

                case 5: // 理科(1)
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"B")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"B?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"C")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"C?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"X?");
                    }
                    break;

                case 6: // 理科(2)
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"X?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"P")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"P?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"T")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"T?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"X")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"X?");
                    }
                    break;

                case 4: // 社会
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"G?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"N?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"G?");
                    }
                    break;

                case 7: // 社会(1)
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"W?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"N?");
                    }
                    //----
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"H")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"H?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"K")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"K?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"L")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"L?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"S")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"S?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"W")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"W?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"N")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"N?");
                    }
                    break;

                case 8: // 社会(2)
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Ichitaro", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Ichitaro", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"Word", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"Word", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"PDF", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"PDF", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"TXT0", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"TXT0", @"G?");
                    }
                    if (System.IO.Directory.Exists(System.IO.Path.Combine(sDataDir, @"INFO", @"G")))
                    {
                        sSrcDir += System.IO.Path.Combine(sDataDir, @"INFO", @"G?");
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
                //shfos.fAnyOperationsAborted = true; //従来は未指定だった
                //shfos.hNameMappings = IntPtr.Zero;  //従来は未指定だった
                //shfos.lpszProgressTitle = null;     //従来は未指定だった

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
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"Ichitaro"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"Word"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"PDF"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"TXT"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"TXT0"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"INFO"));
                        }
                        catch
                        {
                            ;
                        }
                        try
                        {
                            System.IO.Directory.Delete(System.IO.Path.Combine(sDataDir, @"VOICE"));
                        }
                        catch
                        {
                            ;
                        }
                    }
                }
            }

            return (0 == nResult);
        }
    }
}
