
#pragma once
#include "afxcmn.h"


class CFormatDlg : public CDialog
{
	DECLARE_DYNAMIC(CFormatDlg)

public:
	CFormatDlg(CWnd* pParent = NULL);
	virtual ~CFormatDlg();

	enum { IDD = IDD_FORMAT_DIALOG };
	void SetFormatHandle(LONG handle){m_formatHandle = handle;}

protected:
	POINTERHANDLE			m_formatHandle;

	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 

	DECLARE_MESSAGE_MAP()
	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedCancel();
	virtual BOOL OnInitDialog();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	CProgressCtrl m_progressCtrl;
};
