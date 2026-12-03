#include "stdafx.h"
#include "SDKDEMO.h"
#include "BackupDlg.h"
#include "strdef.h"


IMPLEMENT_DYNAMIC(CBackupDlg, CDialog)
CBackupDlg::CBackupDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CBackupDlg::IDD, pParent)
{
	
}

CBackupDlg::~CBackupDlg()
{
}

void CBackupDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_PROGRESS, m_progress);
}


BEGIN_MESSAGE_MAP(CBackupDlg, CDialog)
	ON_BN_CLICKED(IDOK, &CBackupDlg::OnBnClickedOk)
	ON_BN_CLICKED(IDCANCEL, &CBackupDlg::OnBnClickedCancel)
	ON_WM_TIMER()
END_MESSAGE_MAP()


void CBackupDlg::OnBnClickedOk()
{
	//OnOK();
}

void CBackupDlg::OnBnClickedCancel()
{
	NET_SDK_StopGetFile(m_fileHanle);
	m_fileHanle = -1;
	OnCancel();
}

BOOL CBackupDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	
	CString fname;
	SYSTEMTIME time = {0};
	::GetLocalTime(&time);
	if (m_backupPath.Right(1) != "\\")
		m_backupPath += "\\";
	fname.Format("%sbackup_%d%02d%02d%02d%02d%02d.avi", m_backupPath.GetBuffer(0), time.wYear, time.wMonth, time.wDay, time.wHour, time.wMinute, time.wSecond);


	POINTERHANDLE handle = NET_SDK_GetFileByTimeExV2(m_userID, m_backupFiles[0].dwChannel, &m_backupFiles[0].startTime,
		&m_backupFiles[0].stopTime, /*NULL*/fname.GetBuffer(), m_recFormat, m_streamType, FALSE, NULL,  0);

	if (handle > 0)
	{
		m_fileHanle = handle;
		SetTimer(1010, 1000, NULL);
	}
	else
	{
		return TRUE;
	}
	m_doneNum = 1;
	refreshTip();

	return TRUE;  // return TRUE unless you set the focus to a control
}
void CALLBACK CBackupDlg::fBackupDataCallBack(POINTERHANDLE lFileHandle, UINT dataType, BYTE *pBuffer, UINT dataLen, void *pUser)
{
	TRACE("lFileHandle = %d dataType= %d, len= %d \n",lFileHandle, dataType, dataLen );
	FILE * pFile = (FILE *)pUser;
	if(NET_DVR_BACKUP_DATA_TYPE_DVR == dataType)
	{
		NET_DVR_DOWNlOAD_FRAME_INFO *pFrameInfo = (NET_DVR_DOWNlOAD_FRAME_INFO*)pBuffer;
		if(dataLen == pFrameInfo->nLength+sizeof(NET_DVR_DOWNlOAD_FRAME_INFO))
		{
			TRACE("fBackupDataCallBack data error \n");
			if(pFile)
				fwrite(pBuffer, dataLen, 1, pFile);
			
		}

	}
	else if(NET_DVR_BACKUP_DATA_TYPE_AVI == dataType)
	{
	}
	else if(NET_DVR_BACKUP_DATA_TYPE_NULL == dataType)
	{
		int *status = (int *)pBuffer;
		
			if(*status == NET_DVR_BACKUP_STOP)
			{
				//printf("fBackupDataCallBack status=%d \n", *status);
				
			}
			else if(*status == NET_DVR_BACKUP_END)
			{
				//printf("fBackupDataCallBack status=%d \n", *status);
				
			}
			
		
	}
}
void CBackupDlg::OnTimer(UINT_PTR nIDEvent)
{
	if (nIDEvent == 1010)
	{
		if (m_fileHanle<0)
		{
			return;
		}
		int pos = NET_SDK_GetDownloadPos(m_fileHanle);
		if (pos >= 100)
		{
			Sleep(1000);
			m_progress.SetPos(100);
			if (m_doneNum == m_fileNum)
			{
				m_backupFiles.clear();
				
				NET_SDK_StopGetFile(m_fileHanle);
				m_fileHanle = -1;
				EndDialog(IDOK);
				KillTimer(1010);
				return;
			}
			NET_SDK_StopGetFile(m_fileHanle);
			m_fileHanle = -1;
			m_progress.SetPos(0);
			CString fname;
			SYSTEMTIME time = {0};
			::GetLocalTime(&time);
			fname.Format("%sbackup_%d%02d%02d%02d%02d%02d.avi", m_backupPath.GetBuffer(0), time.wYear, time.wMonth, time.wDay, time.wHour, time.wMinute, time.wSecond);
			POINTERHANDLE handle = NET_SDK_GetFileByTimeExV2(m_userID, m_backupFiles[m_doneNum].dwChannel, &m_backupFiles[m_doneNum].startTime,
				&m_backupFiles[m_doneNum].stopTime, /*NULL*/fname.GetBuffer(), FALSE, m_streamType, FALSE, NULL,  0);

			if (handle > 0)
			{
				m_fileHanle = handle;
			}
			else
			{
				DWORD error = NET_SDK_GetLastError();
				CString text;
				text.LoadStringA(IDS_BACKUP_FAILED);
				AfxMessageBox(text);
				EndDialog(IDCANCEL);
				KillTimer(1010);
				return;
			}
			m_doneNum++;
			refreshTip();
		}
		else
		{
			m_progress.SetPos(pos);
		}
	}
	CDialog::OnTimer(nIDEvent);
}

void CBackupDlg::refreshTip()
{
	CString temp;
	temp.Format(_T("%d/%d"), m_doneNum, m_fileNum);
	SetDlgItemText(IDC_STATIC_TIP, temp);
}
