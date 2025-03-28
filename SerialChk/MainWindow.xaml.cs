using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

namespace SerialChk
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        private string sAAAA = @""; //当年度シリアル番号の第1項目
        private int nRetryCount;    //再試行回数

        public MainWindow()
        {
            InitializeComponent();

            nRetryCount = 3;
        }

        private void Window_Loaded(object sender, EventArgs e)
        {
            var wnc = new clsWindowNotClose();
            wnc.DisabledCloseButton((HwndSource)HwndSource.FromVisual(this));

            Boolean bUpdate = true;

            if (1 < App.CommandLineArgs.Length)
            {
                if (@"e" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3721" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else if (@"j" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3722" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else if (@"m" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3723" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else if (@"y1" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3724" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else if (@"y2" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3725" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else if (@"z1" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3726" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else if (@"z2" == App.CommandLineArgs[0].ToLower())
                {
                    if (@"3727" == App.CommandLineArgs[1])
                        bUpdate = false;
                }
                else
                {
                    this.Close();
                    return;
                }
            }
            else
            {
                this.Close();
                return;
            }

            if (!bUpdate)
            {
                App.nResult = 1; //OK
                this.Close();
                return;
            }

            sAAAA = App.CommandLineArgs[1];
            txtAAAA.Focus();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            return;
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            bool bResult = false;

            string sXXXX = txtAAAA.Text;
            string sYYYY = txtBBBB.Text;
            string sZZZZ = txtCCCC.Text;
            string sWWWW = txtDDDD.Text;

            //最初の1項目は当年度のアップグレード版、後半の2項目は過年度
            if ((sAAAA.Equals(@"3731") && (sXXXX.Equals(@"3621") || sXXXX.Equals(@"3631"))) ||
                (sAAAA.Equals(@"3732") && (sXXXX.Equals(@"3622") || sXXXX.Equals(@"3632"))) ||
                (sAAAA.Equals(@"3733") && (sXXXX.Equals(@"3623") || sXXXX.Equals(@"3633"))) ||
                (sAAAA.Equals(@"3734") && (sXXXX.Equals(@"3624") || sXXXX.Equals(@"3634"))) ||
                (sAAAA.Equals(@"3735") && (sXXXX.Equals(@"3625") || sXXXX.Equals(@"3635"))) ||
                (sAAAA.Equals(@"3736") && (sXXXX.Equals(@"3626") || sXXXX.Equals(@"3636"))) ||
                (sAAAA.Equals(@"3737") && (sXXXX.Equals(@"3627") || sXXXX.Equals(@"3637"))))
            {
                if ((4 == sYYYY.Length) &&
                    (4 == sZZZZ.Length) &&
                    (4 == sWWWW.Length))
                {
                    //第1～4フィールドを数値に変換する
                    long numAAAA = long.Parse(sXXXX);
                    long numBBBB = long.Parse(sYYYY);
                    //BBBBが0であればＮＧ
                    if (0 != numBBBB)
                    {
                        long numXXXXYYYY = long.Parse(sZZZZ + sWWWW);
                        //ここは過年度のロジックを使用する
                        // xxxxyyyy = AAAA * BBBB * 9146069
                        long numValue = (numAAAA * numBBBB * 9146069) % 100000000;
                        if (numValue == numXXXXYYYY)
                        {
                            bResult = true;
                        }
                    }
                }
            }

            if (!bResult)
            {
                MessageBox.Show(@"シリアルNoが正しくありません。センターTen2024のシリアルNoを入力してください。",
                                @"アップグレード認証", MessageBoxButton.OK, MessageBoxImage.Warning);
                nRetryCount--;
                if (0 < nRetryCount)
                {
                    ;
                }
                else
                {
                    this.Close();
                    return;
                }
            }
            else
            {
                MessageBox.Show(@"認証できました",
                                @"アップグレード認証", MessageBoxButton.OK, MessageBoxImage.Information);
                App.nResult = 1; //OK
                this.Close();
                return;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            return;
        }

        private void TxtAAAA_GotFocus(object sender, RoutedEventArgs e)
        {
            (sender as TextBox).SelectAll();
        }

        private void TxtAAAA_LostFocus(object sender, RoutedEventArgs e)
        {
        }

        private void TxtAAAA_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("[0-9]").IsMatch(e.Text);
        }

        private void TxtAAAA_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }

        private void TxtAAAA_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (4 == txtAAAA.Text.Length)
                txtBBBB.Focus();
        }

        private void TxtAAAA_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                txtBBBB.Focus();
        }

        private void TxtBBBB_GotFocus(object sender, RoutedEventArgs e)
        {
            (sender as TextBox).SelectAll();
        }

        private void TxtBBBB_LostFocus(object sender, RoutedEventArgs e)
        {
        }

        private void TxtBBBB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("[0-9]").IsMatch(e.Text);
        }

        private void TxtBBBB_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }

        private void TxtBBBB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (4 == txtBBBB.Text.Length)
            {
                if (txtCCCC.IsVisible)
                {
                    txtCCCC.Focus();
                }
                else
                {
                    btnOK.Focus();
                }
            }
        }

        private void TxtBBBB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                if (txtCCCC.IsVisible)
                {
                    txtCCCC.Focus();
                }
                else
                {
                    btnOK.Focus();
                }
            }
        }

        private void TxtCCCC_GotFocus(object sender, RoutedEventArgs e)
        {
            (sender as TextBox).SelectAll();
        }

        private void TxtCCCC_LostFocus(object sender, RoutedEventArgs e)
        {
        }

        private void TxtCCCC_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("[0-9]").IsMatch(e.Text);
        }

        private void TxtCCCC_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }

        private void TxtCCCC_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (4 == txtCCCC.Text.Length)
                txtDDDD.Focus();
        }

        private void TxtCCCC_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                txtDDDD.Focus();
        }

        private void TxtDDDD_GotFocus(object sender, RoutedEventArgs e)
        {
            (sender as TextBox).SelectAll();
        }

        private void TxtDDDD_LostFocus(object sender, RoutedEventArgs e)
        {
        }

        private void TxtDDDD_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("[0-9]").IsMatch(e.Text);
        }

        private void TxtDDDD_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }

        private void TxtDDDD_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (4 == txtDDDD.Text.Length)
                btnOK.Focus();
        }

        private void TxtDDDD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                btnOK.Focus();
        }
    }
}
