using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000108 RID: 264
public class ModifierVolume : RoomModifiersBase
{
	// Token: 0x06000CB9 RID: 3257 RVA: 0x0005B1CC File Offset: 0x000593CC
	public bool HasChildModifiers()
	{
		return this.HasChildRenderModifiers() || (this.modifierType & ModifierVolume.ModifierTypes.ChildTransform) > ModifierVolume.ModifierTypes.None;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x0005B1E3 File Offset: 0x000593E3
	public bool HasModifier(ModifierVolume.ModifierTypes nModifierType)
	{
		return (this.modifierType & nModifierType) > ModifierVolume.ModifierTypes.None;
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x0005B1F0 File Offset: 0x000593F0
	public bool HasChildRenderModifiers()
	{
		return (this.modifierType & ModifierVolume.ModifierTypes.ChildAlphaScaler) > ModifierVolume.ModifierTypes.None;
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x0005B1FD File Offset: 0x000593FD
	public bool HasExternalModifiers()
	{
		return (this.modifierType & ModifierVolume.ModifierTypes.LightDirection) > ModifierVolume.ModifierTypes.None;
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x0005B20C File Offset: 0x0005940C
	public void ApplyChildModifiers()
	{
		if (this.HasChildRenderModifiers())
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			foreach (ModifierVolume.ChildRendererInfo childRendererInfo in this.m_hChildRendererInfo)
			{
				childRendererInfo.m_hRenderer.GetPropertyBlock(shared, childRendererInfo.m_nMaterialIndex);
				if ((this.modifierType & ModifierVolume.ModifierTypes.ChildAlphaScaler) != ModifierVolume.ModifierTypes.None)
				{
					shared.SetFloat(SGShaderParam.AlphaScaler, this.m_lastAppliedChildModifierValues.m_fAlphaScaler);
				}
				childRendererInfo.m_hRenderer.SetPropertyBlock(shared, childRendererInfo.m_nMaterialIndex);
			}
		}
		if ((this.modifierType & ModifierVolume.ModifierTypes.ChildTransform) != ModifierVolume.ModifierTypes.None)
		{
			int i = 0;
			int count = this.m_hChildTransformInfo.Count;
			while (i < count)
			{
				this.m_hChildTransformInfo[i].ApplyModifierValues(ref this.m_lastAppliedChildModifierValues);
				i++;
			}
		}
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x0005B2E8 File Offset: 0x000594E8
	public void Init(List<ModifierVolume_TransformTarget> hTransformTargets)
	{
		int i = 0;
		int count = this.modifyTransforms.Count;
		while (i < count)
		{
			ModifierVolume_TransformTarget modifierVolume_TransformTarget = this.modifyTransforms[i].Init();
			if (modifierVolume_TransformTarget != null)
			{
				hTransformTargets.AddUnique(modifierVolume_TransformTarget);
			}
			i++;
		}
		if (this.HasChildModifiers())
		{
			if (this.HasChildRenderModifiers())
			{
				List<Material> l_hMaterialList = SGHelpers.SharedLists.l_hMaterialList;
				foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>(true))
				{
					if (!(SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<ModifierVolume>(renderer.transform) != this))
					{
						renderer.GetSharedMaterials(l_hMaterialList);
						int k = 0;
						int count2 = l_hMaterialList.Count;
						while (k < count2)
						{
							Material material = l_hMaterialList[k];
							if (material != null)
							{
								ModifierVolume.ModifierTypes modifierTypes = ModifierVolume.ModifierTypes.None;
								if ((this.modifierType & ModifierVolume.ModifierTypes.ChildAlphaScaler) != ModifierVolume.ModifierTypes.None && material.HasProperty(SGShaderParam.AlphaScaler))
								{
									modifierTypes |= ModifierVolume.ModifierTypes.ChildAlphaScaler;
								}
								if (modifierTypes != ModifierVolume.ModifierTypes.None)
								{
									ModifierVolume.ChildRendererInfo childRendererInfo = new ModifierVolume.ChildRendererInfo();
									childRendererInfo.m_hRenderer = renderer;
									childRendererInfo.m_nActiveModifer = modifierTypes;
									childRendererInfo.m_nMaterialIndex = k;
									childRendererInfo.m_hMaterial = material;
									if (k == 0)
									{
										renderer.TryGetComponent<RendererMaterialProperties>(out childRendererInfo.m_hRendererMaterialProperties);
									}
									RendererMaterialProperties rendererMaterialProperties;
									if (k == 0 && renderer.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties))
									{
										rendererMaterialProperties.SetHasModifierVolumeParent(this);
									}
									this.m_hChildRendererInfo.Add(childRendererInfo);
								}
							}
							k++;
						}
					}
				}
			}
			if ((this.modifierType & ModifierVolume.ModifierTypes.ChildTransform) != ModifierVolume.ModifierTypes.None)
			{
				Transform transform = base.transform;
				int l = 0;
				int childCount = transform.childCount;
				while (l < childCount)
				{
					Transform child = transform.GetChild(l);
					ModifierVolume modifierVolume;
					if (!child.TryGetComponent<ModifierVolume>(out modifierVolume))
					{
						this.m_hChildTransformInfo.Add(new ModifierVolume.ChildTransformInfo(child));
					}
					l++;
				}
			}
		}
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x0005B4A8 File Offset: 0x000596A8
	private void UpdateTransformModifiers()
	{
		float actualBlendAmount = this.GetActualBlendAmount();
		Transform transform = base.transform;
		int i = 0;
		int count = this.modifyTransforms.Count;
		while (i < count)
		{
			this.modifyTransforms[i].Apply(actualBlendAmount);
			i++;
		}
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x0005B4ED File Offset: 0x000596ED
	public bool AreChildrenVisible()
	{
		return (this.modifierType & ModifierVolume.ModifierTypes.ChildAlphaScaler) == ModifierVolume.ModifierTypes.None || this.m_lastAppliedChildModifierValues.m_fAlphaScaler > 0.004f;
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x0005B510 File Offset: 0x00059710
	private void UpdateChildModifiers(float fDeltaTime, bool bSnap, float fLerpValue)
	{
		if (bSnap)
		{
			fLerpValue = 1f;
		}
		float actualBlendAmount = this.GetActualBlendAmount();
		ModifierVolume.ChildModifierValues childModifierValues = default(ModifierVolume.ChildModifierValues);
		if ((this.modifierType & ModifierVolume.ModifierTypes.ChildAlphaScaler) != ModifierVolume.ModifierTypes.None)
		{
			childModifierValues.m_fAlphaScaler = this.childAlphaScaling.Evaluate(actualBlendAmount);
		}
		if ((this.modifierType & ModifierVolume.ModifierTypes.ChildTransform) != ModifierVolume.ModifierTypes.None)
		{
			this.childTransform.GetTransform(actualBlendAmount, out childModifierValues.m_vTranslation, out childModifierValues.m_vRotation, out childModifierValues.m_vScale);
		}
		this.m_childModifierValues.LerpTowards(ref childModifierValues, fLerpValue);
		if (bSnap || !this.m_childModifierValues.Compare(ref this.m_lastAppliedChildModifierValues))
		{
			this.m_lastAppliedChildModifierValues = this.m_childModifierValues;
			this.ApplyChildModifiers();
		}
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x0005B5B4 File Offset: 0x000597B4
	public bool GetChildModifierAlphaScaler(Renderer hRenderer, int nMaterialIndex, out float fAlphaScaler)
	{
		if ((this.modifierType & ModifierVolume.ModifierTypes.ChildAlphaScaler) != ModifierVolume.ModifierTypes.None)
		{
			foreach (ModifierVolume.ChildRendererInfo childRendererInfo in this.m_hChildRendererInfo)
			{
				if (childRendererInfo.m_hRenderer == hRenderer && childRendererInfo.m_nMaterialIndex == nMaterialIndex)
				{
					fAlphaScaler = this.m_lastAppliedChildModifierValues.m_fAlphaScaler;
					return true;
				}
			}
		}
		fAlphaScaler = 0f;
		return false;
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x0005B63C File Offset: 0x0005983C
	public void ApplyChildModifierToBlock(Renderer hRenderer, int nMaterialIndex, MaterialPropertyBlock hPropertyBlock)
	{
		if (this.HasChildRenderModifiers())
		{
			foreach (ModifierVolume.ChildRendererInfo childRendererInfo in this.m_hChildRendererInfo)
			{
				if (childRendererInfo.m_hRenderer == hRenderer && childRendererInfo.m_nMaterialIndex == nMaterialIndex)
				{
					if ((childRendererInfo.m_nActiveModifer & ModifierVolume.ModifierTypes.ChildAlphaScaler) != ModifierVolume.ModifierTypes.None)
					{
						float num;
						if (childRendererInfo.m_hRendererMaterialProperties != null && childRendererInfo.m_hRendererMaterialProperties.materialProperties != null)
						{
							num = childRendererInfo.m_hRendererMaterialProperties.materialProperties.alphaScaler.paramValue;
						}
						else
						{
							num = childRendererInfo.m_hMaterial.GetFloat(SGShaderParam.AlphaScaler);
						}
						hPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, num * this.m_lastAppliedChildModifierValues.m_fAlphaScaler);
						break;
					}
					break;
				}
			}
		}
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x0005B724 File Offset: 0x00059924
	private void OnEnable()
	{
		this.OnUpdate(0f, true, FuzzyGameState.LoreleiState.l_vCenterPosition, 1f);
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0005B73C File Offset: 0x0005993C
	private void OnDisable()
	{
		this.OnUpdate(0f, true, Vector3.zero, 1f);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0005B754 File Offset: 0x00059954
	public void OnUpdate(float fDeltaTime, bool bSnap, Vector3 vWorldPos, float fLerpValue)
	{
		if (!base.isActiveAndEnabled)
		{
			this.m_fLastBlendAmount = 0f;
			this.m_bIsInVolume = false;
			this.m_fTimeInVolume = 0f;
			if (this.HasChildModifiers())
			{
				this.UpdateChildModifiers(fDeltaTime, bSnap, fLerpValue);
			}
			if ((this.modifierType & ModifierVolume.ModifierTypes.MoveTransform) != ModifierVolume.ModifierTypes.None)
			{
				this.UpdateTransformModifiers();
			}
			return;
		}
		this.m_fLastBlendAmount = base.GetBlendAmount(vWorldPos);
		if (this.m_fLastBlendAmount > 0f)
		{
			if (!this.m_bIsInVolume)
			{
				this.OnEnterVolume();
			}
		}
		else if (this.m_bIsInVolume)
		{
			this.OnLeaveVolume(false);
		}
		if (this.m_bIsInVolume)
		{
			this.InZoneUpdate(fDeltaTime);
		}
		else
		{
			this.OutOfZoneUpdate(fDeltaTime);
		}
		if (bSnap && this.useTimeInVolume)
		{
			if (this.m_bIsInVolume)
			{
				this.m_fTimeInVolume = this.timeInZoneDuration;
			}
			else
			{
				this.m_fTimeInVolume = 0f;
			}
		}
		if (this.HasChildModifiers())
		{
			this.UpdateChildModifiers(fDeltaTime, bSnap, fLerpValue);
		}
		if ((this.modifierType & ModifierVolume.ModifierTypes.MoveTransform) != ModifierVolume.ModifierTypes.None)
		{
			this.UpdateTransformModifiers();
		}
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0005B848 File Offset: 0x00059A48
	private void InZoneUpdate(float fDeltaTime)
	{
		this.m_fTimeInVolume += fDeltaTime;
		if (this.useTimeInVolume)
		{
			this.m_fTimeInVolume = Mathf.Clamp(this.m_fTimeInVolume, 0f, this.timeInZoneDuration);
		}
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0005B87C File Offset: 0x00059A7C
	private void OutOfZoneUpdate(float fDeltaTime)
	{
		if (this.m_fTimeInVolume > 0f)
		{
			this.m_fTimeInVolume -= fDeltaTime;
			if (this.m_fTimeInVolume < 0f)
			{
				this.m_fTimeInVolume = 0f;
			}
		}
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x0005B8B1 File Offset: 0x00059AB1
	private float GetActualBlendAmount()
	{
		if (this.useTimeInVolume && this.timeInZoneDuration > 0f)
		{
			return Mathf.Clamp01(this.m_fTimeInVolume / this.timeInZoneDuration);
		}
		return this.m_fLastBlendAmount;
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0005B8E4 File Offset: 0x00059AE4
	public void AppendModifiers(ref ModifierVolume.ModifierValues modifiersResult)
	{
		if (!base.isActiveAndEnabled || !this.HasExternalModifiers())
		{
			return;
		}
		float actualBlendAmount = this.GetActualBlendAmount();
		if ((this.modifierType & ModifierVolume.ModifierTypes.LightDirection) != ModifierVolume.ModifierTypes.None)
		{
			modifiersResult.additiveLightRotation += Vector3.Lerp(Vector3.zero, this.additiveLightRotation, actualBlendAmount);
		}
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x0005B93A File Offset: 0x00059B3A
	public void OnEnterVolume()
	{
		this.m_bIsInVolume = true;
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x0005B943 File Offset: 0x00059B43
	public void OnLeaveVolume(bool bSnapOut)
	{
		this.m_bIsInVolume = false;
		if (bSnapOut || !this.useTimeInVolume)
		{
			this.m_fTimeInVolume = 0f;
		}
	}

	// Token: 0x04000DB3 RID: 3507
	public ModifierVolume.ModifierTypes modifierType;

	// Token: 0x04000DB4 RID: 3508
	public bool mainViewModifier = true;

	// Token: 0x04000DB5 RID: 3509
	public bool miniViewModifier;

	// Token: 0x04000DB6 RID: 3510
	public bool useTimeInVolume;

	// Token: 0x04000DB7 RID: 3511
	public Vector3 additiveLightRotation = Vector3.zero;

	// Token: 0x04000DB8 RID: 3512
	public AnimationCurve childAlphaScaling = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04000DB9 RID: 3513
	public SGTransformAnimation childTransform = new SGTransformAnimation();

	// Token: 0x04000DBA RID: 3514
	public List<ModifierVolume.ModifyTransform> modifyTransforms = new List<ModifierVolume.ModifyTransform>();

	// Token: 0x04000DBB RID: 3515
	private bool m_bIsInVolume;

	// Token: 0x04000DBC RID: 3516
	private float m_fTimeInVolume;

	// Token: 0x04000DBD RID: 3517
	private float m_fLastBlendAmount;

	// Token: 0x04000DBE RID: 3518
	private ModifierVolume.ChildModifierValues m_childModifierValues;

	// Token: 0x04000DBF RID: 3519
	private ModifierVolume.ChildModifierValues m_lastAppliedChildModifierValues;

	// Token: 0x04000DC0 RID: 3520
	private List<ModifierVolume.ChildRendererInfo> m_hChildRendererInfo = new List<ModifierVolume.ChildRendererInfo>();

	// Token: 0x04000DC1 RID: 3521
	private List<ModifierVolume.ChildTransformInfo> m_hChildTransformInfo = new List<ModifierVolume.ChildTransformInfo>();

	// Token: 0x02000346 RID: 838
	public struct ModifierValues
	{
		// Token: 0x06001DD9 RID: 7641 RVA: 0x000ED8FE File Offset: 0x000EBAFE
		public void LerpTowards(ref ModifierVolume.ModifierValues modifier, float fLerpValue)
		{
			this.additiveLightRotation = SGVector3Helpers.LerpAngle(this.additiveLightRotation, modifier.additiveLightRotation, fLerpValue);
		}

		// Token: 0x04002677 RID: 9847
		public Vector3 additiveLightRotation;
	}

	// Token: 0x02000347 RID: 839
	private struct ChildModifierValues
	{
		// Token: 0x06001DDA RID: 7642 RVA: 0x000ED918 File Offset: 0x000EBB18
		public void LerpTowards(ref ModifierVolume.ChildModifierValues modifiers, float fLerpValue)
		{
			this.m_fAlphaScaler = Mathf.Lerp(this.m_fAlphaScaler, modifiers.m_fAlphaScaler, fLerpValue);
			this.m_vTranslation = Vector3.Lerp(this.m_vTranslation, modifiers.m_vTranslation, fLerpValue);
			this.m_vRotation = Vector3.Lerp(this.m_vRotation, modifiers.m_vRotation, fLerpValue);
			this.m_vScale = Vector3.Lerp(this.m_vScale, modifiers.m_vScale, fLerpValue);
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x000ED988 File Offset: 0x000EBB88
		public bool Compare(ref ModifierVolume.ChildModifierValues other)
		{
			return Mathf.Abs(other.m_fAlphaScaler - this.m_fAlphaScaler) < 0.0001f && Mathf.Abs(Vector3.Distance(other.m_vTranslation, this.m_vTranslation)) < 0.001f && Mathf.Abs(Vector3.Distance(other.m_vRotation, this.m_vRotation)) < 0.001f && Mathf.Abs(Vector3.Distance(other.m_vScale, this.m_vScale)) < 0.001f;
		}

		// Token: 0x04002678 RID: 9848
		public float m_fAlphaScaler;

		// Token: 0x04002679 RID: 9849
		public Vector3 m_vTranslation;

		// Token: 0x0400267A RID: 9850
		public Vector3 m_vRotation;

		// Token: 0x0400267B RID: 9851
		public Vector3 m_vScale;
	}

	// Token: 0x02000348 RID: 840
	public enum ModifierTypes
	{
		// Token: 0x0400267D RID: 9853
		None,
		// Token: 0x0400267E RID: 9854
		LightDirection,
		// Token: 0x0400267F RID: 9855
		ChildAlphaScaler,
		// Token: 0x04002680 RID: 9856
		ChildTransform = 4,
		// Token: 0x04002681 RID: 9857
		MoveTransform = 8
	}

	// Token: 0x02000349 RID: 841
	[Serializable]
	public class ModifyTransform
	{
		// Token: 0x06001DDC RID: 7644 RVA: 0x000EDA08 File Offset: 0x000EBC08
		public ModifierVolume_TransformTarget Init()
		{
			if (this.moveTransform != null && this.moveTransformTo != null)
			{
				this.m_hTransformTarget = this.moveTransform.GetOrAddComponent<ModifierVolume_TransformTarget>();
				this.m_nTransformTargetIndex = this.m_hTransformTarget.AddModifier();
			}
			return this.m_hTransformTarget;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x000EDA59 File Offset: 0x000EBC59
		public void Apply(float fLerp)
		{
			if (this.m_nTransformTargetIndex != -1)
			{
				this.m_hTransformTarget.SetModifierValue(this.m_nTransformTargetIndex, this.moveTransformTo.position, fLerp);
			}
		}

		// Token: 0x04002682 RID: 9858
		private ModifierVolume_TransformTarget m_hTransformTarget;

		// Token: 0x04002683 RID: 9859
		public Transform moveTransform;

		// Token: 0x04002684 RID: 9860
		public Transform moveTransformTo;

		// Token: 0x04002685 RID: 9861
		private int m_nTransformTargetIndex = -1;
	}

	// Token: 0x0200034A RID: 842
	private class ChildRendererInfo
	{
		// Token: 0x04002686 RID: 9862
		public ModifierVolume.ModifierTypes m_nActiveModifer;

		// Token: 0x04002687 RID: 9863
		public Renderer m_hRenderer;

		// Token: 0x04002688 RID: 9864
		public RendererMaterialProperties m_hRendererMaterialProperties;

		// Token: 0x04002689 RID: 9865
		public Material m_hMaterial;

		// Token: 0x0400268A RID: 9866
		public int m_nMaterialIndex;
	}

	// Token: 0x0200034B RID: 843
	private class ChildTransformInfo
	{
		// Token: 0x06001DE0 RID: 7648 RVA: 0x000EDA98 File Offset: 0x000EBC98
		public ChildTransformInfo(Transform hTransform)
		{
			this.m_hTransform = hTransform;
			this.m_vDefaultPosition = this.m_hTransform.localPosition;
			this.m_qDefaultRotation = this.m_hTransform.localRotation;
			this.m_vDefaultScale = this.m_hTransform.localScale;
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x000EDAE8 File Offset: 0x000EBCE8
		public void ApplyModifierValues(ref ModifierVolume.ChildModifierValues modifierValues)
		{
			this.m_hTransform.localPosition = this.m_vDefaultPosition + this.m_qDefaultRotation * modifierValues.m_vTranslation;
			this.m_hTransform.localRotation = this.m_qDefaultRotation * Quaternion.Euler(modifierValues.m_vRotation);
			this.m_hTransform.localScale = this.m_vDefaultScale + modifierValues.m_vScale;
		}

		// Token: 0x0400268B RID: 9867
		public Transform m_hTransform;

		// Token: 0x0400268C RID: 9868
		public Vector3 m_vDefaultPosition;

		// Token: 0x0400268D RID: 9869
		public Quaternion m_qDefaultRotation;

		// Token: 0x0400268E RID: 9870
		public Vector3 m_vDefaultScale;
	}
}
