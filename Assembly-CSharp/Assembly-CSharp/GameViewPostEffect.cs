using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000084 RID: 132
[ExecuteInEditMode]
public class GameViewPostEffect : MonoBehaviour, IBlitOverride
{
	// Token: 0x06000620 RID: 1568 RVA: 0x00028980 File Offset: 0x00026B80
	private void Awake()
	{
		this.InitMaterial();
		this.m_hCamera = base.GetComponent<Camera>();
		this.m_hCamera.TryGetComponent<BlurPostEffect>(out this.m_hBlurPostEffect);
		if (this.transitionPlaneMesh != null && this.transitionMaterial != null)
		{
			this.m_hTransitionPlaneCommandBuffer = new CommandBuffer();
			this.m_hTransitionPlaneCommandBuffer.name = "Transition Plane Command Buffer";
			this.m_hTransitionPlaneMaterial = global::UnityEngine.Object.Instantiate<Material>(this.transitionMaterial);
			this.m_hTransitionPlaneMaterial.SetColor(SGShaderParam.Color, new Color(0f, 0f, 0f, 0f));
		}
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x00028A22 File Offset: 0x00026C22
	private void OnEnable()
	{
		if (this.m_hTransitionPlaneCommandBuffer != null)
		{
			this.m_hCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, this.m_hTransitionPlaneCommandBuffer);
		}
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x00028A3F File Offset: 0x00026C3F
	private void OnDisable()
	{
		if (this.m_hTransitionPlaneCommandBuffer != null)
		{
			this.m_hCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_hTransitionPlaneCommandBuffer);
		}
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00028A5C File Offset: 0x00026C5C
	private void UpdateCommandBuffer()
	{
		if (this.m_hTransitionPlaneCommandBuffer != null)
		{
			this.m_hCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_hTransitionPlaneCommandBuffer);
			this.m_hCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, this.m_hTransitionPlaneCommandBuffer);
			int pixelWidth = this.m_hCamera.pixelWidth;
			int pixelHeight = this.m_hCamera.pixelHeight;
			float nearClipPlane = this.m_hCamera.nearClipPlane;
			float farClipPlane = this.m_hCamera.farClipPlane;
			if (this.m_nCurrentRenderWidth != pixelWidth || this.m_nCurrentRenderHeight != pixelHeight || this.m_fTransitionPlaneZ < nearClipPlane || this.m_fTransitionPlaneZ > farClipPlane)
			{
				this.m_nCurrentRenderWidth = pixelWidth;
				this.m_nCurrentRenderHeight = pixelHeight;
				this.m_fTransitionPlaneZ = farClipPlane - 0.1f;
				Matrix4x4 matrix4x;
				Matrix4x4 matrix4x2;
				SGHelpers.CameraUtils.GetOrthoProjectionForUI((float)this.m_hCamera.pixelHeight * 0.5f, this.m_hCamera.aspect, out matrix4x, out matrix4x2);
				this.m_hTransitionPlaneCommandBuffer.Clear();
				this.m_hTransitionPlaneCommandBuffer.SetViewProjectionMatrices(matrix4x, matrix4x2);
				Vector3 vector = new Vector3((float)this.m_nCurrentRenderWidth, (float)this.m_nCurrentRenderHeight, 1f);
				Matrix4x4 matrix4x3 = Matrix4x4.TRS(new Vector3(0f, 0f, this.m_fTransitionPlaneZ), Quaternion.identity, vector);
				this.m_hTransitionPlaneCommandBuffer.DrawMesh(this.transitionPlaneMesh, matrix4x3, this.m_hTransitionPlaneMaterial);
			}
		}
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x00028BA4 File Offset: 0x00026DA4
	private void InitMaterial()
	{
		if (this.m_hMaterial == null && this.gameViewMaterial != null)
		{
			this.m_hMaterial = global::UnityEngine.Object.Instantiate<Material>(this.gameViewMaterial);
			this.m_bInvertColors = this.m_hMaterial.IsKeywordEnabled("INVERT_COLORS");
			this.m_hMaterial.SetInt("_SrcBlend", 1);
			this.m_hMaterial.SetInt("_DstBlend", 0);
			this.m_hMaterial.SetInt("_ZTest", 8);
			this.m_hMaterial.SetInt("_ZWrite", 0);
		}
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x00028C38 File Offset: 0x00026E38
	public void Blit(RenderTexture hSource, RenderTexture hDestination)
	{
		this.InitMaterial();
		this.UpdateCommandBuffer();
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		if (this.m_hMaterial == null)
		{
			Graphics.Blit(hSource, hDestination);
			return;
		}
		if (this.m_hBlurPostEffect != null)
		{
			this.m_hMaterial.DisableKeyword("QUALITY_EVEN_EVEN_LOWER");
			this.m_hMaterial.DisableKeyword("QUALITY_EVEN_LOWER");
			this.m_hMaterial.DisableKeyword("QUALITY_LOW");
			this.m_hMaterial.DisableKeyword("QUALITY_MEDIUM");
			this.m_hMaterial.DisableKeyword("QUALITY_HIGH");
			if (this.m_hBlurPostEffect.GetQuality() != BlurPostEffect.Quality.Disabled)
			{
				this.m_hMaterial.EnableKeyword(this.m_hBlurPostEffect.GetQualityKeyword());
				this.m_hBlurPostEffect.SetupPass(false, this.m_hMaterial);
			}
		}
		if (this.m_fAdditivePixelScaling > 0f)
		{
			this.m_hMaterial.EnableKeyword("USE_PIXELATION");
			Vector2 vector;
			vector.x = (float)SGFW.DeviceSpecific.MINIVIEW_WIDTH;
			vector.y = (float)SGFW.DeviceSpecific.MINIVIEW_HEIGHT;
			float num = (1f + this.m_fAdditivePixelScaling) * (vector.y / 1080f);
			Vector4 vector2;
			vector2.x = vector.x / num;
			vector2.y = vector.y / num;
			vector2.z = 1f / vector2.x;
			vector2.w = 1f / vector2.y;
			this.m_hMaterial.SetVector("_Pixelation", vector2);
			this.m_hMaterial.SetFloat("_PixelationRaw", this.m_fAdditivePixelScaling);
		}
		else
		{
			this.m_hMaterial.DisableKeyword("USE_PIXELATION");
		}
		float num2 = (float)this.m_hCamera.pixelWidth;
		float num3 = (float)this.m_hCamera.pixelHeight;
		this.m_hMaterial.SetFloat("_GameViewAspectRatio", num2 / num3);
		this.m_hMaterial.SetVector("_GameViewDisplayParams", new Vector4(num2, num3, 1f / num2, 1f / num3));
		this.m_hMaterial.SetFloat("_GameViewResolutionScaler", 1f);
		this.m_hMaterial.SetColor(SGShaderParam.ColorScheme, this.m_cColorScheme);
		this.m_hMaterial.SetFloat(SGShaderParam.ColorScaler, this.m_fColorScaler);
		Graphics.Blit(hSource, hDestination, this.m_hMaterial, 0);
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x00028E9B File Offset: 0x0002709B
	public Material GetOriginalTransitionMaterial()
	{
		return this.transitionMaterial;
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x00028EA3 File Offset: 0x000270A3
	public Material GetTransitionMaterial()
	{
		if (this.m_hTransitionPlaneMaterial == null && this.transitionMaterial != null)
		{
			this.m_hTransitionPlaneMaterial = global::UnityEngine.Object.Instantiate<Material>(this.transitionMaterial);
		}
		return this.m_hTransitionPlaneMaterial;
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x00028ED8 File Offset: 0x000270D8
	public Material GetOriginalGameViewMaterial()
	{
		return this.gameViewMaterial;
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x00028EE0 File Offset: 0x000270E0
	public Material GetGameViewMaterial()
	{
		if (this.m_hMaterial == null && this.gameViewMaterial != null)
		{
			this.m_hMaterial = global::UnityEngine.Object.Instantiate<Material>(this.gameViewMaterial);
			this.m_bInvertColors = this.m_hMaterial.IsKeywordEnabled("INVERT_COLORS");
		}
		return this.m_hMaterial;
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x00028F36 File Offset: 0x00027136
	public void SetPixelScaling(float fPixelScaling)
	{
		this.m_fAdditivePixelScaling = fPixelScaling;
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x00028F3F File Offset: 0x0002713F
	public void SetInvertColors(bool bInvertColors)
	{
		if (this.m_bInvertColors != bInvertColors)
		{
			this.m_bInvertColors = bInvertColors;
			if (this.m_bInvertColors)
			{
				this.m_hMaterial.EnableKeyword("INVERT_COLORS");
				return;
			}
			this.m_hMaterial.DisableKeyword("INVERT_COLORS");
		}
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x00028F7A File Offset: 0x0002717A
	public void SetColorScheme(Color cColor)
	{
		this.m_cColorScheme = cColor;
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x00028F83 File Offset: 0x00027183
	public void SetColorScaler(float fColorScaler)
	{
		this.m_fColorScaler = fColorScaler;
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x00028F8C File Offset: 0x0002718C
	private void OnDestroy()
	{
		if (this.m_hTransitionPlaneCommandBuffer != null)
		{
			this.m_hTransitionPlaneCommandBuffer.Release();
		}
		if (this.m_hMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.m_hMaterial);
		}
	}

	// Token: 0x0400074F RID: 1871
	public Material gameViewMaterial;

	// Token: 0x04000750 RID: 1872
	public Material transitionMaterial;

	// Token: 0x04000751 RID: 1873
	public Mesh transitionPlaneMesh;

	// Token: 0x04000752 RID: 1874
	private Material m_hMaterial;

	// Token: 0x04000753 RID: 1875
	private Material m_hTransitionPlaneMaterial;

	// Token: 0x04000754 RID: 1876
	private Color m_cColorScheme = Color.black;

	// Token: 0x04000755 RID: 1877
	private float m_fColorScaler;

	// Token: 0x04000756 RID: 1878
	private bool m_bInvertColors;

	// Token: 0x04000757 RID: 1879
	private float m_fAdditivePixelScaling;

	// Token: 0x04000758 RID: 1880
	private Camera m_hCamera;

	// Token: 0x04000759 RID: 1881
	private CommandBuffer m_hTransitionPlaneCommandBuffer;

	// Token: 0x0400075A RID: 1882
	private int m_nCurrentRenderWidth = -1;

	// Token: 0x0400075B RID: 1883
	private int m_nCurrentRenderHeight = -1;

	// Token: 0x0400075C RID: 1884
	private float m_fTransitionPlaneZ = -1f;

	// Token: 0x0400075D RID: 1885
	private BlurPostEffect m_hBlurPostEffect;
}
