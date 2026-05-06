using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000131 RID: 305
[RequireComponent(typeof(PuzzleView))]
public class PBoxDiagonalLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EAD RID: 3757 RVA: 0x00072BB8 File Offset: 0x00070DB8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxDiagonalLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.symbolsInScene.Length; i++)
		{
			if (!(this.symbolsInScene[i] == null))
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(this.symbolsInScene[i].transform);
				this.m_hSceneObjectInitialTransforms.Add(sgtransitionData);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int j = 0; j < this.pushButtons.Length; j++)
		{
			PBoxDiagonalLogic.PushButton pushButton = new PBoxDiagonalLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x00072CAD File Offset: 0x00070EAD
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.symbolsInScene);
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00072CBC File Offset: 0x00070EBC
	public override void RandomizeSolution()
	{
		if (this.m_hSceneObjectInitialTransforms.Count != this.symbolsInScene.Length)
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
		List<int> list2 = new List<int>(this.symbolsInScene.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.symbolsInScene.Length, list, ref list2, 1);
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != -1)
			{
				this.m_hCurrentCorrectCode.Add(this.pushButtons[list2[list[j]]]);
			}
		}
		for (int k = 0; k < this.symbolsInScene.Length; k++)
		{
			this.m_hSceneObjectInitialTransforms[list2[k]].CopyToTransform(this.symbolsInScene[k].transform);
		}
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x00072DC0 File Offset: 0x00070FC0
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

	// Token: 0x06000EB1 RID: 3761 RVA: 0x00072E09 File Offset: 0x00071009
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x00072E0B File Offset: 0x0007100B
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00072E0D File Offset: 0x0007100D
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00072E44 File Offset: 0x00071044
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x00072E80 File Offset: 0x00071080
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
			PBoxDiagonalLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000EB6 RID: 3766 RVA: 0x00073008 File Offset: 0x00071208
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

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0007304C File Offset: 0x0007124C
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
		if (nInput - SGMenuNavigator.INPUTDIR.UP > 1)
		{
			if (nInput - SGMenuNavigator.INPUTDIR.DOWN <= 1 && num > 0)
			{
				num--;
			}
		}
		else if (num < this.m_hPushButtons.Count - 1)
		{
			num++;
		}
		if (num != buttonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x00073134 File Offset: 0x00071334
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
					PBoxDiagonalLogic.PushButton pushButton = this.m_hPushButtons[j];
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

	// Token: 0x04001070 RID: 4208
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x04001071 RID: 4209
	[HideInInspector]
	public GameObject[] symbolsInScene = new GameObject[10];

	// Token: 0x04001072 RID: 4210
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04001073 RID: 4211
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x04001074 RID: 4212
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x04001075 RID: 4213
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04001076 RID: 4214
	private int m_nConfirmCount;

	// Token: 0x04001077 RID: 4215
	private int m_nCorrectCount;

	// Token: 0x04001078 RID: 4216
	private List<PBoxDiagonalLogic.PushButton> m_hPushButtons;

	// Token: 0x04001079 RID: 4217
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x0400107A RID: 4218
	private List<SGTransitionData> m_hSceneObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x02000398 RID: 920
	protected class PushButton
	{
		// Token: 0x0400279C RID: 10140
		public bool bIsPushed;

		// Token: 0x0400279D RID: 10141
		public GameObject hGameObject;

		// Token: 0x0400279E RID: 10142
		public SelectableObject hSelectableObject;
	}
}
