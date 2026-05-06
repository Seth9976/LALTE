using System;
using UnityEngine;

// Token: 0x02000182 RID: 386
[CreateAssetMenu(fileName = "New Popup Economy Config", menuName = "Perspective Asset/Config/Popup Economy Config", order = -500)]
public class PopupEconomyConfig : ScriptableObject
{
	// Token: 0x06001332 RID: 4914 RVA: 0x000A2604 File Offset: 0x000A0804
	public void GetAnimationOffsets(bool bIsHide, float fTime, out float fOffsetX, out float fOffsetY)
	{
		fOffsetX = (fOffsetY = 0f);
		if (bIsHide)
		{
			if (this.showAnimationTime > 0f)
			{
				fOffsetX = this.showTranslateX.Evaluate(1f) * this.showTranslateXMultiplier;
				fOffsetY = this.showTranslateY.Evaluate(1f) * this.showTranslateYMultiplier;
			}
			if (this.hideAnimationTime > 0f)
			{
				float num = Mathf.Clamp01(fTime / this.hideAnimationTime);
				fOffsetX += this.hideTranslateX.Evaluate(num) * this.hideTranslateXMultiplier;
				fOffsetY += this.hideTranslateY.Evaluate(num) * this.hideTranslateYMultiplier;
				return;
			}
		}
		else if (this.showAnimationTime > 0f)
		{
			float num2 = Mathf.Clamp01(fTime / this.showAnimationTime);
			fOffsetX = this.showTranslateX.Evaluate(num2) * this.showTranslateXMultiplier;
			fOffsetY = this.showTranslateY.Evaluate(num2) * this.showTranslateYMultiplier;
		}
	}

	// Token: 0x04001799 RID: 6041
	[Header("UI Element Settings")]
	public UIElement.View parentView = UIElement.View.GameView;

	// Token: 0x0400179A RID: 6042
	public UIElement.RenderQueue renderQueue;

	// Token: 0x0400179B RID: 6043
	public UIElement.VAlign verticalAlignment = UIElement.VAlign.Bottom;

	// Token: 0x0400179C RID: 6044
	public float textPadding;

	// Token: 0x0400179D RID: 6045
	public float offsetY;

	// Token: 0x0400179E RID: 6046
	public TextPreset textPreset;

	// Token: 0x0400179F RID: 6047
	public float backgroundFixedTextWidth = 42f;

	// Token: 0x040017A0 RID: 6048
	public float backgroundHeight = 48f;

	// Token: 0x040017A1 RID: 6049
	public float backgroundOffsetY = 5f;

	// Token: 0x040017A2 RID: 6050
	public float backgroundFadeDistance = 150f;

	// Token: 0x040017A3 RID: 6051
	[Header("Count")]
	public float countTimePerDollar = 0.1f;

	// Token: 0x040017A4 RID: 6052
	public SGScriptAudio countSound = new SGScriptAudio();

	// Token: 0x040017A5 RID: 6053
	[Header("Show")]
	public float fadeInTime = 0.1f;

	// Token: 0x040017A6 RID: 6054
	public AnimationCurve fadeInAlpha = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040017A7 RID: 6055
	public float showAnimationTime = 1f;

	// Token: 0x040017A8 RID: 6056
	public AnimationCurve showTranslateX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040017A9 RID: 6057
	public float showTranslateXMultiplier = 1f;

	// Token: 0x040017AA RID: 6058
	public AnimationCurve showTranslateY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040017AB RID: 6059
	public float showTranslateYMultiplier = 1f;

	// Token: 0x040017AC RID: 6060
	public SGScriptAudio showSound = new SGScriptAudio();

	// Token: 0x040017AD RID: 6061
	[Header("Hide")]
	public float delayBeforeHideDuringIncrease = 3f;

	// Token: 0x040017AE RID: 6062
	public float delayBeforeHideDuringDecrease = 1.2f;

	// Token: 0x040017AF RID: 6063
	public float fadeOutTime = 0.1f;

	// Token: 0x040017B0 RID: 6064
	public AnimationCurve fadeOutAlpha = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	// Token: 0x040017B1 RID: 6065
	public float hideAnimationTime = 1f;

	// Token: 0x040017B2 RID: 6066
	public AnimationCurve hideTranslateX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040017B3 RID: 6067
	public float hideTranslateXMultiplier = 1f;

	// Token: 0x040017B4 RID: 6068
	public AnimationCurve hideTranslateY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040017B5 RID: 6069
	public float hideTranslateYMultiplier = 1f;
}
