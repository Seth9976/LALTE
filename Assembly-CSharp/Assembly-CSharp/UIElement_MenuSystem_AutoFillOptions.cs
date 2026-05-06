using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000195 RID: 405
public static class UIElement_MenuSystem_AutoFillOptions
{
	// Token: 0x060014A2 RID: 5282 RVA: 0x000AE560 File Offset: 0x000AC760
	public static void ReInitResolutions()
	{
		foreach (UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry in UIElement_MenuSystem_AutoFillOptions.l_hResolutions)
		{
			multiOptionEntry.ReleaseString();
		}
		UIElement_MenuSystem_AutoFillOptions.l_hResolutions.Clear();
		UIElement_MenuSystem_AutoFillOptions.l_hResolutionHashSet.Clear();
		foreach (Resolution resolution in Screen.resolutions)
		{
			Vector2Int vector2Int = new Vector2Int(resolution.width, resolution.height);
			if (UIElement_MenuSystem_AutoFillOptions.l_hResolutionHashSet.Add(vector2Int))
			{
				UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry2 = new UIElement_MenuSystem_MenuPage.MultiOptionEntry();
				multiOptionEntry2.label = string.Format("{0}x{1}", resolution.width, resolution.height);
				multiOptionEntry2.m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Resolution_Autofill;
				multiOptionEntry2.m_nUserData0 = resolution.width;
				multiOptionEntry2.m_nUserData1 = resolution.height;
				UIElement_MenuSystem_AutoFillOptions.l_hResolutions.Add(multiOptionEntry2);
			}
		}
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x000AE668 File Offset: 0x000AC868
	public static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> GetResolutions()
	{
		if (UIElement_MenuSystem_AutoFillOptions.l_hResolutions.Count == 0)
		{
			UIElement_MenuSystem_AutoFillOptions.ReInitResolutions();
		}
		return UIElement_MenuSystem_AutoFillOptions.l_hResolutions;
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x000AE680 File Offset: 0x000AC880
	public static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> GetVibrationSettings()
	{
		if (UIElement_MenuSystem_AutoFillOptions.l_hVibrationSettings.Count == 0)
		{
			UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = new UIElement_MenuSystem_MenuPage.MultiOptionEntry();
			multiOptionEntry.m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Vibration_Autofill;
			multiOptionEntry.m_nUserData0 = 0;
			multiOptionEntry.label = "SGT_MENU_COMMON_OFF";
			UIElement_MenuSystem_AutoFillOptions.l_hVibrationSettings.Add(multiOptionEntry);
			multiOptionEntry = new UIElement_MenuSystem_MenuPage.MultiOptionEntry();
			multiOptionEntry.m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Vibration_Autofill;
			multiOptionEntry.m_nUserData0 = 2;
			multiOptionEntry.label = "SGT_MENU_COMMON_ON";
			UIElement_MenuSystem_AutoFillOptions.l_hVibrationSettings.Add(multiOptionEntry);
		}
		return UIElement_MenuSystem_AutoFillOptions.l_hVibrationSettings;
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x000AE6F4 File Offset: 0x000AC8F4
	public static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> CreateOnOffSettings()
	{
		return new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>
		{
			new UIElement_MenuSystem_MenuPage.MultiOptionEntry
			{
				m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Off,
				m_nUserData0 = 0,
				label = "SGT_MENU_COMMON_OFF"
			},
			new UIElement_MenuSystem_MenuPage.MultiOptionEntry
			{
				m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.On,
				m_nUserData0 = 1,
				label = "SGT_MENU_COMMON_ON"
			}
		};
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x000AE754 File Offset: 0x000AC954
	public static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> CreateYesNoSettings()
	{
		return new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>
		{
			new UIElement_MenuSystem_MenuPage.MultiOptionEntry
			{
				m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Off,
				m_nUserData0 = 0,
				label = "SGT_MENU_COMMON_NO"
			},
			new UIElement_MenuSystem_MenuPage.MultiOptionEntry
			{
				m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.On,
				m_nUserData0 = 1,
				label = "SGT_MENU_COMMON_YES"
			}
		};
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x000AE7B4 File Offset: 0x000AC9B4
	public static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> GetLanguagesSetting()
	{
		if (UIElement_MenuSystem_AutoFillOptions.l_hLanguages.Count == 0)
		{
			List<SGLocalizationConfig.LanguageConfig> tempValidLanguagesList = SGLocalizationConfig.GetTempValidLanguagesList();
			int i = 0;
			int count = tempValidLanguagesList.Count;
			while (i < count)
			{
				SGLocalizationConfig.LanguageConfig languageConfig = tempValidLanguagesList[i];
				UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = new UIElement_MenuSystem_MenuPage.MultiOptionEntry();
				multiOptionEntry.m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Language_Autofill;
				multiOptionEntry.m_nUserData0 = (int)languageConfig.languageID;
				multiOptionEntry.label = languageConfig.menuDisplayName;
				UIElement_MenuSystem_AutoFillOptions.l_hLanguages.Add(multiOptionEntry);
				i++;
			}
		}
		return UIElement_MenuSystem_AutoFillOptions.l_hLanguages;
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x000AE828 File Offset: 0x000ACA28
	public static void InitOptions()
	{
		UIElement_MenuSystem_AutoFillOptions.GetResolutions();
		UIElement_MenuSystem_AutoFillOptions.GetVibrationSettings();
		UIElement_MenuSystem_AutoFillOptions.GetLanguagesSetting();
	}

	// Token: 0x040018BF RID: 6335
	private static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> l_hResolutions = new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>();

	// Token: 0x040018C0 RID: 6336
	private static HashSet<Vector2Int> l_hResolutionHashSet = new HashSet<Vector2Int>();

	// Token: 0x040018C1 RID: 6337
	private static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> l_hVibrationSettings = new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>();

	// Token: 0x040018C2 RID: 6338
	private static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> l_hLanguages = new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>();
}
