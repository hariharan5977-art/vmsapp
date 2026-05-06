// NetworkconfigDlg.cpp: 实现文件
//
#include "stdafx.h"
#include "SDKDEMO.h"
#include "afxdialogex.h"
#include "NetworkconfigDlg.h"


// NetworkconfigDlg 对话框

IMPLEMENT_DYNAMIC(NetworkconfigDlg, CDialogEx)

NetworkconfigDlg::NetworkconfigDlg(CWnd* pParent /*=nullptr*/)
	: CDialogEx(IDD_DIALOG_NETWORKCONFIG, pParent)
	, m_strIP(_T(""))
	, m_strGateway(_T(""))
	, m_strMask(_T(""))
	, m_strDNS1(_T(""))
	, m_strDNS2(_T(""))
{

}

NetworkconfigDlg::~NetworkconfigDlg()
{
}

void NetworkconfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Text(pDX, IDC_EDIT_NETWORK_IP, m_strIP);
	DDX_Text(pDX, IDC_EDIT_NETWORK_GATEWAY, m_strGateway);
	DDX_Text(pDX, IDC_EDIT_NERWORK_NETMASK, m_strMask);
	DDX_Text(pDX, IDC_EDIT_NETWORK_DNS1, m_strDNS1);
	DDX_Text(pDX, IDC_EDIT_NETWORK_DNS2, m_strDNS2);
}


BEGIN_MESSAGE_MAP(NetworkconfigDlg, CDialogEx)
END_MESSAGE_MAP()


// NetworkconfigDlg 消息处理程序
