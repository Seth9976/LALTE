using System;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class ClipDistanceOverride : MonoBehaviour
{
	// Token: 0x06000609 RID: 1545 RVA: 0x000281C9 File Offset: 0x000263C9
	public void SetWorldClipPos(Vector3 vWorldClipPos)
	{
		this.m_vWorldClipPos = vWorldClipPos;
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x000281D2 File Offset: 0x000263D2
	public void SetShaderClippingAlpha(float fClipAlpha)
	{
		this.m_fShaderClippingAlpha = Mathf.Clamp01(fClipAlpha);
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x000281E0 File Offset: 0x000263E0
	public void SetAlwaysUseNearPlaneClipping()
	{
		this.m_bAlwaysUseNearPlaneClipping = true;
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x000281E9 File Offset: 0x000263E9
	private void Awake()
	{
		this.m_hRenderer = base.GetComponent<Renderer>();
		this.m_nNumMaterials = this.m_hRenderer.Ext_GetNumSharedMaterials();
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x00028208 File Offset: 0x00026408
	private void OnWillRenderObject()
	{
		if (ClipDistanceOverride.l_hTempMaterialPropertyBlock == null)
		{
			ClipDistanceOverride.l_hTempMaterialPropertyBlock = new MaterialPropertyBlock();
		}
		float globalFloat = Shader.GetGlobalFloat("_ClipStart");
		float globalFloat2 = Shader.GetGlobalFloat("_ClipEnd");
		float num;
		if (!this.m_bAlwaysUseNearPlaneClipping)
		{
			Plane plane = new Plane(Camera.current.transform.forward, Camera.current.transform.position);
			num = plane.GetDistanceToPoint(this.m_vWorldClipPos) - 0.2f;
			if (this.m_fExternalClipDistance < num)
			{
				num = this.m_fExternalClipDistance;
			}
			if (this.m_fShaderClippingAlpha < 1f)
			{
				float num2 = Mathf.Lerp(globalFloat2 - 0.01f, globalFloat + 0.01f, this.m_fShaderClippingAlpha);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		else
		{
			num = globalFloat + 0.01f;
		}
		for (int i = 0; i < this.m_nNumMaterials; i++)
		{
			this.m_hRenderer.GetPropertyBlock(ClipDistanceOverride.l_hTempMaterialPropertyBlock, i);
			ClipDistanceOverride.l_hTempMaterialPropertyBlock.SetFloat("_ExternalClipDistance", num);
			ClipDistanceOverride.l_hTempMaterialPropertyBlock.SetFloat("_UseExternalClipDistance", 1f);
			this.m_hRenderer.SetPropertyBlock(ClipDistanceOverride.l_hTempMaterialPropertyBlock, i);
		}
	}

	// Token: 0x04000742 RID: 1858
	private Vector3 m_vWorldClipPos;

	// Token: 0x04000743 RID: 1859
	private Renderer m_hRenderer;

	// Token: 0x04000744 RID: 1860
	private int m_nNumMaterials;

	// Token: 0x04000745 RID: 1861
	private float m_fShaderClippingAlpha = 1f;

	// Token: 0x04000746 RID: 1862
	private float m_fExternalClipDistance = float.MaxValue;

	// Token: 0x04000747 RID: 1863
	private bool m_bAlwaysUseNearPlaneClipping;

	// Token: 0x04000748 RID: 1864
	private static MaterialPropertyBlock l_hTempMaterialPropertyBlock;
}
