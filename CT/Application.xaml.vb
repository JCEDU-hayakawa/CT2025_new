Imports Microsoft.Win32

Class Application

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        Dim bModernUI As Boolean = True
        Call setSubjectCode(True)
        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
            Using regKey As RegistryKey = baseKey.OpenSubKey(REG_ROOTPATH & CTSettings.Instance.subjectNameEN, RegistryKeyPermissionCheck.Default)
                If regKey IsNot Nothing Then
                    bModernUI = (regKey.GetValue("ModernUI", "True").ToString.ToLower = "true")
                    regKey.Close()
                Else
                    bModernUI = True
                End If
            End Using
            baseKey.Close()
        End Using

        Dim themeUri = String.Format(
            "pack://application:,,,/Themes/{0}.xaml", IIf(bModernUI, "Dictionary1", "Dictionary2"))
        Dim dict As New ResourceDictionary
        dict.Source = New Uri(themeUri)
        Application.Current.Resources.MergedDictionaries.Add(dict)

    End Sub

End Class
