Imports System.Data
Imports System.Reflection
Imports C1.WPF

Module mdlCommon2

    Public Const ITEM_MAPPING_0 As String = "年度・科目"                  'グリッドのマッピング名
    Public Const ITEM_MAPPING_1 As String = "設問番号"
    Public Const ITEM_MAPPING_2 As String = "メモ"
    Public Const ITEM_MAPPING_3 As String = "単元・内容"
    Public Const ITEM_MAPPING_4 As String = "分類"                        'CT2025
    'Public Const ITEM_MAPPING_5 As String = "分類２"                     'CT2025
    'Public Const ITEM_MAPPING_6 As String = "分類３"                     'CT2025
    'Public Const ITEM_MAPPING_7 As String = "分類４"                     'CT2025
    'Public Const ITEM_MAPPING_8 As String = "分類５"                     'CT2025
    Public Const ITEM_MAPPING_S0 As String = "ﾁｪｯｸ"
    Public Const ITEM_MAPPING_S1 As String = "非_FileID"
    Public Const ITEM_MAPPING_S2 As String = "非_MondaiID"
    Public Const ITEM_MAPPING_S3 As String = "非_DaimonNo"
    Public Const ITEM_MAPPING_S4 As String = "非_NendoCode"
    Public Const ITEM_MAPPING_S5 As String = "非_検索条件"

    Public Const ITEM_MAPPING_SA As String = "非_音声"
    Public Const ITEM_MAPPING_SB As String = "非_問W"
    Public Const ITEM_MAPPING_SC As String = "非_問J"
    Public Const ITEM_MAPPING_SD As String = "非_解W"
    Public Const ITEM_MAPPING_SE As String = "非_解J"
    Public Const ITEM_MAPPING_SF As String = "非_PDF"
    Public Const ITEM_MAPPING_SG As String = "非_TEXT"
    Public Const ITEM_MAPPING_SH As String = "非_全問W"
    Public Const ITEM_MAPPING_SI As String = "非_全問J"
    Public Const ITEM_MAPPING_SJ As String = "非_単問W"
    Public Const ITEM_MAPPING_SK As String = "非_単問J"
    Public Const ITEM_MAPPING_SL As String = "非_解答W"
    Public Const ITEM_MAPPING_SM As String = "非_解答J"
    Public Const ITEM_MAPPING_SN As String = "非_分析"
    Public Const ITEM_MAPPING_SO As String = "非_分類コード"              'CT2025

    Public Const ITEM_BINDING_0 As String = ITEM_MAPPING_0                'グリッドのバインディング名
    Public Const ITEM_BINDING_1 As String = ITEM_MAPPING_1
    Public Const ITEM_BINDING_2 As String = ITEM_MAPPING_2
    Public Const ITEM_BINDING_3 As String = ITEM_MAPPING_3
    Public Const ITEM_BINDING_4 As String = ITEM_MAPPING_4
    'Public Const ITEM_BINDING_5 As String = ITEM_MAPPING_5               'CT2025
    'Public Const ITEM_BINDING_6 As String = ITEM_MAPPING_6               'CT2025
    'Public Const ITEM_BINDING_7 As String = ITEM_MAPPING_7               'CT2025
    'Public Const ITEM_BINDING_8 As String = ITEM_MAPPING_8               'CT2025
    Public Const ITEM_BINDING_S0 As String = "チェック"
    Public Const ITEM_BINDING_S1 As String = ITEM_MAPPING_S1
    Public Const ITEM_BINDING_S2 As String = ITEM_MAPPING_S2
    Public Const ITEM_BINDING_S3 As String = ITEM_MAPPING_S3
    Public Const ITEM_BINDING_S4 As String = ITEM_MAPPING_S4
    Public Const ITEM_BINDING_S5 As String = ITEM_MAPPING_S5

    Public Const ITEM_BINDING_SA As String = ITEM_MAPPING_SA
    Public Const ITEM_BINDING_SB As String = ITEM_MAPPING_SB
    Public Const ITEM_BINDING_SC As String = ITEM_MAPPING_SC
    Public Const ITEM_BINDING_SD As String = ITEM_MAPPING_SD
    Public Const ITEM_BINDING_SE As String = ITEM_MAPPING_SE
    Public Const ITEM_BINDING_SF As String = ITEM_MAPPING_SF
    Public Const ITEM_BINDING_SG As String = ITEM_MAPPING_SG
    Public Const ITEM_BINDING_SH As String = ITEM_MAPPING_SH
    Public Const ITEM_BINDING_SI As String = ITEM_MAPPING_SI
    Public Const ITEM_BINDING_SJ As String = ITEM_MAPPING_SJ
    Public Const ITEM_BINDING_SK As String = ITEM_MAPPING_SK
    Public Const ITEM_BINDING_SL As String = ITEM_MAPPING_SL
    Public Const ITEM_BINDING_SM As String = ITEM_MAPPING_SM
    Public Const ITEM_BINDING_SN As String = ITEM_MAPPING_SN
    Public Const ITEM_BINDING_SO As String = ITEM_MAPPING_SO

#Region "<<<< ＳＱＬ >>>>"
    Public Function RemakeSQL() As String

        Dim sSQL As String = ""

        Try
            '取得項目
            sSQL &= " false AS " & ITEM_BINDING_S0 & ","

            For n As Integer = 0 To CTUserSettings.Instance.columnsOrderResult.Length - 1
                Select Case CTUserSettings.Instance.columnsOrderResult.Substring(n, 1)
                    Case "0"
                        sSQL &= " NyushiInfo AS " & ITEM_BINDING_0 & "," ' 年度・科目
                    Case "1"
                        sSQL &= " Mondai AS " & ITEM_BINDING_1 & "," ' 設問番号
                    Case "2"
                        sSQL &= " MainMemo AS " & ITEM_BINDING_2 & "," ' メモ
                    Case "3"
                        sSQL &= " MondaiThema AS " & ITEM_BINDING_3 & "," ' 単元・内容
                    Case "4"
                        sSQL &= " BunruiName AS " & ITEM_BINDING_4 & "," ' 分類
                        'sSQL &= " BunruiIndex.bunruiName   AS " & ITEM_BINDING_4 & "," ' 分類１
                        'Case "5"
                        '    sSQL &= " BunruiIndex_1.bunruiName AS " & ITEM_BINDING_5 & "," ' 分類２
                        'Case "6"
                        '    sSQL &= " BunruiIndex_2.bunruiName AS " & ITEM_BINDING_6 & "," ' 分類３
                        'Case "7"
                        '    sSQL &= " BunruiIndex_3.bunruiName AS " & ITEM_BINDING_7 & "," ' 分類４
                        'Case "8"
                        '    sSQL &= " BunruiIndex_4.bunruiName AS " & ITEM_BINDING_8 & "," ' 分類５
                End Select
            Next

            sSQL &= " FileID AS " & ITEM_BINDING_S1 & "," ' 非表示
            sSQL &= " MondaiID AS " & ITEM_BINDING_S2 & "," ' 非表示
            sSQL &= " DaimonNo AS " & ITEM_BINDING_S3 & "," ' 非表示
            sSQL &= " NendoCode AS " & ITEM_BINDING_S4 & "," ' 非表示
            sSQL &= " '' AS " & ITEM_BINDING_S5 & "," ' 非表示

            sSQL &= " Exist01 AS " & ITEM_BINDING_SA & "," ' 非表示
            sSQL &= " Exist02 AS " & ITEM_BINDING_SB & "," ' 非表示
            sSQL &= " Exist03 AS " & ITEM_BINDING_SC & "," ' 非表示
            sSQL &= " Exist04 AS " & ITEM_BINDING_SD & "," ' 非表示
            sSQL &= " Exist05 AS " & ITEM_BINDING_SE & "," ' 非表示
            sSQL &= " Exist06 AS " & ITEM_BINDING_SF & "," ' 非表示
            sSQL &= " Exist07 AS " & ITEM_BINDING_SG & "," ' 非表示
            sSQL &= " Exist08 AS " & ITEM_BINDING_SH & "," ' 非表示
            sSQL &= " Exist09 AS " & ITEM_BINDING_SI & "," ' 非表示
            sSQL &= " Exist10 AS " & ITEM_BINDING_SJ & "," ' 非表示
            sSQL &= " Exist11 AS " & ITEM_BINDING_SK & "," ' 非表示
            sSQL &= " Exist12 AS " & ITEM_BINDING_SL & "," ' 非表示
            sSQL &= " Exist13 AS " & ITEM_BINDING_SM & "," ' 非表示
            sSQL &= " Exist14 AS " & ITEM_BINDING_SN & "," ' 非表示
            sSQL &= " BunruiCode AS " & ITEM_BINDING_SO    ' 非表示

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

        Return sSQL

    End Function

    Public Sub InitSQL()

        Try
            'SQL履歴数のクリア
            pb_nSQLHistoryCount = -1

            '取得項目
            pb_sSQLstringField = ""
            pb_sSQLstringField &= " false AS " & ITEM_BINDING_S0 & "," ' チェック
            pb_sSQLstringField &= " NyushiInfo AS " & ITEM_BINDING_0 & ","  ' 年度・科目
            pb_sSQLstringField &= " Mondai AS " & ITEM_BINDING_1 & ","  ' 設問番号
            pb_sSQLstringField &= " MainMemo AS " & ITEM_BINDING_2 & ","  ' メモ
            pb_sSQLstringField &= " MondaiThema AS " & ITEM_BINDING_3 & ","  ' 単元・内容
            pb_sSQLstringField &= " BunruiName AS " & ITEM_BINDING_4 & ","  ' 分類
            'pb_sSQLstringField &= " BunruiIndex_1.bunruiName AS " & ITEM_BINDING_5 & ","  ' 分類２
            'pb_sSQLstringField &= " BunruiIndex_2.bunruiName AS " & ITEM_BINDING_6 & ","  ' 分類３
            'pb_sSQLstringField &= " BunruiIndex_3.bunruiName AS " & ITEM_BINDING_7 & ","  ' 分類４
            'pb_sSQLstringField &= " BunruiIndex_4.bunruiName AS " & ITEM_BINDING_8 & ","  ' 分類５
            pb_sSQLstringField &= " FileID AS " & ITEM_BINDING_S1 & "," ' 非表示
            pb_sSQLstringField &= " MondaiID AS " & ITEM_BINDING_S2 & "," ' 非表示
            pb_sSQLstringField &= " DaimonNo AS " & ITEM_BINDING_S3 & "," ' 非表示
            pb_sSQLstringField &= " NendoCode AS " & ITEM_BINDING_S4 & "," ' 非表示
            pb_sSQLstringField &= " '' AS " & ITEM_BINDING_S5 & "," ' 非表示

            pb_sSQLstringField &= " Exist01 AS " & ITEM_BINDING_SA & "," ' 非表示
            pb_sSQLstringField &= " Exist02 AS " & ITEM_BINDING_SB & "," ' 非表示
            pb_sSQLstringField &= " Exist03 AS " & ITEM_BINDING_SC & "," ' 非表示
            pb_sSQLstringField &= " Exist04 AS " & ITEM_BINDING_SD & "," ' 非表示
            pb_sSQLstringField &= " Exist05 AS " & ITEM_BINDING_SE & "," ' 非表示
            pb_sSQLstringField &= " Exist06 AS " & ITEM_BINDING_SF & "," ' 非表示
            pb_sSQLstringField &= " Exist07 AS " & ITEM_BINDING_SG & "," ' 非表示
            pb_sSQLstringField &= " Exist08 AS " & ITEM_BINDING_SH & "," ' 非表示
            pb_sSQLstringField &= " Exist09 AS " & ITEM_BINDING_SI & "," ' 非表示
            pb_sSQLstringField &= " Exist10 AS " & ITEM_BINDING_SJ & "," ' 非表示
            pb_sSQLstringField &= " Exist11 AS " & ITEM_BINDING_SK & "," ' 非表示
            pb_sSQLstringField &= " Exist12 AS " & ITEM_BINDING_SL & "," ' 非表示
            pb_sSQLstringField &= " Exist13 AS " & ITEM_BINDING_SM & "," ' 非表示
            pb_sSQLstringField &= " Exist14 AS " & ITEM_BINDING_SN & "," ' 非表示
            pb_sSQLstringField &= " BunruiCode AS " & ITEM_BINDING_SO    ' 非表示

            'FROM句
            pb_sSQLstringFrom = "検索結果表示用クエリ"

            'WHERE句
            '※初期WHERE句を""にすると、[戻る]ボタンで検索なし状態に戻った時におかしくなる
            pb_sSQLstringWhere = "FileID <> 0"

            'ORDER句
            pb_sSQLstringOrder = "FileID,MondaiID"

            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Const JK_KAMOKU_1 = "RIGHT(ShikenID,1)=1"
    Public Const JK_KAMOKU_2 = "RIGHT(ShikenID,1)=2"
    Public Const JK_KAMOKU_3 = "RIGHT(ShikenID,1)=4"
    Public Const JK_KAMOKU_4 = "RIGHT(ShikenID,1)=6"

    Public Sub MakeJokenKamoku(ByVal bExist As Boolean, ByVal nCase As Integer)

        Try
            If bExist Then
                Dim nPos1 As Integer = pb_sSQLstringWhere.IndexOf("RIGHT(ShikenID")
                Dim nPos2 As Integer = nPos1 + 18
                Dim sDst As String = pb_sSQLstringWhere.Substring(nPos1, nPos2 - nPos1 + 1)
                Select Case nCase
                    Case 1
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KAMOKU_1)
                    Case 2
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KAMOKU_2)
                    Case 3
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KAMOKU_3)
                    Case 4
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KAMOKU_4)
                End Select
            Else
                If pb_sSQLstringWhere <> "" Then
                    pb_sSQLstringWhere &= " AND "
                End If
                Select Case nCase
                    Case 1
                        pb_sSQLstringWhere &= JK_KAMOKU_1
                    Case 2
                        pb_sSQLstringWhere &= JK_KAMOKU_2
                    Case 3
                        pb_sSQLstringWhere &= JK_KAMOKU_3
                    Case 4
                        pb_sSQLstringWhere &= JK_KAMOKU_4
                End Select
            End If
            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Const JK_KATEI_1YX = "NendoCode<=2015" &
                           " AND NendoCode>=2006"
    Public Const JK_KATEI_1Y = "NendoCode<=2014" &
                          " AND NendoCode>=2006"
    Public Const JK_KATEI_1 = "NendoCode<=2014" &
                         " AND NendoCode>=2006"
    Public Const JK_KATEI_2 = "NendoCode<=2005" &
                         " AND NendoCode>=1997"
    Public Const JK_KATEI_3 = "NendoCode<=1996" &
                         " AND NendoCode<=1996"
    Public Const JK_KATEI_4 = "NendoCode>=2025" &
                         " AND NendoCode>=2025"
    Public Const JK_KATEI_5 = "NendoCode>=2015" &
                         " AND NendoCode<=2024"

    Public Sub MakeJokenKatei(ByVal bExist As Boolean, ByVal nCase As Integer)

        Try
            If bExist Then
                Dim nPos1 As Integer = pb_sSQLstringWhere.IndexOf("NendoCode")
                Dim nPos2 As Integer = pb_sSQLstringWhere.IndexOf("NendoCode", nPos1 + 1) + 14
                Dim sDst As String = pb_sSQLstringWhere.Substring(nPos1, nPos2 - nPos1 + 1)
                Select Case nCase
                    Case 1
                        If MY_SUBJECT_CODE = "Y1" Or
                           MY_SUBJECT_CODE = "Y2" Then
                            If CTSettings.Instance.subjectNameSubCD = "X" Then ' 理科：理科総合
                                pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_1YX)
                            Else
                                pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_1Y)
                            End If
                        Else
                            pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_1)
                        End If
                    Case 2
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_2)
                    Case 3
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_3)
                    Case 4
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_4)
                    Case 5
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(sDst, JK_KATEI_5)
                End Select
            Else
                If pb_sSQLstringWhere <> "" Then
                    pb_sSQLstringWhere &= " AND "
                End If
                Select Case nCase
                    Case 1
                        If MY_SUBJECT_CODE = "Y1" Or
                           MY_SUBJECT_CODE = "Y2" Then
                            If CTSettings.Instance.subjectNameSubCD = "X" Then ' 理科：理科総合
                                pb_sSQLstringWhere &= JK_KATEI_1YX
                            Else
                                pb_sSQLstringWhere &= JK_KATEI_1Y
                            End If
                        Else
                            pb_sSQLstringWhere &= JK_KATEI_1
                        End If
                    Case 2
                        pb_sSQLstringWhere &= JK_KATEI_2
                    Case 3
                        pb_sSQLstringWhere &= JK_KATEI_3
                    Case 4
                        pb_sSQLstringWhere &= JK_KATEI_4
                    Case 5
                        pb_sSQLstringWhere &= JK_KATEI_5
                End Select
            End If
            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Const JK_SHIKEN_HON = "ShikenID>=100" &
                            " AND ShikenID<=199"
    Public Const JK_SHIKEN_TSUI = "ShikenID>=200" &
                             " AND ShikenID<=299"

    Public Sub MakeJokenShiken(ByVal bExist As Boolean, ByVal nCase As Integer)

        Try
            If bExist Then
                Select Case nCase
                    Case 1
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(JK_SHIKEN_TSUI, JK_SHIKEN_HON)
                    Case 2
                        pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(JK_SHIKEN_HON, JK_SHIKEN_TSUI)
                End Select
            Else
                If pb_sSQLstringWhere <> "" Then
                    pb_sSQLstringWhere &= " AND "
                End If
                Select Case nCase
                    Case 1
                        pb_sSQLstringWhere &= JK_SHIKEN_HON
                    Case 2
                        pb_sSQLstringWhere &= JK_SHIKEN_TSUI
                End Select
            End If
            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Const JK_MEMO_YES = "TRIM(MainMemo)<>''"
    Public Const JK_MEMO_NO = "(TRIM(MainMemo)='' OR ISNULL(MainMemo))"

    Public Sub MakeJokenMemo(ByVal bExist As Boolean, ByVal bYesNo As Boolean)

        Try
            If bExist Then
                If bYesNo Then
                    pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(JK_MEMO_NO, JK_MEMO_YES)
                Else
                    pb_sSQLstringWhere = pb_sSQLstringWhere.Replace(JK_MEMO_YES, JK_MEMO_NO)
                End If
            Else
                If pb_sSQLstringWhere <> "" Then
                    pb_sSQLstringWhere &= " AND "
                End If
                If bYesNo Then
                    pb_sSQLstringWhere &= JK_MEMO_YES
                Else
                    pb_sSQLstringWhere &= JK_MEMO_NO
                End If
            End If
            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Function MakeJokenBunrui(ByRef sCode() As String, ByVal nCase As Integer, ByVal bNOT As Boolean) As String

        MakeJokenBunrui = ""
        Dim sSQL As String = ""

        Try
            If pb_sSQLstringWhere <> "" Then
                sSQL &= " AND "
            End If

            If bNOT = True Then
                sSQL &= " NOT"
            End If
            If 0 < UBound(sCode) Then
                sSQL &= "("
            End If

            For nIndex As Integer = LBound(sCode) To UBound(sCode)
                Select Case nCase
                    Case 1
                        If Right(sCode(nIndex), 4 - 1) = "000" Then
                            sSQL &= "(INSTR('/' & BunruiCode, '/" & Left(sCode(nIndex), 1) & "')>0)"  'CT2025
                            'pb_sSQLstringWhere &= "(  (NOT ISNULL(Bunrui1))AND LEFT(Bunrui1,1)=" & Left(sCode(nIndex), 1)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui2))AND LEFT(Bunrui2,1)=" & Left(sCode(nIndex), 1)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui3))AND LEFT(Bunrui3,1)=" & Left(sCode(nIndex), 1)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui4))AND LEFT(Bunrui4,1)=" & Left(sCode(nIndex), 1)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui5))AND LEFT(Bunrui5,1)=" & Left(sCode(nIndex), 1) & ")"
                        Else
                            sSQL &= MakeJokenBunrui2(sCode(nIndex))
                        End If
                    Case 2
                        If Right(sCode(nIndex), 4 - 2) = "00" Then
                            sSQL &= "(INSTR('/' & BunruiCode, '/" & Left(sCode(nIndex), 2) & "')>0)"  'CT2025
                            'pb_sSQLstringWhere &= "(  (NOT ISNULL(Bunrui1))AND LEFT(Bunrui1,2)=" & Left(sCode(nIndex), 2)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui2))AND LEFT(Bunrui2,2)=" & Left(sCode(nIndex), 2)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui3))AND LEFT(Bunrui3,2)=" & Left(sCode(nIndex), 2)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui4))AND LEFT(Bunrui4,2)=" & Left(sCode(nIndex), 2)
                            'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui5))AND LEFT(Bunrui5,2)=" & Left(sCode(nIndex), 2) & ")"
                        Else
                            sSQL &= MakeJokenBunrui2(sCode(nIndex))
                        End If
                    Case 3
                        sSQL &= MakeJokenBunrui2(sCode(nIndex))
                End Select
                If nIndex < UBound(sCode) Then
                    sSQL &= "OR"
                End If
            Next

            If 0 < UBound(sCode) Then
                sSQL &= ")"
            End If

            pb_sSQLstringWhere &= sSQL
            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            MakeJokenBunrui = sSQL
        End Try

    End Function

    Private Function MakeJokenBunrui2(ByVal sCode As String) As String

        Dim sSQL As String = ""

        Try
            sSQL &= "(INSTR('/' & BunruiCode, '/" & sCode & "')>0)"  'CT2025
            'pb_sSQLstringWhere &= "(   Bunrui1=" & sCode
            'pb_sSQLstringWhere &= " OR Bunrui2=" & sCode
            'pb_sSQLstringWhere &= " OR Bunrui3=" & sCode
            'pb_sSQLstringWhere &= " OR Bunrui4=" & sCode
            'pb_sSQLstringWhere &= " OR Bunrui5=" & sCode & ")"

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            MakeJokenBunrui2 = sSQL
        End Try

    End Function

    Public Function MakeJokenBunruiNew(ByRef sCode() As String, ByVal bNOT As Boolean) As String

        MakeJokenBunruiNew = ""
        Dim sSQL As String = ""

        Try
            If pb_sSQLstringWhere <> "" Then
                sSQL &= " AND "
            End If
            If bNOT = True Then
                sSQL &= " NOT"
            End If
            If 0 < UBound(sCode) Then
                sSQL &= "("
            End If

            For nIndex As Integer = LBound(sCode) To UBound(sCode)
                If Right(sCode(nIndex), 4 - 1) = "000" Then
                    sSQL &= "(INSTR('/' & BunruiCode, '/" & Left(sCode(nIndex), 1) & "')>0)"  'CT2025
                    'pb_sSQLstringWhere &= "(  (NOT ISNULL(Bunrui1))AND LEFT(Bunrui1,1)=" & Left(sCode(nIndex), 1)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui2))AND LEFT(Bunrui2,1)=" & Left(sCode(nIndex), 1)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui3))AND LEFT(Bunrui3,1)=" & Left(sCode(nIndex), 1)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui4))AND LEFT(Bunrui4,1)=" & Left(sCode(nIndex), 1)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui5))AND LEFT(Bunrui5,1)=" & Left(sCode(nIndex), 1) & ")"
                ElseIf Right(sCode(nIndex), 4 - 2) = "00" Then
                    sSQL &= "(INSTR('/' & BunruiCode, '/" & Left(sCode(nIndex), 2) & "')>0)"  'CT2025
                    'pb_sSQLstringWhere &= "(  (NOT ISNULL(Bunrui1))AND LEFT(Bunrui1,2)=" & Left(sCode(nIndex), 2)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui2))AND LEFT(Bunrui2,2)=" & Left(sCode(nIndex), 2)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui3))AND LEFT(Bunrui3,2)=" & Left(sCode(nIndex), 2)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui4))AND LEFT(Bunrui4,2)=" & Left(sCode(nIndex), 2)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui5))AND LEFT(Bunrui5,2)=" & Left(sCode(nIndex), 2) & ")"
                ElseIf Right(sCode(nIndex), 4 - 3) = "0" Then
                    sSQL &= "(INSTR('/' & BunruiCode, '/" & Left(sCode(nIndex), 3) & "')>0)"  'CT2025
                    'pb_sSQLstringWhere &= "(  (NOT ISNULL(Bunrui1))AND LEFT(Bunrui1,3)=" & Left(sCode(nIndex), 3)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui2))AND LEFT(Bunrui2,3)=" & Left(sCode(nIndex), 3)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui3))AND LEFT(Bunrui3,3)=" & Left(sCode(nIndex), 3)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui4))AND LEFT(Bunrui4,3)=" & Left(sCode(nIndex), 3)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui5))AND LEFT(Bunrui5,3)=" & Left(sCode(nIndex), 3) & ")"
                Else
                    sSQL &= "(INSTR('/' & BunruiCode, '/" & sCode(nIndex) & "')>0)"           'CT2025
                    'pb_sSQLstringWhere &= "(  (NOT ISNULL(Bunrui1))AND Bunrui1=" & sCode(nIndex)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui2))AND Bunrui2=" & sCode(nIndex)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui3))AND Bunrui3=" & sCode(nIndex)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui4))AND Bunrui4=" & sCode(nIndex)
                    'pb_sSQLstringWhere &= " OR(NOT ISNULL(Bunrui5))AND Bunrui5=" & sCode(nIndex) & ")"
                End If
                If nIndex < UBound(sCode) Then
                    sSQL &= "OR"
                End If
            Next

            If 0 < UBound(sCode) Then
                sSQL &= ")"
            End If

            pb_sSQLstringWhere &= sSQL
            MakeBaseSQL()

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            MakeJokenBunruiNew = sSQL
        End Try

    End Function

    Public Function MakeJokenWord(ByVal nCase As Integer, ByVal sFreeWord As String,
                                  Optional ByRef sPhrase() As String = Nothing,
                                  Optional ByRef sPhraseJoin() As String = Nothing,
                                  Optional ByVal sExcludeL As String = "",
                                  Optional ByVal sExcludeR As String = "",
                                  Optional ByVal bMetaCharAsterisk As Boolean = False) As String

        MakeJokenWord = ""
        Dim sSQL As String = ""

        Try
            Dim bPhrase As Boolean

            If pb_sSQLstringWhere <> "" Then
                sSQL &= " AND "
            End If
            If """" = Left(sFreeWord, 1) And
               """" = Right(sFreeWord, 1) Then
                bPhrase = True
                sFreeWord = sFreeWord.Substring(1, sFreeWord.Length - 2)
            ElseIf Not (sPhrase Is Nothing) Then
                bPhrase = True
                For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                    sPhrase(n) = sPhrase(n).Substring(1, sPhrase(n).Length - 2)
                Next
            Else
                bPhrase = False
            End If

            If sFreeWord <> "" Then
                sFreeWord = Replace(sFreeWord, "'", "’", , , CompareMethod.Text)
                '以降は順序が重要なので変更してはいけない
                If 0 < InStr(sFreeWord, "[", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "[", "[[]", , , CompareMethod.Text)
                End If
                'If 0 < InStr(sFreeWord, "*", CompareMethod.Text) Then
                '    sFreeWord = Replace(sFreeWord, "*", "[*]", , , CompareMethod.Text)
                'End If
                If 0 < InStr(sFreeWord, "?", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "?", "[?]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, "#", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "#", "[#]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, "-", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "-", "[-]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, "+", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "+", "[+]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, ".", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, ".", "[.]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, "%", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "%", "[%]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, "*", CompareMethod.Text) Then
                    If bMetaCharAsterisk Then
                        sFreeWord = Replace(sFreeWord, "*", "%", , , CompareMethod.Text)
                    Else
                        sFreeWord = Replace(sFreeWord, "*", "[*]", , , CompareMethod.Text)
                    End If
                End If
                If 0 < InStr(sFreeWord, "_", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "_", "[_]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sFreeWord, "^", CompareMethod.Text) Then
                    sFreeWord = Replace(sFreeWord, "^", "＾", , , CompareMethod.Text)
                End If
            ElseIf sPhrase Is Nothing Then
                sExcludeL = Replace(sExcludeL, "'", "’", , , CompareMethod.Text)
                If 0 < InStr(sExcludeL, "[", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "[", "[[]", , , CompareMethod.Text)
                End If
                'If 0 < InStr(sExcludeL, "*", CompareMethod.Text) Then
                '    sExcludeL = Replace(sExcludeL, "*", "[*]", , , CompareMethod.Text)
                'End If
                If 0 < InStr(sExcludeL, "?", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "?", "[?]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, "#", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "#", "[#]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, "-", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "-", "[-]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, "+", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "+", "[+]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, ".", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, ".", "[.]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, "%", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "%", "[%]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, "*", CompareMethod.Text) Then
                    If bMetaCharAsterisk Then
                        sExcludeL = Replace(sExcludeL, "*", "%", , , CompareMethod.Text)
                    Else
                        sExcludeL = Replace(sExcludeL, "*", "[*]", , , CompareMethod.Text)
                    End If
                End If
                If 0 < InStr(sExcludeL, "_", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "_", "[_]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeL, "^", CompareMethod.Text) Then
                    sExcludeL = Replace(sExcludeL, "^", "＾", , , CompareMethod.Text)
                End If
                sExcludeR = Replace(sExcludeR, "'", "’", , , CompareMethod.Text)
                If 0 < InStr(sExcludeR, "[", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "[", "[[]", , , CompareMethod.Text)
                End If
                'If 0 < InStr(sExcludeR, "*", CompareMethod.Text) Then
                '    sExcludeR = Replace(sExcludeR, "*", "[*]", , , CompareMethod.Text)
                'End If
                If 0 < InStr(sExcludeR, "?", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "?", "[?]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, "#", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "#", "[#]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, "-", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "-", "[-]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, "+", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "+", "[+]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, ".", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, ".", "[.]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, "%", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "%", "[%]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, "*", CompareMethod.Text) Then
                    If bMetaCharAsterisk Then
                        sExcludeR = Replace(sExcludeR, "*", "%", , , CompareMethod.Text)
                    Else
                        sExcludeR = Replace(sExcludeR, "*", "[*]", , , CompareMethod.Text)
                    End If
                End If
                If 0 < InStr(sExcludeR, "_", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "_", "[_]", , , CompareMethod.Text)
                End If
                If 0 < InStr(sExcludeR, "^", CompareMethod.Text) Then
                    sExcludeR = Replace(sExcludeR, "^", "＾", , , CompareMethod.Text)
                End If
            Else
                For n As Integer = LBound(sPhrase) To UBound(sPhrase)
                    sPhrase(n) = Replace(sPhrase(n), "'", "’", , , CompareMethod.Text)
                    If 0 < InStr(sPhrase(n), "[", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "[", "[[]", , , CompareMethod.Text)
                    End If
                    'If 0 < InStr(sPhrase(n), "*", CompareMethod.Text) Then
                    '    sPhrase(n) = Replace(sPhrase(n), "*", "[*]", , , CompareMethod.Text)
                    'End If
                    If 0 < InStr(sPhrase(n), "?", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "?", "[?]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), "#", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "#", "[#]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), "-", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "-", "[-]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), "+", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "+", "[+]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), ".", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), ".", "[.]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), "%", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "%", "[%]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), "*", CompareMethod.Text) Then
                        If bMetaCharAsterisk Then
                            sPhrase(n) = Replace(sPhrase(n), "*", "%", , , CompareMethod.Text)
                        Else
                            sPhrase(n) = Replace(sPhrase(n), "*", "[*]", , , CompareMethod.Text)
                        End If
                    End If
                    If 0 < InStr(sPhrase(n), "_", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "_", "[_]", , , CompareMethod.Text)
                    End If
                    If 0 < InStr(sPhrase(n), "^", CompareMethod.Text) Then
                        sPhrase(n) = Replace(sPhrase(n), "^", "＾", , , CompareMethod.Text)
                    End If
                Next
            End If

            Select Case nCase
                Case 1
                    sSQL &= "(   MainIndex.MainMemo LIKE '%" & sFreeWord & "%'" &
                            " OR MainIndex.ExtraMemo LIKE '%" & sFreeWord & "%')"
                Case 3
                    If bPhrase Then
                        If MY_SUBJECT_CODE = "E" Then
                            '英語のフレーズ検索は、単語に一致とする
                            Const TOKEN_CHAR = "[!0-9A-Za-z_]"
                            If sFreeWord <> "" Then
                                If "" <> sExcludeL Then
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText = '" & sFreeWord & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sFreeWord & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sFreeWord & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sFreeWord & TOKEN_CHAR & "%'"
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText = '" & sExcludeL & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeL & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sExcludeL & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeL & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                ElseIf "" <> sExcludeR Then
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText = '" & sFreeWord & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sFreeWord & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sFreeWord & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sFreeWord & TOKEN_CHAR & "%'"
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText = '" & sExcludeR & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeR & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sExcludeR & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeR & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                Else
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText = '" & sFreeWord & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sFreeWord & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sFreeWord & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sFreeWord & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                End If
                            Else
                                sSQL &= "("
                                '
                                If "" <> sExcludeL Then
                                    sSQL &= "("
                                ElseIf "" <> sExcludeR Then
                                    sSQL &= "("
                                Else
                                End If

                                sSQL &= "("
                                sSQL &= "MainIndex.ExamText = '" & sPhrase(0) & "' OR "
                                sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sPhrase(0) & "' OR "
                                sSQL &= "MainIndex.ExamText LIKE '" & sPhrase(0) & TOKEN_CHAR & "%' OR "
                                sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sPhrase(0) & TOKEN_CHAR & "%'"
                                sSQL &= ")"
                                '
                                If 1 < sPhrase.Length Then
                                    sSQL &= " " & sPhraseJoin(0) & " "
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText = '" & sPhrase(1) & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sPhrase(1) & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sPhrase(1) & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sPhrase(1) & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                End If
                                '
                                If 2 < sPhrase.Length Then
                                    sSQL &= " " & sPhraseJoin(1) & " "
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText = '" & sPhrase(2) & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sPhrase(2) & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sPhrase(2) & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sPhrase(2) & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                End If

                                If "" <> sExcludeL Then
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText = '" & sExcludeL & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeL & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sExcludeL & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeL & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                ElseIf "" <> sExcludeR Then
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText = '" & sExcludeR & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeR & "' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '" & sExcludeR & TOKEN_CHAR & "%' OR "
                                    sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeR & TOKEN_CHAR & "%'"
                                    sSQL &= ")"
                                Else
                                End If
                                '
                                sSQL &= ")"

                            End If
                        Else
                            If sFreeWord <> "" Then
                                If "" <> sExcludeL Then
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sFreeWord & "%'"
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sExcludeL & "%'"
                                    sSQL &= ")"
                                ElseIf "" <> sExcludeR Then
                                    sSQL &= "("
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sFreeWord & "%'"
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sExcludeR & "%'"
                                    sSQL &= ")"
                                Else
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sFreeWord & "%'"
                                End If
                            Else
                                sSQL &= "("
                                '
                                If "" <> sExcludeL Then
                                    sSQL &= "("
                                ElseIf "" <> sExcludeR Then
                                    sSQL &= "("
                                Else
                                End If

                                sSQL &= "MainIndex.ExamText LIKE '%" & sPhrase(0) & "%'"
                                '
                                If 1 < sPhrase.Length Then
                                    sSQL &= " " & sPhraseJoin(0) & " MainIndex.ExamText LIKE '%" & sPhrase(1) & "%'"
                                End If
                                '
                                If 2 < sPhrase.Length Then
                                    sSQL &= " " & sPhraseJoin(1) & " MainIndex.ExamText LIKE '%" & sPhrase(2) & "%'"
                                End If

                                If "" <> sExcludeL Then
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sExcludeL & "%'"
                                    sSQL &= ")"
                                ElseIf "" <> sExcludeR Then
                                    sSQL &= ") AND NOT ("
                                    sSQL &= "MainIndex.ExamText LIKE '%" & sExcludeR & "%'"
                                    sSQL &= ")"
                                Else
                                End If
                                '
                                sSQL &= ")"
                            End If
                        End If
                    ElseIf "" = sFreeWord Then
                        sSQL &= "("
                        '
                        If MY_SUBJECT_CODE = "E" Then
                            '英語のNOT検索は、単語に一致とする
                            Const TOKEN_CHAR = "[!0-9A-Za-z_]"
                            If "" <> sExcludeL Then
                                sSQL &= "NOT ("
                                sSQL &= "MainIndex.ExamText = '" & sExcludeL & "' OR "
                                sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeL & "' OR "
                                sSQL &= "MainIndex.ExamText LIKE '" & sExcludeL & TOKEN_CHAR & "%' OR "
                                sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeL & TOKEN_CHAR & "%'"
                                sSQL &= ")"
                            ElseIf "" <> sExcludeR Then
                                sSQL &= " AND NOT ("
                                sSQL &= "MainIndex.ExamText = '" & sExcludeR & "' OR "
                                sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeR & "' OR "
                                sSQL &= "MainIndex.ExamText LIKE '" & sExcludeR & TOKEN_CHAR & "%' OR "
                                sSQL &= "MainIndex.ExamText LIKE '%" & TOKEN_CHAR & sExcludeR & TOKEN_CHAR & "%'"
                                sSQL &= ")"
                            Else
                            End If
                        Else
                            If "" <> sExcludeL Then
                                sSQL &= "NOT ("
                                sSQL &= "MainIndex.ExamText LIKE '%" & sExcludeL & "%'"
                                sSQL &= ")"
                            ElseIf "" <> sExcludeR Then
                                sSQL &= " AND NOT ("
                                sSQL &= "MainIndex.ExamText LIKE '%" & sExcludeR & "%'"
                                sSQL &= ")"
                            Else
                            End If
                        End If
                        '
                        sSQL &= ")"
                    Else
                        Dim sWord() As String = Split(sFreeWord, " ", MAX_JK_FREEWORD, CompareMethod.Text)
                        If 1 < sWord.Length Then
                            sSQL &= "("
                            For n As Integer = LBound(sWord) To UBound(sWord) - 1
                                sSQL &= "MainIndex.ExamText LIKE '%" & sWord(n) & "%' AND "
                            Next
                            sSQL &= "MainIndex.ExamText LIKE '%" & sWord(UBound(sWord)) & "%')"
                        Else
                            sSQL &= "MainIndex.ExamText LIKE '%" & sFreeWord & "%'"
                        End If
                    End If
                Case 4
                    sSQL &= "(MainIndex.BunruiName LIKE '%" & sFreeWord & "%')"
                    'pb_sSQLstringWhere &= "(BunruiIndex.BunruiName LIKE '%" & sFreeWord & "%' OR "
                    'pb_sSQLstringWhere &= " BunruiIndex_1.BunruiName LIKE '%" & sFreeWord & "%' OR "
                    'pb_sSQLstringWhere &= " BunruiIndex_2.BunruiName LIKE '%" & sFreeWord & "%' OR "
                    'pb_sSQLstringWhere &= " BunruiIndex_3.BunruiName LIKE '%" & sFreeWord & "%' OR "
                    'pb_sSQLstringWhere &= " BunruiIndex_4.BunruiName LIKE '%" & sFreeWord & "%')"
                Case Else
            End Select

            pb_sSQLstringWhere &= sSQL
            MakeBaseSQL(IIf(bMetaCharAsterisk, 1, 0))

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            MakeJokenWord = sSQL
        End Try

    End Function

    Public Sub MakeBaseSQL(Optional ByVal nMeta As Integer = -1)

        Try
            pb_sSQLstring = "SELECT " & pb_sSQLstringField & " FROM " & pb_sSQLstringFrom

            If pb_sSQLstringWhere <> "" Then
                pb_sSQLstring &= " WHERE " & pb_sSQLstringWhere
            End If

            If pb_sSQLstringOrder <> "" Then
                pb_sSQLstring &= " ORDER BY " & pb_sSQLstringOrder
            End If

            '履歴に登録
            AddSQLhistory(nMeta)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub AddSQLhistory(ByVal nMeta As Integer)

        Try
            pb_nSQLMeta = nMeta

            pb_nSQLHistoryCount = pb_nSearchTreeIndex + 1
            ReDim Preserve pb_sSQLHistory(pb_nSQLHistoryCount)
            pb_sSQLHistory(pb_nSQLHistoryCount) = pb_sSQLstring
            ReDim Preserve pb_nSQLMetaHistory(pb_nSQLHistoryCount)
            pb_nSQLMetaHistory(pb_nSQLHistoryCount) = pb_nSQLMeta

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub RefreshSQLhistory(ByVal sOldWhere As String, ByVal sNewWhere As String)

        Try
            For n As Integer = pb_sSQLHistory.GetLowerBound(0) To pb_sSQLHistory.GetUpperBound(0) - 1
                pb_sSQLHistory(n) = pb_sSQLHistory(n).Replace(sOldWhere, sNewWhere)
            Next

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub RollbackSQLHistory()

        Try
            pb_sSQLstring = pb_sSQLHistory(pb_nSearchTreeIndex)
            pb_nSQLMeta = pb_nSQLMetaHistory(pb_nSearchTreeIndex)
            SetWhereHistory(pb_sSQLstring)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub SetWhereHistory(ByVal sSQL As String)

        Try
            Dim nLeft As Integer = sSQL.IndexOf("WHERE") + Len("WHERE") + 1
            Dim nRight As Integer = sSQL.IndexOf("ORDER")

            pb_sSQLstringWhere = Mid(sSQL, nLeft, nRight - nLeft)

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub
#End Region

#Region "<<<< 処理 >>>>"
    Public Function CreateObjectWord(ByRef oWpObj As Object) As Boolean

        Try
            oWpObj = GetObject(, "Word.Application")
            CreateObjectWord = False
        Catch ex As Exception
            oWpObj = CreateObject("Word.Application")
            CreateObjectWord = True
        End Try

    End Function

    Public Function CreateObjectTaro(ByRef oWpObj As Object) As Boolean

        Try
            oWpObj = GetObject(, "JXW.Application")
            CreateObjectTaro = False
        Catch ex As Exception
            oWpObj = CreateObject("JXW.Application")
            CreateObjectTaro = True
        End Try

    End Function

    '出典の取得
    Public Function GetDaimonNo2Source(ByVal sDaimonNo As String) As String

        Dim sSQL As String

        GetDaimonNo2Source = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                sSQL = "SELECT SourceText FROM MainIndex WHERE DaimonNo = '" & sDaimonNo & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    With dtSet.Tables(0)
                        If 0 < .Rows.Count Then
                            GetDaimonNo2Source = .Rows(0).Item(0).ToString & ""
                        End If
                    End With

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Public Function GetDaimonToCommon(ByVal sDaimonNo As String) As String

        Dim sSQL As String

        GetDaimonToCommon = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                sSQL = "SELECT CommonNo FROM MainIndex WHERE DaimonNo = '" & sDaimonNo & "'"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    With dtSet.Tables(0)
                        If 0 < .Rows.Count Then
                            GetDaimonToCommon = .Rows(0).Item(0).ToString & ""
                        End If
                    End With

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Function

    Public Function GetFileNo(ByVal sDaimonNo As String, ByRef sFileNo As String, ByRef nDaimonID As Integer) As String

        Dim sSQL As String = ""
        Dim sErrMsg As String = ""

        GetFileNo = ""

        Try
            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                sSQL = "SELECT FileIndex.FileNo" &
                            ", MainIndex.DaimonID" &
                        " FROM FileIndex, MainIndex" &
                       " WHERE MainIndex.DaimonNo = '" & sDaimonNo & "'" &
                         " AND MainIndex.FileID = FileIndex.FileID"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)
                    If 0 < dtSet.Tables(0).Rows.Count Then

                        With dtSet.Tables(0).Rows(0)
                            sFileNo = .Item(0) & ""
                            nDaimonID = CType(.Item(1) & "", Integer)
                        End With

                        '2004年度以降に対応（定数 YEARCODE は、2000年～のコードなので、2004年以降の部分のみ切り出す）
                        If 0 <= YEARCODE.Substring(4).IndexOf(sFileNo.Substring(0, 1)) Then
                            Dim sDaimonID As String
                            If nDaimonID < 10 Then
                                sDaimonID = CType(nDaimonID, String)
                            Else
                                sDaimonID = Chr(Asc("A") + nDaimonID - 10)
                            End If
                            sFileNo = sFileNo.Substring(0, 6) & sDaimonID
                        End If

                        sErrMsg = ""

                    Else
                        sErrMsg = "該当するデータがありません"
                    End If

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

            GetFileNo = sErrMsg

        Catch ex As Exception
            GetFileNo = Err.Description
        End Try

    End Function

    Public Sub PlaySoundFile(ByVal sPathName As String)

        If Not CTUserSettings.Instance.enableSound Then
            Exit Sub
        End If

        Try
            Using mp As New Media.SoundPlayer(sPathName)
                mp.Play()
            End Using
        Catch ex As Exception
        End Try

    End Sub

    Public Function CreateDBConnStr() As String

        CreateDBConnStr = "Provider=Microsoft.Jet.OLEDB.4.0;" _
                        & "Data Source=" & pb_sIndexFilePath & ";" _
                        & "Jet OLEDB:Database Password=" & DB_PASSWD & ";"

    End Function

    Public Sub SetPaperSizeList(ByVal lboxSelectFormat As ListBox, ByVal sWpApp As String)

        Dim sTempDirectory As String = ""
        Dim sTempFilePath As String = ""
        Dim sTempFileName As String = ""

        Try
            If lboxSelectFormat Is Nothing Then
                Exit Sub
            End If

            sTempDirectory = CtCommonSettings.Instance.initTempDir
            lboxSelectFormat.Items.Clear()
            If Not IsNothing(sWpApp) Then
                If sWpApp.ToLower = DOCAPP_ICHITARO.ToLower Then
                    sTempFilePath = System.IO.Path.Combine(sTempDirectory, DOCAPP_ICHITARO, "*.*")
                Else
                    sTempFilePath = System.IO.Path.Combine(sTempDirectory, DOCAPP_WORD, "*.*")
                End If
            Else
                sTempFilePath = System.IO.Path.Combine(sTempDirectory, DOCAPP_WORD, "*.*")
            End If

            sTempFileName = Dir(sTempFilePath, FileAttribute.Normal)
            Do While sTempFileName <> ""
                If Not IsNothing(sWpApp) Then
                    If sWpApp.ToLower = DOCAPP_ICHITARO.ToLower Then
                        If System.IO.Path.GetExtension(sTempFileName) = ".jtt" Or
                           System.IO.Path.GetExtension(sTempFileName) = ".jttc" Then
                            lboxSelectFormat.Items.Add(sTempFileName)
                        End If
                    Else
                        If System.IO.Path.GetExtension(sTempFileName) = ".dot" Or
                           System.IO.Path.GetExtension(sTempFileName) = ".dotx" Then
                            lboxSelectFormat.Items.Add(sTempFileName)
                        End If
                    End If
                Else
                    If System.IO.Path.GetExtension(sTempFileName) = ".dot" Or
                       System.IO.Path.GetExtension(sTempFileName) = ".dotx" Then
                        lboxSelectFormat.Items.Add(sTempFileName)
                    End If
                End If
                sTempFileName = Dir()
            Loop
            lboxSelectFormat.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show(MethodBase.GetCurrentMethod.Name & "#" & Err.Number & vbNewLine & Err.Description,
                            MSGTTL_ERR, MessageBoxButton.OK, MessageBoxImage.Error)
        End Try

    End Sub

    Public Sub ViewOutputLayout(ByVal nLayout As Integer, ByVal rchSampleArea As C1.WPF.RichTextBox.C1RichTextBox)

        Dim range As RichTextBox.Documents.C1TextRange

        With rchSampleArea

            .HideSelection = True
            .Select(0, .Text.Length)
            .SelectionBackground = .Background
            .Selection.FontFamily = .FontFamily
            .Selection.FontSize = .FontSize
            .Selection.FontStyle = .FontStyle
            .Select(0, 0)

            Select Case nLayout
                Case 1
                    .Text = " 【問題１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解答１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解説１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【問題２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解答２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解説２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 "
                    range = .GetTextRange(0, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(8, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(28, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(36, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(56, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(64, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(84, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(92, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(112, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(120, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(140, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(148, 21)
                    range.FontSize = .FontSize - 4
                Case 2
                    .Text = " 【問題１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【問題２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解答１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解説１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解答２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解説２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 "
                    range = .GetTextRange(0, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(8, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(28, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(36, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(56, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(64, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(84, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(92, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(112, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(120, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(140, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(148, 21)
                    range.FontSize = .FontSize - 4
                Case 3
                    .Text = " 【問題１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【問題２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解答１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解答２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解説１】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 " & vbNewLine &
                            " 【解説２】 " & vbNewLine &
                            " 〓 〓 〓 〓 〓 〓 〓 〓 〓 "
                    range = .GetTextRange(0, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(8, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(28, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(36, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(56, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(64, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(84, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(92, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(112, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&H0, &H0, &HFF))
                    range = .GetTextRange(120, 21)
                    range.FontSize = .FontSize - 4
                    range = .GetTextRange(140, 7)
                    range.Foreground = New SolidColorBrush(Color.FromRgb(&HFF, &H0, &H0))
                    range = .GetTextRange(148, 21)
                    range.FontSize = .FontSize - 4
            End Select
        End With

    End Sub

    Public Function GetMaxTestRenban(ByRef nTestKey As Integer, ByRef sErrMsg As String) As String

        Dim sErrCode As String = ""

        Try
            sErrMsg = ""

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                Dim sSQL As String = "SELECT MAX(TestKey) FROM TestLogIndex"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    With dtSet.Tables(0)

                        If 0 < .Rows.Count Then
                            nTestKey = "0" & .Rows(0)(0).ToString
                        Else
                            nTestKey = 0
                        End If

                    End With

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            sErrCode = Err.Number
            sErrMsg = Err.Description

        Finally
            GetMaxTestRenban = sErrCode
        End Try

    End Function

    Public Function GetMaxTestID(ByRef nTestID As Integer, ByRef sErrMsg As String) As String

        Dim sErrCode As String = ""

        Try
            sErrMsg = ""

            Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                '接続文字列を作成して接続を開始する
                oleCn.ConnectionString = CreateDBConnStr()

                '選択SQL文を作成してレコードを取得する
                Dim sSQL As String = "SELECT MAX(TestID) FROM TestLogIndex"

                Using oleDa As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(sSQL, oleCn)

                    'データセットから該当レコードを取得する
                    Dim dtSet As DataSet = New DataSet()
                    oleDa.Fill(dtSet)

                    With dtSet.Tables(0)

                        If 0 < .Rows.Count Then
                            nTestID = "0" & .Rows(0)(0).ToString
                        Else
                            nTestID = 0
                        End If

                    End With

                End Using

                '接続を終了する
                oleCn.Close()

            End Using

        Catch ex As Exception
            sErrCode = Err.Number
            sErrMsg = Err.Description

        Finally
            GetMaxTestID = sErrCode
        End Try

    End Function

    Public Function AddTestLogIndex(ByVal typHistory As HISTORY, ByRef sErrMsg As String) As String

        Dim sErrCode As String = ""

        Try
            sErrMsg = ""

            With typHistory

                '挿入SQL文を作成してレコードを更新する
                .sTestMemo = IIf("" = .sTestMemo.Trim, " ", .sTestMemo.Trim)
                .sSetName = IIf("" = .sSetName.Trim, " ", .sSetName.Trim)
                Dim sSQL As String = "INSERT INTO TestLogIndex VALUES(" & .nTestKey.ToString &
                                                                    "," & .nTestID.ToString &
                                                                    ",'" & .dtDate.ToString(FORMAT_DATETIME) & "'" &
                                                                    ",'" & .sFileNo & "'" &
                                                                    "," & .sMondaiID &
                                                                    ",'" & .sNendoCode & "'" &
                                                                    ",'" & .sNyushiInfo.Replace("'", "''") & "'" &
                                                                    ",'" & .sMondai.Replace("'", "''") & "'" &
                                                                    ",'" & .sMondaiNo & "'" &
                                                                    ",'" & .sFindItems.Replace("'", "''") & "'" &
                                                                    ",'" & .sTestMemo.Replace("'", "''") & "'" &
                                                                    ",'" & .sSetName.Replace("'", "''") & "'" &
                                                                    ")"

                Using oleCn As OleDb.OleDbConnection = New OleDb.OleDbConnection

                    '接続文字列を作成してユーザMDBへの接続を開始する
                    oleCn.ConnectionString = CreateDBConnStr()
                    oleCn.Open()

                    Using oleCmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(sSQL, oleCn)

                        oleCmd.ExecuteNonQuery()

                    End Using

                    '接続を終了する
                    oleCn.Close()

                End Using

            End With

        Catch ex As Exception
            sErrCode = Err.Number
            sErrMsg = Err.Description

        Finally
            AddTestLogIndex = sErrCode
        End Try

    End Function
#End Region
End Module
