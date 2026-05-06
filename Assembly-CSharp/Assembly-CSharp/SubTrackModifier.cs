using System;
using UnityEngine;

// Token: 0x02000165 RID: 357
[DisallowMultipleComponent]
public class SubTrackModifier : MonoBehaviour
{
	// Token: 0x06001171 RID: 4465 RVA: 0x0008F22C File Offset: 0x0008D42C
	public void Init(RoomParent hRoom)
	{
		this.m_hCurrentRoom = hRoom;
		this.m_hTransform = base.transform;
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x0008F244 File Offset: 0x0008D444
	private float GetFalloffVolumeScaler(Vector3 vLoreleiPosition)
	{
		float num = 0f;
		SubTrackModifier.SPATIAL spatial = this.spatial;
		if (spatial != SubTrackModifier.SPATIAL.SphereFalloffLorelei)
		{
			if (spatial == SubTrackModifier.SPATIAL.BoundsFalloffLorelei)
			{
				float num2 = this.spatialBounds.size.x * -0.5f;
				float num3 = this.spatialBounds.size.x * 0.5f;
				float num4 = this.spatialBounds.size.y * -0.5f;
				float num5 = this.spatialBounds.size.y * 0.5f;
				float num6 = this.spatialBounds.size.z * -0.5f;
				float num7 = this.spatialBounds.size.z * 0.5f;
				Vector3 vector = vLoreleiPosition - this.m_hTransform.position;
				vector.x = Mathf.Clamp(vector.x, num2, num3);
				vector.y = Mathf.Clamp(vector.y, num4, num5);
				vector.z = Mathf.Clamp(vector.z, num6, num7);
				float num8 = Mathf.InverseLerp(num2, -this.falloffMinDistance, vector.x);
				if (vector.x > 0f)
				{
					num8 = Mathf.InverseLerp(num3, this.falloffMinDistance, vector.x);
				}
				float num9 = 1f;
				if (Mathf.Abs(this.spatialBounds.size.y) > 0f)
				{
					num9 = Mathf.InverseLerp(num4, -this.falloffMinDistance, vector.y);
					if (vector.y > 0f)
					{
						num9 = Mathf.InverseLerp(num5, this.falloffMinDistance, vector.y);
					}
				}
				float num10 = Mathf.InverseLerp(num6, -this.falloffMinDistance, vector.z);
				if (vector.z > 0f)
				{
					num10 = Mathf.InverseLerp(num7, this.falloffMinDistance, vector.z);
				}
				float num11 = 1f - Mathf.Max(num8 * num9 * num10, 0f);
				num = 1f - num11;
			}
		}
		else
		{
			float num12 = Mathf.Clamp01(((vLoreleiPosition + Vector3.up * 1.5f - this.m_hTransform.position).magnitude - this.falloffMinDistance) / Mathf.Max(Mathf.Epsilon, this.falloffMaxDistance - this.falloffMinDistance));
			num = 1f - num12;
		}
		return num;
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x0008F4AC File Offset: 0x0008D6AC
	public bool GetFalloffModifiers(Vector3 vLoreleiPosition, out RoomParent hSubTrackRoom, out float fSubTrackVolume)
	{
		if (base.gameObject.activeInHierarchy)
		{
			hSubTrackRoom = ((this.subTrackRoom != null) ? this.subTrackRoom : this.m_hCurrentRoom);
			float falloffVolumeScaler = this.GetFalloffVolumeScaler(vLoreleiPosition);
			fSubTrackVolume = falloffVolumeScaler;
			return falloffVolumeScaler > 0f;
		}
		hSubTrackRoom = null;
		fSubTrackVolume = 0f;
		return false;
	}

	// Token: 0x04001441 RID: 5185
	public RoomParent subTrackRoom;

	// Token: 0x04001442 RID: 5186
	public SubTrackModifier.SPATIAL spatial;

	// Token: 0x04001443 RID: 5187
	public float falloffMinDistance;

	// Token: 0x04001444 RID: 5188
	public float falloffMaxDistance = 10f;

	// Token: 0x04001445 RID: 5189
	[HideInInspector]
	public Bounds spatialBounds = new Bounds(Vector3.up, new Vector3(1f, 0f, 1f));

	// Token: 0x04001446 RID: 5190
	private Transform m_hTransform;

	// Token: 0x04001447 RID: 5191
	private RoomParent m_hCurrentRoom;

	// Token: 0x020003F7 RID: 1015
	public enum SPATIAL
	{
		// Token: 0x04002907 RID: 10503
		SphereFalloffLorelei,
		// Token: 0x04002908 RID: 10504
		BoundsFalloffLorelei
	}
}
