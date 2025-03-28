Imports System.ComponentModel
Imports System.Reflection

Public Class StartUpWindow

    Private fm As MainWindow = Nothing

    Private Sub StartUpWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Try
            Do
                Try
                    Dim sResumePath As String = System.IO.Path.Combine(CtCommonSettings.Instance.databaseDir, "Update", "resume")
                    Dim sValues As String() = IO.File.ReadAllLines(sResumePath, System.Text.Encoding.GetEncoding("Shift_JIS"))
                    System.IO.File.Delete(sResumePath)
                    If sValues.Length <> 2 Then
                        Exit Do
                    End If
                    If MessageBoxResult.No = MessageBox.Show("前回のアップデートが完了していません。今すぐ実行しますか？" & vbNewLine & vbNewLine &
                                                             "今すぐ実行する場合、" & PROJECT_LONGNAME & CTYEAR & "を終了します。" & vbNewLine & vbNewLine &
                                                             "ここで実行しない場合、再度Webアップデートを実行する必要があります。",
                                                             PROJECT_LONGNAME & CTYEAR, MessageBoxButton.YesNo, MessageBoxImage.Exclamation, MessageBoxResult.Yes) Then
                        Exit Do
                    End If
                    Dim psi As New System.Diagnostics.ProcessStartInfo
                    With psi
                        .UseShellExecute = True
                        .FileName = sValues(0)
                        .Arguments = sValues(1)
                        .Verb = "runas"
                        Try
                            System.Diagnostics.Process.Start(psi)
                            Me.Close()
                            Exit Sub
                        Catch ex As System.ComponentModel.Win32Exception
                            MessageBox.Show("アップデートは完了していません。" & vbNewLine & vbNewLine & "管理者アカウントのパスワードをご用意ください。" & vbNewLine & vbNewLine &
                                            PROJECT_LONGNAME & CTYEAR & "を起動します。",
                                            PROJECT_LONGNAME & CTYEAR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        End Try
                    End With
                Catch ex As Exception
                End Try
            Loop While False

            fm = New MainWindow

            Try
                Do
                    Call DoEvents()
                Loop Until (fm.IsLoaded)

            Catch ex As Exception
            Finally
            End Try

        Catch ex As Exception
        End Try

    End Sub

    Private Sub StartUpWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        fm = Nothing

    End Sub

    Private Sub btnMinimize_Click(sender As Object, e As RoutedEventArgs) Handles btnMinimize.Click

        Me.WindowState = WindowState.Minimized

    End Sub

End Class
