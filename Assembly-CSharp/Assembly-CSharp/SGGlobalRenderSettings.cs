using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000096 RID: 150
[CreateAssetMenu(fileName = "New Global Render Settings", menuName = "Perspective Asset/Global Render Settings", order = -500)]
public class SGGlobalRenderSettings : ScriptableObject
{
	// Token: 0x060006F3 RID: 1779 RVA: 0x0002D11A File Offset: 0x0002B31A
	public static SGGlobalRenderSettings GetInstance()
	{
		if (SGGlobalRenderSettings.l_hInstance == null)
		{
			SGGlobalRenderSettings.l_hInstance = Resources.Load<SGGlobalRenderSettings>("globalRenderSetting");
		}
		return SGGlobalRenderSettings.l_hInstance;
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0002D13D File Offset: 0x0002B33D
	public RenderTextureFormat GetMainRenderTextureFormat()
	{
		if (!this.useHdrForMainCamera)
		{
			return RenderTextureFormat.ARGB32;
		}
		return RenderTextureFormat.ARGBHalf;
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0002D14C File Offset: 0x0002B34C
	private Texture2D GetNoiseTexture(int nIndex)
	{
		Texture2D texture2D = Texture2D.grayTexture;
		if (this.m_nNoiseTextureIndex < this.noiseTextures.Length && this.noiseTextures[nIndex] != null)
		{
			texture2D = this.noiseTextures[nIndex];
		}
		return texture2D;
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x0002D18C File Offset: 0x0002B38C
	public void CalculateMiniViewUVScaling()
	{
		if (this.miniViewScreenSpaceUVMaterial != null)
		{
			SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
			float num = Mathf.Max(1f, deviceSpecific.MINIVIEW_ASPECT);
			Rect rect = new Rect(0f, 0f, (float)deviceSpecific.GAMEVIEW_WIDTH, (float)deviceSpecific.GAMEVIEW_HEIGHT);
			Rect rect2 = new Rect(0f, 0f, rect.height, rect.height);
			float num2 = Mathf.Min(rect2.width / rect.width, rect2.height / rect.height);
			Vector2 vector;
			vector.x = num2 * num;
			vector.y = num2 * num;
			foreach (Material material in this.miniViewScreenSpaceUVMaterial)
			{
				if (material != null)
				{
					material.mainTexture = material.mainTexture;
					material.mainTextureOffset = new Vector2(0f, 0f);
					material.mainTextureScale = vector;
				}
			}
		}
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x0002D290 File Offset: 0x0002B490
	public void ResetMiniViewUVScaling()
	{
		if (this.miniViewScreenSpaceUVMaterial != null)
		{
			foreach (Material material in this.miniViewScreenSpaceUVMaterial)
			{
				if (material != null)
				{
					material.mainTexture = material.mainTexture;
					material.mainTextureOffset = new Vector2(0f, 0f);
					material.mainTextureScale = new Vector2(1f, 1f);
				}
			}
		}
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x0002D300 File Offset: 0x0002B500
	private void ApplyGlobalLightMask(Camera hCamera)
	{
		Texture2D texture2D = ((this.screenSpaceLightSettings.maskTexture != null) ? this.screenSpaceLightSettings.maskTexture : Texture2D.blackTexture);
		Shader.SetGlobalTexture("_ScreenSpaceLightMask", texture2D);
		this.screenSpaceLightSettings.uvMappingTilingOffset.ApplyGlobal();
		Vector2 vector;
		SGHelpers.Jitter.GetRandomValuesWithFromFrequency(Time.time, this.screenSpaceLightSettings.jitterFrequencyUV, this.screenSpaceLightSettings.jitterStrengthUV.x, this.screenSpaceLightSettings.jitterStrengthUV.y, out vector);
		Vector4 vector2 = vector;
		if (this.screenSpaceLightSettings.isTiling)
		{
			Vector2 vector3 = new Vector2(1f / (float)texture2D.width, 1f / (float)texture2D.height);
			Vector2 vector4 = new Vector2((float)hCamera.pixelWidth, (float)hCamera.pixelHeight);
			Vector2 vector5 = Vector2.Scale(vector3, vector4);
			if (this.screenSpaceLightSettings.is1080pRelativeTiling)
			{
				vector5 *= 1f / ((float)hCamera.pixelHeight / 1080f);
			}
			vector2.z = vector5.x;
			vector2.w = vector5.y;
		}
		else
		{
			vector2.z = (vector2.w = 1f);
		}
		Shader.SetGlobalVector("_ScreenSpaceLightMaskData", vector2);
		Vector2 vector6;
		vector6.x = (this.screenSpaceLightSettings.useLockedProjectionUV ? 1f : 0f);
		vector6.y = (this.screenSpaceLightSettings.useUvMapInsteadOfScreenUV ? 1f : 0f);
		Shader.SetGlobalVector("_ScreenSpaceLightMaskUVData", vector6);
	}

	// Token: 0x060006F9 RID: 1785 RVA: 0x0002D494 File Offset: 0x0002B694
	public void ApplyGlobalRenderSettingsParams(Camera hCamera)
	{
		this.ApplyGlobalLightMask(hCamera);
		SGOverrides.m_bNoForcedHighPrecision = this.forceNoHighPrecisionPostRT;
		if (this.noiseTextures != null)
		{
			Shader.SetGlobalTexture("_SGDitherNoiseTexture", this.GetNoiseTexture(this.m_nNoiseTextureIndex));
			Shader.SetGlobalVector("_SGDitherNoiseTexture_UvOffset", new Vector2(global::UnityEngine.Random.Range(0.001f, 0.999f), global::UnityEngine.Random.Range(0.001f, 0.999f)));
			this.m_nNoiseTextureIndex++;
			if (this.m_nNoiseTextureIndex >= this.noiseTextures.Length)
			{
				this.m_nNoiseTextureIndex = 0;
			}
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x060006FA RID: 1786 RVA: 0x0002D528 File Offset: 0x0002B728
	public static bool EnableBatching
	{
		get
		{
			SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
			return instance != null && instance.enableBatching;
		}
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x060006FB RID: 1787 RVA: 0x0002D54C File Offset: 0x0002B74C
	public static bool AutoBatchCameraZoneCulling
	{
		get
		{
			SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
			return instance != null && instance.autoBatchCameraZoneCulling;
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x060006FC RID: 1788 RVA: 0x0002D570 File Offset: 0x0002B770
	public static bool StripPostProcessingUberShader
	{
		get
		{
			SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
			return instance != null && instance.stripPostProcessingUberShader;
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x060006FD RID: 1789 RVA: 0x0002D594 File Offset: 0x0002B794
	public static bool StripUberShader
	{
		get
		{
			SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
			return instance != null && instance.stripUberShader;
		}
	}

	// Token: 0x040007EA RID: 2026
	private static SGGlobalRenderSettings l_hInstance;

	// Token: 0x040007EB RID: 2027
	public Material[] miniViewScreenSpaceUVMaterial;

	// Token: 0x040007EC RID: 2028
	[Tooltip("Set ARGBHalf as render target format")]
	public bool useHdrForMainCamera = true;

	// Token: 0x040007ED RID: 2029
	public Texture2D[] noiseTextures;

	// Token: 0x040007EE RID: 2030
	[Header("Screen Space Light Mask Playground")]
	public SGGlobalRenderSettings.ScreenSpaceLightMaskSettings screenSpaceLightSettings = new SGGlobalRenderSettings.ScreenSpaceLightMaskSettings();

	// Token: 0x040007EF RID: 2031
	[Header("Blur Settings/Optimizations")]
	[Tooltip("Blur values under this will use Even Even Lower preset")]
	public float evenEvenLowerBlurCutOff = 2.5f;

	// Token: 0x040007F0 RID: 2032
	[Tooltip("Blur values under this will use Even Lower preset")]
	public float evenLowerBlurCutOff = 7.5f;

	// Token: 0x040007F1 RID: 2033
	[Tooltip("Use blur integrated into post processing stack")]
	public readonly bool usePostProcessingStackBlur = true;

	// Token: 0x040007F2 RID: 2034
	[Header("Experimental Optimizations")]
	[Tooltip("Don't force higher precision in post effects")]
	public readonly bool forceNoHighPrecisionPostRT;

	// Token: 0x040007F3 RID: 2035
	[Tooltip("Force all skinned meshes to have update when offscreen set to false")]
	public readonly bool disableSkinnedMeshUpdateWhenOffscreen = true;

	// Token: 0x040007F4 RID: 2036
	[Tooltip("Disable animators that aren't in visible rooms")]
	public bool editorManageAnimatorStateByRoomVisibility;

	// Token: 0x040007F5 RID: 2037
	[Tooltip("Use camera facing job system")]
	public readonly bool useCameraFacingJobs = true;

	// Token: 0x040007F6 RID: 2038
	[Header("Build Options (temp placement)")]
	[Tooltip("Globally enable batching")]
	public readonly bool enableBatching = true;

	// Token: 0x040007F7 RID: 2039
	[Tooltip("Automatically create batches for hierarchies culled by camera zones")]
	public readonly bool autoBatchCameraZoneCulling = true;

	// Token: 0x040007F8 RID: 2040
	[Tooltip("Remove unused shader keyword combinations from post processing uber shader")]
	public readonly bool stripPostProcessingUberShader = true;

	// Token: 0x040007F9 RID: 2041
	[Tooltip("Remove unused shader keyword combinations from uber shader")]
	public readonly bool stripUberShader;

	// Token: 0x040007FA RID: 2042
	[Header("Rumble Settings")]
	public SGGlobalRenderSettings.RumbleSettings defaultRumbleSettings = new SGGlobalRenderSettings.RumbleSettings();

	// Token: 0x040007FB RID: 2043
	public SGGlobalRenderSettings.RumbleSettings switchRumbleSettings = new SGGlobalRenderSettings.RumbleSettings();

	// Token: 0x040007FC RID: 2044
	public SGGlobalRenderSettings.RumbleSettings dualshockRumbleSettings = new SGGlobalRenderSettings.RumbleSettings();

	// Token: 0x040007FD RID: 2045
	public SGGlobalRenderSettings.RumbleSettings dualsenseRumbleSettings = new SGGlobalRenderSettings.RumbleSettings();

	// Token: 0x040007FE RID: 2046
	private int m_nNoiseTextureIndex;

	// Token: 0x040007FF RID: 2047
	public const bool ManageAnimatorStateByRoomVisibility = true;

	// Token: 0x02000299 RID: 665
	[Serializable]
	public class RumbleSettings
	{
		// Token: 0x0400231C RID: 8988
		public float lowRumbleScaling = 1f;

		// Token: 0x0400231D RID: 8989
		public float highRumbleScaling = 1f;
	}

	// Token: 0x0200029A RID: 666
	[Serializable]
	public class ScreenSpaceLightMaskSettings
	{
		// Token: 0x0400231E RID: 8990
		public Texture2D maskTexture;

		// Token: 0x0400231F RID: 8991
		public SGShaderParamTilingOffset uvMappingTilingOffset = new SGShaderParamTilingOffset("_ScreenSpaceLightMask", 1f, 1f);

		// Token: 0x04002320 RID: 8992
		public Vector2 jitterStrengthUV = Vector2.zero;

		// Token: 0x04002321 RID: 8993
		public float jitterFrequencyUV;

		// Token: 0x04002322 RID: 8994
		public bool useUvMapInsteadOfScreenUV;

		// Token: 0x04002323 RID: 8995
		public bool isTiling;

		// Token: 0x04002324 RID: 8996
		public bool is1080pRelativeTiling = true;

		// Token: 0x04002325 RID: 8997
		public bool useLockedProjectionUV;
	}
}
