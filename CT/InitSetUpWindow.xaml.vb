Imports System.ComponentModel
Imports System.Reflection
Imports Microsoft.Win32

Public Class InitSetUpWindow

    Private pv_bWindowClose As Boolean = False
    Private pv_nPanelNum As Integer = 1
    Private pv_bIsAlertUninstall As Boolean

    Public Sub New(Optional ByVal bIsAlertUninstall As Boolean = False)

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        pv_bIsAlertUninstall = bIsAlertUninstall

    End Sub

    Private Sub InitSetUpWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

#If DEMO Then
        lblSubjectName.Content = PROJECT_NAME & CTYEAR & " " & CTSettings.Instance.subjectNameJP & VERSION_DEMO
        pv_bIsAlertUninstall = False
#Else
        lblSubjectName.Content = PROJECT_NAME & CTYEAR & " " & CTSettings.Instance.subjectNameJP
#End If

        '一太郎を選択不可に
        If MY_SUBJECT_CODE = "M" Or
           MY_SUBJECT_CODE = "Y1" Or
           MY_SUBJECT_CODE = "Y2" Then
            rdoIchitaro.IsEnabled = False
        Else
            rdoIchitaro.IsEnabled = True
        End If

        rdoWord.IsChecked = True
        rdoKougo.IsChecked = True
        rdoUpdateAuto.IsChecked = True

        CTSettings.Instance.userLevelWindows = IIf(IsAdministratorsMember(), USERLEVEL_ADMIN, USERLEVEL_NORMAL)

        Dim typObject As SET_OPTION = Nothing
        Call SetObject(typObject)

        Call GetObject(typObject)
        Me.Show()
        Me.Activate()
        Call DoEvents()

        Call PanelControl()

    End Sub

    Private Sub InitSetUpWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub InitSetUpWindow_Closed(sender As Object, e As EventArgs) Handles Me.Closed

        If pv_bIsAlertUninstall Then
            Call UninstallOldProgram()
        End If

    End Sub

    Private Sub PanelControl()

        Panel_0.Visibility = Visibility.Hidden
        Panel_1.Visibility = Visibility.Hidden
        Panel_2.Visibility = Visibility.Hidden
        Panel_3.Visibility = Visibility.Hidden
        Panel_4.Visibility = Visibility.Hidden
        Panel_5.Visibility = Visibility.Hidden

        Select Case pv_nPanelNum
            Case 0
                Panel_0.Visibility = Visibility.Visible
                btnForward.Content = "次へ"
                btnForward.IsEnabled = False
                btnBack.IsEnabled = False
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
                btnForward.Content = "次へ"
                btnForward.IsEnabled = True
                btnBack.IsEnabled = True
            Case 4
                Panel_4.Visibility = Visibility.Visible
                btnForward.Content = "次へ"
                btnForward.IsEnabled = True
                btnBack.IsEnabled = True
            Case 5
                Panel_5.Visibility = Visibility.Visible
                btnForward.Content = "完了"
                btnForward.IsEnabled = True
                btnBack.IsEnabled = True
        End Select

    End Sub

    Private Sub btnBack_Click(sender As Object, e As RoutedEventArgs) Handles btnBack.Click

        pv_nPanelNum -= 1
        Call PanelControl()

    End Sub

    Private Sub btnForward_Click(sender As Object, e As RoutedEventArgs) Handles btnForward.Click

        If pv_nPanelNum = 3 Then

            'テスト出力情報「問題」「解答」「解説」いずれかのチェックを必須とする
            If chkOPutToi.IsChecked = False And
               chkOPutAns.IsChecked = False And
               chkOPutExp.IsChecked = False Then
                MessageBox.Show(MSG_ERR_019, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            End If

        End If

        If pv_nPanelNum = 4 Then

            'プロキシサーバを使用する場合は、書式をチェックする
            If chkUseProxy.IsChecked = True Then
                If Trim(txtProxyURL.Text) <> "" Then
                    'URIチェック
                    Dim proxyURI As Uri
                    Try
                        proxyURI = New Uri("http://" & txtProxyURL.Text.Trim & IIf(txtProxyPort.Text.Trim <> "", ":" & txtProxyPort.Text.Trim, ""))
                        Dim test As New Net.WebProxy(proxyURI)
                    Catch ex As Exception
                        MessageBox.Show(MSG_ERR_018, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        Exit Sub
                    End Try
                Else
                    MessageBox.Show(MSG_ERR_018, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    Exit Sub
                End If
            End If

        End If

        If pv_nPanelNum = 5 Then

            Dim typObject As SET_OPTION = Nothing
            Call SetObject(typObject)

            btnForward.IsEnabled = False
            btnBack.IsEnabled = False
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Call SaveCTSetting(typObject)
            Call ReadCTSetting()

            pv_bWindowClose = True
            Me.Close()
            Exit Sub

        End If

        pv_nPanelNum += 1

#If DEMO Then
        If pv_nPanelNum = 4 Then
            pv_nPanelNum += 1
        End If
#End If

        If CTSettings.Instance.userLevelWindows.ToLower <> USERLEVEL_ADMIN.ToLower Then
            If pv_nPanelNum = 4 Then
                pv_nPanelNum += 1
            End If
        End If

        Call PanelControl()

    End Sub

    Private Sub rdoWord_Checked(sender As Object, e As RoutedEventArgs) Handles rdoWord.Checked
        Call SetPaperSizeList(lboxPaperFormat, DOCAPP_WORD)
    End Sub

    Private Sub rdoIchitaro_Checked(sender As Object, e As RoutedEventArgs) Handles rdoIchitaro.Checked
        Call SetPaperSizeList(lboxPaperFormat, DOCAPP_ICHITARO)
    End Sub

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

    Private Sub lboxPaperFormat_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lboxPaperFormat.SelectionChanged

        Try
            Dim sSelectItem As String = lboxPaperFormat.SelectedItem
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

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub SetObject(ByRef typObject As SET_OPTION)

        Try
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
                .txtDataDir = Nothing
                .rdoAuto = Nothing
                .rdoManual = Nothing

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub GetObject(ByRef typObject As SET_OPTION)

        Try
            With CtCommonSettings.Instance

                chkUseProxy.IsChecked = .useProxy
                txtProxyURL.Text = .proxyURL
                txtProxyPort.Text = .proxyPort

            End With

            With CTUserSettings.Instance

                If MY_SUBJECT_CODE = "M" Or
                   MY_SUBJECT_CODE = "Y1" Or
                   MY_SUBJECT_CODE = "Y2" Then
                    rdoWord.IsChecked = True
                    rdoWord.IsEnabled = False
                    rdoIchitaro.IsEnabled = False
                Else
                    rdoIchitaro.IsEnabled = True
                    If "" <> .initDocApp Then
                        rdoWord.IsChecked = (.initDocApp.ToLower = DOCAPP_WORD.ToLower)
                        rdoIchitaro.IsChecked = (.initDocApp.ToLower = DOCAPP_ICHITARO.ToLower)
                    Else
                        .initDocApp = DOCAPP_WORD
                        rdoWord.IsChecked = True
                        rdoIchitaro.IsChecked = Not rdoWord.IsChecked
                    End If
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

                If MY_SUBJECT_CODE <> "J" Then
                    rdoUnitChuu.IsChecked = (.testMondaiUnit <> "0")
                    rdoUnitDai.IsChecked = Not rdoUnitChuu.IsChecked
                Else
                    rdoUnitChuu.IsChecked = False
                    rdoUnitDai.IsChecked = Not rdoUnitChuu.IsChecked
                End If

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

#If DEMO Then
            gboxUpdateCheck.IsEnabled = False
            gboxProxy.IsEnabled = False
#End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

End Class
