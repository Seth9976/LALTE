using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000B4 RID: 180
public class InteractHandler
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600080E RID: 2062 RVA: 0x00030E3A File Offset: 0x0002F03A
	public static InteractHandler Instance
	{
		get
		{
			if (InteractHandler.l_hInstance == null)
			{
				InteractHandler.l_hInstance = new InteractHandler();
			}
			return InteractHandler.l_hInstance;
		}
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00030E52 File Offset: 0x0002F052
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterUICategories()
	{
		SGGameUI.RegisterCategory("Interact_");
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00030E5E File Offset: 0x0002F05E
	public string GetDollarsFound()
	{
		if (this.m_nCachedDollarsFound != this.m_nDollarsFound)
		{
			this.m_nCachedDollarsFound = this.m_nDollarsFound;
			this.m_sCachedDollarsFound = this.m_nCachedDollarsFound.ToString();
		}
		return this.m_sCachedDollarsFound;
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00030E94 File Offset: 0x0002F094
	public string GetDollarsFoundInLocation(int nIndex)
	{
		if (this.m_hDollarsFoundInLocation[nIndex] == 0)
		{
			return "00";
		}
		if (this.m_hDollarsFoundInLocation[nIndex] != this.m_hDollarsFoundInLocationStringCache[nIndex])
		{
			this.m_hDollarsFoundInLocationStringCache[nIndex] = this.m_hDollarsFoundInLocation[nIndex];
			this.m_hDollarsFoundInLocationString[nIndex] = string.Format("{0:00}", this.m_hDollarsFoundInLocationStringCache[nIndex]);
		}
		return this.m_hDollarsFoundInLocationString[nIndex];
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00030EFA File Offset: 0x0002F0FA
	public string GetDollarsTotalInLocation(int nIndex)
	{
		if (this.m_hSaveGameObjectLookup != null)
		{
			return this.m_hSaveGameObjectLookup.m_hNumDollarsInLocation[nIndex];
		}
		return "00";
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00030F1D File Offset: 0x0002F11D
	public int GetTotalDollarsFound()
	{
		return this.m_nDollarsFound;
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x00030F25 File Offset: 0x0002F125
	public Dictionary<DocumentAsset, Interact.DIALOG> GetDocumentToInteractDialogLookup()
	{
		return this.m_hDocumentToInteractDialog;
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x00030F30 File Offset: 0x0002F130
	public void InitDynamicInteractReferences(Scene hScene)
	{
		Transform dynamicInteractReferencesParent = SGFW.GameLogic.LevelObjectReferenceLookup.GetDynamicInteractReferencesParent();
		List<Interact.EVENT> list = Interact.SharedEventList.Get();
		int i = 0;
		int count = this.m_hInteractsInScene.Count;
		while (i < count)
		{
			Interact interact = this.m_hInteractsInScene[i];
			int j = 0;
			int count2 = interact.hDialogs.Count;
			while (j < count2)
			{
				Interact.DIALOG dialog = interact.hDialogs[j];
				if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.MiniGame && dialog.hMiniGame.hInterface != null)
				{
					if (dialog.hMiniGame.hInterface.gameObject.scene != hScene)
					{
						GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(dialog.hMiniGame.hInterface.transform.root.gameObject);
						if (dialog.hMiniGame.hInterface.useInteractAsParent)
						{
							gameObject.transform.SetParent(interact.transform, false);
						}
						else
						{
							gameObject.transform.SetParent(dynamicInteractReferencesParent, false);
						}
						dialog.hMiniGame.hInterface = gameObject.GetComponentInChildren<MiniGame>();
						dialog.hMiniGame.hInterface.gameObject.SetActive(false);
						MiniGameOS miniGameOS;
						if (SGHelpers.TryCastObject<MiniGameOS>(dialog.hMiniGame.hInterface, out miniGameOS))
						{
							this.m_hMiniGameOSInstance = miniGameOS;
						}
					}
					dialog.hMiniGame.hInterface.SetInteract(interact);
				}
				j++;
			}
			i++;
		}
		Interact.SharedEventList.Release(list);
		foreach (WeekCylinderLogic weekCylinderLogic in SGHelpers.GetSceneObjectsOfType<WeekCylinderLogic>(hScene, true))
		{
			if (weekCylinderLogic.hintDocuments.Length != 0)
			{
				DocumentAsset documentAsset = weekCylinderLogic.hintDocuments[0];
				int k = 1;
				int num = weekCylinderLogic.hintDocuments.Length;
				while (k < num)
				{
					this.RegisterDocumentRemapping(weekCylinderLogic.hintDocuments[k], documentAsset);
					k++;
				}
			}
		}
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x00031138 File Offset: 0x0002F338
	private void AddDynamicPrefabForContemplateMemory(GameObject hGameObjectPrefab, SaveGameObjectLookup hSaveGameObjectLookup)
	{
		Transform transform = hSaveGameObjectLookup.GetDynamicInteractsParent();
		if (this.m_hContemplateLogic != null && this.m_hContemplateLogic.memoryParent != null)
		{
			transform = this.m_hContemplateLogic.memoryParent;
		}
		Interact component;
		Interact interact;
		if (hGameObjectPrefab.TryGetComponent<Interact>(out component) && !this.m_hDynamicInteractLookup.TryGetValue(hGameObjectPrefab, out interact))
		{
			if (hGameObjectPrefab.scene == hSaveGameObjectLookup.gameObject.scene)
			{
				this.m_hDynamicInteractLookup[hGameObjectPrefab] = component;
				return;
			}
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(hGameObjectPrefab);
			component = gameObject.GetComponent<Interact>();
			this.m_hDynamicInteractLookup[hGameObjectPrefab] = component;
			gameObject.transform.SetParent(transform, false);
			component.Init();
		}
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x000311E8 File Offset: 0x0002F3E8
	public void InitDynamicInteracts(SaveGameObjectLookup hSaveGameObjectLookup)
	{
		this.m_hDynamicInteractLookup.Clear();
		Transform dynamicInteractsParent = hSaveGameObjectLookup.GetDynamicInteractsParent();
		List<InventoryItem> existingItems = hSaveGameObjectLookup.GetExistingItems();
		int i = 0;
		int count = existingItems.Count;
		while (i < count)
		{
			InventoryItem inventoryItem = existingItems[i];
			Interact interact;
			if (inventoryItem.interactPrefab != null && !this.m_hDynamicInteractLookup.TryGetValue(inventoryItem.interactPrefab, out interact))
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(inventoryItem.interactPrefab);
				Interact componentInChildren = gameObject.GetComponentInChildren<Interact>();
				if (componentInChildren != null)
				{
					if (inventoryItem.interactPrefab == hSaveGameObjectLookup.itemFailIteract)
					{
						componentInChildren.SetIncludeInSaveGame(false);
					}
					this.m_hDynamicInteractLookup[inventoryItem.interactPrefab] = componentInChildren;
				}
				gameObject.transform.SetParent(dynamicInteractsParent, false);
			}
			i++;
		}
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x000312AF File Offset: 0x0002F4AF
	public void RegisterInteract(Interact hInteract)
	{
		if (hInteract != null)
		{
			this.m_hInteractsInScene.AddUnique(hInteract);
			hInteract.RegisterInLookup(this.m_hInteractColliderLookup);
		}
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x000312D3 File Offset: 0x0002F4D3
	public void OnDestroyInteract(Interact hInteract)
	{
		if (hInteract != null)
		{
			this.m_hInteractsInScene.Remove(hInteract);
			hInteract.UnRegisterInLookup(this.m_hInteractColliderLookup);
		}
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x000312F8 File Offset: 0x0002F4F8
	public bool HasNotebookEntry(NotebookEntry hNotebookEntry)
	{
		if (hNotebookEntry == null)
		{
			Debug.LogError("Invalid notebook entry");
			return true;
		}
		int i = 0;
		int count = this.m_hNotebookEntries.Count;
		while (i < count)
		{
			if (this.m_hNotebookEntries[i].m_hNotebookEntry == hNotebookEntry)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00031350 File Offset: 0x0002F550
	public bool GetExistingNotebookEntryState(NotebookEntry hNotebookEntry, out InteractHandler.NotebookEntryState hNotebookState)
	{
		hNotebookState = null;
		if (hNotebookEntry == null)
		{
			Debug.LogError("Invalid notebook entry");
			return false;
		}
		int i = 0;
		int count = this.m_hNotebookEntries.Count;
		while (i < count)
		{
			if (this.m_hNotebookEntries[i].m_hNotebookEntry == hNotebookEntry)
			{
				hNotebookState = this.m_hNotebookEntries[i];
				break;
			}
			i++;
		}
		return hNotebookState != null;
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x000313BB File Offset: 0x0002F5BB
	public bool GetInventoryInteract(InventoryItem hInventoryItem, out Interact hInventoryInteractOut)
	{
		if (this.m_bAllowGetComputerSceneInteracts && LevelConfig.Active.GetComputerItemSceneInteract(hInventoryItem, out hInventoryInteractOut))
		{
			return true;
		}
		if (hInventoryItem.interactPrefab != null)
		{
			return this.m_hDynamicInteractLookup.TryGetValue(hInventoryItem.interactPrefab, out hInventoryInteractOut);
		}
		hInventoryInteractOut = null;
		return false;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x000313F8 File Offset: 0x0002F5F8
	public bool GetDynamicInteractFromPrefab(GameObject hPrefab, out Interact hDynamicInteractOut)
	{
		Interact interact;
		if (this.m_hDynamicInteractLookup.TryGetValue(hPrefab, out interact))
		{
			hDynamicInteractOut = interact;
			return true;
		}
		hDynamicInteractOut = null;
		return false;
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x00031420 File Offset: 0x0002F620
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.OnReset(true);
		for (int i = 0; i < this.m_hInteractsInScene.Count; i++)
		{
			this.m_hInteractsInScene[i].LoadState(hLoadData);
		}
		if (this.m_hPatchManager != null)
		{
			this.m_hPatchManager.OnLoad_ProcessNotebookEntries(hLoadData);
		}
		this.m_hCurrentFlags.AddRange(hLoadData.hInteractFlags);
		foreach (InteractHandler.NotebookEntryState notebookEntryState in hLoadData.hNotebookEntries)
		{
			InteractHandler.NotebookEntryState notebookEntryState2 = this.m_hNotebookEntries.AddInstance();
			notebookEntryState2.m_hNotebookEntry = notebookEntryState.m_hNotebookEntry;
			notebookEntryState2.m_nFlags = notebookEntryState.m_nFlags;
		}
		foreach (InteractHandler.PersonalHistoryEntry personalHistoryEntry in hLoadData.hPersonalHistoryEntries)
		{
			InteractHandler.PersonalHistoryEntry personalHistoryEntry2 = this.m_hPersonalHistoryEntries.AddInstance();
			personalHistoryEntry2.m_nTicks = personalHistoryEntry.m_nTicks;
			personalHistoryEntry2.m_sText = personalHistoryEntry.m_sText;
		}
		this.m_hPersonalHistoryItems.AddRange(hLoadData.hPersonalHistoryItems);
		this.m_hCurrentItems.AddRange(hLoadData.hItems);
		this.m_nItemDollarCount = hLoadData.nItemDollarCount;
		this.m_nDollarsFound = hLoadData.nItemDollarsFound;
		for (int j = 0; j < 8; j++)
		{
			this.m_hDollarsFoundInLocation[j] = hLoadData.hItemDollarsInLocation[j];
		}
		if (this.m_hContemplateLogic != null)
		{
			this.m_hContemplateLogic.LoadState(hLoadData);
		}
		if (this.m_hAdventureLogic != null)
		{
			this.m_hAdventureLogic.LoadState(hLoadData);
		}
		ReactHandler reactHandler = SGFW.GameLogic.LevelLogic.GetReactHandler();
		for (int k = 0; k < this.m_hEventObjectLookup.Count; k++)
		{
			GameObject gameObject = this.m_hEventObjectLookup[k];
			Transform transform = gameObject.transform;
			SaveHandler.OBJECTSTATE objectstate;
			if (hLoadData.hObjectStates.TryGetValue(transform, out objectstate))
			{
				gameObject.SetActive(objectstate.bActive);
				ReactAppliedValues.REACTOBJECTSTATE reactobjectstate = objectstate as ReactAppliedValues.REACTOBJECTSTATE;
				if (reactobjectstate != null)
				{
					reactHandler.RestoreObjectState(gameObject, reactobjectstate);
				}
				else
				{
					transform.localPosition = objectstate.vLocalPos;
					transform.localRotation = objectstate.qLocalRot;
				}
			}
		}
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x00031670 File Offset: 0x0002F870
	public void SetLoadTransition()
	{
		if (this.m_hComputer != null && this.m_hComputer.config.saveGameLoadedTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.m_hComputer.config.saveGameLoadedTransition, FuzzyTransition.TransitionType.Interact, 0f);
		}
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x000316CC File Offset: 0x0002F8CC
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		for (int i = 0; i < this.m_hInteractsInScene.Count; i++)
		{
			Interact interact = this.m_hInteractsInScene[i];
			InteractGeneratorBase interactGeneratorBase;
			if (!interact.TryGetComponent<InteractGeneratorBase>(out interactGeneratorBase) && interact.IncludeInSaveGame())
			{
				interact.SaveState(hSaveData);
			}
		}
		List<string> list = new List<string>(this.m_hCurrentFlags);
		if (MazeManLogic.IsInitiated)
		{
			list.Remove(MazeManLogic.Instance.mazeManInRoomFlag);
		}
		hSaveData.hInteractFlags.AddRange(list);
		int j = 0;
		int count = this.m_hNotebookEntries.Count;
		while (j < count)
		{
			hSaveData.hNotebookEntries.Add(this.m_hNotebookEntries[j].Copy());
			j++;
		}
		if (this.m_hPatchManager != null)
		{
			this.m_hPatchManager.OnSave_ProcessNotebookEntries(hSaveData);
		}
		int k = 0;
		int count2 = this.m_hPersonalHistoryEntries.Count;
		while (k < count2)
		{
			hSaveData.hPersonalHistoryEntries.Add(this.m_hPersonalHistoryEntries[k].Copy());
			k++;
		}
		hSaveData.hPersonalHistoryItems.AddRange(this.m_hPersonalHistoryItems);
		hSaveData.hItems.AddRange(this.m_hCurrentItems);
		hSaveData.nItemDollarCount = this.m_nItemDollarCount;
		hSaveData.nItemDollarsFound = this.m_nDollarsFound;
		for (int l = 0; l < 8; l++)
		{
			hSaveData.hItemDollarsInLocation[l] = this.m_hDollarsFoundInLocation[l];
		}
		if (this.m_hContemplateLogic != null)
		{
			this.m_hContemplateLogic.SaveState(hSaveData);
		}
		if (this.m_hAdventureLogic != null)
		{
			this.m_hAdventureLogic.SaveState(hSaveData);
		}
		for (int m = 0; m < this.m_hEventObjectLookup.Count; m++)
		{
			GameObject gameObject = this.m_hEventObjectLookup[m];
			if (!hSaveData.hObjectStates.ContainsKey(gameObject.transform))
			{
				hSaveData.hObjectStates.Add(gameObject.transform, SaveHandler.CreateObjectStateFromObject(gameObject));
			}
		}
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x000318BB File Offset: 0x0002FABB
	public SGPooledList<InteractHandler.NotebookEntryState> GetNotebookEntries()
	{
		return this.m_hNotebookEntries;
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x000318C3 File Offset: 0x0002FAC3
	public SGPooledList<InteractHandler.PersonalHistoryEntry> GetPersonalHistoryEntries()
	{
		return this.m_hPersonalHistoryEntries;
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x000318CC File Offset: 0x0002FACC
	public void UpdateLoadSave()
	{
		SaveSlotsComponent saveSlotsComponent;
		if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
		{
			saveSlotsComponent.SetNumSaveSlots(5);
		}
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x000318F0 File Offset: 0x0002FAF0
	public bool CheckConditions(List<string> hRequiredFlags, List<RoomParent> hRequiredRooms, List<Interact> hRequiredInteracts, List<string> hBlockingFlags)
	{
		if (hRequiredFlags != null)
		{
			int i = 0;
			int count = hRequiredFlags.Count;
			while (i < count)
			{
				string text = hRequiredFlags[i];
				if (!string.IsNullOrEmpty(text) && !this.HasFlag(text))
				{
					return false;
				}
				i++;
			}
		}
		if (hRequiredRooms != null)
		{
			int j = 0;
			int count2 = hRequiredRooms.Count;
			while (j < count2)
			{
				RoomParent roomParent = hRequiredRooms[j];
				if (roomParent != null && !roomParent.HasVisitedRoom())
				{
					return false;
				}
				j++;
			}
		}
		if (hRequiredInteracts != null)
		{
			int k = 0;
			int count3 = hRequiredInteracts.Count;
			while (k < count3)
			{
				if (hRequiredInteracts[k] != null && !hRequiredInteracts[k].HasBeenShown())
				{
					return false;
				}
				k++;
			}
		}
		if (hBlockingFlags != null)
		{
			int num = 0;
			int l = 0;
			int count4 = hBlockingFlags.Count;
			while (l < count4)
			{
				string text2 = hBlockingFlags[l];
				if (!string.IsNullOrEmpty(text2) && this.HasFlag(text2))
				{
					num++;
				}
				l++;
			}
			if (hBlockingFlags.Count > 0 && num == hBlockingFlags.Count)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x00031A00 File Offset: 0x0002FC00
	public void OnUnload()
	{
		this.m_hActiveInteract = null;
		this.m_hPendingUseItemInteract = null;
		this.m_hPendingUseRequiredItem = null;
		this.m_nActiveDialog = -1;
		this.m_nActiveDialogSubText = 0;
		this.m_fTimeSinceDialogChange = float.MaxValue;
		this.m_hLastSubTextEvents.Clear();
		this.m_nRunningCutsceneHandle = 1U;
		this.m_hActiveDialogOptions.Clear();
		this.m_nActiveDialogSelectedOption = -1;
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_hActiveDialogFogOverride = null;
		this.m_hActiveDialogTeleportRoom = null;
		this.m_fActiveSubtitleDuration = -1f;
		this.m_hActiveSubtitleCamera.Clear();
		this.m_hActiveSubtitleTargetTransform = null;
		this.m_hActiveSubtitleTargetLookAtTransform = null;
		this.m_fActiveSubtitlePointOfInterestScaler = 0f;
		this.m_hActiveSubtitlePointOfInterestTransform = null;
		this.ResetBackgroundLoops(true);
		this.m_bTextTransitionComplete = false;
		this.m_bTextTransitionFirstFrame = false;
		this.m_fTextCustomDuration = -1f;
		this.m_fTimeSinceTextChange = float.MaxValue;
		this.m_fTimeSinceOptionChange = float.MaxValue;
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
		this.m_hDialogQueue.Clear();
		this.m_hEventQueue.Clear();
		this.m_hCurrentFlags.Clear();
		this.m_hCurrentItems.Clear();
		this.m_hNotebookEntries.Clear();
		this.m_hPersonalHistoryItems.Clear();
		this.m_hPersonalHistoryEntries.Clear();
		this.m_nAquiredAmount = 0;
		this.m_nItemDollarCount = 0;
		this.m_nDollarsFound = 0;
		int i = 0;
		int num = this.m_hDollarsFoundInLocation.Length;
		while (i < num)
		{
			this.m_hDollarsFoundInLocation[i] = 0;
			i++;
		}
		this.m_bEventChangedFlags = false;
		this.m_hInteractsInScene.Clear();
		this.m_hInteractColliderLookup.Clear();
		this.m_hDynamicInteractLookup.Clear();
		this.m_hDocumentToInteractDialog.Clear();
		this.m_hDocumentRemapping.Clear();
		this.m_hEventObjectLookup.Clear();
		this.m_hEventObjectStates.Clear();
		int j = 0;
		int num2 = this.m_hCloseRangeColliders.Length;
		while (j < num2)
		{
			this.m_hCloseRangeColliders[j] = null;
			j++;
		}
		if (this.m_hGameUI != null)
		{
			this.m_hGameUI.SetCategoryVisible("Interact_", false);
		}
		this.m_hGameUI = null;
		this.m_hMiniGameOSInstance = null;
		this.m_hPatchManager = null;
		this.m_hInteractSubtitle = null;
		this.m_hInteractDocument = null;
		this.m_hNotebook = null;
		this.m_hInventory = null;
		this.m_hWordInput = null;
		this.m_hQuizInput = null;
		this.m_hLeftArrows.Clear();
		this.m_hRightArrows.Clear();
		this.m_hLastLoreleiComputerTransform = null;
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x00031C5F File Offset: 0x0002FE5F
	public MiniGameOS GetMiniGameOS()
	{
		return this.m_hMiniGameOSInstance;
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x00031C68 File Offset: 0x0002FE68
	public void UpdateNavigationAnimation(float fDeltaTime)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (interactShared != null && interactShared.arrowAnimationLength > 0f)
		{
			this.m_fArrowAnimationTime += fDeltaTime;
			float num = Mathf.Repeat(this.m_fArrowAnimationTime / interactShared.arrowAnimationLength, 1f);
			FuzzyLogicUI.DocumentArrowUI.Apply(this.m_hLeftArrows, interactShared.arrowLeftTranslateX, interactShared.arrowLeftTranslateY, interactShared.arrowLeftAlphaScaler, num);
			FuzzyLogicUI.DocumentArrowUI.Apply(this.m_hRightArrows, interactShared.arrowRightTranslateX, interactShared.arrowRightTranslateY, interactShared.arrowRightAlphaScaler, num);
			return;
		}
		FuzzyLogicUI.DocumentArrowUI.Reset(this.m_hLeftArrows);
		FuzzyLogicUI.DocumentArrowUI.Reset(this.m_hRightArrows);
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x00031D0A File Offset: 0x0002FF0A
	public void ShowNavigationElements(InteractHandler.NavigationElement nElements)
	{
		FuzzyLogicUI.DocumentArrowUI.SetVisible(this.m_hLeftArrows, (nElements & InteractHandler.NavigationElement.ArrowLeft) > InteractHandler.NavigationElement.None);
		FuzzyLogicUI.DocumentArrowUI.SetVisible(this.m_hRightArrows, (nElements & InteractHandler.NavigationElement.ArrowRight) > InteractHandler.NavigationElement.None);
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x00031D30 File Offset: 0x0002FF30
	private static void AddArrowElement(List<FuzzyLogicUI.DocumentArrowUI> hTargetList, SGGameUI hGameUI, string sElementName, SGGameUI.AspectVisibility nAspectType)
	{
		UIElement uielement = hGameUI.FindElementByName(sElementName);
		if (uielement != null)
		{
			hTargetList.Add(new FuzzyLogicUI.DocumentArrowUI(uielement));
		}
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00031D5A File Offset: 0x0002FF5A
	public void RegisterDynamicDocumentToInteractDialog(DocumentAsset hDocumentAsset, Interact.DIALOG hDialog)
	{
		this.m_hDocumentToInteractDialog[hDocumentAsset] = hDialog;
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x00031D6C File Offset: 0x0002FF6C
	public void Init(SGGameUI hGameUI, Scene hScene, Camera hCamera)
	{
		if (ContemplateLogic.IsInitiated)
		{
			this.m_hContemplateLogic = ContemplateLogic.Instance;
		}
		SGScopedTempList<Interact.EVENT>.EnsureCacheSize(4);
		this.OnUnload();
		this.UpdateLoadSave();
		this.m_hPatchManager = SGHelpers.GetFirstSceneObjectOfType<LatlePatchManager>(hScene, true);
		SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
		this.InitDynamicInteracts(levelObjectReferenceLookup);
		this.m_hSaveGameObjectLookup = levelObjectReferenceLookup;
		if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
		{
			this.m_hLastLoreleiComputerTransform = FuzzyGameState.LoreleiState.l_hLoreleiInstance.lastComputerTransform;
			if (this.m_hLastLoreleiComputerTransform != null)
			{
				this.m_hLastLoreleiComputerTransform.SetParent(levelObjectReferenceLookup.transform, false);
			}
		}
		List<Interact> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<Interact>(hScene, true);
		this.m_hGameUI = hGameUI;
		this.m_hGameUI.SetCategoryVisible("Interact_", false);
		this.m_hInventory = this.m_hGameUI.FindElementByName("Interact_Inventory") as UIElement_Inventory;
		this.m_hWordInput = this.m_hGameUI.FindElementByName("Interact_WordInput") as UIElement_WordInput;
		this.m_hQuizInput = this.m_hGameUI.FindElementByName("Interact_QuizInput") as UIElement_QuizInput;
		this.m_hInteractSubtitle = this.m_hGameUI.FindElementByName("Interact_Subtitle") as UIElement_SGText;
		this.m_hInteractDocument = this.m_hGameUI.FindElementByName("Interact_Document") as UIElement_DocumentAssetRenderer;
		this.m_hInteractScreen = this.m_hGameUI.FindElementByName("Interact_Screen") as UIElement_InteractScreen;
		this.m_hContemplateMain = this.m_hGameUI.FindElementByName("Interact_ContemplateMain") as UIElement_ContemplateMain;
		this.m_hPhotographicMemory = this.m_hGameUI.FindElementByName("Interact_PhotographicMemory") as UIElement_PhotographicMemory;
		if (this.m_hContemplateLogic != null)
		{
			if (this.m_hContemplateMain != null)
			{
				this.m_hContemplateMain.SetContemplateLogic(this.m_hContemplateLogic);
			}
			if (this.m_hPhotographicMemory != null)
			{
				this.m_hPhotographicMemory.SetContemplateLogic(this.m_hContemplateLogic);
			}
		}
		AdventureGameLogic.GetInstance(out this.m_hAdventureLogic);
		FuzzyMapLogic.GetInstance(out this.m_hMapLogic);
		this.m_hNotebook = this.m_hGameUI.FindElementByName("Interact_Notebook") as UIElement_Notebook;
		this.m_hComputer = this.m_hGameUI.FindElementByName("Interact_Computer") as UIElement_Computer;
		this.m_hMiniGame = this.m_hGameUI.FindElementByName("Interact_MiniGame") as UIElement_IntegerScaledImage;
		InteractHandler.AddArrowElement(this.m_hLeftArrows, this.m_hGameUI, "Interact_ArrowLeft", SGGameUI.AspectVisibility.Wide);
		InteractHandler.AddArrowElement(this.m_hLeftArrows, this.m_hGameUI, "Interact_ArrowLeft_Narrow", SGGameUI.AspectVisibility.Narrow);
		InteractHandler.AddArrowElement(this.m_hRightArrows, this.m_hGameUI, "Interact_ArrowRight", SGGameUI.AspectVisibility.Wide);
		InteractHandler.AddArrowElement(this.m_hRightArrows, this.m_hGameUI, "Interact_ArrowRight_Narrow", SGGameUI.AspectVisibility.Narrow);
		this.ShowNavigationElements(InteractHandler.NavigationElement.None);
		if (this.m_hInteractSubtitle != null)
		{
			this.m_hInteractSubtitle.SetVisible(false);
		}
		if (this.m_hInventory != null)
		{
			this.m_hInventory.SetVisible(false);
		}
		if (this.m_hWordInput != null)
		{
			this.m_hWordInput.SetVisible(false);
		}
		if (this.m_hQuizInput != null)
		{
			this.m_hQuizInput.SetVisible(false);
		}
		if (this.m_hInteractDocument != null)
		{
			this.m_hInteractDocument.SetVisible(false);
		}
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.SetVisible(false);
		}
		if (this.m_hNotebook != null)
		{
			this.m_hNotebook.SetVisible(false);
		}
		if (this.m_hComputer != null)
		{
			this.m_hComputer.SetVisible(false);
		}
		if (this.m_hMiniGame != null)
		{
			this.m_hMiniGame.SetVisible(false);
		}
		if (this.m_hContemplateMain != null)
		{
			this.m_hContemplateMain.SetVisible(false);
		}
		if (this.m_hPhotographicMemory != null)
		{
			this.m_hPhotographicMemory.SetVisible(false);
		}
		this.m_hInteractsInScene.Clear();
		this.m_hInteractsInScene.AddRange(sceneObjectsOfType);
		this.m_hConditionalInteracts.Clear();
		this.m_hInteractColliderLookup.Clear();
		this.m_hDocumentRemapping.Clear();
		this.m_hDocumentToInteractDialog.Clear();
		if (this.m_hNotebook != null)
		{
			foreach (NotebookEntry notebookEntry in this.m_hNotebook.notebookConfig.defaultNotebookEntries)
			{
				if (notebookEntry != null)
				{
					InteractHandler.NotebookEntryState notebookEntryState = this.m_hNotebookEntries.AddInstance();
					notebookEntryState.m_hNotebookEntry = notebookEntry;
					notebookEntryState.m_nFlags = InteractHandler.NotebookEntryFlags.Active;
				}
			}
			foreach (string text in this.m_hNotebook.personalHistoryConfig.defaultPersonalHistory)
			{
				if (!string.IsNullOrEmpty(text))
				{
					InteractHandler.PersonalHistoryEntry personalHistoryEntry = this.m_hPersonalHistoryEntries.AddInstance();
					personalHistoryEntry.m_nTicks = DateTime.UtcNow.Ticks;
					personalHistoryEntry.m_sText = text;
				}
			}
		}
		CutsceneHandler instance = CutsceneHandler.Instance;
		foreach (MiniViewScreen miniViewScreen in SGHelpers.GetSceneObjectsOfType<MiniViewScreen>(hScene, true))
		{
			if (miniViewScreen.miniViewType == MiniViewScreen.MiniViewType.Cutscene && miniViewScreen.cutsceneAsset != null)
			{
				instance.RegisterCutsceneAsset(miniViewScreen.cutsceneAsset);
			}
		}
		this.InitDynamicInteractReferences(hScene);
		List<Interact.EVENT> list;
		using (new SGScopedTempList<Interact.EVENT>(out list))
		{
			for (int i = 0; i < this.m_hInteractsInScene.Count; i++)
			{
				Interact interact = this.m_hInteractsInScene[i];
				interact.Init();
				interact.RegisterInLookup(this.m_hInteractColliderLookup);
				if (interact.trigger == Interact.TRIGGER.Condition)
				{
					this.m_hConditionalInteracts.Add(interact);
				}
				if (interact.autoMemory != null)
				{
					this.AddDynamicPrefabForContemplateMemory(interact.autoMemory, levelObjectReferenceLookup);
				}
				for (int j = 0; j < interact.hDialogs.Count; j++)
				{
					Interact.DIALOG dialog = interact.hDialogs[j];
					dialog.GetEventsOfType(Interact.EVENT.TYPE.Memory, list, true);
					foreach (Interact.EVENT @event in list)
					{
						if (@event.hObject != null)
						{
							this.AddDynamicPrefabForContemplateMemory(@event.hObject, levelObjectReferenceLookup);
						}
					}
					list.Clear();
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document && dialog.hDocuments.Count > 0 && dialog.hDocuments[0].hDocumentAsset != null)
					{
						DocumentAsset hDocumentAsset = dialog.hDocuments[0].hDocumentAsset;
						if (hDocumentAsset.canRemember && !this.m_hDocumentToInteractDialog.ContainsKey(hDocumentAsset))
						{
							this.m_hDocumentToInteractDialog[hDocumentAsset] = dialog;
						}
					}
					this.RegisterEventObjectState(dialog.hEventLists);
					for (int k = 0; k < dialog.hTexts.Count; k++)
					{
						Interact.DIALOGTEXT dialogtext = dialog.hTexts[k];
						if (dialogtext.bUseOptions)
						{
							for (int l = 0; l < dialogtext.hOptions.Count; l++)
							{
								this.RegisterEventObjectState(dialogtext.hOptions[l].hEventLists);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x0003252C File Offset: 0x0003072C
	private DocumentAsset GetDocumentInstanceWithRemapping(DocumentAsset hDocumentAsset)
	{
		DocumentAsset documentAsset;
		if (this.m_hDocumentRemapping.TryGetValue(hDocumentAsset, out documentAsset))
		{
			return documentAsset;
		}
		return hDocumentAsset;
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x0003254C File Offset: 0x0003074C
	public void RegisterDocumentRemapping(DocumentAsset hRemapSource, DocumentAsset hRemapTarget)
	{
		this.m_hDocumentRemapping[hRemapSource] = hRemapTarget;
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x0003255C File Offset: 0x0003075C
	public void OnInitComplete()
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		for (int i = 0; i < interactShared.initialFlags.Count; i++)
		{
			if (!string.IsNullOrEmpty(interactShared.initialFlags[i]))
			{
				this.m_hCurrentFlags.Add(interactShared.initialFlags[i]);
			}
		}
		for (int j = 0; j < interactShared.initialItems.Count; j++)
		{
			if (interactShared.initialItems[j] != null)
			{
				this.m_hCurrentItems.AddUnique(interactShared.initialItems[j]);
			}
		}
		int k = 0;
		int count = interactShared.initalDocumentsRemembered.Count;
		while (k < count)
		{
			DocumentAsset documentAsset = interactShared.initalDocumentsRemembered[k];
			Interact.DIALOG dialog;
			if (documentAsset != null && this.m_hDocumentToInteractDialog.TryGetValue(documentAsset, out dialog))
			{
				this.m_hContemplateLogic.OnMemoryTriggered(documentAsset);
			}
			k++;
		}
		SGFW.GameLogic.LevelLogic.OnInteractFlagsChanged(this.m_hCurrentFlags, new HashSet<string>());
		SGFW.GameLogic.LevelLogic.OnInventoryChanged();
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0003266C File Offset: 0x0003086C
	public void OnReset(bool bLoadState = false)
	{
		Interact.DIALOG activeDialog = this.GetActiveDialog();
		if (activeDialog != null && activeDialog.nTextMode == Interact.DIALOG.TEXTMODE.MiniGame && activeDialog.hMiniGame.hInterface != null)
		{
			activeDialog.hMiniGame.hInterface.gameObject.SetActive(false);
		}
		this.m_fArrowAnimationTime = 0f;
		this.m_hDialogQueue.Clear();
		this.m_hInteractFlagsAdded.Clear();
		this.m_hInteractFlagsRemoved.Clear();
		this.m_hPendingInteractChanges.Clear();
		this.m_nActiveDialog = -1;
		this.m_nActiveDialogSubText = 0;
		this.m_fTimeSinceDialogChange = float.MaxValue;
		this.m_hLastSubTextEvents.Clear();
		this.m_hActiveDialogOptions.Clear();
		this.m_nActiveDialogSelectedOption = -1;
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_hActiveDialogFogOverride = null;
		this.m_hActiveDialogTeleportRoom = null;
		this.m_fActiveSubtitleDuration = -1f;
		this.m_hActiveSubtitleCamera.Clear();
		this.m_hActiveSubtitleTargetTransform = null;
		this.m_hActiveSubtitleTargetLookAtTransform = null;
		this.m_fActiveSubtitlePointOfInterestScaler = 0f;
		this.m_hActiveSubtitlePointOfInterestTransform = null;
		this.m_bTextTransitionComplete = false;
		this.m_fTextCustomDuration = -1f;
		this.m_fTimeSinceTextChange = float.MaxValue;
		this.m_fTimeSinceOptionChange = float.MaxValue;
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
		if (this.m_hActiveInteract != null)
		{
			this.m_hActiveInteract.ResetPosers();
		}
		this.m_hActiveInteract = null;
		this.m_hPendingUseItemInteract = null;
		this.m_hPendingUseRequiredItem = null;
		this.m_hRecentInventoryItem = null;
		this.m_sRecentWordInput = string.Empty;
		this.m_sRecentQuizInput = string.Empty;
		this.ResetBackgroundLoops(true);
		this.m_hEventQueue.Clear();
		this.m_hCurrentFlags.Clear();
		this.m_hCurrentItems.Clear();
		this.m_hNotebookEntries.Clear();
		this.m_hPersonalHistoryItems.Clear();
		this.m_hPersonalHistoryEntries.Clear();
		this.m_nAquiredAmount = 0;
		this.m_nItemDollarCount = 0;
		this.m_nDollarsFound = 0;
		int i = 0;
		int num = this.m_hDollarsFoundInLocation.Length;
		while (i < num)
		{
			this.m_hDollarsFoundInLocation[i] = 0;
			i++;
		}
		this.m_bEventChangedFlags = false;
		this.m_hGameUI.SetCategoryVisible("Interact_", false);
		if (this.m_hInteractSubtitle != null)
		{
			this.m_hInteractSubtitle.SetVisible(false);
		}
		if (this.m_hInventory != null)
		{
			this.m_hInventory.SetVisible(false);
		}
		if (this.m_hWordInput != null)
		{
			this.m_hWordInput.SetVisible(false);
		}
		if (this.m_hQuizInput != null)
		{
			this.m_hQuizInput.SetVisible(false);
		}
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.SetVisible(false);
			this.m_hInteractScreen.Clear();
		}
		if (this.m_hInteractDocument != null)
		{
			this.m_hInteractDocument.SetVisible(false);
		}
		if (this.m_hContemplateMain != null)
		{
			this.m_hContemplateMain.SetVisible(false);
		}
		if (this.m_hNotebook != null)
		{
			this.m_hNotebook.OnReset();
			this.m_hNotebook.SetVisible(false);
		}
		this.ShowNavigationElements(InteractHandler.NavigationElement.None);
		if (this.m_hComputer != null)
		{
			this.m_hComputer.SetVisible(false);
		}
		if (this.m_hMiniGame != null)
		{
			this.m_hMiniGame.SetVisible(false);
		}
		if (this.m_hPhotographicMemory != null)
		{
			this.m_hPhotographicMemory.SetVisible(false);
		}
		for (int j = 0; j < this.m_hInteractsInScene.Count; j++)
		{
			this.m_hInteractsInScene[j].OnReset(bLoadState);
		}
		if (this.m_hContemplateLogic != null)
		{
			this.m_hContemplateLogic.OnReset();
		}
		if (this.m_hAdventureLogic != null)
		{
			this.m_hAdventureLogic.OnReset(true);
		}
		if (this.m_hMapLogic != null)
		{
			this.m_hMapLogic.OnReset();
		}
		if (!bLoadState)
		{
			for (int k = 0; k < this.m_hEventObjectLookup.Count; k++)
			{
				GameObject gameObject = this.m_hEventObjectLookup[k];
				SaveHandler.OBJECTSTATE objectstate;
				if (this.m_hEventObjectStates.TryGetValue(gameObject, out objectstate))
				{
					gameObject.SetActive(objectstate.bActive);
					Transform transform = gameObject.transform;
					transform.localPosition = objectstate.vLocalPos;
					transform.localRotation = objectstate.qLocalRot;
				}
				else
				{
					Debug.LogWarning("EventObjectState not found!", gameObject);
				}
			}
			if (this.m_hNotebook != null)
			{
				foreach (NotebookEntry notebookEntry in this.m_hNotebook.notebookConfig.defaultNotebookEntries)
				{
					if (notebookEntry != null)
					{
						InteractHandler.NotebookEntryState notebookEntryState = this.m_hNotebookEntries.AddInstance();
						notebookEntryState.m_hNotebookEntry = notebookEntry;
						notebookEntryState.m_nFlags = InteractHandler.NotebookEntryFlags.Active;
					}
				}
				foreach (string text in this.m_hNotebook.personalHistoryConfig.defaultPersonalHistory)
				{
					if (!string.IsNullOrEmpty(text))
					{
						InteractHandler.PersonalHistoryEntry personalHistoryEntry = this.m_hPersonalHistoryEntries.AddInstance();
						personalHistoryEntry.m_nTicks = DateTime.UtcNow.Ticks;
						personalHistoryEntry.m_sText = text;
					}
				}
			}
		}
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x00032BA8 File Offset: 0x00030DA8
	private void ResetBackgroundLoops(bool bForceNoFadeOut)
	{
		for (int i = 0; i < this.m_hBackgroundLoopSounds.Count; i++)
		{
			this.m_hBackgroundLoopSounds[i].ReturnToPool(bForceNoFadeOut);
		}
		this.m_hBackgroundLoopSounds.Clear();
		this.m_nActiveBackgroundLoopSound = -1;
		this.m_bHasDefaultBackgroundLoopSound = false;
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x00032BF8 File Offset: 0x00030DF8
	private int GetBackgroundLoopIndex(SGScriptAudio hScriptAudio)
	{
		for (int i = 0; i < this.m_hBackgroundLoopSounds.Count; i++)
		{
			if (this.m_hBackgroundLoopSounds[i].hLoopSound.IsSameSourceAudio(hScriptAudio))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x00032C38 File Offset: 0x00030E38
	public bool IsByteSeyesInteractRunning()
	{
		MiniGameOSInstallHelper miniGameOSInstallHelper;
		return this.m_hActiveInteract != null && this.m_hActiveInteract.TryGetComponent<MiniGameOSInstallHelper>(out miniGameOSInstallHelper);
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x00032C65 File Offset: 0x00030E65
	private bool IsMemoryCutscene()
	{
		return !this.IsByteSeyesInteractRunning() && SGFW.GameLogic.LevelLogic.GetLorelei().ReturnToInteractIsContemplate();
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x00032C88 File Offset: 0x00030E88
	private bool KeepBackgroundLoops()
	{
		if (this.IsByteSeyesInteractRunning())
		{
			return false;
		}
		if (SGFW.GameLogic.LevelLogic.GetLorelei().ReturnToInteractIsContemplate())
		{
			if (this.m_hActiveInteract != null)
			{
				int i = 0;
				int count = this.m_hActiveInteract.hDialogs.Count;
				while (i < count)
				{
					Interact.DIALOG dialog = this.m_hActiveInteract.hDialogs[i];
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document && dialog.hDocuments != null)
					{
						int j = 0;
						int count2 = dialog.hDocuments.Count;
						while (j < count2)
						{
							Interact.DIALOGDOCUMENT dialogdocument = dialog.hDocuments[j];
							if (dialogdocument.hDocumentAsset != null && dialogdocument.hDocumentAsset.isAutoScrollDocument)
							{
								return false;
							}
							j++;
						}
					}
					i++;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00032D54 File Offset: 0x00030F54
	private bool GetActiveBackgroundLoopPlaybackOffset(out float fPlaybackOffset)
	{
		fPlaybackOffset = 0f;
		for (int i = 0; i < this.m_hBackgroundLoopSounds.Count; i++)
		{
			if (i == this.m_nActiveBackgroundLoopSound)
			{
				fPlaybackOffset = this.m_hBackgroundLoopSounds[i].hLoopSound.GetCurrentTime();
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x00032DA4 File Offset: 0x00030FA4
	private void ProcessBackgroundLoops(bool bInteractBegin = false)
	{
		if (this.KeepBackgroundLoops())
		{
			return;
		}
		if (bInteractBegin)
		{
			if (this.m_hBackgroundLoopSounds.Count > 0)
			{
				this.ResetBackgroundLoops(false);
			}
			this.m_nActiveBackgroundLoopSound = -1;
			this.m_bHasDefaultBackgroundLoopSound = this.m_hActiveInteract.backgroundLoopSound.CanPlay();
			if (this.m_bHasDefaultBackgroundLoopSound)
			{
				this.m_hBackgroundLoopSounds.AddInstance().hLoopSound.CopyFrom(this.m_hActiveInteract.backgroundLoopSound);
			}
			for (int i = 0; i < this.m_hActiveInteract.hDialogs.Count; i++)
			{
				Interact.DIALOG dialog = this.m_hActiveInteract.hDialogs[i];
				if (dialog.hBackgroundLoopOverride.CanPlay() && this.GetBackgroundLoopIndex(dialog.hBackgroundLoopOverride) == -1)
				{
					this.m_hBackgroundLoopSounds.AddInstance().hLoopSound.CopyFrom(dialog.hBackgroundLoopOverride);
				}
			}
		}
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog2 = this.m_hDialogQueue[this.m_nActiveDialog];
			this.m_nActiveBackgroundLoopSound = this.GetBackgroundLoopIndex(dialog2.hBackgroundLoopOverride);
			if (this.m_bHasDefaultBackgroundLoopSound && this.m_nActiveBackgroundLoopSound == -1)
			{
				this.m_nActiveBackgroundLoopSound = 0;
			}
		}
		if (this.m_nActiveBackgroundLoopSound != -1)
		{
			InteractHandler.InteractBackgroundLoop interactBackgroundLoop = this.m_hBackgroundLoopSounds[this.m_nActiveBackgroundLoopSound];
			if (!interactBackgroundLoop.hLoopSound.IsPlaying())
			{
				interactBackgroundLoop.bSilentPlay = true;
				interactBackgroundLoop.hLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
				interactBackgroundLoop.hLoopSound.PlayDedicated(0f, 0f);
				interactBackgroundLoop.hLoopSound.SetVolume(0f);
			}
		}
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x00032F28 File Offset: 0x00031128
	private void RegisterEventObjectState(List<Interact.EVENTLIST> hEventLists)
	{
		for (int i = 0; i < hEventLists.Count; i++)
		{
			List<Interact.EVENT> hEvents = hEventLists[i].hEvents;
			for (int j = 0; j < hEvents.Count; j++)
			{
				Interact.EVENT @event = hEvents[j];
				Interact.EVENT.TYPE nType = @event.nType;
				if ((nType - Interact.EVENT.TYPE.ObjectActivate <= 1 || nType == Interact.EVENT.TYPE.React) && @event.hObject != null && !this.m_hEventObjectStates.ContainsKey(@event.hObject))
				{
					this.m_hEventObjectLookup.Add(@event.hObject);
					this.m_hEventObjectStates.Add(@event.hObject, SaveHandler.CreateObjectStateFromObject(@event.hObject));
				}
			}
		}
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x00032FD5 File Offset: 0x000311D5
	public int GetItemAquiredAmount()
	{
		return this.m_nAquiredAmount;
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00032FDD File Offset: 0x000311DD
	public int GetItemDollarCount()
	{
		return this.m_nItemDollarCount;
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00032FE8 File Offset: 0x000311E8
	public int GetItemScriptPageCount()
	{
		int num = 0;
		for (int i = 0; i < this.m_hCurrentItems.Count; i++)
		{
			if (this.m_hInventory.inventoryConfig.scriptPageItems.Contains(this.m_hCurrentItems[i]))
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00033035 File Offset: 0x00031235
	public bool IsDollarItem(InventoryItem hItem)
	{
		return this.m_hInventory.inventoryConfig.dollarItem != null && hItem == this.m_hInventory.inventoryConfig.dollarItem;
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00033067 File Offset: 0x00031267
	public void SetRecentInventoryItem(InventoryItem hInventoryItem)
	{
		this.m_hRecentInventoryItem = hInventoryItem;
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x00033070 File Offset: 0x00031270
	public bool HasItem(InventoryItem hItem)
	{
		return this.m_hCurrentItems.Contains(hItem);
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x0003307E File Offset: 0x0003127E
	public int GetNumItems()
	{
		return this.m_hCurrentItems.Count;
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x0003308C File Offset: 0x0003128C
	public InventoryItem GetItemByIndex(int nIndex)
	{
		InventoryItem inventoryItem = null;
		if (nIndex >= 0 && nIndex < this.m_hCurrentItems.Count)
		{
			return this.m_hCurrentItems[nIndex];
		}
		return inventoryItem;
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x000330BB File Offset: 0x000312BB
	public int GetInventoryItemIndex(InventoryItem hItem)
	{
		return this.m_hCurrentItems.IndexOf(hItem);
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x000330C9 File Offset: 0x000312C9
	public bool HasFlag(string sFlag)
	{
		return this.m_hCurrentFlags.Contains(sFlag);
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x000330D7 File Offset: 0x000312D7
	public int GetFlagCount(string sFlag)
	{
		if (!this.m_hCurrentFlags.Contains(sFlag))
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x000330EA File Offset: 0x000312EA
	public void GetCurrentFlags(List<string> hFlags)
	{
		hFlags.Clear();
		hFlags.AddRange(this.m_hCurrentFlags);
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x00033100 File Offset: 0x00031300
	public bool GetPendingConditionalInteract(out Interact hPendingInteract)
	{
		hPendingInteract = null;
		for (int i = 0; i < this.m_hConditionalInteracts.Count; i++)
		{
			Interact interact = this.m_hConditionalInteracts[i];
			if (!interact.condition.IsTriggered() && interact.condition.IsConditionFulfilled(this.m_hCurrentFlags, this.m_hCurrentItems))
			{
				hPendingInteract = interact;
				break;
			}
		}
		return hPendingInteract != null;
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00033168 File Offset: 0x00031368
	public bool IsRudiInRange(float fRadius)
	{
		Transform transform = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetTransform();
		CharacterController characterController = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCharacterController();
		Vector3 position = transform.position;
		Vector3 up = transform.up;
		return Physics.OverlapCapsuleNonAlloc(position + characterController.center - up * characterController.height * 0.5f, position + characterController.center + up * characterController.height * 0.5f, fRadius, this.m_hCloseRangeColliders, 1 << LayerMask.NameToLayer("Rudi")) > 0;
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00033204 File Offset: 0x00031404
	public Interact GetButtonInteractInRange(Transform hLoreleiTransform, bool bRudiInSameRoom = false, Vector3? vOverrideForward = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		Vector3 position = hLoreleiTransform.position;
		Vector3 up = hLoreleiTransform.up;
		Vector3 vector = hLoreleiTransform.forward;
		if (vOverrideForward != null)
		{
			vector = vOverrideForward.Value;
		}
		Interact interact = null;
		int num = Physics.OverlapSphereNonAlloc(position + up * interactShared.autoSphereHeight + vector * interactShared.autoSphereForward, interactShared.autoSphereRadius, this.m_hCloseRangeColliders);
		for (int i = 0; i < num; i++)
		{
			Collider collider = this.m_hCloseRangeColliders[i];
			Interact interact2;
			if (this.m_hInteractColliderLookup.TryGetValue(collider, out interact2) && interact2.IsActive())
			{
				Interact.TRIGGER trigger = interact2.trigger;
				if (trigger == Interact.TRIGGER.Default || trigger == Interact.TRIGGER.FacingForward)
				{
					if (interact2.trigger == Interact.TRIGGER.FacingForward)
					{
						if (new Plane(interact2.transform.forward, interact2.GetColliderWorldCenter()).GetSide(position) && Mathf.Abs(Vector3.SignedAngle(-vector, interact2.transform.forward, Vector3.up)) <= interactShared.facingForwardMinAngle && this.CanInteractShowDialog(interact2, null) && (interact == null || interact2.colliderPriority))
						{
							interact = interact2;
						}
					}
					else if (this.CanInteractShowDialog(interact2, null) && (interact == null || interact2.colliderPriority))
					{
						interact = interact2;
					}
				}
			}
		}
		num = Physics.OverlapSphereNonAlloc(position + up, 0.01f, this.m_hCloseRangeColliders);
		for (int j = 0; j < num; j++)
		{
			Collider collider2 = this.m_hCloseRangeColliders[j];
			Interact interact3;
			if (this.m_hInteractColliderLookup.TryGetValue(collider2, out interact3) && interact3.IsActive() && interact3.trigger == Interact.TRIGGER.Pelvis && this.CanInteractShowDialog(interact3, null) && (interact == null || interact3.colliderPriority))
			{
				interact = interact3;
			}
		}
		if (bRudiInSameRoom)
		{
			Rudi rudi = SGFW.GameLogic.LevelLogic.GetRudi();
			Interact interact4 = ((rudi != null) ? rudi.GetInteract() : null);
			if (interact4 != null && interact4.IsActive())
			{
				Vector3 vector2 = rudi.GetCurrentPos() - position;
				if (vector2.magnitude < rudi.GetInteractRange() && Mathf.Abs(Vector3.SignedAngle(vector, SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector2), Vector3.up)) < 90f && this.CanInteractShowDialog(interact4, null))
				{
					interact = interact4;
				}
			}
		}
		return interact;
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x00033478 File Offset: 0x00031678
	public Interact GetAutoInteractInRange(Transform hLoreleiTransform, CharacterController hLoreleiController)
	{
		Vector3 position = hLoreleiTransform.position;
		Vector3 up = hLoreleiTransform.up;
		Interact interact = null;
		int num = Physics.OverlapCapsuleNonAlloc(position + hLoreleiController.center - up * hLoreleiController.height * 0.5f, position + hLoreleiController.center + up * hLoreleiController.height * 0.5f, hLoreleiController.radius, this.m_hCloseRangeColliders);
		for (int i = 0; i < num; i++)
		{
			Collider collider = this.m_hCloseRangeColliders[i];
			Interact interact2;
			if (this.m_hInteractColliderLookup.TryGetValue(collider, out interact2) && interact2.IsActive() && interact2.trigger == Interact.TRIGGER.CharacterController && this.CanInteractShowDialog(interact2, null) && (interact == null || interact2.colliderPriority))
			{
				interact = interact2;
			}
		}
		return interact;
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x00033555 File Offset: 0x00031755
	public bool IsInteractInProgress()
	{
		return this.m_hActiveInteract != null;
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x00033563 File Offset: 0x00031763
	public Interact GetActiveInteract()
	{
		return this.m_hActiveInteract;
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0003356B File Offset: 0x0003176B
	public UIElement_InteractScreen GetInteractScreen()
	{
		return this.m_hInteractScreen;
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x00033573 File Offset: 0x00031773
	public bool IsUseItemInteractPending(out InventoryItem hItem)
	{
		hItem = null;
		if (this.m_hPendingUseItemInteract != null)
		{
			hItem = this.m_hPendingUseRequiredItem;
			return true;
		}
		return false;
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x00033591 File Offset: 0x00031791
	public Interact GetPendingUseItemInteract()
	{
		return this.m_hPendingUseItemInteract;
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x0003359C File Offset: 0x0003179C
	public float GetActiveDialogSoundEffectVolume()
	{
		float num = 1f;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			num = dialog.fSoundEffectVolume;
			Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
			if (nTextMode != Interact.DIALOG.TEXTMODE.TextsAndOptions)
			{
				if (nTextMode == Interact.DIALOG.TEXTMODE.Subtitles)
				{
					if (this.m_nActiveDialogSubText < dialog.hSubtitles.Count && dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
					{
						num = dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.fSoundEffectVolume;
					}
				}
			}
			else if (this.m_nActiveDialogSubText < dialog.hTexts.Count && dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
			{
				num = dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.fSoundEffectVolume;
			}
		}
		return num;
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x00033688 File Offset: 0x00031888
	public float GetActiveDialogMusicVolume()
	{
		float num = 1f;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			num = dialog.fMusicVolume;
			Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
			if (nTextMode != Interact.DIALOG.TEXTMODE.TextsAndOptions)
			{
				if (nTextMode == Interact.DIALOG.TEXTMODE.Subtitles)
				{
					if (this.m_nActiveDialogSubText < dialog.hSubtitles.Count && dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
					{
						num = dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.fMusicVolume;
					}
				}
			}
			else if (this.m_nActiveDialogSubText < dialog.hTexts.Count && dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
			{
				num = dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.fMusicVolume;
			}
		}
		return num;
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x00033774 File Offset: 0x00031974
	public float GetActiveDialogSubTrackVolume()
	{
		float num = 1f;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			num = dialog.fSubTrackVolume;
			Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
			if (nTextMode != Interact.DIALOG.TEXTMODE.TextsAndOptions)
			{
				if (nTextMode == Interact.DIALOG.TEXTMODE.Subtitles)
				{
					if (this.m_nActiveDialogSubText < dialog.hSubtitles.Count && dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
					{
						num = dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.fSubTrackVolume;
					}
				}
			}
			else if (this.m_nActiveDialogSubText < dialog.hTexts.Count && dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
			{
				num = dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.fSubTrackVolume;
			}
		}
		return num;
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x00033860 File Offset: 0x00031A60
	public float GetActiveDialogBackgroundLoopVolume()
	{
		float num = 1f;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			num = dialog.fBackgroundLoopVolume;
			Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
			if (nTextMode != Interact.DIALOG.TEXTMODE.TextsAndOptions)
			{
				if (nTextMode == Interact.DIALOG.TEXTMODE.Subtitles)
				{
					if (this.m_nActiveDialogSubText < dialog.hSubtitles.Count && dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
					{
						num = dialog.hSubtitles[this.m_nActiveDialogSubText].hAudioMixOverride.fBackgroundLoopVolume;
					}
				}
			}
			else if (this.m_nActiveDialogSubText < dialog.hTexts.Count && dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.bUseOverride)
			{
				num = dialog.hTexts[this.m_nActiveDialogSubText].hAudioMixOverride.fBackgroundLoopVolume;
			}
		}
		return num;
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x0003394C File Offset: 0x00031B4C
	private DocumentAsset GetActiveDocumentAsset()
	{
		if (this.m_nActiveDialog != -1 && this.m_nActiveDialog < this.m_hDialogQueue.Count)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document && this.m_nActiveDialogSubText >= 0 && this.m_nActiveDialogSubText < dialog.hDocuments.Count)
			{
				Interact.DIALOGDOCUMENT dialogdocument = dialog.hDocuments[this.m_nActiveDialogSubText];
				if (dialogdocument.hDocumentAsset != null)
				{
					return dialogdocument.hDocumentAsset;
				}
			}
		}
		return null;
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x000339D4 File Offset: 0x00031BD4
	public MaterialProperties GetActiveDialogImage()
	{
		if (this.m_nActiveDialog != -1)
		{
			InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			bool flag = dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document;
			if (flag)
			{
				DocumentAsset activeDocumentAsset = this.GetActiveDocumentAsset();
				if (activeDocumentAsset != null && activeDocumentAsset.interactImage != null)
				{
					return activeDocumentAsset.interactImage;
				}
			}
			if (dialog.gameViewImage != null)
			{
				return dialog.gameViewImage;
			}
			FogSettings fogSettings = this.GetActiveDialogFog();
			if (fogSettings == null)
			{
				fogSettings = interactShared.interactFog;
			}
			if (fogSettings != null)
			{
				if (fogSettings.useRoomMaterialPropertiesAsClear)
				{
					if (this.m_hActiveDialogTeleportRoom != null)
					{
						return this.m_hActiveDialogTeleportRoom.backgroundMaterialProperties;
					}
					RoomParent currentRoom = this.m_hActiveInteract.GetCurrentRoom();
					if (currentRoom != null)
					{
						return currentRoom.backgroundMaterialProperties;
					}
				}
				else if (fogSettings.backgroundImage != null)
				{
					return fogSettings.backgroundImage;
				}
			}
			if (flag && interactShared.defaultDocumentInteractImage != null)
			{
				return interactShared.defaultDocumentInteractImage;
			}
		}
		return null;
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x00033ADF File Offset: 0x00031CDF
	public Interact.DIALOG GetActiveDialog()
	{
		if (this.m_nActiveDialog != -1)
		{
			return this.m_hDialogQueue[this.m_nActiveDialog];
		}
		return null;
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00033AFD File Offset: 0x00031CFD
	public int GetActiveDialogSelectedOption()
	{
		if (this.m_nActiveDialog != -1)
		{
			return this.m_nActiveDialogSelectedOption;
		}
		return -1;
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x00033B10 File Offset: 0x00031D10
	public FogSettings GetActiveDialogFog()
	{
		if (this.m_nActiveDialog != -1)
		{
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Document)
			{
				DocumentAsset activeDocumentAsset = this.GetActiveDocumentAsset();
				if (activeDocumentAsset.renderSettings != null)
				{
					return activeDocumentAsset.renderSettings;
				}
			}
			if (this.m_hActiveDialogFogOverride != null)
			{
				return this.m_hActiveDialogFogOverride;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].gameViewFog != null)
			{
				return this.m_hDialogQueue[this.m_nActiveDialog].gameViewFog;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Document && LevelConfig.Active.interactShared.defaultDocumentRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultDocumentRenderSettings;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Notebook && LevelConfig.Active.interactShared.defaultNotebookRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultNotebookRenderSettings;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Computer && LevelConfig.Active.interactShared.defaultComputerRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultComputerRenderSettings;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.PersonalHistory && LevelConfig.Active.interactShared.defaultPersonalHistoryRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultPersonalHistoryRenderSettings;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.PhotographicMemory && LevelConfig.Active.interactShared.defaultPhotographicMemoryRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultPersonalHistoryRenderSettings;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.AdventureGame && LevelConfig.Active.interactShared.defaultAdventureGameRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultAdventureGameRenderSettings;
			}
			if (this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Map && LevelConfig.Active.interactShared.defaultMapRenderSettings != null)
			{
				return LevelConfig.Active.interactShared.defaultMapRenderSettings;
			}
		}
		return null;
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x00033D27 File Offset: 0x00031F27
	private TransitionSettings GetRecentItemReceivedTransition()
	{
		if (this.m_hRecentInventoryItem != null && this.m_hRecentInventoryItem.itemReceivedOverrideTransition != null)
		{
			return this.m_hRecentInventoryItem.itemReceivedOverrideTransition;
		}
		return LevelConfig.Active.interactShared.inventoryReceiveTransition;
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x00033D60 File Offset: 0x00031F60
	private TransitionSettings GetRecentItemRemovedTransition()
	{
		if (this.m_hRecentInventoryItem != null && this.m_hRecentInventoryItem.itemRemovedOverrideTransition != null)
		{
			return this.m_hRecentInventoryItem.itemRemovedOverrideTransition;
		}
		return LevelConfig.Active.interactShared.inventoryRemoveTransition;
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x00033D9C File Offset: 0x00031F9C
	private TransitionSettings GetRecentItemTransition()
	{
		TransitionSettings recentItemReceivedTransition = this.GetRecentItemReceivedTransition();
		TransitionSettings recentItemRemovedTransition = this.GetRecentItemRemovedTransition();
		if (!(this.m_hInventory != null) || this.m_hInventory.GetRecentItemMode() != UIElement_Inventory.RecentItemMode.Removed)
		{
			return recentItemReceivedTransition;
		}
		return recentItemRemovedTransition;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x00033DDC File Offset: 0x00031FDC
	public TransitionSettings GetActiveDialogShowTransition(bool bEventsOnly = false)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			if (!bEventsOnly && dialog.nTextMode == Interact.DIALOG.TEXTMODE.Inventory && this.m_hRecentInventoryItem != null)
			{
				return this.GetRecentItemTransition();
			}
			if (dialog.gameViewShowTransition != null)
			{
				return dialog.gameViewShowTransition;
			}
			if (!bEventsOnly)
			{
				Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
				switch (nTextMode)
				{
				case Interact.DIALOG.TEXTMODE.Subtitles:
					return interactShared.subtitleShowTransition;
				case Interact.DIALOG.TEXTMODE.Cutscene:
				case Interact.DIALOG.TEXTMODE.MiniGame:
					break;
				case Interact.DIALOG.TEXTMODE.Inventory:
					return interactShared.inventoryShowTransition;
				case Interact.DIALOG.TEXTMODE.Document:
					return interactShared.documentShowTransition;
				case Interact.DIALOG.TEXTMODE.Notebook:
					return interactShared.notebookShowTransition;
				case Interact.DIALOG.TEXTMODE.Computer:
					return interactShared.computerShowTransition;
				case Interact.DIALOG.TEXTMODE.WordInput:
					return interactShared.wordInputShowTransition;
				case Interact.DIALOG.TEXTMODE.QuizInput:
					return interactShared.quizInputShowTransition;
				case Interact.DIALOG.TEXTMODE.PersonalHistory:
					return interactShared.personalHistoryShowTransition;
				case Interact.DIALOG.TEXTMODE.PhotographicMemory:
					return interactShared.photographicMemoryShowTransition;
				case Interact.DIALOG.TEXTMODE.AdventureGame:
					return interactShared.adventureGameShowTransition;
				case Interact.DIALOG.TEXTMODE.Map:
					return interactShared.mapShowTransition;
				default:
					if (nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
					{
						TransitionSettings transitionSettings;
						if (this.m_hContemplateMain != null && this.m_hContemplateMain.GetShowTransitionOverride(out transitionSettings))
						{
							return transitionSettings;
						}
						return interactShared.contemplateShowTransition;
					}
					break;
				}
				return interactShared.dialogTextShowTransition;
			}
		}
		return null;
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x00033F14 File Offset: 0x00032114
	public TransitionSettings GetActiveDialogHideTransition(bool bEventsOnly = false)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			if (dialog.gameViewHideTransition != null)
			{
				return dialog.gameViewHideTransition;
			}
			if (!bEventsOnly)
			{
				Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
				switch (nTextMode)
				{
				case Interact.DIALOG.TEXTMODE.Subtitles:
					return interactShared.subtitleHideTransition;
				case Interact.DIALOG.TEXTMODE.Cutscene:
				case Interact.DIALOG.TEXTMODE.MiniGame:
					break;
				case Interact.DIALOG.TEXTMODE.Inventory:
					return interactShared.inventoryHideTransition;
				case Interact.DIALOG.TEXTMODE.Document:
					return interactShared.documentHideTransition;
				case Interact.DIALOG.TEXTMODE.Notebook:
					return interactShared.notebookHideTransition;
				case Interact.DIALOG.TEXTMODE.Computer:
					return interactShared.computerHideTransition;
				case Interact.DIALOG.TEXTMODE.WordInput:
					return interactShared.wordInputHideTransition;
				case Interact.DIALOG.TEXTMODE.QuizInput:
					return interactShared.quizInputHideTransition;
				case Interact.DIALOG.TEXTMODE.PersonalHistory:
					return interactShared.personalHistoryHideTransition;
				case Interact.DIALOG.TEXTMODE.PhotographicMemory:
					return interactShared.photographicMemoryHideTransition;
				case Interact.DIALOG.TEXTMODE.AdventureGame:
					return interactShared.adventureGameHideTransition;
				case Interact.DIALOG.TEXTMODE.Map:
					return interactShared.mapHideTransition;
				default:
					if (nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
					{
						return interactShared.contemplateHideTransition;
					}
					break;
				}
				return interactShared.dialogTextHideTransition;
			}
		}
		return null;
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x0003400C File Offset: 0x0003220C
	public bool ApplyActiveDialogSubtitleCamera(float fDeltaTime, float fSmoothDeltaTime, SGGameCamera hLevelCamera)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (this.IsActiveDialogWithSubtitles() && this.m_hActiveSubtitleTargetTransform != null)
		{
			Vector3 vector = this.m_hActiveSubtitleTargetLookAtTransform.position;
			if (this.m_hActiveSubtitlePointOfInterestTransform != null)
			{
				vector = Vector3.Lerp(vector, this.m_hActiveSubtitlePointOfInterestTransform.position, this.m_fActiveSubtitlePointOfInterestScaler);
			}
			this.m_hActiveSubtitleCamera.ApplyCamera(fDeltaTime, fSmoothDeltaTime, hLevelCamera, this.m_hActiveSubtitleTargetTransform, vector);
			return true;
		}
		return false;
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x00034084 File Offset: 0x00032284
	public bool IsActiveDialogWithOptions()
	{
		return this.m_nActiveDialog != -1 && this.m_hActiveDialogOptions.Count > 0;
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x0003409F File Offset: 0x0003229F
	public bool IsActiveDialogWithSubtitles()
	{
		return this.m_nActiveDialog != -1 && this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Subtitles;
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x000340C8 File Offset: 0x000322C8
	public bool IsSubtitleDirectionalLightOverrideInProgress(out Vector3 vOverrideLightRotation)
	{
		if (this.IsActiveDialogWithSubtitles())
		{
			Interact.DIALOGSUBTITLE dialogsubtitle = this.m_hDialogQueue[this.m_nActiveDialog].hSubtitles[this.m_nActiveDialogSubText];
			vOverrideLightRotation = dialogsubtitle.vDirectionalLightOverrideRotation;
			return dialogsubtitle.bUseDirectionalLightOverride;
		}
		vOverrideLightRotation = Vector3.zero;
		return false;
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x00034120 File Offset: 0x00032320
	public bool IsSubtitleAlternateLightOverrideInProgress(out Quaternion qOverrideLightRotation)
	{
		if (this.IsActiveDialogWithSubtitles())
		{
			Interact.DIALOGSUBTITLE dialogsubtitle = this.m_hDialogQueue[this.m_nActiveDialog].hSubtitles[this.m_nActiveDialogSubText];
			qOverrideLightRotation = Quaternion.Euler(dialogsubtitle.vAlternateLightOverrideRotation);
			return dialogsubtitle.bUseAlternateLightOverride;
		}
		qOverrideLightRotation = Quaternion.identity;
		return false;
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x0003417B File Offset: 0x0003237B
	public bool IsComputerBlockingMenu()
	{
		return this.IsActiveDialogComputer() && this.m_hComputer != null && this.m_hComputer.IsLoadSaveDeleteInProgress();
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x000341A2 File Offset: 0x000323A2
	public bool IsActiveDialogComputer()
	{
		return this.m_nActiveDialog != -1 && this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Computer;
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x000341C8 File Offset: 0x000323C8
	public bool IsActiveDialogContemplate()
	{
		return this.m_nActiveDialog != -1 && this.m_hDialogQueue[this.m_nActiveDialog].nTextMode == Interact.DIALOG.TEXTMODE.Contemplate;
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x000341F2 File Offset: 0x000323F2
	public bool IsActiveDialogComplete()
	{
		return this.m_nActiveDialog != -1 && this.m_bTextTransitionComplete && (this.m_hActiveDialogOptions.Count == 0 || (this.m_bActiveDialogOptionConfirmed && this.m_fTimeSinceOptionConfirmed > this.m_fOptionConfirmFadeDuration));
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0003422E File Offset: 0x0003242E
	public bool IsEventsOnlyInteract()
	{
		return this.m_hActiveInteract != null && this.m_nActiveDialog != -1 && this.IsDialogEventsOnly(this.m_hDialogQueue[this.m_nActiveDialog], false);
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00034264 File Offset: 0x00032464
	private bool IsDialogEventsOnly(Interact.DIALOG hDialog, bool bPredict)
	{
		bool flag = false;
		if (hDialog != null)
		{
			switch (hDialog.nTextMode)
			{
			case Interact.DIALOG.TEXTMODE.TextsAndOptions:
				if (!bPredict)
				{
					flag = this.m_hInteractScreen.GetHeaderText().Length == 0 && this.m_fTextCustomDuration <= 0f && this.m_hActiveDialogOptions.Count == 0;
				}
				else
				{
					flag = true;
					int num = 0;
					int num2 = num;
					while (num2 < hDialog.hTexts.Count && hDialog.hTexts[num2].bTextIsConsumed)
					{
						num++;
						num2++;
					}
					if (hDialog.hTexts.Count > num)
					{
						Interact.DIALOGTEXT dialogtext = hDialog.hTexts[num];
						if (dialogtext.bUseCustomDuration && dialogtext.fCustomDuration > 0f)
						{
							flag = false;
						}
						else if (dialogtext.bUseOptions)
						{
							for (int i = 0; i < dialogtext.hOptions.Count; i++)
							{
								Interact.DIALOGOPTION dialogoption = dialogtext.hOptions[i];
								if ((!(dialogoption.sText == "[INTERACT]") || !(FuzzyGameState.LoreleiState.l_hLastInteractInRange == null)) && (!dialogoption.bConsumeOption || !dialogoption.bOptionIsConsumed) && dialogoption.IsRequiredFulfilled(this))
								{
									flag = false;
									break;
								}
							}
						}
						if (flag)
						{
							if (dialogtext.sText.Length > 0)
							{
								flag = false;
							}
							else
							{
								for (int j = 0; j < dialogtext.hAlternateTexts.Count; j++)
								{
									if (dialogtext.hAlternateTexts[j].Length > 0)
									{
										flag = false;
									}
								}
							}
						}
					}
				}
				break;
			case Interact.DIALOG.TEXTMODE.Subtitles:
				flag = hDialog.hSubtitles.Count == 0;
				break;
			case Interact.DIALOG.TEXTMODE.Cutscene:
				flag = hDialog.hCutscene == null || hDialog.hCutscene.hAsset == null;
				break;
			case Interact.DIALOG.TEXTMODE.Document:
				flag = hDialog.hDocuments.Count == 0;
				break;
			}
		}
		return flag;
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x00034448 File Offset: 0x00032648
	public bool GetInteractRequiredItems(Interact hInteract, ref List<InventoryItem> hRequiredItems)
	{
		hRequiredItems.Clear();
		if (hInteract != null)
		{
			for (int i = 0; i < hInteract.hDialogs.Count; i++)
			{
				Interact.DIALOG dialog = hInteract.hDialogs[i];
				if (dialog.hRequiredItem != null && this.CanInteractShowDialog(hInteract, dialog.hRequiredItem))
				{
					hRequiredItems.Add(dialog.hRequiredItem);
				}
			}
			return hRequiredItems.Count > 0;
		}
		return false;
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x000344C0 File Offset: 0x000326C0
	public bool GetInteractAlternateInfoString(Interact hInteract, out string sAlternateInfo)
	{
		if (hInteract != null)
		{
			for (int i = 0; i < hInteract.alternateInfoStrings.Count; i++)
			{
				Interact.AlternateInfoString alternateInfoString = hInteract.alternateInfoStrings[i];
				if (alternateInfoString.condition.IsConditionFulfilled(this.m_hCurrentFlags, this.m_hCurrentItems))
				{
					sAlternateInfo = alternateInfoString.infoString;
					return true;
				}
			}
		}
		sAlternateInfo = string.Empty;
		return false;
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x00034524 File Offset: 0x00032724
	public bool CanInteractShowDialog(Interact hInteract, InventoryItem hUsedItem = null)
	{
		return this.PredictShowDialog(hInteract, hUsedItem) != null;
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x00034534 File Offset: 0x00032734
	public bool CanInteractShowDialog(Interact hInteract, out bool bIsEventsOnly, InventoryItem hUsedItem = null)
	{
		Interact.DIALOG dialog = this.PredictShowDialog(hInteract, hUsedItem);
		if (dialog != null)
		{
			bIsEventsOnly = this.IsDialogEventsOnly(dialog, true);
			return true;
		}
		bIsEventsOnly = false;
		return false;
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00034560 File Offset: 0x00032760
	private Interact.DIALOG PredictShowDialog(Interact hInteract, InventoryItem hUsedItem = null)
	{
		if (hInteract != null)
		{
			Interact.DialogRequestFlags dialogRequestFlags = hInteract.GetTotalRequestFlags();
			dialogRequestFlags &= (Interact.DialogRequestFlags)(-2);
			for (int i = 0; i < hInteract.hDialogs.Count; i++)
			{
				Interact.DIALOG dialog = hInteract.hDialogs[i];
				if (dialogRequestFlags == Interact.DialogRequestFlags.None || (dialog.m_nRuntimeRequestFlags & dialogRequestFlags) != Interact.DialogRequestFlags.None)
				{
					bool flag = false;
					if (hUsedItem != null)
					{
						if (hUsedItem != dialog.hRequiredItem)
						{
							flag = true;
						}
						if ((dialog.m_nRuntimeRequestFlags & Interact.DialogRequestFlags.RequestedInventoryWantsReturn) != Interact.DialogRequestFlags.None)
						{
							flag = false;
							if (dialog.hRequiredItem != null && hUsedItem != dialog.hRequiredItem)
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						if (dialog.HasRequirements())
						{
							bool flag2 = !dialog.bDialogIsConsumed;
							if (dialog.hRequiredItem != null)
							{
								if (hUsedItem != dialog.hRequiredItem)
								{
									flag2 = false;
								}
								else if (this.IsDollarItem(hUsedItem) && this.m_nItemDollarCount < dialog.nRequiredItemAmount)
								{
									flag2 = false;
								}
							}
							if (!this.CheckConditions(dialog.hRequiredFlags, dialog.hRequiredRooms, dialog.hRequiredInteracts, dialog.hBlockingFlags))
							{
								flag2 = false;
							}
							if (flag2)
							{
								return dialog;
							}
						}
						else if (!dialog.bDialogIsConsumed)
						{
							return dialog;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x0003468C File Offset: 0x0003288C
	public void ShowDialog(Interact hInteract, string sJumpToDialog, bool bOptionKeepSelection)
	{
		this.m_hEventQueue.Clear();
		this.m_hDialogQueue.Clear();
		this.m_bEventChangedFlags = false;
		this.m_nActiveDialog = -1;
		this.m_nActiveDialogSubText = 0;
		this.m_fTimeSinceDialogChange = float.MaxValue;
		this.m_hLastSubTextEvents.Clear();
		this.m_hActiveDialogOptions.Clear();
		this.m_nActiveDialogSelectedOption = -1;
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_hActiveDialogFogOverride = null;
		this.m_hActiveDialogTeleportRoom = null;
		this.m_fActiveSubtitleDuration = -1f;
		this.m_hActiveSubtitleCamera.Clear();
		this.m_hActiveSubtitleTargetTransform = null;
		this.m_hActiveSubtitleTargetLookAtTransform = null;
		this.m_fActiveSubtitlePointOfInterestScaler = 0f;
		this.m_hActiveSubtitlePointOfInterestTransform = null;
		bool bPendingUseItemHasComputerTarget = this.m_bPendingUseItemHasComputerTarget;
		this.m_bPendingUseItemHasComputerTarget = false;
		if (hInteract.hDialogs.Count > 0)
		{
			this.m_hActiveInteract = hInteract;
			this.m_hActiveInteract.OnInteractBegin(bOptionKeepSelection);
			if (this.m_hActiveInteract == this.m_hPendingUseItemInteract)
			{
				int num;
				this.ProcessDialogQueue(this.m_hPendingUseRequiredItem, out num);
				if (this.m_hInventory != null && this.m_hPendingUseRequiredItem != null)
				{
					ItemCollector itemCollector = this.m_hActiveInteract.GetItemCollector();
					if (this.IsDollarItem(this.m_hPendingUseRequiredItem))
					{
						if (itemCollector != null && itemCollector.item == this.m_hPendingUseRequiredItem)
						{
							int num2;
							itemCollector.CollectItems(this.m_nItemDollarCount, out num2);
							this.m_nItemDollarCount = num2;
						}
						else
						{
							this.m_nItemDollarCount -= num;
						}
						if (this.m_nItemDollarCount == 0 && this.m_hCurrentItems.Remove(this.m_hPendingUseRequiredItem))
						{
							SGFW.GameLogic.LevelLogic.OnInventoryItemRemoved(this.m_hPendingUseRequiredItem);
						}
					}
					else if (itemCollector != null && itemCollector.item == this.m_hPendingUseRequiredItem)
					{
						itemCollector.CollectItem();
						if (this.m_hCurrentItems.Remove(this.m_hPendingUseRequiredItem))
						{
							SGFW.GameLogic.LevelLogic.OnInventoryItemRemoved(this.m_hPendingUseRequiredItem);
						}
					}
					else if (bPendingUseItemHasComputerTarget && this.m_hDialogQueue.Count > 0 && this.m_hDialogQueue[0].nTextMode == Interact.DIALOG.TEXTMODE.Computer)
					{
						this.m_hPendingComputerDiscItem = this.m_hPendingUseRequiredItem;
					}
				}
				if (this.m_hActiveInteract.OnRequiredItemCallback != null)
				{
					this.m_hActiveInteract.OnRequiredItemCallback(this.m_hPendingUseRequiredItem);
				}
			}
			else
			{
				int num3;
				this.ProcessDialogQueue(null, out num3);
			}
			this.ProcessBackgroundLoops(true);
			this.m_hGameUI.SetCategoryVisible("Interact_", true);
			if (sJumpToDialog.Length > 0)
			{
				if (!this.GotoDialog(sJumpToDialog))
				{
					this.HideDialog(true);
				}
			}
			else if (!this.ShowNextDialogInternal(false))
			{
				this.HideDialog(true);
			}
		}
		this.m_hPendingUseItemInteract = null;
		this.m_hPendingUseRequiredItem = null;
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00034948 File Offset: 0x00032B48
	private void ProcessDialogQueue(InventoryItem hUsedItem, out int nItemAmount)
	{
		nItemAmount = 0;
		List<int> l_hIntList = SGHelpers.SharedLists.l_hIntList;
		l_hIntList.Clear();
		Interact.DialogRequestFlags dialogRequestFlags = this.m_hActiveInteract.GetTotalRequestFlags();
		dialogRequestFlags &= (Interact.DialogRequestFlags)(-2);
		for (int i = 0; i < this.m_hActiveInteract.hDialogs.Count; i++)
		{
			Interact.DIALOG dialog = this.m_hActiveInteract.hDialogs[i];
			if (!dialog.bDialogIsConsumed && (dialogRequestFlags == Interact.DialogRequestFlags.None || (dialog.m_nRuntimeRequestFlags & dialogRequestFlags) != Interact.DialogRequestFlags.None))
			{
				bool flag = false;
				if (hUsedItem != null)
				{
					if (hUsedItem != dialog.hRequiredItem)
					{
						flag = true;
					}
					if ((dialog.m_nRuntimeRequestFlags & Interact.DialogRequestFlags.RequestedInventoryWantsReturn) != Interact.DialogRequestFlags.None)
					{
						flag = false;
						if (dialog.hRequiredItem != null && hUsedItem != dialog.hRequiredItem)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					if (dialog.HasRequirements())
					{
						if ((dialog.hRequiredItem == null || hUsedItem == dialog.hRequiredItem) && dialog.IsRequiredFulfilled(this))
						{
							if (this.m_hDialogQueue.Count == 0 && dialog.hRequiredItem != null)
							{
								nItemAmount = dialog.nRequiredItemAmount;
							}
							this.m_hDialogQueue.Add(dialog);
						}
					}
					else
					{
						l_hIntList.Add(i);
					}
				}
			}
		}
		if (this.m_hDialogQueue.Count == 0 && l_hIntList.Count > 0)
		{
			this.m_hDialogQueue.Add(this.m_hActiveInteract.hDialogs[l_hIntList[0]]);
		}
		l_hIntList.Clear();
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x00034AB4 File Offset: 0x00032CB4
	public bool IsLastDialogInQueue()
	{
		int num = -1;
		for (int i = 0; i < this.m_hEventQueue.Count; i++)
		{
			Interact.EVENT @event = this.m_hEventQueue[i];
			if (@event.nType == Interact.EVENT.TYPE.GotoDialog)
			{
				num = @event.nUserData;
			}
		}
		return num == -1 && this.m_nActiveDialog + 1 >= this.m_hDialogQueue.Count;
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00034B18 File Offset: 0x00032D18
	private void ResetBeforeNextDialog()
	{
		this.m_hLastSubTextEvents.Clear();
		this.m_hActiveDialogOptions.Clear();
		this.m_nActiveDialogSelectedOption = -1;
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_hActiveDialogFogOverride = null;
		this.m_fActiveSubtitleDuration = -1f;
		this.m_hActiveSubtitleCamera.Clear();
		this.m_hActiveSubtitleTargetTransform = null;
		this.m_hActiveSubtitleTargetLookAtTransform = null;
		this.m_fActiveSubtitlePointOfInterestScaler = 0f;
		this.m_hActiveSubtitlePointOfInterestTransform = null;
		this.m_bTextTransitionComplete = false;
		this.m_fTextCustomDuration = -1f;
		this.m_fTimeSinceTextChange = float.MaxValue;
		this.m_fTimeSinceOptionChange = float.MaxValue;
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
		if (this.m_hActiveInteract != null)
		{
			this.m_hActiveInteract.ResetPosers();
		}
		if (this.m_hInteractSubtitle != null)
		{
			this.m_hInteractSubtitle.SetVisible(false);
			this.m_hInteractSubtitle.SetTextPresetOverride(null);
		}
		if (this.m_hInventory != null)
		{
			this.m_hInventory.SetVisible(false);
		}
		if (this.m_hWordInput != null)
		{
			this.m_hWordInput.SetVisible(false);
		}
		if (this.m_hQuizInput != null)
		{
			this.m_hQuizInput.SetVisible(false);
		}
		if (this.m_hInteractDocument != null)
		{
			this.m_hInteractDocument.SetVisible(false);
		}
		if (this.m_hContemplateMain != null)
		{
			this.m_hContemplateMain.SetVisible(false);
		}
		if (this.m_hNotebook != null)
		{
			this.m_hNotebook.SetVisible(false);
		}
		if (this.m_hComputer != null)
		{
			this.m_hComputer.SetVisible(false);
		}
		if (this.m_hMiniGame != null)
		{
			this.m_hMiniGame.SetVisible(false);
		}
		if (this.m_hPhotographicMemory != null)
		{
			this.m_hPhotographicMemory.SetVisible(false);
		}
		this.ShowNavigationElements(InteractHandler.NavigationElement.None);
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.SetVisible(false);
			this.m_hInteractScreen.Clear();
			this.m_hInteractScreen.SetTextPresetOverride(null);
		}
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x00034D24 File Offset: 0x00032F24
	private bool OnActiveDialogShowNextText(Interact.DIALOG hActiveDialog)
	{
		bool flag = false;
		Interact.DIALOG.TEXTMODE nTextMode = hActiveDialog.nTextMode;
		if (nTextMode != Interact.DIALOG.TEXTMODE.TextsAndOptions)
		{
			if (nTextMode != Interact.DIALOG.TEXTMODE.Subtitles)
			{
				if (nTextMode != Interact.DIALOG.TEXTMODE.Contemplate)
				{
					return flag;
				}
			}
			else
			{
				int num = this.m_nActiveDialogSubText;
				while (num < hActiveDialog.hSubtitles.Count && hActiveDialog.hSubtitles[num].bTextIsConsumed)
				{
					this.m_nActiveDialogSubText++;
					num++;
				}
				if (hActiveDialog.hSubtitles.Count > this.m_nActiveDialogSubText)
				{
					flag = true;
					if (hActiveDialog.hSubtitles[this.m_nActiveDialogSubText].bConsumeText)
					{
						hActiveDialog.hSubtitles[this.m_nActiveDialogSubText].bTextIsConsumed = true;
						bool flag2 = true;
						for (int i = 0; i < hActiveDialog.hSubtitles.Count; i++)
						{
							if (!hActiveDialog.hSubtitles[i].bTextIsConsumed)
							{
								flag2 = false;
							}
						}
						if (flag2)
						{
							hActiveDialog.bDialogIsConsumed = true;
						}
					}
					this.SetDialogSubtitle(hActiveDialog, hActiveDialog.hSubtitles[this.m_nActiveDialogSubText]);
					return flag;
				}
				return flag;
			}
		}
		int num2 = this.m_nActiveDialogSubText;
		while (num2 < hActiveDialog.hTexts.Count && hActiveDialog.hTexts[num2].bTextIsConsumed)
		{
			this.m_nActiveDialogSubText++;
			num2++;
		}
		if (hActiveDialog.hTexts.Count > this.m_nActiveDialogSubText)
		{
			flag = true;
			if (hActiveDialog.hTexts[this.m_nActiveDialogSubText].bConsumeText)
			{
				hActiveDialog.hTexts[this.m_nActiveDialogSubText].bTextIsConsumed = true;
				bool flag3 = true;
				for (int j = 0; j < hActiveDialog.hTexts.Count; j++)
				{
					if (!hActiveDialog.hTexts[j].bTextIsConsumed)
					{
						flag3 = false;
					}
				}
				if (flag3)
				{
					hActiveDialog.bDialogIsConsumed = true;
				}
			}
			this.SetDialogText(hActiveDialog, hActiveDialog.hTexts[this.m_nActiveDialogSubText]);
		}
		return flag;
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x00034F0C File Offset: 0x0003310C
	private void ProcessDialogTextMode(Interact.DIALOG hActiveDialog)
	{
		if (this.m_hInteractScreen != null)
		{
			Interact.DIALOG.TEXTSANDOPTIONSMODE textsandoptionsmode = Interact.DIALOG.TEXTSANDOPTIONSMODE.None;
			Interact.DIALOG.TEXTANDOPTIONSPRINTMODE textandoptionsprintmode = Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.Instant;
			if (hActiveDialog.nTextMode == Interact.DIALOG.TEXTMODE.TextsAndOptions)
			{
				textsandoptionsmode = hActiveDialog.nTextAndOptionsMode;
				textandoptionsprintmode = hActiveDialog.nPrintMode;
			}
			this.m_hInteractScreen.SetTextAndOptionsMode(textsandoptionsmode);
			this.m_hInteractScreen.SetTextAndOptionsPrintMode(textandoptionsprintmode);
		}
		hActiveDialog.m_nRuntimeRequestFlags &= (Interact.DialogRequestFlags)(-5);
		Interact.DIALOG.TEXTMODE nTextMode = hActiveDialog.nTextMode;
		switch (nTextMode)
		{
		case Interact.DIALOG.TEXTMODE.TextsAndOptions:
		case Interact.DIALOG.TEXTMODE.Subtitles:
			this.OnActiveDialogShowNextText(hActiveDialog);
			return;
		case Interact.DIALOG.TEXTMODE.Cutscene:
			if (!this.IsAutoSkipEnabled())
			{
				CutsceneAsset nextCutscene = hActiveDialog.hCutscene.GetNextCutscene();
				if (nextCutscene != null)
				{
					Transform transform = ((hActiveDialog.hCutscene.hParentTransform != null) ? hActiveDialog.hCutscene.hParentTransform : this.m_hActiveInteract.transform);
					Vector3 vector = transform.TransformPoint(hActiveDialog.hCutscene.vPosition);
					Quaternion quaternion = transform.rotation * Quaternion.Euler(hActiveDialog.hCutscene.vRotation);
					int num = hActiveDialog.hCutscene.nCameraVariationID - 1;
					SGFW.GameLogic.LevelLogic.OnHierarchyBecomeVisible(transform);
					CutsceneHandler.StartCutsceneFlags startCutsceneFlags = CutsceneHandler.StartCutsceneFlags.None;
					if (this.IsMemoryCutscene())
					{
						startCutsceneFlags |= CutsceneHandler.StartCutsceneFlags.SkipEnabled;
					}
					this.m_nRunningCutsceneHandle = CutsceneHandler.Instance.StartCutscene(nextCutscene, vector, quaternion, num, startCutsceneFlags, null, -1, Cutscene.FrameToTime(hActiveDialog.hCutscene.nStartFrame));
					hActiveDialog.hCutscene.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					return;
				}
			}
			break;
		case Interact.DIALOG.TEXTMODE.Inventory:
			if (this.m_hInventory != null)
			{
				this.m_hInventory.SetVisible(true);
				this.m_hInventory.OnShowInventory();
				if (!SGFW.GameLogic.LevelLogic.IsContemplateInProgress())
				{
					this.m_hInventory.SetCurrentMode(UIElement_Inventory.InventoryMode.Use);
					return;
				}
				if (hActiveDialog.sDesc == "InstallSoftwareInventory")
				{
					this.m_hInventory.SetCurrentMode(UIElement_Inventory.InventoryMode.Use);
					return;
				}
				this.m_hInventory.SetCurrentMode(UIElement_Inventory.InventoryMode.Inspect);
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.Document:
		{
			bool flag = true;
			for (int i = 0; i < hActiveDialog.hDocuments.Count; i++)
			{
				DocumentAsset hDocumentAsset = hActiveDialog.hDocuments[i].hDocumentAsset;
				if (hDocumentAsset != null)
				{
					hDocumentAsset.manualScrollStart = 0f;
					if (flag && !this.m_hActiveInteract.doNotRememberDocuments)
					{
						this.OnViewDocument(hDocumentAsset);
					}
					flag = false;
				}
			}
			if (!this.IsAutoSkipEnabled())
			{
				hActiveDialog.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			this.SetDialogDocument(hActiveDialog, hActiveDialog.hDocuments[this.m_nActiveDialogSubText]);
			return;
		}
		case Interact.DIALOG.TEXTMODE.Notebook:
		case Interact.DIALOG.TEXTMODE.PersonalHistory:
			if (this.m_hNotebook != null)
			{
				this.m_hNotebook.SetVisible(true);
				Interact.DIALOG.TEXTMODE nTextMode2 = hActiveDialog.nTextMode;
				if (nTextMode2 == Interact.DIALOG.TEXTMODE.Notebook)
				{
					this.m_hNotebook.OnOpenNotebook(UIElement_Notebook.Mode.Notebook);
					return;
				}
				if (nTextMode2 != Interact.DIALOG.TEXTMODE.PersonalHistory)
				{
					return;
				}
				this.m_hNotebook.OnOpenNotebook(UIElement_Notebook.Mode.PersonalHistory);
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.Computer:
			if (this.m_hComputer != null)
			{
				hActiveDialog.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_hComputer.SetVisible(true);
				UIElement_Computer.ComputerMenu computerMenu = UIElement_Computer.ComputerMenu.Initial;
				if (this.m_hPendingComputerDiscItem != null && this.m_hPendingComputerDiscItem.IsComputerDisc())
				{
					computerMenu = UIElement_Computer.ComputerMenu.SelectDiscFile;
				}
				this.m_hComputer.OnShow(computerMenu, this.m_hPendingComputerDiscItem);
				if (this.m_hLastLoreleiComputerTransform != null && FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
				{
					Transform transform2 = FuzzyGameState.LoreleiState.l_hLoreleiInstance.transform;
					this.m_hLastLoreleiComputerTransform.SetPositionAndRotation(transform2.position, transform2.rotation);
					RoomParent.SetRoomParentResolve(this.m_hLastLoreleiComputerTransform, FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom);
				}
				this.m_hPendingComputerDiscItem = null;
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.MiniGame:
			if (hActiveDialog.hMiniGame.hInterface != null)
			{
				hActiveDialog.hMiniGame.hInterface.OnActivate();
			}
			if (this.m_hMiniGame != null)
			{
				this.m_hMiniGame.SetVisible(true);
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.WordInput:
			if (this.m_hWordInput != null)
			{
				this.m_hWordInput.OnShow();
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.QuizInput:
			if (this.m_hQuizInput != null)
			{
				this.m_hQuizInput.OnShow(hActiveDialog.nQuizInputMode);
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.PhotographicMemory:
			if (this.m_hPhotographicMemory != null)
			{
				this.m_hPhotographicMemory.SetVisible(true);
				this.m_hPhotographicMemory.OnShow((hActiveDialog.m_nRuntimeRequestFlags & Interact.DialogRequestFlags.RequestedMemoryWantsReturn) == Interact.DialogRequestFlags.None);
				hActiveDialog.m_nRuntimeRequestFlags &= (Interact.DialogRequestFlags)(-3);
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.AdventureGame:
			if (this.m_hAdventureLogic != null && hActiveDialog.hAdventureGame != null && hActiveDialog.hAdventureGame.hScenario != null)
			{
				hActiveDialog.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_hAdventureLogic.OnShow(hActiveDialog.hAdventureGame.hScenario);
				return;
			}
			break;
		case Interact.DIALOG.TEXTMODE.Map:
			if (this.m_hMapLogic != null && hActiveDialog.hMap != null && hActiveDialog.hMap.hMap != null)
			{
				hActiveDialog.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_hMapLogic.OnShowMap(hActiveDialog.hMap.hMap);
				this.OnViewMap(hActiveDialog.hMap.hMap);
			}
			break;
		default:
		{
			if (nTextMode != Interact.DIALOG.TEXTMODE.Contemplate)
			{
				return;
			}
			CutsceneAsset nextCutscene2 = hActiveDialog.hCutscene.GetNextCutscene();
			if (nextCutscene2 != null)
			{
				Transform transform3 = ((hActiveDialog.hCutscene.hParentTransform != null) ? hActiveDialog.hCutscene.hParentTransform : this.m_hActiveInteract.transform);
				Vector3 vector2 = transform3.TransformPoint(hActiveDialog.hCutscene.vPosition);
				Quaternion quaternion2 = transform3.rotation * Quaternion.Euler(hActiveDialog.hCutscene.vRotation);
				int num2 = hActiveDialog.hCutscene.nCameraVariationID - 1;
				SGFW.GameLogic.LevelLogic.OnHierarchyBecomeVisible(transform3);
				this.m_nRunningCutsceneHandle = CutsceneHandler.Instance.StartCutscene(nextCutscene2, vector2, quaternion2, num2, CutsceneHandler.StartCutsceneFlags.None, null, -1, -1f);
				hActiveDialog.hCutscene.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			this.OnActiveDialogShowNextText(hActiveDialog);
			return;
		}
		}
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x000355CC File Offset: 0x000337CC
	private bool ShowNextDialogInternal(bool bHideRequest = false)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (bHideRequest)
		{
			this.ProcessHideEvents();
			if (this.ProcessGotoDialogEvents(this.m_hEventQueue))
			{
				return true;
			}
		}
		if (this.m_nActiveDialog + 1 < this.m_hDialogQueue.Count)
		{
			levelLogic.ProcessInteractEvents(this.m_hActiveInteract, this.m_bEventChangedFlags, this.m_hEventQueue);
			if (this.m_nActiveDialog >= 0 && this.m_hActiveInteract.OnInteractDialogHideCallback != null)
			{
				this.m_hActiveInteract.OnInteractDialogHideCallback(this.m_hActiveInteract, this.m_hDialogQueue[this.m_nActiveDialog]);
			}
			this.m_nActiveDialog++;
			this.m_nActiveDialogSubText = 0;
			this.m_fTimeSinceDialogChange = 0f;
			if (this.m_hInteractScreen != null)
			{
				this.m_hInteractScreen.SetCurrentInteractScreenTime(this.m_fTimeSinceDialogChange);
			}
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			if (dialog.hTexts.Count > 0 || dialog.hSubtitles.Count > 0 || dialog.hDocuments.Count > 0 || dialog.hCutscene != null)
			{
				this.ResetBeforeNextDialog();
				if (dialog.bConsumeDialog)
				{
					dialog.bDialogIsConsumed = true;
				}
				this.PredictTeleportRoom(dialog.GetCurrentEvents(false), ref this.m_hActiveDialogTeleportRoom);
				using (SGScopedTempList<Interact.EVENT> sgscopedTempList = new SGScopedTempList<Interact.EVENT>(dialog.GetCurrentEvents(true)))
				{
					this.ProcessEarlyEvents(sgscopedTempList);
					this.ProcessDialogTextMode(dialog);
					this.m_bEventChangedFlags = false;
					this.QueueEvents(sgscopedTempList, false);
					this.ProcessBackgroundLoops(false);
				}
				if (this.m_hActiveInteract.OnInteractDialogShowCallback != null)
				{
					this.m_hActiveInteract.OnInteractDialogShowCallback(this.m_hActiveInteract, dialog);
				}
				return true;
			}
			this.HideDialog(true);
		}
		return false;
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x000357A4 File Offset: 0x000339A4
	private void OnViewDocument(DocumentAsset hDocumentAsset)
	{
		if (this.m_hContemplateLogic != null)
		{
			hDocumentAsset = this.GetDocumentInstanceWithRemapping(hDocumentAsset);
			if (hDocumentAsset.canRemember && this.m_hContemplateLogic.OnMemoryTriggered(hDocumentAsset))
			{
				this.OnMemoryAdded(hDocumentAsset, -1f);
			}
		}
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x000357DF File Offset: 0x000339DF
	private void OnViewMap(FuzzyMap hMap)
	{
		if (this.m_hContemplateLogic != null && this.m_hContemplateLogic.OnMemoryTriggered(hMap))
		{
			this.OnMemoryAdded(hMap, -1f);
		}
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x00035809 File Offset: 0x00033A09
	private void OnMemoryAdded(global::UnityEngine.Object hObject, float fCustomDelay = -1f)
	{
		SGFW.GameLogic.LevelLogic.GetLevelUI().QueueMemoryPopup(ContemplateLogic.Instance.config.GetMemoryPopupText(), fCustomDelay);
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x0003582F File Offset: 0x00033A2F
	private void OnMemoryReplaced(global::UnityEngine.Object hObject)
	{
		SGFW.GameLogic.LevelLogic.GetLevelUI().QueueMemoryPopup(ContemplateLogic.Instance.config.GetMemoryReplacedText(), -1f);
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x0003585C File Offset: 0x00033A5C
	private void QueueFollowingTexts(Interact.DIALOGOPTION hOption, FogSettings hGameViewFog, TransitionSettings hNextTransition)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.ProcessInteractEvents(this.m_hActiveInteract, this.m_bEventChangedFlags, this.m_hEventQueue);
		float activeDialogMusicVolume = this.GetActiveDialogMusicVolume();
		float activeDialogSubTrackVolume = this.GetActiveDialogSubTrackVolume();
		float activeDialogSoundEffectVolume = this.GetActiveDialogSoundEffectVolume();
		float activeDialogBackgroundLoopVolume = this.GetActiveDialogBackgroundLoopVolume();
		Interact.DIALOG dialog = new Interact.DIALOG();
		this.m_hDialogQueue.Clear();
		this.m_hDialogQueue.Add(dialog);
		this.m_nActiveDialog = 0;
		this.m_nActiveDialogSubText = 0;
		this.m_fTimeSinceDialogChange = 0f;
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.SetCurrentInteractScreenTime(this.m_fTimeSinceDialogChange);
		}
		this.ResetBeforeNextDialog();
		for (int i = 0; i < hOption.hFollowingTexts.Count; i++)
		{
			Interact.DIALOGTEXT dialogtext = new Interact.DIALOGTEXT();
			dialogtext.sText = hOption.hFollowingTexts[i];
			dialogtext.hGameViewFog = hGameViewFog;
			dialogtext.hGameViewTransition = hNextTransition;
			dialog.hTexts.Add(dialogtext);
			dialog.fMusicVolume = activeDialogMusicVolume;
			dialog.fSubTrackVolume = activeDialogSubTrackVolume;
			dialog.fSoundEffectVolume = activeDialogSoundEffectVolume;
			dialog.fBackgroundLoopVolume = activeDialogBackgroundLoopVolume;
			if (this.m_nActiveBackgroundLoopSound != -1)
			{
				dialog.hBackgroundLoopOverride.CopyFrom(this.m_hBackgroundLoopSounds[this.m_nActiveBackgroundLoopSound].hLoopSound);
			}
		}
		this.m_hLastSubTextEvents.AddRange(hOption.GetCurrentEvents(true));
		this.SetDialogText(dialog, dialog.hTexts[this.m_nActiveDialogSubText]);
		this.m_bEventChangedFlags = false;
		if (hNextTransition == null)
		{
			hNextTransition = LevelConfig.Active.interactShared.dialogTextShowTransition;
		}
		levelLogic.SetGameViewTransition(hNextTransition, FuzzyTransition.TransitionType.Interact, 0f);
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00035A04 File Offset: 0x00033C04
	public void ProcessUseItem(InventoryItem hItem, Interact hTargetInteract)
	{
		this.m_bPendingUseItemHasComputerTarget = false;
		if (hItem == null)
		{
			return;
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		Interact interact;
		hItem.GetInteract(out interact);
		if (this.CanInteractShowDialog(hTargetInteract, hItem))
		{
			this.m_hPendingUseRequiredItem = hItem;
			this.m_hPendingUseItemInteract = hTargetInteract;
			this.m_bPendingUseItemHasComputerTarget = levelLogic.IsInsertDiscInteract(this.m_hActiveInteract);
			return;
		}
		if (this.CanInteractShowDialog(interact, null))
		{
			this.m_hPendingUseRequiredItem = null;
			this.m_hPendingUseItemInteract = interact;
			this.m_bPendingUseItemHasComputerTarget = levelLogic.IsInsertDiscInteract(this.m_hActiveInteract);
		}
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x00035A8C File Offset: 0x00033C8C
	private bool GotoDialog(string sDesc)
	{
		if (this.m_hActiveInteract != null)
		{
			for (int i = 0; i < this.m_hActiveInteract.hDialogs.Count; i++)
			{
				if (!(this.m_hActiveInteract.hDialogs[i].sDesc != sDesc))
				{
					return this.GotoDialog(i);
				}
			}
		}
		return false;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x00035AEC File Offset: 0x00033CEC
	private bool GotoDialog(int nGotoDialog)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (nGotoDialog != -1)
		{
			levelLogic.ProcessInteractEvents(this.m_hActiveInteract, this.m_bEventChangedFlags, this.m_hEventQueue);
			if (this.m_nActiveDialog >= 0 && this.m_hActiveInteract.OnInteractDialogHideCallback != null)
			{
				this.m_hActiveInteract.OnInteractDialogHideCallback(this.m_hActiveInteract, this.m_hDialogQueue[this.m_nActiveDialog]);
			}
			Interact.DIALOG dialog = this.m_hActiveInteract.hDialogs[nGotoDialog];
			if (!(dialog.hRequiredItem != null) && !dialog.bDialogIsConsumed && dialog.IsRequiredFulfilled(this) && (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Inventory || dialog.nTextMode == Interact.DIALOG.TEXTMODE.Notebook || dialog.nTextMode == Interact.DIALOG.TEXTMODE.Computer || dialog.nTextMode == Interact.DIALOG.TEXTMODE.MiniGame || dialog.nTextMode == Interact.DIALOG.TEXTMODE.WordInput || dialog.nTextMode == Interact.DIALOG.TEXTMODE.QuizInput || dialog.nTextMode == Interact.DIALOG.TEXTMODE.PersonalHistory || dialog.nTextMode == Interact.DIALOG.TEXTMODE.PhotographicMemory || dialog.nTextMode == Interact.DIALOG.TEXTMODE.AdventureGame || dialog.nTextMode == Interact.DIALOG.TEXTMODE.Map || dialog.hTexts.Count > 0 || dialog.hSubtitles.Count > 0 || dialog.hDocuments.Count > 0 || dialog.hCutscene != null))
			{
				this.m_hDialogQueue.Clear();
				this.m_hDialogQueue.Add(dialog);
				this.m_nActiveDialog = 0;
				this.m_nActiveDialogSubText = 0;
				this.m_fTimeSinceDialogChange = 0f;
				if (this.m_hInteractScreen != null)
				{
					this.m_hInteractScreen.SetCurrentInteractScreenTime(this.m_fTimeSinceDialogChange);
				}
				this.ResetBeforeNextDialog();
				if (dialog.bConsumeDialog)
				{
					dialog.bDialogIsConsumed = true;
				}
				this.PredictTeleportRoom(dialog.GetCurrentEvents(false), ref this.m_hActiveDialogTeleportRoom);
				using (SGScopedTempList<Interact.EVENT> sgscopedTempList = new SGScopedTempList<Interact.EVENT>(dialog.GetCurrentEvents(true)))
				{
					this.ProcessEarlyEvents(sgscopedTempList);
					this.ProcessDialogTextMode(dialog);
					this.m_bEventChangedFlags = false;
					this.QueueEvents(sgscopedTempList, false);
					this.ProcessBackgroundLoops(false);
				}
				if (this.m_hActiveInteract.OnInteractDialogShowCallback != null)
				{
					this.m_hActiveInteract.OnInteractDialogShowCallback(this.m_hActiveInteract, dialog);
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x00035D30 File Offset: 0x00033F30
	private bool ProcessGotoDialogEvents(List<Interact.EVENT> hEvents)
	{
		int num = -1;
		for (int i = hEvents.Count - 1; i >= 0; i--)
		{
			Interact.EVENT @event = hEvents[i];
			if (@event.nType == Interact.EVENT.TYPE.GotoDialog)
			{
				num = @event.nUserData;
				hEvents.RemoveAt(i);
			}
		}
		return this.GotoDialog(num);
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x00035D7C File Offset: 0x00033F7C
	public bool ShowNextDialogText(out bool bDialogChange, out TransitionSettings hNextTransition)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		bDialogChange = false;
		hNextTransition = null;
		if (this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			if (this.m_hActiveDialogOptions.Count > 0 && this.m_nActiveDialogSelectedOption != -1 && this.ProcessGotoDialogEvents(this.m_hEventQueue))
			{
				bDialogChange = true;
				return true;
			}
			this.m_nActiveDialogSubText++;
			Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
			switch (nTextMode)
			{
			case Interact.DIALOG.TEXTMODE.TextsAndOptions:
				if (this.OnActiveDialogShowNextText(dialog))
				{
					Interact.DIALOGTEXT dialogtext = dialog.hTexts[this.m_nActiveDialogSubText];
					if (dialogtext.hGameViewTransition != null)
					{
						hNextTransition = dialogtext.hGameViewTransition;
					}
					else
					{
						hNextTransition = interactShared.dialogTextShowTransition;
					}
					return true;
				}
				if (this.m_hLastSubTextEvents.Count > 0)
				{
					this.QueueEvents(this.m_hLastSubTextEvents, true);
				}
				break;
			case Interact.DIALOG.TEXTMODE.Subtitles:
				if (this.OnActiveDialogShowNextText(dialog))
				{
					Interact.DIALOGSUBTITLE dialogsubtitle = dialog.hSubtitles[this.m_nActiveDialogSubText];
					if (dialogsubtitle.hGameViewTransition != null)
					{
						hNextTransition = dialogsubtitle.hGameViewTransition;
					}
					else
					{
						hNextTransition = interactShared.subtitleShowTransition;
					}
					return true;
				}
				break;
			case Interact.DIALOG.TEXTMODE.Cutscene:
			case Interact.DIALOG.TEXTMODE.Inventory:
				break;
			case Interact.DIALOG.TEXTMODE.Document:
				if (dialog.hDocuments.Count > this.m_nActiveDialogSubText)
				{
					Interact.DIALOGDOCUMENT dialogdocument = dialog.hDocuments[this.m_nActiveDialogSubText];
					this.SetDialogDocument(dialog, dialogdocument);
					if (dialogdocument.hGameViewTransition != null)
					{
						hNextTransition = dialogdocument.hGameViewTransition;
					}
					else
					{
						hNextTransition = interactShared.documentShowTransition;
					}
					return true;
				}
				break;
			default:
				if (nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
				{
					this.OnActiveDialogShowNextText(dialog);
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00035F1C File Offset: 0x0003411C
	private void PredictTeleportRoom(List<Interact.EVENT> hEvents, ref RoomParent hTeleportRoom)
	{
		for (int i = 0; i < hEvents.Count; i++)
		{
			if (hEvents[i].nType == Interact.EVENT.TYPE.TeleportLorelei && !(hEvents[i].hObject == null))
			{
				hTeleportRoom = RoomParent.ResolveRoomParent(hEvents[i].hObject.transform);
				return;
			}
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x00035F76 File Offset: 0x00034176
	public void SetPhoneBookName(string sName)
	{
		this.m_sPhoneBookName = sName;
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00035F80 File Offset: 0x00034180
	public static bool CheckTextTag(char cFirstTagCharacter, string sText, int nStringIndex, string sCheckTag, ref string sTagOut)
	{
		int length = sText.Length;
		if (SGTextProcessing.InternalTagCompare(sText, nStringIndex, length, sCheckTag, sCheckTag.Length))
		{
			sTagOut = sCheckTag;
			return true;
		}
		return false;
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00035FAC File Offset: 0x000341AC
	public static bool ResolveTextTag(char cFirstTagCharacter, string sText, int nStringIndex, out string sTag)
	{
		sTag = string.Empty;
		return InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[Room]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[PHONEBOOKNAME]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[Amount]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAILORDER]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[BOLTNUMBER]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CLOCKPUZZLE]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[HAUSMEISTER]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[ESPRESSOCLUB]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LORENZO_DATE]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[RENATE_DATE]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[RENZO_DATE]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LORELEI_DATE]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LUNAR_DATE01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LUNAR_DATE02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LUNAR_DATE03]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LUNAR_DATE04]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[LUNAR_DATE05]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_03]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_04]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_05]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_06]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_02_07]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_03]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_04]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_05]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_06]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_07]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_08]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_09]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[MAPTUBE_HINT_05_10]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION03]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION04]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION05]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION06]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVEDIRECTION07]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVE_FIRST_DIR]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CAVE_THEN_DIR]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_UP01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_UP02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_DOWN01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_DOWN02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_LEFT01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_LEFT02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_RIGHT01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[CONSOLE01_RIGHT02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[ADVENTURERUNE01]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[ADVENTURERUNE02]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[ADVENTURERUNE03]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[ADVENTURERUNE04]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[ADVENTURERUNE05]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[PLAYTIME]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[TRUTHRECOVERY]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[DOLLARSFOUND]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[SHORTCUT_TOTAL]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[SHORTCUT_COMPLETED]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[QUIZ_QUESTION]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[QUIZ_TOTAL]", ref sTag) || InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, "[QUIZ_COMPLETED]", ref sTag) || (WordInputLogic.IsInitiated && WordInputLogic.Instance.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, ref sTag)) || (QuizInputLogic.IsInitiated && QuizInputLogic.Instance.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, ref sTag)) || (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, ref sTag)) || InteractHandler.DollarTagsLookup.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, ref sTag) || PosterPuzzle.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, ref sTag);
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x000364B8 File Offset: 0x000346B8
	public bool GetTextTagContent(string sTag, out string sContent)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(sTag);
		if (num <= 1412634962U)
		{
			if (num <= 339558894U)
			{
				if (num <= 147999757U)
				{
					if (num <= 80491923U)
					{
						if (num <= 79903543U)
						{
							if (num != 64826924U)
							{
								if (num == 79903543U)
								{
									if (sTag == "[MAPTUBE_HINT_02_02]")
									{
										sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_02);
										return true;
									}
								}
							}
							else if (sTag == "[CAVEDIRECTION03]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection03);
								return true;
							}
						}
						else if (num != 80344828U)
						{
							if (num == 80491923U)
							{
								if (sTag == "[MAPTUBE_HINT_02_06]")
								{
									sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_06);
									return true;
								}
							}
						}
						else if (sTag == "[MAPTUBE_HINT_02_01]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_01);
							return true;
						}
					}
					else if (num <= 131790305U)
					{
						if (num != 81036376U)
						{
							if (num == 131790305U)
							{
								if (sTag == "[CAVEDIRECTION02]")
								{
									sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection02);
									return true;
								}
							}
						}
						else if (sTag == "[MAPTUBE_HINT_02_05]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_05);
							return true;
						}
					}
					else if (num != 132481853U)
					{
						if (num == 147999757U)
						{
							if (sTag == "[MAPTUBE_HINT_02_04]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_04);
								return true;
							}
						}
					}
					else if (sTag == "[CAVEDIRECTION06]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection06);
						return true;
					}
				}
				else if (num <= 238632783U)
				{
					if (num <= 186637662U)
					{
						if (num != 151624123U)
						{
							if (num == 186637662U)
							{
								if (sTag == "[CONSOLE01_RIGHT02]")
								{
									sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint08);
									return true;
								}
							}
						}
						else if (sTag == "[LUNAR_DATE01]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LunarDate01);
							return true;
						}
					}
					else if (num != 218293314U)
					{
						if (num == 238632783U)
						{
							if (sTag == "[BOLTNUMBER]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveBoltNumberText(this.GetActiveDocumentAsset());
								return true;
							}
						}
					}
					else if (sTag == "[LUNAR_DATE04]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LunarDate04);
						return true;
					}
				}
				else if (num <= 338426061U)
				{
					if (num != 271462680U)
					{
						if (num == 338426061U)
						{
							if (sTag == "[MAPTUBE_HINT_05_09]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_09);
								return true;
							}
						}
					}
					else if (sTag == "[MAPTUBE_HINT_05_08]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_08);
						return true;
					}
				}
				else if (num != 339117609U)
				{
					if (num == 339558894U)
					{
						if (sTag == "[MAPTUBE_HINT_05_02]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_02);
							return true;
						}
					}
				}
				else if (sTag == "[MAPTUBE_HINT_05_05]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_05);
					return true;
				}
			}
			else if (num <= 1198529605U)
			{
				if (num <= 1103389882U)
				{
					if (num <= 538536863U)
					{
						if (num != 339705989U)
						{
							if (num == 538536863U)
							{
								if (sTag == "[TRUTHRECOVERY]")
								{
									sContent = ProgressHandler.Instance.GetProgressAsString();
									return true;
								}
							}
						}
						else if (sTag == "[MAPTUBE_HINT_05_01]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_01);
							return true;
						}
					}
					else if (num != 746857025U)
					{
						if (num == 1103389882U)
						{
							if (sTag == "[CONSOLE01_UP01]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint01);
								return true;
							}
						}
					}
					else if (sTag == "[CONSOLE01_LEFT02]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint06);
						return true;
					}
				}
				else if (num <= 1181483246U)
				{
					if (num != 1103536977U)
					{
						if (num == 1181483246U)
						{
							if (sTag == "[CONSOLE01_DOWN02]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint04);
								return true;
							}
						}
					}
					else if (sTag == "[CONSOLE01_UP02]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint02);
						return true;
					}
				}
				else if (num != 1181630341U)
				{
					if (num == 1198529605U)
					{
						if (sTag == "[QUIZ_TOTAL]")
						{
							if (QuizInputLogic.IsInitiated)
							{
								sContent = QuizInputLogic.Instance.GetQuestionTotalString();
								return true;
							}
						}
					}
				}
				else if (sTag == "[CONSOLE01_DOWN01]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint03);
					return true;
				}
			}
			else if (num <= 1345377391U)
			{
				if (num <= 1221517110U)
				{
					if (num != 1220928730U)
					{
						if (num == 1221517110U)
						{
							if (sTag == "[MAPTUBE_HINT_02_07]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_07);
								return true;
							}
						}
					}
					else if (sTag == "[MAPTUBE_HINT_02_03]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint02_03);
						return true;
					}
				}
				else if (num != 1327566503U)
				{
					if (num == 1345377391U)
					{
						if (sTag == "[MAPTUBE_HINT_05_07]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_07);
							return true;
						}
					}
				}
				else if (sTag == "[LORENZO_DATE]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LorenzoDate);
					return true;
				}
			}
			else if (num <= 1346068939U)
			{
				if (num != 1345921844U)
				{
					if (num == 1346068939U)
					{
						if (sTag == "[MAPTUBE_HINT_05_03]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_03);
							return true;
						}
					}
				}
				else if (sTag == "[MAPTUBE_HINT_05_04]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_04);
					return true;
				}
			}
			else if (num != 1380879333U)
			{
				if (num == 1412634962U)
				{
					if (sTag == "[MAPTUBE_HINT_05_06]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_06);
						return true;
					}
				}
			}
			else if (sTag == "[CAVE_FIRST_DIR]")
			{
				sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveFirstDir);
				return true;
			}
		}
		else if (num <= 3240168195U)
		{
			if (num <= 2161065596U)
			{
				if (num <= 1838240264U)
				{
					if (num <= 1820374378U)
					{
						if (num != 1639884524U)
						{
							if (num == 1820374378U)
							{
								if (sTag == "[CONSOLE01_LEFT01]")
								{
									sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint05);
									return true;
								}
							}
						}
						else if (sTag == "[Room]")
						{
							Interact.DIALOG activeDialog = this.GetActiveDialog();
							if (activeDialog != null)
							{
								sContent = this.GetFirstTeleportRoomName(activeDialog.GetCurrentEvents(false));
								if (!string.IsNullOrEmpty(sContent))
								{
									return true;
								}
							}
							if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null)
							{
								sContent = FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomName();
								return true;
							}
						}
					}
					else if (num != 1826592450U)
					{
						if (num == 1838240264U)
						{
							if (sTag == "[PLAYTIME]")
							{
								sContent = SGFW.GameLogic.LevelLogic.GetPlayTimeString();
								return true;
							}
						}
					}
					else if (sTag == "[DOLLARSFOUND]")
					{
						sContent = this.GetDollarsFound();
						return true;
					}
				}
				else if (num <= 2018525668U)
				{
					if (num != 1868840674U)
					{
						if (num == 2018525668U)
						{
							if (sTag == "[SHORTCUT_TOTAL]")
							{
								sContent = SGFW.GameLogic.LevelLogic.GetBoltLogicTotalString();
								return true;
							}
						}
					}
					else if (sTag == "[MAILORDER]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MailOrder);
						return true;
					}
				}
				else if (num != 2086747232U)
				{
					if (num == 2161065596U)
					{
						if (sTag == "[QUIZ_COMPLETED]")
						{
							if (QuizInputLogic.IsInitiated)
							{
								sContent = QuizInputLogic.Instance.GetQuestionCompletedString();
								return true;
							}
						}
					}
				}
				else if (sTag == "[RENZO_DATE]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.RenzoDate);
					return true;
				}
			}
			else if (num <= 2918306643U)
			{
				if (num <= 2179250065U)
				{
					if (num != 2170519625U)
					{
						if (num == 2179250065U)
						{
							if (sTag == "[Amount]")
							{
								sContent = "0";
								if (this.m_nAquiredAmount != 0)
								{
									int nAquiredAmount = this.m_nAquiredAmount;
									if (nAquiredAmount <= 10)
									{
										if (nAquiredAmount == 1)
										{
											sContent = "1";
											return true;
										}
										if (nAquiredAmount == 5)
										{
											sContent = "5";
											return true;
										}
										if (nAquiredAmount == 10)
										{
											sContent = "10";
											return true;
										}
									}
									else if (nAquiredAmount <= 50)
									{
										if (nAquiredAmount == 20)
										{
											sContent = "20";
											return true;
										}
										if (nAquiredAmount == 50)
										{
											sContent = "50";
											return true;
										}
									}
									else
									{
										if (nAquiredAmount == 100)
										{
											sContent = "100";
											return true;
										}
										if (nAquiredAmount == 1000)
										{
											sContent = "1000";
											return true;
										}
									}
									sContent = this.m_nAquiredAmount.ToString();
								}
								return true;
							}
						}
					}
					else if (sTag == "[ESPRESSOCLUB]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.EspressoClub);
						return true;
					}
				}
				else if (num != 2903232076U)
				{
					if (num == 2918306643U)
					{
						if (sTag == "[QUIZ_QUESTION]")
						{
							string text;
							if (QuizInputLogic.IsInitiated && QuizInputLogic.Instance.GetQuestionText(this.m_hActiveInteract, out text))
							{
								sContent = text;
								return true;
							}
						}
					}
				}
				else if (sTag == "[ADVENTURERUNE01]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.AdventureRune01);
					return true;
				}
			}
			else if (num <= 3184183481U)
			{
				if (num != 2970887005U)
				{
					if (num == 3184183481U)
					{
						if (sTag == "[RENATE_DATE]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.RenateDate);
							return true;
						}
					}
				}
				else if (sTag == "[ADVENTURERUNE04]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.AdventureRune04);
					return true;
				}
			}
			else if (num != 3194059589U)
			{
				if (num == 3240168195U)
				{
					if (sTag == "[PHONEBOOKNAME]")
					{
						sContent = this.m_sPhoneBookName;
						return true;
					}
				}
			}
			else if (sTag == "[HAUSMEISTER]")
			{
				sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.Hausmeister);
				return true;
			}
		}
		else if (num <= 3407984437U)
		{
			if (num <= 3352842890U)
			{
				if (num <= 3286718152U)
				{
					if (num != 3286276867U)
					{
						if (num == 3286718152U)
						{
							if (sTag == "[CAVEDIRECTION07]")
							{
								sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection07);
								return true;
							}
						}
					}
					else if (sTag == "[CAVEDIRECTION04]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection04);
						return true;
					}
				}
				else if (num != 3327738052U)
				{
					if (num == 3352842890U)
					{
						if (sTag == "[CAVEDIRECTION01]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection01);
							return true;
						}
					}
				}
				else if (sTag == "[LORELEI_DATE]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LoreleiDate);
					return true;
				}
			}
			else if (num <= 3372235423U)
			{
				if (num != 3353534438U)
				{
					if (num == 3372235423U)
					{
						if (sTag == "[LUNAR_DATE05]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LunarDate05);
							return true;
						}
					}
				}
				else if (sTag == "[CAVEDIRECTION05]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveDirection05);
					return true;
				}
			}
			else if (num != 3373368256U)
			{
				if (num == 3407984437U)
				{
					if (sTag == "[CONSOLE01_RIGHT01]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.ConsoleControllerHint07);
						return true;
					}
				}
			}
			else if (sTag == "[LUNAR_DATE02]")
			{
				sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LunarDate02);
				return true;
			}
		}
		else if (num <= 3604802523U)
		{
			if (num <= 3519712870U)
			{
				if (num != 3440331637U)
				{
					if (num == 3519712870U)
					{
						if (sTag == "[CAVE_THEN_DIR]")
						{
							sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.CaveThenDir);
							return true;
						}
					}
				}
				else if (sTag == "[LUNAR_DATE03]")
				{
					sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.LunarDate03);
					return true;
				}
			}
			else if (num != 3539804295U)
			{
				if (num == 3604802523U)
				{
					if (sTag == "[MAPTUBE_HINT_01]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint01);
						return true;
					}
				}
			}
			else if (sTag == "[CLOCKPUZZLE]")
			{
				sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.GrandFatherClock);
				return true;
			}
		}
		else if (num <= 3798835003U)
		{
			if (num != 3633448521U)
			{
				if (num == 3798835003U)
				{
					if (sTag == "[MAPTUBE_HINT_05_10]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.MapTubeHint05_10);
						return true;
					}
				}
			}
			else if (sTag == "[SHORTCUT_COMPLETED]")
			{
				sContent = SGFW.GameLogic.LevelLogic.GetBoltLogicCompletedString();
				return true;
			}
		}
		else if (num != 3976558407U)
		{
			if (num != 3977691240U)
			{
				if (num == 4043815978U)
				{
					if (sTag == "[ADVENTURERUNE03]")
					{
						sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.AdventureRune03);
						return true;
					}
				}
			}
			else if (sTag == "[ADVENTURERUNE05]")
			{
				sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.AdventureRune05);
				return true;
			}
		}
		else if (sTag == "[ADVENTURERUNE02]")
		{
			sContent = SGFW.GameLogic.LevelLogic.ResolveGameplayText(FuzzyLogic.GameplayTextID.AdventureRune02);
			return true;
		}
		sContent = string.Empty;
		return (WordInputLogic.IsInitiated && WordInputLogic.Instance.ResolveTag(sTag, ref sContent)) || (QuizInputLogic.IsInitiated && QuizInputLogic.Instance.ResolveTag(sTag, ref sContent)) || (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.ResolveTag(sTag, ref sContent)) || InteractHandler.DollarTagsLookup.ResolveTag(sTag, ref sContent) || PosterPuzzle.ResolveTag(sTag, ref sContent);
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x000374E8 File Offset: 0x000356E8
	public bool IsImageGlyphBlocked(SGImageGlyph hImageGlyph)
	{
		if (hImageGlyph != null)
		{
			if (!string.IsNullOrEmpty(hImageGlyph.requiredFlag) && !this.HasFlag(hImageGlyph.requiredFlag))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(hImageGlyph.blockingFlag) && this.HasFlag(hImageGlyph.blockingFlag))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x0003753C File Offset: 0x0003573C
	private string GetFirstTeleportRoomName(List<Interact.EVENT> hEvents)
	{
		string text = string.Empty;
		int i = 0;
		while (i < hEvents.Count)
		{
			if (hEvents[i].nType == Interact.EVENT.TYPE.TeleportLorelei && !(hEvents[i].hObject == null))
			{
				RoomParent roomParent = RoomParent.ResolveRoomParent(hEvents[i].hObject.transform);
				if (roomParent != null)
				{
					text = roomParent.GetRoomName();
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		return text;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x000375B0 File Offset: 0x000357B0
	private void SetDialogText(Interact.DIALOG hActiveDialog, Interact.DIALOGTEXT hDialogText)
	{
		this.m_fTimeSinceTextChange = 0f;
		if (hDialogText.bUseCustomDuration)
		{
			this.m_fTextCustomDuration = (this.IsAutoSkipEnabled() ? 0.001f : hDialogText.fCustomDuration);
		}
		else
		{
			this.m_fTextCustomDuration = -1f;
		}
		this.m_bTextTransitionComplete = false;
		this.m_bTextTransitionFirstFrame = true;
		string nextText = hDialogText.GetNextText();
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
		this.m_fOptionConfirmFadeDuration = LevelConfig.Active.interactShared.dialogOptionConfirmFadeTime;
		this.m_hActiveDialogFogOverride = hDialogText.hGameViewFog;
		if (this.m_hInteractSubtitle != null)
		{
			this.m_hInteractSubtitle.SetVisible(false);
		}
		if (this.m_hInteractDocument != null)
		{
			this.m_hInteractDocument.SetVisible(false);
		}
		if (this.m_hContemplateMain != null)
		{
			this.m_hContemplateMain.SetVisible(hActiveDialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate);
		}
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.SetHeader(nextText);
			this.m_hInteractScreen.SetVisible(true);
			this.m_hInteractScreen.SetAnimationOffset(Vector2.zero);
			this.m_hInteractScreen.SetTextPresetOverride(hActiveDialog.textPreset);
			this.m_hInteractScreen.SetTimeSinceTextChange(this.m_fTimeSinceTextChange);
		}
		this.m_hActiveDialogOptions.Clear();
		if (hDialogText.bUseOptions)
		{
			if (hDialogText.fSelectedOptionCustomFade > 0f)
			{
				this.m_fOptionConfirmFadeDuration = hDialogText.fSelectedOptionCustomFade;
			}
			for (int i = 0; i < hDialogText.hOptions.Count; i++)
			{
				Interact.DIALOGOPTION dialogoption = hDialogText.hOptions[i];
				if ((!(dialogoption.sText == "[INTERACT]") || !(FuzzyGameState.LoreleiState.l_hLastInteractInRange == null)) && (!dialogoption.bConsumeOption || !dialogoption.bOptionIsConsumed))
				{
					if (dialogoption.IsRequiredFulfilled(this))
					{
						this.m_hActiveDialogOptions.Add(dialogoption);
					}
					if (dialogoption.nRequiredDollars > 0)
					{
						SGFW.GameLogic.LevelLogic.GetLevelUI().ShowEconomyPopup(this.m_nItemDollarCount, false);
					}
				}
			}
		}
		if (this.m_hActiveDialogOptions.Count > 0)
		{
			this.m_fTimeSinceOptionChange = 0f;
			int count = this.m_hActiveDialogOptions.Count;
			this.m_nActiveDialogSelectedOption = Mathf.Clamp(hDialogText.nLastSelectedOption, 0, count - 1);
			if (this.m_hInteractScreen != null)
			{
				this.m_hInteractScreen.SetNumOptions(count);
				for (int j = 0; j < count; j++)
				{
					Interact.DIALOGOPTION dialogoption2 = this.m_hActiveDialogOptions[j];
					this.m_hInteractScreen.SetAlphaScaler(0f);
					if (!dialogoption2.bUseImage && (!dialogoption2.bUseDocumentTitleAsText || dialogoption2.hTitleDocument == null))
					{
						this.m_hInteractScreen.SetOption(j, dialogoption2.sText);
					}
					else if (dialogoption2.bUseImage)
					{
						if (dialogoption2.hImage != null)
						{
							this.m_hInteractScreen.SetOption(j, dialogoption2.hImage, dialogoption2.vImageSize);
						}
						else if (dialogoption2.hSpriteSheet != null)
						{
							this.m_hInteractScreen.SetOption(j, dialogoption2.hSpriteSheet, dialogoption2.nSpriteIndex, dialogoption2.vImageSize);
						}
					}
					else if (dialogoption2.bUseDocumentTitleAsText)
					{
						this.m_hInteractScreen.SetOption(j, dialogoption2.hTitleDocument);
					}
				}
			}
		}
		else
		{
			this.m_nActiveDialogSelectedOption = -1;
			if (this.m_hInteractScreen != null)
			{
				this.m_hInteractScreen.SetNumOptions(0);
			}
		}
		if (!this.IsAutoSkipEnabled())
		{
			hDialogText.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x00037958 File Offset: 0x00035B58
	private void SetDialogSubtitle(Interact.DIALOG hActiveDialog, Interact.DIALOGSUBTITLE hDialogSubtitle)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		Lorelei lorelei = levelLogic.GetLorelei();
		if (hDialogSubtitle.bUseDuration)
		{
			this.m_fActiveSubtitleDuration = (this.IsAutoSkipEnabled() ? 0.001f : hDialogSubtitle.fDuration);
		}
		else
		{
			this.m_fActiveSubtitleDuration = -1f;
		}
		this.m_hActiveSubtitleCamera.OnActivate(hDialogSubtitle);
		this.m_hActiveSubtitleTargetTransform = null;
		this.m_hActiveDialogFogOverride = hDialogSubtitle.hGameViewFog;
		List<Poser> posersInHierarchy = this.m_hActiveInteract.GetPosersInHierarchy();
		for (int i = 0; i < posersInHierarchy.Count; i++)
		{
			Poser poser = posersInHierarchy[i];
			if (poser.gameObject.activeInHierarchy)
			{
				poser.OnActivateHierarchy();
				Poser.REQUESTHEADER requestheader;
				if (Poser.GetRequestHeader(poser.poserID, hDialogSubtitle.hPoserEvents, out requestheader))
				{
					poser.RequestPoseOverride(requestheader.sStateName, requestheader.sExpressionName);
					if (string.Compare(requestheader.sStateName, InteractHandler.POSE_DANCE_ANIMSTATE) == 0 && this.m_nActiveBackgroundLoopSound != -1)
					{
						float overlapLoopRelativeTime = this.m_hBackgroundLoopSounds[this.m_nActiveBackgroundLoopSound].hLoopSound.GetOverlapLoopRelativeTime();
						poser.RequestPosePlaybackOffset(overlapLoopRelativeTime);
					}
				}
				else
				{
					poser.ResumeInitialPose();
				}
			}
		}
		switch (hDialogSubtitle.nLookAtTarget)
		{
		case Interact.DIALOGSUBTITLE.TARGET.Lorelei:
		{
			Poser poser2 = this.m_hActiveInteract.GetPoser(Poser.ID.Lorelei);
			if (poser2 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser2.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser2.GetHeadTransform();
			}
			break;
		}
		case Interact.DIALOGSUBTITLE.TARGET.Renzo:
		{
			Poser poser3 = this.m_hActiveInteract.GetPoser(Poser.ID.Renzo);
			if (poser3 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser3.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser3.GetHeadTransform();
			}
			break;
		}
		case Interact.DIALOGSUBTITLE.TARGET.Renate:
		{
			Poser poser4 = this.m_hActiveInteract.GetPoser(Poser.ID.Renate);
			if (poser4 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser4.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser4.GetHeadTransform();
			}
			break;
		}
		case Interact.DIALOGSUBTITLE.TARGET.Lorenzo:
		{
			Poser poser5 = this.m_hActiveInteract.GetPoser(Poser.ID.Lorenzo);
			if (poser5 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser5.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser5.GetHeadTransform();
			}
			break;
		}
		case Interact.DIALOGSUBTITLE.TARGET.Custom:
			if (hDialogSubtitle.hLookAtTransform != null)
			{
				this.m_hActiveSubtitleTargetTransform = hDialogSubtitle.hLookAtTransform;
				this.m_hActiveSubtitleTargetLookAtTransform = this.m_hActiveSubtitleTargetTransform;
				if (LevelConfig.Active.gameplaySettings.useRoomCulling)
				{
					RoomParent componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(hDialogSubtitle.hLookAtTransform);
					if (componentInParent != null)
					{
						levelLogic.ProcessRoomCulling(componentInParent, true);
					}
				}
			}
			break;
		case Interact.DIALOGSUBTITLE.TARGET.Rudi:
		{
			Poser poser6 = this.m_hActiveInteract.GetPoser(Poser.ID.Rudi);
			if (poser6 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser6.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser6.GetTransform();
			}
			break;
		}
		case Interact.DIALOGSUBTITLE.TARGET.LoreleiOld:
		{
			Poser poser7 = this.m_hActiveInteract.GetPoser(Poser.ID.LoreleiOld);
			if (poser7 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser7.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser7.GetHeadTransform();
			}
			break;
		}
		case Interact.DIALOGSUBTITLE.TARGET.OwlGirl:
		{
			Poser poser8 = this.m_hActiveInteract.GetPoser(Poser.ID.OwlGirl);
			if (poser8 != null)
			{
				this.m_hActiveSubtitleTargetTransform = poser8.GetTransform();
				this.m_hActiveSubtitleTargetLookAtTransform = poser8.GetHeadTransform();
			}
			break;
		}
		}
		if (hDialogSubtitle.hPointOfInterest != null)
		{
			this.m_hActiveSubtitlePointOfInterestTransform = hDialogSubtitle.hPointOfInterest;
			this.m_fActiveSubtitlePointOfInterestScaler = hDialogSubtitle.fPointOfInterestScaler;
		}
		float num;
		float num2;
		float num3;
		if (this.m_hActiveSubtitleCamera.GetSnapRelativeValues(out num, out num2, out num3))
		{
			Vector3 vector = this.m_hActiveInteract.transform.position;
			vector += this.m_hActiveInteract.transform.right * num;
			vector.y = lorelei.GetCurrentPos().y;
			vector += this.m_hActiveInteract.transform.forward * num2;
			Transform transform = ((this.m_hActiveSubtitleTargetTransform != null) ? this.m_hActiveSubtitleTargetTransform : this.m_hActiveInteract.transform);
			Quaternion quaternion = Quaternion.LookRotation(SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, transform.position - vector), Vector3.up) * Quaternion.Euler(0f, num3, 0f);
			lorelei.SetCharacterPositionAndRotation(vector, quaternion);
		}
		if (this.m_hInteractSubtitle != null)
		{
			this.m_hInteractSubtitle.SetVisible(true);
			this.m_hInteractSubtitle.SetText(hDialogSubtitle.GetNextText());
			this.m_hInteractSubtitle.SetTextPresetOverride(hActiveDialog.textPreset);
			switch (hActiveDialog.nPrintMode)
			{
			case Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.Instant:
				this.m_hInteractSubtitle.SetPrintMode(UIElement_SGText.PrintMode.Instant);
				break;
			case Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.PrintCharacterByCharacter:
				this.m_hInteractSubtitle.SetPrintMode(UIElement_SGText.PrintMode.PrintCharacterByCharacter);
				break;
			case Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.PrintLineByLine:
				this.m_hInteractSubtitle.SetPrintMode(UIElement_SGText.PrintMode.PrintLineByLine);
				break;
			}
		}
		this.m_fTimeSinceTextChange = 0f;
		this.m_hInteractSubtitle.SetPrintModeTime(this.m_fTimeSinceTextChange);
		this.m_fTextCustomDuration = -1f;
		this.m_bTextTransitionComplete = false;
		this.m_bTextTransitionFirstFrame = true;
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
		this.m_hActiveDialogOptions.Clear();
		this.m_nActiveDialogSelectedOption = -1;
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.Clear();
		}
		if (!this.IsAutoSkipEnabled())
		{
			hDialogSubtitle.hBeginSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		levelLogic.QueueSnapProjectionMatrix();
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00037ED4 File Offset: 0x000360D4
	public void SetDialogDocument(Interact.DIALOG hActiveDialog, Interact.DIALOGDOCUMENT hDocument)
	{
		this.m_fTimeSinceTextChange = 0f;
		if (hDocument.bUseCustomDuration)
		{
			this.m_fTextCustomDuration = (this.IsAutoSkipEnabled() ? 0.001f : hDocument.fCustomDuration);
		}
		else
		{
			this.m_fTextCustomDuration = -1f;
		}
		this.m_bTextTransitionComplete = false;
		this.m_bTextTransitionFirstFrame = true;
		this.m_bActiveDialogOptionConfirmed = false;
		this.m_bActiveDialogOptionEventsPending = false;
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
		this.m_hActiveDialogFogOverride = hDocument.hRenderSettings;
		if (this.m_hInteractSubtitle != null)
		{
			this.m_hInteractSubtitle.SetVisible(false);
		}
		if (this.m_hInventory != null)
		{
			this.m_hInventory.SetVisible(false);
		}
		if (this.m_hWordInput != null)
		{
			this.m_hWordInput.SetVisible(false);
		}
		if (this.m_hQuizInput != null)
		{
			this.m_hQuizInput.SetVisible(false);
		}
		if (this.m_hInteractScreen != null)
		{
			this.m_hInteractScreen.SetVisible(false);
		}
		if (this.m_hNotebook != null)
		{
			this.m_hNotebook.SetVisible(false);
		}
		if (this.m_hComputer != null)
		{
			this.m_hComputer.SetVisible(false);
		}
		if (this.m_hMiniGame != null)
		{
			this.m_hMiniGame.SetVisible(false);
		}
		if (this.m_hContemplateMain != null)
		{
			this.m_hContemplateMain.SetVisible(false);
		}
		if (this.m_hPhotographicMemory != null)
		{
			this.m_hPhotographicMemory.SetVisible(false);
		}
		if (this.m_hInteractDocument != null)
		{
			this.m_hInteractDocument.SetVisible(true);
			if (hDocument.hDocumentAsset.isAutoScrollDocument)
			{
				this.m_hInteractDocument.SnapScroll(0f);
			}
			else
			{
				this.m_hInteractDocument.SnapScroll(hDocument.hDocumentAsset.manualScrollStart);
			}
			this.m_hInteractDocument.SetAutoScrollTime(0f);
			this.m_hInteractDocument.SetDocument(hDocument.hDocumentAsset);
		}
		InteractHandler.NavigationElement navigationElement = InteractHandler.NavigationElement.None;
		if (this.m_nActiveDialogSubText > 0)
		{
			navigationElement |= InteractHandler.NavigationElement.ArrowLeft;
		}
		if (hActiveDialog.hDocuments.Count > 0 && this.m_nActiveDialogSubText < hActiveDialog.hDocuments.Count - 1)
		{
			navigationElement |= InteractHandler.NavigationElement.ArrowRight;
		}
		if (hDocument.hDocumentAsset != null && hDocument.hDocumentAsset.isAutoScrollDocument)
		{
			navigationElement = InteractHandler.NavigationElement.None;
		}
		else if (hDocument.bUseCustomDuration)
		{
			navigationElement = InteractHandler.NavigationElement.None;
		}
		this.ShowNavigationElements(navigationElement);
		if (hDocument.hDocumentAsset != null)
		{
			hDocument.hDocumentAsset.manualForceNoScroll = hDocument.bForceNoScroll;
		}
		this.m_hActiveDialogOptions.Clear();
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x00038154 File Offset: 0x00036354
	public void HideDialog(bool bForced = false)
	{
		if (bForced || !this.ShowNextDialogInternal(true))
		{
			this.m_hEventQueue.Clear();
			this.m_hDialogQueue.Clear();
			this.m_nActiveDialog = -1;
			this.m_nActiveDialogSubText = 0;
			this.m_fTimeSinceDialogChange = float.MaxValue;
			this.m_hLastSubTextEvents.Clear();
			this.m_hActiveDialogOptions.Clear();
			this.m_nActiveDialogSelectedOption = -1;
			this.m_bActiveDialogOptionConfirmed = false;
			this.m_bActiveDialogOptionEventsPending = false;
			this.m_hActiveDialogFogOverride = null;
			this.m_hActiveDialogTeleportRoom = null;
			this.m_fActiveSubtitleDuration = -1f;
			this.m_hActiveSubtitleCamera.Clear();
			this.m_hActiveSubtitleTargetTransform = null;
			this.m_hActiveSubtitleTargetLookAtTransform = null;
			this.m_fActiveSubtitlePointOfInterestScaler = 0f;
			this.m_hActiveSubtitlePointOfInterestTransform = null;
			this.m_bTextTransitionComplete = false;
			this.m_fTextCustomDuration = -1f;
			this.m_fTimeSinceTextChange = float.MaxValue;
			this.m_fTimeSinceOptionChange = float.MaxValue;
			this.m_fTimeSinceOptionConfirmed = float.MaxValue;
			if (this.m_hActiveInteract != null)
			{
				this.m_hActiveInteract.ResetPosers();
				if (!this.KeepBackgroundLoops())
				{
					this.ResetBackgroundLoops(false);
				}
				SGFW.GameLogic.LevelLogic.GetLevelUI().HideEconomyPopup(0);
			}
			this.m_hActiveInteract = null;
			this.m_hGameUI.SetCategoryVisible("Interact_", false);
			if (this.m_hInteractSubtitle != null)
			{
				this.m_hInteractSubtitle.SetVisible(false);
			}
			if (this.m_hInventory != null)
			{
				this.m_hInventory.SetVisible(false);
			}
			if (this.m_hWordInput != null)
			{
				this.m_hWordInput.SetVisible(false);
			}
			if (this.m_hQuizInput != null)
			{
				this.m_hQuizInput.SetVisible(false);
			}
			if (this.m_hNotebook != null)
			{
				this.m_hNotebook.SetVisible(false);
			}
			if (this.m_hComputer != null)
			{
				this.m_hComputer.SetVisible(false);
			}
			this.m_hPendingComputerDiscItem = null;
			if (this.m_hMiniGame != null)
			{
				this.m_hMiniGame.SetVisible(false);
			}
			this.m_hRecentInventoryItem = null;
			if (this.m_hInteractScreen != null)
			{
				this.m_hInteractScreen.SetVisible(false);
				this.m_hInteractScreen.Clear();
			}
			if (this.m_hInteractDocument != null)
			{
				this.m_hInteractDocument.SetVisible(false);
			}
			if (this.m_hContemplateMain != null)
			{
				this.m_hContemplateMain.SetVisible(false);
			}
			if (this.m_hPhotographicMemory != null)
			{
				this.m_hPhotographicMemory.SetVisible(false);
			}
		}
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x000383D0 File Offset: 0x000365D0
	private void ProcessEarlyEvents(List<Interact.EVENT> hEvents)
	{
		bool flag = false;
		for (int i = hEvents.Count - 1; i >= 0; i--)
		{
			Interact.EVENT @event = hEvents[i];
			bool flag2 = false;
			Interact.EVENT.TYPE nType = @event.nType;
			switch (nType)
			{
			case Interact.EVENT.TYPE.FlagAdd:
				if (!@event.IsHideEvent())
				{
					if (@event.sFlag.Length > 0)
					{
						flag = true;
						this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(@event.sFlag, true));
					}
					flag2 = true;
				}
				break;
			case Interact.EVENT.TYPE.FlagRemove:
				if (!@event.IsHideEvent())
				{
					if (@event.sFlag.Length > 0)
					{
						flag = true;
						this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(@event.sFlag, false));
					}
					flag2 = true;
				}
				break;
			case Interact.EVENT.TYPE.ObjectActivate:
				if (!@event.IsHideEvent())
				{
					if (@event.hObject != null)
					{
						@event.hObject.SetActive(true);
					}
					flag2 = true;
				}
				break;
			case Interact.EVENT.TYPE.ObjectDeactivate:
				if (!@event.IsHideEvent())
				{
					if (@event.hObject != null)
					{
						@event.hObject.SetActive(false);
					}
					flag2 = true;
				}
				break;
			case Interact.EVENT.TYPE.TeleportLorelei:
				if (this.m_hActiveInteract.GetDoorScript() != null && @event.hObject != null)
				{
					Transform transform = @event.hObject.transform;
					RoomParent roomParent = RoomParent.ResolveRoomParent(transform);
					if (roomParent != null)
					{
						MusicHandler.Instance.OnLoreleiRoomChange(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom, roomParent, new Vector3?(transform.position));
					}
				}
				break;
			default:
				if (nType - Interact.EVENT.TYPE.MusicPlay <= 1)
				{
					if (!@event.IsHideEvent())
					{
						int num = ((FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null) ? FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomID() : (-1));
						if (@event.nType == Interact.EVENT.TYPE.MusicPlay)
						{
							MusicHandler.Instance.RequestPlayInRoom(num, @event.fValue);
						}
						else
						{
							MusicHandler.Instance.RequestStopInRoom(num, @event.fValue, @event.IsStopAndRewind());
						}
						flag2 = true;
					}
				}
				break;
			}
			if (flag2)
			{
				hEvents.RemoveAt(i);
			}
		}
		if (flag)
		{
			this.UpdatePendingInteractChanges();
		}
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x000385D4 File Offset: 0x000367D4
	private void QueueEvents(List<Interact.EVENT> hEvents, bool bIsOption = false)
	{
		List<Interact.EVENT> list = null;
		if (bIsOption)
		{
			list = new List<Interact.EVENT>(this.m_hEventQueue);
			this.m_hEventQueue.Clear();
		}
		this.m_hEventQueue.AddRange(hEvents);
		int i = 0;
		int num = this.m_hEventQueue.Count;
		while (i < num)
		{
			Interact.EVENT @event = this.m_hEventQueue[i];
			bool flag = false;
			Interact.EVENT.TYPE nType = @event.nType;
			if (nType <= Interact.EVENT.TYPE.NotebookStrike)
			{
				switch (nType)
				{
				case Interact.EVENT.TYPE.Undefined:
					flag = true;
					break;
				case Interact.EVENT.TYPE.Notebook:
				{
					NotebookEntry notebookEntry;
					if (@event.GetReferenceAs<NotebookEntry>(out notebookEntry))
					{
						this.AddNote(notebookEntry, @event.fValue);
					}
					flag = true;
					break;
				}
				case Interact.EVENT.TYPE.SaveGame:
					SGFW.GameLogic.RequestSaveGame(@event.nUserData, string.Empty);
					flag = true;
					break;
				case Interact.EVENT.TYPE.FlagAdd:
					if (!@event.IsHideEvent())
					{
						if (@event.sFlag.Length > 0)
						{
							this.m_bEventChangedFlags = true;
							this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(@event.sFlag, true));
						}
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.FlagRemove:
					if (!@event.IsHideEvent())
					{
						if (@event.sFlag.Length > 0)
						{
							this.m_bEventChangedFlags = true;
							this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(@event.sFlag, false));
						}
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.ObjectActivate:
					if (!@event.IsHideEvent())
					{
						if (@event.hObject != null)
						{
							@event.hObject.SetActive(true);
						}
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.ObjectDeactivate:
					if (!@event.IsHideEvent())
					{
						if (@event.hObject != null)
						{
							@event.hObject.SetActive(false);
						}
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.TeleportLorelei:
				case Interact.EVENT.TYPE.PlaySound:
				case Interact.EVENT.TYPE.PuzzleView:
				case Interact.EVENT.TYPE.Interact:
				case Interact.EVENT.TYPE.Inventory:
				case Interact.EVENT.TYPE.SpaceTravel:
				case Interact.EVENT.TYPE.GameOver:
				case Interact.EVENT.TYPE.LoadScene:
				case Interact.EVENT.TYPE.SwitchToThirdPerson:
				case Interact.EVENT.TYPE.SwitchToFirstPerson:
				case Interact.EVENT.TYPE.CutsceneStart:
				case Interact.EVENT.TYPE.Animation:
				case Interact.EVENT.TYPE.LoadGame:
				case Interact.EVENT.TYPE.CutsceneStop:
				case Interact.EVENT.TYPE.ElevatorCall:
					break;
				case Interact.EVENT.TYPE.React:
					if (!@event.IsHideEvent())
					{
						ReactPreset reactPreset;
						if (@event.hObject != null && @event.GetReferenceAs<ReactPreset>(out reactPreset))
						{
							SGFW.GameLogic.LevelLogic.GetReactHandler().RequestEvents(@event.hObject, reactPreset, 0f, false, false, false, this.m_hActiveInteract.nonBlocking);
						}
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.GotoDialog:
					if (bIsOption)
					{
						list.Add(@event);
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.PersonalHistory:
					if (@event.sText.Length > 0)
					{
						string sText = @event.sText;
						this.AddUniquePersonalHistory(sText);
					}
					flag = true;
					break;
				case Interact.EVENT.TYPE.ItemAdd:
				{
					this.m_nAquiredAmount = 1;
					InventoryItem inventoryItem;
					if (@event.GetReferenceAs<InventoryItem>(out inventoryItem))
					{
						if (this.m_hCurrentItems.AddUnique(inventoryItem))
						{
							SGFW.GameLogic.LevelLogic.OnInventoryItemAdded(inventoryItem);
						}
						if (this.GetActiveDialog().nTextMode == Interact.DIALOG.TEXTMODE.Inventory)
						{
							this.SetRecentInventoryItem(inventoryItem);
							if (this.m_hInventory != null)
							{
								this.m_hInventory.SetRecentItem(inventoryItem, UIElement_Inventory.RecentItemMode.Added);
							}
						}
						if (!string.IsNullOrEmpty(inventoryItem.GetReceivedHistoryText()))
						{
							this.External_AddPersonalHistory(inventoryItem.GetReceivedHistoryText(), inventoryItem, false);
						}
					}
					flag = true;
					break;
				}
				case Interact.EVENT.TYPE.ItemRemove:
				{
					InventoryItem inventoryItem2;
					if (@event.GetReferenceAs<InventoryItem>(out inventoryItem2) && this.m_hCurrentItems.Remove(inventoryItem2))
					{
						SGFW.GameLogic.LevelLogic.OnInventoryItemRemoved(inventoryItem2);
						if (this.GetActiveDialog().nTextMode == Interact.DIALOG.TEXTMODE.Inventory)
						{
							this.SetRecentInventoryItem(inventoryItem2);
							if (this.m_hInventory != null)
							{
								this.m_hInventory.SetRecentItem(inventoryItem2, UIElement_Inventory.RecentItemMode.Removed);
							}
						}
					}
					flag = true;
					break;
				}
				case Interact.EVENT.TYPE.Effect:
					if (!@event.IsHideEvent())
					{
						SGGameEffect3D sggameEffect3D;
						if (@event.GetReferenceAs<SGGameEffect3D>(out sggameEffect3D))
						{
							Transform transform = ((@event.hObject != null) ? @event.hObject.transform : this.GetActiveInteract().transform);
							bool flag2 = (@event.nUserData & 1) != 0;
							SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, SGGameEffectHandler.EffectLayerMask.Default, transform, Matrix4x4.TRS(@event.vVector1, Quaternion.Euler(@event.vVector2), Vector3.one), flag2);
						}
						flag = true;
					}
					break;
				case Interact.EVENT.TYPE.DollarAdd:
					if (this.m_hInventory != null)
					{
						Interact.DIALOG activeDialog = this.GetActiveDialog();
						InventoryItem dollarItem = this.m_hInventory.inventoryConfig.dollarItem;
						if (dollarItem != null)
						{
							int nItemDollarCount = this.m_nItemDollarCount;
							this.m_nAquiredAmount = @event.nUserData;
							this.m_nItemDollarCount += @event.nUserData;
							this.m_nDollarsFound += @event.nUserData;
							this.m_hDollarsFoundInLocation[(int)@event.vVector1.x] += @event.nUserData;
							if (!SGFW.GameLogic.LevelLogic.GetLevelUI().IsEconomyPopupVisible())
							{
								SGFW.GameLogic.LevelLogic.GetLevelUI().ShowEconomyPopup(nItemDollarCount, true);
								SGFW.GameLogic.LevelLogic.GetLevelUI().HideEconomyPopup(this.m_nAquiredAmount);
							}
							else
							{
								SGFW.GameLogic.LevelLogic.GetLevelUI().QueueEconomyPopup(this.m_nAquiredAmount);
							}
							if (this.m_hCurrentItems.AddUnique(dollarItem))
							{
								SGFW.GameLogic.LevelLogic.OnInventoryItemAdded(dollarItem);
							}
							if (activeDialog.nTextMode == Interact.DIALOG.TEXTMODE.Inventory)
							{
								this.SetRecentInventoryItem(dollarItem);
								if (this.m_hInventory != null)
								{
									this.m_hInventory.SetRecentItem(dollarItem, UIElement_Inventory.RecentItemMode.Added);
								}
							}
							if (!string.IsNullOrEmpty(dollarItem.GetReceivedHistoryText()))
							{
								this.External_AddPersonalHistory(dollarItem.GetReceivedHistoryText(), dollarItem, true);
							}
						}
					}
					flag = true;
					break;
				case Interact.EVENT.TYPE.MusicPlay:
				case Interact.EVENT.TYPE.MusicStop:
					if (!@event.IsHideEvent())
					{
						int num2 = ((FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null) ? FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomID() : (-1));
						if (@event.nType == Interact.EVENT.TYPE.MusicPlay)
						{
							MusicHandler.Instance.RequestPlayInRoom(num2, @event.fValue);
						}
						else
						{
							MusicHandler.Instance.RequestStopInRoom(num2, @event.fValue, @event.IsStopAndRewind());
						}
						flag = true;
					}
					break;
				default:
					if (nType == Interact.EVENT.TYPE.NotebookStrike)
					{
						NotebookEntry notebookEntry2;
						if (@event.GetReferenceAs<NotebookEntry>(out notebookEntry2))
						{
							this.StrikeNote(notebookEntry2, @event.fValue);
						}
						flag = true;
					}
					break;
				}
			}
			else if (nType != Interact.EVENT.TYPE.Memory)
			{
				if (nType == Interact.EVENT.TYPE.DollarRemove)
				{
					if (this.m_hInventory != null)
					{
						this.GetActiveDialog();
						InventoryItem dollarItem2 = this.m_hInventory.inventoryConfig.dollarItem;
						if (dollarItem2 != null)
						{
							int nItemDollarCount2 = this.m_nItemDollarCount;
							this.m_nItemDollarCount -= @event.nUserData;
							this.m_nItemDollarCount = Mathf.Max(0, this.m_nItemDollarCount);
							if (this.m_nItemDollarCount == 0 && this.m_hCurrentItems.Remove(dollarItem2))
							{
								SGFW.GameLogic.LevelLogic.OnInventoryItemRemoved(dollarItem2);
							}
							SGFW.GameLogic.LevelLogic.GetLevelUI().HideEconomyPopup(this.m_nItemDollarCount - nItemDollarCount2);
						}
					}
					flag = true;
				}
			}
			else
			{
				if (this.m_hContemplateLogic != null)
				{
					if (@event.hObject != null)
					{
						if (this.m_hContemplateLogic.OnMemoryTriggered(@event.hObject))
						{
							this.OnMemoryAdded(@event.hObject, @event.fValue);
						}
					}
					else if (@event.hReference != null && this.m_hContemplateLogic.OnMemoryTriggered(@event.hReference))
					{
						this.OnMemoryAdded(@event.hReference, -1f);
					}
				}
				flag = true;
			}
			if (flag)
			{
				this.m_hEventQueue.RemoveAt(i);
				num--;
			}
			else
			{
				i++;
			}
		}
		if (bIsOption)
		{
			SGFW.GameLogic.LevelLogic.ProcessInteractEvents(this.m_hActiveInteract, this.m_bEventChangedFlags, this.m_hEventQueue);
			this.m_hEventQueue = list;
		}
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00038D60 File Offset: 0x00036F60
	private void ProcessHideEvents()
	{
		int i = 0;
		int num = this.m_hEventQueue.Count;
		while (i < num)
		{
			Interact.EVENT @event = this.m_hEventQueue[i];
			bool flag = false;
			Interact.EVENT.TYPE nType = @event.nType;
			switch (nType)
			{
			case Interact.EVENT.TYPE.FlagAdd:
				if (@event.sFlag.Length > 0)
				{
					this.m_bEventChangedFlags = true;
					this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(@event.sFlag, true));
				}
				flag = true;
				break;
			case Interact.EVENT.TYPE.FlagRemove:
				if (@event.sFlag.Length > 0)
				{
					this.m_bEventChangedFlags = true;
					this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(@event.sFlag, false));
				}
				flag = true;
				break;
			case Interact.EVENT.TYPE.ObjectActivate:
				if (@event.hObject != null)
				{
					@event.hObject.SetActive(true);
				}
				flag = true;
				break;
			case Interact.EVENT.TYPE.ObjectDeactivate:
				if (@event.hObject != null)
				{
					@event.hObject.SetActive(false);
				}
				flag = true;
				break;
			case Interact.EVENT.TYPE.TeleportLorelei:
			case Interact.EVENT.TYPE.PuzzleView:
			case Interact.EVENT.TYPE.Interact:
				break;
			case Interact.EVENT.TYPE.PlaySound:
				if (@event.IsPlaybackIn3D())
				{
					if (@event.hObject != null)
					{
						@event.hPlaySound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(@event.hObject.transform.position), @event.fValue, 1f, null, 0f, 0f);
					}
				}
				else
				{
					@event.hPlaySound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, @event.fValue, 1f, null, 0f, 0f);
				}
				flag = true;
				break;
			case Interact.EVENT.TYPE.React:
			{
				ReactPreset reactPreset;
				if (@event.hObject != null && @event.GetReferenceAs<ReactPreset>(out reactPreset))
				{
					SGFW.GameLogic.LevelLogic.GetReactHandler().RequestEvents(@event.hObject, reactPreset, 0f, false, false, false, this.m_hActiveInteract.nonBlocking);
				}
				flag = true;
				break;
			}
			default:
				if (nType != Interact.EVENT.TYPE.Effect)
				{
					if (nType - Interact.EVENT.TYPE.MusicPlay <= 1)
					{
						int num2 = ((FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null) ? FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomID() : (-1));
						if (@event.nType == Interact.EVENT.TYPE.MusicPlay)
						{
							MusicHandler.Instance.RequestPlayInRoom(num2, @event.fValue);
						}
						else
						{
							MusicHandler.Instance.RequestStopInRoom(num2, @event.fValue, @event.IsStopAndRewind());
						}
						flag = true;
					}
				}
				else
				{
					SGGameEffect3D sggameEffect3D;
					if (@event.GetReferenceAs<SGGameEffect3D>(out sggameEffect3D))
					{
						Transform transform = ((@event.hObject != null) ? @event.hObject.transform : this.GetActiveInteract().transform);
						bool flag2 = (@event.nUserData & 1) != 0;
						SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, SGGameEffectHandler.EffectLayerMask.Default, transform, Matrix4x4.TRS(@event.vVector1, Quaternion.Euler(@event.vVector2), Vector3.one), flag2);
					}
					flag = true;
				}
				break;
			}
			if (flag)
			{
				this.m_hEventQueue.RemoveAt(i);
				num--;
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0003903C File Offset: 0x0003723C
	public void External_AddMemory(global::UnityEngine.Object hMemoryObject, bool bReplaceIfAlreadyAdded = false)
	{
		if (this.m_hContemplateLogic != null)
		{
			if (this.m_hContemplateLogic.OnMemoryTriggered(hMemoryObject))
			{
				this.OnMemoryAdded(hMemoryObject, -1f);
				return;
			}
			if (bReplaceIfAlreadyAdded && this.m_hContemplateLogic.IsObjectRemembered(hMemoryObject))
			{
				this.OnMemoryReplaced(hMemoryObject);
			}
		}
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0003908C File Offset: 0x0003728C
	private void AddUniquePersonalHistory(string sText)
	{
		bool flag = false;
		int i = 0;
		int count = this.m_hPersonalHistoryEntries.Count;
		while (i < count)
		{
			if (this.m_hPersonalHistoryEntries[i].m_sText.CompareTo(sText) == 0)
			{
				flag = true;
			}
			i++;
		}
		if (!flag)
		{
			InteractHandler.PersonalHistoryEntry personalHistoryEntry = this.m_hPersonalHistoryEntries.AddInstance();
			personalHistoryEntry.m_nTicks = DateTime.UtcNow.Ticks;
			personalHistoryEntry.m_sText = sText;
		}
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x000390F8 File Offset: 0x000372F8
	public void External_AddPersonalHistory(string sText, InventoryItem hItem = null, bool bIsDollar = false)
	{
		if (hItem != null)
		{
			if (!this.m_hPersonalHistoryItems.Contains(hItem) || bIsDollar)
			{
				InteractHandler.PersonalHistoryEntry personalHistoryEntry = this.m_hPersonalHistoryEntries.AddInstance();
				personalHistoryEntry.m_nTicks = DateTime.UtcNow.Ticks;
				personalHistoryEntry.m_sText = sText;
				this.m_hPersonalHistoryItems.AddUnique(hItem);
				return;
			}
		}
		else
		{
			this.AddUniquePersonalHistory(sText);
		}
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0003915C File Offset: 0x0003735C
	public void AddNote(NotebookEntry hNotebookEntry, float fCustomDelay = -1f)
	{
		if (!this.HasNotebookEntry(hNotebookEntry))
		{
			InteractHandler.NotebookEntryState notebookEntryState = this.m_hNotebookEntries.AddInstance();
			notebookEntryState.m_hNotebookEntry = hNotebookEntry;
			notebookEntryState.m_nFlags |= InteractHandler.NotebookEntryFlags.Active;
			SGFW.GameLogic.LevelLogic.GetLevelUI().QueueNotebookPopup(hNotebookEntry.GetText(), fCustomDelay, hNotebookEntry.queueEntryDuringPassiveLoop, false);
		}
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x000391B4 File Offset: 0x000373B4
	public void StrikeNote(NotebookEntry hNotebookEntry, float fCustomDelay = -1f)
	{
		InteractHandler.NotebookEntryState notebookEntryState;
		if (this.GetExistingNotebookEntryState(hNotebookEntry, out notebookEntryState))
		{
			if ((notebookEntryState.m_nFlags & InteractHandler.NotebookEntryFlags.Strike) == InteractHandler.NotebookEntryFlags.None)
			{
				notebookEntryState.m_nFlags |= InteractHandler.NotebookEntryFlags.Strike;
				SGFW.GameLogic.LevelLogic.GetLevelUI().QueueNotebookPopup(hNotebookEntry.GetText(), fCustomDelay, hNotebookEntry.queueStrikeDuringPassiveLoop, true);
				return;
			}
		}
		else
		{
			InteractHandler.NotebookEntryState notebookEntryState2 = this.m_hNotebookEntries.AddInstance();
			notebookEntryState2.m_hNotebookEntry = hNotebookEntry;
			notebookEntryState2.m_nFlags |= InteractHandler.NotebookEntryFlags.Strike;
		}
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x00039226 File Offset: 0x00037426
	public void External_AddItem(InventoryItem hItem)
	{
		this.m_hCurrentItems.AddUnique(hItem);
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x00039235 File Offset: 0x00037435
	public void External_RemoveItem(InventoryItem hItem)
	{
		this.m_hCurrentItems.Remove(hItem);
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x00039244 File Offset: 0x00037444
	public void External_AddFlag(string sFlag, bool bInstant = false)
	{
		if (bInstant)
		{
			this.m_hCurrentFlags.Add(sFlag);
			return;
		}
		this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(sFlag, true));
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x00039269 File Offset: 0x00037469
	public void External_RemoveFlag(string sFlag, bool bInstant = false)
	{
		if (bInstant)
		{
			this.m_hCurrentFlags.Remove(sFlag);
			return;
		}
		this.m_hPendingInteractChanges.Add(new InteractHandler.InteractFlagChange(sFlag, false));
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0003928E File Offset: 0x0003748E
	public bool HasPendingFlags()
	{
		return this.m_hPendingInteractChanges.Count != 0;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0003929E File Offset: 0x0003749E
	public bool HasEventChangedFlags()
	{
		return this.m_bEventChangedFlags;
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x000392A6 File Offset: 0x000374A6
	public List<Interact.EVENT> GetCurrentEventQueue()
	{
		return this.m_hEventQueue;
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x000392B0 File Offset: 0x000374B0
	public void OnUpdate(float fDeltaTime, Transform hLoreleiTransform, SGMenuNavigator.INPUTDIR nInputDir, out bool bDirectionInputReleasePending, bool bInteractButton)
	{
		this.UpdateNavigationAnimation(fDeltaTime);
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		bDirectionInputReleasePending = false;
		if (this.IsInteractInProgress() && this.m_nActiveDialog != -1)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate && this.m_hContemplateMain != null)
			{
				this.m_hContemplateMain.OnUpdate(fDeltaTime);
				if (this.m_hContemplateMain.BlockInput())
				{
					bInteractButton = false;
					nInputDir = SGMenuNavigator.INPUTDIR.NONE;
				}
			}
			bool flag = false;
			bool flag2 = bInteractButton;
			SGMenuNavigator.INPUTDIR inputdir = nInputDir;
			if (this.IsAutoSkipEnabled() && dialog.nTextMode != Interact.DIALOG.TEXTMODE.Computer && dialog.nTextMode != Interact.DIALOG.TEXTMODE.Cutscene && dialog.nTextMode != Interact.DIALOG.TEXTMODE.WordInput && dialog.nTextMode != Interact.DIALOG.TEXTMODE.QuizInput && dialog.nTextMode != Interact.DIALOG.TEXTMODE.PhotographicMemory && dialog.nTextMode != Interact.DIALOG.TEXTMODE.AdventureGame && dialog.nTextMode != Interact.DIALOG.TEXTMODE.Map)
			{
				flag = true;
				bInteractButton = true;
				flag2 = true;
				if (this.m_fTextCustomDuration > 0f)
				{
					this.m_fTextCustomDuration = 0.001f;
				}
				if (this.m_fActiveSubtitleDuration > 0f)
				{
					this.m_fActiveSubtitleDuration = 0.001f;
				}
			}
			else if (!levelLogic.IsContemplateInProgress())
			{
				if (this.m_fTimeSinceTextChange < interactShared.dialogSkipDelay || this.m_fTimeSinceDialogChange < interactShared.dialogSkipDelay)
				{
					bInteractButton = false;
					nInputDir = SGMenuNavigator.INPUTDIR.NONE;
				}
				if (this.m_fTimeSinceTextChange < interactShared.dialogOptionSkipDelay || this.m_fTimeSinceDialogChange < interactShared.dialogOptionSkipDelay)
				{
					flag2 = false;
					inputdir = SGMenuNavigator.INPUTDIR.NONE;
				}
			}
			float num = 0f;
			this.m_fTimeSinceDialogChange += fDeltaTime;
			this.m_hActiveInteract.OnInteractUpdate(fDeltaTime);
			Interact.DIALOG.TEXTMODE textmode = dialog.nTextMode;
			switch (textmode)
			{
			case Interact.DIALOG.TEXTMODE.TextsAndOptions:
			case Interact.DIALOG.TEXTMODE.Subtitles:
				break;
			case Interact.DIALOG.TEXTMODE.Cutscene:
				if (!CutsceneHandler.Instance.IsCutsceneInProgress(this.m_nRunningCutsceneHandle))
				{
					this.m_bTextTransitionComplete = true;
					this.m_nRunningCutsceneHandle = 1U;
					goto IL_0669;
				}
				goto IL_0669;
			case Interact.DIALOG.TEXTMODE.Inventory:
			{
				if (!(this.m_hInventory != null))
				{
					this.m_bTextTransitionComplete = true;
					goto IL_0669;
				}
				this.m_hInventory.UpdateInventory(fDeltaTime, bInteractButton);
				UIElement_Inventory.InventoryMode currentMode = this.m_hInventory.GetCurrentMode();
				MiniGameOSInstallHelper miniGameOSInstallHelper;
				if (currentMode != UIElement_Inventory.InventoryMode.Use)
				{
					if (currentMode != UIElement_Inventory.InventoryMode.Inspect)
					{
						goto IL_0669;
					}
					if (bInteractButton && this.m_hInventory.IsExitItemSelected())
					{
						if (this.m_hActiveInteract.GetOverrideUseItemInteract() != null)
						{
							this.ProcessUseItem(this.m_hInventory.GetSelectedItem(), this.m_hActiveInteract.GetOverrideUseItemInteract());
						}
						this.m_hInventory.ClearSelection();
						this.m_bTextTransitionComplete = true;
						goto IL_0669;
					}
					goto IL_0669;
				}
				else if (this.m_hActiveInteract.TryGetComponent<MiniGameOSInstallHelper>(out miniGameOSInstallHelper))
				{
					if (bInteractButton)
					{
						miniGameOSInstallHelper.ProcessInstallRequest(this.m_hActiveInteract, dialog, this.m_hInventory.GetSelectedItem());
						this.m_hInventory.ClearSelection();
						this.m_bTextTransitionComplete = true;
						goto IL_0669;
					}
					goto IL_0669;
				}
				else
				{
					if (!bInteractButton || !(this.m_hInventory.GetSelectedItem() != null))
					{
						goto IL_0669;
					}
					if (this.m_hInventory.IsRecentItemScreen())
					{
						this.m_hInventory.ClearSelection();
						this.m_bTextTransitionComplete = true;
						goto IL_0669;
					}
					InventoryItem selectedItem = this.m_hInventory.GetSelectedItem();
					if (this.m_hActiveInteract.GetOverrideUseItemInteract() != null)
					{
						this.ProcessUseItem(selectedItem, this.m_hActiveInteract.GetOverrideUseItemInteract());
					}
					else
					{
						this.ProcessUseItem(selectedItem, FuzzyGameState.LoreleiState.l_hLastInteractInRange);
					}
					if (!(this.m_hPendingUseItemInteract != null))
					{
						this.m_hInventory.ClearSelection();
						this.m_bTextTransitionComplete = true;
						levelLogic.GetLorelei().RequestCloseBag();
						goto IL_0669;
					}
					this.m_hInventory.ClearSelection();
					bool flag3 = false;
					if (selectedItem != null && levelLogic.IsInsertDiscInteract(this.m_hActiveInteract))
					{
						if (selectedItem.interactPrefab == null)
						{
							this.m_bTextTransitionComplete = true;
							flag3 = true;
						}
						else if (!selectedItem.IsComputerDisc())
						{
							this.m_bTextTransitionComplete = !this.GotoDialog("Use Non Disc Item");
							flag3 = true;
						}
					}
					if (!flag3)
					{
						this.m_bTextTransitionComplete = !this.GotoDialog("Use Item");
						goto IL_0669;
					}
					goto IL_0669;
				}
				break;
			}
			case Interact.DIALOG.TEXTMODE.Document:
			case Interact.DIALOG.TEXTMODE.Notebook:
			case Interact.DIALOG.TEXTMODE.Computer:
			case Interact.DIALOG.TEXTMODE.MiniGame:
			case Interact.DIALOG.TEXTMODE.PersonalHistory:
			case Interact.DIALOG.TEXTMODE.PhotographicMemory:
			case Interact.DIALOG.TEXTMODE.AdventureGame:
			case Interact.DIALOG.TEXTMODE.Map:
				if (this.m_bTextTransitionFirstFrame)
				{
					this.m_bTextTransitionFirstFrame = false;
				}
				else
				{
					this.m_fTimeSinceTextChange += fDeltaTime;
				}
				num = interactShared.dialogTextFadeCurve.Evaluate(this.m_fTimeSinceTextChange / Mathf.Max(Mathf.Epsilon, interactShared.dialogTextFadeTime));
				goto IL_0669;
			case Interact.DIALOG.TEXTMODE.WordInput:
				if (!(this.m_hWordInput != null))
				{
					this.m_bTextTransitionComplete = true;
					goto IL_0669;
				}
				this.m_hWordInput.UpdateInputScreen(fDeltaTime, bInteractButton);
				if (bInteractButton && this.m_hWordInput.IsEnterComplete())
				{
					this.m_hWordInput.GetText(ref this.m_sRecentWordInput);
					this.m_hWordInput.ClearInput();
					Interact interact;
					if (WordInputLogic.IsInitiated && WordInputLogic.Instance.TrySolution(this.m_sRecentWordInput, out interact))
					{
						levelLogic.RequestInteract(interact, false);
					}
					this.m_bTextTransitionComplete = true;
					goto IL_0669;
				}
				goto IL_0669;
			case Interact.DIALOG.TEXTMODE.QuizInput:
				if (!(this.m_hQuizInput != null))
				{
					this.m_bTextTransitionComplete = true;
					goto IL_0669;
				}
				this.m_hQuizInput.UpdateInputScreen(fDeltaTime, bInteractButton);
				if (bInteractButton && this.m_hQuizInput.IsEnterComplete())
				{
					List<int> l_hIntList = SGHelpers.SharedLists.l_hIntList;
					this.m_hQuizInput.GetText(ref this.m_sRecentQuizInput, ref l_hIntList);
					this.m_hQuizInput.ClearInput();
					Interact interact2;
					if (QuizInputLogic.IsInitiated && QuizInputLogic.Instance.TrySolution(this.m_hActiveInteract, this.m_sRecentQuizInput, l_hIntList, out interact2))
					{
						levelLogic.RequestInteract(interact2, false);
					}
					l_hIntList.Clear();
					this.m_bTextTransitionComplete = true;
					goto IL_0669;
				}
				goto IL_0669;
			default:
				if (textmode != Interact.DIALOG.TEXTMODE.Contemplate)
				{
					goto IL_0669;
				}
				break;
			}
			if (this.m_bTextTransitionFirstFrame)
			{
				this.m_bTextTransitionFirstFrame = false;
			}
			else
			{
				this.m_fTimeSinceTextChange += fDeltaTime;
			}
			num = interactShared.dialogTextFadeCurve.Evaluate(this.m_fTimeSinceTextChange / Mathf.Max(Mathf.Epsilon, interactShared.dialogTextFadeTime));
			if (this.m_hActiveDialogOptions.Count == 0 && num > 0.8f && !this.m_bTextTransitionComplete)
			{
				bool flag4 = bInteractButton;
				if (this.m_fTextCustomDuration > 0f)
				{
					flag4 = this.m_fTimeSinceTextChange > this.m_fTextCustomDuration;
				}
				else if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Subtitles && this.m_fActiveSubtitleDuration > 0f)
				{
					flag4 = false;
				}
				if (flag4)
				{
					this.m_bTextTransitionComplete = true;
				}
			}
			if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate && this.m_hContemplateMain != null)
			{
				num *= this.m_hContemplateMain.GetOverallAnimationAlphaScaler();
			}
			IL_0669:
			textmode = dialog.nTextMode;
			switch (textmode)
			{
			case Interact.DIALOG.TEXTMODE.TextsAndOptions:
				break;
			case Interact.DIALOG.TEXTMODE.Subtitles:
				if (this.m_hInteractSubtitle != null)
				{
					this.m_hInteractSubtitle.SetAlphaScaler(num);
					this.m_hInteractSubtitle.SetPrintModeTime(this.m_fTimeSinceTextChange);
				}
				if (this.m_fActiveSubtitleDuration > 0f && this.m_fTimeSinceTextChange > this.m_fActiveSubtitleDuration)
				{
					this.m_bTextTransitionComplete = true;
					goto IL_18AB;
				}
				goto IL_18AB;
			case Interact.DIALOG.TEXTMODE.Cutscene:
			case Interact.DIALOG.TEXTMODE.Inventory:
			case Interact.DIALOG.TEXTMODE.WordInput:
			case Interact.DIALOG.TEXTMODE.QuizInput:
				goto IL_18AB;
			case Interact.DIALOG.TEXTMODE.Document:
			{
				bool flag5 = false;
				if (this.m_hInteractDocument != null)
				{
					this.m_hInteractDocument.SetAlphaScaler(num);
					Interact.DIALOGDOCUMENT dialogdocument = dialog.hDocuments[this.m_nActiveDialogSubText];
					if (dialogdocument.hDocumentAsset != null)
					{
						if (dialogdocument.bUseCustomDuration)
						{
							nInputDir = SGMenuNavigator.INPUTDIR.NONE;
							if (this.m_fTimeSinceTextChange > this.m_fTextCustomDuration)
							{
								if (this.m_nActiveDialogSubText < dialog.hDocuments.Count - 1)
								{
									flag5 = true;
								}
								else
								{
									bInteractButton = true;
								}
							}
							else
							{
								bInteractButton = false;
							}
						}
						else if (dialogdocument.hDocumentAsset.isAutoScrollDocument)
						{
							nInputDir = SGMenuNavigator.INPUTDIR.NONE;
							bool flag6 = false;
							if (this.m_hInteractDocument.GetAutoScrollTime() > dialogdocument.hDocumentAsset.autoScrollTime || flag6)
							{
								if (this.m_nActiveDialogSubText < dialog.hDocuments.Count - 1)
								{
									flag5 = true;
								}
								else
								{
									bInteractButton = true;
								}
								if (flag6)
								{
									SGFW.GameAudio.StopAllOnce(SGGameAudio.CHANNEL.ID.InteractUI, 0f);
								}
							}
							else if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
							{
								if (bInteractButton)
								{
									if (this.GotoDialog("Skip"))
									{
										bInteractButton = true;
										SGFW.GameAudio.StopAllOnce(SGGameAudio.CHANNEL.ID.InteractUI, 0f);
									}
									else
									{
										bInteractButton = false;
									}
								}
							}
							else
							{
								bInteractButton = false;
							}
						}
					}
				}
				if (bInteractButton)
				{
					this.m_bTextTransitionComplete = true;
					this.m_nActiveDialogSubText = dialog.hDocuments.Count;
				}
				else if ((flag5 || nInputDir == SGMenuNavigator.INPUTDIR.RIGHT) && this.m_nActiveDialogSubText < dialog.hDocuments.Count - 1)
				{
					List<Interact.DIALOGDOCUMENT> hDocuments = dialog.hDocuments;
					int num2 = this.m_nActiveDialogSubText + 1;
					this.m_nActiveDialogSubText = num2;
					Interact.DIALOGDOCUMENT dialogdocument2 = hDocuments[num2];
					this.SetDialogDocument(dialog, dialogdocument2);
					TransitionSettings documentNextPageTransition = interactShared.documentNextPageTransition;
					if (documentNextPageTransition != null)
					{
						levelLogic.SetGameViewTransition(documentNextPageTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					if (!flag)
					{
						dialog.hNextPageSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
					bDirectionInputReleasePending = true;
				}
				else if (nInputDir == SGMenuNavigator.INPUTDIR.LEFT && this.m_nActiveDialogSubText > 0)
				{
					List<Interact.DIALOGDOCUMENT> hDocuments2 = dialog.hDocuments;
					int num2 = this.m_nActiveDialogSubText - 1;
					this.m_nActiveDialogSubText = num2;
					Interact.DIALOGDOCUMENT dialogdocument3 = hDocuments2[num2];
					this.SetDialogDocument(dialog, dialogdocument3);
					TransitionSettings documentPrevPageTransition = interactShared.documentPrevPageTransition;
					if (documentPrevPageTransition != null)
					{
						levelLogic.SetGameViewTransition(documentPrevPageTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					if (!flag)
					{
						dialog.hPrevPageSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
					bDirectionInputReleasePending = true;
				}
				if (!this.m_bTextTransitionComplete && this.m_hInteractDocument != null && this.m_fTimeSinceTextChange > interactShared.documentChangeScrollDelay)
				{
					float num3 = SGFW.GameInput.GetAxis("VInput_MOVE", false);
					if (Mathf.Abs(num3) < interactShared.documentScrollThreshold)
					{
						num3 = 0f;
					}
					this.m_hInteractDocument.UpdateScroll(fDeltaTime, num3 * interactShared.scrollSpeed, interactShared.scrollLerp);
					this.m_hInteractDocument.TickAutoScrollTime(fDeltaTime);
					goto IL_18AB;
				}
				goto IL_18AB;
			}
			case Interact.DIALOG.TEXTMODE.Notebook:
			case Interact.DIALOG.TEXTMODE.PersonalHistory:
			{
				UIElement_Notebook hNotebook = this.m_hNotebook;
				if (hNotebook != null)
				{
					hNotebook.MarkUpdatePending();
				}
				if (bInteractButton)
				{
					if (hNotebook != null)
					{
						hNotebook.OnCloseNotebook();
					}
					this.m_bTextTransitionComplete = true;
					goto IL_18AB;
				}
				if (!(hNotebook != null))
				{
					goto IL_18AB;
				}
				if (nInputDir == SGMenuNavigator.INPUTDIR.LEFT && !hNotebook.IsFirstPage())
				{
					hNotebook.RequestPrevPage();
					TransitionSettings documentPrevPageTransition2 = interactShared.documentPrevPageTransition;
					if (documentPrevPageTransition2 != null)
					{
						levelLogic.SetGameViewTransition(documentPrevPageTransition2, FuzzyTransition.TransitionType.Interact, 0f);
						goto IL_18AB;
					}
					goto IL_18AB;
				}
				else
				{
					if (nInputDir != SGMenuNavigator.INPUTDIR.RIGHT || hNotebook.IsLastPage())
					{
						goto IL_18AB;
					}
					hNotebook.RequestNextPage();
					TransitionSettings documentNextPageTransition2 = interactShared.documentNextPageTransition;
					if (documentNextPageTransition2 != null)
					{
						levelLogic.SetGameViewTransition(documentNextPageTransition2, FuzzyTransition.TransitionType.Interact, 0f);
						goto IL_18AB;
					}
					goto IL_18AB;
				}
				break;
			}
			case Interact.DIALOG.TEXTMODE.Computer:
			{
				if (!(this.m_hComputer != null))
				{
					goto IL_18AB;
				}
				this.m_hComputer.OnUpdate(fDeltaTime, bInteractButton);
				UIElement_Computer.MenuAction menuAction;
				Interact.EVENT @event;
				if (!this.m_hComputer.ConsumeMenuAction(out menuAction, out @event))
				{
					goto IL_18AB;
				}
				switch (menuAction)
				{
				case UIElement_Computer.MenuAction.ExitMenu:
					this.m_bTextTransitionComplete = true;
					goto IL_18AB;
				case UIElement_Computer.MenuAction.RunEvent:
					this.m_bTextTransitionComplete = true;
					this.m_hEventQueue.Add(@event);
					goto IL_18AB;
				case UIElement_Computer.MenuAction.InsertDisc:
					dialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedInventoryWantsReturn;
					levelLogic.RequestInsertDisc();
					this.m_bTextTransitionComplete = true;
					goto IL_18AB;
				case UIElement_Computer.MenuAction.TriggerDiscInteract:
				{
					this.m_bTextTransitionComplete = true;
					InventoryItem itemDisc = this.m_hComputer.GetItemDisc();
					this.m_bAllowGetComputerSceneInteracts = true;
					Interact interact3;
					if (this.GetInventoryInteract(itemDisc, out interact3))
					{
						this.m_hActiveInteract.CancelHighlight(true);
						levelLogic.RequestInteract(interact3, false);
						int i = 0;
						int count = interact3.hDialogs.Count;
						while (i < count)
						{
							if (interact3.hDialogs[i].nTextMode == Interact.DIALOG.TEXTMODE.AdventureGame)
							{
								dialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedInteractWantsReturn;
							}
							i++;
						}
						if ((dialog.m_nRuntimeRequestFlags & Interact.DialogRequestFlags.RequestedInteractWantsReturn) != Interact.DialogRequestFlags.None)
						{
							levelLogic.GetLorelei().SetReturnToInteract(this.m_hActiveInteract);
						}
					}
					this.m_bAllowGetComputerSceneInteracts = false;
					goto IL_18AB;
				}
				case UIElement_Computer.MenuAction.ShowStatistics:
					this.m_bTextTransitionComplete = !this.GotoDialog("Statistics");
					goto IL_18AB;
				default:
					goto IL_18AB;
				}
				break;
			}
			case Interact.DIALOG.TEXTMODE.MiniGame:
			{
				if (!(dialog.hMiniGame.hInterface != null))
				{
					goto IL_18AB;
				}
				dialog.hMiniGame.hInterface.OnUpdate(fDeltaTime);
				List<Interact.EVENT> queuedEvents = dialog.hMiniGame.hInterface.GetQueuedEvents();
				if (queuedEvents.Count > 0)
				{
					this.QueueEvents(queuedEvents, false);
					queuedEvents.Clear();
				}
				if (dialog.hMiniGame.hInterface.IsFinished())
				{
					this.m_bTextTransitionComplete = true;
					dialog.hMiniGame.hInterface.OnDeactivate();
					goto IL_18AB;
				}
				goto IL_18AB;
			}
			case Interact.DIALOG.TEXTMODE.PhotographicMemory:
			{
				if (!(this.m_hPhotographicMemory != null))
				{
					goto IL_18AB;
				}
				switch (nInputDir)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					this.m_hPhotographicMemory.MenuUp();
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					this.m_hPhotographicMemory.MenuRight();
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
					this.m_hPhotographicMemory.MenuDown();
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					this.m_hPhotographicMemory.MenuLeft();
					break;
				}
				TransitionSettings activeDialogShowTransition = this.GetActiveDialogShowTransition(false);
				global::UnityEngine.Object @object;
				switch (this.m_hPhotographicMemory.OnUpdate(fDeltaTime, bInteractButton, out @object))
				{
				case UIElement_PhotographicMemory.MemoryAction.Back:
				{
					if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsPhotographicMemoriesOnly())
					{
						levelLogic.OnContemplateMemoriesCompleted();
						this.m_bTextTransitionComplete = true;
						goto IL_18AB;
					}
					bool flag7 = this.GotoDialog("Contemplate");
					if (flag7)
					{
						levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					this.m_bTextTransitionComplete = !flag7;
					goto IL_18AB;
				}
				case UIElement_PhotographicMemory.MemoryAction.ShowInteract:
				{
					GameObject gameObject = @object as GameObject;
					Interact interact4;
					if (gameObject != null && this.m_hDynamicInteractLookup.TryGetValue(gameObject, out interact4))
					{
						levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
						levelLogic.RequestInteract(interact4, false);
						levelLogic.GetLorelei().SetReturnToInteract(this.m_hActiveInteract);
						dialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedMemoryWantsReturn;
						this.m_bTextTransitionComplete = true;
						goto IL_18AB;
					}
					bool flag8 = this.GotoDialog("Contemplate");
					if (flag8)
					{
						levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					this.m_bTextTransitionComplete = !flag8;
					goto IL_18AB;
				}
				case UIElement_PhotographicMemory.MemoryAction.ShowDocument:
				{
					dialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedMemoryWantsReturn;
					Interact.DIALOG dialog2;
					if (!this.m_hDocumentToInteractDialog.TryGetValue(@object as DocumentAsset, out dialog2))
					{
						goto IL_18AB;
					}
					int num4 = this.m_hActiveInteract.FindDialogByDesc("Show Document");
					if (num4 != -1)
					{
						DocumentInteractGenerator.CopyDocumentNeeds(dialog2, this.m_hActiveInteract.hDialogs[num4], false, true);
						bool flag9 = this.GotoDialog(num4);
						if (flag9)
						{
							levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
						}
						this.m_bTextTransitionComplete = !flag9;
						goto IL_18AB;
					}
					goto IL_18AB;
				}
				case UIElement_PhotographicMemory.MemoryAction.ShowAdventureMemory:
				{
					dialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedMemoryWantsReturn;
					int num5 = this.m_hActiveInteract.FindDialogByDesc("ShowAdventureMemory");
					if (num5 != -1)
					{
						this.m_hActiveInteract.hDialogs[num5].hAdventureGame.hScenario = (AdventureGameScenario)@object;
						bool flag10 = this.GotoDialog(num5);
						if (flag10)
						{
							levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
						}
						this.m_bTextTransitionComplete = !flag10;
						goto IL_18AB;
					}
					goto IL_18AB;
				}
				case UIElement_PhotographicMemory.MemoryAction.ShowMapMemory:
				{
					dialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedMemoryWantsReturn;
					int num6 = this.m_hActiveInteract.FindDialogByDesc("ShowMapMemory");
					if (num6 != -1)
					{
						this.m_hActiveInteract.hDialogs[num6].hMap.hMap = (FuzzyMap)@object;
						bool flag11 = this.GotoDialog(num6);
						if (flag11)
						{
							levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
						}
						this.m_bTextTransitionComplete = !flag11;
						goto IL_18AB;
					}
					goto IL_18AB;
				}
				default:
					goto IL_18AB;
				}
				break;
			}
			case Interact.DIALOG.TEXTMODE.AdventureGame:
				if (this.m_hAdventureLogic != null)
				{
					if (!this.m_hAdventureLogic.OnUpdate(fDeltaTime, false))
					{
						this.m_hAdventureLogic.OnHide();
						this.m_bTextTransitionComplete = true;
					}
					List<Interact.EVENT> pendingEventsList = this.m_hAdventureLogic.GetPendingEventsList();
					this.QueueEvents(pendingEventsList, false);
					pendingEventsList.Clear();
					goto IL_18AB;
				}
				this.m_bTextTransitionComplete = true;
				goto IL_18AB;
			case Interact.DIALOG.TEXTMODE.Map:
				if (!(this.m_hMapLogic != null))
				{
					this.m_bTextTransitionComplete = true;
					goto IL_18AB;
				}
				if (!this.m_hMapLogic.OnUpdate(fDeltaTime, bInteractButton))
				{
					this.m_hMapLogic.CloseMap();
					this.m_bTextTransitionComplete = true;
					goto IL_18AB;
				}
				goto IL_18AB;
			default:
				if (textmode != Interact.DIALOG.TEXTMODE.Contemplate)
				{
					goto IL_18AB;
				}
				break;
			}
			TextPreset textPreset = ((this.m_hInteractScreen != null) ? this.m_hInteractScreen.GetTextPreset() : null);
			TextPreset textPreset2 = textPreset;
			float num7 = num;
			this.m_hInteractScreen.SetCurrentInteractScreenTime(this.m_fTimeSinceDialogChange);
			if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.TextsAndOptions)
			{
				Interact.DIALOG.TEXTSANDOPTIONSMODE nTextAndOptionsMode = dialog.nTextAndOptionsMode;
				if (nTextAndOptionsMode != Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion)
				{
					if (nTextAndOptionsMode == Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestionPreview)
					{
						if (interactShared.observationQuestionTextPreset != null)
						{
							textPreset2 = interactShared.observationQuestionTextPreset;
						}
						if (this.m_fTimeSinceTextChange < 0.5f)
						{
							flag2 = false;
							inputdir = SGMenuNavigator.INPUTDIR.NONE;
						}
						if (this.m_bActiveDialogOptionConfirmed)
						{
							num7 *= 1f - Mathf.Clamp01(this.m_fTimeSinceOptionConfirmed / Mathf.Max(Mathf.Epsilon, interactShared.observationQuestionFadeOutTime));
						}
					}
				}
				else
				{
					if (interactShared.observationQuestionTextPreset != null)
					{
						textPreset2 = interactShared.observationQuestionTextPreset;
					}
					float num8 = interactShared.observationQuestionFadeInTime + interactShared.observationQuestionAnimationDelay;
					float observationAnswersFadeInDelay = interactShared.observationAnswersFadeInDelay;
					if (this.m_fTimeSinceTextChange < observationAnswersFadeInDelay)
					{
						flag2 = false;
						inputdir = SGMenuNavigator.INPUTDIR.NONE;
					}
					int num9 = 0;
					if (this.m_fTimeSinceTextChange > interactShared.observationAnswerFadeInTime + interactShared.observationQuestionAnimationDelay)
					{
						num9 = 1;
					}
					if (num9 != 0)
					{
						if (num9 == 1)
						{
							num7 = interactShared.observationQuestionAnimationAlpha.Evaluate((this.m_fTimeSinceTextChange - num8) / Mathf.Max(Mathf.Epsilon, interactShared.observationQuestionFadeInTime));
						}
					}
					else
					{
						num7 = interactShared.observationQuestionAnimationFadeIn.Evaluate(this.m_fTimeSinceTextChange / Mathf.Max(Mathf.Epsilon, interactShared.observationQuestionFadeInTime));
					}
					num = interactShared.observationAnswersTextFade.Evaluate((this.m_fTimeSinceTextChange - observationAnswersFadeInDelay) / Mathf.Max(Mathf.Epsilon, interactShared.observationAnswerFadeInTime));
					if (this.m_bActiveDialogOptionConfirmed)
					{
						num7 *= 1f - Mathf.Clamp01(this.m_fTimeSinceOptionConfirmed / Mathf.Max(Mathf.Epsilon, interactShared.observationQuestionFadeOutTime));
					}
				}
			}
			if (this.m_hInteractScreen != null)
			{
				this.m_hInteractScreen.SetAlphaScaler(1f);
				if (textPreset2 != null)
				{
					this.m_hInteractScreen.SetHeaderRenderData(num7, textPreset2.colorEmissive, textPreset2.colorEmissive2);
				}
				else
				{
					this.m_hInteractScreen.SetHeaderRenderData(num7, interactShared.dialogTextColor01, interactShared.dialogTextColor02);
				}
			}
			int count2 = this.m_hActiveDialogOptions.Count;
			if (count2 > 0)
			{
				this.m_fTimeSinceOptionChange += fDeltaTime;
				this.m_fTimeSinceOptionConfirmed += fDeltaTime;
				if (!this.m_bActiveDialogOptionConfirmed)
				{
					if (num > 0.8f || this.IsAutoSkipEnabled())
					{
						if (count2 > 1 && inputdir == SGMenuNavigator.INPUTDIR.UP)
						{
							this.m_fTimeSinceOptionChange = 0f;
							this.m_nActiveDialogSelectedOption--;
							if (this.m_nActiveDialogSelectedOption < 0)
							{
								this.m_nActiveDialogSelectedOption = count2 - 1;
							}
							if (!flag)
							{
								interactShared.dialogOptionSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
							}
							if (this.m_hActiveInteract.OnInteractOptionSelectionChangedCallback != null)
							{
								this.m_hActiveInteract.OnInteractOptionSelectionChangedCallback(this.m_hActiveInteract, dialog, this.m_nActiveDialogSelectedOption);
							}
						}
						else if (count2 > 1 && inputdir == SGMenuNavigator.INPUTDIR.DOWN)
						{
							this.m_fTimeSinceOptionChange = 0f;
							this.m_nActiveDialogSelectedOption++;
							if (this.m_nActiveDialogSelectedOption > count2 - 1)
							{
								this.m_nActiveDialogSelectedOption = 0;
							}
							if (!flag)
							{
								interactShared.dialogOptionSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
							}
							if (this.m_hActiveInteract.OnInteractOptionSelectionChangedCallback != null)
							{
								this.m_hActiveInteract.OnInteractOptionSelectionChangedCallback(this.m_hActiveInteract, dialog, this.m_nActiveDialogSelectedOption);
							}
						}
						else if (flag2)
						{
							this.m_fTimeSinceOptionChange = 0.2f;
							this.m_fTimeSinceOptionConfirmed = 0f;
							this.m_bActiveDialogOptionConfirmed = true;
							Interact.DIALOGTEXT dialogtext = dialog.hTexts[this.m_nActiveDialogSubText];
							dialogtext.nLastSelectedOption = this.m_nActiveDialogSelectedOption;
							Interact.DIALOGOPTION dialogoption = this.m_hActiveDialogOptions[this.m_nActiveDialogSelectedOption];
							List<Interact.EVENT> currentEvents = dialogoption.GetCurrentEvents(false);
							if (dialogoption.bConsumeOption)
							{
								dialogoption.bOptionIsConsumed = true;
							}
							if (dialogoption.sText == "[INTERACT]" && FuzzyGameState.LoreleiState.l_hLastInteractInRange != null)
							{
								for (int j = 0; j < currentEvents.Count; j++)
								{
									Interact.EVENT event2 = currentEvents[j];
									if (event2.nType == Interact.EVENT.TYPE.Interact)
									{
										event2.hReference = FuzzyGameState.LoreleiState.l_hLastInteractInRange;
										break;
									}
								}
							}
							if (!flag)
							{
								interactShared.dialogOptionConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
								if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.TextsAndOptions && dialog.nTextAndOptionsMode == Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion && interactShared.observationAnswerTransition != null)
								{
									levelLogic.SetGameViewTransition(interactShared.observationAnswerTransition, FuzzyTransition.TransitionType.Interact, 0f);
								}
							}
							if (dialogoption.hFollowingTexts.Count > 0)
							{
								this.QueueFollowingTexts(dialogoption, dialogtext.hGameViewFog, dialogtext.hGameViewTransition);
							}
							else if (currentEvents.Count > 0)
							{
								this.m_bActiveDialogOptionEventsPending = true;
							}
							if (this.m_hActiveInteract.OnInteractOptionConfirmedCallback != null)
							{
								this.m_hActiveInteract.OnInteractOptionConfirmedCallback(this.m_hActiveInteract, dialog, this.m_nActiveDialogSelectedOption, this.m_hActiveDialogOptions.Count, this.m_fOptionConfirmFadeDuration);
							}
						}
					}
				}
				else if (this.m_fTimeSinceOptionConfirmed > this.m_fOptionConfirmFadeDuration)
				{
					this.m_bTextTransitionComplete = true;
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
					{
						CutsceneHandler.Instance.OnReset(false);
					}
					Interact.DIALOGOPTION dialogoption2 = this.m_hActiveDialogOptions[this.m_nActiveDialogSelectedOption];
					if (this.m_bActiveDialogOptionEventsPending)
					{
						this.m_bActiveDialogOptionEventsPending = false;
						this.QueueEvents(dialogoption2.GetCurrentEvents(true), true);
					}
					if (this.m_hActiveInteract.OnInteractOptionCompletedCallback != null)
					{
						this.m_hActiveInteract.OnInteractOptionCompletedCallback(this.m_hActiveInteract, dialog, this.m_nActiveDialogSelectedOption, this.m_hActiveDialogOptions.Count);
					}
				}
				float num10 = Mathf.Clamp01(this.m_fTimeSinceOptionChange / 0.2f);
				float num11 = 1f;
				float num12 = 1f;
				Color color;
				Color color2;
				Color color3;
				Color color4;
				if (textPreset != null)
				{
					color = textPreset.unselectedColorEmissive;
					color2 = textPreset.unselectedColorEmissive2;
					color3 = Color.Lerp(color, textPreset.selectedColorEmissive, num10);
					color4 = Color.Lerp(color2, textPreset.selectedColorEmissive2, num10);
					num11 = textPreset.unselectedAlphaMultiplier;
					num12 = Mathf.Lerp(num11, textPreset.selectedAlphaMultiplier, num10);
				}
				else
				{
					color = interactShared.dialogOptionColor01;
					color2 = interactShared.dialogOptionColor02;
					color3 = Color.Lerp(color, interactShared.dialogOptionSelectedColor01, num10);
					color4 = Color.Lerp(color2, interactShared.dialogOptionSelectedColor02, num10);
				}
				this.m_hInteractScreen.SetSelectedOption(this.m_nActiveDialogSelectedOption);
				this.m_hInteractScreen.SetTimeSinceOptionChanged(this.m_fTimeSinceOptionChange);
				if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
				{
					float num13 = num;
					if (this.m_bActiveDialogOptionConfirmed)
					{
						num13 *= 1f - Mathf.Clamp01(this.m_fTimeSinceOptionConfirmed / Mathf.Max(Mathf.Epsilon, this.m_fOptionConfirmFadeDuration));
					}
					if (this.m_hContemplateMain != null)
					{
						this.m_hContemplateMain.SetAlphaScaler(num13);
					}
				}
				for (int k = 0; k < count2; k++)
				{
					float num14 = num;
					if (this.m_bActiveDialogOptionConfirmed)
					{
						if (k != this.m_nActiveDialogSelectedOption)
						{
							num14 *= interactShared.dialogOptionNotSelectedAlpha;
							num14 *= 1f - Mathf.Clamp01(this.m_fTimeSinceOptionConfirmed / Mathf.Max(Mathf.Epsilon, interactShared.dialogOptionConfirmFadeTime));
						}
						else
						{
							num14 *= 1f - Mathf.Clamp01(this.m_fTimeSinceOptionConfirmed / Mathf.Max(Mathf.Epsilon, this.m_fOptionConfirmFadeDuration));
						}
					}
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate && this.m_hContemplateMain != null)
					{
						Interact.DIALOGOPTION dialogoption3 = this.m_hActiveDialogOptions[k];
						if (dialogoption3.bUseImage && dialogoption3.hImage == null)
						{
							if (this.m_nActiveDialogSelectedOption == k)
							{
								this.m_hContemplateMain.SetControllerRenderData(num14 * num12, color3, color4);
							}
							else
							{
								this.m_hContemplateMain.SetControllerRenderData(num14 * num11, color, color2);
							}
						}
					}
					if (this.m_hInteractScreen != null)
					{
						if (this.m_nActiveDialogSelectedOption == k)
						{
							this.m_hInteractScreen.SetOptionRenderData(k, num14 * num12, color3, color4);
						}
						else
						{
							this.m_hInteractScreen.SetOptionRenderData(k, num14 * num11, color, color2);
						}
					}
				}
			}
		}
		IL_18AB:
		this.m_hInteractScreen.SetTimeSinceTextChange(this.m_fTimeSinceTextChange);
		this.UpdateAudio(fDeltaTime);
		this.UpdatePendingInteractChanges();
		ProgressHandler.Instance.UpdatePendingProgress();
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0003AB90 File Offset: 0x00038D90
	private void UpdateAudio(float fDeltaTime)
	{
		if (this.KeepBackgroundLoops())
		{
			return;
		}
		for (int i = 0; i < this.m_hBackgroundLoopSounds.Count; i++)
		{
			InteractHandler.InteractBackgroundLoop interactBackgroundLoop = this.m_hBackgroundLoopSounds[i];
			if (i == this.m_nActiveBackgroundLoopSound)
			{
				interactBackgroundLoop.fTargetVolume = this.GetActiveDialogBackgroundLoopVolume();
				if (this.m_nActiveDialog != -1 && this.m_hDialogQueue[this.m_nActiveDialog].nTextAndOptionsMode == Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion && this.m_bActiveDialogOptionConfirmed)
				{
					interactBackgroundLoop.fTargetVolume = 0f;
				}
			}
			else
			{
				interactBackgroundLoop.fTargetVolume = 0f;
			}
			interactBackgroundLoop.AdjustVolume(fDeltaTime);
		}
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0003AC28 File Offset: 0x00038E28
	public void UpdatePendingInteractChanges()
	{
		if (this.m_hPendingInteractChanges.Count > 0)
		{
			int i = 0;
			int count = this.m_hPendingInteractChanges.Count;
			while (i < count)
			{
				InteractHandler.InteractFlagChange interactFlagChange = this.m_hPendingInteractChanges[i];
				if (interactFlagChange.m_bAdd)
				{
					this.m_hCurrentFlags.Add(interactFlagChange.m_sFlag);
					this.m_hInteractFlagsAdded.Add(interactFlagChange.m_sFlag);
				}
				else if (this.m_hCurrentFlags.Remove(interactFlagChange.m_sFlag))
				{
					this.m_hInteractFlagsRemoved.Add(interactFlagChange.m_sFlag);
				}
				i++;
			}
			for (int j = 0; j < this.m_hConditionalInteracts.Count; j++)
			{
				Interact interact = this.m_hConditionalInteracts[j];
				if (!interact.condition.IsTriggered())
				{
					List<string> remainingBlockingFlags = interact.condition.GetRemainingBlockingFlags();
					if (remainingBlockingFlags.Count > 0)
					{
						foreach (string text in this.m_hInteractFlagsRemoved)
						{
							remainingBlockingFlags.Remove(text);
						}
					}
				}
			}
			SGFW.GameLogic.LevelLogic.OnInteractFlagsChanged(this.m_hInteractFlagsAdded, this.m_hInteractFlagsRemoved);
			FuzzyAchievementHandler.CheckAchievementState();
			this.m_hInteractFlagsAdded.Clear();
			this.m_hInteractFlagsRemoved.Clear();
			this.m_hPendingInteractChanges.Clear();
		}
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0003AD98 File Offset: 0x00038F98
	public bool GetCharacterVisibility(Cutscene.Character nCharacter, out CharacterVisualMode.Mode nVisualMode)
	{
		bool flag = true;
		nVisualMode = CharacterVisualMode.Mode.DoNotOverride;
		if (this.m_hActiveInteract != null && this.m_nActiveDialog >= 0 && this.m_nActiveDialog < this.m_hDialogQueue.Count)
		{
			Interact.DIALOG dialog = this.m_hDialogQueue[this.m_nActiveDialog];
			flag = (dialog.hiddenCharacters & nCharacter) == Cutscene.Character.None;
			if (flag)
			{
				if (nCharacter <= Cutscene.Character.Renate)
				{
					switch (nCharacter)
					{
					case Cutscene.Character.Lorelei:
						nVisualMode = dialog.visualmodeCharacters[3];
						break;
					case Cutscene.Character.Renzo:
						nVisualMode = dialog.visualmodeCharacters[0];
						break;
					case (Cutscene.Character)3:
						break;
					case Cutscene.Character.Lorenzo:
						nVisualMode = dialog.visualmodeCharacters[2];
						break;
					default:
						if (nCharacter == Cutscene.Character.Renate)
						{
							nVisualMode = dialog.visualmodeCharacters[1];
						}
						break;
					}
				}
				else if (nCharacter != Cutscene.Character.Rudi)
				{
					if (nCharacter != Cutscene.Character.LoreleiOld)
					{
						if (nCharacter == Cutscene.Character.OwlGirl)
						{
							nVisualMode = dialog.visualmodeCharacters[6];
						}
					}
					else
					{
						nVisualMode = dialog.visualmodeCharacters[5];
					}
				}
				else
				{
					nVisualMode = dialog.visualmodeCharacters[4];
				}
			}
		}
		return flag;
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0003AEA3 File Offset: 0x000390A3
	public bool IsAutoSkipEnabled()
	{
		return false;
	}

	// Token: 0x04000889 RID: 2185
	private static InteractHandler l_hInstance;

	// Token: 0x0400088A RID: 2186
	public const string UICategoryInteract = "Interact_";

	// Token: 0x0400088B RID: 2187
	private SGGameUI m_hGameUI;

	// Token: 0x0400088C RID: 2188
	private MiniGameOS m_hMiniGameOSInstance;

	// Token: 0x0400088D RID: 2189
	private LatlePatchManager m_hPatchManager;

	// Token: 0x0400088E RID: 2190
	private UIElement_SGText m_hInteractSubtitle;

	// Token: 0x0400088F RID: 2191
	private UIElement_InteractScreen m_hInteractScreen;

	// Token: 0x04000890 RID: 2192
	private UIElement_DocumentAssetRenderer m_hInteractDocument;

	// Token: 0x04000891 RID: 2193
	private UIElement_ContemplateMain m_hContemplateMain;

	// Token: 0x04000892 RID: 2194
	private ContemplateLogic m_hContemplateLogic;

	// Token: 0x04000893 RID: 2195
	private AdventureGameLogic m_hAdventureLogic;

	// Token: 0x04000894 RID: 2196
	private FuzzyMapLogic m_hMapLogic;

	// Token: 0x04000895 RID: 2197
	private UIElement_Notebook m_hNotebook;

	// Token: 0x04000896 RID: 2198
	private UIElement_Computer m_hComputer;

	// Token: 0x04000897 RID: 2199
	private UIElement_Inventory m_hInventory;

	// Token: 0x04000898 RID: 2200
	private UIElement_WordInput m_hWordInput;

	// Token: 0x04000899 RID: 2201
	private UIElement_QuizInput m_hQuizInput;

	// Token: 0x0400089A RID: 2202
	private UIElement_PhotographicMemory m_hPhotographicMemory;

	// Token: 0x0400089B RID: 2203
	private UIElement_IntegerScaledImage m_hMiniGame;

	// Token: 0x0400089C RID: 2204
	private float m_fArrowAnimationTime;

	// Token: 0x0400089D RID: 2205
	private List<FuzzyLogicUI.DocumentArrowUI> m_hLeftArrows = new List<FuzzyLogicUI.DocumentArrowUI>(2);

	// Token: 0x0400089E RID: 2206
	private List<FuzzyLogicUI.DocumentArrowUI> m_hRightArrows = new List<FuzzyLogicUI.DocumentArrowUI>(2);

	// Token: 0x0400089F RID: 2207
	private Interact m_hActiveInteract;

	// Token: 0x040008A0 RID: 2208
	private Interact m_hPendingUseItemInteract;

	// Token: 0x040008A1 RID: 2209
	private InventoryItem m_hPendingUseRequiredItem;

	// Token: 0x040008A2 RID: 2210
	private InventoryItem m_hPendingComputerDiscItem;

	// Token: 0x040008A3 RID: 2211
	private InventoryItem m_hRecentInventoryItem;

	// Token: 0x040008A4 RID: 2212
	private string m_sRecentWordInput = string.Empty;

	// Token: 0x040008A5 RID: 2213
	private string m_sRecentQuizInput = string.Empty;

	// Token: 0x040008A6 RID: 2214
	private int m_nActiveDialog = -1;

	// Token: 0x040008A7 RID: 2215
	private int m_nActiveDialogSubText;

	// Token: 0x040008A8 RID: 2216
	private float m_fTimeSinceDialogChange = float.MaxValue;

	// Token: 0x040008A9 RID: 2217
	private List<Interact.EVENT> m_hLastSubTextEvents = new List<Interact.EVENT>(32);

	// Token: 0x040008AA RID: 2218
	private int m_nActiveDialogSelectedOption = -1;

	// Token: 0x040008AB RID: 2219
	private bool m_bActiveDialogOptionConfirmed;

	// Token: 0x040008AC RID: 2220
	private bool m_bActiveDialogOptionEventsPending;

	// Token: 0x040008AD RID: 2221
	private List<Interact.DIALOGOPTION> m_hActiveDialogOptions = new List<Interact.DIALOGOPTION>(32);

	// Token: 0x040008AE RID: 2222
	private FogSettings m_hActiveDialogFogOverride;

	// Token: 0x040008AF RID: 2223
	private RoomParent m_hActiveDialogTeleportRoom;

	// Token: 0x040008B0 RID: 2224
	private float m_fActiveSubtitleDuration = -1f;

	// Token: 0x040008B1 RID: 2225
	private InteractSubtitleCamera m_hActiveSubtitleCamera = new InteractSubtitleCamera();

	// Token: 0x040008B2 RID: 2226
	private Transform m_hActiveSubtitleTargetTransform;

	// Token: 0x040008B3 RID: 2227
	private Transform m_hActiveSubtitleTargetLookAtTransform;

	// Token: 0x040008B4 RID: 2228
	private float m_fActiveSubtitlePointOfInterestScaler;

	// Token: 0x040008B5 RID: 2229
	private Transform m_hActiveSubtitlePointOfInterestTransform;

	// Token: 0x040008B6 RID: 2230
	private Transform m_hLastLoreleiComputerTransform;

	// Token: 0x040008B7 RID: 2231
	private int m_nActiveBackgroundLoopSound = -1;

	// Token: 0x040008B8 RID: 2232
	private bool m_bHasDefaultBackgroundLoopSound;

	// Token: 0x040008B9 RID: 2233
	private SGPooledList<InteractHandler.InteractBackgroundLoop> m_hBackgroundLoopSounds = new SGPooledList<InteractHandler.InteractBackgroundLoop>(new SGObjectPool<InteractHandler.InteractBackgroundLoop>(null));

	// Token: 0x040008BA RID: 2234
	private bool m_bTextTransitionComplete;

	// Token: 0x040008BB RID: 2235
	private bool m_bTextTransitionFirstFrame;

	// Token: 0x040008BC RID: 2236
	private uint m_nRunningCutsceneHandle = 1U;

	// Token: 0x040008BD RID: 2237
	private float m_fTextCustomDuration = -1f;

	// Token: 0x040008BE RID: 2238
	private float m_fTimeSinceTextChange = float.MaxValue;

	// Token: 0x040008BF RID: 2239
	private float m_fTimeSinceOptionChange = float.MaxValue;

	// Token: 0x040008C0 RID: 2240
	private float m_fTimeSinceOptionConfirmed = float.MaxValue;

	// Token: 0x040008C1 RID: 2241
	private float m_fOptionConfirmFadeDuration;

	// Token: 0x040008C2 RID: 2242
	private List<Interact.DIALOG> m_hDialogQueue = new List<Interact.DIALOG>(16);

	// Token: 0x040008C3 RID: 2243
	private HashSet<string> m_hCurrentFlags = new HashSet<string>(256);

	// Token: 0x040008C4 RID: 2244
	private int m_nAquiredAmount;

	// Token: 0x040008C5 RID: 2245
	private int m_nItemDollarCount;

	// Token: 0x040008C6 RID: 2246
	private int m_nDollarsFound;

	// Token: 0x040008C7 RID: 2247
	private int[] m_hDollarsFoundInLocation = new int[8];

	// Token: 0x040008C8 RID: 2248
	private int m_nCachedDollarsFound;

	// Token: 0x040008C9 RID: 2249
	private string m_sCachedDollarsFound = "0";

	// Token: 0x040008CA RID: 2250
	private int[] m_hDollarsFoundInLocationStringCache = new int[12];

	// Token: 0x040008CB RID: 2251
	private string[] m_hDollarsFoundInLocationString = new string[12];

	// Token: 0x040008CC RID: 2252
	private SaveGameObjectLookup m_hSaveGameObjectLookup;

	// Token: 0x040008CD RID: 2253
	private SGUniqueList<InventoryItem> m_hCurrentItems = new SGUniqueList<InventoryItem>(64);

	// Token: 0x040008CE RID: 2254
	private SGPooledList<InteractHandler.NotebookEntryState> m_hNotebookEntries = new SGPooledList<InteractHandler.NotebookEntryState>(InteractHandler.NotebookEntryState.l_hPool);

	// Token: 0x040008CF RID: 2255
	private SGPooledList<InteractHandler.PersonalHistoryEntry> m_hPersonalHistoryEntries = new SGPooledList<InteractHandler.PersonalHistoryEntry>(InteractHandler.PersonalHistoryEntry.l_hPool);

	// Token: 0x040008D0 RID: 2256
	private List<InventoryItem> m_hPersonalHistoryItems = new List<InventoryItem>(32);

	// Token: 0x040008D1 RID: 2257
	private bool m_bEventChangedFlags;

	// Token: 0x040008D2 RID: 2258
	private List<InteractHandler.InteractFlagChange> m_hPendingInteractChanges = new List<InteractHandler.InteractFlagChange>(16);

	// Token: 0x040008D3 RID: 2259
	private List<Interact.EVENT> m_hEventQueue = new List<Interact.EVENT>(64);

	// Token: 0x040008D4 RID: 2260
	private List<Interact> m_hInteractsInScene = new List<Interact>(32);

	// Token: 0x040008D5 RID: 2261
	private List<Interact> m_hConditionalInteracts = new List<Interact>(32);

	// Token: 0x040008D6 RID: 2262
	private List<GameObject> m_hEventObjectLookup = new List<GameObject>(16);

	// Token: 0x040008D7 RID: 2263
	private Dictionary<GameObject, SaveHandler.OBJECTSTATE> m_hEventObjectStates = new Dictionary<GameObject, SaveHandler.OBJECTSTATE>(16);

	// Token: 0x040008D8 RID: 2264
	private Collider[] m_hCloseRangeColliders = new Collider[16];

	// Token: 0x040008D9 RID: 2265
	private Dictionary<Collider, Interact> m_hInteractColliderLookup = new Dictionary<Collider, Interact>();

	// Token: 0x040008DA RID: 2266
	private Dictionary<GameObject, Interact> m_hDynamicInteractLookup = new Dictionary<GameObject, Interact>();

	// Token: 0x040008DB RID: 2267
	private string m_sPhoneBookName = "Herr Schneider";

	// Token: 0x040008DC RID: 2268
	private bool m_bAllowGetComputerSceneInteracts;

	// Token: 0x040008DD RID: 2269
	private bool m_bPendingUseItemHasComputerTarget;

	// Token: 0x040008DE RID: 2270
	private Dictionary<DocumentAsset, Interact.DIALOG> m_hDocumentToInteractDialog = new Dictionary<DocumentAsset, Interact.DIALOG>();

	// Token: 0x040008DF RID: 2271
	private Dictionary<DocumentAsset, DocumentAsset> m_hDocumentRemapping = new Dictionary<DocumentAsset, DocumentAsset>();

	// Token: 0x040008E0 RID: 2272
	public const string TEXTTAG_ROOM = "[Room]";

	// Token: 0x040008E1 RID: 2273
	public const string TEXTTAG_AMOUNT = "[Amount]";

	// Token: 0x040008E2 RID: 2274
	public const string TEXTTAG_MAILORDER = "[MAILORDER]";

	// Token: 0x040008E3 RID: 2275
	public const string TEXTTAG_BOLTNUMBER = "[BOLTNUMBER]";

	// Token: 0x040008E4 RID: 2276
	public const string TEXTTAG_CLOCKPUZZLE = "[CLOCKPUZZLE]";

	// Token: 0x040008E5 RID: 2277
	public const string TEXTTAG_HAUSMEISTER = "[HAUSMEISTER]";

	// Token: 0x040008E6 RID: 2278
	public const string TEXTTAG_ESPRESSOCLUB = "[ESPRESSOCLUB]";

	// Token: 0x040008E7 RID: 2279
	public const string TEXTTAG_PHONEBOOKNAME = "[PHONEBOOKNAME]";

	// Token: 0x040008E8 RID: 2280
	public const string TEXTTAG_LORENZO_DATE = "[LORENZO_DATE]";

	// Token: 0x040008E9 RID: 2281
	public const string TEXTTAG_RENATE_DATE = "[RENATE_DATE]";

	// Token: 0x040008EA RID: 2282
	public const string TEXTTAG_RENZO_DATE = "[RENZO_DATE]";

	// Token: 0x040008EB RID: 2283
	public const string TEXTTAG_LORELEI_DATE = "[LORELEI_DATE]";

	// Token: 0x040008EC RID: 2284
	public const string TEXTTAG_LUNAR_DATE_01 = "[LUNAR_DATE01]";

	// Token: 0x040008ED RID: 2285
	public const string TEXTTAG_LUNAR_DATE_02 = "[LUNAR_DATE02]";

	// Token: 0x040008EE RID: 2286
	public const string TEXTTAG_LUNAR_DATE_03 = "[LUNAR_DATE03]";

	// Token: 0x040008EF RID: 2287
	public const string TEXTTAG_LUNAR_DATE_04 = "[LUNAR_DATE04]";

	// Token: 0x040008F0 RID: 2288
	public const string TEXTTAG_LUNAR_DATE_05 = "[LUNAR_DATE05]";

	// Token: 0x040008F1 RID: 2289
	private const string TEXTTAG_MAPTUBE_HINT_01 = "[MAPTUBE_HINT_01]";

	// Token: 0x040008F2 RID: 2290
	private const string TEXTTAG_MAPTUBE_HINT_02_01 = "[MAPTUBE_HINT_02_01]";

	// Token: 0x040008F3 RID: 2291
	private const string TEXTTAG_MAPTUBE_HINT_02_02 = "[MAPTUBE_HINT_02_02]";

	// Token: 0x040008F4 RID: 2292
	private const string TEXTTAG_MAPTUBE_HINT_02_03 = "[MAPTUBE_HINT_02_03]";

	// Token: 0x040008F5 RID: 2293
	private const string TEXTTAG_MAPTUBE_HINT_02_04 = "[MAPTUBE_HINT_02_04]";

	// Token: 0x040008F6 RID: 2294
	private const string TEXTTAG_MAPTUBE_HINT_02_05 = "[MAPTUBE_HINT_02_05]";

	// Token: 0x040008F7 RID: 2295
	private const string TEXTTAG_MAPTUBE_HINT_02_06 = "[MAPTUBE_HINT_02_06]";

	// Token: 0x040008F8 RID: 2296
	private const string TEXTTAG_MAPTUBE_HINT_02_07 = "[MAPTUBE_HINT_02_07]";

	// Token: 0x040008F9 RID: 2297
	private const string TEXTTAG_MAPTUBE_HINT_05_01 = "[MAPTUBE_HINT_05_01]";

	// Token: 0x040008FA RID: 2298
	private const string TEXTTAG_MAPTUBE_HINT_05_02 = "[MAPTUBE_HINT_05_02]";

	// Token: 0x040008FB RID: 2299
	private const string TEXTTAG_MAPTUBE_HINT_05_03 = "[MAPTUBE_HINT_05_03]";

	// Token: 0x040008FC RID: 2300
	private const string TEXTTAG_MAPTUBE_HINT_05_04 = "[MAPTUBE_HINT_05_04]";

	// Token: 0x040008FD RID: 2301
	private const string TEXTTAG_MAPTUBE_HINT_05_05 = "[MAPTUBE_HINT_05_05]";

	// Token: 0x040008FE RID: 2302
	private const string TEXTTAG_MAPTUBE_HINT_05_06 = "[MAPTUBE_HINT_05_06]";

	// Token: 0x040008FF RID: 2303
	private const string TEXTTAG_MAPTUBE_HINT_05_07 = "[MAPTUBE_HINT_05_07]";

	// Token: 0x04000900 RID: 2304
	private const string TEXTTAG_MAPTUBE_HINT_05_08 = "[MAPTUBE_HINT_05_08]";

	// Token: 0x04000901 RID: 2305
	private const string TEXTTAG_MAPTUBE_HINT_05_09 = "[MAPTUBE_HINT_05_09]";

	// Token: 0x04000902 RID: 2306
	private const string TEXTTAG_MAPTUBE_HINT_05_10 = "[MAPTUBE_HINT_05_10]";

	// Token: 0x04000903 RID: 2307
	private const string TEXTTAG_CAVEDIRECTION_01 = "[CAVEDIRECTION01]";

	// Token: 0x04000904 RID: 2308
	private const string TEXTTAG_CAVEDIRECTION_02 = "[CAVEDIRECTION02]";

	// Token: 0x04000905 RID: 2309
	private const string TEXTTAG_CAVEDIRECTION_03 = "[CAVEDIRECTION03]";

	// Token: 0x04000906 RID: 2310
	private const string TEXTTAG_CAVEDIRECTION_04 = "[CAVEDIRECTION04]";

	// Token: 0x04000907 RID: 2311
	private const string TEXTTAG_CAVEDIRECTION_05 = "[CAVEDIRECTION05]";

	// Token: 0x04000908 RID: 2312
	private const string TEXTTAG_CAVEDIRECTION_06 = "[CAVEDIRECTION06]";

	// Token: 0x04000909 RID: 2313
	private const string TEXTTAG_CAVEDIRECTION_07 = "[CAVEDIRECTION07]";

	// Token: 0x0400090A RID: 2314
	private const string TEXTTAG_CAVE_FIRSTDIR = "[CAVE_FIRST_DIR]";

	// Token: 0x0400090B RID: 2315
	private const string TEXTTAG_CAVE_THEN_DIR = "[CAVE_THEN_DIR]";

	// Token: 0x0400090C RID: 2316
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_01 = "[CONSOLE01_UP01]";

	// Token: 0x0400090D RID: 2317
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_02 = "[CONSOLE01_UP02]";

	// Token: 0x0400090E RID: 2318
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_03 = "[CONSOLE01_DOWN01]";

	// Token: 0x0400090F RID: 2319
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_04 = "[CONSOLE01_DOWN02]";

	// Token: 0x04000910 RID: 2320
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_05 = "[CONSOLE01_LEFT01]";

	// Token: 0x04000911 RID: 2321
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_06 = "[CONSOLE01_LEFT02]";

	// Token: 0x04000912 RID: 2322
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_07 = "[CONSOLE01_RIGHT01]";

	// Token: 0x04000913 RID: 2323
	private const string TEXTTAG_CONSOLECONTROLLER_HINT_08 = "[CONSOLE01_RIGHT02]";

	// Token: 0x04000914 RID: 2324
	public const string TEXTTAG_ADVENTURERUNE_01 = "[ADVENTURERUNE01]";

	// Token: 0x04000915 RID: 2325
	public const string TEXTTAG_ADVENTURERUNE_02 = "[ADVENTURERUNE02]";

	// Token: 0x04000916 RID: 2326
	public const string TEXTTAG_ADVENTURERUNE_03 = "[ADVENTURERUNE03]";

	// Token: 0x04000917 RID: 2327
	public const string TEXTTAG_ADVENTURERUNE_04 = "[ADVENTURERUNE04]";

	// Token: 0x04000918 RID: 2328
	public const string TEXTTAG_ADVENTURERUNE_05 = "[ADVENTURERUNE05]";

	// Token: 0x04000919 RID: 2329
	public const string TEXTTAG_PLAYTIME = "[PLAYTIME]";

	// Token: 0x0400091A RID: 2330
	public const string TEXTTAG_TRUTHRECOVERY = "[TRUTHRECOVERY]";

	// Token: 0x0400091B RID: 2331
	public const string TEXTTAG_DOLLARSFOUND = "[DOLLARSFOUND]";

	// Token: 0x0400091C RID: 2332
	private const string TEXTTAG_SHORTCUT_TOTAL = "[SHORTCUT_TOTAL]";

	// Token: 0x0400091D RID: 2333
	private const string TEXTTAG_SHORTCUT_COMPLETED = "[SHORTCUT_COMPLETED]";

	// Token: 0x0400091E RID: 2334
	public const string TEXTTAG_QUIZ_QUESTION = "[QUIZ_QUESTION]";

	// Token: 0x0400091F RID: 2335
	public const string TEXTTAG_QUIZ_TOTAL = "[QUIZ_TOTAL]";

	// Token: 0x04000920 RID: 2336
	public const string TEXTTAG_QUIZ_COMPLETED = "[QUIZ_COMPLETED]";

	// Token: 0x04000921 RID: 2337
	private static string POSE_DANCE_ANIMSTATE = "Pose_Dance";

	// Token: 0x04000922 RID: 2338
	private HashSet<string> m_hInteractFlagsAdded = new HashSet<string>(32);

	// Token: 0x04000923 RID: 2339
	private HashSet<string> m_hInteractFlagsRemoved = new HashSet<string>(32);

	// Token: 0x020002AB RID: 683
	private struct InteractFlagChange
	{
		// Token: 0x06001C82 RID: 7298 RVA: 0x000E8173 File Offset: 0x000E6373
		public InteractFlagChange(string sFlag, bool bAdd)
		{
			this.m_sFlag = sFlag;
			this.m_bAdd = bAdd;
		}

		// Token: 0x04002357 RID: 9047
		public string m_sFlag;

		// Token: 0x04002358 RID: 9048
		public bool m_bAdd;
	}

	// Token: 0x020002AC RID: 684
	public enum NavigationElement
	{
		// Token: 0x0400235A RID: 9050
		None,
		// Token: 0x0400235B RID: 9051
		ArrowLeft,
		// Token: 0x0400235C RID: 9052
		ArrowRight
	}

	// Token: 0x020002AD RID: 685
	public enum NotebookEntryFlags
	{
		// Token: 0x0400235E RID: 9054
		None,
		// Token: 0x0400235F RID: 9055
		Active,
		// Token: 0x04002360 RID: 9056
		Strike
	}

	// Token: 0x020002AE RID: 686
	public class NotebookEntryState
	{
		// Token: 0x06001C83 RID: 7299 RVA: 0x000E8183 File Offset: 0x000E6383
		public InteractHandler.NotebookEntryState Copy()
		{
			return new InteractHandler.NotebookEntryState
			{
				m_hNotebookEntry = this.m_hNotebookEntry,
				m_nFlags = this.m_nFlags
			};
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x000E81A2 File Offset: 0x000E63A2
		public static void Reset(InteractHandler.NotebookEntryState hEntryAndState)
		{
			hEntryAndState.m_hNotebookEntry = null;
			hEntryAndState.m_nFlags = InteractHandler.NotebookEntryFlags.None;
		}

		// Token: 0x04002361 RID: 9057
		public NotebookEntry m_hNotebookEntry;

		// Token: 0x04002362 RID: 9058
		public InteractHandler.NotebookEntryFlags m_nFlags;

		// Token: 0x04002363 RID: 9059
		public static SGObjectPool<InteractHandler.NotebookEntryState> l_hPool = new SGObjectPool<InteractHandler.NotebookEntryState>(64, new SGObjectPool<InteractHandler.NotebookEntryState>.ResetFunction(InteractHandler.NotebookEntryState.Reset));
	}

	// Token: 0x020002AF RID: 687
	public class PersonalHistoryEntry
	{
		// Token: 0x06001C87 RID: 7303 RVA: 0x000E81D4 File Offset: 0x000E63D4
		public InteractHandler.PersonalHistoryEntry Copy()
		{
			return new InteractHandler.PersonalHistoryEntry
			{
				m_nTicks = this.m_nTicks,
				m_sText = this.m_sText
			};
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000E81F4 File Offset: 0x000E63F4
		public void GetText(List<string> hCombinedStrings, bool bIncludeTimeStamp)
		{
			if (bIncludeTimeStamp)
			{
				if (this.timeStamp.Ticks != this.m_nTicks || string.IsNullOrEmpty(this.m_sCachedTimeStampString))
				{
					this.timeStamp = new DateTime(this.m_nTicks);
					this.m_sCachedTimeStampString = SGTextHandler.GetTimeStampString(new DateTime?(this.timeStamp.ToLocalTime()));
				}
				hCombinedStrings.Add(this.m_sCachedTimeStampString);
				hCombinedStrings.Add(SGSpecialGlyph.NonBreakableSpaceString);
			}
			hCombinedStrings.Add(this.m_sText);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000E8273 File Offset: 0x000E6473
		public static void Reset(InteractHandler.PersonalHistoryEntry hEntry)
		{
			hEntry.m_nTicks = 0L;
			hEntry.m_sText = string.Empty;
			hEntry.m_sCachedTimeStampString = string.Empty;
		}

		// Token: 0x04002364 RID: 9060
		public long m_nTicks;

		// Token: 0x04002365 RID: 9061
		public string m_sText = string.Empty;

		// Token: 0x04002366 RID: 9062
		private DateTime timeStamp;

		// Token: 0x04002367 RID: 9063
		private string m_sCachedTimeStampString = string.Empty;

		// Token: 0x04002368 RID: 9064
		public static SGObjectPool<InteractHandler.PersonalHistoryEntry> l_hPool = new SGObjectPool<InteractHandler.PersonalHistoryEntry>(64, new SGObjectPool<InteractHandler.PersonalHistoryEntry>.ResetFunction(InteractHandler.PersonalHistoryEntry.Reset));
	}

	// Token: 0x020002B0 RID: 688
	private class InteractBackgroundLoop
	{
		// Token: 0x06001C8C RID: 7308 RVA: 0x000E82CB File Offset: 0x000E64CB
		public void ReturnToPool(bool bForceNoFadeOut)
		{
			this.bSilentPlay = true;
			this.fTargetVolume = 0f;
			this.fCurrentVolume = 0f;
			this.hLoopSound.Stop(true, 0f, bForceNoFadeOut);
			this.hLoopSound.Clear();
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000E8308 File Offset: 0x000E6508
		public void AdjustVolume(float fDeltaTime)
		{
			if (Mathf.Abs(this.fTargetVolume - this.fCurrentVolume) > 0.001f)
			{
				if (this.fCurrentVolume > this.fTargetVolume)
				{
					this.fCurrentVolume -= fDeltaTime * 8f;
					this.fCurrentVolume = Mathf.Max(this.fCurrentVolume, this.fTargetVolume);
				}
				else
				{
					if (!this.bSilentPlay)
					{
						this.fCurrentVolume += fDeltaTime * 8f;
						this.fCurrentVolume = Mathf.Min(this.fCurrentVolume, this.fTargetVolume);
					}
					this.bSilentPlay = false;
				}
			}
			else
			{
				this.fCurrentVolume = this.fTargetVolume;
			}
			this.hLoopSound.SetVolume(this.fCurrentVolume);
		}

		// Token: 0x04002369 RID: 9065
		public bool bSilentPlay = true;

		// Token: 0x0400236A RID: 9066
		public float fTargetVolume;

		// Token: 0x0400236B RID: 9067
		public float fCurrentVolume;

		// Token: 0x0400236C RID: 9068
		public SGScriptAudio hLoopSound = new SGScriptAudio();
	}

	// Token: 0x020002B1 RID: 689
	private static class DollarTagsLookup
	{
		// Token: 0x06001C8F RID: 7311 RVA: 0x000E83DC File Offset: 0x000E65DC
		public static bool ResolveTag(string sTag, ref string sContent)
		{
			string[] dollarLocationNames = InteractHandler.DollarTagsLookup.GetDollarLocationNames();
			int i = 0;
			int num = 8;
			while (i < num)
			{
				if (sTag == dollarLocationNames[i])
				{
					sContent = InteractSharedSettings.l_sDollarLocationTags[i];
					return true;
				}
				i++;
			}
			string[] dollarLocationFound = InteractHandler.DollarTagsLookup.GetDollarLocationFound();
			int j = 0;
			int num2 = 8;
			while (j < num2)
			{
				if (sTag == dollarLocationFound[j])
				{
					sContent = InteractHandler.Instance.GetDollarsFoundInLocation(j);
					return true;
				}
				j++;
			}
			string[] dollarLocationTotal = InteractHandler.DollarTagsLookup.GetDollarLocationTotal();
			int k = 0;
			int num3 = 8;
			while (k < num3)
			{
				if (sTag == dollarLocationTotal[k])
				{
					sContent = InteractHandler.Instance.GetDollarsTotalInLocation(k);
					return true;
				}
				k++;
			}
			return false;
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000E8484 File Offset: 0x000E6684
		public static bool CheckTextTag(char cFirstTagCharacter, string sText, int nStringIndex, ref string sTag)
		{
			if (cFirstTagCharacter != 'D')
			{
				return false;
			}
			string[] dollarLocationNames = InteractHandler.DollarTagsLookup.GetDollarLocationNames();
			int i = 0;
			int num = 8;
			while (i < num)
			{
				if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, dollarLocationNames[i], ref sTag))
				{
					return true;
				}
				i++;
			}
			string[] dollarLocationFound = InteractHandler.DollarTagsLookup.GetDollarLocationFound();
			int j = 0;
			int num2 = 8;
			while (j < num2)
			{
				if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, dollarLocationFound[j], ref sTag))
				{
					return true;
				}
				j++;
			}
			string[] dollarLocationTotal = InteractHandler.DollarTagsLookup.GetDollarLocationTotal();
			int k = 0;
			int num3 = 8;
			while (k < num3)
			{
				if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, dollarLocationTotal[k], ref sTag))
				{
					return true;
				}
				k++;
			}
			return false;
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x000E8518 File Offset: 0x000E6718
		private static string[] GetDollarLocationNames()
		{
			if (InteractHandler.DollarTagsLookup.l_hDollarLocationTags == null || InteractHandler.DollarTagsLookup.l_hDollarLocationTags.Length != 8)
			{
				InteractHandler.DollarTagsLookup.l_hDollarLocationTags = new string[8];
				int i = 0;
				int num = InteractHandler.DollarTagsLookup.l_hDollarLocationTags.Length;
				while (i < num)
				{
					InteractHandler.DollarTagsLookup.l_hDollarLocationTags[i] = string.Format("[DOLLARLOCATION_{0:00}_NAME]", i + 1);
					i++;
				}
			}
			return InteractHandler.DollarTagsLookup.l_hDollarLocationTags;
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x000E8574 File Offset: 0x000E6774
		private static string[] GetDollarLocationFound()
		{
			if (InteractHandler.DollarTagsLookup.l_hDollarsFoundLocationTags == null || InteractHandler.DollarTagsLookup.l_hDollarsFoundLocationTags.Length != 8)
			{
				InteractHandler.DollarTagsLookup.l_hDollarsFoundLocationTags = new string[8];
				int i = 0;
				int num = InteractHandler.DollarTagsLookup.l_hDollarsFoundLocationTags.Length;
				while (i < num)
				{
					InteractHandler.DollarTagsLookup.l_hDollarsFoundLocationTags[i] = string.Format("[DOLLARLOCATION_{0:00}_FOUND]", i + 1);
					i++;
				}
			}
			return InteractHandler.DollarTagsLookup.l_hDollarsFoundLocationTags;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000E85D0 File Offset: 0x000E67D0
		private static string[] GetDollarLocationTotal()
		{
			if (InteractHandler.DollarTagsLookup.l_hDollarsTotalTags == null || InteractHandler.DollarTagsLookup.l_hDollarsTotalTags.Length != 8)
			{
				InteractHandler.DollarTagsLookup.l_hDollarsTotalTags = new string[8];
				int i = 0;
				int num = InteractHandler.DollarTagsLookup.l_hDollarsTotalTags.Length;
				while (i < num)
				{
					InteractHandler.DollarTagsLookup.l_hDollarsTotalTags[i] = string.Format("[DOLLARLOCATION_{0:00}_TOTAL]", i + 1);
					i++;
				}
			}
			return InteractHandler.DollarTagsLookup.l_hDollarsTotalTags;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000E862B File Offset: 0x000E682B
		public static void Init()
		{
			InteractHandler.DollarTagsLookup.GetDollarLocationNames();
			InteractHandler.DollarTagsLookup.GetDollarLocationFound();
			InteractHandler.DollarTagsLookup.GetDollarLocationTotal();
		}

		// Token: 0x0400236D RID: 9069
		private static string[] l_hDollarLocationTags;

		// Token: 0x0400236E RID: 9070
		private static string[] l_hDollarsFoundLocationTags;

		// Token: 0x0400236F RID: 9071
		private static string[] l_hDollarsTotalTags;
	}
}
