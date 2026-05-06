using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200013E RID: 318
[RequireComponent(typeof(PuzzleView))]
public class PhoneBoothLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F5A RID: 3930 RVA: 0x0007A4B4 File Offset: 0x000786B4
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hAnimator = base.GetComponentInChildren<Animator>(true);
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.dialNumbers.Length; i++)
		{
			PhoneBoothLogic.DialNumber dialNumber = new PhoneBoothLogic.DialNumber();
			dialNumber.hGameObject = this.dialNumbers[i];
			if (dialNumber.hGameObject != null)
			{
				dialNumber.hSelectableObject = dialNumber.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hDialNumbers.Add(dialNumber);
			hSelectableObjects.Add(dialNumber.hSelectableObject);
		}
		if (this.headSet != null)
		{
			this.m_hSelectableHeadSet = this.headSet.AddComponent<SelectableObject>();
			hSelectableObjects.Add(this.m_hSelectableHeadSet);
		}
		if (this.switchHook != null)
		{
			this.m_hSelectableSwitchHook = this.switchHook.AddComponent<SelectableObject>();
			hSelectableObjects.Add(this.m_hSelectableSwitchHook);
		}
		for (int j = 0; j < this.phoneNumberSolutions.Count; j++)
		{
			PhoneBoothLogic.Solution solution = this.phoneNumberSolutions[j];
			if (solution.sNumber.Length > 0 && solution.hDefaultInteract != null && !this.m_hPhoneBook.ContainsKey(solution.sNumber))
			{
				this.m_hPhoneBook.Add(solution.sNumber, solution);
			}
		}
		for (int k = 0; k < this.phoneBookEntries.Count; k++)
		{
			PhoneBoothLogic.PhoneBookEntry phoneBookEntry = this.phoneBookEntries[k];
			string text = phoneBookEntry.sPhoneNumber.Replace(" ", "");
			if (!this.m_hPhoneBook.ContainsKey(text))
			{
				PhoneBoothLogic.Solution solution2 = new PhoneBoothLogic.Solution();
				solution2.sNumber = text;
				solution2.sLastName = phoneBookEntry.sLastName;
				solution2.hDefaultInteract = this.connectCallInteract;
				solution2.fAnswerMinTime = this.connectCallAnswerMinTime;
				solution2.fAnswerMaxTime = this.connectCallAnswerMaxTime;
				this.m_hPhoneBook.Add(text, solution2);
			}
		}
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x0007A6B8 File Offset: 0x000788B8
	public bool IsValidNumberInThePast(string sNumber)
	{
		PhoneBoothLogic.Solution solution;
		return this.m_sHausmeisterNumber == sNumber || this.m_sMailOrderNumber == sNumber || this.m_sEspressoClubNumber == sNumber || this.m_hPhoneBook.TryGetValue(sNumber, out solution);
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x0007A708 File Offset: 0x00078908
	public string GenerateUniqueSolutionNumber(out string sFormattedNumber)
	{
		List<int> list;
		string text2;
		using (new SGScopedTempList<int>(out list))
		{
			string text;
			for (;;)
			{
				if (list.Count >= 6)
				{
					text = string.Format("{0}{1}{2}{3}{4}{5}", new object[]
					{
						list[0],
						list[1],
						list[2],
						list[3],
						list[4],
						list[5]
					});
					if (text != this.m_sHausmeisterNumber && text != this.m_sMailOrderNumber && text != this.m_sEspressoClubNumber && text != this.m_sLorenzoPastNumber && !this.m_hPhoneBook.ContainsKey(text))
					{
						break;
					}
					list.Clear();
				}
				else
				{
					int num = global::UnityEngine.Random.Range(0, 10);
					if ((list.Count > 0 || (num != 1 && num != 2)) && list.GetItemCount(num) < 2)
					{
						list.Add(num);
					}
				}
			}
			sFormattedNumber = string.Format("{0}{1} {2}{3} {4}{5}", new object[]
			{
				list[0],
				list[1],
				list[2],
				list[3],
				list[4],
				list[5]
			});
			text2 = text;
		}
		return text2;
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x0007A8B8 File Offset: 0x00078AB8
	public void SetLorenzoInPastCanBeCalled(bool bLorenzoInPastCanBeCalled)
	{
		this.m_bLorenzoInPastCanBeCalled = bLorenzoInPastCanBeCalled;
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x0007A8C1 File Offset: 0x00078AC1
	public void SetLorenzoInPastNumber(string sNumber)
	{
		this.m_sLorenzoPastNumber = sNumber;
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x0007A8CC File Offset: 0x00078ACC
	public override void RandomizeSolution()
	{
		this.m_sMailOrderNumber = string.Empty;
		this.m_sMailOrderNumber = this.GenerateUniqueSolutionNumber(out this.m_sMailOrderFormattedNumber);
		this.m_sHausmeisterNumber = string.Empty;
		this.m_sHausmeisterNumber = this.GenerateUniqueSolutionNumber(out this.m_sHausmeisterFormattedNumber);
		this.m_sEspressoClubNumber = string.Empty;
		this.m_sEspressoClubNumber = this.GenerateUniqueSolutionNumber(out this.m_sEspressoClubFormattedNumber);
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x0007A930 File Offset: 0x00078B30
	public void OnMailOrderNumberShow(out string sDiff)
	{
		this.m_bMailOrderCanBeCalled = true;
		sDiff = this.m_sMailOrderFormattedNumber;
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x0007A941 File Offset: 0x00078B41
	public void OnHausmeisterNumberShow(out string sDiff)
	{
		this.m_bHausmeisterCanBeCalled = true;
		sDiff = this.m_sHausmeisterFormattedNumber;
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x0007A952 File Offset: 0x00078B52
	public void OnEspressoClubNumberShow(out string sDiff)
	{
		this.m_bEspressoClubCanBeCalled = true;
		sDiff = this.m_sEspressoClubFormattedNumber;
	}

	// Token: 0x06000F63 RID: 3939 RVA: 0x0007A964 File Offset: 0x00078B64
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		if (!bLoadState)
		{
			this.m_bMailOrderCanBeCalled = false;
			this.m_bHausmeisterCanBeCalled = false;
			this.m_bEspressoClubCanBeCalled = false;
			this.m_bLorenzoInPastCanBeCalled = false;
		}
		this.m_nPreSelectedNumber = 0;
		this.m_bSwitchHookIsPushed = false;
		this.solvedInteract = null;
		this.m_sEnteredPhoneNumber = string.Empty;
		this.m_fDialWheelStateTime = 0f;
		this.m_nDialWheelState = PhoneBoothLogic.DialWheelState.Idle;
		this.dialToneSound.Stop(true, 0f, true);
		this.busyToneSound.Stop(true, 0f, true);
		this.phoneCallSound.Stop(true, 0f, true);
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x0007AA00 File Offset: 0x00078C00
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			PhoneBoothLogic.PHONEBOOTHLOGICSTATE phoneboothlogicstate = (PhoneBoothLogic.PHONEBOOTHLOGICSTATE)objectstate;
			this.m_bMailOrderCanBeCalled = phoneboothlogicstate.bMailOrderCanBeCalled;
			this.m_bHausmeisterCanBeCalled = phoneboothlogicstate.bHausmeisterCanBeCalled;
			this.m_bEspressoClubCanBeCalled = phoneboothlogicstate.bEspressoClubCanBeCalled;
			this.m_bLorenzoInPastCanBeCalled = phoneboothlogicstate.bLorenzoInPastCanBeCalled;
		}
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x0007AA54 File Offset: 0x00078C54
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		PhoneBoothLogic.PHONEBOOTHLOGICSTATE phoneboothlogicstate = new PhoneBoothLogic.PHONEBOOTHLOGICSTATE();
		phoneboothlogicstate.bMailOrderCanBeCalled = this.m_bMailOrderCanBeCalled;
		phoneboothlogicstate.bHausmeisterCanBeCalled = this.m_bHausmeisterCanBeCalled;
		phoneboothlogicstate.bEspressoClubCanBeCalled = this.m_bEspressoClubCanBeCalled;
		phoneboothlogicstate.bLorenzoInPastCanBeCalled = this.m_bLorenzoInPastCanBeCalled;
		hSaveData.hObjectStates.Add(this, phoneboothlogicstate);
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x0007AAA4 File Offset: 0x00078CA4
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nPreSelectedNumber = 0;
		this.m_bSwitchHookIsPushed = false;
		this.solvedInteract = null;
		this.m_sEnteredPhoneNumber = string.Empty;
		this.m_hAnimator.Play("DownToUp", 0, 0f);
		this.m_fDialWheelStateTime = 0f;
		this.m_nDialWheelState = PhoneBoothLogic.DialWheelState.Idle;
		this.m_hPuzzleView.RequestSelection(this.m_hDialNumbers[0].hSelectableObject, true, true);
		this.dialToneSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
		this.dialToneSound.PlayDedicated(0f, 0f);
		this.busyToneSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
		this.phoneCallSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x0007AB5C File Offset: 0x00078D5C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.dialToneSound.Stop(true, 0f, false);
		this.busyToneSound.Stop(true, 0f, false);
		this.phoneCallSound.Stop(true, 0f, false);
		if (this.m_hSelectableHeadSet != null)
		{
			this.m_hSelectableHeadSet.SetSelected(false, true);
		}
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x0007ABC0 File Offset: 0x00078DC0
	public override SelectableObject GetLookAtSelection()
	{
		SelectableObject currentSelection = this.m_hPuzzleView.GetCurrentSelection();
		if (this.m_bSwitchHookIsPushed || currentSelection == this.m_hSelectableSwitchHook)
		{
			return this.m_hSelectableHeadSet;
		}
		if (currentSelection != null)
		{
			return currentSelection;
		}
		if (this.m_nPreSelectedNumber == -1)
		{
			return null;
		}
		return this.m_hDialNumbers[this.m_nPreSelectedNumber].hSelectableObject;
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x0007AC24 File Offset: 0x00078E24
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bSwitchHookIsPushed || this.m_nDialWheelState != PhoneBoothLogic.DialWheelState.Idle)
		{
			return false;
		}
		if (hSelection.gameObject == this.switchHook)
		{
			this.m_bSwitchHookIsPushed = true;
			this.m_fTimeSinceSolutionAttempt = 0f;
			this.m_hAnimator.CrossFadeInFixedTime("UpToDown", 0.1f, 0);
			this.hangUpSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (this.m_hSelectableHeadSet != null)
			{
				this.m_hSelectableHeadSet.SetSelected(false, false);
			}
		}
		else
		{
			int dialNumberIndex = this.GetDialNumberIndex(hSelection.gameObject);
			this.m_fDialWheelStateTime = 0f;
			this.m_nDialWheelState = PhoneBoothLogic.DialWheelState.Dial;
			this.m_nPreSelectedNumber = dialNumberIndex;
			if (this.dialWheelSpinPresets[dialNumberIndex] != null)
			{
				this.m_hReactHandler.RequestEvents(this.dialWheel, this.dialWheelSpinPresets[dialNumberIndex], 0f, false, false, false, false);
			}
			this.dialToneSound.Stop(true, 0f, false);
			this.m_sEnteredPhoneNumber += dialNumberIndex.ToString();
			this.m_hPuzzleView.RequestSelection(null, false, false);
		}
		return false;
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x0007AD88 File Offset: 0x00078F88
	private int GetDialNumberIndex(GameObject hObject)
	{
		for (int i = 0; i < this.dialNumbers.Length; i++)
		{
			if (this.dialNumbers[i] != null && this.dialNumbers[i] == hObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x0007ADCC File Offset: 0x00078FCC
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bSwitchHookIsPushed || this.m_nDialWheelState != PhoneBoothLogic.DialWheelState.Idle)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hDialNumbers[0].hSelectableObject, false, false);
			return;
		}
		int dialNumberIndex = this.GetDialNumberIndex(hSelection.gameObject);
		int num = dialNumberIndex;
		bool flag = hSelection.gameObject == this.switchHook;
		bool flag2 = flag;
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			if (!flag)
			{
				this.m_nPreSelectedNumber = num;
				num = -1;
				flag2 = true;
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			if (!flag && num > 0)
			{
				num--;
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			if (flag)
			{
				num = this.m_nPreSelectedNumber;
				flag2 = false;
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			if (!flag && num < this.dialNumbers.Length - 1)
			{
				num++;
			}
			break;
		}
		if (num == dialNumberIndex && flag2 == flag)
		{
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		if (num != -1)
		{
			if (this.m_hSelectableHeadSet != null)
			{
				this.m_hSelectableHeadSet.SetSelected(false, false);
			}
			this.m_hPuzzleView.RequestSelection(this.m_hDialNumbers[num].hSelectableObject, false, false);
			return;
		}
		if (this.m_hSelectableHeadSet != null)
		{
			this.m_hSelectableHeadSet.SetSelected(true, false);
		}
		this.m_hPuzzleView.RequestSelection(this.m_hSelectableSwitchHook, false, false);
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x0007AF4C File Offset: 0x0007914C
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fDialWheelStateTime += fDeltaTime;
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSwitchHookIsPushed)
			{
				if (this.m_fTimeSinceSolutionAttempt > this.failedDelay)
				{
					this.m_bFailed = true;
					return;
				}
			}
			else
			{
				switch (this.m_nDialWheelState)
				{
				case PhoneBoothLogic.DialWheelState.Dial:
					this.m_fDialWheelStateTime = 0f;
					this.m_nDialWheelState = PhoneBoothLogic.DialWheelState.Rest;
					return;
				case PhoneBoothLogic.DialWheelState.Rest:
					if (this.m_fDialWheelStateTime > this.dialWheelResetDelay)
					{
						this.m_fDialWheelStateTime = 0f;
						this.m_nDialWheelState = PhoneBoothLogic.DialWheelState.Release;
						if (this.dialWheelResetPresets[this.m_nPreSelectedNumber] != null)
						{
							this.m_hReactHandler.RequestEvents(this.dialWheel, this.dialWheelResetPresets[this.m_nPreSelectedNumber], 0f, false, false, false, false);
							return;
						}
					}
					break;
				case PhoneBoothLogic.DialWheelState.Release:
				{
					this.m_fDialWheelStateTime = 0f;
					this.m_nDialWheelState = PhoneBoothLogic.DialWheelState.Idle;
					if (this.m_bMailOrderCanBeCalled && this.m_sEnteredPhoneNumber.CompareTo(this.m_sMailOrderNumber) == 0)
					{
						this.m_sEnteredPhoneNumber = "[MAILORDER]";
					}
					if (this.m_bHausmeisterCanBeCalled && this.m_sEnteredPhoneNumber.CompareTo(this.m_sHausmeisterNumber) == 0)
					{
						this.m_sEnteredPhoneNumber = "[HAUSMEISTER]";
					}
					if (this.m_bLorenzoInPastCanBeCalled && this.m_sEnteredPhoneNumber.CompareTo(this.m_sLorenzoPastNumber) == 0)
					{
						this.m_sEnteredPhoneNumber = "[LORENZOPAST]";
					}
					if (this.m_bEspressoClubCanBeCalled && this.m_sEnteredPhoneNumber.CompareTo(this.m_sEspressoClubNumber) == 0)
					{
						this.m_sEnteredPhoneNumber = "[ESPRESSOCLUB]";
					}
					PhoneBoothLogic.Solution solution;
					if (this.m_hPhoneBook.TryGetValue(this.m_sEnteredPhoneNumber, out solution))
					{
						bool flag = solution.bUseBusyTone;
						this.solvedInteract = solution.hDefaultInteract;
						this.solvedDelay = global::UnityEngine.Random.Range(solution.fAnswerMinTime, solution.fAnswerMaxTime);
						InteractHandler.Instance.SetPhoneBookName(solution.sLastName);
						for (int i = 0; i < solution.hAlternateSolutions.Count; i++)
						{
							PhoneBoothLogic.AlternateSolution alternateSolution = solution.hAlternateSolutions[i];
							if (InteractHandler.Instance.HasFlag(alternateSolution.sFlag) && alternateSolution.hAlternateInteract != null)
							{
								flag = alternateSolution.bUseBusyTone;
								this.solvedInteract = alternateSolution.hAlternateInteract;
								this.solvedDelay = global::UnityEngine.Random.Range(alternateSolution.fAnswerMinTime, alternateSolution.fAnswerMaxTime);
								break;
							}
						}
						this.m_bSolved = true;
						base.OnSolutionAttempt();
						this.dialToneSound.Stop(true, 0f, false);
						if (flag)
						{
							this.busyToneSound.PlayDedicated(0f, 0f);
							return;
						}
						this.phoneCallSound.PlayDedicated(0f, 0f);
						return;
					}
					else
					{
						this.m_hPuzzleView.RequestSelection(this.m_hDialNumbers[this.m_nPreSelectedNumber].hSelectableObject, true, false);
					}
					break;
				}
				default:
					return;
				}
			}
		}
	}

	// Token: 0x04001138 RID: 4408
	public bool phoneNumberSolutionFoldOut;

	// Token: 0x04001139 RID: 4409
	public List<PhoneBoothLogic.Solution> phoneNumberSolutions = new List<PhoneBoothLogic.Solution>();

	// Token: 0x0400113A RID: 4410
	public bool phoneBookEntriesFoldOut;

	// Token: 0x0400113B RID: 4411
	public List<PhoneBoothLogic.PhoneBookEntry> phoneBookEntries = new List<PhoneBoothLogic.PhoneBookEntry>();

	// Token: 0x0400113C RID: 4412
	public bool phoneSetupFoldOut;

	// Token: 0x0400113D RID: 4413
	public Interact connectCallInteract;

	// Token: 0x0400113E RID: 4414
	public float connectCallAnswerMinTime = 3f;

	// Token: 0x0400113F RID: 4415
	public float connectCallAnswerMaxTime = 5f;

	// Token: 0x04001140 RID: 4416
	public SGScriptAudio dialToneSound = new SGScriptAudio();

	// Token: 0x04001141 RID: 4417
	public SGScriptAudio busyToneSound = new SGScriptAudio();

	// Token: 0x04001142 RID: 4418
	public SGScriptAudio phoneCallSound = new SGScriptAudio();

	// Token: 0x04001143 RID: 4419
	public SGScriptAudio hangUpSound = new SGScriptAudio();

	// Token: 0x04001144 RID: 4420
	public GameObject headSet;

	// Token: 0x04001145 RID: 4421
	public GameObject switchHook;

	// Token: 0x04001146 RID: 4422
	public GameObject dialWheel;

	// Token: 0x04001147 RID: 4423
	public ReactPreset[] dialWheelSpinPresets = new ReactPreset[10];

	// Token: 0x04001148 RID: 4424
	public float dialWheelResetDelay = 0.5f;

	// Token: 0x04001149 RID: 4425
	public ReactPreset[] dialWheelResetPresets = new ReactPreset[10];

	// Token: 0x0400114A RID: 4426
	public GameObject[] dialNumbers = new GameObject[10];

	// Token: 0x0400114B RID: 4427
	private Animator m_hAnimator;

	// Token: 0x0400114C RID: 4428
	private string m_sEnteredPhoneNumber = string.Empty;

	// Token: 0x0400114D RID: 4429
	private const string TEXTTAG_MAILORDER = "[MAILORDER]";

	// Token: 0x0400114E RID: 4430
	private const string TEXTTAG_HAUSMEISTER = "[HAUSMEISTER]";

	// Token: 0x0400114F RID: 4431
	private const string TEXTTAG_LORENZOPAST = "[LORENZOPAST]";

	// Token: 0x04001150 RID: 4432
	private const string TEXTTAG_ESPRESSOCLUB = "[ESPRESSOCLUB]";

	// Token: 0x04001151 RID: 4433
	private bool m_bMailOrderCanBeCalled;

	// Token: 0x04001152 RID: 4434
	private string m_sMailOrderNumber = "invalid";

	// Token: 0x04001153 RID: 4435
	private string m_sMailOrderFormattedNumber = "00 00 00";

	// Token: 0x04001154 RID: 4436
	private bool m_bHausmeisterCanBeCalled;

	// Token: 0x04001155 RID: 4437
	private string m_sHausmeisterNumber = "invalid";

	// Token: 0x04001156 RID: 4438
	private string m_sHausmeisterFormattedNumber = "00 00 00";

	// Token: 0x04001157 RID: 4439
	private bool m_bLorenzoInPastCanBeCalled;

	// Token: 0x04001158 RID: 4440
	private string m_sLorenzoPastNumber = "invalid";

	// Token: 0x04001159 RID: 4441
	private bool m_bEspressoClubCanBeCalled;

	// Token: 0x0400115A RID: 4442
	private string m_sEspressoClubNumber = "invalid";

	// Token: 0x0400115B RID: 4443
	private string m_sEspressoClubFormattedNumber = "00 00 00";

	// Token: 0x0400115C RID: 4444
	private Dictionary<string, PhoneBoothLogic.Solution> m_hPhoneBook = new Dictionary<string, PhoneBoothLogic.Solution>();

	// Token: 0x0400115D RID: 4445
	private int m_nPreSelectedNumber;

	// Token: 0x0400115E RID: 4446
	private bool m_bSwitchHookIsPushed;

	// Token: 0x0400115F RID: 4447
	private SelectableObject m_hSelectableHeadSet;

	// Token: 0x04001160 RID: 4448
	private SelectableObject m_hSelectableSwitchHook;

	// Token: 0x04001161 RID: 4449
	private float m_fDialWheelStateTime;

	// Token: 0x04001162 RID: 4450
	private PhoneBoothLogic.DialWheelState m_nDialWheelState;

	// Token: 0x04001163 RID: 4451
	private List<PhoneBoothLogic.DialNumber> m_hDialNumbers = new List<PhoneBoothLogic.DialNumber>();

	// Token: 0x020003AC RID: 940
	[Serializable]
	public class Solution
	{
		// Token: 0x040027D7 RID: 10199
		public string sNumber = string.Empty;

		// Token: 0x040027D8 RID: 10200
		public string sLastName = string.Empty;

		// Token: 0x040027D9 RID: 10201
		public bool bUseBusyTone;

		// Token: 0x040027DA RID: 10202
		public float fAnswerMinTime = 2f;

		// Token: 0x040027DB RID: 10203
		public float fAnswerMaxTime = 2f;

		// Token: 0x040027DC RID: 10204
		public Interact hDefaultInteract;

		// Token: 0x040027DD RID: 10205
		public List<PhoneBoothLogic.AlternateSolution> hAlternateSolutions = new List<PhoneBoothLogic.AlternateSolution>();
	}

	// Token: 0x020003AD RID: 941
	[Serializable]
	public class AlternateSolution
	{
		// Token: 0x040027DE RID: 10206
		public string sFlag = string.Empty;

		// Token: 0x040027DF RID: 10207
		public bool bUseBusyTone;

		// Token: 0x040027E0 RID: 10208
		public float fAnswerMinTime = 2f;

		// Token: 0x040027E1 RID: 10209
		public float fAnswerMaxTime = 2f;

		// Token: 0x040027E2 RID: 10210
		public Interact hAlternateInteract;
	}

	// Token: 0x020003AE RID: 942
	[Serializable]
	public class PhoneBookEntry
	{
		// Token: 0x040027E3 RID: 10211
		public string sLastName = string.Empty;

		// Token: 0x040027E4 RID: 10212
		public string sFirstName = string.Empty;

		// Token: 0x040027E5 RID: 10213
		public string sAdress = string.Empty;

		// Token: 0x040027E6 RID: 10214
		public bool bIsCustomNumber;

		// Token: 0x040027E7 RID: 10215
		public string sPhoneNumber = string.Empty;
	}

	// Token: 0x020003AF RID: 943
	protected class DialNumber
	{
		// Token: 0x040027E8 RID: 10216
		public GameObject hGameObject;

		// Token: 0x040027E9 RID: 10217
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003B0 RID: 944
	private enum DialWheelState
	{
		// Token: 0x040027EB RID: 10219
		Idle,
		// Token: 0x040027EC RID: 10220
		Dial,
		// Token: 0x040027ED RID: 10221
		Rest,
		// Token: 0x040027EE RID: 10222
		Release
	}

	// Token: 0x020003B1 RID: 945
	public class PHONEBOOTHLOGICSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E6E RID: 7790 RVA: 0x000EEF3E File Offset: 0x000ED13E
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bMailOrderCanBeCalled = hBinaryReader.ReadBoolean();
			this.bHausmeisterCanBeCalled = hBinaryReader.ReadBoolean();
			this.bEspressoClubCanBeCalled = hBinaryReader.ReadBoolean();
			this.bLorenzoInPastCanBeCalled = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000EEF70 File Offset: 0x000ED170
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bMailOrderCanBeCalled);
			hBinaryWriter.Write(this.bHausmeisterCanBeCalled);
			hBinaryWriter.Write(this.bEspressoClubCanBeCalled);
			hBinaryWriter.Write(this.bLorenzoInPastCanBeCalled);
		}

		// Token: 0x040027EF RID: 10223
		public bool bMailOrderCanBeCalled;

		// Token: 0x040027F0 RID: 10224
		public bool bHausmeisterCanBeCalled;

		// Token: 0x040027F1 RID: 10225
		public bool bEspressoClubCanBeCalled;

		// Token: 0x040027F2 RID: 10226
		public bool bLorenzoInPastCanBeCalled;
	}
}
