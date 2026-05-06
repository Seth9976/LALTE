using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200012A RID: 298
[RequireComponent(typeof(PuzzleView))]
public class MannequinLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E4B RID: 3659 RVA: 0x0006D3EC File Offset: 0x0006B5EC
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 0);
		hSelectableObjects = new List<SelectableObject>();
		if (this.mannequinHead != null)
		{
			this.m_hPuzzleHead = new MannequinLogic.PuzzleHead();
			this.m_hPuzzleHead.hGameObject = this.mannequinHead;
			if (this.m_hPuzzleHead.hGameObject != null)
			{
				this.m_hPuzzleHead.hSelectableObject = this.m_hPuzzleHead.hGameObject.AddComponent<SelectableObject>();
				if (this.noHighlightRenderers != null && this.noHighlightRenderers.Count > 0)
				{
					this.m_hPuzzleHead.hSelectableObject.Init(this.noHighlightRenderers);
				}
			}
			hSelectableObjects.Add(this.m_hPuzzleHead.hSelectableObject);
		}
		this.m_hCorrectCode.Clear();
		if (this.solutionCutscene != null && this.solutionCutscene.clips.Count > 0)
		{
			CutsceneClip cutsceneClip = this.solutionCutscene.clips[0];
			List<CutsceneEvent> list = new List<CutsceneEvent>();
			cutsceneClip.GetCutsceneEventsByType(list, CutsceneEventType.PlayAnimation);
			list.Sort(CutsceneClip.GetEventComparer());
			for (int i = 0; i < list.Count; i++)
			{
				if (string.Compare(list[i].text, this.solutionLeftAnimState) == 0)
				{
					this.m_hCorrectCode.Add(-1);
				}
				else if (string.Compare(list[i].text, this.solutionRightAnimState) == 0)
				{
					this.m_hCorrectCode.Add(1);
				}
			}
			CutsceneHandler instance = CutsceneHandler.Instance;
			instance.OnCutsceneStartCallback = (CutsceneHandler.CutsceneStartCallback)Delegate.Remove(instance.OnCutsceneStartCallback, new CutsceneHandler.CutsceneStartCallback(this.OnCutsceneStart));
			CutsceneHandler instance2 = CutsceneHandler.Instance;
			instance2.OnCutsceneStartCallback = (CutsceneHandler.CutsceneStartCallback)Delegate.Combine(instance2.OnCutsceneStartCallback, new CutsceneHandler.CutsceneStartCallback(this.OnCutsceneStart));
		}
		this.m_hLeftShakePresets.Clear();
		this.m_hLeftShakeIndices.Clear();
		this.m_hRightShakePresets.Clear();
		this.m_hRightShakeIndices.Clear();
		for (int j = 0; j < this.leftShakePresets.Length; j++)
		{
			if (this.leftShakePresets[j] != null)
			{
				this.m_hLeftShakeIndices.Add(this.m_hLeftShakePresets.Count);
				this.m_hLeftShakePresets.Add(this.leftShakePresets[j]);
			}
		}
		for (int k = 0; k < this.rightShakePresets.Length; k++)
		{
			if (this.rightShakePresets[k] != null)
			{
				this.m_hRightShakeIndices.Add(this.m_hRightShakePresets.Count);
				this.m_hRightShakePresets.Add(this.rightShakePresets[k]);
			}
		}
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0006D67F File Offset: 0x0006B87F
	private void OnCutsceneStart(CutsceneAsset hCutsceneAsset)
	{
		if (hCutsceneAsset == this.solutionCutscene)
		{
			this.m_bPuzzleCanBeSolved = true;
		}
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x0006D698 File Offset: 0x0006B898
	public override void RandomizeSolution()
	{
		if (this.m_hCorrectCode.Count < 2)
		{
			return;
		}
		int count = this.m_hCorrectCode.Count;
		bool flag = false;
		while (!flag)
		{
			flag = true;
			int num = (int)global::UnityEngine.Random.Range((float)count * 0.3f, (float)count * 0.8f);
			int num2 = count - num;
			this.m_hCorrectCode.Clear();
			for (int i = 0; i < num; i++)
			{
				this.m_hCorrectCode.Add(-1);
			}
			for (int j = 0; j < num2; j++)
			{
				this.m_hCorrectCode.Add(1);
			}
			this.m_hCorrectCode.Shuffle<int>();
			int num3 = 0;
			int num4 = 0;
			for (int k = 0; k < this.m_hCorrectCode.Count; k++)
			{
				int num5 = this.m_hCorrectCode[k];
				if (num5 != -1)
				{
					if (num5 == 1)
					{
						num4++;
						num3 = 0;
						if (num4 > 3)
						{
							flag = false;
						}
					}
				}
				else
				{
					num3++;
					num4 = 0;
					if (num3 > 3)
					{
						flag = false;
					}
				}
			}
		}
		CutsceneClip cutsceneClip = this.solutionCutscene.clips[0];
		List<CutsceneEvent> list = new List<CutsceneEvent>();
		cutsceneClip.GetCutsceneEventsByType(list, CutsceneEventType.PlayAnimation);
		list.Sort(CutsceneClip.GetEventComparer());
		int num6 = 0;
		for (int l = 0; l < list.Count; l++)
		{
			if (string.Compare(list[l].text, this.solutionLeftAnimState) == 0 || string.Compare(list[l].text, this.solutionRightAnimState) == 0)
			{
				int num5 = this.m_hCorrectCode[num6++];
				if (num5 != -1)
				{
					if (num5 == 1)
					{
						list[l].text = this.solutionRightAnimState;
					}
				}
				else
				{
					list[l].text = this.solutionLeftAnimState;
				}
			}
			if (num6 >= this.m_hCorrectCode.Count)
			{
				break;
			}
		}
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0006D868 File Offset: 0x0006BA68
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nCorrectCount = 0;
		this.m_bConfirmed = false;
		if (!bLoadState)
		{
			this.m_bPuzzleCanBeSolved = false;
		}
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0006D888 File Offset: 0x0006BA88
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			MannequinLogic.MANNEQUINLOGICSTATE mannequinlogicstate = (MannequinLogic.MANNEQUINLOGICSTATE)objectstate;
			this.m_bPuzzleCanBeSolved = mannequinlogicstate.bPuzzleCanBeSolved;
		}
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0006D8B8 File Offset: 0x0006BAB8
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MannequinLogic.MANNEQUINLOGICSTATE mannequinlogicstate = new MannequinLogic.MANNEQUINLOGICSTATE();
		mannequinlogicstate.bPuzzleCanBeSolved = this.m_bPuzzleCanBeSolved;
		hSaveData.hObjectStates.Add(this, mannequinlogicstate);
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0006D8E4 File Offset: 0x0006BAE4
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nCorrectCount = 0;
		this.m_bConfirmed = false;
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x0006D8FA File Offset: 0x0006BAFA
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x0006D904 File Offset: 0x0006BB04
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return false;
		}
		if (this.m_hReactHandler.GetTimeSinceReactsFinished() > 0f)
		{
			this.m_bConfirmed = true;
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (this.confirmPushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.confirmPart, this.confirmPushPreset, 0f, false, false, false, false);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x0006D984 File Offset: 0x0006BB84
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (this.m_hPuzzleHead != null && this.m_hPuzzleHead.hSelectableObject == hSelection && this.m_hReactHandler.IsEventsFinished(this.m_hPuzzleHead.hGameObject))
		{
			if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
				{
					if (this.m_hCorrectCode.Count > 0)
					{
						if (this.m_nCorrectCount < this.m_hCorrectCode.Count && this.m_hCorrectCode[this.m_nCorrectCount] == -1)
						{
							this.m_nCorrectCount++;
						}
						else if (this.m_hCorrectCode[0] == -1)
						{
							this.m_nCorrectCount = 1;
						}
						else
						{
							this.m_nCorrectCount = 0;
						}
					}
					if (this.spinLeftPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hPuzzleHead.hGameObject, this.spinLeftPreset, 0f, false, true, false, false);
					}
					this.m_hLeftShakeIndices.Shuffle<int>();
					for (int i = 0; i < this.leftShakeParts.Length; i++)
					{
						if (this.leftShakeParts[i] != null && i < this.m_hLeftShakeIndices.Count)
						{
							this.m_hReactHandler.RequestEvents(this.leftShakeParts[i], this.m_hLeftShakePresets[this.m_hLeftShakeIndices[i]], 0f, false, true, false, false);
						}
					}
					return;
				}
			}
			else
			{
				if (this.m_hCorrectCode.Count > 0)
				{
					if (this.m_nCorrectCount < this.m_hCorrectCode.Count && this.m_hCorrectCode[this.m_nCorrectCount] == 1)
					{
						this.m_nCorrectCount++;
					}
					else if (this.m_hCorrectCode[0] == 1)
					{
						this.m_nCorrectCount = 1;
					}
					else
					{
						this.m_nCorrectCount = 0;
					}
				}
				if (this.spinRightPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hPuzzleHead.hGameObject, this.spinRightPreset, 0f, false, true, false, false);
				}
				this.m_hRightShakeIndices.Shuffle<int>();
				for (int j = 0; j < this.rightShakeParts.Length; j++)
				{
					if (this.rightShakeParts[j] != null && j < this.m_hRightShakeIndices.Count)
					{
						this.m_hReactHandler.RequestEvents(this.rightShakeParts[j], this.m_hRightShakePresets[this.m_hRightShakeIndices[j]], 0f, false, true, false, false);
					}
				}
			}
		}
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x0006DC08 File Offset: 0x0006BE08
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested()))
		{
			if (SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = true;
			}
			else
			{
				this.m_bSolved = this.m_bPuzzleCanBeSolved && this.m_nCorrectCount == this.m_hCorrectCode.Count;
			}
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
			if (this.confirmRestorePreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.confirmPart, this.confirmRestorePreset, 0f, false, false, false, false);
			}
		}
	}

	// Token: 0x04000FD8 RID: 4056
	[HideInInspector]
	public CutsceneAsset solutionCutscene;

	// Token: 0x04000FD9 RID: 4057
	[HideInInspector]
	public string solutionLeftAnimState = "VHSInstructions_LookLeft";

	// Token: 0x04000FDA RID: 4058
	[HideInInspector]
	public string solutionRightAnimState = "VHSInstructions_LookRight";

	// Token: 0x04000FDB RID: 4059
	[HideInInspector]
	public GameObject mannequinHead;

	// Token: 0x04000FDC RID: 4060
	[HideInInspector]
	public ReactPreset spinLeftPreset;

	// Token: 0x04000FDD RID: 4061
	[HideInInspector]
	public ReactPreset spinRightPreset;

	// Token: 0x04000FDE RID: 4062
	[HideInInspector]
	public GameObject[] leftShakeParts;

	// Token: 0x04000FDF RID: 4063
	[HideInInspector]
	public ReactPreset[] leftShakePresets;

	// Token: 0x04000FE0 RID: 4064
	[HideInInspector]
	public GameObject[] rightShakeParts;

	// Token: 0x04000FE1 RID: 4065
	[HideInInspector]
	public ReactPreset[] rightShakePresets;

	// Token: 0x04000FE2 RID: 4066
	[HideInInspector]
	public GameObject confirmPart;

	// Token: 0x04000FE3 RID: 4067
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000FE4 RID: 4068
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04000FE5 RID: 4069
	[HideInInspector]
	public List<Renderer> noHighlightRenderers;

	// Token: 0x04000FE6 RID: 4070
	private MannequinLogic.PuzzleHead m_hPuzzleHead;

	// Token: 0x04000FE7 RID: 4071
	private bool m_bConfirmed;

	// Token: 0x04000FE8 RID: 4072
	private bool m_bPuzzleCanBeSolved;

	// Token: 0x04000FE9 RID: 4073
	private int m_nCorrectCount;

	// Token: 0x04000FEA RID: 4074
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x04000FEB RID: 4075
	private List<int> m_hLeftShakeIndices = new List<int>();

	// Token: 0x04000FEC RID: 4076
	private List<int> m_hRightShakeIndices = new List<int>();

	// Token: 0x04000FED RID: 4077
	private List<ReactPreset> m_hLeftShakePresets = new List<ReactPreset>();

	// Token: 0x04000FEE RID: 4078
	private List<ReactPreset> m_hRightShakePresets = new List<ReactPreset>();

	// Token: 0x02000387 RID: 903
	protected class PuzzleHead
	{
		// Token: 0x0400275F RID: 10079
		public GameObject hGameObject;

		// Token: 0x04002760 RID: 10080
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000388 RID: 904
	public class MANNEQUINLOGICSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E39 RID: 7737 RVA: 0x000EEA83 File Offset: 0x000ECC83
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bPuzzleCanBeSolved = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000EEA91 File Offset: 0x000ECC91
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bPuzzleCanBeSolved);
		}

		// Token: 0x04002761 RID: 10081
		public bool bPuzzleCanBeSolved;
	}
}
