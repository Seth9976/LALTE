using System;
using UnityEngine;

// Token: 0x0200000C RID: 12
public class FPD_WidthAttribute : PropertyAttribute
{
	// Token: 0x0600001C RID: 28 RVA: 0x000025E5 File Offset: 0x000007E5
	public FPD_WidthAttribute(int labelWidth)
	{
		this.LabelWidth = (float)labelWidth;
	}

	// Token: 0x04000011 RID: 17
	public float LabelWidth;
}
