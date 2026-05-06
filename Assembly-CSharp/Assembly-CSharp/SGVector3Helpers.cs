using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020000B1 RID: 177
public static class SGVector3Helpers
{
	// Token: 0x060007BF RID: 1983 RVA: 0x0002FADC File Offset: 0x0002DCDC
	public static Vector3 GetAxisAlignedXZDirection(Vector3 vXZDirection)
	{
		Vector3 vector = vXZDirection;
		float maxValue = float.MaxValue;
		SGVector3Helpers.SnapToClosestDirection(vXZDirection, Vector3.forward, ref maxValue, ref vector);
		SGVector3Helpers.SnapToClosestDirection(vXZDirection, Vector3.back, ref maxValue, ref vector);
		SGVector3Helpers.SnapToClosestDirection(vXZDirection, Vector3.left, ref maxValue, ref vector);
		SGVector3Helpers.SnapToClosestDirection(vXZDirection, Vector3.right, ref maxValue, ref vector);
		return vector;
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x0002FB30 File Offset: 0x0002DD30
	private static void SnapToClosestDirection(Vector3 vRawDirection, Vector3 vPotentialDirection, ref float fClosestAngle, ref Vector3 vDirectionOut)
	{
		float num = Vector3.Angle(vRawDirection, vPotentialDirection);
		if (num < fClosestAngle)
		{
			fClosestAngle = num;
			vDirectionOut = vPotentialDirection;
		}
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0002FB54 File Offset: 0x0002DD54
	public static Vector3 GetXZDirection(Vector3 vFrom, Vector3 vTo)
	{
		Vector3 vector = vTo - vFrom;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0002FB7C File Offset: 0x0002DD7C
	public static Vector3 GetXZDirection(Vector3 vFrom, Vector3 vTo, out float fXZDistanceOut)
	{
		Vector3 vector = vTo - vFrom;
		vector.y = 0f;
		fXZDistanceOut = vector.magnitude;
		return vector.normalized;
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
	public static Vector3 LerpWithMaxDelta(Vector3 vFrom, Vector3 vTo, float fLerpValue, float fMaxDelta)
	{
		Vector3 vector = Vector3.Lerp(vFrom, vTo, fLerpValue);
		if (fMaxDelta > 0f)
		{
			float magnitude = (vector - vFrom).magnitude;
			if (magnitude > fMaxDelta)
			{
				fLerpValue *= fMaxDelta / magnitude;
				vector = Vector3.Lerp(vFrom, vTo, fLerpValue);
			}
		}
		return vector;
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x0002FBF4 File Offset: 0x0002DDF4
	public static Vector3 LerpWithMaxDelta(Vector3 vFrom, Vector3 vTo, float fLerpValue, float fMaxDelta, out float fUsedLerpValue)
	{
		Vector3 vector = Vector3.Lerp(vFrom, vTo, fLerpValue);
		if (fMaxDelta > 0f)
		{
			float magnitude = (vector - vFrom).magnitude;
			if (magnitude > fMaxDelta)
			{
				fLerpValue *= fMaxDelta / magnitude;
				vector = Vector3.Lerp(vFrom, vTo, fLerpValue);
			}
		}
		fUsedLerpValue = fLerpValue;
		return vector;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x0002FC3C File Offset: 0x0002DE3C
	public static Vector3 SlerpWithMaxAngle(Vector3 vRevolvePoint, Vector3 vFrom, Vector3 vTo, float fLerpValue, float fMaxDeltaAngle)
	{
		Vector3 vector = vRevolvePoint + Vector3.Slerp(vFrom - vRevolvePoint, vTo - vRevolvePoint, fLerpValue);
		if (fMaxDeltaAngle > 0f)
		{
			Vector3 vector2 = vFrom - vRevolvePoint;
			Vector3 vector3 = vector - vRevolvePoint;
			float num = Vector3.Angle(vector2, vector3);
			if (num > fMaxDeltaAngle)
			{
				Vector3 vector4 = vTo - vRevolvePoint;
				fLerpValue *= fMaxDeltaAngle / num;
				vector = vRevolvePoint + Vector3.Slerp(vector2, vector4, fLerpValue);
			}
		}
		return vector;
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0002FCAC File Offset: 0x0002DEAC
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void LerpInPlace(ref Vector3 vFrom, Vector3 vTo, float fLerp)
	{
		fLerp = Mathf.Clamp01(fLerp);
		vFrom.x += (vTo.x - vFrom.x) * fLerp;
		vFrom.y += (vTo.y - vFrom.y) * fLerp;
		vFrom.z += (vTo.z - vFrom.z) * fLerp;
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x0002FD0C File Offset: 0x0002DF0C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void LerpInPlaceUnclamped(ref Vector3 vFrom, Vector3 vTo, float fLerp)
	{
		vFrom.x += (vTo.x - vFrom.x) * fLerp;
		vFrom.y += (vTo.y - vFrom.y) * fLerp;
		vFrom.z += (vTo.z - vFrom.z) * fLerp;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x0002FD64 File Offset: 0x0002DF64
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 Lerp3(Vector3 vFrom, Vector3 vTo, Vector3 vLerpValues)
	{
		vFrom.x += (vTo.x - vFrom.x) * Mathf.Clamp01(vLerpValues.x);
		vFrom.y += (vTo.y - vFrom.y) * Mathf.Clamp01(vLerpValues.y);
		vFrom.z += (vTo.z - vFrom.z) * Mathf.Clamp01(vLerpValues.z);
		return vFrom;
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x0002FDE0 File Offset: 0x0002DFE0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 Lerp3Unclamped(Vector3 vFrom, Vector3 vTo, Vector3 vLerpValues)
	{
		vFrom.x += (vTo.x - vFrom.x) * vLerpValues.x;
		vFrom.y += (vTo.y - vFrom.y) * vLerpValues.y;
		vFrom.z += (vTo.z - vFrom.z) * vLerpValues.z;
		return vFrom;
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0002FE4C File Offset: 0x0002E04C
	public static Vector3 LerpAngle(Vector3 vFrom, Vector3 vTo, float fLerp)
	{
		vFrom.x = Mathf.LerpAngle(vFrom.x, vTo.x, fLerp);
		vFrom.y = Mathf.LerpAngle(vFrom.y, vTo.y, fLerp);
		vFrom.z = Mathf.LerpAngle(vFrom.z, vTo.z, fLerp);
		return vFrom;
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x0002FEA8 File Offset: 0x0002E0A8
	public static Vector3 LerpAngle3(Vector3 vFrom, Vector3 vTo, Vector3 vLerpValues)
	{
		vFrom.x = Mathf.LerpAngle(vFrom.x, vTo.x, vLerpValues.x);
		vFrom.y = Mathf.LerpAngle(vFrom.y, vTo.y, vLerpValues.y);
		vFrom.z = Mathf.LerpAngle(vFrom.z, vTo.z, vLerpValues.z);
		return vFrom;
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0002FF10 File Offset: 0x0002E110
	public static Vector3 SlerpAroundPointWithLinearY(Vector3 vFrom, Vector3 vTo, Vector3 vPoint, float fLerpValue)
	{
		float num = Mathf.Lerp(vFrom.y, vTo.y, fLerpValue);
		vFrom.y = (vTo.y = (vPoint.y = 0f));
		Vector3 vector = vPoint + Vector3.Slerp(vFrom - vPoint, vTo - vPoint, fLerpValue);
		vector.y = num;
		return vector;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x0002FF74 File Offset: 0x0002E174
	public static Vector3 RotateAround(Vector3 vWorldPos, Vector3 vRotateAroundPoint, Vector3 vRotateAroundAxis, float fAngle)
	{
		Quaternion quaternion = Quaternion.AngleAxis(fAngle, vRotateAroundAxis);
		Vector3 vector = vWorldPos - vRotateAroundPoint;
		vector = quaternion * vector;
		return vRotateAroundPoint + vector;
	}
}
