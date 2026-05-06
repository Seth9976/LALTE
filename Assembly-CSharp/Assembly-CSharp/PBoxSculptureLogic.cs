using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013A RID: 314
[RequireComponent(typeof(PuzzleView))]
public class PBoxSculptureLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F25 RID: 3877 RVA: 0x0007841C File Offset: 0x0007661C
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(2, 5);
		this.m_hPuzzleView.GetMenuNavigator().SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode.Clamp);
		this.m_hPushButtons = new List<PBoxSculptureLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.sculpturesInScene.Length; i++)
		{
			if (!(this.sculpturesInScene[i] == null))
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(this.sculpturesInScene[i].transform);
				this.m_hSculptureInitialTransforms.Add(sgtransitionData);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int j = 0; j < this.pushButtons.Length; j++)
		{
			PBoxSculptureLogic.PushButton pushButton = new PBoxSculptureLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x00078522 File Offset: 0x00076722
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.sculpturesInScene);
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x00078530 File Offset: 0x00076730
	public override void RandomizeSolution()
	{
		if (this.m_hSculptureInitialTransforms.Count != this.sculpturesInScene.Length)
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
		List<int> list2 = new List<int>(this.sculpturesInScene.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.sculpturesInScene.Length, list, ref list2, 1);
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != -1)
			{
				this.m_hCurrentCorrectCode.Add(this.pushButtons[list2[list[j]]]);
			}
		}
		for (int k = 0; k < this.sculpturesInScene.Length; k++)
		{
			this.m_hSculptureInitialTransforms[list2[k]].CopyToTransform(this.sculpturesInScene[k].transform);
		}
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00078634 File Offset: 0x00076834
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

	// Token: 0x06000F29 RID: 3881 RVA: 0x0007867D File Offset: 0x0007687D
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x0007867F File Offset: 0x0007687F
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x00078681 File Offset: 0x00076881
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[1].hSelectableObject, true, true);
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x000786B8 File Offset: 0x000768B8
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x000786F4 File Offset: 0x000768F4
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
			PBoxSculptureLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000F2E RID: 3886 RVA: 0x0007887C File Offset: 0x00076A7C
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

	// Token: 0x06000F2F RID: 3887 RVA: 0x000788C0 File Offset: 0x00076AC0
	private int GetSelectedButtonIndex()
	{
		int num = this.m_hPuzzleView.GetMenuNavigator().GetSelectedIndex();
		switch (num)
		{
		case 0:
			num = 1;
			break;
		case 1:
			num = 6;
			break;
		case 2:
			num = 2;
			break;
		case 3:
			num = 7;
			break;
		case 4:
			num = 3;
			break;
		case 5:
			num = 8;
			break;
		case 6:
			num = 4;
			break;
		case 7:
			num = 9;
			break;
		case 8:
			num = 5;
			break;
		case 9:
			num = 0;
			break;
		}
		return num;
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x00078938 File Offset: 0x00076B38
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[1].hSelectableObject, false, false);
			return;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex();
		if (!this.m_hPushButtons[selectedButtonIndex].hSelectableObject.IsSelected())
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[selectedButtonIndex].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00078A00 File Offset: 0x00076C00
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count) || SGFW.IsDebugSolveRequested()))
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
			bool flag = false;
			for (int j = 0; j < this.m_hPushButtons.Count; j++)
			{
				PBoxSculptureLogic.PushButton pushButton = this.m_hPushButtons[j];
				if (pushButton.bIsPushed && this.pushRestorePreset != null)
				{
					InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
					this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushRestorePreset, 0f, false, false, flag, false);
					pushButton.hSelectableObject.RequestAdditiveAmbience(0f, this.pushRestorePreset.GetShortestDelay(), interactShared.puzzleViewAntilightFadeTime);
					flag = true;
				}
			}
		}
	}

	// Token: 0x04001106 RID: 4358
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x04001107 RID: 4359
	[HideInInspector]
	public GameObject[] sculpturesInScene = new GameObject[10];

	// Token: 0x04001108 RID: 4360
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04001109 RID: 4361
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x0400110A RID: 4362
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x0400110B RID: 4363
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x0400110C RID: 4364
	private int m_nConfirmCount;

	// Token: 0x0400110D RID: 4365
	private int m_nCorrectCount;

	// Token: 0x0400110E RID: 4366
	private List<PBoxSculptureLogic.PushButton> m_hPushButtons;

	// Token: 0x0400110F RID: 4367
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04001110 RID: 4368
	private List<SGTransitionData> m_hSculptureInitialTransforms = new List<SGTransitionData>();

	// Token: 0x020003A8 RID: 936
	protected class PushButton
	{
		// Token: 0x040027CB RID: 10187
		public bool bIsPushed;

		// Token: 0x040027CC RID: 10188
		public GameObject hGameObject;

		// Token: 0x040027CD RID: 10189
		public SelectableObject hSelectableObject;
	}
}
