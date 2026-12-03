#include "stdafx.h"
#include "SDKDEMO.h"
#include "CusSlider.h"


// CusSlider

IMPLEMENT_DYNAMIC(CusSlider, CSliderCtrl)

CusSlider::CusSlider()
{

}

CusSlider::~CusSlider()
{
}


BEGIN_MESSAGE_MAP(CusSlider, CSliderCtrl)
	ON_WM_LBUTTONDOWN()
END_MESSAGE_MAP()



void CusSlider::OnLButtonDown(UINT nFlags, CPoint point) {
    CRect tRect;
    GetThumbRect(&tRect);
    if (tRect.PtInRect(point))
    {
        CSliderCtrl::OnLButtonDown(nFlags, point);
        return;
    }

    CRect rcSlider;

    GetChannelRect(&rcSlider);
    int nMax = GetRangeMax();
    float fInterval = float(rcSlider.Width()) / nMax;
    float fPos = (point.x - rcSlider.left + fInterval - 1) / fInterval;

    CSliderCtrl::SetPos((int)fPos);
    GetParent()->PostMessage(WM_USER + 100, 0, 0);
}
