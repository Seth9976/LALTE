using System;
using UnityEngine;

// Token: 0x0200000D RID: 13
public class FPD_IndentAttribute : PropertyAttribute
{
	// Token: 0x0600001D RID: 29 RVA: 0x000025F5 File Offset: 0x000007F5
	public FPD_IndentAttribute(int indent = 1, int labelsWidth = 0, int spaceAfter = 0)
	{
		this.IndentCount = indent;
		this.LabelsWidth = labelsWidth;
		this.SpaceAfter = spaceAfter;
	}

	// Token: 0x04000012 RID: 18
	public int IndentCount = 1;

	// Token: 0x04000013 RID: 19
	public int LabelsWidth;

	// Token: 0x04000014 RID: 20
	public int SpaceAfter;
}
