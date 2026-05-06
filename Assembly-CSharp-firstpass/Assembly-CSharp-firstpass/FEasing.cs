using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
public static class FEasing
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public static float EaseInCubic(float start, float end, float value, float ignore = 1f)
	{
		end -= start;
		return end * value * value * value + start;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
	public static float EaseOutCubic(float start, float end, float value, float ignore = 1f)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
	public static float EaseInOutCubic(float start, float end, float value, float ignore = 1f)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value + start;
		}
		value -= 2f;
		return end * 0.5f * (value * value * value + 2f) + start;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000020D4 File Offset: 0x000002D4
	public static float EaseOutElastic(float start, float end, float value, float rangeMul = 1f)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f * rangeMul;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 * 0.25f * rangeMul;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return num3 * Mathf.Pow(2f, -10f * value * rangeMul) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) + end + start;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002174 File Offset: 0x00000374
	public static float EaseInElastic(float start, float end, float value, float rangeMul = 1f)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f * rangeMul;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f * rangeMul;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return -(num3 * Mathf.Pow(2f, 10f * rangeMul * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0000221C File Offset: 0x0000041C
	public static float EaseInOutElastic(float start, float end, float value, float rangeMul = 1f)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f * rangeMul;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num * 0.5f) == 2f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f * rangeMul;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		if (value < 1f)
		{
			return -0.5f * (num3 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
		}
		return num3 * Mathf.Pow(2f, -10f * rangeMul * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) * 0.5f + end + start;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002310 File Offset: 0x00000510
	public static float EaseInExpo(float start, float end, float value, float ignore = 1f)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value - 1f)) + start;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002332 File Offset: 0x00000532
	public static float EaseOutExpo(float start, float end, float value, float ignore = 1f)
	{
		end -= start;
		return end * (-Mathf.Pow(2f, -10f * value) + 1f) + start;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002358 File Offset: 0x00000558
	public static float EaseInOutExpo(float start, float end, float value, float ignore = 1f)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value -= 1f;
		return end * 0.5f * (-Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000023C8 File Offset: 0x000005C8
	public static float Linear(float start, float end, float value, float ignore = 1f)
	{
		return Mathf.Lerp(start, end, value);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x000023D4 File Offset: 0x000005D4
	public static FEasing.Function GetEasingFunction(FEasing.EFease easingFunction)
	{
		if (easingFunction == FEasing.EFease.EaseInCubic)
		{
			return new FEasing.Function(FEasing.EaseInCubic);
		}
		if (easingFunction == FEasing.EFease.EaseOutCubic)
		{
			return new FEasing.Function(FEasing.EaseOutCubic);
		}
		if (easingFunction == FEasing.EFease.EaseInOutCubic)
		{
			return new FEasing.Function(FEasing.EaseInOutCubic);
		}
		if (easingFunction == FEasing.EFease.EaseInElastic)
		{
			return new FEasing.Function(FEasing.EaseInElastic);
		}
		if (easingFunction == FEasing.EFease.EaseOutElastic)
		{
			return new FEasing.Function(FEasing.EaseOutElastic);
		}
		if (easingFunction == FEasing.EFease.EaseInOutElastic)
		{
			return new FEasing.Function(FEasing.EaseInOutElastic);
		}
		if (easingFunction == FEasing.EFease.EaseInExpo)
		{
			return new FEasing.Function(FEasing.EaseInExpo);
		}
		if (easingFunction == FEasing.EFease.EaseOutExpo)
		{
			return new FEasing.Function(FEasing.EaseOutExpo);
		}
		if (easingFunction == FEasing.EFease.EaseInOutExpo)
		{
			return new FEasing.Function(FEasing.EaseInOutExpo);
		}
		if (easingFunction == FEasing.EFease.Linear)
		{
			return new FEasing.Function(FEasing.Linear);
		}
		return null;
	}

	// Token: 0x02000217 RID: 535
	public enum EFease
	{
		// Token: 0x04000B54 RID: 2900
		EaseInCubic,
		// Token: 0x04000B55 RID: 2901
		EaseOutCubic,
		// Token: 0x04000B56 RID: 2902
		EaseInOutCubic,
		// Token: 0x04000B57 RID: 2903
		EaseInOutElastic,
		// Token: 0x04000B58 RID: 2904
		EaseInElastic,
		// Token: 0x04000B59 RID: 2905
		EaseOutElastic,
		// Token: 0x04000B5A RID: 2906
		EaseInExpo,
		// Token: 0x04000B5B RID: 2907
		EaseOutExpo,
		// Token: 0x04000B5C RID: 2908
		EaseInOutExpo,
		// Token: 0x04000B5D RID: 2909
		Linear
	}

	// Token: 0x02000218 RID: 536
	// (Invoke) Token: 0x06001063 RID: 4195
	public delegate float Function(float s, float e, float v, float extraParameter = 1f);
}
