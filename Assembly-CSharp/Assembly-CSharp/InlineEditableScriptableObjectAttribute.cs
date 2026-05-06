using System;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class InlineEditableScriptableObjectAttribute : PropertyAttribute
{
	// Token: 0x060002A4 RID: 676 RVA: 0x00013BC9 File Offset: 0x00011DC9
	public InlineEditableScriptableObjectAttribute()
	{
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00013BD1 File Offset: 0x00011DD1
	public InlineEditableScriptableObjectAttribute(bool bAlwaysEdit)
	{
		this.m_bAlwaysEdit = bAlwaysEdit;
	}

	// Token: 0x040004FF RID: 1279
	public readonly bool m_bAlwaysEdit;
}
