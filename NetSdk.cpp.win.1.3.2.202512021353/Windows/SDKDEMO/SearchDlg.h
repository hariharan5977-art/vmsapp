#pragma once
#include "afxcmn.h"
#include "DVR_NET_SDK.h"
#include "BackupDlg.h"
#include "PlayBackDlg.h"
#include <map>
#include <list>
using namespace std;


typedef map<void*, CBackupDlg*>				mapBackDlg;
typedef map<void*, CBackupDlg*>::iterator	mapBackDlgIter;
typedef list<CPlayBackDlg*>					listPlaybackDlg;
typedef list<CPlayBackDlg*>::iterator		listPlaybackDlgIter;

#define WM_USER_UPDATE_UI (WM_USER + 1)

UINT  GetRecordDevice(LPVOID pParam);
class CSearchDlg : public CDialog
{
	DECLARE_DYNAMIC(CSearchDlg)

public:
	CSearchDlg(CWnd* pParent = NULL);
	virtual ~CSearchDlg();

	enum { IDD = IDD_SEARCH_DIALOG };

protected:
	CTabCtrl				m_searchType;
	NET_SDK_DEVICEINFO		*m_deviceInfo;
	CList<NET_SDK_REC_FILE> m_fileList;
	CList<NET_SDK_REC_EVENT>m_eventList;
	CList<NET_SDK_REC_TIME> m_timeList;
	CList<DD_DATE>			m_dateList;
	CList<NET_SDK_IMAGE>	m_picList;
	LONG					m_eventType;		
	LONG					m_userID;
	int						m_chnn;
	CTime					m_searchDate;
	CListCtrl				m_resultList;
	CString					m_backPath;
	mapBackDlg				m_mapBackDlg;
	CBackupDlg*				m_pBackDlg;
	listPlaybackDlg			m_listPlaybackDlg;
	CComboBox				m_recordeDevice;
	std::map<int,int> m_recordDevices;
	unsigned int  m_recordDeviceNum;

	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 
	LRESULT OnUpdateUI(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
public:
	void SetDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userId);

	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedCancel();
	virtual BOOL OnInitDialog();
	void InitText();
	BOOL ShowWindow(int nCmdShow);
	afx_msg void OnTcnSelchangeTabSearchtype(NMHDR *pNMHDR, LRESULT *pResult);
	afx_msg void OnBnClickedButtonSearch();
	afx_msg void OnBnClickedButtonLock();
	afx_msg void OnBnClickedButtonUnlock();
	afx_msg void OnBnClickedButtonDelete();
	afx_msg void OnBnClickedButtonBackup();
	afx_msg void OnBnClickedButtonBrowser();
	afx_msg void OnBnClickedRadioEventtype();
	afx_msg void OnNMDblclkListResult(NMHDR *pNMHDR, LRESULT *pResult);
	afx_msg void OnBnClickedRadioStream();
	afx_msg LRESULT OnDeviceChange(WPARAM wParam, LPARAM lParam);
private:
	int m_streamType;
	int m_recFormat;
	static UINT GetRecordDeviceThread(LPVOID pParam);
public:
	afx_msg void OnBnClickedButtonSavetousb();
	afx_msg void OnBnClickedButtonGetSaveusbProcess();
	afx_msg void OnBnClickedButtonGetdiskRecdate();
	CListCtrl m_listDiskRecDate;

	afx_msg void OnBnClickedRadioPrivate();
	afx_msg void OnBnClickedRadioAvi();
	void OnNMCustomdraw(NMHDR* pNMHDR, LRESULT* pResult);
	CString GetRecordTypeStr(DWORD recType);
	void  GetRecordDevice();
};
