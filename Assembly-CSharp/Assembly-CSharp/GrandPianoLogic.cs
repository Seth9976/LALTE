using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000120 RID: 288
[RequireComponent(typeof(PuzzleView))]
public class GrandPianoLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000DAF RID: 3503 RVA: 0x00065F2C File Offset: 0x0006412C
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x00065F30 File Offset: 0x00064130
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.08f);
		this.m_hPushButtons = new List<GrandPianoLogic.PianoButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			GrandPianoLogic.PianoButton pianoButton = new GrandPianoLogic.PianoButton();
			pianoButton.hGameObject = this.pushButtons[i];
			if (pianoButton.hGameObject != null)
			{
				pianoButton.hSelectableObject = pianoButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pianoButton);
			hSelectableObjects.Add(pianoButton.hSelectableObject);
		}
		this.m_hConfirmButton = new GrandPianoLogic.PianoButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x00066044 File Offset: 0x00064244
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nCorrectCount = 0;
		this.m_bConfirmed = false;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPressed = false;
		}
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0006608D File Offset: 0x0006428D
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0006608F File Offset: 0x0006428F
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x00066094 File Offset: 0x00064294
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nCorrectCount = 0;
		this.m_bConfirmed = false;
		int num = Mathf.Max(this.GetSelectedButtonIndex(this.startSelection), 0);
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, true, true);
		if (this.confirmIntroPreset != null)
		{
			this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmIntroPreset, 0f, false, false, false, false);
		}
		this.m_hReactHandler.UpdateEvents(0f);
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x0006612C File Offset: 0x0006432C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPressed = false;
		}
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x00066168 File Offset: 0x00064368
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (hSelection == this.m_hConfirmButton.hSelectableObject)
		{
			this.m_bConfirmed = true;
			if (this.confirmPushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
			}
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return true;
		}
		int i = 0;
		while (i < this.m_hPushButtons.Count)
		{
			GrandPianoLogic.PianoButton pianoButton = this.m_hPushButtons[i];
			if (!(pianoButton.hSelectableObject != hSelection))
			{
				if (pianoButton.bIsPressed || !this.m_hReactHandler.IsEventsFinished(pianoButton.hGameObject))
				{
					break;
				}
				pianoButton.bIsPressed = true;
				if (this.pressButtonPreset != null)
				{
					this.m_hReactHandler.RequestEvents(pianoButton.hGameObject, this.pressButtonPreset, 0f, false, false, false, false);
				}
				else if (this.pushDownPreset != null)
				{
					this.m_hReactHandler.RequestEvents(pianoButton.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
				}
				if (i < this.pianoSounds.Length && this.pianoSounds[i].CanPlay())
				{
					this.pianoSounds[i].PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				}
				if (this.correctCode.Length == 0 || this.m_nCorrectCount >= this.correctCode.Length || !(hSelection.gameObject == this.correctCode[this.m_nCorrectCount]))
				{
					if (this.correctCode.Length != 0 && hSelection.gameObject == this.correctCode[0])
					{
						this.m_nCorrectCount = 1;
					}
					else
					{
						this.m_nCorrectCount = 0;
					}
				}
				else
				{
					this.m_nCorrectCount++;
				}
				if (this.m_nCorrectCount == this.correctCode.Length)
				{
					this.m_bConfirmed = true;
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0006638C File Offset: 0x0006458C
	public override bool OnPuzzleViewConfirmRelease(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			GrandPianoLogic.PianoButton pianoButton = this.m_hPushButtons[i];
			if (!(pianoButton.hSelectableObject != hSelection) && pianoButton.bIsPressed)
			{
				pianoButton.bIsPressed = false;
				if (this.releaseButtonPreset != null)
				{
					this.m_hReactHandler.RequestEvents(pianoButton.hGameObject, this.releaseButtonPreset, 0f, false, false, false, false);
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x00066430 File Offset: 0x00064630
	private int GetSelectedButtonIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			if (this.pushButtons[i] != null && this.pushButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x00066474 File Offset: 0x00064674
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (hSelection != null)
		{
			int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
			int num = selectedButtonIndex;
			if (num != -1)
			{
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					this.m_nPrevButtonIndex = num;
					num = -1;
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					if (num < this.m_hPushButtons.Count - 1)
					{
						num++;
					}
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					if (num > 0)
					{
						num--;
					}
					break;
				}
			}
			else if (nInput == SGMenuNavigator.INPUTDIR.DOWN)
			{
				num = this.m_nPrevButtonIndex;
			}
			if (num == selectedButtonIndex)
			{
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			this.m_nPrevButtonIndex = selectedButtonIndex;
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
				return;
			}
			GrandPianoLogic.PianoButton pianoButton = this.m_hPushButtons[num];
			this.m_hPuzzleView.RequestSelection(pianoButton.hSelectableObject, false, false);
			if (this.m_nPrevButtonIndex != -1)
			{
				GrandPianoLogic.PianoButton pianoButton2 = this.m_hPushButtons[this.m_nPrevButtonIndex];
				if (pianoButton2.bIsPressed)
				{
					pianoButton2.bIsPressed = false;
					if (this.releaseButtonPreset != null)
					{
						this.m_hReactHandler.RequestEvents(pianoButton2.hGameObject, this.releaseButtonPreset, 0f, false, false, false, false);
					}
				}
			}
			if (this.m_hPuzzleView.IsConfirmButtonReleasePending())
			{
				if (!this.m_hReactHandler.IsEventsFinished(pianoButton.hGameObject))
				{
					this.m_hReactHandler.ClearEvents(pianoButton.hGameObject);
				}
				this.OnPuzzleViewConfirm(pianoButton.hSelectableObject);
				return;
			}
		}
		else
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
		}
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x00066648 File Offset: 0x00064848
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.m_nCorrectCount == this.correctCode.Length || SGFW.IsDebugSolveRequested();
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			if (this.m_bSolved)
			{
				for (int i = 0; i < this.m_hPushButtons.Count; i++)
				{
					GrandPianoLogic.PianoButton pianoButton = this.m_hPushButtons[i];
					if (pianoButton.bIsPressed)
					{
						pianoButton.bIsPressed = false;
						if (this.releaseButtonPreset != null)
						{
							this.m_hReactHandler.RequestEvents(pianoButton.hGameObject, this.releaseButtonPreset, 0f, false, false, false, false);
						}
					}
				}
				for (int j = 0; j < this.solvedEvents.Count; j++)
				{
					PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[j];
					if (puzzleSolutionEvent.hReactPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
					}
				}
			}
		}
	}

	// Token: 0x04000F1B RID: 3867
	[HideInInspector]
	public GameObject startSelection;

	// Token: 0x04000F1C RID: 3868
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[88];

	// Token: 0x04000F1D RID: 3869
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04000F1E RID: 3870
	[HideInInspector]
	public ReactPreset pressButtonPreset;

	// Token: 0x04000F1F RID: 3871
	[HideInInspector]
	public ReactPreset releaseButtonPreset;

	// Token: 0x04000F20 RID: 3872
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000F21 RID: 3873
	[HideInInspector]
	public ReactPreset confirmIntroPreset;

	// Token: 0x04000F22 RID: 3874
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000F23 RID: 3875
	[HideInInspector]
	public SGScriptAudio[] pianoSounds = new SGScriptAudio[]
	{
		new SGScriptAudio()
	};

	// Token: 0x04000F24 RID: 3876
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04000F25 RID: 3877
	private int m_nCorrectCount;

	// Token: 0x04000F26 RID: 3878
	private bool m_bConfirmed;

	// Token: 0x04000F27 RID: 3879
	private int m_nPrevButtonIndex = -1;

	// Token: 0x04000F28 RID: 3880
	private GrandPianoLogic.PianoButton m_hConfirmButton;

	// Token: 0x04000F29 RID: 3881
	private List<GrandPianoLogic.PianoButton> m_hPushButtons;

	// Token: 0x02000370 RID: 880
	protected class PianoButton
	{
		// Token: 0x04002706 RID: 9990
		public bool bIsPressed;

		// Token: 0x04002707 RID: 9991
		public GameObject hGameObject;

		// Token: 0x04002708 RID: 9992
		public SelectableObject hSelectableObject;
	}
}
