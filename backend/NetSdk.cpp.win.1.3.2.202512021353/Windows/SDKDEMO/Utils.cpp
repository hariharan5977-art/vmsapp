#include "stdafx.h"
#include "Utils.h"
#include <wtypes.h>

bool UTF8ToGB(char* pDest, int nDestLen, const char* pSrc, int nSrcLen)
{
	if (!pDest || !pSrc || nDestLen <= 0 || nSrcLen <= 0)
		return false;

#ifdef WIN32
	WCHAR* strSrc = NULL;

	// obtain the size of the temporary variable
	int i = MultiByteToWideChar(CP_UTF8, 0, pSrc, -1, NULL, 0);
	strSrc = new WCHAR[i + 1];
	MultiByteToWideChar(CP_UTF8, 0, pSrc, -1, strSrc, i);

	// obtain the size of the temporary variable
	i = WideCharToMultiByte(CP_ACP, 0, strSrc, -1, NULL, 0, NULL, NULL);
	WideCharToMultiByte(CP_ACP, 0, strSrc, -1, pDest, i, NULL, NULL);

	delete[]strSrc;
#else

#endif
	return true;
}

void ANSItoUTF8(const char* ansi, long srcLen, char* utf8, long destLen)
{
	wchar_t* pUnicode = new wchar_t[srcLen];

	// Convert ANSI multibyte to Unicode
	memset(pUnicode, 0, sizeof(wchar_t) * srcLen);
	int retNum = MultiByteToWideChar(CP_ACP, 0, ansi, srcLen, pUnicode, srcLen);

	// Convert Unicode to UTF8
	memset(utf8, 0, destLen);
	// Reserve the last byte to store the string terminator
	WideCharToMultiByte(CP_UTF8, 0, pUnicode, retNum, (char*)utf8, destLen - 1, NULL, NULL);
	delete[] pUnicode;
}


std::string DDTIME2String(const DD_TIME& time)
{
	char tmp[64];
	int len = snprintf(tmp, sizeof(tmp), "%04d-%02d-%02d %02d:%02d:%02d",
		time.year + 1900, time.month + 1, time.mday,
		time.hour, time.minute, time.second);

	if (len < 0) {
		return "";
	}
	if (static_cast<size_t>(len) >= sizeof(tmp)) {
		return "";
	}

	return std::string(tmp);
}