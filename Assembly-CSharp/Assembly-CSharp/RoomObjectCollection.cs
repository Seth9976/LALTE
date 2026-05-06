using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000158 RID: 344
public class RoomObjectCollection
{
	// Token: 0x0600108D RID: 4237 RVA: 0x0008833C File Offset: 0x0008653C
	public void Init(RoomObjectBase[] hRoomObjectsArray)
	{
		this.m_hRoomObjects.Clear();
		this.m_hRoomObjectsWithVisibleUpdate.Clear();
		this.m_hRoomObjectsWithRenderParams.Clear();
		this.m_hRoomObjectsWithEnterExitState.Clear();
		this.m_hRoomObjectsWithCameraSnap.Clear();
		this.m_hRoomObjects.AddRange(hRoomObjectsArray);
		this.InitLists();
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00088394 File Offset: 0x00086594
	public void Init(List<RoomObjectBase> hRoomObjectsList)
	{
		this.m_hRoomObjects.Clear();
		this.m_hRoomObjectsWithVisibleUpdate.Clear();
		this.m_hRoomObjectsWithRenderParams.Clear();
		this.m_hRoomObjectsWithEnterExitState.Clear();
		this.m_hRoomObjectsWithCameraSnap.Clear();
		this.m_hRoomObjects.AddRange(hRoomObjectsList);
		this.InitLists();
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x000883EC File Offset: 0x000865EC
	private void InitLists()
	{
		foreach (RoomObjectBase roomObjectBase in this.m_hRoomObjects)
		{
			roomObjectBase.Init();
			if (roomObjectBase.UsesVisibleFeature(RoomObjectBase.VisibleFeature.Update))
			{
				this.m_hRoomObjectsWithVisibleUpdate.Add(roomObjectBase);
			}
			if (roomObjectBase.UsesVisibleFeature(RoomObjectBase.VisibleFeature.RenderParam))
			{
				this.m_hRoomObjectsWithRenderParams.Add(roomObjectBase);
			}
			if (roomObjectBase.UsesSaveFeature())
			{
				this.m_hRoomObjectsWithSave.Add(roomObjectBase);
			}
			if (roomObjectBase.WantRoomEnterExit())
			{
				this.m_hRoomObjectsWithEnterExitState.Add(roomObjectBase);
			}
			if (roomObjectBase.WantsCameraSnap())
			{
				this.m_hRoomObjectsWithCameraSnap.Add(roomObjectBase);
			}
		}
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x000884A4 File Offset: 0x000866A4
	public void VisibleUpdate(float fDeltaTime, Vector3 vLoreleiPlayRoomPosition)
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithVisibleUpdate.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithVisibleUpdate[i].VisibleUpdate(fDeltaTime, vLoreleiPlayRoomPosition);
			i++;
		}
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x000884DC File Offset: 0x000866DC
	public void ApplyRenderParams()
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithRenderParams.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithRenderParams[i].ApplyRenderParams();
			i++;
		}
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00088514 File Offset: 0x00086714
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithSave.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithSave[i].LoadState(hLoadData);
			i++;
		}
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x0008854C File Offset: 0x0008674C
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithSave.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithSave[i].SaveState(hSaveData);
			i++;
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00088584 File Offset: 0x00086784
	public void OnReset()
	{
		int i = 0;
		int count = this.m_hRoomObjects.Count;
		while (i < count)
		{
			this.m_hRoomObjects[i].OnReset();
			i++;
		}
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x000885BC File Offset: 0x000867BC
	public void OnEnterRoom()
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithEnterExitState.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithEnterExitState[i].OnEnterRoom();
			i++;
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x000885F4 File Offset: 0x000867F4
	public void OnLeaveRoom()
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithEnterExitState.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithEnterExitState[i].OnLeaveRoom();
			i++;
		}
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0008862C File Offset: 0x0008682C
	public void OnCameraSnap(bool bMiniView)
	{
		int i = 0;
		int count = this.m_hRoomObjectsWithCameraSnap.Count;
		while (i < count)
		{
			this.m_hRoomObjectsWithCameraSnap[i].OnCameraSnap(bMiniView);
			i++;
		}
	}

	// Token: 0x04001350 RID: 4944
	public List<RoomObjectBase> m_hRoomObjects = new List<RoomObjectBase>();

	// Token: 0x04001351 RID: 4945
	public List<RoomObjectBase> m_hRoomObjectsWithVisibleUpdate = new List<RoomObjectBase>();

	// Token: 0x04001352 RID: 4946
	public List<RoomObjectBase> m_hRoomObjectsWithRenderParams = new List<RoomObjectBase>();

	// Token: 0x04001353 RID: 4947
	public List<RoomObjectBase> m_hRoomObjectsWithSave = new List<RoomObjectBase>();

	// Token: 0x04001354 RID: 4948
	public List<RoomObjectBase> m_hRoomObjectsWithEnterExitState = new List<RoomObjectBase>();

	// Token: 0x04001355 RID: 4949
	public List<RoomObjectBase> m_hRoomObjectsWithCameraSnap = new List<RoomObjectBase>();
}
