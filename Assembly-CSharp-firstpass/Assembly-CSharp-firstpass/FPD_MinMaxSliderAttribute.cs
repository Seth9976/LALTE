using System;
using UnityEngine;

// Token: 0x02000009 RID: 9
public class FPD_MinMaxSliderAttribute : PropertyAttribute
{
	// Token: 0x06000017 RID: 23 RVA: 0x0000251C File Offset: 0x0000071C
	public FPD_MinMaxSliderAttribute(int min, int max)
	{
		this.MinValue = (float)min;
		this.MaxValue = (float)max;
	}

	// Token: 0x04000008 RID: 8
	public float MinValue = -60f;

	// Token: 0x04000009 RID: 9
	public float MaxValue = 60f;
}
