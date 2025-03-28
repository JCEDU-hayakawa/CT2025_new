Imports System.ComponentModel
Imports System.Data
Imports System.Reflection
Imports System.Text.RegularExpressions
Imports System.Windows.Controls.Primitives
Imports C1.WPF
Imports C1.WPF.FlexGrid
Imports C1.WPF.RichTextBox.Documents
Imports LinqToXaml
Imports Microsoft.Win32

Class MainWindow

    Class SearchTreeCellFactory
        Inherits CellFactory

        Private parentWindow As MainWindow

        Public Sub New(parent As MainWindow)
            parentWindow = parent
        End Sub

        Public Overrides Sub CreateCellContent(grid As C1FlexGrid, cell As Border, range As CellRange)
            Dim stackPanel As New StackPanel With {.Orientation = Orientation.Horizontal}
            Dim textBlock1 As New TextBlock()
            Dim textBlock2 As New TextBlock()
            'Dim button As New Button With {.Content = "⊗", .Tag = grid.Columns.Count.ToString, .VerticalContentAlignment = VerticalAlignment.Top, .Background = Brushes.Transparent, .BorderBrush = Brushes.Transparent}
            AddHandler textBlock1.MouseLeftButtonUp, AddressOf parentWindow.fgSearchTree_TextBlock1MouseLeftButtonUp
            AddHandler textBlock2.MouseLeftButtonUp, AddressOf parentWindow.fgSearchTree_TextBlock2MouseLeftButtonUp
            'AddHandler button.Click, AddressOf parentWindow.fgSearchTree_TextBlock2MouseLeftButtonUp
            If TypeOf grid(range.Row, range.Column) Is SearchTreeMyData Then
                Dim item As SearchTreeMyData = CType(grid(range.Row, range.Column), SearchTreeMyData)
                With textBlock1
                    .Text = item.Joken
                    .TextDecorations = TextDecorations.Underline
                End With
            End If
            stackPanel.Children.Add(textBlock1)
            If textBlock1.Text <> "全レコード" Then
                'stackPanel.Children.Add(button)
                With textBlock2
                    .Text = STR_TREEBUTTON
                    .FontSize = .FontSize + 2
                    .Foreground = Brushes.Black
                End With
                stackPanel.Children.Add(textBlock2)
            End If
            cell.Child = stackPanel
        End Sub
    End Class

    Class SearchTreeMyData
        Public Property Joken As String
    End Class

#Region "<<<< 定数 >>>>"
    Private Const STR_TREEPAUSE As String = ">"                            '検索条件ツリーの項目区切り文字列
    Private Const STR_TREEBUTTON As String = "⊗"                           '検索条件ツリーの項目削除ボタンキャプション
    Private Const STR_TREENOT As String = "NOT("                           '検索条件ツリーのNOT検索接頭語文字列
    Private Const STR_TREENOTEND As String = ")"                           '検索条件ツリーのNOT検索接尾語文字列
    Private Const STR_TREEORSEP As String = " + "                          '検索条件ツリーのOR検索区切り文字列
    Private Const STR_TREEFREEMONDAI As String = "問題文 ["                '検索条件ツリーの全文検索接頭語文字列（問題文検索）
    Private Const STR_TREEFREEMEMO As String = "メモ・備考 ["              '検索条件ツリーの全文検索接頭語文字列（メモ・備考検索）
    Private Const STR_TREEFREEBUNRUI As String = "検索分類名 ["            '検索条件ツリーの全文検索接頭語文字列（検索分類名検索）
    Private Const STR_TREEFREEEND As String = "]"                          '検索条件ツリーの全文検索接尾語文字列
    Private Const STR_TREESAKUIN As String = "索引 ["                      '検索条件ツリーの索引検索接頭語文字列
    Private Const STR_TREESAKUINEND As String = "]"                        '検索条件ツリーの索引検索接尾語文字列
    Private Const STR_ALLRECORDS As String = "全レコード"                  '条件なし時の検索条件ツリー項目文字列
    Private Const STR_ALLRECORDSJK As String = ""                          '条件なし時の検索条件文字列（TestLogIndexへの記録用）
    Private Const APPEND_ITEMWIDTH As Integer = 5                          '検索条件ツリー項目幅追加分

    Private URL_WEBUPDATE As String = "http://update.jc-edu.co.jp/CT" & CTYEAR & "/" & MY_SUBJECT_CODE & "/"
    Private Const FILE_WEBUPDATE As String = "Update.txt"
    Private Const FILE_WEBUPDTEST As String = "Test.txt"

    Private Const STR_DDRESULT As String = "fgResult"                      'Ｄ＆Ｄソース（検索結果）
    Private Const STR_DDHISTORY As String = "tvHistory"                    'Ｄ＆Ｄソース（ヒストリー）
    Private Const ITEM_ACTIVENODE As String = "nodeItem"                   '編集対象のヒストリーノード

    Private Const TIPS_SRCHSHOW As String = "検索エリアを閉じます"         'ツールチップ：検索エリアを開いている時
    Private Const TIPS_SRCHHIDE As String = "検索エリアを開きます"         'ツールチップ：検索エリアを閉じている時
    Private Const TIPS_HISTORYSHOW As String = "ヒストリーエリアを閉じます" 'ツールチップ：ヒストリーエリアを開いている時
    Private Const TIPS_HISTORYHIDE As String = "ヒストリーエリアを開きます" 'ツールチップ：ヒストリーエリアを閉じている時
    Private Const TIPS_PREVSHOW As String = "プレビューエリアを閉じます"   'ツールチップ：プレビューエリアを開いている時
    Private Const TIPS_PREVHIDE As String = "プレビューエリアを開きます"   'ツールチップ：プレビューエリアを閉じている時
    Private Const TIPS_SRCHHISTORYSHOW As String = "検索入力、ヒストリーエリアを閉じます" 'ツールチップ：検索入力、ヒストリーエリアを開いている時
    Private Const TIPS_SRCHHISTORYHIDE As String = "検索入力、ヒストリーエリアを開きます" 'ツールチップ：検索入力、ヒストリーエリアを閉じている時
    Private Const TIPS_KANIMAX As String = "問題簡易表示を戻します"        'ツールチップ：問題簡易表示エリアを最大表示している時
    Private Const TIPS_KANIMIN As String = "問題簡易表示を広げます"        'ツールチップ：問題簡易表示エリアを標準表示している時
    Private Const TIPS_BTNLOCK As String = "書き込み可能にします"          'ツールチップ：書き込み不可の時
    Private Const TIPS_BTNUNLOCK As String = "書き込み不可にします"        'ツールチップ：書き込み可能の時

    Private Const ITEM_EXPORT_S1 As String = "共通問題情報"

    Private Const HEADER_HISTORY As String = "ﾃｽﾄｷｰ,ﾃｽﾄID,作成日時,FileNo,年度・科目,設問,単元・内容,検索条件,メモ,MondaiID,問題作成時名称,作成問題番号"
#End Region

#Region "<<<< 変数 >>>>"
    Public Enum ST_JOKEN
        JokenAll = 0
        JokenKihonKamoku = 1
        JokenKihonKatei
        JokenKihonHontsui
        JokenKihonMemo
        JokenNendo
        JokenSakuin
        JokenFreeword
        'JokenNaiyouOld
        JokenNaiyouOldDai
        JokenNaiyouOldChu
        JokenNaiyouOldSho
        JokenNaiyouNew
    End Enum
    Private pv_sSTColumn() As String                                       '検索条件ツリー項目
    Private pv_nSTJoken() As ST_JOKEN                                      '検索条件ツリー項目の各検索条件 'ADD CT2024
    Private pv_sSTWhere() As String                                        '検索条件ツリー項目の各WHERE句  'ADD CT2024
    Private pv_sSTJokenCode() As String                                    '検索条件ツリー項目の分類コード（問題内容 新課程の時のみ保存）'ADD CT2025
    Private pv_nSTMouseDownCol As Integer = -1                             '検索条件ツリーでMouseDownした時の列番号
    Private pv_sNowJK As String                                            '現在指定されている検索条件文字列
    Private pv_fgBeforePreviewGrid As C1FlexGrid = Nothing                 '直前にプレビュー表示したグリッド
    Private pv_nBeforePreviewRow As Integer = Nothing                      '直前にプレビュー表示した行番号
    Private pv_bMultiRowAccessed As Boolean = False                        'True；複数行の処理中
    Private pv_nActiveGrid As Integer = 0                                  'アクティブなグリッド（0；検索結果，1；テストトレイ）
    Private pv_pointDropDownInitial As Point = New Point()                 'Ｄ＆Ｄ開始座標
    Private pv_sDragDropSource As String = String.Empty                    'Ｄ＆Ｄソース
    Private pv_objDragDropData As Object = Nothing                         'Ｄ＆Ｄオブジェクト
    Private pv_nMouseDownRow As Integer                                    'テストトレイでMouseDownした時の行
    Private pv_nMouseDownCol As Integer                                    'テストトレイでMouseDownした時の列
    Private pv_bClosingForm As Boolean = False                             'MainWindow_Closing()でTrue
    Private pv_sJKOptionKEYWORD1 As String = ""                            '検索条件キーワード1
    Private pv_sJKOptionKEYWORD2 As String = ""                            '検索条件キーワード2
    Private pv_sJKOptionKEYWORD3 As String = ""                            '検索条件キーワード3
    Private pv_sJKOptionKEYWORD4 As String = ""                            '検索条件除外キーワード
    Private pv_sBeforeEditNode As String = ""                              'ノード
    Private pv_tooltipItemHint As New ToolTip                              'リストボックスアイテムのツールチップ
    Private pv_dTextSizeS As Double = 11                                   '問題簡易表示のテキストサイズ（S）
    Private pv_dTextSizeM As Double = 13                                   '問題簡易表示のテキストサイズ（M）
    Private pv_dTextSizeL As Double = 15                                   '問題簡易表示のテキストサイズ（L）
    Private pv_brushBackgroundEven As Brush
    Private pv_brushBackgroundOdd As Brush

    Private pv_UpdateProgressWindow As UpdateProgressWindow = Nothing
    Private pv_WorkingProgressWindow As WorkingProgress = Nothing
    Private pv_bSilentClose As Boolean = False
    Private pv_bUpdateSkip As Boolean = False
#End Region

#Region "<<<< 初期処理 >>>>"
    Private Sub SetKamokuSentaku()

        Try
            '索引検索タブの科目毎の設定
            If MY_SUBJECT_CODE = "E" Or
               MY_SUBJECT_CODE = "J" Or
               MY_SUBJECT_CODE = "M" Then
                '英語、国語、数学 は索引検索タブを非表示
                'TabCtrKensakuJoken.Items.Remove(TabCtrKensakuJoken.FindName("modeSakuin"))
                TabCtrKensakuJoken.Children.Remove(TabCtrKensakuJoken.FindName("modeSakuin"))
            End If
            If MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
                If CTSettings.Instance.subjectNameSubCD = "X" Then
                    '理科総合は索引検索タブを非表示
                    'TabCtrKensakuJoken.Items.Remove(TabCtrKensakuJoken.FindName("modeSakuin"))
                    TabCtrKensakuJoken.Children.Remove(TabCtrKensakuJoken.FindName("modeSakuin"))
                End If
            End If

            '旧課程検索タブの科目毎の設定
            If MY_SUBJECT_CODE = "M" Then
                '数学は、旧課程検索タブを非表示
                'TabCtrKensakuJoken.Items.Remove(TabCtrKensakuJoken.FindName("modeOldKatei"))
                TabCtrKensakuJoken.Children.Remove(TabCtrKensakuJoken.FindName("modeOldKatei"))
                rdoJKKamoku1.IsChecked = True
            End If
            If MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
                If CTSettings.Instance.subjectNameSubCD <> "X" Then
                    '理科（総合以外）は旧課程検索タブを非表示
                    'TabCtrKensakuJoken.Items.Remove(TabCtrKensakuJoken.FindName("modeOldKatei"))
                    TabCtrKensakuJoken.Children.Remove(TabCtrKensakuJoken.FindName("modeOldKatei"))
                    rdoJKKamoku1.IsChecked = True
                End If
            End If

            '新課程検索タブの科目毎の設定
            If MY_SUBJECT_CODE = "J" Or
               MY_SUBJECT_CODE = "E" Or
               MY_SUBJECT_CODE = "Z1" Or
               MY_SUBJECT_CODE = "Z2" Then
                '国語、英語、社会 は新課程検索タブを非表示
                'TabCtrKensakuJoken.Items.Remove(TabCtrKensakuJoken.FindName("modeNewKatei"))
                TabCtrKensakuJoken.Children.Remove(TabCtrKensakuJoken.FindName("modeNewKatei"))
            End If
            If MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
                If CTSettings.Instance.subjectNameSubCD = "X" Then
                    '理科総合は新課程検索タブを非表示
                    'TabCtrKensakuJoken.Items.Remove(TabCtrKensakuJoken.FindName("modeNewKatei"))
                    TabCtrKensakuJoken.Children.Remove(TabCtrKensakuJoken.FindName("modeNewKatei"))
                End If
            End If

            '新課程検索タブの科目毎の設定
            If MY_SUBJECT_CODE = "M" Then               '*********************** 数学
                rdoJKKamoku1.Content = "数学Ⅰ"
                rdoJKKamoku2.Content = "数学Ⅱ"
            ElseIf MY_SUBJECT_CODE = "Y1" Or
                   MY_SUBJECT_CODE = "Y2" Then          '*********************** 理科
                If CTSettings.Instance.subjectNameSubCD = "X" Then              '理科総合
                    rdoJKKamoku1.Content = "理科総合基礎"
                    rdoJKKamoku2.Content = "理科総合"
                ElseIf CTSettings.Instance.subjectNameSubCD = "P" Then          '物理
                    rdoJKKamoku1.Content = "物理基礎"
                    rdoJKKamoku2.Content = "物理"
                ElseIf CTSettings.Instance.subjectNameSubCD = "C" Then          '化学
                    rdoJKKamoku1.Content = "化学基礎"
                    rdoJKKamoku2.Content = "化学"
                ElseIf CTSettings.Instance.subjectNameSubCD = "B" Then          '生物
                    rdoJKKamoku1.Content = "生物基礎"
                    rdoJKKamoku2.Content = "生物"
                ElseIf CTSettings.Instance.subjectNameSubCD = "T" Then          '地学
                    rdoJKKamoku1.Content = "地学基礎"
                    rdoJKKamoku2.Content = "地学"
                End If
                rdoJKKamoku3.Visibility = Visibility.Hidden
                rdoJKKamoku4.Visibility = Visibility.Hidden
                rdoJKKamoku6.Visibility = Visibility.Collapsed
                rdoJKKamoku7.Visibility = Visibility.Hidden
            End If

            '基本検索タブの科目毎の設定
            If MY_SUBJECT_CODE = "M" Then               '*********************** 数学
                btnJKKamoku1.Content = "数学Ⅰ"
                btnJKKamoku2.Content = "数学Ⅰ・Ａ"
                btnJKKamoku3.Content = "数学Ⅱ・Ｂ・Ｃ"
                btnJKKamoku4.Content = "情報Ⅰ"
                btnJKKamokuH1.Visibility = Visibility.Collapsed
                btnJKKamokuH2.Visibility = Visibility.Collapsed
                btnJKKamokuW1.Visibility = Visibility.Collapsed
                btnJKKamokuW2.Visibility = Visibility.Collapsed
                btnJKKamokuG1.Visibility = Visibility.Collapsed
                btnJKKamokuG2.Visibility = Visibility.Collapsed
            ElseIf MY_SUBJECT_CODE = "Y1" Or
                   MY_SUBJECT_CODE = "Y2" Then          '*********************** 理科
                If CTSettings.Instance.subjectNameSubCD = "X" Then          '理科総合
                    btnJKKamoku1.Content = "理科総合Ａ"
                    btnJKKamoku2.Content = "理科総合Ｂ"
                    btnJKKamoku1.Margin = New Thickness(5, 4, 4, 12)
                    btnJKKamoku2.Margin = New Thickness(4, 4, 5, 12)
                    btnJKKatei4.Visibility = Visibility.Collapsed
                    lblJKKatei4.Visibility = Visibility.Collapsed
                    lblJKKatei1.Visibility = Visibility.Visible
                    btnJKKatei1.Content = "2006～2015"
                Else                                                        'その他
                    lblJKKamoku.Visibility = Visibility.Collapsed
                    btnJKKamoku1.Visibility = Visibility.Collapsed
                    btnJKKamoku2.Visibility = Visibility.Collapsed
                End If
                btnJKKamoku3.Visibility = Visibility.Collapsed
                btnJKKamoku4.Visibility = Visibility.Collapsed
                btnJKKamokuH1.Visibility = Visibility.Collapsed
                btnJKKamokuH2.Visibility = Visibility.Collapsed
                btnJKKamokuW1.Visibility = Visibility.Collapsed
                btnJKKamokuW2.Visibility = Visibility.Collapsed
                btnJKKamokuG1.Visibility = Visibility.Collapsed
                btnJKKamokuG2.Visibility = Visibility.Collapsed
            ElseIf MY_SUBJECT_CODE = "Z1" Or
                   MY_SUBJECT_CODE = "Z2" Then          '*********************** 社会
                If CTSettings.Instance.subjectNameSubCD = "H" Then          '日本史
                    lblJKKamokuH.Visibility = Visibility.Visible
                    btnJKKamokuW1.Visibility = Visibility.Collapsed
                    btnJKKamokuW2.Visibility = Visibility.Collapsed
                    btnJKKamokuG1.Visibility = Visibility.Collapsed
                    btnJKKamokuG2.Visibility = Visibility.Collapsed
                ElseIf CTSettings.Instance.subjectNameSubCD = "W" Then      '世界史
                    lblJKKamokuW.Visibility = Visibility.Visible
                    btnJKKamokuH1.Visibility = Visibility.Collapsed
                    btnJKKamokuH2.Visibility = Visibility.Collapsed
                    btnJKKamokuG1.Visibility = Visibility.Collapsed
                    btnJKKamokuG2.Visibility = Visibility.Collapsed
                ElseIf CTSettings.Instance.subjectNameSubCD = "G" Then      '地理
                    lblJKKamokuG.Visibility = Visibility.Visible
                    btnJKKamokuH1.Visibility = Visibility.Collapsed
                    btnJKKamokuH2.Visibility = Visibility.Collapsed
                    btnJKKamokuW1.Visibility = Visibility.Collapsed
                    btnJKKamokuW2.Visibility = Visibility.Collapsed
                Else
                    btnJKKamokuH1.Visibility = Visibility.Collapsed
                    btnJKKamokuH2.Visibility = Visibility.Collapsed
                    btnJKKamokuW1.Visibility = Visibility.Collapsed
                    btnJKKamokuW2.Visibility = Visibility.Collapsed
                    btnJKKamokuG1.Visibility = Visibility.Collapsed
                    btnJKKamokuG2.Visibility = Visibility.Collapsed
                End If
                lblJKKamoku.Visibility = Visibility.Collapsed
                btnJKKamoku1.Visibility = Visibility.Collapsed
                btnJKKamoku2.Visibility = Visibility.Collapsed
                btnJKKamoku3.Visibility = Visibility.Collapsed
                btnJKKamoku4.Visibility = Visibility.Collapsed
            Else                                        '*********************** その他
                lblJKKamoku.Visibility = Visibility.Collapsed
                btnJKKamoku1.Visibility = Visibility.Collapsed
                btnJKKamoku2.Visibility = Visibility.Collapsed
                btnJKKamoku3.Visibility = Visibility.Collapsed
                btnJKKamoku4.Visibility = Visibility.Collapsed
                btnJKKamokuH1.Visibility = Visibility.Collapsed
                btnJKKamokuH2.Visibility = Visibility.Collapsed
                btnJKKamokuW1.Visibility = Visibility.Collapsed
                btnJKKamokuW2.Visibility = Visibility.Collapsed
                btnJKKamokuG1.Visibility = Visibility.Collapsed
                btnJKKamokuG2.Visibility = Visibility.Collapsed
            End If

            '年度検索タブの科目毎の設定
            If MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then              '*********************** 理科
                If CTSettings.Instance.subjectNameSubCD = "X" Then              '理科総合
                    chkJKNendo2015.Margin = chkJKNendo2025.Margin
                    chkJKNendo2002.Margin = chkJKNendo2005.Margin
                    chkJKNendo2005.Margin = chkJKNendo2008.Margin
                    chkJKNendo2004.Margin = chkJKNendo2007.Margin
                    chkJKNendo2003.Margin = chkJKNendo2006.Margin
                    Grid.SetRow(chkJKNendo2015, 0)
                    Grid.SetRow(chkJKNendo2014, 1)
                    Grid.SetRow(chkJKNendo2013, 2)
                    Grid.SetRow(chkJKNendo2012, 3)
                    Grid.SetRow(chkJKNendo2011, 4)
                    Grid.SetRow(chkJKNendo2010, 5)
                    Grid.SetRow(chkJKNendo2009, 6)
                    Grid.SetRow(chkJKNendo2008, 7)
                    Grid.SetRow(chkJKNendo2007, 8)
                    Grid.SetRow(chkJKNendo2006, 9)
                    Grid.SetRow(chkJKNendo2005, 10)
                    Grid.SetRow(chkJKNendo2004, 11)
                    Grid.SetRow(chkJKNendo2003, 12)
                    Grid.SetColumn(chkJKNendo2005, 0)
                    Grid.SetColumn(chkJKNendo2004, 0)
                    Grid.SetColumn(chkJKNendo2003, 0)
                    Grid.SetRow(chkJKNendo2002, 0)
                    Grid.SetRow(chkJKNendo2001, 1)
                    Grid.SetRow(chkJKNendo2000, 2)
                    Grid.SetRow(chkJKNendo1999, 3)
                    Grid.SetRow(chkJKNendo1998, 4)
                    Grid.SetRow(chkJKNendo1997, 5)
                    Grid.SetRow(chkJKNendo1996, 6)
                    Grid.SetRow(chkJKNendo1995, 7)
                    Grid.SetRow(chkJKNendo1994, 8)
                    Grid.SetRow(chkJKNendo1993, 9)
                    Grid.SetRow(chkJKNendo1992, 10)
                    Grid.SetRow(chkJKNendo1991, 11)
                    Grid.SetRow(chkJKNendo1990, 12)
                    chkJKNendo2025.Visibility = Visibility.Hidden
                    chkJKNendo2024.Visibility = Visibility.Hidden
                    chkJKNendo2023.Visibility = Visibility.Hidden
                    chkJKNendo2022.Visibility = Visibility.Hidden
                    chkJKNendo2021.Visibility = Visibility.Hidden
                    chkJKNendo2020.Visibility = Visibility.Hidden
                    chkJKNendo2019.Visibility = Visibility.Hidden
                    chkJKNendo2018.Visibility = Visibility.Hidden
                    chkJKNendo2017.Visibility = Visibility.Hidden
                    chkJKNendo2016.Visibility = Visibility.Hidden
                End If
                chkJKNendo1989.Visibility = Visibility.Hidden
                chkJKNendo1988.Visibility = Visibility.Hidden
                chkJKNendo1987.Visibility = Visibility.Hidden
            ElseIf MY_SUBJECT_CODE = "Z1" Or
                   MY_SUBJECT_CODE = "Z2" Then          '*********************** 社会
                chkJKNendo1989.Visibility = Visibility.Hidden
                chkJKNendo1988.Visibility = Visibility.Hidden
                chkJKNendo1987.Visibility = Visibility.Hidden
            End If

            '一太郎メニューの可／不可の設定
            If MY_SUBJECT_CODE = "M" Or
               MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
                MenuFOpenIchitaro.IsEnabled = False
            End If

            '単語に一致／部分一致の制御
            pv_bHilightAgreementWord = (MY_SUBJECT_CODE = "E")

            '基本検索タブを選択
            'TabCtrKensakuJoken.SelectedIndex = 0
            modeKihon.IsExpanded = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub SetToolTips()

        Try
            btnListenSound.ToolTip = "選択した問題を音声で読み上げます"
            'btnMondai.ToolTip = "問題ファイルの編集"
            'btnKaitou.ToolTip = "解答ファイルの編集"
            btnDispPDF.ToolTip = "選択した問題をPDFで開きます"
            btnDispText.ToolTip = "選択した問題をテキストエディタで開きます"
            btnDispWpAppAll.ToolTip = "選択した問題をワープロソフトで開きます(全問)"
            btnDispWpApp.ToolTip = "選択した問題をワープロソフトで開きます(単問)"
            btnDispWpAppAns.ToolTip = "選択した問題の解答をワープロソフトで開きます"
            btnDispWpExp.ToolTip = "選択した問題の解説をワープロソフトで開きます"
            btnDispInfo.ToolTip = "選択した問題の分析をPDFで開きます"

            btnSizeKaniHyouji.ToolTip = TIPS_KANIMIN
            btnLockKaniHyouji.ToolTip = TIPS_BTNLOCK
            btnLockBikou.ToolTip = TIPS_BTNLOCK
            btnLockMemo.ToolTip = TIPS_BTNLOCK

            btnJKBack.ToolTip = "検索条件を戻します"
            btnJKForward.ToolTip = "検索条件を進めます"
            btnClearJoken.ToolTip = "条件入力欄をクリアします"

            btnExpResult.ToolTip = "検索結果をCSV形式にエクスポートします"
            btnPutTray.ToolTip = "チェックのついた問題をテストトレイに追加します"
            btnAllChecked.ToolTip = "表示されている全問題にチェックをつけます"
            btnAllUnChecked.ToolTip = "表示されている全問題のチェックをはずします"

            btnRecFirst.ToolTip = "最初のデータ"
            btnRecPrev.ToolTip = "前のデータ"
            btnRecNext.ToolTip = "次のデータ"
            btnRecLast.ToolTip = "最後のデータ"
            btnUp.ToolTip = "選択行を上へ移動"
            btnDown.ToolTip = "選択行を下へ移動"
            btnPrintTest.ToolTip = "選択されたテスト問題でテストを自動作成します"
            btnClearAll.ToolTip = "検索項目をすべて削除します"

            btnJKBack2.ToolTip = "検索条件を戻します"
            btnClearJoken2.ToolTip = "条件入力欄をクリアします"

            btnGo.ToolTip = "キーワード検索を行います"
            btnGoHelp.ToolTip = "キーワード検索の使い方を開きます"

            btnJKKamoku1.ToolTip = btnJKKamoku1.Content & "の条件で検索を行ないます"
            btnJKKamoku2.ToolTip = btnJKKamoku2.Content & "の条件で検索を行ないます"
            btnJKKamoku3.ToolTip = btnJKKamoku3.Content & "の条件で検索を行ないます"
            btnJKKamoku4.ToolTip = btnJKKamoku4.Content & "の条件で検索を行ないます"
            btnJKKatei1.ToolTip = "2006～2014年度の条件で検索を行ないます"
            btnJKKatei2.ToolTip = "1997～2005年度の条件で検索を行ないます"
            btnJKKatei3.ToolTip = "～1996年度の条件で検索を行ないます"
            btnJKKatei4.ToolTip = "2025年度～の条件で検索を行ないます"
            btnJKKatei5.ToolTip = "2015～2024年度の条件で検索を行ないます"
            btnJKShiken1.ToolTip = "本試験の条件で検索を行ないます"
            btnJKShiken2.ToolTip = "追試験の条件で検索を行ないます"
            btnJKMemo1.ToolTip = "メモありの条件で検索を行ないます"
            btnJKMemo2.ToolTip = "メモなしの条件で検索を行ないます"

            btnJKNendoAllOn.ToolTip = "すべてにチェックをつけます"
            btnJKNendoAllOff.ToolTip = "すべてのチェックをはずします"
            btnJKNendoExec.ToolTip = "年度検索を行ないます"

            btnJKMondaiNaiyou.ToolTip = "問題内容検索を行ないます"
            btnJKNewMondaiNaiyo.ToolTip = "問題内容検索を行ないます"

            btnInpHistory.ToolTip = "CSV形式のヒストリーをインポートします"
            btnExpHistory.ToolTip = "ヒストリーをCSV形式にエクスポートします"

            With btnAreaHistorySplitter
                .Tag = "C"
                .ToolTip = TIPS_SRCHSHOW
            End With
            With btnAreaSearchSplitter
                .Tag = "C"
                .ToolTip = TIPS_HISTORYSHOW
            End With
            With btnAreaKensakuSplitter
                .Tag = "0"
                .ToolTip = TIPS_SRCHHISTORYSHOW
            End With
            With btnAreaPrevSplitter
                .Tag = "0"
                .ToolTip = TIPS_PREVSHOW
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ClearJoken()

        Try
            Me.Focus()
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Call InitSearchTree()
            Call InitSQL()

            For Each cb As CheckBox In CType(modeNendo.Content, DependencyObject).DescendantsAndSelf().OfType(Of CheckBox)()
                If cb.Name.Substring(0, 10).Equals("chkJKNendo") Then
                    cb.IsChecked = False
                End If
            Next

            chkJKMondaiNaiyouNot.IsChecked = False

            cboFreeWord.Text = ""

            Call SetDaibunruiWord()

            Call GetRecords()
            Call ShowRecCount()

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub
#End Region

#Region "<<<< 実行時処理 >>>>"
    Public Sub GetFileID(ByVal fgGrid As C1FlexGrid, ByVal nRow As Integer, ByRef sFileID As String, ByRef sMondaiID As String, ByRef sDaimonNo As String)

        Try
            sFileID = fgGrid.Item(nRow, ITEM_BINDING_S1) & ""
            sMondaiID = fgGrid.Item(nRow, ITEM_BINDING_S2) & ""
            sDaimonNo = fgGrid.Item(nRow, ITEM_BINDING_S3) & ""

        Catch ex As Exception
            sFileID = ""
            sMondaiID = ""
            sDaimonNo = ""
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ShowDialogDocOpened()

        If Not CTUserSettings.Instance.showDialogDocOpened Then
            Exit Sub
        End If

        Dim alert As New AlertDocOpenedWindow
        With alert
            Call .SetModeMakeTest(False)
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

    Private Sub GetDBFilePath()

        Dim sDatabasePath As String = System.IO.Path.Combine(CtCommonSettings.Instance.databaseDir)
        Dim sKamokuCD As String = CTSettings.Instance.subjectNameSubCD

        '' データベースファイル名を設定する
        pb_sIndexFilePath = System.IO.Path.Combine(sDatabasePath, "IndexTbl_" & sKamokuCD & ".mdb")
        pb_sNewIndexFilePath = System.IO.Path.Combine(sDatabasePath, "IndexTbl_" & sKamokuCD & "_v1??.mdb")
        If "" <> Dir(pb_sNewIndexFilePath) Then
            For nVersionIndex As Integer = 100 To 299
                pb_sNewIndexFilePath = System.IO.Path.Combine(sDatabasePath, "IndexTbl_" & sKamokuCD & "_v" & nVersionIndex.ToString("D3") & ".mdb")
                Try
                    If System.IO.File.Exists(pb_sNewIndexFilePath) Then
                        Exit For
                    End If
                Catch ex As Exception
                End Try
            Next
        Else
            pb_sNewIndexFilePath = System.IO.Path.Combine(sDatabasePath, "IndexTbl_" & sKamokuCD & "_v100.mdb")
        End If
        'pb_sIndexFilePath   ：今年度ディレクトリのIndexTbl_?.mdb
        'pb_sNewIndexFilePath：今年度ディレクトリのIndexTbl_?_v###.mdb
        pb_sOldIndexFileVersion = ""
        pb_sOldProgramName = PROJECT_LONGNAME & CTYEAR

        '過年度のデータベースファイル名の取得
        For n As Integer = (CTYEAR - 1) To 2005 Step -1
            Call GetDBFilePathSub(n, sKamokuCD)
            If pb_sOldIndexFilePath <> "" Then
                Exit For
            End If
        Next

        '旧データベースが存在する場合、データベース継承設定画面を表示
        Try
            If "" = pb_sOldIndexFilePath Then                           '旧バージョンが存在しない

                If System.IO.File.Exists(pb_sNewIndexFilePath) Then     '新バージョンインストール時のDBが存在する

                    If CTSettings.Instance.userLevelWindows = "" Then
                        CTSettings.Instance.userLevelWindows = IIf(IsAdministratorsMember(), USERLEVEL_ADMIN, USERLEVEL_NORMAL)
                    End If
                    If CTSettings.Instance.userLevelWindows.ToLower <> USERLEVEL_ADMIN.ToLower Then
                        My.Application.MainWindow.Visibility = Visibility.Collapsed
                        MessageBox.Show(MSG_ERR_S008, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        End
                    End If

                    Dim mdbinfo As System.IO.FileInfo = New System.IO.FileInfo(pb_sIndexFilePath)
                    If 1 < mdbinfo.Length Then
                        '現バージョンの旧DB→新DB継承
                        pb_sOldIndexFilePath = pb_sIndexFilePath
                        Dim fm As New SucceedDBWindow
                        fm.ShowDialog()
                    End If
                    Try
                        Kill(pb_sIndexFilePath)
                    Catch ex As Exception
                    End Try
                    Rename(pb_sNewIndexFilePath, pb_sIndexFilePath)
                    '問題データファイルのチェック
                    Call MenuTExistData_PerformClick(True)
                    Exit Sub
                    '新バージョン起動

                ElseIf System.IO.File.Exists(pb_sIndexFilePath) Then
                    '新バージョン通常起動

                Else
                    Throw New System.Exception(MSG_ERR_039 & "：" & pb_sIndexFilePath)
                End If

            Else                                                        '旧バージョンが存在する

                If System.IO.File.Exists(pb_sNewIndexFilePath) Then     '新バージョンインストール時のDBが存在する

                    If CTSettings.Instance.userLevelWindows = "" Then
                        CTSettings.Instance.userLevelWindows = IIf(IsAdministratorsMember(), USERLEVEL_ADMIN, USERLEVEL_NORMAL)
                    End If
                    If CTSettings.Instance.userLevelWindows.ToLower <> USERLEVEL_ADMIN.ToLower Then
                        My.Application.MainWindow.Visibility = Visibility.Collapsed
                        MessageBox.Show(MSG_ERR_S008, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        End
                    End If

                    Dim mdbinfo As System.IO.FileInfo = New System.IO.FileInfo(pb_sIndexFilePath)
                    If 1 < mdbinfo.Length Then
                        '現バージョンの旧DB→新DB継承
                        pb_sOldProgramName = PROJECT_LONGNAME & CTYEAR
                        pb_sOldIndexFilePath = pb_sIndexFilePath
                        Dim fm As New SucceedDBWindow
                        fm.ShowDialog()
                    Else
                        '旧バージョンの旧DB→新DB継承
                        Dim fm As New SucceedDBWindow
                        fm.ShowDialog()
                    End If
                    Try
                        Kill(pb_sIndexFilePath)
                    Catch ex As Exception
                    End Try
                    Rename(pb_sNewIndexFilePath, pb_sIndexFilePath)
                    '問題データファイルのチェック
                    Call MenuTExistData_PerformClick(True)
                    Exit Sub
                    '新バージョン起動

                ElseIf System.IO.File.Exists(pb_sIndexFilePath) Then
                    '新バージョン通常起動

                Else
                    Throw New System.Exception(MSG_ERR_039 & "：" & pb_sIndexFilePath)
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(MSG_ERR_039, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Stop)
            Me.Close()
            'End
        End Try

    End Sub

    Private Sub GetDBFilePathSub(ByVal nNendo As Integer, ByVal sKamokuCD As String)

        Try
            Dim sSubjectEN As String = CTSettings.Instance.subjectNameEN

            If nNendo <= 2006 Then
                If MY_SUBJECT_CODE = "Y1" Or
                   MY_SUBJECT_CODE = "Y2" Or
                   MY_SUBJECT_CODE = "Z1" Or
                   MY_SUBJECT_CODE = "Z2" Then
                    sSubjectEN = sSubjectEN.Replace("1", "").Replace("2", "")
                End If
            End If

            pb_sOldIndexFilePath = ""
            pb_sOldIndexFileVersion = ""

            'CT????のデータベースファイル名を取得
            If CTUserSettings.Instance.userLevel.ToLower = USERLEVEL_ADMIN.ToLower Then

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & nNendo.ToString("D4") & "\" & sSubjectEN, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            If 2009 < nNendo Then
                                pb_sOldIndexFilePath = System.IO.Path.Combine(regKey.GetValue("DatabaseDir", ""), "IndexTbl_" & sKamokuCD & ".mdb")
                            Else
                                pb_sOldIndexFilePath = System.IO.Path.Combine(regKey.GetValue("InstallDir", ""), "IndexTbl_" & sKamokuCD & ".mdb")
                            End If
                            regKey.Close()
                        End If
                    End Using
                    If Not System.IO.File.Exists(pb_sOldIndexFilePath) Then
                        Throw New System.Exception("")
                    End If
                    Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & nNendo.ToString("D4") & "\" & sSubjectEN & "\INFO", RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            Dim sPV As String = regKey.GetValue("ProductVersion", "")
                            Try
                                pb_sOldIndexFileVersion = Microsoft.VisualBasic.Left(sPV, 4)
                            Catch ex As Exception
                                pb_sOldIndexFileVersion = ""
                            End Try
                            regKey.Close()
                        End If
                    End Using
                    pb_sOldProgramName = PROJECT_LONGNAME & nNendo.ToString("D4")
                    baseKey.Close()
                End Using

            End If

        Catch ex As Exception
            pb_sOldIndexFilePath = ""
        End Try

        If pb_sOldProgramName = "" Or
           pb_sOldIndexFilePath = "" Or
           pb_sOldIndexFileVersion = "" Then
            pb_sOldProgramName = ""
            pb_sOldIndexFilePath = ""
            pb_sOldIndexFileVersion = ""
        End If

        'pb_sOldIndexFilePath；CT????ディレクトリのIndexTbl_?.mdb（CT????が存在しない場合は""）

    End Sub
#End Region

#Region "<<<< イベント処理 >>>>"
    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs) Handles MyBase.Loaded
        Me.Title = Me.Title.Replace(KEY_REPLACE_CTYEAR, CTYEAR)
        Me.Title = Me.Title.Replace(KEY_REPLACE_SUBJECT, CTSettings.Instance.subjectNameSubJP)
        'Me.lblCopyright.Content = Me.lblCopyright.Content.Replace(KEY_REPLACE_CTYEAR, CTYEAR)
        'Me.lblCopyright2.Content = Me.lblCopyright2.Content.Replace(KEY_REPLACE_CTYEAR, CTYEAR)
#If DEMO Then
        Me.Title &= VERSION_DEMO
#End If
    End Sub

    Private Sub MenuItem_SubmenuOpened(sender As Object, e As RoutedEventArgs)
        For Each m In CType(sender, MenuItem).Items
            If TypeOf m Is MenuItem Then
                m.Header = m.Header.Replace(KEY_REPLACE_CTYEAR, CTYEAR)
            End If
        Next
    End Sub
#End Region

#Region "<<<< メインウィンドウ イベント処理 >>>>"
    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        Me.Show()

    End Sub

    Private Sub MainWindow_Initialized(sender As Object, e As EventArgs) Handles Me.Initialized

        Call MenuTDarkMode_PerformClick()

    End Sub

    Private Sub MainWindow_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim bOpenOption As Boolean = False
        Dim sErrData As String = ""

        Try
            'DPIを取得
            Dim dpiX As Integer = CInt(GetType(SystemParameters).GetProperty("DpiX", BindingFlags.NonPublic Or BindingFlags.Static).GetValue(Nothing, Nothing))
            Dim dpiY As Integer = CInt(GetType(SystemParameters).GetProperty("Dpi", BindingFlags.NonPublic Or BindingFlags.Static).GetValue(Nothing, Nothing))
            '現在フォームが存在しているディスプレイを取得
            Dim screen As System.Windows.Forms.Screen = System.Windows.Forms.Screen.FromHandle(New System.Windows.Interop.WindowInteropHelper(Me).Handle)
            'ディスプレイの高さと幅を取得
            Dim screen_w As Integer = screen.WorkingArea.Width * 96 / dpiX  ' screen.Bounds.Width
            Dim screen_h As Integer = screen.WorkingArea.Height * 96 / dpiY ' screen.Bounds.Height

            With Me

                '規定サイズより画面が小さい場合、サイズ調整する
                If .Width >= screen_w Then
                    If .MinWidth > screen_w Then
                        .MinWidth = screen_w - 20
                    End If
                    .Width = screen_w - 20
                    .Left = 0
                End If
                If .Height >= screen_h Then
                    If .MinHeight > screen_h Then
                        .MinHeight = screen_h - 20
                    End If
                    .Height = screen_h - 20
                    .Top = 0
                End If

                .WindowState = WindowState.Maximized

            End With

            '初期設定画面の表示
            If CTUserSettings.Instance.initDocApp = "" Then
                For Each w In My.Application.Windows
                    w.Visibility = Visibility.Collapsed
                Next
                Call DoEvents()
                Dim fm As New InitSetUpWindow(True)
                fm.ShowDialog()
                fm = Nothing
                My.Application.MainWindow.Visibility = Visibility.Visible
                Call DoEvents()
            End If

            '科目毎の設定
            SetKamokuSentaku()
            SetToolTips()
            Select Case CTUserSettings.Instance.textSize
                Case 1
                    btnTextSizeS.Content = ""
                    btnTextSizeM.Content = "1"
                    btnTextSizeL.Content = ""
                    rtxtKaniHyouji.FontSize = pv_dTextSizeM
                Case 2
                    btnTextSizeS.Content = ""
                    btnTextSizeM.Content = ""
                    btnTextSizeL.Content = "1"
                    rtxtKaniHyouji.FontSize = pv_dTextSizeL
                Case Else
                    btnTextSizeS.Content = "1"
                    btnTextSizeM.Content = ""
                    btnTextSizeL.Content = ""
                    rtxtKaniHyouji.FontSize = pv_dTextSizeS
            End Select
            Call DoEvents()

            My.Application.MainWindow.Visibility = Visibility.Visible
            Call DoEvents()

            'ユーザレベル（Windows）の取得
            If CTSettings.Instance.userLevelWindows = "" Then
                CTSettings.Instance.userLevelWindows = IIf(IsAdministratorsMember(), USERLEVEL_ADMIN, USERLEVEL_NORMAL)
            End If

            'データ参照先が不正の場合の処理
            With CtCommonSettings.Instance

                If "" <> Trim(.dataDir) Then
                    If Not System.IO.Directory.Exists(.dataDir) Then
                        Do
                            Dim drives() As System.IO.DriveInfo
                            drives = System.IO.DriveInfo.GetDrives
                            For Each di As System.IO.DriveInfo In drives
                                If Not di.IsReady Then
                                    Continue For
                                End If
                                If di.DriveType <> IO.DriveType.CDRom Then
                                    Continue For
                                End If
                                If di.VolumeLabel.ToUpper = PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE Then
                                    If System.IO.Directory.Exists(di.Name & "TestData") Then
                                        .dataDir = di.Name & "TestData"
                                        Exit Do
                                    End If
                                End If
                            Next
                            My.Application.MainWindow.Visibility = Visibility.Collapsed
                            If Microsoft.VisualBasic.Left(.dataDir, 1) = Microsoft.VisualBasic.Left(.sourceDir, 1) Then
                                Do
                                    If MessageBoxResult.Cancel = MessageBox.Show("問題データを参照できません。" & vbNewLine & vbNewLine &
                                                                                 "CD-ROMドライブに「" & PROJECT_LONGNAME & CTYEAR & CTSettings.Instance.subjectNameJP & "」ディスクをセットしてください。",
                                                                                 MSGTTL_ERR, MessageBoxButton.OKCancel, MessageBoxImage.Exclamation) Then
                                        Me.Close()
                                        End
                                    End If
                                    Dim sVolume As String = Dir(System.IO.Directory.GetDirectoryRoot(.dataDir), FileAttribute.Volume)
                                    If 7 <= sVolume.Length() Then
                                        If sVolume = PROJECT_NAME & CTYEAR & MY_SUBJECT_CODE Then
                                            Exit Do
                                        End If
                                    End If
                                Loop
                            Else
                                MessageBox.Show("問題データを参照できません。" & vbNewLine & vbNewLine &
                                                "「ツール」→「オプション」→「データフォルダ」からデータの参照先を確認し再設定してください。",
                                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                bOpenOption = True
                            End If
                        Loop While False
                    End If
                End If

            End With

            'Webアップデートの自動実行チェック
            If 0 < InStr(LCase(" " & Me.Tag), "noupdate") Then
            Else
                Select Case AutoWebUpdate()
                    Case "OK"
                        pv_bSilentClose = True
                        Me.Close()
                        'Application.Exit()
                        Exit Sub
                End Select
            End If

            'データベースファイル名
            If pb_sIndexFilePath = "" Then
                Call GetDBFilePath()
            End If

            'メニュー項目の制御
            'btnKaitou.Visibility = Visibility.Collapsed                                                             '[解答編集]ボタンを非表示
            MenuESearchArea.IsChecked = True                                                                        '[表示/編集]-[検索エリア]をチェック
            MenuEHistoryArea.IsChecked = True                                                                       '[表示/編集]-[ヒストリーエリア]をチェック
            MenuEKensakuArea.IsChecked = True                                                                       '[表示/編集]-[検索入力、ヒストリーエリア]をチェック
            MenuEPreviewArea.IsChecked = True                                                                       '[表示/編集]-[プレビューエリア]をチェック
            MenuEMaxMin.IsChecked = False                                                                           '[表示/編集]-[問題簡易表示エリア]をチェック
            With Me.AreaPrevWidth
                .MinWidth = New GridLength(AREA_PREVIEW_WIDTH).Value
                .Width = New GridLength(CTUserSettings.Instance.areaPreviewWidth)
            End With
            MenuEResetColumnsResult.IsEnabled = (CTUserSettings.Instance.columnsOrderResult <> COLUMNS_ORDER_RESULT)
            MenuEResetColumnsWel.IsEnabled = (CTUserSettings.Instance.columnsOrderWel <> COLUMNS_ORDER_WEL)
            MenuTSound.IsChecked = (CTUserSettings.Instance.enableSound = True)                                     '[ツール]-[効果音]の有効/無効
            MenuTDarkMode.IsChecked = (CTUserSettings.Instance.darkMode <> 0)                                       '[ツール]-[背面をグレーにする]
            MenuTModernUI.IsChecked = Not CTUserSettings.Instance.modernUI                                          '[ツール]-[従来のUIを使用する]
            MenuHSystemInfo.IsEnabled = True                                                                        '[ヘルプ]-[システム情報]
#If DEMO Then
            MenuTInstData.IsEnabled = False
            MenuTWebUpdate.IsEnabled = False
#Else
            MenuTInstData.IsEnabled = (CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_ADMIN.ToLower)      '[ツール]-[問題データのインストール]の有効/無効
            MenuTWebUpdate.IsEnabled = (CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_ADMIN.ToLower)     '[ツール]-[Webアップデート]の有効/無効
#End If
            With btnLockMemo                                                                                        '[メモ]の鍵機能をなくす：CT2024～
                .Content = "1"
                .ToolTip = TIPS_BTNUNLOCK
            End With
            With txtMemo
                .Background = New SolidColorBrush(Colors.LightYellow)
                .IsReadOnly = False
            End With
            If MY_SUBJECT_CODE = "E" Then
                btnListenSound.Visibility = Visibility.Visible
            Else
                btnListenSound.Visibility = Visibility.Collapsed
            End If

            chkMetaCharAsterisk.IsChecked = CTUserSettings.Instance.metaCharAsterisk

            Call InitSearchTree()           '検索条件ツリーの初期化（SQLを作るより先に初期化要）
            rdoHidukeJun.IsChecked = True

            fgSearchTree.CellFactory = New SearchTreeCellFactory(Me) 'ADD CT2025

            InitSQL()                       'SQLの初期化

            Call GetRecords()               '初期データ取得
            Call ResetWelGrid()
            Call InitializeWelGrid(CTUserSettings.Instance.columnsOrderWel)

            Call ShowRecCount()
            If 0 < fgResult.Rows.Count Then
                If 1 < fgResult.Rows.Count Then
                    pv_brushBackgroundEven = fgResult.Rows(0).Background
                    pv_brushBackgroundOdd = fgResult.Rows(1).Background
                Else
                    pv_brushBackgroundEven = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                    pv_brushBackgroundOdd = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                End If
            Else
                My.Application.MainWindow.Visibility = Visibility.Collapsed
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If

            pb_nSearchTreeIndex = -1        '初回のSQLを履歴に格納
            AddSQLhistory(-1)
            pb_nSearchTreeIndex = 0

            Call ViewHistory()              'ヒストリー表示

            Call SetDaibunruiWord()         '検索条件コンボボックスの初期化（大分類）

            Me.Visibility = Visibility.Visible

            Call MenuEMaxMin_PerformClick() '起動直後の「問題簡易表示」にスクロールバーが表示されないので、苦肉の策
            Call MenuEMaxMin_PerformClick()

            'データ参照先が不正の場合、オプション画面を開く
            If bOpenOption Then
                My.Application.MainWindow.Visibility = Visibility.Collapsed
                Call MenuTOption_PerformClick()
            End If

            With fgResult
                If 0 < .Rows.Count Then
                    .SelectedIndex = 0
                    Call EnableResultGrid()
                    Call DoEvents()
                End If
            End With

            '起動画面を閉じる
            My.Application.MainWindow.Visibility = Visibility.Collapsed
            fgResult.IsEnabled = True
            fgWel.IsEnabled = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub MainWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        pv_bClosingForm = True

        If Not pv_bUpdateSkip Then
            Call UpdateKaniHyouji()
        End If

    End Sub

    Private Sub MainWindow_Closed(sender As Object, e As EventArgs) Handles Me.Closed

        Try
            If "" <> pb_ProcessWithDone Then 'Webアップデートを起動する時は表示を行なわない
                Exit Sub
            End If
            If pv_bSilentClose Then          'コピーツールの起動etc.では表示を行なわない
                Exit Sub
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            My.Application.MainWindow.Close()
            My.Application.Shutdown()
        End Try

    End Sub
#End Region

#Region "<<<< メニュー イベント処理 >>>>"
    'メニュー[ファイル]-[PDFを開く]
    Private Sub MenuFOpenPDF_Click(sender As Object, e As RoutedEventArgs) Handles MenuFOpenPDF.Click
        Call MenuFOpenPDF_PerformClick()
    End Sub
    Private Sub MenuFOpenPDF_PerformClick()
        Call OpenFolder("PDFファイル(*.PDF)|*.pdf", "PDF")
    End Sub

    'メニュー[ファイル]-[Wordを開く]
    Private Sub MenuFOpenWord_Click(sender As Object, e As RoutedEventArgs) Handles MenuFOpenWord.Click
        Call MenuFOpenWord_PerformClick()
    End Sub
    Private Sub MenuFOpenWord_PerformClick()
        Call OpenFolder("Wordファイル(*.DOCX,*.DOC)|*.docx;*.doc", "Word")
    End Sub

    'メニュー[ファイル]-[一太郎を開く]
    Private Sub MenuFOpenIchitaro_Click(sender As Object, e As RoutedEventArgs) Handles MenuFOpenIchitaro.Click
        Call MenuFOpenIchitaro_PerformClick()
    End Sub
    Private Sub MenuFOpenIchitaro_PerformClick()
        Call OpenFolder("一太郎ファイル(*.JTD)|*.jtd", "Ichitaro")
    End Sub

    'メニュー[ファイル]-[テキストを開く]
    Private Sub MenuFOpenText_Click(sender As Object, e As RoutedEventArgs) Handles MenuFOpenText.Click
        Call MenuFOpenText_PerformClick()
    End Sub
    Private Sub MenuFOpenText_PerformClick()
        Call OpenFolder("テキストファイル(*.TXT)|*.TXT", "TXT")
    End Sub

    'メニュー[ファイル]-[ライブラリを開く]
    Private Sub MenuFOpenLib_Click(sender As Object, e As RoutedEventArgs) Handles MenuFOpenLib.Click
        Call MenuFOpenLib_PerformClick()
    End Sub
    Private Sub MenuFOpenLib_PerformClick()

        Try
            Dim ofd As OpenFileDialog = New OpenFileDialog

            With ofd

                .Filter = "すべてのファイル(*.*)|*.*"
                .RestoreDirectory = True
                .InitialDirectory = System.IO.Path.Combine(CtCommonSettings.Instance.initInstallDir, "Utilities")
                Debug.WriteLine("OpenFileDialog [" & .InitialDirectory & "]")
                If .ShowDialog = True Then
                    Process.Start(.FileName)
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ファイル]-[終了]
    Private Sub MenuExit_Click(sender As Object, e As RoutedEventArgs) Handles MenuExit.Click
        Call MenuExit_PerformClick()
    End Sub
    Private Sub MenuExit_PerformClick()

        Me.Close()
        'End

    End Sub

    'メニュー[表示/編集]-[音声再生]
    Private Sub MenuEOpenSound_Click(sender As Object, e As RoutedEventArgs) Handles MenuEOpenSound.Click
        Call MenuEOpenSound_PerformClick()
    End Sub
    Private Sub MenuEOpenSound_PerformClick()

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenFileSound(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenFileSound(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[PDF表示]
    Private Sub MenuEEditPDF_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditPDF.Click
        Call MenuEEditPDF_PerformClick()
    End Sub
    Private Sub MenuEEditPDF_PerformClick()

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenFilePDF(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenFilePDF(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[テキスト表示]
    Private Sub MenuEEditText_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditText.Click
        Call MenuEEditText_PerformClick()
    End Sub
    Private Sub MenuEEditText_PerformClick()

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenFileTXT(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenFileTXT(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[ワープロ全問表示]
    Private Sub MenuEEditDoc_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditDoc.Click
        Call MenuEEditDoc_PerformClick()
    End Sub
    Private Sub MenuEEditDoc_PerformClick()

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenWpFileZenmon(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenWpFileZenmon(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[ワープロ単問表示]
    Private Sub MenuEEditDocTan_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditDocTan.Click

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenWpFileTanmon(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenWpFileTanmon(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[ワープロ解答表示]
    Private Sub MenuEEditAns_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditAns.Click

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenWpFileAns(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenWpFileAns(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[ワープロ解説表示]
    Private Sub MenuEEditExp_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditExp.Click

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenWpFileExp(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenWpFileExp(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[分析表示]
    Private Sub MenuEEditInfo_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditInfo.Click

        Select Case pv_nActiveGrid
            Case 0
                If 0 <= fgResult.SelectedIndex Then
                    Call OpenInfo(fgResult)
                End If
            Case 1
                If 0 <= fgWel.SelectedIndex Then
                    Call OpenInfo(fgWel)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集]-[問題ファイルの編集]
    Private Sub MenuEEditGoDoc_Click(sender As Object, e As RoutedEventArgs) Handles MenuEEditGoDoc.Click

        Select Case pv_nActiveGrid
            Case 0
                If fgResult.Rows.Count > 0 Then
                    Call OpenDocFile(fgResult, False)
                End If
            Case 1
                If fgWel.Rows.Count > 0 Then
                    Call OpenDocFile(fgWel, False)
                End If
            Case Else
                Debug.Assert(True, "未定義：pv_nActiveGrid")
        End Select

    End Sub

    'メニュー[表示/編集][検索入力エリア]
    Private Sub MenuESearchArea_Click(sender As Object, e As RoutedEventArgs) Handles MenuESearchArea.Click
        If MenuESearchArea.IsChecked = True Then
            Call ControlSearchArea()
        Else
            Call ControlHistoryArea()
        End If
    End Sub
    Private Sub MenuESearchArea_PerformClick()
        Call ControlSearchArea()
    End Sub

    'メニュー[表示/編集]ヒストリーエリア]
    Private Sub MenuEHistoryArea_Click(sender As Object, e As RoutedEventArgs) Handles MenuEHistoryArea.Click
        If MenuEHistoryArea.IsChecked = True Then
            Call ControlHistoryArea()
        Else
            Call ControlSearchArea()
        End If
    End Sub
    Private Sub MenuEHistoryArea_PerformClick()
        Call ControlHistoryArea()
    End Sub

    'メニュー[表示/編集]検索入力、ヒストリーエリア]
    Private Sub MenuEKensakuArea_Click(sender As Object, e As RoutedEventArgs) Handles MenuEKensakuArea.Click
        Call MenuEKensakuArea_PerformClick()
    End Sub
    Private Sub MenuEKensakuArea_PerformClick()
        Call ControlKensakuArea()
    End Sub

    'メニュー[表示/編集]-[プレビューエリア]
    Private Sub MenuEPreviewArea_Click(sender As Object, e As RoutedEventArgs) Handles MenuEPreviewArea.Click
        Call MenuEPreviewArea_PerformClick()
    End Sub
    Private Sub MenuEPreviewArea_PerformClick()
        Call ControlPreviewArea()
    End Sub

    'メニュー[表示/編集]-[簡易表示拡大縮小]
    Private Sub MenuEMaxMin_Click(sender As Object, e As RoutedEventArgs) Handles MenuEMaxMin.Click
        Call MenuEMaxMin_PerformClick()
    End Sub
    Private Sub MenuEMaxMin_PerformClick()

        Try
            TabCtrPreview.Visibility = IIf(TabCtrPreview.IsVisible, Visibility.Hidden, Visibility.Visible)
            If MenuEMaxMin.IsChecked = False Then
                With Me.pnlTabCtrPreview
                    .MinHeight = 400
                    .Height = GridLength.Auto
                End With
                With btnAreaKanihyojiSplitter
                    .Tag = "0"
                    .ToolTip = TIPS_KANIMIN
                End With
            Else
                With Me.pnlTabCtrPreview
                    .MinHeight = 0
                    .Height = New GridLength(0)
                End With
                With btnAreaKanihyojiSplitter
                    .Tag = "1"
                    .ToolTip = TIPS_KANIMAX
                End With
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[表示/編集]-[テストトレイの項目並び順を規定値に戻す]
    Private Sub MenuEResetColumnsWel_Click(sender As Object, e As RoutedEventArgs) Handles MenuEResetColumnsWel.Click

        Try
            If MessageBoxResult.OK = MessageBox.Show(MSG_ASK_004, MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question) Then

                Dim bindingName As New Dictionary(Of String, String)
                With bindingName

                    .Add(COLUMNS_ORDER_WEL.Substring(0, 1), ITEM_BINDING_0)
                    .Add(COLUMNS_ORDER_WEL.Substring(1, 1), ITEM_BINDING_1)
                    .Add(COLUMNS_ORDER_WEL.Substring(2, 1), ITEM_BINDING_2)
                    .Add(COLUMNS_ORDER_WEL.Substring(3, 1), ITEM_BINDING_3)
                    .Add(COLUMNS_ORDER_WEL.Substring(4, 1), ITEM_BINDING_4)
                    '.Add(COLUMNS_ORDER_WEL.Substring(5, 1), ITEM_BINDING_5)
                    '.Add(COLUMNS_ORDER_WEL.Substring(6, 1), ITEM_BINDING_6)
                    '.Add(COLUMNS_ORDER_WEL.Substring(7, 1), ITEM_BINDING_7)
                    '.Add(COLUMNS_ORDER_WEL.Substring(8, 1), ITEM_BINDING_8)

                    Dim bindingNameWel As String() = New String() {
                        ITEM_BINDING_S0,
                        .Item(COLUMNS_ORDER_WEL.Substring(0, 1)),
                        .Item(COLUMNS_ORDER_WEL.Substring(1, 1)),
                        .Item(COLUMNS_ORDER_WEL.Substring(2, 1)),
                        .Item(COLUMNS_ORDER_WEL.Substring(3, 1)),
                        .Item(COLUMNS_ORDER_WEL.Substring(4, 1)),
                        ITEM_BINDING_S1,
                        ITEM_BINDING_S2,
                        ITEM_BINDING_S3,
                        ITEM_BINDING_S4,
                        ITEM_BINDING_S5,
                        ITEM_BINDING_SA,
                        ITEM_BINDING_SB,
                        ITEM_BINDING_SC,
                        ITEM_BINDING_SD,
                        ITEM_BINDING_SE,
                        ITEM_BINDING_SF,
                        ITEM_BINDING_SG,
                        ITEM_BINDING_SH,
                        ITEM_BINDING_SI
                    }

                    Dim dtWel As DataTable = CType(fgWel.ItemsSource, DataView).Table.Copy
                    For n As Integer = bindingNameWel.GetLowerBound(0) To bindingNameWel.GetUpperBound(0)

                        Dim c As DataColumn = dtWel.Columns.Item(bindingNameWel(n))
                        c.SetOrdinal(n)

                    Next

                    fgWel.ItemsSource = dtWel.AsDataView
                    Call InitializeWelGrid()

                End With

                CTUserSettings.Instance.columnsOrderWel = COLUMNS_ORDER_WEL
                Call RecordColumnsOrderWel()
                MenuEResetColumnsWel.IsEnabled = (CTUserSettings.Instance.columnsOrderWel <> COLUMNS_ORDER_WEL)

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[表示/編集]-[検索結果の項目並び順を規定値に戻す]
    Private Sub MenuEResetColumnsResult_Click(sender As Object, e As RoutedEventArgs) Handles MenuEResetColumnsResult.Click

        Try
            If MessageBoxResult.OK = MessageBox.Show(MSG_ASK_003, MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question) Then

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

                    Dim bindingNamedtResult As String() = New String() {
                        ITEM_BINDING_S0,
                        .Item(COLUMNS_ORDER_RESULT.Substring(0, 1)),
                        .Item(COLUMNS_ORDER_RESULT.Substring(1, 1)),
                        .Item(COLUMNS_ORDER_RESULT.Substring(2, 1)),
                        .Item(COLUMNS_ORDER_RESULT.Substring(3, 1)),
                        .Item(COLUMNS_ORDER_RESULT.Substring(4, 1)),
                        ITEM_BINDING_S1,
                        ITEM_BINDING_S2,
                        ITEM_BINDING_S3,
                        ITEM_BINDING_S4,
                        ITEM_BINDING_S5,
                        ITEM_BINDING_SA,
                        ITEM_BINDING_SB,
                        ITEM_BINDING_SC,
                        ITEM_BINDING_SD,
                        ITEM_BINDING_SE,
                        ITEM_BINDING_SF,
                        ITEM_BINDING_SG,
                        ITEM_BINDING_SH,
                        ITEM_BINDING_SI
                    }

                    Dim dtResult As DataTable = CType(fgResult.ItemsSource, DataView).Table.Copy
                    For n As Integer = bindingNamedtResult.GetLowerBound(0) To bindingNamedtResult.GetUpperBound(0)

                        Dim c As DataColumn = dtResult.Columns.Item(bindingNamedtResult(n))
                        c.SetOrdinal(n)

                    Next

                    fgResult.ItemsSource = dtResult.AsDataView
                    Call InitializeResultGrid()

                    Dim style As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                        .Foreground = New SolidColorBrush(Color.FromRgb(&HF5, &HF5, &HF5)),
                        .Background = New SolidColorBrush(Color.FromRgb(&H80, &H80, &H80))
                    }

                    With fgResult
                        For n As Integer = 0 To .Rows.Count - 1
                            With .Rows(n)
                                If .Item(ITEM_BINDING_SJ) = False And CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Or
                                       .Item(ITEM_BINDING_SK) = False And CTUserSettings.Instance.initDocApp.ToUpper <> "WORD" Then
                                    .Item(ITEM_BINDING_S0) = False
                                    .IsReadOnly = True
                                    .CellStyle = style
                                End If
                            End With
                        Next
                    End With

                    Dim rowIndex() As Integer
                    ReDim rowIndex(0)
                    With fgWel
                        For n As Integer = 0 To .Rows.Count - 1
                            Dim nRow As Integer = n
                            Dim query = From row In dtResult.AsEnumerable()
                                        Where row.Field(Of System.Int32)(ITEM_BINDING_S1) = .Rows(nRow).Item(ITEM_BINDING_S1)
                                        Where row.Field(Of System.Int32)(ITEM_BINDING_S2) = .Rows(nRow).Item(ITEM_BINDING_S2)
                                        Select row
                            'For Each row In query
                            '    row.SetField(ITEM_BINDING_S0, True)
                            'Next
                            If query.Count > 0 Then
                                ReDim Preserve rowIndex(rowIndex.GetUpperBound(0) + 1)
                                rowIndex(rowIndex.GetUpperBound(0)) = dtResult.Rows.IndexOf(query.First())
                            End If
                        Next
                    End With

                    For n As Integer = 1 To rowIndex.GetUpperBound(0)
                        With fgResult.Rows(rowIndex(n))
                            .Item(ITEM_BINDING_S0) = True
                            .IsReadOnly = True
                            .CellStyle = style
                        End With
                    Next

                End With

                CTUserSettings.Instance.columnsOrderResult = COLUMNS_ORDER_RESULT
                Call RecordColumnsOrderResult()
                MenuEResetColumnsResult.IsEnabled = (CTUserSettings.Instance.columnsOrderResult <> COLUMNS_ORDER_RESULT)

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]
    Private Sub MenuT_PreviewMouseDown(sender As Object, e As MouseButtonEventArgs) Handles MenuT.PreviewMouseDown
#If DEMO Then
        MenuTWebUpdate.IsEnabled = False
#Else
        MenuTWebUpdate.IsEnabled = (CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_ADMIN.ToLower)
#End If
    End Sub

    'メニュー[ツール]-[テスト作成]
    Private Sub MenuTMakeTest_Click(sender As Object, e As RoutedEventArgs) Handles MenuTMakeTest.Click
        Call MenuTMakeTest_PerformClick()
    End Sub
    Private Sub MenuTMakeTest_PerformClick()
        Call OpenMakeTest()
    End Sub

    'メニュー[ツール]-[テスト問題追加]
    Private Sub MenuTAddTest_Click(sender As Object, e As RoutedEventArgs) Handles MenuTAddTest.Click
        Call MenuTAddTest_PerformClick()
    End Sub
    Private Sub MenuTAddTest_PerformClick()
        Call CopyToWel()
    End Sub

    'メニュー[ツール]-[問題データのインストール]
    Private Sub MenuTInstData_Click(sender As Object, e As RoutedEventArgs) Handles MenuTInstData.Click
        Call MenuTInstData_PerformClick()
    End Sub
    Private Sub MenuTInstData_PerformClick()

        Try
            With CTUserSettings.Instance

                If .showDialogWebUpdate Then
                    Dim alert As New AlertWebUpdate2Window '確認フォームの流用
                    alert.Owner = Me
                    alert.ShowDialog()
                    If alert.IsCancel Then
                        Exit Sub
                    End If
                    If alert.IsDontCare Then
                        .showDialogCopytool = False
                        Call SetRegValue("ShowDialogCopytool", .showDialogCopytool.ToString)
                    End If
                End If

            End With

            Select Case MessageBox.Show(MSG_001, MSGTTL_MSG, MessageBoxButton.OKCancel, MessageBoxImage.Information)
                Case MessageBoxResult.OK
                    Try
                        Dim sToolPath As String = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(
                                                                             System.Reflection.Assembly.GetExecutingAssembly.Location),
                                                                             TOOL_DATACOPY)
                        Dim sToolArgs As String = "/" & MY_SUBJECT_CODE &
                                                     " /RESTART:""" & System.Reflection.Assembly.GetExecutingAssembly().Location & """"
                        Dim arguments As [String]() = Environment.GetCommandLineArgs()
                        If 1 < arguments.Length Then
                            For n As Integer = 1 To arguments.Length - 1
                                sToolArgs &= (" " & arguments(n))
                            Next
                        End If
                        Dim psi As New System.Diagnostics.ProcessStartInfo
                        With psi
                            .UseShellExecute = True
                            .FileName = sToolPath
                            .Arguments = sToolArgs
                            .Verb = "runas"
                            Try
                                System.Diagnostics.Process.Start(psi)
                                pv_bSilentClose = True
                                Me.Close()
                                Exit Sub
                                'End
                            Catch ex As System.ComponentModel.Win32Exception
                                MessageBox.Show("問題のインストールは完了していません。" & vbNewLine & vbNewLine & "管理者アカウントのパスワードをご用意ください。", MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            End Try
                        End With
                    Catch ex As Exception
                        MessageBox.Show(MSG_ERR_025, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                    End Try
                Case MessageBoxResult.Cancel
                    Exit Select
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[問題データファイルのチェック]
    Private Sub MenuTExistData_Click(sender As Object, e As RoutedEventArgs) Handles MenuTExistData.Click
        Call MenuTExistData_PerformClick()
    End Sub
    Private Sub MenuTExistData_PerformClick(Optional ByVal bAutoboot As Boolean = False)

        Try
            If bAutoboot Then
                My.Application.MainWindow.Visibility = Visibility.Collapsed
                MessageBox.Show(MSG_008, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Information)
                pv_bUpdateSkip = True
            Else
                If MessageBoxResult.OK <> MessageBox.Show(MSG_009, MSGTTL_MSG, MessageBoxButton.OKCancel, MessageBoxImage.Information) Then
                    Exit Sub
                End If
            End If

            Try
                Dim sToolPath As String = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(
                                                                             System.Reflection.Assembly.GetExecutingAssembly.Location),
                                                                             TOOL_DATAEXIST)
                Dim sToolArgs As String = CTYEAR & " " & MY_SUBJECT_CODE & " /R"
                Dim arguments As [String]() = Environment.GetCommandLineArgs()
                If 1 < arguments.Length Then
                    For n As Integer = 1 To arguments.Length - 1
                        sToolArgs &= arguments(n)
                    Next
                End If
                Dim psi As New System.Diagnostics.ProcessStartInfo
                With psi
                    .UseShellExecute = True
                    .FileName = sToolPath
                    .Arguments = sToolArgs
                    Try
                        System.Diagnostics.Process.Start(psi)
                        pv_bSilentClose = True
                        Me.Close()
                        Exit Sub
                        'End
                    Catch ex As System.ComponentModel.Win32Exception
                        MessageBox.Show(MSG_ERR_068, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                    End Try
                End With
            Catch ex As Exception
                MessageBox.Show(MSG_ERR_068, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[ヒストリーのインポート]
    Private Sub MenuTHistoryInp_Click(sender As Object, e As RoutedEventArgs) Handles MenuTHistoryInp.Click
        Call MenuTHistoryInp_PerformClick()
    End Sub
    Private Sub MenuTHistoryInp_PerformClick()

        Try
            Dim sResult As String = ""
            Dim dlg = New OpenFileDialog

            With dlg
                .Title = MenuTHistoryInp.Header.ToString
                .CheckFileExists = True
                .RestoreDirectory = True
                .ReadOnlyChecked = True
                .ShowReadOnly = True
                .Filter = "CSVファイル(*.CSV)|*.CSV"
                .FilterIndex = 1
                If .ShowDialog = True Then
                    If System.IO.Path.GetExtension(.FileName).ToLower = ".csv" Then
                        sResult = InportHistory(.FileName)
                        If sResult <> "" Then
                            MessageBox.Show(sResult, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                            Call ViewHistory()
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show(MSG_ERR_023, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                        Exit Sub
                    End If
                End If
            End With
            Call ViewHistory()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[ヒストリーのエクスポート]
    Private Sub MenuTHistoryExp_Click(sender As Object, e As RoutedEventArgs) Handles MenuTHistoryExp.Click
        Call MenuTHistoryExp_PerformClick()
    End Sub
    Private Sub MenuTHistoryExp_PerformClick()

        Try
            Dim sResult As String = ""
            Dim dlg = New SaveFileDialog

            With dlg
                .Title = MenuTHistoryExp.Header.ToString
                .RestoreDirectory = True
                .OverwritePrompt = True
                .Filter = "CSVファイル(*.csv)|*.csv"
                .FilterIndex = 1
                If .ShowDialog = True Then
                    If System.IO.Path.GetExtension(.FileName).ToLower = ".csv" Then
                        sResult = ExportHistory(.FileName)
                        If sResult <> "" Then
                            MessageBox.Show(sResult, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show(MSG_ERR_024, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                        Exit Sub
                    End If
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[検索結果のエクスポート]
    Private Sub MenuTResultExp_Click(sender As Object, e As RoutedEventArgs) Handles MenuTResultExp.Click
        Call MenuTResultExp_PerformClick()
    End Sub
    Private Sub MenuTResultExp_PerformClick()

        Try
            Dim sResult As String = ""

            If CInt(MAX_EXPRESULT) < fgResult.Rows.Count Then
                MessageBox.Show(MSG_ERR_026, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                Exit Sub
            End If

            Dim dlg = New SaveFileDialog

            With dlg
                .Title = MenuTResultExp.Header.ToString
                .RestoreDirectory = True
                .OverwritePrompt = True
                .Filter = "CSVファイル(*.csv)|*.csv"
                .FilterIndex = 1
                If .ShowDialog = True Then
                    If System.IO.Path.GetExtension(.FileName).ToLower = ".csv" Then
                        sResult = ExportResult(.FileName)
                        If sResult <> "" Then
                            MessageBox.Show(sResult, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show(MSG_ERR_024, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                        Exit Sub
                    End If
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[Webアップデート]
    Private Sub MenuTWebUpdate_Click(sender As Object, e As RoutedEventArgs) Handles MenuTWebUpdate.Click
        Call MenuTWebUpdate_PerformClick()
    End Sub
    Private Sub MenuTWebUpdate_PerformClick()

#If DEMO Then
        Exit Sub
#End If

        Try
            With CTUserSettings.Instance

                If .showDialogWebUpdate Then
                    Dim alert As New AlertWebUpdate2Window
                    alert.Owner = Me
                    alert.ShowDialog()
                    If alert.IsCancel Then
                        Exit Sub
                    End If
                    If alert.IsDontCare Then
                        .showDialogWebUpdate = False
                        Call SetRegValue("ShowDialogWebUpdate", .showDialogWebUpdate.ToString)
                    End If
                End If

                If MessageBoxResult.Yes = MessageBox.Show("Webアップデートを行いますか？" & IIf(IsAdminInstall() And .updateTest, "（テストモード）", ""), MSGTTL_MSG, MessageBoxButton.YesNo, MessageBoxImage.Question) Then
                    Select Case WebUpdate(False)
                        Case ""
                        Case "OK"
                            pv_bSilentClose = True
                            Me.Close()
                            'Application.Exit()
                        Case "NONE"
                            MessageBox.Show("更新はありません", MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Information)
                        Case Else
                    End Select
                Else
                    Exit Sub
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[効果音]
    Private Sub MenuTSound_Click(sender As Object, e As RoutedEventArgs) Handles MenuTSound.Click

        Try
            With CTUserSettings.Instance

                .enableSound = Not .enableSound
                MenuTSound.IsChecked = .enableSound

                Call SetRegValue("EnableSound", .enableSound.ToString)

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[背面をグレーにする]
    Private Sub MenuTDarkMode_Click(sender As Object, e As RoutedEventArgs) Handles MenuTDarkMode.Click
        If 0 < CTUserSettings.Instance.darkMode Then
            CTUserSettings.Instance.darkMode = 0
        Else
            CTUserSettings.Instance.darkMode = 1
        End If
        Call MenuTDarkMode_PerformClick()
        Call SetRegValue("DarkMode", CTUserSettings.Instance.darkMode.ToString)
    End Sub
    Private Sub MenuTDarkMode_PerformClick()

        Try
            If 0 < CTUserSettings.Instance.darkMode Then
                Me.DataContext = New With {
                    .Border_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .Canvas_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .Label_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .TextBox_Background = Brushes.Silver,                                       'メモ、備考、問題簡易表示：再ロック時の背景色戻しの箇所も同じにする
                    .TabControl_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .ListBoxItem_Background = Brushes.WhiteSmoke,                               '問題内容（新課程）：リスト作成時の箇所も同じにする
                    .C1TreeView_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170)),
                    .C1FlexGrid_Background = New SolidColorBrush(Color.FromRgb(170, 170, 170))
                }
                If rtxtKaniHyouji.IsReadOnly Then
                    rtxtKaniHyouji.Background = New SolidColorBrush(Colors.Silver)
                Else
                    rtxtKaniHyouji.Background = New SolidColorBrush(Colors.LightYellow)
                End If
                If txtBikou.IsReadOnly Then
                    txtBikou.Background = New SolidColorBrush(Colors.Silver)
                Else
                    txtBikou.Background = New SolidColorBrush(Colors.LightYellow)
                End If
                If txtMemo.IsReadOnly Then
                    txtMemo.Background = New SolidColorBrush(Colors.Silver)
                Else
                    txtMemo.Background = New SolidColorBrush(Colors.LightYellow)
                End If
                Try
                    With lboxJKNewMondai.Items
                        For n As Integer = 0 To .Count - 1
                            If CType(.Item(n), ListBoxItem).Background Is Brushes.White Then
                                CType(.Item(n), ListBoxItem).Background = Brushes.WhiteSmoke
                            End If
                        Next
                    End With
                Catch ex As Exception
                End Try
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
                If rtxtKaniHyouji.IsReadOnly Then
                    rtxtKaniHyouji.Background = New SolidColorBrush(Colors.White)
                Else
                    rtxtKaniHyouji.Background = New SolidColorBrush(Colors.LightYellow)
                End If
                If txtBikou.IsReadOnly Then
                    txtBikou.Background = New SolidColorBrush(Colors.White)
                Else
                    txtBikou.Background = New SolidColorBrush(Colors.LightYellow)
                End If
                If txtMemo.IsReadOnly Then
                    txtMemo.Background = New SolidColorBrush(Colors.White)
                Else
                    txtMemo.Background = New SolidColorBrush(Colors.LightYellow)
                End If
                Try
                    With lboxJKNewMondai.Items
                        For n As Integer = 0 To .Count - 1
                            If CType(.Item(n), ListBoxItem).Background Is Brushes.WhiteSmoke Then
                                CType(.Item(n), ListBoxItem).Background = Brushes.White
                            End If
                        Next
                    End With
                Catch ex As Exception
                End Try
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[モダンUIを使用する]
    Private Sub MenuTModernUI_Click(sender As Object, e As RoutedEventArgs) Handles MenuTModernUI.Click
        If CTUserSettings.Instance.modernUI Then
            CTUserSettings.Instance.modernUI = False
        Else
            CTUserSettings.Instance.modernUI = True
        End If
        Call MenuTModernUI_PerformClick()
        Call SetRegValue("ModernUI", CTUserSettings.Instance.modernUI.ToString)
    End Sub
    Private Sub MenuTModernUI_PerformClick()

        Try
            If MessageBoxResult.Yes = MessageBox.Show("画面デザインを反映するにはプログラムを一旦終了する必要があります。" & vbNewLine &
                                                      "今すぐ終了してプログラムを再起動しますか？",
                                                      MSGTTL_ASK, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) Then
                Dim sArgOption As [String]() = Environment.GetCommandLineArgs()
                Dim sArgc As String = "REBOOT"
                If 0 < sArgOption.GetUpperBound(0) Then
                    Dim n As Integer
                    For n = LBound(sArgOption) + 1 To UBound(sArgOption)
                        If "REBOOT" <> Trim(sArgOption(n)) Then
                            sArgc = Trim(sArgOption(n)) & " " & sArgc
                        End If
                    Next
                End If
                Process.Start(System.Reflection.Assembly.GetExecutingAssembly.Location, sArgc)
                Me.Close()
                Exit Sub
                'End
            Else
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ツール]-[オプション]
    Private Sub MenuTOption_Click(sender As Object, e As RoutedEventArgs) Handles MenuTOption.Click
        Call MenuTOption_PerformClick()
    End Sub
    Private Sub MenuTOption_PerformClick()

        Try
            Dim fm As New OptionWindow
            fm.Owner = Me
            fm.ShowDialog()
            Me.Activate()

            chkMetaCharAsterisk.IsChecked = CTUserSettings.Instance.metaCharAsterisk

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ヘルプ]-[はじめに]
    Private Sub MenuHAtFirst_Click(sender As Object, e As RoutedEventArgs) Handles MenuHAtFirst.Click

        Try
            Try
                Process.Start(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location),
                                                     "HtmlFiles",
                                                     "first.html"))
            Catch ex As Exception
                MessageBox.Show(MSG_ERR_031, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ヘルプ]-[操作方法]
    Private Sub MenuHTutorial_Click(sender As Object, e As RoutedEventArgs) Handles MenuHTutorial.Click

        Try
            Try
                Process.Start(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location),
                                                     "HtmlFiles",
                                                     "tutorial",
                                                     "index.html"))
            Catch ex As Exception
                MessageBox.Show(MSG_ERR_032, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ヘルプ]-[PDFマニュアル]
    Private Sub MenuHPDFManual_Click(sender As Object, e As RoutedEventArgs) Handles MenuHPDFManual.Click

        Try
            Try
                Process.Start(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location),
                                                     "ManualCT" & CTYEAR.Substring(2) & ".pdf"))

            Catch ex As Exception
                MessageBox.Show(MSG_ERR_033, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ヘルプ]-[CT20xxサポート]
    Private Sub MenuHSupport_Click(sender As Object, e As RoutedEventArgs) Handles MenuHSupport.Click

        Try
            Me.Focus()
            Call DoEvents()
            Process.Start(URL_SUPPORTFAQ)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ヘルプ]-[ソフトウェア登録]
    Private Sub MenuHSoftwareRegist_Click(sender As Object, e As RoutedEventArgs) Handles MenuHSoftwareRegist.Click

        Try
            Me.Focus()
            Call DoEvents()
            Process.Start(URL_SOFTWAREREG)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'メニュー[ヘルプ]-[システム情報]
    Private Sub MenuHSystemInfo_Click(sender As Object, e As RoutedEventArgs) Handles MenuHSystemInfo.Click

        If MessageBoxResult.Cancel = MessageBox.Show(MSG_ASK_002, MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question) Then
            Exit Sub
        End If

        Try
            Dim sTarget As String

            Try
                sTarget = System.IO.Path.Combine(System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), PATH_SYSTEMINFO)

                Me.Cursor = Cursors.Wait
                Call DoEvents()

                ' ---- 取得日時
                Using sw As New System.IO.StreamWriter(sTarget, False, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(Now().ToString & vbNewLine & vbNewLine)
                End Using

                ' ---- OS
                Dim osInfo As OperatingSystem = Environment.OSVersion
                Dim sOSInfo As String = "■■■■ OS ■■■■" & vbNewLine
                sOSInfo &= osInfo.VersionString & " SP[" & osInfo.ServicePack & "] ( " & IIf(System.Environment.Is64BitOperatingSystem, "64", "32") & "bit )" & vbNewLine & vbNewLine
                Debug.WriteLine(sOSInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sOSInfo)
                End Using

                ' ---- .NET Framework
                Dim sDNFWInfo As String = "■■■■ .NET Framework ■■■■" & vbNewLine
                Dim psInfo As New ProcessStartInfo()
                With psInfo
                    .FileName = "cmd.exe"
                    .Arguments = "/C for /f ""usebackq tokens=*"" %k in (`reg query ""HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP""`) do @(reg query ""%k"" | find ""Version"")"
                    .CreateNoWindow = True
                    .UseShellExecute = False
                    .RedirectStandardOutput = True
                End With
                sDNFWInfo &= Process.Start(psInfo).StandardOutput.ReadToEnd().Replace(vbCr + vbCrLf, vbLf)
                With psInfo
                    .Arguments = "/C reg query ""HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"" | find "" Version"""
                End With
                sDNFWInfo &= Process.Start(psInfo).StandardOutput.ReadToEnd().Replace(vbCr + vbCrLf, vbLf) & vbNewLine
                Debug.WriteLine(sDNFWInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sDNFWInfo)
                End Using

                ' ---- IE
                Dim sIEInfo As String = "■■■■ IE ■■■■" & vbNewLine
                Using ie As System.Windows.Forms.WebBrowser = New System.Windows.Forms.WebBrowser
                    sIEInfo &= ie.Version.ToString & vbNewLine & vbNewLine
                    Debug.WriteLine(sIEInfo)
                    Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                        sw.Write(sIEInfo)
                    End Using
                End Using

                ' ---- Wordのバージョン
                Dim sWordInfo As String = "■■■■ Word ■■■■" & vbNewLine
                Dim oWpObj As Object = Nothing
                Try
                    oWpObj = CreateObject("Word.Application")
                    sWordInfo &= "Version : " & oWpObj.Version.ToString & vbNewLine
                    sWordInfo &= "Build   : " & oWpObj.Build.ToString & vbNewLine
                    oWpObj.Quit()
                Catch
                    sWordInfo &= "未インストール" & vbNewLine
                Finally
                    oWpObj = Nothing
                End Try
                sWordInfo &= vbNewLine
                Debug.WriteLine(sWordInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sWordInfo)
                End Using

                ' ---- 一太郎のバージョン

                ' ---- CPU
                Dim sCPUInfo As String = "■■■■ CPU ■■■■" & vbNewLine
                Dim searcher As New System.Management.ManagementObjectSearcher("SELECT * FROM Win32_Processor")
                Dim share As System.Management.ManagementObject
                For Each share In searcher.Get()
                    sCPUInfo &= "CreationClassName : " & share("CreationClassName") & vbNewLine
                    sCPUInfo &= "MaxClockSpeed     : " & share("MaxClockSpeed") & vbNewLine
                    sCPUInfo &= "ExtClock          : " & share("ExtClock") & "MHz" & vbNewLine
                    sCPUInfo &= "Caption           : " & share("Caption") & vbNewLine
                Next share
                sCPUInfo &= vbNewLine
                Debug.WriteLine(sCPUInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sCPUInfo)
                End Using

                ' ---- メモリ
                Dim sMemoryInfo As String = "■■■■ メモリ ■■■■" & vbNewLine
                sMemoryInfo &= String.Format("合計物理メモリ　　 : {0:#,0} Bytes", My.Computer.Info.TotalPhysicalMemory) & vbNewLine
                sMemoryInfo &= String.Format("利用可能物理メモリ : {0:#,0} Bytes", My.Computer.Info.AvailablePhysicalMemory) & vbNewLine
                sMemoryInfo &= String.Format("合計仮想メモリ　　 : {0:#,0} Bytes", My.Computer.Info.TotalVirtualMemory) & vbNewLine
                sMemoryInfo &= String.Format("利用可能仮想メモリ : {0:#,0} Bytes", My.Computer.Info.AvailableVirtualMemory) & vbNewLine
                sMemoryInfo &= vbNewLine
                Debug.WriteLine(sMemoryInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sMemoryInfo)
                End Using

                ' ---- ディスク
                Dim sDriveInfo As String = "■■■■ ディスク ■■■■" & vbNewLine
                For Each drive As System.IO.DriveInfo In System.IO.DriveInfo.GetDrives()
                    sDriveInfo &= drive.Name
                    If drive.IsReady Then
                        Dim cDrive = New System.IO.DriveInfo(drive.Name.Substring(0, 1))
                        sDriveInfo &= vbTab & drive.DriveFormat &
                                      vbTab & drive.DriveType.ToString() &
                                      vbTab & drive.VolumeLabel & vbNewLine &
                                      String.Format("容量　　　　　　 : {0:#,0} Bytes", cDrive.TotalSize) & vbNewLine &
                                      String.Format("空き容量　　　　 : {0:#,0} Bytes", cDrive.TotalFreeSpace) & vbNewLine &
                                      String.Format("ユーザの空き容量 : {0:#,0} Bytes", cDrive.AvailableFreeSpace)
                    Else
                        sDriveInfo &= vbTab & "Not Ready"
                    End If
                    sDriveInfo &= ControlChars.NewLine
                Next
                sDriveInfo &= vbNewLine
                Debug.WriteLine(sDriveInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sDriveInfo)
                End Using

                ' ---- レジストリ
                Dim sRegistryInfo As String = "■■■■ レジストリ ■■■■" & vbNewLine
                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            For Each keyName As String In regKey.GetSubKeyNames()
                                sRegistryInfo &= "[HKLM\" & REG_ROOTPATH & keyName & "\INFO]" & vbNewLine
                                Using regSubKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & keyName & "\INFO", RegistryKeyPermissionCheck.Default)
                                    For Each valueName As String In regSubKey.GetValueNames()
                                        sRegistryInfo &= valueName & "=" & regSubKey.GetValue(valueName) & vbNewLine
                                    Next
                                    regSubKey.Close()
                                End Using
                                sRegistryInfo &= "[HKLM\" & REG_ROOTPATH & keyName & "]" & vbNewLine
                                Using regSubKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & keyName, RegistryKeyPermissionCheck.Default)
                                    For Each valueName As String In regSubKey.GetValueNames()
                                        sRegistryInfo &= valueName & "=" & regSubKey.GetValue(valueName) & vbNewLine
                                    Next
                                    regSubKey.Close()
                                End Using
                            Next
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using
                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            For Each keyName As String In regKey.GetSubKeyNames()
                                sRegistryInfo &= "[HKCU\" & REG_ROOTPATH & keyName & "]" & vbNewLine
                                Using regSubKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & keyName, RegistryKeyPermissionCheck.Default)
                                    For Each valueName As String In regSubKey.GetValueNames()
                                        sRegistryInfo &= valueName & "=" & regSubKey.GetValue(valueName) & vbNewLine
                                    Next
                                    regSubKey.Close()
                                End Using
                            Next
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using
                sRegistryInfo &= vbNewLine
                Debug.WriteLine(sRegistryInfo)
                Using sw As New System.IO.StreamWriter(sTarget, True, System.Text.Encoding.GetEncoding("shift_jis"))
                    sw.Write(sRegistryInfo)
                End Using

                Me.Cursor = Nothing
                Me.Focus()

                MessageBox.Show(MSG_004, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Information)

            Catch ex As Exception
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_035, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    'メニュー[ヘルプ]-[バージョン情報]
    Private Sub MenuHVersion_Click(sender As Object, e As RoutedEventArgs) Handles MenuHVersion.Click

        Try
            Dim fm As New VersionWindow
            fm.Owner = Me
            fm.ShowDialog()
            Me.Activate()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< メニュー >>>>"
    Private Sub OpenFolder(ByVal sFilter As String, ByVal sKind As String)

        Try
            Dim ofd As OpenFileDialog = New OpenFileDialog

            With ofd

                .Filter = sFilter
                .RestoreDirectory = True
                .InitialDirectory = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir, sKind)
                Debug.WriteLine("OpenFileDialog [" & .InitialDirectory & "]")
                If .ShowDialog = True Then
                    Process.Start(.FileName)
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ControlSearchArea()

        Select Case btnAreaSearchSplitter.Tag
            Case "T"
                ''ヒストリーエリアのみ状態から（検索入力を開く）
                Me.AreaSearchHeight.Height = New GridLength(540)
                With btnAreaHistorySplitter
                    .Tag = "C"
                    .ToolTip = TIPS_SRCHSHOW
                End With
                With btnAreaSearchSplitter
                    .Tag = "C"
                    .ToolTip = TIPS_HISTORYSHOW
                End With
                MenuESearchArea.IsChecked = True
                MenuEHistoryArea.IsChecked = True
                MenuESearchArea.IsEnabled = True
                MenuEHistoryArea.IsEnabled = True
            Case "C"
                ''規定状態から（ヒストリーを閉じる）
                Me.AreaHistory.Height = New GridLength(0)
                Me.AreaSearchHeight.Height = New GridLength(1.0, GridUnitType.Star)
                With btnAreaHistorySplitter
                    .Tag = "B"
                    .ToolTip = TIPS_HISTORYHIDE
                End With
                With btnAreaSearchSplitter
                    .Tag = "B"
                End With
                MenuESearchArea.IsChecked = True
                MenuEHistoryArea.IsChecked = False
                MenuESearchArea.IsEnabled = False
                MenuEHistoryArea.IsEnabled = True
                MenuTHistoryExp.IsEnabled = False
                MenuTHistoryInp.IsEnabled = False
            Case "B"
        End Select

    End Sub

    Private Sub ControlHistoryArea()

        Select Case btnAreaHistorySplitter.Tag
            Case "T"
            Case "C"
                ''規定状態から（検索入力を閉じる）
                Me.AreaSearchHeight.Height = New GridLength(0)
                With btnAreaHistorySplitter
                    .Tag = "T"
                End With
                With btnAreaSearchSplitter
                    .Tag = "T"
                    .ToolTip = TIPS_SRCHHIDE
                End With
                MenuESearchArea.IsChecked = False
                MenuEHistoryArea.IsChecked = True
                MenuESearchArea.IsEnabled = True
                MenuEHistoryArea.IsEnabled = False
            Case "B"
                ''検索入力エリアのみ状態から（ヒストリーを開く）
                Me.AreaSearchHeight.Height = New GridLength(540)
                Me.AreaHistory.Height = New GridLength(1.0, GridUnitType.Star)
                With btnAreaHistorySplitter
                    .Tag = "C"
                    .ToolTip = TIPS_SRCHSHOW
                End With
                With btnAreaSearchSplitter
                    .Tag = "C"
                    .ToolTip = TIPS_HISTORYSHOW
                End With
                MenuESearchArea.IsChecked = True
                MenuEHistoryArea.IsChecked = True
                MenuESearchArea.IsEnabled = True
                MenuEHistoryArea.IsEnabled = True
                MenuTHistoryExp.IsEnabled = True
                MenuTHistoryInp.IsEnabled = True
        End Select

    End Sub

    Private Sub ControlKensakuArea()

        If btnAreaKensakuSplitter.Tag = "1" Then
            With Me.AreaKensakuWidth
                .MinWidth = New GridLength(AREA_KENSAKU_WIDTH).Value
                .Width = New GridLength(AREA_KENSAKU_WIDTH)
            End With
            With btnAreaKensakuSplitter
                .Tag = "0"
                .ToolTip = TIPS_SRCHHISTORYSHOW
            End With
            MenuESearchArea.IsEnabled = (btnAreaSearchSplitter.Tag <> "B")
            MenuEHistoryArea.IsEnabled = (btnAreaHistorySplitter.Tag <> "T")
            MenuTHistoryExp.IsEnabled = (btnAreaHistorySplitter.Tag <> "B")
            MenuTHistoryInp.IsEnabled = (btnAreaHistorySplitter.Tag <> "B")
        Else
            With Me.AreaKensakuWidth
                .MinWidth = New GridLength(0).Value
                .Width = New GridLength(0)
            End With
            With btnAreaKensakuSplitter
                .Tag = "1"
                .ToolTip = TIPS_SRCHHISTORYHIDE
            End With
            MenuESearchArea.IsEnabled = False
            MenuEHistoryArea.IsEnabled = False
            MenuTHistoryExp.IsEnabled = False
            MenuTHistoryInp.IsEnabled = False
        End If

    End Sub

    Private Sub ControlPreviewArea()

        If MenuEPreviewArea.IsChecked = True Then
            With Me.AreaPrevWidth
                .MinWidth = New GridLength(AREA_PREVIEW_WIDTH).Value
                .Width = New GridLength(CTUserSettings.Instance.areaPreviewWidth)
            End With
            With btnAreaPrevSplitter
                .Tag = "0"
                .ToolTip = TIPS_PREVSHOW
            End With
            MenuEMaxMin.IsEnabled = True
        Else
            With Me.AreaPrevWidth
                .MinWidth = New GridLength(0).Value
                .Width = New GridLength(0)
            End With
            With btnAreaPrevSplitter
                .Tag = "1"
                .ToolTip = TIPS_PREVHIDE
            End With
            MenuEMaxMin.IsEnabled = False
        End If

    End Sub
#End Region

#Region "<<<< Webアップデート処理 >>>>"
    Private Function AutoWebUpdate() As String

        AutoWebUpdate = ""

#If DEMO Then
        Exit Function
#End If
        If IsWebUpdateExecute(CTUserSettings.Instance.updateMode) Then
            AutoWebUpdate = WebUpdate(True)
        Else
            Debug.WriteLine("Webアップデートキャンセル：自動Webアップデート起動タイミング外")
        End If

    End Function

    Private Function IsWebUpdateExecute(ByVal nUpdateMode As Integer) As Boolean

        IsWebUpdateExecute = False

        If (nUpdateMode < 0) Or (2 < nUpdateMode) Then
            Exit Function
        End If

        Try
            Dim dateDateNow As Date = CType(Format(Now(), FORMAT_DATETIME), Date)
            Dim dateDateOld As Date = dateDateNow

            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        Dim sTemp As String = regKey.GetValue("WebUpdateTime", "").ToString
                        If sTemp <> "" Then
                            dateDateOld = "#" & sTemp & "#"
                        Else
                            IsWebUpdateExecute = True
                            Exit Function
                        End If
                        If dateDateNow <= dateDateOld Then
                            Exit Function
                        End If
                        regKey.Close()
                    End If
                End Using
                baseKey.Close()
            End Using

            Select Case nUpdateMode
                Case 0
                    If DateAdd(DateInterval.Hour, 24, dateDateOld) <= dateDateNow Then
                        IsWebUpdateExecute = True
                    End If
                Case 1
                    If DateAdd(DateInterval.Day, 7, dateDateOld) <= dateDateNow Then
                        IsWebUpdateExecute = True
                    End If
                Case 2
                    If DateAdd(DateInterval.Month, 1, dateDateOld) <= dateDateNow Then
                        IsWebUpdateExecute = True
                    End If
            End Select

        Catch ex As Exception
        End Try

    End Function

    Private Function WebUpdate(Optional ByVal bAutoUpdate As Boolean = True) As String

        Dim sResult As String = ""
        Dim sTempDir As String = ""

        WebUpdate = sResult

#If DEMO Then
        Exit Function
#End If

        If "" = Trim(CtCommonSettings.Instance.serialKey) Then
            Debug.WriteLine("Webアップデートキャンセル：シリアル番号未登録")
            Exit Function
        End If

        Debug.WriteLine("Webアップデート：起動")

        Dim webClient As New System.Net.WebClient
        Dim sUpdateFile As String = ""
        Dim sTitleMsg As String = PROJECT_LONGNAME & CTYEAR & " Webアップデート" & IIf(IsAdminInstall() And CTUserSettings.Instance.updateTest, "（テストモード）", "")

        Try
            sUpdateFile = IIf(IsAdminInstall() And CTUserSettings.Instance.updateTest, FILE_WEBUPDTEST, FILE_WEBUPDATE)

            With CtCommonSettings.Instance

                'プロキシサーバを使用する場合の設定
                If .useProxy = True Then
                    Dim proxy As New System.Net.WebProxy("http://" & .proxyURL & ":" & .proxyPort)
                    System.Net.WebRequest.DefaultWebProxy = proxy
                    webClient.Proxy = proxy
                End If

                'ワークディレクトリの場所の設定と作成
                sTempDir = System.IO.Path.Combine(.databaseDir, "Update")
                If System.IO.Directory.Exists(sTempDir) = False Then 'なければ作る
                    System.IO.Directory.CreateDirectory(sTempDir)
                End If

            End With

            'スプラッシュ・スクリーンの表示開始
            If Not bAutoUpdate Then
                pv_UpdateProgressWindow = New UpdateProgressWindow
                With pv_UpdateProgressWindow
                    .lblMessage.Content = "ファイルの更新状況を確認しています...　（この処理は時間がかかる場合があります）"
                    .Owner = Me
                    .Show()
                    System.Threading.Thread.Sleep(100)
                    Do
                        Call DoEvents()
                    Loop Until (.IsVisible)
                End With
            Else
                With CType(My.Application.MainWindow, StartUpWindow)
                    .lblMessage.Content = "ファイルの更新状況を確認しています...　（この処理は時間がかかる場合があります）"
                End With
                Call DoEvents()
            End If

            '更新確認ファイルのダウンロード
            Debug.WriteLine("ダウンロード：「" & URL_WEBUPDATE & sUpdateFile & "」→「" & System.IO.Path.Combine(sTempDir, sUpdateFile) & "」")
            System.IO.File.Delete(System.IO.Path.Combine(sTempDir, sUpdateFile))
            Dim bConnectDone As Boolean = True
            Try
                webClient.DownloadFile(URL_WEBUPDATE & sUpdateFile, System.IO.Path.Combine(sTempDir, sUpdateFile))
            Catch ex As Exception
                bConnectDone = False
            End Try

            'スプラッシュ・スクリーンの表示終了
            If Not bAutoUpdate Then
                With pv_UpdateProgressWindow
                    .pv_bWindowClose = True
                    .Close()
                    System.Threading.Thread.Sleep(100)
                    Do
                        Call DoEvents()
                    Loop While (.IsVisible)
                    pv_UpdateProgressWindow = Nothing
                End With
            End If

            '更新確認
            Dim sValues As String()
            If bConnectDone Then
                sValues = IO.File.ReadAllLines(System.IO.Path.Combine(sTempDir, sUpdateFile), System.Text.Encoding.GetEncoding("Shift_JIS"))
                System.IO.File.Delete(System.IO.Path.Combine(sTempDir, sUpdateFile))
            Else
                Erase sValues
            End If
            Do
                If sValues Is Nothing Then
                    sResult = "NONE"
                ElseIf 0 = sValues.Length Then
                    sResult = "NONE"
                Else
                    Dim bGoUpdate As Boolean = False
                    Dim sValuesSplit As String() = Split(",", ",")
                    Try
                        sValuesSplit = Split(sValues(0), ",")
                        If CtCommonSettings.Instance.productVersion < sValuesSplit(0) Then
                            bGoUpdate = True
                        End If
                    Catch ex As Exception
                    End Try
                    If bGoUpdate Then
                        'プログラム起動時に自動Webアップデートが起動された場合、スプラッシュ画面が表示されているのでここで表示を消す
                        If bAutoUpdate Then
                            My.Application.MainWindow.Visibility = Visibility.Collapsed
                        End If
                        If MessageBoxResult.No = MessageBox.Show("更新されたファイルがあります。今すぐダウンロードして更新しますか？", sTitleMsg, MessageBoxButton.YesNo, MessageBoxImage.Question) Then
                            Exit Do
                        End If

                        'スプラッシュ・スクリーンの表示開始
                        pv_UpdateProgressWindow = New UpdateProgressWindow
                        With pv_UpdateProgressWindow
                            .lblMessage.Content = "ファイルをダウンロードしています...　（この処理は時間がかかる場合があります）"
                            .Owner = Me
                            .Show()
                            System.Threading.Thread.Sleep(100)
                            Do
                                Call DoEvents()
                            Loop Until (.IsVisible)
                        End With

                        '更新ファイルのダウンロード
                        Dim bDownloadDone As Boolean = False
                        Try
                            sUpdateFile = sValuesSplit(1).Substring(InStrRev(sValuesSplit(1), "/"))
                            Debug.WriteLine("ダウンロード：「" & sValuesSplit(1) & "」→「" & System.IO.Path.Combine(sTempDir, sUpdateFile) & "」")
                            System.IO.File.Delete(System.IO.Path.Combine(sTempDir, sUpdateFile))
                            webClient.DownloadFile(sValuesSplit(1), System.IO.Path.Combine(sTempDir, sUpdateFile))
                            bDownloadDone = True
                        Catch ex As Exception
                        End Try

                        'スプラッシュ・スクリーンの表示終了
                        With pv_UpdateProgressWindow
                            .pv_bWindowClose = True
                            .Close()
                            System.Threading.Thread.Sleep(100)
                            Do
                                Call DoEvents()
                            Loop While (.IsVisible)
                            pv_UpdateProgressWindow = Nothing
                        End With

                        If bDownloadDone Then
                            MessageBox.Show("更新を行うため、" & PROJECT_LONGNAME & CTYEAR & "を終了します。", sTitleMsg, MessageBoxButton.OK, MessageBoxImage.Information)
                            MessageBox.Show("更新完了後、" & PROJECT_LONGNAME & CTYEAR & "を最初に起動したときに、ツール(T) - 問題データファイルのチェック(E) を実行してください。", sTitleMsg, MessageBoxButton.OK, MessageBoxImage.Information)

                            pb_ProcessWithDone = System.IO.Path.Combine(sTempDir, sUpdateFile)
                            CtCommonSettings.Instance.productVersion = sValuesSplit(0) '仕込む

                            'アプリケーション終了時に実行するプロセス名が指定されている場合、そのプロセスを起動する
                            If "" <> pb_ProcessWithDone Then
                                Dim sCTUpdatePath As String = pb_ProcessWithDone
                                Dim sCTUpdateArg As String = ""
                                Dim psi As New System.Diagnostics.ProcessStartInfo
                                With psi
                                    .UseShellExecute = True
                                    .FileName = sCTUpdatePath
                                    .Arguments = sCTUpdateArg
                                    .Verb = "runas"
                                    Try
                                        System.Diagnostics.Process.Start(psi)
                                        sResult = "OK"
                                    Catch ex As System.ComponentModel.Win32Exception
                                        MessageBox.Show("アップデートは完了していません。" & vbNewLine & vbNewLine & "管理者アカウントのパスワードをご用意ください。", MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                        sResult = ""
                                    End Try
                                End With
                                If sResult = "" Then
                                    Try
                                        Dim sResume(1) As String
                                        sResume(0) = sCTUpdatePath
                                        sResume(1) = sCTUpdateArg
                                        IO.File.WriteAllLines(System.IO.Path.Combine(sTempDir, "resume"), sResume, System.Text.Encoding.GetEncoding("Shift_JIS"))
                                    Catch ex As Exception
                                    End Try
                                End If
                            End If
                        Else
                            sResult = "NONE"
                        End If

                    Else
                        sResult = "NONE"
                    End If
                End If

                If sResult <> "" Then
                    Call RecordWebUpdateTime()
                End If

            Loop While False

        Catch ex As Exception
            'プログラム起動時に自動Webアップデートが起動された場合、スプラッシュ画面が表示されているのでここで表示を消す
            If bAutoUpdate Then
                My.Application.MainWindow.Visibility = Visibility.Collapsed
            End If
            'スプラッシュ・スクリーンが表示されている場合、ここで表示を消す
            If pv_UpdateProgressWindow IsNot Nothing Then
                With pv_UpdateProgressWindow
                    If .IsVisible Then
                        .pv_bWindowClose = True
                        .Close()
                        System.Threading.Thread.Sleep(100)
                        Do
                            Call DoEvents()
                        Loop While (.IsVisible)
                    End If
                    pv_UpdateProgressWindow = Nothing
                End With
            End If
            sResult = "ERROR"
            MessageBox.Show("Webアップデートに失敗しました", sTitleMsg, MessageBoxButton.OK, MessageBoxImage.Exclamation)
        Finally
            WebUpdate = sResult
        End Try

    End Function
#End Region

#Region "<<<< 検索 >>>>"
    Public Function GetRecords() As Integer

        Dim nRecords As Integer = 0

        Try
            Dim sSQL As String = "SELECT " & RemakeSQL() & pb_sSQLstring.Substring(pb_sSQLstring.IndexOf(" FROM "))

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    nRecords = dtSet.Tables(0).Rows.Count
                    If 0 < nRecords Then

                        fgResult.ItemsSource = dtSet.Tables(0).AsDataView
                        Call InitializeResultGrid(CTUserSettings.Instance.columnsOrderResult)

                        Dim style As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                            .Foreground = New SolidColorBrush(Color.FromRgb(&HF5, &HF5, &HF5)),
                            .Background = New SolidColorBrush(Color.FromRgb(&H80, &H80, &H80))
                        }

                        With fgResult
                            For n As Integer = 0 To .Rows.Count - 1
                                With .Rows(n)
                                    If .Item(ITEM_BINDING_SJ) = False And CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Or
                                       .Item(ITEM_BINDING_SK) = False And CTUserSettings.Instance.initDocApp.ToUpper <> "WORD" Then
                                        .Item(ITEM_BINDING_S0) = False
                                        .IsReadOnly = True
                                        .CellStyle = style
                                    End If
                                End With
                            Next
                        End With

                        Dim rowIndex() As Integer
                        ReDim rowIndex(0)
                        With fgWel
                            For n As Integer = 0 To .Rows.Count - 1
                                Dim nRow As Integer = n
                                Dim query = From row In dtSet.Tables(0).AsEnumerable()
                                            Where row.Field(Of System.Int32)(ITEM_BINDING_S1) = .Rows(nRow).Item(ITEM_BINDING_S1)
                                            Where row.Field(Of System.Int32)(ITEM_BINDING_S2) = .Rows(nRow).Item(ITEM_BINDING_S2)
                                            Select row
                                'For Each row In query
                                '    row.SetField(ITEM_BINDING_S0, True)
                                'Next
                                If query.Count > 0 Then
                                    ReDim Preserve rowIndex(rowIndex.GetUpperBound(0) + 1)
                                    rowIndex(rowIndex.GetUpperBound(0)) = dtSet.Tables(0).Rows.IndexOf(query.First())
                                End If
                            Next
                        End With

                        For n As Integer = 1 To rowIndex.GetUpperBound(0)
                            With fgResult.Rows(rowIndex(n))
                                .Item(ITEM_BINDING_S0) = True
                                .IsReadOnly = True
                                .CellStyle = style
                            End With
                        Next

                        fgResult.Select(0, 0)

                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

            With fgResult
                For n As Integer = 0 To .Rows.Count - 1
                    If .Rows(n).Item(ITEM_BINDING_S0) Then
                        btnPutTray.IsEnabled = True
                        Exit Function
                    End If
                Next
            End With
            btnPutTray.IsEnabled = False

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            GetRecords = nRecords
        End Try

    End Function
#End Region

#Region "<<<< 検索条件（検索条件ツリー） イベント処理 >>>>"
    Private Sub btnJKBack_Click(sender As Object, e As RoutedEventArgs) Handles btnJKBack.Click

        Try
            Call BackJK()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnJKForward_Click(sender As Object, e As RoutedEventArgs) Handles btnJKForward.Click

        Try
            Call ForwardJK()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnClearJoken_Click(sender As Object, e As RoutedEventArgs) Handles btnClearJoken.Click

        Try
            PlaySoundFile(SOUND_SEARCH)
            Call ClearJoken()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgSearchTree_PreviewMouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs) Handles fgSearchTree.PreviewMouseLeftButtonDown

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            Dim pos As HitTestInfo = TryCast(sender, C1FlexGrid).HitTest(e)

            If pos.CellType <> CellType.Cell Then
                pv_nSTMouseDownCol = -1
            Else
                pv_nSTMouseDownCol = pos.Column
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    'Private Sub fgSearchTree_PreviewMouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs) Handles fgSearchTree.PreviewMouseLeftButtonUp

    '    Try
    '        If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
    '            Exit Sub
    '        End If

    '        Dim pos As HitTestInfo = TryCast(sender, C1FlexGrid).HitTest(e)

    '        If pos.CellType <> CellType.Cell OrElse
    '           pv_nSTMouseDownCol <> pos.Column OrElse
    '           pv_nSTMouseDownCol = -1 Then
    '        Else
    '            Call GetSearchTreeItem(pv_nSTMouseDownCol)
    '        End If
    '        pv_nSTMouseDownCol = -1

    '    Catch ex As Exception
    '        MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
    '                        MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
    '    End Try

    'End Sub

    Public Sub fgSearchTree_TextBlock1MouseLeftButtonUp()

        Try
            If pv_nSTMouseDownCol = -1 Then
            Else
                Call GetSearchTreeItem(pv_nSTMouseDownCol)
            End If
            pv_nSTMouseDownCol = -1

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub fgSearchTree_TextBlock2MouseLeftButtonUp()

        Try
            If pv_nSTMouseDownCol = -1 Then
            Else
                Call DeleteSearchTreeItem(pv_nSTMouseDownCol)
            End If
            pv_nSTMouseDownCol = -1

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgSearchTree_SizeChanged(sender As Object, e As SizeChangedEventArgs) Handles fgSearchTree.SizeChanged

        Call ResizeSearchTree()

    End Sub
#End Region

#Region "<<<< 検索条件（検索条件ツリー）>>>>"
    Private Sub InitSearchTree()

        Try
            With fgSearchTree
                .Rows.Clear()
                .Columns.Clear()
                .Foreground = Brushes.Blue
            End With

            pb_nSearchTreeIndex = 0
            Call AddSearchTree(ST_JOKEN.JokenAll, "", STR_ALLRECORDS)

            pv_sNowJK = "" & STR_ALLRECORDSJK

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub SetColorSearchTree(ByVal nItemIndex As Integer)

        Try
            With fgSearchTree
                For nCol As Integer = LBound(pv_sSTColumn) To UBound(pv_sSTColumn)
                    If nItemIndex < nCol Then
                        .Columns(nCol).Width = New GridLength(0)
                    Else
                        .Columns(nCol).Width = GridLength.Auto
                        .AutoSizeColumn(nCol, 0)
                    End If
                Next
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function AddSearchTree(ByVal nJoken As ST_JOKEN, ByVal sWhere As String, ByVal sItem As String, Optional ByVal sCode() As String = Nothing) As String

        Dim sResult As String = ""

        Try
            Dim c As FlexGrid.Column = New FlexGrid.Column
            With c
                .HorizontalAlignment = HorizontalAlignment.Left
                .VerticalAlignment = VerticalAlignment.Center
                .Foreground = Brushes.Blue
            End With

            With fgSearchTree

                Do
                    If 0 < pb_nSearchTreeIndex Then
                        'ADD CT2024
                        Select Case nJoken
                            Case ST_JOKEN.JokenFreeword
                            Case ST_JOKEN.JokenSakuin
                            Case ST_JOKEN.JokenNaiyouNew
                            Case ST_JOKEN.JokenNaiyouOldDai
                            Case ST_JOKEN.JokenNaiyouOldChu
                            Case ST_JOKEN.JokenNaiyouOldSho
                            Case Else
                                For nChk As Integer = LBound(pv_nSTJoken) To pb_nSearchTreeIndex - 1 'UBound(pv_nSTJoken) 'CHG CT2025
                                    If nJoken = pv_nSTJoken(nChk) Then
                                        pv_sSTColumn(nChk) = sItem
                                        '.Item(0, nChk) = sItem                                               'DEL CT2025
                                        Dim item1 As New SearchTreeMyData With {.Joken = sItem}               'ADD CT2025
                                        .Item(0, nChk) = item1                                                'ADD CT2025
                                        .Select(0, nChk, True)
                                        .AutoSizeColumn(nChk, 0)
                                        '.Columns(nChk).CellStyle.TextDecorations = TextDecorations.Underline 'DEL CT2025
                                        sResult = pv_sSTWhere(nChk)                                           'ADD CT2025 バグ修正（検索条件を差し替えた場合、旧検索条件文字列を返す）
                                        pv_nSTJoken(nChk) = nJoken
                                        pv_sSTWhere(nChk) = sWhere
                                        pv_sSTColumn(nChk) = sItem
                                        Exit Do
                                    End If
                                Next
                        End Select
                        'ADD CT2024
                        For nIndex As Integer = .Columns.Count - 1 To pb_nSearchTreeIndex Step -1
                            .Columns.RemoveAt(nIndex)
                        Next
                    End If
                    .Columns.Add(c)
                    If .Rows.Count < 1 Then
                        .Rows.Add(New FlexGrid.Row)
                    End If
                    ReDim Preserve pv_nSTJoken(pb_nSearchTreeIndex)         'ADD CT2024
                    pv_nSTJoken(pb_nSearchTreeIndex) = nJoken               'ADD CT2024
                    ReDim Preserve pv_sSTWhere(pb_nSearchTreeIndex)         'ADD CT2024
                    pv_sSTWhere(pb_nSearchTreeIndex) = sWhere               'ADD CT2024
                    ReDim Preserve pv_sSTColumn(pb_nSearchTreeIndex)
                    pv_sSTColumn(pb_nSearchTreeIndex) = sItem
                    ReDim Preserve pv_sSTJokenCode(pb_nSearchTreeIndex)     'ADD CT2025
                    pv_sSTJokenCode(pb_nSearchTreeIndex) = ""
                    If nJoken = ST_JOKEN.JokenNaiyouNew Then
                        For n As Integer = LBound(sCode) To UBound(sCode)
                            pv_sSTJokenCode(pb_nSearchTreeIndex) &= ("/" & sCode(n))
                        Next
                        pv_sSTJokenCode(pb_nSearchTreeIndex) = pv_sSTJokenCode(pb_nSearchTreeIndex).Substring(1)
                    End If
                    '.Item(0, .Columns.Count - 1) = sItem                   'DEL CT2025
                    Dim item2 As New SearchTreeMyData With {.Joken = sItem} 'ADD CT2025
                    .Item(0, .Columns.Count - 1) = item2                    'ADD CT2025
                    .Select(0, .Columns.Count - 1, True)
                    .AutoSizeColumn(.Columns.Count - 1, 0)
                    .Columns(.Columns.Count - 1).CellStyle.TextDecorations = TextDecorations.Underline
                Loop While False

            End With

            pv_sNowJK = GetSearchTreeJK()
            Call ResizeSearchTree()

            '分類のハイライト
            Call Bunrui_HilightKeyword()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            AddSearchTree = sResult
        End Try

    End Function

    Private Sub ChangeSearchTree(ByVal nPos As Integer, ByVal nJoken As ST_JOKEN, ByVal sItem As String) 'ADD CT2024

        Try
            With fgSearchTree

                pv_nSTJoken(nPos) = nJoken
                pv_sSTColumn(nPos) = sItem
                .Item(0, nPos) = sItem
                'If nPos = (.Columns.Count - 1) Then
                '    .Select(0, nPos, True)
                'End If
                .AutoSizeColumn(nPos, 0)
                'If nPos = (.Columns.Count - 1) Then
                '    .Columns(nPos).CellStyle.TextDecorations = TextDecorations.Underline
                'End If

            End With

            pv_sNowJK = GetSearchTreeJK()
            Call ResizeSearchTree()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function IsExistBunruiJoken() As Integer 'ADD CT2025

        IsExistBunruiJoken = -1

        Try
            With fgSearchTree
                If 0 < pb_nSearchTreeIndex Then
                    For nIndex As Integer = UBound(pv_nSTJoken) To LBound(pv_nSTJoken) Step -1
                        If (pv_nSTJoken(nIndex) = ST_JOKEN.JokenNaiyouOldDai Or
                            pv_nSTJoken(nIndex) = ST_JOKEN.JokenNaiyouOldChu Or
                            pv_nSTJoken(nIndex) = ST_JOKEN.JokenNaiyouOldSho Or
                            pv_nSTJoken(nIndex) = ST_JOKEN.JokenNaiyouNew Or
                            pv_sSTColumn(nIndex).IndexOf(STR_TREEFREEBUNRUI) > 0) And
                           (0 < .Columns.Item(nIndex).Width.Value) Then
                            IsExistBunruiJoken = nIndex
                            Exit Function
                        End If
                    Next
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function IsExistJoken(ByVal nJoken As ST_JOKEN, Optional ByVal nContinue As Integer = -1) As Integer 'ADD CT2024

        IsExistJoken = -1

        Try
            With fgSearchTree
                If 0 < pb_nSearchTreeIndex Then
                    For nIndex As Integer = IIf(nContinue < 0, LBound(pv_nSTJoken), nContinue) To UBound(pv_nSTJoken)
                        If pv_nSTJoken(nIndex) = nJoken And 0 < .Columns.Item(nIndex).Width.Value Then
                            IsExistJoken = nIndex
                            Exit Function
                        End If
                    Next
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function IsExistSearchTree(ByVal sItem As String) As Boolean

        IsExistSearchTree = False

        Try
            With fgSearchTree
                If 0 < pb_nSearchTreeIndex Then
                    For nIndex As Integer = LBound(pv_sSTColumn) To UBound(pv_sSTColumn)
                        If pv_sSTColumn(nIndex) = sItem And 0 < .Columns.Item(nIndex).Width.Value Then
                            IsExistSearchTree = True
                            Exit Function
                        End If
                    Next
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function GetSearchTreeJK() As String

        GetSearchTreeJK = "" & STR_ALLRECORDSJK
        If 0 = pb_nSearchTreeIndex Then
            Exit Function
        End If

        Try
            Dim sBuffer As String = ""
            For nIndex As Integer = LBound(pv_sSTColumn) + 1 To UBound(pv_sSTColumn)
                sBuffer &= pv_sSTColumn(nIndex)
                If nIndex = pb_nSearchTreeIndex Then
                    Exit For
                End If
            Next
            GetSearchTreeJK = sBuffer

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Sub ResizeSearchTree()

        Try
            With fgSearchTree

                Dim w As Double = 0
                For Each c In .Columns
                    w += c.ActualWidth
                Next
                If w <= .ActualWidth Then
                    SearchTreeHeight.Height = New GridLength(26)
                Else
                    SearchTreeHeight.Height = New GridLength(26 + 14)
                End If

            End With

            'ADD CT2024
            Do
                If MY_SUBJECT_CODE = "J" Or
                   MY_SUBJECT_CODE = "E" Or
                   MY_SUBJECT_CODE = "Z1" Or
                   MY_SUBJECT_CODE = "Z2" Then
                    Exit Do
                End If
                If MY_SUBJECT_CODE = "Y1" Or
                   MY_SUBJECT_CODE = "Y2" Then
                    If CTSettings.Instance.subjectNameSubCD = "X" Then
                        Exit Do
                    End If
                End If
                If pv_nSTJoken IsNot Nothing Then
                    For n As Integer = LBound(pv_nSTJoken) To UBound(pv_nSTJoken)
                        If n <= pb_nSearchTreeIndex Then
                            If pv_nSTJoken(n) = ST_JOKEN.JokenNaiyouNew Then
                                rdoJKKamoku1.IsEnabled = rdoJKKamoku1.IsChecked
                                rdoJKKamoku2.IsEnabled = rdoJKKamoku2.IsChecked
                                rdoJKKamoku3.IsEnabled = rdoJKKamoku3.IsChecked
                                rdoJKKamoku4.IsEnabled = rdoJKKamoku4.IsChecked
                                rdoJKKamoku5.IsEnabled = rdoJKKamoku5.IsChecked
                                rdoJKKamoku6.IsEnabled = rdoJKKamoku6.IsChecked
                                Exit Do
                            End If
                        End If
                    Next
                End If
                rdoJKKamoku1.IsEnabled = True
                rdoJKKamoku2.IsEnabled = True
                rdoJKKamoku3.IsEnabled = True
                rdoJKKamoku4.IsEnabled = True
                rdoJKKamoku5.IsEnabled = True
                rdoJKKamoku6.IsEnabled = True
            Loop While False
            'ADD CT2024

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

        Call KaniHyouji_HilightKeyword()

    End Sub

    Private Sub BackJK()

        Try
            Me.Focus()

            'これ以上戻れない場合は何もしない
            If pb_nSearchTreeIndex = 0 Then
                Exit Sub
            End If

            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            If 0 < pb_nSearchTreeIndex Then
                pb_nSearchTreeIndex -= 1
            End If

            SetColorSearchTree(pb_nSearchTreeIndex)
            pb_nSQLHistoryCount = pb_nSearchTreeIndex
            pb_sSQLstring = pb_sSQLHistory(pb_nSQLHistoryCount)
            pb_nSQLMeta = pb_nSQLMetaHistory(pb_nSQLHistoryCount)

            Dim nRecords As Integer = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetWhereHistory(pb_sSQLstring)

            pv_sNowJK = GetSearchTreeJK()
            Call ResizeSearchTree()

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Sub ForwardJK()

        Try
            Me.Focus()

            Dim nItemCount As Integer = fgSearchTree.Columns.Count

            '1項目しかない場合、あるいは、これ以上進めない場合は何もしない
            If (nItemCount <= 1) OrElse (nItemCount <= (pb_nSearchTreeIndex + 1)) Then
                Exit Sub
            End If

            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            pb_nSearchTreeIndex += 1

            SetColorSearchTree(pb_nSearchTreeIndex)
            pb_nSQLHistoryCount = pb_nSearchTreeIndex
            pb_sSQLstring = pb_sSQLHistory(pb_nSQLHistoryCount)
            pb_nSQLMeta = pb_nSQLMetaHistory(pb_nSQLHistoryCount)

            Dim nRecords As Integer = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetWhereHistory(pb_sSQLstring)

            pv_sNowJK = GetSearchTreeJK()
            Call ResizeSearchTree()

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Sub GetSearchTreeItem(ByVal nColumnIndex As Integer)

        Try
            Me.Focus()

            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            pb_nSearchTreeIndex = nColumnIndex

            SetColorSearchTree(pb_nSearchTreeIndex)
            pb_nSQLHistoryCount = pb_nSearchTreeIndex
            pb_sSQLstring = pb_sSQLHistory(pb_nSQLHistoryCount)
            pb_nSQLMeta = pb_nSQLMetaHistory(pb_nSQLHistoryCount)

            Dim nRecords As Integer = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetWhereHistory(pb_sSQLstring)

            pv_sNowJK = GetSearchTreeJK()
            Call ResizeSearchTree()

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Sub DeleteSearchTreeItem(ByVal nColumnIndex As Integer)

        Dim n As Integer = 0

        Try
            Me.Focus()

            If MessageBoxResult.Cancel = MessageBox.Show("検索条件「" & pv_sSTColumn(nColumnIndex).Substring(STR_TREEPAUSE.Length) & "」を削除してよろしいですか？", MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question) Then
                Exit Sub
            End If

            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDelSQL As String = pv_sSTWhere(nColumnIndex)
            Debug.WriteLine(sDelSQL)

            For n = nColumnIndex To pb_nSearchTreeIndex - 1
                pb_sSQLHistory(n) = pb_sSQLHistory(n + 1).Replace(sDelSQL, "")
                pb_nSQLMetaHistory(n) = pb_nSQLMetaHistory(n + 1)
                pv_sSTColumn(n) = pv_sSTColumn(n + 1)
                pv_nSTJoken(n) = pv_nSTJoken(n + 1)
                pv_sSTWhere(n) = pv_sSTWhere(n + 1)
                pv_sSTJokenCode(n) = pv_sSTJokenCode(n + 1)
            Next

            pb_nSearchTreeIndex -= 1

            ReDim Preserve pb_sSQLHistory(pb_nSearchTreeIndex)
            ReDim Preserve pb_nSQLMetaHistory(pb_nSearchTreeIndex)
            ReDim Preserve pv_sSTColumn(pb_nSearchTreeIndex)
            ReDim Preserve pv_nSTJoken(pb_nSearchTreeIndex)
            ReDim Preserve pv_sSTWhere(pb_nSearchTreeIndex)
            ReDim Preserve pv_sSTJokenCode(pb_nSearchTreeIndex)

            SetColorSearchTree(pb_nSearchTreeIndex)
            pb_nSQLHistoryCount = pb_nSearchTreeIndex
            pb_sSQLstring = pb_sSQLHistory(pb_nSQLHistoryCount)
            pb_nSQLMeta = pb_nSQLMetaHistory(pb_nSQLHistoryCount)

            fgSearchTree.Columns.RemoveAt(nColumnIndex)

            Dim nRecords As Integer = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetWhereHistory(pb_sSQLstring)

            pv_sNowJK = GetSearchTreeJK()
            Call ResizeSearchTree()

            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub
#End Region

#Region "<<<< ヒストリー イベント処理 >>>>"
    Private Sub btnInpHistory_Click(sender As Object, e As RoutedEventArgs) Handles btnInpHistory.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Call MenuTHistoryInp_PerformClick()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnExpHistory_Click(sender As Object, e As RoutedEventArgs) Handles btnExpHistory.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Call MenuTHistoryExp_PerformClick()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnAreaHistorySplitter_Click(sender As Object, e As RoutedEventArgs) Handles btnAreaHistorySplitter.Click
        Call MenuEHistoryArea_PerformClick()
    End Sub

    Private Sub btnAreaSearchSplitter_Click(sender As Object, e As RoutedEventArgs) Handles btnAreaSearchSplitter.Click
        Call MenuESearchArea_PerformClick()
    End Sub

    Private Sub tvHistory_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            With TryCast(sender, C1TreeView)

                If .InputHitTest(e.GetPosition(sender)).GetType = GetType(System.Windows.Controls.Border) Then
                    Debug.WriteLine("ノード外のクリック")
                    Exit Sub
                End If

                Call CopyToWelFromHistory(True)

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub tvHistory_PreviewMouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs) Handles tvHistory.PreviewMouseLeftButtonDown

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            With TryCast(sender, C1TreeView)

                If .InputHitTest(e.GetPosition(sender)).GetType = GetType(System.Windows.Controls.Border) Then
                    Debug.WriteLine("ノード外のクリック")
                    Exit Sub
                End If

                If .SelectedItem IsNot Nothing Then
                    If .SelectedItem.Header.GetType = Type.GetType("System.String") Then
                        If .GetNode(e.GetPosition(Me)).Header.ToString <> "" Then
                            .GetNode(e.GetPosition(Me)).IsSelected = True
                        End If
                    Else
                        .SelectedItem.Focus()
                    End If
                End If

            End With

            pv_pointDropDownInitial = Me.PointToScreen(e.GetPosition(Me))

            fgWel.AllowDrop = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub tvHistory_PreviewMouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs) Handles tvHistory.PreviewMouseLeftButtonUp

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            pv_pointDropDownInitial = New Point()

            fgWel.AllowDrop = False

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub tvHistory_PreviewMouseMove(sender As Object, e As MouseEventArgs) Handles tvHistory.PreviewMouseMove

        Try
            If (sender Is Nothing) Or (pv_pointDropDownInitial.Equals(New Point())) Or (e.LeftButton = MouseButtonState.Released) Then
                Exit Sub
            End If

            Dim currentPos As Point = Me.PointToScreen(e.GetPosition(Me))

            If (pv_pointDropDownInitial - currentPos).Length < 10 Then
                Exit Sub
            End If

            With TryCast(sender, C1TreeView)

                .AllowDrop = True

                With TryCast(sender, C1TreeView)
                    If .GetNode(e.GetPosition(Me)).Header.ToString <> "" Then
                        .GetNode(e.GetPosition(Me)).IsSelected = True
                    End If
                End With
                pv_sDragDropSource = STR_DDHISTORY
                pv_objDragDropData = .SelectedItem

                DragDrop.DoDragDrop(sender, .Name, DragDropEffects.Copy)

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub tvHistory_QueryContinueDrag(sender As Object, e As QueryContinueDragEventArgs) Handles tvHistory.QueryContinueDrag

        Try
            If (e.KeyStates And DragDropKeyStates.LeftMouseButton) = DragDropKeyStates.None Then

                e.Action = DragAction.Cancel

                pv_pointDropDownInitial = New Point()

                TryCast(sender, C1TreeView).AllowDrop = False

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub tvHistory_PreviewMouseRightButtonDown(sender As Object, e As MouseButtonEventArgs) Handles tvHistory.PreviewMouseRightButtonDown

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            With TryCast(sender, C1TreeView)
                If .SelectedItem IsNot Nothing Then
                    If .SelectedItem.Header.GetType = Type.GetType("System.String") Then
                        If .GetNode(e.GetPosition(Me)).Header.ToString <> "" Then
                            .GetNode(e.GetPosition(Me)).IsSelected = True
                        End If
                    Else
                        .SelectedItem.Focus()
                    End If
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub tvHistory_ContextMenuOpening(sender As Object, e As ContextMenuEventArgs) Handles tvHistory.ContextMenuOpening

        If tvHistory.SelectedItem Is Nothing Then
            ContextMenuHistory_IntoWel.IsEnabled = False
            ContextMenuHistory_Delete.IsEnabled = False
            ContextMenuHistory_Rename.IsEnabled = False
        ElseIf (tvHistory.SelectedItem.Tag = "") Then
            ContextMenuHistory_IntoWel.IsEnabled = False
            ContextMenuHistory_Delete.IsEnabled = False
            ContextMenuHistory_Rename.IsEnabled = False
        Else
            ContextMenuHistory_IntoWel.IsEnabled = True
            ContextMenuHistory_Delete.IsEnabled = True
            ContextMenuHistory_Rename.IsEnabled = (tvHistory.SelectedItem.Tag = "1")
        End If

    End Sub

    Private Sub ContextMenuHistory_IntoWel_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuHistory_IntoWel.Click
        Debug.WriteLine("ContextMenuHistory_IntoWel.Click")
        Call CopyToWelFromHistory()
    End Sub

    Private Sub ContextMenuHistory_Delete_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuHistory_Delete.Click
        Debug.WriteLine("ContextMenuHistory_Delete.Click")

        Try
            If MessageBoxResult.Cancel = MessageBox.Show(MSG_ERR_057, MSGTTL_ASK, MessageBoxButton.OKCancel, MessageBoxImage.Question) Then
                Exit Sub
            End If
            Call DeleteNode()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuHistory_Rename_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuHistory_Rename.Click
        Debug.WriteLine("ContextMenuHistory_Rename.Click")

        Try
            With tvHistory
                pv_sBeforeEditNode = .SelectedItem.Header
                Dim c As New TextBox
                c.MaxLength = 128
                c.Text = .SelectedItem.Header.ToString
                .SelectedItem.Header = c
                '.SelectedItem.Name = ITEM_ACTIVENODE
                Call DoEvents()
                AddHandler c.KeyUp, AddressOf nodeItem_KeyUp
                AddHandler c.LostFocus, AddressOf nodeItem_LostFocus
                With CType(.SelectedItem.Header, TextBox)
                    .Focus()
                    .Select(.Text.Length, 0)
                End With
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub nodeItem_KeyUp(sender As Object, e As RoutedEventArgs)
        Debug.WriteLine("nodeItem_KeyUp")

        Try
            Select Case CType(e, KeyEventArgs).Key
                Case Key.Enter
                Case Key.Tab
                Case Key.Escape
                Case Else
                    Exit Sub
            End Select

            RemoveHandler CType(sender, TextBox).KeyUp, AddressOf nodeItem_KeyUp
            RemoveHandler CType(sender, TextBox).LostFocus, AddressOf nodeItem_LostFocus
            Call AfterEditNode(CType(e, KeyEventArgs).Key = Key.Escape)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub nodeItem_LostFocus(sender As Object, e As RoutedEventArgs)
        Debug.WriteLine("nodeItem_LostFocus")

        Try
            RemoveHandler CType(sender, TextBox).KeyUp, AddressOf nodeItem_KeyUp
            RemoveHandler CType(sender, TextBox).LostFocus, AddressOf nodeItem_LostFocus
            Call AfterEditNode()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< ヒストリー >>>>"
    Private Sub DeleteNode()

        Try
            With tvHistory

                Dim node As String = .SelectedItem.Tag
                Debug.WriteLine(node)

                Dim node0 As C1TreeViewItem = Nothing
                Dim node1 As C1TreeViewItem = Nothing

                Select Case node
                    Case "0"
                        Call DeleteHistoryNode(.SelectedItem.Header.ToString)
                        .Items.Remove(.SelectedItem)
                    Case "1"
                        node0 = .SelectedItem.ParentItem
                        Call DeleteHistoryNode(.SelectedItem.ParentItem.Header.ToString,
                                               .SelectedItem.Header.ToString)
                        .SelectedItem.ParentCollection.Remove(.SelectedItem)
                    Case "2"
                        node0 = .SelectedItem.ParentItem.ParentItem
                        node1 = .SelectedItem.ParentItem
                        Call DeleteHistoryNode(.SelectedItem.ParentItem.ParentItem.Header.ToString,
                                               .SelectedItem.ParentItem.Header.ToString,
                                               .SelectedItem.Header.ToString.Substring(0, 7))
                        .SelectedItem.ParentCollection.Remove(.SelectedItem)
                    Case Else
                        Debug.Assert(True, "未定義：tvHistory.SelectedItem.Tag")
                End Select

                If node1 IsNot Nothing Then
                    If 0 < node1.Items.Count Then
                    Else
                        node1.ParentCollection.Remove(node1)
                    End If
                End If
                If node0 IsNot Nothing Then
                    If 0 < node0.Items.Count Then
                    Else
                        node0.ParentCollection.Remove(node0)
                    End If
                End If
                If 0 < .Items.Count Then
                Else
                    .Items.Add(NODE_INITIAL)
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub AfterEditNode(Optional ByVal bCanceled As Boolean = False)

        Try
            With tvHistory

                Dim newItem As String = CType(.SelectedItem.Header, TextBox).Text.Trim
                Debug.WriteLine(newItem)
                .SelectedItem.Header = Nothing
                .SelectedItem.Header = pv_sBeforeEditNode
                If bCanceled Then
                    Exit Sub
                End If

                For Each item As C1TreeViewItem In .SelectedItem.ParentCollection
                    If item.Header.GetType = Type.GetType("System.String") Then
                        If item.Header.trim = newItem Then
                            MessageBox.Show(MSG_ERR_056, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Exit Sub
                        End If
                    End If
                Next

                If RenameHistoryNode(.SelectedItem.ParentItem.Header, pv_sBeforeEditNode, newItem) = "" Then
                    .SelectedItem.Header = newItem
                End If

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function InportHistory(ByVal sFilePath As String) As String

        Dim sErrMsg As String = ""
        Dim sErrCode As String = ""
        Dim typHistory As HISTORY

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            If Not System.IO.File.Exists(sFilePath) Then
                sErrMsg = MSG_ERR_002
                Exit Function
            End If

            Using srFile As Object = New System.IO.StreamReader(sFilePath, System.Text.Encoding.Default)

                Dim sLine As String = srFile.ReadLine()
                Dim nFileVersion As Integer = 0
                Select Case sLine.Length - sLine.Replace(",", "").Length
                    Case 7
                        nFileVersion = 1
                    Case 11
                        nFileVersion = 2
                    Case Else
                        sErrMsg = MSG_ERR_065
                        Exit Function
                End Select

                Dim nTestKey As Integer = 0
                Dim nTestID As Integer = 0
                Dim nPreTestID As Integer = -1

                Do
                    sLine = srFile.readline()
                    If sLine Is Nothing Then
                        Exit Do
                    End If

                    typHistory = GetHistoryData(sLine, nFileVersion)

                    With typHistory

                        If CTSettings.Instance.subjectNameSubCD = .sFileNo.Substring(IIf(7 < .sFileNo.Length, 5, 4), 1) Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "0000N") Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "1000N") Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "2000N") Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "3000N") Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "4000N") Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "5000N") Or
                           ((CTSettings.Instance.subjectNameSubCD = "K" Or CTSettings.Instance.subjectNameSubCD = "L") And .sFileNo.Substring(0, 5) = "6000N") Then

                            sErrCode = GetMaxTestRenban(nTestKey, sErrMsg)
                            If sErrCode <> "" Then
                                sErrMsg = sErrCode
                                Exit Do
                            End If
                            .nTestKey = nTestKey + 1

                            If nPreTestID <> .nTestID Then
                                sErrCode = GetMaxTestID(nTestID, sErrMsg)
                                If sErrCode <> "" Then
                                    sErrMsg = sErrCode
                                    Exit Do
                                End If
                                nPreTestID = .nTestID
                            End If
                            .nTestID = nTestID + 1

                            '不足している項目を補完する
                            Select Case .sFileNo.Substring(0, IIf(7 < .sFileNo.Length, 2, 1)).ToUpper()
                                Case "0" To "9"
                                    .sNendoCode = CType(1990 + (Asc(.sFileNo.Substring(0, 1).ToUpper()) - Asc("0")), String)
                                Case "A" To "I"
                                    .sNendoCode = CType(2000 + (Asc(.sFileNo.Substring(0, 1).ToUpper()) - Asc("A")), String)
                                Case "J" To "O" '2008年は'I'ではなく'J'を使用する（'I'は未使用）
                                    .sNendoCode = CType(2008 + (Asc(.sFileNo.Substring(0, 1).ToUpper()) - Asc("J")), String)
                                Case "P" To "W" '2013年は'O'ではなく'P'を使用する（'O'は未使用）
                                    .sNendoCode = CType(2013 + (Asc(.sFileNo.Substring(0, 1).ToUpper()) - Asc("P")), String)
                                Case "X" To "Z"
                                    .sNendoCode = CType(1987 + (Asc(.sFileNo.Substring(0, 1).ToUpper()) - Asc("X")), String)
                                Case Else
                                    If 7 < .sFileNo.Length Then
                                        '（'I'と'O'は未使用）
                                        .sNendoCode = CType(2021 + (Asc(.sFileNo.Substring(1, 1).ToUpper()) - Asc("B")), String)
                                    End If
                            End Select

                            sErrCode = AddTestLogIndex(typHistory, sErrMsg)
                            If sErrCode <> "" Then
                                Exit Do
                            End If

                        Else
                            sErrMsg = MSG_ERR_040
                        End If

                    End With

                Loop While True

                srFile.close()

            End Using

        Catch ex As Exception
            sErrMsg = Err.Number & ":" & Err.Description

        Finally
            Me.Cursor = Nothing
            InportHistory = sErrMsg
        End Try

    End Function

    Private Function GetHistoryData(ByVal sBuffer As String, ByVal nFileVersion As Integer) As HISTORY

        Dim typHistory As HISTORY = Nothing

        Try
            Dim nPos1 As Integer = 0
            Dim nPos2 As Integer = 0

            With typHistory

                'ここで取得したテストキーはデータベースにそのまま追加しない
                nPos2 = sBuffer.IndexOf(",", nPos1)
                .nTestKey = CType(sBuffer.Substring(nPos1, nPos2 - nPos1), Integer)
                nPos1 = nPos2 + 1

                'ここで取得したテストＩＤはデータベースにそのまま追加しない
                nPos2 = sBuffer.IndexOf(",", nPos1)
                .nTestID = CType(sBuffer.Substring(nPos1, nPos2 - nPos1), Integer)
                nPos1 = nPos2 + 1

                nPos2 = sBuffer.IndexOf(",", nPos1)
                .dtDate = CType(sBuffer.Substring(nPos1, nPos2 - nPos1), Date)
                nPos1 = nPos2 + 1

                nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                .sFileNo = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                nPos2 += 1
                nPos1 = nPos2 + 1

                nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                .sNyushiInfo = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                nPos2 += 1
                nPos1 = nPos2 + 1

                nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                .sMondai = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                nPos2 += 1
                nPos1 = nPos2 + 1

                If nFileVersion = 2 Then
                    nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                    .sMondaiThema = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                    nPos2 += 1
                    nPos1 = nPos2 + 1
                End If

                nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                .sFindItems = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                nPos2 += 1
                nPos1 = nPos2 + 1

                nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                .sTestMemo = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                nPos2 += 1
                nPos1 = nPos2 + 1

                Select Case nFileVersion
                    Case 1
                        .sSetName = .nTestID.ToString
                    Case 2
                        nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                        .sMondaiID = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                        nPos2 += 1
                        nPos1 = nPos2 + 1
                        nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                        .sSetName = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                        nPos2 += 1
                        nPos1 = nPos2 + 1
                        nPos2 = sBuffer.IndexOf("""", nPos1 + 1)
                        .sMondaiNo = sBuffer.Substring(nPos1 + 1, nPos2 - nPos1 - 1)
                        nPos2 += 1
                        nPos1 = nPos2 + 1
                End Select

            End With

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)

        Finally
            GetHistoryData = typHistory
        End Try

    End Function

    Private Function ExportHistory(ByVal sFilePath As String) As String

        Dim sErrMsg As String = ""
        Dim typHistory() As HISTORY = Nothing
        Dim sBuffer As String = ""

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sErrCode As String = GetHistoryAll(typHistory, sErrMsg)
            If sErrCode <> "" Then
                sErrMsg = sErrCode & ":" & sErrMsg
                Exit Function
            End If
            For nIndex As Integer = LBound(typHistory) To UBound(typHistory)
                sErrMsg = GetHistoryOtherInfo(typHistory(nIndex))
                If sErrMsg <> "" Then
                    ExportHistory = sErrCode & ":" & sErrMsg
                    Exit Function
                End If
            Next

            If System.IO.File.Exists(sFilePath) = True Then
                System.IO.File.Delete(sFilePath)
            End If

            Using fsFile As System.IO.FileStream = System.IO.File.OpenWrite(sFilePath)

                Using sw As System.IO.StreamWriter = New System.IO.StreamWriter(fsFile, System.Text.Encoding.Default)

                    sw.BaseStream.Seek(0, System.IO.SeekOrigin.End)
                    sw.WriteLine(HEADER_HISTORY)

                    For nIndex As Integer = LBound(typHistory) To UBound(typHistory)
                        With typHistory(nIndex)
                            sBuffer = .nTestKey.ToString & "," &
                                      .nTestID.ToString & "," &
                                      .dtDate.ToString(FORMAT_DATETIME) & "," &
                                      """" & .sFileNo & """," &
                                      """" & .sNyushiInfo & """," &
                                      """" & .sMondai & """," &
                                      """" & .sMondaiThema & """," &
                                      """" & .sFindItems & """," &
                                      """" & .sTestMemo.Trim & """," &
                                      """" & .sMondaiID & """," &
                                      """" & .sSetName & """," &
                                      """" & .sMondaiNo & """"
                        End With
                        sw.WriteLine(sBuffer)
                    Next

                    sw.Flush()
                    sw.Close()

                End Using

                fsFile.Close()

            End Using

        Catch ex As Exception
            sErrMsg = Err.Number & ":" & Err.Description

        Finally
            Me.Cursor = Nothing
            ExportHistory = sErrMsg
        End Try

    End Function

    Private Sub ViewHistory()

        Dim sErrMsg As String = ""
        Dim sErrCode As String
        Dim typHistory() As HISTORY = Nothing

        Try
            sErrCode = GetHistoryAll(typHistory, sErrMsg)
            If sErrCode <> "" Then
                MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                Exit Sub
            End If

            If 0 < typHistory.Length Then
                tvHistory.Items.Clear()
            Else
                Try
                    If tvHistory.Items(0) Is Nothing Then
                        tvHistory.Items.Add(NODE_INITIAL)
                    End If
                Catch ex As Exception
                    tvHistory.Items.Add(NODE_INITIAL)
                Finally
                End Try
                Exit Sub
            End If

            Dim sDatePrev As String = ""
            Dim sDateNow As String = ""
            Dim sTestKeyPrev As String = ""
            Dim sTestKeyNow As String = ""
            Dim nodeItem1 As C1TreeViewItem = Nothing
            Dim nodeItem2 As C1TreeViewItem = Nothing

            For nIndex As Integer = LBound(typHistory) To UBound(typHistory)

                sDateNow = Mid(typHistory(nIndex).dtDate.ToString(FORMAT_DATE), 1, 10)

                If sDatePrev <> sDateNow Then

                    nodeItem1 = New C1TreeViewItem()
                    nodeItem1.Tag = "0"
                    nodeItem1.Header = sDateNow
                    tvHistory.Items.Add(nodeItem1)

                    sDatePrev = sDateNow
                    sTestKeyPrev = ""

                End If

                sTestKeyNow = typHistory(nIndex).nTestID.ToString

                If sTestKeyPrev <> sTestKeyNow Then

                    nodeItem2 = New C1TreeViewItem()
                    nodeItem2.Tag = "1"

                    If Trim(typHistory(nIndex).sSetName) = "" Then  'テストキーで表示
                        nodeItem2.Header = sTestKeyNow
                    Else                                            '名称で表示
                        nodeItem2.Header = Trim(typHistory(nIndex).sSetName)
                    End If
                    nodeItem1.Items.Add(nodeItem2)

                    sTestKeyPrev = sTestKeyNow

                End If

                Dim nodeItem As C1TreeViewItem = New C1TreeViewItem()
                nodeItem.Tag = "2"
                nodeItem.Header = typHistory(nIndex).sNyushiInfo & NODE_SEPARATORCHAR &
                                  typHistory(nIndex).sMondai & NODE_SEPARATORCHAR &
                                  typHistory(nIndex).sFileNo & NODE_SEPARATORCHAR &
                                  typHistory(nIndex).sMondaiID
                nodeItem2.Items.Add(nodeItem)

            Next

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function GetHistoryAll(ByRef typHistory() As HISTORY, ByRef sErrMsg As String) As String

        Dim sErrCode As String = ""

        Try
            sErrMsg = ""

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                Dim sSQL As String = "SELECT * FROM TestLogIndex ORDER BY TestKey,TestID,Date"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    With dtSet.Tables(0)

                        ReDim typHistory(.Rows.Count - 1)

                        For nIndex As Integer = 0 To .Rows.Count - 1
                            typHistory(nIndex).nTestKey = .Rows(nIndex)("TestKey")
                            typHistory(nIndex).nTestID = .Rows(nIndex)("TestID")
                            typHistory(nIndex).dtDate = .Rows(nIndex)("Date")
                            typHistory(nIndex).sFileNo = .Rows(nIndex)("FileNo")
                            typHistory(nIndex).sMondaiID = .Rows(nIndex)("MondaiID")
                            typHistory(nIndex).sNendoCode = .Rows(nIndex)("NendoCode")
                            typHistory(nIndex).sNyushiInfo = .Rows(nIndex)("NyushiInfo")
                            typHistory(nIndex).sMondai = .Rows(nIndex)("Mondai")
                            typHistory(nIndex).sMondaiNo = .Rows(nIndex)("MondaiNo")
                            typHistory(nIndex).sFindItems = .Rows(nIndex)("FindItems")
                            typHistory(nIndex).sTestMemo = .Rows(nIndex)("TestMemo")
                            typHistory(nIndex).sSetName = .Rows(nIndex)("SetName")
                        Next

                    End With

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            sErrMsg = Err.Description
            sErrCode = Err.Number

        Finally
            GetHistoryAll = sErrCode
        End Try

    End Function

    Private Function DeleteHistoryNode(ByVal nodeDate As String, Optional ByVal sSetName As String = "", Optional ByVal sFileNo As String = "") As String

        Dim sErrCode As String = ""

        Try
            '削除SQL文を作成してレコードを取得する
            Dim sSQL As String = "DELETE FROM TestLogIndex" &
                                 " WHERE LEFT(Date,10) = '" & nodeDate & "'"
            If sSetName <> "" Then
                sSQL &= " AND SetName = '" & sSetName & "'"
            End If
            If sFileNo <> "" Then
                sSQL &= " AND FileNo = '" & sFileNo & "'"
            End If
            Debug.WriteLine(sSQL)

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成してユーザMDBへの接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            sErrCode = Err.Number
        Finally
            DeleteHistoryNode = sErrCode
        End Try

    End Function

    Private Function RenameHistoryNode(ByVal nodeDate As String, ByVal beforeItem As String, ByVal afterItem As String) As String

        Dim sErrCode As String = ""

        Try
            '更新SQL文を作成してレコードを取得する
            Dim sSQL As String = "UPDATE TestLogIndex" &
                                       " SET SetName = '" & Replace(afterItem, "'", "''", , , CompareMethod.Text) & "'" &
                                     " WHERE LEFT(Date,10) = '" & nodeDate & "'" &
                                       " AND SetName = '" & Replace(beforeItem, "'", "''", , , CompareMethod.Text) & "'"

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成してユーザMDBへの接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            sErrCode = Err.Number
        Finally
            RenameHistoryNode = sErrCode
        End Try

    End Function

    Private Sub CopyToWelFromHistory(Optional ByVal bItemOnly As Boolean = False)

        Try
            Dim bMultiMsg As Boolean = False
            Dim sDate As String = ""
            Dim sSetName As String = ""
            Dim sNode As String = ""
            Dim sErrMsg As String = ""
            Dim typHistory As HISTORY = Nothing
            Dim rowIndex() As Integer

            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim dtWel As DataTable = CType(fgWel.ItemsSource, DataView).Table.Copy

            Select Case tvHistory.SelectedItem.Tag

                Case "0"
                    If bItemOnly = True Then
                        Exit Select
                    End If

                    Dim nItemCount As Integer = 0
                    For Each node1 As C1TreeViewItem In tvHistory.SelectedItem.Items
                        For Each node2 As C1TreeViewItem In node1.Items
                            nItemCount += 1
                        Next
                    Next

                    sDate = tvHistory.SelectedItem.Header.ToString

                    For Each node1 As C1TreeViewItem In tvHistory.SelectedItem.Items

                        sSetName = node1.Header.ToString

                        For Each node2 As C1TreeViewItem In node1.Items

                            sNode = node2.Header.ToString
                            typHistory = GetHistoryFromNode(sNode, sDate, sSetName)
                            sErrMsg = GetHistoryOtherInfo(typHistory)
                            If sErrMsg <> "" Then
                                Me.Cursor = Nothing
                                MessageBox.Show(sErrMsg, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Sub
                            End If
                            If 0 < dtWel.Select(ITEM_MAPPING_S1 & " = '" & typHistory.sFileID & "' AND " &
                                                ITEM_MAPPING_S2 & " = '" & typHistory.sMondaiID & "'").Length Then
                                If 1 < nItemCount Then
                                    If bMultiMsg = True Then
                                    Else
                                        MessageBox.Show(MSG_ERR_042, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                        bMultiMsg = True
                                    End If
                                Else
                                    MessageBox.Show(MSG_ERR_009, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                End If
                            Else
                                Dim drWel As DataRow = dtWel.NewRow()
                                With drWel
                                    .Item(ITEM_BINDING_S0) = True
                                    .Item(ITEM_BINDING_0) = typHistory.sNyushiInfo
                                    .Item(ITEM_BINDING_1) = typHistory.sMondai
                                    .Item(ITEM_BINDING_2) = typHistory.sTestMemo
                                    .Item(ITEM_BINDING_3) = typHistory.sMondaiThema
                                    .Item(ITEM_BINDING_4) = typHistory.sBunrui
                                    '.Item(ITEM_BINDING_5) = typHistory.sBunrui(1)
                                    '.Item(ITEM_BINDING_6) = typHistory.sBunrui(2)
                                    '.Item(ITEM_BINDING_7) = typHistory.sBunrui(3)
                                    '.Item(ITEM_BINDING_8) = typHistory.sBunrui(4)
                                    .Item(ITEM_BINDING_S1) = typHistory.sFileID
                                    .Item(ITEM_BINDING_S2) = typHistory.sMondaiID
                                    .Item(ITEM_BINDING_S3) = typHistory.sDaimonNo
                                    .Item(ITEM_BINDING_S4) = typHistory.sNendoCode
                                    .Item(ITEM_BINDING_S5) = typHistory.sFindItems
                                    'ADD CT2024
                                    .Item(ITEM_BINDING_SA) = typHistory.nExist01
                                    .Item(ITEM_BINDING_SB) = typHistory.nExist02
                                    .Item(ITEM_BINDING_SC) = typHistory.nExist03
                                    .Item(ITEM_BINDING_SD) = typHistory.nExist04
                                    .Item(ITEM_BINDING_SE) = typHistory.nExist05
                                    .Item(ITEM_BINDING_SF) = typHistory.nExist06
                                    .Item(ITEM_BINDING_SG) = typHistory.nExist07
                                    .Item(ITEM_BINDING_SH) = typHistory.nExist08
                                    .Item(ITEM_BINDING_SI) = typHistory.nExist09
                                    .Item(ITEM_BINDING_SJ) = typHistory.nExist10
                                    .Item(ITEM_BINDING_SK) = typHistory.nExist11
                                    .Item(ITEM_BINDING_SL) = typHistory.nExist12
                                    .Item(ITEM_BINDING_SM) = typHistory.nExist13
                                    .Item(ITEM_BINDING_SN) = typHistory.nExist14
                                    'ADD CT2024
                                End With
                                dtWel.Rows.Add(drWel)
                            End If

                        Next

                    Next

                    fgWel.ItemsSource = dtWel.AsDataView
                    Call InitializeWelGrid(CTUserSettings.Instance.columnsOrderWel)

                Case "1"
                    If bItemOnly = True Then
                        Exit Select
                    End If

                    sDate = tvHistory.SelectedItem.ParentItem.Header.ToString
                    sSetName = tvHistory.SelectedItem.Header.ToString

                    For Each node2 As C1TreeViewItem In tvHistory.SelectedItem.Items

                        sNode = node2.Header.ToString
                        typHistory = GetHistoryFromNode(sNode, sDate, sSetName)
                        sErrMsg = GetHistoryOtherInfo(typHistory)
                        If sErrMsg <> "" Then
                            Me.Cursor = Nothing
                            MessageBox.Show(sErrMsg, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Exit Sub
                        End If
                        If 0 < dtWel.Select(ITEM_MAPPING_S1 & " = '" & typHistory.sFileID & "' AND " &
                                            ITEM_MAPPING_S2 & " = '" & typHistory.sMondaiID & "'").Length Then
                            If 1 < tvHistory.SelectedItem.Items.Count Then
                                If bMultiMsg = True Then
                                Else
                                    MessageBox.Show(MSG_ERR_042, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                    bMultiMsg = True
                                End If
                            Else
                                MessageBox.Show(MSG_ERR_009, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            End If
                        Else
                            Dim drWel As DataRow = dtWel.NewRow()
                            With drWel
                                .Item(ITEM_BINDING_S0) = True
                                .Item(ITEM_BINDING_0) = typHistory.sNyushiInfo
                                .Item(ITEM_BINDING_1) = typHistory.sMondai
                                .Item(ITEM_BINDING_2) = typHistory.sTestMemo
                                .Item(ITEM_BINDING_3) = typHistory.sMondaiThema
                                .Item(ITEM_BINDING_4) = typHistory.sBunrui
                                '.Item(ITEM_BINDING_5) = typHistory.sBunrui(1)
                                '.Item(ITEM_BINDING_6) = typHistory.sBunrui(2)
                                '.Item(ITEM_BINDING_7) = typHistory.sBunrui(3)
                                '.Item(ITEM_BINDING_8) = typHistory.sBunrui(4)
                                .Item(ITEM_BINDING_S1) = typHistory.sFileID
                                .Item(ITEM_BINDING_S2) = typHistory.sMondaiID
                                .Item(ITEM_BINDING_S3) = typHistory.sDaimonNo
                                .Item(ITEM_BINDING_S4) = typHistory.sNendoCode
                                .Item(ITEM_BINDING_S5) = typHistory.sFindItems
                                'ADD CT2024
                                .Item(ITEM_BINDING_SA) = typHistory.nExist01
                                .Item(ITEM_BINDING_SB) = typHistory.nExist02
                                .Item(ITEM_BINDING_SC) = typHistory.nExist03
                                .Item(ITEM_BINDING_SD) = typHistory.nExist04
                                .Item(ITEM_BINDING_SE) = typHistory.nExist05
                                .Item(ITEM_BINDING_SF) = typHistory.nExist06
                                .Item(ITEM_BINDING_SG) = typHistory.nExist07
                                .Item(ITEM_BINDING_SH) = typHistory.nExist08
                                .Item(ITEM_BINDING_SI) = typHistory.nExist09
                                .Item(ITEM_BINDING_SJ) = typHistory.nExist10
                                .Item(ITEM_BINDING_SK) = typHistory.nExist11
                                .Item(ITEM_BINDING_SL) = typHistory.nExist12
                                .Item(ITEM_BINDING_SM) = typHistory.nExist13
                                .Item(ITEM_BINDING_SN) = typHistory.nExist14
                                'ADD CT2024
                            End With
                            dtWel.Rows.Add(drWel)
                        End If

                    Next

                    fgWel.ItemsSource = dtWel.AsDataView
                    Call InitializeWelGrid(CTUserSettings.Instance.columnsOrderWel)

                Case "2"
                    sDate = tvHistory.SelectedItem.ParentItem.ParentItem.Header.ToString
                    sSetName = tvHistory.SelectedItem.ParentItem.Header.ToString
                    sNode = tvHistory.SelectedItem.Header.ToString
                    typHistory = GetHistoryFromNode(sNode, sDate, sSetName)
                    sErrMsg = GetHistoryOtherInfo(typHistory)
                    If sErrMsg <> "" Then
                        Me.Cursor = Nothing
                        MessageBox.Show(sErrMsg, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        Exit Sub
                    End If
                    If 0 < dtWel.Select(ITEM_MAPPING_S1 & " = '" & typHistory.sFileID & "' AND " &
                                        ITEM_MAPPING_S2 & " = '" & typHistory.sMondaiID & "'").Length Then
                        MessageBox.Show(MSG_ERR_009, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    Else
                        Dim drWel As DataRow = dtWel.NewRow()
                        With drWel
                            .Item(ITEM_BINDING_S0) = True
                            .Item(ITEM_BINDING_0) = typHistory.sNyushiInfo
                            .Item(ITEM_BINDING_1) = typHistory.sMondai
                            .Item(ITEM_BINDING_2) = typHistory.sTestMemo
                            .Item(ITEM_BINDING_3) = typHistory.sMondaiThema
                            .Item(ITEM_BINDING_4) = typHistory.sBunrui
                            '.Item(ITEM_BINDING_5) = typHistory.sBunrui(1)
                            '.Item(ITEM_BINDING_6) = typHistory.sBunrui(2)
                            '.Item(ITEM_BINDING_7) = typHistory.sBunrui(3)
                            '.Item(ITEM_BINDING_8) = typHistory.sBunrui(4)
                            .Item(ITEM_BINDING_S1) = typHistory.sFileID
                            .Item(ITEM_BINDING_S2) = typHistory.sMondaiID
                            .Item(ITEM_BINDING_S3) = typHistory.sDaimonNo
                            .Item(ITEM_BINDING_S4) = typHistory.sNendoCode
                            .Item(ITEM_BINDING_S5) = typHistory.sFindItems
                            'ADD CT2024
                            .Item(ITEM_BINDING_SA) = typHistory.nExist01
                            .Item(ITEM_BINDING_SB) = typHistory.nExist02
                            .Item(ITEM_BINDING_SC) = typHistory.nExist03
                            .Item(ITEM_BINDING_SD) = typHistory.nExist04
                            .Item(ITEM_BINDING_SE) = typHistory.nExist05
                            .Item(ITEM_BINDING_SF) = typHistory.nExist06
                            .Item(ITEM_BINDING_SG) = typHistory.nExist07
                            .Item(ITEM_BINDING_SH) = typHistory.nExist08
                            .Item(ITEM_BINDING_SI) = typHistory.nExist09
                            .Item(ITEM_BINDING_SJ) = typHistory.nExist10
                            .Item(ITEM_BINDING_SK) = typHistory.nExist11
                            .Item(ITEM_BINDING_SL) = typHistory.nExist12
                            .Item(ITEM_BINDING_SM) = typHistory.nExist13
                            .Item(ITEM_BINDING_SN) = typHistory.nExist14
                            'ADD CT2024
                        End With
                        dtWel.Rows.Add(drWel)
                        fgWel.ItemsSource = dtWel.AsDataView
                        Call InitializeWelGrid(CTUserSettings.Instance.columnsOrderWel)

                    End If

                Case Else
                    Debug.Assert(True, "未定義：tvHistory.SelectedItem.Tag")

            End Select

            Dim style As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                .Foreground = New SolidColorBrush(Color.FromRgb(&HF5, &HF5, &HF5)),
                .Background = New SolidColorBrush(Color.FromRgb(&H80, &H80, &H80))
            }

            With fgResult
                For n As Integer = 0 To .Rows.Count - 1
                    With .Rows(n)
                        If .Item(ITEM_BINDING_SJ) = False And CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Or
                           .Item(ITEM_BINDING_SK) = False And CTUserSettings.Instance.initDocApp.ToUpper <> "WORD" Then
                            .Item(ITEM_BINDING_S0) = False
                            .IsReadOnly = True
                            .CellStyle = style
                        End If
                    End With
                Next
            End With

            ReDim rowIndex(0)
            With fgWel
                For n As Integer = 0 To .Rows.Count - 1
                    Dim nRow As Integer = n
                    Dim query = From row In CType(fgResult.ItemsSource, DataView).Table.AsEnumerable()
                                Where row.Field(Of System.Int32)(ITEM_BINDING_S1) = .Rows(nRow).Item(ITEM_BINDING_S1)
                                Where row.Field(Of System.Int32)(ITEM_BINDING_S2) = .Rows(nRow).Item(ITEM_BINDING_S2)
                                Select row
                    'For Each row In query
                    '    row.SetField(ITEM_BINDING_S0, True)
                    'Next
                    If query.Count > 0 Then
                        ReDim Preserve rowIndex(rowIndex.GetUpperBound(0) + 1)
                        rowIndex(rowIndex.GetUpperBound(0)) = CType(fgResult.ItemsSource, DataView).Table.Rows.IndexOf(query.First())
                    End If
                Next
            End With

            fgResult.ItemsSource = CType(fgResult.ItemsSource, DataView).Table.AsDataView
            Call InitializeResultGrid(CTUserSettings.Instance.columnsOrderResult)

            For n As Integer = 1 To rowIndex.GetUpperBound(0)
                With fgResult.Rows(rowIndex(n))
                    .Item(ITEM_BINDING_S0) = True
                    .IsReadOnly = True
                    .CellStyle = style
                End With
            Next

        Catch ex As Exception
            If Err.Number = 91 Then 'まれに原因不明（ツリービューでノード外をダブルクリックした時）にコールされるので、そのエラーを回避
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            End If
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Function GetHistoryFromNode(ByVal sNode As String, ByVal sDate As String, ByVal sSetName As String) As HISTORY

        Dim typHistory As HISTORY = Nothing

        Try
            Dim sItem As String() = sNode.Split(NODE_SEPARATORCHAR)

            With typHistory
                .sNyushiInfo = sItem(0)
                .sMondai = sItem(1)
                .sFileNo = sItem(2)
                .sDaimonNo = sItem(2)
                .sMondaiID = sItem(3)
                .dtDate = CDate(sDate)
                .sSetName = sSetName
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            GetHistoryFromNode = typHistory
        End Try

    End Function

    Private Function GetHistoryOtherInfo(ByRef typHistory As HISTORY) As String

        Dim sErrMsg As String = ""

        Try
            'ReDim Preserve typHistory.sBunrui(4)
            With typHistory
                .sFileID = ""
                .sNendoCode = ""
                .sMondaiThema = ""
                .sBunrui = ""
                '.sBunrui(1) = ""
                '.sBunrui(2) = ""
                '.sBunrui(3) = ""
                '.sBunrui(4) = ""
                .sMondaiNo = ""
                .sFindItems = ""
                .sTestMemo = ""
            End With

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                Dim sSQL As String = "SELECT FileID" &
                                          ", NendoCode" &
                                          ", MondaiThema" &
                                          ", BunruiName"
                '", BunruiIndex.bunruiName" &
                '", BunruiIndex_1.bunruiName" &
                '", BunruiIndex_2.bunruiName" &
                '", BunruiIndex_3.bunruiName" &
                '", BunruiIndex_4.bunruiName"
                'ADD CT2024
                sSQL &= ", Exist01"
                sSQL &= ", Exist02"
                sSQL &= ", Exist03"
                sSQL &= ", Exist04"
                sSQL &= ", Exist05"
                sSQL &= ", Exist06"
                sSQL &= ", Exist07"
                sSQL &= ", Exist08"
                sSQL &= ", Exist09"
                sSQL &= ", Exist10"
                sSQL &= ", Exist11"
                sSQL &= ", Exist12"
                sSQL &= ", Exist13"
                sSQL &= ", Exist14"
                'ADD CT2024
                sSQL &= " FROM 検索結果表示用クエリ" &
                       " WHERE DaimonNo='" & typHistory.sFileNo & "'" &
                         " AND MondaiID=" & typHistory.sMondaiID

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    If 0 < dtSet.Tables(0).Rows.Count Then

                        With dtSet.Tables(0).Rows(0)

                            typHistory.sFileID = .Item(0).ToString
                            typHistory.sNendoCode = .Item(1).ToString
                            typHistory.sMondaiThema = .Item(2).ToString
                            typHistory.sBunrui = .Item(3).ToString
                            'typHistory.sBunrui(1) = .Item(4).ToString
                            'typHistory.sBunrui(2) = .Item(5).ToString
                            'typHistory.sBunrui(3) = .Item(6).ToString
                            'typHistory.sBunrui(4) = .Item(7).ToString

                            'ADD CT2024
                            typHistory.nExist01 = Val(.Item(4))
                            typHistory.nExist02 = Val(.Item(5))
                            typHistory.nExist03 = Val(.Item(6))
                            typHistory.nExist04 = Val(.Item(7))
                            typHistory.nExist05 = Val(.Item(8))
                            typHistory.nExist06 = Val(.Item(9))
                            typHistory.nExist07 = Val(.Item(10))
                            typHistory.nExist08 = Val(.Item(11))
                            typHistory.nExist09 = Val(.Item(12))
                            typHistory.nExist10 = Val(.Item(13))
                            typHistory.nExist11 = Val(.Item(14))
                            typHistory.nExist12 = Val(.Item(15))
                            typHistory.nExist13 = Val(.Item(16))
                            typHistory.nExist14 = Val(.Item(17))
                            'ADD CT2024

                        End With

                    End If

                End Using

                '選択SQL文を作成してレコードを取得する
                sSQL = "SELECT MondaiNo" &
                             ",FindItems" &
                             ",TestMemo" &
                        " FROM TestLogIndex" &
                       " WHERE LEFT(Date,10)='" & typHistory.dtDate.ToString(FORMAT_DATE) & "'" &
                         " AND SetName='" & typHistory.sSetName & "'" &
                         " AND FileNo='" & typHistory.sFileNo & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    If 0 < dtSet.Tables(0).Rows.Count Then

                        With dtSet.Tables(0).Rows(0)

                            typHistory.sMondaiNo = .Item(0).ToString
                            typHistory.sFindItems = .Item(1).ToString
                            typHistory.sTestMemo = .Item(2).ToString

                        End With

                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            sErrMsg = Err.Number & ":" & Err.Description

        Finally
            GetHistoryOtherInfo = sErrMsg
        End Try

    End Function
#End Region

#Region "<<<< 検索結果 イベント処理 >>>>"
    Private nDraggingColumnResult As Integer = -1
    Private Sub fgResult_DraggedColumn(sender As Object, e As CellRangeEventArgs) Handles fgResult.DraggedColumn

        Try
            Debug.WriteLine("fgResult.DraggedColumn:[" & e.Column.ToString & "]")
            If (nDraggingColumnResult < 0) OrElse (e.Column = nDraggingColumnResult) Then
                Exit Sub
            End If
            With CType(CType(sender, C1FlexGrid).ItemsSource, DataView).Table.Columns
                Dim c As DataColumn = .Item(nDraggingColumnResult)
                c.SetOrdinal(e.Column)
            End With
            With CTUserSettings.Instance
                Debug.WriteLine("fgResult.DraggedColumn:[" & .columnsOrderResult & "]")
                Dim s1 As String = .columnsOrderResult.Substring((nDraggingColumnResult - 1), 1)
                Dim s2 As String = .columnsOrderResult.Remove((nDraggingColumnResult - 1), 1)
                .columnsOrderResult = s2.Insert(e.Column - 1, s1)
                Debug.WriteLine("fgResult.DraggedColumn:[" & .columnsOrderResult & "]")
            End With
            nDraggingColumnResult = -1
            Call RecordColumnsOrderResult()
            MenuEResetColumnsResult.IsEnabled = (CTUserSettings.Instance.columnsOrderResult <> COLUMNS_ORDER_RESULT)

            Dim style As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                .Foreground = New SolidColorBrush(Color.FromRgb(&HF5, &HF5, &HF5)),
                .Background = New SolidColorBrush(Color.FromRgb(&H80, &H80, &H80))
            }

            With fgResult
                For n As Integer = 0 To .Rows.Count - 1
                    With .Rows(n)
                        If .Item(ITEM_BINDING_SJ) = False And CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Or
                                       .Item(ITEM_BINDING_SK) = False And CTUserSettings.Instance.initDocApp.ToUpper <> "WORD" Then
                            .Item(ITEM_BINDING_S0) = False
                            .IsReadOnly = True
                            .CellStyle = style
                        End If
                    End With
                Next
            End With

            Dim dtResult As DataTable = CType(fgResult.ItemsSource, DataView).Table.Copy
            Dim rowIndex() As Integer
            ReDim rowIndex(0)
            With fgWel
                For n As Integer = 0 To .Rows.Count - 1
                    Dim nRow As Integer = n
                    Dim query = From row In dtResult.AsEnumerable()
                                Where row.Field(Of System.Int32)(ITEM_BINDING_S1) = .Rows(nRow).Item(ITEM_BINDING_S1)
                                Where row.Field(Of System.Int32)(ITEM_BINDING_S2) = .Rows(nRow).Item(ITEM_BINDING_S2)
                                Select row
                    'For Each row In query
                    '    row.SetField(ITEM_BINDING_S0, True)
                    'Next
                    If query.Count > 0 Then
                        ReDim Preserve rowIndex(rowIndex.GetUpperBound(0) + 1)
                        rowIndex(rowIndex.GetUpperBound(0)) = dtResult.Rows.IndexOf(query.First())
                    End If
                Next
            End With

            For n As Integer = 1 To rowIndex.GetUpperBound(0)
                With fgResult.Rows(rowIndex(n))
                    .Item(ITEM_BINDING_S0) = True
                    .IsReadOnly = True
                    .CellStyle = style
                End With
            Next

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_DraggingColumn(sender As Object, e As CellRangeEventArgs) Handles fgResult.DraggingColumn

        Try
            Debug.WriteLine("fgResult.DraggingColumn:[" & e.Column.ToString & "]")
            nDraggingColumnResult = e.Column

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_GotFocus(sender As Object, e As RoutedEventArgs) Handles fgResult.GotFocus

        Call EnableResultGrid()

    End Sub

    Private Sub fgResult_SelectionChanged(sender As Object, e As CellRangeEventArgs) Handles fgResult.SelectionChanged

        Try
            Dim fg As C1FlexGrid = TryCast(sender, C1FlexGrid)

            Debug.WriteLine("fgResult.SelectionChanged : " & e.Row.ToString & " (" & fg.SelectedItems.Count.ToString & ")")

            txtRecCount.Text = e.Row + 1 'カレント行の行番号を表示する
            Call EnableResultGrid()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub


    Private Sub fgResult_DoubleClick(sender As Object, e As MouseButtonEventArgs) Handles fgResult.DoubleClick

        Try
            If (sender Is Nothing) Then
                Exit Sub
            End If

            Dim fg As C1FlexGrid = TryCast(sender, C1FlexGrid)

            If fg.Rows.Count < 1 Then
                Exit Sub
            End If

            Dim pos As HitTestInfo = fg.HitTest(e)

            If pos.CellType <> CellType.RowHeader Then
                Exit Sub
            End If

            If Not CopyToWelFromResult(pos.Row) Then
                MessageBox.Show(MSG_ERR_009, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_PreviewMouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs) Handles fgResult.PreviewMouseLeftButtonDown

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            Dim pos As HitTestInfo = TryCast(sender, C1FlexGrid).HitTest(e)

            If pos.CellType <> CellType.Cell Then
                Exit Sub
            End If

            pv_pointDropDownInitial = Me.PointToScreen(e.GetPosition(Me))

            fgWel.AllowDrop = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_PreviewMouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs) Handles fgResult.PreviewMouseLeftButtonUp

        Try
            If (sender Is Nothing) Or (e.OriginalSource Is Nothing) Then
                Exit Sub
            End If

            pv_pointDropDownInitial = New Point()

            fgWel.AllowDrop = False

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_PreviewMouseMove(sender As Object, e As MouseEventArgs) Handles fgResult.PreviewMouseMove

        Try
            If (sender Is Nothing) Or (pv_pointDropDownInitial.Equals(New Point())) Or (e.LeftButton = MouseButtonState.Released) Then
                Exit Sub
            End If

            Dim currentPos As Point = Me.PointToScreen(e.GetPosition(Me))

            If (pv_pointDropDownInitial - currentPos).Length < 10 Then
                Exit Sub
            End If

            With TryCast(sender, C1FlexGrid)

                .AllowDrop = True

                pv_sDragDropSource = STR_DDRESULT
                pv_objDragDropData = .Rows.Selected

                DragDrop.DoDragDrop(sender, .Name, DragDropEffects.Copy)

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_QueryContinueDrag(sender As Object, e As QueryContinueDragEventArgs) Handles fgResult.QueryContinueDrag

        Try
            If (e.KeyStates And DragDropKeyStates.LeftMouseButton) = DragDropKeyStates.None Then

                e.Action = DragAction.Cancel

                pv_pointDropDownInitial = New Point()

                TryCast(sender, C1FlexGrid).AllowDrop = False

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_PreviewMouseRightButtonDown(sender As Object, e As MouseButtonEventArgs) Handles fgResult.PreviewMouseRightButtonDown

        Try
            Call EnableResultGrid()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_SortedColumn(sender As Object, e As CellRangeEventArgs) Handles fgResult.SortedColumn

        Try
            Dim style As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                .Foreground = New SolidColorBrush(Color.FromRgb(&HF5, &HF5, &HF5)),
                .Background = New SolidColorBrush(Color.FromRgb(&H80, &H80, &H80))
            }

            With fgResult
                For n As Integer = 0 To .Rows.Count - 1
                    With .Rows(n)
                        If .Item(ITEM_BINDING_SJ) = False And CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Or
                           .Item(ITEM_BINDING_SK) = False And CTUserSettings.Instance.initDocApp.ToUpper <> "WORD" Then
                            .Item(ITEM_BINDING_S0) = False
                            .IsReadOnly = True
                            .CellStyle = style
                        End If
                    End With
                Next
            End With

            Dim rowIndex() As Integer
            ReDim rowIndex(0)
            With fgWel
                For n As Integer = 0 To .Rows.Count - 1
                    Dim nRow As Integer = n
                    Dim query = From row In fgResult.Rows.AsEnumerable()
                                Where row.Item(ITEM_BINDING_S1) = .Rows(nRow).Item(ITEM_BINDING_S1)
                                Where row.Item(ITEM_BINDING_S2) = .Rows(nRow).Item(ITEM_BINDING_S2)
                                Select row
                    'For Each row In query
                    '    row.SetField(ITEM_BINDING_S0, True)
                    'Next
                    If query.Count > 0 Then
                        ReDim Preserve rowIndex(rowIndex.GetUpperBound(0) + 1)
                        rowIndex(rowIndex.GetUpperBound(0)) = fgResult.Rows.IndexOf(query.First())
                    End If
                Next
            End With

            For n As Integer = 1 To rowIndex.GetUpperBound(0)
                With fgResult.Rows(rowIndex(n))
                    .Item(ITEM_BINDING_S0) = True
                    .IsReadOnly = True
                    .CellStyle = style
                End With
            Next

            Call ShowCurrentPreview(CType(sender, C1FlexGrid), (1 < CType(sender, C1FlexGrid).SelectedItems.Count))

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_PrepareCellForEdit(sender As Object, e As C1.WPF.FlexGrid.CellEditEventArgs) Handles fgResult.PrepareCellForEdit

        If e.CellType = C1.WPF.FlexGrid.CellType.Cell AndAlso e.Column = 0 Then
            Dim cb = CType(CType(e.Editor, Border).Child, CheckBox)
            AddHandler cb.Checked, AddressOf fgResult_checkBoxCheckChanged
            AddHandler cb.Unchecked, AddressOf fgResult_checkBoxUncheckChanged
        End If

    End Sub

    Private Sub fgResult_checkBoxCheckChanged(ByVal sender As Object, ByVal e As RoutedEventArgs)

        btnPutTray.IsEnabled = True

    End Sub

    Private Sub fgResult_checkBoxUncheckChanged(ByVal sender As Object, ByVal e As RoutedEventArgs)

        With fgResult
            For n As Integer = 0 To .Rows.Count - 1
                If .Rows(n).Item(ITEM_BINDING_S0) Then
                    btnPutTray.IsEnabled = True
                    Exit Sub
                End If
            Next
        End With
        btnPutTray.IsEnabled = False

    End Sub

    Private Sub btnRecFirst_Click(sender As Object, e As RoutedEventArgs) Handles btnRecFirst.Click

        Try
            With fgResult
                .Select(0, .Selection.Column, True)
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnRecPrev_Click(sender As Object, e As RoutedEventArgs) Handles btnRecPrev.Click

        Try
            With fgResult
                If 0 < .SelectedIndex Then
                    .Select(.SelectedIndex - 1, .Selection.Column, True)
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnRecNext_Click(sender As Object, e As RoutedEventArgs) Handles btnRecNext.Click

        Try
            With fgResult
                If .SelectedIndex < .Rows.Count - 1 Then
                    .Select(.SelectedIndex + 1, .Selection.Column, True)
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnRecLast_Click(sender As Object, e As RoutedEventArgs) Handles btnRecLast.Click

        Try
            With fgResult
                .Select(.Rows.Count - 1, .Selection.Column, True)
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnAllChecked_Click(sender As Object, e As RoutedEventArgs) Handles btnAllChecked.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Call AllRowsCheckControl(fgResult, True)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnAllUnChecked_Click(sender As Object, e As RoutedEventArgs) Handles btnAllUnChecked.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Call AllRowsCheckControl(fgResult, False)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnPutTray_Click(sender As Object, e As RoutedEventArgs) Handles btnPutTray.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Call CopyToWel()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnExpResult_Click(sender As Object, e As RoutedEventArgs) Handles btnExpResult.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Call MenuTResultExp_PerformClick()
            Call EnableResultGrid()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgResult_ContextMenuOpening(sender As Object, e As ContextMenuEventArgs) Handles fgResult.ContextMenuOpening

        Try
            With fgResult
                ContextMenuResult_TrayIn.IsEnabled = Not .Rows(.SelectedIndex).IsReadOnly
                ContextMenuResult_CheckOn.IsEnabled = Not .Rows(.SelectedIndex).IsReadOnly
                ContextMenuResult_CheckOff.IsEnabled = Not .Rows(.SelectedIndex).IsReadOnly
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_TrayIn_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_TrayIn.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            Dim row As Integer = fgResult.SelectedIndex
            Call CopyToWelFromResult(row)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_CheckOn_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_CheckOn.Click

        Try
            With fgResult
                .Item(.SelectedIndex, ITEM_BINDING_S0) = True
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_CheckOff_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_CheckOff.Click

        Try
            With fgResult
                .Item(.SelectedIndex, ITEM_BINDING_S0) = False
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_Mondai_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_Mondai.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenDocFile(fgResult, False)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_Kaitou_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_Kaitou.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenDocFile(fgResult, True)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_PDF_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_PDF.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenFilePDF(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_TXT_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_TXT.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenFileTXT(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_WpAppAll_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_WpAppAll.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenWpFileZenmon(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_WpApp_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_WpApp.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenWpFileTanmon(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_WpAppAns_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_WpAppAns.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenWpFileAns(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_WpAppExp_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_WpAppExp.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenWpFileExp(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_Info_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_Info.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgResult.Rows.Count Then
                Call OpenInfo(fgResult)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_AllCheckOn_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_AllCheckOn.Click

        Try
            Call AllRowsCheckControl(fgResult, True, True)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuResult_AllCheckOff_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuResult_AllCheckOff.Click

        Try
            Call AllRowsCheckControl(fgResult, False, True)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< 検索結果 >>>>"
    Private Sub InitializeResultGrid(Optional ByVal sColumnsOrder As String = COLUMNS_ORDER_RESULT)

        Try
            'マッピング名の並び順を定義する
            Dim mappingName As New Dictionary(Of String, String)
            With mappingName

                .Add(COLUMNS_ORDER_RESULT.Substring(0, 1), ITEM_MAPPING_0)
                .Add(COLUMNS_ORDER_RESULT.Substring(1, 1), ITEM_MAPPING_1)
                .Add(COLUMNS_ORDER_RESULT.Substring(2, 1), ITEM_MAPPING_2)
                .Add(COLUMNS_ORDER_RESULT.Substring(3, 1), ITEM_MAPPING_3)
                .Add(COLUMNS_ORDER_RESULT.Substring(4, 1), ITEM_MAPPING_4)
                '.Add(COLUMNS_ORDER_RESULT.Substring(5, 1), ITEM_MAPPING_5)
                '.Add(COLUMNS_ORDER_RESULT.Substring(6, 1), ITEM_MAPPING_6)
                '.Add(COLUMNS_ORDER_RESULT.Substring(7, 1), ITEM_MAPPING_7)
                '.Add(COLUMNS_ORDER_RESULT.Substring(8, 1), ITEM_MAPPING_8)

                pb_sMappingNameResult = New String() {
                    ITEM_MAPPING_S0,
                    .Item(sColumnsOrder.Substring(0, 1)),
                    .Item(sColumnsOrder.Substring(1, 1)),
                    .Item(sColumnsOrder.Substring(2, 1)),
                    .Item(sColumnsOrder.Substring(3, 1)),
                    .Item(sColumnsOrder.Substring(4, 1)),
                    ITEM_MAPPING_S1,
                    ITEM_MAPPING_S2,
                    ITEM_MAPPING_S3,
                    ITEM_MAPPING_S4,
                    ITEM_MAPPING_S5,
                    ITEM_MAPPING_SA,
                    ITEM_MAPPING_SB,
                    ITEM_MAPPING_SC,
                    ITEM_MAPPING_SD,
                    ITEM_MAPPING_SE,
                    ITEM_MAPPING_SF,
                    ITEM_MAPPING_SG,
                    ITEM_MAPPING_SH,
                    ITEM_MAPPING_SI,
                    ITEM_MAPPING_SJ,
                    ITEM_MAPPING_SK,
                    ITEM_MAPPING_SL,
                    ITEM_MAPPING_SM,
                    ITEM_MAPPING_SN,
                    ITEM_MAPPING_SO
                }

            End With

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

                pb_sBindingNameResult = New String() {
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
                    ITEM_BINDING_S5,
                    ITEM_BINDING_SA,
                    ITEM_BINDING_SB,
                    ITEM_BINDING_SC,
                    ITEM_BINDING_SD,
                    ITEM_BINDING_SE,
                    ITEM_BINDING_SF,
                    ITEM_BINDING_SG,
                    ITEM_BINDING_SH,
                    ITEM_BINDING_SI,
                    ITEM_BINDING_SJ,
                    ITEM_BINDING_SK,
                    ITEM_BINDING_SL,
                    ITEM_BINDING_SM,
                    ITEM_BINDING_SN,
                    ITEM_BINDING_SO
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
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0)
                }

            End With

            For n As Integer = LBound(pb_sMappingNameResult) To UBound(pb_sMappingNameResult)
                With fgResult.Columns
                    .Item(n).Header = pb_sMappingNameResult(n)
                    .Item(n).ColumnName = pb_sBindingNameResult(n)
                    .Item(n).Width = glColumnWidth(n)
                    .Item(n).DataType = GetType([String])
                    If .Item(n).Header.Substring(0, 2) = "非_" Then
                        .Item(n).Format = "#"
                        .Item(n).Visible = False
                        .Item(n).AllowDragging = False
                    End If
                End With
            Next

            '[チェック]列の調整
            With fgResult.Columns(ITEM_BINDING_S0)
                .DataType = GetType([Boolean])
                .HeaderHorizontalAlignment = HorizontalAlignment.Center
                .HorizontalAlignment = HorizontalAlignment.Center
                .AllowDragging = False
                .AllowResizing = False
                fgResult.Columns.Frozen = .Index + 1 '固定列に設定
            End With

            With fgResult
                .SelectionMode = SelectionMode.ListBox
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

    Private Function EnableResultGrid() As Boolean

        EnableResultGrid = False

        Try
            If pv_nActiveGrid <> 0 Then
                pv_nActiveGrid = 0
                With fgResult
                    Using .CollectionView.DeferRefresh
                        .SelectionForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                        .SelectionBackground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HC0))
                        .CursorForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                        .CursorBackground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HC0))
                    End Using
                End With
                With fgWel
                    Using .CollectionView.DeferRefresh
                        .SelectionForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                        .SelectionBackground = New SolidColorBrush(Color.FromRgb(&H80, &H80, &HF7))
                        .CursorForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                        .CursorBackground = New SolidColorBrush(Color.FromRgb(&H80, &H80, &HF7))
                    End Using
                End With
                EnableResultGrid = True
            End If
            Call ShowCurrentPreview(fgResult, (1 < fgResult.SelectedItems.Count))

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Sub ShowRecCount()

        Try
            lblMaxRecCount.Content = "/ " & fgResult.Rows.Count.ToString

        Catch ex As Exception
            lblMaxRecCount.Content = "/ 0"
        End Try

    End Sub

    Private Sub AllRowsCheckControl(ByVal fg As C1FlexGrid, ByVal bFlg As Boolean, Optional ByVal bOnlySelectedRows As Boolean = False)

        Try
            Me.Focus()
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            With fg
                Using .CollectionView.DeferRefresh
                    For Each r As BoundRow In IIf(bOnlySelectedRows, .Rows.Selected, .Rows)
                        If r.IsReadOnly = False Then
                            r(ITEM_BINDING_S0) = bFlg
                        End If
                    Next
                End Using
            End With

            With fgResult
                For n As Integer = 0 To .Rows.Count - 1
                    If .Rows(n).Item(ITEM_BINDING_S0) Then
                        If .Rows(n).IsReadOnly = False Then
                            btnPutTray.IsEnabled = True
                            Exit Sub
                        End If
                    End If
                Next
            End With
            btnPutTray.IsEnabled = False

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Sub CopyToWel()

        Dim nCount As Integer = 0
        Dim bAlertDone As Boolean = False

        Try
            Me.Focus()
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            '↓LINQを使ってシンプルにできそう
            For Each r As BoundRow In fgResult.Rows
                If CType(r.Item(ITEM_BINDING_S0), Boolean) = True And
                   r.IsReadOnly = False Then
                    nCount += 1
                End If
            Next
            '↑LINQを使ってシンプルにできそう
            For Each r As BoundRow In fgResult.Rows
                If CType(r.Item(ITEM_BINDING_S0), Boolean) = True And
                   r.IsReadOnly = False Then
                    If CopyToWelFromResult(r.Index) = False Then
                        If 1 < nCount Then
                            If bAlertDone Then
                            Else
                                Me.Cursor = Nothing
                                MessageBox.Show(MSG_ERR_042, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Me.Cursor = Cursors.Wait
                                Call DoEvents()
                                bAlertDone = True
                            End If
                        Else
                            Me.Cursor = Nothing
                            MessageBox.Show(MSG_ERR_009, MSGTTL_MSG, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                            Me.Cursor = Cursors.Wait
                            Call DoEvents()
                        End If
                    End If
                End If
            Next

            With fgResult
                For n As Integer = 0 To .Rows.Count - 1
                    If .Rows(n).Item(ITEM_BINDING_S0) Then
                        If .Rows(n).IsReadOnly = False Then
                            btnPutTray.IsEnabled = True
                            Exit Sub
                        End If
                    End If
                Next
            End With
            btnPutTray.IsEnabled = False

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub

    Private Function CopyToWelFromResult(ByVal nRow As Integer) As Boolean

        CopyToWelFromResult = False

        Try
            Me.Focus()
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim drResult As DataRow = CType(fgResult.ItemsSource, DataView).Item(nRow).Row
            Dim dtWel As DataTable = CType(fgWel.ItemsSource, DataView).Table.Copy
            Dim expression As String = ITEM_BINDING_S1 & " = '" & drResult.Item(ITEM_BINDING_S1).ToString & "' AND " &
                                       ITEM_BINDING_S2 & " = '" & drResult.Item(ITEM_BINDING_S2).ToString & "'"

            Do
                If 0 < fgWel.Rows.Count Then
                    If 0 < dtWel.Select(expression).Length Then
                        Debug.WriteLine("既存 [" & expression & "]")
                        Exit Do
                    End If
                End If

                Debug.WriteLine("追加 [" & expression & "]")
                Dim drWel As DataRow = dtWel.NewRow()
                With drWel
                    .Item(ITEM_BINDING_S0) = True
                    .Item(ITEM_BINDING_0) = drResult.Item(ITEM_BINDING_0)
                    .Item(ITEM_BINDING_1) = drResult.Item(ITEM_BINDING_1)
                    .Item(ITEM_BINDING_2) = drResult.Item(ITEM_BINDING_2)
                    .Item(ITEM_BINDING_3) = drResult.Item(ITEM_BINDING_3)
                    .Item(ITEM_BINDING_4) = drResult.Item(ITEM_BINDING_4)
                    '.Item(ITEM_BINDING_5) = drResult.Item(ITEM_BINDING_5)
                    '.Item(ITEM_BINDING_6) = drResult.Item(ITEM_BINDING_6)
                    '.Item(ITEM_BINDING_7) = drResult.Item(ITEM_BINDING_7)
                    '.Item(ITEM_BINDING_8) = drResult.Item(ITEM_BINDING_8)
                    .Item(ITEM_BINDING_S1) = drResult.Item(ITEM_BINDING_S1)
                    .Item(ITEM_BINDING_S2) = drResult.Item(ITEM_BINDING_S2)
                    .Item(ITEM_BINDING_S3) = drResult.Item(ITEM_BINDING_S3)
                    .Item(ITEM_BINDING_S4) = drResult.Item(ITEM_BINDING_S4)
                    .Item(ITEM_BINDING_S5) = IIf(Trim(pv_sNowJK) = "", " ", pv_sNowJK) '検索条件
                    .Item(ITEM_BINDING_SA) = drResult.Item(ITEM_BINDING_SA)
                    .Item(ITEM_BINDING_SB) = drResult.Item(ITEM_BINDING_SB)
                    .Item(ITEM_BINDING_SC) = drResult.Item(ITEM_BINDING_SC)
                    .Item(ITEM_BINDING_SD) = drResult.Item(ITEM_BINDING_SD)
                    .Item(ITEM_BINDING_SE) = drResult.Item(ITEM_BINDING_SE)
                    .Item(ITEM_BINDING_SF) = drResult.Item(ITEM_BINDING_SF)
                    .Item(ITEM_BINDING_SG) = drResult.Item(ITEM_BINDING_SG)
                    .Item(ITEM_BINDING_SH) = drResult.Item(ITEM_BINDING_SH)
                    .Item(ITEM_BINDING_SI) = drResult.Item(ITEM_BINDING_SI)
                    .Item(ITEM_BINDING_SJ) = drResult.Item(ITEM_BINDING_SJ)
                    .Item(ITEM_BINDING_SK) = drResult.Item(ITEM_BINDING_SK)
                    .Item(ITEM_BINDING_SL) = drResult.Item(ITEM_BINDING_SL)
                    .Item(ITEM_BINDING_SM) = drResult.Item(ITEM_BINDING_SM)
                    .Item(ITEM_BINDING_SN) = drResult.Item(ITEM_BINDING_SN)
                End With
                dtWel.Rows.Add(drWel)
                fgWel.ItemsSource = dtWel.AsDataView
                Call InitializeWelGrid(CTUserSettings.Instance.columnsOrderWel)

                Dim style As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                    .Foreground = New SolidColorBrush(Color.FromRgb(&HF5, &HF5, &HF5)),
                    .Background = New SolidColorBrush(Color.FromRgb(&H80, &H80, &H80))
                }
                With fgResult.Rows(nRow)
                    .Item(ITEM_BINDING_S0) = True
                    .IsReadOnly = True
                    .CellStyle = style
                End With

                CopyToWelFromResult = True

            Loop While False

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Function

    Public Function ExportResult(ByVal sFilePath As String) As String

        Dim sErrMsg As String = ""
        Dim sBuffer As String = ""

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            If System.IO.File.Exists(sFilePath) = True Then
                System.IO.File.Delete(sFilePath)
            End If

            Using fsFile As System.IO.FileStream = System.IO.File.OpenWrite(sFilePath)

                Using sw As System.IO.StreamWriter = New System.IO.StreamWriter(fsFile, System.Text.Encoding.Default)

                    sw.BaseStream.Seek(0, System.IO.SeekOrigin.End)

                    sBuffer = """" & ITEM_BINDING_0 & """," &
                              """" & ITEM_BINDING_1 & """," &
                              """" & ITEM_BINDING_2 & """," &
                              """" & ITEM_BINDING_3 & """," &
                              """" & ITEM_BINDING_4 & """"
                    '"""" & ITEM_BINDING_5 & """," &
                    '"""" & ITEM_BINDING_6 & """," &
                    '"""" & ITEM_BINDING_7 & """," &
                    '"""" & ITEM_BINDING_8 & """"
                    sw.WriteLine(sBuffer)

                    With fgResult

                        Using .CollectionView.DeferRefresh

                            For Each r As BoundRow In .Rows
                                sBuffer = """" & r(ITEM_BINDING_0) & """," &
                                          """" & r(ITEM_BINDING_1) & """," &
                                          """" & r(ITEM_BINDING_2) & """," &
                                          """" & r(ITEM_BINDING_3) & """," &
                                          """" & r(ITEM_BINDING_4) & """"
                                '"""" & r(ITEM_BINDING_5) & """," &
                                '"""" & r(ITEM_BINDING_6) & """," &
                                '"""" & r(ITEM_BINDING_7) & """," &
                                '"""" & r(ITEM_BINDING_8) & """"
                                sw.WriteLine(sBuffer)
                            Next

                        End Using

                    End With

                    sw.Flush()
                    sw.Close()

                End Using

                fsFile.Close()

            End Using

        Catch ex As Exception
            sErrMsg = Err.Number & ":" & Err.Description

        Finally
            Me.Cursor = Nothing
            ExportResult = sErrMsg
        End Try

    End Function

#End Region

#Region "<<<< テストトレイ イベント処理 >>>>"
    Private nDraggingColumnWel As Integer = -1
    Private Sub fgWel_DraggedColumn(sender As Object, e As CellRangeEventArgs) Handles fgWel.DraggedColumn

        Try
            Debug.WriteLine("fgWel.DraggedColumn:[" & e.Column.ToString & "]")
            If (nDraggingColumnWel < 0) OrElse (e.Column = nDraggingColumnWel) Then
                Exit Sub
            End If
            With CType(CType(sender, C1FlexGrid).ItemsSource, DataView).Table.Columns
                Dim c As DataColumn = .Item(nDraggingColumnWel)
                c.SetOrdinal(e.Column)
            End With
            With CTUserSettings.Instance
                Debug.WriteLine("fgWel.DraggedColumn:[" & .columnsOrderWel & "]")
                Dim s1 As String = .columnsOrderWel.Substring((nDraggingColumnWel - 1), 1)
                Dim s2 As String = .columnsOrderWel.Remove((nDraggingColumnWel - 1), 1)
                .columnsOrderWel = s2.Insert(e.Column - 1, s1)
                Debug.WriteLine("fgWel.DraggedColumn:[" & .columnsOrderWel & "]")
            End With
            nDraggingColumnWel = -1
            Call RecordColumnsOrderWel()
            MenuEResetColumnsWel.IsEnabled = (CTUserSettings.Instance.columnsOrderWel <> COLUMNS_ORDER_WEL)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgWel_DraggingColumn(sender As Object, e As CellRangeEventArgs) Handles fgWel.DraggingColumn

        Try
            Debug.WriteLine("fgWel.DraggingColumn:[" & e.Column.ToString & "]")
            nDraggingColumnWel = e.Column

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgWel_GotFocus(sender As Object, e As RoutedEventArgs) Handles fgWel.GotFocus

        Call EnableWelGrid()

    End Sub

    Private Sub fgWel_SelectionChanged(sender As Object, e As CellRangeEventArgs) Handles fgWel.SelectionChanged

        Try
            Dim fg As C1FlexGrid = TryCast(sender, C1FlexGrid)

            Debug.WriteLine("fgWel.SelectionChanged : " & e.Row.ToString & " (" & fg.SelectedItems.Count.ToString & ")")

            Call EnableWelGrid()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub fgWel_PreviewDrop(sender As Object, e As DragEventArgs) Handles fgWel.PreviewDrop

        If (sender Is Nothing) Then
            Exit Sub
        End If

        Try
            Select Case pv_sDragDropSource

                Case STR_DDRESULT
                    For Each r In pv_objDragDropData

                        With TryCast(r, C1.WPF.FlexGrid.BoundRow)

                            Debug.WriteLine(.Index & "行の処理 ---- START ----")
                            If CtCommonSettings.Instance.dataDir.Trim = "" Then
                                MessageBox.Show(MSG_ERR_038, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Continue For
                            Else
                                If Not CopyToWelFromResult(.Index) Then
                                    MessageBox.Show(MSG_ERR_009, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                End If
                            End If
                            Debug.WriteLine(.Index & "行の処理 ---- START ----")

                        End With

                    Next

                Case STR_DDHISTORY
                    With TryCast(pv_objDragDropData, C1TreeViewItem)

                        Debug.WriteLine("処理 ---- START ----")
                        Call CopyToWelFromHistory()
                        Debug.WriteLine("処理 ---- START ----")

                    End With

            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            pv_sDragDropSource = String.Empty
            pv_objDragDropData = Nothing
        End Try

    End Sub

    Private Sub fgWel_PreviewMouseRightButtonDown(sender As Object, e As MouseButtonEventArgs) Handles fgWel.PreviewMouseRightButtonDown

        Try
            Call EnableWelGrid()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnUp_Click(sender As Object, e As RoutedEventArgs) Handles btnUp.Click

        Try
            Me.Focus()
            With fgWel
                If 0 < .SelectedIndex Then
                    Call PlaySoundFile(SOUND_SEARCH)
                    Dim r As Integer = .SelectedIndex
                    Dim dt As DataTable = CType(.ItemsSource, DataView).Table.Copy
                    Dim rowSrc() As Object = dt.Rows(r).ItemArray
                    Dim rowDst() As Object = dt.Rows(r - 1).ItemArray
                    dt.Rows(r).ItemArray = rowDst
                    dt.Rows(r - 1).ItemArray = rowSrc
                    .ItemsSource = dt.AsDataView
                    Call InitializeWelGrid()
                    .Select(r - 1, .Selection.Column, True)
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnDown_Click(sender As Object, e As RoutedEventArgs) Handles btnDown.Click

        Try
            Me.Focus()
            With fgWel
                If -1 < .SelectedIndex Then
                    If .SelectedIndex < .Rows.Count - 1 Then
                        Call PlaySoundFile(SOUND_SEARCH)
                        Dim r As Integer = .SelectedIndex
                        Dim dt As DataTable = CType(.ItemsSource, DataView).Table.Copy
                        Dim rowSrc() As Object = dt.Rows(r).ItemArray
                        Dim rowDst() As Object = dt.Rows(r + 1).ItemArray
                        dt.Rows(r).ItemArray = rowDst
                        dt.Rows(r + 1).ItemArray = rowSrc
                        .ItemsSource = dt.AsDataView
                        Call InitializeWelGrid()
                        .Select(r + 1, .Selection.Column, True)
                    End If
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnPrintTest_Click(sender As Object, e As RoutedEventArgs) Handles btnPrintTest.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)
            Call OpenMakeTest()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnClearAll_Click(sender As Object, e As RoutedEventArgs) Handles btnClearAll.Click

        Try
            Me.Focus()
            With fgWel
                If 0 < .Rows.Count Then
                    If CTUserSettings.Instance.showDialogTrayClear Then
                        Dim alert As New AlertTrayClearWindow
                        alert.Owner = Me
                        alert.ShowDialog()
                        If alert.IsDontCare Then
                            CTUserSettings.Instance.showDialogTrayClear = False
                            'CTUserSettings.SaveToXmlFile()
                            Call SetRegValue("ShowDialogTrayClear", CTUserSettings.Instance.showDialogTrayClear.ToString)
                        End If
                        If Not alert.IsClearYes Then
                            Exit Sub
                        End If
                    End If
                    Call ResetWelGrid()
                    Call InitializeWelGrid(CTUserSettings.Instance.columnsOrderWel)

                    With fgResult
                        Dim styleEven As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                            .Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &H0)),
                            .Background = pv_brushBackgroundEven
                        }
                        Dim styleOdd As C1.WPF.FlexGrid.CellStyle = New C1.WPF.FlexGrid.CellStyle With {
                            .Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &H0)),
                            .Background = pv_brushBackgroundOdd
                        }
                        For n As Integer = 0 To .Rows.Count - 1
                            With .Rows(n)
                                If .IsReadOnly = True Then
                                    .Item(ITEM_BINDING_S0) = False
                                    .IsReadOnly = False
                                    .CellStyle = IIf(n Mod 2 = 0, styleEven, styleOdd)
                                End If
                            End With
                        Next
                        Do
                            For n As Integer = 0 To .Rows.Count - 1
                                If .Rows(n).Item(ITEM_BINDING_S0) Then
                                    btnPutTray.IsEnabled = True
                                    Exit Do
                                End If
                            Next
                            btnPutTray.IsEnabled = False
                        Loop While False
                    End With

                    Call PlaySoundFile(SOUND_SEARCH)
                    Call EnableResultGrid()
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_TrayOut_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_TrayOut.Click

        Try
            'Call PlaySoundFile(SOUND_CLICK)

            'If 0 < fgWel.Rows.Count Then
            'End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_PDF_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_PDF.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenFilePDF(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_TXT_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_TXT.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenFileTXT(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_WpAppAll_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_WpAppAll.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenWpFileZenmon(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_WpApp_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_WpApp.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenWpFileTanmon(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_WpAppAns_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_WpAppAns.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenWpFileAns(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_WpAppExp_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_WpAppExp.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenWpFileExp(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_Info_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_Info.Click

        Try
            Call PlaySoundFile(SOUND_CLICK)

            If 0 < fgWel.Rows.Count Then
                Call OpenInfo(fgWel)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_AllCheckOn_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_AllCheckOn.Click

        Try
            Call AllRowsCheckControl(fgWel, True, True)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ContextMenuWel_AllCheckOff_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuWel_AllCheckOff.Click

        Try
            Call AllRowsCheckControl(fgWel, False, True)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< テストトレイ >>>>"
    Private Sub OpenMakeTest()

        Try
            Me.Focus()

            If 0 = fgWel.Rows.Count() Then
                MessageBox.Show(MSG_ERR_012, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            End If
            Dim row = fgWel.Rows.Cast(Of DataRow)
            Dim nChecked As Integer = 0
            For Each r As BoundRow In fgWel.Rows
                If CType(r.Item(ITEM_BINDING_S0), Boolean) = True Then
                    nChecked += 1
                End If
            Next
            If 0 = nChecked Then
                MessageBox.Show(MSG_ERR_013, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            ElseIf 100 <= nChecked Then
                MessageBox.Show(MSG_ERR_014, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                Exit Sub
            ElseIf 20 < nChecked Then
                Dim alert As New AlertMakeTestWindow
                alert.Owner = Me
                alert.ShowDialog()
                If alert.IsMakeTest Then
                Else
                    Exit Sub
                End If
            End If

            Dim fm As New MakeTestWizWindow(fgResult, fgWel)
            fm.Owner = Me
            fm.ShowDialog()

            Call ViewHistory()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ResetWelGrid()

        Try
            Dim dtWel As DataTable = New DataTable

            'バインディング名の並び順を定義する
            Dim bindingName As New Dictionary(Of String, String)
            With bindingName

                .Add(COLUMNS_ORDER_WEL.Substring(0, 1), ITEM_BINDING_0)
                .Add(COLUMNS_ORDER_WEL.Substring(1, 1), ITEM_BINDING_1)
                .Add(COLUMNS_ORDER_WEL.Substring(2, 1), ITEM_BINDING_2)
                .Add(COLUMNS_ORDER_WEL.Substring(3, 1), ITEM_BINDING_3)
                .Add(COLUMNS_ORDER_WEL.Substring(4, 1), ITEM_BINDING_4)
                '.Add(COLUMNS_ORDER_WEL.Substring(5, 1), ITEM_BINDING_5)
                '.Add(COLUMNS_ORDER_WEL.Substring(6, 1), ITEM_BINDING_6)
                '.Add(COLUMNS_ORDER_WEL.Substring(7, 1), ITEM_BINDING_7)
                '.Add(COLUMNS_ORDER_WEL.Substring(8, 1), ITEM_BINDING_8)

                dtWel.Columns.Add(ITEM_BINDING_S0, GetType([String]))
                dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(0, 1)), GetType([String]))
                dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(1, 1)), GetType([String]))
                dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(2, 1)), GetType([String]))
                dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(3, 1)), GetType([String]))
                dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(4, 1)), GetType([String]))
                'dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(5, 1)), GetType([String]))
                'dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(6, 1)), GetType([String]))
                'dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(7, 1)), GetType([String]))
                'dtWel.Columns.Add(.Item(CTUserSettings.Instance.columnsOrderWel.Substring(8, 1)), GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_S1, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_S2, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_S3, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_S4, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_S5, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SA, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SB, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SC, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SD, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SE, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SF, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SG, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SH, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SI, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SJ, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SK, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SL, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SM, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SN, GetType([String]))
                dtWel.Columns.Add(ITEM_BINDING_SO, GetType([String]))

            End With

            fgWel.ItemsSource = dtWel.AsDataView

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub InitializeWelGrid(Optional ByVal sColumnsOrder As String = COLUMNS_ORDER_WEL)

        Try
            'マッピング名の並び順を定義する
            Dim mappingName As New Dictionary(Of String, String)
            With mappingName

                .Add(COLUMNS_ORDER_WEL.Substring(0, 1), ITEM_MAPPING_0)
                .Add(COLUMNS_ORDER_WEL.Substring(1, 1), ITEM_MAPPING_1)
                .Add(COLUMNS_ORDER_WEL.Substring(2, 1), ITEM_MAPPING_2)
                .Add(COLUMNS_ORDER_WEL.Substring(3, 1), ITEM_MAPPING_3)
                .Add(COLUMNS_ORDER_WEL.Substring(4, 1), ITEM_MAPPING_4)
                '.Add(COLUMNS_ORDER_WEL.Substring(5, 1), ITEM_MAPPING_5)
                '.Add(COLUMNS_ORDER_WEL.Substring(6, 1), ITEM_MAPPING_6)
                '.Add(COLUMNS_ORDER_WEL.Substring(7, 1), ITEM_MAPPING_7)
                '.Add(COLUMNS_ORDER_WEL.Substring(8, 1), ITEM_MAPPING_8)

                pb_sMappingNameWel = New String() {
                    ITEM_MAPPING_S0,
                    .Item(sColumnsOrder.Substring(0, 1)),
                    .Item(sColumnsOrder.Substring(1, 1)),
                    .Item(sColumnsOrder.Substring(2, 1)),
                    .Item(sColumnsOrder.Substring(3, 1)),
                    .Item(sColumnsOrder.Substring(4, 1)),
                    ITEM_MAPPING_S1,
                    ITEM_MAPPING_S2,
                    ITEM_MAPPING_S3,
                    ITEM_MAPPING_S4,
                    ITEM_MAPPING_S5,
                    ITEM_MAPPING_SA,
                    ITEM_MAPPING_SB,
                    ITEM_MAPPING_SC,
                    ITEM_MAPPING_SD,
                    ITEM_MAPPING_SE,
                    ITEM_MAPPING_SF,
                    ITEM_MAPPING_SG,
                    ITEM_MAPPING_SH,
                    ITEM_MAPPING_SI,
                    ITEM_MAPPING_SJ,
                    ITEM_MAPPING_SK,
                    ITEM_MAPPING_SL,
                    ITEM_MAPPING_SM,
                    ITEM_MAPPING_SN,
                    ITEM_MAPPING_SO
                }

            End With

            'バインディング名の並び順を定義する
            Dim bindingName As New Dictionary(Of String, String)
            With bindingName

                .Add(COLUMNS_ORDER_WEL.Substring(0, 1), ITEM_BINDING_0)
                .Add(COLUMNS_ORDER_WEL.Substring(1, 1), ITEM_BINDING_1)
                .Add(COLUMNS_ORDER_WEL.Substring(2, 1), ITEM_BINDING_2)
                .Add(COLUMNS_ORDER_WEL.Substring(3, 1), ITEM_BINDING_3)
                .Add(COLUMNS_ORDER_WEL.Substring(4, 1), ITEM_BINDING_4)
                '.Add(COLUMNS_ORDER_WEL.Substring(5, 1), ITEM_BINDING_5)
                '.Add(COLUMNS_ORDER_WEL.Substring(6, 1), ITEM_BINDING_6)
                '.Add(COLUMNS_ORDER_WEL.Substring(7, 1), ITEM_BINDING_7)
                '.Add(COLUMNS_ORDER_WEL.Substring(8, 1), ITEM_BINDING_8)

                pb_sBindingNameWel = New String() {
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
                    ITEM_BINDING_S5,
                    ITEM_BINDING_SA,
                    ITEM_BINDING_SB,
                    ITEM_BINDING_SC,
                    ITEM_BINDING_SD,
                    ITEM_BINDING_SE,
                    ITEM_BINDING_SF,
                    ITEM_BINDING_SG,
                    ITEM_BINDING_SH,
                    ITEM_BINDING_SI,
                    ITEM_BINDING_SJ,
                    ITEM_BINDING_SK,
                    ITEM_BINDING_SL,
                    ITEM_BINDING_SM,
                    ITEM_BINDING_SN,
                    ITEM_BINDING_SO
                }

            End With

            '列の幅を定義する
            Dim glColumnWidth As GridLength()
            Dim columnWidth As New Dictionary(Of String, GridLength)
            With columnWidth

                .Add(COLUMNS_ORDER_WEL.Substring(0, 1), New GridLength(200))
                .Add(COLUMNS_ORDER_WEL.Substring(1, 1), New GridLength(120))
                .Add(COLUMNS_ORDER_WEL.Substring(2, 1), New GridLength(100))
                .Add(COLUMNS_ORDER_WEL.Substring(3, 1), New GridLength(120))
                .Add(COLUMNS_ORDER_WEL.Substring(4, 1), New GridLength(450))
                '.Add(COLUMNS_ORDER_WEL.Substring(5, 1), New GridLength(100))
                '.Add(COLUMNS_ORDER_WEL.Substring(6, 1), New GridLength(100))
                '.Add(COLUMNS_ORDER_WEL.Substring(7, 1), New GridLength(100))
                '.Add(COLUMNS_ORDER_WEL.Substring(8, 1), New GridLength(100))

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
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0),
                    New GridLength(0)
                }

            End With

            For n As Integer = LBound(pb_sMappingNameWel) To UBound(pb_sMappingNameWel)
                With fgWel.Columns
                    .Item(n).Header = pb_sMappingNameWel(n)
                    .Item(n).ColumnName = pb_sBindingNameWel(n)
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
            With fgWel.Columns(ITEM_BINDING_S0)
                .DataType = GetType([Boolean])
                .HeaderHorizontalAlignment = HorizontalAlignment.Center
                .HorizontalAlignment = HorizontalAlignment.Center
                .AllowDragging = False
                .AllowResizing = False
                fgWel.Columns.Frozen = .Index + 1 '固定列に設定
            End With

            With fgWel
                .SelectionMode = SelectionMode.ListBox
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

    Private Function EnableWelGrid() As Boolean

        EnableWelGrid = False

        Try
            If pv_nActiveGrid <> 1 Then
                pv_nActiveGrid = 1
                With fgResult
                    .SelectionForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                    .SelectionBackground = New SolidColorBrush(Color.FromRgb(&H80, &H80, &HF7))
                    .CursorForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                    .CursorBackground = New SolidColorBrush(Color.FromRgb(&H80, &H80, &HF7))
                End With
                With fgWel
                    .SelectionForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                    .SelectionBackground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HC0))
                    .CursorForeground = New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &HFF))
                    .CursorBackground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HC0))
                End With
                EnableWelGrid = True
            End If
            Call ShowCurrentPreview(fgWel, (1 < fgWel.SelectedItems.Count))

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function
#End Region

#Region "<<<< プレビューエリア イベント処理 >>>>"
    Private Sub btnTextSizeS_Click(sender As Object, e As RoutedEventArgs) Handles btnTextSizeS.Click

        btnTextSizeS.Content = "1"
        btnTextSizeM.Content = ""
        btnTextSizeL.Content = ""
        rtxtKaniHyouji.FontSize = pv_dTextSizeS
        CTUserSettings.Instance.textSize = 0
        Call SetRegValue("TextSize", CTUserSettings.Instance.textSize)

    End Sub

    Private Sub btnTextSizeM_Click(sender As Object, e As RoutedEventArgs) Handles btnTextSizeM.Click

        btnTextSizeS.Content = ""
        btnTextSizeM.Content = "1"
        btnTextSizeL.Content = ""
        rtxtKaniHyouji.FontSize = pv_dTextSizeM
        CTUserSettings.Instance.textSize = 1
        Call SetRegValue("TextSize", CTUserSettings.Instance.textSize)

    End Sub

    Private Sub btnTextSizeL_Click(sender As Object, e As RoutedEventArgs) Handles btnTextSizeL.Click

        btnTextSizeS.Content = ""
        btnTextSizeM.Content = ""
        btnTextSizeL.Content = "1"
        rtxtKaniHyouji.FontSize = pv_dTextSizeL
        CTUserSettings.Instance.textSize = 2
        Call SetRegValue("TextSize", CTUserSettings.Instance.textSize)

    End Sub

    Private Sub AreaPrev_SizeChanged(sender As Object, e As SizeChangedEventArgs) Handles AreaPrev.SizeChanged

        If AreaPrevWidth.MinWidth = 0 Then
            AreaPrevWidth.Width = New GridLength(0)
        Else
            If CTUserSettings.Instance.areaPreviewWidth <> AreaPrevWidth.Width.Value Then
                CTUserSettings.Instance.areaPreviewWidth = AreaPrevWidth.Width.Value
                'TODO:プレビューエリアの幅を記録する必要がある場合、ここで記録する
                'Call RecordAreaPreviewWidth()
            End If
        End If

    End Sub

    Private Sub btnAreaPrevSplitter_Click(sender As Object, e As RoutedEventArgs) Handles btnAreaPrevSplitter.Click

        MenuEPreviewArea.IsChecked = Not MenuEPreviewArea.IsChecked
        Call MenuEPreviewArea_PerformClick()

    End Sub

    Private Sub btnDispInfo_Click(sender As Object, e As RoutedEventArgs) Handles btnDispInfo.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenInfo(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenInfo(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnDispWpExp_Click(sender As Object, e As RoutedEventArgs) Handles btnDispWpExp.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenWpFileExp(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenWpFileExp(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try


    End Sub

    Private Sub btnDispWpAppAns_Click(sender As Object, e As RoutedEventArgs) Handles btnDispWpAppAns.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenWpFileAns(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenWpFileAns(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnDispWpApp_Click(sender As Object, e As RoutedEventArgs) Handles btnDispWpApp.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenWpFileTanmon(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenWpFileTanmon(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnDispWpAppAll_Click(sender As Object, e As RoutedEventArgs) Handles btnDispWpAppAll.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenWpFileZenmon(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenWpFileZenmon(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnDispText_Click(sender As Object, e As RoutedEventArgs) Handles btnDispText.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenFileTXT(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenFileTXT(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnDispPDF_Click(sender As Object, e As RoutedEventArgs) Handles btnDispPDF.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenFilePDF(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenFilePDF(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnListenSound_Click(sender As Object, e As RoutedEventArgs) Handles btnListenSound.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Select Case pv_nActiveGrid
                Case 0
                    If fgResult.Rows.Count > 0 Then
                        Call OpenFileSound(fgResult)
                    End If
                Case 1
                    If fgWel.Rows.Count > 0 Then
                        Call OpenFileSound(fgWel)
                    End If
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnSizeKaniHyouji_Click(sender As Object, e As RoutedEventArgs) Handles btnSizeKaniHyouji.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            Call MenuEMaxMin_PerformClick()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnLockKaniHyouji_Click(sender As Object, e As RoutedEventArgs) Handles btnLockKaniHyouji.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            With btnLockKaniHyouji
                If rtxtKaniHyouji.IsReadOnly Then
                    .Content = "1"
                    .ToolTip = TIPS_BTNUNLOCK
                    rtxtKaniHyouji.Background = New SolidColorBrush(Colors.LightYellow)
                Else
                    .Content = ""
                    .ToolTip = TIPS_BTNLOCK
                    If 0 < CTUserSettings.Instance.darkMode Then
                        rtxtKaniHyouji.Background = New SolidColorBrush(Colors.Silver)
                    Else
                        rtxtKaniHyouji.Background = New SolidColorBrush(Colors.White)
                    End If
                End If
            End With

            rtxtKaniHyouji.IsReadOnly = Not rtxtKaniHyouji.IsReadOnly

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnLockBikou_Click(sender As Object, e As RoutedEventArgs) Handles btnLockBikou.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            With btnLockBikou
                If txtBikou.IsReadOnly Then
                    .Content = "1"
                    .ToolTip = TIPS_BTNUNLOCK
                    txtBikou.Background = New SolidColorBrush(Colors.LightYellow)
                Else
                    .Content = ""
                    .ToolTip = TIPS_BTNLOCK
                    If 0 < CTUserSettings.Instance.darkMode Then
                        txtBikou.Background = New SolidColorBrush(Colors.Silver)
                    Else
                        txtBikou.Background = New SolidColorBrush(Colors.White)
                    End If
                End If
            End With

            txtBikou.IsReadOnly = Not txtBikou.IsReadOnly

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnLockMemo_Click(sender As Object, e As RoutedEventArgs) Handles btnLockMemo.Click

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_CLICK)

            With btnLockMemo
                If txtMemo.IsReadOnly Then
                    .Content = "1"
                    .ToolTip = TIPS_BTNUNLOCK
                    txtMemo.Background = New SolidColorBrush(Colors.LightYellow)
                Else
                    .Content = ""
                    .ToolTip = TIPS_BTNLOCK
                    If 0 < CTUserSettings.Instance.darkMode Then
                        txtMemo.Background = New SolidColorBrush(Colors.Silver)
                    Else
                        txtMemo.Background = New SolidColorBrush(Colors.White)
                    End If
                End If
            End With

            txtMemo.IsReadOnly = Not txtMemo.IsReadOnly

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub txtBikou_LostFocus(sender As Object, e As RoutedEventArgs) Handles txtBikou.LostFocus

        Call UpdateBikou()

    End Sub

    Private Sub txtMemo_LostFocus(sender As Object, e As RoutedEventArgs) Handles txtMemo.LostFocus

        Call UpdateMemo()

    End Sub

    Private Sub rtxtKaniHyouji_LostFocus(sender As Object, e As RoutedEventArgs) Handles rtxtKaniHyouji.LostFocus

        If Not pv_bClosingForm Then
            Call UpdateKaniHyouji()
        End If

    End Sub

    Private Sub rtxtKaniHyouji_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)

        MenuEMaxMin.IsChecked = Not MenuEMaxMin.IsChecked
        Call MenuEMaxMin_PerformClick()

    End Sub

    Private Sub rtxtKaniHyouji_ContextMenuOpening(sender As Object, e As ContextMenuEventArgs) Handles rtxtKaniHyouji.ContextMenuOpening

        With rtxtKaniHyouji
            ContextMenuKaniHyouji_Undo.IsEnabled = (Not .IsReadOnly) And (.DocumentHistory.CanUndo)
            ContextMenuKaniHyouji_Cut.IsEnabled = (Not .IsReadOnly) And (0 < .SelectionLength)
            ContextMenuKaniHyouji_Copy.IsEnabled = (0 < .SelectionLength)
            ContextMenuKaniHyouji_Paste.IsEnabled = (Not .IsReadOnly) And (System.Windows.Clipboard.ContainsData(DataFormats.Text))
            ContextMenuKaniHyouji_Delete.IsEnabled = (Not .IsReadOnly) And (0 < .SelectionLength)
            ContextMenuKaniHyouji_SelectAll.IsEnabled = (.SelectionLength < .Text.Length)
        End With

    End Sub

    Private Sub ContextMenuKaniHyouji_Undo_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuKaniHyouji_Undo.Click

        With rtxtKaniHyouji
            If Not .IsReadOnly Then
                .DocumentHistory.Undo()
            End If
        End With

    End Sub

    Private Sub ContextMenuKaniHyouji_Cut_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuKaniHyouji_Cut.Click

        With rtxtKaniHyouji
            If Not .IsReadOnly Then
                .ClipboardCut()
            End If
        End With

    End Sub

    Private Sub ContextMenuKaniHyouji_Copy_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuKaniHyouji_Copy.Click

        rtxtKaniHyouji.ClipboardCopy()

    End Sub

    Private Sub ContextMenuKaniHyouji_Paste_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuKaniHyouji_Paste.Click

        With rtxtKaniHyouji
            If Not .IsReadOnly Then
                .ClipboardPaste()
            End If
        End With

    End Sub

    Private Sub ContextMenuKaniHyouji_Delete_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuKaniHyouji_Delete.Click

        rtxtKaniHyouji.SelectedText = String.Empty

    End Sub

    Private Sub ContextMenuKaniHyouji_SelectAll_Click(sender As Object, e As RoutedEventArgs) Handles ContextMenuKaniHyouji_SelectAll.Click

        rtxtKaniHyouji.SelectAll()

    End Sub
#End Region

#Region "<<<< プレビューエリア >>>>"
    Private Sub ClearPreview()

        txtPreTitle.Text = ""
        txtFileNo.Text = ""
        txtSetsumon.Text = ""
        txtMondaiNaiyou.Text = ""
        rtxtKaniHyouji.Text = ""
        Call KaniHyouji_SetKeyword()
        'txtBunrui1.Text = ""
        'txtBunrui2.Text = ""
        'txtBunrui3.Text = ""
        'txtBunrui4.Text = ""
        'txtBunrui5.Text = ""
        rtxtBunrui.Text = ""
        txtBikou.Text = ""
        txtMemo.Text = ""

    End Sub

    Private Sub ShowPreview(ByVal sFileID As String, ByVal sMondaiID As String, ByVal sDaimonNo As String, Optional ByVal bShowKaniHyouji As Boolean = True)

        Dim sSQL As String

        Try
            Call ClearPreview()

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                sSQL = "SELECT NyushiInfo"
                sSQL &= ",Mondai"
                sSQL &= ",MondaiThema"
                sSQL &= ",ExamText"
                sSQL &= ",BunruiName"
                sSQL &= ",BunruiCode"
                'sSQL &= ",BunruiIndex.BunruiName"
                'sSQL &= ",BunruiIndex_1.BunruiName"
                'sSQL &= ",BunruiIndex_2.BunruiName"
                'sSQL &= ",BunruiIndex_3.BunruiName"
                'sSQL &= ",BunruiIndex_4.BunruiName"
                sSQL &= ",MainMemo"
                sSQL &= ",ExtraMemo"
                sSQL &= " FROM preView"
                sSQL &= " WHERE FileID=" & sFileID
                sSQL &= " AND MondaiID=" & sMondaiID
                sSQL &= " AND DaimonNo='" & sDaimonNo & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    If 0 < dtSet.Tables(0).Rows.Count Then

                        With dtSet.Tables(0).Rows(0)

                            txtPreTitle.Text = .Item(0) & ""        'タイトル（入試情報）
                            txtFileNo.Text = sDaimonNo              'FileNo
                            txtSetsumon.Text = .Item(1) & ""        '設問番号
                            txtMondaiNaiyou.Text = .Item(2) & ""    '単元・内容
                            rtxtBunrui.Text = Trim(.Item(4) & "")   '分類
                            txtBunruiCode.Text = Trim(.Item(5) & "") '分類コード
                            'txtBunrui1.Text = .Item(4) & ""         '分類１
                            'txtBunrui2.Text = .Item(5) & ""         '分類２
                            'txtBunrui3.Text = .Item(6) & ""         '分類３
                            'txtBunrui4.Text = .Item(7) & ""         '分類４
                            'txtBunrui5.Text = .Item(8) & ""         '分類５
                            '& IIf(Trim(.Item(5) & "") <> "", " / ", "") & .Item(5) _
                            '& IIf(Trim(.Item(6) & "") <> "", " / ", "") & .Item(6) _
                            '& IIf(Trim(.Item(7) & "") <> "", " / ", "") & .Item(7) _
                            '& IIf(Trim(.Item(8) & "") <> "", " / ", "") & .Item(8)
                            txtMemo.Text = Trim(.Item(6) & "")      'メモ
                            txtBikou.Text = .Item(7) & ""          '備考

                            '分類キーワードの表示
                            Call Bunrui_ShowKeyword()

                            '分類のハイライト
                            Call Bunrui_HilightKeyword()

                            '問題内容簡易表示
                            Dim sText As String = Trim(.Item(3) & "")
                            If sText = "" Then
                                Call KaniHyouji_SetKeyword()
                            End If
                            If sText <> "" And bShowKaniHyouji Then
                                With rtxtKaniHyouji
                                    .Text = sText
                                    .ScrollIntoView(.Document.ContentStart)
                                End With
                                Call KaniHyouji_HilightKeyword()
                            Else
                                With rtxtKaniHyouji
                                    .Text = ""
                                    .ScrollIntoView(.Document.ContentStart)
                                End With
                                Call KaniHyouji_SetKeyword()
                            End If

                        End With

                    Else
                        '該当データがない。
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ShowCurrentPreview(ByVal fgGrid As C1FlexGrid, Optional ByVal bMultiSelect As Boolean = False)

        'for DEBUG
        Debug.WriteLine("ShowCurrentPreview(" & fgGrid.Name.ToString & ", " & bMultiSelect.ToString & ")【START】")

        Try
            If bMultiSelect Then

                '-------- 複数行が選択されている場合、プレビューは無効 --------
                Call DisabledPreview(fgGrid)
                Exit Sub

            Else

                '-------- 単一行が選択されている場合、プレビューは有効 --------
                rtxtKaniHyouji.IsReadOnly = (btnLockKaniHyouji.ToolTip = TIPS_BTNLOCK)  '問題簡易表示
                btnTextSizeS.IsEnabled = True
                btnTextSizeM.IsEnabled = True
                btnTextSizeL.IsEnabled = True
                btnLockKaniHyouji.IsEnabled = True
                btnSizeKaniHyouji.IsEnabled = True
                txtBikou.IsEnabled = True                                               '備考
                btnLockBikou.IsEnabled = True
                txtMemo.IsEnabled = True                                                'メモ
                btnLockMemo.IsEnabled = True

                'MenuEOpenSound.IsEnabled = True
                MenuEEditPDF.IsEnabled = True                                           'メニュー
                MenuEEditText.IsEnabled = True
                MenuEEditDoc.IsEnabled = True
                MenuEEditDocTan.IsEnabled = True
                MenuEEditAns.IsEnabled = True
                MenuEEditExp.IsEnabled = True
                MenuEEditInfo.IsEnabled = True

                If fgGrid Is fgResult Then                                              'グリッドのコンテクストメニュー

                    ContextMenuResult_TrayIn.Visibility = Visibility.Visible
                    ContextMenuResult_CheckOn.Visibility = Visibility.Visible
                    ContextMenuResult_CheckOff.Visibility = Visibility.Visible
                    ContextMenuResult_Separator.Visibility = Visibility.Visible
                    ContextMenuResult_Mondai.Visibility = Visibility.Visible
                    ContextMenuResult_Kaitou.Visibility = Visibility.Visible
                    ContextMenuResult_PDF.Visibility = Visibility.Visible
                    ContextMenuResult_TXT.Visibility = Visibility.Visible
                    ContextMenuResult_WpAppAll.Visibility = Visibility.Visible
                    ContextMenuResult_WpApp.Visibility = Visibility.Visible
                    ContextMenuResult_WpAppAns.Visibility = Visibility.Visible
                    ContextMenuResult_WpAppExp.Visibility = Visibility.Visible
                    ContextMenuResult_Info.Visibility = Visibility.Visible
                    ContextMenuResult_AllCheckOn.Visibility = Visibility.Collapsed
                    ContextMenuResult_AllCheckOff.Visibility = Visibility.Collapsed

                ElseIf fgGrid Is fgWel Then

                    'ContextMenuWel_TrayOut.Visibility = Visibility.Visible
                    ContextMenuWel_PDF.Visibility = Visibility.Visible
                    ContextMenuWel_TXT.Visibility = Visibility.Visible
                    ContextMenuWel_WpAppAll.Visibility = Visibility.Visible
                    ContextMenuWel_WpApp.Visibility = Visibility.Visible
                    ContextMenuWel_WpAppAns.Visibility = Visibility.Visible
                    ContextMenuWel_WpAppExp.Visibility = Visibility.Visible
                    ContextMenuWel_Info.Visibility = Visibility.Visible
                    ContextMenuWel_AllCheckOn.Visibility = Visibility.Collapsed
                    ContextMenuWel_AllCheckOff.Visibility = Visibility.Collapsed

                End If

            End If

            Dim nRow As Integer = fgGrid.SelectedIndex

            'for DEBUG
            Debug.WriteLine("ShowCurrentPreview(" & fgGrid.Name.ToString & ", " & bMultiSelect.ToString & ")【" & nRow.ToString & "】")

            '前回プレビュー時と表示内容に変化がない場合は何もしない
            'グリッドのセルが移動すると複数回呼び出される無駄を回避する
            '前回の情報保持変数は検索時に行数が変化することがあるのでファイルスコープとし、検索時にクリアする
            If pv_fgBeforePreviewGrid Is Nothing Then
            Else
                If fgGrid Is pv_fgBeforePreviewGrid AndAlso nRow = pv_nBeforePreviewRow Then
                    Exit Sub
                End If
            End If
            pv_fgBeforePreviewGrid = fgGrid
            pv_nBeforePreviewRow = nRow

            'for DEBUG
            Debug.WriteLine("ShowCurrentPreview(" & fgGrid.Name.ToString & ", " & bMultiSelect.ToString & ")【JOB】")

            Dim sFileID As String = ""
            Dim sMondaiID As String = ""
            Dim sDaimonNo As String = ""

            If 0 <= nRow Then

                '-------- カレント行が存在する場合、プレビューは有効 --------
                Call GetFileID(fgGrid, nRow, sFileID, sMondaiID, sDaimonNo)
                If (sFileID = "") AndAlso (sMondaiID = "") AndAlso (sDaimonNo = "") Then
                    Call ClearPreview()
                    Exit Sub
                End If

                '対象ファイルの存在チェック
                'If btnListenSound.Visibility = Visibility.Visible Then
                '    bExistSound = OpenFileSound(fgGrid, True)
                'End If
                'Dim bExistMondai As Boolean = OpenDocFile(fgGrid, False, True)
                'Dim bExistKaitou As Boolean = OpenDocFile(fgGrid, True, True)
                'Dim bExistPdf As Boolean = OpenFilePDF(fgGrid, True)
                'Dim bExistTxt As Boolean = OpenFileTXT(fgGrid, True)
                'Dim bExistZenmon As Boolean = OpenWpFileZenmon(fgGrid, True)
                'Dim bExistTanmon As Boolean = OpenWpFileTanmon(fgGrid, True)
                'Dim bExistAns As Boolean = OpenWpFileAns(fgGrid, True)
                'Dim bExistInf As Boolean = OpenInfo(fgGrid, True)
                Dim bExistSound As Boolean
                Dim bExistMondai As Boolean
                Dim bExistKaitou As Boolean
                Dim bExistZenmon As Boolean
                Dim bExistTanmon As Boolean
                Dim bExistAns As Boolean
                Dim bExistPdf As Boolean
                Dim bExistTxt As Boolean
                Dim bExistInf As Boolean
                bExistSound = (1 = fgGrid(nRow, ITEM_BINDING_SA))
                If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then
                    bExistMondai = (1 = fgGrid(nRow, ITEM_BINDING_SB))
                    bExistKaitou = (1 = fgGrid(nRow, ITEM_BINDING_SD))
                    bExistZenmon = (1 = fgGrid(nRow, ITEM_BINDING_SH))
                    bExistTanmon = (1 = fgGrid(nRow, ITEM_BINDING_SJ))
                    bExistAns = (1 = fgGrid(nRow, ITEM_BINDING_SL))
                Else
                    bExistMondai = (1 = fgGrid(nRow, ITEM_BINDING_SC))
                    bExistKaitou = (1 = fgGrid(nRow, ITEM_BINDING_SE))
                    bExistZenmon = (1 = fgGrid(nRow, ITEM_BINDING_SI))
                    bExistTanmon = (1 = fgGrid(nRow, ITEM_BINDING_SK))
                    bExistAns = (1 = fgGrid(nRow, ITEM_BINDING_SM))
                End If
                bExistPdf = (1 = fgGrid(nRow, ITEM_BINDING_SF))
                bExistTxt = (1 = fgGrid(nRow, ITEM_BINDING_SG))
                bExistInf = (1 = fgGrid(nRow, ITEM_BINDING_SN))

                'プレビュー表示
                ShowPreview(sFileID, sMondaiID, sDaimonNo, bExistPdf OrElse
                                                           bExistTxt OrElse
                                                           bExistTanmon OrElse
                                                           bExistAns)

                '表示ボタンの制御
                btnListenSound.IsEnabled = bExistSound
                'btnMondai.IsEnabled = bExistMondai
                'btnKaitou.IsEnabled = bExistKaitou
                btnDispPDF.IsEnabled = bExistPdf
                btnDispText.IsEnabled = bExistTxt
                btnDispWpAppAll.IsEnabled = bExistZenmon
                btnDispWpApp.IsEnabled = bExistTanmon
                btnDispWpAppAns.IsEnabled = bExistAns
                btnDispWpExp.IsEnabled = bExistTanmon
                btnDispInfo.IsEnabled = bExistInf

                'MenuEOpenSound.IsEnabled = bExistSound
                MenuEEditPDF.IsEnabled = bExistPdf
                MenuEEditText.IsEnabled = bExistTxt
                MenuEEditDoc.IsEnabled = bExistZenmon
                MenuEEditDocTan.IsEnabled = bExistTanmon
                MenuEEditAns.IsEnabled = bExistAns
                MenuEEditExp.IsEnabled = bExistTanmon
                MenuEEditInfo.IsEnabled = bExistInf
                MenuEEditGoDoc.IsEnabled = bExistMondai

                If fgGrid Is fgResult Then                  'グリッドのコンテクストメニュー

                    ContextMenuResult_TrayIn.IsEnabled = True
                    ContextMenuResult_CheckOn.IsEnabled = True
                    ContextMenuResult_CheckOff.IsEnabled = True
                    ContextMenuResult_Separator.IsEnabled = True
                    ContextMenuResult_Mondai.IsEnabled = bExistMondai
                    ContextMenuResult_Kaitou.IsEnabled = bExistKaitou
                    ContextMenuResult_PDF.IsEnabled = bExistPdf
                    ContextMenuResult_TXT.IsEnabled = bExistTxt
                    ContextMenuResult_WpAppAll.IsEnabled = bExistZenmon
                    ContextMenuResult_WpApp.IsEnabled = bExistTanmon
                    ContextMenuResult_WpAppAns.IsEnabled = bExistAns
                    ContextMenuResult_WpAppExp.IsEnabled = bExistTanmon
                    ContextMenuResult_Info.IsEnabled = bExistInf

                ElseIf fgGrid Is fgWel Then

                    'ContextMenuWel_TrayOut.IsEnabled = True
                    ContextMenuWel_PDF.IsEnabled = bExistPdf
                    ContextMenuWel_TXT.IsEnabled = bExistTxt
                    ContextMenuWel_WpAppAll.IsEnabled = bExistZenmon
                    ContextMenuWel_WpApp.IsEnabled = bExistTanmon
                    ContextMenuWel_WpAppAns.IsEnabled = bExistAns
                    ContextMenuWel_WpAppExp.IsEnabled = bExistTanmon
                    ContextMenuWel_Info.IsEnabled = bExistInf

                End If

            Else

                '-------- カレント行が存在しない場合、プレビューは無効 --------
                Call DisabledPreview(fgGrid)

            End If

            'rtxtKaniHyouji.ClearUndo()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub DisabledPreview(ByVal fgGrid As C1FlexGrid)

        Try
            rtxtKaniHyouji.IsReadOnly = True
            btnTextSizeS.IsEnabled = False
            btnTextSizeM.IsEnabled = False
            btnTextSizeL.IsEnabled = False
            btnLockKaniHyouji.IsEnabled = False
            btnSizeKaniHyouji.IsEnabled = False
            txtBikou.IsEnabled = False
            btnLockBikou.IsEnabled = False
            txtMemo.IsEnabled = False
            btnLockMemo.IsEnabled = False

            'MenuEOpenSound.IsEnabled = False
            MenuEEditPDF.IsEnabled = False
            MenuEEditText.IsEnabled = False
            MenuEEditDoc.IsEnabled = False
            MenuEEditDocTan.IsEnabled = False
            MenuEEditAns.IsEnabled = False
            MenuEEditExp.IsEnabled = False
            MenuEEditInfo.IsEnabled = False

            pv_nBeforePreviewRow = -1

            If fgGrid Is fgResult Then                  'グリッドのコンテクストメニュー

                ContextMenuResult_TrayIn.Visibility = Visibility.Collapsed
                ContextMenuResult_CheckOn.Visibility = Visibility.Collapsed
                ContextMenuResult_CheckOff.Visibility = Visibility.Collapsed
                ContextMenuResult_Separator.Visibility = Visibility.Collapsed
                ContextMenuResult_Mondai.Visibility = Visibility.Collapsed
                ContextMenuResult_Kaitou.Visibility = Visibility.Collapsed
                ContextMenuResult_PDF.Visibility = Visibility.Collapsed
                ContextMenuResult_TXT.Visibility = Visibility.Collapsed
                ContextMenuResult_WpAppAll.Visibility = Visibility.Collapsed
                ContextMenuResult_WpApp.Visibility = Visibility.Collapsed
                ContextMenuResult_WpAppAns.Visibility = Visibility.Collapsed
                ContextMenuResult_WpAppExp.Visibility = Visibility.Collapsed
                ContextMenuResult_Info.Visibility = Visibility.Collapsed
                ContextMenuResult_AllCheckOn.Visibility = Visibility.Visible
                ContextMenuResult_AllCheckOff.Visibility = Visibility.Visible

            ElseIf fgGrid Is fgWel Then

                'ContextMenuWel_TrayOut.Visibility = Visibility.Collapsed
                ContextMenuWel_PDF.Visibility = Visibility.Collapsed
                ContextMenuWel_TXT.Visibility = Visibility.Collapsed
                ContextMenuWel_WpAppAll.Visibility = Visibility.Collapsed
                ContextMenuWel_WpApp.Visibility = Visibility.Collapsed
                ContextMenuWel_WpAppAns.Visibility = Visibility.Collapsed
                ContextMenuWel_WpAppExp.Visibility = Visibility.Collapsed
                ContextMenuWel_Info.Visibility = Visibility.Collapsed
                ContextMenuWel_AllCheckOn.Visibility = Visibility.Visible
                ContextMenuWel_AllCheckOff.Visibility = Visibility.Visible

                If 0 < fgGrid.Rows.Count Then
                    ContextMenuWel_AllCheckOn.IsEnabled = True
                    ContextMenuWel_AllCheckOff.IsEnabled = True
                Else
                    ContextMenuWel_AllCheckOn.IsEnabled = False
                    ContextMenuWel_AllCheckOff.IsEnabled = False
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function OpenFileSound(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        Dim sFileName As String = ""
        Dim sPathName As String = ""

        OpenFileSound = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            sFileName = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            sPathName = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                               "voice",
                                               CTSettings.Instance.subjectNameSubCD,
                                               sFileName.Substring(0, IIf(7 < sFileName.Length, 5, 4)),
                                               sFileName & ".mp3")
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名： " & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    Try
                        Process.Start(sPathName)
                    Catch ex As Exception
                        Me.Cursor = Nothing
                        MessageBox.Show("mp3ファイルを再生できるプレーヤーがインストールされていません", MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                    End Try
                End If
                OpenFileSound = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function OpenDocFile(ByVal fgGrid As C1FlexGrid, ByVal bJumpAns As Boolean, Optional ByVal bExistCheck As Boolean = False) As Boolean

        Dim nLineNum As Integer = 0
        Dim sDaimonNo As String = ""

        OpenDocFile = True

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            nLineNum = fgGrid.SelectedIndex                             '選択されている行を取得
            sDaimonNo = GetStringFromGrid(fgGrid, nLineNum, ITEM_BINDING_S3)
            OpenDocFile = OpenDocFileSub(sDaimonNo, bJumpAns, bExistCheck)

        Catch ex As Exception
            OpenDocFile = False
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

        If (OpenDocFile = True) And (bExistCheck = False) Then
            Call ShowDialogDocOpened()
        End If

    End Function

    Private Function OpenDocFileSub(ByVal sDaimonNo As String, ByVal bJumpAns As Boolean, ByVal bExistCheck As Boolean) As Boolean

        Dim oWpObj As Object = Nothing

        OpenDocFileSub = False

        Try
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             IIf(bJumpAns, (sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a"), sDaimonNo) & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"), ".jtd"))
            'Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
            '                                                 IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
            '                                                 IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
            '                                                 sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
            '                                                 IIf(bJumpAns, (sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0a"), sDaimonNo) & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf(7 < sDaimonNo.Length, ".docx", ".doc"), ".jtd"))
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If bExistCheck Then
                    Return True
                End If

                If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then

                    'ワープロ「WORD」の場合
                    If CreateObjectWord(oWpObj) Then
                        oWpObj.Visible = False
                    End If
                    With oWpObj
                        Try
                            .Documents.Open(sPathName)                                  '問題（解答）ファイルを開く
                            If 15 <= .Version Then
                                .ActiveWindow.View.ReadingLayout = False                '閲覧レイアウトモードの解除
                            End If
                            .Selection.GoTo(-1, , , IIf(bJumpAns, "【解答】", "【問題】"))
                        Catch ex As Exception
                        Finally
                            .Visible = True
                            .Activate()
                            oWpObj = Nothing
                        End Try
                    End With

                Else

                    'ワープロ「一太郎」の場合
                    Call CreateObjectTaro(oWpObj)
                    With oWpObj
                        Try
                            '.Visible = False
                            .TaroLibrary.DisplayMode = 0 '.Application.WindowState = 2
                            .TaroLibrary.ErrorBreakMode(0, 0, 0)
                            .Documents.Open(sPathName)                                  '問題（解答）ファイルを開く
                            .Visible = False
                            .TaroLibrary.JumpBookmark(IIf(bJumpAns, "【解答】", "【問題】"))
                        Catch ex As Exception
                        Finally
                            '.Application.WindowState = 0
                            .Visible = True
                        End Try
                    End With

                End If

                OpenDocFileSub = True

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function OpenFileTXT(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        OpenFileTXT = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             "TXT",
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo & ".TXT")
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    Try
                        Process.Start(sPathName)
                    Catch ex As Exception
                    End Try
                End If
                OpenFileTXT = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function OpenFilePDF(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        OpenFilePDF = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             "PDF",
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 7, 6)) & "0.PDF")
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    Try
                        Process.Start(sPathName)
                    Catch ex As Exception
                        Me.Cursor = Nothing
                        MessageBox.Show(MSG_ERR_005, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                    End Try
                End If
                OpenFilePDF = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function OpenWpFileZenmon(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        Dim sPathNames() As String
        Dim nCount As Integer = 0
        Dim oWpObj As Object = Nothing

        OpenWpFileZenmon = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            ReDim sPathNames(0)
            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Mid(sDaimonNo, sDaimonNo.Length) = "?"
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"), ".jtd"))
            'Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
            '                                                 IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
            '                                                 IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
            '                                                 sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
            '                                                 sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf(7 < sDaimonNo.Length, ".docx", ".doc"), ".jtd"))
            Dim nMondaiSu As Integer = 0
            ReDim sPathNames(nMondaiSu)
            sPathNames(nMondaiSu) = Dir(sPathName, FileAttribute.Normal)
            If sPathNames(nMondaiSu) <> "" Then
                Do While sPathNames(nMondaiSu) <> ""
                    nMondaiSu += 1
                    ReDim Preserve sPathNames(nMondaiSu)
                    sPathNames(nMondaiSu) = Dir()
                Loop
            Else
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
                Exit Try
            End If
            If bExistCheck Then
                OpenWpFileZenmon = True
                Exit Try
            End If

            '処理中画面の表示開始
            pv_WorkingProgressWindow = New WorkingProgress
            With pv_WorkingProgressWindow
                .lblMessage.Content = "全問ファイルを開いています..."
                .Owner = Me
                .Show()
                System.Threading.Thread.Sleep(100)
                Do
                    Call DoEvents()
                Loop Until (.IsVisible)
                .progress.IsIndeterminate = False
                Call DoEvents()
            End With

            'テンプレートファイルの存在チェック
            Dim sTempFilePath As String = System.IO.Path.Combine(CtCommonSettings.Instance.initTempDir,
                                                                 CTUserSettings.Instance.initDocApp,
                                                                 TMPL_PREVWP & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "dot", "jtt"))
            Debug.WriteLine("テンプレートファイル [" & sTempFilePath & "]")
            If Not System.IO.File.Exists(sTempFilePath) Then
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sTempFilePath, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                Exit Try
            End If

            '用紙先頭に貼り付ける情報を作成する
            Dim sInfo As String = sDaimonNo.Replace("?", "0") & ControlChars.NewLine &
                                  GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_0) & ControlChars.NewLine & ControlChars.NewLine

            '----------------------------------------------------
            Dim nSortLoop1 As Integer
            Dim nSortLoop2 As Integer
            Dim sSortTemp As String
            For nSortLoop1 = UBound(sPathNames) - 1 To LBound(sPathNames) Step -1
                For nSortLoop2 = LBound(sPathNames) + 1 To nSortLoop1
                    If 0 < StrComp(sPathNames(nSortLoop2 - 1), sPathNames(nSortLoop2), CompareMethod.Text) Then
                        sSortTemp = sPathNames(nSortLoop2 - 1)
                        sPathNames(nSortLoop2 - 1) = sPathNames(nSortLoop2)
                        sPathNames(nSortLoop2) = sSortTemp
                    End If
                Next nSortLoop2
            Next nSortLoop1
            '----------------------------------------------------

            Dim nStart As Integer = 0
            Dim nEnd As Integer = 0

            If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then

                'ワープロ「WORD」の場合
                If CreateObjectWord(oWpObj) Then
                    oWpObj.Visible = False
                End If
                pv_WorkingProgressWindow.progress.Value = 100 / nMondaiSu / 2
                Call DoEvents()
                With oWpObj
                    .Documents.Add(sTempFilePath)
                    If 15 <= .Version Then
                        .ActiveWindow.View.ReadingLayout = False                    '閲覧レイアウトモードの解除
                    End If
                    .Selection.InsertAfter(sInfo)
                    For nCount = 0 To nMondaiSu - 1
                        sPathNames(nCount) = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(sPathName), sPathNames(nCount))
                        If Not System.IO.File.Exists(sPathNames(nCount)) Then
                            Exit For
                        End If
                        Debug.WriteLine(sPathNames(nCount))
                        .Documents.Open(sPathNames(nCount))
                        If 15 <= .Version Then
                            .ActiveWindow.View.ReadingLayout = False                '閲覧レイアウトモードの解除
                        End If
                        If nCount < (nMondaiSu - 1) Then
                            pv_WorkingProgressWindow.progress.Value = ((nCount + 1) * 100) / nMondaiSu
                        Else
                            pv_WorkingProgressWindow.progress.Value = (nMondaiSu * 100) / nMondaiSu - 100 / nMondaiSu / 2
                        End If
                        Call DoEvents()
                        .Selection.Goto(-1, , , "【問題】")
                        nStart = .Selection.Start
                        '.Selection.EndKey(6)                                       '←解答と解説を含める場合、下の.Gotoと差し替える
                        .Selection.Goto(-1, , , "【解答】")
                        nEnd = .Selection.Start
                        .Selection.SetRange(nStart, nEnd)
                        .Selection.Copy()
                        .ActiveWindow.Close()
                        .Selection.EndKey(6)
                        .Selection.Collapse(0)
                        .Selection.InsertAfter(ControlChars.NewLine)
                        .Selection.Paste()
                        .Selection.InsertAfter(ControlChars.NewLine)
                        .Selection.Goto(3)
                        .Selection.HomeKey(6)
                    Next
                    pv_WorkingProgressWindow.progress.Value = (nMondaiSu * 100) / nMondaiSu - 100 / nMondaiSu / 4
                    Call DoEvents()
                    .Visible = True
                    oWpObj.Activate()
                    oWpObj = Nothing
                End With

            Else

                'ワープロ「一太郎」の場合
                Call CreateObjectTaro(oWpObj)
                pv_WorkingProgressWindow.progress.Value = 100 / nMondaiSu / 2
                Call DoEvents()
                With oWpObj
                    '.Visible = False
                    .TaroLibrary.DisplayMode = 0 '.Application.WindowState = 2
                    .TaroLibrary.ErrorBreakMode(0, 0, 0)
                    .Documents.Open(sTempFilePath)
                    .Visible = False
                    .TaroLibrary.Insert(sInfo, 0)
                    .TaroLibrary.Delete()
                    For nCount = 0 To nMondaiSu - 1
                        sPathNames(nCount) = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(sPathName), sPathNames(nCount))
                        If Not System.IO.File.Exists(sPathNames(nCount)) Then
                            Exit For
                        End If
                        Debug.WriteLine(sPathNames(nCount))
                        .Documents.Open(sPathNames(nCount), , , , , True, , 3)
                        .Visible = False
                        If nCount < (nMondaiSu - 1) Then
                            pv_WorkingProgressWindow.progress.Value = ((nCount + 1) * 100) / nMondaiSu
                        Else
                            pv_WorkingProgressWindow.progress.Value = (nMondaiSu * 100) / nMondaiSu - 100 / nMondaiSu / 2
                        End If
                        Call DoEvents()
                        .TaroLibrary.JumpBookmark("【問題】")
                        .TaroLibrary.RangeMode = 2
                        .TaroLibrary.RangeStart()
                        '.TaroLibrary.JumpEnd()                                     '←解答と解説を含める場合、下の.JumpBookmarkと差し替える
                        .TaroLibrary.JumpBookmark("【解答】")
                        .TaroLibrary.CursorUp()
                        .TaroLibrary.StartOfLine(1)
                        .TaroLibrary.RangeEnd()
                        .TaroLibrary.Clip()
                        Try
                            .TaroLibrary.QuitDocumentWindow()
                        Catch ex As Exception
                            '原因不明の一太郎の内部エラーを回避
                        Finally
                            System.GC.Collect()
                            Call DoEvents()
                        End Try
                        .TaroLibrary.JumpEnd()
                        .TaroLibrary.Paste()
                        .TaroLibrary.InsertReturn()
                    Next
                    pv_WorkingProgressWindow.progress.Value = (nMondaiSu * 100) / nMondaiSu - 100 / nMondaiSu / 4
                    Call DoEvents()
                    .TaroLibrary.JumpStart()
                    '.Application.WindowState = 0
                    .Visible = True
                End With

            End If

            OpenWpFileZenmon = True

        Catch ex As Exception

            '処理中画面の表示終了
            If pv_WorkingProgressWindow IsNot Nothing Then
                With pv_WorkingProgressWindow
                    .pv_bWindowClose = True
                    .Close()
                    System.Threading.Thread.Sleep(100)
                    Do
                        Call DoEvents()
                    Loop While (.IsVisible)
                    pv_WorkingProgressWindow = Nothing
                End With
            End If

            Me.Cursor = Nothing
            If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then
                oWpObj = Nothing
            End If
            ReDim Preserve sPathNames(nCount)
            MessageBox.Show(ex.Message & vbNewLine & vbNewLine &
                            MethodBase.GetCurrentMethod.Name & vbNewLine &
                            sPathNames(nCount), MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            'If ex.Message = "内部エラーが発生しました。" Then
            '    MessageBox.Show("一太郎の内部エラーが発生しました。", MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            'Else
            '    MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
            '                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            'End If
        Finally
            '処理中画面の表示終了
            If pv_WorkingProgressWindow IsNot Nothing Then
                With pv_WorkingProgressWindow
                    .pv_bWindowClose = True
                    .Close()
                    System.Threading.Thread.Sleep(100)
                    Do
                        Call DoEvents()
                    Loop While (.IsVisible)
                    pv_WorkingProgressWindow = Nothing
                End With
            End If
            Me.Cursor = Nothing
        End Try

        Clipboard.Clear()

        If (OpenWpFileZenmon = True) AndAlso (bExistCheck = False) Then
            Call ShowDialogDocOpened()
        End If

    End Function

    Private Function OpenWpFileTanmon(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        Dim oWpObj As Object = Nothing

        OpenWpFileTanmon = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"), ".jtd"))
            'Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
            '                                                 IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
            '                                                 IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
            '                                                 sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
            '                                                 sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf(7 < sDaimonNo.Length, ".docx", ".doc"), ".jtd"))
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then
                        'ワープロ「WORD」の場合
                        If CreateObjectWord(oWpObj) Then
                            oWpObj.Visible = False
                        End If
                        With oWpObj
                            Try
                                .Documents.Open(sPathName)
                                If 15 <= .Version Then
                                    .ActiveWindow.View.ReadingLayout = False                '閲覧レイアウトモードの解除
                                End If
                            Catch ex As Exception
                            Finally
                                .Visible = True
                                .Activate()
                                oWpObj = Nothing
                            End Try
                        End With
                    Else
                        'ワープロ「一太郎」の場合
                        Call CreateObjectTaro(oWpObj)
                        With oWpObj
                            Try
                                '.Visible = False
                                .TaroLibrary.DisplayMode = 0 '.Application.WindowState = 2
                                .TaroLibrary.ErrorBreakMode(0, 0, 0)
                                .Documents.Open(sPathName, , , , , , , 3)
                                .Visible = False
                            Catch ex As Exception
                            Finally
                                '.Application.WindowState = 0
                                .Visible = True
                            End Try
                        End With
                    End If
                End If
                OpenWpFileTanmon = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

        If (OpenWpFileTanmon = True) AndAlso (bExistCheck = False) Then
            Call ShowDialogDocOpened()
        End If

    End Function

    Private Function OpenWpFileAns(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        Dim oWpObj As Object = Nothing

        OpenWpFileAns = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo.Substring(0, sDaimonNo.Length - 1) & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), "0a.docx", "0a.doc"), "0a.jtd"))
            'Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
            '                                                 IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
            '                                                 IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
            '                                                 sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
            '                                                 sDaimonNo.Substring(0, sDaimonNo.Length - 1) & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf(7 < sDaimonNo.Length, "0a.docx", "0a.doc"), "0a.jtd"))
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then
                        'ワープロ「WORD」の場合
                        If CreateObjectWord(oWpObj) Then
                            oWpObj.Visible = False
                        End If
                        With oWpObj
                            Try
                                .Documents.Open(sPathName)
                                If 15 <= .Version Then
                                    .ActiveWindow.View.ReadingLayout = False                '閲覧レイアウトモードの解除
                                End If
                            Catch ex As Exception
                            Finally
                                .Visible = True
                                .Activate()
                                oWpObj = Nothing
                            End Try
                        End With
                    Else
                        'ワープロ「一太郎」の場合
                        Call CreateObjectTaro(oWpObj)
                        With oWpObj
                            Try
                                '.Visible = False
                                .TaroLibrary.DisplayMode = 0 '.Application.WindowState = 2
                                .TaroLibrary.ErrorBreakMode(0, 0, 0)
                                .Documents.Open(sPathName, , , , , , , 3)
                                .Visible = False
                            Catch ex As Exception
                            Finally
                                '.Application.WindowState = 0
                                .Visible = True
                            End Try
                        End With
                    End If
                End If
                OpenWpFileAns = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

        If (OpenWpFileAns = True) AndAlso (bExistCheck = False) Then
            Call ShowDialogDocOpened()
        End If

    End Function

    Private Function OpenWpFileExp(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        Dim oWpObj As Object = Nothing

        OpenWpFileExp = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf((7 < sDaimonNo.Length) And ("XB" <> sDaimonNo.Substring(0, 2).ToUpper), ".docx", ".doc"), ".jtd"))
            'Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
            '                                                 IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", "Word", "Ichitaro"),
            '                                                 IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
            '                                                 sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
            '                                                 sDaimonNo & IIf(CTUserSettings.Instance.initDocApp.ToUpper = "WORD", IIf(7 < sDaimonNo.Length, ".docx", ".doc"), ".jtd"))
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    If CTUserSettings.Instance.initDocApp.ToUpper = "WORD" Then
                        'ワープロ「WORD」の場合
                        If CreateObjectWord(oWpObj) Then
                            oWpObj.Visible = False
                        End If
                        With oWpObj
                            Try
                                .Documents.Open(sPathName)
                                If 15 <= .Version Then
                                    .ActiveWindow.View.ReadingLayout = False                '閲覧レイアウトモードの解除
                                End If
                                .Selection.GoTo(-1, , , "【解説】")
                            Catch ex As Exception
                            Finally
                                .Visible = True
                                .Activate()
                                oWpObj = Nothing
                            End Try
                        End With
                    Else
                        'ワープロ「一太郎」の場合
                        Call CreateObjectTaro(oWpObj)
                        With oWpObj
                            Try
                                '.Visible = False
                                .TaroLibrary.DisplayMode = 0 '.Application.WindowState = 2
                                .TaroLibrary.ErrorBreakMode(0, 0, 0)
                                .Documents.Open(sPathName, , , , , , , 3)
                                .Visible = False
                                .TaroLibrary.JumpBookmark("【解説】")
                            Catch ex As Exception
                            Finally
                                '.Application.WindowState = 0
                                .Visible = True
                            End Try
                        End With
                    End If
                End If
                OpenWpFileExp = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

        If (OpenWpFileExp = True) AndAlso (bExistCheck = False) Then
            Call ShowDialogDocOpened()
        End If

    End Function

    Private Function OpenInfo(ByVal fgGrid As C1FlexGrid, Optional ByVal bExistCheck As Boolean = False) As Boolean

        OpenInfo = False

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sDaimonNo As String = GetStringFromGrid(fgGrid, fgGrid.SelectedIndex, ITEM_BINDING_S3)
            Dim sPathName As String = System.IO.Path.Combine(CtCommonSettings.Instance.dataDir,
                                                             "INFO",
                                                             IIf((MY_SUBJECT_CODE = "Z1" Or MY_SUBJECT_CODE = "Z2"), IIf("N" <> sDaimonNo.Substring(IIf(7 < sDaimonNo.Length, 5, 4), 1), CTSettings.Instance.subjectNameSubCD, "N"), CTSettings.Instance.subjectNameSubCD),
                                                             sDaimonNo.Substring(0, IIf(7 < sDaimonNo.Length, 5, 4)),
                                                             sDaimonNo.Substring(0, sDaimonNo.Length - 1) & "0_ana.pdf")
            If Not System.IO.File.Exists(sPathName) Then
                If Not bExistCheck Then
                    Me.Cursor = Nothing
                    MessageBox.Show(MSG_ERR_002 & vbNewLine & "ファイル名：" & sPathName, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                End If
            Else
                If Not bExistCheck Then
                    Try
                        Process.Start(sPathName)
                    Catch ex As Exception
                        Me.Cursor = Nothing
                        MessageBox.Show(MSG_ERR_005, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
                    End Try
                End If
                OpenInfo = True
            End If

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Function

    Public Function GetStringFromGrid(ByVal fgGrid As C1FlexGrid, ByVal nRow As Integer, ByVal sColName As String) As String

        GetStringFromGrid = ""

        Try
            GetStringFromGrid = fgGrid.Item(nRow, sColName) & ""

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Sub UpdateBikou()

        Dim nRow As Integer = 0
        Dim sBikou As String = ""
        Dim sFileID As String = ""
        Dim sMondaiID As String = ""
        Dim sSQL As String = ""

        Try
            If txtBikou.IsReadOnly = True Then
                Exit Sub
            End If

            sBikou = Replace(Trim(txtBikou.Text), "'", "''", , , CompareMethod.Text)

            Select Case pv_nActiveGrid
                Case 0
                    nRow = fgResult.SelectedIndex
                    sFileID = GetStringFromGrid(fgResult, nRow, ITEM_BINDING_S1)
                    sMondaiID = GetStringFromGrid(fgResult, nRow, ITEM_BINDING_S2)
                Case 1
                    nRow = fgWel.SelectedIndex
                    sFileID = GetStringFromGrid(fgWel, nRow, ITEM_BINDING_S1)
                    sMondaiID = GetStringFromGrid(fgWel, nRow, ITEM_BINDING_S2)
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

            '更新SQL文を作成してレコードを更新する
            sSQL = "UPDATE MainIndex SET ExtraMemo='" & IIf(sBikou <> "", sBikou, " ") & "'" &
                   " WHERE FileID=" & sFileID &
                     " AND MondaiID=" & sMondaiID

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成してMDBへの接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub UpdateMemo()

        Dim nRow As Integer = 0
        Dim sMemo As String = ""
        Dim sFileID As String = ""
        Dim sMondaiID As String = ""
        Dim sSQL As String = ""
        Dim dvSrc As DataView = Nothing
        Dim dvDst As DataView = Nothing

        Try
            If txtMemo.IsReadOnly = True Then
                Exit Sub
            End If

            sMemo = Replace(Trim(txtMemo.Text), "'", "''", , , CompareMethod.Text)

            Select Case pv_nActiveGrid
                Case 0
                    nRow = fgResult.SelectedIndex
                    sFileID = GetStringFromGrid(fgResult, nRow, ITEM_BINDING_S1)
                    sMondaiID = GetStringFromGrid(fgResult, nRow, ITEM_BINDING_S2)
                    dvSrc = CType(fgResult.ItemsSource, DataView)
                    dvDst = CType(fgWel.ItemsSource, DataView)
                Case 1
                    nRow = fgWel.SelectedIndex
                    sFileID = GetStringFromGrid(fgWel, nRow, ITEM_BINDING_S1)
                    sMondaiID = GetStringFromGrid(fgWel, nRow, ITEM_BINDING_S2)
                    dvSrc = CType(fgWel.ItemsSource, DataView)
                    dvDst = CType(fgResult.ItemsSource, DataView)
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

            '更新SQL文を作成してレコードを更新する
            sSQL = "UPDATE MainIndex SET MainMemo='" & IIf(sMemo <> "", sMemo, " ") & "'" &
                   " WHERE FileID=" & sFileID &
                     " AND MondaiID=" & sMondaiID

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成してMDBへの接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

            'グリッドに反映する
            dvSrc.Item(nRow).Item(ITEM_BINDING_2) = Replace(sMemo, "''", "'", , , CompareMethod.Text)
            Try
                dvDst.RowFilter = ITEM_BINDING_S1 & "='" & sFileID & "'"
                dvDst.FindRows(sMondaiID).First.Item(ITEM_BINDING_2) = Replace(sMemo, "''", "'", , , CompareMethod.Text)
            Catch ex As Exception
            End Try

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< 問題簡易 イベント表示 >>>>"
    Private Sub btnAreaKanihyojiSplitter_Click(sender As Object, e As RoutedEventArgs) Handles btnAreaKanihyojiSplitter.Click
        MenuEMaxMin.IsChecked = Not MenuEMaxMin.IsChecked
        Call MenuEMaxMin_PerformClick()
    End Sub
#End Region

#Region "<<<< 問題簡易表示 >>>>"
    Const MAX_JK_FREEWORD As Integer = 5                                    'フリーワード検索キーワード最大数
    Private pv_sKeyword(MAX_JK_FREEWORD - 1) As String                      'キーワード
    Private pv_bHilightAgreementWord As Boolean = False                     'True；単語に一致、False；部分一致

    Private COLOR_KEYWORD() As Brush = New Brush() {
        New SolidColorBrush(Color.FromRgb(&HFF, &HFF, &H66)),
        New SolidColorBrush(Color.FromRgb(&HA0, &HFF, &HFF)),
        New SolidColorBrush(Color.FromRgb(&H99, &HFF, &H99)),
        New SolidColorBrush(Color.FromRgb(&HFF, &H99, &H99)),
        New SolidColorBrush(Color.FromRgb(&HFF, &H66, &HFF))
    }                                                                       'キーワード強調色

    Private Sub KaniHyouji_SetKeyword(Optional ByVal value As String = "")

        Try
            ReDim Preserve pv_sKeyword(MAX_JK_FREEWORD - 1)
            For n As Integer = LBound(pv_sKeyword) To UBound(pv_sKeyword)
                pv_sKeyword(n) = ""
            Next
            value = Trim(value.Replace("　", " "))
            Do While 0 < InStr(value, "  ", CompareMethod.Text)
                value = value.Replace("  ", " ")
            Loop

            If value = "" Then
                With rtxtKaniHyouji
                    If 0 < .Text.Length Then
                        .HideSelection = True
                        .Select(0, .Text.Length)
                        .SelectionBackground = .Foreground '2018.10.09 .Background → .Foreground に修正
                        .Selection.FontFamily = .FontFamily
                        .Selection.FontSize = .FontSize
                        .Selection.FontStyle = .FontStyle
                        .Select(0, 0)
                    End If
                End With
                Exit Sub
            End If

            If """" = Microsoft.VisualBasic.Left(value, 1) And
               """" = Right(value, 1) Then
                Do
                    '"a" or "b" or "c"
                    If Regex.IsMatch(value, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                        Dim nPosS As Integer = 0
                        Dim nPosE As Integer = 0
                        For n As Integer = LBound(pv_sKeyword) To LBound(pv_sKeyword) + 2
                            nPosS = value.IndexOf("""", nPosS)
                            nPosE = value.IndexOf("""", nPosS + 1)
                            pv_sKeyword(n) = value.Substring(nPosS, nPosE - nPosS + 1)
                            nPosS = nPosE + 1
                        Next
                        Exit Do
                    End If
                    '"a" and "b" and "c"
                    If Regex.IsMatch(value, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                       Regex.IsMatch(value, "^""[^""]+"" +""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                       Regex.IsMatch(value, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" +""[^""]+""$") Or
                       Regex.IsMatch(value, "^""[^""]+"" +""[^""]+"" +""[^""]+""$") Then
                        Dim nPosS As Integer = 0
                        Dim nPosE As Integer = 0
                        For n As Integer = LBound(pv_sKeyword) To LBound(pv_sKeyword) + 2
                            nPosS = value.IndexOf("""", nPosS)
                            nPosE = value.IndexOf("""", nPosS + 1)
                            pv_sKeyword(n) = value.Substring(nPosS, nPosE - nPosS + 1)
                            nPosS = nPosE + 1
                        Next
                        Exit Do
                    End If
                    '"a" and "b" or "c"
                    If Regex.IsMatch(value, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Or
                       Regex.IsMatch(value, "^""[^""]+"" +""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                        Dim nPosS As Integer = 0
                        Dim nPosE As Integer = 0
                        For n As Integer = LBound(pv_sKeyword) To LBound(pv_sKeyword) + 2
                            nPosS = value.IndexOf("""", nPosS)
                            nPosE = value.IndexOf("""", nPosS + 1)
                            pv_sKeyword(n) = value.Substring(nPosS, nPosE - nPosS + 1)
                            nPosS = nPosE + 1
                        Next
                        Exit Do
                    End If
                    '"a" or "b" and "c"
                    If Regex.IsMatch(value, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                       Regex.IsMatch(value, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" +""[^""]+""$") Then
                        Dim nPosS As Integer = 0
                        Dim nPosE As Integer = 0
                        For n As Integer = LBound(pv_sKeyword) To LBound(pv_sKeyword) + 2
                            nPosS = value.IndexOf("""", nPosS)
                            nPosE = value.IndexOf("""", nPosS + 1)
                            pv_sKeyword(n) = value.Substring(nPosS, nPosE - nPosS + 1)
                            nPosS = nPosE + 1
                        Next
                        Exit Do
                    End If
                    '"a" or "b"
                    If Regex.IsMatch(value, "^""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                        Dim nPosS As Integer = 0
                        Dim nPosE As Integer = 0
                        For n As Integer = LBound(pv_sKeyword) To LBound(pv_sKeyword) + 1
                            nPosS = value.IndexOf("""", nPosS)
                            nPosE = value.IndexOf("""", nPosS + 1)
                            pv_sKeyword(n) = value.Substring(nPosS, nPosE - nPosS + 1)
                            nPosS = nPosE + 1
                        Next
                        Exit Do
                    End If
                    '"a" and "b"
                    If Regex.IsMatch(value, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                       Regex.IsMatch(value, "^""[^""]+"" +""[^""]+""$") Then
                        Dim nPosS As Integer = 0
                        Dim nPosE As Integer = 0
                        For n As Integer = LBound(pv_sKeyword) To LBound(pv_sKeyword) + 1
                            nPosS = value.IndexOf("""", nPosS)
                            nPosE = value.IndexOf("""", nPosS + 1)
                            pv_sKeyword(n) = value.Substring(nPosS, nPosE - nPosS + 1)
                            nPosS = nPosE + 1
                        Next
                        Exit Do
                    End If
                    '"a"
                    If Regex.IsMatch(value, "^""[^""]+""$") Then
                        pv_sKeyword(LBound(pv_sKeyword)) = value
                        Exit Do
                    End If
                    MessageBox.Show(MethodBase.GetCurrentMethod.Name & vbNewLine & "文字列の解析に不具合がありました。「" & value & "」",
                                    MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
                Loop While False
                'pv_sKeyword(LBound(pv_sKeyword)) = value
            Else
                pv_sKeyword = Split(value, " ", MAX_JK_FREEWORD, CompareMethod.Text)
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub KaniHyouji_ShowKeyword()

        Dim bPhrase As Boolean
        Dim range As RichTextBox.Documents.C1TextRange

        Try
            If 1 < pv_sKeyword(LBound(pv_sKeyword)).Length Then
                If """" = Microsoft.VisualBasic.Left(pv_sKeyword(LBound(pv_sKeyword)), 1) And
                   """" = Microsoft.VisualBasic.Right(pv_sKeyword(LBound(pv_sKeyword)), 1) Then
                    bPhrase = True
                    For n As Integer = LBound(pv_sKeyword) To UBound(pv_sKeyword)
                        If "" <> pv_sKeyword(n) Then
                            pv_sKeyword(n) = pv_sKeyword(n).Substring(1, pv_sKeyword(n).Length - 2)
                        End If
                    Next
                    'pv_sKeyword(LBound(pv_sKeyword)) = pv_sKeyword(LBound(pv_sKeyword)).Substring(1, pv_sKeyword(LBound(pv_sKeyword)).Length - 2)
                Else
                    bPhrase = False
                End If
            Else
                bPhrase = False
            End If

            With rtxtKaniHyouji
                If 0 < .Text.Length Then
                    '現在の選択状態を解除
                    range = .GetTextRange(0, .Text.Length)
                    range.InlineBackground = .Background
                    range.FontFamily = .FontFamily
                    range.FontSize = .FontSize
                    range.FontStyle = .FontStyle
                    .Select(0, 0)
                    If bPhrase Then
                        For nIndex As Integer = LBound(pv_sKeyword) To UBound(pv_sKeyword)
                            Dim sWord As String = pv_sKeyword(nIndex)
                            If sWord = "" Then
                                Exit For
                            End If
                            sWord = KaniHyouji_HanZenEscape(sWord, bPhrase) '特殊記号のエスケープ処理／半角全角の同一視処理
                            If chkMetaCharAsterisk.IsChecked Then ' Xam2024と同様の回避処理
                                If MY_SUBJECT_CODE = "E" Then
                                    sWord = sWord.Replace("[\ 　].*[\ 　]", "[\ 　].*?")
                                Else
                                    sWord = sWord.Replace("].*[", "].*?[")
                                End If
                            End If
                            If pv_bHilightAgreementWord Then
                                Dim sText As String = .Text
                                Dim nLenMax As Integer = .Text.Length
                                Dim nPos As Integer = 0
                                Dim nLen As Integer
                                '.HideSelection = True
                                Do While nPos < nLenMax
                                    Dim matches As Match = Regex.Match(sText.Substring(nPos), sWord, RegexOptions.IgnoreCase)
                                    If matches.Success Then
                                        nPos += matches.Index
                                        nLen = matches.Length
                                        'If matches.Length = pv_sKeyword(nIndex).Length Then
                                        '    'マッチした文字列長が元の文字列と同じ長さであれば、前後に追加された文字はない
                                        '    nPos += matches.Index
                                        '    nLen = matches.Length
                                        'ElseIf matches.Length = (pv_sKeyword(nIndex).Length + 2) Then
                                        '    'マッチした文字列長が元の文字列 + 2 の長さであれば、前後に文字が追加された
                                        '    nPos += (matches.Index + 1)
                                        '    nLen = matches.Length - 2
                                        'ElseIf matches.Length = (pv_sKeyword(nIndex).Length + 1) Then
                                        '    'マッチした文字列長が元の文字列 + 1 の長さであれば、前後どちらかに文字が追加された
                                        '    Dim matches2 As Match = Regex.Match(sText.Substring(nPos + matches.Index, matches.Length), KaniHyouji_HanZenEscape(pv_sKeyword(nIndex), False), RegexOptions.IgnoreCase)
                                        '    If matches2.Success Then
                                        '        nPos += (matches.Index + matches2.Index)
                                        '        nLen = matches2.Length
                                        '    Else
                                        '        MessageBox.Show(MethodBase.GetCurrentMethod.Name & vbNewLine & "文字列の解析に不具合がありました。(1)「" & matches.Value & "」",
                                        '                        MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
                                        '        Exit Do
                                        '    End If
                                        'Else
                                        '    MessageBox.Show(MethodBase.GetCurrentMethod.Name & vbNewLine & "文字列の解析に不具合がありました。(2)「" & matches.Value & "」",
                                        '                    MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
                                        '    Exit Do
                                        'End If
                                        range = .GetTextRange(nPos, nLen)
                                        range.InlineBackground = COLOR_KEYWORD(nIndex)
                                        range.FontWeight = FontWeights.Bold
                                        nPos += nLen + 1
                                    Else
                                        Exit Do
                                    End If
                                Loop
                            Else
                                Dim matches As MatchCollection = Regex.Matches(.Text, sWord, RegexOptions.IgnoreCase)
                                .HideSelection = True
                                For Each match As Match In matches
                                    range = .GetTextRange(match.Index, match.Length)
                                    range.InlineBackground = COLOR_KEYWORD(nIndex)
                                    range.FontWeight = FontWeights.Bold
                                Next
                            End If
                        Next
                    Else
                        For nIndex As Integer = LBound(pv_sKeyword) To UBound(pv_sKeyword)
                            Dim sWord As String = pv_sKeyword(nIndex)
                            If sWord = "" Then
                                Exit For
                            End If
                            sWord = KaniHyouji_HanZenEscape(sWord, bPhrase) '特殊記号のエスケープ処理／半角全角の同一視処理
                            If chkMetaCharAsterisk.IsChecked Then ' Xam2024と同様の回避処理
                                sWord = sWord.Replace("].*[", "].*?[")
                            End If
                            Dim matches As MatchCollection = Regex.Matches(.Text, sWord, RegexOptions.IgnoreCase)
                            .HideSelection = True
                            For Each match As Match In matches
                                range = .GetTextRange(match.Index, match.Length)
                                range.InlineBackground = COLOR_KEYWORD(nIndex)
                                range.FontWeight = FontWeights.Bold
                            Next
                        Next
                    End If
                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Const TOKEN_CHAR = "[^0-9A-Za-z０-９Ａ-Ｚａ-ｚ_＿]"
    'Const TOKEN_CHAR = "[^0-9A-Za-z_＿０-９Ａ-Ｚａ-ｚ]"
    'Const TOKEN_CHAR = "[^0-9A-Za-z_＿０-９Ａ-Ｚａ-ｚ]+"
    'Const TOKEN_CHAR = "[^ -~｡-ﾟ]+"

    Private Function KaniHyouji_HanZenEscape(ByVal sStr As String, ByVal bPhrase As Boolean) As String

        Dim sResult As String = ""
        Dim sTemp As String = ""
        Dim nPos As Integer = 0

        Try
            For nPos = 0 To sStr.Length - 1
                sTemp = StrConv(sStr.Substring(nPos, 1), VbStrConv.Narrow).ToLower()
                sResult &= "[" & Regex.Escape(sTemp & sTemp.ToUpper() & StrConv(sTemp, VbStrConv.Wide) & StrConv(sTemp.ToUpper(), VbStrConv.Wide)) & "]"
            Next
            If 0 < pb_nSQLMeta Then
                sResult = Replace(sResult, "[\*\*＊＊]", ".*", , , CompareMethod.Text)                                                  '「*」文字のワイルドカード処理
            End If
            sResult = Replace(sResult, "[--－－]", "[-－]", , , CompareMethod.Text)                                                     '「-」文字のエスケープ
            sResult = Replace(sResult, "[**＊＊]", "[*＊]", , , CompareMethod.Text)                                                     '「*」文字のエスケープ
            sResult = Replace(sResult, "[++＋＋]", "[-＋]", , , CompareMethod.Text)                                                     '「+」文字のエスケープ
            sResult = Replace(sResult, "[..．．]", "[.．]", , , CompareMethod.Text)                                                     '「.」文字のエスケープ
            sResult = Replace(sResult, "[\ \ 　　]", "[\ 　]", , , CompareMethod.Text)                                                  ' 空白文字のエスケープ
            sResult = Replace(sResult, "[''＇＇]", "['’]", , , CompareMethod.Text)                                                     '「'」を「’」にエスケープする
            sResult = Replace(sResult, "[""""" & ChrW(&HFF02) & ChrW(&HFF02) & "]", "[""" & ChrW(&H201D) & "]", , , CompareMethod.Text) '「"」を「”」にエスケープする

            '「単語に一致」の場合、トークン単位で単語指定する
            If bPhrase And pv_bHilightAgreementWord Then
                'sResult = "(\b" & sResult & "\b)|(" & TOKEN_CHAR & sResult & TOKEN_CHAR & ")"
                sResult = "(\b" & sResult & "\b)|(^" & sResult & "$)|(^" & sResult & TOKEN_CHAR & ")|(" & TOKEN_CHAR & sResult & "$)|(" & TOKEN_CHAR & sResult & TOKEN_CHAR & ")"
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            KaniHyouji_HanZenEscape = sResult
        End Try

    End Function

    Private Sub KaniHyouji_HilightKeyword()

        Try
            If pv_sSTColumn Is Nothing Then
                Exit Sub
            End If

            Dim sJK As String = pv_sSTColumn(pb_nSearchTreeIndex)
            With rtxtKaniHyouji
                'If (STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length + STR_TREEFREEEND.Length) < sJK.Length Then
                '    If Microsoft.VisualBasic.Left(sJK, STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length) = (STR_TREEPAUSE & STR_TREEFREEMONDAI) And _
                '       Microsoft.VisualBasic.Right(sJK, STR_TREEFREEEND.Length) = STR_TREEFREEEND Then
                '        .Keyword = Mid(sJK, (STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length + 1), (sJK.Length - (STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length + STR_TREEFREEEND.Length)))
                '        .ShowKeyword()
                '    Else
                '        .Keyword = ""
                '    End If
                'End If
                If (STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length + STR_TREEFREEEND.Length) < sJK.Length Or
                   (STR_TREEPAUSE.Length + STR_TREESAKUIN.Length + STR_TREESAKUINEND.Length) < sJK.Length Then
                    If Microsoft.VisualBasic.Left(sJK, STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length) = (STR_TREEPAUSE & STR_TREEFREEMONDAI) And
                       Microsoft.VisualBasic.Right(sJK, STR_TREEFREEEND.Length) = STR_TREEFREEEND Then
                        Dim sKw As String = Mid(sJK, (STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length + 1), (sJK.Length - (STR_TREEPAUSE.Length + STR_TREEFREEMONDAI.Length + STR_TREEFREEEND.Length)))
                        'If Microsoft.VisualBasic.Left(sKw, 1) = """" And Microsoft.VisualBasic.Right(sKw, 1) <> """" Then
                        'Else
                        'End If
                        Do
                            If Regex.IsMatch(sKw, "^""[^""]+.*"" *-[^ ""]+$") Then
                                sKw = Regex.Replace(sKw, " *-[^ ""]+$", "")
                                Debug.WriteLine("[" & sKw & "]")
                            ElseIf Regex.IsMatch(sKw, "^-[^ ""]+ .+""$") Then
                                sKw = Regex.Replace(sKw, "^-[^ ""]+ ", "")
                                Debug.WriteLine("[" & sKw & "]")
                            ElseIf Regex.IsMatch(sKw, "^-[^ ""]+$") Then
                                Call KaniHyouji_SetKeyword()
                                Exit Do
                            End If
                            Call KaniHyouji_SetKeyword(sKw)
                            Debug.WriteLine("[" & sKw & "]")
                            Call KaniHyouji_ShowKeyword()
                        Loop While False
                    ElseIf Microsoft.VisualBasic.Left(sJK, STR_TREEPAUSE.Length + STR_TREESAKUIN.Length) = (STR_TREEPAUSE & STR_TREESAKUIN) And
                           Microsoft.VisualBasic.Right(sJK, STR_TREESAKUINEND.Length) = STR_TREESAKUINEND Then
                        Dim sKw As String = Mid(sJK, (STR_TREEPAUSE.Length + STR_TREESAKUIN.Length + 1), (sJK.Length - (STR_TREEPAUSE.Length + STR_TREESAKUIN.Length + STR_TREESAKUINEND.Length)))
                        Call KaniHyouji_SetKeyword(sKw)
                        Debug.WriteLine("[" & sKw & "]")
                        Call KaniHyouji_ShowKeyword()
                    Else
                        Call KaniHyouji_SetKeyword()
                    End If
                End If
            End With
        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            'rtxtKaniHyouji.ClearUndo()
        End Try

    End Sub

    Private Sub UpdateKaniHyouji()

        Dim sKaniHyouji As String = ""
        Dim sFileID As String = ""
        Dim sMondaiID As String = ""
        Dim sSQL As String = ""

        Try
            If rtxtKaniHyouji.IsReadOnly = True Then
                Exit Sub
            End If

            sKaniHyouji = Replace(Trim(rtxtKaniHyouji.Text), "'", "''", , , CompareMethod.Text)

            Select Case pv_nActiveGrid
                Case 0
                    sFileID = GetStringFromGrid(fgResult, fgResult.SelectedIndex, ITEM_BINDING_S1)
                    sMondaiID = GetStringFromGrid(fgResult, fgResult.SelectedIndex, ITEM_BINDING_S2)
                Case 1
                    sFileID = GetStringFromGrid(fgWel, fgWel.SelectedIndex, ITEM_BINDING_S1)
                    sMondaiID = GetStringFromGrid(fgWel, fgWel.SelectedIndex, ITEM_BINDING_S2)
                Case Else
                    Debug.Assert(True, "未定義：pv_nActiveGrid")
            End Select

            '更新SQL文を作成してレコードを更新する
            sSQL = "UPDATE MainIndex" &
                     " SET ExamText='" & IIf(sKaniHyouji <> "", sKaniHyouji, " ") & "'" &
                   " WHERE FileID= " & sFileID &
                     " AND MondaiID=" & sMondaiID

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成してMDBへの接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< 分類表示 >>>>"
    Private COLOR_KEYWORD_BUNRUI As Brush = New SolidColorBrush(Colors.LightBlue)
    Private COLOR_MATCH_BUNRUI As Brush = New SolidColorBrush(Colors.Yellow)

    Public Sub Bunrui_ShowKeyword()

        Dim range As RichTextBox.Documents.C1TextRange

        Try
            With rtxtBunrui
                If 0 < .Text.Length Then

                    '現在の選択状態を解除
                    range = .GetTextRange(0, .Text.Length)
                    range.InlineBackground = .Background
                    range.FontFamily = .FontFamily
                    range.FontSize = .FontSize
                    range.FontStyle = .FontStyle
                    .Select(0, 0)

                    Dim sBunrui As String() = .Text.Split("/")
                    For Each sBunruiWord As String In sBunrui
                        Debug.WriteLine(Trim(sBunruiWord))
                        Dim matches As MatchCollection = Regex.Matches(.Text, Trim(sBunruiWord), RegexOptions.IgnoreCase)
                        .HideSelection = True
                        For Each match As Match In matches
                            range = .GetTextRange(match.Index, match.Length)
                            range.InlineBackground = COLOR_KEYWORD_BUNRUI
                            range.TextDecorations = C1TextDecorations.Underline
                        Next
                    Next

                End If
            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Structure BUNRUI_HILIGHT
        Dim sCode As String
        Dim bMatch As Boolean
    End Structure
    Dim bunruiHilight() As BUNRUI_HILIGHT
    Public Sub Bunrui_HilightKeyword()

        Dim range As RichTextBox.Documents.C1TextRange

        Try
            If 0 < rtxtBunrui.Text.Length Then

                Dim nIndex As Integer = IsExistBunruiJoken()
                If 0 <= nIndex Then
                    If pv_sSTColumn(nIndex).IndexOf(STR_TREEFREEBUNRUI) > 0 Then

                        'フリーワード検索（分類名）
                        Dim sWord As String = pv_sSTColumn(nIndex).Replace(STR_TREEPAUSE & STR_TREEFREEBUNRUI, "")
                        sWord = sWord.Substring(0, sWord.Length - 1)
                        With rtxtBunrui
                            Dim matches As MatchCollection = Regex.Matches(.Text, sWord, RegexOptions.IgnoreCase)
                            .HideSelection = True
                            For Each match As Match In matches
                                range = .GetTextRange(match.Index, match.Length)
                                range.InlineBackground = COLOR_MATCH_BUNRUI
                            Next
                        End With

                    Else

                        '問題内容検索
                        Dim sBunruiCode As String() = txtBunruiCode.Text.Split("/")
                        ReDim bunruiHilight(UBound(sBunruiCode))
                        For n As Integer = 0 To UBound(bunruiHilight)
                            With bunruiHilight(n)
                                .sCode = sBunruiCode(n)
                                .bMatch = False
                            End With
                        Next

                        If pv_nSTJoken(nIndex) = ST_JOKEN.JokenNaiyouNew Then

                            Debug.WriteLine(pv_sSTJokenCode(nIndex))
                            Dim sCodes As String() = pv_sSTJokenCode(nIndex).Split("/")
                            For Each sCode As String In sCodes
                                For n As Integer = 0 To UBound(bunruiHilight)
                                    With bunruiHilight(n)
                                        If .sCode = sCode Then
                                            .bMatch = True
                                        End If
                                    End With
                                Next
                            Next

                        Else

                            Dim matches As MatchCollection = Regex.Matches(pv_sSTColumn(nIndex), "\[\d{4}\]", RegexOptions.IgnoreCase)
                            For Each match As Match In matches
                                Debug.WriteLine(match.Value)
                                Select Case pv_nSTJoken(nIndex)
                                    Case ST_JOKEN.JokenNaiyouOldDai
                                        For n As Integer = 0 To UBound(bunruiHilight)
                                            With bunruiHilight(n)
                                                If Right(match.Value, 4) = "000]" Then
                                                    If .sCode.Substring(0, 1) = match.Value.Substring(1, 1) Then
                                                        .bMatch = True
                                                    End If
                                                Else
                                                    If .sCode = match.Value.Substring(1, 4) Then
                                                        .bMatch = True
                                                    End If
                                                End If
                                            End With
                                        Next
                                    Case ST_JOKEN.JokenNaiyouOldChu
                                        For n As Integer = 0 To UBound(bunruiHilight)
                                            With bunruiHilight(n)
                                                If Right(match.Value, 3) = "00]" Then
                                                    If .sCode.Substring(0, 2) = match.Value.Substring(1, 2) Then
                                                        .bMatch = True
                                                    End If
                                                Else
                                                    If .sCode = match.Value.Substring(1, 4) Then
                                                        .bMatch = True
                                                    End If
                                                End If
                                            End With
                                        Next
                                    Case ST_JOKEN.JokenNaiyouOldSho
                                        For n As Integer = 0 To UBound(bunruiHilight)
                                            With bunruiHilight(n)
                                                If .sCode = match.Value.Substring(1, 4) Then
                                                    .bMatch = True
                                                End If
                                            End With
                                        Next
                                    Case Else
                                        Exit Sub
                                End Select
                            Next
                            If 0 <= pv_sSTWhere(nIndex).IndexOf(" NOT") Then
                                For n As Integer = 0 To UBound(bunruiHilight)
                                    With bunruiHilight(n)
                                        .bMatch = Not .bMatch
                                    End With
                                Next
                            End If
                        End If

                    End If

                    If bunruiHilight IsNot Nothing Then

                        With rtxtBunrui

                            Dim nPos As Integer = 0
                            Dim nEnd As Integer = 0
                            For n As Integer = 0 To UBound(bunruiHilight)
                                nEnd = .Text.IndexOf(" / ", nPos)
                                If nEnd < 0 Then
                                    nEnd = .Text.Length
                                End If
                                If bunruiHilight(n).bMatch Then
                                    range = .GetTextRange(nPos, nEnd - nPos)
                                    range.InlineBackground = COLOR_MATCH_BUNRUI
                                End If
                                nPos += ((nEnd - nPos) + 3)
                            Next

                        End With

                    End If

                End If

            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Erase bunruiHilight
        End Try

    End Sub
#End Region

#Region "<<<< 検索入力 イベント処理 >>>>"
    Private Sub btnJKBack2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKBack2.Click

        Try
            Call BackJK()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnClearJoken2_Click(sender As Object, e As RoutedEventArgs) Handles btnClearJoken2.Click

        Try
            PlaySoundFile(SOUND_SEARCH)
            Call ClearJoken()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub RemoveToolTip(ByRef item As Object)

        Try
            With pv_tooltipItemHint
                .IsOpen = False
                .Visibility = Visibility.Hidden
                .Content = Nothing
            End With
            item = Nothing

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnAreaKensakuSplitter_Click(sender As Object, e As RoutedEventArgs) Handles btnAreaKensakuSplitter.Click

        MenuEKensakuArea.IsChecked = Not MenuEKensakuArea.IsChecked
        Call MenuEKensakuArea_PerformClick()

    End Sub

    Private Sub ExpanderKensakuJoken_Expanded(sender As Object, e As RoutedEventArgs)

        Try
            Dim expandedExpander As Expander = DirectCast(sender, Expander)
            For Each child As UIElement In DirectCast(TabCtrKensakuJoken, Panel).Children
                If TypeOf child Is Expander AndAlso Not child.Equals(expandedExpander) Then
                    DirectCast(child, Expander).IsExpanded = False
                End If
            Next

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub ExpanderToggleButton_Clicked(sender As Object, e As RoutedEventArgs)

        Try
            Dim toggleButton As ToggleButton = CType(sender, ToggleButton)
            If toggleButton.IsChecked Then
                MessageBox.Show("Expander is expanded")
            Else
                MessageBox.Show("Expander is collapsed")
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub


    Private Sub modeKihon_IsExpandedChanged(sender As Object, e As PropertyChangedEventArgs(Of Boolean)) Handles modeKihon.IsExpandedChanged

        If modeKihon.IsExpanded Then

            Me.modeNendo.IsExpanded = False
            Me.modeFreeWord.IsExpanded = False
            Me.modeOldKatei.IsExpanded = False
            Me.modeNewKatei.IsExpanded = False
            Me.modeSakuin.IsExpanded = False

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Star)
            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Auto)

        Else

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Auto)

        End If

    End Sub

    Private Sub modeNendo_IsExpandedChanged(sender As Object, e As PropertyChangedEventArgs(Of Boolean)) Handles modeNendo.IsExpandedChanged

        If modeNendo.IsExpanded Then

            Me.modeKihon.IsExpanded = False
            Me.modeFreeWord.IsExpanded = False
            Me.modeOldKatei.IsExpanded = False
            Me.modeNewKatei.IsExpanded = False
            Me.modeSakuin.IsExpanded = False

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Star)
            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Auto)

        Else

            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Auto)

        End If

    End Sub

    Private Sub modeFreeWord_IsExpandedChanged(sender As Object, e As PropertyChangedEventArgs(Of Boolean)) Handles modeFreeWord.IsExpandedChanged

        If modeFreeWord.IsExpanded Then

            Me.modeKihon.IsExpanded = False
            Me.modeNendo.IsExpanded = False
            Me.modeOldKatei.IsExpanded = False
            Me.modeNewKatei.IsExpanded = False
            Me.modeSakuin.IsExpanded = False

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Star)
            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Auto)

        Else

            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Auto)

        End If

    End Sub

    Private Sub modeOldKatei_IsExpandedChanged(sender As Object, e As PropertyChangedEventArgs(Of Boolean)) Handles modeOldKatei.IsExpandedChanged

        If modeOldKatei.IsExpanded Then

            Me.modeKihon.IsExpanded = False
            Me.modeNendo.IsExpanded = False
            Me.modeFreeWord.IsExpanded = False
            Me.modeNewKatei.IsExpanded = False
            Me.modeSakuin.IsExpanded = False

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Star)
            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Auto)

        Else

            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Auto)

        End If

    End Sub

    Private Sub modeNewKatei_IsExpandedChanged(sender As Object, e As PropertyChangedEventArgs(Of Boolean)) Handles modeNewKatei.IsExpandedChanged

        If modeNewKatei.IsExpanded Then

            Me.modeKihon.IsExpanded = False
            Me.modeNendo.IsExpanded = False
            Me.modeFreeWord.IsExpanded = False
            Me.modeOldKatei.IsExpanded = False
            Me.modeSakuin.IsExpanded = False

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Star)
            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Auto)

        Else

            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Auto)

        End If

    End Sub

    Private Sub modeSakuin_IsExpandedChanged(sender As Object, e As PropertyChangedEventArgs(Of Boolean)) Handles modeSakuin.IsExpandedChanged

        If modeSakuin.IsExpanded Then

            Me.modeKihon.IsExpanded = False
            Me.modeNendo.IsExpanded = False
            Me.modeFreeWord.IsExpanded = False
            Me.modeOldKatei.IsExpanded = False
            Me.modeNewKatei.IsExpanded = False

            Me.modeKihonHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNendoHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeFreeWordHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeOldKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeNewKateiHeight.Height = New GridLength(1, GridUnitType.Auto)
            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Star)

        Else

            Me.modeSakuinHeight.Height = New GridLength(1, GridUnitType.Auto)

        End If

    End Sub
#End Region

#Region "<<<< 年度検索 イベント処理 >>>>"

    Private Sub btnJKNendoAllOn_Click(sender As Object, e As RoutedEventArgs) Handles btnJKNendoAllOn.Click

        Me.Focus()
        Call PlaySoundFile(SOUND_CLICK)
        Me.Cursor = Cursors.Wait
        Call DoEvents()

        For Each cb As CheckBox In CType(modeNendo.Content, DependencyObject).DescendantsAndSelf().OfType(Of CheckBox)()
            If cb.Name.Substring(0, 10).Equals("chkJKNendo") Then
                If cb.Visibility = Visibility.Visible Then
                    cb.IsChecked = True
                End If
            End If
        Next

        Me.Cursor = Nothing

    End Sub

    Private Sub btnJKNendoAllOff_Click(sender As Object, e As RoutedEventArgs) Handles btnJKNendoAllOff.Click

        Me.Focus()
        Call PlaySoundFile(SOUND_CLICK)
        Me.Cursor = Cursors.Wait
        Call DoEvents()

        For Each cb As CheckBox In CType(modeNendo.Content, DependencyObject).DescendantsAndSelf().OfType(Of CheckBox)()
            If cb.Name.Substring(0, 10).Equals("chkJKNendo") Then
                cb.IsChecked = False
            End If
        Next

        Me.Cursor = Nothing

    End Sub

    Private Sub btnJKNendoExec_Click(sender As Object, e As RoutedEventArgs) Handles btnJKNendoExec.Click

        Dim nRecords As Integer = 0

        Dim bFirst As Boolean
        Dim sWhereTmp As String

        Try
            Me.Focus()

            Do
                For Each cb As CheckBox In CType(modeNendo.Content, DependencyObject).DescendantsAndSelf().OfType(Of CheckBox)()
                    If cb.Name.Substring(0, 10).Equals("chkJKNendo") Then
                        If cb.Visibility = Visibility.Visible Then
                            If cb.IsChecked = True Then
                                Exit Do
                            End If
                        End If
                    End If
                Next
                'いずれの年度にもチェックが付いていない場合は何もしない
                Debug.WriteLine("年度検索：チェックなし")
                Exit Sub
            Loop While True

            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sJK As String = ""
            Dim sJKSubS As String = ""
            Dim sJKSubE As String = ""
            Dim nJKidx As Integer = 0
            Dim nJKidxS As Integer = 0
            Dim nJKidxE As Integer = 0
            bFirst = True
            sWhereTmp = "NendoCode IN("
            For nIndex As Integer = 1987 To CTYEAR
                For Each cb As CheckBox In CType(modeNendo.Content, DependencyObject).DescendantsAndSelf().OfType(Of CheckBox)()
                    If cb.Name.Substring(0, 10).Equals("chkJKNendo") Then
                        If cb.Name.Substring(10).Equals(CStr(nIndex)) Then
                            If cb.IsChecked = True Then
                                If bFirst = True Then
                                    bFirst = False
                                    sWhereTmp &= CStr(nIndex)
                                Else
                                    sWhereTmp &= "," & CStr(nIndex)
                                End If
                                If sJKSubS = "" Then
                                    sJKSubS = Microsoft.VisualBasic.Right(CStr(nIndex), 2) & "年"
                                    nJKidxS = nIndex
                                Else
                                    sJKSubE = Microsoft.VisualBasic.Right(CStr(nIndex), 2) & "年"
                                    nJKidxE = nIndex
                                End If
                            Else
                                If sJKSubS <> "" Then
                                    If sJK = "" Then
                                        sJK = sJKSubS
                                    Else
                                        sJK &= "・" & sJKSubS
                                    End If
                                    If sJKSubE <> "" Then
                                        If nJKidxS + 1 < nJKidxE Then
                                            sJK &= "～" & sJKSubE
                                        Else
                                            sJK &= "・" & sJKSubE
                                        End If
                                    End If
                                    sJKSubS = ""
                                    sJKSubE = ""
                                End If
                            End If
                        End If
                    End If
                Next
            Next
            If sJKSubS <> "" Then
                If sJK = "" Then
                    sJK = sJKSubS
                Else
                    sJK &= "・" & sJKSubS
                End If
                If sJKSubE <> "" Then
                    If nJKidxS + 1 < nJKidxE Then
                        sJK &= "～" & sJKSubE
                    Else
                        sJK &= "・" & sJKSubE
                    End If
                End If
                sJKSubS = ""
                sJKSubE = ""
            End If
            sWhereTmp &= ")"

            Debug.WriteLine("年度 [" & sJK & "] WHERE[" & sWhereTmp & "]")

            'すでに検索条件ツリーに登録されている場合は何もしない
            If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
                Exit Sub
            End If
            Call PlaySoundFile(SOUND_SEARCH)

            'ADD CT2024
            Dim nExist As Integer = IsExistJoken(ST_JOKEN.JokenNendo)
            If -1 < nExist Then
                pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(pv_sSTWhere(nExist), sWhereTmp)
            Else
                'ADD CT2024
                If pb_sSQLstringWhere <> "" Then
                    pb_sSQLstringWhere &= " AND "
                End If
                pb_sSQLstringWhere &= sWhereTmp
            End If
            MakeBaseSQL()
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += IIf((-1 < nExist), 0, 1)
                Dim s As String = AddSearchTree(ST_JOKEN.JokenNendo, " AND " & sWhereTmp, STR_TREEPAUSE & sJK)
                If s <> "" Then
                    Call RefreshSQLhistory(s, sWhereTmp)
                End If
            Else
                RollbackSQLHistory()
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Me.Cursor = Nothing
        End Try

    End Sub
#End Region

#Region "<<<< 年度検索 >>>>"

#End Region

#Region "<<<< 基本検索 イベント処理 >>>>"
    Private Sub BtnJKKamoku1_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamoku1.Click

        Dim sJK As String = ""

        If MY_SUBJECT_CODE = "M" Then
            sJK = "数学Ⅰ"
        ElseIf MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "X"
                    sJK = "理科総合Ａ"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(1) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_1, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_1)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamoku2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamoku2.Click

        Dim sJK As String = ""

        If MY_SUBJECT_CODE = "M" Then
            sJK = "数学Ⅰ･Ａ"
        ElseIf MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "X"
                    sJK = "理科総合Ｂ"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(2) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_2, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_2)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamoku3_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamoku3.Click

        Dim sJK As String = "数学Ⅱ･Ｂ･Ｃ"

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(3) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_3, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_3)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamoku4_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamoku4.Click

        Dim sJK As String = "情報Ⅰ"

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(4) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_4, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_4)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamokuG1_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamokuG1.Click

        Dim sJK As String = "地理総合"

        If MY_SUBJECT_CODE = "Z1" Or
           MY_SUBJECT_CODE = "Z2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "G"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(1) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_1, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_1)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamokuG2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamokuG2.Click

        Dim sJK As String = "地理探究"

        If MY_SUBJECT_CODE = "Z1" Or
           MY_SUBJECT_CODE = "Z2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "G"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(2) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_2, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_2)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamokuH1_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamokuH1.Click

        Dim sJK As String = "歴史総合"

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(1) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_1, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_1)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamokuH2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamokuH2.Click

        Dim sJK As String = "日本史探究"

        If MY_SUBJECT_CODE = "Z1" Or
           MY_SUBJECT_CODE = "Z2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "H"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(2) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_2, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_2)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamokuW1_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamokuW1.Click

        Dim sJK As String = "歴史総合"

        If MY_SUBJECT_CODE = "Z1" Or
           MY_SUBJECT_CODE = "Z2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "W"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(1) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_1, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_1)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKamokuW2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKamokuW2.Click

        Dim sJK As String = "世界史探究"

        If MY_SUBJECT_CODE = "Z1" Or
           MY_SUBJECT_CODE = "Z2" Then
            Select Case CTSettings.Instance.subjectNameSubCD
                Case "W"
                Case Else
                    Exit Sub
            End Select
        Else
            Exit Sub
        End If

        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKamoku(2) <> 0 Then
            Dim jk As String = ""
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKamoku, " AND " & JK_KAMOKU_2, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KAMOKU_2)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKatei1_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKatei1.Click

        Dim sJK As String = btnJKKatei1.Content & "年度"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKatei(1) <> 0 Then
            Dim jk As String = ""
            If MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Then
                If CTSettings.Instance.subjectNameSubCD = "X" Then ' 理科：理科総合
                    jk = JK_KATEI_1YX
                Else
                    jk = JK_KATEI_1Y
                End If
            Else
                jk = JK_KATEI_1
            End If
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKatei, " AND " & jk, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, jk)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKatei2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKatei2.Click

        Dim sJK As String = btnJKKatei2.Content & "年度"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKatei(2) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKatei, " AND " & JK_KATEI_2, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KATEI_2)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKatei3_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKatei3.Click

        Dim sJK As String = btnJKKatei3.Content & "年度"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKatei(3) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKatei, " AND " & JK_KATEI_3, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KATEI_3)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKatei4_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKatei4.Click

        Dim sJK As String = btnJKKatei4.Content & "年度"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKatei(4) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKatei, " AND " & JK_KATEI_4, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KATEI_4)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKKatei5_Click(sender As Object, e As RoutedEventArgs) Handles btnJKKatei5.Click

        Dim sJK As String = btnJKKatei5.Content & "年度"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKKatei(5) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonKatei, " AND " & JK_KATEI_4, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(s, JK_KATEI_5)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKShiken1_Click(sender As Object, e As RoutedEventArgs) Handles btnJKShiken1.Click

        Dim sJK As String = "本試験"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKShiken(1) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonHontsui, " AND " & JK_SHIKEN_HON, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(JK_SHIKEN_TSUI, JK_SHIKEN_HON)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKShiken2_Click(sender As Object, e As RoutedEventArgs) Handles btnJKShiken2.Click

        Dim sJK As String = "追試験"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKShiken(2) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonHontsui, " AND " & JK_SHIKEN_TSUI, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(JK_SHIKEN_HON, JK_SHIKEN_TSUI)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKMemoAri_Click(sender As Object, e As RoutedEventArgs) Handles btnJKMemo1.Click

        Dim sJK As String = "メモあり"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKMemo(True) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonMemo, " AND " & JK_MEMO_YES, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(JK_MEMO_NO, JK_MEMO_YES)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub

    Private Sub btnJKMemoNasi_Click(sender As Object, e As RoutedEventArgs) Handles btnJKMemo2.Click

        Dim sJK As String = "メモなし"
        If IsExistSearchTree(STR_TREEPAUSE & sJK) = True Then
            Exit Sub
        End If
        If JKMemo(False) <> 0 Then
            Dim s As String = AddSearchTree(ST_JOKEN.JokenKihonMemo, " AND " & JK_MEMO_NO, STR_TREEPAUSE & sJK)
            If s <> "" Then
                Call RefreshSQLhistory(JK_MEMO_YES, JK_MEMO_NO)
            End If
        Else
            Call RollbackSQLHistory()
        End If

    End Sub
#End Region

#Region "<<<< 基本検索 >>>>"
    Private Function JKKamoku(ByVal nCase As Integer) As Integer

        Dim nRecords As Integer = 0

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim bExist As Boolean = (-1 < IsExistJoken(ST_JOKEN.JokenKihonKamoku)) 'ADD CT2024
            MakeJokenKamoku(bExist, nCase)
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += IIf(bExist, 0, 1)
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKKamoku = nRecords
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function JKKatei(ByVal nCase As Integer) As Integer

        Dim nRecords As Integer = 0

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim bExist As Boolean = (-1 < IsExistJoken(ST_JOKEN.JokenKihonKatei)) 'ADD CT2024
            MakeJokenKatei(bExist, nCase)
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += IIf(bExist, 0, 1)
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKKatei = nRecords
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function JKShiken(ByVal nCase As Integer) As Integer

        Dim nRecords As Integer = 0

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim bExist As Boolean = (-1 < IsExistJoken(ST_JOKEN.JokenKihonHontsui)) 'ADD CT2024
            MakeJokenShiken(bExist, nCase)
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += IIf(bExist, 0, 1)
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKShiken = nRecords
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function JKMemo(ByVal bAriNashi As Boolean) As Integer

        Dim nRecords As Integer = 0

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim bExist As Boolean = (-1 < IsExistJoken(ST_JOKEN.JokenKihonMemo)) 'ADD CT2024
            MakeJokenMemo(bExist, bAriNashi)
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += IIf(bExist, 0, 1)
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKMemo = nRecords
            Me.Cursor = Nothing
        End Try

    End Function
#End Region

#Region "<<<< 問題内容（旧課程）検索 イベント処理 >>>>"
    Private Sub lboxJKDaibunrui_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lboxJKDaibunrui.SelectionChanged

        Dim sSQL As String = ""

        Try
            '大分類を複数選択している場合、下のレベルは選択不可
            lboxJKCyubunrui.Items.Clear()
            lboxJKSyoubunrui.Items.Clear()
            Select Case lboxJKDaibunrui.SelectedItems.Count
                Case 1
                    lboxJKCyubunrui.IsEnabled = True
                    lboxJKSyoubunrui.IsEnabled = True
                Case Else
                    lboxJKCyubunrui.IsEnabled = False
                    lboxJKSyoubunrui.IsEnabled = False
                    Exit Sub
            End Select

            '大分類コードを得るSQL文を作成
            sSQL = "SELECT DaiBunruiCode FROM BunruiIndex WHERE BunruiName2 = '" & lboxJKDaibunrui.SelectedItem.ToString & "'"

            'SQL文を作成
            sSQL = "SELECT BunruiName2 FROM BunruiIndex WHERE Lebel=2 AND DaiBunruiCode = " & GetItemFromSQL(sSQL) & " ORDER BY BunruiCode"
            SetJKListBox(sSQL, lboxJKCyubunrui)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxJKDaibunrui_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles lboxJKDaibunrui.MouseUp

        Try
            If lboxJKDaibunrui.SelectedItem Is Nothing Then
                Call RemoveToolTip(lboxJKDaibunrui.ToolTip)
                Exit Sub
            End If
            If 1 <> lboxJKDaibunrui.SelectedItems.Count Then
                Call RemoveToolTip(lboxJKDaibunrui.ToolTip)
                Exit Sub
            End If

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                Dim sSQL As String = "SELECT Hint FROM BunruiIndex WHERE BunruiName2 = '" & lboxJKDaibunrui.SelectedItem.ToString & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim sHint As String = dtSet.Tables(0).Rows(0).Item(0).ToString
                    If sHint <> "" Then
                        With pv_tooltipItemHint
                            .Content = sHint
                            .Visibility = Visibility.Visible
                            .IsOpen = True
                        End With
                        lboxJKDaibunrui.ToolTip = pv_tooltipItemHint
                    Else
                        Call RemoveToolTip(lboxJKDaibunrui.ToolTip)
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxJKDaibunrui_MouseLeave(sender As Object, e As MouseEventArgs) Handles lboxJKDaibunrui.MouseLeave
        Debug.WriteLine("lboxJKDaibunrui_MouseLeave")
        Call RemoveToolTip(lboxJKDaibunrui.ToolTip)
    End Sub

    Private Sub lboxJKCyubunrui_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lboxJKCyubunrui.SelectionChanged

        Dim sSQL As String = ""

        Try
            '中分類を複数選択している場合、下のレベルは選択不可
            lboxJKSyoubunrui.Items.Clear()
            Select Case lboxJKCyubunrui.SelectedItems.Count
                Case 1
                    lboxJKSyoubunrui.IsEnabled = True
                Case Else
                    lboxJKSyoubunrui.IsEnabled = False
                    Exit Sub
            End Select

            '中分類コードを得るSQL文を作成
            sSQL = "SELECT ChuBunruiCode FROM BunruiIndex WHERE BunruiName2 = '" & lboxJKCyubunrui.SelectedItem.ToString & "'"

            'SQL文を作成
            sSQL = "SELECT BunruiName2 FROM BunruiIndex WHERE Lebel=1 AND ChuBunruiCode = " & GetItemFromSQL(sSQL) & " ORDER BY BunruiCode"
            SetJKListBox(sSQL, lboxJKSyoubunrui)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxJKCyubunrui_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles lboxJKCyubunrui.MouseUp

        Try
            If lboxJKCyubunrui.SelectedItem Is Nothing Then
                Call RemoveToolTip(lboxJKCyubunrui.ToolTip)
                Exit Sub
            End If
            If 1 <> lboxJKCyubunrui.SelectedItems.Count Then
                Call RemoveToolTip(lboxJKCyubunrui.ToolTip)
                Exit Sub
            End If

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                Dim sSQL As String = "SELECT Hint FROM BunruiIndex WHERE BunruiName2 = '" & lboxJKCyubunrui.SelectedItem.ToString & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim sHint As String = dtSet.Tables(0).Rows(0).Item(0).ToString
                    If sHint <> "" Then
                        With pv_tooltipItemHint
                            .Content = sHint
                            .Visibility = Visibility.Visible
                            .IsOpen = True
                        End With
                        lboxJKCyubunrui.ToolTip = pv_tooltipItemHint
                    Else
                        Call RemoveToolTip(lboxJKCyubunrui.ToolTip)
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxJKCyubunrui_MouseLeave(sender As Object, e As MouseEventArgs) Handles lboxJKCyubunrui.MouseLeave
        Debug.WriteLine("lboxJKCyubunrui_MouseLeave")
        Call RemoveToolTip(lboxJKCyubunrui.ToolTip)
    End Sub

    Private Sub lboxJKSyoubunrui_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles lboxJKSyoubunrui.MouseUp

        Try
            If lboxJKSyoubunrui.SelectedItem Is Nothing Then
                Call RemoveToolTip(lboxJKSyoubunrui.ToolTip)
                Exit Sub
            End If
            If 1 <> lboxJKSyoubunrui.SelectedItems.Count Then
                Call RemoveToolTip(lboxJKSyoubunrui.ToolTip)
                Exit Sub
            End If

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                Dim sSQL As String = "SELECT Hint FROM BunruiIndex WHERE BunruiName2 = '" & lboxJKSyoubunrui.SelectedItem.ToString & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim sHint As String = dtSet.Tables(0).Rows(0).Item(0).ToString
                    If sHint <> "" Then
                        With pv_tooltipItemHint
                            .Content = sHint
                            .Visibility = Visibility.Visible
                            .IsOpen = True
                        End With
                        lboxJKSyoubunrui.ToolTip = pv_tooltipItemHint
                    Else
                        Call RemoveToolTip(lboxJKSyoubunrui.ToolTip)
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxJKSyoubunrui_MouseLeave(sender As Object, e As MouseEventArgs) Handles lboxJKSyoubunrui.MouseLeave
        Debug.WriteLine("lboxJKSyoubunrui_MouseLeave")
        Call RemoveToolTip(lboxJKSyoubunrui.ToolTip)
    End Sub

    Private Sub btnJKMondaiNaiyou_Click(sender As Object, e As RoutedEventArgs) Handles btnJKMondaiNaiyou.Click

        Dim sWord() As String = Nothing
        Dim sSetWord As String = ""
        Dim bNOT As Boolean = chkJKMondaiNaiyouNot.IsChecked
        Dim sWhere As String = ""

        Try
            '大分類の選択数に応じて検索方法を変更
            Select Case lboxJKDaibunrui.SelectedItems.Count
                Case 0
                    Exit Sub
                Case 1
                    '中分類の選択数に応じて検索方法を変更
                    Select Case lboxJKCyubunrui.SelectedItems.Count
                        Case 0                                                      '条件：大分類（単一）
                            ReDim sWord(0)
                            sWord(0) = lboxJKDaibunrui.SelectedItem.ToString
                            sSetWord = IIf(bNOT, STR_TREENOT, "") & sWord(0) & IIf(bNOT, STR_TREENOTEND, "")
                            If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                                Exit Sub
                            End If
                            If JKMondaiNaiyou(sWord, 1, bNOT, sWhere) <> 0 Then
                                Call AddSearchTree(ST_JOKEN.JokenNaiyouOldDai, sWhere, STR_TREEPAUSE & sSetWord)
                            Else
                                Call RollbackSQLHistory()
                            End If
                        Case 1
                            '小分類の選択数に応じて検索方法を変更
                            Select Case lboxJKSyoubunrui.SelectedItems.Count
                                Case 0                                              '条件：中分類（単一）
                                    ReDim sWord(0)
                                    sWord(0) = lboxJKCyubunrui.SelectedItem.ToString
                                    sSetWord = IIf(bNOT, STR_TREENOT, "") & sWord(0) & IIf(bNOT, STR_TREENOTEND, "")
                                    If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                                        Exit Sub
                                    End If
                                    If JKMondaiNaiyou(sWord, 2, bNOT, sWhere) <> 0 Then
                                        Call AddSearchTree(ST_JOKEN.JokenNaiyouOldChu, sWhere, STR_TREEPAUSE & sSetWord)
                                    Else
                                        Call RollbackSQLHistory()
                                    End If
                                Case 1                                              '条件：小分類（単一）
                                    ReDim sWord(0)
                                    sWord(0) = lboxJKSyoubunrui.SelectedItem.ToString
                                    sSetWord = IIf(bNOT, STR_TREENOT, "") & sWord(0) & IIf(bNOT, STR_TREENOTEND, "")
                                    If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                                        Exit Sub
                                    End If
                                    If JKMondaiNaiyou(sWord, 3, bNOT, sWhere) <> 0 Then
                                        Call AddSearchTree(ST_JOKEN.JokenNaiyouOldSho, sWhere, STR_TREEPAUSE & sSetWord)
                                    Else
                                        Call RollbackSQLHistory()
                                    End If
                                Case Else                                           '条件：小分類（複数）
                                    ReDim sWord(lboxJKSyoubunrui.SelectedItems.Count - 1)
                                    sSetWord = ""
                                    For nIndex As Integer = LBound(sWord) To UBound(sWord)
                                        sWord(nIndex) = lboxJKSyoubunrui.SelectedItems(nIndex).ToString
                                        sSetWord &= sWord(nIndex) & IIf(nIndex < UBound(sWord), STR_TREEORSEP, "")
                                    Next
                                    sSetWord = IIf(bNOT, STR_TREENOT, "") & sSetWord & IIf(bNOT, STR_TREENOTEND, "")
                                    If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                                        Exit Sub
                                    End If
                                    If JKMondaiNaiyou(sWord, 3, bNOT, sWhere) <> 0 Then
                                        Call AddSearchTree(ST_JOKEN.JokenNaiyouOldSho, sWhere, STR_TREEPAUSE & sSetWord)
                                    Else
                                        Call RollbackSQLHistory()
                                    End If
                            End Select
                        Case Else                                                   '条件：中分類（複数）
                            ReDim sWord(lboxJKCyubunrui.SelectedItems.Count - 1)
                            sSetWord = ""
                            For nIndex As Integer = LBound(sWord) To UBound(sWord)
                                sWord(nIndex) = lboxJKCyubunrui.SelectedItems(nIndex).ToString
                                sSetWord &= sWord(nIndex) & IIf(nIndex < UBound(sWord), STR_TREEORSEP, "")
                            Next
                            sSetWord = IIf(bNOT, STR_TREENOT, "") & sSetWord & IIf(bNOT, STR_TREENOTEND, "")
                            If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                                Exit Sub
                            End If
                            If JKMondaiNaiyou(sWord, 2, bNOT, sWhere) <> 0 Then
                                Call AddSearchTree(ST_JOKEN.JokenNaiyouOldChu, sWhere, STR_TREEPAUSE & sSetWord)
                            Else
                                Call RollbackSQLHistory()
                            End If
                    End Select
                Case Else                                                           '条件：大分類（複数）
                    ReDim sWord(lboxJKDaibunrui.SelectedItems.Count - 1)
                    sSetWord = ""
                    For nIndex As Integer = LBound(sWord) To UBound(sWord)
                        sWord(nIndex) = lboxJKDaibunrui.SelectedItems(nIndex).ToString
                        sSetWord &= sWord(nIndex) & IIf(nIndex < UBound(sWord), STR_TREEORSEP, "")
                    Next
                    sSetWord = IIf(bNOT, STR_TREENOT, "") & sSetWord & IIf(bNOT, STR_TREENOTEND, "")
                    If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                        Exit Sub
                    End If
                    If JKMondaiNaiyou(sWord, 1, bNOT, sWhere) <> 0 Then
                        Call AddSearchTree(ST_JOKEN.JokenNaiyouOldDai, sWhere, STR_TREEPAUSE & sSetWord)
                    Else
                        Call RollbackSQLHistory()
                    End If
            End Select

            Debug.WriteLine("問題内容（旧課程） [" & sSetWord & "]")

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< 問題内容（旧課程）検索 >>>>"
    Private Function JKMondaiNaiyou(ByVal sWord() As String, ByVal nCase As Integer, ByVal bNOT As Boolean, ByRef sWhere As String) As Integer

        Dim nRecords As Integer = 0
        Dim sSQL As String = ""

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            Dim sCode(UBound(sWord)) As String
            For nIndex As Integer = LBound(sCode) To UBound(sCode)
                sSQL = "SELECT BunruiCode FROM BunruiIndex WHERE BunruiName2 = '" & sWord(nIndex) & "'"
                sCode(nIndex) = GetItemFromSQL(sSQL)
            Next
            sWhere = MakeJokenBunrui(sCode, nCase, bNOT)
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += 1
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKMondaiNaiyou = nRecords
            Me.Cursor = Nothing
        End Try

    End Function

    Private Function GetItemFromSQL(ByVal sSQL As String) As String

        GetItemFromSQL = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始
                oleCn.ConnectionString = CreateDBConnStr()

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    With dtSet.Tables(0)
                        If 0 < .Rows.Count Then
                            GetItemFromSQL = .Rows(0).Item(0).ToString & ""
                        End If
                    End With

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Sub SetDaibunruiWord()

        Dim sSQL As String = ""

        Try
            sSQL = "SELECT BunruiName2 "
            sSQL &= "FROM BunruiIndex "
            sSQL &= "WHERE Lebel=3 "
            sSQL &= "ORDER BY BunruiCode"

            lboxJKCyubunrui.Items.Clear()
            lboxJKSyoubunrui.Items.Clear()

            lboxJKDaibunrui.IsEnabled = True
            lboxJKCyubunrui.IsEnabled = True
            lboxJKSyoubunrui.IsEnabled = True
            SetJKListBox(sSQL, lboxJKDaibunrui)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub SetJKListBox(ByVal sSQL As String, ByVal lboxJK As ListBox)

        Dim nRecords As Integer = 0

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始
                oleCn.ConnectionString = CreateDBConnStr()

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    nRecords = dtSet.Tables(0).Rows.Count
                    'Try
                    '    lboxJK.Text = ""
                    'Catch ex As Exception
                    'End Try
                    lboxJK.Items.Clear()
                    If 0 < nRecords Then
                        For nCount As Integer = 0 To nRecords - 1
                            lboxJK.Items.Add(dtSet.Tables(0).Rows(nCount).Item(0).ToString)
                        Next
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            If InStr(Err.Description, "DB_SEC_E_AUTH_FAILED") Then
            Else
                MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
            End If
        End Try

    End Sub
#End Region

#Region "<<<< 問題内容（新課程）検索 イベント処理 >>>>"
    Private Sub rdoJKKamoku1_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku1.Checked
        Call JKNewBunruiList("1") '1000番台
    End Sub

    Private Sub rdoJKKamoku2_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku2.Checked
        Call JKNewBunruiList("2") '2000番台
    End Sub

    Private Sub rdoJKKamoku3_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku3.Checked
        Call JKNewBunruiList("3") '3000番台
    End Sub

    Private Sub rdoJKKamoku4_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku4.Checked
        Call JKNewBunruiList("4") '4000番台
    End Sub

    Private Sub rdoJKKamoku5_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku5.Checked
        Call JKNewBunruiList("9") '9000番台
    End Sub

    Private Sub rdoJKKamoku6_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku6.Checked
        Call JKNewBunruiList("6") '6000番台
    End Sub

    Private Sub rdoJKKamoku7_Checked(sender As Object, e As RoutedEventArgs) Handles rdoJKKamoku7.Checked
        Call JKNewBunruiList("5") '5000番台
    End Sub

    Private Sub lboxJKNewMondai_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles lboxJKNewMondai.MouseUp

        Try
            If lboxJKNewMondai.SelectedItem Is Nothing Then
                Call RemoveToolTip(lboxJKNewMondai.ToolTip)
                Exit Sub
            End If
            If 1 <> lboxJKNewMondai.SelectedItems.Count Then
                Call RemoveToolTip(lboxJKNewMondai.ToolTip)
                Exit Sub
            End If

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                Dim sSQL As String = "SELECT Hint FROM BunruiIndex WHERE BunruiName2 = '" & lboxJKNewMondai.SelectedItem.Content.ToString & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim sHint As String = dtSet.Tables(0).Rows(0).Item(0).ToString
                    If sHint <> "" Then
                        With pv_tooltipItemHint
                            .Content = sHint
                            .Visibility = Visibility.Visible
                            .IsOpen = True
                        End With
                        lboxJKNewMondai.ToolTip = pv_tooltipItemHint
                    Else
                        Call RemoveToolTip(lboxJKNewMondai.ToolTip)
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub lboxJKNewMondai_MouseLeave(sender As Object, e As MouseEventArgs) Handles lboxJKNewMondai.MouseLeave
        Debug.WriteLine("lboxJKNewMondai_MouseLeave")
        Call RemoveToolTip(lboxJKNewMondai.ToolTip)
    End Sub

    Private Sub btnJKNewMondaiNaiyo_Click(sender As Object, e As RoutedEventArgs) Handles btnJKNewMondaiNaiyo.Click

        Dim sWord() As String
        Dim sCode() As String
        Dim sSetWord As String = ""
        Dim bNOT As Boolean = chkJKNewMondaiNaiyouNot.IsChecked
        Dim sWhere As String = ""

        '選択数に応じて検索方法を変更する
        If lboxJKNewMondai.Items.Count < 1 Then
            Exit Sub
        End If
        Select Case lboxJKNewMondai.SelectedItems.Count
            Case 0
                'Exit Sub
                ReDim sWord(0)
                ReDim sCode(0)
                sWord(0) = nJKNewBunruiListName(0)
                sCode(0) = nJKNewBunruiListCode(0)
                sSetWord = IIf(bNOT, STR_TREENOT, "") & sWord(0) & IIf(bNOT, STR_TREENOTEND, "")
                If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                    Exit Sub
                End If
                If JKNewMondaiNaiyou(sCode, bNOT, sWhere) <> 0 Then
                    Call AddSearchTree(ST_JOKEN.JokenNaiyouNew, sWhere, STR_TREEPAUSE & sSetWord, sCode)
                Else
                    Call RollbackSQLHistory()
                End If
            Case 1
                ReDim sWord(0)
                ReDim sCode(0)
                sWord(0) = nJKNewBunruiListName(lboxJKNewMondai.SelectedIndex)
                sCode(0) = nJKNewBunruiListCode(lboxJKNewMondai.SelectedIndex)
                sSetWord = IIf(bNOT, STR_TREENOT, "") & sWord(0) & IIf(bNOT, STR_TREENOTEND, "")
                If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                    Exit Sub
                End If
                If JKNewMondaiNaiyou(sCode, bNOT, sWhere) <> 0 Then
                    Call AddSearchTree(ST_JOKEN.JokenNaiyouNew, sWhere, STR_TREEPAUSE & sSetWord, sCode)
                Else
                    Call RollbackSQLHistory()
                End If
            Case Else
                ReDim sWord(lboxJKNewMondai.SelectedItems.Count - 1)
                ReDim sCode(lboxJKNewMondai.SelectedItems.Count - 1)
                sSetWord = ""
                Dim n As Integer = 0
                For nIndex As Integer = 0 To lboxJKNewMondai.Items.Count - 1
                    If CType(lboxJKNewMondai.Items.Item(nIndex), ListBoxItem).IsSelected Then
                        sWord(n) = nJKNewBunruiListName(nIndex)
                        sCode(n) = nJKNewBunruiListCode(nIndex)
                        sSetWord &= sWord(n) & IIf(n < UBound(sWord), STR_TREEORSEP, "")
                        n += 1
                        If n > UBound(sWord) Then
                            Exit For
                        End If
                    End If
                Next
                sSetWord = IIf(bNOT, STR_TREENOT, "") & sSetWord & IIf(bNOT, STR_TREENOTEND, "")
                If IsExistSearchTree(STR_TREEPAUSE & sSetWord) = True Then
                    Exit Sub
                End If
                If JKNewMondaiNaiyou(sCode, bNOT, sWhere) <> 0 Then
                    Call AddSearchTree(ST_JOKEN.JokenNaiyouNew, sWhere, STR_TREEPAUSE & sSetWord, sCode)
                Else
                    Call RollbackSQLHistory()
                End If
        End Select

        Debug.WriteLine("問題内容検索（新分類） [" & sSetWord & "]")

    End Sub
#End Region

#Region "<<<< 問題内容（新課程）検索 >>>>"
    Dim nJKNewBunruiListLevel() As Integer = Nothing
    Dim nJKNewBunruiListCode() As Integer = Nothing
    Dim nJKNewBunruiListName() As String = Nothing
    Private Sub JKNewBunruiList(ByVal sBunrui As String)

        Dim nRecords As Integer = 0
        Dim sSQL As String = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                sSQL = "SELECT BunruiName2, Lebel, BunruiCode, BunruiName FROM BunruiIndex WHERE MID(CSTR(BunruiCode), 1, 1) = '" & sBunrui & "' ORDER BY BunruiCode"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    nRecords = dtSet.Tables(0).Rows.Count

                    ReDim nJKNewBunruiListLevel(nRecords - 1)
                    ReDim nJKNewBunruiListCode(nRecords - 1)
                    ReDim nJKNewBunruiListName(nRecords - 1)

                    lboxJKNewMondai.Items.Clear()
                    If 0 < nRecords Then
                        For nCount As Integer = 0 To nRecords - 1
                            With dtSet.Tables(0).Rows.Item(nCount)
                                nJKNewBunruiListLevel(nCount) = .Item(1)
                                nJKNewBunruiListCode(nCount) = .Item(2)
                                nJKNewBunruiListName(nCount) = .Item(3).ToString
                                Dim item As New ListBoxItem
                                item.Content = .Item(0).ToString
                                Select Case nJKNewBunruiListLevel(nCount)
                                    Case 4
                                        item.Background = Brushes.Yellow
                                    Case 3
                                        item.Background = Brushes.SkyBlue
                                    Case 2
                                        item.Background = Brushes.LightGray
                                    Case Else
                                        If 0 < CTUserSettings.Instance.darkMode Then
                                            item.Background = Brushes.WhiteSmoke
                                        Else
                                            item.Background = Brushes.White
                                        End If
                                        'item.Background = Brushes.White
                                End Select
                                lboxJKNewMondai.Items.Add(item)
                            End With
                        Next
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Function JKNewMondaiNaiyou(ByVal sCode() As String, ByRef bNOT As Boolean, ByRef sWhere As String) As Integer

        Dim nRecords As Integer = 0

        Try
            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            sWhere = MakeJokenBunruiNew(sCode, bNOT)
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += 1
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKNewMondaiNaiyou = nRecords
            Me.Cursor = Nothing
        End Try

    End Function
#End Region

#Region "<<<< フリーワード検索 イベント処理 >>>>"
    Private Sub rdoHidukeJun_Checked(sender As Object, e As RoutedEventArgs) Handles rdoHidukeJun.Checked
        Call SetKeyword()
    End Sub

    Private Sub rdo50OnJun_Checked(sender As Object, e As RoutedEventArgs) Handles rdo50OnJun.Checked
        Call SetKeyword()
    End Sub

    Private Sub btnGo_Click(sender As Object, e As RoutedEventArgs) Handles btnGo.Click
        Call ZenbunKensaku()
    End Sub

    Private Sub btnGoHelp_Click(sender As Object, e As RoutedEventArgs) Handles btnGoHelp.Click

        Try
            Dim sHelpFile As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, "Files", "search_tips.html")
            If Not System.IO.File.Exists(sHelpFile) Then
                MessageBox.Show("ヘルプファイルが見つかりません" & vbNewLine & vbNewLine & sHelpFile,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            Else
                Try
                    Process.Start(sHelpFile)
                Catch ex As Exception
                End Try
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub btnJKOption_Click(sender As Object, e As RoutedEventArgs) Handles btnJKOption.Click

        Try
            Dim optJK As New JKOptionWindow(pv_sJKOptionKEYWORD1,
                                            pv_sJKOptionKEYWORD2,
                                            pv_sJKOptionKEYWORD3,
                                            pv_sJKOptionKEYWORD4)

            With optJK
                .Owner = Me
                .ShowDialog()
                If "" = .sResult Then
                    pv_sJKOptionKEYWORD1 = ""
                    pv_sJKOptionKEYWORD2 = ""
                    pv_sJKOptionKEYWORD3 = ""
                    pv_sJKOptionKEYWORD4 = ""
                    Exit Sub
                End If
                pv_sJKOptionKEYWORD1 = .sJK1
                pv_sJKOptionKEYWORD2 = .sJK2
                pv_sJKOptionKEYWORD3 = .sJK3
                pv_sJKOptionKEYWORD4 = .sNOT
                cboFreeWord.Text = .sResult
            End With

            If ZenbunKensaku() Then
                pv_sJKOptionKEYWORD1 = ""
                pv_sJKOptionKEYWORD2 = ""
                pv_sJKOptionKEYWORD3 = ""
                pv_sJKOptionKEYWORD4 = ""
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub cboFreeWord_PreviewKeyDown(sender As Object, e As KeyEventArgs) Handles cboFreeWord.PreviewKeyDown

        Try
            If e.Key = Key.Enter Then
                e.Handled = True
                Call ZenbunKensaku()
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< フリーワード検索 >>>>"
    Private Function ZenbunKensaku() As Boolean

        ZenbunKensaku = False
        Dim sWhere As String = ""

        Try
            Dim sErrMsg As String = ""
            Dim sErrCode As String = ""
            Dim sExcludeL As String = ""
            Dim sExcludeR As String = ""

            Me.Focus()
            Call PlaySoundFile(SOUND_SEARCH)

            Dim sFreeWord As String = Trim(cboFreeWord.Text.Replace("　", " "))
            Do While 0 < InStr(sFreeWord, "  ", CompareMethod.Text)
                sFreeWord = sFreeWord.Replace("  ", " ")
            Loop
            sFreeWord = sFreeWord.Replace(ChrW(&H201C), """") '全角の「"」を半角にする
            sFreeWord = sFreeWord.Replace(ChrW(&H201D), """") '全角の「"」を半角にする
            cboFreeWord.Text = sFreeWord
            If (sFreeWord = "") Or (sFreeWord = """""") Then
                Exit Function
            End If

            Dim sSetWord As String = STR_TREEPAUSE
            Dim sPhrase() As String = Nothing
            Dim sPhraseJoin() As String = Nothing
            Erase sPhrase
            Erase sPhraseJoin

            If rdoMondai.IsChecked = True Then

                Dim sWord() As String = Split(sFreeWord, " ", , CompareMethod.Text)

                If ("""" = Microsoft.VisualBasic.Left(sFreeWord, 1)) And
                   ("""" = Microsoft.VisualBasic.Right(sFreeWord, 1)) Then

                    '複数フレーズに対応したので書式チェック
                    'TODO:修正時には RichTextBoxExLib.Keyword() も同様に修正すること
                    Do
                        '"a" or "b" or "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sPhraseJoin(1) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        '"a" and "b" and "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" +""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" +""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sPhraseJoin(1) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        '"a" and "b" or "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sPhraseJoin(1) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        '"a" or "b" and "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" +""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sPhraseJoin(1) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        '"a" or "b"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        '"a" and "b"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        '"a"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+""$") Then
                            sFreeWord = ""
                            For n As Integer = LBound(sWord) To UBound(sWord)
                                sFreeWord &= sWord(n) & " "
                            Next
                            Exit Do
                        End If
                        If 6 < (sFreeWord.Length - sFreeWord.Replace("""", "").Length) Then
                            MessageBox.Show(MSG_ERR_046, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        Else
                            MessageBox.Show(MSG_ERR_047, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        End If
                        Exit Function
                    Loop While False
                    If sFreeWord <> "" Then
                        sFreeWord = Trim(sFreeWord)
                    Else
                        For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                            sPhrase(n) = Trim(sPhrase(n))
                        Next
                    End If

                    '---- チェックモジュール ----
                    'Dim debugString As String
                    'debugString = "sFreeWord      [" & sFreeWord & "]" & vbCrLf
                    'For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                    '    debugString &= "sPhrase(" & n & ")     [" & sPhrase(n) & "]" & vbCrLf
                    'Next
                    'For n As Integer = LBound(sPhraseJoin) To UBound(sPhraseJoin)
                    '    debugString &= "sPhraseJoin(" & n & ") [" & sPhraseJoin(n) & "]" & vbCrLf
                    'Next
                    'MsgBox(debugString)
                    'Exit Function
                    '---- チェックモジュール ----

                    '英語のフレーズ検索の場合、全角文字に制限を加える
                    If MY_SUBJECT_CODE = "E" Then
                        If sFreeWord <> "" Then
                            If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord.Substring(1, sFreeWord.Length - 2), SEARCH_THROW_CHAR) Then
                                MessageBox.Show(MSG_ERR_048, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Function
                            End If
                        Else
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                If System.Text.RegularExpressions.Regex.IsMatch(sPhrase(n).Substring(1, sPhrase(n).Length - 2), SEARCH_THROW_CHAR) Then
                                    MessageBox.Show(MSG_ERR_048, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                    Exit Function
                                End If
                            Next
                        End If
                    End If

                ElseIf (("""" = Microsoft.VisualBasic.Right(sFreeWord, 1)) And ("-" = Microsoft.VisualBasic.Left(sFreeWord, 1))) Or
                       (("""" = Microsoft.VisualBasic.Left(sFreeWord, 1)) And ("""" <> Microsoft.VisualBasic.Right(sFreeWord, 1))) Then

                    '除外付き複数フレーズに対応したので書式チェック
                    Do
                        ' "a" or "b" or "c" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Oo][Rr] *""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sPhraseJoin(1) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' "a" and "b" and "c" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *-[^ ""]+$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *-[^ ""]+$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" +""[^""]+"" *-[^ ""]+$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" +""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sPhraseJoin(1) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' "a" and "b" or "c" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Oo][Rr] *""[^""]+"" *-[^ ""]+$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" *[Oo][Rr] *""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sPhraseJoin(1) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' "a" or "b" and "c" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *-[^ ""]+$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" +""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sPhraseJoin(1) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' "a" or "b" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Oo][Rr] *""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' "a" and "b" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *-[^ ""]+$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" +""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' "a" -d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^""[^""]+"" *-[^ ""]+$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            nPosS = sFreeWord.IndexOf("""", nPosS)
                            nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                            nPosS = nPosE + 1
                            sExcludeR = sFreeWord.Substring(sFreeWord.IndexOf("-", nPosS) + 1)
                            sFreeWord = ""
                            For n As Integer = LBound(sWord) To UBound(sWord)
                                sFreeWord &= sWord(n) & " "
                            Next
                            sFreeWord = sFreeWord.Substring(0, nPosS)
                            Exit Do
                        End If
                        ' -d "a" or "b" or "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sPhraseJoin(1) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' -d "a" and "b" and "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" +""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" +""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" +""[^""]+"" +""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sPhraseJoin(1) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' -d "a" and "b" or "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" +""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sPhraseJoin(1) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' -d "a" or "b" and "c"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Oo][Rr] *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Oo][Rr] *""[^""]+"" +""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(2)
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sPhraseJoin(1) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' -d "a" or "b"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Oo][Rr] *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(1)
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_OR
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' -d "a" and "b"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" *[Aa][Nn][Dd] *""[^""]+""$") Or
                           System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+"" +""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            ReDim sPhrase(1)
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                nPosS = sFreeWord.IndexOf("""", nPosS)
                                nPosE = sFreeWord.IndexOf("""", nPosS + 1)
                                sPhrase(n) = sFreeWord.Substring(nPosS, nPosE - nPosS + 1)
                                nPosS = nPosE + 1
                            Next
                            ReDim sPhraseJoin(UBound(sPhrase) - 1)
                            sPhraseJoin(0) = JK_PHRASE_AND
                            sFreeWord = ""
                            Exit Do
                        End If
                        ' -d "a"
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+ *""[^""]+""$") Then
                            Dim nPosS As Integer = 0
                            Dim nPosE As Integer = 0
                            sExcludeL = sFreeWord.Substring(1, sFreeWord.IndexOf(" ") - 1)
                            sFreeWord = ""
                            For n As Integer = LBound(sWord) + 1 To UBound(sWord)
                                sFreeWord &= sWord(n) & " "
                            Next
                            Exit Do
                        End If
                        If 6 < (sFreeWord.Length - sFreeWord.Replace("""", "").Length) Then
                            MessageBox.Show(MSG_ERR_046, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        Else
                            MessageBox.Show(MSG_ERR_047, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        End If
                        Exit Function
                    Loop While False
                    If sFreeWord <> "" Then
                        sFreeWord = Trim(sFreeWord)
                    Else
                        For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                            sPhrase(n) = Trim(sPhrase(n))
                        Next
                    End If

                    '---- チェックモジュール ----
                    'Dim debugString As String
                    'debugString = "sFreeWord      [" & sFreeWord & "]" & vbCrLf
                    'For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                    '    debugString &= "sPhrase(" & n & ")     [" & sPhrase(n) & "]" & vbCrLf
                    'Next
                    'For n As Integer = LBound(sPhraseJoin) To UBound(sPhraseJoin)
                    '    debugString &= "sPhraseJoin(" & n & ") [" & sPhraseJoin(n) & "]" & vbCrLf
                    'Next
                    'MsgBox(debugString)
                    'Exit Function
                    '---- チェックモジュール ----

                    '英語のフレーズ検索の場合、全角文字に制限を加える
                    If MY_SUBJECT_CODE = "E" Then
                        If sFreeWord <> "" Then
                            If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord.Substring(1, sFreeWord.Length - 2), SEARCH_THROW_CHAR) Then
                                MessageBox.Show(MSG_ERR_048, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                Exit Function
                            End If
                        Else
                            For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                                If System.Text.RegularExpressions.Regex.IsMatch(sPhrase(n).Substring(1, sPhrase(n).Length - 2), SEARCH_THROW_CHAR) Then
                                    MessageBox.Show(MSG_ERR_048, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                                    Exit Function
                                End If
                            Next
                        End If
                    End If

                ElseIf ("-" = Microsoft.VisualBasic.Left(sFreeWord, 1)) And ("""" <> Microsoft.VisualBasic.Right(sFreeWord, 1)) Then

                    'NOT項目だけの書式チェック
                    Do
                        '-d
                        If System.Text.RegularExpressions.Regex.IsMatch(sFreeWord, "^-[^ ""]+$") Then
                            sExcludeL = sFreeWord.Substring(1)
                            sFreeWord = ""
                            Exit Do
                        End If
                        MessageBox.Show(MSG_ERR_047, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        Exit Function
                    Loop While False

                ElseIf (("""" = Microsoft.VisualBasic.Left(sFreeWord, 1)) And ("""" <> Microsoft.VisualBasic.Right(sFreeWord, 1))) Or
                       (("""" <> Microsoft.VisualBasic.Left(sFreeWord, 1)) And ("""" = Microsoft.VisualBasic.Right(sFreeWord, 1))) Then

                    MessageBox.Show(MSG_ERR_047, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    Exit Function

                Else

                    If MAX_JK_FREEWORD < sWord.Length Then
                        MessageBox.Show(MSG_ERR_049 & MAX_JK_FREEWORD & MSG_ERR_050, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                        Exit Function
                    End If

                End If

                sSetWord &= STR_TREEFREEMONDAI

            ElseIf rdoMemo.IsChecked = True Then

                sSetWord &= STR_TREEFREEMEMO

            ElseIf rdoBunrui.IsChecked = True Then

                sSetWord &= STR_TREEFREEBUNRUI

            End If

            If sFreeWord <> "" Then
                sSetWord &= IIf("" <> sExcludeL, "-" & sExcludeL & " ", "") & sFreeWord & IIf("" <> sExcludeR, " -" & sExcludeR, "") & STR_TREEFREEEND
            ElseIf sPhrase Is Nothing Then
                sSetWord &= IIf("" <> sExcludeL, "-" & sExcludeL, "")
                sSetWord &= IIf("" <> sExcludeR, "-" & sExcludeR, "")
                sSetWord &= STR_TREEFREEEND
            Else
                sSetWord &= IIf("" <> sExcludeL, "-" & sExcludeL & " ", "")
                For n As Integer = LBound(sPhrase) To UBound(sPhrase) - 1
                    sSetWord &= (sPhrase(n) & " " & sPhraseJoin(n) & " ")
                Next
                sSetWord &= sPhrase(UBound(sPhrase)) & IIf("" <> sExcludeR, " -" & sExcludeR, "") & STR_TREEFREEEND
            End If

            If IsExistSearchTree(sSetWord) = True Then
                Exit Function
            End If
            InsertKeyword()
            sErrCode = DelKeyIndex(sErrMsg)
            Call SetKeyword()
            If rdoMemo.IsChecked = True Then            'メモ・備考検索
                If JKFreeWord(1, sFreeWord, sWhere) <> 0 Then
                    Call AddSearchTree(ST_JOKEN.JokenFreeword, sWhere, sSetWord)
                Else
                    Call RollbackSQLHistory()
                End If
            ElseIf rdoMondai.IsChecked = True Then      '問題検索
                If JKFreeWord(3, sFreeWord, sWhere, sPhrase, sPhraseJoin, sExcludeL, sExcludeR) <> 0 Then
                    Call AddSearchTree(ST_JOKEN.JokenFreeword, sWhere, sSetWord)
                Else
                    Call RollbackSQLHistory()
                End If
            ElseIf rdoBunrui.IsChecked = True Then      '検索分類名検索
                If JKFreeWord(4, sFreeWord, sWhere) <> 0 Then
                    Call AddSearchTree(ST_JOKEN.JokenFreeword, sWhere, sSetWord)
                Else
                    Call RollbackSQLHistory()
                End If
            End If

            ZenbunKensaku = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function JKFreeWord(ByVal nCase As Integer, ByRef sFreeWord As String, ByRef sWhere As String,
                                Optional ByRef sPhrase() As String = Nothing,
                                Optional ByRef sPhraseJoin() As String = Nothing,
                                Optional ByVal sExcludeL As String = "",
                                Optional ByVal sExcludeR As String = "") As Integer

        Dim nRecords As Integer = 0

        Try
            Me.Cursor = Cursors.Wait
            Call DoEvents()

            If sFreeWord <> "" Then
                sWhere = MakeJokenWord(nCase, sFreeWord, Nothing, Nothing, sExcludeL, sExcludeR, chkMetaCharAsterisk.IsChecked)
            Else
                sWhere = MakeJokenWord(nCase, sFreeWord, sPhrase, sPhraseJoin, sExcludeL, sExcludeR, chkMetaCharAsterisk.IsChecked)
            End If
            nRecords = GetRecords()
            ShowRecCount()
            If 0 < nRecords Then
                pb_nSearchTreeIndex += 1
            Else
                Me.Cursor = Nothing
                MessageBox.Show(MSG_ERR_001, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Warning)
            End If
            SetColorSearchTree(pb_nSearchTreeIndex)

        Catch ex As Exception
            Me.Cursor = Nothing
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            JKFreeWord = nRecords
            Me.Cursor = Nothing
        End Try

    End Function

    Private Sub SetKeyword()

        Dim sSQL As String = ""

        Try
            'データベースファイル名
            If pb_sIndexFilePath = "" Then
                Call GetDBFilePath()
            End If

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                sSQL = "SELECT KeyWord FROM KeyIndex "
                If rdoHidukeJun.IsChecked = True Then '日付順
                    sSQL &= "ORDER BY KeyDate DESC"
                Else                                  '五十音順
                    sSQL &= "ORDER BY KeyWord"
                End If

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim nRecords As Integer = dtSet.Tables(0).Rows.Count
                    cboFreeWord.Items.Clear()
                    If 0 < nRecords Then
                        For nCount As Integer = 0 To (nRecords - 1) Or (19 <= nCount)
                            cboFreeWord.Items.Add(dtSet.Tables(0).Rows(nCount).Item(0) & "")
                        Next
                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Private Sub InsertKeyword()

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                Dim sSQL As String = "SELECT KeyID FROM KeyIndex WHERE KeyWord = '" & Replace(Trim(cboFreeWord.Text), "'", "''", , , CompareMethod.Text) & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim sResult As String = ""

                    If dtSet.Tables(0).Rows.Count = 0 Then
                        SetKeyIndex(sResult)    'データがない場合Insert
                    Else
                        SetKeyDate(sResult)     'データがある場合KeyDateをUpdate
                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Function SetKeyDate(ByRef sResult As String) As String

        SetKeyDate = ""

        Try
            sResult = ""

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '更新SQL文を作成してレコードの更新
                Dim sSQL As String = "UPDATE KeyIndex" &
                                       " SET KeyDate = '" & Format(Now()) & "'" &
                                     " WHERE KeyWord = '" & Replace(Trim(cboFreeWord.Text), "'", "''", , , CompareMethod.Text) & "'"

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            sResult = Err.Description
            SetKeyDate = Err.Number
        End Try

    End Function

    Public Function SetKeyIndex(ByRef sResult As String) As String

        SetKeyIndex = ""

        Try
            sResult = ""

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '挿入SQL文を作成してレコードの挿入
                Dim nID As Integer = GetMaxKeyID()
                Dim sSQL As String = "INSERT INTO KeyIndex VALUES(" & nID.ToString & ",'" & Replace(Trim(cboFreeWord.Text), "'", "''", , , CompareMethod.Text) & "','" & Format(Now()) & "')"

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    oleCmd.ExecuteNonQuery()

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            sResult = Err.Description
            SetKeyIndex = Err.Number
        End Try

    End Function

    Public Function GetMaxKeyID() As Integer

        GetMaxKeyID = 0

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter("SELECT MAX(KeyID) FROM KeyIndex ", oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    If dtSet.Tables(0).Rows(0).Item(0) & "" = "" Then
                        GetMaxKeyID = 1
                    Else
                        GetMaxKeyID = dtSet.Tables(0).Rows(0).Item(0) + 1
                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Private Function DelKeyIndex(ByRef sResult As String) As String

        Dim sSQL As String = ""

        DelKeyIndex = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                sSQL = "SELECT KeyID FROM KeyIndex ORDER BY KeyDate"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    Dim nRecords As Integer = dtSet.Tables(0).Rows.Count
                    Const MAX_FREEWORD As Integer = 20
                    If MAX_FREEWORD < nRecords Then
                        Dim nCount As Integer = 0
                        Do
                            sSQL = "DELETE FROM KeyIndex WHERE KeyID = " & dtSet.Tables(0).Rows(nCount).Item(0).ToString

                            Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)
                                oleCn.Open()
                                oleCmd.ExecuteNonQuery()
                                oleCn.Close()
                            End Using

                            nRecords -= 1
                            nCount += 1

                        Loop While MAX_FREEWORD < nRecords
                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function
#End Region

#Region "<<<< 索引検索 イベント処理 >>>>"
    Private Sub btnSakuinA_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinA.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinI_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinI.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinU_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinU.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinE_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinE.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinO_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinO.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinKa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinKa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinKi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinKi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinKu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinKu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinKe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinKe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinKo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinKo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinSa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinSa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinSi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinSi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinSu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinSu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinSe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinSe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinSo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinSo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinTa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinTa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinTi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinTi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinTu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinTu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinTe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinTe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinTo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinTo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinNa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinNa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinNi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinNi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinNu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinNu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinNe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinNe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinNo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinNo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinHa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinHa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinHi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinHi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinHu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinHu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinHe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinHe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinHo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinHo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinMa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinMa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinMi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinMi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinMu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinMu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinMe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinMe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinMo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinMo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinYa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinYa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinYu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinYu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinYo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinYo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinRa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinRa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinRi_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinRi.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinRu_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinRu.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinRe_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinRe.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinRo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinRo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinWa_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinWa.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinWo_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinWo.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnSakuinWn_Click(sender As Object, e As RoutedEventArgs) Handles btnSakuinWn.Click
        Call JKSakuinList(CType(sender, Button).Content.ToString)
    End Sub

    Private Sub btnJKSakuin_Click(sender As Object, e As RoutedEventArgs) Handles btnJKSakuin.Click

        Dim sJK As String = ""
        Dim sFreeWord As String = ""
        Dim sWhere As String = ""

        Try
            Me.Focus()

            '索引リストが選択されていなければ何もしない
            If 0 = lboxJKSakuin.SelectedItems.Count Then
                Exit Sub
            End If

            Debug.WriteLine(lboxJKSakuin.SelectedItem.ToString)

            Call PlaySoundFile(SOUND_SEARCH)

            Dim n As Integer = lboxJKSakuin.SelectedIndex
            sFreeWord = Trim(sJKSakuinListSearchName1(n)) & IIf("" = (Trim(sJKSakuinListSearchName2(n))), "", " ") &
                        Trim(sJKSakuinListSearchName2(n)) & IIf("" = (Trim(sJKSakuinListSearchName3(n))), "", " ") &
                        Trim(sJKSakuinListSearchName3(n))
            sJK = STR_TREEPAUSE & STR_TREESAKUIN & sFreeWord & STR_TREESAKUINEND
            If IsExistSearchTree(sJK) = True Then
                Exit Sub
            End If

            Call UpdateSakuinDate(Trim(lboxJKSakuin.SelectedItem.ToString))

            If JKFreeWord(3, sFreeWord, sWhere) <> 0 Then
                Call AddSearchTree(ST_JOKEN.JokenSakuin, sWhere, sJK)
            Else
                Call RollbackSQLHistory()
            End If

            Debug.WriteLine("索引 [" & sJK & "]")

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< 索引検索 >>>>"
    Private Const SAKUIN_TOP_BOLD = 3
    Private nSakuinBold As Integer = 0
    Dim sJKSakuinListSearchName1() As String
    Dim sJKSakuinListSearchName2() As String
    Dim sJKSakuinListSearchName3() As String

    Private Sub JKSakuinList(ByVal sMoji As String)

        Dim dtRow As DataRow
        Dim nRecords1 As Integer = 0
        Dim nRecords2 As Integer = 0
        Dim sSQL As String = ""
        Dim nID(SAKUIN_TOP_BOLD) As Long

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードの取得
                sSQL = "SELECT TOP " & SAKUIN_TOP_BOLD & " DisplayName, SakuinID, SearchName1, SearchName2, SearchName3" &
                        " FROM SakuinIndex" &
                       " WHERE FirstLetter = '" & sMoji & "'" &
                         " AND SearchDate IS NOT NULL" &
                       " ORDER BY SearchDate DESC, SakuinID"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    nRecords1 = dtSet.Tables(0).Rows.Count

                    '取得したレコード数を得る
                    ReDim sJKSakuinListSearchName1(nRecords1 - 1)
                    ReDim sJKSakuinListSearchName2(nRecords1 - 1)
                    ReDim sJKSakuinListSearchName3(nRecords1 - 1)
                    nSakuinBold = nRecords1

                    lboxJKSakuin.Items.Clear()
                    If 0 < nRecords1 Then
                        For nCount As Integer = 0 To nRecords1 - 1
                            dtRow = dtSet.Tables(0).Rows(nCount)
                            lboxJKSakuin.Items.Add(dtRow(0))
                            nID(nCount) = dtRow(1)
                            sJKSakuinListSearchName1(nCount) = dtRow(2) & ""
                            sJKSakuinListSearchName2(nCount) = dtRow(3) & ""
                            sJKSakuinListSearchName3(nCount) = dtRow(4) & ""
                        Next
                    End If

                End Using

                '選択SQL文を作成してレコードの取得
                sSQL = "SELECT DisplayName, SakuinID, SearchName1, SearchName2, SearchName3" &
                        " FROM SakuinIndex" &
                       " WHERE FirstLetter = '" & sMoji & "'"
                For nCount As Integer = 0 To SAKUIN_TOP_BOLD - 1
                    sSQL &= " AND SakuinID <> " & nID(nCount)
                Next
                sSQL &= " ORDER BY SakuinID"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットからテーブルの取得
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    nRecords2 = dtSet.Tables(0).Rows.Count

                    ' 取得したレコード数を得る
                    ReDim Preserve sJKSakuinListSearchName1(nRecords1 + nRecords2 - 1)
                    ReDim Preserve sJKSakuinListSearchName2(nRecords1 + nRecords2 - 1)
                    ReDim Preserve sJKSakuinListSearchName3(nRecords1 + nRecords2 - 1)

                    If nRecords2 Then
                        For nCount As Integer = 0 To nRecords2 - 1
                            dtRow = dtSet.Tables(0).Rows(nCount)
                            lboxJKSakuin.Items.Add(dtRow(0))
                            sJKSakuinListSearchName1(nRecords1 + nCount) = dtRow(2) & ""
                            sJKSakuinListSearchName2(nRecords1 + nCount) = dtRow(3) & ""
                            sJKSakuinListSearchName3(nRecords1 + nCount) = dtRow(4) & ""
                        Next
                    End If

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Function UpdateSakuinDate(ByVal sSakuin As String) As String

        Dim sResult As String = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '更新SQL文を作成してレコードの取得
                Dim sSQL As String = "UPDATE SakuinIndex SET SearchDate='" & Now().ToString(FORMAT_DATETIME) & "' WHERE DisplayName='" & Trim(sSakuin) & "'"

                '接続文字列を作成して接続の開始
                oleCn.ConnectionString = CreateDBConnStr()
                oleCn.Open()

                Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                    'SQLの実行
                    oleCmd.ExecuteNonQuery()

                End Using

                '接続の終了
                oleCn.Close()

            End Using

        Catch ex As Exception
            sResult = Err.Number
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            UpdateSakuinDate = sResult
        End Try

    End Function
#End Region
End Class
