using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

namespace CtCopyTool
{
    /// <summary>
    /// CopySelectItemWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class CopySelectItemWindow : Window
    {
        public bool IsCancel { get; private set; }

        private long lSizeIchitaro = 0;     // Ichiraroフォルダのデータサイズ
        private long lSizeWord = 0;         // Wordフォルダのデータサイズ
        private long lSizePDF = 0;          // PDFフォルダのデータサイズ
        private long lSizeTXT = 0;          // TXTフォルダのデータサイズ
        private long lSizeTXT0 = 0;         // TXT0フォルダのデータサイズ
        private long lSizeINFO = 0;         // INFOフォルダのデータサイズ
        private long lSizeVOICE = 0;        // VOICEフォルダのデータサイズ

        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(
                string lpApplicationName,
                string lpKeyName,
                string lpDefault,
                StringBuilder lpReturnedstring,
                int nSize,
                string lpFileName);

        public CopySelectItemWindow()
        {
            InitializeComponent();

            //var wnc = new clsWindowNotClose();
            //wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            IsCancel = true;
            lblSrcDriveInfo.Content = @"セットされたDVD-ROMは「センターTen" + App.sNendo + @" " + App.sKamokuCdJpn + (App.sKamokuCd.Substring(0, 1).Equals(@"P") ? @"(追加版)" : @"") + @"」です。";

            // ディレクトリ情報を表示する
            App.lCopyDataSize = 0;
            string sSizeMB = @"";

            // Ichitaro
            chkIchitaro.IsChecked = chkIchitaro.IsEnabled
                                  = lblSizeIchitaro.IsEnabled
                                  = lblInfoIchitaro.IsEnabled
                                  = GetDataSize(chkIchitaro.Content.ToString(), out sSizeMB);
            lblSizeIchitaro.Content = sSizeMB;

            // Word
            chkWord.IsChecked = chkWord.IsEnabled
                              = lblSizeWord.IsEnabled
                              = lblInfoWord.IsEnabled
                              = GetDataSize(chkWord.Content.ToString(), out sSizeMB);
            lblSizeWord.Content = sSizeMB;

            // PDF
            chkPDF.IsChecked = chkPDF.IsEnabled
                             = lblSizePDF.IsEnabled
                             = lblInfoPDF.IsEnabled
                             = GetDataSize(chkPDF.Content.ToString(), out sSizeMB);
            lblSizePDF.Content = sSizeMB;

            // TXT
            chkTXT.IsChecked = chkTXT.IsEnabled
                             = lblSizeTXT.IsEnabled
                             = lblInfoTXT.IsEnabled
                             = GetDataSize(chkTXT.Content.ToString(), out sSizeMB);
            lblSizeTXT.Content = sSizeMB;

            // TXT0
            chkTXT0.IsChecked = chkTXT0.IsEnabled
                              = lblSizeTXT0.IsEnabled
                              = lblInfoTXT0.IsEnabled
                              = GetDataSize(chkTXT0.Content.ToString(), out sSizeMB);
            lblSizeTXT0.Content = sSizeMB;

            // INFO
            chkINFO.IsChecked = chkINFO.IsEnabled
                              = lblSizeINFO.IsEnabled
                              = lblInfoINFO.IsEnabled
                              = GetDataSize(chkINFO.Content.ToString(), out sSizeMB);
            lblSizeINFO.Content = sSizeMB;

            // VOICE
            chkVOICE.IsChecked = chkVOICE.IsEnabled
                               = lblSizeVOICE.IsEnabled
                               = lblInfoVOICE.IsEnabled
                               = GetDataSize(chkVOICE.Content.ToString(), out sSizeMB);
            lblSizeVOICE.Content = sSizeMB;

            PutTotalDataSize();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            App.bIchitaro = chkIchitaro.IsChecked.Value;
            App.bWord = chkWord.IsChecked.Value;
            App.bPDF = chkPDF.IsChecked.Value;
            App.bTXT = chkTXT.IsChecked.Value;
            App.bTXT0 = chkTXT0.IsChecked.Value;
            App.bINFO = chkINFO.IsChecked.Value;
            App.bVOICE = chkVOICE.IsChecked.Value;
            if (App.bIchitaro ||
                App.bWord ||
                App.bPDF ||
                App.bTXT ||
                App.bTXT0 ||
                App.bINFO ||
                App.bVOICE)
            {
                ;
            }
            else
            {
                MessageBox.Show(@"コピー元のフォルダが選択されていません。", App.sAppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation);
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

        private void chkIchitaro_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private void chkWord_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private void chkPDF_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private void chkTXT_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private void chkTXT0_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private void chkINFO_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private void chkVOICE_Click(object sender, RoutedEventArgs e)
        {
            PutTotalDataSize();
        }

        private bool GetDataSize(string sDataType, out string sSizeMB)
        {
            bool bResult = false;

            sSizeMB = @"";

            int nKey1 = -1;
            switch (App.sKamokuCd)
            {
                case @"E":
                    nKey1 = 0;
                    break;
                case @"J":
                    nKey1 = 1;
                    break;
                case @"M":
                    nKey1 = 2;
                    break;
                case @"Y1":
                    nKey1 = 3;
                    break;
                case @"Y2":
                    nKey1 = 4;
                    break;
                case @"Y":
                    nKey1 = 3;
                    break;
                case @"Z1":
                    nKey1 = (2007 <= App.nNendo) ? 5 : 4;
                    break;
                case @"Z2":
                    nKey1 = (2007 <= App.nNendo) ? 6 : 5;
                    break;
            }
            int nKey2 = -1;
            switch (sDataType)
            {
                case @"Ichitaro":
                    nKey2 = 0;
                    break;
                case @"Word":
                    nKey2 = 1;
                    break;
                case @"PDF":
                    nKey2 = 2;
                    break;
                case @"TXT":
                    nKey2 = 3;
                    break;
                case @"TXT0":
                    nKey2 = 4;
                    break;
                case @"INFO":
                    nKey2 = 5;
                    break;
                case @"VOICE":
                    nKey2 = 6;
                    break;
            }

            long lSize = -1;
            if ((0 <= nKey1)&&(nKey1 < 7)&&(0 <= nKey2)&&(nKey2 < 7))
            {
                lSize = App.lDataSize[nKey1][nKey2];
            }

            if (0 <= lSize)
            {
                switch (sDataType)
                {
                    case @"Ichitaro":
                        lSizeIchitaro = lSize;
                        break;
                    case @"Word":
                        lSizeWord = lSize;
                        break;
                    case @"PDF":
                        lSizePDF = lSize;
                        break;
                    case @"TXT":
                        lSizeTXT = lSize;
                        break;
                    case @"TXT0":
                        lSizeTXT0 = lSize;
                        break;
                    case @"INFO":
                        lSizeINFO = lSize;
                        break;
                    case @"VOICE":
                        lSizeVOICE = lSize;
                        break;
                }
                if (0 < lSize)
                {
                    sSizeMB = String.Format("（約{0:#,0}MB）", (lSize / 1024 / 1024));
                    bResult = true;
                }
                else
                {
                    bResult = false;
                }
            }
            else
            {
                switch (sDataType)
                {
                    case @"Ichitaro":
                        lSizeIchitaro = 0;
                        break;
                    case @"Word":
                        lSizeWord = 0;
                        break;
                    case @"PDF":
                        lSizePDF = 0;
                        break;
                    case @"TXT":
                        lSizeTXT = 0;
                        break;
                    case @"TXT0":
                        lSizeTXT0 = 0;
                        break;
                    case @"INFO":
                        lSizeINFO = 0;
                        break;
                    case @"VOICE":
                        lSizeVOICE = 0;
                        break;
                }
                bResult = false;
            }

            return bResult;
        }

        private void PutTotalDataSize()
        {
            long lDataSize = ((chkIchitaro.IsChecked.Value) ? lSizeIchitaro : 0)
                           + ((chkWord.IsChecked.Value) ? lSizeWord : 0)
                           + ((chkPDF.IsChecked.Value) ? lSizePDF : 0)
                           + ((chkTXT.IsChecked.Value) ? lSizeTXT : 0)
                           + ((chkTXT0.IsChecked.Value) ? lSizeTXT0 : 0)
                           + ((chkINFO.IsChecked.Value) ? lSizeINFO : 0)
                           + ((chkVOICE.IsChecked.Value) ? lSizeVOICE : 0);

            App.lCopyDataSize = lDataSize;

            lblSizeInfo.Content = String.Format("コピー先のハードディスクには、約{0:#,0}MBの空き容量が必要です。", (lDataSize / 1024 / 1024));
        }
    }
}
