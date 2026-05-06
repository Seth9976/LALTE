using System;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class RoomObjectBase : MonoBehaviour
{
	// Token: 0x06001099 RID: 4249 RVA: 0x000886B9 File Offset: 0x000868B9
	public virtual bool WantRoomEnterExit()
	{
		return false;
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x000886BC File Offset: 0x000868BC
	public virtual bool WantsCameraSnap()
	{
		return false;
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x000886BF File Offset: 0x000868BF
	public virtual void OnCameraSnap(bool bMiniView)
	{
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x000886C1 File Offset: 0x000868C1
	public virtual void Init()
	{
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x000886C3 File Offset: 0x000868C3
	public virtual void OnEnterRoom()
	{
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x000886C5 File Offset: 0x000868C5
	public virtual void OnLeaveRoom()
	{
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x000886C7 File Offset: 0x000868C7
	public virtual bool UsesSaveFeature()
	{
		return false;
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x000886CA File Offset: 0x000868CA
	public virtual bool UsesVisibleFeature(RoomObjectBase.VisibleFeature nVisibleFeature)
	{
		return false;
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x000886CD File Offset: 0x000868CD
	public virtual void VisibleUpdate(float fDeltaTime, Vector3 vLoreleiPlayRoomPosition)
	{
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x000886CF File Offset: 0x000868CF
	public virtual void ApplyRenderParams()
	{
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x000886D1 File Offset: 0x000868D1
	public virtual void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x000886D3 File Offset: 0x000868D3
	public virtual void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x000886D5 File Offset: 0x000868D5
	public virtual void OnReset()
	{
	}

	// Token: 0x020003DB RID: 987
	public enum VisibleFeature
	{
		// Token: 0x040028A3 RID: 10403
		Update,
		// Token: 0x040028A4 RID: 10404
		RenderParam
	}
}
