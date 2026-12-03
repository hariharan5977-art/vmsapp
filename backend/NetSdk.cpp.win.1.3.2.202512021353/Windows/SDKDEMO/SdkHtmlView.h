#pragma once

#ifdef _WIN32_WCE
#error "Windows CE 不支持 CHtmlView。"
#endif 

// SdkHtmlView HTML 视图

#include <afxhtml.h> 

class SdkHtmlView : public CHtmlView
{
	DECLARE_DYNCREATE(SdkHtmlView)
	DECLARE_MESSAGE_MAP()


private:
	CString m_htmlContent;
public:
	SdkHtmlView(CString htmlContent = _T(""));           // 动态创建所使用的受保护的构造函数
	virtual ~SdkHtmlView();

public:
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 支持


	virtual void PostNcDestroy();
public:
	afx_msg int OnMouseActivate(CWnd* pDesktopWnd, UINT nHitTest, UINT message);
	afx_msg void OnDestroy();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	virtual void OnInitialUpdate();
	void OnLoadHtmlString(CString html);
	virtual void OnDocumentComplete(LPCTSTR lpszURL);

	BOOL CreateFromStatic(UINT nID, CWnd* pParent, CString html);
	void LoadHtmlContent(const CString& htmlContent);
	SAFEARRAY* SafeArrayFromCString(const CString& str);
};


