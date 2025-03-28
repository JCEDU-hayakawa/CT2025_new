Imports System.IO
Imports System.Text
Imports System.Runtime.Serialization.Formatters.Binary
Imports Microsoft.Win32

<Serializable()>
Public Class CTUserSettings

    Private _defTemplate As String                                 '既定のテンプレート
    Private _installFlag As String                                 'インストールフラグ
    Private _testMakeOption As String                              'テスト作成オプション
    Private _testMakeHistory As String                             'ヒストリーを作るか
    Private _testMakeOrder As Integer                              'テスト作成順序
    Private _testMondaiUnit As Integer                             'テスト作成出力単位
    Private _testOutPutInfo As String                              'テスト用紙への出力情報
    Private _initDocApp As String                                  '使用ワープロ
    Private _userLevel As String                                   'ユーザレベル
    Private _updateMode As Integer                                 'Webアップデート更新確認（0；毎日，1；毎週，2；毎月，3；手動）
    Private _updateTest As Boolean                                 'Webアップデートテストモードの使用
    Private _showDialogDocOpened As Boolean                        'ワープロファイル表示時のダイアログ表示
    Private _showDialogCopytool As Boolean                         'コピーツール実行前の確認ダイアログ表示
    Private _showDialogWebUpdate As Boolean                        'Webアップデート実行前の確認ダイアログ表示
    Private _showDialogTrayClear As Boolean                        'トレイクリア時の確認ダイアログ表示
    Private _columnsOrderResult As String                          '検索結果グリッドの項目順
    Private _columnsOrderWel As String                             'テストトレイグリッドの項目順
    Private _areaPreviewWidth As Integer                           'プレビューエリアの幅
    Private _textSize As Integer                                   '問題簡易表示のテキストサイズ（0；S，1；M，2；L）
    Private _enableSound As Boolean                                'サウンド有無
    Private _darkMode As Integer                                   'ダークモード（0；無効，1；有効）
    Private _metaCharAsterisk As Boolean                           'ワイルドカード検索「*」の使用
    Private _modernUI As Boolean                                   'モダンUI

    Public Property defTemplate() As String
        Get
            Return _defTemplate
        End Get
        Set(ByVal Value As String)
            _defTemplate = Value
        End Set
    End Property

    Public Property installFlag() As String
        Get
            Return _installFlag
        End Get
        Set(ByVal Value As String)
            _installFlag = Value
        End Set
    End Property

    Public Property testMakeOption() As String
        Get
            Return _testMakeOption
        End Get
        Set(ByVal Value As String)
            _testMakeOption = Value
        End Set
    End Property
    Public Property testMakeHistory() As String
        Get
            Return _testMakeHistory
        End Get
        Set(ByVal Value As String)
            _testMakeHistory = Value
        End Set
    End Property

    Public Property testMakeOrder() As Integer
        Get
            Return _testMakeOrder
        End Get
        Set(ByVal Value As Integer)
            _testMakeOrder = Value
        End Set
    End Property

    Public Property testMondaiUnit() As String
        Get
            Return _testMondaiUnit
        End Get
        Set(ByVal Value As String)
            _testMondaiUnit = Value
        End Set
    End Property

    Public Property testOutPutInfo() As String
        Get
            Return _testOutPutInfo
        End Get
        Set(ByVal Value As String)
            _testOutPutInfo = Value
        End Set
    End Property

    Public Property initDocApp() As String
        Get
            Return _initDocApp
        End Get
        Set(ByVal Value As String)
            _initDocApp = Value
        End Set
    End Property

    Public Property userLevel() As String
        Get
            Return _userLevel
        End Get
        Set(ByVal Value As String)
            _userLevel = Value
        End Set
    End Property

    Public Property updateMode() As Integer
        Get
            Return _updateMode
        End Get
        Set(ByVal Value As Integer)
            _updateMode = Value
        End Set
    End Property

    Public Property updateTest() As Boolean
        Get
            Return _updateTest
        End Get
        Set(ByVal Value As Boolean)
            _updateTest = Value
        End Set
    End Property

    Public Property showDialogDocOpened() As Boolean
        Get
            Return _showDialogDocOpened
        End Get
        Set(ByVal Value As Boolean)
            _showDialogDocOpened = Value
        End Set
    End Property
    Public Property showDialogCopytool() As Boolean
        Get
            Return _showDialogCopytool
        End Get
        Set(ByVal Value As Boolean)
            _showDialogCopytool = Value
        End Set
    End Property
    Public Property showDialogWebUpdate() As Boolean
        Get
            Return _showDialogWebUpdate
        End Get
        Set(ByVal Value As Boolean)
            _showDialogWebUpdate = Value
        End Set
    End Property

    Public Property showDialogTrayClear() As Boolean
        Get
            Return _showDialogTrayClear
        End Get
        Set(ByVal Value As Boolean)
            _showDialogTrayClear = Value
        End Set
    End Property

    Public Property columnsOrderResult() As String
        Get
            Return _columnsOrderResult
        End Get
        Set(ByVal Value As String)
            _columnsOrderResult = Value
        End Set
    End Property

    Public Property columnsOrderWel() As String
        Get
            Return _columnsOrderWel
        End Get
        Set(ByVal Value As String)
            _columnsOrderWel = Value
        End Set
    End Property

    Public Property areaPreviewWidth() As Integer
        Get
            Return _areaPreviewWidth
        End Get
        Set(ByVal Value As Integer)
            _areaPreviewWidth = Value
        End Set
    End Property

    Public Property textSize() As Integer
        Get
            Return _textSize
        End Get
        Set(ByVal Value As Integer)
            _textSize = Value
        End Set
    End Property

    Public Property enableSound() As Boolean
        Get
            Return _enableSound
        End Get
        Set(ByVal Value As Boolean)
            _enableSound = Value
        End Set
    End Property

    Public Property darkMode() As Integer
        Get
            Return _darkMode
        End Get
        Set(ByVal Value As Integer)
            _darkMode = Value
        End Set
    End Property

    Public Property metaCharAsterisk() As Boolean
        Get
            Return _metaCharAsterisk
        End Get
        Set(ByVal Value As Boolean)
            _metaCharAsterisk = Value
        End Set
    End Property

    Public Property modernUI() As Boolean
        Get
            Return _modernUI
        End Get
        Set(ByVal Value As Boolean)
            _modernUI = Value
        End Set
    End Property

    Public Sub New()

        _defTemplate = ""
        _installFlag = ""
        _testMakeOption = ""
        _testMakeHistory = ""
        _testMakeOrder = 0
        _testMondaiUnit = 0
        _testOutPutInfo = ""
        _initDocApp = ""
        _userLevel = ""
        _updateMode = 0
        _updateTest = False
        _showDialogDocOpened = False
        _showDialogCopytool = False
        _showDialogWebUpdate = False
        _showDialogTrayClear = False
        _columnsOrderResult = COLUMNS_ORDER_RESULT
        _columnsOrderWel = COLUMNS_ORDER_WEL
        _areaPreviewWidth = AREA_PREVIEW_WIDTH
        _textSize = 0
        _enableSound = False
        _darkMode = 0
        _metaCharAsterisk = False
        _modernUI = True

    End Sub

    Protected Overrides Sub Finalize()

        MyBase.Finalize()

    End Sub

    <NonSerialized()>
    Private Shared _instance As CTUserSettings
    <System.Xml.Serialization.XmlIgnore()>
    Public Shared Property Instance() As CTUserSettings
        Get
            If _instance Is Nothing Then
                _instance = New CTUserSettings
            End If
            Return _instance
        End Get
        Set(ByVal Value As CTUserSettings)
            _instance = Value
        End Set
    End Property

    Public Shared Function LoadFromXmlFile(Optional ByVal sProductName As String = "") As String

        Dim sResult As String = ""

        Try
            Dim p As String = GetSettingPath(sProductName)

            Using sr As New StreamReader(p, New UTF8Encoding(False))
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CTUserSettings))
                Dim obj As Object = xs.Deserialize(sr)
                Instance = CType(obj, CTUserSettings)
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
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CTUserSettings))
                Dim obj As Object = xs.Deserialize(sr)
                Instance = CType(obj, CTUserSettings)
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
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CTUserSettings))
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
                Dim xs As New System.Xml.Serialization.XmlSerializer(GetType(CTUserSettings))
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
                Instance = CType(obj, CTUserSettings)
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
                Instance = CType(obj, CTUserSettings)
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
                    Instance = CType(bf.Deserialize(ms), CTUserSettings)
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
        p = Path.Combine(p, IIf(sProductName <> "", sProductName, assembly.ProductName) + "UserSettings.config")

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
        System.IO.Directory.CreateDirectory(p)
        p = Path.Combine(p, IIf(sProductName <> "", sProductName, assembly.ProductName) + "UserSettings.config")

        Return p

    End Function

    Private Shared Function GetSettingRegistry() As RegistryKey

        Dim assembly = New ApplicationServices.AssemblyInfo(System.Reflection.Assembly.GetExecutingAssembly())
        Dim reg As RegistryKey = Registry.CurrentUser.CreateSubKey("Software" + System.IO.Path.PathSeparator +
                                                                   assembly.CompanyName + System.IO.Path.PathSeparator +
                                                                   assembly.ProductName)
        Return reg

    End Function

End Class
