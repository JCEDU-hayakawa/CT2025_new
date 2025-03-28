Imports System.IO
Imports System.Text
Imports System.Runtime.Serialization.Formatters.Binary
Imports Microsoft.Win32

<Serializable()>
Public Class CtCommonSettings

    Private _initInstallDir As String                              'インストール先ディレクトリ
    Private _databaseDir As String                                 'データベースファイルがインストールされたディレクトリ
    Private _initTempDir As String                                 'テンプレート文書のディレクトリ
    Private _dataDir As String                                     'データインストール先ディレクトリ
    Private _sourceDir As String                                   'インストール元ドライブ
    Private _useProxy As Boolean                                   'プロキシサーバーの使用
    Private _proxyURL As String                                    'プロキシサーバーアドレス
    Private _proxyPort As String                                   'プロキシサーバーポート
    Private _companyName As String                                 '【UserInfo】法人名
    Private _productID As String                                   '【UserInfo】プロダクトID
    Private _productName As String                                 '【UserInfo】プロダクト名
    Private _productVersion As String                              '【UserInfo】バージョン
    Private _serialKey As String                                   '【UserInfo】シリアルNo.
    Private _userName As String                                    '【UserInfo】ユーザ名

    Public Property initInstallDir() As String
        Get
            Return _initInstallDir
        End Get
        Set(ByVal Value As String)
            _initInstallDir = Value
        End Set
    End Property

    Public Property databaseDir() As String
        Get
            Return _databaseDir
        End Get
        Set(ByVal Value As String)
            _databaseDir = Value
        End Set
    End Property

    Public Property initTempDir() As String
        Get
            Return _initTempDir
        End Get
        Set(ByVal Value As String)
            _initTempDir = Value
        End Set
    End Property

    Public Property dataDir As String
        Get
            Return _dataDir
        End Get
        Set(ByVal Value As String)
            _dataDir = Value
        End Set
    End Property

    Public Property sourceDir() As String
        Get
            Return _sourceDir
        End Get
        Set(ByVal Value As String)
            _sourceDir = Value
        End Set
    End Property

    Public Property useProxy() As Boolean
        Get
            Return _useProxy
        End Get
        Set(ByVal Value As Boolean)
            _useProxy = Value
        End Set
    End Property

    Public Property proxyURL() As String
        Get
            Return _proxyURL
        End Get
        Set(ByVal Value As String)
            _proxyURL = Value
        End Set
    End Property

    Public Property proxyPort() As String
        Get
            Return _proxyPort
        End Get
        Set(ByVal Value As String)
            _proxyPort = Value
        End Set
    End Property

    Public Property companyName() As String
        Get
            Return _companyName
        End Get
        Set(ByVal Value As String)
            _companyName = Value
        End Set
    End Property

    Public Property productID() As String
        Get
            Return _productID
        End Get
        Set(ByVal Value As String)
            _productID = Value
        End Set
    End Property

    Public Property productName() As String
        Get
            Return _productName
        End Get
        Set(ByVal Value As String)
            _productName = Value
        End Set
    End Property

    Public Property productVersion() As String
        Get
            Return _productVersion
        End Get
        Set(ByVal Value As String)
            _productVersion = Value
        End Set
    End Property

    Public Property serialKey() As String
        Get
            Return _serialKey
        End Get
        Set(ByVal Value As String)
            _serialKey = Value
        End Set
    End Property

    Public Property userName() As String
        Get
            Return _userName
        End Get
        Set(ByVal Value As String)
            _userName = Value
        End Set
    End Property

    Public Sub New()

        _initInstallDir = ""
        _databaseDir = ""
        _initTempDir = ""
        _dataDir = ""
        _sourceDir = ""
        _useProxy = False
        _proxyURL = ""
        _proxyPort = ""
        _companyName = ""
        _productID = ""
        _productName = ""
        _productVersion = ""
        _serialKey = ""
        _userName = ""

    End Sub

    Protected Overrides Sub Finalize()

        MyBase.Finalize()

    End Sub

    <NonSerialized()>
    Private Shared _instance As CtCommonSettings
    <System.Xml.Serialization.XmlIgnore()>
    Public Shared Property Instance() As CtCommonSettings
        Get
            If _instance Is Nothing Then
                _instance = New CtCommonSettings
            End If
            Return _instance
        End Get
        Set(ByVal Value As CtCommonSettings)
            _instance = Value
        End Set
    End Property

    Public Shared Function LoadFromXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using sr As New StreamReader(p, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CtCommonSettings))
                Dim obj As Object = xs.Deserialize(sr)
                Instance = CType(obj, CtCommonSettings)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromXmlFile = sResult
        End Try

    End Function

    Public Shared Function LoadFromCommonXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingCommonPath(sProductName)

            Using sr As New StreamReader(p, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CtCommonSettings))
                Dim obj As Object = xs.Deserialize(sr)
                Instance = CType(obj, CtCommonSettings)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromCommonXmlFile = sResult
        End Try

    End Function

    Public Shared Function SaveToXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using sw As New StreamWriter(p, False, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CtCommonSettings))
                xs.Serialize(sw, Instance)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            SaveToXmlFile = sResult
        End Try

    End Function

    Public Shared Function SaveToCommonXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingCommonPath(sProductName)

            Using sw As New StreamWriter(p, False, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CtCommonSettings))
                xs.Serialize(sw, Instance)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            SaveToCommonXmlFile = sResult
        End Try

    End Function

    Public Shared Function LoadFromBinaryFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using fs As New FileStream(p, FileMode.Open, FileAccess.Read)
                Dim bf As New BinaryFormatter
                Dim obj As Object = bf.Deserialize(fs)
                Instance = CType(obj, CtCommonSettings)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromBinaryFile = sResult
        End Try

    End Function

    Public Shared Function LoadFromCommonBinaryFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingCommonPath(sProductName)

            Using fs As New FileStream(p, FileMode.Open, FileAccess.Read)
                Dim bf As New BinaryFormatter
                Dim obj As Object = bf.Deserialize(fs)
                Instance = CType(obj, CtCommonSettings)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            LoadFromCommonBinaryFile = sResult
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

    Public Shared Function SaveToCommonBinaryFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingCommonPath(sProductName)

            Using fs As New FileStream(p, FileMode.Create, FileAccess.Write)
                Dim bf As New BinaryFormatter
                bf.Serialize(fs, Instance)
            End Using

        Catch ex As Exception
            sResult = ex.Message
        Finally
            SaveToCommonBinaryFile = sResult
        End Try

    End Function

    Public Shared Function LoadFromRegistry() As String

        Dim sResult As String = ""

        Try
            Using reg As RegistryKey = GetSettingRegistry()
                Dim bf As New BinaryFormatter
                Dim bs As Byte() = CType(reg.GetValue(""), Byte())
                Using ms As New MemoryStream(bs, False)
                    Instance = CType(bf.Deserialize(ms), CtCommonSettings)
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
        p = Path.Combine(p, IIf(sProductName <> "", sProductName, assembly.ProductName) + "CommonSettings.config")

        Return p

    End Function

    Private Shared Function GetSettingCommonPath(Optional ByVal sProductName As String = "") As String

        Dim assembly = New ApplicationServices.AssemblyInfo(System.Reflection.Assembly.GetExecutingAssembly())
        Dim p As String = ""
        '#If USER_PREVIEW Then
        '        p = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location)
        '#Else
        p = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                                      assembly.CompanyName),
                         IIf(sProductName <> "", sProductName, assembly.ProductName))
        System.IO.Directory.CreateDirectory(p)
        '#End If
        p = Path.Combine(p, IIf(sProductName <> "", sProductName, assembly.ProductName) + "CommonSettings.config")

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
