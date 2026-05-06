using System;
using System.Collections.Generic;
using System.IO;
using Pathfinding;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000DD RID: 221
public class MazeManLogic : MonoBehaviour
{
	// Token: 0x17000040 RID: 64
	// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00049095 File Offset: 0x00047295
	public static MazeManLogic Instance
	{
		get
		{
			return MazeManLogic.l_hInstance;
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0004909C File Offset: 0x0004729C
	public static bool IsInitiated
	{
		get
		{
			return MazeManLogic.l_hInstance != null;
		}
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x000490A9 File Offset: 0x000472A9
	public MazeManConfig GetConfig()
	{
		return this.config;
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x000490B4 File Offset: 0x000472B4
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			MazeManLogic.MAZEMANSTATE mazemanstate = (MazeManLogic.MAZEMANSTATE)objectstate;
			this.m_bIsMazeManReleased = mazemanstate.bMazeManReleased;
			this.m_bHasNextMazeManSpawned = mazemanstate.bHasNextMazeManSpawned;
			this.m_fDelayBeforeNextMazeMan = mazemanstate.fDelayBeforeNextMazeMan;
			for (int i = 0; i < this.triggerRooms.Count; i++)
			{
				this.triggerRooms[i].firstSpawnCount = mazemanstate.hTriggerRoomFirstSpawnCount[i];
			}
			this.OnReset(true);
		}
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x00049138 File Offset: 0x00047338
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MazeManLogic.MAZEMANSTATE mazemanstate = new MazeManLogic.MAZEMANSTATE();
		mazemanstate.bMazeManReleased = this.m_bIsMazeManReleased;
		mazemanstate.bHasNextMazeManSpawned = this.m_bHasNextMazeManSpawned;
		mazemanstate.fDelayBeforeNextMazeMan = this.m_fDelayBeforeNextMazeMan;
		for (int i = 0; i < this.triggerRooms.Count; i++)
		{
			mazemanstate.hTriggerRoomFirstSpawnCount.Add(this.triggerRooms[i].firstSpawnCount);
		}
		hSaveData.hObjectStates.Add(this, mazemanstate);
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x000491B0 File Offset: 0x000473B0
	public void Init()
	{
		if (MazeManLogic.l_hInstance != null)
		{
			return;
		}
		MazeManLogic.l_hInstance = this;
		base.gameObject.GetComponentsInChildren<RoomParent>(this.m_hObservationRooms);
		CutsceneHandler.Instance.RegisterCutsceneAsset(this.cutsceneApproachLeft);
		CutsceneHandler.Instance.RegisterCutsceneAsset(this.cutsceneApproachRight);
		CutsceneHandler.Instance.RegisterCutsceneAsset(this.cutsceneApproachFront);
		CutsceneHandler.Instance.RegisterCutsceneAsset(this.cutsceneApproachBehind);
		if (this.config.gameplayPrefab != null)
		{
			this.m_hMazeManInst = global::UnityEngine.Object.Instantiate<GameObject>(this.config.gameplayPrefab);
			this.m_hParentTransform = new GameObject("MazeManParent").transform;
			SceneManager.MoveGameObjectToScene(this.m_hMazeManInst, base.gameObject.scene);
			SceneManager.MoveGameObjectToScene(this.m_hParentTransform.gameObject, base.gameObject.scene);
			this.config.gameplayPrefab.TryGetComponent<RoomCameraModifier>(out this.m_hRoomCameraModifier);
			RoomCameraModifier roomCameraModifier;
			if (this.m_hMazeManInst.TryGetComponent<RoomCameraModifier>(out roomCameraModifier))
			{
				global::UnityEngine.Object.DestroyImmediate(roomCameraModifier);
			}
			this.m_hAnimator = this.m_hMazeManInst.GetComponentInChildren<Animator>(true);
			this.m_hAnimator.Ext_SetKeepAnimatorStateOnDisable(true);
			this.m_hGradientOverlayCenterOverride = this.m_hMazeManInst.GetComponentInChildren<SGGradientOverlayCenterOverride>(true);
			this.m_hSubTrackModifier = this.m_hMazeManInst.GetComponentInChildren<SubTrackModifier>(true);
			this.m_hVisualModeScript = this.m_hMazeManInst.GetComponentInChildren<CharacterVisualMode>(true);
			for (int i = 0; i < this.m_hVisualModeScript.ghostRenderers.Count; i++)
			{
				Renderer renderer = this.m_hVisualModeScript.ghostRenderers[i];
				if (renderer != null && renderer.name.CompareTo("Mazeman_Head") == 0)
				{
					this.m_hHeadMeshFilter = renderer.GetComponent<MeshFilter>();
					break;
				}
			}
			if (this.m_hSubTrackModifier != null)
			{
				this.m_hSubTrackModifier.Init(null);
			}
		}
		if (this.config.pathfindPrefab != null)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.config.pathfindPrefab);
			this.m_hPathAITransform = gameObject.transform;
			this.m_hPathAI = gameObject.GetComponent<AIPath>();
			SceneManager.MoveGameObjectToScene(gameObject, base.gameObject.scene);
		}
		for (int j = 0; j < this.triggerRooms.Count; j++)
		{
			this.triggerRooms[j].chanceOfSpawn = this.config.triggerRoomInitalChanceOfSpawn.GetRandom();
		}
		if (this.observationQuestionInteract != null)
		{
			this.observationQuestionInteract.SetIncludeInSaveGame(false);
			GameObject gameObject2 = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(this.observationQuestionInteract.gameObject, "Mazeman_Head", true);
			if (gameObject2 != null)
			{
				this.m_hInterrogationMazeManHead = gameObject2.GetComponent<MeshFilter>();
			}
		}
		if (this.observationFailInteract != null)
		{
			Interact interact = this.observationFailInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		}
		if (this.observationSuccessInteract != null)
		{
			Interact interact2 = this.observationSuccessInteract;
			interact2.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact2.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact3 = this.observationSuccessInteract;
			interact3.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact3.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			for (int k = 0; k < this.observationSuccessInteract.hDialogs.Count; k++)
			{
				Interact.DIALOG dialog = this.observationSuccessInteract.hDialogs[k];
				Interact.DIALOG.TEXTMODE nTextMode = dialog.nTextMode;
				if (nTextMode != Interact.DIALOG.TEXTMODE.Inventory)
				{
					if (nTextMode == Interact.DIALOG.TEXTMODE.Document && dialog.hDocuments.Count > 0)
					{
						this.m_hInterrogationScriptDocumentDialog = dialog.hDocuments[0];
						this.m_hCopyContemplateScriptFromDialog = dialog;
					}
				}
				else
				{
					List<Interact.EVENT> eventsOfType = dialog.GetEventsOfType(Interact.EVENT.TYPE.ItemAdd, false);
					if (eventsOfType.Count > 0)
					{
						this.m_hInterrogationScriptItemEvent = eventsOfType[0];
					}
				}
			}
		}
		this.m_hInterrogationMusic = new InterrogationMusic();
		this.m_hInterrogationMusic.Init(this);
		for (int l = 0; l < this.musicScenarios.Count; l++)
		{
			MazeManLogic.MusicScenario musicScenario = this.musicScenarios[l];
			if (!(musicScenario.triggerInteract == null))
			{
				switch (musicScenario.triggerType)
				{
				case MazeManLogic.MusicScenario.TriggerType.InteractBegin:
				{
					Interact triggerInteract = musicScenario.triggerInteract;
					triggerInteract.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(triggerInteract.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
					break;
				}
				case MazeManLogic.MusicScenario.TriggerType.InteractComplete:
				{
					Interact triggerInteract2 = musicScenario.triggerInteract;
					triggerInteract2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(triggerInteract2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
					break;
				}
				case MazeManLogic.MusicScenario.TriggerType.DialogBegin:
				{
					Interact.DIALOG dialog2;
					if (musicScenario.triggerInteract.HasDialog(musicScenario.triggerDialogDesc, out dialog2))
					{
						musicScenario.triggerDialog = dialog2;
						Interact triggerInteract3 = musicScenario.triggerInteract;
						triggerInteract3.OnInteractDialogShowCallback = (Interact.InteractDialogShow)Delegate.Combine(triggerInteract3.OnInteractDialogShowCallback, new Interact.InteractDialogShow(this.OnInteractDialogShow));
					}
					break;
				}
				case MazeManLogic.MusicScenario.TriggerType.DialogComplete:
				{
					Interact.DIALOG dialog3;
					if (musicScenario.triggerInteract.HasDialog(musicScenario.triggerDialogDesc, out dialog3))
					{
						musicScenario.triggerDialog = dialog3;
						Interact triggerInteract4 = musicScenario.triggerInteract;
						triggerInteract4.OnInteractDialogHideCallback = (Interact.InteractDialogHide)Delegate.Combine(triggerInteract4.OnInteractDialogHideCallback, new Interact.InteractDialogHide(this.OnInteractDialogHide));
					}
					break;
				}
				}
			}
		}
		if (this.receiveScriptPageInteract != null)
		{
			Interact interact4 = this.receiveScriptPageInteract;
			interact4.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact4.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnReceiveScriptPageBegin));
			Interact interact5 = this.receiveScriptPageInteract;
			interact5.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact5.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnReceiveScriptPageComplete));
		}
		this.OnReset(false);
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x00049750 File Offset: 0x00047950
	public void AddCameraModifiers(ref RoomCameraModifierData modifier)
	{
		MazeManLogic.STATE nState = this.m_nState;
		if ((nState - MazeManLogic.STATE.Appear <= 1 || nState == MazeManLogic.STATE.Catch) && this.m_hRoomCameraModifier != null)
		{
			this.m_hRoomCameraModifier.AppendParams(this.m_fRoomCameraModifierAmount, ref modifier);
		}
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x00049790 File Offset: 0x00047990
	public bool GetFalloffModifier(Vector3 vLoreleiPosition, out float fAdditiveModifier)
	{
		if (this.m_hSubTrackModifier != null)
		{
			MazeManLogic.STATE nState = this.m_nState;
			RoomParent roomParent;
			float num;
			if (nState - MazeManLogic.STATE.Appear > 4)
			{
				if (nState == MazeManLogic.STATE.Observation)
				{
					fAdditiveModifier = -1f;
					return true;
				}
			}
			else if (this.m_hSubTrackModifier.GetFalloffModifiers(vLoreleiPosition, out roomParent, out num))
			{
				fAdditiveModifier = -num;
				return true;
			}
		}
		fAdditiveModifier = 0f;
		return false;
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x000497E5 File Offset: 0x000479E5
	public void SetGameViewGlobalShaderParams(GlobalShaderParams hGameViewShaderParams)
	{
		this.m_hGameViewGlobalShaderParams = hGameViewShaderParams;
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x000497EE File Offset: 0x000479EE
	public void SetupMazeManInstanceParent()
	{
		if (this.m_hMazeManInst != null && this.m_hParentTransform != null)
		{
			this.m_hMazeManInst.transform.SetParent(this.m_hParentTransform, false);
		}
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x00049823 File Offset: 0x00047A23
	private void OnDestroy()
	{
		MazeManLogic.l_hInstance = null;
		if (this.m_hGameViewGlobalShaderParams != null)
		{
			this.m_hGameViewGlobalShaderParams.SetTransitionPlaneOverrideValues(Color.black, 0f);
		}
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x00049850 File Offset: 0x00047A50
	public void OnInitComplete()
	{
		this.m_fDelayBeforeNextMazeMan = this.RandomizeDelayBeforeNextMazeMan();
		this.GetMazeManIntroRoom();
		for (int i = 0; i < this.triggerRooms.Count; i++)
		{
			if (!(this.triggerRooms[i].roomParent == null))
			{
				List<Door> doorsInRoom = this.triggerRooms[i].roomParent.GetDoorsInRoom();
				SpaceParent componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<SpaceParent>(this.triggerRooms[i].roomParent.transform);
				for (int j = 0; j < doorsInRoom.Count; j++)
				{
					Door door = doorsInRoom[j];
					for (int k = 0; k < door.destinationRooms.Count; k++)
					{
						RoomParent roomParent = door.destinationRooms[k];
						if (roomParent.roomClimate == RoomParent.RoomClimate.Indoors && SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<SpaceParent>(roomParent.transform) == componentInParent)
						{
							this.m_hAllNextDoorRooms.AddUnique(roomParent);
						}
					}
				}
				if (this.triggerRooms[i].blockingVolumes != null)
				{
					this.triggerRooms[i].blockingColliders.AddRange(this.triggerRooms[i].blockingVolumes.GetComponents<BoxCollider>());
				}
			}
		}
		int l = 0;
		int count = this.observationScenarios.Count;
		while (l < count)
		{
			this.observationScenarios[l].m_sSuccessFlag = string.Format(this.scenarioSuccessFlag, l + 1);
			l++;
		}
		if (this.m_hCopyContemplateScriptFromDialog != null)
		{
			InteractHandler instance = InteractHandler.Instance;
			foreach (MazeManLogic.ObservationScenario observationScenario in this.observationScenarios)
			{
				Interact.DIALOG dialog = new Interact.DIALOG();
				DocumentInteractGenerator.CopyDocumentNeeds(this.m_hCopyContemplateScriptFromDialog, dialog, false, true);
				while (dialog.hDocuments.Count > 1)
				{
					dialog.hDocuments.RemoveAt(dialog.hDocuments.Count - 1);
				}
				dialog.hDocuments[0].hDocumentAsset = observationScenario.scriptPageDocument;
				instance.RegisterDynamicDocumentToInteractDialog(observationScenario.scriptPageDocument, dialog);
			}
		}
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x00049A94 File Offset: 0x00047C94
	public void OnReset(bool bLoadState = false)
	{
		this.ResetMazeMan();
		this.m_hPreIntroVisitedRooms.Clear();
		this.m_nPreIntroRequiredRoomChanges = -1;
		this.m_hInterrogationMusic.OnReset();
		this.m_hCurrentTriggerRoom = null;
		this.m_nCurrentObservationScenario = -1;
		this.m_bReplaceCutsceneHeadPending = false;
		this.m_bReplaceCutsceneMazePending = false;
		this.m_nLastDeniedInteractTransitionSpawnFrame = -1;
		if (!bLoadState)
		{
			this.m_bHasNextMazeManSpawned = false;
			this.m_fDelayBeforeNextMazeMan = this.RandomizeDelayBeforeNextMazeMan();
			for (int i = 0; i < this.triggerRooms.Count; i++)
			{
				this.triggerRooms[i].firstSpawnCount = 0;
			}
			return;
		}
		this.m_bIsMazeManReleased = InteractHandler.Instance.HasFlag(this.mazeManActiveFlag);
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x00049B3C File Offset: 0x00047D3C
	private void ResetMazeMan()
	{
		this.ResetAnimator();
		this.ResetMovement();
		this.m_bIsMazeManInRoom = false;
		this.m_bIsMazeManNextDoor = false;
		this.m_bIsMazeManSpawnBlocked = false;
		this.m_hActiveDoors.Clear();
		this.m_fIntroFirstSpawn = 0f;
		this.m_bIntroFirstSpawn = false;
		this.m_bIntroRequiresRoomChange = false;
		this.m_fStateTime = 0f;
		this.m_nState = MazeManLogic.STATE.Hidden;
		this.m_fRespawnDelay = 0f;
		this.m_fRespawnRemainingMove = 0f;
		this.m_fClosestDistanceToLorelei = float.MaxValue;
		this.SetVisualMode(CharacterVisualMode.Mode.Hide);
		this.m_fLoopSoundVolumeScaler = 1f;
		this.config.followLoopSound.Stop(true, 0f, true);
		this.config.dynamicLoopSound.Stop(true, 0f, true);
		if (this.m_hGameViewGlobalShaderParams != null)
		{
			this.m_hGameViewGlobalShaderParams.SetTransitionPlaneOverrideValues(Color.black, 0f);
		}
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x00049C28 File Offset: 0x00047E28
	private void SetVisualMode(CharacterVisualMode.Mode nMode)
	{
		if (this.m_hVisualModeScript != null)
		{
			this.m_hVisualModeScript.ApplyMode(nMode);
		}
		bool flag = nMode != CharacterVisualMode.Mode.Hide;
		if (this.m_hAnimator != null)
		{
			this.m_hAnimator.enabled = flag;
		}
		if (this.m_hGradientOverlayCenterOverride != null)
		{
			this.m_hGradientOverlayCenterOverride.SetActive(flag);
		}
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x00049C8C File Offset: 0x00047E8C
	private void ResetAnimator()
	{
		this.m_fCurrentTurnLeanValue = 0f;
		this.m_fCurrentRaiseArmsBlend = 0f;
		this.m_hAnimator.SetFloat("X", 0f);
		this.m_hAnimator.SetFloat("ArmsUp", 0f);
		this.m_hAnimator.Play("MazemanMove", 0, 0f);
		this.m_hAnimator.Play("AdditiveMazemanMove", 3, 0f);
		this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x00049D18 File Offset: 0x00047F18
	private void ResetMovement()
	{
		this.m_hPathAI.SetPath(null);
		this.m_bPathSearchInProgress = false;
		this.m_vPathTargetPos = Vector3.zero;
		this.m_bPathGlitchInProgress = false;
		this.m_fPathGlitchDelay = 0f;
		this.m_fPathGlitchRemainingTime = 0f;
		this.m_fPathGlitchRemainingMove = float.MaxValue;
		this.m_fLatestPathLength = 0f;
		this.m_hLatestPathPoints.Clear();
		this.m_hLatestPathCurve.ClearKeys();
		this.m_hLatestPathPointDistances.Clear();
		this.m_fCurrentMaxSpeed = 0f;
		this.m_fCurrentMoveSpeed = 0f;
		this.m_fCurrentTotalMove = 0f;
		this.m_vLastFrameDeltaMove = Vector3.zero;
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x00049DC3 File Offset: 0x00047FC3
	public void ClearDelayBeforeNextMazeMan()
	{
		this.m_fDelayBeforeNextMazeMan = 0f;
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x00049DD0 File Offset: 0x00047FD0
	public float GetCurrentDelayBeforeNextMazeMan()
	{
		return Mathf.Max(this.m_fDelayBeforeNextMazeMan, 0f);
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00049DE4 File Offset: 0x00047FE4
	private float RandomizeDelayBeforeNextMazeMan()
	{
		return Mathf.Lerp(this.config.maxDelayBeforeNextMazeMan, this.config.minDelayBeforeNextMazeMan, this.config.distributedDelayCurve.Evaluate(ProgressHandler.Instance.GetProgressInterpolator())) + this.config.delayRandomnessInSeconds.GetRandom();
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x00049E37 File Offset: 0x00048037
	public void OnObservationBegin()
	{
		this.ResetMazeMan();
		if (this.m_nCurrentObservationScenario != -1)
		{
			this.PrepareInterrogation(this.m_nCurrentObservationScenario);
		}
	}

	// Token: 0x06000AA5 RID: 2725 RVA: 0x00049E55 File Offset: 0x00048055
	public bool IsInObservation()
	{
		return this.m_nCurrentObservationScenario != -1 && this.m_hObservationRooms.Contains(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom);
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x00049E74 File Offset: 0x00048074
	private bool IsPositionInsideBlockingVolume(Vector3 vPos)
	{
		if (this.m_hCurrentTriggerRoom != null)
		{
			for (int i = 0; i < this.m_hCurrentTriggerRoom.blockingColliders.Count; i++)
			{
				if (this.m_hCurrentTriggerRoom.blockingColliders[i].bounds.Contains(vPos))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x00049EC8 File Offset: 0x000480C8
	private bool IsTriggerRoomConditionsFulfilled()
	{
		if (!this.m_bIsMazeManInRoom)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.m_hCurrentTriggerRoom.blockingFlag) && InteractHandler.Instance.HasFlag(this.m_hCurrentTriggerRoom.blockingFlag))
		{
			this.m_bIsMazeManSpawnBlocked = true;
			return false;
		}
		if (this.m_hCurrentTriggerRoom.requiredInteract != null && !this.m_hCurrentTriggerRoom.requiredInteract.HasBeenShown())
		{
			this.m_bIsMazeManSpawnBlocked = true;
			return false;
		}
		return !this.IsPositionInsideBlockingVolume(FuzzyGameState.LoreleiState.l_vCenterPosition);
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x00049F50 File Offset: 0x00048150
	private RoomParent GetMazeManIntroRoom()
	{
		if (this.introEvents.Count > 0 && this.introEvents[0].eventInteract != null)
		{
			return this.introEvents[0].eventInteract.GetCurrentRoom();
		}
		return null;
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x00049F9C File Offset: 0x0004819C
	private bool IsMazeManIntroPending()
	{
		return this.introEvents.Count > 0 && this.introEvents[0].eventInteract != null && !this.introEvents[0].eventInteract.HasBeenShown();
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x00049FF0 File Offset: 0x000481F0
	private bool IsMazeManIntroComplete()
	{
		for (int i = 0; i < this.introEvents.Count; i++)
		{
			if (this.introEvents[i].eventInteract != null && !this.introEvents[i].eventInteract.HasBeenShown())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x0004A048 File Offset: 0x00048248
	private float GetMazeManIntroFlickerStrength()
	{
		int num = 0;
		for (int i = 0; i < this.introEvents.Count; i++)
		{
			if (this.introEvents[i].eventInteract != null && this.introEvents[i].eventInteract.HasBeenShown())
			{
				num++;
			}
		}
		return Mathf.Lerp(this.config.passiveFlickerStrength, this.config.introFlickerStrength, Mathf.Clamp01((float)num / (float)(this.introEvents.Count - 1)));
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0004A0D4 File Offset: 0x000482D4
	public void OnLoreleiRoomChange(RoomParent hLeaveRoom, RoomParent hEnterRoom)
	{
		this.ResetMazeMan();
		MazeManLogic.TriggerRoom triggerRoom;
		int num;
		if (hEnterRoom != null && this.IsMazeManInEnteredRoom(hEnterRoom, out triggerRoom, out num))
		{
			this.m_bIsMazeManInRoom = this.m_bIsMazeManReleased && !InteractHandler.Instance.HasFlag("MIRRORMODE");
			if (this.m_bIsMazeManInRoom)
			{
				if (!this.IsMazeManIntroComplete())
				{
					if (this.m_nPreIntroRequiredRoomChanges == -1)
					{
						this.m_nPreIntroRequiredRoomChanges = global::UnityEngine.Random.Range(this.config.preIntroVisitedRoomsMin, this.config.preIntroVisitedRoomsMax + 1);
					}
					if (this.m_nPreIntroRequiredRoomChanges > 0 && this.m_hPreIntroVisitedRooms.AddUnique(triggerRoom.roomParent))
					{
						this.m_nPreIntroRequiredRoomChanges--;
					}
					if (triggerRoom.introExcluded || this.m_nPreIntroRequiredRoomChanges > 0)
					{
						this.m_bIntroRequiresRoomChange = true;
					}
					else
					{
						for (int i = this.introEvents.Count - 1; i >= 0; i--)
						{
							MazeManLogic.IntroEvent introEvent = this.introEvents[i];
							if (introEvent.eventInteract != null && introEvent.eventInteract.HasBeenShown())
							{
								if (introEvent.requireRoomChangeWhenShown)
								{
									break;
								}
								introEvent.showIfRequested = true;
							}
						}
					}
				}
				else if (triggerRoom.requiredInteract != null && !triggerRoom.requiredInteract.HasBeenShown())
				{
					this.m_bIsMazeManInRoom = false;
					this.m_bIsMazeManNextDoor = true;
				}
			}
			if (this.m_bIsMazeManInRoom)
			{
				this.m_hCurrentTriggerRoom = triggerRoom;
				this.m_nCurrentObservationScenario = num;
				if (this.m_hHeadMeshFilter != null)
				{
					this.m_hHeadMeshFilter.sharedMesh = this.observationScenarios[this.m_nCurrentObservationScenario].slabMesh;
				}
				this.m_hParentTransform.SetPositionAndRotation(hEnterRoom.playPosition, Quaternion.identity);
				this.m_hPathAITransform.SetPositionAndRotation(hEnterRoom.playPosition, Quaternion.identity);
				this.m_fClosestDistanceToLorelei = float.MaxValue;
				Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
				this.m_vLoreleiEnterPos = l_hLoreleiInstance.GetCurrentPos();
				this.m_vLoreleiEnterDir = l_hLoreleiInstance.GetTransform().forward;
				List<Door> doorsInRoom = hEnterRoom.GetDoorsInRoom();
				for (int j = 0; j < doorsInRoom.Count; j++)
				{
					Door door = doorsInRoom[j];
					if (!door.mazeManNoSpawn && door.gameObject.activeInHierarchy)
					{
						this.m_hActiveDoors.Add(door.transform);
					}
				}
				if (this.m_hObservationTeleportEvent != null)
				{
					this.m_hObservationTeleportEvent.hObject = this.observationScenarios[this.m_nCurrentObservationScenario].startPoint;
				}
				InteractHandler.Instance.External_AddFlag(this.mazeManInRoomFlag, false);
				return;
			}
		}
		else
		{
			if (this.m_hCurrentTriggerRoom != null && !this.m_hObservationRooms.Contains(hEnterRoom))
			{
				this.m_hInterrogationMusic.OnReset();
				this.m_hCurrentTriggerRoom = null;
				this.m_nCurrentObservationScenario = -1;
				this.m_bReplaceCutsceneHeadPending = false;
				this.m_bReplaceCutsceneMazePending = false;
				InteractHandler.Instance.External_RemoveFlag(this.mazeManInRoomFlag, false);
			}
			this.m_bIsMazeManNextDoor = false;
			bool flag = this.GetCollectedScriptPageCount() == this.observationScenarios.Count;
			if (this.m_bIsMazeManReleased && !flag && !InteractHandler.Instance.HasFlag("MIRRORMODE"))
			{
				this.m_bIsMazeManNextDoor = this.m_hAllNextDoorRooms.Contains(hEnterRoom);
			}
			if (flag)
			{
				this.m_bIsMazeManSpawnBlocked = true;
			}
		}
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x0004A3FC File Offset: 0x000485FC
	private void OnReceiveScriptPageBegin(Interact hInteract)
	{
		if (hInteract == this.receiveScriptPageInteract)
		{
			this.m_nReceiveScriptPageBeginCount = InteractHandler.Instance.GetItemScriptPageCount();
		}
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x0004A41C File Offset: 0x0004861C
	private void OnReceiveScriptPageComplete(Interact hInteract)
	{
		if (hInteract == this.receiveScriptPageInteract)
		{
			int itemScriptPageCount = InteractHandler.Instance.GetItemScriptPageCount();
			if (this.moreScriptPagesInteract != null && itemScriptPageCount > 0 && itemScriptPageCount != this.m_nReceiveScriptPageBeginCount)
			{
				SGFW.GameLogic.LevelLogic.RequestInteract(this.moreScriptPagesInteract, false);
			}
		}
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x0004A474 File Offset: 0x00048674
	private void OnInteractBegin(Interact hInteract)
	{
		if (hInteract == this.observationSuccessInteract)
		{
			this.m_bReplaceCutsceneMazePending = true;
			InteractHandler.Instance.External_AddFlag(this.observationScenarios[this.m_nCurrentObservationScenario].m_sSuccessFlag, false);
		}
		for (int i = 0; i < this.musicScenarios.Count; i++)
		{
			MazeManLogic.MusicScenario musicScenario = this.musicScenarios[i];
			if (musicScenario.triggerType == MazeManLogic.MusicScenario.TriggerType.InteractBegin && !(musicScenario.triggerInteract != hInteract))
			{
				this.m_hInterrogationMusic.OnScenarioChanged(musicScenario);
				return;
			}
		}
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x0004A500 File Offset: 0x00048700
	private void OnInteractComplete(Interact hInteract)
	{
		if (hInteract == this.observationSuccessInteract)
		{
			this.m_bHasNextMazeManSpawned = false;
			this.m_fDelayBeforeNextMazeMan = this.RandomizeDelayBeforeNextMazeMan();
		}
		for (int i = 0; i < this.musicScenarios.Count; i++)
		{
			MazeManLogic.MusicScenario musicScenario = this.musicScenarios[i];
			if (musicScenario.triggerType == MazeManLogic.MusicScenario.TriggerType.InteractComplete && !(musicScenario.triggerInteract != hInteract))
			{
				this.m_hInterrogationMusic.OnScenarioChanged(musicScenario);
				return;
			}
		}
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0004A578 File Offset: 0x00048778
	private void OnInteractDialogShow(Interact hInteract, Interact.DIALOG hActiveDialog)
	{
		for (int i = 0; i < this.musicScenarios.Count; i++)
		{
			MazeManLogic.MusicScenario musicScenario = this.musicScenarios[i];
			if (musicScenario.triggerType == MazeManLogic.MusicScenario.TriggerType.DialogBegin && musicScenario.triggerDialog == hActiveDialog)
			{
				this.m_hInterrogationMusic.OnScenarioChanged(musicScenario);
				return;
			}
		}
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x0004A5C8 File Offset: 0x000487C8
	private void OnInteractDialogHide(Interact hInteract, Interact.DIALOG hActiveDialog)
	{
		for (int i = 0; i < this.musicScenarios.Count; i++)
		{
			MazeManLogic.MusicScenario musicScenario = this.musicScenarios[i];
			if (musicScenario.triggerType == MazeManLogic.MusicScenario.TriggerType.DialogComplete && musicScenario.triggerDialog == hActiveDialog)
			{
				this.m_hInterrogationMusic.OnScenarioChanged(musicScenario);
				return;
			}
		}
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x0004A618 File Offset: 0x00048818
	public void OnInteractFlagsChanged(InteractHandler hInteractHandler)
	{
		if (hInteractHandler.HasFlag(this.mazeManActiveFlag))
		{
			if (!this.m_bIsMazeManReleased)
			{
				this.m_bIsMazeManReleased = true;
				this.ClearDelayBeforeNextMazeMan();
				return;
			}
		}
		else if (this.m_bIsMazeManReleased)
		{
			this.ResetMazeMan();
			this.m_hInterrogationMusic.OnReset();
			this.m_hCurrentTriggerRoom = null;
			this.m_nCurrentObservationScenario = -1;
			this.m_bReplaceCutsceneHeadPending = false;
			this.m_bReplaceCutsceneMazePending = false;
			this.m_bIsMazeManReleased = false;
			InteractHandler.Instance.External_RemoveFlag(this.mazeManInRoomFlag, false);
		}
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0004A698 File Offset: 0x00048898
	public int GetCollectedScriptPageCount()
	{
		int num = 0;
		InteractHandler instance = InteractHandler.Instance;
		int i = 0;
		int count = this.observationScenarios.Count;
		while (i < count)
		{
			if (instance.HasFlag(this.observationScenarios[i].m_sSuccessFlag))
			{
				num++;
			}
			i++;
		}
		return num;
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x0004A6E4 File Offset: 0x000488E4
	private bool IsMazeManInEnteredRoom(RoomParent hEnterRoom, out MazeManLogic.TriggerRoom hTriggerRoom, out int nScenarioIndex)
	{
		if (this.GetCollectedScriptPageCount() < this.observationScenarios.Count)
		{
			for (int i = 0; i < this.triggerRooms.Count; i++)
			{
				if (!(this.triggerRooms[i].roomParent != hEnterRoom))
				{
					hTriggerRoom = this.triggerRooms[i];
					nScenarioIndex = this.GetCollectedScriptPageCount();
					return true;
				}
			}
		}
		hTriggerRoom = null;
		nScenarioIndex = -1;
		return false;
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x0004A754 File Offset: 0x00048954
	private bool Respawn(bool bFirstSpawn = false)
	{
		bool flag = false;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.forward;
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		Vector3 currentPos = l_hLoreleiInstance.GetCurrentPos();
		Vector3 forward = l_hLoreleiInstance.GetTransform().forward;
		if (bFirstSpawn)
		{
			vector = this.m_vLoreleiEnterPos;
			vector2 = this.m_vLoreleiEnterDir;
			flag = true;
		}
		else
		{
			float num = Mathf.Clamp(this.m_fClosestDistanceToLorelei, this.config.appearDistance.min, this.config.appearDistance.GetRandom());
			Vector3 position = this.m_hParentTransform.position;
			Vector3 vector3 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, position - FuzzyGameState.LoreleiState.l_vPosition);
			float num2 = Vector3.SignedAngle(Vector3.forward, vector3, Vector3.up);
			num2 += global::UnityEngine.Random.Range(120f, 210f) * ((global::UnityEngine.Random.value > 0.5f) ? 1f : (-1f));
			while (!flag && num > this.config.appearDistance.min)
			{
				Vector3 vector4;
				Vector3 vector5;
				if (this.SpawnRelativeLorelei(num, num2, currentPos, out vector4, out vector5))
				{
					flag = true;
					vector = vector4;
					vector2 = vector5;
				}
				else
				{
					num -= 0.5f;
				}
			}
			num = Mathf.Max(num, this.config.appearDistance.min);
			while (!flag && num < this.config.appearDistance.max)
			{
				Vector3 vector6;
				Vector3 vector7;
				if (this.SpawnRelativeLorelei(num, num2, currentPos, out vector6, out vector7))
				{
					flag = true;
					vector = vector6;
					vector2 = vector7;
				}
				else
				{
					num += 0.5f;
				}
			}
		}
		if (flag)
		{
			vector2 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector2);
			this.m_hParentTransform.SetPositionAndRotation(vector, Quaternion.LookRotation(vector2, Vector3.up));
			this.m_hPathAITransform.SetPositionAndRotation(vector, Quaternion.LookRotation(vector2, Vector3.up));
			this.m_fCurrentMaxSpeed = this.config.followMaxSpeed.GetRandom();
			this.m_fCurrentMoveSpeed = this.config.followInitialSpeed.GetRandom();
			this.m_vCurrentWalkDir = (this.m_vTargetWalkDir = vector2);
			this.FindLorelei(true);
			this.m_hCurrentTriggerRoom.lastSpawnPos = vector;
		}
		return flag;
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x0004A958 File Offset: 0x00048B58
	private bool SpawnByDoor(Vector3 vLoreleiPos, Vector3 vLoreleiDir, out Vector3 vDoorPos, out Vector3 vDoorDir)
	{
		this.m_hActiveDoors.Shuffle<Transform>();
		for (int i = 0; i < this.m_hActiveDoors.Count; i++)
		{
			Vector3 position = this.m_hActiveDoors[i].position;
			bool flag = (position - this.m_hCurrentTriggerRoom.lastSpawnPos).magnitude < 1f;
			if ((vLoreleiPos - position).magnitude > this.config.appearDistance.min && !flag)
			{
				vDoorPos = position;
				vDoorDir = this.m_hActiveDoors[i].forward;
				return true;
			}
		}
		vDoorPos = Vector3.zero;
		vDoorDir = Vector3.forward;
		return false;
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x0004AA1C File Offset: 0x00048C1C
	private bool SpawnRelativeLorelei(float fSpawnDistance, float fBeginAngle, Vector3 vLoreleiPos, out Vector3 vBehindPos, out Vector3 vBehindDir)
	{
		for (int i = 0; i < 35; i++)
		{
			float num = ((i > 0) ? ((float)((i + 1) / 2) * 10f * ((i % 1 == 0) ? 1f : (-1f))) : 0f);
			vBehindPos = vLoreleiPos - Quaternion.Euler(0f, fBeginAngle + num, 0f) * Vector3.forward * fSpawnDistance;
			Vector3 vector;
			if (this.m_hCurrentTriggerRoom.roomParent.GetClosestNavMeshPosition(vBehindPos, out vector) && (vBehindPos - this.m_hCurrentTriggerRoom.lastSpawnPos).magnitude >= 1f)
			{
				vBehindPos.x = vector.x;
				vBehindPos.z = vector.z;
				if ((vLoreleiPos - vBehindPos).magnitude > fSpawnDistance)
				{
					vBehindDir = (vLoreleiPos - vBehindPos).normalized;
					return true;
				}
			}
		}
		vBehindPos = Vector3.zero;
		vBehindDir = Vector3.forward;
		return false;
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x0004AB44 File Offset: 0x00048D44
	private bool SpawnBehindLorelei(float fSpawnDistance, Vector3 vLoreleiPos, Vector3 vLoreleiDir, out Vector3 vBehindPos, out Vector3 vBehindDir)
	{
		for (int i = 0; i < 13; i++)
		{
			float num = ((i > 0) ? ((float)((i + 1) / 2) * 4f * ((i % 1 == 0) ? 1f : (-1f))) : 0f);
			vBehindPos = vLoreleiPos - Quaternion.Euler(0f, num, 0f) * vLoreleiDir * fSpawnDistance;
			Vector3 vector;
			if (this.m_hCurrentTriggerRoom.roomParent.GetClosestNavMeshPosition(vBehindPos, out vector) && (vBehindPos - this.m_hCurrentTriggerRoom.lastSpawnPos).magnitude >= 1f)
			{
				vBehindPos.x = vector.x;
				vBehindPos.z = vector.z;
				if ((vLoreleiPos - vBehindPos).magnitude > fSpawnDistance)
				{
					vBehindDir = (vLoreleiPos - vBehindPos).normalized;
					return true;
				}
			}
		}
		vBehindPos = Vector3.zero;
		vBehindDir = Vector3.forward;
		return false;
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0004AC64 File Offset: 0x00048E64
	private void FindLorelei(bool bResetScanCount = false)
	{
		Vector3 currentPos = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCurrentPos();
		Vector3 forward = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetTransform().forward;
		this.m_hPathAI.destination = (this.m_vPathTargetPos = currentPos - forward * 0.25f);
		this.m_hPathAI.SearchPath();
		this.m_bPathSearchInProgress = true;
		if (bResetScanCount)
		{
			this.m_nPathSearchCount = 0;
			return;
		}
		this.m_nPathSearchCount++;
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0004ACDC File Offset: 0x00048EDC
	private bool PredictPathPoint(float fPathOffset, ref Vector3 vPredictedPos, ref Vector3 vPredictedDir)
	{
		if (this.m_bPathSearchInProgress)
		{
			return false;
		}
		if (!this.m_hPathAI.hasPath || this.m_hPathAI.pathPending || this.m_hLatestPathPoints.Count < 2)
		{
			return false;
		}
		if (fPathOffset > 0f && this.m_hPathAI.remainingDistance >= fPathOffset)
		{
			vPredictedPos = this.m_hLatestPathCurve.Evaluate(this.m_fLatestPathLength - this.m_hPathAI.remainingDistance + fPathOffset);
			vPredictedDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vPredictedPos - this.m_hPathAITransform.position).normalized;
			return true;
		}
		return false;
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0004AD8C File Offset: 0x00048F8C
	private bool PredictPathDirection(float fPathOffset, out Vector3 vPredictedDir)
	{
		vPredictedDir = Vector3.forward;
		if (this.m_bPathSearchInProgress)
		{
			return false;
		}
		if (!this.m_hPathAI.hasPath || this.m_hPathAI.pathPending || this.m_hLatestPathPoints.Count < 2)
		{
			return false;
		}
		if (fPathOffset > 0f && this.m_hPathAI.remainingDistance >= fPathOffset)
		{
			Vector3 vector = this.m_hLatestPathCurve.Evaluate(this.m_fLatestPathLength - this.m_hPathAI.remainingDistance + fPathOffset);
			vPredictedDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector - this.m_hPathAITransform.position).normalized;
			return true;
		}
		return false;
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x0004AE3C File Offset: 0x0004903C
	public float GetDistanceToLorelei()
	{
		return SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, FuzzyGameState.LoreleiState.l_vPosition - this.m_hParentTransform.position).magnitude;
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x0004AE70 File Offset: 0x00049070
	private float GetApproachAngle(Vector3? vWorldPos = null)
	{
		Vector3 vector = ((vWorldPos != null) ? vWorldPos.Value : this.m_hParentTransform.position);
		return Vector3.SignedAngle(FuzzyGameState.LoreleiState.l_vForward, vector - FuzzyGameState.LoreleiState.l_vPosition, Vector3.up);
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x0004AEB5 File Offset: 0x000490B5
	public bool IsMazeManSpawnPending()
	{
		return this.m_bIsMazeManReleased && !this.m_bIsMazeManSpawnBlocked && this.m_fDelayBeforeNextMazeMan < 0f;
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x0004AED6 File Offset: 0x000490D6
	public bool IsMazeManInteractBlock()
	{
		return this.m_bIsMazeManInRoom && this.IsMazeManIntroComplete() && this.IsTriggerRoomConditionsFulfilled() && this.IsMazeManSpawnPending();
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x0004AEF8 File Offset: 0x000490F8
	public void RequestInteractBlockGlitch()
	{
		if (this.m_nLastDeniedInteractTransitionSpawnFrame != Time.frameCount && this.deniedInteractTransitions.Count > 0)
		{
			this.m_nLastDeniedInteractTransitionSpawnFrame = Time.frameCount;
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.deniedInteractTransitions[global::UnityEngine.Random.Range(0, this.deniedInteractTransitions.Count)], FuzzyTransition.TransitionType.Generic, 0f);
		}
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x0004AF5D File Offset: 0x0004915D
	public bool IsMazeManFollowInProgress()
	{
		return this.m_bIsMazeManInRoom && this.m_nState >= MazeManLogic.STATE.Follow && this.m_nState < MazeManLogic.STATE.Observation;
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x0004AF7B File Offset: 0x0004917B
	public bool IsMazeManMovementBlock()
	{
		return this.m_bIsMazeManInRoom && this.m_nState == MazeManLogic.STATE.Catch;
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x0004AF90 File Offset: 0x00049190
	public bool IsMazeManNearby(out float fFlickerStrength)
	{
		if (this.m_fDelayBeforeNextMazeMan < 0f)
		{
			if (this.m_bIsMazeManInRoom)
			{
				MazeManLogic.STATE nState = this.m_nState;
				if (nState - MazeManLogic.STATE.Appear <= 1 || nState == MazeManLogic.STATE.Catch)
				{
					float num = Mathf.Clamp01((this.GetDistanceToLorelei() - this.config.followFlickerMaxDistance) / Mathf.Max(Mathf.Epsilon, this.config.followFlickerMinDistance - this.config.followFlickerMaxDistance));
					fFlickerStrength = Mathf.Lerp(this.config.followFlickerMaxStrength, this.config.followFlickerMinStrength, num);
				}
				else if (this.IsMazeManIntroComplete())
				{
					fFlickerStrength = this.config.passiveFlickerStrength;
				}
				else
				{
					fFlickerStrength = this.GetMazeManIntroFlickerStrength();
				}
				return true;
			}
			if (this.m_bIsMazeManNextDoor)
			{
				fFlickerStrength = this.config.passiveFlickerStrength;
				return true;
			}
		}
		fFlickerStrength = 0f;
		return false;
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x0004B064 File Offset: 0x00049264
	private void GotoState(MazeManLogic.STATE nState)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		switch (nState)
		{
		case MazeManLogic.STATE.Hidden:
			this.SetVisualMode(CharacterVisualMode.Mode.Hide);
			break;
		case MazeManLogic.STATE.FirstSpawn:
			this.ResetAnimator();
			this.ResetMovement();
			this.Respawn(true);
			break;
		case MazeManLogic.STATE.PreAppear:
			if (this.config.preAppearTransition != null)
			{
				levelLogic.SetGameViewTransition(this.config.preAppearTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			if (this.config.preAppearEffect != null)
			{
				SGGameEffectHandler.Instance.StartEffect(this.config.preAppearEffect, SGGameEffectHandler.EffectLayerMask.Default, this.m_hParentTransform, false);
			}
			if (this.config.preAppearCameraShake != null)
			{
				levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.preAppearCameraShake, 0f);
			}
			this.config.preAppearSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(this.m_hParentTransform.position), 0f, 1f, null, 0f, 0f);
			break;
		case MazeManLogic.STATE.Appear:
			this.SetVisualMode(CharacterVisualMode.Mode.Ghost);
			this.m_hAnimator.Play("MazemanMove", 0, 0f);
			if (this.config.appearTransition != null)
			{
				levelLogic.SetGameViewTransition(this.config.appearTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			if (this.config.appearEffect != null)
			{
				SGGameEffectHandler.Instance.StartEffect(this.config.appearEffect, SGGameEffectHandler.EffectLayerMask.Default, this.m_hParentTransform, false);
			}
			if (this.config.appearCameraShake != null)
			{
				levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.appearCameraShake, 0f);
			}
			this.config.appearSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(this.m_hParentTransform.position), 0f, 1f, null, 0f, 0f);
			if (this.config.followLoopSound.CanPlay())
			{
				this.config.followLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
				this.config.followLoopSound.PlayDedicated(0f, 0f);
			}
			if (this.config.dynamicLoopSound.CanPlay())
			{
				this.config.dynamicLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
				this.config.dynamicLoopSound.PlayDedicated(0f, 0f);
				this.config.dynamicLoopSound.SetVolume(0f);
			}
			break;
		case MazeManLogic.STATE.Follow:
			this.m_fPathGlitchDelay = 0f;
			this.m_fPathGlitchRemainingMove = this.config.followGlitchRequiredMove.GetRandom();
			this.m_fClosestDistanceToLorelei = this.GetDistanceToLorelei();
			break;
		case MazeManLogic.STATE.Disappear:
			this.m_fRespawnDelay = this.config.cooldownBeforeTeleport.GetRandom();
			if (this.m_nState != MazeManLogic.STATE.Teleport)
			{
				this.SetVisualMode(CharacterVisualMode.Mode.Hide);
				if (this.config.disappearTransition != null)
				{
					levelLogic.SetGameViewTransition(this.config.disappearTransition, FuzzyTransition.TransitionType.Generic, 0f);
				}
				if (this.config.disappearEffect != null)
				{
					SGGameEffectHandler.Instance.StartEffect(this.config.disappearEffect, SGGameEffectHandler.EffectLayerMask.Default, this.m_hParentTransform, false);
				}
				if (this.config.disappearCameraShake != null)
				{
					levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.disappearCameraShake, 0f);
				}
				this.m_fLoopSoundVolumeScaler = 1f;
				this.config.followLoopSound.Stop(true, 0f, false);
				this.config.dynamicLoopSound.Stop(true, 0f, false);
				this.config.disappearSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(this.m_hParentTransform.position), 0f, 1f, null, 0f, 0f);
			}
			break;
		case MazeManLogic.STATE.Teleport:
			this.ResetAnimator();
			this.ResetMovement();
			if (!this.Respawn(false))
			{
				nState = MazeManLogic.STATE.Disappear;
				this.m_fRespawnRemainingMove = global::UnityEngine.Random.Range(0.1f, 0.3f);
				this.m_fRespawnDelay = this.config.cooldownBeforeTeleport.GetRandom();
			}
			break;
		case MazeManLogic.STATE.Catch:
			this.m_fCatchRemainingMove = this.config.catchMoveBeforeCutscene;
			break;
		case MazeManLogic.STATE.Observation:
			this.m_fLoopSoundVolumeScaler = 1f;
			this.config.followLoopSound.Stop(true, this.config.followLoopFadeOutDuringCutscene, false);
			this.config.dynamicLoopSound.Stop(true, this.config.dynamicLoopFadeOutDuringCutscene, false);
			this.m_bReplaceCutsceneHeadPending = true;
			if (this.m_hApproachCutsceneDialog != null)
			{
				float approachAngle = this.GetApproachAngle(null);
				if (Mathf.Abs(approachAngle) <= 70f)
				{
					this.m_hApproachCutsceneDialog.hAsset = this.cutsceneApproachFront;
				}
				else if (Mathf.Abs(approachAngle) >= 110f)
				{
					this.m_hApproachCutsceneDialog.hAsset = this.cutsceneApproachBehind;
				}
				else if (approachAngle > 70f && approachAngle < 110f)
				{
					this.m_hApproachCutsceneDialog.hAsset = this.cutsceneApproachRight;
				}
				else
				{
					this.m_hApproachCutsceneDialog.hAsset = this.cutsceneApproachLeft;
				}
			}
			levelLogic.RequestObservation();
			break;
		}
		this.m_nState = nState;
		this.m_fStateTime = 0f;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x0004B5B4 File Offset: 0x000497B4
	private void UpdateAnimator(float fDeltaTime, float fSmoothDeltaTime, bool bSnap)
	{
		if (this.m_bIsMazeManInRoom)
		{
			float num = 0f;
			float num2 = 0f;
			MazeManLogic.STATE nState = this.m_nState;
			if (nState - MazeManLogic.STATE.Appear <= 4)
			{
				Vector3 vector = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, FuzzyGameState.LoreleiState.l_vPosition - this.m_hParentTransform.position);
				num = Mathf.Clamp(Vector3.SignedAngle(this.m_hParentTransform.forward, vector, Vector3.up), -this.config.turnLeanMaxAngle, this.config.turnLeanMaxAngle);
				float num3 = 1f - Mathf.Clamp01(this.GetDistanceToLorelei() / Mathf.Max(Mathf.Epsilon, this.config.raiseArmsBlendBeginDistance));
				num2 = this.config.raiseArmsBlendCurve.Evaluate(num3);
			}
			this.m_fCurrentTurnLeanValue = (bSnap ? num : Mathf.Lerp(this.m_fCurrentTurnLeanValue, num, fSmoothDeltaTime * this.config.turnLeanLerp));
			this.m_fCurrentRaiseArmsBlend = (bSnap ? num2 : Mathf.Lerp(this.m_fCurrentRaiseArmsBlend, num2, fSmoothDeltaTime * this.config.raiseArmsBlendLerp));
			this.m_hAnimator.SetFloat("X", this.m_fCurrentTurnLeanValue);
			this.m_hAnimator.SetFloat("ArmsUp", this.m_fCurrentRaiseArmsBlend);
		}
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0004B6F0 File Offset: 0x000498F0
	private void UpdateAudio(float fDeltaTime, float fSmoothDeltaTime)
	{
		MazeManLogic.STATE nState = this.m_nState;
		if (nState - MazeManLogic.STATE.Appear <= 1 || nState == MazeManLogic.STATE.Catch)
		{
			float num = 1f - Mathf.Clamp01((this.GetDistanceToLorelei() - this.config.dynamicLoopFullVolumeDistance) / Mathf.Max(Mathf.Epsilon, this.config.dynamicLoopNoVolumeDistance - this.config.dynamicLoopFullVolumeDistance));
			if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
			{
				this.m_fLoopSoundVolumeScaler -= fDeltaTime * 8f;
				this.m_fLoopSoundVolumeScaler = Mathf.Max(this.m_fLoopSoundVolumeScaler, 0f);
			}
			else
			{
				this.m_fLoopSoundVolumeScaler += fDeltaTime * 4f;
				this.m_fLoopSoundVolumeScaler = Mathf.Min(this.m_fLoopSoundVolumeScaler, 1f);
			}
			this.config.followLoopSound.SetVolume(this.m_fLoopSoundVolumeScaler);
			this.config.dynamicLoopSound.SetVolume(this.m_fLoopSoundVolumeScaler * num);
		}
		this.m_hInterrogationMusic.OnUpdate(fDeltaTime);
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0004B7F4 File Offset: 0x000499F4
	private void UpdateModifiers(float fDeltaTime, float fSmoothDeltaTime)
	{
		float num = 0f;
		float num2 = 0f;
		MazeManLogic.STATE nState = this.m_nState;
		if ((nState - MazeManLogic.STATE.Appear <= 1 || nState == MazeManLogic.STATE.Catch) && !this.m_bPathGlitchInProgress)
		{
			float distanceToLorelei = this.GetDistanceToLorelei();
			num2 = Mathf.InverseLerp(this.config.blendDistanceOuter, this.config.blendDistanceInner, distanceToLorelei);
			if (this.m_hRoomCameraModifier != null)
			{
				num = this.m_hRoomCameraModifier.amountScaling.Evaluate(Mathf.InverseLerp(this.m_hRoomCameraModifier.outerDistance, this.m_hRoomCameraModifier.innerDistance, distanceToLorelei));
			}
		}
		if (this.m_hGameViewGlobalShaderParams != null)
		{
			this.m_hGameViewGlobalShaderParams.SetTransitionPlaneOverrideValues(this.config.transitionPlaneColor, this.config.blendCurve.Evaluate(num2));
		}
		this.m_fRoomCameraModifierAmount = num;
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0004B8C4 File Offset: 0x00049AC4
	private bool GetCurrentPathInitialDirection(out Vector3 vInitialDir)
	{
		if (this.m_hLatestPathPoints.Count > 1)
		{
			vInitialDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.m_hLatestPathCurve.Evaluate(0.5f) - this.m_hLatestPathPoints[0]).normalized;
			return true;
		}
		vInitialDir = Vector3.forward;
		return false;
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x0004B926 File Offset: 0x00049B26
	private bool IsTeleportNeeded()
	{
		return !this.m_hPathAI.hasPath || (this.m_fCurrentTotalMove > this.config.followDistanceBeforeTeleport && this.GetDistanceToLorelei() > this.config.raiseArmsBlendBeginDistance);
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x0004B960 File Offset: 0x00049B60
	private bool ApplyNewPath()
	{
		this.m_bPathSearchInProgress = false;
		this.m_fLatestPathLength = 0f;
		this.m_hLatestPathCurve.ClearKeys();
		this.m_hLatestPathPointDistances.Clear();
		bool flag;
		this.m_hPathAI.GetRemainingPath(this.m_hLatestPathPoints, out flag);
		if (this.m_hLatestPathPoints.Count > 1)
		{
			this.m_fLatestPathLength = this.m_hPathAI.remainingDistance;
			this.m_hLatestPathPointDistances.Add(0f);
			float num = 0f;
			for (int i = 1; i < this.m_hLatestPathPoints.Count; i++)
			{
				num += (this.m_hLatestPathPoints[i] - this.m_hLatestPathPoints[i - 1]).magnitude;
				this.m_hLatestPathPointDistances.Add(num);
			}
			bool flag2 = false;
			SimpleSmoothModifier simpleSmoothModifier;
			if (this.m_hPathAI.TryGetComponent<SimpleSmoothModifier>(out simpleSmoothModifier) && simpleSmoothModifier.enabled)
			{
				flag2 = true;
			}
			this.m_hLatestPathCurve.AddKeys(this.m_fLatestPathLength, ref this.m_hLatestPathPointDistances, ref this.m_hLatestPathPoints, flag2, null);
			return true;
		}
		return false;
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0004BA70 File Offset: 0x00049C70
	private void UpdatePathFinding(float fDeltaTime)
	{
		if (this.m_bPathSearchInProgress)
		{
			if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
			{
				this.GotoState(MazeManLogic.STATE.Disappear);
			}
			else if (this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
			{
				if (this.ApplyNewPath())
				{
					Vector3 vector;
					Vector3 vector2;
					if (!this.GetCurrentPathInitialDirection(out vector) || Mathf.Abs(Vector3.SignedAngle(vector, this.m_vCurrentWalkDir, Vector3.up)) > 20f)
					{
						this.GotoState(MazeManLogic.STATE.Disappear);
					}
					else if (!this.PredictPathDirection(1f, out vector2) || Mathf.Abs(Vector3.SignedAngle(vector2, this.m_vCurrentWalkDir, Vector3.up)) > 20f)
					{
						this.GotoState(MazeManLogic.STATE.Disappear);
					}
				}
				else
				{
					this.m_hPathAI.SetPath(null);
				}
			}
		}
		if (!this.m_bPathSearchInProgress && this.m_nState == MazeManLogic.STATE.Follow)
		{
			if (this.IsTeleportNeeded())
			{
				this.GotoState(MazeManLogic.STATE.Disappear);
				return;
			}
			if (!this.m_bPathGlitchInProgress && (FuzzyGameState.LoreleiState.l_vPosition - this.m_vPathTargetPos).magnitude > 0.5f)
			{
				this.FindLorelei(false);
			}
		}
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x0004BB93 File Offset: 0x00049D93
	public void OnIngameMenuHide()
	{
		if (this.m_nState == MazeManLogic.STATE.Follow)
		{
			this.m_nIgnoreStandStillDisappear = 1;
		}
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x0004BBA8 File Offset: 0x00049DA8
	public void OnUpdate(float fDeltaTime, float fSmoothDeltaTime)
	{
		if (!this.m_bIsMazeManReleased)
		{
			return;
		}
		this.m_fStateTime += fDeltaTime;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		Vector3 currentPos = l_hLoreleiInstance.GetCurrentPos();
		Vector3 forward = l_hLoreleiInstance.GetTransform().forward;
		bool flag = false;
		switch (this.m_nState)
		{
		case MazeManLogic.STATE.Hidden:
			this.m_fDelayBeforeNextMazeMan -= fDeltaTime;
			if (this.m_bIsMazeManInRoom && this.m_fDelayBeforeNextMazeMan < 0f && !this.m_bIsMazeManSpawnBlocked)
			{
				if (this.IsMazeManIntroPending())
				{
					if (!this.m_bIntroRequiresRoomChange && (this.m_vLoreleiEnterPos - currentPos).magnitude > this.introEvents[0].eventDistance)
					{
						if (global::UnityEngine.Random.value < this.config.chanceOfIntroBegin)
						{
							if (this.introEvents[0].requireRoomChangeWhenShown)
							{
								this.m_bIntroRequiresRoomChange = true;
							}
							this.introEvents[0].showIfRequested = false;
							SGFW.GameLogic.LevelLogic.RequestInteract(this.introEvents[0].eventInteract, false);
						}
						else
						{
							this.m_bIntroRequiresRoomChange = true;
						}
					}
				}
				else if (!this.IsMazeManIntroComplete())
				{
					if (!this.m_bIntroRequiresRoomChange)
					{
						float num = 0f;
						for (int i = 0; i < this.introEvents.Count; i++)
						{
							MazeManLogic.IntroEvent introEvent = this.introEvents[i];
							if (!(introEvent.eventInteract == null))
							{
								if (introEvent.showIfRequested || !introEvent.eventInteract.HasBeenShown())
								{
									num += introEvent.eventDistance;
									if ((this.m_vLoreleiEnterPos - currentPos).magnitude > num)
									{
										if (introEvent.requireRoomChangeWhenShown)
										{
											this.m_bIntroRequiresRoomChange = true;
										}
										if (i == this.introEvents.Count - 1)
										{
											this.m_fIntroFirstSpawn = 0f;
											this.m_bIntroFirstSpawn = true;
										}
										introEvent.showIfRequested = false;
										SGFW.GameLogic.LevelLogic.RequestInteract(introEvent.eventInteract, false);
										break;
									}
									break;
								}
								else if (introEvent.requireRoomChangeWhenShown)
								{
									num = 0f;
								}
								else
								{
									num += introEvent.eventDistance;
								}
							}
						}
					}
					this.m_bHasNextMazeManSpawned = true;
				}
				else if ((this.m_vLoreleiEnterPos - currentPos).magnitude > this.config.catchBeginDistance + 0.1f && this.IsTriggerRoomConditionsFulfilled())
				{
					if (!this.m_bHasNextMazeManSpawned)
					{
						float num2 = Mathf.Max(this.config.minimumChanceOfSpawn, this.m_hCurrentTriggerRoom.chanceOfSpawn - (float)this.m_hCurrentTriggerRoom.firstSpawnCount * this.config.decreaseChancePerFirstSpawn);
						if (global::UnityEngine.Random.value < num2)
						{
							this.m_bHasNextMazeManSpawned = true;
							this.m_hCurrentTriggerRoom.firstSpawnCount++;
						}
						else
						{
							this.m_bIsMazeManSpawnBlocked = true;
						}
					}
					if (this.m_bHasNextMazeManSpawned)
					{
						this.GotoState(MazeManLogic.STATE.FirstSpawn);
					}
				}
			}
			break;
		case MazeManLogic.STATE.FirstSpawn:
		case MazeManLogic.STATE.Teleport:
			if (this.m_bPathSearchInProgress)
			{
				if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
				{
					if (this.m_nState == MazeManLogic.STATE.FirstSpawn)
					{
						this.GotoState(MazeManLogic.STATE.Hidden);
					}
					else
					{
						this.GotoState(MazeManLogic.STATE.Disappear);
					}
				}
				else if (this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
				{
					if (this.ApplyNewPath())
					{
						this.m_hPathAI.maxSpeed = Mathf.Max(this.m_fCurrentMoveSpeed, 0.1f);
						Vector3 vector;
						Quaternion quaternion;
						this.m_hPathAI.MovementUpdate(0.1f, out vector, out quaternion);
						this.m_hPathAI.FinalizeMovement(vector, quaternion);
						Vector3 vector2 = vector - this.m_hLatestPathPoints[0];
						if (vector2.magnitude > 0f)
						{
							this.m_vCurrentWalkDir = (this.m_vTargetWalkDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector2).normalized);
							this.m_hParentTransform.localPosition = vector;
							this.m_hParentTransform.localRotation = Quaternion.LookRotation(this.m_vCurrentWalkDir, Vector3.up);
							this.m_hPathAITransform.SetPositionAndRotation(this.m_hParentTransform.position, this.m_hParentTransform.rotation);
							this.GotoState(MazeManLogic.STATE.PreAppear);
						}
						else if (this.m_nState == MazeManLogic.STATE.FirstSpawn)
						{
							this.GotoState(MazeManLogic.STATE.Hidden);
						}
						else
						{
							this.GotoState(MazeManLogic.STATE.Disappear);
						}
					}
					else if (this.m_nState == MazeManLogic.STATE.FirstSpawn)
					{
						this.GotoState(MazeManLogic.STATE.Hidden);
					}
					else
					{
						this.GotoState(MazeManLogic.STATE.Disappear);
					}
				}
			}
			break;
		case MazeManLogic.STATE.PreAppear:
			if (this.m_fStateTime > this.config.preAppearDuration)
			{
				this.GotoState(MazeManLogic.STATE.Appear);
			}
			break;
		case MazeManLogic.STATE.Appear:
			flag = true;
			this.GotoState(MazeManLogic.STATE.Follow);
			break;
		case MazeManLogic.STATE.Follow:
		{
			float distanceToLorelei = this.GetDistanceToLorelei();
			if (distanceToLorelei < this.config.catchBeginDistance)
			{
				if (this.m_fStateTime > this.config.catchMinFollowTime && !this.m_bPathGlitchInProgress)
				{
					this.GotoState(MazeManLogic.STATE.Catch);
				}
				else
				{
					this.GotoState(MazeManLogic.STATE.Disappear);
				}
			}
			if (this.m_nState == MazeManLogic.STATE.Follow)
			{
				Vector3 position = this.m_hParentTransform.position;
				if (this.m_bIntroFirstSpawn)
				{
					this.m_fIntroFirstSpawn += fDeltaTime;
					float num3 = Mathf.Clamp01(this.m_fIntroFirstSpawn / Mathf.Max(Mathf.Epsilon, this.config.firstTimeAccDuration));
					this.m_fCurrentMoveSpeed = Mathf.Max(this.config.firstTimeAccCurve.Evaluate(num3) * this.m_fCurrentMaxSpeed, 0.1f);
					if (this.m_fIntroFirstSpawn > this.config.firstTimeAccDuration)
					{
						this.m_bIntroFirstSpawn = false;
						this.m_fCurrentMoveSpeed = this.m_fCurrentMaxSpeed;
					}
				}
				else
				{
					this.m_fCurrentMoveSpeed += fSmoothDeltaTime / Mathf.Max(Mathf.Epsilon, this.config.timeToReachMaxSpeed);
					this.m_fCurrentMoveSpeed = Mathf.Min(this.m_fCurrentMoveSpeed, this.m_fCurrentMaxSpeed);
				}
				this.UpdatePathFinding(fDeltaTime);
				if (!this.m_bPathSearchInProgress)
				{
					Vector3 vector3 = Vector3.zero;
					if (this.m_bPathGlitchInProgress)
					{
						this.m_fPathGlitchRemainingTime -= fDeltaTime;
						this.m_hPathAI.maxSpeed = this.config.followGlitchMoveSpeed;
						Vector3 vector4;
						Quaternion quaternion2;
						this.m_hPathAI.MovementUpdate(fDeltaTime, out vector4, out quaternion2);
						this.m_hPathAI.FinalizeMovement(vector4, quaternion2);
						vector3 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector4 - position);
					}
					else
					{
						this.m_hPathAI.maxSpeed = this.m_fCurrentMoveSpeed;
						Vector3 vector5;
						Quaternion quaternion3;
						this.m_hPathAI.MovementUpdate(fDeltaTime, out vector5, out quaternion3);
						this.m_hPathAI.FinalizeMovement(vector5, quaternion3);
						vector3 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector5 - position);
					}
					if (vector3.magnitude > 0f && this.IsTriggerRoomConditionsFulfilled())
					{
						float magnitude = vector3.magnitude;
						this.m_fCurrentTotalMove += magnitude;
						if (!this.m_bPathGlitchInProgress)
						{
							this.m_fPathGlitchDelay -= fDeltaTime;
							this.m_fPathGlitchRemainingMove -= magnitude;
						}
						this.m_vTargetWalkDir = vector3.normalized;
						this.m_hParentTransform.Translate(vector3, Space.World);
						if (this.IsPositionInsideBlockingVolume(this.m_hParentTransform.position + Vector3.up))
						{
							this.GotoState(MazeManLogic.STATE.Disappear);
						}
						else if (this.m_bPathGlitchInProgress)
						{
							if (this.m_fPathGlitchRemainingTime < 0f || distanceToLorelei < this.config.followGlitchMinDistance)
							{
								flag = true;
								this.m_bPathGlitchInProgress = false;
								if (this.config.followGlitchAppearTransition != null)
								{
									levelLogic.SetGameViewTransition(this.config.followGlitchAppearTransition, FuzzyTransition.TransitionType.Generic, 0f);
								}
								if (this.config.followGlitchAppearEffect != null)
								{
									SGGameEffectHandler.Instance.StartEffect(this.config.followGlitchAppearEffect, SGGameEffectHandler.EffectLayerMask.Default, this.m_hParentTransform, false);
								}
								this.config.followGlitchAppearSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(this.m_hParentTransform.position), 0f, 1f, null, 0f, 0f);
								this.SetVisualMode(CharacterVisualMode.Mode.Ghost);
							}
						}
						else if (this.m_fPathGlitchRemainingMove < 0f || (this.m_fPathGlitchDelay < 0f && Mathf.Abs(Vector3.SignedAngle(this.m_vCurrentWalkDir, this.m_vTargetWalkDir, Vector3.up)) > this.config.followGlitchTurnTriggerAngle))
						{
							this.m_fPathGlitchDelay = this.config.followGlitchMinDelay.GetRandom();
							this.m_fPathGlitchRemainingMove = this.config.followGlitchRequiredMove.GetRandom();
							if (distanceToLorelei > this.config.followGlitchMinDistance)
							{
								this.m_bPathGlitchInProgress = true;
								this.m_fPathGlitchRemainingTime = this.config.followGlitchDuration.GetRandom();
								if (this.config.followGlitchDisappearTransition != null)
								{
									levelLogic.SetGameViewTransition(this.config.followGlitchDisappearTransition, FuzzyTransition.TransitionType.Generic, 0f);
								}
								if (this.config.followGlitchDisappearEffect != null)
								{
									SGGameEffectHandler.Instance.StartEffect(this.config.followGlitchDisappearEffect, SGGameEffectHandler.EffectLayerMask.Default, this.m_hParentTransform, false);
								}
								this.config.followGlitchDisappearSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, new Vector3?(this.m_hParentTransform.position), 0f, 1f, null, 0f, 0f);
								this.SetVisualMode(CharacterVisualMode.Mode.Hide);
							}
						}
					}
					else
					{
						int num4 = this.m_nIgnoreStandStillDisappear - 1;
						this.m_nIgnoreStandStillDisappear = num4;
						if (num4 < 0)
						{
							this.GotoState(MazeManLogic.STATE.Disappear);
						}
					}
				}
				Vector3 vCurrentWalkDir = this.m_vCurrentWalkDir;
				if (flag)
				{
					this.m_vCurrentWalkDir = this.m_vTargetWalkDir;
				}
				else
				{
					this.m_vCurrentWalkDir = Vector3.Slerp(this.m_vCurrentWalkDir, this.m_vTargetWalkDir, fSmoothDeltaTime * this.config.followRotationLerp);
				}
				this.m_hParentTransform.localRotation = Quaternion.LookRotation(this.m_vCurrentWalkDir, Vector3.up);
				this.m_hPathAITransform.SetPositionAndRotation(this.m_hParentTransform.position, this.m_hParentTransform.rotation);
				this.m_vLastFrameDeltaMove = this.m_hParentTransform.position - position;
				this.m_fClosestDistanceToLorelei = this.GetDistanceToLorelei();
			}
			else
			{
				this.m_nIgnoreStandStillDisappear = 0;
			}
			break;
		}
		case MazeManLogic.STATE.Disappear:
			this.m_fRespawnRemainingMove -= l_hLoreleiInstance.GetLastFrameMoveDelta().magnitude;
			if (this.m_fRespawnRemainingMove <= 0f || l_hLoreleiInstance.GetStandingStillDuration() > 1f)
			{
				this.m_fRespawnDelay -= fDeltaTime;
			}
			if (this.m_fRespawnDelay < 0f && this.IsTriggerRoomConditionsFulfilled() && !this.m_bIsMazeManSpawnBlocked && l_hLoreleiInstance.GetTimeSinceInteractFinished() > 0.5f)
			{
				this.GotoState(MazeManLogic.STATE.Teleport);
			}
			break;
		case MazeManLogic.STATE.Catch:
		{
			Vector3 position2 = this.m_hParentTransform.position;
			Vector3 vector6 = Vector3.zero;
			if (this.m_hPathAI.hasPath)
			{
				Vector3 vector7;
				Quaternion quaternion4;
				this.m_hPathAI.MovementUpdate(fSmoothDeltaTime, out vector7, out quaternion4);
				this.m_hPathAI.FinalizeMovement(vector7, quaternion4);
				vector6 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector7 - position2);
			}
			if (vector6.magnitude <= 0f)
			{
				this.m_hPathAI.SetPath(null);
				vector6 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, currentPos - position2).normalized * this.m_fCurrentMoveSpeed * fDeltaTime;
			}
			float magnitude2 = vector6.magnitude;
			this.m_fCurrentTotalMove += magnitude2;
			this.m_fCatchRemainingMove -= magnitude2;
			this.m_vTargetWalkDir = vector6.normalized;
			this.m_hParentTransform.Translate(vector6, Space.World);
			Vector3 vCurrentWalkDir2 = this.m_vCurrentWalkDir;
			this.m_vCurrentWalkDir = Vector3.Slerp(this.m_vCurrentWalkDir, this.m_vTargetWalkDir, fSmoothDeltaTime * this.config.followRotationLerp);
			this.m_hParentTransform.localRotation = Quaternion.LookRotation(this.m_vCurrentWalkDir, Vector3.up);
			this.m_hPathAITransform.SetPositionAndRotation(this.m_hParentTransform.position, this.m_hParentTransform.rotation);
			this.m_vLastFrameDeltaMove = this.m_hParentTransform.position - position2;
			break;
		}
		}
		this.UpdateAnimator(fDeltaTime, fSmoothDeltaTime, flag);
		this.UpdateAudio(fDeltaTime, fSmoothDeltaTime);
		this.UpdateModifiers(fDeltaTime, fSmoothDeltaTime);
		if (this.m_nState == MazeManLogic.STATE.Catch && this.m_fCatchRemainingMove < 0f)
		{
			if (this.m_hObservationTeleportEvent.hObject != null)
			{
				this.GotoState(MazeManLogic.STATE.Observation);
				return;
			}
			this.ResetMazeMan();
		}
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x0004C82C File Offset: 0x0004AA2C
	public void OnPassiveUpdate(float fDeltaTime, float fSmoothDeltaTime)
	{
		if (!this.m_bIsMazeManReleased)
		{
			return;
		}
		if ((this.m_bReplaceCutsceneHeadPending || this.m_bReplaceCutsceneMazePending) && CutsceneHandler.Instance.IsForegroundCutsceneInProgress())
		{
			List<CutsceneObject> list;
			if (this.m_hCurrentTriggerRoom == null || this.m_nCurrentObservationScenario == -1)
			{
				this.m_bReplaceCutsceneHeadPending = false;
				this.m_bReplaceCutsceneMazePending = false;
			}
			else if (CutsceneHandler.Instance.GetRunningCutsceneObjects(out list))
			{
				string text = (this.m_bReplaceCutsceneHeadPending ? "MazeManHead" : "Maze");
				int i = 0;
				while (i < list.Count)
				{
					Transform transform;
					if (list[i].m_runtimeData != null && list[i].m_runtimeData.GetTransformReference(text, out transform))
					{
						this.m_bReplaceCutsceneHeadPending = false;
						this.m_bReplaceCutsceneMazePending = false;
						MeshFilter component = transform.GetComponent<MeshFilter>();
						if (component != null)
						{
							component.sharedMesh = this.observationScenarios[this.m_nCurrentObservationScenario].slabMesh;
							break;
						}
						break;
					}
					else
					{
						i++;
					}
				}
			}
		}
		else if (this.m_bIsMazeManInRoom && (!ContemplateLogic.IsInitiated || !ContemplateLogic.Instance.IsContemplateInProgress()))
		{
			MazeManLogic.STATE nState = this.m_nState;
			if (nState != MazeManLogic.STATE.FirstSpawn)
			{
				if (nState - MazeManLogic.STATE.PreAppear <= 2)
				{
					this.GotoState(MazeManLogic.STATE.Disappear);
					this.GotoState(MazeManLogic.STATE.Hidden);
				}
			}
			else
			{
				this.GotoState(MazeManLogic.STATE.Hidden);
			}
		}
		if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress() && this.m_hGameViewGlobalShaderParams != null)
		{
			this.m_hGameViewGlobalShaderParams.SetTransitionPlaneOverrideValues(Color.black, 0f);
		}
		this.UpdateAudio(fDeltaTime, fSmoothDeltaTime);
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x0004C9AA File Offset: 0x0004ABAA
	public void SetApproachCutsceneDialog(Interact.DIALOGCUTSCENE hCutsceneDialog)
	{
		this.m_hApproachCutsceneDialog = hCutsceneDialog;
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x0004C9B3 File Offset: 0x0004ABB3
	public void SetObservationTeleportEvent(Interact.EVENT hObservationTeleportEvent)
	{
		this.m_hObservationTeleportEvent = hObservationTeleportEvent;
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x0004C9BC File Offset: 0x0004ABBC
	public bool PrepareInterrogation(int nScenarioIndex)
	{
		this.m_nState = MazeManLogic.STATE.Observation;
		MazeManLogic.ObservationScenario observationScenario = this.observationScenarios[nScenarioIndex];
		if (this.m_hInterrogationMazeManHead != null)
		{
			this.m_hInterrogationMazeManHead.sharedMesh = observationScenario.slabMesh;
		}
		if (this.m_hInterrogationScriptItemEvent != null)
		{
			this.m_hInterrogationScriptItemEvent.hReference = observationScenario.scriptPageItem;
		}
		if (this.m_hInterrogationScriptDocumentDialog != null)
		{
			this.m_hInterrogationScriptDocumentDialog.hDocumentAsset = observationScenario.scriptPageDocument;
		}
		if (this.interrogationSignInRoom != null)
		{
			this.interrogationSignInRoom.sharedMesh = this.interrogationSignVariations[nScenarioIndex];
		}
		int nextQuestion = observationScenario.GetNextQuestion();
		if (nextQuestion == -1 || nextQuestion >= observationScenario.questions.Count)
		{
			return false;
		}
		int i = 0;
		int count = this.observationQuestionInteract.hDialogs.Count;
		while (i < count)
		{
			Interact.DIALOG dialog = this.observationQuestionInteract.hDialogs[i];
			if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.TextsAndOptions && dialog.nTextAndOptionsMode == Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion)
			{
				if (dialog.hTexts.Count != 1)
				{
					return false;
				}
				Interact.DIALOGTEXT dialogtext = dialog.hTexts[0];
				MazeManLogic.ObservationScenario.QuestionAndAnswers questionAndAnswers = observationScenario.questions[nextQuestion];
				dialogtext.sText = questionAndAnswers.question;
				dialogtext.hOptions.Clear();
				int j = 0;
				int count2 = questionAndAnswers.answers.Count;
				while (j < count2)
				{
					Interact.DIALOGOPTION dialogoption = new Interact.DIALOGOPTION();
					dialogoption.sText = questionAndAnswers.answers[j];
					Interact.EVENTLIST eventlist = dialogoption.hEventLists[0];
					Interact.EVENT @event = new Interact.EVENT();
					@event.nType = Interact.EVENT.TYPE.Interact;
					eventlist.hEvents.Add(@event);
					if (j == questionAndAnswers.correctAnswer)
					{
						@event.hReference = this.observationSuccessInteract;
					}
					else
					{
						@event.hReference = this.observationFailInteract;
					}
					dialogtext.hOptions.Add(dialogoption);
					j++;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		return true;
	}

	// Token: 0x04000B5C RID: 2908
	[HideInInspector]
	public string puzzleDescription = string.Empty;

	// Token: 0x04000B5D RID: 2909
	[HideInInspector]
	public string solutionDescription = string.Empty;

	// Token: 0x04000B5E RID: 2910
	[HideInInspector]
	public FuzzyLogic.RandomSolution randomSolution;

	// Token: 0x04000B5F RID: 2911
	[InlineEditableScriptableObject]
	public MazeManConfig config;

	// Token: 0x04000B60 RID: 2912
	[Space(10f)]
	public string mazeManActiveFlag = "MAZEMAN";

	// Token: 0x04000B61 RID: 2913
	public string mazeManInRoomFlag = "MAZEMANINROOM";

	// Token: 0x04000B62 RID: 2914
	[Space(10f)]
	public string scenarioSuccessFlag = "SCRIPTPAGE0{0}";

	// Token: 0x04000B63 RID: 2915
	[Space(10f)]
	public Interact receiveScriptPageInteract;

	// Token: 0x04000B64 RID: 2916
	public Interact moreScriptPagesInteract;

	// Token: 0x04000B65 RID: 2917
	[Space(10f)]
	public List<MazeManLogic.IntroEvent> introEvents = new List<MazeManLogic.IntroEvent>();

	// Token: 0x04000B66 RID: 2918
	public List<MazeManLogic.TriggerRoom> triggerRooms = new List<MazeManLogic.TriggerRoom>();

	// Token: 0x04000B67 RID: 2919
	public List<TransitionSettings> deniedInteractTransitions = new List<TransitionSettings>();

	// Token: 0x04000B68 RID: 2920
	[Space(10f)]
	public MeshFilter interrogationSignInRoom;

	// Token: 0x04000B69 RID: 2921
	public List<Mesh> interrogationSignVariations = new List<Mesh>(9) { null, null, null, null, null, null, null, null, null };

	// Token: 0x04000B6A RID: 2922
	[Space(10f)]
	public Interact observationBeginInteract;

	// Token: 0x04000B6B RID: 2923
	public CutsceneAsset cutsceneApproachFront;

	// Token: 0x04000B6C RID: 2924
	public CutsceneAsset cutsceneApproachBehind;

	// Token: 0x04000B6D RID: 2925
	public CutsceneAsset cutsceneApproachLeft;

	// Token: 0x04000B6E RID: 2926
	public CutsceneAsset cutsceneApproachRight;

	// Token: 0x04000B6F RID: 2927
	[Space(10f)]
	public Interact observationQuestionInteract;

	// Token: 0x04000B70 RID: 2928
	public Interact observationFailInteract;

	// Token: 0x04000B71 RID: 2929
	public Interact observationSuccessInteract;

	// Token: 0x04000B72 RID: 2930
	public List<MazeManLogic.ObservationScenario> observationScenarios = new List<MazeManLogic.ObservationScenario>();

	// Token: 0x04000B73 RID: 2931
	[Space(10f)]
	public float musicTrackFadeIn = 1f;

	// Token: 0x04000B74 RID: 2932
	public float musicTrackFadeOut = 1f;

	// Token: 0x04000B75 RID: 2933
	public List<MazeManLogic.MusicScenario> musicScenarios = new List<MazeManLogic.MusicScenario>();

	// Token: 0x04000B76 RID: 2934
	private static MazeManLogic l_hInstance;

	// Token: 0x04000B77 RID: 2935
	private bool m_bIsMazeManInRoom;

	// Token: 0x04000B78 RID: 2936
	private bool m_bIsMazeManNextDoor;

	// Token: 0x04000B79 RID: 2937
	private bool m_bIsMazeManReleased;

	// Token: 0x04000B7A RID: 2938
	private bool m_bIsMazeManSpawnBlocked;

	// Token: 0x04000B7B RID: 2939
	private bool m_bHasNextMazeManSpawned;

	// Token: 0x04000B7C RID: 2940
	private float m_fDelayBeforeNextMazeMan;

	// Token: 0x04000B7D RID: 2941
	private int m_nLastDeniedInteractTransitionSpawnFrame = -1;

	// Token: 0x04000B7E RID: 2942
	private MazeManLogic.TriggerRoom m_hCurrentTriggerRoom;

	// Token: 0x04000B7F RID: 2943
	private int m_nCurrentObservationScenario = -1;

	// Token: 0x04000B80 RID: 2944
	private List<RoomParent> m_hObservationRooms = new List<RoomParent>();

	// Token: 0x04000B81 RID: 2945
	private Interact.DIALOGCUTSCENE m_hApproachCutsceneDialog;

	// Token: 0x04000B82 RID: 2946
	private Interact.EVENT m_hObservationTeleportEvent;

	// Token: 0x04000B83 RID: 2947
	private MeshFilter m_hInterrogationMazeManHead;

	// Token: 0x04000B84 RID: 2948
	private Interact.EVENT m_hInterrogationScriptItemEvent;

	// Token: 0x04000B85 RID: 2949
	private Interact.DIALOGDOCUMENT m_hInterrogationScriptDocumentDialog;

	// Token: 0x04000B86 RID: 2950
	private Interact.DIALOG m_hCopyContemplateScriptFromDialog;

	// Token: 0x04000B87 RID: 2951
	private Vector3 m_vLoreleiEnterPos = Vector3.zero;

	// Token: 0x04000B88 RID: 2952
	private Vector3 m_vLoreleiEnterDir = Vector3.forward;

	// Token: 0x04000B89 RID: 2953
	private bool m_bIntroFirstSpawn;

	// Token: 0x04000B8A RID: 2954
	private float m_fIntroFirstSpawn;

	// Token: 0x04000B8B RID: 2955
	private int m_nPreIntroRequiredRoomChanges = -1;

	// Token: 0x04000B8C RID: 2956
	private List<RoomParent> m_hPreIntroVisitedRooms = new List<RoomParent>();

	// Token: 0x04000B8D RID: 2957
	private bool m_bIntroRequiresRoomChange;

	// Token: 0x04000B8E RID: 2958
	private List<Transform> m_hActiveDoors = new List<Transform>();

	// Token: 0x04000B8F RID: 2959
	private List<RoomParent> m_hAllNextDoorRooms = new List<RoomParent>();

	// Token: 0x04000B90 RID: 2960
	private float m_fStateTime;

	// Token: 0x04000B91 RID: 2961
	private MazeManLogic.STATE m_nState;

	// Token: 0x04000B92 RID: 2962
	private float m_fCurrentMaxSpeed;

	// Token: 0x04000B93 RID: 2963
	private float m_fCurrentMoveSpeed;

	// Token: 0x04000B94 RID: 2964
	private float m_fClosestDistanceToLorelei = float.MaxValue;

	// Token: 0x04000B95 RID: 2965
	private float m_fRespawnDelay;

	// Token: 0x04000B96 RID: 2966
	private float m_fRespawnRemainingMove;

	// Token: 0x04000B97 RID: 2967
	private float m_fCurrentTurnLeanValue;

	// Token: 0x04000B98 RID: 2968
	private float m_fCurrentRaiseArmsBlend;

	// Token: 0x04000B99 RID: 2969
	private float m_fCatchRemainingMove;

	// Token: 0x04000B9A RID: 2970
	private float m_fCurrentTotalMove;

	// Token: 0x04000B9B RID: 2971
	private Vector3 m_vLastFrameDeltaMove = Vector3.zero;

	// Token: 0x04000B9C RID: 2972
	private Vector3 m_vTargetWalkDir = Vector3.forward;

	// Token: 0x04000B9D RID: 2973
	private Vector3 m_vCurrentWalkDir = Vector3.forward;

	// Token: 0x04000B9E RID: 2974
	private Animator m_hAnimator;

	// Token: 0x04000B9F RID: 2975
	private SGGradientOverlayCenterOverride m_hGradientOverlayCenterOverride;

	// Token: 0x04000BA0 RID: 2976
	private RoomCameraModifier m_hRoomCameraModifier;

	// Token: 0x04000BA1 RID: 2977
	private float m_fRoomCameraModifierAmount;

	// Token: 0x04000BA2 RID: 2978
	private GameObject m_hMazeManInst;

	// Token: 0x04000BA3 RID: 2979
	private MeshFilter m_hHeadMeshFilter;

	// Token: 0x04000BA4 RID: 2980
	private bool m_bReplaceCutsceneHeadPending;

	// Token: 0x04000BA5 RID: 2981
	private bool m_bReplaceCutsceneMazePending;

	// Token: 0x04000BA6 RID: 2982
	private Transform m_hParentTransform;

	// Token: 0x04000BA7 RID: 2983
	private AIPath m_hPathAI;

	// Token: 0x04000BA8 RID: 2984
	private Transform m_hPathAITransform;

	// Token: 0x04000BA9 RID: 2985
	private bool m_bPathGlitchInProgress;

	// Token: 0x04000BAA RID: 2986
	private float m_fPathGlitchDelay;

	// Token: 0x04000BAB RID: 2987
	private float m_fPathGlitchRemainingTime;

	// Token: 0x04000BAC RID: 2988
	private float m_fPathGlitchRemainingMove = float.MaxValue;

	// Token: 0x04000BAD RID: 2989
	private int m_nPathSearchCount;

	// Token: 0x04000BAE RID: 2990
	private bool m_bPathSearchInProgress;

	// Token: 0x04000BAF RID: 2991
	private Vector3 m_vPathTargetPos = Vector3.zero;

	// Token: 0x04000BB0 RID: 2992
	private float m_fLatestPathLength;

	// Token: 0x04000BB1 RID: 2993
	private List<Vector3> m_hLatestPathPoints = new List<Vector3>();

	// Token: 0x04000BB2 RID: 2994
	private List<float> m_hLatestPathPointDistances = new List<float>();

	// Token: 0x04000BB3 RID: 2995
	private SGFW.GameUtils.SGVector3Curve m_hLatestPathCurve = new SGFW.GameUtils.SGVector3Curve();

	// Token: 0x04000BB4 RID: 2996
	private float m_fLoopSoundVolumeScaler = 1f;

	// Token: 0x04000BB5 RID: 2997
	private SubTrackModifier m_hSubTrackModifier;

	// Token: 0x04000BB6 RID: 2998
	private InterrogationMusic m_hInterrogationMusic;

	// Token: 0x04000BB7 RID: 2999
	private CharacterVisualMode m_hVisualModeScript;

	// Token: 0x04000BB8 RID: 3000
	private GlobalShaderParams m_hGameViewGlobalShaderParams;

	// Token: 0x04000BB9 RID: 3001
	private int m_nReceiveScriptPageBeginCount;

	// Token: 0x04000BBA RID: 3002
	private int m_nIgnoreStandStillDisappear;

	// Token: 0x020002E7 RID: 743
	[Serializable]
	public class TriggerRoom
	{
		// Token: 0x0400247B RID: 9339
		[NonSerialized]
		public int firstSpawnCount;

		// Token: 0x0400247C RID: 9340
		[NonSerialized]
		public float chanceOfSpawn = 1f;

		// Token: 0x0400247D RID: 9341
		[NonSerialized]
		public Vector3 lastSpawnPos = Vector3.zero;

		// Token: 0x0400247E RID: 9342
		[NonSerialized]
		public List<BoxCollider> blockingColliders = new List<BoxCollider>();

		// Token: 0x0400247F RID: 9343
		public RoomParent roomParent;

		// Token: 0x04002480 RID: 9344
		public bool introExcluded;

		// Token: 0x04002481 RID: 9345
		[Header("Conditions (optional)")]
		public Interact requiredInteract;

		// Token: 0x04002482 RID: 9346
		public GameObject blockingVolumes;

		// Token: 0x04002483 RID: 9347
		public string blockingFlag = string.Empty;
	}

	// Token: 0x020002E8 RID: 744
	[Serializable]
	public class ObservationScenario
	{
		// Token: 0x06001D05 RID: 7429 RVA: 0x000E97D8 File Offset: 0x000E79D8
		public int GetNextQuestion()
		{
			if (this.questions.Count == 0)
			{
				return -1;
			}
			if (this.questions.Count < 2)
			{
				return 0;
			}
			if (this.lastQuestionShown == -1)
			{
				this.lastQuestionShown = global::UnityEngine.Random.Range(0, this.questions.Count);
			}
			else
			{
				int num = this.lastQuestionShown;
				while (num == this.lastQuestionShown)
				{
					this.lastQuestionShown = global::UnityEngine.Random.Range(0, this.questions.Count);
				}
			}
			return this.lastQuestionShown;
		}

		// Token: 0x04002484 RID: 9348
		[NonSerialized]
		public int lastQuestionShown = -1;

		// Token: 0x04002485 RID: 9349
		public GameObject startPoint;

		// Token: 0x04002486 RID: 9350
		public Mesh slabMesh;

		// Token: 0x04002487 RID: 9351
		public InventoryItem scriptPageItem;

		// Token: 0x04002488 RID: 9352
		public DocumentAsset scriptPageDocument;

		// Token: 0x04002489 RID: 9353
		public List<MazeManLogic.ObservationScenario.QuestionAndAnswers> questions = new List<MazeManLogic.ObservationScenario.QuestionAndAnswers>();

		// Token: 0x0400248A RID: 9354
		[NonSerialized]
		public string m_sSuccessFlag = string.Empty;

		// Token: 0x02000506 RID: 1286
		[Serializable]
		public class QuestionAndAnswers
		{
			// Token: 0x04002EF8 RID: 12024
			public string question = string.Empty;

			// Token: 0x04002EF9 RID: 12025
			public int correctAnswer = -1;

			// Token: 0x04002EFA RID: 12026
			public List<string> answers = new List<string>();
		}
	}

	// Token: 0x020002E9 RID: 745
	[Serializable]
	public class ScenarioTrack
	{
		// Token: 0x0400248B RID: 9355
		public AudioPreset musicPreset;

		// Token: 0x0400248C RID: 9356
		[SGClampFloat(0f, 1f)]
		public float targetVolume = 1f;
	}

	// Token: 0x020002EA RID: 746
	[Serializable]
	public class MusicScenario
	{
		// Token: 0x0400248D RID: 9357
		public MazeManLogic.MusicScenario.TriggerType triggerType;

		// Token: 0x0400248E RID: 9358
		public Interact triggerInteract;

		// Token: 0x0400248F RID: 9359
		public string triggerDialogDesc = string.Empty;

		// Token: 0x04002490 RID: 9360
		[NonSerialized]
		public Interact.DIALOG triggerDialog;

		// Token: 0x04002491 RID: 9361
		public List<MazeManLogic.ScenarioTrack> activeTracks = new List<MazeManLogic.ScenarioTrack>();

		// Token: 0x02000507 RID: 1287
		public enum TriggerType
		{
			// Token: 0x04002EFC RID: 12028
			InteractBegin,
			// Token: 0x04002EFD RID: 12029
			InteractComplete,
			// Token: 0x04002EFE RID: 12030
			DialogBegin,
			// Token: 0x04002EFF RID: 12031
			DialogComplete
		}
	}

	// Token: 0x020002EB RID: 747
	[Serializable]
	public class IntroEvent
	{
		// Token: 0x04002492 RID: 9362
		[NonSerialized]
		public bool showIfRequested;

		// Token: 0x04002493 RID: 9363
		public float eventDistance;

		// Token: 0x04002494 RID: 9364
		public Interact eventInteract;

		// Token: 0x04002495 RID: 9365
		public bool requireRoomChangeWhenShown;
	}

	// Token: 0x020002EC RID: 748
	public enum STATE
	{
		// Token: 0x04002497 RID: 9367
		Hidden,
		// Token: 0x04002498 RID: 9368
		FirstSpawn,
		// Token: 0x04002499 RID: 9369
		PreAppear,
		// Token: 0x0400249A RID: 9370
		Appear,
		// Token: 0x0400249B RID: 9371
		Follow,
		// Token: 0x0400249C RID: 9372
		Disappear,
		// Token: 0x0400249D RID: 9373
		Teleport,
		// Token: 0x0400249E RID: 9374
		Catch,
		// Token: 0x0400249F RID: 9375
		Observation
	}

	// Token: 0x020002ED RID: 749
	public class MAZEMANSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001D0A RID: 7434 RVA: 0x000E98B4 File Offset: 0x000E7AB4
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bMazeManReleased = hBinaryReader.ReadBoolean();
			this.bHasNextMazeManSpawned = hBinaryReader.ReadBoolean();
			this.fDelayBeforeNextMazeMan = hBinaryReader.ReadSingle();
			int num = hBinaryReader.ReadInt32();
			this.hTriggerRoomFirstSpawnCount.Clear();
			this.hTriggerRoomFirstSpawnCount.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				int num2 = hBinaryReader.ReadInt32();
				this.hTriggerRoomFirstSpawnCount.Add(num2);
			}
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x000E9924 File Offset: 0x000E7B24
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bMazeManReleased);
			hBinaryWriter.Write(this.bHasNextMazeManSpawned);
			hBinaryWriter.Write(this.fDelayBeforeNextMazeMan);
			int count = this.hTriggerRoomFirstSpawnCount.Count;
			hBinaryWriter.Write(count);
			for (int i = 0; i < count; i++)
			{
				hBinaryWriter.Write(this.hTriggerRoomFirstSpawnCount[i]);
			}
		}

		// Token: 0x040024A0 RID: 9376
		public bool bMazeManReleased;

		// Token: 0x040024A1 RID: 9377
		public bool bHasNextMazeManSpawned;

		// Token: 0x040024A2 RID: 9378
		public float fDelayBeforeNextMazeMan;

		// Token: 0x040024A3 RID: 9379
		public List<int> hTriggerRoomFirstSpawnCount = new List<int>();
	}
}
