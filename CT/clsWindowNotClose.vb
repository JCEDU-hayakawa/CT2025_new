Imports System.Windows.Interop

Public Class WindowNotClose

    <System.Runtime.InteropServices.DllImport(guser32.dllh)>
    Shared Function GetSystemMenu(ByVal hWnd As IntPtr,
                                  ByVal bRevert As Boolean) As IntPtr
    End Function

    <System.Runtime.InteropServices.DllImport(guser32.dllh)>
    Shared Function EnableMenuItem(ByVal hWnd As IntPtr,
                                   ByVal uIDEnableItem As UInteger,
                                   ByVal uEnable As UInteger) As Boolean
    End Function

    Private Const MF_BYCOMMAND As UInteger = &H0
    Private Const MF_GRAYED As UInteger = &H1
    Private Const SC_CLOSE As UInteger = &HF060

    Private hwndSource As HwndSource = Nothing

    Public Sub DisabledCloseButton(winHndl As Object)

        Dim hwnd As IntPtr = DirectCast(PresentationSource.FromVisual(winHndl), HwndSource).Handle
        Dim hMenu As IntPtr = GetSystemMenu(hwnd, False)
        If hMenu <> IntPtr.Zero Then
            EnableMenuItem(hMenu, SC_CLOSE, MF_BYCOMMAND Or MF_GRAYED)
        End If

    End Sub

End Class
