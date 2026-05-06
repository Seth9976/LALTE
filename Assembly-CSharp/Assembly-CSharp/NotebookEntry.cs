using System;
using UnityEngine;

// Token: 0x0200010E RID: 270
[CreateAssetMenu(fileName = "New Notebook Entry", menuName = "Perspective Asset/Notebook Entry", order = -500)]
public class NotebookEntry : ScriptableObject
{
	// Token: 0x06000CDE RID: 3294 RVA: 0x0005C0E2 File Offset: 0x0005A2E2
	public NotebookEntry.LocalizationTags GetLocalizationTags()
	{
		if (!this.m_hLocalizationTags.initialized)
		{
			this.m_hLocalizationTags.Init(this);
		}
		return this.m_hLocalizationTags;
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x0005C103 File Offset: 0x0005A303
	public string GetText()
	{
		return LevelLocalizationTools.SelectString(this.text, this.GetLocalizationTags().text);
	}

	// Token: 0x04000DF6 RID: 3574
	public string text = "New Notebook Entry";

	// Token: 0x04000DF7 RID: 3575
	public bool queueEntryDuringPassiveLoop = true;

	// Token: 0x04000DF8 RID: 3576
	public bool queueStrikeDuringPassiveLoop = true;

	// Token: 0x04000DF9 RID: 3577
	private NotebookEntry.LocalizationTags m_hLocalizationTags = new NotebookEntry.LocalizationTags();

	// Token: 0x02000350 RID: 848
	public class LocalizationTags
	{
		// Token: 0x06001DE9 RID: 7657 RVA: 0x000EDFB4 File Offset: 0x000EC1B4
		public void Init(NotebookEntry NotebookEntry)
		{
			string text = LevelLocalizationTools.CreateGeneratedTagBase(NotebookEntry.name.ToUpper());
			this.text = string.Format("{0}_TEXT", text);
			this.initialized = true;
		}

		// Token: 0x04002698 RID: 9880
		public bool initialized;

		// Token: 0x04002699 RID: 9881
		public string text = string.Empty;
	}
}
