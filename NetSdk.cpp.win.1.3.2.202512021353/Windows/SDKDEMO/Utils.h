#pragma once
#include <string>
#include "dvrdvsdefine.h"

bool UTF8ToGB(char* pDest, int nDestLen, const char* pSrc, int nSrcLen);

void ANSItoUTF8(const char* ansi, long srcLen, char* utf8, long destLen);

std::string DDTIME2String(const DD_TIME& time);