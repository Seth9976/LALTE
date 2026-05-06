using System;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class IloMiloConfig : ScriptableObject
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060015B7 RID: 5559 RVA: 0x000BA531 File Offset: 0x000B8731
	public float ORTHOGRAPHICSIZE
	{
		get
		{
			return 90f;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060015B8 RID: 5560 RVA: 0x000BA538 File Offset: 0x000B8738
	public float GAMESCENE_WIDTH
	{
		get
		{
			return 180f;
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060015B9 RID: 5561 RVA: 0x000BA53F File Offset: 0x000B873F
	public float GAMESCENE_HEIGHT
	{
		get
		{
			return 180f;
		}
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060015BA RID: 5562 RVA: 0x000BA546 File Offset: 0x000B8746
	public float GAMESCENE_HALFWIDTH
	{
		get
		{
			return this.GAMESCENE_WIDTH / 2f;
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060015BB RID: 5563 RVA: 0x000BA554 File Offset: 0x000B8754
	public float GAMESCENE_HALFHEIGHT
	{
		get
		{
			return this.GAMESCENE_HEIGHT / 2f;
		}
	}

	// Token: 0x04001A0E RID: 6670
	public RenderTexture targetTexture;

	// Token: 0x04001A0F RID: 6671
	[Header("Prefabs")]
	public GameObject backgroundTemplate;

	// Token: 0x04001A10 RID: 6672
	public GameObject charactersTemplate;

	// Token: 0x04001A11 RID: 6673
	public GameObject cubesTemplate;

	// Token: 0x04001A12 RID: 6674
	[Header("Materials")]
	public Material GAMEMATERIAL_BACKGROUND;

	// Token: 0x04001A13 RID: 6675
	public Material GAMEMATERIAL_BACKGROUND_180;

	// Token: 0x04001A14 RID: 6676
	public Material GAMEMATERIAL_CHARACTERS;

	// Token: 0x04001A15 RID: 6677
	public Material GAMEMATERIAL_CUBES;

	// Token: 0x04001A16 RID: 6678
	[Header("Sounds")]
	public SGScriptAudio PickupSafkaSound = new SGScriptAudio();

	// Token: 0x04001A17 RID: 6679
	public SGScriptAudio PickupPhotoSound = new SGScriptAudio();

	// Token: 0x04001A18 RID: 6680
	public SGScriptAudio TileMoveSound = new SGScriptAudio();

	// Token: 0x04001A19 RID: 6681
	public SGScriptAudio WalkSound = new SGScriptAudio();

	// Token: 0x04001A1A RID: 6682
	public SGScriptAudio GameOverSound = new SGScriptAudio();

	// Token: 0x04001A1B RID: 6683
	public SGScriptAudio FallSound = new SGScriptAudio();

	// Token: 0x04001A1C RID: 6684
	public SGScriptAudio MenuSelectionChange = new SGScriptAudio();

	// Token: 0x04001A1D RID: 6685
	public SGScriptAudio MenuStartGame = new SGScriptAudio();

	// Token: 0x04001A1E RID: 6686
	public SGScriptAudio MenuQuitGame = new SGScriptAudio();

	// Token: 0x04001A1F RID: 6687
	public SGScriptAudio IngameMenuContinue = new SGScriptAudio();

	// Token: 0x04001A20 RID: 6688
	public SGScriptAudio IngameMenuQuit = new SGScriptAudio();

	// Token: 0x04001A21 RID: 6689
	public SGScriptAudio Pause = new SGScriptAudio();

	// Token: 0x04001A22 RID: 6690
	[Header("Music")]
	public SGScriptAudio MainMenuMusic = new SGScriptAudio();

	// Token: 0x04001A23 RID: 6691
	public SGScriptAudio IngameMusic = new SGScriptAudio();

	// Token: 0x04001A24 RID: 6692
	[Header("Input delays")]
	public float delayGameOver = 3.5f;

	// Token: 0x04001A25 RID: 6693
	[Header("Menu UI")]
	public int menuHiScoreOffset = -43;

	// Token: 0x04001A26 RID: 6694
	public int menuHiScoreScoreOffsetX = 60;

	// Token: 0x04001A27 RID: 6695
	public int menuLogoOffset = -5;

	// Token: 0x04001A28 RID: 6696
	public int menuStartGameOffset = 40;

	// Token: 0x04001A29 RID: 6697
	public int menuQuitGameOffset = 52;

	// Token: 0x04001A2A RID: 6698
	public int menuCopyrightOffset = 72;

	// Token: 0x04001A2B RID: 6699
	public int menuSelectorSpacing = 4;

	// Token: 0x04001A2C RID: 6700
	public int menuSelectorOffsetY;

	// Token: 0x04001A2D RID: 6701
	[Header("Ingame UI")]
	public int ingameScoreOffsetY = -43;

	// Token: 0x04001A2E RID: 6702
	public int ingameMenuContinueOffsetY = -7;

	// Token: 0x04001A2F RID: 6703
	public int ingameMenuQuitOffsetY = 20;

	// Token: 0x04001A30 RID: 6704
	[Header("Ingame Graphics")]
	public int ingameGridY = -20;
}
