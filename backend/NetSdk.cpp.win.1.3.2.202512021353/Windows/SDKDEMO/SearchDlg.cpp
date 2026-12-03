#include "stdafx.h"
#include "SDKDEMO.h"
#include "SearchDlg.h"
#include "FolderDialog.h"
#include "BackupDlg.h"
#include "PlayBackDlg.h"
#include "strdef.h"
#include <vector>
#include "SDKDEMODlg.h"
#include "ConfigDlg.h"

IMPLEMENT_DYNAMIC(CSearchDlg, CDialog)

CSearchDlg::CSearchDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSearchDlg::IDD, pParent)
	, m_chnn(0)
	, m_searchDate(0)
	, m_backPath(_T("D:\\"))
{
	m_streamType = 1;
	m_eventType = DD_RECORD_TYPE_MOTION;
	m_pBackDlg = new CBackupDlg;
	m_deviceInfo = NULL;
}

CSearchDlg::~CSearchDlg()
{
	listPlaybackDlgIter it = m_listPlaybackDlg.begin();
	for (; it != m_listPlaybackDlg.end(); it++)
	{
		CPlayBackDlg *pDlg = reinterpret_cast<CPlayBackDlg*>(*it);
		if (pDlg)
		{
			delete pDlg;
			pDlg = NULL;
		}
	}
	m_listPlaybackDlg.clear();
	if (m_pBackDlg)
	{
		delete m_pBackDlg;
		m_pBackDlg = NULL;
	}
}

void CSearchDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_TAB_SEARCHTYPE, m_searchType);
	DDX_Control(pDX, IDC_LIST_RESULT, m_resultList);
	DDX_DateTimeCtrl(pDX, IDC_DATETIMEPICKER_DATE, m_searchDate);
	DDX_Text(pDX, IDC_EDIT_BACKUP_PATH, m_backPath);
	DDX_Control(pDX, IDC_LIST_DISKRECDATE, m_listDiskRecDate);
	DDX_Control(pDX, IDC_CHANNEL, m_recordeDevice);
}


BEGIN_MESSAGE_MAP(CSearchDlg, CDialog)
	ON_BN_CLICKED(IDOK, &CSearchDlg::OnBnClickedOk)
	ON_BN_CLICKED(IDCANCEL, &CSearchDlg::OnBnClickedCancel)
	ON_NOTIFY(TCN_SELCHANGE, IDC_TAB_SEARCHTYPE, &CSearchDlg::OnTcnSelchangeTabSearchtype)
	ON_BN_CLICKED(IDC_BUTTON_SEARCH, &CSearchDlg::OnBnClickedButtonSearch)
	ON_BN_CLICKED(IDC_BUTTON_LOCK, &CSearchDlg::OnBnClickedButtonLock)
	ON_BN_CLICKED(IDC_BUTTON_UNLOCK, &CSearchDlg::OnBnClickedButtonUnlock)
	ON_BN_CLICKED(IDC_BUTTON_DELETE, &CSearchDlg::OnBnClickedButtonDelete)
	ON_BN_CLICKED(IDC_BUTTON_BACKUP, &CSearchDlg::OnBnClickedButtonBackup)
	ON_BN_CLICKED(IDC_BUTTON_BROWSER, &CSearchDlg::OnBnClickedButtonBrowser)
	ON_BN_CLICKED(IDC_RADIO1, &CSearchDlg::OnBnClickedRadioEventtype)
	ON_BN_CLICKED(IDC_RADIO2, &CSearchDlg::OnBnClickedRadioEventtype)
	ON_BN_CLICKED(IDC_RADIO3, &CSearchDlg::OnBnClickedRadioEventtype)
	ON_BN_CLICKED(IDC_RADIO4, &CSearchDlg::OnBnClickedRadioEventtype)
	ON_BN_CLICKED(IDC_RADIO5, &CSearchDlg::OnBnClickedRadioEventtype)
	ON_NOTIFY(NM_DBLCLK, IDC_LIST_RESULT, &CSearchDlg::OnNMDblclkListResult)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_LIST_RESULT, &CSearchDlg::OnNMCustomdraw)

	ON_BN_CLICKED(IDC_RADIO_MAIN, &CSearchDlg::OnBnClickedRadioStream)
	ON_BN_CLICKED(IDC_RADIO_SUB, &CSearchDlg::OnBnClickedRadioStream)
	ON_BN_CLICKED(IDC_BUTTON_SAVETOUSB, &CSearchDlg::OnBnClickedButtonSavetousb)
	ON_BN_CLICKED(IDC_BUTTON_GET_SAVEUSB_PROCESS, &CSearchDlg::OnBnClickedButtonGetSaveusbProcess)
	ON_BN_CLICKED(IDC_BUTTON_GETDISK_RECDATE, &CSearchDlg::OnBnClickedButtonGetdiskRecdate)
	ON_BN_CLICKED(IDC_BUTTON_SEARCH, &CSearchDlg::OnBnClickedButtonSearch)
	ON_BN_CLICKED(IDC_RADIO_AVI, &CSearchDlg::OnBnClickedRadioAvi)
	ON_BN_CLICKED(IDC_RADIO_Private, &CSearchDlg::OnBnClickedRadioPrivate)
	ON_MESSAGE(WM_CUSTOM_EVENT_FROM_PARENT, &CSearchDlg::OnDeviceChange)
	ON_BN_CLICKED(IDC_RADIOPrivateRec, &CSearchDlg::OnBnClickedRadioPrivate)
	ON_BN_CLICKED(IDC_RADIOAVIRec, &CSearchDlg::OnBnClickedRadioAvi)
END_MESSAGE_MAP()


void CSearchDlg::OnBnClickedOk()
{
	//OnOK();
}

void CSearchDlg::OnBnClickedCancel()
{
	//OnCancel();
}

BOOL CSearchDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	
	InitText();
	((CButton*)GetDlgItem(IDC_RADIO1))->SetCheck(BST_CHECKED);

	if (m_deviceInfo)
	{
		CButton* btn = (CButton*)GetDlgItem(IDC_BUTTON_DELETE);
		btn->EnableWindow(m_deviceInfo->deviceType == NET_SDK_DVR);
	}

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CSearchDlg::GetRecordDevice()
{

	NET_SDK_RECORD_DEVICE recordDevices[256] = {};
	unsigned int m_recordDeviceNum = NET_SDK_GetRecordDevice(m_userID, recordDevices,256);
	m_recordeDevice.ResetContent();
	m_resultList.DeleteAllItems();
	if (m_recordDeviceNum > 0) {
		for (int i = 0; i < m_recordDeviceNum; i++) {
			char deviceName[512] = { 0 };
			UTF8ToGB(deviceName, sizeof(deviceName), recordDevices[i].deviceName, DD_MAX_CAMERA_NAME_BUF_LEN);
			CString CdeviceName;
			CdeviceName.Format("%s(%d)", deviceName,recordDevices[i].nodeChlID.Data1 - 1);
			m_recordeDevice.InsertString(i, CdeviceName);
			m_recordDevices[i] = recordDevices[i].nodeChlID.Data1 -1;
		}
		m_recordeDevice.SetCurSel(0);
	}
	else {
		for (int i = 0; i < m_deviceInfo->videoInputNum; i++) {
			CString iStr;
			iStr.Format("Channel:%d", i + 1);
			m_recordeDevice.InsertString(i, iStr);
			m_recordDevices[i] = i;
		}
	}
}

void CSearchDlg::InitText()
{
	std::vector<std::vector<int>> uiContainer{
		{IDS_SEARCH, IDC_BUTTON_SEARCH},
		{ IDS_LOCK,IDC_BUTTON_LOCK },
		{ IDS_UNLOCK,IDC_BUTTON_UNLOCK },
		{ IDS_DELETE,IDC_BUTTON_DELETE },
		{ IDS_MOTION,IDC_RADIO1 },
		{ IDS_SENSOR,IDC_RADIO2 },
		{ IDS_MANUAL_RECORD,IDC_RADIO3},
		{ IDS_NORMAL,IDC_RADIO4 },
		{ IDS_ALL,IDC_RADIO5 },
		{ IDS_SAVE_PATH,IDC_STATIC_BACKUP },
		{ IDS_BROWSE,IDC_BUTTON_BROWSER },
		{ IDS_BACKUP,IDC_BUTTON_BACKUP },
		{ IDS_MAIN,IDC_RADIO_MAIN },
		{ IDS_SUB,IDC_RADIO_SUB },
		{ IDS_SAVE_TO_USB,IDC_BUTTON_SAVETOUSB },
		{ IDS_GET_SAVE_TO_USB_PROCESS,IDC_BUTTON_GET_SAVEUSB_PROCESS },
		{ IDS_GET_RECORD_DAYS,IDC_BUTTON_GETDISK_RECDATE },
		{ IDS_RECORDING_DAYS,IDC_STATIC_DISKRECDATE },
		{ IDS_PRIVATE_REC,IDC_RADIOPrivateRec },
		{ IDS_AVI_REC_RADIO,IDC_RADIOAVIRec },
		{ IDS_STATIC_REC_FORMAT,IDC_STATIC_REC_FORMAT },
		{ IDS_DEVICE,IDC_STATIC_DEVICE },
	
	};

	std::vector<int> container1{
		IDS_FILE, IDS_EVENT,
			IDS_TIME, IDS_DATE,
			IDS_PICTURE};
	std::vector<int> container2{
		IDS_NUMBER, IDS_SIZE,
			IDS_RECORDING_DAYS};

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		SetDlgItemTextA(uiContainer[i][1], text);
	}


	for (int i = 0; i < container1.size(); i++) {
		CString text1;
		text1.LoadStringA(container1[i]);
		m_searchType.InsertItem(i, text1);
	}

	

	LRESULT result;
	m_searchDate = CTime::GetCurrentTime();
	UpdateData(FALSE);
	OnTcnSelchangeTabSearchtype(NULL, &result);
	OnBnClickedRadioEventtype();

	((CButton*)GetDlgItem(IDC_RADIO_MAIN))->SetCheck(true);
	OnBnClickedRadioStream();

	for (int i = 0; i < container2.size(); i++) {
		CString text2;
		text2.LoadStringA(container2[i]);
		m_listDiskRecDate.InsertColumn(i, text2);
	}

	m_listDiskRecDate.SetColumnWidth(0, 50);
	m_listDiskRecDate.SetColumnWidth(1, 70);
	m_listDiskRecDate.SetColumnWidth(2, 200);

	m_listDiskRecDate.SetExtendedStyle(m_listDiskRecDate.GetExtendedStyle() | LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);




}

BOOL CSearchDlg::ShowWindow(int nCmdShow)
{
	
	BOOL ret = CDialog::ShowWindow(nCmdShow);
	AfxBeginThread(GetRecordDeviceThread, this);
	return ret;

}

 UINT CSearchDlg::GetRecordDeviceThread(LPVOID pParam) {

	 CSearchDlg* pThis = (CSearchDlg*)pParam;
	if (pThis) {
		pThis->GetRecordDevice();
	}

	return 0;
}

void CSearchDlg::SetDeviceInfo( NET_SDK_DEVICEINFO* di, LONG userId )
{
	m_deviceInfo = di;

	if (userId >= 0)
	{
		m_userID = userId;
	}

}

void CSearchDlg::OnTcnSelchangeTabSearchtype(NMHDR *pNMHDR, LRESULT *pResult)
{
	m_resultList.DeleteAllItems();
	m_fileList.RemoveAll();
	m_eventList.RemoveAll();
	m_picList.RemoveAll();
	int   colCount   =   m_resultList.GetHeaderCtrl()-> GetItemCount();
	for(int i=0;   i <colCount;   i++)
	{
		m_resultList.DeleteColumn(0);
	}
	int sel = m_searchType.GetCurSel();

	if (sel == 0)
	{
		m_resultList.SetExtendedStyle(m_resultList.GetExtendedStyle() | LVS_EX_CHECKBOXES | LVS_EX_GRIDLINES
			| LVS_EX_FULLROWSELECT);

		std::vector<int> container{
			IDS_SELECT, IDS_CHANNEL,
				IDS_START_TIME,IDS_STOP_TIME,IDS_STATUS};

		for (size_t i = 0; i < container.size(); ++i) {

			CString text;
			text.LoadStringA(container[i]);
			m_resultList.InsertColumn(i, text);
		}
		m_resultList.SetColumnWidth(0, 50);
		m_resultList.SetColumnWidth(1, 50);
		m_resultList.SetColumnWidth(2, 140);
		m_resultList.SetColumnWidth(3, 140);
		m_resultList.SetColumnWidth(4, 50);
	
	}
	else if (sel == 1)
	{
		m_resultList.SetExtendedStyle((m_resultList.GetExtendedStyle() & (~LVS_EX_CHECKBOXES)) | LVS_EX_GRIDLINES
			| LVS_EX_FULLROWSELECT );

		std::vector<int> container{
			IDS_CHANNEL,
			IDS_START_TIME, IDS_STOP_TIME, IDS_TYPE};

		for (size_t i = 0; i < container.size(); ++i) {

			CString text;
			text.LoadStringA(container[i]);
			m_resultList.InsertColumn(i, text);
		}

		m_resultList.SetColumnWidth(0, 50);
		m_resultList.SetColumnWidth(1, 140);
		m_resultList.SetColumnWidth(2, 140);
		m_resultList.SetColumnWidth(3, 100);
	}
	else if (sel == 2)
	{
		m_resultList.SetExtendedStyle((m_resultList.GetExtendedStyle() & (~LVS_EX_CHECKBOXES)) | LVS_EX_GRIDLINES
			| LVS_EX_FULLROWSELECT );

		std::vector<int> container{
			IDS_CHANNEL,
				IDS_START_TIME, IDS_STOP_TIME};

		for (size_t i = 0; i < container.size(); ++i) {

			CString text;
			text.LoadStringA(container[i]);
			m_resultList.InsertColumn(i, text);
		}
		m_resultList.SetColumnWidth(0, 100);
		m_resultList.SetColumnWidth(1, 160);
		m_resultList.SetColumnWidth(2, 160);
	}
	else if (sel == 3)
	{
		m_resultList.SetExtendedStyle((m_resultList.GetExtendedStyle() & (~LVS_EX_CHECKBOXES)) | LVS_EX_GRIDLINES
			| LVS_EX_FULLROWSELECT );

		std::vector<int> container{
			IDS_YEAR,
				IDS_MONTH, IDS_DAY};

		for (size_t i = 0; i < container.size(); ++i) {

			CString text;
			text.LoadStringA(container[i]);
			m_resultList.InsertColumn(i, text);
		}
		m_resultList.SetColumnWidth(0, 100);
		m_resultList.SetColumnWidth(1, 160);
		m_resultList.SetColumnWidth(2, 160);
	}
	else if(sel == 4)
	{
		m_resultList.SetExtendedStyle((m_resultList.GetExtendedStyle() & (~LVS_EX_CHECKBOXES)) | LVS_EX_GRIDLINES
			| LVS_EX_FULLROWSELECT );

		std::vector<int> container{
			IDS_YEAR,
				IDS_SNAPSHOT_MODE, IDS_TIME};

		for (size_t i = 0; i < container.size(); ++i) {

			CString text;
			text.LoadStringA(container[i]);
			m_resultList.InsertColumn(i, text);
		}

		m_resultList.SetColumnWidth(0, 80);
		m_resultList.SetColumnWidth(1, 200);
	}
	
	CRect rect;
	for (int i = IDC_BUTTON_LOCK; i <= IDC_BUTTON_DELETE; i++)
	{
		GetDlgItem(i)->ShowWindow(sel == 0);
	}

	GetDlgItem(IDC_GROUP_BACKUP)->ShowWindow(sel == 0);
	GetDlgItem(IDC_EDIT_BACKUP_PATH)->ShowWindow(sel == 0);
	GetDlgItem(IDC_BUTTON_BACKUP)->ShowWindow(sel == 0);
	GetDlgItem(IDC_STATIC_BACKUP)->ShowWindow(sel == 0);
	GetDlgItem(IDC_BUTTON_BROWSER)->ShowWindow(sel == 0);
	GetDlgItem(IDC_STATIC_HEHE)->ShowWindow(sel < 2);	
	GetDlgItem(IDC_RADIO_MAIN)->ShowWindow(sel == 0);
	GetDlgItem(IDC_RADIO_SUB)->ShowWindow(sel == 0);
	GetDlgItem(IDC_RADIO1)->ShowWindow(sel == 1);
	GetDlgItem(IDC_RADIO2)->ShowWindow(sel == 1);
	GetDlgItem(IDC_RADIO3)->ShowWindow(sel == 1);
	GetDlgItem(IDC_RADIO4)->ShowWindow(sel == 1);
	GetDlgItem(IDC_RADIO5)->ShowWindow(sel == 1);
	
	*pResult = 0;
}

void CSearchDlg::OnBnClickedButtonSearch()
{
	UpdateData();
	DD_TIME start = {0, 0, 0, 0, m_searchDate.GetDay(), m_searchDate.GetMonth() - 1, m_searchDate.GetYear() - 1900};
	DD_TIME end = {59, 59, 23, 0, m_searchDate.GetDay(), m_searchDate.GetMonth() - 1, m_searchDate.GetYear() - 1900};
	
	int sel = m_searchType.GetCurSel();
	m_resultList.DeleteAllItems();
	m_fileList.RemoveAll();
	m_eventList.RemoveAll();
	m_timeList.RemoveAll();
	m_dateList.RemoveAll();
	m_picList.RemoveAll();

	int recordChannel = -1;
	if (m_deviceInfo->deviceType != NET_SDK_IPCAMERA) {
		int index = m_recordeDevice.GetCurSel();
		if ((index<0 || index>m_recordDeviceNum - 1) && sel != 3) {
			AfxMessageBox("Please Select a device!");
			return;
		}
		recordChannel = m_recordDevices[index];
	}
	
	if (sel == 0)
	{
		POINTERHANDLE searchHandle =  NET_SDK_FindFile(m_userID, recordChannel, &start, &end);
		LONG result = NET_SDK_FILE_SUCCESS;
		if (searchHandle > 0)
		{
			while (true)
			{
				NET_SDK_REC_FILE file;
				result = NET_SDK_FindNextFile(searchHandle, &file);
				if (result != NET_SDK_FILE_SUCCESS)
				{
					break;
				}
				m_fileList.AddTail(file);

				int n = m_resultList.GetItemCount();
				m_resultList.InsertItem(n, _T(""));
				CString temp;
				temp.Format(_T("%d"), file.dwChannel + 1);
				m_resultList.SetItemText(n , 1, temp);
				CTime s(file.startTime.year + 1900, file.startTime.month + 1, file.startTime.mday, file.startTime.hour, 
					file.startTime.minute, file.startTime.second);
				CTime e(file.stopTime.year + 1900, file.stopTime.month + 1, file.stopTime.mday, file.stopTime.hour, 
					file.stopTime.minute, file.stopTime.second);

				m_resultList.SetItemText(n, 2, s.Format(_T("%Y-%m-%d %H:%M:%S")));
				m_resultList.SetItemText(n, 3, e.Format(_T("%Y-%m-%d %H:%M:%S")));
				if (file.bFileLocked)
				{
					CString text;
					text.LoadStringA(IDS_LOCKED);
					m_resultList.SetItemText(n, 4, text);
				}
			}
			NET_SDK_FindClose(searchHandle);
		}
		else
		{
			CString text;
			text.LoadStringA(IDS_FIND_NO_FILE);
			DWORD erro = NET_SDK_GetLastError();
			AfxMessageBox(text);
		}
		
	}
	else if (sel == 1)
	{
		POINTERHANDLE searchHandle =  NET_SDK_FindEvent(m_userID, recordChannel, m_eventType, &start, &end);
		LONG result = NET_SDK_NOMOREFILE;
		if (searchHandle > 0)
		{
			while(true)
			{
				NET_SDK_REC_EVENT event;
				result = NET_SDK_FindNextEvent(searchHandle, &event);
				if (result != NET_SDK_FILE_SUCCESS)
				{
					break;
				}
				m_eventList.AddTail(event);

				int n = m_resultList.GetItemCount();
				m_resultList.InsertItem(n, _T(""));
				CString temp;
				temp.Format(_T("%d"), event.dwChannel + 1);
				m_resultList.SetItemText(n , 0, temp);
				CTime s(event.startTime.year + 1900, event.startTime.month + 1, event.startTime.mday, event.startTime.hour, 
					event.startTime.minute, event.startTime.second);
				CTime e(event.stopTime.year + 1900, event.stopTime.month + 1, event.stopTime.mday, event.stopTime.hour, 
					event.stopTime.minute, event.stopTime.second);

				m_resultList.SetItemText(n, 1, s.Format(_T("%Y-%m-%d %H:%M:%S")));
				m_resultList.SetItemText(n, 2, e.Format(_T("%Y-%m-%d %H:%M:%S")));
				temp = GetRecordTypeStr(event.dwRecType);
				m_resultList.SetItemText(n, 3, temp);
			}
			NET_SDK_FindEventClose(searchHandle);
		}
		else
		{
			CString text;
			text.LoadStringA(IDS_FIND_NO_FILE);
			AfxMessageBox(text);
		}
		
	}
	else if (sel == 2)
	{
		POINTERHANDLE searchHandle =  NET_SDK_FindTime(m_userID, recordChannel, &start, &end);
		LONG result = NET_SDK_FILE_SUCCESS;
		if (searchHandle > 0)
		{
			while(true)
			{
				NET_SDK_REC_TIME time;
				ZeroMemory(&time, sizeof(NET_SDK_REC_TIME));
				result = NET_SDK_FindNextTime(searchHandle, &time);		
				if (result == NET_SDK_NOMOREFILE)
				{
					break;
				}
				if (result == NET_SDK_FILE_NOFIND)
				{
					CString text;
					text.LoadStringA(IDS_FIND_NO_FILE);
					AfxMessageBox(text);
					break;
				}

				m_timeList.AddTail(time);

				int n = m_resultList.GetItemCount();
				m_resultList.InsertItem(n, _T(""));
				CString temp;
				temp.Format(_T("%d"), time.dwChannel + 1);
				m_resultList.SetItemText(n , 0, temp);
				CTime s(time.startTime.year + 1900, time.startTime.month + 1, time.startTime.mday, time.startTime.hour, 
					time.startTime.minute, time.startTime.second);
				CTime e(time.stopTime.year + 1900, time.stopTime.month + 1, time.stopTime.mday, time.stopTime.hour, 
					time.stopTime.minute, time.stopTime.second);

				m_resultList.SetItemText(n, 1, s.Format(_T("%Y-%m-%d %H:%M:%S")));
				m_resultList.SetItemText(n, 2, e.Format(_T("%Y-%m-%d %H:%M:%S")));
			}
			NET_SDK_FindTimeClose(searchHandle);
		}
		else
		{
			CString text;
			text.LoadStringA(IDS_FIND_NO_FILE);
			AfxMessageBox(text);
		}
	}
	else if (sel == 3)
	{
		POINTERHANDLE handle = NET_SDK_FindRecDate(m_userID);
		if (handle > 0)
		{

			while(true)
			{
				DD_DATE date;
				LONG result = NET_SDK_FindNextRecDate(handle, &date);
				if (result == NET_SDK_NOMOREFILE)
				{
					break;
				}
				else if(result == NET_SDK_FILE_NOFIND)
				{
					CString text;
					text.LoadStringA(IDS_FIND_NO_FILE);
					AfxMessageBox(text);
					break;
				}
				m_dateList.AddTail(date);
				int n = m_resultList.GetItemCount();
				m_resultList.InsertItem(n, _T(""));

				CString temp;
				temp.Format(_T("%d"), date.year);
				m_resultList.SetItemText(n, 0, temp);
				temp.Format(_T("%d"), date.month);
				m_resultList.SetItemText(n, 1, temp);
				temp.Format(_T("%d"), date.mday);
				m_resultList.SetItemText(n, 2, temp);
			}
			NET_SDK_FindRecDateClose(handle);
		}
		else
		{
			CString text;
			text.LoadStringA(IDS_FIND_NO_FILE);
			AfxMessageBox(text);
		}
		
	}
	else if(sel == 4)
	{
		NET_SDK_IMAGE_SREACH sInSreachImage;
		DD_TIME start = {0, 0, 0, 0, m_searchDate.GetDay(), m_searchDate.GetMonth(), m_searchDate.GetYear()};
		DD_TIME end = {59, 59, 23, 0, m_searchDate.GetDay(), m_searchDate.GetMonth(), m_searchDate.GetYear()};
		memcpy(&sInSreachImage.StartTime, &start, sizeof(DD_TIME));
		memcpy(&sInSreachImage.StopTime, &end, sizeof(DD_TIME));

		sInSreachImage.dwChannel = recordChannel;
		sInSreachImage.pageSize = 10;
		sInSreachImage.pageIndex = 1;
		sInSreachImage.sort = IMAGE_SORT_DESC;
		int Index = 0;
		NET_SDK_IMAGE pOutImage[10];
		LONG pOutImageNum = 0;
		NET_SDK_SearchPictures(m_userID, sInSreachImage, 10*sizeof(NET_SDK_IMAGE), pOutImage, &pOutImageNum);
		if(pOutImageNum)
		{
			for(int i = 0;i<pOutImageNum;i++)
			{
				m_picList.AddTail(pOutImage[i]);

				int n = m_resultList.GetItemCount();
				m_resultList.InsertItem(n, _T(""));

				CString temp;

				temp.Format(_T("%s"), pOutImage[i].dwImageType?"manual":"alarm");
				m_resultList.SetItemText(n, 0, temp);


				char strCaptureTime[64] = {0};
				sprintf(strCaptureTime, "%d-%02d-%02d %02d:%02d:%02d:%07d",  pOutImage[i].captureTime.year, pOutImage[i].captureTime.month,  pOutImage[i].captureTime.mday,
					 pOutImage[i].captureTime.hour,  pOutImage[i].captureTime.minute, pOutImage[i].captureTime.second,  pOutImage[i].captureTime.nMicrosecond);

				temp.Format(_T("%s"), strCaptureTime);
				m_resultList.SetItemText(n, 1, temp);


			}
		}
	}
}

void CSearchDlg::OnBnClickedButtonLock()
{
	CArray<NET_SDK_REC_FILE> temp;
	POSITION pos = m_fileList.GetHeadPosition();
	for (int i = 0; i < m_resultList.GetItemCount(); i++)
	{
		NET_SDK_REC_FILE& file = m_fileList.GetNext(pos);
		if (m_resultList.GetCheck(i))
		{
// 			if (RECORD_FILE_IS_WRITING(file.dwRecType))
// 			{
// 				AfxMessageBox(_T("The file is being written, no operation can be performed"));
// 				return;
// 			}
			temp.Add(file);
			CString text;
			text.LoadStringA(IDS_LOCKED);
			m_resultList.SetItemText(i, 4, text);
			m_resultList.SetCheck(i, FALSE);
			file.bFileLocked = TRUE;
		}
	}

	if (temp.GetSize() == 0)
	{
		CString text;
		text.LoadStringA(IDS_NO_SELECT_FILE);
		AfxMessageBox(text);
		return;
	}
	
	NET_SDK_REC_FILE *fileToLock = new NET_SDK_REC_FILE[temp.GetSize()];
	
	for (int i = 0; i < temp.GetSize(); i++)
	{
		fileToLock[i] = temp[i];
	}
	
	NET_SDK_LockFile(m_userID, fileToLock, temp.GetSize());
	delete[] fileToLock;
}

void CSearchDlg::OnBnClickedButtonUnlock()
{
	CArray<NET_SDK_REC_FILE> temp;
	POSITION pos = m_fileList.GetHeadPosition();
	for (int i = 0; i < m_resultList.GetItemCount(); i++)
	{
		NET_SDK_REC_FILE& file = m_fileList.GetNext(pos);
		if (m_resultList.GetCheck(i))
		{
// 			if (RECORD_FILE_IS_WRITING(file.dwRecType))
// 			{
// 				AfxMessageBox(_T("The file is being written, no operation can be performed"));
// 				return;
// 			}
			temp.Add(file);
			m_resultList.SetItemText(i, 4, _T(""));
			m_resultList.SetCheck(i, FALSE);
			file.bFileLocked = FALSE;
		}
	}
	if (temp.GetSize() == 0)
	{
		CString text;
		text.LoadStringA(IDS_NO_SELECT_FILE);
		AfxMessageBox(text);
		return;
	}
	NET_SDK_REC_FILE *fileToUnlock = new NET_SDK_REC_FILE[temp.GetSize()];

	for (int i = 0; i < temp.GetSize(); i++)
	{
		fileToUnlock[i] = temp[i];
	}

	NET_SDK_UnlockFile(m_userID, fileToUnlock, temp.GetSize());
	delete[] fileToUnlock;
}

void CSearchDlg::OnBnClickedButtonDelete()
{
	CArray<NET_SDK_REC_FILE> temp;

	for (int i = 0; i < m_resultList.GetItemCount();)
	{
		if (m_resultList.GetCheck(i))
		{
			POSITION pos = m_fileList.FindIndex(i);
			NET_SDK_REC_FILE& file = m_fileList.GetAt(pos);
// 			if (RECORD_FILE_IS_WRITING(file.dwRecType))
// 			{
// 				AfxMessageBox(_T("The file is being written, no operation can be performed"));
// 				return;
// 			}
			temp.Add(file);
			m_fileList.RemoveAt(pos);
			m_resultList.DeleteItem(i);
			continue;
		}
		i++;
	}

	if (temp.GetSize() == 0)
	{
		CString text;
		text.LoadStringA(IDS_NO_SELECT_FILE);
		AfxMessageBox(text);
		return;
	}
	
	NET_SDK_REC_FILE *fileToDelete = new NET_SDK_REC_FILE[temp.GetSize()];

	for (int i = 0; i < temp.GetSize(); i++)
	{
		fileToDelete[i] = temp[i];
	}

	BOOL bResult = NET_SDK_DeleteRecFile(m_userID, fileToDelete, temp.GetSize());
	if (!bResult)
	{
		char szLog[128] = {0};
		sprintf_s(szLog, sizeof(szLog), "Delete faild! Error code=%d", NET_SDK_GetLastError());
		AfxMessageBox(szLog);
	}
	delete[] fileToDelete;
}

void CSearchDlg::OnBnClickedButtonBackup()
{
	UpdateData();
	if (m_backPath.IsEmpty())
	{
		CString text;
		text.LoadStringA(IDS_PATH_EMPTY);
		AfxMessageBox(text);
		return;
	}

	CArray<NET_SDK_REC_FILE> temp;
	POSITION pos = m_fileList.GetHeadPosition();
	for (int i = 0; i < m_resultList.GetItemCount(); i++)
	{
		NET_SDK_REC_FILE& file = m_fileList.GetNext(pos);
		if (m_resultList.GetCheck(i))
		{
// 			if (RECORD_FILE_IS_WRITING(file.dwRecType))
// 			{
// 				AfxMessageBox(_T("文件正在写，无法执行操作！"));
// 				return;
// 			}
			temp.Add(file);
			m_resultList.SetCheck(i, FALSE);
		}
	}

	if (temp.GetSize() == 0)
	{
		CString text;
		text.LoadStringA(IDS_NO_SELECT_FILE);
		AfxMessageBox(text);
		return;
	}
	
	NET_SDK_REC_FILE *fileToBackup = new NET_SDK_REC_FILE[temp.GetSize()];
	
	for (int i = 0; i < temp.GetSize(); i++)
	{
		fileToBackup[i] = temp[i];
	}
	
// 	CBackupDlg dlg;
// 	dlg.SetBackupInfo(m_userID, fileToBackup, temp.GetSize(), m_backPath);
// 	dlg.DoModal();	
	
	ASSERT(m_pBackDlg != NULL);

	// Destroy previous backup dialog，复用窗口，不然会崩溃
	if (m_pBackDlg->GetSafeHwnd())
	{
		m_pBackDlg->DestroyWindow(); 
	}
	m_pBackDlg->SetBackupInfo(m_userID, fileToBackup, temp.GetSize(), m_backPath, m_streamType, m_recFormat);
	BOOL ret = m_pBackDlg->Create(IDD_BACKUP_DIALOG, this);
	if(ret)
	{
		m_pBackDlg->ShowWindow(SW_SHOW);
	}
	
	//NET_SDK_LockFile(m_userID, fileToLock, temp.GetSize());
	
	delete[] fileToBackup;
}


void CSearchDlg::OnBnClickedButtonBrowser()
{
	CFolderDialog dlg;
	if (dlg.DoModal() == IDOK)
	{
		CString path = dlg.GetFolderPath();
		SetDlgItemText(IDC_EDIT_BACKUP_PATH, path);
	}
}

void CSearchDlg::OnBnClickedRadioEventtype()
{
	vector<int> radio = { IDC_RADIO1 ,IDC_RADIO2 ,IDC_RADIO3, IDC_RADIO4,IDC_RADIO5 };
	for (auto i : radio)
	{
		if (reinterpret_cast<CButton*>(GetDlgItem(i))->GetCheck())
		{

			if (i == IDC_RADIO1)
			{
				m_eventType = DD_RECORD_TYPE_MOTION;
				TRACE("DD_RECORD_TYPE_MOTION\n");
			}
			else if (i == IDC_RADIO2)
			{
				m_eventType = DD_RECORD_TYPE_SENSOR;
				TRACE("DD_RECORD_TYPE_SENSOR\n");
			}
			else if (i == IDC_RADIO3)
			{
				m_eventType = DD_RECORD_TYPE_MANUAL;
				TRACE("DD_RECORD_TYPE_MANUAL\n");
			}
			else if (i == IDC_RADIO4)
			{
				m_eventType = DD_RECORD_TYPE_SCHEDULE;
				TRACE("DD_RECORD_TYPE_SCHEDULE\n");
			}
			else if (i == IDC_RADIO5)
			{
				m_eventType = DD_RECORD_TYPE_ALL;
				TRACE("DD_RECORD_TYPE_ALL\n");
			}
			
			break;
		}
	}
}

#define MULTI_PLAYBACK
void CSearchDlg::OnNMDblclkListResult(NMHDR *pNMHDR, LRESULT *pResult)
{
#if 0
	//test
	DD_TIME start1, end1;
	start1.year = 114;
	start1.month = 5;
	start1.mday = 19;
	start1.wday = 0;
	start1.hour = 8;
	start1.minute = 7;
	start1.second = 7;

	end1.year = 114;
	end1.month = 5;
	end1.mday = 19;
	end1.wday = 0;
	end1.hour = 12;
	end1.minute = 44;
	end1.second = 3;

	int chnn1 = 0;

	CPlayBackDlg dlg1;
	dlg1.setPlayBackInfo(m_userID, start1, end1, chnn1);
	dlg1.DoModal();

	*pResult = 0;
	return;
#endif

	int index = m_resultList.GetNextItem( -1, LVNI_ALL | LVNI_SELECTED);
	if (index < 0)
	{
		return ;
	}
	int sel = m_searchType.GetCurSel();
	POSITION pos = NULL;
	if (sel == 0)
	{
		pos = m_fileList.GetHeadPosition();
	}
	else if(sel == 1)
	{
		pos = m_eventList.GetHeadPosition();
	}
	else if(sel == 2)
	{
		pos = m_timeList.GetHeadPosition();
	}
	else if(sel == 4)
	{
		pos = m_picList.GetHeadPosition();
	}
	
	while (index > 0)
	{
		if (sel == 0)
		{
			m_fileList.GetNext(pos);
		}
		else if(sel == 1)
		{
			m_eventList.GetNext(pos);
		}
		else if(sel == 2)
		{
			m_timeList.GetNext(pos);
		}
		else if(sel == 4)
		{
			m_picList.GetNext(pos);
		}
		index--;
	}
	
	DD_TIME start, end;
	int chnn;
	if (sel == 0)
	{
		NET_SDK_REC_FILE &file = m_fileList.GetNext(pos);
		start = file.startTime;
		end = file.stopTime;
		chnn = file.dwChannel;
	}
	else if(sel == 1)
	{
		NET_SDK_REC_EVENT &event = m_eventList.GetNext(pos);
		start = event.startTime;
		end = event.stopTime;
		chnn = event.dwChannel;
	}
	else if(sel == 2)
	{
		NET_SDK_REC_TIME &time = m_timeList.GetNext(pos);
		start = time.startTime;
		end = time.stopTime;
		chnn = time.dwChannel;
	}
	else if (sel == 3)
	{
		return;
	}
	else if(sel == 4)
	{
		NET_SDK_IMAGE &pic = m_picList.GetNext(pos);


		NET_SDK_IMAGE_INFO pOutImageInfo;
		unsigned int outBufferSize =  2*1024*1024;
		char *pOutBuffer = new char[outBufferSize];
		BOOL ret = NET_SDK_DownLoadPicture(m_userID, pic, &pOutImageInfo, pOutBuffer, outBufferSize);	
		if(ret)
		{
			if((outBufferSize >= pOutImageInfo.imageSize)&&(pOutImageInfo.imageSize > 0))
			{
				FILE *pFile = fopen("./testrecv.jpg", "wb");
				fwrite(pOutBuffer, pOutImageInfo.imageSize, 1, pFile);
				fclose( pFile);

				system("mspaint.exe ./testrecv.jpg");//
			}
		}
		delete(pOutBuffer);
		return;
	}
#ifndef MULTI_PLAYBACK
	CPlayBackDlg dlg;
	dlg.setPlayBackInfo(m_userID, start, end, chnn);
	dlg.DoModal();
#else
	CPlayBackDlg* pPlayBackDlg = new CPlayBackDlg;
	ASSERT(pPlayBackDlg);
	pPlayBackDlg->Create(IDD_PLAYBACK_DIALOG, this);
	pPlayBackDlg->setPlayBackInfo(m_userID, start, end, chnn);
	pPlayBackDlg->ShowWindow(SW_SHOW);

	m_listPlaybackDlg.push_back(pPlayBackDlg);
#endif
	*pResult = 0;
}

void CSearchDlg::OnBnClickedRadioStream()
{
	for (int i = IDC_RADIO_MAIN; i <= IDC_RADIO_SUB; i++)
	{
		if (reinterpret_cast<CButton*>(GetDlgItem(i))->GetCheck())
		{
			if(i == IDC_RADIO_MAIN)
			{
				m_streamType = 1;

			}
			else if(i == IDC_RADIO_SUB)
			{
				m_streamType = 0;

			}
			break;
		}
	}
}

LRESULT CSearchDlg::OnDeviceChange(WPARAM wParam, LPARAM lParam)
{
	DeviceInfo* info = reinterpret_cast<DeviceInfo*>(wParam);
	SetDeviceInfo(info->deviceInfo, info->userId);
	m_chnn = info->channel;
	m_listDiskRecDate.DeleteAllItems();
	m_resultList.DeleteAllItems();
	if (info->deviceInfo->deviceType != NET_SDK_IPCAMERA) {
		GetDlgItem(IDC_CHANNEL)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_STATIC_DEVICE)->ShowWindow(SW_SHOW);
		GetRecordDevice();
	}
	else {
		GetDlgItem(IDC_CHANNEL)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_STATIC_DEVICE)->ShowWindow(SW_HIDE);
	}
	if(m_deviceInfo)
	{
		((CButton*)GetDlgItem(IDC_BUTTON_DELETE))->EnableWindow(m_deviceInfo->deviceType == NET_SDK_DVR);
	}
	return 0;
}

void CSearchDlg::OnBnClickedButtonSavetousb()
{
	UpdateData();

	POSITION pos = m_fileList.GetHeadPosition();
	if (!pos) {
		return;
	}
	for (int i = 0; i < m_resultList.GetItemCount(); i++)
	{
		NET_SDK_REC_FILE& file = m_fileList.GetNext(pos);
		if (m_resultList.GetCheck(i))
		{
			//temp.Add(file);
			m_resultList.SetCheck(i, FALSE);
			//BOOL ret = NET_SDK_SaveFileToUsbByTime(m_userID, &file, AVI);
			BOOL ret = NET_SDK_SaveFileToUsbByTime(m_userID, &file, PRIVATE);
			break;
		}
	}

}


void CSearchDlg::OnBnClickedButtonGetSaveusbProcess()
{
	unsigned int taskCount = 0;
	NET_SDK_USB_BACKUP_PROCESS_EX *usbBackupProcessEx = new NET_SDK_USB_BACKUP_PROCESS_EX[64];
	memset(usbBackupProcessEx, 0, sizeof(NET_SDK_USB_BACKUP_PROCESS_EX)*64);
	if(NET_SDK_GetSaveFileToUsbProcess(m_userID, usbBackupProcessEx, 64, &taskCount))
	{
		if(taskCount > 0)
		{
			for(int i = 0;i< taskCount;i++)
			{
				usbBackupProcessEx[i].chlNum;
			}
		}
	}
	delete[] usbBackupProcessEx;	
}


void CSearchDlg::OnBnClickedButtonGetdiskRecdate()
{
	m_listDiskRecDate.DeleteAllItems();
	char szStartDay[32] = {0};
	char szEndDay[32] = {0};
	NET_SDK_NVR_DISKREC_DATE_ITEM itemDiskRecDate[32] = {0};
	long diskCount = 0;
	BOOL bRet = NET_SDK_GetNvrRecordDays(m_userID, itemDiskRecDate,sizeof(itemDiskRecDate),&diskCount);
	//diskCount = 0;
	CString strIndex = "";
	CString strDate = "";
	if (bRet)
	{
		for (int i = 0;i < diskCount;i++)
		{
			m_listDiskRecDate.InsertItem(i, _T(""));
			strIndex.Format("%d",itemDiskRecDate[i].diskIndex);
			m_listDiskRecDate.SetItemText(i, 0, strIndex);
			m_listDiskRecDate.SetItemText(i, 1, itemDiskRecDate[i].szDiskSizeGB);
			strDate.Format("%s~%s",itemDiskRecDate[i].szStartDate,itemDiskRecDate[i].szEndDate);
			m_listDiskRecDate.SetItemText(i, 2, strDate);
		}
	}
	return;
}



void CSearchDlg::OnBnClickedRadioPrivate()
{
	m_recFormat = 1;
}


void CSearchDlg::OnBnClickedRadioAvi()
{
	m_recFormat = 0;
}

void CSearchDlg::OnNMCustomdraw(NMHDR* pNMHDR, LRESULT* pResult)
{
	NMLVCUSTOMDRAW* pLVCD = reinterpret_cast<NMLVCUSTOMDRAW*>(pNMHDR);

	*pResult = CDRF_DODEFAULT;

	if (CDDS_PREPAINT == pLVCD->nmcd.dwDrawStage)
	{
		*pResult = CDRF_NOTIFYITEMDRAW;
	}
	else if (CDDS_ITEMPREPAINT == pLVCD->nmcd.dwDrawStage)
	{
		*pResult = CDRF_NOTIFYSUBITEMDRAW;
	}
	else if ((CDDS_ITEMPREPAINT | CDDS_SUBITEM) == pLVCD->nmcd.dwDrawStage)
	{
		HWND hWndCtrl = pNMHDR->hwndFrom;

		POSITION pos = nullptr;
		int index = -1;

		if (hWndCtrl == m_resultList.m_hWnd) {
			pos = m_resultList.GetFirstSelectedItemPosition();
			index = m_resultList.GetNextSelectedItem(pos);
		}
		

		COLORREF clrNewTextColor, clrNewBkColor;
		int nItem = static_cast<int>(pLVCD->nmcd.dwItemSpec);

		if (index == nItem)//If the item to be refreshed is the currently selected item, set the text to white and the background color to blue
		{
			clrNewTextColor = RGB(255, 255, 255);        //Set the text to white
			clrNewBkColor = RGB(0, 120, 215);       //Set the background color to blue
		}
		else
		{
			clrNewTextColor = RGB(0, 0, 0);        //set the text black
			clrNewBkColor = RGB(255, 255, 255);    //leave the background color white
		}

		pLVCD->clrText = clrNewTextColor;
		pLVCD->clrTextBk = clrNewBkColor;

		*pResult = CDRF_DODEFAULT;
	}
}

CString CSearchDlg::GetRecordTypeStr(DWORD recType) {
	std::map<DWORD, CString> recTypeMap = {
	{DD_RECORD_TYPE_ASD, "Audio Exception"},
	{DD_RECORD_TYPE_AVD, "Video Exception"},
	{DD_RECORD_TYPE_CDD, "Crowd Density"},
	{DD_RECORD_TYPE_CPC, "Target Counting by Line"},
	{DD_RECORD_TYPE_FACE_MATCH, "Face Recognition"},
	{DD_RECORD_TYPE_SMART_FIRE_POINT, "Fire Detection"},
	{DD_RECORD_TYPE_PERIMETER, "Region Intrusion"},
	{DD_RECORD_TYPE_MANUAL, "Manual"},
	{DD_RECORD_TYPE_MOTION, "Motion"},
	{DD_RECORD_TYPE_SMART_PLATE_MATCH, "LPR"},
	{DD_RECORD_TYPE_POS,"POS"},
	{DD_RECORD_TYPE_SCHEDULE, "Schedule"},
	{DD_RECORD_TYPE_SENSOR, "Sensor"},
	{DD_RECORD_TYPE_SMART_AOI_ENTRY, "Region Entrance"},
	{DD_RECORD_TYPE_SMART_AOI_LEAVE,"Region Exiting"},
	{DD_RECORD_TYPE_SMD_CAR, "Motion"},
	{DD_RECORD_TYPE_SMD_PERSION,"Motion"},
	{DD_RECORD_TYPE_TEMPERATURE_ALARAM, "Temperature Detection"},
	{DD_RECORD_TYPE_TRIPWIRE, "Line Crossing"},
	{DD_RECORD_TYPE_VFD, "Face Detection"},
	{DD_RECORD_TYPE_OSC, "Object Abandoned/Missing"},
	{DD_RECORD_TYPE_SMART_MOTION, "Smart Motion"},
	};

	if (recTypeMap.count(recType) > 0) {
		return recTypeMap[recType];
	}
	CString temp;
	temp.Format(_T("%d"), recType);
	return temp;
}