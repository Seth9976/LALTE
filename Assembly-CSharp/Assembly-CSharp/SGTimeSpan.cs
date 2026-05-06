using System;
using UnityEngine;

// Token: 0x02000079 RID: 121
[Serializable]
public struct SGTimeSpan
{
	// Token: 0x06000526 RID: 1318 RVA: 0x00020750 File Offset: 0x0001E950
	public SGTimeSpan(float fMin, float fMax)
	{
		this.min = fMin;
		this.max = fMax;
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x00020760 File Offset: 0x0001E960
	public float GetValue(float fInterpolator)
	{
		return Mathf.Lerp(this.min, this.max, fInterpolator);
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x00020774 File Offset: 0x0001E974
	public bool IsWithin(float fTime)
	{
		return Mathf.Abs(this.min - this.max) > 0.016666668f && fTime >= this.min && fTime <= this.max;
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x000207A8 File Offset: 0x0001E9A8
	public bool IsWithinNormalized(float fTime, bool bWrap = false)
	{
		float num = Mathf.Clamp01(this.min);
		float num2 = Mathf.Clamp01(this.max);
		if (Mathf.Abs(num - num2) <= 0.016666668f)
		{
			return false;
		}
		if (num < num2)
		{
			return fTime >= this.min && fTime <= this.max;
		}
		if (bWrap)
		{
			if (fTime >= num && fTime <= 1f)
			{
				return true;
			}
			if (fTime >= 0f && fTime <= num2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000699 RID: 1689
	[SGClampFloat(0f, 3600f)]
	public float min;

	// Token: 0x0400069A RID: 1690
	[SGClampFloat(0f, 3600f)]
	public float max;
}
