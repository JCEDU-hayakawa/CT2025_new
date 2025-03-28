Imports System.ComponentModel
Imports System.Data
Imports System.Reflection
Imports C1.WPF.FlexGrid

Public Class MakeTestWizWindow

#Region "<<<< 定数 >>>>"
#End Region

#Region "<<<< 変数 >>>>"
    Private pv_bWindowClose As Boolean = False
    Private pv_fgSourceResult As C1FlexGrid
    Private pv_fgSourceWel As C1FlexGrid

    Private pv_bIsUnitDaimon As Boolean = False '大設問単位での問題作成
#End Region

#Region "<<<< クラス イベント処理 >>>>"
    Public Sub New(ByRef fgSourceResult As C1FlexGrid, ByRef fgSourceWel As C1FlexGrid)

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        pv_fgSourceResult = fgSourceResult
        pv_fgSourceWel = fgSourceWel

    End Sub
#End Region

#Region "<<<< ウィンドウ イベント処理 >>>>"
    Private Sub MakeTestWizWindow_Initialized(sender As Object, e As EventArgs) Handles Me.Initialized

        Try
            If 0 < CTUserSettings.Instance.darkMode Then
                Me.DataContext = New With {
                    .Border_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .Canvas_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .Label_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .TextBox_Background = Brushes.Silver,
                    .TabControl_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .ListBoxItem_Background = Brushes.White,
                    .C1TreeView_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .C1FlexGrid_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170))
                }
            Else
                Me.DataContext = New With {
                    .Border_Background = New SolidColorBrush(Colors.White),
                    .Canvas_Background = New SolidColorBrush(Colors.White),
                    .Label_Background = Brushes.White,
                    .TextBox_Background = Brushes.White,
                    .TabControl_Background = Brushes.White,
                    .ListBoxItem_Background = Brushes.White,
                    .C1TreeView_Background = New SolidColorBrush(Colors.White),
                    .C1FlexGrid_Background = New SolidColorBrush(Colors.White)
                }
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub MakeTestWizWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Try
            'Dim wnc As New WindowNotClose
            'wnc.DisabledCloseButton(Me)

            Dim dtTest As DataTable = New DataTable

            'バインディング名の並び順を定義する
            Dim bindingName As New Dictionary(Of String, String)
            With bindingName

                .Add(COLUMNS_ORDER_RESULT.Substring(0, 1), ITEM_BINDING_0)
                .Add(COLUMNS_ORDER_RESULT.Substring(1, 1), ITEM_BINDING_1)
                .Add(COLUMNS_ORDER_RESULT.Substring(2, 1), ITEM_BINDING_2)
                .Add(COLUMNS_ORDER_RESULT.Substring(3, 1), ITEM_BINDING_3)
                .Add(COLUMNS_ORDER_RESULT.Substring(4, 1), ITEM_BINDING_4)
                '.Add(COLUMNS_ORDER_RESULT.Substring(5, 1), ITEM_BINDING_5)
                '.Add(COLUMNS_ORDER_RESULT.Substring(6, 1), ITEM_BINDING_6)
                '.Add(COLUMNS_ORDER_RESULT.Substring(7, 1), ITEM_BINDING_7)
                '.Add(COLUMNS_ORDER_RESULT.Substring(8, 1), ITEM_BINDING_8)

                dtTest.Columns.Add(ITEM_BINDING_S0, GetType([String]))
                dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(0, 1)), GetType([String]))
                dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(1, 1)), GetType([String]))
                dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(2, 1)), GetType([String]))
                dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(3, 1)), GetType([String]))
                dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(4, 1)), GetType([String]))
                'dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(5, 1)), GetType([String]))
                'dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(6, 1)), GetType([String]))
                'dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(7, 1)), GetType([String]))
                'dtTest.Columns.Add(.Item(COLUMNS_ORDER_RESULT.Substring(8, 1)), GetType([String]))
                dtTest.Columns.Add(ITEM_BINDING_S1, GetType([String]))
                dtTest.Columns.Add(ITEM_BINDING_S2, GetType([String]))
                dtTest.Columns.Add(ITEM_BINDING_S3, GetType([String]))
                dtTest.Columns.Add(ITEM_BINDING_S4, GetType([String]))
                dtTest.Columns.Add(ITEM_BINDING_S5, GetType([String]))

            End With

            Dim dtWel As DataTable = CType(pv_fgSourceWel.ItemsSource, DataView).Table.Select(ITEM_BINDING_S0 & " = True").CopyToDataTable

            For n As Integer = 0 To dtWel.Rows.Count - 1
                Dim drTest As DataRow = dtTest.NewRow()
                With drTest
                    .Item(ITEM_BINDING_S0) = True
                    .Item(ITEM_BINDING_0) = dtWel.Rows(n).Item(ITEM_BINDING_0)
                    .Item(ITEM_BINDING_1) = dtWel.Rows(n).Item(ITEM_BINDING_1)
                    .Item(ITEM_BINDING_2) = dtWel.Rows(n).Item(ITEM_BINDING_2)
                    .Item(ITEM_BINDING_3) = dtWel.Rows(n).Item(ITEM_BINDING_3)
                    .Item(ITEM_BINDING_4) = dtWel.Rows(n).Item(ITEM_BINDING_4)
                    '.Item(ITEM_BINDING_5) = dtWel.Rows(n).Item(ITEM_BINDING_5)
                    '.Item(ITEM_BINDING_6) = dtWel.Rows(n).Item(ITEM_BINDING_6)
                    '.Item(ITEM_BINDING_7) = dtWel.Rows(n).Item(ITEM_BINDING_7)
                    '.Item(ITEM_BINDING_8) = dtWel.Rows(n).Item(ITEM_BINDING_8)
                    .Item(ITEM_BINDING_S1) = dtWel.Rows(n).Item(ITEM_BINDING_S1)
                    .Item(ITEM_BINDING_S2) = dtWel.Rows(n).Item(ITEM_BINDING_S2)
                    .Item(ITEM_BINDING_S3) = dtWel.Rows(n).Item(ITEM_BINDING_S3)
                    .Item(ITEM_BINDING_S4) = dtWel.Rows(n).Item(ITEM_BINDING_S4)
                    .Item(ITEM_BINDING_S5) = dtWel.Rows(n).Item(ITEM_BINDING_S5)
                End With
                dtTest.Rows.Add(drTest)
            Next
            fgMakeTest.ItemsSource = dtTest.AsDataView
            Call InitializeGrid()

            'SetPaperSizeList(lboxPaperFormat, CTUserSettings.Instance.initDocApp)
            'For nCount As Integer = 0 To lboxPaperFormat.Items.Count - 1
            '    If lboxPaperFormat.Items.Item(nCount) = CTUserSettings.Instance.defTemplate Then
            '        lboxPaperFormat.SelectedIndex = nCount
            '    End If
            'Next
            Call SetPaperSizeList(lboxPaperFormat, CTUserSettings.Instance.initDocApp)
            lboxPaperFormat.SelectedIndex = 0
            For nIndex As Integer = 0 To lboxPaperFormat.Items.Count - 1
                If CTUserSettings.Instance.defTemplate = lboxPaperFormat.Items.Item(nIndex) Then
                    lboxPaperFormat.SelectedIndex = nIndex
                    Exit For
                End If
            Next

            Select Case CTUserSettings.Instance.testMakeOrder
                Case 0
                    rdoKougo.IsChecked = True
                Case 1
                    rdoToiSonota.IsChecked = True
                Case 2
                    rdoBetubetu.IsChecked = True
            End Select
            chkHistory.IsChecked = (CTUserSettings.Instance.testMakeHistory.ToLower = TESTMAKE_HISTORYYES.ToLower)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub MakeTestWizWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        'If pv_bWindowClose = True Then
        '    e.Cancel = False
        'Else
        '    e.Cancel = True
        'End If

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

#Region "<<<< 問題一覧 >>>>"
    Private Sub InitializeGrid(Optional ByVal sColumnsOrder As String = COLUMNS_ORDER_RESULT)

        Try
            'バインディング名の並び順を定義する
            Dim bindingName As New Dictionary(Of String, String)
            With bindingName

                .Add(COLUMNS_ORDER_RESULT.Substring(0, 1), ITEM_BINDING_0)
                .Add(COLUMNS_ORDER_RESULT.Substring(1, 1), ITEM_BINDING_1)
                .Add(COLUMNS_ORDER_RESULT.Substring(2, 1), ITEM_BINDING_2)
                .Add(COLUMNS_ORDER_RESULT.Substring(3, 1), ITEM_BINDING_3)
                .Add(COLUMNS_ORDER_RESULT.Substring(4, 1), ITEM_BINDING_4)
                '.Add(COLUMNS_ORDER_RESULT.Substring(5, 1), ITEM_BINDING_5)
                '.Add(COLUMNS_ORDER_RESULT.Substring(6, 1), ITEM_BINDING_6)
                '.Add(COLUMNS_ORDER_RESULT.Substring(7, 1), ITEM_BINDING_7)
                '.Add(COLUMNS_ORDER_RESULT.Substring(8, 1), ITEM_BINDING_8)

                pb_sBindingNameTest = New String() {
                    ITEM_BINDING_S0,
                    .Item(sColumnsOrder.Substring(0, 1)),
                    .Item(sColumnsOrder.Substring(1, 1)),
                    .Item(sColumnsOrder.Substring(2, 1)),
                    .Item(sColumnsOrder.Substring(3, 1)),
                    .Item(sColumnsOrder.Substring(4, 1)),
                    ITEM_BINDING_S1,
                    ITEM_BINDING_S2,
                    ITEM_BINDING_S3,
                    ITEM_BINDING_S4,
                    ITEM_BINDING_S5
                }

            End With

            '列の幅を定義する
            Dim glColumnWidth As GridLength()
            Dim columnWidth As New Dictionary(Of String, GridLength)
            With columnWidth

                .Add(COLUMNS_ORDER_RESULT.Substring(0, 1), New GridLength(200))
                .Add(COLUMNS_ORDER_RESULT.Substring(1, 1), New GridLength(120))
                .Add(COLUMNS_ORDER_RESULT.Substring(2, 1), New GridLength(100))
                .Add(COLUMNS_ORDER_RESULT.Substring(3, 1), New GridLength(120))
                .Add(COLUMNS_ORDER_RESULT.Substring(4, 1), New GridLength(450))
                '.Add(COLUMNS_ORDER_RESULT.Substring(5, 1), New GridLength(100))
                '.Add(COLUMNS_ORDER_RESULT.Substring(6, 1), New GridLength(100))
                '.Add(COLUMNS_ORDER_RESULT.Substring(7, 1), New GridLength(100))
                '.Add(COLUMNS_ORDER_RESULT.Substring(8, 1), New GridLength(100))

                glColumnWidth = New GridLength() {
                    New GridLength(35),
                    .Item(sColumnsOrder.Substring(0, 1)),
                    .Item(sColumnsOrder.Substring(1, 1)),
                    .Item(sColumnsOrder.Substring(2, 1)),
                    .Item(sColumnsOrder.Substring(3, 1)),
                    .Item(sColumnsOrder.Substring(4, 1)),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0)
                }

            End With

            For n As Integer = LBound(pb_sBindingNameTest) To UBound(pb_sBindingNameTest)
                With fgMakeTest.Columns
                    .Item(n).Header = pb_sBindingNameTest(n)
                    .Item(n).ColumnName = pb_sBindingNameTest(n)
                    .Item(n).Width = glColumnWidth(n)
                    .Item(n).DataType = GetType([String])
                    If .Item(n).Header.Substring(0, 2) = "非_" Then
                        .Item(n).Format = "#"
                        .Item(n).Visible = False
                        .Item(n).AllowDragging = False
                    ElseIf .Item(n).Width = New GridLength(0) Then
                        .Item(n).Visible = False
                    End If
                End With
            Next

            '[チェック]列の調整
            With fgMakeTest.Columns(ITEM_BINDING_S0)
                .DataType = GetType([Boolean])
                .HeaderHorizontalAlignment = HorizontalAlignment.Center
                .HorizontalAlignment = HorizontalAlignment.Center
                .AllowDragging = False
                .AllowResizing = False
                .Visible = False
                'fgMakeTest.Columns.Frozen = .Index + 1 '固定列に設定
            End With

            With fgMakeTest
                .SelectionMode = SelectionMode.Row
                .Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &H0))
                '.Background = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                .SelectionForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                .SelectionBackground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HC0))
                .CursorForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                .CursorBackground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HC0))
                .SelectedIndex = -1
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< テスト作成 >>>>"
    Private Sub btnMakeTest_Click(sender As Object, e As RoutedEventArgs) Handles btnMakeTest.Click

        Dim sTempFilePath As String = ""
        Dim oWpObj As Object = Nothing
        Dim nRowMax As Integer = 0
        Dim nRow As Integer = 0
        Dim nOutputCount As Integer = 0
        Dim sDocFilePath As String = ""
        Dim sMondaiID As String = ""
        Dim bDialogOpen As Boolean = False

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            'テスト出力情報「問題」「解答」「解説」いずれかのチェックを必須とする
            If chkOPutToi.IsChecked = False And
               chkOPutAns.IsChecked = False And
               chkOPutExp.IsChecked = False Then
                MessageBox.Show(MSG_ERR_067, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            End If

            '国語の場合：大設問単位のみ
            If MY_SUBJECT_CODE = "J" Then
                rdoUnitChuu.IsEnabled = False
                rdoUnitDai.IsChecked = True
            End If

            ' テスト出力単位
            pv_bIsUnitDaimon = rdoUnitDai.IsChecked
            pb_nIsDaimonCancel = 0

            nRowMax = fgMakeTest.Rows.Count

            '国語以外の場合：大設問単位での問題作成時の重複問題チェック
            If pv_bIsUnitDaimon = True And 0 < nRowMax Then
                Dim bIsDaimonAlert As Boolean = False
                For nRow = 0 To nRowMax - 1
                    For nRow2 As Integer = 0 To nRow - 1
                        If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                            bIsDaimonAlert = True
                            Exit For
                        End If
                    Next
                    If bIsDaimonAlert Then
                        Exit For
                    End If
                Next
                If bIsDaimonAlert Then
                    'アラート画面を表示する
                    Dim alert As New AlertDaimonWindow
                    alert.ShowDialog()
                    If (1 = pb_nIsDaimonCancel) Then
                        pv_bIsUnitDaimon = False
                    End If
                End If
            End If

        Catch ex As Exception
            sender.Cursor = Nothing
            sender.IsEnabled = True
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            Exit Sub
        End Try

        Try
            sender.Cursor = Cursors.Wait
            sender.IsEnabled = False
            Me.Cursor = Cursors.Wait

            Call DoEvents()

            'テンプレートファイルのパス名
            sTempFilePath = System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                   CTUserSettings.Instance.initDocApp,
                                                   lboxPaperFormat.SelectedItem)
            Debug.WriteLine("テンプレートファイル [" & sTempFilePath & "]")
            If Dir(sTempFilePath, FileAttribute.Normal) = "" Then
                sender.Cursor = Nothing
                sender.IsEnabled = True
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_015, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            End If

            If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                If CreateObjectWord(oWpObj) Then
                    oWpObj.Visible = False
                End If
                oWpObj.Documents.Add(sTempFilePath)
                If 15 <= oWpObj.Version Then
                    oWpObj.ActiveWindow.View.ReadingLayout = False
                End If
            Else
                Call CreateObjectTaro(oWpObj)
                oWpObj.TaroLibrary.DisplayMode = 0 'oWpObj.Application.WindowState = 2
                oWpObj.TaroLibrary.ErrorBreakMode(0, 0, 0)
                oWpObj.Documents.Open(sTempFilePath)
                oWpObj.Visible = False
            End If

            ProgressBar1.Value = 3
            Call DoEvents()

            If rdoKougo.IsChecked = True Then
                '(問題+解答+解説)×n
                '-------------------------------------------------------------

                nOutputCount = 0
                For nRow = 0 To nRowMax - 1

                    Dim bSkipRecord As Boolean = False
                    If (0 < nRow) And (2 = pb_nIsDaimonCancel) Then
                        For nRow2 As Integer = 0 To nRow - 1
                            If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                                bSkipRecord = True
                                Exit For
                            End If
                        Next
                    End If

                    If Not bSkipRecord Then

                        sDocFilePath = GetFilePath(nRow, sMondaiID)
                        If sDocFilePath = "" Then
                            sender.Cursor = Nothing
                            sender.IsEnabled = True
                            Me.Cursor = Nothing
                            MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Exit Sub
                        End If
                        If Dir(sDocFilePath, FileAttribute.Normal) = "" Then
                            sender.Cursor = Nothing
                            sender.IsEnabled = True
                            Me.Cursor = Nothing
                            MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Exit Sub
                        End If

                        '問題
                        If chkOPutToi.IsChecked = True Then
                            If IsConfirm(nRowMax, nRow, 0) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 0, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 0, nRow, nOutputCount, sMondaiID)
                                End If
                            End If
                        End If
                        '解答
                        If chkOPutAns.IsChecked = True Then
                            If IsConfirm(nRowMax, nRow, 1) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 1, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 1, nRow, nOutputCount, sMondaiID)
                                End If
                            End If
                        End If
                        '解説
                        If chkOPutExp.IsChecked = True Then
                            If IsConfirm(nRowMax, nRow, 2) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 2, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 2, nRow, nOutputCount, sMondaiID)
                                End If
                            End If
                        End If

                        nOutputCount += 1

                    End If

                    ProgressBar1.Value = ((nRow + 1) * 100) / nRowMax
                    System.GC.Collect()
                    Call DoEvents()

                Next

            ElseIf rdoToiSonota.IsChecked = True Then
                '問題×n+(解答+解説)×n
                '-------------------------------------------------------------

                '問題
                If chkOPutToi.IsChecked = True Then
                    nOutputCount = 0
                    For nRow = 0 To nRowMax - 1

                        Dim bSkipRecord As Boolean = False
                        If (0 < nRow) And (2 = pb_nIsDaimonCancel) Then
                            For nRow2 As Integer = 0 To nRow - 1
                                If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                                    bSkipRecord = True
                                    Exit For
                                End If
                            Next
                        End If

                        If Not bSkipRecord Then

                            sDocFilePath = GetFilePath(nRow, sMondaiID)
                            If sDocFilePath = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If
                            If Dir(sDocFilePath, FileAttribute.Normal) = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If

                            '問題
                            If IsConfirm(nRowMax, nRow, 0) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 0, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 0, nRow, nOutputCount, sMondaiID)
                                End If
                            End If

                            nOutputCount += 1

                        End If

                    Next

                    ProgressBar1.Value = (((nRow + 1) * 100) / nRowMax) / 3
                    System.GC.Collect()
                    Call DoEvents()

                End If

                nOutputCount = 0
                For nRow = 0 To nRowMax - 1

                    Dim bSkipRecord As Boolean = False
                    If (0 < nRow) And (2 = pb_nIsDaimonCancel) Then
                        For nRow2 As Integer = 0 To nRow - 1
                            If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                                bSkipRecord = True
                                Exit For
                            End If
                        Next
                    End If

                    If Not bSkipRecord Then

                        sDocFilePath = GetFilePath(nRow, sMondaiID)
                        If sDocFilePath = "" Then
                            sender.Cursor = Nothing
                            sender.IsEnabled = True
                            Me.Cursor = Nothing
                            MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Exit Sub
                        End If
                        If Dir(sDocFilePath, FileAttribute.Normal) = "" Then
                            sender.Cursor = Nothing
                            sender.IsEnabled = True
                            Me.Cursor = Nothing
                            MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Exit Sub
                        End If

                        '解答
                        If chkOPutAns.IsChecked = True Then
                            If IsConfirm(nRowMax, nRow, 1) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 1, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 1, nRow, nOutputCount, sMondaiID)
                                End If
                            End If
                        End If
                        '解説
                        If chkOPutExp.IsChecked = True Then
                            If IsConfirm(nRowMax, nRow, 2) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 2, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 2, nRow, nOutputCount, sMondaiID)
                                End If
                            End If
                        End If

                        nOutputCount += 1

                    End If

                    ProgressBar1.Value = (((nRow + 1) * 100) / nRowMax) * 2 / 3 + 33
                    System.GC.Collect()
                    Call DoEvents()

                Next

            ElseIf rdoBetubetu.IsChecked = True Then
                '問題×n+解答×n+解説×n
                '-------------------------------------------------------------

                '問題
                If chkOPutToi.IsChecked = True Then
                    nOutputCount = 0
                    For nRow = 0 To nRowMax - 1

                        Dim bSkipRecord As Boolean = False
                        If (0 < nRow) And (2 = pb_nIsDaimonCancel) Then
                            For nRow2 As Integer = 0 To nRow - 1
                                If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                                    bSkipRecord = True
                                    Exit For
                                End If
                            Next
                        End If

                        If Not bSkipRecord Then

                            sDocFilePath = GetFilePath(nRow, sMondaiID)
                            If sDocFilePath = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If
                            If Dir(sDocFilePath, FileAttribute.Normal) = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If

                            '問題
                            If IsConfirm(nRowMax, nRow, 0) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 0, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 0, nRow, nOutputCount, sMondaiID)
                                End If
                            End If

                            nOutputCount += 1

                        End If

                    Next

                    ProgressBar1.Value = (((nRow + 1) * 100) / nRowMax) / 3
                    System.GC.Collect()
                    Call DoEvents()

                End If

                '解答
                If chkOPutAns.IsChecked = True Then
                    nOutputCount = 0
                    For nRow = 0 To nRowMax - 1

                        Dim bSkipRecord As Boolean = False
                        If (0 < nRow) And (2 = pb_nIsDaimonCancel) Then
                            For nRow2 As Integer = 0 To nRow - 1
                                If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                                    bSkipRecord = True
                                    Exit For
                                End If
                            Next
                        End If

                        If Not bSkipRecord Then

                            sDocFilePath = GetFilePath(nRow, sMondaiID)
                            If sDocFilePath = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If
                            If Dir(sDocFilePath, FileAttribute.Normal) = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If

                            '解答
                            If IsConfirm(nRowMax, nRow, 1) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 1, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 1, nRow, nOutputCount, sMondaiID)
                                End If
                            End If

                            nOutputCount += 1

                        End If

                    Next

                    ProgressBar1.Value = (((nRow + 1) * 100) / nRowMax) / 3 + 33
                    System.GC.Collect()
                    Call DoEvents()

                End If

                '解説
                If chkOPutExp.IsChecked = True Then
                    nOutputCount = 0
                    For nRow = 0 To nRowMax - 1

                        Dim bSkipRecord As Boolean = False
                        If (0 < nRow) And (2 = pb_nIsDaimonCancel) Then
                            For nRow2 As Integer = 0 To nRow - 1
                                If fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString = fgMakeTest.Item(nRow2, ITEM_BINDING_S3).ToString Then
                                    bSkipRecord = True
                                    Exit For
                                End If
                            Next
                        End If

                        If Not bSkipRecord Then

                            sDocFilePath = GetFilePath(nRow, sMondaiID)
                            If sDocFilePath = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If
                            If Dir(sDocFilePath, FileAttribute.Normal) = "" Then
                                sender.Cursor = Nothing
                                sender.IsEnabled = True
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_016, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If

                            '解説
                            If IsConfirm(nRowMax, nRow, 2) = True Then
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    CopyAndPaste_Word(sDocFilePath, oWpObj, 2, nRow, nOutputCount, sMondaiID)
                                Else
                                    CopyAndPaste_Ichitaro(sDocFilePath, oWpObj, 2, nRow, nOutputCount, sMondaiID)
                                End If
                            End If

                            nOutputCount += 1

                        End If

                    Next

                    ProgressBar1.Value = (((nRow + 1) * 100) / nRowMax) / 3 + 66
                    System.GC.Collect()
                    Call DoEvents()

                End If

            End If

            ProgressBar1.Value = 100
            Call DoEvents()

            If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                oWpObj.Selection.HomeKey(6)
                'oWpObj.Documents.Close()
                'oWpObj.Application.Quit()
                oWpObj.Visible = True
                oWpObj = Nothing
            Else
                oWpObj.TaroLibrary.JumpStart()
                'oWpObj.Documents.Close()
                'oWpObj.Application.Quit()
                'oWpObj.Application.WindowState = 0
                oWpObj.Visible = True
                'oWpObj = Nothing
            End If

            'ヒストリーに登録
            If chkHistory.IsChecked Then
                Dim sErrMsg As String = ""
                Dim sErrCode As String = AddHistoryTable(sErrMsg)
                If sErrCode <> "" Then
                    sender.Cursor = Nothing
                    sender.IsEnabled = True
                    Me.Cursor = Nothing
                    MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & sErrCode & vbNewLine & sErrMsg,
                                    MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    Exit Sub
                End If
            End If

            bDialogOpen = True

        Catch ex As Exception

            If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                oWpObj.Documents.Close()
                oWpObj.Application.Quit()
                oWpObj = Nothing
            Else
                oWpObj.Documents.Close()
                'oWpObj.Application.WindowState = 0
                oWpObj.Application.Quit()
                'oWpObj = Nothing
            End If
            sender.Cursor = Nothing
            sender.IsEnabled = True
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)

        Finally
            ProgressBar1.Value = 0
            Call DoEvents()
            sender.Cursor = Nothing
            sender.IsEnabled = True
            Me.Cursor = Nothing
            If bDialogOpen Then
                Call ShowDialogDocOpened()
            End If
        End Try

    End Sub

    Private Function GetFilePath(ByVal nRow As Integer, ByRef sMondaiID As String) As String

        GetFilePath = ""

        Try
            Dim sDaimonNo As String = fgMakeTest.Item(nRow, ITEM_BINDING_S3).ToString
            sMondaiID = fgMakeTest.Item(nRow, ITEM_BINDING_S2).ToString
            GetFilePath = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                 IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
                                                 IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                 sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                 sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"), ".jtd"))
            'GetFilePath = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
            '                                     IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
            '                                     IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
            '                                     sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
            '                                     sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf(7 < sDaimonNo.Length, ".docx", ".doc"), ".jtd"))

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function GetTestOutputInfo(ByVal nRow As Integer) As String

        Dim sResult As String = ""

        Try
            Dim sFlgInfo As String = CTUserSettings.Instance.testOutPutInfo

            If sFlgInfo.Substring(3, 1) = "1" Then      'FileNo
                sResult &= "<" & (fgMakeTest.Item(nRow, ITEM_BINDING_S3) & "") & "> "
            End If
            If sFlgInfo.Substring(4, 1) = "1" Then      '年度・科目
                sResult &= (fgMakeTest.Item(nRow, ITEM_BINDING_0) & "") & " "
            End If
            If sFlgInfo.Substring(5, 1) = "1" Then      '設問番号
                sResult &= (fgMakeTest.Item(nRow, ITEM_BINDING_1) & "") & " "
            End If
            If sFlgInfo.Substring(6, 1) = "1" Then      '単元・内容
                sResult &= (fgMakeTest.Item(nRow, ITEM_BINDING_3) & "") & " "
            End If
            If sFlgInfo.Substring(7, 1) = "1" Then      'メモ
                sResult &= "[メモ]"
                If (fgMakeTest.Item(nRow, ITEM_BINDING_2) & "").Trim <> "" Then
                    sResult &= (fgMakeTest.Item(nRow, ITEM_BINDING_2) & "") & " "
                Else
                    sResult &= "なし" & " "
                End If
            End If
            If sFlgInfo.Substring(8, 1) = "1" Then      '検索条件
                sResult &= "[検索条件]"
                sResult &= (fgMakeTest.Item(nRow, ITEM_BINDING_S5) & "") & " "
            End If
            If sFlgInfo.Substring(9, 1) = "1" Then      '分類１～５
                sResult &= "[分類]"
                If (fgMakeTest.Item(nRow, ITEM_BINDING_4) & "").Trim <> "" Then
                    sResult &= fgMakeTest.Item(nRow, ITEM_BINDING_4).ToString
                End If
                'If (fgMakeTest.Item(nRow, ITEM_BINDING_5) & "").Trim <> "" Then
                '    sResult &= "/" & fgMakeTest.Item(nRow, ITEM_BINDING_5).ToString
                'End If
                'If (fgMakeTest.Item(nRow, ITEM_BINDING_6) & "").Trim <> "" Then
                '    sResult &= "/" & fgMakeTest.Item(nRow, ITEM_BINDING_6).ToString
                'End If
                'If (fgMakeTest.Item(nRow, ITEM_BINDING_7) & "").Trim <> "" Then
                '    sResult &= "/" & fgMakeTest.Item(nRow, ITEM_BINDING_7).ToString
                'End If
                'If (fgMakeTest.Item(nRow, ITEM_BINDING_8) & "").Trim <> "" Then
                '    sResult &= "/" & fgMakeTest.Item(nRow, ITEM_BINDING_8).ToString
                'End If
                sResult &= " "
            End If
            If sFlgInfo.Substring(10, 1) = "1" Then     '備考
                sResult &= "[備考]"
                Dim sBikou As String = GetOutputOtherInfo(nRow)
                If sBikou <> "" Then
                    sResult &= sBikou
                Else
                    sResult &= "なし"
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            GetTestOutputInfo = sResult
        End Try

    End Function

    Private Function GetOutputOtherInfo(ByVal nRow As Integer) As String

        Dim sResult As String = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                Dim sSQL As String = "SELECT ExtraMemo" &
                                      " FROM 検索結果表示用クエリ" &
                                     " WHERE MondaiID=" & fgMakeTest.Item(nRow, ITEM_BINDING_S2) &
                                       " AND DaimonNo='" & fgMakeTest.Item(nRow, ITEM_BINDING_S3) & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    If 0 < dtSet.Tables(0).Rows.Count Then

                        With dtSet.Tables(0).Rows(0)

                            sResult = .Item(0).ToString

                        End With

                    Else
                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
        Finally
            GetOutputOtherInfo = sResult
        End Try

    End Function

    Private Function IsConfirm(ByVal nRowMax As Integer, ByVal nRow As Integer, ByVal nMode As Integer) As Boolean

        Dim sMidashi As String = ""
        Dim bResult = False

        Try
            If CTUserSettings.Instance.testMakeOption.ToLower = TESTMAKE_AUTO.ToLower Then
                bResult = True
                Exit Function
            End If
            Select Case nMode
                Case 0 '問題
                    sMidashi = BOOKMARK_DOC(nRow)
                Case 1 '解答
                    sMidashi = BOOKMARK_ANS(nRow)
                Case 2 '解説
                    sMidashi = BOOKMARK_EXP(nRow)
            End Select
            Select Case MessageBox.Show("全" & nRowMax & "問中、" & sMidashi & "を処理します", MSGTTL_ASK, MessageBoxButton.OKCancel)
                Case MessageBoxResult.OK
                    bResult = True
                Case MessageBoxResult.Cancel
                    bResult = False
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            IsConfirm = bResult
        End Try

    End Function

    Private Sub CopyAndPaste_Word(ByVal sDocFilePath As String,
                                  ByRef oWpApp As Object,
                                  ByVal nMode As Integer,
                                  ByVal nRow As Integer,
                                  ByVal nCount As Integer,
                                  ByVal sMondaiID As String)

        Dim bOpen As Boolean = False
        Dim bShoumonAns As Boolean = False
        Dim bShoumonExp As Boolean = False

        Try
            Dim nSTART As Integer = 0
            Dim nEND As Integer = 0

            With oWpApp

                .Documents.Open(sDocFilePath)
                If 15 <= .Version Then
                    .ActiveWindow.View.ReadingLayout = False
                End If
                bOpen = True
                JumpRegionStart_Word(oWpApp, nMode, sMondaiID)
                nSTART = .Selection.End
                '小問単位の解答の場合、フラグをセットしておく
                If nMode = 1 And
                   pv_bIsUnitDaimon = False And
                   sMondaiID.Substring(sMondaiID.Length - 2, 2) <> "00" Then
                    bShoumonAns = True
                End If
                '小問単位の解説の場合、フラグをセットしておく
                If nMode = 2 And
                   pv_bIsUnitDaimon = False And
                   sMondaiID.Substring(sMondaiID.Length - 2, 2) <> "00" Then
                    bShoumonExp = True
                End If
                JumpRegionEnd_Word(oWpApp, nMode, sMondaiID)
                nEND = .Selection.Start
                .Selection.SetRange(nSTART, nEND)
                .Selection.Copy()
                .ActiveWindow.Close()
                bOpen = False

                '新規文書の文書末にペーストする
                .Selection.EndKey(6)
                .Selection.Collapse(0)
                '問題（or 解答 or 解説）番号を書き込む
                Select Case nMode
                    Case 0
                        .Selection.InsertAfter(IIf(CTSettings.Instance.subjectNameSubCD = "J", BOOKMARK_JDOC(nCount), BOOKMARK_DOC(nCount)))
                    Case 1
                        .Selection.InsertAfter(IIf(CTSettings.Instance.subjectNameSubCD = "J", BOOKMARK_JANS(nCount), BOOKMARK_ANS(nCount)))
                    Case 2
                        .Selection.InsertAfter(IIf(CTSettings.Instance.subjectNameSubCD = "J", BOOKMARK_JEXP(nCount), BOOKMARK_EXP(nCount)))
                End Select
                .Selection.Font.Name = "ＭＳ ゴシック"
                .Selection.Font.Bold = True
                .Selection.Font.Size = 14
                .Selection.Collapse(0)
                '入試情報を書き込む
                .Selection.InsertAfter(GetTestOutputInfo(nRow))
                .Selection.Font.Name = "ＭＳ ゴシック"
                .Selection.Font.Bold = True
                .Selection.Font.Size = 11
                .Selection.InsertAfter(ControlChars.NewLine)
                .Selection.Collapse(0)
                If nMode = 0 Then
                    '.Selection.Paragraphs(1).IndentCharWidth(1)
                    .Selection.TypeParagraph()
                    '.Selection.Paragraphs(1).Outdent()
                End If
                'ペーストする
                .Selection.Paste()
                .Selection.Font.Reset()
                '小問単位の解答の場合、改行を追加する
                If bShoumonAns = True Then
                    .Selection.Paragraphs(1).IndentCharWidth(1)
                    .Selection.TypeParagraph()
                    .Selection.Paragraphs(1).Outdent()
                End If
                '小問単位の解説の場合、改行を追加する
                If bShoumonExp = True Then
                    .Selection.Paragraphs(1).IndentCharWidth(1)
                    .Selection.TypeParagraph()
                    .Selection.Paragraphs(1).Outdent()
                End If
                '改行を追加する
                .Selection.TypeParagraph()
                '文書頭に移動する
                .Selection.HomeKey(6)

                'クリップボード上のデータをクリアする
                Clipboard.SetDataObject(New Object)

            End With

        Catch ex As Exception
            If bOpen = True Then
                'oWordDoc.Documents.Close()
                'oWordDoc.Application.Quit()
                'oWordDoc = Nothing
                oWpApp.ActiveWindow.Close()
            End If
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub JumpRegionStart_Word(ByRef oWpApp As Object, ByVal nMode As Integer, ByVal sMondaiID As String)

        Try
            Select Case nMode
                Case 0
                    oWpApp.Selection.GoTo(-1, , , "a" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "a")
                Case 1
                    oWpApp.Selection.GoTo(-1, , , "b" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "a")
                Case 2
                    oWpApp.Selection.GoTo(-1, , , "c" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "a")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub JumpRegionEnd_Word(ByRef oWpApp As Object, ByVal nMode As Integer, ByVal sMondaiID As String)

        Try
            Select Case nMode
                Case 0
                    oWpApp.Selection.GoTo(-1, , , "a" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "b")
                Case 1
                    oWpApp.Selection.GoTo(-1, , , "b" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "b")
                Case 2
                    oWpApp.Selection.GoTo(-1, , , "c" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "b")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub CopyAndPaste_Ichitaro(ByVal sDocFilePath As String,
                                      ByRef oWpApp As Object,
                                      ByVal nMode As Integer,
                                      ByVal nRow As Integer,
                                      ByVal nCount As Integer,
                                      ByVal sMondaiID As String)

        Dim bOpen As Boolean = False
        Dim bShoumonAns As Boolean = False
        Dim bShoumonExp As Boolean = False

        Try
            With oWpApp.TaroLibrary

                .DisplayMode = 0 'oTaro.Application.WindowState = 2
                .ErrorBreakMode(0, 0, 0)
                oWpApp.Documents.Open(sDocFilePath, , , , , True, , 3)
                oWpApp.Visible = False
                bOpen = True
                JumpRegionStart_Ichitaro(oWpApp, nMode, sMondaiID)
                '小問単位の解答の場合、文字選択モードにする
                If nMode = 1 And
                   pv_bIsUnitDaimon = False And
                   sMondaiID.Substring(sMondaiID.Length - 2, 2) <> "00" Then
                    .RangeMode = 1
                    bShoumonAns = True
                End If
                '小問単位の解説の場合、文字選択モードにする
                If nMode = 2 And
                   pv_bIsUnitDaimon = False And
                   sMondaiID.Substring(sMondaiID.Length - 2, 2) <> "00" Then
                    .RangeMode = 1
                    bShoumonExp = True
                End If
                'それ以外の場合、行選択モードにする
                If bShoumonAns = False And bShoumonExp = False Then
                    .RangeMode = 2
                End If
                .RangeStart()
                JumpRegionEnd_Ichitaro(oWpApp, nMode, sMondaiID)
                '小問単位の解答、小問単位の解説以外の場合、１文字戻る
                If bShoumonAns = False And bShoumonExp = False Then
                    .PreviousCharacter(1)
                End If
                .RangeEnd()
                .Clip()
                Try
                    .QuitDocumentWindow()
                Catch ex As Exception
                    '原因不明の一太郎の内部エラーを回避
                End Try
                bOpen = False

                '新規文書の文書末にペーストする
                .JumpEnd()
                '問題（or 解答 or 解説）番号を書き込む
                .InputFont("ＭＳ ゴシック")
                .InputSizePoint(14)
                .InputBold()
                Select Case nMode
                    Case 0
                        .Insert(IIf(CTSettings.Instance.subjectNameSubCD = "J", BOOKMARK_JDOC(nCount), BOOKMARK_DOC(nCount)), 0)
                    Case 1
                        .Insert(IIf(CTSettings.Instance.subjectNameSubCD = "J", BOOKMARK_JANS(nCount), BOOKMARK_ANS(nCount)), 0)
                    Case 2
                        .Insert(IIf(CTSettings.Instance.subjectNameSubCD = "J", BOOKMARK_JEXP(nCount), BOOKMARK_EXP(nCount)), 0)
                End Select
                '入試情報を書き込む
                .InputFont("ＭＳ ゴシック")
                .InputSizePoint(11)
                .InputBold()
                .Insert(GetTestOutputInfo(nRow), 0)
                .InputCharacter()
                .InsertReturn()
                If nMode = 0 Then
                    .InsertReturn()
                End If
                'ペーストする
                .Paste()
                '小問単位の解答の場合、改行を追加する
                If bShoumonAns = True Then
                    .IndentControl(1)
                    .IndentControl(1)
                    .IndentControl(1)
                    .IndentControl(1)
                    .IndentControl(1)
                    .InsertReturn()
                    .IndentControl(2)
                    .IndentControl(2)
                    .IndentControl(2)
                    .IndentControl(2)
                    .IndentControl(2)
                    .InsertReturn()
                End If
                '小問単位の解説の場合、改行を追加する
                If bShoumonExp = True Then
                    .IndentControl(1)
                    .IndentControl(1)
                    .IndentControl(1)
                    .IndentControl(1)
                    .IndentControl(1)
                    .InsertReturn()
                    .IndentControl(2)
                    .IndentControl(2)
                    .IndentControl(2)
                    .IndentControl(2)
                    .IndentControl(2)
                    .InsertReturn()
                End If
                '文書頭に移動する
                .JumpStart()

                'クリップボード上のデータをクリアする
                Clipboard.SetDataObject(New Object)

            End With

        Catch ex As Exception
            If bOpen = True Then
                'oTaro.Documents.Close()
                'oTaro.Application.Quit()
                'oTaro = Nothing
                'oWpApp.TaroLibrary.Quit()
                oWpApp.TaroLibrary.QuitDocumentWindow()
            End If
            MessageBox.Show(ex.Message & vbNewLine & vbNewLine &
                            MethodBase.GetCurrentMethod.Name & vbNewLine &
                            sDocFilePath & vbNewLine &
                            "[ " & nCount.ToString & ", " & nRow.ToString & " ]", MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            'If ex.Message = "内部エラーが発生しました。" Then
            '    MessageBox.Show("一太郎の内部エラーが発生しました。", MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            'Else
            '    MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
            '                    MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            'End If
        End Try

    End Sub

    Private Sub JumpRegionStart_Ichitaro(ByRef oWpApp As Object, ByVal nMode As Integer, ByVal sMondaiID As String)

        Try
            Select Case nMode
                Case 0
                    oWpApp.TaroLibrary.JumpBookmark("a" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "a")
                Case 1
                    oWpApp.TaroLibrary.JumpBookmark("b" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "a")
                Case 2
                    oWpApp.TaroLibrary.JumpBookmark("c" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "a")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub JumpRegionEnd_Ichitaro(ByRef oWpApp As Object, ByVal nMode As Integer, ByVal sMondaiID As String)

        Try
            Select Case nMode
                Case 0
                    oWpApp.TaroLibrary.JumpBookmark("a" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "b")
                Case 1
                    oWpApp.TaroLibrary.JumpBookmark("b" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "b")
                Case 2
                    oWpApp.TaroLibrary.JumpBookmark("c" & IIf(pv_bIsUnitDaimon, (sMondaiID.Substring(0, 1) & "0000"), sMondaiID) & "b")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function AddHistoryTable(ByRef sErrMsg As String) As String

        Dim sErrCode As String = ""

        Try
            sErrMsg = ""

            Dim dt As DataTable = CType(fgMakeTest.ItemsSource, DataView).Table
            Dim dtNow As Date = Now
            Dim nTestKey As Integer = 0
            Dim nTestID As Integer = 0
            Dim typHistory As HISTORY = Nothing

            sErrCode = GetMaxTestRenban(nTestKey, sErrMsg)
            If sErrCode <> "" Then
                Exit Function
            End If

            sErrCode = GetMaxTestID(nTestID, sErrMsg)
            If sErrCode <> "" Then
                Exit Function
            End If

            nTestKey += 1
            nTestID += 1

            For nRow As Integer = 0 To dt.Rows.Count - 1

                With dt.Rows(nRow)

                    typHistory.nTestKey = nTestKey
                    typHistory.nTestID = nTestID
                    typHistory.dtDate = dtNow
                    typHistory.sFileNo = .Item(ITEM_BINDING_S3).ToString
                    typHistory.sNyushiInfo = .Item(ITEM_BINDING_0).ToString
                    typHistory.sMondai = .Item(ITEM_BINDING_1).ToString
                    'typHistory.sMondaiThema = .Item(ITEM_BINDING_3).ToString
                    If .Item(ITEM_MAPPING_S5).ToString.Length = 0 Then
                        .Item(ITEM_MAPPING_S5) = " "
                    End If
                    typHistory.sFindItems = .Item(ITEM_MAPPING_S5).ToString
                    If .Item(ITEM_BINDING_2).ToString.Length = 0 Then
                        .Item(ITEM_BINDING_2) = " "
                    End If
                    typHistory.sTestMemo = .Item(ITEM_BINDING_2).ToString
                    typHistory.sMondaiID = .Item(ITEM_BINDING_S2).ToString
                    typHistory.sSetName = nTestID.ToString
                    typHistory.sNendoCode = .Item(ITEM_BINDING_S4).ToString
                    typHistory.sMondaiNo = .Item(ITEM_BINDING_S3).ToString.Substring(.Item(ITEM_BINDING_S3).ToString.Length - 1, 1)

                End With

                nTestKey += 1
                sErrCode = AddTestLogIndex(typHistory, sErrMsg)

            Next

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)

        Finally
            AddHistoryTable = sErrCode
        End Try

    End Function

    Private Sub ShowDialogDocOpened()

        If Not CTUserSettings.Instance.showDialogDocOpened Then
            Exit Sub
        End If

        Dim alert As New AlertDocOpenedWindow
        With alert
            Call .SetModeMakeTest(True)
            .Owner = Me
            .ShowDialog()
            If .IsDontCare Then
                Try
                    CTUserSettings.Instance.showDialogDocOpened = False
                    'CTUserSettings.SaveToXmlFile()
                    Call SetRegValue("ShowDialogDocOpened", CTUserSettings.Instance.showDialogDocOpened.ToString)

                Catch ex As Exception
                    MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                    MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
                End Try
            End If
        End With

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
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                                    Try
                                        My.Computer.FileSystem.CopyFile(d, System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                                                  DOCAPP_WORD,
                                                                                                  System.IO.Path.GetFileName(d)),
                                                                           FileIO.UIOption.AllDialogs, FileIO.UICancelOption.DoNothing)
                                    Catch ex As Exception
                                    End Try
                                End If
                            Case ".jtt", ".jttc"
                                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_ICHITARO.ToLower Then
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
                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_WORD.ToLower Then
                    SetPaperSizeList(lboxPaperFormat, DOCAPP_WORD)
                End If
                If CTUserSettings.Instance.initDocApp.ToLower = DOCAPP_ICHITARO.ToLower Then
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
                                    If CTUserSettings.Instance.initDocApp.ToLower <> DOCAPP_WORD.ToLower Then
                                        e.Effects = DragDropEffects.None
                                        Exit Do
                                    End If
                                Case ".jtt", ".jttc"
                                    If CTUserSettings.Instance.initDocApp.ToLower <> DOCAPP_ICHITARO.ToLower Then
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
                    Exit Do
                Loop While True
            End If

            e.Handled = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region
End Class
