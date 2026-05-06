using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000130 RID: 304
[RequireComponent(typeof(PuzzleView))]
public class PBoxDecagonLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EA0 RID: 3744 RVA: 0x00072454 File Offset: 0x00070654
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxDecagonLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.numbersInScene.Length; i++)
		{
			if (!(this.numbersInScene[i] == null))
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(this.numbersInScene[i].transform);
				this.m_hSceneObjectInitialTransforms.Add(sgtransitionData);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int j = 0; j < this.pushButtons.Length; j++)
		{
			PBoxDecagonLogic.PushButton pushButton = new PBoxDecagonLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00072549 File Offset: 0x00070749
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.numbersInScene);
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x00072558 File Offset: 0x00070758
	public override void RandomizeSolution()
	{
		if (this.m_hSceneObjectInitialTransforms.Count != this.numbersInScene.Length)
		{
			return;
		}
		List<int> list = new List<int>(4);
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			list.AddUnique(this.GetButtonIndex(this.correctCode[i]));
		}
		if (list.Count != this.correctCode.Length)
		{
			return;
		}
		List<int> list2 = new List<int>(this.numbersInScene.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.numbersInScene.Length, list, ref list2, 1);
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != -1)
			{
				this.m_hCurrentCorrectCode.Add(this.pushButtons[list2[list[j]]]);
			}
		}
		for (int k = 0; k < this.numbersInScene.Length; k++)
		{
			this.m_hSceneObjectInitialTransforms[list2[k]].CopyToTransform(this.numbersInScene[k].transform);
		}
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x0007265C File Offset: 0x0007085C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x000726A5 File Offset: 0x000708A5
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x000726A7 File Offset: 0x000708A7
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x000726A9 File Offset: 0x000708A9
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x000726E0 File Offset: 0x000708E0
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x0007271C File Offset: 0x0007091C
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count)
		{
			return false;
		}
		int i = 0;
		while (i < this.m_hPushButtons.Count)
		{
			PBoxDecagonLogic.PushButton pushButton = this.m_hPushButtons[i];
			if (!(pushButton.hSelectableObject != hSelection))
			{
				if (this.m_hReactHandler.IsEventsFinished(pushButton.hGameObject))
				{
					if (pushButton.bIsPushed)
					{
						if (this.noPushPreset != null)
						{
							this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.noPushPreset, 0f, false, true, false, false);
						}
					}
					else
					{
						pushButton.bIsPushed = true;
						if (this.pushDownPreset != null)
						{
							this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
							pushButton.hSelectableObject.RequestAdditiveAmbience(interactShared.puzzleViewAntilight, 0f, interactShared.puzzleViewAntilightFadeTime);
						}
						if (hSelection.gameObject == this.m_hCurrentCorrectCode[this.m_nCorrectCount])
						{
							this.m_nCorrectCount++;
						}
						else if (hSelection.gameObject == this.m_hCurrentCorrectCode[0])
						{
							this.m_nCorrectCount = 1;
						}
						else
						{
							this.m_nCorrectCount = 0;
						}
						this.m_nConfirmCount++;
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

	// Token: 0x06000EA9 RID: 3753 RVA: 0x000728A4 File Offset: 0x00070AA4
	private int GetButtonIndex(GameObject hObject)
	{
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			if (this.pushButtons[i] != null && this.pushButtons[i] == hObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x000728E8 File Offset: 0x00070AE8
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
			return;
		}
		int buttonIndex = this.GetButtonIndex(hSelection.gameObject);
		int num = buttonIndex;
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			num--;
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			num++;
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			num++;
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			num--;
			break;
		}
		if (num < 0)
		{
			num = 9;
		}
		else if (num > 9)
		{
			num = 0;
		}
		if (num != buttonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x000729E8 File Offset: 0x00070BE8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		bool flag = this.m_hReactHandler.UpdateEvents(fDeltaTime);
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (flag)
		{
			InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
			if ((!this.m_bSolved && !this.m_bFailed && this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = this.m_nCorrectCount == this.m_nConfirmCount || SGFW.IsDebugSolveRequested();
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
					return;
				}
				bool flag2 = false;
				for (int j = 0; j < this.m_hPushButtons.Count; j++)
				{
					PBoxDecagonLogic.PushButton pushButton = this.m_hPushButtons[j];
					if (pushButton.bIsPushed && this.pushRestorePreset != null)
					{
						this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushRestorePreset, 0f, false, false, flag2, false);
						pushButton.hSelectableObject.RequestAdditiveAmbience(0f, this.pushRestorePreset.GetShortestDelay(), interactShared.puzzleViewAntilightFadeTime);
						flag2 = true;
					}
				}
			}
		}
	}

	// Token: 0x04001065 RID: 4197
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x04001066 RID: 4198
	[HideInInspector]
	public GameObject[] numbersInScene = new GameObject[10];

	// Token: 0x04001067 RID: 4199
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04001068 RID: 4200
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x04001069 RID: 4201
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x0400106A RID: 4202
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x0400106B RID: 4203
	private int m_nConfirmCount;

	// Token: 0x0400106C RID: 4204
	private int m_nCorrectCount;

	// Token: 0x0400106D RID: 4205
	private List<PBoxDecagonLogic.PushButton> m_hPushButtons;

	// Token: 0x0400106E RID: 4206
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x0400106F RID: 4207
	private List<SGTransitionData> m_hSceneObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x02000397 RID: 919
	protected class PushButton
	{
		// Token: 0x04002799 RID: 10137
		public bool bIsPushed;

		// Token: 0x0400279A RID: 10138
		public GameObject hGameObject;

		// Token: 0x0400279B RID: 10139
		public SelectableObject hSelectableObject;
	}
}
