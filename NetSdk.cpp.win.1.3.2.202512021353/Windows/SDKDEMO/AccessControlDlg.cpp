// CAccessControlDlg.cpp: 实现文件
//

#include "stdafx.h"
#include "SDKDEMO.h"
#include "afxdialogex.h"
#include "AccessControlDlg.h"
#include "Utils.h"
#include <algorithm>


// CAccessControlDlg 对话框


IMPLEMENT_DYNAMIC(CAccessControlDlg, CBaseDlg)

CAccessControlDlg::CAccessControlDlg(CWnd* pParent /*=nullptr*/)
	: CBaseDlg(IDD_ACCESS_CONTROL_DIALOG, pParent)
	, m_startTime(0)
	, m_endTime(0)
{
	// 升序
	m_ipcControlIds = {
		IDC_BUTTON_OPEN_DOOR,
		IDC_EDIT_LOCK,
		IDC_STATIC,
	};
	std::sort(m_ipcControlIds.begin(), m_ipcControlIds.end());
}

CAccessControlDlg::~CAccessControlDlg()
{
}

BOOL CAccessControlDlg::OnInitDialog()
{
	CBaseDlg::OnInitDialog();
	std::vector<std::vector<int>> uiContainer{
		{ IDS_CALL_TYPE, 80},
		{ IDS_INDOOR_STATION_TYPE, 100 },
		{ IDS_DEVICE_NAME, 100 },
		{ IDS_DEVICE_LOCATION, 200 },
		{ IDS_CALL_TIME, 150 },
	};
	m_startTimeCtrl.SetFormat(_T("yyyy-MM-dd HH:mm:ss"));
	m_endTimeCtrl.SetFormat(_T("yyyy-MM-dd HH:mm:ss"));

	SYSTEMTIME st;
	CTime::GetCurrentTime().GetAsSystemTime(st);
	st.wHour = 0;
	st.wSecond = 0;
	st.wMinute = 0;
	m_startTime = CTime(st);
	st.wHour = 23;
	st.wSecond = 59;
	st.wMinute = 59;
	m_endTime = CTime(st);

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		m_callLogTable.InsertColumn(i, text, LVCFMT_LEFT, uiContainer[i][1]);
	}
	m_callLogTable.SetExtendedStyle(m_callLogTable.GetExtendedStyle() | LVS_EX_CHECKBOXES | LVS_EX_GRIDLINES
		| LVS_EX_FULLROWSELECT);
	UpdateData(FALSE);
	return TRUE;
}

void CAccessControlDlg::DoDataExchange(CDataExchange* pDX)
{
	CBaseDlg::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_LIST_CALL_LOG, m_callLogTable);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER_START, m_startTime);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER_END, m_endTime);
	DDX_Control(pDX, IDC_DATETIMEPICKER_START, m_startTimeCtrl);
	DDX_Control(pDX, IDC_DATETIMEPICKER_END, m_endTimeCtrl);
}


BEGIN_MESSAGE_MAP(CAccessControlDlg, CBaseDlg)
	ON_BN_CLICKED(IDC_BUTTON_SEARCH, &CAccessControlDlg::OnBnClickedButtonSearch)
	ON_BN_CLICKED(IDC_BUTTON_OPEN_DOOR, &CAccessControlDlg::OnBnClickedButtonOpenDoor)
END_MESSAGE_MAP()


// CAccessControlDlg 消息处理程序


void CAccessControlDlg::OnBnClickedButtonSearch()
{
	// TODO: 在此添加控件通知处理程序代码
	UpdateData();
	std::unordered_map<unsigned int, std::string> devTypeMap = {
		{(unsigned int)ACCESS_CONTROL_DEVICE_TYPE_INDOOR_MASTER,"Indoor Station"},
		{(unsigned int)ACCESS_CONTROL_DEVICE_TYPE_INDOOR_SLAVE,"Indoor Extension"},
		{(unsigned int)ACCESS_CONTROL_DEVICE_TYPE_OUTDOOR_MASTER,"Main Door Station"},
		{(unsigned int)ACCESS_CONTROL_DEVICE_TYPE_OUTDOOR_SLAVE,"Sub Door Station"},
	};
	CALL_RECORD record[256];
	CALL_RECORD_QUERY_PARAM param = {};
	DD_TIME startTime = { 0 };
	DD_TIME endTime = { 0 };
	startTime.year = m_startTime.GetYear() - 1900;
	startTime.month = m_startTime.GetMonth() - 1;
	startTime.mday = m_startTime.GetDay();
	startTime.hour = m_startTime.GetHour();
	startTime.minute = m_startTime.GetMinute();
	startTime.second = m_startTime.GetSecond();

	endTime.year = m_endTime.GetYear() - 1900;
	endTime.month = m_endTime.GetMonth() - 1;
	endTime.mday = m_endTime.GetDay();
	endTime.hour = m_endTime.GetHour();
	endTime.minute = m_endTime.GetMinute();
	endTime.second = m_endTime.GetSecond();

	param.startTime = startTime;
	param.endTime = endTime;
	param.pageIndex = 1;
	param.pageSize = 20;

	unsigned int num = 0;
	unsigned int totalNum = 0;

	BOOL ret = NET_SDK_GetCallLog(m_userID,param,record,256,num,totalNum);
	if (ret) {
		m_callLogTable.DeleteAllItems();
		for (int i = 0; i < num; i++) {
			
			char szName[512] = { 0 };
			UTF8ToGB(szName, sizeof(szName), record[i].devName, DD_MAX_CAMERA_NAME_BUF_LEN);
			std::string callType = (record[i].callType == (unsigned int)ACCESS_CONTROL_CALL_TYPE_CALL_IN_SUCCESS ||
				record[i].callType == (unsigned int)ACCESS_CONTROL_CALL_TYPE_CALL_IN_TIMEOUT ||
				record[i].callType == (unsigned int)ACCESS_CONTROL_CALL_TYPE_CALL_IN_BREAK) ? "Call In" : "Call Out";
			m_callLogTable.InsertItem(i, callType.c_str());
			m_callLogTable.SetItemText(i, 1, devTypeMap[record[i].devType].c_str());
			m_callLogTable.SetItemText(i, 2, szName);
			m_callLogTable.SetItemText(i, 3, ParseTalkLocation(record[i]).c_str());
			m_callLogTable.SetItemText(i, 4, DDTIME2String(record[i].recordTime).c_str());
		}
	}
	else {
		AfxMessageBox(_T("GetCallLog failed"));
	}
}


std::string CAccessControlDlg::ParseTalkLocation(CALL_RECORD record) {
	bool isIndoorDev = record.devType == (unsigned int)ACCESS_CONTROL_DEVICE_TYPE_INDOOR_MASTER || record.devType == (unsigned int)ACCESS_CONTROL_DEVICE_TYPE_INDOOR_SLAVE;
	std::string locationStr = "";
	// 室内主机、室内从机： 只显示门号（直接显示数字就行了）
	if (isIndoorDev) {
		if (record.devType == (unsigned int)ACCESS_CONTROL_DEVICE_TYPE_INDOOR_MASTER && record.doorStationNo && record.doorStationNo != 0) {
			locationStr += "Room No. " + std::to_string(record.doorStationNo);
		}
		if (record.devType == (unsigned int)ACCESS_CONTROL_DEVICE_TYPE_INDOOR_SLAVE && record.doorStationNo && record.doorStationNo != 0) {
			locationStr +="Indoor Extension No. " + std::to_string(record.doorStationNo);
		}
	}
	else { // 室外主机、室外从机： 显示到楼层，不用显示门号
		if (record.communityNo && record.communityNo != 0) {
			locationStr += std::to_string(record.communityNo) + " Village";
		}
		if (record.sectorNo && record.sectorNo != 0) {
			locationStr += std::to_string(record.sectorNo) + " Phase";
		}
		if (record.buildingNo && record.buildingNo != 0) {
			locationStr += std::to_string(record.buildingNo) + " Building";
		}
		if (record.unitNo && record.unitNo != 0) {
			locationStr += std::to_string(record.unitNo) + " Unit";
		}
		if (record.floorNo && record.floorNo != 0) {
			locationStr += std::to_string(record.floorNo) + " Floor";
		}
	}
	return locationStr;
}

void CAccessControlDlg::SetupUI()
{
	if (!m_currentDevice) {
		return;
	}
	m_callLogTable.DeleteAllItems();

	for (const auto ctrolId : m_ctrlIds) {
		if (m_currentDevice->deviceType == NET_SDK_IPCAMERA) {
			if(std::binary_search(m_ipcControlIds.begin(), m_ipcControlIds.end(), ctrolId))
			{
				GetDlgItem(ctrolId)->ShowWindow(SW_SHOW);
			}
			else {
				GetDlgItem(ctrolId)->ShowWindow(SW_HIDE);
			}
		}
		else {
			GetDlgItem(ctrolId)->ShowWindow(SW_SHOW);
		}
	}

}

void CAccessControlDlg::OnBnClickedButtonOpenDoor()
{
	// TODO: 在此添加控件通知处理程序代码
	LONG lock_index = GetDlgItemInt(IDC_EDIT_LOCK);
	UNLOCK_PARAM param = {lock_index};
	auto ret = NET_SDK_UnlockAccessControlEx(m_userID, m_channel, param);
	if (!ret) {
		AfxMessageBox(_T("Open Door Failed"));
	}
}

LRESULT CAccessControlDlg::OnDeviceChange(WPARAM wParam, LPARAM lParam)
{
	CBaseDlg::OnDeviceChange(wParam, lParam);
	SetupUI();
	return 0;
}
