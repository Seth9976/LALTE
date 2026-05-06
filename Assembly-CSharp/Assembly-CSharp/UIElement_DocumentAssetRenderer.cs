using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200018C RID: 396
public class UIElement_DocumentAssetRenderer : UIElement
{
	// Token: 0x06001405 RID: 5125 RVA: 0x000A8BDC File Offset: 0x000A6DDC
	public void Awake()
	{
		if (this.documentAsset != null)
		{
			base.SetupRenderingForUIMode(this.documentAsset.renderMode);
		}
		this.m_hRendererInternal.documentAsset = this.documentAsset;
		if (this.scrollBar != null && this.scrollBarMarker != null)
		{
			this.m_hScrollBars.Add(new FuzzyLogicUI.DocumentScrollBar(this.scrollBar, this.scrollBarMarker));
		}
		if (this.scrollBarNarrow != null && this.scrollBarMarkerNarrow != null)
		{
			this.m_hScrollBars.Add(new FuzzyLogicUI.DocumentScrollBar(this.scrollBarNarrow, this.scrollBarMarkerNarrow));
		}
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x000A8C89 File Offset: 0x000A6E89
	public void OnDestroy()
	{
		this.m_hRendererInternal.Destroy();
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x000A8C98 File Offset: 0x000A6E98
	public override void SetDocument(DocumentAsset hAsset)
	{
		this.m_hRendererInternal.m_bUseDynamicScaling = this.autoScaleContent;
		if (this.documentAsset != hAsset)
		{
			this.documentAsset = hAsset;
			if (this.documentAsset != null)
			{
				base.SetupRenderingForUIMode(this.documentAsset.renderMode);
			}
			this.m_hRendererInternal.documentAsset = hAsset;
			if (hAsset == null)
			{
				this.m_hRendererInternal.Refresh(base.transform);
			}
		}
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x000A8D10 File Offset: 0x000A6F10
	protected override void OnEmissiveColorChanged()
	{
		this.m_hRendererInternal.SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x000A8D29 File Offset: 0x000A6F29
	public override void SetVisible(bool bValue)
	{
		base.SetVisible(bValue);
		if (!bValue)
		{
			FuzzyLogicUI.DocumentScrollBar.SetVisible(this.m_hScrollBars, false);
		}
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x000A8D44 File Offset: 0x000A6F44
	public static void GlobalOnPreLanguageChange()
	{
		int i = 0;
		int count = UIElement_DocumentAssetRenderer.l_hEnabledDocumentElements.Count;
		while (i < count)
		{
			UIElement_DocumentAssetRenderer.l_hEnabledDocumentElements[i].OnPreLanguageChange();
			i++;
		}
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x000A8D78 File Offset: 0x000A6F78
	private void OnPreLanguageChange()
	{
		if (this.m_hRendererInternal.documentAsset != null)
		{
			this.m_hRendererInternal.ReleaseStrings();
		}
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x000A8D98 File Offset: 0x000A6F98
	private void OnEnable()
	{
		UIElement_DocumentAssetRenderer.l_hEnabledDocumentElements.Add(this);
		this.m_hRendererInternal.documentAsset = this.documentAsset;
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x000A8DB6 File Offset: 0x000A6FB6
	private void OnDisable()
	{
		UIElement_DocumentAssetRenderer.l_hEnabledDocumentElements.Remove(this);
		this.m_hRendererInternal.documentAsset = null;
		this.m_hRendererInternal.Refresh(base.transform);
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x000A8DE4 File Offset: 0x000A6FE4
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.m_hRendererInternal.m_nFontScaling = base.GetFontScaling() | SGGlyphCache.FontScaling.GroupDocuments;
		this.Internal_UpdateScrollValues();
		this.m_hRendererInternal.m_bUseDynamicScaling = this.autoScaleContent;
		this.m_hRendererInternal.documentAsset = this.documentAsset;
		this.m_hRendererInternal.Refresh(base.transform);
		if (this.documentAsset != null)
		{
			this.m_hRendererInternal.DrawInCommandBuffer(base.transform, hCommandBuffer);
		}
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x000A8E61 File Offset: 0x000A7061
	public override void PreDrawUpdate()
	{
		if (this.documentAsset != null)
		{
			base.SetupRenderingForUIMode(this.documentAsset.renderMode);
		}
		base.PreDrawUpdate();
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x000A8E88 File Offset: 0x000A7088
	private void Internal_UpdateScrollValues()
	{
		bool flag = this.documentAsset != null && this.documentAsset.isAutoScrollDocument;
		if (this.m_hRendererInternal.m_fDocumentContentOverflow > 0f && !flag)
		{
			float num = Mathf.Lerp((float)this.minScrollValue, (float)this.maxScrollValue, Mathf.InverseLerp(0f, -this.m_hRendererInternal.m_fDocumentContentOverflow, this.m_fManualScrolling));
			FuzzyLogicUI.DocumentScrollBar.SetVisible(this.m_hScrollBars, true);
			FuzzyLogicUI.DocumentScrollBar.SetScrollMarkerOffsetY(this.m_hScrollBars, num);
		}
		else
		{
			FuzzyLogicUI.DocumentScrollBar.SetVisible(this.m_hScrollBars, false);
		}
		this.m_hRendererInternal.m_fScrolling = -this.m_fManualScrolling;
		this.m_hRendererInternal.m_bScrollingIsStatic = Mathf.Abs(this.m_fManualScrolling - this.m_fManualScrollTarget) < 0.01f;
		if (flag)
		{
			this.m_hRendererInternal.m_bScrollingIsStatic = false;
			if (this.documentAsset.autoScrollTime > 0f)
			{
				this.m_hRendererInternal.m_fScrolling = -Mathf.Lerp(this.documentAsset.autoScrollStart, -this.m_hRendererInternal.GetDocumentTotalHeight() + this.documentAsset.autoScrollPostContent, this.m_fAutoScrollTime / this.documentAsset.autoScrollTime);
				return;
			}
			this.m_hRendererInternal.m_fScrolling = 0f;
		}
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x000A8FCC File Offset: 0x000A71CC
	public void SnapScroll(float fScrollValue)
	{
		this.m_fManualScrolling = fScrollValue;
		this.m_fManualScrollTarget = fScrollValue;
		this.m_hRendererInternal.m_bScrollingIsStatic = true;
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x000A8FF5 File Offset: 0x000A71F5
	public float GetAutoScrollTime()
	{
		return this.m_fAutoScrollTime;
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x000A8FFD File Offset: 0x000A71FD
	public void SetAutoScrollTime(float fTime)
	{
		this.m_fAutoScrollTime = fTime;
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x000A9006 File Offset: 0x000A7206
	public void TickAutoScrollTime(float fDeltaTime)
	{
		this.m_fAutoScrollTime += fDeltaTime;
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x000A9018 File Offset: 0x000A7218
	public void UpdateScroll(float fDeltaTime, float fScrollingDelta, float fLerp)
	{
		if (this.m_hRendererInternal.m_fDocumentContentOverflow > 0f)
		{
			this.m_fManualScrollTarget = Mathf.Clamp(this.m_fManualScrollTarget + fDeltaTime * fScrollingDelta, -this.m_hRendererInternal.m_fDocumentContentOverflow, 0f);
			this.m_fManualScrolling = Mathf.Lerp(this.m_fManualScrolling, this.m_fManualScrollTarget, fDeltaTime * fLerp);
			if (Mathf.Abs(this.m_fManualScrollTarget - this.m_fManualScrolling) < 0.01f)
			{
				this.m_fManualScrolling = (this.m_fManualScrollTarget = Mathf.Round(this.m_fManualScrollTarget));
			}
		}
		else if (this.m_hRendererInternal.m_fDocumentContentOverflow == 0f)
		{
			this.m_fManualScrollTarget = (this.m_fManualScrolling = 0f);
		}
		if (this.documentAsset != null)
		{
			this.documentAsset.manualScrollStart = this.m_fManualScrollTarget;
		}
	}

	// Token: 0x04001854 RID: 6228
	private static List<UIElement_DocumentAssetRenderer> l_hEnabledDocumentElements = new List<UIElement_DocumentAssetRenderer>(4);

	// Token: 0x04001855 RID: 6229
	[InlineEditableScriptableObject]
	public DocumentAsset documentAsset;

	// Token: 0x04001856 RID: 6230
	private float m_fManualScrolling;

	// Token: 0x04001857 RID: 6231
	private float m_fManualScrollTarget;

	// Token: 0x04001858 RID: 6232
	private float m_fAutoScrollTime;

	// Token: 0x04001859 RID: 6233
	private DocumentAssetRenderer_Internal m_hRendererInternal = new DocumentAssetRenderer_Internal();

	// Token: 0x0400185A RID: 6234
	public int minScrollValue = 393;

	// Token: 0x0400185B RID: 6235
	public int maxScrollValue = -393;

	// Token: 0x0400185C RID: 6236
	public UIElement scrollBar;

	// Token: 0x0400185D RID: 6237
	public UIElement scrollBarMarker;

	// Token: 0x0400185E RID: 6238
	public UIElement scrollBarNarrow;

	// Token: 0x0400185F RID: 6239
	public UIElement scrollBarMarkerNarrow;

	// Token: 0x04001860 RID: 6240
	private List<FuzzyLogicUI.DocumentScrollBar> m_hScrollBars = new List<FuzzyLogicUI.DocumentScrollBar>(2);
}
