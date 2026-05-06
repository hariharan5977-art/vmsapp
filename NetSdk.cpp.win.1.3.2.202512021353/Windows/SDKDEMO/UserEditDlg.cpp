// UserEditDlg.cpp: 实现文件
//

#include "stdafx.h"
#include "afxdialogex.h"
#include "UserEditDlg.h"
#include "resource.h"
#include "strdef.h"
#include <map>
#include <string>
#include <vector>


// UserEditDlg 对话框

IMPLEMENT_DYNAMIC(UserEditDlg, CDialog)

UserEditDlg::UserEditDlg(CWnd* pParent /*=nullptr*/)
	: CDialog(IDD_EDIT_USER_DIALOG, pParent)
{

	m_permissionGroup["--"] = DD_USER_GROUP_NONE;
	m_permissionGroup["Administrator"] = DD_USER_GROUP_ADMIN;
	m_permissionGroup["Advanced"] = DD_USER_GROUP_ADVANCE;
	m_permissionGroup["Common"] = DD_USER_GROUP_NORMAL;
	m_permissionGroup["Ordinary"] = DD_USER_GROUP_NORMAL;

}

UserEditDlg::~UserEditDlg()
{
}

void UserEditDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_LIST_USER, m_userList);
}

BOOL UserEditDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	InitText();
	return 0;
}

void UserEditDlg::InitText()
{
	// 设置文本
	std::vector<std::vector<int>> uiContainer{
		{ IDS_GET_USER, IDC_BTN_REFRESH_USER },
		{ IDS_EDIT_USER,IDC_BTN_EDIT_USER },
		{ IDS_USERNAME,IDC_STATIC_USERNAME },
		{ IDS_PASSWORD,IDC_STATIC_PASSWORD },
		{ IDS_CLOSE_PERM,IDC_STATIC_CLOSE_PERM },
		{ IDS_MODIFY_PWD,IDC_STATIC_MODIFY_PWD },
		{ IDS_EMAIL,IDC_STATIC_EMAIL },
		{ IDS_PERM,IDC_STATIC_PERM },
	};

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		SetDlgItemTextA(uiContainer[i][1], text);
	}

	std::vector<std::vector<int>> uiContainer1{
		{ IDS_USERNAME, 60},
		{ IDS_PERM, 80 },
		{ IDS_EMAIL, 100 },
		{ IDS_ENABLE, 90 },
		{ IDS_CLOSE_PERM, 90 },
		{ IDS_MODIFY_PWD, 90 },
	};

	m_userList.SetExtendedStyle((m_userList.GetExtendedStyle() & (~LVS_EX_CHECKBOXES)) | LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);

	for (size_t i = 0; i < uiContainer1.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer1[i][0]);
		m_userList.InsertColumn(i, text, LVCFMT_LEFT, uiContainer1[i][1]);
	}

	CComboBox* combo = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_PERMISSION_GROUP));

	combo->AddString("--");
	combo->AddString("Administrator");
	combo->AddString("Advanced");
	combo->AddString("Common");
	combo->SetCurSel(3);
}


BEGIN_MESSAGE_MAP(UserEditDlg, CDialog)
	ON_BN_CLICKED(IDC_BTN_REFRESH_USER, &UserEditDlg::OnBnClickedBtnRefreshUser)
	ON_BN_CLICKED(IDC_BTN_EDIT_USER, &UserEditDlg::OnBnClickedBtnEditUser)
	ON_NOTIFY(NM_CLICK, IDC_LIST_USER, OnListCtrlClick)
	ON_BN_CLICKED(IDC_BTN_DEL_USER, &UserEditDlg::OnBnClickedBtnDelUser)
END_MESSAGE_MAP()


// UserEditDlg 消息处理程序


void UserEditDlg::OnBnClickedBtnRefreshUser()
{
	// TODO: 在此添加控件通知处理程序代码
	m_userList.DeleteAllItems();
	LONG userCount = 0;
	memset(m_allUserInfo, 0, sizeof(m_allUserInfo));
	BOOL ret = NET_SDK_GetDeviceUsers(m_userID, m_allUserInfo, &userCount);

	if (userCount > 0) {
		for (int i = 0; i < userCount; i++) {
			m_userList.InsertItem(i, m_allUserInfo[i].m_szUserName);
			m_userList.SetItemText(i, 1, m_allUserInfo[i].szGroup.szGroupName);
			m_userList.SetItemText(i, 2, m_allUserInfo[i].m_szEmail);
#ifdef LANG_CN
			m_userList.SetItemText(i, 3, m_allUserInfo[i].m_szEnabled?"是":"否");
			m_userList.SetItemText(i, 4, m_allUserInfo[i].m_szClosePermissionControl ? "是" : "否");
			m_userList.SetItemText(i, 5, m_allUserInfo[i].m_szAllowModifyPassword ? "是" : "否");
#else
			m_userList.SetItemText(i, 3, m_allUserInfo[i].m_szEnabled ? "Yes" : "No");
			m_userList.SetItemText(i, 4, m_allUserInfo[i].m_szClosePermissionControl ? "Yes" : "No");
			m_userList.SetItemText(i, 5, m_allUserInfo[i].m_szAllowModifyPassword ? "Yes" : "No");
#endif
		}
		
	}
	

}


void UserEditDlg::OnBnClickedBtnEditUser()
{
	CEdit* usernameEdit = (CEdit*)GetDlgItem(IDC_EDIT_USERNAME);
	CEdit* passwordEdit = (CEdit*)GetDlgItem(IDC_EDIT_PASSWORD);
	CEdit* emailEdit = (CEdit*)GetDlgItem(IDC_EDIT_EMAIL);
	CComboBox* permissionGroupBox = (CComboBox*)GetDlgItem(IDC_PERMISSION_GROUP);
	CButton* permissionControlBtn = (CButton*)GetDlgItem(IDC_CHECK_PERMISSION_CONTROL);
	CButton* modifyPasswordBtn = (CButton*)GetDlgItem(IDC_CHECK_MODIFY_PASSWORD);


	CString username, password, email;
	usernameEdit->GetWindowTextA(username);
	passwordEdit->GetWindowTextA(password);
	emailEdit->GetWindowTextA(email);

	if (username.GetLength() == 0) {
		AfxMessageBox(_T("need username!"));
		return;
	}

	//if (password.GetLength() == 0) {
	//	AfxMessageBox(_T("need password!"));
	//	return;
	//}

	int index = permissionGroupBox->GetCurSel();
	CString selectedText;
	permissionGroupBox->GetLBText(index, selectedText);
	BOOL ret = NET_SDK_UserManage(m_userID, DD_OPERATE_EDIT, m_editUserInfo.m_szUserName, m_permissionGroup[selectedText.GetBuffer()], password.GetBuffer(), email.GetBuffer(), modifyPasswordBtn->GetCheck(), username.GetBuffer(), permissionControlBtn->GetCheck());
	
	if (!ret) {
		DWORD errorCode = NET_SDK_GetLastError();
		CString msg;
		msg.Format(_T("Edit user failed! error code:%ld"), errorCode);
		AfxMessageBox(msg);
	}
	else {
		AfxMessageBox(_T("Edit user succeed!"));
	}
	

}

void UserEditDlg::OnListCtrlClick(NMHDR* pNMHDR, LRESULT* pResult) {
	int index = m_userList.GetNextItem(-1, LVNI_ALL | LVNI_SELECTED);
	if (index != -1)
	{
		m_editUserInfo = m_allUserInfo[index];
		CEdit* usernameEdit = (CEdit*)GetDlgItem(IDC_EDIT_USERNAME);
		CEdit* passwordEdit = (CEdit*)GetDlgItem(IDC_EDIT_PASSWORD);
		CEdit* emailEdit = (CEdit*)GetDlgItem(IDC_EDIT_EMAIL);
		CComboBox* permissionGroupBox = (CComboBox*)GetDlgItem(IDC_PERMISSION_GROUP);
		permissionGroupBox->SetCurSel(0);
		CButton* permissionControlBtn = (CButton*)GetDlgItem(IDC_CHECK_PERMISSION_CONTROL);
		CButton* modifyPasswordBtn = (CButton*)GetDlgItem(IDC_CHECK_MODIFY_PASSWORD);
		usernameEdit->SetWindowTextA(m_editUserInfo.m_szUserName);
		emailEdit->SetWindowTextA(m_editUserInfo.m_szEmail);
		permissionControlBtn->SetCheck(m_editUserInfo.m_szClosePermissionControl ? BST_CHECKED : BST_UNCHECKED);
		modifyPasswordBtn->SetCheck(m_editUserInfo.m_szAllowModifyPassword ? BST_CHECKED : BST_UNCHECKED);

		CString selectedText = "--";
		if (strcmp(m_editUserInfo.szGroup.szGroupName, "Ordinary") == 0 || strcmp(m_editUserInfo.szGroup.szGroupName, "ordinary") == 0) {
			selectedText = "Common";
		}else if (strcmp(m_editUserInfo.szGroup.szGroupName, "normal") == 0 || strcmp(m_editUserInfo.szGroup.szGroupName, "Normal") == 0) {
			selectedText = "Common";
		}else if (strcmp(m_editUserInfo.szGroup.szGroupName, "advanced") == 0 || strcmp(m_editUserInfo.szGroup.szGroupName, "Advanced") == 0) {
			selectedText = "Advanced";
		}
		else if (strcmp(m_editUserInfo.szGroup.szGroupName, "administrator") == 0 || strcmp(m_editUserInfo.szGroup.szGroupName, "Administrator") == 0) {
			selectedText = "Administrator";
		}
		permissionGroupBox->SelectString(-1, selectedText);
	}
}

void UserEditDlg::OnBnClickedBtnDelUser()
{
	CEdit* usernameEdit = (CEdit*)GetDlgItem(IDC_EDIT_USERNAME);
	CEdit* passwordEdit = (CEdit*)GetDlgItem(IDC_EDIT_PASSWORD);
	CEdit* emailEdit = (CEdit*)GetDlgItem(IDC_EDIT_EMAIL);
	CComboBox* permissionGroupBox = (CComboBox*)GetDlgItem(IDC_PERMISSION_GROUP);
	CButton* permissionControlBtn = (CButton*)GetDlgItem(IDC_CHECK_PERMISSION_CONTROL);
	CButton* modifyPasswordBtn = (CButton*)GetDlgItem(IDC_CHECK_MODIFY_PASSWORD);


	CString username, password, email;
	usernameEdit->GetWindowTextA(username);
	passwordEdit->GetWindowTextA(password);
	emailEdit->GetWindowTextA(email);

	if (username.GetLength() == 0) {
		AfxMessageBox(_T("need username!"));
		return;
	}

	int index = permissionGroupBox->GetCurSel();
	CString selectedText;
	permissionGroupBox->GetLBText(index, selectedText);
	BOOL ret = NET_SDK_UserManage(m_userID, DD_OPERATE_DELETE, m_editUserInfo.m_szUserName, m_permissionGroup[selectedText.GetBuffer()], password.GetBuffer(), email.GetBuffer(), modifyPasswordBtn->GetCheck(), username.GetBuffer(), permissionControlBtn->GetCheck());

	if (!ret) {
		DWORD errorCode = NET_SDK_GetLastError();
		CString msg;
		msg.Format(_T("Edit user failed! error code:%ld"), errorCode);
		AfxMessageBox(msg);
	}
	else {
		AfxMessageBox(_T("Edit user succeed!"));
	}
}
