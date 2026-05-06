using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000110 RID: 272
public class PointConnectTest : RoomObjectBase
{
	// Token: 0x06000CE2 RID: 3298 RVA: 0x0005C14F File Offset: 0x0005A34F
	public override bool UsesVisibleFeature(RoomObjectBase.VisibleFeature nVisibleFeature)
	{
		return nVisibleFeature == RoomObjectBase.VisibleFeature.Update;
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x0005C155 File Offset: 0x0005A355
	public override bool WantRoomEnterExit()
	{
		return true;
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0005C158 File Offset: 0x0005A358
	public override void Init()
	{
		this.m_bInitialized = true;
		this.m_hActivePoints = new PointConnectTest.PointConnectTest_ActivePoints(this);
		this.m_hRoomParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(base.transform);
		this.m_hActivePoints.m_hLineMaterial = this.lineMaterial;
		this.m_hActivePoints.m_hUnconnectedPointMesh = this.unconnectedPointMesh;
		this.m_hActivePoints.m_hConnectedPointMesh = this.connectedPointMesh;
		this.m_hActivePoints.m_hCursorMesh = this.cursorMesh;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0005C1CD File Offset: 0x0005A3CD
	public PointConnectUI.ActivePointsData_Base GetPointData()
	{
		return this.m_hActivePoints;
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x0005C1D8 File Offset: 0x0005A3D8
	private void Activate()
	{
		if (this.m_hFuzzyUI == null)
		{
			this.m_hFuzzyUI = SGFW.GameLogic.LevelLogic.GetLevelUI();
		}
		if (this.m_hFuzzyUI != null)
		{
			this.m_hFuzzyUI.SetCurrentPointConnectUI(this.GetPointData());
		}
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0005C227 File Offset: 0x0005A427
	private void Deactivate()
	{
		if (this.m_hFuzzyUI != null)
		{
			this.m_hFuzzyUI.SetCurrentPointConnectUI(null);
		}
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x0005C244 File Offset: 0x0005A444
	private void OnEnable()
	{
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		if (!this.m_bInitialized || FuzzyGameState.l_bIsLoading || l_hLoreleiInstance == null)
		{
			return;
		}
		if (l_hLoreleiInstance.GetCurrentRoom() != this.m_hRoomParent)
		{
			return;
		}
		this.Activate();
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x0005C28A File Offset: 0x0005A48A
	private void OnDisable()
	{
		if (FuzzyGameState.l_bIsLoading)
		{
			return;
		}
		this.Deactivate();
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0005C29A File Offset: 0x0005A49A
	public override void OnEnterRoom()
	{
		if (base.gameObject.activeInHierarchy)
		{
			this.Activate();
		}
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0005C2AF File Offset: 0x0005A4AF
	public override void OnLeaveRoom()
	{
		if (FuzzyGameState.l_bIsLoading)
		{
			return;
		}
		if (base.gameObject.activeInHierarchy)
		{
			this.Deactivate();
		}
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0005C2CC File Offset: 0x0005A4CC
	private Vector3 GetPointWorldPos(int nIndex)
	{
		PointConnectTest.PointEntry pointEntry = this.points[nIndex];
		return ((pointEntry.transform != null) ? pointEntry.transform : base.transform).TransformPoint(pointEntry.offset);
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x0005C310 File Offset: 0x0005A510
	public override void VisibleUpdate(float fDeltaTime, Vector3 vLoreleiPlayRoomPosition)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		Transform transform = levelLogic.GetMainCamera().transform;
		Ray ray = new Ray(transform.position, transform.forward);
		int num = -1;
		List<int> connectedPoints = this.m_hActivePoints.GetConnectedPoints();
		if (connectedPoints.Count > 0)
		{
			num = connectedPoints[connectedPoints.Count - 1];
		}
		this.m_hActivePoints.m_bShowCursor = (this.m_hActivePoints.m_bShowLastPointToCursorLine = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLaserAimMode() == LaserAim.MODE.FIRSTPERSON);
		this.m_hActivePoints.m_vCursorWorldPos = transform.position + transform.forward * 50f;
		int i = 0;
		int count = this.points.Count;
		while (i < count)
		{
			if (num != i && !this.m_hActivePoints.ArePointsConnected(num, i))
			{
				Vector3 pointWorldPos = this.GetPointWorldPos(i);
				Bounds bounds = new Bounds(pointWorldPos, Vector3.one * this.pointHitSize);
				if (bounds.IntersectRay(ray))
				{
					if (this.pointConnectTransition != null)
					{
						levelLogic.SetGameViewTransition(this.pointConnectTransition, FuzzyTransition.TransitionType.Generic, 0f);
					}
					connectedPoints.Add(i);
					num = i;
				}
			}
			i++;
		}
	}

	// Token: 0x04000DFC RID: 3580
	public float pointSize = 64f;

	// Token: 0x04000DFD RID: 3581
	public float pointHitSize = 0.4f;

	// Token: 0x04000DFE RID: 3582
	public Material lineMaterial;

	// Token: 0x04000DFF RID: 3583
	public Mesh connectedPointMesh;

	// Token: 0x04000E00 RID: 3584
	public Mesh unconnectedPointMesh;

	// Token: 0x04000E01 RID: 3585
	public Mesh cursorMesh;

	// Token: 0x04000E02 RID: 3586
	public float cursorSize = 16f;

	// Token: 0x04000E03 RID: 3587
	public TransitionSettings pointConnectTransition;

	// Token: 0x04000E04 RID: 3588
	public List<PointConnectTest.PointEntry> points = new List<PointConnectTest.PointEntry>();

	// Token: 0x04000E05 RID: 3589
	private PointConnectTest.PointConnectTest_ActivePoints m_hActivePoints;

	// Token: 0x04000E06 RID: 3590
	private RoomParent m_hRoomParent;

	// Token: 0x04000E07 RID: 3591
	private FuzzyLogicUI m_hFuzzyUI;

	// Token: 0x04000E08 RID: 3592
	private bool m_bInitialized;

	// Token: 0x02000351 RID: 849
	[Serializable]
	public class PointEntry
	{
		// Token: 0x0400269A RID: 9882
		public Vector3 offset = Vector3.zero;

		// Token: 0x0400269B RID: 9883
		public Transform transform;
	}

	// Token: 0x02000352 RID: 850
	private class PointConnectTest_ActivePoints : PointConnectUI.ActivePointsData_Base
	{
		// Token: 0x06001DEC RID: 7660 RVA: 0x000EE010 File Offset: 0x000EC210
		public PointConnectTest_ActivePoints(PointConnectTest hParent)
		{
			this.m_hParent = hParent;
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x000EE01F File Offset: 0x000EC21F
		public override int GetNumPoints()
		{
			return this.m_hParent.points.Count;
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x000EE034 File Offset: 0x000EC234
		public override PointConnectUI.PointData GetPointData(int nIndex)
		{
			PointConnectTest.PointEntry pointEntry = this.m_hParent.points[nIndex];
			Transform transform = ((pointEntry.transform != null) ? pointEntry.transform : this.m_hParent.transform);
			return new PointConnectUI.PointData
			{
				m_fAlpha = 1f,
				m_fScale = this.m_hParent.pointSize,
				m_vPosition = transform.TransformPoint(pointEntry.offset)
			};
		}

		// Token: 0x0400269C RID: 9884
		private PointConnectTest m_hParent;
	}
}
