Imports System.Windows.Threading

Module mdlCTMenu

#Region "<<<< 定数 >>>>"
    Public Const CTYEAR As String = "2025"                                  '年度
    Public Const PROJECT_NAME As String = "CT" & CTYEAR & "Menu"            'プロジェクト名称
    Public Const KEY_REPLACE_CTYEAR As String = "$$CTYEAR$$"                '年度置換キーワード
    Public Const TOOL_REGISTRY As String = "CTRegTool.exe"                  'レジストリ操作ツール
#End Region

#Region "<<<< 変数 >>>>"
    Public pb_sNameJP As String() = {"英語", "数学", "国語", "理科1", "理科2", "社会1", "社会2"}
    Public pb_sNameEN As String() = {"English", "Mathematics", "Japanese", "Science1", "Science2", "Society1", "Society2"}
    Public pb_sCode As String() = {"E", "M", "J", "Y1", "Y2", "Z1", "Z2"}
#End Region

#Region "<<<< メッセージ >>>>"
    Public Const MSGTTL_ERR As String = "エラー"
    Public Const MSGTTL_MSG As String = "メッセージ"
    Public Const MSGTTL_ASK As String = "確認"

    Public Const MSG_ERR_S001 As String = "起動メニューは２つ同時には起動できません。"

    Public Const MSG_ERR_001 As String = "PDFマニュアル（"
    Public Const MSG_ERR_002 As String = "ファイル（"
    Public Const MSG_ERR_003 As String = "）が見つかりません"
    Public Const MSG_ERR_004 As String = "起動プログラムが見つかりません"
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
#End Region

#Region "<<<< 処理 >>>>"
#End Region

End Module
