using System;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class CustomLabelAttribute : PropertyAttribute
{
	// Token: 0x0600029E RID: 670 RVA: 0x00013AC1 File Offset: 0x00011CC1
	private CustomLabelAttribute()
	{
		base.order = 500;
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00013AD4 File Offset: 0x00011CD4
	public CustomLabelAttribute(string sLabel)
	{
		this.m_sCustomLabel = sLabel;
		base.order = 500;
	}

	// Token: 0x040004F6 RID: 1270
	public readonly string m_sCustomLabel;
}
