using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000100 RID: 256
public class ContemplateInteract
{
	// Token: 0x06000C6E RID: 3182 RVA: 0x000597FC File Offset: 0x000579FC
	private static Interact.DIALOG FindDialogOfType(Interact hInteract, Interact.DIALOG.TEXTMODE nType)
	{
		int i = 0;
		int count = hInteract.hDialogs.Count;
		while (i < count)
		{
			if (hInteract.hDialogs[i].nTextMode == nType)
			{
				return hInteract.hDialogs[i];
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x00059844 File Offset: 0x00057A44
	public static void InitCommonInstance(Interact hInteract, SaveGameObjectLookup hSaveGameLookup)
	{
		hInteract.SetIncludeInSaveGame(false);
		Interact.DIALOG dialog = ContemplateInteract.FindDialogOfType(hInteract, Interact.DIALOG.TEXTMODE.Document);
		if (dialog != null)
		{
			if (dialog.hDocuments == null)
			{
				dialog.hDocuments = new List<Interact.DIALOGDOCUMENT>(16);
			}
			else
			{
				dialog.hDocuments.Capacity = 16;
			}
		}
		int i = 0;
		int count = hInteract.hDialogs.Count;
		while (i < count)
		{
			Interact.DIALOG dialog2 = hInteract.hDialogs[i];
			if (dialog2.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
			{
				if (dialog2.hCutscene == null)
				{
					dialog2.hCutscene = new Interact.DIALOGCUTSCENE();
				}
				foreach (Interact.DIALOGTEXT dialogtext in dialog2.hTexts)
				{
					foreach (Interact.DIALOGOPTION dialogoption in dialogtext.hOptions)
					{
						foreach (Interact.EVENTLIST eventlist in dialogoption.hEventLists)
						{
							foreach (Interact.EVENT @event in eventlist.hEvents)
							{
								Interact interact;
								if (@event.nType == Interact.EVENT.TYPE.Interact && @event.GetReferenceAs<Interact>(out interact) && interact.gameObject.scene != hSaveGameLookup.gameObject.scene)
								{
									GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(interact.gameObject);
									gameObject.transform.SetParent(hSaveGameLookup.GetDynamicInteractsParent().transform, false);
									@event.hReference = gameObject.GetComponent<Interact>();
								}
							}
						}
					}
				}
			}
			i++;
		}
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x00059A70 File Offset: 0x00057C70
	public static void OnStartContemplateInteract(Interact hInteract, CutsceneAsset hCutscene)
	{
		int i = 0;
		int count = hInteract.hDialogs.Count;
		while (i < count)
		{
			Interact.DIALOG dialog = hInteract.hDialogs[i];
			if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
			{
				dialog.hCutscene.hAsset = hCutscene;
			}
			i++;
		}
	}
}
