#pragma once
#include "afxdialogex.h"
#include "DVR_NET_SDK.h"
#include <unordered_map>
#include <unordered_set>

#define WM_CUSTOM_EVENT_FROM_PARENT (WM_USER + 1)

struct DeviceInfo {
	int userId;
	int channel;
	NET_SDK_DEVICEINFO* deviceInfo;
};

class CBaseDlg: public CDialog {
	DECLARE_DYNAMIC(CBaseDlg)
protected:
	LONG m_userID; // current user
	LONG m_channel; // current channel
	std::unordered_map<int, NET_SDK_DEVICEINFO*> m_userDevice;
	NET_SDK_DEVICEINFO* m_currentDevice;
	std::unordered_set<int> m_ctrlIds;
public:
	CBaseDlg(UINT nIDTemplate, CWnd* pParent = nullptr);
	virtual ~CBaseDlg();
	virtual BOOL OnInitDialog();

	void setDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userId);

	DECLARE_MESSAGE_MAP()
	virtual LRESULT OnDeviceChange(WPARAM wParam, LPARAM lParam);
	void CollectAllCtrlIDs(std::unordered_set<int>& ids) const;
};