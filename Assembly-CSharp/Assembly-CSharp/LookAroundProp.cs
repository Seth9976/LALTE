using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020000DC RID: 220
public class LookAroundProp : MonoBehaviour
{
	// Token: 0x06000A7E RID: 2686 RVA: 0x00047F0C File Offset: 0x0004610C
	public void Init()
	{
		this.m_hTransform = base.transform;
		this.m_vRailDirection = this.m_hTransform.right;
		this.m_vRailInitialWorldPos = this.m_hTransform.position;
		this.m_qRailInitialWorldRot = this.m_hTransform.rotation;
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		this.m_hRailMoveSound.CopyFrom(loreleiSettings.firstPersonRailMoveSound);
		this.m_hZoomChangeSound.CopyFrom(loreleiSettings.firstPersonLookAroundZoomSound);
		if (this.customUIElements != null)
		{
			FuzzyLogicUI levelUI = SGFW.GameLogic.LevelLogic.GetLevelUI();
			UIElement[] componentsInChildren = this.customUIElements.GetComponentsInChildren<UIElement>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				UIElement uielement = levelUI.FindElementByName(string.Format("{0}_{1}", this.customUIElements.name, componentsInChildren[i].name));
				if (uielement != null)
				{
					this.m_hUIElements.Add(uielement);
				}
			}
		}
		this.OnReset(false);
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x00047FFC File Offset: 0x000461FC
	public void OnReset(bool bLoadState = false)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		if (!bLoadState)
		{
			switch (this.mode)
			{
			case LookAroundProp.Mode.Rotate:
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.autoZoomStartFOV);
				break;
			case LookAroundProp.Mode.RotateAndZoom:
				this.xAxisMinAngle = (this.xAxisMaxAngle = this.xAxisStartOffset);
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.zoomStartFOV);
				break;
			case LookAroundProp.Mode.StrafeAndTurn:
			case LookAroundProp.Mode.TankControl:
				this.xAxis = null;
				this.xAxisMinAngle = (this.xAxisMaxAngle = this.xAxisStartOffset);
				this.yAxis = null;
				this.yAxisStartOffset = 0f;
				this.yAxisMaxAngleSpan = 0f;
				break;
			case LookAroundProp.Mode.RailAndZoom:
				this.xAxis = null;
				this.xAxisMinAngle = (this.xAxisMaxAngle = this.xAxisStartOffset);
				this.yAxis = null;
				this.yAxisStartOffset = 0f;
				this.yAxisMaxAngleSpan = 0f;
				this.m_fTargetRailOffset = 0f;
				this.m_fCurrentRailOffset = 0f;
				this.m_fLoreleiRailOffset = 0f;
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.zoomStartFOV);
				break;
			}
			this.m_vCurrentLookAround.x = this.xAxisStartOffset;
			this.m_vCurrentLookAround.y = this.yAxisStartOffset;
			this.ApplyRotation();
			this.ApplyRailOffset();
		}
		this.m_hRailMoveSound.Stop(true, 0f, true);
		this.m_fRailMoveCurrentSpeed = this.railMoveSpeed;
		this.m_hZoomChangeSound.Stop(true, 0f, true);
		this.m_fZoomChangeCurrentSpeed = this.zoomChangeSpeed;
		this.m_fLookAroundCurrentSpeed = this.GetRotationSpeed();
		this.backgroundLoopSound.Stop(true, 0f, true);
		for (int i = 0; i < this.m_hUIElements.Count; i++)
		{
			this.m_hUIElements[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x000481E4 File Offset: 0x000463E4
	public void LoadState(LookAroundProp.LOOKAROUNDSAVESTATE hLoadData)
	{
		if (hLoadData == null)
		{
			this.m_fCurrentRailOffset = 0f;
			this.m_vCurrentLookAround = Vector2.zero;
			switch (this.mode)
			{
			case LookAroundProp.Mode.Rotate:
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.autoZoomStartFOV);
				break;
			case LookAroundProp.Mode.RotateAndZoom:
			case LookAroundProp.Mode.RailAndZoom:
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.zoomStartFOV);
				break;
			}
		}
		else
		{
			this.m_fCurrentFOV = (this.m_fTargetFOV = hLoadData.fCurrentFOV);
			this.m_fCurrentRailOffset = (this.m_fTargetRailOffset = hLoadData.fRailOffset);
			this.m_vCurrentLookAround.x = hLoadData.fRotationOffsetX;
			this.m_vCurrentLookAround.y = hLoadData.fRotationOffsetY;
		}
		this.ApplyRotation();
		this.ApplyRailOffset();
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x000482AF File Offset: 0x000464AF
	public void SaveState(LookAroundProp.LOOKAROUNDSAVESTATE hSaveData)
	{
		hSaveData.fCurrentFOV = this.m_fCurrentFOV;
		hSaveData.fRailOffset = this.m_fCurrentRailOffset;
		hSaveData.fRotationOffsetX = this.m_vCurrentLookAround.x;
		hSaveData.fRotationOffsetY = this.m_vCurrentLookAround.y;
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x000482EC File Offset: 0x000464EC
	public float GetCurrentFOV()
	{
		if (this.mode == LookAroundProp.Mode.RotateAndZoom || this.mode == LookAroundProp.Mode.RailAndZoom || (this.mode == LookAroundProp.Mode.Rotate && this.autoZoomEnabled))
		{
			return this.m_fCurrentFOV;
		}
		if (this.overrideFOV > 0f)
		{
			return this.overrideFOV;
		}
		return LevelConfig.Active.loreleiSettings.firstPersonFOV;
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x00048340 File Offset: 0x00046540
	public float GetMusicVolume()
	{
		return this.musicVolume;
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x00048348 File Offset: 0x00046548
	public float GetSubTrackVolume()
	{
		return this.subTrackVolume;
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x00048350 File Offset: 0x00046550
	public float GetSoundEffectVolume()
	{
		return this.soundEffectVolume;
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x00048358 File Offset: 0x00046558
	public void OnLookAroundActivate(Vector3 vLoreleiLookFromPos, out Vector2 vCurrentLookAround)
	{
		vCurrentLookAround = this.m_vCurrentLookAround;
		this.m_fLoreleiRailOffset = 0f;
		if (this.mode == LookAroundProp.Mode.RailAndZoom)
		{
			this.m_fLoreleiRailOffset = new Plane(this.m_vRailDirection, this.m_vRailInitialWorldPos).GetDistanceToPoint(vLoreleiLookFromPos);
		}
		this.m_fRailMoveVolume = 0f;
		if (this.m_hRailMoveSound.CanPlay())
		{
			this.m_hRailMoveSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hRailMoveSound.PlayDedicated(0f, 0f);
			this.m_hRailMoveSound.SetVolume(0f);
		}
		this.m_fZoomChangeVolume = 0f;
		if (this.activateResetsZoomStartFOV)
		{
			switch (this.mode)
			{
			case LookAroundProp.Mode.Rotate:
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.autoZoomStartFOV);
				break;
			case LookAroundProp.Mode.RotateAndZoom:
			case LookAroundProp.Mode.RailAndZoom:
				this.m_fCurrentFOV = (this.m_fTargetFOV = this.zoomStartFOV);
				break;
			}
		}
		if (this.m_hZoomChangeSound.CanPlay())
		{
			this.m_hZoomChangeSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hZoomChangeSound.PlayDedicated(0f, 0f);
			this.m_hZoomChangeSound.SetVolume(0f);
		}
		if (this.backgroundLoopSound.CanPlay())
		{
			this.backgroundLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.backgroundLoopSound.PlayDedicated(0f, 0f);
		}
		for (int i = 0; i < this.m_hUIElements.Count; i++)
		{
			this.m_hUIElements[i].gameObject.SetActive(true);
		}
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x000484EC File Offset: 0x000466EC
	public void OnLookAroundDeactivate(Vector2 vCurrentLookAround)
	{
		this.m_vCurrentLookAround = vCurrentLookAround;
		this.m_fTargetRailOffset = this.m_fCurrentRailOffset;
		this.ApplyRotation();
		this.ApplyRailOffset();
		this.m_hRailMoveSound.Stop(true, 0f, false);
		this.m_hZoomChangeSound.Stop(true, 0f, false);
		this.backgroundLoopSound.Stop(true, this.backgroundLoopSound.IsSimpleClip() ? 0.1f : 0f, false);
		for (int i = 0; i < this.m_hUIElements.Count; i++)
		{
			this.m_hUIElements[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x00048590 File Offset: 0x00046790
	private void ApplyRotation()
	{
		if (this.xAxis == this.yAxis)
		{
			if (this.xAxis != null)
			{
				this.xAxis.localRotation = Quaternion.Euler(-this.m_vCurrentLookAround.x, this.m_vCurrentLookAround.y, 0f);
				return;
			}
		}
		else
		{
			if (this.xAxis != null)
			{
				this.xAxis.localRotation = Quaternion.Euler(-this.m_vCurrentLookAround.x, 0f, 0f);
			}
			if (this.yAxis != null)
			{
				this.yAxis.localRotation = Quaternion.Euler(0f, this.m_vCurrentLookAround.y, 0f);
			}
		}
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x00048655 File Offset: 0x00046855
	private void ApplyRailOffset()
	{
		if (this.mode == LookAroundProp.Mode.RailAndZoom)
		{
			this.m_hTransform.SetPositionAndRotation(this.m_vRailInitialWorldPos + this.m_vRailDirection * this.m_fCurrentRailOffset, this.m_qRailInitialWorldRot);
		}
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x00048690 File Offset: 0x00046890
	private float GetRotationSpeed()
	{
		float firstPersonLookAroundRotationSpeed = LevelConfig.Active.loreleiSettings.firstPersonLookAroundRotationSpeed;
		if (this.overrideRotationSpeed > 0f)
		{
			firstPersonLookAroundRotationSpeed = this.overrideRotationSpeed;
		}
		return firstPersonLookAroundRotationSpeed;
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x000486BD File Offset: 0x000468BD
	public Vector3 GetRailOffset()
	{
		if (this.mode == LookAroundProp.Mode.RailAndZoom)
		{
			return this.m_vRailDirection * (this.m_fCurrentRailOffset - this.m_fLoreleiRailOffset);
		}
		return Vector3.zero;
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x000486E8 File Offset: 0x000468E8
	public void OnPassiveBlockBegin()
	{
		this.m_hRailMoveSound.Stop(true, 0f, false);
		this.m_hZoomChangeSound.Stop(true, 0f, false);
		this.backgroundLoopSound.Stop(true, this.backgroundLoopSound.IsSimpleClip() ? 0.1f : 0f, false);
		for (int i = 0; i < this.m_hUIElements.Count; i++)
		{
			this.m_hUIElements[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x0004876C File Offset: 0x0004696C
	public void OnPassiveBlockEnd()
	{
		this.m_fRailMoveVolume = 0f;
		if (this.m_hRailMoveSound.CanPlay())
		{
			this.m_hRailMoveSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hRailMoveSound.PlayDedicated(0f, 0f);
			this.m_hRailMoveSound.SetVolume(0f);
		}
		this.m_fZoomChangeVolume = 0f;
		if (this.m_hZoomChangeSound.CanPlay())
		{
			this.m_hZoomChangeSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hZoomChangeSound.PlayDedicated(0f, 0f);
			this.m_hZoomChangeSound.SetVolume(0f);
		}
		if (this.backgroundLoopSound.CanPlay())
		{
			this.backgroundLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.backgroundLoopSound.PlayDedicated(0f, 0f);
		}
		for (int i = 0; i < this.m_hUIElements.Count; i++)
		{
			this.m_hUIElements[i].gameObject.SetActive(true);
		}
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x0004886C File Offset: 0x00046A6C
	public void OnUpdate(float fDeltaTime, Vector2 vInput, ref Vector2 vTargetLookAround, ref float fRotationSpeed)
	{
		switch (this.mode)
		{
		case LookAroundProp.Mode.Rotate:
			this.m_fLookAroundCurrentSpeed = this.GetRotationSpeed();
			vTargetLookAround.x += vInput.y * fDeltaTime * this.m_fLookAroundCurrentSpeed;
			vTargetLookAround.y += vInput.x * fDeltaTime * this.m_fLookAroundCurrentSpeed;
			if (this.autoZoomEnabled && this.autoZoomObject.Count > 0)
			{
				SGGameCamera levelCameraInst = SGFW.GameLogic.LevelLogic.GetLevelCameraInst();
				this.m_fTargetFOV = this.autoZoomStartFOV;
				int num = -1;
				float num2 = float.MaxValue;
				Vector3 position = levelCameraInst.GetPosition();
				Vector3 vector = levelCameraInst.GetRotation() * Vector3.forward;
				for (int i = 0; i < this.autoZoomObject.Count; i++)
				{
					LookAroundProp.AutoZoomObject autoZoomObject = this.autoZoomObject[i];
					if (!(autoZoomObject.target == null))
					{
						float num3 = Mathf.Abs(Vector3.SignedAngle(vector, autoZoomObject.target.position - position, Vector3.up));
						if (num3 < this.autoZoomOuterAngle && num3 < num2)
						{
							num = i;
							num2 = num3;
						}
					}
				}
				if (num != -1)
				{
					float num4 = 1f - Mathf.Clamp01((num2 - this.autoZoomInnerAngle) / Mathf.Max(Mathf.Epsilon, this.autoZoomOuterAngle - this.autoZoomInnerAngle));
					this.m_fTargetFOV += this.autoZoomObject[num].additiveFOV * num4;
				}
				float fCurrentFOV = this.m_fCurrentFOV;
				this.m_fCurrentFOV = Mathf.Lerp(this.m_fCurrentFOV, this.m_fTargetFOV, fDeltaTime * this.autoZoomFOVLerp);
				float num5 = Mathf.Abs(this.m_fCurrentFOV - fCurrentFOV) / Mathf.Max(fDeltaTime, Mathf.Epsilon);
				float num6 = ((num5 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num5 / 20f, 1f)) : 0f);
				this.m_fZoomChangeVolume = Mathf.Lerp(this.m_fZoomChangeVolume, num6, fDeltaTime * 12f);
				this.m_hZoomChangeSound.SetVolume(this.m_fZoomChangeVolume);
			}
			break;
		case LookAroundProp.Mode.RotateAndZoom:
		{
			float fTargetFOV = this.m_fTargetFOV;
			if (Mathf.Abs(vInput.y) > Mathf.Abs(vInput.x))
			{
				this.m_fZoomChangeCurrentSpeed = this.zoomChangeSpeed;
				this.m_fZoomChangeCurrentSpeed *= Mathf.Lerp(this.zoomInChangeMultiplier, this.zoomOutChangeMultiplier, Mathf.Clamp01((this.m_fTargetFOV - this.zoomInFOV) / (this.zoomOutFOV - this.zoomInFOV)));
				this.m_fTargetFOV -= vInput.y * fDeltaTime * this.m_fZoomChangeCurrentSpeed;
				this.m_fTargetFOV = Mathf.Clamp(this.m_fTargetFOV, this.zoomInFOV, this.zoomOutFOV);
				this.m_fCurrentFOV = Mathf.Lerp(this.m_fCurrentFOV, this.m_fTargetFOV, fDeltaTime * this.zoomChangeLerp);
			}
			else
			{
				this.m_fCurrentFOV = Mathf.Lerp(this.m_fCurrentFOV, this.m_fTargetFOV, fDeltaTime * this.zoomChangeLerp);
				this.m_fLookAroundCurrentSpeed = this.GetRotationSpeed();
				this.m_fLookAroundCurrentSpeed *= Mathf.Lerp(this.zoomInMoveMultiplier, this.zoomOutMoveMultiplier, Mathf.Clamp01((this.m_fTargetFOV - this.zoomInFOV) / (this.zoomOutFOV - this.zoomInFOV)));
				vTargetLookAround.y += vInput.x * fDeltaTime * this.m_fLookAroundCurrentSpeed;
			}
			float num7 = Mathf.Abs(this.m_fTargetFOV - fTargetFOV) / Mathf.Max(fDeltaTime, Mathf.Epsilon);
			float num8 = ((num7 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num7 / this.m_fZoomChangeCurrentSpeed, 1f)) : 0f);
			this.m_fZoomChangeVolume = Mathf.Lerp(this.m_fZoomChangeVolume, num8, fDeltaTime * 12f);
			this.m_hZoomChangeSound.SetVolume(this.m_fZoomChangeVolume);
			break;
		}
		case LookAroundProp.Mode.RailAndZoom:
		{
			float fTargetFOV2 = this.m_fTargetFOV;
			float fTargetRailOffset = this.m_fTargetRailOffset;
			if (Mathf.Abs(vInput.y) > Mathf.Abs(vInput.x))
			{
				this.m_fZoomChangeCurrentSpeed = this.zoomChangeSpeed;
				this.m_fZoomChangeCurrentSpeed *= Mathf.Lerp(this.zoomInChangeMultiplier, this.zoomOutChangeMultiplier, Mathf.Clamp01((this.m_fTargetFOV - this.zoomInFOV) / (this.zoomOutFOV - this.zoomInFOV)));
				this.m_fTargetFOV -= vInput.y * fDeltaTime * this.m_fZoomChangeCurrentSpeed;
				this.m_fTargetFOV = Mathf.Clamp(this.m_fTargetFOV, this.zoomInFOV, this.zoomOutFOV);
				this.m_fCurrentFOV = Mathf.Lerp(this.m_fCurrentFOV, this.m_fTargetFOV, fDeltaTime * this.zoomChangeLerp);
			}
			else
			{
				this.m_fCurrentFOV = Mathf.Lerp(this.m_fCurrentFOV, this.m_fTargetFOV, fDeltaTime * this.zoomChangeLerp);
				this.m_fRailMoveCurrentSpeed = this.railMoveSpeed;
				this.m_fRailMoveCurrentSpeed *= Mathf.Lerp(this.zoomInMoveMultiplier, this.zoomOutMoveMultiplier, Mathf.Clamp01((this.m_fTargetFOV - this.zoomInFOV) / (this.zoomOutFOV - this.zoomInFOV)));
				this.m_fTargetRailOffset += vInput.x * fDeltaTime * this.m_fRailMoveCurrentSpeed;
				this.m_fTargetRailOffset = Mathf.Clamp(this.m_fTargetRailOffset, this.railMinOffset, this.railMaxOffset);
			}
			float num9 = Mathf.Abs(this.m_fTargetFOV - fTargetFOV2) / Mathf.Max(fDeltaTime, Mathf.Epsilon);
			float num10 = ((num9 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num9 / this.m_fZoomChangeCurrentSpeed, 1f)) : 0f);
			this.m_fZoomChangeVolume = Mathf.Lerp(this.m_fZoomChangeVolume, num10, fDeltaTime * 12f);
			this.m_hZoomChangeSound.SetVolume(this.m_fZoomChangeVolume);
			this.m_fCurrentRailOffset = Mathf.Lerp(this.m_fCurrentRailOffset, this.m_fTargetRailOffset, fDeltaTime * this.railMoveLerp);
			float num11 = Mathf.Abs(this.m_fTargetRailOffset - fTargetRailOffset) / Mathf.Max(fDeltaTime, Mathf.Epsilon);
			float num12 = ((num11 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num11 / this.m_fRailMoveCurrentSpeed, 1f)) : 0f);
			this.m_fRailMoveVolume = Mathf.Lerp(this.m_fRailMoveVolume, num12, fDeltaTime * 12f);
			this.m_hRailMoveSound.SetVolume(this.m_fRailMoveVolume);
			break;
		}
		}
		vTargetLookAround.x = Mathf.Clamp(vTargetLookAround.x, this.xAxisMinAngle, this.xAxisMaxAngle);
		if (this.yAxisMaxAngleSpan > 0f && this.yAxisMaxAngleSpan < 180f)
		{
			vTargetLookAround.y = Mathf.Clamp(vTargetLookAround.y, -this.yAxisMaxAngleSpan, this.yAxisMaxAngleSpan);
		}
		fRotationSpeed = this.m_fLookAroundCurrentSpeed;
	}

	// Token: 0x04000B1F RID: 2847
	public LookAroundProp.Mode mode;

	// Token: 0x04000B20 RID: 2848
	public bool interactionEnabled;

	// Token: 0x04000B21 RID: 2849
	[Space(10f)]
	public Transform xAxis;

	// Token: 0x04000B22 RID: 2850
	public float xAxisStartOffset;

	// Token: 0x04000B23 RID: 2851
	public float xAxisMinAngle = -35f;

	// Token: 0x04000B24 RID: 2852
	public float xAxisMaxAngle = 30f;

	// Token: 0x04000B25 RID: 2853
	[Space(10f)]
	public Transform yAxis;

	// Token: 0x04000B26 RID: 2854
	public float yAxisStartOffset;

	// Token: 0x04000B27 RID: 2855
	public float yAxisMaxAngleSpan = 90f;

	// Token: 0x04000B28 RID: 2856
	[Space(10f)]
	public float yOffset;

	// Token: 0x04000B29 RID: 2857
	public float zOffset;

	// Token: 0x04000B2A RID: 2858
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float railMoveLerp = 12f;

	// Token: 0x04000B2B RID: 2859
	public float railMoveSpeed = 1f;

	// Token: 0x04000B2C RID: 2860
	public float railMinOffset;

	// Token: 0x04000B2D RID: 2861
	public float railMaxOffset;

	// Token: 0x04000B2E RID: 2862
	[Space(10f)]
	[SGClampFloat(1f, 60f)]
	public float zoomChangeLerp = 12f;

	// Token: 0x04000B2F RID: 2863
	public float zoomChangeSpeed = 20f;

	// Token: 0x04000B30 RID: 2864
	public float zoomStartFOV = 60f;

	// Token: 0x04000B31 RID: 2865
	public bool activateResetsZoomStartFOV;

	// Token: 0x04000B32 RID: 2866
	[Space(10f)]
	public float zoomInFOV = 30f;

	// Token: 0x04000B33 RID: 2867
	public float zoomInChangeMultiplier = 1f;

	// Token: 0x04000B34 RID: 2868
	[FormerlySerializedAs("zoomInRotateMultiplier")]
	public float zoomInMoveMultiplier = 1f;

	// Token: 0x04000B35 RID: 2869
	[Space(10f)]
	public float zoomOutFOV = 100f;

	// Token: 0x04000B36 RID: 2870
	public float zoomOutChangeMultiplier = 1f;

	// Token: 0x04000B37 RID: 2871
	[FormerlySerializedAs("zoomOutRotateMultiplier")]
	public float zoomOutMoveMultiplier = 1f;

	// Token: 0x04000B38 RID: 2872
	[Space(10f)]
	public bool autoZoomEnabled;

	// Token: 0x04000B39 RID: 2873
	public float autoZoomInnerAngle = 4f;

	// Token: 0x04000B3A RID: 2874
	public float autoZoomOuterAngle = 20f;

	// Token: 0x04000B3B RID: 2875
	[SGClampFloat(1f, 60f)]
	public float autoZoomFOVLerp = 6f;

	// Token: 0x04000B3C RID: 2876
	public float autoZoomStartFOV = 60f;

	// Token: 0x04000B3D RID: 2877
	public List<LookAroundProp.AutoZoomObject> autoZoomObject = new List<LookAroundProp.AutoZoomObject>();

	// Token: 0x04000B3E RID: 2878
	[Space(10f)]
	public float overrideFOV;

	// Token: 0x04000B3F RID: 2879
	public float overrideRotationSpeed;

	// Token: 0x04000B40 RID: 2880
	public FogSettings overrideFog;

	// Token: 0x04000B41 RID: 2881
	public TransitionSettings overrideBeginTransition;

	// Token: 0x04000B42 RID: 2882
	public TransitionSettings overrideEndTransition;

	// Token: 0x04000B43 RID: 2883
	[Space(10f)]
	public bool exitButton = true;

	// Token: 0x04000B44 RID: 2884
	public Interact exitInteract;

	// Token: 0x04000B45 RID: 2885
	[Space(10f)]
	[SGClampFloat(0f, 1f)]
	public float musicVolume = 1f;

	// Token: 0x04000B46 RID: 2886
	[SGClampFloat(0f, 1f)]
	public float subTrackVolume;

	// Token: 0x04000B47 RID: 2887
	[SGClampFloat(0f, 1f)]
	public float soundEffectVolume = 1f;

	// Token: 0x04000B48 RID: 2888
	public SGScriptAudio backgroundLoopSound = new SGScriptAudio();

	// Token: 0x04000B49 RID: 2889
	[Space(10f)]
	public GameObject customUIElements;

	// Token: 0x04000B4A RID: 2890
	private Transform m_hTransform;

	// Token: 0x04000B4B RID: 2891
	private float m_fTargetFOV;

	// Token: 0x04000B4C RID: 2892
	private float m_fCurrentFOV;

	// Token: 0x04000B4D RID: 2893
	private float m_fZoomChangeVolume;

	// Token: 0x04000B4E RID: 2894
	private float m_fZoomChangeCurrentSpeed;

	// Token: 0x04000B4F RID: 2895
	private SGScriptAudio m_hZoomChangeSound = new SGScriptAudio();

	// Token: 0x04000B50 RID: 2896
	private float m_fLookAroundCurrentSpeed;

	// Token: 0x04000B51 RID: 2897
	private Vector2 m_vCurrentLookAround = Vector2.zero;

	// Token: 0x04000B52 RID: 2898
	private float m_fTargetRailOffset;

	// Token: 0x04000B53 RID: 2899
	private float m_fCurrentRailOffset;

	// Token: 0x04000B54 RID: 2900
	private float m_fLoreleiRailOffset;

	// Token: 0x04000B55 RID: 2901
	private Vector3 m_vRailDirection = Vector3.right;

	// Token: 0x04000B56 RID: 2902
	private Vector3 m_vRailInitialWorldPos = Vector3.zero;

	// Token: 0x04000B57 RID: 2903
	private Quaternion m_qRailInitialWorldRot = Quaternion.identity;

	// Token: 0x04000B58 RID: 2904
	private float m_fRailMoveVolume;

	// Token: 0x04000B59 RID: 2905
	private float m_fRailMoveCurrentSpeed;

	// Token: 0x04000B5A RID: 2906
	private SGScriptAudio m_hRailMoveSound = new SGScriptAudio();

	// Token: 0x04000B5B RID: 2907
	private List<UIElement> m_hUIElements = new List<UIElement>();

	// Token: 0x020002E4 RID: 740
	public enum Mode
	{
		// Token: 0x04002470 RID: 9328
		Rotate,
		// Token: 0x04002471 RID: 9329
		RotateAndZoom,
		// Token: 0x04002472 RID: 9330
		StrafeAndTurn,
		// Token: 0x04002473 RID: 9331
		RailAndZoom,
		// Token: 0x04002474 RID: 9332
		TankControl
	}

	// Token: 0x020002E5 RID: 741
	[Serializable]
	public class AutoZoomObject
	{
		// Token: 0x04002475 RID: 9333
		public Transform target;

		// Token: 0x04002476 RID: 9334
		public float additiveFOV;
	}

	// Token: 0x020002E6 RID: 742
	public class LOOKAROUNDSAVESTATE
	{
		// Token: 0x06001D01 RID: 7425 RVA: 0x000E9735 File Offset: 0x000E7935
		public void Serialize(BinaryWriter hBinaryWriter)
		{
			hBinaryWriter.Write(this.fCurrentFOV);
			hBinaryWriter.Write(this.fRailOffset);
			hBinaryWriter.Write(this.fRotationOffsetX);
			hBinaryWriter.Write(this.fRotationOffsetY);
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x000E9767 File Offset: 0x000E7967
		public void Serialize(BinaryReader hBinaryReader)
		{
			this.fCurrentFOV = hBinaryReader.ReadSingle();
			this.fRailOffset = hBinaryReader.ReadSingle();
			this.fRotationOffsetX = hBinaryReader.ReadSingle();
			this.fRotationOffsetY = hBinaryReader.ReadSingle();
		}

		// Token: 0x04002477 RID: 9335
		public float fCurrentFOV;

		// Token: 0x04002478 RID: 9336
		public float fRailOffset;

		// Token: 0x04002479 RID: 9337
		public float fRotationOffsetX;

		// Token: 0x0400247A RID: 9338
		public float fRotationOffsetY;
	}
}
