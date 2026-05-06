using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000035 RID: 53
public class BootScript : MonoBehaviour
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x060001CE RID: 462 RVA: 0x00010967 File Offset: 0x0000EB67
	public static BootScript Instance
	{
		get
		{
			return BootScript.l_hInstance;
		}
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00010970 File Offset: 0x0000EB70
	private void EnsureValidResolution()
	{
		int width = Screen.width;
		int height = Screen.height;
		int num = 0;
		foreach (Resolution resolution in Screen.resolutions)
		{
			if (resolution.width == width && resolution.height == height)
			{
				return;
			}
			if (resolution.height == height && resolution.width > resolution.height)
			{
				num = resolution.width;
			}
		}
		if (num != 0)
		{
			Screen.SetResolution(num, height, Screen.fullScreen);
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x060001D0 RID: 464 RVA: 0x000109F3 File Offset: 0x0000EBF3
	public static bool ShowMenuOnInit
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x000109F8 File Offset: 0x0000EBF8
	private void Awake()
	{
		Cursor.visible = false;
		base.useGUILayout = false;
		BootScript.l_hInstance = this;
		this.m_hPlatform = SGPlatform.Instance;
		SGPlatformServices.Instance.Init();
		this.EnsureValidResolution();
		if (SGPlatformServices.Instance.IsInBigPictureMode() && !Screen.fullScreen)
		{
			Screen.fullScreen = true;
		}
		this.m_hPreloadLoopSound = this.bootRoot.GetComponent<AudioSource>();
		this.m_hBootAudioListener = this.bootRoot.GetComponentInChildren<AudioListener>(true);
		if (this.titleScreenMusic != null)
		{
			this.m_hTitleScreenMusicLoop.audioPreset = this.titleScreenMusic.mainTrack;
		}
		for (int i = this.logoTrain.Count - 1; i >= 0; i--)
		{
			if (this.logoTrain[i] == null)
			{
				this.logoTrain.RemoveAt(i);
			}
		}
		for (int j = this.loadingAnimations.Count - 1; j >= 0; j--)
		{
			if (this.loadingAnimations[j] == null)
			{
				this.loadingAnimations.RemoveAt(j);
			}
		}
		if (SGFW.DeviceSpecific.IsResolutionChanged())
		{
			SGFW.DeviceSpecific.TriggerResolutionChangeCallback();
		}
		if (BootScript.l_bLoadedFromScene)
		{
			this.bootRoot.SetActive(false);
			this.GotoState(BootScript.BootState.LevelManagerHandled);
			return;
		}
		this.GotoState(BootScript.BootState.Init);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x00010B3B File Offset: 0x0000ED3B
	private void OnLevelLoaded(string sLevel)
	{
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00010B3D File Offset: 0x0000ED3D
	private void OnLeveUnloaded(string sLevel)
	{
		BootScript.l_bIsBootComplete = false;
		this.bootRoot.SetActive(true);
		this.GotoState(BootScript.BootState.Preload);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00010B58 File Offset: 0x0000ED58
	public void OnExitIngame()
	{
		if (this.m_nTitleScreenMusicLoopState != BootScript.MusicLoopState.None)
		{
			this.m_hTitleScreenMusicLoop.Stop(true, 0f, true);
			this.m_nTitleScreenMusicLoopState = BootScript.MusicLoopState.None;
		}
		this.m_bReturnToTitleScreenPlayPending = true;
		this.m_fTitleScreenMusicReturnToTitleScreenDelay = 0.2f;
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00010B90 File Offset: 0x0000ED90
	public void OnLeaveTitleScreen(bool bNewGame)
	{
		this.m_bSynchronizeTitleScreenMusicPending = this.m_hTitleScreenMusicLoop.IsPlaying();
		this.m_fSynchronizeTitleScreenMusicTimeStamp = SGGameAudio.DSPTIME - this.m_hTitleScreenMusicLoop.GetCurrentTime();
		this.m_fTitleScreenMusicLoopFadeOutTimer = 0f;
		if (bNewGame)
		{
			MusicHandler.Instance.OnNewGameRequest();
			this.m_fTitleScreenMusicLoopFadeOutDuration = this.newGameFadeOut;
			this.m_hTitleScreenMusicLoopFadeOutCurve = this.newGameFadeOutCurve;
			this.m_hIngameSubtrackChannelFadeInCurve = this.newGameSubTrackFadeInCurve;
			this.m_nTitleScreenMusicLoopState = BootScript.MusicLoopState.FadeOutInProgress;
			return;
		}
		this.m_fTitleScreenMusicLoopFadeOutDuration = this.continueSaveFadeOut;
		this.m_hTitleScreenMusicLoopFadeOutCurve = this.continueSaveFadeOutCurve;
		this.m_hIngameSubtrackChannelFadeInCurve = this.continueSaveSubTrackFadeInCurve;
		this.m_nTitleScreenMusicLoopState = BootScript.MusicLoopState.FadeOutPending;
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00010C34 File Offset: 0x0000EE34
	public bool IsTitleScreenMusicFadeOutInProgress(out float fSubtrackChannelFadeIn)
	{
		if (this.m_nTitleScreenMusicLoopState == BootScript.MusicLoopState.FadeOutInProgress)
		{
			float num = Mathf.Clamp01(this.m_fTitleScreenMusicLoopFadeOutTimer / Mathf.Max(this.m_fTitleScreenMusicLoopFadeOutDuration, Mathf.Epsilon));
			fSubtrackChannelFadeIn = this.m_hIngameSubtrackChannelFadeInCurve.Evaluate(num);
			return true;
		}
		fSubtrackChannelFadeIn = ((this.m_nTitleScreenMusicLoopState == BootScript.MusicLoopState.FadeOutPending) ? 0f : 1f);
		return false;
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00010C8E File Offset: 0x0000EE8E
	public bool IsSynchronizeTitleScreenMusicPending(out MusicPreset hMusicPreset, out float fPlaybackTimeStamp)
	{
		if (this.m_bSynchronizeTitleScreenMusicPending)
		{
			hMusicPreset = this.titleScreenMusic;
			fPlaybackTimeStamp = this.m_fSynchronizeTitleScreenMusicTimeStamp;
			this.m_bSynchronizeTitleScreenMusicPending = false;
			return true;
		}
		hMusicPreset = null;
		fPlaybackTimeStamp = 0f;
		return false;
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00010CBC File Offset: 0x0000EEBC
	private void GotoState(BootScript.BootState nState)
	{
		switch (nState)
		{
		case BootScript.BootState.Init:
		{
			BootScript.l_bIsBootComplete = false;
			BootScript.l_bUseIngameMainMenu = true;
			SGGameEffectHandler.Instance.Init();
			SGGameProfile gameProfile = SGFW.GameProfile;
			gameProfile.Load();
			SGFW.TextHandler.SetLanguage(gameProfile.GetLanguage());
			break;
		}
		case BootScript.BootState.Preload:
			this.m_fPreloadStateTime = 0f;
			this.m_nPreloadState = BootScript.PreloadState.AnimFadeIn;
			break;
		case BootScript.BootState.LogoTrain:
			this.m_nLogoTrainIndex++;
			if (this.m_nLogoTrainIndex >= this.logoTrain.Count)
			{
				SGLevelManager levelManager = SGFW.LevelManager;
				this.bootRoot.SetActive(false);
				if (SGFW.DeviceSpecific.IsResolutionChanged())
				{
					SGFW.DeviceSpecific.TriggerResolutionChangeCallback();
				}
				SGFW.GameLogic.LevelLogic.OnBootComplete();
				if (levelManager.GetLoadingProgress() >= 0.9f)
				{
					this.GotoState(BootScript.BootState.LoadToIngameMenu_ActivateScene);
					return;
				}
				this.GotoState(BootScript.BootState.LoadToIngameMenu);
				return;
			}
			else
			{
				this.m_nRunningEffectHandle = SGGameEffectHandler.Instance.StartEffect(this.logoTrain[this.m_nLogoTrainIndex], SGGameEffectHandler.EffectLayerMask.Default, this.logoTrainTransform, false);
			}
			break;
		case BootScript.BootState.LevelManagerHandled:
			this.m_nLogoTrainIndex = -1;
			this.m_nLoadingEffectIndex = -1;
			BootScript.l_bIsBootComplete = true;
			break;
		}
		this.m_fStateTime = 0f;
		this.m_nBootState = nState;
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00010DFB File Offset: 0x0000EFFB
	private void Start()
	{
		SGFW.GameInput.Init();
		if (BootScript.l_bLoadedFromScene)
		{
			SGFW.LevelManager.InitStateFromCurrent();
			SceneManager.SetActiveScene(base.gameObject.scene);
		}
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00010E2C File Offset: 0x0000F02C
	private void OnEnable()
	{
		SGLevelManager.OnLevelLoaded = (Action<string>)Delegate.Combine(SGLevelManager.OnLevelLoaded, new Action<string>(this.OnLevelLoaded));
		SGLevelManager.OnLevelUnloaded = (Action<string>)Delegate.Combine(SGLevelManager.OnLevelUnloaded, new Action<string>(this.OnLeveUnloaded));
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00010E7C File Offset: 0x0000F07C
	private void OnDisable()
	{
		SGLevelManager.OnLevelUnloaded = (Action<string>)Delegate.Remove(SGLevelManager.OnLevelUnloaded, new Action<string>(this.OnLeveUnloaded));
		SGLevelManager.OnLevelLoaded = (Action<string>)Delegate.Remove(SGLevelManager.OnLevelLoaded, new Action<string>(this.OnLevelLoaded));
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00010ECC File Offset: 0x0000F0CC
	private void Update()
	{
		SGLevelManager levelManager = SGFW.LevelManager;
		SGPlatformServices.Instance.Update();
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float fStateTime = this.m_fStateTime;
		this.m_fStateTime += unscaledDeltaTime;
		switch (this.m_nBootState)
		{
		case BootScript.BootState.Init:
		{
			int num = this.m_nBootFreezeFrames - 1;
			this.m_nBootFreezeFrames = num;
			if (num < 0)
			{
				this.GotoState(BootScript.BootState.Preload);
			}
			break;
		}
		case BootScript.BootState.Preload:
		{
			SGGameEffectHandler instance = SGGameEffectHandler.Instance;
			float num2 = 0f;
			float fPreloadStateTime = this.m_fPreloadStateTime;
			if (this.m_nPreloadState >= BootScript.PreloadState.AnimFadeOut)
			{
				this.m_fPreloadStateTime += Mathf.Min(unscaledDeltaTime, 0.016666668f);
			}
			else
			{
				this.m_fPreloadStateTime += unscaledDeltaTime;
			}
			switch (this.m_nPreloadState)
			{
			case BootScript.PreloadState.AnimFadeIn:
				num2 = this.m_fPreloadStateTime / Mathf.Max(this.loadingAnimationFadeInOut, this.preloadLoopSoundFadeIn);
				if (this.m_hPreloadLoopSound != null)
				{
					this.m_hPreloadLoopSound.volume = this.preloadLoopSoundVolume * Mathf.Clamp01(num2 / 0.9f);
				}
				if (num2 > 1f)
				{
					num2 = 1f;
					Application.backgroundLoadingPriority = ThreadPriority.High;
					levelManager.SetAllowSceneActivation(false);
					this.LoadNextScene(false);
					this.m_fPreloadStateTime = 0f;
					this.m_nPreloadState = BootScript.PreloadState.AwaitLoading;
				}
				break;
			case BootScript.PreloadState.AwaitLoading:
				num2 = 1f;
				if (levelManager.GetLoadingProgress() >= 0.9f)
				{
					this.m_fPreloadStateTime = 0f;
					this.m_nPreloadState = BootScript.PreloadState.AnimFadeOut;
					Application.backgroundLoadingPriority = ThreadPriority.Normal;
				}
				break;
			case BootScript.PreloadState.AnimFadeOut:
				num2 = 1f - Mathf.Clamp01(this.m_fPreloadStateTime / this.loadingAnimationFadeInOut);
				if (fPreloadStateTime > this.loadingAnimationFadeInOut)
				{
					instance.StopEffect(this.m_nRunningEffectHandle);
				}
				if (!instance.IsEffectRunning(this.m_nRunningEffectHandle))
				{
					levelManager.SetAllowSceneActivation(true);
					if (SGGameLogic.FRAMECOUNT > 0)
					{
						this.m_hBootAudioListener.enabled = false;
						this.m_fPreloadStateTime = 0f;
						this.m_nPreloadState = BootScript.PreloadState.LoadingComplete;
					}
				}
				break;
			case BootScript.PreloadState.LoadingComplete:
				if (this.m_fPreloadStateTime > 0.7f)
				{
					this.GotoState(BootScript.BootState.LogoTrain);
				}
				break;
			}
			if (this.m_nPreloadState < BootScript.PreloadState.LoadingComplete)
			{
				instance.OnUpdate(unscaledDeltaTime);
				if (!instance.IsEffectRunning(this.m_nRunningEffectHandle))
				{
					int num = this.m_nLoadingEffectIndex + 1;
					this.m_nLoadingEffectIndex = num;
					if (num >= this.loadingAnimations.Count)
					{
						this.m_nLoadingEffectIndex = 0;
					}
					if (this.m_nLoadingEffectIndex < this.loadingAnimations.Count)
					{
						this.m_nRunningEffectHandle = instance.StartEffect(this.loadingAnimations[this.m_nLoadingEffectIndex], SGGameEffectHandler.EffectLayerMask.Default, this.loadingAnimationTransform, false);
					}
				}
				instance.SetAlphaScaler(this.m_nRunningEffectHandle, num2);
			}
			break;
		}
		case BootScript.BootState.LogoTrain:
		{
			if (this.m_bTitleScreenBootPlayPending && this.m_nLogoTrainIndex == 0 && this.m_fPreloadStateTime > 0.1f)
			{
				this.m_bTitleScreenBootPlayPending = false;
				this.m_hTitleScreenMusicLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Menu, false);
				this.m_hTitleScreenMusicLoop.PlayDedicated(0f, 0f);
			}
			SGGameEffectHandler instance2 = SGGameEffectHandler.Instance;
			instance2.OnUpdate(unscaledDeltaTime);
			if (!instance2.IsEffectRunning(this.m_nRunningEffectHandle))
			{
				this.GotoState(BootScript.BootState.LogoTrain);
			}
			break;
		}
		case BootScript.BootState.LevelManagerHandled:
			if (levelManager.GetState() == SGLevelManager.State.InLevel)
			{
				switch (this.m_nTitleScreenMusicLoopState)
				{
				case BootScript.MusicLoopState.None:
				{
					float num3 = Mathf.Min(unscaledDeltaTime, 0.016666668f);
					if (!this.m_hTitleScreenMusicLoop.HasDedicatedInstance() && this.m_bReturnToTitleScreenPlayPending)
					{
						this.m_fTitleScreenMusicReturnToTitleScreenDelay -= num3;
						if (this.m_fTitleScreenMusicReturnToTitleScreenDelay < 0f)
						{
							this.m_bReturnToTitleScreenPlayPending = false;
							this.m_hTitleScreenMusicLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Menu, false);
							this.m_hTitleScreenMusicLoop.PlayDedicated(this.returnToTitleScreenFadeIn, this.returnToTitleScreenPlaybackOffset);
						}
					}
					break;
				}
				case BootScript.MusicLoopState.FadeOutPending:
					if (!SGFW.GameLogic.LevelLogic.IsInMenu())
					{
						this.m_nTitleScreenMusicLoopState = BootScript.MusicLoopState.FadeOutInProgress;
					}
					break;
				case BootScript.MusicLoopState.FadeOutInProgress:
					if (SGFW.GameLogic.LevelLogic.IsContemplateInProgress() || SGFW.GameLogic.LevelLogic.IsInIngameMenu())
					{
						this.m_hTitleScreenMusicLoop.SetVolume(0f);
					}
					else
					{
						this.m_fTitleScreenMusicLoopFadeOutTimer += unscaledDeltaTime;
						float num4 = Mathf.Clamp01(this.m_fTitleScreenMusicLoopFadeOutTimer / Mathf.Max(this.m_fTitleScreenMusicLoopFadeOutDuration, Mathf.Epsilon));
						float num5 = this.m_hTitleScreenMusicLoopFadeOutCurve.Evaluate(num4);
						this.m_hTitleScreenMusicLoop.SetVolume(num5);
					}
					if (this.m_fTitleScreenMusicLoopFadeOutTimer > this.m_fTitleScreenMusicLoopFadeOutDuration)
					{
						this.m_hTitleScreenMusicLoop.Stop(true, 0f, true);
						this.m_nTitleScreenMusicLoopState = BootScript.MusicLoopState.FadeOutComplete;
					}
					break;
				}
			}
			break;
		case BootScript.BootState.LoadToIngameMenu:
			if (levelManager.GetLoadingProgress() >= 0.9f && this.m_fStateTime >= this.loadingAnimationFadeInOut)
			{
				this.GotoState(BootScript.BootState.LoadToIngameMenu_ActivateScene);
			}
			else
			{
				SGGameEffectHandler instance3 = SGGameEffectHandler.Instance;
				instance3.OnUpdate(unscaledDeltaTime);
				if (!instance3.IsEffectRunning(this.m_nRunningEffectHandle))
				{
					int num = this.m_nLoadingEffectIndex + 1;
					this.m_nLoadingEffectIndex = num;
					if (num >= this.loadingAnimations.Count)
					{
						this.m_nLoadingEffectIndex = 0;
					}
					if (this.m_nLoadingEffectIndex < this.loadingAnimations.Count)
					{
						this.m_nRunningEffectHandle = instance3.StartEffect(this.loadingAnimations[this.m_nLoadingEffectIndex], SGGameEffectHandler.EffectLayerMask.Default, this.loadingAnimationTransform, false);
					}
				}
				float num6 = Mathf.Clamp01(this.m_fStateTime / this.loadingAnimationFadeInOut);
				instance3.SetAlphaScaler(this.m_nRunningEffectHandle, num6);
			}
			break;
		case BootScript.BootState.LoadToIngameMenu_ActivateScene:
		{
			SGGameEffectHandler instance4 = SGGameEffectHandler.Instance;
			instance4.OnUpdate(unscaledDeltaTime);
			float num7 = 1f - Mathf.Clamp01(this.m_fStateTime / this.loadingAnimationFadeInOut);
			instance4.SetAlphaScaler(this.m_nRunningEffectHandle, num7);
			if (fStateTime > this.loadingAnimationFadeInOut)
			{
				instance4.StopEffect(this.m_nRunningEffectHandle);
			}
			if (!instance4.IsEffectRunning(this.m_nRunningEffectHandle))
			{
				this.GotoState(BootScript.BootState.LevelManagerHandled);
				this.m_hBootAudioListener.enabled = false;
				levelManager.SetAllowSceneActivation(true);
			}
			break;
		}
		}
		if (this.m_nPreloadState == BootScript.PreloadState.LoadingComplete && this.m_fPreloadStateTime > 0.7f && this.m_hPreloadLoopSound != null && this.m_hPreloadLoopSound.enabled)
		{
			float num8 = this.m_hPreloadLoopSound.volume;
			float num9 = unscaledDeltaTime / Mathf.Max(Mathf.Epsilon, this.preloadLoopSoundFadeOut) * this.preloadLoopSoundVolume;
			num8 -= Mathf.Min(num9, 0.01f * this.preloadLoopSoundVolume);
			if (num8 < 0f)
			{
				this.m_hPreloadLoopSound.volume = 0f;
				this.m_hPreloadLoopSound.enabled = false;
				return;
			}
			this.m_hPreloadLoopSound.volume = num8;
		}
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00011568 File Offset: 0x0000F768
	private void LateUpdate()
	{
		BootScript.BootState nBootState = this.m_nBootState;
		BootScreenPositionLocator bootScreenPositionLocator;
		if ((nBootState == BootScript.BootState.Preload || nBootState - BootScript.BootState.LoadToIngameMenu <= 1) && this.bootCamera != null && this.loadingAnimationTransform != null && this.loadingAnimationTransform.TryGetComponent<BootScreenPositionLocator>(out bootScreenPositionLocator))
		{
			bootScreenPositionLocator.transform.position = bootScreenPositionLocator.GetPosition(this.bootCamera);
		}
	}

	// Token: 0x060001DE RID: 478 RVA: 0x000115C8 File Offset: 0x0000F7C8
	private void LoadNextScene(bool bQueue)
	{
		SGLevelManager levelManager = SGFW.LevelManager;
		int num = SceneManager.GetSceneAt(SceneManager.sceneCount - 1).buildIndex;
		int i = 0;
		int sceneCount = SceneManager.sceneCount;
		while (i < sceneCount)
		{
			num = Mathf.Max(SceneManager.GetSceneAt(i).buildIndex, num);
			i++;
		}
		int num2 = num + 1;
		if (num2 >= SceneManager.sceneCountInBuildSettings)
		{
			if (levelManager.GetState() != SGLevelManager.State.WaitingForLoad)
			{
				levelManager.StartUnloadCurrentLevel();
				return;
			}
		}
		else
		{
			if (bQueue)
			{
				levelManager.QueueLoadNextLevel(num2);
				return;
			}
			levelManager.StartLoadLevel(num2);
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0001164F File Offset: 0x0000F84F
	private void OnApplicationQuit()
	{
		SGPlatformServices.Instance.Destroy();
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0001165B File Offset: 0x0000F85B
	private void OnGUI()
	{
		if (this.m_nBootState == BootScript.BootState.Init)
		{
			GUI.Label(new Rect(-200f, -200f, 0f, 0f), "ABCD");
		}
	}

	// Token: 0x04000472 RID: 1138
	private static BootScript l_hInstance;

	// Token: 0x04000473 RID: 1139
	public Camera bootCamera;

	// Token: 0x04000474 RID: 1140
	public GameObject bootRoot;

	// Token: 0x04000475 RID: 1141
	[Space(10f)]
	public float preloadLoopSoundVolume = 0.4f;

	// Token: 0x04000476 RID: 1142
	public float preloadLoopSoundFadeIn = 1f;

	// Token: 0x04000477 RID: 1143
	public float preloadLoopSoundFadeOut = 3f;

	// Token: 0x04000478 RID: 1144
	[Header("Logo Train")]
	public Transform logoTrainTransform;

	// Token: 0x04000479 RID: 1145
	public List<SGGameEffect3D> logoTrain = new List<SGGameEffect3D>();

	// Token: 0x0400047A RID: 1146
	[Header("Loading Animation")]
	public float loadingAnimationFadeInOut = 0.5f;

	// Token: 0x0400047B RID: 1147
	public Transform loadingAnimationTransform;

	// Token: 0x0400047C RID: 1148
	public List<SGGameEffect3D> loadingAnimations = new List<SGGameEffect3D>();

	// Token: 0x0400047D RID: 1149
	public static bool l_bIsBootComplete;

	// Token: 0x0400047E RID: 1150
	public static bool l_bLoadedFromScene;

	// Token: 0x0400047F RID: 1151
	public static bool l_bUseIngameMainMenu;

	// Token: 0x04000480 RID: 1152
	[Space(10f)]
	public SGAudioSettings defaultAudioSettings;

	// Token: 0x04000481 RID: 1153
	[Space(10f)]
	public MusicPreset titleScreenMusic;

	// Token: 0x04000482 RID: 1154
	public float returnToTitleScreenFadeIn = 0.2f;

	// Token: 0x04000483 RID: 1155
	public float returnToTitleScreenPlaybackOffset = 9.5f;

	// Token: 0x04000484 RID: 1156
	[Space(10f)]
	public float newGameFadeOut = 20f;

	// Token: 0x04000485 RID: 1157
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve newGameFadeOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000486 RID: 1158
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve newGameSubTrackFadeInCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000487 RID: 1159
	[Space(10f)]
	public float continueSaveFadeOut = 5f;

	// Token: 0x04000488 RID: 1160
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve continueSaveFadeOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04000489 RID: 1161
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve continueSaveSubTrackFadeInCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x0400048A RID: 1162
	private float m_fStateTime;

	// Token: 0x0400048B RID: 1163
	private int m_nLogoTrainIndex = -1;

	// Token: 0x0400048C RID: 1164
	private int m_nLoadingEffectIndex = -1;

	// Token: 0x0400048D RID: 1165
	private uint m_nRunningEffectHandle;

	// Token: 0x0400048E RID: 1166
	private float m_fTitleScreenMusicLoopFadeOutTimer;

	// Token: 0x0400048F RID: 1167
	private float m_fTitleScreenMusicLoopFadeOutDuration;

	// Token: 0x04000490 RID: 1168
	private AnimationCurve m_hTitleScreenMusicLoopFadeOutCurve;

	// Token: 0x04000491 RID: 1169
	private AnimationCurve m_hIngameSubtrackChannelFadeInCurve;

	// Token: 0x04000492 RID: 1170
	private BootScript.MusicLoopState m_nTitleScreenMusicLoopState = BootScript.MusicLoopState.None;

	// Token: 0x04000493 RID: 1171
	private bool m_bSynchronizeTitleScreenMusicPending;

	// Token: 0x04000494 RID: 1172
	private float m_fSynchronizeTitleScreenMusicTimeStamp = -1f;

	// Token: 0x04000495 RID: 1173
	private AudioSource m_hPreloadLoopSound;

	// Token: 0x04000496 RID: 1174
	private AudioListener m_hBootAudioListener;

	// Token: 0x04000497 RID: 1175
	private bool m_bTitleScreenBootPlayPending = true;

	// Token: 0x04000498 RID: 1176
	private bool m_bReturnToTitleScreenPlayPending;

	// Token: 0x04000499 RID: 1177
	private float m_fTitleScreenMusicReturnToTitleScreenDelay;

	// Token: 0x0400049A RID: 1178
	private SGScriptAudio m_hTitleScreenMusicLoop = new SGScriptAudio();

	// Token: 0x0400049B RID: 1179
	private SGPlatform m_hPlatform;

	// Token: 0x0400049C RID: 1180
	private BootScript.BootState m_nBootState;

	// Token: 0x0400049D RID: 1181
	private int m_nBootFreezeFrames = 5;

	// Token: 0x0400049E RID: 1182
	private float m_fPreloadStateTime;

	// Token: 0x0400049F RID: 1183
	private BootScript.PreloadState m_nPreloadState;

	// Token: 0x0200020A RID: 522
	private enum MusicLoopState
	{
		// Token: 0x0400203A RID: 8250
		None = -1,
		// Token: 0x0400203B RID: 8251
		FadeOutPending,
		// Token: 0x0400203C RID: 8252
		FadeOutInProgress,
		// Token: 0x0400203D RID: 8253
		FadeOutComplete
	}

	// Token: 0x0200020B RID: 523
	public enum BootState
	{
		// Token: 0x0400203F RID: 8255
		Init,
		// Token: 0x04002040 RID: 8256
		Preload,
		// Token: 0x04002041 RID: 8257
		LogoTrain,
		// Token: 0x04002042 RID: 8258
		LevelManagerHandled,
		// Token: 0x04002043 RID: 8259
		LoadToIngameMenu,
		// Token: 0x04002044 RID: 8260
		LoadToIngameMenu_ActivateScene
	}

	// Token: 0x0200020C RID: 524
	public enum PreloadState
	{
		// Token: 0x04002046 RID: 8262
		AnimFadeIn,
		// Token: 0x04002047 RID: 8263
		AwaitLoading,
		// Token: 0x04002048 RID: 8264
		AnimFadeOut,
		// Token: 0x04002049 RID: 8265
		LoadingComplete
	}
}
