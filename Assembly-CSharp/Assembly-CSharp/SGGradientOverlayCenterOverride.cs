using System;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class SGGradientOverlayCenterOverride : RoomObjectBase
{
	// Token: 0x06000712 RID: 1810 RVA: 0x0002D920 File Offset: 0x0002BB20
	public void SetActive(bool bIsActive)
	{
		this.m_bIsActive = bIsActive;
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0002D929 File Offset: 0x0002BB29
	public override bool UsesVisibleFeature(RoomObjectBase.VisibleFeature nVisibleFeature)
	{
		return nVisibleFeature == RoomObjectBase.VisibleFeature.RenderParam;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x0002D92F File Offset: 0x0002BB2F
	public void Awake()
	{
		this.Init();
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x0002D938 File Offset: 0x0002BB38
	public override void ApplyRenderParams()
	{
		if (!this.m_bIsActive || !this.m_bIsValid)
		{
			return;
		}
		Vector4 vector = ((this.centerTransform != null) ? this.centerTransform : this.m_hTransform).position;
		vector.w = (base.isActiveAndEnabled ? 1f : 0f);
		this.m_hMaterialModifier.BeginMultiValueModify();
		this.m_hMaterialModifier.SetVector(SGShaderParam.GradientOverlayWorldData, vector);
		float num = ((this.worldHeightOverride > 0f) ? 1f : 0f);
		float num2 = ((this.worldWidthOverride > 0f) ? 1f : 0f);
		Vector4 vector2 = new Vector4(this.worldHeightOverride, this.worldWidthOverride, num, num2);
		this.m_hMaterialModifier.SetVector(SGShaderParam.GradientOverlaySizeOverride, vector2);
		this.m_hMaterialModifier.EndMultiValueModify();
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0002DA1C File Offset: 0x0002BC1C
	public override void Init()
	{
		if (this.m_bIsInitialized)
		{
			return;
		}
		this.m_bIsInitialized = true;
		this.m_hTransform = base.transform;
		this.m_hMaterialModifier.ClearPropertyBlocks();
		SGHelpers.SharedLists.l_hRendererList.Clear();
		base.GetComponentsInChildren<Renderer>(SGHelpers.SharedLists.l_hRendererList);
		int i = 0;
		int count = SGHelpers.SharedLists.l_hRendererList.Count;
		while (i < count)
		{
			Renderer renderer = SGHelpers.SharedLists.l_hRendererList[i];
			SGHelpers.SharedLists.l_hMaterialList.Clear();
			renderer.GetSharedMaterials(SGHelpers.SharedLists.l_hMaterialList);
			int j = 0;
			int count2 = SGHelpers.SharedLists.l_hMaterialList.Count;
			while (j < count2)
			{
				Material material = SGHelpers.SharedLists.l_hMaterialList[j];
				if (material != null && material.IsKeywordEnabled("ENABLE_GRADIENT_OVERLAY"))
				{
					this.m_hMaterialModifier.AddSubMesh(renderer, j);
				}
				j++;
			}
			i++;
		}
		SGHelpers.SharedLists.l_hMaterialList.Clear();
		this.m_bIsValid = !this.m_hMaterialModifier.IsEmpty();
	}

	// Token: 0x04000806 RID: 2054
	public Transform centerTransform;

	// Token: 0x04000807 RID: 2055
	public float worldHeightOverride = -1f;

	// Token: 0x04000808 RID: 2056
	public float worldWidthOverride = -1f;

	// Token: 0x04000809 RID: 2057
	private Transform m_hTransform;

	// Token: 0x0400080A RID: 2058
	private RendererMaterialPropertyBlockModifier m_hMaterialModifier = RendererMaterialPropertyBlockModifier.CreateAdditive(false);

	// Token: 0x0400080B RID: 2059
	private bool m_bIsInitialized;

	// Token: 0x0400080C RID: 2060
	private bool m_bIsActive = true;

	// Token: 0x0400080D RID: 2061
	private bool m_bIsValid;
}
