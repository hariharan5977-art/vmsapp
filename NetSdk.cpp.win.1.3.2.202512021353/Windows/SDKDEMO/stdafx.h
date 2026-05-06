// stdafx.h : an include file for standard system include files.
// or frequently used but not frequently changed
// project-specific include files

#pragma once

#ifndef _SECURE_ATL
#define _SECURE_ATL 1
#endif

#ifndef VC_EXTRALEAN
#define VC_EXTRALEAN		// Exclude rarely used material from Windows headers
#endif

// If you must use a platform prior to the one specified below, modify the definition below.
// For the latest information on the corresponding values for different platforms, please refer to MSDN.
#ifndef WINVER				// Allows the use of features specific to Windows XP or later.
#define WINVER 0x0501		// Change this value to the appropriate value for other versions of Windows.
#endif

#ifndef _WIN32_WINNT		// Allows the use of features specific to Windows XP or later.
#define _WIN32_WINNT 0x0501	// Change this value to the appropriate value for other versions of Windows.
#endif						

#ifndef _WIN32_WINDOWS		// Allows the use of features specific to Windows 98 or later.
#define _WIN32_WINDOWS 0x0410 // Change it to the appropriate value for Windows Me or later.
#endif

#ifndef _WIN32_IE			// Allows the use of features specific to IE 6.0 or later.
#define _WIN32_IE 0x0600	// Change this value to the appropriate value for other versions of IE.
#endif

#define _ATL_CSTRING_EXPLICIT_CONSTRUCTORS	// Some CString constructors will be explicitly

// Turns off MFC's ability to hide certain common but often safely ignored warning messages.
#define _AFX_ALL_WARNINGS
#include <afxwin.h>         // MFC Core and Standard Components
#include <afxext.h>         // MFC Extensions


#include <afxdisp.h>        // MFC Automation Class



#ifndef _AFX_NO_OLE_SUPPORT
#include <afxdtctl.h>		// MFC Support for Internet Explorer 4 Public Controls
#endif
#ifndef _AFX_NO_AFXCMN_SUPPORT
#include <afxcmn.h>			// MFC Support for Windows Public Controls
#endif // _AFX_NO_AFXCMN_SUPPORT




#include <WinSock2.h>
#include <afxcontrolbars.h>

#define ARRSIZE(x)	(sizeof(x)/sizeof(x[0]))
#define GETBIT(x)	((test >> (x)) & 0x1)
#define SETBIT(x, y)	((x) |= 0x1 << (y))
int GetBitPos(unsigned long);

#define WM_MSG_CALLBACK	WM_USER + 100
#define WM_SHOW_MSG_DLG WM_USER + 101
#define WM_UPDATE_DEVICE_TREE WM_USER + 102

//#include "vld/include/vld.h"


#ifdef _UNICODE
#if defined _M_IX86
#pragma comment(linker,"/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='x86' publicKeyToken='6595b64144ccf1df' language='*'\"")
#elif defined _M_IA64
#pragma comment(linker,"/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='ia64' publicKeyToken='6595b64144ccf1df' language='*'\"")
#elif defined _M_X64
#pragma comment(linker,"/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='amd64' publicKeyToken='6595b64144ccf1df' language='*'\"")
#else
#pragma comment(linker,"/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='*' publicKeyToken='6595b64144ccf1df' language='*'\"")
#endif
#endif
