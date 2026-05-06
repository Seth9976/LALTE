using System;
using UnityEngine;

// Token: 0x020000B0 RID: 176
public static class SGVector2Helpers
{
	// Token: 0x060007BC RID: 1980 RVA: 0x0002FA0C File Offset: 0x0002DC0C
	public static Vector2 Rotate(Vector2 vVector, float fAngle)
	{
		float num = 0.017453292f * fAngle;
		float num2 = Mathf.Sin(num);
		float num3 = Mathf.Cos(num);
		Vector2 vector;
		vector.x = vVector.x * num3 - vVector.y * num2;
		vector.y = vVector.x * num2 + vVector.y * num3;
		return vector;
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x0002FA5E File Offset: 0x0002DC5E
	public static Vector2 Lerp2(Vector2 vFrom, Vector2 vTo, Vector2 vLerpValues)
	{
		vFrom.x = Mathf.Lerp(vFrom.x, vTo.x, vLerpValues.x);
		vFrom.y = Mathf.Lerp(vFrom.y, vTo.y, vLerpValues.y);
		return vFrom;
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x0002FA9D File Offset: 0x0002DC9D
	public static Vector2 LerpAngle2(Vector2 vFrom, Vector2 vTo, Vector2 vLerpValues)
	{
		vFrom.x = Mathf.LerpAngle(vFrom.x, vTo.x, vLerpValues.x);
		vFrom.y = Mathf.LerpAngle(vFrom.y, vTo.y, vLerpValues.y);
		return vFrom;
	}
}
