using System;
using UnityEngine;

// Token: 0x020001A4 RID: 420
public class MinigameOSConfig : ScriptableObject
{
	// Token: 0x040019B4 RID: 6580
	[Header("Overall")]
	public Material iconMaterial;

	// Token: 0x040019B5 RID: 6581
	public Color emissiveProgressBarFill = Color.gray;

	// Token: 0x040019B6 RID: 6582
	[Header("Boot")]
	public Vector2Int byteSeyesLogoPos = new Vector2Int(90, 90);

	// Token: 0x040019B7 RID: 6583
	public float bootTime = 1f;

	// Token: 0x040019B8 RID: 6584
	[Header("Install")]
	public float installTime = 2f;

	// Token: 0x040019B9 RID: 6585
	[Header("Already Installed")]
	public MinigameOSConfig.AlreadyInstalledMode alreadyInstalledMode = MinigameOSConfig.AlreadyInstalledMode.SkipCutscene;

	// Token: 0x040019BA RID: 6586
	public float alreadyInstalledTime = 2f;

	// Token: 0x040019BB RID: 6587
	public float alreadyInstalledBlinkFrequency = 8f;

	// Token: 0x040019BC RID: 6588
	public const int softwareIconsPerRow = 3;

	// Token: 0x040019BD RID: 6589
	[Header("Menu")]
	public Vector2Int softwareIconsAnchor = new Vector2Int(17, 40);

	// Token: 0x040019BE RID: 6590
	public Vector2Int softwareIconsSpacing = new Vector2Int(52, 53);

	// Token: 0x040019BF RID: 6591
	public Vector2Int softwareSelectedInfoText = new Vector2Int(18, 146);

	// Token: 0x040019C0 RID: 6592
	public Vector2Int clockPosition = new Vector2Int(105, 10);

	// Token: 0x040019C1 RID: 6593
	public Vector2Int osVersionPosition = new Vector2Int(16, 162);

	// Token: 0x040019C2 RID: 6594
	public Vector2Int klbElectronicsPosition = new Vector2Int(16, 170);

	// Token: 0x040019C3 RID: 6595
	public MiniGameOS.MenuItems[] iconOrder = new MiniGameOS.MenuItems[]
	{
		MiniGameOS.MenuItems.GameA,
		MiniGameOS.MenuItems.GameB,
		MiniGameOS.MenuItems.GameC,
		MiniGameOS.MenuItems.Calculator,
		MiniGameOS.MenuItems.PowerOff
	};

	// Token: 0x040019C4 RID: 6596
	[Header("Audio")]
	public AudioPreset backgroundLoop;

	// Token: 0x040019C5 RID: 6597
	public AudioPreset changeSelection;

	// Token: 0x040019C6 RID: 6598
	public AudioPreset confirm;

	// Token: 0x040019C7 RID: 6599
	public AudioPreset confirmFail;

	// Token: 0x040019C8 RID: 6600
	public AudioPreset confirmExit;

	// Token: 0x040019C9 RID: 6601
	public AudioPreset installSound;

	// Token: 0x040019CA RID: 6602
	public AudioPreset alreadyInstalledSound;

	// Token: 0x040019CB RID: 6603
	[Header("Graphics")]
	public MinigameOSConfig.Texts texts;

	// Token: 0x040019CC RID: 6604
	public MinigameOSConfig.Sprites sprites;

	// Token: 0x02000466 RID: 1126
	public enum AlreadyInstalledMode
	{
		// Token: 0x04002BDF RID: 11231
		ShowCutscene,
		// Token: 0x04002BE0 RID: 11232
		SkipCutscene,
		// Token: 0x04002BE1 RID: 11233
		PlayFail
	}

	// Token: 0x02000467 RID: 1127
	[Serializable]
	public struct Sprites
	{
		// Token: 0x04002BE2 RID: 11234
		public SGSprite byteSeyesBanner;

		// Token: 0x04002BE3 RID: 11235
		public SGSprite byteSeyesLogoSprite;

		// Token: 0x04002BE4 RID: 11236
		public SGSprite splitGameIcon;

		// Token: 0x04002BE5 RID: 11237
		public SGSprite mazeGameIcon;

		// Token: 0x04002BE6 RID: 11238
		public SGSprite shuffleGameIcon;

		// Token: 0x04002BE7 RID: 11239
		public SGSprite calculatorIcon;

		// Token: 0x04002BE8 RID: 11240
		public SGSprite powerOffIcon;

		// Token: 0x04002BE9 RID: 11241
		public SGSprite noSoftwareIcon;

		// Token: 0x04002BEA RID: 11242
		public SGSprite installSoftwareIcon;

		// Token: 0x04002BEB RID: 11243
		public SGSprite installSoftwareMemoryFullIcon;

		// Token: 0x04002BEC RID: 11244
		public SGSprite frame;

		// Token: 0x04002BED RID: 11245
		public SGSprite frameNoSoftware;

		// Token: 0x04002BEE RID: 11246
		public SGSprite selectorTopLeft;

		// Token: 0x04002BEF RID: 11247
		public SGSprite selectorTopRight;

		// Token: 0x04002BF0 RID: 11248
		public SGSprite selectorBottomLeft;

		// Token: 0x04002BF1 RID: 11249
		public SGSprite selectorBottomRight;

		// Token: 0x04002BF2 RID: 11250
		public SGSprite progressbar;
	}

	// Token: 0x02000468 RID: 1128
	[Serializable]
	public struct Texts
	{
		// Token: 0x04002BF3 RID: 11251
		public SGSprite osVersion;

		// Token: 0x04002BF4 RID: 11252
		public SGSprite klbElectronics;

		// Token: 0x04002BF5 RID: 11253
		public SGSprite installGame;

		// Token: 0x04002BF6 RID: 11254
		public SGSprite installing;

		// Token: 0x04002BF7 RID: 11255
		public SGSprite shutDown;

		// Token: 0x04002BF8 RID: 11256
		public SGSprite calcRom;

		// Token: 0x04002BF9 RID: 11257
		public SGSprite noGame;

		// Token: 0x04002BFA RID: 11258
		public SGSprite ilomiloRom;

		// Token: 0x04002BFB RID: 11259
		public SGSprite split2Rom;

		// Token: 0x04002BFC RID: 11260
		public SGSprite latleRom;

		// Token: 0x04002BFD RID: 11261
		public SGSprite timeTextFirst;

		// Token: 0x04002BFE RID: 11262
		public SGSprite internalMemoryFull;

		// Token: 0x04002BFF RID: 11263
		public SGSprite alreadyInstalled;
	}
}
