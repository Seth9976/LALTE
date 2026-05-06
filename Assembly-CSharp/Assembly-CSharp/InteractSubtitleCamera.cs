using System;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class InteractSubtitleCamera
{
	// Token: 0x06000006 RID: 6 RVA: 0x0000225B File Offset: 0x0000045B
	public void Clear()
	{
		this.m_hActiveSubtitle = null;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002264 File Offset: 0x00000464
	public void OnActivate(Interact.DIALOGSUBTITLE hSubtitle)
	{
		this.m_hActiveSubtitle = hSubtitle;
		this.m_bActivateThisFrame = true;
		this.m_fTimeSinceActivate = 0f;
		this.m_fIntroCameraGripTimer = 0f;
		this.m_fLookAtCameraGripTimer = 0f;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002298 File Offset: 0x00000498
	public bool GetSnapRelativeValues(out float fSnapPositionOffsetX, out float fSnapPositionOffsetZ, out float fSnapRotationOffset)
	{
		fSnapPositionOffsetX = 0f;
		fSnapPositionOffsetZ = 0f;
		fSnapRotationOffset = 0f;
		if (this.m_hActiveSubtitle != null)
		{
			fSnapPositionOffsetX = this.m_hActiveSubtitle.hLookAtCamera.fSnapPositionOffsetX;
			fSnapPositionOffsetZ = this.m_hActiveSubtitle.hLookAtCamera.fSnapPositionOffsetZ;
			fSnapRotationOffset = this.m_hActiveSubtitle.hLookAtCamera.fSnapRotationOffset;
			return this.m_hActiveSubtitle.hLookAtCamera.bSnapRelativeInteract;
		}
		return false;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0000230C File Offset: 0x0000050C
	private void GetCameraValues(float fDeltaTime, Interact.SUBTITLECAMERA hSubtitleCamera, ref float fGripTimer, Transform hTargetTransform, Vector3 vTargetLookAtPos, out Vector3 vCameraPosition, out Quaternion qCameraRotation)
	{
		vCameraPosition = vTargetLookAtPos;
		vCameraPosition += hTargetTransform.right * hSubtitleCamera.vPositionOffset.x;
		vCameraPosition += hTargetTransform.up * hSubtitleCamera.vPositionOffset.y;
		vCameraPosition += hTargetTransform.forward * (hSubtitleCamera.vPositionOffset.z + Mathf.Epsilon);
		qCameraRotation = Quaternion.LookRotation(vTargetLookAtPos - vCameraPosition, Vector3.up);
		qCameraRotation *= Quaternion.Euler(hSubtitleCamera.vRotationOffset);
		vCameraPosition += hTargetTransform.right * hSubtitleCamera.vRelativeTargetOffset.x;
		vCameraPosition += hTargetTransform.up * hSubtitleCamera.vRelativeTargetOffset.y;
		vCameraPosition += hTargetTransform.forward * hSubtitleCamera.vRelativeTargetOffset.z;
		if (hSubtitleCamera.nGripMode != CameraGripMode.Stable)
		{
			fGripTimer += fDeltaTime * hSubtitleCamera.fGripTimeScaling;
			Vector3 vector;
			Quaternion quaternion;
			FuzzyLogic.GetAdditiveCameraGripModeValues(hSubtitleCamera.nGripMode, fGripTimer, hSubtitleCamera.fGripScaling, qCameraRotation, out vector, out quaternion);
			vCameraPosition += vector;
			qCameraRotation *= quaternion;
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000024BC File Offset: 0x000006BC
	public void ApplyCamera(float fDeltaTime, float fSmoothDeltaTime, SGGameCamera hLevelCamera, Transform hTargetTransform, Vector3 vTargetLookAtPos)
	{
		if (this.m_hActiveSubtitle == null)
		{
			return;
		}
		if (this.m_bActivateThisFrame)
		{
			fDeltaTime = 0f;
			fSmoothDeltaTime = 0f;
			this.m_bActivateThisFrame = false;
		}
		this.m_fTimeSinceActivate += fDeltaTime;
		Vector3 vector;
		Quaternion quaternion;
		this.GetCameraValues(fSmoothDeltaTime, this.m_hActiveSubtitle.hLookAtCamera, ref this.m_fLookAtCameraGripTimer, hTargetTransform, vTargetLookAtPos, out vector, out quaternion);
		if (this.m_hActiveSubtitle.bUseIntroCamera)
		{
			Vector3 vector2;
			Quaternion quaternion2;
			this.GetCameraValues(fSmoothDeltaTime, this.m_hActiveSubtitle.hIntroCamera, ref this.m_fIntroCameraGripTimer, hTargetTransform, vTargetLookAtPos, out vector2, out quaternion2);
			float num = Mathf.Clamp01((this.m_fTimeSinceActivate - this.m_hActiveSubtitle.fIntroCameraDelay) / Mathf.Max(this.m_hActiveSubtitle.fIntroCameraDuration, Mathf.Epsilon));
			float num2 = this.m_hActiveSubtitle.hIntroCameraLerpCurve.Evaluate(num);
			hLevelCamera.SetFOV(Mathf.Lerp(this.m_hActiveSubtitle.hIntroCamera.fFieldOfView, this.m_hActiveSubtitle.hLookAtCamera.fFieldOfView, num2));
			hLevelCamera.SetPosition(Vector3.Lerp(vector2, vector, num2));
			hLevelCamera.SetRotation(Quaternion.Slerp(quaternion2, quaternion, num2));
			hLevelCamera.SetRevolve(Vector3.zero);
		}
		else
		{
			hLevelCamera.SetFOV(this.m_hActiveSubtitle.hLookAtCamera.fFieldOfView);
			hLevelCamera.SetPosition(vector);
			hLevelCamera.SetRotation(quaternion);
			hLevelCamera.SetRevolve(Vector3.zero);
		}
		hLevelCamera.GetCamera().orthographic = false;
	}

	// Token: 0x04000015 RID: 21
	private Interact.DIALOGSUBTITLE m_hActiveSubtitle;

	// Token: 0x04000016 RID: 22
	private bool m_bActivateThisFrame = true;

	// Token: 0x04000017 RID: 23
	private float m_fTimeSinceActivate;

	// Token: 0x04000018 RID: 24
	private float m_fIntroCameraGripTimer;

	// Token: 0x04000019 RID: 25
	private float m_fLookAtCameraGripTimer;
}
