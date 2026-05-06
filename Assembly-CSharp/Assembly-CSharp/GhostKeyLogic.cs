using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011F RID: 287
[RequireComponent(typeof(PuzzleView))]
public class GhostKeyLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D9D RID: 3485 RVA: 0x00064F38 File Offset: 0x00063138
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hGhostKeyParts = new List<GhostKeyLogic.GhostKeyPart>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.keyParts);
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.keyParts.Length; i++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart = new GhostKeyLogic.GhostKeyPart();
			SGTransitionData sgtransitionData = new SGTransitionData();
			ghostKeyPart.hGameObject = this.keyParts[i];
			if (ghostKeyPart.hGameObject != null)
			{
				ghostKeyPart.hTransform = this.keyParts[i].transform;
				sgtransitionData.CopyFromTransform(ghostKeyPart.hTransform);
				ghostKeyPart.hSelectableObject = ghostKeyPart.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hGhostKeyParts.Add(ghostKeyPart);
			this.m_hKeyPartInitialTransforms.Add(sgtransitionData);
			hSelectableObjects.Add(ghostKeyPart.hSelectableObject);
		}
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0006501C File Offset: 0x0006321C
	public override void RandomizeSolution()
	{
		List<int> list = new List<int>(4);
		for (int i = 0; i < this.keyParts.Length; i++)
		{
			list.AddUnique(i);
		}
		List<int> list2 = new List<int>(this.keyParts.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.keyParts.Length, list, ref list2, 2);
		List<GhostKeyLogic.GhostKeyPart> list3 = new List<GhostKeyLogic.GhostKeyPart> { null, null, null, null };
		for (int j = 0; j < this.keyParts.Length; j++)
		{
			for (int k = 0; k < this.m_hGhostKeyParts.Count; k++)
			{
				if (this.m_hGhostKeyParts[k].hGameObject == this.keyParts[j])
				{
					list3[list2[j]] = this.m_hGhostKeyParts[k];
					break;
				}
			}
		}
		this.m_hGhostKeyParts = list3;
		this.OnPuzzleViewReset(false);
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0006510C File Offset: 0x0006330C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmPending = true;
		this.m_hCloseGapParts.Clear();
		this.m_fTimeSinceCloseGap = 0f;
		this.m_bCloseGapInProgress = false;
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart = this.m_hGhostKeyParts[i];
			ghostKeyPart.nAttachPoint = -1;
			ghostKeyPart.nCloseGapPoint = -1;
			ghostKeyPart.fTimeSinceAttach = 0f;
			ghostKeyPart.fTimeSinceDetach = 0f;
			ghostKeyPart.bDetachInProgress = false;
			if (ghostKeyPart.hTransform != null)
			{
				this.m_hKeyPartInitialTransforms[i].CopyToTransform(this.m_hGhostKeyParts[i].hTransform);
			}
		}
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x000651BF File Offset: 0x000633BF
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x000651C1 File Offset: 0x000633C1
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x000651C4 File Offset: 0x000633C4
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmPending = true;
		this.m_hCloseGapParts.Clear();
		this.m_fTimeSinceCloseGap = 0f;
		this.m_bCloseGapInProgress = false;
		this.m_hPuzzleView.RequestSelection(this.m_hGhostKeyParts[0].hSelectableObject, true, true);
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0006521C File Offset: 0x0006341C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart = this.m_hGhostKeyParts[i];
			ghostKeyPart.nAttachPoint = -1;
			ghostKeyPart.nCloseGapPoint = -1;
			ghostKeyPart.fTimeSinceAttach = 0f;
			ghostKeyPart.fTimeSinceDetach = 0f;
			ghostKeyPart.bDetachInProgress = false;
			if (ghostKeyPart.hTransform != null)
			{
				this.m_hKeyPartInitialTransforms[i].CopyToTransform(this.m_hGhostKeyParts[i].hTransform);
			}
		}
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x000652AC File Offset: 0x000634AC
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.GetAttachCount() == this.m_hGhostKeyParts.Count || this.IsAttachInProgress() || this.IsDetachInProgress())
		{
			return false;
		}
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart = this.m_hGhostKeyParts[i];
			if (!(ghostKeyPart.hSelectableObject != hSelection) && (ghostKeyPart.nAttachPoint == -1 || ghostKeyPart.fTimeSinceAttach >= this.attachTime))
			{
				if (ghostKeyPart.nAttachPoint != -1)
				{
					ghostKeyPart.fTimeSinceDetach = 0f;
					ghostKeyPart.bDetachInProgress = true;
					if (this.keyPartDetachPreset != null)
					{
						this.m_hReactHandler.RequestEvents(ghostKeyPart.hTransform.GetChild(0).gameObject, this.keyPartDetachPreset, 0f, false, false, false, false);
					}
					if (this.GetAttachCount() > 0)
					{
						for (int j = 0; j < this.m_hGhostKeyParts.Count; j++)
						{
							if (this.m_hGhostKeyParts[j].nAttachPoint > ghostKeyPart.nAttachPoint)
							{
								this.m_hGhostKeyParts[j].nCloseGapPoint = this.m_hGhostKeyParts[j].nAttachPoint - 1;
							}
						}
						for (int k = ghostKeyPart.nAttachPoint; k < this.m_hGhostKeyParts.Count; k++)
						{
							for (int l = 0; l < this.m_hGhostKeyParts.Count; l++)
							{
								if (this.m_hGhostKeyParts[l].nCloseGapPoint == k)
								{
									this.m_hCloseGapParts.Add(this.m_hGhostKeyParts[l]);
								}
							}
						}
						this.m_fTimeSinceCloseGap = 0f;
						this.m_bCloseGapInProgress = this.m_hCloseGapParts.Count > 0;
					}
				}
				else
				{
					ghostKeyPart.fTimeSinceAttach = 0f;
					ghostKeyPart.nAttachPoint = this.GetAttachCount();
					if (ghostKeyPart.nAttachPoint == 3)
					{
						this.m_hPuzzleView.RequestSelection(null, false, false);
					}
					if (this.keyPartAttachPreset != null)
					{
						this.m_hReactHandler.RequestEvents(ghostKeyPart.hTransform.GetChild(0).gameObject, this.keyPartAttachPreset, 0f, false, false, false, false);
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x000654F4 File Offset: 0x000636F4
	private int GetLeftNeighbour(Transform hPivot)
	{
		int num = -1;
		float num2 = float.MaxValue;
		float x = hPivot.position.x;
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart = this.m_hGhostKeyParts[i];
			if (ghostKeyPart.hTransform != hPivot)
			{
				float x2 = ghostKeyPart.hTransform.position.x;
				if (x2 > x && Mathf.Abs(x2 - x) < num2)
				{
					num = i;
					num2 = Mathf.Abs(x2 - x);
				}
			}
		}
		return num;
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x0006557C File Offset: 0x0006377C
	private int GetRightNeighbour(Transform hPivot)
	{
		int num = -1;
		float num2 = float.MaxValue;
		float x = hPivot.position.x;
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart = this.m_hGhostKeyParts[i];
			if (ghostKeyPart.hTransform != hPivot)
			{
				float x2 = ghostKeyPart.hTransform.position.x;
				if (x2 < x && Mathf.Abs(x2 - x) < num2)
				{
					num = i;
					num2 = Mathf.Abs(x2 - x);
				}
			}
		}
		return num;
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x00065604 File Offset: 0x00063804
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.GetAttachCount() == this.m_hGhostKeyParts.Count || this.IsAttachInProgress() || this.IsDetachInProgress())
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hGhostKeyParts[0].hSelectableObject, false, false);
			return;
		}
		int num = -1;
		if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				num = this.GetLeftNeighbour(hSelection.transform);
			}
		}
		else
		{
			num = this.GetRightNeighbour(hSelection.transform);
		}
		if (num != -1)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hGhostKeyParts[num].hSelectableObject, false, false);
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x000656E8 File Offset: 0x000638E8
	private int GetAttachCount()
	{
		int num = 0;
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			if (this.m_hGhostKeyParts[i].nAttachPoint != -1 && !this.m_hGhostKeyParts[i].bDetachInProgress)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x0006573C File Offset: 0x0006393C
	private bool AllAttachedAndIdle()
	{
		if (this.GetAttachCount() < this.m_hGhostKeyParts.Count)
		{
			return false;
		}
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			if (this.m_hGhostKeyParts[i].fTimeSinceAttach < this.attachTime)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x00065790 File Offset: 0x00063990
	private bool IsAttachInProgress()
	{
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			if (this.m_hGhostKeyParts[i].nAttachPoint != -1 && this.m_hGhostKeyParts[i].fTimeSinceAttach < this.attachTime)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x000657E4 File Offset: 0x000639E4
	private bool IsDetachInProgress()
	{
		if (this.m_bCloseGapInProgress)
		{
			return true;
		}
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			if (this.m_hGhostKeyParts[i].bDetachInProgress)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x00065828 File Offset: 0x00063A28
	private bool CheckSolution()
	{
		if (this.GetAttachCount() < this.m_hGhostKeyParts.Count)
		{
			return false;
		}
		for (int i = 0; i < this.m_hGhostKeyParts.Count; i++)
		{
			if (this.m_hCurrentCorrectCode[this.m_hGhostKeyParts[i].nAttachPoint] != this.m_hGhostKeyParts[i].hGameObject)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x00065898 File Offset: 0x00063A98
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		if (this.m_bCloseGapInProgress)
		{
			this.m_fTimeSinceCloseGap += fDeltaTime;
			for (int i = 0; i < this.m_hCloseGapParts.Count; i++)
			{
				GhostKeyLogic.GhostKeyPart ghostKeyPart = this.m_hCloseGapParts[i];
				float num = Mathf.Clamp01((this.m_fTimeSinceCloseGap - (float)(i + 1) * this.closeGapDelayBetween) / Mathf.Max(Mathf.Epsilon, this.closeGapTime));
				ghostKeyPart.hTransform.localPosition = Vector3.Lerp(this.attachPoints[ghostKeyPart.nAttachPoint].localPosition, this.attachPoints[ghostKeyPart.nCloseGapPoint].localPosition, this.detachTranslate.Evaluate(num));
				ghostKeyPart.hTransform.localRotation = Quaternion.Slerp(this.attachPoints[ghostKeyPart.nAttachPoint].localRotation, this.attachPoints[ghostKeyPart.nCloseGapPoint].localRotation, this.detachRotate.Evaluate(num));
			}
			if (this.m_fTimeSinceCloseGap > this.closeGapTime + (float)this.m_hCloseGapParts.Count * this.closeGapDelayBetween)
			{
				for (int j = 0; j < this.m_hCloseGapParts.Count; j++)
				{
					GhostKeyLogic.GhostKeyPart ghostKeyPart2 = this.m_hCloseGapParts[j];
					ghostKeyPart2.bDetachInProgress = false;
					ghostKeyPart2.nAttachPoint = ghostKeyPart2.nCloseGapPoint;
					ghostKeyPart2.nCloseGapPoint = -1;
				}
				this.m_hCloseGapParts.Clear();
				this.m_bCloseGapInProgress = false;
			}
		}
		for (int k = 0; k < this.m_hGhostKeyParts.Count; k++)
		{
			GhostKeyLogic.GhostKeyPart ghostKeyPart3 = this.m_hGhostKeyParts[k];
			if (ghostKeyPart3.nAttachPoint != -1)
			{
				if (ghostKeyPart3.bDetachInProgress)
				{
					ghostKeyPart3.fTimeSinceDetach += fDeltaTime;
					if (ghostKeyPart3.hTransform != null)
					{
						if (ghostKeyPart3.fTimeSinceDetach > this.detachTime)
						{
							ghostKeyPart3.nAttachPoint = -1;
							ghostKeyPart3.bDetachInProgress = false;
						}
						else
						{
							float num2 = Mathf.Clamp01(ghostKeyPart3.fTimeSinceDetach / Mathf.Max(Mathf.Epsilon, this.detachTime));
							ghostKeyPart3.hTransform.localPosition = Vector3.Lerp(this.attachPoints[ghostKeyPart3.nAttachPoint].localPosition, this.m_hKeyPartInitialTransforms[k].vPosition, this.detachTranslate.Evaluate(num2));
							ghostKeyPart3.hTransform.localRotation = Quaternion.Slerp(this.attachPoints[ghostKeyPart3.nAttachPoint].localRotation, this.m_hKeyPartInitialTransforms[k].qRotation, this.detachRotate.Evaluate(num2));
						}
					}
				}
				else if (ghostKeyPart3.nCloseGapPoint == -1 && ghostKeyPart3.fTimeSinceAttach < this.attachTime)
				{
					ghostKeyPart3.fTimeSinceAttach += fDeltaTime;
					if (ghostKeyPart3.hTransform != null)
					{
						float num3 = Mathf.Clamp01(ghostKeyPart3.fTimeSinceAttach / Mathf.Max(Mathf.Epsilon, this.attachTime));
						ghostKeyPart3.hTransform.localPosition = Vector3.Lerp(this.m_hKeyPartInitialTransforms[k].vPosition, this.attachPoints[ghostKeyPart3.nAttachPoint].localPosition, this.attachTranslate.Evaluate(num3));
						ghostKeyPart3.hTransform.localRotation = Quaternion.Slerp(this.m_hKeyPartInitialTransforms[k].qRotation, this.attachPoints[ghostKeyPart3.nAttachPoint].localRotation, this.attachRotate.Evaluate(num3));
					}
				}
			}
		}
		bool flag = this.AllAttachedAndIdle();
		if (flag && this.m_bConfirmPending)
		{
			this.m_bConfirmPending = false;
			if (this.confirmPart != null && this.confirmPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.confirmPart, this.confirmPreset, 0f, false, false, false, false);
			}
		}
		bool flag2 = this.m_hReactHandler.UpdateEvents(fDeltaTime);
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (flag2 && flag && ((!this.m_bSolved && !this.m_bFailed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.CheckSolution() || SGFW.IsDebugSolveRequested();
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			if (this.m_bSolved)
			{
				for (int l = 0; l < this.solvedEvents.Count; l++)
				{
					PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[l];
					if (puzzleSolutionEvent.hReactPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
					}
				}
				return;
			}
			if (this.confirmPart != null && this.confirmRestorePreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.confirmPart, this.confirmRestorePreset, 0f, false, false, false, false);
			}
		}
	}

	// Token: 0x04000F04 RID: 3844
	[HideInInspector]
	public GameObject[] keyParts = new GameObject[4];

	// Token: 0x04000F05 RID: 3845
	[HideInInspector]
	public Transform[] attachPoints = new Transform[4];

	// Token: 0x04000F06 RID: 3846
	[HideInInspector]
	public float attachTime = 1f;

	// Token: 0x04000F07 RID: 3847
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve attachTranslate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000F08 RID: 3848
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve attachRotate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000F09 RID: 3849
	[HideInInspector]
	public ReactPreset keyPartAttachPreset;

	// Token: 0x04000F0A RID: 3850
	[HideInInspector]
	public float detachTime = 1f;

	// Token: 0x04000F0B RID: 3851
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve detachTranslate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000F0C RID: 3852
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve detachRotate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000F0D RID: 3853
	[HideInInspector]
	public ReactPreset keyPartDetachPreset;

	// Token: 0x04000F0E RID: 3854
	[HideInInspector]
	public float closeGapTime = 0.5f;

	// Token: 0x04000F0F RID: 3855
	[HideInInspector]
	public float closeGapDelayBetween = 0.1f;

	// Token: 0x04000F10 RID: 3856
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve closeGapTranslate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000F11 RID: 3857
	[HideInInspector]
	public GameObject confirmPart;

	// Token: 0x04000F12 RID: 3858
	[HideInInspector]
	public ReactPreset confirmPreset;

	// Token: 0x04000F13 RID: 3859
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04000F14 RID: 3860
	private bool m_bConfirmPending = true;

	// Token: 0x04000F15 RID: 3861
	private float m_fTimeSinceCloseGap;

	// Token: 0x04000F16 RID: 3862
	private bool m_bCloseGapInProgress;

	// Token: 0x04000F17 RID: 3863
	private List<GhostKeyLogic.GhostKeyPart> m_hCloseGapParts = new List<GhostKeyLogic.GhostKeyPart>();

	// Token: 0x04000F18 RID: 3864
	private List<GhostKeyLogic.GhostKeyPart> m_hGhostKeyParts;

	// Token: 0x04000F19 RID: 3865
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04000F1A RID: 3866
	private List<SGTransitionData> m_hKeyPartInitialTransforms = new List<SGTransitionData>();

	// Token: 0x0200036F RID: 879
	protected class GhostKeyPart
	{
		// Token: 0x040026FE RID: 9982
		public int nAttachPoint = -1;

		// Token: 0x040026FF RID: 9983
		public int nCloseGapPoint = -1;

		// Token: 0x04002700 RID: 9984
		public float fTimeSinceAttach;

		// Token: 0x04002701 RID: 9985
		public float fTimeSinceDetach;

		// Token: 0x04002702 RID: 9986
		public bool bDetachInProgress;

		// Token: 0x04002703 RID: 9987
		public Transform hTransform;

		// Token: 0x04002704 RID: 9988
		public GameObject hGameObject;

		// Token: 0x04002705 RID: 9989
		public SelectableObject hSelectableObject;
	}
}
