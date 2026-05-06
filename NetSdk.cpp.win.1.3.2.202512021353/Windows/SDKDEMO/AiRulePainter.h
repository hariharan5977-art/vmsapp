// AiRulePainter.h
#pragma once
#include "stdafx.h"
#include "FaceMatchAlarmDisplayDlg.h"
#include "afxdialogex.h"
#include "atlimage.h"
#include "ConfigDlg.h"
#include "LiveDlg.h"
#include "strdef.h"
#include <algorithm>
#include <string>
#include <array>
#include <vector>
#include "tinyxml2.h"
#include <cstdlib>      // atoi
#include <windows.h>
#include "DVR_NET_SDK.h"   // for LONG, NET_SDK_TRAIECT_RECT, RECTANGLE, NET_SDK_TransparentConfig

// Forward declarations for helpers you already have in your app.
// If these are in some common util header, include that instead and
// remove these externs.
extern void InitGDIPlusOnce();
extern int  GetEncoderClsid(const WCHAR* format, CLSID* pClsid);

namespace AiPainter
{
    // Clear cached AI rule XML (use on logout / device disconnect)
    void ClearAllAiRuleCaches();

    // Draw:
    //  - target rectangles from rectInfo (TRAIECT)
    //  - AI rules (tripwire + perimeter) from TransparentConfig
    //  - violated rules in red, non-violated rules in blue
    //  - violated targets in yellow, others in green
    //
    // userId  = NET_SDK login ID
    // inPath  = input JPEG path (ANSI)
    // outPath = output JPEG path (ANSI)
    // rectInfo= TRAIECT rect info (may be nullptr or count == 0)
    // channel = SDK channel index (0-based)
    void DrawTrajectRectsOnImage(
        LONG                        userId,
        const char* inPath,
        const char* outPath,
        const NET_SDK_TRAIECT_RECT* rectInfo,
        LONG                        channel
    );
}

struct TripwireLine {
    int x1, y1;
    int x2, y2;
};

using TripwireLineList = std::vector<TripwireLine>;        // all lines on one channel
using TripwireLineArray = std::array<TripwireLineList, 128>; // channels 0–127

struct PolyPoint {
    int x;
    int y;
};

using PerimeterPoly = std::vector<PolyPoint>;          // one polygon (area)
using PerimeterPolyList = std::vector<PerimeterPoly>;      // all polys on one channel
using PerimeterPolyArray = std::array<PerimeterPolyList, 128>;

extern TripwireLineArray   g_tripwireLines;   // defined in one .cpp
extern PerimeterPolyArray  g_perimeterPolys;
extern std::mutex          g_aiMutex;
