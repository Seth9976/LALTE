using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000132 RID: 306
[RequireComponent(typeof(PuzzleView))]
public class PBoxKeypadLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EBA RID: 3770 RVA: 0x00073304 File Offset: 0x00071504
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxKeypadLogic.PushButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			PBoxKeypadLogic.PushButton pushButton = new PBoxKeypadLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[i];
			if (pushButton.hGameObject != null)
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(pushButton.hGameObject.transform);
				this.m_hButtonInitialTransforms.Add(sgtransitionData);
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hRandomIndices.Add(i);
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
		for (int j = 0; j < this.objectsInScene.Length; j++)
		{
			if (!(this.objectsInScene[j] == null))
			{
				SGTransitionData sgtransitionData2 = new SGTransitionData();
				sgtransitionData2.CopyFromTransform(this.objectsInScene[j].transform);
				this.m_hSceneObjectInitialTransforms.Add(sgtransitionData2);
			}
		}
		this.m_hCorrectCode.Clear();
		for (int k = 0; k < this.correctCode.Length; k++)
		{
			this.m_hCorrectCode.Add((int)(this.correctCode[k] - '0'));
		}
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0007345D File Offset: 0x0007165D
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.objectsInScene);
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x0007346C File Offset: 0x0007166C
	public override void RandomizeSolution()
	{
		if (!this.randomizeButtons)
		{
			return;
		}
		this.m_hRandomIndices.Clear();
		while (this.m_hRandomIndices.Count < this.pushButtons.Length)
		{
			this.m_hRandomIndices.AddUnique(global::UnityEngine.Random.Range(0, this.pushButtons.Length));
		}
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			this.m_hButtonInitialTransforms[i].CopyToTransform(this.pushButtons[this.m_hRandomIndices[i]].transform);
		}
		if (this.m_hSceneObjectInitialTransforms.Count == this.pushButtons.Length)
		{
			for (int j = 0; j < this.objectsInScene.Length; j++)
			{
				this.m_hSceneObjectInitialTransforms[j].CopyToTransform(this.objectsInScene[this.m_hRandomIndices[j]].transform);
			}
		}
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x0007354C File Offset: 0x0007174C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hEnteredCode.Clear();
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0007359B File Offset: 0x0007179B
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x0007359D File Offset: 0x0007179D
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x000735A0 File Offset: 0x000717A0
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_hEnteredCode.Clear();
		this.m_nLastButtonIndex = this.m_hRandomIndices[1];
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[this.m_nLastButtonIndex].hSelectableObject, true, true);
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x00073624 File Offset: 0x00071824
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0007362C File Offset: 0x0007182C
	public override SelectableObject GetLookAtSelection()
	{
		SelectableObject currentSelection = this.m_hPuzzleView.GetCurrentSelection();
		if (currentSelection != null)
		{
			return currentSelection;
		}
		return this.m_hPushButtons[this.m_nLastButtonIndex].hSelectableObject;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00073668 File Offset: 0x00071868
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hEnteredCode.Count == this.m_hCorrectCode.Count)
		{
			return false;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
		if (selectedButtonIndex != -1)
		{
			PBoxKeypadLogic.PushButton pushButton = this.m_hPushButtons[selectedButtonIndex];
			if (this.m_hReactHandler.IsEventsFinished(pushButton.hGameObject))
			{
				if (this.pushDownPreset != null)
				{
					this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
				}
				this.m_hEnteredCode.Add(selectedButtonIndex);
				for (int i = 0; i < this.codeIndication.Length; i++)
				{
					GameObject gameObject = this.codeIndication[i];
					if (gameObject != null && !gameObject.activeSelf && i < this.m_hEnteredCode.Count)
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
		}
		return false;
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00073798 File Offset: 0x00071998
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

	// Token: 0x06000EC5 RID: 3781 RVA: 0x000737DC File Offset: 0x000719DC
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_hEnteredCode.Count == this.m_hCorrectCode.Count)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[this.m_hRandomIndices[0]].hSelectableObject, false, false);
			return;
		}
		int num = this.m_hRandomIndices.IndexOf(this.GetSelectedButtonIndex(hSelection.gameObject));
		int num2 = num;
		if (num2 > 0)
		{
			int num3 = (num2 - 1) / 3;
			int num4 = (num2 - 1) % 3;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num3 > 0)
				{
					num2 -= 3;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num4 < 2)
				{
					num2++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num3 < 2)
				{
					num2 += 3;
				}
				else
				{
					num2 = 0;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num4 > 0)
				{
					num2--;
				}
				break;
			}
		}
		else if (nInput == SGMenuNavigator.INPUTDIR.UP)
		{
			num2 = 8;
		}
		if (num2 != num)
		{
			this.m_nLastButtonIndex = num2;
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[this.m_hRandomIndices[num2]].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00073928 File Offset: 0x00071B28
	private bool IsCorrectCode()
	{
		bool flag = this.m_hEnteredCode.Count == this.m_hCorrectCode.Count;
		if (flag)
		{
			for (int i = 0; i < this.m_hEnteredCode.Count; i++)
			{
				if (this.m_hEnteredCode[i] != this.m_hCorrectCode[i])
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x00073984 File Offset: 0x00071B84
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_hEnteredCode.Count == this.m_hCorrectCode.Count) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.IsCorrectCode() || SGFW.IsDebugSolveRequested();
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

	// Token: 0x0400107B RID: 4219
	[HideInInspector]
	public string correctCode = "1234";

	// Token: 0x0400107C RID: 4220
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x0400107D RID: 4221
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x0400107E RID: 4222
	[HideInInspector]
	public bool randomizeButtons;

	// Token: 0x0400107F RID: 4223
	[HideInInspector]
	public GameObject[] objectsInScene = new GameObject[10];

	// Token: 0x04001080 RID: 4224
	[HideInInspector]
	public GameObject[] codeIndication = new GameObject[4];

	// Token: 0x04001081 RID: 4225
	[HideInInspector]
	public ReactPreset codeIndicationPreset;

	// Token: 0x04001082 RID: 4226
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x04001083 RID: 4227
	private List<int> m_hEnteredCode = new List<int>();

	// Token: 0x04001084 RID: 4228
	private int m_nLastButtonIndex = -1;

	// Token: 0x04001085 RID: 4229
	private List<PBoxKeypadLogic.PushButton> m_hPushButtons;

	// Token: 0x04001086 RID: 4230
	private List<int> m_hRandomIndices = new List<int>();

	// Token: 0x04001087 RID: 4231
	private List<SGTransitionData> m_hButtonInitialTransforms = new List<SGTransitionData>();

	// Token: 0x04001088 RID: 4232
	private List<SGTransitionData> m_hSceneObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x02000399 RID: 921
	protected class PushButton
	{
		// Token: 0x0400279F RID: 10143
		public GameObject hGameObject;

		// Token: 0x040027A0 RID: 10144
		public SelectableObject hSelectableObject;
	}
}
