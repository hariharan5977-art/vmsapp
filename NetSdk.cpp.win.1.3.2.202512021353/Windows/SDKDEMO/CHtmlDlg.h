#pragma once
#include "afxdialogex.h"
#include "SdkHtmlView.h"
#include <string>

// CHtmlDlg 对话框

class CHtmlDlg : public CDialog
{
	DECLARE_DYNAMIC(CHtmlDlg)

public:
	CHtmlDlg(CString& html, CWnd* pParent = nullptr);   // 标准构造函数
	virtual ~CHtmlDlg();
	virtual BOOL OnInitDialog();
	afx_msg void OnSize(UINT nType, int cx, int cy);

	// 对话框数据
#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_DIALOG_HTML };
#endif

private:
	SdkHtmlView m_htmlView;
	CString m_html;
	CStatic m_staticHtml;
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 支持

	DECLARE_MESSAGE_MAP()

};
