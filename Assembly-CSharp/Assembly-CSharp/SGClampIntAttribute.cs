using System;
using UnityEngine;

// Token: 0x0200004F RID: 79
public class SGClampIntAttribute : PropertyAttribute
{
	// Token: 0x060002A6 RID: 678 RVA: 0x00013BE0 File Offset: 0x00011DE0
	private SGClampIntAttribute()
	{
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00013BE8 File Offset: 0x00011DE8
	public SGClampIntAttribute(int nMinValue, int nMaxValue, bool bDelayed = false)
	{
		this.m_nMinValue = nMinValue;
		this.m_nMaxValue = nMaxValue;
		this.m_bDelayed = bDelayed;
	}

	// Token: 0x04000500 RID: 1280
	public readonly int m_nMinValue;

	// Token: 0x04000501 RID: 1281
	public readonly int m_nMaxValue;

	// Token: 0x04000502 RID: 1282
	public readonly bool m_bDelayed;
}
