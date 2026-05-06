#include "stdafx.h"
#include "SDKDEMO.h"
#include "afxdialogex.h"
#include "CNvrChannelDlg.h"
#include "resource.h"
#include "strdef.h"
#include <map>
#include <vector>
#include "ConfigDlg.h"
#include <sstream>


IMPLEMENT_DYNAMIC(CNvrChannelDlg, CDialog)

CNvrChannelDlg::CNvrChannelDlg(CWnd* pParent /*=nullptr*/)
	: CDialog(IDD_NVR_CHL_DIALOG, pParent)
{

}

CNvrChannelDlg::~CNvrChannelDlg()
{
}

void CNvrChannelDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_LIST_CHANNEl, m_resultList);
	DDX_Control(pDX, IDC_LIST_RECORD_STATUS, m_recordList);
}


BEGIN_MESSAGE_MAP(CNvrChannelDlg, CDialog)
	ON_BN_CLICKED(IDC_REFRESH_BUTTON, &CNvrChannelDlg::OnBnClickedRefreshButton)
	ON_BN_CLICKED(IDC_REFRESH_RECORD_STATUS, &CNvrChannelDlg::OnBnClickedRefreshRecordStatus)
END_MESSAGE_MAP()



void CNvrChannelDlg::OnBnClickedRefreshButton()
{
	getChannelList();
}

BOOL CNvrChannelDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	InitText();
	return 0;
}

void CNvrChannelDlg::InitText()
{
	std::vector<std::vector<int>> uiContainer{
		{IDS_ONLINE_DEVICE, IDC_STATIC_ONLINE_DEVICE},
		{ IDS_REFRESH, IDC_REFRESH_BUTTON },
		{ IDS_RECORD_STATUS, IDC_STATIC_STATUS },
		{ IDS_REFRESH, IDC_REFRESH_RECORD_STATUS },
	};

	std::vector<std::vector<int>> uiContainer1{
		{ IDS_CHANNEL, 50},
		{ IDS_SOFTWARE_VERSION, 100 },
		{ IDS_PRODUCT_TYPE, 100 },
		{ IDS_SUPPORT_SOFT_ENCRYPT, 100 },
		{ IDS_DETAIL_SOFTWARE_VERSION, 100 },
		{ IDS_MAC_ADDRESS, 130 },
	};

	std::vector<std::vector<int>> uiContainer2{
		{ IDS_CHANNEL, 50},
		{ IDS_DEVICE_NAME, 100 },
		{ IDS_RECORD_STATUS, 70 },
		{ IDS_STREAM_TYPE, 70 },
		{ IDS_FREAME_RATE, 70 },
		{ IDS_BIT_TYPE, 70 },
		{ IDS_LEVEL, 60 },
		{ IDS_QUALITY, 90 },
		{ IDS_RESOLUTION, 90 },
		{ IDS_RECORD_TYPE, 150 },
	};

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		SetDlgItemTextA(uiContainer[i][1], text);
	}

	// online channel
	for (size_t i = 0; i < uiContainer1.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer1[i][0]);
		m_resultList.InsertColumn(i, text, LVCFMT_LEFT, uiContainer1[i][1]);
	}
	m_resultList.SetExtendedStyle(m_resultList.GetExtendedStyle() | LVS_EX_CHECKBOXES | LVS_EX_GRIDLINES
		| LVS_EX_FULLROWSELECT);

	// recording state
	for (size_t i = 0; i < uiContainer2.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer2[i][0]);
		m_recordList.InsertColumn(i, text, LVCFMT_LEFT, uiContainer2[i][1]);
	}
	m_recordList.SetExtendedStyle(m_recordList.GetExtendedStyle() | LVS_EX_CHECKBOXES | LVS_EX_GRIDLINES
		| LVS_EX_FULLROWSELECT);

}

void CNvrChannelDlg::getChannelList()
{
	m_resultList.DeleteAllItems();
	// Get the list of online channels
	NVRChlListStruct item;
	NET_SDK_IPC_DEVICE_INFO deviceIPCInfo[128] = { 0 };
	memset(item.chlList, 0, sizeof(item.chlList));

	int num = 0;
	LONG ipcNum = 0;
	NET_SDK_QueryOnlineChlList(m_userID, &item, &num);
	NET_SDK_GetDeviceIPCInfo(m_userID, deviceIPCInfo, sizeof(deviceIPCInfo), &ipcNum);

	

	if (num>0) {
		for (int i = 0; i < num; i++)
		{
			// Get individual channel information
			const char* chlId = item.chlList[i];
			NVRChlInfoStruct ipcChlInfo;
			memset(&ipcChlInfo, 0, sizeof(NVRChlInfoStruct));
			BOOL isOk = NET_SDK_GetNvrChlInfo(m_userID, chlId, &ipcChlInfo);
			int channel = GetGuidFromString(chlId).Data1;

			CString chnnelId;
			chnnelId.Format(_T("%d"), channel);
			if (isOk) {
				CString productType, softwareVersion;
				
				productType.Format(_T("%d"), ipcChlInfo.productType);
				softwareVersion.Format(_T("%d"), ipcChlInfo.softwareVersion);
				m_resultList.InsertItem(i, chnnelId);
				m_resultList.SetItemText(i, 1, softwareVersion);
				m_resultList.SetItemText(i, 2, productType);
				m_resultList.SetItemText(i, 3, ipcChlInfo.supportSoftEncrypt?"TRUE":"FALSE");
				m_resultList.SetItemText(i, 4, ipcChlInfo.detailedSoftwareVersion);
				m_resultList.SetItemText(i, 5, ipcChlInfo.mac);
			}else {

				m_resultList.InsertItem(i, chnnelId);
				m_resultList.SetItemText(i, 1, "");
				m_resultList.SetItemText(i, 2, "");
				m_resultList.SetItemText(i, 3, "");
				m_resultList.SetItemText(i, 4, "");
				m_resultList.SetItemText(i, 5, "");
			}
		}
	
	}
}

void CNvrChannelDlg::setDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userId)
{
	m_deviceInfo = di;
	if (userId >= 0)
	{
		m_userID = userId;
	}
}


GUID CNvrChannelDlg::GetGuidFromString(const char* pGUIDStr)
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

void CNvrChannelDlg::OnBnClickedRefreshRecordStatus()
{
	getRecordStatus();
}


void CNvrChannelDlg::getRecordStatus() {
	m_recordList.DeleteAllItems();
	// get device record status.
	NET_SDK_RECORD_STATUS_EX deviceRecordStatus[128] = { 0 };
	LONG statusNum = NET_SDK_GetRecordStatusEx(m_userID, deviceRecordStatus, 256);

	if (statusNum > 0) {
		for (int i = 0; i < statusNum; i++) {

			CString chnnelId, frameRate, quality, recordStatus, streamType, bitType;
			chnnelId.Format(_T("%d"), deviceRecordStatus[i].dwChannel + 1);
			frameRate.Format(_T("%d"), deviceRecordStatus[i].dwFrameRate);
			quality.Format(_T("%dKbps"), deviceRecordStatus[i].dwQuality);

			if (deviceRecordStatus[i].dwStreamType == NET_SDK_MAIN_STREAM) {
				streamType = "main stream";
			}
			else if (deviceRecordStatus[i].dwStreamType == NET_SDK_SUB_STREAM) {
				streamType = "sub stream";
			}
			else if (deviceRecordStatus[i].dwStreamType == NET_SDK_THIRD_STREAM) {
				streamType = "third stream";
			}
			else {
				streamType = "fourth stream";
			}

			if (deviceRecordStatus[i].dwBitType == DD_VIDEO_ENCODE_MODE_CBR) {
				bitType = "CBR";
			}
			else {
				bitType = "VBR";
			}


			switch (deviceRecordStatus[i].dwRecordStatus) {
			case DD_RECORD_STATUS_ON:
				recordStatus = "on";
				break;
			case DD_RECORD_STATUS_OFF:
				recordStatus = "off";
				break;
			default:
				recordStatus = "abnormal";
			}
			char szName[512] = { 0 };
			UTF8ToGB(szName, sizeof(szName), deviceRecordStatus[i].deviceName, DD_MAX_CAMERA_NAME_BUF_LEN);

			m_recordList.InsertItem(i, chnnelId);
			m_recordList.SetItemText(i, 1, szName);
			m_recordList.SetItemText(i, 2, recordStatus);
			m_recordList.SetItemText(i, 3, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF ? "--" : streamType);
			m_recordList.SetItemText(i, 4, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF ? "--" : frameRate);
			m_recordList.SetItemText(i, 5, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF ? "--" : bitType);
			m_recordList.SetItemText(i, 6, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF? "--" : GetLevel(deviceRecordStatus[i].dwLevel));
			m_recordList.SetItemText(i, 7, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF ? "--" : quality);
			m_recordList.SetItemText(i, 8, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF ? "--" : GetResolution(deviceRecordStatus[i].dwResolution));
			m_recordList.SetItemText(i, 9, deviceRecordStatus[i].dwRecordStatus == DD_RECORD_STATUS_OFF ? "--" : GetRecordType(deviceRecordStatus[i].dwRecordType));

		}
	}
}

CString CNvrChannelDlg::GetResolution(UINT32 dwResolution) {

	std::ostringstream ss;

	ss << static_cast<uint16_t>((dwResolution >> 16) & 0xFFFF) << "x" << static_cast<uint16_t>(dwResolution & 0xFFFF);

	return ss.str().c_str();
}

CString CNvrChannelDlg::GetLevel(UINT32 dwLevel) {
	std::map<UINT32,CString> levelMap;
	levelMap[DD_IMAGE_QUALITY_LOWEST] = "lowest";
	levelMap[DD_IMAGE_QUALITY_LOWER] = "lower";
	levelMap[DD_IMAGE_QUALITY_LOW] = "low";
	levelMap[DD_IMAGE_QUALITY_MEDIUM] = "medium";
	levelMap[DD_IMAGE_QUALITY_HEIGHTER] = "higher";
	levelMap[DD_IMAGE_QUALITY_HEIGHTEST] = "highest";

	return levelMap[dwLevel];
}

CString CNvrChannelDlg::GetRecordType(UINT32 dwRecordTyep) {
	DD_RECORD_TYPE rts[] = {
							DD_RECORD_TYPE_MANUAL,
							DD_RECORD_TYPE_SCHEDULE,
							DD_RECORD_TYPE_MOTION,
							DD_RECORD_TYPE_SENSOR,
							DD_RECORD_TYPE_GSENSOR,
							DD_RECORD_TYPE_PERSON_PERIMETER,
							DD_RECORD_TYPE_OVERSPEED,
							DD_RECORD_TYPE_OVERBOUND,
							DD_RECORD_TYPE_POS,
							DD_RECORD_TYPE_SMART_MOTION,
							DD_RECORD_TYPE_INTELLIGENT, };

	std::map<DD_RECORD_TYPE, const char*> recordType;

	recordType[DD_RECORD_TYPE_MANUAL] = "manual";
	recordType[DD_RECORD_TYPE_SCHEDULE] = "shedule";
	recordType[DD_RECORD_TYPE_MOTION] = "motion";
	recordType[DD_RECORD_TYPE_SENSOR] = "sensor";
	recordType[DD_RECORD_TYPE_GSENSOR] = "behavior";
	recordType[DD_RECORD_TYPE_OVERSPEED] = "overspeed";
	recordType[DD_RECORD_TYPE_OVERBOUND] = "overbound";
	recordType[DD_RECORD_TYPE_POS] = "pos";
	recordType[DD_RECORD_TYPE_INTELLIGENT] = "intelligent";


	CString recordTypes;
	for (int i = 0; i < sizeof(rts) / sizeof(rts[0]); i++){
		if ((dwRecordTyep & rts[i]) != 0) {
			if (recordTypes.IsEmpty()) {
				recordTypes = CString(recordType[rts[i]]);
			}
			else {
				recordTypes += " | " + CString(recordType[rts[i]]);
			}
		}
	}
	return recordTypes;
}

void  CNvrChannelDlg::initData() {
	getChannelList();
	getRecordStatus();

}