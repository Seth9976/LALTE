using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C4 RID: 196
public class AdventureGameScene : MonoBehaviour
{
	// Token: 0x06000959 RID: 2393 RVA: 0x0004145E File Offset: 0x0003F65E
	public string GetOverviewText()
	{
		return LevelLocalizationTools.SelectString(this.overviewText, this.overviewTextTag);
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00041471 File Offset: 0x0003F671
	public bool HasIntroText()
	{
		return !string.IsNullOrEmpty(this.introText);
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x00041481 File Offset: 0x0003F681
	public string GetIntroText(int nIndex)
	{
		if (nIndex == -1)
		{
			return LevelLocalizationTools.SelectString(this.introText, this.introTextTag);
		}
		return LevelLocalizationTools.SelectString(this.followingIntroTexts[nIndex], this.followingIntroTextsTags[nIndex]);
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x000414B2 File Offset: 0x0003F6B2
	public Texture2D GetImage(int nIndex)
	{
		if (this.images.Count == 0)
		{
			return null;
		}
		nIndex %= this.images.Count;
		return this.images[nIndex];
	}

	// Token: 0x04000A19 RID: 2585
	public string localizationTag;

	// Token: 0x04000A1A RID: 2586
	public AdventureGameConfig config;

	// Token: 0x04000A1B RID: 2587
	public AudioPreset onShowJingle;

	// Token: 0x04000A1C RID: 2588
	public AudioPreset backAudioOverride;

	// Token: 0x04000A1D RID: 2589
	public AdventureGameScene.SceneType sceneType;

	// Token: 0x04000A1E RID: 2590
	public float backgroundLoopVolume = 1f;

	// Token: 0x04000A1F RID: 2591
	public float backgroundLoopOverrideVolume = 1f;

	// Token: 0x04000A20 RID: 2592
	public List<Texture2D> images = new List<Texture2D>();

	// Token: 0x04000A21 RID: 2593
	[TextArea(4, 4)]
	public string overviewText = string.Empty;

	// Token: 0x04000A22 RID: 2594
	[NonSerialized]
	public string overviewTextTag = string.Empty;

	// Token: 0x04000A23 RID: 2595
	[Min(0f)]
	public float introTextDelay;

	// Token: 0x04000A24 RID: 2596
	[TextArea(4, 4)]
	public string introText = string.Empty;

	// Token: 0x04000A25 RID: 2597
	[NonSerialized]
	public string introTextTag = string.Empty;

	// Token: 0x04000A26 RID: 2598
	[TextArea(4, 4)]
	public List<string> followingIntroTexts = new List<string>();

	// Token: 0x04000A27 RID: 2599
	[NonSerialized]
	public string[] followingIntroTextsTags;

	// Token: 0x020002CA RID: 714
	public enum SceneType
	{
		// Token: 0x04002411 RID: 9233
		ImageAndHotSpots,
		// Token: 0x04002412 RID: 9234
		ImageWithIntroTexts,
		// Token: 0x04002413 RID: 9235
		LogicControlTextOptions
	}
}
