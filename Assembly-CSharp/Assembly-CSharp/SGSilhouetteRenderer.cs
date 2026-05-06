using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020000A7 RID: 167
public class SGSilhouetteRenderer : MonoBehaviour
{
	// Token: 0x06000777 RID: 1911 RVA: 0x0002E5C4 File Offset: 0x0002C7C4
	private void Awake()
	{
		this.m_hCommandBuffer = new CommandBuffer();
		SkinnedMeshRenderer skinnedMeshRenderer;
		MeshFilter meshFilter;
		if (base.TryGetComponent<SkinnedMeshRenderer>(out skinnedMeshRenderer))
		{
			this.m_hMesh = skinnedMeshRenderer.sharedMesh;
		}
		else if (base.TryGetComponent<MeshFilter>(out meshFilter))
		{
			this.m_hMesh = meshFilter.sharedMesh;
		}
		this.m_hRenderer = base.GetComponent<Renderer>();
		this.m_hDefaultMaterial = this.material;
		if (this.m_hDefaultMaterial == null)
		{
			this.m_hDefaultMaterial = new Material(Shader.Find("SGShaders/SilhouetteRenderer"));
		}
		if (this.m_hMesh != null)
		{
			int i = 0;
			int subMeshCount = this.m_hMesh.subMeshCount;
			while (i < subMeshCount)
			{
				this.m_hCommandBuffer.DrawRenderer(this.m_hRenderer, this.m_hDefaultMaterial, i);
				i++;
			}
		}
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x0002E684 File Offset: 0x0002C884
	public void SetMaterial(Material hMaterial)
	{
		if (hMaterial == null)
		{
			hMaterial = this.m_hDefaultMaterial;
		}
		this.m_hCommandBuffer.Clear();
		if (this.m_hMesh != null)
		{
			int i = 0;
			int subMeshCount = this.m_hMesh.subMeshCount;
			while (i < subMeshCount)
			{
				this.m_hCommandBuffer.DrawRenderer(this.m_hRenderer, hMaterial, i);
				i++;
			}
		}
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x0002E6E6 File Offset: 0x0002C8E6
	private void OnDestroy()
	{
		this.m_hCommandBuffer.Dispose();
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x0002E6F3 File Offset: 0x0002C8F3
	private void OnWillRenderObject()
	{
		Camera.current.AddCommandBuffer(this.m_nCameraEvent, this.m_hCommandBuffer);
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x0002E70B File Offset: 0x0002C90B
	private void OnRenderObject()
	{
		Camera.current.RemoveCommandBuffer(this.m_nCameraEvent, this.m_hCommandBuffer);
	}

	// Token: 0x0400084C RID: 2124
	public Material material;

	// Token: 0x0400084D RID: 2125
	private Material m_hDefaultMaterial;

	// Token: 0x0400084E RID: 2126
	private Renderer m_hRenderer;

	// Token: 0x0400084F RID: 2127
	private Mesh m_hMesh;

	// Token: 0x04000850 RID: 2128
	private CommandBuffer m_hCommandBuffer;

	// Token: 0x04000851 RID: 2129
	private CameraEvent m_nCameraEvent = CameraEvent.AfterForwardAlpha;
}
