using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000134 RID: 308
[RequireComponent(typeof(PuzzleView))]
public class PBoxProjectorLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000ED9 RID: 3801 RVA: 0x000744F8 File Offset: 0x000726F8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxProjectorLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.miniViewScreens.Length; i++)
		{
			if (this.miniViewScreens[i] != null && this.miniViewScreens[i].cutsceneAsset != null)
			{
				this.m_hSceneObjectInitialCutscenes.Add(this.miniViewScreens[i].cutsceneAsset);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int j = 0; j < this.pushButtons.Length; j++)
		{
			PBoxProjectorLogic.PushButton pushButton = new PBoxProjectorLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x000745F8 File Offset: 0x000727F8
	public override void RandomizeSolution()
	{
		if (this.m_hSceneObjectInitialCutscenes.Count != this.miniViewScreens.Length)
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
		List<int> list2 = new List<int>(this.miniViewScreens.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.miniViewScreens.Length, list, ref list2, 1);
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != -1)
			{
				this.m_hCurrentCorrectCode.Add(this.pushButtons[list2[list[j]]]);
			}
		}
		for (int k = 0; k < this.miniViewScreens.Length; k++)
		{
			this.miniViewScreens[k].cutsceneAsset = this.m_hSceneObjectInitialCutscenes[list2[k]];
		}
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x000746F8 File Offset: 0x000728F8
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

	// Token: 0x06000EDC RID: 3804 RVA: 0x00074741 File Offset: 0x00072941
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x00074743 File Offset: 0x00072943
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x00074745 File Offset: 0x00072945
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0007477C File Offset: 0x0007297C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x000747B8 File Offset: 0x000729B8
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
			PBoxProjectorLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000EE1 RID: 3809 RVA: 0x00074940 File Offset: 0x00072B40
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

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00074984 File Offset: 0x00072B84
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
			switch (num)
			{
			case 1:
			case 2:
			case 3:
				num = 0;
				break;
			case 4:
				num = 2;
				break;
			case 6:
			case 7:
			case 8:
				num = 5;
				break;
			case 9:
				num = 7;
				break;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			switch (num)
			{
			case 0:
				num = 5;
				break;
			case 1:
				num = 2;
				break;
			case 2:
				num = 3;
				break;
			case 3:
				num = 6;
				break;
			case 4:
				num = 9;
				break;
			case 6:
				num = 7;
				break;
			case 7:
				num = 8;
				break;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			switch (num)
			{
			case 0:
				num = 2;
				break;
			case 1:
			case 2:
			case 3:
				num = 4;
				break;
			case 5:
				num = 7;
				break;
			case 6:
			case 7:
			case 8:
				num = 9;
				break;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			switch (num)
			{
			case 2:
				num = 1;
				break;
			case 3:
				num = 2;
				break;
			case 5:
				num = 0;
				break;
			case 6:
				num = 3;
				break;
			case 7:
				num = 6;
				break;
			case 8:
				num = 7;
				break;
			case 9:
				num = 4;
				break;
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

	// Token: 0x06000EE3 RID: 3811 RVA: 0x00074B84 File Offset: 0x00072D84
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
				PBoxProjectorLogic.PushButton pushButton = this.m_hPushButtons[j];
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

	// Token: 0x0400109A RID: 4250
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x0400109B RID: 4251
	[HideInInspector]
	public MiniViewScreen[] miniViewScreens = new MiniViewScreen[10];

	// Token: 0x0400109C RID: 4252
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x0400109D RID: 4253
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x0400109E RID: 4254
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x0400109F RID: 4255
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x040010A0 RID: 4256
	private int m_nConfirmCount;

	// Token: 0x040010A1 RID: 4257
	private int m_nCorrectCount;

	// Token: 0x040010A2 RID: 4258
	private List<PBoxProjectorLogic.PushButton> m_hPushButtons;

	// Token: 0x040010A3 RID: 4259
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x040010A4 RID: 4260
	private List<CutsceneAsset> m_hSceneObjectInitialCutscenes = new List<CutsceneAsset>();

	// Token: 0x0200039B RID: 923
	protected class PushButton
	{
		// Token: 0x040027A4 RID: 10148
		public bool bIsPushed;

		// Token: 0x040027A5 RID: 10149
		public GameObject hGameObject;

		// Token: 0x040027A6 RID: 10150
		public SelectableObject hSelectableObject;
	}
}
