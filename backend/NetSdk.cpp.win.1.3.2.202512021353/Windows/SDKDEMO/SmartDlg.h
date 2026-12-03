#pragma once
#include "afxcmn.h"
#include "DVR_NET_SDK.h"
#include "afxdtctl.h"
#include "gridctrl.h"
#include <map>
#include <string>
#include "SDKDEMO.h"

class CSmartDlg : public CDialog
{
	DECLARE_DYNAMIC(CSmartDlg)

public:
	CSmartDlg(CWnd* pParent = NULL);
	virtual ~CSmartDlg();

	void setDeviceInfo(NET_SDK_DEVICEINFO *di, LONG userid);
	BOOL IsSupportFace();

	enum { IDD = IDD_SMART_DIALOG };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 

	DECLARE_MESSAGE_MAP()
	NET_SDK_DEVICEINFO	*m_deviceinfo;
	LONG				m_userID;
	BOOL				m_support;//Face support or not
	CTime					m_searchDate;

	CList<NET_SDK_FACE_IMG_INFO_CH> m_imageList;
	CList<NET_SDK_FACE_IMG_INFO_CH> m_searchResultList;
public:
	afx_msg void OnBnClickedSearchImgByImgV3Button();
	afx_msg void OnBnClickedGetChSnapListV3Button();
	virtual BOOL OnInitDialog();
	void InitText();
	CListCtrl m_imageListCtrl;
	afx_msg void OnBnClickedRadioByAll();
private:
	int eventType;
	int m_imgSorce;
	int isPanorama;//1 for the full image, 0 for the snapshot
public:
	CListCtrl m_searchResultListCtrl;
	afx_msg void OnBnClickedBtnViewImg();
	afx_msg void OnBnClickedRadioSnap();
	afx_msg void OnBnClickedRadioSnap2();
	afx_msg LRESULT OnDeviceChange(WPARAM wParam, LPARAM lParam);
};
