using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013C RID: 316
[RequireComponent(typeof(PuzzleView))]
public class PBoxTVChannelLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F40 RID: 3904 RVA: 0x0007940C File Offset: 0x0007760C
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxTVChannelLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.channelZonesInScene.Length; i++)
		{
			if (!(this.channelZonesInScene[i] == null))
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(this.channelZonesInScene[i].transform);
				this.m_hSceneObjectInitialTransforms.Add(sgtransitionData);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int j = 0; j < this.pushButtons.Length; j++)
		{
			PBoxTVChannelLogic.PushButton pushButton = new PBoxTVChannelLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00079504 File Offset: 0x00077704
	public override void RandomizeSolution()
	{
		if (this.m_hSceneObjectInitialTransforms.Count != this.channelZonesInScene.Length)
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
		List<int> list2 = new List<int>(this.channelZonesInScene.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.channelZonesInScene.Length, list, ref list2, 1);
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != -1)
			{
				this.m_hCurrentCorrectCode.Add(this.pushButtons[list2[list[j]]]);
			}
		}
		for (int k = 0; k < this.channelZonesInScene.Length; k++)
		{
			this.m_hSceneObjectInitialTransforms[list2[k]].CopyToTransform(this.channelZonesInScene[k].transform);
		}
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x00079608 File Offset: 0x00077808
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

	// Token: 0x06000F43 RID: 3907 RVA: 0x00079651 File Offset: 0x00077851
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x00079653 File Offset: 0x00077853
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x00079655 File Offset: 0x00077855
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x0007968C File Offset: 0x0007788C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x000796C8 File Offset: 0x000778C8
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
			PBoxTVChannelLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000F48 RID: 3912 RVA: 0x00079850 File Offset: 0x00077A50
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

	// Token: 0x06000F49 RID: 3913 RVA: 0x00079894 File Offset: 0x00077A94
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
			if (num < 2)
			{
				num++;
			}
			else if (num > this.pushButtons.Length - 3)
			{
				num--;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			if (num >= 2 && num < this.pushButtons.Length - 3)
			{
				num++;
			}
			else if (num == 1)
			{
				num = 8;
			}
			else if (num == 0)
			{
				num = 9;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			if (num > 0 && num <= 2)
			{
				num--;
			}
			else if (num >= this.pushButtons.Length - 3 && num < this.pushButtons.Length - 1)
			{
				num++;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			if (num > 2 && num <= this.pushButtons.Length - 3)
			{
				num--;
			}
			else if (num == 8)
			{
				num = 1;
			}
			else if (num == 9)
			{
				num = 0;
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

	// Token: 0x06000F4A RID: 3914 RVA: 0x00079A10 File Offset: 0x00077C10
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
				PBoxTVChannelLogic.PushButton pushButton = this.m_hPushButtons[j];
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

	// Token: 0x0400111E RID: 4382
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x0400111F RID: 4383
	[HideInInspector]
	public RoomCameraZone[] channelZonesInScene = new RoomCameraZone[10];

	// Token: 0x04001120 RID: 4384
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04001121 RID: 4385
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x04001122 RID: 4386
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x04001123 RID: 4387
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04001124 RID: 4388
	private int m_nConfirmCount;

	// Token: 0x04001125 RID: 4389
	private int m_nCorrectCount;

	// Token: 0x04001126 RID: 4390
	private List<PBoxTVChannelLogic.PushButton> m_hPushButtons;

	// Token: 0x04001127 RID: 4391
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04001128 RID: 4392
	private List<SGTransitionData> m_hSceneObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x020003AA RID: 938
	protected class PushButton
	{
		// Token: 0x040027D1 RID: 10193
		public bool bIsPushed;

		// Token: 0x040027D2 RID: 10194
		public GameObject hGameObject;

		// Token: 0x040027D3 RID: 10195
		public SelectableObject hSelectableObject;
	}
}
