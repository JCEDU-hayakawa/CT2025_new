using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;

namespace CtCopyTool
{
    /// <summary>
    /// CopySelectDirWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class CopySelectDirWindow : Window
    {
        public bool IsCancel { get; private set; }

        public CopySelectDirWindow()
        {
            InitializeComponent();

            //var wnc = new clsWindowNotClose();
            //wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            IsCancel = true;
            lblSrcDriveInfo.Content = @"セットされたDVD-ROMは「センターTen" + App.sNendo + @" " + App.sKamokuCdJpn + (App.sKamokuCd.Substring(0, 1).Equals(@"P") ? @"(追加版)" : @"") + @"」です。";

            string sDataDrive;
            string sDstDrive = @"";
            GetDataDir(out sDataDrive);

            cboDstDrive.Items.Clear();
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo di in drives)
            {
                if ((di.DriveType == DriveType.Fixed) || (di.DriveType == DriveType.Network))
                {
                    DriveInfo driveDstPath = new DriveInfo(di.Name.Substring(0, 1));
                    if (driveDstPath.IsReady)
                    {
                        cboDstDrive.Items.Add(di.Name.ToUpper() + String.Format("　（約{0:#,0}MBの空き）", (driveDstPath.AvailableFreeSpace / 1024 / 1024)));
                    }
                    else
                    {
                        cboDstDrive.Items.Add(di.Name.ToUpper() + @"　（空き容量不明）");
                    }
                    if (sDstDrive.Equals(@""))
                    {
                        if (di.Name.Substring(0, 1).ToUpper().Equals(sDataDrive.Substring(0, 1)))
                        {
                            sDstDrive = cboDstDrive.Items[cboDstDrive.Items.Count - 1].ToString();
                        }
                    }
                }
            }
            if (!sDstDrive.Equals(@""))
            {
                cboDstDrive.SelectedIndex = cboDstDrive.Items.IndexOf(sDstDrive);
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (cboDstDrive.SelectedIndex < 0)
            {
                MessageBox.Show(@"コピー先のドライブを指定してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                cboDstDrive.Focus();
                return;
            }

            string sDstPath = System.IO.Path.Combine(cboDstDrive.SelectedItem.ToString().Substring(0, 1) + System.IO.Path.VolumeSeparatorChar + System.IO.Path.DirectorySeparatorChar,
                                                     @"JC_EDU",
                                                     @"CenterTen",
                                                     @"TestData");
            do
            {
                if (Directory.Exists(sDstPath))
                {
                    App.sDstPath = sDstPath;
                    break;
                }
                if (MessageBoxResult.Yes == MessageBox.Show(sDstPath + @" は存在しません。作成しますか？", App.sAppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question))
                {
                    try
                    {
                        Directory.CreateDirectory(sDstPath);
                    }
                    catch
                    {
                        MessageBox.Show(sDstPath + @" を作成できません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                        cboDstDrive.Focus();
                        return;
                    }
                }
                else
                {
                    cboDstDrive.Focus();
                    return;
                }
            } while (true);

            IsCancel = false;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            IsCancel = true;
            this.Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            return;
        }

        private void GetDataDir(out string sDataDir)
        {
            sDataDir = @"";

            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                {
                    using (RegistryKey regKey = baseKey.OpenSubKey(@"SOFTWARE\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2") + @"\" + App.sKamokuCdEng, RegistryKeyPermissionCheck.Default))
                    {
                        sDataDir = regKey.GetValue(@"DataDir", @"").ToString();
                        regKey.Close();
                    }
                    baseKey.Close();
                }
            }
            catch
            {
                ;
            }
        }
    }
}
