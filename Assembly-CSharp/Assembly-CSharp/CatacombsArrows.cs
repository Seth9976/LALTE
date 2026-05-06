using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C6 RID: 198
public class CatacombsArrows : RoomObjectBase
{
	// Token: 0x06000965 RID: 2405 RVA: 0x0004206C File Offset: 0x0004026C
	public override void Init()
	{
		this.m_fRuntimeTileSize = this.tileSize;
		RoomParent componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(base.transform);
		if (componentInParent != null)
		{
			this.m_fRuntimeTileSize *= componentInParent.transform.localScale.x;
		}
		this.m_vGridOriginWorld = base.transform.position;
		this.m_vGridOriginWorld.x = this.m_vGridOriginWorld.x - this.m_fRuntimeTileSize * 0.5f;
		this.m_vGridOriginWorld.z = this.m_vGridOriginWorld.z - this.m_fRuntimeTileSize * 0.5f;
		base.transform.rotation = Quaternion.identity;
		this.UpdateCenterPos(this.m_vGridOriginWorld);
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x0004211C File Offset: 0x0004031C
	private void UpdateCenterPos(Vector3 vReference)
	{
		Vector2Int vector2Int = new Vector2Int
		{
			x = Mathf.FloorToInt((vReference.x - this.m_vGridOriginWorld.x) / this.m_fRuntimeTileSize),
			y = Mathf.FloorToInt((vReference.z - this.m_vGridOriginWorld.z) / this.m_fRuntimeTileSize)
		};
		int i = 0;
		int count = this.tileRemapping.Count;
		while (i < count)
		{
			CatacombsArrows.TileRemap tileRemap = this.tileRemapping[i];
			if (tileRemap.source == vector2Int)
			{
				vector2Int = tileRemap.target;
				break;
			}
			i++;
		}
		this.m_vCenterPos.x = this.m_vGridOriginWorld.x + (float)vector2Int.x * this.m_fRuntimeTileSize;
		this.m_vCenterPos.y = vReference.y;
		this.m_vCenterPos.z = this.m_vGridOriginWorld.z + (float)vector2Int.y * this.m_fRuntimeTileSize;
		this.m_vCenterPos.x = this.m_vCenterPos.x + this.m_fRuntimeTileSize * 0.5f;
		this.m_vCenterPos.z = this.m_vCenterPos.z + this.m_fRuntimeTileSize * 0.5f;
		base.transform.position = this.m_vCenterPos;
		this.m_rayNorth.origin = this.m_vCenterPos + Vector3.up;
		this.m_raySouth.origin = this.m_vCenterPos + Vector3.up;
		this.m_rayWest.origin = this.m_vCenterPos + Vector3.up;
		this.m_rayEast.origin = this.m_vCenterPos + Vector3.up;
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x000422CC File Offset: 0x000404CC
	public override bool WantsCameraSnap()
	{
		return true;
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x000422CF File Offset: 0x000404CF
	public override void OnCameraSnap(bool bMiniView)
	{
		if (!bMiniView)
		{
			this.UpdateCenterPos(FuzzyGameState.LoreleiState.l_vPosition);
		}
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x000422DF File Offset: 0x000404DF
	public override bool UsesVisibleFeature(RoomObjectBase.VisibleFeature nVisibleFeature)
	{
		return nVisibleFeature == RoomObjectBase.VisibleFeature.Update;
	}

	// Token: 0x0600096A RID: 2410 RVA: 0x000422E8 File Offset: 0x000404E8
	public override void VisibleUpdate(float fDeltaTime, Vector3 vLoreleiPlayRoomPosition)
	{
		float num = this.m_fRuntimeTileSize * 0.5f;
		int value = this.raycastLayers.value;
		this.north.SetActive(!Physics.Raycast(this.m_rayNorth, num, value));
		this.south.SetActive(!Physics.Raycast(this.m_raySouth, num, value));
		this.west.SetActive(!Physics.Raycast(this.m_rayWest, num, value));
		this.east.SetActive(!Physics.Raycast(this.m_rayEast, num, value));
	}

	// Token: 0x04000A40 RID: 2624
	public GameObject north;

	// Token: 0x04000A41 RID: 2625
	public GameObject south;

	// Token: 0x04000A42 RID: 2626
	public GameObject west;

	// Token: 0x04000A43 RID: 2627
	public GameObject east;

	// Token: 0x04000A44 RID: 2628
	public LayerMask raycastLayers;

	// Token: 0x04000A45 RID: 2629
	public float tileSize = 4f;

	// Token: 0x04000A46 RID: 2630
	public List<CatacombsArrows.TileRemap> tileRemapping = new List<CatacombsArrows.TileRemap>();

	// Token: 0x04000A47 RID: 2631
	private Vector3 m_vGridOriginWorld;

	// Token: 0x04000A48 RID: 2632
	private Vector3 m_vCenterPos;

	// Token: 0x04000A49 RID: 2633
	private Ray m_rayNorth = new Ray(Vector3.zero, Vector3.forward);

	// Token: 0x04000A4A RID: 2634
	private Ray m_raySouth = new Ray(Vector3.zero, Vector3.back);

	// Token: 0x04000A4B RID: 2635
	private Ray m_rayWest = new Ray(Vector3.zero, Vector3.left);

	// Token: 0x04000A4C RID: 2636
	private Ray m_rayEast = new Ray(Vector3.zero, Vector3.right);

	// Token: 0x04000A4D RID: 2637
	private float m_fRuntimeTileSize;

	// Token: 0x020002CD RID: 717
	[Serializable]
	public struct TileRemap
	{
		// Token: 0x0400241B RID: 9243
		public Vector2Int source;

		// Token: 0x0400241C RID: 9244
		public Vector2Int target;
	}
}
