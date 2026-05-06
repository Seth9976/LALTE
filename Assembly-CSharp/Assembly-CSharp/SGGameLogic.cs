using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class SGGameLogic : MonoBehaviour
{
	// Token: 0x17000027 RID: 39
	// (get) Token: 0x06000352 RID: 850 RVA: 0x000160AC File Offset: 0x000142AC
	// (set) Token: 0x06000353 RID: 851 RVA: 0x000160B4 File Offset: 0x000142B4
	public FuzzyLogic LevelLogic
	{
		get
		{
			return this.m_hLevelLogic;
		}
		private set
		{
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x06000354 RID: 852 RVA: 0x000160B6 File Offset: 0x000142B6
	// (set) Token: 0x06000355 RID: 853 RVA: 0x000160BE File Offset: 0x000142BE
	public SaveGameObjectLookup LevelObjectReferenceLookup
	{
		get
		{
			return this.m_hLevelObjectReferenceLookup;
		}
		private set
		{
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000356 RID: 854 RVA: 0x000160C0 File Offset: 0x000142C0
	// (set) Token: 0x06000357 RID: 855 RVA: 0x000160C7 File Offset: 0x000142C7
	public static int FRAMECOUNT { get; private set; }

	// Token: 0x06000358 RID: 856 RVA: 0x000160CF File Offset: 0x000142CF
	public bool IsLoadedAndInitialized()
	{
		return this.m_bIsLoadedAndInitialized;
	}

	// Token: 0x06000359 RID: 857 RVA: 0x000160D7 File Offset: 0x000142D7
	public void OnUnload()
	{
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.OnUnload();
		}
		this.m_hLevelLogic = null;
		this.m_hLevelObjectReferenceLookup = null;
		this.m_bIsLoadedAndInitialized = false;
		FuzzyGameState.OnUnload();
	}

	// Token: 0x0600035A RID: 858 RVA: 0x00016106 File Offset: 0x00014306
	public static void SetLoadGameOnInit(int nSaveSlot)
	{
		SGGameLogic.l_nLoadGameSlotOnInit = nSaveSlot;
	}

	// Token: 0x0600035B RID: 859 RVA: 0x00016110 File Offset: 0x00014310
	public void Init()
	{
		SGGameLogic.FRAMECOUNT = 0;
		this.m_hPlatform = SGPlatform.Instance;
		SGScopedTempList<List<string>>.EnsureCacheSize(4);
		SGScopedTempList<List<int>>.EnsureCacheSize(4);
		SGScopedTempList<List<long>>.EnsureCacheSize(4);
		SGHelpers.Rendering.Init();
		if (SGGameLogic.l_nLoadGameSlotOnInit != -1)
		{
			this.SetLoadPending(SGGameLogic.l_nLoadGameSlotOnInit, SGGameLogic.LoadGameType.IngameLoad);
			SGGameLogic.l_nLoadGameSlotOnInit = -1;
		}
		SGTextHandler textHandler = SGFW.TextHandler;
		if (!textHandler.HasLocalizationSet())
		{
			textHandler.SetLanguage(SGTextHandler.GetSystemLanguage());
		}
		base.useGUILayout = false;
		this.m_hLevelConfig = global::UnityEngine.Object.FindObjectOfType<LevelConfig>();
		this.m_hLevelObjectReferenceLookup = global::UnityEngine.Object.FindObjectOfType<SaveGameObjectLookup>();
		SGFW.GameAudio.Init();
		SGFW.GameInput.Init();
		this.m_hLevelLogic = new FuzzyLogic();
		this.m_hLevelLogic.Init(this.m_hLevelConfig, this.m_hLevelConfig.gameObject.scene, this.m_hLevelObjectReferenceLookup);
		this.m_bIsLoadedAndInitialized = true;
		base.enabled = true;
	}

	// Token: 0x0600035C RID: 860 RVA: 0x000161E9 File Offset: 0x000143E9
	public SGGameLogic.LoadSaveState GetLoadSaveState()
	{
		return this.m_nLoadSaveState;
	}

	// Token: 0x0600035D RID: 861 RVA: 0x000161F1 File Offset: 0x000143F1
	public int GetLoadingSaveGameSlot()
	{
		return this.m_nSelectedSaveGameSlot;
	}

	// Token: 0x0600035E RID: 862 RVA: 0x000161F9 File Offset: 0x000143F9
	public void CancelLoad()
	{
		this.m_nLoadGameType = SGGameLogic.LoadGameType.IngameLoad;
		this.m_nLoadSaveState = SGGameLogic.LoadSaveState.Idle;
		this.m_nSelectedSaveGameSlot = -1;
	}

	// Token: 0x0600035F RID: 863 RVA: 0x00016210 File Offset: 0x00014410
	public void SetLoadPending(int nSlot = 0, SGGameLogic.LoadGameType nLoadGameType = SGGameLogic.LoadGameType.IngameLoad)
	{
		this.m_nLoadSaveState = SGGameLogic.LoadSaveState.LoadPending;
		this.m_nLoadGameType = nLoadGameType;
		this.m_nSelectedSaveGameSlot = nSlot;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00016227 File Offset: 0x00014427
	public SGGameLogic.LoadGameType GetLoadGameType()
	{
		return this.m_nLoadGameType;
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0001622F File Offset: 0x0001442F
	public void RequestNewGame()
	{
		this.m_nLoadSaveState = SGGameLogic.LoadSaveState.NewGamePending;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00016238 File Offset: 0x00014438
	public void RequestMainMenu()
	{
		this.m_hLevelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.EXIT_TO_MENU);
		SGFW.GameLogic.LevelLogic.EnforceGameOver();
	}

	// Token: 0x06000363 RID: 867 RVA: 0x00016255 File Offset: 0x00014455
	public void RequestSaveGame(int nSlot, string sSaveDescription)
	{
		this.m_nSaveGameDelay = 1;
		this.m_bSaveGameRequested = true;
		this.m_nSelectedSaveGameSlot = nSlot;
		this.m_sSaveGameDescription = sSaveDescription;
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000364 RID: 868 RVA: 0x00016273 File Offset: 0x00014473
	// (set) Token: 0x06000365 RID: 869 RVA: 0x0001627A File Offset: 0x0001447A
	public static float UNSCALED_DELTATIME { get; private set; }

	// Token: 0x06000366 RID: 870 RVA: 0x00016284 File Offset: 0x00014484
	private void UpdateTimeScale()
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (!this.m_bIsLoadedAndInitialized || loreleiSettings == null)
		{
			Time.timeScale = 1f;
			SGGameLogic.UNSCALED_DELTATIME = Time.deltaTime;
			return;
		}
		Time.timeScale = Mathf.Max(1f, 1E-06f);
		SGGameLogic.UNSCALED_DELTATIME = Mathf.Min(Time.deltaTime / Time.timeScale, Time.maximumDeltaTime);
	}

	// Token: 0x06000367 RID: 871 RVA: 0x000162EC File Offset: 0x000144EC
	public void Update()
	{
		SGPlatformServices instance = SGPlatformServices.Instance;
		instance.Update();
		SGFW.GameInput.SetInputEnabled(!instance.IsPlatformOverlayVisible());
		this.UpdateTimeScale();
		float deltaTime = Time.deltaTime;
		float num = Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
		if (this.m_fUnscaledSmoothDeltaTime == 0f)
		{
			this.m_fUnscaledSmoothDeltaTime = num;
		}
		this.m_fUnscaledSmoothDeltaTime = 0.2f * num + 0.8f * this.m_fUnscaledSmoothDeltaTime;
		this.UpdateSaveState();
		if (!Physics.autoSimulation)
		{
			Physics.Simulate(deltaTime);
		}
		if (this.m_hPlatform != null)
		{
			this.m_hPlatform.OnUpdate();
		}
		SGFW.GameProfile.Update();
		SGFW.GameAudio.OnUpdate();
		SGFW.GameInput.OnUpdate(deltaTime, deltaTime);
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.OnUpdate(deltaTime);
			if (this.m_nLoadSaveState == SGGameLogic.LoadSaveState.NewGamePending || this.m_nLoadSaveState == SGGameLogic.LoadSaveState.LoadPending)
			{
				this.UpdateSaveState();
			}
		}
	}

	// Token: 0x06000368 RID: 872 RVA: 0x000163DC File Offset: 0x000145DC
	public void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		float num = this.m_fUnscaledSmoothDeltaTime * Time.timeScale;
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.OnLateUpdate(deltaTime, num);
		}
		InteractFlagResponder.FlushPendingAnimatorChanges();
		SGFW.GameAudio.ApplyMixerValues();
		if (this.m_bSaveGameRequested)
		{
			int num2 = this.m_nSaveGameDelay - 1;
			this.m_nSaveGameDelay = num2;
			if (num2 < 0)
			{
				this.m_bSaveGameRequested = false;
				SaveHandler.Instance.SaveState(this.m_nSelectedSaveGameSlot, this.m_sSaveGameDescription);
				this.m_nSelectedSaveGameSlot = 0;
			}
		}
		SGFW.CheckDebugKeyPress();
		SGFW.CheckToggleOnScreenDebug();
		SGFW.CheckToggleOnScreenOverlay();
		SGGameLogic.FRAMECOUNT++;
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0001647B File Offset: 0x0001467B
	public void OnGUI()
	{
		this.OnGUI_SaveReset();
	}

	// Token: 0x0600036A RID: 874 RVA: 0x00016484 File Offset: 0x00014684
	private void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.GlobalOnCameraPreCull));
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.GlobalOnCameraPreRender));
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(this.GlobalOnCameraPostRender));
	}

	// Token: 0x0600036B RID: 875 RVA: 0x000164F4 File Offset: 0x000146F4
	private void OnDisable()
	{
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(this.GlobalOnCameraPostRender));
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.GlobalOnCameraPreRender));
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.GlobalOnCameraPreCull));
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00016561 File Offset: 0x00014761
	private void GlobalOnCameraPreRender(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.SetupCameraBasedEffects(hCamera);
		}
	}

	// Token: 0x0600036D RID: 877 RVA: 0x00016585 File Offset: 0x00014785
	private void GlobalOnCameraPreCull(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.Camera_OnPreCull(hCamera);
		}
	}

	// Token: 0x0600036E RID: 878 RVA: 0x000165A9 File Offset: 0x000147A9
	private void GlobalOnCameraPostRender(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.ClearCameraBasedEffects(hCamera);
		}
	}

	// Token: 0x0600036F RID: 879 RVA: 0x000165CD File Offset: 0x000147CD
	public void StartPreCullJobs(Camera hCamera)
	{
		if (this.m_hLevelLogic != null)
		{
			this.m_hLevelLogic.StartPreCullJobs(hCamera);
		}
	}

	// Token: 0x06000370 RID: 880 RVA: 0x000165E4 File Offset: 0x000147E4
	private void UpdateSaveState()
	{
		if (SGFW.LevelManager.GetState() != SGLevelManager.State.InLevel)
		{
			return;
		}
		if (this.m_nLoadSaveState == SGGameLogic.LoadSaveState.LoadPending || this.m_nLoadSaveState == SGGameLogic.LoadSaveState.ResetSavePending || this.m_nLoadSaveState == SGGameLogic.LoadSaveState.NewGamePending)
		{
			if (this.m_nLoadSaveState != SGGameLogic.LoadSaveState.NewGamePending)
			{
				SGGameProfile gameProfile = SGFW.GameProfile;
				SaveSlotsComponent saveSlotsComponent;
				if (gameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent) && saveSlotsComponent.GetSaveSlotCount() > 0 && this.m_nSelectedSaveGameSlot < saveSlotsComponent.GetSaveSlotCount())
				{
					if (this.m_nLoadSaveState == SGGameLogic.LoadSaveState.ResetSavePending)
					{
						saveSlotsComponent.Reset();
						gameProfile.Save();
					}
					else if (this.m_nLoadSaveState == SGGameLogic.LoadSaveState.LoadPending)
					{
						SaveSlotsComponent.SaveSlot saveSlot = saveSlotsComponent.GetSaveSlot(this.m_nSelectedSaveGameSlot);
						if (saveSlot.m_nDateTimeTicks == 0L)
						{
							SGFW.GameLogic.LevelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.LOAD_EMPTY);
						}
						else
						{
							SaveHandler.Instance.LoadStateFromSaveSlot(saveSlot);
						}
					}
				}
			}
			if (this.m_nLoadSaveState == SGGameLogic.LoadSaveState.ResetSavePending)
			{
				SaveHandler.Instance.Clear();
				this.m_nLoadSaveState = SGGameLogic.LoadSaveState.SaveHasBeenReset;
				SGFW.GameLogic.LevelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.DEBUG_SAVERESET);
				this.m_nLoadGameType = SGGameLogic.LoadGameType.IngameLoad;
			}
			else if (this.m_nLoadSaveState == SGGameLogic.LoadSaveState.NewGamePending)
			{
				SaveHandler.Instance.Clear();
				this.m_nLoadSaveState = SGGameLogic.LoadSaveState.Idle;
				SGFW.GameLogic.LevelLogic.RequestGameOver(FuzzyLogic.GAMEOVERSCENARIO.NEW_GAME);
				SGFW.GameLogic.LevelLogic.EnforceGameOver();
				this.m_nLoadGameType = SGGameLogic.LoadGameType.IngameLoad;
			}
			else
			{
				this.m_nLoadSaveState = SGGameLogic.LoadSaveState.Idle;
				this.m_nLoadGameType = SGGameLogic.LoadGameType.IngameLoad;
			}
			this.m_nSelectedSaveGameSlot = 0;
		}
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0001672A File Offset: 0x0001492A
	private void OnGUI_SaveReset()
	{
	}

	// Token: 0x04000547 RID: 1351
	private FuzzyLogic m_hLevelLogic;

	// Token: 0x04000548 RID: 1352
	private LevelConfig m_hLevelConfig;

	// Token: 0x04000549 RID: 1353
	private SaveGameObjectLookup m_hLevelObjectReferenceLookup;

	// Token: 0x0400054A RID: 1354
	private SGPlatform m_hPlatform;

	// Token: 0x0400054B RID: 1355
	private bool m_bIsLoadedAndInitialized;

	// Token: 0x0400054C RID: 1356
	private static int l_nLoadGameSlotOnInit = -1;

	// Token: 0x0400054D RID: 1357
	private int m_nSaveGameDelay;

	// Token: 0x0400054E RID: 1358
	private bool m_bSaveGameRequested;

	// Token: 0x0400054F RID: 1359
	public const float TIMESCALE_ZERO = 1E-06f;

	// Token: 0x04000551 RID: 1361
	private float m_fUnscaledSmoothDeltaTime;

	// Token: 0x04000552 RID: 1362
	private SGGameLogic.LoadGameType m_nLoadGameType;

	// Token: 0x04000553 RID: 1363
	private SGGameLogic.LoadSaveState m_nLoadSaveState;

	// Token: 0x04000554 RID: 1364
	private int m_nSelectedSaveGameSlot;

	// Token: 0x04000555 RID: 1365
	private string m_sSaveGameDescription = string.Empty;

	// Token: 0x04000556 RID: 1366
	private float m_fResetTriggerTime = -1f;

	// Token: 0x02000233 RID: 563
	public enum LoadSaveState
	{
		// Token: 0x040020C1 RID: 8385
		Idle,
		// Token: 0x040020C2 RID: 8386
		LoadPending,
		// Token: 0x040020C3 RID: 8387
		ResetSavePending,
		// Token: 0x040020C4 RID: 8388
		SaveHasBeenReset,
		// Token: 0x040020C5 RID: 8389
		NewGamePending
	}

	// Token: 0x02000234 RID: 564
	public enum LoadGameType
	{
		// Token: 0x040020C7 RID: 8391
		IngameLoad,
		// Token: 0x040020C8 RID: 8392
		ContinueFromMenu
	}
}
