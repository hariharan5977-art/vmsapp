// CHtmlDlg.cpp: 实现文件
//

#include "stdafx.h"
#include "SDKDEMO.h"
#include "afxdialogex.h"
#include "CHtmlDlg.h"


// CHtmlDlg 对话框

IMPLEMENT_DYNAMIC(CHtmlDlg, CDialog)

CHtmlDlg::CHtmlDlg(CString& html, CWnd* pParent /*=nullptr*/)
	: CDialog(IDD_HTML_DIALOG, pParent),
	m_html(html)
{

}

CHtmlDlg::~CHtmlDlg()
{
}

BOOL CHtmlDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	m_htmlView.CreateFromStatic(IDC_STATIC_HTML, this, m_html);
	return 0;
}

void CHtmlDlg::OnSize(UINT nType, int cx, int cy)
{
	CDialog::OnSize(nType, cx, cy);
	if (m_staticHtml.GetSafeHwnd() != NULL) {
		m_staticHtml.SetWindowPos(NULL, 0, 0, cx, cy - 28, SWP_NOZORDER | SWP_NOACTIVATE);
	}
	if (m_htmlView.GetSafeHwnd() != NULL)
	{
		m_htmlView.SetWindowPos(NULL, 0, 0, cx, cy - 28, SWP_NOZORDER | SWP_NOACTIVATE);
	}
}

void CHtmlDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_STATIC_HTML, m_staticHtml);
}


BEGIN_MESSAGE_MAP(CHtmlDlg, CDialog)
	ON_WM_SIZE()
END_MESSAGE_MAP()


// CHtmlDlg 消息处理程序
