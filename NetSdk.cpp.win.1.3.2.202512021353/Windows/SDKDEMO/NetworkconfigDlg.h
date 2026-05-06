#pragma once
#include "afxdialogex.h"


// NetworkconfigDlg 对话框

class NetworkconfigDlg : public CDialogEx
{
	DECLARE_DYNAMIC(NetworkconfigDlg)

public:
	NetworkconfigDlg(CWnd* pParent = nullptr);   // 标准构造函数
	virtual ~NetworkconfigDlg();

// 对话框数据
#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_DIALOG_NETWORKCONFIG };
#endif

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 支持

	DECLARE_MESSAGE_MAP()
public:
	CString m_strIP;
	CString m_strGateway;
	CString m_strMask;
	CString m_strDNS1;
	CString m_strDNS2;
};
