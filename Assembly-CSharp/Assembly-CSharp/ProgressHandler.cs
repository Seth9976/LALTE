using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

// Token: 0x02000174 RID: 372
public class ProgressHandler
{
	// Token: 0x1700004D RID: 77
	// (get) Token: 0x06001290 RID: 4752 RVA: 0x0009E0E8 File Offset: 0x0009C2E8
	public static ProgressHandler Instance
	{
		get
		{
			if (ProgressHandler.l_hInstance == null)
			{
				ProgressHandler.l_hInstance = new ProgressHandler();
			}
			return ProgressHandler.l_hInstance;
		}
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x0009E100 File Offset: 0x0009C300
	public bool IsRecalculatePending()
	{
		return this.m_bRecalculatePending;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x0009E108 File Offset: 0x0009C308
	public void Init(Scene hScene)
	{
		List<RoomParent> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<RoomParent>(hScene, false);
		for (int i = 0; i < sceneObjectsOfType.Count; i++)
		{
			RoomParent roomParent = sceneObjectsOfType[i];
			if (roomParent.includeInProgress)
			{
				this.m_hProgressRooms.Add(roomParent);
				RoomParent roomParent2 = roomParent;
				roomParent2.OnRoomVisitedStateChange = (Action<RoomParent, bool>)Delegate.Combine(roomParent2.OnRoomVisitedStateChange, new Action<RoomParent, bool>(this.OnRoomVisitedStateChange));
			}
		}
		if (WordInputLogic.IsInitiated)
		{
			this.m_nIncludedPuzzles += WordInputLogic.Instance.solutionWords.Count;
			for (int j = 0; j < WordInputLogic.Instance.solutionWords.Count; j++)
			{
				Interact solvedInteract = WordInputLogic.Instance.solutionWords[j].solvedInteract;
				if (solvedInteract != null && this.m_hProgressInteracts.AddUnique(solvedInteract))
				{
					Interact interact = solvedInteract;
					interact.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
			}
		}
		if (QuizInputLogic.IsInitiated && QuizInputLogic.Instance.solvedInteract != null)
		{
			this.m_nIncludedPuzzles += QuizInputLogic.Instance.quizKeepers.Count;
			Interact solvedInteract2 = QuizInputLogic.Instance.solvedInteract;
			solvedInteract2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(solvedInteract2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			Interact minotaurSolvedInteract = QuizInputLogic.Instance.minotaurSolvedInteract;
			if (minotaurSolvedInteract != null && this.m_hProgressInteracts.AddUnique(minotaurSolvedInteract))
			{
				this.m_nIncludedPuzzles++;
				Interact interact2 = minotaurSolvedInteract;
				interact2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			}
		}
		if (MazeManLogic.IsInitiated)
		{
			this.m_nIncludedPuzzles += MazeManLogic.Instance.observationScenarios.Count;
			Interact observationSuccessInteract = MazeManLogic.Instance.observationSuccessInteract;
			observationSuccessInteract.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(observationSuccessInteract.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
		SuperComputerLogic firstSceneObjectOfType = SGHelpers.GetFirstSceneObjectOfType<SuperComputerLogic>(hScene, true);
		if (firstSceneObjectOfType != null)
		{
			this.m_hSuperComputerSolvedInteract = firstSceneObjectOfType.solvedInteract;
		}
		BrickViewInScenePuzzle firstSceneObjectOfType2 = SGHelpers.GetFirstSceneObjectOfType<BrickViewInScenePuzzle>(hScene, true);
		if (firstSceneObjectOfType2 != null && firstSceneObjectOfType2.solvedInteract != null && this.m_hProgressInteracts.AddUnique(firstSceneObjectOfType2.solvedInteract))
		{
			this.m_nIncludedPuzzles++;
			Interact solvedInteract3 = firstSceneObjectOfType2.solvedInteract;
			solvedInteract3.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(solvedInteract3.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
		EndingInputLogic firstSceneObjectOfType3 = SGHelpers.GetFirstSceneObjectOfType<EndingInputLogic>(hScene, true);
		if (firstSceneObjectOfType3 != null)
		{
			for (int k = 0; k < firstSceneObjectOfType3.successInteracts.Count; k++)
			{
				Interact interact3 = firstSceneObjectOfType3.successInteracts[k];
				if (interact3 != null && this.m_hProgressInteracts.AddUnique(interact3))
				{
					this.m_nIncludedPuzzles++;
					Interact interact4 = interact3;
					interact4.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact4.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
			}
		}
		List<IConsoleIssue> sceneObjectsOfType2 = SGHelpers.GetSceneObjectsOfType<IConsoleIssue>(hScene, true);
		for (int l = 0; l < sceneObjectsOfType2.Count; l++)
		{
			IConsoleIssue consoleIssue = sceneObjectsOfType2[l];
			if (!(consoleIssue.GetCrashInteract() == null) && this.m_hProgressInteracts.AddUnique(consoleIssue.GetCrashInteract()))
			{
				this.m_nIncludedPuzzles++;
				Interact crashInteract = consoleIssue.GetCrashInteract();
				crashInteract.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(crashInteract.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			}
		}
		List<CrystalBallLogic> sceneObjectsOfType3 = SGHelpers.GetSceneObjectsOfType<CrystalBallLogic>(hScene, true);
		List<SequencePuzzleLogic> sceneObjectsOfType4 = SGHelpers.GetSceneObjectsOfType<SequencePuzzleLogic>(hScene, true);
		List<PuzzleViewLogicShared> sceneObjectsOfType5 = SGHelpers.GetSceneObjectsOfType<PuzzleViewLogicShared>(hScene, true);
		for (int m = 0; m < sceneObjectsOfType3.Count; m++)
		{
			CrystalBallLogic crystalBallLogic = sceneObjectsOfType3[m];
			if (crystalBallLogic.includeInProgress)
			{
				if (crystalBallLogic.solvedInteract != null && this.m_hProgressInteracts.AddUnique(crystalBallLogic.solvedInteract))
				{
					this.m_nIncludedPuzzles++;
					Interact solvedInteract4 = crystalBallLogic.solvedInteract;
					solvedInteract4.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(solvedInteract4.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
				if (crystalBallLogic.cavePaintingSolved != null && this.m_hProgressInteracts.AddUnique(crystalBallLogic.cavePaintingSolved))
				{
					this.m_nIncludedPuzzles++;
					Interact cavePaintingSolved = crystalBallLogic.cavePaintingSolved;
					cavePaintingSolved.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(cavePaintingSolved.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
			}
		}
		for (int n = 0; n < sceneObjectsOfType4.Count; n++)
		{
			SequencePuzzleLogic sequencePuzzleLogic = sceneObjectsOfType4[n];
			if (sequencePuzzleLogic.includeInProgress && !(sequencePuzzleLogic.solvedInteract == null) && this.m_hProgressInteracts.AddUnique(sequencePuzzleLogic.solvedInteract))
			{
				this.m_nIncludedPuzzles++;
				Interact solvedInteract5 = sequencePuzzleLogic.solvedInteract;
				solvedInteract5.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(solvedInteract5.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			}
		}
		for (int num = 0; num < sceneObjectsOfType5.Count; num++)
		{
			PuzzleViewLogicShared puzzleViewLogicShared = sceneObjectsOfType5[num];
			if (puzzleViewLogicShared.includeInProgress)
			{
				Interact interact5 = puzzleViewLogicShared.solvedInteract;
				if (interact5 == null)
				{
					ElevatorPanel elevatorPanel = puzzleViewLogicShared as ElevatorPanel;
					if (elevatorPanel != null)
					{
						interact5 = elevatorPanel.secretDoorInteract;
					}
				}
				if (interact5 != null && this.m_hProgressInteracts.AddUnique(interact5))
				{
					this.m_nIncludedPuzzles++;
					if (interact5 == this.m_hSuperComputerSolvedInteract)
					{
						this.m_nIncludedPuzzles += 10;
					}
					Interact interact6 = interact5;
					interact6.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact6.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
			}
		}
		if (ContemplateLogic.IsInitiated)
		{
			this.m_nIncludedMemories = ContemplateLogic.Instance.GetTotalMemories();
		}
		this.m_nIncludedMiscInteractsAndFlags = 10;
		if (ContemplateLogic.IsInitiated)
		{
			Interact byteSeyesInScene = ContemplateLogic.Instance.byteSeyesInScene;
			if (byteSeyesInScene != null && this.m_hMiscInteracts.AddUnique(byteSeyesInScene))
			{
				Interact interact7 = byteSeyesInScene;
				interact7.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact7.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				this.m_nIncludedMiscInteractsAndFlags++;
			}
		}
		if (QuizInputLogic.IsInitiated)
		{
			for (int num2 = 0; num2 < QuizInputLogic.Instance.renateGhostWithKeys.Count; num2++)
			{
				Interact interact8 = QuizInputLogic.Instance.renateGhostWithKeys[num2];
				if (interact8 != null && this.m_hMiscInteracts.AddUnique(interact8))
				{
					Interact interact9 = interact8;
					interact9.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact9.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
					this.m_nIncludedMiscInteractsAndFlags++;
				}
			}
			for (int num3 = 0; num3 < QuizInputLogic.Instance.graveStoneSlabPickups.Count; num3++)
			{
				Interact interact10 = QuizInputLogic.Instance.graveStoneSlabPickups[num3];
				if (interact10 != null && this.m_hMiscInteracts.AddUnique(interact10))
				{
					Interact interact11 = interact10;
					interact11.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact11.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
					this.m_nIncludedMiscInteractsAndFlags++;
				}
			}
		}
		this.RecalculateProgress(true);
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x0009E874 File Offset: 0x0009CA74
	public void RecalculateProgress(bool bInstant = false)
	{
		if (!bInstant)
		{
			this.m_bRecalculatePending = true;
			return;
		}
		InteractHandler instance = InteractHandler.Instance;
		this.m_nRoomsVisited = 0;
		this.m_nPuzzlesSolved = 0;
		this.m_nMemoriesUnlocked = 0;
		this.m_nMiscInteractsAndFlagsUnlocked = 0;
		int i = 0;
		int count = this.m_hProgressRooms.Count;
		while (i < count)
		{
			if (this.m_hProgressRooms[i].HasVisitedRoom())
			{
				this.m_nRoomsVisited++;
			}
			i++;
		}
		for (int j = 0; j < this.m_hProgressInteracts.Count; j++)
		{
			if (this.m_hProgressInteracts[j].HasBeenShown())
			{
				this.m_nPuzzlesSolved++;
				if (this.m_hProgressInteracts[j] == this.m_hSuperComputerSolvedInteract)
				{
					this.m_nPuzzlesSolved += 10;
				}
			}
		}
		if (QuizInputLogic.IsInitiated)
		{
			QuizInputLogic instance2 = QuizInputLogic.Instance;
			int k = 0;
			int count2 = instance2.quizKeepers.Count;
			while (k < count2)
			{
				if (instance.HasFlag(instance2.quizKeepers[k].solvedFlag))
				{
					this.m_nPuzzlesSolved++;
				}
				k++;
			}
		}
		if (MazeManLogic.IsInitiated)
		{
			this.m_nPuzzlesSolved += MazeManLogic.Instance.GetCollectedScriptPageCount();
		}
		if (ContemplateLogic.IsInitiated)
		{
			int num;
			ContemplateLogic.Instance.GetProgressState(out num);
			this.m_nMemoriesUnlocked = num;
		}
		if (instance.HasFlag("CONFESSIONALSOLVED"))
		{
			this.m_nMiscInteractsAndFlagsUnlocked++;
		}
		int l = 0;
		int num2 = ProgressHandler.l_hScriptGivenProgressFlags.Length;
		while (l < num2)
		{
			if (instance.HasFlag(ProgressHandler.l_hScriptGivenProgressFlags[l]))
			{
				this.m_nMiscInteractsAndFlagsUnlocked++;
			}
			l++;
		}
		for (int m = 0; m < this.m_hMiscInteracts.Count; m++)
		{
			if (this.m_hMiscInteracts[m].HasBeenShown())
			{
				this.m_nMiscInteractsAndFlagsUnlocked++;
			}
		}
		this.m_fProgressInterpolator = this.CalculateProgressInterpolator();
		this.m_bRecalculatePending = false;
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0009EA77 File Offset: 0x0009CC77
	public float GetProgressForSaveSlot()
	{
		if (this.m_bRecalculatePending)
		{
			this.RecalculateProgress(true);
		}
		if (this.m_fProgressInterpolator >= 1f)
		{
			return 100f;
		}
		return this.m_fProgressInterpolator * 100f;
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x0009EAA8 File Offset: 0x0009CCA8
	public string GetProgressAsString()
	{
		if (this.m_bRecalculatePending)
		{
			this.RecalculateProgress(true);
		}
		int currentProgress = this.GetCurrentProgress();
		if (currentProgress != this.m_nLastCachedProgressPercent)
		{
			if (this.m_fProgressInterpolator < 1f)
			{
				this.m_sProgressInPercent = string.Format("{0}%", (this.m_fProgressInterpolator * 100f).ToString("f1"));
			}
			else
			{
				this.m_sProgressInPercent = "100%";
			}
			this.m_nLastCachedProgressPercent = currentProgress;
		}
		return this.m_sProgressInPercent;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x0009EB24 File Offset: 0x0009CD24
	public float GetProgressInterpolator()
	{
		return this.m_fProgressInterpolator;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0009EB2C File Offset: 0x0009CD2C
	private int GetCurrentProgress()
	{
		return this.m_nRoomsVisited + this.m_nPuzzlesSolved + this.m_nMemoriesUnlocked + this.m_nMiscInteractsAndFlagsUnlocked;
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x0009EB4C File Offset: 0x0009CD4C
	private float CalculateProgressInterpolator()
	{
		float num = 0f;
		int currentProgress = this.GetCurrentProgress();
		int num2 = this.m_hProgressRooms.Count + this.m_nIncludedPuzzles + this.m_nIncludedMemories + this.m_nIncludedMiscInteractsAndFlags;
		if (num2 > 0)
		{
			if (currentProgress == num2)
			{
				num = 1f;
			}
			else
			{
				num = (float)currentProgress / (float)num2;
			}
		}
		return num;
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x0009EBA0 File Offset: 0x0009CDA0
	public void GetProgressBreakdown(out int nRoomsVisited, out int nIncludedRooms, out int nPuzzlesSolved, out int nIncludedPuzzles, out int nMemoriesUnlocked, out int nIncludedMemories, out int nMiscUnlocked, out int nIncludedMisc)
	{
		nRoomsVisited = this.m_nRoomsVisited;
		nIncludedRooms = this.m_hProgressRooms.Count;
		nPuzzlesSolved = this.m_nPuzzlesSolved;
		nIncludedPuzzles = this.m_nIncludedPuzzles;
		nMemoriesUnlocked = this.m_nMemoriesUnlocked;
		nIncludedMemories = this.m_nIncludedMemories;
		nMiscUnlocked = this.m_nMiscInteractsAndFlagsUnlocked;
		nIncludedMisc = this.m_nIncludedMiscInteractsAndFlags;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x0009EBF8 File Offset: 0x0009CDF8
	private void OnInteractComplete(Interact hInteract)
	{
		if (this.m_hProgressInteracts.Contains(hInteract) || this.m_hMiscInteracts.Contains(hInteract) || (QuizInputLogic.IsInitiated && hInteract == QuizInputLogic.Instance.solvedInteract) || (MazeManLogic.IsInitiated && hInteract == MazeManLogic.Instance.observationSuccessInteract))
		{
			this.RecalculateProgress(false);
		}
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x0009EC5A File Offset: 0x0009CE5A
	private void OnRoomVisitedStateChange(RoomParent hRoom, bool bHasVisitedRoom)
	{
		this.RecalculateProgress(false);
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x0009EC63 File Offset: 0x0009CE63
	public void OnMemoryStateChange(PhotographicMemoryItem hMemory, bool bRemembered)
	{
		this.RecalculateProgress(false);
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0009EC6C File Offset: 0x0009CE6C
	public void UpdatePendingProgress()
	{
		if (this.m_bRecalculatePending)
		{
			this.RecalculateProgress(true);
		}
	}

	// Token: 0x04001662 RID: 5730
	private static readonly string[] l_hScriptGivenProgressFlags = new string[] { "SCRIPTGIVEN_01", "SCRIPTGIVEN_02", "SCRIPTGIVEN_03", "SCRIPTGIVEN_04", "SCRIPTGIVEN_05", "SCRIPTGIVEN_06", "SCRIPTGIVEN_07", "SCRIPTGIVEN_08", "SCRIPTGIVEN_09" };

	// Token: 0x04001663 RID: 5731
	private static ProgressHandler l_hInstance;

	// Token: 0x04001664 RID: 5732
	private int m_nRoomsVisited;

	// Token: 0x04001665 RID: 5733
	private int m_nPuzzlesSolved;

	// Token: 0x04001666 RID: 5734
	private int m_nIncludedPuzzles;

	// Token: 0x04001667 RID: 5735
	private int m_nMemoriesUnlocked;

	// Token: 0x04001668 RID: 5736
	private int m_nIncludedMemories;

	// Token: 0x04001669 RID: 5737
	private int m_nMiscInteractsAndFlagsUnlocked;

	// Token: 0x0400166A RID: 5738
	private int m_nIncludedMiscInteractsAndFlags;

	// Token: 0x0400166B RID: 5739
	private bool m_bRecalculatePending;

	// Token: 0x0400166C RID: 5740
	private int m_nLastCachedProgressPercent = -1;

	// Token: 0x0400166D RID: 5741
	private float m_fProgressInterpolator;

	// Token: 0x0400166E RID: 5742
	private string m_sProgressInPercent = string.Empty;

	// Token: 0x0400166F RID: 5743
	private List<RoomParent> m_hProgressRooms = new List<RoomParent>();

	// Token: 0x04001670 RID: 5744
	private List<Interact> m_hProgressInteracts = new List<Interact>();

	// Token: 0x04001671 RID: 5745
	private List<Interact> m_hMiscInteracts = new List<Interact>();

	// Token: 0x04001672 RID: 5746
	private Interact m_hSuperComputerSolvedInteract;
}
