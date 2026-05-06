using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200018D RID: 397
public class UIElement_EventTriggerInteract : UIElement
{
	// Token: 0x06001418 RID: 5144 RVA: 0x000A9134 File Offset: 0x000A7334
	public override void Init(SGGameUI.Category hParentCategory)
	{
		base.Init(hParentCategory);
		if (this.renderPrefab != null)
		{
			List<Renderer> l_hRendererList = SGHelpers.SharedLists.l_hRendererList;
			l_hRendererList.Clear();
			this.renderPrefab.GetComponentsInChildren<Renderer>(l_hRendererList);
			int i = 0;
			int count = l_hRendererList.Count;
			while (i < count)
			{
				Renderer renderer = l_hRendererList[i];
				MeshFilter meshFilter;
				if (renderer.TryGetComponent<MeshFilter>(out meshFilter) && meshFilter.sharedMesh != null && renderer.sharedMaterial != null)
				{
					UIElement_EventTriggerInteract.RenderInfo renderInfo = default(UIElement_EventTriggerInteract.RenderInfo);
					renderInfo.m_hMaterial = renderer.sharedMaterial;
					renderInfo.m_hMesh = meshFilter.sharedMesh;
					renderInfo.m_mTransform = meshFilter.transform;
					RendererMaterialProperties rendererMaterialProperties;
					if (renderer.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties))
					{
						renderInfo.m_hMaterialProperties = rendererMaterialProperties.materialProperties;
					}
					this.m_hRenderInfo.Add(renderInfo);
				}
				i++;
			}
			l_hRendererList.Clear();
		}
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x000A9215 File Offset: 0x000A7415
	public override bool WantsEarlyUpdate()
	{
		return true;
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x000A9218 File Offset: 0x000A7418
	public override void EarlyUpdateElement(float fDeltaTime)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		bool flag = FuzzyGameState.LoreleiState.l_hLoreleiInput.GetAction(LoreleiInput.Action.Interact);
		if (this.m_fAnimationTime < this.initialInputBlock)
		{
			flag = false;
		}
		FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Shoot);
		FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Interact);
		FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.DialogConfirm);
		FuzzyGameState.LoreleiState.l_hLoreleiInput.ResetAnalogInput();
		this.m_fAnimationTime += fDeltaTime;
		if (flag)
		{
			this.m_fAnimationTime = 0f;
			this.SetVisible(false);
			if (this.triggerInteract != null)
			{
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.SetPendingInteract(this.triggerInteract, false);
			}
		}
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x000A92BC File Offset: 0x000A74BC
	public override void OnResetUI()
	{
		this.m_fAnimationTime = 0f;
		this.SetVisible(false);
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x000A92D0 File Offset: 0x000A74D0
	private void OnDisable()
	{
		SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x000A92E0 File Offset: 0x000A74E0
	private void RefreshString()
	{
		if (this.textPreset == null || string.IsNullOrEmpty(this.text))
		{
			SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
			return;
		}
		Matrix4x4 matrix4x = base.transform.localToWorldMatrix;
		UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.GetViewResolutionInfo(true, base.GetParentView());
		float num = viewResolutionInfo.m_fWidth;
		float num2 = viewResolutionInfo.m_fHeight;
		SGGlyphCache.FontScaling fontScaling = base.GetFontScaling();
		float num3 = this.m_fResolutionScaler;
		if (this.renderTextOverView)
		{
			if (this.autoScaleContent)
			{
				matrix4x = this.m_hCategory.m_hOverViewGameViewTransform.localToWorldMatrix;
			}
			else
			{
				matrix4x = Matrix4x4.Translate(new Vector3(0f, 0f, 1f + (float)this.depth));
			}
			fontScaling = SGGlyphCache.FontScaling.GameViewScreenSize;
			num = viewResolutionInfo.m_fOverViewWidth;
			num2 = viewResolutionInfo.m_fOverViewHeight;
			num3 = base.GetViewResolutionInfo().m_fOverViewResolutionScaler;
		}
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
		}
		if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hGlyphString, this.text, this.textPreset, num, fontScaling))
		{
			this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
			this.m_hGlyphString.Apply(false);
		}
		Vector3 zero = Vector3.zero;
		SGAlignmentVertical textAligmentV = this.textPreset.textAligmentV;
		if (textAligmentV != SGAlignmentVertical.Top)
		{
			if (textAligmentV == SGAlignmentVertical.Bottom)
			{
				zero.y = -(num2 * 0.8f) * 0.5f;
			}
		}
		else
		{
			zero.y = num2 * 0.8f * 0.5f;
		}
		zero.x = Mathf.Floor(zero.x * num3);
		zero.y = Mathf.Floor(zero.y * num3);
		SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref matrix4x, zero);
		this.m_hGlyphString.UpdateWorldTransform(ref matrix4x);
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x000A9490 File Offset: 0x000A7690
	protected override void DrawInCommandBuffer_Internal(UIElementsRenderer.CommandBufferInfo hCommandBufferInfo)
	{
		CommandBuffer commandBuffer = hCommandBufferInfo.GetCommandBuffer();
		this.RefreshString();
		Matrix4x4 matrix4x = base.transform.localToWorldMatrix * Matrix4x4.TRS(new Vector3(0f, 0f, 500f), Quaternion.Euler(0f, this.m_fAnimationTime * this.rotationSpeed, 0f), Vector3.one * (this.m_fResolutionScaler * this.scaleCurve.ExtEvaluateNormalized(this.scaleTime, this.m_fAnimationTime)));
		GlobalKeyword globalKeyword = new GlobalKeyword("DIRECTIONAL");
		Vector3 vector = Quaternion.Euler(this.lightDir) * Vector3.forward;
		Vector4 vector2 = new Vector4(vector.x, vector.y, vector.z, 1f);
		commandBuffer.SetKeyword(in globalKeyword, true);
		commandBuffer.SetGlobalVector("_WorldSpaceLightPos0", vector2);
		commandBuffer.SetGlobalColor("_LightColor0", this.lightColor);
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		int i = 0;
		int count = this.m_hRenderInfo.Count;
		while (i < count)
		{
			shared.Clear();
			UIElement_EventTriggerInteract.RenderInfo renderInfo = this.m_hRenderInfo[i];
			if (renderInfo.m_hMaterialProperties != null)
			{
				renderInfo.m_hMaterialProperties.ApplyToBlock(shared, renderInfo.m_hMaterial);
			}
			commandBuffer.DrawMesh(renderInfo.m_hMesh, matrix4x * renderInfo.m_mTransform.localToWorldMatrix, renderInfo.m_hMaterial, 0, 0, shared);
			i++;
		}
		shared.Clear();
		commandBuffer.SetKeyword(in globalKeyword, false);
		if (this.m_hGlyphString != null)
		{
			CommandBuffer commandBuffer2 = commandBuffer;
			if (this.renderTextOverView)
			{
				commandBuffer2 = hCommandBufferInfo.GetUIElementsRenderer().GetCommandBuffer(base.GetParentView(), UIElement.RenderQueue.OverViewBeforeTransition).GetCommandBuffer();
			}
			this.m_hGlyphString.DrawInCommandBuffer(commandBuffer2, 0, Mathf.Min(this.m_hGlyphString.GetNumCharacters(), Mathf.FloorToInt(this.m_fAnimationTime / this.textPreset.printPerCharacterTime)));
		}
	}

	// Token: 0x04001861 RID: 6241
	public Interact triggerInteract;

	// Token: 0x04001862 RID: 6242
	public GameObject renderPrefab;

	// Token: 0x04001863 RID: 6243
	public Vector3 lightDir = new Vector3(-25f, 125f, 0f);

	// Token: 0x04001864 RID: 6244
	public Color lightColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04001865 RID: 6245
	public bool renderTextOverView = true;

	// Token: 0x04001866 RID: 6246
	public string text;

	// Token: 0x04001867 RID: 6247
	public TextPreset textPreset;

	// Token: 0x04001868 RID: 6248
	public float initialInputBlock = 1f;

	// Token: 0x04001869 RID: 6249
	public float scaleTime = 1f;

	// Token: 0x0400186A RID: 6250
	[CopyableAnimCurve]
	public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x0400186B RID: 6251
	public float rotationSpeed = 180f;

	// Token: 0x0400186C RID: 6252
	private List<UIElement_EventTriggerInteract.RenderInfo> m_hRenderInfo = new List<UIElement_EventTriggerInteract.RenderInfo>(4);

	// Token: 0x0400186D RID: 6253
	private SGGlyphString m_hGlyphString;

	// Token: 0x0400186E RID: 6254
	private float m_fAnimationTime;

	// Token: 0x02000447 RID: 1095
	private struct RenderInfo
	{
		// Token: 0x04002B2B RID: 11051
		public Mesh m_hMesh;

		// Token: 0x04002B2C RID: 11052
		public Material m_hMaterial;

		// Token: 0x04002B2D RID: 11053
		public Transform m_mTransform;

		// Token: 0x04002B2E RID: 11054
		public MaterialProperties m_hMaterialProperties;
	}
}
