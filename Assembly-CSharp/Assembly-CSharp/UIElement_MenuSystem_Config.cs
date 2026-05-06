using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000196 RID: 406
[CreateAssetMenu(fileName = "New Ingame Menu Config", menuName = "Perspective Asset/Ingame Menu Config", order = -500)]
public class UIElement_MenuSystem_Config : ScriptableObject
{
	// Token: 0x060014AA RID: 5290 RVA: 0x000AE866 File Offset: 0x000ACA66
	public float GetSelectionFadeInterpolationLerp(float fLerp)
	{
		return this.menuOptionFadeCurve.Evaluate(fLerp);
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x000AE874 File Offset: 0x000ACA74
	public bool UseSingleLineMultiOptions()
	{
		return this.optionPreset != null && this.optionPreset.textAligmentH != this.multiOptionAlignment;
	}

	// Token: 0x040018C3 RID: 6339
	public bool canTriggerMenu;

	// Token: 0x040018C4 RID: 6340
	[InlineEditableScriptableObject]
	public TextPreset optionPreset;

	// Token: 0x040018C5 RID: 6341
	public float multiOptionHeaderSpacing;

	// Token: 0x040018C6 RID: 6342
	public float headerSpacing = 15f;

	// Token: 0x040018C7 RID: 6343
	public float optionSpacing = 15f;

	// Token: 0x040018C8 RID: 6344
	public float menuOptionFadeTime = 0.1f;

	// Token: 0x040018C9 RID: 6345
	[CopyableAnimCurve]
	public AnimationCurve menuOptionFadeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x040018CA RID: 6346
	public bool showOnlyOneMultiOption;

	// Token: 0x040018CB RID: 6347
	public SGAlignmentHorizontal multiOptionAlignment = SGAlignmentHorizontal.Right;

	// Token: 0x040018CC RID: 6348
	public bool useCustomAnchor;

	// Token: 0x040018CD RID: 6349
	public SGAlignmentVertical customAnchor = SGAlignmentVertical.Center;

	// Token: 0x040018CE RID: 6350
	public float customAnchorOffset;

	// Token: 0x040018CF RID: 6351
	public UIElement_MenuSystem_MenuPage outOfFocusMenuPage;

	// Token: 0x040018D0 RID: 6352
	public FogSettings renderSetting;

	// Token: 0x040018D1 RID: 6353
	[Space(2f)]
	public TransitionSettings onContinueTransition;

	// Token: 0x040018D2 RID: 6354
	public SGScriptAudio onContinueSound = new SGScriptAudio();

	// Token: 0x040018D3 RID: 6355
	[Space(2f)]
	public TransitionSettings onNewGameTransition;

	// Token: 0x040018D4 RID: 6356
	public SGScriptAudio onNewGameSound = new SGScriptAudio();

	// Token: 0x040018D5 RID: 6357
	[Space(2f)]
	public TransitionSettings onExitToMenuTransition;

	// Token: 0x040018D6 RID: 6358
	public SGScriptAudio onExitToMenuSound = new SGScriptAudio();

	// Token: 0x040018D7 RID: 6359
	[Space(2f)]
	public TransitionSettings onMenuShowTransition;

	// Token: 0x040018D8 RID: 6360
	public SGScriptAudio onShowMenuSound = new SGScriptAudio();

	// Token: 0x040018D9 RID: 6361
	[Space(2f)]
	[FormerlySerializedAs("onExitMenuTransition")]
	public TransitionSettings onHideMenuTransition;

	// Token: 0x040018DA RID: 6362
	[FormerlySerializedAs("onExitMenuSound")]
	public SGScriptAudio onHideMenuSound = new SGScriptAudio();

	// Token: 0x040018DB RID: 6363
	[Space(2f)]
	public TransitionSettings onBackTransition;

	// Token: 0x040018DC RID: 6364
	public SGScriptAudio onBackSound = new SGScriptAudio();

	// Token: 0x040018DD RID: 6365
	[Space(2f)]
	public TransitionSettings onApplyTransition;

	// Token: 0x040018DE RID: 6366
	public TransitionSettings onApplyHideAllTransition;

	// Token: 0x040018DF RID: 6367
	public SGScriptAudio onApplySound = new SGScriptAudio();

	// Token: 0x040018E0 RID: 6368
	[Space(2f)]
	public TransitionSettings onGotoMenuTransition;

	// Token: 0x040018E1 RID: 6369
	public SGScriptAudio onGotoMenuSound = new SGScriptAudio();

	// Token: 0x040018E2 RID: 6370
	[Space(2f)]
	public TransitionSettings onChangeSelectionTransition;

	// Token: 0x040018E3 RID: 6371
	public SGScriptAudio onChangeSelectionSound = new SGScriptAudio();

	// Token: 0x040018E4 RID: 6372
	public SGRumblePreset onChangeRumbleFeedback;

	// Token: 0x040018E5 RID: 6373
	[Space(2f)]
	public TransitionSettings onChangeMultiOptionTransition;

	// Token: 0x040018E6 RID: 6374
	public SGScriptAudio onChangeMultiOptionSound = new SGScriptAudio();
}
