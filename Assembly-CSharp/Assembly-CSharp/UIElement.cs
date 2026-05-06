using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000186 RID: 390
[DisallowMultipleComponent]
public class UIElement : MonoBehaviour
{
	// Token: 0x06001357 RID: 4951 RVA: 0x000A3400 File Offset: 0x000A1600
	public static bool IsOverViewRenderQueue(UIElement.RenderQueue nRenderQueue)
	{
		return nRenderQueue == UIElement.RenderQueue.OverViewBeforeTransition || nRenderQueue == UIElement.RenderQueue.OverViewAfterTransition;
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x000A340C File Offset: 0x000A160C
	public virtual void OnResetUI()
	{
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x000A340E File Offset: 0x000A160E
	public virtual bool WantsEarlyUpdate()
	{
		return false;
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x000A3411 File Offset: 0x000A1611
	public virtual void EarlyUpdateElement(float fDeltaTime)
	{
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x000A3413 File Offset: 0x000A1613
	public virtual bool WantsUpdateElement()
	{
		return false;
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x000A3416 File Offset: 0x000A1616
	public virtual void UpdateElement(float fDeltaTime)
	{
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x000A3418 File Offset: 0x000A1618
	public virtual void PreDrawUpdate()
	{
		if (this.m_bUseWorldPos)
		{
			this.UpdatePositionFromWorldPos();
		}
		this.m_mLocalToWorldMatrix = base.transform.localToWorldMatrix;
		if (UIElement.IsOverViewRenderQueue(this.GetRenderQueue()))
		{
			this.m_fResolutionScaler = this.GetViewResolutionInfo().m_fOverViewResolutionScaler;
			return;
		}
		this.m_fResolutionScaler = this.GetViewResolutionInfo().m_fResolutionScaler;
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x000A3474 File Offset: 0x000A1674
	protected void SetupRenderingForUIMode(UIElement.UIRenderMode nRenderMode)
	{
		switch (nRenderMode)
		{
		case UIElement.UIRenderMode.Default:
			this.SetParentViewOverride(false, this.parentView);
			this.SetRenderQueueOverride(false, UIElement.RenderQueue.InViewBeforePostEffects);
			return;
		case UIElement.UIRenderMode.InViewBeforePostEffects:
		case UIElement.UIRenderMode.InViewAfterPostEffects:
			this.SetRenderQueueOverride(true, (nRenderMode == UIElement.UIRenderMode.InViewBeforePostEffects) ? UIElement.RenderQueue.InViewBeforePostEffects : UIElement.RenderQueue.InViewAfterPostEffects);
			return;
		case UIElement.UIRenderMode.OverViewBeforeTransition:
			this.SetRenderQueueOverride(true, UIElement.RenderQueue.OverViewBeforeTransition);
			return;
		case UIElement.UIRenderMode.OverViewAfterTransition:
			this.SetRenderQueueOverride(true, UIElement.RenderQueue.OverViewAfterTransition);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x000A34D3 File Offset: 0x000A16D3
	public static UIElement.ViewResolutionInfo GetViewResolutionInfo(bool bAutoScale, UIElement.View nView)
	{
		if (!bAutoScale)
		{
			return UIElement.l_hViewResolutionInfoRaw[(int)nView];
		}
		return UIElement.l_hViewResolutionInfo[(int)nView];
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x000A34E7 File Offset: 0x000A16E7
	public UIElement.ViewResolutionInfo GetViewResolutionInfo()
	{
		return UIElement.GetViewResolutionInfo(this.autoScaleContent, this.GetParentView());
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x000A34FC File Offset: 0x000A16FC
	protected static void GetViewResolutionInfo(SGDeviceSpecific hDeviceSpecific, UIElement.View nView, ref UIElement.ViewResolutionInfo hInfo)
	{
		hInfo.m_fWidth = (float)hDeviceSpecific.UI_SCREEN_WIDTH;
		hInfo.m_fHeight = (float)hDeviceSpecific.UI_SCREEN_HEIGHT;
		hInfo.m_fOffsetScaler = (hInfo.m_fResolutionScaler = hDeviceSpecific.UI_SCREEN_RESOLUTION_SCALER);
		hInfo.m_fOverViewWidth = hInfo.m_fWidth;
		hInfo.m_fOverViewHeight = hInfo.m_fHeight;
		hInfo.m_fOverViewOffsetScaler = hInfo.m_fOffsetScaler;
		hInfo.m_fOverViewResolutionScaler = hInfo.m_fResolutionScaler;
		if (nView != UIElement.View.GameView)
		{
			if (nView == UIElement.View.MiniView)
			{
				hInfo.m_fWidth = (float)hDeviceSpecific.MINIVIEW_WIDTH;
				hInfo.m_fHeight = (float)hDeviceSpecific.MINIVIEW_HEIGHT;
				hInfo.m_fOffsetScaler = (hInfo.m_fResolutionScaler = hDeviceSpecific.MINI_VIEW_UI_RESOLUTION_SCALER);
				hInfo.m_fOverViewWidth = hInfo.m_fWidth;
				hInfo.m_fOverViewHeight = hInfo.m_fHeight;
				hInfo.m_fOverViewOffsetScaler = hInfo.m_fOffsetScaler;
				hInfo.m_fOverViewResolutionScaler = hInfo.m_fResolutionScaler;
				return;
			}
		}
		else
		{
			hInfo.m_fWidth = (float)hDeviceSpecific.GAMEVIEW_RENDER_WIDTH;
			hInfo.m_fHeight = (float)hDeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
			hInfo.m_fOffsetScaler = (hInfo.m_fResolutionScaler = hDeviceSpecific.GAMEVIEW_RESOLUTION_SCALER);
			hInfo.m_fOverViewWidth = (float)hDeviceSpecific.GAMEVIEW_WIDTH;
			hInfo.m_fOverViewHeight = (float)hDeviceSpecific.GAMEVIEW_HEIGHT;
			hInfo.m_fOverViewOffsetScaler = (hInfo.m_fOverViewResolutionScaler = (float)hDeviceSpecific.GAMEVIEW_HEIGHT / 1080f);
		}
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x000A3658 File Offset: 0x000A1858
	public static int Sorter(UIElement a, UIElement b)
	{
		if (a.depth < b.depth)
		{
			return 1;
		}
		if (a.depth > b.depth)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x000A367B File Offset: 0x000A187B
	public UIElement.RenderQueue GetRenderQueue()
	{
		if (!this.m_bUseRenderQueueOverride)
		{
			return this.renderQueue;
		}
		return this.m_nRenderQueueOverride;
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x000A3692 File Offset: 0x000A1892
	public void SetRenderQueueOverride(bool bEnableOverride, UIElement.RenderQueue nQueueOverride)
	{
		UIElement.RenderQueue renderQueue = this.GetRenderQueue();
		this.m_nRenderQueueOverride = nQueueOverride;
		this.m_bUseRenderQueueOverride = bEnableOverride;
		if (renderQueue != this.GetRenderQueue())
		{
			this.RecalculateTransform(true, true);
		}
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x000A36B8 File Offset: 0x000A18B8
	public UIElement.View GetParentView()
	{
		if (!this.m_bUseParentViewOverride)
		{
			return this.parentView;
		}
		return this.m_nParentViewOverride;
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x000A36CF File Offset: 0x000A18CF
	public void SetParentViewOverride(bool bEnableOverride, UIElement.View nViewOverride)
	{
		UIElement.View view = this.GetParentView();
		this.m_bUseParentViewOverride = bEnableOverride;
		this.m_nParentViewOverride = nViewOverride;
		if (view != this.GetParentView())
		{
			this.RecalculateTransform(true, true);
		}
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x000A36F8 File Offset: 0x000A18F8
	public void SetLayer(int nLayer)
	{
		base.gameObject.layer = nLayer;
		int i = 0;
		int count = this.m_hRenderers.Count;
		while (i < count)
		{
			this.m_hRenderers[i].gameObject.layer = nLayer;
			i++;
		}
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x000A3740 File Offset: 0x000A1940
	private void UpdatePositionFromWorldPos()
	{
		Vector3 vector;
		if (SGHelpers.CameraUtils.WorldToViewport(this.m_hWorldPosCamera, this.m_vWorldPos, out vector))
		{
			UIElement.ViewResolutionInfo viewResolutionInfo = this.GetViewResolutionInfo();
			float num = viewResolutionInfo.m_fWidth * vector.x;
			float num2 = viewResolutionInfo.m_fHeight * vector.y;
			this.SetOffsets(num, num2, 0f, 0f);
		}
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x000A3798 File Offset: 0x000A1998
	public void SetDepth(int nDepth)
	{
		Vector3 localPosition = this.m_hTransform.localPosition;
		this.depth = nDepth;
		localPosition.z = (float)nDepth;
		this.m_hTransform.localPosition = localPosition;
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x000A37CF File Offset: 0x000A19CF
	public void SetAnimationOffset(Vector2 vAnimationOffset)
	{
		this.m_vAnimationOffset = vAnimationOffset;
		if (!this.m_bUseWorldPos)
		{
			this.RecalculateTransform(true, true);
		}
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x000A37E8 File Offset: 0x000A19E8
	public void SetAnimationOffsetX(float fOffset)
	{
		this.m_vAnimationOffset.x = fOffset;
		if (!this.m_bUseWorldPos)
		{
			this.RecalculateTransform(true, true);
		}
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x000A3806 File Offset: 0x000A1A06
	public void SetAnimationOffsetY(float fOffset)
	{
		this.m_vAnimationOffset.y = fOffset;
		if (!this.m_bUseWorldPos)
		{
			this.RecalculateTransform(true, true);
		}
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x000A3824 File Offset: 0x000A1A24
	public void SetPositionFrom3D(Vector3 vWorldPos, Camera hCamera, float fAnimationOffsetX = 0f, float fAnimationOffsetY = 0f)
	{
		this.vAlign = UIElement.VAlign.Bottom;
		this.hAlign = UIElement.HAlign.Left;
		this.m_vWorldPos = vWorldPos;
		this.m_vAnimationOffset.x = fAnimationOffsetX;
		this.m_vAnimationOffset.y = fAnimationOffsetY;
		this.m_hWorldPosCamera = hCamera;
		this.m_bUseWorldPos = true;
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x000A3862 File Offset: 0x000A1A62
	public void SetWorldPosCamera(Camera hCamera)
	{
		this.m_hWorldPosCamera = hCamera;
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x000A386B File Offset: 0x000A1A6B
	public void Clear3DPosition()
	{
		this.m_bUseWorldPos = false;
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06001370 RID: 4976 RVA: 0x000A3874 File Offset: 0x000A1A74
	public float ElementOffsetX
	{
		get
		{
			return this.offsetX;
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x06001371 RID: 4977 RVA: 0x000A387C File Offset: 0x000A1A7C
	public float ElementOffsetY
	{
		get
		{
			return this.offsetY;
		}
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x000A3884 File Offset: 0x000A1A84
	public Vector2 GetOffset()
	{
		return new Vector2(this.offsetX, this.offsetY);
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x000A3897 File Offset: 0x000A1A97
	public void SetOffset(float fOffsetX, float fOffsetY)
	{
		this.offsetX = fOffsetX;
		this.offsetY = fOffsetY;
		this.RecalculateTransform(true, true);
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x000A38AF File Offset: 0x000A1AAF
	public void SetOffset(Vector2 vOffsets)
	{
		this.offsetX = vOffsets.x;
		this.offsetY = vOffsets.y;
		this.RecalculateTransform(true, true);
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x000A38D1 File Offset: 0x000A1AD1
	public void SetOffset(Vector2 vOffsets, Vector2 vAnimationOffset)
	{
		this.offsetX = vOffsets.x;
		this.offsetY = vOffsets.y;
		this.m_vAnimationOffset = vAnimationOffset;
		this.RecalculateTransform(true, true);
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x000A38FA File Offset: 0x000A1AFA
	public void GetOffsets(out float fOffsetX, out float fOffsetY)
	{
		fOffsetX = this.offsetX;
		fOffsetY = this.offsetY;
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x000A390C File Offset: 0x000A1B0C
	public void SetOffsets(float fOffsetX, float fOffsetY, float fAnimationOffsetX = 0f, float fAnimationOffsetY = 0f)
	{
		this.offsetX = fOffsetX;
		this.offsetY = fOffsetY;
		this.m_vAnimationOffset.x = fAnimationOffsetX;
		this.m_vAnimationOffset.y = fAnimationOffsetY;
		this.RecalculateTransform(true, true);
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x000A393D File Offset: 0x000A1B3D
	public SGGameUI.Category GetParentCategory()
	{
		return this.m_hCategory;
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x000A3948 File Offset: 0x000A1B48
	public virtual void Init(SGGameUI.Category hParentCategory)
	{
		if (!UIElement.l_bHasInitializedResolutionInfo)
		{
			UIElement.OnResolutionChanged(SGFW.DeviceSpecific);
			UIElement.l_bHasInitializedResolutionInfo = true;
		}
		RendererMaterialProperties rendererMaterialProperties;
		if (base.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties))
		{
			rendererMaterialProperties.SetAttachedToUIElement(true);
		}
		this.m_hCategory = hParentCategory;
		this.m_hTransform = base.transform;
		this.m_hTransform.SetParent(hParentCategory.GetParent(this.GetParentView(), this.GetRenderQueue(), this.autoScaleContent), false);
		this.m_vInitialScale = this.m_hTransform.localScale;
		this.m_qInitialRotation = this.m_hTransform.localRotation;
		this.m_nElementType = UIElement.ElementType.Default;
		base.GetComponentsInChildren<Renderer>(true, this.m_hRenderers);
		if (base.TryGetComponent<TextMesh>(out this.m_hTextMesh))
		{
			this.m_nElementType = UIElement.ElementType.TextMesh;
		}
		this.RecalculateTransform(true, true);
		if (this.ambience != 1f)
		{
			this.OnAmbienceChanged();
		}
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x000A3A1A File Offset: 0x000A1C1A
	public virtual void SetDocument(DocumentAsset hDocumentAsset)
	{
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x000A3A1C File Offset: 0x000A1C1C
	public virtual void SetText(string sText)
	{
		if (this.m_nElementType == UIElement.ElementType.TextMesh)
		{
			this.m_hTextMesh.text = sText;
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x000A3A34 File Offset: 0x000A1C34
	public SGGlyphCache.FontScaling GetFontScaling()
	{
		UIElement.View view = this.GetParentView();
		if (view == UIElement.View.Screen)
		{
			return SGGlyphCache.FontScaling.ScreenResolution;
		}
		if (view == UIElement.View.MiniView)
		{
			return SGGlyphCache.FontScaling.GameViewResolution;
		}
		UIElement.RenderQueue renderQueue = this.GetRenderQueue();
		if (renderQueue - UIElement.RenderQueue.OverViewBeforeTransition <= 1)
		{
			return SGGlyphCache.FontScaling.GameViewScreenSize;
		}
		return SGGlyphCache.FontScaling.GameViewResolution;
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x000A3A65 File Offset: 0x000A1C65
	public virtual void SetTextPresetOverride(TextPreset hTextPreset)
	{
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x000A3A67 File Offset: 0x000A1C67
	public void DrawInCommandBuffer(UIElementsRenderer hUIElementsRenderer)
	{
		this.DrawInCommandBuffer_Internal(hUIElementsRenderer.GetCommandBuffer(this.GetParentView(), this.GetRenderQueue()));
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x000A3A81 File Offset: 0x000A1C81
	protected virtual void DrawInCommandBuffer_Internal(UIElementsRenderer.CommandBufferInfo hCommandBufferInfo)
	{
		this.DrawInCommandBuffer_Internal(hCommandBufferInfo.GetCommandBuffer());
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x000A3A90 File Offset: 0x000A1C90
	protected virtual void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		int i = 0;
		int count = this.m_hRenderers.Count;
		while (i < count)
		{
			Renderer renderer = this.m_hRenderers[i];
			if (renderer != null && renderer.gameObject.activeInHierarchy && renderer.enabled && renderer.sharedMaterial != null)
			{
				hCommandBuffer.DrawRenderer(renderer, renderer.sharedMaterial, 0, 0);
			}
			i++;
		}
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x000A3B00 File Offset: 0x000A1D00
	public static void OnResolutionChanged(SGDeviceSpecific hDeviceSpecific)
	{
		int i = 0;
		int num = UIElement.l_hViewResolutionInfoRaw.Length;
		while (i < num)
		{
			UIElement.GetViewResolutionInfo(hDeviceSpecific, (UIElement.View)i, ref UIElement.l_hViewResolutionInfoRaw[i]);
			i++;
		}
		int j = 0;
		int num2 = UIElement.l_hViewResolutionInfo.Length;
		while (j < num2)
		{
			UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.l_hViewResolutionInfoRaw[j];
			UIElement.ViewResolutionInfo viewResolutionInfo2 = UIElement.l_hViewResolutionInfo[j];
			viewResolutionInfo2.m_fHeight = 1080f;
			viewResolutionInfo2.m_fWidth = 1080f * (viewResolutionInfo.m_fWidth / viewResolutionInfo.m_fHeight);
			viewResolutionInfo2.m_fOverViewHeight = 1080f;
			viewResolutionInfo2.m_fOverViewWidth = 1080f * (viewResolutionInfo.m_fOverViewWidth / viewResolutionInfo.m_fOverViewHeight);
			viewResolutionInfo2.m_fOffsetScaler = (viewResolutionInfo2.m_fResolutionScaler = 1f);
			viewResolutionInfo2.m_fOverViewOffsetScaler = (viewResolutionInfo2.m_fOverViewResolutionScaler = 1f);
			j++;
		}
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x000A3BD4 File Offset: 0x000A1DD4
	private void CalculateTransformX(UIElement.ViewResolutionInfo hViewInfo, ref Vector3 vPosition)
	{
		float num = hViewInfo.m_fWidth;
		float num2 = hViewInfo.m_fOffsetScaler;
		if (UIElement.IsOverViewRenderQueue(this.GetRenderQueue()))
		{
			num = hViewInfo.m_fOverViewWidth;
			num2 = hViewInfo.m_fOverViewOffsetScaler;
		}
		switch (this.hAlign)
		{
		case UIElement.HAlign.Center:
			vPosition.x = 0f;
			break;
		case UIElement.HAlign.Left:
			vPosition.x = -num * 0.5f;
			break;
		case UIElement.HAlign.Right:
			vPosition.x = num * 0.5f;
			break;
		}
		vPosition.x = Mathf.Floor(vPosition.x + this.offsetX * num2) + this.m_vAnimationOffset.x * num2;
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x000A3C78 File Offset: 0x000A1E78
	private void CalculateTransformY(UIElement.ViewResolutionInfo hViewInfo, ref Vector3 vPosition)
	{
		float num = hViewInfo.m_fHeight;
		float num2 = hViewInfo.m_fOffsetScaler;
		if (UIElement.IsOverViewRenderQueue(this.GetRenderQueue()))
		{
			num = hViewInfo.m_fOverViewHeight;
			num2 = hViewInfo.m_fOverViewOffsetScaler;
		}
		switch (this.vAlign)
		{
		case UIElement.VAlign.Center:
			vPosition.y = 0f;
			break;
		case UIElement.VAlign.Top:
			vPosition.y = num * 0.5f;
			break;
		case UIElement.VAlign.Bottom:
			vPosition.y = -num * 0.5f;
			break;
		}
		vPosition.y = Mathf.Floor(vPosition.y + this.offsetY * num2) + this.m_vAnimationOffset.y * num2;
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x000A3D1C File Offset: 0x000A1F1C
	public void UpdateViewParent()
	{
		UIElement.View view = this.GetParentView();
		UIElement.RenderQueue renderQueue = this.GetRenderQueue();
		if (view != this.m_nLastView || this.m_bLastAutoScaleContent != this.autoScaleContent || renderQueue != this.m_nLastRenderQueue)
		{
			this.m_nLastView = view;
			this.m_bLastAutoScaleContent = this.autoScaleContent;
			this.m_nLastRenderQueue = renderQueue;
			this.m_hTransform.SetParent(this.m_hCategory.GetParent(view, renderQueue, this.autoScaleContent), false);
		}
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x000A3D90 File Offset: 0x000A1F90
	public void RecalculateTransform(bool bX = true, bool bY = true)
	{
		if (this.m_hTransform == null)
		{
			return;
		}
		this.UpdateViewParent();
		UIElement.ViewResolutionInfo viewResolutionInfo = this.GetViewResolutionInfo();
		if (bX || bY)
		{
			Vector3 localPosition = this.m_hTransform.localPosition;
			if (bX)
			{
				this.CalculateTransformX(viewResolutionInfo, ref localPosition);
			}
			if (bY)
			{
				this.CalculateTransformY(viewResolutionInfo, ref localPosition);
			}
			localPosition.z = (float)this.depth;
			this.m_hTransform.localPosition = localPosition;
		}
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x000A3DFC File Offset: 0x000A1FFC
	public bool IsVisible()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (this.depth <= 0 || this.m_fAlphaScaler * (this.m_fBaseAlpha + this.m_fAdditiveAlpha) <= 0f)
		{
			return false;
		}
		if (this.m_bUseWorldPos && this.m_hWorldPosCamera == null)
		{
			return false;
		}
		if (this.aspectVisibility != SGGameUI.AspectVisibility.All && this.parentView != UIElement.View.MiniView)
		{
			UIElement.RenderQueue renderQueue = this.GetRenderQueue();
			if ((renderQueue == UIElement.RenderQueue.OverViewAfterTransition || renderQueue == UIElement.RenderQueue.OverViewBeforeTransition) && this.aspectVisibility != SGGameUI.AspectVisibility.Wide)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x000A3E82 File Offset: 0x000A2082
	public void SetBaseAlpha(float fAlpha)
	{
		float num = (this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler;
		this.m_fBaseAlpha = fAlpha;
		if (num != (this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler)
		{
			this.OnAlphaChanged();
		}
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x000A3EBB File Offset: 0x000A20BB
	public float GetBaseAlpha()
	{
		return this.m_fBaseAlpha;
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x000A3EC3 File Offset: 0x000A20C3
	public void SetAlphaScaler(float fAlphaScaler)
	{
		float num = (this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler;
		this.m_fAlphaScaler = fAlphaScaler;
		if (num != (this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler)
		{
			this.OnAlphaChanged();
		}
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x000A3EFC File Offset: 0x000A20FC
	public void SetAdditiveAlpha(float fAdditiveAlpha)
	{
		float num = (this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler;
		this.m_fAdditiveAlpha = fAdditiveAlpha;
		if (num != (this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler)
		{
			this.OnAlphaChanged();
		}
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x000A3F35 File Offset: 0x000A2135
	public void SetAdditiveAmbience(float fAdditiveAmbience)
	{
		float num = this.ambience + this.m_fAdditiveAmbience;
		this.m_fAdditiveAmbience = fAdditiveAmbience;
		if (num != this.ambience + this.m_fAdditiveAmbience)
		{
			this.OnAmbienceChanged();
		}
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x000A3F60 File Offset: 0x000A2160
	public void SetEmissiveColors(Color cEmissiveColor, Color cEmissiveColor2)
	{
		if (cEmissiveColor == this.m_cEmissiveColor && cEmissiveColor2 == this.m_cEmissiveColor2)
		{
			return;
		}
		this.m_cEmissiveColor = cEmissiveColor;
		this.m_cEmissiveColor2 = cEmissiveColor2;
		this.OnEmissiveColorChanged();
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x000A3F94 File Offset: 0x000A2194
	protected MaterialPropertyBlock GetConfiguredSharedBlock()
	{
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		float num = 1f;
		RendererMaterialProperties rendererMaterialProperties;
		if (base.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties) && rendererMaterialProperties.materialProperties != null)
		{
			num = rendererMaterialProperties.materialProperties.alphaScaler.paramValue;
		}
		shared.SetFloat(SGShaderParam.AlphaScaler, Mathf.Clamp01((this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler * num));
		shared.SetFloat(SGShaderParam.Ambience, Mathf.Max(this.ambience + this.m_fAdditiveAmbience, 0f));
		shared.SetColor(SGShaderParam.EmissiveColor, this.m_cEmissiveColor);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.m_cEmissiveColor2);
		return shared;
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x000A403F File Offset: 0x000A223F
	public void OnRendererMaterialPropertiesApplied()
	{
		this.OnAlphaChanged();
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x000A4048 File Offset: 0x000A2248
	protected virtual void OnAlphaChanged()
	{
		int i = 0;
		int count = this.m_hRenderers.Count;
		while (i < count)
		{
			Renderer renderer = this.m_hRenderers[i];
			MaterialPropertyBlock materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.BeginModify(renderer, 0);
			float num = 1f;
			RendererMaterialProperties rendererMaterialProperties;
			if (renderer.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties) && rendererMaterialProperties.materialProperties != null)
			{
				num = rendererMaterialProperties.materialProperties.alphaScaler.paramValue;
			}
			materialPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, Mathf.Clamp01((this.m_fBaseAlpha + this.m_fAdditiveAlpha) * this.m_fAlphaScaler * num));
			SGHelpers.Rendering.TempMaterialBlock.End();
			i++;
		}
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x000A40DC File Offset: 0x000A22DC
	protected virtual void OnAmbienceChanged()
	{
		int i = 0;
		int count = this.m_hRenderers.Count;
		while (i < count)
		{
			SGHelpers.Rendering.TempMaterialBlock.BeginModify(this.m_hRenderers[i], 0).SetFloat(SGShaderParam.Ambience, Mathf.Max(this.ambience + this.m_fAdditiveAmbience, 0f));
			SGHelpers.Rendering.TempMaterialBlock.End();
			i++;
		}
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x000A413C File Offset: 0x000A233C
	protected virtual void OnEmissiveColorChanged()
	{
		int i = 0;
		int count = this.m_hRenderers.Count;
		while (i < count)
		{
			MaterialPropertyBlock materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.BeginModify(this.m_hRenderers[i], 0);
			materialPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.m_cEmissiveColor);
			materialPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_cEmissiveColor2);
			SGHelpers.Rendering.TempMaterialBlock.End();
			i++;
		}
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x000A4199 File Offset: 0x000A2399
	public virtual void SetVisible(bool bValue)
	{
		base.gameObject.SetActive(bValue);
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x000A41A7 File Offset: 0x000A23A7
	public void SetScalerX(float fScale)
	{
		this.SetScaler(new Vector3(fScale, 1f, 1f));
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x000A41BF File Offset: 0x000A23BF
	public void SetScalerY(float fScale)
	{
		this.SetScaler(new Vector3(1f, fScale, 1f));
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x000A41D7 File Offset: 0x000A23D7
	public void SetScaler(Vector3 vScaling)
	{
		this.m_hTransform.localScale = Vector3.Scale(vScaling, this.m_vInitialScale);
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x000A41F0 File Offset: 0x000A23F0
	public void SetScalerUniform(float fScale)
	{
		this.SetScaler(Vector3.one * fScale);
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x000A4203 File Offset: 0x000A2403
	public void SetRotation(Quaternion qRotation)
	{
		this.m_hTransform.localRotation = qRotation * this.m_qInitialRotation;
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x000A421C File Offset: 0x000A241C
	public void SetRotationZ(float fAngle)
	{
		this.m_hTransform.localRotation = Quaternion.Euler(0f, 0f, fAngle) * this.m_qInitialRotation;
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x000A4244 File Offset: 0x000A2444
	public float GetResolutionScaler()
	{
		return this.m_fResolutionScaler;
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x000A424C File Offset: 0x000A244C
	public Vector3 GetResolutionScaledVector(Vector3 vPosition)
	{
		vPosition.x = Mathf.Floor(vPosition.x * this.m_fResolutionScaler);
		vPosition.y = Mathf.Floor(vPosition.y * this.m_fResolutionScaler);
		vPosition.z = Mathf.Floor(vPosition.z * this.m_fResolutionScaler);
		return vPosition;
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x000A42A8 File Offset: 0x000A24A8
	public Matrix4x4 GetWorldTransform_Translate(Vector3 vPosition)
	{
		vPosition.x = Mathf.Floor(vPosition.x * this.m_fResolutionScaler);
		vPosition.y = Mathf.Floor(vPosition.y * this.m_fResolutionScaler);
		vPosition.z = Mathf.Floor(vPosition.z * this.m_fResolutionScaler);
		return this.m_mLocalToWorldMatrix * Matrix4x4.Translate(vPosition);
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x000A4314 File Offset: 0x000A2514
	public Matrix4x4 GetWorldTransform_TranslateScale(Vector3 vPosition, Vector3 vScale)
	{
		vPosition.x = Mathf.Floor(vPosition.x * this.m_fResolutionScaler);
		vPosition.y = Mathf.Floor(vPosition.y * this.m_fResolutionScaler);
		vPosition.z = Mathf.Floor(vPosition.z * this.m_fResolutionScaler);
		vScale.x *= this.m_fResolutionScaler;
		vScale.y *= this.m_fResolutionScaler;
		vScale.z *= this.m_fResolutionScaler;
		return this.m_mLocalToWorldMatrix * Matrix4x4.TRS(vPosition, Quaternion.identity, vScale);
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x000A43B8 File Offset: 0x000A25B8
	public Matrix4x4 GetWorldTransform(Vector3 vPosition, Quaternion qRotation, Vector3 vScale)
	{
		vPosition.x = Mathf.Floor(vPosition.x * this.m_fResolutionScaler);
		vPosition.y = Mathf.Floor(vPosition.y * this.m_fResolutionScaler);
		vPosition.z = Mathf.Floor(vPosition.z * this.m_fResolutionScaler);
		vScale.x *= this.m_fResolutionScaler;
		vScale.y *= this.m_fResolutionScaler;
		vScale.z *= this.m_fResolutionScaler;
		return this.m_mLocalToWorldMatrix * Matrix4x4.TRS(vPosition, qRotation, vScale);
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x000A4458 File Offset: 0x000A2658
	public Matrix4x4 GetWorldTransform_NoRounding(Vector3 vPosition, Quaternion qRotation, Vector3 vScale)
	{
		vPosition.x *= this.m_fResolutionScaler;
		vPosition.y *= this.m_fResolutionScaler;
		vPosition.z *= this.m_fResolutionScaler;
		vScale.x *= this.m_fResolutionScaler;
		vScale.y *= this.m_fResolutionScaler;
		vScale.z *= this.m_fResolutionScaler;
		return this.m_mLocalToWorldMatrix * Matrix4x4.TRS(vPosition, qRotation, vScale);
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x000A44E0 File Offset: 0x000A26E0
	protected static void DrawPropertyAsImageMesh(CommandBuffer hCommandBuffer, ref Matrix4x4 mParentTransformReadOnly, Material hMaterial, MaterialProperties hProperty, float fPosition, float fWidth, float fHeight, float fAlphaScaler)
	{
		if (hProperty != null && hMaterial != null)
		{
			Vector3 vector = new Vector3(fPosition, 0f, 0f);
			Vector3 vector2 = new Vector3(fWidth, fHeight, 1f);
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			hProperty.ApplyToBlock(shared, hMaterial);
			shared.SetFloat(SGShaderParam.AlphaScaler, fAlphaScaler);
			hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), mParentTransformReadOnly * Matrix4x4.TRS(vector, Quaternion.identity, vector2), hMaterial, 0, 0, shared);
		}
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x000A4564 File Offset: 0x000A2764
	protected static void DrawPropertyAsImageMesh(CommandBuffer hCommandBuffer, ref Matrix4x4 mParentTransformReadOnly, Material hMaterial, MaterialProperties hProperty, float fPosition, float fWidth, float fHeight)
	{
		if (hProperty != null && hMaterial != null)
		{
			Vector3 vector = new Vector3(fPosition, 0f, 0f);
			Vector3 vector2 = new Vector3(fWidth, fHeight, 1f);
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			hProperty.ApplyToBlock(shared, hMaterial);
			hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), mParentTransformReadOnly * Matrix4x4.TRS(vector, Quaternion.identity, vector2), hMaterial, 0, 0, shared);
		}
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x000A45DC File Offset: 0x000A27DC
	protected static void DrawPropertyAsImageMesh(CommandBuffer hCommandBuffer, Matrix4x4 mTransform, Material hMaterial, MaterialProperties hProperty)
	{
		if (hProperty != null && hMaterial != null)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			hProperty.ApplyToBlock(shared, hMaterial);
			hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), mTransform, hMaterial, 0, 0, shared);
		}
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x000A461C File Offset: 0x000A281C
	protected static void DrawPropertyAsImageMesh(CommandBuffer hCommandBuffer, Matrix4x4 mTransform, Material hMaterial, MaterialProperties hProperty, float fAlphaScaler)
	{
		if (hProperty != null && hMaterial != null)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			hProperty.ApplyToBlock(shared, hMaterial);
			shared.SetFloat(SGShaderParam.AlphaScaler, fAlphaScaler);
			hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), mTransform, hMaterial, 0, 0, shared);
		}
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x000A4666 File Offset: 0x000A2866
	protected static void DrawPropertyBlockWithImageMesh(CommandBuffer hCommandBuffer, Matrix4x4 mTransform, Material hMaterial, MaterialPropertyBlock hPropertyBlock)
	{
		if (hPropertyBlock != null && hMaterial != null)
		{
			hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), mTransform, hMaterial, 0, 0, hPropertyBlock);
		}
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x000A4684 File Offset: 0x000A2884
	protected static void DrawPropertyBlockWithMesh(CommandBuffer hCommandBuffer, Mesh hMesh, Matrix4x4 mTransform, Material hMaterial, MaterialPropertyBlock hPropertyBlock)
	{
		if (hPropertyBlock != null && hMaterial != null)
		{
			hCommandBuffer.DrawMesh(hMesh, mTransform, hMaterial, 0, 0, hPropertyBlock);
		}
	}

	// Token: 0x040017E5 RID: 6117
	public static readonly int ViewCount = 3;

	// Token: 0x040017E6 RID: 6118
	[NonSerialized]
	public static UIElement.ViewResolutionInfo[] l_hViewResolutionInfo = SGHelpers.AllocateArrayWithInstances<UIElement.ViewResolutionInfo>(UIElement.ViewCount);

	// Token: 0x040017E7 RID: 6119
	[NonSerialized]
	public static UIElement.ViewResolutionInfo[] l_hViewResolutionInfoRaw = SGHelpers.AllocateArrayWithInstances<UIElement.ViewResolutionInfo>(UIElement.ViewCount);

	// Token: 0x040017E8 RID: 6120
	private static bool l_bHasInitializedResolutionInfo = false;

	// Token: 0x040017E9 RID: 6121
	public UIElement.View parentView;

	// Token: 0x040017EA RID: 6122
	public UIElement.RenderQueue renderQueue;

	// Token: 0x040017EB RID: 6123
	public SGGameUI.AspectVisibility aspectVisibility;

	// Token: 0x040017EC RID: 6124
	public bool autoScaleContent = true;

	// Token: 0x040017ED RID: 6125
	private UIElement.ElementType m_nElementType;

	// Token: 0x040017EE RID: 6126
	private UIElement.View m_nParentViewOverride;

	// Token: 0x040017EF RID: 6127
	private UIElement.RenderQueue m_nRenderQueueOverride = UIElement.RenderQueue.InViewAfterPostEffects;

	// Token: 0x040017F0 RID: 6128
	private bool m_bUseRenderQueueOverride;

	// Token: 0x040017F1 RID: 6129
	private bool m_bUseParentViewOverride;

	// Token: 0x040017F2 RID: 6130
	private UIElement.View m_nLastView;

	// Token: 0x040017F3 RID: 6131
	private bool m_bLastAutoScaleContent = true;

	// Token: 0x040017F4 RID: 6132
	private UIElement.RenderQueue m_nLastRenderQueue;

	// Token: 0x040017F5 RID: 6133
	protected Vector2 m_vAnimationOffset;

	// Token: 0x040017F6 RID: 6134
	protected Vector3 m_vWorldPos;

	// Token: 0x040017F7 RID: 6135
	protected Camera m_hWorldPosCamera;

	// Token: 0x040017F8 RID: 6136
	protected bool m_bUseWorldPos;

	// Token: 0x040017F9 RID: 6137
	protected Matrix4x4 m_mLocalToWorldMatrix = Matrix4x4.identity;

	// Token: 0x040017FA RID: 6138
	protected float m_fResolutionScaler = 1f;

	// Token: 0x040017FB RID: 6139
	[Space(10f)]
	public UIElement.HAlign hAlign;

	// Token: 0x040017FC RID: 6140
	public UIElement.VAlign vAlign;

	// Token: 0x040017FD RID: 6141
	[Space(10f)]
	[SerializeField]
	private float offsetX;

	// Token: 0x040017FE RID: 6142
	[SerializeField]
	private float offsetY;

	// Token: 0x040017FF RID: 6143
	public int depth = 1;

	// Token: 0x04001800 RID: 6144
	public float ambience = 1f;

	// Token: 0x04001801 RID: 6145
	protected float m_fBaseAlpha = 1f;

	// Token: 0x04001802 RID: 6146
	protected float m_fAlphaScaler = 1f;

	// Token: 0x04001803 RID: 6147
	protected float m_fAdditiveAlpha;

	// Token: 0x04001804 RID: 6148
	protected float m_fAdditiveAmbience;

	// Token: 0x04001805 RID: 6149
	protected Color m_cEmissiveColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001806 RID: 6150
	protected Color m_cEmissiveColor2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001807 RID: 6151
	protected Quaternion m_qInitialRotation = Quaternion.identity;

	// Token: 0x04001808 RID: 6152
	protected Vector3 m_vInitialScale = Vector3.zero;

	// Token: 0x04001809 RID: 6153
	protected Transform m_hTransform;

	// Token: 0x0400180A RID: 6154
	protected SGGameUI.Category m_hCategory;

	// Token: 0x0400180B RID: 6155
	protected List<Renderer> m_hRenderers = new List<Renderer>();

	// Token: 0x0400180C RID: 6156
	protected TextMesh m_hTextMesh;

	// Token: 0x02000436 RID: 1078
	public enum View
	{
		// Token: 0x04002AC2 RID: 10946
		Screen,
		// Token: 0x04002AC3 RID: 10947
		GameView,
		// Token: 0x04002AC4 RID: 10948
		MiniView
	}

	// Token: 0x02000437 RID: 1079
	public enum RenderQueue
	{
		// Token: 0x04002AC6 RID: 10950
		InViewBeforePostEffects,
		// Token: 0x04002AC7 RID: 10951
		InViewAfterPostEffects,
		// Token: 0x04002AC8 RID: 10952
		OverViewBeforeTransition,
		// Token: 0x04002AC9 RID: 10953
		OverViewAfterTransition
	}

	// Token: 0x02000438 RID: 1080
	public enum ElementType
	{
		// Token: 0x04002ACB RID: 10955
		Default,
		// Token: 0x04002ACC RID: 10956
		TextMesh
	}

	// Token: 0x02000439 RID: 1081
	public enum UIRenderMode
	{
		// Token: 0x04002ACE RID: 10958
		Default,
		// Token: 0x04002ACF RID: 10959
		InViewBeforePostEffects,
		// Token: 0x04002AD0 RID: 10960
		InViewAfterPostEffects,
		// Token: 0x04002AD1 RID: 10961
		OverViewBeforeTransition,
		// Token: 0x04002AD2 RID: 10962
		OverViewAfterTransition
	}

	// Token: 0x0200043A RID: 1082
	public class ViewResolutionInfo
	{
		// Token: 0x04002AD3 RID: 10963
		public float m_fWidth = 1920f;

		// Token: 0x04002AD4 RID: 10964
		public float m_fHeight = 1080f;

		// Token: 0x04002AD5 RID: 10965
		public float m_fOffsetScaler = 1f;

		// Token: 0x04002AD6 RID: 10966
		public float m_fResolutionScaler = 1f;

		// Token: 0x04002AD7 RID: 10967
		public float m_fOverViewWidth = 1920f;

		// Token: 0x04002AD8 RID: 10968
		public float m_fOverViewHeight = 1080f;

		// Token: 0x04002AD9 RID: 10969
		public float m_fOverViewOffsetScaler = 1f;

		// Token: 0x04002ADA RID: 10970
		public float m_fOverViewResolutionScaler = 1f;
	}

	// Token: 0x0200043B RID: 1083
	public enum HAlign
	{
		// Token: 0x04002ADC RID: 10972
		Center,
		// Token: 0x04002ADD RID: 10973
		Left,
		// Token: 0x04002ADE RID: 10974
		Right
	}

	// Token: 0x0200043C RID: 1084
	public enum VAlign
	{
		// Token: 0x04002AE0 RID: 10976
		Center,
		// Token: 0x04002AE1 RID: 10977
		Top,
		// Token: 0x04002AE2 RID: 10978
		Bottom
	}
}
