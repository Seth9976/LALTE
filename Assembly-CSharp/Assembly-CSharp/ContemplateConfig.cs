using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000022 RID: 34
[CreateAssetMenu(fileName = "New Contemplate Config", menuName = "Perspective Asset/Config/Contemplate Config", order = -500)]
public class ContemplateConfig : ScriptableObject
{
	// Token: 0x06000141 RID: 321 RVA: 0x0000CB24 File Offset: 0x0000AD24
	public static string GetStatusTypeHeaderTag(ContemplateConfig.StatusType nType)
	{
		switch (nType)
		{
		case ContemplateConfig.StatusType.Progress:
			return "SGT_G_CONTEMPLATE_PROGRESS_HEADER";
		case ContemplateConfig.StatusType.Location:
			return "SGT_G_CONTEMPLATE_LOCATION_HEADER";
		case ContemplateConfig.StatusType.StressLevel:
			return "SGT_G_CONTEMPLATE_STRESS_HEADER";
		case ContemplateConfig.StatusType.Temperature:
			return "SGT_G_CONTEMPLATE_TEMPERATURE_HEADER";
		case ContemplateConfig.StatusType.CaffeineInfluence:
			return "SGT_G_CONTEMPLATE_CAFFEINE_HEADER";
		case ContemplateConfig.StatusType.Bladder:
			return "SGT_G_CONTEMPLATE_BLADDER_HEADER";
		case ContemplateConfig.StatusType.EconomicSituation:
			return "SGT_G_CONTEMPLATE_ECONOMIC_HEADER";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x0000CB84 File Offset: 0x0000AD84
	public bool AreUnretrievedMemoriesVisible()
	{
		return this.unretrievedMemoriesVisualMode != ContemplateConfig.UnretrievedVisualMode.Hide;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000CB92 File Offset: 0x0000AD92
	public string GetContemplateHeader()
	{
		return LevelLocalizationTools.SelectString(this.contemplateHeader, "SGT_G_CONTEMPLATE_HEADER");
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
	public string GetMemoryPopupText()
	{
		return LevelLocalizationTools.SelectString(this.popupText, "SGT_G_CONTEMPLATE_MEMORY_POPUP");
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0000CBB6 File Offset: 0x0000ADB6
	public string GetMemoryReplacedText()
	{
		return LevelLocalizationTools.SelectString(this.popupReplacedText, "SGT_G_CONTEMPLATE_MEMORY_POPUP_REPLACED");
	}

	// Token: 0x06000146 RID: 326 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
	public string GetMemoryTypeLockedText()
	{
		return LevelLocalizationTools.SelectString(this.memoryTypeLocked, "SGT_G_CONTEMPLATE_MEMORY_TYPE_LOCKED");
	}

	// Token: 0x06000147 RID: 327 RVA: 0x0000CBDC File Offset: 0x0000ADDC
	public float GetMemoryMarkerOffsetY(bool bForMemoryType)
	{
		ContemplateConfig.MemoryMarkerOffsets memoryMarkerOffsets = this.markerOffsetDefault;
		switch (SGTextHandler.l_nCurrentLanguage)
		{
		case SGTextHandler.Language.Japanese:
			memoryMarkerOffsets = this.markerOffsetJapanese;
			break;
		case SGTextHandler.Language.Korean:
			memoryMarkerOffsets = this.markerOffsetKorean;
			break;
		case SGTextHandler.Language.Traditional_Chinese:
			memoryMarkerOffsets = this.markerOffsetTraditionalChinese;
			break;
		case SGTextHandler.Language.Simplified_Chinese:
			memoryMarkerOffsets = this.markerOffsetSimplifiedChinese;
			break;
		}
		if (!bForMemoryType)
		{
			return memoryMarkerOffsets.memory;
		}
		return memoryMarkerOffsets.memoryType;
	}

	// Token: 0x040002E7 RID: 743
	public static readonly string INTERACT_INSTANCE_BASE_TAG = "CONTEMPLATEINTERACT";

	// Token: 0x040002E8 RID: 744
	public const int StatusTypeCount = 7;

	// Token: 0x040002E9 RID: 745
	[Header("Contemplate Main Page")]
	[InlineEditableScriptableObject]
	public TextPreset contemplateHeaderPreset;

	// Token: 0x040002EA RID: 746
	public string contemplateHeader = "Status";

	// Token: 0x040002EB RID: 747
	public float contemplateHeaderOffset;

	// Token: 0x040002EC RID: 748
	public MaterialProperties laserEyesOffBackground;

	// Token: 0x040002ED RID: 749
	public MaterialProperties laserEyesOnBackground;

	// Token: 0x040002EE RID: 750
	[Header("Byte Seyes")]
	public Texture2D byteSeyesTexture;

	// Token: 0x040002EF RID: 751
	public Material byteSeyesMaterial;

	// Token: 0x040002F0 RID: 752
	public string hasByteSeyesFlag = "";

	// Token: 0x040002F1 RID: 753
	[Header("Byte Intro")]
	public bool forceIntroEffectAfterTransition = true;

	// Token: 0x040002F2 RID: 754
	public SGGameEffect3D byteSeyesIntroEffect;

	// Token: 0x040002F3 RID: 755
	public Vector3 byteSeyesIntroOffset = Vector3.zero;

	// Token: 0x040002F4 RID: 756
	public TransitionSettings byteSeyesIntroTransition;

	// Token: 0x040002F5 RID: 757
	public AudioPreset byteSeyesIntroFanfare;

	// Token: 0x040002F6 RID: 758
	[CopyableAnimCurve]
	public AnimationCurve byteSeyesIntroOverallAlphaScaler = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040002F7 RID: 759
	[CopyableAnimCurve]
	public AnimationCurve byteSeyesIntroIconAlphaScaler = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040002F8 RID: 760
	public float byteSeyesIntroIconAlphaDelay;

	// Token: 0x040002F9 RID: 761
	public float byteSeyesIntroIconAlphaTime = 1f;

	// Token: 0x040002FA RID: 762
	public Vector3 byteSeyesLightDir = new Vector3(180f, 35f, 45f);

	// Token: 0x040002FB RID: 763
	public Color bytesSeyesLightColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x040002FC RID: 764
	[Header("Line")]
	public Material lineMaterial;

	// Token: 0x040002FD RID: 765
	public MaterialProperties lineMaterialProperty;

	// Token: 0x040002FE RID: 766
	public float lineHeight = 10f;

	// Token: 0x040002FF RID: 767
	public float lineOffset;

	// Token: 0x04000300 RID: 768
	[Range(0f, 1f)]
	public float lineAlphaScaler = 1f;

	// Token: 0x04000301 RID: 769
	[Header("Temperature Meter")]
	public Material tempMeterMaterial;

	// Token: 0x04000302 RID: 770
	public MaterialProperties tempMeterMaterialProperty;

	// Token: 0x04000303 RID: 771
	public float tempMeterMinWidth = 10f;

	// Token: 0x04000304 RID: 772
	[Header("Status Items")]
	public float statusItemsStartOffset = 74f;

	// Token: 0x04000305 RID: 773
	public float statusPostHeaderSpacing;

	// Token: 0x04000306 RID: 774
	public float statusPostInfoSpacing = 50f;

	// Token: 0x04000307 RID: 775
	[InlineEditableScriptableObject]
	public TextPreset statusHeaderPreset;

	// Token: 0x04000308 RID: 776
	[InlineEditableScriptableObject]
	public TextPreset statusTextPreset;

	// Token: 0x04000309 RID: 777
	public Material statusSpriteMaterial;

	// Token: 0x0400030A RID: 778
	public Material statusSpritePulseMaterial;

	// Token: 0x0400030B RID: 779
	public Texture2D statusStressPulseGradient;

	// Token: 0x0400030C RID: 780
	public float statusStressScrollMinSpeed = 1f;

	// Token: 0x0400030D RID: 781
	public float statusStressScrollMaxSpeed = 3f;

	// Token: 0x0400030E RID: 782
	public List<ContemplateConfig.StatusInfo> statusInfos = new List<ContemplateConfig.StatusInfo>();

	// Token: 0x0400030F RID: 783
	public ContemplateConfig.BodyFunctionConfig statusBodyFunctions = new ContemplateConfig.BodyFunctionConfig();

	// Token: 0x04000310 RID: 784
	[Header("Noise Clear Settings")]
	public Color noiseClearColor = new Color(0.1f, 0.1f, 0.1f, 1f);

	// Token: 0x04000311 RID: 785
	public SGShaderParamTexture noiseClearGrungeTexture = new SGShaderParamTexture("_NoiseTex");

	// Token: 0x04000312 RID: 786
	public SGShaderParamTilingOffset noiseClearGrungeTilingOffset = new SGShaderParamTilingOffset("_NoiseTex", 1f, 1f);

	// Token: 0x04000313 RID: 787
	public SGShaderParamFloat noiseClearGrungeFrequency = new SGShaderParamFloat("_NoiseFrequency", 8f);

	// Token: 0x04000314 RID: 788
	public SGShaderParamFloatBool noiseClearEnableFrequencyU = new SGShaderParamFloatBool("_EnableNoiseFrequencyU", true);

	// Token: 0x04000315 RID: 789
	public SGShaderParamFloatBool noiseClearEnableFrequencyV = new SGShaderParamFloatBool("_EnableNoiseFrequencyV", true);

	// Token: 0x04000316 RID: 790
	[Header("Photographic Memory")]
	public float inactiveMenuScaler = 0.7f;

	// Token: 0x04000317 RID: 791
	public float inactiveMenuScalerFadeTime = 0.1f;

	// Token: 0x04000318 RID: 792
	public string newMemoryIndicator = "*";

	// Token: 0x04000319 RID: 793
	public TransitionSettings overrideTransitionQuizShow;

	// Token: 0x0400031A RID: 794
	public TransitionSettings overrideTransitionQuizHide;

	// Token: 0x0400031B RID: 795
	[Header("Behavior")]
	public bool wrapMemoryTypeSelection = true;

	// Token: 0x0400031C RID: 796
	public ContemplateConfig.WrapMode memoriesWrapMode = ContemplateConfig.WrapMode.Visual;

	// Token: 0x0400031D RID: 797
	public ContemplateConfig.RemoveNewMarkerMode removeNewMarkerMode = ContemplateConfig.RemoveNewMarkerMode.OnShow;

	// Token: 0x0400031E RID: 798
	public ContemplateConfig.UnretrievedVisualMode unretrievedMemoriesVisualMode;

	// Token: 0x0400031F RID: 799
	public bool canSelectUnretrievedMemory;

	// Token: 0x04000320 RID: 800
	public bool canSelectEmptyMemoryTypes;

	// Token: 0x04000321 RID: 801
	public bool resetSelectionOnTypeChange = true;

	// Token: 0x04000322 RID: 802
	[Header("Common")]
	public Material memoriesBackgroundMaterial;

	// Token: 0x04000323 RID: 803
	[Header("Splitter")]
	public Material memoriesSplitterMaterial;

	// Token: 0x04000324 RID: 804
	[InlineEditableScriptableObject]
	public MaterialProperties memoriesSplitterProperty;

	// Token: 0x04000325 RID: 805
	public float memoriesSplitterWidth = 10f;

	// Token: 0x04000326 RID: 806
	public float memoriesSplitterOffset;

	// Token: 0x04000327 RID: 807
	[Range(0f, 1f)]
	public float memoriesSplitterAlphaScaler = 1f;

	// Token: 0x04000328 RID: 808
	[Header("Memory Popup")]
	public string popupText = "New memory added";

	// Token: 0x04000329 RID: 809
	public string popupReplacedText = "Memory replaced";

	// Token: 0x0400032A RID: 810
	public bool useLockedMemoryTypeText = true;

	// Token: 0x0400032B RID: 811
	public string memoryTypeLocked = "Unkown";

	// Token: 0x0400032C RID: 812
	[Header("Memory Type Close UI")]
	public Material memoriesTypeCloseMaterial;

	// Token: 0x0400032D RID: 813
	[InlineEditableScriptableObject]
	public MaterialProperties memoriesTyprCloseProperty;

	// Token: 0x0400032E RID: 814
	public Vector2 memoriesTypeCloseImageSize;

	// Token: 0x0400032F RID: 815
	[Header("Memory Type UI")]
	[InlineEditableScriptableObject]
	public TextPreset memoriesTypePreset;

	// Token: 0x04000330 RID: 816
	public float memoriesTypeSpacing = 5f;

	// Token: 0x04000331 RID: 817
	public float memoriesTypeCloseSpacing = 5f;

	// Token: 0x04000332 RID: 818
	[Range(0f, 1f)]
	public float memoriesTypeUnavailableAlphaScaler = 0.5f;

	// Token: 0x04000333 RID: 819
	[InlineEditableScriptableObject]
	public MaterialProperties memoriesTypeSelectionBG;

	// Token: 0x04000334 RID: 820
	[Header("Selector UI")]
	public Material memoriesTypeSelectorMaterial;

	// Token: 0x04000335 RID: 821
	[InlineEditableScriptableObject]
	public MaterialProperties memoriesTypeSelectorProperty;

	// Token: 0x04000336 RID: 822
	public Vector2 memoriesTypeSelectorSize;

	// Token: 0x04000337 RID: 823
	[Header("New Memory Icon")]
	public Material newMemoryIconMaterial;

	// Token: 0x04000338 RID: 824
	[InlineEditableScriptableObject]
	public MaterialProperties newMemoryIconMaterialProperty;

	// Token: 0x04000339 RID: 825
	public float newMemoryIconOffsetMemoryType = 10f;

	// Token: 0x0400033A RID: 826
	public Vector2 newMemoryIconSizeMemoryType = new Vector2(32f, 32f);

	// Token: 0x0400033B RID: 827
	public float newMemoryIconOffset = 10f;

	// Token: 0x0400033C RID: 828
	public Vector2 newMemoryIconSize = new Vector2(32f, 32f);

	// Token: 0x0400033D RID: 829
	public ContemplateConfig.MemoryMarkerAnimation newMemoryAnimation = new ContemplateConfig.MemoryMarkerAnimation();

	// Token: 0x0400033E RID: 830
	public ContemplateConfig.MemoryMarkerOffsets markerOffsetDefault = new ContemplateConfig.MemoryMarkerOffsets();

	// Token: 0x0400033F RID: 831
	public ContemplateConfig.MemoryMarkerOffsets markerOffsetJapanese = new ContemplateConfig.MemoryMarkerOffsets();

	// Token: 0x04000340 RID: 832
	public ContemplateConfig.MemoryMarkerOffsets markerOffsetKorean = new ContemplateConfig.MemoryMarkerOffsets();

	// Token: 0x04000341 RID: 833
	public ContemplateConfig.MemoryMarkerOffsets markerOffsetTraditionalChinese = new ContemplateConfig.MemoryMarkerOffsets();

	// Token: 0x04000342 RID: 834
	public ContemplateConfig.MemoryMarkerOffsets markerOffsetSimplifiedChinese = new ContemplateConfig.MemoryMarkerOffsets();

	// Token: 0x04000343 RID: 835
	[Header("Memory Memories UI")]
	[InlineEditableScriptableObject]
	public TextPreset memoriesMemoryPreset;

	// Token: 0x04000344 RID: 836
	[InlineEditableScriptableObject]
	public TextPreset memoriesUnretrievedMemoryPreset;

	// Token: 0x04000345 RID: 837
	[InlineEditableScriptableObject]
	public TransitionSettings memoriesUnretrievedTransition;

	// Token: 0x04000346 RID: 838
	public bool showCustomUnretrievedMemoryText;

	// Token: 0x04000347 RID: 839
	[Range(0f, 1f)]
	public float memoriesUnretrievedMemoryAlphaScaler = 1f;

	// Token: 0x04000348 RID: 840
	public float memoriesMemorySpacing = 5f;

	// Token: 0x04000349 RID: 841
	[InlineEditableScriptableObject]
	public MaterialProperties memoriesMemorySelectionBG;

	// Token: 0x0400034A RID: 842
	public int memoriesMemoryCount = 10;

	// Token: 0x0400034B RID: 843
	public int memoriesAdditionalFaded = 2;

	// Token: 0x0400034C RID: 844
	public int memoriesMemoryScrollStart = 3;

	// Token: 0x0400034D RID: 845
	public bool compensateAdditionalFadeInScroll = true;

	// Token: 0x0400034E RID: 846
	public SGRandomMinMax memoriesMemoryScrollFadeRange = new SGRandomMinMax(0.25f, 0.5f);

	// Token: 0x0400034F RID: 847
	public float memoriesMemorySelectedFadeTime = 0.2f;

	// Token: 0x04000350 RID: 848
	public bool memoriesMemoryOnlyFadeIn = true;

	// Token: 0x04000351 RID: 849
	public ContemplateConfig.MemoryMenuAnchor memoriesAnchor;

	// Token: 0x04000352 RID: 850
	[Header("Scroll")]
	public float scrollImageOffsetX;

	// Token: 0x04000353 RID: 851
	public float scrollImageOffsetY;

	// Token: 0x04000354 RID: 852
	public Vector2 scrollImageSize = new Vector2(64f, 64f);

	// Token: 0x04000355 RID: 853
	public MaterialProperties scrollImage;

	// Token: 0x04000356 RID: 854
	public AnimationCurve scrollImageFade = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04000357 RID: 855
	public float scrollImageFadeTime = 1f;

	// Token: 0x04000358 RID: 856
	public SGScaledAnimationCurve scrollImageAnimation = new SGScaledAnimationCurve(AnimationCurve.EaseInOut(0f, 0f, 1f, 1f), 32f);

	// Token: 0x04000359 RID: 857
	[CopyableAnimCurve]
	public AnimationCurve scrollImageAnimationAlpha = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x0400035A RID: 858
	public float scrollImageAnimationTime = 1f;

	// Token: 0x0400035B RID: 859
	public float scrollBGFadeDistance = 64f;

	// Token: 0x0400035C RID: 860
	public float scrollBGHeight = 80f;

	// Token: 0x020001E9 RID: 489
	public enum StatusType
	{
		// Token: 0x04001F8B RID: 8075
		Progress,
		// Token: 0x04001F8C RID: 8076
		Location,
		// Token: 0x04001F8D RID: 8077
		StressLevel,
		// Token: 0x04001F8E RID: 8078
		Temperature,
		// Token: 0x04001F8F RID: 8079
		CaffeineInfluence,
		// Token: 0x04001F90 RID: 8080
		Bladder,
		// Token: 0x04001F91 RID: 8081
		EconomicSituation
	}

	// Token: 0x020001EA RID: 490
	public enum WrapMode
	{
		// Token: 0x04001F93 RID: 8083
		None,
		// Token: 0x04001F94 RID: 8084
		Visual,
		// Token: 0x04001F95 RID: 8085
		OnlySelection
	}

	// Token: 0x020001EB RID: 491
	public enum MemoryMenuAnchor
	{
		// Token: 0x04001F97 RID: 8087
		CenterExpandUpDown,
		// Token: 0x04001F98 RID: 8088
		CloseButtonExpandDown,
		// Token: 0x04001F99 RID: 8089
		FirstTypeAlignedExpandDown
	}

	// Token: 0x020001EC RID: 492
	[Serializable]
	public class StatusInfo
	{
		// Token: 0x06001A44 RID: 6724 RVA: 0x000DE8F0 File Offset: 0x000DCAF0
		public string GetHeader()
		{
			return LevelLocalizationTools.SelectString(this.header, ContemplateConfig.GetStatusTypeHeaderTag(this.type));
		}

		// Token: 0x04001F9A RID: 8090
		public ContemplateConfig.StatusType type;

		// Token: 0x04001F9B RID: 8091
		public string header;

		// Token: 0x04001F9C RID: 8092
		[NonSerialized]
		public string debugText;

		// Token: 0x04001F9D RID: 8093
		public SGSpriteSheet spriteSheet;

		// Token: 0x04001F9E RID: 8094
		public float spriteScreenOffsetX;
	}

	// Token: 0x020001ED RID: 493
	public enum UnretrievedVisualMode
	{
		// Token: 0x04001FA0 RID: 8096
		Hide = -1,
		// Token: 0x04001FA1 RID: 8097
		Show,
		// Token: 0x04001FA2 RID: 8098
		ShowGrouped
	}

	// Token: 0x020001EE RID: 494
	public enum RemoveNewMarkerMode
	{
		// Token: 0x04001FA4 RID: 8100
		Deselect = 1,
		// Token: 0x04001FA5 RID: 8101
		OnShow,
		// Token: 0x04001FA6 RID: 8102
		OnDeselectAndShow
	}

	// Token: 0x020001EF RID: 495
	[Serializable]
	public class BodyFunctionConfig
	{
		// Token: 0x04001FA7 RID: 8103
		public float stressNormalLevel = 0.2f;

		// Token: 0x04001FA8 RID: 8104
		public float stressLaserEyesIncrement = 0.3f;

		// Token: 0x04001FA9 RID: 8105
		public float stressMazemanIncrement = 0.8f;

		// Token: 0x04001FAA RID: 8106
		[Space(10f)]
		public float bodyTempNormalLevel = 0.5f;

		// Token: 0x04001FAB RID: 8107
		public float bodyTempMinByClimate = 0.2f;

		// Token: 0x04001FAC RID: 8108
		public float bodyTempMaxByClimate = 0.7f;

		// Token: 0x04001FAD RID: 8109
		public float bodyTempRunningIncrement = 0.2f;

		// Token: 0x04001FAE RID: 8110
		[Space(10f)]
		public float bladderIncrementPerCoffee = 0.7f;

		// Token: 0x04001FAF RID: 8111
		[Space(10f)]
		public float rudiDecreaseStressDuration = 60f;

		// Token: 0x04001FB0 RID: 8112
		[CopyableAnimCurve(SGAnimCurveUIType.NormalizedMinusOneToOne, 0f, 0f)]
		public AnimationCurve rudiDecreaseStressCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, -0.8f),
			new Keyframe(1f, 0f)
		});
	}

	// Token: 0x020001F0 RID: 496
	[Serializable]
	public class MemoryMarkerAnimation
	{
		// Token: 0x04001FB1 RID: 8113
		public float animationLength = 1f;

		// Token: 0x04001FB2 RID: 8114
		[CopyableAnimCurve]
		public AnimationCurve alphaScaler = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x04001FB3 RID: 8115
		public SGTransformAnimation animation = new SGTransformAnimation();
	}

	// Token: 0x020001F1 RID: 497
	[Serializable]
	public class MemoryMarkerOffsets
	{
		// Token: 0x04001FB4 RID: 8116
		public float memory;

		// Token: 0x04001FB5 RID: 8117
		public float memoryType;
	}
}
