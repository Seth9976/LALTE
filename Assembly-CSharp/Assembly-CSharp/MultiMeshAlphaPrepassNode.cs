using System;
using UnityEngine;

// Token: 0x0200008B RID: 139
public class MultiMeshAlphaPrepassNode : MonoBehaviour
{
	// Token: 0x06000677 RID: 1655 RVA: 0x0002ADFC File Offset: 0x00028FFC
	public void SetParentGroup(MultiMeshAlphaPrepassHandler hParentGroup)
	{
		this.m_hParentGroup = hParentGroup;
		this.m_hRenderer = base.GetComponent<Renderer>();
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x0002AE11 File Offset: 0x00029011
	private void OnWillRenderObject()
	{
		if (this.m_hParentGroup != null && this.m_hRenderer != null)
		{
			this.m_hParentGroup.QueueWillRender(this.m_hRenderer);
		}
	}

	// Token: 0x04000791 RID: 1937
	private Renderer m_hRenderer;

	// Token: 0x04000792 RID: 1938
	private MultiMeshAlphaPrepassHandler m_hParentGroup;
}
