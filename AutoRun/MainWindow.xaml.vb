Imports System.Reflection
Imports Microsoft.Win32

Class MainWindow

#Region "<<<< イベント処理 >>>>"
    Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Me.Title = Me.Title.Replace(KEY_REPLACE_CTYEAR, CTYEAR)

    End Sub

    Private Sub btnReadMe_Click(sender As Object, e As RoutedEventArgs) Handles btnReadMe.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim sFileName As String = "first.html"
            Dim sFilePath As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, "HtmlFiles", sFileName)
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

    Private Sub btnInstall_Click(sender As Object, e As RoutedEventArgs) Handles btnInstall.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim sSetupPath As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, "setup.exe")
            If Not System.IO.File.Exists(sSetupPath) Then
                MessageBox.Show(MSG_ERR_007, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
            Else
                Process.Start(sSetupPath)
                Me.Close()
                My.Application.Shutdown()
                'End
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnExcelLauncher_Click(sender As Object, e As RoutedEventArgs) Handles btnExcelLauncher.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim arguments As [String]() = Environment.GetCommandLineArgs()
            Dim sFileName As String = "launcher" & arguments(1) & ".xls"
            Dim sFilePath As String = System.IO.Path.Combine(System.IO.Path.GetPathRoot(My.Application.Info.DirectoryPath), sFileName)
            If Not System.IO.File.Exists(sFilePath) Then
                MessageBox.Show(MSG_ERR_004, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
            Else
                Process.Start(sFilePath)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnRefData_Click(sender As Object, e As RoutedEventArgs) Handles btnRefData.Click

        Try
            Dim ofd As OpenFileDialog = New OpenFileDialog

            With ofd

                .Filter = "すべて(*.*)|*.*"
                .RestoreDirectory = True
                .InitialDirectory = My.Application.Info.DirectoryPath
                If .ShowDialog = True Then
                    Process.Start(.FileName)
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnPDFManual_Click(sender As Object, e As RoutedEventArgs) Handles btnPDFManual.Click

        Try
            Me.Focus()
            Call DoEvents()

            Dim sFileName As String = "ManualCT" & CTYEAR.Substring(2) & ".pdf"
            Dim sFilePath As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, sFileName)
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

    Private Sub btnExit_Click(sender As Object, e As RoutedEventArgs) Handles btnExit.Click

        Me.Close()
        My.Application.Shutdown()
        'End

    End Sub
#End Region

#Region "<<<<処理>>>>"
#End Region

End Class
