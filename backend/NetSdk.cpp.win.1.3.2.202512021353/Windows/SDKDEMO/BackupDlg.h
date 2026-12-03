#pragma once
#include "DVR_NET_SDK.h"
#include "afxcmn.h"
#include <list>
#include <vector>
#include "Afxmt.h"

class CBackupDlg : public CDialog
{
	DECLARE_DYNAMIC(CBackupDlg)

public:
	CBackupDlg(CWnd* pParent = NULL);
	virtual ~CBackupDlg();
	
	// dialog box data
	enum { IDD = IDD_BACKUP_DIALOG };

protected:
	std::vector<NET_SDK_REC_FILE>	  m_backupFiles;
	int						m_fileNum;
	int						m_doneNum;
	LONG					m_userID;
	LONG					m_fileHanle;
	CString					m_backupPath;
	CProgressCtrl			m_progress;
	int m_streamType;
	int m_recFormat;
	
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	void refreshTip();
	DECLARE_MESSAGE_MAP()
public:
	void SetBackupInfo(LONG userid, NET_SDK_REC_FILE *files, int num, CString path, int streamType, int recFormat)
	{
		m_backupFiles.clear();
		m_userID = userid;
		for(int i = 0; i < num; i++)
		{
			m_backupFiles.push_back(files[i]);
		}
		m_fileNum = num;
		m_backupPath = path;
		m_streamType = streamType;
		m_recFormat = recFormat;
	};

	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedCancel();
	virtual BOOL OnInitDialog();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	static void CALLBACK fBackupDataCallBack(POINTERHANDLE lFileHandle, UINT dataType, BYTE *pBuffer, UINT dataLen, void *pUser);
	
};
