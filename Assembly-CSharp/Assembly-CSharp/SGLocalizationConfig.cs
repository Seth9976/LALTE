using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200006A RID: 106
public class SGLocalizationConfig : ScriptableObject
{
	// Token: 0x06000486 RID: 1158 RVA: 0x0001D8F3 File Offset: 0x0001BAF3
	public static SGLocalizationConfig GetInstance()
	{
		if (SGLocalizationConfig.l_hInstance == null)
		{
			SGLocalizationConfig.l_hInstance = Resources.Load<SGLocalizationConfig>("Localization/localizationConfig");
		}
		return SGLocalizationConfig.l_hInstance;
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x0001D918 File Offset: 0x0001BB18
	public static SGLocalizationConfig.LanguageConfig GetLanguageConfig(SGTextHandler.Language nLanguage)
	{
		SGLocalizationConfig instance = SGLocalizationConfig.GetInstance();
		int i = 0;
		int count = instance.languages.Count;
		while (i < count)
		{
			SGLocalizationConfig.LanguageConfig languageConfig = instance.languages[i];
			if (languageConfig.languageID == nLanguage)
			{
				return languageConfig;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x0001D95C File Offset: 0x0001BB5C
	public static string GetLanguageLocHeader(SGTextHandler.Language nLanguage)
	{
		if (nLanguage == SGTextHandler.Language.English)
		{
			return "English";
		}
		SGLocalizationConfig.LanguageConfig languageConfig = SGLocalizationConfig.GetLanguageConfig(nLanguage);
		if (languageConfig != null)
		{
			return languageConfig.locDocHeader;
		}
		return string.Format("Unsupported Language: {0}", nLanguage);
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x0001D994 File Offset: 0x0001BB94
	public static string GetLocalizedLanguageName(SGTextHandler.Language nLanguage)
	{
		if (nLanguage == SGTextHandler.Language.English)
		{
			return "English";
		}
		SGLocalizationConfig.LanguageConfig languageConfig = SGLocalizationConfig.GetLanguageConfig(nLanguage);
		if (languageConfig != null)
		{
			return languageConfig.menuDisplayName;
		}
		return string.Format("Unsupported Language: {0}", nLanguage);
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x0001D9CC File Offset: 0x0001BBCC
	public static string GetLanguageResourcePath(SGTextHandler.Language nLanguage)
	{
		if (nLanguage == SGTextHandler.Language.English)
		{
			return "Localization/loc_english";
		}
		SGLocalizationConfig.LanguageConfig languageConfig = SGLocalizationConfig.GetLanguageConfig(nLanguage);
		if (languageConfig != null)
		{
			return languageConfig.resourcePath;
		}
		Debug.LogErrorFormat("Couldn't find path for language {0}, returning english", new object[] { nLanguage });
		return "Localization/loc_english";
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x0001DA14 File Offset: 0x0001BC14
	public static SGTextHandler.Language GetValidatedLanguage(SGTextHandler.Language nLanguage)
	{
		List<SGLocalizationConfig.LanguageConfig> tempValidLanguagesList = SGLocalizationConfig.GetTempValidLanguagesList();
		int i = 0;
		int count = tempValidLanguagesList.Count;
		while (i < count)
		{
			if (tempValidLanguagesList[i].languageID == nLanguage)
			{
				return nLanguage;
			}
			i++;
		}
		return SGTextHandler.Language.English;
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x0001DA4C File Offset: 0x0001BC4C
	public static List<SGLocalizationConfig.LanguageConfig> GetTempValidLanguagesList()
	{
		SGLocalizationConfig instance = SGLocalizationConfig.GetInstance();
		SGLocalizationConfig.l_hTempLanguages.Clear();
		instance.GetValidLanguages(SGLocalizationConfig.l_hTempLanguages);
		return SGLocalizationConfig.l_hTempLanguages;
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x0001DA6C File Offset: 0x0001BC6C
	private void GetValidLanguages(List<SGLocalizationConfig.LanguageConfig> hLanguagesOut)
	{
		hLanguagesOut.Clear();
		int i = 0;
		int count = this.languages.Count;
		while (i < count)
		{
			SGLocalizationConfig.LanguageConfig languageConfig = this.languages[i];
			if (languageConfig.enabled && languageConfig.languageID != SGTextHandler.Language.Invalid && !string.IsNullOrEmpty(languageConfig.resourcePath))
			{
				hLanguagesOut.Add(languageConfig);
			}
			i++;
		}
	}

	// Token: 0x0400063F RID: 1599
	private static SGLocalizationConfig l_hInstance = null;

	// Token: 0x04000640 RID: 1600
	[SerializeField]
	private List<SGLocalizationConfig.LanguageConfig> languages = new List<SGLocalizationConfig.LanguageConfig>();

	// Token: 0x04000641 RID: 1601
	private static List<SGLocalizationConfig.LanguageConfig> l_hTempLanguages = new List<SGLocalizationConfig.LanguageConfig>(10);

	// Token: 0x0200025C RID: 604
	[Serializable]
	public class LanguageConfig
	{
		// Token: 0x04002197 RID: 8599
		public SGTextHandler.Language languageID;

		// Token: 0x04002198 RID: 8600
		public string menuDisplayName;

		// Token: 0x04002199 RID: 8601
		public string locDocHeader;

		// Token: 0x0400219A RID: 8602
		public string resourcePath;

		// Token: 0x0400219B RID: 8603
		public bool enabled;
	}
}
