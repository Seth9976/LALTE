using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011C RID: 284
[RequireComponent(typeof(PuzzleView))]
public class EndingInputLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D73 RID: 3443 RVA: 0x000621E9 File Offset: 0x000603E9
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x000621EC File Offset: 0x000603EC
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		hSelectableObjects = new List<SelectableObject>();
		if (this.selectorObject != null)
		{
			this.m_hSelectorParent = this.selectorObject;
			if (this.m_hSelectorParent.transform.childCount > 0)
			{
				this.m_hSelectorVisualObject = this.m_hSelectorParent.transform.GetChild(0).gameObject;
			}
		}
		for (int i = 0; i < this.inputKeys.Count; i++)
		{
			this.m_hSelectorKeyTransforms.Add(new SGTransitionData());
			this.m_hSelectorKeyTransforms[i].CopyFromTransform(this.inputKeys[i].transform);
		}
		if (this.mazeTileObject != null)
		{
			this.m_hMazeTileMeshFilter = this.mazeTileObject.GetComponent<MeshFilter>();
		}
		if (this.inputFlashObject != null)
		{
			this.m_hInputFlashMeshFilter = this.inputFlashObject.GetComponent<MeshFilter>();
		}
		for (int j = 0; j < this.inputInteracts.Count; j++)
		{
			if (this.inputInteracts[j] != null)
			{
				Interact interact = this.inputInteracts[j];
				interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			}
		}
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x00062344 File Offset: 0x00060544
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		if (this.selectorObject != null)
		{
			hNonBatchableObjects.Add(this.selectorObject);
		}
		if (this.mazeTileObject != null)
		{
			hNonBatchableObjects.Add(this.mazeTileObject);
		}
		if (this.inputFlashObject != null)
		{
			hNonBatchableObjects.Add(this.inputFlashObject);
		}
	}

	// Token: 0x06000D76 RID: 3446 RVA: 0x0006239F File Offset: 0x0006059F
	public override void RandomizeSolution()
	{
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x000623A4 File Offset: 0x000605A4
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nCurrentKeyIndex = 0;
		this.m_nEnteredCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hCorrectCode.Clear();
		this.m_bEnterIsPushed = false;
		if (this.m_hSelectorParent != null && this.m_hSelectorKeyTransforms.Count > 0)
		{
			this.m_hSelectorKeyTransforms[0].CopyToTransform(this.m_hSelectorParent.transform);
		}
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x00062416 File Offset: 0x00060616
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x00062418 File Offset: 0x00060618
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0006241C File Offset: 0x0006061C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nCurrentKeyIndex = 0;
		if (this.inputKeySelectPreset != null)
		{
			this.m_hReactHandler.RequestEvents(this.inputKeys[this.m_nCurrentKeyIndex], this.inputKeySelectPreset, this.inputKeySelectPreset.GetTotalDuration(), false, false, true, false);
		}
		if (this.inputKeyIntroPresets.Count > 0)
		{
			for (int i = 0; i < this.inputKeys.Count; i++)
			{
				this.m_hReactHandler.RequestEvents(this.inputKeys[i], this.inputKeyIntroPresets[global::UnityEngine.Random.Range(0, this.inputKeyIntroPresets.Count)], 0f, false, false, false, false);
			}
		}
		this.m_nEnteredCount = 0;
		this.m_nCorrectCount = 0;
		this.m_bEnterIsPushed = false;
		if (this.m_hSelectorParent != null && this.m_hSelectorKeyTransforms.Count > 0)
		{
			this.m_hSelectorKeyTransforms[0].CopyToTransform(this.m_hSelectorParent.transform);
		}
		if (this.mazeTileObject != null && this.mazeTileIntroEffect != null)
		{
			Vector3 position = this.mazeTileObject.transform.position;
			Quaternion rotation = this.mazeTileObject.transform.rotation;
			SGGameEffectHandler.Instance.StartEffect(this.mazeTileIntroEffect, SGGameEffectHandler.EffectLayerMask.Default, Matrix4x4.TRS(position, rotation, this.mazeTileObject.transform.lossyScale));
		}
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x00062589 File Offset: 0x00060789
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x00062594 File Offset: 0x00060794
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bEnterIsPushed)
		{
			return false;
		}
		if (this.m_hReactHandler.IsEventsFinished(this.inputFlashObject))
		{
			if (this.m_nCurrentKeyIndex != this.inputKeys.Count - 1)
			{
				if (this.m_nEnteredCount < this.m_hCorrectCode.Count && this.m_nCurrentKeyIndex == this.m_hCorrectCode[this.m_nEnteredCount])
				{
					this.m_nCorrectCount++;
				}
				if (this.selectorPushInputPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorPushInputPreset, 0f, false, true, false, false);
				}
				if (this.inputKeyPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.inputKeys[this.m_nCurrentKeyIndex], this.inputKeyPushPreset, 0f, false, true, false, false);
				}
				if (this.inputFlashObject != null)
				{
					if (this.m_hInputFlashMeshFilter != null && this.m_nCurrentKeyIndex < this.inputFlashMeshes.Count)
					{
						this.m_hInputFlashMeshFilter.sharedMesh = this.inputFlashMeshes[this.m_nCurrentKeyIndex];
					}
					if (this.inputFlashPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.inputFlashObject, this.inputFlashPreset, 0f, false, true, false, false);
					}
				}
				string text = string.Format(OCU3EndingLogic.Instance.config.inputCodeText, "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"[this.m_nCurrentKeyIndex]);
				OCU3EndingLogic.Instance.AddCodeOverlayText(text);
				this.m_nEnteredCount++;
				if (this.inputKeyPushTransition != null)
				{
					SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.inputKeyPushTransition, FuzzyTransition.TransitionType.Generic, 0f);
				}
				return true;
			}
			this.m_bEnterIsPushed = true;
		}
		return false;
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x00062784 File Offset: 0x00060984
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bEnterIsPushed || !this.m_hReactHandler.IsEventsFinished(this.m_hSelectorVisualObject))
		{
			return;
		}
		int num = this.m_nCurrentKeyIndex;
		int num2 = num / 6;
		int num3 = num % 6;
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			if (num == this.inputKeys.Count - 1)
			{
				num--;
			}
			else if (num2 > 0)
			{
				num -= 6;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			if (num3 < 5 && num < this.inputKeys.Count - 1)
			{
				num++;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			if (num2 < 5)
			{
				num += 6;
			}
			else if (num == this.inputKeys.Count - 2)
			{
				num = this.inputKeys.Count - 1;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			if (num3 > 0 && num < this.inputKeys.Count - 1)
			{
				num--;
			}
			break;
		}
		if (num != this.m_nCurrentKeyIndex)
		{
			if (this.m_nCurrentKeyIndex < this.inputKeys.Count - 1)
			{
				if (this.inputKeyDeselectPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.inputKeys[this.m_nCurrentKeyIndex], this.inputKeyDeselectPreset, 0f, false, false, false, false);
				}
			}
			else if (this.enterKeyDeselectPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.inputKeys[this.m_nCurrentKeyIndex], this.enterKeyDeselectPreset, 0f, false, false, false, false);
			}
			if (num < this.inputKeys.Count - 1)
			{
				if (this.inputKeySelectPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.inputKeys[num], this.inputKeySelectPreset, 0f, false, false, false, false);
				}
			}
			else if (this.enterKeySelectPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.inputKeys[num], this.enterKeySelectPreset, 0f, false, false, false, false);
			}
			this.m_hSelectorKeyTransforms[num].CopyToTransform(this.m_hSelectorParent.transform);
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (this.m_nCurrentKeyIndex == this.inputKeys.Count - 1)
				{
					if (this.selectorMoveFromEnterPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorMoveFromEnterPreset, 0f, false, true, false, false);
					}
				}
				else if (this.selectorMoveUpPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorMoveUpPreset, 0f, false, true, false, false);
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (this.selectorMoveRightPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorMoveRightPreset, 0f, false, true, false, false);
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num == this.inputKeys.Count - 1)
				{
					if (this.selectorMoveToEnterPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorMoveToEnterPreset, 0f, false, true, false, false);
					}
				}
				else if (this.selectorMoveDownPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorMoveDownPreset, 0f, false, true, false, false);
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (this.selectorMoveLeftPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hSelectorVisualObject, this.selectorMoveLeftPreset, 0f, false, true, false, false);
				}
				break;
			}
			this.m_nCurrentKeyIndex = num;
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000D7E RID: 3454 RVA: 0x00062B3C File Offset: 0x00060D3C
	private void OnInteractBegin(Interact hInteract)
	{
		int num = this.inputInteracts.IndexOf(hInteract);
		if (num != -1)
		{
			if (this.m_hMazeTileMeshFilter != null && num < this.mazeTileMeshes.Count)
			{
				this.m_hMazeTileMeshFilter.sharedMesh = this.mazeTileMeshes[num];
			}
			if (num < this.successInteracts.Count)
			{
				this.solvedInteract = this.successInteracts[num];
			}
			if (num < this.solutionTexts.Count)
			{
				this.m_hCorrectCode.Clear();
				for (int i = 0; i < this.solutionTexts[num].Length; i++)
				{
					switch (this.solutionTexts[num][i])
					{
					case '0':
						this.m_hCorrectCode.Add(35);
						break;
					case '1':
						this.m_hCorrectCode.Add(26);
						break;
					case '2':
						this.m_hCorrectCode.Add(27);
						break;
					case '3':
						this.m_hCorrectCode.Add(28);
						break;
					case '4':
						this.m_hCorrectCode.Add(29);
						break;
					case '5':
						this.m_hCorrectCode.Add(30);
						break;
					case '6':
						this.m_hCorrectCode.Add(31);
						break;
					case '7':
						this.m_hCorrectCode.Add(32);
						break;
					case '8':
						this.m_hCorrectCode.Add(33);
						break;
					case '9':
						this.m_hCorrectCode.Add(34);
						break;
					case 'A':
						this.m_hCorrectCode.Add(0);
						break;
					case 'B':
						this.m_hCorrectCode.Add(1);
						break;
					case 'C':
						this.m_hCorrectCode.Add(2);
						break;
					case 'D':
						this.m_hCorrectCode.Add(3);
						break;
					case 'E':
						this.m_hCorrectCode.Add(4);
						break;
					case 'F':
						this.m_hCorrectCode.Add(5);
						break;
					case 'G':
						this.m_hCorrectCode.Add(6);
						break;
					case 'H':
						this.m_hCorrectCode.Add(7);
						break;
					case 'I':
						this.m_hCorrectCode.Add(8);
						break;
					case 'J':
						this.m_hCorrectCode.Add(9);
						break;
					case 'K':
						this.m_hCorrectCode.Add(10);
						break;
					case 'L':
						this.m_hCorrectCode.Add(11);
						break;
					case 'M':
						this.m_hCorrectCode.Add(12);
						break;
					case 'N':
						this.m_hCorrectCode.Add(13);
						break;
					case 'O':
						this.m_hCorrectCode.Add(14);
						break;
					case 'P':
						this.m_hCorrectCode.Add(15);
						break;
					case 'Q':
						this.m_hCorrectCode.Add(16);
						break;
					case 'R':
						this.m_hCorrectCode.Add(17);
						break;
					case 'S':
						this.m_hCorrectCode.Add(18);
						break;
					case 'T':
						this.m_hCorrectCode.Add(19);
						break;
					case 'U':
						this.m_hCorrectCode.Add(20);
						break;
					case 'V':
						this.m_hCorrectCode.Add(21);
						break;
					case 'W':
						this.m_hCorrectCode.Add(22);
						break;
					case 'X':
						this.m_hCorrectCode.Add(23);
						break;
					case 'Y':
						this.m_hCorrectCode.Add(24);
						break;
					case 'Z':
						this.m_hCorrectCode.Add(25);
						break;
					}
				}
			}
		}
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x00062F1D File Offset: 0x0006111D
	private bool CheckSolution()
	{
		return this.m_hCorrectCode.Count > 0 && this.m_nEnteredCount == this.m_nCorrectCount && this.m_nCorrectCount == this.m_hCorrectCode.Count;
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x00062F50 File Offset: 0x00061150
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bEnterIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.CheckSolution() || SGFW.IsDebugSolveRequested();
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

	// Token: 0x04000EBE RID: 3774
	[HideInInspector]
	public GameObject selectorObject;

	// Token: 0x04000EBF RID: 3775
	[HideInInspector]
	public ReactPreset selectorPushInputPreset;

	// Token: 0x04000EC0 RID: 3776
	[HideInInspector]
	public ReactPreset selectorMoveUpPreset;

	// Token: 0x04000EC1 RID: 3777
	[HideInInspector]
	public ReactPreset selectorMoveDownPreset;

	// Token: 0x04000EC2 RID: 3778
	[HideInInspector]
	public ReactPreset selectorMoveLeftPreset;

	// Token: 0x04000EC3 RID: 3779
	[HideInInspector]
	public ReactPreset selectorMoveRightPreset;

	// Token: 0x04000EC4 RID: 3780
	[HideInInspector]
	public ReactPreset selectorMoveFromEnterPreset;

	// Token: 0x04000EC5 RID: 3781
	[HideInInspector]
	public ReactPreset selectorMoveToEnterPreset;

	// Token: 0x04000EC6 RID: 3782
	[HideInInspector]
	public List<GameObject> inputKeys = new List<GameObject>();

	// Token: 0x04000EC7 RID: 3783
	[HideInInspector]
	public List<ReactPreset> inputKeyIntroPresets = new List<ReactPreset>();

	// Token: 0x04000EC8 RID: 3784
	[HideInInspector]
	public ReactPreset inputKeySelectPreset;

	// Token: 0x04000EC9 RID: 3785
	[HideInInspector]
	public ReactPreset inputKeyDeselectPreset;

	// Token: 0x04000ECA RID: 3786
	[HideInInspector]
	public ReactPreset inputKeyPushPreset;

	// Token: 0x04000ECB RID: 3787
	[HideInInspector]
	public TransitionSettings inputKeyPushTransition;

	// Token: 0x04000ECC RID: 3788
	[HideInInspector]
	public ReactPreset enterKeySelectPreset;

	// Token: 0x04000ECD RID: 3789
	[HideInInspector]
	public ReactPreset enterKeyDeselectPreset;

	// Token: 0x04000ECE RID: 3790
	[HideInInspector]
	public GameObject inputFlashObject;

	// Token: 0x04000ECF RID: 3791
	[HideInInspector]
	public ReactPreset inputFlashPreset;

	// Token: 0x04000ED0 RID: 3792
	[HideInInspector]
	public List<Mesh> inputFlashMeshes = new List<Mesh>();

	// Token: 0x04000ED1 RID: 3793
	[HideInInspector]
	public List<Interact> inputInteracts = new List<Interact>();

	// Token: 0x04000ED2 RID: 3794
	[HideInInspector]
	public GameObject mazeTileObject;

	// Token: 0x04000ED3 RID: 3795
	[HideInInspector]
	public SGGameEffect3D mazeTileIntroEffect;

	// Token: 0x04000ED4 RID: 3796
	[HideInInspector]
	public List<Mesh> mazeTileMeshes = new List<Mesh>();

	// Token: 0x04000ED5 RID: 3797
	[HideInInspector]
	public List<string> solutionTexts = new List<string>();

	// Token: 0x04000ED6 RID: 3798
	[HideInInspector]
	public List<Interact> successInteracts = new List<Interact>();

	// Token: 0x04000ED7 RID: 3799
	private int m_nCurrentKeyIndex;

	// Token: 0x04000ED8 RID: 3800
	private int m_nEnteredCount;

	// Token: 0x04000ED9 RID: 3801
	private int m_nCorrectCount;

	// Token: 0x04000EDA RID: 3802
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x04000EDB RID: 3803
	private const string m_sInputCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

	// Token: 0x04000EDC RID: 3804
	private GameObject m_hSelectorParent;

	// Token: 0x04000EDD RID: 3805
	private GameObject m_hSelectorVisualObject;

	// Token: 0x04000EDE RID: 3806
	private List<SGTransitionData> m_hSelectorKeyTransforms = new List<SGTransitionData>();

	// Token: 0x04000EDF RID: 3807
	private MeshFilter m_hMazeTileMeshFilter;

	// Token: 0x04000EE0 RID: 3808
	private MeshFilter m_hInputFlashMeshFilter;

	// Token: 0x04000EE1 RID: 3809
	private bool m_bEnterIsPushed;
}
