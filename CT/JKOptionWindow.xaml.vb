Imports System.ComponentModel
Imports System.Reflection

Public Class JKOptionWindow

    Public sResult As String = ""
    Public sJK1 As String = ""
    Public sJK2 As String = ""
    Public sJK3 As String = ""
    Public sNOT As String = ""

    Private pv_bWindowClose As Boolean = False

    Public Sub New(Optional ByVal sArgJK1 As String = "",
                   Optional ByVal sArgJK2 As String = "",
                   Optional ByVal sArgJK3 As String = "",
                   Optional ByVal sArgNOT As String = "")

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        sJK1 = sArgJK1
        sJK2 = sArgJK2
        sJK3 = sArgJK3
        sNOT = sArgNOT

    End Sub

    Private Sub JKOptionWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded

        Dim wnc As New WindowNotClose
        wnc.DisabledCloseButton(Me)

        optAND.IsChecked = True

        txtJK1.Text = sJK1
        txtJK2.Text = sJK2
        txtJK3.Text = sJK3
        txtNOT.Text = sNOT

    End Sub

    Private Sub JKOptionWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        If pv_bWindowClose = True Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If

    End Sub

    Private Sub btnOK_Click(sender As Object, e As RoutedEventArgs) Handles btnOK.Click

        If Not ConvJK() Then
            Exit Sub
        End If

        sJK1 = txtJK1.Text
        sJK2 = txtJK2.Text
        sJK3 = txtJK3.Text
        sNOT = txtNOT.Text

        sResult = sJK1 & IIf("" <> sJK2, IIf(optAND.IsChecked, " AND ", " OR ") & sJK2, "") _
                       & IIf("" <> sJK3, IIf(optAND.IsChecked, " AND ", " OR ") & sJK3, "") _
                       & IIf("" <> sNOT, IIf("" <> sJK1 Or "" <> sJK2 Or "" <> sJK3, " ", "") & "-" & sNOT, "")

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As RoutedEventArgs) Handles btnClear.Click

        txtJK1.Text = ""
        txtJK2.Text = ""
        txtJK3.Text = ""
        txtNOT.Text = ""

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As RoutedEventArgs) Handles btnCancel.Click

        sResult = ""

        pv_bWindowClose = True
        Me.Close()

    End Sub

    Private Function ConvJK() As Boolean

        ConvJK = False

        Try
            txtJK1.Text = Trim(txtJK1.Text.Replace("　", " "))
            Do While 0 < InStr(txtJK1.Text, "  ", CompareMethod.Text)
                txtJK1.Text = txtJK1.Text.Replace("  ", " ")
            Loop
            txtJK1.Text = txtJK1.Text.Replace(ChrW(&H201C), """") ' 全角の「"」を半角にする
            txtJK1.Text = txtJK1.Text.Replace(ChrW(&H201D), """") ' 全角の「"」を半角にする

            txtJK2.Text = Trim(txtJK2.Text.Replace("　", " "))
            Do While 0 < InStr(txtJK2.Text, "  ", CompareMethod.Text)
                txtJK2.Text = txtJK2.Text.Replace("  ", " ")
            Loop
            txtJK2.Text = txtJK2.Text.Replace(ChrW(&H201C), """") ' 全角の「"」を半角にする
            txtJK2.Text = txtJK2.Text.Replace(ChrW(&H201D), """") ' 全角の「"」を半角にする

            txtJK3.Text = Trim(txtJK3.Text.Replace("　", " "))
            Do While 0 < InStr(txtJK3.Text, "  ", CompareMethod.Text)
                txtJK3.Text = txtJK3.Text.Replace("  ", " ")
            Loop
            txtJK3.Text = txtJK3.Text.Replace(ChrW(&H201C), """") ' 全角の「"」を半角にする
            txtJK3.Text = txtJK3.Text.Replace(ChrW(&H201D), """") ' 全角の「"」を半角にする

            txtNOT.Text = Trim(txtNOT.Text.Replace("　", " "))
            Do While 0 < InStr(txtNOT.Text, "  ", CompareMethod.Text)
                txtNOT.Text = txtNOT.Text.Replace("  ", " ")
            Loop
            txtNOT.Text = txtNOT.Text.Replace(ChrW(&H201C), """") ' 全角の「"」を半角にする
            txtNOT.Text = txtNOT.Text.Replace(ChrW(&H201D), """") ' 全角の「"」を半角にする

            Dim sValue As String = ""

            sValue = txtJK1.Text
            If 0 < sValue.Length Then
                If sValue = "'" Then
                    sValue = ""
                ElseIf sValue = """" Then
                    sValue = ""
                ElseIf sValue = """""" Then
                    sValue = ""
                Else
                    If sValue.Substring(0, 1) <> """" Then
                        sValue = ("""" & sValue)
                    End If
                    If sValue.Substring(sValue.Length - 1, 1) <> """" Then
                        sValue = (sValue & """")
                    End If
                End If
            End If
            txtJK1.Text = sValue

            sValue = txtJK2.Text
            If 0 < sValue.Length Then
                If sValue = "'" Then
                    sValue = ""
                ElseIf sValue = """" Then
                    sValue = ""
                ElseIf sValue = """""" Then
                    sValue = ""
                Else
                    If sValue.Substring(0, 1) <> """" Then
                        sValue = ("""" & sValue)
                    End If
                    If sValue.Substring(sValue.Length - 1, 1) <> """" Then
                        sValue = (sValue & """")
                    End If
                End If
            End If
            txtJK2.Text = sValue

            sValue = txtJK3.Text
            If 0 < sValue.Length Then
                If sValue = "'" Then
                    sValue = ""
                ElseIf sValue = """" Then
                    sValue = ""
                ElseIf sValue = """""" Then
                    sValue = ""
                Else
                    If sValue.Substring(0, 1) <> """" Then
                        sValue = ("""" & sValue)
                    End If
                    If sValue.Substring(sValue.Length - 1, 1) <> """" Then
                        sValue = (sValue & """")
                    End If
                End If
            End If
            txtJK3.Text = sValue

            sValue = txtNOT.Text
            If 0 < sValue.Length Then
                If sValue = "'" Then
                    sValue = ""
                ElseIf sValue = """" Then
                    sValue = ""
                ElseIf sValue = """""" Then
                    sValue = ""
                End If
            End If
            txtNOT.Text = sValue

            ConvJK = True

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

End Class
