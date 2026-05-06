using System;
using UnityEngine;

// Token: 0x0200014F RID: 335
public struct RoomCameraModifierData
{
	// Token: 0x06001054 RID: 4180 RVA: 0x00085DF4 File Offset: 0x00083FF4
	public void LerpTowards(ref RoomCameraModifierData roomCameraDataDestination, float fLerpValue, bool bSnapPostEffectValues)
	{
		this.additiveFov = Mathf.Lerp(this.additiveFov, roomCameraDataDestination.additiveFov, fLerpValue);
		this.additiveOrthoSize = Mathf.Lerp(this.additiveOrthoSize, roomCameraDataDestination.additiveOrthoSize, fLerpValue);
		this.additiveLookAtLorelei = Vector3.Lerp(this.additiveLookAtLorelei, roomCameraDataDestination.additiveLookAtLorelei, fLerpValue);
		this.additiveFollowLorelei = Vector3.Lerp(this.additiveFollowLorelei, roomCameraDataDestination.additiveFollowLorelei, fLerpValue);
		this.additiveCameraPosition = Vector3.Lerp(this.additiveCameraPosition, roomCameraDataDestination.additiveCameraPosition, fLerpValue);
		this.additiveCameraRotation = SGVector3Helpers.LerpAngle(this.additiveCameraRotation, roomCameraDataDestination.additiveCameraRotation, fLerpValue);
		this.additiveFollowLoreleiOffset = Vector3.Lerp(this.additiveFollowLoreleiOffset, roomCameraDataDestination.additiveFollowLoreleiOffset, fLerpValue);
		this.additiveOffsetInFlatCameraXZ = Vector3.Lerp(this.additiveOffsetInFlatCameraXZ, roomCameraDataDestination.additiveOffsetInFlatCameraXZ, fLerpValue);
		this.gameViewModifiers.LerpTowards(ref roomCameraDataDestination.gameViewModifiers, fLerpValue, bSnapPostEffectValues);
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00085ED4 File Offset: 0x000840D4
	public void AppendFrom(ref RoomCameraModifierData otherRoomCameraData)
	{
		this.additiveFov += otherRoomCameraData.additiveFov;
		this.additiveOrthoSize += otherRoomCameraData.additiveOrthoSize;
		this.additiveLookAtLorelei += otherRoomCameraData.additiveLookAtLorelei;
		this.additiveFollowLorelei += otherRoomCameraData.additiveFollowLorelei;
		this.additiveCameraPosition += otherRoomCameraData.additiveCameraPosition;
		this.additiveCameraRotation += otherRoomCameraData.additiveCameraRotation;
		this.additiveFollowLoreleiOffset += otherRoomCameraData.additiveFollowLoreleiOffset;
		this.additiveOffsetInFlatCameraXZ += otherRoomCameraData.additiveOffsetInFlatCameraXZ;
		this.gameViewModifiers.AppendFrom(ref otherRoomCameraData.gameViewModifiers);
	}

	// Token: 0x040012C7 RID: 4807
	public float additiveFov;

	// Token: 0x040012C8 RID: 4808
	public float additiveOrthoSize;

	// Token: 0x040012C9 RID: 4809
	public Vector3 additiveLookAtLorelei;

	// Token: 0x040012CA RID: 4810
	public Vector3 additiveFollowLorelei;

	// Token: 0x040012CB RID: 4811
	public Vector3 additiveCameraPosition;

	// Token: 0x040012CC RID: 4812
	public Vector3 additiveCameraRotation;

	// Token: 0x040012CD RID: 4813
	public Vector3 additiveFollowLoreleiOffset;

	// Token: 0x040012CE RID: 4814
	public Vector3 additiveOffsetInFlatCameraXZ;

	// Token: 0x040012CF RID: 4815
	public RoomCameraModifier.GameViewModifiers gameViewModifiers;
}
