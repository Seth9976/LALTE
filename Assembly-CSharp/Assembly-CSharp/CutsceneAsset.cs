using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[CreateAssetMenu(fileName = "New Cutscene", menuName = "Perspective Asset/Cutscene", order = -500)]
public class CutsceneAsset : ScriptableObject
{
	// Token: 0x06000B40 RID: 2880 RVA: 0x000509C4 File Offset: 0x0004EBC4
	public string GetLocalizationBaseTag()
	{
		return LevelLocalizationTools.CreateGeneratedTagBase("CUTSCENE_" + LevelLocalizationTools.SanitizeStringForTagUsage(base.name) + "_");
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x000509E8 File Offset: 0x0004EBE8
	public void InitRuntimeTextTags()
	{
		CutsceneAsset.l_hTempStringBuilder.Clear();
		CutsceneAsset.l_hTempStringBuilder.Append(this.GetLocalizationBaseTag());
		int length = CutsceneAsset.l_hTempStringBuilder.Length;
		int i = 0;
		int count = this.clips.Count;
		while (i < count)
		{
			List<CutsceneEvent> list;
			using (new SGScopedTempList<CutsceneEvent>(out list))
			{
				this.clips[i].GetCutsceneEventsByType(list, CutsceneEventType.Dialog);
				int count2 = list.Count;
				if (count2 > 0)
				{
					list.Sort(CutsceneClip.GetEventComparer());
					for (int j = 0; j < count2; j++)
					{
						CutsceneAsset.l_hTempStringBuilder.Length = length;
						CutsceneAsset.l_hTempStringBuilder.AppendFormat("CLIP{0:00}_DIALOG{1:00}", i + 1, j + 1);
						list[j].SetRuntimeTextTag(CutsceneAsset.l_hTempStringBuilder.ToString());
					}
				}
			}
			i++;
		}
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x00050AE8 File Offset: 0x0004ECE8
	public int GetStartClip()
	{
		if (this.clips.Count > 1)
		{
			return this.startClip;
		}
		return 0;
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x00050B00 File Offset: 0x0004ED00
	public float GetStartTime()
	{
		return Cutscene.FrameToTime(this.startFrame);
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x00050B0D File Offset: 0x0004ED0D
	public int GetStartFrame()
	{
		return this.startFrame;
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x00050B18 File Offset: 0x0004ED18
	public int GetCutsceneLengthInFrames()
	{
		int num = 0;
		int i = 0;
		int count = this.clips.Count;
		while (i < count)
		{
			num += this.clips[i].lengthInFrames;
			i++;
		}
		return num;
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x00050B54 File Offset: 0x0004ED54
	public float GetCutsceneLengthInTime()
	{
		return Cutscene.FrameToTime(this.GetCutsceneLengthInFrames());
	}

	// Token: 0x04000C41 RID: 3137
	public AudioPreset synchronizeWithAudioPreset;

	// Token: 0x04000C42 RID: 3138
	public List<CutsceneObject> objects = new List<CutsceneObject>();

	// Token: 0x04000C43 RID: 3139
	public List<CutsceneCamera> cameras = new List<CutsceneCamera>();

	// Token: 0x04000C44 RID: 3140
	public List<CutscenePath> paths = new List<CutscenePath>();

	// Token: 0x04000C45 RID: 3141
	public Cutscene.Character hiddenCharacters;

	// Token: 0x04000C46 RID: 3142
	[SerializeField]
	private int startClip;

	// Token: 0x04000C47 RID: 3143
	[SerializeField]
	private int startFrame;

	// Token: 0x04000C48 RID: 3144
	private static StringBuilder l_hTempStringBuilder = new StringBuilder(128);

	// Token: 0x04000C49 RID: 3145
	[HideInInspector]
	public int m_nCutsceneDataVersion = 3;

	// Token: 0x04000C4A RID: 3146
	public List<CutsceneClip> clips = new List<CutsceneClip>();

	// Token: 0x04000C4B RID: 3147
	public bool isLoopingCutscene;

	// Token: 0x04000C4C RID: 3148
	public bool isBackgroundCutscene;

	// Token: 0x04000C4D RID: 3149
	public bool overrideMainDirectionalLight;

	// Token: 0x04000C4E RID: 3150
	public Vector3 mainDirectionalLightRotation = new Vector3(45f, 45f, 45f);

	// Token: 0x04000C4F RID: 3151
	public bool overrideAlternateLight;

	// Token: 0x04000C50 RID: 3152
	public Vector3 alternateLightRotation = new Vector3(-25f, 235f, 45f);
}
