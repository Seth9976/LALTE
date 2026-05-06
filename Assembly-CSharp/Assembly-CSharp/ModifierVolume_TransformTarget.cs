using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000109 RID: 265
public class ModifierVolume_TransformTarget : MonoBehaviour
{
	// Token: 0x06000CCE RID: 3278 RVA: 0x0005B9D4 File Offset: 0x00059BD4
	public int AddModifier()
	{
		int count = this.m_hTargetValuesWithLerp.Count;
		if (count == 0)
		{
			this.m_hTransform = base.transform;
			this.m_vDefaultPosition = this.m_hTransform.position;
		}
		this.m_hTargetValuesWithLerp.Add(Vector4.zero);
		return count;
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x0005BA14 File Offset: 0x00059C14
	public void SetModifierValue(int nIndex, Vector3 vPosition, float fLerp)
	{
		Vector4 vector = vPosition;
		vector.w = fLerp;
		this.m_hTargetValuesWithLerp[nIndex] = vector;
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x0005BA40 File Offset: 0x00059C40
	public void OnUpdate(bool bSnap, float fLerp)
	{
		if (bSnap)
		{
			fLerp = 1f;
		}
		Vector4 vector = Vector4.zero;
		int i = 0;
		int count = this.m_hTargetValuesWithLerp.Count;
		while (i < count)
		{
			Vector4 vector2 = this.m_hTargetValuesWithLerp[i];
			if (vector2.w > vector.w)
			{
				vector = vector2;
			}
			i++;
		}
		this.m_hTransform.position = Vector3.Lerp(this.m_hTransform.position, Vector3.Lerp(this.m_vDefaultPosition, vector, vector.w), fLerp);
	}

	// Token: 0x04000DC2 RID: 3522
	public List<Vector4> m_hTargetValuesWithLerp = new List<Vector4>(2);

	// Token: 0x04000DC3 RID: 3523
	private Vector3 m_vDefaultPosition;

	// Token: 0x04000DC4 RID: 3524
	private Transform m_hTransform;
}
