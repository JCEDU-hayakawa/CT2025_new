#include "stdafx.h"
#include "CTY1.h"

//-----------------------------------------------------------------------------
// エントリポイント
//-----------------------------------------------------------------------------
BOOL APIENTRY DllMain( HANDLE hModule, 
                       DWORD  ul_reason_for_call, 
                       LPVOID lpReserved
					 )
{
    switch (ul_reason_for_call)
	{
		case DLL_PROCESS_ATTACH:
		case DLL_THREAD_ATTACH:
		case DLL_THREAD_DETACH:
		case DLL_PROCESS_DETACH:
			break;
    }
    return TRUE;
}

//-----------------------------------------------------------------------------
// 関数名：検証ロジック
// 機　能：指定されたシリアル番号文字列を検証する
// 引　数：LPSTR szSerialNum : シリアル番号文字列
// 戻り値：検証合格；VALIDATION_SUCCESS，検証不合格；VALDIATION_FAILED
// 備　考：
// 履　歴：
//-----------------------------------------------------------------------------
LONG WINAPI ValidateSNCTY1(HWND hwnd, LPSTR szSrcDir, LPSTR szSupport, LPSTR szSerialNum, LPSTR szDbase)
{
	// シリアル番号文字列を作業バッファにコピーする
	char szTemp[255 + 1];
	strcpy(szTemp, szSerialNum);
	szTemp[255] = '\0';

	// シリアル番号文字列をトークンで分離する
	LPSTR szField1 = strtok(szTemp, TOKEN_SEPERATOR);
	// 第1フィールドがNULLならＮＧ
	if (NULL == szField1) {
		return VALDIATION_FAILED;
	}
	LPSTR szField2 = strtok(NULL, TOKEN_SEPERATOR);
	// 第2フィールドがNULLならＮＧ
	if (NULL == szField2) {
		return VALDIATION_FAILED;
	}
	LPSTR szField3 = strtok(NULL, TOKEN_SEPERATOR);
	// 第3フィールドがNULLならＮＧ
	if (NULL == szField3) {
		return VALDIATION_FAILED;
	}
	LPSTR szField4 = strtok(NULL, TOKEN_SEPERATOR);
	// 第4フィールドがNULLならＮＧ
	if (NULL == szField4) {
		return VALDIATION_FAILED;
	}

	// 第1～4フィールドの検証
	if (ValidateField1_4(szField1, szField2, szField3, szField4) != VALIDATION_SUCCESS) {
		return VALDIATION_FAILED;
	}

	TCHAR szCommand[_MAX_PATH + 1];
	::lstrcpy(szCommand, szSrcDir);
	::lstrcat(szCommand, "SerialChk.exe Y1 ");
	::lstrcat(szCommand, szField1);

	PROCESS_INFORMATION pi;
	::ZeroMemory(&pi, sizeof(pi));

	STARTUPINFO si;
	::ZeroMemory(&si, sizeof(si));
	si.cb = sizeof(si);

	DWORD rc;
	rc = 0;

	if (::CreateProcess(NULL, szCommand, NULL, NULL, FALSE, 0, NULL, NULL, &si, &pi)) {
		::WaitForSingleObject(pi.hProcess, INFINITE);
		::GetExitCodeProcess(pi.hProcess, &rc);
		::CloseHandle(pi.hProcess);
		::CloseHandle(pi.hThread);
	}
	if (0 == rc) {
		return VALDIATION_FAILED;
	}

	// 検証合格した場合はレジストリに登録する
	HKEY hKey;
	TCHAR szKey[128 + 1];
	::wsprintf(szKey, "SOFTWARE\\JC_EDU\\CT2025\\%s\\INFO", KAMOKU_NAME); //TODO:【年度修正】
	if (ERROR_SUCCESS == ::RegCreateKeyEx(HKEY_LOCAL_MACHINE, szKey, 0, NULL, REG_OPTION_NON_VOLATILE, KEY_WRITE, NULL, &hKey, NULL)) {
		::RegSetValueEx(hKey, "SerialNum", 0, REG_SZ, (BYTE*)szSerialNum, ::strlen(szSerialNum) + 1);
		::RegCloseKey(hKey);
	}

	return VALIDATION_SUCCESS;
}

//-----------------------------------------------------------------------------
// 関数名：第1～4フィールド検証
// 機　能：指定されたシリアル番号文字列を検証する
// 引　数：LPSTR szField1 : 第1フィールド文字列
// 　　　　LPSTR szField2 : 第2フィールド文字列
// 　　　　LPSTR szField3 : 第3フィールド文字列
// 　　　　LPSTR szField4 : 第4フィールド文字列
// 戻り値：検証合格；VALIDATION_SUCCESS，検証不合格；VALDIATION_FAILED
// 備　考：
// 履　歴：
//-----------------------------------------------------------------------------
LONG ValidateField1_4(LPSTR szField1, LPSTR szField2, LPSTR szField3, LPSTR szField4)
{
	BOOL bUpdate;

	// 第1フィールドが固定した文字列であればＯＫ
	if (0 == _stricmp(szField1, SERIALNUM_FIELD1)) {
		bUpdate = FALSE;
	}
	else if (0 == _stricmp(szField1, SERIALNUM_FIELD1UPD)) {
		bUpdate = TRUE;
	}
	else {
		return VALDIATION_FAILED;
	}

	// 第2～4フィールドの文字列長が仕様外ならＮＧ
	if (SERIALNUMBER_F2LENGTH != strlen(szField2)) {
		return VALDIATION_FAILED;
	}
	if (SERIALNUMBER_F3LENGTH != strlen(szField3)) {
		return VALDIATION_FAILED;
	}
	if (SERIALNUMBER_F4LENGTH != strlen(szField4)) {
		return VALDIATION_FAILED;
	}

	char szAAAA[16 + 1];
	char szBBBB[16 + 1];
	char szCCCC[16 + 1];
	char szDDDD[16 + 1];

	szAAAA[0] = *szField1++;
	szAAAA[1] = *szField1++;
	szAAAA[2] = *szField1++;
	szAAAA[3] = *szField1++;
	szAAAA[4] = '\0';
	szBBBB[0] = *szField2++;
	szBBBB[1] = *szField2++;
	szBBBB[2] = *szField2++;
	szBBBB[3] = *szField2++;
	szBBBB[4] = '\0';
	szCCCC[0] = *szField3++;
	szCCCC[1] = *szField3++;
	szCCCC[2] = *szField3++;
	szCCCC[3] = *szField3++;
	szCCCC[4] = '\0';
	szDDDD[0] = *szField4++;
	szDDDD[1] = *szField4++;
	szDDDD[2] = *szField4++;
	szDDDD[3] = *szField4++;
	szDDDD[4] = '\0';

	// 第2～4フィールドが0001～9999であればＯＫ
	if (((szBBBB[0] < '0') || ('9' < szBBBB[0])) ||
		((szBBBB[1] < '0') || ('9' < szBBBB[1])) ||
		((szBBBB[2] < '0') || ('9' < szBBBB[2])) ||
		((szBBBB[3] < '0') || ('9' < szBBBB[3]))) {
		return VALDIATION_FAILED;
	}
	if (((szCCCC[0] < '0') || ('9' < szCCCC[0])) ||
		((szCCCC[1] < '0') || ('9' < szCCCC[1])) ||
		((szCCCC[2] < '0') || ('9' < szCCCC[2])) ||
		((szCCCC[3] < '0') || ('9' < szCCCC[3]))) {
		return VALDIATION_FAILED;
	}
	if (((szDDDD[0] < '0') || ('9' < szDDDD[0])) ||
		((szDDDD[1] < '0') || ('9' < szDDDD[1])) ||
		((szDDDD[2] < '0') || ('9' < szDDDD[2])) ||
		((szDDDD[3] < '0') || ('9' < szDDDD[3]))) {
		return VALDIATION_FAILED;
	}

	// フィールドを数値に変換する
	long lNumToAAAA = atol(szAAAA);
	long lNumToBBBB = atol(szBBBB);
	long lNumToCCCC = atol(szCCCC);
	long lNumToDDDD = atol(szDDDD);

	_int64 lNumToCCCCDDDD;
	char szCCCCDDDD[33 + 1];

	// CCCCDDDD = AAAA * BBBB * CHECK_VALUE
	lNumToCCCCDDDD = (_int64)lNumToAAAA * (_int64)lNumToBBBB * (_int64)CHECK_VALUE;

	_i64toa(lNumToCCCCDDDD, szCCCCDDDD, 10);
	int nLen = strlen(szCCCCDDDD);

	// 末尾の8桁がCCCCDDDDでなければＮＧ
	if ((szCCCC[0] != ((7 < nLen) ? szCCCCDDDD[nLen - 8] : '0')) ||
		(szCCCC[1] != ((6 < nLen) ? szCCCCDDDD[nLen - 7] : '0')) ||
		(szCCCC[2] != ((5 < nLen) ? szCCCCDDDD[nLen - 6] : '0')) ||
		(szCCCC[3] != ((4 < nLen) ? szCCCCDDDD[nLen - 5] : '0')) ||
		(szDDDD[0] != ((3 < nLen) ? szCCCCDDDD[nLen - 4] : '0')) ||
		(szDDDD[1] != ((2 < nLen) ? szCCCCDDDD[nLen - 3] : '0')) ||
		(szDDDD[2] != ((1 < nLen) ? szCCCCDDDD[nLen - 2] : '0')) ||
		(szDDDD[3] != ((0 < nLen) ? szCCCCDDDD[nLen - 1] : '0'))) {
		return VALDIATION_FAILED;
	}

	return VALIDATION_SUCCESS;
}
