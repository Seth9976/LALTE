using System;

// Token: 0x020000EB RID: 235
public enum CutsceneEventType
{
	// Token: 0x04000C72 RID: 3186
	None,
	// Token: 0x04000C73 RID: 3187
	WaitForLoreleiPosition,
	// Token: 0x04000C74 RID: 3188
	Dialog = 3,
	// Token: 0x04000C75 RID: 3189
	PlayAudio,
	// Token: 0x04000C76 RID: 3190
	PlayAnimation,
	// Token: 0x04000C77 RID: 3191
	ActivateObject,
	// Token: 0x04000C78 RID: 3192
	DeactivateObject,
	// Token: 0x04000C79 RID: 3193
	Translate = 9,
	// Token: 0x04000C7A RID: 3194
	Rotate,
	// Token: 0x04000C7B RID: 3195
	ParentObject,
	// Token: 0x04000C7C RID: 3196
	UnparentObject,
	// Token: 0x04000C7D RID: 3197
	PlayTransition,
	// Token: 0x04000C7E RID: 3198
	ActivateObjectChild,
	// Token: 0x04000C7F RID: 3199
	DeactivateObjectChild,
	// Token: 0x04000C80 RID: 3200
	Camera,
	// Token: 0x04000C81 RID: 3201
	CameraFov,
	// Token: 0x04000C82 RID: 3202
	CameraLookAtRotationOffset,
	// Token: 0x04000C83 RID: 3203
	CameraTransform,
	// Token: 0x04000C84 RID: 3204
	LaserEyesRenderControl,
	// Token: 0x04000C85 RID: 3205
	ShaderParamOverride,
	// Token: 0x04000C86 RID: 3206
	AnimationParameter,
	// Token: 0x04000C87 RID: 3207
	PlayEffect,
	// Token: 0x04000C88 RID: 3208
	UI,
	// Token: 0x04000C89 RID: 3209
	CameraShake,
	// Token: 0x04000C8A RID: 3210
	Scale,
	// Token: 0x04000C8B RID: 3211
	CameraRenderSetting,
	// Token: 0x04000C8C RID: 3212
	AlternateLightOverride
}
