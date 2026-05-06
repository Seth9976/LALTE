using System;
using UnityEngine;

// Token: 0x020000F7 RID: 247
public class Elevator : MonoBehaviour
{
	// Token: 0x06000C00 RID: 3072 RVA: 0x00056750 File Offset: 0x00054950
	public void Init(int nFloorIndex, int nFloorTotalCount, ElevatorConfig hConfig)
	{
		if (Elevator.l_hReactHandler == null)
		{
			Elevator.l_hReactHandler = new ReactHandler();
			Elevator.l_hReactHandler.Init(false);
		}
		this.m_nFloorIndex = nFloorIndex;
		this.m_hRoomParent = base.GetComponentInParent<RoomParent>();
		if (this.cart != null)
		{
			this.m_vElevatorPos = this.cart.transform.localPosition;
			this.m_hCartInteract = this.cart.GetComponentInChildren<Interact>(true);
		}
		if (this.loreleiPosition != null)
		{
			this.m_vTeleportPos = this.loreleiPosition.position;
			this.m_qTeleportRot = this.loreleiPosition.rotation;
		}
		if (this.arrow != null)
		{
			this.m_fArrowInitialAngle = (float)((int)this.arrow.transform.localRotation.eulerAngles.z);
			if (this.m_fArrowInitialAngle > 180f)
			{
				this.m_fArrowInitialAngle -= 360f;
			}
			if (this.m_fArrowInitialAngle < -180f)
			{
				this.m_fArrowInitialAngle += 360f;
			}
			if (nFloorTotalCount > 1)
			{
				this.m_fArrowFloorIncrement = Mathf.Abs(this.m_fArrowInitialAngle) * 2f / (float)(nFloorTotalCount - 1);
			}
		}
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x00056888 File Offset: 0x00054A88
	public void OnReset(float fElevatorPos, float fDistanceBetweenFloors)
	{
		Elevator.l_hReactHandler.ClearAll();
		Elevator.l_bReactEventsFinished = true;
		this.SetWallCollider(true);
		this.UpdatePosition(fElevatorPos, fDistanceBetweenFloors);
		if (this.m_hCartInteract != null)
		{
			this.m_hCartInteract.transform.localPosition = Vector3.zero;
		}
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x000568D7 File Offset: 0x00054AD7
	public void SetWallCollider(bool bEnabled)
	{
		if (this.wallCollider != null)
		{
			this.wallCollider.enabled = bEnabled;
		}
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x000568F3 File Offset: 0x00054AF3
	public void TeleportLorelei()
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.GetLorelei().SetInitialTransform(this.m_vTeleportPos, this.m_qTeleportRot, false, false, false);
		levelLogic.ChangeLoreleiRoom(this.m_hRoomParent, true);
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x00056925 File Offset: 0x00054B25
	public RoomParent GetRoom()
	{
		return this.m_hRoomParent;
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0005692D File Offset: 0x00054B2D
	public int GetFloorIndex()
	{
		return this.m_nFloorIndex;
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x00056935 File Offset: 0x00054B35
	public static ReactHandler GetReactHandler()
	{
		return Elevator.l_hReactHandler;
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x0005693C File Offset: 0x00054B3C
	public static bool IsReactEventsFinished()
	{
		return Elevator.l_bReactEventsFinished;
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x00056943 File Offset: 0x00054B43
	public static void UpdateReactEvents(float fDeltaTime)
	{
		Elevator.l_bReactEventsFinished = Elevator.l_hReactHandler.UpdateEvents(fDeltaTime);
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00056958 File Offset: 0x00054B58
	public void UpdatePosition(float fElevatorPos, float fDistanceBetweenFloors)
	{
		float num = fElevatorPos - (float)this.m_nFloorIndex * fDistanceBetweenFloors;
		if (this.cart != null)
		{
			this.m_vElevatorPos.y = num;
			this.cart.transform.localPosition = this.m_vElevatorPos;
		}
		if (this.arrow != null)
		{
			float num2 = this.m_fArrowInitialAngle + fElevatorPos / fDistanceBetweenFloors * this.m_fArrowFloorIncrement;
			this.arrow.transform.localRotation = Quaternion.Euler(0f, 0f, num2);
		}
	}

	// Token: 0x04000CF8 RID: 3320
	public GameObject cart;

	// Token: 0x04000CF9 RID: 3321
	public GameObject arrow;

	// Token: 0x04000CFA RID: 3322
	public GameObject innerDoorLeft;

	// Token: 0x04000CFB RID: 3323
	public GameObject innerDoorRight;

	// Token: 0x04000CFC RID: 3324
	public GameObject shaftDoorLeft;

	// Token: 0x04000CFD RID: 3325
	public GameObject shaftDoorRight;

	// Token: 0x04000CFE RID: 3326
	public Collider wallCollider;

	// Token: 0x04000CFF RID: 3327
	public Transform loreleiPosition;

	// Token: 0x04000D00 RID: 3328
	private int m_nFloorIndex;

	// Token: 0x04000D01 RID: 3329
	private RoomParent m_hRoomParent;

	// Token: 0x04000D02 RID: 3330
	private Vector3 m_vElevatorPos = Vector3.zero;

	// Token: 0x04000D03 RID: 3331
	private Vector3 m_vTeleportPos = Vector3.zero;

	// Token: 0x04000D04 RID: 3332
	private Quaternion m_qTeleportRot = Quaternion.identity;

	// Token: 0x04000D05 RID: 3333
	private float m_fArrowInitialAngle;

	// Token: 0x04000D06 RID: 3334
	private float m_fArrowFloorIncrement;

	// Token: 0x04000D07 RID: 3335
	private Interact m_hCartInteract;

	// Token: 0x04000D08 RID: 3336
	private static bool l_bReactEventsFinished = true;

	// Token: 0x04000D09 RID: 3337
	private static ReactHandler l_hReactHandler = null;
}
