using System;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class FPD_HorizontalLineAttribute : PropertyAttribute
{
	// Token: 0x0600001E RID: 30 RVA: 0x00002619 File Offset: 0x00000819
	public FPD_HorizontalLineAttribute(float r = 0.55f, float g = 0.55f, float b = 0.55f, float a = 0.7f)
	{
		this.color = new Color(r, g, b, a);
	}

	// Token: 0x04000015 RID: 21
	public Color color;
}
