using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000106 RID: 262
public class MiniGame : MonoBehaviour
{
	// Token: 0x06000C96 RID: 3222 RVA: 0x0005AAF1 File Offset: 0x00058CF1
	public void SetInteract(Interact hInteract)
	{
		this.m_hInteract = hInteract;
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x0005AAFA File Offset: 0x00058CFA
	public virtual void OnInit()
	{
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x0005AAFC File Offset: 0x00058CFC
	public virtual void OnReset(bool bLoadState = false)
	{
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0005AAFE File Offset: 0x00058CFE
	public virtual void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0005AB00 File Offset: 0x00058D00
	public virtual void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0005AB02 File Offset: 0x00058D02
	public virtual void OnActivate()
	{
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0005AB04 File Offset: 0x00058D04
	public virtual void OnDeactivate()
	{
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0005AB06 File Offset: 0x00058D06
	public virtual bool IsFinished()
	{
		return true;
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x0005AB09 File Offset: 0x00058D09
	public virtual void OnUpdate(float fDeltaTime)
	{
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x0005AB0B File Offset: 0x00058D0B
	public virtual List<Interact.EVENT> GetQueuedEvents()
	{
		return MiniGame.l_hEmptyEventList;
	}

	// Token: 0x04000D9E RID: 3486
	private static List<Interact.EVENT> l_hEmptyEventList = new List<Interact.EVENT>();

	// Token: 0x04000D9F RID: 3487
	public bool useInteractAsParent;

	// Token: 0x04000DA0 RID: 3488
	protected Interact m_hInteract;
}
