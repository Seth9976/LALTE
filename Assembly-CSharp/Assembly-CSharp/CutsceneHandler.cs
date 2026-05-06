using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000ED RID: 237
public class CutsceneHandler
{
	// Token: 0x06000B8B RID: 2955 RVA: 0x00053343 File Offset: 0x00051543
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterUICategories()
	{
		SGGameUI.RegisterCategory("Cutscene_");
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0005334F File Offset: 0x0005154F
	public static CutsceneHandler Instance
	{
		get
		{
			if (CutsceneHandler.l_hInstance == null)
			{
				CutsceneHandler.l_hInstance = new CutsceneHandler();
			}
			return CutsceneHandler.l_hInstance;
		}
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00053367 File Offset: 0x00051567
	private CutsceneHandler()
	{
		this.m_hRunningCutscene = new CutsceneHandler.RunningCutscene(this);
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x000533A7 File Offset: 0x000515A7
	public void RegisterCutsceneAsset(CutsceneAsset hAsset)
	{
		if (hAsset == null)
		{
			return;
		}
		if (this.m_bInitialized)
		{
			return;
		}
		this.m_hSceneAssets.AddUnique(hAsset);
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x000533CC File Offset: 0x000515CC
	public void RegisterCutsceneAssets(List<CutsceneAsset> hCutsceneAssets)
	{
		foreach (CutsceneAsset cutsceneAsset in hCutsceneAssets)
		{
			this.RegisterCutsceneAsset(cutsceneAsset);
		}
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x0005341C File Offset: 0x0005161C
	private CutsceneObject.ObjectRuntimeData GetRuntimeData(GameObject hPrefab, Dictionary<GameObject, int> hInstanceCountDictionary)
	{
		CutsceneHandler.CutsceneObjectCacheEntry cutsceneObjectCacheEntry;
		if (!this.m_hSceneInstances.TryGetValue(hPrefab, out cutsceneObjectCacheEntry))
		{
			cutsceneObjectCacheEntry = (this.m_hSceneInstances[hPrefab] = new CutsceneHandler.CutsceneObjectCacheEntry());
		}
		int i;
		if (!hInstanceCountDictionary.TryGetValue(hPrefab, out i))
		{
			i = (hInstanceCountDictionary[hPrefab] = 0);
		}
		else
		{
			i = (hInstanceCountDictionary[hPrefab] = i + 1);
		}
		List<CutsceneObject.ObjectRuntimeData> hInstances = cutsceneObjectCacheEntry.m_hInstances;
		while (i >= hInstances.Count)
		{
			hInstances.Add(new CutsceneObject.ObjectRuntimeData(this.m_hObjectsRoot.transform, hPrefab));
		}
		return hInstances[i];
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x000534A0 File Offset: 0x000516A0
	private void PreallocCameraZones(int nNumberOfZones)
	{
		while (this.m_hRoomCameraZones.Count < nNumberOfZones)
		{
			GameObject gameObject = new GameObject("zone " + this.m_hRoomCameraZones.Count.ToString());
			gameObject.transform.SetParent(this.m_hCameraZonesRoot.transform, false);
			RoomCameraZone roomCameraZone = gameObject.AddComponent<RoomCameraZone>();
			gameObject.SetActive(false);
			roomCameraZone.cameraPosition = Vector3.zero;
			this.m_hRoomCameraZones.Add(roomCameraZone);
		}
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x0005351C File Offset: 0x0005171C
	private void InitCutsceneRoots()
	{
		if (this.m_hCutsceneRoot == null)
		{
			this.m_hCutsceneRoot = new GameObject("cutscene_root");
			global::UnityEngine.Object.DontDestroyOnLoad(this.m_hCutsceneRoot);
			this.m_hCameraZonesRoot = new GameObject("camera_zones");
			this.m_hCameraZonesRoot.transform.SetParent(this.m_hCutsceneRoot.transform);
			this.m_hCutsceneInstancesRoot = new GameObject("cutscene_instances");
			this.m_hCutsceneInstancesRoot.transform.SetParent(this.m_hCutsceneRoot.transform);
			this.m_hObjectsRoot = new GameObject("object_instances");
			this.m_hObjectsRoot.transform.SetParent(this.m_hCutsceneRoot.transform);
			GameObject gameObject = new GameObject("running_cutscene_dummy");
			this.m_hPlayingCutsceneTransform = gameObject.transform;
			this.m_hPlayingCutsceneTransform.SetParent(this.m_hCutsceneRoot.transform);
			this.PreallocCameraZones(4);
		}
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x0005360C File Offset: 0x0005180C
	public void Init(SGGameUI hGameUI, Scene hScene)
	{
		this.m_hGameUI = hGameUI;
		this.m_hGameUI.SetCategoryVisible("Cutscene_", false);
		this.m_bUIVisible = false;
		this.m_hRunningCutscene.SetSubtitleElement(this.m_hGameUI.FindElementByName("Cutscene_Subtitle"));
		this.m_hDefaultCutsceneTransform = null;
		GameObject gameObject = GameObject.Find("EmptyNode_ForCutsceneTransforms");
		if (gameObject != null)
		{
			this.m_hDefaultCutsceneTransform = gameObject.transform;
		}
		Dictionary<GameObject, int> dictionary = new Dictionary<GameObject, int>(32);
		this.InitCutsceneRoots();
		CutsceneWrapper cutsceneWrapper = new CutsceneWrapper();
		foreach (CutsceneAsset cutsceneAsset in this.m_hSceneAssets)
		{
			cutsceneWrapper.Init(cutsceneAsset, null, -1);
			dictionary.Clear();
			this.InitCutsceneWrapper(cutsceneWrapper, dictionary);
		}
		this.m_bInitialized = true;
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x000536F0 File Offset: 0x000518F0
	private void InitCutsceneWrapper(CutsceneWrapper hCutsceneWrapper, Dictionary<GameObject, int> hInstanceCountDictionary)
	{
		hCutsceneWrapper.GetCutsceneAsset().InitRuntimeTextTags();
		this.InitCutsceneObjects(hCutsceneWrapper.GetCutsceneObjects(), hInstanceCountDictionary);
		this.InitCutsceneCameras(hCutsceneWrapper.GetCutsceneCameras(), hCutsceneWrapper);
		this.InitCutsceneClips(hCutsceneWrapper.GetCutsceneClips(), hCutsceneWrapper);
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00053724 File Offset: 0x00051924
	private void InitCutsceneObjects(List<CutsceneObject> hObjects, Dictionary<GameObject, int> hInstanceCountDictionary)
	{
		foreach (CutsceneObject cutsceneObject in hObjects)
		{
			if (cutsceneObject.prefab != null)
			{
				cutsceneObject.m_runtimeData = this.GetRuntimeData(cutsceneObject.prefab, hInstanceCountDictionary);
			}
		}
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x0005378C File Offset: 0x0005198C
	private void InitCutsceneCameras(List<CutsceneCamera> hCameras, CutsceneWrapper hCutsceneWrapper)
	{
		int count = hCameras.Count;
		this.PreallocCameraZones(count);
		for (int i = 0; i < count; i++)
		{
			CutsceneCamera cutsceneCamera = hCameras[i];
			cutsceneCamera.m_runtimeData.m_hCameraZone = this.m_hRoomCameraZones[i];
			CutsceneObject cutsceneObject;
			if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneCamera.lookAtObject, out cutsceneObject) && cutsceneObject.m_runtimeData.m_hInstance != null && !cutsceneObject.m_runtimeData.GetTransformReference(cutsceneCamera.lookAtObjectTransform, out cutsceneCamera.m_runtimeData.m_hLookAtTransform))
			{
				cutsceneCamera.m_runtimeData.m_hLookAtTransform = cutsceneObject.m_runtimeData.m_hInstance.transform;
			}
			CutsceneObject cutsceneObject2;
			if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneCamera.followObject, out cutsceneObject2) && cutsceneObject2.m_runtimeData.m_hInstance != null && !cutsceneObject2.m_runtimeData.GetTransformReference(cutsceneCamera.followObjectTransform, out cutsceneCamera.m_runtimeData.m_hFollowTransform))
			{
				cutsceneCamera.m_runtimeData.m_hFollowTransform = cutsceneObject2.m_runtimeData.m_hInstance.transform;
			}
		}
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x00053894 File Offset: 0x00051A94
	private void InitCutsceneClips(List<CutsceneClip> hClips, CutsceneWrapper hCutsceneWrapper)
	{
		foreach (CutsceneClip cutsceneClip in hClips)
		{
			foreach (CutsceneEvent cutsceneEvent in cutsceneClip.events)
			{
				cutsceneEvent.Init();
				switch (cutsceneEvent.type)
				{
				case CutsceneEventType.PlayAudio:
				{
					CutsceneObject cutsceneObject;
					if (cutsceneEvent.booleanParam && cutsceneEvent.HasFlag(CutsceneEvent.Flags.AudioHasObjectReferenceTarget) && hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent.objectName, out cutsceneObject))
					{
						CutsceneObject.ObjectRuntimeData runtimeData = cutsceneObject.m_runtimeData;
						if (runtimeData.m_hInstance != null)
						{
							cutsceneEvent.SetRuntimeTransform(runtimeData.m_hInstance.transform);
							Transform transform;
							if (runtimeData.GetTransformReference(cutsceneEvent.object2Name, out transform))
							{
								cutsceneEvent.SetRuntimeTransform(transform);
							}
						}
					}
					break;
				}
				case CutsceneEventType.PlayAnimation:
				case CutsceneEventType.ActivateObject:
				case CutsceneEventType.DeactivateObject:
				case CutsceneEventType.Translate:
				case CutsceneEventType.Rotate:
				case CutsceneEventType.Scale:
				{
					CutsceneObject cutsceneObject2;
					if (cutsceneEvent.HasFlag(CutsceneEvent.Flags.HasCameraTarget))
					{
						CutsceneCamera cutsceneCamera;
						if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(cutsceneEvent.objectName, out cutsceneCamera) && cutsceneCamera.m_runtimeData.m_hCameraZone != null)
						{
							cutsceneEvent.SetRuntimeTransform(cutsceneCamera.m_runtimeData.m_hCameraZone.transform);
						}
					}
					else if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent.objectName, out cutsceneObject2))
					{
						cutsceneEvent.SetRuntimeObject(cutsceneObject2.m_runtimeData.m_hInstance);
						cutsceneEvent.SetRuntimeAnimator(cutsceneObject2.m_runtimeData.m_hAnimator);
					}
					break;
				}
				case CutsceneEventType.ParentObject:
				case CutsceneEventType.UnparentObject:
				{
					CutsceneObject cutsceneObject3;
					if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent.objectName, out cutsceneObject3))
					{
						cutsceneEvent.SetRuntimeObject(cutsceneObject3.m_runtimeData.m_hInstance);
					}
					CutsceneObject cutsceneObject4;
					if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent.object2Name, out cutsceneObject4) && !cutsceneObject4.m_runtimeData.GetTransformReference(cutsceneEvent.text, out cutsceneEvent.m_hRuntimeOtherReferenceTransform))
					{
						cutsceneEvent.m_hRuntimeOtherReferenceTransform = null;
					}
					break;
				}
				case CutsceneEventType.ActivateObjectChild:
				case CutsceneEventType.DeactivateObjectChild:
				{
					CutsceneObject cutsceneObject5;
					if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent.objectName, out cutsceneObject5))
					{
						cutsceneEvent.SetRuntimeObject(cutsceneObject5.m_runtimeData.m_hInstance);
						if (!cutsceneObject5.m_runtimeData.GetTransformReference(cutsceneEvent.text, out cutsceneEvent.m_hRuntimeOtherReferenceTransform))
						{
							cutsceneEvent.m_hRuntimeOtherReferenceTransform = null;
						}
					}
					break;
				}
				case CutsceneEventType.CameraTransform:
				{
					CutsceneCamera cutsceneCamera2;
					if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(cutsceneEvent.objectName, out cutsceneCamera2) && cutsceneCamera2.m_runtimeData.m_hCameraZone != null)
					{
						cutsceneEvent.SetRuntimeTransform(cutsceneCamera2.m_runtimeData.m_hCameraZone.transform);
					}
					break;
				}
				case CutsceneEventType.UI:
				{
					UIElement uielement = SGFW.GameLogic.LevelLogic.GetLevelUI().FindElementByName(string.Format("Cutscene_{0}", cutsceneEvent.text));
					if (uielement != null)
					{
						cutsceneEvent.SetRuntimeObject(uielement.gameObject);
					}
					break;
				}
				}
			}
		}
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x00053BD4 File Offset: 0x00051DD4
	public static SGScriptAudio GetScriptAudioInstance(AudioPreset hAudioPreset)
	{
		SGScriptAudio instance = CutsceneHandler.l_hScriptAudioPool.GetInstance();
		instance.audioPreset = hAudioPreset;
		return instance;
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x00053BE7 File Offset: 0x00051DE7
	public static void StopScriptAudio(SGScriptAudio hScriptAudio, float fFadeOut)
	{
		hScriptAudio.Stop(true, fFadeOut, false);
		CutsceneHandler.l_hScriptAudioPool.ReturnInstance(hScriptAudio);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x00053BFD File Offset: 0x00051DFD
	public static void KeepAliveScriptAudio(SGScriptAudio hScriptAudio)
	{
		if (hScriptAudio.IsPlaying())
		{
			CutsceneHandler.l_hKeepAliveAudio.Add(hScriptAudio);
			return;
		}
		hScriptAudio.Clear();
		CutsceneHandler.l_hScriptAudioPool.ReturnInstance(hScriptAudio);
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00053C24 File Offset: 0x00051E24
	public static void UpdateKeepAliveScriptAudio()
	{
		for (int i = CutsceneHandler.l_hKeepAliveAudio.Count - 1; i >= 0; i--)
		{
			SGScriptAudio sgscriptAudio = CutsceneHandler.l_hKeepAliveAudio[i];
			if (!sgscriptAudio.IsPlaying())
			{
				sgscriptAudio.Clear();
				CutsceneHandler.l_hScriptAudioPool.ReturnInstance(sgscriptAudio);
				CutsceneHandler.l_hKeepAliveAudio.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x00053C78 File Offset: 0x00051E78
	public static void StopKeepAliveScriptAudio(float fFadeOut)
	{
		int i = 0;
		int count = CutsceneHandler.l_hKeepAliveAudio.Count;
		while (i < count)
		{
			CutsceneHandler.StopScriptAudio(CutsceneHandler.l_hKeepAliveAudio[i], fFadeOut);
			i++;
		}
		CutsceneHandler.l_hKeepAliveAudio.Clear();
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x00053CB8 File Offset: 0x00051EB8
	public uint StartCutscene(CutsceneAsset hCutscene, Vector3 vPosition, Quaternion qRotation, int nCameraVariation = -1, CutsceneHandler.StartCutsceneFlags nStartCutsceneFlags = CutsceneHandler.StartCutsceneFlags.None, Vector3? vMiniViewScreenWorldPos = null, int nClipIndex = -1, float fClipTime = -1f)
	{
		if (hCutscene == null)
		{
			return 0U;
		}
		if (vPosition == Vector3.zero && this.m_hDefaultCutsceneTransform != null)
		{
			vPosition = this.m_hDefaultCutsceneTransform.position;
		}
		if (nClipIndex == -1)
		{
			nClipIndex = hCutscene.GetStartClip();
		}
		if (fClipTime < 0f)
		{
			fClipTime = hCutscene.GetStartTime();
		}
		CutsceneHandler.RunningCutscene.CutsceneFlags cutsceneFlags = CutsceneHandler.RunningCutscene.CutsceneFlags.None;
		if (hCutscene.isBackgroundCutscene)
		{
			cutsceneFlags |= CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground;
		}
		if (hCutscene.isLoopingCutscene)
		{
			cutsceneFlags |= CutsceneHandler.RunningCutscene.CutsceneFlags.Loop;
		}
		if ((nStartCutsceneFlags & CutsceneHandler.StartCutsceneFlags.RunAsMiniView) != CutsceneHandler.StartCutsceneFlags.None)
		{
			cutsceneFlags |= (CutsceneHandler.RunningCutscene.CutsceneFlags)13;
		}
		if ((nStartCutsceneFlags & CutsceneHandler.StartCutsceneFlags.SkipEnabled) != CutsceneHandler.StartCutsceneFlags.None)
		{
			cutsceneFlags |= CutsceneHandler.RunningCutscene.CutsceneFlags.SkipEnabled;
		}
		if (this.IsForegroundCutsceneInProgress())
		{
			if ((cutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground) != CutsceneHandler.RunningCutscene.CutsceneFlags.None)
			{
				this.m_hQueuedCutsceneData.m_hCutscene = hCutscene;
				this.m_hQueuedCutsceneData.m_vPosition = vPosition;
				this.m_hQueuedCutsceneData.m_qRotation = qRotation;
				this.m_hQueuedCutsceneData.m_nStartCutsceneFlags = nStartCutsceneFlags;
				this.m_hQueuedCutsceneData.m_nCutsceneFlags = cutsceneFlags;
				this.m_hQueuedCutsceneData.m_nClipIndex = nClipIndex;
				this.m_hQueuedCutsceneData.m_fClipTime = fClipTime;
				this.m_hQueuedCutsceneData.m_nInitialStartClipIndex = nClipIndex;
				this.m_hQueuedCutsceneData.m_fInitialStartClipTime = fClipTime;
				this.m_hQueuedCutsceneData.m_nCameraVariation = nCameraVariation;
				if ((this.m_hQueuedCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) != CutsceneHandler.RunningCutscene.CutsceneFlags.None)
				{
					this.m_hQueuedCutsceneData.m_vMiniViewScreenWorldPos = vMiniViewScreenWorldPos;
				}
				else
				{
					this.m_hQueuedCutsceneData.m_vMiniViewScreenWorldPos = null;
				}
				CutsceneHandler.CachedStartCutsceneParams hQueuedCutsceneData = this.m_hQueuedCutsceneData;
				CutsceneHandler.RunningCutscene.RunningCutsceneData hRunningCutsceneData = this.m_hRunningCutscene.m_hRunningCutsceneData;
				uint num = hRunningCutsceneData.m_nNextHandle + 1U;
				hRunningCutsceneData.m_nNextHandle = num;
				hQueuedCutsceneData.m_nHandle = num;
				return this.m_hQueuedCutsceneData.m_nHandle;
			}
		}
		else if (this.IsBackgroundCutsceneInProgress())
		{
			if ((cutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground) == CutsceneHandler.RunningCutscene.CutsceneFlags.None)
			{
				if (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
				{
					this.m_hQueuedCutsceneData.m_vPosition = this.m_hPlayingCutsceneTransform.position;
					this.m_hQueuedCutsceneData.m_qRotation = this.m_hPlayingCutsceneTransform.rotation;
					this.m_hQueuedCutsceneData.m_nClipIndex = this.m_hRunningCutscene.GetClipIndex();
					this.m_hQueuedCutsceneData.m_fClipTime = this.m_hRunningCutscene.GetClipTime();
					this.m_hQueuedCutsceneData.m_nInitialStartClipIndex = this.m_hRunningCutscene.m_hRunningCutsceneData.m_nInitialStartClipIndex;
					this.m_hQueuedCutsceneData.m_fInitialStartClipTime = this.m_hRunningCutscene.m_hRunningCutsceneData.m_fInitialStartTime;
					this.m_hQueuedCutsceneData.m_nCameraVariation = this.m_hRunningCutscene.m_hRunningCutsceneData.m_nCameraVariation;
					if (this.m_hQueuedCutsceneData.m_hCutscene == null)
					{
						this.m_hQueuedCutsceneData.m_nCutsceneFlags = this.m_hRunningCutscene.m_nCutsceneFlags;
					}
					if ((this.m_hQueuedCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) != CutsceneHandler.RunningCutscene.CutsceneFlags.None)
					{
						this.m_hQueuedCutsceneData.m_nStartCutsceneFlags = CutsceneHandler.StartCutsceneFlags.RunAsMiniView;
						this.m_hQueuedCutsceneData.m_vMiniViewScreenWorldPos = this.m_hRunningCutscene.m_hRunningCutsceneData.m_vMiniViewScreenWorldPos;
					}
					else
					{
						this.m_hQueuedCutsceneData.m_nStartCutsceneFlags = CutsceneHandler.StartCutsceneFlags.None;
						this.m_hQueuedCutsceneData.m_vMiniViewScreenWorldPos = null;
					}
					this.m_hQueuedCutsceneData.m_nHandle = this.m_hRunningCutscene.m_hRunningCutsceneData.m_nPlayingCutsceneHandle;
					this.m_hQueuedCutsceneData.m_hCutscene = this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneAsset();
				}
			}
			else
			{
				this.m_hQueuedCutsceneData.m_hCutscene = null;
			}
		}
		if (!this.m_hSceneAssets.Contains(hCutscene))
		{
			Dictionary<GameObject, int> dictionary = new Dictionary<GameObject, int>(32);
			this.m_hSceneAssets.Add(hCutscene);
			CutsceneWrapper cutsceneWrapper = new CutsceneWrapper();
			cutsceneWrapper.Init(hCutscene, null, -1);
			dictionary.Clear();
			this.InitCutsceneWrapper(cutsceneWrapper, dictionary);
		}
		this.m_fTimeSinceCutsceneStart = 0f;
		if (this.IsCutsceneInProgress(0U))
		{
			this.OnReset(false);
		}
		if (this.m_hGameUI != null)
		{
			this.m_bUIVisible = true;
			this.m_hGameUI.SetCategoryVisible("Cutscene_", true);
		}
		this.m_hPlayingCutsceneTransform.SetPositionAndRotation(vPosition, qRotation);
		uint num2 = this.m_hRunningCutscene.Start(hCutscene, this.m_hPlayingCutsceneTransform, cutsceneFlags, nCameraVariation, vMiniViewScreenWorldPos, nClipIndex, fClipTime);
		if (num2 != 1U)
		{
			this.m_hRunningCutscene.m_hRunningCutsceneData.m_nInitialStartClipIndex = nClipIndex;
			this.m_hRunningCutscene.m_hRunningCutsceneData.m_fInitialStartTime = fClipTime;
			if (this.OnCutsceneStartCallback != null)
			{
				this.OnCutsceneStartCallback(hCutscene);
			}
		}
		return num2;
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x000540BC File Offset: 0x000522BC
	public bool IsCutsceneStartPending()
	{
		if (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
		{
			return this.m_hRunningCutscene.IsCutsceneStartPending();
		}
		return this.m_hQueuedCutsceneData.m_hCutscene != null && (!ContemplateLogic.IsInitiated || !ContemplateLogic.Instance.IsContemplateInProgress() || (this.m_hQueuedCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground) == CutsceneHandler.RunningCutscene.CutsceneFlags.None);
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00054128 File Offset: 0x00052328
	public void OnUnload()
	{
		CutsceneHandler.StopKeepAliveScriptAudio(0f);
		this.m_hRunningCutscene.Clear(true, false);
		if (this.m_hGameUI != null)
		{
			this.m_bUIVisible = false;
			this.m_hGameUI.SetCategoryVisible("Cutscene_", false);
		}
		foreach (KeyValuePair<GameObject, CutsceneHandler.CutsceneObjectCacheEntry> keyValuePair in this.m_hSceneInstances)
		{
			foreach (CutsceneObject.ObjectRuntimeData objectRuntimeData in keyValuePair.Value.m_hInstances)
			{
				if (objectRuntimeData.m_hInstance != null)
				{
					global::UnityEngine.Object.Destroy(objectRuntimeData.m_hInstance);
				}
			}
		}
		this.m_hSceneAssets.Clear();
		this.m_hSceneInstances.Clear();
		this.m_hGameUI = null;
		this.m_hDefaultCutsceneTransform = null;
		this.m_bInitialized = false;
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x00054238 File Offset: 0x00052438
	public void OnResetMiniView()
	{
		if (this.m_hQueuedCutsceneData.m_hCutscene != null && (this.m_hQueuedCutsceneData.m_nStartCutsceneFlags & CutsceneHandler.StartCutsceneFlags.RunAsMiniView) != CutsceneHandler.StartCutsceneFlags.None)
		{
			this.m_hQueuedCutsceneData.m_hCutscene = null;
			return;
		}
		if (this.IsMiniViewCutsceneInProgress())
		{
			this.OnReset(true);
		}
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00054278 File Offset: 0x00052478
	public void OnReset(bool bAlsoClearQueue = false)
	{
		if (bAlsoClearQueue)
		{
			this.m_hQueuedCutsceneData.m_hCutscene = null;
		}
		this.m_hRunningCutscene.Clear(false, false);
		CutsceneHandler.StopKeepAliveScriptAudio(0.5f);
		if (this.m_hGameUI != null)
		{
			this.m_bUIVisible = false;
			this.m_hGameUI.SetCategoryVisible("Cutscene_", false);
		}
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x000542D4 File Offset: 0x000524D4
	public bool IsBackgroundCutsceneInProgress()
	{
		return (this.m_hQueuedCutsceneData.m_hCutscene != null && (this.m_hQueuedCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground) != CutsceneHandler.RunningCutscene.CutsceneFlags.None) || (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid() && (this.m_hRunningCutscene.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground) > CutsceneHandler.RunningCutscene.CutsceneFlags.None);
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00054330 File Offset: 0x00052530
	public bool IsMiniViewCutsceneInProgress()
	{
		return (this.m_hQueuedCutsceneData.m_hCutscene != null && (this.m_hQueuedCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) != CutsceneHandler.RunningCutscene.CutsceneFlags.None) || (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid() && (this.m_hRunningCutscene.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) > CutsceneHandler.RunningCutscene.CutsceneFlags.None);
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x0005438A File Offset: 0x0005258A
	public bool IsForegroundCutsceneInProgress()
	{
		return this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid() && (this.m_hRunningCutscene.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.RunInBackground) == CutsceneHandler.RunningCutscene.CutsceneFlags.None;
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x000543B8 File Offset: 0x000525B8
	public bool IsCutsceneInProgress(uint nCutsceneHandle = 0U)
	{
		return (this.m_hQueuedCutsceneData.m_hCutscene != null && this.m_hQueuedCutsceneData.m_nHandle == nCutsceneHandle) || (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid() && (nCutsceneHandle <= 0U || this.m_hRunningCutscene.m_hRunningCutsceneData.m_nPlayingCutsceneHandle == nCutsceneHandle));
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0005441A File Offset: 0x0005261A
	public uint GetRunningCutsceneHandle()
	{
		if (!this.IsCutsceneInProgress(0U))
		{
			return 0U;
		}
		if (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
		{
			return this.m_hRunningCutscene.m_hRunningCutsceneData.m_nPlayingCutsceneHandle;
		}
		return 0U;
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x00054450 File Offset: 0x00052650
	public bool IsCutsceneInProgress(CutsceneAsset hAsset)
	{
		return this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid() && this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneAsset() == hAsset;
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x00054488 File Offset: 0x00052688
	public bool IsCutsceneDirectionalLightOverrideInProgress(out Quaternion qOverrideLightRotation)
	{
		if (this.IsForegroundCutsceneInProgress() && this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
		{
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper;
			CutsceneAsset cutsceneAsset = hCutsceneWrapper.GetCutsceneAsset();
			if (cutsceneAsset.overrideMainDirectionalLight)
			{
				qOverrideLightRotation = hCutsceneWrapper.LocalRotationToWorld(Quaternion.Euler(cutsceneAsset.mainDirectionalLightRotation));
				return true;
			}
		}
		qOverrideLightRotation = Quaternion.identity;
		return false;
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x000544FC File Offset: 0x000526FC
	public bool IsCutsceneAlternateLightOverrideInProgress(out Quaternion qOverrideLightRotation)
	{
		if (this.IsForegroundCutsceneInProgress() && this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
		{
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper;
			CutsceneAsset cutsceneAsset = hCutsceneWrapper.GetCutsceneAsset();
			Vector3 vector;
			if (hCutsceneWrapper.GetAlternateLightOverride(this.m_hRunningCutscene.GetClipIndex(), this.m_hRunningCutscene.GetClipTime(), out vector))
			{
				qOverrideLightRotation = Quaternion.Euler(vector);
				return true;
			}
			if (cutsceneAsset.overrideAlternateLight)
			{
				qOverrideLightRotation = Quaternion.Euler(cutsceneAsset.alternateLightRotation);
				return true;
			}
		}
		qOverrideLightRotation = Quaternion.identity;
		return false;
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x00054594 File Offset: 0x00052794
	public bool GetRunningCutsceneInfo(out CutsceneAsset hAsset, out int nClip, out float fClipTime)
	{
		hAsset = null;
		fClipTime = 0f;
		nClip = 0;
		if (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
		{
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper;
			hAsset = hCutsceneWrapper.GetCutsceneAsset();
			nClip = this.m_hRunningCutscene.GetClipIndex();
			fClipTime = this.m_hRunningCutscene.GetClipTime();
			return hAsset != null;
		}
		return false;
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x00054604 File Offset: 0x00052804
	public bool GetRunningCutsceneObjects(out List<CutsceneObject> hCutsceneObjects)
	{
		hCutsceneObjects = null;
		if (this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid())
		{
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutscene.m_hRunningCutsceneData.m_hCutsceneWrapper;
			hCutsceneObjects = hCutsceneWrapper.GetCutsceneObjects();
			return hCutsceneObjects != null;
		}
		return false;
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x0005464C File Offset: 0x0005284C
	public void OnUpdate(float fDeltaTime, bool bButtonDown)
	{
		if (this.m_fTimeSinceCutsceneStart < 0.2f)
		{
			bButtonDown = false;
		}
		this.m_fTimeSinceCutsceneStart += fDeltaTime;
		CutsceneHandler.RunningCutscene.UpdateResult updateResult = this.m_hRunningCutscene.Update(fDeltaTime, bButtonDown);
		bool flag = updateResult == CutsceneHandler.RunningCutscene.UpdateResult.Init || updateResult == CutsceneHandler.RunningCutscene.UpdateResult.Running;
		if (this.m_hGameUI != null && this.m_bUIVisible != flag)
		{
			this.m_bUIVisible = flag;
			this.m_hGameUI.SetCategoryVisible("Cutscene_", flag);
		}
		if (this.m_hQueuedCutsceneData.m_hCutscene != null && (updateResult == CutsceneHandler.RunningCutscene.UpdateResult.Inactive || updateResult == CutsceneHandler.RunningCutscene.UpdateResult.Finished) && (!ContemplateLogic.IsInitiated || !ContemplateLogic.Instance.IsContemplateInProgress()))
		{
			this.StartCutscene(this.m_hQueuedCutsceneData.m_hCutscene, this.m_hQueuedCutsceneData.m_vPosition, this.m_hQueuedCutsceneData.m_qRotation, this.m_hQueuedCutsceneData.m_nCameraVariation, this.m_hQueuedCutsceneData.m_nStartCutsceneFlags, this.m_hQueuedCutsceneData.m_vMiniViewScreenWorldPos, this.m_hQueuedCutsceneData.m_nClipIndex, this.m_hQueuedCutsceneData.m_fClipTime);
			this.m_hQueuedCutsceneData.m_hCutscene = null;
			this.m_hRunningCutscene.m_hRunningCutsceneData.m_nPlayingCutsceneHandle = this.m_hQueuedCutsceneData.m_nHandle;
			this.m_hRunningCutscene.m_hRunningCutsceneData.m_nInitialStartClipIndex = this.m_hQueuedCutsceneData.m_nInitialStartClipIndex;
			this.m_hRunningCutscene.m_hRunningCutsceneData.m_fInitialStartTime = this.m_hQueuedCutsceneData.m_fInitialStartClipTime;
			this.OnUpdate(0f, bButtonDown);
		}
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x000547BE File Offset: 0x000529BE
	public bool GetCharacterVisibility(Cutscene.Character nCharacter)
	{
		return !this.IsCutsceneInProgress(0U) || this.IsCutsceneStartPending() || this.m_hRunningCutscene.GetCharacterVisibility(nCharacter);
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x000547E4 File Offset: 0x000529E4
	public bool GetCutsceneCameraZones(out RoomCameraZone hCameraZone, out RoomCameraZone hMiniViewCameraZone)
	{
		RoomCameraZone roomCameraZone;
		hCameraZone = (roomCameraZone = null);
		hMiniViewCameraZone = roomCameraZone;
		if (!this.IsCutsceneInProgress(0U))
		{
			return false;
		}
		this.m_hRunningCutscene.GetCutsceneCameraZones(out hCameraZone, out hMiniViewCameraZone);
		return true;
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x00054812 File Offset: 0x00052A12
	public void VisibleUpdate(float fDeltaTime)
	{
		this.m_hRunningCutscene.VisibleUpdate(fDeltaTime);
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x00054820 File Offset: 0x00052A20
	public void ApplyRenderParams()
	{
		this.m_hRunningCutscene.ApplyRenderParams();
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x0005482D File Offset: 0x00052A2D
	public void OnPreCull(Camera hCamera, bool bMiniView)
	{
		this.m_hRunningCutscene.OnPreCull(hCamera, bMiniView);
	}

	// Token: 0x04000CB3 RID: 3251
	public const int InvalidCutsceneHandle = 1;

	// Token: 0x04000CB4 RID: 3252
	public const string UICategoryCutscene = "Cutscene_";

	// Token: 0x04000CB5 RID: 3253
	private static CutsceneHandler l_hInstance;

	// Token: 0x04000CB6 RID: 3254
	private CutsceneHandler.RunningCutscene m_hRunningCutscene;

	// Token: 0x04000CB7 RID: 3255
	private float m_fTimeSinceCutsceneStart;

	// Token: 0x04000CB8 RID: 3256
	private SGGameUI m_hGameUI;

	// Token: 0x04000CB9 RID: 3257
	private GameObject m_hCutsceneRoot;

	// Token: 0x04000CBA RID: 3258
	private GameObject m_hCameraZonesRoot;

	// Token: 0x04000CBB RID: 3259
	private GameObject m_hCutsceneInstancesRoot;

	// Token: 0x04000CBC RID: 3260
	private GameObject m_hObjectsRoot;

	// Token: 0x04000CBD RID: 3261
	private Transform m_hPlayingCutsceneTransform;

	// Token: 0x04000CBE RID: 3262
	private Transform m_hDefaultCutsceneTransform;

	// Token: 0x04000CBF RID: 3263
	private List<RoomCameraZone> m_hRoomCameraZones = new List<RoomCameraZone>();

	// Token: 0x04000CC0 RID: 3264
	private Dictionary<GameObject, CutsceneHandler.CutsceneObjectCacheEntry> m_hSceneInstances = new Dictionary<GameObject, CutsceneHandler.CutsceneObjectCacheEntry>();

	// Token: 0x04000CC1 RID: 3265
	private bool m_bUIVisible;

	// Token: 0x04000CC2 RID: 3266
	private bool m_bInitialized;

	// Token: 0x04000CC3 RID: 3267
	private List<CutsceneAsset> m_hSceneAssets = new List<CutsceneAsset>();

	// Token: 0x04000CC4 RID: 3268
	public CutsceneHandler.CutsceneStartCallback OnCutsceneStartCallback;

	// Token: 0x04000CC5 RID: 3269
	private CutsceneHandler.CachedStartCutsceneParams m_hQueuedCutsceneData = new CutsceneHandler.CachedStartCutsceneParams();

	// Token: 0x04000CC6 RID: 3270
	private static SGObjectPool<SGScriptAudio> l_hScriptAudioPool = new SGObjectPool<SGScriptAudio>(16, null);

	// Token: 0x04000CC7 RID: 3271
	private static List<SGScriptAudio> l_hKeepAliveAudio = new List<SGScriptAudio>(16);

	// Token: 0x0200030E RID: 782
	public class RunningCutscene
	{
		// Token: 0x06001D4E RID: 7502 RVA: 0x000EA528 File Offset: 0x000E8728
		public RunningCutscene(CutsceneHandler hParentHandler)
		{
			this.m_hParentHandler = hParentHandler;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x000EA5A9 File Offset: 0x000E87A9
		public float GetClipTime()
		{
			return this.m_fClipTime;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x000EA5B1 File Offset: 0x000E87B1
		public int GetClipIndex()
		{
			return this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneClips().Count - this.m_hClipList.Count;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x000EA5D4 File Offset: 0x000E87D4
		public bool IsCutsceneStartPending()
		{
			return this.m_hRunningCutsceneData.m_hCutsceneWrapper.IsValid() && this.m_bInitializeCutscene;
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x000EA5F0 File Offset: 0x000E87F0
		public void SetSubtitleElement(UIElement hSubtitle)
		{
			this.m_hRunningCutsceneData.m_hSubtitleElement = hSubtitle;
			if (this.m_hRunningCutsceneData.m_hSubtitleElement != null)
			{
				this.m_hRunningCutsceneData.m_hSubtitleElement.SetVisible(false);
			}
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x000EA624 File Offset: 0x000E8824
		public uint Start(CutsceneAsset hCutsceneAsset, Transform hCutsceneParent, CutsceneHandler.RunningCutscene.CutsceneFlags nFlags, int nCameraVariation, Vector3? vMiniViewScreenWorldPos, int nClipIndex, float fClipTime)
		{
			this.m_hRunningCutsceneData.m_hCutsceneWrapper.Init(hCutsceneAsset, hCutsceneParent, nCameraVariation);
			this.m_hRunningCutsceneData.m_nCameraVariation = nCameraVariation;
			this.m_hRunningCutsceneData.m_vMiniViewScreenWorldPos = vMiniViewScreenWorldPos;
			this.m_hStartParamCutsceneAsset = hCutsceneAsset;
			this.m_hStartParamCutsceneTransform = hCutsceneParent;
			this.m_nStartParamClipIndex = nClipIndex;
			this.m_fStartParamClipTime = fClipTime;
			return this.Start_Internal(nFlags);
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x000EA684 File Offset: 0x000E8884
		private uint Start_Internal(CutsceneHandler.RunningCutscene.CutsceneFlags nFlags)
		{
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutsceneData.m_hCutsceneWrapper;
			this.m_nCutsceneFlags = nFlags;
			this.m_nLoopCount = 0;
			this.m_hClipList.Clear();
			this.m_hEventList.Clear();
			int i = 0;
			int count = this.m_hAudioEventList.Count;
			while (i < count)
			{
				this.m_hAudioEventList[i].StopAudio(true, true);
				i++;
			}
			this.m_hOldContinuousEvents.Clear();
			this.m_hContinuousEvents.Clear();
			this.m_hAudioEventList.Clear();
			CutsceneHandler.RunningCutscene.RunningCutsceneData hRunningCutsceneData = this.m_hRunningCutsceneData;
			CutsceneHandler.RunningCutscene.RunningCutsceneData hRunningCutsceneData2 = this.m_hRunningCutsceneData;
			uint num = hRunningCutsceneData2.m_nNextHandle + 1U;
			hRunningCutsceneData2.m_nNextHandle = num;
			hRunningCutsceneData.m_nPlayingCutsceneHandle = num;
			this.m_hRunningCutsceneData.m_nCutsceneFlags = nFlags;
			if (hCutsceneWrapper.IsValid())
			{
				this.m_hClipList.AddRange(hCutsceneWrapper.GetCutsceneClips());
			}
			if (this.m_hClipList.Count > 0)
			{
				foreach (CutsceneClip cutsceneClip in this.m_hClipList)
				{
					foreach (CutsceneEvent cutsceneEvent in cutsceneClip.events)
					{
						cutsceneEvent.OnCutsceneStart();
					}
				}
				if (this.m_nStartParamClipIndex < this.m_hClipList.Count)
				{
					for (int j = 0; j < this.m_nStartParamClipIndex; j++)
					{
						this.m_hClipList.RemoveAt(j);
					}
				}
				this.StartClip(this.m_hClipList[0]);
				this.m_bInitializeCutscene = true;
				return this.m_hRunningCutsceneData.m_nPlayingCutsceneHandle;
			}
			hCutsceneWrapper.Clear();
			return 1U;
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x000EA844 File Offset: 0x000E8A44
		public void GetCutsceneCameraZones(out RoomCameraZone hCameraZone, out RoomCameraZone hMiniViewCameraZone)
		{
			hCameraZone = null;
			hMiniViewCameraZone = null;
			if (this.m_bInitializeCutscene && this.m_nLoopCount == 0)
			{
				return;
			}
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutsceneData.m_hCutsceneWrapper;
			if (((this.m_hClipList.Count > 0) ? this.m_hClipList[0] : null) != null && this.m_hEventList.Count > 0)
			{
				int i = 0;
				int count = this.m_hEventList.Count;
				while (i < count)
				{
					CutsceneEvent cutsceneEvent = this.m_hEventList[i];
					if (this.m_fClipTime < Cutscene.FrameToTime(cutsceneEvent.frame))
					{
						break;
					}
					RoomCameraZone cameraZone = cutsceneEvent.GetCameraZone(hCutsceneWrapper);
					if (cameraZone != null)
					{
						if ((this.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.ForceMiniViewCameras) != CutsceneHandler.RunningCutscene.CutsceneFlags.None)
						{
							hMiniViewCameraZone = cameraZone;
						}
						else
						{
							hCameraZone = cameraZone;
						}
					}
					RoomCameraZone miniViewCameraZone = cutsceneEvent.GetMiniViewCameraZone(hCutsceneWrapper);
					if (miniViewCameraZone != null)
					{
						hMiniViewCameraZone = miniViewCameraZone;
					}
					i++;
				}
			}
			int clipIndex = this.GetClipIndex();
			CutsceneWrapper.CameraModifications cameraModifications = default(CutsceneWrapper.CameraModifications);
			foreach (CutsceneCamera cutsceneCamera in hCutsceneWrapper.GetCutsceneCameras())
			{
				if (cutsceneCamera.m_runtimeData.m_hCameraZone == hCameraZone && hCutsceneWrapper.GetCameraModifications(cutsceneCamera.identifierName, clipIndex, this.m_fClipTime, ref cameraModifications))
				{
					cutsceneCamera.m_runtimeData.m_hCameraZone.cameraFov = cameraModifications.m_fFov;
					cutsceneCamera.m_runtimeData.m_hCameraZone.renderSettings = cameraModifications.m_hRenderSettings;
					cutsceneCamera.m_runtimeData.m_hCameraZone.lookAtLoreleiRotationOffset = cameraModifications.m_vLookAtRotationOffset;
				}
				if (cutsceneCamera.m_runtimeData.m_hCameraZone == hMiniViewCameraZone && hCutsceneWrapper.GetCameraModifications(cutsceneCamera.identifierName, clipIndex, this.m_fClipTime, ref cameraModifications))
				{
					cutsceneCamera.m_runtimeData.m_hCameraZone.cameraFov = cameraModifications.m_fFov;
					cutsceneCamera.m_runtimeData.m_hCameraZone.renderSettings = cameraModifications.m_hRenderSettings;
					cutsceneCamera.m_runtimeData.m_hCameraZone.lookAtLoreleiRotationOffset = cameraModifications.m_vLookAtRotationOffset;
				}
			}
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x000EAA68 File Offset: 0x000E8C68
		public bool StartClip(CutsceneClip hClip)
		{
			this.m_hEventList.AddRange(hClip.events);
			this.m_hEventList.Sort(CutsceneClip.GetEventComparer());
			this.m_hOldContinuousEvents.AddRange(this.m_hContinuousEvents);
			this.m_hContinuousEvents.Clear();
			int i = 0;
			int count = this.m_hEventList.Count;
			while (i < count)
			{
				CutsceneEvent cutsceneEvent = this.m_hEventList[i];
				if (cutsceneEvent.type == CutsceneEventType.PlayAudio)
				{
					this.m_hAudioEventList.Add(cutsceneEvent);
				}
				if (cutsceneEvent.IsContinuousEvent())
				{
					this.m_hContinuousEvents.Add(cutsceneEvent);
				}
				i++;
			}
			this.m_fClipTime = 0f;
			this.m_bInitializeClip = true;
			return this.m_hEventList.Count > 0;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x000EAB20 File Offset: 0x000E8D20
		public CutsceneHandler.RunningCutscene.UpdateResult Update(float fDeltaTime, bool bButtonDown)
		{
			CutsceneWrapper hCutsceneWrapper = this.m_hRunningCutsceneData.m_hCutsceneWrapper;
			if (hCutsceneWrapper.IsValid())
			{
				CutsceneAsset cutsceneAsset = hCutsceneWrapper.GetCutsceneAsset();
				AudioPreset synchronizeWithAudioPreset = cutsceneAsset.synchronizeWithAudioPreset;
				float num;
				if (cutsceneAsset.clips.Count == 1 && SGFW.GameAudio.TryGetPlayingAudioPresetTime(synchronizeWithAudioPreset, out num))
				{
					num = Mathf.Repeat(num, cutsceneAsset.GetCutsceneLengthInTime());
					if (Mathf.Abs(this.m_fClipTime + fDeltaTime - num) > 0.1f)
					{
						this.m_fSynchronizeTime = num;
					}
				}
				if (this.m_fSynchronizeTime >= 0f)
				{
					if (!this.m_bInitializeCutscene)
					{
						this.Start_Internal(this.m_nCutsceneFlags);
					}
					this.m_fClipTime = this.m_fSynchronizeTime;
					this.m_fSynchronizeTime = -1f;
				}
				RoomCameraZone roomCameraZone;
				RoomCameraZone roomCameraZone2;
				this.GetCutsceneCameraZones(out roomCameraZone, out roomCameraZone2);
				this.m_hRunningCutsceneData.m_vLoreleiCenterPos = hCutsceneWrapper.WorldPositionToLocal(FuzzyGameState.LoreleiState.l_vCenterPosition);
				this.m_hRunningCutsceneData.m_bButtonDown = bButtonDown;
				bool bInitializeCutscene = this.m_bInitializeCutscene;
				if (this.m_bInitializeCutscene)
				{
					this.m_bInitializeCutscene = false;
					hCutsceneWrapper.OnRuntimeStart();
				}
				if (this.m_bInitializeClip)
				{
					this.m_bInitializeClip = false;
					this.m_fClipTime = 0f;
					if (this.m_fStartParamClipTime > 0f)
					{
						this.m_fClipTime = this.m_fStartParamClipTime;
						this.m_fStartParamClipTime = 0f;
						this.m_nStartParamClipIndex = 0;
						int i = 0;
						int count = this.m_hEventList.Count;
						while (i < count)
						{
							CutsceneEvent cutsceneEvent = this.m_hEventList[i];
							float num2 = Cutscene.FrameToTime(cutsceneEvent.frame);
							if (this.m_fClipTime < num2)
							{
								cutsceneEvent.LowerBlockingFlag();
							}
							i++;
						}
					}
				}
				else
				{
					this.m_fClipTime += fDeltaTime;
					int j = 0;
					int count2 = this.m_hEventList.Count;
					while (j < count2)
					{
						float num3;
						if (this.m_hEventList[j].ShouldFreezeTime(this.m_fClipTime, out num3))
						{
							this.m_fClipTime = num3;
							break;
						}
						j++;
					}
				}
				bool flag = false;
				int k = 0;
				int count3 = this.m_hAudioEventList.Count;
				while (k < count3)
				{
					CutsceneEvent cutsceneEvent2 = this.m_hAudioEventList[k];
					float num4;
					if (cutsceneEvent2.HasFlag(CutsceneEvent.Flags.IsPlaybackTimeController) && cutsceneEvent2.GetPlaybackSynchronizationTime(out num4) && Mathf.Abs(num4 - this.m_fClipTime) > 0.1f)
					{
						this.m_fClipTime = num4;
						flag = true;
						break;
					}
					k++;
				}
				if (flag)
				{
					bool flag2 = false;
					if (this.m_hClipList.Count > 0)
					{
						List<CutsceneEvent> events = this.m_hClipList[0].events;
						int l = 0;
						int count4 = events.Count;
						while (l < count4)
						{
							CutsceneEvent cutsceneEvent3 = events[l];
							if (cutsceneEvent3.type == CutsceneEventType.PlayAnimation && this.m_hEventList.AddUnique(cutsceneEvent3))
							{
								flag2 = true;
								cutsceneEvent3.LowerInitializedFlag();
							}
							l++;
						}
						if (flag2)
						{
							this.m_hEventList.Sort(CutsceneClip.GetEventComparer());
						}
					}
				}
				bool flag3 = false;
				int m = 0;
				while (m < this.m_hEventList.Count)
				{
					CutsceneEvent cutsceneEvent4 = this.m_hEventList[m];
					if (this.m_fClipTime < Cutscene.FrameToTime(cutsceneEvent4.frame))
					{
						break;
					}
					if (cutsceneEvent4.RuntimeUpdate(this.m_fClipTime, this.m_hRunningCutsceneData))
					{
						CutsceneObject cutsceneObject;
						if ((cutsceneEvent4.type == CutsceneEventType.ParentObject || cutsceneEvent4.type == CutsceneEventType.UnparentObject) && hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent4.objectName, out cutsceneObject))
						{
							if (cutsceneEvent4.type == CutsceneEventType.ParentObject)
							{
								cutsceneObject.m_runtimeData.m_hParentEvent = cutsceneEvent4;
							}
							else
							{
								cutsceneObject.m_runtimeData.m_hParentEvent = null;
							}
						}
						this.m_hEventList.RemoveAt(m);
					}
					else
					{
						m++;
						flag3 |= cutsceneEvent4.type == CutsceneEventType.Dialog;
					}
				}
				this.ApplyContinuousEvents();
				foreach (CutsceneObject cutsceneObject2 in hCutsceneWrapper.GetCutsceneObjects())
				{
					if (cutsceneObject2.m_runtimeData.m_hParentEvent != null)
					{
						cutsceneObject2.m_runtimeData.m_hParentEvent.RuntimeUpdate(this.m_fClipTime, this.m_hRunningCutsceneData);
					}
					if (cutsceneObject2.m_runtimeData.m_hNPCAnimHandler != null)
					{
						cutsceneObject2.m_runtimeData.m_hNPCAnimHandler.ProcessQueue(1f);
					}
					if (cutsceneObject2.m_runtimeData.m_hLoreleiAnimHandler != null)
					{
						cutsceneObject2.m_runtimeData.m_hLoreleiAnimHandler.ProcessQueue(1f, false, LaserAim.FirstPersonMode.LookAround);
					}
				}
				if (this.m_hRunningCutsceneData.m_hSubtitleElement != null)
				{
					this.m_hRunningCutsceneData.m_hSubtitleElement.SetVisible(flag3);
				}
				foreach (CutsceneCamera cutsceneCamera in hCutsceneWrapper.GetCutsceneCameras())
				{
					float num5 = ((cutsceneCamera.dynamicValueLerp <= 0f) ? 1f : (fDeltaTime * cutsceneCamera.dynamicValueLerp));
					cutsceneCamera.m_runtimeData.m_hCameraZone.UpdateDynamicCameraValues(Vector3.zero, ref cutsceneCamera.m_runtimeData.m_modifierData, num5);
				}
				float num6 = Cutscene.FrameToTime(this.m_hClipList[0].lengthInFrames);
				bool flag4 = false;
				if (this.m_fClipTime > 0.5f && SGFW.GameInput.GetButtonDown("Interact") && (this.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.SkipEnabled) != CutsceneHandler.RunningCutscene.CutsceneFlags.None)
				{
					flag4 = true;
				}
				if (flag4)
				{
					this.m_fClipTime = num6;
				}
				if (this.m_fClipTime >= num6)
				{
					this.m_hClipList.RemoveAt(0);
					if (this.m_hClipList.Count == 0 || flag4)
					{
						if (!flag4 && (this.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.Loop) != CutsceneHandler.RunningCutscene.CutsceneFlags.None)
						{
							float num7 = this.m_fClipTime - num6;
							int nLoopCount = this.m_nLoopCount;
							uint nPlayingCutsceneHandle = this.m_hRunningCutsceneData.m_nPlayingCutsceneHandle;
							if (this.m_hStartParamCutsceneAsset != null)
							{
								this.Start(this.m_hStartParamCutsceneAsset, this.m_hStartParamCutsceneTransform, this.m_nCutsceneFlags, this.m_hRunningCutsceneData.m_nCameraVariation, this.m_hRunningCutsceneData.m_vMiniViewScreenWorldPos, this.m_hRunningCutsceneData.m_nInitialStartClipIndex, this.m_hRunningCutsceneData.m_fInitialStartTime);
							}
							this.m_nLoopCount = nLoopCount + 1;
							this.m_hRunningCutsceneData.m_nPlayingCutsceneHandle = nPlayingCutsceneHandle;
							return this.Update(num7, false);
						}
						this.Clear(false, !flag4);
						return CutsceneHandler.RunningCutscene.UpdateResult.Finished;
					}
					else
					{
						this.StartClip(this.m_hClipList[0]);
					}
				}
				RoomCameraZone roomCameraZone3;
				RoomCameraZone roomCameraZone4;
				this.GetCutsceneCameraZones(out roomCameraZone3, out roomCameraZone4);
				if (bInitializeCutscene)
				{
					using (List<CutsceneCamera>.Enumerator enumerator2 = this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneCameras().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							CutsceneCamera cutsceneCamera2 = enumerator2.Current;
							cutsceneCamera2.m_runtimeData.m_hCameraZone.UpdateDynamicCameraValues(Vector3.zero, ref cutsceneCamera2.m_runtimeData.m_modifierData, 1f);
						}
						return CutsceneHandler.RunningCutscene.UpdateResult.Running;
					}
				}
				List<CutsceneCamera> cutsceneCameras = this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneCameras();
				CutsceneHandler.RunningCutscene.SnapCameraZoneIfNeeded(roomCameraZone, roomCameraZone3, cutsceneCameras);
				CutsceneHandler.RunningCutscene.SnapCameraZoneIfNeeded(roomCameraZone2, roomCameraZone4, cutsceneCameras);
				return CutsceneHandler.RunningCutscene.UpdateResult.Running;
			}
			return CutsceneHandler.RunningCutscene.UpdateResult.Inactive;
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x000EB22C File Offset: 0x000E942C
		private static void SnapCameraZoneIfNeeded(RoomCameraZone hOldZone, RoomCameraZone hCameraZone, List<CutsceneCamera> hCutsceneCameras)
		{
			if (hOldZone != hCameraZone && hCameraZone != null && hCameraZone.snapToZone)
			{
				int i = 0;
				int count = hCutsceneCameras.Count;
				while (i < count)
				{
					CutsceneCamera cutsceneCamera = hCutsceneCameras[i];
					if (cutsceneCamera.m_runtimeData.m_hCameraZone == hCameraZone)
					{
						hCameraZone.UpdateDynamicCameraValues(Vector3.zero, ref cutsceneCamera.m_runtimeData.m_modifierData, 1f);
						return;
					}
					i++;
				}
			}
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x000EB2A0 File Offset: 0x000E94A0
		public void Clear(bool bFromUnload, bool bKeepAliveAudio)
		{
			this.m_hRunningCutsceneData.m_hCutsceneWrapper.OnRuntimeEnd();
			this.m_hRunningCutsceneData.m_hCutsceneWrapper.Clear();
			if (bFromUnload)
			{
				this.m_hRunningCutsceneData.m_hSubtitleElement = null;
			}
			if (!bFromUnload)
			{
				FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
				if (levelLogic != null)
				{
					levelLogic.ClearCameraShakeLayers(CameraShakePreset.LayerMask.Cutscene);
				}
			}
			foreach (CutsceneEvent cutsceneEvent in this.m_hAudioEventList)
			{
				cutsceneEvent.StopAudio(false, bKeepAliveAudio);
			}
			if (this.m_hParentHandler.m_hGameUI != null)
			{
				foreach (CutsceneEvent cutsceneEvent2 in this.m_hEventList)
				{
					if (cutsceneEvent2.type == CutsceneEventType.UI)
					{
						cutsceneEvent2.HideUI();
					}
				}
			}
			this.m_hClipList.Clear();
			this.m_hEventList.Clear();
			this.m_hAudioEventList.Clear();
			this.m_hOldContinuousEvents.Clear();
			this.m_hContinuousEvents.Clear();
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x000EB3D0 File Offset: 0x000E95D0
		private void ApplyContinuousEvents()
		{
			List<CutsceneEvent> list = CutsceneHandler.RunningCutscene.l_hTempList;
			list.Clear();
			list.AddRange(this.m_hOldContinuousEvents);
			int count = list.Count;
			list.AddRange(this.m_hContinuousEvents);
			int i = 0;
			int count2 = list.Count;
			while (i < count2)
			{
				CutsceneEvent cutsceneEvent = list[i];
				if (!cutsceneEvent.IsRenderParamEvent())
				{
					cutsceneEvent.ApplyContinuousParam((i < count) ? 10000f : this.m_fClipTime, this.m_hRunningCutsceneData.m_hCutsceneWrapper);
				}
				i++;
			}
			list.Clear();
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x000EB458 File Offset: 0x000E9658
		public void ApplyRenderParams()
		{
			List<CutsceneEvent> list = CutsceneHandler.RunningCutscene.l_hTempList;
			list.Clear();
			list.AddRange(this.m_hOldContinuousEvents);
			int count = list.Count;
			list.AddRange(this.m_hContinuousEvents);
			foreach (CutsceneObject cutsceneObject in this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneObjects())
			{
				RendererMaterialPropertyBlockModifier hLaserEyesModifier = cutsceneObject.m_runtimeData.m_hLaserEyesModifier;
				hLaserEyesModifier.ClearPropertyBlocks();
				hLaserEyesModifier.BeginMultiValueModify();
				int i = 0;
				int count2 = list.Count;
				while (i < count2)
				{
					CutsceneEvent cutsceneEvent = list[i];
					if (cutsceneEvent.type == CutsceneEventType.LaserEyesRenderControl)
					{
						cutsceneEvent.ApplyRenderParams(hLaserEyesModifier, (i < count) ? 10000f : this.m_fClipTime);
					}
					i++;
				}
				hLaserEyesModifier.EndMultiValueModify();
			}
			int j = 0;
			int count3 = list.Count;
			while (j < count3)
			{
				CutsceneEvent cutsceneEvent2 = list[j];
				if (cutsceneEvent2.IsRenderParamEvent() && cutsceneEvent2.type != CutsceneEventType.LaserEyesRenderControl)
				{
					cutsceneEvent2.ApplyRenderParams((j < count) ? 10000f : this.m_fClipTime, this.m_hRunningCutsceneData.m_hCutsceneWrapper);
				}
				j++;
			}
			this.m_hRunningCutsceneData.m_hCutsceneWrapper.ClearShaderParamAppliedRenderers();
			list.Clear();
			foreach (CutsceneObject cutsceneObject2 in this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneObjects())
			{
				cutsceneObject2.ApplyRenderParams();
			}
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x000EB5F8 File Offset: 0x000E97F8
		private void ApplyVisualModes(bool bMiniView)
		{
			foreach (CutsceneObject cutsceneObject in this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneObjects())
			{
				cutsceneObject.m_runtimeData.ApplyCharacterVisualMode(bMiniView ? cutsceneObject.visualModeMiniView : cutsceneObject.visualMode);
			}
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x000EB66C File Offset: 0x000E986C
		public void VisibleUpdate(float fDeltaTime)
		{
			foreach (CutsceneObject cutsceneObject in this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneObjects())
			{
				cutsceneObject.VisibleUpdate(this.m_fClipTime, fDeltaTime, FuzzyGameState.LoreleiState.l_vPosition);
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x000EB6D4 File Offset: 0x000E98D4
		public bool GetCharacterVisibility(Cutscene.Character nCharacter)
		{
			return (this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetHiddenCharacters() & nCharacter) == Cutscene.Character.None;
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x000EB6EC File Offset: 0x000E98EC
		public void OnPreCull(Camera hCamera, bool bMiniView)
		{
			this.ApplyVisualModes(bMiniView);
			Vector3 position = hCamera.transform.position;
			Vector3 vector = -hCamera.transform.forward;
			int cullingMask = hCamera.cullingMask;
			foreach (CutsceneObject cutsceneObject in this.m_hRunningCutsceneData.m_hCutsceneWrapper.GetCutsceneObjects())
			{
				int i = 0;
				int count = cutsceneObject.m_runtimeData.m_hCameraFacing.Count;
				while (i < count)
				{
					CameraFacing cameraFacing = cutsceneObject.m_runtimeData.m_hCameraFacing[i];
					if ((cullingMask & cameraFacing.m_nGameObjectLayerMask) != 0)
					{
						cameraFacing.Apply(position, vector);
					}
					i++;
				}
			}
		}

		// Token: 0x0400253B RID: 9531
		public CutsceneHandler.RunningCutscene.CutsceneFlags m_nCutsceneFlags;

		// Token: 0x0400253C RID: 9532
		public CutsceneHandler.RunningCutscene.RunningCutsceneData m_hRunningCutsceneData = new CutsceneHandler.RunningCutscene.RunningCutsceneData();

		// Token: 0x0400253D RID: 9533
		private int m_nLoopCount;

		// Token: 0x0400253E RID: 9534
		private CutsceneHandler m_hParentHandler;

		// Token: 0x0400253F RID: 9535
		private List<CutsceneClip> m_hClipList = new List<CutsceneClip>(8);

		// Token: 0x04002540 RID: 9536
		private List<CutsceneEvent> m_hEventList = new List<CutsceneEvent>(128);

		// Token: 0x04002541 RID: 9537
		private List<CutsceneEvent> m_hAudioEventList = new List<CutsceneEvent>(64);

		// Token: 0x04002542 RID: 9538
		private List<CutsceneEvent> m_hOldContinuousEvents = new List<CutsceneEvent>(64);

		// Token: 0x04002543 RID: 9539
		private List<CutsceneEvent> m_hContinuousEvents = new List<CutsceneEvent>(64);

		// Token: 0x04002544 RID: 9540
		private CutsceneAsset m_hStartParamCutsceneAsset;

		// Token: 0x04002545 RID: 9541
		private Transform m_hStartParamCutsceneTransform;

		// Token: 0x04002546 RID: 9542
		private int m_nStartParamClipIndex;

		// Token: 0x04002547 RID: 9543
		private float m_fStartParamClipTime;

		// Token: 0x04002548 RID: 9544
		private float m_fClipTime;

		// Token: 0x04002549 RID: 9545
		private bool m_bInitializeClip = true;

		// Token: 0x0400254A RID: 9546
		private bool m_bInitializeCutscene = true;

		// Token: 0x0400254B RID: 9547
		private float m_fSynchronizeTime = -1f;

		// Token: 0x0400254C RID: 9548
		private static List<CutsceneEvent> l_hTempList = new List<CutsceneEvent>(64);

		// Token: 0x0200050B RID: 1291
		public enum CutsceneFlags
		{
			// Token: 0x04002F0C RID: 12044
			None,
			// Token: 0x04002F0D RID: 12045
			RunInBackground,
			// Token: 0x04002F0E RID: 12046
			Loop,
			// Token: 0x04002F0F RID: 12047
			ForceMiniViewCameras = 4,
			// Token: 0x04002F10 RID: 12048
			IsRunningAsMiniView = 8,
			// Token: 0x04002F11 RID: 12049
			SkipEnabled = 16
		}

		// Token: 0x0200050C RID: 1292
		public enum UpdateResult
		{
			// Token: 0x04002F13 RID: 12051
			Inactive,
			// Token: 0x04002F14 RID: 12052
			Init,
			// Token: 0x04002F15 RID: 12053
			Running,
			// Token: 0x04002F16 RID: 12054
			Finished
		}

		// Token: 0x0200050D RID: 1293
		public class RunningCutsceneData
		{
			// Token: 0x04002F17 RID: 12055
			public CutsceneWrapper m_hCutsceneWrapper = new CutsceneWrapper();

			// Token: 0x04002F18 RID: 12056
			public UIElement m_hSubtitleElement;

			// Token: 0x04002F19 RID: 12057
			public Vector3 m_vLoreleiCenterPos;

			// Token: 0x04002F1A RID: 12058
			public uint m_nPlayingCutsceneHandle = 1U;

			// Token: 0x04002F1B RID: 12059
			public uint m_nNextHandle = 1U;

			// Token: 0x04002F1C RID: 12060
			public CutsceneHandler.RunningCutscene.CutsceneFlags m_nCutsceneFlags;

			// Token: 0x04002F1D RID: 12061
			public Vector3? m_vMiniViewScreenWorldPos;

			// Token: 0x04002F1E RID: 12062
			public int m_nCameraVariation = -1;

			// Token: 0x04002F1F RID: 12063
			public int m_nInitialStartClipIndex;

			// Token: 0x04002F20 RID: 12064
			public float m_fInitialStartTime;

			// Token: 0x04002F21 RID: 12065
			public bool m_bButtonDown;
		}
	}

	// Token: 0x0200030F RID: 783
	private class CutsceneObjectCacheEntry
	{
		// Token: 0x0400254D RID: 9549
		public List<CutsceneObject.ObjectRuntimeData> m_hInstances = new List<CutsceneObject.ObjectRuntimeData>(4);
	}

	// Token: 0x02000310 RID: 784
	// (Invoke) Token: 0x06001D63 RID: 7523
	public delegate void CutsceneStartCallback(CutsceneAsset hAsset);

	// Token: 0x02000311 RID: 785
	public enum StartCutsceneFlags
	{
		// Token: 0x0400254F RID: 9551
		None,
		// Token: 0x04002550 RID: 9552
		RunAsMiniView,
		// Token: 0x04002551 RID: 9553
		SkipEnabled
	}

	// Token: 0x02000312 RID: 786
	private class CachedStartCutsceneParams
	{
		// Token: 0x04002552 RID: 9554
		public CutsceneAsset m_hCutscene;

		// Token: 0x04002553 RID: 9555
		public Vector3 m_vPosition;

		// Token: 0x04002554 RID: 9556
		public Quaternion m_qRotation;

		// Token: 0x04002555 RID: 9557
		public CutsceneHandler.StartCutsceneFlags m_nStartCutsceneFlags;

		// Token: 0x04002556 RID: 9558
		public CutsceneHandler.RunningCutscene.CutsceneFlags m_nCutsceneFlags;

		// Token: 0x04002557 RID: 9559
		public Vector3? m_vMiniViewScreenWorldPos;

		// Token: 0x04002558 RID: 9560
		public uint m_nHandle;

		// Token: 0x04002559 RID: 9561
		public int m_nClipIndex;

		// Token: 0x0400255A RID: 9562
		public float m_fClipTime;

		// Token: 0x0400255B RID: 9563
		public int m_nCameraVariation = -1;

		// Token: 0x0400255C RID: 9564
		public int m_nInitialStartClipIndex;

		// Token: 0x0400255D RID: 9565
		public float m_fInitialStartClipTime;
	}
}
