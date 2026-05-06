using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200017A RID: 378
public class AdventureGameConfig : ScriptableObject
{
	// Token: 0x04001695 RID: 5781
	public Material commonMaterial;

	// Token: 0x04001696 RID: 5782
	[ColorUsage(true, true)]
	public Color imageEmissive = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04001697 RID: 5783
	[ColorUsage(true, true)]
	public Color imageEmissive2 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04001698 RID: 5784
	[SGLocalizedTextArea(4, 4)]
	public string confirmExitText = "EXIT?";

	// Token: 0x04001699 RID: 5785
	[SGLocalizedString]
	public string confirmExitConfirm = "CONFIRM";

	// Token: 0x0400169A RID: 5786
	[SGLocalizedString]
	public string confirmExitCancel = "CANCEL";

	// Token: 0x0400169B RID: 5787
	public TextPreset textPreset;

	// Token: 0x0400169C RID: 5788
	public TextPreset confirmExitScreenPreset;

	// Token: 0x0400169D RID: 5789
	public TextPreset scenarioIntroTextPreset;

	// Token: 0x0400169E RID: 5790
	public Texture2D imageFrame;

	// Token: 0x0400169F RID: 5791
	public int animationFrameRate = 10;

	// Token: 0x040016A0 RID: 5792
	[Header("Text Timing")]
	public float scenarioIntroTextDelay = 1f;

	// Token: 0x040016A1 RID: 5793
	public float perCharacterPrintTime = 0.01f;

	// Token: 0x040016A2 RID: 5794
	public float perCharacterPauseTime = 1f;

	// Token: 0x040016A3 RID: 5795
	public float perCharacterPeriodPauseTime = 0.1f;

	// Token: 0x040016A4 RID: 5796
	public float hoverPerCharacterPrintTime = 0.001f;

	// Token: 0x040016A5 RID: 5797
	public string moreTextCharacter = "_";

	// Token: 0x040016A6 RID: 5798
	public float moreTextCharacterBlinkFrequency = 2f;

	// Token: 0x040016A7 RID: 5799
	public bool useMoreTextCharacter = true;

	// Token: 0x040016A8 RID: 5800
	public int imageWidth = 200;

	// Token: 0x040016A9 RID: 5801
	public int imageHeight = 100;

	// Token: 0x040016AA RID: 5802
	public int imageOffsetX;

	// Token: 0x040016AB RID: 5803
	public int imageOffsetY;

	// Token: 0x040016AC RID: 5804
	public SGAlignmentHorizontal imageAlignH = SGAlignmentHorizontal.Left;

	// Token: 0x040016AD RID: 5805
	public SGAlignmentVertical imageAlignV = SGAlignmentVertical.Top;

	// Token: 0x040016AE RID: 5806
	public int descriptionTextFrameOffsetY;

	// Token: 0x040016AF RID: 5807
	public int scenarioIntroTextOffsetY;

	// Token: 0x040016B0 RID: 5808
	public int scenarioIntroTextRectWidth = 200;

	// Token: 0x040016B1 RID: 5809
	public int confirmExitTextOffsetY;

	// Token: 0x040016B2 RID: 5810
	public int confirmExitTextRectWidth = 200;

	// Token: 0x040016B3 RID: 5811
	[Header("Audio")]
	public float audioFadeLerp = 60f;

	// Token: 0x040016B4 RID: 5812
	public AudioPreset onNextTextAudio;

	// Token: 0x040016B5 RID: 5813
	public AudioPreset onLastTextAudio;

	// Token: 0x040016B6 RID: 5814
	public AudioPreset defaultHotSpotAudio;

	// Token: 0x040016B7 RID: 5815
	public AudioPreset backAudio;

	// Token: 0x040016B8 RID: 5816
	public AudioPreset exitAudio;

	// Token: 0x040016B9 RID: 5817
	public AudioPreset confirmExitAudio;

	// Token: 0x040016BA RID: 5818
	public AudioPreset cancelExitAudio;

	// Token: 0x040016BB RID: 5819
	public AudioPreset clickAudio;

	// Token: 0x040016BC RID: 5820
	public AudioPreset onHighlight;

	// Token: 0x040016BD RID: 5821
	public AudioPreset onChangeTextOption;

	// Token: 0x040016BE RID: 5822
	public AudioPreset onPrintPeriodAudio;

	// Token: 0x040016BF RID: 5823
	public AudioPreset onPrintCharacterAudio;

	// Token: 0x040016C0 RID: 5824
	[Header("Transitions")]
	public TransitionSettings changeSceneTransition;

	// Token: 0x040016C1 RID: 5825
	public TransitionSettings cancelExitTransition;

	// Token: 0x040016C2 RID: 5826
	public TransitionSettings gotoConfirmExitTransition;

	// Token: 0x040016C3 RID: 5827
	public TransitionSettings scenarioIntroCompleteTransition;

	// Token: 0x040016C4 RID: 5828
	[Header("Cursor")]
	public float cursorInactiveAlpha = 0.5f;

	// Token: 0x040016C5 RID: 5829
	public SGSprite cursorSprite = new SGSprite();

	// Token: 0x040016C6 RID: 5830
	public Vector2Int cursorHotSpot = new Vector2Int(6, 6);

	// Token: 0x040016C7 RID: 5831
	public Vector2Int cursorDefaultPosition = new Vector2Int(50, 50);

	// Token: 0x040016C8 RID: 5832
	public float cursorPixelsPerSecond = 15f;

	// Token: 0x040016C9 RID: 5833
	public float cursorHighlightTime = 0.5f;

	// Token: 0x040016CA RID: 5834
	[ColorUsage(true, true)]
	public Color cursorNormalEmissive = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x040016CB RID: 5835
	[ColorUsage(true, true)]
	public Color cursorNormalEmissive2 = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x040016CC RID: 5836
	[ColorUsage(true, true)]
	public Color cursorHoverEmissive = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x040016CD RID: 5837
	[ColorUsage(true, true)]
	public Color cursorHoverEmissive2 = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x040016CE RID: 5838
	public AdventureGameConfig.Hotspot quitButton = new AdventureGameConfig.Hotspot();

	// Token: 0x040016CF RID: 5839
	public AdventureGameConfig.Hotspot returnButton = new AdventureGameConfig.Hotspot();

	// Token: 0x040016D0 RID: 5840
	public AdventureGameConfig.Hotspot moreTextSprite = new AdventureGameConfig.Hotspot();

	// Token: 0x040016D1 RID: 5841
	public int nativeWidth = 480;

	// Token: 0x040016D2 RID: 5842
	public const int nativeHeight = 180;

	// Token: 0x02000423 RID: 1059
	[Serializable]
	public class Hotspot
	{
		// Token: 0x06001F54 RID: 8020 RVA: 0x000F3AC9 File Offset: 0x000F1CC9
		public Vector2 GetOffset()
		{
			return new Vector2((float)this.offsetX, (float)this.offsetY);
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000F3AE0 File Offset: 0x000F1CE0
		public Vector2 GetSize()
		{
			Vector2 zero = Vector2.zero;
			if (this.sprite.spriteSheet != null)
			{
				this.sprite.GetSize(out zero.x, out zero.y);
			}
			return zero;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000F3B20 File Offset: 0x000F1D20
		public SGAlignment GetAlignment()
		{
			return SGAlignmentHelper.GetAlignment(this.alignH, this.alignV);
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x000F3B34 File Offset: 0x000F1D34
		public void UpdatePolygonRect()
		{
			if (this.polygon.Count > 0)
			{
				Vector2 vector = this.polygon[0];
				float num = vector.x;
				float num2 = vector.x;
				float num3 = vector.y;
				float num4 = vector.y;
				int i = 0;
				int count = this.polygon.Count;
				while (i < count)
				{
					vector = this.polygon[i];
					num = Mathf.Min(num, vector.x);
					num2 = Mathf.Min(num2, vector.x);
					num3 = Mathf.Min(num3, vector.y);
					num4 = Mathf.Min(num4, vector.y);
					i++;
				}
				this.polygonRect.Set(num, num3, num2 - num3, num4 - num3);
				return;
			}
			this.polygonRect.Set(0f, 0f, 0f, 0f);
		}

		// Token: 0x04002A3A RID: 10810
		public SGSprite sprite = new SGSprite();

		// Token: 0x04002A3B RID: 10811
		[NonSerialized]
		public bool spriteIsAnimated;

		// Token: 0x04002A3C RID: 10812
		public string hoverText;

		// Token: 0x04002A3D RID: 10813
		public SGAlignmentHorizontal alignH = SGAlignmentHorizontal.Left;

		// Token: 0x04002A3E RID: 10814
		public SGAlignmentVertical alignV = SGAlignmentVertical.Top;

		// Token: 0x04002A3F RID: 10815
		public int offsetX;

		// Token: 0x04002A40 RID: 10816
		public int offsetY;

		// Token: 0x04002A41 RID: 10817
		public List<Vector2> polygon = new List<Vector2>();

		// Token: 0x04002A42 RID: 10818
		private Rect polygonRect;
	}
}
