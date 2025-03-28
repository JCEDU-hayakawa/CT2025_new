using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;

namespace CtCopyTool
{
    /// <summary>
    /// MoveSelectDirWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MoveSelectDirWindow : Window
    {
        public bool IsCancel { get; private set; }

        public MoveSelectDirWindow()
        {
            InitializeComponent();

            //var wnc = new clsWindowNotClose();
            //wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            IsCancel = true;
            lblSrcDriveInfo.Content = @"選択されたデータは「センターTen" + App.sNendo + @" " + App.sKamokuCdJpn + (App.sKamokuCd.Substring(0, 1).Equals(@"P") ? @"(追加版)" : @"") + @"」です。";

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
                }
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (cboDstDrive.SelectedIndex < 0)
            {
                MessageBox.Show(@"移動先のドライブを指定してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                cboDstDrive.Focus();
                return;
            }

            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                {
                    using (RegistryKey regKey = baseKey.OpenSubKey(@"SOFTWARE\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2") + @"\" + App.sKamokuCdEng, RegistryKeyPermissionCheck.Default))
                    {
                        App.sSrcPath = regKey.GetValue(@"DataDir", @"").ToString();
                        regKey.Close();
                    }
                    baseKey.Close();
                }
            }
            catch
            {
                MessageBox.Show(@"レジストリにアクセスできません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            string sDstPath = System.IO.Path.Combine(cboDstDrive.SelectedItem.ToString().Substring(0, 1) + System.IO.Path.VolumeSeparatorChar + System.IO.Path.DirectorySeparatorChar,
                                                     @"JC_EDU",
                                                     @"CenterTen",
                                                     @"TestData");

            if (sDstPath.Equals(App.sSrcPath, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(@"移動元フォルダと同じフォルダには移動できません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                cboDstDrive.Focus();
                return;
            }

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
    }
}
