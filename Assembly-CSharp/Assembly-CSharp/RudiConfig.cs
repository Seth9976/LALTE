using System;
using UnityEngine;

// Token: 0x0200001B RID: 27
[CreateAssetMenu(fileName = "New Rudi Config", menuName = "Perspective Asset/Rudi Config", order = -500)]
public class RudiConfig : ScriptableObject
{
	// Token: 0x0400014A RID: 330
	[Space(10f)]
	public float walkSpeed = 1f;

	// Token: 0x0400014B RID: 331
	public float walkAccTime = 0.8f;

	// Token: 0x0400014C RID: 332
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve walkFromSitAccCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x0400014D RID: 333
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve walkFromStandAccCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x0400014E RID: 334
	[Space(10f)]
	public float trottMinDistance = 15f;

	// Token: 0x0400014F RID: 335
	public float trottMinStamina = 0.4f;

	// Token: 0x04000150 RID: 336
	public float trottSpeed = 2.5f;

	// Token: 0x04000151 RID: 337
	public float trottAccTime = 0.8f;

	// Token: 0x04000152 RID: 338
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve trottFromSitAccCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000153 RID: 339
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve trottFromStandAccCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000154 RID: 340
	[Space(10f)]
	public float walkSlowDownDistance = 0.4f;

	// Token: 0x04000155 RID: 341
	public float trottSlowDownDistance = 1f;

	// Token: 0x04000156 RID: 342
	[Space(10f)]
	public float walkStopMinSpeed = 0.1f;

	// Token: 0x04000157 RID: 343
	public float walkStopThreshold = 0.5f;

	// Token: 0x04000158 RID: 344
	public float walkStopDuration = 0.2f;

	// Token: 0x04000159 RID: 345
	public SGTimeSpan walkAnimStopSpanLeftFoot = new SGTimeSpan(0.95f, 1f);

	// Token: 0x0400015A RID: 346
	public SGTimeSpan walkAnimStopSpanRightFoot = new SGTimeSpan(0.45f, 0.5f);

	// Token: 0x0400015B RID: 347
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float walkSpeedAnimatorLerp = 15f;

	// Token: 0x0400015C RID: 348
	[Space(10f)]
	public float maxRotationSpeed = 200f;

	// Token: 0x0400015D RID: 349
	[SGClampFloat(1f, 60f)]
	public float rotationSpeedMinLerp = 4f;

	// Token: 0x0400015E RID: 350
	[SGClampFloat(1f, 60f)]
	public float rotationSpeedMaxLerp = 12f;

	// Token: 0x0400015F RID: 351
	[Space(10f)]
	public SGTimeSpan turnDuration = new SGTimeSpan(0.6f, 1.2f);

	// Token: 0x04000160 RID: 352
	public SGTimeSpan turnMoveAngleThreshold = new SGTimeSpan(15f, 15f);

	// Token: 0x04000161 RID: 353
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve turnRotationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x04000162 RID: 354
	[Space(10f)]
	public SGTimeSpan turnSpinePivotDuration = new SGTimeSpan(0.6f, 1.2f);

	// Token: 0x04000163 RID: 355
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve turnSpinePivot = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x04000164 RID: 356
	public SGTimeSpan turnSpineWeightDuration = new SGTimeSpan(0.6f, 1.2f);

	// Token: 0x04000165 RID: 357
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve turnSpineWeight = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x04000166 RID: 358
	[Space(10f)]
	[SGClampFloat(-50f, 0f)]
	public float lookAtMinAngleX = -50f;

	// Token: 0x04000167 RID: 359
	[SGClampFloat(0f, 50f)]
	public float lookAtMaxAngleX = 50f;

	// Token: 0x04000168 RID: 360
	[SGClampFloat(0f, 50f)]
	public float lookAtMaxAngleSpanY = 50f;

	// Token: 0x04000169 RID: 361
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float pointOfInterestLerp = 12f;

	// Token: 0x0400016A RID: 362
	public float pointOfInterestInnerRadius = 0.5f;

	// Token: 0x0400016B RID: 363
	public float pointOfInterestOuterRadius = 3f;

	// Token: 0x0400016C RID: 364
	public float pointOfInterestAngleSpanY = 90f;

	// Token: 0x0400016D RID: 365
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve pointOfInterestAngleInfluence = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x0400016E RID: 366
	[Header("Sniff Ground")]
	[CustomLabel("Blend Lerp")]
	[SGClampFloat(1f, 60f)]
	public float sniffGroundBlendLerp = 4f;

	// Token: 0x0400016F RID: 367
	[CustomLabel("Max Blend Speed")]
	public float sniffGroundMaxBlendSpeed = 0.5f;

	// Token: 0x04000170 RID: 368
	[CustomLabel("Blend In Curve")]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve sniffGroundBlendInCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000171 RID: 369
	[CustomLabel("Blend Out Remaining Distance")]
	public float sniffGroundBlendOutRemainingDistance = 1f;

	// Token: 0x04000172 RID: 370
	[CustomLabel("Blend Out Curve")]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve sniffGroundBlendOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000173 RID: 371
	[Space(10f)]
	[SGClampInt(0, 100, false)]
	public int chanceOfBarkWhenFindingLorelei = 50;

	// Token: 0x04000174 RID: 372
	[SGClampInt(0, 100, false)]
	public int chanceOfSniffGround = 25;

	// Token: 0x04000175 RID: 373
	[SGClampInt(0, 100, false)]
	public int chanceOfSniffAir = 25;

	// Token: 0x04000176 RID: 374
	[SGClampInt(0, 100, false)]
	public int chanceOfSitting = 50;

	// Token: 0x04000177 RID: 375
	public float minTimeBetweenSitting = 10f;

	// Token: 0x04000178 RID: 376
	[SGClampInt(0, 100, false)]
	public int chanceOfRestOnGround = 20;

	// Token: 0x04000179 RID: 377
	[Space(10f)]
	[Min(1f)]
	public int timeUntilNoStamina = 120;

	// Token: 0x0400017A RID: 378
	[Min(1f)]
	public int moveDistanceUntilNoStamina = 100;

	// Token: 0x0400017B RID: 379
	[Min(1f)]
	public int restTimeUntilFullStamina = 60;

	// Token: 0x0400017C RID: 380
	[Space(10f)]
	[Min(1f)]
	public int timeUntilThirsty = 60;

	// Token: 0x0400017D RID: 381
	[Min(1f)]
	public int moveDistanceUntilThirsty = 50;

	// Token: 0x0400017E RID: 382
	public float thirstVersusUrgeToPee = 2f;

	// Token: 0x0400017F RID: 383
	[Header("Delay Before New Decision")]
	public SGRandomMinMax sitDecisionDelay = new SGRandomMinMax(8f, 20f, "Sit");

	// Token: 0x04000180 RID: 384
	public SGRandomMinMax standDecisionDelay = new SGRandomMinMax(2f, 8f, "Stand");

	// Token: 0x04000181 RID: 385
	public SGRandomMinMax restDecisionDelay = new SGRandomMinMax(40f, 60f, "Rest");

	// Token: 0x04000182 RID: 386
	public SGRandomMinMax peeDecisionDelay = new SGRandomMinMax(0.5f, 3f, "Pee");

	// Token: 0x04000183 RID: 387
	public SGRandomMinMax restOnBenchDecisionDelay = new SGRandomMinMax(40f, 60f, "Rest On Bench");

	// Token: 0x04000184 RID: 388
	[Space(10f)]
	public SGScriptAudio sitSound = new SGScriptAudio();

	// Token: 0x04000185 RID: 389
	public SGScriptAudio restSound = new SGScriptAudio();

	// Token: 0x04000186 RID: 390
	public SGScriptAudio peeSound = new SGScriptAudio();

	// Token: 0x04000187 RID: 391
	public SGScriptAudio drinkSound = new SGScriptAudio();

	// Token: 0x04000188 RID: 392
	public SGScriptAudio barkOnceSound = new SGScriptAudio();

	// Token: 0x04000189 RID: 393
	public SGScriptAudio barkTwiceSound = new SGScriptAudio();

	// Token: 0x0400018A RID: 394
	public SGScriptAudio jumpUpOnBench = new SGScriptAudio();

	// Token: 0x0400018B RID: 395
	public SGScriptAudio jumpDownFromBench = new SGScriptAudio();

	// Token: 0x0400018C RID: 396
	public SGScriptAudio sniffSittingSound = new SGScriptAudio();

	// Token: 0x0400018D RID: 397
	public SGScriptAudio sniffStandingSound = new SGScriptAudio();

	// Token: 0x0400018E RID: 398
	[Space(10f)]
	public RudiConfig.RudiStateCrossFade stateCrossFade = new RudiConfig.RudiStateCrossFade();

	// Token: 0x020001E2 RID: 482
	[Serializable]
	public class RudiStateCrossFade
	{
		// Token: 0x04001F53 RID: 8019
		public float MoveBlend = 0.25f;

		// Token: 0x04001F54 RID: 8020
		public float MoveTurn = 0.25f;

		// Token: 0x04001F55 RID: 8021
		public float StandIdle = 0.25f;

		// Token: 0x04001F56 RID: 8022
		public float StandSniff = 0.25f;

		// Token: 0x04001F57 RID: 8023
		public float SitSniff = 0.25f;

		// Token: 0x04001F58 RID: 8024
		public float StandToSit = 0.25f;

		// Token: 0x04001F59 RID: 8025
		public float SitToWalk = 0.25f;

		// Token: 0x04001F5A RID: 8026
		public float SitToTrott = 0.25f;

		// Token: 0x04001F5B RID: 8027
		public float Pee = 0.25f;

		// Token: 0x04001F5C RID: 8028
		public float RestToStand = 0.25f;

		// Token: 0x04001F5D RID: 8029
		public float StandToRest = 0.25f;

		// Token: 0x04001F5E RID: 8030
		public float StandToDrink = 0.25f;

		// Token: 0x04001F5F RID: 8031
		public float JumpUpOnBench = 0.25f;

		// Token: 0x04001F60 RID: 8032
		public float JumpDownFromBench = 0.25f;

		// Token: 0x04001F61 RID: 8033
		public float PlayFetch = 0.25f;
	}
}
