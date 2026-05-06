using System;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class FPD_SuffixAttribute : PropertyAttribute
{
	// Token: 0x06000020 RID: 32 RVA: 0x00002669 File Offset: 0x00000869
	public FPD_SuffixAttribute(float min, float max, FPD_SuffixAttribute.SuffixMode mode = FPD_SuffixAttribute.SuffixMode.From0to100, string suffix = "%", bool editable = true, int wider = 0)
	{
		this.Min = min;
		this.Max = max;
		this.Mode = mode;
		this.Suffix = suffix;
		this.editableValue = editable;
		this.widerField = wider;
	}

	// Token: 0x0400001C RID: 28
	public readonly float Min;

	// Token: 0x0400001D RID: 29
	public readonly float Max;

	// Token: 0x0400001E RID: 30
	public readonly FPD_SuffixAttribute.SuffixMode Mode;

	// Token: 0x0400001F RID: 31
	public readonly string Suffix;

	// Token: 0x04000020 RID: 32
	public readonly bool editableValue;

	// Token: 0x04000021 RID: 33
	public readonly int widerField;

	// Token: 0x0200021A RID: 538
	public enum SuffixMode
	{
		// Token: 0x04000B64 RID: 2916
		From0to100,
		// Token: 0x04000B65 RID: 2917
		PercentageUnclamped,
		// Token: 0x04000B66 RID: 2918
		FromMinToMax,
		// Token: 0x04000B67 RID: 2919
		FromMinToMaxRounded
	}
}
