#include "stdafx.h"
#include "SDKDEMO.h"
#include "LoginDlg.h"
#include <WinSock2.h>

IMPLEMENT_DYNAMIC(CLoginDlg, CDialog)

CLoginDlg::CLoginDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLoginDlg::IDD, pParent)
	, m_username(_T(""))
	, m_password(_T(""))
	, m_port(0)
	, m_eConnectType(NET_SDK_CONNECT_TCP)
{
	m_radio_ip = true;
	m_radio_domain = false;
	m_radio_nat = false;
	m_radio_nat2 = false;
}

CLoginDlg::~CLoginDlg()
{
}

void CLoginDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Text(pDX, IDC_EDIT_USERNAME, m_username);
	DDV_MaxChars(pDX, m_username, 65);
	DDX_Text(pDX, IDC_EDIT_PASSWORD, m_password);
	DDV_MaxChars(pDX, m_password, 65);
	DDX_Text(pDX, IDC_EDIT_PORT,m_port);
	DDX_Check(pDX, IDC_RADIO_IP,m_radio_ip);
	DDX_Check(pDX, IDC_RADIO_DOMAIN,m_radio_domain);
	DDX_Check(pDX, IDC_RADIO_NAT,m_radio_nat);
	DDX_Check(pDX, IDC_RADIO_NAT2,m_radio_nat2);
}


BEGIN_MESSAGE_MAP(CLoginDlg, CDialog)
	ON_BN_CLICKED(IDOK, &CLoginDlg::OnBnClickedOk)
	ON_BN_CLICKED(IDC_RADIO_IP, &CLoginDlg::OnBnClickedRadioIp)
	ON_BN_CLICKED(IDC_RADIO_DOMAIN, &CLoginDlg::OnBnClickedRadioDomain)
	ON_BN_CLICKED(IDC_RADIO_NAT, &CLoginDlg::OnBnClickedRadioNAT)
	ON_BN_CLICKED(IDC_RADIO_NAT2, &CLoginDlg::OnBnClickedRadioNat2)
END_MESSAGE_MAP()


void CLoginDlg::OnBnClickedOk()
{
	IsDlgButtonChecked(IDC_RADIO_IP) ?
		GetDlgItemText(IDC_IPADDRESS, m_ip) : GetDlgItemText(IDC_EDIT_DOMAIN, m_ip);

	m_port = GetDlgItemInt(IDC_EDIT_PORT);
	if(IsDlgButtonChecked(IDC_RADIO_NAT) || IsDlgButtonChecked(IDC_RADIO_NAT2))
	{
		GetDlgItemText(IDC_EDIT_DOMAIN, m_ip);
		if(IsDlgButtonChecked(IDC_RADIO_NAT2))
		{
			NET_SDK_SetNat2Addr(m_ip.GetBuffer(),m_port);
		}
		GetDlgItemText(IDC_EDIT_DEVICE_SN, m_strDeviceSN);
		if (m_strDeviceSN.IsEmpty())
		{
			AfxMessageBox(_T("Device SN error!"));
			return;
		}
	}

	OnOK();
}

void CLoginDlg::CheckButton()
{
	if (m_radio_ip) {
		OnBnClickedRadioIp();
	}
	else if (m_radio_domain) {
		OnBnClickedRadioDomain();
	}
	else if (m_radio_nat) {
		OnBnClickedRadioNAT();
	}
	else if (m_radio_nat2) {
		OnBnClickedRadioNat2();
	}
}

CString CLoginDlg::getString(const char* pKeyName)
{
	char reBuf[128] = {0};
	::GetPrivateProfileString("Login",pKeyName,"",reBuf,128, m_configFile);
	return reBuf;
}

BOOL CLoginDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	InitText();

	//SetDlgItemText(IDC_IPADDRESS, m_ip);
	//SetDlgItemInt(IDC_EDIT_PORT, m_port, FALSE);

	//m_username = _T("admin");
	//m_password = _T("12345");

	m_port = ::GetPrivateProfileInt("Login_IP","port",6036, m_configFile);
	m_username = getString("username");
	m_password = getString("password");
	
	char reIpBuf[128], rePortBuf[128] = { 0 };
	::GetPrivateProfileString("Login_IP", "ip", "", reIpBuf, 128, m_configFile);
	::GetPrivateProfileString("Login_IP", "port", "6036", rePortBuf, 128, m_configFile);
	SetDlgItemText(IDC_EDIT_PORT, rePortBuf);
	SetDlgItemText(IDC_IPADDRESS, reIpBuf);
	m_ip = reIpBuf;

	GetDlgItem(IDC_EDIT_DEVICE_SN)->EnableWindow(FALSE);

	UpdateData(FALSE);
	
	CheckButton();

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CLoginDlg::InitText()
{
	CString username, password, domain, port, sn, confirm, cancel,title;
	username.LoadStringA(IDS_USERNAME);
	password.LoadStringA(IDS_PASSWORD);
	domain.LoadStringA(IDS_DOMAIN);
	port.LoadStringA(IDS_PORT);
	sn.LoadStringA(IDS_DEVICE_SN);
	confirm.LoadStringA(IDS_CONFIREM);
	cancel.LoadStringA(IDS_CANCEL);
	title.LoadStringA(IDS_LOGIN);

	SetDlgItemTextA(IDC_STATIC_USERNAME, username);
	SetDlgItemTextA(IDC_STATIC_PASSWORD, password);
	SetDlgItemTextA(IDC_RADIO_DOMAIN, domain);
	SetDlgItemTextA(IDC_STATIC_PORT, port);
	SetDlgItemTextA(IDC_STATIC_DevSN, sn);
	SetDlgItemTextA(IDOK, confirm);
	SetDlgItemTextA(IDCANCEL, cancel);
	SetWindowTextA(title);
}

void CLoginDlg::SaveConfig()
{
	::WritePrivateProfileString("Login", "username", m_username, m_configFile);
	::WritePrivateProfileString("Login", "password", m_password, m_configFile);

	if (m_radio_ip) {
		::WritePrivateProfileString("Login_IP", "ip", m_ip, m_configFile);
		char tmp[20] = { 0 };
		sprintf(tmp, "%d", m_port);
		::WritePrivateProfileString("Login_IP", "port", tmp, m_configFile);
	}
	else if (m_radio_domain) {
		::WritePrivateProfileString("Login_Domain", "domain", m_ip, m_configFile);
		char tmp[20] = { 0 };
		sprintf(tmp, "%d", m_port);
		::WritePrivateProfileString("Login_Domain", "port", tmp, m_configFile);	
	}
	else if (m_radio_nat) {
		::WritePrivateProfileString("Login_Nat", "domain", m_ip, m_configFile);
		char tmp[20] = { 0 };
		sprintf(tmp, "%d", m_port);
		::WritePrivateProfileString("Login_Nat", "port", tmp, m_configFile);
		::WritePrivateProfileString("Login_Nat", "sn", m_strDeviceSN, m_configFile);
	}
	else if (m_radio_nat2) {
		::WritePrivateProfileString("Login_Nat2", "domain", m_ip, m_configFile);
		char tmp[20] = { 0 };
		sprintf(tmp, "%d", m_port);
		::WritePrivateProfileString("Login_Nat2", "port", tmp, m_configFile);
		::WritePrivateProfileString("Login_Nat2", "sn", m_strDeviceSN, m_configFile);
	}
}

void CLoginDlg::OnBnClickedRadioIp()
{
	GetDlgItem(IDC_IPADDRESS)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_DOMAIN)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_DEVICE_SN)->EnableWindow(FALSE);
	char reIpBuf[128], rePortBuf[128] = {0};
	::GetPrivateProfileString("Login_IP", "ip", "", reIpBuf, 128, m_configFile);
	GetPrivateProfileString("Login_IP", "port", "6036", rePortBuf,128, m_configFile);
	SetDlgItemText(IDC_EDIT_PORT, rePortBuf);
	SetDlgItemText(IDC_IPADDRESS, reIpBuf);
	m_eConnectType = NET_SDK_CONNECT_TCP;
}

void CLoginDlg::OnBnClickedRadioDomain()
{
	GetDlgItem(IDC_IPADDRESS)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_DOMAIN)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_DEVICE_SN)->EnableWindow(FALSE);
	char reDomainBuf[128], rePortBuf[128] = { 0 };
	::GetPrivateProfileString("Login_Domain", "domain", "", reDomainBuf, 128, m_configFile);
	GetPrivateProfileString("Login_Domain", "port", "6036", rePortBuf, 128, m_configFile);

	SetDlgItemText(IDC_EDIT_PORT, rePortBuf);
	SetDlgItemText(IDC_EDIT_DOMAIN, reDomainBuf);

	m_eConnectType = NET_SDK_CONNECT_TCP;
}

void CLoginDlg::OnBnClickedRadioNAT()
{
	GetDlgItem(IDC_IPADDRESS)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_DOMAIN)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_DEVICE_SN)->EnableWindow(TRUE);
	char reDomainBuf[128], rePortBuf[128], reSnBuf[128] = { 0 };
	::GetPrivateProfileString("Login_Nat", "domain", "c2.autonat.com", reDomainBuf, 128, m_configFile);
	::GetPrivateProfileString("Login_Nat", "port", "40002", rePortBuf, 128, m_configFile);
	::GetPrivateProfileString("Login_Nat", "sn", "", reSnBuf, 128, m_configFile);

	SetDlgItemText(IDC_EDIT_PORT, rePortBuf);
	SetDlgItemText(IDC_EDIT_DOMAIN, reDomainBuf);
	SetDlgItemText(IDC_EDIT_DEVICE_SN, reSnBuf);
	m_eConnectType = NET_SDK_CONNECT_NAT;//NET_SDK_CONNECT_NAT,NET_SDK_CONNECT_NAT20
}


void CLoginDlg::OnBnClickedRadioNat2()
{
	GetDlgItem(IDC_IPADDRESS)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_EDIT_DOMAIN)->ShowWindow(SW_SHOW);
	GetDlgItem(IDC_EDIT_DEVICE_SN)->EnableWindow(TRUE);
	char reDomainBuf[128], rePortBuf[128],reSnBuf[128] = {0};
	::GetPrivateProfileString("Login_Nat2", "domain", "c2020.autonat.com", reDomainBuf, 128, m_configFile);
	::GetPrivateProfileString("Login_Nat2", "port", "7968", rePortBuf, 128, m_configFile);
	::GetPrivateProfileString("Login_Nat2", "sn", "", reSnBuf, 128, m_configFile);
	SetDlgItemText(IDC_EDIT_PORT, rePortBuf);
	SetDlgItemText(IDC_EDIT_DOMAIN, reDomainBuf);
	SetDlgItemText(IDC_EDIT_DEVICE_SN, reSnBuf);
	m_eConnectType = NET_SDK_CONNECT_NAT20;//NET_SDK_CONNECT_NAT,NET_SDK_CONNECT_NAT20
}
