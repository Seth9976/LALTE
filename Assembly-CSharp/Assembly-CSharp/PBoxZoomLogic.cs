using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013D RID: 317
[RequireComponent(typeof(PuzzleView))]
public class PBoxZoomLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F4C RID: 3916 RVA: 0x00079BE0 File Offset: 0x00077DE0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxZoomLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.sculpturesInScene.Length; i++)
		{
			if (!(this.sculpturesInScene[i] == null))
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(this.sculpturesInScene[i].transform);
				this.m_hSceneObjectInitialTransforms.Add(sgtransitionData);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int j = 0; j < this.pushButtons.Length; j++)
		{
			PBoxZoomLogic.PushButton pushButton = new PBoxZoomLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[j];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x00079CD5 File Offset: 0x00077ED5
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.sculpturesInScene);
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00079CE4 File Offset: 0x00077EE4
	public override void RandomizeSolution()
	{
		if (this.m_hSceneObjectInitialTransforms.Count != this.sculpturesInScene.Length)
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
			this.m_hSceneObjectInitialTransforms[list2[k]].CopyToTransform(this.sculpturesInScene[k].transform);
		}
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00079DE8 File Offset: 0x00077FE8
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_fSolvedPushButtonTimer = 0f;
		this.m_bSolvedPushButtonInProgress = false;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x00079E43 File Offset: 0x00078043
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x00079E45 File Offset: 0x00078045
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x00079E48 File Offset: 0x00078048
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_fSolvedPushButtonTimer = 0f;
		this.m_bSolvedPushButtonInProgress = false;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x00079E9C File Offset: 0x0007809C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x00079ED8 File Offset: 0x000780D8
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
			PBoxZoomLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000F55 RID: 3925 RVA: 0x0007A060 File Offset: 0x00078260
	public override bool IsPuzzleViewFinished(out Interact hInteract)
	{
		hInteract = null;
		return !this.m_bSolvedPushButtonInProgress && base.IsPuzzleViewFinished(out hInteract);
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x0007A078 File Offset: 0x00078278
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

	// Token: 0x06000F57 RID: 3927 RVA: 0x0007A0BC File Offset: 0x000782BC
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
		int num2 = num % 5;
		int num3 = num / 5;
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			if (num2 > 0)
			{
				num--;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			if (num3 < 1)
			{
				num += 5;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			if (num2 < 4)
			{
				num++;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			if (num3 > 0)
			{
				num -= 5;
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

	// Token: 0x06000F58 RID: 3928 RVA: 0x0007A1C8 File Offset: 0x000783C8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		bool flag = this.m_hReactHandler.UpdateEvents(fDeltaTime);
		if (this.m_bSolvedPushButtonInProgress)
		{
			this.m_fSolvedPushButtonTimer += fDeltaTime;
			if (this.m_fSolvedPushButtonTimer >= this.solvedPushButtonDelay)
			{
				this.m_bSolvedPushButtonInProgress = false;
				InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
				for (int i = 0; i < this.solvedEvents.Count; i++)
				{
					PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[i];
					if (puzzleSolutionEvent.hReactPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
					}
				}
				bool flag2 = false;
				for (int j = 0; j < this.m_hPushButtons.Count; j++)
				{
					PBoxZoomLogic.PushButton pushButton = this.m_hPushButtons[j];
					if (!pushButton.bIsPushed)
					{
						pushButton.bIsPushed = true;
						if (this.pushDownPreset != null)
						{
							this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushDownPreset, 0f, false, false, flag2, false);
							pushButton.hSelectableObject.RequestAdditiveAmbience(interactShared.puzzleViewAntilight, 0f, interactShared.puzzleViewAntilightFadeTime);
							flag2 = true;
						}
					}
				}
				return;
			}
		}
		else
		{
			this.m_fTimeSinceSolutionAttempt += fDeltaTime;
			if (flag && ((!this.m_bSolved && !this.m_bFailed && this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count) || SGFW.IsDebugSolveRequested()))
			{
				this.m_bSolved = this.m_nCorrectCount == this.m_nConfirmCount || SGFW.IsDebugSolveRequested();
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.m_bSolved)
				{
					this.m_fSolvedPushButtonTimer = 0f;
					this.m_bSolvedPushButtonInProgress = true;
					this.solvedSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				bool flag3 = false;
				for (int k = 0; k < this.m_hPushButtons.Count; k++)
				{
					PBoxZoomLogic.PushButton pushButton2 = this.m_hPushButtons[k];
					if (pushButton2.bIsPushed && this.pushRestorePreset != null)
					{
						InteractSharedSettings interactShared2 = LevelConfig.Active.interactShared;
						this.m_hReactHandler.RequestEvents(pushButton2.hGameObject, this.pushRestorePreset, 0f, false, false, flag3, false);
						pushButton2.hSelectableObject.RequestAdditiveAmbience(0f, this.pushRestorePreset.GetShortestDelay(), interactShared2.puzzleViewAntilightFadeTime);
						flag3 = true;
					}
				}
			}
		}
	}

	// Token: 0x04001129 RID: 4393
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x0400112A RID: 4394
	[HideInInspector]
	public GameObject[] sculpturesInScene = new GameObject[10];

	// Token: 0x0400112B RID: 4395
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x0400112C RID: 4396
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x0400112D RID: 4397
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x0400112E RID: 4398
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x0400112F RID: 4399
	[HideInInspector]
	public SGScriptAudio solvedSound = new SGScriptAudio();

	// Token: 0x04001130 RID: 4400
	[HideInInspector]
	public float solvedPushButtonDelay;

	// Token: 0x04001131 RID: 4401
	private int m_nConfirmCount;

	// Token: 0x04001132 RID: 4402
	private int m_nCorrectCount;

	// Token: 0x04001133 RID: 4403
	private List<PBoxZoomLogic.PushButton> m_hPushButtons;

	// Token: 0x04001134 RID: 4404
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04001135 RID: 4405
	private float m_fSolvedPushButtonTimer;

	// Token: 0x04001136 RID: 4406
	private bool m_bSolvedPushButtonInProgress;

	// Token: 0x04001137 RID: 4407
	private List<SGTransitionData> m_hSceneObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x020003AB RID: 939
	protected class PushButton
	{
		// Token: 0x040027D4 RID: 10196
		public bool bIsPushed;

		// Token: 0x040027D5 RID: 10197
		public GameObject hGameObject;

		// Token: 0x040027D6 RID: 10198
		public SelectableObject hSelectableObject;
	}
}
