using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000020 RID: 32
[CreateAssetMenu(fileName = "New Lorelei Settings", menuName = "Perspective Asset/Config/Lorelei Settings", order = -500)]
public class LoreleiSettings : ScriptableObject
{
	// Token: 0x0400024A RID: 586
	public bool useSlidePrevention;

	// Token: 0x0400024B RID: 587
	public float slidePreventionMinSpeed = 0.4f;

	// Token: 0x0400024C RID: 588
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float walkInputLerp = 10.4f;

	// Token: 0x0400024D RID: 589
	public float walkSpeed = 2.1f;

	// Token: 0x0400024E RID: 590
	public float walkMinSpeed = 0.7f;

	// Token: 0x0400024F RID: 591
	public float walkStopDuration = 0.25f;

	// Token: 0x04000250 RID: 592
	public float walkSlopeMaxSlowdown = 0.3f;

	// Token: 0x04000251 RID: 593
	[SGClampFloat(1f, 60f)]
	public float walkRotationMinLerp = 3f;

	// Token: 0x04000252 RID: 594
	[SGClampFloat(1f, 60f)]
	public float walkRotationMaxLerp = 13f;

	// Token: 0x04000253 RID: 595
	public float walkRotationMaxAnglePerSec = 1080f;

	// Token: 0x04000254 RID: 596
	public SGTimeSpan walkAnimStopSpanLeftFoot = new SGTimeSpan(0f, 1f);

	// Token: 0x04000255 RID: 597
	public SGTimeSpan walkAnimStopSpanRightFoot = new SGTimeSpan(0f, 1f);

	// Token: 0x04000256 RID: 598
	[Space(10f)]
	public float walkTurnStopDuration = 0.2f;

	// Token: 0x04000257 RID: 599
	public float walkTurnStopResumeTime = 0.14f;

	// Token: 0x04000258 RID: 600
	public float walkTurnFromIdleAngleThreshold = 45f;

	// Token: 0x04000259 RID: 601
	public float walkTurnWhenMovingAngleThreshold = 90f;

	// Token: 0x0400025A RID: 602
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve walkTurnRotation = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x0400025B RID: 603
	[Space(10f)]
	[SGClampFloat(0f, 1f)]
	public float runInputThreshold = 0.8f;

	// Token: 0x0400025C RID: 604
	public int runRequiredStepsBeforeAcc = 2;

	// Token: 0x0400025D RID: 605
	public float runSpeed = 4f;

	// Token: 0x0400025E RID: 606
	[SGClampFloat(1f, 60f)]
	public float runSpeedLerp = 4f;

	// Token: 0x0400025F RID: 607
	public float runStopDuration = 1.4f;

	// Token: 0x04000260 RID: 608
	public float runSlopeMaxSlowdown = 0.5f;

	// Token: 0x04000261 RID: 609
	public int runningStepsPerCoffee = 100;

	// Token: 0x04000262 RID: 610
	[Space(10f)]
	public bool movementDirectionSmoothing;

	// Token: 0x04000263 RID: 611
	[SGClampFloat(1f, 60f)]
	public float movementDirectionLerp = 6f;

	// Token: 0x04000264 RID: 612
	public float movementDirectionWalkAngleSpeed = 360f;

	// Token: 0x04000265 RID: 613
	public float movementDirectionRunAngleSpeed = 360f;

	// Token: 0x04000266 RID: 614
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float turnLeanMinLerp = 3f;

	// Token: 0x04000267 RID: 615
	[SGClampFloat(1f, 60f)]
	public float turnLeanMaxLerp = 13f;

	// Token: 0x04000268 RID: 616
	public float turnLeanMaxAngleSpeed = 60f;

	// Token: 0x04000269 RID: 617
	[Space(10f)]
	public float strafeSpeed = 2.1f;

	// Token: 0x0400026A RID: 618
	public float strafeSpeedAnimScaleFactor = 0.75f;

	// Token: 0x0400026B RID: 619
	public float strafeSlowdownTime = 0.8f;

	// Token: 0x0400026C RID: 620
	[Space(10f)]
	public float tankControlWalkStraightAngle = 15f;

	// Token: 0x0400026D RID: 621
	public float tankControlWalkRotateMinSpeed = 90f;

	// Token: 0x0400026E RID: 622
	public float tankControlWalkRotateMaxSpeed = 90f;

	// Token: 0x0400026F RID: 623
	[Space(10f)]
	public float tankControlRotateMinSpeed = 120f;

	// Token: 0x04000270 RID: 624
	public float tankControlRotateMaxSpeed = 270f;

	// Token: 0x04000271 RID: 625
	[SGClampFloat(1f, 60f)]
	public float tankControlRotateSpeedLerp = 12f;

	// Token: 0x04000272 RID: 626
	public float tankControlRotateSpeedMaxDelta = 12f;

	// Token: 0x04000273 RID: 627
	[SGClampFloat(1f, 60f)]
	public float tankControlRotateSpeedAnimLerp = 6f;

	// Token: 0x04000274 RID: 628
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float tankControlLeanMinLerp = 10f;

	// Token: 0x04000275 RID: 629
	[SGClampFloat(1f, 60f)]
	public float tankControlLeanMaxLerp = 6f;

	// Token: 0x04000276 RID: 630
	public float tankControlLeanMaxAngleSpeed = 1080f;

	// Token: 0x04000277 RID: 631
	[Space(10f)]
	public float tankTurnMinDuration = 0.4f;

	// Token: 0x04000278 RID: 632
	public SGTimeSpan tankTurnStopSpan01 = new SGTimeSpan(0.4f, 0.5f);

	// Token: 0x04000279 RID: 633
	public SGTimeSpan tankTurnStopSpan02 = new SGTimeSpan(0.9f, 1f);

	// Token: 0x0400027A RID: 634
	[Space(10f)]
	public float tankTurnFirstPersonMinDuration = 0.2f;

	// Token: 0x0400027B RID: 635
	public float tankControlFirstPersonRotateSpeed = 85f;

	// Token: 0x0400027C RID: 636
	[Space(10f)]
	[SGClampFloat(-50f, 0f)]
	public float lookAtMinAngleX = -35f;

	// Token: 0x0400027D RID: 637
	[SGClampFloat(0f, 50f)]
	public float lookAtMaxAngleX = 35f;

	// Token: 0x0400027E RID: 638
	[SGClampFloat(0f, 50f)]
	public float lookAtMaxAngleSpanY = 50f;

	// Token: 0x0400027F RID: 639
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float pointOfInterestLerp = 12f;

	// Token: 0x04000280 RID: 640
	public float pointOfInterestInnerRadius = 0.5f;

	// Token: 0x04000281 RID: 641
	public float pointOfInterestOuterRadius = 3f;

	// Token: 0x04000282 RID: 642
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve pointOfInterestAngleInfluenceH = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000283 RID: 643
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve pointOfInterestAngleInfluenceV = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(0.7f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000284 RID: 644
	[Header("Laser Eyes")]
	[ColorUsage(true, true)]
	public Color laserEyesDisabledColor01 = Color.black;

	// Token: 0x04000285 RID: 645
	[ColorUsage(true, true)]
	public Color laserEyesDisabledColor02 = Color.black;

	// Token: 0x04000286 RID: 646
	[ColorUsage(true, true)]
	public Color laserEyesActivatedColor01 = Color.black;

	// Token: 0x04000287 RID: 647
	[ColorUsage(true, true)]
	public Color laserEyesActivatedColor02 = Color.black;

	// Token: 0x04000288 RID: 648
	[ColorUsage(true, true)]
	public Color laserEyesCutsceneIdleColor01 = Color.white;

	// Token: 0x04000289 RID: 649
	[ColorUsage(true, true)]
	public Color laserEyesCutsceneIdleColor02 = Color.white;

	// Token: 0x0400028A RID: 650
	[Space(10f)]
	public SGRandomMinMax laserEyesColorFlickerDelayInEvent = new SGRandomMinMax(0.1f, 0.3f);

	// Token: 0x0400028B RID: 651
	public SGRandomMinMax laserEyesColorFlickerDurationInEvent = new SGRandomMinMax(0.3f, 0.5f);

	// Token: 0x0400028C RID: 652
	[Space(10f)]
	public SGRandomMinMax laserEyesColorFlickerDelayEmptyMeter = new SGRandomMinMax(2f, 3f);

	// Token: 0x0400028D RID: 653
	public SGRandomMinMax laserEyesColorFlickerDelayFullMeter = new SGRandomMinMax(0.1f, 0.3f);

	// Token: 0x0400028E RID: 654
	public SGRandomMinMax laserEyesColorFlickerDuration = new SGRandomMinMax(0.3f, 0.5f);

	// Token: 0x0400028F RID: 655
	[SGClampInt(0, 100, false)]
	public int laserEyesColorFlickerChanceOfSkip = 30;

	// Token: 0x04000290 RID: 656
	public float laserEyesFlickerEffectContemplateScale = 0.2f;

	// Token: 0x04000291 RID: 657
	[Space(10f)]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserEyesColorFlickerCurve01 = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000292 RID: 658
	public SGScriptAudio laserEyesColorFlickerSound01 = new SGScriptAudio();

	// Token: 0x04000293 RID: 659
	public SGGameEffect3D laserEyesColorFlickerEffect01;

	// Token: 0x04000294 RID: 660
	[InlineEditableScriptableObject]
	public TransitionSettings laserEyesColorFlickerTransition01;

	// Token: 0x04000295 RID: 661
	public ReactPreset laserEyesColorFlickerReact01;

	// Token: 0x04000296 RID: 662
	[Space(10f)]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserEyesColorFlickerCurve02 = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000297 RID: 663
	public SGScriptAudio laserEyesColorFlickerSound02 = new SGScriptAudio();

	// Token: 0x04000298 RID: 664
	public SGGameEffect3D laserEyesColorFlickerEffect02;

	// Token: 0x04000299 RID: 665
	[InlineEditableScriptableObject]
	public TransitionSettings laserEyesColorFlickerTransition02;

	// Token: 0x0400029A RID: 666
	public ReactPreset laserEyesColorFlickerReact02;

	// Token: 0x0400029B RID: 667
	[Space(10f)]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserEyesColorFlickerCurve03 = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x0400029C RID: 668
	public SGScriptAudio laserEyesColorFlickerSound03 = new SGScriptAudio();

	// Token: 0x0400029D RID: 669
	public SGGameEffect3D laserEyesColorFlickerEffect03;

	// Token: 0x0400029E RID: 670
	[InlineEditableScriptableObject]
	public TransitionSettings laserEyesColorFlickerTransition03;

	// Token: 0x0400029F RID: 671
	public ReactPreset laserEyesColorFlickerReact03;

	// Token: 0x040002A0 RID: 672
	[Space(10f)]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserEyesColorFlickerCurve04 = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040002A1 RID: 673
	public SGScriptAudio laserEyesColorFlickerSound04 = new SGScriptAudio();

	// Token: 0x040002A2 RID: 674
	public SGGameEffect3D laserEyesColorFlickerEffect04;

	// Token: 0x040002A3 RID: 675
	[InlineEditableScriptableObject]
	public TransitionSettings laserEyesColorFlickerTransition04;

	// Token: 0x040002A4 RID: 676
	public ReactPreset laserEyesColorFlickerReact04;

	// Token: 0x040002A5 RID: 677
	[Space(10f)]
	public float laserEyesVignettePulseLowestAlpha = 0.6f;

	// Token: 0x040002A6 RID: 678
	public float laserEyesVignettePulseDurationMin = 2f;

	// Token: 0x040002A7 RID: 679
	public float laserEyesVignettePulseDurationMax = 0.4f;

	// Token: 0x040002A8 RID: 680
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserEyesVignetteDetectorAlphaScaler = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040002A9 RID: 681
	[Space(10f)]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	[FormerlySerializedAs("laserDetectorFalloffCurve")]
	public AnimationCurve laserDetectorFlickerFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x040002AA RID: 682
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserDetectorReactFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040002AB RID: 683
	[Space(10f)]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserDetectorAngleSignalScaler = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x040002AC RID: 684
	[SGClampFloat(1f, 60f)]
	public float laserDetectorSignalLerp = 8f;

	// Token: 0x040002AD RID: 685
	[Space(10f)]
	public SGScriptAudio laserDetectorLoopSound = new SGScriptAudio();

	// Token: 0x040002AE RID: 686
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve laserDetectorLoopVolume = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040002AF RID: 687
	[Header("Laser Light")]
	public float laserLightFadeTime = 0.1f;

	// Token: 0x040002B0 RID: 688
	public float laserLightIntensityFlicker = 0.1f;

	// Token: 0x040002B1 RID: 689
	public float laserLightIdleRange = 8f;

	// Token: 0x040002B2 RID: 690
	public float laserLightIdleSpotAngle = 55f;

	// Token: 0x040002B3 RID: 691
	public float laserLightIdleIntensity = 1f;

	// Token: 0x040002B4 RID: 692
	public float laserLightInteractRange = 4f;

	// Token: 0x040002B5 RID: 693
	public float laserLightInteractSpotAngle = 55f;

	// Token: 0x040002B6 RID: 694
	public float laserLightInteractIntensity = 1f;

	// Token: 0x040002B7 RID: 695
	public float laserLightFirstPersonRange = 4f;

	// Token: 0x040002B8 RID: 696
	public float laserLightFirstPersonSpotAngle = 55f;

	// Token: 0x040002B9 RID: 697
	public float laserLightFirstPersonIntensity = 2f;

	// Token: 0x040002BA RID: 698
	public float laserLightFirstPersonOffsetZ = 2f;

	// Token: 0x040002BB RID: 699
	[Header("First Person")]
	public float firstPersonFOV = 60f;

	// Token: 0x040002BC RID: 700
	[SGClampFloat(1f, 60f)]
	public float firstPersonLookAroundLerp = 12f;

	// Token: 0x040002BD RID: 701
	public float firstPersonLookAroundRotationSpeed = 100f;

	// Token: 0x040002BE RID: 702
	public float firstPersonLookAroundMinAngleX = -35f;

	// Token: 0x040002BF RID: 703
	public float firstPersonLookAroundMaxAngleX = 50f;

	// Token: 0x040002C0 RID: 704
	public float firstPersonLookAroundMaxAngleSpanY;

	// Token: 0x040002C1 RID: 705
	public SGScriptAudio firstPersonLookAroundMoveSound = new SGScriptAudio();

	// Token: 0x040002C2 RID: 706
	public SGScriptAudio firstPersonLookAroundZoomSound = new SGScriptAudio();

	// Token: 0x040002C3 RID: 707
	public SGScriptAudio firstPersonRailMoveSound = new SGScriptAudio();

	// Token: 0x040002C4 RID: 708
	public SGScriptAudio firstPersonStrafeTurnSound = new SGScriptAudio();

	// Token: 0x040002C5 RID: 709
	public CameraGripParams firstPersonHandheldParams = new CameraGripParams();

	// Token: 0x040002C6 RID: 710
	[InlineEditableScriptableObject]
	public FogSettings firstPersonFog;

	// Token: 0x040002C7 RID: 711
	[InlineEditableScriptableObject]
	public TransitionSettings firstPersonBeginTransition;

	// Token: 0x040002C8 RID: 712
	[InlineEditableScriptableObject]
	public TransitionSettings firstPersonEndTransition;

	// Token: 0x040002C9 RID: 713
	[Header("MiniView Specific")]
	public float miniViewCameraMaxRotationSpeed = 900f;

	// Token: 0x040002CA RID: 714
	[SGClampFloat(1f, 60f)]
	public float miniViewCameraRotationLerp = 60f;

	// Token: 0x040002CB RID: 715
	public float miniViewCameraAdditiveMaxSpeed = 360f;

	// Token: 0x040002CC RID: 716
	public float miniViewCameraAdditiveDistort = 0.1f;

	// Token: 0x040002CD RID: 717
	public float miniViewCameraAdditiveFogLength = -8.11f;

	// Token: 0x040002CE RID: 718
	[HideInInspector]
	public bool useNeedToPee = true;

	// Token: 0x040002CF RID: 719
	[HideInInspector]
	public SGRandomMinMax needToPeeRandomMaxTime = new SGRandomMinMax(60f, 80f);

	// Token: 0x040002D0 RID: 720
	[HideInInspector]
	public SGRandomMinMax needToPeeRandomMinTime = new SGRandomMinMax(5f, 8f);

	// Token: 0x040002D1 RID: 721
	[HideInInspector]
	public SGRandomMinMax needToPeeRandomDecrease = new SGRandomMinMax(3f, 10f);

	// Token: 0x040002D2 RID: 722
	[HideInInspector]
	public SGScriptAudio needToPeeSound = new SGScriptAudio();

	// Token: 0x040002D3 RID: 723
	[HideInInspector]
	public int toiletReliefNoPeeSteps = 40;
}
