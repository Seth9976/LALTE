using System;
using UnityEngine;

// Token: 0x02000104 RID: 260
public class LatlePatchManager : MonoBehaviour
{
	// Token: 0x06000C8A RID: 3210 RVA: 0x0005A5FC File Offset: 0x000587FC
	public void OnLoad_ProcessNotebookEntries(SaveHandler.SAVESLOT hLoadData)
	{
		InteractHandler.NotebookEntryState notebookEntryState = null;
		if (this.pianoNote.notebookEntry != null)
		{
			int i = 0;
			int count = hLoadData.hNotebookEntries.Count;
			while (i < count)
			{
				InteractHandler.NotebookEntryState notebookEntryState2 = hLoadData.hNotebookEntries[i];
				if (notebookEntryState2.m_hNotebookEntry == this.pianoNote.notebookEntry)
				{
					notebookEntryState = notebookEntryState2;
				}
				i++;
			}
		}
		int j = 0;
		int num = hLoadData.hInteractFlags.Count;
		while (j < num)
		{
			string text = hLoadData.hInteractFlags[j];
			if (notebookEntryState == null && text.StartsWith("PATCH_HAS_PIANO_NOTE"))
			{
				int num2;
				if (this.pianoNote.notebookEntry != null && this.pianoNote.ExtractNoteIndex(text, out num2) && num2 <= hLoadData.hNotebookEntries.Count)
				{
					notebookEntryState = new InteractHandler.NotebookEntryState();
					notebookEntryState.m_hNotebookEntry = this.pianoNote.notebookEntry;
					hLoadData.hNotebookEntries.Insert(num2, notebookEntryState);
				}
				hLoadData.hInteractFlags.RemoveAt(j);
				num--;
			}
			else
			{
				j++;
			}
		}
		if (this.pianoNote.notebookEntry != null && notebookEntryState == null && this.pianoNote.pianoTriggerInteract != null && this.pianoNote.pianoTriggerInteract.HasBeenShown())
		{
			notebookEntryState = new InteractHandler.NotebookEntryState();
			notebookEntryState.m_hNotebookEntry = this.pianoNote.notebookEntry;
			hLoadData.hNotebookEntries.Add(notebookEntryState);
		}
		if (notebookEntryState != null)
		{
			notebookEntryState.m_nFlags = InteractHandler.NotebookEntryFlags.Active;
			if (hLoadData.hInteractFlags.IndexOf("PIANOSOLVED") != -1)
			{
				notebookEntryState.m_nFlags |= InteractHandler.NotebookEntryFlags.Strike;
			}
		}
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x0005A798 File Offset: 0x00058998
	public void OnSave_ProcessNotebookEntries(SaveHandler.SAVESLOT hSaveSlot)
	{
		int i = 0;
		int num = hSaveSlot.hNotebookEntries.Count;
		int num2 = 0;
		while (i < num)
		{
			InteractHandler.NotebookEntryState notebookEntryState = hSaveSlot.hNotebookEntries[i];
			if (this.pianoNote.notebookEntry != null && notebookEntryState.m_hNotebookEntry == this.pianoNote.notebookEntry)
			{
				hSaveSlot.hInteractFlags.Add(LatlePatchManager.PianoNotePatchData.CreateSaveGameFlag(num2));
				hSaveSlot.hNotebookEntries.RemoveAt(i);
				num--;
			}
			else
			{
				i++;
			}
			num2++;
		}
	}

	// Token: 0x04000D9A RID: 3482
	public LatlePatchManager.PianoNotePatchData pianoNote;

	// Token: 0x02000345 RID: 837
	[Serializable]
	public struct PianoNotePatchData
	{
		// Token: 0x06001DD7 RID: 7639 RVA: 0x000ED8CD File Offset: 0x000EBACD
		public static string CreateSaveGameFlag(int nIndex)
		{
			return string.Format("{0}_{1}", "PATCH_HAS_PIANO_NOTE", nIndex);
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x000ED8E4 File Offset: 0x000EBAE4
		public bool ExtractNoteIndex(string sSavedFlag, out int nIndex)
		{
			return int.TryParse(sSavedFlag.Substring("PATCH_HAS_PIANO_NOTE".Length + 1), out nIndex);
		}

		// Token: 0x04002673 RID: 9843
		public const string SavedAsFlag = "PATCH_HAS_PIANO_NOTE";

		// Token: 0x04002674 RID: 9844
		public const string CompletedFlag = "PIANOSOLVED";

		// Token: 0x04002675 RID: 9845
		public NotebookEntry notebookEntry;

		// Token: 0x04002676 RID: 9846
		public Interact pianoTriggerInteract;
	}
}
