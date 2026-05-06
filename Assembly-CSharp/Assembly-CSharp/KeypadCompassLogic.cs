using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000127 RID: 295
[RequireComponent(typeof(PuzzleView))]
public class KeypadCompassLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E1D RID: 3613 RVA: 0x0006AF3C File Offset: 0x0006913C
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<KeypadCompassLogic.SafeBoxButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			KeypadCompassLogic.SafeBoxButton safeBoxButton = new KeypadCompassLogic.SafeBoxButton();
			safeBoxButton.hGameObject = this.pushButtons[i];
			if (safeBoxButton.hGameObject != null)
			{
				safeBoxButton.hSelectableObject = safeBoxButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(safeBoxButton);
			hSelectableObjects.Add(safeBoxButton.hSelectableObject);
		}
		this.m_hCurrentCorrectCode.AddRange(this.correctCode);
		if (this.posterInScene != null)
		{
			MeshFilter[] componentsInChildren = this.posterInScene.GetComponentsInChildren<MeshFilter>(true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				this.m_hInitialPosterSpritesInScene.Add(componentsInChildren[j].sharedMesh);
			}
		}
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x0006B025 File Offset: 0x00069225
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.Add(this.posterInScene);
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0006B034 File Offset: 0x00069234
	public override void RandomizeSolution()
	{
		this.m_hCurrentCorrectCode.Clear();
		List<int> list = new List<int>();
		List<Mesh> list2 = new List<Mesh>();
		while (this.m_hCurrentCorrectCode.Count < this.correctCode.Length)
		{
			if (list.AddUnique(global::UnityEngine.Random.Range(0, this.correctCode.Length)))
			{
				int num = list[list.Count - 1];
				this.m_hCurrentCorrectCode.Add(this.correctCode[num]);
				list2.Add(this.posterMeshSpriteCode[num]);
			}
		}
		if (this.posterInScene != null)
		{
			MeshFilter[] componentsInChildren = this.posterInScene.GetComponentsInChildren<MeshFilter>(true);
			for (int i = 0; i < this.correctCode.Length; i++)
			{
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					if (this.m_hInitialPosterSpritesInScene[j] == this.posterMeshSpriteCode[i])
					{
						componentsInChildren[j].sharedMesh = list2[i];
					}
				}
			}
		}
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x0006B128 File Offset: 0x00069328
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nCorrectCount = 0;
		this.m_nEnteredCount = 0;
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x0006B17A File Offset: 0x0006937A
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x0006B17C File Offset: 0x0006937C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x0006B180 File Offset: 0x00069380
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nCorrectCount = 0;
		this.m_nEnteredCount = 0;
		for (int i = 0; i < this.codeIndication.Length; i++)
		{
			if (this.codeIndication[i] != null)
			{
				this.codeIndication[i].SetActive(false);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x0006B1F0 File Offset: 0x000693F0
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x0006B1F8 File Offset: 0x000693F8
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_nEnteredCount == this.m_hCurrentCorrectCode.Count)
		{
			return false;
		}
		int i = 0;
		while (i < this.m_hPushButtons.Count)
		{
			KeypadCompassLogic.SafeBoxButton safeBoxButton = this.m_hPushButtons[i];
			if (!(safeBoxButton.hSelectableObject != hSelection))
			{
				if (this.m_hReactHandler.IsEventsFinished(safeBoxButton.hGameObject))
				{
					if (this.pushDownPreset != null)
					{
						this.m_hReactHandler.RequestEvents(safeBoxButton.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
					}
					if (this.m_nCorrectCount < this.m_hCurrentCorrectCode.Count && hSelection.gameObject == this.m_hCurrentCorrectCode[this.m_nCorrectCount])
					{
						this.m_nCorrectCount++;
					}
					this.m_nEnteredCount++;
					for (int j = 0; j < this.codeIndication.Length; j++)
					{
						GameObject gameObject = this.codeIndication[j];
						if (!(gameObject == null) && j < this.m_nEnteredCount && !gameObject.activeSelf)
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
				break;
			}
			else
			{
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x0006B378 File Offset: 0x00069578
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

	// Token: 0x06000E27 RID: 3623 RVA: 0x0006B3BC File Offset: 0x000695BC
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_nEnteredCount == this.m_hCurrentCorrectCode.Count)
		{
			return;
		}
		if (hSelection != null)
		{
			int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
			int num = selectedButtonIndex;
			switch (num)
			{
			case 0:
				if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
				{
					if (nInput == SGMenuNavigator.INPUTDIR.DOWN)
					{
						num = 3;
					}
				}
				else
				{
					num++;
				}
				break;
			case 1:
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.RIGHT:
					num++;
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
					num = 6;
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					num--;
					break;
				}
				break;
			case 2:
				if (nInput != SGMenuNavigator.INPUTDIR.DOWN)
				{
					if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
					{
						num--;
					}
				}
				else
				{
					num = 4;
				}
				break;
			case 3:
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					num = 0;
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					num++;
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
					num = 5;
					break;
				}
				break;
			case 4:
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					num = 2;
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
					num = 7;
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					num--;
					break;
				}
				break;
			case 5:
				if (nInput != SGMenuNavigator.INPUTDIR.UP)
				{
					if (nInput == SGMenuNavigator.INPUTDIR.RIGHT)
					{
						num++;
					}
				}
				else
				{
					num = 3;
				}
				break;
			case 6:
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					num = 1;
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					num++;
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					num--;
					break;
				}
				break;
			case 7:
				if (nInput != SGMenuNavigator.INPUTDIR.UP)
				{
					if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
					{
						num--;
					}
				}
				else
				{
					num = 4;
				}
				break;
			}
			if (num == selectedButtonIndex)
			{
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			this.m_nPrevButtonIndex = selectedButtonIndex;
			if (num != -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
				return;
			}
		}
		else
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
		}
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x0006B5BC File Offset: 0x000697BC
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_nEnteredCount == this.m_hCurrentCorrectCode.Count) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.m_nCorrectCount == this.m_hCurrentCorrectCode.Count || SGFW.IsDebugSolveRequested();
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

	// Token: 0x04000F98 RID: 3992
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[8];

	// Token: 0x04000F99 RID: 3993
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04000F9A RID: 3994
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04000F9B RID: 3995
	[HideInInspector]
	public GameObject[] codeIndication = new GameObject[4];

	// Token: 0x04000F9C RID: 3996
	[HideInInspector]
	public ReactPreset codeIndicationPreset;

	// Token: 0x04000F9D RID: 3997
	[HideInInspector]
	public GameObject posterInScene;

	// Token: 0x04000F9E RID: 3998
	[HideInInspector]
	public Mesh[] posterMeshSpriteCode = new Mesh[4];

	// Token: 0x04000F9F RID: 3999
	private int m_nCorrectCount;

	// Token: 0x04000FA0 RID: 4000
	private int m_nEnteredCount;

	// Token: 0x04000FA1 RID: 4001
	private int m_nPrevButtonIndex = -1;

	// Token: 0x04000FA2 RID: 4002
	private List<KeypadCompassLogic.SafeBoxButton> m_hPushButtons;

	// Token: 0x04000FA3 RID: 4003
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04000FA4 RID: 4004
	private List<Mesh> m_hInitialPosterSpritesInScene = new List<Mesh>();

	// Token: 0x0200037F RID: 895
	protected class SafeBoxButton
	{
		// Token: 0x0400273F RID: 10047
		public GameObject hGameObject;

		// Token: 0x04002740 RID: 10048
		public SelectableObject hSelectableObject;
	}
}
