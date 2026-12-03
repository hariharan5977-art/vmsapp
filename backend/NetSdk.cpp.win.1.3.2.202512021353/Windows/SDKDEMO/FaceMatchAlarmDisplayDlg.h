#pragma once
#include "DVR_NET_SDK.h"
#include "SDKDEMO.h"
#include <map>
#include "MsgBase.h"
#include "SDKDEMODlg.h"

#include <vector>
using namespace std;

typedef struct {
	unsigned int	channel;
	BOOL			state;
}NVR_CHANNEL_STATE;
struct State {
	BOOL status;
	char serverAddress[256];
};
using  userIPCSubScribeStateMap = std::map<std::string, std::map<NET_SDK_SMART_EVENT_TYPE, State>>;

class CFaceMatchAlarmDisplayDlg : public CDialog, public CMsgBase
{
	DECLARE_DYNAMIC(CFaceMatchAlarmDisplayDlg)

public:
	CFaceMatchAlarmDisplayDlg(CWnd* pParent = NULL);
	virtual ~CFaceMatchAlarmDisplayDlg();

	enum { IDD = IDD_FACE_MATCH_ALARM_DISPLAY_DIALOG };

protected:
	NET_SDK_DEVICEINFO* m_deviceinfo;
	LONG				m_userID;
	BOOL				m_SubscribVFD;
	BOOL				m_SubscribAVD;
	BOOL				m_SubscribFaceMatch;
	map<int, BOOL>		m_SubscribPEA;
	BOOL				m_SubscribOSC;
	BOOL				m_SubscribVehicle;
	BOOL				m_SubscribAOIENTRY;
	BOOL				m_SubscribAOILEAVE;
	BOOL				m_SubscribNVRPassLine;
	BOOL				m_SubscribTraffic;
	char				m_serverAddressPassLine[256];
	vector<vector<int>> m_channelState;
	int					m_channel;
	std::map<int, NET_SDK_DEVICEINFO*> m_userDevice;
	userIPCSubScribeStateMap m_userIpcSubscribeState;

	CComboBox			m_channelCombo;
	CComboBox			m_ipcSmartType;
	std::vector<std::pair<int, NET_SDK_SMART_EVENT_TYPE>> m_ipcSmartTypes;
	NET_SDK_IVE_COMMON_CFG m_iveCommonCfg;
	NET_SDK_IVE_DETECT_RULE_CFG m_iveDetectRuleCfg;
	std::vector<NET_SDK_IVE_DETECT_RULE_CFG> m_iveDetectRuleCfgs;
	CComboBox			m_holdTimeCombo;
	CComboBox			m_cfgEventTypeCombo;
	int                 m_currentRuleIndex;
	std::vector<CMFCButton*> m_ruleButtons;
	std::vector<std::pair<int, NET_SDK_SMART_EVENT_TYPE>> m_cfgSmartTypes;
	std::vector<std::pair<std::string, unsigned int>> m_cfgHoldTimeTypes;


	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 
	virtual void UpdateMsg(LONG ID, LONG lCommand, void* data, int length,std::string msg);
	DECLARE_MESSAGE_MAP()
public:
	virtual BOOL OnInitDialog();
	void InitText();
	void InitIPCSmartType();
public:
	void setDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userid);
	BOOL IsSupportFace();
	void ShowPicture(int id, LPCTSTR path);
	void ShowPicture(int id, const char* data, int len);//Direct display of data streams
	void RefreshUi(DeviceInfo* deviceInfo);
private:
	CStringA U2G(const char* utf8);
	template <typename T>
	bool ReadData(const char* pData, int& offset, T& output, unsigned int dataSize);
	void SetEditSmartConfigEnable(BOOL enable);
	void GetSmartConfig(DWORD enventType ,bool bGetCfg);
	void DestroyRuleButtons();
	void UpdateEditRuleData();
public:
	afx_msg void OnBnClickedButtonSubscribeNvrpassline();
	afx_msg void OnChannelSelectionChange();
	afx_msg LRESULT OnDeviceChange(WPARAM wParam, LPARAM lParam);
	afx_msg void OnBnClickedSubscribNvrVihicle();
	afx_msg void SetNvrSubscrib(int buttonId, int smartEventId);
	afx_msg void OnCbnSelchangeComboSmartType();
	afx_msg void OnBnClickedButtonSubscribIpc();
	afx_msg void OnShowWindow(BOOL bShow, UINT nStatus);
	afx_msg void OnBnClickedMfcbuttonApply();
	afx_msg void OnCbnSelchangeComboCfgEvent();
	afx_msg void OnDynamicButtonClick(UINT nID);

	afx_msg void OnNMReleasedcaptureSliderPerson(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnNMReleasedcaptureSliderCar(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnNMReleasedcaptureSliderBike(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBnClickedCheckPerson();
	afx_msg void OnBnClickedCheckCar();
	afx_msg void OnBnClickedCheckNoneMotor();
	afx_msg void OnEnChangeEditTimeThresholdPerson();
	afx_msg void OnEnChangeEditTimeThresholdCar();
	afx_msg void OnEnChangeEditTimeThresholdMotor();
};

template<typename T>
inline bool CFaceMatchAlarmDisplayDlg::ReadData(const char* pData, int& offset, T& output, unsigned int dataSize)
{
	if (offset + sizeof(T) > dataSize) {
		return false; // Preventing out-of-bounds reads
	}
	std::memcpy(&output, pData + offset, sizeof(T));
	offset += sizeof(T);
	return true;
}
