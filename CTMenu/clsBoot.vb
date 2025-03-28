Imports System.Windows.Application

Public Class clsBoot

    Private Shared mutexObject As System.Threading.Mutex

    <STAThread()>
    Shared Sub main()

        Dim arguments As [String]() = Environment.GetCommandLineArgs()

        '多重起動の防止
        Dim sAppConstName As String = "Global\" & PROJECT_NAME
        Try
            mutexObject = New Threading.Mutex(False, sAppConstName)
        Catch ex As ApplicationException
            MessageBox.Show("CT" & CTYEAR & MSG_ERR_S001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Stop)
            Exit Sub
        End Try
        If mutexObject.WaitOne(10000, False) = True Then
            Dim app As Application = New Application
            Try
                With app
                    .StartupUri = New Uri("MainWindow.xaml", UriKind.Relative)
                    .Run()
                End With
            Catch ex As Exception
            Finally
                app = Nothing
            End Try
            mutexObject.ReleaseMutex()
        Else
            MessageBox.Show("CT" & CTYEAR & MSG_ERR_S001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Stop)
            Exit Sub
        End If
        mutexObject.Close()

    End Sub

End Class
