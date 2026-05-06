using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200015A RID: 346
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class RoomParent : MonoBehaviour
{
	// Token: 0x060010A7 RID: 4263 RVA: 0x000886E0 File Offset: 0x000868E0
	private RoomParent.MapZone FindMapZone(string sPrefabLocTag, string sRoomGUID)
	{
		int i = 0;
		int count = this.mapZones.Count;
		while (i < count)
		{
			RoomParent.MapZone mapZone = this.mapZones[i];
			FuzzyMap fuzzyMap;
			if (mapZone.mapRoom.IsValid() && mapZone.mapRoom.roomGuid == sRoomGUID && mapZone.mapRoom.mapPrefab.TryGetComponent<FuzzyMap>(out fuzzyMap) && fuzzyMap.localizationTag == sPrefabLocTag)
			{
				return mapZone;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x00088758 File Offset: 0x00086958
	public void LoadState(SaveHandler.SAVESLOT hLoadData, float fGameTime)
	{
		RoomParent.ROOMPARENTSTATE roomparentstate;
		if (hLoadData.TryGetObjectState<RoomParent.ROOMPARENTSTATE>(this, out roomparentstate))
		{
			this.m_bHasVisitedRoom = roomparentstate.bHasVisitedRoom;
			this.m_bHasConsumedOnFirstEnterTransition = roomparentstate.bHasConsumedOnFirstEnterTransition;
			int i = 0;
			int count = roomparentstate.hConsumableCameraZones.Count;
			while (i < count)
			{
				RoomParent.ROOMPARENTSTATE.ConsumableCameraZone consumableCameraZone = roomparentstate.hConsumableCameraZones[i];
				consumableCameraZone.hCameraZone.SetConsumed(consumableCameraZone.bConsumed);
				i++;
			}
			int j = 0;
			int count2 = roomparentstate.hConsumableCameraModifiers.Count;
			while (j < count2)
			{
				RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier consumableCameraModifier = roomparentstate.hConsumableCameraModifiers[j];
				consumableCameraModifier.hCameraModifier.SetConsumed(consumableCameraModifier.bConsumed);
				j++;
			}
			int k = 0;
			int count3 = roomparentstate.hVisitedMapZones.Count;
			while (k < count3)
			{
				RoomParent.ROOMPARENTSTATE.VisitedMapZone visitedMapZone = roomparentstate.hVisitedMapZones[k];
				RoomParent.MapZone mapZone = this.FindMapZone(visitedMapZone.m_sPrefabLocTag, visitedMapZone.m_sGUID);
				if (mapZone != null)
				{
					mapZone.m_bVisited = true;
				}
				k++;
			}
		}
		int l = 0;
		int count4 = this.m_hPuzzleViewsInRoom.Count;
		while (l < count4)
		{
			this.m_hPuzzleViewsInRoom[l].LoadState(hLoadData);
			l++;
		}
		int m = 0;
		int count5 = this.m_hRoomAudioInRoom.Count;
		while (m < count5)
		{
			this.m_hRoomAudioInRoom[m].LoadState(hLoadData);
			m++;
		}
		this.m_hRoomObjects.LoadState(hLoadData);
		this.ApplyMoveOnBeats(fGameTime);
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x000888C8 File Offset: 0x00086AC8
	private void ApplyMoveOnBeats(float fGameTime)
	{
		int i = 0;
		int count = this.m_hMoveOnBeatsInRoom.Count;
		while (i < count)
		{
			MoveOnBeat moveOnBeat = this.m_hMoveOnBeatsInRoom[i];
			moveOnBeat.ApplyTransform(fGameTime);
			if (moveOnBeat.m_nExternalDataIndex >= 0)
			{
				moveOnBeat.StoreAdditiveRotation(ref this.m_hCameraFacingJob.m_hAdditiveRotationsArray, moveOnBeat.m_nExternalDataIndex);
			}
			i++;
		}
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x00088924 File Offset: 0x00086B24
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		RoomParent.ROOMPARENTSTATE roomparentstate = new RoomParent.ROOMPARENTSTATE();
		roomparentstate.bHasVisitedRoom = this.m_bHasVisitedRoom;
		roomparentstate.bHasConsumedOnFirstEnterTransition = this.m_bHasConsumedOnFirstEnterTransition;
		hSaveData.hObjectStates.Add(this, roomparentstate);
		int i = 0;
		int count = this.m_hAllRoomCameraZones.Count;
		while (i < count)
		{
			RoomCameraZone roomCameraZone = this.m_hAllRoomCameraZones[i];
			if (roomCameraZone.consumeOnLeave)
			{
				RoomParent.ROOMPARENTSTATE.ConsumableCameraZone consumableCameraZone = default(RoomParent.ROOMPARENTSTATE.ConsumableCameraZone);
				consumableCameraZone.hCameraZone = roomCameraZone;
				consumableCameraZone.bConsumed = roomCameraZone.IsConsumed();
				roomparentstate.hConsumableCameraZones.Add(consumableCameraZone);
			}
			i++;
		}
		int j = 0;
		int count2 = this.m_hAllRoomCameraModifiers.Count;
		while (j < count2)
		{
			RoomCameraModifier roomCameraModifier = this.m_hAllRoomCameraModifiers[j];
			if (roomCameraModifier.timeInZoneOnce)
			{
				RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier consumableCameraModifier = default(RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier);
				consumableCameraModifier.hCameraModifier = roomCameraModifier;
				consumableCameraModifier.bConsumed = roomCameraModifier.GetConsumedForSave();
				roomparentstate.hConsumableCameraModifiers.Add(consumableCameraModifier);
			}
			j++;
		}
		int k = 0;
		int count3 = this.mapZones.Count;
		while (k < count3)
		{
			RoomParent.MapZone mapZone = this.mapZones[k];
			if (mapZone.m_bVisited && mapZone.mapRoom.IsValid())
			{
				RoomParent.ROOMPARENTSTATE.VisitedMapZone visitedMapZone = default(RoomParent.ROOMPARENTSTATE.VisitedMapZone);
				visitedMapZone.m_sPrefabLocTag = mapZone.mapRoom.mapPrefab.GetComponent<FuzzyMap>().localizationTag;
				visitedMapZone.m_sGUID = mapZone.mapRoom.roomGuid;
				roomparentstate.hVisitedMapZones.Add(visitedMapZone);
			}
			k++;
		}
		int l = 0;
		int count4 = this.m_hPuzzleViewsInRoom.Count;
		while (l < count4)
		{
			this.m_hPuzzleViewsInRoom[l].SaveState(hSaveData);
			l++;
		}
		int m = 0;
		int count5 = this.m_hRoomAudioInRoom.Count;
		while (m < count5)
		{
			this.m_hRoomAudioInRoom[m].SaveState(hSaveData);
			m++;
		}
		this.m_hRoomObjects.SaveState(hSaveData);
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00088B0C File Offset: 0x00086D0C
	public static Vector3 RemapPositionBetweenSpaces(Vector3 vPlayPos, RoomParent hFrom, RoomParent hTo)
	{
		Vector3 vector = hFrom.ConvertPlayPosToEditPos(vPlayPos);
		return hTo.ConvertEditPosToPlayPos(vector);
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00088B28 File Offset: 0x00086D28
	public static RoomParent ResolveRoomParent(Transform hTransform)
	{
		if (hTransform == null)
		{
			return null;
		}
		RoomParent roomParent;
		if (RoomParent.l_hRoomParentCache.TryGetValue(hTransform, out roomParent))
		{
			return roomParent;
		}
		RoomParent componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(hTransform);
		if (componentInParent != null)
		{
			RoomParent.l_hRoomParentCache.Add(hTransform, componentInParent);
		}
		return componentInParent;
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x00088B6E File Offset: 0x00086D6E
	public static void SetRoomParentResolve(Transform hTransform, RoomParent hRoomParent)
	{
		if (hTransform == null || hRoomParent == null)
		{
			return;
		}
		RoomParent.l_hRoomParentCache[hTransform] = hRoomParent;
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00088B8F File Offset: 0x00086D8F
	public static void OnUnload()
	{
		RoomParent.l_hRoomParentCache.Clear();
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x00088B9B File Offset: 0x00086D9B
	public MaterialProperties GetDefaultMaterialProperties(RendererMaterialProperties.FallbackProperties nProperty)
	{
		switch (nProperty)
		{
		case RendererMaterialProperties.FallbackProperties.RoomParentDefaultA:
			return this.defaultMaterialPropertiesA;
		case RendererMaterialProperties.FallbackProperties.RoomParentDefaultB:
			return this.defaultMaterialPropertiesB;
		case RendererMaterialProperties.FallbackProperties.RoomParentDefaultC:
			return this.defaultMaterialPropertiesC;
		case RendererMaterialProperties.FallbackProperties.RoomParentDefaultD:
			return this.defaultMaterialPropertiesD;
		default:
			return null;
		}
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x00088BD2 File Offset: 0x00086DD2
	public bool HasMiniViewScreens()
	{
		return this.m_hMiniViewScreens.Count > 0;
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x00088BE2 File Offset: 0x00086DE2
	public List<MiniViewScreen> GetMiniViewScreens()
	{
		return this.m_hMiniViewScreens;
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x00088BEC File Offset: 0x00086DEC
	public void GetRoomParentBounds(List<Bounds> hBounds)
	{
		hBounds.Clear();
		int i = 0;
		int count = this.editBounds.Count;
		while (i < count)
		{
			hBounds.Add(this.editBounds[i]);
			i++;
		}
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x00088C2C File Offset: 0x00086E2C
	public static void ProcessAdjacentRooms(List<RoomParent> hRoomParentsInScene)
	{
		int i = 0;
		int count = hRoomParentsInScene.Count;
		while (i < count)
		{
			hRoomParentsInScene[i].adjacentRooms.Clear();
			i++;
		}
		int j = 0;
		int count2 = hRoomParentsInScene.Count;
		while (j < count2)
		{
			RoomParent roomParent = hRoomParentsInScene[j];
			int k = 0;
			int count3 = hRoomParentsInScene.Count;
			while (k < count3)
			{
				RoomParent roomParent2 = hRoomParentsInScene[k];
				if (!(roomParent2 == roomParent) && roomParent.cullingBounds.Intersects(roomParent2.cullingBounds))
				{
					roomParent.adjacentRooms.AddUnique(roomParent2);
				}
				k++;
			}
			j++;
		}
		int l = 0;
		int count4 = hRoomParentsInScene.Count;
		while (l < count4)
		{
			hRoomParentsInScene[l].ProcessMiniViewAdjacentRooms();
			l++;
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x00088CF4 File Offset: 0x00086EF4
	public void ProcessMiniViewAdjacentRooms()
	{
		foreach (MiniViewScreen miniViewScreen in base.GetComponentsInChildren<MiniViewScreen>(true))
		{
			MiniViewScreen.MiniViewType miniViewType = miniViewScreen.miniViewType;
			if (miniViewType != MiniViewScreen.MiniViewType.Cutscene)
			{
				if (miniViewType == MiniViewScreen.MiniViewType.SpecifiedCameraZone)
				{
					RoomParent roomParent = null;
					if (miniViewScreen.specifiedCameraZone != null)
					{
						roomParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(miniViewScreen.specifiedCameraZone.transform);
					}
					if (roomParent != null)
					{
						this.adjacentRooms.AddUnique(roomParent);
						for (int j = 0; j < roomParent.adjacentRooms.Count; j++)
						{
							this.adjacentRooms.AddUnique(roomParent.adjacentRooms[j]);
						}
					}
				}
			}
			else
			{
				RoomParent roomParent2 = null;
				if (miniViewScreen.cutsceneParentTransform != null)
				{
					roomParent2 = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(miniViewScreen.cutsceneParentTransform);
				}
				if (roomParent2 != null)
				{
					this.adjacentRooms.AddUnique(roomParent2);
					for (int k = 0; k < roomParent2.adjacentRooms.Count; k++)
					{
						this.adjacentRooms.AddUnique(roomParent2.adjacentRooms[k]);
					}
				}
			}
		}
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x00088E14 File Offset: 0x00087014
	public void SetRoomVisited(bool bValue)
	{
		if (this.m_bHasVisitedRoom != bValue)
		{
			if (bValue && !this.m_bHasVisitedRoom && !string.IsNullOrEmpty(this.historyText))
			{
				InteractHandler.Instance.External_AddPersonalHistory(this.historyText, null, false);
			}
			this.m_bHasVisitedRoom = bValue;
			if (this.OnRoomVisitedStateChange != null)
			{
				this.OnRoomVisitedStateChange(this, this.m_bHasVisitedRoom);
			}
		}
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x00088E75 File Offset: 0x00087075
	public bool HasVisitedRoom()
	{
		return this.m_bHasVisitedRoom;
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00088E80 File Offset: 0x00087080
	public static int SnapSorter(RoomCameraZone a, RoomCameraZone b)
	{
		Vector3 size = a.size;
		Vector3 size2 = b.size;
		size.y = (size2.y = 0f);
		float num = size.magnitude - size2.magnitude;
		if (num > 0f)
		{
			return -1;
		}
		if (num < 0f)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x00088ED8 File Offset: 0x000870D8
	public void InitRoomAudio()
	{
		base.GetComponentsInChildren<RoomAudio>(true, this.m_hRoomAudioInRoom);
		for (int i = 0; i < this.m_hRoomAudioInRoom.Count; i++)
		{
			this.m_hRoomAudioInRoom[i].Init(this, this.playPosition);
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x00088F20 File Offset: 0x00087120
	public void InitSubTrackModifiers()
	{
		base.GetComponentsInChildren<SubTrackModifier>(true, this.m_hSubTrackModifiersInRoom);
		for (int i = 0; i < this.m_hSubTrackModifiersInRoom.Count; i++)
		{
			this.m_hSubTrackModifiersInRoom[i].Init(this);
		}
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x00088F64 File Offset: 0x00087164
	private static void SortCameraZones(List<RoomCameraZone> hCameraZones)
	{
		for (int i = hCameraZones.Count - 1; i >= 0; i--)
		{
			if (hCameraZones[i].snapToZone)
			{
				RoomParent.l_hTempRoomCameraZoneList.Add(hCameraZones[i]);
				hCameraZones.RemoveAt(i);
			}
		}
		hCameraZones.Sort(new Comparison<RoomCameraZone>(RoomParent.SnapSorter));
		RoomParent.l_hTempRoomCameraZoneList.Sort(new Comparison<RoomCameraZone>(RoomParent.SnapSorter));
		hCameraZones.AddRange(RoomParent.l_hTempRoomCameraZoneList);
		RoomParent.l_hTempRoomCameraZoneList.Clear();
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x00088FE8 File Offset: 0x000871E8
	public void InitModifierVolumes()
	{
		int i = 0;
		int count = this.m_hModifierVolumes.Count;
		while (i < count)
		{
			this.m_hModifierVolumes[i].Init(this.m_hModifierTransformTargets);
			i++;
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00089024 File Offset: 0x00087224
	private void InitRoomCameraZones()
	{
		this.m_hCameraZoneOverrides = new RoomParent.RoomCameraZoneOverride[3];
		this.m_hCameraZoneMiniViewOverrides = new RoomParent.RoomCameraZoneOverride[3];
		for (int i = 0; i < 3; i++)
		{
			this.m_hCameraZoneOverrides[i] = new RoomParent.RoomCameraZoneOverride();
			this.m_hCameraZoneMiniViewOverrides[i] = new RoomParent.RoomCameraZoneOverride();
		}
		base.GetComponentsInChildren<RoomCameraZone>(true, this.m_hAllRoomCameraZones);
		base.GetComponentsInChildren<RoomCameraModifier>(true, this.m_hAllRoomCameraModifiers);
		foreach (RoomCameraModifier roomCameraModifier in this.m_hAllRoomCameraModifiers)
		{
			if (SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomCameraZone>(roomCameraModifier.transform) == null)
			{
				this.m_hGlobalRoomCameraModifiers.Add(roomCameraModifier);
			}
		}
		base.GetComponentsInChildren<MiniViewScreen>(true, this.m_hMiniViewScreens);
		base.GetComponentsInChildren<ModifierVolume>(true, this.m_hModifierVolumes);
		base.GetComponentsInChildren<RenderModifierVolume>(true, this.m_hRenderModifierVolumes);
		if (this.m_hAllRoomCameraZones.Count > 0)
		{
			int j = 0;
			int count = this.m_hAllRoomCameraZones.Count;
			while (j < count)
			{
				RoomCameraZone roomCameraZone = this.m_hAllRoomCameraZones[j];
				roomCameraZone.Init(this);
				if (roomCameraZone.isThirdPersonMiniViewZone)
				{
					this.m_hRoomCameraZonesMiniView.Add(roomCameraZone);
				}
				if (roomCameraZone.isFirstPersonMiniViewZone)
				{
					this.m_hRoomCameraZonesFirstPersonMiniView.Add(roomCameraZone);
				}
				if (roomCameraZone.isThirdPersonZone)
				{
					this.m_hRoomCameraZonesThirdPerson.Add(roomCameraZone);
				}
				j++;
			}
			RoomParent.SortCameraZones(this.m_hRoomCameraZonesThirdPerson);
			RoomParent.SortCameraZones(this.m_hRoomCameraZonesMiniView);
			RoomParent.SortCameraZones(this.m_hRoomCameraZonesFirstPersonMiniView);
			this.m_hMiniViewObserver = new RoomParent.CameraZoneObserver(this, true);
			this.m_hMainCameraObserver = new RoomParent.CameraZoneObserver(this, false);
			Observer observer = this.m_hMiniViewObserver.GetObserver();
			Observer observer2 = this.m_hMainCameraObserver.GetObserver();
			this.m_hObserversInRoom.Insert(0, observer);
			this.m_hObserversInRoom.Insert(0, observer2);
			observer.cameraFog = (observer2.cameraFog = this.roomObserverFog);
		}
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00089220 File Offset: 0x00087420
	public void SetRoomCameraZoneOverride(RoomParent.CameraZoneOverride nType, bool bIsMiniView, RoomCameraZone hCameraZone, float fDuration = 3.4028235E+38f)
	{
		if (bIsMiniView)
		{
			this.m_hCameraZoneMiniViewOverrides[(int)nType].SetOverrideZone(hCameraZone, fDuration);
			return;
		}
		this.m_hCameraZoneOverrides[(int)nType].SetOverrideZone(hCameraZone, fDuration);
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00089248 File Offset: 0x00087448
	private bool GetCameraZoneOverride(bool bIsMiniView, out RoomCameraZone hCameraZoneOverride, out RoomParent.CameraZoneOverride nCameraZoneOverrideType)
	{
		nCameraZoneOverrideType = RoomParent.CameraZoneOverride.Count;
		hCameraZoneOverride = null;
		RoomParent.RoomCameraZoneOverride[] array = (bIsMiniView ? this.m_hCameraZoneMiniViewOverrides : this.m_hCameraZoneOverrides);
		int num = 2;
		while (num >= 0 && hCameraZoneOverride == null)
		{
			hCameraZoneOverride = array[num].GetOverrideZone();
			nCameraZoneOverrideType = (RoomParent.CameraZoneOverride)num;
			num--;
		}
		RoomCameraZone roomCameraZone;
		RoomCameraZone roomCameraZone2;
		if (CutsceneHandler.Instance.GetCutsceneCameraZones(out roomCameraZone, out roomCameraZone2))
		{
			RoomCameraZone roomCameraZone3 = (bIsMiniView ? roomCameraZone2 : roomCameraZone);
			if (roomCameraZone3 != null)
			{
				hCameraZoneOverride = roomCameraZone3;
				nCameraZoneOverrideType = RoomParent.CameraZoneOverride.Cutscene;
			}
		}
		if (hCameraZoneOverride == null)
		{
			nCameraZoneOverrideType = RoomParent.CameraZoneOverride.Count;
		}
		return hCameraZoneOverride != null;
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x000892CF File Offset: 0x000874CF
	public bool IsCameraZoneOverrideReleased(bool bIsMiniView, RoomCameraZone hCameraZone)
	{
		if (bIsMiniView)
		{
			return this.m_hReleasedMiniViewCameraZoneOverrides.Contains(hCameraZone);
		}
		return this.m_hReleasedCameraZoneOverrides.Contains(hCameraZone);
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x000892F0 File Offset: 0x000874F0
	private static void UpdateCameraZoneOverrideInstance(RoomParent.RoomCameraZoneOverride hOverride, List<RoomCameraZone> hReleaseList, float fDeltaTime)
	{
		if (hOverride.IsReleasePending())
		{
			bool flag = false;
			RoomCameraZone overrideZone = hOverride.GetOverrideZone();
			overrideZone.UpdateAutoObjects(false, ref flag);
			hReleaseList.Add(overrideZone);
		}
		hOverride.OnUpdate(fDeltaTime);
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00089328 File Offset: 0x00087528
	private void UpdateCameraZoneOverrides(float fDeltaTime)
	{
		this.m_hReleasedCameraZoneOverrides.Clear();
		this.m_hReleasedMiniViewCameraZoneOverrides.Clear();
		for (int i = 0; i < 3; i++)
		{
			RoomParent.UpdateCameraZoneOverrideInstance(this.m_hCameraZoneOverrides[i], this.m_hReleasedCameraZoneOverrides, fDeltaTime);
			RoomParent.UpdateCameraZoneOverrideInstance(this.m_hCameraZoneMiniViewOverrides[i], this.m_hReleasedMiniViewCameraZoneOverrides, fDeltaTime);
		}
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00089380 File Offset: 0x00087580
	private void InitRoomCameraBlenders()
	{
		base.GetComponentsInChildren<RoomCameraModifier>(true, this.m_hRoomCameraBlenders);
		for (int i = this.m_hRoomCameraBlenders.Count - 1; i >= 0; i--)
		{
			if (!this.m_hRoomCameraBlenders[i].IsBlend())
			{
				this.m_hRoomCameraBlenders.RemoveAt(i);
			}
		}
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x000893D4 File Offset: 0x000875D4
	public void InitRoomPosers()
	{
		base.GetComponentsInChildren<Poser>(true, this.m_hPosersInRoom);
		int i = 0;
		int count = this.m_hPosersInRoom.Count;
		while (i < count)
		{
			this.m_hPosersInRoom[i].Init();
			i++;
		}
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x00089418 File Offset: 0x00087618
	public bool UseMoveLoreleiRelativeMiniView()
	{
		int i = 0;
		int count = this.m_hMiniViewScreens.Count;
		while (i < count)
		{
			MiniViewScreen miniViewScreen = this.m_hMiniViewScreens[i];
			if (miniViewScreen.gameObject.activeInHierarchy)
			{
				return miniViewScreen.UseMoveLoreleiRelativeMiniView();
			}
			i++;
		}
		return false;
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x00089460 File Offset: 0x00087660
	public void SetAstarPathInstance(AstarPath hInstance)
	{
		this.m_hAstarPathInstance = hInstance;
		if (this.m_hAstarPathInstance != null && this.navMesh != null)
		{
			NavGraph[] graphs = this.m_hAstarPathInstance.graphs;
			int i = 0;
			int num = graphs.Length;
			while (i < num)
			{
				NavMeshGraph navMeshGraph = graphs[i] as NavMeshGraph;
				if (navMeshGraph != null && navMeshGraph.sourceMesh == this.navMesh)
				{
					this.m_hNavMeshGraph = navMeshGraph;
					break;
				}
				i++;
			}
			GraphMask graphMask;
			if (this.GetNavMeshMask(out graphMask))
			{
				base.GetComponentsInChildren<Seeker>(true, RoomParent.l_hSeekerCache);
				int j = 0;
				int count = RoomParent.l_hSeekerCache.Count;
				while (j < count)
				{
					RoomParent.l_hSeekerCache[j].graphMask = graphMask;
					j++;
				}
				RoomParent.l_hSeekerCache.Clear();
				base.GetComponentsInChildren<NavmeshCut>(true, RoomParent.l_hNavMeshCutCache);
				int k = 0;
				int count2 = RoomParent.l_hNavMeshCutCache.Count;
				while (k < count2)
				{
					RoomParent.l_hNavMeshCutCache[k].graphMask = graphMask;
					k++;
				}
				RoomParent.l_hNavMeshCutCache.Clear();
			}
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00089575 File Offset: 0x00087775
	public bool GetNavMeshMask(out GraphMask graphMask)
	{
		graphMask = default(GraphMask);
		if (this.m_hNavMeshGraph != null)
		{
			graphMask = GraphMask.FromGraph(this.m_hNavMeshGraph);
			return true;
		}
		return false;
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0008959C File Offset: 0x0008779C
	public bool GetClosestNavMeshPosition(Vector3 vWorldPosition, out Vector3 vClosestNavMeshWorldPosition)
	{
		if (this.m_hNavMeshGraph != null)
		{
			NNInfoInternal nearest = this.m_hNavMeshGraph.GetNearest(vWorldPosition, RoomParent.l_hCachedNoneConstraint);
			vClosestNavMeshWorldPosition = nearest.clampedPosition;
			return true;
		}
		vClosestNavMeshWorldPosition = Vector3.zero;
		return false;
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x000895DD File Offset: 0x000877DD
	public int GetRoomPositionSeed()
	{
		return Mathf.FloorToInt(this.playPosition.x) ^ Mathf.FloorToInt(this.playPosition.y) ^ Mathf.FloorToInt(this.playPosition.z);
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x00089614 File Offset: 0x00087814
	public void Init(int nID)
	{
		this.SetPositionMode(false);
		this.m_nRoomID = nID;
		string name = base.gameObject.name;
		this.m_bUpdateMoveOnBeatInPassiveLoop = name == "Catacombs" || name == "Catacombs_Crypt" || name == "Red Maze UndergroundIntro";
		base.GetComponentsInChildren<PuzzleView>(true, this.m_hPuzzleViewsInRoom);
		for (int i = 0; i < this.m_hPuzzleViewsInRoom.Count; i++)
		{
			this.m_hPuzzleViewsInRoom[i].Init();
		}
		base.GetComponentsInChildren<IRoomPuzzleLogic>(true, this.m_hRoomPuzzlesInRoom);
		for (int j = 0; j < this.m_hRoomPuzzlesInRoom.Count; j++)
		{
			this.m_hRoomPuzzlesInRoom[j].Init(this);
		}
		CrystalBallLogic componentInChildren = base.GetComponentInChildren<CrystalBallLogic>(true);
		if (componentInChildren != null)
		{
			componentInChildren.Init(this);
		}
		WordInputLogic componentInChildren2;
		if (!WordInputLogic.IsInitiated && (componentInChildren2 = base.GetComponentInChildren<WordInputLogic>(true)) != null)
		{
			componentInChildren2.Init();
		}
		QuizInputLogic componentInChildren3;
		if (!QuizInputLogic.IsInitiated && (componentInChildren3 = base.GetComponentInChildren<QuizInputLogic>(true)) != null)
		{
			componentInChildren3.Init();
		}
		CatacombMazeLogic componentInChildren4;
		if (!CatacombMazeLogic.IsInitiated && (componentInChildren4 = base.GetComponentInChildren<CatacombMazeLogic>(true)) != null)
		{
			componentInChildren4.Init();
		}
		this.m_hObserversInRoom = new List<Observer>(base.GetComponentsInChildren<Observer>(true));
		base.GetComponentsInChildren<MoveOnBeat>(true, this.m_hMoveOnBeatsInRoom);
		if (this.moveOnBeatCullMode == RoomParent.MoveOnBeatCullingMode.LoreleiDistance || this.moveOnBeatCullMode == RoomParent.MoveOnBeatCullingMode.FrustumCulling)
		{
			this.m_hMoveOnBeatHierarchyHandler.Init(this.m_hMoveOnBeatsInRoom);
		}
		else if (this.moveOnBeatCullMode == RoomParent.MoveOnBeatCullingMode.Sectioned)
		{
			this.m_hSectionManager.Init(this.m_hMoveOnBeatsInRoom);
		}
		base.GetComponentsInChildren<Animator>(true, this.m_hManagedAnimatorsInRoom);
		for (int k = this.m_hManagedAnimatorsInRoom.Count - 1; k >= 0; k--)
		{
			if (!this.m_hManagedAnimatorsInRoom[k].enabled)
			{
				this.m_hManagedAnimatorsInRoom.RemoveAt(k);
			}
		}
		this.SetAnimatorsEnabledState(false);
		for (int l = 0; l < this.m_hMoveOnBeatsInRoom.Count; l++)
		{
			this.m_hMoveOnBeatsInRoom[l].Init();
		}
		base.GetComponentsInChildren<CutsceneTrigger>(true, this.m_hOnEnterRoomTriggers);
		for (int m = this.m_hOnEnterRoomTriggers.Count - 1; m >= 0; m--)
		{
			if (this.m_hOnEnterRoomTriggers[m].activationMethod != CutsceneTrigger.ActivationMethod.OnEnterRoom)
			{
				this.m_hOnEnterRoomTriggers.RemoveAt(m);
			}
		}
		this.InitRoomCameraZones();
		this.InitRoomCameraBlenders();
		base.GetComponentsInChildren<Door>(true, this.m_hDoorsInRoom);
		List<Interact> list = new List<Interact>(base.GetComponentsInChildren<Interact>(true));
		int n = 0;
		int count = list.Count;
		while (n < count)
		{
			Interact interact = list[n];
			Interact.TRIGGER trigger = interact.trigger;
			if (trigger != Interact.TRIGGER.Laser)
			{
				if (trigger == Interact.TRIGGER.EnterRoom)
				{
					this.m_hOnEnterRoomInteracts.Add(interact);
				}
			}
			else
			{
				this.m_hLaserInteractsInRoom.Add(interact);
			}
			if (interact.pointOfInterest)
			{
				this.m_hPointOfInterestInteracts.Add(interact);
			}
			n++;
		}
		AudioSource[] componentsInChildren = base.GetComponentsInChildren<AudioSource>(true);
		for (int num = 0; num < componentsInChildren.Length; num++)
		{
			SGFW.GameAudio.CheckMixerSettings(componentsInChildren[num]);
		}
		StaticScreenSpaceUV[] componentsInChildren2 = base.GetComponentsInChildren<StaticScreenSpaceUV>(true);
		for (int num2 = 0; num2 < componentsInChildren2.Length; num2++)
		{
			componentsInChildren2[num2].Init();
		}
		CCTVCameraProp[] componentsInChildren3 = base.GetComponentsInChildren<CCTVCameraProp>(true);
		for (int num3 = 0; num3 < componentsInChildren3.Length; num3++)
		{
			componentsInChildren3[num3].Init(this);
		}
		this.CachePlayBounds();
		base.GetComponentsInChildren<LaserDetector>(true, this.m_hLaserDetectorsInRoom);
		int num4 = 0;
		int count2 = this.m_hLaserDetectorsInRoom.Count;
		while (num4 < count2)
		{
			this.m_hLaserDetectorsInRoom[num4].Init();
			num4++;
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x000899CB File Offset: 0x00087BCB
	public void RemoveManagedAnimator(Animator hAnimator)
	{
		this.m_hManagedAnimatorsInRoom.Remove(hAnimator);
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x000899DA File Offset: 0x00087BDA
	public void InitRoomObjects()
	{
		this.m_hRoomObjects.Init(base.GetComponentsInChildren<RoomObjectBase>(true));
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x000899F0 File Offset: 0x00087BF0
	public bool GetStrongestLaserDetector(out LaserDetector hStrongestDetector, out float fStrongestSignal, out float fLaserDetectorDistanceCurveTime)
	{
		LoreleiSettings loreleiSettings = LevelConfig.Active.loreleiSettings;
		hStrongestDetector = null;
		fStrongestSignal = 0f;
		fLaserDetectorDistanceCurveTime = 0f;
		Vector3 l_vEyeHeightPosition = FuzzyGameState.LoreleiState.l_vEyeHeightPosition;
		Vector3 l_vForward = FuzzyGameState.LoreleiState.l_vForward;
		int i = 0;
		int count = this.m_hLaserDetectorsInRoom.Count;
		while (i < count)
		{
			LaserDetector laserDetector = this.m_hLaserDetectorsInRoom[i];
			if (laserDetector.IsActive())
			{
				Vector3 vector = laserDetector.transform.position - l_vEyeHeightPosition;
				float num = Mathf.Abs(Vector3.SignedAngle(l_vForward, vector, Vector3.up)) / 180f;
				float num2 = Mathf.Clamp01((vector.magnitude - laserDetector.falloffMinDistance) / Mathf.Max(Mathf.Epsilon, laserDetector.falloffMaxDistance - laserDetector.falloffMinDistance));
				float num3 = Mathf.Clamp01(loreleiSettings.laserDetectorFlickerFalloff.Evaluate(num2));
				if (num3 < 1f)
				{
					num3 *= loreleiSettings.laserDetectorAngleSignalScaler.Evaluate(num);
				}
				if (num3 > fStrongestSignal)
				{
					fStrongestSignal = num3;
					hStrongestDetector = laserDetector;
					fLaserDetectorDistanceCurveTime = num2;
				}
			}
			i++;
		}
		return fStrongestSignal > 0f;
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x00089B04 File Offset: 0x00087D04
	private void Awake()
	{
		if (Application.isPlaying)
		{
			base.GetComponentsInChildren<CameraFacing>(true, this.m_hCameraFacingTransforms);
			foreach (CameraFacing cameraFacing in this.m_hCameraFacingTransforms)
			{
				cameraFacing.Init();
				this.m_nCameraFacingCullMasks |= cameraFacing.m_nGameObjectLayerMask;
			}
			if (this.m_hCameraFacingTransforms.Count > 0 && base.enabled)
			{
				this.m_hCameraFacingJob = new CameraFacing.TransformJob(this.m_hCameraFacingTransforms);
			}
		}
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x00089BA4 File Offset: 0x00087DA4
	public Vector3 GetVolumeModifierAdditiveLightRotation()
	{
		return this.m_modifierVolumeValues.additiveLightRotation;
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x00089BB4 File Offset: 0x00087DB4
	public void ApplyRoomLight(Light hLight, Quaternion? qOverrideLightRotation = null)
	{
		if (qOverrideLightRotation != null)
		{
			hLight.transform.rotation = qOverrideLightRotation.Value;
		}
		else
		{
			hLight.transform.rotation = base.transform.rotation * Quaternion.Euler(this.mainDirectionalLightRotation + this.m_modifierVolumeValues.additiveLightRotation);
		}
		hLight.color = this.mainDirectionalLightColor;
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00089C20 File Offset: 0x00087E20
	private static void RemoveFromList<ListEntryType, ListEntryType2>(List<ListEntryType> hItemsToRemove, List<ListEntryType2> hListToRemoveFrom) where ListEntryType : MonoBehaviour where ListEntryType2 : MonoBehaviour
	{
		int i = 0;
		int count = hItemsToRemove.Count;
		while (i < count)
		{
			if (hItemsToRemove[i] is ListEntryType2)
			{
				hListToRemoveFrom.Remove(hItemsToRemove[i] as ListEntryType2);
			}
			i++;
		}
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x00089C70 File Offset: 0x00087E70
	public void RemoveRoomObserversFromList(List<Observer> hObserverList)
	{
		RoomParent.RemoveFromList<Observer, Observer>(this.m_hObserversInRoom, hObserverList);
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x00089C7E File Offset: 0x00087E7E
	public void RemoveRoomObjectsFromList(List<RoomObjectBase> hRoomObjects)
	{
		RoomParent.RemoveFromList<RoomObjectBase, RoomObjectBase>(this.m_hRoomObjects.m_hRoomObjects, hRoomObjects);
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00089C91 File Offset: 0x00087E91
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetRoomID()
	{
		return this.m_nRoomID;
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x00089C99 File Offset: 0x00087E99
	public string GetRoomName()
	{
		return this.roomName;
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x00089CA1 File Offset: 0x00087EA1
	public string GetRoomNameStatus()
	{
		if (string.IsNullOrEmpty(this.roomNameStatus))
		{
			return this.GetRoomName();
		}
		return this.roomNameStatus;
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x00089CC0 File Offset: 0x00087EC0
	public Observer GetFirstObserverInRoom()
	{
		for (int i = 0; i < this.m_hObserversInRoom.Count; i++)
		{
			if (this.m_hObserversInRoom[i].gameObject.activeInHierarchy)
			{
				return this.m_hObserversInRoom[i];
			}
		}
		return null;
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00089D09 File Offset: 0x00087F09
	public List<Interact> GetLaserInteractsInRoom()
	{
		return this.m_hLaserInteractsInRoom;
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x00089D11 File Offset: 0x00087F11
	public List<Interact> GetPointOfInterestInteractsInRoom()
	{
		return this.m_hPointOfInterestInteracts;
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00089D1C File Offset: 0x00087F1C
	public float GetMinBoundsY()
	{
		this.GetRoomParentBounds(RoomParent.l_hTempBoundsList);
		if (RoomParent.l_hTempBoundsList.Count == 0)
		{
			return 0f;
		}
		float num = RoomParent.l_hTempBoundsList[0].min.y;
		for (int i = 0; i < RoomParent.l_hTempBoundsList.Count; i++)
		{
			num = Mathf.Min(num, RoomParent.l_hTempBoundsList[i].min.y);
		}
		return num + this.playPosition.y;
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x00089DA0 File Offset: 0x00087FA0
	public bool IsPlayPosWithinBounds(Vector3 vPosition)
	{
		this.GetRoomParentBounds(RoomParent.l_hTempBoundsList);
		for (int i = 0; i < RoomParent.l_hTempBoundsList.Count; i++)
		{
			Bounds bounds = RoomParent.l_hTempBoundsList[i];
			bounds.center += this.playPosition;
			if (bounds.Contains(vPosition))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x00089E00 File Offset: 0x00088000
	public Vector3 ConvertEditPosToPlayPos(Vector3 vPosition)
	{
		Vector3 vector = vPosition - this.editPosition;
		return this.playPosition + vector;
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x00089E28 File Offset: 0x00088028
	public Vector3 ConvertPlayPosToEditPos(Vector3 vPosition)
	{
		Vector3 vector = vPosition - this.playPosition;
		return this.editPosition + vector;
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x00089E50 File Offset: 0x00088050
	private void CachePlayBounds()
	{
		this.GetRoomParentBounds(RoomParent.l_hTempBoundsList);
		int count = RoomParent.l_hTempBoundsList.Count;
		if (count > 0)
		{
			this.m_cachedPlayBounds = RoomParent.l_hTempBoundsList[0];
			for (int i = 1; i < count; i++)
			{
				this.m_cachedPlayBounds.Encapsulate(RoomParent.l_hTempBoundsList[i]);
			}
		}
		else
		{
			this.m_cachedPlayBounds = new Bounds(Vector3.zero, Vector3.zero);
		}
		this.m_cachedPlayBounds = this.m_cachedPlayBounds.Transform(base.transform.localToWorldMatrix);
		this.m_bHasCachedPlayBounds = true;
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x00089EE4 File Offset: 0x000880E4
	public Bounds GetPlayBounds()
	{
		if (!this.m_bHasCachedPlayBounds)
		{
			this.CachePlayBounds();
		}
		return this.m_cachedPlayBounds;
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x00089EFA File Offset: 0x000880FA
	public bool CullRoomBounds(Plane[] hFrustumPlanes)
	{
		if (!this.m_bHasCachedPlayBounds)
		{
			this.CachePlayBounds();
		}
		return GeometryUtility.TestPlanesAABB(hFrustumPlanes, this.m_cachedPlayBounds);
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x00089F18 File Offset: 0x00088118
	public void CalculateCullingBounds()
	{
		this.cullingBounds = this.GetPlayBounds();
		for (int i = 0; i < this.m_hAllRoomCameraZones.Count; i++)
		{
			RoomCameraZone roomCameraZone = this.m_hAllRoomCameraZones[i];
			Bounds bounds = new Bounds(roomCameraZone.boundsCenter + this.playPosition, roomCameraZone.size);
			this.cullingBounds.Encapsulate(bounds);
		}
		this.cullingBounds.size = this.cullingBounds.size * 1.1f;
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x00089F99 File Offset: 0x00088199
	public void OnInteractCompletePreSnap(float fGameTime)
	{
		if (this.moveOnBeatCullMode == RoomParent.MoveOnBeatCullingMode.AlwaysUpdate)
		{
			this.ApplyMoveOnBeats(fGameTime);
		}
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x00089FAC File Offset: 0x000881AC
	public void OnInteractCompletePostSnap(float fGameTime)
	{
		switch (this.moveOnBeatCullMode)
		{
		case RoomParent.MoveOnBeatCullingMode.LoreleiDistance:
			this.m_hMoveOnBeatHierarchyHandler.ApplyTransformLoreleiDistanceCull(this.moveOnBeatLoreleiDistanceCull, fGameTime, this.m_hCameraFacingJob);
			return;
		case RoomParent.MoveOnBeatCullingMode.FrustumCulling:
			this.m_hMoveOnBeatHierarchyHandler.ApplyTransformLoreleiFrustumCull(fGameTime, this.m_hCameraFacingJob);
			return;
		case RoomParent.MoveOnBeatCullingMode.Sectioned:
			this.m_hSectionManager.ApplyMoveOnBeats(fGameTime, FuzzyGameState.LoreleiState.l_vPosition, this.moveOnBeatLoreleiDistanceCull * this.moveOnBeatLoreleiDistanceCull, this.m_hCameraFacingJob);
			return;
		default:
			return;
		}
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x0008A028 File Offset: 0x00088228
	public void VisibleUpdate(float fDeltaTime, float fGameTime, Vector3 vLoreleiPlayRoomPosition)
	{
		this.m_hRoomObjects.VisibleUpdate(fDeltaTime, vLoreleiPlayRoomPosition);
		switch (this.moveOnBeatCullMode)
		{
		case RoomParent.MoveOnBeatCullingMode.AlwaysUpdate:
			this.ApplyMoveOnBeats(fGameTime);
			break;
		case RoomParent.MoveOnBeatCullingMode.LoreleiDistance:
			this.m_hMoveOnBeatHierarchyHandler.ApplyTransformLoreleiDistanceCull(this.moveOnBeatLoreleiDistanceCull, fGameTime, this.m_hCameraFacingJob);
			break;
		case RoomParent.MoveOnBeatCullingMode.FrustumCulling:
			this.m_hMoveOnBeatHierarchyHandler.ApplyTransformLoreleiFrustumCull(fGameTime, this.m_hCameraFacingJob);
			break;
		case RoomParent.MoveOnBeatCullingMode.Sectioned:
		{
			float num = this.moveOnBeatLoreleiDistanceCull * this.moveOnBeatLoreleiDistanceCull;
			this.m_hSectionManager.ApplyMoveOnBeats(fGameTime, vLoreleiPlayRoomPosition, num, this.m_hCameraFacingJob);
			break;
		}
		}
		int count = this.mapZones.Count;
		if (count > 0)
		{
			Vector3 vector = base.transform.InverseTransformPoint(FuzzyGameState.LoreleiState.l_vCenterPosition);
			for (int i = 0; i < count; i++)
			{
				RoomParent.MapZone mapZone = this.mapZones[i];
				if (!mapZone.m_bVisited && mapZone.bounds.Contains(vector))
				{
					mapZone.m_bVisited = true;
				}
			}
		}
		if (this.OnUpdateCallback != null)
		{
			this.OnUpdateCallback(fDeltaTime);
		}
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0008A130 File Offset: 0x00088330
	public void VisiblePassiveUpdate(float fDeltaTime)
	{
		bool flag = false;
		CutsceneAsset cutsceneAsset;
		int num;
		float num2;
		if (CutsceneHandler.Instance.IsForegroundCutsceneInProgress() && CutsceneHandler.Instance.GetRunningCutsceneInfo(out cutsceneAsset, out num, out num2))
		{
			this.ApplyMoveOnBeats(num2);
			flag = true;
		}
		if (this.m_bUpdateMoveOnBeatInPassiveLoop && !flag)
		{
			InteractHandler instance = InteractHandler.Instance;
			Interact activeInteract = instance.GetActiveInteract();
			Interact.DIALOG activeDialog = instance.GetActiveDialog();
			if (activeInteract != null && activeDialog != null && activeDialog.nTextMode == Interact.DIALOG.TEXTMODE.Subtitles)
			{
				this.ApplyMoveOnBeats(activeInteract.GetTimeSinceInteractBegin());
			}
		}
		if (this.OnPassiveUpdateCallback != null)
		{
			this.OnPassiveUpdateCallback(fDeltaTime);
		}
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x0008A1BE File Offset: 0x000883BE
	public void ApplyRenderParams()
	{
		this.m_hRoomObjects.ApplyRenderParams();
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x0008A1CB File Offset: 0x000883CB
	public void OnDestroy()
	{
		if (this.m_hCameraFacingJob != null)
		{
			this.m_hCameraFacingJob.Destroy();
		}
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x0008A1E0 File Offset: 0x000883E0
	public bool StartPreCullJobs(Camera hCamera)
	{
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		if (!(instance != null) || !instance.useCameraFacingJobs)
		{
			return false;
		}
		if ((hCamera.cullingMask & this.m_nCameraFacingCullMasks) == 0)
		{
			return false;
		}
		if (this.m_hCameraFacingJob != null)
		{
			this.m_hCameraFacingJob.Start(hCamera);
			return true;
		}
		return false;
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x0008A231 File Offset: 0x00088431
	public void WaitForPreCullJobs()
	{
		if (this.m_hCameraFacingJob != null)
		{
			this.m_hCameraFacingJob.WaitForJob();
		}
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x0008A248 File Offset: 0x00088448
	public void Camera_OnPreCull(Camera hCamera)
	{
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		bool flag = instance != null && instance.useCameraFacingJobs;
		if (this.m_hCameraFacingJob == null)
		{
			flag = false;
		}
		if (!flag)
		{
			int count = this.m_hCameraFacingTransforms.Count;
			if (count > 0)
			{
				Vector3 position = hCamera.transform.position;
				Vector3 vector = -hCamera.transform.forward;
				int cullingMask = hCamera.cullingMask;
				for (int i = 0; i < count; i++)
				{
					CameraFacing cameraFacing = this.m_hCameraFacingTransforms[i];
					if ((cullingMask & cameraFacing.m_nGameObjectLayerMask) != 0)
					{
						cameraFacing.Apply(position, vector);
					}
				}
			}
		}
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0008A2E8 File Offset: 0x000884E8
	public void OnInteractFlagsChanged(HashSet<string> hFlagsAdded, HashSet<string> hFlagsRemoved)
	{
		InteractHandler instance = InteractHandler.Instance;
		int i = 0;
		int count = this.stepSoundZones.Count;
		while (i < count)
		{
			RoomParent.SoundZone soundZone = this.stepSoundZones[i];
			bool flag = !string.IsNullOrEmpty(soundZone.requiredFlag);
			bool flag2 = !string.IsNullOrEmpty(soundZone.blockingFlag);
			if (flag || flag2)
			{
				soundZone.isZoneActive = !flag || instance.HasFlag(soundZone.requiredFlag);
				if (flag2 && instance.HasFlag(soundZone.blockingFlag))
				{
					soundZone.isZoneActive = false;
				}
			}
			else
			{
				soundZone.isZoneActive = true;
			}
			i++;
		}
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x0008A382 File Offset: 0x00088582
	public void OnLoreleiInRoomUpdate(float fDeltaTime)
	{
		this.m_fTimeInRoom += fDeltaTime;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x0008A394 File Offset: 0x00088594
	public void OnLoreleiEnter()
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.m_fTimeInRoom = 0f;
		this.SetRoomVisited(true);
		if (!this.m_bHasConsumedOnFirstEnterTransition)
		{
			this.m_bHasConsumedOnFirstEnterTransition = true;
			if (this.onFirstEnterTransition != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.onFirstEnterTransition, FuzzyTransition.TransitionType.OnRoomEnter, 0f);
			}
		}
		int i = 0;
		int count = this.m_hOnEnterRoomInteracts.Count;
		while (i < count)
		{
			Interact interact = this.m_hOnEnterRoomInteracts[i];
			bool flag;
			if (interact.IsActive() && InteractHandler.Instance.CanInteractShowDialog(interact, out flag, null))
			{
				levelLogic.RequestInteract(interact, flag);
			}
			i++;
		}
		int j = 0;
		int count2 = this.m_hOnEnterRoomTriggers.Count;
		while (j < count2)
		{
			CutsceneTrigger cutsceneTrigger = this.m_hOnEnterRoomTriggers[j];
			if (cutsceneTrigger.CanTrigger() && cutsceneTrigger.gameObject.activeInHierarchy)
			{
				cutsceneTrigger.OnTriggerCutscene();
				break;
			}
			j++;
		}
		for (int k = 0; k < this.m_hRoomAudioInRoom.Count; k++)
		{
			this.m_hRoomAudioInRoom[k].OnEnterRoom();
		}
		if (this.m_hRoomObjects != null)
		{
			this.m_hRoomObjects.OnEnterRoom();
		}
		for (int l = 0; l < this.m_hRoomPuzzlesInRoom.Count; l++)
		{
			this.m_hRoomPuzzlesInRoom[l].OnActivate();
		}
		float currentGameTime = levelLogic.GetCurrentGameTime();
		this.ApplyMoveOnBeats(currentGameTime);
		int m = 0;
		int count3 = this.m_hGlobalRoomCameraModifiers.Count;
		while (m < count3)
		{
			this.m_hGlobalRoomCameraModifiers[m].OnParentZoneEnter();
			m++;
		}
		if (this.OnEnterRoomCallback != null)
		{
			this.OnEnterRoomCallback(this);
		}
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x0008A54C File Offset: 0x0008874C
	public void OnLoreleiLeave()
	{
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			this.m_hCameraZoneOverrides[i].Clear();
			this.m_hCameraZoneMiniViewOverrides[i].Clear();
		}
		RoomParent.l_hTempRoomCameraZoneList.Clear();
		for (int j = 0; j < this.m_hAllRoomCameraZones.Count; j++)
		{
			this.m_hAllRoomCameraZones[j].UpdateAutoObjects(RoomParent.l_hTempRoomCameraZoneList, ref flag);
		}
		this.UpdateMiniViewScreenAutoObjects(RoomParent.l_hTempRoomCameraZoneList, ref flag);
		if (flag)
		{
			SGFW.GameLogic.LevelLogic.OnCameraZoneStateChange();
		}
		for (int k = 0; k < this.m_hRoomAudioInRoom.Count; k++)
		{
			this.m_hRoomAudioInRoom[k].OnLeaveRoom();
		}
		if (this.m_hRoomObjects != null)
		{
			this.m_hRoomObjects.OnLeaveRoom();
		}
		for (int l = 0; l < this.m_hRoomPuzzlesInRoom.Count; l++)
		{
			this.m_hRoomPuzzlesInRoom[l].OnDeactivate();
		}
		int m = 0;
		int count = this.m_hModifierVolumes.Count;
		while (m < count)
		{
			this.m_hModifierVolumes[m].OnLeaveVolume(true);
			m++;
		}
		int n = 0;
		int count2 = this.m_hRenderModifierVolumes.Count;
		while (n < count2)
		{
			this.m_hRenderModifierVolumes[n].OnLeaveVolume(true);
			n++;
		}
		this.m_hRenderModifierVolume = null;
		this.m_hMiniViewRenderModifierVolume = null;
		int num = 0;
		int count3 = this.m_hGlobalRoomCameraModifiers.Count;
		while (num < count3)
		{
			this.m_hGlobalRoomCameraModifiers[num].OnParentZoneLeave();
			num++;
		}
		int num2 = 0;
		int count4 = this.m_hAllRoomCameraZones.Count;
		while (num2 < count4)
		{
			this.m_hAllRoomCameraZones[num2].OnLeaveZone();
			num2++;
		}
		this.m_modifierVolumeValues = default(ModifierVolume.ModifierValues);
		if (this.OnLeaveRoomCallback != null)
		{
			this.OnLeaveRoomCallback(this);
		}
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x0008A72E File Offset: 0x0008892E
	public void OnLoreleiAimBegin(LaserAim.MODE nMode)
	{
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x0008A730 File Offset: 0x00088930
	public void OnLoreleiAimEnd(LaserAim.MODE nMode)
	{
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x0008A734 File Offset: 0x00088934
	public void OnReset()
	{
		this.m_fTimeInRoom = 0f;
		this.m_bHasVisitedRoom = false;
		this.m_bHasConsumedOnFirstEnterTransition = false;
		int i = 0;
		int count = this.m_hPuzzleViewsInRoom.Count;
		while (i < count)
		{
			this.m_hPuzzleViewsInRoom[i].OnReset(false);
			i++;
		}
		for (int j = 0; j < this.m_hRoomPuzzlesInRoom.Count; j++)
		{
			this.m_hRoomPuzzlesInRoom[j].OnReset();
		}
		if (this.m_hMiniViewObserver != null)
		{
			this.m_hMiniViewObserver.Reset();
		}
		if (this.m_hMainCameraObserver != null)
		{
			this.m_hMainCameraObserver.Reset();
		}
		for (int k = 0; k < 3; k++)
		{
			this.m_hCameraZoneOverrides[k].Clear();
			this.m_hCameraZoneMiniViewOverrides[k].Clear();
		}
		for (int l = 0; l < this.m_hRoomAudioInRoom.Count; l++)
		{
			this.m_hRoomAudioInRoom[l].OnReset();
		}
		if (this.m_hRoomObjects != null)
		{
			this.m_hRoomObjects.OnReset();
		}
		this.ApplyMoveOnBeats(0f);
		int m = 0;
		int count2 = this.m_hAllRoomCameraZones.Count;
		while (m < count2)
		{
			this.m_hAllRoomCameraZones[m].OnReset();
			m++;
		}
		int n = 0;
		int count3 = this.m_hAllRoomCameraModifiers.Count;
		while (n < count3)
		{
			this.m_hAllRoomCameraModifiers[n].OnReset();
			n++;
		}
		int num = 0;
		int count4 = this.mapZones.Count;
		while (num < count4)
		{
			this.mapZones[num].m_bVisited = false;
			num++;
		}
		if (this.OnResetCallback != null)
		{
			this.OnResetCallback();
		}
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x0008A8E8 File Offset: 0x00088AE8
	public bool GetRoomMusicModifiers(Vector3 vLoreleiPlayRoomPosition, ref SGPooledList<RoomParent.RoomMusicModifier> hModifierPool)
	{
		hModifierPool.Clear();
		for (int i = 0; i < this.m_hRoomAudioInRoom.Count; i++)
		{
			RoomParent roomParent;
			float num;
			float num2;
			float num3;
			if (this.m_hRoomAudioInRoom[i].GetFalloffModifiers(vLoreleiPlayRoomPosition, out roomParent, out num, out num2, out num3))
			{
				RoomParent.RoomMusicModifier roomMusicModifier = null;
				for (int j = 0; j < hModifierPool.Count; j++)
				{
					if (hModifierPool[j].hRoomParent.musicPreset == roomParent.musicPreset)
					{
						roomMusicModifier = hModifierPool[j];
						break;
					}
				}
				if (roomMusicModifier != null)
				{
					roomMusicModifier.fAdditiveVolume += num;
					roomMusicModifier.fAdditiveReverb += num2;
					roomMusicModifier.fAdditiveLowPass += num3;
				}
				else
				{
					roomMusicModifier = hModifierPool.AddInstance();
					roomMusicModifier.hRoomParent = roomParent;
					roomMusicModifier.fAdditiveVolume = num;
					roomMusicModifier.fAdditiveReverb = num2;
					roomMusicModifier.fAdditiveLowPass = num3;
				}
			}
		}
		for (int k = 0; k < this.m_hSubTrackModifiersInRoom.Count; k++)
		{
			RoomParent roomParent2;
			float num4;
			if (this.m_hSubTrackModifiersInRoom[k].GetFalloffModifiers(vLoreleiPlayRoomPosition, out roomParent2, out num4))
			{
				RoomParent.RoomMusicModifier roomMusicModifier2 = null;
				for (int l = 0; l < hModifierPool.Count; l++)
				{
					if (hModifierPool[l].hRoomParent.musicPreset == roomParent2.musicPreset)
					{
						roomMusicModifier2 = hModifierPool[l];
						break;
					}
				}
				bool flag = roomParent2 == this;
				if (roomMusicModifier2 != null)
				{
					roomMusicModifier2.fSubTrackAdditiveVolume += (flag ? (-num4) : num4);
				}
				else
				{
					roomMusicModifier2 = hModifierPool.AddInstance();
					roomMusicModifier2.hRoomParent = roomParent2;
					roomMusicModifier2.fSubTrackAdditiveVolume = (flag ? (-num4) : num4);
				}
			}
		}
		float num5;
		if (MazeManLogic.IsInitiated && MazeManLogic.Instance.GetFalloffModifier(vLoreleiPlayRoomPosition, out num5))
		{
			RoomParent.RoomMusicModifier roomMusicModifier3 = null;
			for (int m = 0; m < hModifierPool.Count; m++)
			{
				if (hModifierPool[m].hRoomParent.musicPreset == this.musicPreset)
				{
					roomMusicModifier3 = hModifierPool[m];
					break;
				}
			}
			if (roomMusicModifier3 != null)
			{
				roomMusicModifier3.fAdditiveVolume += num5;
				roomMusicModifier3.fSubTrackAdditiveVolume += num5;
			}
			else
			{
				roomMusicModifier3 = hModifierPool.AddInstance();
				roomMusicModifier3.hRoomParent = this;
				roomMusicModifier3.fAdditiveVolume = num5;
				roomMusicModifier3.fSubTrackAdditiveVolume = num5;
			}
		}
		return hModifierPool.Count > 0;
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0008AB60 File Offset: 0x00088D60
	public void UpdateRoomAudio(float fDeltaTime, Vector3 vLoreleiWorldPos, Vector3 vLoreleiListenerPos)
	{
		for (int i = 0; i < this.m_hRoomAudioInRoom.Count; i++)
		{
			this.m_hRoomAudioInRoom[i].OnUpdate(fDeltaTime, vLoreleiWorldPos, vLoreleiListenerPos);
		}
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x0008AB97 File Offset: 0x00088D97
	public List<Door> GetDoorsInRoom()
	{
		return this.m_hDoorsInRoom;
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0008AB9F File Offset: 0x00088D9F
	public List<Poser> GetPosersInRoom()
	{
		return this.m_hPosersInRoom;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0008ABA7 File Offset: 0x00088DA7
	public List<PuzzleView> GetPuzzleViewsInRoom()
	{
		return this.m_hPuzzleViewsInRoom;
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0008ABB0 File Offset: 0x00088DB0
	public void SnapPoserHighlight()
	{
		for (int i = 0; i < this.m_hPosersInRoom.Count; i++)
		{
			this.m_hPosersInRoom[i].SnapHighlight();
		}
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0008ABE4 File Offset: 0x00088DE4
	public void UpdatePosers(float fDeltaTime, bool bInteractInProgress)
	{
		for (int i = 0; i < this.m_hPosersInRoom.Count; i++)
		{
			this.m_hPosersInRoom[i].OnUpdate(fDeltaTime, bInteractInProgress);
		}
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0008AC1C File Offset: 0x00088E1C
	public void UpdateRoomPuzzles(float fDeltaTime)
	{
		for (int i = 0; i < this.m_hRoomPuzzlesInRoom.Count; i++)
		{
			this.m_hRoomPuzzlesInRoom[i].OnUpdate(fDeltaTime);
		}
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x0008AC54 File Offset: 0x00088E54
	public SGAudioSettings.StepSoundProfile GetStepSoundProfile(Vector3 vWorldPos)
	{
		Vector3 vector = base.transform.InverseTransformPoint(vWorldPos);
		SGAudioSettings.StepSoundProfile stepSoundProfile = this.defaultStepSound;
		int i = 0;
		int count = this.stepSoundZones.Count;
		while (i < count)
		{
			RoomParent.SoundZone soundZone = this.stepSoundZones[i];
			if (soundZone.bounds.Contains(vector) && soundZone.isZoneActive)
			{
				stepSoundProfile = soundZone.stepSoundProfile;
				break;
			}
			i++;
		}
		return stepSoundProfile;
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x0008ACC0 File Offset: 0x00088EC0
	private static void ApplyZoneBlending(List<RoomCameraModifier> hRoomCameraBlenders, Vector3 vPlayPos, ref RoomCameraZoneData hData)
	{
		int i = 0;
		int count = hRoomCameraBlenders.Count;
		while (i < count)
		{
			RoomCameraModifier roomCameraModifier = hRoomCameraBlenders[i];
			float blendAmount = roomCameraModifier.GetBlendAmount(vPlayPos);
			if (blendAmount > 0f)
			{
				RoomCameraZoneData worldCameraData = roomCameraModifier.redBlend.GetWorldCameraData(true);
				RoomCameraZoneData worldCameraData2 = roomCameraModifier.blueBlend.GetWorldCameraData(true);
				if (roomCameraModifier.linearBlend)
				{
					hData.m_vPosition = Vector3.Lerp(worldCameraData.m_vPosition, worldCameraData2.m_vPosition, blendAmount);
				}
				else
				{
					Vector3 vector = roomCameraModifier.transform.TransformPoint(new Vector3(-0.5f, 0f, -0.5f));
					hData.m_vPosition = SGVector3Helpers.SlerpAroundPointWithLinearY(worldCameraData.m_vPosition, worldCameraData2.m_vPosition, vector, blendAmount);
				}
				hData.m_fFOV = Mathf.Lerp(worldCameraData.m_fFOV, worldCameraData2.m_fFOV, blendAmount);
				hData.m_qRotation = Quaternion.Slerp(worldCameraData.m_qRotation, worldCameraData2.m_qRotation, blendAmount);
				hData.m_gameViewModifier.LerpTowards(ref worldCameraData2.m_gameViewModifier, blendAmount, false);
				hData.m_hShaderParamsOverride = ((blendAmount > 0.5f) ? worldCameraData2.m_hShaderParamsOverride : worldCameraData.m_hShaderParamsOverride);
			}
			i++;
		}
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x0008ADE4 File Offset: 0x00088FE4
	private Observer GetObserver(bool bMiniView)
	{
		RoomParent.CameraZoneObserver cameraZoneObserver = (bMiniView ? this.m_hMiniViewObserver : this.m_hMainCameraObserver);
		if (cameraZoneObserver == null)
		{
			return null;
		}
		return cameraZoneObserver.GetObserver();
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0008AE10 File Offset: 0x00089010
	public bool GetObserverFOV(out float fFOV)
	{
		Observer observer = this.GetObserver(false);
		if (observer == null)
		{
			fFOV = 65f;
			return false;
		}
		RoomCameraModifierData roomCameraModifierData = default(RoomCameraModifierData);
		if (this.OnCollectCameraModifications != null)
		{
			this.OnCollectCameraModifications(ref roomCameraModifierData);
		}
		fFOV = observer.cameraFOV + roomCameraModifierData.additiveFov;
		return true;
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0008AE64 File Offset: 0x00089064
	public void GetCameraParams(out CameraGripMode nCameraGripMode, out float fCameraGripScaling, out float fCameraGripTimeScaling)
	{
		nCameraGripMode = CameraGripMode.Stable;
		fCameraGripTimeScaling = (fCameraGripScaling = 0f);
		if (this.m_hMainCameraObserver != null)
		{
			this.m_hMainCameraObserver.GetCameraParams(out nCameraGripMode, out fCameraGripScaling, out fCameraGripTimeScaling);
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0008AE98 File Offset: 0x00089098
	public RoomCameraZone.AxisAlignedMovementType GetAxisAligedMovementType(bool bMiniViewCamera = false)
	{
		RoomCameraZone roomCameraZone = null;
		if (!bMiniViewCamera && this.m_hMainCameraObserver != null)
		{
			roomCameraZone = this.m_hMainCameraObserver.GetLastSnapZone();
		}
		if (bMiniViewCamera && this.m_hMiniViewObserver != null)
		{
			roomCameraZone = this.m_hMiniViewObserver.GetLastSnapZone();
		}
		if (!(roomCameraZone != null))
		{
			return RoomCameraZone.AxisAlignedMovementType.Enabled;
		}
		return roomCameraZone.axisAlignedMovement;
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x0008AEE8 File Offset: 0x000890E8
	public GlobalShaderParams.ShaderParamsOverride GetGlobalShaderParamsOverride(bool bMiniViewCamera = false)
	{
		if (bMiniViewCamera && this.m_hMiniViewObserver != null)
		{
			if (this.m_hMiniViewObserver.GetLastCameraZoneOverride() == RoomParent.CameraZoneOverride.Count && this.m_hMiniViewRenderModifierVolume != null && this.m_hMiniViewRenderModifierVolume.IsActive())
			{
				return this.m_hMiniViewRenderModifierVolume.shaderParamsOverride;
			}
			return this.m_hMiniViewObserver.GetGlobalShaderParamsOverride();
		}
		else
		{
			if (bMiniViewCamera || this.m_hMainCameraObserver == null)
			{
				return null;
			}
			if (this.m_hMainCameraObserver.GetLastCameraZoneOverride() == RoomParent.CameraZoneOverride.Count && this.m_hRenderModifierVolume != null && this.m_hRenderModifierVolume.IsActive())
			{
				return this.m_hRenderModifierVolume.shaderParamsOverride;
			}
			return this.m_hMainCameraObserver.GetGlobalShaderParamsOverride();
		}
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0008AF8E File Offset: 0x0008918E
	public bool TryGetGlobalShaderParamsOverride(bool bMiniViewCamera, out GlobalShaderParams.ShaderParamsOverride hOverrides)
	{
		hOverrides = this.GetGlobalShaderParamsOverride(bMiniViewCamera);
		return hOverrides != null;
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0008AFA0 File Offset: 0x000891A0
	public bool GetObserverOrthographicSize(out float fOrthographicSize)
	{
		if (this.m_hMainCameraObserver != null && this.m_hMainCameraObserver.GetObserverOrthographicSize(out fOrthographicSize))
		{
			RoomCameraModifierData roomCameraModifierData = default(RoomCameraModifierData);
			if (this.OnCollectCameraModifications != null)
			{
				this.OnCollectCameraModifications(ref roomCameraModifierData);
			}
			fOrthographicSize += roomCameraModifierData.additiveOrthoSize;
			return true;
		}
		fOrthographicSize = 0f;
		return false;
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x0008AFF5 File Offset: 0x000891F5
	public bool GetMiniViewGameViewModifiers(out RoomCameraModifier.GameViewModifiers gameViewModifiers)
	{
		if (this.m_hMiniViewObserver != null)
		{
			this.m_hMiniViewObserver.GetGameViewModifiers(out gameViewModifiers);
			return true;
		}
		gameViewModifiers = default(RoomCameraModifier.GameViewModifiers);
		return false;
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x0008B015 File Offset: 0x00089215
	public bool GetGameViewModifiers(out RoomCameraModifier.GameViewModifiers gameViewModifiers)
	{
		if (this.m_hMainCameraObserver != null)
		{
			this.m_hMainCameraObserver.GetGameViewModifiers(out gameViewModifiers);
			return true;
		}
		gameViewModifiers = default(RoomCameraModifier.GameViewModifiers);
		return false;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0008B035 File Offset: 0x00089235
	public bool GetAdditiveGameViewTransform(out Vector3 vTranslation, out Vector3 vRotation, out Vector3 vScale)
	{
		if (this.m_hMainCameraObserver != null)
		{
			this.m_hMainCameraObserver.GetAdditiveGameViewTransform(out vTranslation, out vRotation, out vScale);
			return true;
		}
		vTranslation = Vector3.zero;
		vRotation = Vector3.zero;
		vScale = Vector3.zero;
		return false;
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0008B071 File Offset: 0x00089271
	public bool GetCameraColliderParams(out bool bEnableCameraCollider)
	{
		if (this.m_hMainCameraObserver != null)
		{
			return this.m_hMainCameraObserver.GetCameraColliderParams(out bEnableCameraCollider);
		}
		bEnableCameraCollider = false;
		return false;
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x0008B08C File Offset: 0x0008928C
	public void SnapObserver(Vector3 vLoreleiPlayPos)
	{
		if (this.m_hMainCameraObserver != null)
		{
			this.m_hMainCameraObserver.Reset();
		}
		if (this.m_hMiniViewObserver != null)
		{
			this.m_hMiniViewObserver.Reset();
		}
		this.UpdateObserver(0f, 0f, true, vLoreleiPlayPos, false);
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x0008B0C7 File Offset: 0x000892C7
	private void UpdateDynamicCameraValues(Vector3 vLoreleiWorldPos, float fLerpValue, float fLerpLoreleiDirModifier)
	{
		RoomParent.UpdateDynamicCameraValues(this, this.m_hAllRoomCameraZones, vLoreleiWorldPos, fLerpValue, fLerpLoreleiDirModifier);
		if (this.m_bMiniViewScreenSpecificZoneActive)
		{
			RoomParent.UpdateDynamicCameraValues(this, this.m_hActiveMiniViewCameraZones, vLoreleiWorldPos, fLerpValue, fLerpLoreleiDirModifier);
		}
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x0008B0F0 File Offset: 0x000892F0
	private static void UpdateDynamicCameraValues(RoomParent hRoomParent, List<RoomCameraZone> hCameraZones, Vector3 vLoreleiWorldPos, float fLerpValue, float fLerpLoreleiDirModifier)
	{
		int i = 0;
		int count = hCameraZones.Count;
		while (i < count)
		{
			if (hCameraZones[i].GetRoomParent() == hRoomParent)
			{
				RoomParent.l_hRoomCameraZones.Add(hCameraZones[i]);
			}
			else
			{
				RoomParent.l_hNonRoomCameraZones.Add(hCameraZones[i]);
			}
			i++;
		}
		RoomCameraModifierData roomCameraModifierData = default(RoomCameraModifierData);
		if (hRoomParent.OnCollectCameraModifications != null)
		{
			hRoomParent.OnCollectCameraModifications(ref roomCameraModifierData);
		}
		if (hRoomParent.m_bMiniViewScreenSpecificZoneActive && hCameraZones == hRoomParent.m_hActiveMiniViewCameraZones && hCameraZones.Count > 0)
		{
			hRoomParent.ProcessModifiersForMiniViewScreenZone(hCameraZones[0], ref vLoreleiWorldPos, ref roomCameraModifierData);
		}
		if (RoomParent.l_hNonRoomCameraZones.Count > 0)
		{
			RoomCameraZone.UpdateDynamicCameraValues(RoomParent.l_hNonRoomCameraZones, vLoreleiWorldPos, ref roomCameraModifierData, fLerpValue, fLerpLoreleiDirModifier);
		}
		if (RoomParent.l_hRoomCameraZones.Count > 0)
		{
			hRoomParent.UpdateGlobalModifiers(vLoreleiWorldPos, ref roomCameraModifierData, fLerpValue);
			RoomCameraZone.UpdateDynamicCameraValues(RoomParent.l_hRoomCameraZones, vLoreleiWorldPos, ref roomCameraModifierData, fLerpValue, fLerpLoreleiDirModifier);
		}
		RoomParent.l_hRoomCameraZones.Clear();
		RoomParent.l_hNonRoomCameraZones.Clear();
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x0008B1E8 File Offset: 0x000893E8
	public void UpdateGlobalModifiers(Vector3 vLoreleiWorldPos, ref RoomCameraModifierData appendTo, float fLerpValue)
	{
		bool flag = false;
		RoomCameraModifierData roomCameraModifierData = default(RoomCameraModifierData);
		int i = 0;
		int count = this.m_hGlobalRoomCameraModifiers.Count;
		while (i < count)
		{
			this.m_hGlobalRoomCameraModifiers[i].AddParams(vLoreleiWorldPos, ref roomCameraModifierData);
			i++;
		}
		int j = 0;
		int count2 = this.m_hGlobalRoomCameraModifiers.Count;
		while (j < count2)
		{
			if (this.m_hGlobalRoomCameraModifiers[j].AddTimedParams(ref roomCameraModifierData))
			{
				flag = true;
			}
			j++;
		}
		if (flag)
		{
			this.m_globalModifiers.LerpTowards(ref roomCameraModifierData, 1f, true);
		}
		else
		{
			this.m_globalModifiers.LerpTowards(ref roomCameraModifierData, fLerpValue, this.snapModifierPostEffectValues);
		}
		appendTo.AppendFrom(ref this.m_globalModifiers);
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x0008B29C File Offset: 0x0008949C
	private void ProcessModifiersForMiniViewScreenZone(RoomCameraZone hRoomCameraZone, ref Vector3 vLoreleiWorldPos, ref RoomCameraModifierData modifier)
	{
		if (this.m_bMiniViewScreenSpecificZoneActive && this.m_hActiveMiniViewCameraZones.Contains(hRoomCameraZone))
		{
			RoomParent roomParent = hRoomCameraZone.GetRoomParent();
			if (this != roomParent)
			{
				if (hRoomCameraZone.FollowsLorelei())
				{
					modifier.additiveFollowLorelei = -Vector3.one * 1000f;
				}
				if (hRoomCameraZone.LooksAtLorelei())
				{
					modifier.additiveLookAtLorelei = -Vector3.one * 1000f;
				}
				vLoreleiWorldPos = RoomParent.RemapPositionBetweenSpaces(vLoreleiWorldPos, this, roomParent);
			}
		}
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x0008B328 File Offset: 0x00089528
	private void SnapDynamicCameraValues(Vector3 vLoreleiPos, RoomCameraZone hZone)
	{
		RoomCameraModifierData roomCameraModifierData = default(RoomCameraModifierData);
		if (this.OnCollectCameraModifications != null)
		{
			this.OnCollectCameraModifications(ref roomCameraModifierData);
		}
		this.ProcessModifiersForMiniViewScreenZone(hZone, ref vLoreleiPos, ref roomCameraModifierData);
		hZone.UpdateDynamicCameraValues(vLoreleiPos, ref roomCameraModifierData, 1f);
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0008B36C File Offset: 0x0008956C
	private void UpdateActiveMiniViewZones()
	{
		this.m_bMiniViewScreenSpecificZoneActive = false;
		this.m_hActiveMiniViewCameraZones.Clear();
		bool flag = false;
		if (!flag)
		{
			int i = 0;
			int count = this.m_hMiniViewScreens.Count;
			while (i < count)
			{
				MiniViewScreen miniViewScreen = this.m_hMiniViewScreens[i];
				if (miniViewScreen.IsValidAndActiveSpecifiedZone())
				{
					this.m_hActiveMiniViewCameraZones.Add(miniViewScreen.specifiedCameraZone);
					this.m_bMiniViewScreenSpecificZoneActive = true;
					flag = true;
					break;
				}
				i++;
			}
		}
		if (!flag && FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLaserAimMode() == LaserAim.MODE.FIRSTPERSON)
		{
			this.m_hActiveMiniViewCameraZones.AddRange(this.m_hRoomCameraZonesFirstPersonMiniView);
			flag = true;
		}
		if (!flag)
		{
			this.m_hActiveMiniViewCameraZones.AddRange(this.m_hRoomCameraZonesMiniView);
		}
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x0008B414 File Offset: 0x00089614
	private static void ProcessEnterExitCameraZoneList(Vector3 vLoreleiWorldPos, List<RoomCameraZone> hCheckCameraZones, List<RoomCameraZone> hInsideSnapZones)
	{
		RoomCameraZone roomCameraZone = null;
		int i = 0;
		int count = hCheckCameraZones.Count;
		while (i < count)
		{
			RoomCameraZone roomCameraZone2 = hCheckCameraZones[i];
			if (roomCameraZone2.snapToZone && roomCameraZone2.IsInside(vLoreleiWorldPos))
			{
				roomCameraZone = roomCameraZone2;
			}
			i++;
		}
		if (roomCameraZone != null)
		{
			hInsideSnapZones.AddUnique(roomCameraZone);
		}
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0008B464 File Offset: 0x00089664
	private void UpdateEnterExitCameraZones(Vector3 vLoreleiWorldPos)
	{
		List<RoomCameraZone> list;
		using (new SGScopedTempList<RoomCameraZone>(out list))
		{
			List<RoomCameraZone> list2;
			using (new SGScopedTempList<RoomCameraZone>(out list2))
			{
				int i = 0;
				int count = this.m_hAllRoomCameraZones.Count;
				while (i < count)
				{
					RoomCameraZone roomCameraZone = this.m_hAllRoomCameraZones[i];
					if (roomCameraZone.IsZoneEntered())
					{
						list2.Add(roomCameraZone);
					}
					i++;
				}
				RoomParent.ProcessEnterExitCameraZoneList(vLoreleiWorldPos, this.m_hRoomCameraZonesThirdPerson, list);
				RoomParent.ProcessEnterExitCameraZoneList(vLoreleiWorldPos, this.m_hActiveMiniViewCameraZones, list);
				int j = 0;
				int count2 = list2.Count;
				while (j < count2)
				{
					RoomCameraZone roomCameraZone2 = list2[j];
					if (!list.Contains(roomCameraZone2))
					{
						roomCameraZone2.OnLeaveZone();
					}
					j++;
				}
				int k = 0;
				int count3 = list.Count;
				while (k < count3)
				{
					RoomCameraZone roomCameraZone3 = list[k];
					if (!roomCameraZone3.IsZoneEntered())
					{
						roomCameraZone3.OnEnterZone();
					}
					k++;
				}
			}
		}
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0008B57C File Offset: 0x0008977C
	public void UpdateObserver(float fDeltaTime, float fSmoothDeltaTime, bool bSnap, Vector3 vLoreleiWorldPos, bool bIsPassiveLoop)
	{
		float num = (bSnap ? 1f : (fSmoothDeltaTime * this.roomCameraLerp));
		float num2 = (bSnap ? 1f : (fSmoothDeltaTime * this.offsetFlatXZLoreleiDirLerp));
		float num3 = 1f;
		if (!bSnap && LevelConfig.Active.gameplaySettings != null)
		{
			num3 = fSmoothDeltaTime * LevelConfig.Active.gameplaySettings.modifierVolumesLerp;
		}
		float num4 = (bIsPassiveLoop ? 0f : fDeltaTime);
		this.UpdateModifierVolumes(vLoreleiWorldPos, num4, bSnap, num3);
		this.UpdateRenderModifierVolumes(vLoreleiWorldPos, num4, bSnap, num3);
		this.UpdateActiveMiniViewZones();
		this.UpdateEnterExitCameraZones(vLoreleiWorldPos);
		int i = 0;
		int count = this.m_hAllRoomCameraModifiers.Count;
		while (i < count)
		{
			this.m_hAllRoomCameraModifiers[i].OnObserverUpdate(num4, bSnap);
			i++;
		}
		this.UpdateDynamicCameraValues(vLoreleiWorldPos, num, num2);
		if (this.m_hMainCameraObserver != null && this.m_hMiniViewObserver != null)
		{
			this.UpdateCameraZoneOverrides(fDeltaTime);
			this.m_hMiniViewObserver.Update(vLoreleiWorldPos, fSmoothDeltaTime, num, bSnap);
			if (this.m_hMiniViewObserver.GetLastCameraZoneOverride() == RoomParent.CameraZoneOverride.Count && this.m_hMiniViewRenderModifierVolume != null && this.m_hMiniViewRenderModifierVolume.IsActive() && this.m_hMiniViewRenderModifierVolume.renderSettingsOverride != null)
			{
				this.m_hMiniViewObserver.GetObserver().cameraFog = this.m_hMiniViewRenderModifierVolume.renderSettingsOverride;
			}
			this.m_hMainCameraObserver.Update(vLoreleiWorldPos, fSmoothDeltaTime, num, bSnap);
			if (this.m_hMainCameraObserver.GetLastCameraZoneOverride() == RoomParent.CameraZoneOverride.Count && this.m_hRenderModifierVolume != null && this.m_hRenderModifierVolume.IsActive() && this.m_hRenderModifierVolume.renderSettingsOverride != null)
			{
				this.m_hMainCameraObserver.GetObserver().cameraFog = this.m_hRenderModifierVolume.renderSettingsOverride;
			}
			RoomCameraZone lastSnapZone = this.m_hMainCameraObserver.GetLastSnapZone();
			RoomParent.l_hTempRoomCameraZoneList.Clear();
			if (lastSnapZone != null)
			{
				RoomParent.l_hTempRoomCameraZoneList.Add(lastSnapZone);
			}
			RoomCameraZone lastSnapZone2 = this.m_hMiniViewObserver.GetLastSnapZone();
			if (lastSnapZone2 != null)
			{
				RoomParent.l_hTempRoomCameraZoneList.Add(lastSnapZone2);
			}
			bool flag = false;
			for (int j = 0; j < this.m_hAllRoomCameraZones.Count; j++)
			{
				this.m_hAllRoomCameraZones[j].UpdateAutoObjects(RoomParent.l_hTempRoomCameraZoneList, ref flag);
			}
			this.UpdateMiniViewScreenAutoObjects(RoomParent.l_hTempRoomCameraZoneList, ref flag);
			RoomParent.l_hTempRoomCameraZoneList.Clear();
			if (flag)
			{
				SGFW.GameLogic.LevelLogic.OnCameraZoneStateChange();
			}
			if (OCU3EndingLogic.IsInitiated && OCU3EndingLogic.Instance.IsRunning())
			{
				OCU3EndingLogic.Instance.SetLoreleiCameraZone(lastSnapZone);
			}
			this.m_hReleasedCameraZoneOverrides.Clear();
			this.m_hReleasedMiniViewCameraZoneOverrides.Clear();
		}
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x0008B810 File Offset: 0x00089A10
	private void UpdateModifierVolumes(Vector3 vLoreleiWorldPos, float fDeltaTime, bool bSnap, float fLerpValue)
	{
		ModifierVolume.ModifierValues modifierValues = default(ModifierVolume.ModifierValues);
		int i = 0;
		int count = this.m_hModifierVolumes.Count;
		while (i < count)
		{
			ModifierVolume modifierVolume = this.m_hModifierVolumes[i];
			modifierVolume.OnUpdate(fDeltaTime, bSnap, vLoreleiWorldPos, fLerpValue);
			modifierVolume.AppendModifiers(ref modifierValues);
			i++;
		}
		this.m_modifierVolumeValues.LerpTowards(ref modifierValues, fLerpValue);
		int j = 0;
		int count2 = this.m_hModifierTransformTargets.Count;
		while (j < count2)
		{
			this.m_hModifierTransformTargets[j].OnUpdate(bSnap, fLerpValue);
			j++;
		}
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x0008B898 File Offset: 0x00089A98
	private void UpdateRenderModifierVolumes(Vector3 vLoreleiWorldPos, float fDeltaTime, bool bSnap, float fLerpValue)
	{
		RenderModifierVolume renderModifierVolume = null;
		RenderModifierVolume renderModifierVolume2 = null;
		int i = 0;
		int count = this.m_hRenderModifierVolumes.Count;
		while (i < count)
		{
			RenderModifierVolume renderModifierVolume3 = this.m_hRenderModifierVolumes[i];
			if (renderModifierVolume3.isActiveAndEnabled && renderModifierVolume3.GetBlendAmountRaw(vLoreleiWorldPos) > 0f)
			{
				if (renderModifierVolume3.miniViewModifier)
				{
					renderModifierVolume2 = renderModifierVolume3;
				}
				if (renderModifierVolume3.mainViewModifier)
				{
					renderModifierVolume = renderModifierVolume3;
				}
			}
			i++;
		}
		if (this.m_hRenderModifierVolume != renderModifierVolume)
		{
			if (this.m_hRenderModifierVolume != null)
			{
				this.m_hRenderModifierVolume.OnLeaveVolume(false);
			}
			this.m_hRenderModifierVolume = renderModifierVolume;
			if (this.m_hRenderModifierVolume != null)
			{
				this.m_hRenderModifierVolume.OnEnterVolume(bSnap);
			}
		}
		else if (this.m_hRenderModifierVolume != null)
		{
			this.m_hRenderModifierVolume.OnUpdate(fDeltaTime);
		}
		if (this.m_hMiniViewRenderModifierVolume != renderModifierVolume2)
		{
			if (this.m_hMiniViewRenderModifierVolume != null)
			{
				this.m_hMiniViewRenderModifierVolume.OnLeaveVolume(bSnap);
			}
			this.m_hMiniViewRenderModifierVolume = renderModifierVolume2;
			if (this.m_hMiniViewRenderModifierVolume != null)
			{
				this.m_hMiniViewRenderModifierVolume.OnEnterVolume(bSnap);
				return;
			}
		}
		else if (this.m_hMiniViewRenderModifierVolume != null)
		{
			this.m_hMiniViewRenderModifierVolume.OnUpdate(fDeltaTime);
		}
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0008B9C8 File Offset: 0x00089BC8
	private void UpdateMiniViewScreenAutoObjects(List<RoomCameraZone> hCameraZones, ref bool bActiveStateChanged)
	{
		int i = 0;
		int count = this.m_hMiniViewScreens.Count;
		while (i < count)
		{
			MiniViewScreen miniViewScreen = this.m_hMiniViewScreens[i];
			if (miniViewScreen.miniViewType == MiniViewScreen.MiniViewType.SpecifiedCameraZone && miniViewScreen.specifiedCameraZone != null)
			{
				miniViewScreen.specifiedCameraZone.UpdateAutoObjects(hCameraZones, ref bActiveStateChanged);
			}
			i++;
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0008BA20 File Offset: 0x00089C20
	public void GetObserverInfo(bool bMiniView, out RoomCameraZone hLastSnapZone, out RoomParent.CameraZoneOverride nOverrideType)
	{
		hLastSnapZone = null;
		nOverrideType = RoomParent.CameraZoneOverride.Count;
		if (bMiniView)
		{
			if (this.m_hMiniViewObserver != null)
			{
				hLastSnapZone = this.m_hMiniViewObserver.GetLastSnapZone();
				nOverrideType = this.m_hMiniViewObserver.GetLastCameraZoneOverride();
				return;
			}
		}
		else if (this.m_hMainCameraObserver != null)
		{
			hLastSnapZone = this.m_hMainCameraObserver.GetLastSnapZone();
			nOverrideType = this.m_hMainCameraObserver.GetLastCameraZoneOverride();
		}
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x0008BA7C File Offset: 0x00089C7C
	private void SetPosition(Vector3 vPosition)
	{
		if ((base.transform.localPosition - vPosition).magnitude > 0.0001f)
		{
			base.transform.localPosition = vPosition;
		}
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x0008BAB8 File Offset: 0x00089CB8
	public void SetPositionMode(bool bIsInEditMode)
	{
		if (bIsInEditMode)
		{
			if (!this.hasEditPos)
			{
				this.editPosition = base.transform.localPosition;
				this.hasEditPos = true;
			}
			else
			{
				this.SetPosition(this.editPosition);
			}
		}
		else if (!this.hasPlayPos)
		{
			this.playPosition = base.transform.localPosition;
			this.hasPlayPos = true;
		}
		else
		{
			this.SetPosition(this.playPosition);
		}
		this.m_nCurrentMode = (bIsInEditMode ? 1 : 0);
		this.m_bHasCachedPlayBounds = false;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x0008BB3A File Offset: 0x00089D3A
	public RoomParent.RoomCullingVisibility GetLastRoomCullingVisibility()
	{
		return this.m_nLastCullingVisibility;
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x0008BB44 File Offset: 0x00089D44
	public bool SetRoomCullingVisibility(bool bVisible)
	{
		RoomParent.RoomCullingVisibility roomCullingVisibility = (bVisible ? RoomParent.RoomCullingVisibility.Visible : RoomParent.RoomCullingVisibility.Invisible);
		if (this.m_nLastCullingVisibility != roomCullingVisibility)
		{
			this.m_nLastCullingVisibility = roomCullingVisibility;
			PoserHandler.Instance.OnRoomVisibilityChange(this, bVisible);
			return true;
		}
		return false;
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x0008BB78 File Offset: 0x00089D78
	public void SetAnimatorsEnabledState(bool bEnabled)
	{
		if (this.m_bAnimatorsEnabled == bEnabled)
		{
			return;
		}
		this.m_bAnimatorsEnabled = bEnabled;
		int i = 0;
		int count = this.m_hManagedAnimatorsInRoom.Count;
		while (i < count)
		{
			Animator animator = this.m_hManagedAnimatorsInRoom[i];
			if (animator != null)
			{
				animator.enabled = this.m_bAnimatorsEnabled;
			}
			i++;
		}
	}

	// Token: 0x04001356 RID: 4950
	[HideInInspector]
	public bool includeInProgress = true;

	// Token: 0x04001357 RID: 4951
	private static Dictionary<Transform, RoomParent> l_hRoomParentCache = new Dictionary<Transform, RoomParent>();

	// Token: 0x04001358 RID: 4952
	[NonSerialized]
	private RoomParent.RoomCameraZoneOverride[] m_hCameraZoneOverrides;

	// Token: 0x04001359 RID: 4953
	[NonSerialized]
	private RoomParent.RoomCameraZoneOverride[] m_hCameraZoneMiniViewOverrides;

	// Token: 0x0400135A RID: 4954
	private List<RoomCameraZone> m_hReleasedCameraZoneOverrides = new List<RoomCameraZone>(2);

	// Token: 0x0400135B RID: 4955
	private List<RoomCameraZone> m_hReleasedMiniViewCameraZoneOverrides = new List<RoomCameraZone>(2);

	// Token: 0x0400135C RID: 4956
	private int m_nCurrentMode = -1;

	// Token: 0x0400135D RID: 4957
	[Space(10f)]
	public RoomParent.RoomClimate roomClimate;

	// Token: 0x0400135E RID: 4958
	private AstarPath m_hAstarPathInstance;

	// Token: 0x0400135F RID: 4959
	private NavMeshGraph m_hNavMeshGraph;

	// Token: 0x04001360 RID: 4960
	public string roomName;

	// Token: 0x04001361 RID: 4961
	public string roomNameStatus;

	// Token: 0x04001362 RID: 4962
	public string roomNameTagOverride;

	// Token: 0x04001363 RID: 4963
	[Space(10f)]
	public string historyText;

	// Token: 0x04001364 RID: 4964
	public TransitionSettings onFirstEnterTransition;

	// Token: 0x04001365 RID: 4965
	private bool m_bHasConsumedOnFirstEnterTransition;

	// Token: 0x04001366 RID: 4966
	[Space(10f)]
	public RoomParent.MoveOnBeatCullingMode moveOnBeatCullMode;

	// Token: 0x04001367 RID: 4967
	public float moveOnBeatLoreleiDistanceCull = 8f;

	// Token: 0x04001368 RID: 4968
	[Space(10f)]
	public Vector3 editPosition;

	// Token: 0x04001369 RID: 4969
	public Vector3 playPosition;

	// Token: 0x0400136A RID: 4970
	[HideInInspector]
	public Bounds cullingBounds;

	// Token: 0x0400136B RID: 4971
	[Space(10f)]
	[HideInInspector]
	public bool forceNoCulling;

	// Token: 0x0400136C RID: 4972
	[HideInInspector]
	public List<RoomParent> adjacentRooms = new List<RoomParent>();

	// Token: 0x0400136D RID: 4973
	[Header("Visual Settings")]
	public CharacterVisualMode.Mode loreleiVisualMode;

	// Token: 0x0400136E RID: 4974
	public CharacterVisualMode.Mode rudiVisualMode = CharacterVisualMode.Mode.Hide;

	// Token: 0x0400136F RID: 4975
	[Space(10f)]
	public Vector3 mainDirectionalLightRotation = new Vector3(45f, 45f, 45f);

	// Token: 0x04001370 RID: 4976
	public Color mainDirectionalLightColor = new Color(0.9843137f, 1f, 1f, 1f);

	// Token: 0x04001371 RID: 4977
	[FormerlySerializedAs("defaultMaterialProperties")]
	public MaterialProperties defaultMaterialPropertiesA;

	// Token: 0x04001372 RID: 4978
	[FormerlySerializedAs("defaultMaterialProperties2")]
	public MaterialProperties defaultMaterialPropertiesB;

	// Token: 0x04001373 RID: 4979
	public MaterialProperties defaultMaterialPropertiesC;

	// Token: 0x04001374 RID: 4980
	public MaterialProperties defaultMaterialPropertiesD;

	// Token: 0x04001375 RID: 4981
	public Texture2D defaultOcclusionTexture;

	// Token: 0x04001376 RID: 4982
	public MaterialProperties backgroundMaterialProperties;

	// Token: 0x04001377 RID: 4983
	[Header("Control Settings")]
	public RoomParent.CONTROLS controlsInRoom;

	// Token: 0x04001378 RID: 4984
	[Header("Audio Settings")]
	public SGAudioSettings.StepSoundProfile defaultStepSound;

	// Token: 0x04001379 RID: 4985
	public SGScriptAudio ambientLoop = new SGScriptAudio();

	// Token: 0x0400137A RID: 4986
	public MusicPreset musicPreset;

	// Token: 0x0400137B RID: 4987
	[SGClampFloat(0f, 1f)]
	public float musicVolume = 1f;

	// Token: 0x0400137C RID: 4988
	[SGClampFloat(0f, 1f)]
	public float musicLowPass;

	// Token: 0x0400137D RID: 4989
	[Header("Camera Settings")]
	[InlineEditableScriptableObject]
	public FogSettings roomObserverFog;

	// Token: 0x0400137E RID: 4990
	public float roomCameraLerp = 8f;

	// Token: 0x0400137F RID: 4991
	public float roomCameraMaxSpeed = 5f;

	// Token: 0x04001380 RID: 4992
	public float roomCameraMaxAcceleration = 10f;

	// Token: 0x04001381 RID: 4993
	public float roomCameraMinTimeBetweenSnap = 0.5f;

	// Token: 0x04001382 RID: 4994
	public float offsetFlatXZLoreleiDirLerp = 3f;

	// Token: 0x04001383 RID: 4995
	public bool showRoomCameraZonesInSceneView = true;

	// Token: 0x04001384 RID: 4996
	[Header("Modifier Settings")]
	public bool snapModifierPostEffectValues;

	// Token: 0x04001385 RID: 4997
	[HideInInspector]
	public bool developerNotesFoldOut;

	// Token: 0x04001386 RID: 4998
	[HideInInspector]
	public string developerNotesComments = string.Empty;

	// Token: 0x04001387 RID: 4999
	[Header("Generated")]
	public Mesh navMesh;

	// Token: 0x04001388 RID: 5000
	[Header("Map Info")]
	public FuzzyMap.MapRoomReference mapLink;

	// Token: 0x04001389 RID: 5001
	public RoomParent useMapLinkFromRoom;

	// Token: 0x0400138A RID: 5002
	private RoomParent.CameraZoneObserver m_hMiniViewObserver;

	// Token: 0x0400138B RID: 5003
	private RoomParent.CameraZoneObserver m_hMainCameraObserver;

	// Token: 0x0400138C RID: 5004
	private List<RoomCameraZone> m_hAllRoomCameraZones = new List<RoomCameraZone>();

	// Token: 0x0400138D RID: 5005
	private List<RoomCameraModifier> m_hAllRoomCameraModifiers = new List<RoomCameraModifier>();

	// Token: 0x0400138E RID: 5006
	private List<RoomCameraModifier> m_hGlobalRoomCameraModifiers = new List<RoomCameraModifier>();

	// Token: 0x0400138F RID: 5007
	private RoomCameraModifierData m_globalModifiers;

	// Token: 0x04001390 RID: 5008
	private List<RoomCameraZone> m_hRoomCameraZonesThirdPerson = new List<RoomCameraZone>();

	// Token: 0x04001391 RID: 5009
	private List<RoomCameraModifier> m_hRoomCameraBlenders = new List<RoomCameraModifier>();

	// Token: 0x04001392 RID: 5010
	private List<RoomCameraZone> m_hRoomCameraZonesMiniView = new List<RoomCameraZone>();

	// Token: 0x04001393 RID: 5011
	private List<RoomCameraZone> m_hRoomCameraZonesFirstPersonMiniView = new List<RoomCameraZone>();

	// Token: 0x04001394 RID: 5012
	private List<RoomCameraZone> m_hActiveMiniViewCameraZones = new List<RoomCameraZone>();

	// Token: 0x04001395 RID: 5013
	private bool m_bMiniViewScreenSpecificZoneActive;

	// Token: 0x04001396 RID: 5014
	private List<ModifierVolume> m_hModifierVolumes = new List<ModifierVolume>();

	// Token: 0x04001397 RID: 5015
	private List<RenderModifierVolume> m_hRenderModifierVolumes = new List<RenderModifierVolume>();

	// Token: 0x04001398 RID: 5016
	private List<ModifierVolume_TransformTarget> m_hModifierTransformTargets = new List<ModifierVolume_TransformTarget>();

	// Token: 0x04001399 RID: 5017
	private ModifierVolume.ModifierValues m_modifierVolumeValues;

	// Token: 0x0400139A RID: 5018
	private int m_nCameraFacingCullMasks;

	// Token: 0x0400139B RID: 5019
	private List<CameraFacing> m_hCameraFacingTransforms = new List<CameraFacing>();

	// Token: 0x0400139C RID: 5020
	private CameraFacing.TransformJob m_hCameraFacingJob;

	// Token: 0x0400139D RID: 5021
	private List<CutsceneTrigger> m_hOnEnterRoomTriggers = new List<CutsceneTrigger>();

	// Token: 0x0400139E RID: 5022
	private List<MiniViewScreen> m_hMiniViewScreens = new List<MiniViewScreen>();

	// Token: 0x0400139F RID: 5023
	[NonSerialized]
	public bool stepSoundZonesFoldOut;

	// Token: 0x040013A0 RID: 5024
	[HideInInspector]
	public List<RoomParent.SoundZone> stepSoundZones = new List<RoomParent.SoundZone>();

	// Token: 0x040013A1 RID: 5025
	[NonSerialized]
	public bool editBoundsFoldOut;

	// Token: 0x040013A2 RID: 5026
	[HideInInspector]
	public List<Bounds> editBounds = new List<Bounds>();

	// Token: 0x040013A3 RID: 5027
	[HideInInspector]
	public bool hasEditPos;

	// Token: 0x040013A4 RID: 5028
	[HideInInspector]
	public bool hasPlayPos;

	// Token: 0x040013A5 RID: 5029
	public List<RoomParent.MapZone> mapZones = new List<RoomParent.MapZone>();

	// Token: 0x040013A6 RID: 5030
	private int m_nRoomID = -1;

	// Token: 0x040013A7 RID: 5031
	private float m_fTimeInRoom;

	// Token: 0x040013A8 RID: 5032
	private List<Observer> m_hObserversInRoom;

	// Token: 0x040013A9 RID: 5033
	private RoomObjectCollection m_hRoomObjects = new RoomObjectCollection();

	// Token: 0x040013AA RID: 5034
	private List<MoveOnBeat> m_hMoveOnBeatsInRoom = new List<MoveOnBeat>();

	// Token: 0x040013AB RID: 5035
	private MoveOnBeat.SectionManager m_hSectionManager = new MoveOnBeat.SectionManager();

	// Token: 0x040013AC RID: 5036
	private MoveOnBeat.HierarchyHandler m_hMoveOnBeatHierarchyHandler = new MoveOnBeat.HierarchyHandler();

	// Token: 0x040013AD RID: 5037
	private List<RoomAudio> m_hRoomAudioInRoom = new List<RoomAudio>();

	// Token: 0x040013AE RID: 5038
	private List<SubTrackModifier> m_hSubTrackModifiersInRoom = new List<SubTrackModifier>();

	// Token: 0x040013AF RID: 5039
	private List<Door> m_hDoorsInRoom = new List<Door>();

	// Token: 0x040013B0 RID: 5040
	private List<Poser> m_hPosersInRoom = new List<Poser>();

	// Token: 0x040013B1 RID: 5041
	private List<PuzzleView> m_hPuzzleViewsInRoom = new List<PuzzleView>();

	// Token: 0x040013B2 RID: 5042
	private List<IRoomPuzzleLogic> m_hRoomPuzzlesInRoom = new List<IRoomPuzzleLogic>();

	// Token: 0x040013B3 RID: 5043
	private List<Interact> m_hLaserInteractsInRoom = new List<Interact>();

	// Token: 0x040013B4 RID: 5044
	private List<Interact> m_hOnEnterRoomInteracts = new List<Interact>();

	// Token: 0x040013B5 RID: 5045
	private List<Interact> m_hPointOfInterestInteracts = new List<Interact>();

	// Token: 0x040013B6 RID: 5046
	private List<LaserDetector> m_hLaserDetectorsInRoom = new List<LaserDetector>();

	// Token: 0x040013B7 RID: 5047
	private Bounds m_cachedPlayBounds;

	// Token: 0x040013B8 RID: 5048
	private bool m_bHasCachedPlayBounds;

	// Token: 0x040013B9 RID: 5049
	private bool m_bHasVisitedRoom;

	// Token: 0x040013BA RID: 5050
	public Action<RoomParent, bool> OnRoomVisitedStateChange;

	// Token: 0x040013BB RID: 5051
	private RoomParent.RoomCullingVisibility m_nLastCullingVisibility;

	// Token: 0x040013BC RID: 5052
	private List<Animator> m_hManagedAnimatorsInRoom = new List<Animator>();

	// Token: 0x040013BD RID: 5053
	private bool m_bAnimatorsEnabled = true;

	// Token: 0x040013BE RID: 5054
	private RenderModifierVolume m_hRenderModifierVolume;

	// Token: 0x040013BF RID: 5055
	private RenderModifierVolume m_hMiniViewRenderModifierVolume;

	// Token: 0x040013C0 RID: 5056
	private bool m_bUpdateMoveOnBeatInPassiveLoop;

	// Token: 0x040013C1 RID: 5057
	public RoomParent.AddDynamicValuesCallback OnCollectCameraModifications;

	// Token: 0x040013C2 RID: 5058
	public RoomParent.ResetCallback OnResetCallback;

	// Token: 0x040013C3 RID: 5059
	public RoomParent.UpdateCallback OnUpdateCallback;

	// Token: 0x040013C4 RID: 5060
	public RoomParent.UpdateCallback OnPassiveUpdateCallback;

	// Token: 0x040013C5 RID: 5061
	public RoomParent.EnterRoomCallback OnEnterRoomCallback;

	// Token: 0x040013C6 RID: 5062
	public RoomParent.LeaveRoomCallback OnLeaveRoomCallback;

	// Token: 0x040013C7 RID: 5063
	private static List<Bounds> l_hTempBoundsList = new List<Bounds>(16);

	// Token: 0x040013C8 RID: 5064
	public static List<RoomCameraZone> l_hTempRoomCameraZoneList = new List<RoomCameraZone>(16);

	// Token: 0x040013C9 RID: 5065
	private static List<Seeker> l_hSeekerCache = new List<Seeker>();

	// Token: 0x040013CA RID: 5066
	private static List<NavmeshCut> l_hNavMeshCutCache = new List<NavmeshCut>();

	// Token: 0x040013CB RID: 5067
	private static readonly NNConstraint l_hCachedNoneConstraint = NNConstraint.None;

	// Token: 0x040013CC RID: 5068
	private static List<RoomCameraZone> l_hRoomCameraZones = new List<RoomCameraZone>(64);

	// Token: 0x040013CD RID: 5069
	private static List<RoomCameraZone> l_hNonRoomCameraZones = new List<RoomCameraZone>(64);

	// Token: 0x020003DC RID: 988
	public enum RoomClimate
	{
		// Token: 0x040028A6 RID: 10406
		Indoors,
		// Token: 0x040028A7 RID: 10407
		Outdoors
	}

	// Token: 0x020003DD RID: 989
	public enum MoveOnBeatCullingMode
	{
		// Token: 0x040028A9 RID: 10409
		AlwaysUpdate,
		// Token: 0x040028AA RID: 10410
		LoreleiDistance,
		// Token: 0x040028AB RID: 10411
		FrustumCulling,
		// Token: 0x040028AC RID: 10412
		Sectioned
	}

	// Token: 0x020003DE RID: 990
	[Serializable]
	public class MapZone
	{
		// Token: 0x040028AD RID: 10413
		public Bounds bounds;

		// Token: 0x040028AE RID: 10414
		public FuzzyMap.MapRoomReference mapRoom;

		// Token: 0x040028AF RID: 10415
		[NonSerialized]
		public bool m_bVisited;
	}

	// Token: 0x020003DF RID: 991
	public class ROOMPARENTSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001EA2 RID: 7842 RVA: 0x000EF960 File Offset: 0x000EDB60
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bHasVisitedRoom);
			hBinaryWriter.Write(this.bHasConsumedOnFirstEnterTransition);
			hBinaryWriter.Write(this.hConsumableCameraZones.Count);
			int i = 0;
			int count = this.hConsumableCameraZones.Count;
			while (i < count)
			{
				RoomParent.ROOMPARENTSTATE.ConsumableCameraZone consumableCameraZone = this.hConsumableCameraZones[i];
				hObjectLookup.WriteReference(hBinaryWriter, consumableCameraZone.hCameraZone.gameObject);
				hBinaryWriter.Write(consumableCameraZone.bConsumed);
				i++;
			}
			hBinaryWriter.Write(this.hConsumableCameraModifiers.Count);
			int j = 0;
			int count2 = this.hConsumableCameraModifiers.Count;
			while (j < count2)
			{
				RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier consumableCameraModifier = this.hConsumableCameraModifiers[j];
				hObjectLookup.WriteReference(hBinaryWriter, consumableCameraModifier.hCameraModifier.gameObject);
				hBinaryWriter.Write(consumableCameraModifier.bConsumed);
				j++;
			}
			hBinaryWriter.Write(this.hVisitedMapZones.Count);
			int k = 0;
			int count3 = this.hVisitedMapZones.Count;
			while (k < count3)
			{
				RoomParent.ROOMPARENTSTATE.VisitedMapZone visitedMapZone = this.hVisitedMapZones[k];
				hBinaryWriter.Write(visitedMapZone.m_sPrefabLocTag);
				hBinaryWriter.Write(visitedMapZone.m_sGUID);
				k++;
			}
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x000EFA8C File Offset: 0x000EDC8C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bHasVisitedRoom = hBinaryReader.ReadBoolean();
			this.bHasConsumedOnFirstEnterTransition = hBinaryReader.ReadBoolean();
			int num = hBinaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = hObjectLookup.ReadReference(hBinaryReader);
				bool flag = hBinaryReader.ReadBoolean();
				RoomCameraZone roomCameraZone;
				if (gameObject != null && gameObject.TryGetComponent<RoomCameraZone>(out roomCameraZone))
				{
					RoomParent.ROOMPARENTSTATE.ConsumableCameraZone consumableCameraZone = default(RoomParent.ROOMPARENTSTATE.ConsumableCameraZone);
					consumableCameraZone.hCameraZone = roomCameraZone;
					consumableCameraZone.bConsumed = flag;
					this.hConsumableCameraZones.Add(consumableCameraZone);
				}
			}
			int num2 = hBinaryReader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				GameObject gameObject2 = hObjectLookup.ReadReference(hBinaryReader);
				bool flag2 = hBinaryReader.ReadBoolean();
				RoomCameraModifier roomCameraModifier;
				if (gameObject2 != null && gameObject2.TryGetComponent<RoomCameraModifier>(out roomCameraModifier))
				{
					RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier consumableCameraModifier = default(RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier);
					consumableCameraModifier.hCameraModifier = roomCameraModifier;
					consumableCameraModifier.bConsumed = flag2;
					this.hConsumableCameraModifiers.Add(consumableCameraModifier);
				}
			}
			int num3 = hBinaryReader.ReadInt32();
			int k = 0;
			int num4 = num3;
			while (k < num4)
			{
				RoomParent.ROOMPARENTSTATE.VisitedMapZone visitedMapZone = default(RoomParent.ROOMPARENTSTATE.VisitedMapZone);
				visitedMapZone.m_sPrefabLocTag = hBinaryReader.ReadString();
				visitedMapZone.m_sGUID = hBinaryReader.ReadString();
				this.hVisitedMapZones.Add(visitedMapZone);
				k++;
			}
		}

		// Token: 0x040028B0 RID: 10416
		public bool bHasVisitedRoom;

		// Token: 0x040028B1 RID: 10417
		public bool bHasConsumedOnFirstEnterTransition;

		// Token: 0x040028B2 RID: 10418
		public List<RoomParent.ROOMPARENTSTATE.ConsumableCameraZone> hConsumableCameraZones = new List<RoomParent.ROOMPARENTSTATE.ConsumableCameraZone>(4);

		// Token: 0x040028B3 RID: 10419
		public List<RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier> hConsumableCameraModifiers = new List<RoomParent.ROOMPARENTSTATE.ConsumableCameraModifier>(4);

		// Token: 0x040028B4 RID: 10420
		public List<RoomParent.ROOMPARENTSTATE.VisitedMapZone> hVisitedMapZones = new List<RoomParent.ROOMPARENTSTATE.VisitedMapZone>(4);

		// Token: 0x0200051C RID: 1308
		public struct ConsumableCameraZone
		{
			// Token: 0x04002F97 RID: 12183
			public RoomCameraZone hCameraZone;

			// Token: 0x04002F98 RID: 12184
			public bool bConsumed;
		}

		// Token: 0x0200051D RID: 1309
		public struct ConsumableCameraModifier
		{
			// Token: 0x04002F99 RID: 12185
			public RoomCameraModifier hCameraModifier;

			// Token: 0x04002F9A RID: 12186
			public bool bConsumed;
		}

		// Token: 0x0200051E RID: 1310
		public struct VisitedMapZone
		{
			// Token: 0x04002F9B RID: 12187
			public string m_sPrefabLocTag;

			// Token: 0x04002F9C RID: 12188
			public string m_sGUID;
		}
	}

	// Token: 0x020003E0 RID: 992
	[Serializable]
	public class SoundZone
	{
		// Token: 0x06001EA5 RID: 7845 RVA: 0x000EFBE8 File Offset: 0x000EDDE8
		public SoundZone()
		{
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000EFC48 File Offset: 0x000EDE48
		public SoundZone(RoomParent.SoundZone hCopyFrom)
		{
			this.bounds = hCopyFrom.bounds;
			this.stepSoundProfile = hCopyFrom.stepSoundProfile;
			this.requiredFlag = hCopyFrom.requiredFlag;
			this.blockingFlag = hCopyFrom.blockingFlag;
		}

		// Token: 0x040028B5 RID: 10421
		public Bounds bounds = new Bounds(Vector3.up * 1.25f, new Vector3(2f, 2.5f, 2f));

		// Token: 0x040028B6 RID: 10422
		public SGAudioSettings.StepSoundProfile stepSoundProfile;

		// Token: 0x040028B7 RID: 10423
		public string requiredFlag = string.Empty;

		// Token: 0x040028B8 RID: 10424
		public string blockingFlag = string.Empty;

		// Token: 0x040028B9 RID: 10425
		[NonSerialized]
		public bool isZoneActive = true;
	}

	// Token: 0x020003E1 RID: 993
	public enum CameraZoneOverride
	{
		// Token: 0x040028BB RID: 10427
		Interact,
		// Token: 0x040028BC RID: 10428
		Cutscene,
		// Token: 0x040028BD RID: 10429
		Respawn,
		// Token: 0x040028BE RID: 10430
		Count
	}

	// Token: 0x020003E2 RID: 994
	public enum RoomCullingVisibility
	{
		// Token: 0x040028C0 RID: 10432
		Unknown,
		// Token: 0x040028C1 RID: 10433
		Visible,
		// Token: 0x040028C2 RID: 10434
		Invisible
	}

	// Token: 0x020003E3 RID: 995
	public class RoomCameraZoneOverride
	{
		// Token: 0x06001EA7 RID: 7847 RVA: 0x000EFCD6 File Offset: 0x000EDED6
		public void Clear()
		{
			this.m_hCameraZone = null;
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000EFCDF File Offset: 0x000EDEDF
		public void SetOverrideZone(RoomCameraZone hOverrideZone, float fDuration = 3.4028235E+38f)
		{
			this.m_bFirstFrame = true;
			this.m_fDuration = fDuration;
			this.m_hCameraZone = hOverrideZone;
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000EFCF6 File Offset: 0x000EDEF6
		public RoomCameraZone GetOverrideZone()
		{
			return this.m_hCameraZone;
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000EFCFE File Offset: 0x000EDEFE
		public bool IsReleasePending()
		{
			return this.m_fDuration < 0f && this.m_hCameraZone != null;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000EFD1B File Offset: 0x000EDF1B
		public void OnUpdate(float fDeltaTime)
		{
			if (this.IsReleasePending())
			{
				this.Clear();
				return;
			}
			if (!this.m_bFirstFrame)
			{
				this.m_fDuration -= fDeltaTime;
				return;
			}
			this.m_bFirstFrame = false;
		}

		// Token: 0x040028C3 RID: 10435
		private bool m_bFirstFrame;

		// Token: 0x040028C4 RID: 10436
		private float m_fDuration = float.MaxValue;

		// Token: 0x040028C5 RID: 10437
		private RoomCameraZone m_hCameraZone;
	}

	// Token: 0x020003E4 RID: 996
	public enum CONTROLS
	{
		// Token: 0x040028C7 RID: 10439
		Normal,
		// Token: 0x040028C8 RID: 10440
		Tank
	}

	// Token: 0x020003E5 RID: 997
	// (Invoke) Token: 0x06001EAE RID: 7854
	public delegate void AddDynamicValuesCallback(ref RoomCameraModifierData modifierData);

	// Token: 0x020003E6 RID: 998
	// (Invoke) Token: 0x06001EB2 RID: 7858
	public delegate void ResetCallback();

	// Token: 0x020003E7 RID: 999
	// (Invoke) Token: 0x06001EB6 RID: 7862
	public delegate void UpdateCallback(float fDeltaTime);

	// Token: 0x020003E8 RID: 1000
	// (Invoke) Token: 0x06001EBA RID: 7866
	public delegate void PassiveUpdateCallback(float fDeltaTime);

	// Token: 0x020003E9 RID: 1001
	// (Invoke) Token: 0x06001EBE RID: 7870
	public delegate void EnterRoomCallback(RoomParent hCurrentRoom);

	// Token: 0x020003EA RID: 1002
	// (Invoke) Token: 0x06001EC2 RID: 7874
	public delegate void LeaveRoomCallback(RoomParent hCurrentRoom);

	// Token: 0x020003EB RID: 1003
	public class RoomMusicModifier
	{
		// Token: 0x06001EC5 RID: 7877 RVA: 0x000EFD5D File Offset: 0x000EDF5D
		public static void Reset(RoomParent.RoomMusicModifier hModifier)
		{
			hModifier.hRoomParent = null;
			hModifier.fAdditiveVolume = 0f;
			hModifier.fAdditiveReverb = 0f;
			hModifier.fAdditiveLowPass = 0f;
			hModifier.fSubTrackAdditiveVolume = 0f;
		}

		// Token: 0x040028C9 RID: 10441
		public RoomParent hRoomParent;

		// Token: 0x040028CA RID: 10442
		public float fAdditiveVolume;

		// Token: 0x040028CB RID: 10443
		public float fAdditiveReverb;

		// Token: 0x040028CC RID: 10444
		public float fAdditiveLowPass;

		// Token: 0x040028CD RID: 10445
		public float fSubTrackAdditiveVolume;
	}

	// Token: 0x020003EC RID: 1004
	private class CameraZoneObserver
	{
		// Token: 0x06001EC7 RID: 7879 RVA: 0x000EFD9A File Offset: 0x000EDF9A
		public RoomParent.CameraZoneOverride GetLastCameraZoneOverride()
		{
			return this.m_nLastCameraZoneOverride;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x000EFDA2 File Offset: 0x000EDFA2
		public RoomCameraZone GetLastSnapZone()
		{
			return this.m_hLastSnapZone;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x000EFDAA File Offset: 0x000EDFAA
		public Observer GetObserver()
		{
			return this.m_hLocalObserver;
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x000EFDB4 File Offset: 0x000EDFB4
		public CameraZoneObserver(RoomParent hRoomParent, bool bIsMiniViewObserver)
		{
			this.m_bIsMiniView = bIsMiniViewObserver;
			this.m_hRoomParent = hRoomParent;
			GameObject gameObject = new GameObject(bIsMiniViewObserver ? "Observer_MiniView" : "Observer_MainCamera");
			gameObject.transform.SetParent(this.m_hRoomParent.transform, false);
			this.m_hLocalObserver = gameObject.AddComponent<Observer>();
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x000EFE1F File Offset: 0x000EE01F
		public void GetGameViewModifiers(out RoomCameraModifier.GameViewModifiers gameViewModifiers)
		{
			gameViewModifiers = this.m_gameViewModifiers;
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x000EFE2D File Offset: 0x000EE02D
		public void GetAdditiveGameViewTransform(out Vector3 vTranslation, out Vector3 vRotation, out Vector3 vScale)
		{
			vTranslation = this.m_gameViewModifiers.additiveTranslateGameView;
			vRotation = this.m_gameViewModifiers.additiveRotateGameView;
			vScale = this.m_gameViewModifiers.additiveScaleGameView;
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x000EFE62 File Offset: 0x000EE062
		public void GetCameraParams(out CameraGripMode nCameraGripMode, out float fCameraGripScaling, out float fCameraGripTimeScaling)
		{
			this.m_hLocalObserver.GetCameraParams(out nCameraGripMode, out fCameraGripScaling, out fCameraGripTimeScaling);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000EFE72 File Offset: 0x000EE072
		public GlobalShaderParams.ShaderParamsOverride GetGlobalShaderParamsOverride()
		{
			return this.m_lastCameraData.m_hShaderParamsOverride;
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000EFE7F File Offset: 0x000EE07F
		public bool GetObserverOrthographicSize(out float fOrthographicSize)
		{
			fOrthographicSize = this.m_fCameraOrthographicSize;
			return this.m_hLocalObserver != null && this.m_hLocalObserver.cameraFOV == 0f;
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000EFEAB File Offset: 0x000EE0AB
		public bool GetCameraColliderParams(out bool bEnableCameraCollider)
		{
			bEnableCameraCollider = this.m_bEnableCameraCollider;
			return this.m_hLocalObserver != null;
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000EFEC1 File Offset: 0x000EE0C1
		public void Reset()
		{
			this.m_fTimeSinceLastSnap = float.MaxValue;
			this.m_hLastSnapZone = null;
			this.m_bInitializedLastCameraData = false;
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000EFEDC File Offset: 0x000EE0DC
		private bool GetCameraTransformWorld(List<RoomCameraZone> hCameraZones, Vector3 vPlayPos, ref RoomCameraZoneData cameraData, out RoomCameraZone hSnapToZone)
		{
			if (!this.m_bInitializedLastCameraData)
			{
				this.m_bInitializedLastCameraData = true;
				if (hCameraZones.Count > 0)
				{
					this.m_lastCameraData = hCameraZones[0].GetWorldCameraData(true);
					RoomCameraZone.GetCameraTransformWorld_Snap(hCameraZones, vPlayPos, this.m_lastCameraData, ref cameraData);
					this.m_lastCameraData = cameraData;
				}
			}
			if (hCameraZones.Count > 0)
			{
				return RoomCameraZone.GetCameraTransformWorld(hCameraZones, vPlayPos, this.m_lastCameraData, ref cameraData, out hSnapToZone);
			}
			hSnapToZone = null;
			return false;
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x000EFF50 File Offset: 0x000EE150
		public void Update(Vector3 vLoreleiPlayPos, float fDeltaTime, float fLerpValue, bool bSnap)
		{
			FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
			RoomCameraZoneData roomCameraZoneData = default(RoomCameraZoneData);
			this.m_fTimeSinceLastSnap += fDeltaTime;
			RoomCameraZone roomCameraZone = this.m_hLastSnapZone;
			List<RoomCameraZone> list = this.m_hRoomParent.m_hRoomCameraZonesThirdPerson;
			if (this.m_bIsMiniView)
			{
				list = this.m_hRoomParent.m_hActiveMiniViewCameraZones;
			}
			RoomCameraZone.l_bForceLoreleiInside = this.m_bIsMiniView && this.m_hRoomParent.m_bMiniViewScreenSpecificZoneActive;
			bool flag = this.GetCameraTransformWorld(list, vLoreleiPlayPos, ref roomCameraZoneData, out roomCameraZone);
			RoomCameraZone.l_bForceLoreleiInside = false;
			bool flag2 = false;
			if (this.m_bIsMiniView)
			{
				if (this.m_hRoomParent.m_bMiniViewScreenSpecificZoneActive && list.Count > 0)
				{
					flag2 = true;
				}
				else
				{
					int i = 0;
					int count = list.Count;
					while (i < count)
					{
						if (list[i].IsInside(vLoreleiPlayPos))
						{
							flag2 = true;
							break;
						}
						i++;
					}
				}
			}
			bool flag3 = false;
			RoomCameraZone roomCameraZone2;
			RoomParent.CameraZoneOverride cameraZoneOverride;
			if (this.m_hRoomParent.GetCameraZoneOverride(this.m_bIsMiniView, out roomCameraZone2, out cameraZoneOverride))
			{
				flag = true;
				flag2 = this.m_bIsMiniView;
				roomCameraZone = roomCameraZone2;
				this.m_fTimeSinceLastSnap = float.MaxValue;
				roomCameraZoneData = roomCameraZone.GetWorldCameraData(true);
				flag3 = true;
				if (cameraZoneOverride != RoomParent.CameraZoneOverride.Interact)
				{
					if (cameraZoneOverride == RoomParent.CameraZoneOverride.Cutscene)
					{
						fLerpValue = 1f;
						uint runningCutsceneHandle = CutsceneHandler.Instance.GetRunningCutsceneHandle();
						if (this.m_hLastSnapZone == roomCameraZone && this.m_nLastCutsceneHandle != runningCutsceneHandle)
						{
							this.m_hLastSnapZone = null;
						}
						this.m_nLastCutsceneHandle = runningCutsceneHandle;
					}
				}
				else if (this.m_hLastSnapZone != roomCameraZone)
				{
					bool flag4 = false;
					levelLogic.OnHierarchyBecomeVisible(roomCameraZone.transform);
					roomCameraZone.UpdateAutoObjects(true, ref flag4);
				}
			}
			else if (this.m_hRoomParent.IsCameraZoneOverrideReleased(this.m_bIsMiniView, this.m_hLastSnapZone))
			{
				flag3 = true;
				if (this.m_hLastSnapZone != null && this.m_hLastSnapZone.overrideExitTransition != null)
				{
					if (this.m_bIsMiniView)
					{
						levelLogic.SetMiniViewTransition(this.m_hLastSnapZone.overrideExitTransition, FuzzyTransition.TransitionType.Generic, 0f);
					}
					else
					{
						levelLogic.SetGameViewTransition(this.m_hLastSnapZone.overrideExitTransition, FuzzyTransition.TransitionType.Generic, 0f);
					}
					this.m_hLastSnapZone.overrideExitTransition = null;
				}
			}
			int num = 0;
			if (!flag)
			{
				this.m_hLastSnapZone = null;
			}
			if (flag)
			{
				RoomParent.ApplyZoneBlending(this.m_hRoomParent.m_hRoomCameraBlenders, vLoreleiPlayPos, ref roomCameraZoneData);
				Vector3 vector = roomCameraZoneData.m_vPosition;
				Quaternion quaternion = roomCameraZoneData.m_qRotation;
				float num2 = roomCameraZoneData.m_fFOV;
				float num3 = roomCameraZoneData.m_fOrthographicSize;
				CameraGripMode cameraGripMode = roomCameraZoneData.m_nCameraGripMode;
				float num4 = roomCameraZoneData.m_fCameraGripScaling;
				float num5 = roomCameraZoneData.m_fCameraGripTimeScaling;
				bool flag5 = roomCameraZoneData.m_bEnableCameraCollider;
				RoomCameraModifier.GameViewModifiers gameViewModifiers = roomCameraZoneData.m_gameViewModifier;
				if (bSnap)
				{
					this.m_fTimeSinceLastSnap = this.m_hRoomParent.roomCameraMinTimeBetweenSnap + fDeltaTime;
					if (roomCameraZone != this.m_hLastSnapZone)
					{
						levelLogic.OnCameraZoneChange(this.m_hRoomParent, this.m_hLastSnapZone, roomCameraZone);
						this.m_hRoomParent.m_hRoomObjects.OnCameraSnap(this.m_bIsMiniView);
					}
					this.m_hLastSnapZone = roomCameraZone;
				}
				if (!bSnap && this.m_hLastSnapZone != roomCameraZone && this.m_fTimeSinceLastSnap > this.m_hRoomParent.roomCameraMinTimeBetweenSnap)
				{
					bool flag6 = false;
					if (roomCameraZone != null && roomCameraZone.snapDynamicValuesOnEnter)
					{
						flag6 = true;
					}
					levelLogic.OnCameraZoneChange(this.m_hRoomParent, this.m_hLastSnapZone, roomCameraZone);
					this.m_hRoomParent.m_hRoomObjects.OnCameraSnap(this.m_bIsMiniView);
					bSnap = true;
					this.m_fTimeSinceLastSnap = 0f;
					if (roomCameraZone != null && roomCameraZone.forceNoValueSnapOnEnter)
					{
						bSnap = false;
						roomCameraZoneData = roomCameraZone.GetWorldCameraData(true);
						this.m_fTimeSinceLastSnap = this.m_hRoomParent.roomCameraMinTimeBetweenSnap + 1f;
					}
					else
					{
						if (roomCameraZone == null || flag6)
						{
							RoomParent.UpdateDynamicCameraValues(this.m_hRoomParent, list, vLoreleiPlayPos, 1f, 1f);
						}
						if (roomCameraZone != null && roomCameraZone.useStaticFollow)
						{
							this.m_hRoomParent.SnapDynamicCameraValues(vLoreleiPlayPos, roomCameraZone);
							roomCameraZone.UpdateLoreleiLookDirectionOffset(1f);
						}
						if (roomCameraZone != null)
						{
							roomCameraZoneData = roomCameraZone.GetWorldCameraData(true);
						}
						else
						{
							RoomCameraZone.GetCameraTransformWorld_Snap(list, vLoreleiPlayPos, this.m_lastCameraData, ref roomCameraZoneData);
						}
					}
					RoomParent.ApplyZoneBlending(this.m_hRoomParent.m_hRoomCameraBlenders, vLoreleiPlayPos, ref roomCameraZoneData);
					vector = roomCameraZoneData.m_vPosition;
					quaternion = roomCameraZoneData.m_qRotation;
					num2 = roomCameraZoneData.m_fFOV;
					gameViewModifiers = roomCameraZoneData.m_gameViewModifier;
					num3 = roomCameraZoneData.m_fOrthographicSize;
					cameraGripMode = roomCameraZoneData.m_nCameraGripMode;
					num4 = roomCameraZoneData.m_fCameraGripScaling;
					num5 = roomCameraZoneData.m_fCameraGripTimeScaling;
					flag5 = roomCameraZoneData.m_bEnableCameraCollider;
					TransitionSettings transitionSettings = null;
					if (!flag3)
					{
						if (roomCameraZone != null)
						{
							transitionSettings = roomCameraZone.snapTransition;
						}
						else if (this.m_hLastSnapZone != null)
						{
							transitionSettings = this.m_hLastSnapZone.snapTransition;
						}
					}
					if (this.m_bIsMiniView)
					{
						levelLogic.OnMiniViewCameraSnap(transitionSettings);
					}
					else
					{
						levelLogic.OnCameraSnap(false, transitionSettings);
					}
					this.m_hLastSnapZone = roomCameraZone;
				}
				if (this.m_hLastSnapZone != null)
				{
					if (bSnap && this.m_hLastSnapZone.useStaticFollow)
					{
						this.m_hRoomParent.SnapDynamicCameraValues(vLoreleiPlayPos, this.m_hLastSnapZone);
						this.m_hLastSnapZone.UpdateLoreleiLookDirectionOffset(1f);
					}
					roomCameraZoneData = this.m_hLastSnapZone.GetWorldCameraData(true);
					vector = roomCameraZoneData.m_vPosition;
					quaternion = roomCameraZoneData.m_qRotation;
					num2 = roomCameraZoneData.m_fFOV;
					gameViewModifiers = roomCameraZoneData.m_gameViewModifier;
					cameraGripMode = roomCameraZoneData.m_nCameraGripMode;
					num4 = roomCameraZoneData.m_fCameraGripScaling;
					num5 = roomCameraZoneData.m_fCameraGripTimeScaling;
					num3 = roomCameraZoneData.m_fOrthographicSize;
					flag5 = roomCameraZoneData.m_bEnableCameraCollider;
					RoomCameraZoneWallCollisionHandler roomCameraZoneWallCollisionHandler;
					if (this.m_hLastSnapZone != null && this.m_hLastSnapZone.TryGetComponent<RoomCameraZoneWallCollisionHandler>(out roomCameraZoneWallCollisionHandler))
					{
						roomCameraZoneWallCollisionHandler.HandleCameraZoneWallCollision(vLoreleiPlayPos, ref vector, ref quaternion, fDeltaTime, bSnap);
					}
					if (this.m_hLastSnapZone.blockMovement)
					{
						switch (this.m_hLastSnapZone.blockMovementType)
						{
						case RoomCameraZone.BlockMovementType.BothAxis:
							num |= 8;
							break;
						case RoomCameraZone.BlockMovementType.Vertical:
							num |= 16;
							break;
						case RoomCameraZone.BlockMovementType.Horizontal:
							num |= 32;
							break;
						}
					}
					if (this.m_hLastSnapZone.blockAbilities)
					{
						num |= FuzzyGameState.LoreleiState.l_hLoreleiInput.GetAbilityFlags();
					}
				}
				if (!bSnap)
				{
					Vector3 position = this.m_hLocalObserver.transform.position;
					if (cameraZoneOverride == RoomParent.CameraZoneOverride.Cutscene)
					{
						vector = Vector3.Lerp(position, vector, fLerpValue);
					}
					else
					{
						float num6 = Mathf.Min(this.m_hRoomParent.roomCameraMaxSpeed, this.m_fCurrentRoomCameraSpeed + this.m_hRoomParent.roomCameraMaxAcceleration * fDeltaTime) * fDeltaTime;
						float num7;
						vector = SGVector3Helpers.LerpWithMaxDelta(position, vector, fLerpValue, num6, out num7);
						fLerpValue = num7;
					}
					if (fDeltaTime > 0f)
					{
						this.m_fCurrentRoomCameraSpeed = (vector - position).magnitude / fDeltaTime;
					}
					quaternion = Quaternion.Slerp(this.m_hLocalObserver.transform.rotation, quaternion, fLerpValue);
					num2 = Mathf.Lerp(this.m_hLocalObserver.cameraFOV, num2, fLerpValue);
					RoomCameraModifier.GameViewModifiers gameViewModifiers2 = this.m_gameViewModifiers;
					gameViewModifiers2.LerpTowards(ref gameViewModifiers, fLerpValue, this.m_hRoomParent.snapModifierPostEffectValues);
					gameViewModifiers = gameViewModifiers2;
					num3 = Mathf.Lerp(this.m_fCameraOrthographicSize, num3, fLerpValue);
					flag5 = roomCameraZoneData.m_bEnableCameraCollider;
					CameraGripMode cameraGripMode2;
					float num8;
					float num9;
					this.m_hLocalObserver.GetCameraParams(out cameraGripMode2, out num8, out num9);
					if (cameraGripMode2 == cameraGripMode)
					{
						num4 = Mathf.Lerp(num4, num8, fLerpValue);
						num5 = Mathf.Lerp(num5, num9, fLerpValue);
					}
					if (Vector3.Distance(position, vector) > 0.1f)
					{
						flag5 = false;
					}
				}
				this.m_hLocalObserver.transform.SetPositionAndRotation(vector, quaternion);
				this.m_hLocalObserver.cameraFOV = num2;
				this.m_hLocalObserver.orthographicSize = num3;
				this.m_hLocalObserver.isOrthographic = this.m_hLocalObserver.cameraFOV == 0f;
				this.m_fCameraOrthographicSize = num3;
				this.m_gameViewModifiers = gameViewModifiers;
				this.m_hLocalObserver.SetCameraParams(cameraGripMode, num4, num5);
				this.m_bEnableCameraCollider = flag5;
				if (roomCameraZoneData.m_hRenderSettings != null)
				{
					this.m_hLocalObserver.cameraFog = roomCameraZoneData.m_hRenderSettings;
				}
				else
				{
					this.m_hLocalObserver.cameraFog = this.m_hRoomParent.roomObserverFog;
				}
				this.m_lastCameraData = roomCameraZoneData;
				this.m_nLastCameraZoneOverride = cameraZoneOverride;
				if (bSnap)
				{
					this.m_fCurrentRoomCameraSpeed = this.m_hRoomParent.roomCameraMaxSpeed;
				}
			}
			if (!this.m_bIsMiniView)
			{
				FuzzyGameState.LoreleiState.l_hLoreleiInput.SetBlockFlags(LoreleiInput.InputBlockType.CameraZone, num);
			}
			if (this.m_bIsMiniView)
			{
				MiniView miniView = levelLogic.GetMiniView();
				if (flag2)
				{
					if (miniView != null)
					{
						if (roomCameraZone != null)
						{
							this.m_hLocalObserver.cameraTransition = roomCameraZone.snapTransition;
							FogSettings fogSettings = ((roomCameraZone.renderSettings != null) ? roomCameraZone.renderSettings : this.m_hRoomParent.roomObserverFog);
							if (fogSettings != null)
							{
								miniView.m_hViewScript.SetFilterMode(fogSettings.gameViewFilterMode);
							}
						}
						miniView.SetOverrideComponent(this.m_hLocalObserver, bSnap);
						return;
					}
				}
				else
				{
					miniView.SetOverrideComponent(null, false);
				}
			}
		}

		// Token: 0x040028CE RID: 10446
		private RoomParent m_hRoomParent;

		// Token: 0x040028CF RID: 10447
		private Observer m_hLocalObserver;

		// Token: 0x040028D0 RID: 10448
		private RoomCameraZone m_hLastSnapZone;

		// Token: 0x040028D1 RID: 10449
		private RoomParent.CameraZoneOverride m_nLastCameraZoneOverride = RoomParent.CameraZoneOverride.Count;

		// Token: 0x040028D2 RID: 10450
		private RoomCameraZoneData m_lastCameraData;

		// Token: 0x040028D3 RID: 10451
		private float m_fTimeSinceLastSnap = 100f;

		// Token: 0x040028D4 RID: 10452
		private float m_fCurrentRoomCameraSpeed;

		// Token: 0x040028D5 RID: 10453
		private float m_fCameraOrthographicSize;

		// Token: 0x040028D6 RID: 10454
		private RoomCameraModifier.GameViewModifiers m_gameViewModifiers;

		// Token: 0x040028D7 RID: 10455
		private bool m_bEnableCameraCollider;

		// Token: 0x040028D8 RID: 10456
		private bool m_bIsMiniView;

		// Token: 0x040028D9 RID: 10457
		private bool m_bInitializedLastCameraData;

		// Token: 0x040028DA RID: 10458
		private uint m_nLastCutsceneHandle;
	}
}
