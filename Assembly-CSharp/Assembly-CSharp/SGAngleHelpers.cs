using System;
using UnityEngine;

// Token: 0x020000AF RID: 175
public static class SGAngleHelpers
{
	// Token: 0x060007B5 RID: 1973 RVA: 0x0002F8DC File Offset: 0x0002DADC
	public static float GetLookAngleY(Vector3 vLookFromPoint, Vector3 vLookAtPoint)
	{
		Vector3 vector = vLookAtPoint - vLookFromPoint;
		Vector2 vector2 = new Vector2(vector.x, vector.z);
		return Vector2.SignedAngle(SGAngleHelpers.l_vDefaultDirection2D, vector2);
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0002F910 File Offset: 0x0002DB10
	public static float GetLookAngleX(Vector3 vLookFromPoint, Vector3 vLookAtPoint)
	{
		Vector3 vector = vLookAtPoint - vLookFromPoint;
		Vector3 vector2 = vector;
		vector2.y = 0f;
		vector.Normalize();
		vector2.Normalize();
		Vector3 vector3 = Vector3.Cross(vector2, Vector3.up);
		return Vector3.SignedAngle(vector2, vector, vector3);
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x0002F955 File Offset: 0x0002DB55
	public static float CleanupRelativeEulerAngle(float fAngle)
	{
		while (fAngle > 180f)
		{
			fAngle -= 360f;
		}
		while (fAngle < -180f)
		{
			fAngle += 360f;
		}
		return fAngle;
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x0002F97E File Offset: 0x0002DB7E
	public static void CleanupRelativeEulerAngle(ref float fAngle)
	{
		while (fAngle > 180f)
		{
			fAngle -= 360f;
		}
		while (fAngle < -180f)
		{
			fAngle += 360f;
		}
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0002F9AA File Offset: 0x0002DBAA
	public static Vector3 CleanupRelativeEulerAngle(Vector3 vAngle)
	{
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vAngle.x);
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vAngle.y);
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vAngle.z);
		return vAngle;
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x0002F9D1 File Offset: 0x0002DBD1
	public static void CleanupRelativeEulerAngle(ref Vector3 vAngle)
	{
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vAngle.x);
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vAngle.y);
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vAngle.z);
	}

	// Token: 0x04000869 RID: 2153
	private static readonly Vector2 l_vDefaultDirection2D = new Vector2(0f, 1f);
}
