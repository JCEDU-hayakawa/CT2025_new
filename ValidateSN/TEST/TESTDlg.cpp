// TESTDlg.cpp : インプリメンテーション ファイル
//

#include "stdafx.h"
#include "TEST.h"
#include "TESTDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

typedef LONG (WINAPI *ValidateSNCTE)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);
typedef LONG (WINAPI *ValidateSNCTJ)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);
typedef LONG (WINAPI *ValidateSNCTM)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);
typedef LONG (WINAPI *ValidateSNCTY1)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);
typedef LONG (WINAPI *ValidateSNCTY2)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);
typedef LONG (WINAPI *ValidateSNCTZ1)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);
typedef LONG (WINAPI *ValidateSNCTZ2)(HWND, LPSTR, LPSTR, LPSTR, LPSTR);

typedef LONG (WINAPI *SerialChk)(HWND);

/////////////////////////////////////////////////////////////////////////////
// CTESTDlg ダイアログ

CTESTDlg::CTESTDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CTESTDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CTESTDlg)
		// メモ: この位置に ClassWizard によってメンバの初期化が追加されます。
	//}}AFX_DATA_INIT
	// メモ: LoadIcon は Win32 の DestroyIcon のサブシーケンスを要求しません。
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CTESTDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CTESTDlg)
	DDX_Control(pDX, IDC_RADIO7, m_Z2);
	DDX_Control(pDX, IDC_RADIO6, m_Z1);
	DDX_Control(pDX, IDC_RADIO5, m_Y2);
	DDX_Control(pDX, IDC_RADIO4, m_Y1);
	DDX_Control(pDX, IDC_RADIO3, m_M);
	DDX_Control(pDX, IDC_RADIO2, m_J);
	DDX_Control(pDX, IDC_RADIO1, m_E);
	DDX_Control(pDX, IDC_EDIT1, m_SerialNum);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CTESTDlg, CDialog)
	//{{AFX_MSG_MAP(CTESTDlg)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CTESTDlg メッセージ ハンドラ

BOOL CTESTDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// このダイアログ用のアイコンを設定します。フレームワークはアプリケーションのメイン
	// ウィンドウがダイアログでない時は自動的に設定しません。
	SetIcon(m_hIcon, TRUE);			// 大きいアイコンを設定
	SetIcon(m_hIcon, FALSE);		// 小さいアイコンを設定
	
	// TODO: 特別な初期化を行う時はこの場所に追加してください。
	m_E.SetCheck(TRUE);
	
	return TRUE;  // TRUE を返すとコントロールに設定したフォーカスは失われません。
}

// もしダイアログボックスに最小化ボタンを追加するならば、アイコンを描画する
// コードを以下に記述する必要があります。MFC アプリケーションは document/view
// モデルを使っているので、この処理はフレームワークにより自動的に処理されます。

void CTESTDlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // 描画用のデバイス コンテキスト

		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

		// クライアントの矩形領域内の中央
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// アイコンを描画します。
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

// システムは、ユーザーが最小化ウィンドウをドラッグしている間、
// カーソルを表示するためにここを呼び出します。
HCURSOR CTESTDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

void CTESTDlg::OnOK() 
{
	// TODO: この位置にその他の検証用のコードを追加してください
	HINSTANCE		hDLL;
	ValidateSNCTE	fn;
//	SerialChk		fnUPD;
	LONG			lResult;
	TCHAR			szSerialNum[256 + 1];

	if (m_E.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTE.dll");
	}
	else if (m_J.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTJ.dll");
	}
	else if (m_M.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTM.dll");
	}
	else if (m_Y1.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTY1.dll");
	}
	else if (m_Y2.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTY2.dll");
	}
	else if (m_Z1.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTZ1.dll");
	}
	else if (m_Z2.GetCheck()) {
		hDLL = LoadLibrary("ValidateSNCTZ2.dll");
	}

	if (NULL == hDLL) {
		MessageBox("検証用DLLがリンクできません。");
	}
	else {
		if (m_E.GetCheck()) {
			fn = (ValidateSNCTE)GetProcAddress(hDLL, "ValidateSNCTE");
		}
		else if (m_J.GetCheck()) {
			fn = (ValidateSNCTJ)GetProcAddress(hDLL, "ValidateSNCTJ");
		}
		else if (m_M.GetCheck()) {
			fn = (ValidateSNCTM)GetProcAddress(hDLL, "ValidateSNCTM");
		}
		else if (m_Y1.GetCheck()) {
			fn = (ValidateSNCTY1)GetProcAddress(hDLL, "ValidateSNCTY1");
		}
		else if (m_Y2.GetCheck()) {
			fn = (ValidateSNCTY2)GetProcAddress(hDLL, "ValidateSNCTY2");
		}
		else if (m_Z1.GetCheck()) {
			fn = (ValidateSNCTZ1)GetProcAddress(hDLL, "ValidateSNCTZ1");
		}
		else if (m_Z2.GetCheck()) {
			fn = (ValidateSNCTZ2)GetProcAddress(hDLL, "ValidateSNCTZ2");
		}
		if (NULL == fn) {
			MessageBox("検証用DLLが正しくありません。");
		}
		else {
			m_SerialNum.GetWindowText(szSerialNum, sizeof(szSerialNum));
			lResult = fn(m_hWnd, "", "", szSerialNum, "");
			sprintf(szSerialNum, "戻り値：%d ", lResult);
			if (lResult == 1) {
				strcat(szSerialNum, "(OK)");
			} else {
				strcat(szSerialNum, "(NG)");
			}
			MessageBox(szSerialNum);

			FreeLibrary(hDLL);
			return;
		}
		FreeLibrary(hDLL);
	}

	CDialog::OnOK();
}
