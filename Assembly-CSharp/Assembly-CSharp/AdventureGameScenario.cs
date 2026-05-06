using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C3 RID: 195
public class AdventureGameScenario : MonoBehaviour
{
	// Token: 0x06000952 RID: 2386 RVA: 0x00041087 File Offset: 0x0003F287
	public string GetHistoryText()
	{
		return LevelLocalizationTools.SelectString(this.historyText, this.historyTextTag);
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x0004109A File Offset: 0x0003F29A
	public string GetContemplateDisplayName()
	{
		return LevelLocalizationTools.SelectString(this.contemplateDisplayName, this.contemplateDisplayNameTag);
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x000410AD File Offset: 0x0003F2AD
	public string GetScenarioIntroText(int nIndex)
	{
		return LevelLocalizationTools.SelectString(this.scenarioIntroTexts[nIndex], this.scenarioIntroTextsTags[nIndex]);
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x000410C8 File Offset: 0x0003F2C8
	private static bool NeedsLocalization(string sText)
	{
		return !string.IsNullOrEmpty(sText) && !sText.StartsWith("SGT_");
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x000410E4 File Offset: 0x0003F2E4
	public void InitRuntimeTags()
	{
		string text = LevelLocalizationTools.CreateGeneratedTagBase("ADV_SCENARIO_" + LevelLocalizationTools.SanitizeStringForTagUsage(string.IsNullOrEmpty(this.localizationTag) ? base.name : this.localizationTag));
		if (AdventureGameScenario.NeedsLocalization(this.contemplateDisplayName))
		{
			this.contemplateDisplayNameTag = string.Format("{0}_CONTEMPLATE_NAME", text);
		}
		if (AdventureGameScenario.NeedsLocalization(this.historyText))
		{
			this.historyTextTag = string.Format("{0}_HISTORY_TEXT", text);
		}
		this.scenarioIntroTextsTags = new string[this.scenarioIntroTexts.Count];
		int i = 0;
		int num = this.scenarioIntroTextsTags.Length;
		while (i < num)
		{
			if (AdventureGameScenario.NeedsLocalization(this.scenarioIntroTexts[i]))
			{
				this.scenarioIntroTextsTags[i] = string.Format("{0}_INTRO{1:00}", text, i + 1);
			}
			i++;
		}
		foreach (AdventureGameScene adventureGameScene in base.GetComponentsInChildren<AdventureGameScene>(true))
		{
			string text2 = string.Format("{0}_SCENE_{1}", text, LevelLocalizationTools.SanitizeStringForTagUsage(string.IsNullOrEmpty(adventureGameScene.localizationTag) ? adventureGameScene.name : adventureGameScene.localizationTag));
			if (AdventureGameScenario.NeedsLocalization(adventureGameScene.overviewText))
			{
				adventureGameScene.overviewTextTag = string.Format("{0}_OVERVIEW", text2);
			}
			if (AdventureGameScenario.NeedsLocalization(adventureGameScene.introText))
			{
				adventureGameScene.introTextTag = string.Format("{0}_INTRO{1:00}", text2, 1);
			}
			adventureGameScene.followingIntroTextsTags = new string[adventureGameScene.followingIntroTexts.Count];
			int k = 0;
			int count = adventureGameScene.followingIntroTexts.Count;
			while (k < count)
			{
				if (AdventureGameScenario.NeedsLocalization(adventureGameScene.followingIntroTexts[k]))
				{
					adventureGameScene.followingIntroTextsTags[k] = string.Format("{0}_INTRO{1:00}", text2, k + 2);
				}
				k++;
			}
			foreach (AdventureGameHotSpot adventureGameHotSpot in adventureGameScene.GetComponentsInChildren<AdventureGameHotSpot>(true))
			{
				string text3 = string.Format("{0}_H_{1}", text2, LevelLocalizationTools.SanitizeStringForTagUsage(adventureGameHotSpot.name));
				if (AdventureGameScenario.NeedsLocalization(adventureGameHotSpot.hoverText))
				{
					string text4;
					if (LevelLocalizationTools.GetCommonTag(adventureGameHotSpot.hoverText, out text4))
					{
						adventureGameHotSpot.hoverTextTag = text4;
					}
					else
					{
						adventureGameHotSpot.hoverTextTag = string.Format("{0}_HOVER", text3);
					}
				}
				string text5 = string.Format("{0}_S{1:00}", text3, 1);
				AdventureGameScenario.LocalizeHotSpotState(adventureGameHotSpot.defaultState, text5);
				int m = 0;
				int count2 = adventureGameHotSpot.additionalStates.Count;
				while (m < count2)
				{
					text5 = string.Format("{0}_S{1:00}", text5, m + 2);
					AdventureGameScenario.LocalizeHotSpotState(adventureGameHotSpot.additionalStates[m], text5);
					m++;
				}
			}
		}
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x000413AC File Offset: 0x0003F5AC
	private static void LocalizeHotSpotState(AdventureGameHotSpot.State hState, string sStateBaseTag)
	{
		if (AdventureGameScenario.NeedsLocalization(hState.inspectText))
		{
			hState.inspectTextTag = string.Format("{0}_INSPECT{1:00}", sStateBaseTag, 1);
		}
		hState.followingInspectTextTags = new string[hState.followingInspectText.Count];
		int i = 0;
		int count = hState.followingInspectText.Count;
		while (i < count)
		{
			if (AdventureGameScenario.NeedsLocalization(hState.followingInspectText[i]))
			{
				hState.followingInspectTextTags[i] = string.Format("{0}_INSPECT{1:00}", sStateBaseTag, i + 2);
			}
			i++;
		}
	}

	// Token: 0x04000A08 RID: 2568
	public string localizationTag;

	// Token: 0x04000A09 RID: 2569
	[InteractDollarLocation]
	public int dollarLocation;

	// Token: 0x04000A0A RID: 2570
	public AudioPreset introTextJingle;

	// Token: 0x04000A0B RID: 2571
	public AudioPreset backgroundLoop;

	// Token: 0x04000A0C RID: 2572
	public AdventureGameScene startScene;

	// Token: 0x04000A0D RID: 2573
	public AdventureGameCondition disableCursor;

	// Token: 0x04000A0E RID: 2574
	public bool useTextPrinting = true;

	// Token: 0x04000A0F RID: 2575
	public bool isMemory;

	// Token: 0x04000A10 RID: 2576
	public string contemplateDisplayName;

	// Token: 0x04000A11 RID: 2577
	[NonSerialized]
	public string contemplateDisplayNameTag;

	// Token: 0x04000A12 RID: 2578
	public InventoryItem disc;

	// Token: 0x04000A13 RID: 2579
	public AdventureGameScenario memory;

	// Token: 0x04000A14 RID: 2580
	public string historyText;

	// Token: 0x04000A15 RID: 2581
	[NonSerialized]
	public string historyTextTag;

	// Token: 0x04000A16 RID: 2582
	[TextArea(4, 4)]
	public List<string> scenarioIntroTexts = new List<string>();

	// Token: 0x04000A17 RID: 2583
	[NonSerialized]
	public string[] scenarioIntroTextsTags;

	// Token: 0x04000A18 RID: 2584
	public List<AdventureGameScenario.BackgroundLoopOverride> backgroundLoopOverrides = new List<AdventureGameScenario.BackgroundLoopOverride>();

	// Token: 0x020002C9 RID: 713
	[Serializable]
	public class BackgroundLoopOverride
	{
		// Token: 0x0400240C RID: 9228
		public float fadeTime = 0.1f;

		// Token: 0x0400240D RID: 9229
		public AudioPreset audioPreset;

		// Token: 0x0400240E RID: 9230
		public List<AdventureGameCondition> conditions = new List<AdventureGameCondition>();

		// Token: 0x0400240F RID: 9231
		public List<AdventureGameCondition> blockingConditions = new List<AdventureGameCondition>();
	}
}
