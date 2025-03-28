Public Class clsBoot

    Private Shared mutexObject As System.Threading.Mutex

    <STAThread()>
    Shared Sub main()

        If Not setSubjectCode() Then
            If MY_SUBJECT_CODE = "Y1" Then
                '理科の場合はコマンドライン引数が必要
                MessageBox.Show(PROJECT_LONGNAME & CTYEAR & "理科[" & CTSettings.Instance.subjectNameJP & "]の起動にはコマンドライン引数が必要です。" & vbNewLine & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 1 → 化学" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 2 → 生物" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 3 → 理科総合" & vbNewLine,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            ElseIf MY_SUBJECT_CODE = "Y2" Then
                '理科の場合はコマンドライン引数が必要
                MessageBox.Show(PROJECT_LONGNAME & CTYEAR & "理科[" & CTSettings.Instance.subjectNameJP & "]の起動にはコマンドライン引数が必要です。" & vbNewLine & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 1 → 物理" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 2 → 地学" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 3 → 理科総合" & vbNewLine,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            ElseIf MY_SUBJECT_CODE = "Z1" Then
                '社会の場合はコマンドライン引数が必要
                MessageBox.Show(PROJECT_LONGNAME & CTYEAR & "社会[" & CTSettings.Instance.subjectNameJP & "]の起動にはコマンドライン引数が必要です。" & vbNewLine & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 1 → 日本史" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 2 → 世界史" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 3 → 公共" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 4 → 政治経済" & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 5 → 倫理" & vbNewLine,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            ElseIf MY_SUBJECT_CODE = "Z2" Then
                '社会の場合はコマンドライン引数が必要
                MessageBox.Show(PROJECT_LONGNAME & CTYEAR & "社会[" & CTSettings.Instance.subjectNameJP & "]の起動にはコマンドライン引数が必要です。" & vbNewLine & vbNewLine &
                                PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE & " 1 → 地理" & vbNewLine,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            End If
            Exit Sub
        End If

        '多重起動の防止
        Dim sAppConstName As String = "Global\" & PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE
        Try
            mutexObject = New Threading.Mutex(False, sAppConstName)
        Catch ex As ApplicationException
            MessageBox.Show(PROJECT_NAME & CTYEAR & CTSettings.Instance.subjectNameJP & MSG_ERR_S003, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Stop)
            Exit Sub
        End Try
        If mutexObject.WaitOne(10000, False) = True Then
            Dim app As Application = New Application
            Try
                With app
                    '.StartupUri = New Uri("MainWindow.xaml", UriKind.Relative)
                    .StartupUri = New Uri("StartUpWindow.xaml", UriKind.Relative)
                    .InitializeComponent()
                    .Run()
                End With
            Catch ex As Exception
            Finally
                app = Nothing
            End Try
            mutexObject.ReleaseMutex()
        Else
            MessageBox.Show(PROJECT_NAME & CTYEAR & CTSettings.Instance.subjectNameJP & MSG_ERR_S003, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Stop)
            Exit Sub
        End If
        mutexObject.Close()

    End Sub

End Class
