using Microsoft.Win32;
using System;

namespace caclsmdb
{
    class Program
    {
        static void Main(string[] args)
        {
            int resultCode = 0;

            try
            {
                do
                {
                    if (args.Length != 2)
                    {
                        resultCode = -1;
                        break;
                    }

                    // レジストリパスの作成
                    string regPath = $@"SOFTWARE\JC_EDU\CT{args[1]}\";
                    switch (args[0][0])
                    {
                        case 'E':
                        case 'e':
                            regPath = string.Concat(regPath, @"English");
                            break;
                        case 'J':
                        case 'j':
                            regPath = string.Concat(regPath, @"Japanese");
                            break;
                        case 'M':
                        case 'm':
                            regPath = string.Concat(regPath, @"Mathematics");
                            break;
                        case 'Y':
                        case 'y':
                            switch (args[0][1])
                            {
                                case '1':
                                    regPath = string.Concat(regPath, @"Science1");
                                    break;
                                case '2':
                                    regPath = string.Concat(regPath, @"Science2");
                                    break;
                                default:
                                    resultCode = -1;
                                    break;
                            }
                            break;
                        case 'Z':
                        case 'z':
                            switch (args[0][1])
                            {
                                case '1':
                                    regPath = string.Concat(regPath, @"Society1");
                                    break;
                                case '2':
                                    regPath = string.Concat(regPath, @"Society2");
                                    break;
                                default:
                                    resultCode = -1;
                                    break;
                            }
                            break;
                        default:
                            resultCode = -1;
                            break;
                    }
                    if (0 != resultCode)
                    {
                        break;
                    }

                    // MDBインストールパスの取得
                    string regValue = "";
                    try
                    {
                        using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                        {
                            using (RegistryKey regKey = baseKey.OpenSubKey(regPath, RegistryKeyPermissionCheck.Default))
                            {
                                regValue = (string)regKey.GetValue("DatabaseDir", "");
                                regKey.Close();
                            }
                            baseKey.Close();
                        }
                    }
                    catch
                    {
                        resultCode = -1;
                    }
                    if ((0 != resultCode)||("" == regValue))
                    {
                        break;
                    }

                    try
                    {
                        // アクセス権の変更
                        System.Diagnostics.ProcessStartInfo hPsInfo = (
                            new System.Diagnostics.ProcessStartInfo()
                        );
                        hPsInfo.FileName = "cacls.exe";
                        hPsInfo.Arguments = string.Concat(@"""", System.IO.Path.Combine(regValue, @"*.mdb"), @""" /C /E /G Users:W");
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
                        // アクセス権の変更
                        System.Diagnostics.ProcessStartInfo hPsInfo = (
                            new System.Diagnostics.ProcessStartInfo()
                        );
                        hPsInfo.FileName = "cacls.exe";
                        hPsInfo.Arguments = string.Concat(@"""", System.IO.Path.Combine(regValue, @"*.mdb"), @""" /C /E /G Users:C");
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

                } while (false);
            }
            catch
            {
                resultCode = -1;
            }

            Environment.Exit(resultCode);
        }
    }
}
