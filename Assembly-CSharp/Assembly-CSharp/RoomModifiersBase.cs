using System;
using UnityEngine;

// Token: 0x02000157 RID: 343
public abstract class RoomModifiersBase : MonoBehaviour
{
	// Token: 0x06001089 RID: 4233 RVA: 0x00087F00 File Offset: 0x00086100
	public float GetBlendAmountRaw(Vector3 vWorldPos)
	{
		if (!base.isActiveAndEnabled)
		{
			return 0f;
		}
		Vector3 vector = base.transform.InverseTransformPoint(vWorldPos);
		float num = 0f;
		switch (this.volumeType)
		{
		case RoomModifiersBase.VolumeType.Sphere:
		{
			float magnitude = vector.magnitude;
			if (magnitude < this.outerDistance)
			{
				if (Mathf.Abs(this.outerDistance - this.innerDistance) < 0.001f)
				{
					num = 1f;
				}
				else
				{
					num = Mathf.InverseLerp(this.outerDistance, this.innerDistance, magnitude);
				}
			}
			break;
		}
		case RoomModifiersBase.VolumeType.Plane:
			if (SGHelpers.Physics.IsInsideAABB(vector, Vector3.forward * this.outerDistance * 0.5f, new Vector3(0.5f, 0.5f, this.outerDistance * 0.5f)))
			{
				if (Mathf.Abs(this.outerDistance - this.innerDistance) < 0.001f)
				{
					num = 1f;
				}
				else
				{
					Plane plane = new Plane(Vector3.forward, Vector3.zero);
					num = Mathf.InverseLerp(this.outerDistance, this.innerDistance, plane.GetDistanceToPoint(vector));
				}
			}
			break;
		case RoomModifiersBase.VolumeType.Corner:
			if (SGHelpers.Physics.IsInsideAABB(vector, Vector3.zero, new Vector3(0.5f, 0.5f, 0.5f)))
			{
				Vector3 vector2 = vector - new Vector3(-0.5f, 0f, -0.5f);
				vector2.y = 0f;
				float num2 = Vector3.Angle(Vector3.forward, vector2.normalized);
				num = Mathf.InverseLerp(0f, 90f, num2);
			}
			break;
		case RoomModifiersBase.VolumeType.Cube:
		case RoomModifiersBase.VolumeType.CubeWithInnerSphere:
		{
			Vector3 vector3 = new Vector3(0.5f * this.outerDistance, 2.5f, this.outerDistance * 0.5f);
			if (SGHelpers.Physics.IsInsideAABB(vector, new Vector3(0f, 1.25f, 0f), vector3))
			{
				Vector2 vector4 = new Vector2(vector.x, vector.z);
				float magnitude2 = vector4.magnitude;
				bool flag = false;
				if (this.innerDistance > 0f)
				{
					if (this.volumeType == RoomModifiersBase.VolumeType.Cube)
					{
						flag = SGHelpers.Physics.IsInsideAABB(vector, new Vector3(0f, 1.25f, 0f), new Vector3(0.5f * this.innerDistance, 2.5f, this.innerDistance * 0.5f));
					}
					else
					{
						flag = magnitude2 < this.innerDistance * 0.5f;
					}
				}
				if (flag)
				{
					num = 1f;
				}
				else
				{
					Vector2 normalized = vector4.normalized;
					float magnitude3 = RoomModifiersBase.RayInterectSquare_Inner(normalized, this.outerDistance * 0.5f).magnitude;
					Vector2 vector5 = Vector2.zero;
					if (this.innerDistance > 0f)
					{
						if (this.volumeType == RoomModifiersBase.VolumeType.CubeWithInnerSphere)
						{
							vector5 = normalized * this.innerDistance * 0.5f;
						}
						else
						{
							vector5 = RoomModifiersBase.RayInterectSquare_Inner(normalized, this.innerDistance * 0.5f);
						}
						float magnitude4 = vector5.magnitude;
						float num3 = magnitude3 - magnitude4;
						float num4 = magnitude2 - magnitude4;
						num = 1f - num4 / num3;
					}
					else
					{
						num = 1f - magnitude2 / magnitude3;
					}
				}
			}
			break;
		}
		}
		return num;
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00088238 File Offset: 0x00086438
	public float GetBlendAmount(Vector3 vWorldPos)
	{
		float blendAmountRaw = this.GetBlendAmountRaw(vWorldPos);
		if (blendAmountRaw > 0f)
		{
			return this.amountScaling.Evaluate(blendAmountRaw);
		}
		return blendAmountRaw;
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00088264 File Offset: 0x00086464
	private static Vector2 RayInterectSquare_Inner(Vector2 vRayDir, float fHalfSize)
	{
		Vector2 vector = new Vector2(-fHalfSize, -fHalfSize);
		Vector2 vector2 = new Vector2(fHalfSize, fHalfSize);
		Vector2 vector3 = vector / vRayDir;
		Vector2 vector4 = vector2 / vRayDir;
		Vector2 vector5 = new Vector2(Mathf.Max(vector3.x, vector4.x), Mathf.Max(vector3.y, vector4.y));
		return vRayDir * Mathf.Min(vector5.x, vector5.y);
	}

	// Token: 0x04001348 RID: 4936
	public RoomModifiersBase.VolumeType volumeType;

	// Token: 0x04001349 RID: 4937
	public RoomModifiersBase.SnapBehavior snapBehavior;

	// Token: 0x0400134A RID: 4938
	public float outerDistance = 1f;

	// Token: 0x0400134B RID: 4939
	public float innerDistance;

	// Token: 0x0400134C RID: 4940
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve amountScaling = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x0400134D RID: 4941
	public float timeInZoneDuration = 1f;

	// Token: 0x0400134E RID: 4942
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve timeInZoneBlendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x0400134F RID: 4943
	public bool timeInZoneOnce;

	// Token: 0x020003D9 RID: 985
	public enum VolumeType
	{
		// Token: 0x04002898 RID: 10392
		Sphere,
		// Token: 0x04002899 RID: 10393
		Plane,
		// Token: 0x0400289A RID: 10394
		Corner,
		// Token: 0x0400289B RID: 10395
		TimeInZone,
		// Token: 0x0400289C RID: 10396
		PuzzleView,
		// Token: 0x0400289D RID: 10397
		Cube,
		// Token: 0x0400289E RID: 10398
		CubeWithInnerSphere
	}

	// Token: 0x020003DA RID: 986
	public enum SnapBehavior
	{
		// Token: 0x040028A0 RID: 10400
		SkipToEndTime,
		// Token: 0x040028A1 RID: 10401
		KeepTime
	}
}
