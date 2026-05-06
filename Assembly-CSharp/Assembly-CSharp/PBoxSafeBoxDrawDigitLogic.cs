using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000137 RID: 311
[RequireComponent(typeof(PuzzleView))]
public class PBoxSafeBoxDrawDigitLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000EFF RID: 3839 RVA: 0x000763EC File Offset: 0x000745EC
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PBoxSafeBoxDrawDigitLogic.PushButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			PBoxSafeBoxDrawDigitLogic.PushButton pushButton = new PBoxSafeBoxDrawDigitLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[i];
			if (pushButton.hGameObject != null)
			{
				if (pushButton.hGameObject.transform.childCount > 0)
				{
					pushButton.hChildLight = pushButton.hGameObject.transform.GetChild(0).gameObject;
					if (pushButton.hChildLight != null)
					{
						pushButton.hChildLight.SetActive(false);
					}
				}
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
		this.m_hEnterButton = new PBoxSafeBoxDrawDigitLogic.SafeBoxButton();
		this.m_hEnterButton.hGameObject = this.enterButton;
		if (this.m_hEnterButton.hGameObject != null)
		{
			this.m_hEnterButton.hSelectableObject = this.m_hEnterButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hEnterButton.hSelectableObject);
		this.m_hHandleButton = new PBoxSafeBoxDrawDigitLogic.SafeBoxButton();
		this.m_hHandleButton.hGameObject = this.confirmButton;
		if (this.m_hHandleButton.hGameObject != null)
		{
			this.m_hHandleButton.hSelectableObject = this.m_hHandleButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hHandleButton.hSelectableObject);
		this.m_hDigitMaskResolve.Clear();
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111101101101111", 2), 0);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("001001001001001", 2), 1);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("011001001001001", 2), 1);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("001011001001001", 2), 1);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("010010010010010", 2), 1);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("100100100100100", 2), 1);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111001111100111", 2), 2);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111001111001111", 2), 3);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("101101111001001", 2), 4);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111100111001111", 2), 5);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111100111101111", 2), 6);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111001001001001", 2), 7);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111101111101111", 2), 8);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111101111001001", 2), 9);
		this.m_hDigitMaskResolve.Add(Convert.ToInt32("111101111001111", 2), 9);
		this.ApplyCustomSolution(this.correctCode);
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x00076704 File Offset: 0x00074904
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		this.m_hCorrectCode.Clear();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			this.m_hCorrectCode.Add((int)(this.correctCode[i] - '0'));
		}
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x00076754 File Offset: 0x00074954
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nDrawDigitMask = 0;
		this.m_bConfirmed = false;
		this.m_hEnteredCode.Clear();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
			if (this.m_hPushButtons[i].hChildLight != null)
			{
				this.m_hPushButtons[i].hChildLight.SetActive(false);
			}
		}
		for (int j = 0; j < this.codeIndication.Length; j++)
		{
			if (this.codeIndication[j] != null)
			{
				this.codeIndication[j].SetActive(false);
			}
		}
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x00076809 File Offset: 0x00074A09
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0007680B File Offset: 0x00074A0B
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x00076810 File Offset: 0x00074A10
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nDrawDigitMask = 0;
		this.m_bConfirmed = false;
		this.m_hEnteredCode.Clear();
		for (int i = 0; i < this.m_hPushButtons.Count; i++)
		{
			this.m_hPushButtons[i].bIsPushed = false;
			if (this.m_hPushButtons[i].hChildLight != null)
			{
				this.m_hPushButtons[i].hChildLight.SetActive(false);
			}
		}
		for (int j = 0; j < this.codeIndication.Length; j++)
		{
			if (this.codeIndication[j] != null)
			{
				this.codeIndication[j].SetActive(false);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x000768E3 File Offset: 0x00074AE3
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x000768EC File Offset: 0x00074AEC
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (hSelection == this.m_hHandleButton.hSelectableObject)
		{
			this.m_bConfirmed = true;
			if (this.IsCorrectCode())
			{
				if (this.confirmOpenPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hHandleButton.hGameObject, this.confirmOpenPreset, 0f, false, false, false, false);
				}
			}
			else if (this.confirmLockedPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hHandleButton.hGameObject, this.confirmLockedPreset, 0f, false, false, false, false);
			}
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return true;
		}
		if (hSelection == this.m_hEnterButton.hSelectableObject)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hEnterButton.hGameObject))
			{
				this.m_nPrevButtonIndex = -1;
				if (this.enterPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hEnterButton.hGameObject, this.enterPushPreset, 0f, false, false, false, false);
				}
				if (this.m_hEnteredCode.Count == this.correctCode.Length)
				{
					this.m_hEnteredCode.Clear();
					for (int i = 0; i < this.codeIndication.Length; i++)
					{
						if (this.codeIndication[i] != null)
						{
							this.codeIndication[i].SetActive(false);
							this.m_hReactHandler.ClearEvents(this.codeIndication[i]);
						}
					}
				}
				int num;
				if (this.m_hDigitMaskResolve.TryGetValue(this.m_nDrawDigitMask, out num))
				{
					this.m_hEnteredCode.Add(num);
				}
				else
				{
					this.m_hEnteredCode.Add(-1);
				}
				this.m_nDrawDigitMask = 0;
				for (int j = 0; j < this.codeIndication.Length; j++)
				{
					GameObject gameObject = this.codeIndication[j];
					if (!(gameObject == null))
					{
						if (j < this.m_hEnteredCode.Count)
						{
							if (!gameObject.activeSelf)
							{
								gameObject.SetActive(true);
								if (this.codeIndicationPreset != null)
								{
									this.m_hReactHandler.RequestEvents(gameObject, this.codeIndicationPreset, 0f, false, false, false, false);
									this.m_hReactHandler.UpdateEvents(0f);
								}
							}
						}
						else
						{
							gameObject.SetActive(false);
						}
					}
				}
				bool flag = false;
				for (int k = 0; k < this.m_hPushButtons.Count; k++)
				{
					PBoxSafeBoxDrawDigitLogic.PushButton pushButton = this.m_hPushButtons[k];
					if (pushButton.bIsPushed)
					{
						pushButton.bIsPushed = false;
						if (this.m_hPushButtons[k].hChildLight != null)
						{
							this.m_hPushButtons[k].hChildLight.SetActive(false);
							this.m_hReactHandler.ClearEvents(this.m_hPushButtons[k].hChildLight);
						}
						if (this.pushRestorePreset != null)
						{
							this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushRestorePreset, 0f, false, false, flag, false);
							pushButton.hSelectableObject.RequestAdditiveAmbience(0f, this.pushRestorePreset.GetShortestDelay(), interactShared.puzzleViewAntilightFadeTime);
							flag = true;
						}
					}
				}
				return true;
			}
		}
		else
		{
			int l = 0;
			while (l < this.m_hPushButtons.Count)
			{
				PBoxSafeBoxDrawDigitLogic.PushButton pushButton2 = this.m_hPushButtons[l];
				if (!(pushButton2.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(pushButton2.hGameObject))
					{
						if (pushButton2.bIsPushed)
						{
							if (this.noPushPreset != null)
							{
								this.m_hReactHandler.RequestEvents(pushButton2.hGameObject, this.noPushPreset, 0f, false, true, false, false);
							}
						}
						else
						{
							pushButton2.bIsPushed = true;
							if (this.m_hPushButtons[l].hChildLight != null)
							{
								this.m_hPushButtons[l].hChildLight.SetActive(true);
								if (this.pushLightPreset != null)
								{
									this.m_hReactHandler.RequestEvents(this.m_hPushButtons[l].hChildLight, this.pushLightPreset, 0f, false, false, false, false);
									this.m_hReactHandler.UpdateEvents(0f);
								}
							}
							this.m_nDrawDigitMask |= 1 << 14 - l;
							if (this.pushDownPreset != null)
							{
								this.m_hReactHandler.RequestEvents(pushButton2.hGameObject, this.pushDownPreset, 0f, false, false, false, false);
								pushButton2.hSelectableObject.RequestAdditiveAmbience(interactShared.puzzleViewAntilight, 0f, interactShared.puzzleViewAntilightFadeTime);
							}
						}
						return true;
					}
					break;
				}
				else
				{
					l++;
				}
			}
		}
		return false;
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x00076DCC File Offset: 0x00074FCC
	private int GetSelectedButtonIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			if (this.pushButtons[i] != null && this.pushButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x00076E10 File Offset: 0x00075010
	private bool IsCorrectCode()
	{
		bool flag = this.m_hEnteredCode.Count == this.m_hCorrectCode.Count;
		if (flag)
		{
			for (int i = 0; i < this.m_hEnteredCode.Count; i++)
			{
				if (this.m_hEnteredCode[i] != this.m_hCorrectCode[i])
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x00076E6C File Offset: 0x0007506C
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
			return;
		}
		if (hSelection == this.m_hHandleButton.hSelectableObject)
		{
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
			case SGMenuNavigator.INPUTDIR.DOWN:
			case SGMenuNavigator.INPUTDIR.LEFT:
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				this.m_hPuzzleView.RequestSelection(this.m_hEnterButton.hSelectableObject, false, false);
				return;
			default:
				return;
			}
		}
		else if (hSelection == this.m_hEnterButton.hSelectableObject)
		{
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
			case SGMenuNavigator.INPUTDIR.DOWN:
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (this.m_nPrevButtonIndex != -1)
				{
					this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[this.m_nPrevButtonIndex].hSelectableObject, false, false);
					return;
				}
				this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
				return;
			case SGMenuNavigator.INPUTDIR.LEFT:
				this.m_hPuzzleView.RequestSelection(this.m_hHandleButton.hSelectableObject, false, false);
				return;
			default:
				return;
			}
		}
		else
		{
			int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
			int num = selectedButtonIndex;
			int num2 = num / 3;
			int num3 = num % 3;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num2 > 0)
				{
					num -= 3;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num3 < 2)
				{
					num++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num2 < 4)
				{
					num += 3;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num3 > 0)
				{
					num--;
				}
				else
				{
					num = -1;
				}
				break;
			}
			if (num == selectedButtonIndex)
			{
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			this.m_nPrevButtonIndex = selectedButtonIndex;
			if (num != -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
				return;
			}
			this.m_hPuzzleView.RequestSelection(this.m_hEnterButton.hSelectableObject, false, false);
			return;
		}
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x000770C4 File Offset: 0x000752C4
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.IsCorrectCode() || SGFW.IsDebugSolveRequested();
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

	// Token: 0x040010CE RID: 4302
	[HideInInspector]
	public string correctCode = string.Empty;

	// Token: 0x040010CF RID: 4303
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x040010D0 RID: 4304
	[HideInInspector]
	public Interact hintInteractInRoom;

	// Token: 0x040010D1 RID: 4305
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[15];

	// Token: 0x040010D2 RID: 4306
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x040010D3 RID: 4307
	[HideInInspector]
	public ReactPreset noPushPreset;

	// Token: 0x040010D4 RID: 4308
	[HideInInspector]
	public ReactPreset pushRestorePreset;

	// Token: 0x040010D5 RID: 4309
	[HideInInspector]
	public ReactPreset pushLightPreset;

	// Token: 0x040010D6 RID: 4310
	[HideInInspector]
	public GameObject enterButton;

	// Token: 0x040010D7 RID: 4311
	[HideInInspector]
	public ReactPreset enterPushPreset;

	// Token: 0x040010D8 RID: 4312
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x040010D9 RID: 4313
	[HideInInspector]
	public ReactPreset confirmOpenPreset;

	// Token: 0x040010DA RID: 4314
	[HideInInspector]
	public ReactPreset confirmLockedPreset;

	// Token: 0x040010DB RID: 4315
	[HideInInspector]
	public GameObject[] codeIndication = new GameObject[4];

	// Token: 0x040010DC RID: 4316
	[HideInInspector]
	public ReactPreset codeIndicationPreset;

	// Token: 0x040010DD RID: 4317
	private int m_nDrawDigitMask;

	// Token: 0x040010DE RID: 4318
	private Dictionary<int, int> m_hDigitMaskResolve = new Dictionary<int, int>();

	// Token: 0x040010DF RID: 4319
	private bool m_bConfirmed;

	// Token: 0x040010E0 RID: 4320
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x040010E1 RID: 4321
	private List<int> m_hEnteredCode = new List<int>();

	// Token: 0x040010E2 RID: 4322
	private int m_nPrevButtonIndex = -1;

	// Token: 0x040010E3 RID: 4323
	private PBoxSafeBoxDrawDigitLogic.SafeBoxButton m_hEnterButton;

	// Token: 0x040010E4 RID: 4324
	private PBoxSafeBoxDrawDigitLogic.SafeBoxButton m_hHandleButton;

	// Token: 0x040010E5 RID: 4325
	private List<PBoxSafeBoxDrawDigitLogic.PushButton> m_hPushButtons;

	// Token: 0x020003A3 RID: 931
	protected class PushButton
	{
		// Token: 0x040027BD RID: 10173
		public bool bIsPushed;

		// Token: 0x040027BE RID: 10174
		public GameObject hGameObject;

		// Token: 0x040027BF RID: 10175
		public GameObject hChildLight;

		// Token: 0x040027C0 RID: 10176
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003A4 RID: 932
	protected class SafeBoxButton
	{
		// Token: 0x040027C1 RID: 10177
		public GameObject hGameObject;

		// Token: 0x040027C2 RID: 10178
		public SelectableObject hSelectableObject;
	}
}
