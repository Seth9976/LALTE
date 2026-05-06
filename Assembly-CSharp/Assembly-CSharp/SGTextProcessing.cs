using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200006F RID: 111
public static class SGTextProcessing
{
	// Token: 0x060004DE RID: 1246 RVA: 0x0001F1EC File Offset: 0x0001D3EC
	private static void Internal_GetGlyphs(SGGlyphCache hGlyphCache, int nFontSize, ref FontStyle nFontStyle, string sActualText, List<SGGlyph> hGlyphs, ref SGTextProcessing.TextProcessing hTextProcessing)
	{
		hTextProcessing.m_nRecusiveDepth++;
		int num = sActualText.Length;
		int num2 = 0;
		while (num2 < num && sActualText[num2] == ' ')
		{
			num2++;
		}
		if (num > 0 && sActualText[num - 1] == ' ')
		{
			num--;
		}
		int i = num2;
		while (i < num)
		{
			char c = sActualText[i];
			if (c <= '[')
			{
				if (c <= ' ')
				{
					switch (c)
					{
					case '\t':
						hGlyphs.Add(SGSpecialGlyph.l_hTabGlyph);
						break;
					case '\n':
						hGlyphs.Add(SGSpecialGlyph.l_hNewLineGlyph);
						if (hTextProcessing.m_nLastSpaceIndex != -1)
						{
							hGlyphs[hTextProcessing.m_nLastSpaceIndex] = SGSpecialGlyph.GetNonBreakableSpaceVariant(hGlyphs[hTextProcessing.m_nLastSpaceIndex]);
							hTextProcessing.m_nLastSpaceIndex = -1;
						}
						hTextProcessing.m_nLastSpaceIndex = -1;
						break;
					case '\v':
					case '\f':
						goto IL_0377;
					case '\r':
						break;
					default:
						if (c != ' ')
						{
							goto IL_0377;
						}
						if (hTextProcessing.m_bMinTwoWordsPerLine)
						{
							hTextProcessing.m_nLastSpaceIndex = hGlyphs.Count;
							goto IL_0377;
						}
						goto IL_0377;
					}
				}
				else if (c != '<')
				{
					if (c != '[')
					{
						goto IL_0377;
					}
					int num3 = i + 1;
					if (num3 >= num)
					{
						goto IL_0377;
					}
					char c2 = sActualText[num3];
					string text;
					int num4;
					if (SGTextProcessing.ResolveTextParamTag(c2, sActualText, i, num, out text, out num4))
					{
						text = hTextProcessing.m_hTextHandlerInstance.GetText(text);
						SGTextProcessing.Internal_GetGlyphs(hGlyphCache, nFontSize, ref nFontStyle, text, hGlyphs, ref hTextProcessing);
						i += num4;
					}
					else
					{
						string text2;
						string text3;
						if (!InteractHandler.ResolveTextTag(c2, sActualText, i, out text2) || !hTextProcessing.m_hInteractHandler.GetTextTagContent(text2, out text3))
						{
							goto IL_0377;
						}
						text3 = hTextProcessing.m_hTextHandlerInstance.GetText(text3);
						SGTextProcessing.Internal_GetGlyphs(hGlyphCache, nFontSize, ref nFontStyle, text3, hGlyphs, ref hTextProcessing);
						i += text2.Length - 1;
					}
				}
				else if (!SGTextProcessing.ProcessStyleModification(sActualText, num, ref i, ref nFontStyle, ref hTextProcessing))
				{
					if (!SGSpecialGlyph.ParseSpecialGlyph(sActualText, num, ref i, hGlyphs))
					{
						goto IL_0377;
					}
					if (hGlyphs[hGlyphs.Count - 1].m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.Cursor)
					{
						SGGlyph glyphInstance = hGlyphCache.GetGlyphInstance(nFontSize, hTextProcessing.m_cCursorChar, nFontStyle);
						if (glyphInstance != null)
						{
							hGlyphs.Add(glyphInstance);
						}
					}
				}
			}
			else if (c <= '{')
			{
				if (c != '\\')
				{
					if (c != '{')
					{
						goto IL_0377;
					}
					if (!SGSpecialGlyph.ParseImageGlyph(sActualText, num, ref i, hGlyphs))
					{
						goto IL_0377;
					}
					int num5 = hGlyphs.Count - 1;
					SGSpecialGlyph.Image image = hGlyphs[num5] as SGSpecialGlyph.Image;
					if (hTextProcessing.m_hInteractHandler.IsImageGlyphBlocked(image.m_hImageGlyphAsset))
					{
						hGlyphs.RemoveAt(num5);
					}
					else
					{
						hGlyphs[num5] = hGlyphCache.GetImageGlyphInstance(nFontSize, hGlyphs[num5], nFontStyle);
					}
				}
				else
				{
					if (i >= num - 1)
					{
						goto IL_0377;
					}
					char c3 = sActualText[i + 1];
					if (c3 != 'n')
					{
						if (c3 != 't')
						{
							goto IL_0377;
						}
						i++;
						hGlyphs.Add(SGSpecialGlyph.l_hTabGlyph);
					}
					else
					{
						i++;
						hGlyphs.Add(SGSpecialGlyph.l_hNewLineGlyph);
						if (hTextProcessing.m_nLastSpaceIndex != -1)
						{
							hGlyphs[hTextProcessing.m_nLastSpaceIndex] = SGSpecialGlyph.GetNonBreakableSpaceVariant(hGlyphs[hTextProcessing.m_nLastSpaceIndex]);
							hTextProcessing.m_nLastSpaceIndex = -1;
						}
					}
				}
			}
			else if (c != '\u00a0')
			{
				if (c != '¤')
				{
					if (c != '\u200b')
					{
						goto IL_0377;
					}
					if (hTextProcessing.m_bMinTwoWordsPerLine)
					{
						hTextProcessing.m_nLastSpaceIndex = hGlyphs.Count;
					}
					hGlyphs.Add(SGSpecialGlyph.l_hZeroWidthSpace);
				}
			}
			else
			{
				hGlyphs.Add(SGSpecialGlyph.l_hNonBreakableSpace);
			}
			IL_0390:
			i++;
			continue;
			IL_0377:
			SGGlyph glyphInstance2 = hGlyphCache.GetGlyphInstance(nFontSize, c, nFontStyle);
			if (glyphInstance2 != null)
			{
				hGlyphs.Add(glyphInstance2);
				goto IL_0390;
			}
			goto IL_0390;
		}
		hTextProcessing.m_nRecusiveDepth--;
		if (hTextProcessing.m_nRecusiveDepth == 0 && hTextProcessing.m_nLastSpaceIndex != -1)
		{
			hGlyphs[hTextProcessing.m_nLastSpaceIndex] = SGSpecialGlyph.GetNonBreakableSpaceVariant(hGlyphs[hTextProcessing.m_nLastSpaceIndex]);
			hTextProcessing.m_nLastSpaceIndex = -1;
		}
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0001F5DC File Offset: 0x0001D7DC
	public static bool InternalTagCompare(string sActualText, int nSubTextIndexStart, int nActualTextLength, string sTag, int nTagLength)
	{
		if (nSubTextIndexStart + nTagLength > nActualTextLength)
		{
			return false;
		}
		for (int i = 0; i < nTagLength; i++)
		{
			if (sActualText[i + nSubTextIndexStart] != sTag[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0001F614 File Offset: 0x0001D814
	public static void SetStringParamValue(int nIndex, string sValue)
	{
		SGTextProcessing.l_sDynamicStringTagContent[nIndex] = sValue;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0001F620 File Offset: 0x0001D820
	private static bool ResolveTextParamTag(char cFirstTagCharacter, string sText, int nStringIndex, int nTextLength, out string sTextContent, out int nSkipTextCount)
	{
		nSkipTextCount = 0;
		sTextContent = string.Empty;
		if (cFirstTagCharacter == 'P')
		{
			if (SGTextProcessing.InternalTagCompare(sText, nStringIndex, nTextLength, "[Param1]", 8))
			{
				sTextContent = SGTextProcessing.l_sDynamicStringTagContent[0];
			}
			if (SGTextProcessing.InternalTagCompare(sText, nStringIndex, nTextLength, "[Param2]", 8))
			{
				sTextContent = SGTextProcessing.l_sDynamicStringTagContent[1];
			}
			if (SGTextProcessing.InternalTagCompare(sText, nStringIndex, nTextLength, "[Param3]", 8))
			{
				sTextContent = SGTextProcessing.l_sDynamicStringTagContent[2];
			}
			if (SGTextProcessing.InternalTagCompare(sText, nStringIndex, nTextLength, "[Param4]", 8))
			{
				sTextContent = SGTextProcessing.l_sDynamicStringTagContent[3];
			}
		}
		if (!string.IsNullOrEmpty(sTextContent))
		{
			nSkipTextCount = 7;
		}
		return nSkipTextCount > 0;
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0001F6BC File Offset: 0x0001D8BC
	public static void GetGlyphs(SGGlyphCache hGlyphCache, TextPreset hTextPreset, string sActualText, List<SGGlyph> hGlyphs)
	{
		hGlyphs.Clear();
		int fontSize = hTextPreset.fontSize;
		FontStyle fontStyle = hTextPreset.fontStyle;
		SGTextProcessing.TextProcessing textProcessing = new SGTextProcessing.TextProcessing
		{
			m_nLastSpaceIndex = -1,
			m_bMinTwoWordsPerLine = hTextPreset.minimumTwoWordsPerLine,
			m_hTextHandlerInstance = SGFW.TextHandler,
			m_cCursorChar = hTextPreset.cursorCharacter
		};
		if (textProcessing.m_cCursorChar == '\0')
		{
			textProcessing.m_cCursorChar = '_';
		}
		textProcessing.m_hInteractHandler = InteractHandler.Instance;
		if ((fontStyle & FontStyle.Bold) != FontStyle.Normal)
		{
			textProcessing.m_nBoldCount = 1;
		}
		if ((fontStyle & FontStyle.Italic) != FontStyle.Normal)
		{
			textProcessing.m_nItalicCount = 1;
		}
		if (hTextPreset.underline)
		{
			hGlyphs.Add(SGSpecialGlyph.l_hUnderlineGlyph);
		}
		if (hTextPreset.strike)
		{
			hGlyphs.Add(SGSpecialGlyph.l_hStrikeGlyph);
		}
		SGTextProcessing.Internal_GetGlyphs(hGlyphCache, fontSize, ref fontStyle, sActualText, hGlyphs, ref textProcessing);
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0001F77D File Offset: 0x0001D97D
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsBreakableSpace(char c)
	{
		return c == ' ' || c == '\u200b';
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0001F78E File Offset: 0x0001D98E
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsSpace(char c)
	{
		return c == ' ' || c == '\u00a0' || c == '\u200b';
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0001F7A7 File Offset: 0x0001D9A7
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsSpace(SGGlyph hGlyph)
	{
		return SGTextProcessing.IsSpace(hGlyph.m_character) || hGlyph == SGSpecialGlyph.l_hNonBreakableZeroWidthSpace;
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001F7C0 File Offset: 0x0001D9C0
	public static void GetGlyphs(SGGlyphCache hGlyphCache, TextPreset hTextPreset, List<string> hText, List<SGGlyph> hGlyphs)
	{
		hGlyphs.Clear();
		int fontSize = hTextPreset.fontSize;
		FontStyle fontStyle = hTextPreset.fontStyle;
		SGTextProcessing.TextProcessing textProcessing = new SGTextProcessing.TextProcessing
		{
			m_nLastSpaceIndex = -1,
			m_bMinTwoWordsPerLine = hTextPreset.minimumTwoWordsPerLine,
			m_hTextHandlerInstance = SGFW.TextHandler,
			m_cCursorChar = hTextPreset.cursorCharacter
		};
		if (textProcessing.m_cCursorChar == '\0')
		{
			textProcessing.m_cCursorChar = '_';
		}
		textProcessing.m_hInteractHandler = InteractHandler.Instance;
		if ((fontStyle & FontStyle.Bold) != FontStyle.Normal)
		{
			textProcessing.m_nBoldCount = 1;
		}
		if ((fontStyle & FontStyle.Italic) != FontStyle.Normal)
		{
			textProcessing.m_nItalicCount = 1;
		}
		if (hTextPreset.underline)
		{
			hGlyphs.Add(SGSpecialGlyph.l_hUnderlineGlyph);
		}
		if (hTextPreset.strike)
		{
			hGlyphs.Add(SGSpecialGlyph.l_hStrikeGlyph);
		}
		int i = 0;
		int count = hText.Count;
		while (i < count)
		{
			SGTextProcessing.Internal_GetGlyphs(hGlyphCache, fontSize, ref fontStyle, hText[i], hGlyphs, ref textProcessing);
			i++;
		}
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x0001F89C File Offset: 0x0001DA9C
	public static SGTextProcessing.WordRangeResult GetNextWordRange(List<SGGlyph> hGlyphs, int nGlyphsCount, float fWordCursorPos, float fMaxLineWidth, int nStartIndex, out int nLastWordIndex)
	{
		SGTextProcessing.WordRangeResult wordRangeResult = SGTextProcessing.WordRangeResult.GlyphsFit;
		nLastWordIndex = nGlyphsCount - 1;
		float num = 0f;
		int i = nStartIndex;
		while (i < nGlyphsCount)
		{
			SGGlyph sgglyph = hGlyphs[i];
			num = fWordCursorPos + sgglyph.m_fMaxX;
			fWordCursorPos += sgglyph.m_fAdvance;
			if (sgglyph.m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.NewLine)
			{
				if (i == nStartIndex)
				{
					nLastWordIndex = i;
					break;
				}
				nLastWordIndex = i - 1;
				break;
			}
			else
			{
				if ((SGTextProcessing.IsBreakableSpace(sgglyph.m_character) || sgglyph.m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.Tab) && i != nStartIndex)
				{
					nLastWordIndex = i - 1;
					break;
				}
				i++;
			}
		}
		if (fMaxLineWidth > 0f && num > fMaxLineWidth)
		{
			wordRangeResult = SGTextProcessing.WordRangeResult.GlyphsNeedLineBreak;
		}
		return wordRangeResult;
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0001F930 File Offset: 0x0001DB30
	public static SGTextProcessing.WordRangeResult GetNextWordRangeDynamic(List<SGGlyph> hGlyphs, int nGlyphsCount, float fWordCursorPos, float fMaxLineWidth, int nStartIndex, out int nLastWordIndex)
	{
		SGTextProcessing.WordRangeResult wordRangeResult = SGTextProcessing.WordRangeResult.GlyphsFit;
		nLastWordIndex = nGlyphsCount - 1;
		float num = 0f;
		int i = nStartIndex;
		while (i < nGlyphsCount)
		{
			SGGlyph sgglyph = hGlyphs[i];
			num = fWordCursorPos + sgglyph.m_fMaxXDynamic;
			fWordCursorPos += sgglyph.m_fAdvanceDynamic;
			if (sgglyph.m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.NewLine)
			{
				if (i == nStartIndex)
				{
					nLastWordIndex = i;
					break;
				}
				nLastWordIndex = i - 1;
				break;
			}
			else
			{
				if ((SGTextProcessing.IsBreakableSpace(sgglyph.m_character) || sgglyph.m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.Tab) && i != nStartIndex)
				{
					nLastWordIndex = i - 1;
					break;
				}
				i++;
			}
		}
		if (fMaxLineWidth > 0f && num > fMaxLineWidth)
		{
			wordRangeResult = SGTextProcessing.WordRangeResult.GlyphsNeedLineBreak;
		}
		return wordRangeResult;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x0001F9C4 File Offset: 0x0001DBC4
	private static bool ProcessStyleModification(string sActualText, int nActualTextLength, ref int nActualTextIterator, ref FontStyle nFontStyle, ref SGTextProcessing.TextProcessing textProcessing)
	{
		if (nActualTextIterator < nActualTextLength - 1)
		{
			char c = sActualText[nActualTextIterator + 1];
			if (c != '/')
			{
				if (c != 'b')
				{
					if (c == 'i')
					{
						if (nActualTextIterator < nActualTextLength - 2 && sActualText[nActualTextIterator + 2] == '>')
						{
							textProcessing.m_nItalicCount++;
							nFontStyle |= FontStyle.Italic;
							nActualTextIterator += 2;
							return true;
						}
					}
				}
				else if (nActualTextIterator < nActualTextLength - 2 && sActualText[nActualTextIterator + 2] == '>')
				{
					textProcessing.m_nBoldCount++;
					nFontStyle |= FontStyle.Bold;
					nActualTextIterator += 2;
					return true;
				}
			}
			else if (nActualTextIterator < nActualTextLength - 3 && sActualText[nActualTextIterator + 3] == '>')
			{
				if (sActualText[nActualTextIterator + 2] == 'b')
				{
					textProcessing.m_nBoldCount = Mathf.Max(textProcessing.m_nBoldCount - 1, 0);
					if (textProcessing.m_nBoldCount == 0)
					{
						nFontStyle &= (FontStyle)(-2);
					}
					nActualTextIterator += 3;
					return true;
				}
				if (sActualText[nActualTextIterator + 2] == 'i')
				{
					textProcessing.m_nItalicCount = Mathf.Max(textProcessing.m_nItalicCount - 1, 0);
					if (textProcessing.m_nItalicCount == 0)
					{
						nFontStyle &= (FontStyle)(-3);
					}
					nActualTextIterator += 3;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400068C RID: 1676
	private static string[] l_sDynamicStringTagContent = new string[] { "My Param1", "My Param2", "My Param3", "My Param4" };

	// Token: 0x0400068D RID: 1677
	private const int StringParamTagLength = 8;

	// Token: 0x02000261 RID: 609
	public enum WordRangeResult
	{
		// Token: 0x040021BA RID: 8634
		GlyphsFit,
		// Token: 0x040021BB RID: 8635
		GlyphsNeedLineBreak
	}

	// Token: 0x02000262 RID: 610
	private struct TextProcessing
	{
		// Token: 0x040021BC RID: 8636
		public int m_nLastSpaceIndex;

		// Token: 0x040021BD RID: 8637
		public int m_nRecusiveDepth;

		// Token: 0x040021BE RID: 8638
		public bool m_bMinTwoWordsPerLine;

		// Token: 0x040021BF RID: 8639
		public SGTextHandler m_hTextHandlerInstance;

		// Token: 0x040021C0 RID: 8640
		public InteractHandler m_hInteractHandler;

		// Token: 0x040021C1 RID: 8641
		public char m_cCursorChar;

		// Token: 0x040021C2 RID: 8642
		public int m_nBoldCount;

		// Token: 0x040021C3 RID: 8643
		public int m_nItalicCount;
	}
}
