using System;
using UnityEngine;

// Token: 0x02000107 RID: 263
public class MiniView
{
	// Token: 0x06000CA2 RID: 3234 RVA: 0x0005AB26 File Offset: 0x00058D26
	public void SetActiveMiniViewScreen(MiniViewScreen hMiniViewScreen)
	{
		this.m_hActiveMiniViewScreen = hMiniViewScreen;
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x0005AB2F File Offset: 0x00058D2F
	public MiniView(FuzzyLogic hLogic)
	{
		this.m_hTransitionCollection = new FuzzyTransitionCollection(FuzzyTransition.Target.MiniView, hLogic);
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0005AB6F File Offset: 0x00058D6F
	public CameraShakePreset.Collection GetCameraShakes()
	{
		return this.m_hCameraShakes;
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x0005AB78 File Offset: 0x00058D78
	public void ApplyCameraShake(CameraShakePreset.LayerMask nLayers)
	{
		Quaternion quaternion;
		if (this.m_hCameraShakes.Sample(nLayers, out quaternion))
		{
			this.m_hTransform.localRotation *= quaternion;
		}
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x0005ABAC File Offset: 0x00058DAC
	public bool HasOverrideComponent()
	{
		return !this.m_bForceDefaultBehavior && this.m_hOverrideComponent != null;
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x0005ABC4 File Offset: 0x00058DC4
	public void SetOverrideComponent(Component hOverrideComponent, bool bForce = false)
	{
		if (this.m_hOverrideComponent != hOverrideComponent || bForce)
		{
			this.m_hOverrideComponent = hOverrideComponent;
			this.m_hOverrideTransform = ((this.m_hOverrideComponent != null) ? this.m_hOverrideComponent.transform : null);
			this.m_hObserverOverride = this.m_hOverrideComponent as Observer;
			TransitionSettings transitionSettings = null;
			if (this.m_hObserverOverride != null)
			{
				transitionSettings = this.m_hObserverOverride.cameraTransition;
			}
			if (transitionSettings == null)
			{
				transitionSettings = LevelConfig.Active.gameplaySettings.defaultCameraZoneTransition;
			}
			if (!this.m_bForceDefaultBehavior)
			{
				this.SetTransition(transitionSettings, FuzzyTransition.TransitionType.Generic, 0f);
				if (MiniView.OnMiniViewOverrideChanged != null)
				{
					MiniView.OnMiniViewOverrideChanged(this, this.m_hOverrideComponent);
				}
			}
			this.SnapProjectionMatrix();
		}
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x0005AC82 File Offset: 0x00058E82
	public bool IsDefaultBehaviorForced()
	{
		return this.m_bForceDefaultBehavior;
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x0005AC8C File Offset: 0x00058E8C
	public void SetForceDefaultBehavior(bool bValue)
	{
		if (this.m_bForceDefaultBehavior != bValue)
		{
			this.m_bForceDefaultBehavior = bValue;
			if (this.m_bForceDefaultBehavior)
			{
				TransitionSettings defaultCameraZoneTransition = LevelConfig.Active.gameplaySettings.defaultCameraZoneTransition;
				this.SetTransition(defaultCameraZoneTransition, FuzzyTransition.TransitionType.Generic, 0f);
				if (MiniView.OnMiniViewOverrideChanged != null)
				{
					MiniView.OnMiniViewOverrideChanged(this, null);
					return;
				}
			}
			else
			{
				Component hOverrideComponent = this.m_hOverrideComponent;
				this.m_hOverrideComponent = null;
				this.SetOverrideComponent(hOverrideComponent, false);
			}
		}
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x0005ACF4 File Offset: 0x00058EF4
	public void ApplyOverrideComponentRenderSettings()
	{
		bool flag = false;
		TransitionSettings transitionSettings = null;
		bool flag2 = false;
		if (!this.m_bForceDefaultBehavior && !flag && this.m_hObserverOverride != null)
		{
			flag = true;
			this.m_hGlobalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.CustomMiniView, this.m_hObserverOverride.cameraFog);
			flag2 = this.m_hObserverOverride.isOrthographic;
			this.m_hCamera.orthographicSize = this.m_hObserverOverride.orthographicSize;
			this.m_hCamera.fieldOfView = this.m_hObserverOverride.cameraFOV;
		}
		if (!flag)
		{
			this.m_hCamera.fieldOfView = this.m_fDefaultFOV;
			this.m_hGlobalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.CustomMiniView, null);
		}
		this.m_hCamera.orthographic = flag2;
		this.SetTransition(transitionSettings, FuzzyTransition.TransitionType.Generic, 0f);
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x0005ADAC File Offset: 0x00058FAC
	public void SnapProjectionMatrix()
	{
		if (this.m_hScreenSpaceProjectionLocker != null)
		{
			this.m_hScreenSpaceProjectionLocker.SnapProjectionMatrix();
		}
	}

	// Token: 0x06000CAC RID: 3244 RVA: 0x0005ADC7 File Offset: 0x00058FC7
	public bool SetTransition(TransitionSettings hTransitionSettings, FuzzyTransition.TransitionType nTransitionType = FuzzyTransition.TransitionType.Generic, float fTime = 0f)
	{
		if (hTransitionSettings != null)
		{
			this.m_hTransitionCollection.Clear();
			return this.m_hTransitionCollection.StartTransition(hTransitionSettings, nTransitionType, TransitionSettings.RunningInstance.RunFlags.None, fTime);
		}
		return false;
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x0005ADEE File Offset: 0x00058FEE
	public void StopAllTransitionsOfType(FuzzyTransition.TransitionType nTransitionType, bool bStopAudio = false)
	{
		this.m_hTransitionCollection.StopAllTransitionsOfType(nTransitionType, bStopAudio);
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x0005ADFD File Offset: 0x00058FFD
	public void ClearTransitions()
	{
		this.m_hTransitionCollection.Clear();
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x0005AE0A File Offset: 0x0005900A
	public void UpdateTransitions(float fDeltaTime, bool bMenuTransitionsOnly)
	{
		this.m_hTransitionCollection.Update(fDeltaTime, bMenuTransitionsOnly);
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x0005AE19 File Offset: 0x00059019
	public bool GetObserverOverride(out Observer hObserver)
	{
		hObserver = this.m_hObserverOverride;
		return hObserver != null;
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x0005AE2B File Offset: 0x0005902B
	public bool GetMiniViewScreen(out MiniViewScreen hMiniViewScreen)
	{
		hMiniViewScreen = this.m_hActiveMiniViewScreen;
		return this.m_hActiveMiniViewScreen != null;
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x0005AE44 File Offset: 0x00059044
	public bool GetTransformFromOverride(out Vector3 vPosition, out Quaternion qRotation)
	{
		if (this.m_hOverrideComponent == null || this.m_bForceDefaultBehavior)
		{
			vPosition = Vector3.zero;
			qRotation = Quaternion.identity;
			return false;
		}
		if (this.m_hObserverOverride != null)
		{
			vPosition = this.m_hObserverOverride.GetAttachPos();
			qRotation = this.m_hObserverOverride.GetAttachRot();
			return true;
		}
		vPosition = this.m_hOverrideTransform.position;
		qRotation = this.m_hOverrideTransform.rotation;
		return true;
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x0005AED4 File Offset: 0x000590D4
	public void InitFromObject(GameObject hMiniViewObject)
	{
		this.m_hCamera = hMiniViewObject.GetComponent<Camera>();
		this.m_hTransform = this.m_hCamera.transform;
		this.m_hUIRenderer = this.m_hCamera.GetOrAddComponent<UIElementsRenderer>();
		this.m_hViewScript = hMiniViewObject.GetComponent<MiniViewCamera>();
		this.m_hScreenSpaceProjectionLocker = hMiniViewObject.GetComponent<ScreenSpaceTextureProjectionLocker>();
		this.m_hUIRenderer.AddOverViewCommandBuffers(this.m_hCamera, this.m_hCamera);
		this.m_vDefaultNearFar.x = this.m_hCamera.nearClipPlane;
		this.m_vDefaultNearFar.y = this.m_hCamera.farClipPlane;
		this.m_fDefaultFOV = this.m_hCamera.fieldOfView;
		this.m_hPostEffect = this.m_hCamera.GetComponent<GameViewPostEffect>();
		this.m_hBlurPostEffect = this.m_hCamera.GetComponent<BlurPostEffect>();
		this.m_hGlobalShaderParams = this.m_hCamera.GetComponent<GlobalShaderParams>();
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x0005AFB0 File Offset: 0x000591B0
	public void Reset()
	{
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		this.SetForceDefaultBehavior(false);
		if (this.m_hOverrideComponent != null)
		{
			this.SetOverrideComponent(null, false);
		}
		this.m_hGlobalShaderParams.ClearShaderParamsOverride();
		this.m_hGlobalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Normal, gameplaySettings.miniViewInactiveFog);
		this.SnapProjectionMatrix();
		this.m_hCameraShakes.Clear();
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x0005B010 File Offset: 0x00059210
	public void UpdateState(float fDeltaTime, bool bMiniViewEnabled, GlobalShaderParams.ShaderParamsOverride hGlobalShaderParamsOverride)
	{
		GameplaySettings gameplaySettings = LevelConfig.Active.gameplaySettings;
		this.m_hGlobalShaderParams.SetShaderParamsOverride(hGlobalShaderParamsOverride);
		if (bMiniViewEnabled)
		{
			this.m_hGlobalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Normal, gameplaySettings.miniViewActiveFog);
			this.m_fDefaultFOV = gameplaySettings.miniViewActiveFOV;
		}
		else
		{
			this.m_hGlobalShaderParams.SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride.Normal, gameplaySettings.miniViewInactiveFog);
			this.m_fDefaultFOV = gameplaySettings.miniViewInactiveFOV;
		}
		this.m_hGlobalShaderParams.SetActiveMiniViewScreen(this.m_hActiveMiniViewScreen);
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x0005B084 File Offset: 0x00059284
	public void ApplyEffects(bool bInAimMode, float fLookRotationSpeed)
	{
		TransitionSettings.Snapshot l_hSharedTempSnapshot = TransitionSettings.l_hSharedTempSnapshot;
		this.m_hTransitionCollection.GetSnapshot(TransitionSettings.SnapshotFilter.All, ref l_hSharedTempSnapshot);
		if (this.m_hOverrideComponent == null)
		{
			LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
			if (bInAimMode)
			{
				this.m_hGlobalShaderParams.SetAdditiveFogLength(0f);
			}
			else
			{
				float num = Mathf.Clamp01(fLookRotationSpeed / Mathf.Max(Mathf.Epsilon, loreleiSettings.miniViewCameraAdditiveMaxSpeed));
				TransitionSettings.Snapshot snapshot = l_hSharedTempSnapshot;
				snapshot.m_additiveValues.m_fAdditiveDistortStrength = snapshot.m_additiveValues.m_fAdditiveDistortStrength + num * loreleiSettings.miniViewCameraAdditiveDistort;
				this.m_hGlobalShaderParams.SetAdditiveFogLength(num * loreleiSettings.miniViewCameraAdditiveFogLength);
			}
		}
		else if (this.m_hObserverOverride != null)
		{
			RoomParent currentRoom = this.m_hObserverOverride.GetCurrentRoom();
			RoomCameraModifier.GameViewModifiers gameViewModifiers;
			if (currentRoom != null && currentRoom.GetMiniViewGameViewModifiers(out gameViewModifiers))
			{
				gameViewModifiers.AppendAdditiveValuesTo(ref l_hSharedTempSnapshot.m_additiveValues);
			}
		}
		l_hSharedTempSnapshot.ApplyGlobalShaderParams(this.m_hGlobalShaderParams);
		this.ApplyOverrideComponentRenderSettings();
		l_hSharedTempSnapshot.ApplyGameViewPostEffect(this.m_hPostEffect);
		if (this.m_hBlurPostEffect != null)
		{
			l_hSharedTempSnapshot.ApplyBlur(this.m_hBlurPostEffect);
		}
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x0005B184 File Offset: 0x00059384
	public bool TryGetCurrentRenderSetting(out FogSettings hRenderSettings)
	{
		hRenderSettings = ((this.m_hGlobalShaderParams != null) ? this.m_hGlobalShaderParams.GetCurrentRenderSettings() : null);
		return hRenderSettings != null;
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x0005B1AC File Offset: 0x000593AC
	public bool IsMainCameraMiniViewScreenActive()
	{
		return this.m_hActiveMiniViewScreen != null && this.m_hActiveMiniViewScreen.miniViewType == MiniViewScreen.MiniViewType.MainCamera;
	}

	// Token: 0x04000DA1 RID: 3489
	public MiniViewCamera m_hViewScript;

	// Token: 0x04000DA2 RID: 3490
	public Camera m_hCamera;

	// Token: 0x04000DA3 RID: 3491
	public Transform m_hTransform;

	// Token: 0x04000DA4 RID: 3492
	public ScreenSpaceTextureProjectionLocker m_hScreenSpaceProjectionLocker;

	// Token: 0x04000DA5 RID: 3493
	public GameViewPostEffect m_hPostEffect;

	// Token: 0x04000DA6 RID: 3494
	public BlurPostEffect m_hBlurPostEffect;

	// Token: 0x04000DA7 RID: 3495
	public GlobalShaderParams m_hGlobalShaderParams;

	// Token: 0x04000DA8 RID: 3496
	private FuzzyTransitionCollection m_hTransitionCollection;

	// Token: 0x04000DA9 RID: 3497
	public Vector2 m_vDefaultNearFar = new Vector2(0.3f, 100f);

	// Token: 0x04000DAA RID: 3498
	public UIElementsRenderer m_hUIRenderer;

	// Token: 0x04000DAB RID: 3499
	private Transform m_hOverrideTransform;

	// Token: 0x04000DAC RID: 3500
	private Component m_hOverrideComponent;

	// Token: 0x04000DAD RID: 3501
	private Observer m_hObserverOverride;

	// Token: 0x04000DAE RID: 3502
	private MiniViewScreen m_hActiveMiniViewScreen;

	// Token: 0x04000DAF RID: 3503
	private bool m_bForceDefaultBehavior;

	// Token: 0x04000DB0 RID: 3504
	private float m_fDefaultFOV = 55f;

	// Token: 0x04000DB1 RID: 3505
	private CameraShakePreset.Collection m_hCameraShakes = new CameraShakePreset.Collection();

	// Token: 0x04000DB2 RID: 3506
	public static Action<MiniView, Component> OnMiniViewOverrideChanged;
}
