using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200011E RID: 286
[RequireComponent(typeof(PuzzleView))]
public class GatePanelLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D8F RID: 3471 RVA: 0x00063CA0 File Offset: 0x00061EA0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPanelButtons = new List<GatePanelLogic.PanelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new GatePanelLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.panelButtons.Length; i++)
		{
			GatePanelLogic.PanelButton panelButton = new GatePanelLogic.PanelButton();
			panelButton.hGameObject = this.panelButtons[i];
			if (panelButton.hGameObject != null)
			{
				panelButton.hSelectableObject = panelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPanelButtons.Add(panelButton);
			hSelectableObjects.Add(panelButton.hSelectableObject);
		}
		this.OnButtonNumbersChange();
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x00063DA0 File Offset: 0x00061FA0
	public override void RandomizeSolution()
	{
		List<int> list = new List<int>();
		if (global::UnityEngine.Random.value < 0.5f)
		{
			list.Add(1);
		}
		else
		{
			list.Add((global::UnityEngine.Random.value < 0.5f) ? 0 : 2);
		}
		list.Add((global::UnityEngine.Random.value < 0.5f) ? 0 : 2);
		list.Add((global::UnityEngine.Random.value < 0.5f) ? 0 : 2);
		list.Shuffle<int>();
		for (int i = 0; i < 9; i++)
		{
			this.m_hCurrentButtonNumbers[i] = -1;
		}
		this.m_hCurrentButtonNumbers[list[0]] = global::UnityEngine.Random.Range(1010, 1693);
		this.m_hCurrentButtonNumbers[list[0]] = this.m_hCurrentButtonNumbers[list[0]] / 10 * 10 + global::UnityEngine.Random.Range(0, 4);
		this.m_hCurrentButtonNumbers[6 + list[2]] = global::UnityEngine.Random.Range(11, 99);
		this.m_hCurrentButtonNumbers[6 + list[2]] = this.m_hCurrentButtonNumbers[6 + list[2]] / 10 * 10 + (((global::UnityEngine.Random.value < 0.5f) ? 4 : 3) - this.m_hCurrentButtonNumbers[list[0]] % 10);
		this.m_hCurrentButtonNumbers[3 + list[1]] = this.m_nCurrentCorrectCode - this.m_hCurrentButtonNumbers[list[0]] - this.m_hCurrentButtonNumbers[6 + list[2]];
		List<int> list2 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
		list2.Remove(this.m_hCurrentButtonNumbers[list[0]] % 10);
		list2.Remove(this.m_hCurrentButtonNumbers[3 + list[1]] % 10);
		list2.Remove(this.m_hCurrentButtonNumbers[6 + list[2]] % 10);
		list2.Shuffle<int>();
		int num = 0;
		for (int j = 0; j < 9; j++)
		{
			if (this.m_hCurrentButtonNumbers[j] == -1)
			{
				this.m_hCurrentButtonNumbers[j] = list2[num++];
			}
		}
		List<int> list3 = new List<int>();
		if (this.m_hCurrentButtonNumbers[3 + list[1]] < 333)
		{
			list3.Add(global::UnityEngine.Random.Range(41, 59) * 10);
			list3.Add(global::UnityEngine.Random.Range(76, 98) * 10);
		}
		else if (this.m_hCurrentButtonNumbers[3 + list[1]] < 666)
		{
			list3.Add(global::UnityEngine.Random.Range(11, 27) * 10);
			list3.Add(global::UnityEngine.Random.Range(76, 98) * 10);
		}
		else
		{
			list3.Add(global::UnityEngine.Random.Range(11, 27) * 10);
			list3.Add(global::UnityEngine.Random.Range(41, 59) * 10);
		}
		int num2 = 0;
		for (int k = 0; k < 3; k++)
		{
			if (this.m_hCurrentButtonNumbers[3 + k] < 10)
			{
				List<int> list4 = this.m_hCurrentButtonNumbers;
				int num3 = 3 + k;
				list4[num3] += list3[num2++];
			}
		}
		List<int> list5 = new List<int>();
		if (this.m_hCurrentButtonNumbers[6 + list[2]] < 33)
		{
			list5.Add(global::UnityEngine.Random.Range(4, 7) * 10);
			list5.Add(global::UnityEngine.Random.Range(7, 10) * 10);
		}
		else if (this.m_hCurrentButtonNumbers[6 + list[2]] < 66)
		{
			list5.Add(global::UnityEngine.Random.Range(1, 3) * 10);
			list5.Add(global::UnityEngine.Random.Range(7, 10) * 10);
		}
		else
		{
			list5.Add(global::UnityEngine.Random.Range(1, 3) * 10);
			list5.Add(global::UnityEngine.Random.Range(4, 7) * 10);
		}
		int num4 = 0;
		for (int l = 0; l < 3; l++)
		{
			if (this.m_hCurrentButtonNumbers[6 + l] < 10)
			{
				List<int> list4 = this.m_hCurrentButtonNumbers;
				int num3 = 6 + l;
				list4[num3] += list5[num4++];
			}
		}
		int num5 = -1;
		bool flag = false;
		while (!flag)
		{
			if (this.m_hCurrentButtonNumbers[list[0]] < 1350)
			{
				num5 = global::UnityEngine.Random.Range(150, 185) * 10;
			}
			else
			{
				num5 = global::UnityEngine.Random.Range(101, 129) * 10;
			}
			for (int m = 0; m < 3; m++)
			{
				if (this.m_hCurrentButtonNumbers[m] < 10)
				{
					num5 += this.m_hCurrentButtonNumbers[m];
					break;
				}
			}
			flag = true;
			for (int n = 0; n < 3; n++)
			{
				if (Mathf.Abs(num5 + this.m_hCurrentButtonNumbers[3 + n] + this.m_hCurrentButtonNumbers[6] - this.m_nCurrentCorrectCode) < 20 || Mathf.Abs(num5 + this.m_hCurrentButtonNumbers[3 + n] + this.m_hCurrentButtonNumbers[7] - this.m_nCurrentCorrectCode) < 20 || Mathf.Abs(num5 + this.m_hCurrentButtonNumbers[3 + n] + this.m_hCurrentButtonNumbers[8] - this.m_nCurrentCorrectCode) < 20)
				{
					flag = false;
					break;
				}
			}
		}
		int num6 = 0;
		for (int num7 = 0; num7 < 3; num7++)
		{
			if (this.m_hCurrentButtonNumbers[num7] < 10)
			{
				if (num6 == 0)
				{
					this.m_hCurrentButtonNumbers[num7] = num5;
				}
				else
				{
					List<int> list4 = this.m_hCurrentButtonNumbers;
					int num3 = num7;
					list4[num3] += global::UnityEngine.Random.Range(203, 245) * 10;
				}
				num6++;
			}
		}
		for (int num8 = 0; num8 < 9; num8++)
		{
			this.panelButtonNumber[num8] = this.m_hCurrentButtonNumbers[num8].ToString();
		}
		this.OnButtonNumbersChange();
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x000643EC File Offset: 0x000625EC
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nLastButtonIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			GatePanelLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			if (panelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					panelButton.nCurrentStep = 0;
					panelButton.nRequestedStep = 0;
					panelButton.nStepDirection = 1;
				}
				if (i < 2)
				{
					panelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)panelButton.nCurrentStep * 30f);
				}
				else
				{
					panelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)panelButton.nCurrentStep * 30f, 0f, 0f);
				}
			}
		}
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x000644C0 File Offset: 0x000626C0
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			GatePanelLogic.GATEPANELSTATE gatepanelstate = (GatePanelLogic.GATEPANELSTATE)objectstate;
			for (int i = 0; i < this.m_hPanelButtons.Count; i++)
			{
				GatePanelLogic.PanelButton panelButton = this.m_hPanelButtons[i];
				panelButton.nCurrentStep = gatepanelstate.hCurrentSteps[i];
				panelButton.nRequestedStep = panelButton.nCurrentStep;
				panelButton.nStepDirection = gatepanelstate.hStepDirections[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0006453C File Offset: 0x0006273C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		GatePanelLogic.GATEPANELSTATE gatepanelstate = new GatePanelLogic.GATEPANELSTATE();
		gatepanelstate.hCurrentSteps.Clear();
		gatepanelstate.hStepDirections.Clear();
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			GatePanelLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			gatepanelstate.hCurrentSteps.Add(panelButton.nCurrentStep);
			gatepanelstate.hStepDirections.Add(panelButton.nStepDirection);
		}
		hSaveData.hObjectStates.Add(this, gatepanelstate);
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x000645B8 File Offset: 0x000627B8
	public void OnButtonNumbersChange()
	{
		if (this.correctCodeParent != null)
		{
			MeshFilter[] componentsInChildren = this.correctCodeParent.GetComponentsInChildren<MeshFilter>();
			if (componentsInChildren.Length == this.correctCode.Length)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					int num = (int)(this.correctCode[i] - '0');
					componentsInChildren[i].mesh = null;
					componentsInChildren[i].sharedMesh = this.meshSpriteNumbers[Mathf.Clamp(num, 0, this.meshSpriteNumbers.Length - 1)];
				}
			}
		}
		for (int j = 0; j < 9; j++)
		{
			GameObject gameObject = this.panelButtonNumberParent[j];
			if (gameObject != null)
			{
				MeshFilter[] componentsInChildren2 = gameObject.GetComponentsInChildren<MeshFilter>();
				if (componentsInChildren2.Length == this.panelButtonNumber[j].Length)
				{
					for (int k = 0; k < componentsInChildren2.Length; k++)
					{
						int num2 = (int)(this.panelButtonNumber[j][k] - '0');
						componentsInChildren2[k].mesh = null;
						componentsInChildren2[k].sharedMesh = this.meshSpriteNumbers[Mathf.Clamp(num2, 0, this.meshSpriteNumbers.Length - 1)];
					}
				}
			}
		}
		try
		{
			this.m_nCurrentCorrectCode = Convert.ToInt32(this.correctCode);
		}
		catch
		{
		}
		for (int l = 0; l < 9; l++)
		{
			try
			{
				this.m_hCurrentButtonNumbers[l] = Convert.ToInt32(this.panelButtonNumber[l]);
			}
			catch
			{
			}
		}
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x00064734 File Offset: 0x00062934
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			GatePanelLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			if (panelButton.hGameObject != null)
			{
				panelButton.nRequestedStep = panelButton.nCurrentStep;
				if (i < 2)
				{
					panelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)panelButton.nCurrentStep * 30f);
				}
				else
				{
					panelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)panelButton.nCurrentStep * 30f, 0f, 0f);
				}
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPanelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x00064806 File Offset: 0x00062A06
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_nLastButtonIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x00064824 File Offset: 0x00062A24
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hConfirmButton.bIsPushed)
		{
			return false;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hConfirmButton.hGameObject))
			{
				this.m_hConfirmButton.bIsPushed = true;
				if (this.confirmPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
				}
				this.m_hPuzzleView.RequestSelection(null, false, false);
				return true;
			}
		}
		else
		{
			int i = 0;
			while (i < this.m_hPanelButtons.Count)
			{
				GatePanelLogic.PanelButton panelButton = this.m_hPanelButtons[i];
				if (!(panelButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(panelButton.hGameObject))
					{
						this.m_bSnapButtonRotation = true;
						switch (panelButton.nCurrentStep)
						{
						case -1:
							panelButton.nStepDirection = 1;
							panelButton.nRequestedStep = 0;
							if (i < 2)
							{
								if (this.turnRightPreset != null)
								{
									this.m_hReactHandler.RequestEvents(panelButton.hGameObject, this.turnRightPreset, 0f, false, false, false, false);
								}
							}
							else if (this.flipDownPreset != null)
							{
								this.m_hReactHandler.RequestEvents(panelButton.hGameObject, this.flipDownPreset, 0f, false, false, false, false);
							}
							break;
						case 0:
							panelButton.nRequestedStep = panelButton.nStepDirection;
							if (i < 2)
							{
								ReactPreset reactPreset = ((panelButton.nStepDirection == 1) ? this.turnRightPreset : this.turnLeftPreset);
								if (reactPreset != null)
								{
									this.m_hReactHandler.RequestEvents(panelButton.hGameObject, reactPreset, 0f, false, false, false, false);
								}
							}
							else
							{
								ReactPreset reactPreset2 = ((panelButton.nStepDirection == 1) ? this.flipDownPreset : this.flipUpPreset);
								if (reactPreset2 != null)
								{
									this.m_hReactHandler.RequestEvents(panelButton.hGameObject, reactPreset2, 0f, false, false, false, false);
								}
							}
							break;
						case 1:
							panelButton.nStepDirection = -1;
							panelButton.nRequestedStep = 0;
							if (i < 2)
							{
								if (this.turnLeftPreset != null)
								{
									this.m_hReactHandler.RequestEvents(panelButton.hGameObject, this.turnLeftPreset, 0f, false, false, false, false);
								}
							}
							else if (this.flipUpPreset != null)
							{
								this.m_hReactHandler.RequestEvents(panelButton.hGameObject, this.flipUpPreset, 0f, false, false, false, false);
							}
							break;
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
		}
		return false;
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x00064AD8 File Offset: 0x00062CD8
	private int GetSelectedButtonIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			if (this.m_hPanelButtons[i].hGameObject != null && this.m_hPanelButtons[i].hGameObject == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x00064B30 File Offset: 0x00062D30
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_hConfirmButton.bIsPushed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPanelButtons[0].hSelectableObject, false, false);
			return;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hPanelButtons[this.m_nLastButtonIndex].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
			int num = selectedButtonIndex;
			if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT && num > 0)
				{
					num--;
				}
			}
			else if (num < this.m_hPanelButtons.Count - 1)
			{
				num++;
			}
			else
			{
				num = -1;
			}
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
				return;
			}
			if (num != selectedButtonIndex)
			{
				this.m_nLastButtonIndex = num;
				this.m_hPuzzleView.RequestSelection(this.m_hPanelButtons[num].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x00064C9C File Offset: 0x00062E9C
	private void SnapButtonRotation()
	{
		for (int i = 0; i < this.m_hPanelButtons.Count; i++)
		{
			GatePanelLogic.PanelButton panelButton = this.m_hPanelButtons[i];
			if (panelButton.hGameObject != null)
			{
				if (i < 2)
				{
					panelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)panelButton.nRequestedStep * 30f);
				}
				else
				{
					panelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)panelButton.nRequestedStep * 30f, 0f, 0f);
				}
				panelButton.nCurrentStep = panelButton.nRequestedStep;
			}
		}
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x00064D4C File Offset: 0x00062F4C
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapButtonRotation)
			{
				this.SnapButtonRotation();
				this.m_bSnapButtonRotation = false;
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_hConfirmButton.bIsPushed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = true;
				if (!SGFW.IsDebugSolveRequested() && this.m_hCurrentButtonNumbers[this.m_hPanelButtons[0].nCurrentStep + 1] + this.m_hCurrentButtonNumbers[this.m_hPanelButtons[1].nCurrentStep + 4] + this.m_hCurrentButtonNumbers[this.m_hPanelButtons[2].nCurrentStep + 7] != this.m_nCurrentCorrectCode)
				{
					this.m_bSolved = false;
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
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
	}

	// Token: 0x04000EF2 RID: 3826
	[HideInInspector]
	public GameObject[] panelButtons = new GameObject[3];

	// Token: 0x04000EF3 RID: 3827
	[HideInInspector]
	public string[] panelButtonNumber = new string[9];

	// Token: 0x04000EF4 RID: 3828
	[HideInInspector]
	public GameObject[] panelButtonNumberParent = new GameObject[9];

	// Token: 0x04000EF5 RID: 3829
	[HideInInspector]
	public ReactPreset turnLeftPreset;

	// Token: 0x04000EF6 RID: 3830
	[HideInInspector]
	public ReactPreset turnRightPreset;

	// Token: 0x04000EF7 RID: 3831
	[HideInInspector]
	public ReactPreset flipUpPreset;

	// Token: 0x04000EF8 RID: 3832
	[HideInInspector]
	public ReactPreset flipDownPreset;

	// Token: 0x04000EF9 RID: 3833
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000EFA RID: 3834
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000EFB RID: 3835
	[HideInInspector]
	public string correctCode = "1956";

	// Token: 0x04000EFC RID: 3836
	[HideInInspector]
	public GameObject correctCodeParent;

	// Token: 0x04000EFD RID: 3837
	[HideInInspector]
	public Mesh[] meshSpriteNumbers = new Mesh[10];

	// Token: 0x04000EFE RID: 3838
	private int m_nLastButtonIndex;

	// Token: 0x04000EFF RID: 3839
	private bool m_bSnapButtonRotation;

	// Token: 0x04000F00 RID: 3840
	private GatePanelLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04000F01 RID: 3841
	private List<GatePanelLogic.PanelButton> m_hPanelButtons;

	// Token: 0x04000F02 RID: 3842
	private int m_nCurrentCorrectCode;

	// Token: 0x04000F03 RID: 3843
	private List<int> m_hCurrentButtonNumbers = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	// Token: 0x0200036C RID: 876
	protected class PanelButton
	{
		// Token: 0x040026F3 RID: 9971
		public const float STEPANGLE = 30f;

		// Token: 0x040026F4 RID: 9972
		public int nCurrentStep;

		// Token: 0x040026F5 RID: 9973
		public int nRequestedStep;

		// Token: 0x040026F6 RID: 9974
		public int nStepDirection = 1;

		// Token: 0x040026F7 RID: 9975
		public GameObject hGameObject;

		// Token: 0x040026F8 RID: 9976
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200036D RID: 877
	protected class ConfirmButton
	{
		// Token: 0x040026F9 RID: 9977
		public bool bIsPushed;

		// Token: 0x040026FA RID: 9978
		public GameObject hGameObject;

		// Token: 0x040026FB RID: 9979
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200036E RID: 878
	public class GATEPANELSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E13 RID: 7699 RVA: 0x000EE4D8 File Offset: 0x000EC6D8
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.hCurrentSteps.Clear();
			this.hStepDirections.Clear();
			for (int i = 0; i < 3; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
				this.hStepDirections.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000EE52C File Offset: 0x000EC72C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			for (int i = 0; i < 3; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
				hBinaryWriter.Write(this.hStepDirections[i]);
			}
		}

		// Token: 0x040026FC RID: 9980
		public List<int> hCurrentSteps = new List<int>();

		// Token: 0x040026FD RID: 9981
		public List<int> hStepDirections = new List<int>();
	}
}
