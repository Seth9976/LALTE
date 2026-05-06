using System;
using UnityEngine;

// Token: 0x0200003A RID: 58
[RequireComponent(typeof(Camera))]
public class SGFreezeFrameManager : MonoBehaviour
{
	// Token: 0x0600022C RID: 556 RVA: 0x000123ED File Offset: 0x000105ED
	public RenderTexture GetCurrentFrame()
	{
		return this.m_hCurrentFrame;
	}

	// Token: 0x0600022D RID: 557 RVA: 0x000123F5 File Offset: 0x000105F5
	public RenderTexture GetFreezeFrame()
	{
		return this.m_hFreezeFrame;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x000123FD File Offset: 0x000105FD
	public void SwapRenderTargets()
	{
		SGHelpers.Swap<RenderTexture>(ref this.m_hFreezeFrame, ref this.m_hCurrentFrame);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00012410 File Offset: 0x00010610
	public void Init()
	{
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		this.m_hCamera = base.GetComponent<Camera>();
		int i = 0;
		int num = this.m_hRenderTexture.Length;
		while (i < num)
		{
			this.m_hRenderTexture[i] = new RenderTexture(deviceSpecific.SCREEN_WIDTH, deviceSpecific.SCREEN_HEIGHT, 24, RenderTextureFormat.ARGB32);
			i++;
		}
		this.m_hCurrentFrame = this.m_hRenderTexture[0];
		this.m_hFreezeFrame = this.m_hRenderTexture[1];
		this.m_hCurrentFrame.name = "FrameA";
		this.m_hFreezeFrame.name = "FrameB";
	}

	// Token: 0x06000230 RID: 560 RVA: 0x0001249C File Offset: 0x0001069C
	public void OnPreCull()
	{
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		if (this.m_hCurrentFrame.width != deviceSpecific.SCREEN_WIDTH || this.m_hCurrentFrame.height != deviceSpecific.SCREEN_HEIGHT)
		{
			this.m_hCurrentFrame.Release();
			this.m_hCurrentFrame.width = deviceSpecific.SCREEN_WIDTH;
			this.m_hCurrentFrame.height = deviceSpecific.SCREEN_HEIGHT;
			this.m_hCurrentFrame.Create();
		}
		this.m_hCamera.targetTexture = this.m_hCurrentFrame;
		this.m_hCamera.ResetAspect();
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0001252A File Offset: 0x0001072A
	public void OnPostRender()
	{
		this.m_hCamera.targetTexture = null;
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00012538 File Offset: 0x00010738
	public void OnDestroy()
	{
		if (this.m_hRenderTexture != null)
		{
			int i = 0;
			int num = this.m_hRenderTexture.Length;
			while (i < num)
			{
				RenderTexture renderTexture = this.m_hRenderTexture[i];
				if (renderTexture != null)
				{
					renderTexture.Release();
					global::UnityEngine.Object.Destroy(renderTexture);
				}
				i++;
			}
		}
	}

	// Token: 0x040004BA RID: 1210
	public bool renderToTexture;

	// Token: 0x040004BB RID: 1211
	private Camera m_hCamera;

	// Token: 0x040004BC RID: 1212
	private RenderTexture[] m_hRenderTexture = new RenderTexture[2];

	// Token: 0x040004BD RID: 1213
	public RenderTexture m_hFreezeFrame;

	// Token: 0x040004BE RID: 1214
	public RenderTexture m_hCurrentFrame;
}
