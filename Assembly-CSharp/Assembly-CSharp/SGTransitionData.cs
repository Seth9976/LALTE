using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
[Serializable]
public class SGTransitionData
{
	// Token: 0x06000207 RID: 519 RVA: 0x00011C00 File Offset: 0x0000FE00
	public SGTransitionData()
	{
		this.vScale.x = (this.vScale.y = (this.vScale.z = 1f));
		this.vPosition.x = (this.vPosition.y = (this.vPosition.z = 0f));
		this.qRotation.x = (this.qRotation.y = (this.qRotation.z = 0f));
		this.qRotation.w = 1f;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00011CA7 File Offset: 0x0000FEA7
	public void Reset()
	{
		this.vScale = Vector3.one;
		this.vPosition = Vector3.zero;
		this.qRotation = Quaternion.identity;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00011CCA File Offset: 0x0000FECA
	public void CopyFromTransform(Transform hTransform)
	{
		this.vScale = hTransform.localScale;
		this.vPosition = hTransform.localPosition;
		this.qRotation = hTransform.localRotation;
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00011CF0 File Offset: 0x0000FEF0
	public void CopyToTransform(Transform hTransform)
	{
		hTransform.localScale = this.vScale;
		hTransform.localPosition = this.vPosition;
		hTransform.localRotation = this.qRotation;
	}

	// Token: 0x040004A9 RID: 1193
	public Vector3 vScale;

	// Token: 0x040004AA RID: 1194
	public Vector3 vPosition;

	// Token: 0x040004AB RID: 1195
	public Quaternion qRotation;
}
