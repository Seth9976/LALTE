using System;
using UnityEngine;

// Token: 0x0200000A RID: 10
[RequireComponent(typeof(Camera))]
public class ScreenSpaceTextureProjectionLocker : MonoBehaviour
{
	// Token: 0x06000032 RID: 50 RVA: 0x00002F30 File Offset: 0x00001130
	public void SnapProjectionMatrix()
	{
		GlobalShaderParams globalShaderParams;
		if (base.TryGetComponent<GlobalShaderParams>(out globalShaderParams))
		{
			globalShaderParams.ForceRenderFrame();
		}
		this.m_bSnapProjectionMatrix = true;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002F54 File Offset: 0x00001154
	private void OnEnable()
	{
		this.m_bSnapProjectionMatrix = true;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00002F5D File Offset: 0x0000115D
	private void OnDisable()
	{
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00002F60 File Offset: 0x00001160
	private void OnPreRender()
	{
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		bool flag = this.m_hCamera.targetTexture != null;
		Matrix4x4 gpuprojectionMatrix = GL.GetGPUProjectionMatrix(this.m_hCamera.projectionMatrix, flag);
		Matrix4x4 worldToCameraMatrix = this.m_hCamera.worldToCameraMatrix;
		Matrix4x4 matrix4x = gpuprojectionMatrix * worldToCameraMatrix;
		if (this.m_bSnapProjectionMatrix || !base.isActiveAndEnabled)
		{
			this.m_mCachedViewProjection = matrix4x;
			this.m_bSnapProjectionMatrix = false;
		}
		Shader.EnableKeyword("CUSTOM_SCREEN_SPACE_UV_PROJECTION");
		Shader.SetGlobalMatrix("_SGScreenSpaceTextureViewProjectionMatrix", this.m_mCachedViewProjection);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002FF5 File Offset: 0x000011F5
	private void OnPostRender()
	{
		Shader.DisableKeyword("CUSTOM_SCREEN_SPACE_UV_PROJECTION");
	}

	// Token: 0x04000043 RID: 67
	private Matrix4x4 m_mCachedViewProjection;

	// Token: 0x04000044 RID: 68
	private Camera m_hCamera;

	// Token: 0x04000045 RID: 69
	private bool m_bSnapProjectionMatrix = true;
}
