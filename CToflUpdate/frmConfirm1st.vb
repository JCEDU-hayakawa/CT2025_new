Imports System.Runtime.InteropServices
Imports Microsoft.Win32
Imports System.ComponentModel
Imports System.Linq

Public Class frmConfirm1st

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

    Public sResult As String = ""

    Public Sub New()

        ' この呼び出しは、Windows フォーム デザイナで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        ' コントロールボックスの[閉じる]ボタンの無効化
        Dim hMenu As IntPtr = GetSystemMenu(Me.Handle, 0)
        RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND)

    End Sub

    Private Sub frmConfirm1st_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        ' 終了フラグがセットされていない場合、フォームが閉じられるのを阻止
        If bFinished = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub frmConfirm1st_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.Text = MY_TITLE & " " & Me.Text

        Me.txtMessage.Text = sResult

    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click

        bFinished = True
        Me.Close()

    End Sub

End Class