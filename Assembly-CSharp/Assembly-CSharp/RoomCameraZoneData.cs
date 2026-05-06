using System;
using UnityEngine;

// Token: 0x02000154 RID: 340
public struct RoomCameraZoneData
{
	// Token: 0x06001067 RID: 4199 RVA: 0x000867A0 File Offset: 0x000849A0
	public bool IsClose(ref RoomCameraZoneData other)
	{
		return Mathf.Abs(this.m_fFOV - other.m_fFOV) <= 0.01f && Mathf.Abs(this.m_fOrthographicSize - other.m_fOrthographicSize) <= 0.01f && (this.m_vPosition - other.m_vPosition).magnitude <= 0.005f && Quaternion.Angle(this.m_qRotation, other.m_qRotation) <= 0.01f;
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x00086820 File Offset: 0x00084A20
	public static void Blend(ref RoomCameraZoneData current, ref RoomCameraZoneData target, bool bLinearBlend, float fLerpAmount)
	{
		fLerpAmount = 1f;
		if (bLinearBlend)
		{
			current.m_vPosition = Vector3.Lerp(current.m_vPosition, target.m_vPosition, fLerpAmount);
		}
		else
		{
			float y = current.m_vPosition.y;
			float y2 = target.m_vPosition.y;
			current.m_vPosition = Vector3.Slerp(current.m_vPosition, target.m_vPosition, fLerpAmount);
			current.m_vPosition.y = Mathf.Lerp(y, y2, fLerpAmount);
		}
		current.m_qRotation = Quaternion.Lerp(current.m_qRotation, target.m_qRotation, fLerpAmount);
		current.m_fFOV = Mathf.Lerp(current.m_fFOV, target.m_fFOV, fLerpAmount);
		current.m_gameViewModifier.LerpTowards(ref target.m_gameViewModifier, fLerpAmount, true);
		current.m_fOrthographicSize = Mathf.Lerp(current.m_fOrthographicSize, target.m_fOrthographicSize, fLerpAmount);
		current.m_bEnableCameraCollider = ((fLerpAmount < 0.5f) ? current.m_bEnableCameraCollider : target.m_bEnableCameraCollider);
		current.m_hRenderSettings = ((fLerpAmount < 0.5f) ? current.m_hRenderSettings : target.m_hRenderSettings);
		if (current.m_nCameraGripMode == target.m_nCameraGripMode)
		{
			current.m_fCameraGripScaling = Mathf.Lerp(current.m_fCameraGripScaling, target.m_fCameraGripScaling, fLerpAmount);
			current.m_fCameraGripTimeScaling = Mathf.Lerp(current.m_fCameraGripTimeScaling, target.m_fCameraGripTimeScaling, fLerpAmount);
		}
		else
		{
			current.m_nCameraGripMode = ((fLerpAmount < 0.5f) ? current.m_nCameraGripMode : target.m_nCameraGripMode);
			current.m_fCameraGripScaling = ((fLerpAmount < 0.5f) ? current.m_fCameraGripScaling : target.m_fCameraGripScaling);
			current.m_fCameraGripTimeScaling = ((fLerpAmount < 0.5f) ? current.m_fCameraGripTimeScaling : target.m_fCameraGripTimeScaling);
		}
		current.m_hShaderParamsOverride = ((fLerpAmount < 0.5f) ? current.m_hShaderParamsOverride : target.m_hShaderParamsOverride);
	}

	// Token: 0x040012F8 RID: 4856
	public Vector3 m_vPosition;

	// Token: 0x040012F9 RID: 4857
	public Quaternion m_qRotation;

	// Token: 0x040012FA RID: 4858
	public CameraGripMode m_nCameraGripMode;

	// Token: 0x040012FB RID: 4859
	public float m_fCameraGripScaling;

	// Token: 0x040012FC RID: 4860
	public float m_fCameraGripTimeScaling;

	// Token: 0x040012FD RID: 4861
	public float m_fFOV;

	// Token: 0x040012FE RID: 4862
	public float m_fOrthographicSize;

	// Token: 0x040012FF RID: 4863
	public bool m_bEnableCameraCollider;

	// Token: 0x04001300 RID: 4864
	public FogSettings m_hRenderSettings;

	// Token: 0x04001301 RID: 4865
	public RoomCameraModifier.GameViewModifiers m_gameViewModifier;

	// Token: 0x04001302 RID: 4866
	public GlobalShaderParams.ShaderParamsOverride m_hShaderParamsOverride;
}
