using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000068 RID: 104
[CreateAssetMenu(fileName = "New Localization", menuName = "Perspective Asset/Localization", order = -500)]
public class SGLocalization : ScriptableObject, ISerializationCallbackReceiver
{
	// Token: 0x06000471 RID: 1137 RVA: 0x0001D390 File Offset: 0x0001B590
	private SGLocalization.FontConfig GetFontConfig(SGLocalization.FontType nFontType)
	{
		switch (nFontType)
		{
		case SGLocalization.FontType.Default:
			return this.fontDefault;
		case SGLocalization.FontType.Font01:
			return this.font01;
		case SGLocalization.FontType.Font02:
			return this.font02;
		case SGLocalization.FontType.Font03:
			return this.font03;
		case SGLocalization.FontType.Font04:
			return this.font04;
		case SGLocalization.FontType.Font05:
			return this.font05;
		case SGLocalization.FontType.Font06:
			return this.font06;
		case SGLocalization.FontType.Font07:
			return this.font07;
		case SGLocalization.FontType.Font08:
			return this.font08;
		case SGLocalization.FontType.Font09:
			return this.font09;
		default:
			return this.fontDefault;
		}
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x0001D419 File Offset: 0x0001B619
	public Material GetFontMaterial(SGLocalization.FontType nFontType)
	{
		return this.fontMaterial;
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x0001D424 File Offset: 0x0001B624
	public Font GetFont(SGLocalization.FontType nFontType)
	{
		SGLocalization.FontConfig fontConfig = this.GetFontConfig(nFontType);
		if (!(fontConfig.font == null))
		{
			return fontConfig.font;
		}
		return this.fontDefault.font;
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x0001D459 File Offset: 0x0001B659
	public float GetFontSizeScaling(SGLocalization.FontType nFontType)
	{
		return this.GetFontConfig(nFontType).fontSizeScaling;
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x0001D468 File Offset: 0x0001B668
	public float GetLineHeightScaling(SGLocalization.FontType nFontType)
	{
		SGLocalization.FontConfig fontConfig = this.GetFontConfig(nFontType);
		return fontConfig.lineHeightScaling * fontConfig.fontSizeScaling;
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x0001D48C File Offset: 0x0001B68C
	public float GetLineHeightScalingFromFont(SGLocalization.FontType nFontType)
	{
		SGLocalization.FontConfig fontConfig = this.GetFontConfig(nFontType);
		return fontConfig.lineHeightScalingFromFont * fontConfig.fontSizeScaling;
	}

	// Token: 0x06000477 RID: 1143 RVA: 0x0001D4B0 File Offset: 0x0001B6B0
	public string GetLocalizedString(string sTag)
	{
		string text;
		if (this.m_hRuntimeLookup.TryGetValue(sTag, out text))
		{
			return text;
		}
		return sTag;
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x0001D4D0 File Offset: 0x0001B6D0
	public void OnLanguageApplied()
	{
		if (this.localizationCache != null && this.localizationCache.processedText.Count != 0)
		{
			this.InitRuntimeLookupFromCache();
			return;
		}
		this.InitRuntimeLookup();
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x0001D500 File Offset: 0x0001B700
	public void UnloadResources(SGLocalization hNextLocalization)
	{
		if (hNextLocalization != null)
		{
			foreach (Font font in this.fonts)
			{
				if (!hNextLocalization.fonts.Contains(font))
				{
					SGLocalization.l_hTempFontsList.Add(font);
				}
			}
		}
		int i = 0;
		int count = SGLocalization.l_hTempFontsList.Count;
		while (i < count)
		{
			Font font2 = SGLocalization.l_hTempFontsList[i];
			Material material = font2.material;
			Texture mainTexture = material.mainTexture;
			if (mainTexture != null)
			{
				Resources.UnloadAsset(mainTexture);
			}
			if (material != null)
			{
				Resources.UnloadAsset(material);
			}
			Resources.UnloadAsset(font2);
			i++;
		}
		SGLocalization.l_hTempFontsList.Clear();
		if (this.localizationCache != null)
		{
			Resources.UnloadAsset(this.localizationCache);
		}
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x0001D5EC File Offset: 0x0001B7EC
	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x0001D5EE File Offset: 0x0001B7EE
	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x0001D5F0 File Offset: 0x0001B7F0
	private bool ProcessTag(ref string sTag)
	{
		if (SGTextHandler.IsTag(sTag))
		{
			return true;
		}
		if (sTag.StartsWith("STEAM_"))
		{
			sTag = sTag.Substring("STEAM_".Length);
			return true;
		}
		return false;
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x0001D624 File Offset: 0x0001B824
	private void SetRuntimeString(string sTag, string sText)
	{
		this.ProcessTag(ref sTag);
		switch (this.postLoadProcessing)
		{
		case SGLocalization.PostLoadProcessing.EastAsian_Japanese:
			this.m_hRuntimeLookup[sTag] = SGEastAsianTextProcessing.Japanese.Process(sText);
			return;
		case SGLocalization.PostLoadProcessing.EastAsian_Korean:
			this.m_hRuntimeLookup[sTag] = SGEastAsianTextProcessing.Korean.Process(sText);
			return;
		case SGLocalization.PostLoadProcessing.EastAsian_SimplifiedChinese:
			this.m_hRuntimeLookup[sTag] = SGEastAsianTextProcessing.SimplifiedChinese.Process(sText);
			return;
		case SGLocalization.PostLoadProcessing.EastAsian_TraditionalChinese:
			this.m_hRuntimeLookup[sTag] = SGEastAsianTextProcessing.TraditionalChinese.Process(sText);
			return;
		default:
			this.m_hRuntimeLookup[sTag] = sText;
			return;
		}
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x0001D6B4 File Offset: 0x0001B8B4
	private void InitRuntimeLookupFromCache()
	{
		this.m_hRuntimeLookup.Clear();
		int i = 0;
		int count = this.localizationCache.processedText.Count;
		while (i < count)
		{
			SGLocalizationCache.ProcessedText processedText = this.localizationCache.processedText[i];
			string tag = processedText.tag;
			this.ProcessTag(ref tag);
			this.m_hRuntimeLookup[tag] = processedText.text;
			i++;
		}
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x0001D720 File Offset: 0x0001B920
	private void InitRuntimeLookup()
	{
		this.m_hRuntimeLookup.Clear();
		foreach (SGLocalization.TagStringPair tagStringPair in this.strings)
		{
			this.SetRuntimeString(tagStringPair.m_sTag, tagStringPair.m_sText);
		}
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x0001D78C File Offset: 0x0001B98C
	public static string CleanupString(string sText)
	{
		return sText.Replace("\r", "").Trim(' ');
	}

	// Token: 0x04000626 RID: 1574
	public const string NOT_TRANSLATED = "NOT_TRANSLATED";

	// Token: 0x04000627 RID: 1575
	public SGLocalization.PostLoadProcessing postLoadProcessing;

	// Token: 0x04000628 RID: 1576
	public Material fontMaterial;

	// Token: 0x04000629 RID: 1577
	[FormerlySerializedAs("defaultFontConfig")]
	public SGLocalization.FontConfig fontDefault = new SGLocalization.FontConfig();

	// Token: 0x0400062A RID: 1578
	[FormerlySerializedAs("menuFontConfig")]
	public SGLocalization.FontConfig font01 = new SGLocalization.FontConfig();

	// Token: 0x0400062B RID: 1579
	[FormerlySerializedAs("interactFontConfig")]
	public SGLocalization.FontConfig font02 = new SGLocalization.FontConfig();

	// Token: 0x0400062C RID: 1580
	[FormerlySerializedAs("subtitleFontConfig")]
	public SGLocalization.FontConfig font03 = new SGLocalization.FontConfig();

	// Token: 0x0400062D RID: 1581
	[FormerlySerializedAs("proseFontConfig")]
	public SGLocalization.FontConfig font04 = new SGLocalization.FontConfig();

	// Token: 0x0400062E RID: 1582
	public SGLocalization.FontConfig font05 = new SGLocalization.FontConfig();

	// Token: 0x0400062F RID: 1583
	public SGLocalization.FontConfig font06 = new SGLocalization.FontConfig();

	// Token: 0x04000630 RID: 1584
	public SGLocalization.FontConfig font07 = new SGLocalization.FontConfig();

	// Token: 0x04000631 RID: 1585
	public SGLocalization.FontConfig font08 = new SGLocalization.FontConfig();

	// Token: 0x04000632 RID: 1586
	public SGLocalization.FontConfig font09 = new SGLocalization.FontConfig();

	// Token: 0x04000633 RID: 1587
	[Header("Enabled Font Styles")]
	public bool enableBoldCharacters = true;

	// Token: 0x04000634 RID: 1588
	public bool enableItalicCharacters = true;

	// Token: 0x04000635 RID: 1589
	[HideInInspector]
	public List<SGLocalization.TagStringPair> strings = new List<SGLocalization.TagStringPair>();

	// Token: 0x04000636 RID: 1590
	[SGReadOnly]
	public List<Font> fonts = new List<Font>();

	// Token: 0x04000637 RID: 1591
	private Dictionary<string, string> m_hRuntimeLookup = new Dictionary<string, string>();

	// Token: 0x04000638 RID: 1592
	public SGLocalizationCache localizationCache;

	// Token: 0x04000639 RID: 1593
	private static List<Font> l_hTempFontsList = new List<Font>(8);

	// Token: 0x0400063A RID: 1594
	private const string PlatformTag = "STEAM_";

	// Token: 0x02000253 RID: 595
	public enum PostLoadProcessing
	{
		// Token: 0x0400216A RID: 8554
		None,
		// Token: 0x0400216B RID: 8555
		EastAsian_Japanese,
		// Token: 0x0400216C RID: 8556
		EastAsian_Korean,
		// Token: 0x0400216D RID: 8557
		EastAsian_SimplifiedChinese,
		// Token: 0x0400216E RID: 8558
		EastAsian_TraditionalChinese
	}

	// Token: 0x02000254 RID: 596
	public enum FontType
	{
		// Token: 0x04002170 RID: 8560
		Default,
		// Token: 0x04002171 RID: 8561
		Font01,
		// Token: 0x04002172 RID: 8562
		Font02,
		// Token: 0x04002173 RID: 8563
		Font03,
		// Token: 0x04002174 RID: 8564
		Font04,
		// Token: 0x04002175 RID: 8565
		Font05,
		// Token: 0x04002176 RID: 8566
		Font06,
		// Token: 0x04002177 RID: 8567
		Font07,
		// Token: 0x04002178 RID: 8568
		Font08,
		// Token: 0x04002179 RID: 8569
		Font09
	}

	// Token: 0x02000255 RID: 597
	public enum LocFlag
	{
		// Token: 0x0400217B RID: 8571
		None,
		// Token: 0x0400217C RID: 8572
		Multiline,
		// Token: 0x0400217D RID: 8573
		Dummy = 268435456
	}

	// Token: 0x02000256 RID: 598
	[Serializable]
	public class TagStringPair
	{
		// Token: 0x0400217E RID: 8574
		public string m_sTag = "SGT_NEW_TAG";

		// Token: 0x0400217F RID: 8575
		public string m_sText = "New Text";

		// Token: 0x04002180 RID: 8576
		public SGLocalization.LocFlag m_nFlags;
	}

	// Token: 0x02000257 RID: 599
	[Serializable]
	public class FontConfig
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x000E3A64 File Offset: 0x000E1C64
		public float lineHeightScaling
		{
			get
			{
				if (this.useFontLineScaling && this.font != null)
				{
					return (float)this.font.lineHeight / (float)this.font.fontSize * this.lineScalingMultiplier;
				}
				return this.lineScalingMultiplier * (SGLocalization.FontConfig.defaultLineHeightScaling / Mathf.Max(0.01f, this.fontSizeScaling));
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x000E3AC8 File Offset: 0x000E1CC8
		public float lineHeightScalingFromFont
		{
			get
			{
				if (this.font != null)
				{
					return (float)this.font.lineHeight / (float)this.font.fontSize * this.lineScalingMultiplier;
				}
				return this.lineScalingMultiplier * (SGLocalization.FontConfig.defaultLineHeightScaling / Mathf.Max(0.01f, this.fontSizeScaling));
			}
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x000E3B24 File Offset: 0x000E1D24
		public bool Compare(SGLocalization.FontConfig hOther)
		{
			return this.font == hOther.font && this.fontSizeScaling == hOther.fontSizeScaling && this.lineScalingMultiplier == hOther.lineScalingMultiplier && this.useFontLineScaling == hOther.useFontLineScaling;
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x000E3B70 File Offset: 0x000E1D70
		public void CopyFrom(SGLocalization.FontConfig hOther)
		{
			this.font = hOther.font;
			this.fontSizeScaling = hOther.fontSizeScaling;
			this.lineScalingMultiplier = hOther.lineScalingMultiplier;
			this.useFontLineScaling = hOther.useFontLineScaling;
		}

		// Token: 0x04002181 RID: 8577
		public string desc;

		// Token: 0x04002182 RID: 8578
		public Font font;

		// Token: 0x04002183 RID: 8579
		public float fontSizeScaling = 1f;

		// Token: 0x04002184 RID: 8580
		public bool useFontLineScaling;

		// Token: 0x04002185 RID: 8581
		public float lineScalingMultiplier = 1f;

		// Token: 0x04002186 RID: 8582
		public static readonly float defaultLineHeightScaling = 1.12f;
	}
}
