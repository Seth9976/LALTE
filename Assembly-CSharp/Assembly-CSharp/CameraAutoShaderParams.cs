using System;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class CameraAutoShaderParams
{
	// Token: 0x060005FD RID: 1533 RVA: 0x00027E1C File Offset: 0x0002601C
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterCameraCallbacks()
	{
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(CameraAutoShaderParams.OnPreRender));
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(CameraAutoShaderParams.OnPreRender));
		Shader.SetGlobalTexture("_EnemyDistortionCurve", Texture2D.blackTexture);
		Shader.SetGlobalTexture("_EnemyDistortionColorCurve", Texture2D.blackTexture);
		Shader.SetGlobalTexture("_EnemyDistortionTextureCurve", Texture2D.blackTexture);
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00027E96 File Offset: 0x00026096
	public static void RequestResetShaderTime()
	{
		CameraAutoShaderParams.l_bResetTime = true;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00027E9E File Offset: 0x0002609E
	public static bool HasRequestedResetShaderTime()
	{
		return CameraAutoShaderParams.l_bResetTime;
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x00027EA8 File Offset: 0x000260A8
	private static void UpdatePerGameFrameData()
	{
		if (CameraAutoShaderParams.l_bResetTime)
		{
			CameraAutoShaderParams.l_bResetTime = false;
			CameraAutoShaderParams.l_shaderTime.Reset();
			CameraAutoShaderParams.l_shaderTimeMenu.Reset();
		}
		if (CameraAutoShaderParams.l_nFrameCount == Time.frameCount)
		{
			return;
		}
		CameraAutoShaderParams.l_nFrameCount = Time.frameCount;
		if (UIElement_MenuSystem.IsMenuSystemActive())
		{
			if (!UIElement_MenuSystem.IsMenuSystemShowingOutOfFocusPage())
			{
				CameraAutoShaderParams.l_shaderTimeMenu.m_fTime = CameraAutoShaderParams.l_shaderTimeMenu.m_fTime + Time.deltaTime;
				CameraAutoShaderParams.l_shaderTimeMenu.m_fUnscaledTime = CameraAutoShaderParams.l_shaderTimeMenu.m_fUnscaledTime + Time.unscaledDeltaTime;
			}
		}
		else
		{
			CameraAutoShaderParams.l_shaderTime.m_fTime = CameraAutoShaderParams.l_shaderTime.m_fTime + Time.deltaTime;
			CameraAutoShaderParams.l_shaderTime.m_fUnscaledTime = CameraAutoShaderParams.l_shaderTime.m_fUnscaledTime + Time.unscaledDeltaTime;
		}
		CameraAutoShaderParams.SGTimeHolder sgtimeHolder = CameraAutoShaderParams.l_shaderTime;
		if (UIElement_MenuSystem.IsMenuSystemActive() && !UIElement_MenuSystem.IsMenuSystemShowingOutOfFocusPage())
		{
			sgtimeHolder = CameraAutoShaderParams.l_shaderTimeMenu;
		}
		float fTime = sgtimeHolder.m_fTime;
		float fUnscaledTime = sgtimeHolder.m_fUnscaledTime;
		Vector4 vector = new Vector4(fTime, fUnscaledTime, Mathf.Repeat(fTime, 600f), Mathf.Repeat(fUnscaledTime, 600f));
		Shader.SetGlobalVector("_SGTime", vector);
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x00027F9C File Offset: 0x0002619C
	private static void OnPreRender(Camera hCamera)
	{
		CameraAutoShaderParams.UpdatePerGameFrameData();
		Transform transform = hCamera.transform;
		Shader.SetGlobalVector("_SGCameraDirectionUp", transform.up);
		Shader.SetGlobalVector("_SGCameraDirectionRight", transform.right);
		Shader.SetGlobalFloat("_SGCameraAspectRatio", hCamera.aspect);
		Shader.SetGlobalFloat("_SGCamera16x9AspectRatioAdjustment", 1.7777778f / hCamera.aspect);
		Shader.SetGlobalFloat("_SGInvRescaling1080", 1f / ((float)hCamera.pixelHeight / 1080f));
		Shader.SetGlobalColor("_SGMultiplyColor", Color.white);
		Vector2 vector = new Vector2(1f / (float)hCamera.pixelWidth, 1f / (float)hCamera.pixelHeight);
		Shader.SetGlobalVector("_SGInvScreenSize", vector);
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		if (instance != null)
		{
			instance.ApplyGlobalRenderSettingsParams(hCamera);
		}
	}

	// Token: 0x04000738 RID: 1848
	private static bool l_bResetTime = true;

	// Token: 0x04000739 RID: 1849
	private static int l_nFrameCount = -1;

	// Token: 0x0400073A RID: 1850
	private static CameraAutoShaderParams.SGTimeHolder l_shaderTime = default(CameraAutoShaderParams.SGTimeHolder);

	// Token: 0x0400073B RID: 1851
	private static CameraAutoShaderParams.SGTimeHolder l_shaderTimeMenu = default(CameraAutoShaderParams.SGTimeHolder);

	// Token: 0x0200027B RID: 635
	private struct SGTimeHolder
	{
		// Token: 0x06001C13 RID: 7187 RVA: 0x000E52CC File Offset: 0x000E34CC
		public void Reset()
		{
			this.m_fTime = 0f;
			this.m_fUnscaledTime = 0f;
		}

		// Token: 0x04002253 RID: 8787
		public float m_fTime;

		// Token: 0x04002254 RID: 8788
		public float m_fUnscaledTime;
	}
}
