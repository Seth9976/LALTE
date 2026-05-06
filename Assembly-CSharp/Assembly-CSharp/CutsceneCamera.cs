using System;
using UnityEngine;

// Token: 0x020000E9 RID: 233
[Serializable]
public class CutsceneCamera
{
	// Token: 0x06000B49 RID: 2889 RVA: 0x00050BF0 File Offset: 0x0004EDF0
	public RoomCameraZoneData GetWorldCameraData(bool bUseFollow = true)
	{
		RoomCameraZoneData roomCameraZoneData = default(RoomCameraZoneData);
		if (this.m_runtimeData.m_hCutsceneTransform != null)
		{
			roomCameraZoneData.m_vPosition = this.m_runtimeData.m_hCutsceneTransform.TransformPoint(this.position);
			roomCameraZoneData.m_qRotation = this.m_runtimeData.m_hCutsceneTransform.rotation * Quaternion.Euler(this.rotation);
		}
		else
		{
			roomCameraZoneData.m_vPosition = this.position;
			roomCameraZoneData.m_qRotation = Quaternion.Euler(this.rotation);
		}
		roomCameraZoneData.m_fFOV = ((this.cameraType == CameraProjectionType.Perspective) ? this.fov : 0f);
		roomCameraZoneData.m_fOrthographicSize = ((this.cameraType == CameraProjectionType.Ortho) ? this.orthoSize : 0f);
		roomCameraZoneData.m_hRenderSettings = this.renderSettings;
		roomCameraZoneData.m_nCameraGripMode = this.cameraGripMode;
		roomCameraZoneData.m_fCameraGripScaling = this.cameraGripScaling;
		roomCameraZoneData.m_fCameraGripTimeScaling = this.cameraGripTimeScaling;
		return roomCameraZoneData;
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x00050CEC File Offset: 0x0004EEEC
	public void Apply()
	{
		Transform transform = this.m_runtimeData.m_hCameraZone.transform;
		RoomCameraZoneData worldCameraData = this.GetWorldCameraData(true);
		transform.SetPositionAndRotation(worldCameraData.m_vPosition, worldCameraData.m_qRotation);
		RoomCameraZone hCameraZone = this.m_runtimeData.m_hCameraZone;
		hCameraZone.blockAbilities = this.blockInput;
		hCameraZone.blockMovement = this.blockInput;
		hCameraZone.blockMovementType = RoomCameraZone.BlockMovementType.BothAxis;
		hCameraZone.cameraGripMode = this.cameraGripMode;
		hCameraZone.cameraGripScaling = this.cameraGripScaling;
		hCameraZone.cameraGripTimeScaling = this.cameraGripTimeScaling;
		hCameraZone.renderSettings = this.renderSettings;
		hCameraZone.cameraFov = this.fov;
		hCameraZone.orthoSize = this.orthoSize;
		hCameraZone.cameraType = this.cameraType;
		hCameraZone.snapToZone = this.snapOnChange;
		hCameraZone.snapTransition = this.snapTransition;
		hCameraZone.lookAtTransform = this.m_runtimeData.m_hLookAtTransform;
		Vector3 zero = this.lookAtAmount;
		if (this.m_runtimeData.m_hLookAtTransform == null)
		{
			zero = Vector3.zero;
		}
		hCameraZone.lookAtLoreleiAmountX = zero.x;
		hCameraZone.lookAtLoreleiAmountY = zero.y;
		hCameraZone.lookAtLoreleiAmountZ = zero.z;
		hCameraZone.lookAtLoreleiRotationOffset = this.lookAtRotationOffset;
		hCameraZone.followTransform = this.m_runtimeData.m_hFollowTransform;
		Vector3 zero2 = this.followAmount;
		if (this.m_runtimeData.m_hFollowTransform == null)
		{
			zero2 = Vector3.zero;
		}
		hCameraZone.followLoreleiAmountX = zero2.x;
		hCameraZone.followLoreleiAmountY = zero2.y;
		hCameraZone.followLoreleiAmountZ = zero2.z;
		hCameraZone.followLoreleiOffset = this.followOffset;
		hCameraZone.followOffsetLocalToTransform = this.followOffsetLocalToTransform;
		hCameraZone.offsetInFlatCameraXZ = this.followOffsetInFlatCameraXZ;
	}

	// Token: 0x04000C51 RID: 3153
	public string name;

	// Token: 0x04000C52 RID: 3154
	public string identifierName;

	// Token: 0x04000C53 RID: 3155
	public bool blockInput;

	// Token: 0x04000C54 RID: 3156
	public bool snapOnChange = true;

	// Token: 0x04000C55 RID: 3157
	public FogSettings renderSettings;

	// Token: 0x04000C56 RID: 3158
	public TransitionSettings snapTransition;

	// Token: 0x04000C57 RID: 3159
	public CameraGripMode cameraGripMode;

	// Token: 0x04000C58 RID: 3160
	[Min(0f)]
	public float cameraGripScaling = 1f;

	// Token: 0x04000C59 RID: 3161
	[Min(0f)]
	public float cameraGripTimeScaling = 1f;

	// Token: 0x04000C5A RID: 3162
	public Vector3 position;

	// Token: 0x04000C5B RID: 3163
	public Vector3 rotation;

	// Token: 0x04000C5C RID: 3164
	public CameraProjectionType cameraType;

	// Token: 0x04000C5D RID: 3165
	public float fov = 65f;

	// Token: 0x04000C5E RID: 3166
	public float orthoSize = 5f;

	// Token: 0x04000C5F RID: 3167
	public float dynamicValueLerp = -1f;

	// Token: 0x04000C60 RID: 3168
	public string lookAtObject;

	// Token: 0x04000C61 RID: 3169
	public string lookAtObjectTransform;

	// Token: 0x04000C62 RID: 3170
	public Vector3 lookAtAmount;

	// Token: 0x04000C63 RID: 3171
	public Vector3 lookAtRotationOffset;

	// Token: 0x04000C64 RID: 3172
	public string followObject;

	// Token: 0x04000C65 RID: 3173
	public string followObjectTransform;

	// Token: 0x04000C66 RID: 3174
	public Vector3 followAmount;

	// Token: 0x04000C67 RID: 3175
	public Vector3 followOffset;

	// Token: 0x04000C68 RID: 3176
	public Vector3 followOffsetInFlatCameraXZ;

	// Token: 0x04000C69 RID: 3177
	public bool followOffsetLocalToTransform;

	// Token: 0x04000C6A RID: 3178
	[NonSerialized]
	public CutsceneCamera.RuntimeData m_runtimeData;

	// Token: 0x02000307 RID: 775
	public struct RuntimeData
	{
		// Token: 0x0400250E RID: 9486
		public RoomCameraZone m_hCameraZone;

		// Token: 0x0400250F RID: 9487
		public Transform m_hCutsceneTransform;

		// Token: 0x04002510 RID: 9488
		public Transform m_hFollowTransform;

		// Token: 0x04002511 RID: 9489
		public Transform m_hLookAtTransform;

		// Token: 0x04002512 RID: 9490
		public Vector3 m_vResolvePositionEvents;

		// Token: 0x04002513 RID: 9491
		public Vector3 m_vResolveRotationEvents;

		// Token: 0x04002514 RID: 9492
		public Vector3 m_vResolveScaleEvents;

		// Token: 0x04002515 RID: 9493
		public RoomCameraModifierData m_modifierData;
	}
}
