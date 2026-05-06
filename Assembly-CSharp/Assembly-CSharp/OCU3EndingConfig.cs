using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000024 RID: 36
[CreateAssetMenu(fileName = "New OCU3 Ending Config", menuName = "Perspective Asset/Config/OCU3 Ending Config", order = -500)]
public class OCU3EndingConfig : ScriptableObject, ISerializationCallbackReceiver
{
	// Token: 0x0600014B RID: 331 RVA: 0x0000D34E File Offset: 0x0000B54E
	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	// Token: 0x0600014C RID: 332 RVA: 0x0000D350 File Offset: 0x0000B550
	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		int i = 0;
		int count = this.codeTransitions.Count;
		while (i < count)
		{
			this.codeTransitions[i].UpdateTag(i);
			i++;
		}
	}

	// Token: 0x040003A3 RID: 931
	[Space(10f)]
	public AudioPreset codeOverlayPrintCharacterSound;

	// Token: 0x040003A4 RID: 932
	public AudioPreset codeOverlaySkipSound;

	// Token: 0x040003A5 RID: 933
	public TextPreset codeOverlayTextPreset;

	// Token: 0x040003A6 RID: 934
	public float codeOverlayTopMargin;

	// Token: 0x040003A7 RID: 935
	public float codeOverlayBottomMargin;

	// Token: 0x040003A8 RID: 936
	public float codeOverlayFadeDistance = 120f;

	// Token: 0x040003A9 RID: 937
	public UIElement.View codeOverlayParentView = UIElement.View.GameView;

	// Token: 0x040003AA RID: 938
	[Space(10f)]
	public string inputCodeText = "keydown {0} detected";

	// Token: 0x040003AB RID: 939
	[Space(10f)]
	public TextPreset truthOverlayTextPreset;

	// Token: 0x040003AC RID: 940
	public float truthOverlayOffsetX;

	// Token: 0x040003AD RID: 941
	public float truthOverlayOffsetY;

	// Token: 0x040003AE RID: 942
	public UIElement.HAlign truthOverlayHAlign = UIElement.HAlign.Left;

	// Token: 0x040003AF RID: 943
	public UIElement.VAlign truthOverlayVAlign;

	// Token: 0x040003B0 RID: 944
	public UIElement.View truthOverlayParentView = UIElement.View.GameView;

	// Token: 0x040003B1 RID: 945
	[Header("Code Overlay Colors | Truth Overlay")]
	public Color codeOverlayOverrideTextEmissive01 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x040003B2 RID: 946
	public Color codeOverlayOverrideTextEmissive02 = new Color(0.876f, 0.876f, 0.876f, 0f);

	// Token: 0x040003B3 RID: 947
	public float codeOverlayOverrideTextAlpha = 0.6f;

	// Token: 0x040003B4 RID: 948
	[Header("Code Overlay Colors | Ending Input")]
	public Color codeOverlayPuzzleViewTextEmissive01 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x040003B5 RID: 949
	public Color codeOverlayPuzzleViewTextEmissive02 = new Color(0.876f, 0.876f, 0.876f, 0f);

	// Token: 0x040003B6 RID: 950
	public float codeOverlayPuzzleViewTextAlpha = 0.6f;

	// Token: 0x040003B7 RID: 951
	[Space(10f)]
	public List<OCU3EndingConfig.CodeTransition> codeTransitions = new List<OCU3EndingConfig.CodeTransition>();

	// Token: 0x040003B8 RID: 952
	[Space(10f)]
	public float trackFadeIn = 1.5f;

	// Token: 0x040003B9 RID: 953
	public float trackFadeOut = 7f;

	// Token: 0x040003BA RID: 954
	public List<OCU3EndingConfig.ScenarioTrack> endingTracks = new List<OCU3EndingConfig.ScenarioTrack>();

	// Token: 0x040003BB RID: 955
	public float renzoTrackFadeIn = 0.25f;

	// Token: 0x040003BC RID: 956
	public float renzoTrackFadeOut = 0.25f;

	// Token: 0x040003BD RID: 957
	public List<OCU3EndingConfig.RenzoTrack> renzoTracks = new List<OCU3EndingConfig.RenzoTrack>();

	// Token: 0x040003BE RID: 958
	[Space(10f)]
	public bool truthTrackVolumeEnabled = true;

	// Token: 0x040003BF RID: 959
	public float truthTrackVolumeFadeTime = 0.5f;

	// Token: 0x040003C0 RID: 960
	public float truthTrackVolumeWhenActive = 1f;

	// Token: 0x040003C1 RID: 961
	[Space(10f)]
	public bool truthTrackLowPassEnabled = true;

	// Token: 0x040003C2 RID: 962
	public float truthTrackLowPassFadeTime = 1f;

	// Token: 0x040003C3 RID: 963
	public float truthTrackLowPassWhenActive;

	// Token: 0x020001F2 RID: 498
	[Serializable]
	public class CodeTransition
	{
		// Token: 0x06001A49 RID: 6729 RVA: 0x000DEA08 File Offset: 0x000DCC08
		public static string CreateTag(int nIndex)
		{
			return string.Format("{0}_CODETRANSITION_{1:00}", LevelLocalizationTools.CreateGeneratedTagBase("OCU3"), nIndex + 1);
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000DEA26 File Offset: 0x000DCC26
		public void UpdateTag(int nIndex)
		{
			if (this.m_nRuntimeCodeTagIndex != nIndex)
			{
				this.m_nRuntimeCodeTagIndex = nIndex;
				this.m_sRuntimeCodeTextTag = OCU3EndingConfig.CodeTransition.CreateTag(this.m_nRuntimeCodeTagIndex);
			}
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000DEA49 File Offset: 0x000DCC49
		public string GetText()
		{
			return LevelLocalizationTools.SelectString(this.codeText, this.m_sRuntimeCodeTextTag);
		}

		// Token: 0x04001FB6 RID: 8118
		public TransitionSettings codeTransition;

		// Token: 0x04001FB7 RID: 8119
		[TextArea(4, 8)]
		public string codeText = string.Empty;

		// Token: 0x04001FB8 RID: 8120
		private string m_sRuntimeCodeTextTag = string.Empty;

		// Token: 0x04001FB9 RID: 8121
		private int m_nRuntimeCodeTagIndex = -1;
	}

	// Token: 0x020001F3 RID: 499
	[Serializable]
	public class ScenarioTrack
	{
		// Token: 0x04001FBA RID: 8122
		public AudioPreset trackPreset;

		// Token: 0x04001FBB RID: 8123
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve endingVolume = new AnimationCurve();

		// Token: 0x04001FBC RID: 8124
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve falloffVolume = new AnimationCurve();

		// Token: 0x04001FBD RID: 8125
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve solvedVolume = new AnimationCurve();
	}

	// Token: 0x020001F4 RID: 500
	[Serializable]
	public class RenzoTrack
	{
		// Token: 0x04001FBE RID: 8126
		public AudioPreset trackPreset;

		// Token: 0x04001FBF RID: 8127
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve falloffVolume = new AnimationCurve();

		// Token: 0x04001FC0 RID: 8128
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve interactVolume = new AnimationCurve();
	}
}
