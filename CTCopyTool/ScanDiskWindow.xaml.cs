using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace CtCopyTool
{
    /// <summary>
    /// ScanDiskWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class ScanDiskWindow : Window
    {
        public bool IsCancel { get; private set; }

        private bool bBusy = false;                     // true;検出中
        private int nMode = 0;                          // 検出モード
                                                        //            19；2022
                                                        //            18；2021
                                                        //            17；2020
                                                        //            16；2019
                                                        //            15；2018
                                                        //            14；2017
                                                        //            13；2016
                                                        //            12；2015
                                                        //            11；2014
                                                        //            10；2013
                                                        //             9；2012
                                                        //             8；2011
                                                        //             7；2010
                                                        //             6；2009
                                                        //             5；2008
                                                        //             4；2007
                                                        //             3；2006
                                                        //             2；2005
                                                        //             1；2004Plus
                                                        //             0；2004

        private DispatcherTimer dispatcherTimer;

        public ScanDiskWindow(int nScanMode)
        {
            InitializeComponent();

            //var wnc = new clsWindowNotClose();
            //wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            IsCancel = true;
            nMode = nScanMode;
            txtMessage.Text = @"センターTenディスクを自動検出します。" + Environment.NewLine + Environment.NewLine
                            + @"DVD-ROMドライブにセンターTenディスクをセットしてOKをクリックしてください。" + Environment.NewLine + Environment.NewLine + Environment.NewLine
                            + @"自動起動したり新しいウィンドウが開いた場合はそれを閉じてください。";
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            btnOK.Visibility = Visibility.Hidden;
            this.Cursor = Cursors.AppStarting;
            dispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal);
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Start();
            bBusy = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (dispatcherTimer != null)
            {
                dispatcherTimer.Stop();
            }

            bBusy = false;

            if (btnOK.Visibility == Visibility.Visible)
            {
                IsCancel = true;
                this.Close();
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            return;
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            dispatcherTimer.Stop();

            if (IsGetCDROMInformation())
            {
                IsCancel = false;
                this.Close();
            }
            else
            {
                btnOK.Visibility = Visibility.Visible;
                this.Cursor = null;
            }
        }

        private bool IsGetCDROMInformation()
        {
            // DVD-ROMドライブを検索し、センターTenのDVD-ROMがセットされたら情報を取得する
            App.sCDVolume = @"";

            DriveInfo[] drives = DriveInfo.GetDrives();

            foreach (DriveInfo di in drives)
            {
                App.DoEvents();
                if (!bBusy)
                {
                    return false;
                }

                if (!di.IsReady)
                {
                    continue;
                }

                if (di.DriveType != DriveType.CDRom)
                {
                    continue;
                }

                string sVolume = di.VolumeLabel.ToUpper().Trim();
                Console.WriteLine(sVolume);

                if (4 <= nMode)
                {
                    string sLabel = @"CT20" + (nMode + 3).ToString(@"D2");
                    if (sVolume.Equals(sLabel + @"E"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"E";
                        App.sKamokuCdJpn = @"英語";
                        App.sKamokuCdEng = @"English";
                        return true;
                    }
                    if (sVolume.Equals(sLabel + @"J"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"J";
                        App.sKamokuCdJpn = @"国語";
                        App.sKamokuCdEng = @"Japanese";
                        return true;
                    }
                    if (sVolume.Equals(sLabel + @"M"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"M";
                        App.sKamokuCdJpn = @"数学";
                        App.sKamokuCdEng = @"Mathematics";
                        return true;
                    }
                    if (sVolume.Equals(sLabel + @"Y1"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"Y1";
                        App.sKamokuCdJpn = @"理科(１)";
                        App.sKamokuCdEng = @"Science1";
                        return true;
                    }
                    if (sVolume.Equals(sLabel + @"Y2"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"Y2";
                        App.sKamokuCdJpn = @"理科(２)";
                        App.sKamokuCdEng = @"Science2";
                        return true;
                    }
                    if (sVolume.Equals(sLabel + @"Z1"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"Z1";
                        App.sKamokuCdJpn = @"社会(１)";
                        App.sKamokuCdEng = @"Society1";
                        return true;
                    }
                    if (sVolume.Equals(sLabel + @"Z2"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = sLabel.Substring(2, 4);
                        App.nNendo = 2000 + (nMode + 3);
                        App.sKamokuCd = @"Z2";
                        App.sKamokuCdJpn = @"社会(２)";
                        App.sKamokuCdEng = @"Society2";
                        return true;
                    }
                }
                else if (3 == nMode)
                {
                    if (sVolume.Equals(@"CT2006E"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2006";
                        App.nNendo = 2006;
                        App.sKamokuCd = @"E";
                        App.sKamokuCdJpn = @"英語";
                        App.sKamokuCdEng = @"English";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2006J"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2006";
                        App.nNendo = 2006;
                        App.sKamokuCd = @"J";
                        App.sKamokuCdJpn = @"国語";
                        App.sKamokuCdEng = @"Japanese";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2006M"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2006";
                        App.nNendo = 2006;
                        App.sKamokuCd = @"M";
                        App.sKamokuCdJpn = @"数学";
                        App.sKamokuCdEng = @"Mathematics";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2006Y"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2006";
                        App.nNendo = 2006;
                        App.sKamokuCd = @"Y";
                        App.sKamokuCdJpn = @"理科";
                        App.sKamokuCdEng = @"Science";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2006Z1"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2006";
                        App.nNendo = 2006;
                        App.sKamokuCd = @"Z1";
                        App.sKamokuCdJpn = @"社会(１)";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2006Z2"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2006";
                        App.nNendo = 2006;
                        App.sKamokuCd = @"Z2";
                        App.sKamokuCdJpn = @"社会(２)";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                }
                else if (2 == nMode)
                {
                    if (sVolume.Equals(@"CT2005PE"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"PE";
                        App.sKamokuCdJpn = @"英語";
                        App.sKamokuCdEng = @"English";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005PJ"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"PJ";
                        App.sKamokuCdJpn = @"国語";
                        App.sKamokuCdEng = @"Japanese";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005PM"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"PM";
                        App.sKamokuCdJpn = @"数学";
                        App.sKamokuCdEng = @"Mathematics";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005PY"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"PY";
                        App.sKamokuCdJpn = @"理科";
                        App.sKamokuCdEng = @"Science";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005PZ"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"PZ";
                        App.sKamokuCdJpn = @"社会";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005E"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"E";
                        App.sKamokuCdJpn = @"英語";
                        App.sKamokuCdEng = @"English";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005J"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"J";
                        App.sKamokuCdJpn = @"国語";
                        App.sKamokuCdEng = @"Japanese";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005M"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"M";
                        App.sKamokuCdJpn = @"数学";
                        App.sKamokuCdEng = @"Mathematics";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005Y"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"Y";
                        App.sKamokuCdJpn = @"理科";
                        App.sKamokuCdEng = @"Science";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005Z1"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"Z1";
                        App.sKamokuCdJpn = @"社会(１)";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2005Z2"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2005";
                        App.nNendo = 2005;
                        App.sKamokuCd = @"Z2";
                        App.sKamokuCdJpn = @"社会(２)";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                }
                else if (1 == nMode)
                {
                    if (sVolume.Equals(@"CT2004PE"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"PE";
                        App.sKamokuCdJpn = @"英語";
                        App.sKamokuCdEng = @"English";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004PJ"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"PJ";
                        App.sKamokuCdJpn = @"国語";
                        App.sKamokuCdEng = @"Japanese";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004PM"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"PM";
                        App.sKamokuCdJpn = @"数学";
                        App.sKamokuCdEng = @"Mathematics";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004PY"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"PY";
                        App.sKamokuCdJpn = @"理科";
                        App.sKamokuCdEng = @"Science";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004PZ"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"PZ";
                        App.sKamokuCdJpn = @"社会";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                }
                else if (0 == nMode)
                {
                    if (sVolume.Equals(@"CT2004E"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"E";
                        App.sKamokuCdJpn = @"英語";
                        App.sKamokuCdEng = @"English";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004J"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"J";
                        App.sKamokuCdJpn = @"国語";
                        App.sKamokuCdEng = @"Japanese";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004M"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"M";
                        App.sKamokuCdJpn = @"数学";
                        App.sKamokuCdEng = @"Mathematics";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004Y"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"Y";
                        App.sKamokuCdJpn = @"理科";
                        App.sKamokuCdEng = @"Science";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004Z1"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"Z1";
                        App.sKamokuCdJpn = @"社会(１)";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                    if (sVolume.Equals(@"CT2004Z2"))
                    {
                        App.sCDVolume = sVolume;
                        App.sDrive = di.Name.Substring(0, 1);
                        App.sNendo = @"2004";
                        App.nNendo = 2004;
                        App.sKamokuCd = @"Z2";
                        App.sKamokuCdJpn = @"社会(２)";
                        App.sKamokuCdEng = @"Society";
                        return true;
                    }
                }

                System.Threading.Thread.Sleep(100);
            }

            bBusy = false;
            if (4 <= nMode)
            {
                MessageBox.Show(@"センターTen20" + (nMode + 3).ToString(@"D2") + @"のディスクがセットされているか確認してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else
            {
                switch (nMode)
                {
                    case 3:
                        MessageBox.Show(@"センターTen2006のディスクがセットされているか確認してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                    case 2:
                        MessageBox.Show(@"センターTen2005のディスクがセットされているか確認してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                    case 1:
                        MessageBox.Show(@"センターTen2004Plusのディスクがセットされているか確認してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                    case 0:
                        MessageBox.Show(@"センターTen2004のディスクがセットされているか確認してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                    default:
                        MessageBox.Show(@"センターTenのディスクがセットされているか確認してください。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        break;
                }
            }

            return false;
        }
    }
}
