#pragma once
#include "afxdialogex.h"
#include "DVR_NET_SDK.h"
#include <map>
#include <string>


class UserEditDlg : public CDialog
{
	DECLARE_DYNAMIC(UserEditDlg)

public:
	UserEditDlg(CWnd* pParent = nullptr); 
	virtual ~UserEditDlg();

#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_EDIT_USER_DIALOG };
#endif

protected:
	LONG m_userID;
	CListCtrl m_userList;
	std::map<std::string, DD_USER_GROUP> m_permissionGroup;
	NET_SDK_USER_INFO m_editUserInfo;
	NET_SDK_USER_INFO m_allUserInfo[10];
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 
	virtual BOOL OnInitDialog();
	void InitText();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtnRefreshUser();
	afx_msg void OnBnClickedBtnEditUser();
	afx_msg void OnListCtrlClick(NMHDR* pNMHDR, LRESULT* pResult);
	void setUserInfo(LONG userId) {
		m_userID = userId;
	};
	afx_msg void OnBnClickedBtnDelUser();
};
