using System;
using UnityEngine;

// Token: 0x0200008C RID: 140
[RequireComponent(typeof(ParticleSystemRenderer))]
public class PixelSizeParticle : MonoBehaviour
{
	// Token: 0x0600067A RID: 1658 RVA: 0x0002AE48 File Offset: 0x00029048
	private void Awake()
	{
		this.m_hParticleRenderer = base.GetComponent<ParticleSystemRenderer>();
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0002AE58 File Offset: 0x00029058
	private void OnWillRenderObject()
	{
		if (this.m_hParticleRenderer == null)
		{
			this.m_hParticleRenderer = base.GetComponent<ParticleSystemRenderer>();
		}
		this.m_hParticleRenderer.maxParticleSize = (this.m_hParticleRenderer.minParticleSize = this.pixelSize / (float)Camera.current.pixelWidth);
	}

	// Token: 0x04000793 RID: 1939
	public float pixelSize = 1f;

	// Token: 0x04000794 RID: 1940
	private ParticleSystemRenderer m_hParticleRenderer;
}
