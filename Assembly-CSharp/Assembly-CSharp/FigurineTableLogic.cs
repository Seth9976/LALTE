using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011D RID: 285
[RequireComponent(typeof(PuzzleView))]
public class FigurineTableLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D82 RID: 3458 RVA: 0x000630A8 File Offset: 0x000612A8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.solvedDelay = 0f;
		this.solvedInteract = base.GetComponent<Interact>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.tableFigurines.Count; i++)
		{
			FigurineTableLogic.TableFigurine tableFigurine = new FigurineTableLogic.TableFigurine();
			tableFigurine.hGameObject = this.tableFigurines[i];
			if (tableFigurine.hGameObject != null)
			{
				tableFigurine.hSelectableObject = tableFigurine.hGameObject.AddComponent<SelectableObject>();
				tableFigurine.hInitialTransform.CopyFromTransform(tableFigurine.hGameObject.transform);
			}
			NodeInteractFlagResponder nodeInteractFlagResponder;
			if (tableFigurine.hGameObject.TryGetComponent<NodeInteractFlagResponder>(out nodeInteractFlagResponder))
			{
				tableFigurine.sFigurineFlag = nodeInteractFlagResponder.flag;
			}
			this.m_hTableFigurines.Add(tableFigurine);
			hSelectableObjects.Add(tableFigurine.hSelectableObject);
		}
		for (int j = 0; j < this.tableFigurinesInScene.Count; j++)
		{
			FigurineTableLogic.SceneFigurine sceneFigurine = new FigurineTableLogic.SceneFigurine();
			sceneFigurine.hGameObject = this.tableFigurinesInScene[j];
			if (sceneFigurine.hGameObject != null)
			{
				sceneFigurine.hInitialTransform.CopyFromTransform(sceneFigurine.hGameObject.transform);
			}
			this.m_hSceneFigurines.Add(sceneFigurine);
		}
		if (this.openCapsuleInteract != null && this.openCapsuleInteract.hDialogs.Count == 20)
		{
			for (int k = 0; k < this.openCapsuleInteract.hDialogs.Count; k++)
			{
				if (this.openCapsuleInteract.hDialogs[k].hCutscene != null)
				{
					this.m_hInitialCapsuleCutscenes.Add(this.openCapsuleInteract.hDialogs[k].hCutscene.hAsset);
				}
			}
		}
		if (this.placeFigurineInteract != null && this.placeFigurineInteract.hDialogs.Count == 20)
		{
			for (int l = 0; l < this.placeFigurineInteract.hDialogs.Count; l++)
			{
				if (this.placeFigurineInteract.hDialogs[l].hCutscene != null)
				{
					this.m_hInitialPlaceFigurineCutscenes.Add(this.placeFigurineInteract.hDialogs[l].hCutscene.hAsset);
				}
			}
		}
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x000632F4 File Offset: 0x000614F4
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.tableFigurines);
		hNonBatchableObjects.AddRange(this.inspectFigurines);
		hNonBatchableObjects.AddRange(this.tableFigurinesInScene);
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0006331C File Offset: 0x0006151C
	public override void RandomizeSolution()
	{
		if (this.placeFigurineInteract == null || this.tableFigurines.Count != this.tableFigurinesInScene.Count || this.placeFigurineInteract.hDialogs.Count != this.tableFigurines.Count || this.figurineIdentifiers.Count != this.tableFigurines.Count)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < this.tableFigurines.Count; i++)
		{
			list.Add(i);
		}
		bool flag = false;
		while (!flag)
		{
			PuzzleViewLogicShared.GetValidatedScramble(list.Count, list, ref this.m_hRandomOrder, 2);
			flag = true;
			for (int j = 0; j < this.m_hRandomOrder.Count - 1; j++)
			{
				if (this.figurineIdentifiers[this.m_hRandomOrder[j]] == this.figurineIdentifiers[this.m_hRandomOrder[j + 1]])
				{
					flag = false;
					break;
				}
			}
		}
		List<string> list2 = new List<string>();
		InteractHandler.Instance.GetCurrentFlags(list2);
		for (int k = list2.Count - 1; k >= 0; k--)
		{
			if (!list2[k].StartsWith("FIGURINE"))
			{
				list2.RemoveAt(k);
			}
		}
		List<int> list3 = new List<int>();
		for (int l = 0; l < list2.Count; l++)
		{
			for (int m = 0; m < this.m_hRandomOrder.Count; m++)
			{
				if (list2[l].Contains(m.ToString("d02")))
				{
					list3.Add(m);
					break;
				}
			}
		}
		bool flag2 = false;
		for (int n = 0; n < list2.Count; n++)
		{
			int num = this.m_hRandomOrder[n];
			if (list3[n] != num)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			for (int num2 = 0; num2 < list3.Count; num2++)
			{
				this.m_hRandomOrder.Remove(list3[num2]);
			}
			for (int num3 = list3.Count - 1; num3 >= 0; num3--)
			{
				this.m_hRandomOrder.Insert(0, list3[num3]);
			}
		}
		for (int num4 = 0; num4 < this.tableFigurines.Count; num4++)
		{
			int num5 = this.m_hRandomOrder[num4];
			Interact.EVENT firstEventOfType = this.placeFigurineInteract.hDialogs[num4].GetFirstEventOfType(Interact.EVENT.TYPE.FlagAdd, false);
			if (firstEventOfType != null)
			{
				firstEventOfType.sFlag = this.m_hTableFigurines[num5].sFigurineFlag;
			}
			this.m_hTableFigurines[num4].hInitialTransform.CopyToTransform(this.m_hTableFigurines[num5].hGameObject.transform);
			this.m_hSceneFigurines[num4].hInitialTransform.CopyToTransform(this.m_hSceneFigurines[num5].hGameObject.transform);
		}
		if (this.showTableInteract != null && this.showTableInteract.hDialogs.Count == 2 && this.showTableInteract.hDialogs[1].hRequiredFlags.Count == 1)
		{
			this.showTableInteract.hDialogs[1].hRequiredFlags[0] = this.m_hTableFigurines[this.m_hRandomOrder[0]].sFigurineFlag;
		}
		if (this.openCapsuleInteract != null && this.m_hInitialCapsuleCutscenes.Count == 20)
		{
			for (int num6 = 0; num6 < this.openCapsuleInteract.hDialogs.Count; num6++)
			{
				if (this.openCapsuleInteract.hDialogs[num6].hCutscene != null)
				{
					this.openCapsuleInteract.hDialogs[num6].hCutscene.hAsset = this.m_hInitialCapsuleCutscenes[this.m_hRandomOrder[num6]];
				}
			}
		}
		if (this.placeFigurineInteract != null && this.m_hInitialPlaceFigurineCutscenes.Count == 20)
		{
			for (int num7 = 0; num7 < this.placeFigurineInteract.hDialogs.Count; num7++)
			{
				if (this.placeFigurineInteract.hDialogs[num7].hCutscene != null)
				{
					this.placeFigurineInteract.hDialogs[num7].hCutscene.hAsset = this.m_hInitialPlaceFigurineCutscenes[this.m_hRandomOrder[num7]];
				}
			}
		}
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x00063797 File Offset: 0x00061997
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0006379F File Offset: 0x0006199F
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x000637A1 File Offset: 0x000619A1
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x000637A4 File Offset: 0x000619A4
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nCurrentSelection = 0;
		this.m_bInspectRequested = false;
		int num = this.m_hRandomOrder[this.m_nCurrentSelection];
		this.m_hPuzzleView.RequestSelection(this.m_hTableFigurines[num].hSelectableObject, true, true);
		if (this.selectFigurinePresets.Count > 0 && this.selectFigurinePresets[0] != null)
		{
			this.m_hReactHandler.RequestEvents(this.m_hTableFigurines[num].hGameObject, this.selectFigurinePresets[0], this.selectFigurinePresets[0].GetTotalDuration(), false, false, true, false);
		}
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x00063854 File Offset: 0x00061A54
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x0006385C File Offset: 0x00061A5C
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bInspectRequested)
		{
			return false;
		}
		if (this.GetSelectedFigurineIndex(hSelection.gameObject) != -1)
		{
			this.m_bInspectRequested = true;
		}
		return this.m_bInspectRequested;
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x000638A8 File Offset: 0x00061AA8
	private int GetSelectedFigurineIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.tableFigurines.Count; i++)
		{
			if (this.tableFigurines[i] != null && this.tableFigurines[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x000638F8 File Offset: 0x00061AF8
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bInspectRequested)
		{
			return;
		}
		if (hSelection != null)
		{
			int num = this.m_hRandomOrder.IndexOf(this.GetSelectedFigurineIndex(hSelection.gameObject));
			int num2 = num;
			int num3 = num2 / 5;
			int num4 = num2 % 5;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num3 > 0)
				{
					num2 -= 5;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num4 < 4)
				{
					num2++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num3 < 3)
				{
					num2 += 5;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num4 > 0)
				{
					num2--;
				}
				break;
			}
			if (num2 != num && this.m_hTableFigurines[this.m_hRandomOrder[num2]].hGameObject.activeInHierarchy)
			{
				if (this.m_nCurrentSelection != -1 && this.deselectFigurinePresets.Count > 0)
				{
					int num5 = this.m_hRandomOrder[this.m_nCurrentSelection];
					int num6 = global::UnityEngine.Random.Range(0, this.deselectFigurinePresets.Count);
					if (this.deselectFigurinePresets[num6] != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hTableFigurines[num5].hGameObject, this.deselectFigurinePresets[num6], 0f, false, false, false, false);
					}
				}
				this.m_hPuzzleView.RequestSelection(this.m_hTableFigurines[this.m_hRandomOrder[num2]].hSelectableObject, false, false);
				if (this.selectFigurinePresets.Count > 0)
				{
					int num7 = global::UnityEngine.Random.Range(0, this.selectFigurinePresets.Count);
					if (this.selectFigurinePresets[num7] != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hTableFigurines[this.m_hRandomOrder[num2]].hGameObject, this.selectFigurinePresets[num7], 0f, false, false, false, false);
					}
				}
				this.m_nCurrentSelection = num2;
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x00063B18 File Offset: 0x00061D18
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && !this.m_bSolved && !this.m_bFailed && this.m_bInspectRequested)
		{
			this.m_bSolved = true;
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (this.m_bSolved && this.m_nCurrentSelection >= 0 && this.m_nCurrentSelection < this.inspectFigurines.Count)
			{
				for (int i = 0; i < this.inspectFigurines.Count; i++)
				{
					if (this.inspectFigurines[i] != null)
					{
						this.inspectFigurines[i].SetActive(i == this.m_hRandomOrder[this.m_nCurrentSelection]);
					}
				}
			}
		}
	}

	// Token: 0x04000EE2 RID: 3810
	[HideInInspector]
	public List<FigurineTableLogic.FIGURINEID> figurineIdentifiers = new List<FigurineTableLogic.FIGURINEID>();

	// Token: 0x04000EE3 RID: 3811
	[HideInInspector]
	public List<GameObject> tableFigurines = new List<GameObject>();

	// Token: 0x04000EE4 RID: 3812
	[HideInInspector]
	public List<GameObject> inspectFigurines = new List<GameObject>();

	// Token: 0x04000EE5 RID: 3813
	[HideInInspector]
	public List<ReactPreset> selectFigurinePresets = new List<ReactPreset>();

	// Token: 0x04000EE6 RID: 3814
	[HideInInspector]
	public List<ReactPreset> deselectFigurinePresets = new List<ReactPreset>();

	// Token: 0x04000EE7 RID: 3815
	[HideInInspector]
	public Interact showTableInteract;

	// Token: 0x04000EE8 RID: 3816
	[HideInInspector]
	public Interact openCapsuleInteract;

	// Token: 0x04000EE9 RID: 3817
	[HideInInspector]
	public Interact placeFigurineInteract;

	// Token: 0x04000EEA RID: 3818
	[HideInInspector]
	public List<GameObject> tableFigurinesInScene = new List<GameObject>();

	// Token: 0x04000EEB RID: 3819
	private int m_nCurrentSelection = -1;

	// Token: 0x04000EEC RID: 3820
	private bool m_bInspectRequested;

	// Token: 0x04000EED RID: 3821
	private List<FigurineTableLogic.TableFigurine> m_hTableFigurines = new List<FigurineTableLogic.TableFigurine>(20);

	// Token: 0x04000EEE RID: 3822
	private List<FigurineTableLogic.SceneFigurine> m_hSceneFigurines = new List<FigurineTableLogic.SceneFigurine>(20);

	// Token: 0x04000EEF RID: 3823
	private List<CutsceneAsset> m_hInitialCapsuleCutscenes = new List<CutsceneAsset>(20);

	// Token: 0x04000EF0 RID: 3824
	private List<CutsceneAsset> m_hInitialPlaceFigurineCutscenes = new List<CutsceneAsset>(20);

	// Token: 0x04000EF1 RID: 3825
	private List<int> m_hRandomOrder = new List<int>();

	// Token: 0x02000369 RID: 873
	public enum FIGURINEID
	{
		// Token: 0x040026E4 RID: 9956
		KosmoSpin,
		// Token: 0x040026E5 RID: 9957
		BumpyRoad,
		// Token: 0x040026E6 RID: 9958
		BeatSneakBandit,
		// Token: 0x040026E7 RID: 9959
		YearWalk,
		// Token: 0x040026E8 RID: 9960
		DEVICE6,
		// Token: 0x040026E9 RID: 9961
		SailorsDream,
		// Token: 0x040026EA RID: 9962
		SPLIT,
		// Token: 0x040026EB RID: 9963
		Sayonara,
		// Token: 0x040026EC RID: 9964
		DecemberMachine
	}

	// Token: 0x0200036A RID: 874
	protected class TableFigurine
	{
		// Token: 0x040026ED RID: 9965
		public string sFigurineFlag = string.Empty;

		// Token: 0x040026EE RID: 9966
		public GameObject hGameObject;

		// Token: 0x040026EF RID: 9967
		public SelectableObject hSelectableObject;

		// Token: 0x040026F0 RID: 9968
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}

	// Token: 0x0200036B RID: 875
	protected class SceneFigurine
	{
		// Token: 0x040026F1 RID: 9969
		public GameObject hGameObject;

		// Token: 0x040026F2 RID: 9970
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}
}
