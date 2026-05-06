using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200016E RID: 366
[CreateAssetMenu(fileName = "New Text Preset", menuName = "Perspective Asset/Text Preset", order = -500)]
[SGLibraryMultiSelect]
public class TextPreset : ScriptableObject
{
	// Token: 0x060011CA RID: 4554 RVA: 0x00092770 File Offset: 0x00090970
	public float GetLineHeightScaling()
	{
		switch (SGTextHandler.l_nCurrentLanguage)
		{
		case SGTextHandler.Language.Japanese:
			if (this.lineHeightScalingJapanese <= 0f)
			{
				return this.lineHeightScaling;
			}
			return this.lineHeightScalingJapanese;
		case SGTextHandler.Language.Korean:
			if (this.lineHeightScalingKorean <= 0f)
			{
				return this.lineHeightScaling;
			}
			return this.lineHeightScalingKorean;
		case SGTextHandler.Language.Traditional_Chinese:
			if (this.lineHeightScalingTraditionalChinese <= 0f)
			{
				return this.lineHeightScaling;
			}
			return this.lineHeightScalingTraditionalChinese;
		case SGTextHandler.Language.Simplified_Chinese:
			if (this.lineHeightScalingSimplifiedChinese <= 0f)
			{
				return this.lineHeightScaling;
			}
			return this.lineHeightScalingSimplifiedChinese;
		}
		return this.lineHeightScaling;
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x00092814 File Offset: 0x00090A14
	public float GetUnderlineOffset()
	{
		switch (SGTextHandler.l_nCurrentLanguage)
		{
		case SGTextHandler.Language.Japanese:
			if (!this.overrideJapanese.useOverride)
			{
				return this.underlineOffset;
			}
			return this.overrideJapanese.underlineOffset;
		case SGTextHandler.Language.Korean:
			if (!this.overrideKorean.useOverride)
			{
				return this.underlineOffset;
			}
			return this.overrideKorean.underlineOffset;
		case SGTextHandler.Language.Traditional_Chinese:
			if (!this.overrideTraditionalChinese.useOverride)
			{
				return this.underlineOffset;
			}
			return this.overrideTraditionalChinese.underlineOffset;
		case SGTextHandler.Language.Simplified_Chinese:
			if (!this.overrideSimplifiedChinese.useOverride)
			{
				return this.underlineOffset;
			}
			return this.overrideSimplifiedChinese.underlineOffset;
		}
		return this.underlineOffset;
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x000928CE File Offset: 0x00090ACE
	public float GetLineHeightScaling(int nIndex)
	{
		switch (nIndex)
		{
		case 1:
			return this.lineHeightScaler1;
		case 2:
			return this.lineHeightScaler2;
		case 3:
			return this.lineHeightScaler3;
		case 4:
			return this.lineHeightScaler4;
		default:
			return 1f;
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0009290B File Offset: 0x00090B0B
	public SGAlignment GetTextAlignment()
	{
		return (SGAlignment)(this.textAligmentH | (SGAlignmentHorizontal)this.textAligmentV);
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x0009291A File Offset: 0x00090B1A
	public SGAlignment GetPivotAlignment()
	{
		return (SGAlignment)(this.pivotAligmentH | (SGAlignmentHorizontal)this.pivotAligmentV);
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x0009292C File Offset: 0x00090B2C
	public void GetMargins(int nMarginSetIndex, out Vector2 vMargins)
	{
		vMargins.x = this.textRectMarginLeft;
		vMargins.y = this.textRectMarginRight;
		switch (nMarginSetIndex)
		{
		case 1:
			vMargins = this.textRectMargins1;
			return;
		case 2:
			vMargins = this.textRectMargins2;
			return;
		case 3:
			vMargins = this.textRectMargins3;
			return;
		case 4:
			vMargins = this.textRectMargins4;
			return;
		default:
			return;
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x000929A0 File Offset: 0x00090BA0
	public void GetSelectedColorInterpolated(out Color cColor, out Color cEmissive, out Color cEmissive2, out float fAlpha, float fInterpolation)
	{
		cColor = Color.Lerp(this.unselectedColor, this.selectedColor, fInterpolation);
		cEmissive = Color.Lerp(this.unselectedColorEmissive, this.selectedColorEmissive, fInterpolation);
		cEmissive2 = Color.Lerp(this.unselectedColorEmissive2, this.selectedColorEmissive2, fInterpolation);
		fAlpha = Mathf.Lerp(this.unselectedAlphaMultiplier, this.selectedAlphaMultiplier, fInterpolation);
	}

	// Token: 0x040014FD RID: 5373
	public SGLocalization.FontType fontType;

	// Token: 0x040014FE RID: 5374
	public FontStyle fontStyle;

	// Token: 0x040014FF RID: 5375
	public bool underline;

	// Token: 0x04001500 RID: 5376
	public bool strike;

	// Token: 0x04001501 RID: 5377
	[Delayed]
	public int fontSize = 64;

	// Token: 0x04001502 RID: 5378
	public float lineHeightScaling = 1f;

	// Token: 0x04001503 RID: 5379
	public bool minimumTwoWordsPerLine;

	// Token: 0x04001504 RID: 5380
	public Material fontMaterialOverride;

	// Token: 0x04001505 RID: 5381
	public UIElement.UIRenderMode uiRenderMode;

	// Token: 0x04001506 RID: 5382
	[Header("Line Height Scaling Overrides")]
	public float lineHeightScalingJapanese = -1f;

	// Token: 0x04001507 RID: 5383
	public float lineHeightScalingKorean = -1f;

	// Token: 0x04001508 RID: 5384
	public float lineHeightScalingSimplifiedChinese = -1f;

	// Token: 0x04001509 RID: 5385
	public float lineHeightScalingTraditionalChinese = -1f;

	// Token: 0x0400150A RID: 5386
	[Header("Underline Settings")]
	public float underlineHeight = 4f;

	// Token: 0x0400150B RID: 5387
	public float underlineOffset = 2f;

	// Token: 0x0400150C RID: 5388
	public float underlineFade = 42f;

	// Token: 0x0400150D RID: 5389
	public float underlineScaleU = 1f;

	// Token: 0x0400150E RID: 5390
	public Texture2D underlineTexture;

	// Token: 0x0400150F RID: 5391
	[Header("Underline Overrides")]
	public TextPreset.UnderlineOverride overrideJapanese;

	// Token: 0x04001510 RID: 5392
	public TextPreset.UnderlineOverride overrideKorean;

	// Token: 0x04001511 RID: 5393
	public TextPreset.UnderlineOverride overrideSimplifiedChinese;

	// Token: 0x04001512 RID: 5394
	public TextPreset.UnderlineOverride overrideTraditionalChinese;

	// Token: 0x04001513 RID: 5395
	[Header("Strike Settings")]
	public float strikeHeight = 4f;

	// Token: 0x04001514 RID: 5396
	public float strikeOffset = -8f;

	// Token: 0x04001515 RID: 5397
	public float strikeFade = 42f;

	// Token: 0x04001516 RID: 5398
	public float strikeScaleU = 1f;

	// Token: 0x04001517 RID: 5399
	public Texture2D strikeTexture;

	// Token: 0x04001518 RID: 5400
	[Header("Normal Colors")]
	public Color color = Color.black;

	// Token: 0x04001519 RID: 5401
	[ColorUsage(true, true)]
	public Color colorEmissive = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400151A RID: 5402
	[ColorUsage(true, true)]
	public Color colorEmissive2 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400151B RID: 5403
	public float alphaMultiplier = 1f;

	// Token: 0x0400151C RID: 5404
	[Header("Unselected Colors")]
	public Color unselectedColor = Color.black;

	// Token: 0x0400151D RID: 5405
	[ColorUsage(true, true)]
	public Color unselectedColorEmissive = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400151E RID: 5406
	[ColorUsage(true, true)]
	public Color unselectedColorEmissive2 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400151F RID: 5407
	public float unselectedAlphaMultiplier = 1f;

	// Token: 0x04001520 RID: 5408
	[Header("Selected Colors")]
	public Color selectedColor = Color.black;

	// Token: 0x04001521 RID: 5409
	[ColorUsage(true, true)]
	public Color selectedColorEmissive = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04001522 RID: 5410
	[ColorUsage(true, true)]
	public Color selectedColorEmissive2 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04001523 RID: 5411
	public float selectedAlphaMultiplier = 1f;

	// Token: 0x04001524 RID: 5412
	[Header("Background Colors")]
	public Color backgroundColor = Color.black;

	// Token: 0x04001525 RID: 5413
	[ColorUsage(true, true)]
	public Color backgroundColorEmissive = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001526 RID: 5414
	[ColorUsage(true, true)]
	public Color backgroundColorEmissive2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001527 RID: 5415
	public float backgroundAlphaMultiplier = 1f;

	// Token: 0x04001528 RID: 5416
	[Header("Censored Colors")]
	public Color censoredColor = Color.black;

	// Token: 0x04001529 RID: 5417
	[ColorUsage(true, true)]
	public Color censoredColorEmissive = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400152A RID: 5418
	[ColorUsage(true, true)]
	public Color censoredColorEmissive2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400152B RID: 5419
	public float censoredAlphaMultiplier = 1f;

	// Token: 0x0400152C RID: 5420
	[Header("Underline Colors")]
	public Color underlineColor = Color.black;

	// Token: 0x0400152D RID: 5421
	[ColorUsage(true, true)]
	public Color underlineColorEmissive = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400152E RID: 5422
	[ColorUsage(true, true)]
	public Color underlineColorEmissive2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400152F RID: 5423
	public float underlineAlphaMultiplier = 1f;

	// Token: 0x04001530 RID: 5424
	[Header("Strike Colors")]
	public Color strikeColor = Color.black;

	// Token: 0x04001531 RID: 5425
	[ColorUsage(true, true)]
	public Color strikeColorEmissive = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001532 RID: 5426
	[ColorUsage(true, true)]
	public Color strikeColorEmissive2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001533 RID: 5427
	public float strikeAlphaMultiplier = 1f;

	// Token: 0x04001534 RID: 5428
	[Header("Alignment")]
	public bool justifyText;

	// Token: 0x04001535 RID: 5429
	public SGAlignmentHorizontal textAligmentH = SGAlignmentHorizontal.Center;

	// Token: 0x04001536 RID: 5430
	public SGAlignmentVertical textAligmentV = SGAlignmentVertical.Top;

	// Token: 0x04001537 RID: 5431
	private SGAlignmentHorizontal pivotAligmentH = SGAlignmentHorizontal.Left;

	// Token: 0x04001538 RID: 5432
	private SGAlignmentVertical pivotAligmentV = SGAlignmentVertical.Bottom;

	// Token: 0x04001539 RID: 5433
	public TextPreset.TextRectWidthMode textRectWidthMode;

	// Token: 0x0400153A RID: 5434
	public float maxLineWidth = -1f;

	// Token: 0x0400153B RID: 5435
	[Header("Margins <mX>")]
	[FormerlySerializedAs("documentMarginLeft")]
	public float textRectMarginLeft;

	// Token: 0x0400153C RID: 5436
	[FormerlySerializedAs("documentMarginRight")]
	public float textRectMarginRight;

	// Token: 0x0400153D RID: 5437
	public Vector2 textRectMargins1 = Vector2.zero;

	// Token: 0x0400153E RID: 5438
	public Vector2 textRectMargins2 = Vector2.zero;

	// Token: 0x0400153F RID: 5439
	public Vector2 textRectMargins3 = Vector2.zero;

	// Token: 0x04001540 RID: 5440
	public Vector2 textRectMargins4 = Vector2.zero;

	// Token: 0x04001541 RID: 5441
	[Header("Line Height Scaling <sX>")]
	public float lineHeightScaler1 = 0.75f;

	// Token: 0x04001542 RID: 5442
	public float lineHeightScaler2 = 0.5f;

	// Token: 0x04001543 RID: 5443
	public float lineHeightScaler3 = 0.25f;

	// Token: 0x04001544 RID: 5444
	public float lineHeightScaler4 = 0.1f;

	// Token: 0x04001545 RID: 5445
	[Header("Cursor")]
	public char cursorCharacter = '_';

	// Token: 0x04001546 RID: 5446
	public float cursorBlinkFrequency = 2f;

	// Token: 0x04001547 RID: 5447
	[Header("Print Timing")]
	public float printPerCharacterTime = 0.01f;

	// Token: 0x04001548 RID: 5448
	public float printLineByLineTime = 0.025f;

	// Token: 0x04001549 RID: 5449
	[Header("Subtitle offsets")]
	public float uiTextOffsetJapaneseY;

	// Token: 0x0400154A RID: 5450
	public float uiTextOffsetKoreanY;

	// Token: 0x0400154B RID: 5451
	public float uiTextOffsetChineseTraditionalY;

	// Token: 0x0400154C RID: 5452
	public float uiTextOffsetChineseSimplifiedY;

	// Token: 0x02000408 RID: 1032
	public enum TextRectWidthMode
	{
		// Token: 0x0400299B RID: 10651
		Default,
		// Token: 0x0400299C RID: 10652
		GameView
	}

	// Token: 0x02000409 RID: 1033
	[Serializable]
	public struct UnderlineOverride
	{
		// Token: 0x0400299D RID: 10653
		public bool useOverride;

		// Token: 0x0400299E RID: 10654
		public float underlineOffset;
	}
}
