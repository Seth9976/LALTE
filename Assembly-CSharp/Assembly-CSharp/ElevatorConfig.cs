using System;
using UnityEngine;

// Token: 0x020000F8 RID: 248
[CreateAssetMenu(fileName = "New Elevator Config", menuName = "Perspective Asset/Elevator Config", order = -500)]
public class ElevatorConfig : ScriptableObject
{
	// Token: 0x04000D0A RID: 3338
	public int initialFloor = 1;

	// Token: 0x04000D0B RID: 3339
	[Space(10f)]
	public float velocity = 3f;

	// Token: 0x04000D0C RID: 3340
	public float accelerateDuration = 0.8f;

	// Token: 0x04000D0D RID: 3341
	public float slowDownDuration = 0.8f;

	// Token: 0x04000D0E RID: 3342
	public float distanceBetweenFloors = 8f;

	// Token: 0x04000D0F RID: 3343
	public TransitionSettings beginMoveUpTransition;

	// Token: 0x04000D10 RID: 3344
	public CameraShakePreset beginMoveUpCameraShake;

	// Token: 0x04000D11 RID: 3345
	public TransitionSettings beginMoveDownTransition;

	// Token: 0x04000D12 RID: 3346
	public CameraShakePreset beginMoveDownCameraShake;

	// Token: 0x04000D13 RID: 3347
	public TransitionSettings changeFloorUpTransition;

	// Token: 0x04000D14 RID: 3348
	public CameraShakePreset changeFloorUpCameraShake;

	// Token: 0x04000D15 RID: 3349
	public TransitionSettings changeFloorDownTransition;

	// Token: 0x04000D16 RID: 3350
	public CameraShakePreset changeFloorDownCameraShake;

	// Token: 0x04000D17 RID: 3351
	[Space(10f)]
	public ReactPreset openInnerDoorLeft;

	// Token: 0x04000D18 RID: 3352
	public ReactPreset openInnerDoorRight;

	// Token: 0x04000D19 RID: 3353
	public ReactPreset openShaftDoorLeft;

	// Token: 0x04000D1A RID: 3354
	public ReactPreset openShaftDoorRight;

	// Token: 0x04000D1B RID: 3355
	[Space(10f)]
	public ReactPreset closeInnerDoorLeft;

	// Token: 0x04000D1C RID: 3356
	public ReactPreset closeInnerDoorRight;

	// Token: 0x04000D1D RID: 3357
	public ReactPreset closeShaftDoorLeft;

	// Token: 0x04000D1E RID: 3358
	public ReactPreset closeShaftDoorRight;

	// Token: 0x04000D1F RID: 3359
	[Header("Sounds")]
	public SGScriptAudio startSound = new SGScriptAudio();

	// Token: 0x04000D20 RID: 3360
	public SGScriptAudio moveLoopSound = new SGScriptAudio();

	// Token: 0x04000D21 RID: 3361
	public SGScriptAudio moveLoopNotInsideSound = new SGScriptAudio();

	// Token: 0x04000D22 RID: 3362
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve moveLoopFalloffCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000D23 RID: 3363
	public float moveLoopFalloffMinDist = 0.5f;

	// Token: 0x04000D24 RID: 3364
	public float moveLoopFalloffMaxDist = 15f;

	// Token: 0x04000D25 RID: 3365
	public SGScriptAudio slowDownSound = new SGScriptAudio();

	// Token: 0x04000D26 RID: 3366
	public CameraShakePreset slowDownCameraShake;

	// Token: 0x04000D27 RID: 3367
	public SGScriptAudio readySound = new SGScriptAudio();
}
