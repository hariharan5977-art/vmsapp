#pragma once


// CusSlider

class CusSlider : public CSliderCtrl
{
	DECLARE_DYNAMIC(CusSlider)

public:
	CusSlider();
	virtual ~CusSlider();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);

protected:
	DECLARE_MESSAGE_MAP()
};


