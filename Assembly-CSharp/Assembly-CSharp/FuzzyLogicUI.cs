using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200017C RID: 380
public class FuzzyLogicUI : SGGameUI
{
	// Token: 0x060012F8 RID: 4856 RVA: 0x000A0B24 File Offset: 0x0009ED24
	private static UIElement_InfoBackground CreateInfoBackground(Scene scene)
	{
		UIElement_InfoBackground uielement_InfoBackground = new GameObject("HUD_Info_Background").AddComponent<UIElement_InfoBackground>();
		uielement_InfoBackground.depth = 2;
		uielement_InfoBackground.gameObject.SetActive(false);
		SceneManager.MoveGameObjectToScene(uielement_InfoBackground.gameObject, scene);
		return uielement_InfoBackground;
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x000A0B54 File Offset: 0x0009ED54
	public override void InitElementsFromScene(Scene scene)
	{
		this.m_hInfoUI.Clear();
		Camera camera = this.m_hGameViewElementsRenderer.GetCamera();
		for (int i = 0; i < 10; i++)
		{
			FuzzyLogicUI.InfoUI infoUI = new FuzzyLogicUI.InfoUI();
			GameObject gameObject = new GameObject(string.Format("HUD_Info_{0}", i.ToString("00")));
			infoUI.m_hTextElement = gameObject.AddComponent<UIElement_SGText>();
			infoUI.m_nDefaultView = infoUI.m_hTextElement.parentView;
			SceneManager.MoveGameObjectToScene(gameObject, scene);
			infoUI.Clear();
			infoUI.m_hTextElement.gameObject.SetActive(false);
			infoUI.m_hCamera = camera;
			this.m_hInfoUI.Add(infoUI);
		}
		this.m_hInfoBackground = FuzzyLogicUI.CreateInfoBackground(scene);
		this.m_hInfoBackground.m_hInfoUI.AddRange(this.m_hInfoUI);
		for (int j = 0; j < 10; j++)
		{
			UIElement_InfoBackground uielement_InfoBackground = FuzzyLogicUI.CreateInfoBackground(scene);
			uielement_InfoBackground.m_hInfoUI.Add(this.m_hInfoUI[j]);
			this.m_hInfoBackgroundMulti.Add(uielement_InfoBackground);
		}
		base.InitElementsFromScene(scene);
		this.m_hGameViewPuzzle = base.FindElementByName("Interact_GameViewPuzzle") as UIElement_GameViewPuzzle;
		if (this.m_hGameViewPuzzle != null)
		{
			this.m_hGameViewPuzzle.SetGameViewMaterial(SGGameView.GetInstance().GetGameViewMaterial());
		}
		this.m_hPointConnectUI = base.FindElementByName("HUD_PointConnectUI") as PointConnectUI;
		if (this.m_hPointConnectUI != null)
		{
			this.m_hPointConnectUI.SetWorldPosCamera(this.m_hGameViewElementsRenderer.GetCamera());
		}
		UIElement_SGText uielement_SGText = base.FindElementByName("HUD_InfoTemplate") as UIElement_SGText;
		if (uielement_SGText != null)
		{
			uielement_SGText.gameObject.SetActive(false);
			foreach (FuzzyLogicUI.InfoUI infoUI2 in this.m_hInfoUI)
			{
				infoUI2.m_hTextElement.autoScaleContent = uielement_SGText.autoScaleContent;
				infoUI2.m_hTextElement.parentView = uielement_SGText.parentView;
				infoUI2.m_hTextElement.renderQueue = uielement_SGText.renderQueue;
				infoUI2.m_hTextElement.textPreset = uielement_SGText.textPreset;
				infoUI2.m_hTextElement.hAlign = uielement_SGText.hAlign;
				infoUI2.m_hTextElement.vAlign = uielement_SGText.vAlign;
			}
		}
		UIElement_PopupMessage uielement_PopupMessage = base.FindElementByName("PopupUI_Message") as UIElement_PopupMessage;
		if (uielement_PopupMessage != null)
		{
			this.m_hCommonPopupUI = new FuzzyLogicUI.PopupUI(uielement_PopupMessage, scene);
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(uielement_PopupMessage.gameObject);
			UIElement_PopupMessage component = gameObject2.GetComponent<UIElement_PopupMessage>();
			component.depth += 2;
			gameObject2.name = "PopupUI_Memory";
			gameObject2.transform.SetParent(uielement_PopupMessage.transform, false);
			this.m_hMemoryPopupUI = new FuzzyLogicUI.PopupUI(component, scene);
		}
		this.m_hEconomyPopupUI = base.FindElementByName("PopupUI_Economy") as UIElement_PopupEconomy;
		this.m_hLaserUIVignetteElements.Clear();
		this.m_hLaserUIVignetteElements.Add(base.FindElementByName("LaserUI_Vignette_Bottom"));
		this.m_hLaserUIVignetteElements.Add(base.FindElementByName("LaserUI_Vignette_Top"));
		this.m_hLaserUIVignetteElements.Add(base.FindElementByName("LaserUI_Vignette_Right"));
		this.m_hLaserUIVignetteElements.Add(base.FindElementByName("LaserUI_Vignette_Left"));
		if (base.GetCategory("LaserUI_", out this.m_hLaserUICategory))
		{
			this.m_hLaserUICategory.SetCategoryVisible(false);
		}
		this.m_hCutsceneSubtitleElement = base.FindElementByName("Cutscene_Subtitle") as UIElement_SGText;
		this.m_hInteractSubtitleElement = base.FindElementByName("Interact_Subtitle") as UIElement_SGText;
		if (base.GetCategory("AudioCaption_", out this.m_hAudioCaptionCategory))
		{
			this.m_hAudioCaptionCategory.SetCategoryVisible(false);
			UIElement_SGText uielement_SGText2 = base.FindElementByName("AudioCaption_Subtitle") as UIElement_SGText;
			if (uielement_SGText2 != null)
			{
				this.m_hAudioCaption = new FuzzyLogicUI.AudioCaption(uielement_SGText2);
			}
			if (uielement_SGText2 == null)
			{
				this.m_hAudioCaptionCategory = null;
			}
		}
		if (base.GetCategory("InteractAudioCaption_", out this.m_hAudioCaptionInteractCategory))
		{
			this.m_hAudioCaptionCategory.SetCategoryVisible(false);
			UIElement_SGText uielement_SGText3 = base.FindElementByName("InteractAudioCaption_Subtitle") as UIElement_SGText;
			if (uielement_SGText3 != null)
			{
				this.m_hAudioCaptionInteract = new FuzzyLogicUI.AudioCaption(uielement_SGText3);
			}
			if (uielement_SGText3 == null)
			{
				this.m_hAudioCaptionInteractCategory = null;
			}
		}
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x000A0F94 File Offset: 0x0009F194
	protected override void OnResolutionChanged_Internal()
	{
		if (this.m_nLastScreenWidth != Screen.width || this.m_nLastScreenHeight != Screen.height)
		{
			this.m_nLastScreenWidth = Screen.width;
			this.m_nLastScreenHeight = Screen.height;
			if (this.m_hAudioCaption != null)
			{
				this.m_hAudioCaption.ResetOffset();
			}
			if (this.m_hAudioCaptionInteract != null)
			{
				this.m_hAudioCaptionInteract.ResetOffset();
			}
		}
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x000A0FF8 File Offset: 0x0009F1F8
	protected override void OnPreGameViewCommandBufferFill(List<UIElement> hUIElements)
	{
		float num = ((LevelConfig.Active.audioSettings != null) ? LevelConfig.Active.audioSettings.captionSubtitlePadding : 0f);
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		float num2 = (float)(deviceSpecific.UI_SCREEN_HEIGHT - deviceSpecific.GAMEVIEW_HEIGHT) * 0.5f;
		float num3 = 0f;
		if (this.m_hInteractSubtitleElement != null && this.m_hInteractSubtitleElement.IsVisible())
		{
			float textHeightDynamic = this.m_hInteractSubtitleElement.GetTextHeightDynamic();
			if (textHeightDynamic > 0f)
			{
				num3 += textHeightDynamic + num + num2;
				num2 = 0f;
			}
		}
		if (this.m_hCutsceneSubtitleElement != null && this.m_hCutsceneSubtitleElement.IsVisible())
		{
			float textHeightDynamic2 = this.m_hCutsceneSubtitleElement.GetTextHeightDynamic();
			if (textHeightDynamic2 > 0f)
			{
				num3 += textHeightDynamic2 + num + num2;
			}
		}
		if (this.m_hAudioCaption != null)
		{
			this.m_hAudioCaption.SetOffset(num3);
			num3 += this.m_hAudioCaption.GetOffset();
		}
		if (this.m_hAudioCaptionInteract != null)
		{
			this.m_hAudioCaptionInteract.SetOffset(num3);
		}
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x000A10FC File Offset: 0x0009F2FC
	public int TriggerAudioCaption(string sCaption, float fDelay, float fTime, bool bLoop)
	{
		FuzzyLogicUI.AudioCaption audioCaption = this.m_hAudioCaption;
		bool flag = InteractHandler.Instance.IsInteractInProgress();
		if (SGFW.GameLogic.LevelLogic.IsPuzzleViewActive())
		{
			flag = true;
		}
		if (flag)
		{
			if (this.m_hAudioCaption != null && this.m_hAudioCaption.GetHandle() != 0)
			{
				if (this.m_hAudioCaption.IsLooped())
				{
					this.m_hAudioCaption.GotoState(FuzzyLogicUI.AudioCaption.State.FadeIn);
				}
				else
				{
					this.m_hAudioCaption.OnReset();
				}
			}
			audioCaption = this.m_hAudioCaptionInteract;
		}
		else
		{
			this.m_hAudioCaptionInteract.OnReset();
		}
		if (audioCaption != null)
		{
			FuzzyLogicUI.AudioCaption audioCaption2 = audioCaption;
			int num = this.m_nAudioCaptionHandleCounter + 1;
			this.m_nAudioCaptionHandleCounter = num;
			audioCaption2.OnStart(num, sCaption, fDelay, fTime, bLoop);
			return this.m_nAudioCaptionHandleCounter;
		}
		return 0;
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x000A11A8 File Offset: 0x0009F3A8
	public void SetAudioCaptionVolume(int nHandle, float fAlpha)
	{
		if (nHandle == 0)
		{
			return;
		}
		if (this.m_hAudioCaption != null && this.m_hAudioCaption.GetHandle() == nHandle)
		{
			this.m_hAudioCaption.SetVolume(fAlpha);
			return;
		}
		if (this.m_hAudioCaptionInteract != null && this.m_hAudioCaptionInteract.GetHandle() == nHandle)
		{
			this.m_hAudioCaptionInteract.SetVolume(fAlpha);
		}
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x000A1200 File Offset: 0x0009F400
	public void StopAudioCaption(int nHandle)
	{
		if (nHandle == 0)
		{
			return;
		}
		if (this.m_hAudioCaption != null && this.m_hAudioCaption.GetHandle() == nHandle)
		{
			this.m_hAudioCaption.OnStop();
			return;
		}
		if (this.m_hAudioCaptionInteract != null && this.m_hAudioCaptionInteract.GetHandle() == nHandle)
		{
			this.m_hAudioCaptionInteract.OnStop();
		}
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x000A1254 File Offset: 0x0009F454
	public void OnChangeRoom(RoomParent hRoomInstance)
	{
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x000A1258 File Offset: 0x0009F458
	public override void OnReset()
	{
		base.OnReset();
		this.ClearPopups();
		this.ResetLaserUI();
		if (this.m_hAudioCaption != null)
		{
			this.m_hAudioCaption.OnReset();
		}
		if (this.m_hAudioCaptionInteract != null)
		{
			this.m_hAudioCaptionInteract.OnReset();
		}
		foreach (FuzzyLogicUI.InfoUI infoUI in this.m_hInfoUI)
		{
			infoUI.Clear();
		}
		foreach (UIElement_InfoBackground uielement_InfoBackground in this.m_hInfoBackgroundMulti)
		{
			uielement_InfoBackground.UpdateState(false, false);
		}
		this.m_hInfoBackground.UpdateState(false, false);
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x000A1330 File Offset: 0x0009F530
	private void ResetLaserUI()
	{
		this.m_bLaserUIVisible = false;
		if (this.m_hLaserUICategory != null)
		{
			this.m_hLaserUICategory.SetCategoryVisible(this.m_bLaserUIVisible);
		}
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x000A1352 File Offset: 0x0009F552
	public bool IsLaserUIVisible()
	{
		return this.m_bLaserUIVisible;
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x000A135C File Offset: 0x0009F55C
	public override void OnUpdate(float fDeltaTime, bool bIsPassiveLoop)
	{
		this.UpdateLaserUI(fDeltaTime, bIsPassiveLoop);
		bool flag = false;
		CommonSettingsComponent commonSettingsComponent;
		if (SGFW.GameProfile.GetSaveComponent<CommonSettingsComponent>(out commonSettingsComponent))
		{
			flag = commonSettingsComponent.AudioCaptions;
		}
		if (this.m_hAudioCaptionCategory != null)
		{
			bool flag2 = !bIsPassiveLoop && flag;
			bool flag3 = true;
			if (this.m_hAudioCaptionInteract != null && this.m_hAudioCaptionInteract.GetUIElement().IsVisible())
			{
				flag3 = false;
				flag2 = false;
			}
			this.m_hAudioCaptionCategory.SetCategoryVisible(flag2);
			if (!bIsPassiveLoop && flag3)
			{
				this.m_hAudioCaption.OnUpdate(fDeltaTime);
			}
		}
		if (this.m_hAudioCaptionInteractCategory != null)
		{
			this.m_hAudioCaptionInteractCategory.SetCategoryVisible(flag);
			this.m_hAudioCaptionInteract.OnUpdate(fDeltaTime);
		}
		if (this.m_hCommonPopupUI != null)
		{
			this.m_hCommonPopupUI.Update(fDeltaTime, bIsPassiveLoop);
		}
		if (this.m_hMemoryPopupUI != null)
		{
			this.m_hMemoryPopupUI.Update(fDeltaTime, bIsPassiveLoop);
		}
		if (this.m_hEconomyPopupUI != null)
		{
			this.m_hEconomyPopupUI.OnUpdate(fDeltaTime);
		}
		this.UpdateHintUI(fDeltaTime, bIsPassiveLoop);
		this.UpdatePointConnectUI(fDeltaTime, bIsPassiveLoop);
		base.OnUpdate(fDeltaTime, bIsPassiveLoop);
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x000A1454 File Offset: 0x0009F654
	public void SetCurrentPointConnectUI(PointConnectUI.ActivePointsData_Base hPoints)
	{
		if (this.m_hPointConnectUI != null)
		{
			this.m_hPointConnectUI.SetActivePoints(hPoints);
		}
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x000A1470 File Offset: 0x0009F670
	public void UpdatePointConnectUI(float fDeltaTime, bool bIsPassiveLoop)
	{
		if (this.m_hPointConnectUI != null)
		{
			this.m_hPointConnectUI.gameObject.SetActive(!bIsPassiveLoop);
		}
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x000A1494 File Offset: 0x0009F694
	public void UpdateLaserUI(float fDeltaTime, bool bIsPassiveLoop)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		SGGameCamera levelCameraInst = levelLogic.GetLevelCameraInst();
		GlobalShaderParams globalShaderParams = ((levelCameraInst != null) ? levelCameraInst.GetGlobalShaderParams() : null);
		if (globalShaderParams != null)
		{
			FogSettings currentRenderSettings = globalShaderParams.GetCurrentRenderSettings();
			this.m_bLaserUIVisible = currentRenderSettings.showLaserUI;
			if (this.m_hLaserUICategory != null)
			{
				this.m_hLaserUICategory.SetCategoryVisible(this.m_bLaserUIVisible);
			}
		}
		if (this.m_bLaserUIVisible && FuzzyGameState.LoreleiState.l_hLoreleiInstance.IsLaserDetectorsActivated())
		{
			float laserDetectorSignal = levelLogic.GetLaserDetectorSignal();
			float laserEyesFlickerValue = levelLogic.GetLorelei().GetLaserEyesFlickerValue();
			float num = laserDetectorSignal * (1f - loreleiSettings.laserEyesVignettePulseLowestAlpha);
			float num2 = Mathf.Lerp(loreleiSettings.laserEyesVignettePulseDurationMax, loreleiSettings.laserEyesVignettePulseDurationMin, laserDetectorSignal);
			this.m_fLaserUIVignettePulseTime += fDeltaTime * Mathf.Min(6.2831855f / Mathf.Max(Mathf.Epsilon, num2), 120f);
			float num3 = 1f - num * 0.5f + Mathf.Sin(this.m_fLaserUIVignettePulseTime) * num;
			num3 = Mathf.Lerp(loreleiSettings.laserEyesVignettePulseLowestAlpha, num3, laserEyesFlickerValue);
			num3 *= loreleiSettings.laserEyesVignetteDetectorAlphaScaler.Evaluate(laserDetectorSignal);
			for (int i = 0; i < this.m_hLaserUIVignetteElements.Count; i++)
			{
				UIElement uielement = this.m_hLaserUIVignetteElements[i];
				if (uielement != null)
				{
					uielement.SetAlphaScaler(num3);
				}
			}
		}
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x000A15FC File Offset: 0x0009F7FC
	private void UpdateHintUI(float fDeltaTime, bool bIsPassiveLoop)
	{
		bool flag = !bIsPassiveLoop;
		bool flag2 = false;
		if (LevelConfig.Active.interactShared != null)
		{
			flag &= LevelConfig.Active.interactShared.showInfoDisplayMode != InteractSharedSettings.InfoDisplayMode.Off;
			flag2 = LevelConfig.Active.interactShared.showInfoPerInfoBackground;
		}
		foreach (FuzzyLogicUI.InfoUI infoUI in this.m_hInfoUI)
		{
			infoUI.m_hTextElement.gameObject.SetActive(flag && infoUI.m_hInteract != null && infoUI.m_hInteract.gameObject.activeInHierarchy);
			infoUI.Update(fDeltaTime);
		}
		foreach (UIElement_InfoBackground uielement_InfoBackground in this.m_hInfoBackgroundMulti)
		{
			uielement_InfoBackground.UpdateState(flag && flag2, false);
		}
		this.m_hInfoBackground.UpdateState(flag && !flag2, false);
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x000A1710 File Offset: 0x0009F910
	public void BeginHintUI(Interact hInteract)
	{
		if (hInteract == null || !hInteract.HasInfoString())
		{
			return;
		}
		using (List<FuzzyLogicUI.InfoUI>.Enumerator enumerator = this.m_hInfoUI.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.m_hInteract == hInteract)
				{
					return;
				}
			}
		}
		foreach (FuzzyLogicUI.InfoUI infoUI in this.m_hInfoUI)
		{
			if (infoUI.m_hInteract == null)
			{
				infoUI.OnStart(hInteract);
				break;
			}
		}
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x000A17D0 File Offset: 0x0009F9D0
	public void EndHintUI(Interact hInteract)
	{
		foreach (FuzzyLogicUI.InfoUI infoUI in this.m_hInfoUI)
		{
			if (infoUI.m_hInteract == hInteract)
			{
				infoUI.Clear();
			}
		}
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x000A1830 File Offset: 0x0009FA30
	public void ClearPopups()
	{
		if (this.m_hCommonPopupUI != null)
		{
			this.m_hCommonPopupUI.ClearPopups();
		}
		if (this.m_hMemoryPopupUI != null)
		{
			this.m_hMemoryPopupUI.ClearPopups();
		}
		if (this.m_hEconomyPopupUI != null)
		{
			this.m_hEconomyPopupUI.Clear();
		}
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x000A187C File Offset: 0x0009FA7C
	public void QueueNotebookPopup(string sMessage, float fCustomDelay = -1f, bool bPassiveLoopBlock = true, bool bStrikePopup = false)
	{
		if (this.m_hCommonPopupUI != null)
		{
			this.m_hCommonPopupUI.QueueNotebookPopup(sMessage, fCustomDelay, bPassiveLoopBlock, bStrikePopup);
		}
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x000A1896 File Offset: 0x0009FA96
	public void QueueMemoryPopup(string sMessage, float fCustomDelay = -1f)
	{
		if (this.m_hMemoryPopupUI != null)
		{
			this.m_hMemoryPopupUI.QueueMemoryPopup(sMessage, fCustomDelay);
		}
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x000A18AD File Offset: 0x0009FAAD
	public bool IsEconomyPopupVisible()
	{
		return this.m_hEconomyPopupUI != null && this.m_hEconomyPopupUI.IsActive();
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x000A18CA File Offset: 0x0009FACA
	public void ShowEconomyPopup(int nStartAmount, bool bSilent = false)
	{
		if (this.m_hEconomyPopupUI != null)
		{
			this.m_hEconomyPopupUI.OnShow(nStartAmount, bSilent);
		}
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x000A18E7 File Offset: 0x0009FAE7
	public void HideEconomyPopup(int nAmountDiff = 0)
	{
		if (this.m_hEconomyPopupUI != null)
		{
			this.m_hEconomyPopupUI.OnHide(nAmountDiff);
		}
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x000A1903 File Offset: 0x0009FB03
	public void QueueEconomyPopup(int nAmountDiff)
	{
		if (this.m_hEconomyPopupUI != null)
		{
			this.m_hEconomyPopupUI.OnQueue(nAmountDiff);
		}
	}

	// Token: 0x04001708 RID: 5896
	private UIElement_InfoBackground m_hInfoBackground;

	// Token: 0x04001709 RID: 5897
	private UIElement_GameViewPuzzle m_hGameViewPuzzle;

	// Token: 0x0400170A RID: 5898
	private List<UIElement_InfoBackground> m_hInfoBackgroundMulti = new List<UIElement_InfoBackground>();

	// Token: 0x0400170B RID: 5899
	private bool m_bLaserUIVisible;

	// Token: 0x0400170C RID: 5900
	private float m_fLaserUIVignettePulseTime;

	// Token: 0x0400170D RID: 5901
	private List<UIElement> m_hLaserUIVignetteElements = new List<UIElement>(4);

	// Token: 0x0400170E RID: 5902
	private SGGameUI.Category m_hLaserUICategory;

	// Token: 0x0400170F RID: 5903
	private const int MAX_INFO_UI = 10;

	// Token: 0x04001710 RID: 5904
	private List<FuzzyLogicUI.InfoUI> m_hInfoUI = new List<FuzzyLogicUI.InfoUI>(10);

	// Token: 0x04001711 RID: 5905
	private PointConnectUI m_hPointConnectUI;

	// Token: 0x04001712 RID: 5906
	private int m_nAudioCaptionHandleCounter;

	// Token: 0x04001713 RID: 5907
	private SGGameUI.Category m_hAudioCaptionCategory;

	// Token: 0x04001714 RID: 5908
	private SGGameUI.Category m_hAudioCaptionInteractCategory;

	// Token: 0x04001715 RID: 5909
	private FuzzyLogicUI.AudioCaption m_hAudioCaption;

	// Token: 0x04001716 RID: 5910
	private FuzzyLogicUI.AudioCaption m_hAudioCaptionInteract;

	// Token: 0x04001717 RID: 5911
	private UIElement_SGText m_hCutsceneSubtitleElement;

	// Token: 0x04001718 RID: 5912
	private UIElement_SGText m_hInteractSubtitleElement;

	// Token: 0x04001719 RID: 5913
	private int m_nLastScreenWidth = -1;

	// Token: 0x0400171A RID: 5914
	private int m_nLastScreenHeight = -1;

	// Token: 0x0400171B RID: 5915
	private FuzzyLogicUI.PopupUI m_hCommonPopupUI;

	// Token: 0x0400171C RID: 5916
	private FuzzyLogicUI.PopupUI m_hMemoryPopupUI;

	// Token: 0x0400171D RID: 5917
	private UIElement_PopupEconomy m_hEconomyPopupUI;

	// Token: 0x02000424 RID: 1060
	private class AudioCaption
	{
		// Token: 0x06001F59 RID: 8025 RVA: 0x000F3C3E File Offset: 0x000F1E3E
		public AudioCaption(UIElement_SGText hAudioCaptionElement)
		{
			this.m_hAudioCaptionElement = hAudioCaptionElement;
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x000F3C5F File Offset: 0x000F1E5F
		public UIElement_SGText GetUIElement()
		{
			return this.m_hAudioCaptionElement;
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x000F3C67 File Offset: 0x000F1E67
		public int GetHandle()
		{
			return this.m_nHandle;
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000F3C70 File Offset: 0x000F1E70
		public void OnStart(int nHandle, string sText, float fDelay, float fDisplayTime, bool bLoop)
		{
			this.m_nHandle = nHandle;
			this.m_nPlaybackFlags = (bLoop ? ((FuzzyLogicUI.AudioCaption.PlaybackFlags)3) : FuzzyLogicUI.AudioCaption.PlaybackFlags.None);
			this.m_hAudioSettings = LevelConfig.Active.audioSettings;
			this.m_hAudioCaptionElement.SetText(sText);
			this.m_fDisplayTime = fDisplayTime;
			this.m_fFadeInDelay = fDelay;
			if (this.m_hAudioSettings != null && this.m_fDisplayTime <= 0f)
			{
				this.m_fDisplayTime = this.m_hAudioSettings.captionStandardDisplayTime;
			}
			if (this.m_sCaption == sText && this.m_nState != FuzzyLogicUI.AudioCaption.State.FadeOut)
			{
				return;
			}
			this.m_fCurrentOffset = 0f;
			this.m_sCaption = sText;
			this.m_fStateTime = 0f;
			this.m_fVolume = 1f;
			this.m_fCurrentAlphaScaler = 0f;
			this.m_hAudioCaptionElement.SetAlphaScaler(this.m_fCurrentAlphaScaler);
			if (((this.m_hAudioSettings != null) ? this.m_hAudioSettings.captionFadeInTime : 0f) > 0f)
			{
				this.GotoState(FuzzyLogicUI.AudioCaption.State.FadeIn);
				return;
			}
			this.GotoState(FuzzyLogicUI.AudioCaption.State.Display);
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x000F3D78 File Offset: 0x000F1F78
		public float GetOffset()
		{
			float num = 0f;
			if (this.m_hAudioCaptionElement.IsVisible())
			{
				num = this.m_hAudioCaptionElement.GetTextHeightDynamic();
				if (LevelConfig.Active.audioSettings != null && num > 0f)
				{
					num += LevelConfig.Active.audioSettings.captionSubtitlePadding;
				}
				num += this.m_fCurrentOffset;
			}
			return num;
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x000F3DD0 File Offset: 0x000F1FD0
		public void SetOffset(float fOffset)
		{
			if (this.m_hAudioCaptionElement.IsVisible())
			{
				float fCurrentOffset = this.m_fCurrentOffset;
				this.m_fCurrentOffset = Mathf.Max(this.m_fCurrentOffset, fOffset);
				if (this.m_fCurrentOffset > fCurrentOffset)
				{
					this.GotoState(FuzzyLogicUI.AudioCaption.State.None);
					return;
				}
				this.m_hAudioCaptionElement.SetAnimationOffsetY(this.m_fCurrentOffset);
			}
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x000F3E25 File Offset: 0x000F2025
		public void ResetOffset()
		{
			if (this.m_fCurrentOffset != 0f)
			{
				this.m_fCurrentOffset = 0f;
				this.m_hAudioCaptionElement.SetAnimationOffsetY(this.m_fCurrentOffset);
			}
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x000F3E50 File Offset: 0x000F2050
		public void OnStop()
		{
			this.m_nHandle = 0;
			if (this.m_nState == FuzzyLogicUI.AudioCaption.State.FadeIn && this.m_fStateTime == 0f)
			{
				this.GotoState(FuzzyLogicUI.AudioCaption.State.None);
				return;
			}
			if ((this.m_nPlaybackFlags & FuzzyLogicUI.AudioCaption.PlaybackFlags.Loop) != FuzzyLogicUI.AudioCaption.PlaybackFlags.None)
			{
				this.m_nPlaybackFlags &= (FuzzyLogicUI.AudioCaption.PlaybackFlags)(-2);
				return;
			}
			if (((this.m_hAudioSettings != null) ? this.m_hAudioSettings.captionFadeOutTime : 0f) > 0f)
			{
				this.GotoState(FuzzyLogicUI.AudioCaption.State.FadeOut);
				return;
			}
			this.GotoState(FuzzyLogicUI.AudioCaption.State.None);
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000F3ED4 File Offset: 0x000F20D4
		public void GotoState(FuzzyLogicUI.AudioCaption.State nState)
		{
			this.m_nState = nState;
			this.m_fStateTime = 0f;
			if (this.m_nState == FuzzyLogicUI.AudioCaption.State.FadeIn)
			{
				this.m_fCurrentAlphaScaler = 0f;
				this.m_hAudioCaptionElement.SetAlphaScaler(this.m_fCurrentAlphaScaler);
			}
			if (this.m_nState == FuzzyLogicUI.AudioCaption.State.None)
			{
				this.m_nHandle = 0;
				this.m_fCurrentOffset = 0f;
				this.m_sCaption = string.Empty;
				this.m_hAudioCaptionElement.SetText(this.m_sCaption);
				this.m_fCurrentAlphaScaler = 0f;
				this.m_hAudioCaptionElement.SetAlphaScaler(this.m_fCurrentAlphaScaler);
			}
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000F3F6A File Offset: 0x000F216A
		public bool IsLooped()
		{
			return (this.m_nPlaybackFlags & FuzzyLogicUI.AudioCaption.PlaybackFlags.StartedAsLoop) > FuzzyLogicUI.AudioCaption.PlaybackFlags.None;
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x000F3F77 File Offset: 0x000F2177
		public FuzzyLogicUI.AudioCaption.State GetState()
		{
			return this.m_nState;
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x000F3F7F File Offset: 0x000F217F
		public bool IsActive()
		{
			if (this.m_nState == FuzzyLogicUI.AudioCaption.State.None)
			{
				return false;
			}
			if (this.m_nState == FuzzyLogicUI.AudioCaption.State.FadeIn)
			{
				float fStateTime = this.m_fStateTime;
				return true;
			}
			return true;
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x000F3FA4 File Offset: 0x000F21A4
		public void OnUpdate(float fDeltaTime)
		{
			this.m_fStateTime += fDeltaTime;
			switch (this.m_nState)
			{
			case FuzzyLogicUI.AudioCaption.State.FadeIn:
			{
				float num = ((this.m_hAudioSettings != null) ? this.m_hAudioSettings.captionFadeInTime : 0f);
				if (this.m_fStateTime > num + this.m_fFadeInDelay)
				{
					this.GotoState(FuzzyLogicUI.AudioCaption.State.Display);
				}
				break;
			}
			case FuzzyLogicUI.AudioCaption.State.Display:
				if (this.m_fStateTime > this.m_fDisplayTime + this.m_fFadeInDelay && (this.m_nPlaybackFlags & FuzzyLogicUI.AudioCaption.PlaybackFlags.Loop) == FuzzyLogicUI.AudioCaption.PlaybackFlags.None)
				{
					this.OnStop();
				}
				break;
			case FuzzyLogicUI.AudioCaption.State.FadeOut:
			{
				float num2 = ((this.m_hAudioSettings != null) ? this.m_hAudioSettings.captionFadeOutTime : 0f);
				if (this.m_fStateTime > num2)
				{
					this.GotoState(FuzzyLogicUI.AudioCaption.State.None);
				}
				break;
			}
			}
			if (this.m_nState == FuzzyLogicUI.AudioCaption.State.FadeOut)
			{
				this.m_hAudioCaptionElement.SetAlphaScaler(this.m_fCurrentAlphaScaler * this.GetStateAlpha());
				return;
			}
			if (this.m_hAudioSettings != null)
			{
				this.m_fCurrentAlphaScaler = Mathf.Lerp(this.m_fCurrentAlphaScaler, this.GetStateAlpha() * this.GetVolumeAlpha(), this.m_hAudioSettings.captionAlphaLerp * fDeltaTime);
			}
			else
			{
				this.m_fCurrentAlphaScaler = this.GetStateAlpha() * this.GetVolumeAlpha();
			}
			this.m_hAudioCaptionElement.SetAlphaScaler(this.m_fCurrentAlphaScaler);
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x000F40F2 File Offset: 0x000F22F2
		public void SetVolume(float fVolume)
		{
			this.m_fVolume = fVolume;
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x000F40FC File Offset: 0x000F22FC
		private float GetStateAlpha()
		{
			float num = 1f;
			switch (this.m_nState)
			{
			case FuzzyLogicUI.AudioCaption.State.None:
				num = 0f;
				break;
			case FuzzyLogicUI.AudioCaption.State.FadeIn:
				if ((this.m_nPlaybackFlags & FuzzyLogicUI.AudioCaption.PlaybackFlags.StartedAsLoop) == FuzzyLogicUI.AudioCaption.PlaybackFlags.None && this.m_hAudioSettings != null)
				{
					num = this.m_hAudioSettings.captionFadeAlpha.ExtEvaluateNormalized(this.m_hAudioSettings.captionFadeInTime, Mathf.Max(this.m_fStateTime - this.m_fFadeInDelay, 0f));
				}
				break;
			case FuzzyLogicUI.AudioCaption.State.FadeOut:
				num = 0f;
				if (this.m_hAudioSettings != null && this.m_hAudioSettings.captionFadeOutTime > 0f)
				{
					float num2 = 1f - Mathf.Clamp01(this.m_fStateTime / this.m_hAudioSettings.captionFadeOutTime);
					num = this.m_hAudioSettings.captionFadeAlpha.Evaluate(num2);
				}
				break;
			}
			return num;
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x000F41E6 File Offset: 0x000F23E6
		private float GetVolumeAlpha()
		{
			if (this.m_hAudioSettings != null)
			{
				return this.m_hAudioSettings.captionVolumeToAlpha.Evaluate(this.m_fVolume);
			}
			return this.m_fVolume;
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x000F4213 File Offset: 0x000F2413
		public void OnReset()
		{
			this.GotoState(FuzzyLogicUI.AudioCaption.State.None);
		}

		// Token: 0x04002A43 RID: 10819
		private UIElement_SGText m_hAudioCaptionElement;

		// Token: 0x04002A44 RID: 10820
		private FuzzyLogicUI.AudioCaption.State m_nState;

		// Token: 0x04002A45 RID: 10821
		private FuzzyLogicUI.AudioCaption.PlaybackFlags m_nPlaybackFlags;

		// Token: 0x04002A46 RID: 10822
		private int m_nHandle = -1;

		// Token: 0x04002A47 RID: 10823
		private float m_fStateTime;

		// Token: 0x04002A48 RID: 10824
		private float m_fDisplayTime;

		// Token: 0x04002A49 RID: 10825
		private float m_fFadeInDelay;

		// Token: 0x04002A4A RID: 10826
		private float m_fVolume;

		// Token: 0x04002A4B RID: 10827
		private SGAudioSettings m_hAudioSettings;

		// Token: 0x04002A4C RID: 10828
		private string m_sCaption;

		// Token: 0x04002A4D RID: 10829
		private float m_fCurrentAlphaScaler = 1f;

		// Token: 0x04002A4E RID: 10830
		private float m_fCurrentOffset;

		// Token: 0x0200052D RID: 1325
		public enum State
		{
			// Token: 0x04002FE9 RID: 12265
			None,
			// Token: 0x04002FEA RID: 12266
			FadeIn,
			// Token: 0x04002FEB RID: 12267
			Display,
			// Token: 0x04002FEC RID: 12268
			FadeOut
		}

		// Token: 0x0200052E RID: 1326
		private enum PlaybackFlags
		{
			// Token: 0x04002FEE RID: 12270
			None,
			// Token: 0x04002FEF RID: 12271
			Loop,
			// Token: 0x04002FF0 RID: 12272
			StartedAsLoop
		}
	}

	// Token: 0x02000425 RID: 1061
	private class PopupInfo
	{
		// Token: 0x06001F6A RID: 8042 RVA: 0x000F421C File Offset: 0x000F241C
		public void Clear()
		{
			this.m_nMessageType = PopupMessagesConfig.MessageType.None;
			this.m_bStarted = false;
			this.m_bStrike = false;
			this.m_bPassiveLoopBlock = true;
			this.m_fDelay = -1f;
		}

		// Token: 0x04002A4F RID: 10831
		public PopupMessagesConfig.MessageType m_nMessageType;

		// Token: 0x04002A50 RID: 10832
		public string m_sMessage;

		// Token: 0x04002A51 RID: 10833
		public bool m_bStarted;

		// Token: 0x04002A52 RID: 10834
		public bool m_bPassiveLoopBlock = true;

		// Token: 0x04002A53 RID: 10835
		public bool m_bStrike;

		// Token: 0x04002A54 RID: 10836
		public float m_fDelay = -1f;
	}

	// Token: 0x02000426 RID: 1062
	public class DocumentArrowUI
	{
		// Token: 0x06001F6C RID: 8044 RVA: 0x000F425F File Offset: 0x000F245F
		public DocumentArrowUI(UIElement hUIElement)
		{
			this.m_hUIElement = hUIElement;
			this.m_vDefaultOffset = hUIElement.GetOffset();
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x000F427A File Offset: 0x000F247A
		public void Reset()
		{
			this.m_hUIElement.SetOffset(this.m_vDefaultOffset);
			this.m_hUIElement.SetBaseAlpha(1f);
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x000F42A0 File Offset: 0x000F24A0
		public void Apply(AnimationCurve hAnimationX, AnimationCurve hAnimationY, AnimationCurve hAnimationAlpha, float fAnimationCurveEvaluate)
		{
			Vector2 vDefaultOffset = this.m_vDefaultOffset;
			vDefaultOffset.x += hAnimationX.Evaluate(fAnimationCurveEvaluate);
			vDefaultOffset.y += hAnimationY.Evaluate(fAnimationCurveEvaluate);
			this.m_hUIElement.SetOffset(vDefaultOffset);
			this.m_hUIElement.SetBaseAlpha(hAnimationAlpha.Evaluate(fAnimationCurveEvaluate));
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x000F42FC File Offset: 0x000F24FC
		public static void Reset(List<FuzzyLogicUI.DocumentArrowUI> hArrows)
		{
			int i = 0;
			int count = hArrows.Count;
			while (i < count)
			{
				hArrows[i].Reset();
				i++;
			}
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x000F4328 File Offset: 0x000F2528
		public static void Apply(List<FuzzyLogicUI.DocumentArrowUI> hArrows, AnimationCurve hAnimationX, AnimationCurve hAnimationY, AnimationCurve hAnimationAlpha, float fAnimationCurveEvaluate)
		{
			int i = 0;
			int count = hArrows.Count;
			while (i < count)
			{
				hArrows[i].Apply(hAnimationX, hAnimationY, hAnimationAlpha, fAnimationCurveEvaluate);
				i++;
			}
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x000F435C File Offset: 0x000F255C
		public static void SetVisible(List<FuzzyLogicUI.DocumentArrowUI> hArrows, bool bVisible)
		{
			int i = 0;
			int count = hArrows.Count;
			while (i < count)
			{
				hArrows[i].m_hUIElement.SetVisible(bVisible);
				i++;
			}
		}

		// Token: 0x04002A55 RID: 10837
		private UIElement m_hUIElement;

		// Token: 0x04002A56 RID: 10838
		private Vector2 m_vDefaultOffset;
	}

	// Token: 0x02000427 RID: 1063
	public class DocumentScrollBar
	{
		// Token: 0x06001F72 RID: 8050 RVA: 0x000F438E File Offset: 0x000F258E
		public DocumentScrollBar(UIElement hBar, UIElement hMarker)
		{
			this.m_hBar = hBar;
			this.m_hMarker = hMarker;
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x000F43A4 File Offset: 0x000F25A4
		public void SetVisible(bool bVisible)
		{
			this.m_hBar.SetVisible(bVisible);
			this.m_hMarker.SetVisible(bVisible);
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x000F43C0 File Offset: 0x000F25C0
		public static void SetVisible(List<FuzzyLogicUI.DocumentScrollBar> hScrollBars, bool bValue)
		{
			int i = 0;
			int count = hScrollBars.Count;
			while (i < count)
			{
				hScrollBars[i].SetVisible(bValue);
				i++;
			}
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x000F43F0 File Offset: 0x000F25F0
		public static void SetScrollMarkerOffsetY(List<FuzzyLogicUI.DocumentScrollBar> hScrollBars, float fOffsetY)
		{
			int i = 0;
			int count = hScrollBars.Count;
			while (i < count)
			{
				UIElement hMarker = hScrollBars[i].m_hMarker;
				Vector2 offset = hMarker.GetOffset();
				offset.y = fOffsetY;
				hMarker.SetOffset(offset);
				i++;
			}
		}

		// Token: 0x04002A57 RID: 10839
		private UIElement m_hBar;

		// Token: 0x04002A58 RID: 10840
		private UIElement m_hMarker;
	}

	// Token: 0x02000428 RID: 1064
	public class InfoUI
	{
		// Token: 0x06001F76 RID: 8054 RVA: 0x000F4434 File Offset: 0x000F2634
		public void Update(float fDeltaTime)
		{
			if (this.m_hInteract != null)
			{
				this.m_fTime += fDeltaTime;
				float highlightValue = this.m_hInteract.GetHighlightValue();
				this.m_hTextElement.SetAlphaScaler(highlightValue);
				this.UpdatePosition(false);
			}
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x000F447C File Offset: 0x000F267C
		private Vector3 GetPosition()
		{
			Transform transform = this.m_hInteract.transform;
			Vector3 vector = Vector3.zero;
			InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
			if (interactShared != null && interactShared.showInfoDisplayMode == InteractSharedSettings.InfoDisplayMode.AtLorelei)
			{
				vector = interactShared.showInfoAtLoreleiOffset;
				transform = FuzzyGameState.LoreleiState.l_hLoreleiInstance.transform;
			}
			return transform.TransformPoint(vector);
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x000F44CC File Offset: 0x000F26CC
		public void OnStart(Interact hInteract)
		{
			if (hInteract == null)
			{
				this.Clear();
				return;
			}
			this.m_fTime = 0f;
			this.m_hInteract = hInteract;
			hInteract.GetCurrentInfoString(ref this.m_sInfoString);
			this.m_hTextElement.SetAlphaScaler(0f);
			this.m_hTextElement.SetText(this.m_sInfoString);
			this.UpdatePosition(false);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000F4530 File Offset: 0x000F2730
		public void UpdatePosition(bool bForced = false)
		{
			float num = 0f;
			float num2 = 0f;
			InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
			if (interactShared != null)
			{
				float num3 = (bForced ? 1f : this.m_hInteract.GetHighlightValue());
				num = interactShared.showInfoUIAnimX.Evaluate(num3) * interactShared.showInfoUIAnimXAmount;
				num2 = interactShared.showInfoUIAnimY.Evaluate(num3) * interactShared.showInfoUIAnimYAmount;
				if (interactShared.showInfoDisplayMode == InteractSharedSettings.InfoDisplayMode.FixedPosition)
				{
					this.m_hTextElement.Clear3DPosition();
					this.m_hTextElement.vAlign = UIElement.VAlign.Center;
					if (this.m_hTextElement.textPreset != null)
					{
						SGAlignmentVertical textAligmentV = this.m_hTextElement.textPreset.textAligmentV;
						if (textAligmentV != SGAlignmentVertical.Top)
						{
							if (textAligmentV == SGAlignmentVertical.Bottom)
							{
								this.m_hTextElement.vAlign = UIElement.VAlign.Bottom;
							}
						}
						else
						{
							this.m_hTextElement.vAlign = UIElement.VAlign.Top;
						}
					}
					this.m_hTextElement.hAlign = UIElement.HAlign.Center;
					this.m_hTextElement.parentView = interactShared.showInfoUiParentView;
					this.m_hTextElement.SetOffsets(0f, interactShared.showInfoUiOffsetY, num, num2);
					return;
				}
			}
			this.m_hTextElement.parentView = this.m_nDefaultView;
			this.m_hTextElement.SetPositionFrom3D(this.GetPosition(), this.m_hCamera, num, num2);
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000F4668 File Offset: 0x000F2868
		public void Clear()
		{
			this.m_fTime = -1f;
			this.m_hInteract = null;
			this.m_sInfoString = string.Empty;
			this.m_hTextElement.SetAlphaScaler(0f);
			this.m_hTextElement.SetText(string.Empty);
		}

		// Token: 0x04002A59 RID: 10841
		public UIElement.View m_nDefaultView = UIElement.View.GameView;

		// Token: 0x04002A5A RID: 10842
		public UIElement_SGText m_hTextElement;

		// Token: 0x04002A5B RID: 10843
		public Interact m_hInteract;

		// Token: 0x04002A5C RID: 10844
		public Camera m_hCamera;

		// Token: 0x04002A5D RID: 10845
		public float m_fTime = -1f;

		// Token: 0x04002A5E RID: 10846
		public string m_sInfoString = string.Empty;
	}

	// Token: 0x02000429 RID: 1065
	private class PopupUI
	{
		// Token: 0x06001F7C RID: 8060 RVA: 0x000F46CC File Offset: 0x000F28CC
		public PopupUI(UIElement_PopupMessage hPopupMessageUI, Scene scene)
		{
			this.m_hPopupElement = hPopupMessageUI;
			UIElement_PopupBackground uielement_PopupBackground = new GameObject(hPopupMessageUI.name + "_Background").AddComponent<UIElement_PopupBackground>();
			uielement_PopupBackground.parentView = hPopupMessageUI.parentView;
			uielement_PopupBackground.renderQueue = hPopupMessageUI.renderQueue;
			uielement_PopupBackground.depth = hPopupMessageUI.depth + 1;
			uielement_PopupBackground.gameObject.SetActive(false);
			SceneManager.MoveGameObjectToScene(uielement_PopupBackground.gameObject, scene);
			this.m_hPopupElement.Init(uielement_PopupBackground);
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000F4760 File Offset: 0x000F2960
		private FuzzyLogicUI.PopupInfo GetActivePopupInQueue()
		{
			FuzzyLogicUI.PopupInfo popupInfo = null;
			int i = 0;
			int count = this.m_hPopupQueue.Count;
			while (i < count)
			{
				FuzzyLogicUI.PopupInfo popupInfo2 = this.m_hPopupQueue[i];
				if (popupInfo2.m_nMessageType != PopupMessagesConfig.MessageType.None && popupInfo2.m_bStarted)
				{
					popupInfo = popupInfo2;
					break;
				}
				i++;
			}
			return popupInfo;
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x000F47AC File Offset: 0x000F29AC
		private FuzzyLogicUI.PopupInfo GetFirstAvailablePopupInQueue()
		{
			FuzzyLogicUI.PopupInfo popupInfo = null;
			int i = 0;
			int count = this.m_hPopupQueue.Count;
			while (i < count)
			{
				FuzzyLogicUI.PopupInfo popupInfo2 = this.m_hPopupQueue[i];
				if (popupInfo2.m_nMessageType != PopupMessagesConfig.MessageType.None && !popupInfo2.m_bStarted)
				{
					popupInfo = popupInfo2;
					break;
				}
				i++;
			}
			return popupInfo;
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x000F47F8 File Offset: 0x000F29F8
		public void Update(float fDeltaTime, bool bIsPassiveLoop)
		{
			FuzzyLogicUI.PopupInfo popupInfo = this.GetActivePopupInQueue();
			if (popupInfo == null)
			{
				int i = 0;
				int count = this.m_hPopupQueue.Count;
				while (i < count)
				{
					FuzzyLogicUI.PopupInfo popupInfo2 = this.m_hPopupQueue[i];
					if (popupInfo2.m_nMessageType == PopupMessagesConfig.MessageType.Memory)
					{
						popupInfo = popupInfo2;
						break;
					}
					i++;
				}
				if (popupInfo == null)
				{
					popupInfo = this.GetFirstAvailablePopupInQueue();
				}
			}
			if (popupInfo != null && popupInfo.m_nMessageType != PopupMessagesConfig.MessageType.None)
			{
				if (!popupInfo.m_bStarted && (!bIsPassiveLoop || !popupInfo.m_bPassiveLoopBlock))
				{
					popupInfo.m_fDelay -= fDeltaTime;
					if (popupInfo.m_fDelay < 0f)
					{
						this.m_hPopupElement.SetMessage(popupInfo.m_nMessageType, popupInfo.m_sMessage, popupInfo.m_bStrike);
						popupInfo.m_bStarted = true;
						PopupMessagesConfig.MessageTypeConfig config = this.m_hPopupElement.config.GetConfig(popupInfo.m_nMessageType);
						if (!popupInfo.m_bStrike)
						{
							config.onShowSound.PlayOnce(SGGameAudio.CHANNEL.ID.PopupUI, null, 0f, 1f, null, 0f, 0f);
						}
						else
						{
							config.onStrikeSound.PlayOnce(SGGameAudio.CHANNEL.ID.PopupUI, null, config.strikeStartDelay, 1f, null, 0f, 0f);
						}
					}
				}
				if (popupInfo.m_bStarted && !this.m_hPopupElement.OnUpdate(fDeltaTime))
				{
					popupInfo.Clear();
					this.m_hPopupElement.OnDisplayEnd();
					this.m_hPopupQueue.Remove(popupInfo);
					this.m_hPopupQueue.Add(popupInfo);
				}
			}
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000F4974 File Offset: 0x000F2B74
		private int AddNewPopupInQueue()
		{
			int num = -1;
			int i = 0;
			int count = this.m_hPopupQueue.Count;
			while (i < count)
			{
				if (this.m_hPopupQueue[i].m_nMessageType == PopupMessagesConfig.MessageType.None)
				{
					num = i;
					break;
				}
				i++;
			}
			if (num == -1)
			{
				num = this.m_hPopupQueue.Count;
				this.m_hPopupQueue.Add(new FuzzyLogicUI.PopupInfo());
			}
			return num;
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000F49D4 File Offset: 0x000F2BD4
		public void ClearPopups()
		{
			if (this.m_hPopupElement != null)
			{
				this.m_hPopupElement.Clear();
			}
			int i = 0;
			int count = this.m_hPopupQueue.Count;
			while (i < count)
			{
				this.m_hPopupQueue[i].m_nMessageType = PopupMessagesConfig.MessageType.None;
				i++;
			}
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000F4A24 File Offset: 0x000F2C24
		public void QueueNotebookPopup(string sMessage, float fCustomDelay = -1f, bool bPassiveLoopBlock = true, bool bStrikePopup = false)
		{
			bool flag = false;
			for (int i = this.m_hPopupQueue.Count - 1; i >= 0; i--)
			{
				FuzzyLogicUI.PopupInfo popupInfo = this.m_hPopupQueue[i];
				if (!popupInfo.m_bStarted && popupInfo.m_nMessageType == PopupMessagesConfig.MessageType.Notebook && popupInfo.m_sMessage == sMessage)
				{
					flag = true;
					popupInfo.m_nMessageType = PopupMessagesConfig.MessageType.None;
					this.m_hPopupQueue.RemoveAt(i);
					this.m_hPopupQueue.Add(popupInfo);
				}
			}
			if (flag)
			{
				return;
			}
			float num = -1f;
			PopupMessagesConfig.MessageType messageType = PopupMessagesConfig.MessageType.Notebook;
			if (this.m_hPopupElement == null)
			{
				messageType = PopupMessagesConfig.MessageType.None;
			}
			else
			{
				num = this.m_hPopupElement.config.GetConfig(messageType).showDelay;
			}
			if (fCustomDelay >= 0f)
			{
				num = fCustomDelay;
			}
			int num2 = this.AddNewPopupInQueue();
			FuzzyLogicUI.PopupInfo popupInfo2 = this.m_hPopupQueue[num2];
			if (num2 > 0 && this.m_hPopupQueue[num2 - 1].m_nMessageType == messageType)
			{
				num = -1f;
			}
			popupInfo2.m_nMessageType = messageType;
			popupInfo2.m_sMessage = sMessage;
			popupInfo2.m_bStarted = false;
			popupInfo2.m_bStrike = bStrikePopup;
			popupInfo2.m_bPassiveLoopBlock = bPassiveLoopBlock;
			popupInfo2.m_fDelay = num;
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000F4B40 File Offset: 0x000F2D40
		public void QueueMemoryPopup(string sMessage, float fCustomDelay = -1f)
		{
			if (this.m_hPopupElement != null && this.m_hPopupElement.config.memoriesCancelOldPopups)
			{
				bool flag = false;
				for (int i = this.m_hPopupQueue.Count - 1; i >= 0; i--)
				{
					if (this.m_hPopupQueue[i].m_nMessageType == PopupMessagesConfig.MessageType.Memory)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					this.ClearPopups();
				}
			}
			bool flag2 = false;
			for (int j = this.m_hPopupQueue.Count - 1; j >= 0; j--)
			{
				FuzzyLogicUI.PopupInfo popupInfo = this.m_hPopupQueue[j];
				if (!popupInfo.m_bStarted && popupInfo.m_nMessageType == PopupMessagesConfig.MessageType.Memory && popupInfo.m_sMessage == sMessage)
				{
					flag2 = true;
					popupInfo.m_nMessageType = PopupMessagesConfig.MessageType.None;
					this.m_hPopupQueue.RemoveAt(j);
					this.m_hPopupQueue.Add(popupInfo);
				}
			}
			if (flag2)
			{
				return;
			}
			float num = -1f;
			PopupMessagesConfig.MessageType messageType = PopupMessagesConfig.MessageType.Memory;
			if (this.m_hPopupElement == null)
			{
				messageType = PopupMessagesConfig.MessageType.None;
			}
			else
			{
				num = this.m_hPopupElement.config.GetConfig(messageType).showDelay;
			}
			if (fCustomDelay >= 0f)
			{
				num = fCustomDelay;
			}
			int num2 = this.AddNewPopupInQueue();
			FuzzyLogicUI.PopupInfo popupInfo2 = this.m_hPopupQueue[num2];
			if (num2 > 0 && this.m_hPopupQueue[num2 - 1].m_nMessageType == messageType)
			{
				num = -1f;
			}
			popupInfo2.m_nMessageType = messageType;
			popupInfo2.m_sMessage = sMessage;
			popupInfo2.m_bStarted = false;
			popupInfo2.m_bStrike = false;
			popupInfo2.m_bPassiveLoopBlock = false;
			popupInfo2.m_fDelay = num;
		}

		// Token: 0x04002A5F RID: 10847
		private UIElement_PopupMessage m_hPopupElement;

		// Token: 0x04002A60 RID: 10848
		private List<FuzzyLogicUI.PopupInfo> m_hPopupQueue = new List<FuzzyLogicUI.PopupInfo>(SGHelpers.AllocateArrayWithInstances<FuzzyLogicUI.PopupInfo>(16));
	}
}
