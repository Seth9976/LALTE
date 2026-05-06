using System;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class CopyableAnimCurveAttribute : PropertyAttribute
{
	// Token: 0x060002A0 RID: 672 RVA: 0x00013AEE File Offset: 0x00011CEE
	public CopyableAnimCurveAttribute()
	{
		base.order = 1000;
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00013B01 File Offset: 0x00011D01
	public CopyableAnimCurveAttribute(SGAnimCurveUIType nUIType, float fCustomRangeMin = 0f, float fCustomRangeMax = 0f)
	{
		base.order = 1000;
		this.m_nUIType = nUIType;
		this.m_fCustomRangeMin = fCustomRangeMin;
		this.m_fCustomRangeMax = fCustomRangeMax;
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00013B2C File Offset: 0x00011D2C
	public Rect GetRect()
	{
		switch (this.m_nUIType)
		{
		case SGAnimCurveUIType.Normalized:
			return new Rect(0f, 0f, 1f, 1f);
		case SGAnimCurveUIType.NormalizedMinusOneToOne:
			return new Rect(0f, -1f, 1f, 2f);
		case SGAnimCurveUIType.NormalizedCustomRange:
			return new Rect(0f, this.m_fCustomRangeMin, 1f, this.m_fCustomRangeMax - this.m_fCustomRangeMin);
		default:
			return default(Rect);
		}
	}

	// Token: 0x040004FC RID: 1276
	public readonly SGAnimCurveUIType m_nUIType;

	// Token: 0x040004FD RID: 1277
	private readonly float m_fCustomRangeMin;

	// Token: 0x040004FE RID: 1278
	private readonly float m_fCustomRangeMax;
}
