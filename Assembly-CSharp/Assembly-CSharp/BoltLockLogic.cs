using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000114 RID: 276
[RequireComponent(typeof(PuzzleView))]
public class BoltLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D08 RID: 3336 RVA: 0x0005D2B8 File Offset: 0x0005B4B8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 0);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hWheelButton = new BoltLockLogic.WheelButton();
		this.m_hWheelButton.hGameObject = this.wheelButton;
		if (this.m_hWheelButton.hGameObject != null)
		{
			this.m_hWheelButton.hSelectableObject = this.m_hWheelButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hWheelButton.hSelectableObject);
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x0005D36B File Offset: 0x0005B56B
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = Convert.ToInt32(sCode);
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x0005D37C File Offset: 0x0005B57C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmed = false;
		if (this.m_hWheelButton.hGameObject != null)
		{
			if (!bLoadState)
			{
				this.m_hWheelButton.nCurrentStep = this.m_hWheelButton.nInitialStep;
			}
			this.m_hWheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hWheelButton.nCurrentStep * -3.6f);
		}
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x0005D3F8 File Offset: 0x0005B5F8
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			BoltLockLogic.BOLTLOCKSTATE boltlockstate = (BoltLockLogic.BOLTLOCKSTATE)objectstate;
			this.m_hWheelButton.nCurrentStep = boltlockstate.nCurrentStep;
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x0005D434 File Offset: 0x0005B634
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		BoltLockLogic.BOLTLOCKSTATE boltlockstate = new BoltLockLogic.BOLTLOCKSTATE();
		boltlockstate.nCurrentStep = this.m_hWheelButton.nCurrentStep;
		hSaveData.hObjectStates.Add(this, boltlockstate);
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x0005D468 File Offset: 0x0005B668
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		if (this.m_hWheelButton.hGameObject != null)
		{
			this.m_hWheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)this.m_hWheelButton.nCurrentStep * -3.6f);
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButton.hSelectableObject, true, true);
	}

	// Token: 0x06000D0E RID: 3342 RVA: 0x0005D4DC File Offset: 0x0005B6DC
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bConfirmed = false;
	}

	// Token: 0x06000D0F RID: 3343 RVA: 0x0005D4EC File Offset: 0x0005B6EC
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (this.m_hReactHandler.IsEventsFinished(this.confirmButton))
		{
			this.m_bConfirmed = true;
			if (this.confirmPushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.confirmButton, this.confirmPushPreset, 0f, false, false, false, false);
			}
			if (!this.CheckSolution() && this.latchLockedPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.latchObject, this.latchLockedPreset, 0f, false, false, false, false);
			}
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return true;
		}
		return false;
	}

	// Token: 0x06000D10 RID: 3344 RVA: 0x0005D5AC File Offset: 0x0005B7AC
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				this.m_hWheelButton.nCurrentStep--;
				this.wheelTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
		}
		else
		{
			this.m_hWheelButton.nCurrentStep++;
			this.wheelTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x06000D11 RID: 3345 RVA: 0x0005D65C File Offset: 0x0005B85C
	private bool CheckSolution()
	{
		int i;
		for (i = this.m_hWheelButton.nCurrentStep; i < 0; i += 100)
		{
		}
		i %= 100;
		return i == this.correctCode;
	}

	// Token: 0x06000D12 RID: 3346 RVA: 0x0005D690 File Offset: 0x0005B890
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hWheelButton.hGameObject != null)
		{
			this.m_hWheelButton.hGameObject.transform.localRotation = Quaternion.Slerp(this.m_hWheelButton.hGameObject.transform.localRotation, Quaternion.Euler(0f, 0f, (float)this.m_hWheelButton.nCurrentStep * -3.6f), fDeltaTime * 16f);
		}
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = true;
			if (!SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = this.CheckSolution();
			}
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			if (this.m_bSolved)
			{
				for (int i = 0; i < this.solvedEvents.Count; i++)
				{
					PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[i];
					if (puzzleSolutionEvent.hReactPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
					}
				}
			}
		}
	}

	// Token: 0x04000E29 RID: 3625
	[HideInInspector]
	[SGClampInt(0, 99, false)]
	public int correctCode;

	// Token: 0x04000E2A RID: 3626
	[HideInInspector]
	public bool isPageNumberBolt;

	// Token: 0x04000E2B RID: 3627
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x04000E2C RID: 3628
	[HideInInspector]
	public Interact hintInteract;

	// Token: 0x04000E2D RID: 3629
	[HideInInspector]
	public GameObject wheelButton;

	// Token: 0x04000E2E RID: 3630
	[HideInInspector]
	public SGScriptAudio wheelTickSound = new SGScriptAudio();

	// Token: 0x04000E2F RID: 3631
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000E30 RID: 3632
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000E31 RID: 3633
	[HideInInspector]
	public GameObject latchObject;

	// Token: 0x04000E32 RID: 3634
	[HideInInspector]
	public ReactPreset latchLockedPreset;

	// Token: 0x04000E33 RID: 3635
	private bool m_bConfirmed;

	// Token: 0x04000E34 RID: 3636
	private BoltLockLogic.WheelButton m_hWheelButton;

	// Token: 0x02000357 RID: 855
	protected class WheelButton
	{
		// Token: 0x040026AD RID: 9901
		public const float WHEEL_STEP_ANGLE = 3.6f;

		// Token: 0x040026AE RID: 9902
		public int nCurrentStep;

		// Token: 0x040026AF RID: 9903
		public int nInitialStep;

		// Token: 0x040026B0 RID: 9904
		public GameObject hGameObject;

		// Token: 0x040026B1 RID: 9905
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000358 RID: 856
	public class BOLTLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001DF3 RID: 7667 RVA: 0x000EE0DD File Offset: 0x000EC2DD
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nCurrentStep = hBinaryReader.ReadInt32();
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x000EE0EB File Offset: 0x000EC2EB
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nCurrentStep);
		}

		// Token: 0x040026B2 RID: 9906
		public int nCurrentStep;
	}
}
