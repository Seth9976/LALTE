using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200000B RID: 11
public class SGGameCamera
{
	// Token: 0x06000038 RID: 56 RVA: 0x00003010 File Offset: 0x00001210
	public Collider GetCollider()
	{
		return this.m_hCollider;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00003018 File Offset: 0x00001218
	public Camera GetCamera()
	{
		return this.m_hCamera;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00003020 File Offset: 0x00001220
	public Transform GetTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00003028 File Offset: 0x00001228
	public AudioListener GetAudioListener()
	{
		return this.m_hAudioListener;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00003030 File Offset: 0x00001230
	public BlurPostEffect GetBlurPostEffect()
	{
		return this.m_hBlurPostEffect;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00003038 File Offset: 0x00001238
	public GlobalShaderParams GetGlobalShaderParams()
	{
		return this.m_hGlobalShaderParams;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00003040 File Offset: 0x00001240
	public UIElementsRenderer GetUIElementsRenderer()
	{
		return this.m_hUIElementsRenderer;
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00003048 File Offset: 0x00001248
	public bool TryGetCurrentRenderSettings(out FogSettings hRenderSettings)
	{
		hRenderSettings = ((this.m_hGlobalShaderParams != null) ? this.m_hGlobalShaderParams.GetCurrentRenderSettings() : null);
		return hRenderSettings != null;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00003070 File Offset: 0x00001270
	public bool TryGetCurrentRenderSettings(out FogSettings hRenderSettings, out GlobalShaderParams.RenderSettingOverride nOverride)
	{
		nOverride = GlobalShaderParams.RenderSettingOverride.Count;
		hRenderSettings = ((this.m_hGlobalShaderParams != null) ? this.m_hGlobalShaderParams.GetCurrentRenderSettings(out nOverride) : null);
		return hRenderSettings != null;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x0000309C File Offset: 0x0000129C
	public void Init(Camera hCamera)
	{
		this.m_hCamera = hCamera;
		this.m_hTransform = this.m_hCamera.transform;
		this.m_hCamera.TryGetComponent<AudioListener>(out this.m_hAudioListener);
		this.m_hCamera.TryGetComponent<BlurPostEffect>(out this.m_hBlurPostEffect);
		this.m_hCamera.TryGetComponent<GlobalShaderParams>(out this.m_hGlobalShaderParams);
		this.m_hUIElementsRenderer = this.m_hCamera.GetOrAddComponent<UIElementsRenderer>();
		this.m_hLight = this.m_hCamera.GetComponentInChildren<Light>();
		this.m_hCollider = this.m_hCamera.GetComponentInChildren<Collider>();
	}

	// Token: 0x06000042 RID: 66 RVA: 0x0000312C File Offset: 0x0000132C
	public void SetGameViewInstance(SGGameView hGameView)
	{
		if (this.m_hGlobalShaderParams != null)
		{
			this.m_hGlobalShaderParams.SetGameViewInstance(hGameView);
		}
		Camera camera;
		Camera camera2;
		hGameView.GetCameras(out camera, out camera2);
		if (this.m_hUIElementsRenderer != null)
		{
			this.m_hUIElementsRenderer.SetCommandBufferQueues(CameraEvent.BeforeImageEffects, CameraEvent.AfterEverything);
			this.m_hUIElementsRenderer.AddOverViewCommandBuffers(camera, camera2);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00003187 File Offset: 0x00001387
	public CameraShakePreset.Collection GetCameraShakes()
	{
		return this.m_hCameraShakes;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00003190 File Offset: 0x00001390
	public void ApplyCameraShake(CameraShakePreset.LayerMask nLayers)
	{
		Quaternion quaternion;
		if (this.m_hCameraShakes.Sample(nLayers, out quaternion))
		{
			this.m_hTransform.localRotation *= quaternion;
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x000031C4 File Offset: 0x000013C4
	public void OnReset()
	{
		this.m_hCameraShakes.Clear();
	}

	// Token: 0x06000046 RID: 70 RVA: 0x000031D1 File Offset: 0x000013D1
	public float GetFOV()
	{
		return this.m_hCamera.fieldOfView;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000031DE File Offset: 0x000013DE
	public void SetFOV(float fFOV)
	{
		this.m_hCamera.fieldOfView = fFOV;
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000031EC File Offset: 0x000013EC
	public float GetOrthoSize()
	{
		return this.m_hCamera.orthographicSize;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x000031F9 File Offset: 0x000013F9
	public void SetOrthoSize(float fOrthoSize)
	{
		this.m_hCamera.orthographicSize = fOrthoSize;
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00003207 File Offset: 0x00001407
	public Vector3 GetRevolve()
	{
		return this.m_vCameraRevolve;
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00003214 File Offset: 0x00001414
	public void SetRevolve(Vector3 vRevolve)
	{
		this.m_vCameraRevolve = vRevolve;
		this.UpdateRotation();
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00003228 File Offset: 0x00001428
	public Vector3 GetPosition()
	{
		return this.m_hTransform.localPosition;
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00003235 File Offset: 0x00001435
	public void SetPosition(Vector3 vPosition)
	{
		this.m_hTransform.localPosition = vPosition;
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00003243 File Offset: 0x00001443
	public void SetRotation(Quaternion qRotation)
	{
		this.m_qRotationNoRevolve = qRotation;
		this.UpdateRotation();
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00003254 File Offset: 0x00001454
	private void UpdateRotation()
	{
		Quaternion quaternion = Quaternion.Euler(-this.m_vCameraRevolve.y, this.m_vCameraRevolve.x, 0f);
		this.m_hTransform.localRotation = Quaternion.LookRotation(this.m_qRotationNoRevolve * quaternion * Vector3.forward, Vector3.up) * Quaternion.Euler(0f, 0f, this.m_qRotationNoRevolve.eulerAngles.z);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000032D2 File Offset: 0x000014D2
	public Quaternion GetRotation()
	{
		return this.m_hTransform.localRotation;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000032DF File Offset: 0x000014DF
	public Quaternion GetRotationNoRevolve()
	{
		return this.m_qRotationNoRevolve;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000032E7 File Offset: 0x000014E7
	public Vector3 GetForwardDirectionXZ()
	{
		return SGHelpers.CameraUtils.GetForwardXZDirection(this.m_hTransform);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000032F4 File Offset: 0x000014F4
	public Quaternion GetForwardRotationXZ()
	{
		return Quaternion.LookRotation(this.GetForwardDirectionXZ(), Vector3.up);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00003306 File Offset: 0x00001506
	public Light GetLight()
	{
		return this.m_hLight;
	}

	// Token: 0x06000055 RID: 85 RVA: 0x0000330E File Offset: 0x0000150E
	public Plane[] GetFrustum()
	{
		GeometryUtility.CalculateFrustumPlanes(this.m_hCamera, this.m_hFrustum);
		return this.m_hFrustum;
	}

	// Token: 0x04000046 RID: 70
	private Camera m_hCamera;

	// Token: 0x04000047 RID: 71
	private Collider m_hCollider;

	// Token: 0x04000048 RID: 72
	private Transform m_hTransform;

	// Token: 0x04000049 RID: 73
	private AudioListener m_hAudioListener;

	// Token: 0x0400004A RID: 74
	private BlurPostEffect m_hBlurPostEffect;

	// Token: 0x0400004B RID: 75
	private GlobalShaderParams m_hGlobalShaderParams;

	// Token: 0x0400004C RID: 76
	private UIElementsRenderer m_hUIElementsRenderer;

	// Token: 0x0400004D RID: 77
	private Plane[] m_hFrustum = new Plane[6];

	// Token: 0x0400004E RID: 78
	private Light m_hLight;

	// Token: 0x0400004F RID: 79
	private CameraShakePreset.Collection m_hCameraShakes = new CameraShakePreset.Collection();

	// Token: 0x04000050 RID: 80
	private Vector2 m_vCameraRevolve = Vector2.zero;

	// Token: 0x04000051 RID: 81
	private Quaternion m_qRotationNoRevolve = Quaternion.identity;
}
