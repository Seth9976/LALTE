using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001A5 RID: 421
public class MiniGameOSInstallHelper : MonoBehaviour
{
	// Token: 0x06001594 RID: 5524 RVA: 0x000B8BBA File Offset: 0x000B6DBA
	public void SetMiniGameOSInstance(MiniGameOS hMiniGameOS)
	{
		this.m_hMiniGameOS = hMiniGameOS;
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x000B8BC4 File Offset: 0x000B6DC4
	public void ProcessInstallRequest(Interact hInteract, Interact.DIALOG hActiveDialog, InventoryItem hItem)
	{
		List<Interact.EVENT> currentEvents = hActiveDialog.GetCurrentEvents(false);
		Interact.EVENT @event = ((currentEvents.Count == 1 && currentEvents[0].nType == Interact.EVENT.TYPE.GotoDialog) ? currentEvents[0] : null);
		if (@event != null)
		{
			bool flag = false;
			if (hItem == null || hItem == this.exitInventory)
			{
				@event.nUserData = 0;
			}
			else if (hItem == this.cartridgeSplit2)
			{
				@event.nUserData = hInteract.FindDialogByDesc("BYTESEYES_SPLIT2");
				if (this.m_hMiniGameOS != null && !this.m_hMiniGameOS.RequestSoftwareInstall(MiniGameOS.SoftwareSlotInfo.Split2))
				{
					flag = true;
				}
			}
			else if (hItem == this.cartridgeLatle)
			{
				@event.nUserData = hInteract.FindDialogByDesc("BYTESEYES_LATLE");
				if (this.m_hMiniGameOS != null && !this.m_hMiniGameOS.RequestSoftwareInstall(MiniGameOS.SoftwareSlotInfo.Latle))
				{
					flag = true;
				}
			}
			else if (hItem == this.cartridgeShuffle)
			{
				@event.nUserData = hInteract.FindDialogByDesc("BYTESEYES_SHUFFLE");
				if (this.m_hMiniGameOS != null && !this.m_hMiniGameOS.RequestSoftwareInstall(MiniGameOS.SoftwareSlotInfo.Shuffle))
				{
					flag = true;
				}
			}
			else
			{
				@event.nUserData = hInteract.FindDialogByDesc("InstallFail");
			}
			if (flag)
			{
				MinigameOSConfig.AlreadyInstalledMode alreadyInstalledMode = this.m_hMiniGameOS.config.alreadyInstalledMode;
				if (alreadyInstalledMode == MinigameOSConfig.AlreadyInstalledMode.SkipCutscene)
				{
					@event.nUserData = 0;
					return;
				}
				if (alreadyInstalledMode != MinigameOSConfig.AlreadyInstalledMode.PlayFail)
				{
					return;
				}
				@event.nUserData = hInteract.FindDialogByDesc("InstallFail");
			}
		}
	}

	// Token: 0x040019CD RID: 6605
	public InventoryItem exitInventory;

	// Token: 0x040019CE RID: 6606
	public InventoryItem cartridgeSplit2;

	// Token: 0x040019CF RID: 6607
	public InventoryItem cartridgeLatle;

	// Token: 0x040019D0 RID: 6608
	public InventoryItem cartridgeShuffle;

	// Token: 0x040019D1 RID: 6609
	private MiniGameOS m_hMiniGameOS;
}
