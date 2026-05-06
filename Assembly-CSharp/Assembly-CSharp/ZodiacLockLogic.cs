using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200014A RID: 330
[RequireComponent(typeof(PuzzleView))]
public class ZodiacLockLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06001019 RID: 4121 RVA: 0x00082BF0 File Offset: 0x00080DF0
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x00082BF4 File Offset: 0x00080DF4
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<ZodiacLockLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new ZodiacLockLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmAnimator = this.m_hConfirmButton.hGameObject.GetComponentInChildren<Animator>(true);
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
			hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		}
		if (this.confirmHighlight != null)
		{
			this.m_hConfirmHighlight = this.confirmHighlight.AddComponent<SelectableObject>();
			hSelectableObjects.Add(this.m_hConfirmHighlight);
		}
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			ZodiacLockLogic.WheelButton wheelButton = new ZodiacLockLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
				if (this.noHighlightRenderers != null && this.noHighlightRenderers.Count > 0)
				{
					wheelButton.hSelectableObject.Init(this.noHighlightRenderers);
				}
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		for (int j = 0; j < this.wheelSpinShakes.Count; j++)
		{
			if (this.wheelSpinShakes[j] != null)
			{
				this.m_hWheelSpinShakes.Add(this.wheelSpinShakes[j]);
			}
		}
		this.SnapWheelRotation();
		if (this.hintInteract != null)
		{
			Interact interact = this.hintInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		}
		this.m_hCurrentBirthDates.Add(new DateTime(2014, 1, 1));
		this.m_hCurrentBirthDates.Add(new DateTime(2014, 2, 2));
		this.m_hCurrentBirthDates.Add(new DateTime(2014, 3, 3));
		this.m_hCurrentBirthDates.Add(new DateTime(2014, 4, 4));
		this.RefreshBirthDateStrings();
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00082E5C File Offset: 0x0008105C
	public void RefreshBirthDateStrings()
	{
		this.m_hCurrentBirthDatesAsString.Clear();
		int i = 0;
		int count = this.m_hCurrentBirthDates.Count;
		while (i < count)
		{
			this.m_hCurrentBirthDatesAsString.Add(SGTextHandler.GetMonthAndDayString(this.m_hCurrentBirthDates[i]));
			i++;
		}
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00082EA8 File Offset: 0x000810A8
	private void OnInteractBegin(Interact hInteract)
	{
		if (this.m_bPuzzleCanBeSolved)
		{
			return;
		}
		List<int> list = new List<int>(4);
		List<int> list2 = new List<int>(4);
		bool flag = false;
		while (!flag)
		{
			list2.Clear();
			while (list2.Count < 4)
			{
				list2.AddUnique(global::UnityEngine.Random.Range(1, 13));
			}
			list.Clear();
			while (list.Count < 4)
			{
				switch (list2[list.Count])
				{
				case 1:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				case 2:
					list.AddUnique(global::UnityEngine.Random.Range(1, 29));
					break;
				case 3:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				case 4:
					list.AddUnique(global::UnityEngine.Random.Range(1, 31));
					break;
				case 5:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				case 6:
					list.AddUnique(global::UnityEngine.Random.Range(1, 31));
					break;
				case 7:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				case 8:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				case 9:
					list.AddUnique(global::UnityEngine.Random.Range(1, 31));
					break;
				case 10:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				case 11:
					list.AddUnique(global::UnityEngine.Random.Range(1, 31));
					break;
				case 12:
					list.AddUnique(global::UnityEngine.Random.Range(1, 32));
					break;
				}
			}
			this.m_hCurrentCorrectCode.Clear();
			for (int i = 0; i < 4; i++)
			{
				this.m_hCurrentCorrectCode.Add(this.GetZodiacIndex(list2[i], list[i]));
			}
			this.m_hCurrentBirthDates.Clear();
			for (int j = 0; j < 4; j++)
			{
				this.m_hCurrentBirthDates.Add(new DateTime(2014, list2[j], list[j]));
			}
			this.RefreshBirthDateStrings();
			int num = 0;
			for (int k = 0; k < this.m_hWheelButtons.Count; k++)
			{
				if (this.m_hWheelButtons[k].nCurrentStep == this.m_hCurrentCorrectCode[k])
				{
					num++;
				}
			}
			flag = num < 2;
		}
		this.m_bPuzzleCanBeSolved = true;
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x00083104 File Offset: 0x00081304
	private int GetZodiacIndex(int nMonth, int nDay)
	{
		int num = -1;
		switch (nMonth)
		{
		case 1:
			num = ((nDay > 19) ? 10 : 9);
			break;
		case 2:
			num = ((nDay > 18) ? 11 : 10);
			break;
		case 3:
			num = ((nDay > 20) ? 0 : 11);
			break;
		case 4:
			num = ((nDay > 19) ? 1 : 0);
			break;
		case 5:
			num = ((nDay > 20) ? 2 : 1);
			break;
		case 6:
			num = ((nDay > 21) ? 3 : 2);
			break;
		case 7:
			num = ((nDay > 22) ? 4 : 3);
			break;
		case 8:
			num = ((nDay > 22) ? 5 : 4);
			break;
		case 9:
			num = ((nDay > 22) ? 6 : 5);
			break;
		case 10:
			num = ((nDay > 23) ? 7 : 6);
			break;
		case 11:
			num = ((nDay > 21) ? 8 : 7);
			break;
		case 12:
			num = ((nDay > 21) ? 9 : 8);
			break;
		}
		return num;
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x000831E8 File Offset: 0x000813E8
	public string GetBirthDate(FuzzyLogic.GameplayTextID nID)
	{
		string text = string.Empty;
		switch (nID)
		{
		case FuzzyLogic.GameplayTextID.LorenzoDate:
			text = this.m_hCurrentBirthDatesAsString[0];
			break;
		case FuzzyLogic.GameplayTextID.RenateDate:
			text = this.m_hCurrentBirthDatesAsString[1];
			break;
		case FuzzyLogic.GameplayTextID.RenzoDate:
			text = this.m_hCurrentBirthDatesAsString[2];
			break;
		case FuzzyLogic.GameplayTextID.LoreleiDate:
			text = this.m_hCurrentBirthDatesAsString[3];
			break;
		}
		return text;
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00083250 File Offset: 0x00081450
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmed = false;
		this.m_bDebugSolveRequested = false;
		this.m_bDebugSolveConfirmed = false;
		if (this.m_hConfirmAnimator != null)
		{
			this.m_hConfirmAnimator.Play("ZodiacCylinderReset", 0, 0f);
		}
		if (this.m_hConfirmHighlight != null)
		{
			this.m_hConfirmHighlight.SetSelected(false, false);
		}
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			ZodiacLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)wheelButton.nCurrentStep * 30f);
				if (this.wheelsInRoom[i] != null)
				{
					this.wheelsInRoom[i].localRotation = wheelButton.hGameObject.transform.localRotation;
				}
			}
		}
		if (!bLoadState)
		{
			this.m_bPuzzleCanBeSolved = false;
		}
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x00083360 File Offset: 0x00081560
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ZodiacLockLogic.ZODIACLOCKSTATE zodiaclockstate = (ZodiacLockLogic.ZODIACLOCKSTATE)objectstate;
			this.m_bPuzzleCanBeSolved = zodiaclockstate.bPuzzleCanBeSolved;
			for (int i = 0; i < this.m_hWheelButtons.Count; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = zodiaclockstate.hCurrentSteps[i];
			}
			this.m_hCurrentCorrectCode.Clear();
			for (int j = 0; j < zodiaclockstate.nCorrectCodeLength; j++)
			{
				this.m_hCurrentCorrectCode.Add(zodiaclockstate.hCurrentCorrectCode[j]);
			}
			this.m_hCurrentBirthDates.Clear();
			for (int k = 0; k < zodiaclockstate.nBirthDateCount; k++)
			{
				this.m_hCurrentBirthDates.Add(new DateTime(zodiaclockstate.hCurrentBirthDates[k]));
			}
			this.RefreshBirthDateStrings();
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x00083444 File Offset: 0x00081644
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ZodiacLockLogic.ZODIACLOCKSTATE zodiaclockstate = new ZodiacLockLogic.ZODIACLOCKSTATE();
		zodiaclockstate.bPuzzleCanBeSolved = this.m_bPuzzleCanBeSolved;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			ZodiacLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			zodiaclockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		zodiaclockstate.nCorrectCodeLength = this.m_hCurrentCorrectCode.Count;
		for (int j = 0; j < zodiaclockstate.nCorrectCodeLength; j++)
		{
			zodiaclockstate.hCurrentCorrectCode.Add(this.m_hCurrentCorrectCode[j]);
		}
		zodiaclockstate.nBirthDateCount = this.m_hCurrentBirthDates.Count;
		for (int k = 0; k < zodiaclockstate.nBirthDateCount; k++)
		{
			zodiaclockstate.hCurrentBirthDates.Add(this.m_hCurrentBirthDates[k].Ticks);
		}
		hSaveData.hObjectStates.Add(this, zodiaclockstate);
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00083524 File Offset: 0x00081724
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			ZodiacLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)wheelButton.nCurrentStep * 30f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[3].hSelectableObject, true, true);
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x000835BB File Offset: 0x000817BB
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bConfirmed = false;
		if (this.m_hConfirmHighlight != null)
		{
			this.m_hConfirmHighlight.SetSelected(false, false);
		}
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x000835E8 File Offset: 0x000817E8
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hConfirmButton.hGameObject))
			{
				this.m_bConfirmed = true;
				if (this.confirmPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
				}
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.m_hConfirmHighlight != null)
				{
					this.m_hConfirmHighlight.SetSelected(false, false);
				}
				return true;
			}
		}
		else
		{
			int num = 0;
			this.m_hWheelSpinShakes.Shuffle<ReactPreset>();
			for (int i = 0; i < this.m_hWheelButtons.Count; i++)
			{
				ZodiacLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
				if (wheelButton.hSelectableObject != hSelection && num < this.m_hWheelSpinShakes.Count)
				{
					this.m_hReactHandler.RequestEvents(wheelButton.hGameObject, this.m_hWheelSpinShakes[num++], 0f, false, true, false, false);
				}
			}
			int j = 0;
			while (j < this.m_hWheelButtons.Count)
			{
				ZodiacLockLogic.WheelButton wheelButton2 = this.m_hWheelButtons[j];
				if (!(wheelButton2.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(wheelButton2.hGameObject))
					{
						this.m_bSnapWheelRotation = true;
						if (this.wheelSpinPreset != null)
						{
							this.m_hReactHandler.RequestEvents(wheelButton2.hGameObject, this.wheelSpinPreset, 0f, false, false, false, false);
						}
						return true;
					}
					break;
				}
				else
				{
					j++;
				}
			}
		}
		return false;
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x000837A4 File Offset: 0x000819A4
	private int GetSelectedWheelIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			if (this.wheelButtons[i] != null && this.wheelButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x000837E8 File Offset: 0x000819E8
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (hSelection != null)
		{
			if (this.m_hConfirmButton.hSelectableObject == hSelection)
			{
				if (nInput != SGMenuNavigator.INPUTDIR.UP && nInput != SGMenuNavigator.INPUTDIR.RIGHT)
				{
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[3].hSelectableObject, false, false);
				if (this.m_hConfirmHighlight != null)
				{
					this.m_hConfirmHighlight.SetSelected(false, false);
					return;
				}
			}
			else
			{
				int selectedWheelIndex = this.GetSelectedWheelIndex(hSelection.gameObject);
				int num = selectedWheelIndex;
				if (nInput - SGMenuNavigator.INPUTDIR.UP > 1)
				{
					if (nInput - SGMenuNavigator.INPUTDIR.DOWN <= 1)
					{
						if (num < this.wheelButtons.Length - 1)
						{
							num++;
						}
						else
						{
							num = -1;
						}
					}
				}
				else if (num > 0)
				{
					num--;
				}
				if (num != -1)
				{
					if (num != selectedWheelIndex)
					{
						this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[num].hSelectableObject, false, false);
					}
					else
					{
						interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					}
					if (this.m_hConfirmHighlight != null)
					{
						this.m_hConfirmHighlight.SetSelected(false, false);
						return;
					}
				}
				else
				{
					this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
					if (this.m_hConfirmHighlight != null)
					{
						this.m_hConfirmHighlight.SetSelected(true, false);
						return;
					}
				}
			}
		}
		else
		{
			this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, false, false);
		}
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x000839A0 File Offset: 0x00081BA0
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			ZodiacLockLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.forward); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 30f) % 12;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 30f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, num);
				if (this.wheelsInRoom[i] != null)
				{
					this.wheelsInRoom[i].localRotation = wheelButton.hGameObject.transform.localRotation;
				}
			}
		}
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00083AC0 File Offset: 0x00081CC0
	private bool CheckSolution()
	{
		if (!this.m_bPuzzleCanBeSolved || this.m_hCurrentCorrectCode.Count == 0)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			if (this.m_hWheelButtons[i].nCurrentStep == this.m_hCurrentCorrectCode[i])
			{
				num++;
			}
		}
		return num == this.m_hCurrentCorrectCode.Count;
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00083B30 File Offset: 0x00081D30
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (!this.m_bDebugSolveRequested)
		{
			this.m_bDebugSolveRequested = SGFW.IsDebugSolveRequested();
		}
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapWheelRotation)
			{
				this.SnapWheelRotation();
				this.m_bSnapWheelRotation = false;
			}
			if (!this.m_bConfirmed && this.m_bDebugSolveRequested)
			{
				this.m_bConfirmed = true;
				this.m_bDebugSolveConfirmed = true;
				if (this.confirmPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
				}
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.m_hConfirmHighlight != null)
				{
					this.m_hConfirmHighlight.SetSelected(false, false);
					return;
				}
			}
			else if (!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed)
			{
				this.m_bSolved = true;
				if (!this.m_bDebugSolveConfirmed)
				{
					this.m_bSolved = this.CheckSolution();
				}
				this.m_bFailed = !this.m_bSolved;
				this.m_bDebugSolveRequested = false;
				this.m_bDebugSolveConfirmed = false;
				base.OnSolutionAttempt();
				if (this.m_bSolved)
				{
					if (this.m_hConfirmAnimator != null)
					{
						this.m_hConfirmAnimator.Play("ZodiacCylinder", 0, 0f);
					}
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
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmRestorePreset, 0f, false, false, false, false);
				}
			}
		}
	}

	// Token: 0x0400124F RID: 4687
	[HideInInspector]
	public Interact hintInteract;

	// Token: 0x04001250 RID: 4688
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[4];

	// Token: 0x04001251 RID: 4689
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04001252 RID: 4690
	[HideInInspector]
	public List<ReactPreset> wheelSpinShakes = new List<ReactPreset>();

	// Token: 0x04001253 RID: 4691
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04001254 RID: 4692
	[HideInInspector]
	public GameObject confirmHighlight;

	// Token: 0x04001255 RID: 4693
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04001256 RID: 4694
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04001257 RID: 4695
	[HideInInspector]
	public List<Renderer> noHighlightRenderers;

	// Token: 0x04001258 RID: 4696
	[HideInInspector]
	public Transform[] wheelsInRoom = new Transform[4];

	// Token: 0x04001259 RID: 4697
	private bool m_bConfirmed;

	// Token: 0x0400125A RID: 4698
	private bool m_bSnapWheelRotation;

	// Token: 0x0400125B RID: 4699
	private ZodiacLockLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x0400125C RID: 4700
	private List<ZodiacLockLogic.WheelButton> m_hWheelButtons;

	// Token: 0x0400125D RID: 4701
	private List<ReactPreset> m_hWheelSpinShakes = new List<ReactPreset>();

	// Token: 0x0400125E RID: 4702
	private Animator m_hConfirmAnimator;

	// Token: 0x0400125F RID: 4703
	private SelectableObject m_hConfirmHighlight;

	// Token: 0x04001260 RID: 4704
	private bool m_bPuzzleCanBeSolved;

	// Token: 0x04001261 RID: 4705
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x04001262 RID: 4706
	private List<DateTime> m_hCurrentBirthDates = new List<DateTime>();

	// Token: 0x04001263 RID: 4707
	private List<string> m_hCurrentBirthDatesAsString = new List<string>();

	// Token: 0x04001264 RID: 4708
	private bool m_bDebugSolveRequested;

	// Token: 0x04001265 RID: 4709
	private bool m_bDebugSolveConfirmed;

	// Token: 0x020003CB RID: 971
	protected class WheelButton
	{
		// Token: 0x0400284D RID: 10317
		public const float STEPANGLE = 30f;

		// Token: 0x0400284E RID: 10318
		public int nCurrentStep = -1;

		// Token: 0x0400284F RID: 10319
		public int nInitialStep = -1;

		// Token: 0x04002850 RID: 10320
		public GameObject hGameObject;

		// Token: 0x04002851 RID: 10321
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003CC RID: 972
	protected class ConfirmButton
	{
		// Token: 0x04002852 RID: 10322
		public GameObject hGameObject;

		// Token: 0x04002853 RID: 10323
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003CD RID: 973
	public class ZODIACLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E95 RID: 7829 RVA: 0x000EF488 File Offset: 0x000ED688
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bPuzzleCanBeSolved = hBinaryReader.ReadBoolean();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < 4; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
			this.hCurrentCorrectCode.Clear();
			this.nCorrectCodeLength = hBinaryReader.ReadInt32();
			for (int j = 0; j < this.nCorrectCodeLength; j++)
			{
				this.hCurrentCorrectCode.Add(hBinaryReader.ReadInt32());
			}
			this.hCurrentBirthDates.Clear();
			this.nBirthDateCount = hBinaryReader.ReadInt32();
			for (int k = 0; k < this.nBirthDateCount; k++)
			{
				this.hCurrentBirthDates.Add(hBinaryReader.ReadInt64());
			}
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x000EF53C File Offset: 0x000ED73C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bPuzzleCanBeSolved);
			for (int i = 0; i < 4; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
			hBinaryWriter.Write(this.nCorrectCodeLength);
			for (int j = 0; j < this.nCorrectCodeLength; j++)
			{
				hBinaryWriter.Write(this.hCurrentCorrectCode[j]);
			}
			hBinaryWriter.Write(this.nBirthDateCount);
			for (int k = 0; k < this.nBirthDateCount; k++)
			{
				hBinaryWriter.Write(this.hCurrentBirthDates[k]);
			}
		}

		// Token: 0x04002854 RID: 10324
		public bool bPuzzleCanBeSolved;

		// Token: 0x04002855 RID: 10325
		public List<int> hCurrentSteps = new List<int>();

		// Token: 0x04002856 RID: 10326
		public int nCorrectCodeLength;

		// Token: 0x04002857 RID: 10327
		public List<int> hCurrentCorrectCode = new List<int>();

		// Token: 0x04002858 RID: 10328
		public int nBirthDateCount;

		// Token: 0x04002859 RID: 10329
		public List<long> hCurrentBirthDates = new List<long>();
	}
}
