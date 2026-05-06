using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000069 RID: 105
[CreateAssetMenu(fileName = "New Localization Cache", menuName = "Perspective Asset/Localization Cache", order = -500)]
public class SGLocalizationCache : ScriptableObject
{
	// Token: 0x06000483 RID: 1155 RVA: 0x0001D868 File Offset: 0x0001BA68
	public List<SGLocalizationCache.CachedUnscaledCharacterInfo> GetUnscaledCharacterInfoForFont(Font hFont)
	{
		int i = 0;
		int count = this.unscaledCharacterCache.Count;
		while (i < count)
		{
			if (this.unscaledCharacterCache[i].font == hFont)
			{
				return this.unscaledCharacterCache[i].unscaledCharacterInfos;
			}
			i++;
		}
		return null;
	}

	// Token: 0x0400063B RID: 1595
	private static List<SGGlyph> l_hTempGlyphList = new List<SGGlyph>(512);

	// Token: 0x0400063C RID: 1596
	public List<SGLocalizationCache.FontAndUnscaledCharacterInfo> unscaledCharacterCache = new List<SGLocalizationCache.FontAndUnscaledCharacterInfo>();

	// Token: 0x0400063D RID: 1597
	public List<SGLocalizationCache.CacheWarmup> cacheWarmup = new List<SGLocalizationCache.CacheWarmup>();

	// Token: 0x0400063E RID: 1598
	public List<SGLocalizationCache.ProcessedText> processedText = new List<SGLocalizationCache.ProcessedText>();

	// Token: 0x02000258 RID: 600
	[Serializable]
	public struct CachedUnscaledCharacterInfo
	{
		// Token: 0x06001BAA RID: 7082 RVA: 0x000E3BCC File Offset: 0x000E1DCC
		public CachedUnscaledCharacterInfo(uint nKey, CharacterInfo hCharacterInfo)
		{
			this.key = nKey;
			this.index = hCharacterInfo.index;
			this.vert = hCharacterInfo.vert;
			this.width = hCharacterInfo.width;
			this.size = hCharacterInfo.size;
			this.style = hCharacterInfo.style;
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000E3C1C File Offset: 0x000E1E1C
		public CharacterInfo GetCharacterInfo()
		{
			return new CharacterInfo
			{
				index = this.index,
				vert = this.vert,
				width = this.width,
				size = this.size,
				style = this.style
			};
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000E3C73 File Offset: 0x000E1E73
		public static int Sort(SGLocalizationCache.CachedUnscaledCharacterInfo a, SGLocalizationCache.CachedUnscaledCharacterInfo b)
		{
			if (a.key < b.key)
			{
				return -1;
			}
			if (a.key > b.key)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04002187 RID: 8583
		public uint key;

		// Token: 0x04002188 RID: 8584
		public int index;

		// Token: 0x04002189 RID: 8585
		public Rect vert;

		// Token: 0x0400218A RID: 8586
		public float width;

		// Token: 0x0400218B RID: 8587
		public int size;

		// Token: 0x0400218C RID: 8588
		public FontStyle style;
	}

	// Token: 0x02000259 RID: 601
	[Serializable]
	public class FontAndUnscaledCharacterInfo
	{
		// Token: 0x06001BAD RID: 7085 RVA: 0x000E3C96 File Offset: 0x000E1E96
		public void Sort()
		{
			this.unscaledCharacterInfos.Sort(new Comparison<SGLocalizationCache.CachedUnscaledCharacterInfo>(SGLocalizationCache.CachedUnscaledCharacterInfo.Sort));
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000E3CAF File Offset: 0x000E1EAF
		public static int Sort(SGLocalizationCache.FontAndUnscaledCharacterInfo a, SGLocalizationCache.FontAndUnscaledCharacterInfo b)
		{
			return a.font.name.CompareTo(b.font.name);
		}

		// Token: 0x0400218D RID: 8589
		public Font font;

		// Token: 0x0400218E RID: 8590
		public List<SGLocalizationCache.CachedUnscaledCharacterInfo> unscaledCharacterInfos = new List<SGLocalizationCache.CachedUnscaledCharacterInfo>();
	}

	// Token: 0x0200025A RID: 602
	[Serializable]
	public class CacheWarmup
	{
		// Token: 0x06001BB0 RID: 7088 RVA: 0x000E3CDF File Offset: 0x000E1EDF
		public void RuntimeWarmup()
		{
		}

		// Token: 0x0400218F RID: 8591
		public TextPreset textPreset;

		// Token: 0x04002190 RID: 8592
		public SGGlyphCache.FontScaling fontScaling;

		// Token: 0x04002191 RID: 8593
		public string normalString;

		// Token: 0x04002192 RID: 8594
		public string boldString;

		// Token: 0x04002193 RID: 8595
		public string italicString;

		// Token: 0x04002194 RID: 8596
		public string boldAndItalicString;
	}

	// Token: 0x0200025B RID: 603
	[Serializable]
	public struct ProcessedText
	{
		// Token: 0x04002195 RID: 8597
		public string tag;

		// Token: 0x04002196 RID: 8598
		public string text;
	}
}
