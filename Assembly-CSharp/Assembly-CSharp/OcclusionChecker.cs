using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class OcclusionChecker
{
	// Token: 0x060000AA RID: 170 RVA: 0x00004654 File Offset: 0x00002854
	public void UpdatePointsFromBounds(Bounds bounds, Vector3 vMinBoundsOffset)
	{
		this.m_hOcclusionCheckPoints.Clear();
		Vector3 center = bounds.center;
		Vector3 vector = bounds.min;
		Vector3 max = bounds.max;
		vector += vMinBoundsOffset * 0.02f;
		this.m_hOcclusionCheckPoints.Add(center);
		this.m_hOcclusionCheckPoints.Add(vector);
		this.m_hOcclusionCheckPoints.Add(max);
		this.m_hOcclusionCheckPoints.Add(new Vector3(vector.x, vector.y, max.z));
		this.m_hOcclusionCheckPoints.Add(new Vector3(vector.x, max.y, vector.z));
		this.m_hOcclusionCheckPoints.Add(new Vector3(max.x, vector.y, vector.z));
		this.m_hOcclusionCheckPoints.Add(new Vector3(vector.x, max.y, max.z));
		this.m_hOcclusionCheckPoints.Add(new Vector3(max.x, vector.y, max.z));
		this.m_hOcclusionCheckPoints.Add(new Vector3(max.x, max.y, vector.z));
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00004788 File Offset: 0x00002988
	public bool CheckOcclusion(Camera hCamera, int nLayerMask)
	{
		if (this.m_hOcclusionCheckPoints.Count == 0 || nLayerMask == 0)
		{
			return true;
		}
		float nearClipPlane = hCamera.nearClipPlane;
		Transform transform = hCamera.transform;
		Vector3 vector = transform.position + transform.forward * nearClipPlane;
		int num = 0;
		int i = 0;
		int count = this.m_hOcclusionCheckPoints.Count;
		while (i < count)
		{
			Vector3 vector2 = this.m_hOcclusionCheckPoints[i] - vector;
			float magnitude = vector2.magnitude;
			vector2.Normalize();
			int num2 = Physics.RaycastNonAlloc(vector, vector2, this.m_hRayHitCache, magnitude, nLayerMask, QueryTriggerInteraction.Ignore);
			if (num2 == 0)
			{
				Ray ray = new Ray(vector - vector2 * 2f, vector2);
				int num3;
				num2 = (num3 = Physics.RaycastNonAlloc(this.m_hOcclusionCheckPoints[i], -vector2, this.m_hRayHitCache, magnitude - nearClipPlane, nLayerMask, QueryTriggerInteraction.Ignore));
				for (int j = 0; j < num3; j++)
				{
					MeshCollider meshCollider = this.m_hRayHitCache[j].collider as MeshCollider;
					if (meshCollider != null && !meshCollider.Raycast(ray, out this.m_hRayHitCache[j], magnitude + 2f))
					{
						num2--;
					}
				}
			}
			if (num2 == 0)
			{
				if (this.m_bEarlyOutRaycastHits)
				{
					return true;
				}
			}
			else
			{
				num++;
			}
			i++;
		}
		return num < this.m_hOcclusionCheckPoints.Count;
	}

	// Token: 0x0400008E RID: 142
	private RaycastHit[] m_hRayHitCache = new RaycastHit[32];

	// Token: 0x0400008F RID: 143
	private List<Vector3> m_hOcclusionCheckPoints = new List<Vector3>(9);

	// Token: 0x04000090 RID: 144
	private bool m_bEarlyOutRaycastHits;
}
