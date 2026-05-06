#include "stdafx.h"
#include "SDKDEMO.h"
#include "ConnectModeDlg.h"


IMPLEMENT_DYNAMIC(CConnectModeDlg, CDialog)

CConnectModeDlg::CConnectModeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CConnectModeDlg::IDD, pParent)
	, m_registerPort(2009)
	, m_connectMode(0)
	, m_deviceid(1)
	, m_username("admin")
	, m_password("Aa123456!")
{
	m_Login = TRUE;
}

CConnectModeDlg::~CConnectModeDlg()
{
}

void CConnectModeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Text(pDX, IDC_EDIT_PORT, m_registerPort);
	DDV_MinMaxUInt(pDX, m_registerPort, 1, 65535);
	DDX_Radio(pDX, IDC_RADIO_LOGIN, m_connectMode);
	DDX_Control(pDX, IDC_CMB_DEVICE, m_lang);

	//
	DDX_Text(pDX, IDC_EDIT_USERNAME, m_username);
	DDX_Text(pDX, IDC_EDIT_PASSWORD, m_password);
	DDX_Text(pDX, IDC_EDIT_DeviceIDInput, m_deviceid);

}


BEGIN_MESSAGE_MAP(CConnectModeDlg, CDialog)
	ON_BN_CLICKED(IDC_RADIO_LOGIN, &CConnectModeDlg::OnBnClickedRadioLogin)
	ON_BN_CLICKED(IDC_RADIO_AUTO, &CConnectModeDlg::OnBnClickedRadioAuto)
	ON_BN_CLICKED(IDOK, &CConnectModeDlg::OnBnClickedOk)
	ON_CBN_SELCHANGE(IDC_COMBO_LANG, &CConnectModeDlg::OnCbnSelchangeComboLang)
END_MESSAGE_MAP()


BOOL CConnectModeDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	InitText();

	CRect rect,langRect,okRect,cancelRect = { 0 };

	GetWindowRect(&rect);
	m_lang.GetWindowRect(&langRect);
	ScreenToClient(&langRect);
	GetDlgItem(IDOK)->GetWindowRect(&okRect);
	ScreenToClient(&okRect);
	GetDlgItem(IDCANCEL)->GetWindowRect(&cancelRect);
	ScreenToClient(&cancelRect);
	rect.bottom -= 150;
	MoveWindow(rect);
	GetDlgItem(IDC_STC_PORT)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_PORT)->ShowWindow(SW_HIDE);

	GetDlgItem(IDC_STATIC_USERNAME)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_USERNAME)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_STATIC_PASSWORD)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_PASSWORD)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_STATIC_DeviceIDText)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_DeviceIDInput)->ShowWindow(SW_HIDE);


	m_lang.InsertString(0, "ENGLISH");
	m_lang.InsertString(1, "¼òÌåÖÐÎÄ");
	m_lang.SetWindowPos(NULL, langRect.left, langRect.top-150, langRect.Width(), langRect.Height(), SWP_NOZORDER);
	GetDlgItem(IDOK)->SetWindowPos(NULL, okRect.left, okRect.top - 150, okRect.Width(), okRect.Height(), SWP_NOZORDER);
	GetDlgItem(IDCANCEL)->SetWindowPos(NULL, cancelRect.left, cancelRect.top - 150, cancelRect.Width(), cancelRect.Height(), SWP_NOZORDER);
	const int lang = ::GetPrivateProfileInt("System", "lang", 0, "./SDK_config.ini");
	m_lang.SetCurSel(lang);


	return TRUE;  // return TRUE unless you set the focus to a control
}


void CConnectModeDlg::OnBnClickedRadioLogin()
{
	if (m_Login) {
		return;
	}
	m_Login = TRUE;
	CRect rect, langRect, okRect, cancelRect = { 0 };
	GetWindowRect(&rect);
	m_lang.GetWindowRect(&langRect);
	ScreenToClient(&langRect);
	GetDlgItem(IDOK)->GetWindowRect(&okRect);
	ScreenToClient(&okRect);
	GetDlgItem(IDCANCEL)->GetWindowRect(&cancelRect);
	ScreenToClient(&cancelRect);
	rect.bottom -= 180;
	MoveWindow(rect);
	m_lang.SetWindowPos(NULL, langRect.left, langRect.top - 180, langRect.Width(), langRect.Height(), SWP_NOZORDER);
	GetDlgItem(IDOK)->SetWindowPos(NULL, okRect.left, okRect.top - 180, okRect.Width(), okRect.Height(), SWP_NOZORDER);
	GetDlgItem(IDCANCEL)->SetWindowPos(NULL, cancelRect.left, cancelRect.top - 180, cancelRect.Width(), cancelRect.Height(), SWP_NOZORDER);
	GetDlgItem(IDC_STC_PORT)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_PORT)->ShowWindow(SW_HIDE);

	GetDlgItem(IDC_STATIC_USERNAME)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_USERNAME)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_STATIC_PASSWORD)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_PASSWORD)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_STATIC_DeviceIDText)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_DeviceIDInput)->ShowWindow(SW_HIDE);
}

void CConnectModeDlg::OnBnClickedRadioAuto()
{
	if (!m_Login) {
		return;
	}
	m_Login = FALSE;
	CRect rect,langRect, okRect, cancelRect = { 0 };
	GetWindowRect(&rect);
	m_lang.GetWindowRect(&langRect);
	ScreenToClient(&langRect);
	GetDlgItem(IDOK)->GetWindowRect(&okRect);
	ScreenToClient(&okRect);
	GetDlgItem(IDCANCEL)->GetWindowRect(&cancelRect);
	ScreenToClient(&cancelRect);
	rect.bottom += 180;

	MoveWindow(rect);
	m_lang.SetWindowPos(NULL, langRect.left, langRect.top + 180, langRect.Width(), langRect.Height(),SWP_NOZORDER);
	GetDlgItem(IDOK)->SetWindowPos(NULL, okRect.left, okRect.top + 180, okRect.Width(), okRect.Height(), SWP_NOZORDER);
	GetDlgItem(IDCANCEL)->SetWindowPos(NULL, cancelRect.left, cancelRect.top + 180, cancelRect.Width(), cancelRect.Height(), SWP_NOZORDER);

	GetDlgItem(IDC_STC_PORT)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_PORT)->ShowWindow(SW_SHOW);

	GetDlgItem(IDC_STATIC_USERNAME)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_USERNAME)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_STATIC_PASSWORD)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_PASSWORD)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_STATIC_DeviceIDText)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_DeviceIDInput)->ShowWindow(SW_SHOW);
}

void CConnectModeDlg::InitText()
{
	CString connectType,loginDevice,autoReg,confirm,cancel,port,username,password,deviceid;
	connectType.LoadStringA(IDS_CONNECT_TYPE);
	loginDevice.LoadStringA(IDS_LOGIN_DEVICE);
	autoReg.LoadStringA(IDS_REGISTER_TO_CONTROL_CENTER);
	confirm.LoadStringA(IDS_CONFIREM);
	cancel.LoadStringA(IDS_CANCEL);
	port.LoadStringA(IDS_PORT);
	username.LoadStringA(IDS_USERNAME);
	password.LoadStringA(IDS_PASSWORD);
	deviceid.LoadStringA(IDS_DEVICEID);
	
	SetDlgItemTextA(IDC_STATIC_CONNECT_TYPE, connectType);
	SetDlgItemTextA(IDC_RADIO_LOGIN, loginDevice);
	SetDlgItemTextA(IDC_RADIO_AUTO, autoReg);
	SetDlgItemTextA(IDOK, confirm);
	SetDlgItemTextA(IDCANCEL, cancel);
	SetDlgItemTextA(IDC_STC_PORT, port);
	SetDlgItemTextA(IDC_STATIC_USERNAME, username);
	SetDlgItemTextA(IDC_STATIC_PASSWORD, password);
	SetDlgItemTextA(IDC_STATIC_DeviceIDText, deviceid);
	
}


void CConnectModeDlg::OnBnClickedOk()
{
	CDialog::OnOK();
}


void CConnectModeDlg::OnCbnSelchangeComboLang()
{
	int index = m_lang.GetCurSel();
	const int originLang = ::GetPrivateProfileInt("System", "lang", 0, "./SDK_config.ini");
	if (index == originLang) {
		return;
	}
	CString msg, confirm;
	msg.LoadStringA(IDS_CHNAGE_LANG_MSG);
	confirm.LoadStringA(IDS_OK);
	const int result = MessageBox(msg, confirm, MB_YESNO | MB_ICONQUESTION);
	if (result == IDYES) {
		OnCancel();
		CString lang;
		lang.Format("%d", index);
		::WritePrivateProfileString("System", "lang", lang, "./SDK_config.ini");
		CString strAppName;
		GetModuleFileName(AfxGetInstanceHandle(), strAppName.GetBuffer(_MAX_PATH), _MAX_PATH);
		strAppName.ReleaseBuffer();
		WinExec(strAppName, SW_SHOWNORMAL);
	}
	else {
		m_lang.SetCurSel(originLang);
	}
}
