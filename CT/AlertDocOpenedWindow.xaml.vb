Imports System.ComponentModel

Public Class AlertDocOpenedWindow

    Private pv_bWindowClose As Boolean = False
    Private pv_bModeMakeTest As Boolean = False

    Private Sub AlertDocOpenedWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        chkDontCare.IsChecked = False

        If pv_bModeMakeTest Then
            'lblMessage.Text = "テスト作成が完了しました&#xa;開かれたワープロファイルをご確認ください"
        Else
            lblMessage.Text = "ワープロファイルが表示されました"
        End If

    End Sub

    Private Sub AlertDocOpenedWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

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

    Public Function IsDontCare() As Boolean

        IsDontCare = Me.chkDontCare.IsChecked

    End Function

    Public Sub SetModeMakeTest(Optional ByVal bValue As Boolean = True)

        pv_bModeMakeTest = bValue

    End Sub

End Class
