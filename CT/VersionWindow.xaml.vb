Imports System.ComponentModel

Public Class VersionWindow

    Private pv_bWindowClose As Boolean = False

    Private Sub VersionWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        lblSubject.Content = PROJECT_LONGNAME & CTYEAR & " " & CTSettings.Instance.subjectNameSubJP
#If DEMO Then
        lblSubject.Content &= VERSION_DEMO
#End If
        lblVersion.Content = "Ver " & My.Application.Info.Version.ToString
        txtCopyright.Text = "Copyright(C)1995-" & CTYEAR & vbNewLine &
                            "JC Educational Institute. Inc." & vbNewLine &
                            "All rights reserved."
        lblName.Content = CtCommonSettings.Instance.userName.Trim
        lblHoujin.Content = CtCommonSettings.Instance.companyName.Trim
        lblSerial.Content = IIf("" <> CtCommonSettings.Instance.serialKey.Trim, CtCommonSettings.Instance.serialKey.Trim, "未登録")
        txtCoution.Text = "本製品は著作権により保護されていますので、許諾契約の範囲外で製品のすべてまたは一部を他人に譲渡・販売・複製したりネットワーク上でご使用になることはできません。" _
                           & vbNewLine & vbNewLine _
                           & "本製品はテスト作成や教材研究等のための教師用ソフトであり、コンピュータ室などで生徒向けにはご利用になれません。" _
                           & vbNewLine & vbNewLine
#If DEMO Then
        txtCoution.Text &= "この体験版は動作確認など導入検討の目的に限ってご使用になれます。収録している問題も含めて、本来の目的以外の使用を禁じます。"
#Else
        txtCoution.Text &= "その他、使用条件などについては、製品パッケージ裏面か、PDFマニュアル内のソフトウェア使用許諾契約をご覧ください。"
#End If

    End Sub

    Private Sub VersionWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub btnOK_Click(sender As Object, e As RoutedEventArgs) Handles btnOK.Click

        pv_bWindowClose = True
        Me.Close()

    End Sub

End Class
