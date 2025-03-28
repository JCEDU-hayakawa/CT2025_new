Imports System.ComponentModel

Public Class UpdateProgressWindow

    Public pv_bWindowClose As Boolean = False

    Private Sub UpdateProgressWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        Me.Title = PROJECT_NAME & CTYEAR & " Webアップデート"

    End Sub

    Private Sub UpdateProgressWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

End Class
