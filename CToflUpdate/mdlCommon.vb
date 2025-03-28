Module mdlCommon

    Public Const MY_TITLE = "センターTenアップデート"
    Public Const RESULT_OK = "OK"
    Public Const RESULT_CANCEL = "CANCEL"
    Public Const RESULT_ERROR = "ERROR"
    Public Const RESULT_COMPLETE = "COMPLETE"

    Public Const PROJECT_NAME As String = "CT"
    Public Const DB_PASSWD As String = "ge3eg2zu"

    Public Const MODE_OVERWRITE = "OVERWRITE"
    Public Const MODE_OVERWRITEEVER = "OVERWRITEEVER"
    Public Const MODE_BACKUP = "BACKUP"
    Public Const MODE_BACKUPEVER = "BACKUPEVER"
    Public Const MODE_SKIP = "SKIP"
    Public Const MODE_SKIPEVER = "SKIPEVER"

    Public SAVE_ZIPNAME As String = ""
    Public MYSUBJECT_CD As String = ""
    Public MYSUBJECT_CD2 As String = ""
    Public MYSUBJECT_NAME As String = ""
    Public MYSUBJECT_NAMEJ As String = ""
    Public MYPRODUCT_VER As String = ""
    Public MYPRODUCT_YEAR As String = ""

    Public DATADIR_PATH As String = ""
    Public TEMPDIR_PATH As String = ""
    Public DBDIR_PATH As String = ""
    Public PGDIR_PATH As String = ""

    Public Const SAVE_PASSWORD = DB_PASSWD
    Public Const SYSTEM_DLLNAME = "Ionic.Zip.dll"

    Public bUpdateOwn As Boolean = False
    Public pb_sResult As String = ""

    Public Function IsAppendSeparator(ByVal sDir As String) As String

        Dim sResult As String = ""

        If 0 < sDir.Length Then
            If Microsoft.VisualBasic.Right(sDir, 1) <> System.IO.Path.DirectorySeparatorChar Then
                sResult = System.IO.Path.DirectorySeparatorChar
            End If
        End If

        IsAppendSeparator = sResult

    End Function

End Module
