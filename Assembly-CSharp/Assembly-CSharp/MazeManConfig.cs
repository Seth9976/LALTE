using System;
using UnityEngine;

// Token: 0x02000023 RID: 35
[CreateAssetMenu(fileName = "New MazeMan Config", menuName = "Perspective Asset/Config/MazeMan Config", order = -500)]
public class MazeManConfig : ScriptableObject
{
	// Token: 0x0400035D RID: 861
	[Space(10f)]
	public GameObject gameplayPrefab;

	// Token: 0x0400035E RID: 862
	public GameObject pathfindPrefab;

	// Token: 0x0400035F RID: 863
	[Space(10f)]
	public float chanceOfIntroBegin = 0.6f;

	// Token: 0x04000360 RID: 864
	public int preIntroVisitedRoomsMin = 3;

	// Token: 0x04000361 RID: 865
	public int preIntroVisitedRoomsMax = 5;

	// Token: 0x04000362 RID: 866
	[Space(10f)]
	public float introFlickerStrength = 0.5f;

	// Token: 0x04000363 RID: 867
	public float passiveFlickerStrength = 0.1f;

	// Token: 0x04000364 RID: 868
	public float followFlickerMinStrength = 0.2f;

	// Token: 0x04000365 RID: 869
	public float followFlickerMinDistance = 4f;

	// Token: 0x04000366 RID: 870
	public float followFlickerMaxStrength = 0.2f;

	// Token: 0x04000367 RID: 871
	public float followFlickerMaxDistance = 1f;

	// Token: 0x04000368 RID: 872
	[Space(10f)]
	public float preAppearDuration = 0.2f;

	// Token: 0x04000369 RID: 873
	public TransitionSettings preAppearTransition;

	// Token: 0x0400036A RID: 874
	public SGGameEffect3D preAppearEffect;

	// Token: 0x0400036B RID: 875
	public SGScriptAudio preAppearSound = new SGScriptAudio();

	// Token: 0x0400036C RID: 876
	public CameraShakePreset preAppearCameraShake;

	// Token: 0x0400036D RID: 877
	[Space(10f)]
	public TransitionSettings appearTransition;

	// Token: 0x0400036E RID: 878
	public SGGameEffect3D appearEffect;

	// Token: 0x0400036F RID: 879
	public SGRandomMinMax appearDistance = new SGRandomMinMax(3f, 5f);

	// Token: 0x04000370 RID: 880
	public SGScriptAudio appearSound = new SGScriptAudio();

	// Token: 0x04000371 RID: 881
	public CameraShakePreset appearCameraShake;

	// Token: 0x04000372 RID: 882
	[Space(10f)]
	public float firstTimeAccDuration = 2f;

	// Token: 0x04000373 RID: 883
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve firstTimeAccCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000374 RID: 884
	[Space(10f)]
	public float followDistanceBeforeTeleport = 3f;

	// Token: 0x04000375 RID: 885
	public SGRandomMinMax followInitialSpeed = new SGRandomMinMax(0.1f, 0.1f);

	// Token: 0x04000376 RID: 886
	public SGRandomMinMax followMaxSpeed = new SGRandomMinMax(0.7f, 0.7f);

	// Token: 0x04000377 RID: 887
	public float timeToReachMaxSpeed = 1f;

	// Token: 0x04000378 RID: 888
	[SGClampFloat(1f, 60f)]
	public float followRotationLerp = 15f;

	// Token: 0x04000379 RID: 889
	public SGScriptAudio followLoopSound = new SGScriptAudio();

	// Token: 0x0400037A RID: 890
	public float followLoopFadeOutDuringCutscene = 2f;

	// Token: 0x0400037B RID: 891
	[Space(10f)]
	public SGRandomMinMax followGlitchMinDelay = new SGRandomMinMax(0.1f, 0.3f);

	// Token: 0x0400037C RID: 892
	public SGRandomMinMax followGlitchRequiredMove = new SGRandomMinMax(0.7f, 1f);

	// Token: 0x0400037D RID: 893
	public SGRandomMinMax followGlitchDuration = new SGRandomMinMax(0.1f, 0.2f);

	// Token: 0x0400037E RID: 894
	public float followGlitchMoveSpeed = 5f;

	// Token: 0x0400037F RID: 895
	public float followGlitchMinDistance = 1.5f;

	// Token: 0x04000380 RID: 896
	public float followGlitchTurnTriggerAngle = 20f;

	// Token: 0x04000381 RID: 897
	public TransitionSettings followGlitchDisappearTransition;

	// Token: 0x04000382 RID: 898
	public SGGameEffect3D followGlitchDisappearEffect;

	// Token: 0x04000383 RID: 899
	public SGScriptAudio followGlitchDisappearSound = new SGScriptAudio();

	// Token: 0x04000384 RID: 900
	public TransitionSettings followGlitchAppearTransition;

	// Token: 0x04000385 RID: 901
	public SGGameEffect3D followGlitchAppearEffect;

	// Token: 0x04000386 RID: 902
	public SGScriptAudio followGlitchAppearSound = new SGScriptAudio();

	// Token: 0x04000387 RID: 903
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float turnLeanLerp = 15f;

	// Token: 0x04000388 RID: 904
	public float turnLeanMaxAngle = 10f;

	// Token: 0x04000389 RID: 905
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float raiseArmsBlendLerp = 6f;

	// Token: 0x0400038A RID: 906
	public float raiseArmsBlendBeginDistance = 2f;

	// Token: 0x0400038B RID: 907
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve raiseArmsBlendCurve = new AnimationCurve();

	// Token: 0x0400038C RID: 908
	[Header("Transition Plane")]
	[ColorUsage(true, true)]
	public Color transitionPlaneColor = Color.red;

	// Token: 0x0400038D RID: 909
	public float blendDistanceOuter = 2.5f;

	// Token: 0x0400038E RID: 910
	public float blendDistanceInner = 1f;

	// Token: 0x0400038F RID: 911
	public AnimationCurve blendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04000390 RID: 912
	[Space(10f)]
	public float dynamicLoopNoVolumeDistance = 3f;

	// Token: 0x04000391 RID: 913
	public float dynamicLoopFullVolumeDistance = 1f;

	// Token: 0x04000392 RID: 914
	public SGScriptAudio dynamicLoopSound = new SGScriptAudio();

	// Token: 0x04000393 RID: 915
	public float dynamicLoopFadeOutDuringCutscene = 2f;

	// Token: 0x04000394 RID: 916
	[Space(10f)]
	public float catchMinFollowTime = 0.5f;

	// Token: 0x04000395 RID: 917
	public float catchBeginDistance = 1.2f;

	// Token: 0x04000396 RID: 918
	public float catchMoveBeforeCutscene = 0.5f;

	// Token: 0x04000397 RID: 919
	[Space(10f)]
	public TransitionSettings disappearTransition;

	// Token: 0x04000398 RID: 920
	public SGGameEffect3D disappearEffect;

	// Token: 0x04000399 RID: 921
	public SGScriptAudio disappearSound = new SGScriptAudio();

	// Token: 0x0400039A RID: 922
	public CameraShakePreset disappearCameraShake;

	// Token: 0x0400039B RID: 923
	[Space(10f)]
	public SGRandomMinMax cooldownBeforeTeleport = new SGRandomMinMax(1f, 2f);

	// Token: 0x0400039C RID: 924
	[Space(10f)]
	public float minDelayBeforeNextMazeMan = 90f;

	// Token: 0x0400039D RID: 925
	public float maxDelayBeforeNextMazeMan = 900f;

	// Token: 0x0400039E RID: 926
	public SGRandomMinMax delayRandomnessInSeconds = new SGRandomMinMax(-15f, 15f);

	// Token: 0x0400039F RID: 927
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve distributedDelayCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040003A0 RID: 928
	[Space(10f)]
	public SGRandomMinMax triggerRoomInitalChanceOfSpawn = new SGRandomMinMax(0.7f, 0.9f);

	// Token: 0x040003A1 RID: 929
	public float minimumChanceOfSpawn = 0.4f;

	// Token: 0x040003A2 RID: 930
	public float decreaseChancePerFirstSpawn = 0.2f;
}
