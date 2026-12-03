#pragma once



class CConnectModeDlg : public CDialog
{
	DECLARE_DYNAMIC(CConnectModeDlg)

public:
	CConnectModeDlg(CWnd* pParent = NULL);
	virtual ~CConnectModeDlg();

	enum { IDD = IDD_CONNECT_MODE };
	enum 
	{
		CONNECT_MODE_LOGIN_TO_DEVICE,
		CONNECT_MODE_REGISTER_TO_CENTER,
	};

private:
	CComboBox m_lang;
	BOOL m_Login;
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 
	virtual BOOL OnInitDialog();

	DECLARE_MESSAGE_MAP()
	afx_msg void OnBnClickedRadioLogin();
	afx_msg void OnBnClickedRadioAuto();
	void InitText();
	
public:
	UINT m_registerPort;
	int m_connectMode;
	afx_msg void OnBnClickedOk();
	afx_msg void OnCbnSelchangeComboLang();

	CString					m_username;
	CString					m_password;
	long					m_deviceid;
};
