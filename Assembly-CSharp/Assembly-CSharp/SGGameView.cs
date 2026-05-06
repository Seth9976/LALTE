using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000094 RID: 148
public class SGGameView
{
	// Token: 0x060006CF RID: 1743 RVA: 0x0002C2CF File Offset: 0x0002A4CF
	public static SGGameView GetInstance()
	{
		if (SGGameView.l_hInstance == null)
		{
			SGGameView.l_hInstance = new SGGameView();
		}
		return SGGameView.l_hInstance;
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0002C2E8 File Offset: 0x0002A4E8
	private static void GetMaterial(GameObject hGameObject, out Material hOriginalMaterial, out Material hMaterialInstance)
	{
		Renderer renderer;
		if (hGameObject.TryGetComponent<Renderer>(out renderer))
		{
			hOriginalMaterial = renderer.sharedMaterial;
			hMaterialInstance = global::UnityEngine.Object.Instantiate<Material>(hOriginalMaterial);
			return;
		}
		Material material;
		hMaterialInstance = (material = null);
		hOriginalMaterial = material;
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0002C31C File Offset: 0x0002A51C
	private static void GetMesh(GameObject hGameObject, out Mesh hMesh)
	{
		MeshFilter meshFilter;
		if (hGameObject.TryGetComponent<MeshFilter>(out meshFilter))
		{
			hMesh = meshFilter.sharedMesh;
			return;
		}
		hMesh = null;
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0002C340 File Offset: 0x0002A540
	private static void InitCameraSettings(Camera hCamera)
	{
		hCamera.enabled = false;
		hCamera.eventMask = 0;
		hCamera.depth = 1f;
		hCamera.allowHDR = false;
		hCamera.allowMSAA = false;
		hCamera.orthographic = true;
		hCamera.useOcclusionCulling = false;
		hCamera.cullingMask = 0;
		hCamera.clearFlags = CameraClearFlags.Color;
		hCamera.backgroundColor = Color.black;
		hCamera.renderingPath = RenderingPath.Forward;
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x0002C3A4 File Offset: 0x0002A5A4
	private void InitGameViewCamera()
	{
		GameObject gameObject = new GameObject("gameviewcam");
		gameObject.tag = "GameViewCamera";
		gameObject.layer = 0;
		gameObject.transform.parent = this.m_hGameViewRootTransform;
		this.m_hGameViewCamera = gameObject.AddComponent<Camera>();
		SGGameView.InitCameraSettings(this.m_hGameViewCamera);
		if (this.m_bHasFreezeFrameSupport)
		{
			this.m_hGameViewSnapshot = gameObject.AddComponent<SGFreezeFrameManager>();
			this.m_hGameViewSnapshot.Init();
		}
		this.m_hGameViewCommandBuffer = new CommandBuffer();
		this.m_hGameViewCommandBuffer.name = "Render Game View";
		this.m_hGameViewCamera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, this.m_hGameViewCommandBuffer);
		if (this.m_bHasFreezeFrameSupport)
		{
			Camera camera = (this.m_hPostGameViewCamera = new GameObject("post_gameviewcam")
			{
				transform = 
				{
					parent = this.m_hGameViewRootTransform
				}
			}.AddComponent<Camera>());
			SGGameView.InitCameraSettings(this.m_hPostGameViewCamera);
			camera.depth = 2f;
			camera.clearFlags = CameraClearFlags.Nothing;
			return;
		}
		this.m_hPostGameViewCamera = this.m_hGameViewCamera;
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x0002C49F File Offset: 0x0002A69F
	private void InitTransition()
	{
		this.m_hTransitionCommandBuffer = new CommandBuffer();
		this.m_hTransitionCommandBuffer.name = "Render Transition Plane";
		this.m_hPostGameViewCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, this.m_hTransitionCommandBuffer);
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x0002C4CF File Offset: 0x0002A6CF
	public void GetCameras(out Camera hGameViewCamera, out Camera hPostGameViewCamera)
	{
		hGameViewCamera = this.m_hGameViewCamera;
		hPostGameViewCamera = this.m_hPostGameViewCamera;
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x0002C4E4 File Offset: 0x0002A6E4
	public SGGameView()
	{
		GameObject gameObject = new GameObject("gameview");
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		this.m_hGameViewRootTransform = gameObject.transform;
		GameObject gameViewTemplate = LevelConfig.Active.gameplaySettings.gameViewTemplate;
		this.m_hGameViewConfig = gameViewTemplate.GetComponent<SGGameViewConfig>();
		this.m_hGameViewConfig.CreateMaterialInstance(SGGameViewConfig.MaterialType.Main, out this.m_hGameViewMaterialOriginal, out this.m_hGameViewMaterial);
		this.m_bHasClearSupport = this.m_hGameViewConfig.CreateMaterialInstance(SGGameViewConfig.MaterialType.Clear, out this.m_hGameViewNoiseClearMaterialOriginal, out this.m_hGameViewNoiseClearMaterial);
		this.m_bHasTransitionSupport = this.m_hGameViewConfig.CreateMaterialInstance(SGGameViewConfig.MaterialType.Transition, out this.m_hTransitionMaterialOriginal, out this.m_hTransitionMaterial);
		this.m_bHasFreezeFrameSupport = this.m_hGameViewConfig.supportFreezeFrame;
		this.InitGameViewCamera();
		this.InitTransition();
		this.m_hGameViewMesh = (this.m_hDefaultMesh = this.m_hGameViewConfig.defaultPlaneMesh);
		if (this.m_bHasClearSupport)
		{
			this.m_hGameViewNoiseClearMaterial.SetFloat(SGShaderParam.AlphaScaler, 1f);
			this.m_hGameViewNoiseClearMaterial.SetTexture("_NoiseTex", Texture2D.whiteTexture);
			this.m_hGameViewNoiseClearMaterial.SetInt("_SrcBlend", 1);
			this.m_hGameViewNoiseClearMaterial.SetInt("_DstBlend", 0);
			this.m_hGameViewNoiseClearMaterial.SetInt("_ZTest", 4);
		}
		if (this.m_bHasTransitionSupport)
		{
			this.m_hTransitionMaterial.SetColor(SGShaderParam.Color, new Color(0f, 0f, 0f, 0f));
		}
		this.m_hGameViewMaterial.SetFloat(SGShaderParam.ColorScaler, 0f);
		this.m_hGameViewMaterial.SetColor(SGShaderParam.ColorScheme, Color.black);
		this.m_bGameViewInverted = this.m_hGameViewMaterial.IsKeywordEnabled("INVERT_COLORS");
		this.OnResolutionChanged();
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x0002C6BC File Offset: 0x0002A8BC
	public Material GetTransitionMaterial()
	{
		return this.m_hTransitionMaterial;
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x0002C6C4 File Offset: 0x0002A8C4
	public Material GetOriginalTransitionMaterial()
	{
		return this.m_hTransitionMaterialOriginal;
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x0002C6CC File Offset: 0x0002A8CC
	public Material GetNoiseClearMaterial()
	{
		return this.m_hGameViewNoiseClearMaterial;
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x0002C6D4 File Offset: 0x0002A8D4
	public Material GetOriginalNoiseClearMaterial()
	{
		return this.m_hGameViewNoiseClearMaterialOriginal;
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0002C6DC File Offset: 0x0002A8DC
	public void OverrideGameViewMesh(Mesh hNewMesh, int nWidth = 0, int nHeight = 0, bool bChangeResolution = false, SGDeviceSpecific.CustomResolutionHandling nResolutionScaling = SGDeviceSpecific.CustomResolutionHandling.Relative1080p)
	{
		if (hNewMesh == null)
		{
			hNewMesh = this.m_hDefaultMesh;
		}
		this.m_hGameViewMesh = hNewMesh;
		if (nWidth > 0 && nHeight > 0)
		{
			if (bChangeResolution)
			{
				SGFW.DeviceSpecific.SetCustomGameViewSize(nWidth, nHeight, nResolutionScaling);
			}
			else
			{
				SGFW.DeviceSpecific.SetCustomGameViewAspect((float)nWidth / (float)nHeight, nWidth, nHeight, nResolutionScaling);
			}
		}
		else
		{
			SGFW.DeviceSpecific.ResetCustomValues();
		}
		this.m_bClampNoiseClear = nResolutionScaling == SGDeviceSpecific.CustomResolutionHandling.Relative1080p_DocumentClamp;
		this.UpdateRenderParams();
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x0002C750 File Offset: 0x0002A950
	public void SetAdditiveTransform(Vector3 vTranslation, Quaternion qRotation, Vector3 vScale, SGGameView.AdditiveTransformLayer nLayer)
	{
		this.m_hAdditiveTransformLayers[(int)nLayer].Set(vTranslation, qRotation, vScale);
		this.m_vAdditiveTranslation = Vector3.zero;
		this.m_qAdditiveRotation = Quaternion.identity;
		this.m_vAdditiveScale = Vector3.zero;
		for (int i = 0; i < 3; i++)
		{
			this.m_hAdditiveTransformLayers[i].Apply(ref this.m_vAdditiveTranslation, ref this.m_qAdditiveRotation, ref this.m_vAdditiveScale);
		}
		this.UpdateRenderParams();
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0002C7C0 File Offset: 0x0002A9C0
	public void SetPixelScaling(float fValue)
	{
		this.m_fAdditivePixelScaling = fValue;
		this.ApplyPixelScaling();
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x0002C7D0 File Offset: 0x0002A9D0
	public void ApplyPixelScaling()
	{
		if (this.m_fAdditivePixelScaling > 0f)
		{
			this.m_hGameViewMaterial.EnableKeyword("USE_PIXELATION");
			Vector2 vector;
			vector.x = (float)SGFW.DeviceSpecific.GAMEVIEW_RENDER_WIDTH;
			vector.y = (float)SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
			float num = (1f + this.m_fAdditivePixelScaling) * (vector.y / 1080f);
			Vector4 vector2;
			vector2.x = vector.x / num;
			vector2.y = vector.y / num;
			vector2.z = 1f / vector2.x;
			vector2.w = 1f / vector2.y;
			this.m_hGameViewMaterial.SetVector("_Pixelation", vector2);
			this.m_hGameViewMaterial.SetFloat("_PixelationRaw", this.m_fAdditivePixelScaling);
			return;
		}
		this.m_hGameViewMaterial.DisableKeyword("USE_PIXELATION");
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0002C8B8 File Offset: 0x0002AAB8
	private void UpdateRenderParams()
	{
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		float screen_RESOLUTION_SCALER = deviceSpecific.SCREEN_RESOLUTION_SCALER;
		Vector3 vector = new Vector3((float)SGFW.DeviceSpecific.GAMEVIEW_WIDTH, (float)SGFW.DeviceSpecific.GAMEVIEW_HEIGHT, 1f);
		vector.z = vector.y;
		Vector3 vector2 = vector;
		vector2 += Vector3.Scale(vector2, this.m_vAdditiveScale);
		this.m_hGameViewCamera.farClipPlane = vector2.magnitude + 0.1f;
		Vector3 vector3 = new Vector3(0f, 0f, this.m_hGameViewCamera.farClipPlane * 0.5f);
		if ((deviceSpecific.SCREEN_WIDTH - deviceSpecific.GAMEVIEW_WIDTH) % 2 == 1)
		{
			vector3.x -= 0.5f;
		}
		if ((deviceSpecific.SCREEN_HEIGHT - deviceSpecific.GAMEVIEW_HEIGHT) % 2 == 1)
		{
			vector3.y -= 0.5f;
		}
		Quaternion qAdditiveRotation = this.m_qAdditiveRotation;
		vector3 += this.m_vAdditiveTranslation * screen_RESOLUTION_SCALER;
		this.m_mGameViewWorldTransform = Matrix4x4.TRS(vector3, qAdditiveRotation, vector2);
		Vector3 vector4 = new Vector3((float)SGFW.DeviceSpecific.SCREEN_WIDTH, (float)SGFW.DeviceSpecific.SCREEN_HEIGHT, 1f);
		this.m_hGameViewCamera.farClipPlane += 0.25f;
		Vector3 vector5 = new Vector3(0f, 0f, this.m_hGameViewCamera.farClipPlane - 0.1f);
		Vector3 vector6 = vector4;
		if (this.m_bClampNoiseClear)
		{
			vector6.y = (float)SGFW.DeviceSpecific.GAMEVIEW_HEIGHT;
			if ((deviceSpecific.SCREEN_HEIGHT - deviceSpecific.GAMEVIEW_HEIGHT) % 2 == 1)
			{
				vector5.y -= 0.5f;
			}
		}
		this.m_mNoiseClearWorldTransform = Matrix4x4.TRS(vector5, Quaternion.identity, vector6);
		this.m_hGameViewCommandBuffer.Clear();
		this.m_hGameViewCommandBuffer.BeginSample("Draw Game View");
		this.m_hGameViewCommandBuffer.DrawMesh(this.m_hGameViewMesh, this.m_mGameViewWorldTransform, this.m_hGameViewMaterial);
		this.m_hGameViewCommandBuffer.EndSample("Draw Game View");
		if (this.m_bHasClearSupport)
		{
			this.m_hGameViewCommandBuffer.BeginSample("Draw Noise Clear");
			this.m_hGameViewCommandBuffer.DrawMesh(this.m_hDefaultMesh, this.m_mNoiseClearWorldTransform, this.m_hGameViewNoiseClearMaterial);
			this.m_hGameViewCommandBuffer.EndSample("Draw Noise Clear");
		}
		this.UpdateTransitionPlaneCommandBuffer();
		this.ApplyPixelScaling();
		if (this.m_bHasFreezeFrameSupport)
		{
			this.m_hPostGameViewCamera.farClipPlane = this.m_hGameViewCamera.farClipPlane;
		}
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0002CB23 File Offset: 0x0002AD23
	public void OnFreezeFrameStart()
	{
		if (this.m_bHasFreezeFrameSupport)
		{
			this.m_hGameViewSnapshot.SwapRenderTargets();
		}
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0002CB38 File Offset: 0x0002AD38
	public void SetTransitionUsesFreezeFrame(bool bValue)
	{
		this.m_bTransitionUsesFreezeFrame = bValue;
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0002CB44 File Offset: 0x0002AD44
	public void UpdateTransitionPlaneCommandBuffer()
	{
		this.m_hTransitionCommandBuffer.Clear();
		if (this.m_bHasTransitionSupport && this.m_bTransitionPlaneEnabled)
		{
			if (this.m_bHasFreezeFrameSupport)
			{
				if (this.m_bTransitionUsesFreezeFrame)
				{
					this.m_hTransitionMaterial.EnableKeyword("USE_FREEZE_FRAME");
				}
				else
				{
					this.m_hTransitionMaterial.DisableKeyword("USE_FREEZE_FRAME");
				}
				RenderTexture freezeFrame = this.m_hGameViewSnapshot.GetFreezeFrame();
				RenderTexture currentFrame = this.m_hGameViewSnapshot.GetCurrentFrame();
				if (freezeFrame.width == currentFrame.width && freezeFrame.height == currentFrame.height)
				{
					this.m_hTransitionMaterial.SetTexture("_FreezeFrameTex", freezeFrame);
				}
				else
				{
					this.m_hTransitionMaterial.SetTexture("_FreezeFrameTex", SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
				}
				this.m_hTransitionMaterial.SetTexture(SGShaderParam.MainTex, currentFrame);
			}
			this.m_hTransitionCommandBuffer.DrawMesh(this.m_hDefaultMesh, this.m_mNoiseClearWorldTransform, this.m_hTransitionMaterial);
		}
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0002CC34 File Offset: 0x0002AE34
	public void SetBlurQuality(BlurPostEffect.Quality nQuality, string sActiveKeyword)
	{
		this.m_hGameViewMaterial.DisableKeyword("QUALITY_EVEN_EVEN_LOWER");
		this.m_hGameViewMaterial.DisableKeyword("QUALITY_EVEN_LOWER");
		this.m_hGameViewMaterial.DisableKeyword("QUALITY_LOW");
		this.m_hGameViewMaterial.DisableKeyword("QUALITY_MEDIUM");
		this.m_hGameViewMaterial.DisableKeyword("QUALITY_HIGH");
		this.m_nBlurQuality = nQuality;
		if (this.m_nBlurQuality != BlurPostEffect.Quality.Disabled)
		{
			this.SetFilterMode(FilterMode.Bilinear);
			this.m_hGameViewMaterial.EnableKeyword(sActiveKeyword);
		}
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0002CCB8 File Offset: 0x0002AEB8
	public void SetBlurResolveParams(Vector4[] vBlurData)
	{
		this.m_hGameViewMaterial.SetVectorArray("_BlurData", vBlurData);
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0002CCCC File Offset: 0x0002AECC
	public void OnResolutionChanged()
	{
		this.UpdateRenderTexture();
		this.m_hGameViewCamera.orthographicSize = (float)SGFW.DeviceSpecific.SCREEN_HEIGHT / 2f;
		if (this.m_bHasFreezeFrameSupport)
		{
			this.m_hPostGameViewCamera.orthographicSize = (float)SGFW.DeviceSpecific.SCREEN_HEIGHT / 2f;
		}
		this.UpdateRenderParams();
		this.SetGameViewShaderParams();
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0002CD2C File Offset: 0x0002AF2C
	private void SetGameViewShaderParams()
	{
		float num = (float)SGFW.DeviceSpecific.GAMEVIEW_WIDTH;
		float num2 = (float)SGFW.DeviceSpecific.GAMEVIEW_HEIGHT;
		Shader.SetGlobalFloat("_GameViewAspectRatio", num / num2);
		Shader.SetGlobalVector("_GameViewDisplayParams", new Vector4(num, num2, 1f / num, 1f / num2));
		Shader.SetGlobalFloat("_GameViewResolutionScaler", SGFW.DeviceSpecific.GAMEVIEW_RESOLUTION_SCALER);
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0002CD94 File Offset: 0x0002AF94
	public void UpdateRenderTexture()
	{
		int gameview_RENDER_WIDTH = SGFW.DeviceSpecific.GAMEVIEW_RENDER_WIDTH;
		int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		RenderTextureFormat renderTextureFormat = ((instance != null) ? instance.GetMainRenderTextureFormat() : RenderTextureFormat.ARGB32);
		if (this.m_hGameViewRenderTexture == null)
		{
			this.m_hGameViewRenderTexture = new RenderTexture(gameview_RENDER_WIDTH, gameview_RENDER_HEIGHT, 24, renderTextureFormat);
			this.m_hGameViewRenderTexture.filterMode = this.m_nFilterMode;
			this.m_hGameViewRenderTexture.wrapMode = TextureWrapMode.Mirror;
			this.m_hGameViewRenderTexture.name = "gameview_rt";
			this.m_hGameViewRenderTexture.antiAliasing = ((QualitySettings.antiAliasing > 0) ? QualitySettings.antiAliasing : 1);
			this.m_hGameViewMaterial.mainTexture = this.m_hGameViewRenderTexture;
			return;
		}
		if (this.m_hGameViewRenderTexture.width != gameview_RENDER_WIDTH || this.m_hGameViewRenderTexture.height != gameview_RENDER_HEIGHT || this.m_hGameViewRenderTexture.format != renderTextureFormat)
		{
			this.m_hGameViewRenderTexture.Release();
			this.m_hGameViewRenderTexture.width = gameview_RENDER_WIDTH;
			this.m_hGameViewRenderTexture.height = gameview_RENDER_HEIGHT;
			this.m_hGameViewRenderTexture.format = renderTextureFormat;
			this.m_hGameViewRenderTexture.Create();
		}
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0002CEAD File Offset: 0x0002B0AD
	public void SetFilterMode(FilterMode nFilterMode)
	{
		if (this.m_nBlurQuality != BlurPostEffect.Quality.Disabled)
		{
			nFilterMode = FilterMode.Bilinear;
		}
		if (this.m_nFilterMode != nFilterMode)
		{
			this.m_nFilterMode = nFilterMode;
			if (this.m_hGameViewRenderTexture != null)
			{
				this.m_hGameViewRenderTexture.filterMode = nFilterMode;
			}
		}
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0002CEE9 File Offset: 0x0002B0E9
	public Material GetOriginalGameViewMaterial()
	{
		return this.m_hGameViewMaterialOriginal;
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0002CEF1 File Offset: 0x0002B0F1
	public Material GetGameViewMaterial()
	{
		return this.m_hGameViewMaterial;
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0002CEF9 File Offset: 0x0002B0F9
	public RenderTexture GetRenderTexture()
	{
		return this.m_hGameViewRenderTexture;
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0002CF04 File Offset: 0x0002B104
	public void SetColorsInverted(bool bEnable)
	{
		if (bEnable)
		{
			if (!this.m_bGameViewInverted)
			{
				this.m_bGameViewInverted = true;
				this.m_hGameViewMaterial.EnableKeyword("INVERT_COLORS");
				return;
			}
		}
		else if (this.m_bGameViewInverted)
		{
			this.m_bGameViewInverted = false;
			this.m_hGameViewMaterial.DisableKeyword("INVERT_COLORS");
		}
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x0002CF54 File Offset: 0x0002B154
	public void SetEnabled(bool bEnable, bool bFadeIn)
	{
		if (bEnable && !this.m_hGameViewCamera.enabled)
		{
			if (bFadeIn)
			{
				this.m_fGameViewColorFadeValue = 1f;
				this.m_bGameViewColorFadeInRequested = true;
				this.m_hGameViewMaterial.SetColor(SGShaderParam.ColorScheme, Color.black);
				this.m_hGameViewMaterial.SetFloat(SGShaderParam.ColorScaler, this.m_fGameViewColorFadeValue);
			}
			else
			{
				this.m_fGameViewColorFadeValue = 0f;
				this.m_hGameViewMaterial.SetFloat(SGShaderParam.ColorScaler, this.m_fGameViewColorFadeValue);
			}
		}
		this.m_hGameViewCamera.enabled = bEnable;
		if (this.m_bHasFreezeFrameSupport)
		{
			this.m_hPostGameViewCamera.enabled = bEnable;
		}
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x0002CFF4 File Offset: 0x0002B1F4
	public void SetTransitionPlaneEnabled(bool bValue)
	{
		bool flag = this.m_bTransitionPlaneEnabled != bValue;
		this.m_bTransitionPlaneEnabled = bValue;
		if (flag)
		{
			this.UpdateRenderParams();
		}
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x0002D014 File Offset: 0x0002B214
	public void OnUpdate(float fDeltaTime, float fTimeScaleIndependentDeltaTime)
	{
		if (this.m_bGameViewColorFadeInRequested)
		{
			this.m_fGameViewColorFadeValue -= fTimeScaleIndependentDeltaTime * 10f;
			if (this.m_fGameViewColorFadeValue < 0f)
			{
				this.m_fGameViewColorFadeValue = 0f;
				this.m_bGameViewColorFadeInRequested = false;
			}
			this.m_hGameViewMaterial.SetFloat(SGShaderParam.ColorScaler, this.m_fGameViewColorFadeValue);
		}
	}

	// Token: 0x060006F0 RID: 1776 RVA: 0x0002D072 File Offset: 0x0002B272
	public void SetTransitionPlaneOverrideValues(Color cColor, float fBlend)
	{
		if (this.m_hTransitionMaterial != null)
		{
			this.m_hTransitionMaterial.SetColor("_ColorOverride", cColor);
			this.m_hTransitionMaterial.SetFloat("_ColorOverrideBlend", fBlend);
		}
	}

	// Token: 0x040007C1 RID: 1985
	private static SGGameView l_hInstance;

	// Token: 0x040007C2 RID: 1986
	private SGGameViewConfig m_hGameViewConfig;

	// Token: 0x040007C3 RID: 1987
	private bool m_bGameViewInverted;

	// Token: 0x040007C4 RID: 1988
	private float m_fGameViewColorFadeValue;

	// Token: 0x040007C5 RID: 1989
	private bool m_bGameViewColorFadeInRequested;

	// Token: 0x040007C6 RID: 1990
	private Transform m_hGameViewRootTransform;

	// Token: 0x040007C7 RID: 1991
	private Camera m_hGameViewCamera;

	// Token: 0x040007C8 RID: 1992
	private Camera m_hPostGameViewCamera;

	// Token: 0x040007C9 RID: 1993
	private SGFreezeFrameManager m_hGameViewSnapshot;

	// Token: 0x040007CA RID: 1994
	private Material m_hGameViewMaterialOriginal;

	// Token: 0x040007CB RID: 1995
	private Material m_hGameViewMaterial;

	// Token: 0x040007CC RID: 1996
	private Material m_hGameViewNoiseClearMaterialOriginal;

	// Token: 0x040007CD RID: 1997
	private Material m_hGameViewNoiseClearMaterial;

	// Token: 0x040007CE RID: 1998
	private Material m_hTransitionMaterialOriginal;

	// Token: 0x040007CF RID: 1999
	private Material m_hTransitionMaterial;

	// Token: 0x040007D0 RID: 2000
	private RenderTexture m_hGameViewRenderTexture;

	// Token: 0x040007D1 RID: 2001
	private Mesh m_hGameViewMesh;

	// Token: 0x040007D2 RID: 2002
	private Mesh m_hDefaultMesh;

	// Token: 0x040007D3 RID: 2003
	private Vector3 m_vAdditiveTranslation;

	// Token: 0x040007D4 RID: 2004
	private Quaternion m_qAdditiveRotation = Quaternion.identity;

	// Token: 0x040007D5 RID: 2005
	private Vector3 m_vAdditiveScale;

	// Token: 0x040007D6 RID: 2006
	private float m_fAdditivePixelScaling;

	// Token: 0x040007D7 RID: 2007
	private SGGameView.AdditiveTransform[] m_hAdditiveTransformLayers = SGHelpers.AllocateArrayWithInstances<SGGameView.AdditiveTransform>(3);

	// Token: 0x040007D8 RID: 2008
	private CommandBuffer m_hGameViewCommandBuffer;

	// Token: 0x040007D9 RID: 2009
	private CommandBuffer m_hTransitionCommandBuffer;

	// Token: 0x040007DA RID: 2010
	private FilterMode m_nFilterMode;

	// Token: 0x040007DB RID: 2011
	private bool m_bTransitionPlaneEnabled = true;

	// Token: 0x040007DC RID: 2012
	private bool m_bHasClearSupport;

	// Token: 0x040007DD RID: 2013
	private bool m_bHasTransitionSupport;

	// Token: 0x040007DE RID: 2014
	private bool m_bHasFreezeFrameSupport;

	// Token: 0x040007DF RID: 2015
	private BlurPostEffect.Quality m_nBlurQuality = BlurPostEffect.Quality.Disabled;

	// Token: 0x040007E0 RID: 2016
	private Matrix4x4 m_mGameViewWorldTransform;

	// Token: 0x040007E1 RID: 2017
	private Matrix4x4 m_mNoiseClearWorldTransform;

	// Token: 0x040007E2 RID: 2018
	public bool m_bClampNoiseClear;

	// Token: 0x040007E3 RID: 2019
	private bool m_bTransitionUsesFreezeFrame;

	// Token: 0x02000295 RID: 661
	[Serializable]
	public class MoveOnBeat
	{
		// Token: 0x06001C3E RID: 7230 RVA: 0x000E64BC File Offset: 0x000E46BC
		public void GetValues(float fTrackTime, out Vector3 vTranslation, out Quaternion qRotation, out Vector3 vScale)
		{
			float num = 60f / Mathf.Max((float)this.bpm * this.bpmMultiplier, 1f);
			float num2 = Mathf.Clamp01((Mathf.Abs(fTrackTime + num * this.bpmOffset) - (float)((int)(Mathf.Abs(fTrackTime + num * this.bpmOffset) / num)) * num) / num);
			vTranslation.x = this.translateX.Evaluate(num2);
			vTranslation.y = this.translateY.Evaluate(num2);
			vTranslation.z = 0f;
			qRotation = Quaternion.Euler(this.rotationX.Evaluate(num2), this.rotationY.Evaluate(num2), this.rotationZ.Evaluate(num2));
			vScale.x = this.scaleX.Evaluate(num2);
			vScale.y = this.scaleY.Evaluate(num2);
			vScale.z = this.scaleZ.Evaluate(num2);
		}

		// Token: 0x04002305 RID: 8965
		public int bpm = 120;

		// Token: 0x04002306 RID: 8966
		public float bpmMultiplier = 1f;

		// Token: 0x04002307 RID: 8967
		public float bpmOffset;

		// Token: 0x04002308 RID: 8968
		[Space(10f)]
		[CopyableAnimCurve]
		public AnimationCurve translateX = new AnimationCurve();

		// Token: 0x04002309 RID: 8969
		[CopyableAnimCurve]
		public AnimationCurve translateY = new AnimationCurve();

		// Token: 0x0400230A RID: 8970
		[Space(10f)]
		[CopyableAnimCurve]
		public AnimationCurve rotationX = new AnimationCurve();

		// Token: 0x0400230B RID: 8971
		[CopyableAnimCurve]
		public AnimationCurve rotationY = new AnimationCurve();

		// Token: 0x0400230C RID: 8972
		[CopyableAnimCurve]
		public AnimationCurve rotationZ = new AnimationCurve();

		// Token: 0x0400230D RID: 8973
		[Space(10f)]
		[CopyableAnimCurve]
		public AnimationCurve scaleX = new AnimationCurve();

		// Token: 0x0400230E RID: 8974
		[CopyableAnimCurve]
		public AnimationCurve scaleY = new AnimationCurve();

		// Token: 0x0400230F RID: 8975
		[CopyableAnimCurve]
		public AnimationCurve scaleZ = new AnimationCurve();
	}

	// Token: 0x02000296 RID: 662
	public enum AdditiveTransformLayer
	{
		// Token: 0x04002311 RID: 8977
		Distortion,
		// Token: 0x04002312 RID: 8978
		Transition,
		// Token: 0x04002313 RID: 8979
		CameraZoneModifier,
		// Token: 0x04002314 RID: 8980
		Count
	}

	// Token: 0x02000297 RID: 663
	private class AdditiveTransform
	{
		// Token: 0x06001C40 RID: 7232 RVA: 0x000E662C File Offset: 0x000E482C
		public void Apply(ref Vector3 vTranslation, ref Quaternion qRotation, ref Vector3 vScale)
		{
			vTranslation += this.m_vTranslation;
			qRotation *= this.m_qRotation;
			vScale += this.m_vScale;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x000E667E File Offset: 0x000E487E
		public void Set(Vector3 vTranslation, Quaternion qRotation, Vector3 vScale)
		{
			this.m_vTranslation = vTranslation;
			this.m_qRotation = qRotation;
			this.m_vScale = vScale;
		}

		// Token: 0x04002315 RID: 8981
		public Vector3 m_vTranslation = Vector3.zero;

		// Token: 0x04002316 RID: 8982
		public Quaternion m_qRotation = Quaternion.identity;

		// Token: 0x04002317 RID: 8983
		public Vector3 m_vScale = Vector3.zero;
	}
}
