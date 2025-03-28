Imports System.Windows.Threading

Module mdlAutoRun

#Region "<<<< 定数 >>>>"
    Public Const CTYEAR As String = "2025"                      '年度
    Public Const KEY_REPLACE_CTYEAR As String = "$$CTYEAR$$"    '年度置換キーワード
#End Region

#Region "<<<< 変数 >>>>"
#End Region

#Region "<<<< メッセージ >>>>"
    Public Const MSGTTL_ERR As String = "エラー"
    Public Const MSGTTL_MSG As String = "メッセージ"
    Public Const MSGTTL_ASK As String = "確認"

    Public Const MSG_ERR_001 As String = "はじめにファイル（"
    Public Const MSG_ERR_002 As String = "PDFマニュアル（"
    Public Const MSG_ERR_003 As String = "）が見つかりません"
    Public Const MSG_ERR_004 As String = "MS-EXCELなど .xls ファイルを開くソフトが必要です。"
    Public Const MSG_ERR_007 As String = "セットアッププログラムが見つかりません"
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
