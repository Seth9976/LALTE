using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000D6 RID: 214
public class FuzzyMapLogic : MonoBehaviour
{
	// Token: 0x1700003E RID: 62
	// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00046EEB File Offset: 0x000450EB
	public static bool IsInitiated
	{
		get
		{
			return FuzzyMapLogic.l_hInstance != null;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00046EF8 File Offset: 0x000450F8
	public static FuzzyMapLogic Instance
	{
		get
		{
			return FuzzyMapLogic.l_hInstance;
		}
	}

	// Token: 0x06000A4A RID: 2634 RVA: 0x00046EFF File Offset: 0x000450FF
	public static bool GetInstance(out FuzzyMapLogic hInstance)
	{
		hInstance = FuzzyMapLogic.l_hInstance;
		return hInstance != null;
	}

	// Token: 0x06000A4B RID: 2635 RVA: 0x00046F10 File Offset: 0x00045110
	public bool GetIconSpriteIndexOverride(string sIconName, out int nIndex)
	{
		return this.m_hIconSpriteIndexOverride.TryGetValue(sIconName, out nIndex);
	}

	// Token: 0x06000A4C RID: 2636 RVA: 0x00046F1F File Offset: 0x0004511F
	public void SetIconSpriteIndexOverride(string sIconName, int nIndex)
	{
		this.m_hIconSpriteIndexOverride[sIconName] = nIndex;
	}

	// Token: 0x06000A4D RID: 2637 RVA: 0x00046F30 File Offset: 0x00045130
	public void Init(List<RoomParent> hRoomParents)
	{
		FuzzyMapLogic.l_hInstance = this;
		this.m_hPrefabToGuidLookup.Clear();
		this.m_hPrefabToMapZones.Clear();
		int i = 0;
		int count = hRoomParents.Count;
		while (i < count)
		{
			RoomParent roomParent = hRoomParents[i];
			GameObject gameObject;
			string text;
			if (roomParent.mapLink.GetLogicLookupInfo(out gameObject, out text))
			{
				Dictionary<string, RoomParent> dictionary;
				if (!this.m_hPrefabToGuidLookup.TryGetValue(gameObject, out dictionary))
				{
					dictionary = (this.m_hPrefabToGuidLookup[gameObject] = new Dictionary<string, RoomParent>());
				}
				dictionary[text] = roomParent;
			}
			int j = 0;
			int count2 = roomParent.mapZones.Count;
			while (j < count2)
			{
				RoomParent.MapZone mapZone = roomParent.mapZones[j];
				GameObject gameObject2;
				string text2;
				if (mapZone.mapRoom.GetLogicLookupInfo(out gameObject2, out text2))
				{
					Dictionary<string, RoomParent> dictionary2;
					if (!this.m_hPrefabToGuidLookup.TryGetValue(gameObject2, out dictionary2))
					{
						dictionary2 = (this.m_hPrefabToGuidLookup[gameObject2] = new Dictionary<string, RoomParent>());
					}
					List<RoomParent.MapZone> list;
					if (!this.m_hPrefabToMapZones.TryGetValue(gameObject2, out list))
					{
						list = (this.m_hPrefabToMapZones[gameObject2] = new List<RoomParent.MapZone>());
					}
					list.Add(mapZone);
					dictionary2[text2] = roomParent;
				}
				j++;
			}
			i++;
		}
	}

	// Token: 0x06000A4E RID: 2638 RVA: 0x00047060 File Offset: 0x00045260
	public bool HasVisitedMapRoom(FuzzyMap hMap, string sGUID)
	{
		List<RoomParent.MapZone> list;
		if (this.m_hPrefabToMapZones.TryGetValue(hMap.gameObject, out list))
		{
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				RoomParent.MapZone mapZone = list[i];
				if (mapZone.mapRoom.roomGuid == sGUID)
				{
					return mapZone.m_bVisited;
				}
				i++;
			}
		}
		RoomParent roomParent;
		if (this.GetRoomParentFromGUID(hMap, sGUID, out roomParent))
		{
			return roomParent.HasVisitedRoom();
		}
		GameObject gameObject = hMap.gameObject;
		int j = 0;
		int count2 = this.vistedRoomByInteracts.Count;
		while (j < count2)
		{
			FuzzyMapLogic.VisitedRoomByInteract visitedRoomByInteract = this.vistedRoomByInteracts[j];
			if (visitedRoomByInteract.visitedInteract != null && visitedRoomByInteract.mapLink.mapPrefab == gameObject && sGUID == visitedRoomByInteract.mapLink.roomGuid)
			{
				return visitedRoomByInteract.visitedInteract.HasBeenShown();
			}
			j++;
		}
		return false;
	}

	// Token: 0x06000A4F RID: 2639 RVA: 0x00047148 File Offset: 0x00045348
	public bool GetRoomParentFromGUID(FuzzyMap hMap, string sGUID, out RoomParent hRoomParentResult)
	{
		hRoomParentResult = null;
		Dictionary<string, RoomParent> dictionary;
		if (this.m_hPrefabToGuidLookup.TryGetValue(hMap.gameObject, out dictionary))
		{
			dictionary.TryGetValue(sGUID, out hRoomParentResult);
		}
		return hRoomParentResult;
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x00047180 File Offset: 0x00045380
	public bool GetMapRoomFromRoomParent(RoomParent hRoomParent, Vector3 vLoreleiPosition, out FuzzyMap hMap, out FuzzyMap.Room hRoom)
	{
		hMap = null;
		hRoom = null;
		if (hRoomParent == null)
		{
			return false;
		}
		if (hRoomParent.useMapLinkFromRoom != null)
		{
			hRoomParent = hRoomParent.useMapLinkFromRoom;
		}
		if (hRoomParent.mapZones.Count > 0)
		{
			Vector3 vector = hRoomParent.transform.InverseTransformPoint(vLoreleiPosition);
			int i = 0;
			int count = hRoomParent.mapZones.Count;
			while (i < count)
			{
				RoomParent.MapZone mapZone = hRoomParent.mapZones[i];
				FuzzyMap fuzzyMap;
				FuzzyMap.Room room;
				if (mapZone.bounds.Contains(vector) && mapZone.mapRoom.GetMapAndRoomInstance(out fuzzyMap, out room))
				{
					hMap = fuzzyMap;
					hRoom = room;
					return true;
				}
				i++;
			}
		}
		return !(hRoomParent.mapLink.mapPrefab == null) && hRoomParent.mapLink.GetMapAndRoomInstance(out hMap, out hRoom);
	}

	// Token: 0x06000A51 RID: 2641 RVA: 0x00047242 File Offset: 0x00045442
	public bool AllowShowCurrentRoom()
	{
		return (!OCU3EndingLogic.IsInitiated || !OCU3EndingLogic.Instance.IsRunning()) && !InteractHandler.Instance.HasFlag("MIRRORMODE");
	}

	// Token: 0x06000A52 RID: 2642 RVA: 0x00047270 File Offset: 0x00045470
	public void OnShowMap(FuzzyMap hMap)
	{
		this.m_fTime = 0f;
		this.m_fCursorTime = 0f;
		this.m_hActiveMap = hMap;
		this.mapElement.SetVisible(true);
		this.mapElement.OnShowMap(hMap);
		this.m_vCursorPos = this.mapElement.config.cursorDefaultPosition;
		this.m_nSelected = -1;
		this.m_fHoveredTime = 0f;
		this.m_hCurrentRoom = null;
		int i = 0;
		int count = this.m_hActiveMap.rooms.Count;
		while (i < count)
		{
			this.m_hActiveMap.rooms[i].m_fHighlightTimer = 0f;
			i++;
		}
		FuzzyMap fuzzyMap;
		FuzzyMap.Room room;
		if (this.AllowShowCurrentRoom() && this.GetMapRoomFromRoomParent(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom, FuzzyGameState.LoreleiState.l_vPosition, out fuzzyMap, out room) && fuzzyMap == hMap)
		{
			this.m_hCurrentRoom = room;
		}
	}

	// Token: 0x06000A53 RID: 2643 RVA: 0x0004734C File Offset: 0x0004554C
	public bool OnUpdate(float fDeltaTime, bool bInteractButton)
	{
		this.m_fTime += fDeltaTime;
		float num = SGFW.GameInput.GetAxis("HInput_MOVE", false) * this.mapElement.config.cursorPixelsPerSecond * fDeltaTime;
		float num2 = -SGFW.GameInput.GetAxis("VInput_MOVE", false) * this.mapElement.config.cursorPixelsPerSecond * fDeltaTime;
		this.m_fCursorTime += fDeltaTime;
		if (this.mapElement.config.cursor.animationTime > 0f)
		{
			if (num == 0f && num2 == 0f)
			{
				this.m_fCursorTime = Mathf.Repeat(this.m_fCursorTime, this.mapElement.config.cursor.animationTime);
			}
			else
			{
				this.m_fCursorTime = Mathf.Min(this.m_fCursorTime, this.mapElement.config.cursor.animationTime);
			}
		}
		this.m_vCursorPos.x = Mathf.Clamp(this.m_vCursorPos.x + num, 146f, (float)(1800 - this.mapElement.config.cursor.texture.width));
		this.m_vCursorPos.y = Mathf.Clamp(this.m_vCursorPos.y + num2, 0f, (float)(1080 - (this.mapElement.config.cursor.texture.height + 20)));
		int num3 = -1;
		int i = 0;
		int count = this.m_hActiveMap.rooms.Count;
		while (i < count)
		{
			FuzzyMap.Room room = this.m_hActiveMap.rooms[i];
			if (num3 == -1 && room.CheckIntersection(this.m_vCursorPos))
			{
				room.m_fHighlightTimer += fDeltaTime;
				num3 = i;
			}
			else
			{
				room.m_fHighlightTimer -= fDeltaTime;
			}
			room.m_fHighlightTimer = Mathf.Clamp(room.m_fHighlightTimer, 0f, this.mapElement.config.hoverTransitionTime);
			i++;
		}
		if (this.m_nSelected != num3)
		{
			this.m_fHoveredTime -= fDeltaTime;
			if (this.m_fHoveredTime < 0f)
			{
				this.m_nSelected = num3;
			}
		}
		else if (this.m_nSelected >= 0)
		{
			this.m_fHoveredTime += fDeltaTime;
		}
		this.m_fHoveredTime = Mathf.Clamp(this.m_fHoveredTime, 0f, this.mapElement.config.roomNameFadeCurveTime);
		return !bInteractButton;
	}

	// Token: 0x06000A54 RID: 2644 RVA: 0x000475C5 File Offset: 0x000457C5
	public float GetHoveredRoomAlpha()
	{
		return this.mapElement.config.roomNameFadeCurve.ExtEvaluateNormalized(this.mapElement.config.roomNameFadeCurveTime, this.m_fHoveredTime);
	}

	// Token: 0x06000A55 RID: 2645 RVA: 0x000475F2 File Offset: 0x000457F2
	public void CloseMap()
	{
		this.mapElement.SetVisible(false);
		this.m_hActiveMap = null;
	}

	// Token: 0x06000A56 RID: 2646 RVA: 0x00047607 File Offset: 0x00045807
	public Vector3 GetCursorPos()
	{
		return this.m_vCursorPos;
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x0004760F File Offset: 0x0004580F
	public FuzzyMap.Room GetCurrentRoom()
	{
		return this.m_hCurrentRoom;
	}

	// Token: 0x06000A58 RID: 2648 RVA: 0x00047617 File Offset: 0x00045817
	private void OnDestroy()
	{
		FuzzyMapLogic.l_hInstance = null;
	}

	// Token: 0x06000A59 RID: 2649 RVA: 0x0004761F File Offset: 0x0004581F
	public void OnReset()
	{
		this.mapElement.SetVisible(false);
	}

	// Token: 0x06000A5A RID: 2650 RVA: 0x00047630 File Offset: 0x00045830
	public bool GetHoveredRoomName(out string sName)
	{
		sName = string.Empty;
		if (this.m_hActiveMap != null && this.m_nSelected >= 0 && this.m_nSelected < this.m_hActiveMap.rooms.Count)
		{
			FuzzyMap.Room room = this.m_hActiveMap.rooms[this.m_nSelected];
			RoomParent roomParent;
			if (this.GetRoomParentFromGUID(this.m_hActiveMap, room.guid, out roomParent))
			{
				sName = roomParent.GetRoomNameStatus();
			}
			else if (!string.IsNullOrEmpty(room.uiMapNameTag))
			{
				sName = room.uiMapNameTag;
			}
		}
		return !string.IsNullOrEmpty(sName);
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x000476C9 File Offset: 0x000458C9
	public float GetTime()
	{
		return this.m_fTime;
	}

	// Token: 0x06000A5C RID: 2652 RVA: 0x000476D1 File Offset: 0x000458D1
	public float GetCursorTime()
	{
		return this.m_fCursorTime;
	}

	// Token: 0x04000B00 RID: 2816
	public UIElement_Map mapElement;

	// Token: 0x04000B01 RID: 2817
	public List<FuzzyMapLogic.VisitedRoomByInteract> vistedRoomByInteracts = new List<FuzzyMapLogic.VisitedRoomByInteract>();

	// Token: 0x04000B02 RID: 2818
	private FuzzyMap m_hActiveMap;

	// Token: 0x04000B03 RID: 2819
	private Vector3 m_vCursorPos;

	// Token: 0x04000B04 RID: 2820
	private FuzzyMap.Room m_hCurrentRoom;

	// Token: 0x04000B05 RID: 2821
	private float m_fTime;

	// Token: 0x04000B06 RID: 2822
	private float m_fCursorTime;

	// Token: 0x04000B07 RID: 2823
	private int m_nSelected = -1;

	// Token: 0x04000B08 RID: 2824
	private float m_fHoveredTime;

	// Token: 0x04000B09 RID: 2825
	private Dictionary<GameObject, Dictionary<string, RoomParent>> m_hPrefabToGuidLookup = new Dictionary<GameObject, Dictionary<string, RoomParent>>();

	// Token: 0x04000B0A RID: 2826
	private Dictionary<GameObject, List<RoomParent.MapZone>> m_hPrefabToMapZones = new Dictionary<GameObject, List<RoomParent.MapZone>>();

	// Token: 0x04000B0B RID: 2827
	private Dictionary<string, int> m_hIconSpriteIndexOverride = new Dictionary<string, int>();

	// Token: 0x04000B0C RID: 2828
	private static FuzzyMapLogic l_hInstance;

	// Token: 0x020002DF RID: 735
	[Serializable]
	public class VisitedRoomByInteract
	{
		// Token: 0x04002461 RID: 9313
		public Interact visitedInteract;

		// Token: 0x04002462 RID: 9314
		public FuzzyMap.MapRoomReference mapLink;
	}
}
