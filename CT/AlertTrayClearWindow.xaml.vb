Imports System.ComponentModel

Public Class AlertTrayClearWindow

    Private pv_bWindowClose As Boolean = False
    Private pv_bYesNo As Boolean = False

    Private Sub AlertTrayClearWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        pv_bYesNo = False
        chkDontCare.IsChecked = False

        lblMessage.Content = "トレイにある問題を削除しますか？"

    End Sub

    Private Sub AlertTrayClearWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub btnYes_Click(sender As Object, e As RoutedEventArgs) Handles btnYes.Click

        pv_bYesNo = True

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Sub btnNo_Click(sender As Object, e As RoutedEventArgs) Handles btnNo.Click

        pv_bYesNo = False

        pv_bWindowClose = True
        Me.Close()

    End Sub


    Public Function IsClearYes() As Boolean

        IsClearYes = Me.pv_bYesNo

    End Function

    Public Function IsDontCare() As Boolean

        IsDontCare = Me.chkDontCare.IsChecked

    End Function

End Class
