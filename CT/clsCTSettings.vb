Imports System.IO
Imports System.Text
Imports System.Runtime.Serialization.Formatters.Binary
Imports Microsoft.Win32

<Serializable()>
Public Class CTSettings

    Private _subjectNameEN As String                               '科目名（英語）
    Private _subjectNameJP As String                               '科目名（日本語）
    Private _subjectNameSubCD As String                            '科目細分化コード   ：理科、社会以外は 科目コード と同一
    Private _subjectNameSubJP As String                            '科目細分化名（JPN）：理科、社会以外は 科目名（日本語）と同一
    Private _userLevelWindows As String                            'ユーザレベル（Windowsでの権限）

    Public Property subjectNameEN() As String
        Get
            Return _subjectNameEN
        End Get
        Set(ByVal Value As String)
            _subjectNameEN = Value
        End Set
    End Property

    Public Property subjectNameJP() As String
        Get
            Return _subjectNameJP
        End Get
        Set(ByVal Value As String)
            _subjectNameJP = Value
        End Set
    End Property

    Public Property subjectNameSubCD() As String
        Get
            Return _subjectNameSubCD
        End Get
        Set(ByVal Value As String)
            _subjectNameSubCD = Value
        End Set
    End Property

    Public Property subjectNameSubJP() As String
        Get
            Return _subjectNameSubJP
        End Get
        Set(ByVal Value As String)
            _subjectNameSubJP = Value
        End Set
    End Property

    Public Property userLevelWindows() As String
        Get
            Return _userLevelWindows
        End Get
        Set(ByVal Value As String)
            _userLevelWindows = Value
        End Set
    End Property

    Public Sub New()

        _subjectNameEN = ""
        _subjectNameJP = ""
        _subjectNameSubCD = ""
        _subjectNameSubJP = ""
        _userLevelWindows = ""

    End Sub

    Protected Overrides Sub Finalize()

        MyBase.Finalize()

    End Sub

    <NonSerialized()>
    Private Shared _instance As CTSettings
    <System.Xml.Serialization.XmlIgnore()>
    Public Shared Property Instance() As CTSettings
        Get
            If _instance Is Nothing Then
                _instance = New CTSettings
            End If
            Return _instance
        End Get
        Set(ByVal Value As CTSettings)
            _instance = Value
        End Set
    End Property

    Public Shared Function LoadFromXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using sr As New StreamReader(p, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CTSettings))
                Dim obj As Object = xs.Deserialize(sr)
                Instance = CType(obj, CTSettings)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromXmlFile = sResult
        End Try

    End Function

    Public Shared Function SaveToXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using sw As New StreamWriter(p, False, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CTSettings))
                xs.Serialize(sw, Instance)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            SaveToXmlFile = sResult
        End Try

    End Function

    Public Shared Function LoadFromBinaryFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using fs As New FileStream(p, FileMode.Open, FileAccess.Read)
                Dim bf As New BinaryFormatter
                Dim obj As Object = bf.Deserialize(fs)
                Instance = CType(obj, CTSettings)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromBinaryFile = sResult
        End Try

    End Function

    Public Shared Function SaveToBinaryFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using fs As New FileStream(p, FileMode.Create, FileAccess.Write)
                Dim bf As New BinaryFormatter
                bf.Serialize(fs, Instance)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            SaveToBinaryFile = sResult
        End Try

    End Function

    Public Shared Function LoadFromRegistry() As String

        Dim sResult As String = ""

        Try
            Using reg As RegistryKey = GetSettingRegistry()
                Dim bf As New BinaryFormatter
                Dim bs As Byte() = CType(reg.GetValue(""), Byte())
                Using ms As New MemoryStream(bs, False)
                    Instance = CType(bf.Deserialize(ms), CTSettings)
                End Using
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromRegistry = sResult
        End Try

    End Function

    Public Shared Function SaveToRegistry() As String

        Dim sResult As String = ""

        Try
            Using ms As New MemoryStream
                Dim bf As New BinaryFormatter
                bf.Serialize(ms, Instance)
                Using reg As RegistryKey = GetSettingRegistry()
                    reg.SetValue("", ms.ToArray())
                End Using
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            SaveToRegistry = sResult
        End Try

    End Function

    Private Shared Function GetSettingPath(Optional ByVal sProductName As String = "") As String

        Dim assembly = New ApplicationServices.AssemblyInfo(System.Reflection.Assembly.GetExecutingAssembly())
        Dim p As String = ""
        '#If USER_PREVIEW Then
        '        p = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location)
        '#Else
        p = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                      assembly.CompanyName),
                         IIf(sProductName <> "", sProductName, assembly.ProductName))
        System.IO.Directory.CreateDirectory(p)
        '#End If
        p = Path.Combine(p, IIf(sProductName <> "", sProductName, assembly.ProductName) + "Settings.config")

        Return p

    End Function

    Private Shared Function GetSettingRegistry() As RegistryKey

        Dim assembly = New ApplicationServices.AssemblyInfo(System.Reflection.Assembly.GetExecutingAssembly())
        Dim reg As RegistryKey = Registry.LocalMachine.CreateSubKey("Software" + System.IO.Path.PathSeparator +
                                                                    assembly.CompanyName + System.IO.Path.PathSeparator +
                                                                    assembly.ProductName)
        Return reg

    End Function

End Class
