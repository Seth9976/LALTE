using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000141 RID: 321
public class PuzzleViewLogicShared : MonoBehaviour
{
	// Token: 0x06000F93 RID: 3987 RVA: 0x0007D039 File Offset: 0x0007B239
	protected virtual bool WantsControllerAudio()
	{
		return true;
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x0007D03C File Offset: 0x0007B23C
	public virtual void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x0007D03E File Offset: 0x0007B23E
	public virtual void RandomizeSolution()
	{
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x0007D040 File Offset: 0x0007B240
	public virtual void ApplyCustomSolution(string sCode)
	{
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x0007D044 File Offset: 0x0007B244
	public static void GetValidatedScramble(int nScrambleCount, List<int> hCorrectCodeIndices, ref List<int> hValidatedScramble, int nMaxAdjacent = 1)
	{
		bool flag = false;
		while (!flag)
		{
			hValidatedScramble.Clear();
			while (hValidatedScramble.Count < nScrambleCount)
			{
				int num = global::UnityEngine.Random.Range(0, nScrambleCount);
				if (!hValidatedScramble.Contains(num) && num != hValidatedScramble.Count)
				{
					hValidatedScramble.Add(num);
				}
				else if (hValidatedScramble.Count == nScrambleCount - 1 && !hValidatedScramble.Contains(nScrambleCount - 1))
				{
					hValidatedScramble.Clear();
				}
			}
			flag = true;
			for (int i = 0; i < hValidatedScramble.Count - 1; i++)
			{
				if (hValidatedScramble[i + 1] - hValidatedScramble[i] == 1)
				{
					flag = false;
				}
			}
			if (flag)
			{
				List<int> list = new List<int>();
				for (int j = 0; j < hCorrectCodeIndices.Count; j++)
				{
					list.Add(hValidatedScramble[hCorrectCodeIndices[j]]);
				}
				for (int k = 0; k < list.Count - 1; k++)
				{
					if (list[k] == list[k + 1] - 1)
					{
						flag = false;
					}
				}
				if (flag)
				{
					int num2 = 0;
					for (int l = 0; l < list.Count - 1; l++)
					{
						if (Mathf.Abs(list[l] - list[l + 1]) < 2)
						{
							num2++;
						}
					}
					flag = num2 <= nMaxAdjacent;
				}
			}
		}
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x0007D190 File Offset: 0x0007B390
	protected void SharedPuzzleViewReset()
	{
		this.m_bSolved = false;
		this.m_bFailed = false;
		this.m_fTimeSinceSolutionAttempt = float.MaxValue;
		if (this.m_hReactHandler != null)
		{
			this.m_hReactHandler.ClearAll();
			FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
			levelLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(levelLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
		}
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x0007D1FC File Offset: 0x0007B3FC
	protected void SharedPuzzleViewActivate()
	{
		if (this.m_hReactHandler == null)
		{
			this.m_hReactHandler = new ReactHandler();
			this.m_hReactHandler.Init(false);
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(levelLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
		FuzzyLogic levelLogic2 = SGFW.GameLogic.LevelLogic;
		levelLogic2.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Combine(levelLogic2.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
		this.m_bSolved = false;
		this.m_bFailed = false;
		this.m_fTimeSinceSolutionAttempt = float.MaxValue;
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x0007D2A1 File Offset: 0x0007B4A1
	protected void SharedPuzzleViewDeactivate()
	{
		this.m_hReactHandler.ClearAll();
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(levelLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.m_hReactHandler.ApplyRenderParams));
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x0007D2DE File Offset: 0x0007B4DE
	public virtual bool UseCustomLookAtSelection()
	{
		return false;
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x0007D2E1 File Offset: 0x0007B4E1
	public virtual SelectableObject GetLookAtSelection()
	{
		return null;
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x0007D2E4 File Offset: 0x0007B4E4
	public virtual void ApplyCustomLookAtSelection(PuzzleView.PuzzleViewCamera hPuzzleCamera, out Vector3 vCameraPosition, out Quaternion qCameraRotation)
	{
		vCameraPosition = Vector3.zero;
		qCameraRotation = Quaternion.identity;
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x0007D2FC File Offset: 0x0007B4FC
	public bool IsPuzzleViewSolved(out float fTimeSinceSolved)
	{
		fTimeSinceSolved = this.m_fTimeSinceSolutionAttempt;
		return this.m_bSolved;
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0007D30C File Offset: 0x0007B50C
	protected void OnSolutionAttempt()
	{
		this.m_fTimeSinceSolutionAttempt = 0f;
		this.m_nSolutionAttemptFrameIndex = Time.frameCount;
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x0007D324 File Offset: 0x0007B524
	public virtual bool IsPuzzleViewFinished(out Interact hInteract)
	{
		hInteract = null;
		if (this.m_nSolutionAttemptFrameIndex != Time.frameCount)
		{
			if (this.m_bSolved && this.m_hReactHandler.GetTimeSinceReactsFinished() > this.solvedDelay)
			{
				this.m_hPuzzleView.OnSolved();
				hInteract = this.solvedInteract;
				return true;
			}
			if (this.m_bFailed && this.m_hReactHandler.GetTimeSinceReactsFinished() > this.failedDelay)
			{
				hInteract = this.failedInteract;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x0007D397 File Offset: 0x0007B597
	public virtual bool OnPuzzleViewConfirmRelease(SelectableObject hSelection)
	{
		return false;
	}

	// Token: 0x040011A4 RID: 4516
	[HideInInspector]
	public bool includeInProgress;

	// Token: 0x040011A5 RID: 4517
	[HideInInspector]
	public string puzzleDescription = string.Empty;

	// Token: 0x040011A6 RID: 4518
	[HideInInspector]
	public string solutionDescription = string.Empty;

	// Token: 0x040011A7 RID: 4519
	[HideInInspector]
	public FuzzyLogic.RandomSolution randomSolution;

	// Token: 0x040011A8 RID: 4520
	public Interact solvedInteract;

	// Token: 0x040011A9 RID: 4521
	[CustomLabel("Delay Before Interact")]
	public float solvedDelay = 1f;

	// Token: 0x040011AA RID: 4522
	[Space(10f)]
	public Interact failedInteract;

	// Token: 0x040011AB RID: 4523
	[CustomLabel("Delay Before Interact")]
	public float failedDelay = 0.7f;

	// Token: 0x040011AC RID: 4524
	[HideInInspector]
	public List<PuzzleViewLogicShared.PuzzleSolutionEvent> solvedEvents = new List<PuzzleViewLogicShared.PuzzleSolutionEvent>();

	// Token: 0x040011AD RID: 4525
	protected bool m_bSolved;

	// Token: 0x040011AE RID: 4526
	protected bool m_bFailed;

	// Token: 0x040011AF RID: 4527
	protected float m_fTimeSinceSolutionAttempt = float.MaxValue;

	// Token: 0x040011B0 RID: 4528
	protected PuzzleView m_hPuzzleView;

	// Token: 0x040011B1 RID: 4529
	protected ReactHandler m_hReactHandler;

	// Token: 0x040011B2 RID: 4530
	private int m_nSolutionAttemptFrameIndex = -1;

	// Token: 0x020003B6 RID: 950
	[Serializable]
	public class PuzzleSolutionEvent
	{
		// Token: 0x04002808 RID: 10248
		public GameObject hTarget;

		// Token: 0x04002809 RID: 10249
		public ReactPreset hReactPreset;
	}
}
