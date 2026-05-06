using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000145 RID: 325
[RequireComponent(typeof(PuzzleView))]
public class SuperComputerLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FCD RID: 4045 RVA: 0x0007EF39 File Offset: 0x0007D139
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x0007EF3C File Offset: 0x0007D13C
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hUserPushButtons = new List<SuperComputerLogic.PushButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.userPushButtons.Length; i++)
		{
			SuperComputerLogic.PushButton pushButton = new SuperComputerLogic.PushButton();
			pushButton.hGameObject = this.userPushButtons[i];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hUserPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
		this.m_hUserEnterButton = new SuperComputerLogic.PushButton();
		this.m_hUserEnterButton.hGameObject = this.userEnterButton;
		if (this.m_hUserEnterButton.hGameObject != null)
		{
			this.m_hUserEnterButton.hSelectableObject = this.m_hUserEnterButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hUserEnterButton.hSelectableObject);
		this.m_hPasswordPushButtons = new List<SuperComputerLogic.PushButton>();
		for (int j = 0; j < this.pswdPushButtons.Length; j++)
		{
			SuperComputerLogic.PushButton pushButton2 = new SuperComputerLogic.PushButton();
			pushButton2.hGameObject = this.pswdPushButtons[j];
			if (pushButton2.hGameObject != null)
			{
				pushButton2.hSelectableObject = pushButton2.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPasswordPushButtons.Add(pushButton2);
			hSelectableObjects.Add(pushButton2.hSelectableObject);
		}
		this.m_hPasswordEnterButton = new SuperComputerLogic.PushButton();
		this.m_hPasswordEnterButton.hGameObject = this.pswdEnterButton;
		if (this.m_hPasswordEnterButton.hGameObject != null)
		{
			this.m_hPasswordEnterButton.hSelectableObject = this.m_hPasswordEnterButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hPasswordEnterButton.hSelectableObject);
		this.m_hMemorySwitchButtons = new List<SuperComputerLogic.SwitchButton>();
		for (int k = 0; k < this.memorySwitchButtons.Length; k++)
		{
			SuperComputerLogic.SwitchButton switchButton = new SuperComputerLogic.SwitchButton();
			switchButton.hGameObject = this.memorySwitchButtons[k];
			if (switchButton.hGameObject != null)
			{
				switchButton.hSelectableObject = switchButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hMemorySwitchButtons.Add(switchButton);
			hSelectableObjects.Add(switchButton.hSelectableObject);
		}
		this.m_hMemoryEnterButton = new SuperComputerLogic.PushButton();
		this.m_hMemoryEnterButton.hGameObject = this.memoryEnterButton;
		if (this.m_hMemoryEnterButton.hGameObject != null)
		{
			this.m_hMemoryEnterButton.hSelectableObject = this.m_hMemoryEnterButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hMemoryEnterButton.hSelectableObject);
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x0007F1CC File Offset: 0x0007D3CC
	public override void RandomizeSolution()
	{
		List<int> list = new List<int>(5);
		for (int i = 0; i < 5; i++)
		{
			list.Add(i);
		}
		PuzzleViewLogicShared.GetValidatedScramble(list.Count, list, ref this.m_hAdventureRuneLookup, 2);
		List<int> list2 = new List<int>();
		List<Texture2D> list3 = new List<Texture2D>(this.possibleAlphabetTextures);
		list3.Shuffle<Texture2D>();
		for (int j = 0; j < this.magicPosters.Count; j++)
		{
			if (this.magicPosters[j] != null)
			{
				this.magicPosters[j].alphabetTexture = list3[j];
				this.magicPosters[j].OnAlphabetTextureChanged();
				list2.Add(this.possibleAlphabetTextures.IndexOf(list3[j]));
			}
		}
		this.m_hUsernameCorrectCode.Clear();
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(0)]);
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(1)]);
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(2)]);
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(3)]);
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(0)]);
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(3)]);
		this.m_hUsernameCorrectCode.Add(list2[this.m_hAdventureRuneLookup.IndexOf(4)]);
		List<int> list4 = new List<int>();
		List<Mesh> list5 = new List<Mesh>(this.redGalleryFloorMeshes);
		list5.Shuffle<Mesh>();
		for (int k = 0; k < this.redGalleryFloorCodes.Count; k++)
		{
			int num = this.redGalleryFloorMeshes.IndexOf(list5[k]);
			if (this.redGalleryFloorCodes[k] != null)
			{
				this.redGalleryFloorCodes[k].sharedMesh = this.redGalleryFloorMeshes[num];
			}
			if (this.redGalleryFloorCodesPart02[k] != null)
			{
				this.redGalleryFloorCodesPart02[k].sharedMesh = this.redGalleryFloorMeshesPart02[num];
			}
			list4.Add(num);
		}
		this.m_hPasswordCorrectCode.Clear();
		this.m_hPasswordCorrectCode.Add(list4[0]);
		this.m_hPasswordCorrectCode.Add(list4[1]);
		this.m_hPasswordCorrectCode.Add(list4[2]);
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x0007F470 File Offset: 0x0007D670
	public string GetAdventureRune(FuzzyLogic.GameplayTextID nID)
	{
		if (nID - FuzzyLogic.GameplayTextID.AdventureRune01 <= 4)
		{
			int num = nID - FuzzyLogic.GameplayTextID.AdventureRune01;
			switch (this.m_hAdventureRuneLookup[num])
			{
			case 0:
				return "L";
			case 1:
				return "O";
			case 2:
				return "R";
			case 3:
				return "E";
			case 4:
				return "I";
			}
		}
		return string.Empty;
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x0007F4D8 File Offset: 0x0007D6D8
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.GotoState(SuperComputerLogic.STATE.Username);
		this.m_hUsernameEnteredCode.Clear();
		this.m_hPasswordEnteredCode.Clear();
		for (int i = 0; i < this.m_hMemorySwitchButtons.Count; i++)
		{
			SuperComputerLogic.SwitchButton switchButton = this.m_hMemorySwitchButtons[i];
			switchButton.nCurrentSlot = 1;
			switchButton.nCurrentDirection = 1;
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x0007F537 File Offset: 0x0007D737
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x0007F539 File Offset: 0x0007D739
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x0007F53C File Offset: 0x0007D73C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.GotoState(SuperComputerLogic.STATE.Username);
		this.m_hUsernameEnteredCode.Clear();
		this.m_hPasswordEnteredCode.Clear();
		this.m_hPuzzleView.RequestSelection(this.m_hUserPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x0007F58C File Offset: 0x0007D78C
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		for (int i = 0; i < this.m_hMemorySwitchButtons.Count; i++)
		{
			SuperComputerLogic.SwitchButton switchButton = this.m_hMemorySwitchButtons[i];
			switchButton.nCurrentSlot = 1;
			switchButton.nCurrentDirection = 1;
		}
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x0007F5D0 File Offset: 0x0007D7D0
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.IsInputBlocked())
		{
			return false;
		}
		switch (this.m_nState)
		{
		case SuperComputerLogic.STATE.Username:
			if (hSelection == this.m_hUserEnterButton.hSelectableObject)
			{
				this.GotoState(SuperComputerLogic.STATE.Flip);
				this.m_hPuzzleView.RequestSelection(this.m_hPasswordPushButtons[0].hSelectableObject, false, false);
				if (this.userEnterPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hUserEnterButton.hGameObject, this.userEnterPushPreset, 0f, false, true, false, false);
				}
				if (this.keyboard != null && this.keyboardFlipPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.keyboard, this.keyboardFlipPreset, 0f, false, false, false, false);
				}
			}
			else
			{
				for (int i = 0; i < this.m_hUserPushButtons.Count; i++)
				{
					SuperComputerLogic.PushButton pushButton = this.m_hUserPushButtons[i];
					if (!(pushButton.hSelectableObject != hSelection))
					{
						if (this.m_hReactHandler.IsEventsFinished(pushButton.hGameObject))
						{
							this.m_hUsernameEnteredCode.Add(i);
							if (this.userPushPreset != null)
							{
								this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.userPushPreset, 0f, false, true, false, false);
							}
						}
						return true;
					}
				}
			}
			break;
		case SuperComputerLogic.STATE.Password:
			if (hSelection == this.m_hPasswordEnterButton.hSelectableObject)
			{
				this.GotoState(SuperComputerLogic.STATE.Memory);
				this.m_hPuzzleView.RequestSelection(this.m_hMemorySwitchButtons[0].hSelectableObject, false, false);
				if (this.pswdEnterPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hPasswordEnterButton.hGameObject, this.pswdEnterPushPreset, 0f, false, true, false, false);
				}
				if (this.keyboard != null && this.keyboardHidePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.keyboard, this.keyboardHidePreset, 0f, false, false, false, false);
				}
				if (this.memoryboard != null && this.memoryboardShowPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.memoryboard, this.memoryboardShowPreset, 0f, false, false, false, false);
				}
			}
			else
			{
				for (int j = 0; j < this.m_hPasswordPushButtons.Count; j++)
				{
					SuperComputerLogic.PushButton pushButton2 = this.m_hPasswordPushButtons[j];
					if (!(pushButton2.hSelectableObject != hSelection))
					{
						if (this.m_hReactHandler.IsEventsFinished(pushButton2.hGameObject))
						{
							this.m_hPasswordEnteredCode.Add(j);
							if (this.pswdPushPreset != null)
							{
								this.m_hReactHandler.RequestEvents(pushButton2.hGameObject, this.pswdPushPreset, 0f, false, true, false, false);
							}
						}
						return true;
					}
				}
			}
			break;
		case SuperComputerLogic.STATE.Memory:
			if (hSelection == this.m_hMemoryEnterButton.hSelectableObject)
			{
				this.GotoState(SuperComputerLogic.STATE.SolutionCheck);
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.memoryEnterPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMemoryEnterButton.hGameObject, this.memoryEnterPushPreset, 0f, false, true, false, false);
				}
			}
			else
			{
				for (int k = 0; k < this.m_hMemorySwitchButtons.Count; k++)
				{
					SuperComputerLogic.SwitchButton switchButton = this.m_hMemorySwitchButtons[k];
					if (!(switchButton.hSelectableObject != hSelection))
					{
						if (this.m_hReactHandler.IsEventsFinished(switchButton.hGameObject))
						{
							bool flag = false;
							bool flag2 = false;
							switch (switchButton.nCurrentSlot)
							{
							case 0:
								flag2 = true;
								switchButton.nCurrentSlot = 1;
								switchButton.nCurrentDirection = 1;
								break;
							case 1:
								if (switchButton.nCurrentDirection < 0)
								{
									flag = true;
									switchButton.nCurrentSlot = 0;
								}
								else
								{
									flag2 = true;
									switchButton.nCurrentSlot = 2;
								}
								break;
							case 2:
								flag = true;
								switchButton.nCurrentSlot = 1;
								switchButton.nCurrentDirection = -1;
								break;
							}
							if (flag)
							{
								if (this.memorySwitchUpPreset != null)
								{
									this.m_hReactHandler.RequestEvents(switchButton.hGameObject, this.memorySwitchUpPreset, 0f, false, false, false, false);
								}
							}
							else if (flag2 && this.memorySwitchDownPreset != null)
							{
								this.m_hReactHandler.RequestEvents(switchButton.hGameObject, this.memorySwitchDownPreset, 0f, false, false, false, false);
							}
						}
						return true;
					}
				}
			}
			break;
		}
		return false;
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x0007FA74 File Offset: 0x0007DC74
	private int GetKeyboardButtonIndex(GameObject hObject)
	{
		for (int i = 0; i < this.userPushButtons.Length; i++)
		{
			if (this.userPushButtons[i] != null && this.userPushButtons[i] == hObject)
			{
				return i;
			}
		}
		for (int j = 0; j < this.pswdPushButtons.Length; j++)
		{
			if (this.pswdPushButtons[j] != null && this.pswdPushButtons[j] == hObject)
			{
				return j;
			}
		}
		return -1;
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x0007FAEC File Offset: 0x0007DCEC
	private int GetMemorySwitchButtonIndex(GameObject hObject)
	{
		for (int i = 0; i < this.memorySwitchButtons.Length; i++)
		{
			if (this.memorySwitchButtons[i] != null && this.memorySwitchButtons[i] == hObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x0007FB30 File Offset: 0x0007DD30
	private bool IsInputBlocked()
	{
		switch (this.m_nState)
		{
		case SuperComputerLogic.STATE.Username:
			return this.m_fStateTime < 0.35f;
		case SuperComputerLogic.STATE.Password:
			return this.m_fStateTime < 0.15f;
		case SuperComputerLogic.STATE.Memory:
			return this.m_fStateTime < 2.5f;
		}
		return true;
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x0007FB88 File Offset: 0x0007DD88
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.IsInputBlocked())
		{
			return;
		}
		switch (this.m_nState)
		{
		case SuperComputerLogic.STATE.Username:
		case SuperComputerLogic.STATE.Password:
		{
			SuperComputerLogic.PushButton pushButton = ((this.m_nState == SuperComputerLogic.STATE.Username) ? this.m_hUserEnterButton : this.m_hPasswordEnterButton);
			List<SuperComputerLogic.PushButton> list = ((this.m_nState == SuperComputerLogic.STATE.Username) ? this.m_hUserPushButtons : this.m_hPasswordPushButtons);
			if (!(hSelection != null))
			{
				this.m_hPuzzleView.RequestSelection(list[0].hSelectableObject, false, false);
				return;
			}
			if (hSelection == pushButton.hSelectableObject)
			{
				int num = -1;
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
				{
					num = this.m_nPrevButtonIndex;
				}
				if (num == -1)
				{
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				this.m_hPuzzleView.RequestSelection(list[num].hSelectableObject, false, false);
				return;
			}
			else
			{
				int keyboardButtonIndex = this.GetKeyboardButtonIndex(hSelection.gameObject);
				int num2 = keyboardButtonIndex;
				int num3 = num2 / 10;
				int num4 = num2 % 10;
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					if (num3 > 0)
					{
						num2 -= 10;
					}
					break;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					if (num4 < 9)
					{
						num2++;
					}
					else
					{
						num2 = -1;
					}
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
					if (num3 < 2)
					{
						num2 += 10;
					}
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
					if (num4 > 0)
					{
						num2--;
					}
					break;
				}
				if (num2 == keyboardButtonIndex)
				{
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				this.m_nPrevButtonIndex = keyboardButtonIndex;
				if (num2 == -1)
				{
					this.m_hPuzzleView.RequestSelection(pushButton.hSelectableObject, false, false);
					return;
				}
				this.m_hPuzzleView.RequestSelection(list[num2].hSelectableObject, false, false);
				return;
			}
			break;
		}
		case SuperComputerLogic.STATE.Flip:
			break;
		case SuperComputerLogic.STATE.Memory:
			if (hSelection != null)
			{
				if (hSelection == this.m_hMemoryEnterButton.hSelectableObject)
				{
					int num5 = -1;
					if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
					{
						num5 = this.m_nPrevButtonIndex;
					}
					if (num5 == -1)
					{
						interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
						return;
					}
					this.m_hPuzzleView.RequestSelection(this.m_hMemorySwitchButtons[num5].hSelectableObject, false, false);
					return;
				}
				else
				{
					int memorySwitchButtonIndex = this.GetMemorySwitchButtonIndex(hSelection.gameObject);
					int num6 = memorySwitchButtonIndex;
					if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
					{
						if (nInput == SGMenuNavigator.INPUTDIR.LEFT && num6 > 0)
						{
							num6--;
						}
					}
					else if (num6 < 9)
					{
						num6++;
					}
					if (num6 == memorySwitchButtonIndex)
					{
						interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
						return;
					}
					this.m_nPrevButtonIndex = memorySwitchButtonIndex;
					if (num6 == 9)
					{
						this.m_hPuzzleView.RequestSelection(this.m_hMemoryEnterButton.hSelectableObject, false, false);
						return;
					}
					this.m_hPuzzleView.RequestSelection(this.m_hMemorySwitchButtons[num6].hSelectableObject, false, false);
					return;
				}
			}
			else
			{
				this.m_hPuzzleView.RequestSelection(this.m_hMemorySwitchButtons[0].hSelectableObject, false, false);
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x0007FEBA File Offset: 0x0007E0BA
	private void GotoState(SuperComputerLogic.STATE nState)
	{
		this.m_nState = nState;
		this.m_fStateTime = 0f;
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x0007FED0 File Offset: 0x0007E0D0
	private bool CheckSolution()
	{
		bool flag = true;
		if (this.m_hUsernameEnteredCode.Count != this.m_hUsernameCorrectCode.Count)
		{
			flag = false;
		}
		else
		{
			for (int i = 0; i < this.m_hUsernameCorrectCode.Count; i++)
			{
				if (this.m_hUsernameEnteredCode[i] != this.m_hUsernameCorrectCode[i])
				{
					flag = false;
				}
			}
			for (int j = 0; j < WordInputLogic.Instance.solutionWords.Count; j++)
			{
				int num = this.CORRECT_MEMORY_SLOTS[WordInputLogic.Instance.solutionWords[j].randomMemoryIndex];
				if (this.m_hMemorySwitchButtons[j].nCurrentSlot != num)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			if (this.m_hPasswordEnteredCode.Count != this.m_hPasswordCorrectCode.Count)
			{
				flag = false;
			}
			else
			{
				for (int k = 0; k < this.m_hPasswordCorrectCode.Count; k++)
				{
					if (this.m_hPasswordEnteredCode[k] != this.m_hPasswordCorrectCode[k])
					{
						flag = false;
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x0007FFD8 File Offset: 0x0007E1D8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fStateTime += fDeltaTime;
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_nState == SuperComputerLogic.STATE.Flip)
			{
				this.GotoState(SuperComputerLogic.STATE.Password);
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_nState == SuperComputerLogic.STATE.SolutionCheck) || SGFW.IsDebugSolveRequested())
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
	}

	// Token: 0x040011DD RID: 4573
	[HideInInspector]
	public GameObject keyboard;

	// Token: 0x040011DE RID: 4574
	[HideInInspector]
	public ReactPreset keyboardFlipPreset;

	// Token: 0x040011DF RID: 4575
	[HideInInspector]
	public ReactPreset keyboardHidePreset;

	// Token: 0x040011E0 RID: 4576
	[HideInInspector]
	public GameObject[] userPushButtons = new GameObject[30];

	// Token: 0x040011E1 RID: 4577
	[HideInInspector]
	public GameObject userEnterButton;

	// Token: 0x040011E2 RID: 4578
	[HideInInspector]
	public ReactPreset userPushPreset;

	// Token: 0x040011E3 RID: 4579
	[HideInInspector]
	public ReactPreset userEnterPushPreset;

	// Token: 0x040011E4 RID: 4580
	[HideInInspector]
	public GameObject[] pswdPushButtons = new GameObject[30];

	// Token: 0x040011E5 RID: 4581
	[HideInInspector]
	public GameObject pswdEnterButton;

	// Token: 0x040011E6 RID: 4582
	[HideInInspector]
	public ReactPreset pswdPushPreset;

	// Token: 0x040011E7 RID: 4583
	[HideInInspector]
	public ReactPreset pswdEnterPushPreset;

	// Token: 0x040011E8 RID: 4584
	[HideInInspector]
	public GameObject memoryboard;

	// Token: 0x040011E9 RID: 4585
	[HideInInspector]
	public ReactPreset memoryboardShowPreset;

	// Token: 0x040011EA RID: 4586
	[HideInInspector]
	public GameObject[] memorySwitchButtons = new GameObject[9];

	// Token: 0x040011EB RID: 4587
	[HideInInspector]
	public GameObject memoryEnterButton;

	// Token: 0x040011EC RID: 4588
	[HideInInspector]
	public ReactPreset memorySwitchUpPreset;

	// Token: 0x040011ED RID: 4589
	[HideInInspector]
	public ReactPreset memorySwitchDownPreset;

	// Token: 0x040011EE RID: 4590
	[HideInInspector]
	public ReactPreset memoryEnterPushPreset;

	// Token: 0x040011EF RID: 4591
	[HideInInspector]
	public List<MagicPosterLogic> magicPosters = new List<MagicPosterLogic>();

	// Token: 0x040011F0 RID: 4592
	[HideInInspector]
	public List<Texture2D> possibleAlphabetTextures = new List<Texture2D>();

	// Token: 0x040011F1 RID: 4593
	[HideInInspector]
	public List<MeshFilter> redGalleryFloorCodes = new List<MeshFilter>();

	// Token: 0x040011F2 RID: 4594
	[HideInInspector]
	public List<MeshFilter> redGalleryFloorCodesPart02 = new List<MeshFilter>();

	// Token: 0x040011F3 RID: 4595
	[HideInInspector]
	public List<Mesh> redGalleryFloorMeshes = new List<Mesh>();

	// Token: 0x040011F4 RID: 4596
	[HideInInspector]
	public List<Mesh> redGalleryFloorMeshesPart02 = new List<Mesh>();

	// Token: 0x040011F5 RID: 4597
	private float m_fStateTime;

	// Token: 0x040011F6 RID: 4598
	private SuperComputerLogic.STATE m_nState;

	// Token: 0x040011F7 RID: 4599
	private int m_nPrevButtonIndex = -1;

	// Token: 0x040011F8 RID: 4600
	private SuperComputerLogic.PushButton m_hUserEnterButton;

	// Token: 0x040011F9 RID: 4601
	private List<SuperComputerLogic.PushButton> m_hUserPushButtons;

	// Token: 0x040011FA RID: 4602
	private SuperComputerLogic.PushButton m_hPasswordEnterButton;

	// Token: 0x040011FB RID: 4603
	private List<SuperComputerLogic.PushButton> m_hPasswordPushButtons;

	// Token: 0x040011FC RID: 4604
	private SuperComputerLogic.PushButton m_hMemoryEnterButton;

	// Token: 0x040011FD RID: 4605
	private List<SuperComputerLogic.SwitchButton> m_hMemorySwitchButtons;

	// Token: 0x040011FE RID: 4606
	private List<int> m_hAdventureRuneLookup = new List<int>();

	// Token: 0x040011FF RID: 4607
	private List<int> m_hUsernameCorrectCode = new List<int>();

	// Token: 0x04001200 RID: 4608
	private List<int> m_hUsernameEnteredCode = new List<int>();

	// Token: 0x04001201 RID: 4609
	private List<int> m_hPasswordCorrectCode = new List<int>();

	// Token: 0x04001202 RID: 4610
	private List<int> m_hPasswordEnteredCode = new List<int>();

	// Token: 0x04001203 RID: 4611
	private readonly int[] CORRECT_MEMORY_SLOTS = new int[] { 1, 2, 0, 1, 2, 0, 1, 0, 2 };

	// Token: 0x020003BE RID: 958
	protected enum STATE
	{
		// Token: 0x0400281F RID: 10271
		Username,
		// Token: 0x04002820 RID: 10272
		Flip,
		// Token: 0x04002821 RID: 10273
		Password,
		// Token: 0x04002822 RID: 10274
		Memory,
		// Token: 0x04002823 RID: 10275
		SolutionCheck
	}

	// Token: 0x020003BF RID: 959
	protected class PushButton
	{
		// Token: 0x04002824 RID: 10276
		public GameObject hGameObject;

		// Token: 0x04002825 RID: 10277
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003C0 RID: 960
	protected class SwitchButton
	{
		// Token: 0x04002826 RID: 10278
		public int nCurrentSlot = 1;

		// Token: 0x04002827 RID: 10279
		public int nCurrentDirection = 1;

		// Token: 0x04002828 RID: 10280
		public GameObject hGameObject;

		// Token: 0x04002829 RID: 10281
		public SelectableObject hSelectableObject;
	}
}
