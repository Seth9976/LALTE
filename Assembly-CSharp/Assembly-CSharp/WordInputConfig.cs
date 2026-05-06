using System;
using UnityEngine;

// Token: 0x020001A2 RID: 418
[CreateAssetMenu(fileName = "New WordInput Config", menuName = "Perspective Asset/WordInput Config", order = -500)]
public class WordInputConfig : ScriptableObject
{
	// Token: 0x04001974 RID: 6516
	[Header("Display")]
	public int nativeHeightInPixels = 360;

	// Token: 0x04001975 RID: 6517
	public int pixelWidth = 480;

	// Token: 0x04001976 RID: 6518
	public int pixelHeight = 300;

	// Token: 0x04001977 RID: 6519
	public int centerOffset;

	// Token: 0x04001978 RID: 6520
	public Texture2D backgroundImage;

	// Token: 0x04001979 RID: 6521
	public Material backgroundImageMaterial;

	// Token: 0x0400197A RID: 6522
	[Header("Portrait")]
	public int portraitOffsetX;

	// Token: 0x0400197B RID: 6523
	public int portraitOffsetY;

	// Token: 0x0400197C RID: 6524
	[Header("Entered Text")]
	public int textOffsetX;

	// Token: 0x0400197D RID: 6525
	public int textOffsetY;

	// Token: 0x0400197E RID: 6526
	public int textMaxLetters = 10;

	// Token: 0x0400197F RID: 6527
	public int textSpaceBetween = 14;

	// Token: 0x04001980 RID: 6528
	public int textBoxOffsetX;

	// Token: 0x04001981 RID: 6529
	public int textBoxOffsetY;

	// Token: 0x04001982 RID: 6530
	public int textBoxColumns = 16;

	// Token: 0x04001983 RID: 6531
	public int textBoxRows = 2;

	// Token: 0x04001984 RID: 6532
	[Header("Input Grid")]
	public bool wrapGridSelection = true;

	// Token: 0x04001985 RID: 6533
	public int gridColumns = 6;

	// Token: 0x04001986 RID: 6534
	public int gridRows = 3;

	// Token: 0x04001987 RID: 6535
	public int gridPadding;

	// Token: 0x04001988 RID: 6536
	public Material gridMaterial;

	// Token: 0x04001989 RID: 6537
	[ColorUsage(true, true)]
	public Color gridColorSelected = new Color(0.85f, 0.85f, 0.85f, 1f);

	// Token: 0x0400198A RID: 6538
	[ColorUsage(true, true)]
	public Color gridColorNotSelected = new Color(0.25f, 0.25f, 0.25f, 1f);

	// Token: 0x0400198B RID: 6539
	public float gridSelectionFadeTime = 0.2f;

	// Token: 0x0400198C RID: 6540
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve gridSelectionFade = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x0400198D RID: 6541
	[HideInInspector]
	public bool gridSelectionFadeOut = true;

	// Token: 0x0400198E RID: 6542
	[Header("Sound")]
	public SGScriptAudio showSound = new SGScriptAudio();

	// Token: 0x0400198F RID: 6543
	public SGScriptAudio hideSound = new SGScriptAudio();

	// Token: 0x04001990 RID: 6544
	public SGScriptAudio selectSound = new SGScriptAudio();

	// Token: 0x04001991 RID: 6545
	public SGScriptAudio enterSound = new SGScriptAudio();

	// Token: 0x04001992 RID: 6546
	public SGScriptAudio eraseSound = new SGScriptAudio();

	// Token: 0x04001993 RID: 6547
	[Header("Sprite Sheets")]
	public SGSpriteSheet spriteSheetPortrait;

	// Token: 0x04001994 RID: 6548
	public SGSpriteSheet spriteSheetUpperCase;

	// Token: 0x04001995 RID: 6549
	public SGSpriteSheet spriteSheetLowerCase;

	// Token: 0x04001996 RID: 6550
	public SGSpriteSheet spriteSheetTextBox;
}
