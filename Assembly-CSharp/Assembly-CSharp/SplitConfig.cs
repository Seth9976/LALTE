using System;
using UnityEngine;

// Token: 0x020001B0 RID: 432
public class SplitConfig : ScriptableObject
{
	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060016B9 RID: 5817 RVA: 0x000CECC8 File Offset: 0x000CCEC8
	public float ORTHOGRAPHICSIZE
	{
		get
		{
			return 90f;
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060016BA RID: 5818 RVA: 0x000CECCF File Offset: 0x000CCECF
	public float GAMESCENE_WIDTH
	{
		get
		{
			return 180f;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060016BB RID: 5819 RVA: 0x000CECD6 File Offset: 0x000CCED6
	public float GAMESCENE_HEIGHT
	{
		get
		{
			return 180f;
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x060016BC RID: 5820 RVA: 0x000CECDD File Offset: 0x000CCEDD
	public float GAMESCENE_HALFWIDTH
	{
		get
		{
			return this.GAMESCENE_WIDTH / 2f;
		}
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x060016BD RID: 5821 RVA: 0x000CECEB File Offset: 0x000CCEEB
	public float GAMESCENE_HALFHEIGHT
	{
		get
		{
			return this.GAMESCENE_HEIGHT / 2f;
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x060016BE RID: 5822 RVA: 0x000CECF9 File Offset: 0x000CCEF9
	public int BOARDWIDTH
	{
		get
		{
			return 128;
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x060016BF RID: 5823 RVA: 0x000CED00 File Offset: 0x000CCF00
	public int BOARDHEIGHT
	{
		get
		{
			return 128;
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x060016C0 RID: 5824 RVA: 0x000CED07 File Offset: 0x000CCF07
	public float BOARDOFFSETY
	{
		get
		{
			return -6f;
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x060016C1 RID: 5825 RVA: 0x000CED0E File Offset: 0x000CCF0E
	public float GROUNDLEVEL
	{
		get
		{
			return -70f;
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x060016C2 RID: 5826 RVA: 0x000CED15 File Offset: 0x000CCF15
	public float BLOCK_LINE_WIDTH
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x060016C3 RID: 5827 RVA: 0x000CED1C File Offset: 0x000CCF1C
	public float BLOCK_ROW_HEIGHT
	{
		get
		{
			return (float)this.BOARDHEIGHT / 16f;
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x060016C4 RID: 5828 RVA: 0x000CED2B File Offset: 0x000CCF2B
	public float BLOCK_COLUMN_WIDTH
	{
		get
		{
			return (float)this.BOARDWIDTH / 8f;
		}
	}

	// Token: 0x04001BEF RID: 7151
	public bool ExplodeEnabled = true;

	// Token: 0x04001BF0 RID: 7152
	public int InitialExplodeCount = 3;

	// Token: 0x04001BF1 RID: 7153
	public int MaxExplodeCount = 5;

	// Token: 0x04001BF2 RID: 7154
	public SplitConfig.ExplodeRules ExplodeRuleSet;

	// Token: 0x04001BF3 RID: 7155
	public SplitConfig.ExplodeIncreaseRules ExplodeIncreaseRuleSet;

	// Token: 0x04001BF4 RID: 7156
	public int SplitsToIncreaseExplode = 100;

	// Token: 0x04001BF5 RID: 7157
	public int NumberBlocksToIncreaseExplode = 1;

	// Token: 0x04001BF6 RID: 7158
	public bool ExplodeChangesDirection;

	// Token: 0x04001BF7 RID: 7159
	public bool ExplodeRemovesOneCountBlocks;

	// Token: 0x04001BF8 RID: 7160
	public SGScriptAudio ExplodeBlockSound = new SGScriptAudio();

	// Token: 0x04001BF9 RID: 7161
	public SGScriptAudio IncreaseExplodeSound = new SGScriptAudio();

	// Token: 0x04001BFA RID: 7162
	[Space(10f)]
	public SplitConfig.NumberBlockHalfRules NumberBlockHalfRuleSet;

	// Token: 0x04001BFB RID: 7163
	[Space(10f)]
	public RenderTexture targetTexture;

	// Token: 0x04001BFC RID: 7164
	[Header("Prefabs")]
	public GameObject blockTemplate;

	// Token: 0x04001BFD RID: 7165
	public GameObject lineTemplate;

	// Token: 0x04001BFE RID: 7166
	public GameObject numbersTemplate;

	// Token: 0x04001BFF RID: 7167
	public GameObject titleScreenTemplate;

	// Token: 0x04001C00 RID: 7168
	[Header("Materials")]
	public Material GAMEMATERIAL_CROSS;

	// Token: 0x04001C01 RID: 7169
	public Material GAMEMATERIAL_SPLIT;

	// Token: 0x04001C02 RID: 7170
	public Material GAMEMATERIAL_NOSPLIT;

	// Token: 0x04001C03 RID: 7171
	public Material GAMEMATERIAL_NOCROSS;

	// Token: 0x04001C04 RID: 7172
	public Material GAMEMATERIAL_DIRECTOR;

	// Token: 0x04001C05 RID: 7173
	public Material GAMEMATERIAL_TITLESCREEN;

	// Token: 0x04001C06 RID: 7174
	public Material GAMEMATERIAL_BLOCK;

	// Token: 0x04001C07 RID: 7175
	public Material GAMEMATERIAL_SELECTOR;

	// Token: 0x04001C08 RID: 7176
	public Material GAMEMATERIAL_DIVIDER;

	// Token: 0x04001C09 RID: 7177
	public Material GAMEMATERIAL_PREVIEWLINE;

	// Token: 0x04001C0A RID: 7178
	public Material GAMEMATERIAL_PREVIEWLINE_NOSPLIT;

	// Token: 0x04001C0B RID: 7179
	public Material GAMEMATERIAL_NUMBERS;

	// Token: 0x04001C0C RID: 7180
	public Material GAMEMATERIAL_MENU_BG;

	// Token: 0x04001C0D RID: 7181
	public Material GAMEMATERIAL_EXPLODEPREVIEW;

	// Token: 0x04001C0E RID: 7182
	public Material GAMEMATERIAL_EXPLODENOSPLIT;

	// Token: 0x04001C0F RID: 7183
	[Header("Sounds")]
	public SGScriptAudio SelectVerticalSound = new SGScriptAudio();

	// Token: 0x04001C10 RID: 7184
	public SGScriptAudio SelectHorizontalSound = new SGScriptAudio();

	// Token: 0x04001C11 RID: 7185
	public SGScriptAudio SelectExplodeSound = new SGScriptAudio();

	// Token: 0x04001C12 RID: 7186
	public SGScriptAudio SelectDeniedSound = new SGScriptAudio();

	// Token: 0x04001C13 RID: 7187
	public SGScriptAudio SplitVerticalSound = new SGScriptAudio();

	// Token: 0x04001C14 RID: 7188
	public SGScriptAudio SplitHorizontalSound = new SGScriptAudio();

	// Token: 0x04001C15 RID: 7189
	public SGScriptAudio SplitDeniedSound = new SGScriptAudio();

	// Token: 0x04001C16 RID: 7190
	public SGScriptAudio NewPointBlocksSound = new SGScriptAudio();

	// Token: 0x04001C17 RID: 7191
	public SGScriptAudio BlocksFallSound = new SGScriptAudio();

	// Token: 0x04001C18 RID: 7192
	public SGScriptAudio BlocksLandSound = new SGScriptAudio();

	// Token: 0x04001C19 RID: 7193
	public SGScriptAudio BlocksClearedSound = new SGScriptAudio();

	// Token: 0x04001C1A RID: 7194
	public SGScriptAudio MenuOptionSelectSound = new SGScriptAudio();

	// Token: 0x04001C1B RID: 7195
	public SGScriptAudio StartGameSound = new SGScriptAudio();

	// Token: 0x04001C1C RID: 7196
	public SGScriptAudio GameOverSound = new SGScriptAudio();

	// Token: 0x04001C1D RID: 7197
	public SGScriptAudio NoMoreSplitsSound = new SGScriptAudio();

	// Token: 0x04001C1E RID: 7198
	public SGScriptAudio ReturnToMenuSound = new SGScriptAudio();

	// Token: 0x04001C1F RID: 7199
	public SGScriptAudio HighscoreMenuSound = new SGScriptAudio();

	// Token: 0x04001C20 RID: 7200
	public SGScriptAudio HighscoreMenuBack = new SGScriptAudio();

	// Token: 0x04001C21 RID: 7201
	public SGScriptAudio PauseGameSound = new SGScriptAudio();

	// Token: 0x04001C22 RID: 7202
	public SGScriptAudio ContinueGameSound = new SGScriptAudio();

	// Token: 0x04001C23 RID: 7203
	public SGScriptAudio EndGameSound = new SGScriptAudio();

	// Token: 0x04001C24 RID: 7204
	public SGScriptAudio QuitGameSound = new SGScriptAudio();

	// Token: 0x04001C25 RID: 7205
	[Header("Music")]
	public SGScriptAudio MainMenuMusic = new SGScriptAudio();

	// Token: 0x04001C26 RID: 7206
	public SGScriptAudio IngameMusic = new SGScriptAudio();

	// Token: 0x04001C27 RID: 7207
	public SGScriptAudio ResultsMusic = new SGScriptAudio();

	// Token: 0x04001C28 RID: 7208
	public SGScriptAudio HighScoreMusic = new SGScriptAudio();

	// Token: 0x020004B0 RID: 1200
	public enum ExplodeRules
	{
		// Token: 0x04002DCF RID: 11727
		NumberBlockCountdown,
		// Token: 0x04002DD0 RID: 11728
		ConnectedNumberBlocks,
		// Token: 0x04002DD1 RID: 11729
		ConnectedSameNumberBlocks,
		// Token: 0x04002DD2 RID: 11730
		SingleNonSplitBlock
	}

	// Token: 0x020004B1 RID: 1201
	public enum ExplodeIncreaseRules
	{
		// Token: 0x04002DD4 RID: 11732
		Splits,
		// Token: 0x04002DD5 RID: 11733
		NumberBlockCreate
	}

	// Token: 0x020004B2 RID: 1202
	public enum NumberBlockHalfRules
	{
		// Token: 0x04002DD7 RID: 11735
		Fall,
		// Token: 0x04002DD8 RID: 11736
		Explode
	}
}
