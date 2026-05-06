// PlayBackDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "SDKDEMO.h"
#include "PlayBackDlg.h"
#include <cmath>
#include "strdef.h"
#include <vector>

// CPlayBackDlg 对话框

IMPLEMENT_DYNAMIC(CPlayBackDlg, CDialog)

CPlayBackDlg::CPlayBackDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CPlayBackDlg::IDD, pParent)
	, m_isPlay(FALSE)
	, m_playbackHandle(-1)
	, m_timeElapsed(0)
	, m_currentSpeed(NET_SDK_RPB_SPEED_1X)
	, m_playbackPos(0)
	, m_volume(0)
	, m_isOpenAudio(FALSE)
	, m_isPause(FALSE)
	, m_isDraging(FALSE)
	, m_isSavingData(FALSE)
	, m_bMultiChannelsPlaybackMode(FALSE)
{
	m_pPBAudioOutBuffer = NULL;
}

CPlayBackDlg::~CPlayBackDlg()
{
	if (m_pPBAudioOutBuffer)
	{
		delete []m_pPBAudioOutBuffer;
		m_pPBAudioOutBuffer = NULL;
	}
}

void CPlayBackDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_SLIDER_PLAYPOS, m_playbackPosSlider);
	DDX_Slider(pDX, IDC_SLIDER_PLAYPOS, m_playbackPos);
	DDX_Slider(pDX, IDC_SLIDER_VOLUME, m_volume);
}


BEGIN_MESSAGE_MAP(CPlayBackDlg, CDialog)
	ON_BN_CLICKED(IDOK, &CPlayBackDlg::OnBnClickedOk)
	ON_BN_CLICKED(IDCANCEL, &CPlayBackDlg::OnBnClickedCancel)
	ON_BN_CLICKED(IDC_BUTTON_PLAYBACK, &CPlayBackDlg::OnBnClickedButtonPlayback)
	ON_BN_CLICKED(IDC_BUTTON_STOP, &CPlayBackDlg::OnBnClickedButtonStop)
	ON_BN_CLICKED(IDC_BUTTON_REW, &CPlayBackDlg::OnBnClickedButtonRew)
	ON_BN_CLICKED(IDC_BUTTON_FF, &CPlayBackDlg::OnBnClickedButtonFf)
	ON_BN_CLICKED(IDC_BUTTON_FRAME, &CPlayBackDlg::OnBnClickedButtonFrame)
	ON_WM_HSCROLL()
	ON_WM_MOVE()
	ON_WM_TIMER()
	ON_NOTIFY(NM_RELEASEDCAPTURE, IDC_SLIDER_PLAYPOS, &CPlayBackDlg::OnNMReleasedcaptureSliderPlaypos)
	ON_WM_INITMENUPOPUP()
	ON_COMMAND(ID_LIVE_AUDIO, &CPlayBackDlg::OnLiveAudio)
	ON_UPDATE_COMMAND_UI(ID_LIVE_AUDIO, &CPlayBackDlg::OnUpdateLiveAudio)
	ON_COMMAND(ID_LIVE_CAPTURE, &CPlayBackDlg::OnLiveCapture)
	ON_COMMAND_RANGE(ID_PLAYBACKSPEED_1_32x, ID_PLAYBACKSPEED_32X, &CPlayBackDlg::OnChangeSpeed)
	ON_UPDATE_COMMAND_UI_RANGE(ID_PLAYBACKSPEED_1_32x, ID_PLAYBACKSPEED_32X, &CPlayBackDlg::OnUpdateSpeed)
	ON_WM_CONTEXTMENU()
	ON_STN_CLICKED(IDC_STATIC_SPEED, &CPlayBackDlg::OnStnClickedStaticSpeed)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BUTTON_PLAYBACKSAVE, &CPlayBackDlg::OnBnClickedButtonPlaybacksave)
	ON_CBN_SELCHANGE(IDC_COMBO_Playback_Channels, &CPlayBackDlg::OnCbnSelchangeComboPlaybackChannels)
	ON_BN_CLICKED(IDC_BUTTON3, &CPlayBackDlg::OnBnClickedButton3)
	ON_MESSAGE(WM_USER + 100, &CPlayBackDlg::OnCustomSliderClick)
	ON_CBN_SELCHANGE(IDC_COMBO_PLAYSYNC_VOL, &CPlayBackDlg::OnCbnSelchangeComboPlaysyncVol)
END_MESSAGE_MAP()


// CPlayBackDlg 消息处理程序

void CPlayBackDlg::OnBnClickedOk()
{
	// TODO: 在此添加控件通知处理程序代码
	//OnOK();
}

void CPlayBackDlg::OnBnClickedCancel()
{
	KillTimer(2020);
	KillTimer(202);
	
	if (m_playbackHandle > 0)
	{
		if (m_bMultiChannelsPlaybackMode)
		{
			NET_SDK_PlayBackControlSync( NET_SDK_PLAYCTRL_STOPAUDIO, 0, NULL);
			NET_SDK_StopPlayBackSync();
		}
		else
		{
			NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_STOPAUDIO, 0, NULL);
			NET_SDK_StopPlayBack(m_playbackHandle);
		}
		
		m_playbackHandle = -1;
	}
	m_isPlay = FALSE;
	OnCancel();
}

#define MULTI_CHANNEL_REPLAY
void CPlayBackDlg::OnBnClickedButtonPlayback()
{
	CSliderCtrl* posCtrl = (CSliderCtrl*)GetDlgItem(IDC_SLIDER_PLAYPOS);
	CTime start(m_startTime.year + 1900, m_startTime.month + 1, m_startTime.mday, m_startTime.hour,
		m_startTime.minute, m_startTime.second);
	CTime end(m_endTime.year + 1900, m_endTime.month + 1, m_endTime.mday, m_endTime.hour,
		m_endTime.minute, m_endTime.second);
	const int timeLen = end.GetTime() - start.GetTime();
	posCtrl->SetRange(0, timeLen);
	if (m_isPlay && !m_isPause)
	{
		if (m_bMultiChannelsPlaybackMode)
		{
			NET_SDK_PlayBackControlSync( NET_SDK_PLAYCTRL_PAUSE, 0, NULL);
		}
		else
		{
			BOOL ret = NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_PAUSE, 0, NULL);
		}
		

		m_isPause = TRUE;
	}
	else
	{
		if (m_playbackHandle < 0)
		{
			CComboBox* pComChannels = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_Playback_Channels));
			if (pComChannels)
			{
				m_bMultiChannelsPlaybackMode = (pComChannels->GetCurSel() > 0) ? (TRUE) : (FALSE);
			}
			else
			{
				m_bMultiChannelsPlaybackMode = FALSE;
			}
			
			POINTERHANDLE handle = 0;
			if (m_bMultiChannelsPlaybackMode)
			{
				LONG ch[32] = {m_channel, m_channel+1, m_channel+2, m_channel+3};
				HWND arrHwnd[32] = {0};
				arrHwnd[0] = GetDlgItem(IDC_PLAYBACK_AREA)->GetSafeHwnd();
				arrHwnd[1] = GetDlgItem(IDC_PLAYBACK_AREA2)->GetSafeHwnd();
				arrHwnd[2] = GetDlgItem(IDC_PLAYBACK_AREA3)->GetSafeHwnd();
				arrHwnd[3] = GetDlgItem(IDC_PLAYBACK_AREA4)->GetSafeHwnd();

				handle = NET_SDK_PlayBackByTimeSync(m_userID, ch, 4, &m_startTime, &m_endTime, arrHwnd, 0);
			}
			else
			{
				HWND wnd = GetDlgItem(IDC_PLAYBACK_AREA)->GetSafeHwnd();
				handle = NET_SDK_PlayBackByTime(m_userID, &m_channel, 1, &m_startTime, &m_endTime, &wnd);
			}

			if (handle > 0)
			{
				SetTimer(2020, 1000, NULL);
				m_playbackHandle = handle;
				m_isPlay = TRUE;
				m_isPause = FALSE;
				m_timeElapsed = 0;
				BOOL rret = NET_SDK_SetPlayDataCallBack(handle, PLayCBFun, this);

                NET_SDK_SetPlayYUVCallBack(handle, yuvCallBack, this);

				WAVEFORMATEX wfx;
				wfx.wFormatTag = WAVE_FORMAT_PCM;
				wfx.nChannels = 1;
				wfx.wBitsPerSample = 16;
				wfx.nSamplesPerSec = 8000;
				wfx.nBlockAlign = 2;
				wfx.nAvgBytesPerSec = 16000;
				wfx.cbSize = 0;
				m_PlaybackWaveOut.Start(wfx);
			}
			else
			{
				DWORD LastError = NET_SDK_GetLastError();
				if (LastError == NET_SDK_DVR_NORESOURCE)
				{
					AfxMessageBox(_T("No resource!"));
				}
				else if (LastError == NET_SDK_BUSY)
				{
					AfxMessageBox(_T("device BUSY!"));
				}
				else
				{
					AfxMessageBox(_T("Faild!"));
				}

			}
		}
		else
		{
			if (m_bMultiChannelsPlaybackMode)
			{
				NET_SDK_PlayBackControlSync( NET_SDK_PLAYCTRL_RESUME, 0, NULL);
			}
			else
			{
				NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_RESUME, 0, NULL);
			}
			
			m_isPlay = TRUE;
			m_isPause = FALSE;
		}
		m_currentSpeed = NET_SDK_RPB_SPEED_1X;
	}
	UpdateUI();
}

void CPlayBackDlg::OnBnClickedButtonStop()
{
	KillTimer(2020);
	KillTimer(202);
	if (m_bMultiChannelsPlaybackMode)
	{
		NET_SDK_StopPlayBackSync();
	}
	else
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_STOPAUDIO, 0, NULL);
		NET_SDK_StopPlayBack(m_playbackHandle);
	}
	
	NET_SDK_ReleaseAudioDecoder(m_lPBAudioDecHandle);
	m_PlaybackWaveOut.Stop();

	m_playbackHandle = -1;
	m_isPlay = FALSE;
	
	GetDlgItem(IDC_PLAYBACK_AREA)->Invalidate();
	GetDlgItem(IDC_PLAYBACK_AREA2)->Invalidate();
	GetDlgItem(IDC_PLAYBACK_AREA3)->Invalidate();
	GetDlgItem(IDC_PLAYBACK_AREA4)->Invalidate();
	UpdateUI();
	m_playbackPos = 0;
	UpdateData(FALSE);
}

void CPlayBackDlg::OnBnClickedButtonRew()
{
	if (m_bMultiChannelsPlaybackMode)
	{
		NET_SDK_PlayBackControlSync( NET_SDK_PLAYCTRL_REW, m_currentSpeed, NULL);
	}
	else
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_REW, m_currentSpeed, NULL);
	}
	
	UpdateUI();
}

void CPlayBackDlg::OnBnClickedButtonFf()
{
	if (m_bMultiChannelsPlaybackMode)
	{
		NET_SDK_PlayBackControlSync( NET_SDK_PLAYCTRL_FF, m_currentSpeed, NULL);
	}
	else
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_FF, m_currentSpeed, NULL);
	}

	UpdateUI();
}

void CPlayBackDlg::OnBnClickedButtonFrame()
{
	if (m_bMultiChannelsPlaybackMode)
	{
		NET_SDK_PlayBackControlSync( NET_SDK_PLAYCTRL_FRAME, 0, NULL);
	}
	else
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_FRAME, 0, NULL);
	}
}

void CPlayBackDlg::OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar)
{
	UpdateData();

	CPoint point;
	GetCursorPos(&point);
	CRect rect;
	GetDlgItem(IDC_SLIDER_VOLUME)->GetWindowRect(&rect);

	if (rect.PtInRect(point))
	{
		unsigned short volume = 0;
		double temp = (((double)m_volume) / 100) * 0xffff;
		volume = (short )temp;
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_AUDIOVOLUME, volume, NULL);
		
	}

	CDialog::OnHScroll(nSBCode, nPos, pScrollBar);
}

void CPlayBackDlg::UpdateUI()
{
	GetDlgItem(IDC_BUTTON_REW)->EnableWindow(m_isPlay && !m_isPause);
	GetDlgItem(IDC_BUTTON_FF)->EnableWindow(m_isPlay && !m_isPause);
	GetDlgItem(IDC_BUTTON_STOP)->EnableWindow(m_isPlay);
	GetDlgItem(IDC_BUTTON3)->EnableWindow(m_isPause);
	GetDlgItem(IDC_BUTTON_FRAME)->EnableWindow(m_isPause);
	GetDlgItem(IDC_SLIDER_VOLUME)->EnableWindow(m_isPlay);
	
	if (m_isPlay && !m_isPause)
	{
		SetDlgItemText(IDC_BUTTON_PLAYBACK, _T("||"));
	}
	else
	{
		SetDlgItemText(IDC_BUTTON_PLAYBACK, _T(">"));
	}
	
	CString temp;
	switch(m_currentSpeed)
	{
	case NET_SDK_RPB_SPEED_1_32X:
		temp = _T("1/32x");
		break;
	case NET_SDK_RPB_SPEED_1_16X:
		temp = _T("1/16x");
		break;
	case NET_SDK_RPB_SPEED_1_8X:
		temp = _T("1/8x");
		break;
	case NET_SDK_RPB_SPEED_1_4X:
		temp = _T("1/4x");
		break;
	case NET_SDK_RPB_SPEED_1_2X:
		temp = _T("1/2x");
		break;
	case NET_SDK_RPB_SPEED_1X:
		temp = _T("1x");
		break;
	case NET_SDK_RPB_SPEED_2X:
		temp = _T("2x");
		break;
	case NET_SDK_RPB_SPEED_4X:
		temp = _T("4x");
		break;
	case NET_SDK_RPB_SPEED_8X:
		temp = _T("8x");
		break;
	case NET_SDK_RPB_SPEED_16X:
		temp = _T("16x");
		break;
	case NET_SDK_RPB_SPEED_32X:
		temp = _T("32x");
		break;
	}
	SetDlgItemText(IDC_STATIC_SPEED, temp);

	if (m_isSavingData)
	{
		CString text;
		text.LoadStringA(IDS_STOP);
		SetDlgItemText(IDC_BUTTON_PLAYBACKSAVE, text);
	}
	else
	{
		CString text;
		text.LoadStringA(IDS_SAVE);
		SetDlgItemText(IDC_BUTTON_PLAYBACKSAVE, text);
	}
}

BOOL CPlayBackDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	UpdateUI();

	m_volume = 50;

	UpdateData(FALSE);

	// 对应画布的声音
	CComboBox* pComVols = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_PLAYSYNC_VOL));
	if (pComVols)
	{
		pComVols->AddString(_T("1"));
		pComVols->AddString(_T("2"));
		pComVols->AddString(_T("3"));
		pComVols->AddString(_T("4"));
		pComVols->SetCurSel(0);
	}


	CComboBox* pComChannels = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_Playback_Channels));
	if (pComChannels)
	{
		pComChannels->AddString(_T("1"));
		pComChannels->AddString(_T("4"));
		pComChannels->SetCurSel(0);
	}
	GetDlgItem(IDC_PLAYBACK_AREA2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_PLAYBACK_AREA3)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_PLAYBACK_AREA4)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_PLAYBACK_AREA)->MoveWindow(12, 10, 766, 535);
	InitText();
	return TRUE;  // return TRUE unless you set the focus to a control
	// 异常: OCX 属性页应返回 FALSE
}

void CPlayBackDlg::InitText()
{
	// 设置文本
	std::vector<std::vector<int>> uiContainer{
		{IDS_VOLUME, IDC_STATIC_VOLUME},
		{ IDS_SPEED, IDC_STATIC_SPEED },
		{ IDS_PLAYBACK_NUM, IDC_STATIC_PLAYBACK_NUM },
		{ IDS_SAVE, IDC_BUTTON_PLAYBACKSAVE },
	};

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		SetDlgItemTextA(uiContainer[i][1], text);
	}
}

void CPlayBackDlg::refreshPlayPos()
{
	UpdateData();

	CTime start(m_startTime.year + 1900, m_startTime.month + 1, m_startTime.mday, m_startTime.hour,
		m_startTime.minute, m_startTime.second);
	CTime end(m_endTime.year + 1900, m_endTime.month + 1, m_endTime.mday, m_endTime.hour,
		m_endTime.minute, m_endTime.second);

	LONG pos = m_playbackPos + start.GetTime();

	KillTimer(2020);

	if (m_bMultiChannelsPlaybackMode)
	{
		NET_SDK_PlayBackControlSync(NET_SDK_PLAYCTRL_SETPOS, pos, NULL);
	}
	else
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_SETPOS, pos, NULL);
	}
	SetTimer(202, 100, NULL);

}

void CPlayBackDlg::OnMove(int x, int y)
{
	CDialog::OnMove(x, y);
}

void CPlayBackDlg::OnTimer(UINT_PTR nIDEvent)
{
	if (nIDEvent == 202)
	{
		UpdateData();
		DD_TIME t = {0};
		BOOL ret = NET_SDK_GetPlayBackOsdTime(m_playbackHandle, &t);

		if (!ret)
		{
			//KillTimer(2020);
			return;
		}

		CTime now(t.year + 1900, t.month + 1, t.mday, t.hour, t.minute, t.second);
		CTime start(m_startTime.year + 1900, m_startTime.month + 1, m_startTime.mday, m_startTime.hour,
			m_startTime.minute, m_startTime.second);
		CTime end(m_endTime.year + 1900, m_endTime.month + 1, m_endTime.mday, m_endTime.hour,
			m_endTime.minute, m_endTime.second);

		int pos = now.GetTime() - start.GetTime();

		if (abs(pos - m_playbackPos) <= 0)
		{
			KillTimer(202);
			SetTimer(2020, 1000, NULL);
		}
	}
	else if (nIDEvent == 2020 && !m_isDraging) //播放进度
	{
		if (m_isPlay)
		{	
			CRect rect;
			GetDlgItem(IDC_PLAYBACK_AREA)->GetWindowRect(&rect);
			CPoint point;
			GetCursorPos(&point);
			if (rect.PtInRect(point) && (GetAsyncKeyState(VK_LBUTTON) >> 14))
			{
				return;
			}

			DD_TIME t = {0};
			BOOL ret = NET_SDK_GetPlayBackOsdTime(m_playbackHandle, &t);
			
			if (!ret)
			{
				//KillTimer(2020);
				CSliderCtrl* posCtrl = (CSliderCtrl*)GetDlgItem(IDC_SLIDER_PLAYPOS);
				if (m_playbackPos >= posCtrl->GetRangeMax() || m_playbackPos < 0)
				{
					OnBnClickedButtonStop();
				}
				return;
			}

			CTime now(t.year + 1900, t.month + 1, t.mday, t.hour, t.minute, t.second);
			CTime start(m_startTime.year + 1900, m_startTime.month + 1, m_startTime.mday, m_startTime.hour,
				m_startTime.minute, m_startTime.second);
			CTime end(m_endTime.year + 1900, m_endTime.month + 1, m_endTime.mday, m_endTime.hour,
				m_endTime.minute, m_endTime.second);

			m_playbackPos = now.GetTime() - start.GetTime();
			UpdateData(FALSE);
// 			if (m_playbackPos > 100 || m_playbackPos < 0)  //这里会导致提前关闭
// 			{
// 				OnBnClickedButtonStop();
// 			}
		}
	}

	CDialog::OnTimer(nIDEvent);
}

void CPlayBackDlg::OnNMReleasedcaptureSliderPlaypos(NMHDR *pNMHDR, LRESULT *pResult)
{
	refreshPlayPos();
	*pResult = 0;
}

void CPlayBackDlg::OnInitMenuPopup(CMenu* pPopupMenu, UINT nIndex, BOOL bSysMenu)
{
		//CDialog::OnInitMenuPopup(pPopupMenu, nIndex, bSysMenu);

	// TODO: Add your message handler code here
	ASSERT(pPopupMenu != NULL);
	// Check the enabled state of various menu items.

	CCmdUI state;
	state.m_pMenu = pPopupMenu;
	ASSERT(state.m_pOther == NULL);
	ASSERT(state.m_pParentMenu == NULL);

	// Determine if menu is popup in top-level menu and set m_pOther to
	// it if so (m_pParentMenu == NULL indicates that it is secondary popup).
	HMENU hParentMenu;
	if (AfxGetThreadState()->m_hTrackingMenu == pPopupMenu->m_hMenu)
		state.m_pParentMenu = pPopupMenu;    // Parent == child for tracking popup.
	else if ((hParentMenu = ::GetMenu(m_hWnd)) != NULL)
	{
		CWnd* pParent = this;
		// Child windows don't have menus--need to go to the top!
		if (pParent != NULL &&
			(hParentMenu = ::GetMenu(pParent->m_hWnd)) != NULL)
		{
			int nIndexMax = ::GetMenuItemCount(hParentMenu);
			for (int nIndex = 0; nIndex < nIndexMax; nIndex++)
			{
				if (::GetSubMenu(hParentMenu, nIndex) == pPopupMenu->m_hMenu)
				{
					// When popup is found, m_pParentMenu is containing menu.
					state.m_pParentMenu = CMenu::FromHandle(hParentMenu);
					break;
				}
			}
		}
	}

	state.m_nIndexMax = pPopupMenu->GetMenuItemCount();
	for (state.m_nIndex = 0; state.m_nIndex < state.m_nIndexMax;
		state.m_nIndex++)
	{
		state.m_nID = pPopupMenu->GetMenuItemID(state.m_nIndex);
		if (state.m_nID == 0)
			continue; // Menu separator or invalid cmd - ignore it.

		ASSERT(state.m_pOther == NULL);
		ASSERT(state.m_pMenu != NULL);
		if (state.m_nID == (UINT)-1)
		{
			// Possibly a popup menu, route to first item of that popup.
			state.m_pSubMenu = pPopupMenu->GetSubMenu(state.m_nIndex);
			if (state.m_pSubMenu == NULL ||
				(state.m_nID = state.m_pSubMenu->GetMenuItemID(0)) == 0 ||
				state.m_nID == (UINT)-1)
			{
				continue;       // First item of popup can't be routed to.
			}
			state.DoUpdate(this, TRUE);   // Popups are never auto disabled.
		}
		else
		{
			// Normal menu item.
			// Auto enable/disable if frame window has m_bAutoMenuEnable
			// set and command is _not_ a system command.
			state.m_pSubMenu = NULL;
			state.DoUpdate(this, FALSE);
		}

		// Adjust for menu deletions and additions.
		UINT nCount = pPopupMenu->GetMenuItemCount();
		if (nCount < state.m_nIndexMax)
		{
			state.m_nIndex -= (state.m_nIndexMax - nCount);
			while (state.m_nIndex < nCount &&
				pPopupMenu->GetMenuItemID(state.m_nIndex) == state.m_nID)
			{
				state.m_nIndex++;
			}
		}
		state.m_nIndexMax = nCount;
	}

}

void CPlayBackDlg::OnLiveAudio()
{
	if (m_isOpenAudio)
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_STOPAUDIO, NET_SDK_RPB_SPEED_1X, NULL);
		m_isOpenAudio = FALSE;
	}	
	else
	{
		unsigned short volume = 0;
		double temp = (((double)m_volume) / 100) * 0xffff;
		volume = (short )temp;
		UpdateData();
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_STARTAUDIO, NET_SDK_RPB_SPEED_1X, NULL);
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_AUDIOVOLUME, volume, NULL);
		m_isOpenAudio = TRUE;
	}
}

void CPlayBackDlg::OnUpdateLiveAudio(CCmdUI *pCmdUI)
{
	if (m_isOpenAudio)
	{
		CString text;
		text.LoadStringA(IDS_CLOSE_AUDIO);
		pCmdUI->SetText(text);
	}
	else
	{
		CString text;
		text.LoadStringA(IDS_START_AUDIO);
		pCmdUI->SetText(text);
	}
}

void CPlayBackDlg::OnLiveCapture()
{
	//CFileDialog dlg(FALSE, _T("bmp"), _T("sample.bmp"), OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, _T("bmp files(*.bmp)|*.bmp||"));
	CFileDialog dlg(FALSE, _T("jpg"), _T("sample.jpg"), OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, _T("jpg files(*.jpg)|*.jpg||"));
	if (IDOK == dlg.DoModal())
	{
		CString pathName = dlg.GetPathName();
		BOOL ret = NET_SDK_PlayBackCaptureFile(m_playbackHandle, m_channel, pathName.GetBuffer());
		if (!ret)
		{
			CString text;
			text.LoadStringA(IDS_SNAP_FAILED);
			AfxMessageBox(text);
		}
	}
}

void CPlayBackDlg::OnContextMenu(CWnd* pWnd, CPoint point)
{
	CRect rect;
	GetDlgItem(IDC_PLAYBACK_AREA)->GetWindowRect(&rect);\
	if (m_isPlay && rect.PtInRect(point))
	{
		CPoint p;
		GetCursorPos(&p);

		CMenu menu;
		menu.LoadMenu(IDR_MENU_POPUP);
		menu.GetSubMenu(0)->TrackPopupMenu(TPM_LEFTALIGN, p.x, p.y, this);
	}
}

void CPlayBackDlg::OnStnClickedStaticSpeed()
{
	CPoint point;
	GetCursorPos(&point);

	CMenu menu;
	menu.LoadMenu(IDR_MENU_POPUP);
	menu.GetSubMenu(1)->TrackPopupMenu(TPM_LEFTALIGN, point.x, point.y, this);
}

void CPlayBackDlg::OnChangeSpeed(UINT nID)
{
	m_currentSpeed = NET_SDK_RPB_SPEED_1_32X + nID - ID_PLAYBACKSPEED_1_32x;
	UpdateUI();
}

void CPlayBackDlg::OnUpdateSpeed( CCmdUI *pCmdUI )
{
	if (pCmdUI->m_nID == (m_currentSpeed - NET_SDK_RPB_SPEED_1_32X) + ID_PLAYBACKSPEED_1_32x)
	{
		pCmdUI->SetCheck(TRUE);
	}
}

BOOL CPlayBackDlg::PreTranslateMessage(MSG* pMsg)
{
	if (pMsg->message == WM_LBUTTONDOWN)
	{
		if (pMsg->hwnd == GetDlgItem(IDC_SLIDER_PLAYPOS)->GetSafeHwnd())
		{
			m_isDraging = TRUE;
		}
	}
	if (pMsg->message == WM_LBUTTONUP)
	{
		if (pMsg->hwnd == GetDlgItem(IDC_SLIDER_PLAYPOS)->GetSafeHwnd())
		{
			m_isDraging = FALSE;
		}
	}
	return CDialog::PreTranslateMessage(pMsg);
}

void CPlayBackDlg::OnPaint()
{
	CPaintDC dc(this); // device context for painting
	if (m_isPlay && m_isPause)
	{
		BOOL ret = NET_SDK_RefreshPlay(m_playbackHandle);
	}
	// 不为绘图消息调用 CDialog::OnPaint()
}

void CPlayBackDlg::OnBnClickedButtonPlaybacksave()
{
	if (m_isSavingData)
	{
		BOOL ret = NET_SDK_StopPlayBackSave(m_playbackHandle, m_channel);
		if (ret)
		{
			m_isSavingData = FALSE;
		}
	}
	else
	{
		CFileDialog dlg(FALSE, _T(".avi"), NULL, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, _T("avi files(*.avi)|*.avi||"));
		if (IDOK == dlg.DoModal())
		{

			BOOL ret = NET_SDK_PlayBackSaveData(m_playbackHandle, m_channel, dlg.GetPathName().GetBuffer());
			if (ret)
			{
				m_isSavingData = TRUE;
			}
			else
			{
				AfxMessageBox(_T("ERROR!"));
			}
		}
	}
	UpdateUI();
}

void CALLBACK CPlayBackDlg::drawCallBack( POINTERHANDLE lLiveHandle, HDC hDC, void *pUser )
{
	CPlayBackDlg *pThis = reinterpret_cast<CPlayBackDlg *>(pUser);

	//TextOut(hDC, 10, 10, _T("hello world!"), _tcslen(_T("hello world!")));
}

void CALLBACK CPlayBackDlg::PLayCBFun(POINTERHANDLE lPlayHandle, NET_SDK_FRAME_INFO frameInfo, BYTE *pBuffer, void *pUser)
{
	/*if (frameInfo.frameType == 0x0a)
	{
	TRACE("frameType:%d, dataLen:%d\n", frameInfo.frameType, frameInfo.length);
	}
	else
	{
	TRACE("frameType:%d, dataLen:%d\n", frameInfo.frameType, frameInfo.length);
	}*/

	CPlayBackDlg *pThis = reinterpret_cast<CPlayBackDlg *>(pUser);
	/*if (frameInfo.frameType == DD_FRAME_TYPE_VIDEO_FORMAT)
	{
	TRACE("frameInfo.length = %d, sizeof(BITMAPINFOHEADER) = %d \n", frameInfo.length , sizeof(BITMAPINFOHEADER));
	if(frameInfo.length == sizeof(BITMAPINFOHEADER))
	{
	BITMAPINFOHEADER *bitmap = (BITMAPINFOHEADER *)pBuffer;
	if(bitmap->biCompression == mmioFOURCC('H', '2', '6', '4'))
	{
	TRACE("is H264 \n");
	}
	else if(bitmap->biCompression == mmioFOURCC('H', 'E', 'V', 'C'))
	{
	TRACE("is H265 \n");
	}
	TRACE("biCompression = %d, biWidth =%d, biHeight = %d 264=%d, 265=%d \n", bitmap->biCompression, bitmap->biWidth, bitmap->biHeight, mmioFOURCC('H', '2', '6', '4'), mmioFOURCC('H', 'E', 'V', 'C'));

	}
	}*/
	if((frameInfo.frameType == DD_FRAME_TYPE_AUDIO_FORMAT))
	{
		int i=0 ;
		if (pThis->m_lPBAudioDecHandle > 0) {
			NET_SDK_ReleaseAudioDecoder(pThis->m_lPBAudioDecHandle);
		}
		pThis->m_lPBAudioDecHandle = NET_SDK_InitAudioDecoder(pBuffer, frameInfo.length);
	}
	else if(frameInfo.frameType == DD_FRAME_TYPE_AUDIO)
	{
		//TRACE("DD_FRAME_TYPE_AUDIO lLiveHandle= %0xld\n", lPlayHandle);
		if (!pThis->m_pPBAudioOutBuffer)
		{
			pThis->m_pPBAudioOutBuffer = new unsigned char [3200];
		}
		ASSERT(pThis->m_pPBAudioOutBuffer);
		int outLen = 0;
		NET_SDK_DecodeAudioFrame(pThis->m_lPBAudioDecHandle, pBuffer, frameInfo.length, pThis->m_pPBAudioOutBuffer, &outLen);
		pThis->m_PlaybackWaveOut.WriteBuf(pThis->m_pPBAudioOutBuffer, outLen);
	}
}

// 回调的数据格式是 YUV420
void CALLBACK CPlayBackDlg::yuvCallBack( POINTERHANDLE lPlayHandle, DECODE_FRAME_INFO frameInfo, void *pUser )
{
	//TRACE("is receice YUV data \n");
//     FILE *pFile = fopen("./test.yuv", "wb");
//     int len = 0;
//     len = fwrite(frameInfo.pData, frameInfo.dwLen, 1, pFile);
//     fclose( pFile);
}

void CPlayBackDlg::OnCbnSelchangeComboPlaybackChannels()
{
	CComboBox* pComChannels = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_Playback_Channels));
	if (pComChannels)
	{
		if (pComChannels->GetCurSel() > 0)
		{
			GetDlgItem(IDC_PLAYBACK_AREA)->MoveWindow(12, 10, 381, 268);
			GetDlgItem(IDC_PLAYBACK_AREA2)->ShowWindow(SW_SHOW);
			GetDlgItem(IDC_PLAYBACK_AREA3)->ShowWindow(SW_SHOW);
			GetDlgItem(IDC_PLAYBACK_AREA4)->ShowWindow(SW_SHOW);
		}
		else
		{
			GetDlgItem(IDC_PLAYBACK_AREA2)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_PLAYBACK_AREA3)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_PLAYBACK_AREA4)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_PLAYBACK_AREA)->MoveWindow(12, 10, 766, 535);
		}
		this->Invalidate();	
	}
}


void CPlayBackDlg::OnBnClickedButton3()
{
	// TODO: 在此添加控件通知处理程序代码
	if (m_bMultiChannelsPlaybackMode)
	{
		NET_SDK_PlayBackControlSync(NET_SDK_PLAYCTRL_PREVIOUS, 0, NULL);
	}
	else
	{
		NET_SDK_PlayBackControl(m_playbackHandle, NET_SDK_PLAYCTRL_PREVIOUS, 0, NULL);
	}
}

LRESULT CPlayBackDlg::OnCustomSliderClick(WPARAM wParam, LPARAM lParam)
{
	refreshPlayPos();
	return LRESULT();
}


void CPlayBackDlg::OnCbnSelchangeComboPlaysyncVol()
{
	CComboBox* pComVols = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_PLAYSYNC_VOL));
	if (pComVols)
	{
		int channel = pComVols->GetCurSel();

		// 关闭声音
		for (int i = 0; i < 4; i++)
		{
			auto handle = NET_SDK_GetPlayBackSyncHandle(m_userID, m_channel+i);
			NET_SDK_PlayBackControl(handle, NET_SDK_PLAYCTRL_STOPAUDIO, NET_SDK_RPB_SPEED_1X, NULL);
		}

		// 打开声音
		auto handle = NET_SDK_GetPlayBackSyncHandle(m_userID, channel);
		unsigned short volume = 0;
		double temp = (((double)m_volume) / 100) * 0xffff;
		volume = (short)temp;
		UpdateData();
		NET_SDK_PlayBackControl(handle, NET_SDK_PLAYCTRL_STARTAUDIO, NET_SDK_RPB_SPEED_1X, NULL);
		NET_SDK_PlayBackControl(handle, NET_SDK_PLAYCTRL_AUDIOVOLUME, volume, NULL);
		m_isOpenAudio = TRUE;
	}
}
