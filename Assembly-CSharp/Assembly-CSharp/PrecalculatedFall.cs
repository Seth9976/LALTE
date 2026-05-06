using System;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class PrecalculatedFall
{
	// Token: 0x060000ED RID: 237 RVA: 0x000062FB File Offset: 0x000044FB
	public bool IsDeathFall()
	{
		return this.m_bIsDeathFall;
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00006304 File Offset: 0x00004504
	public bool InitFall(Vector3 vOrigin, float fMaxFallSearchDistance)
	{
		Ray ray = new Ray(vOrigin + Vector3.up * 0.5f, Vector3.down);
		Vector3 vector = vOrigin - Vector3.up * 64f;
		int num = Physics.RaycastNonAlloc(ray, PrecalculatedFall.m_hGroundRaycastHits, fMaxFallSearchDistance, LevelConfig.Active.gameplaySettings.groundLayers.value);
		if (num > 0)
		{
			int num2 = -1;
			float num3 = float.MaxValue;
			for (int i = 0; i < num; i++)
			{
				float distance = PrecalculatedFall.m_hGroundRaycastHits[i].distance;
				if (distance < num3 && FuzzyLogic.IsSolidGround(PrecalculatedFall.m_hGroundRaycastHits[i].collider))
				{
					num2 = i;
					num3 = distance;
				}
			}
			if (num2 != -1)
			{
				vector = PrecalculatedFall.m_hGroundRaycastHits[num2].point;
			}
		}
		this.SetFall(vOrigin, vector);
		this.m_bIsDeathFall = num == 0;
		return !this.m_bIsDeathFall;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x000063E4 File Offset: 0x000045E4
	public Vector3 GetFallPosition(float fTimeSinceFallStart, out bool bFallFinished)
	{
		bFallFinished = fTimeSinceFallStart >= this.m_fFallTime;
		fTimeSinceFallStart = Mathf.Min(fTimeSinceFallStart, this.m_fFallTime);
		float num = 4.91f * (fTimeSinceFallStart * fTimeSinceFallStart);
		return Vector3.Lerp(this.m_vFallStart, this.m_vFallEnd, num / this.m_fTotalFallDistance);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00006430 File Offset: 0x00004630
	public void SetFall(Vector3 vStart, Vector3 vEnd)
	{
		this.m_vFallStart = vStart;
		this.m_vFallEnd = vEnd;
		this.m_fTotalFallDistance = Mathf.Max(Mathf.Epsilon, this.m_vFallStart.y - this.m_vFallEnd.y);
		this.m_fFallTime = Mathf.Sqrt(this.m_fTotalFallDistance / 4.91f);
		this.m_bIsDeathFall = false;
	}

	// Token: 0x040000DE RID: 222
	public const float GRAVITY = 9.82f;

	// Token: 0x040000DF RID: 223
	private static RaycastHit[] m_hGroundRaycastHits = new RaycastHit[32];

	// Token: 0x040000E0 RID: 224
	private Vector3 m_vFallStart;

	// Token: 0x040000E1 RID: 225
	private Vector3 m_vFallEnd;

	// Token: 0x040000E2 RID: 226
	private float m_fTotalFallDistance;

	// Token: 0x040000E3 RID: 227
	private float m_fFallTime;

	// Token: 0x040000E4 RID: 228
	private bool m_bIsDeathFall;
}
