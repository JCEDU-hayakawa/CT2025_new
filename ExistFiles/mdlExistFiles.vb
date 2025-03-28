Imports Microsoft.Win32

Module mdlExistFiles

    Dim sDatabasePath As String = ""
    Dim sDataDir As String = ""
    Dim sKamokuCD As String = ""

    Sub Main()

        Dim sNameEN As String() = {"English",
                                   "Japanese",
                                   "Mathematics",
                                   "Science1",
                                   "Science2",
                                   "Society1",
                                   "Society2"}
        Dim sCode As String() = {"E",
                                 "J",
                                 "M",
                                 "Y1",
                                 "Y2",
                                 "Z1",
                                 "Z2"}

        Dim nTotalCount As Integer = 0
        Dim arguments As [String]() = Environment.GetCommandLineArgs() ' 年度, 科目コード[, 科目コード(サブ)]
        Dim sDBfile As String = ""
        Dim sReboot As String = ""
        Dim sArg As String = ""

        Try
            Console.WriteLine("センターTen 問題データファイルチェックツール")

            Do

                Debug.WriteLine(arguments.Count)
                If arguments.Count <> 3 And arguments.Count <> 4 Then
                    Console.WriteLine("引数エラー")
                    Exit Do
                End If

                Dim sKamokuCD As String = arguments(2).ToUpper
                Dim sSubjectNameEN = sNameEN(Array.IndexOf(sCode, sKamokuCD))

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & arguments(1) & "\" & sSubjectNameEN, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            sDBfile = System.IO.Path.Combine(regKey.GetValue("DatabaseDir", ""), "IndexTbl_" & sKamokuCD & ".mdb")
                            sDataDir = regKey.GetValue("DataDir", "")
                            If arguments(arguments.Count - 1).ToUpper.IndexOf("/R") <> -1 Then
                                sReboot = System.IO.Path.Combine(regKey.GetValue("InstallDir", ""), "CT" & arguments(1) & sKamokuCD & ".exe")
                                Select Case sKamokuCD
                                    Case "Y1", "Y2", "Z1", "Z2"
                                        sArg = arguments(arguments.Count - 1).ToUpper.Replace("/R", "")
                                    Case Else
                                End Select
                            End If
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using

                Select Case sKamokuCD
                    Case "Y1"
                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_C")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("C")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_B")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("B")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_X")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("X")

                    Case "Y2"
                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_P")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("P")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_T")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("T")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_X")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("X")

                    Case "Z1"
                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_H")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("H")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_W")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("W")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_S")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("S")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_K")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("K")

                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_L")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("L")

                    Case "Z2"
                        sDatabasePath = sDBfile.Replace("_" & sKamokuCD, "_G")
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists("G")

                    Case Else
                        sDatabasePath = sDBfile
                        Debug.WriteLine("sDatabasePath [" & sDatabasePath & "]")
                        Debug.WriteLine("sDataDir      [" & sDataDir & "]")
                        nTotalCount += checkExists(sKamokuCD)

                End Select

                If sReboot <> "" Then
                    Dim psi As New System.Diagnostics.ProcessStartInfo
                    With psi
                        .UseShellExecute = True
                        .FileName = sReboot
                        .Arguments = sArg
                        System.Diagnostics.Process.Start(psi)
                    End With
                End If

            Loop While False

        Catch ex As Exception
            Console.WriteLine(ex.Message)

        Finally
            Console.WriteLine(nTotalCount.ToString & "件、処理しました。")
        End Try

    End Sub

    Private Function checkExists(ByVal sCode As String) As Integer

        Dim nCount As Integer = 0
        Dim sDaimonNo As String = ""
        Dim sFilePath As String = ""

        Try
            Using oleCnDB As OleDb.OleDbConnection = New OleDb.OleDbConnection

                oleCnDB.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" &
                                           "Data Source=" & sDatabasePath & ";" &
                                           "Jet OLEDB:Database Password=" & "ge3eg2zu" & ";"

                Dim sSQL As String = "SELECT FileID,MondaiID,DaimonNo,Exist01,Exist02,Exist03,Exist04,Exist05,Exist06,Exist07,Exist08,Exist09,Exist10,Exist11,Exist12,Exist13,Exist14 FROM MainIndex"

                oleCnDB.Open()

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCnDB)

                    Dim oleCb As OleDb.OleDbCommandBuilder = New OleDb.OleDbCommandBuilder(oleDa)

                    Dim dtTable As DataTable = New DataTable()
                    oleDa.Fill(dtTable)

                    With dtTable
                        For n As Integer = 0 To .Rows.Count - 1

                            sDaimonNo = .Rows(n).Item("DaimonNo").ToString

                            '音声
                            sFilePath = System.IO.Path.Combine(sDataDir, "voice", sCode,
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & ".mp3")
                            .Rows(n).Item("Exist01") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            '問
                            'sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            .Rows(n).Item("Exist02") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            'sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & ".jtd")
                            sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & ".jtd")
                            .Rows(n).Item("Exist03") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            '解
                            'sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a" & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a" & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            .Rows(n).Item("Exist04") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            'sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a.jtd")
                            sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a.jtd")
                            .Rows(n).Item("Exist05") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            'PDF
                            'sFilePath = System.IO.Path.Combine(sDataDir, "PDF",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 7, 6)) & "0.PDF")
                            sFilePath = System.IO.Path.Combine(sDataDir, "PDF",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 7, 6)) & "0.PDF")
                            .Rows(n).Item("Exist06") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            'TXT
                            'sFilePath = System.IO.Path.Combine(sDataDir, "TXT",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & ".TXT")
                            sFilePath = System.IO.Path.Combine(sDataDir, "TXT",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & ".TXT")
                            .Rows(n).Item("Exist07") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            '単問
                            'sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            .Rows(n).Item("Exist10") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            'sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & ".jtd")
                            sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & ".jtd")
                            .Rows(n).Item("Exist11") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            '解答
                            'sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo.Substring(0, sDaimonNo.Length - 1) & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), "0a.docx", "0a.doc"))
                            sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo.Substring(0, sDaimonNo.Length - 1) & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), "0a.docx", "0a.doc"))
                            .Rows(n).Item("Exist12") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            'sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a.jtd")
                            sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a.jtd")
                            .Rows(n).Item("Exist13") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            '解説
                            'sFilePath = System.IO.Path.Combine(sDataDir, "INFO",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0_ana.pdf")
                            sFilePath = System.IO.Path.Combine(sDataDir, "INFO",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0_ana.pdf")
                            .Rows(n).Item("Exist14") = IIf(System.IO.File.Exists(sFilePath), 1, 0)

                            '全問
                            Mid(sDaimonNo, sDaimonNo.Length) = "?"

                            'sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            sFilePath = System.IO.Path.Combine(sDataDir, "Word",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"))
                            .Rows(n).Item("Exist08") = IIf("" <> Dir(sFilePath, FileAttribute.Normal), 1, 0)

                            'sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                            '                                   IIf((sKamokuCD = "Z1" Or sKamokuCD = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), sCode, "N"), sCode),
                            '                                   sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                            '                                   sDaimonNo & ".jtd")
                            sFilePath = System.IO.Path.Combine(sDataDir, "Ichitaro",
                                                               IIf(sCode = "M", sCode, sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1)),
                                                               sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                               sDaimonNo & ".jtd")
                            .Rows(n).Item("Exist09") = IIf("" <> Dir(sFilePath, FileAttribute.Normal), 1, 0)

                        Next

                    End With

                    nCount = oleDa.Update(dtTable)

                End Using

                oleCnDB.Close()

            End Using

        Catch ex As Exception
            Debug.WriteLine(ex.Message)
            Console.WriteLine(ex.Message)

        Finally
            Debug.WriteLine(nCount.ToString & "件、処理しました。")
            Console.WriteLine(nCount.ToString & "件、処理しました。")
        End Try

        checkExists = nCount

    End Function

End Module
