using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000125 RID: 293
[RequireComponent(typeof(PuzzleView))]
public class JournalPuzzleLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000DFE RID: 3582 RVA: 0x00068AE4 File Offset: 0x00066CE4
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(0, 0);
		this.m_hAnimator = base.GetComponentInChildren<Animator>(true);
		this.m_hConfirmButtons = new List<JournalPuzzleLogic.ConfirmButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hLunarWheel = new JournalPuzzleLogic.LunarWheel();
		this.m_hLunarWheel.hGameObject = this.lunarWheel;
		if (this.m_hLunarWheel.hGameObject != null)
		{
			Quaternion localRotation = this.m_hLunarWheel.hGameObject.transform.localRotation;
			this.m_hLunarWheel.fInitialRotation = this.GetClosestLunarPhaseAngle(Vector3.SignedAngle(Vector3.forward, localRotation * Vector3.forward, Vector3.up));
			this.m_hLunarWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, this.m_hLunarWheel.fInitialRotation, 0f);
			this.m_hLunarWheel.hSelectableObject = this.m_hLunarWheel.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hLunarWheel.hSelectableObject);
		for (int i = 0; i < this.confirmButtons.Length; i++)
		{
			JournalPuzzleLogic.ConfirmButton confirmButton = new JournalPuzzleLogic.ConfirmButton();
			confirmButton.hGameObject = this.confirmButtons[i];
			confirmButton.hSelectableObject = confirmButton.hGameObject.AddComponent<SelectableObject>();
			this.m_hConfirmButtons.Add(confirmButton);
			hSelectableObjects.Add(confirmButton.hSelectableObject);
		}
		if (this.hintInteract != null)
		{
			Interact interact = this.hintInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		}
		for (int j = 0; j < 5; j++)
		{
			this.m_hCurrentLunarDates.Add(new DateTime(2014, 1, 10));
			this.m_hCurrentCorrectCode.Add((int)this.ResolveDateToLunarPhase(this.m_hCurrentLunarDates[j].Month, this.m_hCurrentLunarDates[j].Day));
		}
		this.RefreshLunarDateStrings();
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x00068CE8 File Offset: 0x00066EE8
	public void RefreshLunarDateStrings()
	{
		this.m_hCurrentLunarDatesAsString.Clear();
		int i = 0;
		int count = this.m_hCurrentLunarDates.Count;
		while (i < count)
		{
			this.m_hCurrentLunarDatesAsString.Add(SGTextHandler.GetMonthAndDayString(this.m_hCurrentLunarDates[i]));
			i++;
		}
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x00068D34 File Offset: 0x00066F34
	private void OnInteractBegin(Interact hInteract)
	{
		if (this.m_bPuzzleCanBeSolved)
		{
			return;
		}
		List<int> list = new List<int>(5);
		List<int> list2 = new List<int>(5);
		this.m_hCurrentCorrectCode.Clear();
		while (this.m_hCurrentCorrectCode.Count < 5)
		{
			list2.Clear();
			list2.Add(1);
			while (list2.Count < 5)
			{
				list2.AddUnique(global::UnityEngine.Random.Range(1, 13));
			}
			list.Clear();
			list.Add(10);
			while (list.Count < 5)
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
			this.m_hCurrentLunarDates.Clear();
			for (int i = 0; i < 5; i++)
			{
				this.m_hCurrentLunarDates.Add(new DateTime(2014, list2[i], list[i]));
			}
			this.m_hCurrentLunarDates.Shuffle<DateTime>();
			this.RefreshLunarDateStrings();
			this.m_hCurrentCorrectCode.Clear();
			for (int j = 0; j < 5; j++)
			{
				int num = (int)this.ResolveDateToLunarPhase(this.m_hCurrentLunarDates[j].Month, this.m_hCurrentLunarDates[j].Day);
				if (this.m_hCurrentCorrectCode.GetItemCount(num) < 2)
				{
					this.m_hCurrentCorrectCode.Add(num);
				}
			}
		}
		this.m_bPuzzleCanBeSolved = true;
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x00068FA0 File Offset: 0x000671A0
	public string GetLunarDate(FuzzyLogic.GameplayTextID nID)
	{
		string text = string.Empty;
		switch (nID)
		{
		case FuzzyLogic.GameplayTextID.LunarDate01:
			text = this.m_hCurrentLunarDatesAsString[0];
			break;
		case FuzzyLogic.GameplayTextID.LunarDate02:
			text = this.m_hCurrentLunarDatesAsString[1];
			break;
		case FuzzyLogic.GameplayTextID.LunarDate03:
			text = this.m_hCurrentLunarDatesAsString[2];
			break;
		case FuzzyLogic.GameplayTextID.LunarDate04:
			text = this.m_hCurrentLunarDatesAsString[3];
			break;
		case FuzzyLogic.GameplayTextID.LunarDate05:
			text = this.m_hCurrentLunarDatesAsString[4];
			break;
		}
		return text;
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0006901C File Offset: 0x0006721C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hEnteredCode.Clear();
		for (int i = 0; i < this.m_hConfirmButtons.Count; i++)
		{
			this.m_hConfirmButtons[i].bIsPushed = false;
			if (this.m_hConfirmButtons[i].hGameObject != null)
			{
				this.m_hConfirmButtons[i].hSelectableObject.SetSelected(i == 0, false);
			}
		}
		this.lunarWheelLoopSound.Stop(true, 0f, true);
		if (this.m_hAnimator != null)
		{
			this.m_hAnimator.Play("Reset", 0, 0f);
		}
		if (!bLoadState)
		{
			this.m_bPuzzleCanBeSolved = false;
			if (this.m_hLunarWheel.hGameObject != null)
			{
				this.m_hLunarWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, this.m_hLunarWheel.fInitialRotation, 0f);
			}
			if (this.lunarWheelSceneObject != null)
			{
				this.lunarWheelSceneObject.transform.localRotation = this.m_hLunarWheel.hGameObject.transform.localRotation;
			}
		}
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x0006914C File Offset: 0x0006734C
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			JournalPuzzleLogic.JOURNALLOGICSTATE journallogicstate = (JournalPuzzleLogic.JOURNALLOGICSTATE)objectstate;
			this.m_bPuzzleCanBeSolved = journallogicstate.bPuzzleCanBeSolved;
			this.m_hCurrentCorrectCode.Clear();
			for (int i = 0; i < journallogicstate.nCorrectCodeLength; i++)
			{
				this.m_hCurrentCorrectCode.Add(journallogicstate.hCurrentCorrectCode[i]);
			}
			this.m_hCurrentLunarDates.Clear();
			for (int j = 0; j < journallogicstate.nLunarDateCount; j++)
			{
				this.m_hCurrentLunarDates.Add(new DateTime(journallogicstate.hCurrentLunarDates[j]));
			}
			this.RefreshLunarDateStrings();
			if (this.m_hLunarWheel.hGameObject != null)
			{
				this.m_hLunarWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, journallogicstate.fLunarWheelRotation, 0f);
			}
			if (this.lunarWheelSceneObject != null)
			{
				this.lunarWheelSceneObject.transform.localRotation = this.m_hLunarWheel.hGameObject.transform.localRotation;
			}
		}
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x00069260 File Offset: 0x00067460
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		JournalPuzzleLogic.JOURNALLOGICSTATE journallogicstate = new JournalPuzzleLogic.JOURNALLOGICSTATE();
		journallogicstate.bPuzzleCanBeSolved = this.m_bPuzzleCanBeSolved;
		journallogicstate.nCorrectCodeLength = this.m_hCurrentCorrectCode.Count;
		for (int i = 0; i < journallogicstate.nCorrectCodeLength; i++)
		{
			journallogicstate.hCurrentCorrectCode.Add(this.m_hCurrentCorrectCode[i]);
		}
		journallogicstate.nLunarDateCount = this.m_hCurrentLunarDates.Count;
		for (int j = 0; j < journallogicstate.nLunarDateCount; j++)
		{
			journallogicstate.hCurrentLunarDates.Add(this.m_hCurrentLunarDates[j].Ticks);
		}
		journallogicstate.fLunarWheelRotation = this.GetCurrentLunarRotation();
		hSaveData.hObjectStates.Add(this, journallogicstate);
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x00069314 File Offset: 0x00067514
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_fTickSoundDelay = 0f;
		this.m_fLoopSoundVolume = 0f;
		this.m_fTimeSinceMovement = 0f;
		if (this.m_hLunarWheel.hGameObject != null)
		{
			this.m_hLunarWheel.fCurrentRotateSpeed = 0f;
		}
		if (this.lunarWheelLoopSound.CanPlay())
		{
			this.lunarWheelLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.lunarWheelLoopSound.PlayDedicated(0f, 0f);
			this.lunarWheelLoopSound.SetVolume(0f);
		}
		this.m_hPuzzleView.RequestSelection(this.m_hLunarWheel.hSelectableObject, true, true);
		for (int i = 0; i < this.m_hConfirmButtons.Count; i++)
		{
			if (this.m_hConfirmButtons[i].hGameObject != null)
			{
				this.m_hConfirmButtons[i].hSelectableObject.SetSelected(i == 0, false);
			}
		}
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x00069410 File Offset: 0x00067610
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hEnteredCode.Clear();
		for (int i = 0; i < this.m_hConfirmButtons.Count; i++)
		{
			this.m_hConfirmButtons[i].bIsPushed = false;
		}
		if (this.m_hAnimator != null)
		{
			this.m_hAnimator.Play("Reset", 0, 0f);
		}
		this.lunarWheelLoopSound.Stop(true, 0f, false);
		if (this.lunarWheelSceneObject != null)
		{
			this.lunarWheelSceneObject.transform.localRotation = this.m_hLunarWheel.hGameObject.transform.localRotation;
		}
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x000694C0 File Offset: 0x000676C0
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hEnteredCode.Count == this.m_hCurrentCorrectCode.Count)
		{
			return false;
		}
		JournalPuzzleLogic.ConfirmButton confirmButton = this.m_hConfirmButtons[this.m_hEnteredCode.Count];
		confirmButton.bIsPushed = true;
		this.m_hEnteredCode.Add((int)this.GetCurrentLunarPhase());
		for (int i = 0; i < this.m_hConfirmButtons.Count; i++)
		{
			if (this.m_hConfirmButtons[i].hGameObject != null)
			{
				this.m_hConfirmButtons[i].hSelectableObject.SetSelected(i == this.m_hEnteredCode.Count, false);
			}
		}
		if (this.confirmPushPreset != null)
		{
			this.m_hReactHandler.RequestEvents(confirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
		}
		return true;
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x000695B2 File Offset: 0x000677B2
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x000695B4 File Offset: 0x000677B4
	private float GetCurrentLunarRotation()
	{
		float num = 0f;
		if (this.m_hLunarWheel != null)
		{
			Quaternion localRotation = this.m_hLunarWheel.hGameObject.transform.localRotation;
			for (num = Vector3.SignedAngle(Vector3.forward, localRotation * Vector3.forward, Vector3.up); num < 0f; num += 360f)
			{
			}
			num -= (float)((int)(num / 360f) * 360);
		}
		return num;
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x00069625 File Offset: 0x00067825
	private float GetClosestLunarPhaseAngle(float fAngle)
	{
		fAngle -= this.lunarWheelVisualOffset;
		if (fAngle >= 337.5f || fAngle <= 22.5f)
		{
			return this.lunarWheelVisualOffset;
		}
		return SGFW.GameUtils.SnapToClosest(fAngle, 45f) + this.lunarWheelVisualOffset;
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x0006965C File Offset: 0x0006785C
	private JournalPuzzleLogic.LunarPhase GetCurrentLunarPhase()
	{
		float num = this.GetClosestLunarPhaseAngle(this.GetCurrentLunarRotation()) - this.lunarWheelVisualOffset;
		return JournalPuzzleLogic.LunarPhase.Full + (int)(num / 45f);
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x00069688 File Offset: 0x00067888
	private JournalPuzzleLogic.LunarPhase ResolveDateToLunarPhase(int nMonth, int nDay)
	{
		JournalPuzzleLogic.LunarPhase lunarPhase = JournalPuzzleLogic.LunarPhase.Unknown;
		switch (nMonth)
		{
		case 1:
			switch (nDay)
			{
			case 1:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 9:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 17:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 23:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			}
			break;
		case 2:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 8:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 15:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			}
			break;
		case 3:
			switch (nDay)
			{
			case 1:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 2:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 10:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 16:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 23:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			}
			break;
		case 4:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 8:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 15:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			}
			break;
		case 5:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 7:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 14:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			}
			break;
		case 6:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 6:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 13:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 20:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 28:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 29:
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			}
			break;
		case 7:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 5:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 12:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 20:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 27:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 28:
			case 29:
			case 30:
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			}
			break;
		case 8:
			switch (nDay)
			{
			case 1:
			case 2:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 3:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 11:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 19:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 26:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			}
			break;
		case 9:
			switch (nDay)
			{
			case 1:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 9:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 17:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 24:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			}
			break;
		case 10:
			switch (nDay)
			{
			case 1:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 9:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 17:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 23:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			}
			break;
		case 11:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 7:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 15:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 22:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 29:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 30:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			}
			break;
		case 12:
			switch (nDay)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			case 7:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Dark;
				break;
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right25;
				break;
			case 15:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right50;
				break;
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Right75;
				break;
			case 21:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Full;
				break;
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left75;
				break;
			case 29:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left50;
				break;
			case 30:
			case 31:
				lunarPhase = JournalPuzzleLogic.LunarPhase.Left25;
				break;
			}
			break;
		}
		return lunarPhase;
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x00069FEC File Offset: 0x000681EC
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		if (this.m_hPuzzleView.GetTimeSinceActivate() < 0.3f)
		{
			return;
		}
		float num = ((this.m_hEnteredCode.Count < this.m_hCurrentCorrectCode.Count) ? FuzzyGameState.LoreleiState.l_hLoreleiInput.m_hMove.m_vInput.x : 0f);
		this.m_fTickSoundDelay -= fDeltaTime;
		if (this.m_hLunarWheel.hGameObject != null)
		{
			this.m_hLunarWheel.fCurrentRotateSpeed = Mathf.Lerp(this.m_hLunarWheel.fCurrentRotateSpeed, this.lunarWheelRotateSpeed * num, fDeltaTime * this.lunarWheelRotateLerp);
			float currentLunarRotation = this.GetCurrentLunarRotation();
			if (Mathf.Abs(this.m_hLunarWheel.fCurrentRotateSpeed) < 1f)
			{
				this.m_fTimeSinceMovement += fDeltaTime;
				float closestLunarPhaseAngle = this.GetClosestLunarPhaseAngle(currentLunarRotation);
				Quaternion quaternion = this.m_hLunarWheel.hGameObject.transform.localRotation;
				Quaternion quaternion2 = Quaternion.Euler(0f, closestLunarPhaseAngle, 0f);
				quaternion = Quaternion.Slerp(quaternion, quaternion2, fDeltaTime * Mathf.Clamp(this.m_fTimeSinceMovement / this.lunarWheelAdjustLerpFadeTime, this.lunarWheelAdjustLerpMin, this.lunarWheelAdjustLerpMax));
				this.m_hLunarWheel.hGameObject.transform.localRotation = quaternion;
			}
			else
			{
				this.m_fTimeSinceMovement = 0f;
				this.m_hLunarWheel.hGameObject.transform.Rotate(Vector3.up, this.m_hLunarWheel.fCurrentRotateSpeed * fDeltaTime);
			}
			float num2 = this.GetCurrentLunarRotation() - currentLunarRotation;
			this.m_hLunarWheel.fCurrentTickAngle -= Mathf.Abs(num2);
			if (this.m_hLunarWheel.fCurrentTickAngle < 0f)
			{
				this.m_hLunarWheel.fCurrentTickAngle += 10f;
				if (this.m_fTickSoundDelay < 0f)
				{
					this.m_fTickSoundDelay = 0.1f;
					this.lunarWheelTickSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				}
			}
			float num3 = Mathf.Abs(this.m_hLunarWheel.fCurrentRotateSpeed);
			float num4 = ((num3 > 1f) ? Mathf.Min(num3 / this.lunarWheelRotateSpeed, 1f) : 0f);
			this.m_fLoopSoundVolume = Mathf.Lerp(this.m_fLoopSoundVolume, num4, fDeltaTime * 20f);
			this.lunarWheelLoopSound.SetVolume(this.m_fLoopSoundVolume);
		}
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_hEnteredCode.Count == this.m_hCurrentCorrectCode.Count) || (!this.m_bSolved && SGFW.IsDebugSolveRequested())))
		{
			this.m_bSolved = this.m_bPuzzleCanBeSolved;
			if (!SGFW.IsDebugSolveRequested())
			{
				for (int i = 0; i < this.m_hEnteredCode.Count; i++)
				{
					if (this.m_hEnteredCode[i] != this.m_hCurrentCorrectCode[i])
					{
						this.m_bSolved = false;
					}
				}
			}
			else
			{
				this.m_bSolved = true;
			}
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (this.m_bSolved)
			{
				if (this.m_hAnimator != null)
				{
					this.m_hAnimator.Play("Open", 0, 0f);
				}
				for (int j = 0; j < this.solvedEvents.Count; j++)
				{
					PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[j];
					if (puzzleSolutionEvent.hReactPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
					}
				}
				return;
			}
			for (int k = 0; k < this.m_hConfirmButtons.Count; k++)
			{
				JournalPuzzleLogic.ConfirmButton confirmButton = this.m_hConfirmButtons[k];
				if (this.confirmRestorePreset != null)
				{
					this.m_hReactHandler.RequestEvents(confirmButton.hGameObject, this.confirmRestorePreset, 0f, false, false, k > 0, false);
				}
			}
		}
	}

	// Token: 0x04000F68 RID: 3944
	[HideInInspector]
	public Interact hintInteract;

	// Token: 0x04000F69 RID: 3945
	[HideInInspector]
	public GameObject lunarWheel;

	// Token: 0x04000F6A RID: 3946
	[HideInInspector]
	public float lunarWheelRotateSpeed = 360f;

	// Token: 0x04000F6B RID: 3947
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float lunarWheelRotateLerp = 12f;

	// Token: 0x04000F6C RID: 3948
	[HideInInspector]
	[SGClampInt(1, 30, false)]
	public int lunarWheelTickAngle = 15;

	// Token: 0x04000F6D RID: 3949
	[HideInInspector]
	public SGScriptAudio lunarWheelTickSound = new SGScriptAudio();

	// Token: 0x04000F6E RID: 3950
	[HideInInspector]
	public SGScriptAudio lunarWheelLoopSound = new SGScriptAudio();

	// Token: 0x04000F6F RID: 3951
	[HideInInspector]
	public float lunarWheelVisualOffset = 15f;

	// Token: 0x04000F70 RID: 3952
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float lunarWheelAdjustLerpMin = 1f;

	// Token: 0x04000F71 RID: 3953
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float lunarWheelAdjustLerpMax = 12f;

	// Token: 0x04000F72 RID: 3954
	[HideInInspector]
	[Min(0.01f)]
	public float lunarWheelAdjustLerpFadeTime = 0.1f;

	// Token: 0x04000F73 RID: 3955
	[HideInInspector]
	public GameObject[] confirmButtons = new GameObject[5];

	// Token: 0x04000F74 RID: 3956
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000F75 RID: 3957
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04000F76 RID: 3958
	[HideInInspector]
	public GameObject lunarWheelSceneObject;

	// Token: 0x04000F77 RID: 3959
	private JournalPuzzleLogic.LunarWheel m_hLunarWheel;

	// Token: 0x04000F78 RID: 3960
	private List<JournalPuzzleLogic.ConfirmButton> m_hConfirmButtons;

	// Token: 0x04000F79 RID: 3961
	private bool m_bPuzzleCanBeSolved;

	// Token: 0x04000F7A RID: 3962
	private List<int> m_hEnteredCode = new List<int>();

	// Token: 0x04000F7B RID: 3963
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x04000F7C RID: 3964
	private List<DateTime> m_hCurrentLunarDates = new List<DateTime>();

	// Token: 0x04000F7D RID: 3965
	private List<string> m_hCurrentLunarDatesAsString = new List<string>();

	// Token: 0x04000F7E RID: 3966
	private float m_fTickSoundDelay;

	// Token: 0x04000F7F RID: 3967
	private float m_fLoopSoundVolume;

	// Token: 0x04000F80 RID: 3968
	private float m_fTimeSinceMovement;

	// Token: 0x04000F81 RID: 3969
	private Animator m_hAnimator;

	// Token: 0x04000F82 RID: 3970
	private const float MOON_HALF_ANGLESPAN = 22.5f;

	// Token: 0x02000378 RID: 888
	private enum LunarPhase
	{
		// Token: 0x0400271F RID: 10015
		Unknown = -1,
		// Token: 0x04002720 RID: 10016
		Full,
		// Token: 0x04002721 RID: 10017
		Left75,
		// Token: 0x04002722 RID: 10018
		Left50,
		// Token: 0x04002723 RID: 10019
		Left25,
		// Token: 0x04002724 RID: 10020
		Dark,
		// Token: 0x04002725 RID: 10021
		Right25,
		// Token: 0x04002726 RID: 10022
		Right50,
		// Token: 0x04002727 RID: 10023
		Right75
	}

	// Token: 0x02000379 RID: 889
	protected class LunarWheel
	{
		// Token: 0x04002728 RID: 10024
		public float fInitialRotation;

		// Token: 0x04002729 RID: 10025
		public float fCurrentTickAngle = 10f;

		// Token: 0x0400272A RID: 10026
		public float fCurrentRotateSpeed;

		// Token: 0x0400272B RID: 10027
		public GameObject hGameObject;

		// Token: 0x0400272C RID: 10028
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200037A RID: 890
	protected class ConfirmButton
	{
		// Token: 0x0400272D RID: 10029
		public bool bIsPushed;

		// Token: 0x0400272E RID: 10030
		public GameObject hGameObject;

		// Token: 0x0400272F RID: 10031
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200037B RID: 891
	public class JOURNALLOGICSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E25 RID: 7717 RVA: 0x000EE71C File Offset: 0x000EC91C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bPuzzleCanBeSolved = hBinaryReader.ReadBoolean();
			this.hCurrentCorrectCode.Clear();
			this.nCorrectCodeLength = hBinaryReader.ReadInt32();
			for (int i = 0; i < this.nCorrectCodeLength; i++)
			{
				this.hCurrentCorrectCode.Add(hBinaryReader.ReadInt32());
			}
			this.hCurrentLunarDates.Clear();
			this.nLunarDateCount = hBinaryReader.ReadInt32();
			for (int j = 0; j < this.nLunarDateCount; j++)
			{
				this.hCurrentLunarDates.Add(hBinaryReader.ReadInt64());
			}
			this.fLunarWheelRotation = hBinaryReader.ReadSingle();
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x000EE7B4 File Offset: 0x000EC9B4
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bPuzzleCanBeSolved);
			hBinaryWriter.Write(this.nCorrectCodeLength);
			for (int i = 0; i < this.nCorrectCodeLength; i++)
			{
				hBinaryWriter.Write(this.hCurrentCorrectCode[i]);
			}
			hBinaryWriter.Write(this.nLunarDateCount);
			for (int j = 0; j < this.nLunarDateCount; j++)
			{
				hBinaryWriter.Write(this.hCurrentLunarDates[j]);
			}
			hBinaryWriter.Write(this.fLunarWheelRotation);
		}

		// Token: 0x04002730 RID: 10032
		public bool bPuzzleCanBeSolved;

		// Token: 0x04002731 RID: 10033
		public int nCorrectCodeLength;

		// Token: 0x04002732 RID: 10034
		public List<int> hCurrentCorrectCode = new List<int>();

		// Token: 0x04002733 RID: 10035
		public int nLunarDateCount;

		// Token: 0x04002734 RID: 10036
		public List<long> hCurrentLunarDates = new List<long>();

		// Token: 0x04002735 RID: 10037
		public float fLunarWheelRotation;
	}
}
