using System;
using UnityEngine;

// Token: 0x02000050 RID: 80
public class SGClampFloatAttribute : PropertyAttribute
{
	// Token: 0x060002A8 RID: 680 RVA: 0x00013C05 File Offset: 0x00011E05
	private SGClampFloatAttribute()
	{
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00013C0D File Offset: 0x00011E0D
	public SGClampFloatAttribute(float fMinValue, float fMaxValue)
	{
		this.m_fMinValue = fMinValue;
		this.m_fMaxValue = fMaxValue;
	}

	// Token: 0x04000503 RID: 1283
	public readonly float m_fMinValue;

	// Token: 0x04000504 RID: 1284
	public readonly float m_fMaxValue;
}
