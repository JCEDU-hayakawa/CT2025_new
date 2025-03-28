Imports System.Runtime.InteropServices
Imports Microsoft.Win32
Imports Ionic.Zip
Imports Ionic.Zlib

Public Class frmMain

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

    Public bBootDone As Boolean = False
    Public sResult As String = ""

    Public Sub New()

        ' この呼び出しは、Windows フォーム デザイナで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        ' コントロールボックスの[閉じる]ボタンの無効化
        Dim hMenu As IntPtr = GetSystemMenu(Me.Handle, 0)
        RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND)

    End Sub

    Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        If Not PGDIR_PATH Is Nothing Then

            Dim sPath As String = System.IO.Path.Combine(PGDIR_PATH, PROJECT_NAME & MYPRODUCT_YEAR & MYSUBJECT_CD & ".exe")
            Dim sArg As String = " noupdate"
            If bBootDone Then
                MsgBox(PROJECT_NAME & MYPRODUCT_YEAR & MYSUBJECT_NAMEJ & "を起動します。", MsgBoxStyle.OkOnly + MsgBoxStyle.Information, MY_TITLE)
                Process.Start(sPath, sArg)
            End If

        End If

    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        ' 終了フラグがセットされていない場合、フォームが閉じられるのを阻止
        If bFinished = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub frmMain_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.Text = MY_TITLE

        Dim sErrMsg As String = "アップデートできません。"

        Try
            With My.Application

                SAVE_ZIPNAME = System.IO.Path.Combine(Application.StartupPath, .CommandLineArgs(0))
                MYSUBJECT_CD = .CommandLineArgs(1)
                MYPRODUCT_VER = .CommandLineArgs(2)
                MYPRODUCT_YEAR = .CommandLineArgs(3)
                If MYPRODUCT_YEAR.Length <> 4 Then
                    MYPRODUCT_YEAR = "0000"
                End If

                Select Case MYSUBJECT_CD
                    Case "E"
                        MYSUBJECT_NAME = "English"
                        MYSUBJECT_NAMEJ = "英語"
                    Case "J"
                        MYSUBJECT_NAME = "Japanese"
                        MYSUBJECT_NAMEJ = "国語"
                    Case "M"
                        MYSUBJECT_NAME = "Mathematics"
                        MYSUBJECT_NAMEJ = "数学"
                    Case "Y1"
                        MYSUBJECT_CD = "Y1"
                        MYSUBJECT_CD2 = "" '"1"
                        MYSUBJECT_NAME = "Science1"
                        MYSUBJECT_NAMEJ = "理科（化学・生物）"
                    Case "Y2"
                        MYSUBJECT_CD = "Y2"
                        MYSUBJECT_CD2 = "" '"1"
                        MYSUBJECT_NAME = "Science2"
                        MYSUBJECT_NAMEJ = "理科（物理・地学）"
                    Case "Z1"
                        MYSUBJECT_CD = "Z1"
                        MYSUBJECT_CD2 = "" '"1"
                        MYSUBJECT_NAME = "Society1"
                        MYSUBJECT_NAMEJ = "社会（歴史・公民）"
                    Case "Z2"
                        MYSUBJECT_CD = "Z2"
                        MYSUBJECT_CD2 = "" '"1"
                        MYSUBJECT_NAME = "Society2"
                        MYSUBJECT_NAMEJ = "社会（地理）"
                End Select

            End With

            '---------- 他のプロセスの起動をチェック
            Dim mutexCheck As System.Threading.Mutex
            Try
                mutexCheck = New System.Threading.Mutex(False, "Global\" & PROJECT_NAME & MYPRODUCT_YEAR & MYSUBJECT_CD)
            Catch ex As ApplicationException
                MsgBox("センターTenが起動中です。センターTenのプログラムをすべて終了してから実行してください。", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, MY_TITLE)
                bFinished = True
                Me.Close()
                Exit Sub
            End Try
            If mutexCheck.WaitOne(10000, False) = True Then
                mutexCheck.ReleaseMutex()
            Else
                MsgBox("センターTenが起動中です。センターTenのプログラムをすべて終了してから実行してください。", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, MY_TITLE)
                bFinished = True
                Me.Close()
                Exit Sub
            End If
            mutexCheck.Close()
            '----------

            Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\" & PROJECT_NAME & MYPRODUCT_YEAR & "\" & MYSUBJECT_NAME, RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        DATADIR_PATH = regKey.GetValue("DataDir", "")
                        TEMPDIR_PATH = regKey.GetValue("TempDir", "")
                        DBDIR_PATH = regKey.GetValue("DatabaseDir", "")
                        PGDIR_PATH = regKey.GetValue("InstallDir", "")
                        regKey.Close()
                    End If
                End Using
                Using regKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\JC_EDU\" & PROJECT_NAME & MYPRODUCT_YEAR & "\" & MYSUBJECT_NAME & "\INFO", RegistryKeyPermissionCheck.Default)
                    If regKey IsNot Nothing Then
                        If MYPRODUCT_VER <= regKey.GetValue("ProductVersion", "") Then
                            MYSUBJECT_NAME = ""
                            sErrMsg = "すでにアップデート済みです。"
                        End If
                        regKey.Close()
                    End If
                End Using
                baseKey.Close()
            End Using

            If PGDIR_PATH Is Nothing Then
                sErrMsg = PROJECT_NAME & MYPRODUCT_YEAR & MYSUBJECT_NAMEJ & "がインストールされていません。" & vbCrLf & "インストールしてから実行してください。"
            End If

            If MYSUBJECT_NAME <> "" And
               DATADIR_PATH <> "" And
               TEMPDIR_PATH <> "" And
               DBDIR_PATH <> "" And
               PGDIR_PATH <> "" And
               System.IO.File.Exists(SAVE_ZIPNAME) And
               System.IO.File.Exists(System.IO.Path.Combine(Application.StartupPath, SYSTEM_DLLNAME)) Then
                bBootDone = True
            End If

        Catch ex As Exception

        End Try

        Me.Activate()

        If Not bBootDone Then

            MsgBox(sErrMsg, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, MY_TITLE)
            bFinished = True
            Me.Close()
            Exit Sub
        End If

    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click

        If MsgBox("アップデートせずに終了しますか？", MsgBoxStyle.YesNo + MsgBoxStyle.Question, MY_TITLE) = MsgBoxResult.Yes Then
            bFinished = True
            Me.Close()
        End If

    End Sub

    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click

        'Me.Visible = False

        Dim f2 As New frmConfirm2nd
        f2.ShowDialog(Me)

        Me.Visible = True

        If sResult = RESULT_OK Then

            'Try
            '    Kill(SAVE_ZIPNAME)
            'Catch ex As Exception
            'End Try

            bFinished = True
            Me.Close()
        End If

    End Sub

End Class
