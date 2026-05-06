#pragma once

#ifndef __AFXWIN_H__
	#error "Include ¡°stdafx.h¡± before including this file to generate the PCH file."
#endif

#include "resource.h"
#include "DVR_NET_SDK.h"


class CSDKDEMOApp : public CWinApp
{
public:
	CSDKDEMOApp();
	~CSDKDEMOApp();

	public:
	virtual BOOL InitInstance();

	DECLARE_MESSAGE_MAP()
public:
	LONG				m_lUserID;
	NET_SDK_DEVICEINFO	m_deviceInfo;
	virtual int ExitInstance();
};

extern CSDKDEMOApp theApp;