// TESTDlg.h : ヘッダー ファイル
//

#if !defined(AFX_TESTDLG_H__4BBC0B1E_B298_45A6_9CD8_8CC2A5916330__INCLUDED_)
#define AFX_TESTDLG_H__4BBC0B1E_B298_45A6_9CD8_8CC2A5916330__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CTESTDlg ダイアログ

class CTESTDlg : public CDialog
{
// 構築
public:
	CTESTDlg(CWnd* pParent = NULL);	// 標準のコンストラクタ

// ダイアログ データ
	//{{AFX_DATA(CTESTDlg)
	enum { IDD = IDD_TEST_DIALOG };
	CButton	m_Z2;
	CButton	m_Z1;
	CButton	m_Y2;
	CButton	m_Y1;
	CButton	m_M;
	CButton	m_J;
	CButton	m_E;
	CEdit	m_SerialNum;
	//}}AFX_DATA

	// ClassWizard は仮想関数のオーバーライドを生成します。
	//{{AFX_VIRTUAL(CTESTDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV のサポート
	//}}AFX_VIRTUAL

// インプリメンテーション
protected:
	HICON m_hIcon;

	// 生成されたメッセージ マップ関数
	//{{AFX_MSG(CTESTDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ は前行の直前に追加の宣言を挿入します。

#endif // !defined(AFX_TESTDLG_H__4BBC0B1E_B298_45A6_9CD8_8CC2A5916330__INCLUDED_)
