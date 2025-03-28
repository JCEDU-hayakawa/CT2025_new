#ifdef CTY2_EXPORTS
#define CTY2_API __declspec(dllexport)
#else
#define CTY2_API __declspec(dllimport)
#endif

//-----------------------------------------------------------------------------
// 定数定義
//-----------------------------------------------------------------------------
#define TOKEN_SEPERATOR			"-"					// シリアル番号文字列のセパレータ文字
#define VALIDATION_SUCCESS		1					// 検証合格時の戻り値
#define VALDIATION_FAILED		-1					// 検証不合格時の戻り値
#define SERIALNUM_FIELD1		"3725"				// シリアル番号第1フィールドの文字列（製品タイプＹ）
#define SERIALNUM_FIELD1UPD		"3735"				// シリアル番号第1フィールドの文字列（製品タイプＹアップグレード）
#define SERIALNUMBER_F2LENGTH	4					// シリアル番号第2フィールドの文字列長
#define SERIALNUMBER_F3LENGTH	4					// シリアル番号第3フィールドの文字列長
#define SERIALNUMBER_F4LENGTH	4					// シリアル番号第4フィールドの文字列長
#define KAMOKU_NAME				"Science2"			// レジストリ登録用の科目名
#define CHECK_VALUE				9429163				// チェック用の定数

//-----------------------------------------------------------------------------
// 関数プロトタイプ
//-----------------------------------------------------------------------------
LONG ValidateField1_4(LPSTR, LPSTR, LPSTR, LPSTR);	// 第1～4フィールド検証

