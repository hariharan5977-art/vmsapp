#include "stdafx.h"
#include "FaceMatchAlarmDisplayDlg.h"
#include "afxdialogex.h"
#include "atlimage.h"
#include "LiveDlg.h"
#include "strdef.h"
#include <algorithm>
#include <string>
#include "AiRulePainter.h"

#define IDC_DYNAMIC_BUTTON_START 5000
IMPLEMENT_DYNAMIC(CFaceMatchAlarmDisplayDlg, CDialog)


CFaceMatchAlarmDisplayDlg::CFaceMatchAlarmDisplayDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CFaceMatchAlarmDisplayDlg::IDD, pParent)
	, m_SubscribAVD(0)
	, m_SubscribVFD(0)
	//, m_SubscribPEA(0)
	, m_SubscribOSC(0)
	, m_SubscribFaceMatch(0)
	, m_SubscribVehicle(0)
	, m_SubscribAOIENTRY(0)
	, m_SubscribAOILEAVE(0)
	, m_SubscribNVRPassLine(0)
	, m_SubscribTraffic(0)
	, m_iveDetectRuleCfg({0})
	, m_currentRuleIndex(0)
{
	m_ipcSmartTypes = std::vector<std::pair<int, NET_SDK_SMART_EVENT_TYPE>>{
		{ IDS_AVD, NET_SDK_SMART_EVENT_TYPE_AVD },
		{ IDS_VFD, NET_SDK_SMART_EVENT_TYPE_VFD },
		{ IDS_VFD_MATCH, NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC },
		{ IDS_OSC, NET_SDK_SMART_EVENT_TYPE_OSC },
		{ IDS_CDD, NET_SDK_SMART_EVENT_TYPE_CDD },
		{ IDS_IPD, NET_SDK_SMART_EVENT_TYPE_IPD },
		{ IDS_CPC, NET_SDK_SMART_EVENT_TYPE_CPC },
		{ IDS_PEA, NET_SDK_SMART_EVENT_TYPE_PEA_TARGET },
		{ IDS_VIHICLE, NET_SDK_SMART_EVENT_TYPE_VEHICLE },
		{ IDS_AOIENTRY, NET_SDK_SMART_EVENT_TYPE_AOIENTRY },
		{ IDS_AOILEAVE, NET_SDK_SMART_EVENT_TYPE_AOILEAVE },
		{ IDS_PASSLINE, NET_SDK_SMART_EVENT_TYPE_PASSLINE },
		{ IDS_TRAFFIC, NET_SDK_SMART_EVENT_TYPE_TRAFFIC },
		{ IDS_TEMPERATURE, NET_SDK_SMART_EVENT_TYPE_TEMPERATURE_ALARM },
		{ IDS_FIREPOINT, NET_SDK_SMART_EVENT_TYPE_FIREPOINT },
		{ IDS_ASD, NET_SDK_SMART_EVENT_TYPE_ASD },
		{ IDS_PVD, NET_SDK_SMART_EVENT_TYPE_PVD },
		{ IDS_LOITER, NET_SDK_SMART_EVENT_TYPE_LOITER },
		{ IDS_VSD, NET_SDK_SMART_EVENT_TYPE_VSD },
		{ IDS_BINOCULARCOUNT, NET_SDK_SMART_EVENT_TYPE_BINOCULARCOUNT },
		{ IDS_THERMAL_PEA, NET_SDK_SMART_EVENT_TYPE_THERMAL_PEA },
		{ IDS_THERMAL_AOIENTRY, NET_SDK_SMART_EVENT_TYPE_THERMAL_AOIENTRY },
		{ IDS_THERMAL_AOILEAVE, NET_SDK_SMART_EVENT_TYPE_THERMAL_AOILEAVE },
	};
	m_cfgSmartTypes = std::vector<std::pair<int, NET_SDK_SMART_EVENT_TYPE>>{
		{ IDS_TRIPWIRE, NET_SDK_SMART_EVENT_TYPE_TRIPWIRE },
		{ IDS_PEA, NET_SDK_SMART_EVENT_TYPE_PEA_TARGET },
		{ IDS_AOIENTRY, NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY },
		{ IDS_AOILEAVE, NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE },
		{ IDS_LOITER, NET_SDK_SMART_EVENT_TYPE_LOITER },
		{ IDS_PVD, NET_SDK_SMART_EVENT_TYPE_PVD },
		{ IDS_PASSLINE, NET_SDK_SMART_EVENT_TYPE_PASSLINE },
		{ IDS_TRAFFIC, NET_SDK_SMART_EVENT_TYPE_TRAFFIC },
		{ IDS_HEATMAP, NET_SDK_SMART_EVENT_TYPE_HEATMAP },
		{ IDS_VSD, NET_SDK_SMART_EVENT_TYPE_VSD },
	};
	m_iveCommonCfg = {};
	m_cfgHoldTimeTypes = std::vector<std::pair<std::string, unsigned int>>{
		{ "5s", 5 },
		{ "10s", 10 },
		{ "20s", 20 },
		{ "30s", 30 },
		{ "1min", 60 },
		{ "2min", 120 },
	};
}

CFaceMatchAlarmDisplayDlg::~CFaceMatchAlarmDisplayDlg()
{
	DestroyRuleButtons();
}

void CFaceMatchAlarmDisplayDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_COMBO_NVREVENTCOMBO, m_channelCombo);
	DDX_Control(pDX, IDC_COMBO_SMART_TYPE, m_ipcSmartType);
	DDX_Control(pDX, IDC_COMBO_CFG_EVENT, m_cfgEventTypeCombo);
	DDX_Control(pDX, IDC_COMBO_HOLD_TIME, m_holdTimeCombo);
	DDX_Check(pDX, IDC_CHECK_EVENT_ENABLE, m_iveCommonCfg.enable);
	DDX_Text(pDX, IDC_EDIT_TIME_THRESHOLD, m_iveCommonCfg.stayAlarmThreshold);
	DDX_Check(pDX, IDC_CHECK_PERSON, m_iveDetectRuleCfg.personDetectCfg.enable);
	DDX_Check(pDX, IDC_CHECK_CAR, m_iveDetectRuleCfg.carDetectCfg.enable);
	DDX_Check(pDX, IDC_CHECK_NONE_MOTOR, m_iveDetectRuleCfg.motorDetectCfg.enable);
	DDX_Slider(pDX, IDC_SLIDER_PERSON, m_iveDetectRuleCfg.personDetectCfg.sensitivity);
	DDX_Text(pDX, IDC_EDIT_TIME_THRESHOLD_PERSON, m_iveDetectRuleCfg.personDetectCfg.stayAlarmThreshold);
	DDX_Slider(pDX, IDC_SLIDER_CAR, m_iveDetectRuleCfg.carDetectCfg.sensitivity);
	DDX_Text(pDX, IDC_EDIT_TIME_THRESHOLD_CAR, m_iveDetectRuleCfg.carDetectCfg.stayAlarmThreshold);
	DDX_Slider(pDX, IDC_SLIDER_BIKE, m_iveDetectRuleCfg.motorDetectCfg.sensitivity);
	DDX_Text(pDX, IDC_EDIT_TIME_THRESHOLD_MOTOR, m_iveDetectRuleCfg.motorDetectCfg.stayAlarmThreshold);
}
BOOL CFaceMatchAlarmDisplayDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	InitText();
	InitIPCSmartType();

	for (size_t i = 0; i < m_cfgHoldTimeTypes.size(); ++i) {
		m_holdTimeCombo.InsertString(i, m_cfgHoldTimeTypes[i].first.c_str());
	}

	for (size_t i = 0; i < m_cfgSmartTypes.size(); ++i) {
		CString text;
		text.LoadStringA(m_cfgSmartTypes[i].first);
		m_cfgEventTypeCombo.InsertString(i, text);
	}
	
	return TRUE;
}

void CFaceMatchAlarmDisplayDlg::InitText()
{
	std::vector<std::vector<int>> uiContainer{
		{ IDS_SNAP_PICTURE, IDC_STATIC_SNAP },
		{ IDS_TARGET_PICTURE, IDC_STATIC_TARGET },
		{ IDS_SUBSCRIBE_INTELLIGENT_ALRAM_FOR_IPC, IDC_STATIC_INTELLIGENT_IPC },
		{ IDS_NVR_INTELLIGENT, IDC_STATIC_INTELLIGENT_NVR },
		{ IDS_CHANNEL, IDC_STATIC_INTELLIGENT_NVR_CHANNEL },
		{ IDS_SUBSCRIBE, IDC_BUTTON_SUBSCRIBE_NVRPASSLINE },
		{ IDS_SUB_NVR_VIHICLE_LABEL, IDC_SUBSCRIB_NVR_VIHICLE },
		{ IDS_SOURCE_PICTURE, IDC_STATIC_BACK },
		{ IDS_TIME, IDC_STATIC_TIME1 },
		{ IDS_SIMILARITY, IDC_STATIC_SIMILARITY1 },
		{ IDS_NAME, IDC_STATIC_NAME1 },
		{ IDS_CREDENTIAL, IDC_STATIC_CAERTNUM },
		{ IDS_SUBSCRIBE, IDC_BUTTON_SUBSCRIB_IPC },
		{ IDS_EVENT_INFO, IDC_STATIC_SMART_EVENT_MSG },
	};

	for (size_t i = 0; i < uiContainer.size(); ++i) {
		CString text;
		text.LoadStringA(uiContainer[i][0]);
		SetDlgItemTextA(uiContainer[i][1], text);
	}
}

void CFaceMatchAlarmDisplayDlg::InitIPCSmartType()
{
	for (size_t i = 0; i < m_ipcSmartTypes.size(); ++i) {
		CString text;
		text.LoadStringA(m_ipcSmartTypes[i].first);
		m_ipcSmartType.InsertString(i, text);
	}
}

BEGIN_MESSAGE_MAP(CFaceMatchAlarmDisplayDlg, CDialog)
	ON_BN_CLICKED(IDC_BUTTON_SUBSCRIBE_NVRPASSLINE, &CFaceMatchAlarmDisplayDlg::OnBnClickedButtonSubscribeNvrpassline)
	ON_CBN_SELCHANGE(IDC_COMBO_NVREVENTCOMBO, OnChannelSelectionChange)
	ON_MESSAGE(WM_CUSTOM_EVENT_FROM_PARENT, &CFaceMatchAlarmDisplayDlg::OnDeviceChange)
	ON_BN_CLICKED(IDC_SUBSCRIB_NVR_VIHICLE, &CFaceMatchAlarmDisplayDlg::OnBnClickedSubscribNvrVihicle)
	ON_CBN_SELCHANGE(IDC_COMBO_SMART_TYPE, &CFaceMatchAlarmDisplayDlg::OnCbnSelchangeComboSmartType)
	ON_BN_CLICKED(IDC_BUTTON_SUBSCRIB_IPC, &CFaceMatchAlarmDisplayDlg::OnBnClickedButtonSubscribIpc)
	ON_WM_SHOWWINDOW()
	ON_BN_CLICKED(IDC_MFCBUTTON_APPLY, &CFaceMatchAlarmDisplayDlg::OnBnClickedMfcbuttonApply)
	ON_CBN_SELCHANGE(IDC_COMBO_CFG_EVENT, &CFaceMatchAlarmDisplayDlg::OnCbnSelchangeComboCfgEvent)
	ON_COMMAND_RANGE(IDC_DYNAMIC_BUTTON_START, 5100, &CFaceMatchAlarmDisplayDlg::OnDynamicButtonClick)
	ON_NOTIFY(NM_RELEASEDCAPTURE, IDC_SLIDER_PERSON, &CFaceMatchAlarmDisplayDlg::OnNMReleasedcaptureSliderPerson)
	ON_NOTIFY(NM_RELEASEDCAPTURE, IDC_SLIDER_CAR, &CFaceMatchAlarmDisplayDlg::OnNMReleasedcaptureSliderCar)
	ON_NOTIFY(NM_RELEASEDCAPTURE, IDC_SLIDER_BIKE, &CFaceMatchAlarmDisplayDlg::OnNMReleasedcaptureSliderBike)
	ON_BN_CLICKED(IDC_CHECK_PERSON, &CFaceMatchAlarmDisplayDlg::OnBnClickedCheckPerson)
	ON_BN_CLICKED(IDC_CHECK_CAR, &CFaceMatchAlarmDisplayDlg::OnBnClickedCheckCar)
	ON_BN_CLICKED(IDC_CHECK_NONE_MOTOR, &CFaceMatchAlarmDisplayDlg::OnBnClickedCheckNoneMotor)
	ON_EN_CHANGE(IDC_EDIT_TIME_THRESHOLD_PERSON, &CFaceMatchAlarmDisplayDlg::OnEnChangeEditTimeThresholdPerson)
	ON_EN_CHANGE(IDC_EDIT_TIME_THRESHOLD_CAR, &CFaceMatchAlarmDisplayDlg::OnEnChangeEditTimeThresholdCar)
	ON_EN_CHANGE(IDC_EDIT_TIME_THRESHOLD_MOTOR, &CFaceMatchAlarmDisplayDlg::OnEnChangeEditTimeThresholdMotor)
END_MESSAGE_MAP()

void CFaceMatchAlarmDisplayDlg::setDeviceInfo(NET_SDK_DEVICEINFO* di, LONG userid)
{
	m_userID = userid;
	m_deviceinfo = di;


	CString temp;
	CComboBox* combo = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_NVREVENTCOMBO));
	CComboBox* comboIPC = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_IPC_CHANNEL));

	for (int i = 0; i < 256; i++)
	{
		CString text;
		text.LoadStringA(IDS_CHANNEL);
		std::vector<int> tmp;
		m_channelState.push_back(tmp);
		temp.Format("%s:%d", text, i + 1);
		combo->AddString(temp);
		comboIPC->AddString(temp);
	}
	combo->SetCurSel(0);
	comboIPC->SetCurSel(0);
}

BOOL CFaceMatchAlarmDisplayDlg::IsSupportFace()
{

	/*DWORD SUPPORT = 0;
	DWORD  lpBytesReturned = 0;
	BOOL ret = NET_SDK_FaceMatchOperate(m_userID, NET_SDK_GET_FACE_MATCH_SUPPORT, NULL, 0, &SUPPORT,  sizeof(DWORD), &lpBytesReturned);
	if(SUPPORT == 0)
	{
	m_support = FALSE;
	return FALSE;
	}

	m_support = TRUE;*/
	return TRUE;  // return TRUE unless you set the focus to a control

}
bool UTF8ToGBExEx(char* pDest, int nDestLen, const char* pSrc, int nSrcLen)
{
	if (!pDest || !pSrc || nDestLen <= 0 || nSrcLen <= 0)
		return false;

#ifdef WIN32
	WCHAR* strSrc = NULL;

	int i = MultiByteToWideChar(CP_UTF8, 0, pSrc, -1, NULL, 0);
	strSrc = new WCHAR[i + 1];
	MultiByteToWideChar(CP_UTF8, 0, pSrc, -1, strSrc, i);

	i = WideCharToMultiByte(CP_ACP, 0, strSrc, -1, NULL, 0, NULL, NULL);
	WideCharToMultiByte(CP_ACP, 0, strSrc, -1, pDest, i, NULL, NULL);

	delete[]strSrc;
#else

#endif
	return true;
}

void CFaceMatchAlarmDisplayDlg::UpdateMsg(LONG ID, LONG lCommand, void* data, int length,std::string msg)
{
	int dwBufLen = length;
	switch (lCommand)
	{
		//IVE_VFD_RESULT_HEAD_T+[IVE_VFD_RESULT_DATA_INFO_T+源数据]+[IVE_VFD_RESULT_FACE_DATA_INFO_T+人脸数据+人脸特征值]+...+[IVE_VFD_RESULT_FACE_DATA_INFO_T+人脸数据+人脸特征值]
	case  NET_SDK_SMART_EVENT_TYPE_VFD:
	{

		TRACE("NET_DVR_SMART_VFD dwBufLen=%d\n", dwBufLen);
		if (dwBufLen < sizeof(NET_DVR_IVE_VFD_RESULT_HEAD_T))
		{
			break;
		}
		char* tmp = (char*)data;
		// Parsing header
		NET_DVR_IVE_VFD_RESULT_HEAD_T* head = (NET_DVR_IVE_VFD_RESULT_HEAD_T*)tmp;
		tmp += sizeof(NET_DVR_IVE_VFD_RESULT_HEAD_T);
		// Parsing Raw Data
		NET_DVR_IVE_VFD_RESULT_DATA_INFO_T* src = (NET_DVR_IVE_VFD_RESULT_DATA_INFO_T*)tmp;
		tmp += sizeof(NET_DVR_IVE_VFD_RESULT_DATA_INFO_T);
		if (src->dataLen > 0)
		{
			TRACE("src->dataLen=%d, src->width=%d, src->height=%d \n", src->dataLen, src->width, src->height);
			// Raw Data
			char* img = new char[src->dataLen];
			memcpy(img, tmp, src->dataLen);

			FILE* backfp = fopen("./SourceImg.jpg", "wb");
			if (backfp)
			{
				int fret = fwrite(img, src->dataLen, 1, backfp);
				fclose(backfp);
			}
			ShowPicture(IDC_SOURCE_PICUTRE, "./SourceImg.jpg");
			delete img;
			tmp += src->dataLen;
		}

		for (int i = 0; i < head->faceCnt; i++)
		{
			NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T* face = (NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T*)tmp;
			tmp += sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T);

			// face Image
			if (face->stFaceImgData.dataLen > 0)
			{
				char* faceImg = new char[face->stFaceImgData.dataLen];
				memcpy(faceImg, tmp, face->stFaceImgData.dataLen);


				FILE* backfp = fopen("./FaceImg.jpg", "wb");
				if (backfp)
				{
					int fret = fwrite(faceImg, face->stFaceImgData.dataLen, 1, backfp);
					fclose(backfp);
				}
				ShowPicture(IDC_SNAP_PICTURE, "./FaceImg.jpg");
				delete faceImg;
				tmp += face->stFaceImgData.dataLen;
			}

			// feature
			if (face->featureSize > 0)
			{
				char* feature = new char[face->featureSize];
				memcpy(feature, tmp, face->featureSize);

				FILE* backfp = fopen("./feature.jpg", "wb");
				if (backfp)
				{
					int fret = fwrite(feature, face->featureSize, 1, backfp);
					fclose(backfp);
				}
				delete feature;
				tmp += face->featureSize;

			}
		}
	}
	break;
	/*	----------------------
		|	NET_SDK_IVE_FACE_MATCH_T	|
		-------------------------
		|	Image data (snapshot)	|
		-------------------------
		|	AVPSTORE_FACE_ABSTRACT_INFO		|
		-------------------------
		|	NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T		|
		-------------------------
		|	Image data (face target)	|
		-------------------------
		|	TLV_BUFFER_DESC		|
		-------------------------
		|	Picture data (background)	|
		-------------------------*/
	case NET_SDK_SMART_EVENT_TYPE_FACE_MATCH:
	{
		int restLen = length;
		TRACE("NET_SDK_SMART_EVENT_TYPE_FACE_MATCH dwBufLen=%d\n", length);
		if (length <= sizeof(NET_SDK_IVE_FACE_MATCH_T))
		{
			TRACE("NET_SDK_SMART_EVENT_TYPE_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		char* pBuf = (char*)data;

		NET_SDK_IVE_FACE_MATCH_T* sIVE_AVD = (NET_SDK_IVE_FACE_MATCH_T*)pBuf;
		restLen -= sizeof(NET_SDK_IVE_FACE_MATCH_T);

		CString temp;
		temp.Format("%d-%d-%d %d:%d:%d", sIVE_AVD->frameTime.year, sIVE_AVD->frameTime.month, sIVE_AVD->frameTime.mday, sIVE_AVD->frameTime.hour, sIVE_AVD->frameTime.minute, sIVE_AVD->frameTime.second);
		SetDlgItemText(IDC_STATIC_TIME, temp);

		temp.Format("%d", sIVE_AVD->dwSimilar);
		SetDlgItemText(IDC_STATIC_SIMILARITY, temp);


		if (restLen < sIVE_AVD->imgLen)
		{
			TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		restLen -= sIVE_AVD->imgLen;
		TRACE("dwRealFaceID=%d, dwGrpID= %d dwLibFaceID = %d Channel=%d imgLen= %d dwSimilar=%d byName = %s \n", sIVE_AVD->dwRealFaceID, sIVE_AVD->dwGrpID, sIVE_AVD->dwLibFaceID, sIVE_AVD->Channel, sIVE_AVD->imgLen,
			sIVE_AVD->dwSimilar, sIVE_AVD->byName);
		FILE* fp = fopen("./ZhuaPai.jpg", "wb");
		if (fp)
		{

			int fret = fwrite(pBuf + sizeof(NET_SDK_IVE_FACE_MATCH_T), sIVE_AVD->imgLen, 1, fp);
			fclose(fp);
		}

		ShowPicture(IDC_SNAP_PICTURE, "./ZhuaPai.jpg");

		pBuf += sizeof(NET_SDK_IVE_FACE_MATCH_T) + sIVE_AVD->imgLen;

		if (restLen < sizeof(NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO))
		{
			TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		restLen -= sizeof(NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO);

		NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO* pFaceInfo = (NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO*)pBuf;
		pBuf += sizeof(NET_SDK_AVPSTORE_FACE_ABSTRACT_INFO);




		char szDest[128] = { 0 };
		UTF8ToGBExEx(szDest, sizeof(szDest), pFaceInfo->szName, DD_MAX_CAMERA_NAME_BUF_LEN);


		temp.Format("%s", szDest);
		SetDlgItemText(IDC_STATIC_NAME, temp);

		temp.Format("%s", pFaceInfo->szCredential);
		SetDlgItemText(IDC_STATIC_CREDENTIAL, temp);

		if (restLen < sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T))
		{
			TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		restLen -= sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T);

		NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T* pFaceDataInfo = (NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T*)pBuf;
		pBuf += sizeof(NET_DVR_IVE_VFD_RESULT_FACE_DATA_INFO_T);


		if (restLen < pFaceDataInfo->stFaceImgData.dataLen)
		{
			TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		restLen -= pFaceDataInfo->stFaceImgData.dataLen;

		fp = fopen("./Target.jpg", "wb");
		if (fp)
		{

			int fret = fwrite(pBuf, pFaceDataInfo->stFaceImgData.dataLen, 1, fp);
			fclose(fp);
		}

		ShowPicture(IDC_TARGET_PICUTRE, "./Target.jpg");

		pBuf += pFaceDataInfo->stFaceImgData.dataLen;

		if (restLen < sizeof(NET_SDK_TLV_BUFFER_DESC))
		{
			TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		restLen -= sizeof(NET_SDK_TLV_BUFFER_DESC);

		NET_SDK_TLV_BUFFER_DESC* pBufferDesc = (NET_SDK_TLV_BUFFER_DESC*)pBuf;
		pBuf += sizeof(NET_SDK_TLV_BUFFER_DESC);

		if (restLen < pBufferDesc->dwSize)
		{
			TRACE("NET_DVR_SMART_FACE_MATCH len error dwBufLen=%d\n", length);
			return;
		}
		restLen -= pBufferDesc->dwSize;
		fp = fopen("./BeiJing.jpg", "wb");
		if (fp)
		{

			int fret = fwrite(pBuf, pBufferDesc->dwSize, 1, fp);
			fclose(fp);
		}

		ShowPicture(IDC_SOURCE_PICUTRE, "./BeiJing.jpg");
	}
	break;
	/*	----------------------
	|	NET_SDK_IVE_BASE_INFO	|
	-------------------------
	|	NET_SDK_IVE_PICTURE_INFO	|
	-------------------------
	|	Image data (real time)		|
	-------------------------
	|	NET_SDK_IVE_PICTURE_INFO	|
	-------------------------
	|	Picture data (albums)		|
	-------------------------*/
	case NET_SDK_SMART_EVENT_TYPE_FACE_MATCH_FOR_IPC:
	{
		int restLen = length;
		char* pBuf = (char*)data;
		NET_SDK_IVE_BASE_INFO* baseInfo = (NET_SDK_IVE_BASE_INFO*)pBuf;
		pBuf += sizeof(NET_SDK_IVE_BASE_INFO);
		restLen -= sizeof(NET_SDK_IVE_BASE_INFO);
		if (restLen <= 0)
			break;


		CString temp;
		temp.Format("%lld,ID=%d,wear mask:%d,temperature:%d", baseInfo->i64SnapTime, baseInfo->iPersonId, baseInfo->wearmask, baseInfo->temperature);
		SetDlgItemText(IDC_STATIC_TIME, temp);

		NET_SDK_IVE_PICTURE_INFO* pictureInfo = (NET_SDK_IVE_PICTURE_INFO*)pBuf;
		pBuf += sizeof(NET_SDK_IVE_PICTURE_INFO);
		restLen -= sizeof(NET_SDK_IVE_PICTURE_INFO);

		if (pictureInfo->iPicSize <= 0)
			break;

		if (restLen - pictureInfo->iPicSize < 0)
			break;
		FILE* backfp = fopen("./snap.jpg", "wb");
		if (backfp)
		{
			int fret = fwrite(pBuf, pictureInfo->iPicSize, 1, backfp);
			fclose(backfp);
		}
		ShowPicture(IDC_SNAP_PICTURE, "./snap.jpg");

		pBuf += pictureInfo->iPicSize;
		restLen -= pictureInfo->iPicSize;

		if (restLen <= 0)
			break;
		NET_SDK_IVE_PICTURE_INFO* pictureInfo2 = (NET_SDK_IVE_PICTURE_INFO*)pBuf;
		pBuf += sizeof(NET_SDK_IVE_PICTURE_INFO);
		restLen -= sizeof(NET_SDK_IVE_PICTURE_INFO);

		if (pictureInfo2->iPicSize <= 0)
			break;
		if (restLen - pictureInfo2->iPicSize < 0)
			break;

		backfp = fopen("./Target.jpg", "wb");
		if (backfp)
		{

			int fret = fwrite(pBuf, pictureInfo2->iPicSize, 1, backfp);
			fclose(backfp);
		}

		ShowPicture(IDC_TARGET_PICUTRE, "./Target.jpg");
	}
	break;
	case NET_SDK_SMART_EVENT_TYPE_VEHICLE:
	{
		int restLen = length;
		char* pBuf = (char*)data;
		//NET_SDK_IVE_VEHICE_HEAD_INFO+[NET_SDK_IVE_VEHICE_ITEM_INFO+raw data]+[NET_SDK_IVE_VEHICE_ITEM_INFO+License plate data]+...+[NET_SDK_IVE_VEHICE_ITEM_INFO+License plate data] 
		NET_SDK_IVE_VEHICE_HEAD_INFO* vehiceHeadInfo = (NET_SDK_IVE_VEHICE_HEAD_INFO*)pBuf;
		TRACE("item_cnt=%d\n", vehiceHeadInfo->item_cnt);
		unsigned int cntVheCle = vehiceHeadInfo->item_cnt;
		unsigned int offset = sizeof(NET_SDK_IVE_VEHICE_HEAD_INFO);

		if (cntVheCle > 0)
		{
			for (int i = 0; i < cntVheCle; i++)
			{
				NET_SDK_IVE_VEHICE_ITEM_INFO vehicleinfo;
				memset(&vehicleinfo, 0, sizeof(NET_SDK_IVE_VEHICE_ITEM_INFO));
				memcpy(&vehicleinfo, pBuf + offset, sizeof(NET_SDK_IVE_VEHICE_ITEM_INFO));
				offset += sizeof(NET_SDK_IVE_VEHICE_ITEM_INFO);//pointer offset

				if (vehicleinfo.jpeg_len > 0)
				{
					if (i == 0)//The first one is the source image
					{
						FILE* backfp = fopen("./vehicleSorce.jpg", "wb");
						if (backfp)
						{
							int fret = fwrite(pBuf + offset, vehicleinfo.jpeg_len, 1, backfp);
							fclose(backfp);
						}
						ShowPicture(IDC_SOURCE_PICUTRE, "./vehicleSorce.jpg");
					}
					else//The others are license plate photos
					{
						CString path;
						path.Format(_T("./vehicle%d.jpg"), i);

						FILE* backfp = fopen(path.GetString(), "wb");
						//FILE *backfp = fopen("./vehicle.jpg", "wb");
						if (backfp)
						{
							int fret = fwrite(pBuf + offset, vehicleinfo.jpeg_len, 1, backfp);
							fclose(backfp);
						}
						ShowPicture(IDC_SNAP_PICTURE, path);

						CStringA tmpPlate = U2G(vehicleinfo.plate);
						CString tmpiVehicleDirect;
						tmpiVehicleDirect.Format(_T("%u"), vehicleinfo.iVehicleDirect);

						CString temp;
						//temp.Format("charactor count:%d, plate color:%d,  plate number is:%s", vehicleinfo.plateCharCount, vehicleinfo.plateColor, plateString);
						temp.Format("plate number is:%s ;  iVehicleDirect: %s ", tmpPlate.GetBuffer(), tmpiVehicleDirect);
						tmpPlate.ReleaseBuffer();
						SetDlgItemText(IDC_STATIC_TIME, temp);

					}

				}
				offset += (vehicleinfo.jpeg_vir_len - vehicleinfo.jpeg_len);
				//Then there is no need to add an offset at this time
				if (vehicleinfo.jpeg_vir_len <= vehicleinfo.jpeg_len)
				{
					offset += vehicleinfo.jpeg_len;
				}
				else
				{
					offset += vehicleinfo.jpeg_len;
				}
			}
		}
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE:
	{
		char* pBuf = (char*)data;

		char* tmp = pBuf;
		VEHICE_PLATE_INFO* vehiceHeadInfo = (VEHICE_PLATE_INFO*)tmp;
		CStringA plate = U2G(vehiceHeadInfo->plate);
		CString temp;
		temp.Format(_T("Ch: %d  Plate: %s"), vehiceHeadInfo->chlId.Data1, plate);
		SetDlgItemText(IDC_STATIC_TIME, temp);
		
		//panorama
		NET_SDK_PASSLINE_PICTURE_INFO* pictureInfo = (NET_SDK_PASSLINE_PICTURE_INFO*)(pBuf + sizeof(VEHICE_PLATE_INFO));
		TRACE("iHeight=%d, iWidth=%d, iPicSize=%d, iPicFormat=%d, \n", pictureInfo->iHeight, pictureInfo->iWidth, pictureInfo->iPicSize, pictureInfo->iPicFormat);
		if (dwBufLen >= (sizeof(VEHICE_PLATE_INFO) + sizeof(NET_SDK_PASSLINE_PICTURE_INFO) + pictureInfo->iPicSize))
		{
			if (pictureInfo->iPicSize > 0)
			{
				FILE* backfp = fopen("./fullPicture.jpg", "wb");
				if (backfp)
				{
					int fret = fwrite(pBuf + (sizeof(VEHICE_PLATE_INFO) + sizeof(NET_SDK_PASSLINE_PICTURE_INFO)), pictureInfo->iPicSize, 1, backfp);
					fclose(backfp);
					ShowPicture(IDC_SOURCE_PICUTRE, "./fullPicture.jpg");
				}
			}
		}

		//snapshot
		NET_SDK_PASSLINE_PICTURE_INFO* snappictureInfo = (NET_SDK_PASSLINE_PICTURE_INFO*)(pBuf + sizeof(VEHICE_PLATE_INFO) + sizeof(NET_SDK_PASSLINE_PICTURE_INFO) + pictureInfo->iPicSize);
		TRACE("iHeight=%d, iWidth=%d, iPicSize=%d, iPicFormat=%d, \n", pictureInfo->iHeight, pictureInfo->iWidth, pictureInfo->iPicSize, pictureInfo->iPicFormat);
		if (dwBufLen >= (sizeof(VEHICE_PLATE_INFO) + sizeof(NET_SDK_PASSLINE_PICTURE_INFO) + pictureInfo->iPicSize + sizeof(NET_SDK_PASSLINE_PICTURE_INFO) + snappictureInfo->iPicSize))
		{
			if (snappictureInfo->iPicSize > 0)
			{
				FILE* backfp = fopen("./snapPicture.jpg", "wb");
				if (backfp)
				{
					int fret = fwrite(pBuf + (sizeof(VEHICE_PLATE_INFO) + sizeof(NET_SDK_PASSLINE_PICTURE_INFO) + pictureInfo->iPicSize + sizeof(NET_SDK_PASSLINE_PICTURE_INFO)), snappictureInfo->iPicSize, 1, backfp);
					fclose(backfp);
					ShowPicture(IDC_SNAP_PICTURE, "./snapPicture.jpg");
				}
			}
		}
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_PEA_TARGET:
	case NET_SDK_SMART_EVENT_TYPE_AOIENTRY:
	case NET_SDK_SMART_EVENT_TYPE_AOILEAVE:
	case NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY:
	case NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE:
	case NET_SDK_SMART_EVENT_TYPE_PVD:
	case NET_SDK_SMART_EVENT_TYPE_LOITER:
	case NET_SDK_SMART_EVENT_TYPE_THERMAL_AOIENTRY:
	case NET_SDK_SMART_EVENT_TYPE_THERMAL_AOILEAVE:
	{
		GetDlgItem(IDC_STATIC_SMART_EVENT_VALUE)->SetWindowTextA(msg.c_str());
		char* pBuf = (char*)data;
		// message header
		NET_SDK_EVENT* outTmpEvent = (NET_SDK_EVENT*)(pBuf);
		auto tttt = outTmpEvent->type;
		auto cccc = outTmpEvent->chnn;

		// Information about moving the pointer to the first image
		pBuf += sizeof(NET_SDK_EVENT);

		// original figure
		NET_SDK_IVE_PICTURE_INFO* pictureInfo = (NET_SDK_IVE_PICTURE_INFO*)(pBuf);
		if (pictureInfo->iPicSize > 0)
		{
			// Move the pointer to the beginning of the image data
			pBuf += sizeof(NET_SDK_IVE_PICTURE_INFO);

			FILE* backfp = fopen("./fullPicture.jpg", "wb");
			if (backfp)
			{
				int fret = fwrite(pBuf, pictureInfo->iPicSize, 1, backfp);
				fclose(backfp);
				ShowPicture(IDC_SOURCE_PICUTRE, "./fullPicture.jpg");
			}

			// Move the pointer to the next part of the data (i.e. the information for the second image)
			pBuf += pictureInfo->iPicSize;
		}

		// Capture map information
		NET_SDK_IVE_PICTURE_INFO* snappictureInfo = (NET_SDK_IVE_PICTURE_INFO*)(pBuf);
		if (snappictureInfo->iPicSize > 0)
		{
			// Move the pointer to the start of the capture map data
			pBuf += sizeof(NET_SDK_IVE_PICTURE_INFO);

			FILE* backfp = fopen("./snapPicture.jpg", "wb");
			if (backfp)
			{
				int fret = fwrite(pBuf, snappictureInfo->iPicSize, 1, backfp);
				fclose(backfp);
				ShowPicture(IDC_SNAP_PICTURE, "./snapPicture.jpg");
			}
			pBuf += snappictureInfo->iPicSize;
		}

		// object rect
		NET_SDK_TRAIECT_RECT* tmpRect = (NET_SDK_TRAIECT_RECT*)(pBuf);
		int countRect = tmpRect->count;

		// Always call the drawer – it will decide what to draw
		AiPainter::DrawTrajectRectsOnImage(m_userID, "./fullPicture.jpg",
			"./fullPicture_rect.jpg",
			tmpRect,   // can have count=0, that’s fine
			cccc);     // or outTmpEvent->chnn
		ShowPicture(IDC_SOURCE_PICUTRE, "./fullPicture_rect.jpg");

		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_PASSLINE: {
		GetDlgItem(IDC_STATIC_SMART_EVENT_VALUE)->SetWindowTextA(msg.c_str());
		char* pBuf = (char*)data;
		int offset = 0;
		offset += sizeof(NET_SDK_IVE_PASSLINECOUNT_T);
		NET_SDK_IVE_PASSLINECOUNT_T head = {  };
		NET_SDK_IVE_PICTURE_INFO fullPicInfo = { }, snapPicInfo = { };
		memcpy(&head, pBuf, sizeof(NET_SDK_IVE_PASSLINECOUNT_T));

		memcpy(&fullPicInfo, pBuf + offset, sizeof(NET_SDK_IVE_PICTURE_INFO));
		offset += sizeof(NET_SDK_IVE_PICTURE_INFO);

		// original picture
		if (fullPicInfo.iPicSize > 0)
		{
			// Move the pointer to the beginning of the image data
			FILE* backfp = fopen("./fullPicture.jpg", "wb");
			if (backfp)
			{
				int fret = fwrite(pBuf+offset, fullPicInfo.iPicSize, 1, backfp);
				fclose(backfp);
				ShowPicture(IDC_SOURCE_PICUTRE, "./fullPicture.jpg");
			}

			// Move the pointer to the next part of the data (i.e. the information for the second image)
			offset += fullPicInfo.iPicSize;
		}

		// Capture map information
		memcpy(&snapPicInfo, pBuf + offset, sizeof(NET_SDK_IVE_PICTURE_INFO));
		if (snapPicInfo.iPicSize > 0)
		{
			// Move the pointer to the start of the capture map data
			offset += sizeof(NET_SDK_IVE_PICTURE_INFO);

			FILE* backfp = fopen("./snapPicture.jpg", "wb");
			if (backfp)
			{
				int fret = fwrite(pBuf+offset, snapPicInfo.iPicSize, 1, backfp);
				fclose(backfp);
				ShowPicture(IDC_SNAP_PICTURE, "./snapPicture.jpg");
			}
		}
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_TRAFFIC: 
	{
		GetDlgItem(IDC_STATIC_SMART_EVENT_VALUE)->SetWindowTextA(msg.c_str());
		char* tmp = (char*)data;
		int nLeftBufLen = length;
		//Regional statistics (traffic statistics)
		NET_SDK_IVE_TRAFFIC_T* head = (NET_SDK_IVE_TRAFFIC_T*)tmp;

		tmp += sizeof(NET_SDK_IVE_TRAFFIC_T);
		nLeftBufLen -= sizeof(NET_SDK_IVE_TRAFFIC_T);
		//original picture
		NET_SDK_IVE_EventData_T* eventData = (NET_SDK_IVE_EventData_T*)tmp;
		tmp += sizeof(NET_SDK_IVE_EventData_T);
		nLeftBufLen -= sizeof(NET_SDK_IVE_EventData_T);
		if (eventData->dataLen > 0)
		{
			char* img = new char[eventData->dataLen];
			memcpy(img, tmp, eventData->dataLen);

			FILE* backfp = fopen("./Traffic_srcImg.jpg", "wb");
			if (backfp)
			{
				int fret = fwrite(img, eventData->dataLen, 1, backfp);
				fclose(backfp);
				ShowPicture(IDC_SOURCE_PICUTRE, "./Traffic_srcImg.jpg");
			}
			delete img;
			tmp += eventData->dataLen;
			nLeftBufLen -= eventData->dataLen;
		}
		//target graph
		while (nLeftBufLen > sizeof(NET_SDK_IVE_EvenTargetData_T))
		{
			NET_SDK_IVE_EvenTargetData_T* eventTargetData = (NET_SDK_IVE_EvenTargetData_T*)tmp;
			tmp += sizeof(NET_SDK_IVE_EvenTargetData_T);
			nLeftBufLen -= sizeof(NET_SDK_IVE_EvenTargetData_T);
			if (eventTargetData->dataLen > 0)
			{
				char* img = new char[eventTargetData->dataLen];
				memcpy(img, tmp, eventTargetData->dataLen);

				FILE* backfp = fopen("./Traffic_targetImg.jpg", "wb");
				if (backfp)
				{
					int fret = fwrite(img, eventTargetData->dataLen, 1, backfp);
					fclose(backfp);
					ShowPicture(IDC_SNAP_PICTURE, "./Traffic_targetImg.jpg");
				}
				delete img;
				tmp += eventTargetData->dataLen;
				nLeftBufLen -= eventTargetData->dataLen;
			}
		}
		break;
	}
	case NET_SDK_SMART_EVENT_TYPE_VSD: {
		GetDlgItem(IDC_STATIC_SMART_EVENT_VALUE)->SetWindowTextA(msg.c_str());
		char* tmp = (char*)data;
		int nLeftBufLen = dwBufLen;
		NET_SDK_IVE_VSD_HEAD_INFO* headInfo = (NET_SDK_IVE_VSD_HEAD_INFO*)tmp;
		tmp += sizeof(NET_SDK_IVE_VSD_HEAD_INFO);
		nLeftBufLen -= sizeof(NET_SDK_IVE_VSD_HEAD_INFO);

		NET_SDK_IVE_PICTURE_INFO* pFullPictureInfo = (NET_SDK_IVE_PICTURE_INFO*)tmp;
		tmp += sizeof(NET_SDK_IVE_PICTURE_INFO);
		nLeftBufLen -= sizeof(NET_SDK_IVE_PICTURE_INFO);


		time_t now_time = headInfo->relativeTick;
		tm* lastTm = localtime(&now_time);

		if (pFullPictureInfo->iPicSize > 0)
		{
			char* img = new char[pFullPictureInfo->iPicSize];
			memcpy(img, tmp, pFullPictureInfo->iPicSize);

			ShowPicture(IDC_SOURCE_PICUTRE, img, pFullPictureInfo->iPicSize);
			delete img;
			tmp += pFullPictureInfo->iPicSize;
			nLeftBufLen -= pFullPictureInfo->iPicSize;
		}

		for (int i = 0; i < headInfo->count; i++) {
			NET_SDK_IVE_VSD_TARGET_INFO* targetInfo = (NET_SDK_IVE_VSD_TARGET_INFO*)tmp;
			tmp += sizeof(NET_SDK_IVE_VSD_TARGET_INFO);
			nLeftBufLen -= sizeof(NET_SDK_IVE_VSD_TARGET_INFO);

			if (nLeftBufLen >= targetInfo->dataLen)
			{

				char* img = new char[targetInfo->dataLen];
				memcpy(img, tmp, targetInfo->dataLen);

				/*char pathName[512] = { 0 };
				if (targetInfo->targetType == 1) {
					sprintf(pathName, "D://NVR_VSD//vsd_target_%d_person_gender_%d_%d_%d_%d_%d_%d_%d.jpg", targetInfo->targetId,
						targetInfo->targetUnion.Person.byGender, lastTm->tm_year + 1900, lastTm->tm_mon + 1, lastTm->tm_mday, lastTm->tm_hour, lastTm->tm_min, lastTm->tm_sec);
				}
				else if (targetInfo->targetType == 2) {
					sprintf(pathName, "D://NVR_VSD//vsd_target_%d_car_color_%d_%d_%d_%d_%d_%d_%d.jpg", targetInfo->targetId,
						targetInfo->targetUnion.Car.byColor, lastTm->tm_year + 1900, lastTm->tm_mon + 1, lastTm->tm_mday, lastTm->tm_hour, lastTm->tm_min, lastTm->tm_sec);
				}
				else if (targetInfo->targetType == 4) {
					sprintf(pathName, "D://NVR_VSD//vsd_target_%d_bike_type_%d_%d_%d_%d_%d_%d_%d.jpg", targetInfo->targetId,
						targetInfo->targetUnion.Bike.dwBikeType, lastTm->tm_year + 1900, lastTm->tm_mon + 1, lastTm->tm_mday, lastTm->tm_hour, lastTm->tm_min, lastTm->tm_sec);
				}

				FILE* backfp = fopen(pathName, "wb");
				if (backfp)
				{
					int fret = fwrite(img, targetInfo->dataLen, 1, backfp);
					fclose(backfp);
				}*/
				ShowPicture(IDC_SNAP_PICTURE, img, targetInfo->dataLen);
				delete img;
				tmp += targetInfo->dataLen;
				nLeftBufLen -= targetInfo->dataLen;
			}
		}
		break;
	
	}
	case NET_SDK_SMART_EVENT_TYPE_BINOCULARCOUNT: {
		GetDlgItem(IDC_STATIC_SMART_EVENT_VALUE)->SetWindowTextA(msg.c_str());
		char* pData = (char*)data;
		NET_SDK_IVE_IMAGEDESC_T imageDesc = { 0 };
		NET_SDK_TLV_BUFFER_DESC dataDesc = { 0 };
		auto pImage = std::make_unique<char[]>(3*1024*1024);
		int offset = 0;
		NET_SDK_EVENT tmpEvent = { 0 };
		if (!ReadData(pData, offset, tmpEvent, length)) break;

		// Analysis of aggregated statistical data
		if (!ReadData(pData, offset, dataDesc, length)) break;
		ASSERT(dataDesc.dwSize == sizeof(NET_SDK_IVE_BINOCULARCOUNT_T));
		for (int i = 0; i < dataDesc.usNumber; ++i) {
			NET_SDK_IVE_BINOCULARCOUNT_T info = { 0 };
			if (!ReadData(pData, offset, info, length)) break;
		}

		// Explanation of the list of triggering events
		if (!ReadData(pData, offset, dataDesc, length)) break;
		ASSERT(dataDesc.dwSize == sizeof(NET_SDK_IVE_BINOCULARCOUNT_INFO_T));
		for (int i = 0; i < dataDesc.usNumber; ++i) {
			NET_SDK_IVE_BINOCULARCOUNT_INFO_T eventInfo = { 0 };
			if (!ReadData(pData, offset, eventInfo, length)) break;
			TRACE("asdasd");
		}

		// rules analysis
		if (!ReadData(pData, offset, dataDesc, length)) break;
		for (int i = 0; i < dataDesc.usNumber; ++i) {
			NET_SDK_IVE_BINOCULARCOUNT_RULE_T ruleInfo = { 0 };
			if (!ReadData(pData, offset, ruleInfo, length)) break;
			ASSERT(dataDesc.dwSize == sizeof(NET_SDK_IVE_BINOCULARCOUNT_RULE_T) + ruleInfo.rulePointNumA * sizeof(NET_SDK_IVE_POINT_T) + ruleInfo.rulePointNumB * sizeof(NET_SDK_IVE_POINT_T));

			// Rule Point Coordinate Analysis
			for (int j = 0; j < ruleInfo.rulePointNumA; ++j) {
				NET_SDK_IVE_POINT_T point = { 0 };
				if (!ReadData(pData, offset, point, length)) break;
			}
			for (int j = 0; j < ruleInfo.rulePointNumB; ++j) {
				NET_SDK_IVE_POINT_T point = { 0 };
				if (!ReadData(pData, offset, point, length)) break;
			}
		}

		// Grabbing data analysis
		if (!ReadData(pData, offset, dataDesc, length)) break;
		ASSERT(dataDesc.dwSize == sizeof(NET_SDK_IVE_IMAGEDESC_T));
		for (int i = 0; i < dataDesc.usNumber; ++i) {
			if (!ReadData(pData, offset, imageDesc, length)) break;
		}

		// Original Chart Data Analysis
		if (!ReadData(pData, offset, dataDesc, length)) break;
		ASSERT(dataDesc.dwSize == imageDesc.dataLen);
		for (int i = 0; i < dataDesc.usNumber; ++i) {
			std::memcpy(pImage.get(), pData + offset, imageDesc.dataLen);
			offset += imageDesc.dataLen;
			ShowPicture(IDC_SOURCE_PICUTRE, pImage.get(), imageDesc.dataLen);
		}
		break;
	}
	default: {
		break;
	}
	}
}
CStringA CFaceMatchAlarmDisplayDlg::U2G(const char* utf8)
{
	int wlen = MultiByteToWideChar(CP_UTF8, 0, utf8, -1, nullptr, 0);
	CStringW wstr;
	wchar_t* wbuf = wstr.GetBuffer(wlen);
	MultiByteToWideChar(CP_UTF8, 0, utf8, -1, wbuf, wlen);
	wstr.ReleaseBuffer();

	int alen = WideCharToMultiByte(CP_ACP, 0, wstr, -1, nullptr, 0, nullptr, nullptr);
	CStringA astr;
	char* abuf = astr.GetBuffer(alen);
	WideCharToMultiByte(CP_ACP, 0, wstr, -1, abuf, alen, nullptr, nullptr);
	astr.ReleaseBuffer();
	return astr;   // 直接返回 CStringA
}
void CFaceMatchAlarmDisplayDlg::ShowPicture(int id, LPCTSTR path)
{
	CImage image;
	CWnd* pWnd;
	pWnd = GetDlgItem(id);
	CDC* pDC = pWnd->GetDC();
	HDC hDC = pDC->m_hDC;
	CRect rect_frame;
	pWnd->GetClientRect(&rect_frame);

	if (image.Load(path) ) {
		// 多线程读写可能会失败
		return;
	}
	::SetStretchBltMode(hDC, HALFTONE);
	::SetBrushOrgEx(hDC, 0, 0, NULL);
	image.Draw(hDC, rect_frame);
	ReleaseDC(pDC);//Release the DC of the picture control
	image.Destroy();
}
void CFaceMatchAlarmDisplayDlg::ShowPicture(int id, const char* data, int len)
{
	HGLOBAL hMem = GlobalAlloc(GMEM_FIXED, len);
	BYTE* pMem = (BYTE*)GlobalLock(hMem);
	memcpy(pMem, data, len);
	IStream* pStream;
	HRESULT hr = CreateStreamOnHGlobal(pMem, FALSE, &pStream);

	CImage image;
	CWnd* pWnd;
	pWnd = GetDlgItem(id);
	CDC* pDC = pWnd->GetDC();
	HDC hDC = pDC->m_hDC;
	CRect rect_frame;
	pWnd->GetClientRect(&rect_frame);
	if (image.Load(pStream) == E_FAIL) {
		// 多线程读写可能会失败
		return;
	}
	::SetStretchBltMode(hDC, HALFTONE);
	::SetBrushOrgEx(hDC, 0, 0, NULL);
	pStream->Release();
	image.Draw(hDC, rect_frame);
	ReleaseDC(pDC);//Release the DC of the picture control
	image.Destroy();
	GlobalFree(hMem);
}

void CFaceMatchAlarmDisplayDlg::RefreshUi(DeviceInfo* deviceInfo)
{
	if (deviceInfo->deviceInfo->deviceType == NET_SDK_IPCAMERA) {
		// IPC Display
		GetDlgItem(IDC_STATIC_INTELLIGENT_IPC)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_COMBO_SMART_TYPE)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_BUTTON_SUBSCRIB_IPC)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_COMBO_IPC_CHANNEL)->ShowWindow(SW_SHOW);

		// IPC hidden
		GetDlgItem(IDC_STATIC_INTELLIGENT_NVR)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_STATIC_INTELLIGENT_NVR_CHANNEL)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_COMBO_NVREVENTCOMBO)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_BUTTON_SUBSCRIBE_NVRPASSLINE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_SUBSCRIB_NVR_VIHICLE)->ShowWindow(SW_HIDE);
	}
	else {
		GetDlgItem(IDC_STATIC_INTELLIGENT_IPC)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_COMBO_SMART_TYPE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_BUTTON_SUBSCRIB_IPC)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_COMBO_IPC_CHANNEL)->ShowWindow(SW_HIDE);


		GetDlgItem(IDC_STATIC_INTELLIGENT_NVR)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_STATIC_INTELLIGENT_NVR_CHANNEL)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_COMBO_NVREVENTCOMBO)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_BUTTON_SUBSCRIBE_NVRPASSLINE)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_SUBSCRIB_NVR_VIHICLE)->ShowWindow(SW_SHOW);
	}
}


void CFaceMatchAlarmDisplayDlg::SetEditSmartConfigEnable(BOOL enable)
{
	std::vector<int> items = {
		IDC_CHECK_EVENT_ENABLE,
		IDC_COMBO_HOLD_TIME,
		IDC_EDIT_TIME_THRESHOLD,
		IDC_SLIDER_PERSON,
		IDC_CHECK_CAR,
		IDC_CHECK_PERSON,
		IDC_CHECK_NONE_MOTOR,
		IDC_MFCBUTTON_APPLY,
		IDC_EDIT_TIME_THRESHOLD_MOTOR,
		IDC_EDIT_TIME_THRESHOLD_CAR,
		IDC_EDIT_TIME_THRESHOLD_PERSON,
		IDC_STATIC_HOLD_TIME,
		IDC_STATIC_TIME_THRESHOLD,
		IDC_STATIC_DETECT_TARGET,
		IDC_STATIC_CFG,
		IDC_STATIC_SEN_PERSON,
		IDC_STATIC_SEN_CAR,
		IDC_STATIC_SEN_MOTOR,
		IDC_STATIC_THRESHOLD_PERSON,
		IDC_STATIC_THRESHOLD_CAR,
		IDC_STATIC_THRESHOLD_MOTOR,
	};
	for (auto item : items) {
		GetDlgItem(item)->EnableWindow(enable);
	}
}

void CFaceMatchAlarmDisplayDlg::GetSmartConfig(DWORD enventType, bool bGetCfg)
{
	DestroyRuleButtons();
	if (!bGetCfg) {
		return;
	}
	std::unique_ptr<char[]>tempBuf = std::make_unique<char[]>(1000 * 1024);
	DWORD len = 0;
	bool ret = NET_SDK_GetSmartEventConfig(m_userID, enventType, m_channel, tempBuf.get(), 1000 * 1024, &len);
	if (ret) {
		memcpy(&m_iveCommonCfg, tempBuf.get(), sizeof(m_iveCommonCfg));
		auto it = std::find_if(m_cfgHoldTimeTypes.begin(), m_cfgHoldTimeTypes.end(), [this](const std::pair<std::string, unsigned int>& pair) {
			return pair.second == m_iveCommonCfg.alarmHoldTime;
			});
		if (it != m_cfgHoldTimeTypes.end()) {
			size_t index = std::distance(m_cfgHoldTimeTypes.begin(), it);
			m_holdTimeCombo.SetCurSel(index);
		}
		else {
			m_holdTimeCombo.SetCurSel(-1);
		}
		for (int i = 0; i < m_iveCommonCfg.ruleCfgCount; i++) {

			NET_SDK_IVE_DETECT_RULE_CFG cfg = { 0 };
			memcpy(&cfg, tempBuf.get() + sizeof(NET_SDK_IVE_COMMON_CFG) + i * sizeof(NET_SDK_IVE_DETECT_RULE_CFG), sizeof(NET_SDK_IVE_DETECT_RULE_CFG));
			m_iveDetectRuleCfgs.push_back(cfg);
			if (m_iveCommonCfg.ruleCount > 1 && m_iveCommonCfg.ruleCount == m_iveCommonCfg.ruleCfgCount)
			{
				CStatic* pEdit = (CStatic*)GetDlgItem(IDC_STATIC_TIME_THRESHOLD);
				CRect rect;
				pEdit->GetWindowRect(&rect);
				ScreenToClient(&rect);
				CString str;
				str.Format(_T("%d"), i + 1);
				CMFCButton* pButton = new CMFCButton();
				pButton->Create(str,
					WS_VISIBLE | WS_CHILD | BS_PUSHBUTTON,
					CRect(rect.left + i * 40 + 20, rect.bottom + 20, rect.left + 45 + i * 40, rect.bottom + 45),
					this, 5000 + i); 
				m_ruleButtons.push_back(pButton);
			}
		}
		m_currentRuleIndex = 0;
		if (m_iveCommonCfg.ruleCfgCount > 0) {
			m_iveDetectRuleCfg = m_iveDetectRuleCfgs[m_currentRuleIndex];
			if (m_iveCommonCfg.ruleCount > 1 && m_iveCommonCfg.ruleCount == m_iveCommonCfg.ruleCfgCount)
			{
				m_ruleButtons[m_currentRuleIndex]->SetFaceColor(RGB(20, 238, 1), true);
			}
		}
		UpdateData(FALSE); 
	}
}

void CFaceMatchAlarmDisplayDlg::DestroyRuleButtons()
{
	m_iveDetectRuleCfgs.clear();
	for (CMFCButton* pButton : m_ruleButtons)
	{
		if (pButton)
		{
			pButton->DestroyWindow();
			delete pButton;
		}
	}
	m_ruleButtons.clear();
	m_currentRuleIndex = 0;
}

void CFaceMatchAlarmDisplayDlg::UpdateEditRuleData()
{
	for (int i = 0; i < m_iveDetectRuleCfgs.size(); i++) {
		if (i == m_currentRuleIndex) {
			UpdateData(TRUE); 
			m_iveDetectRuleCfgs[i] = m_iveDetectRuleCfg;
		}
	}
}

void CFaceMatchAlarmDisplayDlg::OnBnClickedButtonSubscribeNvrpassline()
{
	SetNvrSubscrib(IDC_BUTTON_SUBSCRIBE_NVRPASSLINE, NET_SDK_SMART_EVENT_TYPE_PASSLINE);
}


void CFaceMatchAlarmDisplayDlg::OnChannelSelectionChange()
{
	int channel = m_channelCombo.GetCurSel();
	if (channel != CB_ERR) {

		// license plate incident
		CMFCButton* btn = (CMFCButton*)GetDlgItem(IDC_SUBSCRIB_NVR_VIHICLE);
		auto it = std::find(m_channelState[channel].begin(), m_channelState[channel].end(), NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE);
		if (it == m_channelState[channel].end())
		{
			btn->SetFaceColor(RGB(240, 240, 240), true);
		}
		else
		{
			btn->SetFaceColor(RGB(20, 238, 1), true);
		}

		// PASSLINE incident
		btn = (CMFCButton*)GetDlgItem(IDC_BUTTON_SUBSCRIBE_NVRPASSLINE);
		it = std::find(m_channelState[channel].begin(), m_channelState[channel].end(), NET_SDK_SMART_EVENT_TYPE_PASSLINE);
		if (it == m_channelState[channel].end())
		{
			btn->SetFaceColor(RGB(240, 240, 240), true);
		}
		else
		{
			btn->SetFaceColor(RGB(20, 238, 1), true);
		}
	}
}

LRESULT CFaceMatchAlarmDisplayDlg::OnDeviceChange(WPARAM wParam, LPARAM lParam)
{
	const DeviceInfo* info = reinterpret_cast<DeviceInfo*>(wParam);
	m_userID = info->userId;
	m_channel = info->channel;
	m_userDevice[m_userID] = info->deviceInfo;

	RefreshUi(const_cast<DeviceInfo*>(info));

	m_cfgEventTypeCombo.SetCurSel(-1);
	SetEditSmartConfigEnable(false);
	DestroyRuleButtons();
	return 0;
}

void CFaceMatchAlarmDisplayDlg::OnBnClickedSubscribNvrVihicle()
{
	SetNvrSubscrib(IDC_SUBSCRIB_NVR_VIHICLE, NET_SDK_SMART_EVENT_TYPE_NVR_VEHICLE);
}


void CFaceMatchAlarmDisplayDlg::SetNvrSubscrib(int buttonId, int smartEventId)
{
	CComboBox* combo = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_NVREVENTCOMBO));
	int iCurChl = combo->GetCurSel();
	CMFCButton* btn = (CMFCButton*)GetDlgItem(buttonId);
	BOOL bret;
	NET_DVR_SUBSCRIBE_REPLY sSmartSubscrib;

	auto it = std::find(m_channelState[iCurChl].begin(), m_channelState[iCurChl].end(), smartEventId);
	if (it == m_channelState[iCurChl].end()) {
		bret = NET_SDK_SmartSubscrib(m_userID, smartEventId, iCurChl, &sSmartSubscrib);
		if (!bret)
		{
			AfxMessageBox(" NET_SDK_SmartSubscrib  error\n");
		}
		else
		{
			btn->SetFaceColor(RGB(20, 238, 1), true);
			memcpy(m_serverAddressPassLine, sSmartSubscrib.serverAddress, sizeof(sSmartSubscrib.serverAddress));
			m_channelState[iCurChl].push_back(smartEventId);
		}
	}
	else {
		int dwResult = 0;
		bret = NET_SDK_UnSmartSubscrib(m_userID, smartEventId, iCurChl, m_serverAddressPassLine, &dwResult);
		if (!bret)
		{

			AfxMessageBox(" NET_SDK_UnSmartSubscrib  error\n");
		}
		else
		{
			m_channelState[iCurChl].erase(std::remove(m_channelState[iCurChl].begin(), m_channelState[iCurChl].end(), smartEventId), m_channelState[iCurChl].end());
			btn->SetFaceColor(RGB(240, 240, 240), true);
		}
	}
}

void CFaceMatchAlarmDisplayDlg::OnCbnSelchangeComboSmartType()
{
	int index = m_ipcSmartType.GetCurSel();
	CMFCButton* btn = (CMFCButton*)GetDlgItem(IDC_BUTTON_SUBSCRIB_IPC);

	CComboBox* comboIPC = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_IPC_CHANNEL));
	int iCurChl = comboIPC->GetCurSel() + 1;  // 对于多目IPC，通道号从1开始

	std::string dicKey = std::to_string(m_userID) + '#' + std::to_string(iCurChl);

	if (index >= 0 && index < m_ipcSmartTypes.size()) 
	{
		NET_SDK_SMART_EVENT_TYPE smartType = m_ipcSmartTypes[index].second;
		if (m_userIpcSubscribeState.count(dicKey) > 0 && m_userIpcSubscribeState[dicKey][smartType].status)
		{
			btn->SetFaceColor(RGB(20, 238, 1), true);
		}
		else 
		{
			btn->SetFaceColor(RGB(240, 240, 240), true);
		}
	}
	else 
	{
		btn->SetFaceColor(RGB(240, 240, 240), true);
	}
}


void CFaceMatchAlarmDisplayDlg::OnBnClickedButtonSubscribIpc()
{
	int index = m_ipcSmartType.GetCurSel();
	CMFCButton* btn = (CMFCButton*)GetDlgItem(IDC_BUTTON_SUBSCRIB_IPC);

	CComboBox* comboIPC = reinterpret_cast<CComboBox*>(GetDlgItem(IDC_COMBO_IPC_CHANNEL));
	int iCurChl = comboIPC->GetCurSel() + 1;  // 对于多目IPC，通道号从1开始

	if (index >= 0 && index < m_ipcSmartTypes.size()) 
	{
		std::string dicKey = std::to_string(m_userID) + '#' + std::to_string(iCurChl);
		NET_SDK_SMART_EVENT_TYPE smartType = m_ipcSmartTypes[index].second;
		if (m_userIpcSubscribeState.count(dicKey) == 0)
		{
			NET_DVR_SUBSCRIBE_REPLY sSmartSubscrib = { 0 };
			State state = { 0 };
			BOOL ret = NET_SDK_SmartSubscrib(m_userID, (DWORD)smartType, iCurChl, &sSmartSubscrib);
			if (ret)
			{
				state.status = TRUE;
				memcpy(state.serverAddress, sSmartSubscrib.serverAddress, sizeof(sSmartSubscrib.serverAddress));
				m_userIpcSubscribeState[dicKey][smartType] = state;
				btn->SetFaceColor(RGB(20, 238, 1), true);
			}
			else 
			{
				AfxMessageBox(" NET_SDK_SmartSubscrib  error\n");
			}

		}
		else 
		{
			if (m_userIpcSubscribeState[dicKey].count(smartType) > 0 && m_userIpcSubscribeState[dicKey][smartType].status)
			{
				int dwResult = 0;
				BOOL ret = NET_SDK_UnSmartSubscrib(m_userID, (DWORD)smartType, iCurChl, m_userIpcSubscribeState[dicKey][smartType].serverAddress, &dwResult);
				if (ret)
				{
					m_userIpcSubscribeState[dicKey][smartType].status = FALSE;
					memset(m_userIpcSubscribeState[dicKey][smartType].serverAddress, 0, 256);
					btn->SetFaceColor(RGB(240, 240, 240), true);
				}
				else 
				{
					AfxMessageBox(" NET_SDK_UnSmartSubscrib  error\n");
				}
			}
			else 
			{
				NET_DVR_SUBSCRIBE_REPLY sSmartSubscrib = { 0 };
				State state = { 0 };
				BOOL ret = NET_SDK_SmartSubscrib(m_userID, (DWORD)smartType, iCurChl, &sSmartSubscrib);
				if (ret) 
				{
					state.status = TRUE;
					memcpy(state.serverAddress, sSmartSubscrib.serverAddress, sizeof(sSmartSubscrib.serverAddress));
					m_userIpcSubscribeState[dicKey][smartType] = state;
					btn->SetFaceColor(RGB(20, 238, 1), true);
				}
				else 
				{
					AfxMessageBox(" NET_SDK_SmartSubscrib  error\n");
				}
			}
		}
	}
	else 
	{
		AfxMessageBox(" Please Select smart event type!\n");
	}

}

void CFaceMatchAlarmDisplayDlg::OnShowWindow(BOOL bShow, UINT nStatus) {
	CDialog::OnShowWindow(bShow, nStatus);

	if (bShow) {
		SetEditSmartConfigEnable(false);
		DestroyRuleButtons();
	}
}


void CFaceMatchAlarmDisplayDlg::OnBnClickedMfcbuttonApply()
{
	UpdateData();//Updating control data to bound variables
	int eventTypeSel = m_cfgEventTypeCombo.GetCurSel();
	if (eventTypeSel < 0 || eventTypeSel >= m_cfgSmartTypes.size()) {
		AfxMessageBox("Please select event type!");
		return;
	}
	DWORD enventType = (DWORD)m_cfgSmartTypes[eventTypeSel].second;
	int holdTimeSel = m_holdTimeCombo.GetCurSel();
	if (holdTimeSel < 0 || holdTimeSel >= m_cfgHoldTimeTypes.size()) {
		if(m_iveCommonCfg.alarmHoldTime!=-1)
		{
			AfxMessageBox("Please select hold time!");
			return;
		}
	}else
	{
		m_iveCommonCfg.alarmHoldTime = m_cfgHoldTimeTypes[holdTimeSel].second;
	}
	
	std::unique_ptr<char[]>ruleCfgs = std::make_unique<char[]>(1000 * 1024);
	memcpy(ruleCfgs.get(), &m_iveCommonCfg, sizeof(NET_SDK_IVE_COMMON_CFG));
	for (int i = 0; i < m_iveDetectRuleCfgs.size(); i++) {
		memcpy(ruleCfgs.get() + sizeof(NET_SDK_IVE_COMMON_CFG) + sizeof(NET_SDK_IVE_DETECT_RULE_CFG) * i, &m_iveDetectRuleCfgs[i], sizeof(NET_SDK_IVE_DETECT_RULE_CFG));
	}
	bool ret = NET_SDK_EditSmartEventConfig(m_userID, enventType, m_channel, ruleCfgs.get(), 1000 * 1024);
	if (ret) {
		AfxMessageBox("Edit smart event config success!");
	}
	else {
		AfxMessageBox("Edit smart event config failed!");
	}
}


void CFaceMatchAlarmDisplayDlg::OnCbnSelchangeComboCfgEvent()
{
	NET_SDK_SMART_SUPPORT support = { 0 };
	bool ret = NET_SDK_GetSmarEventSupport(m_userID, m_channel, &support);
	if (!ret) {
		return;
	}
	int index = m_cfgEventTypeCombo.GetCurSel();
	if (index < 0 || index >= m_cfgSmartTypes.size()) {
		return;
	}
	DWORD enventType = (DWORD)m_cfgSmartTypes[index].second;


	switch (enventType) {

		case NET_SDK_SMART_EVENT_TYPE_TRIPWIRE:
		{
			bool enable = m_deviceinfo->deviceType == NET_SDK_NVR ? true : support.supportTripwire;
			SetEditSmartConfigEnable(enable);
			GetSmartConfig(enventType, enable);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_PEA_TARGET:
		{
			bool enable = m_deviceinfo->deviceType == NET_SDK_NVR ? true : support.supportPea;
			SetEditSmartConfigEnable(enable);
			GetSmartConfig(enventType, enable);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_NVR_AOIENTRY:
		{
			bool enable = m_deviceinfo->deviceType == NET_SDK_NVR ? true : support.supportAOIEntry;
			SetEditSmartConfigEnable(enable);
			GetSmartConfig(enventType, enable);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_NVR_AOILEAVE:
		{
			bool enable = m_deviceinfo->deviceType == NET_SDK_NVR ? true : support.supportAOILeave;
			SetEditSmartConfigEnable(enable);
			GetSmartConfig(enventType, enable);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_LOITER:
		{
			SetEditSmartConfigEnable(support.supportLoitering);
			GetSmartConfig(enventType, support.supportLoitering);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_PVD:
		{
			SetEditSmartConfigEnable(support.supportPvd);
			GetSmartConfig(enventType, support.supportPvd);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_PASSLINE:
		{
			SetEditSmartConfigEnable(support.supportPassLine);
			GetSmartConfig(enventType, support.supportPassLine);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_TRAFFIC:
		{
			SetEditSmartConfigEnable(support.supportRegionStatistics);
			GetSmartConfig(enventType, support.supportRegionStatistics);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_HEATMAP:
		{
			SetEditSmartConfigEnable(support.supportHeatMap);
			GetSmartConfig(enventType, support.supportHeatMap);
			break;
		}
		case NET_SDK_SMART_EVENT_TYPE_VSD:
		{
			SetEditSmartConfigEnable(support.supportVideoMetadata);
			GetSmartConfig(enventType, support.supportVideoMetadata);
			break;
		}
		default: 
		{
			SetEditSmartConfigEnable(false);
			break;
		}

	}

}


void CFaceMatchAlarmDisplayDlg::OnDynamicButtonClick(UINT nID)
{
	m_currentRuleIndex = nID - IDC_DYNAMIC_BUTTON_START;
	m_iveDetectRuleCfg = m_iveDetectRuleCfgs[m_currentRuleIndex];
	for (int i = 0; i < m_ruleButtons.size(); i++) {
		CMFCButton* pButton = m_ruleButtons[i];
		if (i == m_currentRuleIndex) {
			pButton->SetFaceColor(RGB(20, 238, 1), true);
		}
		else {
			pButton->SetFaceColor(RGB(240, 240, 240), true);
		}
	}
	UpdateData(FALSE);
}





void CFaceMatchAlarmDisplayDlg::OnNMReleasedcaptureSliderPerson(NMHDR* pNMHDR, LRESULT* pResult)
{
	*pResult = 0;
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnNMReleasedcaptureSliderCar(NMHDR* pNMHDR, LRESULT* pResult)
{
	*pResult = 0;
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnNMReleasedcaptureSliderBike(NMHDR* pNMHDR, LRESULT* pResult)
{
	*pResult = 0;
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnBnClickedCheckPerson()
{
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnBnClickedCheckCar()
{
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnBnClickedCheckNoneMotor()
{
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnEnChangeEditTimeThresholdPerson()
{
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnEnChangeEditTimeThresholdCar()
{
	UpdateEditRuleData();
}


void CFaceMatchAlarmDisplayDlg::OnEnChangeEditTimeThresholdMotor()
{
	UpdateEditRuleData();
}
