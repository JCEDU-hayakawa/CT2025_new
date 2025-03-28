Imports System.Runtime.InteropServices
Imports Microsoft.Win32
Imports System.ComponentModel
Imports Ionic.Zip
Imports Ionic.Zlib

Public Class frmConfirm2nd

    <DllImport("USER32.DLL")> Private Shared Function _
        GetSystemMenu(ByVal hWnd As IntPtr, ByVal bRevert As Integer) As IntPtr
    End Function
    <DllImport("USER32.DLL")> Private Shared Function _
        RemoveMenu(ByVal hMenu As IntPtr, ByVal nPosition As Integer, ByVal wFlags As Integer) As Integer
    End Function

    ' [閉じる]ボタンを無効化するための値
    Private Shared SC_CLOSE As Integer = &HF060
    Private Shared MF_BYCOMMAND As Integer = &H0
    ' [終了]ボタンが押されたかどうかの終了フラグ
    Private bFinished As Boolean = False

    Private bBusy As Boolean = False        ' True；インストール中、False；待機中
    Private preCursor As Cursor

    Public Sub New()

        ' この呼び出しは、Windows フォーム デザイナで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        ' コントロールボックスの[閉じる]ボタンの無効化
        Dim hMenu As IntPtr = GetSystemMenu(Me.Handle, 0)
        RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND)

    End Sub

    Private Sub frmConfirm2nd_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        ' 終了フラグがセットされていない場合、フォームが閉じられるのを阻止
        If bFinished = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub frmConfirm2nd_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.Owner.Visible = False
        Me.Text = MY_TITLE & " " & Me.Text
        Me.Activate()

    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click

        If Not bBusy Then
            lblCaption.Text = "アップデートを行っています。"
            Application.UseWaitCursor = Not Application.UseWaitCursor
            bBusy = True
            btnOK.Enabled = False
            btnCancel.Enabled = True
            lblProgress1.Text = ""
            lblProgress1.Visible = True
            lblProgress2.Text = ""
            lblProgress2.Visible = True
            ProgressBar1.Visible = True
            BackgroundWorker1.RunWorkerAsync()
        End If

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        If Not bBusy Then
            CType(Me.Owner, frmMain).sResult = RESULT_CANCEL
            bFinished = True
            Me.Close()
        Else
            ''CType(Me.Owner, frmMain).sResult = RESULT_OK
            'bFinished = True
            'Me.Close()
            BackgroundWorker1.CancelAsync()
        End If

    End Sub

    Dim worker As BackgroundWorker
    Dim swTotal As Stopwatch
    Dim sOverwriteMode As String
    Dim bIsCancel As Boolean
    Private Sub BackgroundWorker1_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        worker = CType(sender, BackgroundWorker)

        swTotal = New Stopwatch
        swTotal.Start()

        Try
            Using zip = New Ionic.Zip.ZipFile(System.Text.Encoding.GetEncoding("shift_jis"))

                AddHandler zip.ExtractProgress, AddressOf zip_ExtractProgress
                With zip
                    .Initialize(SAVE_ZIPNAME)
                    '.AlternateEncoding = System.Text.Encoding.GetEncoding("shift_jis")
                    .Password = SAVE_PASSWORD
                    '.ExtractExistingFile = ExtractExistingFileAction.InvokeExtractProgressEvent
                    .FlattenFoldersOnExtract = True
                End With

                Dim bInstallMDB As Boolean = False
                Dim sTarget As String = ""
                sOverwriteMode = ""
                bIsCancel = False
                nExtractTotal = zip.Entries.Count
                nExtractCount = 0
                Dim entry As ZipEntry
                For index As Long = 0 To zip.Entries.Count - 1
                    entry = zip.Entries(index)
                    If worker.CancellationPending Or bIsCancel Then
                        e.Cancel = True
                        Return
                    End If
                    If (4 < entry.FileName.Length) And (Not entry.IsDirectory) Then
                        If System.IO.Path.GetExtension(entry.FileName).ToLower = ".mdb" Then        ' mdb
                            sTarget = DBDIR_PATH & IsAppendSeparator(DBDIR_PATH)
                            entry.Extract(sTarget, ExtractExistingFileAction.OverwriteSilently)
                            bInstallMDB = True
                        ElseIf 1 = InStr(entry.FileName.ToLower, "template/") Then                  ' テンプレート
                            entry.FileName = entry.FileName.Substring("template/".Length)
                            sTarget = TEMPDIR_PATH & IsAppendSeparator(TEMPDIR_PATH) & System.IO.Path.GetDirectoryName(entry.FileName).Replace("/", System.IO.Path.DirectorySeparatorChar)
                            Select Case sOverwriteMode
                                Case MODE_OVERWRITE, MODE_OVERWRITEEVER
                                    entry.Extract(sTarget, ExtractExistingFileAction.OverwriteSilently)
                                Case MODE_BACKUP, MODE_BACKUPEVER
                                    Call FileBackUp(System.IO.Path.Combine(sTarget, entry.FileName.Replace("/", System.IO.Path.DirectorySeparatorChar)))
                                    entry.Extract(sTarget, ExtractExistingFileAction.OverwriteSilently)
                                Case MODE_SKIP, MODE_SKIPEVER
                                    entry.Extract(sTarget, ExtractExistingFileAction.DoNotOverwrite)
                                Case Else
                                    entry.Extract(sTarget, ExtractExistingFileAction.InvokeExtractProgressEvent)
                            End Select
                        ElseIf 1 = InStr(entry.FileName.ToLower, "ichitaro/") Or _
                               1 = InStr(entry.FileName.ToLower, "info/") Or _
                               1 = InStr(entry.FileName.ToLower, "pdf/") Or _
                               1 = InStr(entry.FileName.ToLower, "txt/") Or _
                               1 = InStr(entry.FileName.ToLower, "txt0/") Or _
                               1 = InStr(entry.FileName.ToLower, "word/") Or _
                               1 = InStr(entry.FileName.ToLower, "voice/") Then                     ' 問題データ
                            sTarget = DATADIR_PATH & IsAppendSeparator(DATADIR_PATH) & System.IO.Path.GetDirectoryName(entry.FileName).Replace("/", System.IO.Path.DirectorySeparatorChar)
                            Select Case sOverwriteMode
                                Case MODE_OVERWRITE, MODE_OVERWRITEEVER
                                    entry.Extract(sTarget, ExtractExistingFileAction.OverwriteSilently)
                                Case MODE_BACKUP, MODE_BACKUPEVER
                                    Call FileBackUp(System.IO.Path.Combine(sTarget, System.IO.Path.GetFileName(entry.FileName)))
                                    entry.Extract(sTarget, ExtractExistingFileAction.OverwriteSilently)
                                Case MODE_SKIP, MODE_SKIPEVER
                                    entry.Extract(sTarget, ExtractExistingFileAction.DoNotOverwrite)
                                Case Else
                                    entry.Extract(sTarget, ExtractExistingFileAction.InvokeExtractProgressEvent)
                            End Select
                        Else                                                                        ' その他のファイル
                            sTarget = PGDIR_PATH & IsAppendSeparator(PGDIR_PATH) & System.IO.Path.GetDirectoryName(entry.FileName).Replace("/", System.IO.Path.DirectorySeparatorChar)
                            If System.IO.Path.GetFileName(entry.FileName).ToLower = System.IO.Path.GetFileName(Application.ExecutablePath).ToLower Then
                                sTarget &= (IsAppendSeparator(sTarget) & "ToDo\")
                                bUpdateOwn = True
                            End If
                            entry.Extract(sTarget & System.IO.Path.DirectorySeparatorChar, ExtractExistingFileAction.OverwriteSilently)
                        End If
                        Debug.WriteLine("[" & entry.FileName & "] → [" & sTarget & "]")
                    Else
                        nExtractCount += 1
                    End If
                Next

                If bInstallMDB Then
                    Process.Start(PGDIR_PATH & IsAppendSeparator(PGDIR_PATH) & "caclsmdb.exe", MYSUBJECT_CD & " " & MYPRODUCT_YEAR)
                End If

            End Using

            Dim regKey As RegistryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\JC_EDU\" & PROJECT_NAME & MYPRODUCT_YEAR & "\" & MYSUBJECT_NAME & "\INFO", RegistryKeyPermissionCheck.ReadWriteSubTree)
            regKey.SetValue("ProductVersion", MYPRODUCT_VER, RegistryValueKind.String)
            regKey.Close()

            If bUpdateOwn Then

            End If

            e.Result = RESULT_COMPLETE

        Catch ex As Exception

            e.Result = ex.Message.ToString
            'e.Result = RESULT_ERROR

        End Try

    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(ByVal sender As Object, ByVal e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged

        ProgressBar1.Value = e.ProgressPercentage

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        swTotal.Stop()

        Application.UseWaitCursor = Not Application.UseWaitCursor

        If e.Cancelled Then
            MsgBox("キャンセルされました。", MsgBoxStyle.OkOnly + MsgBoxStyle.Information, MY_TITLE)
            lblCaption.Text = "アップデートを開始します。" & vbCrLf & "アップデートする合計サイズによって時間がかかる場合がございます。" & vbCrLf & "よろしいですか？"
            bBusy = False
            btnOK.Enabled = True
            lblProgress1.Text = ""
            lblProgress1.Visible = False
            lblProgress2.Text = ""
            lblProgress2.Visible = False
            ProgressBar1.Visible = False
            ProgressBar1.Value = 0
            Exit Sub
        End If

        Select Case e.Result.ToString
            Case RESULT_COMPLETE
                Invoke(New Progress1ShowDelegate(AddressOf Progress1Show), New Object() {1, 1})
                MsgBox("アップデート完了しました。", MsgBoxStyle.OkOnly + MsgBoxStyle.Information, MY_TITLE)
                CType(Me.Owner, frmMain).sResult = RESULT_OK
            Case Else
                MsgBox(e.Result.ToString, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, MY_TITLE)
                'MsgBox("アップデート中にエラーが発生しました。", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, MY_TITLE)
                CType(Me.Owner, frmMain).sResult = RESULT_ERROR
        End Select

        bFinished = True
        Me.Close()

    End Sub

    Private Sub Progress1Show(ByVal nEntriesSaved As Integer, ByVal nEntriesTotal As Integer)

        Dim ts As TimeSpan = New TimeSpan(0, 0, ((swTotal.ElapsedMilliseconds \ 1000) * nEntriesTotal \ nEntriesSaved) - (swTotal.ElapsedMilliseconds \ 1000))
        lblProgress1.Text = "残り時間：　" & ts.ToString

    End Sub

    Private Sub Progress2Show()

        Dim ts As TimeSpan = New TimeSpan(0, 0, (swTotal.ElapsedMilliseconds \ 1000))
        lblProgress2.Text = "経過時間：　" & ts.ToString

    End Sub

    Sub CancelEnabled()

        Me.btnCancel.Enabled = True

    End Sub

    Sub CancelDisabled()

        Me.btnCancel.Enabled = False

    End Sub

    Delegate Sub Progress1ShowDelegate(ByVal nEntriesSaved As Integer, ByVal nEntriesTotal As Integer)
    Delegate Sub Progress2ShowDelegate()
    Delegate Sub CancelEnabledDelegate()
    Delegate Sub CancelDisabledDelegate()
    Dim nExtractTotal As Integer
    Dim nExtractCount As Integer
    Private Sub zip_ExtractProgress(ByVal sender As Object, ByVal e As Ionic.Zip.ExtractProgressEventArgs)

        Select Case e.EventType

            Case ZipProgressEventType.Extracting_ExtractEntryWouldOverwrite
                Invoke(New CancelDisabledDelegate(AddressOf CancelDisabled))
                Dim filePath As String = System.IO.Path.Combine(e.ExtractLocation, System.IO.Path.GetFileName(e.CurrentEntry.FileName))
                Dim fow As New frmOverwrite
                fow.sMessage = "'" & filePath & "'はすでに存在します。" & vbCrLf & vbCrLf & "処理を指定してください。"
                fow.ShowDialog()
                Select Case pb_sResult
                    Case MODE_OVERWRITE
                        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.OverwriteSilently
                    Case MODE_OVERWRITEEVER
                        sOverwriteMode = MODE_OVERWRITEEVER
                        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.OverwriteSilently
                    Case MODE_BACKUP
                        Call FileBackUp(filePath)
                        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.OverwriteSilently
                    Case MODE_BACKUPEVER
                        sOverwriteMode = MODE_BACKUPEVER
                        Call FileBackUp(filePath)
                        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.OverwriteSilently
                    Case MODE_SKIP
                        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.DoNotOverwrite
                    Case MODE_SKIPEVER
                        sOverwriteMode = MODE_SKIPEVER
                        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.DoNotOverwrite
                    Case RESULT_CANCEL
                        bIsCancel = True
                        e.Cancel = True
                End Select
                'Select Case MsgBox("'" & filePath & "'はすでに存在します。" & vbCrLf & _
                '                   "[はい] 上書き　[いいえ] スキップ　[キャンセル] インストール中止", _
                '                   MsgBoxStyle.YesNoCancel + MsgBoxStyle.Question, MY_TITLE & "（上書きの確認）")
                '    Case MsgBoxResult.Yes
                '        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.OverwriteSilently
                '    Case MsgBoxResult.No
                '        e.CurrentEntry.ExtractExistingFile = Ionic.Zip.ExtractExistingFileAction.DoNotOverwrite
                '    Case MsgBoxResult.Cancel
                '        bIsCancel = True
                '        e.Cancel = True
                'End Select
                Invoke(New CancelEnabledDelegate(AddressOf CancelEnabled))

            Case ZipProgressEventType.Extracting_BeforeExtractEntry
                nExtractCount += 1

            Case ZipProgressEventType.Extracting_AfterExtractEntry
                Console.WriteLine("--> {0}/{1}", nExtractCount, nExtractTotal)
                Dim percentage As Integer = CInt(nExtractCount * 100 / nExtractTotal)
                worker.ReportProgress(percentage)

                If 0 < nExtractCount AndAlso (nExtractCount Mod 10) = 0 Then
                    Invoke(New Progress1ShowDelegate(AddressOf Progress1Show), New Object() {nExtractCount, nExtractTotal})
                End If
                Invoke(New Progress2ShowDelegate(AddressOf Progress2Show))

        End Select

    End Sub

    Private Sub FileBackUp(ByVal sPathName As String)
        Dim iCount As Integer
        Dim sCount As String
        Try
            iCount = 1
            sCount = Microsoft.VisualBasic.Right("00" & iCount.ToString, 3)
            Do While Dir(sPathName & "." & sCount) <> ""
                iCount += 1
                sCount = Microsoft.VisualBasic.Right("00" & iCount.ToString, 3)
            Loop
            System.IO.File.SetAttributes(sPathName, IO.FileAttributes.Normal)
            System.IO.File.Copy(sPathName, sPathName & "." & sCount)
        Catch ex As Exception
        End Try
    End Sub

End Class