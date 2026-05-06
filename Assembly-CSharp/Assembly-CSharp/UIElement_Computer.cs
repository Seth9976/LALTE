using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200018A RID: 394
public class UIElement_Computer : UIElement
{
	// Token: 0x060013DF RID: 5087 RVA: 0x000A63D9 File Offset: 0x000A45D9
	public InventoryItem GetItemDisc()
	{
		return this.m_hItemDisc;
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x000A63E1 File Offset: 0x000A45E1
	public override void Init(SGGameUI.Category hParent)
	{
		base.Init(hParent);
		this.m_sEmptyDateTimeString = SGTextHandler.GetEmptyTimeStampString();
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x000A63F8 File Offset: 0x000A45F8
	public void OnUpdate(float fDeltaTime, bool bInteractButton)
	{
		if (this.m_nCurrentMenu == UIElement_Computer.ComputerMenu.Invalid)
		{
			this.GotoComputerMenu(UIElement_Computer.ComputerMenu.Initial);
		}
		this.UpdateMenuOptions();
		this.m_fTimeInMenu += fDeltaTime;
		this.m_fTimeSinceOptionChange += fDeltaTime;
		if (this.m_hNavigator.Update(fDeltaTime))
		{
			this.config.onChangeSelectionSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			this.m_fTimeSinceOptionChange = 0f;
		}
		switch (this.m_nCurrentMenu)
		{
		case UIElement_Computer.ComputerMenu.Initial:
			if (bInteractButton)
			{
				this.config.onConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				switch (this.m_hNavigator.GetSelectedIndex())
				{
				case 0:
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.SelectSaveGame);
					this.PlayComputerScreenTransition();
					return;
				case 1:
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.SelectLoadGame);
					this.PlayComputerScreenTransition();
					return;
				case 2:
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.SelectDeleteGame);
					this.PlayComputerScreenTransition();
					return;
				case 3:
					this.m_nNextAction = UIElement_Computer.MenuAction.InsertDisc;
					return;
				case 4:
					this.PlayComputerScreenTransition();
					this.m_nNextAction = UIElement_Computer.MenuAction.ShowStatistics;
					return;
				case 5:
					this.m_nNextAction = UIElement_Computer.MenuAction.ExitMenu;
					return;
				default:
					return;
				}
			}
			break;
		case UIElement_Computer.ComputerMenu.LoadGameError:
			if (bInteractButton)
			{
				this.m_nStateActionIndex = -1;
				this.config.onBackSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.GotoComputerMenu(UIElement_Computer.ComputerMenu.SelectLoadGame);
				this.PlayComputerScreenTransition();
				return;
			}
			break;
		case UIElement_Computer.ComputerMenu.SelectLoadGame:
		case UIElement_Computer.ComputerMenu.SelectSaveGame:
		case UIElement_Computer.ComputerMenu.SelectDeleteGame:
		case UIElement_Computer.ComputerMenu.SelectDiscFile:
			if (bInteractButton)
			{
				int selectedIndex = this.m_hNavigator.GetSelectedIndex();
				if (selectedIndex != this.m_hNavigator.GetOptionCount() - 1)
				{
					this.config.onConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					this.m_nStateActionIndex = selectedIndex;
					this.GotoComputerMenu(this.m_nCurrentMenu + 1);
				}
				else
				{
					this.config.onBackSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.Initial);
					this.m_hItemDisc = null;
				}
				this.PlayComputerScreenTransition();
				return;
			}
			break;
		case UIElement_Computer.ComputerMenu.ConfirmLoadGame:
		case UIElement_Computer.ComputerMenu.ConfirmSaveGame:
		case UIElement_Computer.ComputerMenu.ConfirmDeleteGame:
		case UIElement_Computer.ComputerMenu.ConfirmDiscFile:
		{
			UIElement_Computer.ComputerMenu computerMenu = this.m_nCurrentMenu + 1;
			UIElement_Computer.ComputerMenu computerMenu2 = this.m_nCurrentMenu - 1;
			if (bInteractButton)
			{
				this.PlayComputerScreenTransition();
				this.config.onConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				int selectedIndex2 = this.m_hNavigator.GetSelectedIndex();
				if (selectedIndex2 == 0)
				{
					this.GotoComputerMenu(computerMenu);
					return;
				}
				if (selectedIndex2 != 1)
				{
					return;
				}
				this.GotoComputerMenu(computerMenu2);
			}
			break;
		}
		case UIElement_Computer.ComputerMenu.LoadingGame:
			if (this.m_fTimeInMenu > 0f && this.m_fTimeInMenu > this.config.actionCompleteDelay)
			{
				this.PlayComputerScreenTransition();
				if (this.m_hSaveSlots[this.m_nStateActionIndex].m_bIsNewGameSlot)
				{
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.LoadGameError);
					return;
				}
				this.GotoComputerMenu(UIElement_Computer.ComputerMenu.LoadGameComplete);
				return;
			}
			break;
		case UIElement_Computer.ComputerMenu.LoadGameComplete:
			if (this.m_bHasPerformedStateAction)
			{
				if (this.m_nNextAction != UIElement_Computer.MenuAction.ExitMenu)
				{
					SGFW.GameLogic.SetLoadPending(this.m_nStateActionIndex, SGGameLogic.LoadGameType.IngameLoad);
					this.m_nNextAction = UIElement_Computer.MenuAction.ExitMenu;
					this.m_nStateActionIndex = -1;
					return;
				}
			}
			else if (bInteractButton && !this.m_bHasPerformedStateAction)
			{
				this.config.onConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_bHasPerformedStateAction = true;
				return;
			}
			break;
		case UIElement_Computer.ComputerMenu.SavingGame:
			if (this.m_fTimeInMenu > 0f)
			{
				if (!this.m_bHasPerformedStateAction)
				{
					this.m_bHasPerformedStateAction = true;
					SGFW.GameLogic.RequestSaveGame(this.m_nStateActionIndex, this.m_sSaveDescription);
					this.m_nStateActionIndex = -1;
				}
				if (this.m_fTimeInMenu > this.config.actionCompleteDelay)
				{
					this.PlayComputerScreenTransition();
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.SaveGameComplete);
					return;
				}
			}
			break;
		case UIElement_Computer.ComputerMenu.SaveGameComplete:
		case UIElement_Computer.ComputerMenu.DeleteGameComplete:
			if (bInteractButton)
			{
				this.config.onConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.PlayComputerScreenTransition();
				this.GotoComputerMenu(UIElement_Computer.ComputerMenu.Initial);
				return;
			}
			break;
		case UIElement_Computer.ComputerMenu.DeletingGame:
			if (this.m_fTimeInMenu > 0f)
			{
				if (!this.m_bHasPerformedStateAction)
				{
					SaveSlotsComponent saveSlotsComponent;
					if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
					{
						int nStateActionIndex = this.m_nStateActionIndex;
						saveSlotsComponent.GetLatestSaveSlotIndex();
						saveSlotsComponent.GetSaveSlot(this.m_nStateActionIndex).Clear();
						SGFW.GameProfile.Save();
					}
					this.m_bHasPerformedStateAction = true;
					this.m_nStateActionIndex = -1;
				}
				if (this.m_fTimeInMenu > this.config.actionCompleteDelay)
				{
					this.PlayComputerScreenTransition();
					this.GotoComputerMenu(UIElement_Computer.ComputerMenu.DeleteGameComplete);
					return;
				}
			}
			break;
		case UIElement_Computer.ComputerMenu.LoadingDiscFile:
			if (this.m_fTimeInMenu > 0f && this.m_fTimeInMenu > this.config.actionCompleteDelay)
			{
				this.PlayComputerScreenTransition();
				this.GotoComputerMenu(UIElement_Computer.ComputerMenu.LoadDiscFileComplete);
				return;
			}
			break;
		case UIElement_Computer.ComputerMenu.LoadDiscFileComplete:
			if (bInteractButton && !this.m_bHasPerformedStateAction)
			{
				this.config.onConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_nNextAction = UIElement_Computer.MenuAction.TriggerDiscInteract;
				this.m_bHasPerformedStateAction = true;
				this.m_nStateActionIndex = -1;
				return;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x000A696A File Offset: 0x000A4B6A
	private void PlayComputerScreenTransition()
	{
		if (this.config.computerScreenTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.computerScreenTransition, FuzzyTransition.TransitionType.Generic, 0f);
		}
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x000A69A0 File Offset: 0x000A4BA0
	public bool ConsumeMenuAction(out UIElement_Computer.MenuAction nAction, out Interact.EVENT hEvent)
	{
		hEvent = null;
		nAction = this.m_nNextAction;
		this.m_nNextAction = UIElement_Computer.MenuAction.None;
		if (nAction == UIElement_Computer.MenuAction.RunEvent)
		{
			hEvent = this.m_hTempEvent;
		}
		return nAction > UIElement_Computer.MenuAction.None;
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x000A69C8 File Offset: 0x000A4BC8
	private void SetStaticMenuOption(int nIndex, string sText)
	{
		while (this.m_hStaticMenuOptions.Count <= nIndex)
		{
			this.m_hStaticMenuOptions.Add(null);
		}
		SGGlyphString sgglyphString = this.m_hStaticMenuOptions[nIndex];
		if (sgglyphString != null)
		{
			sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
		}
		if (SGGlyphString.RefreshGlyphStringNoApply(ref sgglyphString, sText, this.config.computerTextPreset, -1f, this.m_nFontScaling))
		{
			sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
			sgglyphString.Apply(false);
		}
		this.m_hStaticMenuOptions[nIndex] = sgglyphString;
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x000A6A50 File Offset: 0x000A4C50
	private void SeNumMenuOptions(int nNumOptions)
	{
		while (this.m_hStaticMenuOptions.Count > nNumOptions)
		{
			int num = this.m_hStaticMenuOptions.Count - 1;
			if (this.m_hStaticMenuOptions[num] != null)
			{
				this.m_hStaticMenuOptions[num].Release();
				this.m_hStaticMenuOptions[num] = null;
			}
			this.m_hStaticMenuOptions.RemoveAt(num);
		}
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x000A6AB4 File Offset: 0x000A4CB4
	private void UpdateMenuOptions()
	{
		switch (this.m_nCurrentMenu)
		{
		case UIElement_Computer.ComputerMenu.Initial:
		{
			int num = 0;
			this.SetStaticMenuOption(num++, this.config.saveGameString);
			this.SetStaticMenuOption(num++, this.config.loadGameString);
			this.SetStaticMenuOption(num++, this.config.deleteGameString);
			this.SetStaticMenuOption(num++, this.config.insertDiscString);
			this.SetStaticMenuOption(num++, this.config.runStatisticsString);
			this.SetStaticMenuOption(num++, this.config.logOutString);
			break;
		}
		case UIElement_Computer.ComputerMenu.LoadGameError:
			this.SetStaticMenuOption(0, string.Empty);
			break;
		case UIElement_Computer.ComputerMenu.SelectLoadGame:
		case UIElement_Computer.ComputerMenu.SelectSaveGame:
		case UIElement_Computer.ComputerMenu.SelectDeleteGame:
		case UIElement_Computer.ComputerMenu.SelectDiscFile:
			this.SetStaticMenuOption(0, this.config.cancelString);
			break;
		case UIElement_Computer.ComputerMenu.ConfirmLoadGame:
		case UIElement_Computer.ComputerMenu.ConfirmSaveGame:
		case UIElement_Computer.ComputerMenu.ConfirmDeleteGame:
		case UIElement_Computer.ComputerMenu.ConfirmDiscFile:
			this.SetStaticMenuOption(0, this.config.confirmLoadSaveYesString);
			this.SetStaticMenuOption(1, this.config.confirmLoadSaveNoString);
			break;
		case UIElement_Computer.ComputerMenu.LoadGameComplete:
		case UIElement_Computer.ComputerMenu.LoadDiscFileComplete:
			this.SetStaticMenuOption(0, string.Empty);
			break;
		case UIElement_Computer.ComputerMenu.SaveGameComplete:
			this.SetStaticMenuOption(0, string.Empty);
			break;
		case UIElement_Computer.ComputerMenu.DeleteGameComplete:
			this.SetStaticMenuOption(0, string.Empty);
			break;
		}
		this.UpdateSaveSlots();
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x000A6C1C File Offset: 0x000A4E1C
	private void UpdateSaveSlots()
	{
		int num;
		int num2;
		bool flag;
		this.GetDisplaySaveSlotsInfo(out num, out num2, out flag);
		bool flag2 = this.m_nCurrentMenu >= UIElement_Computer.ComputerMenu.SelectDiscFile && this.m_nCurrentMenu <= UIElement_Computer.ComputerMenu.LoadDiscFileComplete;
		if (num == 0 && num2 == 0)
		{
			int i = 0;
			int count = this.m_hSaveSlots.Count;
			while (i < count)
			{
				this.m_hSaveSlots[i].Clear();
				i++;
			}
			return;
		}
		if (flag2)
		{
			int numDiscFiles = this.GetNumDiscFiles();
			while (this.m_hSaveSlots.Count < numDiscFiles)
			{
				this.m_hSaveSlots.Add(new UIElement_Computer.SaveSlotData());
			}
			for (int j = 0; j < numDiscFiles; j++)
			{
				UIElement_Computer.SaveSlotData saveSlotData = this.m_hSaveSlots[j];
				long num3;
				string text;
				string text2;
				this.GetDiscFileInfo(j, out num3, out text, out text2);
				saveSlotData.Refresh(this.config, num3, text, text2, string.Empty, this.config.computerTextPreset, -1f, this.m_nFontScaling, false, this.autoScaleContent);
				saveSlotData.m_bActive = true;
			}
			return;
		}
		SaveSlotsComponent saveSlotsComponent;
		if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
		{
			int saveSlotCount = saveSlotsComponent.GetSaveSlotCount();
			int num4 = saveSlotCount;
			while (this.m_hSaveSlots.Count < saveSlotCount)
			{
				this.m_hSaveSlots.Add(new UIElement_Computer.SaveSlotData());
			}
			for (int k = 0; k < num4; k++)
			{
				UIElement_Computer.SaveSlotData saveSlotData2 = this.m_hSaveSlots[k];
				SaveSlotsComponent.SaveSlot saveSlot = saveSlotsComponent.GetSaveSlot(k);
				if (saveSlot.m_nDateTimeTicks == 0L)
				{
					saveSlotData2.RefreshNewGame(this.config, this.config.emptySaveString, this.m_sEmptyDateTimeString, this.config.computerTextPreset, -1f, this.m_nFontScaling, this.autoScaleContent);
				}
				else
				{
					saveSlotData2.Refresh(this.config, saveSlot, this.config.computerTextPreset, -1f, this.m_nFontScaling, this.autoScaleContent);
				}
				saveSlotData2.m_bActive = saveSlotData2.m_hDesc != null;
			}
			int l = saveSlotCount;
			int count2 = this.m_hSaveSlots.Count;
			while (l < count2)
			{
				this.m_hSaveSlots[l].Clear();
				l++;
			}
		}
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x000A6E40 File Offset: 0x000A5040
	public void OnShow(UIElement_Computer.ComputerMenu nInitialMenu, InventoryItem hItemDisc = null)
	{
		this.m_hItemDisc = hItemDisc;
		int num = -1;
		if (this.m_hItemDisc != null && !this.m_hItemDisc.IsComputerDisc())
		{
			this.m_hItemDisc = null;
			if (nInitialMenu == UIElement_Computer.ComputerMenu.Initial)
			{
				num = 3;
			}
		}
		this.GotoComputerMenu(nInitialMenu);
		if (num != -1)
		{
			this.m_hNavigator.SetSelectedIndex(num);
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x000A6E98 File Offset: 0x000A5098
	public void OnDisable()
	{
		int i = 0;
		int count = this.m_hSaveSlots.Count;
		while (i < count)
		{
			this.m_hSaveSlots[i].Clear();
			i++;
		}
		int j = 0;
		int count2 = this.m_hStaticMenuOptions.Count;
		while (j < count2)
		{
			if (this.m_hStaticMenuOptions[j] != null)
			{
				this.m_hStaticMenuOptions[j].Release();
			}
			j++;
		}
		this.m_hStaticMenuOptions.Clear();
		SGGlyphString.ReleaseInstance(ref this.m_hSelectionMarker);
		SGGlyphString.ReleaseInstance(ref this.m_hHeader);
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x000A6F26 File Offset: 0x000A5126
	public void SetSaveDescription(string sSaveDescription)
	{
		this.m_sSaveDescription = sSaveDescription;
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x000A6F30 File Offset: 0x000A5130
	public bool IsLoadSaveDeleteInProgress()
	{
		UIElement_Computer.ComputerMenu nCurrentMenu = this.m_nCurrentMenu;
		if (nCurrentMenu <= UIElement_Computer.ComputerMenu.SavingGame)
		{
			if (nCurrentMenu != UIElement_Computer.ComputerMenu.LoadingGame && nCurrentMenu != UIElement_Computer.ComputerMenu.SavingGame)
			{
				return false;
			}
		}
		else if (nCurrentMenu != UIElement_Computer.ComputerMenu.DeletingGame && nCurrentMenu != UIElement_Computer.ComputerMenu.LoadingDiscFile)
		{
			return false;
		}
		return true;
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x000A6F64 File Offset: 0x000A5164
	private void GotoComputerMenu(UIElement_Computer.ComputerMenu nMenu)
	{
		this.m_nCurrentMenu = nMenu;
		this.m_fTimeInMenu = 0f;
		this.m_fTimeSinceOptionChange = 0f;
		this.m_bHasPerformedStateAction = false;
		int num = 0;
		int num2 = 0;
		switch (this.m_nCurrentMenu)
		{
		case UIElement_Computer.ComputerMenu.Initial:
			num = (num2 = 6);
			break;
		case UIElement_Computer.ComputerMenu.LoadGameError:
			num = (num2 = 1);
			SGScriptAudio.PlayOnce(this.config.onLoadFailSound, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.SelectLoadGame:
		case UIElement_Computer.ComputerMenu.SelectSaveGame:
		case UIElement_Computer.ComputerMenu.SelectDeleteGame:
		{
			num = (num2 = 1);
			SaveSlotsComponent saveSlotsComponent;
			if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
			{
				num2 += saveSlotsComponent.GetSaveSlotCount();
			}
			break;
		}
		case UIElement_Computer.ComputerMenu.ConfirmLoadGame:
		case UIElement_Computer.ComputerMenu.ConfirmSaveGame:
		case UIElement_Computer.ComputerMenu.ConfirmDeleteGame:
		case UIElement_Computer.ComputerMenu.ConfirmDiscFile:
			num = (num2 = 2);
			break;
		case UIElement_Computer.ComputerMenu.LoadingGame:
		case UIElement_Computer.ComputerMenu.LoadingDiscFile:
			this.config.onLoadSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.LoadGameComplete:
		case UIElement_Computer.ComputerMenu.LoadDiscFileComplete:
			num = (num2 = 1);
			this.config.onLoadCompleteSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.SavingGame:
			this.config.onSaveSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.SaveGameComplete:
			num = (num2 = 1);
			this.config.onSaveCompleteSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.DeletingGame:
			this.config.onDeleteSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.DeleteGameComplete:
			num = (num2 = 1);
			this.config.onDeleteCompleteSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			break;
		case UIElement_Computer.ComputerMenu.SelectDiscFile:
			num = (num2 = 1);
			num2++;
			break;
		}
		this.SeNumMenuOptions(num);
		this.m_hNavigator.Reset();
		this.m_hNavigator.SetNumOptions(0, num2);
		this.m_hNavigator.SetSelected(0, 0);
		this.m_hNavigator.SetInputDelay(0.2f);
		this.m_hNavigator.RequireReleasedInput();
		this.UpdateMenuOptions();
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x000A71F8 File Offset: 0x000A53F8
	private string GetHeader()
	{
		switch (this.m_nCurrentMenu)
		{
		case UIElement_Computer.ComputerMenu.Initial:
			return this.config.headerInitialScreen;
		case UIElement_Computer.ComputerMenu.LoadGameError:
			return this.config.headerLoadError;
		case UIElement_Computer.ComputerMenu.SelectLoadGame:
		case UIElement_Computer.ComputerMenu.SelectDiscFile:
			return this.config.headerLoadGame;
		case UIElement_Computer.ComputerMenu.ConfirmLoadGame:
		case UIElement_Computer.ComputerMenu.ConfirmDiscFile:
			return this.config.headerConfirmLoad;
		case UIElement_Computer.ComputerMenu.LoadingGame:
		case UIElement_Computer.ComputerMenu.LoadingDiscFile:
			return this.config.headerLoadingGame;
		case UIElement_Computer.ComputerMenu.LoadGameComplete:
		case UIElement_Computer.ComputerMenu.LoadDiscFileComplete:
			return this.config.headerLoadComplete;
		case UIElement_Computer.ComputerMenu.SelectSaveGame:
			return this.config.headerSaveGame;
		case UIElement_Computer.ComputerMenu.ConfirmSaveGame:
			if (!this.m_hSaveSlots[this.m_hTempEvent.nUserData].m_bIsNewGameSlot)
			{
				return this.config.headerConfirmSaveOverwrite;
			}
			return this.config.headerConfirmSave;
		case UIElement_Computer.ComputerMenu.SavingGame:
			return this.config.headerSavingGame;
		case UIElement_Computer.ComputerMenu.SaveGameComplete:
			return this.config.headerSaveComplete;
		case UIElement_Computer.ComputerMenu.SelectDeleteGame:
			return this.config.headerDeleteGame;
		case UIElement_Computer.ComputerMenu.ConfirmDeleteGame:
			return this.config.headerConfirmDeleteGame;
		case UIElement_Computer.ComputerMenu.DeletingGame:
			return this.config.headerDeleting;
		case UIElement_Computer.ComputerMenu.DeleteGameComplete:
			return this.config.headerDeleteComplete;
		default:
			return string.Empty;
		}
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x000A7337 File Offset: 0x000A5537
	private int GetNumDiscFiles()
	{
		return 1;
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x000A733C File Offset: 0x000A553C
	private void GetDiscFileInfo(int nIndex, out long nTicks, out string sDescription, out string sDescription2)
	{
		int num = 2014;
		int num2 = 1;
		int num3 = 1;
		int num4 = 1;
		int num5 = 1;
		int num6 = 1;
		if (this.m_hItemDisc != null)
		{
			num = this.m_hItemDisc.fileYear;
			num2 = this.m_hItemDisc.fileMonth;
			num3 = this.m_hItemDisc.fileDay;
			num4 = this.m_hItemDisc.fileHour;
			num5 = this.m_hItemDisc.fileMinute;
			num6 = this.m_hItemDisc.fileSecond;
			if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
			{
				DateTime dateTime = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetGameStartTime().AddMonths(-(num * 12 + num2)).Subtract(new TimeSpan(num3, num4, num5, num6))
					.ToLocalTime();
				num = dateTime.Year;
				num2 = dateTime.Month;
				num3 = dateTime.Day;
				num4 = dateTime.Hour;
				num5 = dateTime.Minute;
				num6 = dateTime.Second;
			}
			sDescription = this.m_hItemDisc.GetFileDescription();
			sDescription2 = this.m_hItemDisc.fileDescription2;
		}
		else
		{
			sDescription = "";
			sDescription2 = "";
		}
		DateTime dateTime2 = new DateTime(num, num2, num3, num4, num5, num6, DateTimeKind.Local);
		nTicks = dateTime2.ToUniversalTime().Ticks;
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x000A747C File Offset: 0x000A567C
	private void GetDisplaySaveSlotsInfo(out int nSlotsStartIndex, out int nSlotsEndIndex, out bool bSaveSlotSelectable)
	{
		bSaveSlotSelectable = true;
		nSlotsStartIndex = 0;
		nSlotsEndIndex = 0;
		switch (this.m_nCurrentMenu)
		{
		case UIElement_Computer.ComputerMenu.LoadGameError:
		case UIElement_Computer.ComputerMenu.LoadingGame:
		case UIElement_Computer.ComputerMenu.LoadGameComplete:
		case UIElement_Computer.ComputerMenu.SavingGame:
		case UIElement_Computer.ComputerMenu.SaveGameComplete:
		case UIElement_Computer.ComputerMenu.DeletingGame:
		case UIElement_Computer.ComputerMenu.DeleteGameComplete:
			break;
		case UIElement_Computer.ComputerMenu.SelectLoadGame:
		case UIElement_Computer.ComputerMenu.SelectSaveGame:
		case UIElement_Computer.ComputerMenu.SelectDeleteGame:
			nSlotsStartIndex = 0;
			nSlotsEndIndex = this.m_hSaveSlots.Count;
			return;
		case UIElement_Computer.ComputerMenu.ConfirmLoadGame:
		case UIElement_Computer.ComputerMenu.ConfirmSaveGame:
		case UIElement_Computer.ComputerMenu.ConfirmDeleteGame:
		case UIElement_Computer.ComputerMenu.ConfirmDiscFile:
			nSlotsStartIndex = this.m_nStateActionIndex;
			nSlotsEndIndex = nSlotsStartIndex + 1;
			bSaveSlotSelectable = false;
			break;
		case UIElement_Computer.ComputerMenu.SelectDiscFile:
			nSlotsStartIndex = 0;
			nSlotsEndIndex = this.GetNumDiscFiles();
			return;
		default:
			return;
		}
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x000A750C File Offset: 0x000A570C
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		Vector3 vector = new Vector3(this.config.screenOffsetX, -this.config.screenOffsetY, 0f);
		if (this.m_hSelectionMarker != null)
		{
			this.m_hSelectionMarker.SetUseDynamicScaling(this.autoScaleContent);
		}
		if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hSelectionMarker, this.config.cursorCharacter, this.config.computerTextPreset, -1f, this.m_nFontScaling))
		{
			this.m_hSelectionMarker.SetUseDynamicScaling(this.autoScaleContent);
			this.m_hSelectionMarker.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseSelected);
			this.m_hSelectionMarker.Apply(false);
			this.m_hSelectionMarker.SetEmissiveColors(this.config.computerTextPreset.selectedColorEmissive, this.config.computerTextPreset.selectedColorEmissive2);
		}
		float num = (float)LevelConfig.Active.interactShared.dialogSpaceBetweenOptions;
		if (this.m_hHeader != null)
		{
			this.m_hHeader.SetUseDynamicScaling(this.autoScaleContent);
		}
		if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hHeader, this.GetHeader(), this.config.computerTextPreset, -1f, this.m_nFontScaling))
		{
			this.m_hHeader.SetUseDynamicScaling(this.autoScaleContent);
			this.m_hHeader.Apply(false);
		}
		if (this.m_hHeader != null)
		{
			Matrix4x4 matrix4x = base.GetWorldTransform_Translate(vector);
			this.m_hHeader.UpdateWorldTransform(ref matrix4x);
			this.m_hHeader.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			vector.y += -(this.m_hHeader.GetTextHeightDynamic() + (float)LevelConfig.Active.interactShared.dialogSpaceBetweenHeader);
		}
		SGGlyphString sgglyphString = null;
		int selectedIndex = this.m_hNavigator.GetSelectedIndex();
		int num2 = 0;
		int num3;
		int num4;
		bool flag;
		this.GetDisplaySaveSlotsInfo(out num3, out num4, out flag);
		for (int i = num3; i < num4; i++)
		{
			UIElement_Computer.SaveSlotData saveSlotData = this.m_hSaveSlots[i];
			if (saveSlotData.m_bActive)
			{
				Vector3 zero = Vector3.zero;
				zero.y = -(this.config.saveGameSlotHeight + this.config.saveGameSlotPadding) * (float)num2;
				Vector3 vector2 = vector + zero;
				Matrix4x4 matrix4x = base.GetWorldTransform_Translate(vector2);
				num2++;
				Vector2 saveGameTimeOffset = this.config.saveGameTimeOffset;
				SGTextHandler.Language l_nCurrentLanguage = SGTextHandler.l_nCurrentLanguage;
				if (l_nCurrentLanguage == SGTextHandler.Language.Japanese || l_nCurrentLanguage - SGTextHandler.Language.Korean <= 2)
				{
					saveGameTimeOffset.y += this.config.saveGameTimeOffsetEA;
				}
				this.DrawSaveSlotInfoData(saveSlotData.m_hDesc, ref sgglyphString, ref matrix4x, base.GetResolutionScaledVector(this.config.saveGameRoomOffset), flag, i == selectedIndex, hCommandBuffer);
				this.DrawSaveSlotInfoData(saveSlotData.m_hDateTime, ref sgglyphString, ref matrix4x, base.GetResolutionScaledVector(saveGameTimeOffset), flag, i == selectedIndex, hCommandBuffer);
				Vector2 vector3 = this.config.saveGamePlayTimeOffset;
				if (this.config.showPlayTimeAfterDateTime)
				{
					vector3 += saveGameTimeOffset;
					vector3.x += saveSlotData.m_hDateTime.GetTextWidthDynamic();
				}
				vector3.x = Mathf.Floor(vector3.x * this.m_fResolutionScaler);
				vector3.y = Mathf.Floor(vector3.y * this.m_fResolutionScaler);
				this.DrawSaveSlotInfoData(saveSlotData.m_hPlayTime, ref sgglyphString, ref matrix4x, vector3, flag, i == selectedIndex, hCommandBuffer);
			}
		}
		Vector3 zero2 = Vector3.zero;
		zero2.y = -(this.config.saveGameSlotHeight + this.config.saveGameSlotPadding) * (float)num2;
		vector += zero2;
		if (!flag)
		{
			num2 = 0;
		}
		Vector3 zero3 = Vector3.zero;
		int j = 0;
		int count = this.m_hStaticMenuOptions.Count;
		while (j < count)
		{
			SGGlyphString sgglyphString2 = this.m_hStaticMenuOptions[j];
			if (sgglyphString2 != null)
			{
				Matrix4x4 matrix4x = base.GetWorldTransform_Translate(vector);
				sgglyphString2.UpdateWorldTransform(ref matrix4x);
				zero3.y = -(sgglyphString2.GetTextHeightDynamic() + num);
				vector += zero3;
				if (j + num2 == selectedIndex)
				{
					sgglyphString2.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseSelected);
					sgglyphString2.SetEmissiveColors(this.config.computerTextPreset.selectedColorEmissive, this.config.computerTextPreset.selectedColorEmissive2);
					sgglyphString = sgglyphString2;
				}
				else
				{
					sgglyphString2.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseUnselected);
					sgglyphString2.SetEmissiveColors(this.config.computerTextPreset.unselectedColorEmissive, this.config.computerTextPreset.unselectedColorEmissive2);
				}
				sgglyphString2.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			}
			j++;
		}
		bool flag2 = this.config.showCursorWhenSaving && (this.m_nCurrentMenu == UIElement_Computer.ComputerMenu.SavingGame || this.m_nCurrentMenu == UIElement_Computer.ComputerMenu.LoadingGame || this.m_nCurrentMenu == UIElement_Computer.ComputerMenu.DeletingGame);
		if (this.m_hSelectionMarker != null && (sgglyphString != null || flag2))
		{
			bool flag3 = true;
			float num5;
			if (SGHelpers.Jitter.GetCyclicDataFromFrequency(this.m_fTimeSinceOptionChange, this.config.cursorBlinkFrequency, out num5))
			{
				flag3 = (int)num5 % 2 == 0;
			}
			if (flag3)
			{
				Vector3 zero4 = Vector3.zero;
				Matrix4x4 matrix4x2;
				if (flag2)
				{
					matrix4x2 = base.GetWorldTransform_Translate(vector);
				}
				else
				{
					matrix4x2 = sgglyphString.GetWorldTransform();
					zero4.x = Mathf.Floor(sgglyphString.GetTextWidthDynamic() * this.m_fResolutionScaler);
				}
				Matrix4x4 matrix4x3;
				SGFW.GameUtils.MatrixMultiply_Translate(ref matrix4x2, zero4, out matrix4x3);
				this.m_hSelectionMarker.UpdateWorldTransform(ref matrix4x3);
				this.m_hSelectionMarker.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			}
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x000A7A30 File Offset: 0x000A5C30
	private void DrawSaveSlotInfoData(SGGlyphString hGlyphString, ref SGGlyphString hSelectedGlyphString, ref Matrix4x4 mSaveSlotTransform, Vector3 vOffset, bool bSaveSlotSelectable, bool bSelected, CommandBuffer hCommandBuffer)
	{
		if (hGlyphString != null)
		{
			if (bSaveSlotSelectable)
			{
				if (bSelected)
				{
					hGlyphString.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseSelected);
					hGlyphString.SetEmissiveColors(this.config.computerTextPreset.selectedColorEmissive, this.config.computerTextPreset.selectedColorEmissive2);
					if (hGlyphString.HasTextData())
					{
						hSelectedGlyphString = hGlyphString;
					}
				}
				else
				{
					hGlyphString.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseUnselected);
					hGlyphString.SetEmissiveColors(this.config.computerTextPreset.unselectedColorEmissive, this.config.computerTextPreset.unselectedColorEmissive2);
				}
			}
			vOffset.y = -vOffset.y;
			Matrix4x4 matrix4x;
			SGFW.GameUtils.MatrixMultiply_Translate(ref mSaveSlotTransform, vOffset, out matrix4x);
			hGlyphString.UpdateWorldTransform(ref matrix4x);
			hGlyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
		}
	}

	// Token: 0x04001835 RID: 6197
	public ComputerConfig config;

	// Token: 0x04001836 RID: 6198
	private SGMenuNavigator m_hNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Wrap);

	// Token: 0x04001837 RID: 6199
	private List<UIElement_Computer.SaveSlotData> m_hSaveSlots = new List<UIElement_Computer.SaveSlotData>(SGHelpers.AllocateArrayWithInstances<UIElement_Computer.SaveSlotData>(10));

	// Token: 0x04001838 RID: 6200
	private List<SGGlyphString> m_hStaticMenuOptions = new List<SGGlyphString>(16);

	// Token: 0x04001839 RID: 6201
	private UIElement_Computer.MenuAction m_nNextAction;

	// Token: 0x0400183A RID: 6202
	private UIElement_Computer.ComputerMenu m_nCurrentMenu;

	// Token: 0x0400183B RID: 6203
	private float m_fTimeInMenu;

	// Token: 0x0400183C RID: 6204
	private float m_fTimeSinceOptionChange;

	// Token: 0x0400183D RID: 6205
	private Interact.EVENT m_hTempEvent = new Interact.EVENT();

	// Token: 0x0400183E RID: 6206
	private SGGlyphString m_hSelectionMarker;

	// Token: 0x0400183F RID: 6207
	private SGGlyphString m_hHeader;

	// Token: 0x04001840 RID: 6208
	private bool m_bHasPerformedStateAction;

	// Token: 0x04001841 RID: 6209
	private int m_nStateActionIndex = -1;

	// Token: 0x04001842 RID: 6210
	private string m_sSaveDescription = string.Empty;

	// Token: 0x04001843 RID: 6211
	private SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.GameViewResolution;

	// Token: 0x04001844 RID: 6212
	private InventoryItem m_hItemDisc;

	// Token: 0x04001845 RID: 6213
	private string m_sEmptyDateTimeString = string.Empty;

	// Token: 0x02000442 RID: 1090
	public enum ComputerMenu
	{
		// Token: 0x04002AFB RID: 11003
		Invalid,
		// Token: 0x04002AFC RID: 11004
		Initial,
		// Token: 0x04002AFD RID: 11005
		LoadGameError,
		// Token: 0x04002AFE RID: 11006
		SelectLoadGame,
		// Token: 0x04002AFF RID: 11007
		ConfirmLoadGame,
		// Token: 0x04002B00 RID: 11008
		LoadingGame,
		// Token: 0x04002B01 RID: 11009
		LoadGameComplete,
		// Token: 0x04002B02 RID: 11010
		SelectSaveGame,
		// Token: 0x04002B03 RID: 11011
		ConfirmSaveGame,
		// Token: 0x04002B04 RID: 11012
		SavingGame,
		// Token: 0x04002B05 RID: 11013
		SaveGameComplete,
		// Token: 0x04002B06 RID: 11014
		SelectDeleteGame,
		// Token: 0x04002B07 RID: 11015
		ConfirmDeleteGame,
		// Token: 0x04002B08 RID: 11016
		DeletingGame,
		// Token: 0x04002B09 RID: 11017
		DeleteGameComplete,
		// Token: 0x04002B0A RID: 11018
		SelectDiscFile,
		// Token: 0x04002B0B RID: 11019
		ConfirmDiscFile,
		// Token: 0x04002B0C RID: 11020
		LoadingDiscFile,
		// Token: 0x04002B0D RID: 11021
		LoadDiscFileComplete
	}

	// Token: 0x02000443 RID: 1091
	public enum MenuAction
	{
		// Token: 0x04002B0F RID: 11023
		None,
		// Token: 0x04002B10 RID: 11024
		ExitMenu,
		// Token: 0x04002B11 RID: 11025
		RunEvent,
		// Token: 0x04002B12 RID: 11026
		InsertDisc,
		// Token: 0x04002B13 RID: 11027
		TriggerDiscInteract,
		// Token: 0x04002B14 RID: 11028
		ShowStatistics
	}

	// Token: 0x02000444 RID: 1092
	public class SaveSlotData
	{
		// Token: 0x06001FC9 RID: 8137 RVA: 0x000F63CC File Offset: 0x000F45CC
		public void Refresh(ComputerConfig hConfig, SaveSlotsComponent.SaveSlot hSaveSlot, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bAutoScaling)
		{
			this.Refresh(hConfig, hSaveSlot.m_nDateTimeTicks, hSaveSlot.m_sDescription, hSaveSlot.m_sPlayTimeString, hSaveSlot.m_sTruthRecoveredString, hTextPreset, fTextRectWidth, nFontScaling, true, bAutoScaling);
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000F6400 File Offset: 0x000F4600
		public void Refresh(ComputerConfig hConfig, long nDateTimeTicks, string sDescription, string sPlayTimeString, string sTruthRecoveredString, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bIsPlayTimeString, bool bAutoScaling)
		{
			this.m_bIsNewGameSlot = false;
			if (nDateTimeTicks != this.m_nDateTimeTicks)
			{
				DateTime dateTime = new DateTime(nDateTimeTicks, DateTimeKind.Utc);
				this.m_nDateTimeTicks = nDateTimeTicks;
				this.m_sDateTime = SGTextHandler.GetTimeStampString(new DateTime?(dateTime.ToLocalTime()));
			}
			if (this.m_hDateTime != null)
			{
				this.m_hDateTime.SetUseDynamicScaling(bAutoScaling);
			}
			if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hDateTime, this.m_sDateTime, hTextPreset, fTextRectWidth, nFontScaling))
			{
				this.m_hDateTime.SetUseDynamicScaling(bAutoScaling);
				this.m_hDateTime.Apply(false);
			}
			if (this.m_hDesc != null)
			{
				this.m_hDesc.SetUseDynamicScaling(bAutoScaling);
			}
			if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hDesc, sDescription, hTextPreset, fTextRectWidth, nFontScaling))
			{
				this.m_hDesc.SetUseDynamicScaling(bAutoScaling);
				this.m_hDesc.Apply(false);
			}
			if (bIsPlayTimeString)
			{
				UIElement_Computer.SaveSlotData.BuildPlayTimeString(hConfig, sPlayTimeString, sTruthRecoveredString, UIElement_Computer.SaveSlotData.l_hStringBuilder);
			}
			else
			{
				UIElement_Computer.SaveSlotData.l_hStringBuilder.Add(sPlayTimeString);
			}
			if (this.m_hPlayTime != null)
			{
				this.m_hPlayTime.SetUseDynamicScaling(bAutoScaling);
			}
			if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hPlayTime, UIElement_Computer.SaveSlotData.l_hStringBuilder, hTextPreset, fTextRectWidth, nFontScaling))
			{
				this.m_hPlayTime.SetUseDynamicScaling(bAutoScaling);
				this.m_hPlayTime.Apply(false);
			}
			UIElement_Computer.SaveSlotData.l_hStringBuilder.Clear();
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x000F6540 File Offset: 0x000F4740
		private static void BuildPlayTimeString(ComputerConfig hConfig, string sPlayTimeString, string sTruthRecovery, List<string> hPlayTime)
		{
			hPlayTime.Clear();
			hPlayTime.Add("(");
			if (!string.IsNullOrEmpty(hConfig.playTimeString))
			{
				hPlayTime.Add(hConfig.playTimeString);
				hPlayTime.Add(":");
				hPlayTime.Add(SGSpecialGlyph.NonBreakableSpaceString);
			}
			hPlayTime.Add(sPlayTimeString);
			hPlayTime.Add(")");
			hPlayTime.Add(SGSpecialGlyph.NonBreakableSpaceString);
			hPlayTime.Add(sTruthRecovery);
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000F65B4 File Offset: 0x000F47B4
		public void RefreshNewGame(ComputerConfig hConfig, string sText, string sDateTime, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bAutoScaling)
		{
			this.m_bIsNewGameSlot = true;
			this.m_sDateTime = sDateTime;
			this.m_nDateTimeTicks = -1L;
			if (this.m_hDateTime != null)
			{
				this.m_hDateTime.SetUseDynamicScaling(bAutoScaling);
			}
			if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hDateTime, this.m_sDateTime, hTextPreset, fTextRectWidth, nFontScaling))
			{
				this.m_hDateTime.SetUseDynamicScaling(bAutoScaling);
				this.m_hDateTime.Apply(false);
			}
			if (this.m_hDesc != null)
			{
				this.m_hDesc.SetUseDynamicScaling(bAutoScaling);
			}
			if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hDesc, sText, hTextPreset, fTextRectWidth, nFontScaling))
			{
				this.m_hDesc.SetUseDynamicScaling(bAutoScaling);
				this.m_hDesc.Apply(false);
			}
			UIElement_Computer.SaveSlotData.BuildPlayTimeString(hConfig, SaveSlotsComponent.SaveSlot.GetEmptyPlayTimeString(), string.Empty, UIElement_Computer.SaveSlotData.l_hStringBuilder);
			if (this.m_hPlayTime != null)
			{
				this.m_hPlayTime.SetUseDynamicScaling(bAutoScaling);
			}
			if (SGGlyphString.RefreshGlyphStringNoApply(ref this.m_hPlayTime, UIElement_Computer.SaveSlotData.l_hStringBuilder, hTextPreset, fTextRectWidth, nFontScaling))
			{
				this.m_hPlayTime.SetUseDynamicScaling(bAutoScaling);
				this.m_hPlayTime.Apply(false);
			}
			UIElement_Computer.SaveSlotData.l_hStringBuilder.Clear();
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x000F66C5 File Offset: 0x000F48C5
		public void Clear()
		{
			this.m_bActive = false;
			this.m_nDateTimeTicks = -1L;
			SGGlyphString.ReleaseInstance(ref this.m_hDateTime);
			SGGlyphString.ReleaseInstance(ref this.m_hDesc);
			SGGlyphString.ReleaseInstance(ref this.m_hPlayTime);
		}

		// Token: 0x04002B15 RID: 11029
		public bool m_bActive;

		// Token: 0x04002B16 RID: 11030
		public SGGlyphString m_hDesc;

		// Token: 0x04002B17 RID: 11031
		public string m_sDateTime;

		// Token: 0x04002B18 RID: 11032
		public SGGlyphString m_hDateTime;

		// Token: 0x04002B19 RID: 11033
		public long m_nDateTimeTicks = -1L;

		// Token: 0x04002B1A RID: 11034
		public bool m_bIsNewGameSlot;

		// Token: 0x04002B1B RID: 11035
		public SGGlyphString m_hPlayTime;

		// Token: 0x04002B1C RID: 11036
		private static List<string> l_hStringBuilder = new List<string>(4);
	}
}
