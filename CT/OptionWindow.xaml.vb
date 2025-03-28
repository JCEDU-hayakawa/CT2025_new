Imports System.ComponentModel
Imports System.Reflection
Imports Microsoft.Win32
Imports Microsoft.WindowsAPICodePack.Dialogs

Public Class OptionWindow

    Private pv_bWindowClose As Boolean = False

#Region "<<<< イベント処理 >>>>"
    Private Sub OptionWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Try
            Dim wnc As New WindowNotClose
            wnc.DisabledCloseButton(Me)

            pb_bChangeConfigFlag = False
            pb_bChangeConfigFlag2 = False

            With CtCommonSettings.Instance

                txtDataDir.Text = .dataDir

                chkUseProxy.IsChecked = .useProxy
                txtProxyURL.Text = .proxyURL
                txtProxyPort.Text = .proxyPort

            End With

            With CTUserSettings.Instance

                rdoWord.IsChecked = (.initDocApp.ToLower = DOCAPP_WORD.ToLower)
                rdoIchitaro.IsChecked = (.initDocApp.ToLower = DOCAPP_ICHITARO.ToLower)
                rdoAuto.IsChecked = (.testMakeOption.ToLower = TESTMAKE_AUTO.ToLower)
                rdoManual.IsChecked = (.testMakeOption.ToLower = TESTMAKE_MANUAL.ToLower)

                If MY_SUBJECT_CODE = "M" Or
                   MY_SUBJECT_CODE = "Y1" Or
                   MY_SUBJECT_CODE = "Y2" Then
                    rdoIchitaro.IsEnabled = False
                Else
                    rdoIchitaro.IsEnabled = True
                End If
                If rdoWord.IsEnabled = False And
                   rdoIchitaro.IsEnabled = False Then
                    gboxOptionWpApp.IsEnabled = False
                End If

                Call SetPaperSizeList(lboxPaperFormat, .initDocApp)
                lboxPaperFormat.SelectedIndex = 0
                For nIndex As Integer = 0 To lboxPaperFormat.Items.Count - 1
                    If .defTemplate = lboxPaperFormat.Items.Item(nIndex) Then
                        lboxPaperFormat.SelectedIndex = nIndex
                        Exit For
                    End If
                Next

                Select Case .testMakeOrder
                    Case 0
                        rdoKougo.IsChecked = True
                    Case 1
                        rdoToiSonota.IsChecked = True
                    Case 2
                        rdoBetubetu.IsChecked = True
                End Select

                chkHistory.IsChecked = (.testMakeHistory.ToLower = TESTMAKE_HISTORYYES.ToLower)

                If .testOutPutInfo <> "" Then
                    chkOPutToi.IsChecked = (.testOutPutInfo.Substring(0, 1) = "1")
                    chkOPutAns.IsChecked = (.testOutPutInfo.Substring(1, 1) = "1")
                    chkOPutExp.IsChecked = (.testOutPutInfo.Substring(2, 1) = "1")
                    chkOPutFileNo.IsChecked = (.testOutPutInfo.Substring(3, 1) = "1")
                    chkOPutNendo.IsChecked = (.testOutPutInfo.Substring(4, 1) = "1")
                    chkOPutSetumon.IsChecked = (.testOutPutInfo.Substring(5, 1) = "1")
                    chkOPutTangen.IsChecked = (.testOutPutInfo.Substring(6, 1) = "1")
                    chkOPutMemo.IsChecked = (.testOutPutInfo.Substring(7, 1) = "1")
                    chkOPutJoken.IsChecked = (.testOutPutInfo.Substring(8, 1) = "1")
                    chkOPutBunrui.IsChecked = (.testOutPutInfo.Substring(9, 1) = "1")
                    chkOPutBikou.IsChecked = (.testOutPutInfo.Substring(10, 1) = "1")
                End If

                chkMetaCharAsterisk.IsChecked = (.metaCharAsterisk = True)

                rdoUpdateAuto.IsChecked = (.updateMode <= 2)
                rdoUpdateManual.IsChecked = (2 < .updateMode)
                Select Case .updateMode
                    Case 0
                        rdoUpdateDay.IsChecked = True
                    Case 1
                        rdoUpdateWeek.IsChecked = True
                    Case 2
                        rdoUpdateMonth.IsChecked = True
                End Select

                chkUpdateTest.IsChecked = .updateTest

                If .userLevel.ToLower <> USERLEVEL_ADMIN.ToLower Then
                    .userLevel = USERLEVEL_NORMAL
                End If

            End With

            'コンピュータの管理者以外は、データフォルダの変更不可
            If CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_NORMAL.ToLower Then

                txtDataDir.IsEnabled = False : btnDataDirEdit.IsEnabled = False
                gboxProxy.IsEnabled = False
                chkUpdateTest.Visibility = Visibility.Hidden

            End If

#If DEMO Then
            gboxUpdateCheck.IsEnabled = False
            gboxProxy.IsEnabled = False
#End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub OptionWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        'If pv_bWindowClose = True Then
        '    e.Cancel = False
        'Else
        '    e.Cancel = True
        'End If

    End Sub

    Private Sub btnOK_Click(sender As Object, e As RoutedEventArgs) Handles btnOK.Click

        Try
            sender.Cursor = Cursors.Wait
            sender.IsEnabled = False
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            If CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_ADMIN.ToLower Then

                If IsFolderExist() Then
                    If txtDataDir.Text.Trim.ToLower <> CtCommonSettings.Instance.dataDir.ToLower Then
                        pb_bChangeConfigFlag2 = True
                    End If
                Else
                    sender.Cursor = Nothing
                    sender.IsEnabled = True
                    Me.Cursor = Nothing
                    TabCtrOption.SelectedIndex = 0
                    MessageBox.Show(MSG_ERR_017, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    txtDataDir.Focus()
                    Exit Sub
                End If

                If chkUseProxy.IsChecked = True Then
                    If Trim(txtProxyURL.Text) <> "" Then
                        Dim proxyURI As Uri
                        Try
                            proxyURI = New Uri("http://" & txtProxyURL.Text.Trim & IIf(txtProxyPort.Text.Trim <> "", ":" & txtProxyPort.Text.Trim, ""))
                            Dim test As New Net.WebProxy(proxyURI)
                        Catch ex As Exception
                            sender.Cursor = Nothing
                            sender.IsEnabled = True
                            Me.Cursor = Nothing
                            TabCtrOption.SelectedIndex = 3
                            MessageBox.Show(MSG_ERR_018, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            txtProxyURL.Focus()
                            Exit Sub
                        End Try
                    Else
                        sender.Cursor = Nothing
                        sender.IsEnabled = True
                        Me.Cursor = Nothing
                        TabCtrOption.SelectedIndex = 3
                        MessageBox.Show(MSG_ERR_018, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        txtProxyURL.Focus()
                        Exit Sub
                    End If
                End If

            End If

            'テスト出力情報「問題」「解答」「解説」いずれかのチェックを必須とする
            If chkOPutToi.IsChecked = False And
               chkOPutAns.IsChecked = False And
               chkOPutExp.IsChecked = False Then
                sender.Cursor = Nothing
                sender.IsEnabled = True
                Me.Cursor = Nothing
                TabCtrOption.SelectedIndex = 2
                MessageBox.Show(MSG_ERR_019, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            End If

            Dim typObject As SET_OPTION = Nothing
            With typObject

                .rdoWord = rdoWord
                .rdoIchitaro = rdoIchitaro
                .lboxPaperFormat = lboxPaperFormat

                .rdoUnitChuu = rdoUnitChuu
                .rdoUnitDai = rdoUnitDai
                .chkOPutToi = chkOPutToi
                .chkOPutAns = chkOPutAns
                .chkOPutExp = chkOPutExp
                .chkOPutBikou = chkOPutBikou
                .chkOPutFileNo = chkOPutFileNo
                .chkOPutNendo = chkOPutNendo
                .chkOPutSetumon = chkOPutSetumon
                .chkOPutTangen = chkOPutTangen
                .chkOPutMemo = chkOPutMemo
                .chkOPutJoken = chkOPutJoken
                .chkOPutBunrui = chkOPutBunrui
                .rdoKougo = rdoKougo
                .rdoToiSOnota = rdoToiSonota
                .rdoBetubetu = rdoBetubetu
                .chkHistory = chkHistory

                .chkMetaCharAsterisk = chkMetaCharAsterisk

                .rdoUpdateAuto = rdoUpdateAuto
                .rdoUpdateDay = rdoUpdateDay
                .rdoUpdateWeek = rdoUpdateWeek
                .rdoUpdateMonth = rdoUpdateMonth
                .rdoUpdateManual = rdoUpdateManual
                .chkUseProxy = chkUseProxy
                .txtProxyURL = txtProxyURL
                .txtProxyPort = txtProxyPort
                .chkUpdateTest = chkUpdateTest

                '以下はオプションダイアログのみ
                .txtDataDir = txtDataDir
                .rdoAuto = rdoAuto
                .rdoManual = rdoManual

            End With

            Call SaveCTSetting(typObject)

            If pb_bConfigWriteSuccess = True Then
                pv_bWindowClose = True
                Me.Close()
            End If

        Catch ex As Exception
            sender.Cursor = Nothing
            sender.IsEnabled = True
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            sender.Cursor = Nothing
            sender.IsEnabled = True
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As RoutedEventArgs) Handles btnCancel.Click

        pb_bChangeConfigFlag = False
        pb_bChangeConfigFlag2 = False

        pv_bWindowClose = True
        Me.Close()

    End Sub
#End Region

#Region "<<<< データフォルダ イベント処理 >>>>"
    Private Sub btnDataDirEdit_Click(sender As Object, e As RoutedEventArgs) Handles btnDataDirEdit.Click
        Dim sTemp As String = OpenCommonDialog(txtDataDir.Text)
        If sTemp <> "" Then
            txtDataDir.Text = sTemp
        End If
    End Sub
#End Region

#Region "<<<< データフォルダ >>>>"
    Private Function OpenCommonDialog(ByVal sCurrentDir As String) As String

        OpenCommonDialog = ""

        Try
            Using dialog = New CommonOpenFileDialog("問題データフォルダを指定してください")

                With dialog
                    .IsFolderPicker = True
                    .InitialDirectory = sCurrentDir
                    .AddToMostRecentlyUsedList = False
                    .AllowNonFileSystemItems = False
                    .DefaultDirectory = sCurrentDir
                    .EnsureFileExists = True
                    .EnsurePathExists = True
                    .EnsureReadOnly = False
                    .EnsureValidNames = True
                    .ShowPlacesList = True
                    .ShowHiddenItems = False
                    .Multiselect = False
                    If .ShowDialog() = CommonFileDialogResult.Ok Then
                        OpenCommonDialog = .FileName
                    End If
                End With

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Activate()
        End Try

    End Function

    Private Function IsFolderExist() As Boolean

        IsFolderExist = False

        Try
            Dim sNendoDir As String = "XF000"  ' 2025年度

            Dim sDataDirTXT As String = ""
            Dim sDataDirPDF As String = ""
            Dim sDataDirWORD As String = ""
            Dim sDataDirICHITARO As String = ""
            Dim sDataDirINFO As String = ""

            sDataDirTXT = System.IO.Path.Combine(Trim(txtDataDir.Text), "TXT", CTSettings.Instance.subjectNameSubCD, sNendoDir)
            sDataDirPDF = System.IO.Path.Combine(Trim(txtDataDir.Text), "PDF", CTSettings.Instance.subjectNameSubCD, sNendoDir)
            sDataDirWORD = System.IO.Path.Combine(Trim(txtDataDir.Text), "WORD", CTSettings.Instance.subjectNameSubCD, sNendoDir)
            sDataDirICHITARO = System.IO.Path.Combine(Trim(txtDataDir.Text), "ICHITARO", CTSettings.Instance.subjectNameSubCD, sNendoDir)
            sDataDirINFO = System.IO.Path.Combine(Trim(txtDataDir.Text), "INFO", CTSettings.Instance.subjectNameSubCD, sNendoDir)

            If System.IO.Directory.Exists(sDataDirTXT) = True Or
               System.IO.Directory.Exists(sDataDirPDF) = True Or
               System.IO.Directory.Exists(sDataDirWORD) = True Or
               System.IO.Directory.Exists(sDataDirICHITARO) = True Or
               System.IO.Directory.Exists(sDataDirINFO) = True Then
                IsFolderExist = True
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function
#End Region

#Region "<<<< ワープロ・テスト作成 イベント処理>>>>"
    Private Sub rdoWord_Checked(sender As Object, e As RoutedEventArgs) Handles rdoWord.Checked
        Call SetPaperSizeList(lboxPaperFormat, DOCAPP_WORD)
    End Sub

    Private Sub rdoIchitaro_Checked(sender As Object, e As RoutedEventArgs) Handles rdoIchitaro.Checked
        Call SetPaperSizeList(lboxPaperFormat, DOCAPP_ICHITARO)
    End Sub

    Private Sub btnAddTemplate_Click(sender As Object, e As RoutedEventArgs) Handles btnAddTemplate.Click

        Try
            Dim ofd As OpenFileDialog = New OpenFileDialog

            With ofd

                .FileName = ""
                .InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                If rdoWord.IsChecked Then
                    .Filter = "Wordのﾃﾝﾌﾟﾚｰﾄ(*.dot;*.dotx)|*.dot;*.dotx"
                Else
                    .Filter = "一太郎のﾃﾝﾌﾟﾚｰﾄ(*.jtt;*.jttc)|*.jtt;*.jttc"
                End If
                .Title = "追加するテンプレートを選択してください"
                .RestoreDirectory = True
                .CheckFileExists = True
                .CheckPathExists = True
                .Multiselect = True

                If .ShowDialog(Me) = True Then
                    For Each d As String In .FileNames
                        Console.WriteLine(d)
                        If Not System.IO.File.Exists(d) Then
                            Exit Sub
                        Else
                            Select Case IO.Path.GetExtension(d)
                                Case ".dot", ".dotx"
                                    If rdoWord.IsChecked Then
                                        Try
                                            My.Computer.FileSystem.CopyFile(d, System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                                      DOCAPP_WORD,
                                                                                                      System.IO.Path.GetFileName(d)),
                                                                            FileIO.UIOption.AllDialogs, FileIO.UICancelOption.DoNothing)
                                        Catch ex As Exception
                                        End Try
                                    End If
                                Case ".jtt", ".jttc"
                                    If rdoIchitaro.IsChecked Then
                                        Try
                                            My.Computer.FileSystem.CopyFile(d, System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                                      DOCAPP_ICHITARO,
                                                                                                      System.IO.Path.GetFileName(d)),
                                                                            FileIO.UIOption.AllDialogs, FileIO.UICancelOption.DoNothing)
                                        Catch ex As Exception
                                        End Try
                                    End If
                                Case Else
                                    Exit Sub
                            End Select
                        End If
                    Next
                    If rdoWord.IsChecked Then
                        SetPaperSizeList(lboxPaperFormat, DOCAPP_WORD)
                    Else
                        SetPaperSizeList(lboxPaperFormat, DOCAPP_ICHITARO)
                    End If
                    With lboxPaperFormat
                        .SelectedIndex = 0
                        If Not IsNothing(CTUserSettings.Instance.defTemplate) Then
                            For nCount As Integer = 0 To .Items.Count - 1
                                If CTUserSettings.Instance.defTemplate = .Items.Item(nCount) Then
                                    .SelectedIndex = nCount
                                    Exit For
                                End If
                            Next
                        End If
                    End With
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxPaperFormat_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lboxPaperFormat.SelectionChanged

        Dim bEnabled As Boolean = False

        Try
            If Not IsNothing(CTUserSettings.Instance.defTemplate) Then

                Dim sSelectItem As String = lboxPaperFormat.SelectedItem
                If Not IsNothing(sSelectItem) Then
                    If CTUserSettings.Instance.defTemplate = sSelectItem Then
                    Else
                        For Each s As String In pv_csSystemTemplate
                            If rdoWord.IsChecked Then
                                If (s & ".dot").ToLower = sSelectItem.ToLower Then
                                    Exit For
                                End If
                            Else
                                If (s & ".jtt").ToLower = sSelectItem.ToLower Then
                                    Exit For
                                End If
                            End If
                        Next
                        bEnabled = True
                    End If
                End If

                Dim sPaperImage As String = System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir, System.IO.Path.GetFileNameWithoutExtension(sSelectItem) & ".BMP")
                If System.IO.File.Exists(sPaperImage) = False Then
                    sPaperImage = System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir, PAPERFORMAT_OTHER)
                End If
                Dim bi As New BitmapImage
                With bi
                    .BeginInit()
                    .CacheOption = BitmapCacheOption.OnLoad
                    .UriSource = New Uri(sPaperImage)
                    .EndInit()
                End With
                imgPaperFormat.Source = bi

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            ContextMenuPaperFormat_Delete.IsEnabled = bEnabled
        End Try

    End Sub

    Private Sub ContextMenuPaperFormat_Delete_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuPaperFormat_Delete.Click

        Try
            Dim sItem As String = lboxPaperFormat.SelectedItem

            If MessageBox.Show("本当に「" & sItem & "」を削除しますか？", MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel) = MessageBoxResult.OK Then

                If rdoWord.IsChecked Then
                    Try
                        My.Computer.FileSystem.DeleteFile(System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                 DOCAPP_WORD,
                                                                                 sItem),
                                                          FileIO.UIOption.AllDialogs, FileIO.RecycleOption.SendToRecycleBin, FileIO.UICancelOption.DoNothing)
                        SetPaperSizeList(lboxPaperFormat, DOCAPP_WORD)
                        With lboxPaperFormat
                            .SelectedIndex = 0
                            If Not IsNothing(CTUserSettings.Instance.defTemplate) Then
                                For nCount As Integer = 0 To .Items.Count - 1
                                    If CTUserSettings.Instance.defTemplate = .Items.Item(nCount) Then
                                        .SelectedIndex = nCount
                                        Exit For
                                    End If
                                Next
                            End If
                        End With
                    Catch ex As Exception
                    End Try
                Else
                    Try
                        My.Computer.FileSystem.DeleteFile(System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                 DOCAPP_ICHITARO,
                                                                                 sItem),
                                                          FileIO.UIOption.AllDialogs, FileIO.RecycleOption.SendToRecycleBin, FileIO.UICancelOption.DoNothing)
                        SetPaperSizeList(lboxPaperFormat, DOCAPP_ICHITARO)
                        With lboxPaperFormat
                            .SelectedIndex = 0
                            If Not IsNothing(CTUserSettings.Instance.defTemplate) Then
                                For nCount As Integer = 0 To .Items.Count - 1
                                    If CTUserSettings.Instance.defTemplate = .Items.Item(nCount) Then
                                        .SelectedIndex = nCount
                                        Exit For
                                    End If
                                Next
                            End If
                        End With
                    Catch ex As Exception
                    End Try
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxPaperFormat_Drop(sender As Object, e As DragEventArgs) Handles lboxPaperFormat.Drop

        Try
            Dim drags() As String = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If drags IsNot Nothing Then
                For Each d As String In drags
                    If Not System.IO.File.Exists(d) Then
                        Exit Sub
                    Else
                        Select Case IO.Path.GetExtension(d)
                            Case ".dot", ".dotx"
                                If rdoWord.IsChecked Then
                                    Try
                                        My.Computer.FileSystem.CopyFile(d, System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                                  DOCAPP_WORD,
                                                                                                  System.IO.Path.GetFileName(d)),
                                                                           FileIO.UIOption.AllDialogs, FileIO.UICancelOption.DoNothing)
                                    Catch ex As Exception
                                    End Try
                                End If
                            Case ".jtt", ".jttc"
                                If rdoIchitaro.IsChecked Then
                                    Try
                                        My.Computer.FileSystem.CopyFile(d, System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                                  DOCAPP_ICHITARO,
                                                                                                  System.IO.Path.GetFileName(d)),
                                                                           FileIO.UIOption.AllDialogs, FileIO.UICancelOption.DoNothing)
                                    Catch ex As Exception
                                    End Try
                                End If
                            Case Else
                                Exit Sub
                        End Select
                    End If
                Next
                If rdoWord.IsChecked Then
                    SetPaperSizeList(lboxPaperFormat, DOCAPP_WORD)
                Else
                    SetPaperSizeList(lboxPaperFormat, DOCAPP_ICHITARO)
                End If
                With lboxPaperFormat
                    .SelectedIndex = 0
                    If Not IsNothing(CTUserSettings.Instance.defTemplate) Then
                        For nCount As Integer = 0 To .Items.Count - 1
                            If CTUserSettings.Instance.defTemplate = .Items.Item(nCount) Then
                                .SelectedIndex = nCount
                                Exit For
                            End If
                        Next
                    End If
                End With
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxPaperFormat_PreviewDragOver(sender As Object, e As DragEventArgs) Handles lboxPaperFormat.PreviewDragOver

        Try
            If e.Data.GetDataPresent(DataFormats.FileDrop) Then
                Dim drags() As String = CType(e.Data.GetData(DataFormats.FileDrop), String())
                Do
                    For Each d As String In drags
                        If Not System.IO.File.Exists(d) Then
                            e.Effects = DragDropEffects.None
                            Exit Do
                        Else
                            Select Case IO.Path.GetExtension(d)
                                Case ".dot", ".dotx"
                                    If Not rdoWord.IsChecked Then
                                        e.Effects = DragDropEffects.None
                                        Exit Do
                                    End If
                                Case ".jtt", ".jttc"
                                    If Not rdoIchitaro.IsChecked Then
                                        e.Effects = DragDropEffects.None
                                        Exit Do
                                    End If
                                Case Else
                                    e.Effects = DragDropEffects.None
                                    Exit Do
                            End Select
                        End If
                    Next
                    e.Effects = DragDropEffects.Copy
                Loop While False
            End If

            e.Handled = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< ワープロ・テスト作成 >>>>"
#End Region

#Region "<<<< テスト作成詳細 イベント処理 >>>>"
    Private Sub rdoKougo_Checked(sender As Object, e As RoutedEventArgs) Handles rdoKougo.Checked
        Call ViewOutputLayout(1, rchJunjoSample)
    End Sub

    Private Sub rdoToiSonota_Checked(sender As Object, e As RoutedEventArgs) Handles rdoToiSonota.Checked
        Call ViewOutputLayout(2, rchJunjoSample)
    End Sub

    Private Sub rdoBetubetu_Checked(sender As Object, e As RoutedEventArgs) Handles rdoBetubetu.Checked
        Call ViewOutputLayout(3, rchJunjoSample)
    End Sub

    Private Sub imgKougo_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs) Handles imgKougo.MouseLeftButtonDown
        rdoKougo.IsChecked = True
    End Sub

    Private Sub imgToiSonota_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs) Handles imgToiSonota.MouseLeftButtonDown
        rdoToiSonota.IsChecked = True
    End Sub

    Private Sub imgBetubetu_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs) Handles imgBetubetu.MouseLeftButtonDown
        rdoBetubetu.IsChecked = True
    End Sub
#End Region

#Region "<<<< テスト作成詳細 >>>>"
#End Region

#Region "<<<< 検索 イベント処理 >>>>"
#End Region

#Region "<<<< 検索 >>>>"
#End Region

#Region "<<<< Webアップデート >>>>"
    Private Sub rdoUpdateAuto_Checked(sender As Object, e As RoutedEventArgs) Handles rdoUpdateAuto.Checked
        Try
            spnlUpdateAutoParts.IsEnabled = True
        Catch ex As Exception
        End Try
    End Sub

    Private Sub rdoUpdateManual_Checked(sender As Object, e As RoutedEventArgs) Handles rdoUpdateManual.Checked
        Try
            spnlUpdateAutoParts.IsEnabled = False
        Catch ex As Exception
        End Try
    End Sub
#End Region

End Class
