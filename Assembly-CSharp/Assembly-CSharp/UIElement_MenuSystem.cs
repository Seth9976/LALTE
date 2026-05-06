using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000194 RID: 404
public class UIElement_MenuSystem : UIElement
{
	// Token: 0x0600147C RID: 5244 RVA: 0x000AD358 File Offset: 0x000AB558
	public static bool IsMenuSystemShowingTitleScreen()
	{
		return UIElement_MenuSystem.l_hActiveMenuSystem != null && !UIElement_MenuSystem.l_hActiveMenuSystem.isIngameMenu && UIElement_MenuSystem.l_hActiveMenuSystem.m_nCurrentMenu == 0 && UIElement_MenuSystem.l_hActiveMenuSystem.m_hMenuStack[0] == UIElement_MenuSystem.l_hActiveMenuSystem.defaultMenu;
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x000AD3AC File Offset: 0x000AB5AC
	public static bool IsMenuSystemShowingOutOfFocusPage()
	{
		return UIElement_MenuSystem.l_hActiveMenuSystem != null && UIElement_MenuSystem.l_hActiveMenuSystem.m_nCurrentMenu == 0 && UIElement_MenuSystem.l_hActiveMenuSystem.m_hMenuStack[0] == UIElement_MenuSystem.l_hActiveMenuSystem.menuConfig.outOfFocusMenuPage;
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x000AD3F8 File Offset: 0x000AB5F8
	public static bool IsMenuSystemActive()
	{
		return UIElement_MenuSystem.l_hActiveMenuSystem != null;
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x000AD405 File Offset: 0x000AB605
	public static bool UseMenuSystemOverrides()
	{
		return UIElement_MenuSystem.IsMenuSystemActive() && !UIElement_MenuSystem.IsMenuSystemShowingOutOfFocusPage();
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x000AD418 File Offset: 0x000AB618
	public static FogSettings GetActiveRenderSettings()
	{
		if (!(UIElement_MenuSystem.l_hActiveMenuSystem != null))
		{
			return null;
		}
		return UIElement_MenuSystem.l_hActiveMenuSystem.m_hActiveRenderSetting;
	}

	// Token: 0x06001481 RID: 5249 RVA: 0x000AD433 File Offset: 0x000AB633
	public static MaterialProperties GetActiveMaterialProperties()
	{
		if (UIElement_MenuSystem.IsMenuSystemShowingOutOfFocusPage())
		{
			return null;
		}
		if (!(UIElement_MenuSystem.l_hActiveMenuSystem != null))
		{
			return null;
		}
		return UIElement_MenuSystem.l_hActiveMenuSystem.m_hActiveMaterialProperty;
	}

	// Token: 0x06001482 RID: 5250 RVA: 0x000AD458 File Offset: 0x000AB658
	public static bool GetMenuVibration(out CommonSettingsComponent.VibrationSetting nSetting)
	{
		nSetting = CommonSettingsComponent.VibrationSetting.Off;
		if (UIElement_MenuSystem.l_hActiveMenuSystem != null && UIElement_MenuSystem.l_hActiveMenuSystem.m_nCurrentMenu < UIElement_MenuSystem.l_hActiveMenuSystem.m_hMenuStack.Count)
		{
			UIElement_MenuSystem_MenuPage uielement_MenuSystem_MenuPage = UIElement_MenuSystem.l_hActiveMenuSystem.m_hMenuStack[UIElement_MenuSystem.l_hActiveMenuSystem.m_nCurrentMenu];
			UIElement_MenuSystem.l_hTempMultiOptions.Clear();
			uielement_MenuSystem_MenuPage.GetActiveMultiOptions(UIElement_MenuSystem.l_hTempMultiOptions);
			int i = 0;
			int count = UIElement_MenuSystem.l_hTempMultiOptions.Count;
			while (i < count)
			{
				UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = UIElement_MenuSystem.l_hTempMultiOptions[i];
				if (multiOptionEntry.m_nInternalMultiOptionType == UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Vibration_Autofill)
				{
					nSetting = (CommonSettingsComponent.VibrationSetting)multiOptionEntry.m_nUserData0;
					UIElement_MenuSystem.l_hTempMultiOptions.Clear();
					return true;
				}
				i++;
			}
			UIElement_MenuSystem.l_hTempMultiOptions.Clear();
		}
		return false;
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x000AD50A File Offset: 0x000AB70A
	public bool CheckShowMenuSystem()
	{
		return this.menuConfig != null && this.menuConfig.canTriggerMenu && SGFW.GameInput.GetShowMenuButtonDown() && !InteractHandler.Instance.IsComputerBlockingMenu();
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x000AD544 File Offset: 0x000AB744
	public override void Init(SGGameUI.Category hParentCategory)
	{
		base.Init(hParentCategory);
		UIElement_MenuSystem_AutoFillOptions.InitOptions();
		this.GatherMenuPages();
		for (int i = 0; i < this.m_hAllMenus.Count; i++)
		{
			this.m_hAllMenus[i].RuntimeInit(this);
		}
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x000AD58C File Offset: 0x000AB78C
	private void GatherMenuPages()
	{
		this.m_hAllMenus.Clear();
		if (this.defaultMenu != null)
		{
			this.m_hAllMenus.AddUnique(this.defaultMenu);
		}
		for (int i = 0; i < this.m_hAllMenus.Count; i++)
		{
			this.m_hAllMenus[i].CollectGotoPages(this.m_hAllMenus);
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x000AD5F1 File Offset: 0x000AB7F1
	public void SetInputDelay(float fInputDelay)
	{
		this.m_fInputDelay = fInputDelay;
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x000AD5FC File Offset: 0x000AB7FC
	public void OnShow(float fInputDelay, bool bFocusLost = false)
	{
		this.m_bFirstFrame = true;
		this.m_fInputDelay = fInputDelay;
		this.m_nTransitionWaitType = UIElement_MenuSystem.TransitionWaitType.None;
		this.m_hWaitForTransition = null;
		this.m_nApplySettingsState = UIElement_MenuSystem.ApplySettingsState.None;
		this.m_hMenuStack.Clear();
		int i = 0;
		int count = this.m_hAllMenus.Count;
		while (i < count)
		{
			this.m_hAllMenus[i].ResetMenuSystem(this);
			i++;
		}
		this.m_nCurrentMenu = -1;
		if (!bFocusLost)
		{
			if (this.defaultMenu != null)
			{
				this.OnGotoMenu(this.defaultMenu);
			}
			UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
			activeMenuConfig.onShowMenuSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
			if (activeMenuConfig.onMenuShowTransition != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onMenuShowTransition, FuzzyTransition.TransitionType.Menu, 0f);
				this.SetInputDelay(Mathf.Max(fInputDelay, activeMenuConfig.onMenuShowTransition.transitionLength));
				return;
			}
		}
		else
		{
			this.m_nRegainFocusFrameDelay = 0;
			this.OnGotoMenu(this.menuConfig.outOfFocusMenuPage);
		}
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x000AD714 File Offset: 0x000AB914
	private void OnGotoMenuFeedback()
	{
		UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
		activeMenuConfig.onGotoMenuSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
		if (activeMenuConfig.onGotoMenuTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onGotoMenuTransition, FuzzyTransition.TransitionType.Menu, 0f);
		}
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x000AD77C File Offset: 0x000AB97C
	private void OnBackFeedback()
	{
		UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
		activeMenuConfig.onBackSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
		if (activeMenuConfig.onBackTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onBackTransition, FuzzyTransition.TransitionType.Menu, 0f);
		}
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x000AD7E4 File Offset: 0x000AB9E4
	private void OnExitMenuFeedback()
	{
		UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
		activeMenuConfig.onHideMenuSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
		if (activeMenuConfig.onHideMenuTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onHideMenuTransition, FuzzyTransition.TransitionType.Menu, 0f);
		}
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x000AD84C File Offset: 0x000ABA4C
	private void OnApplyFreedback()
	{
		UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
		activeMenuConfig.onApplySound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
		if (activeMenuConfig.onApplyHideAllTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onApplyHideAllTransition, FuzzyTransition.TransitionType.Menu, 0f);
		}
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x000AD8B4 File Offset: 0x000ABAB4
	public void OnChangeMenuSelectionFeedback()
	{
		UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
		activeMenuConfig.onChangeSelectionSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
		if (activeMenuConfig.onChangeSelectionTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onChangeSelectionTransition, FuzzyTransition.TransitionType.Menu, 0f);
		}
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x000AD91C File Offset: 0x000ABB1C
	public void OnChangeMultiOptionFeedback(UIElement_MenuSystem_MenuPage.MenuOption hMenuOption)
	{
		UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
		activeMenuConfig.onChangeMultiOptionSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
		if (hMenuOption.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.SettingVibration)
		{
			SGGameRumble gameRumble = SGFW.GameRumble;
			gameRumble.StopRumbleMask(SGGameRumble.RumbleLayerMask.Menu);
			gameRumble.PushRumblePreset(this.GetActiveMenuConfig().onChangeRumbleFeedback, SGGameRumble.RumbleLayerMask.Menu, 0f, 0f);
		}
		if (activeMenuConfig.onChangeMultiOptionTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onChangeMultiOptionTransition, FuzzyTransition.TransitionType.Menu, 0f);
		}
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x000AD9BC File Offset: 0x000ABBBC
	public void ExecuteMenuOption(UIElement_MenuSystem_MenuPage hPage, UIElement_MenuSystem_MenuPage.MenuOption hMenuOption)
	{
		UIElement_MenuSystem_MenuPage.MenuOptionType menuAction = hMenuOption.menuAction;
		switch (menuAction)
		{
		case UIElement_MenuSystem_MenuPage.MenuOptionType.ReturnToGame:
			this.OnExitMenuFeedback();
			this.OnExitMenu();
			return;
		case UIElement_MenuSystem_MenuPage.MenuOptionType.Back:
			this.OnBackFeedback();
			this.OnGoBack();
			return;
		case UIElement_MenuSystem_MenuPage.MenuOptionType.GoToMenuPage:
			this.OnGotoMenuFeedback();
			this.OnGotoMenu(hMenuOption.gotoPage);
			return;
		case UIElement_MenuSystem_MenuPage.MenuOptionType.MultiOption:
		case UIElement_MenuSystem_MenuPage.MenuOptionType.ChangeGrip:
			break;
		case UIElement_MenuSystem_MenuPage.MenuOptionType.ApplyOptions:
			this.OnApplyFreedback();
			this.m_nApplySettingsState = UIElement_MenuSystem.ApplySettingsState.Apply;
			return;
		case UIElement_MenuSystem_MenuPage.MenuOptionType.QuitGame:
			Application.Quit();
			return;
		case UIElement_MenuSystem_MenuPage.MenuOptionType.Continue:
		{
			UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
			if (activeMenuConfig.onContinueTransition != null)
			{
				this.m_nTransitionWaitType = UIElement_MenuSystem.TransitionWaitType.Continue;
				this.m_hWaitForTransition = activeMenuConfig.onContinueTransition;
				activeMenuConfig.onContinueSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.m_hWaitForTransition, FuzzyTransition.TransitionType.Menu, 0f);
			}
			else
			{
				this.TriggerContinue();
				this.OnExitMenuFeedback();
				this.OnExitMenu();
			}
			BootScript.Instance.OnLeaveTitleScreen(false);
			return;
		}
		case UIElement_MenuSystem_MenuPage.MenuOptionType.NewGame:
		{
			UIElement_MenuSystem_Config activeMenuConfig2 = this.GetActiveMenuConfig();
			if (activeMenuConfig2.onNewGameTransition != null)
			{
				this.m_nTransitionWaitType = UIElement_MenuSystem.TransitionWaitType.NewGame;
				this.m_hWaitForTransition = activeMenuConfig2.onNewGameTransition;
				activeMenuConfig2.onNewGameSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.m_hWaitForTransition, FuzzyTransition.TransitionType.Menu, 0f);
			}
			else
			{
				SGFW.GameLogic.RequestNewGame();
				this.OnExitMenuFeedback();
				this.OnExitMenu();
			}
			BootScript.Instance.OnLeaveTitleScreen(true);
			return;
		}
		case UIElement_MenuSystem_MenuPage.MenuOptionType.ExitToMenu:
		{
			UIElement_MenuSystem_Config activeMenuConfig3 = this.GetActiveMenuConfig();
			if (activeMenuConfig3.onExitToMenuTransition != null)
			{
				this.m_nTransitionWaitType = UIElement_MenuSystem.TransitionWaitType.ExitToMenu;
				this.m_hWaitForTransition = activeMenuConfig3.onExitToMenuTransition;
				activeMenuConfig3.onExitToMenuSound.PlayOnce(SGGameAudio.CHANNEL.ID.Menu, null, 0f, 1f, null, 0f, 0f);
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.m_hWaitForTransition, FuzzyTransition.TransitionType.Menu, 0f);
				return;
			}
			SGFW.GameLogic.RequestMainMenu();
			this.OnExitMenu();
			return;
		}
		default:
			if (menuAction != UIElement_MenuSystem_MenuPage.MenuOptionType.CheatCommand)
			{
				return;
			}
			this.OnExitMenuFeedback();
			this.OnExitMenu();
			break;
		}
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x000ADBFC File Offset: 0x000ABDFC
	private UIElement_MenuSystem_Config GetActiveMenuConfig()
	{
		UIElement_MenuSystem_Config uielement_MenuSystem_Config = this.menuConfig;
		if (this.m_nCurrentMenu >= 0)
		{
			UIElement_MenuSystem_Config menuConfigOverride = this.m_hMenuStack[this.m_nCurrentMenu].menuConfigOverride;
			if (menuConfigOverride != null)
			{
				uielement_MenuSystem_Config = menuConfigOverride;
			}
		}
		return uielement_MenuSystem_Config;
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x000ADC3C File Offset: 0x000ABE3C
	private void UpdateRenderSettings()
	{
		this.m_hActiveRenderSetting = this.GetActiveMenuConfig().renderSetting;
		this.m_hActiveMaterialProperty = ((this.m_hActiveRenderSetting != null) ? this.m_hActiveRenderSetting.backgroundImage : null);
		if (this.m_hActiveMaterialProperty == null && FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null)
		{
			this.m_hActiveMaterialProperty = FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.backgroundMaterialProperties;
		}
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x000ADCA7 File Offset: 0x000ABEA7
	private void OnEnable()
	{
		UIElement_MenuSystem.l_hActiveMenuSystem = this;
		this.UpdateRenderSettings();
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x000ADCB5 File Offset: 0x000ABEB5
	private void OnDisable()
	{
		UIElement_MenuSystem.l_hActiveMenuSystem = null;
		this.m_nTransitionWaitType = UIElement_MenuSystem.TransitionWaitType.None;
		this.m_hWaitForTransition = null;
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x000ADCCC File Offset: 0x000ABECC
	private void OnDestroy()
	{
		UIElement_MenuSystem.l_hActiveMenuSystem = null;
		int i = 0;
		int count = this.m_hAllMenus.Count;
		while (i < count)
		{
			this.m_hAllMenus[i].OnMenuSystemDestroyed();
			i++;
		}
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x000ADD08 File Offset: 0x000ABF08
	private void OnApplyOptions(UIElement_MenuSystem_MenuPage hPage)
	{
		int num = -1;
		int num2 = -1;
		bool flag = false;
		bool flag2 = false;
		hPage.GetActiveMultiOptions(UIElement_MenuSystem.l_hTempMultiOptions);
		int i = 0;
		int count = UIElement_MenuSystem.l_hTempMultiOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = UIElement_MenuSystem.l_hTempMultiOptions[i];
			switch (multiOptionEntry.m_nInternalMultiOptionType)
			{
			case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Vibration_Autofill:
			{
				flag2 = true;
				CommonSettingsComponent.VibrationSetting nUserData = (CommonSettingsComponent.VibrationSetting)multiOptionEntry.m_nUserData0;
				CommonSettingsComponent commonSettingsComponent;
				if (SGFW.GameProfile.GetSaveComponent<CommonSettingsComponent>(out commonSettingsComponent))
				{
					commonSettingsComponent.Vibration = nUserData;
				}
				break;
			}
			case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Resolution_Autofill:
				flag2 = true;
				num = multiOptionEntry.m_nUserData0;
				num2 = multiOptionEntry.m_nUserData1;
				break;
			case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Language_Autofill:
			{
				flag2 = true;
				SGTextHandler.Language nUserData2 = (SGTextHandler.Language)multiOptionEntry.m_nUserData0;
				SGFW.TextHandler.SetLanguage(nUserData2);
				SGFW.GameProfile.SetLanguage(nUserData2);
				break;
			}
			case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.On:
			case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Off:
			{
				bool flag3 = multiOptionEntry.m_nUserData0 == 1;
				UIElement_MenuSystem_MenuPage.MenuOptionType menuAction = multiOptionEntry.m_hTempParent.menuAction;
				if (menuAction != UIElement_MenuSystem_MenuPage.MenuOptionType.SettingFullScreen)
				{
					if (menuAction != UIElement_MenuSystem_MenuPage.MenuOptionType.SettingAudioCaptions)
					{
						if (menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.GameplayFlagToggle)
						{
							if (flag3)
							{
								InteractHandler.Instance.External_AddFlag(multiOptionEntry.m_hTempParent.menuOptionUserString, false);
							}
							else
							{
								InteractHandler.Instance.External_RemoveFlag(multiOptionEntry.m_hTempParent.menuOptionUserString, false);
							}
						}
					}
					else
					{
						flag2 = true;
						CommonSettingsComponent commonSettingsComponent2;
						if (SGFW.GameProfile.GetSaveComponent<CommonSettingsComponent>(out commonSettingsComponent2))
						{
							commonSettingsComponent2.AudioCaptions = flag3;
						}
					}
				}
				else
				{
					flag2 = true;
					flag = flag3;
				}
				break;
			}
			}
			i++;
		}
		if (flag2)
		{
			if (num != -1 && num2 != -1)
			{
				Screen.SetResolution(num, num2, flag);
			}
			SGFW.GameProfile.Save();
		}
		UIElement_MenuSystem.l_hTempMultiOptions.Clear();
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x000ADEA0 File Offset: 0x000AC0A0
	public void SetMenuSystemVisibility(bool bValue, bool bFocusLost = false)
	{
		this.m_hCategory.SetCategoryVisible(bValue);
		if (!bFocusLost)
		{
			SGGameUI gameUI = this.m_hCategory.GetGameUI();
			int i = 0;
			int numCategories = gameUI.GetNumCategories();
			while (i < numCategories)
			{
				SGGameUI.Category category;
				if (gameUI.TryGetCategory(i, out category) && category != this.m_hCategory)
				{
					category.SetHideFlag(SGGameUI.CategoryHideFlags.Menu, bValue);
				}
				i++;
			}
		}
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x000ADEF7 File Offset: 0x000AC0F7
	private void OnExitMenu()
	{
		this.m_fHiddenInfoTrigger = 0f;
		this.m_bHiddenInfoVisible = false;
		if (this.m_nCurrentMenu >= 0)
		{
			this.m_hMenuStack[this.m_nCurrentMenu].OnHide(true);
		}
		this.SetMenuSystemVisibility(false, false);
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x000ADF34 File Offset: 0x000AC134
	private void OnGoBack()
	{
		if (this.m_nCurrentMenu > 0)
		{
			this.m_hMenuStack[this.m_nCurrentMenu].OnHide(true);
			this.m_hMenuStack.RemoveAt(this.m_nCurrentMenu);
			this.m_nCurrentMenu--;
			this.m_hMenuStack[this.m_nCurrentMenu].OnShow();
		}
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x000ADF98 File Offset: 0x000AC198
	private void OnGotoMenu(UIElement_MenuSystem_MenuPage hMenuPage)
	{
		if (hMenuPage == null)
		{
			return;
		}
		if (this.m_nCurrentMenu >= 0)
		{
			this.m_hMenuStack[this.m_nCurrentMenu].OnHide(false);
		}
		this.m_hMenuStack.Add(hMenuPage);
		this.m_nCurrentMenu++;
		this.m_hMenuStack[this.m_nCurrentMenu].OnShow();
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x000ADFFF File Offset: 0x000AC1FF
	public bool IsInputEnabled()
	{
		return !this.m_bFirstFrame & (this.m_fInputDelay <= 0f) & BootScript.l_bIsBootComplete & (this.m_nTransitionWaitType == UIElement_MenuSystem.TransitionWaitType.None) & (this.m_nApplySettingsState == UIElement_MenuSystem.ApplySettingsState.None);
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x000AE038 File Offset: 0x000AC238
	public bool OnUpdate(float fDeltaTime)
	{
		if (this.m_nCurrentMenu != 0 || !(this.m_hMenuStack[0] == this.menuConfig.outOfFocusMenuPage))
		{
			this.UpdateRenderSettings();
			if (this.m_fInputDelay > 0f)
			{
				this.m_fInputDelay -= fDeltaTime;
			}
			if (this.isIngameMenu)
			{
				this.ProcessHiddenInfoRequest();
			}
			if (this.m_nCurrentMenu >= 0)
			{
				bool flag = false;
				if (!this.m_bFirstFrame && this.isIngameMenu && this.m_hMenuStack[this.m_nCurrentMenu] == this.defaultMenu && this.IsInputEnabled() && BootScript.l_bIsBootComplete && SGFW.GameInput.GetShowMenuButtonDown())
				{
					flag = true;
					this.OnExitMenuFeedback();
					this.OnExitMenu();
				}
				if (this.m_nApplySettingsState >= UIElement_MenuSystem.ApplySettingsState.StartDummyFrames && this.m_nApplySettingsState < UIElement_MenuSystem.ApplySettingsState.GoBack)
				{
					this.m_nApplySettingsState++;
					return true;
				}
				UIElement_MenuSystem.ApplySettingsState nApplySettingsState = this.m_nApplySettingsState;
				if (nApplySettingsState == UIElement_MenuSystem.ApplySettingsState.Apply)
				{
					this.OnApplyOptions(this.m_hMenuStack[this.m_nCurrentMenu]);
					this.m_nApplySettingsState = UIElement_MenuSystem.ApplySettingsState.StartDummyFrames;
					return true;
				}
				if (nApplySettingsState == UIElement_MenuSystem.ApplySettingsState.GoBack)
				{
					UIElement_MenuSystem_Config activeMenuConfig = this.GetActiveMenuConfig();
					if (activeMenuConfig.onApplyTransition != null)
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(activeMenuConfig.onApplyTransition, FuzzyTransition.TransitionType.Menu, 0f);
					}
					this.OnGoBack();
					this.m_nApplySettingsState = UIElement_MenuSystem.ApplySettingsState.None;
					return true;
				}
				if (!flag)
				{
					this.m_hMenuStack[this.m_nCurrentMenu].OnUpdate(fDeltaTime, !this.IsInputEnabled());
				}
			}
			this.m_bFirstFrame = false;
			return base.IsVisible();
		}
		SGPlatform instance = SGPlatform.Instance;
		if ((instance.GetPauseRequestState() & SGPlatform.PauseRequestState.FocusLost) != SGPlatform.PauseRequestState.None)
		{
			this.m_nRegainFocusFrameDelay = 0;
			return true;
		}
		this.m_nRegainFocusFrameDelay++;
		if (this.m_nRegainFocusFrameDelay >= 5)
		{
			instance.RequestMissingControllerCheck();
			this.OnExitMenu();
			return false;
		}
		return true;
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x000AE204 File Offset: 0x000AC404
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (this.m_nCurrentMenu >= 0)
		{
			this.m_hMenuStack[this.m_nCurrentMenu].DrawInCommandBuffer(hCommandBuffer, this);
		}
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x000AE228 File Offset: 0x000AC428
	public void OnTransitionFinished(FuzzyTransition hStateTransition)
	{
		if (this.m_nTransitionWaitType == UIElement_MenuSystem.TransitionWaitType.None)
		{
			return;
		}
		if (this.m_hWaitForTransition == hStateTransition.GetTransitionSettings())
		{
			switch (this.m_nTransitionWaitType)
			{
			case UIElement_MenuSystem.TransitionWaitType.NewGame:
				SGFW.GameLogic.RequestNewGame();
				this.OnExitMenu();
				break;
			case UIElement_MenuSystem.TransitionWaitType.Continue:
				this.TriggerContinue();
				this.OnExitMenu();
				break;
			case UIElement_MenuSystem.TransitionWaitType.ExitToMenu:
				this.OnExitMenu();
				SGFW.GameLogic.RequestMainMenu();
				break;
			}
			this.m_nTransitionWaitType = UIElement_MenuSystem.TransitionWaitType.None;
			this.m_hWaitForTransition = null;
		}
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x000AE2AC File Offset: 0x000AC4AC
	private void TriggerContinue()
	{
		SaveSlotsComponent saveSlotsComponent;
		if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
		{
			int num = -1;
			long num2 = 0L;
			int i = 0;
			int saveSlotCount = saveSlotsComponent.GetSaveSlotCount();
			while (i < saveSlotCount)
			{
				SaveSlotsComponent.SaveSlot saveSlot = saveSlotsComponent.GetSaveSlot(i);
				if (saveSlot.m_nDateTimeTicks > num2)
				{
					num2 = saveSlot.m_nDateTimeTicks;
					num = i;
				}
				i++;
			}
			if (num != -1)
			{
				SGFW.GameLogic.SetLoadPending(num, SGGameLogic.LoadGameType.ContinueFromMenu);
			}
		}
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x000AE310 File Offset: 0x000AC510
	private void ProcessHiddenInfoRequest()
	{
		if (SGFW.GameInput.GetButton("HiddenInfo_Primary") && SGFW.GameInput.GetButton("HiddenInfo_Secondary"))
		{
			this.m_fHiddenInfoTrigger += Time.unscaledDeltaTime;
			if (this.m_fHiddenInfoTrigger > 10f)
			{
				int sessionMagicSeed = FuzzyGameState.LoreleiState.GetSessionMagicSeed();
				if (this.m_hGameSessionSeedString == null)
				{
					this.m_hGameSessionSeedString = new GUIContent("");
				}
				new GUIContent();
				this.m_hGameSessionSeedString.text = string.Format("[Seed: 0x{0}]", sessionMagicSeed.ToString("X8"));
				this.m_fHiddenInfoTrigger = 0f;
				this.m_bHiddenInfoVisible = true;
				return;
			}
		}
		else
		{
			this.m_fHiddenInfoTrigger = 0f;
		}
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x000AE3C4 File Offset: 0x000AC5C4
	private void OnGUI()
	{
		base.useGUILayout = false;
		if (Event.current.type == EventType.Repaint && BootScript.l_bIsBootComplete && SGFW.LevelManager.GetState() == SGLevelManager.State.InLevel && SGFW.GameLogic.LevelLogic.IsInIngameMenu())
		{
			if (this.m_hApplicationVersionString == null)
			{
				this.m_hApplicationVersionString = new GUIContent(string.Format("Version: {0}", Application.version));
			}
			if (this.m_bHiddenInfoVisible)
			{
				GUIStyle label = GUI.skin.label;
				Vector2 vector = label.CalcSize(this.m_hApplicationVersionString);
				Rect rect = new Rect(0f, 0f, vector.x, vector.y);
				rect.x = (float)Screen.width - rect.width - 20f;
				rect.y = (float)Screen.height - rect.height - 20f;
				label.Draw(rect, this.m_hApplicationVersionString, false, false, false, false);
				vector = label.CalcSize(this.m_hGameSessionSeedString);
				rect = new Rect(0f, 0f, vector.x, vector.y);
				rect.x = 20f;
				rect.y = (float)Screen.height - rect.height - 20f;
				label.Draw(rect, this.m_hGameSessionSeedString, false, false, false, false);
			}
		}
	}

	// Token: 0x040018AB RID: 6315
	public UIElement_MenuSystem_Config menuConfig;

	// Token: 0x040018AC RID: 6316
	public UIElement_MenuSystem_MenuPage defaultMenu;

	// Token: 0x040018AD RID: 6317
	public bool isIngameMenu;

	// Token: 0x040018AE RID: 6318
	private List<UIElement_MenuSystem_MenuPage> m_hMenuStack = new List<UIElement_MenuSystem_MenuPage>();

	// Token: 0x040018AF RID: 6319
	private List<UIElement_MenuSystem_MenuPage> m_hAllMenus = new List<UIElement_MenuSystem_MenuPage>();

	// Token: 0x040018B0 RID: 6320
	private int m_nCurrentMenu = -1;

	// Token: 0x040018B1 RID: 6321
	private bool m_bFirstFrame = true;

	// Token: 0x040018B2 RID: 6322
	private float m_fInputDelay;

	// Token: 0x040018B3 RID: 6323
	private FogSettings m_hActiveRenderSetting;

	// Token: 0x040018B4 RID: 6324
	private MaterialProperties m_hActiveMaterialProperty;

	// Token: 0x040018B5 RID: 6325
	private UIElement_MenuSystem.TransitionWaitType m_nTransitionWaitType;

	// Token: 0x040018B6 RID: 6326
	private TransitionSettings m_hWaitForTransition;

	// Token: 0x040018B7 RID: 6327
	private UIElement_MenuSystem.ApplySettingsState m_nApplySettingsState;

	// Token: 0x040018B8 RID: 6328
	private static UIElement_MenuSystem l_hActiveMenuSystem = null;

	// Token: 0x040018B9 RID: 6329
	private static List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> l_hTempMultiOptions = new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>(32);

	// Token: 0x040018BA RID: 6330
	private int m_nRegainFocusFrameDelay;

	// Token: 0x040018BB RID: 6331
	private GUIContent m_hGameSessionSeedString;

	// Token: 0x040018BC RID: 6332
	private GUIContent m_hApplicationVersionString;

	// Token: 0x040018BD RID: 6333
	private bool m_bHiddenInfoVisible;

	// Token: 0x040018BE RID: 6334
	private float m_fHiddenInfoTrigger;

	// Token: 0x0200044D RID: 1101
	public enum TransitionWaitType
	{
		// Token: 0x04002B51 RID: 11089
		None,
		// Token: 0x04002B52 RID: 11090
		NewGame,
		// Token: 0x04002B53 RID: 11091
		Continue,
		// Token: 0x04002B54 RID: 11092
		ExitToMenu
	}

	// Token: 0x0200044E RID: 1102
	public enum ApplySettingsState
	{
		// Token: 0x04002B56 RID: 11094
		None,
		// Token: 0x04002B57 RID: 11095
		Apply,
		// Token: 0x04002B58 RID: 11096
		StartDummyFrames,
		// Token: 0x04002B59 RID: 11097
		GoBack = 32
	}
}
