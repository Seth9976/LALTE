using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000203 RID: 515
	public static class FLogicMethods
	{
		// Token: 0x06000F5C RID: 3932 RVA: 0x00028BBA File Offset: 0x00026DBA
		public static float Lerp(this float from, float to, float value)
		{
			if (to != from)
			{
				return Mathf.Clamp((value - from) / (to - from), -1f, 1f);
			}
			return 0f;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00028BDC File Offset: 0x00026DDC
		public static float InverseLerp(float from, float to, float value)
		{
			if (to != from)
			{
				return Mathf.Clamp((value - from) / (to - from), -1f, 1f);
			}
			return 0f;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00028BFE File Offset: 0x00026DFE
		public static float InverseLerpUnclamped(float xx, float yy, float value)
		{
			if (yy - xx == 0f)
			{
				return 0f;
			}
			return (value - xx) / (yy - xx);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00028C18 File Offset: 0x00026E18
		public static float FLerp(float a, float b, float t, float factor = 0.01f)
		{
			float num = b;
			if (num > a)
			{
				b += factor;
			}
			else
			{
				b -= factor;
			}
			float num2 = Mathf.LerpUnclamped(a, b, t);
			if (num > a)
			{
				if (num2 >= num)
				{
					return num;
				}
			}
			else if (num2 <= num)
			{
				return num;
			}
			return num2;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00028C54 File Offset: 0x00026E54
		public static int IntLerp(int a, int b, float t)
		{
			int num = 0;
			FLogicMethods.IntLerp(ref num, a, b, t);
			return num;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00028C6E File Offset: 0x00026E6E
		public static void IntLerp(ref int source, int a, int b, float t)
		{
			source = Mathf.RoundToInt((float)a * (1f - t)) + Mathf.RoundToInt((float)b * t);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00028C8B File Offset: 0x00026E8B
		public static void IntLerp(ref int source, int b, float t)
		{
			FLogicMethods.IntLerp(ref source, source, b, t);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00028C97 File Offset: 0x00026E97
		public static float FAbs(this float value)
		{
			if (value < 0f)
			{
				value = -value;
			}
			return value;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00028CA6 File Offset: 0x00026EA6
		public static float HyperCurve(this float value)
		{
			return -(1f / (3.2f * value - 4f)) - 0.25f;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00028CC2 File Offset: 0x00026EC2
		public static float TopDownDistanceManhattan(this Vector3 a, Vector3 b)
		{
			return 0f + (a.x - b.x).FAbs() + (a.z - b.z).FAbs();
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00028CEF File Offset: 0x00026EEF
		public static float TopDownDistance(this Vector3 a, Vector3 b)
		{
			a.y = a.z;
			b.y = b.z;
			return Vector2.Distance(a, b);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00028D1C File Offset: 0x00026F1C
		public static float DistanceManhattan(this Vector3 a, Vector3 b)
		{
			return 0f + (a.x - b.x).FAbs() + (a.y - b.y).FAbs() + (a.z - b.z).FAbs();
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00028D5C File Offset: 0x00026F5C
		public static float WrapAngle(float angle)
		{
			angle %= 360f;
			if (angle > 180f)
			{
				return angle - 360f;
			}
			return angle;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00028D78 File Offset: 0x00026F78
		public static Vector3 WrapVector(Vector3 angles)
		{
			return new Vector3(FLogicMethods.WrapAngle(angles.x), FLogicMethods.WrapAngle(angles.y), FLogicMethods.WrapAngle(angles.z));
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00028DA0 File Offset: 0x00026FA0
		public static float UnwrapAngle(float angle)
		{
			if (angle >= 0f)
			{
				return angle;
			}
			angle = -angle % 360f;
			return 360f - angle;
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00028DBD File Offset: 0x00026FBD
		public static Vector3 UnwrapVector(Vector3 angles)
		{
			return new Vector3(FLogicMethods.UnwrapAngle(angles.x), FLogicMethods.UnwrapAngle(angles.y), FLogicMethods.UnwrapAngle(angles.z));
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00028DE8 File Offset: 0x00026FE8
		public static bool IsAlmostEqual(float val, float to, int afterComma = 2, float addRange = 0f)
		{
			float num = 1f / Mathf.Pow(10f, (float)afterComma) + addRange;
			return (val > to - num && val < to + num) || val == to;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00028E1D File Offset: 0x0002701D
		public static Quaternion TopDownAngle(Vector3 from, Vector3 to)
		{
			from.y = 0f;
			to.y = 0f;
			return Quaternion.LookRotation(to - from);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00028E44 File Offset: 0x00027044
		public static Quaternion TopDownAnglePosition2D(Vector2 from, Vector2 to, float offset = 0f)
		{
			Vector2 vector = to - from;
			return Quaternion.AngleAxis(Mathf.Atan2(vector.y, vector.x) * 57.29578f + offset, Vector3.forward);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00028E7C File Offset: 0x0002707C
		public static bool ContainsIndex<T>(this List<T> list, int i, bool falseIfNull = true) where T : class
		{
			return list != null && i >= 0 && i < list.Count && (!falseIfNull || list[i] != null);
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00028EA8 File Offset: 0x000270A8
		public static bool ContainsIndex<T>(this T[] list, int i, bool falseIfNull) where T : class
		{
			return list != null && i >= 0 && i < list.Length && (!falseIfNull || list[i] != null);
		}
	}
}
