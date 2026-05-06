using System;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class FPD_PercentageAttribute : PropertyAttribute
{
	// Token: 0x0600001F RID: 31 RVA: 0x00002631 File Offset: 0x00000831
	public FPD_PercentageAttribute(float min, float max, bool goOver100Perc = false, bool editable = true, string suffix = "%", bool basicFromTo = false)
	{
		this.Min = min;
		this.Max = max;
		this.from0to100 = !goOver100Perc;
		this.editableValue = editable;
		this.Suffix = suffix;
		this.basic = basicFromTo;
	}

	// Token: 0x04000016 RID: 22
	public readonly float Min;

	// Token: 0x04000017 RID: 23
	public readonly float Max;

	// Token: 0x04000018 RID: 24
	public readonly string Suffix;

	// Token: 0x04000019 RID: 25
	public readonly bool from0to100;

	// Token: 0x0400001A RID: 26
	public readonly bool editableValue;

	// Token: 0x0400001B RID: 27
	public readonly bool basic;

	// Token: 0x02000219 RID: 537
	public enum SuffixMode
	{
		// Token: 0x04000B5F RID: 2911
		From0to100,
		// Token: 0x04000B60 RID: 2912
		PercentageUnclamped,
		// Token: 0x04000B61 RID: 2913
		FromMinToMax,
		// Token: 0x04000B62 RID: 2914
		FromMinToMaxRounded
	}
}
