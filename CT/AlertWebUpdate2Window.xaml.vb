Imports System.ComponentModel

Public Class AlertWebUpdate2Window

    Private pv_bWindowClose As Boolean = False

    Private pv_bCancel As Boolean = False

    Private Sub AlertWebUpdate2Window_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        chkDontCare.IsChecked = False

    End Sub

    Private Sub AlertWebUpdate2Window_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As RoutedEventArgs) Handles btnCancel.Click

        pv_bCancel = True

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Sub btnOK_Click(sender As Object, e As RoutedEventArgs) Handles btnOK.Click

        pv_bCancel = False

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Public Function IsCancel() As Boolean

        IsCancel = pv_bCancel

    End Function

    Public Function IsDontCare() As Boolean

        IsDontCare = Me.chkDontCare.IsChecked

    End Function

End Class
