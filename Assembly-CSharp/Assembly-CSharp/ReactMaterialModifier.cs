using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200008D RID: 141
public class ReactMaterialModifier
{
	// Token: 0x0600067D RID: 1661 RVA: 0x0002AEC0 File Offset: 0x000290C0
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

	// Token: 0x0600067E RID: 1662 RVA: 0x0002AEE8 File Offset: 0x000290E8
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

	// Token: 0x0600067F RID: 1663 RVA: 0x0002AF18 File Offset: 0x00029118
	public void AddRenderer(Renderer hRenderer)
	{
		List<Material> l_hMaterialList = SGHelpers.SharedLists.l_hMaterialList;
		hRenderer.GetSharedMaterials(l_hMaterialList);
		int i = 0;
		int count = l_hMaterialList.Count;
		while (i < count)
		{
			ReactMaterialModifier.Feature feature = ReactMaterialModifier.Feature.None;
			Material material = l_hMaterialList[i];
			if (!(material == null))
			{
				if (material.HasProperty(SGShaderParam.Ambience))
				{
					feature |= ReactMaterialModifier.Feature.Ambience;
				}
				if (material.HasProperty(SGShaderParam.AlphaScaler))
				{
					feature |= ReactMaterialModifier.Feature.AlphaScaler;
				}
				if (feature != ReactMaterialModifier.Feature.None)
				{
					ReactMaterialModifier.InstanceModifier instanceModifier = ReactMaterialModifier.l_hInstanceModifierPool.AddInstance();
					instanceModifier.m_hMaterial = material;
					instanceModifier.m_hRenderer = hRenderer;
					instanceModifier.m_nFeatures = feature;
					instanceModifier.m_nMaterialIndex = i;
					instanceModifier.m_nKey = (long)hRenderer.GetInstanceID() | ((long)i << 32);
					if (i == 0 && hRenderer.TryGetComponent<RendererMaterialProperties>(out instanceModifier.m_hRendererMaterialProperties))
					{
						instanceModifier.m_nFeatures |= ReactMaterialModifier.Feature.HasRendererMaterialProperties;
						instanceModifier.m_nFeatures |= ReactMaterialModifier.Feature.ColorTarget;
					}
					if ((instanceModifier.m_nFeatures & ReactMaterialModifier.Feature.AlphaScaler) != ReactMaterialModifier.Feature.None)
					{
						ModifierVolume componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<ModifierVolume>(hRenderer.transform);
						if (componentInParent != null && componentInParent.HasModifier(ModifierVolume.ModifierTypes.ChildAlphaScaler))
						{
							instanceModifier.m_hModifierVolumeParent = componentInParent;
							instanceModifier.m_nFeatures |= ReactMaterialModifier.Feature.HasAlphaVolumeModifierParent;
						}
					}
					this.m_hInstanceModifiers.Add(instanceModifier);
				}
			}
			i++;
		}
		l_hMaterialList.Clear();
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0002B060 File Offset: 0x00029260
	public void Clear()
	{
		int i = 0;
		int count = this.m_hInstanceModifiers.Count;
		while (i < count)
		{
			ReactMaterialModifier.l_hInstanceModifierPool.Remove(this.m_hInstanceModifiers[i]);
			i++;
		}
		this.m_hInstanceModifiers.Clear();
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0002B0A8 File Offset: 0x000292A8
	public void Apply(bool bAppend, ref ReactMaterialModifier.ReactModifierData reactModifierData, ref List<long> hAlreadyAppliedRenderers)
	{
		int i = 0;
		int count = this.m_hInstanceModifiers.Count;
		while (i < count)
		{
			ReactMaterialModifier.InstanceModifier instanceModifier = this.m_hInstanceModifiers[i];
			if (bAppend || hAlreadyAppliedRenderers.Contains(instanceModifier.m_nKey))
			{
				instanceModifier.Apply(true, ref reactModifierData);
			}
			else
			{
				instanceModifier.Apply(false, ref reactModifierData);
				hAlreadyAppliedRenderers.Add(instanceModifier.m_nKey);
			}
			i++;
		}
	}

	// Token: 0x04000795 RID: 1941
	protected static SGPooledList<ReactMaterialModifier.InstanceModifier> l_hInstanceModifierPool = new SGPooledList<ReactMaterialModifier.InstanceModifier>(new SGObjectPool<ReactMaterialModifier.InstanceModifier>(64, new SGObjectPool<ReactMaterialModifier.InstanceModifier>.ResetFunction(ReactMaterialModifier.InstanceModifier.ReturnToPool)));

	// Token: 0x04000796 RID: 1942
	private List<ReactMaterialModifier.InstanceModifier> m_hInstanceModifiers = new List<ReactMaterialModifier.InstanceModifier>();

	// Token: 0x02000286 RID: 646
	public enum Feature
	{
		// Token: 0x040022BE RID: 8894
		None,
		// Token: 0x040022BF RID: 8895
		Ambience,
		// Token: 0x040022C0 RID: 8896
		AlphaScaler,
		// Token: 0x040022C1 RID: 8897
		ColorTarget = 4,
		// Token: 0x040022C2 RID: 8898
		HasRendererMaterialProperties = 268435456,
		// Token: 0x040022C3 RID: 8899
		HasAlphaVolumeModifierParent = 536870912
	}

	// Token: 0x02000287 RID: 647
	public struct ReactModifierData
	{
		// Token: 0x040022C4 RID: 8900
		public ReactMaterialModifier.Feature nApplyMask;

		// Token: 0x040022C5 RID: 8901
		public float fAdditiveAmbience;

		// Token: 0x040022C6 RID: 8902
		public float fAdditiveAlphaScaler;

		// Token: 0x040022C7 RID: 8903
		public float fAdditiveColorTarget;
	}

	// Token: 0x02000288 RID: 648
	protected class InstanceModifier
	{
		// Token: 0x06001C24 RID: 7204 RVA: 0x000E5BF1 File Offset: 0x000E3DF1
		public static void ReturnToPool(ReactMaterialModifier.InstanceModifier hModifier)
		{
			hModifier.Clear();
			hModifier.m_hMaterial = null;
			hModifier.m_hRenderer = null;
			hModifier.m_nFeatures = ReactMaterialModifier.Feature.None;
			hModifier.m_nMaterialIndex = -1;
			hModifier.m_hRendererMaterialProperties = null;
			hModifier.m_hModifierVolumeParent = null;
			hModifier.m_nKey = 0L;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x000E5C2C File Offset: 0x000E3E2C
		private void Clear()
		{
			if (this.m_hRenderer == null)
			{
				return;
			}
			if ((this.m_nFeatures & ReactMaterialModifier.Feature.HasRendererMaterialProperties) != ReactMaterialModifier.Feature.None)
			{
				this.m_hRendererMaterialProperties.ApplyProperties();
				return;
			}
			bool staticWorldTransform = StaticScreenSpaceUV.GetStaticWorldTransform(this.m_hRenderer, this.m_nMaterialIndex, ref ReactMaterialModifier.InstanceModifier.l_mMatrixBackup);
			float num = 0f;
			bool flag = (this.m_nFeatures & ReactMaterialModifier.Feature.HasAlphaVolumeModifierParent) != ReactMaterialModifier.Feature.None && this.m_hModifierVolumeParent.GetChildModifierAlphaScaler(this.m_hRenderer, this.m_nMaterialIndex, out num);
			MaterialPropertyBlock materialPropertyBlock = null;
			if (staticWorldTransform || flag)
			{
				materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				if (staticWorldTransform)
				{
					StaticScreenSpaceUV.SetStaticWorldTransformToBlock(materialPropertyBlock, ReactMaterialModifier.InstanceModifier.l_mMatrixBackup);
				}
				if (flag)
				{
					materialPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_hMaterial.GetFloat(SGShaderParam.AlphaScaler) * num);
				}
			}
			if (this.m_nMaterialIndex == -1)
			{
				this.m_hRenderer.SetPropertyBlock(materialPropertyBlock);
				return;
			}
			this.m_hRenderer.SetPropertyBlock(materialPropertyBlock, this.m_nMaterialIndex);
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x000E5D10 File Offset: 0x000E3F10
		public void Apply(bool bAppend, ref ReactMaterialModifier.ReactModifierData reactModifierData)
		{
			MaterialPropertyBlock materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.BeginModify(this.m_hRenderer, this.m_nMaterialIndex);
			if ((this.m_nFeatures & ReactMaterialModifier.Feature.Ambience) != ReactMaterialModifier.Feature.None && (reactModifierData.nApplyMask & ReactMaterialModifier.Feature.Ambience) != ReactMaterialModifier.Feature.None)
			{
				float num;
				if (bAppend)
				{
					num = materialPropertyBlock.GetFloat(SGShaderParam.Ambience);
				}
				else
				{
					num = this.m_hMaterial.GetFloat(SGShaderParam.Ambience);
					if ((this.m_nFeatures & ReactMaterialModifier.Feature.HasRendererMaterialProperties) != ReactMaterialModifier.Feature.None && this.m_hRendererMaterialProperties.materialProperties != null)
					{
						num = this.m_hRendererMaterialProperties.materialProperties.ambience.paramValue;
					}
				}
				materialPropertyBlock.SetFloat(SGShaderParam.Ambience, Mathf.Max(num + reactModifierData.fAdditiveAmbience, 0f));
			}
			if ((this.m_nFeatures & ReactMaterialModifier.Feature.AlphaScaler) != ReactMaterialModifier.Feature.None && (reactModifierData.nApplyMask & ReactMaterialModifier.Feature.AlphaScaler) != ReactMaterialModifier.Feature.None)
			{
				float num2;
				if (bAppend)
				{
					num2 = materialPropertyBlock.GetFloat(SGShaderParam.AlphaScaler);
				}
				else if ((this.m_nFeatures & ReactMaterialModifier.Feature.HasRendererMaterialProperties) != ReactMaterialModifier.Feature.None && this.m_hRendererMaterialProperties.materialProperties != null)
				{
					num2 = this.m_hRendererMaterialProperties.materialProperties.alphaScaler.paramValue;
				}
				else
				{
					num2 = this.m_hMaterial.GetFloat(SGShaderParam.AlphaScaler);
				}
				float num3;
				if ((this.m_nFeatures & ReactMaterialModifier.Feature.HasAlphaVolumeModifierParent) != ReactMaterialModifier.Feature.None && this.m_hModifierVolumeParent.GetChildModifierAlphaScaler(this.m_hRenderer, this.m_nMaterialIndex, out num3))
				{
					num2 *= num3;
				}
				materialPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, Mathf.Clamp01(num2 + reactModifierData.fAdditiveAlphaScaler));
			}
			if ((this.m_nFeatures & ReactMaterialModifier.Feature.ColorTarget) != ReactMaterialModifier.Feature.None && (reactModifierData.nApplyMask & ReactMaterialModifier.Feature.ColorTarget) != ReactMaterialModifier.Feature.None)
			{
				float num4 = 0f;
				if (this.m_hRendererMaterialProperties.materialProperties != null)
				{
					num4 = this.m_hRendererMaterialProperties.materialProperties.colorTargetLerp.paramValue;
				}
				materialPropertyBlock.SetFloat(SGShaderParam.ColorTargetLerp, Mathf.Max(num4 + reactModifierData.fAdditiveColorTarget, 0f));
			}
			SGHelpers.Rendering.TempMaterialBlock.End();
		}

		// Token: 0x040022C8 RID: 8904
		public Material m_hMaterial;

		// Token: 0x040022C9 RID: 8905
		public Renderer m_hRenderer;

		// Token: 0x040022CA RID: 8906
		public ReactMaterialModifier.Feature m_nFeatures;

		// Token: 0x040022CB RID: 8907
		public int m_nMaterialIndex = -1;

		// Token: 0x040022CC RID: 8908
		public RendererMaterialProperties m_hRendererMaterialProperties;

		// Token: 0x040022CD RID: 8909
		public ModifierVolume m_hModifierVolumeParent;

		// Token: 0x040022CE RID: 8910
		public long m_nKey;

		// Token: 0x040022CF RID: 8911
		private static Matrix4x4 l_mMatrixBackup = Matrix4x4.identity;
	}
}
