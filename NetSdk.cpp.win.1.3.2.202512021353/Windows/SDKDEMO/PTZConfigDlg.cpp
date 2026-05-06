#include "stdafx.h"
#include "SDKDEMO.h"
#include "afxdialogex.h"
#include "PTZConfigDlg.h"
#include "strdef.h"
#include <sstream> 


IMPLEMENT_DYNAMIC(PTZConfigDlg, CDialogEx)

PTZConfigDlg::PTZConfigDlg(CWnd* pParent /*=nullptr*/)
	: CDialogEx(IDD_PTZCONFIG_DIALOG, pParent)
{
}

PTZConfigDlg::~PTZConfigDlg()
{
}

BOOL PTZConfigDlg::OnInitDialog()
{	
	CDialogEx::OnInitDialog();
	CString text1, text2;
	text1.LoadStringA(IDS_PRESET);
	text2.LoadStringA(IDS_CURISE);
	m_tab.InsertItem(0, text1);
	m_tab.InsertItem(1, text2);
	CComboBox* pChannelBox = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_PTZ_CHANNEL));
	if (m_deviceInfo->deviceType == NET_SDK_NVR || m_deviceInfo->deviceType == NET_SDK_DVR || m_deviceInfo->deviceType == NET_SDK_N_DVR) {
		int num = 0;
		NVRChlListStruct item;
		memset(item.chlList, 0, sizeof(item.chlList));
		NET_SDK_QueryOnlineChlList(m_userId, &item, &num);
		for (int i = 0; i < num; i++) {
			const char* chlId = item.chlList[i];
			CString channel;
			channel.Format("channel %d", GetGuidFromString(chlId).Data1);
			pChannelBox->AddString(channel);
		}
		
		if (num>0)
		{
			pChannelBox->SetCurSel(0);
			m_channel = GetGuidFromString(item.chlList[0]).Data1 - 1;
		}
	}
	else {

		GetDlgItem(IDC_STATIC_PTZ_CHANNEL)->ShowWindow(SW_HIDE);
		pChannelBox->ShowWindow(SW_HIDE);
	}


	InitPresetList();
	return 0;
}

void PTZConfigDlg::InitData(LONG userid, LONG channel, NET_SDK_DEVICEINFO* di)
{
	m_userId = userid;
	m_channel = channel;
	m_deviceInfo = di;
}

void PTZConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_TAB_PTZ, m_tab);
	DDX_Control(pDX, IDC_LIST_PTZ, m_resultList);
	DDX_Control(pDX, IDC_LIST_CRUISE_POINT, m_cruisePointResultList);

}


BEGIN_MESSAGE_MAP(PTZConfigDlg, CDialogEx)
	ON_NOTIFY(TCN_SELCHANGE, IDC_TAB_PTZ, &PTZConfigDlg::OnTcnSelchangeTabPtz)
	ON_NOTIFY(NM_CLICK, IDC_LIST_PTZ, &PTZConfigDlg::OnListCtrlClick)
	ON_CBN_SELCHANGE(IDC_PTZ_CHANNEL, &PTZConfigDlg::OnCbnSelchangePtzChannel)
END_MESSAGE_MAP()



void PTZConfigDlg::OnTcnSelchangeTabPtz(NMHDR* pNMHDR, LRESULT* pResult)
{
	*pResult = 0;
	m_resultList.DeleteAllItems();
	const int colCount = m_resultList.GetHeaderCtrl()->GetItemCount();
	for (int i = 0; i < colCount; i++)
	{
		m_resultList.DeleteColumn(0);
	}

	const int sel = m_tab.GetCurSel();

	switch (sel)
	{
	case 0:
		InitPresetList();
		break;
	case 1:
		InitCruisetList();
		break;
	default:
		break;
	}
}

void PTZConfigDlg::OnListCtrlClick(NMHDR* pNMHDR, LRESULT* pResult)
{
	const int sel = m_tab.GetCurSel();
	if (sel == 1) {
		int index = m_resultList.GetNextItem(-1, LVNI_ALL | LVNI_SELECTED);
		TRACE("index: %d\n", index);
		if (index >= 0) {
			DD_CH_CRUISE cruise = m_cruise[index];
			GetCruisePoint(cruise);
		}
		else {
			GetDlgItem(IDC_GROUP_CRUISE_POINT)->ShowWindow(SW_HIDE);
			m_cruisePointResultList.ShowWindow(SW_HIDE);
		}
	}
}

void PTZConfigDlg::InitPresetList()
{
	m_cruisePointResultList.ShowWindow(SW_HIDE);
	GetDlgItem(IDC_GROUP_CRUISE_POINT)->ShowWindow(SW_HIDE);
	m_resultList.SetExtendedStyle(m_resultList.GetExtendedStyle() | LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_resultList.InsertColumn(0, "ID");
	m_resultList.InsertColumn(1, "Preset Name");
	m_resultList.SetColumnWidth(0, 50);
	m_resultList.SetColumnWidth(1, 100);
	GetPreset();
}

void PTZConfigDlg::InitCruisetList()
{
	m_cruisePointResultList.ShowWindow(SW_HIDE);
	GetDlgItem(IDC_GROUP_CRUISE_POINT)->ShowWindow(SW_HIDE);
	m_resultList.SetExtendedStyle(m_resultList.GetExtendedStyle() | LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_resultList.InsertColumn(0, "ID");
	m_resultList.InsertColumn(1, "Cruise Name");
	m_resultList.SetColumnWidth(0, 50);
	m_resultList.SetColumnWidth(1, 100);

	GetCruise();
}

void PTZConfigDlg::GetPreset()
{
	
	DWORD length = 0;
	const BOOL ret = NET_SDK_GetPTZConfig(m_userId, m_channel, DD_PTZ_CONFIG_PRESET, NULL, 0, m_preset, sizeof(m_preset), &length);
	if (!ret)
	{
		AfxMessageBox("DD_PTZ_CONFIG_PRESET fail");
	}
	else {
		const int presetNumber = length / sizeof(DD_PTZ_PRESET_CONFIG_Ex);
		TRACE("number:%d\n", presetNumber);
		CString presetIndex;
		for (int i = 0; i < presetNumber; i++) {
			presetIndex.Format(_T("%d"), m_preset[i].presetIndex);
			m_resultList.InsertItem(i, presetIndex);
			m_resultList.SetItemText(i, 1, (char*)m_preset[i].presetName);
		}
	}
}

void PTZConfigDlg::GetCruise()
{

	DWORD length = 0;
	const BOOL ret = NET_SDK_GetPTZConfig(m_userId, m_channel, DD_PTZ_CONFIG_CRUISE, NULL, 0, m_cruise, sizeof(m_cruise), &length);
	if (!ret)
	{
		AfxMessageBox("DD_PTZ_CONFIG_CRUISE fail");
	}
	else {
		const int number = length / sizeof(DD_CH_CRUISE);
		TRACE("number:%d\n", number);
		CString cruiseIndex;
		for (int i = 0; i < number; i++) {
			cruiseIndex.Format(_T("%d"), m_cruise[i].cruiseIndex);
			m_resultList.InsertItem(i, cruiseIndex);
			m_resultList.SetItemText(i, 1, (char*)m_cruise[i].cruiseName);
		}
	}
}

void PTZConfigDlg::GetCruisePoint(DD_CH_CRUISE cruise)
{
	m_cruisePointResultList.DeleteAllItems();
	const int colCount = m_cruisePointResultList.GetHeaderCtrl()->GetItemCount();
	for (int i = 0; i < colCount; i++)
	{
		m_cruisePointResultList.DeleteColumn(0);
	}
	m_cruisePointResultList.SetExtendedStyle(m_resultList.GetExtendedStyle() | LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_cruisePointResultList.InsertColumn(0, "Preset ID");
	m_cruisePointResultList.InsertColumn(1, "Speed");
	m_cruisePointResultList.InsertColumn(2, "Time");
	m_cruisePointResultList.SetColumnWidth(0, 80);
	m_cruisePointResultList.SetColumnWidth(1, 50);
	m_cruisePointResultList.SetColumnWidth(2, 50);
	m_cruisePointResultList.ShowWindow(SW_SHOW);

	CString cruiseName(cruise.cruiseName);
	GetDlgItem(IDC_GROUP_CRUISE_POINT)->SetWindowTextA(cruiseName);
	GetDlgItem(IDC_GROUP_CRUISE_POINT)->ShowWindow(SW_SHOW);


	DWORD length;
	DD_CRUISE_POINT_INFO sCruisePoint[360];
	const BOOL ret = NET_SDK_GetPTZConfig(m_userId, m_channel, DD_PTZ_CONFIG_CRUISE_POINT, &cruise.cruiseIndex, sizeof(cruise.cruiseIndex), sCruisePoint, 128 * sizeof(DD_CRUISE_POINT_INFO), &length);
	
	if (!ret)
	{
		AfxMessageBox("DD_PTZ_CONFIG_CRUISE_POINT fail");
	}
	else {
		const unsigned int pointNumber = length / sizeof(DD_CRUISE_POINT_INFO);
		CString presetIndex, dwellTime, dwellSpeed;
		for (int idx = 0; idx < pointNumber; idx++) {
			presetIndex.Format(_T("%d"), sCruisePoint[idx].presetIndex);
			dwellTime.Format(_T("%d"), sCruisePoint[idx].dwellTime);
			dwellSpeed.Format(_T("%d"), sCruisePoint[idx].dwellSpeed);
			m_cruisePointResultList.InsertItem(idx, presetIndex);
			m_cruisePointResultList.SetItemText(idx, 1, dwellSpeed);
			m_cruisePointResultList.SetItemText(idx, 2, dwellTime);
		}
	}
}


void PTZConfigDlg::OnCbnSelchangePtzChannel()
{
	CComboBox *pChannelBox = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_PTZ_CHANNEL));
	const int index = pChannelBox->GetCurSel();
	if (index >= 0) {
		CString channelText;
		pChannelBox->GetLBText(index,channelText);
		channelText.Replace(_T("channel "), _T(""));
		m_channel = atoi(channelText.GetBuffer()) -1;
		TRACE("channel:%d", m_channel);

		m_resultList.DeleteAllItems();
		const int colCount = m_resultList.GetHeaderCtrl()->GetItemCount();
		for (int i = 0; i < colCount; i++)
		{
			m_resultList.DeleteColumn(0);
		}

		const int sel = m_tab.GetCurSel();

		switch (sel)
		{
		case 0:
			InitPresetList();
			break;
		case 1:
			InitCruisetList();
			break;
		default:
			break;
		}
	}
	
}

GUID PTZConfigDlg::GetGuidFromString(const char* pGUIDStr)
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