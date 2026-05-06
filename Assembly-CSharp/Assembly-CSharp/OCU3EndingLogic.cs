using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000DF RID: 223
public class OCU3EndingLogic : MonoBehaviour
{
	// Token: 0x17000042 RID: 66
	// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0004CD58 File Offset: 0x0004AF58
	public static OCU3EndingLogic Instance
	{
		get
		{
			return OCU3EndingLogic.l_hInstance;
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0004CD5F File Offset: 0x0004AF5F
	public static bool IsInitiated
	{
		get
		{
			return OCU3EndingLogic.l_hInstance != null;
		}
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x0004CD6C File Offset: 0x0004AF6C
	public void Init()
	{
		if (OCU3EndingLogic.l_hInstance != null)
		{
			return;
		}
		OCU3EndingLogic.l_hInstance = this;
		this.m_hEndingMusic = new OCU3EndingMusic();
		this.m_hEndingMusic.Init(this);
		this.m_hRenzoMusic = new OCU3RenzoMusic();
		this.m_hRenzoMusic.Init(this);
		this.InitCodeOverlay();
		this.InitTruthOverlay();
		if (this.endingFalloffTransform != null)
		{
			this.m_hEndingFalloffRoom = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(this.endingFalloffTransform);
		}
		if (this.endingSolvedInteract != null)
		{
			Interact interact = this.endingSolvedInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Remove(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact2 = this.endingSolvedInteract;
			interact2.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact2.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			for (int i = 0; i < this.endingSolvedInteractEvents.Count; i++)
			{
				OCU3EndingLogic.EndingSolvedInteractEvent endingSolvedInteractEvent = this.endingSolvedInteractEvents[i];
				if (endingSolvedInteractEvent.interact != null && endingSolvedInteractEvent.interact.hDialogs.Count == 1)
				{
					List<Interact.EVENT> eventsOfType = endingSolvedInteractEvent.interact.hDialogs[0].GetEventsOfType(Interact.EVENT.TYPE.TeleportLorelei, false);
					if (eventsOfType.Count > 0 && eventsOfType[0].hObject != null)
					{
						this.m_hEndingSolvedTeleportTarget = eventsOfType[0].hObject.transform;
						this.m_hEndingSolvedTeleportInteract = endingSolvedInteractEvent.interact;
						this.m_hEndingSolvedTeleportInteract.OnInteractCompleteCallback = new Interact.InteractCompleteCallback(this.OnInteractComplete);
					}
				}
			}
		}
		for (int j = 0; j < this.endingSequence.Count; j++)
		{
			OCU3EndingLogic.EndingRooms endingRooms = this.endingSequence[j];
			for (int k = 0; k < endingRooms.roomList.Count; k++)
			{
				if (endingRooms.roomList[k] != null && !this.m_hResolveEndingRooms.ContainsKey(endingRooms.roomList[k]))
				{
					this.m_hResolveEndingRooms.Add(endingRooms.roomList[k], endingRooms);
				}
			}
		}
		for (int l = 0; l < this.config.codeTransitions.Count; l++)
		{
			if (this.config.codeTransitions[l].codeTransition != null)
			{
				this.m_hResolveCodeTransition.Add(this.config.codeTransitions[l].codeTransition, this.config.codeTransitions[l]);
			}
		}
		for (int m = 0; m < this.endingHints.Count; m++)
		{
			if (this.endingHints[m].cameraZone != null)
			{
				this.m_hResolveEndingHints.Add(this.endingHints[m].cameraZone, this.endingHints[m]);
			}
		}
		for (int n = 0; n < this.interactCodeOverlay.Count; n++)
		{
			OCU3EndingLogic.InteractCodeOverlay interactCodeOverlay = this.interactCodeOverlay[n];
			for (int num = 0; num < interactCodeOverlay.triggerList.Count; num++)
			{
				Interact interact3 = interactCodeOverlay.triggerList[num];
				if (interact3 != null && !this.m_hResolveInteractCode.ContainsKey(interact3))
				{
					Interact interact4 = interact3;
					interact4.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Remove(interact4.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
					Interact interact5 = interact3;
					interact5.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact5.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
					this.m_hResolveInteractCode.Add(interact3, interactCodeOverlay);
				}
			}
		}
		if (this.endingSolvedMiniViewObject != null)
		{
			this.m_hEndingSolvedMiniViewInitialTransform = new SGTransitionData();
			this.m_hEndingSolvedMiniViewInitialTransform.CopyFromTransform(this.endingSolvedMiniViewObject);
		}
		if (this.renzoEndingInteract != null)
		{
			Interact interact6 = this.renzoEndingInteract;
			interact6.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Remove(interact6.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact7 = this.renzoEndingInteract;
			interact7.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact7.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		}
		this.OnReset(false);
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x0004D1BB File Offset: 0x0004B3BB
	public void OnInitComplete()
	{
		this.m_hTruthOverlayBackgroundElement = SGFW.GameLogic.LevelLogic.GetLevelUI().FindElementByName("OCU3_NineTruth_Hint_BG");
		if (this.m_hTruthOverlayBackgroundElement != null)
		{
			this.m_hTruthOverlayBackgroundElement.SetVisible(false);
		}
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x0004D1F6 File Offset: 0x0004B3F6
	private void OnDestroy()
	{
		OCU3EndingLogic.l_hInstance = null;
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0004D200 File Offset: 0x0004B400
	public void OnReset(bool bLoadState = false)
	{
		this.m_nActiveHintIndex = -1;
		this.m_nActiveCodeRoomIndex = -1;
		this.m_bIsEndingSolved = false;
		this.m_fTimeSinceEndingSolved = 0f;
		this.m_bEndingSolvedMiniViewSlowDown = false;
		this.m_fEndingSolvedMiniViewCurrentRotation = 0f;
		if (this.endingSolvedMiniViewObject != null)
		{
			this.m_hEndingSolvedMiniViewInitialTransform.CopyToTransform(this.endingSolvedMiniViewObject);
		}
		this.m_bOutroTransitionPending = false;
		this.m_bRenzoEndingMusicPending = true;
		this.m_bRenzoEndingInteractTriggered = false;
		for (int i = 0; i < this.endingSolvedFlagEvents.Count; i++)
		{
			this.endingSolvedFlagEvents[i].eventPending = false;
		}
		for (int j = 0; j < this.endingSolvedInteractEvents.Count; j++)
		{
			this.endingSolvedInteractEvents[j].eventPending = false;
		}
		this.m_hRenzoMusic.OnReset();
		this.m_hEndingMusic.OnReset();
		this.m_hCodeOverlayElement.OnReset();
		this.m_fTruthLowPassModifier = 0f;
		this.m_fTruthVolumeMultiplier = 1f;
		this.SetTruthOverlayUIEnabled(false);
		this.m_bRestoreCodeOverlayColors = false;
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x0004D308 File Offset: 0x0004B508
	public bool IsRunning()
	{
		return this.m_bIsEndingUnlocked;
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x0004D310 File Offset: 0x0004B510
	public bool IsEndingSolved()
	{
		return this.m_bIsEndingSolved;
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x0004D318 File Offset: 0x0004B518
	public bool IsRenzoMusicPlaying()
	{
		return !this.m_bRenzoEndingMusicPending;
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x0004D323 File Offset: 0x0004B523
	public bool IsPartOfEndingSequence(RoomParent hRoom)
	{
		return hRoom != null && this.m_hResolveEndingRooms.ContainsKey(hRoom);
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0004D33C File Offset: 0x0004B53C
	public void SetLoreleiCameraZone(RoomCameraZone hCameraZone)
	{
		if (hCameraZone != null)
		{
			OCU3EndingLogic.EndingHint endingHint;
			if (!this.m_hResolveEndingHints.TryGetValue(hCameraZone, out endingHint))
			{
				this.m_nActiveHintIndex = -1;
				return;
			}
			if (this.endingHints.IndexOf(endingHint) != this.m_nActiveHintIndex)
			{
				this.m_nActiveHintIndex = this.endingHints.IndexOf(endingHint);
				this.SetTruthOverlayText(endingHint.GetText());
				return;
			}
		}
		else
		{
			this.m_nActiveHintIndex = -1;
		}
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0004D3A4 File Offset: 0x0004B5A4
	public void OnLoreleiRoomChange(RoomParent hLeaveRoom, RoomParent hEnterRoom)
	{
		if (!this.m_bIsEndingUnlocked || hEnterRoom == null)
		{
			return;
		}
		OCU3EndingLogic.EndingRooms endingRooms;
		if (this.m_hResolveEndingRooms.TryGetValue(hEnterRoom, out endingRooms))
		{
			float num;
			if (this.endingSequence.Count > 1)
			{
				num = (float)this.endingSequence.IndexOf(endingRooms) / (float)(this.endingSequence.Count - 1);
			}
			else
			{
				num = 1f;
			}
			this.m_hEndingMusic.OnTrackVolumeChange(OCU3EndingMusic.TrackVolumeMode.Rooms, num, true);
		}
		else
		{
			this.m_hEndingMusic.OnTrackVolumeChange(OCU3EndingMusic.TrackVolumeMode.Rooms, 0f, false);
		}
		this.m_nActiveCodeRoomIndex = -1;
		int i = 0;
		int count = this.enterRoomCodeOverlay.Count;
		while (i < count)
		{
			OCU3EndingLogic.EnterRoomCodeOverlay enterRoomCodeOverlay = this.enterRoomCodeOverlay[i];
			if (enterRoomCodeOverlay.roomParent == hEnterRoom)
			{
				this.m_nActiveCodeRoomIndex = i;
				if (this.m_nActiveHintIndex != -1)
				{
					this.m_hCodeOverlayElement.SetGlobalColors(this.config.codeOverlayOverrideTextEmissive01, this.config.codeOverlayOverrideTextEmissive02, this.config.codeOverlayOverrideTextAlpha);
				}
				else
				{
					this.m_hCodeOverlayElement.SetGlobalColors(enterRoomCodeOverlay.textEmissive01, enterRoomCodeOverlay.textEmissive02, enterRoomCodeOverlay.textAlpha);
				}
				if (hLeaveRoom != null)
				{
					this.AddCodeOverlayText(enterRoomCodeOverlay.GetText());
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		this.SetCodeOverlayUIEnabled(this.m_bIsEndingUnlocked);
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0004D4F4 File Offset: 0x0004B6F4
	public void OnTransitionBegin(TransitionSettings hTransition)
	{
		OCU3EndingConfig.CodeTransition codeTransition;
		if (this.m_hResolveCodeTransition.TryGetValue(hTransition, out codeTransition))
		{
			this.AddCodeOverlayText(codeTransition.GetText());
		}
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x0004D520 File Offset: 0x0004B720
	private void OnInteractBegin(Interact hInteract)
	{
		if (hInteract == this.endingSolvedInteract)
		{
			this.m_bIsEndingSolved = true;
			this.m_fTimeSinceEndingSolved = 0f;
			this.m_bOutroTransitionPending = this.endingOutroCompleteMiniViewTransition != null;
			for (int i = 0; i < this.endingSolvedFlagEvents.Count; i++)
			{
				this.endingSolvedFlagEvents[i].eventPending = true;
			}
			for (int j = 0; j < this.endingSolvedInteractEvents.Count; j++)
			{
				this.endingSolvedInteractEvents[j].eventPending = true;
			}
			if (this.endingSolvedMiniViewTransition != null)
			{
				SGFW.GameLogic.LevelLogic.SetMiniViewTransition(this.endingSolvedMiniViewTransition, FuzzyTransition.TransitionType.Generic, 0f);
				return;
			}
		}
		else if (hInteract == this.renzoEndingInteract)
		{
			this.m_bRenzoEndingInteractTriggered = true;
			this.m_hRenzoMusic.OnTrackVolumeChange(OCU3RenzoMusic.TrackVolumeMode.Interact, 0f);
		}
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0004D604 File Offset: 0x0004B804
	private void OnInteractComplete(Interact hInteract)
	{
		OCU3EndingLogic.InteractCodeOverlay interactCodeOverlay;
		if (this.m_hResolveInteractCode.TryGetValue(hInteract, out interactCodeOverlay))
		{
			this.AddCodeOverlayText(interactCodeOverlay.GetText());
		}
		if (hInteract == this.m_hEndingSolvedTeleportInteract)
		{
			SGFW.GameLogic.LevelLogic.GetLorelei().SetCharacterRotation(this.m_hEndingSolvedTeleportTarget.rotation);
		}
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x0004D65C File Offset: 0x0004B85C
	public void OnInteractFlagsChanged(InteractHandler hInteractHandler)
	{
		if (hInteractHandler.HasFlag(this.endingActiveFlag))
		{
			if (!this.m_bIsEndingUnlocked)
			{
				this.m_bIsEndingUnlocked = true;
				this.m_hEndingMusic.OnBeginPlayback();
				this.OnLoreleiRoomChange(null, FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom);
				this.SetCodeOverlayUIEnabled(this.m_bIsEndingUnlocked);
				return;
			}
		}
		else if (this.m_bIsEndingUnlocked)
		{
			this.m_hEndingMusic.OnReset();
			this.m_bIsEndingUnlocked = false;
			this.m_nActiveHintIndex = -1;
			this.m_nActiveCodeRoomIndex = -1;
			this.SetCodeOverlayUIEnabled(this.m_bIsEndingUnlocked);
			this.SetTruthOverlayUIEnabled(this.m_bIsEndingUnlocked);
		}
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0004D6EC File Offset: 0x0004B8EC
	private void UpdateAudio(float fDeltaTime)
	{
		if (this.config.truthTrackVolumeEnabled)
		{
			float num = fDeltaTime / Mathf.Max(this.config.truthTrackVolumeFadeTime, Mathf.Epsilon);
			if (this.m_bTruthOverlayEnabled)
			{
				this.m_fTruthVolumeMultiplier -= num;
			}
			else
			{
				this.m_fTruthVolumeMultiplier += num;
			}
			this.m_fTruthVolumeMultiplier = Mathf.Clamp(this.m_fTruthVolumeMultiplier, this.config.truthTrackVolumeWhenActive, 1f);
		}
		else
		{
			this.m_fTruthVolumeMultiplier = 1f;
		}
		if (this.config.truthTrackLowPassEnabled)
		{
			float num2 = fDeltaTime / Mathf.Max(this.config.truthTrackLowPassFadeTime, Mathf.Epsilon);
			if (this.m_bTruthOverlayEnabled)
			{
				this.m_fTruthLowPassModifier += num2;
			}
			else
			{
				this.m_fTruthLowPassModifier -= num2;
			}
			this.m_fTruthLowPassModifier = Mathf.Clamp(this.m_fTruthLowPassModifier, 0f, this.config.truthTrackLowPassWhenActive);
		}
		else
		{
			this.m_fTruthLowPassModifier = 0f;
		}
		if (this.m_bIsEndingSolved)
		{
			float num3 = Mathf.Clamp01(this.m_fTimeSinceEndingSolved / Mathf.Max(Mathf.Epsilon, this.endingSolvedTrackDuration));
			this.m_hEndingMusic.OnTrackVolumeChange(OCU3EndingMusic.TrackVolumeMode.Solved, num3, true);
			if (this.m_bRenzoEndingInteractTriggered)
			{
				float num4 = 1f;
				if (InteractHandler.Instance.IsInteractInProgress() && InteractHandler.Instance.GetActiveInteract() == this.renzoEndingInteract)
				{
					int num5 = this.renzoEndingInteract.hDialogs.IndexOf(InteractHandler.Instance.GetActiveDialog());
					if (num5 != -1)
					{
						num4 = Mathf.Clamp01((float)num5 / (float)(this.renzoEndingInteract.hDialogs.Count - 1));
					}
				}
				this.m_hRenzoMusic.OnTrackVolumeChange(OCU3RenzoMusic.TrackVolumeMode.Interact, num4);
			}
			else if (!this.m_bRenzoEndingMusicPending && this.renzoEndingFalloffTransform != null)
			{
				float magnitude = (FuzzyGameState.LoreleiState.l_vPosition - this.renzoEndingFalloffTransform.position).magnitude;
				if (magnitude < this.renzoEndingFalloffOuterRadius)
				{
					float num6 = 1f - Mathf.Clamp01((magnitude - this.renzoEndingFalloffInnerRadius) / (this.renzoEndingFalloffOuterRadius - this.renzoEndingFalloffInnerRadius));
					this.m_hRenzoMusic.OnTrackVolumeChange(OCU3RenzoMusic.TrackVolumeMode.Falloff, num6);
				}
				else
				{
					this.m_hRenzoMusic.OnTrackVolumeChange(OCU3RenzoMusic.TrackVolumeMode.Falloff, 0f);
				}
			}
		}
		else if (this.m_hEndingFalloffRoom != null && this.m_hEndingFalloffRoom == FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom)
		{
			float magnitude2 = (FuzzyGameState.LoreleiState.l_vPosition - this.endingFalloffTransform.position).magnitude;
			if (magnitude2 < this.endingFalloffOuterRadius)
			{
				float num7 = 1f - Mathf.Clamp01((magnitude2 - this.endingFalloffInnerRadius) / (this.endingFalloffOuterRadius - this.endingFalloffInnerRadius));
				this.m_hEndingMusic.OnTrackVolumeChange(OCU3EndingMusic.TrackVolumeMode.Falloff, num7, true);
			}
			else
			{
				this.m_hEndingMusic.OnTrackVolumeChange(OCU3EndingMusic.TrackVolumeMode.Rooms, 1f, true);
			}
		}
		this.m_hRenzoMusic.OnUpdate(fDeltaTime, 1f, 0f);
		this.m_hEndingMusic.OnUpdate(fDeltaTime, this.m_fTruthVolumeMultiplier, this.m_fTruthLowPassModifier);
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x0004D9F8 File Offset: 0x0004BBF8
	private void UpdateSolvedEvents(float fDeltaTime)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.m_fTimeSinceEndingSolved += fDeltaTime;
		if (this.m_bRenzoEndingMusicPending && this.m_fTimeSinceEndingSolved > this.renzoEndingMusicDelay)
		{
			this.m_bRenzoEndingMusicPending = false;
			this.m_hRenzoMusic.OnBeginPlayback();
			this.m_hRenzoMusic.OnTrackVolumeChange(OCU3RenzoMusic.TrackVolumeMode.Falloff, 0f);
		}
		for (int i = 0; i < this.endingSolvedFlagEvents.Count; i++)
		{
			OCU3EndingLogic.EndingSolvedFlagEvent endingSolvedFlagEvent = this.endingSolvedFlagEvents[i];
			if (endingSolvedFlagEvent.eventPending && this.m_fTimeSinceEndingSolved >= endingSolvedFlagEvent.addFlagDelay)
			{
				endingSolvedFlagEvent.eventPending = false;
				if (!string.IsNullOrEmpty(endingSolvedFlagEvent.addFlag))
				{
					InteractHandler.Instance.External_AddFlag(endingSolvedFlagEvent.addFlag, false);
				}
			}
		}
		for (int j = 0; j < this.endingSolvedInteractEvents.Count; j++)
		{
			OCU3EndingLogic.EndingSolvedInteractEvent endingSolvedInteractEvent = this.endingSolvedInteractEvents[j];
			if (endingSolvedInteractEvent.eventPending && this.m_fTimeSinceEndingSolved >= endingSolvedInteractEvent.interactDelay)
			{
				endingSolvedInteractEvent.eventPending = false;
				if (endingSolvedInteractEvent.interact != null)
				{
					bool flag;
					InteractHandler.Instance.CanInteractShowDialog(endingSolvedInteractEvent.interact, out flag, null);
					levelLogic.RequestInteract(endingSolvedInteractEvent.interact, flag);
				}
			}
		}
		if (this.m_bOutroTransitionPending && this.m_fTimeSinceEndingSolved >= this.endingOutroCompleteDuration)
		{
			this.m_bOutroTransitionPending = false;
			SGFW.GameLogic.LevelLogic.SetMiniViewTransition(this.endingOutroCompleteMiniViewTransition, FuzzyTransition.TransitionType.Generic, 0f);
		}
		if (this.endingSolvedMiniViewObject != null)
		{
			if (!this.m_bEndingSolvedMiniViewSlowDown)
			{
				float num = Mathf.Clamp01((this.m_fTimeSinceEndingSolved - this.endingSolvedMiniViewRotationDelay) / Mathf.Max(Mathf.Epsilon, this.endingSolvedMiniViewRotationFadeInTime));
				float num2 = this.endingSolvedMiniViewRotationSpeed * this.endingSolvedMiniViewRotationFadeIn.Evaluate(num) * fDeltaTime;
				this.m_fEndingSolvedMiniViewCurrentRotation += num2;
				this.endingSolvedMiniViewObject.Rotate(0f, num2, 0f);
				if (this.endingSolvedMiniViewSlowDownTrigger != null && (FuzzyGameState.LoreleiState.l_vPosition - this.endingSolvedMiniViewSlowDownTrigger.position).magnitude < this.endingSolvedMiniViewSlowDownTriggerRadius)
				{
					float num3 = Mathf.Abs(this.m_fEndingSolvedMiniViewCurrentRotation);
					float num4 = 120f - (num3 - (float)((int)(num3 / 120f)) * 120f);
					num4 += 120f * (float)this.endingSolvedMiniViewSlowDownRotationExtraLaps;
					num4 *= Mathf.Sign(this.m_fEndingSolvedMiniViewCurrentRotation);
					this.m_bEndingSolvedMiniViewSlowDown = true;
					this.m_fEndingSolvedMiniViewSlowDownTimer = 0f;
					this.m_fEndingSolvedMiniViewSlowDownDuration = num4 / Mathf.Abs(this.endingSolvedMiniViewRotationSpeed);
					this.m_fEndingSolvedMiniViewSlowDownStartRotation = this.m_fEndingSolvedMiniViewCurrentRotation;
					this.m_fEndingSolvedMiniViewSlowDownTargetRotation = this.m_fEndingSolvedMiniViewCurrentRotation + num4;
					return;
				}
			}
			else
			{
				this.m_fEndingSolvedMiniViewSlowDownTimer += fDeltaTime;
				float num5 = 1f - this.endingSolvedMiniViewSlowDownCurve.Evaluate(this.m_fEndingSolvedMiniViewSlowDownTimer / this.m_fEndingSolvedMiniViewSlowDownDuration);
				this.endingSolvedMiniViewObject.localRotation = Quaternion.Euler(0f, Mathf.Lerp(this.m_fEndingSolvedMiniViewSlowDownStartRotation, this.m_fEndingSolvedMiniViewSlowDownTargetRotation, num5), 0f);
			}
		}
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x0004DD08 File Offset: 0x0004BF08
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bIsEndingUnlocked)
		{
			return;
		}
		if (this.m_bIsEndingSolved)
		{
			this.UpdateSolvedEvents(fDeltaTime);
		}
		this.UpdateAudio(fDeltaTime);
		this.UpdateCodeOverlay(fDeltaTime);
		this.UpdateTruthOverlay(fDeltaTime);
		if (this.m_bRestoreCodeOverlayColors)
		{
			this.m_bRestoreCodeOverlayColors = false;
			if (this.m_nActiveHintIndex != -1)
			{
				this.m_hCodeOverlayElement.SetGlobalColors(this.config.codeOverlayOverrideTextEmissive01, this.config.codeOverlayOverrideTextEmissive02, this.config.codeOverlayOverrideTextAlpha);
				return;
			}
			if (this.m_nActiveCodeRoomIndex != -1)
			{
				OCU3EndingLogic.EnterRoomCodeOverlay enterRoomCodeOverlay = this.enterRoomCodeOverlay[this.m_nActiveCodeRoomIndex];
				this.m_hCodeOverlayElement.SetGlobalColors(enterRoomCodeOverlay.textEmissive01, enterRoomCodeOverlay.textEmissive02, enterRoomCodeOverlay.textAlpha);
			}
		}
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0004DDC0 File Offset: 0x0004BFC0
	public void OnPassiveUpdate(float fDeltaTime)
	{
		if (!this.m_bIsEndingUnlocked)
		{
			return;
		}
		if (this.m_bIsEndingSolved)
		{
			this.UpdateSolvedEvents(fDeltaTime);
		}
		this.UpdateAudio(fDeltaTime);
		this.UpdateCodeOverlay(fDeltaTime);
		this.UpdateTruthOverlay(fDeltaTime);
		if (this.m_bCodeOverlayEnabled && SGFW.GameLogic.LevelLogic.IsPuzzleViewActive())
		{
			this.m_bRestoreCodeOverlayColors = true;
			this.m_hCodeOverlayElement.SetGlobalColors(this.config.codeOverlayPuzzleViewTextEmissive01, this.config.codeOverlayPuzzleViewTextEmissive02, this.config.codeOverlayPuzzleViewTextAlpha);
		}
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x0004DE48 File Offset: 0x0004C048
	private void InitCodeOverlay()
	{
		GameObject gameObject = new GameObject("HUD_OCU3_CodeOverlay");
		this.m_hCodeOverlayElement = gameObject.AddComponent<UIElement_OCU3Ending_CodeOverlay>();
		this.m_hCodeOverlayElement.autoScaleContent = false;
		this.m_hCodeOverlayElement.parentView = this.config.codeOverlayParentView;
		this.m_hCodeOverlayElement.config = this.config;
		this.m_hCodeOverlayElement.vAlign = UIElement.VAlign.Top;
		this.m_hCodeOverlayElement.SetOffset(0f, 0f);
		this.m_hCodeOverlayElement.SetVisible(false);
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x0004DECC File Offset: 0x0004C0CC
	private void SetCodeOverlayUIEnabled(bool bEnabled)
	{
		bEnabled &= this.m_nActiveCodeRoomIndex != -1;
		if (this.m_bCodeOverlayEnabled != bEnabled)
		{
			this.m_bCodeOverlayEnabled = bEnabled;
			this.m_hCodeOverlayElement.SetVisible(this.m_bCodeOverlayEnabled);
		}
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0004DEFF File Offset: 0x0004C0FF
	public void AddCodeOverlayText(string sText)
	{
		if (!string.IsNullOrEmpty(sText))
		{
			this.m_hCodeOverlayElement.AddCode(sText);
		}
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x0004DF18 File Offset: 0x0004C118
	private void UpdateCodeOverlay(float fDeltaTime)
	{
		bool flag = this.m_bIsEndingUnlocked;
		ContemplateLogic instance = ContemplateLogic.Instance;
		if (this.m_bIsEndingSolved && InteractHandler.Instance.HasFlag("CODEOVERLAYOFF"))
		{
			flag = false;
		}
		else if (instance != null && instance.IsContemplateInProgress())
		{
			flag = false;
		}
		else if (InteractHandler.Instance.IsInteractInProgress() && InteractHandler.Instance.GetActiveInteract() == this.endingOwlGirlInteract)
		{
			flag = false;
		}
		this.SetCodeOverlayUIEnabled(flag);
		if (!this.m_bCodeOverlayEnabled)
		{
			return;
		}
		this.m_hCodeOverlayElement.UpdatePrintTime(fDeltaTime);
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x0004DFA8 File Offset: 0x0004C1A8
	private void InitTruthOverlay()
	{
		GameObject gameObject = new GameObject("HUD_OCU3_TruthOverlay");
		this.m_hTruthOverlayElement = gameObject.AddComponent<UIElement_SGText>();
		this.m_hTruthOverlayElement.parentView = this.config.truthOverlayParentView;
		this.m_hTruthOverlayElement.useViewAsTextRect = false;
		this.m_hTruthOverlayElement.autoScaleContent = false;
		this.m_hTruthOverlayElement.textPreset = this.config.truthOverlayTextPreset;
		this.m_hTruthOverlayElement.hAlign = this.config.truthOverlayHAlign;
		this.m_hTruthOverlayElement.vAlign = this.config.truthOverlayVAlign;
		this.m_hTruthOverlayElement.SetOffset(this.config.truthOverlayOffsetX, this.config.truthOverlayOffsetY);
		this.m_hTruthOverlayElement.SetVisible(false);
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x0004E06C File Offset: 0x0004C26C
	private void SetTruthOverlayUIEnabled(bool bEnabled)
	{
		bEnabled &= this.m_nActiveHintIndex != -1;
		if (this.m_bTruthOverlayEnabled != bEnabled)
		{
			this.m_bTruthOverlayEnabled = bEnabled;
			this.m_hTruthOverlayElement.SetVisible(this.m_bTruthOverlayEnabled);
			if (this.m_hTruthOverlayBackgroundElement != null)
			{
				this.m_hTruthOverlayBackgroundElement.SetVisible(this.m_bTruthOverlayEnabled);
			}
			if (this.m_bTruthOverlayEnabled && this.m_bCodeOverlayEnabled)
			{
				this.m_hCodeOverlayElement.SetGlobalColors(this.config.codeOverlayOverrideTextEmissive01, this.config.codeOverlayOverrideTextEmissive02, this.config.codeOverlayOverrideTextAlpha);
			}
		}
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x0004E105 File Offset: 0x0004C305
	public void SetTruthOverlayText(string sText)
	{
		if (!string.IsNullOrEmpty(sText))
		{
			this.m_fTimeSinceTruthTextChange = 0f;
			this.m_hTruthOverlayElement.SetText(sText);
			this.m_hTruthOverlayElement.SetPrintMode(UIElement_SGText.PrintMode.PrintCharacterByCharacter);
			this.m_hTruthOverlayElement.SetPrintModeTime(0f);
		}
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x0004E144 File Offset: 0x0004C344
	private void UpdateTruthOverlay(float fDeltaTime)
	{
		bool flag = this.m_bIsEndingUnlocked && this.m_nActiveHintIndex != -1;
		ContemplateLogic instance = ContemplateLogic.Instance;
		if (instance != null && instance.IsContemplateInProgress())
		{
			flag = false;
		}
		this.SetTruthOverlayUIEnabled(flag);
		if (!this.m_bTruthOverlayEnabled)
		{
			return;
		}
		this.m_fTimeSinceTruthTextChange += fDeltaTime;
		this.m_hTruthOverlayElement.SetPrintModeTime(this.m_fTimeSinceTruthTextChange);
	}

	// Token: 0x04000BBD RID: 3005
	public string endingActiveFlag = "OCU3_SOLVED";

	// Token: 0x04000BBE RID: 3006
	[InlineEditableScriptableObject]
	public OCU3EndingConfig config;

	// Token: 0x04000BBF RID: 3007
	[Space(10f)]
	public List<OCU3EndingLogic.EndingRooms> endingSequence = new List<OCU3EndingLogic.EndingRooms>();

	// Token: 0x04000BC0 RID: 3008
	[Space(10f)]
	public Transform endingFalloffTransform;

	// Token: 0x04000BC1 RID: 3009
	public float endingFalloffInnerRadius;

	// Token: 0x04000BC2 RID: 3010
	public float endingFalloffOuterRadius;

	// Token: 0x04000BC3 RID: 3011
	[Space(10f)]
	public Interact endingOwlGirlInteract;

	// Token: 0x04000BC4 RID: 3012
	[Space(10f)]
	public Interact endingSolvedInteract;

	// Token: 0x04000BC5 RID: 3013
	public float endingSolvedTrackDuration = 4f;

	// Token: 0x04000BC6 RID: 3014
	public TransitionSettings endingSolvedMiniViewTransition;

	// Token: 0x04000BC7 RID: 3015
	public List<OCU3EndingLogic.EndingSolvedFlagEvent> endingSolvedFlagEvents = new List<OCU3EndingLogic.EndingSolvedFlagEvent>();

	// Token: 0x04000BC8 RID: 3016
	public List<OCU3EndingLogic.EndingSolvedInteractEvent> endingSolvedInteractEvents = new List<OCU3EndingLogic.EndingSolvedInteractEvent>();

	// Token: 0x04000BC9 RID: 3017
	[Space(10f)]
	public Transform endingSolvedMiniViewObject;

	// Token: 0x04000BCA RID: 3018
	public float endingSolvedMiniViewRotationSpeed = 30f;

	// Token: 0x04000BCB RID: 3019
	public float endingSolvedMiniViewRotationDelay = 15f;

	// Token: 0x04000BCC RID: 3020
	public float endingSolvedMiniViewRotationFadeInTime = 5f;

	// Token: 0x04000BCD RID: 3021
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve endingSolvedMiniViewRotationFadeIn = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000BCE RID: 3022
	public Transform endingSolvedMiniViewSlowDownTrigger;

	// Token: 0x04000BCF RID: 3023
	public float endingSolvedMiniViewSlowDownTriggerRadius = 2f;

	// Token: 0x04000BD0 RID: 3024
	public int endingSolvedMiniViewSlowDownRotationExtraLaps = 1;

	// Token: 0x04000BD1 RID: 3025
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve endingSolvedMiniViewSlowDownCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000BD2 RID: 3026
	[Space(10f)]
	public float renzoEndingMusicDelay;

	// Token: 0x04000BD3 RID: 3027
	public Interact renzoEndingInteract;

	// Token: 0x04000BD4 RID: 3028
	public Transform renzoEndingFalloffTransform;

	// Token: 0x04000BD5 RID: 3029
	public float renzoEndingFalloffInnerRadius = 1f;

	// Token: 0x04000BD6 RID: 3030
	public float renzoEndingFalloffOuterRadius = 30f;

	// Token: 0x04000BD7 RID: 3031
	[Space(10f)]
	public float endingOutroCompleteDuration = 4f;

	// Token: 0x04000BD8 RID: 3032
	public TransitionSettings endingOutroCompleteMiniViewTransition;

	// Token: 0x04000BD9 RID: 3033
	[Space(10f)]
	public List<OCU3EndingLogic.EnterRoomCodeOverlay> enterRoomCodeOverlay = new List<OCU3EndingLogic.EnterRoomCodeOverlay>();

	// Token: 0x04000BDA RID: 3034
	[Space(10f)]
	public List<OCU3EndingLogic.InteractCodeOverlay> interactCodeOverlay = new List<OCU3EndingLogic.InteractCodeOverlay>();

	// Token: 0x04000BDB RID: 3035
	[Space(10f)]
	public List<OCU3EndingLogic.EndingHint> endingHints = new List<OCU3EndingLogic.EndingHint>();

	// Token: 0x04000BDC RID: 3036
	private static OCU3EndingLogic l_hInstance;

	// Token: 0x04000BDD RID: 3037
	private bool m_bIsEndingUnlocked;

	// Token: 0x04000BDE RID: 3038
	private bool m_bCodeOverlayEnabled;

	// Token: 0x04000BDF RID: 3039
	private bool m_bTruthOverlayEnabled;

	// Token: 0x04000BE0 RID: 3040
	private float m_fTruthLowPassModifier;

	// Token: 0x04000BE1 RID: 3041
	private float m_fTruthVolumeMultiplier = 1f;

	// Token: 0x04000BE2 RID: 3042
	private float m_fTimeSinceTruthTextChange;

	// Token: 0x04000BE3 RID: 3043
	private int m_nActiveHintIndex = -1;

	// Token: 0x04000BE4 RID: 3044
	private int m_nActiveCodeRoomIndex = -1;

	// Token: 0x04000BE5 RID: 3045
	private bool m_bRestoreCodeOverlayColors;

	// Token: 0x04000BE6 RID: 3046
	private RoomParent m_hEndingFalloffRoom;

	// Token: 0x04000BE7 RID: 3047
	private bool m_bIsEndingSolved;

	// Token: 0x04000BE8 RID: 3048
	private float m_fTimeSinceEndingSolved;

	// Token: 0x04000BE9 RID: 3049
	private Transform m_hEndingSolvedTeleportTarget;

	// Token: 0x04000BEA RID: 3050
	private Interact m_hEndingSolvedTeleportInteract;

	// Token: 0x04000BEB RID: 3051
	private float m_fEndingSolvedMiniViewCurrentRotation;

	// Token: 0x04000BEC RID: 3052
	private SGTransitionData m_hEndingSolvedMiniViewInitialTransform;

	// Token: 0x04000BED RID: 3053
	private bool m_bEndingSolvedMiniViewSlowDown;

	// Token: 0x04000BEE RID: 3054
	private float m_fEndingSolvedMiniViewSlowDownTimer;

	// Token: 0x04000BEF RID: 3055
	private float m_fEndingSolvedMiniViewSlowDownDuration;

	// Token: 0x04000BF0 RID: 3056
	private float m_fEndingSolvedMiniViewSlowDownStartRotation;

	// Token: 0x04000BF1 RID: 3057
	private float m_fEndingSolvedMiniViewSlowDownTargetRotation;

	// Token: 0x04000BF2 RID: 3058
	private bool m_bOutroTransitionPending;

	// Token: 0x04000BF3 RID: 3059
	private bool m_bRenzoEndingMusicPending = true;

	// Token: 0x04000BF4 RID: 3060
	private bool m_bRenzoEndingInteractTriggered;

	// Token: 0x04000BF5 RID: 3061
	private Dictionary<RoomParent, OCU3EndingLogic.EndingRooms> m_hResolveEndingRooms = new Dictionary<RoomParent, OCU3EndingLogic.EndingRooms>();

	// Token: 0x04000BF6 RID: 3062
	private Dictionary<RoomCameraZone, OCU3EndingLogic.EndingHint> m_hResolveEndingHints = new Dictionary<RoomCameraZone, OCU3EndingLogic.EndingHint>();

	// Token: 0x04000BF7 RID: 3063
	private Dictionary<Interact, OCU3EndingLogic.InteractCodeOverlay> m_hResolveInteractCode = new Dictionary<Interact, OCU3EndingLogic.InteractCodeOverlay>();

	// Token: 0x04000BF8 RID: 3064
	private Dictionary<TransitionSettings, OCU3EndingConfig.CodeTransition> m_hResolveCodeTransition = new Dictionary<TransitionSettings, OCU3EndingConfig.CodeTransition>();

	// Token: 0x04000BF9 RID: 3065
	private OCU3RenzoMusic m_hRenzoMusic;

	// Token: 0x04000BFA RID: 3066
	private OCU3EndingMusic m_hEndingMusic;

	// Token: 0x04000BFB RID: 3067
	private UIElement_SGText m_hTruthOverlayElement;

	// Token: 0x04000BFC RID: 3068
	private UIElement m_hTruthOverlayBackgroundElement;

	// Token: 0x04000BFD RID: 3069
	private UIElement_OCU3Ending_CodeOverlay m_hCodeOverlayElement;

	// Token: 0x020002EE RID: 750
	[Serializable]
	public class EndingRooms
	{
		// Token: 0x040024A4 RID: 9380
		public List<RoomParent> roomList;
	}

	// Token: 0x020002EF RID: 751
	[Serializable]
	public class EnterRoomCodeOverlay
	{
		// Token: 0x06001D0E RID: 7438 RVA: 0x000E99A1 File Offset: 0x000E7BA1
		public string GetText()
		{
			return this.roomCode;
		}

		// Token: 0x040024A5 RID: 9381
		public RoomParent roomParent;

		// Token: 0x040024A6 RID: 9382
		public Color textEmissive01 = new Color(1f, 1f, 1f, 0f);

		// Token: 0x040024A7 RID: 9383
		public Color textEmissive02 = new Color(0.876f, 0.876f, 0.876f, 0f);

		// Token: 0x040024A8 RID: 9384
		public float textAlpha = 0.6f;

		// Token: 0x040024A9 RID: 9385
		[TextArea(8, 16)]
		public string roomCode;
	}

	// Token: 0x020002F0 RID: 752
	[Serializable]
	public class EndingSolvedFlagEvent
	{
		// Token: 0x040024AA RID: 9386
		public string addFlag = string.Empty;

		// Token: 0x040024AB RID: 9387
		public float addFlagDelay;

		// Token: 0x040024AC RID: 9388
		[NonSerialized]
		public bool eventPending;
	}

	// Token: 0x020002F1 RID: 753
	[Serializable]
	public class EndingSolvedInteractEvent
	{
		// Token: 0x040024AD RID: 9389
		public Interact interact;

		// Token: 0x040024AE RID: 9390
		public float interactDelay;

		// Token: 0x040024AF RID: 9391
		[NonSerialized]
		public bool eventPending;
	}

	// Token: 0x020002F2 RID: 754
	[Serializable]
	public class InteractCodeOverlay
	{
		// Token: 0x06001D12 RID: 7442 RVA: 0x000E9A23 File Offset: 0x000E7C23
		public string GetText()
		{
			return this.codeText;
		}

		// Token: 0x040024B0 RID: 9392
		public List<Interact> triggerList;

		// Token: 0x040024B1 RID: 9393
		[TextArea(8, 16)]
		public string codeText;
	}

	// Token: 0x020002F3 RID: 755
	[Serializable]
	public class EndingHint
	{
		// Token: 0x06001D14 RID: 7444 RVA: 0x000E9A33 File Offset: 0x000E7C33
		public string GetText()
		{
			return this.hintCode;
		}

		// Token: 0x040024B2 RID: 9394
		public RoomCameraZone cameraZone;

		// Token: 0x040024B3 RID: 9395
		[TextArea(8, 16)]
		public string hintCode;
	}
}
