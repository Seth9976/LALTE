using System;
using UnityEngine;

// Token: 0x02000077 RID: 119
[Serializable]
public struct SGRandomMinMax
{
	// Token: 0x0600051D RID: 1309 RVA: 0x000205FA File Offset: 0x0001E7FA
	public SGRandomMinMax(float fMin, float fMax)
	{
		this.min = fMin;
		this.max = fMax;
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x0002060A File Offset: 0x0001E80A
	public SGRandomMinMax(float fMin, float fMax, string sLabel)
	{
		this.min = fMin;
		this.max = fMax;
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x0002061A File Offset: 0x0001E81A
	public float GetRandom()
	{
		return global::UnityEngine.Random.Range(this.min, this.max);
	}

	// Token: 0x04000695 RID: 1685
	public float min;

	// Token: 0x04000696 RID: 1686
	public float max;
}
