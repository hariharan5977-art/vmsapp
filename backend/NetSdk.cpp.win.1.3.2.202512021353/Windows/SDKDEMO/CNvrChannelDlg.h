#pragma once
#include "afxdialogex.h"


class CNvrChannelDlg : public CDialog
{
	DECLARE_DYNAMIC(CNvrChannelDlg)

public:
	CNvrChannelDlg(CWnd* pParent = nullptr);
	virtual ~CNvrChannelDlg();

#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_NVR_CHL_DIALOG };
#endif

protected:
	NET_SDK_DEVICEINFO* m_deviceInfo;
	LONG m_userID;
	CListCtrl m_resultList;
	CListCtrl m_recordList;
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedRefreshButton();
	virtual BOOL OnInitDialog();
	void InitText();
	void getChannelList();
	void getRecordStatus();
	void setDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userId);
	GUID GetGuidFromString(const char* pGUIDStr);
	afx_msg void OnBnClickedRefreshRecordStatus();

	CString GetResolution(UINT32 dwResolution);
	CString GetLevel(UINT32 dwLevel);
	CString GetRecordType(UINT32 dwRecordTyep);
	void initData();
};

