#pragma once
#include "afxdialogex.h"
#include "BaseDlg.h"
#include <string>
#include <vector>


// CAccessControlDlg 对话框

class CAccessControlDlg : public CBaseDlg
{
	DECLARE_DYNAMIC(CAccessControlDlg)

public:
	CAccessControlDlg(CWnd* pParent = nullptr);   // 标准构造函数
	virtual ~CAccessControlDlg();

	virtual BOOL OnInitDialog();

// 对话框数据
#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_ACCESS_CONTROL_DIALOG };
#endif

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 支持

	DECLARE_MESSAGE_MAP()
	
	
private:
	std::string ParseTalkLocation(CALL_RECORD record);
	void SetupUI();
private:
	CListCtrl m_callLogTable;
	std::vector<int> m_ipcControlIds;
	CTime m_startTime;
	CTime m_endTime;
	CDateTimeCtrl m_startTimeCtrl;
	CDateTimeCtrl m_endTimeCtrl;

public:
	afx_msg void OnBnClickedButtonSearch();
	afx_msg void OnBnClickedButtonOpenDoor();
	virtual  LRESULT OnDeviceChange(WPARAM wParam, LPARAM lParam);
};
