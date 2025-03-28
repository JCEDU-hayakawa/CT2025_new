Imports System.Reflection
Imports System.Windows.Threading
Imports Microsoft.Win32

Module mdlCommon

#Region "<<<< 定数 >>>>"
    Public Const CTYEAR As String = "2025"                                      '年度
    Public Const YEARCODE As String = "ABCDEFGHJKLMNPQRSTUVW"                   '年度コード
    Public Const PROJECT_NAME As String = "CT"                                  'プロジェクト名称
    Public Const PROJECT_LONGNAME As String = "センターTen"                     'プロジェクト名称（長い名称）
    Public Const DB_PASSWD As String = "ge3eg2zu"                               'データベースファイルパスワード
    Public Const ARG_NOUPDATE As String = "noupdate"                            '起動時引数：自動Webアップデートなし
    Public Const ARG_SILENT As String = "silent"                                '起動時引数：サイレントWebアップデート
    Public Const SOUND_SEARCH As String = "Click4.wav"                          '効果音：検索
    Public Const SOUND_ACCIDENT As String = "Accident.wav"                      '効果音：アクシデント
    Public Const SOUND_CLICK As String = "Type.wav"                             '効果音：クリック
    Public Const KEY_REPLACE_CTYEAR As String = "$$CTYEAR$$"                    '年度置換キーワード
    Public Const KEY_REPLACE_SUBJECT As String = "$$SUBJECT$$"                  '科目置換キーワード
    Public Const VERSION_DEMO As String = "【体験版】"                          '体験版表記
    Public Const FORMAT_DATE As String = "yyyy/MM/dd"                           '日付のフォーマット
    Public Const FORMAT_DATETIME As String = "yyyy/MM/dd HH:mm:ss"              '日時のフォーマット
    Public Const MAX_JK_FREEWORD As Integer = 5                                 'フリーワード検索キーワード最大数
    Public Const MAX_JK_PHRASE As Integer = 3                                   'フレーズ検索最大数
    Public Const JK_PHRASE_OR As String = "OR"                                  'フレーズ検索セパレータ（OR）
    Public Const JK_PHRASE_AND As String = "AND"                                'フレーズ検索セパレータ（AND）
    Public Const NODE_INITIAL As String = "履歴"                                'ヒストリーのノード初期値
    Public Const NODE_SEPARATORCHAR As String = "|"                             'ヒストリーのノード区切り文字
    Public Const AREA_PREVIEW_WIDTH As Integer = 428                            'プレビューエリアの幅規定値
    Public Const AREA_KENSAKU_WIDTH As Integer = 247                            '検索入力、ヒストリーエリアの幅規定値

    Public Const MAX_EXPRESULT As String = "1000"                               '検索結果のエクスポート最大行数
    Public Const SEARCH_THROW_CHAR As String = "[^ -~　＿，．：；？！" & ChrW(&H2019) & ChrW(&H201D) & "－＄％＆＊＠０-９Ａ-Ｚａ-ｚ]" '全文検索制限文字（英語）

    Public Const REG_ROOTPATH As String = "SOFTWARE\JC_EDU\CT" & CTYEAR & "\"   'レジストリの共通パス；今年度
    Public Const TOOL_REGISTRY As String = "CTRegTool.exe"                      'レジストリ操作ツール

    Public Const PATH_SYSTEMINFO As String = PROJECT_NAME & CTYEAR & "システム情報.txt"

    Public Const URL_SUPPORTFAQ As String = "http://product.jc-edu.co.jp/faq/index.php"
    Public Const URL_SOFTWAREREG As String = "https://www.jc-edu.co.jp/support/reg/index.html"
    Public Const URL_CENTERTENS As String = "http://ctst.jcenter.jp/ext_login.html#"

    Public Const TOOL_WEBUPDATE As String = "WebUpdate?.exe"                    'Webアップデートプログラム
    Public Const TOOL_SECURITY As String = "caclssdr.exe"                       'アクセス権の変更プログラム
    Public Const TOOL_MDBSECURITY As String = "caclsmdb.exe"                    'アクセス権の変更プログラム
    Public Const TOOL_DATACOPY As String = "CTCopyTool.exe"                     'コピーツール
    Public Const TOOL_DATAEXIST As String = "ExistFiles.exe"                    '問題データファイルチェックツール
    Public Const REBUILDDB_ARG As String = "Ns5IkUasd42tRe"                     'データベース再構築ツール起動暗号文字列
    Public Const PATH_REBUILD As String = "Update"                              'パス：データベース再構築用のセットアップファイル
    Public Const FILE_REBUILD As String = "___$$$BootRebuild$$$___.$$$"         'ファイル：データベース再構築用のセットアップファイル

    Public Const MARK_PARAGRAPHSTYLE As String = "箇条"

    Public Const COLUMNS_ORDER_RESULT As String = "01234"                   '検索結果グリッドの項目順初期値
    Public Const COLUMNS_ORDER_WEL As String = "01234"                      'テストトレイグリッドの項目順初期値

    Public BOOKMARK_DOC() As String = {"【１】", "【２】", "【３】", "【４】", "【５】", "【６】", "【７】", "【８】", "【９】", "【１０】",
                                       "【１１】", "【１２】", "【１３】", "【１４】", "【１５】", "【１６】", "【１７】", "【１８】", "【１９】", "【２０】",
                                       "【２１】", "【２２】", "【２３】", "【２４】", "【２５】", "【２６】", "【２７】", "【２８】", "【２９】", "【３０】",
                                       "【３１】", "【３２】", "【３３】", "【３４】", "【３５】", "【３６】", "【３７】", "【３８】", "【３９】", "【４０】",
                                       "【４１】", "【４２】", "【４３】", "【４４】", "【４５】", "【４６】", "【４７】", "【４８】", "【４９】", "【５０】",
                                       "【５１】", "【５２】", "【５３】", "【５４】", "【５５】", "【５６】", "【５７】", "【５８】", "【５９】", "【６０】",
                                       "【６１】", "【６２】", "【６３】", "【６４】", "【６５】", "【６６】", "【６７】", "【６８】", "【６９】", "【７０】",
                                       "【７１】", "【７２】", "【７３】", "【７４】", "【７５】", "【７６】", "【７７】", "【７８】", "【７９】", "【８０】",
                                       "【８１】", "【８２】", "【８３】", "【８４】", "【８５】", "【８６】", "【８７】", "【８８】", "【８９】", "【９０】",
                                       "【９１】", "【９２】", "【９３】", "【９４】", "【９５】", "【９６】", "【９７】", "【９８】", "【９９】"} '' 問題番号見出し
    Public BOOKMARK_ANS() As String = {"【解答１】", "【解答２】", "【解答３】", "【解答４】", "【解答５】", "【解答６】", "【解答７】", "【解答８】", "【解答９】", "【解答１０】",
                                       "【解答１１】", "【解答１２】", "【解答１３】", "【解答１４】", "【解答１５】", "【解答１６】", "【解答１７】", "【解答１８】", "【解答１９】", "【解答２０】",
                                       "【解答２１】", "【解答２２】", "【解答２３】", "【解答２４】", "【解答２５】", "【解答２６】", "【解答２７】", "【解答２８】", "【解答２９】", "【解答３０】",
                                       "【解答３１】", "【解答３２】", "【解答３３】", "【解答３４】", "【解答３５】", "【解答３６】", "【解答３７】", "【解答３８】", "【解答３９】", "【解答４０】",
                                       "【解答４１】", "【解答４２】", "【解答４３】", "【解答４４】", "【解答４５】", "【解答４６】", "【解答４７】", "【解答４８】", "【解答４９】", "【解答５０】",
                                       "【解答５１】", "【解答５２】", "【解答５３】", "【解答５４】", "【解答５５】", "【解答５６】", "【解答５７】", "【解答５８】", "【解答５９】", "【解答６０】",
                                       "【解答６１】", "【解答６２】", "【解答６３】", "【解答６４】", "【解答６５】", "【解答６６】", "【解答６７】", "【解答６８】", "【解答６９】", "【解答７０】",
                                       "【解答７１】", "【解答７２】", "【解答７３】", "【解答７４】", "【解答７５】", "【解答７６】", "【解答７７】", "【解答７８】", "【解答７９】", "【解答８０】",
                                       "【解答８１】", "【解答８２】", "【解答８３】", "【解答８４】", "【解答８５】", "【解答８６】", "【解答８７】", "【解答８８】", "【解答８９】", "【解答９０】",
                                       "【解答９１】", "【解答９２】", "【解答９３】", "【解答９４】", "【解答９５】", "【解答９６】", "【解答９７】", "【解答９８】", "【解答９９】"} '' 解答番号見出し
    Public BOOKMARK_EXP() As String = {"【解説１】", "【解説２】", "【解説３】", "【解説４】", "【解説５】", "【解説６】", "【解説７】", "【解説８】", "【解説９】", "【解説１０】",
                                       "【解説１１】", "【解説１２】", "【解説１３】", "【解説１４】", "【解説１５】", "【解説１６】", "【解説１７】", "【解説１８】", "【解説１９】", "【解説２０】",
                                       "【解説２１】", "【解説２２】", "【解説２３】", "【解説２４】", "【解説２５】", "【解説２６】", "【解説２７】", "【解説２８】", "【解説２９】", "【解説３０】",
                                       "【解説３１】", "【解説３２】", "【解説３３】", "【解説３４】", "【解説３５】", "【解説３６】", "【解説３７】", "【解説３８】", "【解説３９】", "【解説４０】",
                                       "【解説４１】", "【解説４２】", "【解説４３】", "【解説４４】", "【解説４５】", "【解説４６】", "【解説４７】", "【解説４８】", "【解説４９】", "【解説５０】",
                                       "【解説５１】", "【解説５２】", "【解説５３】", "【解説５４】", "【解説５５】", "【解説５６】", "【解説５７】", "【解説５８】", "【解説５９】", "【解説６０】",
                                       "【解説６１】", "【解説６２】", "【解説６３】", "【解説６４】", "【解説６５】", "【解説６６】", "【解説６７】", "【解説６８】", "【解説６９】", "【解説７０】",
                                       "【解説７１】", "【解説７２】", "【解説７３】", "【解説７４】", "【解説７５】", "【解説７６】", "【解説７７】", "【解説７８】", "【解説７９】", "【解説８０】",
                                       "【解説８１】", "【解説８２】", "【解説８３】", "【解説８４】", "【解説８５】", "【解説８６】", "【解説８７】", "【解説８８】", "【解説８９】", "【解説９０】",
                                       "【解説９１】", "【解説９２】", "【解説９３】", "【解説９４】", "【解説９５】", "【解説９６】", "【解説９７】", "【解説９８】", "【解説９９】"} '' 解説番号見出し
    Public BOOKMARK_JDOC() As String = {"【一】", "【二】", "【三】", "【四】", "【五】", "【六】", "【七】", "【八】", "【九】", "【十】",
                                        "【十一】", "【十二】", "【十三】", "【十四】", "【十五】", "【十六】", "【十七】", "【十八】", "【十九】", "【二十】",
                                        "【二十一】", "【二十二】", "【二十三】", "【二十四】", "【二十五】", "【二十六】", "【二十七】", "【二十八】", "【二十九】", "【三十】",
                                        "【三十一】", "【三十二】", "【三十三】", "【三十四】", "【三十五】", "【三十六】", "【三十七】", "【三十八】", "【三十九】", "【四十】",
                                        "【四十一】", "【四十二】", "【四十三】", "【四十四】", "【四十五】", "【四十六】", "【四十七】", "【四十八】", "【四十九】", "【五十】",
                                        "【五十一】", "【五十二】", "【五十三】", "【五十四】", "【五十五】", "【五十六】", "【五十七】", "【五十八】", "【五十九】", "【六十】",
                                        "【六十一】", "【六十二】", "【六十三】", "【六十四】", "【六十五】", "【六十六】", "【六十七】", "【六十八】", "【六十九】", "【七十】",
                                        "【七十一】", "【七十二】", "【七十三】", "【七十四】", "【七十五】", "【七十六】", "【七十七】", "【七十八】", "【七十九】", "【八十】",
                                        "【八十一】", "【八十二】", "【八十三】", "【八十四】", "【八十五】", "【八十六】", "【八十七】", "【八十八】", "【八十九】", "【九十】",
                                        "【九十一】", "【九十二】", "【九十三】", "【九十四】", "【九十五】", "【九十六】", "【九十七】", "【九十八】", "【九十九】"} '' 問題番号見出し（国語用）
    Public BOOKMARK_JANS() As String = {"【解答一】", "【解答二】", "【解答三】", "【解答四】", "【解答五】", "【解答六】", "【解答七】", "【解答八】", "【解答九】", "【解答十】",
                                        "【解答十一】", "【解答十二】", "【解答十三】", "【解答十四】", "【解答十五】", "【解答十六】", "【解答十七】", "【解答十八】", "【解答十九】", "【解答二十】",
                                        "【解答二十一】", "【解答二十二】", "【解答二十三】", "【解答二十四】", "【解答二十五】", "【解答二十六】", "【解答二十七】", "【解答二十八】", "【解答二十九】", "【解答三十】",
                                        "【解答三十一】", "【解答三十二】", "【解答三十三】", "【解答三十四】", "【解答三十五】", "【解答三十六】", "【解答三十七】", "【解答三十八】", "【解答三十九】", "【解答四十】",
                                        "【解答四十一】", "【解答四十二】", "【解答四十三】", "【解答四十四】", "【解答四十五】", "【解答四十六】", "【解答四十七】", "【解答四十八】", "【解答四十九】", "【解答五十】",
                                        "【解答五十一】", "【解答五十二】", "【解答五十三】", "【解答五十四】", "【解答五十五】", "【解答五十六】", "【解答五十七】", "【解答五十八】", "【解答五十九】", "【解答六十】",
                                        "【解答六十一】", "【解答六十二】", "【解答六十三】", "【解答六十四】", "【解答六十五】", "【解答六十六】", "【解答六十七】", "【解答六十八】", "【解答六十九】", "【解答七十】",
                                        "【解答七十一】", "【解答七十二】", "【解答七十三】", "【解答七十四】", "【解答七十五】", "【解答七十六】", "【解答七十七】", "【解答七十八】", "【解答七十九】", "【解答八十】",
                                        "【解答八十一】", "【解答八十二】", "【解答八十三】", "【解答八十四】", "【解答八十五】", "【解答八十六】", "【解答八十七】", "【解答八十八】", "【解答八十九】", "【解答九十】",
                                        "【解答九十一】", "【解答九十二】", "【解答九十三】", "【解答九十四】", "【解答九十五】", "【解答九十六】", "【解答九十七】", "【解答九十八】", "【解答九十九】"} '' 解答番号見出し（国語用）
    Public BOOKMARK_JEXP() As String = {"【解説一】", "【解説二】", "【解説三】", "【解説四】", "【解説五】", "【解説六】", "【解説七】", "【解説八】", "【解説九】", "【解説十】",
                                        "【解説二十一】", "【解説二十二】", "【解説二十三】", "【解説二十四】", "【解説二十五】", "【解説二十六】", "【解説二十七】", "【解説二十八】", "【解説二十九】", "【解説三十】",
                                        "【解説三十一】", "【解説三十二】", "【解説三十三】", "【解説三十四】", "【解説三十五】", "【解説三十六】", "【解説三十七】", "【解説三十八】", "【解説三十九】", "【解説四十】",
                                        "【解説四十一】", "【解説四十二】", "【解説四十三】", "【解説四十四】", "【解説四十五】", "【解説四十六】", "【解説四十七】", "【解説四十八】", "【解説四十九】", "【解説五十】",
                                        "【解説五十一】", "【解説五十二】", "【解説五十三】", "【解説五十四】", "【解説五十五】", "【解説五十六】", "【解説五十七】", "【解説五十八】", "【解説五十九】", "【解説六十】",
                                        "【解説六十一】", "【解説六十二】", "【解説六十三】", "【解説六十四】", "【解説六十五】", "【解説六十六】", "【解説六十七】", "【解説六十八】", "【解説六十九】", "【解説七十】",
                                        "【解説七十一】", "【解説七十二】", "【解説七十三】", "【解説七十四】", "【解説七十五】", "【解説七十六】", "【解説七十七】", "【解説七十八】", "【解説七十九】", "【解説八十】",
                                        "【解説八十一】", "【解説八十二】", "【解説八十三】", "【解説八十四】", "【解説八十五】", "【解説八十六】", "【解説八十七】", "【解説八十八】", "【解説八十九】", "【解説九十】",
                                        "【解説九十一】", "【解説九十二】", "【解説九十三】", "【解説九十四】", "【解説九十五】", "【解説九十六】", "【解説九十七】", "【解説九十八】", "【解説九十九】"} '' 解説番号見出し（国語用）

    Public pv_csSystemTemplate() As String = {"A4横段組",
                                              "A4縦",
                                              "A4縦段組",
                                              "B4横",
                                              "B4横段組",
                                              "B4縦",
                                              "B4縦段組",
                                              "B5横",
                                              "B5縦",
                                              "B5縦-無地"}

    Public Const TMPL_PREVWP As String = "B5縦-無地."             'ワープロ表示のテンプレートファイル
    Public Const PAPERFORMAT_OTHER As String = "カスタム設定.bmp" '用紙サイズ（その他の場合）

    Public Const USERLEVEL_ADMIN As String = "admin"
    Public Const USERLEVEL_NORMAL As String = "normal"
    Public Const DOCAPP_WORD As String = "Word"
    Public Const DOCAPP_ICHITARO As String = "Ichitaro"
    Public Const TESTMAKE_AUTO As String = "Auto"
    Public Const TESTMAKE_MANUAL As String = "Manual"
    Public Const TESTMAKE_HISTORYYES As String = "yes"
    Public Const TESTMAKE_HISTORYNO As String = "no"
    Public Const PREVIEW_NORMAL As String = "Normal"
    Public Const PREVIEW_SMALL As String = "Small"
#End Region

#Region "<<<< 変数 >>>>"
    'Public pb_sArgOption                                           'コマンドライン引数
    Public pb_sArguments As String = ""                            'コマンドライン引数
    Public pb_sIndexFilePath As String = ""                        'データベースファイル
    Public pb_sNewIndexFilePath As String                          'データベースファイル（バージョンアップ用）
    Public pb_sOldIndexFilePath As String                          'データベースファイル（旧製品用）
    Public pb_sOldIndexFileVersion As String                       'データベースファイルバージョン（旧製品用）
    'Public pb_sOldUpdateFilePath As String                         'Update用データベースファイル（旧製品用）
    Public pb_sOldProgramName As String                            'プログラム名称（旧製品用）
    Public pb_bConfigWriteSuccess As Boolean                       'オプション記録成功フラグ
    Public pb_bChangeConfigFlag As Boolean                         'オプション変更フラグ
    Public pb_bChangeConfigFlag2 As Boolean                        'オプション変更フラグ2
    'Public IsAutoWebUpdateExecute As Boolean = False

    Public Structure SET_OPTION

        Dim rdoWord As RadioButton
        Dim rdoIchitaro As RadioButton
        Dim lboxPaperFormat As ListBox

        Dim rdoUnitChuu As RadioButton
        Dim rdoUnitDai As RadioButton
        Dim chkOPutToi As CheckBox
        Dim chkOPutAns As CheckBox
        Dim chkOPutExp As CheckBox
        Dim chkOPutBikou As CheckBox
        Dim chkOPutFileNo As CheckBox
        Dim chkOPutNendo As CheckBox
        Dim chkOPutSetumon As CheckBox
        Dim chkOPutTangen As CheckBox
        Dim chkOPutMemo As CheckBox
        Dim chkOPutJoken As CheckBox
        Dim chkOPutBunrui As CheckBox
        Dim rdoKougo As RadioButton
        Dim rdoToiSOnota As RadioButton
        Dim rdoBetubetu As RadioButton
        Dim chkHistory As CheckBox

        Dim rdoUpdateAuto As RadioButton
        Dim rdoUpdateDay As RadioButton
        Dim rdoUpdateWeek As RadioButton
        Dim rdoUpdateMonth As RadioButton
        Dim rdoUpdateManual As RadioButton
        Dim chkUseProxy As CheckBox
        Dim txtProxyURL As TextBox
        Dim txtProxyPort As TextBox
        Dim chkUpdateTest As CheckBox

        Dim txtDataDir As TextBox
        Dim chkMetaCharAsterisk As CheckBox
        Dim rdoAuto As RadioButton
        Dim rdoManual As RadioButton

    End Structure

    Public Structure HISTORY
        Dim nTestKey As Integer                                    'テストキー
        Dim nTestID As Integer                                     'テストID
        Dim dtDate As Date                                         '日付
        Dim sFileNo As String                                      'ファイル名
        Dim sNyushiInfo As String                                  '試験情報
        Dim sMondai As String                                      '問題番号
        Dim sMondaiThema As String                                 '問題テーマ
        Dim sFindItems As String                                   '検索条件
        Dim sTestMemo As String                                    'テストメモ
        Dim sMondaiID As String                                    '問題ID
        Dim sSetName As String                                     '名前
        ' ----↑ CSVにエクスポートされる ----
        Dim sNendoCode As String                                   '年度コード
        Dim sMondaiNo As String                                    '作成問題番号
        ' ----↑ TestLogIndexに追加する情報 ----
        Dim sFileID As String                                      'FileID
        Dim sDaimonNo As String                                    '大問番号
        Dim sBunrui As String                                      '分類
        ' ----↑ テストトレイに追加する情報 ----
        Dim sErrMsg As String                                      'エラーメッセージ
        '↓インポート時の不足項目
        'ADD CT2024 ----------------------------
        Dim nExist01 As Integer
        Dim nExist02 As Integer
        Dim nExist03 As Integer
        Dim nExist04 As Integer
        Dim nExist05 As Integer
        Dim nExist06 As Integer
        Dim nExist07 As Integer
        Dim nExist08 As Integer
        Dim nExist09 As Integer
        Dim nExist10 As Integer
        Dim nExist11 As Integer
        Dim nExist12 As Integer
        Dim nExist13 As Integer
        Dim nExist14 As Integer
    End Structure

    Public pb_bDataRefNone As Boolean()                            'データ参照先不正（0；2000，1；2001, ...）

    Public pb_sMappingNameResult() As String                       '検索結果グリッドのマッピング名
    Public pb_sBindingNameResult() As String                       '検索結果グリッドのバインディング名

    Public pb_sMappingNameWel() As String                          'テストトレイグリッドのマッピング名
    Public pb_sBindingNameWel() As String                          'テストトレイグリッドのバインディング名

    Public pb_sMappingNameTest() As String                         'テスト作成グリッドのマッピング名
    Public pb_sBindingNameTest() As String                         'テスト作成グリッドのバインディング名

    Public pb_sSQLstring As String                                 'SQL文字列
    Public pb_sSQLstringField As String                            'SQL文字列：FIELD句
    Public pb_sSQLstringFrom As String                             'SQL文字列：FROM句
    Public pb_sSQLstringWhere As String                            'SQL文字列：WHERE句
    Public pb_sSQLstringOrder As String                            'SQL文字列：ORDER句
    Public pb_sSQLHistory() As String                              'SQL文字列の履歴
    Public pb_nSQLMeta As Integer = -1                             'SQL文字列（ワイルドカード検索有無 -1:フリーワード以外 0:なし 1:あり）
    Public pb_nSQLMetaHistory() As Integer                         'SQL文字列の履歴（ワイルドカード検索有無 -1:フリーワード以外 0:なし 1:あり）
    Public pb_nSQLHistoryCount As Integer                          'SQL文字列の履歴登録数
    Public pb_nSearchTreeIndex As Integer = -1                     '検索条件ツリーの選択番号
    Public pb_nIsDaimonCancel As Integer                           '大設問単位を無視してテスト出力する

    Private pv_sSetValueHKLM() As String                           'REG_TOOLに渡すパラメータ
#End Region

#Region "<<<< Webアップデート関係 >>>>"
    Public pb_nWebUpdateInfo As Integer                            'WEBアップデート情報（-1；可，0；不可，1～；残日数）
    Public pb_bRequestSkip As Boolean                              '更新確認のスキップ要求
    Public pb_ProcessWithDone As String = ""                       'アプリケーション終了時に実行するプロセス名
    Public pb_bAutoUpdate As Boolean = True                        '更新通知画面で「今すぐアップデート」を選択したときTrue
    Public pb_bNoAlert As Boolean = False                          '更新通知画面で「今後は表示しない」を選択したときTrue
#End Region

#Region "<<<< メッセージ >>>>"
    Public Const MSGTTL_ERR As String = "エラー"
    Public Const MSGTTL_MSG As String = "メッセージ"
    Public Const MSGTTL_ASK As String = "確認"

    Public Const MSG_ERR_S001 As String = "データベース再構築プログラムの起動中はデータベース再構築を行うことができません。"
    Public Const MSG_ERR_S002 As String = "Webアップデートの起動中はデータベース再構築を行うことができません。"
    Public Const MSG_ERR_S003 As String = "は２つ同時には起動できません。"
    Public Const MSG_ERR_S004 As String = "の起動中はデータベース再構築を行うことができません。"
    Public Const MSG_ERR_S005 As String = "を起動できません。"
    Public Const MSG_ERR_S006 As String = "のプログラムが起動していますので、アップデートできません。" & vbNewLine & "終了してから再度実行してください。"
    Public Const MSG_ERR_S007 As String = "データベース再構築プログラムが起動していますので、アップデートできません。" & vbNewLine & "終了してから再度実行してください。"
    Public Const MSG_ERR_S008 As String = "一度管理者としてセンターTenを実行してください。" & vbNewLine & vbNewLine & "センターTenのアイコンを右クリックし、「管理者として実行」を選択して、管理者のアカウントおよびパスワードを入力してセンターTenを起動してください。"

    Public Const MSG_ERR_001 As String = "該当するデータが１件もありません。"
    Public Const MSG_ERR_002 As String = "指定されたファイルが存在しません。"
    Public Const MSG_ERR_003 As String = "ブックマークが見つかりません。"
    Public Const MSG_ERR_004 As String = "キー登録をすませてから実行してください。"
    Public Const MSG_ERR_005 As String = "Acrobat Readerがインストールされていません。"
    Public Const MSG_ERR_006 As String = "編集なしの問題が含まれています。" & vbNewLine & "これをテストトレイに入れられませんでした。"
    Public Const MSG_ERR_007 As String = "ワープロファイルが参照先にない問題が含まれています。" & vbNewLine & "これをテストトレイに入れられませんでした。"
    Public Const MSG_ERR_008 As String = "ワープロファイルが参照先にない問題や編集なしの問題が含まれています。" & vbNewLine & "これをテストトレイに入れられませんでした。"
    Public Const MSG_ERR_009 As String = "すでに追加されています。"
    Public Const MSG_ERR_010 As String = "ワープロファイルが参照先にないためテストトレイに入れられません。"
    Public Const MSG_ERR_011 As String = "編集なしの問題はテストトレイに入れられません。"
    Public Const MSG_ERR_012 As String = "作成する問題をテストトレイに追加してください。"
    Public Const MSG_ERR_013 As String = "チェックが１つもつけられていません。"
    Public Const MSG_ERR_014 As String = "一度に100問以上のテスト作成はできません。" & vbNewLine & "テスト作成の問題数を減らしてください。"
    Public Const MSG_ERR_015 As String = "テンプレートファイルが存在しません。"
    Public Const MSG_ERR_016 As String = "ドキュメントファイルが存在しません。"
    Public Const MSG_ERR_017 As String = "設定したデータフォルダは存在しません。"
    Public Const MSG_ERR_018 As String = "プロキシサーバーが正しく指定されていません。"
    Public Const MSG_ERR_019 As String = "テスト出力情報が選択されていません。" & vbNewLine & "「問題」「解答」「解説」のいずれかにチェックを入れてください。"
    'Public Const MSG_ERR_019 As String = "検索対象とする年度が選択されていません。" & vbNewLine & "いずれかの年度にチェックを入れてください。"
    Public Const MSG_ERR_020 As String = "Webアップデート対象とするファイルが選択されていません。" & vbNewLine & "いずれかのファイルにチェックを入れてください。"
    Public Const MSG_ERR_021 As String = "MS-Wordが正常にインストールされていません。"
    Public Const MSG_ERR_022 As String = "一太郎が正常にインストールされていません。"
    Public Const MSG_ERR_023 As String = "CSVファイルを指定してください"
    Public Const MSG_ERR_024 As String = "拡張子はCSVにしてください"
    Public Const MSG_ERR_025 As String = "コピーツールが見つかりません"
    Public Const MSG_ERR_026 As String = "エクスポート処理する行が多すぎます。" & vbNewLine & MAX_EXPRESULT & "件以内に絞りこんでください。"
    Public Const MSG_ERR_027 As String = "データベース再構築プログラムが見つかりません"
    Public Const MSG_ERR_028 As String = "アクセス権の変更プログラムが見つかりません"
    Public Const MSG_ERR_029 As String = "問題データがハードディスクにコピーされていませんので、アップデートできません。"
    Public Const MSG_ERR_030 As String = "Webアップデートプログラムが見つかりません"
    Public Const MSG_ERR_031 As String = "はじめにファイル(first.html)が見つかりません"
    Public Const MSG_ERR_032 As String = "操作方法が見つかりません"
    Public Const MSG_ERR_033 As String = "マニュアル(ManualCT" & CTYEAR & ".pdf)が見つかりません"
    Public Const MSG_ERR_034 As String = "regist.htmが見つかりません"
    Public Const MSG_ERR_035 As String = "システム情報を取得できません"
    Public Const MSG_ERR_036 As String = "シリアルNo.が入力されていません"
    Public Const MSG_ERR_037 As String = "シリアルNo.に対するキーが不正です。"
    Public Const MSG_ERR_038 As String = "セットアップされていない年度のデータはトレイに入れることはできません。"
    Public Const MSG_ERR_039 As String = "データベースファイルが見つからないか、アクセスできません。"
    Public Const MSG_ERR_040 As String = "科目が異なる履歴データです。"
    Public Const MSG_ERR_041 As String = "設定内容を保存できませんでした。"
    Public Const MSG_ERR_042 As String = "重複している問題があります。" & vbNewLine & "重複していない問題のみ追加します。"
    Public Const MSG_ERR_043 As String = "セットアップされていない年度の問題が含まれています。" & vbNewLine & "該当する問題はトレイに入れることはできません。" & vbNewLine & "セットアップされている年度の問題のみ追加します。"
    Public Const MSG_ERR_044 As String = "次の年度の問題データを参照できません。" & vbNewLine
    Public Const MSG_ERR_045 As String = vbNewLine & "「ツール」→「オプション」→「データフォルダ」から該当年度のデータの参照先を確認し再設定してください。"
    Public Const MSG_ERR_046 As String = "フレーズは3個以下で指定してください。"
    Public Const MSG_ERR_047 As String = "検索文字列を確認してください。"
    Public Const MSG_ERR_048 As String = "二重引用符（""）で囲った検索は英数字および記号のみ有効です。" & vbNewLine & "英数字および記号以外の全角文字を検索する場合は二重引用符（""）を除いて検索してください。"
    Public Const MSG_ERR_049 As String = "キーワードは"
    Public Const MSG_ERR_050 As String = "個以下で指定してください。"
    Public Const MSG_ERR_051 As String = "のコピーに失敗しました。"
    Public Const MSG_ERR_052 As String = "の更新に失敗しました。"
    Public Const MSG_ERR_053 As String = "の削除に失敗しました。"
    Public Const MSG_ERR_054 As String = "の復元に失敗しました。"
    Public Const MSG_ERR_055 As String = "のバックアップに失敗しました。"
    Public Const MSG_ERR_056 As String = "同日、同名の名前がすでに登録されています。"
    Public Const MSG_ERR_057 As String = "指定した履歴を削除してよろしいですか？"
    Public Const MSG_ERR_058 As String = "履歴の削除に失敗しました。"
    Public Const MSG_ERR_059 As String = "キーが入力されていません。"
    Public Const MSG_ERR_060 As String = "削除対象のファイルを削除できませんでした。"
    Public Const MSG_ERR_061 As String = "ユーザー登録が済んでいませんので、アップデートできません。"
    Public Const MSG_ERR_062 As String = "プロキシサーバーが正しく指定されていません。"
    Public Const MSG_ERR_063 As String = "Webアップデート用のサーバーにアクセスできませんでした。"
    Public Const MSG_ERR_064 As String = "Webアップデートプログラムが見つかりません。"
    Public Const MSG_ERR_065 As String = "正しい履歴データではありません"
    Public Const MSG_ERR_067 As String = "テスト出力情報が選択されていません。" & vbNewLine & "「問題」「解答」「解説」のいずれかにチェックを入れてください。"
    Public Const MSG_ERR_068 As String = "問題データファイルチェックツールが見つかりません"
    'Public Const a As String = ""

    Public Const MSG_001 As String = "問題のインストールを行うためには一度プログラムを終了します。"
    Public Const MSG_002 As String = "データベース再構築を行うため、" & PROJECT_NAME & CTYEAR & "を終了します。"
    Public Const MSG_003 As String = "Webアップデートを行うため、" & PROJECT_NAME & CTYEAR & "を終了します。"
    Public Const MSG_004 As String = "システム情報を取得しました。" & vbNewLine & vbNewLine & "デスクトップに作成された「" & PROJECT_NAME & CTYEAR & "システム情報」というファイルをメールに添付してお送りください。"
    Public Const MSG_005 As String = "キー登録が完了しました。"
    Public Const MSG_006 As String = "データベースの更新が完了しました。"
    Public Const MSG_007 As String = "センターTenのメニュー以外のプログラムをすべて終了してください。"
    Public Const MSG_008 As String = "問題データファイルのチェックを行うために一度プログラムを終了します。"
    Public Const MSG_009 As String = "問題データファイルのチェックを行うためには一度プログラムを終了します。"

    Public Const MSG_ASK_001 As String = "データフォルダと検索対象年度の設定の同期をとりますか？"
    Public Const MSG_ASK_002 As String = "システム情報を取得しますか？" & vbNewLine & vbNewLine & "プログラムの動作に問題がある場合、システム情報をサポートに送ることにより問題解決の役に立つ場合があります。"
    Public Const MSG_ASK_003 As String = "検索結果項目の並び順を規定値に戻しますか？"
    Public Const MSG_ASK_004 As String = "テストトレイ項目の並び順を規定値に戻しますか？"
#End Region

#Region "<<<< システム処理 >>>>"
    Public Sub DoEvents()
        Dim frame As DispatcherFrame = New DispatcherFrame
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, New DispatcherOperationCallback(AddressOf ExitFrames), frame)
        Dispatcher.PushFrame(frame)
    End Sub

    Public Function ExitFrames(f As Object) As Object
        CType(f, DispatcherFrame).Continue = False
        Return vbNull
    End Function

    Public Sub WriteLog(ByRef sFunc As String, ByRef sMsg As String)

        Dim sjisEnc As System.Text.Encoding = System.Text.Encoding.GetEncoding("Shift_JIS")
        Using sw As System.IO.StreamWriter = New System.IO.StreamWriter("", True, sjisEnc)
            sw.WriteLine(DateTime.Now.ToString("HH:mm:ss [" & sFunc & "][" & sMsg & "]"))
        End Using

    End Sub
#End Region

#Region "<<<< 設定の読み出し／書き込み >>>>"
    Public Function setSubjectCode(Optional ByVal bBoot As Boolean = False) As Boolean

        Dim bResult As Boolean = True

        Try
            Dim arguments As [String]() = Environment.GetCommandLineArgs()

            Dim sNameJP As String() = {"英語",
                                       "国語",
                                       "数学",
                                       "生物／化学／理科総合A・B",
                                       "物理／地学／理科総合A・B",
                                       "日本史／世界史／公共／政治・経済／倫理",
                                       "地理"}
            Dim sNameEN As String() = {"English",
                                       "Japanese",
                                       "Mathematics",
                                       "Science1",
                                       "Science2",
                                       "Society1",
                                       "Society2"}
            Dim sCode As String() = {"E",
                                     "J",
                                     "M",
                                     "Y1",
                                     "Y2",
                                     "Z1",
                                     "Z2"}

            CTSettings.Instance.subjectNameJP = sNameJP(Array.IndexOf(sCode, MY_SUBJECT_CODE))
            CTSettings.Instance.subjectNameEN = sNameEN(Array.IndexOf(sCode, MY_SUBJECT_CODE))

            If MY_SUBJECT_CODE = "Y1" Or
               MY_SUBJECT_CODE = "Y2" Or
               MY_SUBJECT_CODE = "Z1" Or
               MY_SUBJECT_CODE = "Z2" Then
                '理科、社会の場合はコマンドライン引数から科目を細分化する
                Dim sLastBoot As String = ""
                If arguments.GetUpperBound(0) < 1 Then
                    Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                        Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                            If regKey IsNot Nothing Then
                                sLastBoot = regKey.GetValue("LastBoot", "")
                                regKey.Close()
                            End If
                        End Using
                        baseKey.Close()
                    End Using
                    If sLastBoot.Equals("") Then
                        bResult = False
                    End If
                ElseIf arguments.GetUpperBound(0) < 2 Then
                    sLastBoot = arguments(1)
                    If arguments(1).ToLower = "noupdate" Then
                        pb_sArguments = arguments(1).ToLower
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                            Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                                If regKey IsNot Nothing Then
                                    sLastBoot = regKey.GetValue("LastBoot", "")
                                    regKey.Close()
                                End If
                            End Using
                            baseKey.Close()
                        End Using
                        If sLastBoot.Equals("") Then
                            bResult = False
                        End If
                    End If
                Else
                    sLastBoot = arguments(1)
                End If

                If bResult Then
                    If MY_SUBJECT_CODE = "Y1" Then
                        Select Case sLastBoot
                            Case "1"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE2
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN2
                            Case "2"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE3
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN3
                            Case "3"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE5
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN5
                            Case Else
                                bResult = False
                        End Select
                    ElseIf MY_SUBJECT_CODE = "Y2" Then
                        Select Case sLastBoot
                            Case "1"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE1
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN1
                            Case "2"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE4
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN4
                            Case "3"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE5
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN5
                            Case Else
                                bResult = False
                        End Select
                    ElseIf MY_SUBJECT_CODE = "Z1" Then
                        Select Case sLastBoot
                            Case "1"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE1
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN1
                            Case "2"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE2
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN2
                            Case "3"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE4
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN4
                            Case "4"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE5
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN5
                            Case "5"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE6
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN6
                            Case Else
                                bResult = False
                        End Select
                    ElseIf MY_SUBJECT_CODE = "Z2" Then
                        Select Case sLastBoot
                            Case "1"
                                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE3
                                CTSettings.Instance.subjectNameSubJP = MY_SUBJECT_JPN3
                            Case Else
                                bResult = False
                        End Select
                    End If

                    If bResult Then
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                            Using regKey As RegistryKey = baseKey.CreateSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                                If regKey IsNot Nothing Then
                                    regKey.SetValue("LastBoot", sLastBoot, RegistryValueKind.String)
                                    regKey.Close()
                                End If
                            End Using
                            baseKey.Close()
                        End Using
                        If arguments.GetUpperBound(0) = 2 Then
                            pb_sArguments = arguments(2).Trim
                        End If
                    Else
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                            Using regKey As RegistryKey = baseKey.CreateSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                                If regKey IsNot Nothing Then
                                    regKey.SetValue("LastBoot", "", RegistryValueKind.String)
                                    regKey.Close()
                                End If
                            End Using
                            baseKey.Close()
                        End Using
                    End If
                End If
            Else
                CTSettings.Instance.subjectNameSubCD = MY_SUBJECT_CODE
                CTSettings.Instance.subjectNameSubJP = CTSettings.Instance.subjectNameJP

                If arguments.GetUpperBound(0) = 1 Then
                    pb_sArguments = arguments(UBound(arguments)).Trim
                End If
            End If

            If bBoot Then
                Exit Function
            End If

            '設定の取得
            If bResult Then
                ReadCTSetting()
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            setSubjectCode = bResult
        End Try

    End Function

    Public Sub ReadCTSetting()

        Try
            With CtCommonSettings.Instance

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            .useProxy = (regKey.GetValue("UseProxy", "").ToString.ToLower = "true")
                            .proxyURL = regKey.GetValue("ProxyURL", "")
                            .proxyPort = regKey.GetValue("ProxyPort", "80")
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            .initInstallDir = regKey.GetValue("InstallDir", "")
                            .databaseDir = regKey.GetValue("DatabaseDir", "")
                            .initTempDir = regKey.GetValue("TempDir", "")
                            .dataDir = regKey.GetValue("DataDir", "")
                            .sourceDir = regKey.GetValue("SourceDir", "")
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN & "\INFO", RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            .companyName = regKey.GetValue("CompanyName", "")
                            .productID = regKey.GetValue("ProductID", "")
                            .productName = regKey.GetValue("ProductName", "")
                            .productVersion = regKey.GetValue("ProductVersion", "")
                            .serialKey = regKey.GetValue("SerialNum", "")
                            .userName = regKey.GetValue("UserName", "")
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using

            End With

            With CTUserSettings.Instance

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                        If regKey IsNot Nothing Then
                            .defTemplate = regKey.GetValue("DefaultTemplate", "")
                            .installFlag = regKey.GetValue("InstallFlag", "")
                            .testMakeOption = regKey.GetValue("TestMakeOption", TESTMAKE_AUTO)
                            .testMakeHistory = regKey.GetValue("TestMakeRecord", TESTMAKE_HISTORYYES)
                            .testMakeOrder = Val(regKey.GetValue("TestMondaiOrder", "0"))
                            .testMondaiUnit = Val(regKey.GetValue("TestMondaiUnit", "1"))
                            .testOutPutInfo = regKey.GetValue("TestOutputInfo", "11111100000")
                            .initDocApp = regKey.GetValue("WpApp", "")
                            .userLevel = regKey.GetValue("UserLevel", USERLEVEL_NORMAL)
                            .updateMode = Val(regKey.GetValue("WebUpdateMode", "1"))
                            .updateTest = (regKey.GetValue("WebUpdateTest", "True").ToString.ToLower = "true")
                            .showDialogDocOpened = (regKey.GetValue("ShowDialogDocOpened", "True").ToString.ToLower = "true")
                            .showDialogCopytool = (regKey.GetValue("ShowDialogCopytool", "True").ToString.ToLower = "true")
                            .showDialogWebUpdate = (regKey.GetValue("ShowDialogWebUpdate", "True").ToString.ToLower = "true")
                            .showDialogTrayClear = (regKey.GetValue("ShowDialogTrayClear", "True").ToString.ToLower = "true")
                            .columnsOrderResult = regKey.GetValue("ColumnsOrderResult", COLUMNS_ORDER_RESULT)
                            .columnsOrderWel = regKey.GetValue("ColumnsOrderWel", COLUMNS_ORDER_WEL)
                            .areaPreviewWidth = regKey.GetValue("AreaPreviewWidth", AREA_PREVIEW_WIDTH)
                            .textSize = Val(regKey.GetValue("TextSize", "0"))
                            .enableSound = (regKey.GetValue("EnableSound", "True").ToString.ToLower = "true")
                            .darkMode = regKey.GetValue("DarkMode", 0)
                            .metaCharAsterisk = (regKey.GetValue("MetaCharAsterisk", "False").ToString.ToLower = "true")
                            .modernUI = (regKey.GetValue("ModernUI", "True").ToString.ToLower = "true")
                            regKey.Close()
                        Else
                            .defTemplate = ""
                            .installFlag = ""
                            .testMakeOption = TESTMAKE_AUTO
                            .testMakeHistory = TESTMAKE_HISTORYYES
                            .testMakeOrder = 0
                            .testMondaiUnit = 1
                            .testOutPutInfo = "11111100000"
                            .initDocApp = ""
                            .userLevel = USERLEVEL_NORMAL
                            .updateMode = 1
                            .updateTest = True
                            .showDialogDocOpened = True
                            .showDialogCopytool = True
                            .showDialogWebUpdate = True
                            .showDialogTrayClear = True
                            .columnsOrderResult = COLUMNS_ORDER_RESULT
                            .columnsOrderWel = COLUMNS_ORDER_WEL
                            .areaPreviewWidth = AREA_PREVIEW_WIDTH
                            .textSize = 0
                            .enableSound = True
                            .darkMode = 0
                            .metaCharAsterisk = False
                            .modernUI = True
                        End If
                    End Using
                    baseKey.Close()
                End Using

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub SaveCTSetting(ByVal typObject As SET_OPTION)

        Try
            pb_bConfigWriteSuccess = True

            With CtCommonSettings.Instance

                If (Not IsNothing(typObject.txtDataDir)) And CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_ADMIN.ToLower Then

                    .useProxy = typObject.chkUseProxy.IsChecked
                    .proxyURL = typObject.txtProxyURL.Text.Trim
                    .proxyPort = typObject.txtProxyPort.Text.Trim

                    Call SetRegValueUAC()
                    Call SetRegValueUAC(False, , "", "DataDir", System.IO.Path.GetFullPath(typObject.txtDataDir.Text))
                    Call SetRegValueUAC(False, False, , "UseProxy", .useProxy.ToString)
                    Call SetRegValueUAC(False, False, , "ProxyURL", .proxyURL)
                    Call SetRegValueUAC(False, False, , "ProxyPort", .proxyPort)
                    Dim bResult As Boolean = SetRegValueUAC(False)
                    If Not bResult Then
                        MessageBox.Show(MSG_ERR_041, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    End If
                    Call SetRegValueUAC()
                    If Not bResult Then
                        Exit Sub
                    End If

                End If

            End With

            With CTUserSettings.Instance

                .defTemplate = typObject.lboxPaperFormat.SelectedItem.ToString
                .metaCharAsterisk = IIf(typObject.chkMetaCharAsterisk.IsChecked, True, False)

                If Not IsNothing(typObject.rdoAuto) Then
                    .testMakeOption = IIf(typObject.rdoAuto.IsChecked, TESTMAKE_AUTO, TESTMAKE_MANUAL)
                End If

                .testMakeHistory = IIf(typObject.chkHistory.IsChecked, TESTMAKE_HISTORYYES, TESTMAKE_HISTORYNO)

                If typObject.rdoKougo.IsChecked = True Then
                    .testMakeOrder = 0
                ElseIf typObject.rdoToiSOnota.IsChecked = True Then
                    .testMakeOrder = 1
                Else
                    .testMakeOrder = 2
                End If

                If typObject.rdoUnitDai.IsChecked = True Then
                    .testMondaiUnit = 0
                Else
                    .testMondaiUnit = 1
                End If

                .testOutPutInfo = IIf(typObject.chkOPutToi.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutAns.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutExp.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutFileNo.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutNendo.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutSetumon.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutTangen.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutMemo.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutJoken.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutBunrui.IsChecked, "1", "0") &
                                  IIf(typObject.chkOPutBikou.IsChecked, "1", "0")

                Dim oWpObj As Object = Nothing
                If typObject.rdoWord.IsChecked = True Then
                    .initDocApp = DOCAPP_WORD
                    Try
                        oWpObj = CreateObject("Word.Application")
                        oWpObj.Visible = False
                    Catch ex As Exception
                        MessageBox.Show(MSG_ERR_021, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    End Try
                    Try
                        oWpObj.Application.Quit()
                    Catch ex As Exception
                    End Try
                    oWpObj = Nothing
                Else
                    .initDocApp = DOCAPP_ICHITARO
                    Try
                        oWpObj = CreateObject("JXW.Application")
                    Catch ex As Exception
                        MessageBox.Show(MSG_ERR_022, MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Exclamation)
                    End Try
                    Try
                        oWpObj.Quit()
                    Catch ex As Exception
                    End Try
                    'oWpObj = Nothing
                End If

                If typObject.rdoUpdateManual.IsChecked = True Then
                    .updateMode = 3
                ElseIf typObject.rdoUpdateDay.IsChecked = True Then
                    .updateMode = 0
                ElseIf typObject.rdoUpdateWeek.IsChecked = True Then
                    .updateMode = 1
                ElseIf typObject.rdoUpdateMonth.IsChecked = True Then
                    .updateMode = 2
                End If

                If typObject.chkUpdateTest.IsChecked = True Then
                    .updateTest = 1
                Else
                    .updateTest = 0
                End If

                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                    Using regKey As RegistryKey = baseKey.CreateSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.ReadWriteSubTree)
                        If regKey IsNot Nothing Then
                            regKey.SetValue("DefaultTemplate", .defTemplate, RegistryValueKind.String)
                            regKey.SetValue("TestMakeOption", .testMakeOption, RegistryValueKind.String)
                            regKey.SetValue("TestMakeRecord", .testMakeHistory, RegistryValueKind.String)
                            regKey.SetValue("TestMondaiOrder", .testMakeOrder.ToString, RegistryValueKind.String)
                            regKey.SetValue("TestMondaiUnit", .testMondaiUnit.ToString, RegistryValueKind.String)
                            regKey.SetValue("TestOutputInfo", .testOutPutInfo, RegistryValueKind.String)
                            regKey.SetValue("WpApp", .initDocApp, RegistryValueKind.String)
                            regKey.SetValue("UserLevel", .userLevel, RegistryValueKind.String)
                            regKey.SetValue("WebUpdateMode", .updateMode.ToString, RegistryValueKind.String)
                            regKey.SetValue("WebUpdateTest", .updateTest.ToString, RegistryValueKind.String)
                            'TODO:以下の項目は都度の保存でよいかもしれない
                            '----↓
                            regKey.SetValue("ShowDialogDocOpened", .showDialogDocOpened.ToString, RegistryValueKind.String)
                            regKey.SetValue("ShowDialogCopytool", .showDialogCopytool.ToString, RegistryValueKind.String)
                            regKey.SetValue("ShowDialogWebUpdate", .showDialogWebUpdate.ToString, RegistryValueKind.String)
                            regKey.SetValue("ShowDialogTrayClear", .showDialogTrayClear.ToString, RegistryValueKind.String)
                            regKey.SetValue("ColumnsOrderResult", .columnsOrderResult, RegistryValueKind.String)
                            regKey.SetValue("ColumnsOrderWel", .columnsOrderWel, RegistryValueKind.String)
                            regKey.SetValue("AreaPreviewWidth", .areaPreviewWidth.ToString, RegistryValueKind.String)
                            regKey.SetValue("TextSize", .textSize.ToString, RegistryValueKind.String)
                            regKey.SetValue("EnableSound", .enableSound.ToString, RegistryValueKind.String)
                            regKey.SetValue("DarkMode", .darkMode.ToString, RegistryValueKind.String)
                            regKey.SetValue("MetaCharAsterisk", .metaCharAsterisk.ToString, RegistryValueKind.String)
                            regKey.SetValue("ModernUI", .modernUI.ToString, RegistryValueKind.String)
                            '----↑
                            regKey.Close()
                        End If
                    End Using
                    baseKey.Close()
                End Using

            End With

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub RecordWebUpdateMode(ByRef nMode As Integer)

        Try
            SetRegValue("WebUpdateMode", nMode)

        Catch ex As Exception
        End Try

    End Sub

    Public Sub RecordWebUpdateTime()

        Try
            SetRegValue("WebUpdateTime", Format(Now(), FORMAT_DATETIME))

        Catch ex As Exception
        End Try

    End Sub

    Public Sub RecordColumnsOrderResult()

        Try
            SetRegValue("ColumnsOrderResult", CTUserSettings.Instance.columnsOrderResult)

        Catch ex As Exception
        End Try

    End Sub

    Public Sub RecordColumnsOrderWel()

        Try
            SetRegValue("ColumnsOrderWel", CTUserSettings.Instance.columnsOrderWel)

        Catch ex As Exception
        End Try

    End Sub

    Public Sub RecordAreaPreviewWidth()

        Try
            SetRegValue("AreaPreviewWidth", CTUserSettings.Instance.areaPreviewWidth)

        Catch ex As Exception
        End Try

    End Sub

    Public Function SetRegValue(ByVal sName As String, ByVal sValue As String) As Boolean

        SetRegValue = True

        Try
            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.CreateSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.ReadWriteSubTree)
                    If regKey IsNot Nothing Then
                        regKey.SetValue(sName, sValue, RegistryValueKind.String)
                        regKey.Close()
                    End If
                End Using
                baseKey.Close()
            End Using

        Catch ex As Exception
            SetRegValue = False
        End Try

    End Function

    Public Function SetRegValueUAC(Optional ByVal bReset As Boolean = True,
                                   Optional ByVal bSubject As Boolean = True,
                                   Optional ByVal sKey As String = "",
                                   Optional ByVal sName As String = "",
                                   Optional ByVal sValue As String = "") As Boolean

        SetRegValueUAC = True

        Try
            If bReset Then
                Erase pv_sSetValueHKLM
                Exit Function
            End If

            If sKey = "" And sName = "" And sValue = "" Then

                Dim sTempPath As String = IO.Path.GetTempFileName()
                Dim proc As New Process
                Dim nExitCode As Integer = -1

                Try
                    IO.File.WriteAllLines(sTempPath, pv_sSetValueHKLM, System.Text.Encoding.GetEncoding("Shift_JIS"))
                    With proc
                        .StartInfo.FileName = System.IO.Path.Combine(CtCommonSettings.Instance.initInstallDir, TOOL_REGISTRY)
                        .StartInfo.Arguments = """" & sTempPath & """"
                        .Start()
                        .WaitForExit()
                        nExitCode = .ExitCode
                        Debug.WriteLine("ExitCode = " & .ExitCode.ToString)
                        .Close()
                    End With

                Catch ex As Exception
                    Erase pv_sSetValueHKLM
                    SetRegValueUAC = False
                    If Err.Number = 5 Then
                        proc.Close()
                        Debug.WriteLine("ユーザによる起動取り消し")
                    Else
                        MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                        MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
                        Exit Function
                    End If
                End Try

                Try
                    My.Computer.FileSystem.DeleteFile(sTempPath)
                Catch ex As Exception
                End Try

                Erase pv_sSetValueHKLM

                If 0 <> nExitCode Then
                    SetRegValueUAC = False
                End If

            Else
                Dim nIndex As Integer
                If pv_sSetValueHKLM Is Nothing Then
                    nIndex = 0
                    ReDim pv_sSetValueHKLM(nIndex + 2)
                Else
                    nIndex = UBound(pv_sSetValueHKLM) + 1
                    ReDim Preserve pv_sSetValueHKLM(nIndex + 2)
                End If
                pv_sSetValueHKLM(nIndex + 0) = "JC_EDU\CT" & CTYEAR & IIf(bSubject, "\" & CTSettings.Instance.subjectNameEN, "") & IIf("" = sKey, "", "\" & sKey)
                pv_sSetValueHKLM(nIndex + 1) = sName
                pv_sSetValueHKLM(nIndex + 2) = sValue
            End If

        Catch ex As Exception
            SetRegValueUAC = False
        End Try

    End Function

    Public Declare Function IsUserAnAdmin Lib "shell32.dll" () As Boolean
    Public Function IsAdministratorsMember() As Boolean
        'Dim wi As System.Security.Principal.WindowsIdentity = System.Security.Principal.WindowsIdentity.GetCurrent()
        'Dim wp As New System.Security.Principal.WindowsPrincipal(wi)
        'Return wp.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator)

        'Using pc As New PrincipalContext(ContextType.Machine)
        '    Dim up As UserPrincipal = UserPrincipal.Current
        '    '"S-1-5-32-544"はローカルAdministratorsグループを示すSID
        '    Dim gp As GroupPrincipal = GroupPrincipal.FindByIdentity(pc, "S-1-5-32-544")
        '    Return up.IsMemberOf(gp)
        'End Using

        Dim results As String = ""
        Dim p As New System.Diagnostics.Process()
        'If pb_enumWindowsPlatformID = WindowsPlatformID.WINDOWS_XP Then
        '    With p
        '        .StartInfo.FileName = System.Environment.GetEnvironmentVariable("ComSpec")
        '        .StartInfo.UseShellExecute = False
        '        .StartInfo.RedirectStandardOutput = True
        '        .StartInfo.RedirectStandardInput = False
        '        .StartInfo.CreateNoWindow = True
        '        .StartInfo.Arguments = "/c net localgroup administrators | find /I ""%USERNAME%"""
        '        .Start()
        '        results = .StandardOutput.ReadToEnd()
        '        .WaitForExit()
        '        .Close()
        '    End With
        '    With p
        '        .StartInfo.FileName = System.Environment.GetEnvironmentVariable("ComSpec")
        '        .StartInfo.UseShellExecute = False
        '        .StartInfo.RedirectStandardOutput = True
        '        .StartInfo.RedirectStandardInput = False
        '        .StartInfo.CreateNoWindow = True
        '        .StartInfo.Arguments = "/c net localgroup admins | find /I ""%USERNAME%"""
        '        .Start()
        '        results &= .StandardOutput.ReadToEnd()
        '        .WaitForExit()
        '        .Close()
        '    End With
        '    Console.WriteLine(results)
        '    Return (0 < InStr(results.ToLower, Environment.UserName.ToLower)) Or IsUserAnAdmin()
        'Else
        With p
            .StartInfo.FileName = System.Environment.GetEnvironmentVariable("ComSpec")
            .StartInfo.UseShellExecute = False
            .StartInfo.RedirectStandardOutput = True
            .StartInfo.RedirectStandardInput = False
            .StartInfo.CreateNoWindow = True
            .StartInfo.Arguments = "/c whoami /groups | find /I ""Administrator"""
            .Start()
            results = .StandardOutput.ReadToEnd()
            .WaitForExit()
            .Close()
        End With
        With p
            .StartInfo.FileName = System.Environment.GetEnvironmentVariable("ComSpec")
            .StartInfo.UseShellExecute = False
            .StartInfo.RedirectStandardOutput = True
            .StartInfo.RedirectStandardInput = False
            .StartInfo.CreateNoWindow = True
            .StartInfo.Arguments = "/c whoami /groups | find /I ""Admins"""
            .Start()
            results &= .StandardOutput.ReadToEnd()
            .WaitForExit()
            .Close()
        End With
        Console.WriteLine(results)
        Return (0 < InStr(results.ToLower, "Administrators".ToLower)) Or (0 < InStr(results.ToLower, "Admins".ToLower))
        'End If

    End Function

    Public Function IsAdminInstall() As Boolean

        IsAdminInstall = (CtCommonSettings.Instance.serialKey.Replace("-", "") = MY_SERIAL_MASTER.Replace("-", "")) Or
                         (CtCommonSettings.Instance.serialKey.Replace("-", "") = MY_SERIAL_UPGRAD.Replace("-", ""))

    End Function
#End Region

#Region "<<<< 項目操作関係 >>>>"
    Public Function GetYearFromFileName(ByVal sFileName As String) As Integer

        Dim sNendo As String
        Dim nYear As Integer

        GetYearFromFileName = 0

        Try
            If sFileName.Length > 7 Then
                If "a." = Right(sFileName, 5).Substring(0, 2) Then
                    sNendo = Right(sFileName, 12).Substring(0, 1) '2010年度以降の解答ファイル
                Else
                    sNendo = Right(sFileName, 11).Substring(0, 1)
                End If
            Else
                sNendo = sFileName.Substring(0, 1)
            End If
            nYear = 2000 + YEARCODE.IndexOf(sNendo)
            If 2000 <= nYear Then
                GetYearFromFileName = nYear
            End If

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function
#End Region

#Region "<<<< 旧製品アンインストール >>>>"
    Public Sub UninstallOldProgram()

        If MY_SUBJECT_CODE = "Y1" Or MY_SUBJECT_CODE = "Y2" Or MY_SUBJECT_CODE = "Z1" Then
            If Not IsCanUninstall() Then
                Exit Sub
            End If
        End If

        If CTSettings.Instance.userLevelWindows = "" Then
            CTSettings.Instance.userLevelWindows = IIf(IsAdministratorsMember(), USERLEVEL_ADMIN, USERLEVEL_NORMAL)
        End If

        If CTSettings.Instance.userLevelWindows.ToLower = USERLEVEL_ADMIN.ToLower Then

            Try
                Dim sUninstallProject As String = PROJECT_LONGNAME & CInt(CTYEAR - 1).ToString("D4")
                Dim sUninstallProg As String = ""

                Select Case MY_SUBJECT_CODE
                    Case "Y1"
                        sUninstallProg = sUninstallProject & "理科１"
                    Case "Y2"
                        sUninstallProg = sUninstallProject & "理科２"
                    Case "Z1"
                        sUninstallProg = sUninstallProject & "社会１"
                    Case "Z2"
                        sUninstallProg = sUninstallProject & "社会２"
                    Case Else
                        sUninstallProg = sUninstallProject & CTSettings.Instance.subjectNameJP
                End Select

                Dim sUninstallString As String = GetUninstallCommand(sUninstallProg)

                If sUninstallString <> "" Then

                    Select Case MessageBox.Show("ここで " & sUninstallProg & " をアンインストールしますか？", MSGTTL_ASK, MessageBoxButton.YesNo, MessageBoxImage.Question)
                        Case MsgBoxResult.Yes
                            Try
                                Dim proc As New Process()
                                With proc
                                    .StartInfo.FileName = sUninstallString.Substring(0, sUninstallString.IndexOf("/") - 1)      'MsiExec.exe
                                    .StartInfo.Arguments = "/qn " & sUninstallString.Substring(sUninstallString.IndexOf("/"))   '/qn /X{8AEE172D-5364-48FF-9DB1-9F841040DFA9}
                                    Debug.WriteLine("[" & .StartInfo.FileName & "]")
                                    Debug.WriteLine("[" & .StartInfo.Arguments & "]")
                                    .Start()
                                    .WaitForExit()
                                End With

                                Dim proc2 As New Process
                                Dim iExitCode As Integer = -1
                                Try
                                    With proc2
                                        .StartInfo.FileName = System.IO.Path.Combine(CtCommonSettings.Instance.initInstallDir, TOOL_REGISTRY)
                                        .StartInfo.Arguments = "del " & sUninstallProject & "\" & CTSettings.Instance.subjectNameEN
                                        .Start()
                                        .WaitForExit()
                                        iExitCode = .ExitCode
                                        Debug.WriteLine("ExitCode = " & .ExitCode.ToString)
                                        .Close()
                                    End With

                                Catch ex As Exception
                                    If Err.Number = 5 Then
                                        proc2.Close()
                                        Debug.WriteLine("ユーザによる起動取り消し")
                                    Else
                                        MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                                                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
                                        Exit Sub
                                    End If
                                End Try

                            Catch ex As Exception
                                MessageBox.Show(sUninstallProg & " をアンインストールできませんでした。", MSGTTL_ASK, MessageBoxButton.OK, MessageBoxImage.Warning)
                            End Try
                        Case Else
                            Exit Select
                    End Select

                End If

            Catch ex As Exception
            End Try

        End If

    End Sub

    Private Function IsCanUninstall() As Boolean

        IsCanUninstall = False

        Dim filesOLD As System.IO.FileInfo()
        Dim filesNEW As System.IO.FileInfo()
        Dim sIndexOLD As String = ""
        Dim sIndexNEW As String = ""

        Dim sDBDir As String = ""

        '過年度のデータベースフォルダに、未インストール状態のmdbが残っているかチェック
        Try
            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & PROJECT_NAME & CInt(CTYEAR - 1).ToString("D4") & "\" & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        sDBDir = regKey.GetValue("DatabaseDir", "")
                        regKey.Close()
                    Else
                        Exit Function '過年度が存在しない
                    End If
                End Using
                baseKey.Close()
            End Using
            Dim di As New System.IO.DirectoryInfo(sDBDir)
            filesOLD = di.GetFiles("IndexTbl_?_v100.mdb", System.IO.SearchOption.TopDirectoryOnly)
            If 0 < filesOLD.Length Then
                Dim ary As String()
                ReDim ary(filesOLD.GetUpperBound(0))
                For n As Integer = ary.GetLowerBound(0) To ary.GetUpperBound(0)
                    ary(n) = filesOLD(n).Name.ToLower.Replace("indextbl_", "").Replace("_v100.mdb", "")
                Next
                Array.Sort(ary)
                For n As Integer = ary.GetLowerBound(0) To ary.GetUpperBound(0)
                    sIndexOLD &= ary(n)
                Next
                sIndexOLD = sIndexOLD.ToUpper
            End If

        Catch ex As Exception
            Exit Function
        End Try

        '今年度のデータベースフォルダに、未インストール状態のmdbが残っているかチェック
        Try
            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\CT" & PROJECT_NAME & CTYEAR & "\" & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        sDBDir = regKey.GetValue("DatabaseDir", "")
                        regKey.Close()
                    Else
                        Exit Function '今年度が存在しない
                    End If
                End Using
                baseKey.Close()
            End Using
            Dim di As New System.IO.DirectoryInfo(sDBDir)
            filesNEW = di.GetFiles("IndexTbl_?_v100.mdb", System.IO.SearchOption.TopDirectoryOnly)
            If 0 < filesNEW.Length Then
                Dim ary As String()
                ReDim ary(filesNEW.GetUpperBound(0))
                For n As Integer = ary.GetLowerBound(0) To ary.GetUpperBound(0)
                    ary(n) = filesNEW(n).Name.ToLower.Replace("indextbl_", "").Replace("_v100.mdb", "")
                Next
                Array.Sort(ary)
                For n As Integer = ary.GetLowerBound(0) To ary.GetUpperBound(0)
                    sIndexNEW &= ary(n)
                Next
                sIndexNEW = sIndexNEW.ToUpper
            Else
                IsCanUninstall = True '今年度の未実行mdbが存在しない
            End If

        Catch ex As Exception
            Exit Function
        End Try

        If Not IsCanUninstall Then
            If sIndexOLD.ToLower = sIndexNEW.ToLower Then
                IsCanUninstall = True '過年度と今年度の未実行mdbが同じ
            End If
        End If

    End Function

    Private Function GetUninstallCommand(ByVal sProgramName As String) As String

        GetUninstallCommand = ""

        Dim baseKeyName As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\"

        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
            Using rParentKey As RegistryKey = baseKey.OpenSubKey(baseKeyName, RegistryKeyPermissionCheck.Default)
                Dim arySubKeyNames As String() = rParentKey.GetSubKeyNames()
                For Each subKeyName As String In arySubKeyNames
                    Debug.WriteLine(subKeyName)
                    Using rSubKey As RegistryKey = baseKey.OpenSubKey(baseKeyName & subKeyName)
                        If rSubKey IsNot Nothing Then
                            Try
                                If rSubKey.GetValue("Publisher").ToString = "株式会社ジェイシー教育研究所" And
                                   rSubKey.GetValue("DisplayName").ToString = sProgramName Then
                                    GetUninstallCommand = rSubKey.GetValue("UninstallString").ToString
                                    Debug.WriteLine("Found!!")
                                    Exit For
                                End If
                                rSubKey.Close()
                            Catch ex As Exception
                            End Try
                        End If
                    End Using
                Next
                rParentKey.Close()
            End Using
            baseKey.Close()
        End Using

        Debug.WriteLine(GetUninstallCommand)

    End Function
#End Region
End Module
