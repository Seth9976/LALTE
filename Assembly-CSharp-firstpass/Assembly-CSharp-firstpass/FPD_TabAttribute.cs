using System;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class FPD_TabAttribute : PropertyAttribute
{
	// Token: 0x06000021 RID: 33 RVA: 0x000026A0 File Offset: 0x000008A0
	public FPD_TabAttribute(string headerText, float r = 0.5f, float g = 0.5f, float b = 1f, string iconContent = "", string resourcesIconPath = "", int iconSize = 24, string foldVariable = "")
	{
		this.HeaderText = headerText;
		this.R = r;
		this.G = g;
		this.B = b;
		this.IconContent = iconContent;
		this.ResourcesIconPath = resourcesIconPath;
		this.IconSize = iconSize;
		this.FoldVariable = foldVariable;
	}

	// Token: 0x04000022 RID: 34
	public string HeaderText;

	// Token: 0x04000023 RID: 35
	public float R;

	// Token: 0x04000024 RID: 36
	public float G;

	// Token: 0x04000025 RID: 37
	public float B;

	// Token: 0x04000026 RID: 38
	public string IconContent;

	// Token: 0x04000027 RID: 39
	public string ResourcesIconPath;

	// Token: 0x04000028 RID: 40
	public int IconSize;

	// Token: 0x04000029 RID: 41
	public string FoldVariable;
}
