Imports System.ComponentModel

Public Class AlertDaimonWindow

    Private pv_bWindowClose As Boolean = False

    Private Sub AlertDaimonWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

    End Sub

    Private Sub AlertDaimonWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub btnOK_Click(sender As Object, e As RoutedEventArgs) Handles btnOK.Click

        pb_nIsDaimonCancel = 1

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Sub btnOK2_Click(sender As Object, e As RoutedEventArgs) Handles btnOK2.Click

        pb_nIsDaimonCancel = 2

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As RoutedEventArgs) Handles btnCancel.Click

        pb_nIsDaimonCancel = 0

        pv_bWindowClose = True
        Me.Close()

    End Sub

End Class
