#include "stdafx.h"
#include "BaseDlg.h"

IMPLEMENT_DYNAMIC(CBaseDlg, CDialog)


#ifdef _DEBUG
#define new DEBUG_NEW
#endif

CBaseDlg::CBaseDlg(UINT nIDTemplate, CWnd* pParent)
	: CDialog(nIDTemplate, pParent)
{
	m_userID = -1;
	m_channel = -1;
	m_currentDevice = nullptr;
}

CBaseDlg::~CBaseDlg()
{
}

BOOL CBaseDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	CollectAllCtrlIDs(m_ctrlIds);
	return TRUE;
}

void CBaseDlg::setDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userId)
{
	if (userId > 0)
	{
		m_userID = userId;
		m_userDevice[m_userID] = di;
		m_currentDevice = di;
	}
}

LRESULT CBaseDlg::OnDeviceChange(WPARAM wParam, LPARAM lParam)
{
	const DeviceInfo* info = reinterpret_cast<DeviceInfo*>(wParam);
	setDeviceInfo(info->deviceInfo, info->userId);
	m_channel = info->channel;
	return Default();
}

void CBaseDlg::CollectAllCtrlIDs(std::unordered_set<int>& ids) const
{
	ids.clear();
	CWnd* pChild = GetWindow(GW_CHILD);   // 第一个子控件
	while (pChild)
	{
		int id = pChild->GetDlgCtrlID();
		if (id != 0)               // 0 表示没 ID，过滤掉
			ids.insert(id);

		pChild = pChild->GetWindow(GW_HWNDNEXT); // 下一个兄弟
	}
}


BEGIN_MESSAGE_MAP(CBaseDlg, CDialog)
	ON_MESSAGE(WM_CUSTOM_EVENT_FROM_PARENT, &CBaseDlg::OnDeviceChange)
END_MESSAGE_MAP()