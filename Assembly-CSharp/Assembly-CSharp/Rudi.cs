using System;
using System.Collections.Generic;
using FIMSpace.FSpine;
using Pathfinding;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class Rudi : NPC
{
	// Token: 0x060000F3 RID: 243 RVA: 0x000064A8 File Offset: 0x000046A8
	public override void Init()
	{
		base.Init();
		this.m_hGameObject = base.gameObject;
		this.m_vAdaptiveCollisionOffset = this.m_hCharacterController.center;
		this.m_hVisualTransform = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(this.m_hGameObject, "pfRudi_Visual", true).transform;
		this.m_hRoomParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(this.m_hTransform);
		this.m_vPathBoundsWorldCenter = ((this.fountainObject != null) ? this.fountainObject.transform.position : this.m_hRoomParent.GetPlayBounds().center);
		this.m_vTargetPos = this.m_vPathBoundsWorldCenter;
		this.m_vInitialPos = this.m_hTransform.position;
		this.m_qInitialRot = this.m_hTransform.rotation;
		if (this.pathAIObject != null)
		{
			this.m_hPathAI = this.pathAIObject.GetComponent<AIPath>();
			this.m_hPathAI.rotationSpeed = this.config.maxRotationSpeed;
			this.m_hPathAITransform = this.pathAIObject.transform;
			this.m_hPathAITransform.SetPositionAndRotation(this.m_vInitialPos, this.m_qInitialRot);
		}
		this.m_hSpineAnimator = base.GetComponentInChildren<FSpineAnimator>(true);
		this.m_vSpinePivotOffset = this.m_hSpineAnimator.MainPivotOffset;
		this.m_nAdditiveSniffLayerIndex = this.m_hAnimator.GetLayerIndex("Additive");
		this.m_hAnimator.Play("StandIdle", 0, 0f);
		this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
		if (this.interactEnabled && this.interactScenes.Count > 0)
		{
			this.m_hRudiInteract = this.m_hGameObject.GetComponent<Interact>();
			if (this.m_hRudiInteract != null)
			{
				this.m_hRudiInteract.SetIncludeInSaveGame(false);
				for (int i = 0; i < this.m_hRudiInteract.hDialogs.Count; i++)
				{
					Interact.DIALOG dialog = this.m_hRudiInteract.hDialogs[i];
					if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Cutscene)
					{
						this.m_hCutsceneDialog = dialog.hCutscene;
						this.m_hCutsceneDialog.hAsset = this.interactScenes[0];
						break;
					}
				}
				CutsceneHandler instance = CutsceneHandler.Instance;
				for (int j = 0; j < this.interactScenes.Count; j++)
				{
					if (this.interactScenes[j] != null)
					{
						instance.RegisterCutsceneAsset(this.interactScenes[j]);
					}
				}
				if (this.m_hCutsceneDialog != null)
				{
					Interact hRudiInteract = this.m_hRudiInteract;
					hRudiInteract.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(hRudiInteract.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
					Interact hRudiInteract2 = this.m_hRudiInteract;
					hRudiInteract2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(hRudiInteract2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
				else
				{
					this.m_hRudiInteract.enabled = false;
				}
			}
		}
		this.m_fTimeUntilNextDecision = global::UnityEngine.Random.Range(0.5f, 1.5f);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00006789 File Offset: 0x00004989
	public override void OnInitComplete()
	{
		this.SetActive(this.alwaysActive || InteractHandler.Instance.HasFlag(this.activeFlag));
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000067AC File Offset: 0x000049AC
	public override void OnReset()
	{
		base.OnReset();
		this.ResetAnimator();
		this.m_hCharacterController.enabled = false;
		this.m_hTransform.SetPositionAndRotation(this.m_vInitialPos, this.m_qInitialRot);
		this.m_hPathAITransform.SetPositionAndRotation(this.m_vInitialPos, this.m_qInitialRot);
		this.m_hCharacterController.enabled = true;
		if (this.m_hSpineAnimator != null)
		{
			this.m_bSpineActive = true;
			this.m_fSpineWeight = 1f;
			this.m_hSpineAnimator.SpineAnimatorAmount = this.m_fSpineWeight;
			this.m_hSpineAnimator.UpdatePivotOffsetState();
		}
		this.m_bDecisionCompleted = false;
		this.m_nCurrentDecision = Rudi.Decision.None;
		this.m_nPreviousDecision = Rudi.Decision.None;
		this.m_fTimeUntilNextDecision = global::UnityEngine.Random.Range(0.5f, 1.5f);
		this.m_fStamina = 1f;
		this.m_fUrgeToPee = 0f;
		this.m_fWaterSupply = 1f;
		this.m_fAnimStateTime = 0f;
		this.m_nAnimState = Rudi.AnimState.Stand;
		this.m_fNoMovementTimer = 0f;
		this.m_nLastTargetQuadrant = -1;
		this.m_vTargetPos = Vector3.zero;
		this.m_fTargetMoveSpeed = 0f;
		this.m_fCurrentMoveSpeed = 0f;
		this.m_fMoveAccTimer = 0f;
		this.m_fMoveAccTotalTime = 0f;
		this.m_bWalkStopSlowDown = false;
		this.m_bWalkToTrottInProgress = false;
		this.m_bForcedWalkStopRequested = false;
		this.m_fForcedWalkStopRemainingDistance = 0f;
		this.m_fPostWalkSlideSpeed = 0f;
		this.m_fPostWalkSlideTotalTime = 0f;
		this.m_fPostWalkSlideRemainingTime = 0f;
		this.m_fPostWalkSlideRemainingDistance = 0f;
		this.m_nVerifyPathIterations = 0;
		this.m_bVerifyPathPending = false;
		this.m_fLatestPathLength = 0f;
		this.m_hLatestPathPoints.Clear();
		this.m_bTurnInProgress = false;
		this.m_fTurnTargetDirAngle = 0f;
		this.m_vTurnBeginDir = Vector3.forward;
		this.m_fTurnTotalTime = 0f;
		this.m_fTurnMoveBeginAngleThreshold = 0f;
		this.m_fTimeSinceTurnBegin = float.MaxValue;
		this.m_fTimeSinceTurnComplete = float.MaxValue;
		this.m_fTurnSpineTimer = float.MaxValue;
		this.m_fTurnSpinePivotTotalTime = float.MaxValue;
		this.m_fTurnSpineWeightTotalTime = float.MaxValue;
		this.m_bPathSearchInProgress = false;
		this.m_vUpdatedPathSearchLastPos = this.m_vInitialPos;
		this.m_fLoreleiStandTimer = 0f;
		this.m_fLoreleiOutsideRoomTimer = float.MaxValue;
		this.m_bUseLooseInterest = false;
		this.m_fLooseInterestDelay = 0f;
		this.m_fTimeSinceSit = float.MaxValue;
		this.m_fTimeSinceSitSniff = float.MaxValue;
		this.m_nLastPeeSpotIndex = -1;
		this.m_bImprovePeeSpotPending = false;
		this.m_bJumpDownFromBenchPending = false;
		this.m_vPOITargetAngles = Vector2.zero;
		this.m_vPOICurrentAngles = Vector2.zero;
		this.m_fLastFrameRotationVelocity = 0f;
		this.m_fLastFrameTranslateVelocity = 0f;
		this.m_vLastFrameDeltaMove = Vector3.zero;
		this.m_fAdditiveSniffGround = 0f;
		this.m_bAdditiveGroundSniff = false;
		this.m_hPathAI.SetPath(null);
		this.SetActive(this.alwaysActive);
		if (this.m_hGameObject.activeInHierarchy)
		{
			this.m_hAnimator.Play("StandIdle", 0, 0f);
			this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
		}
		FuzzyGameState.RudiState.UpdatePosition();
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00006AC6 File Offset: 0x00004CC6
	public override void OnGameOver()
	{
		this.SetActive(this.alwaysActive || InteractHandler.Instance.HasFlag(this.activeFlag));
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00006AEC File Offset: 0x00004CEC
	private void OnInteractBegin(Interact hInteract)
	{
		float fStamina = this.m_fStamina;
		float fUrgeToPee = this.m_fUrgeToPee;
		float fWaterSupply = this.m_fWaterSupply;
		Vector3 vector = this.m_hTransform.position;
		Vector3 vector2 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, FuzzyGameState.LoreleiState.l_vPosition - vector);
		float num;
		if (this.GetDistanceToFountain() < 2.1f)
		{
			vector -= SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.fountainObject.transform.position - this.m_hTransform.position).normalized * (2.1f - this.GetDistanceToFountain());
			vector2 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, FuzzyGameState.LoreleiState.l_vPosition - vector);
			if (vector2.magnitude < 0.6f)
			{
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.MoveToPosition(vector + vector2.normalized * 0.6f);
			}
		}
		else if (this.m_nCurrentDecision == Rudi.Decision.RestOnBench)
		{
			vector -= this.m_hTransform.forward * 0.35f;
			FuzzyGameState.LoreleiState.l_hLoreleiInstance.MoveToPosition(vector + vector2.normalized);
		}
		else if (this.IsWallCloseToRudi(-vector2.normalized, 0.7f, out num))
		{
			float num2 = 0.7f - num;
			if (num2 > 0.01f)
			{
				vector += vector2.normalized * num2;
				float magnitude = (FuzzyGameState.LoreleiState.l_vPosition - vector).magnitude;
				if (magnitude < 0.35f)
				{
					FuzzyGameState.LoreleiState.l_hLoreleiInstance.MoveToPosition(FuzzyGameState.LoreleiState.l_vPosition + vector2.normalized * (0.35f - magnitude));
				}
			}
		}
		vector2 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, FuzzyGameState.LoreleiState.l_vPosition - vector);
		FuzzyGameState.LoreleiState.l_hLoreleiInstance.SetCharacterRotation(Quaternion.LookRotation(-vector2, Vector3.up));
		this.OnReset();
		this.SetActive(true);
		this.m_fStamina = fStamina;
		this.m_fUrgeToPee = fUrgeToPee;
		this.m_fWaterSupply = fWaterSupply;
		this.m_hCharacterController.enabled = false;
		this.m_hTransform.SetPositionAndRotation(vector, Quaternion.LookRotation(vector2, Vector3.up));
		this.m_hCharacterController.enabled = true;
		this.m_hPathAITransform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
		this.m_bSpineActive = true;
		this.m_hSpineAnimator.UpdatePivotOffsetState();
		this.AwaitLorelei();
		this.m_nAnimState = Rudi.AnimState.Sit;
		this.m_hAnimator.Play("SitIdle", 0, 0f);
		this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
		base.SetVisible(false);
		int nLastInteractSceneIndex = this.m_nLastInteractSceneIndex;
		while (nLastInteractSceneIndex == this.m_nLastInteractSceneIndex)
		{
			this.m_nLastInteractSceneIndex = global::UnityEngine.Random.Range(0, this.interactScenes.Count);
		}
		this.m_hCutsceneDialog.hAsset = this.interactScenes[this.m_nLastInteractSceneIndex];
		this.m_hCutsceneDialog.hParentTransform = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetTransform();
		this.m_hCutsceneDialog.vPosition.z = -1f + vector2.magnitude;
		FuzzyGameState.RudiState.UpdatePosition();
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00006E15 File Offset: 0x00005015
	private void OnInteractComplete(Interact hInteract)
	{
		base.SetVisible(true);
		FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetBodyFunctions().OnRudiInteract();
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00006E30 File Offset: 0x00005030
	private void ResetAnimator()
	{
		this.m_hAnimator.SetFloat("MoveSpeed", 0f);
		this.m_hAnimator.SetFloat("Sniff", 0f);
		this.m_hAnimator.SetLayerWeight(this.m_nAdditiveSniffLayerIndex, 0f);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00006E7D File Offset: 0x0000507D
	public void SetActive(bool bValue)
	{
		this.m_hGameObject.SetActive(bValue);
		if (this.pathAIObject != null)
		{
			this.pathAIObject.SetActive(bValue);
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00006EA5 File Offset: 0x000050A5
	public Interact GetInteract()
	{
		return this.m_hRudiInteract;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00006EAD File Offset: 0x000050AD
	public float GetInteractRange()
	{
		return 1f;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00006EB4 File Offset: 0x000050B4
	public RoomParent GetCurrentRoom()
	{
		return this.m_hRoomParent;
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00006EBC File Offset: 0x000050BC
	public Vector3 GetCurrentPos()
	{
		return this.m_hTransform.position;
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00006EC9 File Offset: 0x000050C9
	public float GetLastFrameTranslateVelocity()
	{
		return this.m_fLastFrameTranslateVelocity;
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00006ED4 File Offset: 0x000050D4
	public override void RequestVisualMode(CharacterVisualMode.Mode nRequestedVisualMode)
	{
		if (nRequestedVisualMode == CharacterVisualMode.Mode.DoNotOverride && this.m_hRoomParent != null)
		{
			nRequestedVisualMode = this.m_hRoomParent.rudiVisualMode;
		}
		if (nRequestedVisualMode == CharacterVisualMode.Mode.DoNotOverride)
		{
			nRequestedVisualMode = CharacterVisualMode.Mode.Normal;
		}
		if (this.m_nCurrentVisualMode != nRequestedVisualMode)
		{
			this.m_nCurrentVisualMode = nRequestedVisualMode;
			if (this.m_bIsMeshVisible)
			{
				this.m_hVisualModeScript.ApplyMode(this.m_nCurrentVisualMode);
			}
		}
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00006F30 File Offset: 0x00005130
	private void PlaySound(SGScriptAudio hScriptAudio)
	{
		if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != this.m_hRoomParent)
		{
			return;
		}
		if (hScriptAudio == null || !hScriptAudio.CanPlay())
		{
			return;
		}
		hScriptAudio.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(this.m_hTransform.position), 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00006F88 File Offset: 0x00005188
	private void GotoAnimState(Rudi.AnimState nState, bool bForced = false)
	{
		if (this.m_nAnimState == nState && !bForced)
		{
			return;
		}
		switch (nState)
		{
		case Rudi.AnimState.Stand:
			this.m_bTurnInProgress = false;
			this.m_bAdditiveGroundSniff = false;
			if (this.m_nAnimState == Rudi.AnimState.Rest)
			{
				this.m_hAnimator.CrossFadeInFixedTime("Rest_To_Stand", this.config.stateCrossFade.RestToStand);
			}
			else if (!this.m_bWalkStopSlowDown || this.m_nAnimState == Rudi.AnimState.Sit)
			{
				this.m_hAnimator.CrossFadeInFixedTime("StandIdle", this.config.stateCrossFade.StandIdle);
			}
			break;
		case Rudi.AnimState.Sit:
			this.m_bAdditiveGroundSniff = false;
			this.m_hAnimator.CrossFadeInFixedTime("Stand_To_Sit", this.config.stateCrossFade.StandToSit);
			this.PlaySound(this.config.sitSound);
			break;
		case Rudi.AnimState.Walk:
		{
			if (this.m_nCurrentDecision == Rudi.Decision.FindLorelei)
			{
				this.m_bAdditiveGroundSniff = false;
			}
			else
			{
				this.m_bAdditiveGroundSniff = global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f;
			}
			this.m_bWalkToTrottInProgress = false;
			this.m_fCurrentMoveSpeed = (this.m_fTargetMoveSpeed = this.config.walkSpeed);
			this.m_fMoveAccTotalTime = this.config.walkAccTime;
			this.m_hMoveAccCurve = ((this.m_nAnimState == Rudi.AnimState.Sit) ? this.config.walkFromSitAccCurve : this.config.walkFromStandAccCurve);
			float num;
			if (this.m_nAnimState == Rudi.AnimState.Sit)
			{
				this.m_hAnimator.CrossFadeInFixedTime("Sit_To_Walk", this.config.stateCrossFade.SitToWalk);
			}
			else if (this.IsTurnIsNeeded(out num))
			{
				this.OnTurnBegin(num);
			}
			else
			{
				this.m_hAnimator.CrossFadeInFixedTime("MoveBlend", this.config.stateCrossFade.MoveBlend);
			}
			break;
		}
		case Rudi.AnimState.Trott:
		{
			if (this.m_nCurrentDecision == Rudi.Decision.FindLorelei)
			{
				this.m_bAdditiveGroundSniff = false;
			}
			else
			{
				this.m_bAdditiveGroundSniff = global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f;
			}
			this.m_bWalkToTrottInProgress = false;
			this.m_fCurrentMoveSpeed = (this.m_fTargetMoveSpeed = this.config.trottSpeed);
			this.m_fMoveAccTotalTime = this.config.trottAccTime;
			this.m_hMoveAccCurve = ((this.m_nAnimState == Rudi.AnimState.Sit) ? this.config.trottFromSitAccCurve : this.config.trottFromStandAccCurve);
			float num2;
			if (this.m_nAnimState == Rudi.AnimState.Sit)
			{
				this.m_hAnimator.CrossFadeInFixedTime("Sit_To_Trott", this.config.stateCrossFade.SitToTrott);
			}
			else if (this.IsTurnIsNeeded(out num2))
			{
				this.OnTurnBegin(num2);
			}
			else
			{
				this.m_hAnimator.CrossFadeInFixedTime("MoveBlend", this.config.stateCrossFade.MoveBlend);
			}
			break;
		}
		case Rudi.AnimState.Pee:
		{
			this.m_fUrgeToPee = 0f;
			bool flag = true;
			Transform closestPeeSpot = this.GetClosestPeeSpot(this.m_hTransform.position);
			if (closestPeeSpot != null)
			{
				flag = SGFW.GameUtils.IsPointBehindPlane(closestPeeSpot.position, this.m_hTransform.position, this.m_hTransform.right);
			}
			this.m_bAdditiveGroundSniff = false;
			this.m_hAnimator.CrossFadeInFixedTime(flag ? "PeeLeft" : "PeeRight", this.config.stateCrossFade.Pee);
			this.PlaySound(this.config.peeSound);
			break;
		}
		case Rudi.AnimState.Rest:
			this.m_bAdditiveGroundSniff = false;
			this.m_hAnimator.CrossFadeInFixedTime("Stand_To_Rest", this.config.stateCrossFade.StandToRest);
			this.PlaySound(this.config.restSound);
			break;
		case Rudi.AnimState.StandSniff:
			this.m_bAdditiveGroundSniff = false;
			this.m_hAnimator.CrossFadeInFixedTime("StandSniff", this.config.stateCrossFade.StandSniff);
			this.PlaySound(this.config.sniffStandingSound);
			break;
		case Rudi.AnimState.DrinkFromFountain:
			this.m_vDecidedActionBeginPos = this.m_hTransform.position;
			this.m_bAdditiveGroundSniff = false;
			this.m_hAnimator.CrossFadeInFixedTime("DrinkFromFountain", this.config.stateCrossFade.StandToDrink);
			this.PlaySound(this.config.drinkSound);
			break;
		case Rudi.AnimState.JumpUpOnBench:
			this.m_vDecidedActionBeginPos = this.m_hTransform.position;
			this.m_bAdditiveGroundSniff = false;
			this.m_hAnimator.CrossFadeInFixedTime("JumpUpOnBench", this.config.stateCrossFade.JumpUpOnBench);
			this.m_bSpineActive = false;
			this.PlaySound(this.config.jumpUpOnBench);
			break;
		case Rudi.AnimState.JumpDownFromBench:
			this.m_hAnimator.CrossFadeInFixedTime("JumpDownFromBench", this.config.stateCrossFade.JumpDownFromBench);
			this.PlaySound(this.config.jumpDownFromBench);
			break;
		case Rudi.AnimState.PlayFetch:
			this.m_hAnimator.CrossFadeInFixedTime("PlayFetch", this.config.stateCrossFade.PlayFetch);
			this.PlaySound(this.config.barkTwiceSound);
			break;
		}
		this.m_fMoveAccTimer = 0f;
		this.m_nAnimState = nState;
		this.m_fAnimStateTime = 0f;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000074A0 File Offset: 0x000056A0
	private bool IsTurnIsNeeded(out float fTurnAngle)
	{
		if (this.m_nLastTurnNeededFrameIndex == Time.frameCount)
		{
			fTurnAngle = this.m_fLastTurnNeededAngle;
			return Mathf.Abs(fTurnAngle) > 90f;
		}
		this.m_nLastTurnNeededFrameIndex = Time.frameCount;
		bool flag;
		this.m_hPathAI.GetRemainingPath(this.m_hLatestPathPoints, out flag);
		if (this.m_hLatestPathPoints.Count > 1)
		{
			Vector3 normalized = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.m_hLatestPathPoints[1] - this.m_hLatestPathPoints[0]).normalized;
			float num = Vector3.SignedAngle(this.m_hTransform.forward, normalized, Vector3.up);
			if (Mathf.Abs(num) > 90f)
			{
				this.m_fLastTurnNeededAngle = (fTurnAngle = num);
				return true;
			}
		}
		this.m_fLastTurnNeededAngle = (fTurnAngle = 0f);
		return false;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00007574 File Offset: 0x00005774
	private bool UseTrottToReachTarget(float fThreshold)
	{
		return this.m_fStamina >= this.config.trottMinStamina && (this.m_vTargetPos - this.m_hTransform.position).magnitude > fThreshold;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000075B8 File Offset: 0x000057B8
	private float GetCurrentSlowDownDistance()
	{
		return Mathf.Lerp(this.config.walkSlowDownDistance, this.config.trottSlowDownDistance, (this.m_fTargetMoveSpeed - this.config.walkSpeed) / (this.config.trottSpeed - this.config.walkSpeed));
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0000760C File Offset: 0x0000580C
	private bool GetCurrentPathInitialDirection(out Vector3 vInitialDir)
	{
		bool flag;
		this.m_hPathAI.GetRemainingPath(this.m_hLatestPathPoints, out flag);
		if (this.m_hLatestPathPoints.Count > 1)
		{
			vInitialDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.m_hLatestPathPoints[1] - this.m_hLatestPathPoints[0]).normalized;
			return true;
		}
		vInitialDir = Vector3.forward;
		return false;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00007680 File Offset: 0x00005880
	private bool GetCurrentPathEndingDirection(out Vector3 vEndingDir)
	{
		bool flag;
		this.m_hPathAI.GetRemainingPath(this.m_hLatestPathPoints, out flag);
		int count = this.m_hLatestPathPoints.Count;
		if (count > 1)
		{
			vEndingDir = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.m_hLatestPathPoints[count - 1] - this.m_hLatestPathPoints[count - 2]).normalized;
			return true;
		}
		vEndingDir = Vector3.forward;
		return false;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x000076F8 File Offset: 0x000058F8
	private void OnTurnBegin(float fTurnAngle)
	{
		this.m_bTurnInProgress = true;
		float num = (Mathf.Abs(fTurnAngle) - 90f) / 90f;
		this.m_fTimeSinceTurnBegin = 0f;
		this.m_fTimeSinceTurnComplete = 0f;
		this.m_fTurnTotalTime = this.config.turnDuration.GetValue(num);
		this.m_fTurnMoveBeginAngleThreshold = this.config.turnMoveAngleThreshold.GetValue(num);
		this.m_fTurnTargetDirAngle = fTurnAngle;
		this.m_vTurnBeginDir = this.m_hTransform.forward;
		this.m_fTurnSpineTimer = 0f;
		this.m_fTurnSpinePivotTotalTime = this.config.turnSpinePivotDuration.GetValue(num);
		this.m_fTurnSpineWeightTotalTime = this.config.turnSpineWeightDuration.GetValue(num);
		this.m_hAnimator.SetFloat("TurnAngle", fTurnAngle);
		this.m_hAnimator.CrossFadeInFixedTime((fTurnAngle > 0f) ? "TurnRight" : "TurnLeft", this.config.stateCrossFade.MoveTurn);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x000077F4 File Offset: 0x000059F4
	private bool IsInStandIdle()
	{
		return this.m_hAnimator.GetCurrentAnimatorStateInfo(0).IsName("StandIdle");
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000781C File Offset: 0x00005A1C
	private bool IsInSitIdle()
	{
		return this.m_hAnimator.GetCurrentAnimatorStateInfo(0).IsName("SitIdle");
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00007844 File Offset: 0x00005A44
	private bool IsInMoveAnim()
	{
		AnimatorStateInfo currentAnimatorStateInfo = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
		return currentAnimatorStateInfo.IsName("Walk") || currentAnimatorStateInfo.IsName("Trott");
	}

	// Token: 0x0600010C RID: 268 RVA: 0x0000787C File Offset: 0x00005A7C
	private bool IsWallCloseToRudi(Vector3 vDir, float fMaxDistance, out float fDistance)
	{
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		RaycastHit raycastHit;
		if (Physics.Raycast(this.m_hTransform.position + Vector3.up * 0.5f, vDir, out raycastHit, fMaxDistance, gameplaySettings.wallLayers))
		{
			fDistance = raycastHit.distance;
			return true;
		}
		fDistance = float.MaxValue;
		return false;
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000078D8 File Offset: 0x00005AD8
	private bool IsLoreleiInPath(Vector3 vPathDir, float fMaxDistance)
	{
		if (this.GetDistanceToLorelei(null) > fMaxDistance + this.m_vLastFrameDeltaMove.magnitude)
		{
			return false;
		}
		Vector3 vector = this.m_hTransform.position + Vector3.up * 0.5f;
		int num = Physics.RaycastNonAlloc(new Ray(vector, vPathDir), this.m_hRayHitCache, fMaxDistance, 1 << LayerMask.NameToLayer("Lorelei"));
		if (num == 0)
		{
			num = Physics.RaycastNonAlloc(new Ray(vector, Quaternion.Euler(0f, 10f, 0f) * vPathDir), this.m_hRayHitCache, fMaxDistance, 1 << LayerMask.NameToLayer("Lorelei"));
		}
		if (num == 0)
		{
			num = Physics.RaycastNonAlloc(new Ray(vector, Quaternion.Euler(0f, -10f, 0f) * vPathDir), this.m_hRayHitCache, fMaxDistance, 1 << LayerMask.NameToLayer("Lorelei"));
		}
		return num > 0;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000079CC File Offset: 0x00005BCC
	private bool IsForcedWalkStopPending(out bool bAwaitLorelei)
	{
		bAwaitLorelei = false;
		if (this.m_bForcedWalkStopRequested)
		{
			return false;
		}
		float distanceToLorelei = this.GetDistanceToLorelei(null);
		if (this.m_nCurrentDecision != Rudi.Decision.FindLorelei)
		{
			Rudi.AnimState nAnimState = this.m_nAnimState;
			if (nAnimState - Rudi.AnimState.Walk <= 1 && this.m_vLastFrameDeltaMove.magnitude > 0f && FuzzyGameState.LoreleiState.l_vPosition.y < 0.01f && ((distanceToLorelei < 3f && this.IsLoreleiApproaching()) || this.IsLoreleiInPath(this.m_vLastFrameDeltaMove.normalized, 1.2f)))
			{
				bAwaitLorelei = true;
				return true;
			}
		}
		else
		{
			if (this.IsLoreleiOutsidePathBounds())
			{
				return true;
			}
			if (!this.m_bUseLooseInterest && distanceToLorelei < 1.2f)
			{
				return true;
			}
			if (!this.m_bUseLooseInterest && distanceToLorelei < 3f && this.IsLoreleiApproaching())
			{
				return true;
			}
		}
		return this.IsFindLoreleiPending();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00007A9C File Offset: 0x00005C9C
	private bool IsWithinPathBounds(Vector3 vWorldPos)
	{
		Vector3 vector = vWorldPos - this.m_vPathBoundsWorldCenter;
		return vector.x >= this.pathRelativeBounds.x && vector.x <= this.pathRelativeBounds.y && vector.z >= this.pathRelativeBounds.z && vector.z <= this.pathRelativeBounds.w;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00007B0C File Offset: 0x00005D0C
	private Vector3 ClampPositionWithinPathBounds(Vector3 vWorldPos)
	{
		Vector3 vector = vWorldPos - this.m_vPathBoundsWorldCenter;
		vector.x = Mathf.Clamp(vector.x, this.pathRelativeBounds.x, this.pathRelativeBounds.y);
		vector.y = 0f;
		vector.z = Mathf.Clamp(vector.z, this.pathRelativeBounds.z, this.pathRelativeBounds.w);
		return this.m_vPathBoundsWorldCenter + vector;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00007B90 File Offset: 0x00005D90
	private int GetQuadrantFromPosition(Vector3 vWorldPos)
	{
		int num = -1;
		if (this.IsWithinPathBounds(vWorldPos))
		{
			Vector3 vector = vWorldPos - this.m_vPathBoundsWorldCenter;
			int num2 = (int)((vector.x - this.pathRelativeBounds.x) / this.pathQuadrantSize.x);
			num = (int)((vector.z - this.pathRelativeBounds.z) / this.pathQuadrantSize.y) * this.pathQuadrantCols + num2;
		}
		return num;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00007C00 File Offset: 0x00005E00
	private Vector3 GetRandomTargetPoint()
	{
		Vector3 position = this.m_hTransform.position;
		bool flag = false;
		int quadrantFromPosition = this.GetQuadrantFromPosition(this.m_hTransform.position);
		int quadrantFromPosition2 = this.GetQuadrantFromPosition(FuzzyGameState.LoreleiState.l_vPosition);
		int num = 0;
		while (!flag && num < 100)
		{
			int num2 = global::UnityEngine.Random.Range(0, this.pathQuadrantCols * this.pathQuadrantRows);
			if (num2 != quadrantFromPosition && num2 != quadrantFromPosition2 && num2 != this.m_nLastTargetQuadrant)
			{
				int num3 = num2 % this.pathQuadrantCols;
				int num4 = num2 / this.pathQuadrantCols;
				position.x = this.pathRelativeBounds.x + (float)num3 * this.pathQuadrantSize.x + global::UnityEngine.Random.Range(0f, this.pathQuadrantSize.x);
				position.z = this.pathRelativeBounds.z + (float)num4 * this.pathQuadrantSize.y + global::UnityEngine.Random.Range(0f, this.pathQuadrantSize.y);
				if (position.magnitude > 3f)
				{
					position.x += this.m_vPathBoundsWorldCenter.x;
					position.z += this.m_vPathBoundsWorldCenter.z;
					if ((position - this.m_hTransform.position).magnitude > 5f)
					{
						flag = true;
						this.m_nLastTargetQuadrant = num2;
					}
				}
				num++;
			}
		}
		return position;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00007D74 File Offset: 0x00005F74
	private Vector3 GetLoreleiTargetPoint()
	{
		Vector3 vector = FuzzyGameState.LoreleiState.l_vPosition;
		vector -= (FuzzyGameState.LoreleiState.l_vPosition - this.GetCurrentPos()).normalized * 0.8f;
		vector.y = this.m_hTransform.position.y;
		return this.ClampPositionWithinPathBounds(vector);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00007DD0 File Offset: 0x00005FD0
	private float GetDistanceToLorelei(Vector3? vWorldOffset = null)
	{
		if (vWorldOffset != null)
		{
			return (FuzzyGameState.LoreleiState.l_vPosition - (this.m_hTransform.position + vWorldOffset.Value)).magnitude;
		}
		return (FuzzyGameState.LoreleiState.l_vPosition - this.m_hTransform.position).magnitude;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00007E30 File Offset: 0x00006030
	private float GetDistanceToFountain()
	{
		float num = -1f;
		if (this.fountainObject != null)
		{
			Vector3 vector = this.fountainObject.transform.position - this.m_hTransform.position;
			vector.y = 0f;
			num = vector.magnitude;
		}
		return num;
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00007E88 File Offset: 0x00006088
	private float GetLoreleiDistanceToTarget()
	{
		return (FuzzyGameState.LoreleiState.l_vPosition - this.m_vTargetPos).magnitude;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00007EAD File Offset: 0x000060AD
	private bool IsLoreleiInSight(float fAngleThreshold = 70f)
	{
		return Mathf.Abs(Vector3.SignedAngle(this.m_hTransform.forward, FuzzyGameState.LoreleiState.l_vPosition - this.m_hTransform.position, Vector3.up)) < fAngleThreshold;
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00007EE1 File Offset: 0x000060E1
	private bool IsLoreleiFacing(float fAngleThreshold = 70f)
	{
		return Mathf.Abs(Vector3.SignedAngle(FuzzyGameState.LoreleiState.l_vForward, this.m_hTransform.position - FuzzyGameState.LoreleiState.l_vPosition, Vector3.up)) < fAngleThreshold;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00007F0F File Offset: 0x0000610F
	private bool IsLoreleiBehind(float fThreshold = 0f)
	{
		return SGFW.GameUtils.IsPointBehindPlane(FuzzyGameState.LoreleiState.l_vPosition, this.m_hTransform.position - this.m_hTransform.forward * fThreshold, this.m_hTransform.forward);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00007F48 File Offset: 0x00006148
	private bool IsLoreleiOutsidePathBounds()
	{
		if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != this.m_hRoomParent)
		{
			return true;
		}
		Vector3 vector = FuzzyGameState.LoreleiState.l_vPosition - this.m_vPathBoundsWorldCenter;
		return vector.x < this.pathRelativeBounds.x || vector.x > this.pathRelativeBounds.y || (vector.z < this.pathRelativeBounds.z || vector.z > this.pathRelativeBounds.w);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00007FCC File Offset: 0x000061CC
	private bool IsLoreleiApproaching()
	{
		if (FuzzyGameState.LoreleiState.l_bIsMoving)
		{
			float distanceToLorelei = this.GetDistanceToLorelei(null);
			float num = (this.IsLoreleiBehind(-0.5f) ? 1.2f : 3f);
			if (distanceToLorelei < num)
			{
				Vector3 vector = FuzzyGameState.LoreleiState.l_vPosition + FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLastFrameMoveDelta();
				Vector3 vector2 = this.m_hTransform.position + this.m_vLastFrameDeltaMove;
				return (vector - vector2).magnitude < distanceToLorelei;
			}
		}
		return false;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00008050 File Offset: 0x00006250
	private bool IsFindLoreleiPending()
	{
		if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom == this.m_hRoomParent && Mathf.Abs(FuzzyGameState.LoreleiState.l_vPosition.y - this.m_hTransform.position.y) < 0.01f)
		{
			Rudi.Decision nCurrentDecision = this.m_nCurrentDecision;
			if (nCurrentDecision - Rudi.Decision.FindLorelei > 1)
			{
				return this.m_fLoreleiOutsideRoomTimer > 1800f && !this.IsLoreleiOutsidePathBounds();
			}
		}
		return false;
	}

	// Token: 0x0600011D RID: 285 RVA: 0x000080C0 File Offset: 0x000062C0
	private void FindLorelei()
	{
		this.m_bDecisionCompleted = false;
		this.m_nPreviousDecision = this.m_nCurrentDecision;
		this.m_nCurrentDecision = Rudi.Decision.FindLorelei;
		this.m_hPathAI.destination = (this.m_vTargetPos = this.GetLoreleiTargetPoint());
		this.m_hPathAI.SearchPath();
		this.m_bPathSearchInProgress = true;
		this.m_fLoreleiStandTimer = 0f;
		this.m_fLoreleiOutsideRoomTimer = 0f;
		this.m_bUseLooseInterest = false;
		this.m_fLooseInterestDelay = global::UnityEngine.Random.Range(8f, 10f);
		if (global::UnityEngine.Random.value < (float)this.config.chanceOfBarkWhenFindingLorelei / 100f)
		{
			if (global::UnityEngine.Random.value < 0.75f)
			{
				this.PlaySound(this.config.barkOnceSound);
				return;
			}
			this.PlaySound(this.config.barkTwiceSound);
		}
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00008190 File Offset: 0x00006390
	private void AwaitLorelei()
	{
		this.m_bDecisionCompleted = false;
		this.m_nPreviousDecision = this.m_nCurrentDecision;
		this.m_nCurrentDecision = Rudi.Decision.AwaitLorelei;
		this.m_fLoreleiOutsideRoomTimer = 0f;
		this.m_bUseLooseInterest = true;
		this.m_fLooseInterestDelay = global::UnityEngine.Random.Range(3f, 5f);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x000081E0 File Offset: 0x000063E0
	private bool IsFountainInSight(float fAngleThreshold = 70f)
	{
		return this.fountainObject != null && Mathf.Abs(Vector3.SignedAngle(this.m_hTransform.forward, this.fountainObject.transform.position - this.m_hTransform.position, Vector3.up)) < fAngleThreshold;
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000823C File Offset: 0x0000643C
	private void FindFountain()
	{
		this.m_nPreviousDecision = this.m_nCurrentDecision;
		this.m_nCurrentDecision = Rudi.Decision.FindFountain;
		float num = Vector3.SignedAngle(this.fountainObject.transform.forward, this.m_hTransform.position - this.fountainObject.transform.position, Vector3.up);
		if (num < 0f)
		{
			num += 360f;
		}
		num = (float)((int)((num + 45f) / 90f)) * 90f;
		Vector3 vector = Quaternion.Euler(0f, num, 0f) * this.fountainObject.transform.forward;
		this.m_vTargetPos = this.fountainObject.transform.position + vector * 2f;
		this.m_vTargetPos.y = this.m_hTransform.position.y;
		this.m_vDecidedActionAttachPos = this.m_vTargetPos;
		this.m_qDecidedActionAttachRot = Quaternion.LookRotation(-vector, Vector3.up);
		this.m_hPathAI.destination = this.m_vTargetPos;
		this.m_hPathAI.SearchPath();
		this.m_bPathSearchInProgress = true;
		this.m_bAdditiveGroundSniff = false;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00008370 File Offset: 0x00006570
	private void FindBench(int nSpecifiedIndex = -1)
	{
		this.m_nPreviousDecision = this.m_nCurrentDecision;
		this.m_nCurrentDecision = Rudi.Decision.FindBench;
		int num = Mathf.Clamp(nSpecifiedIndex, -1, this.gardenBenchObjects.Count - 1);
		float num2 = 0f;
		if (num == -1)
		{
			for (int i = 0; i < this.gardenBenchObjects.Count; i++)
			{
				if (this.gardenBenchObjects[i] != null)
				{
					float magnitude = (this.m_hTransform.position - this.gardenBenchObjects[i].transform.position).magnitude;
					if (magnitude > num2)
					{
						num = i;
						num2 = magnitude;
					}
				}
			}
		}
		if (num != -1)
		{
			Transform transform = this.gardenBenchObjects[num].transform;
			Vector3 forward = transform.forward;
			this.m_vTargetPos = transform.position + forward * 0.8f;
			this.m_vTargetPos.y = this.m_hTransform.position.y;
			this.m_vDecidedActionAttachPos = transform.position + forward * 0.8f;
			this.m_vDecidedActionAttachPos.y = this.m_vTargetPos.y;
			this.m_qDecidedActionAttachRot = Quaternion.LookRotation(-forward, Vector3.up);
			this.m_hPathAI.destination = this.m_vTargetPos;
			this.m_hPathAI.SearchPath();
			this.m_bPathSearchInProgress = true;
		}
		this.m_bAdditiveGroundSniff = false;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x000084E4 File Offset: 0x000066E4
	private Transform GetClosestPeeSpot(Vector3 vWorldPos)
	{
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < this.peeableObjects.Count; i++)
		{
			if (this.peeableObjects[i] != null)
			{
				float magnitude = (vWorldPos - this.peeableObjects[i].transform.position).magnitude;
				if (magnitude < num2)
				{
					num = i;
					num2 = magnitude;
				}
			}
		}
		if (num == -1)
		{
			return null;
		}
		return this.peeableObjects[num].transform;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00008568 File Offset: 0x00006768
	private void FindSpotToPee()
	{
		this.m_nPreviousDecision = this.m_nCurrentDecision;
		this.m_nCurrentDecision = Rudi.Decision.FindPeeSpot;
		int num = ((this.peeableObjects.Count > 1) ? (-1) : 0);
		while (num == -1)
		{
			num = global::UnityEngine.Random.Range(0, this.peeableObjects.Count);
			if (num == this.m_nLastPeeSpotIndex)
			{
				num = -1;
			}
			else
			{
				if (!(this.peeableObjects[num] != null))
				{
					num = -1;
					break;
				}
				if ((this.peeableObjects[num].transform.position - this.m_hTransform.position).magnitude < 5f)
				{
					num = -1;
				}
			}
		}
		if (num != -1)
		{
			Transform transform = this.peeableObjects[num].transform;
			Vector3 vector = Vector3.Cross(SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, transform.position - this.m_hTransform.position), Vector3.up).normalized;
			vector = ((global::UnityEngine.Random.value < 0.5f) ? vector : (-vector));
			this.m_vTargetPos = transform.position + vector * 0.5f;
			this.m_vTargetPos.y = this.m_hTransform.position.y;
			this.m_hPathAI.destination = this.m_vTargetPos;
			this.m_hPathAI.SearchPath();
			this.m_bPathSearchInProgress = true;
			this.m_bImprovePeeSpotPending = true;
			this.m_nLastPeeSpotIndex = num;
		}
		this.m_bAdditiveGroundSniff = false;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000086E4 File Offset: 0x000068E4
	private void MakeDecision()
	{
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		this.m_bDecisionCompleted = false;
		this.m_nPreviousDecision = this.m_nCurrentDecision;
		bool flag = this.IsInStandIdle() || this.IsInSitIdle();
		switch (this.m_nPreviousDecision)
		{
		case Rudi.Decision.None:
		case Rudi.Decision.Relax:
		case Rudi.Decision.FindLorelei:
		case Rudi.Decision.Drink:
		case Rudi.Decision.RestOnBench:
			if (flag && this.m_fUrgeToPee > 1f && this.peeableObjects.Count > 0)
			{
				this.FindSpotToPee();
			}
			else if (flag && this.m_fWaterSupply < 0f && this.GetDistanceToFountain() > 5f)
			{
				this.FindFountain();
			}
			else if (flag && this.m_fStamina < 0f && this.gardenBenchObjects.Count > 0)
			{
				this.FindBench(-1);
			}
			else
			{
				this.m_nCurrentDecision = Rudi.Decision.Move;
				this.m_bVerifyPathPending = true;
				this.m_hPathAI.destination = (this.m_vTargetPos = this.GetRandomTargetPoint());
				this.m_hPathAI.SearchPath();
			}
			break;
		case Rudi.Decision.Move:
			if (flag && this.m_fUrgeToPee > 1f && this.peeableObjects.Count > 0)
			{
				this.FindSpotToPee();
			}
			else if (flag && this.m_fWaterSupply < 0f && this.GetDistanceToFountain() > 5f)
			{
				this.FindFountain();
			}
			else if (this.m_fStamina < 0f)
			{
				if (global::UnityEngine.Random.value < (float)this.config.chanceOfRestOnGround / 100f && this.GetCurrentPos().z > this.m_vPathBoundsWorldCenter.z)
				{
					this.m_nCurrentDecision = Rudi.Decision.Relax;
					this.m_fTimeUntilNextDecision = this.config.restDecisionDelay.GetRandom();
					this.GotoAnimState(Rudi.AnimState.Rest, false);
				}
				else if (flag && this.gardenBenchObjects.Count > 0)
				{
					this.FindBench(-1);
				}
				else
				{
					this.m_nCurrentDecision = Rudi.Decision.Relax;
					this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
					if (global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f)
					{
						this.GotoAnimState(Rudi.AnimState.StandSniff, false);
					}
					else
					{
						this.GotoAnimState(Rudi.AnimState.Stand, false);
					}
				}
			}
			else
			{
				this.m_nCurrentDecision = Rudi.Decision.Relax;
				float num;
				if (this.m_fTimeSinceSit > this.config.minTimeBetweenSitting && this.GetDistanceToFountain() < 7f && !this.IsWallCloseToRudi(this.m_hTransform.forward, 2f, out num) && (this.IsFountainInSight(70f) || global::UnityEngine.Random.value < (float)this.config.chanceOfSitting / 100f))
				{
					this.m_fTimeUntilNextDecision = this.config.sitDecisionDelay.GetRandom();
					this.GotoAnimState(Rudi.AnimState.Sit, false);
				}
				else
				{
					this.m_nCurrentDecision = Rudi.Decision.Relax;
					this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
					if (global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f)
					{
						this.GotoAnimState(Rudi.AnimState.StandSniff, false);
					}
					else
					{
						this.GotoAnimState(Rudi.AnimState.Stand, false);
					}
				}
			}
			break;
		case Rudi.Decision.FindPeeSpot:
			if ((this.m_vTargetPos - this.m_hTransform.position).magnitude < 0.4f)
			{
				this.m_nCurrentDecision = Rudi.Decision.Pee;
				this.GotoAnimState(Rudi.AnimState.Pee, false);
			}
			else
			{
				this.m_nCurrentDecision = Rudi.Decision.Relax;
				this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
				if (global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f)
				{
					this.GotoAnimState(Rudi.AnimState.StandSniff, false);
				}
				else
				{
					this.GotoAnimState(Rudi.AnimState.Stand, false);
				}
			}
			break;
		case Rudi.Decision.Pee:
			this.m_nCurrentDecision = Rudi.Decision.Relax;
			this.m_fTimeUntilNextDecision = this.config.peeDecisionDelay.GetRandom();
			this.GotoAnimState(Rudi.AnimState.Stand, false);
			break;
		case Rudi.Decision.AwaitLorelei:
			this.m_nCurrentDecision = Rudi.Decision.Move;
			this.m_bVerifyPathPending = true;
			this.m_hPathAI.destination = (this.m_vTargetPos = this.GetRandomTargetPoint());
			this.m_hPathAI.SearchPath();
			break;
		case Rudi.Decision.FindFountain:
			if ((this.m_vTargetPos - this.m_hTransform.position).magnitude < 0.4f && Quaternion.Angle(this.m_hTransform.rotation, this.m_qDecidedActionAttachRot) < 60f)
			{
				this.m_fWaterSupply = 1f;
				this.m_nCurrentDecision = Rudi.Decision.Drink;
				this.GotoAnimState(Rudi.AnimState.DrinkFromFountain, false);
			}
			else
			{
				this.m_nCurrentDecision = Rudi.Decision.Relax;
				this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
				if (global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f)
				{
					this.GotoAnimState(Rudi.AnimState.StandSniff, false);
				}
				else
				{
					this.GotoAnimState(Rudi.AnimState.Stand, false);
				}
			}
			break;
		case Rudi.Decision.FindBench:
			if ((this.m_vTargetPos - this.m_hTransform.position).magnitude < 0.4f && Quaternion.Angle(this.m_hTransform.rotation, this.m_qDecidedActionAttachRot) < 75f)
			{
				this.m_bJumpDownFromBenchPending = true;
				this.m_nCurrentDecision = Rudi.Decision.RestOnBench;
				this.m_fTimeUntilNextDecision = this.config.restOnBenchDecisionDelay.GetRandom();
				this.GotoAnimState(Rudi.AnimState.JumpUpOnBench, false);
			}
			else
			{
				this.m_nCurrentDecision = Rudi.Decision.Relax;
				this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
				if (global::UnityEngine.Random.value < (float)this.config.chanceOfSniffGround / 100f)
				{
					this.GotoAnimState(Rudi.AnimState.StandSniff, false);
				}
				else
				{
					this.GotoAnimState(Rudi.AnimState.Stand, false);
				}
			}
			break;
		}
		if (this.fastDecisionMode)
		{
			Rudi.AnimState nAnimState = this.m_nAnimState;
			if (nAnimState == Rudi.AnimState.Sit || nAnimState == Rudi.AnimState.Rest)
			{
				this.m_fTimeUntilNextDecision = global::UnityEngine.Random.Range(2f, 3f);
				return;
			}
			if (nAnimState == Rudi.AnimState.JumpUpOnBench)
			{
				this.m_fTimeUntilNextDecision = global::UnityEngine.Random.Range(4f, 5f);
				return;
			}
			this.m_fTimeUntilNextDecision = global::UnityEngine.Random.Range(0.5f, 1f);
		}
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00008CC8 File Offset: 0x00006EC8
	public void OnLoreleiEnterRoom(Vector3 vLoreleiWorldPos)
	{
		Vector3 position = this.m_hTransform.position;
		Vector3 vector = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vLoreleiWorldPos - position);
		if (vector.magnitude < 1f)
		{
			Rudi.AnimState nAnimState = this.m_nAnimState;
			if (nAnimState <= Rudi.AnimState.Trott || nAnimState - Rudi.AnimState.Rest <= 1)
			{
				float fStamina = this.m_fStamina;
				float fUrgeToPee = this.m_fUrgeToPee;
				float fWaterSupply = this.m_fWaterSupply;
				this.OnReset();
				this.SetActive(InteractHandler.Instance.HasFlag(this.activeFlag));
				this.m_fStamina = fStamina;
				this.m_fUrgeToPee = fUrgeToPee;
				this.m_fWaterSupply = fWaterSupply;
				if (this.m_hGameObject.activeSelf)
				{
					this.m_hCharacterController.enabled = false;
					this.m_hTransform.SetPositionAndRotation(position - vector * (1f - vector.magnitude), Quaternion.LookRotation(vector, Vector3.up));
					this.m_hCharacterController.enabled = true;
					this.m_hPathAITransform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
					this.m_bSpineActive = true;
					this.m_hSpineAnimator.UpdatePivotOffsetState();
					this.AwaitLorelei();
					this.m_nAnimState = Rudi.AnimState.Sit;
					this.m_hAnimator.Play("SitIdle", 0, 0f);
					this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
					FuzzyGameState.RudiState.UpdatePosition();
				}
			}
		}
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00008E24 File Offset: 0x00007024
	public override void OnInteractFlagsChanged(HashSet<string> hFlagsAdded, HashSet<string> hFlagsRemoved)
	{
		if (!this.alwaysActive)
		{
			if (hFlagsAdded.Contains(this.activeFlag) && !this.m_hGameObject.activeSelf)
			{
				this.SetActive(true);
				this.ResetAnimator();
				if (this.m_hSpineAnimator != null)
				{
					this.m_bSpineActive = true;
					this.m_fSpineWeight = 1f;
					this.m_hSpineAnimator.SpineAnimatorAmount = this.m_fSpineWeight;
				}
				this.m_bDecisionCompleted = false;
				this.m_nCurrentDecision = Rudi.Decision.None;
				this.m_nPreviousDecision = Rudi.Decision.None;
				this.m_fTimeUntilNextDecision = global::UnityEngine.Random.Range(0.5f, 1.5f);
				this.m_fStamina = 1f;
				this.m_fUrgeToPee = 0f;
				this.m_fWaterSupply = 1f;
				this.m_fAnimStateTime = 0f;
				this.m_nAnimState = Rudi.AnimState.Stand;
				this.m_fNoMovementTimer = 0f;
				this.m_nLastTargetQuadrant = -1;
				this.m_vTargetPos = Vector3.zero;
				this.m_fTargetMoveSpeed = 0f;
				this.m_fCurrentMoveSpeed = 0f;
				this.m_fMoveAccTimer = 0f;
				this.m_fMoveAccTotalTime = 0f;
				this.m_bWalkStopSlowDown = false;
				this.m_bWalkToTrottInProgress = false;
				this.m_bForcedWalkStopRequested = false;
				this.m_fForcedWalkStopRemainingDistance = 0f;
				this.m_fPostWalkSlideSpeed = 0f;
				this.m_fPostWalkSlideTotalTime = 0f;
				this.m_fPostWalkSlideRemainingTime = 0f;
				this.m_fPostWalkSlideRemainingDistance = 0f;
				this.m_nVerifyPathIterations = 0;
				this.m_bVerifyPathPending = false;
				this.m_fLatestPathLength = 0f;
				this.m_hLatestPathPoints.Clear();
				this.m_bTurnInProgress = false;
				this.m_fTurnTargetDirAngle = 0f;
				this.m_vTurnBeginDir = Vector3.forward;
				this.m_fTurnTotalTime = 0f;
				this.m_fTurnMoveBeginAngleThreshold = 0f;
				this.m_fTimeSinceTurnBegin = float.MaxValue;
				this.m_fTimeSinceTurnComplete = float.MaxValue;
				this.m_fTurnSpineTimer = float.MaxValue;
				this.m_fTurnSpinePivotTotalTime = float.MaxValue;
				this.m_fTurnSpineWeightTotalTime = float.MaxValue;
				this.m_bPathSearchInProgress = false;
				this.m_vUpdatedPathSearchLastPos = this.GetCurrentPos();
				this.m_fLoreleiStandTimer = 0f;
				this.m_fLoreleiOutsideRoomTimer = float.MaxValue;
				this.m_bUseLooseInterest = false;
				this.m_fLooseInterestDelay = 0f;
				this.m_fTimeSinceSit = float.MaxValue;
				this.m_fTimeSinceSitSniff = float.MaxValue;
				this.m_nLastPeeSpotIndex = -1;
				this.m_bImprovePeeSpotPending = false;
				this.m_bJumpDownFromBenchPending = false;
				this.m_vPOITargetAngles = Vector2.zero;
				this.m_vPOICurrentAngles = Vector2.zero;
				this.m_fLastFrameRotationVelocity = 0f;
				this.m_fLastFrameTranslateVelocity = 0f;
				this.m_vLastFrameDeltaMove = Vector3.zero;
				this.m_fAdditiveSniffGround = 0f;
				this.m_bAdditiveGroundSniff = false;
				this.m_hPathAI.SetPath(null);
				this.m_hAnimator.Play("StandIdle", 0, 0f);
				this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
				return;
			}
			if (hFlagsRemoved.Contains(this.activeFlag) && this.m_hGameObject.activeSelf)
			{
				this.SetActive(false);
			}
		}
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00009120 File Offset: 0x00007320
	private void OnAppliedMove(float fDistance)
	{
		this.m_fStamina -= fDistance / (float)this.config.moveDistanceUntilNoStamina;
		float num = fDistance / (float)this.config.moveDistanceUntilThirsty;
		this.m_fWaterSupply -= num;
		this.m_fUrgeToPee += num * this.config.thirstVersusUrgeToPee;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00009180 File Offset: 0x00007380
	public override void OnUpdate(float fDeltaTime)
	{
		if (!this.m_hGameObject.activeInHierarchy)
		{
			return;
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		bool flag = FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom == this.m_hRoomParent;
		if (flag && (!this.m_bIsMeshVisible || this.m_nCurrentVisualMode == CharacterVisualMode.Mode.Hide))
		{
			if (this.m_hRudiInteract != null)
			{
				this.m_hRudiInteract.enabled = false;
			}
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Lorelei"), LayerMask.NameToLayer("Rudi"), true);
			return;
		}
		if (!flag)
		{
			this.m_fLoreleiStandTimer = 0f;
			this.m_fLoreleiOutsideRoomTimer += fDeltaTime;
		}
		else if (!FuzzyGameState.LoreleiState.l_bIsMoving)
		{
			this.m_fLoreleiStandTimer += fDeltaTime;
		}
		else
		{
			this.m_fLoreleiStandTimer = 0f;
		}
		this.m_fTimeSinceSit += fDeltaTime;
		this.m_fTimeSinceSitSniff += fDeltaTime;
		Vector3 forward = this.m_hTransform.forward;
		Vector3 position = this.m_hTransform.position;
		Rudi.AnimState animState = this.m_nAnimState;
		if (animState != Rudi.AnimState.Sit)
		{
			if (animState != Rudi.AnimState.Rest && animState != Rudi.AnimState.JumpUpOnBench)
			{
				this.m_fStamina -= fDeltaTime * (1f / (float)this.config.timeUntilNoStamina);
			}
		}
		else
		{
			this.m_fTimeSinceSit = 0f;
			if (this.IsInSitIdle() && this.m_fTimeUntilNextDecision < 1f && this.m_fTimeSinceSitSniff > 5f && global::UnityEngine.Random.value < (float)this.config.chanceOfSniffAir / 100f)
			{
				this.m_fTimeSinceSitSniff = 0f;
				this.m_hAnimator.CrossFadeInFixedTime("SitSniff", this.config.stateCrossFade.SitSniff);
				this.PlaySound(this.config.sniffSittingSound);
			}
		}
		animState = this.m_nAnimState;
		if (animState != Rudi.AnimState.Pee && animState != Rudi.AnimState.DrinkFromFountain)
		{
			float num = fDeltaTime * (1f / (float)this.config.timeUntilThirsty);
			this.m_fWaterSupply -= num;
			this.m_fUrgeToPee += num * this.config.thirstVersusUrgeToPee;
		}
		switch (this.m_nCurrentDecision)
		{
		case Rudi.Decision.None:
		case Rudi.Decision.Relax:
			this.m_fTimeUntilNextDecision -= fDeltaTime;
			animState = this.m_nAnimState;
			if (animState == Rudi.AnimState.Sit || animState == Rudi.AnimState.Rest)
			{
				this.m_fStamina += fDeltaTime * (1f / (float)this.config.restTimeUntilFullStamina);
				this.m_fStamina = Mathf.Clamp01(this.m_fStamina);
			}
			if (this.m_fTimeUntilNextDecision < 0f || this.IsFindLoreleiPending())
			{
				animState = this.m_nAnimState;
				if (animState != Rudi.AnimState.Rest)
				{
					if (animState != Rudi.AnimState.StandSniff)
					{
						this.m_bDecisionCompleted = this.IsInStandIdle() || (this.m_nAnimState == Rudi.AnimState.Sit && this.IsInSitIdle());
					}
					else
					{
						this.m_bDecisionCompleted = this.IsInStandIdle();
						if (this.m_bDecisionCompleted)
						{
							this.GotoAnimState(Rudi.AnimState.Stand, false);
						}
					}
				}
				else
				{
					this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
					this.GotoAnimState(Rudi.AnimState.Stand, false);
				}
			}
			break;
		case Rudi.Decision.Move:
			if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
			{
				this.m_bDecisionCompleted = true;
			}
			else if (this.m_hPathAI.hasPath && this.m_hPathAI.reachedDestination)
			{
				animState = this.m_nAnimState;
				if (animState <= Rudi.AnimState.Sit)
				{
					this.m_bDecisionCompleted = true;
					this.m_hPathAI.SetPath(null);
					this.m_fLastFrameRotationVelocity = 0f;
					this.m_fLastFrameTranslateVelocity = 0f;
					this.m_vLastFrameDeltaMove = Vector3.zero;
				}
			}
			break;
		case Rudi.Decision.FindPeeSpot:
			if (this.m_bPathSearchInProgress)
			{
				if (this.m_hPathAI.hasPath)
				{
					if (this.m_bImprovePeeSpotPending)
					{
						this.m_bImprovePeeSpotPending = false;
						Vector3 vector;
						if (this.GetCurrentPathEndingDirection(out vector))
						{
							Transform closestPeeSpot = this.GetClosestPeeSpot(this.m_vTargetPos);
							Vector3 vector2 = Vector3.Cross(vector, Vector3.up).normalized;
							vector2 = ((global::UnityEngine.Random.value < 0.5f) ? vector2 : (-vector2));
							this.m_vTargetPos = closestPeeSpot.position + vector * 0.5f + vector2 * 0.5f;
							this.m_vTargetPos.y = this.m_hTransform.position.y;
							this.m_hPathAI.destination = this.m_vTargetPos;
							this.m_hPathAI.SearchPath();
							this.m_bPathSearchInProgress = true;
						}
					}
					else
					{
						this.m_bPathSearchInProgress = false;
						this.m_fLatestPathLength = this.m_hPathAI.remainingDistance;
						float num2;
						if (this.IsTurnIsNeeded(out num2))
						{
							this.GotoAnimState(Rudi.AnimState.Trott, false);
						}
						else
						{
							this.GotoAnimState(Rudi.AnimState.Walk, false);
						}
					}
				}
			}
			else if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
			{
				this.m_bDecisionCompleted = true;
			}
			break;
		case Rudi.Decision.Pee:
			if (this.IsInStandIdle())
			{
				this.m_bDecisionCompleted = true;
			}
			break;
		case Rudi.Decision.FindLorelei:
			if (this.m_bPathSearchInProgress)
			{
				if (!this.m_hPathAI.hasPath)
				{
					this.m_bPathSearchInProgress = false;
					this.GotoAnimState(Rudi.AnimState.Stand, false);
				}
				else if (this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
				{
					this.m_bPathSearchInProgress = false;
					this.m_fLatestPathLength = this.m_hPathAI.remainingDistance;
					if (this.m_bWalkStopSlowDown)
					{
						this.m_bWalkStopSlowDown = false;
						float num3;
						if (this.UseTrottToReachTarget(6f) || this.IsTurnIsNeeded(out num3))
						{
							this.GotoAnimState(Rudi.AnimState.Trott, true);
						}
						else
						{
							this.GotoAnimState(Rudi.AnimState.Walk, true);
						}
					}
					else
					{
						animState = this.m_nAnimState;
						if (animState != Rudi.AnimState.Walk)
						{
							if (animState != Rudi.AnimState.Trott)
							{
								float num4 = (this.m_bUseLooseInterest ? 6f : 3f);
								float num5;
								if (this.UseTrottToReachTarget(num4) || this.IsTurnIsNeeded(out num5))
								{
									this.GotoAnimState(Rudi.AnimState.Trott, false);
								}
								else
								{
									this.GotoAnimState(Rudi.AnimState.Walk, false);
								}
							}
						}
						else if ((this.m_vTargetPos - this.m_hTransform.position).magnitude > 6f)
						{
							this.m_nAnimState = Rudi.AnimState.Trott;
							this.m_bWalkToTrottInProgress = true;
						}
					}
					this.m_bAdditiveGroundSniff = false;
					this.m_bForcedWalkStopRequested = false;
					this.m_fForcedWalkStopRemainingDistance = 0f;
				}
			}
			else if (!flag || this.m_fLooseInterestDelay <= 0f)
			{
				this.m_bUseLooseInterest = false;
				if (!this.m_hPathAI.hasPath)
				{
					animState = this.m_nAnimState;
					if (animState - Rudi.AnimState.Walk <= 1)
					{
						this.GotoAnimState(Rudi.AnimState.Stand, false);
					}
					this.m_bDecisionCompleted = true;
				}
			}
			else
			{
				float distanceToLorelei = this.GetDistanceToLorelei(null);
				if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
				{
					animState = this.m_nAnimState;
					if (animState > Rudi.AnimState.Sit)
					{
						if (animState - Rudi.AnimState.Walk <= 1)
						{
							this.m_bUseLooseInterest = true;
							this.GotoAnimState(Rudi.AnimState.Stand, false);
						}
					}
					else if (this.IsLoreleiOutsidePathBounds())
					{
						this.m_fLooseInterestDelay = 0f;
					}
					else if (!FuzzyGameState.LoreleiState.l_bIsMoving)
					{
						if (this.m_fLoreleiStandTimer > 1.5f)
						{
							this.AwaitLorelei();
						}
					}
					else if ((this.IsInSitIdle() || this.IsInStandIdle()) && distanceToLorelei > 2f)
					{
						if (this.m_bUseLooseInterest && (this.IsLoreleiBehind(0.5f) || FuzzyGameState.LoreleiState.l_vPosition.y > 0.01f || this.IsLoreleiOutsidePathBounds()))
						{
							this.m_fLooseInterestDelay = 0f;
						}
						else
						{
							this.m_hPathAI.destination = (this.m_vTargetPos = this.GetLoreleiTargetPoint());
							this.m_hPathAI.SearchPath();
							this.m_bPathSearchInProgress = true;
						}
					}
				}
				else
				{
					animState = this.m_nAnimState;
					if (animState - Rudi.AnimState.Walk <= 1)
					{
						if (this.m_bUseLooseInterest)
						{
							this.m_fLooseInterestDelay -= fDeltaTime;
						}
						if (!this.m_bForcedWalkStopRequested && this.m_fMoveAccTimer > this.m_fMoveAccTotalTime && this.m_fPostWalkSlideRemainingTime <= 0f && this.GetLoreleiDistanceToTarget() > 0.2f)
						{
							if (this.m_bUseLooseInterest && (this.IsLoreleiBehind(0.5f) || FuzzyGameState.LoreleiState.l_vPosition.y > 0.01f || this.IsLoreleiOutsidePathBounds()))
							{
								this.m_fLooseInterestDelay = 0f;
							}
							else
							{
								this.m_hPathAI.destination = (this.m_vTargetPos = this.GetLoreleiTargetPoint());
								this.m_hPathAI.SearchPath();
								this.m_bPathSearchInProgress = true;
							}
						}
					}
				}
			}
			break;
		case Rudi.Decision.AwaitLorelei:
		{
			float distanceToLorelei2 = this.GetDistanceToLorelei(null);
			if (!this.IsInSitIdle() && this.m_nAnimState != Rudi.AnimState.Sit && this.m_fTimeSinceSit > this.config.minTimeBetweenSitting)
			{
				if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
				{
					this.GotoAnimState(Rudi.AnimState.Sit, false);
				}
			}
			else if (this.m_bUseLooseInterest)
			{
				if (distanceToLorelei2 < 1f && this.IsLoreleiFacing(45f))
				{
					this.m_fLooseInterestDelay -= fDeltaTime * 0.5f;
				}
				else
				{
					this.m_fLooseInterestDelay -= fDeltaTime;
				}
				if (this.m_fLooseInterestDelay < 0f && (this.IsInSitIdle() || this.IsInStandIdle()))
				{
					this.m_bUseLooseInterest = false;
					this.m_bDecisionCompleted = true;
				}
			}
			break;
		}
		case Rudi.Decision.FindFountain:
			if (this.m_bPathSearchInProgress)
			{
				if (this.m_hPathAI.hasPath)
				{
					this.m_bPathSearchInProgress = false;
					this.m_fLatestPathLength = this.m_hPathAI.remainingDistance;
					float num6;
					if (this.IsTurnIsNeeded(out num6))
					{
						this.GotoAnimState(Rudi.AnimState.Trott, false);
					}
					else
					{
						this.GotoAnimState(Rudi.AnimState.Walk, false);
					}
				}
			}
			else if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
			{
				this.m_bDecisionCompleted = true;
			}
			break;
		case Rudi.Decision.Drink:
		{
			Vector3 vector3 = Vector3.Lerp(this.m_vDecidedActionBeginPos, this.m_vDecidedActionAttachPos, Mathf.Max(this.m_fAnimStateTime - 0.2f, 0f) * 4f);
			Quaternion quaternion = Quaternion.Slerp(this.m_hTransform.rotation, this.m_qDecidedActionAttachRot, fDeltaTime * 6f);
			this.m_hTransform.SetPositionAndRotation(vector3, quaternion);
			this.m_hPathAITransform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
			if (this.m_fAnimStateTime > 1f && this.IsInStandIdle())
			{
				this.GotoAnimState(Rudi.AnimState.Stand, false);
				this.m_bDecisionCompleted = true;
			}
			break;
		}
		case Rudi.Decision.FindBench:
			if (this.m_bPathSearchInProgress)
			{
				if (this.m_hPathAI.hasPath)
				{
					this.m_bPathSearchInProgress = false;
					this.m_fLatestPathLength = this.m_hPathAI.remainingDistance;
					float num7;
					if (this.IsTurnIsNeeded(out num7))
					{
						this.GotoAnimState(Rudi.AnimState.Trott, false);
					}
					else
					{
						this.GotoAnimState(Rudi.AnimState.Walk, false);
					}
				}
			}
			else if (!this.m_hPathAI.hasPath && !this.m_hPathAI.pathPending)
			{
				this.m_bDecisionCompleted = true;
			}
			break;
		case Rudi.Decision.RestOnBench:
			if (this.m_bJumpDownFromBenchPending && this.m_fAnimStateTime > 0.5f)
			{
				this.m_fStamina += fDeltaTime * (1f / (float)this.config.restTimeUntilFullStamina);
				this.m_fStamina = Mathf.Clamp01(this.m_fStamina);
				Vector3 vector4 = Vector3.Lerp(this.m_vDecidedActionBeginPos, this.m_vDecidedActionAttachPos, Mathf.Max(this.m_fAnimStateTime - 0.5f, 0f) * 4f);
				Quaternion quaternion2 = Quaternion.Slerp(this.m_hTransform.rotation, this.m_qDecidedActionAttachRot, fDeltaTime * 6f);
				this.m_hTransform.SetPositionAndRotation(vector4, quaternion2);
				this.m_hPathAITransform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
			}
			this.m_fTimeUntilNextDecision -= fDeltaTime;
			if (this.m_fTimeUntilNextDecision < 0f || (this.IsFindLoreleiPending() && this.m_bJumpDownFromBenchPending && this.m_fAnimStateTime > 3f))
			{
				if (this.m_bJumpDownFromBenchPending)
				{
					if (!flag || this.GetDistanceToLorelei(null) > 1f)
					{
						this.m_fTimeUntilNextDecision = 0f;
						this.m_bJumpDownFromBenchPending = false;
						this.GotoAnimState(Rudi.AnimState.JumpDownFromBench, false);
					}
				}
				else if (this.m_fAnimStateTime > this.config.stateCrossFade.JumpDownFromBench && this.m_hAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
				{
					this.m_hAnimator.Play("StandIdle", 0, 0f);
					this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
					this.m_nAnimState = Rudi.AnimState.Stand;
					this.m_nPreviousDecision = this.m_nCurrentDecision;
					this.m_nCurrentDecision = Rudi.Decision.Relax;
					this.m_fTimeUntilNextDecision = this.config.standDecisionDelay.GetRandom();
					Quaternion quaternion3 = Quaternion.Euler(0f, 180f, 0f) * this.m_hTransform.rotation;
					this.m_hCharacterController.enabled = false;
					this.m_hTransform.localRotation = quaternion3;
					this.m_hTransform.Translate(-this.m_vSpinePivotOffset * 2f, Space.Self);
					this.m_hCharacterController.enabled = true;
					this.m_hPathAITransform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
					this.m_bSpineActive = true;
					this.m_hSpineAnimator.UpdatePivotOffsetState();
				}
			}
			break;
		}
		if (this.m_bDecisionCompleted)
		{
			if (this.IsFindLoreleiPending())
			{
				this.FindLorelei();
			}
			else
			{
				this.MakeDecision();
			}
		}
		this.m_fAnimStateTime += fDeltaTime;
		animState = this.m_nAnimState;
		if (animState > Rudi.AnimState.Sit)
		{
			if (animState - Rudi.AnimState.Walk <= 1)
			{
				if (this.m_fPostWalkSlideRemainingTime > 0f)
				{
					if (!this.m_bWalkStopSlowDown)
					{
						AnimatorStateInfo currentAnimatorStateInfo = this.m_hAnimator.GetCurrentAnimatorStateInfo(0);
						float num8 = currentAnimatorStateInfo.normalizedTime - (float)((int)currentAnimatorStateInfo.normalizedTime);
						if (this.m_fTargetMoveSpeed < this.config.walkStopMinSpeed || !this.IsInMoveAnim() || this.config.walkAnimStopSpanLeftFoot.IsWithinNormalized(num8, true) || this.config.walkAnimStopSpanRightFoot.IsWithinNormalized(num8, true))
						{
							this.m_bWalkStopSlowDown = true;
							this.m_fPostWalkSlideSpeed = this.m_fCurrentMoveSpeed;
							this.m_hAnimator.CrossFadeInFixedTime("StandIdle", this.config.stateCrossFade.StandIdle);
						}
					}
					Vector3 vector5 = Vector3.zero;
					if (this.m_bWalkStopSlowDown)
					{
						this.m_fPostWalkSlideRemainingTime -= fDeltaTime;
						this.m_fPostWalkSlideRemainingTime = Mathf.Max(this.m_fPostWalkSlideRemainingTime, 0f);
						this.m_fCurrentMoveSpeed = Mathf.Lerp(0f, this.m_fPostWalkSlideSpeed, Mathf.Clamp01(this.m_fPostWalkSlideRemainingTime / Mathf.Max(this.m_fPostWalkSlideTotalTime, Mathf.Epsilon)));
					}
					else
					{
						float num9 = Mathf.Min(this.GetCurrentSlowDownDistance(), Mathf.Max(this.m_fLatestPathLength, 0.05f));
						this.m_fCurrentMoveSpeed = Mathf.Lerp(0f, this.m_fTargetMoveSpeed, Mathf.Clamp01(this.m_fPostWalkSlideRemainingDistance / num9));
						this.m_fCurrentMoveSpeed = Mathf.Max(this.m_fCurrentMoveSpeed, this.config.walkStopMinSpeed);
					}
					Vector3 vector6 = this.m_hTransform.forward * this.m_fCurrentMoveSpeed * fDeltaTime;
					this.m_hCharacterController.Move(vector6);
					this.m_hPathAITransform.SetPositionAndRotation(this.m_hTransform.position, this.m_hTransform.rotation);
					vector5 = this.m_hTransform.position - position;
					float magnitude = vector5.magnitude;
					this.OnAppliedMove(magnitude);
					if (this.m_bForcedWalkStopRequested)
					{
						this.m_fForcedWalkStopRemainingDistance -= magnitude;
					}
					this.m_fLastFrameTranslateVelocity = ((fDeltaTime > 0f) ? (magnitude / fDeltaTime) : 0f);
					if (this.m_fPostWalkSlideRemainingTime <= 0f || this.m_fLastFrameTranslateVelocity < 0.01f)
					{
						this.m_hPathAI.SetPath(null);
						this.m_bForcedWalkStopRequested = false;
						this.m_fForcedWalkStopRemainingDistance = 0f;
						this.m_fLastFrameTranslateVelocity = 0f;
						this.m_vLastFrameDeltaMove = Vector3.zero;
						this.m_fPostWalkSlideRemainingTime = 0f;
						this.m_fPostWalkSlideRemainingDistance = 0f;
					}
					else
					{
						this.m_vLastFrameDeltaMove = vector5;
					}
				}
				else if (this.m_hPathAI.hasPath)
				{
					this.m_bWalkStopSlowDown = false;
					bool flag2;
					if (this.m_fMoveAccTimer > 0f && !this.m_bTurnInProgress && this.IsForcedWalkStopPending(out flag2))
					{
						this.m_bForcedWalkStopRequested = true;
						if (this.m_fMoveAccTimer < this.m_fMoveAccTotalTime)
						{
							this.m_fTargetMoveSpeed = this.m_fCurrentMoveSpeed * this.m_hMoveAccCurve.Evaluate(Mathf.Clamp01(this.m_fMoveAccTimer / Mathf.Max(Mathf.Epsilon, this.m_fMoveAccTotalTime)));
						}
						this.m_fForcedWalkStopRemainingDistance = Mathf.Min(this.GetCurrentSlowDownDistance(), Mathf.Max(this.m_fLatestPathLength, 0.05f));
						if (flag2)
						{
							this.AwaitLorelei();
						}
					}
					float num10 = (this.m_bForcedWalkStopRequested ? this.m_fForcedWalkStopRemainingDistance : this.m_hPathAI.remainingDistance);
					if (this.m_bForcedWalkStopRequested || num10 < this.GetCurrentSlowDownDistance())
					{
						this.m_bWalkToTrottInProgress = false;
						float num11 = Mathf.Min(this.GetCurrentSlowDownDistance(), Mathf.Max(this.m_fLatestPathLength, 0.05f));
						this.m_fCurrentMoveSpeed = Mathf.Lerp(0f, this.m_fTargetMoveSpeed, Mathf.Clamp01(num10 / num11));
					}
					else if (this.m_bWalkToTrottInProgress)
					{
						this.m_fTargetMoveSpeed += fDeltaTime * 2f;
						if (this.m_fTargetMoveSpeed > this.config.trottSpeed)
						{
							this.m_bWalkToTrottInProgress = false;
							this.m_fTargetMoveSpeed = this.config.trottSpeed;
						}
						this.m_fCurrentMoveSpeed = this.m_fTargetMoveSpeed;
					}
					else if (this.m_fCurrentMoveSpeed < this.m_fTargetMoveSpeed)
					{
						this.m_fCurrentMoveSpeed += fDeltaTime * 2f;
						this.m_fCurrentMoveSpeed = Mathf.Min(this.m_fCurrentMoveSpeed, this.m_fTargetMoveSpeed);
					}
					this.m_hPathAI.rotationSpeed = this.config.maxRotationSpeed;
					this.m_hPathAI.maxSpeed = this.m_fCurrentMoveSpeed * this.m_hMoveAccCurve.Evaluate(Mathf.Clamp01(this.m_fMoveAccTimer / Mathf.Max(Mathf.Epsilon, this.m_fMoveAccTotalTime)));
					Vector3 vector7 = Vector3.zero;
					if (this.m_bTurnInProgress)
					{
						this.m_fTimeSinceTurnBegin += fDeltaTime;
						float num12 = Mathf.Clamp01(this.m_fTimeSinceTurnBegin / this.m_fTurnTotalTime);
						float num13 = this.m_fTurnTargetDirAngle * this.config.turnRotationCurve.Evaluate(num12);
						Vector3 vector8 = Quaternion.Euler(0f, num13, 0f) * this.m_vTurnBeginDir;
						this.m_hTransform.rotation = Quaternion.LookRotation(vector8, Vector3.up);
						if (Mathf.Abs(Vector3.SignedAngle(this.m_hTransform.forward, Quaternion.Euler(0f, this.m_fTurnTargetDirAngle, 0f) * this.m_vTurnBeginDir, Vector3.up)) < this.m_fTurnMoveBeginAngleThreshold)
						{
							this.m_fMoveAccTimer += fDeltaTime;
							Vector3 vector9;
							Quaternion quaternion4;
							this.m_hPathAI.MovementUpdate(fDeltaTime, out vector9, out quaternion4);
							this.m_hPathAI.FinalizeMovement(vector9, quaternion4);
							Vector3 vector10 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector9 - position);
							this.m_hCharacterController.Move(vector10);
							vector7 = this.m_hTransform.position - position;
						}
						if (this.m_fTimeSinceTurnBegin >= this.m_fTurnTotalTime)
						{
							this.m_bTurnInProgress = false;
						}
					}
					else
					{
						if (!this.m_bForcedWalkStopRequested)
						{
							this.m_fMoveAccTimer += fDeltaTime;
						}
						this.m_fTimeSinceTurnComplete += fDeltaTime;
						Vector3 vector11;
						Quaternion quaternion5;
						this.m_hPathAI.MovementUpdate(fDeltaTime, out vector11, out quaternion5);
						this.m_hPathAI.FinalizeMovement(vector11, quaternion5);
						Vector3 vector12 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector11 - position);
						this.m_hCharacterController.Move(vector12);
						vector7 = this.m_hTransform.position - position;
						if (vector7.magnitude > 0f)
						{
							float num14 = Vector3.SignedAngle(forward, vector7, Vector3.up);
							float num15 = Mathf.Lerp(this.config.rotationSpeedMinLerp, this.config.rotationSpeedMaxLerp, num14 / 180f);
							Vector3 vector13 = SGVector3Helpers.SlerpWithMaxAngle(Vector3.zero, forward, vector7, fDeltaTime * num15, fDeltaTime * this.config.maxRotationSpeed);
							this.m_hTransform.rotation = Quaternion.LookRotation(vector13, Vector3.up);
						}
					}
					float magnitude2 = vector7.magnitude;
					this.OnAppliedMove(magnitude2);
					if (this.m_bForcedWalkStopRequested)
					{
						this.m_fForcedWalkStopRemainingDistance -= magnitude2;
					}
					float num16 = ((fDeltaTime > 0f) ? ((this.m_hTransform.position - position).magnitude / fDeltaTime) : 0f);
					float num17 = ((fDeltaTime > 0f) ? (Vector3.SignedAngle(forward, this.m_hTransform.forward, Vector3.up) / fDeltaTime) : 0f);
					if (this.m_fMoveAccTimer > 0.5f && num16 < 0.01f && num17 < 0.1f)
					{
						this.m_fNoMovementTimer += fDeltaTime;
						this.m_fLastFrameRotationVelocity = 0f;
						this.m_fLastFrameTranslateVelocity = 0f;
						this.m_vLastFrameDeltaMove = Vector3.zero;
					}
					else
					{
						this.m_fNoMovementTimer = 0f;
						this.m_fLastFrameRotationVelocity = num17;
						this.m_fLastFrameTranslateVelocity = Mathf.Min(num16, this.m_hPathAI.maxSpeed);
						this.m_vLastFrameDeltaMove = vector7;
					}
					if (this.m_hPathAI.reachedDestination || this.m_fNoMovementTimer > 0.1f)
					{
						this.m_hPathAI.SetPath(null);
						this.m_bWalkToTrottInProgress = false;
						this.m_fTimeSinceTurnComplete = float.MaxValue;
						this.m_bForcedWalkStopRequested = false;
						this.m_fForcedWalkStopRemainingDistance = 0f;
						this.m_fLastFrameRotationVelocity = 0f;
						this.m_fLastFrameTranslateVelocity = 0f;
						this.m_vLastFrameDeltaMove = Vector3.zero;
					}
					else if (this.m_fCurrentMoveSpeed <= this.config.walkStopThreshold)
					{
						this.m_bWalkToTrottInProgress = false;
						this.m_fTimeSinceTurnComplete = float.MaxValue;
						this.m_fLastFrameRotationVelocity = 0f;
						this.m_fPostWalkSlideTotalTime = (this.m_fPostWalkSlideRemainingTime = this.config.walkStopDuration);
						this.m_fPostWalkSlideRemainingDistance = (this.m_bForcedWalkStopRequested ? this.m_fForcedWalkStopRemainingDistance : (num10 - magnitude2));
					}
				}
			}
		}
		else if (this.m_hPathAI.hasPath && !this.m_hPathAI.reachedDestination && (this.IsInStandIdle() || (this.m_nAnimState == Rudi.AnimState.Sit && this.IsInSitIdle())))
		{
			if (this.m_bVerifyPathPending)
			{
				bool flag3;
				this.m_hPathAI.GetRemainingPath(this.m_hLatestPathPoints, out flag3);
				if (this.m_hLatestPathPoints.Count > 1)
				{
					this.m_fLatestPathLength = this.m_hPathAI.remainingDistance;
					Vector3 normalized = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.m_hLatestPathPoints[1] - this.m_hLatestPathPoints[0]).normalized;
					if ((Mathf.Abs(Vector3.SignedAngle(this.m_hTransform.forward, normalized, Vector3.up)) < 120f && !this.IsLoreleiInPath(normalized, 1.2f)) || this.m_nVerifyPathIterations > 16)
					{
						this.m_nVerifyPathIterations = 0;
						this.m_bVerifyPathPending = false;
					}
					else
					{
						this.m_hPathAI.SetPath(null);
						this.m_nVerifyPathIterations++;
						this.m_hPathAI.destination = (this.m_vTargetPos = this.GetRandomTargetPoint());
						this.m_hPathAI.SearchPath();
					}
				}
			}
			if (!this.m_bVerifyPathPending)
			{
				float num18;
				bool flag4 = this.IsTurnIsNeeded(out num18);
				if (flag4 && this.m_nAnimState == Rudi.AnimState.Sit)
				{
					this.GotoAnimState(Rudi.AnimState.Stand, false);
				}
				else if (flag4 || this.UseTrottToReachTarget(this.config.trottMinDistance))
				{
					this.GotoAnimState(Rudi.AnimState.Trott, false);
				}
				else
				{
					this.GotoAnimState(Rudi.AnimState.Walk, false);
				}
			}
		}
		this.UpdateCollision(fDeltaTime, flag, (this.m_hTransform.position - position).magnitude > 0.001f);
		this.UpdateSpine(fDeltaTime);
		this.UpdateLookAround(fDeltaTime);
		this.UpdateAnimator(fDeltaTime);
		this.UpdateAudio(fDeltaTime, flag);
		FuzzyGameState.RudiState.UpdatePosition();
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000AA0C File Offset: 0x00008C0C
	private void UpdateCollision(float fDeltaTime, bool bLoreleiInSameRoom, bool bRudiIsMoving)
	{
		this.m_hAdaptiveCollisionBasePlane.SetNormalAndPosition(this.m_hTransform.forward, this.m_hTransform.position);
		if (!bLoreleiInSameRoom)
		{
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Lorelei"), LayerMask.NameToLayer("Rudi"), false);
			if (Mathf.Abs(this.m_vAdaptiveCollisionOffset.z) > 0.001f)
			{
				this.m_vAdaptiveCollisionOffset.z = 0f;
				this.m_hCharacterController.center = this.m_vAdaptiveCollisionOffset;
				return;
			}
		}
		else
		{
			bool flag = this.GetDistanceToLorelei(null) > 0.5f;
			bool flag2;
			switch (this.m_nAnimState)
			{
			case Rudi.AnimState.Stand:
			case Rudi.AnimState.Walk:
			case Rudi.AnimState.Trott:
			case Rudi.AnimState.StandSniff:
				flag2 = this.GetDistanceToLorelei(null) > 0.5f;
				this.m_vAdaptiveCollisionOffset.z = Mathf.Clamp(this.m_hAdaptiveCollisionBasePlane.GetDistanceToPoint(FuzzyGameState.LoreleiState.l_vPosition), -0.4f, 0f);
				break;
			case Rudi.AnimState.Sit:
				flag2 = this.GetDistanceToLorelei(new Vector3?(this.m_hTransform.forward * -0.25f)) > 0.5f;
				this.m_vAdaptiveCollisionOffset.z = -0.25f;
				break;
			case Rudi.AnimState.Pee:
			case Rudi.AnimState.Rest:
			case Rudi.AnimState.DrinkFromFountain:
				flag2 = true;
				this.m_vAdaptiveCollisionOffset.z = Mathf.Clamp(this.m_hAdaptiveCollisionBasePlane.GetDistanceToPoint(FuzzyGameState.LoreleiState.l_vPosition), -0.4f, 0f);
				break;
			default:
				flag2 = this.GetDistanceToLorelei(null) > 0.5f;
				this.m_vAdaptiveCollisionOffset.z = 0f;
				break;
			}
			if ((!bRudiIsMoving || flag) && flag2)
			{
				this.m_hCharacterController.center = this.m_vAdaptiveCollisionOffset;
			}
			if (this.m_hRudiInteract != null)
			{
				this.m_hRudiInteract.enabled = true;
				if (bLoreleiInSameRoom)
				{
					RoomCameraZone roomCameraZone;
					RoomParent.CameraZoneOverride cameraZoneOverride;
					this.m_hRoomParent.GetObserverInfo(false, out roomCameraZone, out cameraZoneOverride);
					this.m_hRudiInteract.enabled = !this.noPetCameraZones.Contains(roomCameraZone);
				}
			}
			bool flag3 = true;
			if (this.m_nCurrentDecision == Rudi.Decision.RestOnBench)
			{
				flag3 = !this.m_bJumpDownFromBenchPending;
			}
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Lorelei"), LayerMask.NameToLayer("Rudi"), !flag3);
		}
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000AC4C File Offset: 0x00008E4C
	private void UpdateLookAround(float fDeltaTime)
	{
		Rudi.AnimState nAnimState = this.m_nAnimState;
		if (nAnimState <= Rudi.AnimState.Trott)
		{
			if (this.m_bAdditiveGroundSniff || this.m_bTurnInProgress)
			{
				this.m_vPOITargetAngles = Vector2.zero;
			}
			else
			{
				Vector3 vector = FuzzyGameState.LoreleiState.l_vEyeHeightPosition - this.m_hHeadTransform.position;
				Vector3 vector2 = SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, vector);
				float num = Vector3.SignedAngle(SGFW.GameUtils.ProjectVectorOnPlane(Vector3.up, this.m_hHeadTransform.up), vector2, Vector3.up);
				float num2 = Vector3.SignedAngle(vector2, vector, Vector3.Cross(vector2, Vector3.up));
				float magnitude = vector.magnitude;
				float num3 = 1f - Mathf.Clamp01((magnitude - this.config.pointOfInterestInnerRadius) / (this.config.pointOfInterestOuterRadius - this.config.pointOfInterestInnerRadius));
				num3 *= this.config.pointOfInterestAngleInfluence.Evaluate(Mathf.Abs(num) / this.config.pointOfInterestAngleSpanY);
				float num4 = Mathf.Clamp(num2, this.config.lookAtMinAngleX, this.config.lookAtMaxAngleX);
				float num5 = Mathf.Clamp(num, -this.config.lookAtMaxAngleSpanY, this.config.lookAtMaxAngleSpanY);
				this.m_vPOITargetAngles.x = num4 * num3;
				this.m_vPOITargetAngles.y = num5 * num3;
			}
		}
		else
		{
			this.m_vPOITargetAngles = Vector2.zero;
		}
		this.m_vPOICurrentAngles.x = Mathf.Lerp(this.m_vPOICurrentAngles.x, this.m_vPOITargetAngles.x, fDeltaTime * this.config.pointOfInterestLerp);
		this.m_vPOICurrentAngles.y = Mathf.Lerp(this.m_vPOICurrentAngles.y, this.m_vPOITargetAngles.y, fDeltaTime * this.config.pointOfInterestLerp);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0000AE10 File Offset: 0x00009010
	private void UpdateAnimator(float fDeltaTime)
	{
		this.m_fCurrentAnimMoveVelocity = Mathf.Lerp(this.m_fCurrentAnimMoveVelocity, this.m_fLastFrameTranslateVelocity, fDeltaTime * this.config.walkSpeedAnimatorLerp);
		this.m_hAnimator.SetFloat("MoveSpeed", this.m_fCurrentAnimMoveVelocity);
		float num = 0f;
		if (this.m_bAdditiveGroundSniff)
		{
			float num2 = (this.m_bForcedWalkStopRequested ? this.m_fForcedWalkStopRemainingDistance : this.m_hPathAI.remainingDistance);
			if (this.m_fTimeSinceTurnComplete > 0.2f)
			{
				num = Mathf.Clamp01(this.m_fLastFrameTranslateVelocity / Mathf.Max(this.config.sniffGroundMaxBlendSpeed, Mathf.Epsilon));
			}
			if (this.m_hPathAI.hasPath && num2 < this.config.sniffGroundBlendOutRemainingDistance)
			{
				num *= this.config.sniffGroundBlendOutCurve.Evaluate(1f - Mathf.Clamp01(num2 / Mathf.Max(this.config.sniffGroundBlendOutRemainingDistance, Mathf.Epsilon)));
			}
		}
		this.m_fAdditiveSniffGround = Mathf.Clamp01(Mathf.Lerp(this.m_fAdditiveSniffGround, num, fDeltaTime * this.config.sniffGroundBlendLerp));
		this.m_hAnimator.SetFloat("Sniff", this.config.sniffGroundBlendInCurve.Evaluate(this.m_fAdditiveSniffGround));
		this.m_hAnimator.SetFloat("LookAngleH", this.m_vPOICurrentAngles.y);
		this.m_hAnimator.SetFloat("LookAngleV", this.m_vPOICurrentAngles.x);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0000AF84 File Offset: 0x00009184
	private void UpdateSpine(float fDeltaTime)
	{
		this.m_fTurnSpineTimer += fDeltaTime;
		float num = this.config.turnSpineWeight.Evaluate(Mathf.Clamp01(this.m_fTurnSpineTimer / this.m_fTurnSpineWeightTotalTime));
		if (this.m_bSpineActive)
		{
			this.m_fSpineWeight += fDeltaTime * 4f;
		}
		else
		{
			this.m_fSpineWeight -= fDeltaTime * 4f;
		}
		this.m_fSpineWeight = Mathf.Clamp01(this.m_fSpineWeight);
		this.m_hSpineAnimator.SpineAnimatorAmount = this.m_fSpineWeight * num;
		this.m_hVisualTransform.localPosition = -Vector3.Lerp(this.m_vSpinePivotOffset, Vector3.zero, this.config.turnSpinePivot.Evaluate(Mathf.Clamp01(this.m_fTurnSpineTimer / this.m_fTurnSpinePivotTotalTime)));
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000B05C File Offset: 0x0000925C
	private void UpdateAudio(float fDeltaTime, bool bLoreleiInSameRoom)
	{
		if (this.m_hAnimEventHandler != null)
		{
			float num = this.m_hAnimEventHandler.stepSoundVolume.Evaluate(Mathf.Clamp01(this.m_fLastFrameTranslateVelocity / this.config.walkSpeed));
			if (!bLoreleiInSameRoom)
			{
				num = 0f;
			}
			this.m_hAnimEventHandler.ProcessQueue(num);
		}
	}

	// Token: 0x0600012E RID: 302 RVA: 0x0000B0B5 File Offset: 0x000092B5
	public override void OnPassiveUpdate(float fDeltaTime)
	{
		bool activeInHierarchy = this.m_hGameObject.activeInHierarchy;
	}

	// Token: 0x040000E5 RID: 229
	[InlineEditableScriptableObject]
	public RudiConfig config;

	// Token: 0x040000E6 RID: 230
	[Header("Scene Specific")]
	public string activeFlag = "RUDI";

	// Token: 0x040000E7 RID: 231
	public GameObject pathAIObject;

	// Token: 0x040000E8 RID: 232
	public GameObject fountainObject;

	// Token: 0x040000E9 RID: 233
	public List<GameObject> peeableObjects = new List<GameObject>();

	// Token: 0x040000EA RID: 234
	public List<GameObject> gardenBenchObjects = new List<GameObject>();

	// Token: 0x040000EB RID: 235
	public List<RoomCameraZone> noPetCameraZones = new List<RoomCameraZone>();

	// Token: 0x040000EC RID: 236
	[HideInInspector]
	public int pathQuadrantCols = 8;

	// Token: 0x040000ED RID: 237
	[HideInInspector]
	public int pathQuadrantRows = 7;

	// Token: 0x040000EE RID: 238
	[HideInInspector]
	public Vector2 pathQuadrantSize = new Vector2(2.5f, 2f);

	// Token: 0x040000EF RID: 239
	[HideInInspector]
	public Vector4 pathRelativeBounds = new Vector4(-10f, 10f, -6f, 8f);

	// Token: 0x040000F0 RID: 240
	[Space(10f)]
	public bool interactEnabled;

	// Token: 0x040000F1 RID: 241
	public List<CutsceneAsset> interactScenes = new List<CutsceneAsset>();

	// Token: 0x040000F2 RID: 242
	[Header("Debug Settings")]
	public bool fastDecisionMode;

	// Token: 0x040000F3 RID: 243
	public bool showDebugInfo;

	// Token: 0x040000F4 RID: 244
	public bool alwaysActive;

	// Token: 0x040000F5 RID: 245
	public bool pointAndClick;

	// Token: 0x040000F6 RID: 246
	[HideInInspector]
	public Rudi.StateMask debugStateMask = (Rudi.StateMask)9;

	// Token: 0x040000F7 RID: 247
	[HideInInspector]
	public bool alwaysSniffGround;

	// Token: 0x040000F8 RID: 248
	private float m_fStamina = 1f;

	// Token: 0x040000F9 RID: 249
	private float m_fUrgeToPee;

	// Token: 0x040000FA RID: 250
	private float m_fWaterSupply = 1f;

	// Token: 0x040000FB RID: 251
	private bool m_bDecisionCompleted;

	// Token: 0x040000FC RID: 252
	private float m_fTimeUntilNextDecision;

	// Token: 0x040000FD RID: 253
	private Rudi.Decision m_nCurrentDecision;

	// Token: 0x040000FE RID: 254
	private Rudi.Decision m_nPreviousDecision;

	// Token: 0x040000FF RID: 255
	private float m_fAnimStateTime;

	// Token: 0x04000100 RID: 256
	private Rudi.AnimState m_nAnimState;

	// Token: 0x04000101 RID: 257
	private float m_fNoMovementTimer;

	// Token: 0x04000102 RID: 258
	private int m_nLastTargetQuadrant = -1;

	// Token: 0x04000103 RID: 259
	private Vector3 m_vTargetPos = Vector3.zero;

	// Token: 0x04000104 RID: 260
	private Vector3 m_vPathBoundsWorldCenter = Vector3.zero;

	// Token: 0x04000105 RID: 261
	private Vector3 m_vInitialPos = Vector3.zero;

	// Token: 0x04000106 RID: 262
	private Quaternion m_qInitialRot = Quaternion.identity;

	// Token: 0x04000107 RID: 263
	private float m_fTargetMoveSpeed;

	// Token: 0x04000108 RID: 264
	private float m_fCurrentMoveSpeed;

	// Token: 0x04000109 RID: 265
	private float m_fMoveAccTimer;

	// Token: 0x0400010A RID: 266
	private float m_fMoveAccTotalTime;

	// Token: 0x0400010B RID: 267
	private AnimationCurve m_hMoveAccCurve;

	// Token: 0x0400010C RID: 268
	private bool m_bWalkStopSlowDown;

	// Token: 0x0400010D RID: 269
	private bool m_bWalkToTrottInProgress;

	// Token: 0x0400010E RID: 270
	private bool m_bForcedWalkStopRequested;

	// Token: 0x0400010F RID: 271
	private float m_fForcedWalkStopRemainingDistance;

	// Token: 0x04000110 RID: 272
	private float m_fPostWalkSlideSpeed;

	// Token: 0x04000111 RID: 273
	private float m_fPostWalkSlideTotalTime;

	// Token: 0x04000112 RID: 274
	private float m_fPostWalkSlideRemainingTime;

	// Token: 0x04000113 RID: 275
	private float m_fPostWalkSlideRemainingDistance;

	// Token: 0x04000114 RID: 276
	private int m_nVerifyPathIterations;

	// Token: 0x04000115 RID: 277
	private bool m_bVerifyPathPending;

	// Token: 0x04000116 RID: 278
	private float m_fLatestPathLength;

	// Token: 0x04000117 RID: 279
	private List<Vector3> m_hLatestPathPoints = new List<Vector3>();

	// Token: 0x04000118 RID: 280
	private bool m_bTurnInProgress;

	// Token: 0x04000119 RID: 281
	private float m_fTurnTargetDirAngle;

	// Token: 0x0400011A RID: 282
	private Vector3 m_vTurnBeginDir = Vector3.forward;

	// Token: 0x0400011B RID: 283
	private float m_fTurnTotalTime;

	// Token: 0x0400011C RID: 284
	private float m_fTimeSinceTurnBegin = float.MaxValue;

	// Token: 0x0400011D RID: 285
	private float m_fTimeSinceTurnComplete = float.MaxValue;

	// Token: 0x0400011E RID: 286
	private float m_fTurnMoveBeginAngleThreshold;

	// Token: 0x0400011F RID: 287
	private bool m_bPathSearchInProgress;

	// Token: 0x04000120 RID: 288
	private Vector3 m_vUpdatedPathSearchLastPos = Vector3.zero;

	// Token: 0x04000121 RID: 289
	private Vector3 m_vDecidedActionBeginPos = Vector3.zero;

	// Token: 0x04000122 RID: 290
	private Vector3 m_vDecidedActionAttachPos = Vector3.zero;

	// Token: 0x04000123 RID: 291
	private Quaternion m_qDecidedActionAttachRot = Quaternion.identity;

	// Token: 0x04000124 RID: 292
	private float m_fLoreleiStandTimer;

	// Token: 0x04000125 RID: 293
	private float m_fLoreleiOutsideRoomTimer = float.MaxValue;

	// Token: 0x04000126 RID: 294
	private bool m_bUseLooseInterest;

	// Token: 0x04000127 RID: 295
	private float m_fLooseInterestDelay;

	// Token: 0x04000128 RID: 296
	private float m_fTimeSinceSit = float.MaxValue;

	// Token: 0x04000129 RID: 297
	private float m_fTimeSinceSitSniff = float.MaxValue;

	// Token: 0x0400012A RID: 298
	private int m_nLastPeeSpotIndex = -1;

	// Token: 0x0400012B RID: 299
	private bool m_bImprovePeeSpotPending;

	// Token: 0x0400012C RID: 300
	private bool m_bJumpDownFromBenchPending;

	// Token: 0x0400012D RID: 301
	private Vector2 m_vPOITargetAngles = Vector2.zero;

	// Token: 0x0400012E RID: 302
	private Vector2 m_vPOICurrentAngles = Vector2.zero;

	// Token: 0x0400012F RID: 303
	private float m_fLastFrameRotationVelocity;

	// Token: 0x04000130 RID: 304
	private float m_fLastFrameTranslateVelocity;

	// Token: 0x04000131 RID: 305
	private Vector3 m_vLastFrameDeltaMove = Vector3.zero;

	// Token: 0x04000132 RID: 306
	private float m_fAdditiveSniffGround;

	// Token: 0x04000133 RID: 307
	private bool m_bAdditiveGroundSniff;

	// Token: 0x04000134 RID: 308
	private int m_nAdditiveSniffLayerIndex = -1;

	// Token: 0x04000135 RID: 309
	private float m_fCurrentAnimMoveVelocity;

	// Token: 0x04000136 RID: 310
	private Interact m_hRudiInteract;

	// Token: 0x04000137 RID: 311
	private int m_nLastInteractSceneIndex = -1;

	// Token: 0x04000138 RID: 312
	private Interact.DIALOGCUTSCENE m_hCutsceneDialog;

	// Token: 0x04000139 RID: 313
	private AIPath m_hPathAI;

	// Token: 0x0400013A RID: 314
	private Transform m_hPathAITransform;

	// Token: 0x0400013B RID: 315
	private float m_fTurnSpineTimer = float.MaxValue;

	// Token: 0x0400013C RID: 316
	private float m_fTurnSpinePivotTotalTime = float.MaxValue;

	// Token: 0x0400013D RID: 317
	private float m_fTurnSpineWeightTotalTime = float.MaxValue;

	// Token: 0x0400013E RID: 318
	private bool m_bSpineActive = true;

	// Token: 0x0400013F RID: 319
	private float m_fSpineWeight = 1f;

	// Token: 0x04000140 RID: 320
	private Vector3 m_vSpinePivotOffset = Vector3.zero;

	// Token: 0x04000141 RID: 321
	private FSpineAnimator m_hSpineAnimator;

	// Token: 0x04000142 RID: 322
	private GameObject m_hGameObject;

	// Token: 0x04000143 RID: 323
	private Transform m_hVisualTransform;

	// Token: 0x04000144 RID: 324
	private RoomParent m_hRoomParent;

	// Token: 0x04000145 RID: 325
	private float m_fLastTurnNeededAngle;

	// Token: 0x04000146 RID: 326
	private int m_nLastTurnNeededFrameIndex = -1;

	// Token: 0x04000147 RID: 327
	private RaycastHit[] m_hRayHitCache = new RaycastHit[8];

	// Token: 0x04000148 RID: 328
	private Vector3 m_vAdaptiveCollisionOffset;

	// Token: 0x04000149 RID: 329
	private Plane m_hAdaptiveCollisionBasePlane;

	// Token: 0x020001DF RID: 479
	public enum StateMask
	{
		// Token: 0x04001F35 RID: 7989
		Walk = 1,
		// Token: 0x04001F36 RID: 7990
		Trott,
		// Token: 0x04001F37 RID: 7991
		Sit = 4,
		// Token: 0x04001F38 RID: 7992
		Stand = 8,
		// Token: 0x04001F39 RID: 7993
		Rest = 16,
		// Token: 0x04001F3A RID: 7994
		Pee = 32
	}

	// Token: 0x020001E0 RID: 480
	private enum Decision
	{
		// Token: 0x04001F3C RID: 7996
		None,
		// Token: 0x04001F3D RID: 7997
		Relax,
		// Token: 0x04001F3E RID: 7998
		Move,
		// Token: 0x04001F3F RID: 7999
		FindPeeSpot,
		// Token: 0x04001F40 RID: 8000
		Pee,
		// Token: 0x04001F41 RID: 8001
		FindLorelei,
		// Token: 0x04001F42 RID: 8002
		AwaitLorelei,
		// Token: 0x04001F43 RID: 8003
		FindFountain,
		// Token: 0x04001F44 RID: 8004
		Drink,
		// Token: 0x04001F45 RID: 8005
		FindBench,
		// Token: 0x04001F46 RID: 8006
		RestOnBench
	}

	// Token: 0x020001E1 RID: 481
	private enum AnimState
	{
		// Token: 0x04001F48 RID: 8008
		Stand,
		// Token: 0x04001F49 RID: 8009
		Sit,
		// Token: 0x04001F4A RID: 8010
		Walk,
		// Token: 0x04001F4B RID: 8011
		Trott,
		// Token: 0x04001F4C RID: 8012
		Pee,
		// Token: 0x04001F4D RID: 8013
		Rest,
		// Token: 0x04001F4E RID: 8014
		StandSniff,
		// Token: 0x04001F4F RID: 8015
		DrinkFromFountain,
		// Token: 0x04001F50 RID: 8016
		JumpUpOnBench,
		// Token: 0x04001F51 RID: 8017
		JumpDownFromBench,
		// Token: 0x04001F52 RID: 8018
		PlayFetch
	}
}
