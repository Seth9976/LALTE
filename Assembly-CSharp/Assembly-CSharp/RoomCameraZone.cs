using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000156 RID: 342
[ExecuteInEditMode]
public class RoomCameraZone : MonoBehaviour
{
	// Token: 0x0600106A RID: 4202 RVA: 0x000869F1 File Offset: 0x00084BF1
	public RoomParent GetRoomParent()
	{
		return this.m_hRoomParent;
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x000869F9 File Offset: 0x00084BF9
	public bool IsConsumed()
	{
		return this.m_bConsumed;
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x00086A01 File Offset: 0x00084C01
	public void SetConsumed(bool bValue)
	{
		this.m_bConsumed = bValue;
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x00086A0A File Offset: 0x00084C0A
	public FogSettings GetRenderSettings()
	{
		if (this.renderSettings != null)
		{
			return this.renderSettings;
		}
		if (!(this.m_hRoomParent != null))
		{
			return null;
		}
		return this.m_hRoomParent.roomObserverFog;
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00086A3C File Offset: 0x00084C3C
	public bool FollowsLorelei()
	{
		return this.m_bFollowsLorelei;
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x00086A44 File Offset: 0x00084C44
	public bool LooksAtLorelei()
	{
		return this.m_bLooksAtLorelei;
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x00086A4C File Offset: 0x00084C4C
	public bool IsZoneEntered()
	{
		return this.m_bIsZoneEntered;
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x00086A54 File Offset: 0x00084C54
	public void Init(RoomParent hRoomParent)
	{
		base.GetComponentsInChildren<RoomCameraModifier>(true, this.m_hModifierChildren);
		this.m_hRoomParent = hRoomParent;
		if (this.lookAtTransform != null)
		{
			this.m_bLooksAtLorelei = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<Lorelei>(this.lookAtTransform) != null;
		}
		if (this.followTransform != null)
		{
			this.m_bFollowsLorelei = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<Lorelei>(this.followTransform) != null;
		}
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			if (!(child.GetComponent<RoomCameraZone>() != null) && !(child.GetComponent<RoomCameraModifier>() != null))
			{
				list.Add(child);
				UIElement uielement;
				if (child.TryGetComponent<UIElement>(out uielement))
				{
					this.m_hAutoChildUIElements.Add(uielement.gameObject);
				}
			}
		}
		if (list.Count > 0)
		{
			this.m_hAutoChildParent = new GameObject("AutoChildren");
			this.m_hAutoChildParent.transform.parent = base.transform;
			this.m_hAutoChildParent.transform.localScale = Vector3.one;
			this.m_hAutoChildParent.transform.localPosition = Vector3.zero;
			this.m_hAutoChildParent.transform.localRotation = Quaternion.identity;
			for (int j = 0; j < list.Count; j++)
			{
				list[j].parent = this.m_hAutoChildParent.transform;
			}
			this.m_hAutoChildParent.SetActive(false);
			int k = 0;
			int count = this.m_hAutoChildUIElements.Count;
			while (k < count)
			{
				this.m_hAutoChildUIElements[k].SetActive(false);
				k++;
			}
		}
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x00086C01 File Offset: 0x00084E01
	public void OnReset()
	{
		this.m_bConsumed = false;
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x00086C0C File Offset: 0x00084E0C
	private Vector3 GetLookAtValue()
	{
		float num = this.m_roomCameraModifierData.additiveLookAtLorelei.x + this.m_externalRoomCameraModifierData.additiveLookAtLorelei.x;
		float num2 = this.m_roomCameraModifierData.additiveLookAtLorelei.y + this.m_externalRoomCameraModifierData.additiveLookAtLorelei.y;
		float num3 = this.m_roomCameraModifierData.additiveLookAtLorelei.z + this.m_externalRoomCameraModifierData.additiveLookAtLorelei.z;
		return new Vector3(Mathf.Clamp01(this.lookAtLoreleiAmountX + num), Mathf.Clamp01(this.lookAtLoreleiAmountY + num2), Mathf.Clamp01(this.lookAtLoreleiAmountZ + num3));
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00086CAC File Offset: 0x00084EAC
	private Vector3 GetFollowValue()
	{
		float num = this.m_roomCameraModifierData.additiveFollowLorelei.x + this.m_externalRoomCameraModifierData.additiveFollowLorelei.x;
		float num2 = this.m_roomCameraModifierData.additiveFollowLorelei.y + this.m_externalRoomCameraModifierData.additiveFollowLorelei.y;
		float num3 = this.m_roomCameraModifierData.additiveFollowLorelei.z + this.m_externalRoomCameraModifierData.additiveFollowLorelei.z;
		return new Vector3(Mathf.Clamp01(this.followLoreleiAmountX + num), Mathf.Clamp01(this.followLoreleiAmountY + num2), Mathf.Clamp01(this.followLoreleiAmountZ + num3));
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00086D4C File Offset: 0x00084F4C
	public bool UsesFollow()
	{
		Vector3 followValue = this.GetFollowValue();
		return followValue.x + followValue.y + followValue.z > 0f;
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00086D7C File Offset: 0x00084F7C
	public bool UsesLookAt()
	{
		Vector3 lookAtValue = this.GetLookAtValue();
		return lookAtValue.x + lookAtValue.y + lookAtValue.z > 0f;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00086DAC File Offset: 0x00084FAC
	public RoomCameraZoneData GetWorldCameraData(bool bUseLoreleiFollow = true)
	{
		RoomCameraZoneData roomCameraZoneData = default(RoomCameraZoneData);
		RoomCameraModifierData roomCameraModifierData = this.m_roomCameraModifierData;
		roomCameraModifierData.AppendFrom(ref this.m_externalRoomCameraModifierData);
		Transform transform = base.transform;
		roomCameraZoneData.m_nCameraGripMode = this.cameraGripMode;
		roomCameraZoneData.m_fCameraGripScaling = this.cameraGripScaling;
		roomCameraZoneData.m_fCameraGripTimeScaling = this.cameraGripTimeScaling;
		roomCameraZoneData.m_vPosition = transform.TransformPoint(this.cameraPosition);
		if (bUseLoreleiFollow)
		{
			roomCameraZoneData.m_vPosition = SGVector3Helpers.Lerp3(roomCameraZoneData.m_vPosition, this.m_vFollowWorldTarget, this.GetFollowValue());
		}
		roomCameraZoneData.m_vPosition += transform.rotation * roomCameraModifierData.additiveCameraPosition;
		if (bUseLoreleiFollow && this.UsesLookAt())
		{
			roomCameraZoneData.m_qRotation = this.m_qLookAtWorldTarget;
		}
		else
		{
			roomCameraZoneData.m_qRotation = transform.rotation * Quaternion.Euler(this.cameraRotation + roomCameraModifierData.additiveCameraRotation);
		}
		Vector3 vector = this.offsetInFlatCameraXZ + roomCameraModifierData.additiveOffsetInFlatCameraXZ + this.m_vOffsetInFlatCameraXZOffsetX + this.m_vOffsetInFlatCameraXZOffsetZ;
		if (vector.x != 0f)
		{
			Vector3 vector2 = roomCameraZoneData.m_qRotation * Vector3.right;
			vector2.y = 0f;
			roomCameraZoneData.m_vPosition += vector2.normalized * vector.x;
		}
		if (vector.y != 0f)
		{
			Vector3 up = Vector3.up;
			roomCameraZoneData.m_vPosition += up * vector.y;
		}
		if (vector.z != 0f)
		{
			Vector3 vector3 = roomCameraZoneData.m_qRotation * Vector3.forward;
			vector3.y = 0f;
			roomCameraZoneData.m_vPosition += vector3.normalized * vector.z;
		}
		roomCameraZoneData.m_fFOV = ((this.cameraType == CameraProjectionType.Perspective) ? (this.cameraFov + roomCameraModifierData.additiveFov) : 0f);
		roomCameraZoneData.m_fOrthographicSize = ((this.cameraType == CameraProjectionType.Perspective) ? 0f : (this.orthoSize + roomCameraModifierData.additiveOrthoSize));
		roomCameraZoneData.m_bEnableCameraCollider = this.enableCameraCollider;
		roomCameraZoneData.m_hRenderSettings = this.renderSettings;
		roomCameraZoneData.m_gameViewModifier = roomCameraModifierData.gameViewModifiers;
		roomCameraZoneData.m_hShaderParamsOverride = this.shaderParamsOverride;
		return roomCameraZoneData;
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00087024 File Offset: 0x00085224
	public static void UpdateDynamicCameraValues(List<RoomCameraZone> hRoomCameraZones, Vector3 vWorldPos, ref RoomCameraModifierData externalModifier, float fLerpValue, float fLerpLoreleiDirModifier)
	{
		int i = 0;
		int count = hRoomCameraZones.Count;
		while (i < count)
		{
			RoomCameraZone roomCameraZone = hRoomCameraZones[i];
			if (!roomCameraZone.useStaticFollow)
			{
				roomCameraZone.UpdateDynamicCameraValues(vWorldPos, ref externalModifier, fLerpValue);
			}
			i++;
		}
		if (Application.isPlaying)
		{
			int j = 0;
			int count2 = hRoomCameraZones.Count;
			while (j < count2)
			{
				RoomCameraZone roomCameraZone2 = hRoomCameraZones[j];
				if (!roomCameraZone2.useStaticFollow)
				{
					roomCameraZone2.UpdateLoreleiLookDirectionOffset(fLerpLoreleiDirModifier);
				}
				j++;
			}
		}
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00087094 File Offset: 0x00085294
	public void UpdateDynamicCameraValues(Vector3 vWorldPos, ref RoomCameraModifierData externalModifierData, float fLerpValue)
	{
		this.UpdateModifiers(vWorldPos, ref externalModifierData, fLerpValue);
		this.UpdateLookAt(vWorldPos, fLerpValue);
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x000870A7 File Offset: 0x000852A7
	public bool IsInside(Vector3 vWorldPos)
	{
		return base.isActiveAndEnabled && this.GetBlendValue(vWorldPos) > 0f;
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x000870C4 File Offset: 0x000852C4
	private float GetBlendValue(Vector3 vZoneLocalPos, Vector3 vBoundsCenter, Vector3 vHalfSize)
	{
		float num = vBoundsCenter.x - vHalfSize.x;
		float num2 = vBoundsCenter.x + vHalfSize.x;
		float num3 = vBoundsCenter.z - vHalfSize.z;
		float num4 = vBoundsCenter.z + vHalfSize.z;
		Vector3 clampedZoneLocalPosition = this.GetClampedZoneLocalPosition(vZoneLocalPos);
		float num5 = Mathf.InverseLerp(num, vBoundsCenter.x, clampedZoneLocalPosition.x);
		if (clampedZoneLocalPosition.x > vBoundsCenter.x)
		{
			num5 = Mathf.InverseLerp(num2, vBoundsCenter.x, clampedZoneLocalPosition.x);
		}
		float num6 = Mathf.InverseLerp(num3, vBoundsCenter.z, clampedZoneLocalPosition.z);
		if (clampedZoneLocalPosition.z > vBoundsCenter.z)
		{
			num6 = Mathf.InverseLerp(num4, vBoundsCenter.z, clampedZoneLocalPosition.z);
		}
		return Mathf.Max(num5 * num6, 0.001f);
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x0008718C File Offset: 0x0008538C
	private float GetBlendValue(Vector3 vWorldPos)
	{
		float num = 0f;
		Vector3 vector = this.size * 0.5f;
		Vector3 center = this.boundsCenter;
		Vector3 vector2 = base.transform.InverseTransformPoint(vWorldPos);
		if (RoomCameraZone.l_bForceLoreleiInside || SGHelpers.Physics.IsInsideAABB(vector2, center, vector))
		{
			if (this.snapToZone)
			{
				return 1f;
			}
			num = this.GetBlendValue(vector2, center, vector);
		}
		int i = 0;
		int count = this.additionalBounds.Count;
		while (i < count)
		{
			Bounds bounds = this.additionalBounds[i];
			center = bounds.center;
			vector = bounds.size * 0.5f;
			if (RoomCameraZone.l_bForceLoreleiInside || SGHelpers.Physics.IsInsideAABB(vector2, center, vector))
			{
				if (this.snapToZone)
				{
					return 1f;
				}
				num = Mathf.Max(num, this.GetBlendValue(vector2, center, vector));
			}
			i++;
		}
		return num;
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x00087264 File Offset: 0x00085464
	private Vector3 GetClampedZoneLocalPosition(Vector3 vZoneLocalPos)
	{
		Vector3 vector = this.size * 0.5f;
		Vector3 center = this.boundsCenter;
		int i = 0;
		int count = this.additionalBounds.Count;
		while (i < count)
		{
			Bounds bounds = this.additionalBounds[i];
			if (SGHelpers.Physics.IsInsideAABB(vZoneLocalPos, bounds.center, bounds.size * 0.5f))
			{
				center = bounds.center;
				vector = bounds.size * 0.5f;
				break;
			}
			i++;
		}
		float num = center.x - vector.x;
		float num2 = center.x + vector.x;
		float num3 = center.y - vector.y;
		float num4 = center.y + vector.y;
		float num5 = center.z - vector.z;
		float num6 = center.z + vector.z;
		vZoneLocalPos.x = Mathf.Clamp(vZoneLocalPos.x, num, num2);
		vZoneLocalPos.y = Mathf.Clamp(vZoneLocalPos.y, num3, num4);
		vZoneLocalPos.z = Mathf.Clamp(vZoneLocalPos.z, num5, num6);
		return vZoneLocalPos;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0008738C File Offset: 0x0008558C
	public void UpdateModifiers(Vector3 vLookAt, ref RoomCameraModifierData externalModifierData, float fLerpValue)
	{
		this.m_externalRoomCameraModifierData = externalModifierData;
		if (this.m_hModifierChildren.Count > 0)
		{
			this.size * 0.5f;
			Vector3 vector = base.transform.InverseTransformPoint(vLookAt);
			vLookAt = base.transform.TransformPoint(this.GetClampedZoneLocalPosition(vector));
			bool flag = false;
			RoomCameraModifierData roomCameraModifierData = default(RoomCameraModifierData);
			int i = 0;
			int count = this.m_hModifierChildren.Count;
			while (i < count)
			{
				this.m_hModifierChildren[i].AddParams(vLookAt, ref roomCameraModifierData);
				i++;
			}
			int j = 0;
			int count2 = this.m_hModifierChildren.Count;
			while (j < count2)
			{
				if (this.m_hModifierChildren[j].AddTimedParams(ref roomCameraModifierData))
				{
					flag = true;
				}
				j++;
			}
			if (flag)
			{
				this.m_roomCameraModifierData.LerpTowards(ref roomCameraModifierData, 1f, true);
				return;
			}
			bool flag2 = this.m_hRoomParent != null && this.m_hRoomParent.snapModifierPostEffectValues;
			this.m_roomCameraModifierData.LerpTowards(ref roomCameraModifierData, fLerpValue, flag2);
		}
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0008749C File Offset: 0x0008569C
	public void UpdateLookAt(Vector3 vLookAt, float fLerpValue)
	{
		fLerpValue = Mathf.Clamp01(fLerpValue);
		Vector3 vector = this.m_roomCameraModifierData.additiveCameraPosition + this.m_externalRoomCameraModifierData.additiveCameraPosition;
		Vector3 vector2 = this.m_roomCameraModifierData.additiveCameraRotation + this.m_externalRoomCameraModifierData.additiveCameraRotation;
		Vector3 vector3 = this.m_roomCameraModifierData.additiveFollowLoreleiOffset + this.m_externalRoomCameraModifierData.additiveFollowLoreleiOffset;
		Vector3 vector4 = vLookAt;
		if (this.followTransform != null)
		{
			vector4 = this.followTransform.position;
		}
		if (this.lookAtTransform != null)
		{
			vLookAt = this.lookAtTransform.position;
		}
		Quaternion rotation = base.transform.rotation;
		Quaternion quaternion = ((this.followOffsetLocalToTransform && this.followTransform != null) ? this.followTransform.rotation : rotation);
		Vector3 vector5 = base.transform.TransformPoint(this.cameraPosition);
		SGVector3Helpers.LerpInPlaceUnclamped(ref this.m_vFollowWorldTarget, vector4 + quaternion * (this.followLoreleiOffset + vector3), fLerpValue);
		Vector3 followValue = this.GetFollowValue();
		if (followValue.x + followValue.y + followValue.z > 0f)
		{
			vector5 = SGVector3Helpers.Lerp3(vector5, this.m_vFollowWorldTarget, followValue);
		}
		vector5 += rotation * vector;
		Vector3 vector6 = SGAngleHelpers.CleanupRelativeEulerAngle(this.cameraRotation);
		Vector3 lookAtValue = this.GetLookAtValue();
		Vector3 vector7;
		vector7.x = vector6.x;
		vector7.y = vector6.y;
		vector7.z = vector6.z;
		if (lookAtValue.x + lookAtValue.y + lookAtValue.z > 0f)
		{
			Quaternion quaternion2 = Quaternion.Inverse(rotation);
			vLookAt -= vector5;
			vLookAt = quaternion2 * vLookAt;
			if (lookAtValue.x > 0f)
			{
				vector7.x = -SGAngleHelpers.GetLookAngleX(Vector3.zero, vLookAt) + this.lookAtLoreleiRotationOffset.x;
				vector7.x = Mathf.LerpUnclamped(vector6.x, vector7.x, lookAtValue.x);
			}
			if (lookAtValue.y > 0f)
			{
				vector7.y = -SGAngleHelpers.GetLookAngleY(Vector3.zero, vLookAt) + this.lookAtLoreleiRotationOffset.y;
				vector7.y = Mathf.LerpUnclamped(vector6.y, vector7.y, lookAtValue.y);
			}
			if (lookAtValue.z > 0f)
			{
				vector7.z = SGAngleHelpers.CleanupRelativeEulerAngle(this.lookAtLoreleiRotationOffset.z);
				vector7.z = Mathf.LerpUnclamped(vector6.z, vector7.z, lookAtValue.z);
			}
		}
		vector7 += vector2;
		this.m_qLookAtWorldTarget = Quaternion.SlerpUnclamped(this.m_qLookAtWorldTarget, rotation * Quaternion.Euler(vector7), fLerpValue);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00087778 File Offset: 0x00085978
	public void UpdateLoreleiLookDirectionOffset(float fLerpValue)
	{
		if (this.offsetFlatXZLoreleiDir)
		{
			RoomCameraZoneData roomCameraZoneData = default(RoomCameraZoneData);
			Vector3 vector = this.m_roomCameraModifierData.additiveCameraRotation + this.m_externalRoomCameraModifierData.additiveCameraRotation;
			Transform transform = base.transform;
			if (this.UsesLookAt())
			{
				roomCameraZoneData.m_qRotation = this.m_qLookAtWorldTarget;
			}
			else
			{
				roomCameraZoneData.m_qRotation = transform.rotation * Quaternion.Euler(this.cameraRotation + vector);
			}
			Vector3 vector2 = roomCameraZoneData.m_qRotation * Vector3.forward;
			vector2.y = 0f;
			float num = Vector3.SignedAngle(vector2.normalized, FuzzyGameState.LoreleiState.l_vForward, Vector3.up);
			float num2 = num;
			if (num2 < -90f)
			{
				num2 = -(num2 + 180f);
			}
			else if (num2 > 90f)
			{
				num2 = -(num2 - 180f);
			}
			float num3 = Mathf.InverseLerp(-90f, 90f, num2) * 2f - 1f;
			float num4 = this.offsetFlatXZLoreleiDirScaleX.Evaluate(num3);
			Vector3 vector3;
			vector3.x = this.offsetFlatXZLoreleiDirValueX.x * num4;
			vector3.y = this.offsetFlatXZLoreleiDirValueX.y * num4;
			vector3.z = this.offsetFlatXZLoreleiDirValueX.z * num4;
			this.m_vOffsetInFlatCameraXZOffsetX = Vector3.Lerp(this.m_vOffsetInFlatCameraXZOffsetX, vector3, fLerpValue);
			float num5 = Mathf.InverseLerp(180f, 0f, Mathf.Abs(num)) * 2f - 1f;
			float num6 = this.offsetFlatXZLoreleiDirScaleZ.Evaluate(num5);
			Vector3 vector4;
			vector4.x = this.offsetFlatXZLoreleiDirValueZ.x * num6;
			vector4.y = this.offsetFlatXZLoreleiDirValueZ.y * num6;
			vector4.z = this.offsetFlatXZLoreleiDirValueZ.z * num6;
			this.m_vOffsetInFlatCameraXZOffsetZ = Vector3.Lerp(this.m_vOffsetInFlatCameraXZOffsetZ, vector4, fLerpValue);
		}
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00087960 File Offset: 0x00085B60
	public void UpdateAutoObjects(bool bIsActiveZone, ref bool bActiveStateChanged)
	{
		if (bIsActiveZone)
		{
			if (!this.m_bIsActiveZone)
			{
				this.m_bIsActiveZone = true;
				if (this.m_hAutoChildParent != null)
				{
					this.m_hAutoChildParent.SetActive(true);
				}
				int i = 0;
				int count = this.m_hAutoChildUIElements.Count;
				while (i < count)
				{
					this.m_hAutoChildUIElements[i].SetActive(true);
					i++;
				}
				bActiveStateChanged = true;
				return;
			}
		}
		else if (this.m_bIsActiveZone)
		{
			this.m_bIsActiveZone = false;
			if (this.m_hAutoChildParent != null)
			{
				this.m_hAutoChildParent.SetActive(false);
			}
			int j = 0;
			int count2 = this.m_hAutoChildUIElements.Count;
			while (j < count2)
			{
				this.m_hAutoChildUIElements[j].SetActive(false);
				j++;
			}
			bActiveStateChanged = true;
		}
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x00087A20 File Offset: 0x00085C20
	public void UpdateAutoObjects(List<RoomCameraZone> hActiveZones, ref bool bActiveStateChanged)
	{
		this.UpdateAutoObjects(hActiveZones.IndexOf(this) != -1, ref bActiveStateChanged);
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00087A38 File Offset: 0x00085C38
	public static void GetCameraTransformWorld_Snap(List<RoomCameraZone> hRoomCameraZones, Vector3 vWorldPos, RoomCameraZoneData defaultCameraData, ref RoomCameraZoneData cameraData)
	{
		cameraData = defaultCameraData;
		int num = 0;
		float num2 = 0f;
		int num3 = -1;
		RoomCameraZoneBlendData roomCameraZoneBlendData = default(RoomCameraZoneBlendData);
		int i = 0;
		int count = hRoomCameraZones.Count;
		while (i < count)
		{
			RoomCameraZone roomCameraZone = hRoomCameraZones[i];
			if (roomCameraZone.isActiveAndEnabled && (!roomCameraZone.consumeOnLeave || !roomCameraZone.IsConsumed()))
			{
				float blendValue = roomCameraZone.GetBlendValue(vWorldPos);
				if (blendValue > 0f)
				{
					if (blendValue > num2)
					{
					}
					roomCameraZoneBlendData.m_cameraData = roomCameraZone.GetWorldCameraData(true);
					roomCameraZoneBlendData.m_bLinearBlend = roomCameraZone.linearBlend;
					roomCameraZoneBlendData.m_fBlendValue = blendValue;
					RoomCameraZone.l_hBlendDataCache[num++] = roomCameraZoneBlendData;
					num3 = 0;
					num2 = 1f;
					RoomCameraZone.l_hBlendDataCache[0] = roomCameraZoneBlendData;
					num = 1;
				}
			}
			i++;
		}
		if (num > 0)
		{
			cameraData = RoomCameraZone.l_hBlendDataCache[num3].m_cameraData;
			if (num == 1)
			{
				return;
			}
			if (num == 2)
			{
				int num4 = (num3 + 1) % 2;
				ref RoomCameraZoneBlendData ptr = RoomCameraZone.l_hBlendDataCache[num3];
				RoomCameraZoneBlendData roomCameraZoneBlendData2 = RoomCameraZone.l_hBlendDataCache[num4];
				float num5 = ptr.m_fBlendValue + roomCameraZoneBlendData2.m_fBlendValue;
				RoomCameraZoneData.Blend(ref cameraData, ref roomCameraZoneBlendData2.m_cameraData, roomCameraZoneBlendData2.m_bLinearBlend, 1f - roomCameraZoneBlendData2.m_fBlendValue / num5);
			}
			int num6 = 0;
			RoomCameraZoneData roomCameraZoneData = cameraData;
			while (num6 == 0 || !roomCameraZoneData.IsClose(ref cameraData))
			{
				roomCameraZoneData = cameraData;
				num6++;
				for (int j = 0; j < num; j++)
				{
					RoomCameraZone.l_hBlendDataCache[j].Blend(ref cameraData);
				}
			}
		}
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00087BD0 File Offset: 0x00085DD0
	public static bool GetCameraTransformWorld(List<RoomCameraZone> hRoomCameraZones, Vector3 vWorldPos, RoomCameraZoneData defaultCameraData, ref RoomCameraZoneData cameraData, out RoomCameraZone hSnapToZone)
	{
		cameraData = defaultCameraData;
		hSnapToZone = null;
		int i = 0;
		int count = hRoomCameraZones.Count;
		while (i < count)
		{
			RoomCameraZone roomCameraZone = hRoomCameraZones[i];
			if (roomCameraZone.isActiveAndEnabled && (!roomCameraZone.consumeOnLeave || !roomCameraZone.IsConsumed()))
			{
				float blendValue = roomCameraZone.GetBlendValue(vWorldPos);
				if (blendValue > 0f)
				{
					RoomCameraZoneData worldCameraData = roomCameraZone.GetWorldCameraData(true);
					if (roomCameraZone.snapToZone)
					{
						hSnapToZone = roomCameraZone;
					}
					else
					{
						RoomCameraZoneData.Blend(ref cameraData, ref worldCameraData, roomCameraZone.linearBlend, blendValue);
					}
				}
			}
			i++;
		}
		return true;
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00087C54 File Offset: 0x00085E54
	public void OnEnterZone()
	{
		if (!this.m_bIsZoneEntered)
		{
			this.m_bIsZoneEntered = true;
			int i = 0;
			int count = this.m_hModifierChildren.Count;
			while (i < count)
			{
				this.m_hModifierChildren[i].OnParentZoneEnter();
				i++;
			}
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00087C9C File Offset: 0x00085E9C
	public void OnLeaveZone()
	{
		if (this.m_bIsZoneEntered)
		{
			this.m_bIsZoneEntered = false;
			if (this.consumeOnLeave)
			{
				this.m_bConsumed = true;
			}
			int i = 0;
			int count = this.m_hModifierChildren.Count;
			while (i < count)
			{
				this.m_hModifierChildren[i].OnParentZoneLeave();
				i++;
			}
		}
	}

	// Token: 0x04001306 RID: 4870
	public static bool l_bForceLoreleiInside = false;

	// Token: 0x04001307 RID: 4871
	[InlineEditableScriptableObject]
	public FogSettings renderSettings;

	// Token: 0x04001308 RID: 4872
	public Transform lookAtTransform;

	// Token: 0x04001309 RID: 4873
	public Transform followTransform;

	// Token: 0x0400130A RID: 4874
	public CameraGripMode cameraGripMode;

	// Token: 0x0400130B RID: 4875
	[Min(0f)]
	public float cameraGripScaling = 1f;

	// Token: 0x0400130C RID: 4876
	[Min(0f)]
	public float cameraGripTimeScaling = 1f;

	// Token: 0x0400130D RID: 4877
	public GlobalShaderParams.ShaderParamsOverride shaderParamsOverride = new GlobalShaderParams.ShaderParamsOverride();

	// Token: 0x0400130E RID: 4878
	public bool followOffsetLocalToTransform;

	// Token: 0x0400130F RID: 4879
	public bool snapDynamicValuesOnEnter = true;

	// Token: 0x04001310 RID: 4880
	public bool useStaticFollow;

	// Token: 0x04001311 RID: 4881
	public bool isThirdPersonZone = true;

	// Token: 0x04001312 RID: 4882
	[FormerlySerializedAs("isMiniViewZone")]
	public bool isThirdPersonMiniViewZone;

	// Token: 0x04001313 RID: 4883
	public bool isFirstPersonMiniViewZone;

	// Token: 0x04001314 RID: 4884
	public bool forceNoValueSnapOnEnter;

	// Token: 0x04001315 RID: 4885
	[Header("State")]
	public bool consumeOnLeave;

	// Token: 0x04001316 RID: 4886
	private bool m_bConsumed;

	// Token: 0x04001317 RID: 4887
	[Header("Input Override")]
	public bool blockAbilities;

	// Token: 0x04001318 RID: 4888
	public bool blockMovement;

	// Token: 0x04001319 RID: 4889
	public RoomCameraZone.BlockMovementType blockMovementType;

	// Token: 0x0400131A RID: 4890
	public RoomCameraZone.AxisAlignedMovementType axisAlignedMovement;

	// Token: 0x0400131B RID: 4891
	public Vector3 boundsCenter = Vector3.up * 0.5f;

	// Token: 0x0400131C RID: 4892
	public Vector3 size = Vector3.one;

	// Token: 0x0400131D RID: 4893
	public CameraProjectionType cameraType;

	// Token: 0x0400131E RID: 4894
	public Vector3 cameraPosition = new Vector3(0f, 2.5f, -5f);

	// Token: 0x0400131F RID: 4895
	public Vector3 cameraRotation = Vector3.zero;

	// Token: 0x04001320 RID: 4896
	public float cameraFov = 65f;

	// Token: 0x04001321 RID: 4897
	public float orthoSize = 5f;

	// Token: 0x04001322 RID: 4898
	public bool enableCameraCollider;

	// Token: 0x04001323 RID: 4899
	[HideInInspector]
	[Range(0f, 1f)]
	[FormerlySerializedAs("followLorelei")]
	public float lookAtLoreleiAmount;

	// Token: 0x04001324 RID: 4900
	[Range(0f, 1f)]
	public float lookAtLoreleiAmountX;

	// Token: 0x04001325 RID: 4901
	[Range(0f, 1f)]
	public float lookAtLoreleiAmountY;

	// Token: 0x04001326 RID: 4902
	[Range(0f, 1f)]
	public float lookAtLoreleiAmountZ;

	// Token: 0x04001327 RID: 4903
	public Vector3 lookAtLoreleiRotationOffset = Vector3.zero;

	// Token: 0x04001328 RID: 4904
	[HideInInspector]
	public float followLoreleiAmount;

	// Token: 0x04001329 RID: 4905
	[Range(0f, 1f)]
	public float followLoreleiAmountX;

	// Token: 0x0400132A RID: 4906
	[Range(0f, 1f)]
	public float followLoreleiAmountY;

	// Token: 0x0400132B RID: 4907
	[Range(0f, 1f)]
	public float followLoreleiAmountZ;

	// Token: 0x0400132C RID: 4908
	public Vector3 followLoreleiOffset = new Vector3(0f, 0f, 1f);

	// Token: 0x0400132D RID: 4909
	public Vector3 offsetInFlatCameraXZ = Vector3.zero;

	// Token: 0x0400132E RID: 4910
	[Header("Offset based on Lorelei direction")]
	public bool offsetFlatXZLoreleiDir;

	// Token: 0x0400132F RID: 4911
	[CopyableAnimCurve]
	public AnimationCurve offsetFlatXZLoreleiDirScaleX = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(-1f, -1f),
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04001330 RID: 4912
	public Vector3 offsetFlatXZLoreleiDirValueX = Vector3.zero;

	// Token: 0x04001331 RID: 4913
	[CopyableAnimCurve]
	public AnimationCurve offsetFlatXZLoreleiDirScaleZ = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(-1f, -1f),
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04001332 RID: 4914
	public Vector3 offsetFlatXZLoreleiDirValueZ = Vector3.zero;

	// Token: 0x04001333 RID: 4915
	[Header("Behavior")]
	public bool linearBlend = true;

	// Token: 0x04001334 RID: 4916
	public bool snapToZone = true;

	// Token: 0x04001335 RID: 4917
	public TransitionSettings snapTransition;

	// Token: 0x04001336 RID: 4918
	[NonSerialized]
	public TransitionSettings overrideExitTransition;

	// Token: 0x04001337 RID: 4919
	[Header("Additional Bounds")]
	public List<Bounds> additionalBounds = new List<Bounds>();

	// Token: 0x04001338 RID: 4920
	[SerializeField]
	[HideInInspector]
	private int m_nDataVersion = 5;

	// Token: 0x04001339 RID: 4921
	private Quaternion m_qLookAtWorldTarget = Quaternion.identity;

	// Token: 0x0400133A RID: 4922
	private Vector3 m_vFollowWorldTarget = Vector3.zero;

	// Token: 0x0400133B RID: 4923
	private Vector3 m_vOffsetInFlatCameraXZOffsetX = Vector3.zero;

	// Token: 0x0400133C RID: 4924
	private Vector3 m_vOffsetInFlatCameraXZOffsetZ = Vector3.zero;

	// Token: 0x0400133D RID: 4925
	private RoomCameraModifierData m_roomCameraModifierData;

	// Token: 0x0400133E RID: 4926
	private RoomCameraModifierData m_externalRoomCameraModifierData;

	// Token: 0x0400133F RID: 4927
	private RoomParent m_hRoomParent;

	// Token: 0x04001340 RID: 4928
	private List<RoomCameraModifier> m_hModifierChildren = new List<RoomCameraModifier>();

	// Token: 0x04001341 RID: 4929
	private static RoomCameraZoneBlendData[] l_hBlendDataCache = new RoomCameraZoneBlendData[16];

	// Token: 0x04001342 RID: 4930
	private bool m_bIsActiveZone;

	// Token: 0x04001343 RID: 4931
	private GameObject m_hAutoChildParent;

	// Token: 0x04001344 RID: 4932
	private List<GameObject> m_hAutoChildUIElements = new List<GameObject>();

	// Token: 0x04001345 RID: 4933
	private bool m_bLooksAtLorelei = true;

	// Token: 0x04001346 RID: 4934
	private bool m_bFollowsLorelei = true;

	// Token: 0x04001347 RID: 4935
	private bool m_bIsZoneEntered;

	// Token: 0x020003D7 RID: 983
	public enum BlockMovementType
	{
		// Token: 0x04002891 RID: 10385
		BothAxis,
		// Token: 0x04002892 RID: 10386
		Vertical,
		// Token: 0x04002893 RID: 10387
		Horizontal
	}

	// Token: 0x020003D8 RID: 984
	public enum AxisAlignedMovementType
	{
		// Token: 0x04002895 RID: 10389
		Enabled,
		// Token: 0x04002896 RID: 10390
		Disabled
	}
}
