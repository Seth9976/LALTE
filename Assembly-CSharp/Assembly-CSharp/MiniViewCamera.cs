using System;
using UnityEngine;

// Token: 0x02000006 RID: 6
[RequireComponent(typeof(Camera))]
public class MiniViewCamera : MonoBehaviour
{
	// Token: 0x0600000C RID: 12 RVA: 0x00002632 File Offset: 0x00000832
	private void UpdateMeshRenders()
	{
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002634 File Offset: 0x00000834
	private void Awake()
	{
		this.m_hCamera = base.GetComponent<Camera>();
		this.m_hUIElementsRenderer = this.GetOrAddComponent<UIElementsRenderer>();
		SGFW.DeviceSpecific.SetMiniViewSize(LevelConfig.Active.gameplaySettings.miniViewSizeLow, GameplaySettings.MiniViewResolution.Low);
		this.UpdateMeshRenders();
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000266A File Offset: 0x0000086A
	public RenderTexture GetRenderTexture()
	{
		return this.m_hRenderTexture;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002672 File Offset: 0x00000872
	private void OnEnable()
	{
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002674 File Offset: 0x00000874
	private void OnDisable()
	{
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002676 File Offset: 0x00000876
	public void SetFilterMode(FilterMode nFilterMode)
	{
		if (this.m_nFilterMode != nFilterMode)
		{
			this.m_nFilterMode = nFilterMode;
			if (this.m_hRenderTexture != null)
			{
				this.m_hRenderTexture.filterMode = nFilterMode;
			}
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000026A2 File Offset: 0x000008A2
	public void SetRenderTextureOverride(RenderTexture hOverride)
	{
		this.m_hRenderTextureOverride = hOverride;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000026AC File Offset: 0x000008AC
	private void UpdateRenderTexture()
	{
		if (this.m_hRenderTextureOverride != null)
		{
			this.m_hCamera.targetTexture = this.m_hRenderTextureOverride;
			this.m_hCamera.ResetAspect();
			return;
		}
		if (this.renderTexture != null)
		{
			this.m_hRenderTexture = this.renderTexture;
		}
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		if (this.m_hRenderTexture == null || this.m_hRenderTexture.width != deviceSpecific.MINIVIEW_WIDTH || this.m_hRenderTexture.height != deviceSpecific.MINIVIEW_HEIGHT)
		{
			if (this.m_hRenderTexture != null)
			{
				this.m_hRenderTexture.Release();
				this.m_hRenderTexture.width = deviceSpecific.MINIVIEW_WIDTH;
				this.m_hRenderTexture.height = deviceSpecific.MINIVIEW_HEIGHT;
				this.m_hRenderTexture.Create();
			}
			else
			{
				if (this.m_hRenderTexture != null)
				{
					global::UnityEngine.Object.Destroy(this.m_hRenderTexture);
				}
				this.m_hRenderTexture = new RenderTexture(deviceSpecific.MINIVIEW_HEIGHT, deviceSpecific.MINIVIEW_HEIGHT, 24, RenderTextureFormat.ARGB32);
			}
			this.m_hRenderTexture.filterMode = this.m_nFilterMode;
		}
		this.m_hCamera.targetTexture = this.m_hRenderTexture;
		this.m_hCamera.ResetAspect();
		if (this.m_hMaterial != null)
		{
			this.m_hMaterial.mainTexture = this.m_hRenderTexture;
		}
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002803 File Offset: 0x00000A03
	private void OnPreCull()
	{
		this.UpdateRenderTexture();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000280B File Offset: 0x00000A0B
	private void OnPreRender()
	{
		Shader.SetGlobalFloat("_IsRenderingMiniViewCamera", 1f);
	}

	// Token: 0x06000016 RID: 22 RVA: 0x0000281C File Offset: 0x00000A1C
	private void OnPostRender()
	{
		Shader.SetGlobalFloat("_IsRenderingMiniViewCamera", 0f);
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0000282D File Offset: 0x00000A2D
	private static void SmartDestroy<ObjectType>(ref ObjectType hObject) where ObjectType : global::UnityEngine.Object
	{
		if (hObject != null)
		{
			global::UnityEngine.Object.Destroy(hObject);
			hObject = default(ObjectType);
		}
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000285C File Offset: 0x00000A5C
	private void OnDestroy()
	{
		if (this.m_hCamera != null && this.m_hCamera.targetTexture == this.m_hRenderTexture)
		{
			this.m_hCamera.targetTexture = null;
		}
		if (this.renderTexture == null)
		{
			MiniViewCamera.SmartDestroy<RenderTexture>(ref this.m_hRenderTexture);
		}
		else
		{
			this.renderTexture.Release();
			this.renderTexture.width = (this.renderTexture.height = 400);
			this.renderTexture.filterMode = FilterMode.Bilinear;
			this.renderTexture.Create();
		}
		MiniViewCamera.SmartDestroy<Material>(ref this.m_hMaterial);
	}

	// Token: 0x0400001A RID: 26
	private Camera m_hCamera;

	// Token: 0x0400001B RID: 27
	private RenderTexture m_hRenderTexture;

	// Token: 0x0400001C RID: 28
	private RenderTexture m_hRenderTextureOverride;

	// Token: 0x0400001D RID: 29
	private Material m_hMaterial;

	// Token: 0x0400001E RID: 30
	public Material material;

	// Token: 0x0400001F RID: 31
	public RenderTexture renderTexture;

	// Token: 0x04000020 RID: 32
	private UIElementsRenderer m_hUIElementsRenderer;

	// Token: 0x04000021 RID: 33
	private FilterMode m_nFilterMode = FilterMode.Bilinear;

	// Token: 0x04000022 RID: 34
	private const int DEFAULT_RENDER_TEXTURE_SIZE = 400;
}
