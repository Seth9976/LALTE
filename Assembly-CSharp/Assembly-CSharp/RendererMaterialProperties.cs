using System;
using UnityEngine;

// Token: 0x0200008E RID: 142
[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
[DisallowMultipleComponent]
public class RendererMaterialProperties : MonoBehaviour
{
	// Token: 0x06000684 RID: 1668 RVA: 0x0002B13D File Offset: 0x0002933D
	public void SetAttachedToUIElement(bool bValue)
	{
		this.m_bIsAttachedToUIElement = bValue;
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x0002B146 File Offset: 0x00029346
	public void SetHasModifierVolumeParent(ModifierVolume hModifierVolume)
	{
		this.m_hParentModifierVolume = hModifierVolume;
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0002B14F File Offset: 0x0002934F
	public void SetHasStaticScreenSpaceUV(bool bValue)
	{
		this.m_bHasStaticScreenSpaceUV = bValue;
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0002B158 File Offset: 0x00029358
	private void CacheRendererReferences()
	{
		if (this.m_hRenderer == null)
		{
			base.TryGetComponent<Renderer>(out this.m_hRenderer);
		}
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0002B175 File Offset: 0x00029375
	public void OnEnable()
	{
		if (RendererMaterialProperties.l_hSharedMaterialPropertyBlock == null)
		{
			RendererMaterialProperties.l_hSharedMaterialPropertyBlock = new MaterialPropertyBlock();
		}
		this.CacheRendererReferences();
		this.ApplyProperties();
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x0002B194 File Offset: 0x00029394
	private Material GetRendererMaterial()
	{
		if (this.m_hRenderer != null)
		{
			return this.m_hRenderer.sharedMaterial;
		}
		return null;
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x0002B1B4 File Offset: 0x000293B4
	public void ApplyProperties()
	{
		if (this.m_hRenderer == null)
		{
			return;
		}
		RendererMaterialProperties.MaterialPropertyModifiers materialPropertyModifiers = RendererMaterialProperties.MaterialPropertyModifiers.None;
		if (this.m_bHasStaticScreenSpaceUV && StaticScreenSpaceUV.GetStaticWorldTransform(this.m_hRenderer, 0, ref RendererMaterialProperties.m_mSharedTempMatrix))
		{
			materialPropertyModifiers |= RendererMaterialProperties.MaterialPropertyModifiers.StaticWorldTransform;
		}
		if (this.m_hParentModifierVolume != null)
		{
			materialPropertyModifiers |= RendererMaterialProperties.MaterialPropertyModifiers.ModifierVolumeParent;
		}
		Texture2D texture2D = this.occlusionTexture;
		if (texture2D != null)
		{
			materialPropertyModifiers |= RendererMaterialProperties.MaterialPropertyModifiers.OcclusionTexture;
		}
		MaterialProperties materialProperties = this.materialProperties;
		if (materialProperties != null)
		{
			materialProperties.ApplyToRenderer(this.m_hRenderer, 0, this.GetRendererMaterial());
		}
		if (materialPropertyModifiers != RendererMaterialProperties.MaterialPropertyModifiers.None)
		{
			this.m_hRenderer.GetPropertyBlock(RendererMaterialProperties.l_hSharedMaterialPropertyBlock, 0);
			if ((materialPropertyModifiers & RendererMaterialProperties.MaterialPropertyModifiers.StaticWorldTransform) != RendererMaterialProperties.MaterialPropertyModifiers.None)
			{
				StaticScreenSpaceUV.SetStaticWorldTransformToBlock(RendererMaterialProperties.l_hSharedMaterialPropertyBlock, RendererMaterialProperties.m_mSharedTempMatrix);
			}
			if ((materialPropertyModifiers & RendererMaterialProperties.MaterialPropertyModifiers.OcclusionTexture) != RendererMaterialProperties.MaterialPropertyModifiers.None)
			{
				RendererMaterialProperties.l_hSharedMaterialPropertyBlock.SetTexture(RendererMaterialProperties.ShaderParamID.OcclusionTexture, texture2D);
				Vector2 vector = ((texture2D != null) ? MaterialProperties.GetTextureFormatMaskFromFormat(texture2D.format) : Vector2.zero);
				RendererMaterialProperties.l_hSharedMaterialPropertyBlock.SetVector(RendererMaterialProperties.ShaderParamID.OcclusionTexture_FormatMask, vector);
			}
			if ((materialPropertyModifiers & RendererMaterialProperties.MaterialPropertyModifiers.ModifierVolumeParent) != RendererMaterialProperties.MaterialPropertyModifiers.None)
			{
				this.m_hParentModifierVolume.ApplyChildModifierToBlock(this.m_hRenderer, 0, RendererMaterialProperties.l_hSharedMaterialPropertyBlock);
			}
			this.m_hRenderer.SetPropertyBlock(RendererMaterialProperties.l_hSharedMaterialPropertyBlock, 0);
		}
		UIElement uielement;
		if (this.m_bIsAttachedToUIElement && base.TryGetComponent<UIElement>(out uielement))
		{
			uielement.OnRendererMaterialPropertiesApplied();
		}
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0002B2F1 File Offset: 0x000294F1
	public MaterialProperties GetMaterialProperties()
	{
		return this.materialProperties;
	}

	// Token: 0x04000797 RID: 1943
	private static MaterialPropertyBlock l_hSharedMaterialPropertyBlock;

	// Token: 0x04000798 RID: 1944
	private static Matrix4x4 m_mSharedTempMatrix;

	// Token: 0x04000799 RID: 1945
	[Header("Material Properties")]
	[InlineEditableScriptableObject]
	public MaterialProperties materialProperties;

	// Token: 0x0400079A RID: 1946
	public RendererMaterialProperties.FallbackProperties fallbackMaterialProperties;

	// Token: 0x0400079B RID: 1947
	public Texture2D occlusionTexture;

	// Token: 0x0400079C RID: 1948
	private ModifierVolume m_hParentModifierVolume;

	// Token: 0x0400079D RID: 1949
	private Renderer m_hRenderer;

	// Token: 0x0400079E RID: 1950
	private bool m_bHasStaticScreenSpaceUV;

	// Token: 0x0400079F RID: 1951
	private bool m_bIsAttachedToUIElement;

	// Token: 0x02000289 RID: 649
	public enum FallbackProperties
	{
		// Token: 0x040022D1 RID: 8913
		None = -1,
		// Token: 0x040022D2 RID: 8914
		RoomParentDefaultA,
		// Token: 0x040022D3 RID: 8915
		RoomParentDefaultB,
		// Token: 0x040022D4 RID: 8916
		RoomParentDefaultC,
		// Token: 0x040022D5 RID: 8917
		RoomParentDefaultD
	}

	// Token: 0x0200028A RID: 650
	private enum MaterialPropertyModifiers
	{
		// Token: 0x040022D7 RID: 8919
		None,
		// Token: 0x040022D8 RID: 8920
		StaticWorldTransform,
		// Token: 0x040022D9 RID: 8921
		OcclusionTexture,
		// Token: 0x040022DA RID: 8922
		ModifierVolumeParent = 4
	}

	// Token: 0x0200028B RID: 651
	public static class ShaderParamID
	{
		// Token: 0x040022DB RID: 8923
		public static int OcclusionTexture = Shader.PropertyToID("_occlusionTexture");

		// Token: 0x040022DC RID: 8924
		public static int OcclusionTexture_FormatMask = Shader.PropertyToID("_occlusionTexture_FormatMask");
	}
}
