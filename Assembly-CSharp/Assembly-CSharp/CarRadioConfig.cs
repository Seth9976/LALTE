using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000021 RID: 33
[CreateAssetMenu(fileName = "New Car Radio Config", menuName = "Perspective Asset/Config/Car Radio Config", order = -500)]
public class CarRadioConfig : ScriptableObject
{
	// Token: 0x040002D4 RID: 724
	[Header("Noise Heard When Changing Track")]
	public AudioPreset noiseTrack;

	// Token: 0x040002D5 RID: 725
	public float noiseInitialDuration = 2f;

	// Token: 0x040002D6 RID: 726
	public SGRandomMinMax noiseRandomDuration = new SGRandomMinMax(3f, 5f);

	// Token: 0x040002D7 RID: 727
	public float noiseFadeInDuration = 3f;

	// Token: 0x040002D8 RID: 728
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve noiseFadeInCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x040002D9 RID: 729
	public float noiseFadeOutDuration = 3f;

	// Token: 0x040002DA RID: 730
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve noiseFadeOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f, 0f, 0f),
		new Keyframe(1f, 0f, 0f, 0f)
	});

	// Token: 0x040002DB RID: 731
	[Space(10f)]
	public List<AudioPreset> musicTracks = new List<AudioPreset>();

	// Token: 0x040002DC RID: 732
	public SGRandomMinMax musicRandomStartOffset = new SGRandomMinMax(0f, 45f);

	// Token: 0x040002DD RID: 733
	public SGRandomMinMax musicRandomEndOffset = new SGRandomMinMax(5f, 30f);

	// Token: 0x040002DE RID: 734
	public float musicFadeInDuration = 3f;

	// Token: 0x040002DF RID: 735
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve musicFadeInCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x040002E0 RID: 736
	public float musicFadeOutDuration = 3f;

	// Token: 0x040002E1 RID: 737
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve musicFadeOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f, 0f, 0f),
		new Keyframe(1f, 0f, 0f, 0f)
	});

	// Token: 0x040002E2 RID: 738
	[Header("Random Noise Heard In Between Tracks")]
	public AudioPreset transitionRandomNoiseTrack;

	// Token: 0x040002E3 RID: 739
	public List<CarRadioConfig.NoiseEvent> transitionRandomNoiseEvents = new List<CarRadioConfig.NoiseEvent>();

	// Token: 0x040002E4 RID: 740
	[Header("Random Disturbance")]
	public SGRandomMinMax timeBetweenRandomDisturbance = new SGRandomMinMax(3f, 7f);

	// Token: 0x040002E5 RID: 741
	public AudioPreset randomDisturbanceTrack;

	// Token: 0x040002E6 RID: 742
	public List<CarRadioConfig.NoiseEvent> randomDisturbanceEvents = new List<CarRadioConfig.NoiseEvent>();

	// Token: 0x020001E8 RID: 488
	[Serializable]
	public class NoiseEvent
	{
		// Token: 0x04001F88 RID: 8072
		public SGRandomMinMax eventDuration = new SGRandomMinMax(1f, 2f);

		// Token: 0x04001F89 RID: 8073
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve eventVolume = new AnimationCurve();
	}
}
