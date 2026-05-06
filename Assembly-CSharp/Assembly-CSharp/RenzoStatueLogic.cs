using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000142 RID: 322
[RequireComponent(typeof(PuzzleView))]
public class RenzoStatueLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FA3 RID: 4003 RVA: 0x0007D3F8 File Offset: 0x0007B5F8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<RenzoStatueLogic.PushButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			RenzoStatueLogic.PushButton pushButton = new RenzoStatueLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[i];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
		this.m_hCorrectCode = new List<int> { 4, 5, 2, 7, 0 };
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x0007D4C4 File Offset: 0x0007B6C4
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		for (int i = 0; i < this.statueHintsInScene.Count; i++)
		{
			if (this.statueHintsInScene[i] != null)
			{
				hNonBatchableObjects.Add(this.statueHintsInScene[i].gameObject);
			}
		}
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x0007D514 File Offset: 0x0007B714
	public override void RandomizeSolution()
	{
		List<int> list = new List<int> { 0, 1, 2, 3, 4, -1, -1, -1, -1 };
		list.Shuffle<int>();
		for (int i = 0; i < this.statueHintsInScene.Count; i++)
		{
			if (this.statueHintsInScene[i] != null)
			{
				if (list[i] != -1)
				{
					this.statueHintsInScene[i].sharedMesh = this.possibleMeshes[list[i]];
				}
				else
				{
					this.statueHintsInScene[i].sharedMesh = null;
				}
			}
		}
		this.m_hCorrectCode.Clear();
		for (int j = 0; j < 5; j++)
		{
			this.m_hCorrectCode.Add(list.IndexOf(j));
		}
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x0007D600 File Offset: 0x0007B800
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

	// Token: 0x06000FA7 RID: 4007 RVA: 0x0007D64F File Offset: 0x0007B84F
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x0007D651 File Offset: 0x0007B851
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x0007D654 File Offset: 0x0007B854
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_hEnteredCode.Clear();
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x0007D6C1 File Offset: 0x0007B8C1
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x0007D6CC File Offset: 0x0007B8CC
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hEnteredCode.Count == this.m_hCorrectCode.Count)
		{
			return false;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
		if (selectedButtonIndex != -1)
		{
			RenzoStatueLogic.PushButton pushButton = this.m_hPushButtons[selectedButtonIndex];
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

	// Token: 0x06000FAC RID: 4012 RVA: 0x0007D7FC File Offset: 0x0007B9FC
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

	// Token: 0x06000FAD RID: 4013 RVA: 0x0007D840 File Offset: 0x0007BA40
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_hEnteredCode.Count == this.m_hCorrectCode.Count)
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
		int num2 = num / 3;
		int num3 = num % 3;
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			if (num2 > 0)
			{
				num -= 3;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			if (num3 < 2)
			{
				num++;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			if (num2 < 2)
			{
				num += 3;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			if (num3 > 0)
			{
				num--;
			}
			break;
		}
		if (num != selectedButtonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x0007D950 File Offset: 0x0007BB50
	private bool IsCorrectCode()
	{
		bool flag = this.m_hCorrectCode.Count > 0 && this.m_hEnteredCode.Count == this.m_hCorrectCode.Count;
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

	// Token: 0x06000FAF RID: 4015 RVA: 0x0007D9C0 File Offset: 0x0007BBC0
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

	// Token: 0x040011B3 RID: 4531
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[9];

	// Token: 0x040011B4 RID: 4532
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x040011B5 RID: 4533
	[HideInInspector]
	public GameObject[] codeIndication = new GameObject[5];

	// Token: 0x040011B6 RID: 4534
	[HideInInspector]
	public ReactPreset codeIndicationPreset;

	// Token: 0x040011B7 RID: 4535
	[HideInInspector]
	public List<MeshFilter> statueHintsInScene = new List<MeshFilter>();

	// Token: 0x040011B8 RID: 4536
	[HideInInspector]
	public List<Mesh> possibleMeshes = new List<Mesh>();

	// Token: 0x040011B9 RID: 4537
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x040011BA RID: 4538
	private List<int> m_hEnteredCode = new List<int>();

	// Token: 0x040011BB RID: 4539
	private List<RenzoStatueLogic.PushButton> m_hPushButtons;

	// Token: 0x020003B7 RID: 951
	protected class PushButton
	{
		// Token: 0x0400280A RID: 10250
		public GameObject hGameObject;

		// Token: 0x0400280B RID: 10251
		public SelectableObject hSelectableObject;
	}
}
