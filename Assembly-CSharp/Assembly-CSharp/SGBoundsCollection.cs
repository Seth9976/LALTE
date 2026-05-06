using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class SGBoundsCollection : MonoBehaviour, ISerializationCallbackReceiver
{
	// Token: 0x060002AA RID: 682 RVA: 0x00013C23 File Offset: 0x00011E23
	private void Awake()
	{
		this.m_hTransform = base.transform;
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00013C34 File Offset: 0x00011E34
	private void CalcTotalBounds()
	{
		int count = this.bounds.Count;
		if (count > 0)
		{
			this.m_totalBounds = this.bounds[0];
			for (int i = 1; i < count; i++)
			{
				this.m_totalBounds.Encapsulate(this.bounds[i]);
			}
		}
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00013C88 File Offset: 0x00011E88
	public bool IsInside(Vector3 vWorldPosition)
	{
		int count = this.bounds.Count;
		if (!base.isActiveAndEnabled || count == 0)
		{
			return false;
		}
		Vector3 vector = this.m_hTransform.InverseTransformPoint(vWorldPosition);
		if (!this.m_totalBounds.Contains(vector))
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			if (this.bounds[i].Contains(vector))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00013CF1 File Offset: 0x00011EF1
	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00013CF3 File Offset: 0x00011EF3
	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		this.CalcTotalBounds();
	}

	// Token: 0x04000505 RID: 1285
	public List<Bounds> bounds = new List<Bounds>();

	// Token: 0x04000506 RID: 1286
	private Bounds m_totalBounds;

	// Token: 0x04000507 RID: 1287
	private Transform m_hTransform;
}
