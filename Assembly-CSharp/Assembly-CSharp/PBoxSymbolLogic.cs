using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013B RID: 315
[RequireComponent(typeof(PuzzleView))]
public class PBoxSymbolLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F33 RID: 3891 RVA: 0x00078BD0 File Offset: 0x00076DD0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxSymbolLogic.PushButton>();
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
		for (int j = 0; j < this.additionalObjectsInScene.Length; j++)
		{
			if (!(this.additionalObjectsInScene[j] == null))
			{
				SGTransitionData sgtransitionData2 = new SGTransitionData();
				sgtransitionData2.CopyFromTransform(this.additionalObjectsInScene[j].transform);
				this.m_hAdditionalObjectInitialTransforms.Add(sgtransitionData2);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int k = 0; k < this.pushButtons.Length; k++)
		{
			PBoxSymbolLogic.PushButton pushButton = new PBoxSymbolLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[k];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x00078D19 File Offset: 0x00076F19
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.sculpturesInScene);
		hNonBatchableObjects.AddRange(this.additionalObjectsInScene);
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00078D34 File Offset: 0x00076F34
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
			this.m_hSculptureInitialTransforms[k].CopyToTransform(this.sculpturesInScene[list2[k]].transform);
		}
		if (this.m_hAdditionalObjectInitialTransforms.Count == this.additionalObjectsInScene.Length)
		{
			for (int l = 0; l < this.additionalObjectsInScene.Length; l++)
			{
				this.m_hAdditionalObjectInitialTransforms[l].CopyToTransform(this.additionalObjectsInScene[list2[l]].transform);
			}
		}
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x00078E8C File Offset: 0x0007708C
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

	// Token: 0x06000F37 RID: 3895 RVA: 0x00078ED5 File Offset: 0x000770D5
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00078ED7 File Offset: 0x000770D7
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x00078ED9 File Offset: 0x000770D9
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x00078F10 File Offset: 0x00077110
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x00078F4C File Offset: 0x0007714C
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
			PBoxSymbolLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000F3C RID: 3900 RVA: 0x000790D4 File Offset: 0x000772D4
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

	// Token: 0x06000F3D RID: 3901 RVA: 0x00079118 File Offset: 0x00077318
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
		int num2 = num / 5;
		int num3 = num % 5;
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			if (num2 > 0)
			{
				num -= 5;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			if (num3 < 4)
			{
				num++;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			if (num2 < 1)
			{
				num += 5;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			if (num3 > 0)
			{
				num--;
			}
			break;
		}
		if (num != buttonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x00079224 File Offset: 0x00077424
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
					PBoxSymbolLogic.PushButton pushButton = this.m_hPushButtons[j];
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

	// Token: 0x04001111 RID: 4369
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x04001112 RID: 4370
	[HideInInspector]
	public GameObject[] sculpturesInScene = new GameObject[10];

	// Token: 0x04001113 RID: 4371
	[HideInInspector]
	public GameObject[] additionalObjectsInScene = new GameObject[10];

	// Token: 0x04001114 RID: 4372
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04001115 RID: 4373
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x04001116 RID: 4374
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x04001117 RID: 4375
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04001118 RID: 4376
	private int m_nConfirmCount;

	// Token: 0x04001119 RID: 4377
	private int m_nCorrectCount;

	// Token: 0x0400111A RID: 4378
	private List<PBoxSymbolLogic.PushButton> m_hPushButtons;

	// Token: 0x0400111B RID: 4379
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x0400111C RID: 4380
	private List<SGTransitionData> m_hSculptureInitialTransforms = new List<SGTransitionData>();

	// Token: 0x0400111D RID: 4381
	private List<SGTransitionData> m_hAdditionalObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x020003A9 RID: 937
	protected class PushButton
	{
		// Token: 0x040027CE RID: 10190
		public bool bIsPushed;

		// Token: 0x040027CF RID: 10191
		public GameObject hGameObject;

		// Token: 0x040027D0 RID: 10192
		public SelectableObject hSelectableObject;
	}
}
