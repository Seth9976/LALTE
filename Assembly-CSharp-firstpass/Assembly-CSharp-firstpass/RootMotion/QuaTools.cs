using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200019D RID: 413
	public static class QuaTools
	{
		// Token: 0x06000B17 RID: 2839 RVA: 0x0000CFA6 File Offset: 0x0000B1A6
		public static Quaternion Lerp(Quaternion fromRotation, Quaternion toRotation, float weight)
		{
			if (weight <= 0f)
			{
				return fromRotation;
			}
			if (weight >= 1f)
			{
				return toRotation;
			}
			return Quaternion.Lerp(fromRotation, toRotation, weight);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		public static Quaternion Slerp(Quaternion fromRotation, Quaternion toRotation, float weight)
		{
			if (weight <= 0f)
			{
				return fromRotation;
			}
			if (weight >= 1f)
			{
				return toRotation;
			}
			return Quaternion.Slerp(fromRotation, toRotation, weight);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0000CFE2 File Offset: 0x0000B1E2
		public static Quaternion LinearBlend(Quaternion q, float weight)
		{
			if (weight <= 0f)
			{
				return Quaternion.identity;
			}
			if (weight >= 1f)
			{
				return q;
			}
			return Quaternion.Lerp(Quaternion.identity, q, weight);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0000D008 File Offset: 0x0000B208
		public static Quaternion SphericalBlend(Quaternion q, float weight)
		{
			if (weight <= 0f)
			{
				return Quaternion.identity;
			}
			if (weight >= 1f)
			{
				return q;
			}
			return Quaternion.Slerp(Quaternion.identity, q, weight);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0000D030 File Offset: 0x0000B230
		public static Quaternion FromToAroundAxis(Vector3 fromDirection, Vector3 toDirection, Vector3 axis)
		{
			Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection);
			float num = 0f;
			Vector3 zero = Vector3.zero;
			quaternion.ToAngleAxis(out num, out zero);
			if (Vector3.Dot(zero, axis) < 0f)
			{
				num = -num;
			}
			return Quaternion.AngleAxis(num, axis);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0000D074 File Offset: 0x0000B274
		public static Quaternion RotationToLocalSpace(Quaternion space, Quaternion rotation)
		{
			return Quaternion.Inverse(Quaternion.Inverse(space) * rotation);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0000D087 File Offset: 0x0000B287
		public static Quaternion FromToRotation(Quaternion from, Quaternion to)
		{
			if (to == from)
			{
				return Quaternion.identity;
			}
			return to * Quaternion.Inverse(from);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0000D0A4 File Offset: 0x0000B2A4
		public static Vector3 GetAxis(Vector3 v)
		{
			Vector3 vector = Vector3.right;
			bool flag = false;
			float num = Vector3.Dot(v, Vector3.right);
			float num2 = Mathf.Abs(num);
			if (num < 0f)
			{
				flag = true;
			}
			float num3 = Vector3.Dot(v, Vector3.up);
			float num4 = Mathf.Abs(num3);
			if (num4 > num2)
			{
				num2 = num4;
				vector = Vector3.up;
				flag = num3 < 0f;
			}
			float num5 = Vector3.Dot(v, Vector3.forward);
			num4 = Mathf.Abs(num5);
			if (num4 > num2)
			{
				vector = Vector3.forward;
				flag = num5 < 0f;
			}
			if (flag)
			{
				vector = -vector;
			}
			return vector;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0000D138 File Offset: 0x0000B338
		public static Quaternion ClampRotation(Quaternion rotation, float clampWeight, int clampSmoothing)
		{
			if (clampWeight >= 1f)
			{
				return Quaternion.identity;
			}
			if (clampWeight <= 0f)
			{
				return rotation;
			}
			float num = Quaternion.Angle(Quaternion.identity, rotation);
			float num2 = 1f - num / 180f;
			float num3 = Mathf.Clamp(1f - (clampWeight - num2) / (1f - num2), 0f, 1f);
			float num4 = Mathf.Clamp(num2 / clampWeight, 0f, 1f);
			for (int i = 0; i < clampSmoothing; i++)
			{
				num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
			}
			return Quaternion.Slerp(Quaternion.identity, rotation, num4 * num3);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		public static float ClampAngle(float angle, float clampWeight, int clampSmoothing)
		{
			if (clampWeight >= 1f)
			{
				return 0f;
			}
			if (clampWeight <= 0f)
			{
				return angle;
			}
			float num = 1f - Mathf.Abs(angle) / 180f;
			float num2 = Mathf.Clamp(1f - (clampWeight - num) / (1f - num), 0f, 1f);
			float num3 = Mathf.Clamp(num / clampWeight, 0f, 1f);
			for (int i = 0; i < clampSmoothing; i++)
			{
				num3 = Mathf.Sin(num3 * 3.1415927f * 0.5f);
			}
			return Mathf.Lerp(0f, angle, num3 * num2);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0000D278 File Offset: 0x0000B478
		public static Quaternion MatchRotation(Quaternion targetRotation, Vector3 targetforwardAxis, Vector3 targetUpAxis, Vector3 forwardAxis, Vector3 upAxis)
		{
			Quaternion quaternion = Quaternion.LookRotation(forwardAxis, upAxis);
			Quaternion quaternion2 = Quaternion.LookRotation(targetforwardAxis, targetUpAxis);
			return targetRotation * quaternion2 * Quaternion.Inverse(quaternion);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
		public static Vector3 ToBiPolar(Vector3 euler)
		{
			return new Vector3(QuaTools.ToBiPolar(euler.x), QuaTools.ToBiPolar(euler.y), QuaTools.ToBiPolar(euler.z));
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0000D2D0 File Offset: 0x0000B4D0
		public static float ToBiPolar(float angle)
		{
			angle %= 360f;
			if (angle >= 180f)
			{
				return angle - 360f;
			}
			if (angle <= -180f)
			{
				return angle + 360f;
			}
			return angle;
		}
	}
}
