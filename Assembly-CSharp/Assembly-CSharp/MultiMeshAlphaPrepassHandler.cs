using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200008A RID: 138
public class MultiMeshAlphaPrepassHandler : MonoBehaviour
{
	// Token: 0x0600066F RID: 1647 RVA: 0x0002AC94 File Offset: 0x00028E94
	private void Awake()
	{
		this.m_hCommandBuffer = new CommandBuffer();
		MultiMeshAlphaPrepassNode[] array = global::UnityEngine.Object.FindObjectsOfType<MultiMeshAlphaPrepassNode>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetParentGroup(this);
		}
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x0002ACCA File Offset: 0x00028ECA
	private void OnDestroy()
	{
		if (this.m_hCommandBuffer != null)
		{
			this.m_hCommandBuffer.Release();
		}
		this.m_hCommandBuffer = null;
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x0002ACE6 File Offset: 0x00028EE6
	public void QueueWillRender(Renderer hRenderer)
	{
		if (!this.m_bIsRendering)
		{
			this.m_bIsRendering = true;
			Camera.current.AddCommandBuffer(CameraEvent.BeforeForwardAlpha, this.m_hCommandBuffer);
		}
		this.m_hCommandBuffer.DrawRenderer(hRenderer, this.material, 0);
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x0002AD1C File Offset: 0x00028F1C
	private void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.Global_OnPreCull));
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(this.Global_OnPostRender));
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x0002AD6C File Offset: 0x00028F6C
	private void OnDisable()
	{
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(this.Global_OnPostRender));
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.Global_OnPreCull));
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0002ADB9 File Offset: 0x00028FB9
	public void Global_OnPreCull(Camera hCamera)
	{
		this.m_hCommandBuffer.Clear();
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0002ADC6 File Offset: 0x00028FC6
	public void Global_OnPostRender(Camera hCamera)
	{
		if (this.m_bIsRendering)
		{
			Camera.current.RemoveCommandBuffer(CameraEvent.BeforeForwardAlpha, this.m_hCommandBuffer);
			this.m_hCommandBuffer.Clear();
			this.m_bIsRendering = false;
		}
	}

	// Token: 0x0400078E RID: 1934
	public Material material;

	// Token: 0x0400078F RID: 1935
	private CommandBuffer m_hCommandBuffer;

	// Token: 0x04000790 RID: 1936
	private bool m_bIsRendering;
}
