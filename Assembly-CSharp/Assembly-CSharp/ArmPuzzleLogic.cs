using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000113 RID: 275
[RequireComponent(typeof(PuzzleView))]
public class ArmPuzzleLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000CFA RID: 3322 RVA: 0x0005CC58 File Offset: 0x0005AE58
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 0);
		hSelectableObjects = new List<SelectableObject>();
		this.m_hPuzzleArm = new ArmPuzzleLogic.PuzzleArm();
		this.m_hPuzzleArm.hGameObject = this.puzzleArm;
		if (this.puzzleArmInRoom != null)
		{
			this.m_hPuzzleArmInRoomTransform = this.puzzleArmInRoom.transform;
			this.m_hPuzzleArmInRoomInitialTransform.CopyFromTransform(this.m_hPuzzleArmInRoomTransform);
		}
		this.SnapArmRotation();
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x0005CCDC File Offset: 0x0005AEDC
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.Add(this.puzzleArmInRoom);
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x0005CCEC File Offset: 0x0005AEEC
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		if (this.m_hPuzzleArm.hGameObject != null)
		{
			if (bLoadState && this.m_hPuzzleArmInRoomTransform != null)
			{
				this.m_hPuzzleArm.nCurrentStep = this.GetStepFromRotation(this.m_hPuzzleArmInRoomTransform.localRotation);
			}
			else
			{
				this.m_hPuzzleArm.nCurrentStep = this.m_hPuzzleArm.nInitialStep;
			}
			this.m_hPuzzleArm.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hPuzzleArm.nCurrentStep * 45f);
		}
		if (!bLoadState && this.m_hPuzzleArmInRoomTransform != null)
		{
			this.m_hPuzzleArmInRoomInitialTransform.CopyToTransform(this.m_hPuzzleArmInRoomTransform);
		}
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x0005CDB6 File Offset: 0x0005AFB6
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x0005CDB8 File Offset: 0x0005AFB8
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x0005CDBC File Offset: 0x0005AFBC
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		if (this.m_hPuzzleArm.hGameObject != null && this.m_hPuzzleArm.nCurrentStep != -1)
		{
			this.m_hPuzzleArm.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hPuzzleArm.nCurrentStep * 45f);
			if (this.m_bConfirmIsPushed)
			{
				this.m_bConfirmIsPushed = false;
				if (this.confirmReleasePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hPuzzleArm.hGameObject, this.confirmReleasePreset, 0f, false, true, false, false);
					this.m_hReactHandler.UpdateEvents(0f);
				}
				if (this.m_hPuzzleArmInRoomTransform != null)
				{
					this.m_hPuzzleArmInRoomInitialTransform.CopyToTransform(this.m_hPuzzleArmInRoomTransform);
				}
			}
		}
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x0005CE9E File Offset: 0x0005B09E
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x0005CEA8 File Offset: 0x0005B0A8
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		if (this.m_hReactHandler.IsEventsFinished(this.m_hPuzzleArm.hGameObject))
		{
			this.m_bConfirmIsPushed = true;
			if (this.confirmPushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hPuzzleArm.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
				if (this.m_hPuzzleArmInRoomTransform != null)
				{
					this.m_hPuzzleArmInRoomInitialTransform.CopyToTransform(this.m_hPuzzleArmInRoomTransform);
					this.m_hPuzzleArmInRoomTransform.localRotation = this.m_hPuzzleArmInRoomTransform.localRotation * this.m_hPuzzleArm.hGameObject.transform.localRotation;
					this.m_hReactHandler.SnapEventsToTransform(this.m_hPuzzleArmInRoomTransform, this.confirmPushPreset);
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x0005CF90 File Offset: 0x0005B190
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return;
		}
		if (this.m_hReactHandler.IsEventsFinished(this.m_hPuzzleArm.hGameObject))
		{
			if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
				{
					this.m_bSnapArmRotation = true;
					if (this.armSpinLeftPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hPuzzleArm.hGameObject, this.armSpinLeftPreset, 0f, false, false, false, false);
						return;
					}
				}
			}
			else
			{
				this.m_bSnapArmRotation = true;
				if (this.armSpinRightPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hPuzzleArm.hGameObject, this.armSpinRightPreset, 0f, false, false, false, false);
				}
			}
		}
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x0005D054 File Offset: 0x0005B254
	private int GetStepFromRotation(Quaternion qRotation)
	{
		float num;
		for (num = Vector3.SignedAngle(Vector3.up, qRotation * Vector3.up, Vector3.forward); num < 0f; num += 360f)
		{
		}
		num -= (float)((int)(num / 360f) * 360);
		return (int)((num + 1f) / 45f) % 8;
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x0005D0B0 File Offset: 0x0005B2B0
	private void SnapArmRotation()
	{
		if (this.m_hPuzzleArm.hGameObject != null)
		{
			this.m_hPuzzleArm.nCurrentStep = this.GetStepFromRotation(this.m_hPuzzleArm.hGameObject.transform.localRotation);
			if (this.m_hPuzzleArm.nInitialStep == -1)
			{
				this.m_hPuzzleArm.nInitialStep = this.m_hPuzzleArm.nCurrentStep;
			}
			this.m_hPuzzleArm.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hPuzzleArm.nCurrentStep * 45f);
		}
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x0005D153 File Offset: 0x0005B353
	public bool CheckSolution()
	{
		return this.m_bConfirmIsPushed && this.m_hPuzzleArm.nCurrentStep + 1 == this.solution;
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x0005D174 File Offset: 0x0005B374
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapArmRotation)
			{
				this.SnapArmRotation();
				if (this.m_hPuzzleArmInRoomTransform != null)
				{
					this.m_hPuzzleArmInRoomInitialTransform.CopyToTransform(this.m_hPuzzleArmInRoomTransform);
					this.m_hPuzzleArmInRoomTransform.localRotation = this.m_hPuzzleArmInRoomTransform.localRotation * this.m_hPuzzleArm.hGameObject.transform.localRotation;
				}
				this.m_bSnapArmRotation = false;
			}
			if (!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed)
			{
				this.m_bSolved = this.CheckSolution();
				if (this.m_bSolved)
				{
					for (int i = 0; i < this.solvedDependencies.Count; i++)
					{
						ArmPuzzleLogic armPuzzleLogic = this.solvedDependencies[i];
						if (armPuzzleLogic != null && !armPuzzleLogic.CheckSolution())
						{
							this.m_bSolved = false;
						}
					}
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
				this.m_hPuzzleView.RequestSelection(null, false, false);
			}
		}
	}

	// Token: 0x04000E1C RID: 3612
	[HideInInspector]
	public int solution = 1;

	// Token: 0x04000E1D RID: 3613
	[HideInInspector]
	public GameObject puzzleArm;

	// Token: 0x04000E1E RID: 3614
	[HideInInspector]
	public ReactPreset armSpinLeftPreset;

	// Token: 0x04000E1F RID: 3615
	[HideInInspector]
	public ReactPreset armSpinRightPreset;

	// Token: 0x04000E20 RID: 3616
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000E21 RID: 3617
	[HideInInspector]
	public ReactPreset confirmReleasePreset;

	// Token: 0x04000E22 RID: 3618
	[HideInInspector]
	public GameObject puzzleArmInRoom;

	// Token: 0x04000E23 RID: 3619
	[HideInInspector]
	public List<ArmPuzzleLogic> solvedDependencies = new List<ArmPuzzleLogic>();

	// Token: 0x04000E24 RID: 3620
	private ArmPuzzleLogic.PuzzleArm m_hPuzzleArm;

	// Token: 0x04000E25 RID: 3621
	private Transform m_hPuzzleArmInRoomTransform;

	// Token: 0x04000E26 RID: 3622
	private SGTransitionData m_hPuzzleArmInRoomInitialTransform = new SGTransitionData();

	// Token: 0x04000E27 RID: 3623
	private bool m_bConfirmIsPushed;

	// Token: 0x04000E28 RID: 3624
	private bool m_bSnapArmRotation;

	// Token: 0x02000356 RID: 854
	protected class PuzzleArm
	{
		// Token: 0x040026A9 RID: 9897
		public const float STEPANGLE = 45f;

		// Token: 0x040026AA RID: 9898
		public int nCurrentStep = -1;

		// Token: 0x040026AB RID: 9899
		public int nInitialStep = -1;

		// Token: 0x040026AC RID: 9900
		public GameObject hGameObject;
	}
}
