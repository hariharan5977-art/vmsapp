// stdafx.cpp : source file including only standard include files
// SDKDEMO.pch will be used as a precompilation header
// stdafx.obj will contain precompiled type information

#include "stdafx.h"



int GetBitPos( unsigned long num)
{
	int test = 0;
	int i = -1;
	if(num == 0)
		return i;

	
	while (!test)
	{
		i++;
		test = (num >> i) & 0x1;
	}
	return i;
}
