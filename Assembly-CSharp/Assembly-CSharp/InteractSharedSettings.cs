using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200001E RID: 30
public class InteractSharedSettings : ScriptableObject
{
	// Token: 0x040001C0 RID: 448
	public bool wipSupportScrollingInteractMenu;

	// Token: 0x040001C1 RID: 449
	[Space(10f)]
	public List<string> initialFlags = new List<string>();

	// Token: 0x040001C2 RID: 450
	public List<InventoryItem> initialItems = new List<InventoryItem>();

	// Token: 0x040001C3 RID: 451
	public List<DocumentAsset> initalDocumentsRemembered = new List<DocumentAsset>();

	// Token: 0x040001C4 RID: 452
	[Space(10f)]
	public float postInteractInputFadeTime = 0.5f;

	// Token: 0x040001C5 RID: 453
	[CopyableAnimCurve]
	public AnimationCurve postInteractInputFadeCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0.1f, 0f),
		new Keyframe(0.6f, 1f)
	});

	// Token: 0x040001C6 RID: 454
	[Space(10f)]
	[InlineEditableScriptableObject]
	public FogSettings interactFog;

	// Token: 0x040001C7 RID: 455
	[Space(10f)]
	public Material interactImageMaterial;

	// Token: 0x040001C8 RID: 456
	[Space(10f)]
	public float inRangeFadeTime = 0.1f;

	// Token: 0x040001C9 RID: 457
	[SGClampFloat(0f, 1f)]
	public float inRangeSnapThreshold = 1f;

	// Token: 0x040001CA RID: 458
	[Space(10f)]
	public SGScriptAudio inRangeActiveOnceSound = new SGScriptAudio();

	// Token: 0x040001CB RID: 459
	public SGScriptAudio inRangeInactiveOnceSound = new SGScriptAudio();

	// Token: 0x040001CC RID: 460
	[FormerlySerializedAs("inRangeSound")]
	public AudioClip inRangeLoopSound;

	// Token: 0x040001CD RID: 461
	[FormerlySerializedAs("inRangeSoundFadeInTime")]
	public float inRangeLoopSoundFadeInTime = 0.5f;

	// Token: 0x040001CE RID: 462
	[FormerlySerializedAs("inRangeSoundFadeOutTime")]
	public float inRangeLoopSoundFadeOutTime = 0.5f;

	// Token: 0x040001CF RID: 463
	[Space(10f)]
	public float autoSphereRadius = 0.1f;

	// Token: 0x040001D0 RID: 464
	public float autoSphereHeight = 0.8f;

	// Token: 0x040001D1 RID: 465
	public float autoSphereForward;

	// Token: 0x040001D2 RID: 466
	[Space(10f)]
	[SGClampFloat(1f, 180f)]
	public float facingForwardMinAngle = 45f;

	// Token: 0x040001D3 RID: 467
	[Header("Info Strings")]
	public InteractSharedSettings.InfoDisplayMode showInfoDisplayMode;

	// Token: 0x040001D4 RID: 468
	public Vector3 showInfoAtLoreleiOffset = new Vector3(0f, 1.65f, 0f);

	// Token: 0x040001D5 RID: 469
	public UIElement.View showInfoUiParentView;

	// Token: 0x040001D6 RID: 470
	public AnimationCurve showInfoUIAnimX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040001D7 RID: 471
	public float showInfoUIAnimXAmount;

	// Token: 0x040001D8 RID: 472
	public AnimationCurve showInfoUIAnimY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040001D9 RID: 473
	public float showInfoUIAnimYAmount;

	// Token: 0x040001DA RID: 474
	public float showInfoUiOffsetY = 100f;

	// Token: 0x040001DB RID: 475
	[Header("Info Strings Background")]
	public bool showInfoPerInfoBackground = true;

	// Token: 0x040001DC RID: 476
	public bool showInfoUseDynamicWidth = true;

	// Token: 0x040001DD RID: 477
	public float showInfoBackgroundOffsetY;

	// Token: 0x040001DE RID: 478
	public float showInfoBackgroundWidth = 700f;

	// Token: 0x040001DF RID: 479
	public float showInfoBackgroundHeight = 42f;

	// Token: 0x040001E0 RID: 480
	public float showInfoBackgroundAlpha = 0.75f;

	// Token: 0x040001E1 RID: 481
	public float showInfoFadeDistance = 150f;

	// Token: 0x040001E2 RID: 482
	[Header("UI Animation")]
	public float arrowAnimationLength = 1f;

	// Token: 0x040001E3 RID: 483
	[CopyableAnimCurve]
	public AnimationCurve arrowLeftTranslateX = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040001E4 RID: 484
	[CopyableAnimCurve]
	public AnimationCurve arrowLeftTranslateY = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040001E5 RID: 485
	[CopyableAnimCurve]
	public AnimationCurve arrowLeftAlphaScaler = AnimationCurve.Constant(0f, 1f, 1f);

	// Token: 0x040001E6 RID: 486
	[CopyableAnimCurve]
	public AnimationCurve arrowRightTranslateX = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040001E7 RID: 487
	[CopyableAnimCurve]
	public AnimationCurve arrowRightTranslateY = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040001E8 RID: 488
	[CopyableAnimCurve]
	public AnimationCurve arrowRightAlphaScaler = AnimationCurve.Constant(0f, 1f, 1f);

	// Token: 0x040001E9 RID: 489
	[Header("Observation Questions")]
	public TextPreset observationQuestionTextPreset;

	// Token: 0x040001EA RID: 490
	public float observationQuestionFadeInTime = 1f;

	// Token: 0x040001EB RID: 491
	public float observationQuestionFadeOutTime = 1f;

	// Token: 0x040001EC RID: 492
	public AnimationCurve observationQuestionAnimationFadeIn = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040001ED RID: 493
	public float observationQuestionAnimationDelay = 0.5f;

	// Token: 0x040001EE RID: 494
	public float observationQuestionAnimationTime = 2f;

	// Token: 0x040001EF RID: 495
	public SGScaledAnimationCurve observationQuestionAnimationTranslateY = new SGScaledAnimationCurve(AnimationCurve.EaseInOut(0f, 0f, 1f, 1f), -250f);

	// Token: 0x040001F0 RID: 496
	public AnimationCurve observationQuestionAnimationAlpha = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.5f);

	// Token: 0x040001F1 RID: 497
	public float observationAnswersFadeInDelay = 2f;

	// Token: 0x040001F2 RID: 498
	public float observationAnswerFadeInTime = 1.5f;

	// Token: 0x040001F3 RID: 499
	public AnimationCurve observationAnswersTextFade = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040001F4 RID: 500
	public float observationAnswersOffset;

	// Token: 0x040001F5 RID: 501
	public TransitionSettings observationAnswerTransition;

	// Token: 0x040001F6 RID: 502
	[Header("Input")]
	[FormerlySerializedAs("directionalRepeatTimeInitial")]
	public float inputRepeatTimeInitial = 0.4f;

	// Token: 0x040001F7 RID: 503
	[FormerlySerializedAs("directionalRepeatTimeNext")]
	public float inputRepeatTimeNext = 0.2f;

	// Token: 0x040001F8 RID: 504
	public float scrollSpeed = 100f;

	// Token: 0x040001F9 RID: 505
	public float scrollLerp = 8f;

	// Token: 0x040001FA RID: 506
	public float documentChangeScrollDelay = 0.2f;

	// Token: 0x040001FB RID: 507
	public float documentScrollThreshold = 0.5f;

	// Token: 0x040001FC RID: 508
	[Space(10f)]
	[InlineEditableScriptableObject]
	[FormerlySerializedAs("dialogBeginTransition")]
	public TransitionSettings dialogTextShowTransition;

	// Token: 0x040001FD RID: 509
	[InlineEditableScriptableObject]
	[FormerlySerializedAs("dialogEndTransition")]
	public TransitionSettings dialogTextHideTransition;

	// Token: 0x040001FE RID: 510
	[Space(10f)]
	[InlineEditableScriptableObject]
	public TransitionSettings subtitleShowTransition;

	// Token: 0x040001FF RID: 511
	[InlineEditableScriptableObject]
	public TransitionSettings subtitleHideTransition;

	// Token: 0x04000200 RID: 512
	[InlineEditableScriptableObject]
	public TransitionSettings inventoryShowTransition;

	// Token: 0x04000201 RID: 513
	[InlineEditableScriptableObject]
	public TransitionSettings inventoryHideTransition;

	// Token: 0x04000202 RID: 514
	[InlineEditableScriptableObject]
	public TransitionSettings inventoryReceiveTransition;

	// Token: 0x04000203 RID: 515
	[InlineEditableScriptableObject]
	public TransitionSettings inventoryRemoveTransition;

	// Token: 0x04000204 RID: 516
	[Header("Word Input")]
	[InlineEditableScriptableObject]
	public TransitionSettings wordInputShowTransition;

	// Token: 0x04000205 RID: 517
	[InlineEditableScriptableObject]
	public TransitionSettings wordInputHideTransition;

	// Token: 0x04000206 RID: 518
	[Header("Quiz Input")]
	[InlineEditableScriptableObject]
	public TransitionSettings quizInputShowTransition;

	// Token: 0x04000207 RID: 519
	[InlineEditableScriptableObject]
	public TransitionSettings quizInputHideTransition;

	// Token: 0x04000208 RID: 520
	[Header("Contemplate")]
	[InlineEditableScriptableObject]
	public TransitionSettings contemplateShowTransition;

	// Token: 0x04000209 RID: 521
	[InlineEditableScriptableObject]
	public TransitionSettings contemplateHideTransition;

	// Token: 0x0400020A RID: 522
	[InlineEditableScriptableObject]
	public TextPreset contemplateTextPreset;

	// Token: 0x0400020B RID: 523
	[Header("Document")]
	public float documentMinOverflowForScroll;

	// Token: 0x0400020C RID: 524
	public float documentFadeDistance = 50f;

	// Token: 0x0400020D RID: 525
	[InlineEditableScriptableObject]
	public FogSettings defaultDocumentRenderSettings;

	// Token: 0x0400020E RID: 526
	public MaterialProperties defaultDocumentInteractImage;

	// Token: 0x0400020F RID: 527
	[InlineEditableScriptableObject]
	public TransitionSettings documentShowTransition;

	// Token: 0x04000210 RID: 528
	[InlineEditableScriptableObject]
	public TransitionSettings documentHideTransition;

	// Token: 0x04000211 RID: 529
	[InlineEditableScriptableObject]
	public TransitionSettings documentPrevPageTransition;

	// Token: 0x04000212 RID: 530
	[InlineEditableScriptableObject]
	public TransitionSettings documentNextPageTransition;

	// Token: 0x04000213 RID: 531
	[Header("Notebook")]
	[InlineEditableScriptableObject]
	public FogSettings defaultNotebookRenderSettings;

	// Token: 0x04000214 RID: 532
	[InlineEditableScriptableObject]
	public TransitionSettings notebookShowTransition;

	// Token: 0x04000215 RID: 533
	[InlineEditableScriptableObject]
	public TransitionSettings notebookHideTransition;

	// Token: 0x04000216 RID: 534
	[Header("Personal History")]
	[InlineEditableScriptableObject]
	public FogSettings defaultPersonalHistoryRenderSettings;

	// Token: 0x04000217 RID: 535
	[InlineEditableScriptableObject]
	public TransitionSettings personalHistoryShowTransition;

	// Token: 0x04000218 RID: 536
	[InlineEditableScriptableObject]
	public TransitionSettings personalHistoryHideTransition;

	// Token: 0x04000219 RID: 537
	[Header("Computer")]
	[InlineEditableScriptableObject]
	public FogSettings defaultComputerRenderSettings;

	// Token: 0x0400021A RID: 538
	[InlineEditableScriptableObject]
	public TransitionSettings computerShowTransition;

	// Token: 0x0400021B RID: 539
	[InlineEditableScriptableObject]
	public TransitionSettings computerHideTransition;

	// Token: 0x0400021C RID: 540
	[Header("Adventure Game")]
	[InlineEditableScriptableObject]
	public FogSettings defaultAdventureGameRenderSettings;

	// Token: 0x0400021D RID: 541
	[InlineEditableScriptableObject]
	public TransitionSettings adventureGameShowTransition;

	// Token: 0x0400021E RID: 542
	[InlineEditableScriptableObject]
	public TransitionSettings adventureGameHideTransition;

	// Token: 0x0400021F RID: 543
	[Header("Map")]
	[InlineEditableScriptableObject]
	public FogSettings defaultMapRenderSettings;

	// Token: 0x04000220 RID: 544
	[InlineEditableScriptableObject]
	public TransitionSettings mapShowTransition;

	// Token: 0x04000221 RID: 545
	[InlineEditableScriptableObject]
	public TransitionSettings mapHideTransition;

	// Token: 0x04000222 RID: 546
	[Header("Photographic Memory")]
	[InlineEditableScriptableObject]
	public FogSettings defaultPhotographicMemoryRenderSettings;

	// Token: 0x04000223 RID: 547
	[InlineEditableScriptableObject]
	public TransitionSettings photographicMemoryShowTransition;

	// Token: 0x04000224 RID: 548
	[InlineEditableScriptableObject]
	public TransitionSettings photographicMemoryHideTransition;

	// Token: 0x04000225 RID: 549
	[Header("Puzzle View")]
	public SGScriptAudio puzzleViewSelectSound = new SGScriptAudio();

	// Token: 0x04000226 RID: 550
	public SGRandomMinMax puzzleViewTimeBetweenSelectSounds = new SGRandomMinMax(0.2f, 0.4f, "Select Sound Time Between");

	// Token: 0x04000227 RID: 551
	public SGScriptAudio puzzleViewConfirmSound = new SGScriptAudio();

	// Token: 0x04000228 RID: 552
	public SGRandomMinMax puzzleViewTimeBetweenConfirmSounds = new SGRandomMinMax(0.2f, 0.4f, "Confirm Sound Time Between");

	// Token: 0x04000229 RID: 553
	public SGScriptAudio puzzleViewNoSelectSound = new SGScriptAudio();

	// Token: 0x0400022A RID: 554
	public float puzzleViewHighlightFadeInTime = 0.2f;

	// Token: 0x0400022B RID: 555
	public float puzzleViewHighlightFadeOutTime = 0.2f;

	// Token: 0x0400022C RID: 556
	public float puzzleViewAntilight = -1f;

	// Token: 0x0400022D RID: 557
	public float puzzleViewAntilightFadeTime = 0.1f;

	// Token: 0x0400022E RID: 558
	[Header("Poster Puzzle")]
	[InlineEditableScriptableObject]
	public PosterConfig posterConfig;

	// Token: 0x0400022F RID: 559
	[Header("Misc")]
	public float dialogSkipDelay = 0.3f;

	// Token: 0x04000230 RID: 560
	[Space(10f)]
	[ColorUsage(true, true)]
	public Color dialogTextColor01 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04000231 RID: 561
	[ColorUsage(true, true)]
	public Color dialogTextColor02 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04000232 RID: 562
	public float dialogTextFadeTime = 0.5f;

	// Token: 0x04000233 RID: 563
	[CopyableAnimCurve]
	public AnimationCurve dialogTextFadeCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000234 RID: 564
	[Space(10f)]
	public float dialogOptionSkipDelay = 0.2f;

	// Token: 0x04000235 RID: 565
	public float dialogOptionConfirmFadeTime = 0.5f;

	// Token: 0x04000236 RID: 566
	public float dialogOptionNotSelectedAlpha = 0.5f;

	// Token: 0x04000237 RID: 567
	[Space(10f)]
	public int dialogSpaceBetweenHeader = 80;

	// Token: 0x04000238 RID: 568
	public int dialogSpaceBetweenOptions = 40;

	// Token: 0x04000239 RID: 569
	[ColorUsage(true, true)]
	public Color dialogOptionColor01 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400023A RID: 570
	[ColorUsage(true, true)]
	public Color dialogOptionColor02 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400023B RID: 571
	[ColorUsage(true, true)]
	public Color dialogOptionSelectedColor01 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400023C RID: 572
	[ColorUsage(true, true)]
	public Color dialogOptionSelectedColor02 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400023D RID: 573
	public SGScriptAudio dialogOptionSelectSound = new SGScriptAudio();

	// Token: 0x0400023E RID: 574
	public SGScriptAudio dialogOptionConfirmSound = new SGScriptAudio();

	// Token: 0x0400023F RID: 575
	public const int NumDollarLocations = 8;

	// Token: 0x04000240 RID: 576
	public static string[] l_sDollarLocationTags = new string[] { "SGT_DOLLAR_LOCATION01", "SGT_DOLLAR_LOCATION02", "SGT_DOLLAR_LOCATION03", "SGT_DOLLAR_LOCATION04", "SGT_DOLLAR_LOCATION05", "SGT_DOLLAR_LOCATION06", "SGT_DOLLAR_LOCATION07", "SGT_DOLLAR_LOCATION08" };

	// Token: 0x020001E5 RID: 485
	public enum InfoDisplayMode
	{
		// Token: 0x04001F7C RID: 8060
		Off = -1,
		// Token: 0x04001F7D RID: 8061
		AtInteract,
		// Token: 0x04001F7E RID: 8062
		AtLorelei,
		// Token: 0x04001F7F RID: 8063
		FixedPosition
	}
}
