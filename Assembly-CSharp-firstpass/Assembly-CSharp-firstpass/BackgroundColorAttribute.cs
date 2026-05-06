using System;
using UnityEngine;

// Token: 0x0200000B RID: 11
public class BackgroundColorAttribute : PropertyAttribute
{
	// Token: 0x06000019 RID: 25 RVA: 0x00002568 File Offset: 0x00000768
	public BackgroundColorAttribute()
	{
		this.r = (this.g = (this.b = (this.a = 1f)));
	}

	// Token: 0x0600001A RID: 26 RVA: 0x000025A1 File Offset: 0x000007A1
	public BackgroundColorAttribute(float aR, float aG, float aB, float aA)
	{
		this.r = aR;
		this.g = aG;
		this.b = aB;
		this.a = aA;
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600001B RID: 27 RVA: 0x000025C6 File Offset: 0x000007C6
	public Color Color
	{
		get
		{
			return new Color(this.r, this.g, this.b, this.a);
		}
	}

	// Token: 0x0400000D RID: 13
	public float r;

	// Token: 0x0400000E RID: 14
	public float g;

	// Token: 0x0400000F RID: 15
	public float b;

	// Token: 0x04000010 RID: 16
	public float a;
}
