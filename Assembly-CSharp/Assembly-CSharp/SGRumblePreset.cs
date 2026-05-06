using System;
using UnityEngine;

// Token: 0x0200016D RID: 365
[CreateAssetMenu(fileName = "New Rumble Preset", menuName = "Perspective Asset/Rumble Preset", order = -500)]
public class SGRumblePreset : ScriptableObject
{
	// Token: 0x060011C7 RID: 4551 RVA: 0x00092510 File Offset: 0x00090710
	public void SampleHDRumble(float fEventTime, out Vector4 vHDSignature, float fAmplitudeHighScaler, float fAmplitudeLowScaler)
	{
		if (this.lengthHD > 0f && fEventTime >= 0f && fEventTime < this.lengthHD)
		{
			float num = fEventTime / this.lengthHD;
			vHDSignature.x = Mathf.Clamp01(fAmplitudeHighScaler * this.amplitudeHigh.Evaluate(num));
			vHDSignature.y = this.frequencyHigh.Evaluate(num);
			vHDSignature.z = Mathf.Clamp01(fAmplitudeLowScaler * this.amplitudeLow.Evaluate(num));
			vHDSignature.w = this.frequencyLow.Evaluate(num);
			return;
		}
		vHDSignature.x = 0f;
		vHDSignature.y = 0f;
		vHDSignature.z = 0f;
		vHDSignature.w = 0f;
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x000925C8 File Offset: 0x000907C8
	public void SampleRumble(float fTime, out Vector2 vLeftRightMotor, float fLeftScaler, float fRightScaler)
	{
		if (this.lengthNormal > 0f && fTime >= 0f && fTime < this.lengthNormal)
		{
			float num = fTime / this.lengthNormal;
			vLeftRightMotor.x = Mathf.Clamp01(fLeftScaler * this.leftMotor.Evaluate(num));
			vLeftRightMotor.y = Mathf.Clamp01(fRightScaler * this.rightMotor.Evaluate(num));
			return;
		}
		vLeftRightMotor.x = (vLeftRightMotor.y = 0f);
	}

	// Token: 0x040014F1 RID: 5361
	public float lengthHD = 1f;

	// Token: 0x040014F2 RID: 5362
	[CopyableAnimCurve]
	public AnimationCurve amplitudeHigh = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040014F3 RID: 5363
	public SGRandomMinMax amplitudeHighScaler = new SGRandomMinMax(1f, 1f);

	// Token: 0x040014F4 RID: 5364
	[CopyableAnimCurve]
	public AnimationCurve frequencyHigh = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040014F5 RID: 5365
	[CopyableAnimCurve]
	public AnimationCurve amplitudeLow = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040014F6 RID: 5366
	public SGRandomMinMax amplitudeLowScaler = new SGRandomMinMax(1f, 1f);

	// Token: 0x040014F7 RID: 5367
	[CopyableAnimCurve]
	public AnimationCurve frequencyLow = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x040014F8 RID: 5368
	public float lengthNormal;

	// Token: 0x040014F9 RID: 5369
	public AnimationCurve leftMotor = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	// Token: 0x040014FA RID: 5370
	public SGRandomMinMax leftMotorScaler = new SGRandomMinMax(0f, 0f);

	// Token: 0x040014FB RID: 5371
	public AnimationCurve rightMotor = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	// Token: 0x040014FC RID: 5372
	public SGRandomMinMax rightMotorScaler = new SGRandomMinMax(0f, 0f);
}
