using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class LevelConfig : MonoBehaviour
{
	// Token: 0x0600013B RID: 315 RVA: 0x0000BF94 File Offset: 0x0000A194
	private void Awake()
	{
		LevelConfig.Active.Init(this);
		this.m_hRoomParents = SGHelpers.GetSceneObjectsOfType<RoomParent>(base.gameObject.scene, true);
		for (int i = 0; i < this.m_hRoomParents.Count; i++)
		{
			RoomParent roomParent = this.m_hRoomParents[i];
			SpaceParent componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<SpaceParent>(roomParent.transform);
			this.m_hSpaceParentLookup.Add(roomParent, componentInParent);
		}
		SGFW.GameLogic.Init();
	}

	// Token: 0x0600013C RID: 316 RVA: 0x0000C004 File Offset: 0x0000A204
	private void OnDestroy()
	{
		LevelConfig.Active.OnDestroy();
	}

	// Token: 0x0600013D RID: 317 RVA: 0x0000C00C File Offset: 0x0000A20C
	public bool GetComputerItemSceneInteract(InventoryItem hItem, out Interact hInteractOut)
	{
		hInteractOut = null;
		if (hItem != null && hItem.IsComputerDisc())
		{
			int i = 0;
			int count = this.computerDiskToInteract.Count;
			while (i < count)
			{
				if (this.computerDiskToInteract[i].item == hItem)
				{
					hInteractOut = this.computerDiskToInteract[i].sceneInteract;
					if (hInteractOut != null && hInteractOut.gameObject.scene != base.gameObject.scene)
					{
						hInteractOut = null;
						Debug.LogErrorFormat("Invalid scene interact for item {0}, Interact {1} is not in same scene as level config", new object[] { hItem.itemName, hInteractOut.name });
					}
				}
				i++;
			}
		}
		return hInteractOut != null;
	}

	// Token: 0x04000241 RID: 577
	[InlineEditableScriptableObject]
	public GameplaySettings gameplaySettings;

	// Token: 0x04000242 RID: 578
	[InlineEditableScriptableObject]
	public LoreleiSettings loreleiSettings;

	// Token: 0x04000243 RID: 579
	[InlineEditableScriptableObject]
	public SGAudioSettings audioSettings;

	// Token: 0x04000244 RID: 580
	[HideInInspector]
	public InteractSharedSettings interactShared;

	// Token: 0x04000245 RID: 581
	[Header("Build Settings")]
	public bool enablePoserBaking;

	// Token: 0x04000246 RID: 582
	public bool useLocalization;

	// Token: 0x04000247 RID: 583
	[Header("Asset to scene lookups")]
	public List<LevelConfig.ItemToInteractLookup> computerDiskToInteract = new List<LevelConfig.ItemToInteractLookup>();

	// Token: 0x04000248 RID: 584
	private List<RoomParent> m_hRoomParents = new List<RoomParent>();

	// Token: 0x04000249 RID: 585
	private Dictionary<RoomParent, SpaceParent> m_hSpaceParentLookup = new Dictionary<RoomParent, SpaceParent>();

	// Token: 0x020001E6 RID: 486
	[Serializable]
	public class ItemToInteractLookup
	{
		// Token: 0x04001F80 RID: 8064
		public InventoryItem item;

		// Token: 0x04001F81 RID: 8065
		public Interact sceneInteract;
	}

	// Token: 0x020001E7 RID: 487
	public static class Active
	{
		// Token: 0x06001A38 RID: 6712 RVA: 0x000DE713 File Offset: 0x000DC913
		public static void Init(LevelConfig hInstance)
		{
			LevelConfig.Active.gameplaySettings = hInstance.gameplaySettings;
			LevelConfig.Active.loreleiSettings = hInstance.loreleiSettings;
			LevelConfig.Active.audioSettings = hInstance.audioSettings;
			LevelConfig.Active.interactShared = hInstance.interactShared;
			LevelConfig.Active.l_hInstance = hInstance;
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x000DE747 File Offset: 0x000DC947
		public static void OnDestroy()
		{
			LevelConfig.Active.gameplaySettings = null;
			LevelConfig.Active.loreleiSettings = null;
			LevelConfig.Active.audioSettings = null;
			LevelConfig.Active.interactShared = null;
			LevelConfig.Active.l_hInstance = null;
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x000DE767 File Offset: 0x000DC967
		public static bool IsValid()
		{
			return LevelConfig.Active.l_hInstance != null;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x000DE774 File Offset: 0x000DC974
		public static bool EnablePoserBaking()
		{
			return LevelConfig.Active.l_hInstance != null && LevelConfig.Active.l_hInstance.enablePoserBaking;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000DE78F File Offset: 0x000DC98F
		public static bool GetComputerItemSceneInteract(InventoryItem hItem, out Interact hInteractOut)
		{
			if (LevelConfig.Active.l_hInstance != null)
			{
				return LevelConfig.Active.l_hInstance.GetComputerItemSceneInteract(hItem, out hInteractOut);
			}
			hInteractOut = null;
			return false;
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x000DE7AF File Offset: 0x000DC9AF
		public static List<RoomParent> GetRoomParentList()
		{
			if (LevelConfig.Active.l_hInstance == null)
			{
				return LevelConfig.Active.l_hEmptyList;
			}
			return LevelConfig.Active.l_hInstance.m_hRoomParents;
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000DE7D0 File Offset: 0x000DC9D0
		public static RoomParent GetRoomParentByID(int nID)
		{
			List<RoomParent> roomParentList = LevelConfig.Active.GetRoomParentList();
			int i = 0;
			int count = roomParentList.Count;
			while (i < count)
			{
				if (roomParentList[i].GetRoomID() == nID)
				{
					return roomParentList[i];
				}
				i++;
			}
			return null;
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x000DE80E File Offset: 0x000DCA0E
		public static SpaceParent ResolveSpaceParentByID(int nRoomID)
		{
			return LevelConfig.Active.ResolveSpaceParent(LevelConfig.Active.GetRoomParentByID(nRoomID));
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x000DE81C File Offset: 0x000DCA1C
		public static SpaceParent ResolveSpaceParent(RoomParent hRoom)
		{
			if (LevelConfig.Active.l_hInstance == null || hRoom == null)
			{
				return null;
			}
			SpaceParent spaceParent;
			if (LevelConfig.Active.l_hInstance.m_hSpaceParentLookup.TryGetValue(hRoom, out spaceParent))
			{
				return spaceParent;
			}
			return null;
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x000DE858 File Offset: 0x000DCA58
		public static RoomParent GetRoomParentFromPlayPosition(Vector3 vPlayModePosition)
		{
			foreach (RoomParent roomParent in LevelConfig.Active.GetRoomParentList())
			{
				if (roomParent.GetPlayBounds().Contains(vPlayModePosition))
				{
					return roomParent;
				}
			}
			return null;
		}

		// Token: 0x04001F82 RID: 8066
		public static GameplaySettings gameplaySettings;

		// Token: 0x04001F83 RID: 8067
		public static LoreleiSettings loreleiSettings;

		// Token: 0x04001F84 RID: 8068
		public static SGAudioSettings audioSettings;

		// Token: 0x04001F85 RID: 8069
		public static InteractSharedSettings interactShared;

		// Token: 0x04001F86 RID: 8070
		private static LevelConfig l_hInstance;

		// Token: 0x04001F87 RID: 8071
		private static List<RoomParent> l_hEmptyList = new List<RoomParent>();
	}
}
