using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000090 RID: 144
[DisallowMultipleComponent]
public class RoomCulling : MonoBehaviour
{
	// Token: 0x060006A5 RID: 1701 RVA: 0x0002B890 File Offset: 0x00029A90
	public void Init()
	{
		this.m_hParentCameraZone = base.GetComponent<RoomCameraZone>();
		if (this.m_hParentCameraZone != null)
		{
			for (int i = 0; i < this.zoneCullingObjects.Count; i++)
			{
				if (this.zoneCullingObjects[i] != null)
				{
					this.m_hZoneCullingObjects.Add(this.zoneCullingObjects[i]);
				}
			}
			return;
		}
		RoomParent componentInParent_IncludeSelf = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent_IncludeSelf<RoomParent>(base.transform);
		if (componentInParent_IncludeSelf != null)
		{
			string name = componentInParent_IncludeSelf.name;
			if (name == "HotelFront" || name == "Forest")
			{
				this.m_bUseForceRenderingOff = true;
			}
		}
		this.GetRenderersInHierarchy(ref this.m_hRenderersInHierarchy);
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0002B942 File Offset: 0x00029B42
	public void OnReset()
	{
		this.OnLeaveCameraZone();
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0002B94C File Offset: 0x00029B4C
	public void GetRenderersInHierarchy(ref List<Renderer> hRenderersInHierarchy)
	{
		hRenderersInHierarchy.Clear();
		SGHelpers.SharedLists.l_hRendererList.Clear();
		base.GetComponentsInChildren<Renderer>(true, SGHelpers.SharedLists.l_hRendererList);
		int i = 0;
		int count = SGHelpers.SharedLists.l_hRendererList.Count;
		while (i < count)
		{
			Renderer renderer = SGHelpers.SharedLists.l_hRendererList[i];
			if (renderer.enabled && !(renderer.GetComponentInParent<NPC>(true) != null) && !(renderer.GetComponentInParent<Poser>(true) != null) && !(renderer.GetComponentInParent<CharacterVisualMode>(true) != null) && !(renderer.GetComponentInParent<RoomCameraZone>(true) != null))
			{
				hRenderersInHierarchy.Add(renderer);
			}
			i++;
		}
		SGHelpers.SharedLists.l_hRendererList.Clear();
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0002B9F0 File Offset: 0x00029BF0
	public void ApplyCulling(bool bVisible)
	{
		if (this.m_bUseForceRenderingOff)
		{
			bool flag = !bVisible;
			int i = 0;
			int count = this.m_hRenderersInHierarchy.Count;
			while (i < count)
			{
				Renderer renderer = this.m_hRenderersInHierarchy[i];
				if (renderer != null)
				{
					renderer.forceRenderingOff = flag;
				}
				i++;
			}
			return;
		}
		int j = 0;
		int count2 = this.m_hRenderersInHierarchy.Count;
		while (j < count2)
		{
			Renderer renderer2 = this.m_hRenderersInHierarchy[j];
			if (renderer2 != null)
			{
				renderer2.enabled = bVisible;
			}
			j++;
		}
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0002BA80 File Offset: 0x00029C80
	private void SetZoneCullingObjectsActive(bool bActive)
	{
		for (int i = 0; i < this.m_hZoneCullingObjects.Count; i++)
		{
			this.m_hZoneCullingObjects[i].SetActive(bActive);
		}
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0002BAB5 File Offset: 0x00029CB5
	public void OnLeaveCameraZone()
	{
		this.SetZoneCullingObjectsActive(this.zoneCulling == RoomCulling.ZoneCulling.DeactivateInZone);
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0002BAC6 File Offset: 0x00029CC6
	public void OnEnterCameraZone()
	{
		this.SetZoneCullingObjectsActive(this.zoneCulling == RoomCulling.ZoneCulling.ActivateInZone);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0002BAD7 File Offset: 0x00029CD7
	private void OnDisable()
	{
		if (this.m_hParentCameraZone != null && LevelConfig.Active.gameplaySettings != null && LevelConfig.Active.gameplaySettings.useRoomCulling)
		{
			this.OnLeaveCameraZone();
		}
	}

	// Token: 0x040007A9 RID: 1961
	public RoomCulling.ZoneCulling zoneCulling;

	// Token: 0x040007AA RID: 1962
	public List<GameObject> zoneCullingObjects = new List<GameObject>();

	// Token: 0x040007AB RID: 1963
	private RoomCameraZone m_hParentCameraZone;

	// Token: 0x040007AC RID: 1964
	public List<GameObject> m_hZoneCullingObjects = new List<GameObject>();

	// Token: 0x040007AD RID: 1965
	private List<Renderer> m_hRenderersInHierarchy = new List<Renderer>();

	// Token: 0x040007AE RID: 1966
	private bool m_bUseForceRenderingOff;

	// Token: 0x02000292 RID: 658
	public enum ZoneCulling
	{
		// Token: 0x040022F4 RID: 8948
		ActivateInZone,
		// Token: 0x040022F5 RID: 8949
		DeactivateInZone
	}
}
