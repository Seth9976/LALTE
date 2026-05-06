using System;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class RoomCameraModifier : RoomModifiersBase
{
	// Token: 0x06001056 RID: 4182 RVA: 0x00085FA2 File Offset: 0x000841A2
	public bool IsZoneEntered()
	{
		return (this.m_nState & RoomCameraModifier.StateFlags.InZone) > RoomCameraModifier.StateFlags.None;
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00085FAF File Offset: 0x000841AF
	public void OnParentZoneEnter()
	{
		if (base.isActiveAndEnabled)
		{
			this.m_nState |= RoomCameraModifier.StateFlags.InZone;
			this.m_fTimeInZone = 0f;
			return;
		}
		this.m_nState |= RoomCameraModifier.StateFlags.InZone_Disabled;
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x00085FE4 File Offset: 0x000841E4
	public void OnParentZoneLeave()
	{
		if ((this.m_nState & RoomCameraModifier.StateFlags.InZone) != RoomCameraModifier.StateFlags.None)
		{
			this.m_nState &= (RoomCameraModifier.StateFlags)(-2);
			if (this.volumeType == RoomModifiersBase.VolumeType.TimeInZone && this.timeInZoneOnce)
			{
				this.m_nState |= RoomCameraModifier.StateFlags.Consumed;
			}
		}
		if ((this.m_nState & RoomCameraModifier.StateFlags.InZone_Disabled) != RoomCameraModifier.StateFlags.None)
		{
			this.m_nState &= (RoomCameraModifier.StateFlags)(-5);
		}
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00086042 File Offset: 0x00084242
	public void OnReset()
	{
		this.m_nState = RoomCameraModifier.StateFlags.None;
		this.m_fTimeInZone = 0f;
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x00086056 File Offset: 0x00084256
	public bool IsBlend()
	{
		return this.redBlend != null && this.blueBlend != null;
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x00086074 File Offset: 0x00084274
	public bool GetConsumedForSave()
	{
		bool flag = (this.m_nState & RoomCameraModifier.StateFlags.Consumed) > RoomCameraModifier.StateFlags.None;
		if (this.volumeType == RoomModifiersBase.VolumeType.TimeInZone && this.timeInZoneOnce && (this.m_nState & RoomCameraModifier.StateFlags.InZone) != RoomCameraModifier.StateFlags.None)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x000860AB File Offset: 0x000842AB
	private void OnDisable()
	{
		this.m_fTimeInZone = 0f;
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x000860B8 File Offset: 0x000842B8
	public bool IsConsumed()
	{
		return (this.m_nState & RoomCameraModifier.StateFlags.Consumed) > RoomCameraModifier.StateFlags.None;
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x000860C5 File Offset: 0x000842C5
	public void SetConsumed(bool bConsumed)
	{
		if (bConsumed)
		{
			this.m_nState |= RoomCameraModifier.StateFlags.Consumed;
			return;
		}
		this.m_nState &= (RoomCameraModifier.StateFlags)(-3);
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x000860E8 File Offset: 0x000842E8
	public void OnObserverUpdate(float fDeltaTime, bool bIsSnapping)
	{
		if ((this.m_nState & RoomCameraModifier.StateFlags.InZone_Disabled) != RoomCameraModifier.StateFlags.None && base.isActiveAndEnabled)
		{
			this.m_nState &= (RoomCameraModifier.StateFlags)(-5);
			this.m_nState |= RoomCameraModifier.StateFlags.InZone;
			this.m_fTimeInZone = 0f;
		}
		if (this.volumeType == RoomModifiersBase.VolumeType.TimeInZone && (this.m_nState & RoomCameraModifier.StateFlags.InZone) != RoomCameraModifier.StateFlags.None && base.isActiveAndEnabled)
		{
			this.m_fTimeInZone += fDeltaTime;
			if (bIsSnapping && this.snapBehavior == RoomModifiersBase.SnapBehavior.SkipToEndTime)
			{
				this.m_fTimeInZone = this.timeInZoneDuration;
			}
		}
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x0008616F File Offset: 0x0008436F
	public void SetPuzzleViewAmount(float fValue)
	{
		this.m_fPuzzleViewAmount = Mathf.Clamp01(fValue);
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x00086180 File Offset: 0x00084380
	public bool AddParams(Vector3 vWorldPos, ref RoomCameraModifierData roomCameraData)
	{
		if (this.volumeType == RoomModifiersBase.VolumeType.TimeInZone || this.IsConsumed() || !base.isActiveAndEnabled)
		{
			return false;
		}
		float num = ((this.volumeType != RoomModifiersBase.VolumeType.PuzzleView) ? base.GetBlendAmount(vWorldPos) : this.m_fPuzzleViewAmount);
		if (num > 0f)
		{
			this.AppendParams(num, ref roomCameraData);
			return true;
		}
		return false;
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x000861D4 File Offset: 0x000843D4
	public bool AddTimedParams(ref RoomCameraModifierData roomCameraData)
	{
		if (this.volumeType != RoomModifiersBase.VolumeType.TimeInZone || this.IsConsumed() || this.timeInZoneDuration <= 0f || !base.isActiveAndEnabled)
		{
			return false;
		}
		float num = this.timeInZoneBlendCurve.Evaluate(Mathf.Clamp01(this.m_fTimeInZone / this.timeInZoneDuration));
		if (num > 0f)
		{
			this.AppendParams(num, ref roomCameraData);
			return true;
		}
		return false;
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x0008623C File Offset: 0x0008443C
	public void AppendParams(float fAmount, ref RoomCameraModifierData roomCameraData)
	{
		roomCameraData.additiveFov += this.additiveFov * fAmount;
		roomCameraData.additiveOrthoSize += this.additiveOrthoSize * fAmount;
		roomCameraData.additiveLookAtLorelei.x = roomCameraData.additiveLookAtLorelei.x + this.additiveLookAtLoreleiX * fAmount;
		roomCameraData.additiveLookAtLorelei.y = roomCameraData.additiveLookAtLorelei.y + this.additiveLookAtLoreleiY * fAmount;
		roomCameraData.additiveLookAtLorelei.z = roomCameraData.additiveLookAtLorelei.z + this.additiveLookAtLoreleiZ * fAmount;
		roomCameraData.additiveFollowLorelei.x = roomCameraData.additiveFollowLorelei.x + this.additiveFollowLoreleiX * fAmount;
		roomCameraData.additiveFollowLorelei.y = roomCameraData.additiveFollowLorelei.y + this.additiveFollowLoreleiY * fAmount;
		roomCameraData.additiveFollowLorelei.z = roomCameraData.additiveFollowLorelei.z + this.additiveFollowLoreleiZ * fAmount;
		roomCameraData.additiveCameraPosition.x = roomCameraData.additiveCameraPosition.x + this.additiveCameraPosition.x * fAmount;
		roomCameraData.additiveCameraPosition.y = roomCameraData.additiveCameraPosition.y + this.additiveCameraPosition.y * fAmount;
		roomCameraData.additiveCameraPosition.z = roomCameraData.additiveCameraPosition.z + this.additiveCameraPosition.z * fAmount;
		roomCameraData.additiveCameraRotation.x = roomCameraData.additiveCameraRotation.x + this.additiveCameraRotation.x * fAmount;
		roomCameraData.additiveCameraRotation.y = roomCameraData.additiveCameraRotation.y + this.additiveCameraRotation.y * fAmount;
		roomCameraData.additiveCameraRotation.z = roomCameraData.additiveCameraRotation.z + this.additiveCameraRotation.z * fAmount;
		roomCameraData.additiveFollowLoreleiOffset.x = roomCameraData.additiveFollowLoreleiOffset.x + this.additiveFollowLoreleiOffset.x * fAmount;
		roomCameraData.additiveFollowLoreleiOffset.y = roomCameraData.additiveFollowLoreleiOffset.y + this.additiveFollowLoreleiOffset.y * fAmount;
		roomCameraData.additiveFollowLoreleiOffset.z = roomCameraData.additiveFollowLoreleiOffset.z + this.additiveFollowLoreleiOffset.z * fAmount;
		roomCameraData.additiveOffsetInFlatCameraXZ.x = roomCameraData.additiveOffsetInFlatCameraXZ.x + this.additiveOffsetInFlatCameraXZ.x * fAmount;
		roomCameraData.additiveOffsetInFlatCameraXZ.y = roomCameraData.additiveOffsetInFlatCameraXZ.y + this.additiveOffsetInFlatCameraXZ.y * fAmount;
		roomCameraData.additiveOffsetInFlatCameraXZ.z = roomCameraData.additiveOffsetInFlatCameraXZ.z + this.additiveOffsetInFlatCameraXZ.z * fAmount;
		roomCameraData.gameViewModifiers.additiveTranslateGameView = roomCameraData.gameViewModifiers.additiveTranslateGameView + this.gameViewModifiers.additiveTranslateGameView * fAmount;
		roomCameraData.gameViewModifiers.additiveRotateGameView = roomCameraData.gameViewModifiers.additiveRotateGameView + this.gameViewModifiers.additiveRotateGameView * fAmount;
		roomCameraData.gameViewModifiers.additiveScaleGameView = roomCameraData.gameViewModifiers.additiveScaleGameView + this.gameViewModifiers.additiveScaleGameView * fAmount;
		roomCameraData.gameViewModifiers.additiveDistortStrength = roomCameraData.gameViewModifiers.additiveDistortStrength + this.gameViewModifiers.additiveDistortStrength * fAmount;
		roomCameraData.gameViewModifiers.additiveVignetteIntensity = roomCameraData.gameViewModifiers.additiveVignetteIntensity + this.gameViewModifiers.additiveVignetteIntensity * fAmount;
		roomCameraData.gameViewModifiers.additiveBloomIntensity = roomCameraData.gameViewModifiers.additiveBloomIntensity + this.gameViewModifiers.additiveBloomIntensity * fAmount;
		roomCameraData.gameViewModifiers.additiveBlur = roomCameraData.gameViewModifiers.additiveBlur + this.gameViewModifiers.additiveBlur * fAmount;
		roomCameraData.gameViewModifiers.additivePixelScaler = roomCameraData.gameViewModifiers.additivePixelScaler + this.gameViewModifiers.additivePixelScaler * fAmount;
	}

	// Token: 0x040012D0 RID: 4816
	public bool isMiniViewModifier;

	// Token: 0x040012D1 RID: 4817
	public float additiveFov;

	// Token: 0x040012D2 RID: 4818
	public float additiveOrthoSize;

	// Token: 0x040012D3 RID: 4819
	[Range(-1f, 1f)]
	public float additiveLookAtLoreleiX;

	// Token: 0x040012D4 RID: 4820
	[Range(-1f, 1f)]
	public float additiveLookAtLoreleiY;

	// Token: 0x040012D5 RID: 4821
	[Range(-1f, 1f)]
	public float additiveLookAtLoreleiZ;

	// Token: 0x040012D6 RID: 4822
	[Range(-1f, 1f)]
	public float additiveFollowLoreleiX;

	// Token: 0x040012D7 RID: 4823
	[Range(-1f, 1f)]
	public float additiveFollowLoreleiY;

	// Token: 0x040012D8 RID: 4824
	[Range(-1f, 1f)]
	public float additiveFollowLoreleiZ;

	// Token: 0x040012D9 RID: 4825
	public Vector3 additiveCameraPosition = Vector3.zero;

	// Token: 0x040012DA RID: 4826
	public Vector3 additiveCameraRotation = Vector3.zero;

	// Token: 0x040012DB RID: 4827
	public Vector3 additiveFollowLoreleiOffset = Vector3.zero;

	// Token: 0x040012DC RID: 4828
	public Vector3 additiveOffsetInFlatCameraXZ = Vector3.zero;

	// Token: 0x040012DD RID: 4829
	public RoomCameraZone redBlend;

	// Token: 0x040012DE RID: 4830
	public RoomCameraZone blueBlend;

	// Token: 0x040012DF RID: 4831
	public bool linearBlend = true;

	// Token: 0x040012E0 RID: 4832
	public RoomCameraModifier.GameViewModifiers gameViewModifiers;

	// Token: 0x040012E1 RID: 4833
	private RoomCameraModifier.StateFlags m_nState;

	// Token: 0x040012E2 RID: 4834
	private float m_fTimeInZone;

	// Token: 0x040012E3 RID: 4835
	[SerializeField]
	[HideInInspector]
	private int m_nDataVersion;

	// Token: 0x040012E4 RID: 4836
	private float m_fPuzzleViewAmount;

	// Token: 0x020003D5 RID: 981
	private enum StateFlags
	{
		// Token: 0x04002884 RID: 10372
		None,
		// Token: 0x04002885 RID: 10373
		InZone,
		// Token: 0x04002886 RID: 10374
		Consumed,
		// Token: 0x04002887 RID: 10375
		InZone_Disabled = 4
	}

	// Token: 0x020003D6 RID: 982
	[Serializable]
	public struct GameViewModifiers
	{
		// Token: 0x06001E9E RID: 7838 RVA: 0x000EF760 File Offset: 0x000ED960
		public void LerpTowards(ref RoomCameraModifier.GameViewModifiers target, float fLerpValue, bool bSnapPostEffectValues)
		{
			this.additiveTranslateGameView = Vector3.Lerp(this.additiveTranslateGameView, target.additiveTranslateGameView, fLerpValue);
			this.additiveRotateGameView = SGVector3Helpers.LerpAngle3(this.additiveRotateGameView, target.additiveRotateGameView, Vector3.one * fLerpValue);
			this.additiveScaleGameView = Vector3.Lerp(this.additiveScaleGameView, target.additiveScaleGameView, fLerpValue);
			if (bSnapPostEffectValues)
			{
				fLerpValue = 1f;
			}
			this.additiveDistortStrength = Mathf.Lerp(this.additiveDistortStrength, target.additiveDistortStrength, fLerpValue);
			this.additiveBloomIntensity = Mathf.Lerp(this.additiveBloomIntensity, target.additiveBloomIntensity, fLerpValue);
			this.additiveVignetteIntensity = Mathf.Lerp(this.additiveVignetteIntensity, target.additiveVignetteIntensity, fLerpValue);
			this.additiveBlur = Mathf.Lerp(this.additiveBlur, target.additiveBlur, fLerpValue);
			this.additivePixelScaler = Mathf.Lerp(this.additivePixelScaler, target.additivePixelScaler, fLerpValue);
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x000EF844 File Offset: 0x000EDA44
		public void AppendFrom(ref RoomCameraModifier.GameViewModifiers appendFrom)
		{
			this.additiveTranslateGameView += appendFrom.additiveTranslateGameView;
			this.additiveRotateGameView += appendFrom.additiveRotateGameView;
			this.additiveScaleGameView += appendFrom.additiveScaleGameView;
			this.additiveDistortStrength += appendFrom.additiveDistortStrength;
			this.additiveBloomIntensity += appendFrom.additiveBloomIntensity;
			this.additiveVignetteIntensity += appendFrom.additiveVignetteIntensity;
			this.additiveBlur += appendFrom.additiveBlur;
			this.additivePixelScaler += appendFrom.additivePixelScaler;
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x000EF8F8 File Offset: 0x000EDAF8
		public void AppendAdditiveValuesTo(ref TransitionSettings.Snapshot.AdditiveValues additiveTransition)
		{
			additiveTransition.m_fAdditiveDistortStrength += this.additiveDistortStrength;
			additiveTransition.m_fAdditiveBloomIntensity += this.additiveBloomIntensity;
			additiveTransition.m_fAdditiveVignetteIntensity += this.additiveVignetteIntensity;
			additiveTransition.m_fAdditiveBlur += this.additiveBlur;
			additiveTransition.m_fAdditiveGameViewPixelScaling += this.additivePixelScaler;
		}

		// Token: 0x04002888 RID: 10376
		public Vector3 additiveTranslateGameView;

		// Token: 0x04002889 RID: 10377
		public Vector3 additiveRotateGameView;

		// Token: 0x0400288A RID: 10378
		public Vector3 additiveScaleGameView;

		// Token: 0x0400288B RID: 10379
		public float additiveDistortStrength;

		// Token: 0x0400288C RID: 10380
		public float additiveBloomIntensity;

		// Token: 0x0400288D RID: 10381
		public float additiveVignetteIntensity;

		// Token: 0x0400288E RID: 10382
		public float additiveBlur;

		// Token: 0x0400288F RID: 10383
		public float additivePixelScaler;
	}
}
