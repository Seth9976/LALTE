using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200015C RID: 348
public class BrickViewInScenePuzzle : RoomPuzzleLogicShared, IRoomPuzzleLogic
{
	// Token: 0x0600111F RID: 4383 RVA: 0x0008C34C File Offset: 0x0008A54C
	public void Init(RoomParent hRoom)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnRandomizeCompleteCallback = (FuzzyLogic.RandomizeCompleteCallback)Delegate.Combine(levelLogic.OnRandomizeCompleteCallback, new FuzzyLogic.RandomizeCompleteCallback(this.OnRandomizeComplete));
		this.m_vPuzzleForward = base.transform.forward;
		for (int i = 0; i < this.brickInteracts.Count; i++)
		{
			if (this.brickInteracts[i] != null)
			{
				BrickViewInScenePuzzle.Brick brick = new BrickViewInScenePuzzle.Brick();
				brick.hInteract = this.brickInteracts[i];
				if (brick.hInteract != null && i < this.brickSceneObjects.Count)
				{
					brick.hVisualObject = this.brickSceneObjects[i];
					if (brick.hVisualObject != null)
					{
						brick.nBrickIndex = i;
						brick.hTransform = brick.hVisualObject.transform.parent.parent;
						brick.fInitialDepth = brick.hTransform.localPosition.y;
						this.m_hBricksInPlay.Add(brick);
					}
				}
			}
		}
		for (int j = 0; j < this.brickAppearEvents.Count; j++)
		{
			if (this.brickAppearEvents[j].trigger != null)
			{
				Interact trigger = this.brickAppearEvents[j].trigger;
				trigger.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(trigger.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnBrickAppearTrigger));
			}
		}
		if (this.selectorParent != null && this.selectorPrefab != null)
		{
			for (int k = 0; k < 9; k++)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.selectorPrefab);
				gameObject.transform.SetParent(this.selectorParent, false);
				BrickPuzzleSelector component = gameObject.GetComponent<BrickPuzzleSelector>();
				component.gridIndex = k;
				component.Init(this);
				this.m_hBrickSelectors.Add(component);
			}
		}
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x0008C52C File Offset: 0x0008A72C
	private void OnRandomizeComplete()
	{
		for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
		{
			BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
			brick.nInitialGridIndex = this.GetGridIndex(brick.hTransform.localPosition.x, brick.hTransform.localPosition.z);
			brick.nCurrentGridIndex = brick.nInitialGridIndex;
		}
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x0008C594 File Offset: 0x0008A794
	public void OnReset()
	{
		base.SharedRoomPuzzleReset();
		this.m_nCurrentSelection = -1;
		this.m_nDeselectInProgress = 0;
		this.m_nLastLookDirGridIndex = -1;
		for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
		{
			BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
			Vector2 zero = Vector2.zero;
			brick.nCurrentGridIndex = brick.nInitialGridIndex;
			brick.ResetInitialDepth();
			this.GetGridPos(brick.nCurrentGridIndex, ref zero);
			this.ApplyGridPosToTransform(brick.hTransform, zero);
		}
		for (int j = 0; j < this.brickAppearEvents.Count; j++)
		{
			BrickViewInScenePuzzle.BrickAppearEvent brickAppearEvent = this.brickAppearEvents[j];
			brickAppearEvent.eventPending = false;
			brickAppearEvent.eventRemainingDelay = float.MaxValue;
		}
		for (int k = 0; k < this.m_hBrickSelectors.Count; k++)
		{
			this.m_hBrickSelectors[k].OnReset();
		}
		this.GotoState(BrickViewInScenePuzzle.STATE.Inactive);
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0008C678 File Offset: 0x0008A878
	public void OnActivate()
	{
		base.SharedRoomPuzzleActivate();
		Lorelei lorelei = SGFW.GameLogic.LevelLogic.GetLorelei();
		Interact buttonInteractInRange = InteractHandler.Instance.GetButtonInteractInRange(lorelei.GetTransform(), false, null);
		if (buttonInteractInRange != null)
		{
			this.m_nCurrentSelection = this.GetBrickIndex(buttonInteractInRange);
			if (this.m_nCurrentSelection != -1)
			{
				this.SelectBrick(this.m_nCurrentSelection, true);
				this.m_nLastLookDir = this.GetCurrentDirection();
				this.m_nLastLookDirGridIndex = this.GetLookDirGridIndex(this.m_nLastLookDir);
				if (this.moveTargetPreset != null)
				{
					int brickIndex = this.GetBrickIndex(this.m_nLastLookDirGridIndex);
					if (brickIndex != -1)
					{
						this.m_hReactHandler.RequestEvents(this.m_hBricksInPlay[brickIndex].hVisualObject, this.moveTargetPreset, this.moveTargetPreset.GetTotalDuration(), false, false, true, false);
					}
				}
			}
		}
		this.GotoState(BrickViewInScenePuzzle.STATE.Idle);
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0008C75C File Offset: 0x0008A95C
	public void OnDeactivate()
	{
		base.SharedRoomPuzzleDeactivate();
		this.m_nCurrentSelection = -1;
		this.m_nDeselectInProgress = 0;
		this.m_nLastLookDirGridIndex = -1;
		for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
		{
			BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
			Vector2 zero = Vector2.zero;
			brick.ResetInitialDepth();
			this.GetGridPos(brick.nCurrentGridIndex, ref zero);
			this.ApplyGridPosToTransform(brick.hTransform, zero);
		}
		for (int j = 0; j < this.brickAppearEvents.Count; j++)
		{
			BrickViewInScenePuzzle.BrickAppearEvent brickAppearEvent = this.brickAppearEvents[j];
			if (brickAppearEvent.eventPending)
			{
				if (!string.IsNullOrEmpty(brickAppearEvent.addFlag))
				{
					InteractHandler.Instance.External_AddFlag(brickAppearEvent.addFlag, false);
				}
				brickAppearEvent.eventPending = false;
				brickAppearEvent.eventRemainingDelay = float.MaxValue;
			}
		}
		this.GotoState(BrickViewInScenePuzzle.STATE.Inactive);
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x0008C838 File Offset: 0x0008AA38
	private void OnBrickAppearTrigger(Interact hInteract)
	{
		for (int i = 0; i < this.brickAppearEvents.Count; i++)
		{
			if (!(this.brickAppearEvents[i].trigger != hInteract))
			{
				this.brickAppearEvents[i].eventPending = true;
				this.brickAppearEvents[i].eventRemainingDelay = this.brickAppearEvents[i].addFlagDelay;
			}
		}
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x0008C8A8 File Offset: 0x0008AAA8
	public BrickViewInScenePuzzle.STATE GetCurrentState()
	{
		return this.m_nState;
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x0008C8B0 File Offset: 0x0008AAB0
	public int GetSelectedGridIndex()
	{
		if (this.m_nCurrentSelection == -1)
		{
			return -1;
		}
		return this.m_hBricksInPlay[this.m_nCurrentSelection].nCurrentGridIndex;
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x0008C8D3 File Offset: 0x0008AAD3
	public int GetSelectedBrickIndex()
	{
		return this.m_nCurrentSelection;
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0008C8DC File Offset: 0x0008AADC
	private void GotoState(BrickViewInScenePuzzle.STATE nState)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		switch (nState)
		{
		case BrickViewInScenePuzzle.STATE.Idle:
			if (this.m_nState == BrickViewInScenePuzzle.STATE.Inactive)
			{
				for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
				{
					BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
					if (this.idlePreset != null)
					{
						this.m_hReactHandler.RequestEvents(brick.hVisualObject, this.idlePreset, (float)i * this.idleTimeOffset, true, false, false, false);
					}
				}
			}
			this.m_nMoveTargetSelection = -1;
			this.m_vMoveEndPos = Vector2.zero;
			this.m_vMoveBeginPos = Vector2.zero;
			break;
		case BrickViewInScenePuzzle.STATE.Move:
		{
			this.m_nMoveTargetSelection = this.GetBrickIndex(this.m_nLastLookDirGridIndex);
			BrickViewInScenePuzzle.Brick brick2 = this.m_hBricksInPlay[this.m_nCurrentSelection];
			BrickViewInScenePuzzle.Brick brick3 = this.m_hBricksInPlay[this.m_nMoveTargetSelection];
			switch (this.m_nLastLookDir)
			{
			case BrickViewInScenePuzzle.LOOKDIR.UP:
				if (this.currentBrickMoveUp != null)
				{
					this.m_hReactHandler.RequestEvents(brick2.hVisualObject, this.currentBrickMoveUp, 0f, false, false, false, false);
				}
				if (this.targetBrickMoveDown != null)
				{
					this.m_hReactHandler.RequestEvents(brick3.hVisualObject, this.targetBrickMoveDown, 0f, false, false, false, false);
				}
				break;
			case BrickViewInScenePuzzle.LOOKDIR.DOWN:
				if (this.currentBrickMoveDown != null)
				{
					this.m_hReactHandler.RequestEvents(brick2.hVisualObject, this.currentBrickMoveDown, 0f, false, false, false, false);
				}
				if (this.targetBrickMoveUp != null)
				{
					this.m_hReactHandler.RequestEvents(brick3.hVisualObject, this.targetBrickMoveUp, 0f, false, false, false, false);
				}
				break;
			case BrickViewInScenePuzzle.LOOKDIR.LEFT:
				if (this.currentBrickMoveLeft != null)
				{
					this.m_hReactHandler.RequestEvents(brick2.hVisualObject, this.currentBrickMoveLeft, 0f, false, false, false, false);
				}
				if (this.targetBrickMoveRight != null)
				{
					this.m_hReactHandler.RequestEvents(brick3.hVisualObject, this.targetBrickMoveRight, 0f, false, false, false, false);
				}
				break;
			case BrickViewInScenePuzzle.LOOKDIR.RIGHT:
				if (this.currentBrickMoveRight != null)
				{
					this.m_hReactHandler.RequestEvents(brick2.hVisualObject, this.currentBrickMoveRight, 0f, false, false, false, false);
				}
				if (this.targetBrickMoveLeft != null)
				{
					this.m_hReactHandler.RequestEvents(brick3.hVisualObject, this.targetBrickMoveLeft, 0f, false, false, false, false);
				}
				break;
			}
			this.GetGridPos(brick2.nCurrentGridIndex, ref this.m_vMoveBeginPos);
			this.GetGridPos(this.m_nLastLookDirGridIndex, ref this.m_vMoveEndPos);
			this.m_nLastLookDirGridIndex = -1;
			this.moveSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			if (this.moveGameViewTransition != null)
			{
				levelLogic.SetGameViewTransition(this.moveGameViewTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			if (this.moveMiniViewTransition != null)
			{
				levelLogic.SetMiniViewTransition(this.moveMiniViewTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			if (this.laserEyesMoveEffect != null)
			{
				SGGameEffectHandler.Instance.StartEffect(this.laserEyesMoveEffect, SGGameEffectHandler.EffectLayerMask.Default, levelLogic.GetLorelei().GetLaserEyesRayOrigin(), false);
			}
			if (this.currentMoveEffect != null)
			{
				Vector3 position = brick2.hTransform.position;
				Quaternion quaternion = this.GetEffectRelativeRotation(this.m_nLastLookDir, false) * brick2.hTransform.rotation;
				SGGameEffectHandler.Instance.StartEffect(this.currentMoveEffect, SGGameEffectHandler.EffectLayerMask.Default, Matrix4x4.TRS(position, quaternion, brick2.hTransform.lossyScale));
			}
			if (this.targetMoveEffect != null)
			{
				Vector3 position2 = brick3.hTransform.position;
				Quaternion quaternion2 = this.GetEffectRelativeRotation(this.m_nLastLookDir, true) * brick3.hTransform.rotation;
				SGGameEffectHandler.Instance.StartEffect(this.targetMoveEffect, SGGameEffectHandler.EffectLayerMask.Default, Matrix4x4.TRS(position2, quaternion2, brick3.hTransform.lossyScale));
			}
			break;
		}
		case BrickViewInScenePuzzle.STATE.MoveDenied:
		{
			BrickViewInScenePuzzle.Brick brick4 = this.m_hBricksInPlay[this.m_nCurrentSelection];
			this.GetGridPos(brick4.nCurrentGridIndex, ref this.m_vMoveBeginPos);
			this.moveDeniedSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			if (this.moveDeniedGameViewTransition != null)
			{
				levelLogic.SetGameViewTransition(this.moveDeniedGameViewTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			if (this.moveDeniedMiniViewTransition != null)
			{
				levelLogic.SetMiniViewTransition(this.moveDeniedMiniViewTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			break;
		}
		case BrickViewInScenePuzzle.STATE.Solved:
		{
			this.DeselectBrick(this.m_nCurrentSelection);
			this.m_nCurrentSelection = -1;
			for (int j = 0; j < this.m_hBricksInPlay.Count; j++)
			{
				BrickViewInScenePuzzle.Brick brick5 = this.m_hBricksInPlay[j];
				if (this.outroPreset != null)
				{
					this.m_hReactHandler.RequestEvents(brick5.hVisualObject, this.outroPreset, 0f, false, false, false, false);
				}
			}
			FuzzyGameState.LoreleiState.l_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.Puzzle, 8);
			break;
		}
		}
		this.m_nState = nState;
		this.m_fStateTime = 0f;
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0008CE24 File Offset: 0x0008B024
	private void SelectBrick(int nIndex, bool bSnap = false)
	{
		if (nIndex < 0 || nIndex >= this.m_hBricksInPlay.Count)
		{
			return;
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[nIndex];
		if (brick.nBrickIndex != -1)
		{
			brick.hTransform.Translate(0f, this.gridSelectOffset, 0f, Space.Self);
			if (this.selectPreset != null)
			{
				this.m_hReactHandler.RequestEvents(brick.hVisualObject, this.selectPreset, bSnap ? this.selectPreset.GetTotalDuration() : 0f, false, false, bSnap, false);
			}
			if (!bSnap)
			{
				if (this.laserEyesSelectEffect != null)
				{
					SGGameEffectHandler.Instance.StartEffect(this.laserEyesSelectEffect, SGGameEffectHandler.EffectLayerMask.Default, levelLogic.GetLorelei().GetLaserEyesRayOrigin(), true);
				}
				if (this.currentSelectEffect != null)
				{
					Vector3 position = brick.hTransform.position;
					Quaternion quaternion = this.GetEffectRelativeRotation(this.GetCurrentDirection(), true) * brick.hTransform.rotation;
					SGGameEffectHandler.Instance.StartEffect(this.currentSelectEffect, SGGameEffectHandler.EffectLayerMask.Default, Matrix4x4.TRS(position, quaternion, brick.hTransform.lossyScale));
				}
			}
		}
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x0008CF50 File Offset: 0x0008B150
	private void DeselectBrick(int nIndex)
	{
		if (nIndex < 0 || nIndex >= this.m_hBricksInPlay.Count)
		{
			return;
		}
		BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[nIndex];
		if (brick.nBrickIndex != -1)
		{
			this.m_nDeselectInProgress++;
			brick.bRestoreDepthPending = true;
			if (this.deselectPreset != null)
			{
				this.m_hReactHandler.RequestEvents(brick.hVisualObject, this.deselectPreset, 0f, false, false, false, false);
			}
		}
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0008CFCC File Offset: 0x0008B1CC
	public void GetVisualBrickRelativePos(int nGridIndex, ref Vector3 vRelativePos)
	{
		int brickIndex = this.GetBrickIndex(nGridIndex);
		if (brickIndex != -1)
		{
			vRelativePos = this.m_hBricksInPlay[brickIndex].hVisualObject.transform.localPosition;
			vRelativePos += this.m_hBricksInPlay[brickIndex].hVisualObject.transform.parent.localPosition;
		}
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x0008D038 File Offset: 0x0008B238
	private int GetBrickIndex(int nGridIndex)
	{
		int num = -1;
		for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
		{
			BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
			if (nGridIndex == brick.nCurrentGridIndex)
			{
				num = i;
				break;
			}
		}
		return num;
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0008D078 File Offset: 0x0008B278
	private int GetBrickIndex(Interact hInteract)
	{
		int num = -1;
		if (hInteract != null)
		{
			for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
			{
				BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
				if (!(hInteract != brick.hInteract))
				{
					num = i;
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0008D0C8 File Offset: 0x0008B2C8
	private int GetGridIndex(float fX, float fY)
	{
		int num = 1;
		int num2 = 1;
		if (fY > (float)this.gridSpaceBetween * 0.5f)
		{
			num = 0;
		}
		else if (fY < (float)(-(float)this.gridSpaceBetween) * 0.5f)
		{
			num = 2;
		}
		if (fX > (float)this.gridSpaceBetween * 0.5f)
		{
			num2 = 2;
		}
		else if (fX < (float)(-(float)this.gridSpaceBetween) * 0.5f)
		{
			num2 = 0;
		}
		return num * 3 + num2;
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x0008D12C File Offset: 0x0008B32C
	public void GetGridPos(int nGridIndex, ref Vector2 vGridPos)
	{
		vGridPos.x = (float)(-(float)this.gridSpaceBetween + nGridIndex % 3 * this.gridSpaceBetween);
		vGridPos.y = (float)(this.gridSpaceBetween - nGridIndex / 3 * this.gridSpaceBetween);
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x0008D160 File Offset: 0x0008B360
	public void ApplyGridPosToTransform(int nGridIndex, Transform hTransform)
	{
		Vector3 localPosition = hTransform.localPosition;
		localPosition.x = (float)(-(float)this.gridSpaceBetween + nGridIndex % 3 * this.gridSpaceBetween);
		localPosition.z = (float)(this.gridSpaceBetween - nGridIndex / 3 * this.gridSpaceBetween);
		hTransform.localPosition = localPosition;
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x0008D1B0 File Offset: 0x0008B3B0
	public void ApplyGridPosToTransform(Transform hTransform, Vector2 vGridPos)
	{
		Vector3 localPosition = hTransform.localPosition;
		localPosition.x = vGridPos.x;
		localPosition.z = vGridPos.y;
		hTransform.localPosition = localPosition;
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x0008D1E5 File Offset: 0x0008B3E5
	public bool IsBrickMovePossible()
	{
		return this.GetLookDirGridIndex(this.GetCurrentDirection()) != -1;
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x0008D1FC File Offset: 0x0008B3FC
	public BrickViewInScenePuzzle.LOOKDIR GetCurrentDirection()
	{
		float num = Vector3.SignedAngle(this.m_vPuzzleForward, FuzzyGameState.LoreleiState.l_vForward, Vector3.up);
		if ((num < 0f && num >= -45f) || (num >= 0f && num <= 45f))
		{
			return BrickViewInScenePuzzle.LOOKDIR.UP;
		}
		if (num <= -135f || num >= 135f)
		{
			return BrickViewInScenePuzzle.LOOKDIR.DOWN;
		}
		if (num < -45f)
		{
			return BrickViewInScenePuzzle.LOOKDIR.LEFT;
		}
		return BrickViewInScenePuzzle.LOOKDIR.RIGHT;
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x0008D260 File Offset: 0x0008B460
	private int GetLookDirGridIndex(BrickViewInScenePuzzle.LOOKDIR nLookDir)
	{
		int num = -1;
		if (this.m_nCurrentSelection != -1)
		{
			BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[this.m_nCurrentSelection];
			int num2 = brick.nCurrentGridIndex / 3;
			int num3 = brick.nCurrentGridIndex % 3;
			switch (nLookDir)
			{
			case BrickViewInScenePuzzle.LOOKDIR.UP:
				if (num2 > 0)
				{
					num = brick.nCurrentGridIndex - 3;
				}
				break;
			case BrickViewInScenePuzzle.LOOKDIR.DOWN:
				if (num2 < 2)
				{
					num = brick.nCurrentGridIndex + 3;
				}
				break;
			case BrickViewInScenePuzzle.LOOKDIR.LEFT:
				if (num3 > 0)
				{
					num = brick.nCurrentGridIndex - 1;
				}
				break;
			case BrickViewInScenePuzzle.LOOKDIR.RIGHT:
				if (num3 < 2)
				{
					num = brick.nCurrentGridIndex + 1;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x0008D2F0 File Offset: 0x0008B4F0
	private Quaternion GetEffectRelativeRotation(BrickViewInScenePuzzle.LOOKDIR nLookDir, bool bTowardsLorelei)
	{
		Quaternion quaternion = Quaternion.identity;
		switch (nLookDir)
		{
		case BrickViewInScenePuzzle.LOOKDIR.UP:
			quaternion = (bTowardsLorelei ? Quaternion.Euler(0f, 0f, 180f) : quaternion);
			break;
		case BrickViewInScenePuzzle.LOOKDIR.DOWN:
			quaternion = (bTowardsLorelei ? quaternion : Quaternion.Euler(0f, 0f, 180f));
			break;
		case BrickViewInScenePuzzle.LOOKDIR.LEFT:
			quaternion = (bTowardsLorelei ? Quaternion.Euler(0f, 0f, -90f) : Quaternion.Euler(0f, 0f, 90f));
			break;
		case BrickViewInScenePuzzle.LOOKDIR.RIGHT:
			quaternion = (bTowardsLorelei ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.Euler(0f, 0f, -90f));
			break;
		}
		return quaternion;
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x0008D3B8 File Offset: 0x0008B5B8
	private bool CheckSolution()
	{
		for (int i = 0; i < this.m_hBricksInPlay.Count; i++)
		{
			if (this.m_hBricksInPlay[i].nCurrentGridIndex != i)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x0008D3F4 File Offset: 0x0008B5F4
	private void UpdateAppear(float fDeltaTime)
	{
		for (int i = 0; i < this.brickAppearEvents.Count; i++)
		{
			BrickViewInScenePuzzle.BrickAppearEvent brickAppearEvent = this.brickAppearEvents[i];
			if (brickAppearEvent.eventPending)
			{
				brickAppearEvent.eventRemainingDelay -= fDeltaTime;
				if (brickAppearEvent.eventRemainingDelay <= 0f)
				{
					if (!string.IsNullOrEmpty(brickAppearEvent.addFlag))
					{
						InteractHandler.Instance.External_AddFlag(brickAppearEvent.addFlag, false);
					}
					brickAppearEvent.eventPending = false;
					brickAppearEvent.eventRemainingDelay = float.MaxValue;
				}
			}
		}
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0008D478 File Offset: 0x0008B678
	public void OnUpdate(float fDeltaTime)
	{
		if (this.m_nState == BrickViewInScenePuzzle.STATE.Inactive)
		{
			return;
		}
		bool flag = this.m_hReactHandler.UpdateEvents(fDeltaTime);
		this.UpdateAppear(fDeltaTime);
		if (this.m_nDeselectInProgress > 0)
		{
			int i = 0;
			while (i < this.m_hBricksInPlay.Count)
			{
				BrickViewInScenePuzzle.Brick brick = this.m_hBricksInPlay[i];
				if (brick.bRestoreDepthPending)
				{
					if (this.m_hReactHandler.IsEventsFinished(brick.hVisualObject))
					{
						this.m_nDeselectInProgress--;
						brick.ResetInitialDepth();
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
		this.m_fStateTime += fDeltaTime;
		switch (this.m_nState)
		{
		case BrickViewInScenePuzzle.STATE.Idle:
		{
			Interact l_hLastInteractInRange = FuzzyGameState.LoreleiState.l_hLastInteractInRange;
			if (this.m_nCurrentSelection != -1)
			{
				if (l_hLastInteractInRange == null)
				{
					this.DeselectBrick(this.m_nCurrentSelection);
					this.m_nCurrentSelection = -1;
				}
				else if (this.m_hBricksInPlay[this.m_nCurrentSelection].hInteract != l_hLastInteractInRange)
				{
					this.DeselectBrick(this.m_nCurrentSelection);
					this.m_nCurrentSelection = this.GetBrickIndex(l_hLastInteractInRange);
					if (this.m_nCurrentSelection != -1)
					{
						this.SelectBrick(this.m_nCurrentSelection, false);
					}
				}
			}
			else if (l_hLastInteractInRange != null)
			{
				this.m_nCurrentSelection = this.GetBrickIndex(l_hLastInteractInRange);
				if (this.m_nCurrentSelection != -1)
				{
					this.SelectBrick(this.m_nCurrentSelection, false);
				}
			}
			if (this.m_nCurrentSelection != -1)
			{
				BrickViewInScenePuzzle.LOOKDIR currentDirection = this.GetCurrentDirection();
				int lookDirGridIndex = this.GetLookDirGridIndex(currentDirection);
				if (lookDirGridIndex != this.m_nLastLookDirGridIndex)
				{
					if (this.moveUntargetPreset != null)
					{
						int brickIndex = this.GetBrickIndex(this.m_nLastLookDirGridIndex);
						if (brickIndex != -1)
						{
							this.m_hReactHandler.RequestEvents(this.m_hBricksInPlay[brickIndex].hVisualObject, this.moveUntargetPreset, 0f, false, false, false, false);
						}
					}
					if (this.moveTargetPreset != null)
					{
						int brickIndex2 = this.GetBrickIndex(lookDirGridIndex);
						if (brickIndex2 != -1)
						{
							this.m_hReactHandler.RequestEvents(this.m_hBricksInPlay[brickIndex2].hVisualObject, this.moveTargetPreset, 0f, false, false, false, false);
							if (this.targetSelectEffect != null)
							{
								Vector3 position = this.m_hBricksInPlay[brickIndex2].hTransform.position;
								Quaternion quaternion = this.GetEffectRelativeRotation(currentDirection, true) * this.m_hBricksInPlay[brickIndex2].hTransform.rotation;
								SGGameEffectHandler.Instance.StartEffect(this.targetSelectEffect, SGGameEffectHandler.EffectLayerMask.Default, Matrix4x4.TRS(position, quaternion, this.m_hBricksInPlay[brickIndex2].hTransform.lossyScale));
							}
						}
					}
				}
				this.m_nLastLookDir = currentDirection;
				this.m_nLastLookDirGridIndex = lookDirGridIndex;
				if (FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact))
				{
					if (this.m_nLastLookDirGridIndex != -1)
					{
						this.GotoState(BrickViewInScenePuzzle.STATE.Move);
					}
					else
					{
						this.GotoState(BrickViewInScenePuzzle.STATE.MoveDenied);
					}
				}
			}
			else
			{
				if (this.m_nLastLookDirGridIndex != -1)
				{
					if (this.moveUntargetPreset != null)
					{
						int brickIndex3 = this.GetBrickIndex(this.m_nLastLookDirGridIndex);
						if (brickIndex3 != -1)
						{
							this.m_hReactHandler.RequestEvents(this.m_hBricksInPlay[brickIndex3].hVisualObject, this.moveUntargetPreset, 0f, false, false, false, false);
						}
					}
					this.m_nLastLookDirGridIndex = -1;
				}
				this.m_nLastLookDir = this.GetCurrentDirection();
			}
			break;
		}
		case BrickViewInScenePuzzle.STATE.Move:
		{
			float num = this.moveCurve.Evaluate(Mathf.Clamp01(this.m_fStateTime / Mathf.Max(Mathf.Epsilon, this.moveDuration)));
			this.ApplyGridPosToTransform(this.m_hBricksInPlay[this.m_nCurrentSelection].hTransform, Vector2.Lerp(this.m_vMoveBeginPos, this.m_vMoveEndPos, num));
			this.ApplyGridPosToTransform(this.m_hBricksInPlay[this.m_nMoveTargetSelection].hTransform, Vector2.Lerp(this.m_vMoveEndPos, this.m_vMoveBeginPos, num));
			if (this.m_fStateTime > this.moveDuration)
			{
				if (this.moveUntargetPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hBricksInPlay[this.m_nMoveTargetSelection].hVisualObject, this.moveUntargetPreset, 0f, false, false, false, false);
				}
				int nCurrentGridIndex = this.m_hBricksInPlay[this.m_nCurrentSelection].nCurrentGridIndex;
				this.m_hBricksInPlay[this.m_nCurrentSelection].nCurrentGridIndex = this.m_hBricksInPlay[this.m_nMoveTargetSelection].nCurrentGridIndex;
				this.m_hBricksInPlay[this.m_nMoveTargetSelection].nCurrentGridIndex = nCurrentGridIndex;
				if (this.CheckSolution())
				{
					this.GotoState(BrickViewInScenePuzzle.STATE.Solved);
				}
				else
				{
					this.GotoState(BrickViewInScenePuzzle.STATE.Idle);
				}
			}
			break;
		}
		case BrickViewInScenePuzzle.STATE.MoveDenied:
		{
			float num2 = this.moveDeniedOffset * this.moveDeniedCurve.Evaluate(Mathf.Clamp01(this.m_fStateTime / Mathf.Max(Mathf.Epsilon, this.moveDeniedDuration)));
			Vector2 vMoveBeginPos = this.m_vMoveBeginPos;
			switch (this.m_nLastLookDir)
			{
			case BrickViewInScenePuzzle.LOOKDIR.UP:
				vMoveBeginPos.y += num2;
				break;
			case BrickViewInScenePuzzle.LOOKDIR.DOWN:
				vMoveBeginPos.y -= num2;
				break;
			case BrickViewInScenePuzzle.LOOKDIR.LEFT:
				vMoveBeginPos.x -= num2;
				break;
			case BrickViewInScenePuzzle.LOOKDIR.RIGHT:
				vMoveBeginPos.x += num2;
				break;
			}
			if (this.m_fStateTime > this.moveDeniedDuration)
			{
				this.ApplyGridPosToTransform(this.m_hBricksInPlay[this.m_nCurrentSelection].hTransform, this.m_vMoveBeginPos);
				this.GotoState(BrickViewInScenePuzzle.STATE.Idle);
			}
			else
			{
				this.ApplyGridPosToTransform(this.m_hBricksInPlay[this.m_nCurrentSelection].hTransform, vMoveBeginPos);
			}
			break;
		}
		case BrickViewInScenePuzzle.STATE.Solved:
			if (flag)
			{
				if (this.m_fStateTime > this.solvedDelay)
				{
					FuzzyGameState.LoreleiState.l_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.Puzzle, 0);
					SGFW.GameLogic.LevelLogic.RequestInteract(this.solvedInteract, false);
					this.GotoState(BrickViewInScenePuzzle.STATE.Inactive);
				}
			}
			else
			{
				this.m_fStateTime = 0f;
			}
			break;
		}
		for (int j = 0; j < this.m_hBrickSelectors.Count; j++)
		{
			this.m_hBrickSelectors[j].OnUpdate(fDeltaTime);
		}
	}

	// Token: 0x040013DD RID: 5085
	public List<Interact> brickInteracts = new List<Interact>();

	// Token: 0x040013DE RID: 5086
	public List<GameObject> brickSceneObjects = new List<GameObject>();

	// Token: 0x040013DF RID: 5087
	public List<BrickViewInScenePuzzle.BrickAppearEvent> brickAppearEvents = new List<BrickViewInScenePuzzle.BrickAppearEvent>();

	// Token: 0x040013E0 RID: 5088
	[Space(10f)]
	public ReactPreset outroPreset;

	// Token: 0x040013E1 RID: 5089
	[Space(10f)]
	public ReactPreset idlePreset;

	// Token: 0x040013E2 RID: 5090
	public float idleTimeOffset;

	// Token: 0x040013E3 RID: 5091
	[Space(10f)]
	public ReactPreset selectPreset;

	// Token: 0x040013E4 RID: 5092
	public ReactPreset deselectPreset;

	// Token: 0x040013E5 RID: 5093
	[Space(10f)]
	public ReactPreset moveTargetPreset;

	// Token: 0x040013E6 RID: 5094
	public ReactPreset moveUntargetPreset;

	// Token: 0x040013E7 RID: 5095
	[Space(10f)]
	public ReactPreset currentBrickMoveUp;

	// Token: 0x040013E8 RID: 5096
	public ReactPreset currentBrickMoveDown;

	// Token: 0x040013E9 RID: 5097
	public ReactPreset currentBrickMoveLeft;

	// Token: 0x040013EA RID: 5098
	public ReactPreset currentBrickMoveRight;

	// Token: 0x040013EB RID: 5099
	[Space(10f)]
	public ReactPreset targetBrickMoveUp;

	// Token: 0x040013EC RID: 5100
	public ReactPreset targetBrickMoveDown;

	// Token: 0x040013ED RID: 5101
	public ReactPreset targetBrickMoveLeft;

	// Token: 0x040013EE RID: 5102
	public ReactPreset targetBrickMoveRight;

	// Token: 0x040013EF RID: 5103
	[Space(10f)]
	public int gridSpaceBetween = 1;

	// Token: 0x040013F0 RID: 5104
	public float gridSelectOffset = 0.01f;

	// Token: 0x040013F1 RID: 5105
	[Space(10f)]
	public Transform selectorParent;

	// Token: 0x040013F2 RID: 5106
	public GameObject selectorPrefab;

	// Token: 0x040013F3 RID: 5107
	public float selectorDepthOffset = 0.4f;

	// Token: 0x040013F4 RID: 5108
	[Space(10f)]
	public SGScriptAudio moveSound = new SGScriptAudio();

	// Token: 0x040013F5 RID: 5109
	public float moveDuration = 1f;

	// Token: 0x040013F6 RID: 5110
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve moveCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040013F7 RID: 5111
	public TransitionSettings moveGameViewTransition;

	// Token: 0x040013F8 RID: 5112
	public TransitionSettings moveMiniViewTransition;

	// Token: 0x040013F9 RID: 5113
	[Space(10f)]
	public SGScriptAudio moveDeniedSound = new SGScriptAudio();

	// Token: 0x040013FA RID: 5114
	public float moveDeniedDuration = 0.1f;

	// Token: 0x040013FB RID: 5115
	public float moveDeniedOffset = 8f;

	// Token: 0x040013FC RID: 5116
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve moveDeniedCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.5f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x040013FD RID: 5117
	public TransitionSettings moveDeniedGameViewTransition;

	// Token: 0x040013FE RID: 5118
	public TransitionSettings moveDeniedMiniViewTransition;

	// Token: 0x040013FF RID: 5119
	[Space(10f)]
	public SGGameEffect3D currentSelectEffect;

	// Token: 0x04001400 RID: 5120
	public SGGameEffect3D targetSelectEffect;

	// Token: 0x04001401 RID: 5121
	public SGGameEffect3D laserEyesSelectEffect;

	// Token: 0x04001402 RID: 5122
	[Space(10f)]
	public SGGameEffect3D currentMoveEffect;

	// Token: 0x04001403 RID: 5123
	public SGGameEffect3D targetMoveEffect;

	// Token: 0x04001404 RID: 5124
	public SGGameEffect3D laserEyesMoveEffect;

	// Token: 0x04001405 RID: 5125
	[Space(10f)]
	public Interact solvedInteract;

	// Token: 0x04001406 RID: 5126
	[CustomLabel("Delay Before Interact")]
	public float solvedDelay = 0.5f;

	// Token: 0x04001407 RID: 5127
	private float m_fStateTime;

	// Token: 0x04001408 RID: 5128
	private BrickViewInScenePuzzle.STATE m_nState;

	// Token: 0x04001409 RID: 5129
	private int m_nCurrentSelection = -1;

	// Token: 0x0400140A RID: 5130
	private int m_nDeselectInProgress;

	// Token: 0x0400140B RID: 5131
	private int m_nLastLookDirGridIndex = -1;

	// Token: 0x0400140C RID: 5132
	private BrickViewInScenePuzzle.LOOKDIR m_nLastLookDir;

	// Token: 0x0400140D RID: 5133
	private int m_nMoveTargetSelection = -1;

	// Token: 0x0400140E RID: 5134
	private Vector2 m_vMoveEndPos = Vector2.zero;

	// Token: 0x0400140F RID: 5135
	private Vector2 m_vMoveBeginPos = Vector2.zero;

	// Token: 0x04001410 RID: 5136
	private Vector3 m_vPuzzleForward = Vector3.forward;

	// Token: 0x04001411 RID: 5137
	private List<BrickViewInScenePuzzle.Brick> m_hBricksInPlay = new List<BrickViewInScenePuzzle.Brick>();

	// Token: 0x04001412 RID: 5138
	private List<BrickPuzzleSelector> m_hBrickSelectors = new List<BrickPuzzleSelector>();

	// Token: 0x020003EE RID: 1006
	[Serializable]
	public class BrickAppearEvent
	{
		// Token: 0x040028DD RID: 10461
		public Interact trigger;

		// Token: 0x040028DE RID: 10462
		public string addFlag = string.Empty;

		// Token: 0x040028DF RID: 10463
		public float addFlagDelay;

		// Token: 0x040028E0 RID: 10464
		[NonSerialized]
		public bool eventPending;

		// Token: 0x040028E1 RID: 10465
		[NonSerialized]
		public float eventRemainingDelay = float.MaxValue;
	}

	// Token: 0x020003EF RID: 1007
	public enum LOOKDIR
	{
		// Token: 0x040028E3 RID: 10467
		UP,
		// Token: 0x040028E4 RID: 10468
		DOWN,
		// Token: 0x040028E5 RID: 10469
		LEFT,
		// Token: 0x040028E6 RID: 10470
		RIGHT
	}

	// Token: 0x020003F0 RID: 1008
	public enum STATE
	{
		// Token: 0x040028E8 RID: 10472
		Inactive = -1,
		// Token: 0x040028E9 RID: 10473
		Idle,
		// Token: 0x040028EA RID: 10474
		Move,
		// Token: 0x040028EB RID: 10475
		MoveDenied,
		// Token: 0x040028EC RID: 10476
		Solved
	}

	// Token: 0x020003F1 RID: 1009
	private class Brick
	{
		// Token: 0x06001ED6 RID: 7894 RVA: 0x000F07F1 File Offset: 0x000EE9F1
		public void ResetInitialDepth()
		{
			this.bRestoreDepthPending = false;
			this.hTransform.localPosition = new Vector3(this.hTransform.localPosition.x, this.fInitialDepth, this.hTransform.localPosition.z);
		}

		// Token: 0x040028ED RID: 10477
		public int nBrickIndex = -1;

		// Token: 0x040028EE RID: 10478
		public float fInitialDepth;

		// Token: 0x040028EF RID: 10479
		public bool bRestoreDepthPending;

		// Token: 0x040028F0 RID: 10480
		public int nInitialGridIndex = -1;

		// Token: 0x040028F1 RID: 10481
		public int nCurrentGridIndex = -1;

		// Token: 0x040028F2 RID: 10482
		public Interact hInteract;

		// Token: 0x040028F3 RID: 10483
		public Transform hTransform;

		// Token: 0x040028F4 RID: 10484
		public GameObject hVisualObject;
	}
}
