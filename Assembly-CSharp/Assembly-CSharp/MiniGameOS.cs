using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001A3 RID: 419
public class MiniGameOS : MiniGame
{
	// Token: 0x06001574 RID: 5492 RVA: 0x000B75F4 File Offset: 0x000B57F4
	private void GotoState(MiniGameOS.State nState)
	{
		this.m_nState = nState;
		this.m_fStateTime = 0f;
		switch (this.m_nState)
		{
		case MiniGameOS.State.Boot:
			this.m_hMenuNavigator.SetSelectedIndex(0);
			return;
		case MiniGameOS.State.Menu:
			break;
		case MiniGameOS.State.RunMenuItem:
			this.ExecuteMenuItem(this.config.iconOrder[this.m_hMenuNavigator.GetSelectedIndex()]);
			break;
		default:
			return;
		}
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x000B7659 File Offset: 0x000B5859
	public override List<Interact.EVENT> GetQueuedEvents()
	{
		return this.m_hEventQueue;
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x000B7664 File Offset: 0x000B5864
	public override void OnInit()
	{
		this.m_hCommandBuffer = new CommandBuffer();
		this.m_hReusedGotoEvent.nType = Interact.EVENT.TYPE.GotoDialog;
		if (this.m_hInteract != null)
		{
			if (this.m_hInteract.TryGetComponent<MiniGameOSInstallHelper>(out this.m_hInstallHelperInstance))
			{
				this.m_hInstallHelperInstance.SetMiniGameOSInstance(this);
			}
			this.m_nDialogLatle = this.m_hInteract.FindDialogByDesc("LATLE");
			this.m_nDialogSplit2 = this.m_hInteract.FindDialogByDesc("SPL-T2");
			this.m_nDialogShuffle = this.m_hInteract.FindDialogByDesc("SHUFFLE");
			this.m_nDialogCalculator = this.m_hInteract.FindDialogByDesc("CALCULATOR");
			this.m_nDialogInventoryIntro = this.m_hInteract.FindDialogByDesc("InventoryIntro");
			this.m_nDialogInventory = this.m_hInteract.FindDialogByDesc("InstallSoftwareInventory");
		}
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x000B7740 File Offset: 0x000B5940
	public override void OnActivate()
	{
		this.m_hBackgroundLoop.audioPreset = this.config.backgroundLoop;
		this.m_hBackgroundLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
		this.m_hBackgroundLoop.PlayDedicated(0f, 0f);
		base.gameObject.SetActive(true);
		if (this.m_hCommandBuffer != null)
		{
			this.gameCamera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBuffer);
		}
		if ((this.m_nRequestedSoftwareInstall & MiniGameOS.SoftwareSlotInfo.SoftwareMask) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			if (!this.TryInstall(this.m_nRequestedSoftwareInstall))
			{
				this.GotoState(MiniGameOS.State.Menu);
				MiniGameOS.SoftwareSlotInfo softwareSlotInfo = this.m_nRequestedSoftwareInstall & MiniGameOS.SoftwareSlotInfo.SoftwareMask;
				if (softwareSlotInfo != MiniGameOS.SoftwareSlotInfo.Split2)
				{
					if (softwareSlotInfo != MiniGameOS.SoftwareSlotInfo.Latle)
					{
						if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Shuffle)
						{
							this.m_nInstallerState = MiniGameOS.InstallerState.AlreadyInstalled_Shuffle;
						}
					}
					else
					{
						this.m_nInstallerState = MiniGameOS.InstallerState.AlreadyInstalled_Latle;
					}
				}
				else
				{
					this.m_nInstallerState = MiniGameOS.InstallerState.AlreadyInstalled_Split2;
				}
				if (this.m_nInstallerState != MiniGameOS.InstallerState.None)
				{
					this.m_fInstallerTime = 0f;
					SGScriptAudio.PlayOnce(this.config.alreadyInstalledSound, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
			}
			this.m_nRequestedSoftwareInstall = MiniGameOS.SoftwareSlotInfo.Blank;
			return;
		}
		if (this.m_nState == MiniGameOS.State.Off)
		{
			if (this.config.bootTime >= 0f)
			{
				this.GotoState(MiniGameOS.State.Boot);
				return;
			}
			this.GotoState(MiniGameOS.State.Menu);
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x000B7880 File Offset: 0x000B5A80
	public bool RequestSoftwareInstall(MiniGameOS.SoftwareSlotInfo nSoftwareInfo)
	{
		this.m_nRequestedSoftwareInstall = nSoftwareInfo;
		return !this.IsInstalled(this.m_nRequestedSoftwareInstall);
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x000B7898 File Offset: 0x000B5A98
	private bool TryInstall(MiniGameOS.SoftwareSlotInfo nGame)
	{
		if ((this.m_nGameSlotA & nGame) != MiniGameOS.SoftwareSlotInfo.Blank || (this.m_nGameSlotB & nGame) != MiniGameOS.SoftwareSlotInfo.Blank || (this.m_nGameSlotC & nGame) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			return false;
		}
		if (this.TryInstallInSlot(ref this.m_nGameSlotA, nGame))
		{
			this.m_hMenuNavigator.SetSelected(0, 1);
			return true;
		}
		if (this.TryInstallInSlot(ref this.m_nGameSlotB, nGame))
		{
			this.m_hMenuNavigator.SetSelected(1, 1);
			return true;
		}
		if (this.TryInstallInSlot(ref this.m_nGameSlotC, nGame))
		{
			this.m_hMenuNavigator.SetSelected(2, 1);
			return true;
		}
		return false;
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x000B7920 File Offset: 0x000B5B20
	private bool TryInstallInSlot(ref MiniGameOS.SoftwareSlotInfo nSlot, MiniGameOS.SoftwareSlotInfo nGame)
	{
		if (nSlot != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			return false;
		}
		nSlot = nGame | MiniGameOS.SoftwareSlotInfo.Installing;
		this.m_nInstallerState = MiniGameOS.InstallerState.Installing;
		this.m_fInstallerTime = 0f;
		SGScriptAudio.PlayOnce(this.config.installSound, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		return true;
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x000B797A File Offset: 0x000B5B7A
	public override void OnDeactivate()
	{
		if (this.m_nState == MiniGameOS.State.RunMenuItemComplete)
		{
			this.m_nState = MiniGameOS.State.Menu;
		}
		if (this.m_hCommandBuffer != null)
		{
			this.gameCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBuffer);
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x000B79B3 File Offset: 0x000B5BB3
	public void OnDestroy()
	{
		if (this.m_hCommandBuffer != null)
		{
			this.m_hCommandBuffer.Dispose();
		}
		this.m_hCommandBuffer = null;
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x000B79CF File Offset: 0x000B5BCF
	public void OnDisable()
	{
		this.m_hBackgroundLoop.Stop(true, 0.1f, false);
		if (this.m_hCommandBuffer != null)
		{
			this.gameCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBuffer);
		}
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x000B79FE File Offset: 0x000B5BFE
	public override bool IsFinished()
	{
		return this.m_nState == MiniGameOS.State.Off || this.m_nState == MiniGameOS.State.RunMenuItemComplete;
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x000B7A14 File Offset: 0x000B5C14
	public override void OnReset(bool bLoadState)
	{
		if (!bLoadState)
		{
			this.m_nGameSlotA = (this.m_nGameSlotB = (this.m_nGameSlotC = MiniGameOS.SoftwareSlotInfo.Blank));
		}
		this.m_nState = MiniGameOS.State.Off;
		this.m_nInstallerState = MiniGameOS.InstallerState.None;
		this.m_nRequestedSoftwareInstall = MiniGameOS.SoftwareSlotInfo.Blank;
		this.m_hMenuNavigator.SetSelectedIndex(0);
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x000B7A5E File Offset: 0x000B5C5E
	private static void CompleteInstall(ref MiniGameOS.SoftwareSlotInfo nSoftwareSlotInfo)
	{
		if ((nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.Installing) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			nSoftwareSlotInfo = (MiniGameOS.SoftwareSlotInfo.SoftwareMask & nSoftwareSlotInfo) | MiniGameOS.SoftwareSlotInfo.Installed;
		}
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x000B7A74 File Offset: 0x000B5C74
	public override void OnUpdate(float fDeltaTime)
	{
		this.m_mParentTransform = base.transform.localToWorldMatrix;
		this.m_fStateTime += fDeltaTime;
		bool actionDown = FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
		this.m_hCommandBuffer.Clear();
		if (this.m_nInstallerState != MiniGameOS.InstallerState.None)
		{
			this.m_fInstallerTime += fDeltaTime;
		}
		if (this.m_nInstallerState == MiniGameOS.InstallerState.Installing)
		{
			if (this.m_fInstallerTime > this.config.installTime)
			{
				MiniGameOS.CompleteInstall(ref this.m_nGameSlotA);
				MiniGameOS.CompleteInstall(ref this.m_nGameSlotB);
				MiniGameOS.CompleteInstall(ref this.m_nGameSlotC);
				this.m_nInstallerState = MiniGameOS.InstallerState.None;
			}
		}
		else if (this.m_nInstallerState >= MiniGameOS.InstallerState.AlreadyInstalled_Split2 && this.m_nInstallerState <= MiniGameOS.InstallerState.AlreadyInstalled_Shuffle && this.config.alreadyInstalledTime > 0f && this.m_fInstallerTime > this.config.alreadyInstalledTime)
		{
			this.m_nInstallerState = MiniGameOS.InstallerState.None;
		}
		switch (this.m_nState)
		{
		case MiniGameOS.State.Boot:
			if (this.m_fStateTime > this.config.bootTime)
			{
				this.m_nState = MiniGameOS.State.Menu;
			}
			break;
		case MiniGameOS.State.Menu:
		{
			bool flag = this.m_nInstallerState != MiniGameOS.InstallerState.Installing;
			if (this.m_nInstallerState >= MiniGameOS.InstallerState.AlreadyInstalled_Split2 && this.m_nInstallerState <= MiniGameOS.InstallerState.AlreadyInstalled_Shuffle)
			{
				flag = this.config.alreadyInstalledTime <= 0f;
			}
			if (flag)
			{
				if (this.m_hMenuNavigator.Update(fDeltaTime))
				{
					this.m_nInstallerState = MiniGameOS.InstallerState.None;
					SGScriptAudio.PlayOnce(this.config.changeSelection, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
				else if (actionDown)
				{
					this.m_nInstallerState = MiniGameOS.InstallerState.None;
					this.GotoState(MiniGameOS.State.RunMenuItem);
				}
			}
			break;
		}
		case MiniGameOS.State.RunMenuItem:
			if (this.m_fStateTime > 1f)
			{
				this.ExecuteMenuItem(this.config.iconOrder[this.m_hMenuNavigator.GetSelectedIndex()]);
			}
			break;
		}
		this.DoFrame();
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x000B7C58 File Offset: 0x000B5E58
	private void ExecuteMenuItem(MiniGameOS.MenuItems nMenuItem)
	{
		AudioPreset audioPreset = this.config.confirm;
		switch (nMenuItem)
		{
		case MiniGameOS.MenuItems.GameA:
		case MiniGameOS.MenuItems.GameB:
		case MiniGameOS.MenuItems.GameC:
		{
			MiniGameOS.SoftwareSlotInfo softwareSlotInfo;
			if (!this.GetInstalledSoftwareFromItem(nMenuItem, out softwareSlotInfo))
			{
				SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_nState = MiniGameOS.State.Menu;
				return;
			}
			if (softwareSlotInfo != MiniGameOS.SoftwareSlotInfo.Split2)
			{
				if (softwareSlotInfo != MiniGameOS.SoftwareSlotInfo.Latle)
				{
					if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Shuffle)
					{
						this.m_hReusedGotoEvent.nUserData = this.m_nDialogShuffle;
					}
				}
				else
				{
					this.m_hReusedGotoEvent.nUserData = this.m_nDialogLatle;
				}
			}
			else
			{
				this.m_hReusedGotoEvent.nUserData = this.m_nDialogSplit2;
			}
			this.m_hEventQueue.Add(this.m_hReusedGotoEvent);
			break;
		}
		case MiniGameOS.MenuItems.Calculator:
			this.m_hReusedGotoEvent.nUserData = this.m_nDialogCalculator;
			this.m_hEventQueue.Add(this.m_hReusedGotoEvent);
			break;
		case MiniGameOS.MenuItems.PowerOff:
			this.m_nState = MiniGameOS.State.Off;
			this.m_hMenuNavigator.SetSelectedIndex(0);
			audioPreset = this.config.confirmExit;
			break;
		case MiniGameOS.MenuItems.InstallSoftware:
			if (this.IsInstalled(MiniGameOS.MenuItems.GameA) && this.IsInstalled(MiniGameOS.MenuItems.GameB) && this.IsInstalled(MiniGameOS.MenuItems.GameC))
			{
				SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_nState = MiniGameOS.State.Menu;
				return;
			}
			this.m_hReusedGotoEvent.nUserData = this.m_nDialogInventoryIntro;
			this.m_hEventQueue.Add(this.m_hReusedGotoEvent);
			break;
		}
		SGScriptAudio.PlayOnce(audioPreset, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		if (this.m_nState != MiniGameOS.State.Off)
		{
			this.GotoState(MiniGameOS.State.RunMenuItemComplete);
		}
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x000B7E24 File Offset: 0x000B6024
	public override void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MiniGameOS.MiniGameOsSaveData miniGameOsSaveData = new MiniGameOS.MiniGameOsSaveData();
		miniGameOsSaveData.m_nGameSlotA = this.m_nGameSlotA;
		miniGameOsSaveData.m_nGameSlotB = this.m_nGameSlotB;
		miniGameOsSaveData.m_nGameSlotC = this.m_nGameSlotC;
		hSaveData.hObjectStates.Add(this, miniGameOsSaveData);
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x000B7E68 File Offset: 0x000B6068
	public override void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		MiniGameOS.MiniGameOsSaveData miniGameOsSaveData;
		if (hLoadData.TryGetObjectState<MiniGameOS.MiniGameOsSaveData>(this, out miniGameOsSaveData))
		{
			this.m_nGameSlotA = miniGameOsSaveData.m_nGameSlotA;
			this.m_nGameSlotB = miniGameOsSaveData.m_nGameSlotB;
			this.m_nGameSlotC = miniGameOsSaveData.m_nGameSlotC;
		}
		this.OnReset(true);
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x000B7EAC File Offset: 0x000B60AC
	private SGSprite GetToolTipFromSoftwareSlotInfo(MiniGameOS.SoftwareSlotInfo nSoftwareSlotInfo)
	{
		if ((nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.Installing) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			return this.config.texts.installing;
		}
		if ((nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.Installed) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			MiniGameOS.SoftwareSlotInfo softwareSlotInfo = nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.SoftwareMask;
			if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Split2)
			{
				return this.config.texts.split2Rom;
			}
			if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Latle)
			{
				return this.config.texts.latleRom;
			}
			if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Shuffle)
			{
				return this.config.texts.ilomiloRom;
			}
		}
		return this.config.texts.noGame;
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x000B7F30 File Offset: 0x000B6130
	private SGSprite GetSelectedToolTip()
	{
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		switch (this.config.iconOrder[selectedIndex])
		{
		case MiniGameOS.MenuItems.GameA:
			return this.GetToolTipFromSoftwareSlotInfo(this.m_nGameSlotA);
		case MiniGameOS.MenuItems.GameB:
			return this.GetToolTipFromSoftwareSlotInfo(this.m_nGameSlotB);
		case MiniGameOS.MenuItems.GameC:
			return this.GetToolTipFromSoftwareSlotInfo(this.m_nGameSlotC);
		case MiniGameOS.MenuItems.Calculator:
			return this.config.texts.calcRom;
		case MiniGameOS.MenuItems.PowerOff:
			return this.config.texts.shutDown;
		case MiniGameOS.MenuItems.InstallSoftware:
			switch (this.m_nInstallerState)
			{
			case MiniGameOS.InstallerState.AlreadyInstalled_Split2:
				return this.config.texts.split2Rom;
			case MiniGameOS.InstallerState.AlreadyInstalled_Latle:
				return this.config.texts.latleRom;
			case MiniGameOS.InstallerState.AlreadyInstalled_Shuffle:
				return this.config.texts.ilomiloRom;
			default:
				if (this.IsInstalled(MiniGameOS.MenuItems.GameA) && this.IsInstalled(MiniGameOS.MenuItems.GameB) && this.IsInstalled(MiniGameOS.MenuItems.GameC))
				{
					return this.config.texts.internalMemoryFull;
				}
				return this.config.texts.installGame;
			}
			break;
		default:
			return null;
		}
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x000B8051 File Offset: 0x000B6251
	private bool IsInAlreadyInstalledState()
	{
		return this.m_nInstallerState >= MiniGameOS.InstallerState.AlreadyInstalled_Split2 && this.m_nInstallerState <= MiniGameOS.InstallerState.AlreadyInstalled_Shuffle;
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x000B806C File Offset: 0x000B626C
	private void DoFrame()
	{
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		switch (this.m_nState)
		{
		case MiniGameOS.State.Boot:
			this.Draw(this.config.sprites.byteSeyesLogoSprite, this.config.byteSeyesLogoPos.x, this.config.byteSeyesLogoPos.y, SGAlignment.HCenter | SGAlignment.VCenter, shared);
			return;
		case MiniGameOS.State.Menu:
		{
			this.Draw(this.config.sprites.byteSeyesBanner, 0, 0, SGAlignment.HLeft | SGAlignment.VTop, shared);
			this.Draw(this.config.texts.osVersion, this.config.osVersionPosition.x, this.config.osVersionPosition.y, SGAlignment.HLeft | SGAlignment.VTop, shared);
			this.Draw(this.config.texts.klbElectronics, this.config.klbElectronicsPosition.x, this.config.klbElectronicsPosition.y, SGAlignment.HLeft | SGAlignment.VTop, shared);
			SGSprite selectedToolTip = this.GetSelectedToolTip();
			bool flag = true;
			if (this.config.iconOrder[this.m_hMenuNavigator.GetSelectedIndex()] == MiniGameOS.MenuItems.InstallSoftware && this.IsInAlreadyInstalledState())
			{
				float num;
				if (SGHelpers.Jitter.GetCyclicDataFromFrequency(this.m_fStateTime, this.config.alreadyInstalledBlinkFrequency, out num))
				{
					flag = (int)num % 2 == 0;
				}
				if (flag)
				{
					int num2 = (int)selectedToolTip.GetWidth() + 4;
					this.Draw(this.config.texts.alreadyInstalled, this.config.softwareSelectedInfoText.x + num2, this.config.softwareSelectedInfoText.y, SGAlignment.HLeft | SGAlignment.VTop, shared);
				}
			}
			if (flag)
			{
				this.Draw(selectedToolTip, this.config.softwareSelectedInfoText.x, this.config.softwareSelectedInfoText.y, SGAlignment.HLeft | SGAlignment.VTop, shared);
			}
			List<char> list;
			using (new SGScopedTempList<char>(out list))
			{
				DateTime now = DateTime.Now;
				SGFW.GameUtils.AppendIntegerString(list, now.Hour);
				if (list.Count == 1)
				{
					list.Insert(0, ' ');
				}
				list.Add(':');
				SGFW.GameUtils.AppendIntegerString(list, now.Minute);
				if (list.Count == 4)
				{
					list.Insert(3, '0');
				}
				int spriteIndex = this.config.texts.timeTextFirst.spriteIndex;
				int num3 = spriteIndex + 1;
				MiniGameOS.l_hTempSprite.CopyFrom(this.config.texts.timeTextFirst);
				MiniGameOS.l_hTempSprite.spriteIndex = num3;
				int num4 = (int)MiniGameOS.l_hTempSprite.GetWidth();
				int num5 = this.config.clockPosition.x;
				int y = this.config.clockPosition.y;
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					char c = list[i];
					if (c == ' ')
					{
						MiniGameOS.l_hTempSprite.spriteIndex = spriteIndex + 1;
						num5 += (int)MiniGameOS.l_hTempSprite.GetWidth();
					}
					else
					{
						int num6 = num4;
						int num7 = 0;
						if (c == ':')
						{
							MiniGameOS.l_hTempSprite.spriteIndex = spriteIndex;
							num6 = (int)MiniGameOS.l_hTempSprite.GetWidth();
						}
						else
						{
							MiniGameOS.l_hTempSprite.spriteIndex = num3 + (int)(c - '0');
						}
						if (c == '1')
						{
							num7 = 3;
						}
						this.Draw(MiniGameOS.l_hTempSprite, num5 + num7, y, SGAlignment.HLeft | SGAlignment.VTop, shared);
						num5 += num6;
					}
					i++;
				}
			}
			int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
			int j = 0;
			int num8 = this.config.iconOrder.Length;
			while (j < num8)
			{
				int num9 = j % 3;
				int num10 = j / 3;
				int num11 = this.config.softwareIconsAnchor.x + num9 * this.config.softwareIconsSpacing.x;
				int num12 = this.config.softwareIconsAnchor.y + num10 * this.config.softwareIconsSpacing.y;
				MiniGameOS.MenuItems menuItems = this.config.iconOrder[j];
				SGSprite sgsprite = this.GetIconFromIndex(menuItems);
				SGSprite sgsprite2 = this.config.sprites.frame;
				int num13;
				int num14;
				sgsprite2.GetSize(out num13, out num14);
				bool flag2 = this.IsInstalled(menuItems);
				float num15 = -1f;
				if (flag2)
				{
					if (menuItems != MiniGameOS.MenuItems.GameA && menuItems != MiniGameOS.MenuItems.GameB && menuItems == MiniGameOS.MenuItems.GameC)
					{
					}
				}
				else
				{
					sgsprite2 = this.config.sprites.frameNoSoftware;
					float num16;
					if (this.GetInstallProgress(menuItems, out num16))
					{
						num15 = num16;
						sgsprite = this.config.sprites.progressbar;
					}
				}
				this.Draw(sgsprite2, num11, num12, SGAlignment.HLeft | SGAlignment.VTop, shared);
				if (sgsprite != null)
				{
					int num17 = num11 + num13 / 2;
					int num18 = num12 + num14 / 2;
					this.Draw(sgsprite, num17, num18, SGAlignment.HCenter | SGAlignment.VCenter, shared);
					if (num15 > 0f)
					{
						int num19;
						int num20;
						sgsprite.GetSize(out num19, out num20);
						num19 -= 4;
						num20 -= 4;
						int num21 = num17 - num19 / 2;
						int num22 = num18 - num20 / 2;
						Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
						shared.Clear();
						shared.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
						shared.SetColor(SGShaderParam.EmissiveColor, this.config.emissiveProgressBarFill);
						shared.SetColor(SGShaderParam.EmissiveColor2, this.config.emissiveProgressBarFill);
						num19 = Mathf.FloorToInt(Mathf.Lerp(0f, (float)num19, num15));
						Vector3 vector = new Vector3((float)num21, (float)(-(float)num22), 0f);
						Vector3 vector2 = new Vector3((float)num19, (float)num20, 1f);
						this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.iconMaterial, 0, 0, shared);
						shared.Clear();
					}
				}
				if (selectedIndex == j)
				{
					this.Draw(this.config.sprites.selectorTopLeft, num11 - 2, num12 - 2, SGAlignment.HLeft | SGAlignment.VTop, shared);
					this.Draw(this.config.sprites.selectorTopRight, num11 + num13 + 2, num12 - 2, SGAlignment.HRight | SGAlignment.VTop, shared);
					this.Draw(this.config.sprites.selectorBottomLeft, num11 - 2, num12 + num14 + 2, SGAlignment.HLeft | SGAlignment.VBottom, shared);
					this.Draw(this.config.sprites.selectorBottomRight, num11 + num13 + 2, num12 + num14 + 2, SGAlignment.HRight | SGAlignment.VBottom, shared);
				}
				j++;
			}
			break;
		}
		case MiniGameOS.State.RunMenuItem:
			break;
		default:
			return;
		}
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x000B86B0 File Offset: 0x000B68B0
	public SGSprite GetIconFromIndex(MiniGameOS.MenuItems nMenuItem)
	{
		return this.GetIcon(nMenuItem);
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x000B86BC File Offset: 0x000B68BC
	private SGSprite GetIconFromSoftwareSlotInfo(MiniGameOS.SoftwareSlotInfo nSoftwareSlotInfo)
	{
		if ((nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.Installing) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			return this.config.sprites.progressbar;
		}
		if ((nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.Installed) != MiniGameOS.SoftwareSlotInfo.Blank)
		{
			MiniGameOS.SoftwareSlotInfo softwareSlotInfo = nSoftwareSlotInfo & MiniGameOS.SoftwareSlotInfo.SoftwareMask;
			if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Split2)
			{
				return this.config.sprites.splitGameIcon;
			}
			if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Latle)
			{
				return this.config.sprites.mazeGameIcon;
			}
			if (softwareSlotInfo == MiniGameOS.SoftwareSlotInfo.Shuffle)
			{
				return this.config.sprites.shuffleGameIcon;
			}
		}
		return this.config.sprites.noSoftwareIcon;
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x000B8740 File Offset: 0x000B6940
	public SGSprite GetIcon(MiniGameOS.MenuItems nItem)
	{
		switch (nItem)
		{
		case MiniGameOS.MenuItems.GameA:
			return this.GetIconFromSoftwareSlotInfo(this.m_nGameSlotA);
		case MiniGameOS.MenuItems.GameB:
			return this.GetIconFromSoftwareSlotInfo(this.m_nGameSlotB);
		case MiniGameOS.MenuItems.GameC:
			return this.GetIconFromSoftwareSlotInfo(this.m_nGameSlotC);
		case MiniGameOS.MenuItems.Calculator:
			return this.config.sprites.calculatorIcon;
		case MiniGameOS.MenuItems.PowerOff:
			return this.config.sprites.powerOffIcon;
		case MiniGameOS.MenuItems.InstallSoftware:
			if (this.IsInstalled(MiniGameOS.MenuItems.GameA) && this.IsInstalled(MiniGameOS.MenuItems.GameB) && this.IsInstalled(MiniGameOS.MenuItems.GameC))
			{
				return this.config.sprites.installSoftwareMemoryFullIcon;
			}
			return this.config.sprites.installSoftwareIcon;
		default:
			return null;
		}
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x000B87F8 File Offset: 0x000B69F8
	private bool GetInstallProgress(MiniGameOS.MenuItems nMenuItem, out float fPercent)
	{
		fPercent = Mathf.Clamp01(this.m_fInstallerTime / Mathf.Max(0.001f, this.config.installTime));
		switch (nMenuItem)
		{
		case MiniGameOS.MenuItems.GameA:
			return (this.m_nGameSlotA & MiniGameOS.SoftwareSlotInfo.Installing) > MiniGameOS.SoftwareSlotInfo.Blank;
		case MiniGameOS.MenuItems.GameB:
			return (this.m_nGameSlotB & MiniGameOS.SoftwareSlotInfo.Installing) > MiniGameOS.SoftwareSlotInfo.Blank;
		case MiniGameOS.MenuItems.GameC:
			return (this.m_nGameSlotC & MiniGameOS.SoftwareSlotInfo.Installing) > MiniGameOS.SoftwareSlotInfo.Blank;
		default:
			return false;
		}
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x000B8861 File Offset: 0x000B6A61
	public bool IsInstalled(MiniGameOS.SoftwareSlotInfo nSoftware)
	{
		nSoftware &= MiniGameOS.SoftwareSlotInfo.SoftwareMask;
		return ((this.m_nGameSlotA | this.m_nGameSlotB | this.m_nGameSlotC) & nSoftware) != MiniGameOS.SoftwareSlotInfo.Blank;
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x000B8887 File Offset: 0x000B6A87
	private bool IsInstalled(MiniGameOS.MenuItems nMenuItem)
	{
		switch (nMenuItem)
		{
		case MiniGameOS.MenuItems.GameA:
			return (this.m_nGameSlotA & MiniGameOS.SoftwareSlotInfo.Installed) > MiniGameOS.SoftwareSlotInfo.Blank;
		case MiniGameOS.MenuItems.GameB:
			return (this.m_nGameSlotB & MiniGameOS.SoftwareSlotInfo.Installed) > MiniGameOS.SoftwareSlotInfo.Blank;
		case MiniGameOS.MenuItems.GameC:
			return (this.m_nGameSlotC & MiniGameOS.SoftwareSlotInfo.Installed) > MiniGameOS.SoftwareSlotInfo.Blank;
		default:
			return true;
		}
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x000B88C4 File Offset: 0x000B6AC4
	public bool GetInstalledSoftwareFromItem(MiniGameOS.MenuItems nMenuItem, out MiniGameOS.SoftwareSlotInfo nMaskedGame)
	{
		nMaskedGame = MiniGameOS.SoftwareSlotInfo.Blank;
		if (!this.IsInstalled(nMenuItem))
		{
			return false;
		}
		switch (nMenuItem)
		{
		case MiniGameOS.MenuItems.GameA:
			nMaskedGame = this.m_nGameSlotA & MiniGameOS.SoftwareSlotInfo.SoftwareMask;
			return true;
		case MiniGameOS.MenuItems.GameB:
			nMaskedGame = this.m_nGameSlotB & MiniGameOS.SoftwareSlotInfo.SoftwareMask;
			return true;
		case MiniGameOS.MenuItems.GameC:
			nMaskedGame = this.m_nGameSlotC & MiniGameOS.SoftwareSlotInfo.SoftwareMask;
			return true;
		default:
			return false;
		}
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x000B8924 File Offset: 0x000B6B24
	private void Draw(SGSprite sprite, int nPositionX, int nPositionY, SGAlignment nAlignment, MaterialPropertyBlock hSharedBlock)
	{
		if (this.config.iconMaterial == null || sprite == null || !sprite.IsValid())
		{
			return;
		}
		Vector3 vector = new Vector3((float)nPositionX, (float)(-(float)nPositionY), 0f);
		Vector3 vector2;
		vector2.z = 1f;
		sprite.GetSize(out vector2.x, out vector2.y);
		sprite.ApplyToBlock(hSharedBlock);
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		if ((nAlignment & SGAlignment.HCenter) != SGAlignment.Invalid)
		{
			vector.x -= vector2.x * 0.5f;
		}
		else if ((nAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
		{
			vector.x -= vector2.x;
		}
		if ((nAlignment & SGAlignment.VCenter) != SGAlignment.Invalid)
		{
			vector.y += vector2.y * 0.5f;
		}
		else if ((nAlignment & SGAlignment.VBottom) != SGAlignment.Invalid)
		{
			vector.y += vector2.y;
		}
		vector.x = Mathf.Floor(vector.x);
		vector.y = Mathf.Floor(vector.y);
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.iconMaterial, 0, 0, hSharedBlock);
	}

	// Token: 0x04001997 RID: 6551
	public const string InteractDialogLatle = "BYTESEYES_LATLE";

	// Token: 0x04001998 RID: 6552
	public const string InteractDialogSplit2 = "BYTESEYES_SPLIT2";

	// Token: 0x04001999 RID: 6553
	public const string InteractDialogShuffle = "BYTESEYES_SHUFFLE";

	// Token: 0x0400199A RID: 6554
	private const SGAlignment CenterAlignment = SGAlignment.HCenter | SGAlignment.VCenter;

	// Token: 0x0400199B RID: 6555
	private const SGAlignment TopLeftAlignment = SGAlignment.HLeft | SGAlignment.VTop;

	// Token: 0x0400199C RID: 6556
	private MiniGameOS.InstallerState m_nInstallerState;

	// Token: 0x0400199D RID: 6557
	private float m_fInstallerTime;

	// Token: 0x0400199E RID: 6558
	private MiniGameOS.SoftwareSlotInfo m_nRequestedSoftwareInstall;

	// Token: 0x0400199F RID: 6559
	private Interact.EVENT m_hReusedGotoEvent = new Interact.EVENT();

	// Token: 0x040019A0 RID: 6560
	private List<Interact.EVENT> m_hEventQueue = new List<Interact.EVENT>(1);

	// Token: 0x040019A1 RID: 6561
	public MinigameOSConfig config;

	// Token: 0x040019A2 RID: 6562
	public Camera gameCamera;

	// Token: 0x040019A3 RID: 6563
	private CommandBuffer m_hCommandBuffer;

	// Token: 0x040019A4 RID: 6564
	private MiniGameOS.State m_nState;

	// Token: 0x040019A5 RID: 6565
	private float m_fStateTime;

	// Token: 0x040019A6 RID: 6566
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp, new Vector2Int(3, 2));

	// Token: 0x040019A7 RID: 6567
	private Matrix4x4 m_mParentTransform = Matrix4x4.identity;

	// Token: 0x040019A8 RID: 6568
	private MiniGameOS.SoftwareSlotInfo m_nGameSlotA;

	// Token: 0x040019A9 RID: 6569
	private MiniGameOS.SoftwareSlotInfo m_nGameSlotB;

	// Token: 0x040019AA RID: 6570
	private MiniGameOS.SoftwareSlotInfo m_nGameSlotC;

	// Token: 0x040019AB RID: 6571
	private SGScriptAudio m_hBackgroundLoop = new SGScriptAudio();

	// Token: 0x040019AC RID: 6572
	private int m_nDialogLatle = -1;

	// Token: 0x040019AD RID: 6573
	private int m_nDialogSplit2 = -1;

	// Token: 0x040019AE RID: 6574
	private int m_nDialogShuffle = -1;

	// Token: 0x040019AF RID: 6575
	private int m_nDialogCalculator = -1;

	// Token: 0x040019B0 RID: 6576
	private int m_nDialogInventoryIntro = -1;

	// Token: 0x040019B1 RID: 6577
	private int m_nDialogInventory = -1;

	// Token: 0x040019B2 RID: 6578
	private MiniGameOSInstallHelper m_hInstallHelperInstance;

	// Token: 0x040019B3 RID: 6579
	private static SGSprite l_hTempSprite = new SGSprite();

	// Token: 0x02000461 RID: 1121
	private class MiniGameOsSaveData : SaveHandler.OBJECTSTATE
	{
		// Token: 0x0600202E RID: 8238 RVA: 0x000F82AB File Offset: 0x000F64AB
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.m_nGameSlotA = (MiniGameOS.SoftwareSlotInfo)hBinaryReader.ReadInt32();
			this.m_nGameSlotB = (MiniGameOS.SoftwareSlotInfo)hBinaryReader.ReadInt32();
			this.m_nGameSlotC = (MiniGameOS.SoftwareSlotInfo)hBinaryReader.ReadInt32();
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000F82D1 File Offset: 0x000F64D1
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write((int)this.m_nGameSlotA);
			hBinaryWriter.Write((int)this.m_nGameSlotB);
			hBinaryWriter.Write((int)this.m_nGameSlotC);
		}

		// Token: 0x04002BBF RID: 11199
		public MiniGameOS.SoftwareSlotInfo m_nGameSlotA;

		// Token: 0x04002BC0 RID: 11200
		public MiniGameOS.SoftwareSlotInfo m_nGameSlotB;

		// Token: 0x04002BC1 RID: 11201
		public MiniGameOS.SoftwareSlotInfo m_nGameSlotC;
	}

	// Token: 0x02000462 RID: 1122
	private enum State
	{
		// Token: 0x04002BC3 RID: 11203
		Off,
		// Token: 0x04002BC4 RID: 11204
		Boot,
		// Token: 0x04002BC5 RID: 11205
		Menu,
		// Token: 0x04002BC6 RID: 11206
		RunMenuItem,
		// Token: 0x04002BC7 RID: 11207
		RunMenuItemComplete
	}

	// Token: 0x02000463 RID: 1123
	public enum MenuItems
	{
		// Token: 0x04002BC9 RID: 11209
		GameA,
		// Token: 0x04002BCA RID: 11210
		GameB,
		// Token: 0x04002BCB RID: 11211
		GameC,
		// Token: 0x04002BCC RID: 11212
		Calculator,
		// Token: 0x04002BCD RID: 11213
		PowerOff,
		// Token: 0x04002BCE RID: 11214
		InstallSoftware
	}

	// Token: 0x02000464 RID: 1124
	public enum SoftwareSlotInfo
	{
		// Token: 0x04002BD0 RID: 11216
		Blank,
		// Token: 0x04002BD1 RID: 11217
		Installing,
		// Token: 0x04002BD2 RID: 11218
		Installed,
		// Token: 0x04002BD3 RID: 11219
		InstallationMask = 15,
		// Token: 0x04002BD4 RID: 11220
		Split2,
		// Token: 0x04002BD5 RID: 11221
		Latle = 32,
		// Token: 0x04002BD6 RID: 11222
		Shuffle = 64,
		// Token: 0x04002BD7 RID: 11223
		SoftwareMask = 240
	}

	// Token: 0x02000465 RID: 1125
	public enum InstallerState
	{
		// Token: 0x04002BD9 RID: 11225
		None,
		// Token: 0x04002BDA RID: 11226
		Installing,
		// Token: 0x04002BDB RID: 11227
		AlreadyInstalled_Split2,
		// Token: 0x04002BDC RID: 11228
		AlreadyInstalled_Latle,
		// Token: 0x04002BDD RID: 11229
		AlreadyInstalled_Shuffle
	}
}
