Imports System.ComponentModel
Imports System.Reflection

Public Class AlertMakeTestWindow

    Private pv_bWindowClose As Boolean = False
    Private pv_bMakeTest As Boolean = False

    Private Sub AlertMakeTestWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

    End Sub

    Private Sub AlertMakeTestWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub btnOK_Click(sender As Object, e As RoutedEventArgs) Handles btnOK.Click

        pv_bMakeTest = True

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As RoutedEventArgs) Handles btnCancel.Click

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Public Function IsMakeTest() As Boolean

        IsMakeTest = pv_bMakeTest

    End Function

End Class
