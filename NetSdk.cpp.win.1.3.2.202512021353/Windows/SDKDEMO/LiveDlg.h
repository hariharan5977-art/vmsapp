#pragma once
#include "DVR_NET_SDK.h"
#include "afxcmn.h"
#include "MyWaveOut.h"
#include "afxwin.h"
#include <map>
#include <list>

#include <thread>
#include <vector>
#include <mutex>

using std::map;

#define MAX_DIVIDE_NUM		16
#define MAX_CHANNEL_NUM		16

//#define _WRITE_USER_FILE_
class CLiveDlg : public CDialog
{
	DECLARE_DYNAMIC(CLiveDlg)

public:
	CLiveDlg(CWnd* pParent = NULL);
	virtual ~CLiveDlg();

	enum { IDD = IDD_LIVE_DIALOG };

private:
	CWnd*				m_pParentDlg;
	CStatic				m_liveArea;
protected:
	map<LONG, NET_SDK_DEVICEINFO *> m_mapDeviceInfo;
	map<int, LONG> m_mapDevideUserInfo;
	map<int, RULE_POINT_LIST> m_mapDevideRuleInfo;
	POINTERHANDLE			m_playHandle[MAX_DIVIDE_NUM];
	int					m_playChnn[MAX_DIVIDE_NUM];
	BOOL				m_isStartLive[MAX_DIVIDE_NUM];
	LONG				m_userID;
	BOOL				m_isOpenAudio;
	int					m_audioDivide;
	CBitmap				m_ptzBitmap[9];
	int					m_chnn;
	int					m_brightness;
	int					m_hue;
	int					m_saturation;
	int					m_contrast;
	int					m_volume;
	int					m_currentDivide;
	CSliderCtrl			m_PTZSpeedCtrl;
	BOOL				m_isOpenIris[MAX_CHANNEL_NUM];
	BOOL				m_isOpenRandomScan[MAX_CHANNEL_NUM];	//random scan
	BOOL				m_isOpenAutoScan[MAX_CHANNEL_NUM];		//Auto Scan
	int					m_presetNo;
	BOOL				m_isTrackRecording[MAX_CHANNEL_NUM];
	BOOL				m_isTrackStart[MAX_CHANNEL_NUM];
	BOOL				m_isCruiseStart[MAX_CHANNEL_NUM];
	int					m_presetSel[MAX_CHANNEL_NUM];
	int					m_cruiseSel[MAX_CHANNEL_NUM];
	int					m_cruiseNo;
    FISHEYE_MODE        m_szFisheyeMode[MAX_CHANNEL_NUM];
    int					m_iFisheyeMode;
	
	BOOL				m_isSingleLive;
	CRect				m_oldRect;

	BOOL				m_isSavingData[MAX_DIVIDE_NUM];

	POINTERHANDLE		m_lAudioDecHandle[MAX_DIVIDE_NUM];
	NET_SDK_STREAM_TYPE	m_eLiveStreamType;
	BOOL				m_bManualAlarm;
	unsigned char*		m_pAudioOutBuffer;

	BOOL				m_bEnablePTZ3DCtrl;	//
	BOOL				m_bPTZ3DCtrling;	//using 3D PTZ control
	int					m_sPointX;
	int					m_sPointY;
	int					m_ePointX;
	int					m_ePointY;
	
	RULE_POINT rulePoint;
	RULE_POINT_LIST m_rulePoint;
	

	BOOL				m_bMouseLBDown;
	char InServerAddress[20][256];
	DD_ENCODE_CONFIG_N9000_Ex m_ex[10];

	LONG m_userid[MAX_DIVIDE_NUM];

    BOOL			    m_bDrawRect;
	map<POINTERHANDLE, BOOL>      m_mShowRule;

	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV
	void StartLive();
	void StopLive();
	void StartAllLive();
	void StopAllLive();

	std::vector<std::thread> m_threads; // Used to store threads
	std::atomic<bool> m_isRunning; // Used to control the running state of the thread

	void StartLiveTest(int chnl);
	void StopLiveTest(int chnl);

	void GetChnnInfo(int chnn);
	void UpdateUI();
	void DrawGrid();
	BOOL m_frist;

	std::mutex m_playHandleMapLock;
	std::map<int, POINTERHANDLE> m_playHandleMap;

	DECLARE_MESSAGE_MAP()

public:
	void SetDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userId);
	void OnMove(int x, int y);
	void OnPTZCtrl(int id);
	void GetPremiterRuleIPC();
	void GetPremiterRuleNVR();
	void OnPTZCtrlStop(int id);
	void PaintDivide();
	virtual BOOL OnInitDialog();
	void InitText();
	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedCancel();
	afx_msg void OnBnClickedButtonLive();
	afx_msg void OnCbnSelchangeComboChannel();
	afx_msg void OnCbnSelchangeDevice();
	afx_msg void OnLiveCapture();
	afx_msg void OnLiveAudio();
	afx_msg void OnUpdateLiveAudio(CCmdUI *pCmdUI);
	afx_msg void OnBnClickedButtonColorDefault();
	afx_msg void OnBnClickedButtonColorSave();
	afx_msg void OnShowWindow(BOOL bShow, UINT nStatus);
	afx_msg void OnContextMenu(CWnd* /*pWnd*/, CPoint /*point*/);
	afx_msg void OnInitMenuPopup(CMenu* pPopupMenu, UINT nIndex, BOOL bSysMenu);
	afx_msg void OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	afx_msg void OnClickedDivide(UINT index);
	afx_msg void OnDBClickedDivide(UINT index);
	afx_msg void OnStnDblclickLiveArea();
	afx_msg void OnPaint();
	afx_msg void OnBnClickedButtonNear();
	afx_msg void OnBnClickedButtonFar();
	afx_msg void OnBnClickedButtonOut();
	afx_msg void OnBnClickedButtonIn();
	afx_msg void OnBnClickedButtonIris();
	afx_msg void OnBnClickedButtonAutoScan();
	afx_msg void OnBnClickedButtonPresetSet();
	afx_msg void OnBnClickedButtonPresetGo();
	afx_msg void OnBnClickedButtonPresetDel();
	afx_msg void OnBnClickedButtonCruiseSetup();
	afx_msg void OnBnClickedButtonTrackRecord();
	afx_msg void OnBnClickedButtonTrack();
	afx_msg void OnBnClickedButtonCruise();
	afx_msg void OnCbnSelchangeComboPreset();
	afx_msg void OnCbnSelchangeComboCruise();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	afx_msg void OnBnClickedButtonCapture();
	afx_msg void OnBnClickedButtonLivesave();

	static void CALLBACK LiveCallBack(POINTERHANDLE lLiveHandle, NET_SDK_FRAME_INFO frameInfo, BYTE *pBuffer, void *pUser);
	static void CALLBACK drawCallBack(POINTERHANDLE lLiveHandle, HDC hDC, void *pUser);
	static void CALLBACK yuvCallBack(POINTERHANDLE lLiveHandle, DECODE_FRAME_INFO frameInfo, void *pUser);

	HANDLE	m_RecFilehandle[MAX_DIVIDE_NUM];
	bool m_recNeedFormat[MAX_DIVIDE_NUM];
	CMyWaveOut	m_waveOut;
	afx_msg void OnBnClickedButtonManualAram();
	afx_msg void OnBnClickedBtnPtz3dCtrl();
	afx_msg void OnBnClickedButtonCaptureJpeg();
	afx_msg void OnBnClickedBtnMakeiframe();
	afx_msg void OnBnClickedButtonAutoScan2();
	
	afx_msg void OnCbnSelchangeComboStreamtype();
    afx_msg void OnCbnSelchangeComboFisheyemode();
    afx_msg void OnBnClickedButtonDrawrect();
	afx_msg void OnBnClickedButtonRefreshrect();
	afx_msg LRESULT OnDeviceChange(WPARAM wParam, LPARAM lParam);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	bool GuidToString(const GUID& guid, char* pGUIDStr);
	GUID GetGuidFromString(const char* pGUIDStr);

	afx_msg void OnBnClickedButtonAllLive();
};
