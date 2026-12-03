#pragma once
#include "afxdialogex.h"


class PTZConfigDlg : public CDialogEx
{
	DECLARE_DYNAMIC(PTZConfigDlg)

public:
	PTZConfigDlg(CWnd* pParent = nullptr);
	virtual ~PTZConfigDlg();
	virtual BOOL OnInitDialog();
	void InitData(LONG userid,LONG channel, NET_SDK_DEVICEINFO* di);

private:
	CTabCtrl					m_tab;
	CListCtrl					m_resultList;
	CListCtrl					m_cruisePointResultList;
	int							m_userId;
	NET_SDK_DEVICEINFO*			m_deviceInfo;
	int							m_channel;
	DD_PTZ_PRESET_CONFIG_Ex		m_preset[360];
	DD_CH_CRUISE				m_cruise[128];

#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_PTZCONFIG_DIALOG };
#endif

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnTcnSelchangeTabPtz(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnListCtrlClick(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnCbnSelchangePtzChannel();
	GUID PTZConfigDlg::GetGuidFromString(const char* pGUIDStr);

private:
	void InitPresetList();
	void InitCruisetList();
	void GetPreset();
	void GetCruise();
	void GetCruisePoint(DD_CH_CRUISE cruise);
};
