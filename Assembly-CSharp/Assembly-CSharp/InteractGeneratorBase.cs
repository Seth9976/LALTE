using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000FF RID: 255
[DisallowMultipleComponent]
public class InteractGeneratorBase : MonoBehaviour
{
	// Token: 0x06000C66 RID: 3174 RVA: 0x00059727 File Offset: 0x00057927
	public void Init(Scene hScene)
	{
		this.Init_Internal(hScene);
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x00059730 File Offset: 0x00057930
	public virtual void PostInteractHandlerInit(InteractHandler hInteractHandler)
	{
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00059732 File Offset: 0x00057932
	protected virtual void Init_Internal(Scene hScene)
	{
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x00059734 File Offset: 0x00057934
	private static Interact.EVENT CreateGotoDialogEvent(int nDialog)
	{
		return new Interact.EVENT
		{
			nType = Interact.EVENT.TYPE.GotoDialog,
			nUserData = nDialog
		};
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x0005974C File Offset: 0x0005794C
	protected static void AddGotoDialogEventOption(Interact.DIALOGTEXT hDialogText, string sOption, int nDialog)
	{
		hDialogText.bUseOptions = true;
		Interact.DIALOGOPTION dialogoption = new Interact.DIALOGOPTION();
		dialogoption.sText = sOption;
		InteractGeneratorBase.AddGotoDialogEvent(dialogoption.hEventLists, nDialog);
		hDialogText.hOptions.Add(dialogoption);
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00059788 File Offset: 0x00057988
	protected static void AddGotoDialogEvent(List<Interact.EVENTLIST> hEventListList, int nDialog)
	{
		Interact.EVENTLIST eventlist = ((hEventListList.Count > 0) ? hEventListList[0] : null);
		if (eventlist == null)
		{
			eventlist = new Interact.EVENTLIST();
			hEventListList.Add(eventlist);
		}
		eventlist.hEvents.Add(InteractGeneratorBase.CreateGotoDialogEvent(nDialog));
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x000597CC File Offset: 0x000579CC
	protected static void AddExitInteractOption(Interact.DIALOGTEXT hDialogText, string sLabel)
	{
		Interact.DIALOGOPTION dialogoption = new Interact.DIALOGOPTION();
		dialogoption.sText = sLabel;
		hDialogText.hOptions.Add(dialogoption);
	}
}
