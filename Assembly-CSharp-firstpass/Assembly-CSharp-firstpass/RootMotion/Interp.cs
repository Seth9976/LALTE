using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200019A RID: 410
	public class Interp
	{
		// Token: 0x06000AEA RID: 2794 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		public static float Float(float t, InterpolationMode mode)
		{
			float num;
			switch (mode)
			{
			case InterpolationMode.None:
				num = Interp.None(t, 0f, 1f);
				break;
			case InterpolationMode.InOutCubic:
				num = Interp.InOutCubic(t, 0f, 1f);
				break;
			case InterpolationMode.InOutQuintic:
				num = Interp.InOutQuintic(t, 0f, 1f);
				break;
			case InterpolationMode.InOutSine:
				num = Interp.InOutSine(t, 0f, 1f);
				break;
			case InterpolationMode.InQuintic:
				num = Interp.InQuintic(t, 0f, 1f);
				break;
			case InterpolationMode.InQuartic:
				num = Interp.InQuartic(t, 0f, 1f);
				break;
			case InterpolationMode.InCubic:
				num = Interp.InCubic(t, 0f, 1f);
				break;
			case InterpolationMode.InQuadratic:
				num = Interp.InQuadratic(t, 0f, 1f);
				break;
			case InterpolationMode.InElastic:
				num = Interp.OutElastic(t, 0f, 1f);
				break;
			case InterpolationMode.InElasticSmall:
				num = Interp.InElasticSmall(t, 0f, 1f);
				break;
			case InterpolationMode.InElasticBig:
				num = Interp.InElasticBig(t, 0f, 1f);
				break;
			case InterpolationMode.InSine:
				num = Interp.InSine(t, 0f, 1f);
				break;
			case InterpolationMode.InBack:
				num = Interp.InBack(t, 0f, 1f);
				break;
			case InterpolationMode.OutQuintic:
				num = Interp.OutQuintic(t, 0f, 1f);
				break;
			case InterpolationMode.OutQuartic:
				num = Interp.OutQuartic(t, 0f, 1f);
				break;
			case InterpolationMode.OutCubic:
				num = Interp.OutCubic(t, 0f, 1f);
				break;
			case InterpolationMode.OutInCubic:
				num = Interp.OutInCubic(t, 0f, 1f);
				break;
			case InterpolationMode.OutInQuartic:
				num = Interp.OutInCubic(t, 0f, 1f);
				break;
			case InterpolationMode.OutElastic:
				num = Interp.OutElastic(t, 0f, 1f);
				break;
			case InterpolationMode.OutElasticSmall:
				num = Interp.OutElasticSmall(t, 0f, 1f);
				break;
			case InterpolationMode.OutElasticBig:
				num = Interp.OutElasticBig(t, 0f, 1f);
				break;
			case InterpolationMode.OutSine:
				num = Interp.OutSine(t, 0f, 1f);
				break;
			case InterpolationMode.OutBack:
				num = Interp.OutBack(t, 0f, 1f);
				break;
			case InterpolationMode.OutBackCubic:
				num = Interp.OutBackCubic(t, 0f, 1f);
				break;
			case InterpolationMode.OutBackQuartic:
				num = Interp.OutBackQuartic(t, 0f, 1f);
				break;
			case InterpolationMode.BackInCubic:
				num = Interp.BackInCubic(t, 0f, 1f);
				break;
			case InterpolationMode.BackInQuartic:
				num = Interp.BackInQuartic(t, 0f, 1f);
				break;
			default:
				num = 0f;
				break;
			}
			return num;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0000C798 File Offset: 0x0000A998
		public static Vector3 V3(Vector3 v1, Vector3 v2, float t, InterpolationMode mode)
		{
			float num = Interp.Float(t, mode);
			return (1f - num) * v1 + num * v2;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0000C7C6 File Offset: 0x0000A9C6
		public static float LerpValue(float value, float target, float increaseSpeed, float decreaseSpeed)
		{
			if (value == target)
			{
				return target;
			}
			if (value < target)
			{
				return Mathf.Clamp(value + Time.deltaTime * increaseSpeed, float.NegativeInfinity, target);
			}
			return Mathf.Clamp(value - Time.deltaTime * decreaseSpeed, target, float.PositiveInfinity);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0000C7FB File Offset: 0x0000A9FB
		private static float None(float t, float b, float c)
		{
			return b + c * t;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0000C804 File Offset: 0x0000AA04
		private static float InOutCubic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (-2f * num2 + 3f * num);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0000C82C File Offset: 0x0000AA2C
		private static float InOutQuintic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (6f * num2 * num + -15f * num * num + 10f * num2);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0000C860 File Offset: 0x0000AA60
		private static float InQuintic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (num2 * num);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0000C87C File Offset: 0x0000AA7C
		private static float InQuartic(float t, float b, float c)
		{
			float num = t * t;
			return b + c * (num * num);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0000C894 File Offset: 0x0000AA94
		private static float InCubic(float t, float b, float c)
		{
			float num = t * t * t;
			return b + c * num;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0000C8AC File Offset: 0x0000AAAC
		private static float InQuadratic(float t, float b, float c)
		{
			float num = t * t;
			return b + c * num;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		private static float OutQuintic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (num2 * num + -5f * num * num + 10f * num2 + -10f * num + 5f * t);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0000C904 File Offset: 0x0000AB04
		private static float OutQuartic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (-1f * num * num + 4f * num2 + -6f * num + 4f * t);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0000C940 File Offset: 0x0000AB40
		private static float OutCubic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (num2 + -3f * num + 3f * t);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0000C96C File Offset: 0x0000AB6C
		private static float OutInCubic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (4f * num2 + -6f * num + 3f * t);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0000C99C File Offset: 0x0000AB9C
		private static float OutInQuartic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (6f * num2 + -9f * num + 4f * t);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0000C9CC File Offset: 0x0000ABCC
		private static float BackInCubic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (4f * num2 + -3f * num);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		private static float BackInQuartic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (2f * num * num + 2f * num2 + -3f * num);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0000CA28 File Offset: 0x0000AC28
		private static float OutBackCubic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (4f * num2 + -9f * num + 6f * t);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0000CA58 File Offset: 0x0000AC58
		private static float OutBackQuartic(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (-2f * num * num + 10f * num2 + -15f * num + 8f * t);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0000CA94 File Offset: 0x0000AC94
		private static float OutElasticSmall(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (33f * num2 * num + -106f * num * num + 126f * num2 + -67f * num + 15f * t);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		private static float OutElasticBig(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (56f * num2 * num + -175f * num * num + 200f * num2 + -100f * num + 20f * t);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0000CB1C File Offset: 0x0000AD1C
		private static float InElasticSmall(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (33f * num2 * num + -59f * num * num + 32f * num2 + -5f * num);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0000CB58 File Offset: 0x0000AD58
		private static float InElasticBig(float t, float b, float c)
		{
			float num = t * t;
			float num2 = num * t;
			return b + c * (56f * num2 * num + -105f * num * num + 60f * num2 + -10f * num);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0000CB94 File Offset: 0x0000AD94
		private static float InSine(float t, float b, float c)
		{
			c -= b;
			return -c * Mathf.Cos(t / 1f * 1.5707964f) + c + b;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		private static float OutSine(float t, float b, float c)
		{
			c -= b;
			return c * Mathf.Sin(t / 1f * 1.5707964f) + b;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0000CBD1 File Offset: 0x0000ADD1
		private static float InOutSine(float t, float b, float c)
		{
			c -= b;
			return -c / 2f * (Mathf.Cos(3.1415927f * t / 1f) - 1f) + b;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		private static float InElastic(float t, float b, float c)
		{
			c -= b;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			if (t == 0f)
			{
				return b;
			}
			if ((t /= num) == 1f)
			{
				return b + c;
			}
			float num4;
			if (num3 == 0f || num3 < Mathf.Abs(c))
			{
				num3 = c;
				num4 = num2 / 4f;
			}
			else
			{
				num4 = num2 / 6.2831855f * Mathf.Asin(c / num3);
			}
			return -(num3 * Mathf.Pow(2f, 10f * (t -= 1f)) * Mathf.Sin((t * num - num4) * 6.2831855f / num2)) + b;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
		private static float OutElastic(float t, float b, float c)
		{
			c -= b;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			if (t == 0f)
			{
				return b;
			}
			if ((t /= num) == 1f)
			{
				return b + c;
			}
			float num4;
			if (num3 == 0f || num3 < Mathf.Abs(c))
			{
				num3 = c;
				num4 = num2 / 4f;
			}
			else
			{
				num4 = num2 / 6.2831855f * Mathf.Asin(c / num3);
			}
			return num3 * Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * num - num4) * 6.2831855f / num2) + c + b;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0000CD44 File Offset: 0x0000AF44
		private static float InBack(float t, float b, float c)
		{
			c -= b;
			t /= 1f;
			float num = 1.70158f;
			return c * t * t * ((num + 1f) * t - num) + b;
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0000CD78 File Offset: 0x0000AF78
		private static float OutBack(float t, float b, float c)
		{
			float num = 1.70158f;
			c -= b;
			t = t / 1f - 1f;
			return c * (t * t * ((num + 1f) * t + num) + 1f) + b;
		}
	}
}
