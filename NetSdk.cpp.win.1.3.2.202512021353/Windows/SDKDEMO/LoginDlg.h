#pragma once

class CLoginDlg : public CDialog
{
	DECLARE_DYNAMIC(CLoginDlg)

public:
	const char* m_configFile = "./SDK_config.ini";
	CLoginDlg(CWnd* pParent = NULL); 
	virtual ~CLoginDlg();

	enum { IDD = IDD_LOGIN_DIALOG };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 

	DECLARE_MESSAGE_MAP()
	CString					m_username;
	CString					m_password;
	CString					m_ip;
	long					m_port;
	CString					m_strDeviceSN;
	NET_SDK_CONNECT_TYPE	m_eConnectType;
	BOOL m_radio_ip;
	BOOL m_radio_domain;
	BOOL m_radio_nat;
	BOOL m_radio_nat2;
	

public:
	virtual BOOL OnInitDialog();
	void InitText();
	afx_msg void OnBnClickedRadioIp();
	afx_msg void OnBnClickedRadioDomain();
	afx_msg void OnBnClickedRadioNAT();
	afx_msg void OnBnClickedRadioNat2();
	afx_msg void OnBnClickedOk();
	void CheckButton();

	CString GetUserName(){return m_username;};
	CString GetPassword(){return m_password;};
	CString GetDeviceSN() {return m_strDeviceSN;}
	NET_SDK_CONNECT_TYPE GetConnectType() {return m_eConnectType;}

	void SetIp(CString ip){m_ip = ip;}
	void SetPort(WORD port){m_port = port;}
	WORD GetPort(){return m_port;}
	CString GetIP(){return m_ip;}

	// Configuration is saved in the ini file, which is recommended to be saved when logging in successfully
	void SaveConfig();
	CString getString(const char* pKeyName);

};

