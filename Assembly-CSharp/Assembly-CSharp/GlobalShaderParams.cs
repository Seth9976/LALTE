using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000085 RID: 133
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class GlobalShaderParams : MonoBehaviour
{
	// Token: 0x06000630 RID: 1584 RVA: 0x00028FE6 File Offset: 0x000271E6
	public void SetTransitionPlaneOverrideValues(Color cColor, float fBlend)
	{
		this.m_cTransitionPlaneOverrideColor = cColor;
		this.m_fTransitionPlaneOverrideBlend = fBlend;
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x00028FF6 File Offset: 0x000271F6
	public void SetActiveMiniViewScreen(MiniViewScreen hActiveMiniViewScreen)
	{
		this.m_hActiveMiniViewScreen = hActiveMiniViewScreen;
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x00028FFF File Offset: 0x000271FF
	private void BeginOverrideFarPlane(float fNewPlane)
	{
		if (!this.m_bIsOverridingFarPlane)
		{
			this.m_fFarPlaneOverrideBackup = this.m_hCamera.farClipPlane;
		}
		this.m_hCamera.farClipPlane = fNewPlane;
		this.m_bIsOverridingFarPlane = true;
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x0002902D File Offset: 0x0002722D
	private void EndOverrideFarPlane()
	{
		if (this.m_bIsOverridingFarPlane)
		{
			this.m_hCamera.farClipPlane = this.m_fFarPlaneOverrideBackup;
		}
		this.m_bIsOverridingFarPlane = false;
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0002904F File Offset: 0x0002724F
	public float GetFarPlane()
	{
		if (this.m_hShaderParamsOverride != null && this.m_hShaderParamsOverride.farClipOverride)
		{
			return this.m_hShaderParamsOverride.farClipPlane;
		}
		if (this.m_bIsOverridingFarPlane)
		{
			return this.m_fFarPlaneOverrideBackup;
		}
		return this.m_hCamera.farClipPlane;
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0002908C File Offset: 0x0002728C
	public FogSettings GetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride nRenderSettingOverride)
	{
		return this.m_hRenderSettingsOverrides[(int)nRenderSettingOverride];
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x00029096 File Offset: 0x00027296
	public void SetRenderSettingsOverride(GlobalShaderParams.RenderSettingOverride nRenderSettingOverride, FogSettings hSettings)
	{
		this.m_hRenderSettingsOverrides[(int)nRenderSettingOverride] = hSettings;
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x000290A1 File Offset: 0x000272A1
	public void ClearShaderParamsOverride()
	{
		this.m_hShaderParamsOverride = null;
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x000290AA File Offset: 0x000272AA
	public void SetShaderParamsOverride(GlobalShaderParams.ShaderParamsOverride hOverride)
	{
		this.m_hShaderParamsOverride = hOverride;
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x000290B4 File Offset: 0x000272B4
	public FogSettings GetCurrentRenderSettings()
	{
		GlobalShaderParams.RenderSettingOverride renderSettingOverride;
		return this.GetCurrentRenderSettings(out renderSettingOverride);
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x000290CC File Offset: 0x000272CC
	public FogSettings GetCurrentRenderSettings(out GlobalShaderParams.RenderSettingOverride nOverride)
	{
		nOverride = GlobalShaderParams.RenderSettingOverride.Count;
		FogSettings fogSettings = this.fogSettings;
		if (Application.isPlaying && UIElement_MenuSystem.UseMenuSystemOverrides())
		{
			if (this.m_hGameView != null)
			{
				FogSettings activeRenderSettings = UIElement_MenuSystem.GetActiveRenderSettings();
				if (activeRenderSettings != null)
				{
					nOverride = GlobalShaderParams.RenderSettingOverride.Menu;
					return activeRenderSettings;
				}
			}
		}
		else
		{
			if (Application.isPlaying && this.m_hActiveMiniViewScreen != null && this.m_hActiveMiniViewScreen.miniViewType == MiniViewScreen.MiniViewType.MainCamera)
			{
				if (this.m_hActiveMiniViewScreen.renderSettings != null)
				{
					return this.m_hActiveMiniViewScreen.renderSettings;
				}
				GlobalShaderParams globalShaderParams = SGFW.GameLogic.LevelLogic.GetLevelCameraInst().GetGlobalShaderParams();
				if (globalShaderParams != null)
				{
					return globalShaderParams.GetCurrentRenderSettings();
				}
			}
			for (int i = 7; i >= 0; i--)
			{
				if (this.m_hRenderSettingsOverrides[i] != null)
				{
					nOverride = (GlobalShaderParams.RenderSettingOverride)i;
					fogSettings = this.m_hRenderSettingsOverrides[i];
					break;
				}
			}
		}
		return fogSettings;
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x000291A6 File Offset: 0x000273A6
	public void ClearDynamicValues()
	{
		this.m_hDynamicRenderParams.Clear();
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x000291B3 File Offset: 0x000273B3
	public void SetAdditiveFogLength(float fValue)
	{
		this.m_hDynamicRenderParams.m_fAdditiveFogLength = fValue;
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x000291C1 File Offset: 0x000273C1
	public void SetAdditiveDistortStrength(float fValue)
	{
		this.m_hDynamicRenderParams.m_fAdditiveDistortStrength = fValue;
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x000291CF File Offset: 0x000273CF
	public void SetAdditiveBloomIntensity(float fValue)
	{
		this.m_hDynamicRenderParams.m_fAdditiveBloomIntensity = fValue;
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x000291DD File Offset: 0x000273DD
	public void SetAdditiveVignetteIntensity(float fValue)
	{
		this.m_hDynamicRenderParams.m_fAdditiveVignetteIntensity = fValue;
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x000291EB File Offset: 0x000273EB
	public void SetBloomOverrideParams(Color cColor, float fAmount)
	{
		this.m_hDynamicRenderParams.m_cBloomOverrideColor = cColor;
		this.m_hDynamicRenderParams.m_fBloomOverrideColorAmount = fAmount;
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x00029205 File Offset: 0x00027405
	public void SetAdditivePixelScaling(float fValue)
	{
		this.m_hDynamicRenderParams.m_fAdditivePixelScaling = fValue;
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x00029213 File Offset: 0x00027413
	public void SetFrameRateOverride(int nValue)
	{
		this.m_hDynamicRenderParams.m_nFrameRateOverride = nValue;
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x00029224 File Offset: 0x00027424
	public void ApplyGameViewTransform(float fTrackTime)
	{
		FogSettings currentRenderSettings = this.GetCurrentRenderSettings();
		if (currentRenderSettings != null && this.m_hGameView != null)
		{
			currentRenderSettings.ApplyGameViewTransform(this.m_hGameView, fTrackTime);
		}
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x00029258 File Offset: 0x00027458
	public int GetCullingMask()
	{
		FogSettings currentRenderSettings = this.GetCurrentRenderSettings();
		if (!(currentRenderSettings != null))
		{
			return this.m_hCamera.cullingMask;
		}
		return currentRenderSettings.cullingMask.value;
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x0002928C File Offset: 0x0002748C
	public void GetFrustumPlanes(Plane[] hFrustumPlanes)
	{
		float farClipPlane = this.m_hCamera.farClipPlane;
		if (this.m_hShaderParamsOverride != null && this.m_hShaderParamsOverride.farClipOverride)
		{
			this.m_hCamera.farClipPlane = this.m_hShaderParamsOverride.farClipPlane;
		}
		GeometryUtility.CalculateFrustumPlanes(this.m_hCamera, hFrustumPlanes);
		this.m_hCamera.farClipPlane = farClipPlane;
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x000292E8 File Offset: 0x000274E8
	private bool ApplyCurrentRenderSetting()
	{
		GlobalShaderParams.RenderSettingOverride renderSettingOverride;
		FogSettings currentRenderSettings = this.GetCurrentRenderSettings(out renderSettingOverride);
		if (this.m_hLastRenderSettings != currentRenderSettings)
		{
			this.m_hDynamicRenderParams.ClearTime();
			this.m_hLastRenderSettings = currentRenderSettings;
		}
		CharacterVisualMode.Mode mode = CharacterVisualMode.Mode.DoNotOverride;
		CharacterVisualMode.Mode mode2 = CharacterVisualMode.Mode.DoNotOverride;
		if (this.m_hGameViewPostEffect != null && Application.isPlaying)
		{
			SGGlobalRenderSettings.GetInstance().CalculateMiniViewUVScaling();
		}
		if (currentRenderSettings != null)
		{
			float deltaTime = Time.deltaTime;
			mode = currentRenderSettings.rudiVisualMode;
			mode2 = currentRenderSettings.loreleiVisualMode;
			if (this.m_hGameView != null)
			{
				this.m_hGameView.SetFilterMode(currentRenderSettings.gameViewFilterMode);
			}
			currentRenderSettings.TickDynamicParams(this.m_hDynamicRenderParams, deltaTime);
			this.m_hDynamicRenderParams.m_fFogColorAdditive = this.fogColorAdditive;
			currentRenderSettings.ApplyGlobal(this.m_hCamera, this.m_hDynamicRenderParams, this.m_hShaderParamsOverride);
			if (this.m_hShaderParamsOverride != null)
			{
				if (this.m_hShaderParamsOverride.rudiVisualMode != CharacterVisualMode.Mode.DoNotOverride)
				{
					mode = this.m_hShaderParamsOverride.rudiVisualMode;
				}
				if (this.m_hShaderParamsOverride.loreleiVisualMode != CharacterVisualMode.Mode.DoNotOverride)
				{
					mode2 = this.m_hShaderParamsOverride.loreleiVisualMode;
				}
			}
			if (this.m_hGameViewPostEffect != null)
			{
				currentRenderSettings.ApplyGameViewSettings(this.m_hDynamicRenderParams, this.m_hGameViewPostEffect);
			}
			else if (this.m_hGameView != null)
			{
				currentRenderSettings.ApplyGameViewSettings(this.m_hDynamicRenderParams, this.m_hGameView);
				ContemplateLogic instance = ContemplateLogic.Instance;
				if (renderSettingOverride != GlobalShaderParams.RenderSettingOverride.Menu && instance != null && instance.IsContemplateInProgress() && !instance.IsByteSeyesActive())
				{
					instance.ApplyNoiseClearMaterialProperties(this.m_hGameView.GetNoiseClearMaterial(), this.m_hGameView.GetOriginalNoiseClearMaterial());
				}
			}
			if (Application.isPlaying)
			{
				if (FuzzyGameState.RudiState.l_hRudiInstance != null)
				{
					FuzzyGameState.RudiState.l_hRudiInstance.RequestVisualMode(mode);
				}
				if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
				{
					FuzzyGameState.LoreleiState.l_hLoreleiInstance.RequestVisualMode(mode2);
				}
			}
			return true;
		}
		if (this.m_hGameView != null)
		{
			this.m_hGameView.SetFilterMode(FilterMode.Point);
		}
		if (Application.isPlaying)
		{
			if (FuzzyGameState.RudiState.l_hRudiInstance != null)
			{
				FuzzyGameState.RudiState.l_hRudiInstance.RequestVisualMode(mode);
			}
			if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
			{
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.RequestVisualMode(mode2);
			}
		}
		return false;
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x000294F4 File Offset: 0x000276F4
	private void SetParameters()
	{
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		Shader.SetGlobalTexture(GlobalShaderParams.ShaderParams.SGOverrideSpotlightAttenuation, this.spotAttenuationCurve.GetTexture());
		Shader.SetGlobalTexture(GlobalShaderParams.ShaderParams.SGOverridePointlightAttenuation, this.pointAttenuationCurve.GetTexture());
		if (!this.ApplyCurrentRenderSetting())
		{
			Color color = this.fogColor.paramValue + new Color(this.fogColorAdditive, this.fogColorAdditive, this.fogColorAdditive);
			Shader.SetGlobalTexture(GlobalShaderParams.ShaderParams.FogCurve, this.fogCurve.GetTexture());
			this.fogStart.ApplyGlobal();
			this.fogEnd.ApplyGlobal();
			Shader.SetGlobalColor(this.fogColor.GetParamID(), color);
			float num = this.fogEnd.paramValue - this.fogStart.paramValue;
			Shader.SetGlobalFloat(GlobalShaderParams.ShaderParams.FogRange, num);
			Shader.SetGlobalFloat(GlobalShaderParams.ShaderParams.InvFogRange, 1f / num);
			this.m_hCamera.backgroundColor = color;
		}
		this.lightGradient.ApplyGlobal();
		if (Application.isPlaying)
		{
			bool flag = true;
			BlurPostEffect blurPostEffect;
			if (base.TryGetComponent<BlurPostEffect>(out blurPostEffect))
			{
				blurPostEffect.enabled = blurPostEffect.PrepareFrameCheckEnabled();
				if (!blurPostEffect.WantPostProcessingStackBlur())
				{
					flag = false;
				}
			}
			if (this.m_hGameViewPostEffect != null)
			{
				flag = false;
			}
			PostProcessLayer postProcessLayer;
			if (base.TryGetComponent<PostProcessLayer>(out postProcessLayer))
			{
				postProcessLayer.finalBlitToCameraTarget = flag;
			}
		}
		if (this.m_hActiveMiniViewScreen != null && this.m_hActiveMiniViewScreen.miniViewType == MiniViewScreen.MiniViewType.MainCamera)
		{
			Camera mainCamera = SGFW.GameLogic.LevelLogic.GetMainCamera();
			this.m_hCamera.fieldOfView = mainCamera.fieldOfView;
			this.m_hCamera.orthographic = mainCamera.orthographic;
			this.m_hCamera.orthographicSize = mainCamera.orthographicSize;
			Transform transform = mainCamera.transform;
			base.transform.SetPositionAndRotation(transform.position, transform.rotation);
			GlobalShaderParams globalShaderParams;
			if (mainCamera.TryGetComponent<GlobalShaderParams>(out globalShaderParams))
			{
				this.BeginOverrideFarPlane(globalShaderParams.GetFarPlane());
			}
		}
		this.ApplyAlternateLight();
	}

	// Token: 0x06000648 RID: 1608 RVA: 0x000296F3 File Offset: 0x000278F3
	private Light GetAlternateLight()
	{
		return this.alternateLight;
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x000296FC File Offset: 0x000278FC
	private void ApplyAlternateLight()
	{
		Light light = this.GetAlternateLight();
		if (light != null)
		{
			Vector3 vector;
			Quaternion quaternion3;
			Quaternion quaternion4;
			if (this.keepOnlyCameraRotationY)
			{
				Quaternion quaternion;
				Quaternion quaternion2;
				if (Application.isPlaying && CutsceneHandler.Instance.IsCutsceneAlternateLightOverrideInProgress(out quaternion))
				{
					vector = quaternion * Vector3.forward;
				}
				else if (Application.isPlaying && InteractHandler.Instance.IsSubtitleAlternateLightOverrideInProgress(out quaternion2))
				{
					vector = quaternion2 * Vector3.forward;
				}
				else
				{
					vector = light.transform.localRotation * Vector3.forward;
				}
				Vector3 forward = base.transform.forward;
				forward.y = 0f;
				forward.Normalize();
				vector = Quaternion.LookRotation(forward, Vector3.up) * vector;
			}
			else if (Application.isPlaying && CutsceneHandler.Instance.IsCutsceneAlternateLightOverrideInProgress(out quaternion3))
			{
				vector = base.transform.rotation * quaternion3 * Vector3.forward;
			}
			else if (Application.isPlaying && InteractHandler.Instance.IsSubtitleAlternateLightOverrideInProgress(out quaternion4))
			{
				vector = base.transform.rotation * quaternion4 * Vector3.forward;
			}
			else
			{
				vector = light.transform.forward;
			}
			Vector4 vector2 = vector;
			vector2.w = 1f;
			Color color = light.color * light.intensity;
			Shader.SetGlobalVector(SGShaderParam.SGLightDirectionOverride0, vector2);
			Shader.SetGlobalColor(SGShaderParam.SGLightColorOverride0, color);
		}
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x0002986C File Offset: 0x00027A6C
	private void Awake()
	{
		this.m_hCamera = base.GetComponent<Camera>();
		this.m_hGameViewPostEffect = base.GetComponent<GameViewPostEffect>();
		this.m_hDummyRenderTexture = new RenderTexture(512, 512, 16);
		this.m_hFogPlaneCommandBuffer = new CommandBuffer();
		this.m_hFogPlaneCommandBuffer.name = "Fog Plane";
		this.fogCurve.OnAwake();
		this.fogCurve.SetName(base.name + "_fogCurve");
		this.spotAttenuationCurve.OnAwake();
		this.spotAttenuationCurve.SetName(base.name + "_spotAttenuationCurve");
		this.pointAttenuationCurve.OnAwake();
		this.pointAttenuationCurve.SetName(base.name + "_pointAttenuationCurve");
		BlurPostEffect blurPostEffect;
		if (base.TryGetComponent<BlurPostEffect>(out blurPostEffect))
		{
			blurPostEffect.Init();
		}
		if (this.m_hFogFillMaterial == null)
		{
			this.m_hFogFillMaterial = new Material(Shader.Find("Hidden/FogFill"));
		}
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x00029968 File Offset: 0x00027B68
	public void SetGameViewInstance(SGGameView hGameview)
	{
		if (this.m_hGameViewPostEffect == null && !base.TryGetComponent<GameViewPostEffect>(out this.m_hGameViewPostEffect))
		{
			this.m_hGameView = hGameview;
		}
	}

	// Token: 0x0600064C RID: 1612 RVA: 0x00029990 File Offset: 0x00027B90
	private void OnDestroy()
	{
		this.fogCurve.OnDestroy();
		this.spotAttenuationCurve.OnDestroy();
		this.pointAttenuationCurve.OnDestroy();
		GlobalShaderParams.SafeDestroy<Material>(ref this.m_hFogFillMaterial);
		GlobalShaderParams.SafeDestroy<RenderTexture>(ref this.m_hDummyRenderTexture);
		if (this.m_hFogPlaneCommandBuffer != null)
		{
			this.m_hFogPlaneCommandBuffer.Dispose();
		}
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x000299E7 File Offset: 0x00027BE7
	private static void SafeDestroy<ObjectType>(ref ObjectType hObject) where ObjectType : global::UnityEngine.Object
	{
		if (hObject != null)
		{
			global::UnityEngine.Object.Destroy(hObject);
			hObject = default(ObjectType);
		}
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x00029A14 File Offset: 0x00027C14
	private void ApplyFogFillParams(MaterialProperties hMaterialProperties)
	{
		Vector2 vector = Vector2.zero;
		if (hMaterialProperties.texture.IsSet())
		{
			Shader.SetGlobalTexture("_MainTex_FogFill", hMaterialProperties.texture.paramValue);
			Texture2D texture2D = hMaterialProperties.texture.paramValue as Texture2D;
			if (texture2D != null)
			{
				vector = MaterialProperties.GetTextureFormatMaskFromFormat(texture2D.format);
			}
		}
		Shader.SetGlobalVector("_MainTex_FogFill_FormatMask", vector);
		Shader.SetGlobalVector("_MainTex_FogFill_ST", hMaterialProperties.textureTilingOffset.GetParamValueForShader());
		Shader.SetGlobalFloat("_MainTexRotation_FogFill", hMaterialProperties.textureRotation.paramValue);
		Shader.SetGlobalColor("_ColorTarget_FogFill", hMaterialProperties.colorTarget.paramValue);
		Shader.SetGlobalFloat("_ColorTargetLerp_FogFill", hMaterialProperties.colorTargetLerp.paramValue);
		Shader.SetGlobalColor("_SGMultiplyColor_FogFill", hMaterialProperties.colorMultiply.paramValue);
		Shader.SetGlobalVector("_MainTexScrollSpeed_FogFill", hMaterialProperties.textureScrollSpeed.paramValue);
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x00029B02 File Offset: 0x00027D02
	public void ForceRenderFrame()
	{
		this.m_fNextRenderTime = -1f;
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x00029B10 File Offset: 0x00027D10
	private void UpdateSteppedFrameRate()
	{
		FogSettings currentRenderSettings = this.GetCurrentRenderSettings();
		RenderTexture targetTexture = this.m_hCamera.targetTexture;
		bool flag = true;
		if (targetTexture != null && currentRenderSettings != null)
		{
			Vector2Int vector2Int = new Vector2Int(targetTexture.width, targetTexture.height);
			int num = currentRenderSettings.frameRate;
			if (this.m_hDynamicRenderParams.m_nFrameRateOverride > 0)
			{
				num = this.m_hDynamicRenderParams.m_nFrameRateOverride;
			}
			if (this.m_hLastRenderSettings == currentRenderSettings && vector2Int == this.m_vLastRenderTargetSize && num > 0)
			{
				float unscaledTime = Time.unscaledTime;
				flag = unscaledTime > this.m_fNextRenderTime || this.m_nLastFrameRateOverride != num;
				if (flag)
				{
					this.m_fNextRenderTime = unscaledTime + 1f / (float)num;
				}
			}
			else
			{
				this.m_fNextRenderTime = -1f;
			}
			this.m_vLastRenderTargetSize = vector2Int;
			this.m_nLastFrameRateOverride = num;
		}
		else
		{
			this.m_fNextRenderTime = -1f;
		}
		if (!flag)
		{
			if (this.m_hDummyRenderTexture.width != targetTexture.width || this.m_hDummyRenderTexture.height != targetTexture.height)
			{
				this.m_hDummyRenderTexture.Release();
				this.m_hDummyRenderTexture.width = targetTexture.width;
				this.m_hDummyRenderTexture.height = targetTexture.height;
				this.m_hDummyRenderTexture.Create();
			}
			this.m_hCamera.targetTexture = this.m_hDummyRenderTexture;
		}
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x00029C74 File Offset: 0x00027E74
	public void ApplyCameraParams()
	{
		if (this.m_hShaderParamsOverride != null && this.m_hShaderParamsOverride.farClipOverride)
		{
			this.BeginOverrideFarPlane(Mathf.Max(this.m_hCamera.nearClipPlane + 0.01f, this.m_hShaderParamsOverride.farClipPlane));
		}
		else
		{
			this.EndOverrideFarPlane();
		}
		FogSettings currentRenderSettings = this.GetCurrentRenderSettings();
		if (currentRenderSettings != null)
		{
			this.m_hCamera.cullingMask = currentRenderSettings.cullingMask.value;
		}
		if (this.m_hActiveMiniViewScreen != null && this.m_hActiveMiniViewScreen.miniViewType == MiniViewScreen.MiniViewType.MainCamera)
		{
			Camera mainCamera = SGFW.GameLogic.LevelLogic.GetMainCamera();
			this.m_hCamera.fieldOfView = mainCamera.fieldOfView;
			this.m_hCamera.orthographic = mainCamera.orthographic;
			this.m_hCamera.orthographicSize = mainCamera.orthographicSize;
			Transform transform = mainCamera.transform;
			base.transform.SetPositionAndRotation(transform.position, transform.rotation);
			GlobalShaderParams globalShaderParams;
			if (mainCamera.TryGetComponent<GlobalShaderParams>(out globalShaderParams))
			{
				this.BeginOverrideFarPlane(globalShaderParams.GetFarPlane());
			}
		}
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x00029D84 File Offset: 0x00027F84
	private void OnPreCull()
	{
		this.SetParameters();
		if (this.m_hGameView != null)
		{
			if (Application.isPlaying && UIElement_MenuSystem.UseMenuSystemOverrides())
			{
				this.m_hGameView.SetTransitionPlaneOverrideValues(Color.black, 0f);
			}
			else
			{
				this.m_hGameView.SetTransitionPlaneOverrideValues(this.m_cTransitionPlaneOverrideColor, this.m_fTransitionPlaneOverrideBlend);
			}
		}
		if (this.m_hFogFillMaterial == null)
		{
			this.m_hFogFillMaterial = new Material(Shader.Find("Hidden/FogFill"));
		}
		if (this.m_hShaderParamsOverride != null && this.m_hShaderParamsOverride.farClipOverride)
		{
			this.BeginOverrideFarPlane(Mathf.Max(this.m_hCamera.nearClipPlane + 0.01f, this.m_hShaderParamsOverride.farClipPlane));
		}
		GlobalShaderParams.RenderSettingOverride renderSettingOverride;
		FogSettings currentRenderSettings = this.GetCurrentRenderSettings(out renderSettingOverride);
		if (Application.isPlaying)
		{
			this.UpdateSteppedFrameRate();
		}
		MaterialProperties materialProperties = null;
		if (currentRenderSettings != null)
		{
			RoomParent roomParent = FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
			if (Application.isPlaying)
			{
				FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
				if (levelLogic != null)
				{
					PuzzleView activePuzzleView = levelLogic.GetActivePuzzleView();
					SGGameCamera levelCameraInst = levelLogic.GetLevelCameraInst();
					RoomParent roomParent2 = levelLogic.FindRoomParentForCamera_OnlyVisibleList(this.m_hCamera);
					if (roomParent2 != null)
					{
						roomParent = roomParent2;
					}
					GlobalShaderParams.l_hTempRoomParentList.Clear();
					levelLogic.FindRoomParentsForCamera_OnlyVisibleList(this.m_hCamera, GlobalShaderParams.l_hTempRoomParentList);
					levelLogic.ApplyPosersVisualModeFromRenderSettings(GlobalShaderParams.l_hTempRoomParentList, currentRenderSettings, this.m_hShaderParamsOverride);
					GlobalShaderParams.l_hTempRoomParentList.Clear();
					if (roomParent != null && levelCameraInst != null)
					{
						Light light = levelCameraInst.GetLight();
						if (light != null)
						{
							RoomParent roomParent3 = ((activePuzzleView != null) ? SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(activePuzzleView.transform) : null);
							Quaternion quaternion;
							Vector3 vector;
							if (activePuzzleView != null && roomParent3 == roomParent2 && activePuzzleView.useMainDirectionalLightRotationOverride)
							{
								roomParent.ApplyRoomLight(light, new Quaternion?(Quaternion.Euler(activePuzzleView.mainDirectionalLightRotation)));
							}
							else if (CutsceneHandler.Instance.IsCutsceneDirectionalLightOverrideInProgress(out quaternion))
							{
								roomParent.ApplyRoomLight(light, new Quaternion?(quaternion));
							}
							else if (InteractHandler.Instance.IsSubtitleDirectionalLightOverrideInProgress(out vector))
							{
								roomParent.ApplyRoomLight(light, new Quaternion?(Quaternion.Euler(vector)));
							}
							else if (this.m_hShaderParamsOverride != null && this.m_hShaderParamsOverride.directionalLightOverride)
							{
								roomParent.ApplyRoomLight(light, new Quaternion?(Quaternion.Euler(this.m_hShaderParamsOverride.directionalLightRotation + roomParent.GetVolumeModifierAdditiveLightRotation())));
							}
							else
							{
								roomParent.ApplyRoomLight(light, null);
							}
						}
					}
				}
			}
			if (this.m_hShaderParamsOverride != null && this.m_hShaderParamsOverride.backgroundImage != null)
			{
				materialProperties = this.m_hShaderParamsOverride.backgroundImage;
			}
			else if (currentRenderSettings.backgroundImage != null)
			{
				materialProperties = currentRenderSettings.backgroundImage;
			}
			else if (currentRenderSettings.useRoomMaterialPropertiesAsClear)
			{
				if (currentRenderSettings.useLoreleiRoomInsteadOfCamera && FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null)
				{
					roomParent = FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
				}
				if (roomParent != null)
				{
					materialProperties = roomParent.backgroundMaterialProperties;
				}
			}
			if (this.m_hGameView != null && renderSettingOverride != GlobalShaderParams.RenderSettingOverride.Menu)
			{
				ContemplateLogic instance = ContemplateLogic.Instance;
				if (instance != null && instance.IsContemplateInProgress())
				{
					MaterialProperties mainUIBackgroundImageOverride = instance.GetMainUIBackgroundImageOverride();
					if (mainUIBackgroundImageOverride != null)
					{
						materialProperties = mainUIBackgroundImageOverride;
					}
				}
			}
		}
		this.StartPreCullJobs();
		if (materialProperties != null)
		{
			Shader.EnableKeyword("SG_USE_BACKGROUND_IMAGE");
			this.ApplyFogFillParams(materialProperties);
		}
		else
		{
			Shader.DisableKeyword("SG_USE_BACKGROUND_IMAGE");
		}
		LayerMask.NameToLayer("Water");
		if (this.m_hFogPlaneCommandBuffer != null)
		{
			this.m_hFogPlaneCommandBuffer.Clear();
			if (currentRenderSettings != null && currentRenderSettings.showFogPlane)
			{
				Matrix4x4 matrix4x;
				SGHelpers.CameraUtils.GetFullscreenQuadTransform(this.m_hCamera, out matrix4x, 0.01f);
				this.m_hFogPlaneCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), matrix4x, this.m_hFogFillMaterial);
			}
		}
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0002A131 File Offset: 0x00028331
	private void StartPreCullJobs()
	{
		if (Application.isPlaying)
		{
			SGFW.GameLogic.StartPreCullJobs(this.m_hCamera);
		}
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x0002A14A File Offset: 0x0002834A
	private void OnPostRender()
	{
		this.EndOverrideFarPlane();
		Shader.DisableKeyword("SG_USE_BACKGROUND_IMAGE");
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x0002A15C File Offset: 0x0002835C
	private void OnEnable()
	{
		this.ApplyAlternateLight();
		if (this.m_hFogPlaneCommandBuffer == null)
		{
			this.m_hFogPlaneCommandBuffer = new CommandBuffer();
			this.m_hFogPlaneCommandBuffer.name = "Fog Plane";
		}
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		if (this.m_hFogFillMaterial == null)
		{
			this.m_hFogFillMaterial = new Material(Shader.Find("Hidden/FogFill"));
		}
		BlurPostEffect blurPostEffect;
		if (base.TryGetComponent<BlurPostEffect>(out blurPostEffect))
		{
			blurPostEffect.Init();
		}
		if (this.m_hCamera != null)
		{
			this.m_hCamera.rect = new Rect(0f, 0f, 1f, 1f);
		}
		if (this.m_hCamera != null)
		{
			this.m_hCamera.AddCommandBuffer(CameraEvent.AfterForwardOpaque, this.m_hFogPlaneCommandBuffer);
		}
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x0002A232 File Offset: 0x00028432
	private void OnDisable()
	{
		if (this.m_hCamera != null)
		{
			this.m_hCamera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, this.m_hFogPlaneCommandBuffer);
		}
	}

	// Token: 0x0400075E RID: 1886
	private static List<RoomParent> l_hTempRoomParentList = new List<RoomParent>();

	// Token: 0x0400075F RID: 1887
	private Camera m_hCamera;

	// Token: 0x04000760 RID: 1888
	private CommandBuffer m_hFogPlaneCommandBuffer;

	// Token: 0x04000761 RID: 1889
	[Header("Lights")]
	public SGShaderParamTexture lightGradient = new SGShaderParamTexture("_LightGradient");

	// Token: 0x04000762 RID: 1890
	public Light alternateLight;

	// Token: 0x04000763 RID: 1891
	public bool keepOnlyCameraRotationY = true;

	// Token: 0x04000764 RID: 1892
	public SGGradientCurveLightAttenuation spotAttenuationCurve = new SGGradientCurveLightAttenuation(1024, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

	// Token: 0x04000765 RID: 1893
	public SGGradientCurveLightAttenuation pointAttenuationCurve = new SGGradientCurveLightAttenuation(1024, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

	// Token: 0x04000766 RID: 1894
	[Header("Fog")]
	[InlineEditableScriptableObject]
	public FogSettings fogSettings;

	// Token: 0x04000767 RID: 1895
	[NonSerialized]
	private FogSettings[] m_hRenderSettingsOverrides = new FogSettings[8];

	// Token: 0x04000768 RID: 1896
	[Header("Fog (old)")]
	public SGShaderParamFloat fogStart = new SGShaderParamFloat("_FogStart", 0f);

	// Token: 0x04000769 RID: 1897
	public SGShaderParamFloat fogEnd = new SGShaderParamFloat("_FogEnd", 50f);

	// Token: 0x0400076A RID: 1898
	public SGShaderParamColor fogColor = new SGShaderParamColor("_FogColor", Color.black);

	// Token: 0x0400076B RID: 1899
	public SGGradientCurveTexture fogCurve = new SGGradientCurveTexture(256, null);

	// Token: 0x0400076C RID: 1900
	[Range(-10f, 10f)]
	public float fogColorAdditive;

	// Token: 0x0400076D RID: 1901
	private SGGameView m_hGameView;

	// Token: 0x0400076E RID: 1902
	private GameViewPostEffect m_hGameViewPostEffect;

	// Token: 0x0400076F RID: 1903
	private FogSettings.DynamicParams m_hDynamicRenderParams = new FogSettings.DynamicParams();

	// Token: 0x04000770 RID: 1904
	private bool m_bIsOverridingFarPlane;

	// Token: 0x04000771 RID: 1905
	private float m_fFarPlaneOverrideBackup;

	// Token: 0x04000772 RID: 1906
	private MiniViewScreen m_hActiveMiniViewScreen;

	// Token: 0x04000773 RID: 1907
	private Color m_cTransitionPlaneOverrideColor = Color.black;

	// Token: 0x04000774 RID: 1908
	private float m_fTransitionPlaneOverrideBlend;

	// Token: 0x04000775 RID: 1909
	private GlobalShaderParams.ShaderParamsOverride m_hShaderParamsOverride;

	// Token: 0x04000776 RID: 1910
	private Material m_hFogFillMaterial;

	// Token: 0x04000777 RID: 1911
	private FogSettings m_hLastRenderSettings;

	// Token: 0x04000778 RID: 1912
	private Vector2Int m_vLastRenderTargetSize = Vector2Int.zero;

	// Token: 0x04000779 RID: 1913
	private int m_nLastFrameRateOverride;

	// Token: 0x0400077A RID: 1914
	private RenderTexture m_hDummyRenderTexture;

	// Token: 0x0400077B RID: 1915
	private float m_fNextRenderTime = -1f;

	// Token: 0x02000280 RID: 640
	private static class ShaderParams
	{
		// Token: 0x04002276 RID: 8822
		public static int FogRange = Shader.PropertyToID("_FogRange");

		// Token: 0x04002277 RID: 8823
		public static int InvFogRange = Shader.PropertyToID("_InvFogRange");

		// Token: 0x04002278 RID: 8824
		public static int FogCurve = Shader.PropertyToID("_FogCurve");

		// Token: 0x04002279 RID: 8825
		public static int SGOverrideSpotlightAttenuation = Shader.PropertyToID("_SGOverrideSpotlightAttenuation");

		// Token: 0x0400227A RID: 8826
		public static int SGOverridePointlightAttenuation = Shader.PropertyToID("_SGOverridePointlightAttenuation");
	}

	// Token: 0x02000281 RID: 641
	public enum RenderSettingOverride
	{
		// Token: 0x0400227C RID: 8828
		Normal,
		// Token: 0x0400227D RID: 8829
		Observer,
		// Token: 0x0400227E RID: 8830
		Color,
		// Token: 0x0400227F RID: 8831
		Camera,
		// Token: 0x04002280 RID: 8832
		Interact,
		// Token: 0x04002281 RID: 8833
		CustomMiniView,
		// Token: 0x04002282 RID: 8834
		ObserverCutscene,
		// Token: 0x04002283 RID: 8835
		Max,
		// Token: 0x04002284 RID: 8836
		Count,
		// Token: 0x04002285 RID: 8837
		Menu
	}

	// Token: 0x02000282 RID: 642
	[Serializable]
	public class ShaderParamsOverride
	{
		// Token: 0x04002286 RID: 8838
		public MaterialProperties backgroundImage;

		// Token: 0x04002287 RID: 8839
		public bool fogOverride;

		// Token: 0x04002288 RID: 8840
		public float fogStart;

		// Token: 0x04002289 RID: 8841
		public float fogEnd = 50f;

		// Token: 0x0400228A RID: 8842
		public bool directionalLightOverride;

		// Token: 0x0400228B RID: 8843
		public Vector3 directionalLightRotation = new Vector3(45f, 45f, 45f);

		// Token: 0x0400228C RID: 8844
		public bool farClipOverride;

		// Token: 0x0400228D RID: 8845
		public float farClipPlane = 50f;

		// Token: 0x0400228E RID: 8846
		public bool vignetteFollowLoreleiOverride;

		// Token: 0x0400228F RID: 8847
		[Range(0f, 1f)]
		public float vignetteFollowLoreleiX;

		// Token: 0x04002290 RID: 8848
		[Range(0f, 1f)]
		public float vignetteFollowLoreleiY;

		// Token: 0x04002291 RID: 8849
		public CharacterVisualMode.Mode loreleiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002292 RID: 8850
		public CharacterVisualMode.Mode rudiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002293 RID: 8851
		public CharacterVisualMode.Mode poserLoreleiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002294 RID: 8852
		public CharacterVisualMode.Mode poserRenzoVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002295 RID: 8853
		public CharacterVisualMode.Mode poserLorenzoVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002296 RID: 8854
		public CharacterVisualMode.Mode poserRenateVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002297 RID: 8855
		public CharacterVisualMode.Mode poserRudiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002298 RID: 8856
		public CharacterVisualMode.Mode poserLoreleiOldVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x04002299 RID: 8857
		public CharacterVisualMode.Mode poserOwlGirlVisualMode = CharacterVisualMode.Mode.DoNotOverride;

		// Token: 0x0400229A RID: 8858
		[Header("Mini View")]
		public bool overrideMiniViewResolution;

		// Token: 0x0400229B RID: 8859
		public GameplaySettings.MiniViewResolution miniViewResolution = GameplaySettings.MiniViewResolution.Low;
	}
}
