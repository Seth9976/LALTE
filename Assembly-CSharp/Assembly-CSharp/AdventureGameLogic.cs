using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000C2 RID: 194
public class AdventureGameLogic : MonoBehaviour
{
	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600090C RID: 2316 RVA: 0x0003E9E9 File Offset: 0x0003CBE9
	public static bool IsInitiated
	{
		get
		{
			return AdventureGameLogic.l_hInstance != null;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x0600090D RID: 2317 RVA: 0x0003E9F6 File Offset: 0x0003CBF6
	public static AdventureGameLogic Instance
	{
		get
		{
			return AdventureGameLogic.l_hInstance;
		}
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0003E9FD File Offset: 0x0003CBFD
	public static bool GetInstance(out AdventureGameLogic hInstance)
	{
		hInstance = AdventureGameLogic.l_hInstance;
		return hInstance != null;
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0003EA0E File Offset: 0x0003CC0E
	public List<Interact.EVENT> GetPendingEventsList()
	{
		return this.m_hPendingEvents;
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0003EA18 File Offset: 0x0003CC18
	private AdventureGameLogic.AdventureGameSceneRunner GetRunnerForScene(AdventureGameScene hScene)
	{
		int num = this.m_hActiveScenes.Count;
		int i = 0;
		int num2 = num;
		while (i < num2)
		{
			AdventureGameLogic.AdventureGameSceneRunner adventureGameSceneRunner = this.m_hActiveScenes[i];
			if (adventureGameSceneRunner.GetScene() == hScene)
			{
				return adventureGameSceneRunner;
			}
			i++;
		}
		if (num == 0)
		{
			this.m_hRunnersCache.Add(new AdventureGameLogic.AdventureGameSceneRunner());
			this.m_hRunnersCache.Add(new AdventureGameLogic.AdventureGameSceneRunner());
			this.m_hRunnersCache.Add(new AdventureGameLogic.AdventureGameSceneRunner());
			this.m_hRunnersCache.Add(new AdventureGameLogic.AdventureGameSceneRunner());
			num = this.m_hRunnersCache.Count;
		}
		AdventureGameLogic.AdventureGameSceneRunner adventureGameSceneRunner2 = this.m_hRunnersCache.PopAtIndex(num - 1);
		adventureGameSceneRunner2.Init(hScene);
		return adventureGameSceneRunner2;
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0003EAC0 File Offset: 0x0003CCC0
	public bool IsConditionSet(AdventureGameCondition hCondition)
	{
		bool flag;
		return !(hCondition == null) && (this.m_hConditionState.TryGetValue(hCondition, out flag) && flag) && (!(hCondition.parentCondition != null) || this.IsConditionSet(hCondition.parentCondition));
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0003EB08 File Offset: 0x0003CD08
	public bool AreConditionsSet(List<AdventureGameCondition> hConditions)
	{
		int i = 0;
		int count = hConditions.Count;
		while (i < count)
		{
			if (!this.IsConditionSet(hConditions[i]))
			{
				return false;
			}
			i++;
		}
		return true;
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0003EB3C File Offset: 0x0003CD3C
	public bool IsAnyConditionSet(List<AdventureGameCondition> hConditions)
	{
		int i = 0;
		int count = hConditions.Count;
		while (i < count)
		{
			if (this.IsConditionSet(hConditions[i]))
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0003EB70 File Offset: 0x0003CD70
	public void SetCondition(AdventureGameCondition hCondition, bool bValue)
	{
		this.m_hConditionState[hCondition] = bValue;
		if (hCondition.includeInSave)
		{
			int i = 0;
			int count = this.m_hSavedConditions.Count;
			while (i < count)
			{
				AdventureGameLogic.SavedConditionWrapper savedConditionWrapper = this.m_hSavedConditions[i];
				if (savedConditionWrapper.m_hCondition == hCondition)
				{
					savedConditionWrapper.m_bState = bValue;
				}
				i++;
			}
		}
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0003EBCC File Offset: 0x0003CDCC
	public void SetHotSpotState(AdventureGameHotSpot hHotSpot, bool bEnabledDisabled)
	{
		this.m_hHotSpotState[hHotSpot] = bEnabledDisabled;
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0003EBDC File Offset: 0x0003CDDC
	public bool IsHotSpotActive(AdventureGameHotSpot hHotSpot)
	{
		bool flag;
		return this.m_hHotSpotState.TryGetValue(hHotSpot, out flag) && flag;
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0003EBFC File Offset: 0x0003CDFC
	public float GetPrintDelay()
	{
		float num = 0f;
		switch (this.m_nState)
		{
		case AdventureGameLogic.State.ScenarioIntro:
			num += this.config.scenarioIntroTextDelay;
			break;
		case AdventureGameLogic.State.SceneIntro:
			num += this.m_hActiveSceneRunner.GetScene().introTextDelay;
			break;
		case AdventureGameLogic.State.ShowHotSpotInspectText:
			if (this.m_hInspectHotSpot != null && this.m_hInspectHotSpotState != null)
			{
				num += this.m_hInspectHotSpotState.inspectTextDelay;
			}
			break;
		}
		return num;
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0003EC78 File Offset: 0x0003CE78
	public AdventureGameLogic.State GetState()
	{
		return this.m_nState;
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0003EC80 File Offset: 0x0003CE80
	public int GetLastPrintedIndex()
	{
		return this.m_nLastPrintedIndex;
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0003EC88 File Offset: 0x0003CE88
	public void SetLastPrintedIndex(int nIndex)
	{
		this.m_nLastPrintedIndex = nIndex;
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0003EC91 File Offset: 0x0003CE91
	public AdventureGameScenario GetActiveScenario()
	{
		return this.m_hActiveScenario;
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0003EC99 File Offset: 0x0003CE99
	public float GetOverallAudioScaler()
	{
		return this.m_fOverallAudioScaler;
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x0003ECA1 File Offset: 0x0003CEA1
	public bool GetInspectHotSpotState(out AdventureGameHotSpot.State hStateOut)
	{
		hStateOut = this.m_hInspectHotSpotState;
		return hStateOut != null;
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0003ECB0 File Offset: 0x0003CEB0
	public bool GetInspectHotSpotState(out AdventureGameHotSpot hHotSpotOut, out AdventureGameHotSpot.State hStateOut)
	{
		hHotSpotOut = this.m_hInspectHotSpot;
		hStateOut = this.m_hInspectHotSpotState;
		return hHotSpotOut != null && hStateOut != null;
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x0003ECD3 File Offset: 0x0003CED3
	public float GetCursorHighlightLerp()
	{
		return Mathf.Clamp01(this.m_fCursorHighlightTime / Mathf.Max(1E-05f, this.config.cursorHighlightTime));
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
	public void Init()
	{
		AdventureGameLogic.l_hInstance = this;
		this.m_hMenuNavigator.SetNumOptions(0, 2);
		this.m_hEffectHandler = SGGameEffectHandler.CreateGameEffectHandler("effecthandler_adventure");
		int i = 0;
		int count = this.scenariosList.Count;
		while (i < count)
		{
			AdventureGameScenario adventureGameScenario = this.scenariosList[i];
			adventureGameScenario.InitRuntimeTags();
			if (adventureGameScenario != null)
			{
				this.scenariosList[i].GetComponentsInChildren<AdventureGameCondition>(true, AdventureGameLogic.l_hTempConditions);
				int j = 0;
				int count2 = AdventureGameLogic.l_hTempConditions.Count;
				while (j < count2)
				{
					AdventureGameCondition adventureGameCondition = AdventureGameLogic.l_hTempConditions[j];
					if (adventureGameCondition.includeInSave)
					{
						AdventureGameLogic.SavedConditionWrapper savedConditionWrapper = new AdventureGameLogic.SavedConditionWrapper(adventureGameCondition);
						this.m_hSavedConditions.Add(savedConditionWrapper);
					}
					j++;
				}
				AdventureGameLogic.l_hTempConditions.Clear();
			}
			i++;
		}
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x0003EDC4 File Offset: 0x0003CFC4
	private bool GetSavedAdventureGameCondition(AdventureGameCondition hCondition, out bool bIsSet)
	{
		bIsSet = false;
		if (!hCondition.includeInSave)
		{
			return false;
		}
		int i = 0;
		int count = this.m_hSavedConditions.Count;
		while (i < count)
		{
			AdventureGameLogic.SavedConditionWrapper savedConditionWrapper = this.m_hSavedConditions[i];
			if (savedConditionWrapper.m_hCondition == hCondition)
			{
				bIsSet = savedConditionWrapper.m_bState;
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x0003EE1C File Offset: 0x0003D01C
	private void OnDestroy()
	{
		AdventureGameLogic.l_hInstance = null;
		if (this.m_hEffectHandler != null)
		{
			global::UnityEngine.Object.Destroy(this.m_hEffectHandler.gameObject);
		}
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0003EE42 File Offset: 0x0003D042
	private void Awake()
	{
		this.m_hAdventureGameElement = this.uiElementObject.GetComponent<UIElement_AdventureGame>();
		if (this.m_hAdventureGameElement != null)
		{
			this.m_hAdventureGameElement.SetAdventureGameLogicInstance(this);
		}
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x0003EE6F File Offset: 0x0003D06F
	public bool IsInSubScene()
	{
		return this.m_hSceneStack.Count > 1;
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0003EE80 File Offset: 0x0003D080
	public void OnShow(AdventureGameScenario hScenario)
	{
		this.m_nShownCount++;
		this.m_fTime = 0f;
		this.m_vCursorPos.x = (float)(this.config.nativeWidth / 2);
		this.m_vCursorPos.y = 90f;
		this.m_vCursorPos = this.config.cursorDefaultPosition;
		this.m_hAdventureGameElement.SetCursorPos(this.m_vCursorPos);
		this.m_bHasMovedCursor = false;
		this.uiElementObject.SetActive(true);
		this.m_hActiveScenario = hScenario;
		this.m_hActiveScenario.GetComponentsInChildren<AdventureGameScene>(true, AdventureGameLogic.l_hTempScenes);
		int i = 0;
		int count = AdventureGameLogic.l_hTempScenes.Count;
		while (i < count)
		{
			this.GetRunnerForScene(AdventureGameLogic.l_hTempScenes[i]);
			i++;
		}
		AdventureGameLogic.l_hTempScenes.Clear();
		this.m_hScenarioHotSpots.Clear();
		this.m_hActiveScenario.GetComponentsInChildren<AdventureGameHotSpot>(true, this.m_hScenarioHotSpots);
		this.m_hHotSpotState.Clear();
		int j = 0;
		int count2 = this.m_hScenarioHotSpots.Count;
		while (j < count2)
		{
			AdventureGameHotSpot adventureGameHotSpot = this.m_hScenarioHotSpots[j];
			this.m_hHotSpotState[adventureGameHotSpot] = adventureGameHotSpot.gameObject.activeSelf;
			j++;
		}
		this.m_hActiveScenario.GetComponentsInChildren<AdventureGameCondition>(true, this.m_hConditions);
		this.m_hConditionState.Clear();
		int k = 0;
		int count3 = this.m_hConditions.Count;
		while (k < count3)
		{
			AdventureGameCondition adventureGameCondition = this.m_hConditions[k];
			this.m_hConditionState[adventureGameCondition] = adventureGameCondition.gameObject.activeSelf;
			bool flag;
			if (adventureGameCondition.includeInSave && this.GetSavedAdventureGameCondition(adventureGameCondition, out flag))
			{
				this.m_hConditionState[adventureGameCondition] = flag;
			}
			k++;
		}
		if (this.m_hActiveScenario.TryGetComponent<AdventureGameCustomLogic>(out this.m_hCustomLogic))
		{
			this.m_hCustomLogic.SetAdventureGameLogic(this);
			this.m_hCustomLogic.OnScenarioShow();
		}
		this.GotoSubScene(this.m_hActiveScenario.startScene, false);
		this.m_hInspectHotSpot = null;
		this.m_hInspectHotSpotState = null;
		this.m_fBackgroundAudioVolumeScaler = this.m_hActiveSceneRunner.GetScene().backgroundLoopVolume;
		this.m_fBackgroundOverrideAudioVolumeScaler = this.m_hActiveSceneRunner.GetScene().backgroundLoopOverrideVolume;
		this.m_bHasShownScenarioIntro = hScenario.scenarioIntroTexts.Count == 0;
		this.m_fOverallAudioScaler = 1f;
		if (!this.m_bHasShownScenarioIntro)
		{
			this.m_nState = AdventureGameLogic.State.ScenarioIntro;
			this.m_nMultipleDescriptionTextIndex = 0;
			SGScriptAudio.PlayOnce(hScenario.introTextJingle, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		else
		{
			if (this.m_hActiveScenario.backgroundLoop != null)
			{
				this.m_fMainBackgroundAudioVolume = 1f;
				this.m_hMainBackgroundAudio.audioPreset = this.m_hActiveScenario.backgroundLoop;
				this.m_hMainBackgroundAudio.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
				this.m_hMainBackgroundAudio.PlayDedicated(0f, 0f);
				this.m_hMainBackgroundAudio.SetVolume(this.m_fMainBackgroundAudioVolume * this.m_fOverallAudioScaler * this.m_fBackgroundAudioVolumeScaler * this.GetCustomLogicBackgroundLoopVolumeScaler());
			}
			SGScriptAudio.PlayOnce(this.m_hActiveScenario.startScene.onShowJingle, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		this.m_hPendingEvents.Clear();
		this.OnUpdate(0f, true);
		this.ResetPrintTime();
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x0003F1F0 File Offset: 0x0003D3F0
	public void GotoInspectHotSpot(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState)
	{
		this.m_nState = AdventureGameLogic.State.ShowHotSpotInspectText;
		this.m_hInspectHotSpot = hHotSpot;
		this.m_hInspectHotSpotState = hHotSpotState;
		this.m_nMultipleDescriptionTextIndex = -1;
		this.ResetPrintTime();
		if (this.m_hInspectHotSpot != null)
		{
			SGScriptAudio.PlayOnce(hHotSpotState.OverrideInspectTextAudio() ? hHotSpotState.inspectTextAudio : hHotSpot.defaultState.inspectTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			SGGameEffect3D sggameEffect3D = (hHotSpotState.OverrideInspectEffect() ? hHotSpotState.inspectEffect : hHotSpot.defaultState.inspectEffect);
			if (sggameEffect3D != null)
			{
				this.m_hEffectHandler.StartEffect(sggameEffect3D, SGGameEffectHandler.EffectLayerMask.Default, this.m_hAdventureGameElement.GetHotSpotLocalTransform(hHotSpot));
			}
			if (this.m_hCustomLogic != null)
			{
				this.m_hCustomLogic.OnInspectTextShow(this.m_nMultipleDescriptionTextIndex, hHotSpot, hHotSpotState);
			}
			bool flag = false;
			this.RunEventList(hHotSpot, hHotSpotState, hHotSpotState.inspectTextEvents, ref flag);
		}
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x0003F2E1 File Offset: 0x0003D4E1
	private void ResetPrintTime()
	{
		this.m_fPrintTime = 0f;
		this.m_fBlinkTime = 0f;
		this.m_nLastPrintedIndex = 0;
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x0003F300 File Offset: 0x0003D500
	private void SetActiveSceneRunner(AdventureGameLogic.AdventureGameSceneRunner hActiveSceneRunner)
	{
		this.m_hActiveSceneRunner = hActiveSceneRunner;
		AdventureGameScene scene = this.m_hActiveSceneRunner.GetScene();
		this.m_hAdventureGameElement.SetActiveScene(scene);
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.SetActiveScene(scene);
		}
		if (this.m_hActiveSceneRunner != null)
		{
			if (!this.m_hActiveSceneRunner.HasShownIntroText())
			{
				this.m_nState = AdventureGameLogic.State.SceneIntro;
			}
			else
			{
				this.m_nState = AdventureGameLogic.State.OverviewInspect;
			}
			if (scene.sceneType == AdventureGameScene.SceneType.LogicControlTextOptions)
			{
				this.m_nState = AdventureGameLogic.State.LogicControlOptionSelect;
				if (this.m_hCustomLogic != null)
				{
					this.m_hMenuNavigator.SetNumOptions(0, this.m_hCustomLogic.GetOptionCount(scene));
					this.m_hMenuNavigator.SetSelectedIndex(0);
				}
			}
		}
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnActiveSceneSet(scene);
		}
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x0003F3C8 File Offset: 0x0003D5C8
	public void GotoSubScene(AdventureGameScene hNextScene, bool bPlayShowJingle = true)
	{
		if (hNextScene == null)
		{
			return;
		}
		this.m_fCursorHighlightTime = 0f;
		this.m_bLastHighlightState = false;
		this.m_nMultipleDescriptionTextIndex = -1;
		AdventureGameLogic.AdventureGameSceneRunner runnerForScene = this.GetRunnerForScene(hNextScene);
		this.m_hSceneStack.Add(runnerForScene);
		this.SetActiveSceneRunner(runnerForScene);
		this.m_hEffectHandler.OnReset();
		if (bPlayShowJingle)
		{
			SGScriptAudio.PlayOnce(hNextScene.onShowJingle, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x0600092A RID: 2346 RVA: 0x0003F44C File Offset: 0x0003D64C
	public void SetCurrentScene(AdventureGameScene hNextScene, bool bPlayShowJingle = true)
	{
		if (hNextScene == null)
		{
			return;
		}
		this.m_fCursorHighlightTime = 0f;
		this.m_bLastHighlightState = false;
		this.m_nMultipleDescriptionTextIndex = -1;
		int count = this.m_hSceneStack.Count;
		if (count > 0)
		{
			this.m_hSceneStack.RemoveAt(count - 1);
		}
		AdventureGameLogic.AdventureGameSceneRunner runnerForScene = this.GetRunnerForScene(hNextScene);
		this.m_hSceneStack.Add(runnerForScene);
		this.SetActiveSceneRunner(runnerForScene);
		this.m_hEffectHandler.OnReset();
		if (bPlayShowJingle)
		{
			SGScriptAudio.PlayOnce(hNextScene.onShowJingle, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x0600092B RID: 2347 RVA: 0x0003F4F0 File Offset: 0x0003D6F0
	public void PopScene()
	{
		this.m_fCursorHighlightTime = 0f;
		this.m_bLastHighlightState = false;
		this.m_nMultipleDescriptionTextIndex = -1;
		int num = this.m_hSceneStack.Count;
		if (num > 0)
		{
			this.m_hSceneStack.RemoveAt(num - 1);
			num--;
			if (num > 0)
			{
				this.SetActiveSceneRunner(this.m_hSceneStack[num - 1]);
			}
		}
		this.m_hEffectHandler.OnReset();
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0003F55B File Offset: 0x0003D75B
	public void OnHide()
	{
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnScenarioHide();
			this.m_hCustomLogic = null;
		}
		this.OnReset(false);
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x0003F584 File Offset: 0x0003D784
	public void SetBackgroundLoopOverride(AdventureGameScenario.BackgroundLoopOverride hOverride)
	{
		if (this.m_hBackgroundLoopOverride == hOverride)
		{
			return;
		}
		if (this.m_hBackgroundLoopOverride != null && hOverride != null && hOverride.audioPreset == this.m_hBackgroundLoopOverride.audioPreset)
		{
			return;
		}
		int num = 0;
		this.m_hBackgroundLoopOverride = hOverride;
		AudioPreset audioPreset = ((this.m_hBackgroundLoopOverride != null) ? this.m_hBackgroundLoopOverride.audioPreset : null);
		float num2 = 0.5f;
		if (hOverride != null)
		{
			num2 = hOverride.fadeTime;
		}
		else if (this.m_hBackgroundLoopOverride != null)
		{
			num2 = this.m_hBackgroundLoopOverride.fadeTime;
		}
		if (num != 0)
		{
			num2 = 0f;
		}
		this.m_hMainBackgroundAudioOverride.Stop(true, num2, false);
		this.m_hMainBackgroundAudioOverride.audioPreset = audioPreset;
		if (this.m_hBackgroundLoopOverride != null)
		{
			this.m_hMainBackgroundAudioOverride.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
			this.m_hMainBackgroundAudioOverride.PlayDedicated(num2, this.m_fTime);
		}
		if (num != 0)
		{
			if (this.m_hMainBackgroundAudioOverride.audioPreset != null)
			{
				this.m_fMainBackgroundAudioVolume = 0f;
			}
			else
			{
				this.m_fMainBackgroundAudioVolume = 1f;
			}
			this.m_fMainBackgroundAudioVolume = 1f;
			this.m_hMainBackgroundAudio.SetVolume(this.m_fMainBackgroundAudioVolume * this.m_fOverallAudioScaler * this.m_fBackgroundAudioVolumeScaler * this.GetCustomLogicBackgroundLoopVolumeScaler());
		}
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0003F6AD File Offset: 0x0003D8AD
	private float GetCustomLogicBackgroundLoopVolumeScaler()
	{
		if (this.m_hCustomLogic != null)
		{
			return this.m_hCustomLogic.GetBackgroundLoopVolumeScaler();
		}
		return 1f;
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0003F6D0 File Offset: 0x0003D8D0
	public void OnReset(bool bResetSaveData)
	{
		this.m_hSceneStack.Clear();
		int i = 0;
		int count = this.m_hActiveScenes.Count;
		while (i < count)
		{
			this.m_hActiveScenes[i].Clear();
			this.m_hRunnersCache.Add(this.m_hActiveScenes[i]);
			i++;
		}
		if (bResetSaveData)
		{
			int j = 0;
			int count2 = this.m_hSavedConditions.Count;
			while (j < count2)
			{
				this.m_hSavedConditions[j].Reset();
				j++;
			}
		}
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnReset();
			this.m_hCustomLogic = null;
		}
		this.uiElementObject.SetActive(false);
		this.m_hMainBackgroundAudio.Stop(true, 0.5f, false);
		this.m_hMainBackgroundAudio.Clear();
		this.m_hMainBackgroundAudioOverride.Stop(true, 0.5f, false);
		this.m_hMainBackgroundAudioOverride.Clear();
		this.m_hActiveScenes.Clear();
		this.m_hConditions.Clear();
		this.m_hConditionState.Clear();
		this.m_hHotSpotState.Clear();
		this.m_hScenarioHotSpots.Clear();
		this.m_hInspectHotSpot = null;
		this.m_hInspectHotSpotState = null;
		this.m_nMultipleDescriptionTextIndex = -1;
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0003F806 File Offset: 0x0003DA06
	public AdventureGameHotSpot GetScenarioHotSpot(int nIndex)
	{
		return this.m_hScenarioHotSpots[nIndex];
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x0003F814 File Offset: 0x0003DA14
	public int GetScenarioHotSpotCount()
	{
		return this.m_hScenarioHotSpots.Count;
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0003F821 File Offset: 0x0003DA21
	public AdventureGameHotSpot GetActiveSceneHotSpot(int nIndex)
	{
		return this.m_hActiveSceneRunner.GetHotSpot(nIndex);
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x0003F82F File Offset: 0x0003DA2F
	public int GetActiveSceneHotSpotCount()
	{
		return this.m_hActiveSceneRunner.GetHotSpotCount();
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0003F83C File Offset: 0x0003DA3C
	public bool ShowSceneGraphics()
	{
		return this.m_nState != AdventureGameLogic.State.ScenarioIntro && this.m_nState != AdventureGameLogic.State.ConfirmExit && this.m_nState != AdventureGameLogic.State.LogicControlOptionSelect;
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x0003F85C File Offset: 0x0003DA5C
	public Texture2D GetSceneImage(int nAnimationFrame)
	{
		if (this.m_hCustomLogic != null)
		{
			Texture2D sceneImageOverride = this.m_hCustomLogic.GetSceneImageOverride(nAnimationFrame);
			if (sceneImageOverride != null)
			{
				return sceneImageOverride;
			}
		}
		return this.m_hActiveSceneRunner.GetScene().GetImage(nAnimationFrame);
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x0003F8A0 File Offset: 0x0003DAA0
	public float GetCursorAlpha()
	{
		if (this.m_hActiveScenario.isMemory)
		{
			return 0f;
		}
		switch (this.m_nState)
		{
		case AdventureGameLogic.State.SceneIntro:
		case AdventureGameLogic.State.ShowHotSpotInspectText:
			return this.config.cursorInactiveAlpha;
		case AdventureGameLogic.State.OverviewInspect:
			if (this.IsConditionSet(this.m_hActiveScenario.disableCursor))
			{
				return this.config.cursorInactiveAlpha;
			}
			if (this.m_hActiveSceneRunner.GetScene().sceneType == AdventureGameScene.SceneType.ImageWithIntroTexts)
			{
				return this.config.cursorInactiveAlpha;
			}
			return 1f;
		default:
			return 0f;
		}
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0003F934 File Offset: 0x0003DB34
	public bool EnableCursor()
	{
		return !this.IsConditionSet(this.m_hActiveScenario.disableCursor) && this.m_nState != AdventureGameLogic.State.ConfirmExit && this.m_nState != AdventureGameLogic.State.LogicControlOptionSelect && this.m_nState == AdventureGameLogic.State.OverviewInspect && this.m_hActiveSceneRunner.GetScene().sceneType == AdventureGameScene.SceneType.ImageAndHotSpots;
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0003F988 File Offset: 0x0003DB88
	public float GetPrintTime()
	{
		return this.m_fPrintTime;
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0003F990 File Offset: 0x0003DB90
	public UIElement_AdventureGame GetUIElement()
	{
		return this.m_hAdventureGameElement;
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x0003F998 File Offset: 0x0003DB98
	public SGGameEffectHandler GetGameEffectHandler()
	{
		return this.m_hEffectHandler;
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x0003F9A0 File Offset: 0x0003DBA0
	public int GetSelectedOptionIndex()
	{
		return this.m_hMenuNavigator.GetSelectedIndex();
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x0003F9B0 File Offset: 0x0003DBB0
	public int GetOptionCount()
	{
		if (this.m_nState == AdventureGameLogic.State.ConfirmExit)
		{
			return 2;
		}
		if (this.m_nState == AdventureGameLogic.State.LogicControlOptionSelect)
		{
			AdventureGameScene scene = this.m_hActiveSceneRunner.GetScene();
			if (this.m_hCustomLogic != null)
			{
				return this.m_hCustomLogic.GetOptionCount(scene);
			}
		}
		return 0;
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x0003F9FC File Offset: 0x0003DBFC
	public string GetOptionText(int nIndex)
	{
		if (this.m_nState == AdventureGameLogic.State.ConfirmExit)
		{
			if (nIndex == 0)
			{
				return this.config.confirmExitConfirm;
			}
			if (nIndex == 1)
			{
				return this.config.confirmExitCancel;
			}
		}
		if (this.m_nState == AdventureGameLogic.State.LogicControlOptionSelect)
		{
			AdventureGameScene scene = this.m_hActiveSceneRunner.GetScene();
			string text;
			if (this.m_hCustomLogic != null && this.m_hCustomLogic.GetOption(scene, nIndex, out text))
			{
				return text;
			}
		}
		return string.Empty;
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x0003FA6C File Offset: 0x0003DC6C
	public bool CheckConditions(List<AdventureGameCondition> hRequiredConditions, List<AdventureGameCondition> hBlockingConditions)
	{
		return this.AreConditionsSet(hRequiredConditions) && !this.IsAnyConditionSet(hBlockingConditions);
	}

	// Token: 0x0600093F RID: 2367 RVA: 0x0003FA85 File Offset: 0x0003DC85
	public float GetTime()
	{
		return this.m_fTime;
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x0003FA90 File Offset: 0x0003DC90
	public bool OnUpdate(float fDeltaTime, bool bNoInput = false)
	{
		this.m_fTime += fDeltaTime;
		this.m_fPrintTime += fDeltaTime;
		this.m_fBlinkTime += fDeltaTime;
		this.m_fTimeSinceSelectionChange += fDeltaTime;
		AdventureGameScene adventureGameScene = this.m_hActiveSceneRunner.GetScene();
		this.m_hEffectHandler.OnUpdate(fDeltaTime);
		AdventureGameScenario.BackgroundLoopOverride backgroundLoopOverride = null;
		int i = 0;
		int count = this.m_hActiveScenario.backgroundLoopOverrides.Count;
		while (i < count)
		{
			AdventureGameScenario.BackgroundLoopOverride backgroundLoopOverride2 = this.m_hActiveScenario.backgroundLoopOverrides[i];
			if (this.AreConditionsSet(backgroundLoopOverride2.conditions) && !this.IsAnyConditionSet(backgroundLoopOverride2.blockingConditions))
			{
				backgroundLoopOverride = backgroundLoopOverride2;
			}
			i++;
		}
		this.SetBackgroundLoopOverride(backgroundLoopOverride);
		this.m_fBackgroundAudioVolumeScaler = Mathf.Lerp(this.m_fBackgroundAudioVolumeScaler, adventureGameScene.backgroundLoopVolume, fDeltaTime * this.config.audioFadeLerp);
		this.m_fBackgroundOverrideAudioVolumeScaler = Mathf.Lerp(this.m_fBackgroundOverrideAudioVolumeScaler, adventureGameScene.backgroundLoopOverrideVolume, fDeltaTime * this.config.audioFadeLerp);
		this.m_hMainBackgroundAudioOverride.SetVolume(this.m_fBackgroundOverrideAudioVolumeScaler * this.m_fOverallAudioScaler);
		if (this.m_hBackgroundLoopOverride != null)
		{
			this.m_fMainBackgroundAudioVolume -= fDeltaTime * 10f;
		}
		else
		{
			this.m_fMainBackgroundAudioVolume += fDeltaTime * 10f;
		}
		if (this.m_nState == AdventureGameLogic.State.ConfirmExit)
		{
			this.m_fOverallAudioScaler -= fDeltaTime * 10f;
		}
		else
		{
			this.m_fOverallAudioScaler += fDeltaTime * 10f;
		}
		this.m_fMainBackgroundAudioVolume = 1f;
		this.m_fOverallAudioScaler = Mathf.Clamp01(this.m_fOverallAudioScaler);
		this.m_fMainBackgroundAudioVolume = Mathf.Clamp01(this.m_fMainBackgroundAudioVolume);
		this.m_hMainBackgroundAudio.SetVolume(this.m_fMainBackgroundAudioVolume * this.m_fOverallAudioScaler * this.m_fBackgroundAudioVolumeScaler * this.GetCustomLogicBackgroundLoopVolumeScaler());
		bool flag = FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
		float num = SGFW.GameInput.GetAxis("HInput_MOVE", false) * this.config.cursorPixelsPerSecond * fDeltaTime;
		float num2 = SGFW.GameInput.GetAxis("VInput_MOVE", false) * this.config.cursorPixelsPerSecond * fDeltaTime;
		if (bNoInput)
		{
			flag = false;
			num2 = (num = 0f);
		}
		if (this.m_nState == AdventureGameLogic.State.OverviewInspect && this.IsConditionSet(this.m_hActiveScenario.disableCursor) && flag)
		{
			flag = false;
			SGScriptAudio.PlayOnce(this.config.clickAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		bool flag2 = false;
		string text = this.GetOverviewText(adventureGameScene);
		AdventureGameLogic.State state = this.m_nState;
		if (state != AdventureGameLogic.State.ConfirmExit)
		{
			if (state == AdventureGameLogic.State.LogicControlOptionSelect)
			{
				if (!bNoInput)
				{
					if (this.m_hMenuNavigator.Update(fDeltaTime))
					{
						this.m_fTimeSinceSelectionChange = 0f;
						SGScriptAudio.PlayOnce(this.config.onChangeTextOption, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
					else if (flag)
					{
						flag = false;
						if (this.m_hCustomLogic != null)
						{
							this.m_hCustomLogic.OnOptionPress(this.m_hMenuNavigator.GetSelectedIndex());
						}
						SGScriptAudio.PlayOnce(this.config.clickAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						SGScriptAudio.PlayOnce(this.config.onLastTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
				}
			}
		}
		else
		{
			text = this.config.confirmExitText;
			if (!bNoInput)
			{
				if (this.m_hMenuNavigator.Update(fDeltaTime))
				{
					this.m_fTimeSinceSelectionChange = 0f;
					SGScriptAudio.PlayOnce(this.config.onChangeTextOption, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
				else if (flag)
				{
					flag = false;
					int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
					if (selectedIndex == 0)
					{
						SGScriptAudio.PlayOnce(this.config.confirmExitAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						return false;
					}
					if (selectedIndex == 1)
					{
						if (this.config.cancelExitTransition != null)
						{
							SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.cancelExitTransition, FuzzyTransition.TransitionType.Generic, 0f);
						}
						SGScriptAudio.PlayOnce(this.config.cancelExitAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						this.m_nState = AdventureGameLogic.State.OverviewInspect;
					}
				}
			}
		}
		if (this.EnableCursor())
		{
			if (!this.m_bHasMovedCursor)
			{
				this.m_vCursorPos = this.config.cursorDefaultPosition;
				this.m_bHasMovedCursor = num != 0f || num2 != 0f;
			}
			this.m_vCursorPos.x = Mathf.Clamp(this.m_vCursorPos.x + num, 0f, (float)(this.config.nativeWidth - 1));
			this.m_vCursorPos.y = Mathf.Clamp(this.m_vCursorPos.y - num2, 0f, 179f);
			this.m_hAdventureGameElement.SetCursorPos(this.m_vCursorPos);
		}
		if (flag)
		{
			if (!this.m_hActiveScenario.isMemory)
			{
				SGScriptAudio.PlayOnce(this.config.clickAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			if (this.m_hAdventureGameElement.IsPrintSkipAvailable(this.m_fPrintTime))
			{
				flag = false;
				if (this.m_hAdventureGameElement.IsPrintSkipApplicable(this.m_fPrintTime))
				{
					this.m_fPrintTime = 1000f;
					this.m_fBlinkTime = 0f;
				}
			}
		}
		if (this.m_nState == AdventureGameLogic.State.ShowHotSpotInspectText)
		{
			AdventureGameHotSpot.State state2;
			if (this.GetInspectHotSpotState(out state2))
			{
				text = state2.GetInspectText(this.m_nMultipleDescriptionTextIndex);
				if (flag)
				{
					flag = false;
					this.m_nMultipleDescriptionTextIndex++;
					this.ResetPrintTime();
					if (this.m_nMultipleDescriptionTextIndex >= state2.followingInspectText.Count)
					{
						SGScriptAudio.PlayOnce(this.config.onLastTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						AdventureGameHotSpot hInspectHotSpot = this.m_hInspectHotSpot;
						this.OnHotSpotInteract(hInspectHotSpot, state2, true);
						if (adventureGameScene == this.m_hActiveSceneRunner.GetScene() && hInspectHotSpot == this.m_hInspectHotSpot)
						{
							this.m_nState = AdventureGameLogic.State.OverviewInspect;
						}
						if (hInspectHotSpot == this.m_hInspectHotSpot)
						{
							this.m_hInspectHotSpot = null;
							this.m_hInspectHotSpotState = null;
						}
						adventureGameScene = this.m_hActiveSceneRunner.GetScene();
						text = this.GetOverviewText(adventureGameScene);
					}
					else
					{
						SGScriptAudio.PlayOnce(this.config.onNextTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						text = state2.GetInspectText(this.m_nMultipleDescriptionTextIndex);
						if (this.m_hCustomLogic != null)
						{
							this.m_hCustomLogic.OnInspectTextShow(this.m_nMultipleDescriptionTextIndex, this.m_hInspectHotSpot, state2);
						}
					}
				}
			}
			else
			{
				this.m_nState = AdventureGameLogic.State.OverviewInspect;
			}
		}
		state = this.m_nState;
		if (state != AdventureGameLogic.State.ScenarioIntro)
		{
			if (state == AdventureGameLogic.State.SceneIntro)
			{
				text = adventureGameScene.GetIntroText(this.m_nMultipleDescriptionTextIndex);
				if (flag)
				{
					this.ResetPrintTime();
					flag = false;
					this.m_nMultipleDescriptionTextIndex++;
					if (this.m_nMultipleDescriptionTextIndex >= adventureGameScene.followingIntroTexts.Count)
					{
						if (!this.m_hActiveScenario.isMemory)
						{
							SGScriptAudio.PlayOnce(this.config.onLastTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						}
						this.m_nState = AdventureGameLogic.State.OverviewInspect;
						if (adventureGameScene.sceneType == AdventureGameScene.SceneType.ImageWithIntroTexts)
						{
							if (this.m_hSceneStack.Count <= 1)
							{
								return false;
							}
							this.PopScene();
							adventureGameScene = this.m_hActiveSceneRunner.GetScene();
							if (this.config.changeSceneTransition != null)
							{
								SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.changeSceneTransition, FuzzyTransition.TransitionType.Interact, 0f);
							}
						}
						else
						{
							this.m_hActiveSceneRunner.SetHasShownIntroText(true);
						}
						text = this.GetOverviewText(adventureGameScene);
					}
					else
					{
						if (!this.m_hActiveScenario.isMemory)
						{
							SGScriptAudio.PlayOnce(this.config.onNextTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						}
						text = adventureGameScene.GetIntroText(this.m_nMultipleDescriptionTextIndex);
					}
				}
			}
		}
		else
		{
			text = this.m_hActiveScenario.GetScenarioIntroText(this.m_nMultipleDescriptionTextIndex);
			if (flag)
			{
				flag = false;
				this.m_nMultipleDescriptionTextIndex++;
				this.ResetPrintTime();
				if (this.m_nMultipleDescriptionTextIndex >= adventureGameScene.followingIntroTexts.Count)
				{
					SGScriptAudio.PlayOnce(this.config.onLastTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					this.m_nMultipleDescriptionTextIndex = -1;
					this.m_nState = AdventureGameLogic.State.OverviewInspect;
					this.m_bHasShownScenarioIntro = true;
					if (this.config.scenarioIntroCompleteTransition != null)
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.scenarioIntroCompleteTransition, FuzzyTransition.TransitionType.Generic, 0f);
					}
					if (this.m_hActiveScenario.backgroundLoop != null)
					{
						this.m_fMainBackgroundAudioVolume = 1f;
						this.m_hMainBackgroundAudio.audioPreset = this.m_hActiveScenario.backgroundLoop;
						this.m_hMainBackgroundAudio.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
						this.m_hMainBackgroundAudio.PlayDedicated(0f, 0f);
						this.m_hMainBackgroundAudio.SetVolume(this.m_fMainBackgroundAudioVolume * this.m_fOverallAudioScaler * this.m_fBackgroundAudioVolumeScaler * this.GetCustomLogicBackgroundLoopVolumeScaler());
					}
					if (adventureGameScene.HasIntroText())
					{
						this.m_nState = AdventureGameLogic.State.SceneIntro;
						text = adventureGameScene.GetIntroText(this.m_nMultipleDescriptionTextIndex);
						SGScriptAudio.PlayOnce(adventureGameScene.onShowJingle, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
					else
					{
						this.m_nState = AdventureGameLogic.State.OverviewInspect;
						text = this.GetOverviewText(adventureGameScene);
					}
				}
				else
				{
					SGScriptAudio.PlayOnce(this.config.onNextTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					text = this.m_hActiveScenario.GetScenarioIntroText(this.m_nMultipleDescriptionTextIndex);
				}
			}
		}
		bool flag3 = false;
		state = this.m_nState;
		if (state != AdventureGameLogic.State.OverviewInspect)
		{
			if (state != AdventureGameLogic.State.ConfirmExit)
			{
			}
		}
		else
		{
			if (this.m_hAdventureGameElement.IsCursorInHotSpot(this.config.quitButton))
			{
				flag2 = true;
				if (!string.IsNullOrEmpty(this.config.quitButton.hoverText))
				{
					text = this.config.quitButton.hoverText;
				}
				if (flag)
				{
					flag = false;
					SGScriptAudio.PlayOnce(this.config.exitAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					text = this.config.confirmExitConfirm;
					this.m_nState = AdventureGameLogic.State.ConfirmExit;
					this.m_hMenuNavigator.SetNumOptions(0, 2);
					this.m_hMenuNavigator.SetSelectedY(0);
					this.m_fTimeSinceSelectionChange = 5f;
					if (this.config.gotoConfirmExitTransition != null)
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.gotoConfirmExitTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
				}
			}
			if (this.IsInSubScene() && this.m_hAdventureGameElement.IsCursorInHotSpot(this.config.returnButton))
			{
				flag2 = true;
				if (!string.IsNullOrEmpty(this.config.returnButton.hoverText))
				{
					text = this.config.returnButton.hoverText;
				}
				if (flag)
				{
					flag = false;
					SGScriptAudio.PlayOnce((adventureGameScene.backAudioOverride != null) ? adventureGameScene.backAudioOverride : this.config.backAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					this.PopScene();
					adventureGameScene = this.m_hActiveSceneRunner.GetScene();
					text = this.GetOverviewText(adventureGameScene);
					if (this.config.changeSceneTransition != null)
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.changeSceneTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
				}
			}
			while (this.ProcessHotSpots(ref flag, ref flag2, ref text))
			{
			}
			if (this.m_nState == AdventureGameLogic.State.ShowHotSpotInspectText)
			{
				AdventureGameHotSpot.State state3;
				if (this.GetInspectHotSpotState(out state3))
				{
					text = state3.GetInspectText(-1);
				}
				else
				{
					this.m_nState = AdventureGameLogic.State.OverviewInspect;
				}
			}
		}
		if (flag2)
		{
			this.m_fCursorHighlightTime += fDeltaTime;
		}
		else
		{
			this.m_fCursorHighlightTime -= fDeltaTime;
		}
		if (!this.m_bLastHighlightState && flag2)
		{
			SGScriptAudio.PlayOnce(this.config.onHighlight, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		this.m_bLastHighlightState = flag2;
		this.m_fCursorHighlightTime = Mathf.Clamp(this.m_fCursorHighlightTime, 0f, this.config.cursorHighlightTime);
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnUpdate(fDeltaTime, bNoInput);
		}
		if (this.m_hAdventureGameElement.SetDescriptionText(text))
		{
			this.ResetPrintTime();
		}
		if (flag3)
		{
			this.OnUpdate(0f, true);
		}
		return true;
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x00040810 File Offset: 0x0003EA10
	private string GetOverviewText(AdventureGameScene hActiveScene)
	{
		if (this.m_hCustomLogic != null)
		{
			string overviewText = this.m_hCustomLogic.GetOverviewText(hActiveScene);
			if (!string.IsNullOrEmpty(overviewText))
			{
				return overviewText;
			}
		}
		return hActiveScene.GetOverviewText();
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x00040848 File Offset: 0x0003EA48
	public bool ShowMoreTextInfo()
	{
		return this.m_nState == AdventureGameLogic.State.SceneIntro || this.m_nState == AdventureGameLogic.State.ShowHotSpotInspectText || this.m_nState == AdventureGameLogic.State.ScenarioIntro || this.m_nState == AdventureGameLogic.State.ConfirmExit || this.m_nState == AdventureGameLogic.State.LogicControlOptionSelect;
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x00040878 File Offset: 0x0003EA78
	public void ResetBlinkTime()
	{
		this.m_fBlinkTime = 0f;
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x00040885 File Offset: 0x0003EA85
	public float GetBlinkTime()
	{
		return this.m_fBlinkTime;
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x00040890 File Offset: 0x0003EA90
	private bool ProcessHotSpots(ref bool bInteractButtonDown, ref bool bIsInHighlight, ref string sDescriptionText)
	{
		if (this.m_nState == AdventureGameLogic.State.ShowHotSpotInspectText)
		{
			return false;
		}
		int i = 0;
		int activeSceneHotSpotCount = this.GetActiveSceneHotSpotCount();
		while (i < activeSceneHotSpotCount)
		{
			AdventureGameHotSpot activeSceneHotSpot = this.GetActiveSceneHotSpot(i);
			AdventureGameHotSpot.State state;
			if (this.GetActiveHotSpotState(activeSceneHotSpot, out state) && this.IsCursorInHotSpot(activeSceneHotSpot))
			{
				bIsInHighlight = true;
				string hoverText = activeSceneHotSpot.GetHoverText();
				if (!string.IsNullOrEmpty(hoverText))
				{
					sDescriptionText = hoverText;
				}
				if (!bInteractButtonDown)
				{
					break;
				}
				bInteractButtonDown = false;
				if (this.OnHotSpotInteract(activeSceneHotSpot, state, false))
				{
					return true;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00040904 File Offset: 0x0003EB04
	public bool GetActiveHotSpotState(AdventureGameHotSpot hHotSpot, out AdventureGameHotSpot.State hStateOut)
	{
		hStateOut = null;
		if (hHotSpot == null)
		{
			return false;
		}
		if (!this.IsHotSpotActive(hHotSpot))
		{
			return false;
		}
		if (this.CheckConditions(hHotSpot.defaultState.requiredConditions, hHotSpot.defaultState.blockingConditions))
		{
			hStateOut = hHotSpot.defaultState;
			return true;
		}
		int i = 0;
		int count = hHotSpot.additionalStates.Count;
		while (i < count)
		{
			AdventureGameHotSpot.State state = hHotSpot.additionalStates[i];
			if (this.CheckConditions(state.requiredConditions, state.blockingConditions))
			{
				hStateOut = state;
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x00040994 File Offset: 0x0003EB94
	public bool GetOnTriggerAudio(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState, out AudioPreset hAudioPreset)
	{
		if (!hHotSpotState.OverrideTriggerAudio())
		{
			hHotSpotState = hHotSpot.defaultState;
		}
		int i = 0;
		int count = hHotSpotState.onTriggerAudioOverrides.Count;
		while (i < count)
		{
			AdventureGameHotSpot.AudioOverride audioOverride = hHotSpotState.onTriggerAudioOverrides[i];
			if (this.CheckConditions(audioOverride.requiredConditions, audioOverride.blockingConditions))
			{
				hAudioPreset = audioOverride.onTriggerAudio;
				return hAudioPreset != null;
			}
			i++;
		}
		hAudioPreset = hHotSpotState.onTriggerAudio;
		return hAudioPreset != null;
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x00040A0C File Offset: 0x0003EC0C
	private void RunEventList(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState, List<AdventureGameHotSpot.EVENT> hEventList, ref bool bNeedsReprocess)
	{
		int i = 0;
		int count = hEventList.Count;
		while (i < count)
		{
			AdventureGameHotSpot.EVENT @event = hEventList[i];
			switch (@event.eventType)
			{
			case AdventureGameHotSpot.EVENT.TYPE.EnableHotSpot:
			{
				bNeedsReprocess = true;
				AdventureGameHotSpot adventureGameHotSpot;
				if (@event.TryGetReference<AdventureGameHotSpot>(out adventureGameHotSpot))
				{
					this.SetHotSpotState(adventureGameHotSpot, true);
					bNeedsReprocess = true;
					if (@event.booleanParam)
					{
						this.SetHotSpotState(hHotSpot, false);
					}
				}
				break;
			}
			case AdventureGameHotSpot.EVENT.TYPE.DisableHotSpot:
			{
				bNeedsReprocess = true;
				AdventureGameHotSpot adventureGameHotSpot2;
				if (@event.TryGetReference<AdventureGameHotSpot>(out adventureGameHotSpot2))
				{
					this.SetHotSpotState(adventureGameHotSpot2, false);
					bNeedsReprocess = true;
				}
				break;
			}
			case AdventureGameHotSpot.EVENT.TYPE.GotoSubScene:
			{
				AdventureGameScene adventureGameScene;
				if (@event.TryGetReference<AdventureGameScene>(out adventureGameScene))
				{
					this.GotoSubScene(adventureGameScene, true);
					if (this.config.changeSceneTransition != null)
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.changeSceneTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					bNeedsReprocess = true;
				}
				break;
			}
			case AdventureGameHotSpot.EVENT.TYPE.EnableCondition:
			{
				AdventureGameCondition adventureGameCondition;
				if (@event.TryGetReference<AdventureGameCondition>(out adventureGameCondition))
				{
					this.SetCondition(adventureGameCondition, true);
				}
				break;
			}
			case AdventureGameHotSpot.EVENT.TYPE.DisableCondition:
			{
				AdventureGameCondition adventureGameCondition2;
				if (@event.TryGetReference<AdventureGameCondition>(out adventureGameCondition2))
				{
					this.SetCondition(adventureGameCondition2, false);
				}
				break;
			}
			case AdventureGameHotSpot.EVENT.TYPE.AddDollar:
				this.m_hAddDollarEvent.vVector1.x = (float)this.m_hActiveScenario.dollarLocation;
				this.m_hPendingEvents.Add(this.m_hAddDollarEvent);
				bNeedsReprocess = true;
				break;
			case AdventureGameHotSpot.EVENT.TYPE.ChangeCurrentScene:
			{
				AdventureGameScene adventureGameScene2;
				if (@event.TryGetReference<AdventureGameScene>(out adventureGameScene2))
				{
					this.SetCurrentScene(adventureGameScene2, true);
					if (this.config.changeSceneTransition != null)
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.changeSceneTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					bNeedsReprocess = true;
				}
				break;
			}
			case AdventureGameHotSpot.EVENT.TYPE.LogicCallback:
				if (this.m_hCustomLogic != null)
				{
					this.m_hCustomLogic.OnHotspotEventCallback(hHotSpot, hHotSpotState, ref bNeedsReprocess);
				}
				break;
			case AdventureGameHotSpot.EVENT.TYPE.AddMemory:
				this.AddMemory();
				break;
			case AdventureGameHotSpot.EVENT.TYPE.PlayTransition:
			{
				TransitionSettings transitionSettings;
				if (@event.TryGetReference<TransitionSettings>(out transitionSettings))
				{
					SGFW.GameLogic.LevelLogic.SetGameViewTransition(transitionSettings, FuzzyTransition.TransitionType.Interact, 0f);
				}
				break;
			}
			}
			i++;
		}
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x00040C24 File Offset: 0x0003EE24
	public void AddMemory()
	{
		if (this.m_hActiveScenario.memory != null)
		{
			this.m_hAddMemoryEvent.hReference = this.m_hActiveScenario.memory;
			this.m_hPendingEvents.Add(this.m_hAddMemoryEvent);
		}
		if (!string.IsNullOrEmpty(this.m_hActiveScenario.historyText))
		{
			this.m_hAddHistoryEvent.sText = this.m_hActiveScenario.GetHistoryText();
			this.m_hPendingEvents.Add(this.m_hAddHistoryEvent);
		}
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x00040CA4 File Offset: 0x0003EEA4
	private bool OnHotSpotInteract(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState, bool bSkipDefaultAudio = false)
	{
		if (this.m_nState != AdventureGameLogic.State.ShowHotSpotInspectText && hHotSpotState.HasInspectText())
		{
			if (!bSkipDefaultAudio)
			{
				SGScriptAudio.PlayOnce(this.config.onNextTextAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			this.GotoInspectHotSpot(hHotSpot, hHotSpotState);
			return true;
		}
		AudioPreset audioPreset;
		if (this.GetOnTriggerAudio(hHotSpot, hHotSpotState, out audioPreset))
		{
			SGScriptAudio.PlayOnce(audioPreset, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		else if (!bSkipDefaultAudio)
		{
			SGScriptAudio.PlayOnce(this.config.defaultHotSpotAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
		bool flag = false;
		this.RunEventList(hHotSpot, hHotSpotState, hHotSpotState.events, ref flag);
		return flag;
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x00040D78 File Offset: 0x0003EF78
	public bool IsCursorInHotSpot(AdventureGameHotSpot hHotSpot)
	{
		Vector3 vector = this.m_vCursorPos;
		vector.x -= (float)(this.config.nativeWidth / 2);
		vector.y -= 90f;
		vector.y = -vector.y;
		Vector2 vector2 = hHotSpot.transform.InverseTransformPoint(vector);
		vector2.y = -vector2.y;
		if (hHotSpot.shape == AdventureGameHotSpot.HotSpotShape.CustomLogic && this.m_hCustomLogic != null)
		{
			return this.m_hCustomLogic.IsInHotspotCustom(this.m_vCursorPos, vector, hHotSpot);
		}
		return hHotSpot.IsInHotspot(vector2);
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x00040E1C File Offset: 0x0003F01C
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.OnReset(true);
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			AdventureGameLogic.ADVENTUREGAMESTATE adventuregamestate = (AdventureGameLogic.ADVENTUREGAMESTATE)objectstate;
			this.m_nShownCount = adventuregamestate.m_nShownCount;
			int i = 0;
			int num = adventuregamestate.m_hSavedConditions.Length;
			while (i < num)
			{
				this.SetSaveCondition(adventuregamestate.m_hSavedConditions[i].m_nIdentifier, adventuregamestate.m_hSavedConditions[i].m_bState);
				i++;
			}
		}
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x00040E90 File Offset: 0x0003F090
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		AdventureGameLogic.ADVENTUREGAMESTATE adventuregamestate = new AdventureGameLogic.ADVENTUREGAMESTATE();
		adventuregamestate.m_nShownCount = this.m_nShownCount;
		adventuregamestate.InitConditions(this.m_hSavedConditions);
		hSaveData.hObjectStates.Add(this, adventuregamestate);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x00040EC8 File Offset: 0x0003F0C8
	private void SetSaveCondition(int nIdentifier, bool bValue)
	{
		int i = 0;
		int count = this.m_hSavedConditions.Count;
		while (i < count)
		{
			if (this.m_hSavedConditions[i].m_nIdentifier == nIdentifier)
			{
				this.m_hSavedConditions[i].m_bState = bValue;
			}
			i++;
		}
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x00040F13 File Offset: 0x0003F113
	public void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.QueueRenderItems(hUIElement);
		}
	}

	// Token: 0x040009DA RID: 2522
	private static AdventureGameLogic l_hInstance;

	// Token: 0x040009DB RID: 2523
	private List<AdventureGameLogic.AdventureGameSceneRunner> m_hRunnersCache = new List<AdventureGameLogic.AdventureGameSceneRunner>(SGHelpers.AllocateArrayWithInstances<AdventureGameLogic.AdventureGameSceneRunner>(16));

	// Token: 0x040009DC RID: 2524
	private List<AdventureGameLogic.AdventureGameSceneRunner> m_hActiveScenes = new List<AdventureGameLogic.AdventureGameSceneRunner>(16);

	// Token: 0x040009DD RID: 2525
	private Interact.EVENT m_hAddDollarEvent = new Interact.EVENT
	{
		nType = Interact.EVENT.TYPE.DollarAdd,
		nUserData = 1
	};

	// Token: 0x040009DE RID: 2526
	private Interact.EVENT m_hAddMemoryEvent = new Interact.EVENT
	{
		nType = Interact.EVENT.TYPE.Memory
	};

	// Token: 0x040009DF RID: 2527
	private Interact.EVENT m_hAddHistoryEvent = new Interact.EVENT
	{
		nType = Interact.EVENT.TYPE.PersonalHistory
	};

	// Token: 0x040009E0 RID: 2528
	private List<Interact.EVENT> m_hPendingEvents = new List<Interact.EVENT>(8);

	// Token: 0x040009E1 RID: 2529
	public AdventureGameConfig config;

	// Token: 0x040009E2 RID: 2530
	public GameObject uiElementObject;

	// Token: 0x040009E3 RID: 2531
	public List<AdventureGameScenario> scenariosList = new List<AdventureGameScenario>();

	// Token: 0x040009E4 RID: 2532
	private List<AdventureGameLogic.SavedConditionWrapper> m_hSavedConditions = new List<AdventureGameLogic.SavedConditionWrapper>();

	// Token: 0x040009E5 RID: 2533
	private UIElement_AdventureGame m_hAdventureGameElement;

	// Token: 0x040009E6 RID: 2534
	private float m_fMainBackgroundAudioVolume = 1f;

	// Token: 0x040009E7 RID: 2535
	private float m_fBackgroundAudioVolumeScaler = 1f;

	// Token: 0x040009E8 RID: 2536
	private float m_fBackgroundOverrideAudioVolumeScaler = 1f;

	// Token: 0x040009E9 RID: 2537
	private float m_fOverallAudioScaler = 1f;

	// Token: 0x040009EA RID: 2538
	private SGScriptAudio m_hMainBackgroundAudio = new SGScriptAudio();

	// Token: 0x040009EB RID: 2539
	private SGScriptAudio m_hMainBackgroundAudioOverride = new SGScriptAudio();

	// Token: 0x040009EC RID: 2540
	private AdventureGameScenario.BackgroundLoopOverride m_hBackgroundLoopOverride;

	// Token: 0x040009ED RID: 2541
	private int m_nShownCount;

	// Token: 0x040009EE RID: 2542
	private AdventureGameLogic.State m_nState = AdventureGameLogic.State.None;

	// Token: 0x040009EF RID: 2543
	private float m_fTime;

	// Token: 0x040009F0 RID: 2544
	private float m_fPrintTime;

	// Token: 0x040009F1 RID: 2545
	private float m_fBlinkTime;

	// Token: 0x040009F2 RID: 2546
	private int m_nLastPrintedIndex;

	// Token: 0x040009F3 RID: 2547
	private bool m_bLastHighlightState;

	// Token: 0x040009F4 RID: 2548
	private float m_fCursorHighlightTime;

	// Token: 0x040009F5 RID: 2549
	private Vector2 m_vCursorPos = Vector2.zero;

	// Token: 0x040009F6 RID: 2550
	private List<AdventureGameLogic.AdventureGameSceneRunner> m_hSceneStack = new List<AdventureGameLogic.AdventureGameSceneRunner>(16);

	// Token: 0x040009F7 RID: 2551
	private AdventureGameLogic.AdventureGameSceneRunner m_hActiveSceneRunner;

	// Token: 0x040009F8 RID: 2552
	private AdventureGameScenario m_hActiveScenario;

	// Token: 0x040009F9 RID: 2553
	private AdventureGameCustomLogic m_hCustomLogic;

	// Token: 0x040009FA RID: 2554
	private AdventureGameHotSpot m_hInspectHotSpot;

	// Token: 0x040009FB RID: 2555
	private AdventureGameHotSpot.State m_hInspectHotSpotState;

	// Token: 0x040009FC RID: 2556
	private int m_nMultipleDescriptionTextIndex = -1;

	// Token: 0x040009FD RID: 2557
	private bool m_bHasShownScenarioIntro;

	// Token: 0x040009FE RID: 2558
	private List<AdventureGameCondition> m_hConditions = new List<AdventureGameCondition>(64);

	// Token: 0x040009FF RID: 2559
	private Dictionary<AdventureGameCondition, bool> m_hConditionState = new Dictionary<AdventureGameCondition, bool>(64);

	// Token: 0x04000A00 RID: 2560
	private Dictionary<AdventureGameHotSpot, bool> m_hHotSpotState = new Dictionary<AdventureGameHotSpot, bool>(64);

	// Token: 0x04000A01 RID: 2561
	private List<AdventureGameHotSpot> m_hScenarioHotSpots = new List<AdventureGameHotSpot>(128);

	// Token: 0x04000A02 RID: 2562
	private SGGameEffectHandler m_hEffectHandler;

	// Token: 0x04000A03 RID: 2563
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Wrap);

	// Token: 0x04000A04 RID: 2564
	private float m_fTimeSinceSelectionChange;

	// Token: 0x04000A05 RID: 2565
	private static List<AdventureGameCondition> l_hTempConditions = new List<AdventureGameCondition>(8);

	// Token: 0x04000A06 RID: 2566
	private static List<AdventureGameScene> l_hTempScenes = new List<AdventureGameScene>(8);

	// Token: 0x04000A07 RID: 2567
	private bool m_bHasMovedCursor;

	// Token: 0x020002C5 RID: 709
	private class ADVENTUREGAMESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CB3 RID: 7347 RVA: 0x000E8B68 File Offset: 0x000E6D68
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.m_nShownCount = hBinaryReader.ReadInt32();
			int num = hBinaryReader.ReadInt32();
			this.m_hSavedConditions = new AdventureGameLogic.ADVENTUREGAMESTATE.SavedCondition[num];
			for (int i = 0; i < num; i++)
			{
				this.m_hSavedConditions[i].Serialize(hBinaryReader);
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000E8BB4 File Offset: 0x000E6DB4
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.m_nShownCount);
			int num = this.m_hSavedConditions.Length;
			hBinaryWriter.Write(num);
			for (int i = 0; i < num; i++)
			{
				this.m_hSavedConditions[i].Serialize(hBinaryWriter);
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000E8BFC File Offset: 0x000E6DFC
		public void InitConditions(List<AdventureGameLogic.SavedConditionWrapper> hConditions)
		{
			int count = hConditions.Count;
			this.m_hSavedConditions = new AdventureGameLogic.ADVENTUREGAMESTATE.SavedCondition[count];
			for (int i = 0; i < count; i++)
			{
				this.m_hSavedConditions[i].Set(hConditions[i]);
			}
		}

		// Token: 0x040023FC RID: 9212
		public int m_nShownCount;

		// Token: 0x040023FD RID: 9213
		public AdventureGameLogic.ADVENTUREGAMESTATE.SavedCondition[] m_hSavedConditions;

		// Token: 0x02000503 RID: 1283
		public struct SavedCondition
		{
			// Token: 0x060021EB RID: 8683 RVA: 0x000FECD0 File Offset: 0x000FCED0
			public void Set(AdventureGameLogic.SavedConditionWrapper hWrapper)
			{
				this.m_nIdentifier = hWrapper.m_nIdentifier;
				this.m_bState = hWrapper.m_bState;
			}

			// Token: 0x060021EC RID: 8684 RVA: 0x000FECEA File Offset: 0x000FCEEA
			public void Serialize(BinaryReader hBinaryReader)
			{
				this.m_nIdentifier = hBinaryReader.ReadInt32();
				this.m_bState = hBinaryReader.ReadBoolean();
			}

			// Token: 0x060021ED RID: 8685 RVA: 0x000FED04 File Offset: 0x000FCF04
			public void Serialize(BinaryWriter hBinaryWriter)
			{
				hBinaryWriter.Write(this.m_nIdentifier);
				hBinaryWriter.Write(this.m_bState);
			}

			// Token: 0x04002EF0 RID: 12016
			public int m_nIdentifier;

			// Token: 0x04002EF1 RID: 12017
			public bool m_bState;
		}
	}

	// Token: 0x020002C6 RID: 710
	public class AdventureGameSceneRunner
	{
		// Token: 0x06001CB7 RID: 7351 RVA: 0x000E8C48 File Offset: 0x000E6E48
		public void Init(AdventureGameScene hLogic)
		{
			this.m_hScene = hLogic;
			this.m_hScene.GetComponentsInChildren<AdventureGameHotSpot>(true, this.m_hHotSpots);
			this.m_bHasShownIntroText = !hLogic.HasIntroText();
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x000E8C72 File Offset: 0x000E6E72
		public bool HasShownIntroText()
		{
			return this.m_bHasShownIntroText;
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x000E8C7A File Offset: 0x000E6E7A
		public void SetHasShownIntroText(bool bValue)
		{
			this.m_bHasShownIntroText = bValue;
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x000E8C83 File Offset: 0x000E6E83
		public void Clear()
		{
			this.m_hScene = null;
			this.m_hHotSpots.Clear();
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x000E8C97 File Offset: 0x000E6E97
		public AdventureGameScene GetScene()
		{
			return this.m_hScene;
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x000E8C9F File Offset: 0x000E6E9F
		public AdventureGameHotSpot GetHotSpot(int nIndex)
		{
			return this.m_hHotSpots[nIndex];
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x000E8CAD File Offset: 0x000E6EAD
		public int GetHotSpotCount()
		{
			return this.m_hHotSpots.Count;
		}

		// Token: 0x040023FE RID: 9214
		private AdventureGameScene m_hScene;

		// Token: 0x040023FF RID: 9215
		private List<AdventureGameHotSpot> m_hHotSpots = new List<AdventureGameHotSpot>(64);

		// Token: 0x04002400 RID: 9216
		private bool m_bHasShownIntroText;
	}

	// Token: 0x020002C7 RID: 711
	public enum State
	{
		// Token: 0x04002402 RID: 9218
		None = -1,
		// Token: 0x04002403 RID: 9219
		ScenarioIntro,
		// Token: 0x04002404 RID: 9220
		SceneIntro,
		// Token: 0x04002405 RID: 9221
		OverviewInspect,
		// Token: 0x04002406 RID: 9222
		ShowHotSpotInspectText,
		// Token: 0x04002407 RID: 9223
		ConfirmExit,
		// Token: 0x04002408 RID: 9224
		LogicControlOptionSelect
	}

	// Token: 0x020002C8 RID: 712
	private class SavedConditionWrapper
	{
		// Token: 0x06001CBF RID: 7359 RVA: 0x000E8CD0 File Offset: 0x000E6ED0
		public SavedConditionWrapper(AdventureGameCondition hCondition)
		{
			this.m_hCondition = hCondition;
			this.m_bState = this.m_hCondition.gameObject.activeSelf;
			this.m_nIdentifier = this.HashString(this.m_hCondition.name) ^ hCondition.transform.GetSiblingIndex();
			Transform transform = this.m_hCondition.transform.parent;
			while (transform != null)
			{
				this.m_nIdentifier ^= this.HashString(transform.name) ^ transform.GetSiblingIndex();
				transform = transform.transform.parent;
			}
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x000E8D6C File Offset: 0x000E6F6C
		private int HashString(string s)
		{
			int num = s.Length ^ 3560499;
			int i = 0;
			int length = s.Length;
			while (i < length)
			{
				num ^= (int)s[i] ^ 3560499;
				i++;
			}
			return num;
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000E8DAA File Offset: 0x000E6FAA
		public void Reset()
		{
			this.m_bState = this.m_hCondition.gameObject.activeSelf;
		}

		// Token: 0x04002409 RID: 9225
		public int m_nIdentifier;

		// Token: 0x0400240A RID: 9226
		public AdventureGameCondition m_hCondition;

		// Token: 0x0400240B RID: 9227
		public bool m_bState;
	}
}
