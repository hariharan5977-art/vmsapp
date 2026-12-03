#include "stdafx.h"
#include "SDKDEMO.h"
#include "SDKDEMODlg.h"
#include "LoginDlg.h"
#include "LiveDlg.h"
#include "SearchDlg.h"

#include "FaceMatchDlg.h"
#include "ToolDlg.h"
#include "ConfigDlg.h"
#include "MsgDlg.h"
#include "SmartDlg.h"
#include "FrTemperatureDlg.h"
#include "FaceMatchAlarmDisplayDlg.h"
#include "CNvrChannelDlg.h"
#include "AccessControlDlg.h"
#ifdef _IPTOOL_SEARCH_AND_NOTIFY_SDK_H
#include "IPTool_SearchAndNotifySDK.h"
#endif
#ifdef _DEBUG
#define new DEBUG_NEW
#endif
#include "strdef.h"
#include <iostream>
#include <direct.h>
#include <io.h>
#include <future>
#include <thread>

UINT_PTR nTimerID = 0;

struct TreeNodeInfo {
	int userId = -1;
	int channel = -1;
};

//#define test_ipv6
#ifdef _IPTOOL_SEARCH_AND_NOTIFY_SDK_H
void WINAPI SearchCallBack(char* hwaddr, int opt, const char* szXmlData, void *pParam)
{
	TRACE("hwaddr = %s, opt = %d, szXmlData=%s \n", hwaddr, opt, szXmlData);
	return ;
}
#endif
CSDKDEMODlg::CSDKDEMODlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSDKDEMODlg::IDD, pParent)
	, m_userID(-1)
	, m_liveDlg(NULL)
	, m_bankSignedDlg(NULL)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_liveDlg = new CLiveDlg;
	m_searchDlg = new CSearchDlg;
	m_toolDlg = new CToolDlg;
	m_configDlg = new CConfigDlg;
	m_configDlg->SetMainDlg(this);
	m_msgDlg = new CMsgDlg;
	m_faceMatchDlg = new CFaceMatchlDlg;
	m_frTemperatureDlg = new CFrTemperatureDlg;
	m_smartDlg = new CSmartDlg;
	m_faceMatchAlarmDisplayDlg = new CFaceMatchAlarmDisplayDlg;
	m_othersDlg = new COthersDlg;
	m_nvrChannelDlg = new CNvrChannelDlg;
	m_accessControlDlg = new CAccessControlDlg;
	ZeroMemory(&m_deviceInfo, sizeof(NET_SDK_DEVICEINFO));
	m_logStatus = FALSE;

	m_logPath = _T("../logs");
	m_initialWidth = 0;
	m_initialHeight = 0;
	if (access(m_logPath.GetBuffer(), 0) == -1) {
		mkdir(m_logPath);
	}
	m_refreshState = true;
	m_tabTextcontainer = {
		IDS_LIVE, IDS_SEARCH_BACKUP,
			IDS_CONFIG, IDS_TOOL,
			IDS_FACE_MATCH, IDS_SMART,
			IDS_FR_TEMPERATURE_PASSLINE, IDS_EDIT_FACEMATCH_ALARM,IDS_ACCESS_CONTROL };
}

CSDKDEMODlg::~CSDKDEMODlg()
{
#ifdef _IPTOOL_SEARCH_AND_NOTIFY_SDK_H
	IPTOOL_SEARCH_AND_NOTIFY_Stop_Search();
#endif
	if (m_liveDlg)
	{
		delete m_liveDlg;
		m_liveDlg = NULL;
	}
	if (m_toolDlg)
	{
		delete m_toolDlg;
		m_toolDlg = NULL;
	}
	if (m_configDlg)
	{
		delete m_configDlg;
		m_configDlg = NULL;
	}
	if (m_searchDlg)
	{
		delete m_searchDlg;
		m_searchDlg = NULL;
	}

	if (m_msgDlg)
	{
		delete m_msgDlg;
		m_msgDlg = NULL;
	}
	if (m_faceMatchDlg)
	{
		delete m_faceMatchDlg;
		m_faceMatchDlg = NULL;
	}
	if (m_frTemperatureDlg)
	{
		delete m_frTemperatureDlg;
		m_frTemperatureDlg = NULL;
	}
	
	if(m_smartDlg)
	{
		delete m_smartDlg;
		m_smartDlg = NULL;
	}
	if(m_faceMatchAlarmDisplayDlg)
	{
		delete m_faceMatchAlarmDisplayDlg;
		m_faceMatchAlarmDisplayDlg = NULL;
	}
	if(m_othersDlg)
	{
		delete m_othersDlg;
		m_othersDlg = NULL;
	}
	if (m_nvrChannelDlg) 
	{
		delete m_nvrChannelDlg;
		m_nvrChannelDlg = NULL;
	}
	if (m_accessControlDlg)
	{
		delete m_accessControlDlg;
		m_accessControlDlg = NULL;
	}
}


void CSDKDEMODlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_MAIN_TAB, m_tab);
	DDX_Control(pDX, IDC_TREE_DEVICE, m_deviceTree);
}

void CSDKDEMODlg::ResizeDialog(CDialog* dlg)
{
	CRect dlgRect, tabRect,relTabRect;
	dlg->GetWindowRect(&dlgRect);
	m_tab.ScreenToClient(&dlgRect);

	m_tab.GetClientRect(&tabRect);
	const int tabWidth = tabRect.Width();
	const int tabHeight = tabRect.Height();
	dlg->MoveWindow(dlgRect.left, dlgRect.top, tabWidth+1, tabHeight-20);
}

BEGIN_MESSAGE_MAP(CSDKDEMODlg, CDialog)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	//}}AFX_MSG_MAP
	ON_BN_CLICKED(IDOK, &CSDKDEMODlg::OnBnClickedOk)
	ON_BN_CLICKED(IDCANCEL, &CSDKDEMODlg::OnBnClickedCancel)
	ON_WM_DESTROY()
	ON_WM_MOVE()
	ON_WM_SIZE()
	ON_COMMAND(ID_DEVICETREE_REFRESH, &CSDKDEMODlg::OnDeviceTreeRefresh)
	ON_NOTIFY(TCN_SELCHANGE, IDC_MAIN_TAB, &CSDKDEMODlg::OnTcnSelchangeMainTab)
	ON_MESSAGE(WM_SHOW_MSG_DLG, &CSDKDEMODlg::OnShowMsgDlg)
	ON_BN_CLICKED(IDC_BUTTON_LogTest, &CSDKDEMODlg::OnBnClickedButtonLogtest)
	ON_BN_CLICKED(IDC_LOG, &CSDKDEMODlg::OnBnClickedLog)
	ON_NOTIFY(TVN_SELCHANGED, IDC_TREE_DEVICE, &CSDKDEMODlg::OnDeviceTreeSelectChange)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_TREE_DEVICE, &CSDKDEMODlg::OnCustomDrawTreeCtrl)
	ON_WM_GETMINMAXINFO()
	ON_WM_CONTEXTMENU()
END_MESSAGE_MAP()


BOOL CSDKDEMODlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	InitText();
	// Sets the icon for this dialog box. When the main application window is not a dialog box, the frame will automatically
	//  do this
	SetIcon(m_hIcon, TRUE);			// Setting large icons
	SetIcon(m_hIcon, FALSE);		// Setting small icons

	CRect rect;
	GetWindowRect(&rect);
	
	m_initialWidth = rect.Width();
	m_initialHeight = rect.Height();

	//m_tab.InsertItem(9, STR_OTHERS);
	CRect tabRect;
	m_tab.GetClientRect(&tabRect);
	m_tabInitialWidth = tabRect.Width();
	m_tabInitialHeight = tabRect.Height();

	tabRect.left += 1;
	tabRect.top += 20;
	tabRect.bottom -= 0;
	tabRect.right -= 0;

	
	m_liveDlg->Create(IDD_LIVE_DIALOG, &m_tab);
	m_liveDlg->MoveWindow(&tabRect);
	
	m_searchDlg->Create(IDD_SEARCH_DIALOG, &m_tab);
	m_searchDlg->MoveWindow(&tabRect);

	m_toolDlg->Create(IDD_TOOL_DIALOG, &m_tab);
	m_toolDlg->MoveWindow(&tabRect);
	m_toolDlg->setMainDlg(this);

	m_configDlg->Create(IDD_CONFIG_DIALOG, &m_tab);
	m_configDlg->MoveWindow(&tabRect);

	m_faceMatchDlg->Create(IDD_FACE_MATCH_DIALOG, &m_tab);
	m_faceMatchDlg->MoveWindow(&tabRect);

	m_frTemperatureDlg->Create(IDD_TEMPERATURE_DIALOG, &m_tab);
	m_frTemperatureDlg->MoveWindow(&tabRect);
	
	m_smartDlg->Create(IDD_SMART_DIALOG, &m_tab);
	m_smartDlg->MoveWindow(&tabRect);

	m_faceMatchAlarmDisplayDlg->Create(IDD_FACE_MATCH_ALARM_DISPLAY_DIALOG,&m_tab);
	m_faceMatchAlarmDisplayDlg->MoveWindow(&tabRect);

	m_accessControlDlg->Create(IDD_ACCESS_CONTROL_DIALOG, &m_tab);
	m_accessControlDlg->MoveWindow(&tabRect);


	//m_othersDlg->Create(IDD_OTHERS_DIALOG, &m_tab);
	//m_othersDlg->MoveWindow(&tabRect);

	m_msgDlg->Create(IDD_MSG_DIALOG, NULL);
	m_msgDlg->ShowWindow(FALSE);

	m_deviceTree.ModifyStyle(0, TVS_HASLINES | TVS_LINESATROOT | TVS_HASBUTTONS | TVS_SHOWSELALWAYS);
	CString text;
	text.LoadStringA(IDS_DEVICE_LIST);
	m_deviceTree.InsertItem(text);
	

	m_CurDlg = NULL;
	NET_SDK_DEVICE_IP_INFO pDeviceIPInfo;
	memset(&pDeviceIPInfo, 0, sizeof(NET_SDK_DEVICE_IP_INFO));
	strcpy(pDeviceIPInfo.szMac, "58:5B:69:18:54:FB");
	strcpy(pDeviceIPInfo.szIpAddr, "10.80.1.166");		
	strcpy(pDeviceIPInfo.szMark, "255.255.255.0");		
	strcpy(pDeviceIPInfo.szGateway, "10.80.1.1");			
    strcpy(pDeviceIPInfo.szDdns1, "192.168.52.1");
    strcpy(pDeviceIPInfo.szDdns2, "8.8.8.8");
	strcpy(pDeviceIPInfo.szPassword, "666666");	
	pDeviceIPInfo.ucIPMode = 0;
	//bool bRet = NET_SDK_ModifyDeviceNetInfo(&pDeviceIPInfo);

	NET_SDK_SetSDKMessageCallBack(0, 0, excertionCallback, NULL);
#ifdef _IPTOOL_SEARCH_AND_NOTIFY_SDK_H
	IPTOOL_SEARCH_AND_NOTIFY_Start_Search(SearchCallBack, this);
#endif
	if(m_userID == -1)//Active login method, not logged in
	{
		//log in
		CLoginDlg dlg;	
		dlg.SetIp(m_IP);
		dlg.SetPort(m_port);

		while(true)
		{
			if (IDOK == dlg.DoModal())
			{
#ifdef test_ipv6
				LONG userId = NET_SDK_LoginEx("[fe80::14eb:95ff:fe40:c812]"/*dlg.GetIP().GetBuffer()*/, dlg.GetPort(), dlg.GetUserName().GetBuffer(), dlg.GetPassword().GetBuffer(), &m_deviceInfo,\
					dlg.GetConnectType(), dlg.GetDeviceSN().GetBuffer());
#else
				dlg.SaveConfig();
				LONG userId = NET_SDK_LoginEx(dlg.GetIP().GetBuffer(), dlg.GetPort(), dlg.GetUserName().GetBuffer(), dlg.GetPassword().GetBuffer(), &m_deviceInfo,\
					dlg.GetConnectType(), dlg.GetDeviceSN().GetBuffer());
#endif
				if (userId >= 0)
				{
					m_IP = dlg.GetIP().GetBuffer();
					m_userID = userId;
					unsigned int nRet = inet_addr(m_IP);
					if (nRet != INADDR_NONE) {
						m_deviceInfo.deviceIP = nRet;
					}
					AddDevice(userId, m_deviceInfo, dlg.GetConnectType());
					HTREEITEM hFirstRootItem = m_deviceTree.GetRootItem(); // Get root node

					if (hFirstRootItem != NULL)
					{
						HTREEITEM hFirstChildItem = m_deviceTree.GetChildItem(hFirstRootItem); // Get the first child of the root node
						if (hFirstChildItem != NULL)
						{
							m_deviceTree.SelectItem(hFirstChildItem); // Select the first child node
						}
					}
					break;
				}
				else
				{
					LONG error = NET_SDK_GetLastError();
					CString msg = NET_SDK_GetErrorMsg(&error);
					CString text;
					
					if (error == NET_SDK_DEVICE_OFFLINE)
					{
						text.LoadStringA(IDS_DEVICE_OFFLINE);
						AfxMessageBox("Device offline!");
					}
					else
					{
						text.LoadStringA(IDS_LOGIN_FAILED);
						AfxMessageBox(text);
					}
					
				}
			}
			else
			{
				OnCancel();
				return FALSE;
			}
		}
		m_deviceInfo.deviceIP = inet_addr(m_IP);
	}
	else	//Passive login method with active device reporting
	{
		m_deviceInfo.deviceIP = m_deviceInfo.deviceIP;
		AddDevice(m_userID, m_deviceInfo, NET_SDK_CONNECT_NAT20);
	}

	//m_deviceInfo.deviceIP = inet_addr(m_IP);
	m_liveDlg->SetDeviceInfo(&m_deviceInfo, m_userID);
	m_liveDlg->ShowWindow(SW_SHOW);
	m_searchDlg->SetDeviceInfo(&m_deviceInfo, m_userID);
	m_toolDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	m_configDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	m_faceMatchDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	m_smartDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	m_frTemperatureDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	m_faceMatchAlarmDisplayDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	m_nvrChannelDlg->setDeviceInfo(&m_deviceInfo, m_userID);

	//m_othersDlg->setDeviceInfo(&m_deviceInfo, m_userID);
	NET_SDK_CAMERA_TYPE pCameraType;
	NET_SDK_GetPTZCameraType(m_userID, &pCameraType);

	NET_SDK_DEVICE_FIRMWARE_TYPE pFirmware;
	NET_SDK_GetDeviceFirmwareType(m_userID, &pFirmware);

	//NET_SDK_SetSDKMessageCallBack(0, 0, excertionCallback, NULL);
	//NET_SDK_SetDVRMessageCallBack(msgCallback, this);
	NET_SDK_SetDVRMessageCallBackEx(msgCallbackEx, this);
	NET_SDK_SetSubscribCallBack(SubscribCallBack, this);
	// init log

	//NET_SDK_SetLogToFile(m_logStatus, m_logPath.GetBuffer());

	return TRUE;
}

void CSDKDEMODlg::InitText()
{
	std::vector<std::vector<int>> uiContainer{
		{ IDS_ADD_DEVICE, IDC_BUTTON_LogTest },
		{ IDS_OPEN_LOG, IDC_LOG },
	};

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		SetDlgItemTextA(uiContainer[i][1], text);
	}

	for (int i = 0; i < m_tabTextcontainer.size(); i++) {
		CString text;
		text.LoadStringA(m_tabTextcontainer[i]);
		m_tab.InsertItem(i, text);
	}
}

// If you add a minimize button to the dialog, you need the following code
// to draw the icon. For MFC applications using the document/view model, // this will be done automatically by the framework.
// this will be done automatically by the framework.
void CSDKDEMODlg::OnPaint()
{
	if (IsIconic())
	{
		CPaintDC dc(this); // Device context for drawing

		SendMessage(WM_ICONERASEBKGND, reinterpret_cast<WPARAM>(dc.GetSafeHdc()), 0);

		// Centering the icon in the working rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Drawing Icons
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

//When the user drags the minimized window, the system calls this function to get the cursor to display
HCURSOR CSDKDEMODlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

void CSDKDEMODlg::OnBnClickedOk()
{
	
}

void CSDKDEMODlg::OnBnClickedCancel()
{
	//OnCancel();
	CString msg;
	msg.LoadStringA(IDS_EXIT_MSG);
	if (IDYES == AfxMessageBox(msg, MB_YESNO))
	{
		for (std::map<int, NET_SDK_DEVICEINFO>::iterator it = m_deviceMap.begin(); it != m_deviceMap.end(); ++it) {
			NET_SDK_Logout(it->first);
		}
		m_refreshState = false;
		NET_SDK_Cleanup();
		OnCancel();
	}
}


void CSDKDEMODlg::OnDestroy()
{
	CDialog::OnDestroy();
}

void CSDKDEMODlg::OnMove(int x, int y)
{
	CDialog::OnMove(x, y);
	
	if (!IsWindow(m_tab.GetSafeHwnd()))
	{
		return ;
	}
	if (m_tab.GetCurSel() == 0)
	{
		m_liveDlg->OnMove(x, y);
	}
}

void CSDKDEMODlg::OnSize(UINT nType, int cx, int cy)
{
	CDialog::OnSize(nType, cx, cy);
	if (m_tab.GetSafeHwnd() != NULL) {
		const int sel = m_tab.GetCurSel();
		if (m_liveDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_liveDlg);
		}
		if (m_searchDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_searchDlg);
		}
		if (m_configDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_configDlg);
		}
		if (m_toolDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_toolDlg);
		}
		if (m_faceMatchDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_faceMatchDlg);
		}

		if (m_smartDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_smartDlg);
		}

		if (m_frTemperatureDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_frTemperatureDlg);
		}

		if (m_faceMatchAlarmDisplayDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_faceMatchAlarmDisplayDlg);
		}
		if (m_accessControlDlg->GetSafeHwnd() != NULL) {
			ResizeDialog(m_accessControlDlg);
		}

	}
}

void CSDKDEMODlg::OnTcnSelchangeMainTab(NMHDR *pNMHDR, LRESULT *pResult)
{
	m_CurDlg = NULL;
	const int sel = m_tab.GetCurSel();
	if (m_liveDlg->IsWindowVisible())
	{
		m_liveDlg->ShowWindow(SW_HIDE);
	}
	
	if (m_searchDlg->IsWindowVisible())
	{
		m_searchDlg->ShowWindow(SW_HIDE);
	}

	if (m_toolDlg->IsWindowVisible())
	{
		m_toolDlg->ShowWindow(SW_HIDE);
	}
	
	if (m_configDlg->IsWindowVisible())
	{
		m_configDlg->ShowWindow(SW_HIDE);
	}

	if (m_faceMatchDlg->IsWindowVisible())
	{
		m_faceMatchDlg->ShowWindow(SW_HIDE);
	}
	if(m_smartDlg->IsWindowVisible())
	{
		m_smartDlg->ShowWindow(SW_HIDE);
	}
	if(m_frTemperatureDlg->IsWindowVisible())
	{
		m_frTemperatureDlg->ShowWindow(SW_HIDE);
	}
	if(m_faceMatchAlarmDisplayDlg->IsWindowVisible())
	{
		m_faceMatchAlarmDisplayDlg->ShowWindow(SW_HIDE);
	}

	if (m_accessControlDlg->IsWindowVisible())
	{
		m_accessControlDlg->ShowWindow(SW_HIDE);
	}

	if (m_nvrChannelDlg&& m_tab.GetItemCount()> m_tabTextcontainer.size())
	{	
		if (m_nvrChannelDlg->IsWindowVisible()) {
			m_nvrChannelDlg->ShowWindow(SW_HIDE);
		}
	}
	/*if (m_othersDlg->IsWindowVisible())
	{
		m_othersDlg->ShowWindow(SW_HIDE);
	}*/
	switch (sel)
	{
	case 0:
		{
			m_liveDlg->ShowWindow(SW_SHOW);
			break;
		}
	case 1:
		{
			m_searchDlg->ShowWindow(SW_SHOW);
			break;
		}
	case 2:
		{
			m_configDlg->ShowWindow(SW_SHOW);
			break;
		}
	case 3:
		{
			m_toolDlg->ShowWindow(SW_SHOW);
			break;
		}
	case 4:
		{
			if(m_faceMatchDlg->IsSupportFace())
			{
				m_faceMatchDlg->ShowWindow(SW_SHOW);
			}			
			break;
		}
	case 5:
		{
			if(m_smartDlg->IsSupportFace())
			{
				m_smartDlg->ShowWindow(SW_SHOW);
			}
			break;			
		}
	case 6:
		{
			m_frTemperatureDlg->ShowWindow(SW_SHOW);
			m_CurDlg = (CMsgBase*)m_frTemperatureDlg;
			break;			
		}
	case 7:
		{
			if(m_faceMatchAlarmDisplayDlg->IsSupportFace())
			{
				m_faceMatchAlarmDisplayDlg->ShowWindow(SW_SHOW);
				m_CurDlg = (CMsgBase*)m_faceMatchAlarmDisplayDlg;
				// Get the currently selected tree node

				DeviceInfo info;
				info.userId = m_userID;
				info.channel = -1;
				info.deviceInfo = &m_deviceMap[m_userID];

				m_faceMatchAlarmDisplayDlg->RefreshUi(&info);
			}			
			break;		
		}
	case 8:
	{
		m_accessControlDlg->ShowWindow(SW_SHOW);
		break;
	}
	case 9:
		{
			m_nvrChannelDlg->ShowWindow(SW_SHOW);
			break;			
		}
	case 10:
	{
		/*m_othersDlg->ShowWindow(SW_SHOW);
		m_CurDlg = (CMsgBase*)m_othersDlg;
		break;	*/
	}

	default:break;
	}
	*pResult = 0;
}

void CALLBACK CSDKDEMODlg::excertionCallback( DWORD dwType, LONG lUserID, LONG lHandle, void *pUser )
{
	/*CString temp;
	temp.Format(_T("type:%d, userID:%d, handle:%d"), dwType, lUserID, lHandle);
	AfxMessageBox(temp);*/
	if (NETWORK_DISCONNECT == dwType)
	{
		CString temp;
		temp.Format(_T("\r\ntype:%d, userID:%d, handle:%d---NETWORK_DISCONNECT\r\n"), dwType, lUserID, lHandle);
		::OutputDebugString(temp);
	}
	else if (NETWORK_RECONNECT == dwType)
	{
		CString temp;
		temp.Format(_T("\r\ntype:%d, userID:%d, handle:%d---NETWORK_RECONNECT\r\n"), dwType, lUserID, lHandle);
		::OutputDebugString(temp);
	}
	else if (NETWORK_CH_DISCONNECT == dwType)
	{
		CString temp;
		temp.Format(_T("\r\ntype:%d, userID:%d, channel:%d---NETWORK_CH_DISCONNECT\r\n"), dwType, lUserID, lHandle);
		::OutputDebugString(temp);
	}
	else if (NETWORK_CH_RECONNECT == dwType)
	{
		CString temp;
		temp.Format(_T("\r\ntype:%d, userID:%d, channel :%d---NETWORK_CH_RECONNECT\r\n"), dwType, lUserID, lHandle);
		::OutputDebugString(temp);
	}
}

BOOL CALLBACK CSDKDEMODlg::msgCallback( LONG lCommand, LONG lUserID, char *pBuf, DWORD dwBufLen, void *pUser )
{
	CSDKDEMODlg *pThis = (CSDKDEMODlg *)pUser;
	if (lCommand == NET_SDK_ALARM)
	{
		int num = dwBufLen / sizeof(NET_SDK_ALARMINFO);
		NET_SDK_ALARMINFO *ai = reinterpret_cast<NET_SDK_ALARMINFO *>(pBuf);

		for (int i = 0; i < num; i++)
		{
			CString temp;
			CString ttemp;
			CString ttype,channlStr,diskNo;
			channlStr = "Channel";
			diskNo.LoadStringA(IDS_DISK_NO);
			switch(ai[i].dwAlarmType)
			{
			case NET_SDK_N9000_ALARM_TYPE_MOTION:
				ttype.LoadStringA(IDS_MOTION);
				ttemp.Format("%s:%d", channlStr, ai[i].dwChannel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_SENSOR:
				ttype.LoadStringA(IDS_SENSOR);
				ttemp.Format(STR_SENSOR_D, ai[i].dwSensorIn, ai[i].dwChannel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_VLOSS:
				ttype.LoadStringA(IDS_VIDEO_LOSS);
				ttemp.Format("%s:%d",channlStr, ai[i].dwChannel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_SIGNAL_SHELTER:
				ttype.LoadStringA(IDS_SHELTER);
				ttemp.Format("%s:%d",channlStr, ai[i].dwChannel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DISK_FULL:
				ttype.LoadStringA(IDS_DISK_FULL);
				ttemp.Format("%s:%d",diskNo, ai[i].dwDisk);
				break;
				/*case NET_SDK_ALARM_TYPE_DISK_UNFORMATTED:
				ttype = STR_DISK_UNFORMAT;
				ttemp.Format(STR_DISK_NO_D, ai[i].dwDisk);
				break;
				case NET_SDK_ALARM_TYPE_DISK_WRITE_FAIL:
				ttype = STR_DISK_READ_WRITE_ERROR;
				ttemp.Format(STR_DISK_NO_D, ai[i].dwDisk);
				break;*/
			}
			temp.Format(STR_MSG_FORMAT, pThis->m_ipMap[lUserID], ttype, ttemp);
			pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
			temp.ReleaseBuffer();
		}
	}
	else if (lCommand == NET_SDK_RECORD)
	{
		int num = dwBufLen / sizeof(NET_SDK_RECORD_STATUS);
		NET_SDK_RECORD_STATUS *rs = reinterpret_cast<NET_SDK_RECORD_STATUS *>(pBuf);
		
		for (int i = 0; i < num; i++)
		{
			CString temp;
#if 0
			CString ttype;
			switch(rs[i].dwRecordType)
			{
			case DD_RECORD_TYPE_MANUAL:
				ttype.LoadStringA(IDS_MANUAL_RECORD);
				break;
			case DD_RECORD_TYPE_SCHEDULE:
				ttype.LoadStringA(IDS_SCHEDULE_RECORD);
				break;
			case DD_RECORD_TYPE_MOTION:
				ttype.LoadStringA(IDS_MOTION_RECORD);
				break;
			case DD_RECORD_TYPE_SENSOR:
				ttype.LoadStringA(IDS_SENSOR_RECORD);
				break;
			case DD_RECORD_TYPE_BEHAVIOR:
				ttype.LoadStringA(IDS_BEHIVOR_RECORD);
				break;
			case DD_RECORD_TYPE_NONE:
				ttype.LoadStringA(IDS_NONE_RECORD);
				break;
			}
			temp.Format(STR_RECORD_MSG_FORMAT, pThis->m_ipMap[lUserID], rs->dwChannel, ttype);
#endif
			CString ttype = "";
			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_MANUAL))
			{
				if (ttype.IsEmpty())
				{
					ttype.LoadStringA(IDS_MANUAL_RECORD);
				}
				else
				{
					CString manText;
					manText.LoadStringA(IDS_MANUAL_RECORD);
					ttype += "|";
					ttype += manText;
				}
			}
			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_SCHEDULE))
			{
				if (ttype.IsEmpty())
				{
					ttype.LoadStringA(IDS_SCHEDULE_RECORD);
				}
				else
				{
					CString scheText;
					scheText.LoadStringA(IDS_SCHEDULE_RECORD);
					ttype += "|";
					ttype += scheText;
				}
			}
			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_MOTION))
			{
				if (ttype.IsEmpty())
				{
					ttype.LoadStringA(IDS_MOTION_RECORD);
				}
				else
				{
					CString moText;
					moText.LoadStringA(IDS_MOTION_RECORD);
					ttype += "|";
					ttype += moText;
				}
			}
			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_SENSOR))
			{
				if (ttype.IsEmpty())
				{
					ttype.LoadStringA(IDS_SENSOR_RECORD);
				}
				else
				{
					ttype += "|";
					ttype += STR_SENSOR_RECORD;
				}
			}
			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_GSENSOR))
			{
				if (ttype.IsEmpty())
				{
					ttype.LoadStringA(IDS_BEHIVOR_RECORD);
				}
				else
				{
					CString beText;
					beText.LoadStringA(IDS_BEHIVOR_RECORD);
					ttype += "|";
					ttype += beText;
				}
			}
			if (rs[i].dwRecordType == DD_RECORD_TYPE_NONE)
			{
				ttype.LoadStringA(IDS_NONE_RECORD);
			}
			/*temp.Format(STR_RECORD_MSG_FORMAT, pThis->m_ipMap[lUserID], rs[i].dwChannel, ttype);
			
			pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
			temp.ReleaseBuffer();*/
		}
	}
	else if (lCommand == NET_SDK_IVM_RULE)
	{

		DWORD curLen = 0; ;
		while(curLen < dwBufLen)
		{
			CString temp;
			CString ttemp;
			CString ttype;

			char *tmpBuf = pBuf+curLen;
			NET_SDK_IVM_RULE_STATUS *pIVMRuleStatus = (NET_SDK_IVM_RULE_STATUS *)tmpBuf;
			curLen += sizeof(NET_SDK_IVM_RULE_STATUS);
			switch (pIVMRuleStatus->dwIVMType)
			{
				case NET_SDK_IVM_RULE_TYPE_VFD:
				case NET_SDK_IVM_RULE_TYPE_AVD_SCENE:
				case NET_SDK_IVM_RULE_TYPE_AVD_CLARITY:
				case NET_SDK_IVM_RULE_TYPE_AVD_COLOR:
					{
						if(pIVMRuleStatus->dwIVMSize != sizeof(NET_SDK_IVM_STATUS_INFO))//lib与头文件不匹配才会如此
						{
							ASSERT(FALSE);
							break;
						}

						if((curLen+pIVMRuleStatus->dwIVMSize)>dwBufLen)
						{
							ASSERT(FALSE);
							break;
						}
						tmpBuf = pBuf+curLen;
						NET_SDK_IVM_STATUS_INFO *pVFDStatus = (NET_SDK_IVM_STATUS_INFO*)tmpBuf;
						if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_VFD)
							ttype = "NET_SDK_IVM_RULE_TYPE_VFD";
						else if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_AVD_SCENE)
							ttype = "NET_SDK_IVM_RULE_TYPE_AVD_SCENE";
						else if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_AVD_CLARITY)
							ttype = "NET_SDK_IVM_RULE_TYPE_AVD_CLARITY";
						else if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_AVD_COLOR)
							ttype = "NET_SDK_IVM_RULE_TYPE_AVD_COLOR";
						ttemp.Format("Channel:%d",pVFDStatus->dwChannel);
						curLen += sizeof(NET_SDK_IVM_STATUS_INFO);
						
						
					}
					break;
				default:
					TRACE("NET_SDK_IVM_RULE dwIVMType= %d, dwIVMSize=%d \n", pIVMRuleStatus->dwIVMType, pIVMRuleStatus->dwIVMSize);
					break;
			}

			temp.Format(STR_MSG_FORMAT, pThis->m_ipMap[lUserID], ttype, ttemp);
			pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
			temp.ReleaseBuffer();
		}
	}
	else
	{
		ASSERT(FALSE);
	}
	return 0;
}
BOOL CALLBACK CSDKDEMODlg::msgCallbackEx( LONG lCommand, LONG lUserID, char *pBuf, DWORD dwBufLen, void *pUser )
{
	CSDKDEMODlg* pThis = (CSDKDEMODlg*)pUser;
	NET_SDK_DEVICEINFO deviceInfo = pThis->m_deviceMap[lUserID];
	struct in_addr ipAddressStruct;
	ipAddressStruct.s_addr = deviceInfo.deviceIP;
	char ipAddressStr[INET_ADDRSTRLEN];
	const char* ip = inet_ntoa(ipAddressStruct);

	if (lCommand == NET_SDK_ALARM)
	{
		int num = dwBufLen / sizeof(NET_SDK_ALARMINFO_EX);
		NET_SDK_ALARMINFO_EX *ai = reinterpret_cast<NET_SDK_ALARMINFO_EX *>(pBuf);

		for (int i = 0; i < num; i++)
		{
			CString ttemp;
			CString ttype;
			CString ttime,diskNo;
			CString channelStr =  "Channel";
			diskNo.LoadStringA(IDS_DISK_NO);
			ttime = ai[i].alarmTime;
			int channel = -1;
			channel = ai[i].dwChannel;
			if (deviceInfo.deviceType != NET_SDK_IPCAMERA) {
				channel += 1;
			}
			channel = channel > 256 ? -1 : channel;
			std::string status = "Unknown";
			switch(ai[i].dwAlarmType)
			{
			case NET_SDK_N9000_ALARM_TYPE_MOTION:
				ttype = "ALARM_MOTION";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_SENSOR:
				ttype = "ALARM_SENSOR";
				ttemp.Format(STR_SENSOR_E, ai[i].dwSensorIn, channel, ai[i].sensorName);
				break;
			case NET_SDK_N9000_ALARM_TYPE_VLOSS:
				ttype = "ALARM_VLOSS";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_SIGNAL_SHELTER:
				ttype = "ALARM_SIGNAL_SHELTER";
				ttemp.Format("%s:%d",channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DISK_FULL:
				ttype = "ALARM_DISK_FULL";
				ttemp.Format("%s:%d",diskNo, ai[i].dwDisk);
				break;
			case NET_SDK_N9000_ALARM_TYPE_ALARM_OUT:
				ttype = "ALARM_ALARM_OUT";
				ttemp.Format("index:%d", channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AOIENTRY:
				ttype = "ALARM_AOIENTRY";
				ttemp.Format("%s:%d",channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AOILEAVE:
				ttype = "ALARM_AOILEAVE";
				ttemp.Format("%s:%d",channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_NO_DISK:
				ttype = "ALARM_NO_DISK";
				ttemp.Format("%s:%d",diskNo, ai[i].dwDisk);
				break;
			case NET_SDK_N9000_ALARM_TYPE_HDD_PULL_OUT:
				ttype = "ALARM_HDD_PULL_OUT";
				ttemp.Format("%s:%d",diskNo, ai[i].dwDisk);
				break;
			//front offline
			case NET_SDK_N9000_ALARM_TYPE_FRONT_OFFLINE:
				ttype = "ALARM_FRONT_OFFLINE";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			//pea perimeter:
			case NET_SDK_N9000_ALARM_TYPE_PEA_PERIMETER:
				ttype = "ALARM_PEA_PERIMETER";
				ttemp.Format("%s:%d",channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_PEA_TRIPWIRE:
				ttype = "ALARM_PEA_TRIPWIRE";
				ttemp.Format("%s:%d",channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_OSC:
				ttype = "ALARM_OSC";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AVD:
				ttype = "ALARM_AVD";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AVD_SCENE:
				ttype = "ALARM_AVD_SCENE";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AVD_CLARITY:
				ttype = "ALARM_AVD_CLARITY";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AVD_COLOR:
				ttype = "ALARM_AVD_COLOR";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_IP_CONFLICT:
				ttype = "ALARM_IP_CONFLICT";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DISK_IO_ERROR:
				ttype = "ALARM_DISK_IO_ERROR";
				break;
			case NET_SDK_N9000_ALARM_TYPE_NET_DISCONNECT:
				ttype = "ALARM_NET_DISCONNECT";
				break;
			case NET_SDK_N9000_ALARM_TYPE_DOOR_BELL:
				ttype = "Door Bell";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_TEMPERATURE_ALARM:
				ttype = "Temperature Alarm";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_FIREPOINT:
				ttype = "Firepoint Alarm";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_ARM:
				ttype = "Enable Alarm";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DISARM:
				ttype = "Disable Alarm";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_ASD:
				ttype = "Audio Exception";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_PVD:
				ttype = "Inllegal Parking";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_LOITER:
				ttype = "Loitering";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_VEHICE:
				ttype = "Vehice Detect";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_VFD:
				ttype = "Face Detect";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_FACE_MATCH:
				ttype = "Face Match For NVR";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_FACE_MATCH_FOR_IPC:
				ttype = "Face Match For IPC";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_BINOCULARCOUNT_OVERMAN:
				ttype = "Binocular Count Over Man";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_BINOCULARCOUNT_REVERSE:
				ttype = "Binocular Count Reverse";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_FRONT_ONLINE:
				ttype = "FRONT_ONLINE";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_VLOSS_OFF:
				ttype = "VLOSS_OFF";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_AVD_OFF:
				ttype = "AVD_OFF";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DISK_IO_ERROR_OFF:
				ttype = "DISK_IO_ERROR_OFF";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DISK_FULL_OFF:
				ttype = "DISK_FULL_OFF";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_NO_DISK_OFF:
				ttype = "NO_DISK_OFF";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_TAMPER:
				ttype = "Tamper Alarm";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_UNLOCKING_EVENT:
				ttype = "Door Lock Open";
				ttemp.Format("Lock %d", channel);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DOORCONTACT_ALARM:
				ttype = "Door Contact ALarm";
				ttemp.Format("Door Contact %d,Status: %u", channel, ai[i].status);
				break;
			case NET_SDK_N9000_ALARM_TYPE_DOORCONTACT_STATUS:
				ttype = "Door Contact Status";
				
				if(ai[i].status == 1)
				{
					status = "Open";
				}
				else if (ai[i].status == 2) {
					status = "Close";
				}
				ttemp.Format("Door Contact %d,Status: %s", channel, status.c_str());
				break;
			case NET_SDK_N9000_ALARM_TYPE_DOORLOCK_STATUS:
				ttype = "Door Lock Status";
				if (ai[i].status == 0)
				{
					status = "Auto";
				}
				else if (ai[i].status == 1) {
					status = "NO";
				}
				else if (ai[i].status == 2) {
					status = "NC";
				}
				ttemp.Format("Lock %d,Status: %s", channel, status.c_str());
				break;
			default:
				ttype = "Unknown alarm";
				ttemp.Format("%s:%d", channelStr, channel);
				break;
			}
			CString temp;
			temp.Format("%s device alarm message|IP:%s|Type:%s|%s", ttime, ip, ttype, ttemp);
			pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
			temp.ReleaseBuffer();
		}
	}
//	else if (lCommand == NET_SDK_RECORD)
//	{
//		int num = dwBufLen / sizeof(NET_SDK_RECORD_STATUS_EX);
//		NET_SDK_RECORD_STATUS_EX *rs = reinterpret_cast<NET_SDK_RECORD_STATUS_EX *>(pBuf);
//
//		for (int i = 0; i < num; i++)
//		{
//			CString temp;
//#if 0
//			CString ttype;
//			switch(rs[i].dwRecordType)
//			{
//			case DD_RECORD_TYPE_MANUAL:
//				ttype = STR_MANUAL_RECORD;
//				break;
//			case DD_RECORD_TYPE_SCHEDULE:
//				ttype = STR_SCHEDULE_RECORD;
//				break;
//			case DD_RECORD_TYPE_MOTION:
//				ttype = STR_MOTION_RECORD;
//				break;
//			case DD_RECORD_TYPE_SENSOR:
//				ttype = STR_SENSOR_RECORD;
//				break;
//			case DD_RECORD_TYPE_BEHAVIOR:
//				ttype = STR_BEHIVOR_RECORD;
//				break;
//			case DD_RECORD_TYPE_NONE:
//				ttype = STR_NONE_RECORD;
//				break;
//			}
//			temp.Format(STR_RECORD_MSG_FORMAT, pThis->m_ipMap[lUserID], rs->dwChannel, ttype);
//#endif
//			CString ttype = "";
//			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_MANUAL))
//			{
//				if (ttype.IsEmpty())
//				{
//					ttype = STR_MANUAL_RECORD;
//				}
//				else
//				{
//					ttype += "|";
//					ttype += STR_MANUAL_RECORD;
//				}
//			}
//			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_SCHEDULE))
//			{
//				if (ttype.IsEmpty())
//				{
//					ttype = STR_SCHEDULE_RECORD;
//				}
//				else
//				{
//					ttype += "|";
//					ttype += STR_SCHEDULE_RECORD;
//				}
//			}
//			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_MOTION))
//			{
//				if (ttype.IsEmpty())
//				{
//					ttype = STR_MOTION_RECORD;
//				}
//				else
//				{
//					ttype += "|";
//					ttype += STR_MOTION_RECORD;
//				}
//			}
//			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_SENSOR))
//			{
//				if (ttype.IsEmpty())
//				{
//					ttype = STR_SENSOR_RECORD;
//				}
//				else
//				{
//					ttype += "|";
//					ttype += STR_SENSOR_RECORD;
//				}
//			}
//			if (0 != (rs[i].dwRecordType & DD_RECORD_TYPE_BEHAVIOR))
//			{
//				if (ttype.IsEmpty())
//				{
//					ttype = STR_BEHIVOR_RECORD;
//				}
//				else
//				{
//					ttype += "|";
//					ttype += STR_BEHIVOR_RECORD;
//				}
//			}
//			if (rs[i].dwRecordType == DD_RECORD_TYPE_NONE)
//			{
//				ttype = STR_NONE_RECORD;
//			}
//
//			CString tStatus = "";
//			if(rs[i].dwRecordStatus == DD_RECORD_STATUS_OFF)
//				tStatus = "record stoped";
//			else if(rs[i].dwRecordStatus == DD_RECORD_STATUS_ON)
//				tStatus = "recording";
//			else if(rs[i].dwRecordStatus == DD_RECORD_STATUS_ABNORMAL)
//				tStatus = "record abnormal";
//
//			temp.Format("device record message|ip:%s|channel:%d|type:%s|status:%s", pThis->m_ipMap[lUserID], rs[i].dwChannel, ttype, tStatus);
//			//temp.Format(STR_RECORD_MSG_FORMAT, pThis->m_ipMap[lUserID], rs[i].dwChannel, ttype);
//			pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
//			temp.ReleaseBuffer();
//		}
//	}
//	else if (lCommand == NET_SDK_IVM_RULE)
//	{
//
//		DWORD curLen = 0; ;
//		while(curLen < dwBufLen)
//		{
//			CString temp;
//			CString ttemp;
//			CString ttype;
//
//			char *tmpBuf = pBuf+curLen;
//			NET_SDK_IVM_RULE_STATUS *pIVMRuleStatus = (NET_SDK_IVM_RULE_STATUS *)tmpBuf;
//			curLen += sizeof(NET_SDK_IVM_RULE_STATUS);
//			switch (pIVMRuleStatus->dwIVMType)
//			{
//			case NET_SDK_IVM_RULE_TYPE_VFD:
//			case NET_SDK_IVM_RULE_TYPE_AVD_SCENE:
//			case NET_SDK_IVM_RULE_TYPE_AVD_CLARITY:
//			case NET_SDK_IVM_RULE_TYPE_AVD_COLOR:
//				{
//					if(pIVMRuleStatus->dwIVMSize != sizeof(NET_SDK_IVM_STATUS_INFO))//lib与头文件不匹配才会如此
//					{
//						ASSERT(FALSE);
//						break;
//					}
//
//					if((curLen+pIVMRuleStatus->dwIVMSize)>dwBufLen)
//					{
//						ASSERT(FALSE);
//						break;
//					}
//					tmpBuf = pBuf+curLen;
//					NET_SDK_IVM_STATUS_INFO *pVFDStatus = (NET_SDK_IVM_STATUS_INFO*)tmpBuf;
//					if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_VFD)
//						ttype = "NET_SDK_IVM_RULE_TYPE_VFD";
//					else if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_AVD_SCENE)
//						ttype = "NET_SDK_IVM_RULE_TYPE_AVD_SCENE";
//					else if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_AVD_CLARITY)
//						ttype = "NET_SDK_IVM_RULE_TYPE_AVD_CLARITY";
//					else if(pIVMRuleStatus->dwIVMType == NET_SDK_IVM_RULE_TYPE_AVD_COLOR)
//						ttype = "NET_SDK_IVM_RULE_TYPE_AVD_COLOR";
//					ttemp.Format(STR_CHANNEL_D, pVFDStatus->dwChannel);
//
//					curLen += sizeof(NET_SDK_IVM_STATUS_INFO);
//
//
//				}
//				break;
//			default:
//				TRACE("NET_SDK_IVM_RULE dwIVMType= %d, dwIVMSize=%d \n", pIVMRuleStatus->dwIVMType, pIVMRuleStatus->dwIVMSize);
//				break;
//			}
//
//			temp.Format(STR_MSG_FORMAT, pThis->m_ipMap[lUserID], ttype, ttemp);
//			pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
//			temp.ReleaseBuffer();
//		}
//	}
//	else
//	{
//		ASSERT(FALSE);
//	}
	return 0;
}

void CALLBACK CSDKDEMODlg::SubscribCallBack(LONG lUserID, DWORD dwCommand, char *pBuf, DWORD dwBufLen, void *pUser)
{
	
	CSDKDEMODlg *pThis = (CSDKDEMODlg *)pUser;
	NET_SDK_DEVICEINFO deviceInfo = pThis->m_deviceMap[lUserID];
	struct in_addr ipAddressStruct;
	ipAddressStruct.s_addr = deviceInfo.deviceIP;
	char ipAddressStr[INET_ADDRSTRLEN];
	const char* ip = inet_ntoa(ipAddressStruct);
	char deviceName[512] = { 0 };
	UTF8ToGB(deviceName, sizeof(deviceName), deviceInfo.deviceName, DD_MAX_CAMERA_NAME_LEN);

	/*deviceInfo.deviceIP*/
	switch(dwCommand)
	{
		//IVE_VFD_RESULT_HEAD_T+[IVE_VFD_RESULT_DATA_INFO_T+source data]+[IVE_VFD_RESULT_FACE_DATA_INFO_T+Face data + face eigenvalues]+...+[IVE_VFD_RESULT_FACE_DATA_INFO_T+Face data + face eigenvalues]
	case  NET_SDK_SMART_EVENT_TYPE_VFD:
		{
			TRACE("%s:NET_DVR_SMART_VFD dwBufLen=%d\n",ip, dwBufLen);
			if (dwBufLen < sizeof(NET_DVR_IVE_VFD_RESULT_HEAD_T))
			{
				break;
			}
			if(pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg( lUserID, dwCommand, pBuf, dwBufLen);
			}

			char* tmp = pBuf;
			 //parsing head
			NET_DVR_IVE_VFD_RESULT_HEAD_T* head = (NET_DVR_IVE_VFD_RESULT_HEAD_T*)tmp;
			tmp += sizeof(NET_DVR_IVE_VFD_RESULT_HEAD_T);
			 //Parsing Raw Data
			NET_DVR_IVE_VFD_RESULT_DATA_INFO_T* src = (NET_DVR_IVE_VFD_RESULT_DATA_INFO_T*)tmp;     
			tmp += sizeof(NET_DVR_IVE_VFD_RESULT_DATA_INFO_T);
			if(src->dataLen > 0)
			{
				TRACE("src->dataLen=%d, src->width=%d, src->height=%d \n", src->dataLen, src->width, src->height);
				//source data
				/*char* img = new char[src->dataLen];
				memcpy(img, tmp, src->dataLen);
				delete img;*/
				tmp += src->dataLen;
			}

			for(int i=0; i<head->faceCnt; i++)
			{
				NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T* face = (NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T*)tmp;
				tmp += sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T);  

				 //face Image
				if(face->stFaceImgData.dataLen > 0)
				{
					char* faceImg = new char[face->stFaceImgData.dataLen];
					memcpy(faceImg, tmp, face->stFaceImgData.dataLen);

				
					FILE *backfp = fopen("./FaceImg.jpg", "wb");
					if(backfp)
					{
						int fret = fwrite(faceImg, face->stFaceImgData.dataLen, 1, backfp );
						fclose(backfp);
					}

					delete[] faceImg;
					tmp+= face->stFaceImgData.dataLen;		
				}

				 //feature
				if(face->featureSize > 0)
				{
					char* feature = new char[face->featureSize];
					memcpy(feature, tmp, face->featureSize);

					FILE *backfp = fopen("./feature.jpg", "wb");
					if(backfp)
					{
						int fret = fwrite(feature, face->featureSize, 1, backfp );
						fclose(backfp);
					}
					delete[] feature;
					tmp += face->featureSize;
				}
			}
		}
		break;
	case NET_SDK_SMART_EVENT_TYPE_AVD:
		{
			if(dwBufLen !=sizeof(NET_SDK_IVE_AVD_T))
			{
				TRACE("NET_SDK_SMART_EVENT_TYPE_AVD len error dwBufLen=%d\n", dwBufLen);
				return;
			}
			NET_SDK_IVE_AVD_T* sIVE_AVD = (NET_SDK_IVE_AVD_T*)pBuf;
			TRACE("%s:NET_SDK_SMART_EVENT_TYPE_AVD, count : %d, eventId : %d, type : %d\n",ip,sIVE_AVD->count, sIVE_AVD->avdInfo->eventId, sIVE_AVD->avdInfo->type);
		}
		break;
		/*	----------------------
		|	NET_SDK_IVE_FACE_MATCH_T	|
		-------------------------
		|	Image data (snapshot)	|
		-------------------------
		|	AVPSTORE_FACE_ABSTRACT_INFO		|
		-------------------------
		|	NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T		|
		-------------------------
		|	Image data (face target)	|
		-------------------------
		|	TLV_BUFFER_DESC		|
		-------------------------
		|	Picture data (background)	|
		-------------------------*/
	case NET_SDK_SMART_EVENT_TYPE_FACE_MATCH:
		{
			TRACE("%s:NET_SDK_SMART_EVENT_TYPE_FACE_MATCH dwBufLen=%d\n", ip,dwBufLen);
			if(dwBufLen <= sizeof(NET_SDK_IVE_FACE_MATCH_T))
			{
				TRACE("NET_SDK_SMART_EVENT_TYPE_FACE_MATCH len error dwBufLen=%d\n", dwBufLen);
				return;
			}
			if(pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg( lUserID, dwCommand, pBuf, dwBufLen);
			}
			
			/*
			NET_SDK_IVE_FACE_MATCH_T* sIVE_AVD = (NET_SDK_IVE_FACE_MATCH_T*)pBuf;
			TRACE("dwRealFaceID=%d, dwGrpID= %d dwLibFaceID = %d Channel=%d imgLen= %d dwSimilar=%d byName = %s \n",sIVE_AVD->dwRealFaceID, sIVE_AVD->dwGrpID, sIVE_AVD->dwLibFaceID,sIVE_AVD->Channel,sIVE_AVD->imgLen,
				sIVE_AVD->dwSimilar, sIVE_AVD->byName);
			FILE *fp = fopen("./ZhuaPai.jpg", "wb");
			if(fp)
			{
				int fret = fwrite(pBuf+sizeof(NET_SDK_IVE_FACE_MATCH_T) , sIVE_AVD->imgLen, 1, fp );
				fclose(fp);
			}

			pBuf += sizeof(NET_SDK_IVE_FACE_MATCH_T)+sIVE_AVD->imgLen;

			//////////
			/*NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO* pFaceInfo = (NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO*)pBuf;
			pBuf += sizeof(NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO);

			NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T* pFaceDataInfo = (NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T*)pBuf;
			pBuf += sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T);

			fp = fopen("./Target.jpg", "wb");
			if(fp)
			{
				int fret = fwrite(pBuf , pFaceDataInfo->stFaceImgData.dataLen, 1, fp );
				fclose(fp);
			}
			pBuf += pFaceDataInfo->stFaceImgData.dataLen;

			NET_SDK_TLV_BUFFER_DESC* pBufferDesc = (NET_SDK_TLV_BUFFER_DESC*)pBuf;
			pBuf += sizeof(NET_SDK_TLV_BUFFER_DESC);
			fp = fopen("./BeiJing.jpg", "wb");
			if(fp)
			{

				int fret = fwrite(pBuf , pBufferDesc->dwSize, 1, fp );
				fclose(fp);
			}*/
			//NET_SDK_IVE_FACE_MATCH_T* sIVE_AVD = (NET_SDK_IVE_FACE_MATCH_T*)pBuf;
			//#ifdef __CHONGQING_ZHONGRAN__
			//if(dwBufLen != (sizeof(NET_SDK_IVE_FACE_MATCH_T) + sIVE_AVD->imgLen  + sIVE_AVD->BackLen))
			//#else
			////if(dwBufLen != (sizeof(NET_SDK_IVE_FACE_MATCH_T)+sIVE_AVD->imgLen))
			//#endif
			//{
			//	TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", dwBufLen);
			//	//return;
			//}
			//#ifdef __CHONGQING_ZHONGRAN__
			//TRACE("dwRealFaceID=%d, dwGrpID= %d dwLibFaceID = %d Channel=%d imgLen= %d BackLen = %d dwSimilar=%d byName = %s \n",sIVE_AVD->dwRealFaceID, sIVE_AVD->dwGrpID, sIVE_AVD->dwLibFaceID,sIVE_AVD->Channel,sIVE_AVD->imgLen,
			//	sIVE_AVD->BackLen, sIVE_AVD->dwSimilar, sIVE_AVD->byName);
			//#else
			//TRACE("dwRealFaceID=%d, dwGrpID= %d dwLibFaceID = %d Channel=%d imgLen= %d dwSimilar=%d byName = %s \n",sIVE_AVD->dwRealFaceID, sIVE_AVD->dwGrpID, sIVE_AVD->dwLibFaceID,sIVE_AVD->Channel,sIVE_AVD->imgLen,
			//	sIVE_AVD->dwSimilar, sIVE_AVD->byName);
			//#endif
			//FILE *fp = fopen("./ZhuaPai.jpg", "wb");
			//if(fp)
			//{
			//	
			//	int fret = fwrite(pBuf+sizeof(NET_SDK_IVE_FACE_MATCH_T) , sIVE_AVD->imgLen, 1, fp );
			//	fclose(fp);
			//}

			//pBuf += sizeof(NET_SDK_IVE_FACE_MATCH_T)+sIVE_AVD->imgLen;

			//NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO* pFaceInfo = (NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO*)pBuf;
			//pBuf += sizeof(NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO);

			//NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T* pFaceDataInfo = (NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T*)pBuf;
			//pBuf += sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T);

			//fp = fopen("./Target.jpg", "wb");
			//if(fp)
			//{

			//	int fret = fwrite(pBuf , pFaceDataInfo->stFaceImgData.dataLen, 1, fp );
			//	fclose(fp);
			//}
			//pBuf += pFaceDataInfo->stFaceImgData.dataLen;

			//NET_SDK_TLV_BUFFER_DESC* pBufferDesc = (NET_SDK_TLV_BUFFER_DESC*)pBuf;
			//pBuf += sizeof(NET_SDK_TLV_BUFFER_DESC);
			//fp = fopen("./BeiJing.jpg", "wb");
			//if(fp)
			//{

			//	int fret = fwrite(pBuf , pBufferDesc->dwSize, 1, fp );
			//	fclose(fp);
			//}

			//#ifdef __CHONGQING_ZHONGRAN__
			//if (sIVE_AVD->BackLen > 0)
			//{
			//	FILE *backfp = fopen("./testback.jpg", "wb");
			//	if(backfp)
			//	{
			//		int fret = fwrite(pBuf+sizeof(NET_SDK_IVE_FACE_MATCH_T)+sIVE_AVD->imgLen, sIVE_AVD->BackLen, 1, backfp );
			//		fclose(backfp);
			//	}
			//}
			//#endif


		}
		break;
		/*	----------------------
		|	NET_SDK_IVE_BASE_INFO	|
		-------------------------
		|	NET_SDK_IVE_PICTURE_INFO	|
		-------------------------
		|	Image data (real time)		|
		-------------------------
		|	NET_SDK_IVE_PICTURE_INFO	|
		-------------------------
		|	Picture data (albums)		|
		-------------------------*/
	case NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC:
		{
			if(pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg( lUserID, dwCommand, pBuf, dwBufLen);
			}
			//TRACE("%s:NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC dwBufLen=%d\n",ip, dwBufLen);
			//NET_SDK_IVE_BASE_INFO *baseInfo = (NET_SDK_IVE_BASE_INFO*)pBuf;
			//TRACE("iSimilarity=%d, iType=%d, szName=%s, szIdentifyNum=%s \n",baseInfo->iSimilarity, baseInfo->iType, baseInfo->szName, baseInfo->szIdentifyNum);

			//NET_SDK_IVE_PICTURE_INFO *pictureInfo = (NET_SDK_IVE_PICTURE_INFO*)(pBuf+sizeof(NET_SDK_IVE_BASE_INFO));
			//TRACE("iHeight=%d, iWidth=%d, iPicSize=%d, iPicFormat=%d, \n",pictureInfo->iHeight, pictureInfo->iWidth, pictureInfo->iPicSize, pictureInfo->iPicFormat);
			//if(dwBufLen >= (sizeof(NET_SDK_IVE_BASE_INFO)+sizeof(NET_SDK_IVE_PICTURE_INFO)+pictureInfo->iPicSize))
			//{
			//	if (pictureInfo->iPicSize > 0)
			//	{
			//		FILE *backfp = fopen("./testback.jpg", "wb");
			//		if(backfp)
			//		{
			//			int fret = fwrite(pBuf+(sizeof(NET_SDK_IVE_BASE_INFO)+sizeof(NET_SDK_IVE_PICTURE_INFO)), pictureInfo->iPicSize, 1, backfp );
			//			fclose(backfp);
			//		}
			//	}
			//}

			//if(dwBufLen > (sizeof(NET_SDK_IVE_BASE_INFO)+sizeof(NET_SDK_IVE_PICTURE_INFO)+pictureInfo->iPicSize))
			//{
			//	NET_SDK_IVE_PICTURE_INFO *pictureInfo2 = (NET_SDK_IVE_PICTURE_INFO*)(pBuf+(sizeof(NET_SDK_IVE_BASE_INFO)+sizeof(NET_SDK_IVE_PICTURE_INFO)+pictureInfo->iPicSize));
			//	TRACE("2222 iHeight=%d, iWidth=%d, iPicSize=%d, iPicFormat=%d, \n",pictureInfo2->iHeight, pictureInfo2->iWidth, pictureInfo2->iPicSize, pictureInfo2->iPicFormat);
			//	if(dwBufLen >= (sizeof(NET_SDK_IVE_BASE_INFO)+2*sizeof(NET_SDK_IVE_PICTURE_INFO)+pictureInfo->iPicSize+pictureInfo2->iPicSize))
			//	{
			//		if (pictureInfo2->iPicSize > 0)
			//		{
			//			FILE *backfp = fopen("./testback2.jpg", "wb");
			//			if(backfp)
			//			{
			//				int fret = fwrite(pBuf+(sizeof(NET_SDK_IVE_BASE_INFO)+2*sizeof(NET_SDK_IVE_PICTURE_INFO)+pictureInfo->iPicSize), pictureInfo2->iPicSize, 1, backfp );
			//				fclose(backfp);
			//			}
			//		}
			//	}
			//}

		}
		break;
	case NET_SDK_SMART_EVENT_TYPE_PEA_FOR_IPC:
		{
			TRACE("%s:NET_SDK_SMART_EVENT_TYPE_PEA_FOR_IPC dwBufLen=%d\n",ip, dwBufLen);
			NET_SDK_IVE_PEA_T *pea = (NET_SDK_IVE_PEA_T*)pBuf;
			int a = pea->perimeter.count;
			int b = pea->perimeter.perInfo->targetId;

			int c = pea->tripwire.count;
			//pea->tripwire.tripInfo[0]
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_PEA_TARGET:
	case NET_SDK_SMART_EVENT_TYPE_AOIENTRY:
	case NET_SDK_SMART_EVENT_TYPE_AOILEAVE:
	case NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY:
	case NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE:
	case NET_SDK_SMART_EVENT_TYPE_PVD:
	case NET_SDK_SMART_EVENT_TYPE_LOITER:
	case NET_SDK_SMART_EVENT_TYPE_THERMAL_AOIENTRY:
	case NET_SDK_SMART_EVENT_TYPE_THERMAL_AOILEAVE:
		{
			std::map<DWORD, std::string> eventTypeMap = {
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_PEA_TARGET,"Pea"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_AOIENTRY,"Region entrance"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_AOILEAVE,"Region exiting"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY,"Nvr region entrance"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE,"Nvr region exiting"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_LOITER,"Loitering"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_PVD,"Illegal parking"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_THERMAL_AOIENTRY,"Thermal region entrance"},
				{(DWORD)NET_SDK_SMART_EVENT_TYPE_THERMAL_AOILEAVE,"Thermal region exiting"},

			};
			//IVE_PEA_T + IVE_EventData_T+【original picture】+ IVE_EvenTargetData_T+【target picture】+ IVE_EvenTargetData_T+【target picture】
			
			if (dwBufLen < sizeof(NET_SDK_EVENT))
			{
				break;
			}

			NET_SDK_EVENT* event = (NET_SDK_EVENT*)(pBuf);
			NET_SDK_DEVICEINFO deviceInfo = pThis->m_deviceMap[lUserID];
	

			CString msg;
			if (deviceInfo.deviceType == NET_SDK_NVR || deviceInfo.deviceType == NET_SDK_DVR || deviceInfo.deviceType == NET_SDK_N_DVR)
			{
				msg.Format("%s occurred %s event, channel: %d.\n", deviceName, eventTypeMap[dwCommand].c_str(), event->chnn + 1);
			}
			else 
			{
				msg.Format("%s occurred %s event.\n", deviceName, eventTypeMap[dwCommand].c_str());
			}

			if (pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg(lUserID, dwCommand, pBuf, dwBufLen, msg.GetBuffer());
			}
			TRACE(msg.GetBuffer());		
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_OSC:
		{
			//LONG lUserID, DWORD dwCommand, char *pBuf, DWORD dwBufLen, void *pUser
			if(dwBufLen !=sizeof(NET_SDK_IVE_OSC_T))
			{
				TRACE("%s:NET_SDK_SMART_EVENT_TYPE_OSC len error dwBufLen=%d\n",ip, dwBufLen);
				return;
			}
			int l = sizeof(NET_SDK_IVE_OSC_T);
			NET_SDK_IVE_OSC_T *sIVE_OSC = (NET_SDK_IVE_OSC_T*)pBuf;					
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_CPC:
		{
			TRACE("%s:NET_SDK_SMART_EVENT_TYPE_CPC dwBufLen=%d\n",ip, dwBufLen);
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_CDD:
		{
			TRACE("%s:NET_SDK_SMART_EVENT_TYPE_CDD dwBufLen=%d\n",ip, dwBufLen);
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_IPD:
		{
			TRACE("%s:NET_SDK_SMART_EVENT_TYPE_IPD dwBufLen=%d\n", ip,dwBufLen);
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_TRAJECT:
		{
			//TRACE("%s:NET_SDK_SMART_EVENT_TYPE_TRAJECT dwBufLen=%d\n",ip, dwBufLen);
			if(pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg( lUserID, dwCommand, pBuf, dwBufLen);
			}
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_VEHICLE:
		{
			if(pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg( lUserID, dwCommand, pBuf, dwBufLen);
			}
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_PASSLINE:
		{

			if(dwBufLen <= sizeof(NET_SDK_IVE_PASSLINECOUNT_T))
			{
				TRACE("%s:NET_SDK_SMART_EVENT_TYPE_PASSLINE len error dwBufLen=%d\n",ip, dwBufLen);
				return;
			}
			NET_SDK_IVE_PASSLINECOUNT_T* sIVE_PassLine = (NET_SDK_IVE_PASSLINECOUNT_T*)pBuf;
			if (dwBufLen <= sizeof(NET_SDK_IVE_PASSLINECOUNT_T))
			{
				return;  
			}
			CString msg;
			if (deviceInfo.deviceType == NET_SDK_NVR || deviceInfo.deviceType == NET_SDK_DVR || deviceInfo.deviceType == NET_SDK_N_DVR)
			{
				msg.Format("%s occurred passline count event, channel: %d.\n", deviceName, sIVE_PassLine->chlId.Data1);
			}
			else
			{
				msg.Format("%s occurred passline count event.\n", deviceName);
			}

			if(pThis->m_CurDlg)
			{
			pThis->m_CurDlg->UpdateMsg( lUserID, dwCommand, pBuf, dwBufLen, msg.GetBuffer());
			}
			TRACE(msg.GetBuffer());
			break;
		}
	case NET_SDK_SMART_EVENT_TYPE_TRAFFIC:
		{
			//IVE_TRAFFIC_T+ IVE_EventData_T+原图+ IVE_EvenTargetData_T+目标图+ IVE_EvenTargetData_T+目标图
			if(dwBufLen < sizeof(NET_SDK_IVE_TRAFFIC_T))
			{
				break;
			}

			CString msg;
			msg.Format("%s occurred 'target counting by area' event.\n", deviceName);

			if (pThis->m_CurDlg)
			{
				pThis->m_CurDlg->UpdateMsg(lUserID, dwCommand, pBuf, dwBufLen, msg.GetBuffer());
			}
			TRACE(msg.GetBuffer());
			break;
		}
	//case NET_SDK_SMART_EVENT_TYPE_DOOR_BELL:
	//	{
	//		CString temp;
	//		temp.Format("device event|IP:%s|Type:%s", pThis->m_ipMap[lUserID], "NET_SDK_SMART_EVENT_TYPE_DOOR_BELL");
	//		pThis->m_msgDlg->SendMessage(WM_MSG_CALLBACK, 0, (LPARAM)temp.GetBuffer());
	//		::OutputDebugString(temp);
	//		break;
	//	}
	case NET_SDK_SMART_EVENT_TYPE_VSD:
	{
		

		char* tmp = pBuf;
		int nLeftBufLen = dwBufLen;
		NET_SDK_IVE_VSD_HEAD_INFO* headInfo = (NET_SDK_IVE_VSD_HEAD_INFO*)tmp;
		tmp += sizeof(NET_SDK_IVE_VSD_HEAD_INFO);
		nLeftBufLen -= sizeof(NET_SDK_IVE_VSD_HEAD_INFO);

		NET_SDK_IVE_PICTURE_INFO* pFullPictureInfo = (NET_SDK_IVE_PICTURE_INFO*)tmp;
		tmp += sizeof(NET_SDK_IVE_PICTURE_INFO);
		nLeftBufLen -= sizeof(NET_SDK_IVE_PICTURE_INFO);

		CString msg;
		if (deviceInfo.deviceType == NET_SDK_NVR || deviceInfo.deviceType == NET_SDK_DVR || deviceInfo.deviceType == NET_SDK_N_DVR)
		{
			msg.Format("%s occurred video metadata event, channel: %d.\n", deviceName, headInfo->channel + 1);
		}
		else
		{
			msg.Format("%s occurred video metadata event.\n", deviceName);
		}

		if (pThis->m_CurDlg)
		{
			pThis->m_CurDlg->UpdateMsg(lUserID, dwCommand, pBuf, dwBufLen, msg.GetBuffer());
		}
		TRACE(msg.GetBuffer());

		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_TEMPERATURE_ALARM:
	{
		if (dwBufLen < sizeof(TEMPERATURE_ALARM_INFO_NEW))
		{
			break;
		}
		TEMPERATURE_ALARM_INFO_NEW* tempAlarm = (TEMPERATURE_ALARM_INFO_NEW*)pBuf;
		CString msg;
		double avgTemp = tempAlarm->nAverageTemper /100.0;

		if (deviceInfo.deviceType == NET_SDK_NVR || deviceInfo.deviceType == NET_SDK_DVR || deviceInfo.deviceType == NET_SDK_N_DVR)
		{
			msg.Format("%s's channel %d received temperature detection info. average tempreture is %.2f%s.\n", deviceName, tempAlarm->chanel + 1, avgTemp, tempAlarm->dwDegreeUnit ? "°F" : "°C");
		}
		else {
			msg.Format("%s received temperature detection info. average tempreture is %.2f%s.\n", deviceName, avgTemp,tempAlarm->dwDegreeUnit ? "°F":"°C");
		}
		TRACE(msg.GetBuffer());
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_FIREPOINT:
	{
		CString temp;
		temp.Format("%s:NET_SDK_SMART_EVENT_TYPE_FIREPOINT\n",ip);
		TRACE(temp.GetBuffer());
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE:
	{
		/*VEHICE_PLATE_INFO + 
		NET_SDK_IVE_PICTURE_INFO + 
		fullPicture + 
		[NET_SDK_IVE_PICTURE_INFO + snapPicture]*/
		if (pThis->m_CurDlg)
		{
			pThis->m_CurDlg->UpdateMsg(lUserID, dwCommand, pBuf, dwBufLen);
		}
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_ASD:
	{
		/*[NET_SDK_EVENT（Event Information TLV Description）+ NET_SDK_AUDIO_ABNORMAL_INFO_T（Event Information）*n]*/
		DWORD readLen = 0;
		if (dwBufLen < sizeof(NET_SDK_EVENT)) {
			break;
		}
		NET_SDK_EVENT event = { 0 };
		memcpy(&event, pBuf, sizeof(NET_SDK_EVENT));
		readLen += sizeof(NET_SDK_EVENT);

		while (readLen < dwBufLen) {
			NET_SDK_AUDIO_ABNORMAL_INFO_T audioAlarmInfo = { 0 };
			memcpy(&audioAlarmInfo, pBuf + readLen, sizeof(NET_SDK_AUDIO_ABNORMAL_INFO_T));
			readLen += sizeof(NET_SDK_AUDIO_ABNORMAL_INFO_T);
			TRACE("Audio alarm: IP:%s, alarm channel:%d, soundLevel:%d, backgroundLevel:%d, bbnormalType:%d.\n", ip, event.chnn, audioAlarmInfo.nSoundLevel, audioAlarmInfo.nBackgroundLevel, audioAlarmInfo.byAbnormalType);
		}

		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_BINOCULARCOUNT:
	{
		if (pThis->m_CurDlg)
		{
			CString msg;
			if (deviceInfo.deviceType == NET_SDK_NVR || deviceInfo.deviceType == NET_SDK_DVR || deviceInfo.deviceType == NET_SDK_N_DVR)
			{
			}
			else
			{
				msg.Format("%s occurred binocular count event.\n", deviceName);
			}
			pThis->m_CurDlg->UpdateMsg(lUserID, dwCommand, pBuf, dwBufLen,msg.GetBuffer());
		}
	}
	default:
	{
		break;
	}
	}

		
	

}

LRESULT CSDKDEMODlg::OnShowMsgDlg(WPARAM wparam, LPARAM lparam)
{
	int ifShow = (int)lparam;
	if (ifShow)
	{
		m_msgDlg->ShowWindow(SW_SHOW);
	}
	else
	{
		m_msgDlg->ShowWindow(SW_HIDE);
	}
	return 0;
}

void CSDKDEMODlg::OnDeviceTreeRefresh()
{
	m_deviceTree.DeleteAllItems();
	m_deviceTree.ModifyStyle(0, TVS_HASLINES | TVS_LINESATROOT | TVS_HASBUTTONS | TVS_SHOWSELALWAYS);
	CString text;
	text.LoadStringA(IDS_DEVICE_LIST);
	m_deviceTree.InsertItem(text);
	for (auto it = m_deviceMap.begin(); it != m_deviceMap.end(); it++)
	{
		DeviceTreeAddDevice(it->first, it->second);
	}
}

void CSDKDEMODlg::OnBnClickedButtonLogtest()
{
#if 0
	char szPath[MAX_PATH] = {0};
	DWORD dwLen = ::GetModuleFileName(NULL, szPath, MAX_PATH);
	if (dwLen == 0)
		return;
	int nIndex = dwLen - 1;
	while(nIndex > 0 && szPath[nIndex] != '\\')
	{
		szPath[nIndex] = '\0';
		nIndex--;
	}
	strcat(szPath, CONFIG_FILE_NAME);
	
	for (int i = 1; i <= 3; i++)
	{
		char szKey[16] = {0};
		char szBuf[256] = {0};
		sprintf_s(szKey, sizeof(szKey), "%d", i);
		::GetPrivateProfileString("MultiLogin", szKey, "", szBuf, sizeof(szBuf), szPath);
		CString strSource = szBuf;
		CString strIP, strPort, strUserName, strPasswd, strSN, strConnectType;
		AfxExtractSubString(strIP, strSource, 0, '|');
		AfxExtractSubString(strPort, strSource, 1, '|');
		AfxExtractSubString(strUserName, strSource, 2, '|');
		AfxExtractSubString(strPasswd, strSource, 3, '|');
		AfxExtractSubString(strSN, strSource, 4, '|');
		AfxExtractSubString(strConnectType, strSource, 5, '|');

		NET_SDK_LOGIN_INFO* pLoginInfo = new NET_SDK_LOGIN_INFO;
		memset(pLoginInfo, 0x00, sizeof(NET_SDK_LOGIN_INFO));
		strcpy(pLoginInfo->deviceIP, strIP.GetBuffer());
		pLoginInfo->devicePort = atoi(strPort.GetBuffer());
		strcpy(pLoginInfo->userName, strUserName.GetBuffer());
		strcpy(pLoginInfo->passwd, strPasswd.GetBuffer());
		strcpy(pLoginInfo->deviceSN, strSN.GetBuffer());
		pLoginInfo->connectType = atoi(strConnectType);

		HANDLE hThread = ::CreateThread(NULL, 0, OnLoginThread, (void*)pLoginInfo, NULL, NULL);
		::CloseHandle(hThread);

		::Sleep(2000);
	}
	
#else
	CLoginDlg loginDlg;	
	loginDlg.SetIp("192.168.2.120");
	loginDlg.SetPort(6036);

	while(true)
	{
		if (IDOK == loginDlg.DoModal())
		{
#ifdef test_ipv6
			LONG userId = NET_SDK_LoginEx("[fe80::14eb:95ff:fe40:c812]"/*loginDlg.GetIP().GetBuffer()*/, loginDlg.GetPort(), loginDlg.GetUserName().GetBuffer(), loginDlg.GetPassword().GetBuffer(), &m_deviceInfo,\
				loginDlg.GetConnectType(), loginDlg.GetDeviceSN().GetBuffer());
#else
			LONG userId = NET_SDK_LoginEx(loginDlg.GetIP().GetBuffer(), loginDlg.GetPort(), loginDlg.GetUserName().GetBuffer(), loginDlg.GetPassword().GetBuffer(), &m_deviceInfo,\
				loginDlg.GetConnectType(), loginDlg.GetDeviceSN().GetBuffer());
#endif
			if (userId >= 0)
			{
				m_userID = userId;
				m_deviceInfo.deviceIP = inet_addr(loginDlg.GetIP());
				m_liveDlg->SetDeviceInfo(&m_deviceInfo, m_userID);
				m_searchDlg->SetDeviceInfo(&m_deviceInfo, m_userID);
				m_toolDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				m_configDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				m_faceMatchDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				m_smartDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				m_frTemperatureDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				m_faceMatchAlarmDisplayDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				m_accessControlDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				//m_othersDlg->setDeviceInfo(&m_deviceInfo, m_userID);
				AddDevice(userId, m_deviceInfo, loginDlg.GetConnectType());
				break;
			}
			else
			{
				LONG error = NET_SDK_GetLastError();
				CString msg = NET_SDK_GetErrorMsg(&error);
				if (error == NET_SDK_DEVICE_OFFLINE)
				{
					AfxMessageBox("Device offline!");
				}
				else
				{
					AfxMessageBox(STR_LOGIN_FAILED);
				}
			}
		}
		else
		{
			//OnCancel();
			break;
		}
	}

#endif
}

void CSDKDEMODlg::OnGetMinMaxInfo(MINMAXINFO* lpMMI)
{
	CWnd::OnGetMinMaxInfo(lpMMI);

	// Setting the minimum size of the window
	lpMMI->ptMinTrackSize.x = m_initialWidth; // Setting the minimum width
	lpMMI->ptMinTrackSize.y = m_initialHeight; // Setting the minimum height
}

BOOL CSDKDEMODlg::IsChildOf(HTREEITEM itemChild, HTREEITEM itemParent)
{
	HTREEITEM hItem = itemChild;
	while (hItem != NULL)
	{
		if (hItem == itemParent)
		{
			return TRUE;
		}
		hItem = m_deviceTree.GetParentItem(hItem);
	}
	return FALSE;
}

void CSDKDEMODlg::OnDeviceTreeSelectChange(NMHDR* pNMHDR, LRESULT* pResult)
{
	LPNMTREEVIEW pNMTreeView = reinterpret_cast<LPNMTREEVIEW>(pNMHDR);

	// Get a handle to the currently selected tree node.
	HTREEITEM hSelectedItem = pNMTreeView->itemNew.hItem;
	HTREEITEM hOldSelectedItem = pNMTreeView->itemOld.hItem;

	if (hSelectedItem == m_deviceTree.GetRootItem() && hOldSelectedItem)
	{
		m_deviceTree.SelectItem(hOldSelectedItem);
		return;
	}

	// Get the currently selected tree node
	int channel = 0;
	// Get the text of the node
	CString strItemText = m_deviceTree.GetItemText(hSelectedItem);
	int userId = static_cast<int>(m_deviceTree.GetItemData(hSelectedItem));

	if (userId <= 0) {
		return;
	}
	m_userID = userId;
	DeviceInfo info;
	info.userId = userId;
	info.channel = channel;
	info.deviceInfo = &m_deviceMap[userId];
	int colonPos = strItemText.Find(_T(':'));
	if (colonPos != -1) {
		CString number = strItemText.Mid(colonPos + 1);
		channel = _tstoi(number) - 1;
		info.channel = channel;
	}
	DeviceChange(info);
	int count = m_tab.GetItemCount();
	size_t tabSize = m_tabTextcontainer.size();
	if (info.deviceInfo->deviceType != NET_SDK_IPCAMERA)
	{
		if (count <= tabSize) {
			CRect tabRect;
			m_tab.GetClientRect(&tabRect);
			tabRect.left += 1;
			tabRect.top += 20;
			tabRect.bottom -= 0;
			tabRect.right -= 0;
			CString textChan;
			textChan.LoadStringA(IDS_NVR_CHANNEL);

			m_tab.InsertItem(tabSize, textChan);
			m_nvrChannelDlg->Create(IDD_NVR_CHL_DIALOG, &m_tab);
			m_nvrChannelDlg->MoveWindow(&tabRect);
			m_nvrChannelDlg->setDeviceInfo(&m_deviceInfo, m_userID);
		}
	}
	else {
		// Delete the tab and jump to the first tab
		if (count > tabSize) {
			m_tab.DeleteItem(tabSize);
			if (m_nvrChannelDlg->GetSafeHwnd()) {
				m_nvrChannelDlg->DestroyWindow();
			}
			int curSel = m_tab.GetCurSel();
			std::vector<CDialog*> dlgs = { m_liveDlg,m_searchDlg,m_configDlg,m_toolDlg,m_faceMatchDlg,m_smartDlg,m_frTemperatureDlg,m_faceMatchAlarmDisplayDlg };

			for (int i = 0; i < dlgs.size(); i++) {
				if (curSel == -1) {
					dlgs[0]->ShowWindow(SW_SHOW);
					m_tab.SetCurSel(0);

				}
				if (i == curSel) {
					continue;
				}
				if (dlgs[i]->IsWindowVisible()) {
					dlgs[i]->ShowWindow(SW_HIDE);
				}
			}
			// redraw
			RedrawWindow(NULL, NULL, RDW_INVALIDATE | RDW_ERASE | RDW_FRAME | RDW_ALLCHILDREN);
		}
	}
	
}

void CSDKDEMODlg::OnContextMenu(CWnd* pWnd, CPoint point)
{
	CRect rect;
	GetDlgItem(IDC_TREE_DEVICE)->GetWindowRect(&rect);

	if (rect.PtInRect(point))
	{
		CPoint p;
		GetCursorPos(&p);

		CMenu menu;
		menu.LoadMenu(IDR_MENU_POPUP);
		menu.GetSubMenu(2)->TrackPopupMenu(TPM_LEFTALIGN, p.x, p.y, this);
	}
}

DWORD WINAPI CSDKDEMODlg::OnLoginThread(LPVOID lParam)
{
	NET_SDK_LOGIN_INFO *pLoginInfo = static_cast<NET_SDK_LOGIN_INFO*>(lParam);
	if (!pLoginInfo)
	{
		return -1;
	}

	NET_SDK_DEVICEINFO deviceInfo = {0};
	DWORD dwTime = ::GetTickCount();
	TRACE("NET_SDK_Login begin, IP=%s,SN=%s, connectType=%d \r\n", pLoginInfo->deviceIP, pLoginInfo->deviceSN, pLoginInfo->connectType);
#ifdef test_ipv6
	LONG lUserID = NET_SDK_LoginEx("[fe80::14eb:95ff:fe40:c812]"/*pLoginInfo->deviceIP*/, pLoginInfo->devicePort, pLoginInfo->userName, pLoginInfo->passwd, &deviceInfo,\
		(NET_SDK_CONNECT_TYPE)pLoginInfo->connectType, pLoginInfo->deviceSN);
#else
	LONG lUserID = NET_SDK_LoginEx(pLoginInfo->deviceIP, pLoginInfo->devicePort, pLoginInfo->userName, pLoginInfo->passwd, &deviceInfo,\
		(NET_SDK_CONNECT_TYPE)pLoginInfo->connectType, pLoginInfo->deviceSN);
#endif
	TRACE("NET_SDK_Login end, IP=%s,SN=%s, connectType=%d, use time=%d \r\n", pLoginInfo->deviceIP, pLoginInfo->deviceSN, pLoginInfo->connectType, GetTickCount()-dwTime);

	if (pLoginInfo)
	{
		delete pLoginInfo;
		pLoginInfo = NULL;
	}
	return 0;
}

void CSDKDEMODlg::OnBnClickedLog()
{
	CString logBtnText;
	m_logStatus = !m_logStatus;
	if (m_logStatus) {
		logBtnText.LoadStringA(IDS_CLOSE_LOG);
	}
	else {
		logBtnText.LoadStringA(IDS_OPEN_LOG);
	}
	
	auto logBtn = GetDlgItem(IDC_LOG);
	logBtn->SetWindowTextA(logBtnText);

	NET_SDK_SetLogToFile(m_logStatus, m_logPath.GetBuffer());
}

void CSDKDEMODlg::RefreshDeviceTree()
{
	NET_SDK_DEVICEINFO devInfo = {};
	for (std::map<int, NET_SDK_DEVICEINFO>::iterator it = m_deviceMap.begin(); it != m_deviceMap.end(); ++it) {
		BOOL bRet = NET_SDK_GetDeviceInfo(it->first, &devInfo);
		if (bRet) {
			m_deviceMap[it->first] = devInfo;
		}
	}
	// Get root node
	HTREEITEM hRoot = m_deviceTree.GetRootItem();
	if (hRoot == NULL) {
		return;
	}
	// Iterate over all children of the root node
	HTREEITEM hChild = m_deviceTree.GetChildItem(hRoot);  // Get the first child node
	while (hChild != nullptr) {
		// Update the text or data of a child node

		CString deviceName;
		char szDest[512] = { 0 };
		DWORD_PTR nodeData = m_deviceTree.GetItemData(hChild);
		int userId = static_cast<int>(nodeData);
		UTF8ToGB(szDest, sizeof(szDest), m_deviceMap[userId].deviceName, DD_MAX_CAMERA_NAME_LEN);

		if (m_deviceMap[userId].deviceIP)
		{
			struct in_addr ipAddressStruct;
			ipAddressStruct.s_addr = m_deviceMap[userId].deviceIP;
			char ipAddressStr[INET_ADDRSTRLEN];
			const char* ip = inet_ntoa(ipAddressStruct);
			deviceName.Format("%s(%s)", szDest, ip);
		}
		else {
			deviceName.Format("%s(%s)", szDest, m_deviceMap[userId].szSN);
		}

		m_deviceTree.SetItemText(hChild, deviceName);  // Updated text

		// Get the next child node (i.e., the next node in the second level)
		hChild = m_deviceTree.GetNextSiblingItem(hChild);
	}

	//  Redraw controls to ensure updates are immediately visible
	m_deviceTree.Invalidate();
}

void CSDKDEMODlg::DeviceTreeAddDevice(unsigned long userId, NET_SDK_DEVICEINFO deviceInfo)
{
	CString deviceName;
	HTREEITEM hRoot = m_deviceTree.GetRootItem();
	char szDest[512] = { 0 };
	UTF8ToGB(szDest, sizeof(szDest), deviceInfo.deviceName, DD_MAX_CAMERA_NAME_LEN);

	if (deviceInfo.deviceIP)
	{
		struct in_addr ipAddressStruct;
		ipAddressStruct.s_addr = deviceInfo.deviceIP;
		char ipAddressStr[INET_ADDRSTRLEN];
		const char* ip = inet_ntoa(ipAddressStruct);
		deviceName.Format("%s(%s)", szDest, ip);
	}
	else {
		deviceName.Format("%s(%s)", szDest, deviceInfo.szSN);
	}
	HTREEITEM hChild = m_deviceTree.InsertItem(deviceName, hRoot);
	m_deviceTree.Expand(hRoot, TVE_EXPAND);
	m_deviceTree.SetItemData(hChild, (DWORD_PTR)userId);
	if (deviceInfo.deviceType == NET_SDK_DVR || deviceInfo.deviceType == NET_SDK_NVR || deviceInfo.deviceType == NET_SDK_N_DVR)
	{
		NVRChlListStruct item;
		CString channelStr, text;
		text.LoadStringA(IDS_CHANNEL);
		NET_SDK_IPC_DEVICE_INFO deviceIPCInfo[128] = { 0 };
		memset(item.chlList, 0, sizeof(item.chlList));

		int num = 0;
		LONG ipcNum = 0;
		NET_SDK_QueryOnlineChlList(userId, &item, &num);
		
		if (num == 0) {
			//channelStr.LoadStringA(IDS_NO_DEVICE_ONLINE);
			//m_deviceTree.InsertItem(channelStr, hChild);
			//return;

			// No online IPC, 256 channels generated by default
			for (int i = 0; i < 256; i++)
			{
				channelStr.Format("%s:%d", text, i + 1);
				HTREEITEM item = m_deviceTree.InsertItem(channelStr, hChild);
				m_deviceTree.SetItemData(item, (DWORD_PTR)userId);
			}
		}

		for (int i = 0; i < num; i++) {

			const char* chlId = item.chlList[i];
			int channel = GetGuidFromString(chlId).Data1;
			channelStr.Format("%s:%d", text, channel);
			HTREEITEM item = m_deviceTree.InsertItem(channelStr, hChild);
			m_deviceTree.SetItemData(item, (DWORD_PTR)userId);
		}
	}
	else if (deviceInfo.deviceType == NET_SDK_IPCAMERA)
	{
		// 判断是否多目IPC
		if (deviceInfo.videoOuputNum > 1)
		{
			CString channelStr, text;
			text.LoadStringA(IDS_CHANNEL);
			for (int i = 0; i < deviceInfo.videoOuputNum; i++)
			{
				channelStr.Format("%s:%d", text, i+1);
				HTREEITEM item = m_deviceTree.InsertItem(channelStr, hChild);
				m_deviceTree.SetItemData(item, (DWORD_PTR)userId);
			}
		}
	}
}

void CSDKDEMODlg::AddDevice(int userId, NET_SDK_DEVICEINFO deviceInfo, NET_SDK_CONNECT_TYPE connetType)
{
	m_deviceMap[userId] = deviceInfo;
	DeviceTreeAddDevice(userId, deviceInfo);
}

GUID CSDKDEMODlg::GetGuidFromString(const char* pGUIDStr)
{
	GUID guid = GUID_NULL;

	int Data2, Data3;
	int d0, d1, d2, d3, d4, d5, d6, d7;
	int n = sscanf(pGUIDStr, "{%08X-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X}",
		&guid.Data1, &Data2, &Data3, &d0, &d1,
		&d2, &d3, &d4, &d5, &d6, &d7
	);

	if (n != 11)
	{
		return GUID_NULL;
	}

	guid.Data2 = Data2; guid.Data3 = Data3;
	guid.Data4[0] = d0; guid.Data4[1] = d1;
	guid.Data4[2] = d2; guid.Data4[3] = d3;
	guid.Data4[4] = d4; guid.Data4[5] = d5;
	guid.Data4[6] = d6; guid.Data4[7] = d7;

	return guid;
}

int CSDKDEMODlg::GetCurrentUser()
{
	HTREEITEM hSelectedItem = m_deviceTree.GetSelectedItem();
	return static_cast<int>(m_deviceTree.GetItemData(hSelectedItem));
}

int CSDKDEMODlg::GetCurrentChannel()
{
	HTREEITEM hSelectedItem = m_deviceTree.GetSelectedItem();
	int channel = -1;
	// Get the text of the node
	CString strItemText = m_deviceTree.GetItemText(hSelectedItem);
	
	int colonPos = strItemText.Find(_T(':'));
	if (colonPos != -1) {
		CString number = strItemText.Mid(colonPos + 1);
		channel = _tstoi(number);
	}
	return channel;
}

void CSDKDEMODlg::DeviceChange(DeviceInfo info)
{

	::SendMessage(m_liveDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_searchDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_configDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_toolDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_faceMatchAlarmDisplayDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_faceMatchDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_frTemperatureDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_smartDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_nvrChannelDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_othersDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	::SendMessage(m_accessControlDlg->GetSafeHwnd(), WM_CUSTOM_EVENT_FROM_PARENT, (WPARAM)&info, 0);
	if (m_tab.GetCurSel() == 4) {

		m_faceMatchDlg->ShowWindow(m_faceMatchDlg->IsSupportFace() ? SW_SHOW : SW_HIDE);

	}

}

void CSDKDEMODlg::OnCustomDrawTreeCtrl(NMHDR* pNMHDR, LRESULT* pResult)
{	
	// CtreeCtrl Out of focus still highlights the selection
	NMTVCUSTOMDRAW* pTVCD = reinterpret_cast<NMTVCUSTOMDRAW*>(pNMHDR);

	switch (pTVCD->nmcd.dwDrawStage)
	{
	case CDDS_PREPAINT:
		*pResult = CDRF_NOTIFYITEMDRAW;  // Drawing process of the notification sub-item
		break;

	case CDDS_ITEMPREPAINT:
		*pResult = CDRF_NOTIFYPOSTPAINT;  // After the drawing process of the notification sub-item
		break;

	case CDDS_ITEMPOSTPAINT:
		// Customized drawing
		if (pTVCD->nmcd.uItemState & CDIS_SELECTED)
		{
			// If the item is selected, set a custom background color
			CDC* pdc = CDC::FromHandle(pTVCD->nmcd.hdc);
			CRect rect;
			HTREEITEM hItem = (HTREEITEM)pTVCD->nmcd.dwItemSpec;
			CString txt = m_deviceTree.GetItemText(hItem);
			m_deviceTree.GetItemRect(hItem, &rect, TRUE);//FALSE);text only
			
			pdc->FillSolidRect(&rect, RGB(49, 106, 197));
			pdc->SetTextColor(RGB(255, 255, 255));
			pdc->SetBkColor(RGB(49, 106, 197));
			CFont* pfnt = pdc->GetCurrentFont();
			pdc->TextOut(rect.left + 2, rect.top + 2, txt);
			pdc->SelectObject(pfnt);

			*pResult |= CDRF_SKIPDEFAULT;
		}
		break;

	default:
		*pResult = 0;
		break;
	}
}