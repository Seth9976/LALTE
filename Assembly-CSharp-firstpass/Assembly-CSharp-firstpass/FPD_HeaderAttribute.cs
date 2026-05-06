using System;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class FPD_HeaderAttribute : PropertyAttribute
{
	// Token: 0x06000013 RID: 19 RVA: 0x000024AC File Offset: 0x000006AC
	public FPD_HeaderAttribute(string headerText, float upperPadding = 3f, float bottomPadding = 3f, int addHeight = 2)
	{
		this.HeaderText = headerText;
		this.UpperPadding = upperPadding;
		this.BottomPadding = bottomPadding;
		this.Height = (float)addHeight;
	}

	// Token: 0x04000002 RID: 2
	public string HeaderText;

	// Token: 0x04000003 RID: 3
	public float UpperPadding;

	// Token: 0x04000004 RID: 4
	public float BottomPadding;

	// Token: 0x04000005 RID: 5
	public float Height;
}
