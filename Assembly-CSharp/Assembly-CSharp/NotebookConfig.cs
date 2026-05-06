using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000180 RID: 384
[CreateAssetMenu(fileName = "New Notebook Config", menuName = "Perspective Asset/Config/Notebook Config", order = -500)]
public class NotebookConfig : ScriptableObject
{
	// Token: 0x04001780 RID: 6016
	public float notebookWidth = 1620f;

	// Token: 0x04001781 RID: 6017
	public int maxLinesPerPage = 8;

	// Token: 0x04001782 RID: 6018
	public float notebookOffsetY;

	// Token: 0x04001783 RID: 6019
	[InlineEditableScriptableObject]
	public TextPreset noteTextPreset;

	// Token: 0x04001784 RID: 6020
	public List<NotebookEntry> defaultNotebookEntries = new List<NotebookEntry>();

	// Token: 0x04001785 RID: 6021
	[SGLocalizedString]
	public List<string> defaultPersonalHistory = new List<string>();

	// Token: 0x04001786 RID: 6022
	public bool showNewestFirst;

	// Token: 0x04001787 RID: 6023
	public bool showHistoryTimeStamp;

	// Token: 0x04001788 RID: 6024
	[InlineEditableScriptableObject]
	public TextPreset pageIndicatorPreset;

	// Token: 0x04001789 RID: 6025
	public float pageIndicatorOffsetX;

	// Token: 0x0400178A RID: 6026
	public float pageIndicatorOffsetY;

	// Token: 0x0400178B RID: 6027
	[Space(10f)]
	public SGScriptAudio notebookOpenSound = new SGScriptAudio();

	// Token: 0x0400178C RID: 6028
	public SGScriptAudio notebookCloseSound = new SGScriptAudio();

	// Token: 0x0400178D RID: 6029
	public SGScriptAudio notebookPrevPageSound = new SGScriptAudio();

	// Token: 0x0400178E RID: 6030
	public SGScriptAudio notebookNextPageSound = new SGScriptAudio();

	// Token: 0x0400178F RID: 6031
	[Header("Randomness")]
	public float randomTranslationMinX;

	// Token: 0x04001790 RID: 6032
	public float randomTranslationMaxX;

	// Token: 0x04001791 RID: 6033
	public float randomTranslationMinY;

	// Token: 0x04001792 RID: 6034
	public float randomTranslationMaxY;

	// Token: 0x04001793 RID: 6035
	public float randomRotationMinZ;

	// Token: 0x04001794 RID: 6036
	public float randomRotationMaxZ;

	// Token: 0x04001795 RID: 6037
	public float randomScaleMin = 1f;

	// Token: 0x04001796 RID: 6038
	public float randomScaleMax = 1f;
}
