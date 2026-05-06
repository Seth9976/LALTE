using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000D1 RID: 209
public class ConsoleLogic : MonoBehaviour
{
	// Token: 0x1700003A RID: 58
	// (get) Token: 0x060009EF RID: 2543 RVA: 0x00044586 File Offset: 0x00042786
	public static ConsoleLogic Instance
	{
		get
		{
			return ConsoleLogic.l_hInstance;
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0004458D File Offset: 0x0004278D
	public static bool IsInitiated
	{
		get
		{
			return ConsoleLogic.l_hInstance != null;
		}
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0004459C File Offset: 0x0004279C
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		for (int i = 0; i < this.m_hConsoleIssues.Count; i++)
		{
			if (this.m_hConsoleIssues[i] != null)
			{
				this.m_hConsoleIssues[i].LoadState(hLoadData);
			}
		}
		this.OnReset(true);
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x000445E8 File Offset: 0x000427E8
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		for (int i = 0; i < this.m_hConsoleIssues.Count; i++)
		{
			if (this.m_hConsoleIssues[i] != null)
			{
				this.m_hConsoleIssues[i].SaveState(hSaveData);
			}
		}
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0004462C File Offset: 0x0004282C
	public void Init(Scene hScene)
	{
		if (ConsoleLogic.l_hInstance != null)
		{
			return;
		}
		ConsoleLogic.l_hInstance = this;
		for (int i = 0; i < this.consoleSpaces.Count; i++)
		{
			if (this.consoleSpaces[i] != null)
			{
				this.m_hConsoleRooms.AddRange(this.consoleSpaces[i].GetComponentsInChildren<RoomParent>());
			}
		}
		this.m_hConsoleIssues[0] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue01>(hScene, true);
		this.m_hConsoleIssues[1] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue02>(hScene, true);
		this.m_hConsoleIssues[2] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue03>(hScene, true);
		this.m_hConsoleIssues[3] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue04>(hScene, true);
		this.m_hConsoleIssues[4] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue05>(hScene, true);
		this.m_hConsoleIssues[5] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue06>(hScene, true);
		this.m_hConsoleIssues[6] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue07>(hScene, true);
		this.m_hConsoleIssues[7] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue08>(hScene, true);
		this.m_hConsoleIssues[8] = SGHelpers.GetFirstSceneObjectOfType<ConsoleIssue09>(hScene, true);
		for (int j = 0; j < this.m_hConsoleIssues.Count; j++)
		{
			if (this.m_hConsoleIssues[j] != null)
			{
				this.m_hConsoleIssues[j].Init();
			}
		}
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE01]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE02]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE03]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE04]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE05]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE06]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE07]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE08]");
		this.m_hCurrentErrorCodeTags.Add("[ERRORCODE09]");
		if (this.consoleDebugMenu != null)
		{
			Interact interact = this.consoleDebugMenu;
			interact.OnInteractOptionSelectionChangedCallback = (Interact.InteractOptionSelectionChanged)Delegate.Combine(interact.OnInteractOptionSelectionChangedCallback, new Interact.InteractOptionSelectionChanged(this.OnDebugMenuSelectionChanged));
		}
		if (this.consoleLevelDesignArrow != null)
		{
			this.consoleLevelDesignArrow.GetComponentsInChildren<MoveOnBeat>(true, this.m_hMoveOnBeatArrowsInDebugMenu);
			for (int k = 0; k < this.m_hMoveOnBeatArrowsInDebugMenu.Count; k++)
			{
				this.m_hMoveOnBeatArrowsInDebugMenu[k].Init();
			}
			this.m_hDebugMenuShaderParamsOverride.farClipOverride = true;
			this.m_hDebugMenuShaderParamsOverride.farClipPlane = this.consoleLevelDesignFarPlane;
		}
		this.m_hGreekDoorLogic = SGHelpers.GetFirstSceneObjectOfType<GreekDoorLogic>(hScene, true);
		this.OnReset(false);
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x000448B0 File Offset: 0x00042AB0
	public void OnInitComplete(Scene hScene)
	{
		this.m_hMinotaurStatueMemory = SGHelpers.GetFirstSceneObjectOfType<MinotaurStatueMemory>(hScene, true);
		if (this.m_hMinotaurStatueMemory != null)
		{
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					int num = i * 3 + j;
					if (this.m_hMinotaurStatueMemory.minotaurMemoryCodes[num] != null && this.minotaurStatueCodes[num] != null)
					{
						this.m_hMinotaurStatueMemory.minotaurMemoryCodes[num].sharedMesh = this.minotaurStatueCodes[num].sharedMesh;
					}
					if (this.m_hMinotaurStatueMemory.minotaurMemoryCodesPart02[num] != null && this.minotaurStatueCodesPart02[num] != null)
					{
						this.m_hMinotaurStatueMemory.minotaurMemoryCodesPart02[num].sharedMesh = this.minotaurStatueCodesPart02[num].sharedMesh;
					}
				}
			}
		}
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x00044990 File Offset: 0x00042B90
	public void OnReset(bool bLoadState = false)
	{
		this.m_nState = ConsoleLogic.STATE.Inactive;
		this.m_nConsoleSpaceIndex = -1;
		this.m_hPendingCrashInteract = null;
		this.m_bMuteTransitionInProgress = false;
		if (!bLoadState)
		{
			for (int i = 0; i < this.m_hConsoleIssues.Count; i++)
			{
				if (this.m_hConsoleIssues[i] != null)
				{
					this.m_hConsoleIssues[i].OnReset();
				}
			}
		}
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x000449F1 File Offset: 0x00042BF1
	private void OnDestroy()
	{
		ConsoleLogic.l_hInstance = null;
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x000449FC File Offset: 0x00042BFC
	public void RandomizeSolution()
	{
		this.m_hCurrentErrorCodes.Clear();
		this.m_hCurrentErrorCodesAsString.Clear();
		while (this.m_hCurrentErrorCodes.Count < 9)
		{
			int num = global::UnityEngine.Random.Range(17, 4096);
			if (!this.m_hCurrentErrorCodes.Contains(num))
			{
				string text = num.ToString("X03");
				if (this.IsErrorCodeValid(text))
				{
					this.m_hCurrentErrorCodes.Add(num);
					this.m_hCurrentErrorCodesAsString.Add(text);
				}
			}
		}
		this.m_hGreekDoorErrorCodes.Clear();
		this.m_hGreekDoorErrorCodes.Add(global::UnityEngine.Random.Range(0, 3));
		this.m_hGreekDoorErrorCodes.Add(global::UnityEngine.Random.Range(3, 6));
		this.m_hGreekDoorErrorCodes.Add(global::UnityEngine.Random.Range(6, 9));
		this.m_hMinotaurErrorCodes.Clear();
		this.m_hMinotaurGreekSymbols.Clear();
		while (this.m_hMinotaurErrorCodes.Count < 4)
		{
			int num2 = global::UnityEngine.Random.Range(0, 9);
			if (!this.m_hGreekDoorErrorCodes.Contains(num2))
			{
				this.m_hMinotaurErrorCodes.AddUnique(num2);
			}
		}
		for (int i = 0; i < 4; i++)
		{
			switch (this.m_hMinotaurErrorCodes[i])
			{
			case 0:
				this.m_hMinotaurGreekSymbols.Add(2);
				break;
			case 1:
				this.m_hMinotaurGreekSymbols.Add(3);
				break;
			case 2:
				this.m_hMinotaurGreekSymbols.Add(7);
				break;
			case 3:
				this.m_hMinotaurGreekSymbols.Add(15);
				break;
			case 4:
				this.m_hMinotaurGreekSymbols.Add(13);
				break;
			case 5:
				this.m_hMinotaurGreekSymbols.Add(23);
				break;
			case 6:
				this.m_hMinotaurGreekSymbols.Add(22);
				break;
			case 7:
				this.m_hMinotaurGreekSymbols.Add(20);
				break;
			case 8:
				this.m_hMinotaurGreekSymbols.Add(17);
				break;
			}
			string text2 = this.m_hCurrentErrorCodesAsString[this.m_hMinotaurErrorCodes[i]];
			for (int j = 0; j < 3; j++)
			{
				int num3 = i * 3 + j;
				int meshIndexFromHexCharacter = this.GetMeshIndexFromHexCharacter(text2[j]);
				if (this.minotaurStatueCodes[num3] != null)
				{
					this.minotaurStatueCodes[num3].sharedMesh = this.minotaurStatueCodeMeshes[meshIndexFromHexCharacter];
				}
				if (this.minotaurStatueCodesPart02[num3] != null)
				{
					this.minotaurStatueCodesPart02[num3].sharedMesh = this.minotaurStatueCodePart02Meshes[meshIndexFromHexCharacter];
				}
				if (this.m_hMinotaurStatueMemory != null)
				{
					if (this.m_hMinotaurStatueMemory.minotaurMemoryCodes[num3] != null)
					{
						this.m_hMinotaurStatueMemory.minotaurMemoryCodes[num3].sharedMesh = this.minotaurStatueCodeMeshes[meshIndexFromHexCharacter];
					}
					if (this.m_hMinotaurStatueMemory.minotaurMemoryCodesPart02[num3] != null)
					{
						this.m_hMinotaurStatueMemory.minotaurMemoryCodesPart02[num3].sharedMesh = this.minotaurStatueCodePart02Meshes[meshIndexFromHexCharacter];
					}
				}
			}
		}
		if (this.m_hGreekDoorLogic != null)
		{
			this.m_hGreekDoorLogic.SetSolution(this.m_hGreekDoorErrorCodes, this.m_hCurrentErrorCodesAsString);
		}
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x00044D08 File Offset: 0x00042F08
	public bool IsMinotaurInputCorrect(List<int> hInputSymbols)
	{
		bool flag = hInputSymbols.Count > 0 && hInputSymbols.Count == this.m_hMinotaurGreekSymbols.Count;
		if (flag)
		{
			for (int i = 0; i < this.m_hMinotaurGreekSymbols.Count; i++)
			{
				if (hInputSymbols[i] != this.m_hMinotaurGreekSymbols[i])
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x00044D68 File Offset: 0x00042F68
	private bool IsErrorCodeValid(string sHexNum)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < sHexNum.Length; i++)
		{
			switch (sHexNum[i])
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				flag = true;
				break;
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
				flag2 = true;
				break;
			}
		}
		return flag && flag2;
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x00044E08 File Offset: 0x00043008
	private int GetMeshIndexFromHexCharacter(char cHex)
	{
		switch (cHex)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
			return 10;
		case 'B':
			return 11;
		case 'C':
			return 12;
		case 'D':
			return 13;
		case 'E':
			return 14;
		case 'F':
			return 15;
		}
		return -1;
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x00044EA4 File Offset: 0x000430A4
	public bool CheckTextTag(char cFirstTagCharacter, string sText, int nStringIndex, ref string sTagOut)
	{
		for (int i = 0; i < this.m_hCurrentErrorCodeTags.Count; i++)
		{
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, this.m_hCurrentErrorCodeTags[i], ref sTagOut))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x00044EE4 File Offset: 0x000430E4
	public bool ResolveTag(string sTag, ref string sText)
	{
		int num = this.m_hCurrentErrorCodeTags.IndexOf(sTag);
		if (num != -1)
		{
			sText = this.m_hCurrentErrorCodesAsString[num];
			return true;
		}
		return false;
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00044F13 File Offset: 0x00043113
	public bool IsRunning()
	{
		return this.m_nState > ConsoleLogic.STATE.Inactive;
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x00044F20 File Offset: 0x00043120
	private bool IsDebugMenuBlocked()
	{
		if (this.m_nConsoleSpaceIndex != -1)
		{
			int num = this.m_nConsoleSpaceIndex * 3;
			for (int i = num; i < num + 3; i++)
			{
				if (this.m_hConsoleIssues[i] != null && this.m_hConsoleIssues[i].IsDebugMenuBlocked())
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x00044F71 File Offset: 0x00043171
	public bool IsDebugMenuActive()
	{
		return InteractHandler.Instance.IsInteractInProgress() && this.consoleDebugMenu != null && InteractHandler.Instance.GetActiveInteract() == this.consoleDebugMenu;
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x00044FA4 File Offset: 0x000431A4
	public GlobalShaderParams.ShaderParamsOverride GetDebugMenuShaderParamsOverride()
	{
		GlobalShaderParams.ShaderParamsOverride shaderParamsOverride = null;
		if (this.m_nState == ConsoleLogic.STATE.Playing && this.m_nConsoleSpaceIndex != -1 && this.IsDebugMenuActive() && this.consoleLevelDesignArrow != null && this.consoleLevelDesignArrow.activeInHierarchy)
		{
			shaderParamsOverride = this.m_hDebugMenuShaderParamsOverride;
		}
		return shaderParamsOverride;
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x00044FF0 File Offset: 0x000431F0
	public bool IsLockedConsoleInteract(Interact hConsoleInteract, out Interact hLockedInteract)
	{
		int num = this.consolesInScene.IndexOf(hConsoleInteract);
		if (num != -1)
		{
			hLockedInteract = null;
			if (num < this.lockedConsoleIntros.Count)
			{
				hLockedInteract = this.lockedConsoleIntros[num];
			}
			return !hConsoleInteract.HasBeenShown() && hLockedInteract != null;
		}
		hLockedInteract = null;
		return false;
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x00045044 File Offset: 0x00043244
	public void OnRequestDebugMenu()
	{
		if (this.m_nState == ConsoleLogic.STATE.Playing && !this.IsDebugMenuBlocked() && this.consoleDebugMenu != null)
		{
			SGFW.GameLogic.LevelLogic.RequestInteract(this.consoleDebugMenu, false);
		}
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x0004507C File Offset: 0x0004327C
	private void OnDebugMenuSelectionChanged(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption)
	{
		if (hInteract == this.consoleDebugMenu)
		{
			this.consoleDebugMenuSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x000450C1 File Offset: 0x000432C1
	public void OnLoreleiRoomChange(RoomParent hLeaveRoom, RoomParent hEnterRoom)
	{
		if (this.m_hConsoleRooms.Contains(hEnterRoom))
		{
			if (!this.IsRunning())
			{
				this.GotoState(ConsoleLogic.STATE.Playing);
				return;
			}
		}
		else if (this.IsRunning())
		{
			this.GotoState(ConsoleLogic.STATE.Inactive);
		}
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x000450F0 File Offset: 0x000432F0
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
		if (this.m_nState == ConsoleLogic.STATE.Playing && this.m_nConsoleSpaceIndex != -1 && !SGFW.GameLogic.LevelLogic.IsInPassiveLoop())
		{
			int num = this.m_nConsoleSpaceIndex * 3;
			for (int i = num; i < num + 3; i++)
			{
				if (this.m_hConsoleIssues[i] != null)
				{
					this.m_hConsoleIssues[i].OnAnimTrigger(nAnimEvent);
				}
			}
		}
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x00045158 File Offset: 0x00043358
	private bool IsConsoleSpaceSuspended(int nSpaceIndex)
	{
		switch (nSpaceIndex)
		{
		case 0:
			return InteractHandler.Instance.HasFlag("SUSPENDED_FOREST");
		case 1:
			return InteractHandler.Instance.HasFlag("SUSPENDED_HALLWAY");
		case 2:
			return InteractHandler.Instance.HasFlag("SUSPENDED_LIBRARY");
		default:
			return false;
		}
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x000451AC File Offset: 0x000433AC
	private void GotoState(ConsoleLogic.STATE nState)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		switch (nState)
		{
		case ConsoleLogic.STATE.Inactive:
			this.m_hPendingCrashInteract = null;
			this.m_bMuteTransitionInProgress = false;
			if (this.m_nConsoleSpaceIndex != -1)
			{
				int num = this.m_nConsoleSpaceIndex * 3;
				bool flag = this.IsConsoleSpaceSuspended(this.m_nConsoleSpaceIndex);
				for (int i = num; i < num + 3; i++)
				{
					if (this.m_hConsoleIssues[i] != null)
					{
						if (flag)
						{
							this.m_hConsoleIssues[i].OnSuspend();
						}
						else
						{
							this.m_hConsoleIssues[i].OnReset();
						}
					}
				}
				this.m_nConsoleSpaceIndex = -1;
			}
			break;
		case ConsoleLogic.STATE.Playing:
			this.m_nConsoleSpaceIndex = this.consoleSpaces.IndexOf(FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetCurrentSpace());
			if (this.m_nConsoleSpaceIndex != -1)
			{
				int num2 = this.m_nConsoleSpaceIndex * 3;
				for (int j = num2; j < num2 + 3; j++)
				{
					if (this.m_hConsoleIssues[j] != null)
					{
						this.m_hConsoleIssues[j].OnStart();
					}
				}
			}
			break;
		case ConsoleLogic.STATE.Freeze:
			if (this.crashBugTransition != null)
			{
				levelLogic.GetLorelei().RequestInputBlock(this.crashBugTransition.transitionLength, null);
				levelLogic.SetGameViewTransition(this.crashBugTransition, FuzzyTransition.TransitionType.Generic, 0f);
			}
			break;
		case ConsoleLogic.STATE.Crash:
			if (this.m_hPendingCrashInteract != null)
			{
				levelLogic.RequestInteract(this.m_hPendingCrashInteract, false);
			}
			break;
		}
		this.m_nState = nState;
		this.m_fStateTime = 0f;
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x00045336 File Offset: 0x00043536
	public void OnTransitionBegin(TransitionSettings hTransition)
	{
		if (this.muteSoundTransitions.Contains(hTransition))
		{
			this.m_bMuteTransitionInProgress = true;
		}
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x0004534D File Offset: 0x0004354D
	public void OnTransitionFinished(TransitionSettings hTransition)
	{
		if (this.muteSoundTransitions.Contains(hTransition))
		{
			this.m_bMuteTransitionInProgress = false;
		}
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x00045364 File Offset: 0x00043564
	public void UpdateAudio(float fDeltaTime)
	{
		ConsoleLogic.STATE nState = this.m_nState;
		if (nState != ConsoleLogic.STATE.Playing)
		{
			if (nState - ConsoleLogic.STATE.Freeze > 1)
			{
				return;
			}
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SFX, 0f, SGGameAudio.MixerModifier.None);
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Music, 0f, SGGameAudio.MixerModifier.None);
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, 0f, SGGameAudio.MixerModifier.None);
		}
		else if (this.m_bMuteTransitionInProgress)
		{
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SFX, 0f, SGGameAudio.MixerModifier.None);
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.Music, 0f, SGGameAudio.MixerModifier.None);
			SGFW.GameAudio.SetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack, 0f, SGGameAudio.MixerModifier.None);
			return;
		}
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x000453F4 File Offset: 0x000435F4
	public bool IsCrashPending(Interact hInteract)
	{
		if (this.m_nState >= ConsoleLogic.STATE.Freeze)
		{
			return hInteract != this.m_hPendingCrashInteract;
		}
		ConsoleLogic.STATE nState = this.m_nState;
		if (nState != ConsoleLogic.STATE.Playing)
		{
			if (nState - ConsoleLogic.STATE.Freeze <= 1)
			{
				return true;
			}
		}
		else if (this.m_nConsoleSpaceIndex != -1)
		{
			int num = this.m_nConsoleSpaceIndex * 3;
			for (int i = num; i < num + 3; i++)
			{
				if (this.m_hConsoleIssues[i] != null && this.m_hConsoleIssues[i].IsCrashPending(hInteract))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x00045473 File Offset: 0x00043673
	public bool IsInstantCrash(Interact hInteract)
	{
		return this.m_nState == ConsoleLogic.STATE.Crash && hInteract != null && hInteract == this.m_hPendingCrashInteract;
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x00045495 File Offset: 0x00043695
	public void OnIssueReproduced(IConsoleIssue hIssue, Interact hCrashInteract, bool bInstant = false)
	{
		this.m_hPendingCrashInteract = hCrashInteract;
		if (bInstant)
		{
			this.GotoState(ConsoleLogic.STATE.Crash);
		}
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x000454A8 File Offset: 0x000436A8
	public void OnUpdate(float fDeltaTime)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.m_fStateTime += fDeltaTime;
		ConsoleLogic.STATE nState = this.m_nState;
		if (nState != ConsoleLogic.STATE.Playing)
		{
			if (nState != ConsoleLogic.STATE.Freeze)
			{
				return;
			}
			if (this.m_fStateTime >= this.crashBugTransition.transitionLength - 0.016666668f)
			{
				this.GotoState(ConsoleLogic.STATE.Crash);
			}
		}
		else if (this.m_nConsoleSpaceIndex != -1)
		{
			if (this.m_hPendingCrashInteract != null)
			{
				this.GotoState(ConsoleLogic.STATE.Freeze);
				return;
			}
			int num = this.m_nConsoleSpaceIndex * 3;
			for (int i = num; i < num + 3; i++)
			{
				if (this.m_hConsoleIssues[i] != null)
				{
					this.m_hConsoleIssues[i].OnUpdate(fDeltaTime);
				}
			}
			return;
		}
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x00045558 File Offset: 0x00043758
	public void OnPassiveUpdate(float fDeltaTime)
	{
		if (this.m_nState == ConsoleLogic.STATE.Playing && this.m_nConsoleSpaceIndex != -1)
		{
			int num = this.m_nConsoleSpaceIndex * 3;
			for (int i = num; i < num + 3; i++)
			{
				if (this.m_hConsoleIssues[i] != null)
				{
					this.m_hConsoleIssues[i].OnPassiveUpdate(fDeltaTime);
				}
			}
			if (this.IsDebugMenuActive() && this.consoleLevelDesignArrow != null && this.consoleLevelDesignArrow.activeInHierarchy)
			{
				for (int j = 0; j < this.m_hMoveOnBeatArrowsInDebugMenu.Count; j++)
				{
					this.m_hMoveOnBeatArrowsInDebugMenu[j].ApplyTransform(this.consoleDebugMenu.GetTimeSinceInteractBegin());
				}
				this.m_hDebugMenuShaderParamsOverride.farClipPlane = this.consoleLevelDesignFarPlane;
			}
		}
	}

	// Token: 0x04000AA5 RID: 2725
	[Space(10f)]
	public List<Interact> consolesInScene = new List<Interact>();

	// Token: 0x04000AA6 RID: 2726
	public List<Interact> lockedConsoleIntros = new List<Interact>();

	// Token: 0x04000AA7 RID: 2727
	[Space(10f)]
	public Interact consoleDebugMenu;

	// Token: 0x04000AA8 RID: 2728
	public GameObject consoleLevelDesignArrow;

	// Token: 0x04000AA9 RID: 2729
	public float consoleLevelDesignFarPlane = 75f;

	// Token: 0x04000AAA RID: 2730
	public SGScriptAudio consoleDebugMenuSelectSound = new SGScriptAudio();

	// Token: 0x04000AAB RID: 2731
	[Space(10f)]
	public List<SpaceParent> consoleSpaces = new List<SpaceParent>(3);

	// Token: 0x04000AAC RID: 2732
	[Space(10f)]
	public TransitionSettings crashBugTransition;

	// Token: 0x04000AAD RID: 2733
	public List<TransitionSettings> muteSoundTransitions = new List<TransitionSettings>();

	// Token: 0x04000AAE RID: 2734
	[Space(10f)]
	public MeshFilter[] minotaurStatueCodes;

	// Token: 0x04000AAF RID: 2735
	public MeshFilter[] minotaurStatueCodesPart02;

	// Token: 0x04000AB0 RID: 2736
	public Mesh[] minotaurStatueCodeMeshes;

	// Token: 0x04000AB1 RID: 2737
	public Mesh[] minotaurStatueCodePart02Meshes;

	// Token: 0x04000AB2 RID: 2738
	private static ConsoleLogic l_hInstance;

	// Token: 0x04000AB3 RID: 2739
	private float m_fStateTime;

	// Token: 0x04000AB4 RID: 2740
	private ConsoleLogic.STATE m_nState;

	// Token: 0x04000AB5 RID: 2741
	private int m_nConsoleSpaceIndex = -1;

	// Token: 0x04000AB6 RID: 2742
	private Interact m_hPendingCrashInteract;

	// Token: 0x04000AB7 RID: 2743
	private bool m_bMuteTransitionInProgress;

	// Token: 0x04000AB8 RID: 2744
	private List<int> m_hGreekDoorErrorCodes = new List<int>();

	// Token: 0x04000AB9 RID: 2745
	private List<int> m_hMinotaurErrorCodes = new List<int>();

	// Token: 0x04000ABA RID: 2746
	private List<int> m_hMinotaurGreekSymbols = new List<int>();

	// Token: 0x04000ABB RID: 2747
	private List<int> m_hCurrentErrorCodes = new List<int>();

	// Token: 0x04000ABC RID: 2748
	private List<string> m_hCurrentErrorCodeTags = new List<string>();

	// Token: 0x04000ABD RID: 2749
	private List<string> m_hCurrentErrorCodesAsString = new List<string>();

	// Token: 0x04000ABE RID: 2750
	private List<RoomParent> m_hConsoleRooms = new List<RoomParent>();

	// Token: 0x04000ABF RID: 2751
	public List<IConsoleIssue> m_hConsoleIssues = new List<IConsoleIssue>(9) { null, null, null, null, null, null, null, null, null };

	// Token: 0x04000AC0 RID: 2752
	private List<MoveOnBeat> m_hMoveOnBeatArrowsInDebugMenu = new List<MoveOnBeat>();

	// Token: 0x04000AC1 RID: 2753
	private GlobalShaderParams.ShaderParamsOverride m_hDebugMenuShaderParamsOverride = new GlobalShaderParams.ShaderParamsOverride();

	// Token: 0x04000AC2 RID: 2754
	private GreekDoorLogic m_hGreekDoorLogic;

	// Token: 0x04000AC3 RID: 2755
	private MinotaurStatueMemory m_hMinotaurStatueMemory;

	// Token: 0x020002D7 RID: 727
	private enum STATE
	{
		// Token: 0x0400243A RID: 9274
		Inactive,
		// Token: 0x0400243B RID: 9275
		Playing,
		// Token: 0x0400243C RID: 9276
		Freeze,
		// Token: 0x0400243D RID: 9277
		Crash
	}

	// Token: 0x020002D8 RID: 728
	public enum ConsoleIssueAnimTrigger
	{
		// Token: 0x0400243F RID: 9279
		LoreleiBindPoseEnd,
		// Token: 0x04002440 RID: 9280
		RenateCorruptLoop,
		// Token: 0x04002441 RID: 9281
		LoreleiCorruptLoop
	}
}
