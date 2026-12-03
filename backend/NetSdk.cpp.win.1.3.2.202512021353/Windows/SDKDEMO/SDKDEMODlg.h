#pragma once
#include "afxcmn.h"
#include "DVR_NET_SDK.h"
#include "OthersDlg.h"
#include <shared_mutex>
#include "BaseDlg.h"


#define CONFIG_FILE_NAME	_T("SDK_config.ini")

typedef struct _net_sdk_login_info
{
	char				deviceIP[32];		//device IP
	unsigned short		devicePort;			//port
	unsigned short		connectType;		//connect type (NET_SDK_CONNECT_TYPE)
	char				userName[32];		//
	char				passwd[32];
	char				deviceSN[32];		//device serial number(only for P2P mode)
	char				resv[16];			//reserve
}NET_SDK_LOGIN_INFO, *LPNET_SDK_LOGIN_INFO;

class CLiveDlg;
class CSearchDlg;
class CToolDlg;
class CConfigDlg;
class CMsgDlg;
class CBankSignedDlg;
class CFaceMatchlDlg;
class CSmartDlg;
class CFrTemperatureDlg;
class CMsgBase;
class CFaceMatchAlarmDisplayDlg;
class CNvrChannelDlg;
class CAccessControlDlg;

class CSDKDEMODlg : public CDialog
{
public:
	CSDKDEMODlg(CWnd* pParent = NULL);
	~CSDKDEMODlg();
	enum { IDD = IDD_SDKDEMO_DIALOG };

	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV 
	
	void SetDeviceInfo(CString ip, WORD port){m_IP = ip;m_port = port;}
	void ResizeDialog(CDialog* dlg);

	void SetDeviceInfo(LONG userID, NET_SDK_DEVICEINFO *pDeviceInfo)
	{
		m_userID = userID;
		m_deviceInfo = *pDeviceInfo;
	}

protected:
	BOOL m_bResizing;
	BOOL m_logStatus;
	CString m_logPath;
	HICON m_hIcon;
	CTabCtrl m_tab;
	CString m_IP;
	WORD	m_port;
	int m_initialWidth;
	int m_initialHeight;
	int m_tabInitialWidth;
	int m_tabInitialHeight;
	CTreeCtrl m_deviceTree;
	std::map<int, NET_SDK_DEVICEINFO> m_deviceMap;// Save all device information, key is user, value is device information
	
	LONG					m_userID;
	NET_SDK_DEVICEINFO		m_deviceInfo;
	CLiveDlg				*m_liveDlg;
	CSearchDlg				*m_searchDlg;
	CToolDlg				*m_toolDlg;
	CFaceMatchlDlg			*m_faceMatchDlg;
	CFrTemperatureDlg		*m_frTemperatureDlg;
	CConfigDlg				*m_configDlg;
	CMsgDlg					*m_msgDlg;
	COthersDlg			    *m_othersDlg;
	std::map<LONG, CString> m_ipMap;
	CBankSignedDlg			*m_bankSignedDlg;	//
	CSmartDlg               *m_smartDlg;
	CMsgBase				*m_CurDlg;
	CFaceMatchAlarmDisplayDlg *m_faceMatchAlarmDisplayDlg;
	CNvrChannelDlg* m_nvrChannelDlg;
	CAccessControlDlg* m_accessControlDlg;
	std::vector<int> m_tabTextcontainer;
	bool m_refreshState;
	// Generated Message Mapping Functions
	virtual BOOL OnInitDialog();
	void InitText();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedCancel();
	afx_msg void OnDestroy();
	afx_msg void OnMove(int x, int y);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnTcnSelchangeMainTab(NMHDR *pNMHDR, LRESULT *pResult);
	afx_msg LRESULT OnShowMsgDlg(WPARAM wparam, LPARAM lparam);
	static void CALLBACK excertionCallback(DWORD dwType, LONG lUserID, LONG lHandle, void *pUser);
	static BOOL CALLBACK msgCallback(LONG lCommand, LONG lUserID, char *pBuf, DWORD dwBufLen, void *pUser);
	static BOOL CALLBACK msgCallbackEx( LONG lCommand, LONG lUserID, char *pBuf, DWORD dwBufLen, void *pUser );
	static void CALLBACK SubscribCallBack(LONG lUserID, DWORD dwCommand, char *pBuf, DWORD dwBufLen, void *pUser);

	afx_msg void OnDeviceTreeRefresh();
	afx_msg void OnBnClickedButtonLogtest();
	afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpMMI);
	BOOL IsChildOf(HTREEITEM itemChild, HTREEITEM itemParent);
	afx_msg void OnDeviceTreeSelectChange(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnContextMenu(CWnd* /*pWnd*/, CPoint /*point*/);

	static DWORD WINAPI OnLoginThread(LPVOID lParam);
	afx_msg void OnBnClickedLog();
	inline void SetCurrentUser(LONG userID) noexcept {
		m_userID = userID;
	}
	void RefreshDeviceTree();
	void DeviceTreeAddDevice(unsigned long userId, NET_SDK_DEVICEINFO deviceInfo);

	void AddDevice(int userId, NET_SDK_DEVICEINFO deviceInfo, NET_SDK_CONNECT_TYPE connectType);
	GUID GetGuidFromString(const char* pGUIDStr);
	int GetCurrentUser();
	int GetCurrentChannel();
private:
	void DeviceChange(DeviceInfo info);
	void OnCustomDrawTreeCtrl(NMHDR* pNMHDR, LRESULT* pResult);
};
