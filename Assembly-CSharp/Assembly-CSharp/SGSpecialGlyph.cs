using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class SGSpecialGlyph : SGGlyph
{
	// Token: 0x06000490 RID: 1168 RVA: 0x0001DAF0 File Offset: 0x0001BCF0
	public static Color GetColorModifierColor(SGGlyph hGlyph)
	{
		Color color;
		color.r = hGlyph.m_fAdvance;
		color.g = hGlyph.m_fMaxX;
		color.b = hGlyph.m_fHCenterPivot;
		color.a = hGlyph.m_fHRightPivot;
		return color;
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x0001DB32 File Offset: 0x0001BD32
	public static int GetModifierIndex(SGGlyph hGlyph)
	{
		return (int)hGlyph.m_fAdvance;
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x0001DB3B File Offset: 0x0001BD3B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SGGlyph GetNonBreakableSpaceVariant(SGGlyph hGlyphIn)
	{
		if (hGlyphIn != SGSpecialGlyph.l_hZeroWidthSpace)
		{
			return SGSpecialGlyph.l_hNonBreakableSpace;
		}
		return SGSpecialGlyph.l_hNonBreakableZeroWidthSpace;
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x0001DB50 File Offset: 0x0001BD50
	public static SGSpecialGlyph CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType nSpecialGlyphType)
	{
		SGSpecialGlyph sgspecialGlyph = new SGSpecialGlyph();
		sgspecialGlyph.m_nSpecialGlyphType = nSpecialGlyphType;
		if (nSpecialGlyphType == SGGlyph.SpecialGlyphType.ZeroWidthSpace)
		{
			sgspecialGlyph.m_character = '\u200b';
		}
		return sgspecialGlyph;
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x0001DB7B File Offset: 0x0001BD7B
	private static SGSpecialGlyph.Image CreateImageGlyph(SGImageGlyph hImageGlyph)
	{
		SGSpecialGlyph.Image image = new SGSpecialGlyph.Image();
		image.m_hImageGlyphAsset = hImageGlyph;
		image.UpdateFromAsset();
		return image;
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x0001DB8F File Offset: 0x0001BD8F
	private SGSpecialGlyph()
	{
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x0001DB98 File Offset: 0x0001BD98
	public static void InitImageGlyphs()
	{
		if (SGSpecialGlyph.l_hImageGlyphAssets == null)
		{
			SGSpecialGlyph.l_hImageGlyphAssets = new List<SGImageGlyph>();
		}
		if (SGSpecialGlyph.l_hImageGlyphs == null)
		{
			SGSpecialGlyph.l_hImageGlyphs = new List<SGSpecialGlyph.Image>();
		}
		SGImageGlyph[] array = Resources.LoadAll<SGImageGlyph>("ImageGlyphs");
		for (int i = 0; i < array.Length; i++)
		{
			SGImageGlyph sgimageGlyph = array[i] as SGImageGlyph;
			if (sgimageGlyph != null)
			{
				SGSpecialGlyph.l_hImageGlyphAssets.AddUnique(sgimageGlyph);
			}
		}
		foreach (SGImageGlyph sgimageGlyph2 in SGSpecialGlyph.l_hImageGlyphAssets)
		{
			bool flag = false;
			int j = 0;
			int count = SGSpecialGlyph.l_hImageGlyphs.Count;
			while (j < count)
			{
				if (SGSpecialGlyph.l_hImageGlyphs[j].m_hImageGlyphAsset == sgimageGlyph2)
				{
					flag = true;
					break;
				}
				j++;
			}
			if (!flag)
			{
				SGSpecialGlyph.l_hImageGlyphs.Add(SGSpecialGlyph.CreateImageGlyph(sgimageGlyph2));
			}
		}
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x0001DC94 File Offset: 0x0001BE94
	private SGSpecialGlyph(SGGlyph.SpecialGlyphType nSpecialGlyphType, string sLongTag, bool bHasShortTag)
	{
		this.m_nSpecialGlyphType = nSpecialGlyphType;
		this.m_sTag = sLongTag;
		if (!string.IsNullOrEmpty(this.m_sTag))
		{
			this.m_sTag += ">";
			this.m_cShortTag = this.m_sTag[0];
			this.m_nTagLength = this.m_sTag.Length;
		}
		if (nSpecialGlyphType != SGGlyph.SpecialGlyphType.Image)
		{
			if (SGSpecialGlyph.l_hSpecialGlyphs == null)
			{
				SGSpecialGlyph.l_hSpecialGlyphs = new List<SGSpecialGlyph>();
			}
			if (SGSpecialGlyph.l_hEndSpecialGlyphs == null)
			{
				SGSpecialGlyph.l_hEndSpecialGlyphs = new List<SGSpecialGlyph>();
			}
			if (SGSpecialGlyph.l_hShortSpecialGlyphs == null)
			{
				SGSpecialGlyph.l_hShortSpecialGlyphs = new List<SGSpecialGlyph>();
			}
			if (this.m_cShortTag == '/')
			{
				SGSpecialGlyph.l_hEndSpecialGlyphs.Add(this);
			}
			else
			{
				SGSpecialGlyph.l_hSpecialGlyphs.Add(this);
			}
			if (bHasShortTag)
			{
				SGSpecialGlyph.l_hShortSpecialGlyphs.Add(this);
			}
		}
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x0001DD64 File Offset: 0x0001BF64
	public static bool ParseSpecialGlyph(string sActualText, int nActualTextLength, ref int nActualTextIterator, List<SGGlyph> hProcessingGlyphs)
	{
		int num = nActualTextIterator + 1;
		if (num + 1 >= nActualTextLength)
		{
			return false;
		}
		char c = sActualText[num];
		if (sActualText[num + 1] == '>')
		{
			int i = 0;
			int count = SGSpecialGlyph.l_hShortSpecialGlyphs.Count;
			while (i < count)
			{
				SGSpecialGlyph sgspecialGlyph = SGSpecialGlyph.l_hShortSpecialGlyphs[i];
				if (sgspecialGlyph.m_cShortTag == c)
				{
					hProcessingGlyphs.Add(sgspecialGlyph);
					nActualTextIterator += 2;
					return true;
				}
				i++;
			}
		}
		if (c == 's' && num + 2 < nActualTextLength && sActualText[num + 2] == '>')
		{
			int num2 = (int)(sActualText[num + 1] - '0');
			if (num2 >= 0 && num2 < SGSpecialGlyph.l_hLineScalingGlyphs.Length)
			{
				hProcessingGlyphs.Add(SGSpecialGlyph.l_hLineScalingGlyphs[num2]);
				nActualTextIterator += 3;
				return true;
			}
		}
		if (c == 'm' && num + 2 < nActualTextLength && sActualText[num + 2] == '>')
		{
			int num3 = (int)(sActualText[num + 1] - '0');
			if (num3 >= 0 && num3 < SGSpecialGlyph.l_hMarginGlyphs.Length)
			{
				hProcessingGlyphs.Add(SGSpecialGlyph.l_hMarginGlyphs[num3]);
				nActualTextIterator += 3;
				return true;
			}
		}
		List<SGSpecialGlyph> list = ((c == '/') ? SGSpecialGlyph.l_hEndSpecialGlyphs : SGSpecialGlyph.l_hSpecialGlyphs);
		int j = 0;
		int count2 = list.Count;
		while (j < count2)
		{
			SGSpecialGlyph sgspecialGlyph2 = list[j];
			if (sgspecialGlyph2.m_cShortTag == c && SGTextProcessing.InternalTagCompare(sActualText, num, nActualTextLength, sgspecialGlyph2.m_sTag, sgspecialGlyph2.m_nTagLength))
			{
				hProcessingGlyphs.Add(sgspecialGlyph2);
				nActualTextIterator += sgspecialGlyph2.m_nTagLength;
				return true;
			}
			j++;
		}
		return false;
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x0001DEDC File Offset: 0x0001C0DC
	public static bool ParseImageGlyph(string sActualText, int nActualTextLength, ref int nActualTextIterator, List<SGGlyph> hProcessingGlyphs)
	{
		int num = nActualTextIterator + 1;
		if (num + 1 >= nActualTextLength)
		{
			return false;
		}
		int i = 0;
		int count = SGSpecialGlyph.l_hImageGlyphs.Count;
		while (i < count)
		{
			SGSpecialGlyph.Image image = SGSpecialGlyph.l_hImageGlyphs[i];
			int length = image.m_hImageGlyphAsset.tag.Length;
			if (SGTextProcessing.InternalTagCompare(sActualText, num, nActualTextLength, image.m_hImageGlyphAsset.tag, length) && num + length < nActualTextLength && sActualText[num + length] == '}')
			{
				hProcessingGlyphs.Add(image);
				nActualTextIterator += length + 1;
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x0001DF6A File Offset: 0x0001C16A
	private static SGSpecialGlyph CreateLineScalingModifier(int nIndex)
	{
		SGSpecialGlyph sgspecialGlyph = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.LineScalingModifier);
		sgspecialGlyph.m_sTag = "s";
		sgspecialGlyph.m_cShortTag = 's';
		sgspecialGlyph.m_fAdvance = (float)nIndex;
		return sgspecialGlyph;
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x0001DF8E File Offset: 0x0001C18E
	private static SGSpecialGlyph CreateMarginModifier(int nIndex)
	{
		SGSpecialGlyph sgspecialGlyph = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.MarginModifier);
		sgspecialGlyph.m_sTag = "m";
		sgspecialGlyph.m_cShortTag = 'm';
		sgspecialGlyph.m_fAdvance = (float)nIndex;
		return sgspecialGlyph;
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x0001DFB4 File Offset: 0x0001C1B4
	private static SGSpecialGlyph CreateColorModifier(Color cColor, string sTag)
	{
		SGSpecialGlyph sgspecialGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.ColorModifier, sTag, false);
		sgspecialGlyph.m_fAdvance = cColor.r;
		sgspecialGlyph.m_fMaxX = cColor.g;
		sgspecialGlyph.m_fHCenterPivot = cColor.b;
		sgspecialGlyph.m_fHRightPivot = cColor.a;
		SGSpecialGlyph.CreateColorEndModifier(sTag);
		return sgspecialGlyph;
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0001E000 File Offset: 0x0001C200
	private static SGSpecialGlyph CreateColorEndModifier(string sTag)
	{
		return new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndColorModifier, "/" + sTag, false);
	}

	// Token: 0x04000642 RID: 1602
	public const char NonBreakableSpaceChar = '\u00a0';

	// Token: 0x04000643 RID: 1603
	public static readonly string NonBreakableSpaceString = '\u00a0'.ToString();

	// Token: 0x04000644 RID: 1604
	public const char ZeroWidthSpace = '\u200b';

	// Token: 0x04000645 RID: 1605
	public static readonly string ZeroWidthSpaceString = '\u200b'.ToString();

	// Token: 0x04000646 RID: 1606
	[NonSerialized]
	public static SGGlyph l_hNewLineGlyph = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.NewLine);

	// Token: 0x04000647 RID: 1607
	[NonSerialized]
	public static SGGlyph l_hTabGlyph = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.Tab);

	// Token: 0x04000648 RID: 1608
	[NonSerialized]
	public static SGGlyph l_hNonBreakableSpace = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.NonBreakableSpace);

	// Token: 0x04000649 RID: 1609
	[NonSerialized]
	public static SGGlyph l_hZeroWidthSpace = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.ZeroWidthSpace);

	// Token: 0x0400064A RID: 1610
	[NonSerialized]
	public static SGGlyph l_hNonBreakableZeroWidthSpace = SGSpecialGlyph.CreateSpecialGlyphMarker(SGGlyph.SpecialGlyphType.NonBreakableZeroWidthSpace);

	// Token: 0x0400064B RID: 1611
	[NonSerialized]
	private static SGSpecialGlyph l_hLeftAlignGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.LeftAlign, "left", true);

	// Token: 0x0400064C RID: 1612
	[NonSerialized]
	private static SGSpecialGlyph l_hCenterAlignGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.CenterAlign, "center", true);

	// Token: 0x0400064D RID: 1613
	[NonSerialized]
	private static SGSpecialGlyph l_hRightAlignGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.RightAlign, "right", true);

	// Token: 0x0400064E RID: 1614
	[NonSerialized]
	private static SGSpecialGlyph l_hJustifyGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.Justify, "justify", true);

	// Token: 0x0400064F RID: 1615
	[NonSerialized]
	private static SGSpecialGlyph l_hCensorGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.StartCensor, "censor", false);

	// Token: 0x04000650 RID: 1616
	[NonSerialized]
	private static SGSpecialGlyph l_hEndCensorGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndCensor, "/censor", false);

	// Token: 0x04000651 RID: 1617
	[NonSerialized]
	public static SGSpecialGlyph l_hUnderlineGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.StartUnderline, "underline", false);

	// Token: 0x04000652 RID: 1618
	[NonSerialized]
	public static SGSpecialGlyph l_hEndUnderlineGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndUnderline, "/underline", false);

	// Token: 0x04000653 RID: 1619
	[NonSerialized]
	public static SGSpecialGlyph l_hStrikeGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.StartStrike, "strike", false);

	// Token: 0x04000654 RID: 1620
	[NonSerialized]
	public static SGSpecialGlyph l_hEndStrikeGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndStrike, "/strike", false);

	// Token: 0x04000655 RID: 1621
	[NonSerialized]
	public static SGSpecialGlyph l_hBackgroundGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.StartBackground, "background", false);

	// Token: 0x04000656 RID: 1622
	[NonSerialized]
	public static SGSpecialGlyph l_hEndBackgroundGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndBackgound, "/background", false);

	// Token: 0x04000657 RID: 1623
	[NonSerialized]
	public static SGSpecialGlyph l_hUnselectedColorModifier = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.StartUnselectedColor, "unselected", false);

	// Token: 0x04000658 RID: 1624
	[NonSerialized]
	public static SGSpecialGlyph l_hEndUnselectedColorModifier = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndUnselectedColor, "/unselected", false);

	// Token: 0x04000659 RID: 1625
	[NonSerialized]
	public static SGSpecialGlyph l_hSelectedColorModifier = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.StartSelectedColor, "selected", false);

	// Token: 0x0400065A RID: 1626
	[NonSerialized]
	public static SGSpecialGlyph l_hEndSelectedColorModifier = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.EndSelectedColor, "/selected", false);

	// Token: 0x0400065B RID: 1627
	[NonSerialized]
	public static SGSpecialGlyph l_hPauseGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.Pause, "pause", false);

	// Token: 0x0400065C RID: 1628
	[NonSerialized]
	public static SGSpecialGlyph l_hCursorGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.Cursor, "cursor", false);

	// Token: 0x0400065D RID: 1629
	[NonSerialized]
	public static SGSpecialGlyph l_hDNTGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.DoNotTranslate, "dnt", false);

	// Token: 0x0400065E RID: 1630
	[NonSerialized]
	public static SGSpecialGlyph l_hEndDNTGlyph = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.DoNotTranslateEnd, "/dnt", false);

	// Token: 0x0400065F RID: 1631
	[NonSerialized]
	private static SGGlyph[] l_hLineScalingGlyphs = new SGGlyph[]
	{
		SGSpecialGlyph.CreateLineScalingModifier(0),
		SGSpecialGlyph.CreateLineScalingModifier(1),
		SGSpecialGlyph.CreateLineScalingModifier(2),
		SGSpecialGlyph.CreateLineScalingModifier(3),
		SGSpecialGlyph.CreateLineScalingModifier(4)
	};

	// Token: 0x04000660 RID: 1632
	[NonSerialized]
	private static SGGlyph[] l_hMarginGlyphs = new SGGlyph[]
	{
		SGSpecialGlyph.CreateMarginModifier(0),
		SGSpecialGlyph.CreateMarginModifier(1),
		SGSpecialGlyph.CreateMarginModifier(2),
		SGSpecialGlyph.CreateMarginModifier(3),
		SGSpecialGlyph.CreateMarginModifier(4)
	};

	// Token: 0x04000661 RID: 1633
	[NonSerialized]
	private static SGSpecialGlyph l_hLineUp = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.LineUp, "lineup", false);

	// Token: 0x04000662 RID: 1634
	[NonSerialized]
	private static SGSpecialGlyph l_hLineDown = new SGSpecialGlyph(SGGlyph.SpecialGlyphType.LineDown, "linedown", false);

	// Token: 0x04000663 RID: 1635
	[NonSerialized]
	private static List<SGSpecialGlyph> l_hSpecialGlyphs;

	// Token: 0x04000664 RID: 1636
	[NonSerialized]
	private static List<SGSpecialGlyph> l_hEndSpecialGlyphs;

	// Token: 0x04000665 RID: 1637
	[NonSerialized]
	private static List<SGSpecialGlyph> l_hShortSpecialGlyphs;

	// Token: 0x04000666 RID: 1638
	[NonSerialized]
	private static List<SGSpecialGlyph.Image> l_hImageGlyphs;

	// Token: 0x04000667 RID: 1639
	[NonSerialized]
	private static List<SGImageGlyph> l_hImageGlyphAssets;

	// Token: 0x04000668 RID: 1640
	private string m_sTag;

	// Token: 0x04000669 RID: 1641
	private int m_nTagLength;

	// Token: 0x0400066A RID: 1642
	private char m_cShortTag;

	// Token: 0x0200025D RID: 605
	public class Image : SGSpecialGlyph
	{
		// Token: 0x06001BB3 RID: 7091 RVA: 0x000E3CF1 File Offset: 0x000E1EF1
		public static void ResetInstance(SGSpecialGlyph.Image hImage)
		{
			hImage.m_hParent = null;
			hImage.m_hImageGlyphAsset = null;
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x000E3D01 File Offset: 0x000E1F01
		public SGSpecialGlyph.Image MakeInstance(int nFontSize, int nUsedFontSize)
		{
			SGSpecialGlyph.Image instance = SGGlyph.l_hImageInstancePool.GetInstance();
			instance.m_nPoolType = SGGlyph.PoolType.ImageGlyphs;
			instance.Init(this, nFontSize, nUsedFontSize);
			return instance;
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x000E3D1D File Offset: 0x000E1F1D
		private void Init(SGSpecialGlyph.Image hParent, int nFontSize, int nUsedFontSize)
		{
			this.m_nSpecialGlyphType = SGGlyph.SpecialGlyphType.Image;
			this.m_bHasDynamicData = true;
			this.m_hParent = hParent;
			this.m_nLastFontSize = nFontSize;
			this.m_nLastUsedFontSize = nUsedFontSize;
			this.UpdateFromParent();
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x000E3D49 File Offset: 0x000E1F49
		public void UpdateFromAsset()
		{
			if (this.m_hImageGlyphAsset != null)
			{
				this.m_fAspect = this.m_hImageGlyphAsset.GetAspect();
				this.m_sTag = this.m_hImageGlyphAsset.tag;
			}
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x000E3D7C File Offset: 0x000E1F7C
		public void RebuildCharacterInfo(int nFontSize, int nUsedFontSize)
		{
			this.m_nLastFontSize = nFontSize;
			this.m_nLastUsedFontSize = nUsedFontSize;
			float num = (float)nFontSize / (float)nUsedFontSize;
			float num2 = 1f;
			SGImageGlyph hImageGlyphAsset = this.m_hParent.m_hImageGlyphAsset;
			if (hImageGlyphAsset.displayHeight > 0)
			{
				num2 = (float)nUsedFontSize / (float)hImageGlyphAsset.displayHeight;
				nFontSize = hImageGlyphAsset.displayHeight;
			}
			else if (hImageGlyphAsset.fontSizeToImageSizeScaler > 0f)
			{
				int num3 = Mathf.RoundToInt((float)nFontSize * hImageGlyphAsset.fontSizeToImageSizeScaler);
				num2 = (float)nFontSize / (float)num3;
				nFontSize = num3;
			}
			float num4 = this.m_fAspect * (float)nUsedFontSize;
			float num5 = this.m_fAspect * (float)nFontSize;
			CharacterInfo characterInfo = default(CharacterInfo);
			if (hImageGlyphAsset.texture == null && hImageGlyphAsset.sprite.IsValid())
			{
				this.m_bAllowImageBatchingByTextureRepeat = false;
				Rect rect;
				hImageGlyphAsset.sprite.GetUvRect_NoValidation(out rect);
				characterInfo.uvTopLeft = new Vector2(rect.xMin, 1f - rect.yMin);
				characterInfo.uvTopRight = new Vector2(rect.xMax, 1f - rect.yMin);
				characterInfo.uvBottomLeft = new Vector2(rect.xMin, 1f - rect.yMax);
				characterInfo.uvBottomRight = new Vector2(rect.xMax, 1f - rect.yMax);
			}
			else
			{
				this.m_bAllowImageBatchingByTextureRepeat = true;
				characterInfo.uvTopLeft = new Vector2(SGSpecialGlyph.Image.l_vDummyUV.x, SGSpecialGlyph.Image.l_vDummyUV.w);
				characterInfo.uvTopRight = new Vector2(SGSpecialGlyph.Image.l_vDummyUV.z, SGSpecialGlyph.Image.l_vDummyUV.w);
				characterInfo.uvBottomLeft = new Vector2(SGSpecialGlyph.Image.l_vDummyUV.x, SGSpecialGlyph.Image.l_vDummyUV.y);
				characterInfo.uvBottomRight = new Vector2(SGSpecialGlyph.Image.l_vDummyUV.z, SGSpecialGlyph.Image.l_vDummyUV.y);
			}
			this.m_hTexture = hImageGlyphAsset.GetTexture();
			characterInfo.advance = Mathf.RoundToInt(num4);
			characterInfo.minX = 0;
			characterInfo.maxX = Mathf.RoundToInt(num4);
			characterInfo.minY = Mathf.RoundToInt((float)(-(float)hImageGlyphAsset.baseLineOffset) * num2);
			characterInfo.maxY = characterInfo.minY + nUsedFontSize;
			this.m_fAdvanceDynamic = num5;
			this.m_fMaxXDynamic = num5;
			base.SetCharacterInfo(ref characterInfo, (float)nFontSize / (float)nUsedFontSize);
			this.m_characterRect.xMin = this.m_characterRectDynamic.xMin / num;
			this.m_characterRect.xMax = this.m_characterRectDynamic.xMax / num;
			this.m_characterRect.yMin = this.m_characterRectDynamic.yMin / num;
			this.m_characterRect.yMax = this.m_characterRectDynamic.yMax / num;
			this.m_fHCenterPivot = (this.m_characterRect.xMin - this.m_characterRect.xMax) * 0.5f;
			this.m_fHRightPivot = this.m_characterRect.xMin - this.m_characterRect.xMax;
			this.m_fVCenterPivot = (this.m_characterRect.yMin - this.m_characterRect.yMax) * 0.5f;
			this.m_fVTopPivot = this.m_characterRect.yMin - this.m_characterRect.yMax;
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000E40A4 File Offset: 0x000E22A4
		public Image()
			: base(SGGlyph.SpecialGlyphType.Image, "_dynamic_", false)
		{
			this.m_nSpecialGlyphType = SGGlyph.SpecialGlyphType.Image;
			this.m_bHasDynamicData = true;
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000E40DE File Offset: 0x000E22DE
		public Texture GetTexture()
		{
			if (this.m_hTexture != null)
			{
				return this.m_hTexture;
			}
			return Texture2D.blackTexture;
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x000E40FC File Offset: 0x000E22FC
		private void UpdateFromParent()
		{
			if (this.m_hParent != null)
			{
				this.m_fAspect = this.m_hParent.m_hImageGlyphAsset.GetAspect();
				this.RebuildCharacterInfo(this.m_nLastFontSize, this.m_nLastUsedFontSize);
				if ((this.m_nMeshFlags & SGGlyph.MeshFlags.HasMesh) != SGGlyph.MeshFlags.None)
				{
					base.UpdateMesh();
				}
				if ((this.m_nMeshFlags & SGGlyph.MeshFlags.HasDynamicMesh) != SGGlyph.MeshFlags.None)
				{
					base.UpdateDynamicMesh();
				}
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000E4159 File Offset: 0x000E2359
		public void RebuildGlyph(float fFontScaler)
		{
			this.m_nLastUsedFontSize = (int)((float)this.m_nLastFontSize * fFontScaler + 0.5f);
			this.UpdateFromParent();
		}

		// Token: 0x0400219C RID: 8604
		public SGSpecialGlyph.Image m_hParent;

		// Token: 0x0400219D RID: 8605
		public SGImageGlyph m_hImageGlyphAsset;

		// Token: 0x0400219E RID: 8606
		public Texture m_hTexture;

		// Token: 0x0400219F RID: 8607
		public float m_fAspect = 1f;

		// Token: 0x040021A0 RID: 8608
		private int m_nLastFontSize = 16;

		// Token: 0x040021A1 RID: 8609
		private int m_nLastUsedFontSize = 16;

		// Token: 0x040021A2 RID: 8610
		private static Vector4 l_vDummyUV = new Vector4(0f, 0f, 1f, 1f);
	}
}
