using Microsoft.Win32;
using System;
using System.Windows;

namespace CtCopyTool
{
    /// <summary>
    /// DeleteSelectDataWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class DeleteSelectDataWindow : Window
    {
        public bool IsCancel { get; private set; }

        private bool bPlus = false; // true；追加版，fasle；完全版

        public DeleteSelectDataWindow()
        {
            InitializeComponent();

            //var wnc = new clsWindowNotClose();
            //wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            IsCancel = true;

            // インストールされたデータをリストアップする
            string sRegBase = @"SOFTWARE\JC_EDU\CT20" + App.SearchYearEnd.ToString(@"D2");
            bool bIsExist = false;

            lstStoredData.Items.Clear();
            using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
            {
                // 英語
                if (App.bIsAdminE)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\English", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\English\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PE"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"英語(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"英語");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
                // 国語
                if (App.bIsAdminJ)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Japanese", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\Japanese\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PJ"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"国語(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"国語");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
                // 数学
                if (App.bIsAdminM)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Mathematics", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\Mathematics\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PM"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"数学(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"数学");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
                // 理科(1)
                if (App.bIsAdminY1)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science1", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\Science1\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PY1"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"理科(１)(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"理科(１)");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
                // 理科(2)
                if (App.bIsAdminY2)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Science2", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\Science2\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PY2"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"理科(２)(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"理科(２)");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
                // 社会(1)
                if (App.bIsAdminZ1)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society1", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\Society1\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PZ1"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"社会(１)(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"社会(１)");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
                // 社会(2)
                if (App.bIsAdminZ2)
                {
                    using (var regKey = baseKey.OpenSubKey(sRegBase + @"\Society2", false))
                    {
                        if (regKey != null)
                        {
                            string value = regKey.GetValue(@"DataDir", @"").ToString();
                            if (2 < value.Length)
                            {
                                using (var regKey2 = baseKey.OpenSubKey(sRegBase + @"\Society2\INFO", false))
                                {
                                    if (regKey != null)
                                    {
                                        string value2 = regKey.GetValue(@"ProductID", @"").ToString();
                                        if (value2.Equals(@"CT20" + App.SearchYearEnd.ToString(@"D2") + @"PZ2"))
                                        {
                                            bPlus = true;
                                        }
                                        else
                                        {
                                            bPlus = false;
                                        }
                                        regKey2.Close();
                                    }
                                }
                                lstStoredData.Items.Add(bPlus ? @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"社会(２)(追加版)"
                                                              : @"センターTen20" + App.SearchYearEnd.ToString(@"D2") + @"社会(２)");
                                bIsExist = true;
                            }
                            regKey.Close();
                        }
                    }
                }
            }
            if (!bIsExist)
            {
                MessageBox.Show(@"削除できるデータがありません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                IsCancel = true;
                this.Close();
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (lstStoredData.SelectedIndex < 0)
            {
                MessageBox.Show(@"削除するデータを選択してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"英語"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PE";
                }
                else
                {
                    App.sKamokuCd = @"E";
                }
                App.sKamokuCdJpn = @"英語";
                App.sKamokuCdEng = @"English";
            }
            else if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"国語"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PJ";
                }
                else
                {
                    App.sKamokuCd = @"J";
                }
                App.sKamokuCdJpn = @"国語";
                App.sKamokuCdEng = @"Japanese";
            }
            else if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"数学"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PM";
                }
                else
                {
                    App.sKamokuCd = @"M";
                }
                App.sKamokuCdJpn = @"数学";
                App.sKamokuCdEng = @"Mathematics";
            }
            else if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"理科(１)"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PY1";
                }
                else
                {
                    App.sKamokuCd = @"Y1";
                }
                App.sKamokuCdJpn = @"理科(１)";
                App.sKamokuCdEng = @"Science1";
            }
            else if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"理科(２)"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PY2";
                }
                else
                {
                    App.sKamokuCd = @"Y2";
                }
                App.sKamokuCdJpn = @"理科(２)";
                App.sKamokuCdEng = @"Science2";
            }
            else if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"社会(１)"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PZ1";
                }
                else
                {
                    App.sKamokuCd = @"Z1";
                }
                App.sKamokuCdJpn = @"社会(１)";
                App.sKamokuCdEng = @"Society1";
            }
            else if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"社会(２)"))
            {
                if (-1 < lstStoredData.SelectedItem.ToString().IndexOf(@"(追加版)"))
                {
                    App.sKamokuCd = @"PZ2";
                }
                else
                {
                    App.sKamokuCd = @"Z2";
                }
                App.sKamokuCdJpn = @"社会(２)";
                App.sKamokuCdEng = @"Society2";
            }
            else
            {
                App.sKamokuCd = @"";
                App.sKamokuCdJpn = @"";
                App.sKamokuCdEng = @"";
            }
            App.sNendo = @"20" + App.SearchYearEnd.ToString(@"D2");
            App.nNendo = 2000 + App.SearchYearEnd;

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
