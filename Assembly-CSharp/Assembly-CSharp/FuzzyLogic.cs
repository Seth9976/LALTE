using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200007D RID: 125
public class FuzzyLogic
{
	// Token: 0x06000544 RID: 1348 RVA: 0x00021363 File Offset: 0x0001F563
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterUICategories()
	{
		SGGameUI.RegisterCategory("LaserUI_");
		SGGameUI.RegisterCategory("MainMenu_");
		SGGameUI.RegisterCategory("IngameMenu_");
		SGGameUI.RegisterCategory("AudioCaption_");
		SGGameUI.RegisterCategory("InteractAudioCaption_");
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00021398 File Offset: 0x0001F598
	public void UpdatePlayTimeString()
	{
		int num = (int)this.m_fPlayTime;
		int num2 = num / 3600;
		int num3 = (num - num2 * 3600) / 60;
		this.m_sCachedPlayTimeString = string.Format("{0:00}:{1:00}", num2, num3);
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x000213DC File Offset: 0x0001F5DC
	public string GetPlayTimeString()
	{
		return this.m_sCachedPlayTimeString;
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x000213E4 File Offset: 0x0001F5E4
	public float GetPlayTime()
	{
		return this.m_fPlayTime;
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x000213EC File Offset: 0x0001F5EC
	public FuzzyLogic()
	{
		this.m_hGameViewTransitions = new FuzzyTransitionCollection(FuzzyTransition.Target.GameView, this);
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x000215A2 File Offset: 0x0001F7A2
	public List<RoomParent> GetRoomParentsInScene()
	{
		return this.m_hRoomParentsInScene;
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x000215AC File Offset: 0x0001F7AC
	public void DebugTeleport(Vector3 vPosition, Quaternion qPosition, bool bForced = false, RoomParent hTeleportRoom = null)
	{
		if (!this.m_bGameOverRequested && !InteractHandler.Instance.IsInteractInProgress() && !CutsceneHandler.Instance.IsForegroundCutsceneInProgress())
		{
			List<RoomCulling> list;
			if (LevelConfig.Active.gameplaySettings.useRoomCulling && this.m_hRoomCullingLookup.TryGetValue(this.m_hLorelei.GetCurrentRoom(), out list))
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i].OnReset();
				}
			}
			this.m_hLorelei.SetInitialTransform(vPosition, qPosition, false, false, false);
			if (hTeleportRoom == null)
			{
				hTeleportRoom = this.GetRoomParentFromPlayPos(this.m_hLorelei.GetCenterPoint());
			}
			if (hTeleportRoom != null)
			{
				this.ChangeLoreleiRoom(hTeleportRoom, bForced);
				return;
			}
			Debug.LogError("Not possible to teleport to requested room!");
		}
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00021670 File Offset: 0x0001F870
	public void ChangeLoreleiRoom(RoomParent hNewRoomParent, bool bForced)
	{
		this.m_hLorelei.SetCurrentRoom(hNewRoomParent);
		Observer firstObserverInRoom = hNewRoomParent.GetFirstObserverInRoom();
		if (firstObserverInRoom != null)
		{
			this.SetCameraObserver(firstObserverInRoom, false, bForced);
		}
		else if (!bForced)
		{
			this.SetGameViewTransition(LevelConfig.Active.gameplaySettings.defaultCameraZoneTransition, FuzzyTransition.TransitionType.Generic, 0f);
		}
		this.SnapAllObservers();
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x000216C4 File Offset: 0x0001F8C4
	public Vector3 GetMainCameraForwardDirectionXZ()
	{
		return this.m_hLevelCamera.GetForwardDirectionXZ();
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x000216D1 File Offset: 0x0001F8D1
	public Quaternion GetMainCameraForwardRotationXZ()
	{
		return this.m_hLevelCamera.GetForwardRotationXZ();
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x000216E0 File Offset: 0x0001F8E0
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		FuzzyGameState.l_bIsLoading = true;
		Lorelei.LORELEISAVESTATE loreleisavestate;
		if (LevelConfig.Active.gameplaySettings.useRoomCulling && hLoadData.TryGetObjectState<Lorelei.LORELEISAVESTATE>(this.m_hLorelei, out loreleisavestate))
		{
			RoomParent roomParentByID = LevelConfig.Active.GetRoomParentByID(loreleisavestate.nCurrentRoomID);
			if (roomParentByID != null)
			{
				this.ProcessRoomCulling(roomParentByID, true);
			}
		}
		this.m_hReactHandler.ClearAll();
		InteractHandler.Instance.LoadState(hLoadData);
		InteractHandler.Instance.UpdateLoadSave();
		this.m_hLorelei.LoadState(hLoadData);
		int i = 0;
		int count = this.m_hSpaceParentsInScene.Count;
		while (i < count)
		{
			this.m_hSpaceParentsInScene[i].LoadState(hLoadData);
			i++;
		}
		int j = 0;
		int count2 = this.m_hRoomParentsInScene.Count;
		while (j < count2)
		{
			this.m_hRoomParentsInScene[j].LoadState(hLoadData, this.m_fGameTime);
			j++;
		}
		this.m_hRoomObjectsWithoutRoom.LoadState(hLoadData);
		MusicHandler.Instance.LoadState(hLoadData);
		if (this.m_hOwlGirlStoryLogic != null)
		{
			this.m_hOwlGirlStoryLogic.LoadState(hLoadData);
		}
		for (int k = 0; k < this.m_hSequencePuzzlesInScene.Count; k++)
		{
			this.m_hSequencePuzzlesInScene[k].LoadState(hLoadData);
		}
		if (this.m_hElevatorLogic != null)
		{
			this.m_hElevatorLogic.LoadState(hLoadData);
		}
		for (int l = 0; l < this.m_hMiniGamesInScene.Count; l++)
		{
			this.m_hMiniGamesInScene[l].LoadState(hLoadData);
		}
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic.Instance.LoadState(hLoadData);
		}
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.LoadState(hLoadData);
		}
		this.OnInteractFlagsChanged(new HashSet<string>(hLoadData.hInteractFlags), new HashSet<string>());
		this.OnInventoryChanged();
		this.RandomizeGameSession();
		FuzzyGameState.l_bIsLoading = false;
		this.m_hLorelei.OnStateLoaded(hLoadData);
		SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
		if (levelObjectReferenceLookup != null && hLoadData.nLevelSaveID != levelObjectReferenceLookup.GetSaveID())
		{
			this.OnLoad_PreSessionStartMismatchedSaveID(hLoadData.nLevelSaveID, levelObjectReferenceLookup.GetSaveID());
		}
		this.OnGameSessionStart(false);
		if (levelObjectReferenceLookup != null && hLoadData.nLevelSaveID != levelObjectReferenceLookup.GetSaveID())
		{
			this.OnLoad_PostSessionStartMismatchedSaveID(hLoadData.nLevelSaveID, levelObjectReferenceLookup.GetSaveID());
		}
		if (SGFW.GameLogic.GetLoadGameType() == SGGameLogic.LoadGameType.ContinueFromMenu && LevelConfig.Active.gameplaySettings != null && LevelConfig.Active.gameplaySettings.continueFromMenuTransition != null)
		{
			this.SetGameViewTransition(LevelConfig.Active.gameplaySettings.continueFromMenuTransition, FuzzyTransition.TransitionType.Interact, 0f);
		}
		else
		{
			InteractHandler.Instance.SetLoadTransition();
		}
		ProgressHandler.Instance.RecalculateProgress(true);
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00021976 File Offset: 0x0001FB76
	private void OnLoad_PreSessionStartMismatchedSaveID(uint nLoadedID, uint nActualID)
	{
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x00021978 File Offset: 0x0001FB78
	private void OnLoad_PostSessionStartMismatchedSaveID(uint nLoadedID, uint nActualID)
	{
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x0002197C File Offset: 0x0001FB7C
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
		if (levelObjectReferenceLookup != null)
		{
			hSaveData.nLevelSaveID = levelObjectReferenceLookup.GetSaveID();
		}
		InteractHandler.Instance.SaveState(hSaveData);
		this.m_hLorelei.SaveState(hSaveData);
		int i = 0;
		int count = this.m_hSpaceParentsInScene.Count;
		while (i < count)
		{
			this.m_hSpaceParentsInScene[i].SaveState(hSaveData);
			i++;
		}
		int j = 0;
		int count2 = this.m_hRoomParentsInScene.Count;
		while (j < count2)
		{
			this.m_hRoomParentsInScene[j].SaveState(hSaveData);
			j++;
		}
		this.m_hRoomObjectsWithoutRoom.SaveState(hSaveData);
		MusicHandler.Instance.SaveState(hSaveData);
		if (this.m_hOwlGirlStoryLogic != null)
		{
			this.m_hOwlGirlStoryLogic.SaveState(hSaveData);
		}
		for (int k = 0; k < this.m_hSequencePuzzlesInScene.Count; k++)
		{
			this.m_hSequencePuzzlesInScene[k].SaveState(hSaveData);
		}
		if (this.m_hElevatorLogic != null)
		{
			this.m_hElevatorLogic.SaveState(hSaveData);
		}
		for (int l = 0; l < this.m_hMiniGamesInScene.Count; l++)
		{
			this.m_hMiniGamesInScene[l].SaveState(hSaveData);
		}
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic.Instance.SaveState(hSaveData);
		}
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.SaveState(hSaveData);
		}
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00021ADF File Offset: 0x0001FCDF
	public void ApplyLoadState(SaveHandler.SAVESLOT hSaveSlot, Lorelei.LORELEISAVESTATE hLoadState)
	{
		this.m_fGameTime = hLoadState.fGameTime;
		this.m_fPlayTime = hSaveSlot.fPlayTime;
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00021AF9 File Offset: 0x0001FCF9
	public void ExtractSaveState(ref SaveHandler.SAVESLOT hSaveSlot, ref Lorelei.LORELEISAVESTATE hSaveState)
	{
		hSaveState.fGameTime = this.m_fGameTime;
		hSaveSlot.fPlayTime = this.m_fPlayTime;
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00021B18 File Offset: 0x0001FD18
	public void Init(LevelConfig hLevelConfig, Scene hScene, SaveGameObjectLookup hLevelObjectReferenceLookup)
	{
		if (global::UnityEngine.Object.FindObjectOfType<BootScript>() == null)
		{
			BootScript.l_bLoadedFromScene = true;
			SceneManager.LoadScene("Boot", LoadSceneMode.Additive);
		}
		if (hLevelConfig != null)
		{
			LevelLocalizationTools.l_bUseLocalization = hLevelConfig.useLocalization;
		}
		GameObject gameObject = new GameObject("managed_animators");
		this.m_hManagedAnimatorsParent = gameObject.transform;
		this.m_hManagedAnimatorsParent.position = new Vector3(0f, 1000f, 0f);
		SceneManager.MoveGameObjectToScene(gameObject, hScene);
		this.m_hLorelei = SGHelpers.GetFirstSceneObjectOfType<Lorelei>(hScene, true);
		ContemplateLogic firstSceneObjectOfType = SGHelpers.GetFirstSceneObjectOfType<ContemplateLogic>(hScene, true);
		if (!ContemplateLogic.IsInitiated && firstSceneObjectOfType != null)
		{
			firstSceneObjectOfType.Init();
		}
		MazeManLogic firstSceneObjectOfType2 = SGHelpers.GetFirstSceneObjectOfType<MazeManLogic>(hScene, true);
		if (!MazeManLogic.IsInitiated && firstSceneObjectOfType2 != null)
		{
			firstSceneObjectOfType2.Init();
		}
		AdventureGameLogic firstSceneObjectOfType3 = SGHelpers.GetFirstSceneObjectOfType<AdventureGameLogic>(hScene, true);
		if (!AdventureGameLogic.IsInitiated && firstSceneObjectOfType3 != null)
		{
			firstSceneObjectOfType3.Init();
		}
		ConsoleLogic firstSceneObjectOfType4 = SGHelpers.GetFirstSceneObjectOfType<ConsoleLogic>(hScene, true);
		if (!ConsoleLogic.IsInitiated && firstSceneObjectOfType4 != null)
		{
			firstSceneObjectOfType4.Init(hScene);
		}
		OCU3EndingLogic firstSceneObjectOfType5 = SGHelpers.GetFirstSceneObjectOfType<OCU3EndingLogic>(hScene, true);
		if (!OCU3EndingLogic.IsInitiated && firstSceneObjectOfType5 != null)
		{
			firstSceneObjectOfType5.Init();
		}
		this.m_bManageAnimatorStateByRoomVisibility = true;
		SceneProcessor sceneProcessor = new SceneProcessor(hScene);
		this.m_hRoomParentsInScene = sceneProcessor.InitRoomParents(hLevelObjectReferenceLookup);
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hRoomParentsInScene[i];
			roomParent.InitModifierVolumes();
			RoomParent roomParent2 = roomParent;
			roomParent2.OnCollectCameraModifications = (RoomParent.AddDynamicValuesCallback)Delegate.Combine(roomParent2.OnCollectCameraModifications, new RoomParent.AddDynamicValuesCallback(this.AddCameraModifiers));
			this.m_hAlwaysAnimateRoomParents.Add(roomParent);
			this.m_hAlwaysAnimateRoomParentsCache.Add(roomParent);
			i++;
		}
		this.m_hAlwaysAnimateRoomParents.Clear();
		this.m_hAlwaysAnimateRoomParentsCache.Clear();
		FuzzyMapLogic firstSceneObjectOfType6 = SGHelpers.GetFirstSceneObjectOfType<FuzzyMapLogic>(hScene, true);
		if (!FuzzyMapLogic.IsInitiated && firstSceneObjectOfType6 != null)
		{
			firstSceneObjectOfType6.Init(this.m_hRoomParentsInScene);
		}
		SGHelpers.GetSceneObjectsOfType<PosterPuzzle>(hScene, this.m_hPosterPuzzlesInScene, true);
		this.InitBoltLooksInScene(hScene);
		this.InitSafeBoxesInScene(hScene);
		SGHelpers.GetSceneObjectsOfType<SpaceParent>(hScene, this.m_hSpaceParentsInScene, false);
		int j = 0;
		int count2 = this.m_hSpaceParentsInScene.Count;
		while (j < count2)
		{
			this.m_hSpaceParentsInScene[j].Init();
			j++;
		}
		this.InitCameras(hScene, this.m_hLorelei.transform);
		this.InitSceneUI(hScene);
		this.m_hLorelei.Init(sceneProcessor, this.m_hLevelUI);
		FuzzyGameState.LoreleiState.l_hLoreleiInstance = this.m_hLorelei;
		this.ResetMiniView();
		sceneProcessor.GetObservers(out this.m_hObservers);
		sceneProcessor.InitObservers(this.m_hObservers);
		this.m_hObserversWithoutRoomParent.AddRange(this.m_hObservers);
		int k = 0;
		int count3 = this.m_hRoomParentsInScene.Count;
		while (k < count3)
		{
			RoomParent roomParent3 = this.m_hRoomParentsInScene[k];
			roomParent3.InitRoomPosers();
			roomParent3.InitRoomObjects();
			k++;
		}
		List<RoomObjectBase> list;
		sceneProcessor.GetObjectsOfType<RoomObjectBase>(out list);
		int l = 0;
		int count4 = this.m_hRoomParentsInScene.Count;
		while (l < count4)
		{
			RoomParent roomParent4 = this.m_hRoomParentsInScene[l];
			roomParent4.RemoveRoomObserversFromList(this.m_hObserversWithoutRoomParent);
			roomParent4.RemoveRoomObjectsFromList(list);
			l++;
		}
		this.m_hRoomObjectsWithoutRoom.Init(list);
		SGHelpers.GetSceneObjectsOfType<NPC>(hScene, this.m_hLevelNPCs, true);
		for (int m = 0; m < this.m_hLevelNPCs.Count; m++)
		{
			this.m_hLevelNPCs[m].Init();
			if (this.m_hLevelNPCs[m].npcID == NPC.NPCID.Rudi)
			{
				this.m_hRudi = (Rudi)this.m_hLevelNPCs[m];
			}
		}
		this.m_hCarRadioLogic = SGHelpers.GetFirstSceneObjectOfType<CarRadioLogic>(hScene, true);
		if (this.m_hCarRadioLogic != null)
		{
			this.m_hCarRadioLogic.Init();
		}
		this.m_hElevatorLogic = SGHelpers.GetFirstSceneObjectOfType<ElevatorLogic>(hScene, true);
		if (this.m_hElevatorLogic != null)
		{
			this.m_hElevatorLogic.Init();
		}
		this.m_hPhoneBoothLogic = SGHelpers.GetFirstSceneObjectOfType<PhoneBoothLogic>(hScene, true);
		this.m_hZodiacLockLogic = SGHelpers.GetFirstSceneObjectOfType<ZodiacLockLogic>(hScene, true);
		this.m_hCrystalBallLogic = SGHelpers.GetFirstSceneObjectOfType<CrystalBallLogic>(hScene, true);
		this.m_hGrandFatherClockLogic = SGHelpers.GetFirstSceneObjectOfType<PBoxClockLogic>(hScene, true);
		this.m_hJournalPuzzleLogic = SGHelpers.GetFirstSceneObjectOfType<JournalPuzzleLogic>(hScene, true);
		this.m_hSuperComputerLogic = SGHelpers.GetFirstSceneObjectOfType<SuperComputerLogic>(hScene, true);
		List<MapTubeLogic> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<MapTubeLogic>(hScene, true);
		for (int n = 0; n < sceneObjectsOfType.Count; n++)
		{
			if (sceneObjectsOfType[n].tubeIndex == 0)
			{
				this.m_hFirstMapTubeLogic = sceneObjectsOfType[n];
				break;
			}
		}
		List<ConsoleControllerLogic> sceneObjectsOfType2 = SGHelpers.GetSceneObjectsOfType<ConsoleControllerLogic>(hScene, true);
		for (int num = 0; num < sceneObjectsOfType2.Count; num++)
		{
			if (sceneObjectsOfType2[num].hintID == ConsoleControllerLogic.HintID.Numbers)
			{
				this.m_hNumbersConsoleControllerLogic = sceneObjectsOfType2[num];
				break;
			}
		}
		this.m_hOwlGirlStoryLogic = SGHelpers.GetFirstSceneObjectOfType<OwlGirlStoryLogic>(hScene, true);
		if (this.m_hOwlGirlStoryLogic != null)
		{
			this.m_hOwlGirlStoryLogic.Init();
		}
		this.m_hSequencePuzzlesInScene = SGHelpers.GetSceneObjectsOfType<SequencePuzzleLogic>(hScene, true);
		for (int num2 = 0; num2 < this.m_hSequencePuzzlesInScene.Count; num2++)
		{
			this.m_hSequencePuzzlesInScene[num2].Init();
		}
		this.m_hHierarchyScramblersInScene = SGHelpers.GetSceneObjectsOfType<HierarchyScrambler>(hScene, true);
		for (int num3 = 0; num3 < this.m_hHierarchyScramblersInScene.Count; num3++)
		{
			this.m_hHierarchyScramblersInScene[num3].Init();
		}
		this.InitSounds(hScene);
		this.m_hCamera.GetOrAddComponent<InteractImageRenderer>();
		List<InteractGeneratorBase> sceneObjectsOfType3 = SGHelpers.GetSceneObjectsOfType<InteractGeneratorBase>(hScene, true);
		foreach (InteractGeneratorBase interactGeneratorBase in sceneObjectsOfType3)
		{
			interactGeneratorBase.Init(hScene);
			if (this.m_hPhoneBookInteractGenerator == null)
			{
				this.m_hPhoneBookInteractGenerator = interactGeneratorBase as InteractGeneratorPhoneBook;
			}
		}
		InteractHandler instance = InteractHandler.Instance;
		instance.Init(this.m_hLevelUI, hScene, this.m_hCamera);
		foreach (InteractGeneratorBase interactGeneratorBase2 in sceneObjectsOfType3)
		{
			interactGeneratorBase2.PostInteractHandlerInit(instance);
		}
		this.m_hReactHandler.Init(true);
		CutsceneHandler.Instance.Init(this.m_hLevelUI, hScene);
		MusicHandler.Instance.Init(hScene, this.m_hRoomParentsInScene);
		SGGameEffectHandler.Instance.Init();
		SaveHandler.Instance.Init(this);
		this.InitMaterialModifications(hScene);
		SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
		Transform transform = ((levelObjectReferenceLookup != null) ? levelObjectReferenceLookup.transform : null);
		InteractFlagResponder.CreateGroupedResponderFromScene(hScene, transform, "[runtime] Grouped Node Responders", true);
		InventoryItemResponder.CreateGroupedResponderFromScene(hScene, transform, "[runtime] Grouped Node Item Responder", true);
		SGHelpers.GetSceneObjectsOfType<InteractFlagResponder>(hScene, this.m_hFlagResponders, true);
		foreach (InteractFlagResponder interactFlagResponder in this.m_hFlagResponders)
		{
			interactFlagResponder.OnInteractFlagsChanged(instance, true);
		}
		SGHelpers.GetSceneObjectsOfType<InventoryItemResponder>(hScene, this.m_hInventoryItemResponders, true);
		foreach (InventoryItemResponder inventoryItemResponder in this.m_hInventoryItemResponders)
		{
			inventoryItemResponder.OnInventoryChanged(instance, true);
		}
		PoserHandler.Instance.Init();
		SGHelpers.GetSceneObjectsOfType<CameraFacing>(hScene, this.m_hCameraFacingNoRoomParent, true);
		for (int num4 = this.m_hCameraFacingNoRoomParent.Count - 1; num4 >= 0; num4--)
		{
			CameraFacing cameraFacing = this.m_hCameraFacingNoRoomParent[num4];
			if (cameraFacing.HasRoomParent())
			{
				this.m_hCameraFacingNoRoomParent.RemoveAt(num4);
			}
			else
			{
				cameraFacing.Init();
			}
		}
		sceneProcessor.GetObjectsOfType<MiniGame>(out this.m_hMiniGamesInScene);
		for (int num5 = 0; num5 < this.m_hMiniGamesInScene.Count; num5++)
		{
			this.m_hMiniGamesInScene[num5].OnInit();
		}
		if (this.m_hLevelUI.GetCategory("IngameMenu_", out this.m_hIngameMenuCategory))
		{
			this.m_hIngameMenu = this.m_hLevelUI.FindElementByName("IngameMenu_Menu") as UIElement_MenuSystem;
			this.m_hIngameMenuCategory.SetCategoryVisible(false);
			if (this.m_hIngameMenu == null)
			{
				this.m_hIngameMenuCategory = null;
			}
		}
		if (this.m_hLevelUI.GetCategory("MainMenu_", out this.m_hMainMenuCategory))
		{
			this.m_hMainMenu = this.m_hLevelUI.FindElementByName("MainMenu_Menu") as UIElement_MenuSystem;
			this.m_hMainMenuCategory.SetCategoryVisible(false);
			if (this.m_hMainMenu == null)
			{
				this.m_hMainMenuCategory = null;
			}
		}
		ProgressHandler.Instance.Init(hScene);
		if (firstSceneObjectOfType2 != null)
		{
			firstSceneObjectOfType2.SetupMazeManInstanceParent();
			firstSceneObjectOfType2.SetGameViewGlobalShaderParams(this.m_hLevelCamera.GetGlobalShaderParams());
			firstSceneObjectOfType2.OnInitComplete();
		}
		if (WordInputLogic.IsInitiated)
		{
			WordInputLogic.Instance.OnInitComplete();
		}
		this.m_hLevelUI.InitUninitializedElementsFromScene(hScene);
		this.OnInitComplete(hScene);
		this.OnGameSessionStart(true);
		SGFW.TextHandler.OnLanguageChanged += this.OnLanguageChanged;
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00022420 File Offset: 0x00020620
	private void OnLanguageChanged(SGTextHandler hTextHandler)
	{
		if (this.m_hZodiacLockLogic != null)
		{
			this.m_hZodiacLockLogic.RefreshBirthDateStrings();
		}
		if (this.m_hJournalPuzzleLogic != null)
		{
			this.m_hJournalPuzzleLogic.RefreshLunarDateStrings();
		}
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00022454 File Offset: 0x00020654
	public Transform GetManagedAnimatorsParent()
	{
		return this.m_hManagedAnimatorsParent;
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x0002245C File Offset: 0x0002065C
	private void InitMaterialModifications(Scene hScene)
	{
		List<Shader> list = new List<Shader>();
		Shader shader = Shader.Find("SGShaders/Write Fog Outline");
		if (shader != null)
		{
			list.Add(shader);
		}
		shader = Shader.Find("SGShaders/Uber Shader Outline");
		if (shader != null)
		{
			list.Add(shader);
		}
		shader = Shader.Find("SGShaders/Uber Shader Invisible Object Outline");
		if (shader != null)
		{
			list.Add(shader);
		}
		Dictionary<Material, Material> dictionary = new Dictionary<Material, Material>();
		int num = Shader.PropertyToID("polygonOffsetMode");
		int num2 = Shader.PropertyToID("_polygonOffsetFactor");
		int num3 = Shader.PropertyToID("_polygonOffsetValue");
		foreach (Component component in this.m_hRoomParentsInScene)
		{
			bool flag = false;
			int num4 = 16;
			List<Material> l_hMaterialList = SGHelpers.SharedLists.l_hMaterialList;
			foreach (Renderer renderer in component.GetComponentsInChildren<Renderer>(true))
			{
				renderer.GetSharedMaterials(l_hMaterialList);
				MeshFilter meshFilter;
				if (l_hMaterialList.Count == 2 && renderer.TryGetComponent<MeshFilter>(out meshFilter) && meshFilter.sharedMesh != null && meshFilter.sharedMesh.GetTopology(1) == MeshTopology.Lines)
				{
					Material material = l_hMaterialList[0];
					if (material.HasProperty(num) && material.GetFloat(num) == 1f)
					{
						Material material2;
						if (!dictionary.TryGetValue(material, out material2))
						{
							material2 = global::UnityEngine.Object.Instantiate<Material>(material);
							material2.SetFloat(num, 0f);
							material2.SetFloat(num2, 1f);
							material2.SetFloat(num3, 9f);
							dictionary[material] = material2;
						}
						l_hMaterialList[0] = material2;
						flag = true;
					}
				}
				int j = 0;
				int count = l_hMaterialList.Count;
				while (j < count)
				{
					Material material3 = l_hMaterialList[j];
					if (material3 != null && list.Contains(material3.shader) && material3.GetFloat("_KeepStencilValue") == 0f)
					{
						material3 = (l_hMaterialList[j] = global::UnityEngine.Object.Instantiate<Material>(material3));
						material3.SetFloat("_Stencil", (float)num4++);
						flag = true;
						this.m_hInstanciatedMaterials.Add(material3);
					}
					j++;
				}
				if (flag)
				{
					if (l_hMaterialList.Count == 1)
					{
						renderer.sharedMaterial = l_hMaterialList[0];
					}
					else
					{
						renderer.sharedMaterials = l_hMaterialList.ToArray();
					}
				}
				l_hMaterialList.Clear();
			}
		}
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x000226F4 File Offset: 0x000208F4
	private void RandomizePosterPuzzles(int nRandomSeed)
	{
		bool flag = true;
		List<PosterPuzzle> list = new List<PosterPuzzle>(this.m_hPosterPuzzlesInScene);
		for (int i = list.Count - 1; i >= 0; i--)
		{
			PosterPuzzle posterPuzzle = list[i];
			if (posterPuzzle.puzzleMode == PosterPuzzle.Mode.ReversedOrUpSideDown)
			{
				RoomParent componentInParent = posterPuzzle.GetComponentInParent<RoomParent>(true);
				if (componentInParent != null)
				{
					global::UnityEngine.Random.InitState(nRandomSeed ^ componentInParent.GetRoomPositionSeed());
				}
				else
				{
					global::UnityEngine.Random.InitState(nRandomSeed);
				}
				posterPuzzle.RandomizeSolution(flag);
				list.RemoveAt(i);
				flag = false;
			}
		}
		for (int j = list.Count - 1; j >= 0; j--)
		{
			PosterPuzzle posterPuzzle2 = list[j];
			RoomParent componentInParent2 = posterPuzzle2.GetComponentInParent<RoomParent>(true);
			if (componentInParent2 != null)
			{
				global::UnityEngine.Random.InitState(nRandomSeed ^ componentInParent2.GetRoomPositionSeed());
			}
			else
			{
				global::UnityEngine.Random.InitState(nRandomSeed);
			}
			posterPuzzle2.RandomizeSolution(flag);
			list.RemoveAt(j);
			flag = false;
		}
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x000227C4 File Offset: 0x000209C4
	private void InitBoltLooksInScene(Scene hScene)
	{
		List<BoltLockLogic> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<BoltLockLogic>(hScene, true);
		for (int i = 0; i < sceneObjectsOfType.Count; i++)
		{
			FuzzyLogic.BoltLockDoor boltLockDoor = new FuzzyLogic.BoltLockDoor();
			boltLockDoor.hScript = sceneObjectsOfType[i];
			boltLockDoor.nSolution = boltLockDoor.hScript.correctCode;
			boltLockDoor.hHintDocument = boltLockDoor.hScript.hintDocument;
			if (boltLockDoor.hScript.hintInteract != null)
			{
				foreach (Interact.DIALOG dialog in boltLockDoor.hScript.hintInteract.hDialogs)
				{
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document)
					{
						foreach (Interact.DIALOGDOCUMENT dialogdocument in dialog.hDocuments)
						{
							if (dialogdocument.hDocumentAsset == boltLockDoor.hHintDocument)
							{
								boltLockDoor.hHintDialog = dialogdocument;
								break;
							}
						}
						if (boltLockDoor.hHintDialog != null)
						{
							break;
						}
					}
				}
			}
			this.m_hBoltLockDoorScrambleLookup.Add(i);
			this.m_hBoltLockDoorsInScene.Add(boltLockDoor);
			if (boltLockDoor.hScript.isPageNumberBolt)
			{
				this.m_nBoltLockWithPageNumber = i;
			}
		}
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x00022924 File Offset: 0x00020B24
	private void RandomizeBoltLocksInScene(int nRandomSeed)
	{
		if (this.m_hBoltLockDoorsInScene.Count == 0)
		{
			return;
		}
		global::UnityEngine.Random.InitState(nRandomSeed);
		this.m_hBoltLockDoorScrambleLookup.Clear();
		for (int i = 0; i < this.m_hBoltLockDoorsInScene.Count; i++)
		{
			this.m_hBoltLockDoorScrambleLookup.Add(i);
		}
		this.m_hBoltLockDoorScrambleLookup.Shuffle<int>();
		while (this.m_nBoltLockWithPageNumber != -1)
		{
			if (this.m_hBoltLockDoorScrambleLookup.IndexOf(this.m_nBoltLockWithPageNumber) >= 5)
			{
				break;
			}
			this.m_hBoltLockDoorScrambleLookup.Shuffle<int>();
		}
		while (Mathf.Abs(this.m_hBoltLockDoorScrambleLookup.IndexOf(2) - this.m_hBoltLockDoorScrambleLookup.IndexOf(15)) < 4 || Mathf.Abs(this.m_hBoltLockDoorScrambleLookup.IndexOf(15) - this.m_hBoltLockDoorScrambleLookup.IndexOf(18)) < 4 || Mathf.Abs(this.m_hBoltLockDoorScrambleLookup.IndexOf(2) - this.m_hBoltLockDoorScrambleLookup.IndexOf(18)) < 4)
		{
			this.m_hBoltLockDoorScrambleLookup.Shuffle<int>();
		}
		for (int j = 0; j < this.m_hBoltLockDoorScrambleLookup.Count; j++)
		{
			int num = this.m_hBoltLockDoorScrambleLookup[j];
			this.m_hBoltLockDoorsInScene[num].sNumber = (j + 1).ToString();
			if (this.m_hBoltLockDoorsInScene[j].hHintDialog != null)
			{
				this.m_hBoltLockDoorsInScene[j].hHintDialog.hDocumentAsset = this.m_hBoltLockDoorsInScene[num].hHintDocument;
			}
			if (this.m_hBoltLockDoorsInScene[num].hScript.isPageNumberBolt)
			{
				this.m_hBoltLockDoorsInScene[j].hScript.ApplyCustomSolution(this.m_hBoltLockDoorsInScene[num].sNumber);
			}
			else
			{
				this.m_hBoltLockDoorsInScene[j].hScript.ApplyCustomSolution(this.m_hBoltLockDoorsInScene[num].nSolution.ToString());
			}
		}
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x00022B08 File Offset: 0x00020D08
	private void InitSafeBoxesInScene(Scene hScene)
	{
		this.m_hSafeBoxSizeLogic = SGHelpers.GetFirstSceneObjectOfType<PBoxSafeBoxSizeLogic>(hScene, true);
		this.m_hSafeBoxMorseLogic = SGHelpers.GetFirstSceneObjectOfType<PBoxSafeBoxMorseLogic>(hScene, true);
		this.m_hSafeBoxAdditiveLogic = SGHelpers.GetFirstSceneObjectOfType<PBoxSafeBoxAdditive>(hScene, true);
		this.m_hSafeBoxDrawDigitLogic = SGHelpers.GetFirstSceneObjectOfType<PBoxSafeBoxDrawDigitLogic>(hScene, true);
		for (int i = 0; i < 4; i++)
		{
			FuzzyLogic.SafeBoxSolution safeBoxSolution = new FuzzyLogic.SafeBoxSolution();
			Interact interact = null;
			switch (i)
			{
			case 0:
				if (this.m_hSafeBoxSizeLogic != null)
				{
					safeBoxSolution.sSolution = this.m_hSafeBoxSizeLogic.correctCode;
					safeBoxSolution.hHintDocument = this.m_hSafeBoxSizeLogic.hintDocument;
					interact = this.m_hSafeBoxSizeLogic.hintInteractInRoom;
				}
				break;
			case 1:
				if (this.m_hSafeBoxMorseLogic != null)
				{
					safeBoxSolution.sSolution = this.m_hSafeBoxMorseLogic.correctCode;
					safeBoxSolution.hHintDocument = this.m_hSafeBoxMorseLogic.hintDocument;
					interact = this.m_hSafeBoxMorseLogic.hintInteractInRoom;
				}
				break;
			case 2:
				if (this.m_hSafeBoxAdditiveLogic != null)
				{
					safeBoxSolution.sSolution = this.m_hSafeBoxAdditiveLogic.correctCode;
					safeBoxSolution.hHintDocument = this.m_hSafeBoxAdditiveLogic.hintDocument;
					interact = this.m_hSafeBoxAdditiveLogic.hintInteractInRoom;
				}
				break;
			case 3:
				if (this.m_hSafeBoxDrawDigitLogic != null)
				{
					safeBoxSolution.sSolution = this.m_hSafeBoxDrawDigitLogic.correctCode;
					safeBoxSolution.hHintDocument = this.m_hSafeBoxDrawDigitLogic.hintDocument;
					interact = this.m_hSafeBoxDrawDigitLogic.hintInteractInRoom;
				}
				break;
			}
			if (interact != null)
			{
				foreach (Interact.DIALOG dialog in interact.hDialogs)
				{
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document)
					{
						foreach (Interact.DIALOGDOCUMENT dialogdocument in dialog.hDocuments)
						{
							if (dialogdocument.hDocumentAsset == safeBoxSolution.hHintDocument)
							{
								safeBoxSolution.hDocumentDialog = dialog;
								safeBoxSolution.hHintDialog = dialogdocument;
								break;
							}
						}
						if (safeBoxSolution.hHintDialog != null)
						{
							break;
						}
					}
				}
			}
			this.m_hSafeBoxInitialSolutions.Add(safeBoxSolution);
		}
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00022D50 File Offset: 0x00020F50
	private void RandomizeSafeBoxesInScene(int nRandomSeed)
	{
		global::UnityEngine.Random.InitState(nRandomSeed);
		List<int> l_hIntList = SGHelpers.SharedLists.l_hIntList;
		l_hIntList.Clear();
		for (int i = 0; i < 4; i++)
		{
			l_hIntList.Add(i);
		}
		l_hIntList.Shuffle<int>();
		while (l_hIntList[0] == 3 || l_hIntList[1] == 3)
		{
			l_hIntList.Shuffle<int>();
		}
		InteractHandler instance = InteractHandler.Instance;
		for (int j = 0; j < 4; j++)
		{
			FuzzyLogic.SafeBoxSolution safeBoxSolution = this.m_hSafeBoxInitialSolutions[l_hIntList[j]];
			switch (j)
			{
			case 0:
				if (this.m_hSafeBoxSizeLogic != null)
				{
					this.m_hSafeBoxSizeLogic.ApplyCustomSolution(safeBoxSolution.sSolution);
				}
				break;
			case 1:
				if (this.m_hSafeBoxMorseLogic != null)
				{
					this.m_hSafeBoxMorseLogic.ApplyCustomSolution(safeBoxSolution.sSolution);
				}
				break;
			case 2:
				if (this.m_hSafeBoxAdditiveLogic != null)
				{
					this.m_hSafeBoxAdditiveLogic.ApplyCustomSolution(safeBoxSolution.sSolution);
				}
				break;
			case 3:
				if (this.m_hSafeBoxDrawDigitLogic != null)
				{
					this.m_hSafeBoxDrawDigitLogic.ApplyCustomSolution(safeBoxSolution.sSolution);
				}
				break;
			}
			FuzzyLogic.SafeBoxSolution safeBoxSolution2 = this.m_hSafeBoxInitialSolutions[j];
			if (safeBoxSolution2.hHintDialog != null)
			{
				safeBoxSolution2.hHintDialog.hDocumentAsset = safeBoxSolution.hHintDocument;
				if (safeBoxSolution2.hDocumentDialog != null)
				{
					instance.RegisterDynamicDocumentToInteractDialog(safeBoxSolution2.hHintDialog.hDocumentAsset, safeBoxSolution2.hDocumentDialog);
				}
			}
		}
		l_hIntList.Clear();
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00022EC4 File Offset: 0x000210C4
	private void InitCameras(Scene hScene, Transform hInitialTransform)
	{
		this.m_hCamera = Camera.main;
		this.m_hLevelCamera.Init(this.m_hCamera);
		this.m_hCameraFollow = new GameObject("camerafollow").transform;
		Quaternion.Inverse(hInitialTransform.rotation);
		this.m_vCameraInitialPos = new Vector3(0.3f, 1.3f, -0.9f);
		this.m_qCameraInitialRot = Quaternion.Euler(-5f, -1.8f, 0f);
		this.m_hCameraFollow.localPosition = (this.m_vLastCameraFollowPos = hInitialTransform.localPosition + hInitialTransform.localRotation * this.m_vCameraInitialPos);
		this.m_hCameraFollow.localRotation = (this.m_qLastCameraFollowRot = hInitialTransform.localRotation * this.m_qCameraInitialRot);
		this.m_hLevelCamera.SetPosition(this.m_vLastCameraFollowPos);
		this.m_hLevelCamera.SetRotation(this.m_qLastCameraFollowRot);
		this.m_hGameView = SGGameView.GetInstance();
		if (this.m_hLevelCamera != null)
		{
			this.m_hLevelCamera.SetGameViewInstance(this.m_hGameView);
		}
		this.m_hCamera.targetTexture = this.m_hGameView.GetRenderTexture();
		this.m_hCamera.ResetAspect();
		this.m_hGameView.SetEnabled(true, false);
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		GameObject gameObject = ((gameplaySettings.miniViewCamera != null) ? global::UnityEngine.Object.Instantiate<GameObject>(gameplaySettings.miniViewCamera) : null);
		if (gameObject != null)
		{
			SceneManager.MoveGameObjectToScene(gameObject, hScene);
			this.m_hMiniView = new MiniView(this);
			this.m_hMiniView.InitFromObject(gameObject);
		}
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x00023056 File Offset: 0x00021256
	public FuzzyLogicUI GetLevelUI()
	{
		return this.m_hLevelUI;
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00023060 File Offset: 0x00021260
	private void InitSceneUI(Scene hScene)
	{
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		GameObject gameObject = ((gameplaySettings.uiElementsPrefab != null) ? global::UnityEngine.Object.Instantiate<GameObject>(gameplaySettings.uiElementsPrefab) : null);
		if (gameObject != null)
		{
			SceneManager.MoveGameObjectToScene(gameObject, hScene);
		}
		List<GameObject> list = new List<GameObject>();
		List<GameObject> list2 = new List<GameObject>();
		List<LookAroundProp> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<LookAroundProp>(hScene, true);
		for (int i = 0; i < sceneObjectsOfType.Count; i++)
		{
			LookAroundProp lookAroundProp = sceneObjectsOfType[i];
			if (lookAroundProp.customUIElements != null && !list.Contains(lookAroundProp.customUIElements))
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(lookAroundProp.customUIElements);
				gameObject2.name = gameObject2.name.Substring(0, gameObject2.name.Length - 7);
				UIElement[] componentsInChildren = gameObject2.GetComponentsInChildren<UIElement>(true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					componentsInChildren[j].name = string.Format("{0}_{1}", gameObject2.name, componentsInChildren[j].name);
				}
				SceneManager.MoveGameObjectToScene(gameObject2, hScene);
				list2.Add(gameObject2);
				list.Add(lookAroundProp.customUIElements);
			}
		}
		this.m_hLevelUI = SGGameUI.CreateInstance<FuzzyLogicUI>("levelui");
		SceneManager.MoveGameObjectToScene(this.m_hLevelUI.gameObject, hScene);
		this.m_hLevelUI.SetCameras(this.m_hLevelCamera.GetCamera(), (this.m_hMiniView != null) ? this.m_hMiniView.m_hCamera : null);
		this.m_hLevelUI.InitElementsFromScene(hScene);
		this.m_hLevelUI.SetCategoryVisible("unsorted", true);
		global::UnityEngine.Object.Destroy(gameObject);
		for (int k = 0; k < list2.Count; k++)
		{
			global::UnityEngine.Object.Destroy(list2[k]);
		}
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x00023224 File Offset: 0x00021424
	private void InitSounds(Scene hScene)
	{
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		if (currentRoom != null && currentRoom.ambientLoop.CanPlay())
		{
			this.m_hCurrentAmbientLoopRoom = currentRoom;
			this.m_hCurrentAmbientLoopRoom.ambientLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.SFX, false);
			this.m_hCurrentAmbientLoopRoom.ambientLoop.PlayDedicated(0.1f, 0f);
		}
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x00023288 File Offset: 0x00021488
	private void OnInitComplete(Scene hScene)
	{
		FuzzyGameState.OnFuzzyLogicInitCompleteStart(this);
		Door door = null;
		RoomParent roomParent = null;
		SpaceParent spaceParent = null;
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			RoomParent roomParent2 = this.m_hRoomParentsInScene[i];
			if (LevelConfig.Active.gameplaySettings.useRoomCulling)
			{
				if (!this.m_hRoomCullingLookup.ContainsKey(roomParent2))
				{
					List<RoomCulling> list = new List<RoomCulling>();
					roomParent2.GetComponentsInChildren<RoomCulling>(true, list);
					if (list.Count > 0)
					{
						for (int j = 0; j < list.Count; j++)
						{
							list[j].Init();
						}
						this.m_hRoomCullingLookup.Add(roomParent2, list);
					}
				}
				if (!roomParent2.forceNoCulling)
				{
					this.ProcessRoomCulling(roomParent2, false);
				}
			}
			i++;
		}
		this.m_hLorelei.InitGameStartTimeStamp();
		InteractHandler.Instance.UpdateLoadSave();
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		FuzzyGameState.LoreleiState.UpdatePosition();
		if (currentRoom != null)
		{
			this.ProcessRoomCulling(currentRoom, true);
			Observer firstObserverInRoom = currentRoom.GetFirstObserverInRoom();
			if (firstObserverInRoom != null && this.m_hCameraObserver != firstObserverInRoom)
			{
				this.SetCameraObserver(firstObserverInRoom, false, true);
				this.SnapAllObservers();
			}
			this.OnLoreleiRoomChange(null, currentRoom);
		}
		InteractHandler.Instance.OnInitComplete();
		MusicHandler.Instance.OnInitComplete();
		this.m_hLorelei.OnInitComplete();
		for (int k = 0; k < this.m_hLevelNPCs.Count; k++)
		{
			this.m_hLevelNPCs[k].OnInitComplete();
		}
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.OnInitComplete(hScene);
		}
		if (OCU3EndingLogic.IsInitiated)
		{
			OCU3EndingLogic.Instance.OnInitComplete();
		}
		if (this.OnInitCompleteCallback != null)
		{
			this.OnInitCompleteCallback();
		}
		FuzzyGameState.OnFuzzyLogicInitCompleteFinished(this);
		int l = 0;
		int count2 = this.m_hRoomParentsInScene.Count;
		while (l < count2)
		{
			this.m_hRoomParentsInScene[l].InitRoomAudio();
			this.m_hRoomParentsInScene[l].InitSubTrackModifiers();
			l++;
		}
		bool flag = true;
		Cursor.visible = false;
		if (BootScript.l_bUseIngameMainMenu)
		{
			if (this.m_hMainMenuCategory != null && BootScript.ShowMenuOnInit)
			{
				this.m_hMainMenu.SetMenuSystemVisibility(true, false);
				this.m_hMainMenu.OnShow(0.8f, false);
				this.OnMenuShow(this.m_hMainMenu);
			}
		}
		else
		{
			if (SGFW.GameLogic.GetLoadSaveState() == SGGameLogic.LoadSaveState.LoadPending)
			{
				flag = false;
			}
			if (flag && door == null && roomParent == null && spaceParent == null && !CutsceneHandler.Instance.IsCutsceneStartPending() && !CutsceneHandler.Instance.IsCutsceneInProgress(0U))
			{
				this.m_hLorelei.OnIntroBegin();
			}
		}
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		if (instance != null)
		{
			this.SetDisableSkinnedMeshUpdateWhenOffscreen(instance.disableSkinnedMeshUpdateWhenOffscreen);
		}
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x0002354A File Offset: 0x0002174A
	public void OnBootComplete()
	{
		if (this.m_hMainMenuCategory != null)
		{
			this.m_hMainMenu.SetMenuSystemVisibility(true, false);
			this.m_hMainMenu.OnShow(0.8f, false);
			this.OnMenuShow(this.m_hMainMenu);
		}
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x00023580 File Offset: 0x00021780
	private void SetDisableSkinnedMeshUpdateWhenOffscreen(bool bValue)
	{
		this.m_bDisableUpdateWhenOffscreenValue = bValue;
		bool flag = !this.m_bDisableUpdateWhenOffscreenValue;
		SkinnedMeshRenderer[] array = global::UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].updateWhenOffscreen = flag;
		}
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x000235BC File Offset: 0x000217BC
	public void OnUnload()
	{
		int i = 0;
		int count = this.m_hInstanciatedMaterials.Count;
		while (i < count)
		{
			global::UnityEngine.Object.Destroy(this.m_hInstanciatedMaterials[i]);
			i++;
		}
		this.m_hInstanciatedMaterials.Clear();
		this.m_hFlagResponders.Clear();
		this.m_hInventoryItemResponders.Clear();
		this.m_hCameraFacingNoRoomParent.Clear();
		SGFW.TextHandler.OnLanguageChanged -= this.OnLanguageChanged;
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x00023634 File Offset: 0x00021834
	public Rudi GetRudi()
	{
		return this.m_hRudi;
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x0002363C File Offset: 0x0002183C
	public Lorelei GetLorelei()
	{
		return this.m_hLorelei;
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00023644 File Offset: 0x00021844
	public ReactHandler GetReactHandler()
	{
		return this.m_hReactHandler;
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x0002364C File Offset: 0x0002184C
	public RoomParent GetRoomParentFromPlayPos(Vector3 vPos)
	{
		RoomParent roomParent = null;
		for (int i = 0; i < this.m_hRoomParentsInScene.Count; i++)
		{
			RoomParent roomParent2 = this.m_hRoomParentsInScene[i];
			if (roomParent2.IsPlayPosWithinBounds(vPos))
			{
				roomParent = roomParent2;
				break;
			}
		}
		return roomParent;
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x0002368C File Offset: 0x0002188C
	public void FindRoomParentsForCamera(Camera hCamera, HashSet<RoomParent> hRoomParents)
	{
		GeometryUtility.CalculateFrustumPlanes(hCamera, FuzzyLogic.l_hFrustumCache);
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hRoomParentsInScene[i];
			if (roomParent.CullRoomBounds(FuzzyLogic.l_hFrustumCache))
			{
				hRoomParents.Add(roomParent);
			}
			i++;
		}
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x000236E0 File Offset: 0x000218E0
	public void FindRoomParentsForCamera_OnlyVisibleList(Camera hCamera, List<RoomParent> hRoomParents)
	{
		GeometryUtility.CalculateFrustumPlanes(hCamera, FuzzyLogic.l_hFrustumCache);
		int i = 0;
		int count = this.m_hVisibleRoomParents.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hVisibleRoomParents[i];
			if (roomParent.CullRoomBounds(FuzzyLogic.l_hFrustumCache))
			{
				hRoomParents.Add(roomParent);
			}
			i++;
		}
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x00023734 File Offset: 0x00021934
	private void Internal_FindUniqueRoomParentsForCamera(Camera hCamera, List<RoomParent> hRoomParentsInOut)
	{
		GeometryUtility.CalculateFrustumPlanes(hCamera, FuzzyLogic.l_hFrustumCache);
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hRoomParentsInScene[i];
			if (roomParent.GetLastRoomCullingVisibility() != RoomParent.RoomCullingVisibility.Invisible && roomParent.gameObject.activeInHierarchy && roomParent.CullRoomBounds(FuzzyLogic.l_hFrustumCache))
			{
				hRoomParentsInOut.AddUnique(roomParent);
			}
			i++;
		}
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x0002379C File Offset: 0x0002199C
	private static RoomParent FindRoomParentForCamera(Camera hCamera, List<RoomParent> hRoomParentList)
	{
		GeometryUtility.CalculateFrustumPlanes(hCamera, FuzzyLogic.l_hFrustumCache);
		RoomParent roomParent = null;
		Vector3 position = hCamera.transform.position;
		float num = float.MaxValue;
		int i = 0;
		int count = hRoomParentList.Count;
		while (i < count)
		{
			RoomParent roomParent2 = hRoomParentList[i];
			Bounds playBounds = roomParent2.GetPlayBounds();
			if (roomParent2.gameObject.activeInHierarchy && playBounds.Contains(position))
			{
				return roomParent2;
			}
			if (GeometryUtility.TestPlanesAABB(FuzzyLogic.l_hFrustumCache, playBounds))
			{
				float sqrMagnitude = (playBounds.ClosestPoint(position) - position).sqrMagnitude;
				if (sqrMagnitude < num && sqrMagnitude < num)
				{
					roomParent = roomParent2;
					num = sqrMagnitude;
				}
			}
			i++;
		}
		return roomParent;
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00023842 File Offset: 0x00021A42
	public RoomParent FindRoomParentForCamera_OnlyVisibleList(Camera hCamera)
	{
		return FuzzyLogic.FindRoomParentForCamera(hCamera, this.m_hVisibleRoomParents);
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x00023850 File Offset: 0x00021A50
	public RoomParent FindRoomParentForCamera(Camera hCamera)
	{
		return FuzzyLogic.FindRoomParentForCamera(hCamera, this.m_hRoomParentsInScene);
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x0002385E File Offset: 0x00021A5E
	public float GetCurrentGameTime()
	{
		return this.m_fGameTime;
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x00023866 File Offset: 0x00021A66
	public FuzzyLogic.CameraOverrideType GetLastCameraOverride()
	{
		return this.m_nLastCameraOverride;
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x00023870 File Offset: 0x00021A70
	public void ResetLevel(bool bHardReset)
	{
		this.m_fGameTime = 0f;
		this.m_hGameViewTransitions.Clear();
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.ClearTransitions();
		}
		this.m_bSnapObservers = false;
		this.m_nLastCameraOverride = FuzzyLogic.CameraOverrideType.None;
		this.m_nLastLaserAimMode = LaserAim.MODE.NONE;
		this.m_fLaserDetectorSignal = 0f;
		this.m_hStrongestLaserDetector = null;
		this.m_fLaserDetectorDistanceCurveTime = 0f;
		this.m_hActivePuzzleView = null;
		this.m_hPendingPuzzleView = null;
		if (this.m_hCurrentAmbientLoopRoom != null && this.m_hCurrentAmbientLoopRoom.ambientLoop.HasDedicatedInstance())
		{
			this.m_hCurrentAmbientLoopRoom.ambientLoop.Stop(true, 0f, true);
			this.m_hCurrentAmbientLoopRoom = null;
		}
		this.m_hLevelUI.OnReset();
		for (int i = this.m_hActiveObjects.Count - 1; i >= 0; i--)
		{
			this.m_hActiveObjects[i].OnActiveUpdateEnd();
		}
		this.m_hActiveObjects.Clear();
		this.m_hActiveObjectTransforms.Clear();
		for (int j = 0; j < this.m_hLevelNPCs.Count; j++)
		{
			this.m_hLevelNPCs[j].OnReset();
		}
		CutsceneHandler.Instance.OnReset(true);
		SGGameEffectHandler.Instance.OnReset();
		if (this.m_hOwlGirlStoryLogic != null)
		{
			this.m_hOwlGirlStoryLogic.OnReset(false);
		}
		for (int k = 0; k < this.m_hSequencePuzzlesInScene.Count; k++)
		{
			this.m_hSequencePuzzlesInScene[k].OnReset(false);
		}
		if (QuizInputLogic.IsInitiated)
		{
			QuizInputLogic.Instance.OnReset();
		}
		if (WordInputLogic.IsInitiated)
		{
			WordInputLogic.Instance.OnReset();
		}
		if (OCU3EndingLogic.IsInitiated)
		{
			OCU3EndingLogic.Instance.OnReset(false);
		}
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		globalShaderParams.ClearShaderParamsOverride();
		for (int l = 0; l < 8; l++)
		{
			globalShaderParams.SetRenderSettingsOverride((GlobalShaderParams.RenderSettingOverride)l, null);
		}
		if (bHardReset)
		{
			this.m_fPlayTime = 0f;
			this.m_hRoomObjectsWithoutRoom.OnReset();
			this.m_hReactHandler.ClearAll();
			InteractHandler.Instance.OnReset(false);
			MusicHandler.Instance.OnReset(false);
			int m = 0;
			int count = this.m_hSpaceParentsInScene.Count;
			while (m < count)
			{
				this.m_hSpaceParentsInScene[m].OnReset();
				m++;
			}
			int n = 0;
			int count2 = this.m_hRoomParentsInScene.Count;
			while (n < count2)
			{
				RoomParent roomParent = this.m_hRoomParentsInScene[n];
				roomParent.OnReset();
				List<RoomCulling> list;
				if (LevelConfig.Active.gameplaySettings.useRoomCulling && this.m_hRoomCullingLookup.TryGetValue(roomParent, out list))
				{
					for (int num = 0; num < list.Count; num++)
					{
						list[num].OnReset();
					}
				}
				n++;
			}
			if (this.m_hCarRadioLogic != null)
			{
				this.m_hCarRadioLogic.OnReset();
			}
			if (this.m_hElevatorLogic != null)
			{
				this.m_hElevatorLogic.OnReset(false);
			}
			for (int num2 = 0; num2 < this.m_hMiniGamesInScene.Count; num2++)
			{
				this.m_hMiniGamesInScene[num2].OnReset(false);
			}
			FuzzyAchievementHandler.OnReset();
			ProgressHandler.Instance.RecalculateProgress(true);
			if (MazeManLogic.IsInitiated)
			{
				MazeManLogic.Instance.OnReset(false);
			}
			if (ConsoleLogic.IsInitiated)
			{
				ConsoleLogic.Instance.OnReset(false);
				return;
			}
		}
		else
		{
			int num3 = 0;
			int count3 = this.m_hRoomParentsInScene.Count;
			while (num3 < count3)
			{
				RoomParent roomParent2 = this.m_hRoomParentsInScene[num3];
				roomParent2.OnReset();
				List<RoomCulling> list2;
				if (LevelConfig.Active.gameplaySettings.useRoomCulling && this.m_hRoomCullingLookup.TryGetValue(roomParent2, out list2))
				{
					for (int num4 = 0; num4 < list2.Count; num4++)
					{
						list2[num4].OnReset();
					}
				}
				num3++;
			}
		}
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00023C3C File Offset: 0x00021E3C
	public void ResetCamera(Vector3 vCameraPos, Quaternion qCameraRot, bool bResetGameplay, bool bResetCameraFOV)
	{
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		if (this.m_hCameraObserver != null)
		{
			this.m_hCameraObserver = null;
			globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Observer, null);
		}
		this.m_hCameraFollow.parent = null;
		globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Camera, null);
		Transform hCameraFollow = this.m_hCameraFollow;
		this.m_vLastCameraFollowPos = vCameraPos;
		hCameraFollow.localPosition = vCameraPos;
		Transform hCameraFollow2 = this.m_hCameraFollow;
		this.m_qLastCameraFollowRot = qCameraRot;
		hCameraFollow2.localRotation = qCameraRot;
		if (bResetCameraFOV)
		{
			this.m_fCameraBaseFOV = this.m_fCameraDefaultFOV;
			this.m_hLevelCamera.SetFOV(this.m_fCameraBaseFOV);
		}
		this.m_hLevelCamera.SetPosition(this.m_hCameraFollow.position);
		this.m_hLevelCamera.SetRotation(this.m_hCameraFollow.rotation);
		this.m_hLevelCamera.OnReset();
		this.m_nLastCameraOverride = FuzzyLogic.CameraOverrideType.None;
		this.m_nLastLaserAimMode = LaserAim.MODE.NONE;
		this.m_bSnapProjectionMatrix = true;
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00023D20 File Offset: 0x00021F20
	public void SetCameraObserver(Observer hObserver, bool bLoadState, bool bForceNoTransition = false)
	{
		SGGameAudio gameAudio = SGFW.GameAudio;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		if (!bLoadState)
		{
			if (this.m_hCameraObserver != null && this.m_hCameraObserver != hObserver)
			{
				this.m_hCameraObserver = null;
				globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Observer, null);
			}
			globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Camera, null);
		}
		this.m_hCameraObserver = hObserver;
		globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Observer, this.m_hCameraObserver.cameraFog);
		this.m_hCameraFollow.parent = null;
		this.m_hCameraFollow.localPosition = this.m_hCameraObserver.GetAttachPos();
		this.m_hCameraFollow.localRotation = this.m_hCameraObserver.GetAttachRot();
		this.m_hCameraFollow.parent = this.m_hCameraObserver.GetAttachTransform();
		this.m_vLastCameraFollowPos = this.m_hCameraFollow.position;
		this.m_qLastCameraFollowRot = this.m_hCameraFollow.rotation;
		this.m_hLevelCamera.SetPosition(this.m_vLastCameraFollowPos);
		this.m_hLevelCamera.SetRotation(this.m_qLastCameraFollowRot);
		this.m_fCameraBaseFOV = this.m_hCameraObserver.cameraFOV;
		this.m_hLevelCamera.SetFOV(this.m_fCameraBaseFOV);
		if (!bForceNoTransition)
		{
			if (this.m_hCameraObserver != null && this.m_hCameraObserver.cameraTransition != null)
			{
				this.SetGameViewTransition(this.m_hCameraObserver.cameraTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			else
			{
				this.SetGameViewTransition(gameplaySettings.defaultCameraZoneTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
		}
		this.OnCameraObserverChange(this.m_hCameraObserver);
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00023EAC File Offset: 0x000220AC
	public void SetFirstObserver(RoomParent hRoomParent, Vector3 vObserverFollowPos)
	{
		if (hRoomParent != null)
		{
			Observer firstObserverInRoom = hRoomParent.GetFirstObserverInRoom();
			if (firstObserverInRoom != null && this.m_hCameraObserver != firstObserverInRoom)
			{
				this.SetCameraObserver(firstObserverInRoom, false, true);
			}
		}
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00023EE9 File Offset: 0x000220E9
	public RoomParent GetActiveObserverRoom()
	{
		if (this.m_hCameraObserver != null)
		{
			return this.m_hCameraObserver.GetCurrentRoom();
		}
		return null;
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00023F06 File Offset: 0x00022106
	public Observer GetActiveObserver()
	{
		return this.m_hCameraObserver;
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00023F10 File Offset: 0x00022110
	public void SnapAllObservers()
	{
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		if (currentRoom != null)
		{
			currentRoom.SnapObserver(this.GetObserverFollowPos());
		}
		this.SnapProjectionMatrix();
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00023F44 File Offset: 0x00022144
	public void SnapProjectionMatrix()
	{
		ScreenSpaceTextureProjectionLocker screenSpaceTextureProjectionLocker;
		if (this.m_hCamera.TryGetComponent<ScreenSpaceTextureProjectionLocker>(out screenSpaceTextureProjectionLocker))
		{
			screenSpaceTextureProjectionLocker.SnapProjectionMatrix();
		}
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.SnapProjectionMatrix();
		}
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00023F79 File Offset: 0x00022179
	public Vector3 GetObserverFollowPos()
	{
		return this.m_hLorelei.GetCenterPoint();
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x00023F86 File Offset: 0x00022186
	private void ResetMiniView()
	{
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.Reset();
		}
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00023F9B File Offset: 0x0002219B
	public void SetFirstPersonMiniView(bool bEnabled)
	{
		this.m_bFirstPersonMiniViewEnabled = bEnabled;
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00023FA4 File Offset: 0x000221A4
	public bool IsFirstPersonMiniViewEnabled()
	{
		return this.m_bFirstPersonMiniViewEnabled;
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x00023FAC File Offset: 0x000221AC
	public Camera GetMainCamera()
	{
		return this.m_hCamera;
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x00023FB4 File Offset: 0x000221B4
	public SGGameCamera GetLevelCameraInst()
	{
		return this.m_hLevelCamera;
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x00023FBC File Offset: 0x000221BC
	public MiniView GetMiniView()
	{
		return this.m_hMiniView;
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x00023FC4 File Offset: 0x000221C4
	private void CheckResolutionChange()
	{
		if (SGFW.DeviceSpecific.IsResolutionChanged())
		{
			if (this.m_hGameView != null)
			{
				this.m_hGameView.OnResolutionChanged();
				this.m_hCamera.targetTexture = this.m_hGameView.GetRenderTexture();
				this.m_hCamera.ResetAspect();
			}
			SGFW.DeviceSpecific.TriggerResolutionChangeCallback();
			return;
		}
		SGFW.TextHandler.RequestTextInFont_ActiveCaches();
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x00024026 File Offset: 0x00022226
	public void SetGameViewFogOverride(GlobalShaderParams.RenderSettingOverride nID, FogSettings hSettings)
	{
		this.m_hLevelCamera.GetGlobalShaderParams().SetRenderSettingsOverride(nID, hSettings);
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x0002403A File Offset: 0x0002223A
	public bool SetMiniViewTransition(TransitionSettings hTransition, FuzzyTransition.TransitionType nTransitionType = FuzzyTransition.TransitionType.Generic, float fTime = 0f)
	{
		return this.m_hMiniView != null && this.m_hMiniView.SetTransition(hTransition, nTransitionType, fTime);
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x00024054 File Offset: 0x00022254
	public void StopAllTransitionsOfType(FuzzyTransition.TransitionType nTransitionType, bool bStopAudio = false)
	{
		this.m_hGameViewTransitions.StopAllTransitionsOfType(nTransitionType, bStopAudio);
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.StopAllTransitionsOfType(nTransitionType, bStopAudio);
		}
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x00024078 File Offset: 0x00022278
	public bool SetGameViewTransition(TransitionSettings hTransition, FuzzyTransition.TransitionType nTransitionType = FuzzyTransition.TransitionType.Generic, float fTime = 0f)
	{
		if (nTransitionType == FuzzyTransition.TransitionType.Menu)
		{
			this.m_hGameViewTransitions.StartTransition(hTransition, nTransitionType, TransitionSettings.RunningInstance.RunFlags.None, fTime);
			TransitionSettings.Snapshot l_hSharedTempSnapshot = TransitionSettings.l_hSharedTempSnapshot;
			this.m_hGameViewTransitions.GetSnapshot(TransitionSettings.SnapshotFilter.All, ref l_hSharedTempSnapshot);
			l_hSharedTempSnapshot.ApplyGameView(this.m_hGameView);
			return true;
		}
		if (nTransitionType == FuzzyTransition.TransitionType.CameraZone && this.m_hLorelei.GetLaserAimMode() == LaserAim.MODE.FIRSTPERSON)
		{
			return false;
		}
		if (nTransitionType == FuzzyTransition.TransitionType.CameraZone && this.m_hGameViewTransitions.HasFirstFrameRunningTransition(FuzzyTransition.TransitionType.Interact))
		{
			return false;
		}
		if (nTransitionType == FuzzyTransition.TransitionType.Interact && this.m_hGameViewTransitions.HasFirstFrameRunningTransition(FuzzyTransition.TransitionType.Contemplate))
		{
			return false;
		}
		this.m_hGameViewTransitions.StartTransition(hTransition, nTransitionType, TransitionSettings.RunningInstance.RunFlags.None, fTime);
		if (hTransition != null && hTransition.useFreezeFrame)
		{
			this.m_bFreezeFrame = true;
		}
		TransitionSettings.Snapshot l_hSharedTempSnapshot2 = TransitionSettings.l_hSharedTempSnapshot;
		this.m_hGameViewTransitions.GetSnapshot(TransitionSettings.SnapshotFilter.All, ref l_hSharedTempSnapshot2);
		l_hSharedTempSnapshot2.ApplyGameView(this.m_hGameView);
		return true;
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x0002413F File Offset: 0x0002233F
	public void OnMiniViewCameraSnap(TransitionSettings hTransitionSettings)
	{
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.SnapProjectionMatrix();
		}
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x00024154 File Offset: 0x00022354
	public void OnCameraSnap(bool bSnapInputForward, TransitionSettings hTransitionSettings)
	{
		if (this.m_hLorelei.GetLaserAimMode() == LaserAim.MODE.FIRSTPERSON)
		{
			return;
		}
		this.m_hLorelei.OnCameraSnap(bSnapInputForward);
		ScreenSpaceTextureProjectionLocker screenSpaceTextureProjectionLocker;
		if (this.m_hCamera.TryGetComponent<ScreenSpaceTextureProjectionLocker>(out screenSpaceTextureProjectionLocker))
		{
			screenSpaceTextureProjectionLocker.SnapProjectionMatrix();
		}
		if (hTransitionSettings != null)
		{
			this.SetGameViewTransition(hTransitionSettings, FuzzyTransition.TransitionType.CameraZone, 0f);
		}
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x000241A7 File Offset: 0x000223A7
	private void UpdateTransitions(float fDeltaTime, bool bMenuTransitionsOnly)
	{
		this.m_hGameViewTransitions.Update(fDeltaTime, bMenuTransitionsOnly);
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.UpdateTransitions(fDeltaTime, bMenuTransitionsOnly);
		}
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x000241CC File Offset: 0x000223CC
	public void OnTransitionBegin(TransitionSettings.RunningInstance hTransition)
	{
		FuzzyTransition fuzzyTransition = hTransition as FuzzyTransition;
		if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning())
		{
			ConsoleLogic.Instance.OnTransitionBegin(fuzzyTransition.GetTransitionSettings());
		}
		if (OCU3EndingLogic.IsInitiated && OCU3EndingLogic.Instance.IsRunning())
		{
			OCU3EndingLogic.Instance.OnTransitionBegin(fuzzyTransition.GetTransitionSettings());
		}
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x00024226 File Offset: 0x00022426
	public void OnTransitionDelayedTrigger(TransitionSettings.RunningInstance hTransition)
	{
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x00024228 File Offset: 0x00022428
	public void OnTransitionFinished(TransitionSettings.RunningInstance hTransition)
	{
		FuzzyTransition fuzzyTransition = hTransition as FuzzyTransition;
		if (fuzzyTransition != null)
		{
			if (fuzzyTransition.m_nTransitionType == FuzzyTransition.TransitionType.Menu)
			{
				if (this.m_hMainMenu != null)
				{
					this.m_hMainMenu.OnTransitionFinished(fuzzyTransition);
				}
				if (this.m_hIngameMenu != null)
				{
					this.m_hIngameMenu.OnTransitionFinished(fuzzyTransition);
					return;
				}
			}
			else if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning())
			{
				ConsoleLogic.Instance.OnTransitionFinished(fuzzyTransition.GetTransitionSettings());
			}
		}
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x000242A0 File Offset: 0x000224A0
	public void RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO nReason)
	{
		SGFW.GameInput.ResetLaserEyesControllerColor();
		this.m_nGameOverReason = nReason;
		this.m_bGameOverRequested = true;
		FuzzyLogic.GAMEOVERSCENARIO nGameOverReason = this.m_nGameOverReason;
		if (nGameOverReason - FuzzyLogic.GAMEOVERSCENARIO.GAMEPLAY <= 1)
		{
			this.m_bGameOverRequested = false;
		}
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x000242D9 File Offset: 0x000224D9
	public bool IsGameOverRequested()
	{
		return this.m_bGameOverRequested;
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x000242E1 File Offset: 0x000224E1
	public bool IsGameOverPending()
	{
		return this.m_nGameOverReason == FuzzyLogic.GAMEOVERSCENARIO.GAMEPLAY || this.m_nGameOverReason == FuzzyLogic.GAMEOVERSCENARIO.THEEND;
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x000242F7 File Offset: 0x000224F7
	public bool IsTheEndPending()
	{
		return this.m_nGameOverReason == FuzzyLogic.GAMEOVERSCENARIO.THEEND;
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x00024304 File Offset: 0x00022504
	public void EnforceGameOver()
	{
		SGFW.GameAudio.UnHibernate(true);
		this.ResetMiniView();
		FuzzyLogic.GAMEOVERSCENARIO nGameOverReason = this.m_nGameOverReason;
		this.m_nGameOverReason = FuzzyLogic.GAMEOVERSCENARIO.UNKNOWN;
		this.m_bGameOverRequested = false;
		this.m_hLorelei.OnGameOver(nGameOverReason == FuzzyLogic.GAMEOVERSCENARIO.NEW_GAME);
		for (int i = 0; i < this.m_hLevelNPCs.Count; i++)
		{
			this.m_hLevelNPCs[i].OnGameOver();
		}
		SGFW.GameRumble.StopAllActiveRumble();
		switch (nGameOverReason)
		{
		case FuzzyLogic.GAMEOVERSCENARIO.LOAD_EMPTY:
			SaveHandler.Instance.Clear();
			InteractHandler.Instance.SetLoadTransition();
			break;
		case FuzzyLogic.GAMEOVERSCENARIO.DEBUG_SAVERESET:
			SGFW.GameAudio.StopAllOnce(SGGameAudio.CHANNEL.ID.InteractUI, 0f);
			InteractHandler.Instance.SetLoadTransition();
			break;
		case FuzzyLogic.GAMEOVERSCENARIO.NEW_GAME:
			this.m_hLorelei.OnIntroBegin();
			break;
		case FuzzyLogic.GAMEOVERSCENARIO.EXIT_TO_MENU:
			SGFW.GameAudio.StopAllOnce(SGGameAudio.CHANNEL.ID.InteractUI, 0f);
			BootScript.Instance.OnExitIngame();
			if (this.m_hMainMenuCategory != null)
			{
				this.m_hMainMenu.SetMenuSystemVisibility(true, false);
				this.m_hMainMenu.OnShow(0.8f, false);
				this.OnMenuShow(this.m_hMainMenu);
			}
			break;
		}
		if (nGameOverReason != FuzzyLogic.GAMEOVERSCENARIO.EXIT_TO_MENU)
		{
			this.OnGameSessionStart(nGameOverReason == FuzzyLogic.GAMEOVERSCENARIO.NEW_GAME);
		}
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x00024430 File Offset: 0x00022630
	public void ProcessRoomCulling(RoomParent hRoom, bool bVisible)
	{
		if (LevelConfig.Active.gameplaySettings.useRoomCulling && hRoom != null)
		{
			if (bVisible && !hRoom.gameObject.activeSelf)
			{
				hRoom.gameObject.SetActive(true);
			}
			List<RoomCulling> list;
			if (hRoom.SetRoomCullingVisibility(bVisible) && this.m_hRoomCullingLookup.TryGetValue(hRoom, out list))
			{
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					list[i].ApplyCulling(bVisible);
					i++;
				}
			}
		}
	}

	// Token: 0x06000591 RID: 1425 RVA: 0x000244A8 File Offset: 0x000226A8
	public void OnCameraZoneChange(RoomParent hRoom, RoomCameraZone hLeaveZone, RoomCameraZone hEnterZone)
	{
		if (LevelConfig.Active.gameplaySettings.useRoomCulling)
		{
			RoomCulling roomCulling;
			if (hLeaveZone != null && hLeaveZone.TryGetComponent<RoomCulling>(out roomCulling))
			{
				roomCulling.OnLeaveCameraZone();
			}
			RoomCulling roomCulling2;
			if (hEnterZone != null && hEnterZone.TryGetComponent<RoomCulling>(out roomCulling2))
			{
				roomCulling2.OnEnterCameraZone();
			}
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x000244F4 File Offset: 0x000226F4
	public void OnHierarchyBecomeVisible(Transform hHierarchyParent)
	{
		RoomParent roomParent = RoomParent.ResolveRoomParent(hHierarchyParent);
		this.ProcessRoomCulling(roomParent, true);
		if (roomParent != null)
		{
			this.m_hVisibleRoomParents.AddUnique(roomParent);
		}
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00024528 File Offset: 0x00022728
	public void OnLoreleiRoomChange(RoomParent hLeaveRoom, RoomParent hEnterRoom)
	{
		if (hEnterRoom == null)
		{
			int i = 0;
			int count = this.m_hRoomParentsInScene.Count;
			while (i < count)
			{
				RoomParent roomParent = this.m_hRoomParentsInScene[i];
				this.ProcessRoomCulling(roomParent, roomParent.forceNoCulling);
				i++;
			}
		}
		else
		{
			int roomID = hEnterRoom.GetRoomID();
			int j = 0;
			int count2 = this.m_hRoomParentsInScene.Count;
			while (j < count2)
			{
				RoomParent roomParent2 = this.m_hRoomParentsInScene[j];
				bool flag = roomParent2.forceNoCulling;
				if (!flag)
				{
					flag = roomParent2.GetRoomID() == roomID || hEnterRoom.adjacentRooms.Contains(roomParent2);
				}
				this.ProcessRoomCulling(roomParent2, flag);
				j++;
			}
		}
		if (hLeaveRoom != null && hLeaveRoom != hEnterRoom)
		{
			hLeaveRoom.OnLoreleiLeave();
		}
		if (hEnterRoom != null && hEnterRoom != hLeaveRoom)
		{
			hEnterRoom.SnapObserver(this.GetObserverFollowPos());
			hEnterRoom.OnLoreleiEnter();
		}
		if (hEnterRoom != hLeaveRoom && this.m_hLevelUI != null)
		{
			this.m_hLevelUI.OnChangeRoom(hEnterRoom);
		}
		MusicHandler.Instance.OnLoreleiRoomChange(hLeaveRoom, hEnterRoom, null);
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic.Instance.OnLoreleiRoomChange(hLeaveRoom, hEnterRoom);
		}
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.OnLoreleiRoomChange(hLeaveRoom, hEnterRoom);
		}
		if (OCU3EndingLogic.IsInitiated)
		{
			OCU3EndingLogic.Instance.OnLoreleiRoomChange(hLeaveRoom, hEnterRoom);
		}
		ScreenSpaceTextureProjectionLocker screenSpaceTextureProjectionLocker;
		if (this.m_hCamera.TryGetComponent<ScreenSpaceTextureProjectionLocker>(out screenSpaceTextureProjectionLocker))
		{
			screenSpaceTextureProjectionLocker.SnapProjectionMatrix();
		}
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.SnapProjectionMatrix();
		}
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x000246B1 File Offset: 0x000228B1
	public void OnLoreleiStep()
	{
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x000246B4 File Offset: 0x000228B4
	public void OnLoreleiAimBegin(LaserAim.MODE nMode, bool bForceNoTransition, TransitionSettings hOverrideTransition = null)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (nMode == LaserAim.MODE.FIRSTPERSON && !bForceNoTransition)
		{
			if (hOverrideTransition != null)
			{
				this.SetGameViewTransition(hOverrideTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			else
			{
				this.SetGameViewTransition(loreleiSettings.firstPersonBeginTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
		}
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			this.m_hRoomParentsInScene[i].OnLoreleiAimBegin(nMode);
			i++;
		}
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x00024724 File Offset: 0x00022924
	public void OnLoreleiAimEnd(bool bForceNoTransition, TransitionSettings hOverrideTransition = null)
	{
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		LaserAim.MODE laserAimMode = this.m_hLorelei.GetLaserAimMode();
		if (laserAimMode == LaserAim.MODE.FIRSTPERSON)
		{
			if (!bForceNoTransition)
			{
				if (hOverrideTransition != null)
				{
					this.SetGameViewTransition(hOverrideTransition, FuzzyTransition.TransitionType.Generic, 0f);
				}
				else
				{
					this.SetGameViewTransition(loreleiSettings.firstPersonEndTransition, FuzzyTransition.TransitionType.Generic, 0f);
				}
			}
			globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Camera, null);
		}
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			this.m_hRoomParentsInScene[i].OnLoreleiAimEnd(laserAimMode);
			i++;
		}
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x000247B8 File Offset: 0x000229B8
	public void OnCameraObserverChange(Observer hObserver)
	{
		if (hObserver != null)
		{
			RoomParent currentRoom = hObserver.GetCurrentRoom();
			if (currentRoom != null && currentRoom.ambientLoop.CanPlay())
			{
				if (currentRoom != this.m_hCurrentAmbientLoopRoom)
				{
					if (this.m_hCurrentAmbientLoopRoom != null && this.m_hCurrentAmbientLoopRoom.ambientLoop.HasDedicatedInstance())
					{
						this.m_hCurrentAmbientLoopRoom.ambientLoop.Stop(true, 0.1f, false);
					}
					this.m_hCurrentAmbientLoopRoom = currentRoom;
					this.m_hCurrentAmbientLoopRoom.ambientLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.SFX, false);
					this.m_hCurrentAmbientLoopRoom.ambientLoop.PlayDedicated(0f, 0f);
					return;
				}
			}
			else if (this.m_hCurrentAmbientLoopRoom != null && this.m_hCurrentAmbientLoopRoom.ambientLoop.HasDedicatedInstance())
			{
				this.m_hCurrentAmbientLoopRoom.ambientLoop.Stop(true, 0.1f, false);
				this.m_hCurrentAmbientLoopRoom = null;
			}
		}
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x000248AC File Offset: 0x00022AAC
	public void RequestInteract(Interact hInteract, bool bCanBeQueued = false)
	{
		if (bCanBeQueued)
		{
			this.m_hLorelei.QueuePendingInteract(hInteract);
			return;
		}
		this.m_hLorelei.SetPendingInteract(hInteract, false);
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x000248CB File Offset: 0x00022ACB
	public void RequestInventory(Interact hUseItemInteractOverride = null)
	{
		this.m_hLorelei.RequestInventory(hUseItemInteractOverride);
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x000248D9 File Offset: 0x00022AD9
	public void RequestInsertDisc()
	{
		this.m_hLorelei.RequestInsertDisc();
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x000248E6 File Offset: 0x00022AE6
	public void RequestObservation()
	{
		this.m_hLorelei.RequestObservation();
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x000248F3 File Offset: 0x00022AF3
	public bool IsContemplateInProgress()
	{
		return this.m_hLorelei.IsContemplateInProgress();
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x00024900 File Offset: 0x00022B00
	public void OnContemplateMemoriesCompleted()
	{
		this.m_hLorelei.OnContemplateMemoriesCompleted();
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0002490D File Offset: 0x00022B0D
	public bool IsInventoryInteract(Interact hInteract)
	{
		return this.m_hLorelei.IsInventoryInteract(hInteract);
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0002491B File Offset: 0x00022B1B
	public bool IsInsertDiscInteract(Interact hInteract)
	{
		return this.m_hLorelei.IsInsertDiscInteract(hInteract);
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x00024929 File Offset: 0x00022B29
	public void RequestPuzzleView(PuzzleView hPuzzleView)
	{
		if (this.m_hActivePuzzleView != null)
		{
			return;
		}
		this.m_hPendingPuzzleView = hPuzzleView;
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x00024941 File Offset: 0x00022B41
	public bool IsPuzzleViewActive()
	{
		return this.m_hActivePuzzleView != null;
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x0002494F File Offset: 0x00022B4F
	public bool IsPuzzleViewPending()
	{
		return this.m_hPendingPuzzleView != null;
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x0002495D File Offset: 0x00022B5D
	public PuzzleView GetActivePuzzleView()
	{
		return this.m_hActivePuzzleView;
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x00024968 File Offset: 0x00022B68
	public void OnCameraZoneStateChange()
	{
		if (!InteractHandler.Instance.IsInteractInProgress())
		{
			for (int i = 0; i < this.m_hLevelNPCs.Count; i++)
			{
				this.m_hLevelNPCs[i].OnCameraZoneStateChange();
			}
		}
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x000249A8 File Offset: 0x00022BA8
	public void OnInteractBegin()
	{
		for (int i = 0; i < this.m_hLevelNPCs.Count; i++)
		{
			this.m_hLevelNPCs[i].OnInteractBegin();
		}
		FuzzyAchievementHandler.CheckAchievementState();
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x000249E4 File Offset: 0x00022BE4
	public void OnInteractComplete(Interact hInteract, Interact.CompleteStatus nStatus)
	{
		bool flag = (nStatus & Interact.CompleteStatus.EventsOnly) > Interact.CompleteStatus.None;
		hInteract.OnInteractComplete();
		if (!flag)
		{
			this.UpdateActiveObjects(0f);
		}
		for (int i = 0; i < this.m_hLevelNPCs.Count; i++)
		{
			this.m_hLevelNPCs[i].OnInteractComplete(hInteract, nStatus);
		}
		if (!flag)
		{
			RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
			if (currentRoom != null)
			{
				currentRoom.OnInteractCompletePreSnap(this.m_fGameTime);
			}
			this.SnapAllObservers();
			if (currentRoom != null)
			{
				currentRoom.OnInteractCompletePostSnap(this.m_fGameTime);
			}
		}
		FuzzyAchievementHandler.CheckAchievementState();
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x00024A7C File Offset: 0x00022C7C
	public void OnInteractFlagsChanged(HashSet<string> hFlagsAdded, HashSet<string> hFlagsRemoved)
	{
		this.m_hLorelei.OnInteractFlagsChanged(hFlagsAdded, hFlagsRemoved);
		for (int i = 0; i < this.m_hLevelNPCs.Count; i++)
		{
			this.m_hLevelNPCs[i].OnInteractFlagsChanged(hFlagsAdded, hFlagsRemoved);
		}
		for (int j = 0; j < this.m_hRoomParentsInScene.Count; j++)
		{
			this.m_hRoomParentsInScene[j].OnInteractFlagsChanged(hFlagsAdded, hFlagsRemoved);
		}
		InteractHandler instance = InteractHandler.Instance;
		foreach (InteractFlagResponder interactFlagResponder in this.m_hFlagResponders)
		{
			interactFlagResponder.OnInteractFlagsChanged(instance, true);
		}
		PoserHandler.Instance.OnInteractFlagsChanged(instance);
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic.Instance.OnInteractFlagsChanged(instance);
		}
		if (OCU3EndingLogic.IsInitiated)
		{
			OCU3EndingLogic.Instance.OnInteractFlagsChanged(instance);
		}
		if (this.OnInteractFlagsChangedCallback != null)
		{
			this.OnInteractFlagsChangedCallback(hFlagsAdded, hFlagsRemoved);
		}
		MusicHandler.Instance.OnInteractFlagsChanged(instance);
		if (hFlagsAdded.Count > 0)
		{
			ProgressHandler.Instance.RecalculateProgress(false);
		}
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00024B98 File Offset: 0x00022D98
	public void OnInventoryItemAdded(InventoryItem hItem)
	{
		InteractHandler instance = InteractHandler.Instance;
		if (InteractHandler.Instance.IsDollarItem(hItem) && !InteractHandler.Instance.HasFlag("HASDOLLARS"))
		{
			InteractHandler.Instance.External_AddFlag("HASDOLLARS", false);
		}
		foreach (InventoryItemResponder inventoryItemResponder in this.m_hInventoryItemResponders)
		{
			inventoryItemResponder.OnInventoryChanged(instance, true);
		}
		FuzzyAchievementHandler.CheckAchievementState();
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00024C24 File Offset: 0x00022E24
	public void OnInventoryItemRemoved(InventoryItem hItem)
	{
		InteractHandler instance = InteractHandler.Instance;
		if (InteractHandler.Instance.IsDollarItem(hItem) && InteractHandler.Instance.HasFlag("HASDOLLARS"))
		{
			InteractHandler.Instance.External_RemoveFlag("HASDOLLARS", false);
		}
		foreach (InventoryItemResponder inventoryItemResponder in this.m_hInventoryItemResponders)
		{
			inventoryItemResponder.OnInventoryChanged(instance, true);
		}
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00024CAC File Offset: 0x00022EAC
	public void OnInventoryChanged()
	{
		InteractHandler instance = InteractHandler.Instance;
		bool flag = InteractHandler.Instance.GetItemDollarCount() > 0;
		if (flag && !InteractHandler.Instance.HasFlag("HASDOLLARS"))
		{
			InteractHandler.Instance.External_AddFlag("HASDOLLARS", false);
		}
		else if (!flag && InteractHandler.Instance.HasFlag("HASDOLLARS"))
		{
			InteractHandler.Instance.External_RemoveFlag("HASDOLLARS", false);
		}
		foreach (InventoryItemResponder inventoryItemResponder in this.m_hInventoryItemResponders)
		{
			inventoryItemResponder.OnInventoryChanged(instance, true);
		}
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00024D5C File Offset: 0x00022F5C
	public void ProcessInteractEvents(Interact hInteract, bool bEventChangedFlags, List<Interact.EVENT> hEventQueue)
	{
		if (this.m_hLorelei != null)
		{
			this.m_hLorelei.ProcessInteractEvents(hInteract, bEventChangedFlags, hEventQueue, false);
		}
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x00024D7C File Offset: 0x00022F7C
	private void UpdateGameView(float fDeltaTime)
	{
		this.m_hCamera.targetTexture = this.m_hGameView.GetRenderTexture();
		if (this.m_bFreezeFrame)
		{
			this.m_hGameView.OnFreezeFrameStart();
			this.m_bFreezeFrame = false;
		}
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		this.m_hGameView.OnUpdate(fDeltaTime, fDeltaTime);
		this.m_hGameView.GetGameViewMaterial();
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		BlurPostEffect blurPostEffect = this.m_hLevelCamera.GetBlurPostEffect();
		bool flag = InteractHandler.Instance.IsInteractInProgress();
		TransitionSettings.Snapshot l_hSharedTempSnapshot = TransitionSettings.l_hSharedTempSnapshot;
		this.m_hGameViewTransitions.GetSnapshot(TransitionSettings.SnapshotFilter.All, ref l_hSharedTempSnapshot);
		FogSettings fogSettings = globalShaderParams.GetCurrentRenderSettings();
		GlobalShaderParams.ShaderParamsOverride shaderParamsOverride = null;
		if (this.m_hLorelei.GetCurrentRoom() != null)
		{
			shaderParamsOverride = this.m_hLorelei.GetCurrentRoom().GetGlobalShaderParamsOverride(false);
		}
		if (flag)
		{
			FogSettings activeDialogFog = InteractHandler.Instance.GetActiveDialogFog();
			fogSettings = globalShaderParams.GetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Interact);
			if (activeDialogFog != null)
			{
				if (fogSettings != activeDialogFog)
				{
					globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Interact, activeDialogFog);
				}
			}
			else if (!InteractHandler.Instance.IsActiveDialogWithSubtitles() && fogSettings != interactShared.interactFog)
			{
				fogSettings = interactShared.interactFog;
				globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Interact, interactShared.interactFog);
			}
			if (!InteractHandler.Instance.IsActiveDialogWithSubtitles() || activeDialogFog != null)
			{
				shaderParamsOverride = null;
			}
			if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning() && ConsoleLogic.Instance.IsDebugMenuActive())
			{
				shaderParamsOverride = ConsoleLogic.Instance.GetDebugMenuShaderParamsOverride();
			}
		}
		else if (this.m_hActivePuzzleView != null)
		{
			globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Interact, this.m_hActivePuzzleView.gameViewFog);
			shaderParamsOverride = null;
		}
		if (this.m_hLorelei.GetLaserAimMode() == LaserAim.MODE.FIRSTPERSON)
		{
			FogSettings firstPersonOverrideFog = this.m_hLorelei.GetFirstPersonOverrideFog();
			if (firstPersonOverrideFog != null)
			{
				globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Camera, firstPersonOverrideFog);
			}
			else
			{
				globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Camera, loreleiSettings.firstPersonFog);
			}
			this.m_hLorelei.GetFirstPersonAdditiveValues(ref l_hSharedTempSnapshot.m_additiveValues);
			shaderParamsOverride = null;
		}
		if (!UIElement_MenuSystem.UseMenuSystemOverrides())
		{
			this.m_hMainCameraGameViewModifiers.AppendAdditiveValuesTo(ref l_hSharedTempSnapshot.m_additiveValues);
		}
		l_hSharedTempSnapshot.ApplyGlobalShaderParams(globalShaderParams);
		globalShaderParams.ApplyGameViewTransform(flag ? Time.time : this.m_fGameTime);
		globalShaderParams.SetShaderParamsOverride(shaderParamsOverride);
		l_hSharedTempSnapshot.ApplyBlur(blurPostEffect);
		l_hSharedTempSnapshot.ApplyGameView(this.m_hGameView);
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x00024FD0 File Offset: 0x000231D0
	public void AddActiveObject(IActiveObject hActiveObject)
	{
		if (this.m_hActiveObjects.AddUnique(hActiveObject))
		{
			this.m_hActiveObjectTransforms.AddUnique(hActiveObject.GetTransform());
			hActiveObject.OnActiveUpdateStart();
		}
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x00024FF8 File Offset: 0x000231F8
	public void UpdateActiveObjects(float fDeltaTime)
	{
		int i = 0;
		while (i < this.m_hActiveObjects.Count)
		{
			IActiveObject activeObject = this.m_hActiveObjects[i];
			if (!activeObject.ActiveUpdate(fDeltaTime))
			{
				activeObject.OnActiveUpdateEnd();
				this.m_hActiveObjectTransforms.Remove(activeObject.GetTransform());
				this.m_hActiveObjects.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x00025057 File Offset: 0x00023257
	public void RemoveActiveObject(IActiveObject hActiveObject)
	{
		if (this.m_hActiveObjects.Remove(hActiveObject))
		{
			hActiveObject.OnActiveUpdateEnd();
			this.m_hActiveObjectTransforms.Remove(hActiveObject.GetTransform());
		}
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x0002507F File Offset: 0x0002327F
	public void SetSnapObservers(bool bValue = true)
	{
		this.m_bSnapObservers = bValue;
	}

	// Token: 0x060005B1 RID: 1457 RVA: 0x00025088 File Offset: 0x00023288
	private void UpdateObservers(float fDeltaTime, float fSmoothDeltaTime, bool bIsPassiveLoop)
	{
		bool bSnapObservers = this.m_bSnapObservers;
		this.m_bSnapObservers = false;
		SGGameInput gameInput = SGFW.GameInput;
		this.m_hMainCameraGameViewModifiers = default(RoomCameraModifier.GameViewModifiers);
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		bool flag = false;
		float num = 0f;
		bool flag2 = false;
		CameraGripMode cameraGripMode = CameraGripMode.Stable;
		float num2 = 1f;
		float num3 = 1f;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		Vector3 vector3 = Vector3.zero;
		if (currentRoom != null)
		{
			currentRoom.UpdateObserver(fDeltaTime, fSmoothDeltaTime, false, this.GetObserverFollowPos(), bIsPassiveLoop);
			float num4;
			if (currentRoom.GetObserverFOV(out num4))
			{
				this.m_fCameraBaseFOV = num4;
			}
			float num5;
			if (currentRoom.GetObserverOrthographicSize(out num5))
			{
				num = num5;
				flag = true;
			}
			if (!bIsPassiveLoop)
			{
				currentRoom.GetGameViewModifiers(out this.m_hMainCameraGameViewModifiers);
				currentRoom.GetAdditiveGameViewTransform(out vector, out vector2, out vector3);
			}
			currentRoom.GetCameraParams(out cameraGripMode, out num2, out num3);
			bool flag3;
			if (currentRoom.GetCameraColliderParams(out flag3))
			{
				flag2 = flag3;
			}
		}
		this.m_hLorelei.GetCurrentEditPos();
		if (bSnapObservers)
		{
			this.SnapAllObservers();
		}
		float num6 = this.m_hLevelCamera.GetFOV();
		Vector3 vector4 = this.m_hLevelCamera.GetPosition();
		Quaternion quaternion = this.m_hLevelCamera.GetRotation();
		LaserAim.MODE mode = this.m_hLorelei.GetLaserAimMode();
		FuzzyLogic.CameraOverrideType cameraOverrideType = FuzzyLogic.CameraOverrideType.None;
		if (CutsceneHandler.Instance.IsForegroundCutsceneInProgress())
		{
			mode = LaserAim.MODE.NONE;
		}
		else
		{
			this.m_bCutsceneSnapProjectionPending = true;
		}
		if (mode == LaserAim.MODE.FIRSTPERSON)
		{
			cameraOverrideType = FuzzyLogic.CameraOverrideType.FirstPerson;
			vector2 = Vector3.zero;
			cameraGripMode = CameraGripMode.Stable;
			num6 = this.m_hLorelei.GetFirstPersonCameraFOV();
			flag = false;
			flag2 = false;
			vector4 = (this.m_vLastCameraFollowPos = this.m_hLorelei.GetFirstPersonCameraPosition());
			quaternion = (this.m_qLastCameraFollowRot = this.m_hLorelei.GetFirstPersonCameraRotation());
			this.m_vCameraCurrentRevolve = Vector2.zero;
			TransitionSettings.Snapshot l_hSharedTempSnapshot = TransitionSettings.l_hSharedTempSnapshot;
			this.m_hGameViewTransitions.GetSnapshot(TransitionSettings.SnapshotFilter.AdditiveCamera, ref l_hSharedTempSnapshot);
			Vector3 vector5;
			Vector3 vector6;
			Vector3 vector7;
			Vector3 vector8;
			float num7;
			float num8;
			l_hSharedTempSnapshot.GetCameraModifiers(out vector5, out vector6, out vector7, out vector8, out num7, out num8);
			num6 += num7;
		}
		else
		{
			num6 = this.m_fCameraBaseFOV;
			vector4 = (this.m_vLastCameraFollowPos = this.m_hCameraFollow.position);
			Vector2 zero = Vector2.zero;
			this.m_vCameraCurrentRevolve = Vector2.Lerp(this.m_vCameraCurrentRevolve, zero, fSmoothDeltaTime * gameplaySettings.gameCameraRevolveLerp);
			quaternion = (this.m_qLastCameraFollowRot = this.m_hCameraFollow.rotation);
		}
		if (this.m_hLorelei != null && gameplaySettings.showLoreleiRoom)
		{
			RoomParent currentRoom2 = this.m_hLorelei.GetCurrentRoom();
			RoomParent roomParent = null;
			if (this.m_hCameraObserver != null)
			{
				roomParent = this.m_hCameraObserver.GetCurrentRoom();
			}
			if (roomParent != null && currentRoom2 != null && currentRoom2 != roomParent)
			{
				vector4 = RoomParent.RemapPositionBetweenSpaces(vector4, roomParent, currentRoom2);
			}
		}
		FogSettings fogSettings = ((this.m_hCameraObserver != null) ? this.m_hCameraObserver.cameraFog : null);
		FogSettings fogSettings2 = (CutsceneHandler.Instance.IsForegroundCutsceneInProgress() ? fogSettings : null);
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Observer, fogSettings);
		globalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.ObserverCutscene, fogSettings2);
		this.m_fCameraGripTimer += fSmoothDeltaTime * num3;
		Vector3 vector9;
		Quaternion quaternion2;
		FuzzyLogic.GetAdditiveCameraGripModeValues(cameraGripMode, this.m_fCameraGripTimer, num2, quaternion, out vector9, out quaternion2);
		this.m_hLevelCamera.SetFOV(num6);
		this.m_hLevelCamera.SetPosition(vector4 + vector9);
		this.m_hLevelCamera.SetRotation(quaternion * quaternion2);
		this.m_hLevelCamera.SetRevolve(this.m_vCameraCurrentRevolve);
		if (InteractHandler.Instance.IsActiveDialogWithSubtitles())
		{
			if (InteractHandler.Instance.ApplyActiveDialogSubtitleCamera(fDeltaTime, fSmoothDeltaTime, this.m_hLevelCamera))
			{
				cameraOverrideType = FuzzyLogic.CameraOverrideType.DialogSubtitleCamera;
			}
		}
		else if (this.m_hActivePuzzleView != null)
		{
			cameraOverrideType = FuzzyLogic.CameraOverrideType.PuzzleView;
			this.m_hActivePuzzleView.ApplyCamera(fDeltaTime, fSmoothDeltaTime, this.m_hLevelCamera);
		}
		if (cameraOverrideType == FuzzyLogic.CameraOverrideType.None)
		{
			Camera camera = this.m_hLevelCamera.GetCamera();
			if (camera.orthographic = flag)
			{
				camera.orthographicSize = num;
			}
		}
		else
		{
			vector = Vector3.zero;
			vector2 = Vector3.zero;
			vector3 = Vector3.zero;
			this.m_hMainCameraGameViewModifiers = default(RoomCameraModifier.GameViewModifiers);
		}
		SGGameView.GetInstance().SetAdditiveTransform(vector, Quaternion.Euler(vector2), vector3, SGGameView.AdditiveTransformLayer.CameraZoneModifier);
		this.m_bSnapProjectionMatrix |= this.m_nLastCameraOverride != cameraOverrideType;
		if (this.m_nLastLaserAimMode == LaserAim.MODE.FIRSTPERSON && this.m_nLastLaserAimMode != mode)
		{
			this.m_bSnapProjectionMatrix = true;
		}
		else if (this.m_bCutsceneSnapProjectionPending && CutsceneHandler.Instance.IsForegroundCutsceneInProgress())
		{
			this.m_bSnapProjectionMatrix = true;
			this.m_bCutsceneSnapProjectionPending = false;
		}
		this.m_nLastCameraOverride = cameraOverrideType;
		this.m_nLastLaserAimMode = mode;
		if (this.m_bSnapProjectionMatrix)
		{
			this.m_bSnapProjectionMatrix = false;
			ScreenSpaceTextureProjectionLocker screenSpaceTextureProjectionLocker;
			if (this.m_hCamera.TryGetComponent<ScreenSpaceTextureProjectionLocker>(out screenSpaceTextureProjectionLocker))
			{
				screenSpaceTextureProjectionLocker.SnapProjectionMatrix();
			}
		}
		this.m_hLevelCamera.GetCameraShakes().Update(this.GetUpdateCameraShakeLayerMask(), fDeltaTime);
		this.m_hLevelCamera.ApplyCameraShake(this.GetApplyCameraShakeLayerMask());
		Collider collider = this.m_hLevelCamera.GetCollider();
		if (collider != null)
		{
			collider.enabled = flag2;
		}
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x00025567 File Offset: 0x00023767
	public void QueueSnapProjectionMatrix()
	{
		this.m_bSnapProjectionMatrix = true;
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x00025570 File Offset: 0x00023770
	private void UpdateAnimatorCullingState()
	{
		bool flag = true;
		if (this.m_bManageAnimatorStateByRoomVisibility != flag)
		{
			this.m_bManageAnimatorStateByRoomVisibility = flag;
			foreach (RoomParent roomParent in this.m_hRoomParentsInScene)
			{
				roomParent.SetAnimatorsEnabledState(!this.m_bManageAnimatorStateByRoomVisibility);
			}
			this.m_hAlwaysAnimateRoomParents.Clear();
			this.m_hAlwaysAnimateRoomParentsCache.Clear();
		}
		if (!this.m_bManageAnimatorStateByRoomVisibility)
		{
			return;
		}
		int i = 0;
		int count = this.m_hVisibleRoomParents.Count;
		while (i < count)
		{
			this.m_hAlwaysAnimateRoomParentsCache.Add(this.m_hVisibleRoomParents[i]);
			i++;
		}
		foreach (RoomParent roomParent2 in this.m_hAlwaysAnimateRoomParentsCache)
		{
			roomParent2.SetAnimatorsEnabledState(true);
			this.m_hAlwaysAnimateRoomParents.Remove(roomParent2);
		}
		foreach (RoomParent roomParent3 in this.m_hAlwaysAnimateRoomParents)
		{
			roomParent3.SetAnimatorsEnabledState(false);
		}
		SGHelpers.Swap<HashSet<RoomParent>>(ref this.m_hAlwaysAnimateRoomParentsCache, ref this.m_hAlwaysAnimateRoomParents);
		this.m_hAlwaysAnimateRoomParentsCache.Clear();
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x000256DC File Offset: 0x000238DC
	private void UpdateVisibleRoomParentsList()
	{
		this.m_hVisibleRoomParents.Clear();
		GlobalShaderParams globalShaderParams = this.m_hLevelCamera.GetGlobalShaderParams();
		GlobalShaderParams globalShaderParams2 = ((this.m_hMiniView != null) ? this.m_hMiniView.m_hGlobalShaderParams : null);
		if (globalShaderParams != null)
		{
			globalShaderParams.ApplyCameraParams();
		}
		if (globalShaderParams2 != null)
		{
			globalShaderParams2.ApplyCameraParams();
		}
		FuzzyGameState.Camera.l_hMain.Update(globalShaderParams);
		FuzzyGameState.Camera.l_hMiniView.Update(globalShaderParams2);
		if (this.m_bIsInPassiveLoop && FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null)
		{
			this.m_hVisibleRoomParents.Add(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom);
		}
		this.Internal_FindUniqueRoomParentsForCamera(this.m_hLevelCamera.GetCamera(), this.m_hVisibleRoomParents);
		this.UpdateMiniViewVisibility();
		if (this.m_hMiniView != null && this.m_hMiniView.m_hCamera.enabled)
		{
			this.Internal_FindUniqueRoomParentsForCamera(this.m_hMiniView.m_hCamera, this.m_hVisibleRoomParents);
		}
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x000257C0 File Offset: 0x000239C0
	private void UpdateMiniViewVisibility()
	{
		bool flag = false;
		int i = 0;
		int count = this.m_hVisibleRoomParents.Count;
		while (i < count)
		{
			flag |= this.m_hVisibleRoomParents[i].HasMiniViewScreens();
			i++;
		}
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
		{
			flag = false;
		}
		RoomCameraZone roomCameraZone;
		RoomCameraZone roomCameraZone2;
		if (CutsceneHandler.Instance.GetCutsceneCameraZones(out roomCameraZone, out roomCameraZone2) && roomCameraZone2 != null)
		{
			flag = true;
		}
		if (this.m_hMiniView != null && this.m_hMiniView.m_hCamera != null)
		{
			this.m_hMiniView.m_hCamera.enabled = flag;
		}
		FuzzyGameState.Camera.l_hMiniView.m_bEnabled = flag;
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x00025864 File Offset: 0x00023A64
	private void VisibleRoomUpdate(float fDeltaTime)
	{
		CutsceneHandler.Instance.VisibleUpdate(fDeltaTime);
		this.m_hRoomObjectsWithoutRoom.VisibleUpdate(fDeltaTime, this.m_hLorelei.GetCurrentPos());
		int i = 0;
		int count = this.m_hVisibleRoomParents.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hVisibleRoomParents[i];
			Vector3 playPositionInRoom = this.m_hLorelei.GetPlayPositionInRoom(roomParent);
			roomParent.VisibleUpdate(fDeltaTime, this.m_fGameTime, playPositionInRoom);
			i++;
		}
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x000258D4 File Offset: 0x00023AD4
	private void VisibleRoomPassiveUpdate(float fDeltaTime)
	{
		bool flag = false;
		int i = 0;
		int count = this.m_hVisibleRoomParents.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hVisibleRoomParents[i];
			roomParent.VisiblePassiveUpdate(fDeltaTime);
			flag |= roomParent.HasMiniViewScreens();
			i++;
		}
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
		{
			flag = false;
		}
		CutsceneHandler instance = CutsceneHandler.Instance;
		RoomCameraZone roomCameraZone;
		RoomCameraZone roomCameraZone2;
		if (instance.GetCutsceneCameraZones(out roomCameraZone, out roomCameraZone2) && roomCameraZone2 != null)
		{
			flag = true;
		}
		instance.VisibleUpdate(fDeltaTime);
		if (this.m_hMiniView != null && this.m_hMiniView.m_hCamera != null)
		{
			this.m_hMiniView.m_hCamera.enabled = flag;
		}
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x00025980 File Offset: 0x00023B80
	private void ApplyRenderParams()
	{
		this.m_hRoomObjectsWithoutRoom.ApplyRenderParams();
		int i = 0;
		int count = this.m_hVisibleRoomParents.Count;
		while (i < count)
		{
			this.m_hVisibleRoomParents[i].ApplyRenderParams();
			i++;
		}
		PoserHandler.Instance.ApplyRenderParams();
		if (this.OnApplyRenderParamsCallback != null)
		{
			this.OnApplyRenderParamsCallback(this.m_hActiveObjectTransforms, this.m_hVisibleRoomParents);
		}
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x000259EC File Offset: 0x00023BEC
	public string ResolveGameplayText(FuzzyLogic.GameplayTextID nID)
	{
		string text = string.Empty;
		switch (nID)
		{
		case FuzzyLogic.GameplayTextID.GrandFatherClock:
			if (this.m_hGrandFatherClockLogic != null)
			{
				string text2;
				this.m_hGrandFatherClockLogic.OnClockHintShow(out text2);
				text = text2;
			}
			break;
		case FuzzyLogic.GameplayTextID.Hausmeister:
			if (this.m_hPhoneBoothLogic != null)
			{
				string text3;
				this.m_hPhoneBoothLogic.OnHausmeisterNumberShow(out text3);
				text = text3;
			}
			break;
		case FuzzyLogic.GameplayTextID.MailOrder:
			if (this.m_hPhoneBoothLogic != null)
			{
				string text4;
				this.m_hPhoneBoothLogic.OnMailOrderNumberShow(out text4);
				text = text4;
			}
			break;
		case FuzzyLogic.GameplayTextID.EspressoClub:
			if (this.m_hPhoneBoothLogic != null)
			{
				string text5;
				this.m_hPhoneBoothLogic.OnEspressoClubNumberShow(out text5);
				text = text5;
			}
			break;
		case FuzzyLogic.GameplayTextID.LorenzoDate:
		case FuzzyLogic.GameplayTextID.RenateDate:
		case FuzzyLogic.GameplayTextID.RenzoDate:
		case FuzzyLogic.GameplayTextID.LoreleiDate:
			if (this.m_hZodiacLockLogic != null)
			{
				text = this.m_hZodiacLockLogic.GetBirthDate(nID);
			}
			break;
		case FuzzyLogic.GameplayTextID.LunarDate01:
		case FuzzyLogic.GameplayTextID.LunarDate02:
		case FuzzyLogic.GameplayTextID.LunarDate03:
		case FuzzyLogic.GameplayTextID.LunarDate04:
		case FuzzyLogic.GameplayTextID.LunarDate05:
			if (this.m_hJournalPuzzleLogic != null)
			{
				text = this.m_hJournalPuzzleLogic.GetLunarDate(nID);
			}
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint01:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_01:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_02:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_03:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_04:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_05:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_06:
		case FuzzyLogic.GameplayTextID.MapTubeHint02_07:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_01:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_02:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_03:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_04:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_05:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_06:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_07:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_08:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_09:
		case FuzzyLogic.GameplayTextID.MapTubeHint05_10:
			if (this.m_hFirstMapTubeLogic != null)
			{
				text = this.m_hFirstMapTubeLogic.GetMapTubeHint(nID);
			}
			break;
		case FuzzyLogic.GameplayTextID.CaveDirection01:
		case FuzzyLogic.GameplayTextID.CaveDirection02:
		case FuzzyLogic.GameplayTextID.CaveDirection03:
		case FuzzyLogic.GameplayTextID.CaveDirection04:
		case FuzzyLogic.GameplayTextID.CaveDirection05:
		case FuzzyLogic.GameplayTextID.CaveDirection06:
		case FuzzyLogic.GameplayTextID.CaveDirection07:
		case FuzzyLogic.GameplayTextID.CaveFirstDir:
		case FuzzyLogic.GameplayTextID.CaveThenDir:
			if (this.m_hCrystalBallLogic != null)
			{
				text = this.m_hCrystalBallLogic.GetCaveText(nID);
			}
			break;
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint01:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint02:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint03:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint04:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint05:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint06:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint07:
		case FuzzyLogic.GameplayTextID.ConsoleControllerHint08:
			if (this.m_hNumbersConsoleControllerLogic != null)
			{
				text = this.m_hNumbersConsoleControllerLogic.GetConsoleControllerHint(nID);
			}
			break;
		case FuzzyLogic.GameplayTextID.AdventureRune01:
		case FuzzyLogic.GameplayTextID.AdventureRune02:
		case FuzzyLogic.GameplayTextID.AdventureRune03:
		case FuzzyLogic.GameplayTextID.AdventureRune04:
		case FuzzyLogic.GameplayTextID.AdventureRune05:
			if (this.m_hSuperComputerLogic != null)
			{
				text = this.m_hSuperComputerLogic.GetAdventureRune(nID);
			}
			break;
		}
		return text;
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00025C29 File Offset: 0x00023E29
	public string GetBoltLogicTotalString()
	{
		return string.Format("{0:00}", this.m_hBoltLockDoorsInScene.Count);
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x00025C48 File Offset: 0x00023E48
	public string GetBoltLogicCompletedString()
	{
		int num = 0;
		for (int i = 0; i < this.m_hBoltLockDoorsInScene.Count; i++)
		{
			if (this.m_hBoltLockDoorsInScene[i].hScript.solvedInteract.HasBeenShown())
			{
				num++;
			}
		}
		return string.Format("{0:00}", num);
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x00025CA0 File Offset: 0x00023EA0
	public string ResolveBoltNumberText(DocumentAsset hActiveDocument)
	{
		if (hActiveDocument != null)
		{
			for (int i = 0; i < this.m_hBoltLockDoorScrambleLookup.Count; i++)
			{
				int num = this.m_hBoltLockDoorScrambleLookup[i];
				if (this.m_hBoltLockDoorsInScene[num].hHintDocument == hActiveDocument)
				{
					return this.m_hBoltLockDoorsInScene[num].sNumber;
				}
			}
		}
		return string.Empty;
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00025D09 File Offset: 0x00023F09
	private void UpdateCarRadio(float fDeltaTime)
	{
		if (this.m_hCarRadioLogic != null)
		{
			this.m_hCarRadioLogic.OnUpdate(fDeltaTime);
		}
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x00025D28 File Offset: 0x00023F28
	public Elevator GetElevatorInRoom(RoomParent hRoom)
	{
		Elevator elevator = null;
		if (this.m_hElevatorLogic != null)
		{
			for (int i = 0; i < this.m_hElevatorLogic.floorElevators.Count; i++)
			{
				if (this.m_hElevatorLogic.floorElevators[i] != null && this.m_hElevatorLogic.floorElevators[i].GetRoom() == hRoom)
				{
					elevator = this.m_hElevatorLogic.floorElevators[i];
					break;
				}
			}
		}
		return elevator;
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00025DAC File Offset: 0x00023FAC
	public bool IsElevatorInMotion(out bool bLoreleiIsInside, out bool bLoreleiIsHidden)
	{
		bLoreleiIsInside = false;
		bLoreleiIsHidden = false;
		if (this.m_hElevatorLogic != null && this.m_hElevatorLogic.IsElevatorInMotion())
		{
			bLoreleiIsInside = this.m_hElevatorLogic.IsLoreleiInside();
			bLoreleiIsHidden = this.m_hElevatorLogic.IsLoreleiHidden();
			return true;
		}
		return false;
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00025DEC File Offset: 0x00023FEC
	public bool IsLoreleiHiddenInElevator()
	{
		return this.m_hElevatorLogic != null && this.m_hElevatorLogic.IsElevatorInMotion() && this.m_hElevatorLogic.IsLoreleiHidden();
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x00025E16 File Offset: 0x00024016
	public void CallElevator(RoomParent hRoom)
	{
		if (this.m_hElevatorLogic != null)
		{
			this.m_hElevatorLogic.CallElevator(hRoom);
		}
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x00025E32 File Offset: 0x00024032
	public void CallElevator(int nFloorIndex, bool bLoreleiIsInside = true)
	{
		if (this.m_hElevatorLogic != null)
		{
			this.m_hElevatorLogic.CallElevator(nFloorIndex, bLoreleiIsInside);
		}
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00025E4F File Offset: 0x0002404F
	private void UpdateElevator(float fDeltaTime)
	{
		if (this.m_hElevatorLogic != null && !this.IsContemplateInProgress())
		{
			this.m_hElevatorLogic.OnUpdate(fDeltaTime);
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00025E74 File Offset: 0x00024074
	private void UpdateLaserDetectors(float fDeltaTime)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		float num = 0f;
		this.m_hStrongestLaserDetector = null;
		this.m_fLaserDetectorDistanceCurveTime = 0f;
		LaserDetector laserDetector;
		float num2;
		float num3;
		if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null && FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetStrongestLaserDetector(out laserDetector, out num2, out num3))
		{
			this.m_hStrongestLaserDetector = laserDetector;
			num = num2;
			this.m_fLaserDetectorDistanceCurveTime = num3;
		}
		if (this.m_hStrongestLaserDetector != null)
		{
			this.m_fLaserDetectorSignal = Mathf.Lerp(this.m_fLaserDetectorSignal, num, fDeltaTime * loreleiSettings.laserDetectorSignalLerp);
			return;
		}
		this.m_fLaserDetectorSignal = 0f;
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00025F03 File Offset: 0x00024103
	public float GetLaserDetectorSignal()
	{
		return this.m_fLaserDetectorSignal;
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00025F0C File Offset: 0x0002410C
	public LaserDetector GetStrongestLaserDetector(out float fReactSignal)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (this.m_hStrongestLaserDetector != null)
		{
			fReactSignal = Mathf.Clamp01(loreleiSettings.laserDetectorReactFalloff.Evaluate(this.m_fLaserDetectorDistanceCurveTime));
			return this.m_hStrongestLaserDetector;
		}
		fReactSignal = 0f;
		return null;
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00025F54 File Offset: 0x00024154
	private void UpdateNPCs(float fDeltaTime, bool bIsPassiveLoop)
	{
		for (int i = 0; i < this.m_hLevelNPCs.Count; i++)
		{
			if (!bIsPassiveLoop)
			{
				this.m_hLevelNPCs[i].OnUpdate(fDeltaTime);
			}
			else
			{
				this.m_hLevelNPCs[i].OnPassiveUpdate(fDeltaTime);
			}
			this.m_hLevelNPCs[i].ApplyRenderSpecific(fDeltaTime);
		}
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00025FB4 File Offset: 0x000241B4
	private void UpdateRoomAudio(float fDeltaTime)
	{
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		if (currentRoom != null)
		{
			Vector3 playPositionInRoom = this.m_hLorelei.GetPlayPositionInRoom(currentRoom);
			Vector3 vector = playPositionInRoom + Vector3.up * this.m_hLorelei.GetEyeHeight();
			currentRoom.UpdateRoomAudio(fDeltaTime, playPositionInRoom, vector);
		}
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00026008 File Offset: 0x00024208
	public void OnUpdate(float fDeltaTime)
	{
		UIElement_MenuSystem uielement_MenuSystem = null;
		SGPlatform instance = SGPlatform.Instance;
		SGPlatform.PauseRequestState pauseRequestState = instance.GetPauseRequestState();
		if (this.m_hMainMenuCategory != null && this.m_hMainMenuCategory.IsVisible())
		{
			uielement_MenuSystem = this.m_hMainMenu;
		}
		if (uielement_MenuSystem == null && this.m_hIngameMenuCategory != null)
		{
			if (this.m_hIngameMenuCategory.IsVisible())
			{
				uielement_MenuSystem = this.m_hIngameMenu;
			}
			else if ((pauseRequestState != SGPlatform.PauseRequestState.None || this.m_hIngameMenu.CheckShowMenuSystem()) && (!InteractHandler.Instance.HasFlag("END") || pauseRequestState != SGPlatform.PauseRequestState.None))
			{
				uielement_MenuSystem = this.m_hIngameMenu;
				if (pauseRequestState != SGPlatform.PauseRequestState.None)
				{
					SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame, 0f, SGGameAudio.MixerModifier.None);
					SGFW.GameAudio.ApplyMixerValues();
					SGFW.GameAudio.Hibernate(true);
				}
				else
				{
					SGFW.GameAudio.Hibernate(false);
				}
				if (pauseRequestState == SGPlatform.PauseRequestState.FocusLost)
				{
					this.m_hIngameMenu.SetMenuSystemVisibility(true, true);
					this.m_hIngameMenu.OnShow(0.1f, true);
				}
				else
				{
					CameraAutoShaderParams.RequestResetShaderTime();
					this.m_hIngameMenu.SetMenuSystemVisibility(true, false);
					this.m_hIngameMenu.OnShow(0.4f, false);
				}
				this.OnMenuShow(this.m_hIngameMenu);
			}
		}
		if (uielement_MenuSystem != null)
		{
			if (!UIElement_MenuSystem.IsMenuSystemShowingOutOfFocusPage())
			{
				instance.RequestMissingControllerCheck();
			}
			FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Shoot);
			FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Interact);
			FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.DialogConfirm);
			if (!uielement_MenuSystem.OnUpdate(Time.unscaledDeltaTime))
			{
				Time.timeScale = 1f;
				this.OnMenuHide(uielement_MenuSystem);
				if (uielement_MenuSystem == this.m_hIngameMenu)
				{
					SGFW.GameAudio.UnHibernate(false);
					if (MazeManLogic.IsInitiated)
					{
						MazeManLogic.Instance.OnIngameMenuHide();
					}
				}
			}
			else
			{
				Time.timeScale = 1E-06f;
				float num = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
				if (this.m_nTickMenuTransitionFrameDelay >= 0)
				{
					this.m_nTickMenuTransitionFrameDelay--;
					num = 0f;
				}
				this.UpdateTransitions(num, true);
			}
			float num2 = SGFW.GameAudio.GetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame);
			float num3;
			if (BootScript.Instance.IsTitleScreenMusicFadeOutInProgress(out num3))
			{
				if (num2 < 1f)
				{
					num2 += Time.unscaledDeltaTime * 5f;
					num2 = Mathf.Min(num2, 1f);
				}
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame, num2, SGGameAudio.MixerModifier.None);
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SFX, 0f, SGGameAudio.MixerModifier.None);
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Music, 0f, SGGameAudio.MixerModifier.None);
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, num3, SGGameAudio.MixerModifier.None);
				return;
			}
			if (num2 > 0f)
			{
				num2 -= Time.unscaledDeltaTime * 5f;
				num2 = Mathf.Max(num2, 0f);
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame, num2, SGGameAudio.MixerModifier.None);
				return;
			}
		}
		else
		{
			float num4 = SGFW.GameAudio.GetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame);
			if (num4 < 1f)
			{
				num4 += Time.unscaledDeltaTime * 5f;
				num4 = Mathf.Min(num4, 1f);
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame, num4, SGGameAudio.MixerModifier.None);
			}
		}
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x000262DC File Offset: 0x000244DC
	public bool IsInMenu()
	{
		return (this.m_hIngameMenuCategory != null && this.m_hIngameMenuCategory.IsVisible()) || (this.m_hMainMenuCategory != null && this.m_hMainMenuCategory.IsVisible());
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x0002630D File Offset: 0x0002450D
	public bool IsInIngameMenu()
	{
		return this.m_hIngameMenuCategory != null && this.m_hIngameMenuCategory.IsVisible();
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x00026327 File Offset: 0x00024527
	public bool IsInTitleScreenMenu(out bool bIsSubMenu)
	{
		bIsSubMenu = false;
		if (this.m_hMainMenuCategory != null && this.m_hMainMenuCategory.IsVisible())
		{
			bIsSubMenu = !UIElement_MenuSystem.IsMenuSystemShowingTitleScreen();
			return true;
		}
		return false;
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x0002634E File Offset: 0x0002454E
	private void OnMenuShow(UIElement_MenuSystem hMenuSystem)
	{
		if (hMenuSystem == this.m_hIngameMenu)
		{
			this.m_nTickMenuTransitionFrameDelay = 10;
		}
		SGFW.GameRumble.SetRumbleLayerMask(SGGameRumble.RumbleLayerMask.Menu);
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x00026374 File Offset: 0x00024574
	private void OnMenuHide(UIElement_MenuSystem hMenuSystem)
	{
		SGGameRumble gameRumble = SGFW.GameRumble;
		gameRumble.StopRumbleMask(SGGameRumble.RumbleLayerMask.Menu);
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
		{
			gameRumble.SetRumbleLayerMask(SGGameRumble.RumbleLayerMask.Contemplate);
			return;
		}
		gameRumble.SetRumbleLayerMask(SGGameRumble.RumbleLayerMask.Game);
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x000263B0 File Offset: 0x000245B0
	public bool IsInPassiveLoop()
	{
		return this.m_bIsInPassiveLoop || InteractHandler.Instance.IsInteractInProgress() || this.m_bGameOverRequested || this.m_hActivePuzzleView != null || CutsceneHandler.Instance.IsForegroundCutsceneInProgress();
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x000263EC File Offset: 0x000245EC
	public void OnLateUpdate(float fDeltaTime, float fSmoothDeltaTime)
	{
		if (this.IsInMenu())
		{
			FuzzyGameState.LoreleiState.l_hLoreleiInput.ReadInputState();
			this.UpdateGameView(0f);
			this.UpdateMiniView(0f);
			this.CheckResolutionChange();
			SGGameView.GetInstance().SetAdditiveTransform(Vector3.zero, Quaternion.identity, Vector3.zero, SGGameView.AdditiveTransformLayer.CameraZoneModifier);
			return;
		}
		SGFW.TextHandler.m_hGlyphCaching.UpdateAutoReleaseCaches();
		this.m_bIsInPassiveLoop = false;
		this.m_hLorelei.UpdateBeforeGameView(fDeltaTime, fSmoothDeltaTime);
		this.m_hLevelUI.OnEarlyUpdate(fDeltaTime);
		if (!ContemplateLogic.IsInitiated || !ContemplateLogic.Instance.IsContemplateInProgress())
		{
			this.m_hReactHandler.UpdateEvents(fDeltaTime);
		}
		CutsceneHandler.UpdateKeepAliveScriptAudio();
		CutsceneHandler instance = CutsceneHandler.Instance;
		instance.OnUpdate(fSmoothDeltaTime, this.m_hLorelei.GetLoreleiInput().GetActionDown(LoreleiInput.Action.DialogConfirm));
		bool flag = instance.IsForegroundCutsceneInProgress();
		if (flag)
		{
			this.m_hLorelei.GetLoreleiInput().BlockActionThisFrame(LoreleiInput.Action.Interact);
		}
		bool flag2 = false;
		if (this.m_hActivePuzzleView != null && this.m_hActivePuzzleView.OnUpdate(fDeltaTime))
		{
			flag2 = true;
		}
		if (flag2 && this.m_hActivePuzzleView != null)
		{
			this.m_hActivePuzzleView.OnDeactivate();
			this.m_bSnapObservers = true;
			if (this.m_hActivePuzzleView.gameViewHideTransition != null)
			{
				this.SetGameViewTransition(this.m_hActivePuzzleView.gameViewHideTransition, FuzzyTransition.TransitionType.Interact, 0f);
			}
			this.m_hLevelCamera.GetGlobalShaderParams().SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Interact, null);
			this.m_hLorelei.RequestInputBlock(0.04f, null);
			this.m_hActivePuzzleView = null;
			Interact returnToInteract = this.m_hLorelei.GetReturnToInteract();
			if (returnToInteract != null && !this.m_hLorelei.HasPendingInteract())
			{
				this.m_hLorelei.SetPendingInteract(returnToInteract, false);
				this.m_hLorelei.ClearReturnToInteract();
			}
			else if (FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact))
			{
				FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Interact);
			}
		}
		this.m_bReactsRequested = false;
		bool flag3 = this.m_hLorelei.UpdateInteract(fDeltaTime);
		if (this.m_bReactsRequested)
		{
			this.m_hReactHandler.UpdateEvents(0f);
		}
		if (!flag3 && !flag && this.m_hPendingPuzzleView != null && this.m_hActivePuzzleView == null)
		{
			if (this.m_hPendingPuzzleView.gameViewShowTransition != null)
			{
				this.SetGameViewTransition(this.m_hPendingPuzzleView.gameViewShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
			}
			this.m_hActivePuzzleView = this.m_hPendingPuzzleView;
			this.m_hActivePuzzleView.OnActivate();
			this.m_hLorelei.RequestInstantIdle();
			this.m_hPendingPuzzleView = null;
		}
		if (this.m_hActivePuzzleView == null && instance.IsCutsceneStartPending())
		{
			instance.OnUpdate(fSmoothDeltaTime, false);
		}
		this.m_fPlayTime += fDeltaTime;
		bool flag4 = flag3 || this.m_bGameOverRequested || this.m_hActivePuzzleView != null || instance.IsForegroundCutsceneInProgress();
		this.m_bIsInPassiveLoop = flag4;
		SGGameEffectHandler instance2 = SGGameEffectHandler.Instance;
		if (flag4)
		{
			this.UpdateCarRadio(fDeltaTime);
			this.UpdateElevator(fDeltaTime);
			this.UpdateNPCs(fDeltaTime, true);
			this.m_vLastCameraFollowPos = this.m_hCameraFollow.position;
			this.m_qLastCameraFollowRot = this.m_hCameraFollow.rotation;
			this.m_hLevelCamera.SetPosition(this.m_vLastCameraFollowPos);
			this.m_hLevelCamera.SetRotation(this.m_qLastCameraFollowRot);
			if (this.m_hActivePuzzleView != null)
			{
				this.UpdateActiveObjects(fDeltaTime);
			}
			Poser.UpdateForcedOverrides();
			int i = 0;
			int count = this.m_hVisibleRoomParents.Count;
			while (i < count)
			{
				this.m_hVisibleRoomParents[i].UpdatePosers(fDeltaTime, true);
				i++;
			}
			this.m_hLorelei.UpdateFirstPerson(fDeltaTime, true);
			if (MazeManLogic.IsInitiated)
			{
				MazeManLogic.Instance.OnPassiveUpdate(fDeltaTime, fSmoothDeltaTime);
			}
			if (WordInputLogic.IsInitiated)
			{
				WordInputLogic.Instance.OnPassiveUpdate(fDeltaTime, fSmoothDeltaTime);
			}
			if (ConsoleLogic.IsInitiated)
			{
				ConsoleLogic.Instance.OnPassiveUpdate(fDeltaTime);
			}
			if (OCU3EndingLogic.IsInitiated)
			{
				OCU3EndingLogic.Instance.OnPassiveUpdate(fDeltaTime);
			}
			this.UpdateObservers(fDeltaTime, fSmoothDeltaTime, true);
			this.UpdateTransitions(fDeltaTime, false);
			this.UpdateGameView(fDeltaTime);
			this.UpdateMiniView(fDeltaTime);
			this.CheckResolutionChange();
			this.m_hLorelei.UpdateAudio(fDeltaTime, flag3);
			this.m_hLorelei.ApplyRenderSpecific(fDeltaTime, true);
			instance.ApplyRenderParams();
			this.m_hLevelUI.OnUpdate(fDeltaTime, true);
			SGGameEffectHandler.EffectLayerMask effectLayerMask = ((ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress()) ? SGGameEffectHandler.EffectLayerMask.Contemplate : SGGameEffectHandler.EffectLayerMask.Default);
			instance2.SetActiveEffectLayers(effectLayerMask);
			instance2.OnUpdate(fDeltaTime);
			if (!ContemplateLogic.IsInitiated || !ContemplateLogic.Instance.IsContemplateInProgress())
			{
				this.UpdateRoomAudio(fDeltaTime);
			}
			this.UpdateVisibleRoomParentsList();
			this.UpdateAnimatorCullingState();
			this.VisibleRoomPassiveUpdate(fDeltaTime);
			this.ApplyRenderParams();
			if (this.m_bGameOverRequested)
			{
				this.EnforceGameOver();
			}
			this.m_bIsInPassiveLoop = false;
			return;
		}
		instance2.SetActiveEffectLayers(SGGameEffectHandler.EffectLayerMask.Default);
		this.m_fGameTime += fDeltaTime;
		this.UpdateElevator(fDeltaTime);
		bool flag5;
		bool flag6;
		if (!this.IsElevatorInMotion(out flag5, out flag6) || !flag5)
		{
			this.m_hLorelei.UpdateMovement(fDeltaTime, fSmoothDeltaTime);
		}
		this.UpdateNPCs(fDeltaTime, false);
		this.UpdateActiveObjects(fDeltaTime);
		Poser.UpdateForcedOverrides();
		int j = 0;
		int count2 = this.m_hVisibleRoomParents.Count;
		while (j < count2)
		{
			this.m_hVisibleRoomParents[j].UpdatePosers(fDeltaTime, false);
			j++;
		}
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		if (currentRoom != null)
		{
			currentRoom.UpdateRoomPuzzles(fDeltaTime);
			currentRoom.OnLoreleiInRoomUpdate(fDeltaTime);
		}
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic.Instance.OnUpdate(fDeltaTime, fSmoothDeltaTime);
		}
		if (QuizInputLogic.IsInitiated)
		{
			QuizInputLogic.Instance.OnUpdate(fDeltaTime);
		}
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.OnUpdate(fDeltaTime);
		}
		if (OCU3EndingLogic.IsInitiated)
		{
			OCU3EndingLogic.Instance.OnUpdate(fDeltaTime);
		}
		this.UpdateLaserDetectors(fDeltaTime);
		this.m_hLorelei.UpdateFirstPerson(fDeltaTime, false);
		this.m_hLorelei.UpdateLookAround(fDeltaTime);
		this.UpdateObservers(fDeltaTime, fSmoothDeltaTime, false);
		this.UpdateTransitions(fDeltaTime, false);
		this.UpdateGameView(fDeltaTime);
		this.UpdateMiniView(fDeltaTime);
		this.CheckResolutionChange();
		this.m_hLorelei.UpdatePostMap(fDeltaTime, fSmoothDeltaTime);
		instance.ApplyRenderParams();
		this.m_hLevelUI.OnUpdate(fDeltaTime, false);
		SGGameEffectHandler.Instance.OnUpdate(fDeltaTime);
		this.UpdateRoomAudio(fDeltaTime);
		UIElementsRenderer uielementsRenderer = this.m_hLevelCamera.GetUIElementsRenderer();
		if (uielementsRenderer != null)
		{
			uielementsRenderer.enabled = !InteractHandler.Instance.IsInteractInProgress();
		}
		if (SGFW.GameInput.GetButtonDown("Quit"))
		{
			Application.Quit();
		}
		this.UpdateVisibleRoomParentsList();
		this.UpdateAnimatorCullingState();
		this.VisibleRoomUpdate(fDeltaTime);
		this.ApplyRenderParams();
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x00026A5C File Offset: 0x00024C5C
	public void ApplyPosersVisualModeFromRenderSettings(List<RoomParent> hRoomParents, FogSettings hRenderSettings, GlobalShaderParams.ShaderParamsOverride hShaderParamsOverride)
	{
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[0] = hRenderSettings.poserRenzoVisualMode;
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[1] = hRenderSettings.poserRenateVisualMode;
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[2] = hRenderSettings.poserLorenzoVisualMode;
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[3] = hRenderSettings.poserLoreleiVisualMode;
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[4] = hRenderSettings.poserRudiVisualMode;
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[5] = hRenderSettings.poserLoreleiOldVisualMode;
		FuzzyLogic.l_hCharacterVisualModeByCharacterID[6] = hRenderSettings.poserOwlGirlVisualMode;
		if (hShaderParamsOverride != null)
		{
			if (hShaderParamsOverride.poserRenzoVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[0] = hShaderParamsOverride.poserRenzoVisualMode;
			}
			if (hShaderParamsOverride.poserRenateVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[1] = hShaderParamsOverride.poserRenateVisualMode;
			}
			if (hShaderParamsOverride.poserLorenzoVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[2] = hShaderParamsOverride.poserLorenzoVisualMode;
			}
			if (hShaderParamsOverride.poserLoreleiVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[3] = hShaderParamsOverride.poserLoreleiVisualMode;
			}
			if (hShaderParamsOverride.poserRudiVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[4] = hShaderParamsOverride.poserRudiVisualMode;
			}
			if (hShaderParamsOverride.poserLoreleiOldVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[5] = hShaderParamsOverride.poserLoreleiOldVisualMode;
			}
			if (hShaderParamsOverride.poserOwlGirlVisualMode != CharacterVisualMode.Mode.DoNotOverride)
			{
				FuzzyLogic.l_hCharacterVisualModeByCharacterID[6] = hShaderParamsOverride.poserOwlGirlVisualMode;
			}
		}
		Poser.UpdateForcedOverrides();
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.Renzo, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.Renate, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.Lorenzo, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.Lorelei, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.Rudi, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.LoreleiOld, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		FuzzyLogic.ApplyExternalVisualModes(Poser.ID.OwlGirl, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		int value = hRenderSettings.cullingMask.value;
		foreach (RoomParent roomParent in hRoomParents)
		{
			this.ApplyPosersVisualMode(roomParent.GetPosersInRoom(), value, FuzzyLogic.l_hCharacterVisualModeByCharacterID);
		}
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x00026C10 File Offset: 0x00024E10
	private static void ApplyExternalVisualModes(Poser.ID nPoserID, CharacterVisualMode.Mode[] hVisualModes)
	{
		CharacterVisualMode.Mode forcedOverrideForPoser = Poser.GetForcedOverrideForPoser(nPoserID);
		if (forcedOverrideForPoser != CharacterVisualMode.Mode.DoNotOverride)
		{
			hVisualModes[(int)nPoserID] = forcedOverrideForPoser;
		}
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x00026C2C File Offset: 0x00024E2C
	private void ApplyPosersVisualMode(List<Poser> hPosers, int nCullingMask, CharacterVisualMode.Mode[] hCharacterVisualModeByCharacterID)
	{
		int i = 0;
		int count = hPosers.Count;
		while (i < count)
		{
			Poser poser = hPosers[i];
			if ((poser.m_nCullingMask & nCullingMask) != 0)
			{
				poser.RequestVisualMode(hCharacterVisualModeByCharacterID[(int)poser.poserID]);
			}
			i++;
		}
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x00026C6C File Offset: 0x00024E6C
	private void UpdateMiniView(float fDeltaTime)
	{
		if (this.m_hMiniView == null)
		{
			return;
		}
		Transform transform = this.m_hMiniView.m_hCamera.transform;
		this.m_hLorelei.UpdateMiniViewSpecific(fDeltaTime, this.m_hMiniView);
		Vector3 vector;
		Quaternion quaternion;
		if (!this.m_hMiniView.GetTransformFromOverride(out vector, out quaternion))
		{
			vector = this.m_hLorelei.GetLaserEyesRayOrigin().position;
			quaternion = this.m_hLorelei.GetCurrentMiniViewLookRotation();
		}
		Observer observer;
		if (this.m_hMiniView.GetObserverOverride(out observer))
		{
			CameraGripMode cameraGripMode;
			float num;
			float num2;
			observer.GetCameraParams(out cameraGripMode, out num, out num2);
			this.m_fMiniViewGripTimer += fDeltaTime * num2;
			Vector3 vector2;
			Quaternion quaternion2;
			FuzzyLogic.GetAdditiveCameraGripModeValues(cameraGripMode, this.m_fMiniViewGripTimer, num, quaternion, out vector2, out quaternion2);
			vector += vector2;
			quaternion *= quaternion2;
		}
		transform.localPosition = vector;
		transform.localRotation = quaternion;
		GlobalShaderParams.ShaderParamsOverride shaderParamsOverride = null;
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		if (currentRoom != null)
		{
			shaderParamsOverride = currentRoom.GetGlobalShaderParamsOverride(true);
		}
		this.m_hMiniView.UpdateState(fDeltaTime, this.m_bFirstPersonMiniViewEnabled, shaderParamsOverride);
		this.UpdateMiniViewSize();
		this.m_hMiniView.GetCameraShakes().Update(this.GetUpdateCameraShakeLayerMask(), fDeltaTime);
		this.m_hMiniView.ApplyCameraShake(this.GetApplyCameraShakeLayerMask());
		this.m_hMiniView.ApplyEffects(this.m_hLorelei.IsInAimMode(), this.m_hLorelei.GetCurrentMiniViewLookRotationSpeed());
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x00026DB8 File Offset: 0x00024FB8
	private CameraShakePreset.LayerMask GetUpdateCameraShakeLayerMask()
	{
		CameraShakePreset.LayerMask layerMask = CameraShakePreset.LayerMask.All;
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
		{
			layerMask &= (CameraShakePreset.LayerMask)(-2);
		}
		return layerMask;
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00026DE0 File Offset: 0x00024FE0
	private CameraShakePreset.LayerMask GetApplyCameraShakeLayerMask()
	{
		CameraShakePreset.LayerMask layerMask = CameraShakePreset.LayerMask.All;
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
		{
			layerMask &= (CameraShakePreset.LayerMask)(-2);
		}
		return layerMask;
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x00026E08 File Offset: 0x00025008
	private void UpdateMiniViewSize()
	{
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		RoomParent currentRoom = this.m_hLorelei.GetCurrentRoom();
		GameplaySettings.MiniViewResolution miniViewResolution = GameplaySettings.MiniViewResolution.Low;
		bool flag = this.m_hMiniView.IsMainCameraMiniViewScreenActive();
		FogSettings fogSettings;
		if (this.m_hMiniView.TryGetCurrentRenderSetting(out fogSettings) && fogSettings.overrideMiniViewResolution)
		{
			miniViewResolution = fogSettings.miniViewResolution;
		}
		FogSettings fogSettings2;
		if (this.m_hLevelCamera.TryGetCurrentRenderSettings(out fogSettings2) && fogSettings2.overrideMiniViewResolution)
		{
			miniViewResolution = fogSettings2.miniViewResolution;
		}
		if (currentRoom != null)
		{
			GlobalShaderParams.ShaderParamsOverride shaderParamsOverride;
			if (currentRoom.TryGetGlobalShaderParamsOverride(true, out shaderParamsOverride) && shaderParamsOverride.overrideMiniViewResolution)
			{
				miniViewResolution = shaderParamsOverride.miniViewResolution;
			}
			GlobalShaderParams.ShaderParamsOverride shaderParamsOverride2;
			if (currentRoom.TryGetGlobalShaderParamsOverride(false, out shaderParamsOverride2) && shaderParamsOverride2.overrideMiniViewResolution)
			{
				miniViewResolution = shaderParamsOverride2.miniViewResolution;
			}
		}
		if (this.m_hActivePuzzleView != null && this.m_hActivePuzzleView.overrideMiniViewResolution)
		{
			miniViewResolution = this.m_hActivePuzzleView.miniViewResolution;
		}
		if (miniViewResolution == GameplaySettings.MiniViewResolution.MatchAdventureGame)
		{
			deviceSpecific.SetCustomMiniViewSize(200, 100, miniViewResolution);
			return;
		}
		deviceSpecific.SetMiniViewSize(gameplaySettings.GetMiniViewSize(miniViewResolution), miniViewResolution);
		FogSettings currentRenderSettings = this.m_hLevelCamera.GetGlobalShaderParams().GetCurrentRenderSettings();
		if (flag)
		{
			deviceSpecific.SetCustomMiniViewAspect((float)currentRenderSettings.customGameViewMeshWidth / (float)currentRenderSettings.customGameViewMeshHeight);
			return;
		}
		FogSettings.MiniViewAspectMode miniViewAspectMode = currentRenderSettings.miniViewAspectMode;
		if (miniViewAspectMode == FogSettings.MiniViewAspectMode.Default1x1)
		{
			deviceSpecific.SetCustomMiniViewAspect(0f);
			return;
		}
		if (miniViewAspectMode != FogSettings.MiniViewAspectMode.MatchGameView)
		{
			return;
		}
		deviceSpecific.SetCustomMiniViewAspect((float)currentRenderSettings.customGameViewMeshWidth / (float)currentRenderSettings.customGameViewMeshHeight);
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00026F70 File Offset: 0x00025170
	public static void GetAdditiveCameraGripModeValues(CameraGripMode nMode, float fTime, float fScaling, Quaternion qCameraWorldRotation, out Vector3 vAdditiveCameraPosition, out Quaternion qAdditiveCameraRotation)
	{
		GameplaySettings gameplaySettings = null;
		if (Application.isPlaying)
		{
			gameplaySettings = LevelConfig.Active.gameplaySettings;
		}
		vAdditiveCameraPosition = Vector3.zero;
		qAdditiveCameraRotation = Quaternion.identity;
		if (nMode == CameraGripMode.JensenSubtleHandheldTest)
		{
			vAdditiveCameraPosition.x = Mathf.Sin(fTime) * 0.00925f;
			vAdditiveCameraPosition.y = Mathf.Sin(1.35f + fTime * 1.1f) * 0.00975f;
			vAdditiveCameraPosition.z = Mathf.Sin(fTime * 1.35f) * 0.00725f;
			vAdditiveCameraPosition *= fScaling;
			vAdditiveCameraPosition = qCameraWorldRotation * vAdditiveCameraPosition;
			qAdditiveCameraRotation = Quaternion.Euler(vAdditiveCameraPosition * 5f);
			return;
		}
		if (nMode != CameraGripMode.Handheld)
		{
			return;
		}
		gameplaySettings.handheldParams.Sample(fTime, fScaling, out vAdditiveCameraPosition, out qAdditiveCameraRotation);
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00027054 File Offset: 0x00025254
	private void AddCameraModifiers(ref RoomCameraModifierData modifier)
	{
		TransitionSettings.Snapshot l_hSharedTempSnapshot = TransitionSettings.l_hSharedTempSnapshot;
		this.m_hGameViewTransitions.GetSnapshot(TransitionSettings.SnapshotFilter.AdditiveCamera, ref l_hSharedTempSnapshot);
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		Vector3 vector4;
		float num;
		float num2;
		l_hSharedTempSnapshot.GetCameraModifiers(out vector, out vector2, out vector3, out vector4, out num, out num2);
		modifier.additiveLookAtLorelei += vector;
		modifier.additiveFollowLorelei += vector2;
		modifier.additiveCameraPosition += vector3;
		modifier.additiveCameraRotation += vector4;
		modifier.additiveFov += num;
		modifier.additiveOrthoSize += num2;
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic.Instance.AddCameraModifiers(ref modifier);
		}
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x00027110 File Offset: 0x00025310
	public static bool IsSolidGround(Collider hGroundCollider)
	{
		bool flag = true;
		if (hGroundCollider.gameObject.CompareTag("Fall"))
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x00027134 File Offset: 0x00025334
	public static SGAudioSettings.StepSoundProfile GetStepSoundProfile(RoomParent hActiveRoom, Vector3 vPosition)
	{
		if (hActiveRoom != null)
		{
			return hActiveRoom.GetStepSoundProfile(vPosition);
		}
		return SGAudioSettings.StepSoundProfile.INDOORS;
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x00027148 File Offset: 0x00025348
	public void Camera_OnPreCull(Camera hCamera)
	{
		GeometryUtility.CalculateFrustumPlanes(hCamera, this.m_hCullingPlaneCache);
		if (!this.m_bInPreCullJobBlock)
		{
			this.StartPreCullJobs(hCamera);
		}
		int i = 0;
		int count = this.m_hRoomParentsInScene.Count;
		while (i < count)
		{
			RoomParent roomParent = this.m_hRoomParentsInScene[i];
			if (roomParent.GetLastRoomCullingVisibility() != RoomParent.RoomCullingVisibility.Invisible && roomParent.gameObject.activeInHierarchy && roomParent.CullRoomBounds(this.m_hCullingPlaneCache))
			{
				roomParent.Camera_OnPreCull(hCamera);
			}
			i++;
		}
		Vector3 position = hCamera.transform.position;
		Vector3 vector = -hCamera.transform.forward;
		int cullingMask = hCamera.cullingMask;
		int j = 0;
		int count2 = this.m_hCameraFacingNoRoomParent.Count;
		while (j < count2)
		{
			CameraFacing cameraFacing = this.m_hCameraFacingNoRoomParent[j];
			if ((cullingMask & cameraFacing.m_nGameObjectLayerMask) != 0)
			{
				cameraFacing.Apply(position, vector);
			}
			j++;
		}
		CutsceneHandler.Instance.OnPreCull(hCamera, this.m_hMiniView != null && this.m_hMiniView.m_hCamera == hCamera);
		this.WaitForPreCullJobs();
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x0002725C File Offset: 0x0002545C
	public void StartPreCullJobs(Camera hCamera)
	{
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		if (instance != null && instance.useCameraFacingJobs)
		{
			GeometryUtility.CalculateFrustumPlanes(hCamera, this.m_hCullingPlaneCache);
			if (this.m_hRoomParentsWithPreCullJobs.Count == 0)
			{
				int i = 0;
				int count = this.m_hRoomParentsInScene.Count;
				while (i < count)
				{
					RoomParent roomParent = this.m_hRoomParentsInScene[i];
					if (roomParent.GetLastRoomCullingVisibility() != RoomParent.RoomCullingVisibility.Invisible && roomParent.gameObject.activeInHierarchy && roomParent.CullRoomBounds(this.m_hCullingPlaneCache) && roomParent.StartPreCullJobs(hCamera))
					{
						this.m_hRoomParentsWithPreCullJobs.Add(roomParent);
					}
					i++;
				}
			}
			this.m_bInPreCullJobBlock = true;
		}
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x00027304 File Offset: 0x00025504
	public void WaitForPreCullJobs()
	{
		if (this.m_bInPreCullJobBlock)
		{
			if (this.m_hRoomParentsWithPreCullJobs.Count != 0)
			{
				foreach (RoomParent roomParent in this.m_hRoomParentsWithPreCullJobs)
				{
					roomParent.WaitForPreCullJobs();
				}
				this.m_hRoomParentsWithPreCullJobs.Clear();
			}
			this.m_bInPreCullJobBlock = false;
		}
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x0002737C File Offset: 0x0002557C
	public void SetupCameraBasedEffects(Camera hCamera)
	{
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x0002737E File Offset: 0x0002557E
	public void ClearCameraBasedEffects(Camera hCamera)
	{
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x00027380 File Offset: 0x00025580
	public void TriggerCameraShake(CameraShakePreset.Layer nLayer, CameraShakePreset.CameraShake cameraShake, float fTime = 0f)
	{
		this.TriggerCameraShake(nLayer, cameraShake.target, cameraShake.preset, fTime);
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x00027398 File Offset: 0x00025598
	public void TriggerCameraShake(CameraShakePreset.Layer nLayer, CameraShakePreset.Target nTarget, CameraShakePreset hCameraShake, float fTime = 0f)
	{
		if (hCameraShake != null)
		{
			if ((nTarget & CameraShakePreset.Target.MainCamera) != CameraShakePreset.Target.None && this.m_hLevelCamera != null)
			{
				this.m_hLevelCamera.GetCameraShakes().PushCameraShake(nLayer, hCameraShake, fTime);
			}
			if ((nTarget & CameraShakePreset.Target.MiniView) != CameraShakePreset.Target.None && this.m_hMiniView != null)
			{
				this.m_hMiniView.GetCameraShakes().PushCameraShake(nLayer, hCameraShake, fTime);
			}
			if (hCameraShake.rumble != null)
			{
				SGFW.GameRumble.PushRumblePreset(hCameraShake.rumble, SGGameRumble.RumbleLayerMask.Game, 0f, fTime);
			}
		}
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x00027417 File Offset: 0x00025617
	public void ClearCameraShakeLayers(CameraShakePreset.LayerMask nLayers)
	{
		if (this.m_hLevelCamera != null)
		{
			this.m_hLevelCamera.GetCameraShakes().ClearLayerMask(nLayers);
		}
		if (this.m_hMiniView != null)
		{
			this.m_hMiniView.GetCameraShakes().ClearLayerMask(nLayers);
		}
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x0002744C File Offset: 0x0002564C
	public void RandomizeGameSession()
	{
		int sessionMagicSeed = FuzzyGameState.LoreleiState.GetSessionMagicSeed();
		global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
		global::UnityEngine.Random.InitState(sessionMagicSeed);
		for (int i = 0; i < this.m_hHierarchyScramblersInScene.Count; i++)
		{
			HierarchyScrambler hierarchyScrambler = this.m_hHierarchyScramblersInScene[i];
			int num = sessionMagicSeed;
			RoomParent componentInParent = hierarchyScrambler.GetComponentInParent<RoomParent>();
			if (componentInParent != null)
			{
				num ^= componentInParent.GetRoomPositionSeed();
			}
			hierarchyScrambler.RandomizeSolution(num);
		}
		for (int j = 0; j < this.m_hRoomParentsInScene.Count; j++)
		{
			RoomParent roomParent = this.m_hRoomParentsInScene[j];
			int num2 = sessionMagicSeed ^ roomParent.GetRoomPositionSeed();
			List<PuzzleView> puzzleViewsInRoom = roomParent.GetPuzzleViewsInRoom();
			for (int k = 0; k < puzzleViewsInRoom.Count; k++)
			{
				puzzleViewsInRoom[k].RandomizeSolution(num2);
			}
		}
		this.RandomizePosterPuzzles(sessionMagicSeed);
		this.RandomizeBoltLocksInScene(sessionMagicSeed);
		this.RandomizeSafeBoxesInScene(sessionMagicSeed);
		if (this.m_hCrystalBallLogic != null)
		{
			global::UnityEngine.Random.InitState(sessionMagicSeed);
			this.m_hCrystalBallLogic.RandomizeSolution();
		}
		if (ConsoleLogic.IsInitiated)
		{
			global::UnityEngine.Random.InitState(sessionMagicSeed);
			ConsoleLogic.Instance.RandomizeSolution();
		}
		if (WordInputLogic.IsInitiated)
		{
			global::UnityEngine.Random.InitState(sessionMagicSeed);
			WordInputLogic.Instance.RandomizeSolution();
		}
		if (QuizInputLogic.IsInitiated)
		{
			global::UnityEngine.Random.InitState(sessionMagicSeed);
			QuizInputLogic.Instance.RandomizeSolution();
		}
		if (CatacombMazeLogic.IsInitiated)
		{
			global::UnityEngine.Random.InitState(sessionMagicSeed);
			CatacombMazeLogic.Instance.RandomizeSolution();
		}
		if (AdventureGameLogic.Instance != null)
		{
			using (List<AdventureGameScenario>.Enumerator enumerator = AdventureGameLogic.Instance.scenariosList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AdventureGameGasStationLogic adventureGameGasStationLogic;
					if (enumerator.Current.TryGetComponent<AdventureGameGasStationLogic>(out adventureGameGasStationLogic))
					{
						global::UnityEngine.Random.InitState(sessionMagicSeed);
						adventureGameGasStationLogic.OnSessionStart(this.m_hPhoneBoothLogic);
					}
				}
			}
		}
		if (this.m_hPhoneBookInteractGenerator != null)
		{
			this.m_hPhoneBookInteractGenerator.UpdateContent();
		}
		global::UnityEngine.Random.state = state;
		if (this.OnRandomizeCompleteCallback != null)
		{
			this.OnRandomizeCompleteCallback();
		}
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x00027644 File Offset: 0x00025844
	public void OnGameSessionStart(bool bRandomize)
	{
		if (bRandomize)
		{
			this.RandomizeGameSession();
		}
		SGFW.GameRumble.SetRumbleLayerMask(SGGameRumble.RumbleLayerMask.Game);
		GC.Collect();
	}

	// Token: 0x040006C2 RID: 1730
	public const string UICategoryLaser = "LaserUI_";

	// Token: 0x040006C3 RID: 1731
	public const string UICategoryMainMenu = "MainMenu_";

	// Token: 0x040006C4 RID: 1732
	public const string UICategoryIngameMenu = "IngameMenu_";

	// Token: 0x040006C5 RID: 1733
	public const string UICategoryAudioCaption = "AudioCaption_";

	// Token: 0x040006C6 RID: 1734
	public const string UICategoryInteractAudioCaption = "InteractAudioCaption_";

	// Token: 0x040006C7 RID: 1735
	private FuzzyLogic.CameraOverrideType m_nLastCameraOverride;

	// Token: 0x040006C8 RID: 1736
	private LaserAim.MODE m_nLastLaserAimMode = LaserAim.MODE.NONE;

	// Token: 0x040006C9 RID: 1737
	private bool m_bSnapProjectionMatrix;

	// Token: 0x040006CA RID: 1738
	private float m_fGameTime;

	// Token: 0x040006CB RID: 1739
	private float m_fPlayTime;

	// Token: 0x040006CC RID: 1740
	private string m_sCachedPlayTimeString = "00:00";

	// Token: 0x040006CD RID: 1741
	private Lorelei m_hLorelei;

	// Token: 0x040006CE RID: 1742
	private Rudi m_hRudi;

	// Token: 0x040006CF RID: 1743
	private List<NPC> m_hLevelNPCs = new List<NPC>();

	// Token: 0x040006D0 RID: 1744
	private List<CameraFacing> m_hCameraFacingNoRoomParent = new List<CameraFacing>();

	// Token: 0x040006D1 RID: 1745
	private PuzzleView m_hActivePuzzleView;

	// Token: 0x040006D2 RID: 1746
	private PuzzleView m_hPendingPuzzleView;

	// Token: 0x040006D3 RID: 1747
	private bool m_bGameOverRequested;

	// Token: 0x040006D4 RID: 1748
	private FuzzyLogic.GAMEOVERSCENARIO m_nGameOverReason;

	// Token: 0x040006D5 RID: 1749
	private MiniView m_hMiniView;

	// Token: 0x040006D6 RID: 1750
	private SGGameView m_hGameView;

	// Token: 0x040006D7 RID: 1751
	private bool m_bFirstPersonMiniViewEnabled;

	// Token: 0x040006D8 RID: 1752
	private SGGameCamera m_hLevelCamera = new SGGameCamera();

	// Token: 0x040006D9 RID: 1753
	private Camera m_hCamera;

	// Token: 0x040006DA RID: 1754
	private float m_fCameraBaseFOV = 60f;

	// Token: 0x040006DB RID: 1755
	private float m_fCameraDefaultFOV = 60f;

	// Token: 0x040006DC RID: 1756
	private Vector2 m_vCameraCurrentRevolve = Vector2.zero;

	// Token: 0x040006DD RID: 1757
	private Vector3 m_vCameraInitialPos = Vector3.zero;

	// Token: 0x040006DE RID: 1758
	private Quaternion m_qCameraInitialRot = Quaternion.identity;

	// Token: 0x040006DF RID: 1759
	private FuzzyTransitionCollection m_hGameViewTransitions;

	// Token: 0x040006E0 RID: 1760
	private RoomParent m_hCurrentAmbientLoopRoom;

	// Token: 0x040006E1 RID: 1761
	private Transform m_hCameraFollow;

	// Token: 0x040006E2 RID: 1762
	private Observer m_hCameraObserver;

	// Token: 0x040006E3 RID: 1763
	private Vector3 m_vLastCameraFollowPos = Vector3.zero;

	// Token: 0x040006E4 RID: 1764
	private Quaternion m_qLastCameraFollowRot = Quaternion.identity;

	// Token: 0x040006E5 RID: 1765
	private RoomCameraModifier.GameViewModifiers m_hMainCameraGameViewModifiers;

	// Token: 0x040006E6 RID: 1766
	private List<RoomParent> m_hRoomParentsInScene = new List<RoomParent>();

	// Token: 0x040006E7 RID: 1767
	private List<RoomParent> m_hVisibleRoomParents = new List<RoomParent>();

	// Token: 0x040006E8 RID: 1768
	private List<SpaceParent> m_hSpaceParentsInScene = new List<SpaceParent>();

	// Token: 0x040006E9 RID: 1769
	private List<Material> m_hInstanciatedMaterials = new List<Material>();

	// Token: 0x040006EA RID: 1770
	private List<InteractFlagResponder> m_hFlagResponders = new List<InteractFlagResponder>();

	// Token: 0x040006EB RID: 1771
	private List<InventoryItemResponder> m_hInventoryItemResponders = new List<InventoryItemResponder>();

	// Token: 0x040006EC RID: 1772
	private float m_fLaserDetectorSignal;

	// Token: 0x040006ED RID: 1773
	private LaserDetector m_hStrongestLaserDetector;

	// Token: 0x040006EE RID: 1774
	private float m_fLaserDetectorDistanceCurveTime;

	// Token: 0x040006EF RID: 1775
	private List<MiniGame> m_hMiniGamesInScene = new List<MiniGame>();

	// Token: 0x040006F0 RID: 1776
	private CarRadioLogic m_hCarRadioLogic;

	// Token: 0x040006F1 RID: 1777
	private ElevatorLogic m_hElevatorLogic;

	// Token: 0x040006F2 RID: 1778
	private ZodiacLockLogic m_hZodiacLockLogic;

	// Token: 0x040006F3 RID: 1779
	private CrystalBallLogic m_hCrystalBallLogic;

	// Token: 0x040006F4 RID: 1780
	private OwlGirlStoryLogic m_hOwlGirlStoryLogic;

	// Token: 0x040006F5 RID: 1781
	private MapTubeLogic m_hFirstMapTubeLogic;

	// Token: 0x040006F6 RID: 1782
	private PBoxClockLogic m_hGrandFatherClockLogic;

	// Token: 0x040006F7 RID: 1783
	private JournalPuzzleLogic m_hJournalPuzzleLogic;

	// Token: 0x040006F8 RID: 1784
	private SuperComputerLogic m_hSuperComputerLogic;

	// Token: 0x040006F9 RID: 1785
	private ConsoleControllerLogic m_hNumbersConsoleControllerLogic;

	// Token: 0x040006FA RID: 1786
	private PhoneBoothLogic m_hPhoneBoothLogic;

	// Token: 0x040006FB RID: 1787
	private InteractGeneratorPhoneBook m_hPhoneBookInteractGenerator;

	// Token: 0x040006FC RID: 1788
	private int m_nBoltLockWithPageNumber = -1;

	// Token: 0x040006FD RID: 1789
	private List<int> m_hBoltLockDoorScrambleLookup = new List<int>(20);

	// Token: 0x040006FE RID: 1790
	private List<FuzzyLogic.BoltLockDoor> m_hBoltLockDoorsInScene = new List<FuzzyLogic.BoltLockDoor>(20);

	// Token: 0x040006FF RID: 1791
	private List<PosterPuzzle> m_hPosterPuzzlesInScene = new List<PosterPuzzle>(5);

	// Token: 0x04000700 RID: 1792
	private PBoxSafeBoxSizeLogic m_hSafeBoxSizeLogic;

	// Token: 0x04000701 RID: 1793
	private PBoxSafeBoxMorseLogic m_hSafeBoxMorseLogic;

	// Token: 0x04000702 RID: 1794
	private PBoxSafeBoxAdditive m_hSafeBoxAdditiveLogic;

	// Token: 0x04000703 RID: 1795
	private PBoxSafeBoxDrawDigitLogic m_hSafeBoxDrawDigitLogic;

	// Token: 0x04000704 RID: 1796
	private List<FuzzyLogic.SafeBoxSolution> m_hSafeBoxInitialSolutions = new List<FuzzyLogic.SafeBoxSolution>(4);

	// Token: 0x04000705 RID: 1797
	private List<SequencePuzzleLogic> m_hSequencePuzzlesInScene = new List<SequencePuzzleLogic>();

	// Token: 0x04000706 RID: 1798
	private List<HierarchyScrambler> m_hHierarchyScramblersInScene = new List<HierarchyScrambler>();

	// Token: 0x04000707 RID: 1799
	private bool m_bReactsRequested;

	// Token: 0x04000708 RID: 1800
	private ReactHandler m_hReactHandler = new ReactHandler();

	// Token: 0x04000709 RID: 1801
	private List<Observer> m_hObservers;

	// Token: 0x0400070A RID: 1802
	private List<Observer> m_hObserversWithoutRoomParent = new List<Observer>();

	// Token: 0x0400070B RID: 1803
	private RoomObjectCollection m_hRoomObjectsWithoutRoom = new RoomObjectCollection();

	// Token: 0x0400070C RID: 1804
	private bool m_bSnapObservers;

	// Token: 0x0400070D RID: 1805
	private float m_fCameraGripTimer;

	// Token: 0x0400070E RID: 1806
	private float m_fMiniViewGripTimer;

	// Token: 0x0400070F RID: 1807
	private List<IActiveObject> m_hActiveObjects = new List<IActiveObject>(64);

	// Token: 0x04000710 RID: 1808
	private List<Transform> m_hActiveObjectTransforms = new List<Transform>(64);

	// Token: 0x04000711 RID: 1809
	private FuzzyLogicUI m_hLevelUI;

	// Token: 0x04000712 RID: 1810
	private Dictionary<RoomParent, List<RoomCulling>> m_hRoomCullingLookup = new Dictionary<RoomParent, List<RoomCulling>>();

	// Token: 0x04000713 RID: 1811
	public Transform m_hManagedAnimatorsParent;

	// Token: 0x04000714 RID: 1812
	private bool m_bFreezeFrame;

	// Token: 0x04000715 RID: 1813
	private bool m_bDisableUpdateWhenOffscreenValue;

	// Token: 0x04000716 RID: 1814
	private HashSet<RoomParent> m_hAlwaysAnimateRoomParents = new HashSet<RoomParent>();

	// Token: 0x04000717 RID: 1815
	private HashSet<RoomParent> m_hAlwaysAnimateRoomParentsCache = new HashSet<RoomParent>();

	// Token: 0x04000718 RID: 1816
	private bool m_bManageAnimatorStateByRoomVisibility;

	// Token: 0x04000719 RID: 1817
	private UIElement_MenuSystem m_hIngameMenu;

	// Token: 0x0400071A RID: 1818
	private SGGameUI.Category m_hIngameMenuCategory;

	// Token: 0x0400071B RID: 1819
	private int m_nTickMenuTransitionFrameDelay = -1;

	// Token: 0x0400071C RID: 1820
	private UIElement_MenuSystem m_hMainMenu;

	// Token: 0x0400071D RID: 1821
	private SGGameUI.Category m_hMainMenuCategory;

	// Token: 0x0400071E RID: 1822
	private bool m_bIsInPassiveLoop;

	// Token: 0x0400071F RID: 1823
	public FuzzyLogic.InitCompleteCallback OnInitCompleteCallback;

	// Token: 0x04000720 RID: 1824
	public FuzzyLogic.RandomizeCompleteCallback OnRandomizeCompleteCallback;

	// Token: 0x04000721 RID: 1825
	public FuzzyLogic.ApplyRenderParamsCallback OnApplyRenderParamsCallback;

	// Token: 0x04000722 RID: 1826
	public FuzzyLogic.InteractFlagsChangedCallback OnInteractFlagsChangedCallback;

	// Token: 0x04000723 RID: 1827
	private static Plane[] l_hFrustumCache = new Plane[6];

	// Token: 0x04000724 RID: 1828
	private bool m_bCutsceneSnapProjectionPending;

	// Token: 0x04000725 RID: 1829
	[NonSerialized]
	private static CharacterVisualMode.Mode[] l_hCharacterVisualModeByCharacterID = new CharacterVisualMode.Mode[7];

	// Token: 0x04000726 RID: 1830
	private Plane[] m_hCullingPlaneCache = new Plane[6];

	// Token: 0x04000727 RID: 1831
	private bool m_bInPreCullJobBlock;

	// Token: 0x04000728 RID: 1832
	private List<RoomParent> m_hRoomParentsWithPreCullJobs = new List<RoomParent>();

	// Token: 0x02000270 RID: 624
	public enum GAMEOVERSCENARIO
	{
		// Token: 0x040021FF RID: 8703
		UNKNOWN,
		// Token: 0x04002200 RID: 8704
		GAMEPLAY,
		// Token: 0x04002201 RID: 8705
		THEEND,
		// Token: 0x04002202 RID: 8706
		LOAD_EMPTY,
		// Token: 0x04002203 RID: 8707
		DEBUG_SAVERESET,
		// Token: 0x04002204 RID: 8708
		NEW_GAME,
		// Token: 0x04002205 RID: 8709
		EXIT_TO_MENU
	}

	// Token: 0x02000271 RID: 625
	public enum RandomSolution
	{
		// Token: 0x04002207 RID: 8711
		No,
		// Token: 0x04002208 RID: 8712
		Once,
		// Token: 0x04002209 RID: 8713
		Ingame
	}

	// Token: 0x02000272 RID: 626
	public enum CameraOverrideType
	{
		// Token: 0x0400220B RID: 8715
		None,
		// Token: 0x0400220C RID: 8716
		DialogSubtitleCamera,
		// Token: 0x0400220D RID: 8717
		PuzzleView,
		// Token: 0x0400220E RID: 8718
		FirstPerson
	}

	// Token: 0x02000273 RID: 627
	private class BoltLockDoor
	{
		// Token: 0x0400220F RID: 8719
		public BoltLockLogic hScript;

		// Token: 0x04002210 RID: 8720
		public int nSolution = -1;

		// Token: 0x04002211 RID: 8721
		public string sNumber = string.Empty;

		// Token: 0x04002212 RID: 8722
		public DocumentAsset hHintDocument;

		// Token: 0x04002213 RID: 8723
		public Interact.DIALOGDOCUMENT hHintDialog;
	}

	// Token: 0x02000274 RID: 628
	private class SafeBoxSolution
	{
		// Token: 0x04002214 RID: 8724
		public string sSolution = string.Empty;

		// Token: 0x04002215 RID: 8725
		public DocumentAsset hHintDocument;

		// Token: 0x04002216 RID: 8726
		public Interact.DIALOG hDocumentDialog;

		// Token: 0x04002217 RID: 8727
		public Interact.DIALOGDOCUMENT hHintDialog;
	}

	// Token: 0x02000275 RID: 629
	// (Invoke) Token: 0x06001C04 RID: 7172
	public delegate void InitCompleteCallback();

	// Token: 0x02000276 RID: 630
	// (Invoke) Token: 0x06001C08 RID: 7176
	public delegate void RandomizeCompleteCallback();

	// Token: 0x02000277 RID: 631
	// (Invoke) Token: 0x06001C0C RID: 7180
	public delegate void ApplyRenderParamsCallback(List<Transform> hActiveObjectTransforms, List<RoomParent> hVisibleRoomParents);

	// Token: 0x02000278 RID: 632
	// (Invoke) Token: 0x06001C10 RID: 7184
	public delegate void InteractFlagsChangedCallback(HashSet<string> hFlagsAdded, HashSet<string> hFlagsRemoved);

	// Token: 0x02000279 RID: 633
	public enum GameplayTextID
	{
		// Token: 0x04002219 RID: 8729
		GrandFatherClock,
		// Token: 0x0400221A RID: 8730
		Hausmeister,
		// Token: 0x0400221B RID: 8731
		MailOrder,
		// Token: 0x0400221C RID: 8732
		EspressoClub,
		// Token: 0x0400221D RID: 8733
		LorenzoDate,
		// Token: 0x0400221E RID: 8734
		RenateDate,
		// Token: 0x0400221F RID: 8735
		RenzoDate,
		// Token: 0x04002220 RID: 8736
		LoreleiDate,
		// Token: 0x04002221 RID: 8737
		LunarDate01,
		// Token: 0x04002222 RID: 8738
		LunarDate02,
		// Token: 0x04002223 RID: 8739
		LunarDate03,
		// Token: 0x04002224 RID: 8740
		LunarDate04,
		// Token: 0x04002225 RID: 8741
		LunarDate05,
		// Token: 0x04002226 RID: 8742
		MapTubeHint01,
		// Token: 0x04002227 RID: 8743
		MapTubeHint02_01,
		// Token: 0x04002228 RID: 8744
		MapTubeHint02_02,
		// Token: 0x04002229 RID: 8745
		MapTubeHint02_03,
		// Token: 0x0400222A RID: 8746
		MapTubeHint02_04,
		// Token: 0x0400222B RID: 8747
		MapTubeHint02_05,
		// Token: 0x0400222C RID: 8748
		MapTubeHint02_06,
		// Token: 0x0400222D RID: 8749
		MapTubeHint02_07,
		// Token: 0x0400222E RID: 8750
		MapTubeHint05_01,
		// Token: 0x0400222F RID: 8751
		MapTubeHint05_02,
		// Token: 0x04002230 RID: 8752
		MapTubeHint05_03,
		// Token: 0x04002231 RID: 8753
		MapTubeHint05_04,
		// Token: 0x04002232 RID: 8754
		MapTubeHint05_05,
		// Token: 0x04002233 RID: 8755
		MapTubeHint05_06,
		// Token: 0x04002234 RID: 8756
		MapTubeHint05_07,
		// Token: 0x04002235 RID: 8757
		MapTubeHint05_08,
		// Token: 0x04002236 RID: 8758
		MapTubeHint05_09,
		// Token: 0x04002237 RID: 8759
		MapTubeHint05_10,
		// Token: 0x04002238 RID: 8760
		CaveDirection01,
		// Token: 0x04002239 RID: 8761
		CaveDirection02,
		// Token: 0x0400223A RID: 8762
		CaveDirection03,
		// Token: 0x0400223B RID: 8763
		CaveDirection04,
		// Token: 0x0400223C RID: 8764
		CaveDirection05,
		// Token: 0x0400223D RID: 8765
		CaveDirection06,
		// Token: 0x0400223E RID: 8766
		CaveDirection07,
		// Token: 0x0400223F RID: 8767
		CaveFirstDir,
		// Token: 0x04002240 RID: 8768
		CaveThenDir,
		// Token: 0x04002241 RID: 8769
		ConsoleControllerHint01,
		// Token: 0x04002242 RID: 8770
		ConsoleControllerHint02,
		// Token: 0x04002243 RID: 8771
		ConsoleControllerHint03,
		// Token: 0x04002244 RID: 8772
		ConsoleControllerHint04,
		// Token: 0x04002245 RID: 8773
		ConsoleControllerHint05,
		// Token: 0x04002246 RID: 8774
		ConsoleControllerHint06,
		// Token: 0x04002247 RID: 8775
		ConsoleControllerHint07,
		// Token: 0x04002248 RID: 8776
		ConsoleControllerHint08,
		// Token: 0x04002249 RID: 8777
		AdventureRune01,
		// Token: 0x0400224A RID: 8778
		AdventureRune02,
		// Token: 0x0400224B RID: 8779
		AdventureRune03,
		// Token: 0x0400224C RID: 8780
		AdventureRune04,
		// Token: 0x0400224D RID: 8781
		AdventureRune05
	}
}
