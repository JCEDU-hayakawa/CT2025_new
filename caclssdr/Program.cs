using System;
using System.Threading;
using System.Windows.Forms;

namespace caclssdr
{
    class Program
    {
        static void Main(string[] args)
        {
            int resultCode = 0;

            try
            {
                using (Mutex mut = new Mutex(true, @"Global\CACLSSDR"))
                {
                    //if (DialogResult.Cancel != MessageBox.Show("問題データファイルのアクセス権を変更します。\n\n" +
                    //                                           "※この操作には時間がかかります。十分お時間のあるときに行ってください。\n" +
                    //                                           "　この操作は問題・解答のワープロファイルが存在する問題で、「プレビュー」エリアの[問][解]ボタンが選択できない場合にのみ行ってください。",
                    //                                           "確認",
                    //                                           MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2))
                    //{
                    string dataDirPath = Environment.GetEnvironmentVariable("SystemDrive") + @"\JC_EDU";
                    DoChange(dataDirPath);
                    //}

                    mut.ReleaseMutex();
                }
            }
            catch
            {
                resultCode = 1;
            }

            Environment.Exit(resultCode);
        }

        static void DoChange(string dataDirPath)
        {
            try
            {
                Environment.CurrentDirectory = dataDirPath;

                try
                {
                    // アクセス権の変更
                    System.Diagnostics.ProcessStartInfo hPsInfo = new System.Diagnostics.ProcessStartInfo();
                    hPsInfo.FileName = "cacls.exe";
                    hPsInfo.Arguments = @"* /T /E /G Users:C";
                    hPsInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal;
                    using (System.Diagnostics.Process p = System.Diagnostics.Process.Start(hPsInfo))
                    {
                        p.WaitForExit();
                        p.Close();
                    }
                }
                finally
                {
                    ;
                }

                try
                {
                    // 読み取り専用属性の解除
                    System.Diagnostics.ProcessStartInfo hPsInfo = new System.Diagnostics.ProcessStartInfo();
                    hPsInfo.FileName = "attrib.exe";
                    hPsInfo.Arguments = @"-R *.* /S /D";
                    hPsInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal;
                    using (System.Diagnostics.Process p = System.Diagnostics.Process.Start(hPsInfo))
                    {
                        p.WaitForExit();
                        p.Close();
                    }
                }
                finally
                {
                    ;
                }
            }
            catch
            {
                return;
            }
        }
    }
}
