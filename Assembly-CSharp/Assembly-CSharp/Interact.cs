using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000FC RID: 252
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class Interact : MonoBehaviour, IActiveObject
{
	// Token: 0x06000C29 RID: 3113 RVA: 0x00057F60 File Offset: 0x00056160
	public static int GetNextIndex(Interact.ALTERNATEMODE nMode, int nLastIndex, int nTotalCount)
	{
		int num = 0;
		if (nTotalCount > 1)
		{
			if (nMode != Interact.ALTERNATEMODE.SequenceOnce)
			{
				if (nMode == Interact.ALTERNATEMODE.SequenceRepeat)
				{
					num = (nLastIndex + 1) % nTotalCount;
				}
			}
			else
			{
				num = Mathf.Min(nLastIndex + 1, nTotalCount - 1);
			}
		}
		return num;
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x00057F94 File Offset: 0x00056194
	public static int GetNextRandomIndex(int nLastIndex, List<int> hRandomOrder, ref int nRandomIndex)
	{
		int num = 0;
		if (hRandomOrder.Count > 1)
		{
			if (nRandomIndex >= 0 && nRandomIndex < hRandomOrder.Count - 1)
			{
				int num2 = nRandomIndex + 1;
				nRandomIndex = num2;
				num = hRandomOrder[num2];
			}
			else if (nRandomIndex == -1 || nRandomIndex == hRandomOrder.Count - 1)
			{
				nRandomIndex = 0;
				hRandomOrder.Shuffle<int>();
				while (nLastIndex == hRandomOrder[0])
				{
					hRandomOrder.Shuffle<int>();
				}
				num = hRandomOrder[0];
			}
		}
		return num;
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x00058004 File Offset: 0x00056204
	public bool HasInfoString()
	{
		string text;
		if (InteractHandler.Instance.GetInteractAlternateInfoString(this, out text))
		{
			return !string.IsNullOrEmpty(text);
		}
		return !string.IsNullOrEmpty(this.infoString);
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x00058038 File Offset: 0x00056238
	public void GetCurrentInfoString(ref string sInfoOut)
	{
		string text;
		if (InteractHandler.Instance.GetInteractAlternateInfoString(this, out text))
		{
			sInfoOut = text;
			return;
		}
		sInfoOut = this.infoString;
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00058060 File Offset: 0x00056260
	public bool HasDialog(string sDesc, out Interact.DIALOG hDialog)
	{
		for (int i = 0; i < this.hDialogs.Count; i++)
		{
			if (this.hDialogs[i].sDesc.CompareTo(sDesc) == 0)
			{
				hDialog = this.hDialogs[i];
				return true;
			}
		}
		hDialog = null;
		return false;
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x000580B0 File Offset: 0x000562B0
	public void SetIncludeInSaveGame(bool bValue)
	{
		this.m_bIncludeInSaveGame = bValue;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x000580B9 File Offset: 0x000562B9
	public bool IncludeInSaveGame()
	{
		return this.m_bIncludeInSaveGame;
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x000580C4 File Offset: 0x000562C4
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			Interact.INTERACTSTATE interactstate = (Interact.INTERACTSTATE)objectstate;
			base.gameObject.SetActive(interactstate.bActive);
			this.m_hTransform.localPosition = interactstate.vLocalPos;
			this.m_hTransform.localRotation = interactstate.qLocalRot;
			this.m_nTotalShowCount = interactstate.nTotalShowCount;
			this.condition.SetTriggered(interactstate.bConditionTriggered);
			this.condition.SetRemainingBlockingFlags(interactstate.hConditionRemainingBlockingFlags);
			for (int i = 0; i < this.hDialogs.Count; i++)
			{
				Interact.DIALOG dialog = this.hDialogs[i];
				Interact.INTERACTSTATE.DIALOGSTATE dialogstate = interactstate.hDialogStates[i];
				dialog.bDialogIsConsumed = dialogstate.bIsConsumed;
				for (int j = 0; j < dialog.hEventLists.Count; j++)
				{
					dialog.hEventLists[j].bListIsConsumed = dialogstate.hEventListConsumed[j];
				}
				for (int k = 0; k < dialog.hTexts.Count; k++)
				{
					Interact.DIALOGTEXT dialogtext = dialog.hTexts[k];
					Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE textstate = dialogstate.hTextStates[k];
					dialogtext.bTextIsConsumed = textstate.bIsConsumed;
					dialogtext.nLastTextIndex = textstate.nLastTextIndex;
					for (int l = 0; l < dialogtext.hOptions.Count; l++)
					{
						Interact.DIALOGOPTION dialogoption = dialogtext.hOptions[l];
						Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE optionstate = textstate.hOptionStates[l];
						dialogoption.bOptionIsConsumed = optionstate.bIsConsumed;
						for (int m = 0; m < dialogoption.hEventLists.Count; m++)
						{
							dialogoption.hEventLists[m].bListIsConsumed = optionstate.hEventListConsumed[m];
						}
					}
				}
				for (int n = 0; n < dialog.hSubtitles.Count; n++)
				{
					Interact.DIALOGSUBTITLE dialogsubtitle = dialog.hSubtitles[n];
					Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE subtitlestate = dialogstate.hSubtitleStates[n];
					dialogsubtitle.bTextIsConsumed = subtitlestate.bIsConsumed;
					dialogsubtitle.nLastTextIndex = subtitlestate.nLastTextIndex;
				}
				if (dialog.hCutscene != null && dialogstate.hCutsceneStates.Count > 0)
				{
					dialog.hCutscene.nLastCutsceneIndex = dialogstate.hCutsceneStates[0].nLastCutsceneIndex;
				}
			}
			if (this.m_hItemCollector != null)
			{
				this.m_hItemCollector.LoadState(interactstate.m_hItemCollectorData);
			}
			if (this.m_hLookAroundProp != null)
			{
				this.m_hLookAroundProp.LoadState(interactstate.m_hLookAroundPropData);
			}
		}
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x0005836C File Offset: 0x0005656C
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		Interact.INTERACTSTATE interactstate = new Interact.INTERACTSTATE();
		interactstate.bActive = base.gameObject.activeSelf;
		interactstate.vLocalPos = this.m_hTransform.localPosition;
		interactstate.qLocalRot = this.m_hTransform.localRotation;
		interactstate.nTotalShowCount = this.m_nTotalShowCount;
		interactstate.bConditionTriggered = this.condition.IsTriggered();
		interactstate.hConditionRemainingBlockingFlags = this.condition.GetRemainingBlockingFlags();
		interactstate.hDialogStates.Clear();
		for (int i = 0; i < this.hDialogs.Count; i++)
		{
			Interact.DIALOG dialog = this.hDialogs[i];
			Interact.INTERACTSTATE.DIALOGSTATE dialogstate = new Interact.INTERACTSTATE.DIALOGSTATE();
			dialogstate.bIsConsumed = dialog.bDialogIsConsumed;
			for (int j = 0; j < dialog.hEventLists.Count; j++)
			{
				dialogstate.hEventListConsumed.Add(dialog.hEventLists[j].bListIsConsumed);
			}
			for (int k = 0; k < dialog.hTexts.Count; k++)
			{
				Interact.DIALOGTEXT dialogtext = dialog.hTexts[k];
				Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE textstate = new Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE();
				textstate.bIsConsumed = dialogtext.bTextIsConsumed;
				textstate.nLastTextIndex = dialogtext.nLastTextIndex;
				for (int l = 0; l < dialogtext.hOptions.Count; l++)
				{
					Interact.DIALOGOPTION dialogoption = dialogtext.hOptions[l];
					Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE optionstate = new Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE();
					optionstate.bIsConsumed = dialogoption.bOptionIsConsumed;
					for (int m = 0; m < dialogoption.hEventLists.Count; m++)
					{
						optionstate.hEventListConsumed.Add(dialogoption.hEventLists[m].bListIsConsumed);
					}
					textstate.hOptionStates.Add(optionstate);
				}
				dialogstate.hTextStates.Add(textstate);
			}
			for (int n = 0; n < dialog.hSubtitles.Count; n++)
			{
				Interact.DIALOGSUBTITLE dialogsubtitle = dialog.hSubtitles[n];
				Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE subtitlestate = new Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE();
				subtitlestate.bIsConsumed = dialogsubtitle.bTextIsConsumed;
				subtitlestate.nLastTextIndex = dialogsubtitle.nLastTextIndex;
				dialogstate.hSubtitleStates.Add(subtitlestate);
			}
			if (dialog.hCutscene != null)
			{
				Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE cutscenestate = new Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE();
				cutscenestate.nLastCutsceneIndex = dialog.hCutscene.nLastCutsceneIndex;
				dialogstate.hCutsceneStates.Add(cutscenestate);
			}
			interactstate.hDialogStates.Add(dialogstate);
		}
		if (this.m_hItemCollector != null)
		{
			interactstate.m_hItemCollectorData = new ItemCollector.ItemCollectorLoadSaveData();
			this.m_hItemCollector.SaveState(interactstate.m_hItemCollectorData);
		}
		if (this.m_hLookAroundProp != null)
		{
			interactstate.m_hLookAroundPropData = new LookAroundProp.LOOKAROUNDSAVESTATE();
			this.m_hLookAroundProp.SaveState(interactstate.m_hLookAroundPropData);
		}
		hSaveData.hObjectStates.Add(this, interactstate);
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x0005863C File Offset: 0x0005683C
	public int FindDialogByDesc(string sDesc)
	{
		int i = 0;
		int count = this.hDialogs.Count;
		while (i < count)
		{
			if (this.hDialogs[i].sDesc == sDesc)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x00058680 File Offset: 0x00056880
	private void InitCutsceneInstances()
	{
		CutsceneHandler instance = CutsceneHandler.Instance;
		int i = 0;
		int count = this.hDialogs.Count;
		while (i < count)
		{
			Interact.DIALOG dialog = this.hDialogs[i];
			instance.RegisterCutsceneAssets(dialog.GetCutsceneAssets());
			i++;
		}
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x000586C4 File Offset: 0x000568C4
	public void Init()
	{
		this.condition.ResetRemainingBlockingFlags();
		this.m_hTransform = base.transform;
		this.m_bDefaultState = base.gameObject.activeSelf;
		this.m_hRenderer = base.GetComponent<Renderer>();
		base.GetComponents<Collider>(this.m_hColliders);
		this.m_hCurrentRoom = base.GetComponentInParent<RoomParent>();
		this.m_bPuzzleViewInteract = base.GetComponentInChildren<PuzzleView>(true) != null;
		this.m_hPosersInHierarchy = new List<Poser>(base.GetComponentsInChildren<Poser>(true));
		for (int i = 0; i < this.m_hPosersInHierarchy.Count; i++)
		{
			this.m_hPosersInHierarchy[i].Init();
		}
		this.m_hMoveOnBeatInHierarchy = new List<MoveOnBeat>(base.GetComponentsInChildren<MoveOnBeat>(true));
		this.InitCutsceneInstances();
		foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>(true))
		{
			if (!(SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<Poser>(renderer.transform) != null))
			{
				this.m_hHighlightModifier.AddRenderer(renderer);
			}
		}
		this.m_hDoorScript = base.GetComponentInChildren<Door>(true);
		Transform transform = ((FuzzyGameState.LoreleiState.l_hLoreleiInstance != null) ? FuzzyGameState.LoreleiState.l_hLoreleiInstance.lastComputerTransform : null);
		GameObject gameObject = ((transform != null) ? transform.gameObject : null);
		if (this.m_hDoorScript != null)
		{
			for (int k = 0; k < this.hDialogs.Count; k++)
			{
				List<Interact.EVENT> eventsOfType = this.hDialogs[k].GetEventsOfType(Interact.EVENT.TYPE.TeleportLorelei, false);
				for (int l = 0; l < eventsOfType.Count; l++)
				{
					Interact.EVENT @event = eventsOfType[l];
					if (@event.hObject != null && @event.hObject != gameObject)
					{
						RoomParent roomParent = RoomParent.ResolveRoomParent(@event.hObject.transform);
						if (roomParent == null || !roomParent.gameObject.activeInHierarchy)
						{
							for (int m = 0; m < this.m_hColliders.Count; m++)
							{
								this.m_hColliders[m].enabled = false;
							}
						}
						else
						{
							this.m_hDoorScript.destinationRooms.AddUnique(roomParent);
						}
					}
				}
			}
		}
		this.m_hPosterPuzzle = base.GetComponent<PosterPuzzle>();
		this.m_hItemCollector = base.GetComponent<ItemCollector>();
		if (this.m_hItemCollector != null)
		{
			this.m_hItemCollector.Init();
		}
		this.m_hLookAroundProp = base.GetComponent<LookAroundProp>();
		if (this.m_hLookAroundProp != null)
		{
			this.m_hLookAroundProp.Init();
		}
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x0005894C File Offset: 0x00056B4C
	public bool IsPureTeleport()
	{
		if (this.trigger == Interact.TRIGGER.CharacterController && this.hDialogs.Count == 1)
		{
			Interact.DIALOG dialog = this.hDialogs[0];
			if (!dialog.bConsumeDialog && dialog.nTextMode == Interact.DIALOG.TEXTMODE.TextsAndOptions && dialog.hTexts.Count == 1 && dialog.hEventLists.Count == 1)
			{
				Interact.EVENTLIST eventlist = dialog.hEventLists[0];
				if (eventlist.hEvents.Count == 1 && !eventlist.bConsumeList)
				{
					return eventlist.hEvents[0].nType == Interact.EVENT.TYPE.TeleportLorelei;
				}
			}
		}
		return false;
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x000589E4 File Offset: 0x00056BE4
	public void OnReset(bool bLoadState = false)
	{
		base.gameObject.SetActive(this.m_bDefaultState);
		if (!bLoadState)
		{
			if (this.trigger == Interact.TRIGGER.Condition)
			{
				this.condition.SetTriggered(false);
				this.condition.ResetRemainingBlockingFlags();
			}
			this.m_nTotalShowCount = 0;
			this.ClearRuntimeRequestFlags();
			for (int i = 0; i < this.hDialogs.Count; i++)
			{
				Interact.DIALOG dialog = this.hDialogs[i];
				dialog.bDialogIsConsumed = false;
				foreach (Interact.EVENTLIST eventlist in dialog.hEventLists)
				{
					eventlist.bListIsConsumed = false;
				}
				for (int j = 0; j < dialog.hTexts.Count; j++)
				{
					Interact.DIALOGTEXT dialogtext = dialog.hTexts[j];
					dialogtext.bTextIsConsumed = false;
					dialogtext.nLastTextIndex = -1;
					for (int k = 0; k < dialogtext.hOptions.Count; k++)
					{
						Interact.DIALOGOPTION dialogoption = dialogtext.hOptions[k];
						dialogoption.bOptionIsConsumed = false;
						foreach (Interact.EVENTLIST eventlist2 in dialogoption.hEventLists)
						{
							eventlist2.bListIsConsumed = false;
						}
					}
				}
				for (int l = 0; l < dialog.hSubtitles.Count; l++)
				{
					Interact.DIALOGSUBTITLE dialogsubtitle = dialog.hSubtitles[l];
					dialogsubtitle.bTextIsConsumed = false;
					dialogsubtitle.nLastTextIndex = -1;
				}
				if (dialog.hCutscene != null)
				{
					dialog.hCutscene.nLastCutsceneIndex = -1;
				}
			}
		}
		if (this.m_hItemCollector != null)
		{
			this.m_hItemCollector.OnReset(bLoadState);
		}
		if (this.m_hLookAroundProp != null)
		{
			this.m_hLookAroundProp.OnReset(bLoadState);
		}
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x00058BD0 File Offset: 0x00056DD0
	public void RegisterInLookup(Dictionary<Collider, Interact> hLookup)
	{
		for (int i = 0; i < this.m_hColliders.Count; i++)
		{
			Collider collider = this.m_hColliders[i];
			Interact interact;
			if (!hLookup.TryGetValue(collider, out interact))
			{
				hLookup.Add(collider, this);
			}
		}
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00058C14 File Offset: 0x00056E14
	public void UnRegisterInLookup(Dictionary<Collider, Interact> hLookup)
	{
		for (int i = 0; i < this.m_hColliders.Count; i++)
		{
			hLookup.Remove(this.m_hColliders[i]);
		}
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x00058C4C File Offset: 0x00056E4C
	public void ClearSelection()
	{
		for (int i = 0; i < this.hDialogs.Count; i++)
		{
			Interact.DIALOG dialog = this.hDialogs[i];
			for (int j = 0; j < dialog.hTexts.Count; j++)
			{
				dialog.hTexts[j].nLastSelectedOption = -1;
			}
		}
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x00058CA4 File Offset: 0x00056EA4
	public void ClearRuntimeRequestFlags()
	{
		for (int i = 0; i < this.hDialogs.Count; i++)
		{
			this.hDialogs[i].m_nRuntimeRequestFlags = Interact.DialogRequestFlags.None;
		}
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x00058CD9 File Offset: 0x00056ED9
	public float GetTimeSinceInteractBegin()
	{
		return this.m_fTimeSinceInteractBegin;
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x00058CE4 File Offset: 0x00056EE4
	public void OnInteractBegin(bool bOptionKeepSelection)
	{
		if (this.OnInteractBeginCallback != null)
		{
			this.OnInteractBeginCallback(this);
		}
		SGFW.GameLogic.LevelLogic.OnHierarchyBecomeVisible(this.m_hTransform);
		this.m_nTotalShowCount++;
		this.m_fTimeSinceInteractBegin = 0f;
		if (this.trigger == Interact.TRIGGER.Condition)
		{
			this.condition.SetTriggered(true);
		}
		if (!bOptionKeepSelection)
		{
			this.ClearSelection();
		}
		if (this.m_bPuzzleViewInteract)
		{
			this.m_fHighlightValue = 0f;
			this.m_fHighlightSoundVolume = 0f;
		}
		this.ApplyHighlight(0f, 0f);
		for (int i = 0; i < this.m_hPosersInHierarchy.Count; i++)
		{
			this.m_hPosersInHierarchy[i].ResetHighlight();
		}
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00058DA8 File Offset: 0x00056FA8
	public void OnInteractUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceInteractBegin += fDeltaTime;
		if (!CutsceneHandler.Instance.IsForegroundCutsceneInProgress())
		{
			for (int i = 0; i < this.m_hMoveOnBeatInHierarchy.Count; i++)
			{
				this.m_hMoveOnBeatInHierarchy[i].ApplyTransform(this.m_fTimeSinceInteractBegin);
			}
		}
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00058DFC File Offset: 0x00056FFC
	public void OnInteractComplete()
	{
		if (this.OnInteractCompleteCallback != null)
		{
			this.OnInteractCompleteCallback(this);
		}
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x00058E12 File Offset: 0x00057012
	public bool IsActive()
	{
		return base.enabled && base.gameObject.activeInHierarchy;
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x00058E29 File Offset: 0x00057029
	public bool IsAutoInteract()
	{
		return this.trigger == Interact.TRIGGER.CharacterController && this.m_hColliders.Count > 0;
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x00058E44 File Offset: 0x00057044
	public bool IsDoorInteract()
	{
		return this.m_hDoorScript != null;
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x00058E52 File Offset: 0x00057052
	public bool HasBeenShown()
	{
		return this.m_nTotalShowCount > 0;
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x00058E5D File Offset: 0x0005705D
	public int GetTotalShownCount()
	{
		return this.m_nTotalShowCount;
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x00058E65 File Offset: 0x00057065
	public Transform GetTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x00058E6D File Offset: 0x0005706D
	public RoomParent GetCurrentRoom()
	{
		return this.m_hCurrentRoom;
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x00058E78 File Offset: 0x00057078
	public Vector3 GetColliderWorldCenter()
	{
		if (this.m_hColliders.Count > 0 && this.m_hColliders[0] != null)
		{
			return this.m_hColliders[0].bounds.center;
		}
		return Vector3.zero;
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x00058EC6 File Offset: 0x000570C6
	public Door GetDoorScript()
	{
		return this.m_hDoorScript;
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x00058ECE File Offset: 0x000570CE
	public PosterPuzzle GetPosterPuzzle()
	{
		return this.m_hPosterPuzzle;
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x00058ED6 File Offset: 0x000570D6
	public ItemCollector GetItemCollector()
	{
		return this.m_hItemCollector;
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x00058EDE File Offset: 0x000570DE
	public LookAroundProp GetLookAroundProp()
	{
		return this.m_hLookAroundProp;
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x00058EE8 File Offset: 0x000570E8
	public Poser GetPoser(Poser.ID nID)
	{
		for (int i = 0; i < this.m_hPosersInHierarchy.Count; i++)
		{
			if (this.m_hPosersInHierarchy[i].poserID == nID)
			{
				return this.m_hPosersInHierarchy[i];
			}
		}
		return null;
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x00058F2D File Offset: 0x0005712D
	public List<Poser> GetPosersInHierarchy()
	{
		return this.m_hPosersInHierarchy;
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x00058F35 File Offset: 0x00057135
	public bool IsPoserInHierarchy(Poser hPoser)
	{
		return this.m_hPosersInHierarchy.Contains(hPoser);
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x00058F44 File Offset: 0x00057144
	public void ResetPosers()
	{
		for (int i = 0; i < this.m_hPosersInHierarchy.Count; i++)
		{
			this.m_hPosersInHierarchy[i].ResumeInitialPose();
		}
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x00058F78 File Offset: 0x00057178
	public void SetOverrideUseItemInteract(Interact hInteract)
	{
		this.m_hOverrideUseItemInteract = hInteract;
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x00058F81 File Offset: 0x00057181
	public Interact GetOverrideUseItemInteract()
	{
		return this.m_hOverrideUseItemInteract;
	}

	// Token: 0x06000C51 RID: 3153 RVA: 0x00058F8C File Offset: 0x0005718C
	public void SetWantsHighlight(bool bValue)
	{
		if (bValue && !this.HasActiveHighlight())
		{
			SGFW.GameLogic.LevelLogic.AddActiveObject(this);
			if (this.autoMemory != null)
			{
				InteractHandler.Instance.External_AddMemory(this.autoMemory, false);
			}
		}
		this.m_bWantsHighlight = bValue;
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x00058FDA File Offset: 0x000571DA
	public bool HasActiveHighlight()
	{
		return this.m_bWantsHighlight || this.m_fHighlightValue > 0f || this.m_fHighlightSoundVolume > 0f;
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x00059000 File Offset: 0x00057200
	public void ApplyHighlight(float fValue, float fSoundVolume)
	{
		this.m_hHighlightModifier.Apply(fValue, 0f);
		this.m_hHighlightSound.SetVolume(fSoundVolume);
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x0005901F File Offset: 0x0005721F
	public float GetHighlightValue()
	{
		return this.m_fHighlightValue;
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x00059028 File Offset: 0x00057228
	public void CancelHighlight(bool bImmediate = false)
	{
		this.m_fHighlightValue = 0f;
		this.m_bWantsHighlight = false;
		if (bImmediate)
		{
			this.m_hHighlightSound.Stop(true, 0f);
			this.m_fHighlightSoundVolume = 0f;
			this.m_hHighlightModifier.Clear();
			SGFW.GameLogic.LevelLogic.GetLevelUI().EndHintUI(this);
		}
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x00059088 File Offset: 0x00057288
	bool IActiveObject.ActiveUpdate(float fDeltaTime)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (fDeltaTime > 0f)
		{
			if (this.m_bWantsHighlight)
			{
				this.m_fHighlightValue += fDeltaTime / Mathf.Max(interactShared.inRangeFadeTime / Mathf.Max(interactShared.inRangeSnapThreshold, 0.0001f), 0.0001f);
				if (this.m_fHighlightValue > interactShared.inRangeSnapThreshold)
				{
					this.m_fHighlightValue = 1f;
				}
				this.m_fHighlightSoundVolume += fDeltaTime / Mathf.Max(interactShared.inRangeLoopSoundFadeInTime, 0.0001f);
			}
			else
			{
				if (this.m_fHighlightValue > interactShared.inRangeSnapThreshold)
				{
					this.m_fHighlightValue = interactShared.inRangeSnapThreshold;
				}
				this.m_fHighlightValue -= fDeltaTime / Mathf.Max(interactShared.inRangeFadeTime / Mathf.Max(interactShared.inRangeSnapThreshold, 0.0001f), 0.0001f);
				this.m_fHighlightSoundVolume -= fDeltaTime / Mathf.Max(interactShared.inRangeLoopSoundFadeOutTime, 0.0001f);
			}
		}
		this.m_fHighlightValue = Mathf.Clamp01(this.m_fHighlightValue);
		this.m_fHighlightSoundVolume = Mathf.Clamp01(this.m_fHighlightSoundVolume);
		this.ApplyHighlight(this.m_fHighlightValue, this.m_fHighlightSoundVolume);
		return this.HasActiveHighlight();
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x000591BC File Offset: 0x000573BC
	void IActiveObject.OnActiveUpdateStart()
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (interactShared.inRangeLoopSound != null)
		{
			SGGameAudio gameAudio = SGFW.GameAudio;
			this.m_hHighlightSound = gameAudio.GetDedicatedAudioHandle(interactShared.inRangeLoopSound, true, false, SGGameAudio.CHANNEL.ID.SFX);
			this.m_hHighlightSound.Play(0f, 0f, 0f);
			this.m_hHighlightSound.SetVolume(this.m_fHighlightSoundVolume);
		}
		SGFW.GameLogic.LevelLogic.GetLevelUI().BeginHintUI(this);
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x00059238 File Offset: 0x00057438
	void IActiveObject.OnActiveUpdateEnd()
	{
		this.m_hHighlightSound.Stop(true, 0f);
		this.m_bWantsHighlight = false;
		this.m_fHighlightValue = (this.m_fHighlightSoundVolume = 0f);
		this.m_hHighlightModifier.Clear();
		SGFW.GameLogic.LevelLogic.GetLevelUI().EndHintUI(this);
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x00059294 File Offset: 0x00057494
	public Interact.DialogRequestFlags GetTotalRequestFlags()
	{
		Interact.DialogRequestFlags dialogRequestFlags = Interact.DialogRequestFlags.None;
		for (int i = 0; i < this.hDialogs.Count; i++)
		{
			dialogRequestFlags |= this.hDialogs[i].m_nRuntimeRequestFlags;
		}
		return dialogRequestFlags;
	}

	// Token: 0x04000D41 RID: 3393
	private static List<Interact.EVENT> l_hEmptyEventList = new List<Interact.EVENT>();

	// Token: 0x04000D42 RID: 3394
	[Space(10f)]
	[CustomLabel("Default Info String")]
	public string infoString;

	// Token: 0x04000D43 RID: 3395
	[NonSerialized]
	public string interactInstanceTag = string.Empty;

	// Token: 0x04000D44 RID: 3396
	public List<Interact.AlternateInfoString> alternateInfoStrings = new List<Interact.AlternateInfoString>();

	// Token: 0x04000D45 RID: 3397
	[Space(10f)]
	public GameObject autoMemory;

	// Token: 0x04000D46 RID: 3398
	public bool doNotRememberDocuments;

	// Token: 0x04000D47 RID: 3399
	[Space(10f)]
	public bool pointOfInterest;

	// Token: 0x04000D48 RID: 3400
	public Vector3 pointOfInterestOffset = Vector3.zero;

	// Token: 0x04000D49 RID: 3401
	[Space(10f)]
	public SGScriptAudio backgroundLoopSound = new SGScriptAudio();

	// Token: 0x04000D4A RID: 3402
	[Space(10f)]
	public bool nonBlocking;

	// Token: 0x04000D4B RID: 3403
	public bool colliderPriority;

	// Token: 0x04000D4C RID: 3404
	public bool keepMomentum;

	// Token: 0x04000D4D RID: 3405
	[Space(10f)]
	public Interact.TRIGGER trigger;

	// Token: 0x04000D4E RID: 3406
	[HideInInspector]
	public Vector3 triggerOffset = Vector3.zero;

	// Token: 0x04000D4F RID: 3407
	[HideInInspector]
	public TriggerCondition condition = new TriggerCondition();

	// Token: 0x04000D50 RID: 3408
	[HideInInspector]
	public List<Interact.DIALOG> hDialogs = new List<Interact.DIALOG>();

	// Token: 0x04000D51 RID: 3409
	[HideInInspector]
	public bool developerNotesFoldOut;

	// Token: 0x04000D52 RID: 3410
	[HideInInspector]
	public string developerNotesComments = string.Empty;

	// Token: 0x04000D53 RID: 3411
	private int m_nTotalShowCount;

	// Token: 0x04000D54 RID: 3412
	private float m_fTimeSinceInteractBegin;

	// Token: 0x04000D55 RID: 3413
	private bool m_bWantsHighlight;

	// Token: 0x04000D56 RID: 3414
	private float m_fHighlightValue;

	// Token: 0x04000D57 RID: 3415
	private float m_fHighlightSoundVolume;

	// Token: 0x04000D58 RID: 3416
	private SGDedicatedAudioHandle m_hHighlightSound;

	// Token: 0x04000D59 RID: 3417
	private HighlightModifier m_hHighlightModifier = new HighlightModifier();

	// Token: 0x04000D5A RID: 3418
	private bool m_bDefaultState = true;

	// Token: 0x04000D5B RID: 3419
	private Transform m_hTransform;

	// Token: 0x04000D5C RID: 3420
	private Renderer m_hRenderer;

	// Token: 0x04000D5D RID: 3421
	private List<Collider> m_hColliders = new List<Collider>();

	// Token: 0x04000D5E RID: 3422
	private RoomParent m_hCurrentRoom;

	// Token: 0x04000D5F RID: 3423
	private Door m_hDoorScript;

	// Token: 0x04000D60 RID: 3424
	private PosterPuzzle m_hPosterPuzzle;

	// Token: 0x04000D61 RID: 3425
	private ItemCollector m_hItemCollector;

	// Token: 0x04000D62 RID: 3426
	private LookAroundProp m_hLookAroundProp;

	// Token: 0x04000D63 RID: 3427
	private bool m_bPuzzleViewInteract;

	// Token: 0x04000D64 RID: 3428
	private Interact m_hOverrideUseItemInteract;

	// Token: 0x04000D65 RID: 3429
	private List<Poser> m_hPosersInHierarchy = new List<Poser>();

	// Token: 0x04000D66 RID: 3430
	private List<MoveOnBeat> m_hMoveOnBeatInHierarchy = new List<MoveOnBeat>();

	// Token: 0x04000D67 RID: 3431
	private bool m_bIncludeInSaveGame = true;

	// Token: 0x04000D68 RID: 3432
	public Interact.RequiredItemCallback OnRequiredItemCallback;

	// Token: 0x04000D69 RID: 3433
	public Interact.InteractBeginCallback OnInteractBeginCallback;

	// Token: 0x04000D6A RID: 3434
	public Interact.InteractCompleteCallback OnInteractCompleteCallback;

	// Token: 0x04000D6B RID: 3435
	public Interact.InteractDialogShow OnInteractDialogShowCallback;

	// Token: 0x04000D6C RID: 3436
	public Interact.InteractDialogHide OnInteractDialogHideCallback;

	// Token: 0x04000D6D RID: 3437
	public Interact.InteractOptionSelectionChanged OnInteractOptionSelectionChangedCallback;

	// Token: 0x04000D6E RID: 3438
	public Interact.InteractOptionConfirmed OnInteractOptionConfirmedCallback;

	// Token: 0x04000D6F RID: 3439
	public Interact.InteractOptionCompleted OnInteractOptionCompletedCallback;

	// Token: 0x02000323 RID: 803
	public enum DialogRequestFlags
	{
		// Token: 0x0400259F RID: 9631
		None,
		// Token: 0x040025A0 RID: 9632
		RequestedInventoryWantsReturn,
		// Token: 0x040025A1 RID: 9633
		RequestedMemoryWantsReturn,
		// Token: 0x040025A2 RID: 9634
		RequestedInteractWantsReturn = 4
	}

	// Token: 0x02000324 RID: 804
	public static class SharedEventList
	{
		// Token: 0x06001D7E RID: 7550 RVA: 0x000EC0E3 File Offset: 0x000EA2E3
		public static List<Interact.EVENT> Get()
		{
			if (Interact.SharedEventList.l_bSharedEventListInUse)
			{
				return new List<Interact.EVENT>();
			}
			Interact.SharedEventList.l_bSharedEventListInUse = true;
			return Interact.SharedEventList.l_hSharedTempEventList;
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x000EC0FD File Offset: 0x000EA2FD
		public static void Release(List<Interact.EVENT> hEventList)
		{
			hEventList.Clear();
			if (hEventList == Interact.SharedEventList.l_hSharedTempEventList)
			{
				Interact.SharedEventList.l_bSharedEventListInUse = false;
			}
		}

		// Token: 0x040025A3 RID: 9635
		private static List<Interact.EVENT> l_hSharedTempEventList = new List<Interact.EVENT>(16);

		// Token: 0x040025A4 RID: 9636
		private static bool l_bSharedEventListInUse = false;
	}

	// Token: 0x02000325 RID: 805
	public enum CompleteStatus
	{
		// Token: 0x040025A6 RID: 9638
		None,
		// Token: 0x040025A7 RID: 9639
		EventsOnly,
		// Token: 0x040025A8 RID: 9640
		Teleport,
		// Token: 0x040025A9 RID: 9641
		RoomChange = 4
	}

	// Token: 0x02000326 RID: 806
	[Serializable]
	public class EVENTLIST
	{
		// Token: 0x06001D81 RID: 7553 RVA: 0x000EC128 File Offset: 0x000EA328
		public void AppendEventsOfType(Interact.EVENT.TYPE nType, List<Interact.EVENT> hRet)
		{
			int i = 0;
			int count = this.hEvents.Count;
			while (i < count)
			{
				Interact.EVENT @event = this.hEvents[i];
				if (@event.nType == nType)
				{
					hRet.Add(@event);
				}
				i++;
			}
		}

		// Token: 0x040025AA RID: 9642
		public bool bConsumeList;

		// Token: 0x040025AB RID: 9643
		[NonSerialized]
		public bool bListIsConsumed;

		// Token: 0x040025AC RID: 9644
		public List<Interact.EVENT> hEvents = new List<Interact.EVENT>();
	}

	// Token: 0x02000327 RID: 807
	[Serializable]
	public class EVENT
	{
		// Token: 0x06001D83 RID: 7555 RVA: 0x000EC17D File Offset: 0x000EA37D
		public bool IsHideEvent()
		{
			return (this.nUserData & 256) != 0;
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x000EC18E File Offset: 0x000EA38E
		public void SetHideEvent(bool bValue)
		{
			if (bValue)
			{
				this.nUserData |= 256;
				return;
			}
			this.nUserData &= -257;
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x000EC1B8 File Offset: 0x000EA3B8
		public bool IsPlaybackIn3D()
		{
			return (this.nUserData & 512) != 0;
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x000EC1C9 File Offset: 0x000EA3C9
		public void SetPlaybackIn3D(bool bValue)
		{
			if (bValue)
			{
				this.nUserData |= 512;
				return;
			}
			this.nUserData &= -513;
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x000EC1F3 File Offset: 0x000EA3F3
		public bool IsStopAndRewind()
		{
			return (this.nUserData & 1024) != 0;
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000EC204 File Offset: 0x000EA404
		public void SetStopAndRewind(bool bValue)
		{
			if (bValue)
			{
				this.nUserData |= 1024;
				return;
			}
			this.nUserData &= -1025;
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x000EC22E File Offset: 0x000EA42E
		public bool SkipInventoryIntro()
		{
			return (this.nUserData & 2048) != 0;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x000EC23F File Offset: 0x000EA43F
		public void SetSkipInventoryIntro(bool bValue)
		{
			if (bValue)
			{
				this.nUserData |= 2048;
				return;
			}
			this.nUserData &= -2049;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x000EC269 File Offset: 0x000EA469
		public bool GetReferenceAs<ReferenceType>(out ReferenceType hTypedReference) where ReferenceType : global::UnityEngine.Object
		{
			hTypedReference = this.hReference as ReferenceType;
			return hTypedReference != null;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x000EC292 File Offset: 0x000EA492
		public bool GetReference2As<ReferenceType>(out ReferenceType hTypedReference) where ReferenceType : global::UnityEngine.Object
		{
			hTypedReference = this.hReference2 as ReferenceType;
			return hTypedReference != null;
		}

		// Token: 0x040025AD RID: 9645
		public Interact.EVENT.TYPE nType;

		// Token: 0x040025AE RID: 9646
		public string sFlag = string.Empty;

		// Token: 0x040025AF RID: 9647
		public string sText = string.Empty;

		// Token: 0x040025B0 RID: 9648
		public SGScriptAudio hPlaySound = new SGScriptAudio();

		// Token: 0x040025B1 RID: 9649
		public GameObject hObject;

		// Token: 0x040025B2 RID: 9650
		public global::UnityEngine.Object hReference;

		// Token: 0x040025B3 RID: 9651
		public global::UnityEngine.Object hReference2;

		// Token: 0x040025B4 RID: 9652
		public int nUserData;

		// Token: 0x040025B5 RID: 9653
		public float fValue;

		// Token: 0x040025B6 RID: 9654
		public Vector3 vVector1 = Vector3.zero;

		// Token: 0x040025B7 RID: 9655
		public Vector3 vVector2 = Vector3.zero;

		// Token: 0x0200050E RID: 1294
		public enum TYPE
		{
			// Token: 0x04002F23 RID: 12067
			Undefined,
			// Token: 0x04002F24 RID: 12068
			Notebook,
			// Token: 0x04002F25 RID: 12069
			SaveGame,
			// Token: 0x04002F26 RID: 12070
			FlagAdd,
			// Token: 0x04002F27 RID: 12071
			FlagRemove,
			// Token: 0x04002F28 RID: 12072
			ObjectActivate,
			// Token: 0x04002F29 RID: 12073
			ObjectDeactivate,
			// Token: 0x04002F2A RID: 12074
			TeleportLorelei,
			// Token: 0x04002F2B RID: 12075
			PlaySound,
			// Token: 0x04002F2C RID: 12076
			PuzzleView,
			// Token: 0x04002F2D RID: 12077
			Interact,
			// Token: 0x04002F2E RID: 12078
			React,
			// Token: 0x04002F2F RID: 12079
			Inventory,
			// Token: 0x04002F30 RID: 12080
			GotoDialog,
			// Token: 0x04002F31 RID: 12081
			SpaceTravel,
			// Token: 0x04002F32 RID: 12082
			GameOver,
			// Token: 0x04002F33 RID: 12083
			LoadScene,
			// Token: 0x04002F34 RID: 12084
			SwitchToThirdPerson,
			// Token: 0x04002F35 RID: 12085
			SwitchToFirstPerson,
			// Token: 0x04002F36 RID: 12086
			PersonalHistory,
			// Token: 0x04002F37 RID: 12087
			CutsceneStart,
			// Token: 0x04002F38 RID: 12088
			ItemAdd,
			// Token: 0x04002F39 RID: 12089
			ItemRemove,
			// Token: 0x04002F3A RID: 12090
			Animation,
			// Token: 0x04002F3B RID: 12091
			LoadGame,
			// Token: 0x04002F3C RID: 12092
			CutsceneStop,
			// Token: 0x04002F3D RID: 12093
			ElevatorCall,
			// Token: 0x04002F3E RID: 12094
			Effect,
			// Token: 0x04002F3F RID: 12095
			DollarAdd,
			// Token: 0x04002F40 RID: 12096
			MusicPlay,
			// Token: 0x04002F41 RID: 12097
			MusicStop,
			// Token: 0x04002F42 RID: 12098
			Contemplate,
			// Token: 0x04002F43 RID: 12099
			BlockInput,
			// Token: 0x04002F44 RID: 12100
			CameraShake,
			// Token: 0x04002F45 RID: 12101
			NotebookStrike,
			// Token: 0x04002F46 RID: 12102
			Memory,
			// Token: 0x04002F47 RID: 12103
			LaserEyesFlicker,
			// Token: 0x04002F48 RID: 12104
			TheEnd,
			// Token: 0x04002F49 RID: 12105
			CameraZoneOverride,
			// Token: 0x04002F4A RID: 12106
			DollarRemove,
			// Token: 0x04002F4B RID: 12107
			PhotographicMemories
		}

		// Token: 0x0200050F RID: 1295
		public enum SaveGameSlot
		{
			// Token: 0x04002F4D RID: 12109
			Slot1,
			// Token: 0x04002F4E RID: 12110
			Slot2,
			// Token: 0x04002F4F RID: 12111
			Slot3,
			// Token: 0x04002F50 RID: 12112
			Slot4,
			// Token: 0x04002F51 RID: 12113
			NewGame = 1000
		}
	}

	// Token: 0x02000328 RID: 808
	public enum ALTERNATEMODE
	{
		// Token: 0x040025B9 RID: 9657
		Random,
		// Token: 0x040025BA RID: 9658
		SequenceOnce,
		// Token: 0x040025BB RID: 9659
		SequenceRepeat
	}

	// Token: 0x02000329 RID: 809
	[Serializable]
	public class AUDIOMIXOVERRIDE
	{
		// Token: 0x040025BC RID: 9660
		public bool bUseOverride;

		// Token: 0x040025BD RID: 9661
		public float fMusicVolume;

		// Token: 0x040025BE RID: 9662
		public float fSubTrackVolume;

		// Token: 0x040025BF RID: 9663
		public float fSoundEffectVolume = 1f;

		// Token: 0x040025C0 RID: 9664
		public float fBackgroundLoopVolume = 1f;
	}

	// Token: 0x0200032A RID: 810
	[Serializable]
	public class TEXT
	{
		// Token: 0x040025C1 RID: 9665
		[TextArea]
		public string text = string.Empty;
	}

	// Token: 0x0200032B RID: 811
	[Serializable]
	public class DIALOGTEXT
	{
		// Token: 0x06001D90 RID: 7568 RVA: 0x000EC32C File Offset: 0x000EA52C
		public string GetNextText()
		{
			if (this.nAlternateMode != Interact.ALTERNATEMODE.Random)
			{
				this.nLastTextIndex = Interact.GetNextIndex(this.nAlternateMode, this.nLastTextIndex, this.hAlternateTexts.Count + 1);
			}
			else if (this.hAlternateTexts.Count > 0)
			{
				if (this.hRandomTextOrder.Count != this.hAlternateTexts.Count + 1)
				{
					this.hRandomTextOrder.Clear();
					for (int i = 0; i < this.hAlternateTexts.Count + 1; i++)
					{
						this.hRandomTextOrder.Add(i);
					}
				}
				this.nLastTextIndex = Interact.GetNextRandomIndex(this.nLastTextIndex, this.hRandomTextOrder, ref this.nRandomOrderIndex);
			}
			if (this.nLastTextIndex > 0)
			{
				return this.hAlternateTexts[this.nLastTextIndex - 1];
			}
			return this.sText;
		}

		// Token: 0x040025C2 RID: 9666
		public string sText = string.Empty;

		// Token: 0x040025C3 RID: 9667
		public bool bConsumeText;

		// Token: 0x040025C4 RID: 9668
		[NonSerialized]
		public bool bTextIsConsumed;

		// Token: 0x040025C5 RID: 9669
		[NonSerialized]
		public int nLastTextIndex = -1;

		// Token: 0x040025C6 RID: 9670
		[NonSerialized]
		public int nRandomOrderIndex = -1;

		// Token: 0x040025C7 RID: 9671
		[NonSerialized]
		public List<int> hRandomTextOrder = new List<int>();

		// Token: 0x040025C8 RID: 9672
		public List<string> hAlternateTexts = new List<string>();

		// Token: 0x040025C9 RID: 9673
		public Interact.ALTERNATEMODE nAlternateMode;

		// Token: 0x040025CA RID: 9674
		public SGScriptAudio hBeginSound = new SGScriptAudio();

		// Token: 0x040025CB RID: 9675
		public Interact.AUDIOMIXOVERRIDE hAudioMixOverride = new Interact.AUDIOMIXOVERRIDE();

		// Token: 0x040025CC RID: 9676
		public FogSettings hGameViewFog;

		// Token: 0x040025CD RID: 9677
		public TransitionSettings hGameViewTransition;

		// Token: 0x040025CE RID: 9678
		public bool bUseCustomDuration;

		// Token: 0x040025CF RID: 9679
		public float fCustomDuration = 2f;

		// Token: 0x040025D0 RID: 9680
		public bool bUseOptions;

		// Token: 0x040025D1 RID: 9681
		public float fSelectedOptionCustomFade = -1f;

		// Token: 0x040025D2 RID: 9682
		public List<Interact.DIALOGOPTION> hOptions = new List<Interact.DIALOGOPTION>();

		// Token: 0x040025D3 RID: 9683
		[NonSerialized]
		public int nLastSelectedOption = -1;
	}

	// Token: 0x0200032C RID: 812
	[Serializable]
	public class DIALOGOPTION
	{
		// Token: 0x06001D92 RID: 7570 RVA: 0x000EC480 File Offset: 0x000EA680
		public DIALOGOPTION()
		{
			if (this.hEventLists.Count == 0)
			{
				this.hEventLists.Add(new Interact.EVENTLIST());
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x000EC514 File Offset: 0x000EA714
		public List<Interact.EVENT> GetCurrentEvents(bool bConsumeIfPossible = false)
		{
			List<Interact.EVENT> l_hEmptyEventList = Interact.l_hEmptyEventList;
			int i = 0;
			int count = this.hEventLists.Count;
			while (i < count)
			{
				Interact.EVENTLIST eventlist = this.hEventLists[i];
				if (!eventlist.bListIsConsumed)
				{
					l_hEmptyEventList = eventlist.hEvents;
					if (bConsumeIfPossible && eventlist.bConsumeList)
					{
						eventlist.bListIsConsumed = true;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			return l_hEmptyEventList;
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x000EC570 File Offset: 0x000EA770
		public bool HasRequirements()
		{
			return this.nRequiredDollars > 0 || this.hRequiredFlags.Count > 0 || this.hRequiredRooms.Count > 0 || this.hRequiredInteracts.Count > 0 || this.hBlockingFlags.Count > 0;
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000EC5C0 File Offset: 0x000EA7C0
		public bool IsRequiredFulfilled(InteractHandler hInteractHandler)
		{
			bool flag = true;
			if (this.nRequiredDollars > 0)
			{
				if (hInteractHandler.GetItemDollarCount() < this.nRequiredDollars)
				{
					flag = this.bIsDollarBlockingOption;
				}
				else
				{
					flag = !this.bIsDollarBlockingOption;
				}
			}
			return flag && hInteractHandler.CheckConditions(this.hRequiredFlags, this.hRequiredRooms, this.hRequiredInteracts, this.hBlockingFlags);
		}

		// Token: 0x040025D4 RID: 9684
		public string sText = string.Empty;

		// Token: 0x040025D5 RID: 9685
		public bool bUseImage;

		// Token: 0x040025D6 RID: 9686
		public Texture2D hImage;

		// Token: 0x040025D7 RID: 9687
		public SGSpriteSheet hSpriteSheet;

		// Token: 0x040025D8 RID: 9688
		public Vector2 vImageSize = Vector2.zero;

		// Token: 0x040025D9 RID: 9689
		public int nSpriteIndex;

		// Token: 0x040025DA RID: 9690
		public bool bUseDocumentTitleAsText;

		// Token: 0x040025DB RID: 9691
		public DocumentAsset hTitleDocument;

		// Token: 0x040025DC RID: 9692
		public List<string> hFollowingTexts = new List<string>();

		// Token: 0x040025DD RID: 9693
		public bool bConsumeOption;

		// Token: 0x040025DE RID: 9694
		[NonSerialized]
		public bool bOptionIsConsumed;

		// Token: 0x040025DF RID: 9695
		public List<Interact.EVENT> hEvents = new List<Interact.EVENT>();

		// Token: 0x040025E0 RID: 9696
		public List<Interact.EVENTLIST> hEventLists = new List<Interact.EVENTLIST>();

		// Token: 0x040025E1 RID: 9697
		public int nRequiredDollars;

		// Token: 0x040025E2 RID: 9698
		public bool bIsDollarBlockingOption;

		// Token: 0x040025E3 RID: 9699
		public List<string> hRequiredFlags = new List<string>();

		// Token: 0x040025E4 RID: 9700
		public List<RoomParent> hRequiredRooms = new List<RoomParent>();

		// Token: 0x040025E5 RID: 9701
		public List<Interact> hRequiredInteracts = new List<Interact>();

		// Token: 0x040025E6 RID: 9702
		public List<string> hBlockingFlags = new List<string>();
	}

	// Token: 0x0200032D RID: 813
	[Serializable]
	public class DIALOGSUBTITLE
	{
		// Token: 0x06001D96 RID: 7574 RVA: 0x000EC61C File Offset: 0x000EA81C
		public string GetNextText()
		{
			if (this.nAlternateMode != Interact.ALTERNATEMODE.Random)
			{
				this.nLastTextIndex = Interact.GetNextIndex(this.nAlternateMode, this.nLastTextIndex, this.hAlternateTexts.Count + 1);
			}
			else if (this.hAlternateTexts.Count > 0)
			{
				if (this.hRandomTextOrder.Count != this.hAlternateTexts.Count + 1)
				{
					this.hRandomTextOrder.Clear();
					for (int i = 0; i < this.hAlternateTexts.Count + 1; i++)
					{
						this.hRandomTextOrder.Add(i);
					}
				}
				this.nLastTextIndex = Interact.GetNextRandomIndex(this.nLastTextIndex, this.hRandomTextOrder, ref this.nRandomOrderIndex);
			}
			if (this.nLastTextIndex > 0)
			{
				return this.hAlternateTexts[this.nLastTextIndex - 1];
			}
			return this.sText;
		}

		// Token: 0x040025E7 RID: 9703
		public string sText = string.Empty;

		// Token: 0x040025E8 RID: 9704
		public bool bConsumeText;

		// Token: 0x040025E9 RID: 9705
		[NonSerialized]
		public bool bTextIsConsumed;

		// Token: 0x040025EA RID: 9706
		[NonSerialized]
		public int nLastTextIndex = -1;

		// Token: 0x040025EB RID: 9707
		[NonSerialized]
		public int nRandomOrderIndex = -1;

		// Token: 0x040025EC RID: 9708
		[NonSerialized]
		public List<int> hRandomTextOrder = new List<int>();

		// Token: 0x040025ED RID: 9709
		public List<string> hAlternateTexts = new List<string>();

		// Token: 0x040025EE RID: 9710
		public Interact.ALTERNATEMODE nAlternateMode;

		// Token: 0x040025EF RID: 9711
		public SGScriptAudio hBeginSound = new SGScriptAudio();

		// Token: 0x040025F0 RID: 9712
		public Interact.AUDIOMIXOVERRIDE hAudioMixOverride = new Interact.AUDIOMIXOVERRIDE();

		// Token: 0x040025F1 RID: 9713
		public bool bUseDuration;

		// Token: 0x040025F2 RID: 9714
		public float fDuration = 2f;

		// Token: 0x040025F3 RID: 9715
		public Interact.DIALOGSUBTITLE.TARGET nLookAtTarget = Interact.DIALOGSUBTITLE.TARGET.Renzo;

		// Token: 0x040025F4 RID: 9716
		public Transform hLookAtTransform;

		// Token: 0x040025F5 RID: 9717
		public Transform hPointOfInterest;

		// Token: 0x040025F6 RID: 9718
		public float fPointOfInterestScaler;

		// Token: 0x040025F7 RID: 9719
		public Interact.SUBTITLECAMERA hLookAtCamera = new Interact.SUBTITLECAMERA();

		// Token: 0x040025F8 RID: 9720
		public SubtitlePreset hCameraPreset;

		// Token: 0x040025F9 RID: 9721
		[NonSerialized]
		public float fEditorIntroCameraPreview = 1f;

		// Token: 0x040025FA RID: 9722
		public bool bUseIntroCamera;

		// Token: 0x040025FB RID: 9723
		public float fIntroCameraDelay;

		// Token: 0x040025FC RID: 9724
		public float fIntroCameraDuration = 1f;

		// Token: 0x040025FD RID: 9725
		public Interact.SUBTITLECAMERA hIntroCamera = new Interact.SUBTITLECAMERA();

		// Token: 0x040025FE RID: 9726
		[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
		public AnimationCurve hIntroCameraLerpCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x040025FF RID: 9727
		public List<Poser.EVENT> hPoserEvents = new List<Poser.EVENT>();

		// Token: 0x04002600 RID: 9728
		public FogSettings hGameViewFog;

		// Token: 0x04002601 RID: 9729
		public TransitionSettings hGameViewTransition;

		// Token: 0x04002602 RID: 9730
		public bool bUseDirectionalLightOverride;

		// Token: 0x04002603 RID: 9731
		public Vector3 vDirectionalLightOverrideRotation = new Vector3(45f, 45f, 45f);

		// Token: 0x04002604 RID: 9732
		public bool bUseAlternateLightOverride;

		// Token: 0x04002605 RID: 9733
		public Vector3 vAlternateLightOverrideRotation = new Vector3(-25f, 235f, 0f);

		// Token: 0x02000510 RID: 1296
		public enum TARGET
		{
			// Token: 0x04002F53 RID: 12115
			Lorelei,
			// Token: 0x04002F54 RID: 12116
			Renzo,
			// Token: 0x04002F55 RID: 12117
			Renate,
			// Token: 0x04002F56 RID: 12118
			Lorenzo,
			// Token: 0x04002F57 RID: 12119
			Custom,
			// Token: 0x04002F58 RID: 12120
			Rudi,
			// Token: 0x04002F59 RID: 12121
			LoreleiOld,
			// Token: 0x04002F5A RID: 12122
			OwlGirl
		}
	}

	// Token: 0x0200032E RID: 814
	[Serializable]
	public class SUBTITLECAMERA
	{
		// Token: 0x06001D98 RID: 7576 RVA: 0x000EC804 File Offset: 0x000EAA04
		public void CopyFromPreset(SubtitlePreset hPreset)
		{
			this.fFieldOfView = hPreset.fieldOfView;
			this.vPositionOffset = hPreset.positionOffset;
			this.vRotationOffset = hPreset.rotationOffset;
			this.vRelativeTargetOffset = hPreset.relativeTargetOffset;
			this.nGripMode = hPreset.gripMode;
			this.fGripScaling = hPreset.gripScaling;
			this.fGripTimeScaling = hPreset.gripTimeScaling;
			this.bSnapRelativeInteract = hPreset.snapRelativeInteract;
			this.fSnapPositionOffsetX = hPreset.snapPositionOffsetX;
			this.fSnapPositionOffsetZ = hPreset.snapPositionOffsetZ;
			this.fSnapRotationOffset = hPreset.snapRotationOffset;
		}

		// Token: 0x04002606 RID: 9734
		public float fFieldOfView = 60f;

		// Token: 0x04002607 RID: 9735
		public Vector3 vPositionOffset = new Vector3(0f, 0f, 1f);

		// Token: 0x04002608 RID: 9736
		public Vector3 vRotationOffset = Vector3.zero;

		// Token: 0x04002609 RID: 9737
		public Vector3 vRelativeTargetOffset = Vector3.zero;

		// Token: 0x0400260A RID: 9738
		public CameraGripMode nGripMode;

		// Token: 0x0400260B RID: 9739
		public float fGripScaling = 1f;

		// Token: 0x0400260C RID: 9740
		public float fGripTimeScaling = 1f;

		// Token: 0x0400260D RID: 9741
		public bool bSnapRelativeInteract;

		// Token: 0x0400260E RID: 9742
		public float fSnapPositionOffsetX;

		// Token: 0x0400260F RID: 9743
		public float fSnapPositionOffsetZ;

		// Token: 0x04002610 RID: 9744
		public float fSnapRotationOffset;
	}

	// Token: 0x0200032F RID: 815
	[Serializable]
	public class DIALOGCUTSCENE
	{
		// Token: 0x06001D9A RID: 7578 RVA: 0x000EC8FC File Offset: 0x000EAAFC
		public CutsceneAsset GetCutsceneByIndex(int nIndex)
		{
			if (nIndex > 0 && nIndex <= this.hAlternateCutscenes.Count)
			{
				return this.hAlternateCutscenes[nIndex - 1];
			}
			return this.hAsset;
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000EC928 File Offset: 0x000EAB28
		public CutsceneAsset GetNextCutscene()
		{
			if (this.nAlternateMode != Interact.ALTERNATEMODE.Random)
			{
				this.nLastCutsceneIndex = Interact.GetNextIndex(this.nAlternateMode, this.nLastCutsceneIndex, this.hAlternateCutscenes.Count + 1);
			}
			else if (this.hAlternateCutscenes.Count > 0)
			{
				if (this.hRandomCutsceneOrder.Count != this.hAlternateCutscenes.Count + 1)
				{
					this.hRandomCutsceneOrder.Clear();
					for (int i = 0; i < this.hAlternateCutscenes.Count + 1; i++)
					{
						this.hRandomCutsceneOrder.Add(i);
					}
				}
				this.nLastCutsceneIndex = Interact.GetNextRandomIndex(this.nLastCutsceneIndex, this.hRandomCutsceneOrder, ref this.nRandomOrderIndex);
			}
			if (this.nLastCutsceneIndex > 0)
			{
				return this.hAlternateCutscenes[this.nLastCutsceneIndex - 1];
			}
			return this.hAsset;
		}

		// Token: 0x04002611 RID: 9745
		public CutsceneAsset hAsset;

		// Token: 0x04002612 RID: 9746
		[NonSerialized]
		public int nLastCutsceneIndex = -1;

		// Token: 0x04002613 RID: 9747
		[NonSerialized]
		public int nRandomOrderIndex = -1;

		// Token: 0x04002614 RID: 9748
		[NonSerialized]
		public List<int> hRandomCutsceneOrder = new List<int>();

		// Token: 0x04002615 RID: 9749
		public Interact.ALTERNATEMODE nAlternateMode;

		// Token: 0x04002616 RID: 9750
		public List<CutsceneAsset> hAlternateCutscenes = new List<CutsceneAsset>();

		// Token: 0x04002617 RID: 9751
		public Transform hParentTransform;

		// Token: 0x04002618 RID: 9752
		public Vector3 vPosition = Vector3.zero;

		// Token: 0x04002619 RID: 9753
		public Vector3 vRotation = Vector3.zero;

		// Token: 0x0400261A RID: 9754
		public int nCameraVariationID;

		// Token: 0x0400261B RID: 9755
		public int nStartFrame = -1;

		// Token: 0x0400261C RID: 9756
		public SGScriptAudio hBeginSound = new SGScriptAudio();
	}

	// Token: 0x02000330 RID: 816
	[Serializable]
	public class DIALOGDOCUMENT
	{
		// Token: 0x0400261D RID: 9757
		public DocumentAsset hDocumentAsset;

		// Token: 0x0400261E RID: 9758
		public FogSettings hRenderSettings;

		// Token: 0x0400261F RID: 9759
		public TransitionSettings hGameViewTransition;

		// Token: 0x04002620 RID: 9760
		public bool bForceNoScroll;

		// Token: 0x04002621 RID: 9761
		public bool bUseCustomDuration;

		// Token: 0x04002622 RID: 9762
		public float fCustomDuration = 2f;
	}

	// Token: 0x02000331 RID: 817
	[Serializable]
	public class DIALOGMINIGAME
	{
		// Token: 0x04002623 RID: 9763
		public MiniGame hInterface;
	}

	// Token: 0x02000332 RID: 818
	[Serializable]
	public class DIALOGADVENTUREGAME
	{
		// Token: 0x04002624 RID: 9764
		public AdventureGameScenario hScenario;
	}

	// Token: 0x02000333 RID: 819
	[Serializable]
	public class DIALOGMAP
	{
		// Token: 0x04002625 RID: 9765
		public FuzzyMap hMap;
	}

	// Token: 0x02000334 RID: 820
	[Serializable]
	public class DIALOG
	{
		// Token: 0x06001DA1 RID: 7585 RVA: 0x000ECA88 File Offset: 0x000EAC88
		public DIALOG()
		{
			if (this.hEventLists.Count == 0)
			{
				this.hEventLists.Add(new Interact.EVENTLIST());
			}
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x000ECBA4 File Offset: 0x000EADA4
		public List<Interact.EVENT> GetCurrentEvents(bool bConsumeIfPossible = false)
		{
			List<Interact.EVENT> list = Interact.l_hEmptyEventList;
			int i = 0;
			int count = this.hEventLists.Count;
			while (i < count)
			{
				Interact.EVENTLIST eventlist = this.hEventLists[i];
				if (!eventlist.bListIsConsumed)
				{
					list = eventlist.hEvents;
					if (bConsumeIfPossible && eventlist.bConsumeList)
					{
						eventlist.bListIsConsumed = true;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			return list;
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x000ECC00 File Offset: 0x000EAE00
		public bool HasRequirements()
		{
			return this.hRequiredItem != null || this.hRequiredFlags.Count > 0 || this.hRequiredRooms.Count > 0 || this.hRequiredInteracts.Count > 0 || this.hBlockingFlags.Count > 0;
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x000ECC55 File Offset: 0x000EAE55
		public bool IsRequiredFulfilled(InteractHandler hInteractHandler)
		{
			return (!hInteractHandler.IsDollarItem(this.hRequiredItem) || hInteractHandler.GetItemDollarCount() >= this.nRequiredItemAmount) && hInteractHandler.CheckConditions(this.hRequiredFlags, this.hRequiredRooms, this.hRequiredInteracts, this.hBlockingFlags);
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x000ECC94 File Offset: 0x000EAE94
		public List<CutsceneAsset> GetCutsceneAssets()
		{
			List<CutsceneAsset> list = new List<CutsceneAsset>();
			if (this.hCutscene != null)
			{
				list.Add(this.hCutscene.hAsset);
				list.AddRange(this.hCutscene.hAlternateCutscenes);
			}
			List<Interact.EVENT> list2 = Interact.SharedEventList.Get();
			this.GetEventsOfType(Interact.EVENT.TYPE.CutsceneStart, list2, true);
			int i = 0;
			int count = list2.Count;
			while (i < count)
			{
				CutsceneAsset cutsceneAsset;
				if (list2[i].GetReferenceAs<CutsceneAsset>(out cutsceneAsset))
				{
					list.Add(cutsceneAsset);
				}
				i++;
			}
			this.GetEventsOfType(Interact.EVENT.TYPE.Contemplate, list2, true);
			int j = 0;
			int count2 = list2.Count;
			while (j < count2)
			{
				CutsceneAsset cutsceneAsset2;
				if (list2[j].GetReferenceAs<CutsceneAsset>(out cutsceneAsset2))
				{
					list.Add(cutsceneAsset2);
				}
				j++;
			}
			Interact.SharedEventList.Release(list2);
			return list;
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x000ECD50 File Offset: 0x000EAF50
		public List<DocumentAsset> GetDocumentAssets()
		{
			List<DocumentAsset> list = new List<DocumentAsset>();
			for (int i = 0; i < this.hDocuments.Count; i++)
			{
				if (this.hDocuments[i].hDocumentAsset != null)
				{
					list.Add(this.hDocuments[i].hDocumentAsset);
				}
			}
			return list;
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x000ECDAC File Offset: 0x000EAFAC
		public Interact.EVENT GetFirstEventOfType(Interact.EVENT.TYPE nType, bool bIncludeOptions = false)
		{
			List<Interact.EVENT> list = new List<Interact.EVENT>();
			this.GetEventsOfType(nType, list, bIncludeOptions);
			if (list.Count <= 0)
			{
				return null;
			}
			return list[0];
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x000ECDDC File Offset: 0x000EAFDC
		public List<Interact.EVENT> GetEventsOfType(Interact.EVENT.TYPE nType, bool bIncludeOptions = false)
		{
			List<Interact.EVENT> list = new List<Interact.EVENT>();
			this.GetEventsOfType(nType, list, bIncludeOptions);
			return list;
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x000ECDFC File Offset: 0x000EAFFC
		public void GetEventsOfType(Interact.EVENT.TYPE nType, List<Interact.EVENT> hRet, bool bIncludeOptions = false)
		{
			hRet.Clear();
			int i = 0;
			int count = this.hEventLists.Count;
			while (i < count)
			{
				this.hEventLists[i].AppendEventsOfType(nType, hRet);
				i++;
			}
			if (bIncludeOptions)
			{
				foreach (Interact.DIALOGTEXT dialogtext in this.hTexts)
				{
					foreach (Interact.DIALOGOPTION dialogoption in dialogtext.hOptions)
					{
						int j = 0;
						int count2 = dialogoption.hEventLists.Count;
						while (j < count2)
						{
							dialogoption.hEventLists[j].AppendEventsOfType(nType, hRet);
							j++;
						}
					}
				}
			}
		}

		// Token: 0x04002626 RID: 9766
		public string sDesc = string.Empty;

		// Token: 0x04002627 RID: 9767
		public bool bConsumeDialog;

		// Token: 0x04002628 RID: 9768
		[NonSerialized]
		public bool bDialogIsConsumed;

		// Token: 0x04002629 RID: 9769
		public FogSettings gameViewFog;

		// Token: 0x0400262A RID: 9770
		public MaterialProperties gameViewImage;

		// Token: 0x0400262B RID: 9771
		public TransitionSettings gameViewShowTransition;

		// Token: 0x0400262C RID: 9772
		public TransitionSettings gameViewHideTransition;

		// Token: 0x0400262D RID: 9773
		public TextPreset textPreset;

		// Token: 0x0400262E RID: 9774
		public SGScriptAudio hBeginSound = new SGScriptAudio();

		// Token: 0x0400262F RID: 9775
		public SGScriptAudio hPrevPageSound = new SGScriptAudio();

		// Token: 0x04002630 RID: 9776
		public SGScriptAudio hNextPageSound = new SGScriptAudio();

		// Token: 0x04002631 RID: 9777
		public float fMusicVolume;

		// Token: 0x04002632 RID: 9778
		public float fSubTrackVolume;

		// Token: 0x04002633 RID: 9779
		public float fSoundEffectVolume = 1f;

		// Token: 0x04002634 RID: 9780
		public float fBackgroundLoopVolume = 1f;

		// Token: 0x04002635 RID: 9781
		public SGScriptAudio hBackgroundLoopOverride = new SGScriptAudio();

		// Token: 0x04002636 RID: 9782
		public Cutscene.Character hiddenCharacters;

		// Token: 0x04002637 RID: 9783
		public List<CharacterVisualMode.Mode> visualmodeCharacters = new List<CharacterVisualMode.Mode>(7)
		{
			CharacterVisualMode.Mode.DoNotOverride,
			CharacterVisualMode.Mode.DoNotOverride,
			CharacterVisualMode.Mode.DoNotOverride,
			CharacterVisualMode.Mode.DoNotOverride,
			CharacterVisualMode.Mode.DoNotOverride,
			CharacterVisualMode.Mode.DoNotOverride,
			CharacterVisualMode.Mode.DoNotOverride
		};

		// Token: 0x04002638 RID: 9784
		public Interact.DIALOG.TEXTMODE nTextMode;

		// Token: 0x04002639 RID: 9785
		public Interact.DIALOG.TEXTSANDOPTIONSMODE nTextAndOptionsMode;

		// Token: 0x0400263A RID: 9786
		public Interact.DIALOG.TEXTANDOPTIONSPRINTMODE nPrintMode;

		// Token: 0x0400263B RID: 9787
		public Interact.DIALOG.QUIZINPUTMODE nQuizInputMode;

		// Token: 0x0400263C RID: 9788
		public List<Interact.DIALOGTEXT> hTexts = new List<Interact.DIALOGTEXT>();

		// Token: 0x0400263D RID: 9789
		public List<Interact.DIALOGSUBTITLE> hSubtitles = new List<Interact.DIALOGSUBTITLE>();

		// Token: 0x0400263E RID: 9790
		public List<Interact.DIALOGDOCUMENT> hDocuments = new List<Interact.DIALOGDOCUMENT>();

		// Token: 0x0400263F RID: 9791
		public Interact.DIALOGCUTSCENE hCutscene;

		// Token: 0x04002640 RID: 9792
		public Interact.DIALOGMINIGAME hMiniGame;

		// Token: 0x04002641 RID: 9793
		public Interact.DIALOGADVENTUREGAME hAdventureGame;

		// Token: 0x04002642 RID: 9794
		public Interact.DIALOGMAP hMap;

		// Token: 0x04002643 RID: 9795
		public List<Interact.EVENTLIST> hEventLists = new List<Interact.EVENTLIST>();

		// Token: 0x04002644 RID: 9796
		public InventoryItem hRequiredItem;

		// Token: 0x04002645 RID: 9797
		public int nRequiredItemAmount = 1;

		// Token: 0x04002646 RID: 9798
		public List<string> hRequiredFlags = new List<string>();

		// Token: 0x04002647 RID: 9799
		public List<RoomParent> hRequiredRooms = new List<RoomParent>();

		// Token: 0x04002648 RID: 9800
		public List<Interact> hRequiredInteracts = new List<Interact>();

		// Token: 0x04002649 RID: 9801
		public List<string> hBlockingFlags = new List<string>();

		// Token: 0x0400264A RID: 9802
		[NonSerialized]
		public Interact.DialogRequestFlags m_nRuntimeRequestFlags;

		// Token: 0x02000511 RID: 1297
		public enum TEXTMODE
		{
			// Token: 0x04002F5C RID: 12124
			TextsAndOptions,
			// Token: 0x04002F5D RID: 12125
			Subtitles,
			// Token: 0x04002F5E RID: 12126
			Cutscene,
			// Token: 0x04002F5F RID: 12127
			Inventory,
			// Token: 0x04002F60 RID: 12128
			Document,
			// Token: 0x04002F61 RID: 12129
			Notebook,
			// Token: 0x04002F62 RID: 12130
			Computer,
			// Token: 0x04002F63 RID: 12131
			MiniGame,
			// Token: 0x04002F64 RID: 12132
			WordInput,
			// Token: 0x04002F65 RID: 12133
			QuizInput,
			// Token: 0x04002F66 RID: 12134
			PersonalHistory,
			// Token: 0x04002F67 RID: 12135
			PhotographicMemory,
			// Token: 0x04002F68 RID: 12136
			AdventureGame,
			// Token: 0x04002F69 RID: 12137
			Map,
			// Token: 0x04002F6A RID: 12138
			Contemplate = 1000
		}

		// Token: 0x02000512 RID: 1298
		public enum TEXTSANDOPTIONSMODE
		{
			// Token: 0x04002F6C RID: 12140
			None,
			// Token: 0x04002F6D RID: 12141
			ObservationQuestion,
			// Token: 0x04002F6E RID: 12142
			ObservationQuestionPreview
		}

		// Token: 0x02000513 RID: 1299
		public enum TEXTANDOPTIONSPRINTMODE
		{
			// Token: 0x04002F70 RID: 12144
			Instant,
			// Token: 0x04002F71 RID: 12145
			PrintCharacterByCharacter,
			// Token: 0x04002F72 RID: 12146
			PrintLineByLine
		}

		// Token: 0x02000514 RID: 1300
		public enum QUIZINPUTMODE
		{
			// Token: 0x04002F74 RID: 12148
			Numbers,
			// Token: 0x04002F75 RID: 12149
			Greek
		}
	}

	// Token: 0x02000335 RID: 821
	[Serializable]
	public class AlternateInfoString
	{
		// Token: 0x0400264B RID: 9803
		public string infoString;

		// Token: 0x0400264C RID: 9804
		public TriggerCondition condition = new TriggerCondition();
	}

	// Token: 0x02000336 RID: 822
	public enum TRIGGER
	{
		// Token: 0x0400264E RID: 9806
		Default,
		// Token: 0x0400264F RID: 9807
		CharacterController,
		// Token: 0x04002650 RID: 9808
		FacingForward,
		// Token: 0x04002651 RID: 9809
		Condition,
		// Token: 0x04002652 RID: 9810
		Laser,
		// Token: 0x04002653 RID: 9811
		EnterRoom,
		// Token: 0x04002654 RID: 9812
		Pelvis
	}

	// Token: 0x02000337 RID: 823
	// (Invoke) Token: 0x06001DAC RID: 7596
	public delegate void RequiredItemCallback(InventoryItem hItem);

	// Token: 0x02000338 RID: 824
	// (Invoke) Token: 0x06001DB0 RID: 7600
	public delegate void InteractBeginCallback(Interact hInteract);

	// Token: 0x02000339 RID: 825
	// (Invoke) Token: 0x06001DB4 RID: 7604
	public delegate void InteractCompleteCallback(Interact hInteract);

	// Token: 0x0200033A RID: 826
	// (Invoke) Token: 0x06001DB8 RID: 7608
	public delegate void InteractDialogShow(Interact hInteract, Interact.DIALOG hActiveDialog);

	// Token: 0x0200033B RID: 827
	// (Invoke) Token: 0x06001DBC RID: 7612
	public delegate void InteractDialogHide(Interact hInteract, Interact.DIALOG hActiveDialog);

	// Token: 0x0200033C RID: 828
	// (Invoke) Token: 0x06001DC0 RID: 7616
	public delegate void InteractOptionSelectionChanged(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption);

	// Token: 0x0200033D RID: 829
	// (Invoke) Token: 0x06001DC4 RID: 7620
	public delegate void InteractOptionConfirmed(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption, int nTotalOptions, float fFadeDuration);

	// Token: 0x0200033E RID: 830
	// (Invoke) Token: 0x06001DC8 RID: 7624
	public delegate void InteractOptionCompleted(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption, int nTotalOptions);

	// Token: 0x0200033F RID: 831
	public class INTERACTSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001DCB RID: 7627 RVA: 0x000ECF04 File Offset: 0x000EB104
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nTotalShowCount = hBinaryReader.ReadInt32();
			this.bConditionTriggered = hBinaryReader.ReadBoolean();
			int num = hBinaryReader.ReadInt32();
			this.hConditionRemainingBlockingFlags.Clear();
			this.hConditionRemainingBlockingFlags.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				this.hConditionRemainingBlockingFlags.Add(hBinaryReader.ReadString());
			}
			int num2 = hBinaryReader.ReadInt32();
			this.hDialogStates.Clear();
			this.hDialogStates.Capacity = num2;
			for (int j = 0; j < num2; j++)
			{
				Interact.INTERACTSTATE.DIALOGSTATE dialogstate = new Interact.INTERACTSTATE.DIALOGSTATE();
				dialogstate.bIsConsumed = hBinaryReader.ReadBoolean();
				int num3 = hBinaryReader.ReadInt32();
				dialogstate.hEventListConsumed.Clear();
				dialogstate.hEventListConsumed.Capacity = num3;
				for (int k = 0; k < num3; k++)
				{
					bool flag = hBinaryReader.ReadBoolean();
					dialogstate.hEventListConsumed.Add(flag);
				}
				int num4 = hBinaryReader.ReadInt32();
				dialogstate.hTextStates.Clear();
				dialogstate.hTextStates.Capacity = num4;
				for (int l = 0; l < num4; l++)
				{
					Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE textstate = new Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE();
					textstate.bIsConsumed = hBinaryReader.ReadBoolean();
					textstate.nLastTextIndex = hBinaryReader.ReadInt32();
					int num5 = hBinaryReader.ReadInt32();
					textstate.hOptionStates.Clear();
					textstate.hOptionStates.Capacity = num5;
					for (int m = 0; m < num5; m++)
					{
						Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE optionstate = new Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE();
						optionstate.bIsConsumed = hBinaryReader.ReadBoolean();
						int num6 = hBinaryReader.ReadInt32();
						optionstate.hEventListConsumed.Clear();
						optionstate.hEventListConsumed.Capacity = num6;
						for (int n = 0; n < num6; n++)
						{
							bool flag2 = hBinaryReader.ReadBoolean();
							optionstate.hEventListConsumed.Add(flag2);
						}
						textstate.hOptionStates.Add(optionstate);
					}
					dialogstate.hTextStates.Add(textstate);
				}
				int num7 = hBinaryReader.ReadInt32();
				dialogstate.hSubtitleStates.Clear();
				dialogstate.hSubtitleStates.Capacity = num7;
				for (int num8 = 0; num8 < num7; num8++)
				{
					Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE subtitlestate = new Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE();
					subtitlestate.bIsConsumed = hBinaryReader.ReadBoolean();
					subtitlestate.nLastTextIndex = hBinaryReader.ReadInt32();
					dialogstate.hSubtitleStates.Add(subtitlestate);
				}
				int num9 = hBinaryReader.ReadInt32();
				dialogstate.hCutsceneStates.Clear();
				dialogstate.hCutsceneStates.Capacity = num9;
				for (int num10 = 0; num10 < num9; num10++)
				{
					Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE cutscenestate = new Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE();
					cutscenestate.nLastCutsceneIndex = hBinaryReader.ReadInt32();
					dialogstate.hCutsceneStates.Add(cutscenestate);
				}
				this.hDialogStates.Add(dialogstate);
			}
			if (hBinaryReader.ReadBoolean())
			{
				this.m_hItemCollectorData = new ItemCollector.ItemCollectorLoadSaveData();
				this.m_hItemCollectorData.Serialize(hBinaryReader);
			}
			if (hBinaryReader.ReadBoolean())
			{
				this.m_hLookAroundPropData = new LookAroundProp.LOOKAROUNDSAVESTATE();
				this.m_hLookAroundPropData.Serialize(hBinaryReader);
			}
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000ED1FC File Offset: 0x000EB3FC
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nTotalShowCount);
			hBinaryWriter.Write(this.bConditionTriggered);
			int count = this.hConditionRemainingBlockingFlags.Count;
			hBinaryWriter.Write(count);
			for (int i = 0; i < count; i++)
			{
				hBinaryWriter.Write(this.hConditionRemainingBlockingFlags[i]);
			}
			int count2 = this.hDialogStates.Count;
			hBinaryWriter.Write(count2);
			for (int j = 0; j < count2; j++)
			{
				Interact.INTERACTSTATE.DIALOGSTATE dialogstate = this.hDialogStates[j];
				hBinaryWriter.Write(dialogstate.bIsConsumed);
				int count3 = dialogstate.hEventListConsumed.Count;
				hBinaryWriter.Write(count3);
				for (int k = 0; k < count3; k++)
				{
					hBinaryWriter.Write(dialogstate.hEventListConsumed[k]);
				}
				int count4 = dialogstate.hTextStates.Count;
				hBinaryWriter.Write(count4);
				for (int l = 0; l < count4; l++)
				{
					Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE textstate = dialogstate.hTextStates[l];
					hBinaryWriter.Write(textstate.bIsConsumed);
					hBinaryWriter.Write(textstate.nLastTextIndex);
					int count5 = textstate.hOptionStates.Count;
					hBinaryWriter.Write(count5);
					for (int m = 0; m < count5; m++)
					{
						Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE optionstate = textstate.hOptionStates[m];
						hBinaryWriter.Write(optionstate.bIsConsumed);
						int count6 = optionstate.hEventListConsumed.Count;
						hBinaryWriter.Write(count6);
						for (int n = 0; n < count6; n++)
						{
							hBinaryWriter.Write(optionstate.hEventListConsumed[n]);
						}
					}
				}
				int count7 = dialogstate.hSubtitleStates.Count;
				hBinaryWriter.Write(count7);
				for (int num = 0; num < count7; num++)
				{
					Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE subtitlestate = dialogstate.hSubtitleStates[num];
					hBinaryWriter.Write(subtitlestate.bIsConsumed);
					hBinaryWriter.Write(subtitlestate.nLastTextIndex);
				}
				int count8 = dialogstate.hCutsceneStates.Count;
				hBinaryWriter.Write(count8);
				for (int num2 = 0; num2 < count8; num2++)
				{
					Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE cutscenestate = dialogstate.hCutsceneStates[num2];
					hBinaryWriter.Write(cutscenestate.nLastCutsceneIndex);
				}
			}
			if (this.m_hItemCollectorData != null)
			{
				hBinaryWriter.Write(true);
				this.m_hItemCollectorData.Serialize(hBinaryWriter);
			}
			else
			{
				hBinaryWriter.Write(false);
			}
			if (this.m_hLookAroundPropData != null)
			{
				hBinaryWriter.Write(true);
				this.m_hLookAroundPropData.Serialize(hBinaryWriter);
				return;
			}
			hBinaryWriter.Write(false);
		}

		// Token: 0x04002655 RID: 9813
		public int nTotalShowCount;

		// Token: 0x04002656 RID: 9814
		public bool bConditionTriggered;

		// Token: 0x04002657 RID: 9815
		public List<string> hConditionRemainingBlockingFlags = new List<string>();

		// Token: 0x04002658 RID: 9816
		public List<Interact.INTERACTSTATE.DIALOGSTATE> hDialogStates = new List<Interact.INTERACTSTATE.DIALOGSTATE>();

		// Token: 0x04002659 RID: 9817
		public ItemCollector.ItemCollectorLoadSaveData m_hItemCollectorData;

		// Token: 0x0400265A RID: 9818
		public LookAroundProp.LOOKAROUNDSAVESTATE m_hLookAroundPropData;

		// Token: 0x02000515 RID: 1301
		public class DIALOGSTATE
		{
			// Token: 0x04002F76 RID: 12150
			public bool bIsConsumed;

			// Token: 0x04002F77 RID: 12151
			public List<bool> hEventListConsumed = new List<bool>();

			// Token: 0x04002F78 RID: 12152
			public List<Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE> hTextStates = new List<Interact.INTERACTSTATE.DIALOGSTATE.TEXTSTATE>();

			// Token: 0x04002F79 RID: 12153
			public List<Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE> hSubtitleStates = new List<Interact.INTERACTSTATE.DIALOGSTATE.SUBTITLESTATE>();

			// Token: 0x04002F7A RID: 12154
			public List<Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE> hCutsceneStates = new List<Interact.INTERACTSTATE.DIALOGSTATE.CUTSCENESTATE>();

			// Token: 0x02000540 RID: 1344
			public class TEXTSTATE
			{
				// Token: 0x04003049 RID: 12361
				public bool bIsConsumed;

				// Token: 0x0400304A RID: 12362
				public int nLastTextIndex = -1;

				// Token: 0x0400304B RID: 12363
				public List<Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE> hOptionStates = new List<Interact.INTERACTSTATE.DIALOGSTATE.OPTIONSTATE>();
			}

			// Token: 0x02000541 RID: 1345
			public class SUBTITLESTATE
			{
				// Token: 0x0400304C RID: 12364
				public bool bIsConsumed;

				// Token: 0x0400304D RID: 12365
				public int nLastTextIndex = -1;
			}

			// Token: 0x02000542 RID: 1346
			public class OPTIONSTATE
			{
				// Token: 0x0400304E RID: 12366
				public bool bIsConsumed;

				// Token: 0x0400304F RID: 12367
				public List<bool> hEventListConsumed = new List<bool>();
			}

			// Token: 0x02000543 RID: 1347
			public class CUTSCENESTATE
			{
				// Token: 0x04003050 RID: 12368
				public int nLastCutsceneIndex = -1;
			}
		}
	}

	// Token: 0x02000340 RID: 832
	public static class Helpers
	{
		// Token: 0x06001DCE RID: 7630 RVA: 0x000ED4A0 File Offset: 0x000EB6A0
		public static bool IsContemplateInteract(Interact hInteract)
		{
			int i = 0;
			int count = hInteract.hDialogs.Count;
			while (i < count)
			{
				if (hInteract.hDialogs[i].nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
				{
					return true;
				}
				i++;
			}
			return false;
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x000ED4E0 File Offset: 0x000EB6E0
		public static int GetContemplateItemDialog(Interact hInteract, InventoryItem hItem)
		{
			int num = -1;
			if (!Interact.Helpers.IsContemplateInteract(hInteract))
			{
				return num;
			}
			int i = 0;
			int count = hInteract.hDialogs.Count;
			while (i < count)
			{
				Interact.DIALOG dialog = hInteract.hDialogs[i];
				if (hItem != null && dialog.hRequiredItem == hItem)
				{
					num = i;
					break;
				}
				i++;
			}
			return num;
		}
	}
}
