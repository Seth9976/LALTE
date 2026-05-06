using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000139 RID: 313
[RequireComponent(typeof(PuzzleView))]
public class PBoxSafeBoxSizeLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F19 RID: 3865 RVA: 0x000779F8 File Offset: 0x00075BF8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxSafeBoxSizeLogic.SafeBoxButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			PBoxSafeBoxSizeLogic.SafeBoxButton safeBoxButton = new PBoxSafeBoxSizeLogic.SafeBoxButton();
			safeBoxButton.hGameObject = this.pushButtons[i];
			if (safeBoxButton.hGameObject != null)
			{
				safeBoxButton.hSelectableObject = safeBoxButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(safeBoxButton);
			hSelectableObjects.Add(safeBoxButton.hSelectableObject);
		}
		this.m_hHandleButton = new PBoxSafeBoxSizeLogic.SafeBoxButton();
		this.m_hHandleButton.hGameObject = this.confirmButton;
		if (this.m_hHandleButton.hGameObject != null)
		{
			this.m_hHandleButton.hSelectableObject = this.m_hHandleButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hHandleButton.hSelectableObject);
		this.ApplyCustomSolution(this.correctCode);
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x00077AFC File Offset: 0x00075CFC
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		this.m_hCorrectCode.Clear();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			int num = (int)(this.correctCode[i] - '1');
			if (num >= 0 && num < this.pushButtons.Length)
			{
				this.m_hCorrectCode.Add(this.pushButtons[num]);
			}
			else
			{
				this.m_hCorrectCode.Add(null);
			}
		}
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x00077B74 File Offset: 0x00075D74
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nCorrectCount = 0;
		this.m_nEnteredCount = 0;
		this.m_bConfirmed = false;
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x00077BCD File Offset: 0x00075DCD
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00077BCF File Offset: 0x00075DCF
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00077BD4 File Offset: 0x00075DD4
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nCorrectCount = 0;
		this.m_nEnteredCount = 0;
		this.m_bConfirmed = false;
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[8].hSelectableObject, true, true);
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x00077C4B File Offset: 0x00075E4B
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x00077C54 File Offset: 0x00075E54
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (hSelection == this.m_hHandleButton.hSelectableObject)
		{
			this.m_bConfirmed = true;
			if (this.m_nCorrectCount == this.m_hCorrectCode.Count)
			{
				if (this.confirmOpenPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hHandleButton.hGameObject, this.confirmOpenPreset, 0f, false, false, false, false);
				}
			}
			else if (this.confirmLockedPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hHandleButton.hGameObject, this.confirmLockedPreset, 0f, false, false, false, false);
			}
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return true;
		}
		int i = 0;
		while (i < this.m_hPushButtons.Count)
		{
			PBoxSafeBoxSizeLogic.SafeBoxButton safeBoxButton = this.m_hPushButtons[i];
			if (!(safeBoxButton.hSelectableObject != hSelection))
			{
				if (this.m_hReactHandler.IsEventsFinished(safeBoxButton.hGameObject))
				{
					if (this.pushDownPreset != null)
					{
						this.m_hReactHandler.RequestEvents(safeBoxButton.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
					}
					if (this.m_nEnteredCount == this.m_hCorrectCode.Count)
					{
						this.m_nCorrectCount = 0;
						this.m_nEnteredCount = 0;
						for (int j = 0; j < this.codeIndication.Length; j++)
						{
							if (this.codeIndication[j] != null)
							{
								this.codeIndication[j].SetActive(false);
								this.m_hReactHandler.ClearEvents(this.codeIndication[j]);
							}
						}
					}
					if (this.m_nCorrectCount < this.m_hCorrectCode.Count && hSelection.gameObject == this.m_hCorrectCode[this.m_nCorrectCount])
					{
						this.m_nCorrectCount++;
					}
					this.m_nEnteredCount++;
					for (int k = 0; k < this.codeIndication.Length; k++)
					{
						GameObject gameObject = this.codeIndication[k];
						if (!(gameObject == null) && k < this.m_nEnteredCount && !gameObject.activeSelf)
						{
							gameObject.SetActive(true);
							if (this.codeIndicationPreset != null)
							{
								this.m_hReactHandler.RequestEvents(gameObject, this.codeIndicationPreset, 0f, false, false, false, false);
								this.m_hReactHandler.UpdateEvents(0f);
							}
						}
					}
					return true;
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

	// Token: 0x06000F21 RID: 3873 RVA: 0x00077EDC File Offset: 0x000760DC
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

	// Token: 0x06000F22 RID: 3874 RVA: 0x00077F20 File Offset: 0x00076120
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
			return;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
		int num = selectedButtonIndex;
		switch (num)
		{
		case -1:
			if (nInput == SGMenuNavigator.INPUTDIR.RIGHT)
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 4 || num2 == 8)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 8;
				}
			}
			break;
		case 0:
			if (nInput != SGMenuNavigator.INPUTDIR.UP)
			{
				if (nInput - SGMenuNavigator.INPUTDIR.RIGHT <= 2)
				{
					num = 6;
				}
			}
			else
			{
				num = 3;
			}
			break;
		case 1:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				num = 6;
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
			case SGMenuNavigator.INPUTDIR.LEFT:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 - 5 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 6;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.DOWN:
				num = 5;
				break;
			}
			break;
		case 2:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.RIGHT:
				num = 3;
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				num = 6;
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				num = 8;
				break;
			}
			break;
		case 3:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.RIGHT:
				num = 7;
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 0 || num2 - 6 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 0;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.LEFT:
				num = 2;
				break;
			}
			break;
		case 4:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 5 || num2 - 7 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 5;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.LEFT:
				num = -1;
				break;
			}
			break;
		case 5:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 1 || num2 == 6)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 1;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.RIGHT:
				num = 7;
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 4 || num2 - 7 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 4;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.LEFT:
				num = 8;
				break;
			}
			break;
		case 6:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 0 || num2 - 2 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 0;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.RIGHT:
			{
				int nPrevButtonIndex = this.m_nPrevButtonIndex;
				num = 7;
				break;
			}
			case SGMenuNavigator.INPUTDIR.DOWN:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 1 || num2 == 5)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 1;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.LEFT:
			{
				int nPrevButtonIndex2 = this.m_nPrevButtonIndex;
				num = 8;
				break;
			}
			}
			break;
		case 7:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				num = 3;
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				num = 4;
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 3 || num2 - 5 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 6;
				}
				break;
			}
			}
			break;
		case 8:
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.RIGHT:
			{
				int num2 = this.m_nPrevButtonIndex;
				if (num2 == 2 || num2 - 5 <= 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 6;
				}
				break;
			}
			case SGMenuNavigator.INPUTDIR.DOWN:
				num = 4;
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				num = -1;
				break;
			}
			break;
		}
		if (num == selectedButtonIndex)
		{
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		this.m_nPrevButtonIndex = selectedButtonIndex;
		if (num != -1)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			return;
		}
		this.m_hPuzzleView.RequestSelection(this.m_hHandleButton.hSelectableObject, false, false);
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x000782F0 File Offset: 0x000764F0
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.m_nCorrectCount == this.m_hCorrectCode.Count || SGFW.IsDebugSolveRequested();
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			this.m_hPuzzleView.RequestSelection(null, false, false);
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

	// Token: 0x040010F5 RID: 4341
	[HideInInspector]
	public string correctCode = "2347";

	// Token: 0x040010F6 RID: 4342
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x040010F7 RID: 4343
	[HideInInspector]
	public Interact hintInteractInRoom;

	// Token: 0x040010F8 RID: 4344
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[9];

	// Token: 0x040010F9 RID: 4345
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x040010FA RID: 4346
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x040010FB RID: 4347
	[HideInInspector]
	public ReactPreset confirmOpenPreset;

	// Token: 0x040010FC RID: 4348
	[HideInInspector]
	public ReactPreset confirmLockedPreset;

	// Token: 0x040010FD RID: 4349
	[HideInInspector]
	public GameObject[] codeIndication = new GameObject[4];

	// Token: 0x040010FE RID: 4350
	[HideInInspector]
	public ReactPreset codeIndicationPreset;

	// Token: 0x040010FF RID: 4351
	private int m_nCorrectCount;

	// Token: 0x04001100 RID: 4352
	private int m_nEnteredCount;

	// Token: 0x04001101 RID: 4353
	private bool m_bConfirmed;

	// Token: 0x04001102 RID: 4354
	private int m_nPrevButtonIndex = -1;

	// Token: 0x04001103 RID: 4355
	private PBoxSafeBoxSizeLogic.SafeBoxButton m_hHandleButton;

	// Token: 0x04001104 RID: 4356
	private List<PBoxSafeBoxSizeLogic.SafeBoxButton> m_hPushButtons;

	// Token: 0x04001105 RID: 4357
	private List<GameObject> m_hCorrectCode = new List<GameObject>();

	// Token: 0x020003A7 RID: 935
	protected class SafeBoxButton
	{
		// Token: 0x040027C9 RID: 10185
		public GameObject hGameObject;

		// Token: 0x040027CA RID: 10186
		public SelectableObject hSelectableObject;
	}
}
