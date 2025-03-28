Imports System.ComponentModel
Imports System.Data
Imports System.Reflection

Public Class SucceedDBWindow

    Private pv_bWindowClose As Boolean = False
    Private pv_nPanelNum As Integer = 0

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

    End Sub

    Private Sub SucceedDBWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        '起動画面を閉じる
        My.Application.MainWindow.Visibility = Visibility.Collapsed

#If DEMO Then
        lblSubjectName.Content = PROJECT_LONGNAME & CTYEAR & " " & CTSettings.Instance.subjectNameJP & VERSION_DEMO
#Else
        lblSubjectName.Content = PROJECT_LONGNAME & CTYEAR & " " & CTSettings.Instance.subjectNameJP
#End If

        If "" <> pb_sOldIndexFileVersion Then
            lblFoundVer.Content = "[  " & pb_sOldProgramName & " Ver. " & pb_sOldIndexFileVersion & "  ]"
            lblSucceedType.Content = "( " & pb_sOldProgramName & " Ver. " & pb_sOldIndexFileVersion & " → " & PROJECT_LONGNAME & CTYEAR & " )"
        Else
            lblFoundVer.Content = "[  " & pb_sOldProgramName & "  ]"
            lblSucceedType.Content = "( " & pb_sOldProgramName & " → " & PROJECT_LONGNAME & CTYEAR & " )"
        End If

        pv_nPanelNum = 1
        Call PanelControl()

    End Sub

    Private Sub SucceedDBWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub PanelControl()

        Panel_1.Visibility = Visibility.Hidden
        Panel_2.Visibility = Visibility.Hidden
        Panel_3.Visibility = Visibility.Hidden
        Panel_4.Visibility = Visibility.Hidden

        Select Case pv_nPanelNum
            Case 1
                Panel_1.Visibility = Visibility.Visible
                btnForward.Content = "次へ"
                btnForward.IsEnabled = True
                btnBack.IsEnabled = False
            Case 2
                Panel_2.Visibility = Visibility.Visible
                btnForward.Content = "次へ"
                btnForward.IsEnabled = True
                btnBack.IsEnabled = True
            Case 3
                Panel_3.Visibility = Visibility.Visible
                btnForward.Content = "完了"
                btnForward.IsEnabled = True
                btnBack.IsEnabled = True
            Case 4
                Panel_4.Visibility = Visibility.Visible
                btnForward.Content = "完了"
                btnForward.IsEnabled = False
                btnBack.IsEnabled = False
        End Select

    End Sub

    Private Sub btnForward_Click(sender As Object, e As RoutedEventArgs) Handles btnForward.Click

        If pv_nPanelNum = 2 Then
            If chkFreeWord.IsChecked = False And
               chkHistory.IsChecked = False And
               chkBikou.IsChecked = False And
               chkMainMemo.IsChecked = False Then
                If MessageBoxResult.OK = MessageBox.Show("継承項目が選択されていません。" & vbNewLine &
                                                         "後から継承をやり直すことはできませんが、よろしいですか？" & vbNewLine & vbNewLine &
                                                         "設定をやり直す場合は[キャンセル]をクリックしてください。" & vbNewLine &
                                                         "このまま終了する場合は[ＯＫ]をクリックしてください。",
                                                         MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question) Then
                    pv_bWindowClose = True
                    Me.Close()
                End If
                Exit Sub
            End If
        End If

        If pv_nPanelNum = 3 Then
            pv_nPanelNum = 4
            Call PanelControl()
            Call UpdateNewDB()
            pv_bWindowClose = True
            Me.Close()
            Exit Sub
        End If

        pv_nPanelNum += 1
        Call PanelControl()

    End Sub

    Private Sub btnBack_Click(sender As Object, e As RoutedEventArgs) Handles btnBack.Click

        pv_nPanelNum -= 1
        Call PanelControl()

    End Sub

    Private Sub UpdateNewDB()

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim cmdDB As New OleDb.OleDbCommand
            Dim sSQL As String = ""

            Using oleCnOldDB As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する（旧DB）
                oleCnOldDB.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" &
                                              "Data Source=" & pb_sOldIndexFilePath & ";" &
                                              "Jet OLEDB:Database Password=" & DB_PASSWD & ";"


                Using oleCnNewDB As OleDb.OleDbConnection = New OleDb.OleDbConnection

                    '接続文字列を作成して接続を開始する（新DB）
                    oleCnNewDB.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" &
                                                  "Data Source=" & pb_sNewIndexFilePath & ";" &
                                                  "Jet OLEDB:Database Password=" & DB_PASSWD & ";"

                    oleCnNewDB.Open()
                    cmdDB.Connection = oleCnNewDB

                    'MainIndex の継承（備考が入力されている行のみ）
                    If Me.chkMainMemo.IsChecked Then

                        sSQL = "SELECT FileID,MondaiID,ExtraMemo" &
                                " FROM MainIndex" &
                               " WHERE RTRIM(ExtraMemo)<>''" &
                                 " AND ExtraMemo IS NOT NULL"

                        Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCnOldDB)

                            Dim dtSet As DataSet = New DataSet()
                            oleDa.Fill(dtSet)
                            With dtSet.Tables(0)
                                For n As Integer = 0 To .Rows.Count - 1
                                    If "" & .Rows(n).Item("ExtraMemo") = "" Then
                                        .Rows(n).Item("ExtraMemo") = " "
                                    End If
                                    sSQL = "UPDATE MainIndex" &
                                             " SET ExtraMemo='" & Replace("" & .Rows(n).Item("ExtraMemo"), "'", "''", , , CompareMethod.Text) & "'" &
                                           " WHERE FileID=" & .Rows(n).Item("FileID") &
                                             " AND MondaiID=" & .Rows(n).Item("MondaiID")
                                    cmdDB.CommandText = sSQL
                                    cmdDB.ExecuteNonQuery()
                                Next
                            End With

                        End Using

                    End If

                    'MainIndex の継承（メモが入力されている行のみ）
                    If Me.chkMainMemo.IsChecked Then

                        sSQL = "SELECT FileID,MondaiID,MainMemo" &
                                " FROM MainIndex" &
                               " WHERE RTRIM(MainMemo)<>''" &
                                 " AND MainMemo IS NOT NULL"

                        Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCnOldDB)

                            Dim dtSet As DataSet = New DataSet()
                            oleDa.Fill(dtSet)
                            With dtSet.Tables(0)
                                For n As Integer = 0 To .Rows.Count - 1
                                    If "" & .Rows(n).Item("MainMemo") = "" Then
                                        .Rows(n).Item("MainMemo") = " "
                                    End If
                                    sSQL = "UPDATE MainIndex" &
                                             " SET MainMemo='" & Replace("" & .Rows(n).Item("MainMemo"), "'", "''", , , CompareMethod.Text) & "'" &
                                           " WHERE FileID=" & .Rows(n).Item("FileID") &
                                             " AND MondaiID=" & .Rows(n).Item("MondaiID")
                                    cmdDB.CommandText = sSQL
                                    cmdDB.ExecuteNonQuery()
                                Next
                            End With

                        End Using

                    End If

                    'KeyIndex の継承
                    If Me.chkFreeWord.IsChecked Then

                        sSQL = "SELECT KeyID,KeyWord,KeyDate FROM KeyIndex"

                        Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCnOldDB)

                            Dim dtSet As DataSet = New DataSet()
                            oleDa.Fill(dtSet)
                            With dtSet.Tables(0)
                                For n As Integer = 0 To .Rows.Count - 1
                                    sSQL = "INSERT INTO KeyIndex VALUES(" &
                                               "" & .Rows(n).Item("KeyID") & "," &
                                               "'" & Replace("" & .Rows(n).Item("KeyWord"), "'", "''", , , CompareMethod.Text) & "'," &
                                               "'" & Format(CType("" & .Rows(n).Item("KeyDate"), Date), FORMAT_DATETIME) & "'" &
                                               ")"
                                    cmdDB.CommandText = sSQL
                                    cmdDB.ExecuteNonQuery()
                                Next
                            End With

                        End Using

                    End If

                    'TestLogIndex の継承
                    If Me.chkHistory.IsChecked Then

                        sSQL = "SELECT TestKey," &
                                      "TestID," &
                                      "Date," &
                                      "FileNo," &
                                      "MondaiID," &
                                      "NendoCode," &
                                      "NyushiInfo," &
                                      "Mondai," &
                                      "MondaiNo," &
                                      "FindItems," &
                                      "TestMemo," &
                                      "SetName" &
                                " FROM TestLogIndex"

                        Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCnOldDB)

                            Dim dtSet As DataSet = New DataSet()
                            oleDa.Fill(dtSet)
                            With dtSet.Tables(0)
                                For n As Integer = 0 To .Rows.Count - 1
                                    sSQL = "INSERT INTO TestLogIndex VALUES(" &
                                               "" & .Rows(n).Item("TestKey") & "," &
                                               "" & .Rows(n).Item("TestID") & "," &
                                               "'" & Format(CType("" & .Rows(n).Item("Date"), Date), FORMAT_DATETIME) & "'," &
                                               "'" & .Rows(n).Item("FileNo") & "'," &
                                               "" & .Rows(n).Item("MondaiID") & "," &
                                               "'" & .Rows(n).Item("NendoCode") & "'," &
                                               "'" & Replace("" & .Rows(n).Item("NyushiInfo"), "'", "''", , , CompareMethod.Text) & "'," &
                                               "'" & Replace("" & .Rows(n).Item("Mondai"), "'", "''", , , CompareMethod.Text) & "'," &
                                               "'" & Replace("" & .Rows(n).Item("MondaiNo"), "'", "''", , , CompareMethod.Text) & "'," &
                                               "'" & Replace("" & .Rows(n).Item("FindItems"), "'", "''", , , CompareMethod.Text) & "'," &
                                               "'" & Replace("" & .Rows(n).Item("TestMemo"), "'", "''", , , CompareMethod.Text) & "'," &
                                               "'" & Replace("" & .Rows(n).Item("SetName"), "'", "''", , , CompareMethod.Text) & "'" &
                                               ")"
                                    cmdDB.CommandText = sSQL
                                    cmdDB.ExecuteNonQuery()
                                Next
                            End With

                        End Using

                    End If

                    '接続を終了する（新DB）
                    oleCnNewDB.Close()

                End Using

                '接続を終了する（旧DB）
                oleCnOldDB.Close()

            End Using

            Me.Cursor = Nothing
            Call DoEvents()
            MessageBox.Show(MSG_006, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Information)

        Catch ex As Exception
            Me.Cursor = Nothing
            Call DoEvents()
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

End Class
