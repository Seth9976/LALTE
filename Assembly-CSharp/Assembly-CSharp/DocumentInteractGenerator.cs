using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000F5 RID: 245
public class DocumentInteractGenerator : InteractGeneratorBase
{
	// Token: 0x06000BFA RID: 3066 RVA: 0x0005610C File Offset: 0x0005430C
	private static string FindGotoDialogOption(Interact hInteract, int nDialogIndex)
	{
		foreach (Interact.DIALOG dialog in hInteract.hDialogs)
		{
			foreach (Interact.DIALOGTEXT dialogtext in dialog.hTexts)
			{
				if (dialogtext.bUseOptions)
				{
					foreach (Interact.DIALOGOPTION dialogoption in dialogtext.hOptions)
					{
						foreach (Interact.EVENTLIST eventlist in dialogoption.hEventLists)
						{
							foreach (Interact.EVENT @event in eventlist.hEvents)
							{
								if (@event.nType == Interact.EVENT.TYPE.GotoDialog && @event.nUserData == nDialogIndex)
								{
									return dialogoption.sText;
								}
							}
						}
					}
				}
			}
		}
		return string.Empty;
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x000562CC File Offset: 0x000544CC
	public static void CopyScriptAudio(SGScriptAudio hFromScriptAudio, SGScriptAudio hToScriptAudio)
	{
		hToScriptAudio.CopyFrom(hFromScriptAudio);
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x000562D8 File Offset: 0x000544D8
	public static void CopyDocumentNeeds(Interact.DIALOG hFromDialog, Interact.DIALOG hToDialog, bool bCopyDesc, bool bContemplate)
	{
		if (bCopyDesc)
		{
			hToDialog.sDesc = hFromDialog.sDesc;
		}
		if (!bContemplate)
		{
			hToDialog.bConsumeDialog = hFromDialog.bConsumeDialog;
			DocumentInteractGenerator.CopyScriptAudio(hFromDialog.hBeginSound, hToDialog.hBeginSound);
			DocumentInteractGenerator.CopyScriptAudio(hFromDialog.hPrevPageSound, hToDialog.hPrevPageSound);
			DocumentInteractGenerator.CopyScriptAudio(hFromDialog.hNextPageSound, hToDialog.hNextPageSound);
			hToDialog.fMusicVolume = hFromDialog.fMusicVolume;
			hToDialog.fSubTrackVolume = hFromDialog.fSubTrackVolume;
			hToDialog.fSoundEffectVolume = hFromDialog.fSoundEffectVolume;
			hToDialog.fBackgroundLoopVolume = hFromDialog.fBackgroundLoopVolume;
			DocumentInteractGenerator.CopyScriptAudio(hFromDialog.hBackgroundLoopOverride, hToDialog.hBackgroundLoopOverride);
		}
		hToDialog.gameViewFog = hFromDialog.gameViewFog;
		hToDialog.gameViewImage = hFromDialog.gameViewImage;
		hToDialog.gameViewShowTransition = hFromDialog.gameViewShowTransition;
		hToDialog.gameViewHideTransition = hFromDialog.gameViewHideTransition;
		hToDialog.textPreset = hFromDialog.textPreset;
		hToDialog.nTextMode = hFromDialog.nTextMode;
		hToDialog.hDocuments.Clear();
		if (hToDialog.nTextMode == Interact.DIALOG.TEXTMODE.Document)
		{
			int i = 0;
			int count = hFromDialog.hDocuments.Count;
			while (i < count)
			{
				Interact.DIALOGDOCUMENT dialogdocument = new Interact.DIALOGDOCUMENT();
				Interact.DIALOGDOCUMENT dialogdocument2 = hFromDialog.hDocuments[i];
				if (!(dialogdocument2.hDocumentAsset == null))
				{
					dialogdocument.hDocumentAsset = dialogdocument2.hDocumentAsset;
					dialogdocument.hRenderSettings = dialogdocument2.hRenderSettings;
					dialogdocument.hGameViewTransition = dialogdocument2.hGameViewTransition;
					hToDialog.hDocuments.Add(dialogdocument);
				}
				i++;
			}
		}
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x00056440 File Offset: 0x00054640
	protected override void Init_Internal(Scene hScene)
	{
		int num = 6;
		List<DocumentInteractGenerator.InteractDocumentDialogInfo> list = new List<DocumentInteractGenerator.InteractDocumentDialogInfo>();
		foreach (Interact interact in SGHelpers.GetSceneObjectsOfType<Interact>(hScene, true))
		{
			int i = 0;
			int count = interact.hDialogs.Count;
			while (i < count)
			{
				Interact.DIALOG dialog = interact.hDialogs[i];
				if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document)
				{
					DocumentInteractGenerator.InteractDocumentDialogInfo interactDocumentDialogInfo = new DocumentInteractGenerator.InteractDocumentDialogInfo();
					Interact.DIALOG dialog2 = (interactDocumentDialogInfo.m_hDocumentInteract = new Interact.DIALOG());
					DocumentInteractGenerator.CopyDocumentNeeds(dialog, dialog2, true, false);
					interactDocumentDialogInfo.m_sGotoString = DocumentInteractGenerator.FindGotoDialogOption(interact, i);
					if (string.IsNullOrEmpty(interactDocumentDialogInfo.m_sGotoString))
					{
						interactDocumentDialogInfo.m_sGotoString = dialog.sDesc;
					}
					if (string.IsNullOrEmpty(interactDocumentDialogInfo.m_sGotoString) && dialog2.hDocuments.Count > 0 && dialog2.hDocuments[0].hDocumentAsset != null)
					{
						interactDocumentDialogInfo.m_sGotoString = dialog2.hDocuments[0].hDocumentAsset.name;
					}
					if (string.IsNullOrEmpty(interactDocumentDialogInfo.m_sGotoString))
					{
						interactDocumentDialogInfo.m_sGotoString = "Unknown";
					}
					if (dialog2.hDocuments.Count != 0)
					{
						list.Add(interactDocumentDialogInfo);
					}
				}
				i++;
			}
		}
		int num2 = Mathf.Max(list.Count / num, 1);
		int num3 = num2;
		int num4 = 0;
		int count2 = list.Count;
		Interact orAddComponent = this.GetOrAddComponent<Interact>();
		orAddComponent.hDialogs.Clear();
		for (int j = 0; j < num2; j++)
		{
			Interact.DIALOG dialog3 = new Interact.DIALOG();
			dialog3.sDesc = string.Format("Select Page {0}", j + 1);
			orAddComponent.hDialogs.Add(dialog3);
			Interact.DIALOGTEXT dialogtext = new Interact.DIALOGTEXT();
			dialog3.nTextMode = Interact.DIALOG.TEXTMODE.TextsAndOptions;
			dialog3.hTexts.Add(dialogtext);
			dialogtext.bUseOptions = true;
			int num5 = 0;
			while (num5 < num && num4 < count2)
			{
				DocumentInteractGenerator.InteractDocumentDialogInfo interactDocumentDialogInfo2 = list[num4];
				InteractGeneratorBase.AddGotoDialogEventOption(dialogtext, interactDocumentDialogInfo2.m_sGotoString, num3 + num4);
				InteractGeneratorBase.AddGotoDialogEvent(interactDocumentDialogInfo2.m_hDocumentInteract.hEventLists, j);
				num4++;
				num5++;
			}
			if (j != 0)
			{
				InteractGeneratorBase.AddGotoDialogEventOption(dialogtext, "Previous", j - 1);
			}
			if (j != num2 - 1)
			{
				InteractGeneratorBase.AddGotoDialogEventOption(dialogtext, "Next", j + 1);
			}
			InteractGeneratorBase.AddExitInteractOption(dialogtext, "Exit");
		}
		foreach (DocumentInteractGenerator.InteractDocumentDialogInfo interactDocumentDialogInfo3 in list)
		{
			orAddComponent.hDialogs.Add(interactDocumentDialogInfo3.m_hDocumentInteract);
		}
	}

	// Token: 0x0200031F RID: 799
	private class InteractDocumentDialogInfo
	{
		// Token: 0x04002592 RID: 9618
		public string m_sGotoString;

		// Token: 0x04002593 RID: 9619
		public Interact.DIALOG m_hDocumentInteract;
	}
}
