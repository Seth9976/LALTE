using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001A0 RID: 416
public class UIElement_SGText : UIElement
{
	// Token: 0x0600154C RID: 5452 RVA: 0x000B61D8 File Offset: 0x000B43D8
	public Bounds GetTextBounds()
	{
		if (this.m_hSGTextInternal.m_hGlyphString != null)
		{
			return this.m_hSGTextInternal.m_hGlyphString.GetBounds();
		}
		return default(Bounds);
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x000B620C File Offset: 0x000B440C
	public float GetTextWidth()
	{
		if (this.m_hSGTextInternal.m_hGlyphString != null)
		{
			return this.m_hSGTextInternal.m_hGlyphString.GetTextWidthDynamic();
		}
		return 0f;
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x000B6231 File Offset: 0x000B4431
	public float GetTextHeightDynamic()
	{
		if (this.m_hSGTextInternal.m_hGlyphString != null)
		{
			return this.m_hSGTextInternal.m_hGlyphString.GetTextHeightDynamic();
		}
		return 0f;
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x000B6256 File Offset: 0x000B4456
	public bool UseViewAsTextRect()
	{
		return !this.m_bUseWorldPos && this.useViewAsTextRect;
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x000B6268 File Offset: 0x000B4468
	private float GetTextRectWidth()
	{
		if (!this.UseViewAsTextRect())
		{
			return -1f;
		}
		return UIElement.l_hViewResolutionInfo[(int)base.GetParentView()].m_fWidth;
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x000B628C File Offset: 0x000B448C
	public override void PreDrawUpdate()
	{
		TextPreset textPreset = this.GetTextPreset();
		if (textPreset != null)
		{
			base.SetupRenderingForUIMode(textPreset.uiRenderMode);
		}
		base.PreDrawUpdate();
		this.RefreshTextMesh();
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x000B62C1 File Offset: 0x000B44C1
	public void Awake()
	{
		this.PreDrawUpdate();
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x000B62C9 File Offset: 0x000B44C9
	private void OnDestroy()
	{
		this.m_hSGTextInternal.ReleaseStringInstance();
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x000B62D6 File Offset: 0x000B44D6
	public override void SetTextPresetOverride(TextPreset hTextPreset)
	{
		this.m_hTextPresetOverride = hTextPreset;
		hTextPreset = this.GetTextPreset();
		if (hTextPreset != null)
		{
			base.SetupRenderingForUIMode(hTextPreset.uiRenderMode);
		}
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x000B62FC File Offset: 0x000B44FC
	public TextPreset GetTextPreset()
	{
		if (this.m_hTextPresetOverride != null)
		{
			return this.m_hTextPresetOverride;
		}
		return this.textPreset;
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x000B631C File Offset: 0x000B451C
	private void RefreshTextMesh()
	{
		TextPreset textPreset = this.GetTextPreset();
		this.m_hSGTextInternal.m_nFontScaling = base.GetFontScaling();
		this.m_hSGTextInternal.SetUseDynamicScaling(this.autoScaleContent);
		if (!string.IsNullOrEmpty(this.text) && this.isAudioCaption)
		{
			List<string> list;
			using (new SGScopedTempList<string>(out list))
			{
				list.Add("[");
				list.Add(this.text);
				list.Add("]");
				this.m_hSGTextInternal.Refresh(list, textPreset, null, this.GetTextRectWidth());
				goto IL_00A5;
			}
		}
		this.m_hSGTextInternal.Refresh(this.text, textPreset, null, this.GetTextRectWidth());
		IL_00A5:
		this.m_hSGTextInternal.UpdateColors(textPreset);
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x000B63EC File Offset: 0x000B45EC
	public void OnDisable()
	{
		this.m_hSGTextInternal.ReleaseStringInstance();
		this.m_fPrintModeTime = -1f;
		this.m_nPrintMode = UIElement_SGText.PrintMode.Instant;
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x000B640B File Offset: 0x000B460B
	public override void SetText(string sText)
	{
		this.text = sText;
		if (string.IsNullOrEmpty(this.text))
		{
			this.m_hSGTextInternal.ReleaseStringInstance();
		}
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x000B642C File Offset: 0x000B462C
	protected override void OnEmissiveColorChanged()
	{
		this.m_hSGTextInternal.SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x000B6445 File Offset: 0x000B4645
	protected override void OnAlphaChanged()
	{
		this.m_hSGTextInternal.SetAlphaScaler(this.m_fBaseAlpha * this.m_fAlphaScaler);
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x000B6460 File Offset: 0x000B4660
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		TextPreset textPreset = this.GetTextPreset();
		if (this.m_hSGTextInternal.m_hGlyphString == null || textPreset == null)
		{
			return;
		}
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		TextPreset textPreset2 = this.GetTextPreset();
		if (textPreset2 != null)
		{
			float num = 0f;
			switch (SGTextHandler.l_nCurrentLanguage)
			{
			case SGTextHandler.Language.Japanese:
				num = -textPreset2.uiTextOffsetJapaneseY;
				break;
			case SGTextHandler.Language.Korean:
				num = -textPreset2.uiTextOffsetKoreanY;
				break;
			case SGTextHandler.Language.Traditional_Chinese:
				num = -textPreset2.uiTextOffsetChineseTraditionalY;
				break;
			case SGTextHandler.Language.Simplified_Chinese:
				num = -textPreset2.uiTextOffsetChineseSimplifiedY;
				break;
			}
			localToWorldMatrix.m13 += Mathf.Floor(num * this.m_fResolutionScaler);
		}
		UIElement_SGText.PrintMode printMode = this.m_nPrintMode;
		if (this.m_fPrintModeTime < 0f)
		{
			printMode = UIElement_SGText.PrintMode.Instant;
		}
		if (printMode == UIElement_SGText.PrintMode.PrintCharacterByCharacter && textPreset.printPerCharacterTime <= 0f)
		{
			printMode = UIElement_SGText.PrintMode.Instant;
		}
		if (printMode == UIElement_SGText.PrintMode.PrintLineByLine && textPreset.printLineByLineTime <= 0f)
		{
			printMode = UIElement_SGText.PrintMode.Instant;
		}
		switch (printMode)
		{
		case UIElement_SGText.PrintMode.Instant:
			this.m_hSGTextInternal.DrawInCommandBuffer(hCommandBuffer, ref localToWorldMatrix, -1, -1);
			return;
		case UIElement_SGText.PrintMode.PrintCharacterByCharacter:
		{
			int num2 = Mathf.FloorToInt(this.m_fPrintModeTime * (1f / textPreset.printPerCharacterTime));
			if (num2 > 0)
			{
				this.m_hSGTextInternal.DrawInCommandBuffer(hCommandBuffer, ref localToWorldMatrix, 0, num2);
				return;
			}
			break;
		}
		case UIElement_SGText.PrintMode.PrintLineByLine:
		{
			int num3 = Mathf.FloorToInt(this.m_fPrintModeTime * (1f / textPreset.printLineByLineTime));
			if (num3 > 0)
			{
				int num4;
				int num5;
				this.m_hSGTextInternal.m_hGlyphString.GetCharacterIndicesForLines(num3, out num4, out num5);
				this.m_hSGTextInternal.DrawInCommandBuffer(hCommandBuffer, ref localToWorldMatrix, num4, num5);
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x000B65EF File Offset: 0x000B47EF
	public void SetPrintMode(UIElement_SGText.PrintMode nPrintMode)
	{
		this.m_nPrintMode = nPrintMode;
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x000B65F8 File Offset: 0x000B47F8
	public void SetPrintModeTime(float fTime)
	{
		this.m_fPrintModeTime = fTime;
	}

	// Token: 0x04001961 RID: 6497
	public bool isAudioCaption;

	// Token: 0x04001962 RID: 6498
	public bool useViewAsTextRect = true;

	// Token: 0x04001963 RID: 6499
	[InlineEditableScriptableObject]
	public TextPreset textPreset;

	// Token: 0x04001964 RID: 6500
	private TextPreset m_hTextPresetOverride;

	// Token: 0x04001965 RID: 6501
	private UIElement_SGText.PrintMode m_nPrintMode;

	// Token: 0x04001966 RID: 6502
	private float m_fPrintModeTime = -1f;

	// Token: 0x04001967 RID: 6503
	[TextArea]
	public string text;

	// Token: 0x04001968 RID: 6504
	private SGText_Internal m_hSGTextInternal = new SGText_Internal();

	// Token: 0x0200045F RID: 1119
	public enum PrintMode
	{
		// Token: 0x04002BBB RID: 11195
		Instant,
		// Token: 0x04002BBC RID: 11196
		PrintCharacterByCharacter,
		// Token: 0x04002BBD RID: 11197
		PrintLineByLine
	}
}
