using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200012E RID: 302
[RequireComponent(typeof(PuzzleView))]
public class PBoxCameraNumberLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E83 RID: 3715 RVA: 0x00071018 File Offset: 0x0006F218
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxCameraNumberLogic.PushButton>();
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
			PBoxCameraNumberLogic.PushButton pushButton = new PBoxCameraNumberLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0007110D File Offset: 0x0006F30D
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.symbolsInScene);
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0007111C File Offset: 0x0006F31C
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
			this.m_hSceneObjectInitialTransforms[k].CopyToTransform(this.symbolsInScene[list2[k]].transform);
		}
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x00071220 File Offset: 0x0006F420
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

	// Token: 0x06000E87 RID: 3719 RVA: 0x00071269 File Offset: 0x0006F469
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x0007126B File Offset: 0x0006F46B
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x0007126D File Offset: 0x0006F46D
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x000712A4 File Offset: 0x0006F4A4
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x000712E0 File Offset: 0x0006F4E0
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
			PBoxCameraNumberLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000E8C RID: 3724 RVA: 0x00071468 File Offset: 0x0006F668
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

	// Token: 0x06000E8D RID: 3725 RVA: 0x000714AC File Offset: 0x0006F6AC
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
		if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT && num > 0)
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

	// Token: 0x06000E8E RID: 3726 RVA: 0x00071590 File Offset: 0x0006F790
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
					PBoxCameraNumberLogic.PushButton pushButton = this.m_hPushButtons[j];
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

	// Token: 0x0400103B RID: 4155
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x0400103C RID: 4156
	[HideInInspector]
	public GameObject[] symbolsInScene = new GameObject[10];

	// Token: 0x0400103D RID: 4157
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x0400103E RID: 4158
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x0400103F RID: 4159
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x04001040 RID: 4160
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04001041 RID: 4161
	private int m_nConfirmCount;

	// Token: 0x04001042 RID: 4162
	private int m_nCorrectCount;

	// Token: 0x04001043 RID: 4163
	private List<PBoxCameraNumberLogic.PushButton> m_hPushButtons;

	// Token: 0x04001044 RID: 4164
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04001045 RID: 4165
	private List<SGTransitionData> m_hSceneObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x02000393 RID: 915
	protected class PushButton
	{
		// Token: 0x0400278C RID: 10124
		public bool bIsPushed;

		// Token: 0x0400278D RID: 10125
		public GameObject hGameObject;

		// Token: 0x0400278E RID: 10126
		public SelectableObject hSelectableObject;
	}
}
