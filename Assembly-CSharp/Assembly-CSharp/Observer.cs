using System;
using UnityEngine;

// Token: 0x02000008 RID: 8
[DisallowMultipleComponent]
public class Observer : MonoBehaviour
{
	// Token: 0x06000026 RID: 38 RVA: 0x00002BC0 File Offset: 0x00000DC0
	public void Init()
	{
		this.m_hTransform = base.transform;
		this.m_hRoomParent = base.GetComponentInParent<RoomParent>();
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00002BDA File Offset: 0x00000DDA
	public RoomParent GetCurrentRoom()
	{
		return this.m_hRoomParent;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002BE2 File Offset: 0x00000DE2
	public Transform GetAttachTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002BEA File Offset: 0x00000DEA
	public Vector3 GetAttachPos()
	{
		return this.m_hTransform.position;
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002BF7 File Offset: 0x00000DF7
	public Quaternion GetAttachRot()
	{
		return this.m_hTransform.rotation;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002C04 File Offset: 0x00000E04
	public void SetCameraParams(CameraGripMode nCameraGripMode, float fCameraGripScaling, float fCameraGripTimeScaling)
	{
		this.m_nCameraGripMode = nCameraGripMode;
		this.m_fCameraGripScaling = fCameraGripScaling;
		this.m_fCameraGripTimeScaling = fCameraGripTimeScaling;
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00002C1B File Offset: 0x00000E1B
	public void GetCameraParams(out CameraGripMode nCameraGripMode, out float fCameraGripScaling, out float fCameraGripTimeScaling)
	{
		nCameraGripMode = this.m_nCameraGripMode;
		fCameraGripScaling = this.m_fCameraGripScaling;
		fCameraGripTimeScaling = this.m_fCameraGripTimeScaling;
	}

	// Token: 0x0400002E RID: 46
	public float cameraFOV = 60f;

	// Token: 0x0400002F RID: 47
	[HideInInspector]
	public float orthographicSize = 5f;

	// Token: 0x04000030 RID: 48
	[HideInInspector]
	public bool isOrthographic;

	// Token: 0x04000031 RID: 49
	private CameraGripMode m_nCameraGripMode;

	// Token: 0x04000032 RID: 50
	private float m_fCameraGripScaling = 1f;

	// Token: 0x04000033 RID: 51
	private float m_fCameraGripTimeScaling = 1f;

	// Token: 0x04000034 RID: 52
	[InlineEditableScriptableObject]
	public FogSettings cameraFog;

	// Token: 0x04000035 RID: 53
	[InlineEditableScriptableObject]
	public TransitionSettings cameraTransition;

	// Token: 0x04000036 RID: 54
	private Transform m_hTransform;

	// Token: 0x04000037 RID: 55
	private RoomParent m_hRoomParent;
}
