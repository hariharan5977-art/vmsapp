// SdkHtmlView.cpp: 实现文件
//

#include "stdafx.h"
#include "SDKDEMO.h"
#include "SdkHtmlView.h"


// SdkHtmlView

IMPLEMENT_DYNCREATE(SdkHtmlView, CHtmlView)

SdkHtmlView::SdkHtmlView(CString htmlContent) :
	m_htmlContent(htmlContent)
{

}

SdkHtmlView::~SdkHtmlView()
{
}

void SdkHtmlView::DoDataExchange(CDataExchange* pDX)
{
	CHtmlView::DoDataExchange(pDX);
}

BEGIN_MESSAGE_MAP(SdkHtmlView, CHtmlView)
	ON_WM_MOUSEACTIVATE()
	ON_WM_DESTROY()
	ON_WM_SIZE()
END_MESSAGE_MAP()


// CBaseHtmlView 诊断

#ifdef _DEBUG
void SdkHtmlView::AssertValid() const
{
	CHtmlView::AssertValid();
}

void SdkHtmlView::Dump(CDumpContext& dc) const
{
	CHtmlView::Dump(dc);
}
#endif //_DEBUG


// CBaseHtmlView 消息处理程序


void SdkHtmlView::PostNcDestroy()
{
	// TODO: 在此添加专用代码和/或调用基类

	//CWnd::PostNcDestroy();
}


int SdkHtmlView::OnMouseActivate(CWnd* pDesktopWnd, UINT nHitTest, UINT message)
{
	// TODO: 在此添加消息处理程序代码和/或调用默认值

	return CWnd::OnMouseActivate(pDesktopWnd, nHitTest, message);
}


void SdkHtmlView::OnDestroy()
{
	if (m_pBrowserApp)
	{
		m_pBrowserApp.Release();
		m_pBrowserApp = NULL;
	}
	CWnd::OnDestroy();

	// TODO: 在此处添加消息处理程序代码
}


void SdkHtmlView::OnSize(UINT nType, int cx, int cy)
{
	CHtmlView::OnSize(nType, cx, cy);

	// TODO: 在此处添加消息处理程序代码
	if (::IsWindow(m_wndBrowser.m_hWnd))
	{
		CRect rect;
		GetClientRect(rect);
		LONG lWindows = GetWindowLong(GetParent()->GetSafeHwnd(), GWL_EXSTYLE);
		/*		::AdjustWindowRectEx(rect, GetStyle(), FALSE, WS_CLIPSIBLINGS);*/
		::AdjustWindowRectEx(rect, GetStyle(), FALSE, lWindows);

		m_wndBrowser.SetWindowPos(NULL, rect.left, rect.top, rect.Width(), rect.Height(), SWP_NOACTIVATE | SWP_NOZORDER);

	}
}


void SdkHtmlView::OnInitialUpdate()
{
	CHtmlView::OnInitialUpdate();

	Navigate2(_T("about:blank"));


}

void SdkHtmlView::OnLoadHtmlString(CString html)
{
	LoadHtmlContent(html);
}


void SdkHtmlView::OnDocumentComplete(LPCTSTR lpszURL)
{
	// TODO: 在此添加专用代码和/或调用基类
// 	CRect rect;
// 	GetParent()->GetWindowRect(&rect);
// 	::MoveWindow(GetSafeHwnd(), 0, 0, 600, 300, TRUE);
	CHtmlView::OnDocumentComplete(lpszURL);
}

BOOL SdkHtmlView::CreateFromStatic(UINT nID, CWnd* pParent, CString html)
{
	CWnd* pStatic = pParent->GetDlgItem(nID);
	if (pStatic == NULL)
		return FALSE;

	CRect rc;
	pStatic->GetWindowRect(&rc);
	pParent->ScreenToClient(&rc);
	pStatic->DestroyWindow();

	if (!CHtmlView::Create(NULL, NULL, (WS_CHILD | WS_VISIBLE), rc, pParent, nID, NULL))
		return FALSE;

	OnInitialUpdate();
	OnLoadHtmlString(html);
	SetSilent(TRUE);//add by wh ,bid pop script dlg  true表示允许界面弹出对话框
	return TRUE;
}

void SdkHtmlView::LoadHtmlContent(const CString& htmlContent)
{
	// 获取IWebBrowser2接口
	LPDISPATCH lpDispatch = GetHtmlDocument();
	if (lpDispatch != NULL)
	{
		CComPtr<IDispatch> spDisp(lpDispatch);
		CComQIPtr<IHTMLDocument2> spDoc(spDisp);
		if (spDoc != NULL)
		{
			// 创建一个新的HTML文档
			spDoc->write(SafeArrayFromCString(htmlContent));
			spDoc->close();
		}
	}
}

SAFEARRAY* SdkHtmlView::SafeArrayFromCString(const CString& str)
{
	SAFEARRAYBOUND sabound[1];
	sabound[0].lLbound = 0;
	sabound[0].cElements = str.GetLength();

	SAFEARRAY* psa = SafeArrayCreateVector(VT_VARIANT, 0, 1);
	VARIANT* param;

	SafeArrayAccessData(psa, (LPVOID*)&param); // Direct access to SA memory

	param->vt = VT_BSTR;
	param->bstrVal = str.AllocSysString();

	SafeArrayUnaccessData(psa);

	return psa;
}


// SdkHtmlView 消息处理程序
