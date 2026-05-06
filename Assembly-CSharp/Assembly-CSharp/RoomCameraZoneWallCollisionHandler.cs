using System;
using UnityEngine;

// Token: 0x02000009 RID: 9
public class RoomCameraZoneWallCollisionHandler : MonoBehaviour
{
	// Token: 0x0600002E RID: 46 RVA: 0x00002C6C File Offset: 0x00000E6C
	private bool SphereCastWalls(Vector3 vPosition, Vector3 vDirection, out RaycastHit hit)
	{
		hit = default(RaycastHit);
		float num = float.MaxValue;
		int num2 = Physics.SphereCastNonAlloc(new Ray(vPosition, vDirection), this.sphereCastRadius, RoomCameraZoneWallCollisionHandler.l_hCache, this.sphereCastDistance, 1 << LayerMask.NameToLayer("Wall"), QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num2; i++)
		{
			RaycastHit raycastHit = RoomCameraZoneWallCollisionHandler.l_hCache[i];
			if (raycastHit.distance < num)
			{
				num = raycastHit.distance;
				hit = raycastHit;
			}
		}
		return num2 > 0;
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00002CEC File Offset: 0x00000EEC
	public void HandleCameraZoneWallCollision(Vector3 vLoreleiPlayPos, ref Vector3 vCameraPosWorld, ref Quaternion qCameraRotWorld, float fDeltaTime, bool bSnap)
	{
		Vector3 vector = vLoreleiPlayPos + Vector3.up * this.loreleiOffsetY;
		Vector3 vector2 = vCameraPosWorld - vector;
		float num = 0f;
		float num2 = 0f;
		RaycastHit raycastHit;
		if (this.SphereCastWalls(vector, vector2.normalized, out raycastHit))
		{
			float num3 = Mathf.InverseLerp(this.adjustRange.y, this.adjustRange.x, raycastHit.distance);
			float num4 = this.adjustmentCurve.Evaluate(num3);
			num = num4 * this.maxAngleAdjust;
			num2 = num4 * this.maxPositionAdjust;
		}
		float num5 = fDeltaTime * this.adjustLerp;
		if (bSnap || this.adjustLerp <= 0f)
		{
			num5 = 1f;
		}
		this.m_fAngleAdjustment = Mathf.Lerp(this.m_fAngleAdjustment, num, num5);
		this.m_fPositionAdjustment = Mathf.Lerp(this.m_fPositionAdjustment, num2, num5);
		Quaternion quaternion = Quaternion.AngleAxis(this.m_fAngleAdjustment, Vector3.right);
		qCameraRotWorld *= quaternion;
		Vector3 vector3 = Vector3.Cross(Vector3.up, qCameraRotWorld * Vector3.forward);
		vector2 = Quaternion.AngleAxis(this.m_fAngleAdjustment, vector3) * vector2;
		if (this.m_fPositionAdjustment > 0f)
		{
			float magnitude = vector2.magnitude;
			vector2.Normalize();
			vector2 *= Mathf.Max(0f, magnitude - this.m_fPositionAdjustment);
		}
		vCameraPosWorld = vector + vector2;
	}

	// Token: 0x04000038 RID: 56
	public float loreleiOffsetY = 0.7f;

	// Token: 0x04000039 RID: 57
	public float sphereCastRadius = 0.2f;

	// Token: 0x0400003A RID: 58
	public float sphereCastDistance = 1.5f;

	// Token: 0x0400003B RID: 59
	public float maxAngleAdjust = 35f;

	// Token: 0x0400003C RID: 60
	public float maxPositionAdjust = 0.15f;

	// Token: 0x0400003D RID: 61
	public Vector2 adjustRange = new Vector2(0.1f, 0.25f);

	// Token: 0x0400003E RID: 62
	public float adjustLerp = 8f;

	// Token: 0x0400003F RID: 63
	public AnimationCurve adjustmentCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0.1353041f, 0.1353041f, 0f, 0.8988763f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000040 RID: 64
	private float m_fAngleAdjustment;

	// Token: 0x04000041 RID: 65
	private float m_fPositionAdjustment;

	// Token: 0x04000042 RID: 66
	private static RaycastHit[] l_hCache = new RaycastHit[32];
}
