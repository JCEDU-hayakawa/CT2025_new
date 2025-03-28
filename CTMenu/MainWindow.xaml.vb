Imports System.Reflection
Imports Microsoft.Win32

Class MainWindow

#Region "<<<< イベント処理 >>>>"
    Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Me.Title = Me.Title.Replace(KEY_REPLACE_CTYEAR, CTYEAR)

        For n As Integer = pb_sCode.GetLowerBound(0) To pb_sCode.GetUpperBound(0)
            Call EnableButton(n)
        Next

    End Sub

    Private Sub MainWindow_Closed(sender As Object, e As EventArgs) Handles Me.Closed

        My.Application.Shutdown()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As RoutedEventArgs) Handles btnExit.Click

        Me.Close()
        'End

    End Sub

    Private Sub btnPDFManual_Click(sender As Object, e As RoutedEventArgs) Handles btnPDFManual.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim sFileName As String = "ManualCT" & CTYEAR.Substring(2) & ".pdf"
            Dim sFilePath As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, sFileName)
            If Not System.IO.File.Exists(sFilePath) Then
                MessageBox.Show(MSG_ERR_001 & sFileName & MSG_ERR_003, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
            Else
                Process.Start(sFilePath)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnAtFirst_Click(sender As Object, e As RoutedEventArgs) Handles btnAtFirst.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim sFileName As String = "index.html"
            Dim sFilePath As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, "HtmlFiles", "tutorial", sFileName)
            If Not System.IO.File.Exists(sFilePath) Then
                MessageBox.Show(MSG_ERR_002 & sFileName & MSG_ERR_003, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
            Else
                Process.Start(sFilePath)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnToukei_Click(sender As Object, e As RoutedEventArgs) Handles btnToukei.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim sFileName As String = "index.html"
            Dim sFilePath As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, "HtmlFiles", "data", sFileName)
            If Not System.IO.File.Exists(sFilePath) Then
                MessageBox.Show(MSG_ERR_002 & sFileName & MSG_ERR_003, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
            Else
                Process.Start(sFilePath)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnE_Click(sender As Object, e As RoutedEventArgs) Handles btnE.Click
        If ExecCT(sender.Tag) Then
        Else
        End If
    End Sub

    Private Sub btnM_Click(sender As Object, e As RoutedEventArgs) Handles btnM.Click
        If ExecCT(sender.Tag) Then
        Else
        End If
    End Sub

    Private Sub btnJ_Click(sender As Object, e As RoutedEventArgs) Handles btnJ.Click
        If ExecCT(sender.Tag) Then
        Else
        End If
    End Sub

    Private Sub btnX_Click(sender As Object, e As RoutedEventArgs) Handles btnX.Click

        Dim sUserLevel1 As String = ""
        Dim sUserLevel2 As String = ""

        Try
            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & CTYEAR & "\Science1", RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        sUserLevel1 = regKey.GetValue("UserLevel", "")
                        regKey.Close()
                    End If
                End Using
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & CTYEAR & "\Science2", RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        sUserLevel2 = regKey.GetValue("UserLevel", "")
                        regKey.Close()
                    End If
                End Using
                baseKey.Close()
            End Using

            Dim sPath() As String = sender.tag.ToString.Split("/")
            Do
                If (sPath(0) <> "") And (sUserLevel1.ToLower() = "admin") Then
                    If ExecCT(sPath(0), "3") Then
                    Else
                    End If
                    Exit Do
                End If
                If (sPath(1) <> "") And (sUserLevel2.ToLower() = "admin") Then
                    If ExecCT(sPath(1), "3") Then
                    Else
                    End If
                    Exit Do
                End If
                If sPath(0) <> "" Then
                    If ExecCT(sPath(0), "3") Then
                    Else
                    End If
                    Exit Do
                End If
                If sPath(1) <> "" Then
                    If ExecCT(sPath(1), "3") Then
                    Else
                    End If
                    Exit Do
                End If

            Loop While False

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnP_Click(sender As Object, e As RoutedEventArgs) Handles btnP.Click
        If ExecCT(sender.Tag, "1") Then
        Else
        End If
    End Sub

    Private Sub btnC_Click(sender As Object, e As RoutedEventArgs) Handles btnC.Click
        If ExecCT(sender.Tag, "1") Then
        Else
        End If
    End Sub

    Private Sub btnB_Click(sender As Object, e As RoutedEventArgs) Handles btnB.Click
        If ExecCT(sender.Tag, "2") Then
        Else
        End If
    End Sub

    Private Sub btnT_Click(sender As Object, e As RoutedEventArgs) Handles btnT.Click
        If ExecCT(sender.Tag, "2") Then
        Else
        End If
    End Sub

    Private Sub btnH_Click(sender As Object, e As RoutedEventArgs) Handles btnH.Click
        If ExecCT(sender.Tag, "1") Then
        Else
        End If
    End Sub

    Private Sub btnW_Click(sender As Object, e As RoutedEventArgs) Handles btnW.Click
        If ExecCT(sender.Tag, "2") Then
        Else
        End If
    End Sub

    Private Sub btnG_Click(sender As Object, e As RoutedEventArgs) Handles btnG.Click
        If ExecCT(sender.Tag, "1") Then
        Else
        End If
    End Sub

    Private Sub btnK_Click(sender As Object, e As RoutedEventArgs) Handles btnK.Click
        If ExecCT(sender.Tag, "3") Then
        Else
        End If
    End Sub

    Private Sub btnL_Click(sender As Object, e As RoutedEventArgs) Handles btnL.Click
        If ExecCT(sender.Tag, "4") Then
        Else
        End If
    End Sub

    Private Sub btnS_Click(sender As Object, e As RoutedEventArgs) Handles btnS.Click
        If ExecCT(sender.Tag, "5") Then
        Else
        End If
    End Sub
#End Region

#Region "<<<<処理>>>>"
    Private Function ExecCT(ByVal sPath As String, Optional ByVal sArgc As String = "") As Boolean

        Dim bResult As Boolean = False

        Try
            Me.Focus()
            Call DoEvents()
            Try
                '' センターTen20xxプログラムを起動する
                If sPath <> "" Then
                    If Trim(Me.Tag) <> "" Then
                        sArgc &= " " & Trim(Me.Tag)
                    End If
                    Process.Start(sPath, sArgc)

                    bResult = True
                    Me.Close()

                End If

            Catch ex As Exception
                MessageBox.Show(MSG_ERR_004, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Call DeleteRegistry(sPath)
            End Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

        ExecCT = bResult

    End Function

    Private Function DeleteRegistry(ByVal sPath As String) As Boolean

        Dim bResult As Boolean = True
        Dim sTempPath As String = System.IO.Path.GetTempFileName()
        Dim proc As New Process
        Dim sFolder() As String = Nothing

        Try
            sFolder = System.IO.Path.GetDirectoryName(sPath).Split(System.IO.Path.DirectorySeparatorChar)
            Dim sValues As String() = {"JC_EDU\CT" & CTYEAR & "\" & sFolder(sFolder.GetLowerBound(0)), "InstallDir", ""}
            System.IO.File.WriteAllLines(sTempPath, sValues, System.Text.Encoding.GetEncoding("Shift_JIS"))
            With proc
                .StartInfo.FileName = System.IO.Path.Combine(My.Application.Info.DirectoryPath, TOOL_REGISTRY)
                .StartInfo.Arguments = """" & sTempPath & """"
                .Start()
                .WaitForExit()
                .Close()
            End With

        Catch ex As Exception
            bResult = False
            If Err.Number = 5 Then
                proc.Close()
            Else
                MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            End If
        End Try

        Try
            My.Computer.FileSystem.DeleteFile(sTempPath)

        Catch ex As Exception
            bResult = False
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            DeleteRegistry = bResult
        End Try

        If bResult Then
            Try
                Dim n As Integer = Array.IndexOf(pb_sCode, sFolder(sFolder.GetLowerBound(0)))
                Call EnableButton(n)

            Catch ex As Exception
            End Try
        End If

    End Function

    Private Sub EnableButton(ByVal nIndex As Integer)

        Try
            Dim bExist As Boolean
            Dim sPath As String = ""

            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & CTYEAR & "\" & pb_sNameEN(nIndex), RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        sPath = regKey.GetValue("InstallDir", "")
                        regKey.Close()
                    End If
                End Using
                baseKey.Close()
            End Using

            bExist = (sPath <> "")
            sPath = IIf(bExist, System.IO.Path.Combine(sPath, "CT" & CTYEAR & pb_sCode(nIndex) & ".exe"), "")

            Select Case pb_sCode(nIndex)
                Case "E"
                    btnE.Tag = sPath
                    btnE.IsEnabled = bExist
                Case "M"
                    btnM.Tag = sPath
                    btnM.IsEnabled = bExist
                Case "J"
                    btnJ.Tag = sPath
                    btnJ.IsEnabled = bExist
                Case "Y1"
                    btnX.Tag = sPath & "/"
                    'btnX.IsEnabled = bExist
                    btnC.Tag = sPath
                    btnC.IsEnabled = bExist
                    btnB.Tag = sPath
                    btnB.IsEnabled = bExist
                Case "Y2"
                    btnX.Tag &= sPath
                    btnX.IsEnabled = (btnX.Tag <> "/")
                    btnP.Tag = sPath
                    btnP.IsEnabled = bExist
                    btnT.Tag = sPath
                    btnT.IsEnabled = bExist
                Case "Z1"
                    btnH.Tag = sPath
                    btnH.IsEnabled = bExist
                    btnW.Tag = sPath
                    btnW.IsEnabled = bExist
                    btnK.Tag = sPath
                    btnK.IsEnabled = bExist
                    btnL.Tag = sPath
                    btnL.IsEnabled = bExist
                    btnS.Tag = sPath
                    btnS.IsEnabled = bExist
                Case "Z2"
                    btnG.Tag = sPath
                    btnG.IsEnabled = bExist
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

End Class
