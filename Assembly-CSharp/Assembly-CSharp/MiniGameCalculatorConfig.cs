using System;
using UnityEngine;

// Token: 0x020001A7 RID: 423
public class MiniGameCalculatorConfig : ScriptableObject
{
	// Token: 0x040019EA RID: 6634
	public Material material;

	// Token: 0x040019EB RID: 6635
	[Header("Colors")]
	public Color colorFrameNormal = new Color(0.2509804f, 0.2509804f, 0.2509804f, 0f);

	// Token: 0x040019EC RID: 6636
	public Color colorFrameSelected = new Color(1f, 1f, 1f, 0f);

	// Token: 0x040019ED RID: 6637
	public Color colorActiveButton = new Color(0.2509804f, 0.2509804f, 0.2509804f, 0f);

	// Token: 0x040019EE RID: 6638
	public Color colorText = new Color(1f, 1f, 1f, 0f);

	// Token: 0x040019EF RID: 6639
	public Vector2Int calculationPos;

	// Token: 0x040019F0 RID: 6640
	public Vector2Int inputPos;

	// Token: 0x040019F1 RID: 6641
	public Vector2Int inputButtonPos;

	// Token: 0x040019F2 RID: 6642
	public Vector2Int inputButtonSize = new Vector2Int(12, 15);

	// Token: 0x040019F3 RID: 6643
	public float inputHighlightTime = 0.2f;

	// Token: 0x040019F4 RID: 6644
	[Header("Frames")]
	public SGSprite frameResult;

	// Token: 0x040019F5 RID: 6645
	public SGSprite frameInputSmall;

	// Token: 0x040019F6 RID: 6646
	public SGSprite frameInputLarge;

	// Token: 0x040019F7 RID: 6647
	public SGSprite frameOff;

	// Token: 0x040019F8 RID: 6648
	[Header("Offsets")]
	public int offsetInputFrameNumbersY = 11;

	// Token: 0x040019F9 RID: 6649
	public Vector2Int offsetStandard = new Vector2Int(6, 6);

	// Token: 0x040019FA RID: 6650
	public Vector2Int offsetLarge = new Vector2Int(19, 6);

	// Token: 0x040019FB RID: 6651
	public Vector2Int offsetOffButton = new Vector2Int(4, 8);

	// Token: 0x040019FC RID: 6652
	[Header("Audio")]
	public AudioPreset backgroundLoop;

	// Token: 0x040019FD RID: 6653
	public AudioPreset changeSelection;

	// Token: 0x040019FE RID: 6654
	public AudioPreset confirm;

	// Token: 0x040019FF RID: 6655
	public AudioPreset confirmFail;

	// Token: 0x04001A00 RID: 6656
	public AudioPreset confirmOff;

	// Token: 0x04001A01 RID: 6657
	public AudioPreset confirmClear;

	// Token: 0x04001A02 RID: 6658
	[Header("Buttons")]
	public SGSprite buttonFirstNumber;

	// Token: 0x04001A03 RID: 6659
	public SGSprite buttonDot;

	// Token: 0x04001A04 RID: 6660
	public SGSprite buttonBackspace;

	// Token: 0x04001A05 RID: 6661
	public SGSprite buttonPlus;

	// Token: 0x04001A06 RID: 6662
	public SGSprite buttonMinus;

	// Token: 0x04001A07 RID: 6663
	public SGSprite buttonMultiply;

	// Token: 0x04001A08 RID: 6664
	public SGSprite buttonDivide;

	// Token: 0x04001A09 RID: 6665
	public SGSprite buttonEqual;

	// Token: 0x04001A0A RID: 6666
	public SGSprite buttonClear;

	// Token: 0x04001A0B RID: 6667
	public SGSprite buttonQuit;

	// Token: 0x04001A0C RID: 6668
	public SGSprite selectedMarker;

	// Token: 0x04001A0D RID: 6669
	public SGSprite error;
}
