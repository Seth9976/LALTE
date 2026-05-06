using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

// Token: 0x0200002D RID: 45
[CreateAssetMenu(fileName = "New Audio Settings", menuName = "Perspective Asset/Config/Audio Settings", order = -500)]
public class SGAudioSettings : ScriptableObject
{
	// Token: 0x040003F3 RID: 1011
	public AudioMixer mixer;

	// Token: 0x040003F4 RID: 1012
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve mixerChannelLinearVolumeFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040003F5 RID: 1013
	[Space(10f)]
	public GameObject audioTemplate;

	// Token: 0x040003F6 RID: 1014
	public int initialPoolSize = 128;

	// Token: 0x040003F7 RID: 1015
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve audioFadeInOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040003F8 RID: 1016
	[Space(10f)]
	public float reverbAdjustTime = 0.5f;

	// Token: 0x040003F9 RID: 1017
	public float lowPassAdjustTime = 0.5f;

	// Token: 0x040003FA RID: 1018
	public float lowPassFrequencyLow = 300f;

	// Token: 0x040003FB RID: 1019
	public float lowPassFrequencyHigh = 5000f;

	// Token: 0x040003FC RID: 1020
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve lowPassLinearFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040003FD RID: 1021
	[Space(10f)]
	public float respawnSFXFadeTime = 1f;

	// Token: 0x040003FE RID: 1022
	public const int StepSoundProfileCount = 34;

	// Token: 0x040003FF RID: 1023
	[Header("Captions")]
	public AnimationCurve captionVolumeToAlpha = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04000400 RID: 1024
	public AnimationCurve captionFadeAlpha = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04000401 RID: 1025
	public float captionFadeInTime = 0.1f;

	// Token: 0x04000402 RID: 1026
	public float captionFadeOutTime = 0.5f;

	// Token: 0x04000403 RID: 1027
	public float captionAlphaLerp = 8f;

	// Token: 0x04000404 RID: 1028
	[FormerlySerializedAs("captionMinDisplayTime")]
	public float captionStandardDisplayTime = 1.5f;

	// Token: 0x04000405 RID: 1029
	public float captionSubtitlePadding = 10f;

	// Token: 0x04000406 RID: 1030
	[Header("Step Sounds")]
	public float minTimeBetweenSteps = 0.2f;

	// Token: 0x04000407 RID: 1031
	public StepSoundConfig stepSoundConfig = new StepSoundConfig();

	// Token: 0x04000408 RID: 1032
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve stepSoundVolume = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000409 RID: 1033
	public float stepSoundVolumeWhenTurning = 0.3f;

	// Token: 0x0400040A RID: 1034
	public float stepSoundVolumeMultiplierFirstPerson = 0.4f;

	// Token: 0x0400040B RID: 1035
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve stepSoundFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x0400040C RID: 1036
	public float stepSoundFalloffMaxDistance = 20f;

	// Token: 0x0400040D RID: 1037
	[Header("Cloth Sounds")]
	public float minTimeBetweenClothSound = 0.2f;

	// Token: 0x0400040E RID: 1038
	public SGScriptAudio clothDefaultSounds = new SGScriptAudio();

	// Token: 0x0400040F RID: 1039
	public SGScriptAudio clothFirstPersonSounds = new SGScriptAudio();

	// Token: 0x04000410 RID: 1040
	public SGScriptAudio clothObservationSounds = new SGScriptAudio();

	// Token: 0x04000411 RID: 1041
	[Header("Room Audio")]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve roomAudioDefaultFalloff = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000412 RID: 1042
	[Header("Music Transitions")]
	public float musicFadeInNewTrack = 3f;

	// Token: 0x04000413 RID: 1043
	public float musicFadeInNoTrack = 5f;

	// Token: 0x04000414 RID: 1044
	public float musicFadeInTrackChange = 1f;

	// Token: 0x04000415 RID: 1045
	public float musicFadeOutNoTrack = 2f;

	// Token: 0x04000416 RID: 1046
	public float musicFadeOutTrackChange = 1f;

	// Token: 0x04000417 RID: 1047
	public float musicFadeSameTrack = 1f;

	// Token: 0x04000418 RID: 1048
	[Header("Music Play/Stop Events")]
	public float musicPlayEventFadeIn = 1f;

	// Token: 0x04000419 RID: 1049
	public float musicStopEventFadeOut = 1f;

	// Token: 0x0400041A RID: 1050
	[Header("Sub Track Transitions")]
	public float subTrackChangeTime = 1f;

	// Token: 0x0400041B RID: 1051
	[Header("During Interacts / Puzzleviews")]
	public float sfxInteractFadeOutTime = 1f;

	// Token: 0x0400041C RID: 1052
	public float sfxInteractFadeInTime = 1f;

	// Token: 0x0400041D RID: 1053
	public float musicInteractFadeOutTime = 2f;

	// Token: 0x0400041E RID: 1054
	public float musicInteractFadeInTime = 2f;

	// Token: 0x0400041F RID: 1055
	public float subTrackInteractFadeOutTime = 0.5f;

	// Token: 0x04000420 RID: 1056
	public float subTrackInteractFadeInTime = 0.5f;

	// Token: 0x04000421 RID: 1057
	[Header("During Contemplate")]
	public float sfxContemplateFadeOutTime = 1f;

	// Token: 0x04000422 RID: 1058
	public float sfxContemplateFadeInTime = 1f;

	// Token: 0x04000423 RID: 1059
	public float musicContemplateFadeOutTime = 1f;

	// Token: 0x04000424 RID: 1060
	public float musicContemplateFadeInTime = 1f;

	// Token: 0x04000425 RID: 1061
	public float subTrackContemplateFadeOutTime = 1f;

	// Token: 0x04000426 RID: 1062
	public float subTrackContemplateFadeInTime = 1f;

	// Token: 0x02000203 RID: 515
	public enum StepSoundProfile
	{
		// Token: 0x04001FFE RID: 8190
		SILENT = -2,
		// Token: 0x04001FFF RID: 8191
		ROOMPARENT,
		// Token: 0x04002000 RID: 8192
		INDOORS,
		// Token: 0x04002001 RID: 8193
		STAIRS,
		// Token: 0x04002002 RID: 8194
		GRAVEL,
		// Token: 0x04002003 RID: 8195
		ASPHALT,
		// Token: 0x04002004 RID: 8196
		LAMP,
		// Token: 0x04002005 RID: 8197
		CARPET,
		// Token: 0x04002006 RID: 8198
		RESTROOM,
		// Token: 0x04002007 RID: 8199
		WOODSTAIRS,
		// Token: 0x04002008 RID: 8200
		WOODFLOOR,
		// Token: 0x04002009 RID: 8201
		SQUEAKYSTAIRS,
		// Token: 0x0400200A RID: 8202
		SQUEAK,
		// Token: 0x0400200B RID: 8203
		TILES,
		// Token: 0x0400200C RID: 8204
		LIBRARYSTAIRS,
		// Token: 0x0400200D RID: 8205
		GRASS,
		// Token: 0x0400200E RID: 8206
		DIRT,
		// Token: 0x0400200F RID: 8207
		PIXEL,
		// Token: 0x04002010 RID: 8208
		PIXELSTONE,
		// Token: 0x04002011 RID: 8209
		CATACOMB,
		// Token: 0x04002012 RID: 8210
		PIXELMAZE,
		// Token: 0x04002013 RID: 8211
		PIXELFOREST,
		// Token: 0x04002014 RID: 8212
		BROKENGLASS,
		// Token: 0x04002015 RID: 8213
		FOREST,
		// Token: 0x04002016 RID: 8214
		METAL,
		// Token: 0x04002017 RID: 8215
		BELOW,
		// Token: 0x04002018 RID: 8216
		REDCORRIDOR,
		// Token: 0x04002019 RID: 8217
		COLLAPSINGFLOOR,
		// Token: 0x0400201A RID: 8218
		STONEDEBRIS,
		// Token: 0x0400201B RID: 8219
		THEATRE,
		// Token: 0x0400201C RID: 8220
		BASEMENT,
		// Token: 0x0400201D RID: 8221
		OBSERVATION,
		// Token: 0x0400201E RID: 8222
		INTERROGATION,
		// Token: 0x0400201F RID: 8223
		OCU3,
		// Token: 0x04002020 RID: 8224
		GRASSBROKENGLASS,
		// Token: 0x04002021 RID: 8225
		CHAIN
	}
}
