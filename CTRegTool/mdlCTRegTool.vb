Imports Microsoft.Win32

Module mdlCTRegTool

    Private Const HKLM_BASE As String = "SOFTWARE\JC_EDU\"
    Private Const HKCU_BASE As String = "Software\JC_EDU\"

    Sub Main()

        Dim arguments As [String]() = Environment.GetCommandLineArgs()
        Dim nResult As Integer = 1

        Try
            If 2 = arguments.Length Then

                Dim sValues As String() = IO.File.ReadAllLines(arguments(1), System.Text.Encoding.GetEncoding("Shift_JIS"))

                If 2 <= sValues.Length Then

                    Try
                        Dim nIndex As Integer = 0
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                            Do
                                Using regKey As RegistryKey = baseKey.CreateSubKey("SOFTWARE\" & sValues(nIndex), RegistryKeyPermissionCheck.ReadWriteSubTree)
                                    regKey.SetValue(sValues(nIndex + 1), sValues(nIndex + 2), RegistryValueKind.String)
                                    nIndex += 3
                                    regKey.Close()
                                End Using
                            Loop While nIndex < sValues.Length
                            baseKey.Close()
                        End Using

                    Catch ex As Exception
                    End Try

                End If

            ElseIf 2 < arguments.Length Then

                If "del" = arguments(1) Or
                   "del2" = arguments(1) Then

                    Try
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                            baseKey.DeleteSubKeyTree(HKLM_BASE & arguments(2))
                            baseKey.Close()
                        End Using

                    Catch ex As Exception
                    End Try

                    Try
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                            baseKey.DeleteSubKeyTree(HKCU_BASE & arguments(2))
                            baseKey.Close()
                        End Using

                    Catch ex As Exception
                    End Try

                End If

                If "del2" = arguments(1) Then

                    Try
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                            baseKey.DeleteSubKeyTree(HKLM_BASE & arguments(3))
                            baseKey.Close()
                        End Using

                    Catch ex As Exception
                    End Try

                    Try
                        Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry32)
                            baseKey.DeleteSubKeyTree(HKCU_BASE & arguments(3))
                            baseKey.Close()
                        End Using

                    Catch ex As Exception
                    End Try

                End If

            End If

            nResult = 0

        Catch ex As Exception

        Finally
            Environment.ExitCode = nResult
        End Try

    End Sub

End Module
