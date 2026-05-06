using System;
using UnityEngine;

// Token: 0x02000184 RID: 388
[CreateAssetMenu(fileName = "New QuizInput Config", menuName = "Perspective Asset/QuizInput Config", order = -500)]
public class QuizInputConfig : ScriptableObject
{
	// Token: 0x040017BB RID: 6075
	[Header("Display")]
	public int nativeHeightInPixels = 360;

	// Token: 0x040017BC RID: 6076
	public int pixelWidth = 480;

	// Token: 0x040017BD RID: 6077
	public int pixelHeight = 300;

	// Token: 0x040017BE RID: 6078
	public int centerOffset;

	// Token: 0x040017BF RID: 6079
	public Texture2D backgroundImage;

	// Token: 0x040017C0 RID: 6080
	public Material backgroundImageMaterial;

	// Token: 0x040017C1 RID: 6081
	[Header("Portrait")]
	public int portraitOffsetX;

	// Token: 0x040017C2 RID: 6082
	public int portraitOffsetY;

	// Token: 0x040017C3 RID: 6083
	[Header("Entered Text")]
	public int textOffsetX;

	// Token: 0x040017C4 RID: 6084
	public int textOffsetY;

	// Token: 0x040017C5 RID: 6085
	public int textMaxLetters = 10;

	// Token: 0x040017C6 RID: 6086
	public int textSpaceBetween = 14;

	// Token: 0x040017C7 RID: 6087
	public int textBoxOffsetX;

	// Token: 0x040017C8 RID: 6088
	public int textBoxOffsetY;

	// Token: 0x040017C9 RID: 6089
	public int textBoxColumns = 16;

	// Token: 0x040017CA RID: 6090
	public int textBoxRows = 2;

	// Token: 0x040017CB RID: 6091
	public int textBoxWidthPadding;

	// Token: 0x040017CC RID: 6092
	[Header("Input Grid")]
	public bool wrapGridSelection = true;

	// Token: 0x040017CD RID: 6093
	public int gridColumns = 6;

	// Token: 0x040017CE RID: 6094
	public int gridRows = 3;

	// Token: 0x040017CF RID: 6095
	public int gridPadding;

	// Token: 0x040017D0 RID: 6096
	public Material gridMaterial;

	// Token: 0x040017D1 RID: 6097
	[ColorUsage(true, true)]
	public Color gridColorSelected = new Color(0.85f, 0.85f, 0.85f, 1f);

	// Token: 0x040017D2 RID: 6098
	[ColorUsage(true, true)]
	public Color gridColorNotSelected = new Color(0.25f, 0.25f, 0.25f, 1f);

	// Token: 0x040017D3 RID: 6099
	public float gridSelectionFadeTime = 0.2f;

	// Token: 0x040017D4 RID: 6100
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve gridSelectionFade = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040017D5 RID: 6101
	[HideInInspector]
	public bool gridSelectionFadeOut = true;

	// Token: 0x040017D6 RID: 6102
	[Header("Sound")]
	public SGScriptAudio showSound = new SGScriptAudio();

	// Token: 0x040017D7 RID: 6103
	public SGScriptAudio hideSound = new SGScriptAudio();

	// Token: 0x040017D8 RID: 6104
	public SGScriptAudio selectSound = new SGScriptAudio();

	// Token: 0x040017D9 RID: 6105
	public SGScriptAudio enterSound = new SGScriptAudio();

	// Token: 0x040017DA RID: 6106
	public SGScriptAudio eraseSound = new SGScriptAudio();

	// Token: 0x040017DB RID: 6107
	[Header("Sprite Sheets")]
	public SGSpriteSheet spriteSheetPortrait;

	// Token: 0x040017DC RID: 6108
	public SGSpriteSheet spriteSheetKeyboard;

	// Token: 0x040017DD RID: 6109
	public SGSpriteSheet spriteSheetTextBox;
}
