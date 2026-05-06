using System;
using UnityEngine;

// Token: 0x020000AE RID: 174
public static class SGIKHelpers
{
	// Token: 0x060007B4 RID: 1972 RVA: 0x0002F7E0 File Offset: 0x0002D9E0
	public static bool SanitizeTargetPosition(Transform hTransform, Vector3 vLookFromPoint, Vector3 vLookAtPoint, float fXZDistanceThreshold, float fMinAngleX, float fMaxAngleX, float fAngleSpanY, out Vector3 vLookAtPointOut, out float fAngleXOut)
	{
		vLookAtPointOut = vLookAtPoint;
		fAngleXOut = 0f;
		Vector3 vector = vLookAtPoint - vLookFromPoint;
		Vector3 vector2 = vector;
		vector2.y = 0f;
		if (vector2.magnitude > fXZDistanceThreshold)
		{
			vector2.Normalize();
			Vector3 vector3 = Vector3.Cross(vector2, Vector3.up);
			float num = Vector3.SignedAngle(vector2, vector.normalized, vector3);
			float num2 = Mathf.Clamp(num, fMinAngleX, fMaxAngleX) - num;
			vLookAtPointOut = vLookFromPoint + Quaternion.AngleAxis(num2, vector3) * vector;
			vector = vLookAtPointOut - vLookFromPoint;
			vector2 = vector;
			vector2.y = 0f;
			float num3 = Vector3.SignedAngle(hTransform.forward, vector2.normalized, Vector3.up);
			float num4 = Mathf.Clamp(num3, -fAngleSpanY, fAngleSpanY) - num3;
			vLookAtPointOut = vLookFromPoint + Quaternion.AngleAxis(num4, Vector3.up) * vector;
			fAngleXOut = num + num2;
			return true;
		}
		return false;
	}
}
