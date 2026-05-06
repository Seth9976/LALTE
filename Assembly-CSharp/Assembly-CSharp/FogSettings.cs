using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200016A RID: 362
[CreateAssetMenu(fileName = "New Render Settings", menuName = "Perspective Asset/Render Settings Preset", order = -500)]
[SGLibraryMultiSelect]
public class FogSettings : ScriptableObject
{
	// Token: 0x060011A8 RID: 4520 RVA: 0x00091010 File Offset: 0x0008F210
	public void TickDynamicParams(FogSettings.DynamicParams hDynamicParams, float fDeltaTime)
	{
		hDynamicParams.m_fRuntime += fDeltaTime;
		float num = this.gameViewBlurJitterStrength;
		if (!SGHelpers.Jitter.GetInterpolatedRandomValueFromFrequency(hDynamicParams.m_fRuntime, this.gameViewBlurJitterFrequency, this.gameViewBlur - num, this.gameViewBlur + num, out hDynamicParams.m_fJitteredBlur))
		{
			hDynamicParams.m_fJitteredBlur = -1f;
		}
		float num2 = this.vignetteIntensityJitterStrength;
		if (!SGHelpers.Jitter.GetInterpolatedRandomValueFromFrequency(hDynamicParams.m_fRuntime, this.vignetteIntensityFrequency, this.vignetteIntensity.paramValue - num2, this.vignetteIntensity.paramValue + num2, out hDynamicParams.m_fJitteredVignetteIntensity))
		{
			hDynamicParams.m_fJitteredVignetteIntensity = -1f;
		}
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x000910AC File Offset: 0x0008F2AC
	public void ApplyGameViewSettings(FogSettings.DynamicParams hDynamicParams, SGGameView hGameView)
	{
		Material gameViewMaterial = hGameView.GetGameViewMaterial();
		hGameView.SetColorsInverted(this.invertGameViewColors);
		this.ApplyGameViewMaterialProperties(hDynamicParams, gameViewMaterial, hGameView.GetOriginalGameViewMaterial());
		this.ApplyNoiseClearMaterialProperties(hGameView.GetNoiseClearMaterial(), hGameView.GetOriginalNoiseClearMaterial());
		hGameView.SetPixelScaling(this.gameViewPixelScaling + hDynamicParams.m_fAdditivePixelScaling);
		this.distortUsesScreenSpaceUV.ApplyToMaterial(gameViewMaterial);
		if (this.useGameViewLighting)
		{
			if (this.gameViewSpecularStrength.paramValue > 0f)
			{
				gameViewMaterial.EnableKeyword("GAME_VIEW_LIGHTING_WITH_SPEC_ENABLED");
				gameViewMaterial.DisableKeyword("GAME_VIEW_LIGHTING_ENABLED");
			}
			else
			{
				gameViewMaterial.DisableKeyword("GAME_VIEW_LIGHTING_WITH_SPEC_ENABLED");
				gameViewMaterial.EnableKeyword("GAME_VIEW_LIGHTING_ENABLED");
			}
			Vector3 vector = Quaternion.Euler(this.gameViewLightRotation) * Vector3.forward;
			Vector4 vector2 = this.gameViewLightColor;
			vector2.w = this.gameViewLightAmbience;
			gameViewMaterial.SetVector(FogSettings.ShaderParamGameViewLightDir, vector);
			gameViewMaterial.SetVector(FogSettings.ShaderParamGameViewLightColor, vector2);
			this.gameViewShininess.ApplyToMaterial(gameViewMaterial);
			this.gameViewSpecularStrength.ApplyToMaterial(gameViewMaterial);
			return;
		}
		gameViewMaterial.DisableKeyword("GAME_VIEW_LIGHTING_ENABLED");
		gameViewMaterial.DisableKeyword("GAME_VIEW_LIGHTING_WITH_SPEC_ENABLED");
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x000911D4 File Offset: 0x0008F3D4
	public void ApplyGameViewTransform(SGGameView hGameView, float fTrackTime)
	{
		hGameView.OverrideGameViewMesh(this.customGameViewMesh, this.customGameViewMeshWidth, this.customGameViewMeshHeight, this.changeResolution, this.resolutionHandling);
		Vector3 vector;
		Quaternion quaternion;
		Vector3 vector2;
		this.moveOnBeat.GetValues(fTrackTime, out vector, out quaternion, out vector2);
		hGameView.SetAdditiveTransform(vector, quaternion, vector2, SGGameView.AdditiveTransformLayer.Distortion);
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x00091221 File Offset: 0x0008F421
	public void ApplyGameViewSettings(FogSettings.DynamicParams hDynamicParams, GameViewPostEffect hGameView)
	{
		hGameView.SetInvertColors(this.invertGameViewColors);
		hGameView.SetPixelScaling(this.gameViewPixelScaling + hDynamicParams.m_fAdditivePixelScaling);
		this.ApplyGameViewMaterialProperties(hDynamicParams, hGameView.GetGameViewMaterial(), hGameView.GetOriginalGameViewMaterial());
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x00091258 File Offset: 0x0008F458
	private void ApplyNoiseClearMaterialProperties(Material hMaterial, Material hOriginalMaterial)
	{
		if (hMaterial == null)
		{
			return;
		}
		Color color = this.noiseClearColor;
		color.a = 1f;
		hMaterial.color = color;
		if (this.noiseClearGrungeTexture.IsSet())
		{
			this.noiseClearGrungeTexture.ApplyToMaterial(hMaterial);
			this.noiseClearGrungeTilingOffset.ApplyToMaterial(hMaterial);
			this.noiseClearGrungeFrequency.ApplyToMaterial(hMaterial);
			this.noiseClearEnableFrequencyU.ApplyToMaterial(hMaterial);
			this.noiseClearEnableFrequencyV.ApplyToMaterial(hMaterial);
			return;
		}
		hMaterial.SetTexture(this.noiseClearGrungeTexture.GetParamID(), hOriginalMaterial.GetTexture(this.noiseClearGrungeTexture.GetParamID()));
		hMaterial.SetVector(this.noiseClearGrungeTilingOffset.GetParamID(), hOriginalMaterial.GetVector(this.noiseClearGrungeTilingOffset.GetParamID()));
		hMaterial.SetFloat(this.noiseClearGrungeFrequency.GetParamID(), hOriginalMaterial.GetFloat(this.noiseClearGrungeFrequency.GetParamID()));
		hMaterial.SetFloat(this.noiseClearEnableFrequencyU.GetParamID(), hOriginalMaterial.GetFloat(this.noiseClearEnableFrequencyU.GetParamID()));
		hMaterial.SetFloat(this.noiseClearEnableFrequencyV.GetParamID(), hOriginalMaterial.GetFloat(this.noiseClearEnableFrequencyV.GetParamID()));
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x00091380 File Offset: 0x0008F580
	private void ApplyGameViewMaterialProperties(FogSettings.DynamicParams hDynamicParams, Material hGameViewMaterial, Material hOriginalMaterial)
	{
		if (hGameViewMaterial == null)
		{
			return;
		}
		if (this.gameViewGrungeTexture.IsSet())
		{
			this.gameViewGrungeTexture.ApplyToMaterial(hGameViewMaterial);
			this.gameViewGrungeAmount.ApplyToMaterial(hGameViewMaterial);
			this.gameViewGrungeTilingOffset.ApplyToMaterial(hGameViewMaterial);
			this.gameViewGrungeFrequency.ApplyToMaterial(hGameViewMaterial);
			this.enableFrequencyU.ApplyToMaterial(hGameViewMaterial);
			this.enableFrequencyV.ApplyToMaterial(hGameViewMaterial);
		}
		else
		{
			hGameViewMaterial.SetTexture(this.gameViewGrungeTexture.GetParamID(), hOriginalMaterial.GetTexture(this.gameViewGrungeTexture.GetParamID()));
			hGameViewMaterial.SetFloat(this.gameViewGrungeAmount.GetParamID(), hOriginalMaterial.GetFloat(this.gameViewGrungeAmount.GetParamID()));
			hGameViewMaterial.SetVector(this.gameViewGrungeTilingOffset.GetParamID(), hOriginalMaterial.GetVector(this.gameViewGrungeTilingOffset.GetParamID()));
			hGameViewMaterial.SetFloat(this.gameViewGrungeFrequency.GetParamID(), hOriginalMaterial.GetFloat(this.gameViewGrungeFrequency.GetParamID()));
			hGameViewMaterial.SetFloat(this.enableFrequencyU.GetParamID(), hOriginalMaterial.GetFloat(this.enableFrequencyU.GetParamID()));
			hGameViewMaterial.SetFloat(this.enableFrequencyV.GetParamID(), hOriginalMaterial.GetFloat(this.enableFrequencyV.GetParamID()));
		}
		this.distortTexture.ApplyToMaterial(hGameViewMaterial);
		this.distortTiling.ApplyToMaterial(hGameViewMaterial);
		this.distortScrollSpeed.ApplyToMaterial(hGameViewMaterial);
		this.distortStepFrequency.ApplyToMaterial(hGameViewMaterial);
		if (this.highPrecisionDistortion)
		{
			hGameViewMaterial.EnableKeyword("HIGH_PRECISION_DISTORTION");
		}
		else
		{
			hGameViewMaterial.DisableKeyword("HIGH_PRECISION_DISTORTION");
		}
		float num = this.distortStrength.paramValue;
		if (hDynamicParams != null)
		{
			num += hDynamicParams.m_fAdditiveDistortStrength;
		}
		float num2 = (this.distortTexture.IsSet() ? 1f : 0f);
		hGameViewMaterial.SetFloat(FogSettings.ShaderParameters.AdditionalDistortAmount, num2);
		hGameViewMaterial.SetFloat(this.distortStrength.GetParamID(), num);
		float num3 = 0.017453292f * this.distortRotationDegreesPerSecond * FogSettings.GetSteppedTime(Time.unscaledTime, this.distortStepFrequency.paramValue);
		Vector2 vector = new Vector2(Mathf.Sin(num3), Mathf.Cos(num3));
		hGameViewMaterial.SetVector(FogSettings.ShaderParameters.AdditionalDistortRotationSinCos, vector);
		if (num2 * num == 0f)
		{
			hGameViewMaterial.DisableKeyword("DISTORTION_ENABLED");
			return;
		}
		hGameViewMaterial.EnableKeyword("DISTORTION_ENABLED");
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x000915C8 File Offset: 0x0008F7C8
	public void ApplyGlobal(Camera hCamera, FogSettings.DynamicParams hDynamicParams, GlobalShaderParams.ShaderParamsOverride hShaderParamsOverride)
	{
		Color color = this.color.paramValue + new Color(hDynamicParams.m_fFogColorAdditive, hDynamicParams.m_fFogColorAdditive, hDynamicParams.m_fFogColorAdditive);
		hCamera.cullingMask = this.cullingMask;
		hCamera.backgroundColor = color;
		Shader.SetGlobalTexture(FogSettings.ShaderParameters.FogGradient, this.colorGradient.GetTexture());
		Shader.SetGlobalTexture(FogSettings.ShaderParameters.FogClearGradient, this.clearColorGradient.GetTexture());
		Shader.SetGlobalTexture(FogSettings.ShaderParameters.FogCurve, this.curve.GetTexture());
		this.fogFillJitterFrequency.ApplyGlobal();
		this.fogFillTextureTilingOffsetJitterStrength.ApplyGlobal();
		this.fogFillTextureRotationJitterStrength.ApplyGlobal();
		this.isPuzzleView.ApplyGlobal();
		if (this.writeFogNoiseTexture.IsSet())
		{
			this.writeFogNoiseTexture.ApplyGlobal();
		}
		else
		{
			Shader.SetGlobalTexture(this.writeFogNoiseTexture.GetParamID(), Texture2D.whiteTexture);
		}
		this.writeFogNoiseFrequency.ApplyGlobal();
		this.writeFogNoiseFrequencyU.ApplyGlobal();
		this.writeFogNoiseFrequencyV.ApplyGlobal();
		this.writeFogNoiseAdditive.ApplyGlobal();
		this.writeFogNoise1080pRelative.ApplyGlobal();
		this.writeFogNoiseAmount.ApplyGlobal();
		Vector2 vector;
		vector.x = Mathf.Sin(this.fogRotation * 0.017453292f);
		vector.y = Mathf.Cos(this.fogRotation * 0.017453292f);
		Shader.SetGlobalVector(FogSettings.ShaderParameters.FogAngleSinCos, vector);
		Vector4 vector2 = new Vector4(vector.y, -vector.x, vector.x, vector.y);
		Shader.SetGlobalVector(FogSettings.ShaderParameters.FogRotationMatrix, vector2);
		Vector4 zero = Vector4.zero;
		switch (this.lightGradientChannel)
		{
		case FogSettings.LightGradientChannel.Red:
			zero.x = 1f;
			break;
		case FogSettings.LightGradientChannel.Green:
			zero.y = 1f;
			break;
		case FogSettings.LightGradientChannel.Blue:
			zero.z = 1f;
			break;
		case FogSettings.LightGradientChannel.Alpha:
			zero.w = 1f;
			break;
		}
		Shader.SetGlobalVector("_LightGradientMask", zero);
		Shader.SetGlobalColor(this.color.GetParamID(), color);
		float num = this.start.paramValue;
		float num2 = this.end.paramValue;
		if (hShaderParamsOverride != null && hShaderParamsOverride.fogOverride)
		{
			num = hShaderParamsOverride.fogStart;
			num2 = hShaderParamsOverride.fogEnd;
		}
		num2 = Mathf.Max(num2 + hDynamicParams.m_fAdditiveFogLength, num + 0.001f);
		float num3 = num2 - num;
		Shader.SetGlobalFloat(this.start.GetParamID(), num);
		Shader.SetGlobalFloat(this.end.GetParamID(), num2);
		Shader.SetGlobalFloat(FogSettings.ShaderParameters.FogRange, num3);
		Shader.SetGlobalFloat(FogSettings.ShaderParameters.InvFogRange, 1f / num3);
		SGOverrides.m_bVignetteBeforeBloom = this.bloomAndVignetteMode == FogSettings.BloomAndVignetteMode.VignetteBeforeBloom;
		SGOverrides.m_bClampBloom = this.bloomAndVignetteMode == FogSettings.BloomAndVignetteMode.VignetteAfterBloomWithClamp;
		SGOverrides.m_fVignetteIntensity = this.vignetteIntensity.paramValue;
		SGOverrides.m_fBloomIntensity = this.bloomIntensity.paramValue;
		SGOverrides.m_fBloomThreshold = this.bloomThreshold.paramValue;
		SGOverrides.m_fBloomClamp = this.bloomClamp.paramValue;
		SGOverrides.m_fBloomDiffusion = this.bloomDiffusion.paramValue;
		SGOverrides.m_bQuarterResolutionBloom = this.bloomInQuarterResolution;
		SGOverrides.m_cBloomColor = this.bloomColor.paramValue;
		SGOverrides.m_fBloomDirtIntensity = this.bloomDirtIntensity.paramValue;
		SGOverrides.m_hBloomDirtTexture = this.bloomDirtTexture;
		SGOverrides.m_fBloomDirtOffsetFrequencyUV = this.bloomDirtOffsetFrequencyUV;
		SGOverrides.m_bBloomDirtEnableOffsetU = this.bloomDirtEnableOffsetU;
		SGOverrides.m_bBloomDirtEnableOffsetV = this.bloomDirtEnableOffsetV;
		float fJitteredBlur = this.gameViewBlur;
		if (hDynamicParams != null)
		{
			SGOverrides.m_fVignetteIntensity += hDynamicParams.m_fAdditiveVignetteIntensity;
			SGOverrides.m_fBloomIntensity += hDynamicParams.m_fAdditiveBloomIntensity;
			if (this.vignetteIntensityFrequency > 0f)
			{
				SGOverrides.m_fVignetteIntensity = hDynamicParams.m_fJitteredVignetteIntensity + hDynamicParams.m_fAdditiveVignetteIntensity;
			}
			if (this.gameViewBlurJitterFrequency > 0f)
			{
				fJitteredBlur = hDynamicParams.m_fJitteredBlur;
			}
			SGOverrides.m_cBloomColor = Color.Lerp(this.bloomColor.paramValue, hDynamicParams.m_cBloomOverrideColor, hDynamicParams.m_fBloomOverrideColorAmount);
		}
		float num4 = this.vignetteFollowLoreleiX;
		float num5 = this.vignetteFollowLoreleiY;
		if (hShaderParamsOverride != null && hShaderParamsOverride.vignetteFollowLoreleiOverride)
		{
			num4 = hShaderParamsOverride.vignetteFollowLoreleiX;
			num5 = hShaderParamsOverride.vignetteFollowLoreleiY;
		}
		if ((num4 > 0f || num5 > 0f) && Application.isPlaying)
		{
			Vector3 vector3 = new Vector3(0.5f, 0.5f, 0f);
			Vector3 vector4 = SGHelpers.CameraUtils.GetViewportPosForOffscreenIndicator(hCamera.WorldToViewportPoint(FuzzyGameState.LoreleiState.l_vCenterPosition));
			SGOverrides.m_bVignetteOverridePos = true;
			Vector3 vector5 = vector4 - vector3;
			vector5.x *= num4;
			vector5.y *= num5;
			SGOverrides.m_vVignettePos = vector5 + vector3;
		}
		else
		{
			SGOverrides.m_bVignetteOverridePos = false;
		}
		BlurPostEffect blurPostEffect;
		if (hCamera.TryGetComponent<BlurPostEffect>(out blurPostEffect))
		{
			blurPostEffect.blurSize = fJitteredBlur;
		}
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x00091A78 File Offset: 0x0008FC78
	private void InitTextures()
	{
		if (!this.curve.Initialized())
		{
			this.curve.OnAwake();
			this.curve.SetName(base.name + "_curve");
		}
		if (!this.colorGradient.Initialized())
		{
			this.colorGradient.OnAwake();
			this.colorGradient.SetName(base.name + "_colorGradient");
		}
		if (!this.clearColorGradient.Initialized())
		{
			this.clearColorGradient.OnAwake();
			this.clearColorGradient.SetName(base.name + "_clearColorGradient");
		}
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00091B1E File Offset: 0x0008FD1E
	private void DestroyTextures()
	{
		this.curve.OnDestroy();
		this.colorGradient.OnDestroy();
		this.clearColorGradient.OnDestroy();
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x00091B41 File Offset: 0x0008FD41
	private void Awake()
	{
		this.InitTextures();
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x00091B49 File Offset: 0x0008FD49
	private void OnEnable()
	{
		this.InitTextures();
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x00091B51 File Offset: 0x0008FD51
	private void OnDisable()
	{
		this.DestroyTextures();
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00091B59 File Offset: 0x0008FD59
	private void OnDestroy()
	{
		this.DestroyTextures();
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x00091B64 File Offset: 0x0008FD64
	private static float GetSteppedTime(float fTime, float fFrequency)
	{
		float num;
		if (SGHelpers.Jitter.GetCyclicDataFromFrequency(fTime, fFrequency, out num))
		{
			float num2 = 1f / fFrequency;
			return num * num2;
		}
		return fTime;
	}

	// Token: 0x04001480 RID: 5248
	[Header("Camera Settings")]
	public int frameRate;

	// Token: 0x04001481 RID: 5249
	public LayerMask cullingMask = 57011991;

	// Token: 0x04001482 RID: 5250
	public bool showFogPlane;

	// Token: 0x04001483 RID: 5251
	public SGShaderParamFloatBool isPuzzleView = new SGShaderParamFloatBool("_PuzzleViewActive", false);

	// Token: 0x04001484 RID: 5252
	[Header("Visual Modes")]
	public CharacterVisualMode.Mode loreleiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x04001485 RID: 5253
	public CharacterVisualMode.Mode rudiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x04001486 RID: 5254
	[Space(10f)]
	public CharacterVisualMode.Mode poserLoreleiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x04001487 RID: 5255
	public CharacterVisualMode.Mode poserRenzoVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x04001488 RID: 5256
	public CharacterVisualMode.Mode poserLorenzoVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x04001489 RID: 5257
	public CharacterVisualMode.Mode poserRenateVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x0400148A RID: 5258
	public CharacterVisualMode.Mode poserRudiVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x0400148B RID: 5259
	public CharacterVisualMode.Mode poserLoreleiOldVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x0400148C RID: 5260
	public CharacterVisualMode.Mode poserOwlGirlVisualMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x0400148D RID: 5261
	[Header("UI Settings")]
	public bool showLaserUI;

	// Token: 0x0400148E RID: 5262
	[Header("Fog Settings")]
	public SGShaderParamFloat start = new SGShaderParamFloat("_FogStart", 0f);

	// Token: 0x0400148F RID: 5263
	public SGShaderParamFloat end = new SGShaderParamFloat("_FogEnd", 50f);

	// Token: 0x04001490 RID: 5264
	[HideInInspector]
	public SGShaderParamColorHDR color = new SGShaderParamColorHDR("_FogColor", Color.black);

	// Token: 0x04001491 RID: 5265
	public SGColorGradientCurveTexture colorGradient = new SGColorGradientCurveTexture();

	// Token: 0x04001492 RID: 5266
	public SGColorGradientCurveTexture clearColorGradient = new SGColorGradientCurveTexture();

	// Token: 0x04001493 RID: 5267
	public SGGradientCurveTexture curve = new SGGradientCurveTexture(256, null);

	// Token: 0x04001494 RID: 5268
	public float fogRotation;

	// Token: 0x04001495 RID: 5269
	public bool useRoomMaterialPropertiesAsClear;

	// Token: 0x04001496 RID: 5270
	public bool useLoreleiRoomInsteadOfCamera;

	// Token: 0x04001497 RID: 5271
	public MaterialProperties backgroundImage;

	// Token: 0x04001498 RID: 5272
	[Header("Fog Fill Jitter Params")]
	public SGShaderParamFloat fogFillJitterFrequency = new SGShaderParamFloat("jitterFrequency_FogFill", 0f);

	// Token: 0x04001499 RID: 5273
	public SGShaderParamVector4 fogFillTextureTilingOffsetJitterStrength = new SGShaderParamVector4("mainTextureTilingOffsetJitterStrength_FogFill");

	// Token: 0x0400149A RID: 5274
	public SGShaderParamFloat fogFillTextureRotationJitterStrength = new SGShaderParamFloat("mainTextureRotationJitterStrength_FogFill", 0f);

	// Token: 0x0400149B RID: 5275
	public FogSettings.LightGradientChannel lightGradientChannel;

	// Token: 0x0400149C RID: 5276
	[Header("Write Fog Settings")]
	public SGShaderParamTexture writeFogNoiseTexture = new SGShaderParamTexture("_WriteFogNoiseTex");

	// Token: 0x0400149D RID: 5277
	public SGShaderParamFloat writeFogNoiseFrequency = new SGShaderParamFloat("_WriteFogNoiseFrequency", 0f);

	// Token: 0x0400149E RID: 5278
	public SGShaderParamFloatBool writeFogNoiseFrequencyU = new SGShaderParamFloatBool("_WriteFogNoiseEnableNoiseFrequencyU", true);

	// Token: 0x0400149F RID: 5279
	public SGShaderParamFloatBool writeFogNoiseFrequencyV = new SGShaderParamFloatBool("_WriteFogNoiseEnableNoiseFrequencyV", true);

	// Token: 0x040014A0 RID: 5280
	public SGShaderParamFloatBool writeFogNoiseAdditive = new SGShaderParamFloatBool("_WriteFogNoiseAdditive", false);

	// Token: 0x040014A1 RID: 5281
	public SGShaderParamFloatBool writeFogNoise1080pRelative = new SGShaderParamFloatBool("_WriteFogNoise1080pRelative", true);

	// Token: 0x040014A2 RID: 5282
	public SGShaderParamLerpValue writeFogNoiseAmount = new SGShaderParamLerpValue("_WriteFogNoiseAmount", 1f);

	// Token: 0x040014A3 RID: 5283
	[Header("Post Effect Modifiers")]
	public FogSettings.BloomAndVignetteMode bloomAndVignetteMode;

	// Token: 0x040014A4 RID: 5284
	[Header("Post Effect Params")]
	public SGShaderParamLerpValue vignetteIntensity = new SGShaderParamLerpValue("_SGPostOverrideVignetteIntensity", 0.4f);

	// Token: 0x040014A5 RID: 5285
	public float vignetteIntensityJitterStrength;

	// Token: 0x040014A6 RID: 5286
	public float vignetteIntensityFrequency;

	// Token: 0x040014A7 RID: 5287
	public SGShaderParamFloat bloomIntensity = new SGShaderParamFloat("_SGPostOverrideBloomIntensity", 0.6f);

	// Token: 0x040014A8 RID: 5288
	public SGShaderParamFloat bloomThreshold = new SGShaderParamFloat("_SGPostOverrideBloomThreshold", 0.82f);

	// Token: 0x040014A9 RID: 5289
	public SGShaderParamFloat bloomClamp = new SGShaderParamFloat("_SGPostOverrideBloomClamp", 1.5f);

	// Token: 0x040014AA RID: 5290
	public SGShaderParamFloat bloomDiffusion = new SGShaderParamFloat("_SGPostOverrideBloomDiffusion", 6.91f);

	// Token: 0x040014AB RID: 5291
	public SGShaderParamColorHDR bloomColor = new SGShaderParamColorHDR("_SGPostOverrideBloomColor", Color.white);

	// Token: 0x040014AC RID: 5292
	public Texture2D bloomDirtTexture;

	// Token: 0x040014AD RID: 5293
	public SGShaderParamFloat bloomDirtIntensity = new SGShaderParamFloat("_SGPostOverrideDirtIntensity", 2f);

	// Token: 0x040014AE RID: 5294
	public float bloomDirtOffsetFrequencyUV = 12f;

	// Token: 0x040014AF RID: 5295
	public bool bloomDirtEnableOffsetU = true;

	// Token: 0x040014B0 RID: 5296
	public bool bloomDirtEnableOffsetV = true;

	// Token: 0x040014B1 RID: 5297
	public bool bloomInQuarterResolution;

	// Token: 0x040014B2 RID: 5298
	[Range(0f, 1f)]
	public float vignetteFollowLoreleiX;

	// Token: 0x040014B3 RID: 5299
	[Range(0f, 1f)]
	public float vignetteFollowLoreleiY;

	// Token: 0x040014B4 RID: 5300
	public float gameViewBlur;

	// Token: 0x040014B5 RID: 5301
	public float gameViewBlurJitterStrength;

	// Token: 0x040014B6 RID: 5302
	public float gameViewBlurJitterFrequency;

	// Token: 0x040014B7 RID: 5303
	public float gameViewPixelScaling;

	// Token: 0x040014B8 RID: 5304
	[Header("Game View Settings")]
	public FilterMode gameViewFilterMode;

	// Token: 0x040014B9 RID: 5305
	public Mesh customGameViewMesh;

	// Token: 0x040014BA RID: 5306
	[SGClampInt(0, 1920, true)]
	public int customGameViewMeshWidth;

	// Token: 0x040014BB RID: 5307
	[SGClampInt(0, 1080, true)]
	public int customGameViewMeshHeight;

	// Token: 0x040014BC RID: 5308
	public bool changeResolution;

	// Token: 0x040014BD RID: 5309
	public SGDeviceSpecific.CustomResolutionHandling resolutionHandling;

	// Token: 0x040014BE RID: 5310
	public bool invertGameViewColors;

	// Token: 0x040014BF RID: 5311
	[Header("Mini View Specific")]
	public bool overrideMiniViewResolution;

	// Token: 0x040014C0 RID: 5312
	public GameplaySettings.MiniViewResolution miniViewResolution = GameplaySettings.MiniViewResolution.Low;

	// Token: 0x040014C1 RID: 5313
	public FogSettings.MiniViewAspectMode miniViewAspectMode;

	// Token: 0x040014C2 RID: 5314
	[Header("Game View Grunge Settings")]
	public SGShaderParamTexture gameViewGrungeTexture = new SGShaderParamTexture("_NoiseTex");

	// Token: 0x040014C3 RID: 5315
	public SGShaderParamLerpValue gameViewGrungeAmount = new SGShaderParamLerpValue("_NoiseAmount", 1f);

	// Token: 0x040014C4 RID: 5316
	public SGShaderParamTilingOffset gameViewGrungeTilingOffset = new SGShaderParamTilingOffset("_NoiseTex", 1f, 1f);

	// Token: 0x040014C5 RID: 5317
	public SGShaderParamFloat gameViewGrungeFrequency = new SGShaderParamFloat("_NoiseFrequency", 8f);

	// Token: 0x040014C6 RID: 5318
	public SGShaderParamFloatBool enableFrequencyU = new SGShaderParamFloatBool("_EnableNoiseFrequencyU", true);

	// Token: 0x040014C7 RID: 5319
	public SGShaderParamFloatBool enableFrequencyV = new SGShaderParamFloatBool("_EnableNoiseFrequencyV", true);

	// Token: 0x040014C8 RID: 5320
	[Header("Game View Distort Settings")]
	public SGShaderParamTexture distortTexture = new SGShaderParamTexture("_AdditionalDistort");

	// Token: 0x040014C9 RID: 5321
	public SGShaderParamFloatBool distortUsesScreenSpaceUV = new SGShaderParamFloatBool("_AdditionalDistortIsScreenSpace", false);

	// Token: 0x040014CA RID: 5322
	public SGShaderParamVector2 distortTiling = new SGShaderParamVector2("_AdditionalDistort_Tiling", Vector2.one);

	// Token: 0x040014CB RID: 5323
	public SGShaderParamVector2 distortScrollSpeed = new SGShaderParamVector2("_AdditionalDistortScrollSpeed");

	// Token: 0x040014CC RID: 5324
	public SGShaderParamFloat distortStrength = new SGShaderParamFloat("_AdditionalDistortStrength", 0.1f);

	// Token: 0x040014CD RID: 5325
	public SGShaderParamFloat distortStepFrequency = new SGShaderParamFloat("_AdditionalDistortStepFrequency", 0f);

	// Token: 0x040014CE RID: 5326
	public float distortRotationDegreesPerSecond;

	// Token: 0x040014CF RID: 5327
	public bool highPrecisionDistortion;

	// Token: 0x040014D0 RID: 5328
	[Header("Game View Move On Beat")]
	public SGGameView.MoveOnBeat moveOnBeat = new SGGameView.MoveOnBeat();

	// Token: 0x040014D1 RID: 5329
	[Header("Game View Lighting")]
	public bool useGameViewLighting;

	// Token: 0x040014D2 RID: 5330
	public Vector3 gameViewLightRotation = new Vector3(0f, 180f, 0f);

	// Token: 0x040014D3 RID: 5331
	public Color gameViewLightColor = Color.white;

	// Token: 0x040014D4 RID: 5332
	public float gameViewLightAmbience;

	// Token: 0x040014D5 RID: 5333
	public SGShaderParamFloat gameViewShininess = new SGShaderParamFloat("_SGShininess", 9f);

	// Token: 0x040014D6 RID: 5334
	public SGShaderParamFloat gameViewSpecularStrength = new SGShaderParamFloat("_SGSSpecularStrength", 0f);

	// Token: 0x040014D7 RID: 5335
	private static int ShaderParamGameViewLightDir = Shader.PropertyToID("_GameViewLightDir");

	// Token: 0x040014D8 RID: 5336
	private static int ShaderParamGameViewLightColor = Shader.PropertyToID("_GameViewLightColor");

	// Token: 0x040014D9 RID: 5337
	[Header("Noise Clear Settings")]
	public Color noiseClearColor = new Color(0.1f, 0.1f, 0.1f, 1f);

	// Token: 0x040014DA RID: 5338
	public SGShaderParamTexture noiseClearGrungeTexture = new SGShaderParamTexture("_NoiseTex");

	// Token: 0x040014DB RID: 5339
	public SGShaderParamTilingOffset noiseClearGrungeTilingOffset = new SGShaderParamTilingOffset("_NoiseTex", 1f, 1f);

	// Token: 0x040014DC RID: 5340
	public SGShaderParamFloat noiseClearGrungeFrequency = new SGShaderParamFloat("_NoiseFrequency", 8f);

	// Token: 0x040014DD RID: 5341
	public SGShaderParamFloatBool noiseClearEnableFrequencyU = new SGShaderParamFloatBool("_EnableNoiseFrequencyU", true);

	// Token: 0x040014DE RID: 5342
	public SGShaderParamFloatBool noiseClearEnableFrequencyV = new SGShaderParamFloatBool("_EnableNoiseFrequencyV", true);

	// Token: 0x040014DF RID: 5343
	[HideInInspector]
	public int m_nVersion;

	// Token: 0x020003FE RID: 1022
	public enum BloomAndVignetteMode
	{
		// Token: 0x04002931 RID: 10545
		VignetteBeforeBloom,
		// Token: 0x04002932 RID: 10546
		VignetteAfterBloomWithClamp
	}

	// Token: 0x020003FF RID: 1023
	public enum MiniViewAspectMode
	{
		// Token: 0x04002934 RID: 10548
		Default1x1,
		// Token: 0x04002935 RID: 10549
		MatchGameView
	}

	// Token: 0x02000400 RID: 1024
	public static class ShaderParameters
	{
		// Token: 0x04002936 RID: 10550
		public static int FogRange = Shader.PropertyToID("_FogRange");

		// Token: 0x04002937 RID: 10551
		public static int InvFogRange = Shader.PropertyToID("_InvFogRange");

		// Token: 0x04002938 RID: 10552
		public static int FogCurve = Shader.PropertyToID("_FogCurve");

		// Token: 0x04002939 RID: 10553
		public static int FogGradient = Shader.PropertyToID("_FogGradient");

		// Token: 0x0400293A RID: 10554
		public static int FogClearGradient = Shader.PropertyToID("_FogClearGradient");

		// Token: 0x0400293B RID: 10555
		public static int FogAngleSinCos = Shader.PropertyToID("_FogAngleSinCos");

		// Token: 0x0400293C RID: 10556
		public static int FogRotationMatrix = Shader.PropertyToID("_FogRotationMatrix");

		// Token: 0x0400293D RID: 10557
		public static int AdditionalDistortAmount = Shader.PropertyToID("_AdditionalDistortAmount");

		// Token: 0x0400293E RID: 10558
		public static int AdditionalDistortRotationSinCos = Shader.PropertyToID("_AdditionalDistortRotationSinCos");
	}

	// Token: 0x02000401 RID: 1025
	public class DynamicParams
	{
		// Token: 0x06001EF0 RID: 7920 RVA: 0x000F0EE4 File Offset: 0x000EF0E4
		public void ClearTime()
		{
			this.m_fRuntime = 0f;
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x000F0EF4 File Offset: 0x000EF0F4
		public void Clear()
		{
			this.m_fFogColorAdditive = 0f;
			this.m_fAdditiveFogLength = 0f;
			this.m_fAdditiveDistortStrength = 0f;
			this.m_fAdditiveBloomIntensity = 0f;
			this.m_fAdditiveVignetteIntensity = 0f;
			this.m_fAdditivePixelScaling = 0f;
			this.m_fBloomOverrideColorAmount = 0f;
			this.m_nFrameRateOverride = 0;
		}

		// Token: 0x0400293F RID: 10559
		public float m_fFogColorAdditive;

		// Token: 0x04002940 RID: 10560
		public float m_fAdditiveFogLength;

		// Token: 0x04002941 RID: 10561
		public float m_fAdditiveDistortStrength;

		// Token: 0x04002942 RID: 10562
		public float m_fAdditiveBloomIntensity;

		// Token: 0x04002943 RID: 10563
		public float m_fAdditiveVignetteIntensity;

		// Token: 0x04002944 RID: 10564
		public float m_fAdditivePixelScaling;

		// Token: 0x04002945 RID: 10565
		public Color m_cBloomOverrideColor = Color.black;

		// Token: 0x04002946 RID: 10566
		public float m_fBloomOverrideColorAmount;

		// Token: 0x04002947 RID: 10567
		public int m_nFrameRateOverride;

		// Token: 0x04002948 RID: 10568
		public float m_fRuntime;

		// Token: 0x04002949 RID: 10569
		public float m_fJitteredBlur = -1f;

		// Token: 0x0400294A RID: 10570
		public float m_fJitteredVignetteIntensity = -1f;
	}

	// Token: 0x02000402 RID: 1026
	public enum LightGradientChannel
	{
		// Token: 0x0400294C RID: 10572
		Red,
		// Token: 0x0400294D RID: 10573
		Green,
		// Token: 0x0400294E RID: 10574
		Blue,
		// Token: 0x0400294F RID: 10575
		Alpha
	}
}
