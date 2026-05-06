// AiRulePainter.cpp

#include "AiRulePainter.h"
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
#include "DVR_NET_SDK.h";
#include <cstdlib>          // std::atoi
#include <GdiPlus.h>
#include <windows.h>


using namespace Gdiplus;

// ----------------- local structs -----------------

struct FRect
{
    float x;
    float y;
    float w;
    float h;
};

struct FBox
{
    float left;
    float top;
    float right;
    float bottom;
};

// ----------------- local scaling helpers -----------------
// NOTE: adjust divisor (10000) if your AI coordinates use a different range

static int ScaleX(int val, UINT imgW)
{
    if ((int)imgW <= 0) return 0;
    if (val < 0) val = 0;
    return (val * (int)imgW) / 10000;
}

static int ScaleY(int val, UINT imgH)
{
    if ((int)imgH <= 0) return 0;
    if (val < 0) val = 0;
    return (val * (int)imgH) / 10000;
}

// ----------------- AI rule cache -----------------

struct AiRuleCache
{
    bool        initialized = false;
    LONG        userId = 0;
    bool        hasTripwire = false;
    bool        hasPerimeter = false;
    DWORD       lastFetchMs = 0;
    std::string xmlTripwire;
    std::string xmlPerimeter;
};

// adjust max channels if needed
static const int       MAX_AI_RULE_CHANNELS = 64;
static AiRuleCache     g_aiRuleCache[MAX_AI_RULE_CHANNELS];

// e.g. 60 seconds TTL
static const DWORD AI_RULE_TTL_MS = 1 * 1000;

// ----------------- XML helpers -----------------

static std::string BuildAiRuleRequestBody(LONG sdkChannel)
{
    int cfgChannel = static_cast<int>(sdkChannel) + 1;

    char chlId[64] = { 0 };
    std::snprintf(
        chlId,
        sizeof(chlId),
        "%08d-0000-0000-0000-000000000000",
        cfgChannel
    );

    char xml[512];
    std::snprintf(xml, sizeof(xml),
        "<?xml version=\"1.0\" encoding=\"utf-8\"?>"
        "<request version=\"1.0\" systemType=\"NVMS-9000\" clientType=\"WEB\">"
        "  <condition>"
        "    <chlId>{%s}</chlId>"
        "  </condition>"
        "  <requireField>"
        "    <param/>"
        "    <trigger/>"
        "  </requireField>"
        "</request>",
        chlId
    );

    return std::string(xml);
}

// Call NET_SDK_TransparentConfig and return XML as std::string
static bool QueryTransparentConfigXml(
    LONG            userId,
    LONG            sdkChannel,
    const char* url,       // "queryTripwire"/"queryPerimeter"
    std::string& outXml
)
{
    std::string body = BuildAiRuleRequestBody(sdkChannel);

    std::vector<char> buf(64 * 1024 + 1, 0);
    DWORD bytes = 0;

    BOOL ok = NET_SDK_TransparentConfig(
        userId,
        (char*)body.c_str(),
        (char*)url,
        buf.data(),
        (DWORD)(buf.size() - 1),
        &bytes
    );

    if (!ok || bytes == 0)
        return false;

    buf[bytes] = '\0';
    outXml.assign(buf.data(), bytes);
    return true;
}

// Get cached XML or re-query if TTL/userId changed
static void EnsureAiRulesCached(
    LONG         userId,
    LONG         channel,
    std::string& xmlTripwire,
    std::string& xmlPerimeter)
{
    xmlTripwire.clear();
    xmlPerimeter.clear();

    if (channel < 0 || channel >= MAX_AI_RULE_CHANNELS)
    {
        // out of range -> no cache
        QueryTransparentConfigXml(userId, channel, "queryTripwire", xmlTripwire);
        QueryTransparentConfigXml(userId, channel, "queryPerimeter", xmlPerimeter);
        return;
    }

    AiRuleCache& c = g_aiRuleCache[channel];
    DWORD now = GetTickCount();

    bool expired =
        !c.initialized ||
        c.userId != userId ||
        (now - c.lastFetchMs) > AI_RULE_TTL_MS;

    if (expired)
    {
        c.xmlTripwire.clear();
        c.xmlPerimeter.clear();

        c.hasTripwire = QueryTransparentConfigXml(userId, channel, "queryTripwire", c.xmlTripwire);
        c.hasPerimeter = QueryTransparentConfigXml(userId, channel, "queryPerimeter", c.xmlPerimeter);

        c.userId = userId;
        c.lastFetchMs = now;
        c.initialized = true;
    }

    if (c.hasTripwire)
        xmlTripwire = c.xmlTripwire;
    if (c.hasPerimeter)
        xmlPerimeter = c.xmlPerimeter;
}

// tinyxml2 helpers
static int GetIntAttr(tinyxml2::XMLElement* elem, const char* name, int defVal = 0)
{
    if (!elem || !name) return defVal;
    const char* s = elem->Attribute(name);
    if (!s) return defVal;
    return std::atoi(s);
}

static int GetChildInt(tinyxml2::XMLElement* parent, const char* name, int defVal = 0)
{
    if (!parent || !name) return defVal;
    tinyxml2::XMLElement* child = parent->FirstChildElement(name);
    if (!child) return defVal;
    const char* t = child->GetText();
    if (!t) return defVal;
    return std::atoi(t);
}

static tinyxml2::XMLElement* GetParamIfEnabled(tinyxml2::XMLDocument& doc)
{
    using namespace tinyxml2;

    XMLElement* root = doc.RootElement();   // <response>
    if (!root) return nullptr;

    XMLElement* statusElem = root->FirstChildElement("status");
    if (!statusElem) return nullptr;
    const char* statusText = statusElem->GetText();
    if (!statusText || _stricmp(statusText, "success") != 0)
        return nullptr;

    XMLElement* content = root->FirstChildElement("content");
    if (!content) return nullptr;

    XMLElement* chl = content->FirstChildElement("chl");
    if (!chl) return nullptr;

    XMLElement* param = chl->FirstChildElement("param");
    if (!param) return nullptr;

    XMLElement* sw = param->FirstChildElement("switch");
    if (!sw) return nullptr;
    const char* swText = sw->GetText();
    if (!swText || _stricmp(swText, "true") != 0)
        return nullptr;

    return param;
}

// Parse tripwire (line crossing) rules into shapes
static void ParseTripwireLines(
    const std::string& xml,
    UINT                                    imgW,
    UINT                                    imgH,
    std::vector< std::vector<PointF> >& outShapes
)
{
    tinyxml2::XMLDocument doc;
    if (doc.Parse(xml.c_str(), xml.size()) != tinyxml2::XML_SUCCESS)
        return;

    tinyxml2::XMLElement* param = GetParamIfEnabled(doc);
    if (!param)
        return;

    tinyxml2::XMLElement* lineList = param->FirstChildElement("line");
    if (!lineList)
        return;

    int count = GetIntAttr(lineList, "count", 0);
    if (count > 4) count = 4;

    int idx = 0;
    for (tinyxml2::XMLElement* item = lineList->FirstChildElement("item");
        item && idx < count;
        item = item->NextSiblingElement("item"), ++idx)
    {
        tinyxml2::XMLElement* startPt = item->FirstChildElement("startPoint");
        tinyxml2::XMLElement* endPt = item->FirstChildElement("endPoint");
        if (!startPt || !endPt)
            continue;

        int x1 = GetChildInt(startPt, "X", 0);
        int y1 = GetChildInt(startPt, "Y", 0);
        int x2 = GetChildInt(endPt, "X", 0);
        int y2 = GetChildInt(endPt, "Y", 0);

        if (x1 == 0 && y1 == 0 && x2 == 0 && y2 == 0)
            continue;

        PointF p1((float)ScaleX(x1, imgW), (float)ScaleY(y1, imgH));
        PointF p2((float)ScaleX(x2, imgW), (float)ScaleY(y2, imgH));

        std::vector<PointF> shape;
        shape.push_back(p1);
        shape.push_back(p2);
        outShapes.push_back(std::move(shape));
    }
}

// Parse perimeter polygons into shapes
static void ParsePerimeterPolygons(
    const std::string& xml,
    UINT                                    imgW,
    UINT                                    imgH,
    std::vector< std::vector<PointF> >& outShapes
)
{
    tinyxml2::XMLDocument doc;
    if (doc.Parse(xml.c_str(), xml.size()) != tinyxml2::XML_SUCCESS)
        return;

    tinyxml2::XMLElement* param = GetParamIfEnabled(doc);
    if (!param)
        return;

    tinyxml2::XMLElement* boundaryList = param->FirstChildElement("boundary");
    if (!boundaryList)
        return;

    int bCount = GetIntAttr(boundaryList, "count", 0);
    if (bCount > 4) bCount = 4;

    int bIdx = 0;
    for (tinyxml2::XMLElement* item = boundaryList->FirstChildElement("item");
        item && bIdx < bCount;
        item = item->NextSiblingElement("item"), ++bIdx)
    {
        tinyxml2::XMLElement* pointList = item->FirstChildElement("point");
        if (!pointList)
            continue;

        int pCount = GetIntAttr(pointList, "count", 0);
        if (pCount < 3) continue;
        if (pCount > 6) pCount = 6;

        std::vector<PointF> shape;
        shape.reserve(pCount);

        bool anyNonZero = false;
        int pIdx = 0;

        for (tinyxml2::XMLElement* pItem = pointList->FirstChildElement("item");
            pItem && pIdx < pCount;
            pItem = pItem->NextSiblingElement("item"), ++pIdx)
        {
            int x = GetChildInt(pItem, "X", 0);
            int y = GetChildInt(pItem, "Y", 0);

            if (!(x == 0 && y == 0))
                anyNonZero = true;

            PointF pt((float)ScaleX(x, imgW), (float)ScaleY(y, imgH));
            shape.push_back(pt);
        }

        if (!anyNonZero || shape.size() < 3)
            continue;

        outShapes.push_back(std::move(shape));
    }
}

// Bounding-box helpers for overlap detection
static FBox RectToBox(const FRect& r)
{
    FBox b;
    b.left = r.x;
    b.top = r.y;
    b.right = r.x + r.w;
    b.bottom = r.y + r.h;
    return b;
}

static FBox ShapeToBox(const std::vector<PointF>& shape)
{
    FBox b{ 0,0,0,0 };
    if (shape.empty()) return b;

    float minX = shape[0].X;
    float maxX = shape[0].X;
    float minY = shape[0].Y;
    float maxY = shape[0].Y;

    for (const auto& p : shape)
    {
        if (p.X < minX) minX = p.X;
        if (p.X > maxX) maxX = p.X;
        if (p.Y < minY) minY = p.Y;
        if (p.Y > maxY) maxY = p.Y;
    }

    b.left = minX;
    b.right = maxX;
    b.top = minY;
    b.bottom = maxY;
    return b;
}

static bool BoxesOverlap(const FBox& a, const FBox& b)
{
    if (a.right < b.left)   return false;
    if (a.left > b.right)  return false;
    if (a.bottom < b.top)    return false;
    if (a.top > b.bottom) return false;
    return true;
}
extern void InitGDIPlusOnce();

using namespace Gdiplus;

// Find CLSID of encoder for given MIME type (e.g. L"image/jpeg")
int GetEncoderClsid(const WCHAR* format, CLSID* pClsid)
{
    UINT num = 0;       // number of image encoders
    UINT size = 0;      // size of the image encoder array in bytes

    GetImageEncodersSize(&num, &size);
    if (size == 0)
        return -1;      // no encoders

    std::vector<BYTE> buffer(size);
    ImageCodecInfo* pImageCodecInfo =
        reinterpret_cast<ImageCodecInfo*>(buffer.data());

    if (GetImageEncoders(num, size, pImageCodecInfo) != Ok)
        return -1;

    for (UINT j = 0; j < num; ++j)
    {
        if (wcscmp(pImageCodecInfo[j].MimeType, format) == 0)
        {
            *pClsid = pImageCodecInfo[j].Clsid;
            return (int)j;  // encoder index
        }
    }

    return -1;  // not found
}


static ULONG_PTR g_gdiplusToken;

int  GetEncoderClsid(const WCHAR* format, CLSID* pClsid);

static void InitGDIPlusOnce()
{
    static bool inited = false;
    if (!inited)
    {
        GdiplusStartupInput gdiplusStartupInput;
        GdiplusStartup(&g_gdiplusToken, &gdiplusStartupInput, NULL);
        inited = true;
    }
}

namespace AiPainter {


    // Public API
    void ClearAllAiRuleCaches()
    {
        for (int i = 0; i < MAX_AI_RULE_CHANNELS; ++i)
            g_aiRuleCache[i] = AiRuleCache{};
    }

    // ----------------- main API function -----------------

    void DrawTrajectRectsOnImage(
        LONG                        userId,
        const char* inPath,
        const char* outPath,
        const NET_SDK_TRAIECT_RECT* rectInfo,
        LONG                        channel
    )
    {
        InitGDIPlusOnce();

        wchar_t wIn[MAX_PATH], wOut[MAX_PATH];
        MultiByteToWideChar(CP_ACP, 0, inPath, -1, wIn, _countof(wIn));
        MultiByteToWideChar(CP_ACP, 0, outPath, -1, wOut, _countof(wOut));

        Bitmap bmp(wIn);
        if (bmp.GetLastStatus() != Ok)
        {
            CopyFileA(inPath, outPath, FALSE);
            return;
        }

        UINT imgW = bmp.GetWidth();
        UINT imgH = bmp.GetHeight();

        Graphics g(&bmp);

        // 1) Target rects from TRAIECT
        std::vector<FRect> targetRects;

        if (rectInfo && rectInfo->count > 0)
        {
            UINT n = rectInfo->count;
            if (n > 32) n = 32;

            for (UINT i = 0; i < n; ++i)
            {
                const RECTANGLE& r = rectInfo->rect[i];

                int x1 = ScaleX(r.X1, imgW);
                int y1 = ScaleY(r.Y1, imgH);
                int x2 = ScaleX(r.X2, imgW);
                int y2 = ScaleY(r.Y2, imgH);

                int w = x2 - x1;
                int h = y2 - y1;
                if (w <= 0 || h <= 0)
                    continue;

                targetRects.push_back(FRect{
                    (float)x1,
                    (float)y1,
                    (float)w,
                    (float)h
                    });
            }
        }

        // 2) AI rules from cache/XML
        std::vector< std::vector<PointF> > tripwireShapes;
        std::vector< std::vector<PointF> > perimeterShapes;

        std::string xmlTripwire;
        std::string xmlPerimeter;

        EnsureAiRulesCached(userId, channel, xmlTripwire, xmlPerimeter);

        if (!xmlTripwire.empty())
            ParseTripwireLines(xmlTripwire, imgW, imgH, tripwireShapes);
        if (!xmlPerimeter.empty())
            ParsePerimeterPolygons(xmlPerimeter, imgW, imgH, perimeterShapes);

        // 3) Overlap detection
        std::vector<bool> targetHit(targetRects.size(), false);
        std::vector<bool> tripwireHit(tripwireShapes.size(), false);
        std::vector<bool> perimeterHit(perimeterShapes.size(), false);

        std::vector<FBox> targetBoxes;
        targetBoxes.reserve(targetRects.size());
        for (const auto& tr : targetRects)
            targetBoxes.push_back(RectToBox(tr));

        std::vector<FBox> tripwireBoxes;
        tripwireBoxes.reserve(tripwireShapes.size());
        for (const auto& sh : tripwireShapes)
            tripwireBoxes.push_back(ShapeToBox(sh));

        std::vector<FBox> perimeterBoxes;
        perimeterBoxes.reserve(perimeterShapes.size());
        for (const auto& sh : perimeterShapes)
            perimeterBoxes.push_back(ShapeToBox(sh));

        for (size_t ti = 0; ti < targetBoxes.size(); ++ti)
        {
            const FBox& tb = targetBoxes[ti];

            for (size_t li = 0; li < tripwireBoxes.size(); ++li)
            {
                if (BoxesOverlap(tb, tripwireBoxes[li]))
                {
                    targetHit[ti] = true;
                    tripwireHit[li] = true;
                }
            }

            for (size_t pi = 0; pi < perimeterBoxes.size(); ++pi)
            {
                if (BoxesOverlap(tb, perimeterBoxes[pi]))
                {
                    targetHit[ti] = true;
                    perimeterHit[pi] = true;
                }
            }
        }

        // 4) Pens / colors
        Pen penTargetNormal(Color(255, 0, 255, 0), 3.0f);   // green
        Pen penTargetHit(Color(255, 255, 255, 0), 3.0f); // yellow

        Pen penRuleNormal(Color(255, 0, 0, 255), 3.0f);   // blue
        Pen penRuleHit(Color(255, 255, 0, 0), 3.0f);   // red

        // 5) Draw rules then targets

        // tripwire lines
        for (size_t i = 0; i < tripwireShapes.size(); ++i)
        {
            const auto& shape = tripwireShapes[i];
            if (shape.size() != 2) continue;

            Pen* p = tripwireHit[i] ? &penRuleHit : &penRuleNormal;

            g.DrawLine(
                p,
                shape[0].X, shape[0].Y,
                shape[1].X, shape[1].Y
            );
        }

        // perimeter polygons
        for (size_t i = 0; i < perimeterShapes.size(); ++i)
        {
            const auto& shape = perimeterShapes[i];
            if (shape.size() < 3) continue;

            Pen* p = perimeterHit[i] ? &penRuleHit : &penRuleNormal;

            std::vector<PointF> pts = shape;
            g.DrawPolygon(p, pts.data(), (INT)pts.size());
        }

        // targets
        for (size_t i = 0; i < targetRects.size(); ++i)
        {
            const auto& tr = targetRects[i];
            Pen* p = targetHit[i] ? &penTargetHit : &penTargetNormal;

            g.DrawRectangle(
                p,
                (INT)tr.x, (INT)tr.y,
                (INT)tr.w, (INT)tr.h
            );
        }

        // 6) Save JPEG
        CLSID clsidJpeg;
        if (GetEncoderClsid(L"image/jpeg", &clsidJpeg) == -1)
        {
            CopyFileA(inPath, outPath, FALSE);
            return;
        }

        Status st = bmp.Save(wOut, &clsidJpeg, NULL);
        if (st != Ok)
            CopyFileA(inPath, outPath, FALSE);
    }
}
