using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000170 RID: 368
[DisallowMultipleComponent]
public class Lorelei : MonoBehaviour
{
	// Token: 0x060011DA RID: 4570 RVA: 0x00093576 File Offset: 0x00091776
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterUICategories()
	{
		SGGameUI.RegisterCategory("HUD_Lorelei_");
		SGGameUI.RegisterCategory("MiniView_");
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x0009358C File Offset: 0x0009178C
	public void LoadState(SaveHandler.SAVESLOT hSaveSlot)
	{
		Lorelei.LORELEISAVESTATE loreleisavestate;
		if (hSaveSlot.TryGetObjectState<Lorelei.LORELEISAVESTATE>(this, out loreleisavestate))
		{
			base.gameObject.SetActive(loreleisavestate.bActive);
			this.ResetGameplay(false);
			SGFW.GameLogic.LevelLogic.ApplyLoadState(hSaveSlot, loreleisavestate);
			this.SetInitialTransform(loreleisavestate.vLocalPos, loreleisavestate.qLocalRot, false, false, false);
			this.m_nRunningQuota = loreleisavestate.nRunningQuota;
			if (this.m_nRunningQuota > 0)
			{
				this.m_fRunCoolDown = 1f;
			}
			this.m_hBodyFunctions.LoadState(loreleisavestate);
			this.m_gameStartTimeStamp = new DateTime(loreleisavestate.nGameStartTimeStamp);
		}
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x00093620 File Offset: 0x00091820
	public void OnStateLoaded(SaveHandler.SAVESLOT hLoadData)
	{
		Lorelei.LORELEISAVESTATE loreleisavestate;
		if (hLoadData.TryGetObjectState<Lorelei.LORELEISAVESTATE>(this, out loreleisavestate))
		{
			this.SetCurrentRoom(null);
			this.SetCurrentRoomByID(loreleisavestate.nCurrentRoomID);
			FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
			Observer firstObserverInRoom = this.m_hCurrentRoomInstance.GetFirstObserverInRoom();
			if (firstObserverInRoom != null)
			{
				levelLogic.SetCameraObserver(firstObserverInRoom, false, true);
			}
			levelLogic.SnapAllObservers();
			this.RequestInputBlock(0.5f, null);
		}
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x00093690 File Offset: 0x00091890
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		Lorelei.LORELEISAVESTATE loreleisavestate = new Lorelei.LORELEISAVESTATE();
		loreleisavestate.bActive = base.gameObject.activeSelf;
		loreleisavestate.vLocalPos = this.m_hTransform.localPosition;
		loreleisavestate.qLocalRot = this.m_hTransform.localRotation;
		loreleisavestate.nCurrentRoomID = this.GetCurrentRoomID();
		SGFW.GameLogic.LevelLogic.ExtractSaveState(ref hSaveData, ref loreleisavestate);
		loreleisavestate.nRunningQuota = this.m_nRunningQuota;
		this.m_hBodyFunctions.SaveState(loreleisavestate);
		loreleisavestate.nGameStartTimeStamp = this.m_gameStartTimeStamp.Ticks;
		hSaveData.hObjectStates.Add(this, loreleisavestate);
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x0009372B File Offset: 0x0009192B
	public void SetInteractCustomInputRepeatTime(float fRepeatTimeInitial, float fRepeatTimeNext)
	{
		this.m_hInteractNavigation.SetCustomInputRepeatTime(fRepeatTimeInitial, fRepeatTimeNext);
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x0009373A File Offset: 0x0009193A
	public void ResetInteractCustomInputRepeatTime()
	{
		this.m_hInteractNavigation.ResetCustomInputRepeatTime();
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x00093748 File Offset: 0x00091948
	public void Init(SceneProcessor hSceneProcessor, SGGameUI hLevelUI)
	{
		if (this.m_bInitiated)
		{
			return;
		}
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		base.useGUILayout = false;
		base.gameObject.SetActive(true);
		this.m_bInitiated = true;
		this.m_hTransform = base.transform;
		GameObject gameObject = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(base.gameObject, "Head", true);
		if (gameObject != null)
		{
			this.m_hHeadTransform = gameObject.transform;
		}
		GameObject gameObject2 = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(base.gameObject, "EarRing", true);
		if (gameObject2 != null)
		{
			this.m_hEarRingTransform = gameObject2.transform;
		}
		this.m_vPos = (this.m_vPrevPos = (this.m_vInitialPos = this.m_hTransform.localPosition));
		this.m_qInitialRot = (this.m_qPrevRotation = this.m_hTransform.localRotation);
		this.m_vPrevWalkDir = (this.m_vCurrentWalkDir = (this.m_vTargetWalkDir = this.m_hTransform.forward));
		this.m_fLastFrameRotationVelocity = 0f;
		this.m_fLastFrameTranslateVelocity = 0f;
		this.m_vLastFrameDeltaMove = Vector3.zero;
		this.m_vLastFrameRequestedMoveDelta = Vector3.zero;
		this.m_vLastStrafeDirection = this.m_hTransform.forward;
		Scene scene = base.gameObject.scene;
		SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
		this.m_hCharacterController = base.gameObject.GetComponent<CharacterController>();
		if (this.m_hCharacterController == null)
		{
			this.m_hCharacterController = base.gameObject.AddComponent<CharacterController>();
			this.m_hCharacterController.center = new Vector3(0f, 0.85f, 0f);
			this.m_hCharacterController.radius = 0.25f;
			this.m_hCharacterController.height = 1.7f;
			this.m_hCharacterController.stepOffset = 0.2f;
			this.m_hCharacterController.slopeLimit = 90f;
		}
		this.m_hCharacterController.skinWidth = this.m_hCharacterController.radius / 10f;
		this.m_hAnimator = base.GetComponentInChildren<Animator>();
		this.m_hAnimEventHandler = base.GetComponentInChildren<LoreleiAnimHandler>();
		Shader.WarmupAllShaders();
		this.m_hLoreleiScreenSpaceMaterials = new List<RendererMaterialProperties>(base.gameObject.GetComponentsInChildren<RendererMaterialProperties>());
		this.m_fEyeHeight = (this.loreleiLeftEye.position - this.m_vPos).y;
		this.m_fDistanceBetweenEyes = (this.loreleiLeftEye.position - this.loreleiRightEye.position).magnitude;
		GameObject gameObject3 = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(base.gameObject, "rayorigin", true);
		if (gameObject3 != null)
		{
			this.m_hLaserEyesRayOrigin = gameObject3.transform;
		}
		else
		{
			this.m_hLaserEyesRayOrigin = new GameObject("rayorigin").transform;
			this.m_hLaserEyesRayOrigin.parent = this.loreleiLeftEye;
			this.m_hLaserEyesRayOrigin.localScale = Vector3.one;
			this.m_hLaserEyesRayOrigin.localPosition = (this.loreleiRightEye.position - this.loreleiLeftEye.position) * 0.5f;
			this.m_hLaserEyesRayOrigin.localRotation = Quaternion.identity;
		}
		if (this.loreleiLaserLight != null)
		{
			this.m_hLaserLightTransform = this.loreleiLaserLight.transform;
			if (levelObjectReferenceLookup != null)
			{
				this.m_hLaserLightTransform.parent = levelObjectReferenceLookup.transform;
			}
			this.m_hLaserLightTransform.localScale = Vector3.one;
			this.m_hLaserLightTransform.localPosition = Vector3.zero;
			this.m_hLaserLightTransform.localRotation = Quaternion.identity;
		}
		this.m_clrLaserEyesDisabledColor01 = loreleiSettings.laserEyesDisabledColor01;
		this.m_clrLaserEyesDisabledColor02 = loreleiSettings.laserEyesDisabledColor02;
		this.m_hCurrentRoomInstance = SGFW.GameLogic.LevelLogic.GetRoomParentFromPlayPos(this.m_vPos + Vector3.up * 0.5f);
		this.m_nInitialRoomID = ((this.m_hCurrentRoomInstance != null) ? this.m_hCurrentRoomInstance.GetRoomID() : (-1));
		this.m_hCurrentSpaceInstance = LevelConfig.Active.ResolveSpaceParent(this.m_hCurrentRoomInstance);
		AudioSource[] componentsInChildren = base.gameObject.GetComponentsInChildren<AudioSource>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			SGFW.GameAudio.CheckMixerSettings(componentsInChildren[i]);
		}
		Transform transform = null;
		if (levelObjectReferenceLookup != null)
		{
			transform = levelObjectReferenceLookup.GetDynamicInteractsParent();
		}
		if (gameplaySettings.buildNotesPrefab != null)
		{
			this.m_hBuildNotesInteract = gameplaySettings.buildNotesPrefab.GetComponent<Interact>();
			if (this.m_hBuildNotesInteract != null)
			{
				GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hBuildNotesInteract.gameObject);
				if (transform != null)
				{
					gameObject4.transform.SetParent(transform, false);
				}
				else
				{
					SceneManager.MoveGameObjectToScene(gameObject4, base.gameObject.scene);
				}
				this.m_hBuildNotesInteract = gameObject4.GetComponent<Interact>();
				this.m_hBuildNotesInteract.gameObject.SetActive(false);
			}
		}
		Interact interact;
		if (gameplaySettings.contemplatePrefab != null && gameplaySettings.contemplatePrefab.TryGetComponent<Interact>(out interact))
		{
			GameObject gameObject5 = null;
			if (levelObjectReferenceLookup != null)
			{
				gameObject5 = levelObjectReferenceLookup.GetContemplateInstance();
			}
			if (gameObject5 == null)
			{
				gameObject5 = global::UnityEngine.Object.Instantiate<GameObject>(gameplaySettings.contemplatePrefab);
			}
			if (transform != null)
			{
				gameObject5.transform.SetParent(transform, false);
			}
			else
			{
				SceneManager.MoveGameObjectToScene(gameObject5, base.gameObject.scene);
			}
			this.m_hContemplateInteract = gameObject5.GetComponent<Interact>();
			this.m_hContemplateInteract.transform.position = new Vector3(-1000f, -1000f, -1000f);
			ContemplateInteract.InitCommonInstance(this.m_hContemplateInteract, levelObjectReferenceLookup);
			if (gameplaySettings.contemplateDefaultCutscene != null)
			{
				CutsceneHandler.Instance.RegisterCutsceneAsset(gameplaySettings.contemplateDefaultCutscene);
			}
			if (gameplaySettings.contemplateOCU3EndingCutscene != null)
			{
				CutsceneHandler.Instance.RegisterCutsceneAsset(gameplaySettings.contemplateOCU3EndingCutscene);
			}
			int j = 0;
			while (j < this.m_hContemplateInteract.hDialogs.Count)
			{
				Interact.DIALOG dialog = this.m_hContemplateInteract.hDialogs[j];
				if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
				{
					if (dialog.hTexts.Count > 0 && dialog.hTexts[0].bUseOptions && dialog.hTexts[0].hOptions.Count > 0)
					{
						Interact hContemplateInteract = this.m_hContemplateInteract;
						hContemplateInteract.OnInteractOptionCompletedCallback = (Interact.InteractOptionCompleted)Delegate.Combine(hContemplateInteract.OnInteractOptionCompletedCallback, new Interact.InteractOptionCompleted(this.OnContemplateOptionCompleted));
						break;
					}
					break;
				}
				else
				{
					j++;
				}
			}
		}
		if (MazeManLogic.IsInitiated)
		{
			MazeManLogic instance = MazeManLogic.Instance;
			if (MazeManLogic.Instance.observationBeginInteract != null)
			{
				this.m_hObservationInteract = instance.observationBeginInteract;
				for (int k = 0; k < this.m_hObservationInteract.hDialogs.Count; k++)
				{
					Interact.DIALOG dialog2 = this.m_hObservationInteract.hDialogs[k];
					if (dialog2.nTextMode == Interact.DIALOG.TEXTMODE.Cutscene)
					{
						Interact.EVENT @event = new Interact.EVENT();
						@event.nType = Interact.EVENT.TYPE.TeleportLorelei;
						@event.hObject = null;
						dialog2.hEventLists[0].hEvents.Add(@event);
						instance.SetObservationTeleportEvent(@event);
						instance.SetApproachCutsceneDialog(dialog2.hCutscene);
						break;
					}
				}
				this.m_hObservationInteract.gameObject.SetActive(false);
				this.m_hObservationInteract.SetIncludeInSaveGame(false);
			}
		}
		if (gameplaySettings.introInteractPrefab != null)
		{
			this.m_hIntroInteract = gameplaySettings.introInteractPrefab.GetComponent<Interact>();
			if (this.m_hIntroInteract != null)
			{
				GameObject gameObject6 = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hIntroInteract.gameObject);
				if (transform != null)
				{
					gameObject6.transform.SetParent(transform, false);
				}
				else
				{
					SceneManager.MoveGameObjectToScene(gameObject6, base.gameObject.scene);
				}
				this.m_hIntroInteract = gameObject6.GetComponent<Interact>();
				this.m_hIntroInteract.gameObject.SetActive(false);
				this.m_hIntroInteract.SetIncludeInSaveGame(false);
			}
		}
		if (gameplaySettings.inventoryInteractPrefab != null)
		{
			this.m_hInventoryInteract = gameplaySettings.inventoryInteractPrefab.GetComponent<Interact>();
			if (this.m_hInventoryInteract != null)
			{
				GameObject gameObject7 = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hInventoryInteract.gameObject);
				if (transform != null)
				{
					gameObject7.transform.SetParent(transform, false);
				}
				else
				{
					SceneManager.MoveGameObjectToScene(gameObject7, base.gameObject.scene);
				}
				this.m_hInventoryInteract = gameObject7.GetComponent<Interact>();
				this.m_hInventoryInteract.gameObject.SetActive(false);
				this.m_hInventoryInteract.SetIncludeInSaveGame(false);
			}
		}
		UIElement_Computer uielement_Computer = hLevelUI.FindElementByName("Interact_Computer") as UIElement_Computer;
		if (uielement_Computer != null && uielement_Computer.config != null && uielement_Computer.config.insertDiscPrefab != null)
		{
			this.m_hInsertDiscInteract = uielement_Computer.config.insertDiscPrefab.GetComponent<Interact>();
			if (this.m_hInsertDiscInteract != null)
			{
				GameObject gameObject8 = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hInsertDiscInteract.gameObject);
				if (transform != null)
				{
					gameObject8.transform.SetParent(transform, false);
				}
				else
				{
					SceneManager.MoveGameObjectToScene(gameObject8, base.gameObject.scene);
				}
				this.m_hInsertDiscInteract = gameObject8.GetComponent<Interact>();
				this.m_hInsertDiscInteract.gameObject.SetActive(false);
				this.m_hInsertDiscInteract.SetIncludeInSaveGame(false);
			}
		}
		if (gameplaySettings.gameOverPrefab != null)
		{
			this.m_hGameOverInteract = gameplaySettings.gameOverPrefab.GetComponent<Interact>();
			if (this.m_hGameOverInteract != null)
			{
				GameObject gameObject9 = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hGameOverInteract.gameObject);
				if (transform != null)
				{
					gameObject9.transform.SetParent(transform, false);
				}
				else
				{
					SceneManager.MoveGameObjectToScene(gameObject9, base.gameObject.scene);
				}
				this.m_hGameOverInteract = gameObject9.GetComponent<Interact>();
				this.m_hGameOverInteract.gameObject.SetActive(false);
				this.m_hGameOverInteract.SetIncludeInSaveGame(false);
			}
		}
		if (this.m_hGameOverInteract == null)
		{
			GameObject gameObject10 = new GameObject("gameover");
			hSceneProcessor.MoveGameObjectToScene(gameObject10);
			this.m_hGameOverInteract = gameObject10.AddComponent<Interact>();
			this.m_hGameOverInteract.gameObject.SetActive(false);
			Interact.DIALOG dialog3 = new Interact.DIALOG();
			dialog3.hTexts.Add(new Interact.DIALOGTEXT());
			dialog3.hTexts[0].bUseCustomDuration = true;
			dialog3.hTexts[0].fCustomDuration = 0.1f;
			this.m_hGameOverInteract.hDialogs.Add(dialog3);
			this.m_hGameOverInteract.SetIncludeInSaveGame(false);
		}
		if (gameplaySettings.theEndPrefab != null)
		{
			this.m_hTheEndInteract = gameplaySettings.theEndPrefab.GetComponent<Interact>();
			if (this.m_hTheEndInteract != null)
			{
				GameObject gameObject11 = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hTheEndInteract.gameObject);
				if (transform != null)
				{
					gameObject11.transform.SetParent(transform, false);
				}
				else
				{
					SceneManager.MoveGameObjectToScene(gameObject11, base.gameObject.scene);
				}
				this.m_hTheEndInteract = gameObject11.GetComponent<Interact>();
				this.m_hTheEndInteract.gameObject.SetActive(false);
				this.m_hTheEndInteract.SetIncludeInSaveGame(false);
			}
		}
		this.m_hGyroInputHandle = SGFW.GameInput.GetGyroInput().GetGyroInputHandle(SGGyroInput.GyroSensor.Left);
		this.m_hInteractNavigation.SetNumOptions(1, 1);
		this.m_hInteractNavigation.SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode.Free);
		this.ResetAnimator();
		this.m_hBodyFunctions.Init(this);
		this.m_nCurrentVisualMode = CharacterVisualMode.Mode.Normal;
		this.m_hVisualModeScript = base.GetComponentInChildren<CharacterVisualMode>(true);
		this.m_hVisualModeScript.ApplyMode(this.m_nCurrentVisualMode);
		hLevelUI.SetCategoryVisible("HUD_Lorelei_", true);
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x000942E9 File Offset: 0x000924E9
	public bool IsInitiated()
	{
		return this.m_bInitiated;
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x000942F4 File Offset: 0x000924F4
	public void OnInitComplete()
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (levelLogic.GetRudi() != null)
		{
			this.m_bIsRudiInSameRoom = levelLogic.GetRudi().GetCurrentRoom() == this.m_hCurrentRoomInstance;
		}
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x0009433C File Offset: 0x0009253C
	private void ResetGameplay(bool bHardReset)
	{
		this.ResetAimMode(true);
		this.ResetPee();
		this.ResetInventory();
		this.ResetLaserEyes();
		this.ResetBodyFunctions();
		this.m_nRunningQuota = 0;
		this.m_fRunCoolDown = 0f;
		this.m_fTimeSinceRunning = float.MaxValue;
		this.m_nRequiredStepsBeforeRunning = LevelConfig.Active.loreleiSettings.runRequiredStepsBeforeAcc;
		this.m_fInputBlockRemainingTime = 0f;
		this.m_bInputBlockForceNoAdditive = false;
		SGFW.GameLogic.LevelLogic.GetLevelUI().OnReset();
		this.m_hPendingInteract = null;
		this.m_sPendingInteractDialog = string.Empty;
		this.m_fTimeSinceContemplate = float.MaxValue;
		this.m_fContemplateMusicVolume = 0f;
		this.m_fContemplateSubTrackVolume = 0f;
		this.m_fContemplateSoundEffectVolume = 0f;
		this.m_hBackToBackInteracts.Clear();
		this.m_hPendingInteractQueue.Clear();
		this.m_hAutoEnabledInteracts.Clear();
		this.m_bRequireNoInput = false;
		this.m_bPostDoorInteract = false;
		this.m_nHideMeshFlags = Lorelei.HideFlag.None;
		this.UpdateVisibilityState(true);
		this.m_hSpaceJumpTarget = null;
		this.m_bSpaceJumpPending = false;
		this.m_bTeleportPending = false;
		this.m_hTeleportDoorScript = null;
		this.m_nTeleportPendingRoomID = -1;
		this.m_vTeleportLoreleiPos = Vector3.zero;
		this.m_qTeleportLoreleiRot = Quaternion.identity;
		this.m_hInteractRequestedObserver = null;
		this.m_sInteractQueuedPlayAnimation = string.Empty;
		this.m_bInteractDirectionInputReleasePending = false;
		this.m_fTimeSinceInteractBegin = float.MaxValue;
		this.m_fTimeSinceInteractFinished = float.MaxValue;
		SGFW.GameLogic.LevelLogic.ResetLevel(bHardReset);
		if (bHardReset)
		{
			this.SetCurrentRoomByID(this.m_nInitialRoomID);
		}
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x000944BD File Offset: 0x000926BD
	private void ResetInventory()
	{
		this.m_bCloseBagPostInteract = false;
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x000944C6 File Offset: 0x000926C6
	private void ResetPee()
	{
		this.m_bNeedsToPee = false;
		this.m_bNeedsToPeeAnimationRequested = false;
		this.m_fNeedsToPeeAnimationDelay = float.MaxValue;
		this.m_fNeedsToPeeAnimationLastDelay = float.MaxValue;
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x000944EC File Offset: 0x000926EC
	private void ResetWalkTurn()
	{
		this.m_fWalkTurnLeftAngle = 0f;
		this.m_fWalkTurnRightAngle = 0f;
		this.m_fWalkTurnDuration = 0.2f;
		this.m_bWalkTurnIsLeft = false;
		this.m_bWalkTurnComplete = true;
		this.m_bWalkTurnSlowDown = false;
		this.m_bWalkTurnInProgress = false;
		this.m_bWalkTurnStopPending = false;
		this.m_bWalkTurnFinishRequest = false;
		this.m_bWalkTurnStopInProgress = false;
		this.m_vWalkTurnBeginDir = Vector3.forward;
		this.m_vWalkTurnTargetDir = Vector3.forward;
		this.m_fTimeSinceWalkTurnStop = float.MaxValue;
		this.m_fTimeSinceWalkTurnBegin = float.MaxValue;
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x00094578 File Offset: 0x00092778
	private void ResetTankControl()
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		this.m_nTankControlAction = Lorelei.TANKACTION.None;
		this.m_nTankControlSlowDown = Lorelei.TANKTURNSLOWDOWN.None;
		this.m_fTankControlRotateSpeed = 0f;
		this.m_fTimeSinceTankTurnBegin = 0f;
		this.m_fTankControlTargetRotation = 0f;
		this.m_fTankControlCurrentRotation = 0f;
		this.m_vTankControlInitialDirection = this.m_hTransform.forward;
		this.m_fTankControlTargetWalkScaler = 0f;
		this.m_fTankControlCurrentWalkScaler = 0f;
		this.m_fTimeSinceTankControlInput = 0f;
		this.m_fTimeSinceTankControlTurnComplete = float.MaxValue;
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x00094602 File Offset: 0x00092802
	public LoreleiInput GetLoreleiInput()
	{
		return this.m_hLoreleiInput;
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x0009460A File Offset: 0x0009280A
	private void OnEnable()
	{
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x0009460C File Offset: 0x0009280C
	private void OnDisable()
	{
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x0009460E File Offset: 0x0009280E
	private void OnDestroy()
	{
		if (this.m_hGyroInputHandle != null)
		{
			this.m_hGyroInputHandle.Release();
		}
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x00094624 File Offset: 0x00092824
	public void OnGameOver(bool bIsNewGame)
	{
		this.m_fTimeSinceGameOverRespawn = 0f;
		this.m_hSpaceJumpTarget = null;
		this.m_bSpaceJumpPending = false;
		this.m_bTeleportPending = false;
		this.m_hInteractRequestedObserver = null;
		this.m_sInteractQueuedPlayAnimation = string.Empty;
		this.m_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.Respawn, 0);
		if (!bIsNewGame && SaveHandler.Instance.HasSaveData())
		{
			SaveHandler.Instance.LoadState();
			return;
		}
		this.ResetToInitial();
		InteractHandler.Instance.OnInitComplete();
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x0009469A File Offset: 0x0009289A
	public void GetInitialTransform(out Vector3 vPosition, out Quaternion qRotation)
	{
		vPosition = this.m_vInitialPos;
		qRotation = this.m_qInitialRot;
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x000946B4 File Offset: 0x000928B4
	public void ResetToInitial()
	{
		this.SetCurrentRoom(null);
		this.SetInitialTransform(this.m_vInitialPos, this.m_qInitialRot, true, false, false);
		SGFW.GameLogic.LevelLogic.SetFirstObserver(this.m_hCurrentRoomInstance, this.GetCurrentEditPos());
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x000946F0 File Offset: 0x000928F0
	public void RequestInstantIdle()
	{
		this.m_fCurrentWalkValue = (this.m_fCurrentRunValue = 0f);
		this.m_fCurrentMoveSpeed = 0f;
		this.m_fStandingStillTimer = 0f;
		this.m_bWalkStopSlowDown = false;
		this.m_bAdditiveStopAnimPending = false;
		this.m_bInputBlockForceNoAdditive = false;
		this.m_fPostWalkSlideSpeed = 0f;
		this.m_fPostWalkSlideTotalTime = 0f;
		this.m_fPostWalkSlideRemainingTime = 0f;
		this.m_fCurrentSlopeAngle = this.m_fTargetSlopeAngle;
		this.m_fCurrentWalkSlopeScaler = this.m_fTargetWalkSlopeScaler;
		this.ResetWalkTurn();
		this.ResetTankControl();
		this.ResetAnimator();
		this.PlayAnimation("WalkIdle", 0, 0f);
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x00094798 File Offset: 0x00092998
	public void RequestCloseBag()
	{
		this.m_bCloseBagPostInteract = true;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x000947A4 File Offset: 0x000929A4
	public void SetCharacterPositionAndRotation(Vector3 vPosition, Quaternion qRotation)
	{
		this.m_hCharacterController.enabled = false;
		Transform hTransform = this.m_hTransform;
		this.m_vPrevPos = vPosition;
		this.m_vPos = vPosition;
		hTransform.localPosition = vPosition;
		this.m_hCharacterController.enabled = true;
		this.SetCharacterRotation(qRotation);
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x000947F0 File Offset: 0x000929F0
	public void SetCharacterRotation(Quaternion qRotation)
	{
		this.m_hCharacterController.enabled = false;
		Transform hTransform = this.m_hTransform;
		this.m_qPrevRotation = qRotation;
		hTransform.localRotation = qRotation;
		this.m_hCharacterController.enabled = true;
		this.m_vPrevWalkDir = (this.m_vCurrentWalkDir = (this.m_vTargetWalkDir = this.m_hTransform.forward));
		this.m_qCurrentMiniViewLookRotation = Quaternion.LookRotation(this.GetCurrentLookAtPos() - this.m_hLaserEyesRayOrigin.position, Vector3.up);
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x00094874 File Offset: 0x00092A74
	private void ApplyTeleport(bool bKeepMomentum, bool bRequireNoInput = false)
	{
		if (bKeepMomentum)
		{
			this.TeleportWithMomentum(this.m_vTeleportLoreleiPos, this.m_hTransform.localRotation);
			return;
		}
		this.SetInitialTransform(this.m_vTeleportLoreleiPos, this.m_qTeleportLoreleiRot, false, true, this.m_bTeleportKeepAnim);
		if (bRequireNoInput)
		{
			this.OnRequireNoInput();
		}
		if (this.m_hTeleportDoorScript != null)
		{
			this.m_bPostDoorInteract = true;
			if (LevelConfig.Active.gameplaySettings.useLoreleiEnterDoorAnimation)
			{
				this.PlayAnimation("DoorExit", -1, -1f);
			}
			this.m_hTeleportDoorScript = null;
			return;
		}
		this.m_bPostDoorInteract = false;
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x00094900 File Offset: 0x00092B00
	public void TeleportWithMomentum(Vector3 vPosition, Quaternion qRotation)
	{
		this.m_hCharacterController.enabled = false;
		Transform hTransform = this.m_hTransform;
		this.m_vPos = vPosition;
		hTransform.localPosition = vPosition;
		Transform hTransform2 = this.m_hTransform;
		this.m_qPrevRotation = qRotation;
		hTransform2.localRotation = qRotation;
		this.m_hCharacterController.enabled = true;
		this.m_vLastFrameDeltaMove = this.m_hTransform.forward * this.m_vLastFrameDeltaMove.magnitude;
		this.m_vPrevPos = this.m_vPos - this.m_vLastFrameDeltaMove;
		Quaternion quaternion = Quaternion.FromToRotation(this.m_hTransform.forward, new Vector3(this.m_vLastFrameDeltaMove.x, 0f, this.m_vLastFrameDeltaMove.z));
		this.m_vCurrentAnimMoveParams = quaternion * new Vector3(0f, 0f, 1f);
		this.ResetWalkTurn();
		this.ResetTankControl();
		this.m_fTurnDeltaAngle = 0f;
		this.m_fTurnWalkScaler = 1f;
		this.m_fCurrentTurnLeanValue = 0f;
		this.m_fTargetSlopeAngle = 0f;
		this.m_fCurrentSlopeAngle = 0f;
		this.m_fTargetWalkSlopeScaler = 1f;
		this.m_fCurrentWalkSlopeScaler = 1f;
		this.m_vPrevWalkDir = (this.m_vCurrentWalkDir = (this.m_vTargetWalkDir = this.m_hTransform.forward));
		this.m_bSmoothCameraForward = true;
		this.m_vSmoothCameraForwardInput = this.m_hLoreleiInput.m_hMove.m_vRawInput;
		this.m_vLastStrafeDirection = this.m_hTransform.forward;
		this.m_hLastAutoInteract = null;
		this.m_hClosestLaserInteract = null;
		if (this.m_hLastInteractInRange != null)
		{
			this.m_hLastInteractInRange.CancelHighlight(true);
			this.m_hLastInteractInRange = null;
		}
		this.m_hLastInteractInRange = InteractHandler.Instance.GetButtonInteractInRange(this.m_hTransform, false, null);
		if (this.m_hCurrentRoomInstance != null)
		{
			this.m_hCurrentRoomInstance.SnapObserver(SGFW.GameLogic.LevelLogic.GetObserverFollowPos());
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		ScreenSpaceTextureProjectionLocker screenSpaceTextureProjectionLocker;
		if (levelLogic.GetMainCamera().TryGetComponent<ScreenSpaceTextureProjectionLocker>(out screenSpaceTextureProjectionLocker))
		{
			screenSpaceTextureProjectionLocker.SnapProjectionMatrix();
		}
		MiniView miniView = levelLogic.GetMiniView();
		if (miniView != null)
		{
			miniView.SnapProjectionMatrix();
		}
		FuzzyGameState.LoreleiState.UpdatePosition();
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x00094B30 File Offset: 0x00092D30
	public void SetInitialTransform(Vector3 vInitialPos, Quaternion qInitialRot, bool bResetGameplay, bool bKeepCamera = false, bool bKeepAnimation = false)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.ClearReturnToInteract();
		this.m_hCharacterController.enabled = false;
		Transform hTransform = this.m_hTransform;
		this.m_vPrevPos = vInitialPos;
		this.m_vPos = vInitialPos;
		hTransform.localPosition = vInitialPos;
		Transform hTransform2 = this.m_hTransform;
		this.m_qPrevRotation = qInitialRot;
		hTransform2.localRotation = qInitialRot;
		FuzzyGameState.LoreleiState.UpdatePosition();
		this.m_hCharacterController.enabled = true;
		this.ResetWalkTurn();
		this.ResetTankControl();
		this.ResetAnimator();
		this.m_fCurrentWalkValue = 0f;
		this.m_fCurrentRunValue = 0f;
		this.m_fTurnDeltaAngle = 0f;
		this.m_fTurnWalkScaler = 1f;
		this.m_fCurrentTurnLeanValue = 0f;
		this.m_fCurrentMoveSpeed = 0f;
		this.m_fStandingStillTimer = 0f;
		this.m_bWalkStopSlowDown = false;
		this.m_bAdditiveStopAnimPending = false;
		this.m_fPostWalkSlideSpeed = 0f;
		this.m_fPostWalkSlideTotalTime = 0f;
		this.m_fPostWalkSlideRemainingTime = 0f;
		this.m_fTargetSlopeAngle = 0f;
		this.m_fCurrentSlopeAngle = 0f;
		this.m_fTargetWalkSlopeScaler = 1f;
		this.m_fCurrentWalkSlopeScaler = 1f;
		this.m_vPrevWalkDir = (this.m_vCurrentWalkDir = (this.m_vTargetWalkDir = this.m_hTransform.forward));
		this.m_bSlidePreventionWalkStop = false;
		this.m_vSlidePreventionLookAround = Vector2.zero;
		this.m_fTimeSinceSlidePrevention = float.MaxValue;
		this.m_bSmoothCameraForward = false;
		this.m_vSmoothCameraForwardInput = Vector2.zero;
		this.m_fTimeSinceSmoothCameraForwardEnded = float.MaxValue;
		this.m_fLastFrameRotationVelocity = 0f;
		this.m_fLastFrameTranslateVelocity = 0f;
		this.m_vLastFrameDeltaMove = Vector3.zero;
		this.m_vLastFrameRequestedMoveDelta = Vector3.zero;
		this.m_vLastStrafeDirection = this.m_hTransform.forward;
		this.m_hPOICurrentTarget = null;
		this.m_vPOITargetAngles = Vector2.zero;
		this.m_vPOICurrentAngles = Vector2.zero;
		this.m_hLoreleiInput.m_hMove.Clear();
		this.ResetInteractCustomInputRepeatTime();
		if (this.loreleiLaserLight != null)
		{
			this.loreleiLaserLight.intensity = 0f;
			this.m_fLaserLightIntensityScaler = 0f;
			this.m_nLaserLightCurrentState = (this.m_nLaserLightRequestedState = Lorelei.LASERLIGHTSTATE.NONE);
		}
		if (bResetGameplay)
		{
			SGFW.GameRumble.StopAllActiveRumble();
		}
		if (!bKeepCamera || bResetGameplay)
		{
			Vector3 vector = new Vector3(0.3f, 1.3f, -0.9f);
			Quaternion quaternion = Quaternion.Euler(-5f, -1.8f, 0f);
			levelLogic.ResetCamera(vInitialPos + qInitialRot * vector, qInitialRot * quaternion, bResetGameplay, true);
		}
		this.m_qCurrentMiniViewLookRotation = Quaternion.LookRotation(this.GetCurrentLookAtPos() - this.m_hLaserEyesRayOrigin.position, Vector3.up);
		this.m_hLastAutoInteract = null;
		this.m_hClosestLaserInteract = null;
		if (this.m_hLastInteractInRange != null)
		{
			this.m_hLastInteractInRange.CancelHighlight(true);
			this.m_hLastInteractInRange = null;
		}
		this.m_hLastInteractInRange = InteractHandler.Instance.GetButtonInteractInRange(this.m_hTransform, false, null);
		if (bResetGameplay)
		{
			this.InitGameStartTimeStamp();
			this.ResetGameplay(true);
		}
		if (!bKeepAnimation)
		{
			this.PlayAnimation("WalkIdle", 0, 0f);
		}
		levelLogic.SnapAllObservers();
		this.m_bInputBlockTurnPending = false;
		this.m_bInputBlockForceNoAdditive = false;
		this.m_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.InteractBlockEvent, 0);
		FuzzyGameState.LoreleiState.UpdatePosition();
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x00094E7F File Offset: 0x0009307F
	public void InitGameStartTimeStamp()
	{
		this.m_gameStartTimeStamp = DateTime.Now;
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x00094E8C File Offset: 0x0009308C
	public DateTime GetGameStartTime()
	{
		return this.m_gameStartTimeStamp;
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x00094E94 File Offset: 0x00093094
	public void MoveToPosition(Vector3 vPos)
	{
		this.m_hCharacterController.enabled = false;
		Transform hTransform = this.m_hTransform;
		this.m_vPrevPos = vPos;
		this.m_vPos = vPos;
		hTransform.localPosition = vPos;
		this.m_hCharacterController.enabled = true;
		this.m_fLastFrameRotationVelocity = 0f;
		this.m_fLastFrameTranslateVelocity = 0f;
		this.m_vLastFrameDeltaMove = Vector3.zero;
		this.m_vLastFrameRequestedMoveDelta = Vector3.zero;
		this.m_qCurrentMiniViewLookRotation = Quaternion.LookRotation(this.GetCurrentLookAtPos() - this.m_hLaserEyesRayOrigin.position, Vector3.up);
		FuzzyGameState.LoreleiState.UpdatePosition();
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x00094F2E File Offset: 0x0009312E
	public Transform GetTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x00094F36 File Offset: 0x00093136
	public Transform GetHeadTransform()
	{
		return this.m_hHeadTransform;
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x00094F3E File Offset: 0x0009313E
	public CharacterController GetCharacterController()
	{
		return this.m_hCharacterController;
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x00094F46 File Offset: 0x00093146
	public float GetDistanceBetweenEyes()
	{
		return this.m_fDistanceBetweenEyes;
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00094F4E File Offset: 0x0009314E
	public float GetEyeHeight()
	{
		return this.m_fEyeHeight;
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00094F56 File Offset: 0x00093156
	public Vector3 GetEyeOffset()
	{
		return new Vector3(0f, this.m_fEyeHeight, 0f);
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00094F6D File Offset: 0x0009316D
	public Vector3 GetCenterPoint()
	{
		return this.m_vPos + this.m_hCharacterController.center;
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00094F85 File Offset: 0x00093185
	public Vector3 GetCurrentPos()
	{
		return this.m_vPos;
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00094F8D File Offset: 0x0009318D
	public Vector3 GetLastFrameMoveDelta()
	{
		return this.m_vLastFrameDeltaMove;
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x00094F95 File Offset: 0x00093195
	public float GetLastFrameTranslateVelocity()
	{
		return this.m_fLastFrameTranslateVelocity;
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00094F9D File Offset: 0x0009319D
	public float GetLastFrameRotationVelocity()
	{
		return this.m_fLastFrameRotationVelocity;
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00094FA5 File Offset: 0x000931A5
	public Vector3 GetLookFromPos()
	{
		return this.m_vPos + this.m_hTransform.up * this.m_fEyeHeight;
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00094FC8 File Offset: 0x000931C8
	public Vector3 GetCurrentLookAtPos()
	{
		return this.GetLookFromPos() + this.m_hTransform.forward;
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x00094FE0 File Offset: 0x000931E0
	public int GetCurrentRunningQuota()
	{
		return this.m_nRunningQuota;
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00094FE8 File Offset: 0x000931E8
	public float GetStandingStillDuration()
	{
		return this.m_fStandingStillTimer;
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00094FF0 File Offset: 0x000931F0
	public void SetCurrentRoom(RoomParent hRoom)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (this.m_hCurrentRoomInstance != hRoom)
		{
			this.m_fTimeSinceRoomChange = 0f;
		}
		RoomParent hCurrentRoomInstance = this.m_hCurrentRoomInstance;
		this.m_hCurrentRoomInstance = hRoom;
		this.m_hCurrentSpaceInstance = LevelConfig.Active.ResolveSpaceParent(this.m_hCurrentRoomInstance);
		FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom = this.m_hCurrentRoomInstance;
		levelLogic.OnLoreleiRoomChange(hCurrentRoomInstance, this.m_hCurrentRoomInstance);
		if (levelLogic.GetRudi() != null)
		{
			this.m_bIsRudiInSameRoom = levelLogic.GetRudi().GetCurrentRoom() == this.m_hCurrentRoomInstance;
			if (this.m_bIsRudiInSameRoom)
			{
				levelLogic.GetRudi().OnLoreleiEnterRoom(this.m_vPos);
			}
		}
		if (this.IsInAimMode())
		{
			this.ResetAimMode(true);
		}
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x000950B0 File Offset: 0x000932B0
	public void SetCurrentRoomByID(int nID)
	{
		this.SetCurrentRoom(LevelConfig.Active.GetRoomParentByID(nID));
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x000950BE File Offset: 0x000932BE
	public int GetInitialRoomID()
	{
		return this.m_nInitialRoomID;
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x000950C6 File Offset: 0x000932C6
	public int GetCurrentRoomID()
	{
		if (!(this.m_hCurrentRoomInstance != null))
		{
			return -1;
		}
		return this.m_hCurrentRoomInstance.GetRoomID();
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x000950E3 File Offset: 0x000932E3
	public RoomParent GetCurrentRoom()
	{
		return this.m_hCurrentRoomInstance;
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x000950EB File Offset: 0x000932EB
	public SpaceParent GetCurrentSpace()
	{
		return this.m_hCurrentSpaceInstance;
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x000950F3 File Offset: 0x000932F3
	public void SetCurrentSpace(SpaceParent hSpace)
	{
		this.m_hCurrentSpaceInstance = hSpace;
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x000950FC File Offset: 0x000932FC
	public Interact GetLastInteractInRange()
	{
		return this.m_hLastInteractInRange;
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00095104 File Offset: 0x00093304
	public float GetTimeSinceInteractFinished()
	{
		return this.m_fTimeSinceInteractFinished;
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x0009510C File Offset: 0x0009330C
	private void UpdateVisibilityState(bool bForce = false)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (CutsceneHandler.Instance.GetCharacterVisibility(Cutscene.Character.Lorelei))
		{
			this.m_nHideMeshFlags &= (Lorelei.HideFlag)(-5);
		}
		else
		{
			this.m_nHideMeshFlags |= Lorelei.HideFlag.Cutscene;
		}
		CharacterVisualMode.Mode mode;
		if (InteractHandler.Instance.GetCharacterVisibility(Cutscene.Character.Lorelei, out mode))
		{
			this.m_nHideMeshFlags &= (Lorelei.HideFlag)(-9);
		}
		else
		{
			this.m_nHideMeshFlags |= Lorelei.HideFlag.Interact;
		}
		bool flag = this.m_nHideMeshFlags == Lorelei.HideFlag.None;
		bool flag2;
		bool flag3;
		if (levelLogic.IsElevatorInMotion(out flag2, out flag3) && (flag2 && flag3))
		{
			flag = false;
		}
		if (InteractHandler.Instance.IsInteractInProgress() && InteractHandler.Instance.GetActiveDialog().nTextMode == Interact.DIALOG.TEXTMODE.Subtitles && InteractHandler.Instance.GetActiveInteract().GetPoser(Poser.ID.Lorelei) != null)
		{
			flag = false;
		}
		if (this.m_bLoreleiMeshVisible != flag || bForce)
		{
			this.m_bLoreleiMeshVisible = flag;
			if (this.m_bLoreleiMeshVisible)
			{
				this.m_hVisualModeScript.ApplyMode(this.m_nCurrentVisualMode);
				return;
			}
			this.m_hVisualModeScript.HideAll();
		}
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x00095210 File Offset: 0x00093410
	public void RequestVisualMode(CharacterVisualMode.Mode nRequestedVisualMode)
	{
		if (nRequestedVisualMode == CharacterVisualMode.Mode.DoNotOverride && this.m_hCurrentRoomInstance != null)
		{
			nRequestedVisualMode = this.m_hCurrentRoomInstance.loreleiVisualMode;
		}
		if (nRequestedVisualMode == CharacterVisualMode.Mode.DoNotOverride)
		{
			nRequestedVisualMode = CharacterVisualMode.Mode.Normal;
		}
		if (this.m_nCurrentVisualMode != nRequestedVisualMode)
		{
			this.m_nCurrentVisualMode = nRequestedVisualMode;
			if (this.m_bLoreleiMeshVisible)
			{
				this.m_hVisualModeScript.ApplyMode(this.m_nCurrentVisualMode);
			}
		}
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x0009526C File Offset: 0x0009346C
	public Vector3 GetPlayPositionInRoom(RoomParent hRoomParent)
	{
		if (hRoomParent == null || hRoomParent == this.m_hCurrentRoomInstance)
		{
			return this.m_vPos;
		}
		return hRoomParent.ConvertEditPosToPlayPos(this.GetCurrentEditPos());
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x00095298 File Offset: 0x00093498
	public Vector3 GetCurrentEditPos()
	{
		if (this.m_hCurrentRoomInstance != null)
		{
			return this.m_hCurrentRoomInstance.ConvertPlayPosToEditPos(this.m_vPos);
		}
		return this.m_vPos;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x000952C0 File Offset: 0x000934C0
	public Animator GetAnimator()
	{
		return this.m_hAnimator;
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x000952C8 File Offset: 0x000934C8
	private void ResetAnimator()
	{
		this.m_fCurrentTurnLeanValue = 0f;
		this.m_hAnimator.SetLayerWeight(1, 0f);
		this.m_hAnimator.SetLayerWeight(2, 0f);
		this.m_hAnimator.SetFloat("Slope", 0f);
		this.m_hAnimator.SetFloat("Charge", 0f);
		this.m_fAnimMoveVelocityScaler = 0f;
		this.m_fCurrentAnimMoveVelocity = 0f;
		this.m_fCurrentAnimWalkTurnLeftAngle = 0f;
		this.m_fCurrentAnimWalkTurnRightAngle = 0f;
		this.m_vCurrentAnimMoveParams = Vector3.zero;
		this.m_hAnimator.SetFloat("MoveX", 0f);
		this.m_hAnimator.SetFloat("MoveY", 0f);
		this.m_hAnimator.SetFloat("LookAngleV", 0f);
		this.m_hAnimator.SetFloat("LookAngleH", 0f);
		this.m_hAnimator.SetFloat("MoveMagnitude", 0f);
		this.m_hAnimator.SetFloat("MoveInputMagnitude", 0f);
		this.m_hAnimator.SetFloat("WalkTurnSpeed", 1f);
		this.m_hAnimator.SetFloat("WalkTurnAngleLeft", 0f);
		this.m_hAnimator.SetFloat("WalkTurnAngleRight", 0f);
		this.m_hAnimator.SetBool("IsTankTurning", false);
		this.m_hAnimator.SetFloat("TankTurnAngle", 0f);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x00095448 File Offset: 0x00093648
	public bool IsAnimationPlaying(string sAnimState, int nLayer = 0)
	{
		return this.m_hAnimator.GetCurrentAnimatorStateInfo(nLayer).IsName(sAnimState);
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0009546A File Offset: 0x0009366A
	public void RequestAnimation(string sAnimState, bool bInstant = false)
	{
		if (bInstant)
		{
			this.PlayAnimation(sAnimState, -1, -1f);
			return;
		}
		this.m_sInteractQueuedPlayAnimation = sAnimState;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x00095484 File Offset: 0x00093684
	private void PlayAnimation(string sAnimState, int nLayer = -1, float fNormOffset = -1f)
	{
		if (fNormOffset >= 0f)
		{
			this.m_hAnimator.Play(sAnimState, nLayer, fNormOffset);
		}
		else
		{
			this.m_hAnimator.Play(sAnimState, nLayer);
		}
		this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x000954BC File Offset: 0x000936BC
	public void ClampPositionToPlane(Plane plane)
	{
		float distanceToPoint = plane.GetDistanceToPoint(this.m_vPos);
		if (distanceToPoint < this.m_hCharacterController.radius)
		{
			this.m_vPos -= plane.normal * (distanceToPoint - this.m_hCharacterController.radius);
			this.m_hTransform.localPosition = this.m_vPos;
		}
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00095520 File Offset: 0x00093720
	private bool PredictWalkTurnBegin()
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (this.m_fCurrentWalkValue >= 0.1f && !this.IsStrafeInProgress() && !this.m_bWalkTurnStopInProgress && !this.m_bWalkTurnFinishRequest && (!this.m_bNeedsToPee || this.m_fNeedsToPeeAnimationDelay > 0f))
		{
			Vector3 normalized = this.m_hLoreleiInput.m_hMove.GetAsXZ(false, false).normalized;
			Vector3 vector = Quaternion.LookRotation(this.m_vMovementCameraForwardXZ, Vector3.up) * normalized;
			float num = Vector3.SignedAngle(this.m_vCurrentWalkDir, vector, Vector3.up);
			if ((this.m_fLastFrameTranslateVelocity < 0.1f || Mathf.Abs(num) > loreleiSettings.walkTurnWhenMovingAngleThreshold) && Mathf.Abs(num) > loreleiSettings.walkTurnFromIdleAngleThreshold && (!this.m_bWalkTurnInProgress || this.m_fTimeSinceWalkTurnBegin > this.m_fWalkTurnDuration))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x00095604 File Offset: 0x00093804
	private bool ApplySlidePrevention(float fDeltaTime, float fSmoothDeltaTime)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (!loreleiSettings.useSlidePrevention)
		{
			return false;
		}
		this.m_fTimeSinceSlidePrevention += fDeltaTime;
		Vector3 normalized = this.m_hLoreleiInput.m_hMove.GetAsXZ(false, false).normalized;
		Vector3 vector = Quaternion.LookRotation(this.m_vMovementCameraForwardXZ, Vector3.up) * normalized;
		Vector3 vector2 = vector * loreleiSettings.walkMinSpeed * fDeltaTime;
		float num = Mathf.Clamp(Vector3.SignedAngle(this.m_vCurrentWalkDir, vector, Vector3.up), -20f, 20f) * Mathf.Clamp01(1f - this.m_fTimeSinceSlidePrevention);
		this.m_vSlidePreventionLookAround.y = Mathf.Lerp(this.m_vSlidePreventionLookAround.y, num, fSmoothDeltaTime * 16f);
		if (this.m_bWalkTurnInProgress && !this.m_bWalkTurnComplete)
		{
			return this.m_bSlidePreventionWalkStop;
		}
		bool flag = this.PredictWalkTurnBegin();
		Vector3 localPosition = this.m_hTransform.localPosition;
		bool flag2 = this.m_hCharacterController.Move(vector * vector2.magnitude) != CollisionFlags.None;
		Vector3 localPosition2 = this.m_hTransform.localPosition;
		float num2 = ((fDeltaTime > 0f) ? ((localPosition2 - localPosition).magnitude / fDeltaTime) : 0f);
		this.m_hCharacterController.enabled = false;
		this.m_hTransform.localPosition = localPosition;
		this.m_hCharacterController.enabled = true;
		this.m_bSlidePreventionWalkStop = flag && num2 < loreleiSettings.walkMinSpeed - 0.1f;
		if (flag2 && num2 < loreleiSettings.slidePreventionMinSpeed)
		{
			this.m_fTimeSinceSlidePrevention = 0f;
			if (this.m_fLastFrameTranslateVelocity < 0.1f)
			{
				this.m_fAnimMoveVelocityScaler = 0f;
			}
			return !flag;
		}
		return false;
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x000957BC File Offset: 0x000939BC
	private Vector3 DoMoveWithCollision(Vector3 vMoveDelta)
	{
		CollisionFlags collisionFlags = this.m_hCharacterController.Move(vMoveDelta);
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (collisionFlags == CollisionFlags.None && vMoveDelta.magnitude > 0f)
		{
			this.m_bIsColliding = false;
		}
		else if (collisionFlags != CollisionFlags.None)
		{
			this.m_bIsColliding = true;
			if (this.m_fCurrentRunValue > 0f && this.m_fLastFrameTranslateVelocity < loreleiSettings.walkSpeed)
			{
				this.m_fCurrentRunValue = 0f;
			}
		}
		this.m_vPos.x = this.m_hTransform.localPosition.x;
		this.m_vPos.z = this.m_hTransform.localPosition.z;
		return vMoveDelta;
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x00095860 File Offset: 0x00093A60
	public void ApplyMovement(float fDeltaTime, Vector3 vMoveDelta)
	{
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (this.IsHidden() || this.m_fInputBlockRemainingTime > 0f || (this.m_bRequireNoInput && this.m_fRequireNoInputTimer == 0f))
		{
			vMoveDelta = Vector3.zero;
		}
		else
		{
			this.m_vLastFrameRequestedMoveDelta = vMoveDelta;
		}
		vMoveDelta = this.DoMoveWithCollision(vMoveDelta);
		int value = gameplaySettings.groundLayers.value;
		int num = Physics.OverlapSphereNonAlloc(this.m_hTransform.localPosition, 0.2f, Lorelei.l_hColliderQueryCache, value);
		float num2 = Mathf.Max(this.m_hCharacterController.height, vMoveDelta.magnitude * 2f);
		Vector3 vector = this.m_hTransform.localPosition + Vector3.up * this.m_hCharacterController.height * 0.25f;
		bool flag;
		this.DoGroundRaycast(vector, num2, out flag);
		if (flag)
		{
			this.m_vPos.y = this.m_hGroundRaycastHit.point.y;
		}
		else if (num > 0)
		{
			this.m_vPos.y = this.m_vPrevPos.y;
		}
		for (int i = 0; i < num; i++)
		{
			Lorelei.l_hColliderQueryCache[i] = null;
		}
		this.m_hTransform.localPosition = this.m_vPos;
		if (this.m_hCurrentRoomInstance != null && !this.m_hCurrentRoomInstance.GetPlayBounds().Contains(this.m_vPos))
		{
			RoomParent roomParentFromPlayPosition = LevelConfig.Active.GetRoomParentFromPlayPosition(this.m_vPos + Vector3.up * 0.01f);
			if (roomParentFromPlayPosition != null && roomParentFromPlayPosition != this.m_hCurrentRoomInstance)
			{
				levelLogic.ChangeLoreleiRoom(roomParentFromPlayPosition, true);
				levelLogic.SetGameViewTransition(LevelConfig.Active.gameplaySettings.defaultCameraZoneTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
		}
		FuzzyGameState.LoreleiState.UpdatePosition();
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x00095A30 File Offset: 0x00093C30
	public bool IsTankControlInProgress()
	{
		bool flag = this.m_hCurrentRoomInstance != null && this.m_hCurrentRoomInstance.controlsInRoom == RoomParent.CONTROLS.Tank;
		if (this.m_nFirstPersonMode == LaserAim.FirstPersonMode.TankControl)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x00095A69 File Offset: 0x00093C69
	public bool IsTankControlWalkingForwards()
	{
		return this.IsTankControlInProgress() && this.m_nTankControlAction == Lorelei.TANKACTION.Forward && this.m_fTankControlCurrentWalkScaler > 0f;
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x00095A8B File Offset: 0x00093C8B
	public bool IsTankControlWalkingBackwards()
	{
		return this.IsTankControlInProgress() && this.m_nTankControlAction == Lorelei.TANKACTION.Backwards && this.m_fTankControlCurrentWalkScaler < 0f;
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x00095AAD File Offset: 0x00093CAD
	public bool IsTankTurnInProgress()
	{
		return (this.m_nTankControlAction == Lorelei.TANKACTION.Turn && Mathf.Abs(this.m_fTankControlRotateSpeed) > 1f) || this.m_nTankControlSlowDown > Lorelei.TANKTURNSLOWDOWN.None;
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x00095AD8 File Offset: 0x00093CD8
	public bool IsStrafeInProgress()
	{
		if (this.m_nLaserAimMode != LaserAim.MODE.FIRSTPERSON)
		{
			return false;
		}
		bool flag = false;
		if (this.m_nFirstPersonMode == LaserAim.FirstPersonMode.StrafeAndTurn)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x00095B00 File Offset: 0x00093D00
	private void OnStrafeBegin()
	{
		this.m_fStrafeSlowdownInterpolator = 1f;
		this.m_vStrafeBeginDirection = (this.m_vLastStrafeDirection = this.m_hTransform.forward);
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x00095B34 File Offset: 0x00093D34
	private Vector3 GetCameraForwardDirectionXZ()
	{
		if (this.m_hCurrentRoomInstance != null && this.m_hCurrentRoomInstance.UseMoveLoreleiRelativeMiniView())
		{
			MiniView miniView = SGFW.GameLogic.LevelLogic.GetMiniView();
			if (miniView != null && miniView.m_hCamera != null)
			{
				return SGHelpers.CameraUtils.GetForwardXZDirection(miniView.m_hCamera.transform);
			}
		}
		return SGFW.GameLogic.LevelLogic.GetMainCameraForwardDirectionXZ();
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x00095BA0 File Offset: 0x00093DA0
	private Vector3 GetMovementCameraForwardDirection()
	{
		Vector3 cameraForwardDirectionXZ = this.GetCameraForwardDirectionXZ();
		bool flag = this.m_nLaserAimMode > LaserAim.MODE.FIRSTPERSON;
		if (flag && this.m_hCurrentRoomInstance != null && this.m_hCurrentRoomInstance.GetAxisAligedMovementType(this.m_hCurrentRoomInstance.UseMoveLoreleiRelativeMiniView()) == RoomCameraZone.AxisAlignedMovementType.Disabled)
		{
			flag = false;
		}
		if (flag)
		{
			if (this.m_hLoreleiInput.m_hMove.m_bIsDigital)
			{
				flag = LevelConfig.Active.gameplaySettings.useAxisAlignedDigitalMovement;
			}
			else
			{
				flag = LevelConfig.Active.gameplaySettings.useAxisAlignedAnalogMovement;
			}
			if (flag)
			{
				return SGVector3Helpers.GetAxisAlignedXZDirection(cameraForwardDirectionXZ);
			}
		}
		return cameraForwardDirectionXZ;
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x00095C24 File Offset: 0x00093E24
	private void ApplyStrafe(float fDeltaTime, ref Vector3 vMoveDelta)
	{
		if (!this.IsStrafeInProgress())
		{
			return;
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		Vector3 vector = this.m_hLoreleiInput.m_hMove.GetAsXZ(false, false);
		if (this.IsInAimMode() && this.m_nFirstPersonMode == LaserAim.FirstPersonMode.StrafeAndTurn)
		{
			vector = this.m_hLoreleiInput.m_hMove.GetAsXZ(true, false);
		}
		Vector3 vector2 = Quaternion.LookRotation(this.GetMovementCameraForwardDirection(), Vector3.up) * vector;
		Vector3 normalized = vector2.normalized;
		vMoveDelta += normalized * vector2.magnitude * loreleiSettings.strafeSpeed * this.m_fCurrentWalkSlopeScaler * fDeltaTime;
		if (normalized.sqrMagnitude > 0.1f)
		{
			this.m_vLastStrafeDirection = normalized;
		}
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x00095CF0 File Offset: 0x00093EF0
	private void ResetLaserEyes()
	{
		this.m_bLaserEyesActivated = false;
		this.m_bLaserDetectorsActivated = false;
		this.m_nLaserEyesEventFlickerCount = -1;
		this.m_fLaserEyesFlickerValue = 1f;
		this.m_nLastLaserEyesFlickerCurveIndex = -1;
		this.m_fLaserEyesFlickerTime = float.MaxValue;
		this.m_fLaserEyesFlickerDelay = float.MaxValue;
		this.m_fLaserEyesFlickerDuration = float.MaxValue;
		this.m_nLastLaserDetectorReactIndex = -1;
		this.m_fLaserDetectorReactDelay = float.MaxValue;
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00095D57 File Offset: 0x00093F57
	public float GetLaserEyesFlickerValue()
	{
		return this.m_fLaserEyesFlickerValue;
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x00095D60 File Offset: 0x00093F60
	private void RequestLaserEyesFlicker(int nCount)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		this.m_nLaserEyesEventFlickerCount = nCount;
		this.m_fLaserEyesFlickerTime = float.MaxValue;
		this.m_fLaserEyesFlickerDelay = 0f;
		this.m_fLaserEyesFlickerDuration = 0f;
		this.m_fLaserDetectorReactDelay = loreleiSettings.laserEyesColorFlickerDelayEmptyMeter.GetRandom();
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00095DAC File Offset: 0x00093FAC
	private void RandomizeLaserEyesFlickerEffect(bool bIsContemplateInProgress)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		Transform transform = this.m_hLaserEyesRayOrigin.transform;
		if (bIsContemplateInProgress)
		{
			List<CutsceneObject> list;
			if (this.m_hCutsceneLaserEyesRayOrigin == null && CutsceneHandler.Instance.GetRunningCutsceneObjects(out list))
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].m_runtimeData != null && list[i].m_runtimeData.m_hLaserEyesRayOrigin != null)
					{
						this.m_hCutsceneLaserEyesRayOrigin = list[i].m_runtimeData.m_hLaserEyesRayOrigin;
						break;
					}
				}
			}
			if (this.m_hCutsceneLaserEyesRayOrigin != null)
			{
				transform = this.m_hCutsceneLaserEyesRayOrigin;
			}
		}
		else
		{
			this.m_hCutsceneLaserEyesRayOrigin = null;
		}
		if (bIsContemplateInProgress && !InteractHandler.Instance.IsActiveDialogContemplate())
		{
			return;
		}
		int num;
		for (num = global::UnityEngine.Random.Range(0, 4); num == this.m_nLastLaserEyesFlickerCurveIndex; num = global::UnityEngine.Random.Range(0, 4))
		{
		}
		this.m_nLastLaserEyesFlickerCurveIndex = num;
		Lorelei.FlickerEffectEye flickerEffectEye = (Lorelei.FlickerEffectEye)global::UnityEngine.Random.Range(0, 3);
		while (flickerEffectEye == this.m_nLastLaserEyesFlickerSpawnID && this.m_nLastLaserEyesFlickerSameCount >= 1)
		{
			flickerEffectEye = (Lorelei.FlickerEffectEye)global::UnityEngine.Random.Range(0, 3);
		}
		if (flickerEffectEye == this.m_nLastLaserEyesFlickerSpawnID)
		{
			this.m_nLastLaserEyesFlickerSameCount++;
		}
		else
		{
			this.m_nLastLaserEyesFlickerSameCount = 0;
		}
		float num2 = (bIsContemplateInProgress ? loreleiSettings.laserEyesFlickerEffectContemplateScale : 1f);
		Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3(this.m_fDistanceBetweenEyes * -0.5f, 0f, 0f), Quaternion.identity, Vector3.one * num2);
		Matrix4x4 matrix4x2 = Matrix4x4.TRS(new Vector3(this.m_fDistanceBetweenEyes * 0.5f, 0f, 0f), Quaternion.identity, Vector3.one * num2);
		SGGameEffect3D sggameEffect3D = null;
		switch (this.m_nLastLaserEyesFlickerCurveIndex)
		{
		case 0:
			sggameEffect3D = loreleiSettings.laserEyesColorFlickerEffect01;
			if (bIsContemplateInProgress)
			{
				loreleiSettings.laserEyesColorFlickerSound01.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			else
			{
				loreleiSettings.laserEyesColorFlickerSound01.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(transform.position), 0f, 1f, null, 0f, 0f);
			}
			if (loreleiSettings.laserEyesColorFlickerTransition01 != null)
			{
				levelLogic.SetGameViewTransition(loreleiSettings.laserEyesColorFlickerTransition01, FuzzyTransition.TransitionType.Generic, 0f);
			}
			break;
		case 1:
			sggameEffect3D = loreleiSettings.laserEyesColorFlickerEffect02;
			if (bIsContemplateInProgress)
			{
				loreleiSettings.laserEyesColorFlickerSound02.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			else
			{
				loreleiSettings.laserEyesColorFlickerSound02.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(transform.position), 0f, 1f, null, 0f, 0f);
			}
			if (loreleiSettings.laserEyesColorFlickerTransition02 != null)
			{
				levelLogic.SetGameViewTransition(loreleiSettings.laserEyesColorFlickerTransition02, FuzzyTransition.TransitionType.Generic, 0f);
			}
			break;
		case 2:
			sggameEffect3D = loreleiSettings.laserEyesColorFlickerEffect03;
			if (bIsContemplateInProgress)
			{
				loreleiSettings.laserEyesColorFlickerSound03.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			else
			{
				loreleiSettings.laserEyesColorFlickerSound03.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(transform.position), 0f, 1f, null, 0f, 0f);
			}
			if (loreleiSettings.laserEyesColorFlickerTransition03 != null)
			{
				levelLogic.SetGameViewTransition(loreleiSettings.laserEyesColorFlickerTransition03, FuzzyTransition.TransitionType.Generic, 0f);
			}
			break;
		case 3:
			sggameEffect3D = loreleiSettings.laserEyesColorFlickerEffect04;
			if (bIsContemplateInProgress)
			{
				loreleiSettings.laserEyesColorFlickerSound04.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			else
			{
				loreleiSettings.laserEyesColorFlickerSound04.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(transform.position), 0f, 1f, null, 0f, 0f);
			}
			if (loreleiSettings.laserEyesColorFlickerTransition04 != null)
			{
				levelLogic.SetGameViewTransition(loreleiSettings.laserEyesColorFlickerTransition04, FuzzyTransition.TransitionType.Generic, 0f);
			}
			break;
		}
		if (sggameEffect3D != null)
		{
			SGGameEffectHandler.EffectLayerMask effectLayerMask = (bIsContemplateInProgress ? SGGameEffectHandler.EffectLayerMask.Contemplate : SGGameEffectHandler.EffectLayerMask.Default);
			switch (flickerEffectEye)
			{
			case Lorelei.FlickerEffectEye.Left:
				SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, effectLayerMask, transform, matrix4x, true);
				break;
			case Lorelei.FlickerEffectEye.Right:
				SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, effectLayerMask, transform, matrix4x2, true);
				break;
			case Lorelei.FlickerEffectEye.Both:
				SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, effectLayerMask, transform, matrix4x, true);
				SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, effectLayerMask, transform, matrix4x2, true);
				break;
			}
		}
		this.m_nLastLaserEyesFlickerSpawnID = flickerEffectEye;
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00096238 File Offset: 0x00094438
	public void ApplyRenderSpecific(float fDeltaTime, bool bPassiveLoop = false)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.UpdateVisibilityState(false);
		if (this.loreleiSunglassesEmissive != null)
		{
			this.m_fLaserEyesFlickerValue = (this.m_bLaserEyesActivated ? 1f : 0f);
			if (this.m_bLaserEyesActivated || this.m_bLaserDetectorsActivated)
			{
				if (this.m_nLaserAimMode == LaserAim.MODE.FIRSTPERSON || levelLogic.IsLoreleiHiddenInElevator())
				{
					this.m_fLaserEyesFlickerValue = 0f;
				}
				else
				{
					bool flag = ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress();
					if (!bPassiveLoop || flag)
					{
						if (this.m_fLaserEyesFlickerTime < this.m_fLaserEyesFlickerDuration)
						{
							this.m_fLaserEyesFlickerTime += fDeltaTime;
							float num = this.m_fLaserEyesFlickerTime / Mathf.Max(Mathf.Epsilon, this.m_fLaserEyesFlickerDuration);
							switch (this.m_nLastLaserEyesFlickerCurveIndex)
							{
							case 0:
								this.m_fLaserEyesFlickerValue = loreleiSettings.laserEyesColorFlickerCurve01.Evaluate(num);
								break;
							case 1:
								this.m_fLaserEyesFlickerValue = loreleiSettings.laserEyesColorFlickerCurve02.Evaluate(num);
								break;
							case 2:
								this.m_fLaserEyesFlickerValue = loreleiSettings.laserEyesColorFlickerCurve03.Evaluate(num);
								break;
							case 3:
								this.m_fLaserEyesFlickerValue = loreleiSettings.laserEyesColorFlickerCurve04.Evaluate(num);
								break;
							}
						}
						if (this.m_nLaserEyesEventFlickerCount >= 0)
						{
							this.m_fLaserEyesFlickerDelay -= fDeltaTime;
							if (this.m_fLaserEyesFlickerDelay < 0f)
							{
								this.m_nLaserEyesEventFlickerCount--;
								this.m_fLaserEyesFlickerTime = 0f;
								this.m_fLaserEyesFlickerDelay = loreleiSettings.laserEyesColorFlickerDelayInEvent.GetRandom();
								this.m_fLaserEyesFlickerDuration = loreleiSettings.laserEyesColorFlickerDurationInEvent.GetRandom();
								this.RandomizeLaserEyesFlickerEffect(false);
							}
						}
						else
						{
							float num2 = levelLogic.GetLaserDetectorSignal();
							float num3;
							if (MazeManLogic.IsInitiated && MazeManLogic.Instance.IsMazeManNearby(out num3) && num3 > num2)
							{
								num2 = num3;
							}
							if (num2 > 0f)
							{
								this.m_fLaserEyesFlickerDelay -= fDeltaTime;
							}
							if (this.m_fLaserEyesFlickerDelay < 0f)
							{
								if (global::UnityEngine.Random.Range(0, 100) >= loreleiSettings.laserEyesColorFlickerChanceOfSkip)
								{
									this.m_fLaserEyesFlickerTime = 0f;
									this.m_fLaserEyesFlickerDuration = loreleiSettings.laserEyesColorFlickerDuration.GetRandom();
									this.RandomizeLaserEyesFlickerEffect(flag);
								}
								this.m_fLaserEyesFlickerDelay = Mathf.Lerp(loreleiSettings.laserEyesColorFlickerDelayEmptyMeter.GetRandom(), loreleiSettings.laserEyesColorFlickerDelayFullMeter.GetRandom(), num2);
							}
							float num4;
							LaserDetector strongestLaserDetector = levelLogic.GetStrongestLaserDetector(out num4);
							if (num4 > 0f)
							{
								this.m_fLaserDetectorReactDelay -= fDeltaTime;
							}
							if (this.m_fLaserDetectorReactDelay < 0f)
							{
								int num5;
								for (num5 = global::UnityEngine.Random.Range(0, 4); num5 == this.m_nLastLaserDetectorReactIndex; num5 = global::UnityEngine.Random.Range(0, 4))
								{
								}
								this.m_nLastLaserDetectorReactIndex = num5;
								switch (this.m_nLastLaserDetectorReactIndex)
								{
								case 0:
									if (strongestLaserDetector != null && loreleiSettings.laserEyesColorFlickerReact01 != null)
									{
										strongestLaserDetector.OnTriggerReact(loreleiSettings.laserEyesColorFlickerReact01);
									}
									break;
								case 1:
									if (strongestLaserDetector != null && loreleiSettings.laserEyesColorFlickerReact02 != null)
									{
										strongestLaserDetector.OnTriggerReact(loreleiSettings.laserEyesColorFlickerReact02);
									}
									break;
								case 2:
									if (strongestLaserDetector != null && loreleiSettings.laserEyesColorFlickerReact03 != null)
									{
										strongestLaserDetector.OnTriggerReact(loreleiSettings.laserEyesColorFlickerReact03);
									}
									break;
								case 3:
									if (strongestLaserDetector != null && loreleiSettings.laserEyesColorFlickerReact04 != null)
									{
										strongestLaserDetector.OnTriggerReact(loreleiSettings.laserEyesColorFlickerReact04);
									}
									break;
								}
								this.m_fLaserDetectorReactDelay = Mathf.Lerp(loreleiSettings.laserEyesColorFlickerDelayEmptyMeter.GetRandom(), loreleiSettings.laserEyesColorFlickerDelayFullMeter.GetRandom(), num4);
							}
						}
					}
				}
				this.loreleiSunglassesEmissive.SetColor("_EmissiveColor", Color.Lerp(loreleiSettings.laserEyesDisabledColor01, loreleiSettings.laserEyesActivatedColor01, this.m_fLaserEyesFlickerValue));
				this.loreleiSunglassesEmissive.SetColor("_EmissiveColor2", Color.Lerp(loreleiSettings.laserEyesDisabledColor02, loreleiSettings.laserEyesActivatedColor02, this.m_fLaserEyesFlickerValue));
				SGFW.GameInput.SetLaserEyesControllerTargetValue(this.m_fLaserEyesFlickerValue);
				return;
			}
			this.loreleiSunglassesEmissive.SetColor("_EmissiveColor", loreleiSettings.laserEyesDisabledColor01);
			this.loreleiSunglassesEmissive.SetColor("_EmissiveColor2", loreleiSettings.laserEyesDisabledColor02);
			SGFW.GameInput.SetLaserEyesControllerTargetValue(0f);
		}
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x00096668 File Offset: 0x00094868
	public LaserAim.MODE GetLaserAimMode()
	{
		return this.m_nLaserAimMode;
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x00096670 File Offset: 0x00094870
	public void ResetAimMode(bool bSilent = false)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		this.m_bFirstPersonPassiveBlock = false;
		this.m_nInteractRequestedAimMode = LaserAim.MODE.NONE;
		if (this.IsInAimMode())
		{
			levelLogic.OnLoreleiAimEnd(bSilent, null);
			this.m_nLaserAimMode = LaserAim.MODE.NONE;
			this.m_nFirstPersonMode = LaserAim.FirstPersonMode.Undefined;
			this.m_fTimeInFirstPerson = 0f;
			if (this.m_hFirstPersonLookAroundProp != null)
			{
				this.m_hFirstPersonLookAroundProp.OnReset(false);
				this.m_hFirstPersonLookAroundProp = null;
			}
			loreleiSettings.firstPersonStrafeTurnSound.Stop(true, 0f, true);
			loreleiSettings.firstPersonLookAroundMoveSound.Stop(true, 0f, true);
		}
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x0009670A File Offset: 0x0009490A
	public bool IsInAimMode()
	{
		return this.m_nLaserAimMode != LaserAim.MODE.NONE;
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x00096718 File Offset: 0x00094918
	public LoreleiBodyFunctions GetBodyFunctions()
	{
		return this.m_hBodyFunctions;
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x00096720 File Offset: 0x00094920
	private void ResetBodyFunctions()
	{
		this.m_hBodyFunctions.OnReset();
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x0009672D File Offset: 0x0009492D
	public void UpdateBodyFunctions(float fDeltaTime)
	{
		this.m_hBodyFunctions.OnUpdate(fDeltaTime);
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x0009673C File Offset: 0x0009493C
	public void OnInteractFlagsChanged(HashSet<string> hFlagsAdded, HashSet<string> hFlagsRemoved)
	{
		InteractHandler instance = InteractHandler.Instance;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (hFlagsAdded.Contains("COFFEE"))
		{
			this.m_fRunCoolDown = 1f;
			this.m_nRunningQuota += loreleiSettings.runningStepsPerCoffee;
			this.m_nRunningQuota = Mathf.Min(this.m_nRunningQuota, (int)((float)loreleiSettings.runningStepsPerCoffee * 1.25f));
			int flagCount = instance.GetFlagCount("COFFEE");
			for (int i = 0; i < flagCount; i++)
			{
				instance.External_RemoveFlag("COFFEE", true);
			}
			this.m_hBodyFunctions.OnDrinkCoffee();
		}
		if (hFlagsAdded.Contains("WC"))
		{
			this.m_nRunningQuota = 0;
			int flagCount2 = instance.GetFlagCount("WC");
			for (int j = 0; j < flagCount2; j++)
			{
				instance.External_RemoveFlag("WC", true);
			}
			this.m_hBodyFunctions.OnTolietRelief();
		}
		this.m_bInventoryEnabled = instance.HasFlag("BAG");
		this.m_bIsWearingJacket = instance.HasFlag("JACKET");
		this.m_bGlassesFound = instance.HasFlag("GLASSES");
		this.m_bGyroscopeEnabled = instance.HasFlag("GYROSCOPE");
		if (!this.m_bGlassesFound)
		{
			this.m_bLaserEyesActivated = false;
			return;
		}
		if (hFlagsAdded.Contains("LASEREYES"))
		{
			if (!this.m_bLaserEyesActivated)
			{
				this.m_bLaserEyesActivated = true;
			}
			int flagCount3 = instance.GetFlagCount("LASEREYES");
			for (int k = 0; k < flagCount3 - 1; k++)
			{
				instance.External_RemoveFlag("LASEREYES", true);
			}
			return;
		}
		if (hFlagsRemoved.Contains("LASEREYES"))
		{
			if (this.m_bLaserEyesActivated)
			{
				this.m_bLaserEyesActivated = false;
			}
			int flagCount4 = instance.GetFlagCount("LASEREYES");
			for (int l = 0; l < flagCount4; l++)
			{
				instance.External_RemoveFlag("LASEREYES", true);
			}
		}
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x000968FA File Offset: 0x00094AFA
	private void ProcessInteractEvents()
	{
		this.ProcessInteractEvents(InteractHandler.Instance.GetActiveInteract(), InteractHandler.Instance.HasEventChangedFlags(), InteractHandler.Instance.GetCurrentEventQueue(), true);
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x00096924 File Offset: 0x00094B24
	public void ProcessInteractEvents(Interact hInteract, bool bEventChangedFlags, List<Interact.EVENT> hEventQueue, bool bInteractComplete = false)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		for (int i = 0; i < hEventQueue.Count; i++)
		{
			Interact.EVENT @event = hEventQueue[i];
			switch (@event.nType)
			{
			case Interact.EVENT.TYPE.FlagAdd:
				if (@event.sFlag.Length > 0)
				{
					bEventChangedFlags = true;
					InteractHandler.Instance.External_AddFlag(@event.sFlag, false);
				}
				break;
			case Interact.EVENT.TYPE.FlagRemove:
				if (@event.sFlag.Length > 0)
				{
					bEventChangedFlags = true;
					InteractHandler.Instance.External_RemoveFlag(@event.sFlag, false);
				}
				break;
			case Interact.EVENT.TYPE.ObjectActivate:
				if (@event.hObject != null)
				{
					@event.hObject.SetActive(true);
				}
				break;
			case Interact.EVENT.TYPE.ObjectDeactivate:
				if (@event.hObject != null)
				{
					@event.hObject.SetActive(false);
				}
				break;
			case Interact.EVENT.TYPE.TeleportLorelei:
				if (@event.hObject != null)
				{
					Transform transform = @event.hObject.transform;
					RoomParent roomParent = RoomParent.ResolveRoomParent(transform);
					if (roomParent != null)
					{
						Vector3 position = transform.position;
						Quaternion rotation = transform.rotation;
						this.m_bTeleportPending = true;
						this.m_hTeleportDoorScript = hInteract.GetComponent<Door>();
						this.m_nTeleportPendingRoomID = roomParent.GetRoomID();
						this.m_vTeleportLoreleiPos = position;
						this.m_qTeleportLoreleiRot = rotation;
					}
					else
					{
						global::UnityEngine.Debug.LogWarning("Teleport to gameobject with no room / deactivated room.", @event.hObject);
					}
				}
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
				break;
			case Interact.EVENT.TYPE.React:
			{
				ReactPreset reactPreset;
				if (@event.hObject != null && @event.GetReferenceAs<ReactPreset>(out reactPreset))
				{
					levelLogic.GetReactHandler().RequestEvents(@event.hObject, reactPreset, 0f, false, false, false, hInteract.nonBlocking);
				}
				break;
			}
			case Interact.EVENT.TYPE.SpaceTravel:
			{
				SpaceParent spaceParent;
				if (@event.GetReferenceAs<SpaceParent>(out spaceParent))
				{
					this.m_bSpaceJumpPending = true;
					this.m_hSpaceJumpTarget = spaceParent;
				}
				break;
			}
			}
		}
		if (bEventChangedFlags)
		{
			InteractHandler.Instance.UpdatePendingInteractChanges();
		}
		for (int j = 0; j < hEventQueue.Count; j++)
		{
			Interact.EVENT event2 = hEventQueue[j];
			Interact.EVENT.TYPE type = event2.nType;
			switch (type)
			{
			case Interact.EVENT.TYPE.PuzzleView:
			{
				PuzzleView puzzleView;
				if (event2.GetReferenceAs<PuzzleView>(out puzzleView))
				{
					if (hInteract.GetPosterPuzzle() != null)
					{
						puzzleView.ApplyCustomSolution(hInteract.GetPosterPuzzle().GetCorrectCode());
					}
					levelLogic.RequestPuzzleView(puzzleView);
				}
				break;
			}
			case Interact.EVENT.TYPE.Interact:
			{
				Interact interact;
				if (event2.GetReferenceAs<Interact>(out interact))
				{
					bool flag = false;
					bool flag2;
					if (InteractHandler.Instance.CanInteractShowDialog(interact, out flag2, null) && flag2 && interact.nonBlocking)
					{
						flag = true;
					}
					if (InteractHandler.Instance.GetActiveDialog().nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
					{
						this.SetReturnToInteract(this.m_hContemplateInteract);
					}
					levelLogic.RequestInteract(interact, flag);
				}
				break;
			}
			case Interact.EVENT.TYPE.React:
			case Interact.EVENT.TYPE.Inventory:
			case Interact.EVENT.TYPE.GotoDialog:
			case Interact.EVENT.TYPE.SpaceTravel:
			case Interact.EVENT.TYPE.PersonalHistory:
				break;
			case Interact.EVENT.TYPE.GameOver:
				levelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.GAMEPLAY);
				break;
			case Interact.EVENT.TYPE.LoadScene:
				SGFW.LevelManager.QueueLoadNextLevel(event2.sFlag);
				break;
			case Interact.EVENT.TYPE.SwitchToThirdPerson:
				this.m_nInteractRequestedAimMode = LaserAim.MODE.NONE;
				break;
			case Interact.EVENT.TYPE.SwitchToFirstPerson:
				if (!this.IsInAimMode())
				{
					this.m_nInteractRequestedAimMode = LaserAim.MODE.FIRSTPERSON;
					this.m_nFirstPersonMode = LaserAim.FirstPersonMode.LookAround;
					this.m_hFirstPersonLookAroundProp = hInteract.GetLookAroundProp();
					if (this.m_hFirstPersonLookAroundProp != null)
					{
						switch (this.m_hFirstPersonLookAroundProp.mode)
						{
						case LookAroundProp.Mode.StrafeAndTurn:
							this.m_nFirstPersonMode = LaserAim.FirstPersonMode.StrafeAndTurn;
							break;
						case LookAroundProp.Mode.RailAndZoom:
							this.m_nFirstPersonMode = LaserAim.FirstPersonMode.RailAndZoom;
							break;
						case LookAroundProp.Mode.TankControl:
							this.m_nFirstPersonMode = LaserAim.FirstPersonMode.TankControl;
							break;
						}
					}
				}
				break;
			case Interact.EVENT.TYPE.CutsceneStart:
			{
				CutsceneAsset cutsceneAsset;
				if (!InteractHandler.Instance.IsAutoSkipEnabled() && event2.GetReferenceAs<CutsceneAsset>(out cutsceneAsset))
				{
					Transform transform2 = ((event2.hObject != null) ? event2.hObject.transform : hInteract.transform);
					Vector3 vector = transform2.TransformPoint(event2.vVector1);
					Quaternion quaternion = transform2.rotation * Quaternion.Euler(event2.vVector2);
					SGFW.GameLogic.LevelLogic.OnHierarchyBecomeVisible(transform2);
					CutsceneHandler.StartCutsceneFlags startCutsceneFlags = CutsceneHandler.StartCutsceneFlags.None;
					if (this.ReturnToInteractIsContemplate())
					{
						startCutsceneFlags |= CutsceneHandler.StartCutsceneFlags.SkipEnabled;
					}
					CutsceneHandler.Instance.StartCutscene(cutsceneAsset, vector, quaternion, -1, startCutsceneFlags, null, -1, Cutscene.FrameToTime(event2.nUserData - 1));
				}
				break;
			}
			default:
				switch (type)
				{
				case Interact.EVENT.TYPE.CutsceneStop:
					CutsceneHandler.Instance.OnReset(false);
					break;
				case Interact.EVENT.TYPE.Effect:
				{
					SGGameEffect3D sggameEffect3D;
					if (event2.GetReferenceAs<SGGameEffect3D>(out sggameEffect3D))
					{
						Transform transform3 = ((event2.hObject != null) ? event2.hObject.transform : hInteract.transform);
						bool flag3 = (event2.nUserData & 1) != 0;
						SGGameEffectHandler.Instance.StartEffect(sggameEffect3D, SGGameEffectHandler.EffectLayerMask.Default, transform3, Matrix4x4.TRS(event2.vVector1, Quaternion.Euler(event2.vVector2), Vector3.one), flag3);
					}
					break;
				}
				case Interact.EVENT.TYPE.Contemplate:
				{
					CutsceneAsset cutsceneAsset2;
					if (event2.GetReferenceAs<CutsceneAsset>(out cutsceneAsset2))
					{
						this.RequestContemplate(cutsceneAsset2);
					}
					break;
				}
				case Interact.EVENT.TYPE.BlockInput:
					this.RequestInputBlock(event2.fValue, null);
					break;
				case Interact.EVENT.TYPE.CameraShake:
				{
					CameraShakePreset cameraShakePreset;
					if (event2.GetReferenceAs<CameraShakePreset>(out cameraShakePreset))
					{
						CameraShakePreset.Target nUserData = (CameraShakePreset.Target)event2.nUserData;
						levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, nUserData, cameraShakePreset, 0f);
					}
					break;
				}
				case Interact.EVENT.TYPE.LaserEyesFlicker:
					this.RequestLaserEyesFlicker(event2.nUserData);
					break;
				case Interact.EVENT.TYPE.TheEnd:
				{
					SGPlatformServices.SGAchievementHandler achievementHandler = SGPlatformServices.AchievementHandler;
					if (achievementHandler != null)
					{
						achievementHandler.SetAchievementPostDelay(3f);
					}
					levelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.THEEND);
					break;
				}
				case Interact.EVENT.TYPE.CameraZoneOverride:
				{
					RoomCameraZone roomCameraZone;
					if (event2.GetReferenceAs<RoomCameraZone>(out roomCameraZone))
					{
						RoomParent roomParent2 = (this.m_bTeleportPending ? LevelConfig.Active.GetRoomParentByID(this.m_nTeleportPendingRoomID) : this.m_hCurrentRoomInstance);
						if (roomParent2 != null)
						{
							TransitionSettings transitionSettings;
							if (event2.GetReference2As<TransitionSettings>(out transitionSettings))
							{
								roomCameraZone.overrideExitTransition = transitionSettings;
							}
							roomParent2.SetRoomCameraZoneOverride(RoomParent.CameraZoneOverride.Interact, event2.nUserData == 1, roomCameraZone, event2.fValue);
						}
					}
					break;
				}
				case Interact.EVENT.TYPE.PhotographicMemories:
					this.RequestPhotographicMemories(hInteract, InteractHandler.Instance.GetActiveDialog());
					break;
				}
				break;
			}
		}
		for (int k = 0; k < hEventQueue.Count; k++)
		{
			Interact.EVENT event3 = hEventQueue[k];
			Interact.EVENT.TYPE type = event3.nType;
			if (type != Interact.EVENT.TYPE.SaveGame)
			{
				if (type != Interact.EVENT.TYPE.Inventory)
				{
					switch (type)
					{
					case Interact.EVENT.TYPE.Animation:
						if (event3.sText.Length > 0)
						{
							if (this.m_bTeleportPending)
							{
								this.m_bTeleportKeepAnim = true;
							}
							this.m_sInteractQueuedPlayAnimation = event3.sText;
						}
						break;
					case Interact.EVENT.TYPE.LoadGame:
						SGFW.GameLogic.SetLoadPending(event3.nUserData, SGGameLogic.LoadGameType.IngameLoad);
						break;
					case Interact.EVENT.TYPE.ElevatorCall:
						if (event3.nUserData == 0)
						{
							levelLogic.CallElevator(this.m_hCurrentRoomInstance);
						}
						else
						{
							levelLogic.CallElevator(event3.nUserData - 1, false);
						}
						break;
					case Interact.EVENT.TYPE.MusicPlay:
					case Interact.EVENT.TYPE.MusicStop:
					{
						int num = ((FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null) ? FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomID() : (-1));
						if (this.m_bTeleportPending)
						{
							num = this.m_nTeleportPendingRoomID;
						}
						if (event3.nType == Interact.EVENT.TYPE.MusicPlay)
						{
							MusicHandler.Instance.RequestPlayInRoom(num, event3.fValue);
						}
						else
						{
							MusicHandler.Instance.RequestStopInRoom(num, event3.fValue, event3.IsStopAndRewind());
						}
						break;
					}
					}
				}
				else if (this.m_bInventoryEnabled)
				{
					InteractHandler instance = InteractHandler.Instance;
					Interact interact2 = null;
					Interact.DIALOG activeDialog = InteractHandler.Instance.GetActiveDialog();
					if (activeDialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate)
					{
						if (!instance.HasFlag("SKIP_INVENTORY_INTRO"))
						{
							instance.External_AddFlag("SKIP_INVENTORY_INTRO", false);
						}
						activeDialog.m_nRuntimeRequestFlags |= Interact.DialogRequestFlags.RequestedInventoryWantsReturn;
						interact2 = hInteract;
					}
					else if (event3.SkipInventoryIntro())
					{
						if (!instance.HasFlag("SKIP_INVENTORY_INTRO"))
						{
							instance.External_AddFlag("SKIP_INVENTORY_INTRO", true);
						}
					}
					else if (instance.HasFlag("SKIP_INVENTORY_INTRO"))
					{
						instance.External_RemoveFlag("SKIP_INVENTORY_INTRO", true);
					}
					this.RequestInventory(interact2);
				}
			}
			else
			{
				SaveHandler.Instance.SaveState(event3.nUserData, string.Empty);
			}
		}
		hEventQueue.Clear();
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x00097214 File Offset: 0x00095414
	private void UpdateInputBlockFlags()
	{
		if (this.m_fInputBlockRemainingTime > 0f)
		{
			this.m_hLoreleiInput.BlockAbilitiesThisFrame();
			this.m_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Interact);
			this.m_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.DialogConfirm);
			this.m_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Shoot);
			this.m_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.InteractBlockEvent, 8);
			return;
		}
		this.m_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.InteractBlockEvent, 0);
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x00097278 File Offset: 0x00095478
	public void OnRequireNoInput()
	{
		this.m_bRequireNoInput = true;
		this.m_fRequireNoInputTimer = 0f;
		this.m_hLoreleiInput.m_hMove.m_vInput = Vector2.zero;
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x000972A4 File Offset: 0x000954A4
	public void RequestInputBlock(float fDuration, Vector3? vRequestedTurnDir = null)
	{
		this.m_fInputBlockRemainingTime = Mathf.Max(this.m_fInputBlockRemainingTime, fDuration);
		this.m_fInputBlockTotalTime = this.m_fInputBlockRemainingTime;
		this.m_bInputBlockTurnPending = vRequestedTurnDir != null;
		if (this.m_bInputBlockTurnPending)
		{
			this.m_vInputBlockTurnTargetDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vRequestedTurnDir.Value).normalized;
		}
		this.OnRequireNoInput();
		this.m_bPostDoorInteract = true;
		this.m_hLoreleiInput.ResetAnalogInput();
		this.UpdateInputBlockFlags();
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x00097324 File Offset: 0x00095524
	private void UpdateInput(float fDeltaTime, float fSmoothDeltaTime)
	{
		SGGameInput gameInput = SGFW.GameInput;
		if (this.m_fInputBlockRemainingTime > 0f)
		{
			this.m_fInputBlockRemainingTime = Mathf.Max(0f, this.m_fInputBlockRemainingTime - fDeltaTime);
		}
		this.UpdateInputBlockFlags();
		this.m_hLoreleiInput.ReadInputState();
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		CharacterInputBase.AnalogInput hMove = this.m_hLoreleiInput.m_hMove;
		if (this.m_bRequireNoInput && !InteractHandler.Instance.IsInteractInProgress())
		{
			if (!this.m_bPostDoorInteract && Mathf.Abs(hMove.m_vRawInput.x) < 0.1f && Mathf.Abs(hMove.m_vRawInput.y) < 0.1f)
			{
				this.m_bRequireNoInput = false;
			}
			else
			{
				if (this.m_fInputBlockRemainingTime > 0f)
				{
					this.m_fRequireNoInputTimer = 0f;
				}
				else
				{
					this.m_fRequireNoInputTimer += fDeltaTime;
				}
				hMove.m_vRawInput *= Mathf.Clamp01(interactShared.postInteractInputFadeCurve.Evaluate(this.m_fRequireNoInputTimer));
				if (this.m_fRequireNoInputTimer > interactShared.postInteractInputFadeTime)
				{
					this.m_bRequireNoInput = false;
					this.m_bPostDoorInteract = false;
				}
			}
		}
		if (hMove.m_vRawInput.sqrMagnitude < 0.01f)
		{
			hMove.m_vInput = hMove.m_vRawInput;
			return;
		}
		hMove.Lerp(fSmoothDeltaTime * loreleiSettings.walkInputLerp);
		if (hMove.magnitude > 1f)
		{
			hMove.Normalize();
		}
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00097494 File Offset: 0x00095694
	public void OnCameraSnap(bool bSnapInputForward)
	{
		if (bSnapInputForward)
		{
			this.m_bSmoothCameraForward = false;
			this.m_vSmoothCameraForwardInput = Vector2.zero;
			this.m_fTimeSinceSmoothCameraForwardEnded = float.MaxValue;
			return;
		}
		this.m_bSmoothCameraForward = true;
		this.m_vSmoothCameraForwardInput = this.m_hLoreleiInput.m_hMove.m_vRawInput;
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x000974D4 File Offset: 0x000956D4
	public bool DoGroundRaycast(Vector3 vRayOrigin, float fMaxDistance, out bool bIsSolidGround)
	{
		bool flag = false;
		bIsSolidGround = false;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		this.m_hGroundCheckRay.direction = Vector3.down;
		this.m_hGroundCheckRay.origin = vRayOrigin;
		if (Physics.Raycast(this.m_hGroundCheckRay, out this.m_hGroundRaycastHit, fMaxDistance, gameplaySettings.groundLayers.value))
		{
			flag = true;
			bIsSolidGround = FuzzyLogic.IsSolidGround(this.m_hGroundRaycastHit.collider);
		}
		return flag;
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x0009753C File Offset: 0x0009573C
	private void OnWalkTurnBegin(float fTurnAngle)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		this.m_bWalkTurnIsLeft = fTurnAngle < 0f;
		if (this.m_bWalkTurnIsLeft)
		{
			this.m_fWalkTurnLeftAngle = Mathf.Clamp(fTurnAngle, -179f, -loreleiSettings.walkTurnFromIdleAngleThreshold);
			this.m_vWalkTurnTargetDir = Quaternion.Euler(0f, this.m_fWalkTurnLeftAngle, 0f) * this.m_vWalkTurnBeginDir;
		}
		else
		{
			this.m_fWalkTurnRightAngle = Mathf.Clamp(fTurnAngle, loreleiSettings.walkTurnFromIdleAngleThreshold, 179f);
			this.m_vWalkTurnTargetDir = Quaternion.Euler(0f, this.m_fWalkTurnRightAngle, 0f) * this.m_vWalkTurnBeginDir;
		}
		float num = (Mathf.Abs(fTurnAngle) - loreleiSettings.walkTurnFromIdleAngleThreshold) / (180f - loreleiSettings.walkTurnFromIdleAngleThreshold);
		this.m_fWalkTurnDuration = Mathf.Lerp(0.2f, 0.33f, num);
		AnimatorStateInfo currentAnimatorStateInfo = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
		if (this.m_bWalkTurnIsLeft)
		{
			if (!currentAnimatorStateInfo.IsName("WalkTurnLeft") && !currentAnimatorStateInfo.IsName("WalkTurnStopLeft"))
			{
				this.m_fCurrentAnimWalkTurnLeftAngle = this.m_fWalkTurnLeftAngle;
				return;
			}
		}
		else if (!currentAnimatorStateInfo.IsName("WalkTurnRight") && !currentAnimatorStateInfo.IsName("WalkTurnStopRight"))
		{
			this.m_fCurrentAnimWalkTurnRightAngle = this.m_fWalkTurnRightAngle;
		}
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x0009767C File Offset: 0x0009587C
	private void CheckWalkTurnComplete()
	{
		if (this.m_fCurrentWalkValue >= 0.1f && !this.IsStrafeInProgress() && !this.m_bWalkTurnStopInProgress && (!this.m_bNeedsToPee || this.m_fNeedsToPeeAnimationDelay > 0f) && this.m_bWalkTurnInProgress && this.m_fTimeSinceWalkTurnBegin > this.m_fWalkTurnDuration)
		{
			if (this.m_fLastFrameTranslateVelocity > 0.1f || !this.IsInWalkTurnAnimation())
			{
				this.m_bWalkTurnComplete = true;
				this.m_bWalkTurnStopPending = false;
				return;
			}
			this.m_fTimeSinceWalkTurnStop = 0f;
			this.m_bWalkTurnStopPending = false;
			this.m_bWalkTurnStopInProgress = true;
			this.m_hAnimator.CrossFadeInFixedTime(this.m_bWalkTurnIsLeft ? "WalkTurnStopLeft" : "WalkTurnStopRight", 0.2f, 0, 0.2f);
		}
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x00097744 File Offset: 0x00095944
	private bool IsInWalkTurnAnimation()
	{
		AnimatorStateInfo currentAnimatorStateInfo = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
		return currentAnimatorStateInfo.IsName("WalkTurnLeft") || currentAnimatorStateInfo.IsName("WalkTurnStopLeft") || currentAnimatorStateInfo.IsName("WalkTurnRight") || currentAnimatorStateInfo.IsName("WalkTurnStopRight");
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00097798 File Offset: 0x00095998
	public void UpdateMovement(float fDeltaTime, float fSmoothDeltaTime)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		this.m_fCurrentWalkValue = this.m_hLoreleiInput.m_hMove.magnitude;
		if (this.IsInAimMode())
		{
			switch (this.m_nFirstPersonMode)
			{
			case LaserAim.FirstPersonMode.LookAround:
			case LaserAim.FirstPersonMode.RailAndZoom:
				this.m_fCurrentWalkValue = 0f;
				break;
			case LaserAim.FirstPersonMode.StrafeAndTurn:
				this.m_fCurrentWalkValue = this.m_hLoreleiInput.m_hMove.GetAsXZ(true, false).magnitude;
				break;
			}
		}
		this.m_fTargetSlopeAngle = 0f;
		if ((this.m_hCharacterController.collisionFlags & CollisionFlags.Sides) != CollisionFlags.None)
		{
			this.m_fSlidingAgainstWallTimer += fDeltaTime;
		}
		else
		{
			this.m_fSlidingAgainstWallTimer = 0f;
		}
		Vector3 vector = this.m_vPos + this.m_hTransform.forward * 0.04f + Vector3.up * 0.2f;
		if (this.IsStrafeInProgress())
		{
			vector = this.m_vPos + this.m_vLastStrafeDirection * 0.04f + Vector3.up * 0.2f;
		}
		bool flag;
		if (this.DoGroundRaycast(vector, 0.4f, out flag))
		{
			float y = this.m_hGroundRaycastHit.point.y;
			if (Mathf.Abs(y - this.m_vPos.y) > 0.01f)
			{
				this.m_fTargetSlopeAngle = Mathf.Atan(Mathf.Abs(y - this.m_vPos.y) / 0.04f) * 57.29578f;
				this.m_fTargetSlopeAngle *= Mathf.Sign(y - this.m_vPos.y);
			}
			this.m_fTargetWalkSlopeScaler = 1f - Mathf.Clamp01(Mathf.Abs(this.m_fTargetSlopeAngle) / 45f) * loreleiSettings.walkSlopeMaxSlowdown;
		}
		this.m_fCurrentSlopeAngle = Mathf.Lerp(this.m_fCurrentSlopeAngle, this.m_fTargetSlopeAngle, fSmoothDeltaTime * 8f);
		this.m_fCurrentWalkSlopeScaler = Mathf.Lerp(this.m_fCurrentWalkSlopeScaler, this.m_fTargetWalkSlopeScaler, fSmoothDeltaTime * 8f);
		this.m_fTurnDeltaAngle = 0f;
		this.m_vPrevWalkDir = this.m_vCurrentWalkDir;
		this.m_vLastFrameRequestedMoveDelta = Vector3.zero;
		Vector3 movementCameraForwardDirection = this.GetMovementCameraForwardDirection();
		if (this.m_bSmoothCameraForward)
		{
			this.m_vMovementCameraForwardXZ = Vector3.Slerp(this.m_vMovementCameraForwardXZ, movementCameraForwardDirection, fSmoothDeltaTime * gameplaySettings.gameCameraForwardLerp);
			if (this.m_hLoreleiInput.m_hMove.magnitude < 0.1f || Vector2.Angle(this.m_vSmoothCameraForwardInput, this.m_hLoreleiInput.m_hMove.m_vRawInput) > 10f)
			{
				this.m_bSmoothCameraForward = false;
				this.m_fTimeSinceSmoothCameraForwardEnded = 0f;
			}
		}
		else
		{
			this.m_fTimeSinceSmoothCameraForwardEnded += fDeltaTime;
			float num = Mathf.Lerp(gameplaySettings.gameCameraForwardLerp, 60f, this.m_fTimeSinceSmoothCameraForwardEnded * 0.2f);
			this.m_vMovementCameraForwardXZ = Vector3.Slerp(this.m_vMovementCameraForwardXZ, movementCameraForwardDirection, Mathf.Clamp01(fSmoothDeltaTime * num));
		}
		if (this.m_bNeedsToPee)
		{
			this.m_fNeedsToPeeAnimationDelay -= fDeltaTime;
			if (this.m_fNeedsToPeeAnimationDelay < 0f && this.m_fLastFrameTranslateVelocity < 0.1f)
			{
				AnimatorStateInfo currentAnimatorStateInfo = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
				if (!this.m_bNeedsToPeeAnimationRequested)
				{
					this.m_bNeedsToPeeAnimationRequested = true;
					this.m_hAnimator.CrossFadeInFixedTime("NeedToPee", 0.1f);
					loreleiSettings.needToPeeSound.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(this.m_vPos), 0f, 1f, null, 0f, 0f);
				}
				else if (currentAnimatorStateInfo.IsName("WalkIdle") && !this.m_hAnimator.IsInTransition(0))
				{
					this.m_bNeedsToPeeAnimationRequested = false;
					this.m_fNeedsToPeeAnimationDelay = this.m_fNeedsToPeeAnimationLastDelay - loreleiSettings.needToPeeRandomDecrease.GetRandom();
					this.m_fNeedsToPeeAnimationDelay = Mathf.Max(this.m_fNeedsToPeeAnimationDelay, loreleiSettings.needToPeeRandomMinTime.GetRandom());
					this.m_fNeedsToPeeAnimationLastDelay = this.m_fNeedsToPeeAnimationDelay;
				}
			}
		}
		this.m_fTimeSinceWalkTurnStop += fDeltaTime;
		if (!this.m_bWalkTurnSlowDown)
		{
			this.m_fTimeSinceWalkTurnBegin += fDeltaTime;
		}
		if (this.m_bWalkTurnStopInProgress && this.m_fTimeSinceWalkTurnStop > 0.3f)
		{
			this.m_bWalkTurnStopInProgress = false;
		}
		bool flag2 = this.IsTankControlInProgress();
		bool flag3 = flag2 && this.IsTankTurnInProgress();
		bool flag4 = !flag2 && this.ApplySlidePrevention(fDeltaTime, fSmoothDeltaTime);
		bool flag5 = MazeManLogic.IsInitiated && MazeManLogic.Instance.IsMazeManMovementBlock();
		if ((this.m_fCurrentWalkValue >= 0.1f || flag3) && !this.IsStrafeInProgress() && !flag4 && !flag5 && !this.m_bWalkTurnStopInProgress && !this.m_bWalkTurnFinishRequest && (!this.m_bNeedsToPee || this.m_fNeedsToPeeAnimationDelay > 0f))
		{
			this.m_bWalkStopSlowDown = false;
			Vector3 normalized = this.m_hLoreleiInput.m_hMove.GetAsXZ(false, false).normalized;
			if (!flag2)
			{
				this.m_vTargetWalkDir = Quaternion.LookRotation(this.m_vMovementCameraForwardXZ, Vector3.up) * normalized;
				this.m_fTurnDeltaAngle = Vector3.SignedAngle(this.m_vCurrentWalkDir, this.m_vTargetWalkDir, Vector3.up);
				if (this.m_fLastFrameTranslateVelocity < 0.1f || Mathf.Abs(this.m_fTurnDeltaAngle) > loreleiSettings.walkTurnWhenMovingAngleThreshold)
				{
					if (Mathf.Abs(this.m_fTurnDeltaAngle) > loreleiSettings.walkTurnFromIdleAngleThreshold)
					{
						if (!this.m_bWalkTurnInProgress || this.m_fTimeSinceWalkTurnBegin > this.m_fWalkTurnDuration)
						{
							this.m_bWalkTurnComplete = false;
							this.m_bWalkTurnInProgress = true;
							this.m_bWalkTurnStopPending = true;
							this.m_fTimeSinceWalkTurnBegin = 0f;
							this.m_vWalkTurnBeginDir = this.m_vCurrentWalkDir;
							this.OnWalkTurnBegin(this.m_fTurnDeltaAngle);
							if (this.m_bSlidePreventionWalkStop || this.m_fLastFrameTranslateVelocity < 0.1f)
							{
								this.m_bWalkTurnSlowDown = false;
								this.m_hAnimator.CrossFadeInFixedTime(this.m_bWalkTurnIsLeft ? "WalkTurnLeft" : "WalkTurnRight", 0.1f);
							}
							else
							{
								this.m_bWalkTurnSlowDown = true;
							}
						}
					}
					else if (this.m_bWalkTurnComplete)
					{
						this.m_bWalkTurnInProgress = false;
					}
				}
				if (this.m_bWalkTurnSlowDown && this.m_fTurnWalkScaler > 0f)
				{
					this.m_fTurnWalkScaler = Mathf.Clamp01(this.m_fTurnWalkScaler - fDeltaTime * 1f / Mathf.Max(0.15f, Mathf.Epsilon));
				}
				else if (this.m_bWalkTurnInProgress && this.m_fTimeSinceWalkTurnBegin <= loreleiSettings.walkTurnStopDuration)
				{
					if (this.m_bWalkTurnSlowDown)
					{
						this.m_bWalkTurnSlowDown = false;
						if ((this.m_bWalkTurnIsLeft && this.m_fTurnDeltaAngle < this.m_fWalkTurnLeftAngle) || (!this.m_bWalkTurnIsLeft && this.m_fTurnDeltaAngle > this.m_fWalkTurnRightAngle))
						{
							this.OnWalkTurnBegin(this.m_fTurnDeltaAngle);
						}
						this.m_hAnimator.CrossFadeInFixedTime(this.m_bWalkTurnIsLeft ? "WalkTurnLeft" : "WalkTurnRight", 0.1f);
					}
					this.m_fTurnWalkScaler = 0f;
				}
				else
				{
					this.m_fTurnWalkScaler = Mathf.Clamp01(this.m_fTurnWalkScaler + fDeltaTime * 1f / Mathf.Max(loreleiSettings.walkTurnStopResumeTime, Mathf.Epsilon));
				}
			}
			else
			{
				Vector3 vector2 = new Vector3(this.m_hLoreleiInput.m_hMove.m_vRawInput.x, 0f, this.m_hLoreleiInput.m_hMove.m_vRawInput.y);
				float num2 = Mathf.Clamp01((vector2.magnitude - 0.1f) / 0.9f);
				float num3 = Vector3.SignedAngle(Vector3.forward, vector2.normalized, Vector3.up);
				if (num2 > 0f)
				{
					this.m_fTimeSinceTankControlInput = 0f;
				}
				else
				{
					this.m_fTimeSinceTankControlInput += fDeltaTime;
				}
				float num4 = 0f;
				if (this.m_nTankControlAction == Lorelei.TANKACTION.None)
				{
					this.m_fTimeSinceTankTurnBegin = 0f;
					this.m_fTankControlTargetRotation = this.m_fTankControlCurrentRotation;
					if (Mathf.Abs(num3) < 70f)
					{
						this.m_nTankControlAction = Lorelei.TANKACTION.Forward;
					}
					else if (Mathf.Abs(num3) > 135f)
					{
						this.m_nTankControlAction = Lorelei.TANKACTION.Backwards;
					}
					else
					{
						this.m_nTankControlAction = Lorelei.TANKACTION.Turn;
					}
				}
				float num5 = loreleiSettings.tankControlRotateMinSpeed;
				float num6 = loreleiSettings.tankControlRotateMaxSpeed;
				if (this.m_nFirstPersonMode == LaserAim.FirstPersonMode.TankControl)
				{
					num5 = 0f;
					num6 = loreleiSettings.tankControlFirstPersonRotateSpeed;
				}
				else
				{
					Lorelei.TANKACTION nTankControlAction = this.m_nTankControlAction;
					if (nTankControlAction - Lorelei.TANKACTION.Forward <= 1)
					{
						num5 = loreleiSettings.tankControlWalkRotateMinSpeed;
						num6 = loreleiSettings.tankControlWalkRotateMaxSpeed;
					}
				}
				switch (this.m_nTankControlAction)
				{
				case Lorelei.TANKACTION.Forward:
					this.m_fTimeSinceTankControlTurnComplete += fDeltaTime;
					if (Mathf.Abs(num3) > 135f)
					{
						this.m_fTankControlTargetWalkScaler = Mathf.Lerp(this.m_fTankControlTargetWalkScaler, 0f, fDeltaTime * 16f);
						if (this.m_fLastFrameTranslateVelocity < 0.1f)
						{
							this.m_nTankControlAction = Lorelei.TANKACTION.Backwards;
						}
					}
					else if (Mathf.Abs(num3) > 89f)
					{
						this.m_nTankControlAction = Lorelei.TANKACTION.None;
					}
					else
					{
						float num7 = Mathf.Clamp(num3, -90f, 90f);
						if (Mathf.Abs(num7) >= loreleiSettings.tankControlWalkStraightAngle)
						{
							float num8 = num2;
							if (num7 > 0f)
							{
								num8 *= Mathf.Clamp01((num7 - loreleiSettings.tankControlWalkStraightAngle) / (90f - loreleiSettings.tankControlWalkStraightAngle));
							}
							else
							{
								num8 *= Mathf.Clamp((num7 + loreleiSettings.tankControlWalkStraightAngle) / (90f - loreleiSettings.tankControlWalkStraightAngle), -1f, 0f);
							}
							if (Mathf.Abs(num8) > 0f)
							{
								num4 = Mathf.Lerp(num5, num6, Mathf.Abs(num8)) * Mathf.Sign(num8);
							}
						}
						float num9 = Mathf.Clamp01((Mathf.Abs(num3) - 75f) / 20f);
						this.m_fTankControlTargetWalkScaler = ((num2 > 0f) ? (1f - num9) : 0f);
					}
					break;
				case Lorelei.TANKACTION.Backwards:
					this.m_fTimeSinceTankControlTurnComplete += fDeltaTime;
					if (Mathf.Abs(num3) < 70f)
					{
						this.m_fTankControlTargetWalkScaler = Mathf.Lerp(this.m_fTankControlTargetWalkScaler, 0f, fDeltaTime * 16f);
						if (this.m_fLastFrameTranslateVelocity < 0.1f)
						{
							this.m_nTankControlAction = Lorelei.TANKACTION.Forward;
						}
					}
					else if (Mathf.Abs(num3) < 91f)
					{
						this.m_nTankControlAction = Lorelei.TANKACTION.None;
					}
					else
					{
						float num10 = Mathf.Clamp((180f - Mathf.Abs(num3)) * Mathf.Sign(num3), -90f, 90f);
						if (Mathf.Abs(num10) >= loreleiSettings.tankControlWalkStraightAngle)
						{
							float num11 = num2;
							if (num10 > 0f)
							{
								num11 *= Mathf.Clamp01((num10 - loreleiSettings.tankControlWalkStraightAngle) / (90f - loreleiSettings.tankControlWalkStraightAngle));
							}
							else
							{
								num11 *= Mathf.Clamp((num10 + loreleiSettings.tankControlWalkStraightAngle) / (90f - loreleiSettings.tankControlWalkStraightAngle), -1f, 0f);
							}
							if (Mathf.Abs(num11) > 0f)
							{
								num4 = Mathf.Lerp(num5, num6, Mathf.Abs(num11)) * Mathf.Sign(num11);
							}
						}
						float num12 = Mathf.Clamp01((Mathf.Abs(num10) - 75f) / 20f);
						this.m_fTankControlTargetWalkScaler = ((num2 > 0f) ? (-1f + num12) : 0f);
					}
					break;
				case Lorelei.TANKACTION.Turn:
					if (Mathf.Abs(this.m_fTankControlRotateSpeed) > 0f)
					{
						this.m_fTimeSinceTankTurnBegin += fDeltaTime;
					}
					this.m_fTankControlTargetWalkScaler = 0f;
					this.m_fTimeSinceTankControlTurnComplete = 0f;
					if (Mathf.Abs(num3) < 70f && vector2.z > 0.5f)
					{
						if (this.m_fLastFrameTranslateVelocity < 0.1f && this.m_nTankControlSlowDown == Lorelei.TANKTURNSLOWDOWN.None)
						{
							this.m_nTankControlAction = Lorelei.TANKACTION.Forward;
						}
					}
					else if (Mathf.Abs(num3) > 135f && vector2.z < -0.5f)
					{
						if (this.m_fLastFrameTranslateVelocity < 0.1f && this.m_nTankControlSlowDown == Lorelei.TANKTURNSLOWDOWN.None)
						{
							this.m_nTankControlAction = Lorelei.TANKACTION.Backwards;
						}
					}
					else
					{
						float num13 = num2 * Mathf.Sign(vector2.x);
						if (Mathf.Abs(num13) > 0f)
						{
							num4 = Mathf.Lerp(num5, num6, Mathf.Abs(num13)) * Mathf.Sign(num13);
						}
					}
					break;
				}
				AnimatorStateInfo currentAnimatorStateInfo2 = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
				switch (this.m_nTankControlSlowDown)
				{
				case Lorelei.TANKTURNSLOWDOWN.None:
					if (this.m_nTankControlAction == Lorelei.TANKACTION.Turn && Mathf.Abs(this.m_fTankControlRotateSpeed) > 1f && this.m_fTimeSinceTankControlInput > 0f)
					{
						this.m_nTankControlSlowDown = Lorelei.TANKTURNSLOWDOWN.Pending;
					}
					else
					{
						this.m_fTankControlRotateSpeed = SGHelpers.Interpolation.LerpWithMaxDelta(this.m_fTankControlRotateSpeed, num4, fDeltaTime * loreleiSettings.tankControlRotateSpeedLerp, loreleiSettings.tankControlRotateSpeedMaxDelta);
					}
					break;
				case Lorelei.TANKTURNSLOWDOWN.Pending:
				{
					float num14 = ((this.m_nFirstPersonMode == LaserAim.FirstPersonMode.TankControl) ? loreleiSettings.tankTurnFirstPersonMinDuration : loreleiSettings.tankTurnMinDuration);
					if (this.m_fTimeSinceTankTurnBegin < num14)
					{
						if (Mathf.Abs(this.m_fTankControlRotateSpeed) < loreleiSettings.tankControlRotateMinSpeed)
						{
							this.m_fTankControlRotateSpeed = SGHelpers.Interpolation.LerpWithMaxDelta(this.m_fTankControlRotateSpeed, loreleiSettings.tankControlRotateMinSpeed * Mathf.Sign(this.m_fTankControlRotateSpeed), fDeltaTime * loreleiSettings.tankControlRotateSpeedLerp, loreleiSettings.tankControlRotateSpeedMaxDelta);
						}
					}
					else
					{
						float num15 = currentAnimatorStateInfo2.normalizedTime - (float)((int)currentAnimatorStateInfo2.normalizedTime);
						if ((!this.m_hAnimator.IsInTransition(0) && !currentAnimatorStateInfo2.IsName("TankTurn")) || loreleiSettings.tankTurnStopSpan01.IsWithinNormalized(num15, true) || loreleiSettings.tankTurnStopSpan02.IsWithinNormalized(num15, true))
						{
							this.m_fSmoothedMoveInputMagnitude = 0f;
							this.m_nTankControlSlowDown = Lorelei.TANKTURNSLOWDOWN.InProgress;
						}
					}
					break;
				}
				case Lorelei.TANKTURNSLOWDOWN.InProgress:
					this.m_fTankControlRotateSpeed = SGHelpers.Interpolation.LerpWithMaxDelta(this.m_fTankControlRotateSpeed, 0f, fDeltaTime * loreleiSettings.tankControlRotateSpeedLerp, loreleiSettings.tankControlRotateSpeedMaxDelta);
					if (Mathf.Abs(this.m_fTankControlTargetRotation - this.m_fTankControlCurrentRotation) < 0.5f)
					{
						this.m_fTankControlRotateSpeed = 0f;
						this.m_fTimeSinceTankTurnBegin = 0f;
						this.m_fSmoothedMoveInputMagnitude = 0f;
						this.m_nTankControlSlowDown = Lorelei.TANKTURNSLOWDOWN.None;
						this.m_fTankControlTargetRotation = this.m_fTankControlCurrentRotation;
					}
					break;
				}
				if (this.m_nTankControlAction != Lorelei.TANKACTION.None)
				{
					this.m_fTankControlTargetRotation += this.m_fTankControlRotateSpeed * fDeltaTime;
				}
				float num16 = this.m_fTankControlTargetRotation - this.m_fTankControlCurrentRotation;
				if (this.m_nTankControlSlowDown == Lorelei.TANKTURNSLOWDOWN.InProgress && Mathf.Abs(num16) < 0.5f && this.m_fTimeSinceTankControlInput > 0.1f)
				{
					this.m_fTimeSinceTankTurnBegin = 0f;
					this.m_fTankControlTargetRotation = this.m_fTankControlCurrentRotation;
				}
				else
				{
					this.m_fTankControlCurrentRotation += num16;
				}
				this.m_fTankControlCurrentWalkScaler = Mathf.Lerp(this.m_fTankControlCurrentWalkScaler, this.m_fTankControlTargetWalkScaler * Mathf.Clamp01(this.m_fTimeSinceTankControlTurnComplete / 0.3f), fSmoothDeltaTime * 12f);
				this.m_vCurrentWalkDir = Quaternion.Euler(0f, this.m_fTankControlCurrentRotation, 0f) * this.m_vTankControlInitialDirection;
			}
			float num17 = Mathf.Max(this.m_fCurrentWalkValue * loreleiSettings.walkSpeed, loreleiSettings.walkMinSpeed);
			if (this.m_nRunningQuota > 0 || this.m_fRunCoolDown > 0f)
			{
				if (this.m_nRunningQuota == 0)
				{
					this.m_fRunCoolDown -= fDeltaTime * Mathf.Lerp(1.7f, 0.04f, this.m_fRunCoolDown);
					this.m_fRunCoolDown = Mathf.Max(this.m_fRunCoolDown, 0f);
				}
				bool flag6 = Mathf.Abs(this.m_fTargetSlopeAngle) > 10f;
				if (this.m_fCurrentWalkValue < loreleiSettings.runInputThreshold || flag6 || this.m_nTankControlAction == Lorelei.TANKACTION.Backwards || (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning()))
				{
					this.m_fCurrentRunValue = 0f;
					if (flag6 || this.m_nTankControlAction == Lorelei.TANKACTION.Backwards || (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning()))
					{
						this.m_nRequiredStepsBeforeRunning = loreleiSettings.runRequiredStepsBeforeAcc;
					}
				}
				else
				{
					this.m_fCurrentRunValue = Mathf.Lerp(this.m_fCurrentRunValue, (this.m_nRequiredStepsBeforeRunning > 0) ? 0f : 1f, fSmoothDeltaTime * loreleiSettings.runSpeedLerp);
				}
				if (this.m_fCurrentWalkValue >= loreleiSettings.runInputThreshold)
				{
					num17 = Mathf.Lerp(loreleiSettings.walkSpeed, loreleiSettings.runSpeed, this.m_fCurrentRunValue * this.m_fRunCoolDown);
				}
				else
				{
					num17 = this.m_fCurrentWalkValue / Mathf.Max(Mathf.Epsilon, loreleiSettings.runInputThreshold) * loreleiSettings.walkSpeed;
				}
				num17 = Mathf.Max(num17, loreleiSettings.walkMinSpeed);
			}
			this.m_fCurrentMoveSpeed = Mathf.Lerp(this.m_fCurrentMoveSpeed, num17, fSmoothDeltaTime * 8f);
			float num18 = this.m_fCurrentMoveSpeed * this.m_fTurnWalkScaler * this.m_fCurrentWalkSlopeScaler;
			if (flag2)
			{
				num18 *= this.m_fTankControlCurrentWalkScaler;
			}
			Vector3 vector3 = this.m_vCurrentWalkDir * num18 * fSmoothDeltaTime;
			this.ApplyMovement(fSmoothDeltaTime, vector3);
			Vector3 vector4 = this.m_vPos - this.m_vPrevPos;
			float num19 = ((fSmoothDeltaTime > 0f) ? (vector4.magnitude / fSmoothDeltaTime) : 0f);
			if (num19 > loreleiSettings.runSpeed * 0.8f)
			{
				this.m_fTimeSinceRunning = 0f;
			}
			if (!this.IsHidden())
			{
				this.m_fPostWalkSlideSpeed = num19;
				if (flag2)
				{
					this.m_fPostWalkSlideSpeed *= this.m_fTankControlCurrentWalkScaler;
				}
				float num20 = Mathf.Abs(this.m_fPostWalkSlideSpeed);
				if (num20 < loreleiSettings.walkSpeed)
				{
					float num21 = num20 / loreleiSettings.walkSpeed;
					this.m_fPostWalkSlideTotalTime = (this.m_fPostWalkSlideRemainingTime = loreleiSettings.walkStopDuration * num21);
				}
				else
				{
					float num22 = Mathf.Clamp01((num20 - loreleiSettings.walkSpeed) / Mathf.Max(loreleiSettings.runSpeed - loreleiSettings.walkSpeed, Mathf.Epsilon));
					this.m_fPostWalkSlideTotalTime = (this.m_fPostWalkSlideRemainingTime = Mathf.Lerp(loreleiSettings.walkStopDuration, loreleiSettings.runStopDuration, num22));
				}
			}
			else
			{
				this.m_fPostWalkSlideSpeed = 0f;
				this.m_fPostWalkSlideTotalTime = 0f;
				this.m_fPostWalkSlideRemainingTime = 0f;
			}
			if (this.m_bWalkTurnInProgress && this.m_fTimeSinceWalkTurnBegin <= this.m_fWalkTurnDuration)
			{
				float num23 = loreleiSettings.walkTurnRotation.Evaluate(this.m_fTimeSinceWalkTurnBegin / this.m_fWalkTurnDuration);
				this.m_vCurrentWalkDir = Vector3.Slerp(this.m_vWalkTurnBeginDir, this.m_vWalkTurnTargetDir, num23).normalized;
			}
			else if (!flag2)
			{
				if (loreleiSettings.movementDirectionSmoothing)
				{
					float num24 = Mathf.Clamp01((this.m_fLastFrameTranslateVelocity - loreleiSettings.walkSpeed) / (loreleiSettings.runSpeed - loreleiSettings.walkSpeed));
					float num25 = Mathf.Lerp(loreleiSettings.movementDirectionWalkAngleSpeed, loreleiSettings.movementDirectionRunAngleSpeed, num24);
					float num26 = Mathf.Lerp(12f, loreleiSettings.movementDirectionLerp, Mathf.Clamp01(this.m_fTimeSinceSlidePrevention / 0.3f));
					this.m_vCurrentWalkDir = SGVector3Helpers.SlerpWithMaxAngle(Vector3.zero, this.m_vCurrentWalkDir, this.m_vTargetWalkDir, fSmoothDeltaTime * num26, fSmoothDeltaTime * num25).normalized;
				}
				else
				{
					float num27 = Mathf.Lerp(loreleiSettings.walkRotationMinLerp, loreleiSettings.walkRotationMaxLerp, this.m_fLastFrameTranslateVelocity / loreleiSettings.walkSpeed);
					this.m_vCurrentWalkDir = SGVector3Helpers.SlerpWithMaxAngle(Vector3.zero, this.m_vCurrentWalkDir, this.m_vTargetWalkDir, fSmoothDeltaTime * num27, fSmoothDeltaTime * loreleiSettings.walkRotationMaxAnglePerSec).normalized;
				}
			}
			this.m_hTransform.localRotation = Quaternion.LookRotation(this.m_vCurrentWalkDir);
		}
		else
		{
			if (Mathf.Abs(this.m_hLoreleiInput.m_hMove.m_vRawInput.x) < 0.1f && Mathf.Abs(this.m_hLoreleiInput.m_hMove.m_vRawInput.y) < 0.1f)
			{
				this.m_nRequiredStepsBeforeRunning = loreleiSettings.runRequiredStepsBeforeAcc;
			}
			if (this.m_nRunningQuota == 0)
			{
				this.m_fRunCoolDown -= fDeltaTime * 2f;
				this.m_fRunCoolDown = Mathf.Max(this.m_fRunCoolDown, 0f);
			}
			if (this.m_bWalkTurnSlowDown)
			{
				this.m_bWalkTurnComplete = true;
				this.m_bWalkTurnSlowDown = false;
				this.m_bWalkTurnInProgress = false;
				this.m_bWalkTurnStopPending = false;
			}
			if (this.m_bWalkTurnStopPending && this.m_fTimeSinceWalkTurnBegin > 0.2f)
			{
				this.m_fTimeSinceWalkTurnStop = 0f;
				this.m_bWalkTurnStopPending = false;
				this.m_bWalkTurnStopInProgress = true;
				this.m_hAnimator.CrossFadeInFixedTime(this.m_bWalkTurnIsLeft ? "WalkTurnStopLeft" : "WalkTurnStopRight", 0.1f);
			}
			if (this.m_bWalkTurnInProgress && this.m_fTimeSinceWalkTurnBegin <= this.m_fWalkTurnDuration)
			{
				this.m_bWalkTurnFinishRequest = true;
				float num28 = loreleiSettings.walkTurnRotation.Evaluate(this.m_fTimeSinceWalkTurnBegin / this.m_fWalkTurnDuration);
				this.m_vCurrentWalkDir = Vector3.Slerp(this.m_vWalkTurnBeginDir, this.m_vWalkTurnTargetDir, num28).normalized;
				this.m_hTransform.localRotation = Quaternion.LookRotation(this.m_vCurrentWalkDir);
			}
			else
			{
				this.m_bWalkTurnComplete = true;
				this.m_bWalkTurnInProgress = false;
				this.m_bWalkTurnFinishRequest = false;
			}
			if (flag2 && (this.m_nTankControlAction == Lorelei.TANKACTION.Turn || this.m_fLastFrameTranslateVelocity < 0.1f))
			{
				this.ResetTankControl();
			}
			this.m_fTurnWalkScaler = 1f;
			this.m_fCurrentMoveSpeed = Mathf.Lerp(this.m_fCurrentMoveSpeed, 0f, fSmoothDeltaTime * 8f);
			Vector3 vector5 = Vector3.zero;
			if (!this.m_hLoreleiInput.IsAnalogInputAllowed() && this.m_fPostWalkSlideRemainingTime >= this.m_fPostWalkSlideTotalTime)
			{
				float num29 = 1f - Mathf.Clamp01((this.m_fInputBlockTotalTime - this.m_fInputBlockRemainingTime) / Mathf.Min(0.3f, this.m_fInputBlockTotalTime));
				if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning())
				{
					num29 = 0f;
					this.m_bInputBlockForceNoAdditive = true;
				}
				vector5 = this.m_vCurrentWalkDir * num29 * num29 * this.m_fPostWalkSlideSpeed * fSmoothDeltaTime;
				if (num29 <= 0f)
				{
					this.m_bWalkStopSlowDown = false;
					this.m_fPostWalkSlideSpeed = 0f;
					this.m_fPostWalkSlideRemainingTime = 0f;
					if (this.m_bInputBlockTurnPending)
					{
						this.m_bInputBlockTurnPending = false;
						this.m_vTargetWalkDir = this.m_vInputBlockTurnTargetDir;
						this.m_fTurnDeltaAngle = Vector3.SignedAngle(this.m_vCurrentWalkDir, this.m_vTargetWalkDir, Vector3.up);
						this.m_bWalkTurnComplete = false;
						this.m_bWalkTurnInProgress = true;
						this.m_bWalkTurnStopPending = true;
						this.m_fTimeSinceWalkTurnBegin = 0f;
						this.m_vWalkTurnBeginDir = this.m_vCurrentWalkDir;
						this.OnWalkTurnBegin(this.m_fTurnDeltaAngle);
						this.m_bWalkTurnSlowDown = false;
						this.m_hAnimator.CrossFadeInFixedTime(this.m_bWalkTurnIsLeft ? "WalkTurnLeft" : "WalkTurnRight", 0.1f);
					}
				}
			}
			else if (!this.IsStrafeInProgress() || this.m_hLoreleiInput.m_hMove.magnitude < 0.1f)
			{
				if (!this.m_bWalkStopSlowDown && this.m_fLastFrameTranslateVelocity < loreleiSettings.walkMinSpeed)
				{
					AnimatorStateInfo currentAnimatorStateInfo3 = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
					float num30 = currentAnimatorStateInfo3.normalizedTime - (float)((int)currentAnimatorStateInfo3.normalizedTime);
					if (loreleiSettings.walkAnimStopSpanLeftFoot.IsWithinNormalized(num30, true) || loreleiSettings.walkAnimStopSpanRightFoot.IsWithinNormalized(num30, true))
					{
						this.m_bWalkStopSlowDown = true;
					}
				}
				if (this.m_bWalkStopSlowDown || this.m_fLastFrameTranslateVelocity > loreleiSettings.walkMinSpeed)
				{
					this.m_fPostWalkSlideRemainingTime -= fDeltaTime;
					this.m_fPostWalkSlideRemainingTime = Mathf.Max(this.m_fPostWalkSlideRemainingTime, 0f);
				}
				float num31 = Mathf.Clamp01(this.m_fPostWalkSlideRemainingTime / Mathf.Max(this.m_fPostWalkSlideTotalTime, Mathf.Epsilon));
				vector5 = this.m_vCurrentWalkDir * num31 * num31 * this.m_fPostWalkSlideSpeed * fSmoothDeltaTime;
			}
			else
			{
				if (!this.m_bLastFrameStrafeInProgress)
				{
					this.OnStrafeBegin();
				}
				float num32 = Mathf.Abs(Vector3.SignedAngle(this.m_vStrafeBeginDirection, this.m_vLastStrafeDirection, Vector3.up));
				this.m_fStrafeSlowdownInterpolator = Mathf.Min(this.m_fStrafeSlowdownInterpolator, 1f - Mathf.Clamp01(num32 / 90f));
				float num33 = Mathf.Lerp(this.m_fPostWalkSlideTotalTime, loreleiSettings.strafeSlowdownTime, this.m_fStrafeSlowdownInterpolator);
				this.m_fPostWalkSlideRemainingTime -= fDeltaTime * (this.m_fPostWalkSlideTotalTime / Mathf.Max(num33, Mathf.Epsilon));
				this.m_fPostWalkSlideRemainingTime = Mathf.Max(this.m_fPostWalkSlideRemainingTime, 0f);
				float num34 = Mathf.Clamp01(this.m_fPostWalkSlideRemainingTime / Mathf.Max(this.m_fPostWalkSlideTotalTime, Mathf.Epsilon));
				vector5 = this.m_vCurrentWalkDir * num34 * Mathf.Max(0f, this.m_fPostWalkSlideSpeed - loreleiSettings.strafeSpeed) * fSmoothDeltaTime;
			}
			this.ApplyStrafe(fSmoothDeltaTime, ref vector5);
			this.ApplyMovement(fSmoothDeltaTime, vector5);
		}
		this.m_vLastFrameDeltaMove = this.m_vPos - this.m_vPrevPos;
		this.m_fLastFrameTranslateVelocity = ((fSmoothDeltaTime > 0f) ? (this.m_vLastFrameDeltaMove.magnitude / fSmoothDeltaTime) : 0f);
		this.m_fLastFrameRotationVelocity = ((fSmoothDeltaTime > 0f) ? (Vector3.SignedAngle(this.m_vPrevWalkDir, this.m_vCurrentWalkDir, Vector3.up) / fSmoothDeltaTime) : 0f);
		this.m_bLastFrameStrafeInProgress = this.IsStrafeInProgress();
		this.CheckWalkTurnComplete();
		if (this.m_fLastFrameTranslateVelocity > 0.01f)
		{
			this.m_fStandingStillTimer = 0f;
			return;
		}
		this.m_fStandingStillTimer += fDeltaTime;
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x0009906C File Offset: 0x0009726C
	public void OnIntroBegin()
	{
		if (this.m_hIntroInteract != null)
		{
			this.m_fCurrentSFXVolume = 0f;
			this.m_fCurrentMusicVolume = 0f;
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SFX, 0f, SGGameAudio.MixerModifier.None);
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Music, 0f, SGGameAudio.MixerModifier.None);
			BootScript instance = BootScript.Instance;
			float num;
			if (instance != null && instance.IsTitleScreenMusicFadeOutInProgress(out num))
			{
				this.m_fCurrentSubTrackVolume = 1f;
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, num, SGGameAudio.MixerModifier.None);
			}
			else
			{
				this.m_fCurrentSubTrackVolume = 0f;
				SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, 0f, SGGameAudio.MixerModifier.None);
			}
			if (this.m_hBuildNotesInteract != null)
			{
				this.SetPendingInteract(this.m_hBuildNotesInteract, true);
				return;
			}
			this.SetPendingInteract(this.m_hIntroInteract, true);
		}
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x0009913C File Offset: 0x0009733C
	public void UpdateAudio(float fDeltaTime, bool bInteractInProgress = false)
	{
		SGGameAudio gameAudio = SGFW.GameAudio;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (levelLogic.IsGameOverRequested())
		{
			return;
		}
		if (!this.m_bLaserDetectorsActivated)
		{
			this.m_bLaserDetectorsActivated = true;
			this.m_fLaserEyesFlickerTime = float.MaxValue;
			this.m_fLaserEyesFlickerDelay = loreleiSettings.laserEyesColorFlickerDelayEmptyMeter.GetRandom();
			this.m_fLaserDetectorReactDelay = loreleiSettings.laserEyesColorFlickerDelayEmptyMeter.GetRandom();
		}
		float num = this.m_fCurrentSFXVolume;
		float num2 = 1f;
		bool flag = this.IsInAimMode() && this.m_hFirstPersonLookAroundProp != null;
		bool flag2 = this.IsContemplateInProgress();
		object obj = ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning();
		if (flag2)
		{
			this.m_fTimeSinceContemplate = 0f;
		}
		else
		{
			this.m_fTimeSinceContemplate += fDeltaTime;
		}
		if (bInteractInProgress || flag2 || levelLogic.IsPuzzleViewActive() || flag)
		{
			if (flag2)
			{
				if (bInteractInProgress && InteractHandler.Instance.GetActiveInteract() == this.m_hContemplateInteract)
				{
					this.m_fContemplateSoundEffectVolume = InteractHandler.Instance.GetActiveDialogSoundEffectVolume();
				}
				num2 = this.m_fContemplateSoundEffectVolume;
			}
			else if (levelLogic.IsPuzzleViewActive())
			{
				num2 = levelLogic.GetActivePuzzleView().GetSoundEffectVolume();
			}
			else if (flag)
			{
				num2 = this.m_hFirstPersonLookAroundProp.GetSoundEffectVolume();
			}
			else
			{
				num2 = InteractHandler.Instance.GetActiveDialogSoundEffectVolume();
			}
			num2 = audioSettings.mixerChannelLinearVolumeFalloff.Evaluate(num2);
		}
		object obj2 = obj;
		if (obj2 != null)
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, 0.01f, 0.01f, ref num, num2, 0.001f);
		}
		else if (flag2 || this.m_fTimeSinceContemplate < audioSettings.sfxContemplateFadeInTime)
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.sfxContemplateFadeOutTime, audioSettings.sfxContemplateFadeInTime, ref num, num2, 0.001f);
		}
		else
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.sfxInteractFadeOutTime, audioSettings.sfxInteractFadeInTime, ref num, num2, 0.001f);
		}
		if (!bInteractInProgress && this.m_fTimeSinceGameOverRespawn < audioSettings.respawnSFXFadeTime)
		{
			num = Mathf.Clamp01(this.m_fTimeSinceGameOverRespawn / Mathf.Max(Mathf.Epsilon, audioSettings.respawnSFXFadeTime));
		}
		this.m_fCurrentSFXVolume = Mathf.Clamp01(num);
		gameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SFX, this.m_fCurrentSFXVolume, SGGameAudio.MixerModifier.None);
		float fCurrentMusicVolume = this.m_fCurrentMusicVolume;
		float num3 = 1f;
		if (bInteractInProgress || flag2 || levelLogic.IsPuzzleViewActive() || flag)
		{
			if (flag2)
			{
				if (bInteractInProgress && InteractHandler.Instance.GetActiveInteract() == this.m_hContemplateInteract)
				{
					this.m_fContemplateMusicVolume = InteractHandler.Instance.GetActiveDialogMusicVolume();
				}
				num3 = this.m_fContemplateMusicVolume;
			}
			else if (levelLogic.IsPuzzleViewActive())
			{
				num3 = levelLogic.GetActivePuzzleView().GetMusicVolume();
			}
			else if (flag)
			{
				num3 = this.m_hFirstPersonLookAroundProp.GetMusicVolume();
			}
			else
			{
				num3 = InteractHandler.Instance.GetActiveDialogMusicVolume();
			}
			num3 = audioSettings.mixerChannelLinearVolumeFalloff.Evaluate(num3);
		}
		if (obj2 != null)
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, 0.01f, 0.01f, ref fCurrentMusicVolume, num3, 0.001f);
		}
		else if (flag2 || this.m_fTimeSinceContemplate < audioSettings.musicContemplateFadeInTime)
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.musicContemplateFadeOutTime, audioSettings.musicContemplateFadeInTime, ref fCurrentMusicVolume, num3, 0.001f);
		}
		else
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.musicInteractFadeOutTime, audioSettings.musicInteractFadeInTime, ref fCurrentMusicVolume, num3, 0.001f);
		}
		this.m_fCurrentMusicVolume = Mathf.Clamp01(fCurrentMusicVolume);
		gameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Music, this.m_fCurrentMusicVolume, SGGameAudio.MixerModifier.None);
		float fCurrentSubTrackVolume = this.m_fCurrentSubTrackVolume;
		float num4 = 1f;
		if (bInteractInProgress || flag2 || levelLogic.IsPuzzleViewActive() || flag)
		{
			if (flag2)
			{
				if (bInteractInProgress && InteractHandler.Instance.GetActiveInteract() == this.m_hContemplateInteract)
				{
					this.m_fContemplateSubTrackVolume = InteractHandler.Instance.GetActiveDialogSubTrackVolume();
				}
				num4 = this.m_fContemplateSubTrackVolume;
			}
			else if (levelLogic.IsPuzzleViewActive())
			{
				num4 = levelLogic.GetActivePuzzleView().GetSubTrackVolume();
			}
			else if (flag)
			{
				num4 = this.m_hFirstPersonLookAroundProp.GetSubTrackVolume();
			}
			else
			{
				num4 = InteractHandler.Instance.GetActiveDialogSubTrackVolume();
			}
			num4 = audioSettings.mixerChannelLinearVolumeFalloff.Evaluate(num4);
		}
		if (obj2 != null)
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, 0.01f, 0.01f, ref fCurrentSubTrackVolume, num4, 0.001f);
		}
		else if (flag2 || this.m_fTimeSinceContemplate < audioSettings.subTrackContemplateFadeInTime)
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.subTrackContemplateFadeOutTime, audioSettings.subTrackContemplateFadeInTime, ref fCurrentSubTrackVolume, num4, 0.001f);
		}
		else
		{
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.subTrackInteractFadeOutTime, audioSettings.subTrackInteractFadeInTime, ref fCurrentSubTrackVolume, num4, 0.001f);
		}
		this.m_fCurrentSubTrackVolume = Mathf.Clamp01(fCurrentSubTrackVolume);
		float num5;
		if (BootScript.Instance.IsTitleScreenMusicFadeOutInProgress(out num5))
		{
			gameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, num5 * this.m_fCurrentSubTrackVolume, SGGameAudio.MixerModifier.None);
		}
		else
		{
			gameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, this.m_fCurrentSubTrackVolume, SGGameAudio.MixerModifier.None);
		}
		if (!ContemplateLogic.IsInitiated || !ContemplateLogic.Instance.IsContemplateInProgress())
		{
			MusicHandler.Instance.OnUpdate(fDeltaTime, bInteractInProgress);
		}
		if (ConsoleLogic.IsInitiated)
		{
			ConsoleLogic.Instance.UpdateAudio(fDeltaTime);
		}
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00099618 File Offset: 0x00097818
	private void UpdateAnimator(float fDeltaTime, float fSmoothDeltaTime)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		bool flag = this.IsTankControlInProgress();
		this.m_hAnimator.SetFloat("Slope", this.m_fCurrentSlopeAngle);
		this.m_fAnimMoveVelocityScaler += fDeltaTime * 4f;
		this.m_fAnimMoveVelocityScaler = Mathf.Clamp01(this.m_fAnimMoveVelocityScaler);
		float num = this.m_fLastFrameTranslateVelocity * this.m_fAnimMoveVelocityScaler;
		if (this.m_nRunningQuota <= 0 && this.m_fRunCoolDown <= 0f)
		{
			num = Mathf.Min(num, loreleiSettings.walkSpeed);
		}
		this.m_fCurrentAnimMoveVelocity = Mathf.Lerp(this.m_fCurrentAnimMoveVelocity, num, fSmoothDeltaTime * 15f);
		if (!flag)
		{
			Vector3 vector = Quaternion.FromToRotation(this.m_hTransform.forward, new Vector3(this.m_vLastFrameDeltaMove.x, 0f, this.m_vLastFrameDeltaMove.z)) * new Vector3(0f, 0f, 1f);
			this.m_vCurrentAnimMoveParams = SGVector3Helpers.SlerpWithMaxAngle(Vector3.zero, this.m_vCurrentAnimMoveParams, vector, fSmoothDeltaTime * 6f, fSmoothDeltaTime * 180f).normalized;
			this.m_hAnimator.SetFloat("MoveMagnitude", this.m_fCurrentAnimMoveVelocity);
			this.m_hAnimator.SetFloat("MoveInputMagnitude", this.m_hLoreleiInput.m_hMove.magnitude);
			this.m_hAnimator.SetFloat("MoveX", this.m_vCurrentAnimMoveParams.x * this.m_fCurrentAnimMoveVelocity);
			this.m_hAnimator.SetFloat("MoveY", this.m_vCurrentAnimMoveParams.z * this.m_fCurrentAnimMoveVelocity);
			this.m_fCurrentAnimWalkTurnLeftAngle = Mathf.Lerp(this.m_fCurrentAnimWalkTurnLeftAngle, this.m_fWalkTurnLeftAngle, fSmoothDeltaTime * 7f);
			this.m_fCurrentAnimWalkTurnRightAngle = Mathf.Lerp(this.m_fCurrentAnimWalkTurnRightAngle, this.m_fWalkTurnRightAngle, fSmoothDeltaTime * 7f);
			this.m_hAnimator.SetFloat("WalkTurnAngleLeft", this.m_fCurrentAnimWalkTurnLeftAngle);
			this.m_hAnimator.SetFloat("WalkTurnAngleRight", this.m_fCurrentAnimWalkTurnRightAngle);
			this.m_hAnimator.SetFloat("WalkTurnSpeed", 0.33f / this.m_fWalkTurnDuration);
			float num2 = Mathf.Clamp(this.m_fTurnDeltaAngle / Mathf.Max(loreleiSettings.turnLeanMaxAngleSpeed, Mathf.Epsilon), -1f, 1f);
			float num3 = Mathf.Lerp(loreleiSettings.turnLeanMinLerp, loreleiSettings.turnLeanMaxLerp, num / loreleiSettings.walkSpeed);
			if (!this.m_bWalkTurnComplete || this.IsInWalkTurnAnimation())
			{
				num2 = 0f;
			}
			else if (loreleiSettings.movementDirectionSmoothing && this.m_fCurrentAnimMoveVelocity < 2f)
			{
				num2 *= 0.7f;
			}
			this.m_fCurrentTurnLeanValue = Mathf.Lerp(this.m_fCurrentTurnLeanValue, num2, fSmoothDeltaTime * num3);
			float num4 = ((this.m_fCurrentTurnLeanValue > 0f) ? this.m_fCurrentTurnLeanValue : 0f);
			float num5 = ((this.m_fCurrentTurnLeanValue < 0f) ? Mathf.Abs(this.m_fCurrentTurnLeanValue) : 0f);
			this.m_hAnimator.SetLayerWeight(1, num4);
			this.m_hAnimator.SetLayerWeight(2, num5);
			this.m_hAnimator.SetBool("IsTankTurning", false);
			this.m_hAnimator.SetFloat("TankTurnAngle", 0f);
		}
		else
		{
			if (this.m_nTankControlSlowDown != Lorelei.TANKTURNSLOWDOWN.Pending)
			{
				this.m_fSmoothedMoveInputMagnitude = Mathf.MoveTowards(this.m_fSmoothedMoveInputMagnitude, this.m_hLoreleiInput.m_hMove.magnitude, fSmoothDeltaTime * 10f);
			}
			this.m_fTankControlAnimSpeed = Mathf.Lerp(this.m_fTankControlAnimSpeed, this.m_fTankControlRotateSpeed, fSmoothDeltaTime * loreleiSettings.tankControlRotateSpeedAnimLerp);
			this.m_hAnimator.SetBool("IsTankTurning", this.IsTankTurnInProgress());
			this.m_hAnimator.SetFloat("TankTurnAngle", this.m_fTankControlAnimSpeed);
			Vector3 zero = Vector3.zero;
			if (Vector3.Dot(this.m_hTransform.forward, new Vector3(this.m_vLastFrameDeltaMove.x, 0f, this.m_vLastFrameDeltaMove.z)) > 0f)
			{
				zero.z = 1f;
			}
			else
			{
				zero.z = -1f;
			}
			this.m_vCurrentAnimMoveParams = Vector3.Lerp(this.m_vCurrentAnimMoveParams, zero, fSmoothDeltaTime * 6f);
			this.m_hAnimator.SetFloat("MoveMagnitude", this.m_fCurrentAnimMoveVelocity);
			this.m_hAnimator.SetFloat("MoveInputMagnitude", this.m_fSmoothedMoveInputMagnitude);
			this.m_hAnimator.SetFloat("MoveX", 0f);
			this.m_hAnimator.SetFloat("MoveY", this.m_vCurrentAnimMoveParams.z * this.m_fCurrentAnimMoveVelocity);
			this.m_fCurrentAnimWalkTurnLeftAngle = 0f;
			this.m_fCurrentAnimWalkTurnRightAngle = 0f;
			this.m_hAnimator.SetFloat("WalkTurnAngleLeft", 0f);
			this.m_hAnimator.SetFloat("WalkTurnAngleRight", 0f);
			float num6 = Mathf.Clamp(this.m_fTankControlAnimSpeed / Mathf.Max(loreleiSettings.tankControlLeanMaxAngleSpeed, Mathf.Epsilon), -1f, 1f);
			float num7 = Mathf.Lerp(loreleiSettings.tankControlLeanMinLerp, loreleiSettings.tankControlLeanMaxLerp, num / loreleiSettings.walkSpeed);
			this.m_fCurrentTurnLeanValue = Mathf.Lerp(this.m_fCurrentTurnLeanValue, num6, fSmoothDeltaTime * num7);
			float num8 = ((this.m_fCurrentTurnLeanValue > 0f) ? this.m_fCurrentTurnLeanValue : 0f);
			float num9 = ((this.m_fCurrentTurnLeanValue < 0f) ? Mathf.Abs(this.m_fCurrentTurnLeanValue) : 0f);
			this.m_hAnimator.SetLayerWeight(1, num8);
			this.m_hAnimator.SetLayerWeight(2, num9);
		}
		if (num > 0.8f)
		{
			this.m_bAdditiveStopAnimPending = true;
		}
		else if (this.m_bAdditiveStopAnimPending && num < 0.8f)
		{
			if ((this.m_fSlidingAgainstWallTimer < 0.1f || this.m_fCurrentWalkValue < 0.1f) && !this.m_bInputBlockForceNoAdditive && !this.m_bWalkTurnSlowDown && (!this.m_bWalkTurnInProgress || this.m_fTimeSinceWalkTurnBegin > this.m_fWalkTurnDuration))
			{
				if (this.m_fTimeSinceRunning > 0.1f)
				{
					this.m_hAnimator.CrossFadeInFixedTime("WalkStopAdditive", 0.2f, 3);
				}
				else
				{
					this.m_hAnimator.CrossFadeInFixedTime("RunStopAdditive", 0.05f, 3);
				}
			}
			this.m_bAdditiveStopAnimPending = false;
			this.m_bInputBlockForceNoAdditive = false;
		}
		this.m_hAnimator.SetFloat("LookAngleV", this.m_vPOICurrentAngles.x + this.m_vSlidePreventionLookAround.x);
		this.m_hAnimator.SetFloat("LookAngleH", this.m_vPOICurrentAngles.y + this.m_vSlidePreventionLookAround.y);
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00099C8C File Offset: 0x00097E8C
	public bool IsContemplateInProgress()
	{
		return ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress();
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00099CA1 File Offset: 0x00097EA1
	public void RequestContemplate(CutsceneAsset hContemplateCutscene)
	{
		ContemplateInteract.OnStartContemplateInteract(this.m_hContemplateInteract, hContemplateCutscene);
		this.SetPendingInteract(this.m_hContemplateInteract, true);
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x00099CBC File Offset: 0x00097EBC
	public void RequestPhotographicMemories(Interact hReturnInteract, Interact.DIALOG hReturnDialog)
	{
		if (ContemplateLogic.IsInitiated && !ContemplateLogic.Instance.IsContemplateInProgress())
		{
			ContemplateLogic.Instance.RequestPhotographicMemoriesOnly(hReturnInteract, hReturnDialog);
			this.SetPendingInteract(this.m_hContemplateInteract, true);
			this.m_sPendingInteractDialog = "Photographic Memory";
		}
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00099CF8 File Offset: 0x00097EF8
	public void OnContemplateMemoriesCompleted()
	{
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsPhotographicMemoriesOnly())
		{
			Interact interact;
			string text;
			ContemplateLogic.Instance.GetMemoriesOnlyReturnInteract(out interact, out text);
			this.SetPendingInteract(interact, false);
			this.m_sPendingInteractDialog = text;
			ContemplateLogic.Instance.OnHide();
		}
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x00099D3F File Offset: 0x00097F3F
	private void OnContemplateOptionCompleted(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption, int nTotalOptions)
	{
		if (hInteract == this.m_hContemplateInteract && nSelectedOption == 0 && hActiveDialog.nTextMode == Interact.DIALOG.TEXTMODE.Contemplate && ContemplateLogic.IsInitiated)
		{
			ContemplateLogic.Instance.OnHide();
		}
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x00099D70 File Offset: 0x00097F70
	public void RequestObservation()
	{
		this.SetPendingInteract(this.m_hObservationInteract, true);
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00099D7F File Offset: 0x00097F7F
	public void RequestInventory(Interact hUseItemInteractOverride = null)
	{
		this.m_hInventoryInteract.SetOverrideUseItemInteract(hUseItemInteractOverride);
		this.SetPendingInteract(this.m_hInventoryInteract, true);
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x00099D9A File Offset: 0x00097F9A
	public bool IsInventoryInteract(Interact hInteract)
	{
		return hInteract != null && hInteract == this.m_hInventoryInteract;
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00099DB3 File Offset: 0x00097FB3
	public void RequestInsertDisc()
	{
		this.SetPendingInteract(this.m_hInsertDiscInteract, true);
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x00099DC2 File Offset: 0x00097FC2
	public bool IsInsertDiscInteract(Interact hInteract)
	{
		return hInteract != null && hInteract == this.m_hInsertDiscInteract;
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00099DDB File Offset: 0x00097FDB
	public bool HasPendingInteract()
	{
		return this.m_hPendingInteract != null;
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00099DE9 File Offset: 0x00097FE9
	public void SetReturnToInteract(Interact hInteract)
	{
		this.m_hReturnToInteract = hInteract;
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00099DF2 File Offset: 0x00097FF2
	public bool ReturnToInteractIsContemplate()
	{
		return this.m_hReturnToInteract != null && this.m_hReturnToInteract == this.m_hContemplateInteract;
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00099E18 File Offset: 0x00098018
	public void SetPendingInteract(Interact hInteract, bool bAutoEnable = false)
	{
		if (hInteract != null)
		{
			if (this.m_hPendingInteract != null)
			{
				this.m_hPendingInteract != hInteract;
			}
			this.m_hPendingInteract = hInteract;
			if (bAutoEnable && !this.m_hPendingInteract.gameObject.activeSelf)
			{
				this.m_hAutoEnabledInteracts.Add(this.m_hPendingInteract);
			}
		}
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00099E76 File Offset: 0x00098076
	public void QueuePendingInteract(Interact hInteract)
	{
		this.m_hPendingInteractQueue.Add(hInteract);
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00099E84 File Offset: 0x00098084
	public void ProcessPendingInteractQueue()
	{
		for (int i = 0; i < this.m_hPendingInteractQueue.Count; i++)
		{
			Interact interact = this.m_hPendingInteractQueue[i];
			if (this.ShowInteract(interact, ""))
			{
				global::UnityEngine.Debug.LogError(string.Format("Queued interact is NOT events only! {0}", interact.name));
			}
		}
		this.m_hPendingInteractQueue.Clear();
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x00099EE4 File Offset: 0x000980E4
	private bool ShowInteract(Interact hInteract, string sJumpToDialog = "")
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		bool flag = false;
		InteractHandler.Instance.ShowDialog(hInteract, sJumpToDialog, this.m_hBackToBackInteracts.Contains(hInteract));
		if (InteractHandler.Instance.IsInteractInProgress())
		{
			flag = true;
			this.m_hSpaceJumpTarget = null;
			this.m_bSpaceJumpPending = false;
			this.m_bTeleportPending = false;
			this.m_bTeleportKeepAnim = false;
			this.m_hTeleportDoorScript = null;
			this.m_nTeleportPendingRoomID = -1;
			if (hInteract.IsAutoInteract())
			{
				this.m_hLastAutoInteract = hInteract;
			}
			bool flag2 = InteractHandler.Instance.IsEventsOnlyInteract();
			if (flag2 || levelLogic.IsGameOverRequested())
			{
				Interact.CompleteStatus completeStatus = Interact.CompleteStatus.None;
				flag = false;
				if (flag2)
				{
					completeStatus |= Interact.CompleteStatus.EventsOnly;
					if (!this.IsInAimMode())
					{
						this.m_hLoreleiInput.BlockAbilitiesThisFrame();
					}
					this.ProcessInteractEvents();
				}
				Interact activeInteract = InteractHandler.Instance.GetActiveInteract();
				TransitionSettings activeDialogHideTransition = InteractHandler.Instance.GetActiveDialogHideTransition(flag2);
				InteractHandler.Instance.HideDialog(true);
				if (!flag2 || activeDialogHideTransition != null)
				{
					levelLogic.SetGameViewTransition(activeDialogHideTransition, FuzzyTransition.TransitionType.Interact, 0f);
				}
				bool flag3 = false;
				if (this.m_bTeleportPending)
				{
					flag3 = true;
					completeStatus |= Interact.CompleteStatus.Teleport;
					bool flag4 = this.GetCurrentRoomID() != this.m_nTeleportPendingRoomID;
					if (flag4)
					{
						completeStatus |= Interact.CompleteStatus.RoomChange;
						if (this.m_hCurrentSpaceInstance != null)
						{
							SpaceParent spaceParent = LevelConfig.Active.ResolveSpaceParentByID(this.m_nTeleportPendingRoomID);
							if (this.m_hCurrentSpaceInstance != spaceParent)
							{
								this.m_hCurrentSpaceInstance.OnLeave();
							}
						}
						this.ApplyTeleport(flag2 || activeInteract.keepMomentum, true);
						this.SetCurrentRoomByID(this.m_nTeleportPendingRoomID);
					}
					else
					{
						this.ApplyTeleport(flag2 || activeInteract.keepMomentum, true);
					}
					this.m_bTeleportPending = false;
					this.m_bTeleportKeepAnim = false;
					this.m_nTeleportPendingRoomID = -1;
					this.m_fTimeSinceInteractFinished = 0f;
					if (flag4 && this.m_hInteractRequestedObserver == null)
					{
						this.m_hInteractRequestedObserver = this.m_hCurrentRoomInstance.GetFirstObserverInRoom();
					}
				}
				if (this.m_hInteractRequestedObserver != null)
				{
					if (this.m_hInteractRequestedObserver != levelLogic.GetActiveObserver())
					{
						flag3 = true;
						levelLogic.SetCameraObserver(this.m_hInteractRequestedObserver, false, true);
					}
					this.m_hInteractRequestedObserver = null;
				}
				if (this.m_bSpaceJumpPending)
				{
					if (this.m_hCurrentSpaceInstance != null)
					{
						this.m_hCurrentSpaceInstance.OnLeave();
					}
					if (this.m_hSpaceJumpTarget != null)
					{
						flag3 = true;
						this.m_hSpaceJumpTarget.OnEnter(flag2);
						this.m_hCurrentSpaceInstance = this.m_hSpaceJumpTarget;
					}
					this.m_hSpaceJumpTarget = null;
					this.m_bSpaceJumpPending = false;
				}
				if (flag3)
				{
					levelLogic.SnapAllObservers();
				}
				if (flag2)
				{
					levelLogic.OnInteractComplete(activeInteract, completeStatus);
				}
			}
			else
			{
				Interact activeInteract2 = InteractHandler.Instance.GetActiveInteract();
				if (this.m_hAutoEnabledInteracts.Contains(activeInteract2))
				{
					activeInteract2.gameObject.SetActive(true);
				}
				TransitionSettings activeDialogShowTransition = InteractHandler.Instance.GetActiveDialogShowTransition(false);
				levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
				this.m_fTimeSinceInteractBegin = 0f;
				this.m_bInteractDirectionInputReleasePending = true;
				levelLogic.OnInteractBegin();
				if (!activeInteract2.keepMomentum)
				{
					this.RequestInstantIdle();
				}
			}
			if (flag)
			{
				this.m_hBackToBackInteracts.Add(InteractHandler.Instance.GetActiveInteract());
			}
		}
		return flag;
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x0009A1E9 File Offset: 0x000983E9
	public Interact GetReturnToInteract()
	{
		return this.m_hReturnToInteract;
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x0009A1F1 File Offset: 0x000983F1
	public void ClearReturnToInteract()
	{
		this.m_hReturnToInteract = null;
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x0009A1FC File Offset: 0x000983FC
	public bool UpdateInteract(float fDeltaTime)
	{
		SGGameInput gameInput = SGFW.GameInput;
		SGGameAudio gameAudio = SGFW.GameAudio;
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		InteractHandler instance = InteractHandler.Instance;
		CutsceneHandler instance2 = CutsceneHandler.Instance;
		bool flag = instance.IsInteractInProgress();
		bool flag2 = instance2.IsForegroundCutsceneInProgress();
		if (flag && instance.IsActiveDialogContemplate())
		{
			flag2 = false;
		}
		if (!flag)
		{
			this.m_fTimeSinceInteractFinished += fDeltaTime;
		}
		else
		{
			this.m_fTimeSinceInteractBegin += fDeltaTime;
			if (this.m_bInteractDirectionInputReleasePending && this.m_fTimeSinceInteractBegin > 0.2f && !this.m_hInteractNavigation.IsAnyInputDirHeld())
			{
				this.m_bInteractDirectionInputReleasePending = false;
			}
		}
		Interact interact = null;
		if (!this.IsInAimMode() || this.IsFirstPersonInteractionEnabled())
		{
			interact = instance.GetAutoInteractInRange(this.m_hTransform, this.m_hCharacterController);
			if (interact != null)
			{
				if (interact.IsAutoInteract() && interact == this.m_hLastAutoInteract)
				{
					interact = null;
				}
				else if (!interact.IsAutoInteract())
				{
					this.m_hLastAutoInteract = null;
				}
			}
			else
			{
				this.m_hLastAutoInteract = null;
			}
			if (interact == null)
			{
				interact = instance.GetButtonInteractInRange(this.m_hTransform, this.m_bIsRudiInSameRoom, null);
			}
		}
		bool flag3 = interact == null || !interact.IsAutoInteract();
		bool flag4 = flag;
		if (this.IsHidden() && !flag)
		{
			flag4 = true;
			interact = null;
		}
		else
		{
			new Bounds(this.GetCenterPoint(), Vector3.one);
			if (this.dynamicValuesRenderers.Count > 0)
			{
				Bounds bounds = this.dynamicValuesRenderers[0].bounds;
			}
			Interact interact2 = interact;
			bool flag5;
			bool flag6;
			if (!instance.CanInteractShowDialog(interact, null))
			{
				interact = null;
			}
			else if (flag2)
			{
				interact = null;
			}
			else if (levelLogic.IsPuzzleViewActive())
			{
				interact = null;
			}
			else if (levelLogic.IsElevatorInMotion(out flag5, out flag6) && flag5)
			{
				interact = null;
			}
			if (levelLogic.GetReactHandler().GetTimeSinceReactsFinished() <= 0f)
			{
				interact = null;
			}
			if (interact != interact2 || this.m_hPendingInteract != null || this.m_nInteractRequestedAimMode == LaserAim.MODE.FIRSTPERSON)
			{
				flag4 = true;
			}
		}
		if (flag3)
		{
			if (this.m_hLastInteractInRange != null && interact != this.m_hLastInteractInRange)
			{
				this.m_hLastInteractInRange.SetWantsHighlight(false);
				if (!flag4 && interact == null && this.m_hLastInteractInRange.gameObject.activeInHierarchy)
				{
					interactShared.inRangeInactiveOnceSound.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, null, 0f, 1f, null, 0f, 0f);
				}
			}
			if (!flag4 && interact != null && interact != this.m_hLastInteractInRange)
			{
				interactShared.inRangeActiveOnceSound.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, null, 0f, 1f, null, 0f, 0f);
			}
			this.m_hLastInteractInRange = interact;
			if (this.m_hLastInteractInRange != null)
			{
				this.m_hLastInteractInRange.SetWantsHighlight(true);
			}
		}
		else
		{
			if (this.m_hLastInteractInRange != null)
			{
				this.m_hLastInteractInRange.SetWantsHighlight(false);
			}
			this.m_hLastInteractInRange = null;
		}
		bool flag7 = this.m_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact) || SGFW.IsDebugSolveRequested();
		if (!flag && flag3 && (!flag7 || this.m_fTimeSinceInteractFinished < 0.2f))
		{
			interact = null;
		}
		if (levelLogic.IsGameOverRequested())
		{
			interact = null;
		}
		bool flag8 = flag && this.m_fTimeSinceInteractBegin > 0.2f && this.m_hLoreleiInput.GetActionDown(LoreleiInput.Action.DialogConfirm);
		if (flag2)
		{
			flag8 = false;
		}
		bool flag9 = flag8 || (!flag && interact != null);
		bool flag10 = false;
		if (!flag && !levelLogic.IsPuzzleViewActive() && !flag2)
		{
			if (this.m_hPendingInteract != null)
			{
				flag9 = true;
				interact = this.m_hPendingInteract;
				this.m_hPendingInteract = null;
				this.m_sPendingInteractDialog = string.Empty;
				flag10 = true;
			}
			else
			{
				this.ProcessPendingInteractQueue();
			}
		}
		if (flag9 && !flag && interact != null)
		{
			interact.ClearRuntimeRequestFlags();
			if (!flag10 && SGFW.IsDebugSolveRequested())
			{
				if (instance.GetInteractRequiredItems(interact, ref this.m_hInteractDebugSolveItems))
				{
					for (int i = 0; i < this.m_hInteractDebugSolveItems.Count; i++)
					{
						InventoryItem inventoryItem = this.m_hInteractDebugSolveItems[i];
						instance.External_AddItem(inventoryItem);
						SGFW.GameLogic.LevelLogic.OnInventoryItemAdded(inventoryItem);
						instance.ProcessUseItem(inventoryItem, interact);
					}
				}
			}
			else if (!ConsoleLogic.IsInitiated || !ConsoleLogic.Instance.IsCrashPending(interact))
			{
				Interact interact3;
				if (!flag10 && MazeManLogic.IsInitiated && MazeManLogic.Instance.IsMazeManInteractBlock() && !interact.IsDoorInteract())
				{
					MazeManLogic.Instance.RequestInteractBlockGlitch();
				}
				else if (!flag10 && ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsLockedConsoleInteract(interact, out interact3))
				{
					interact = interact3;
					flag = this.ShowInteract(interact, "");
				}
				else
				{
					flag = this.ShowInteract(interact, "");
					if (flag && interact == this.m_hObservationInteract && MazeManLogic.IsInitiated)
					{
						MazeManLogic.Instance.OnObservationBegin();
					}
				}
			}
		}
		FuzzyGameState.LoreleiState.UpdateInteractInRange();
		SGMenuNavigator.INPUTDIR inputdir = SGMenuNavigator.INPUTDIR.NONE;
		if (this.m_bInteractDirectionInputReleasePending)
		{
			this.m_hInteractNavigation.Reset();
		}
		else
		{
			this.m_hInteractNavigation.Update(fDeltaTime, out inputdir);
		}
		bool flag11;
		instance.OnUpdate(fDeltaTime, this.m_hTransform, inputdir, out flag11, flag8);
		if (flag11)
		{
			this.m_bInteractDirectionInputReleasePending = true;
		}
		if (flag)
		{
			bool flag12 = false;
			if (flag12 || instance.IsActiveDialogComplete())
			{
				bool flag13;
				TransitionSettings transitionSettings;
				if (!flag12 && instance.ShowNextDialogText(out flag13, out transitionSettings))
				{
					this.m_bInteractDirectionInputReleasePending = true;
					if (transitionSettings != null)
					{
						levelLogic.SetGameViewTransition(transitionSettings, FuzzyTransition.TransitionType.Interact, 0f);
					}
					else if (flag13)
					{
						TransitionSettings activeDialogShowTransition = instance.GetActiveDialogShowTransition(false);
						levelLogic.SetGameViewTransition(activeDialogShowTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
				}
				else
				{
					if (!flag12 && instance.IsLastDialogInQueue())
					{
						this.ProcessInteractEvents();
					}
					Interact activeInteract = instance.GetActiveInteract();
					TransitionSettings activeDialogHideTransition = instance.GetActiveDialogHideTransition(false);
					instance.HideDialog(flag12);
					Interact.CompleteStatus completeStatus = Interact.CompleteStatus.None;
					if (!instance.IsInteractInProgress())
					{
						this.m_fTimeSinceInteractFinished = 0f;
						levelLogic.SetGameViewFogOverride(GlobalShaderParams.RenderSettingOverride.Interact, null);
						if (!levelLogic.IsGameOverPending())
						{
							this.m_hCurrentRoomInstance.SnapPoserHighlight();
							if (this.m_bTeleportPending)
							{
								completeStatus |= Interact.CompleteStatus.Teleport;
								bool flag14 = this.GetCurrentRoomID() != this.m_nTeleportPendingRoomID;
								if (flag14)
								{
									completeStatus |= Interact.CompleteStatus.RoomChange;
									if (this.m_hCurrentSpaceInstance != null)
									{
										SpaceParent spaceParent = LevelConfig.Active.ResolveSpaceParentByID(this.m_nTeleportPendingRoomID);
										if (this.m_hCurrentSpaceInstance != spaceParent)
										{
											this.m_hCurrentSpaceInstance.OnLeave();
										}
									}
									this.ApplyTeleport(activeInteract.keepMomentum, false);
									this.SetCurrentRoomByID(this.m_nTeleportPendingRoomID);
								}
								else
								{
									this.ApplyTeleport(activeInteract.keepMomentum, false);
								}
								this.m_bTeleportPending = false;
								this.m_bTeleportKeepAnim = false;
								this.m_nTeleportPendingRoomID = -1;
								if (flag14)
								{
									if (this.m_hInteractRequestedObserver == null)
									{
										this.m_hInteractRequestedObserver = this.m_hCurrentRoomInstance.GetFirstObserverInRoom();
									}
									MusicHandler.Instance.ApplyVolumeToAllMusic(gameAudio.GetMixerVolume(SGGameAudio.CHANNEL.ID.Music));
									MusicHandler.Instance.ApplyVolumeToAllSubTracks(gameAudio.GetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack));
								}
								if (activeInteract != instance.GetButtonInteractInRange(this.m_hTransform, false, null))
								{
									activeInteract.CancelHighlight(false);
								}
							}
							if (this.m_hInteractRequestedObserver != null)
							{
								if (this.m_hInteractRequestedObserver != levelLogic.GetActiveObserver())
								{
									levelLogic.SetCameraObserver(this.m_hInteractRequestedObserver, false, true);
								}
								this.m_hInteractRequestedObserver = null;
							}
							if (this.m_bSpaceJumpPending)
							{
								if (this.m_hCurrentSpaceInstance != null)
								{
									this.m_hCurrentSpaceInstance.OnLeave();
								}
								if (this.m_hSpaceJumpTarget != null)
								{
									RoomParent hCurrentRoomInstance = this.m_hCurrentRoomInstance;
									this.m_hSpaceJumpTarget.OnEnter(false);
									this.m_hCurrentSpaceInstance = this.m_hSpaceJumpTarget;
									if (this.m_hCurrentRoomInstance != hCurrentRoomInstance)
									{
										MusicHandler.Instance.ApplyVolumeToAllMusic(gameAudio.GetMixerVolume(SGGameAudio.CHANNEL.ID.Music));
										MusicHandler.Instance.ApplyVolumeToAllSubTracks(gameAudio.GetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack));
									}
								}
								this.m_hSpaceJumpTarget = null;
								this.m_bSpaceJumpPending = false;
							}
							levelLogic.SetGameViewTransition(activeDialogHideTransition, FuzzyTransition.TransitionType.Interact, 0f);
							levelLogic.OnInteractComplete(activeInteract, completeStatus);
							if (this.m_hAutoEnabledInteracts.Remove(activeInteract))
							{
								activeInteract.gameObject.SetActive(false);
							}
							if (!levelLogic.IsPuzzleViewPending() && this.m_hPendingInteract == null && this.m_hReturnToInteract != null)
							{
								if (activeInteract != null && activeInteract != this.m_hReturnToInteract)
								{
									activeInteract.ClearSelection();
									activeInteract.ClearRuntimeRequestFlags();
								}
								this.SetPendingInteract(this.m_hReturnToInteract, false);
								this.ClearReturnToInteract();
							}
							else if (activeInteract == this.m_hBuildNotesInteract)
							{
								this.SetPendingInteract(this.m_hIntroInteract, true);
							}
							else if (activeInteract == this.m_hIntroInteract)
							{
								this.PlayAnimation("WalkIdle", -1, -1f);
								this.m_hCurrentRoomInstance.OnReset();
								RoomParent hCurrentRoomInstance2 = this.m_hCurrentRoomInstance;
								this.SetCurrentRoom(null);
								this.SetCurrentRoom(hCurrentRoomInstance2);
							}
							else if (this.m_bCloseBagPostInteract)
							{
								this.m_bCloseBagPostInteract = false;
								this.PlayAnimation("Bag_To_Idle", 0, gameplaySettings.inventoryCloseAnimOffset);
								InventoryItem inventoryItem2;
								if (!instance.IsUseItemInteractPending(out inventoryItem2))
								{
									gameplaySettings.inventoryCloseBagSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(this.m_vPos), 0f, 1f, null, 0f, 0f);
								}
							}
							if (!instance.CanInteractShowDialog(activeInteract, null))
							{
								activeInteract.CancelHighlight(true);
							}
							if (!this.m_bRequireNoInput && !activeInteract.keepMomentum && activeInteract != this.m_hInventoryInteract)
							{
								this.RequestInputBlock(0.04f, null);
							}
						}
						else if (activeInteract == this.m_hGameOverInteract || activeInteract == this.m_hTheEndInteract)
						{
							levelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.EXIT_TO_MENU);
							return false;
						}
					}
					else if (!levelLogic.IsGameOverRequested())
					{
						this.m_bInteractDirectionInputReleasePending = true;
						TransitionSettings activeDialogShowTransition2 = instance.GetActiveDialogShowTransition(false);
						levelLogic.SetGameViewTransition(activeDialogShowTransition2, FuzzyTransition.TransitionType.Interact, 0f);
					}
				}
			}
		}
		if (this.m_hContemplateInteract != null)
		{
			this.m_hContemplateInteract.SetWantsHighlight(false);
		}
		flag = instance.IsInteractInProgress();
		if (!flag)
		{
			InventoryItem inventoryItem3;
			Interact interact4;
			if (levelLogic.IsGameOverPending())
			{
				if (levelLogic.IsTheEndPending())
				{
					levelLogic.UpdatePlayTimeString();
					SGPlatformServices.SGAchievementHandler achievementHandler = SGPlatformServices.AchievementHandler;
					if (achievementHandler != null)
					{
						achievementHandler.SetAchievementPostDelay(3f);
					}
					FuzzyAchievementHandler.OnGameComplete(levelLogic.GetPlayTime());
					flag = this.ShowInteract(this.m_hTheEndInteract, "");
				}
				else
				{
					flag = this.ShowInteract(this.m_hGameOverInteract, "");
				}
			}
			else if (instance.IsUseItemInteractPending(out inventoryItem3))
			{
				flag = this.ShowInteract(instance.GetPendingUseItemInteract(), "");
			}
			else if (instance.GetPendingConditionalInteract(out interact4))
			{
				flag = this.ShowInteract(interact4, "");
			}
			else if (this.m_hPendingInteract != null)
			{
				if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning())
				{
					if (!ConsoleLogic.Instance.IsCrashPending(this.m_hPendingInteract))
					{
						flag = this.ShowInteract(this.m_hPendingInteract, "");
					}
					else if (ConsoleLogic.Instance.IsInstantCrash(this.m_hPendingInteract))
					{
						flag = this.ShowInteract(this.m_hPendingInteract, "");
					}
				}
				else if (ContemplateLogic.IsInitiated && this.m_hPendingInteract == this.m_hContemplateInteract)
				{
					flag = this.ShowInteract(this.m_hPendingInteract, this.m_sPendingInteractDialog);
					if (!ContemplateLogic.Instance.IsContemplateInProgress())
					{
						this.m_hBodyFunctions.RecalculateLevels();
						ContemplateLogic.Instance.OnShow();
					}
				}
				else
				{
					flag = this.ShowInteract(this.m_hPendingInteract, this.m_sPendingInteractDialog);
				}
				this.m_hPendingInteract = null;
				this.m_sPendingInteractDialog = string.Empty;
			}
			else
			{
				this.ProcessPendingInteractQueue();
			}
			if (!flag)
			{
				this.m_hBackToBackInteracts.Clear();
			}
			flag2 = instance2.IsForegroundCutsceneInProgress();
			if (instance.IsActiveDialogContemplate())
			{
				flag2 = false;
			}
			if (!flag && this.m_hPendingInteract == null && !flag2 && this.m_nLaserAimMode == LaserAim.MODE.NONE && !levelLogic.IsPuzzleViewPending() && !levelLogic.IsPuzzleViewActive())
			{
				if (this.m_sInteractQueuedPlayAnimation.Length > 0)
				{
					this.PlayAnimation(this.m_sInteractQueuedPlayAnimation, -1, -1f);
					this.m_sInteractQueuedPlayAnimation = string.Empty;
				}
				if (this.m_hLastInteractInRange == null && this.m_fTimeSinceInteractFinished > gameplaySettings.contemplateDelayPostInteract && this.m_fStandingStillTimer > gameplaySettings.contemplateDelayPostStandStill && (!MazeManLogic.IsInitiated || !MazeManLogic.Instance.IsInObservation()) && (!OCU3EndingLogic.IsInitiated || !OCU3EndingLogic.Instance.IsEndingSolved()))
				{
					bool actionDown = this.m_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
					if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsRunning())
					{
						if (actionDown)
						{
							ConsoleLogic.Instance.OnRequestDebugMenu();
							if (this.m_hPendingInteract != null)
							{
								flag = this.ShowInteract(this.m_hPendingInteract, "");
								this.m_hPendingInteract = null;
								this.m_sPendingInteractDialog = string.Empty;
							}
						}
					}
					else if (actionDown && MazeManLogic.IsInitiated && MazeManLogic.Instance.IsMazeManInteractBlock())
					{
						MazeManLogic.Instance.RequestInteractBlockGlitch();
					}
					else
					{
						this.m_hContemplateInteract.SetWantsHighlight(true);
						if (actionDown)
						{
							levelLogic.StopAllTransitionsOfType(FuzzyTransition.TransitionType.CutsceneTrigger, true);
							SGFW.GameAudio.StopAllOnce(SGGameAudio.CHANNEL.ID.PopupUI, 0.1f);
							SGFW.GameAudio.Hibernate(false);
							if (OCU3EndingLogic.IsInitiated && OCU3EndingLogic.Instance.IsRunning())
							{
								this.RequestContemplate(gameplaySettings.contemplateOCU3EndingCutscene);
							}
							else
							{
								this.RequestContemplate(gameplaySettings.contemplateDefaultCutscene);
							}
							if (this.m_hPendingInteract != null)
							{
								flag = this.ShowInteract(this.m_hPendingInteract, "");
								this.m_hPendingInteract = null;
								this.m_sPendingInteractDialog = string.Empty;
								if (flag && ContemplateLogic.IsInitiated)
								{
									this.m_hBodyFunctions.RecalculateLevels();
									ContemplateLogic.Instance.OnShow();
								}
							}
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x0009B020 File Offset: 0x00099220
	[Conditional("UNITY_PS5")]
	public static void PS5_Update_Avaiable_Activities_From_State(bool bClear)
	{
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x0009B022 File Offset: 0x00099222
	public float GetCurrentMiniViewLookRotationSpeed()
	{
		return this.m_fMiniViewLookRotationSpeed;
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x0009B02A File Offset: 0x0009922A
	public Quaternion GetCurrentMiniViewLookRotation()
	{
		return this.m_qCurrentMiniViewLookRotation;
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x0009B034 File Offset: 0x00099234
	public void UpdateMiniViewSpecific(float fDeltaTime, MiniView hMiniView)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		Quaternion quaternion = Quaternion.LookRotation(this.GetCurrentLookAtPos() - this.m_hLaserEyesRayOrigin.position, Vector3.up);
		if (this.IsInAimMode())
		{
			this.m_qCurrentMiniViewLookRotation = quaternion;
			this.m_fMiniViewLookRotationSpeed = 0f;
			return;
		}
		Quaternion quaternion2 = Quaternion.Slerp(this.m_qCurrentMiniViewLookRotation, quaternion, fDeltaTime * loreleiSettings.miniViewCameraRotationLerp);
		if (fDeltaTime > 0f)
		{
			this.m_fMiniViewLookRotationSpeed = Quaternion.Angle(this.m_qCurrentMiniViewLookRotation, quaternion2) / fDeltaTime;
			if (this.m_fMiniViewLookRotationSpeed > loreleiSettings.miniViewCameraMaxRotationSpeed)
			{
				quaternion2 = Quaternion.Slerp(this.m_qCurrentMiniViewLookRotation, quaternion2, loreleiSettings.miniViewCameraMaxRotationSpeed / this.m_fMiniViewLookRotationSpeed);
			}
		}
		this.m_qCurrentMiniViewLookRotation = quaternion2;
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x0009B0E9 File Offset: 0x000992E9
	private void UpdateIngameUI(float fDeltaTime)
	{
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0009B0EC File Offset: 0x000992EC
	public void UpdateBeforeGameView(float fDeltaTime, float fSmoothDeltaTime)
	{
		this.m_fTimeSinceRunning += fDeltaTime;
		this.m_fTimeSinceRoomChange += fDeltaTime;
		this.m_fTimeSinceGameOverRespawn += fDeltaTime;
		this.UpdateInput(fDeltaTime, fSmoothDeltaTime);
		this.m_vPrevPos = this.m_vPos;
		this.m_qPrevRotation = this.m_hTransform.localRotation;
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x0009B148 File Offset: 0x00099348
	public void UpdatePostMap(float fDeltaTime, float fSmoothDeltaTime)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		this.UpdateAnimator(fDeltaTime, fSmoothDeltaTime);
		if (this.m_hEarRingTransform != null)
		{
			this.m_hEarRingTransform.rotation = Quaternion.FromToRotation(this.m_hEarRingTransform.rotation * Vector3.up, Vector3.up) * this.m_hEarRingTransform.rotation;
		}
		if (this.m_hAnimEventHandler != null)
		{
			float num = audioSettings.stepSoundVolume.Evaluate(this.m_fLastFrameTranslateVelocity / loreleiSettings.walkSpeed);
			if (this.m_bWalkTurnInProgress || this.m_bWalkTurnStopInProgress)
			{
				num = Mathf.Max(num, audioSettings.stepSoundVolumeWhenTurning);
			}
			else if (this.IsTankControlInProgress() && this.IsTankTurnInProgress())
			{
				num = Mathf.Max(num, audioSettings.stepSoundVolumeWhenTurning);
			}
			if (this.m_hAnimEventHandler.ProcessQueue(num, this.m_nLaserAimMode == LaserAim.MODE.FIRSTPERSON, this.m_nFirstPersonMode))
			{
				if (this.m_fLastFrameTranslateVelocity > loreleiSettings.walkMinSpeed * 0.9f)
				{
					levelLogic.OnLoreleiStep();
					if (!this.m_bIsColliding && this.m_nRequiredStepsBeforeRunning > 0)
					{
						this.m_nRequiredStepsBeforeRunning--;
					}
				}
				if (this.m_fLastFrameTranslateVelocity > loreleiSettings.walkSpeed * 1.1f && this.m_nRunningQuota > 0)
				{
					this.m_nRunningQuota--;
				}
			}
		}
		this.UpdateLaserLight(fDeltaTime);
		this.UpdateBodyFunctions(fDeltaTime);
		this.UpdateAudio(fDeltaTime, false);
		this.UpdateIngameUI(fDeltaTime);
		this.ApplyRenderSpecific(fDeltaTime, false);
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0009B2CA File Offset: 0x000994CA
	public void UpdateInventoryInteractTransform()
	{
		if (this.m_hInventoryInteract != null)
		{
			this.m_hInventoryInteract.transform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
		}
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x0009B300 File Offset: 0x00099500
	private bool IsPointOfInterest(Interact hInteract, out float fInteractInfluence)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		Transform transform = hInteract.transform;
		Vector3 vector = transform.position + transform.right * hInteract.pointOfInterestOffset.x + transform.up * hInteract.pointOfInterestOffset.y + transform.forward * hInteract.pointOfInterestOffset.z - this.GetLookFromPos();
		SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector);
		if (hInteract.pointOfInterest)
		{
			bool flag = hInteract.GetHighlightValue() > 0.5f;
			if (MazeManLogic.IsInitiated && MazeManLogic.Instance.IsInObservation())
			{
				flag = true;
			}
			if (flag)
			{
				float magnitude = vector.magnitude;
				fInteractInfluence = 1f - Mathf.Clamp01((magnitude - loreleiSettings.pointOfInterestInnerRadius) / (loreleiSettings.pointOfInterestOuterRadius - loreleiSettings.pointOfInterestInnerRadius));
				return true;
			}
		}
		fInteractInfluence = 0f;
		return false;
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x0009B3F0 File Offset: 0x000995F0
	public void UpdateLookAround(float fDeltaTime)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		Interact interact = null;
		if (this.m_hCurrentRoomInstance != null)
		{
			List<Interact> pointOfInterestInteractsInRoom = this.m_hCurrentRoomInstance.GetPointOfInterestInteractsInRoom();
			if (pointOfInterestInteractsInRoom.Contains(this.m_hLastInteractInRange))
			{
				interact = this.m_hLastInteractInRange;
			}
			else
			{
				float num = 0f;
				for (int i = 0; i < pointOfInterestInteractsInRoom.Count; i++)
				{
					Interact interact2 = pointOfInterestInteractsInRoom[i];
					float num2;
					if (interact2.IsActive() && this.IsPointOfInterest(interact2, out num2) && num2 > num)
					{
						interact = interact2;
						num = num2;
					}
				}
			}
		}
		if (interact != this.m_hPOICurrentTarget)
		{
			this.m_hPOICurrentTarget = interact;
		}
		if (this.m_hPOICurrentTarget != null)
		{
			Transform transform = this.m_hPOICurrentTarget.transform;
			Vector3 vector = transform.position + transform.right * this.m_hPOICurrentTarget.pointOfInterestOffset.x + transform.up * this.m_hPOICurrentTarget.pointOfInterestOffset.y + transform.forward * this.m_hPOICurrentTarget.pointOfInterestOffset.z - this.GetLookFromPos();
			Vector3 vector2 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector);
			float num3 = Vector3.SignedAngle(this.m_hTransform.forward, vector2, Vector3.up);
			float num4 = Vector3.SignedAngle(vector2, vector, Vector3.Cross(vector2, Vector3.up));
			float magnitude = vector.magnitude;
			float num5 = 1f - Mathf.Clamp01((magnitude - loreleiSettings.pointOfInterestInnerRadius) / (loreleiSettings.pointOfInterestOuterRadius - loreleiSettings.pointOfInterestInnerRadius));
			float num6 = num5 * loreleiSettings.pointOfInterestAngleInfluenceH.Evaluate(Mathf.Abs(num3) / 180f);
			float num7 = num5 * loreleiSettings.pointOfInterestAngleInfluenceV.Evaluate(Mathf.Abs(num3) / 180f);
			float num8 = Mathf.Clamp(num4, loreleiSettings.lookAtMinAngleX, loreleiSettings.lookAtMaxAngleX);
			float num9 = Mathf.Clamp(num3, -loreleiSettings.lookAtMaxAngleSpanY, loreleiSettings.lookAtMaxAngleSpanY);
			this.m_vPOITargetAngles.x = num8 * num7;
			this.m_vPOITargetAngles.y = num9 * num6;
		}
		else
		{
			this.m_vPOITargetAngles = Vector2.zero;
		}
		float num10 = loreleiSettings.pointOfInterestLerp;
		if (this.m_bWalkTurnInProgress && this.m_fTimeSinceWalkTurnBegin < this.m_fWalkTurnDuration * 0.5f)
		{
			num10 = Mathf.Lerp(40f, num10, this.m_fTimeSinceWalkTurnBegin / (this.m_fWalkTurnDuration * 0.5f));
		}
		if (!this.m_bWalkTurnInProgress || this.m_fTimeSinceWalkTurnBegin > this.m_fWalkTurnDuration * 0.5f)
		{
			this.m_vPOICurrentAngles.x = Mathf.Lerp(this.m_vPOICurrentAngles.x, this.m_vPOITargetAngles.x, fDeltaTime * num10);
		}
		this.m_vPOICurrentAngles.y = Mathf.Lerp(this.m_vPOICurrentAngles.y, this.m_vPOITargetAngles.y, fDeltaTime * num10);
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x0009B6CC File Offset: 0x000998CC
	public bool IsHidden()
	{
		return !this.m_bLoreleiMeshVisible;
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x0009B6D8 File Offset: 0x000998D8
	public bool IsRunning()
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		return this.m_fLastFrameTranslateVelocity > loreleiSettings.walkSpeed * 1.1f;
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x0009B6FF File Offset: 0x000998FF
	public bool IsWearingJacket()
	{
		return this.m_bIsWearingJacket;
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x0009B707 File Offset: 0x00099907
	public Transform GetLaserEyesRayOrigin()
	{
		return this.m_hLaserEyesRayOrigin;
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0009B70F File Offset: 0x0009990F
	public bool IsLaserEyesActivated()
	{
		return this.m_bLaserEyesActivated;
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x0009B717 File Offset: 0x00099917
	public bool IsLaserDetectorsActivated()
	{
		return this.m_bLaserDetectorsActivated;
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x0009B720 File Offset: 0x00099920
	public bool IsFirstPersonInteractionEnabled()
	{
		if (this.m_nLaserAimMode != LaserAim.MODE.FIRSTPERSON)
		{
			return false;
		}
		bool flag = false;
		LaserAim.FirstPersonMode nFirstPersonMode = this.m_nFirstPersonMode;
		if ((nFirstPersonMode == LaserAim.FirstPersonMode.StrafeAndTurn || nFirstPersonMode == LaserAim.FirstPersonMode.TankControl) && this.m_hFirstPersonLookAroundProp != null)
		{
			flag = this.m_hFirstPersonLookAroundProp.interactionEnabled;
		}
		return flag;
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x0009B764 File Offset: 0x00099964
	public FogSettings GetFirstPersonOverrideFog()
	{
		FogSettings fogSettings = null;
		if (this.m_hFirstPersonLookAroundProp != null)
		{
			fogSettings = this.m_hFirstPersonLookAroundProp.overrideFog;
		}
		return fogSettings;
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x0009B78E File Offset: 0x0009998E
	public void GetFirstPersonAdditiveValues(ref TransitionSettings.Snapshot.AdditiveValues additiveTransition)
	{
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x0009B790 File Offset: 0x00099990
	public float GetFirstPersonCameraFOV()
	{
		float num = LevelConfig.Active.loreleiSettings.firstPersonFOV;
		if (this.m_hFirstPersonLookAroundProp != null)
		{
			num = this.m_hFirstPersonLookAroundProp.GetCurrentFOV();
		}
		return num;
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x0009B7C4 File Offset: 0x000999C4
	public Vector3 GetFirstPersonCameraPosition()
	{
		Vector3 vector = this.GetLookFromPos();
		if (this.m_hFirstPersonLookAroundProp != null)
		{
			if (this.m_hFirstPersonLookAroundProp.xAxis != null)
			{
				vector = this.m_hFirstPersonLookAroundProp.xAxis.position;
			}
			else if (this.m_hFirstPersonLookAroundProp.yAxis != null)
			{
				vector = this.m_hFirstPersonLookAroundProp.yAxis.position;
			}
			vector += this.m_hFirstPersonLookAroundProp.GetRailOffset();
			if (this.m_hFirstPersonLookAroundProp.yOffset != 0f || this.m_hFirstPersonLookAroundProp.zOffset != 0f)
			{
				Quaternion quaternion = this.m_qFirstPersonInitialRotation * Quaternion.Euler(-this.m_vFirstPersonCurrentLookAround.x, this.m_vFirstPersonCurrentLookAround.y, 0f);
				vector += quaternion * (Vector3.up * this.m_hFirstPersonLookAroundProp.yOffset);
				vector += quaternion * (Vector3.forward * this.m_hFirstPersonLookAroundProp.zOffset);
			}
		}
		if (this.m_nFirstPersonMode == LaserAim.FirstPersonMode.StrafeAndTurn)
		{
			Vector3 vector2;
			Quaternion quaternion2;
			LevelConfig.Active.loreleiSettings.firstPersonHandheldParams.Sample(this.m_fTimeInFirstPerson, 1f, out vector2, out quaternion2);
			if (vector2.sqrMagnitude > 0f)
			{
				Quaternion quaternion3 = this.m_qFirstPersonInitialRotation * Quaternion.Euler(-this.m_vFirstPersonCurrentLookAround.x, this.m_vFirstPersonCurrentLookAround.y, 0f);
				vector += quaternion3 * (Vector3.right * vector2.x);
				vector += quaternion3 * (Vector3.up * vector2.y);
				vector += quaternion3 * (Vector3.forward * vector2.z);
			}
		}
		return vector;
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x0009B9A0 File Offset: 0x00099BA0
	public Quaternion GetFirstPersonCameraRotation()
	{
		Quaternion quaternion = this.m_qFirstPersonInitialRotation * Quaternion.Euler(-this.m_vFirstPersonCurrentLookAround.x, this.m_vFirstPersonCurrentLookAround.y, 0f);
		if (this.m_nFirstPersonMode == LaserAim.FirstPersonMode.StrafeAndTurn)
		{
			Vector3 vector;
			Quaternion quaternion2;
			LevelConfig.Active.loreleiSettings.firstPersonHandheldParams.Sample(this.m_fTimeInFirstPerson, 1f, out vector, out quaternion2);
			quaternion *= quaternion2;
		}
		return quaternion;
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x0009BA0C File Offset: 0x00099C0C
	public void UpdateFirstPerson(float fDeltaTime, bool bIsPassiveLoop)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (bIsPassiveLoop)
		{
			if (!this.m_bFirstPersonPassiveBlock)
			{
				this.m_bFirstPersonPassiveBlock = true;
				if (this.m_hFirstPersonLookAroundProp != null)
				{
					this.m_hFirstPersonLookAroundProp.OnPassiveBlockBegin();
					return;
				}
			}
		}
		else if (this.m_bFirstPersonPassiveBlock)
		{
			this.m_bFirstPersonPassiveBlock = false;
			if (this.m_hFirstPersonLookAroundProp != null)
			{
				this.m_hFirstPersonLookAroundProp.OnPassiveBlockEnd();
				return;
			}
		}
		else
		{
			bool flag = this.m_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
			if (this.m_hFirstPersonLookAroundProp != null && !this.m_hFirstPersonLookAroundProp.exitButton)
			{
				flag = false;
			}
			if (this.m_nInteractRequestedAimMode != this.m_nLaserAimMode)
			{
				LaserAim.MODE nInteractRequestedAimMode = this.m_nInteractRequestedAimMode;
				if (nInteractRequestedAimMode != LaserAim.MODE.NONE)
				{
					if (nInteractRequestedAimMode == LaserAim.MODE.FIRSTPERSON)
					{
						this.m_fTimeInFirstPerson = 0f;
						this.m_fFirstPersonLookAroundVolume = 0f;
						this.m_vFirstPersonTargetLookAround = Vector2.zero;
						this.m_vFirstPersonCurrentLookAround = Vector2.zero;
						this.m_qFirstPersonInitialRotation = Quaternion.LookRotation(this.m_hTransform.forward, Vector3.up);
						TransitionSettings transitionSettings = null;
						if (this.m_nFirstPersonMode == LaserAim.FirstPersonMode.LookAround)
						{
							this.m_nHideMeshFlags |= Lorelei.HideFlag.FirstPerson;
						}
						if (this.m_hFirstPersonLookAroundProp != null)
						{
							transitionSettings = this.m_hFirstPersonLookAroundProp.overrideBeginTransition;
							this.m_hFirstPersonLookAroundProp.OnLookAroundActivate(this.GetLookFromPos(), out this.m_vFirstPersonTargetLookAround);
						}
						this.m_vFirstPersonCurrentLookAround = this.m_vFirstPersonTargetLookAround;
						if (this.m_hFirstPersonLookAroundProp != null)
						{
							LookAroundProp.Mode mode = this.m_hFirstPersonLookAroundProp.mode;
							if (mode != LookAroundProp.Mode.StrafeAndTurn)
							{
								if (mode != LookAroundProp.Mode.TankControl)
								{
									loreleiSettings.firstPersonLookAroundMoveSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
									loreleiSettings.firstPersonLookAroundMoveSound.PlayDedicated(0f, 0f);
									loreleiSettings.firstPersonLookAroundMoveSound.SetVolume(0f);
								}
								else
								{
									this.m_vFirstPersonTargetLookAround.x = this.m_hFirstPersonLookAroundProp.xAxisStartOffset;
									this.m_vFirstPersonCurrentLookAround = this.m_vFirstPersonTargetLookAround;
								}
							}
							else
							{
								this.m_vFirstPersonTargetLookAround.x = this.m_hFirstPersonLookAroundProp.xAxisStartOffset;
								this.m_vFirstPersonCurrentLookAround = this.m_vFirstPersonTargetLookAround;
								loreleiSettings.firstPersonStrafeTurnSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
								loreleiSettings.firstPersonStrafeTurnSound.PlayDedicated(0f, 0f);
								loreleiSettings.firstPersonStrafeTurnSound.SetVolume(0f);
							}
						}
						else
						{
							loreleiSettings.firstPersonLookAroundMoveSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
							loreleiSettings.firstPersonLookAroundMoveSound.PlayDedicated(0f, 0f);
							loreleiSettings.firstPersonLookAroundMoveSound.SetVolume(0f);
						}
						levelLogic.OnLoreleiAimBegin(this.m_nInteractRequestedAimMode, false, transitionSettings);
					}
				}
				else
				{
					this.m_nHideMeshFlags &= (Lorelei.HideFlag)(-17);
					this.m_hLastInteractInRange = InteractHandler.Instance.GetButtonInteractInRange(this.m_hTransform, false, null);
					loreleiSettings.firstPersonStrafeTurnSound.Stop(true, 0f, false);
					loreleiSettings.firstPersonLookAroundMoveSound.Stop(true, 0f, false);
					LaserAim.FirstPersonMode nFirstPersonMode = this.m_nFirstPersonMode;
					if (nFirstPersonMode - LaserAim.FirstPersonMode.StrafeAndTurn <= 1)
					{
						this.m_vFirstPersonTargetLookAround = Vector2.zero;
						this.m_vFirstPersonCurrentLookAround = Vector2.zero;
					}
					Interact interact = null;
					TransitionSettings transitionSettings2 = null;
					if (this.m_hFirstPersonLookAroundProp != null)
					{
						interact = this.m_hFirstPersonLookAroundProp.exitInteract;
						transitionSettings2 = this.m_hFirstPersonLookAroundProp.overrideEndTransition;
						this.m_hFirstPersonLookAroundProp.OnLookAroundDeactivate(this.m_vFirstPersonCurrentLookAround);
						this.m_hFirstPersonLookAroundProp = null;
					}
					levelLogic.OnLoreleiAimEnd(false, transitionSettings2);
					if (interact != null)
					{
						levelLogic.RequestInteract(interact, false);
					}
				}
				this.m_nLaserAimMode = this.m_nInteractRequestedAimMode;
			}
			if (this.m_nLaserAimMode == LaserAim.MODE.FIRSTPERSON)
			{
				this.m_fTimeInFirstPerson += fDeltaTime;
				switch (this.m_nFirstPersonMode)
				{
				case LaserAim.FirstPersonMode.LookAround:
				{
					if (flag)
					{
						this.m_nInteractRequestedAimMode = LaserAim.MODE.NONE;
						return;
					}
					Vector2 vFirstPersonTargetLookAround = this.m_vFirstPersonTargetLookAround;
					float firstPersonLookAroundRotationSpeed = loreleiSettings.firstPersonLookAroundRotationSpeed;
					if (this.m_hFirstPersonLookAroundProp != null)
					{
						this.m_hFirstPersonLookAroundProp.OnUpdate(fDeltaTime, this.m_hLoreleiInput.m_hMove.m_vInput, ref this.m_vFirstPersonTargetLookAround, ref firstPersonLookAroundRotationSpeed);
					}
					else
					{
						this.m_vFirstPersonTargetLookAround.x = this.m_vFirstPersonTargetLookAround.x + this.m_hLoreleiInput.m_hMove.m_vInput.y * fDeltaTime * firstPersonLookAroundRotationSpeed;
						this.m_vFirstPersonTargetLookAround.y = this.m_vFirstPersonTargetLookAround.y + this.m_hLoreleiInput.m_hMove.m_vInput.x * fDeltaTime * firstPersonLookAroundRotationSpeed;
						this.m_vFirstPersonTargetLookAround.x = Mathf.Clamp(this.m_vFirstPersonTargetLookAround.x, loreleiSettings.firstPersonLookAroundMinAngleX, loreleiSettings.firstPersonLookAroundMaxAngleX);
						if (loreleiSettings.firstPersonLookAroundMaxAngleSpanY > 0f)
						{
							this.m_vFirstPersonTargetLookAround.y = Mathf.Clamp(this.m_vFirstPersonTargetLookAround.y, -loreleiSettings.firstPersonLookAroundMaxAngleSpanY, loreleiSettings.firstPersonLookAroundMaxAngleSpanY);
						}
					}
					this.m_vFirstPersonCurrentLookAround = Vector2.Lerp(this.m_vFirstPersonCurrentLookAround, this.m_vFirstPersonTargetLookAround, fDeltaTime * loreleiSettings.firstPersonLookAroundLerp);
					float num = (this.m_vFirstPersonTargetLookAround - vFirstPersonTargetLookAround).magnitude / Mathf.Max(fDeltaTime, Mathf.Epsilon);
					float num2 = ((num > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num / firstPersonLookAroundRotationSpeed, 1f)) : 0f);
					this.m_fFirstPersonLookAroundVolume = Mathf.Lerp(this.m_fFirstPersonLookAroundVolume, num2, fDeltaTime * 12f);
					loreleiSettings.firstPersonLookAroundMoveSound.SetVolume(this.m_fFirstPersonLookAroundVolume);
					return;
				}
				case LaserAim.FirstPersonMode.StrafeAndTurn:
				{
					if (flag)
					{
						this.m_nInteractRequestedAimMode = LaserAim.MODE.NONE;
						return;
					}
					float num3 = loreleiSettings.firstPersonLookAroundRotationSpeed;
					if (this.m_hFirstPersonLookAroundProp != null && this.m_hFirstPersonLookAroundProp.overrideRotationSpeed > 0f)
					{
						num3 = this.m_hFirstPersonLookAroundProp.overrideRotationSpeed;
					}
					Vector2 vFirstPersonTargetLookAround2 = this.m_vFirstPersonTargetLookAround;
					this.m_vFirstPersonTargetLookAround.y = this.m_vFirstPersonTargetLookAround.y + this.m_hLoreleiInput.m_hMove.m_vInput.x * fDeltaTime * num3;
					this.m_vFirstPersonCurrentLookAround = Vector2.Lerp(this.m_vFirstPersonCurrentLookAround, this.m_vFirstPersonTargetLookAround, fDeltaTime * loreleiSettings.firstPersonLookAroundLerp);
					float num4 = (this.m_vFirstPersonTargetLookAround - vFirstPersonTargetLookAround2).magnitude / Mathf.Max(fDeltaTime, Mathf.Epsilon);
					float num5 = ((num4 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num4 / num3, 1f)) : 0f);
					this.m_fFirstPersonLookAroundVolume = Mathf.Lerp(this.m_fFirstPersonLookAroundVolume, num5, fDeltaTime * 12f);
					loreleiSettings.firstPersonStrafeTurnSound.SetVolume(this.m_fFirstPersonLookAroundVolume);
					this.m_hTransform.localRotation = this.m_qFirstPersonInitialRotation * Quaternion.Euler(0f, this.m_vFirstPersonCurrentLookAround.y, 0f);
					return;
				}
				case LaserAim.FirstPersonMode.RailAndZoom:
				{
					if (flag)
					{
						this.m_nInteractRequestedAimMode = LaserAim.MODE.NONE;
						return;
					}
					float firstPersonLookAroundRotationSpeed2 = loreleiSettings.firstPersonLookAroundRotationSpeed;
					if (this.m_hFirstPersonLookAroundProp != null)
					{
						this.m_hFirstPersonLookAroundProp.OnUpdate(fDeltaTime, this.m_hLoreleiInput.m_hMove.m_vInput, ref this.m_vFirstPersonTargetLookAround, ref firstPersonLookAroundRotationSpeed2);
						return;
					}
					break;
				}
				case LaserAim.FirstPersonMode.TankControl:
					if (flag)
					{
						this.m_nInteractRequestedAimMode = LaserAim.MODE.NONE;
						return;
					}
					this.m_vFirstPersonTargetLookAround.y = Vector3.SignedAngle(this.m_qFirstPersonInitialRotation * Vector3.forward, this.m_hTransform.forward, Vector3.up);
					this.m_vFirstPersonCurrentLookAround = this.m_vFirstPersonTargetLookAround;
					break;
				default:
					return;
				}
			}
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x0009C124 File Offset: 0x0009A324
	private void UpdateLaserLight(float fDeltaTime)
	{
		if (this.loreleiLaserLight == null)
		{
			return;
		}
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (this.m_nLaserAimMode == LaserAim.MODE.FIRSTPERSON)
		{
			this.m_nLaserLightRequestedState = Lorelei.LASERLIGHTSTATE.FIRSTPERSON;
		}
		else
		{
			this.m_nLaserLightRequestedState = Lorelei.LASERLIGHTSTATE.IDLE;
			if (this.m_hLastInteractInRange != null && !this.m_hLastInteractInRange.IsAutoInteract())
			{
				this.m_nLaserLightRequestedState = Lorelei.LASERLIGHTSTATE.INTERACT;
			}
		}
		if (this.m_nLaserLightCurrentState != this.m_nLaserLightRequestedState)
		{
			this.m_fLaserLightIntensityScaler -= fDeltaTime / Mathf.Max(loreleiSettings.laserLightFadeTime, Mathf.Epsilon);
			if (this.m_fLaserLightIntensityScaler < 0f)
			{
				this.m_nLaserLightCurrentState = this.m_nLaserLightRequestedState;
				switch (this.m_nLaserLightCurrentState)
				{
				case Lorelei.LASERLIGHTSTATE.IDLE:
					this.loreleiLaserLight.range = loreleiSettings.laserLightIdleRange;
					this.loreleiLaserLight.spotAngle = loreleiSettings.laserLightIdleSpotAngle;
					break;
				case Lorelei.LASERLIGHTSTATE.INTERACT:
					this.loreleiLaserLight.range = loreleiSettings.laserLightInteractRange;
					this.loreleiLaserLight.spotAngle = loreleiSettings.laserLightInteractSpotAngle;
					break;
				case Lorelei.LASERLIGHTSTATE.FIRSTPERSON:
					this.loreleiLaserLight.range = loreleiSettings.laserLightFirstPersonRange;
					this.loreleiLaserLight.spotAngle = loreleiSettings.laserLightFirstPersonSpotAngle;
					break;
				}
			}
		}
		else
		{
			this.m_fLaserLightIntensityScaler += fDeltaTime / Mathf.Max(loreleiSettings.laserLightFadeTime, Mathf.Epsilon);
		}
		this.m_fLaserLightIntensityScaler = Mathf.Clamp01(this.m_fLaserLightIntensityScaler);
		float num = 0f;
		switch (this.m_nLaserLightCurrentState)
		{
		case Lorelei.LASERLIGHTSTATE.IDLE:
			num = loreleiSettings.laserLightIdleIntensity;
			this.m_hLaserLightTransform.localPosition = this.m_hLaserEyesRayOrigin.position;
			this.m_hLaserLightTransform.localRotation = this.m_hLaserEyesRayOrigin.rotation;
			break;
		case Lorelei.LASERLIGHTSTATE.INTERACT:
			num = loreleiSettings.laserLightInteractIntensity;
			this.m_hLaserLightTransform.localPosition = this.m_hLaserEyesRayOrigin.position;
			this.m_hLaserLightTransform.localRotation = this.m_hLaserEyesRayOrigin.rotation;
			break;
		case Lorelei.LASERLIGHTSTATE.FIRSTPERSON:
			num = loreleiSettings.laserLightFirstPersonIntensity;
			this.m_hLaserLightTransform.localPosition = this.m_hLaserEyesRayOrigin.position + this.m_hLaserEyesRayOrigin.forward * loreleiSettings.laserLightFirstPersonOffsetZ;
			this.m_hLaserLightTransform.localRotation = this.m_hLaserEyesRayOrigin.rotation;
			break;
		}
		num += Mathf.Lerp(-loreleiSettings.laserLightIntensityFlicker, loreleiSettings.laserLightIntensityFlicker, global::UnityEngine.Random.value);
		num *= this.m_fLaserLightIntensityScaler;
		this.loreleiLaserLight.intensity = num;
		this.loreleiLaserLight.enabled = this.m_bLaserEyesActivated;
	}

	// Token: 0x04001577 RID: 5495
	private const float THE_END_ACHIEVEMENT_POST_DELAY = 3f;

	// Token: 0x04001578 RID: 5496
	public const string UICategoryLorelei = "HUD_Lorelei_";

	// Token: 0x04001579 RID: 5497
	public const string UICategoryMiniView = "MiniView_";

	// Token: 0x0400157A RID: 5498
	[Space(10f)]
	public Transform loreleiLeftEye;

	// Token: 0x0400157B RID: 5499
	public Transform loreleiRightEye;

	// Token: 0x0400157C RID: 5500
	public Transform loreleiLaserBase;

	// Token: 0x0400157D RID: 5501
	public Material loreleiSunglassesEmissive;

	// Token: 0x0400157E RID: 5502
	public Transform lastComputerTransform;

	// Token: 0x0400157F RID: 5503
	[Space(10f)]
	public List<Renderer> dynamicValuesRenderers = new List<Renderer>();

	// Token: 0x04001580 RID: 5504
	[Space(10f)]
	public Light loreleiLaserLight;

	// Token: 0x04001581 RID: 5505
	private LoreleiInput m_hLoreleiInput = new LoreleiInput();

	// Token: 0x04001582 RID: 5506
	private SGGyroInput.GyroInputHandle m_hGyroInputHandle;

	// Token: 0x04001583 RID: 5507
	private bool m_bGyroscopeEnabled;

	// Token: 0x04001584 RID: 5508
	private bool m_bInitiated;

	// Token: 0x04001585 RID: 5509
	private bool m_bGlassesFound;

	// Token: 0x04001586 RID: 5510
	private bool m_bIsWearingJacket;

	// Token: 0x04001587 RID: 5511
	private bool m_bLaserEyesActivated;

	// Token: 0x04001588 RID: 5512
	[ColorUsage(true, true)]
	private Color m_clrLaserEyesDisabledColor01 = Color.black;

	// Token: 0x04001589 RID: 5513
	[ColorUsage(true, true)]
	private Color m_clrLaserEyesDisabledColor02 = Color.black;

	// Token: 0x0400158A RID: 5514
	private bool m_bLaserDetectorsActivated;

	// Token: 0x0400158B RID: 5515
	private bool m_bRequireNoInput;

	// Token: 0x0400158C RID: 5516
	private bool m_bPostDoorInteract;

	// Token: 0x0400158D RID: 5517
	private float m_fRequireNoInputTimer;

	// Token: 0x0400158E RID: 5518
	private float m_fInputBlockTotalTime;

	// Token: 0x0400158F RID: 5519
	private float m_fInputBlockRemainingTime;

	// Token: 0x04001590 RID: 5520
	private bool m_bInputBlockTurnPending;

	// Token: 0x04001591 RID: 5521
	private bool m_bInputBlockForceNoAdditive;

	// Token: 0x04001592 RID: 5522
	private Vector3 m_vInputBlockTurnTargetDir = Vector3.forward;

	// Token: 0x04001593 RID: 5523
	private bool m_bIsColliding;

	// Token: 0x04001594 RID: 5524
	private bool m_bSlidePreventionWalkStop;

	// Token: 0x04001595 RID: 5525
	private float m_fTimeSinceSlidePrevention = float.MaxValue;

	// Token: 0x04001596 RID: 5526
	private Vector2 m_vSlidePreventionLookAround = Vector2.zero;

	// Token: 0x04001597 RID: 5527
	private float m_fCurrentWalkValue;

	// Token: 0x04001598 RID: 5528
	private int m_nRunningQuota;

	// Token: 0x04001599 RID: 5529
	private float m_fRunCoolDown;

	// Token: 0x0400159A RID: 5530
	private float m_fCurrentRunValue;

	// Token: 0x0400159B RID: 5531
	private int m_nRequiredStepsBeforeRunning;

	// Token: 0x0400159C RID: 5532
	private float m_fTimeSinceRunning = float.MaxValue;

	// Token: 0x0400159D RID: 5533
	private bool m_bNeedsToPee;

	// Token: 0x0400159E RID: 5534
	private bool m_bNeedsToPeeAnimationRequested;

	// Token: 0x0400159F RID: 5535
	private float m_fNeedsToPeeAnimationDelay = float.MaxValue;

	// Token: 0x040015A0 RID: 5536
	private float m_fNeedsToPeeAnimationLastDelay = float.MaxValue;

	// Token: 0x040015A1 RID: 5537
	private LoreleiBodyFunctions m_hBodyFunctions = new LoreleiBodyFunctions();

	// Token: 0x040015A2 RID: 5538
	private Lorelei.TANKACTION m_nTankControlAction;

	// Token: 0x040015A3 RID: 5539
	private Lorelei.TANKTURNSLOWDOWN m_nTankControlSlowDown;

	// Token: 0x040015A4 RID: 5540
	private float m_fTankControlAnimSpeed;

	// Token: 0x040015A5 RID: 5541
	private float m_fTankControlRotateSpeed;

	// Token: 0x040015A6 RID: 5542
	private float m_fTimeSinceTankTurnBegin;

	// Token: 0x040015A7 RID: 5543
	private float m_fTankControlTargetRotation;

	// Token: 0x040015A8 RID: 5544
	private float m_fTankControlCurrentRotation;

	// Token: 0x040015A9 RID: 5545
	private Vector3 m_vTankControlInitialDirection = Vector3.forward;

	// Token: 0x040015AA RID: 5546
	private float m_fTankControlTargetWalkScaler;

	// Token: 0x040015AB RID: 5547
	private float m_fTankControlCurrentWalkScaler;

	// Token: 0x040015AC RID: 5548
	private float m_fTimeSinceTankControlInput;

	// Token: 0x040015AD RID: 5549
	private float m_fTimeSinceTankControlTurnComplete = float.MaxValue;

	// Token: 0x040015AE RID: 5550
	private float m_fTurnDeltaAngle;

	// Token: 0x040015AF RID: 5551
	private float m_fTurnWalkScaler = 1f;

	// Token: 0x040015B0 RID: 5552
	private float m_fCurrentTurnLeanValue;

	// Token: 0x040015B1 RID: 5553
	private bool m_bWalkStopSlowDown;

	// Token: 0x040015B2 RID: 5554
	private bool m_bAdditiveStopAnimPending;

	// Token: 0x040015B3 RID: 5555
	private float m_fCurrentMoveSpeed;

	// Token: 0x040015B4 RID: 5556
	private float m_fStandingStillTimer;

	// Token: 0x040015B5 RID: 5557
	private float m_fSlidingAgainstWallTimer;

	// Token: 0x040015B6 RID: 5558
	private float m_fPostWalkSlideSpeed;

	// Token: 0x040015B7 RID: 5559
	private float m_fPostWalkSlideTotalTime;

	// Token: 0x040015B8 RID: 5560
	private float m_fPostWalkSlideRemainingTime;

	// Token: 0x040015B9 RID: 5561
	private float m_fTargetSlopeAngle;

	// Token: 0x040015BA RID: 5562
	private float m_fCurrentSlopeAngle;

	// Token: 0x040015BB RID: 5563
	private float m_fTargetWalkSlopeScaler = 1f;

	// Token: 0x040015BC RID: 5564
	private float m_fCurrentWalkSlopeScaler = 1f;

	// Token: 0x040015BD RID: 5565
	private bool m_bLastFrameStrafeInProgress;

	// Token: 0x040015BE RID: 5566
	private float m_fStrafeSlowdownInterpolator = 1f;

	// Token: 0x040015BF RID: 5567
	private Vector3 m_vLastStrafeDirection = Vector3.forward;

	// Token: 0x040015C0 RID: 5568
	private Vector3 m_vStrafeBeginDirection = Vector3.forward;

	// Token: 0x040015C1 RID: 5569
	private Vector3 m_vPrevWalkDir = Vector3.forward;

	// Token: 0x040015C2 RID: 5570
	private Vector3 m_vTargetWalkDir = Vector3.forward;

	// Token: 0x040015C3 RID: 5571
	private Vector3 m_vCurrentWalkDir = Vector3.forward;

	// Token: 0x040015C4 RID: 5572
	private Vector3 m_vMovementCameraForwardXZ = Vector3.forward;

	// Token: 0x040015C5 RID: 5573
	private bool m_bSmoothCameraForward;

	// Token: 0x040015C6 RID: 5574
	private Vector2 m_vSmoothCameraForwardInput = Vector2.zero;

	// Token: 0x040015C7 RID: 5575
	private float m_fTimeSinceSmoothCameraForwardEnded = float.MaxValue;

	// Token: 0x040015C8 RID: 5576
	private Vector3 m_vPos = Vector3.zero;

	// Token: 0x040015C9 RID: 5577
	private Vector3 m_vPrevPos = Vector3.zero;

	// Token: 0x040015CA RID: 5578
	private Quaternion m_qPrevRotation = Quaternion.identity;

	// Token: 0x040015CB RID: 5579
	private float m_fLastFrameRotationVelocity;

	// Token: 0x040015CC RID: 5580
	private float m_fLastFrameTranslateVelocity;

	// Token: 0x040015CD RID: 5581
	private Vector3 m_vLastFrameDeltaMove = Vector3.zero;

	// Token: 0x040015CE RID: 5582
	private Vector3 m_vLastFrameRequestedMoveDelta = Vector3.zero;

	// Token: 0x040015CF RID: 5583
	private float m_fEyeHeight = 1.7f;

	// Token: 0x040015D0 RID: 5584
	private float m_fDistanceBetweenEyes;

	// Token: 0x040015D1 RID: 5585
	private Transform m_hTransform;

	// Token: 0x040015D2 RID: 5586
	private Transform m_hHeadTransform;

	// Token: 0x040015D3 RID: 5587
	private Transform m_hEarRingTransform;

	// Token: 0x040015D4 RID: 5588
	private CharacterController m_hCharacterController;

	// Token: 0x040015D5 RID: 5589
	private bool m_bIsRudiInSameRoom;

	// Token: 0x040015D6 RID: 5590
	private Vector3 m_vInitialPos = Vector3.zero;

	// Token: 0x040015D7 RID: 5591
	private Quaternion m_qInitialRot = Quaternion.identity;

	// Token: 0x040015D8 RID: 5592
	private RaycastHit m_hGroundRaycastHit;

	// Token: 0x040015D9 RID: 5593
	private Ray m_hGroundCheckRay;

	// Token: 0x040015DA RID: 5594
	private Animator m_hAnimator;

	// Token: 0x040015DB RID: 5595
	private float m_fAnimMoveVelocityScaler;

	// Token: 0x040015DC RID: 5596
	private float m_fCurrentAnimMoveVelocity;

	// Token: 0x040015DD RID: 5597
	private float m_fCurrentAnimWalkTurnLeftAngle;

	// Token: 0x040015DE RID: 5598
	private float m_fCurrentAnimWalkTurnRightAngle;

	// Token: 0x040015DF RID: 5599
	private Vector3 m_vCurrentAnimMoveParams = Vector3.zero;

	// Token: 0x040015E0 RID: 5600
	private float m_fSmoothedMoveInputMagnitude;

	// Token: 0x040015E1 RID: 5601
	private LoreleiAnimHandler m_hAnimEventHandler;

	// Token: 0x040015E2 RID: 5602
	private Lorelei.HideFlag m_nHideMeshFlags;

	// Token: 0x040015E3 RID: 5603
	private bool m_bLoreleiMeshVisible = true;

	// Token: 0x040015E4 RID: 5604
	private CharacterVisualMode m_hVisualModeScript;

	// Token: 0x040015E5 RID: 5605
	private CharacterVisualMode.Mode m_nCurrentVisualMode;

	// Token: 0x040015E6 RID: 5606
	private List<RendererMaterialProperties> m_hLoreleiScreenSpaceMaterials;

	// Token: 0x040015E7 RID: 5607
	private int m_nInitialRoomID = -1;

	// Token: 0x040015E8 RID: 5608
	private float m_fTimeSinceRoomChange;

	// Token: 0x040015E9 RID: 5609
	private RoomParent m_hCurrentRoomInstance;

	// Token: 0x040015EA RID: 5610
	private bool m_bSpaceJumpPending;

	// Token: 0x040015EB RID: 5611
	private SpaceParent m_hSpaceJumpTarget;

	// Token: 0x040015EC RID: 5612
	private SpaceParent m_hCurrentSpaceInstance;

	// Token: 0x040015ED RID: 5613
	private bool m_bTeleportPending;

	// Token: 0x040015EE RID: 5614
	private bool m_bTeleportKeepAnim;

	// Token: 0x040015EF RID: 5615
	private int m_nTeleportPendingRoomID = -1;

	// Token: 0x040015F0 RID: 5616
	private Door m_hTeleportDoorScript;

	// Token: 0x040015F1 RID: 5617
	private Vector3 m_vTeleportLoreleiPos = Vector3.zero;

	// Token: 0x040015F2 RID: 5618
	private Quaternion m_qTeleportLoreleiRot = Quaternion.identity;

	// Token: 0x040015F3 RID: 5619
	private Interact m_hPendingInteract;

	// Token: 0x040015F4 RID: 5620
	private string m_sPendingInteractDialog = string.Empty;

	// Token: 0x040015F5 RID: 5621
	private Interact m_hLastAutoInteract;

	// Token: 0x040015F6 RID: 5622
	private Interact m_hLastInteractInRange;

	// Token: 0x040015F7 RID: 5623
	private Interact m_hClosestLaserInteract;

	// Token: 0x040015F8 RID: 5624
	private Interact m_hIntroInteract;

	// Token: 0x040015F9 RID: 5625
	private Interact m_hTheEndInteract;

	// Token: 0x040015FA RID: 5626
	private Interact m_hGameOverInteract;

	// Token: 0x040015FB RID: 5627
	private Interact m_hInventoryInteract;

	// Token: 0x040015FC RID: 5628
	private Interact m_hInsertDiscInteract;

	// Token: 0x040015FD RID: 5629
	private Interact m_hBuildNotesInteract;

	// Token: 0x040015FE RID: 5630
	private Interact m_hObservationInteract;

	// Token: 0x040015FF RID: 5631
	private Interact m_hContemplateInteract;

	// Token: 0x04001600 RID: 5632
	private float m_fTimeSinceContemplate = float.MaxValue;

	// Token: 0x04001601 RID: 5633
	private float m_fContemplateMusicVolume;

	// Token: 0x04001602 RID: 5634
	private float m_fContemplateSubTrackVolume;

	// Token: 0x04001603 RID: 5635
	private float m_fContemplateSoundEffectVolume;

	// Token: 0x04001604 RID: 5636
	private Interact m_hReturnToInteract;

	// Token: 0x04001605 RID: 5637
	private List<Interact> m_hBackToBackInteracts = new List<Interact>();

	// Token: 0x04001606 RID: 5638
	private List<Interact> m_hPendingInteractQueue = new List<Interact>();

	// Token: 0x04001607 RID: 5639
	private List<Interact> m_hAutoEnabledInteracts = new List<Interact>();

	// Token: 0x04001608 RID: 5640
	private bool m_bInventoryEnabled;

	// Token: 0x04001609 RID: 5641
	private bool m_bCloseBagPostInteract;

	// Token: 0x0400160A RID: 5642
	private string m_sInteractQueuedPlayAnimation = string.Empty;

	// Token: 0x0400160B RID: 5643
	private Observer m_hInteractRequestedObserver;

	// Token: 0x0400160C RID: 5644
	private LaserAim.MODE m_nInteractRequestedAimMode = LaserAim.MODE.NONE;

	// Token: 0x0400160D RID: 5645
	private bool m_bInteractDirectionInputReleasePending;

	// Token: 0x0400160E RID: 5646
	private SGMenuNavigator m_hInteractNavigation = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x0400160F RID: 5647
	private float m_fTimeSinceInteractBegin = float.MaxValue;

	// Token: 0x04001610 RID: 5648
	private float m_fTimeSinceInteractFinished = float.MaxValue;

	// Token: 0x04001611 RID: 5649
	private List<InventoryItem> m_hInteractDebugSolveItems = new List<InventoryItem>();

	// Token: 0x04001612 RID: 5650
	private float m_fTimeSinceGameOverRespawn;

	// Token: 0x04001613 RID: 5651
	private static Collider[] l_hColliderQueryCache = new Collider[16];

	// Token: 0x04001614 RID: 5652
	private LaserAim.MODE m_nLaserAimMode = LaserAim.MODE.NONE;

	// Token: 0x04001615 RID: 5653
	private LookAroundProp m_hFirstPersonLookAroundProp;

	// Token: 0x04001616 RID: 5654
	private Quaternion m_qFirstPersonInitialRotation = Quaternion.identity;

	// Token: 0x04001617 RID: 5655
	private LaserAim.FirstPersonMode m_nFirstPersonMode;

	// Token: 0x04001618 RID: 5656
	private float m_fTimeInFirstPerson;

	// Token: 0x04001619 RID: 5657
	private float m_fFirstPersonLookAroundVolume;

	// Token: 0x0400161A RID: 5658
	private Vector2 m_vFirstPersonTargetLookAround = Vector2.zero;

	// Token: 0x0400161B RID: 5659
	private Vector2 m_vFirstPersonCurrentLookAround = Vector2.zero;

	// Token: 0x0400161C RID: 5660
	private Transform m_hLaserEyesRayOrigin;

	// Token: 0x0400161D RID: 5661
	private Transform m_hLaserLightTransform;

	// Token: 0x0400161E RID: 5662
	private float m_fLaserLightIntensityScaler;

	// Token: 0x0400161F RID: 5663
	private Lorelei.LASERLIGHTSTATE m_nLaserLightCurrentState;

	// Token: 0x04001620 RID: 5664
	private Lorelei.LASERLIGHTSTATE m_nLaserLightRequestedState;

	// Token: 0x04001621 RID: 5665
	private DateTime m_gameStartTimeStamp = DateTime.Now;

	// Token: 0x04001622 RID: 5666
	private int m_nLaserEyesEventFlickerCount = -1;

	// Token: 0x04001623 RID: 5667
	private float m_fLaserEyesFlickerValue = 1f;

	// Token: 0x04001624 RID: 5668
	private int m_nLastLaserEyesFlickerCurveIndex = -1;

	// Token: 0x04001625 RID: 5669
	private float m_fLaserEyesFlickerTime = float.MaxValue;

	// Token: 0x04001626 RID: 5670
	private float m_fLaserEyesFlickerDelay = float.MaxValue;

	// Token: 0x04001627 RID: 5671
	private float m_fLaserEyesFlickerDuration = float.MaxValue;

	// Token: 0x04001628 RID: 5672
	private int m_nLastLaserDetectorReactIndex = -1;

	// Token: 0x04001629 RID: 5673
	private float m_fLaserDetectorReactDelay = float.MaxValue;

	// Token: 0x0400162A RID: 5674
	private int m_nLastLaserEyesFlickerSameCount;

	// Token: 0x0400162B RID: 5675
	private Transform m_hCutsceneLaserEyesRayOrigin;

	// Token: 0x0400162C RID: 5676
	private Lorelei.FlickerEffectEye m_nLastLaserEyesFlickerSpawnID = Lorelei.FlickerEffectEye.Both;

	// Token: 0x0400162D RID: 5677
	private const float WALKTURN_MIN_DURATION = 0.2f;

	// Token: 0x0400162E RID: 5678
	private const float WALKTURN_MAX_DURATION = 0.33f;

	// Token: 0x0400162F RID: 5679
	private const float WALKTURN_STOP_THRESHOLD = 0.2f;

	// Token: 0x04001630 RID: 5680
	private const float WALKTURN_STOP_BLOCKTIME = 0.3f;

	// Token: 0x04001631 RID: 5681
	private float m_fWalkTurnLeftAngle;

	// Token: 0x04001632 RID: 5682
	private float m_fWalkTurnRightAngle;

	// Token: 0x04001633 RID: 5683
	private float m_fWalkTurnDuration = 0.2f;

	// Token: 0x04001634 RID: 5684
	private bool m_bWalkTurnIsLeft;

	// Token: 0x04001635 RID: 5685
	private bool m_bWalkTurnComplete = true;

	// Token: 0x04001636 RID: 5686
	private bool m_bWalkTurnSlowDown;

	// Token: 0x04001637 RID: 5687
	private bool m_bWalkTurnInProgress;

	// Token: 0x04001638 RID: 5688
	private bool m_bWalkTurnStopPending;

	// Token: 0x04001639 RID: 5689
	private bool m_bWalkTurnFinishRequest;

	// Token: 0x0400163A RID: 5690
	private bool m_bWalkTurnStopInProgress;

	// Token: 0x0400163B RID: 5691
	private Vector3 m_vWalkTurnBeginDir = Vector3.forward;

	// Token: 0x0400163C RID: 5692
	private Vector3 m_vWalkTurnTargetDir = Vector3.forward;

	// Token: 0x0400163D RID: 5693
	private float m_fTimeSinceWalkTurnStop = float.MaxValue;

	// Token: 0x0400163E RID: 5694
	private float m_fTimeSinceWalkTurnBegin = float.MaxValue;

	// Token: 0x0400163F RID: 5695
	private float m_fCurrentSFXVolume = 1f;

	// Token: 0x04001640 RID: 5696
	private float m_fCurrentMusicVolume = 1f;

	// Token: 0x04001641 RID: 5697
	private float m_fCurrentSubTrackVolume = 1f;

	// Token: 0x04001642 RID: 5698
	private float m_fMiniViewLookRotationSpeed;

	// Token: 0x04001643 RID: 5699
	private Quaternion m_qCurrentMiniViewLookRotation = Quaternion.identity;

	// Token: 0x04001644 RID: 5700
	private Interact m_hPOICurrentTarget;

	// Token: 0x04001645 RID: 5701
	private Vector2 m_vPOITargetAngles = Vector2.zero;

	// Token: 0x04001646 RID: 5702
	private Vector2 m_vPOICurrentAngles = Vector2.zero;

	// Token: 0x04001647 RID: 5703
	private bool m_bFirstPersonPassiveBlock;

	// Token: 0x0200040D RID: 1037
	private enum TANKACTION
	{
		// Token: 0x040029BD RID: 10685
		None,
		// Token: 0x040029BE RID: 10686
		Forward,
		// Token: 0x040029BF RID: 10687
		Backwards,
		// Token: 0x040029C0 RID: 10688
		Turn
	}

	// Token: 0x0200040E RID: 1038
	private enum TANKTURNSLOWDOWN
	{
		// Token: 0x040029C2 RID: 10690
		None,
		// Token: 0x040029C3 RID: 10691
		Pending,
		// Token: 0x040029C4 RID: 10692
		InProgress
	}

	// Token: 0x0200040F RID: 1039
	private enum HideFlag
	{
		// Token: 0x040029C6 RID: 10694
		None,
		// Token: 0x040029C7 RID: 10695
		Respawn,
		// Token: 0x040029C8 RID: 10696
		Not_Used,
		// Token: 0x040029C9 RID: 10697
		Cutscene = 4,
		// Token: 0x040029CA RID: 10698
		Interact = 8,
		// Token: 0x040029CB RID: 10699
		FirstPerson = 16
	}

	// Token: 0x02000410 RID: 1040
	private enum LASERLIGHTSTATE
	{
		// Token: 0x040029CD RID: 10701
		NONE,
		// Token: 0x040029CE RID: 10702
		IDLE,
		// Token: 0x040029CF RID: 10703
		INTERACT,
		// Token: 0x040029D0 RID: 10704
		FIRSTPERSON
	}

	// Token: 0x02000411 RID: 1041
	public class LORELEISAVESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001F1D RID: 7965 RVA: 0x000F27DC File Offset: 0x000F09DC
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.fGameTime = hBinaryReader.ReadSingle();
			this.nCurrentRoomID = hBinaryReader.ReadInt32();
			this.nGameStartTimeStamp = hBinaryReader.ReadInt64();
			this.nRunningQuota = hBinaryReader.ReadInt32();
			this.fBladderLevel = hBinaryReader.ReadSingle();
			this.fTimeSinceRudiInteraction = hBinaryReader.ReadSingle();
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x000F2834 File Offset: 0x000F0A34
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.fGameTime);
			hBinaryWriter.Write(this.nCurrentRoomID);
			hBinaryWriter.Write(this.nGameStartTimeStamp);
			hBinaryWriter.Write(this.nRunningQuota);
			hBinaryWriter.Write(this.fBladderLevel);
			hBinaryWriter.Write(this.fTimeSinceRudiInteraction);
		}

		// Token: 0x040029D1 RID: 10705
		public float fGameTime;

		// Token: 0x040029D2 RID: 10706
		public int nCurrentRoomID = -1;

		// Token: 0x040029D3 RID: 10707
		public long nGameStartTimeStamp;

		// Token: 0x040029D4 RID: 10708
		public int nRunningQuota;

		// Token: 0x040029D5 RID: 10709
		public float fBladderLevel;

		// Token: 0x040029D6 RID: 10710
		public float fTimeSinceRudiInteraction;
	}

	// Token: 0x02000412 RID: 1042
	private enum FlickerEffectEye
	{
		// Token: 0x040029D8 RID: 10712
		Left,
		// Token: 0x040029D9 RID: 10713
		Right,
		// Token: 0x040029DA RID: 10714
		Both
	}
}
