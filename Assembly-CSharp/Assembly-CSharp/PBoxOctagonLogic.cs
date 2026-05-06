using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000133 RID: 307
[RequireComponent(typeof(PuzzleView))]
public class PBoxOctagonLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EC9 RID: 3785 RVA: 0x00073AF8 File Offset: 0x00071CF8
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxOctagonLogic.PushButton>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.correctCode);
		for (int i = 0; i < this.wallPaintingsInScene.Length; i++)
		{
			if (!(this.wallPaintingsInScene[i] == null))
			{
				SGTransitionData sgtransitionData = new SGTransitionData();
				sgtransitionData.CopyFromTransform(this.wallPaintingsInScene[i].transform);
				this.m_hWallPaintingInitialTransforms.Add(sgtransitionData);
			}
		}
		for (int j = 0; j < this.roofPaintingsInScene.Length; j++)
		{
			if (!(this.roofPaintingsInScene[j] == null))
			{
				SGTransitionData sgtransitionData2 = new SGTransitionData();
				sgtransitionData2.CopyFromTransform(this.roofPaintingsInScene[j].transform);
				this.m_hRoofPaintingInitialTransforms.Add(sgtransitionData2);
			}
		}
		hSelectableObjects = new List<SelectableObject>();
		for (int k = 0; k < this.pushButtons.Length; k++)
		{
			PBoxOctagonLogic.PushButton pushButton = new PBoxOctagonLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[k];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00073C41 File Offset: 0x00071E41
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.wallPaintingsInScene);
		hNonBatchableObjects.AddRange(this.roofPaintingsInScene);
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x00073C5C File Offset: 0x00071E5C
	public override void RandomizeSolution()
	{
		if (this.m_hWallPaintingInitialTransforms.Count != this.wallPaintingsInScene.Length)
		{
			return;
		}
		if (this.m_hRoofPaintingInitialTransforms.Count != this.roofPaintingsInScene.Length)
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
		List<int> list2 = new List<int>(this.wallPaintingsInScene.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.wallPaintingsInScene.Length, list, ref list2, 1);
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != -1)
			{
				this.m_hCurrentCorrectCode.Add(this.pushButtons[list2[list[j]]]);
			}
		}
		for (int k = 0; k < this.wallPaintingsInScene.Length; k++)
		{
			this.m_hWallPaintingInitialTransforms[list2[k]].CopyToTransform(this.wallPaintingsInScene[k].transform);
		}
		for (int l = 0; l < this.roofPaintingsInScene.Length; l++)
		{
			this.m_hRoofPaintingInitialTransforms[list2[l]].CopyToTransform(this.roofPaintingsInScene[l].transform);
		}
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x00073DB3 File Offset: 0x00071FB3
	public override bool UseCustomLookAtSelection()
	{
		return true;
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x00073DB8 File Offset: 0x00071FB8
	public override void ApplyCustomLookAtSelection(PuzzleView.PuzzleViewCamera hPuzzleCamera, out Vector3 vCameraPosition, out Quaternion qCameraRotation)
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		vCameraPosition = position;
		qCameraRotation = Quaternion.identity;
		vCameraPosition += transform.right * hPuzzleCamera.vPositionOffset.x;
		vCameraPosition += transform.up * hPuzzleCamera.vPositionOffset.y;
		vCameraPosition += transform.forward * (hPuzzleCamera.vPositionOffset.z + Mathf.Epsilon);
		vCameraPosition = SGVector3Helpers.RotateAround(vCameraPosition, base.transform.position, base.transform.up, this.m_fCurrentRevolve);
		qCameraRotation = Quaternion.LookRotation(position - vCameraPosition, Vector3.up);
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x00073EAC File Offset: 0x000720AC
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x00073EF5 File Offset: 0x000720F5
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x00073EF7 File Offset: 0x000720F7
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x00073EFC File Offset: 0x000720FC
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
		this.m_fCurrentRevolve = (this.m_fTargetRevolve = this.GetRevolveBasedOnSelection());
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x00073F50 File Offset: 0x00072150
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
		}
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x00073F8C File Offset: 0x0007218C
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
			PBoxOctagonLogic.PushButton pushButton = this.m_hPushButtons[i];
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

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00074114 File Offset: 0x00072314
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

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00074158 File Offset: 0x00072358
	private float GetRevolveBasedOnSelection()
	{
		float num = 0f;
		int i = 0;
		while (i < this.m_hPushButtons.Count)
		{
			if (this.m_hPushButtons[i].hSelectableObject != null && this.m_hPushButtons[i].hSelectableObject.IsSelected())
			{
				if (i <= 4)
				{
					num = (float)(5 - i) * -this.selectionRevolveAngle;
					break;
				}
				if (i - 5 > 4)
				{
					break;
				}
				num = (float)(i - 4) * this.selectionRevolveAngle;
				break;
			}
			else
			{
				i++;
			}
		}
		return num;
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x000741DC File Offset: 0x000723DC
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
			this.m_fTargetRevolve = this.GetRevolveBasedOnSelection();
			return;
		}
		int buttonIndex = this.GetButtonIndex(hSelection.gameObject);
		int num = buttonIndex;
		if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT && num > 0)
			{
				num--;
			}
		}
		else if (num < this.pushButtons.Length - 1)
		{
			num++;
		}
		if (num != buttonIndex)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
			this.m_fTargetRevolve = this.GetRevolveBasedOnSelection();
			return;
		}
		interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x000742D8 File Offset: 0x000724D8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fCurrentRevolve = Mathf.Lerp(this.m_fCurrentRevolve, this.m_fTargetRevolve, fDeltaTime * this.selectionRevolveLerp);
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_nConfirmCount == this.m_hCurrentCorrectCode.Count) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.m_nCorrectCount == this.m_nConfirmCount || SGFW.IsDebugSolveRequested();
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
			bool flag = false;
			for (int j = 0; j < this.m_hPushButtons.Count; j++)
			{
				PBoxOctagonLogic.PushButton pushButton = this.m_hPushButtons[j];
				if (pushButton.bIsPushed && this.pushRestorePreset != null)
				{
					InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
					this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushRestorePreset, 0f, false, false, flag, false);
					pushButton.hSelectableObject.RequestAdditiveAmbience(0f, this.pushRestorePreset.GetShortestDelay(), interactShared.puzzleViewAntilightFadeTime);
					flag = true;
				}
			}
		}
	}

	// Token: 0x04001089 RID: 4233
	[HideInInspector]
	public float selectionRevolveAngle = 15f;

	// Token: 0x0400108A RID: 4234
	[HideInInspector]
	public float selectionRevolveLerp = 3f;

	// Token: 0x0400108B RID: 4235
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[10];

	// Token: 0x0400108C RID: 4236
	[HideInInspector]
	public GameObject[] wallPaintingsInScene = new GameObject[10];

	// Token: 0x0400108D RID: 4237
	[HideInInspector]
	public GameObject[] roofPaintingsInScene = new GameObject[10];

	// Token: 0x0400108E RID: 4238
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x0400108F RID: 4239
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x04001090 RID: 4240
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x04001091 RID: 4241
	[HideInInspector]
	public GameObject[] correctCode = new GameObject[4];

	// Token: 0x04001092 RID: 4242
	private int m_nConfirmCount;

	// Token: 0x04001093 RID: 4243
	private int m_nCorrectCount;

	// Token: 0x04001094 RID: 4244
	private List<PBoxOctagonLogic.PushButton> m_hPushButtons;

	// Token: 0x04001095 RID: 4245
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04001096 RID: 4246
	private List<SGTransitionData> m_hWallPaintingInitialTransforms = new List<SGTransitionData>();

	// Token: 0x04001097 RID: 4247
	private List<SGTransitionData> m_hRoofPaintingInitialTransforms = new List<SGTransitionData>();

	// Token: 0x04001098 RID: 4248
	private float m_fTargetRevolve;

	// Token: 0x04001099 RID: 4249
	private float m_fCurrentRevolve;

	// Token: 0x0200039A RID: 922
	protected class PushButton
	{
		// Token: 0x040027A1 RID: 10145
		public bool bIsPushed;

		// Token: 0x040027A2 RID: 10146
		public GameObject hGameObject;

		// Token: 0x040027A3 RID: 10147
		public SelectableObject hSelectableObject;
	}
}
