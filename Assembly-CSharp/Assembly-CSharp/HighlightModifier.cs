using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class HighlightModifier
{
	// Token: 0x06000659 RID: 1625 RVA: 0x0002A368 File Offset: 0x00028568
	private static void SetPingPong(Material hMaterial, MaterialPropertyBlock hProperyBlock, int nOverrideColor, int nOverrideColor2, Color cHighlight, Color cHighlight2, float fAmount)
	{
		Color color = Color.Lerp(hMaterial.GetColor(nOverrideColor), cHighlight, fAmount);
		Color color2 = Color.Lerp(hMaterial.GetColor(nOverrideColor2), cHighlight2, fAmount);
		hProperyBlock.SetColor(nOverrideColor, color);
		hProperyBlock.SetColor(nOverrideColor2, color2);
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0002A3A8 File Offset: 0x000285A8
	public void AddRenderers(Renderer[] hRenderers)
	{
		int i = 0;
		int num = hRenderers.Length;
		while (i < num)
		{
			this.AddRenderer(hRenderers[i]);
			i++;
		}
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x0002A3D0 File Offset: 0x000285D0
	public void AddRenderers(List<Renderer> hRenderers)
	{
		int i = 0;
		int count = hRenderers.Count;
		while (i < count)
		{
			this.AddRenderer(hRenderers[i]);
			i++;
		}
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0002A400 File Offset: 0x00028600
	public void AddRenderer(Renderer hRenderer)
	{
		List<Material> l_hMaterialList = SGHelpers.SharedLists.l_hMaterialList;
		hRenderer.GetSharedMaterials(l_hMaterialList);
		int i = 0;
		int count = l_hMaterialList.Count;
		while (i < count)
		{
			HighlightModifier.Feature feature = HighlightModifier.Feature.None;
			Material material = l_hMaterialList[i];
			if (!(material == null))
			{
				if (material.HasProperty(SGShaderParam.Ambience) && material.HasProperty(SGShaderParam.AmbienceHighlightAdditive))
				{
					feature |= HighlightModifier.Feature.Ambience;
				}
				if (material.HasProperty(SGShaderParam.AlphaScaler) && material.HasProperty(SGShaderParam.AlphaScalerHighlightAdditive))
				{
					feature |= HighlightModifier.Feature.AlphaScaler;
				}
				if (material.HasProperty(SGShaderParam.EmissiveHighlightColor) && material.HasProperty(SGShaderParam.EmissiveHighlightColor2) && material.HasProperty(SGShaderParam.EmissiveColor) && material.HasProperty(SGShaderParam.EmissiveColor2))
				{
					feature |= HighlightModifier.Feature.Emissive;
				}
				if (material.HasProperty(SGShaderParam.OutlineHighlightColor) && material.HasProperty(SGShaderParam.OutlineHighlightColor2) && material.HasProperty(SGShaderParam.OutlineColor) && material.HasProperty(SGShaderParam.OutlineColor2))
				{
					feature |= HighlightModifier.Feature.Outline;
				}
				if (material.HasProperty(SGShaderParam.OutlineWidth) && material.HasProperty(SGShaderParam.OutlineHighlightAdditiveWidth))
				{
					feature |= HighlightModifier.Feature.OutlineWidth;
				}
				if (feature != HighlightModifier.Feature.None)
				{
					HighlightModifier.InstanceModifier instanceModifier = new HighlightModifier.InstanceModifier();
					instanceModifier.m_hMaterial = material;
					instanceModifier.m_hRenderer = hRenderer;
					instanceModifier.m_nFeatures = feature;
					instanceModifier.m_nMaterialIndex = i;
					if (i == 0 && hRenderer.TryGetComponent<RendererMaterialProperties>(out instanceModifier.m_hRendererMaterialProperties))
					{
						instanceModifier.m_nFeatures |= HighlightModifier.Feature.HasRendererMaterialProperties;
					}
					if ((instanceModifier.m_nFeatures & HighlightModifier.Feature.AlphaScaler) != HighlightModifier.Feature.None)
					{
						ModifierVolume componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<ModifierVolume>(hRenderer.transform);
						if (componentInParent != null && componentInParent.HasModifier(ModifierVolume.ModifierTypes.ChildAlphaScaler))
						{
							instanceModifier.m_hModifierVolumeParent = componentInParent;
							instanceModifier.m_nFeatures |= HighlightModifier.Feature.HasAlphaVolumeModifierParent;
						}
					}
					this.m_hInstanceModifiers.Add(instanceModifier);
				}
			}
			i++;
		}
		l_hMaterialList.Clear();
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0002A5D4 File Offset: 0x000287D4
	public void Clear()
	{
		int i = 0;
		int count = this.m_hInstanceModifiers.Count;
		while (i < count)
		{
			this.m_hInstanceModifiers[i].Clear();
			i++;
		}
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x0002A60C File Offset: 0x0002880C
	public void Apply(float fValue, float fAdditiveAmbience = 0f)
	{
		int i = 0;
		int count = this.m_hInstanceModifiers.Count;
		while (i < count)
		{
			this.m_hInstanceModifiers[i].Apply(fValue, fAdditiveAmbience);
			i++;
		}
	}

	// Token: 0x0400077C RID: 1916
	private List<HighlightModifier.InstanceModifier> m_hInstanceModifiers = new List<HighlightModifier.InstanceModifier>();

	// Token: 0x02000283 RID: 643
	private enum Feature
	{
		// Token: 0x0400229D RID: 8861
		None,
		// Token: 0x0400229E RID: 8862
		Ambience,
		// Token: 0x0400229F RID: 8863
		Emissive,
		// Token: 0x040022A0 RID: 8864
		Outline = 4,
		// Token: 0x040022A1 RID: 8865
		OutlineWidth = 8,
		// Token: 0x040022A2 RID: 8866
		AlphaScaler = 16,
		// Token: 0x040022A3 RID: 8867
		AnyEmissive = 2,
		// Token: 0x040022A4 RID: 8868
		AnyOutline = 4,
		// Token: 0x040022A5 RID: 8869
		HasRendererMaterialProperties = 268435456,
		// Token: 0x040022A6 RID: 8870
		HasAlphaVolumeModifierParent = 536870912
	}

	// Token: 0x02000284 RID: 644
	private class InstanceModifier
	{
		// Token: 0x06001C1E RID: 7198 RVA: 0x000E56C4 File Offset: 0x000E38C4
		public void Clear()
		{
			if (this.m_hRenderer == null)
			{
				return;
			}
			if ((this.m_nFeatures & HighlightModifier.Feature.HasRendererMaterialProperties) != HighlightModifier.Feature.None)
			{
				this.m_hRendererMaterialProperties.ApplyProperties();
				return;
			}
			bool staticWorldTransform = StaticScreenSpaceUV.GetStaticWorldTransform(this.m_hRenderer, this.m_nMaterialIndex, ref HighlightModifier.InstanceModifier.l_mMatrixBackup);
			float num = 0f;
			bool flag = (this.m_nFeatures & HighlightModifier.Feature.HasAlphaVolumeModifierParent) != HighlightModifier.Feature.None && this.m_hModifierVolumeParent.GetChildModifierAlphaScaler(this.m_hRenderer, this.m_nMaterialIndex, out num);
			MaterialPropertyBlock materialPropertyBlock = null;
			if (staticWorldTransform || flag)
			{
				materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				if (staticWorldTransform)
				{
					StaticScreenSpaceUV.SetStaticWorldTransformToBlock(materialPropertyBlock, HighlightModifier.InstanceModifier.l_mMatrixBackup);
				}
				if (flag)
				{
					materialPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, num);
				}
			}
			if (this.m_nMaterialIndex == -1)
			{
				this.m_hRenderer.SetPropertyBlock(materialPropertyBlock);
				return;
			}
			this.m_hRenderer.SetPropertyBlock(materialPropertyBlock, this.m_nMaterialIndex);
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x000E5794 File Offset: 0x000E3994
		public void Apply(float fAmount, float fAdditiveAmbience = 0f)
		{
			if (this.m_hRenderer == null)
			{
				return;
			}
			MaterialPropertyBlock materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.BeginModify(this.m_hRenderer, this.m_nMaterialIndex);
			if ((this.m_nFeatures & HighlightModifier.Feature.Ambience) != HighlightModifier.Feature.None)
			{
				float num = this.m_hMaterial.GetFloat(SGShaderParam.Ambience);
				if ((this.m_nFeatures & HighlightModifier.Feature.HasRendererMaterialProperties) != HighlightModifier.Feature.None && this.m_hRendererMaterialProperties.materialProperties != null)
				{
					num = this.m_hRendererMaterialProperties.materialProperties.ambience.paramValue;
				}
				float @float = this.m_hMaterial.GetFloat(SGShaderParam.AmbienceHighlightAdditive);
				float num2 = Mathf.Lerp(num, num + @float, fAmount);
				num2 += fAdditiveAmbience;
				num2 = Mathf.Max(num2, 0f);
				materialPropertyBlock.SetFloat(SGShaderParam.Ambience, num2);
			}
			if ((this.m_nFeatures & HighlightModifier.Feature.AlphaScaler) != HighlightModifier.Feature.None)
			{
				float num3;
				if ((this.m_nFeatures & HighlightModifier.Feature.HasRendererMaterialProperties) != HighlightModifier.Feature.None && this.m_hRendererMaterialProperties.materialProperties != null)
				{
					num3 = this.m_hRendererMaterialProperties.materialProperties.alphaScaler.paramValue;
				}
				else
				{
					num3 = this.m_hMaterial.GetFloat(SGShaderParam.AlphaScaler);
				}
				float float2 = this.m_hMaterial.GetFloat(SGShaderParam.AlphaScalerHighlightAdditive);
				float num4;
				if ((this.m_nFeatures & HighlightModifier.Feature.HasAlphaVolumeModifierParent) != HighlightModifier.Feature.None && this.m_hModifierVolumeParent.GetChildModifierAlphaScaler(this.m_hRenderer, this.m_nMaterialIndex, out num4))
				{
					num3 *= num4;
				}
				float num5 = Mathf.Lerp(num3, num3 + float2, fAmount);
				materialPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, Mathf.Clamp01(num5));
			}
			if ((this.m_nFeatures & HighlightModifier.Feature.Emissive) != HighlightModifier.Feature.None)
			{
				Color color = this.m_hMaterial.GetColor(SGShaderParam.EmissiveHighlightColor);
				Color color2 = this.m_hMaterial.GetColor(SGShaderParam.EmissiveHighlightColor2);
				if ((this.m_nFeatures & HighlightModifier.Feature.Emissive) != HighlightModifier.Feature.None)
				{
					HighlightModifier.SetPingPong(this.m_hMaterial, materialPropertyBlock, SGShaderParam.EmissiveColor, SGShaderParam.EmissiveColor2, color, color2, fAmount);
				}
			}
			if ((this.m_nFeatures & HighlightModifier.Feature.Outline) != HighlightModifier.Feature.None)
			{
				Color color3 = this.m_hMaterial.GetColor(SGShaderParam.OutlineHighlightColor);
				Color color4 = this.m_hMaterial.GetColor(SGShaderParam.OutlineHighlightColor2);
				if ((this.m_nFeatures & HighlightModifier.Feature.Outline) != HighlightModifier.Feature.None)
				{
					HighlightModifier.SetPingPong(this.m_hMaterial, materialPropertyBlock, SGShaderParam.OutlineColor, SGShaderParam.OutlineColor2, color3, color4, fAmount);
				}
			}
			if ((this.m_nFeatures & HighlightModifier.Feature.OutlineWidth) != HighlightModifier.Feature.None)
			{
				float num6 = this.m_hMaterial.GetFloat(SGShaderParam.OutlineWidth) + this.m_hMaterial.GetFloat(SGShaderParam.OutlineHighlightAdditiveWidth) * fAmount;
				materialPropertyBlock.SetFloat(SGShaderParam.OutlineWidth, num6);
			}
			SGHelpers.Rendering.TempMaterialBlock.End();
		}

		// Token: 0x040022A7 RID: 8871
		public Material m_hMaterial;

		// Token: 0x040022A8 RID: 8872
		public Renderer m_hRenderer;

		// Token: 0x040022A9 RID: 8873
		public HighlightModifier.Feature m_nFeatures;

		// Token: 0x040022AA RID: 8874
		public int m_nMaterialIndex = -1;

		// Token: 0x040022AB RID: 8875
		public RendererMaterialProperties m_hRendererMaterialProperties;

		// Token: 0x040022AC RID: 8876
		public ModifierVolume m_hModifierVolumeParent;

		// Token: 0x040022AD RID: 8877
		private static Matrix4x4 l_mMatrixBackup = Matrix4x4.identity;
	}
}
