using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Rewired;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Libraries.SharpDX.XInput;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

// Token: 0x0200002A RID: 42
internal class rStRdHptVddpnzaWcosOFINXXsfo : PlatformInputManager, pdZbsYKWMsxxUIWtRSmSPbWHFntHA
{
	// Token: 0x060001AB RID: 427 RVA: 0x000178F0 File Offset: 0x00015AF0
	public rStRdHptVddpnzaWcosOFINXXsfo(bool A_1, UpdateLoopSetting A_2, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_3, Func<int> A_4, Func<PidVid, bool> A_5)
	{
		this.LpwLTpJrrRXMpEuflNZnwLLLKCWh = A_1;
		this.RDDGsKhPGRxSGrzskkdSrcDyivNJA = A_2;
		this.mGTtCKfbVLKPwzPxBemfCmGBXofh = A_5;
		this.MpuFqIxzZStYbNDfsgjWBlArobUS = true;
		try
		{
			ETmyElFAmVCBmdpdInBbMxCfojki etmyElFAmVCBmdpdInBbMxCfojki;
			string text;
			int num;
			if (!ChuVkViqZtAxKaNtXVsGobYARodPA.SyOjelaHkFPvJzJtHbIDGJuGHbRPA(out etmyElFAmVCBmdpdInBbMxCfojki, out text, out num))
			{
				throw new Exception("XInput is not available.");
			}
			if (etmyElFAmVCBmdpdInBbMxCfojki < ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3)
			{
				Logger.LogWarning("The version of XInput (" + text + ") detected on your system is out of date. Please update to the latest version of XInput. Input will still function, but all features may not be available. See the documentation for required dependencies.");
			}
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_3;
			this.xcTaXXCfLnyJMShHyXhtBSfbRnlq = A_4;
			this.zUkJaCIFgjbjEfdUdqirlWtJCabe = UnityTools.platform == Platform.WindowsAppStore;
			using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
			{
				List<UpdateLoopType> list = tlist.list;
				EnumConverter.ToUpdateLoopTypes(this.RDDGsKhPGRxSGrzskkdSrcDyivNJA, list);
				int num2 = 0;
				if (num2 < list.Count)
				{
					this.IFsjIqpKfXUKwRxCHqYyrOyfPTZq = list[num2];
				}
			}
			this.vjnGWkPTyyuSROLeXgGRquFPbkMn = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool>(true, new Func<bool>(this.nUpBCZGuJpSENqNSHimdEDvZPTbg));
			this.hkJsWlTDRcbZHcvOsglHtOlEMIdVA = new bool[4];
			this.EKdgahUfsHeDKHIOCseYNRttkxoL = new bool[4];
			this.BEygXQBvOAjKWDVvJHFwhTPApeGv = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
			if (this.zUkJaCIFgjbjEfdUdqirlWtJCabe)
			{
				this.azSagwZdefVpTHmqbTzKmXIEQBOs();
			}
		}
		catch (Exception)
		{
			this.OnDestroy();
			throw;
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060001AC RID: 428 RVA: 0x00017A38 File Offset: 0x00015C38
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].koSWpYKtPEUQiynterRcPOcbAUJFA)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060001AD RID: 429 RVA: 0x0000350E File Offset: 0x0000170E
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060001AE RID: 430 RVA: 0x00002989 File Offset: 0x00000B89
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060001AF RID: 431 RVA: 0x00003511 File Offset: 0x00001711
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			return InputSource.XInput;
		}
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x00017A68 File Offset: 0x00015C68
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		if (this.MpuFqIxzZStYbNDfsgjWBlArobUS)
		{
			this.ddZIKtCPHJxQTWkFxZTdoPRCcRIAA = new rStRdHptVddpnzaWcosOFINXXsfo.AkhlRjGOzcFDNJukcgdEMRWmTmkl(1f);
		}
		this.jlbyHxwLnqBDKJWmJLUYHzdETztX = new rStRdHptVddpnzaWcosOFINXXsfo.xpvlQJTdZwMJtUiTIQBexAWhdkCK();
		if (this.yxLOUcgvbGVJcfoExkgtYXriASAI == null)
		{
			this.yxLOUcgvbGVJcfoExkgtYXriASAI = new rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz[4];
			for (int i = 0; i < 4; i++)
			{
				rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp otEmiDWKGCUVyQNninyRJjSaflzp = new rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp(i, this.RDDGsKhPGRxSGrzskkdSrcDyivNJA);
				GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp.ThreadUpdateEvent += new Action(otEmiDWKGCUVyQNninyRJjSaflzp.EwmlTaqWoGVfqTakyNVBvShRhRvJ);
				GrmYzpkdXgSvvtqhhHohmwkdjyLG.HFOBWwEMILqpFCGhCnhSAxJPLHpcA.ThreadUpdateEvent += new Action(otEmiDWKGCUVyQNninyRJjSaflzp.bFxjTzKropwkiAzoKCoTFdMuvMRN);
				this.yxLOUcgvbGVJcfoExkgtYXriASAI[i] = new rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz(i, this.zUkJaCIFgjbjEfdUdqirlWtJCabe, otEmiDWKGCUVyQNninyRJjSaflzp, this.egibkHgSBZlHtPvNtzLpfQHgEjTe, new Action(this.SystemDeviceDisconnected));
			}
		}
		this.naThORCcpQKPRGAxVNTZaWPCmKUU(true);
		this.Update(UpdateLoopType.Update);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x00017B28 File Offset: 0x00015D28
	[CustomObfuscation(rename = false)]
	public override void Update(UpdateLoopType currentUpdateLoop)
	{
		this.eOIusQpLSeegcetjARsSboNJzeyRA = currentUpdateLoop;
		this.yYKAfeAzGmhtUEvOaCFJaOsdGTAnc();
		for (int i = 0; i < 4; i++)
		{
			if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[i] != null && this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].koSWpYKtPEUQiynterRcPOcbAUJFA)
			{
				this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].Update();
			}
		}
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x00017B74 File Offset: 0x00015D74
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn != null)
		{
			this.vjnGWkPTyyuSROLeXgGRquFPbkMn.GrwGosUQDXkAAFogxIRNahwqTVnCA();
		}
		if (this.yxLOUcgvbGVJcfoExkgtYXriASAI != null)
		{
			for (int i = 0; i < 4; i++)
			{
				if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[i] != null)
				{
					if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp != null)
					{
						GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp.ThreadUpdateEvent -= new Action(this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].jzOOmXPtIeNEQBbpIhhgBcAdWihCA.EwmlTaqWoGVfqTakyNVBvShRhRvJ);
					}
					if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.HFOBWwEMILqpFCGhCnhSAxJPLHpcA != null)
					{
						GrmYzpkdXgSvvtqhhHohmwkdjyLG.HFOBWwEMILqpFCGhCnhSAxJPLHpcA.ThreadUpdateEvent -= new Action(this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].jzOOmXPtIeNEQBbpIhhgBcAdWihCA.bFxjTzKropwkiAzoKCoTFdMuvMRN);
					}
					this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].Dispose();
				}
			}
		}
		ChuVkViqZtAxKaNtXVsGobYARodPA.sdebgEdmUYJFMxYPbVhvRLRcLXDI();
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00003514 File Offset: 0x00001714
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.BEygXQBvOAjKWDVvJHFwhTPApeGv;
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000351C File Offset: 0x0000171C
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int assignedControllerId, ControllerDataUpdater data)
	{
		this.yxLOUcgvbGVJcfoExkgtYXriASAI[assignedControllerId].FillData(data);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000352C File Offset: 0x0000172C
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
		this.naThORCcpQKPRGAxVNTZaWPCmKUU(true);
		this.fmzcqwuKMVzfQqncZUJBkgMlHCdX();
		if (this._SystemDeviceConnectedEvent != null)
		{
			this._SystemDeviceConnectedEvent.Invoke();
		}
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000354E File Offset: 0x0000174E
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
		this.naThORCcpQKPRGAxVNTZaWPCmKUU(true);
		this.fmzcqwuKMVzfQqncZUJBkgMlHCdX();
		if (this._SystemDeviceDisconnectedEvent != null)
		{
			this._SystemDeviceDisconnectedEvent.Invoke();
		}
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00002987 File Offset: 0x00000B87
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00002989 File Offset: 0x00000B89
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		return null;
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00002989 File Offset: 0x00000B89
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		return null;
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060001BA RID: 442 RVA: 0x000028E8 File Offset: 0x00000AE8
	FtihauKxvHeWtTboNlOCJnMibaEF pdZbsYKWMsxxUIWtRSmSPbWHFntHA.JbCTZBeeoKEMXmXxGpCrVjrKEIiD
	{
		get
		{
			return FtihauKxvHeWtTboNlOCJnMibaEF.XInput;
		}
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00003570 File Offset: 0x00001770
	bool pdZbsYKWMsxxUIWtRSmSPbWHFntHA.FsXgepUjPcmFBTHfLgXhGXFGxMApA(string A_1, string A_2, string A_3, PidVid A_4)
	{
		return this.mGTtCKfbVLKPwzPxBemfCmGBXofh.Invoke(A_4) || rStRdHptVddpnzaWcosOFINXXsfo.OuMnrIfRskxFzLLWBbCsxdXofkgy(A_1, A_2, A_3, MiscTools.CreateHIDProductGuid((int)A_4.vendorId, (int)A_4.productId));
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000359E File Offset: 0x0000179E
	private bool BCYdHtTjJiEQtGIFlAwaWrMnPmiBA()
	{
		if (this.eOIusQpLSeegcetjARsSboNJzeyRA != this.IFsjIqpKfXUKwRxCHqYyrOyfPTZq)
		{
			return false;
		}
		bool flag = this.ddZIKtCPHJxQTWkFxZTdoPRCcRIAA.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA();
		if (flag)
		{
			this.naThORCcpQKPRGAxVNTZaWPCmKUU(true);
		}
		return flag;
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000035C5 File Offset: 0x000017C5
	private void naThORCcpQKPRGAxVNTZaWPCmKUU(bool A_1)
	{
		this.ZirgPUZDWzqzqnekeCOYpArOEzDh = A_1;
		if (this.MpuFqIxzZStYbNDfsgjWBlArobUS)
		{
			this.ddZIKtCPHJxQTWkFxZTdoPRCcRIAA.OkaeftqtroQqeGfdpLGwAvXCdUiy();
		}
	}

	// Token: 0x060001BE RID: 446 RVA: 0x000035E1 File Offset: 0x000017E1
	private void fmzcqwuKMVzfQqncZUJBkgMlHCdX()
	{
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn != null)
		{
			this.vjnGWkPTyyuSROLeXgGRquFPbkMn.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
		}
	}

	// Token: 0x060001BF RID: 447 RVA: 0x000035F6 File Offset: 0x000017F6
	private void azSagwZdefVpTHmqbTzKmXIEQBOs()
	{
		new hbQlAcQyzQdCJuPDVAxcQioEgZBp(ToGhwifxIypHxojyehycJtXIPvBJ.Any).kUbbKDBZgGGeBbqdLoARkBvNrJDi;
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00017C18 File Offset: 0x00015E18
	private void yYKAfeAzGmhtUEvOaCFJaOsdGTAnc()
	{
		bool flag = false;
		if (this.MpuFqIxzZStYbNDfsgjWBlArobUS)
		{
			flag = this.BCYdHtTjJiEQtGIFlAwaWrMnPmiBA();
		}
		if (!flag && this.ZirgPUZDWzqzqnekeCOYpArOEzDh)
		{
			this.LUpnDBiHuXILDLxsKeUEOVJExdzh(this.bNmiyxZNAdUVPgycDpiTZnzmVMUk());
			this.naThORCcpQKPRGAxVNTZaWPCmKUU(false);
			this.fmzcqwuKMVzfQqncZUJBkgMlHCdX();
			return;
		}
		if (this.ZirgPUZDWzqzqnekeCOYpArOEzDh)
		{
			this.AdaSNRzMPcXVgKKmpWnKRuytpnin();
		}
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn.gzIIkMaidHPMuPBlPQsddPfxxIuE && this.vjnGWkPTyyuSROLeXgGRquFPbkMn.sCJPasdRFrnpnyaagiOrgFhXeJCIA())
		{
			this.LzIAbOSochCsEcBgusKUvfVAtbZi();
		}
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00003608 File Offset: 0x00001808
	private void AdaSNRzMPcXVgKKmpWnKRuytpnin()
	{
		this.ZirgPUZDWzqzqnekeCOYpArOEzDh = false;
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn.gzIIkMaidHPMuPBlPQsddPfxxIuE)
		{
			return;
		}
		this.vjnGWkPTyyuSROLeXgGRquFPbkMn.VfwQnlbFhenbWmsaMZNkbKAbsjJe();
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00017C8C File Offset: 0x00015E8C
	private void LzIAbOSochCsEcBgusKUvfVAtbZi()
	{
		bool[] array = this.hkJsWlTDRcbZHcvOsglHtOlEMIdVA;
		lock (array)
		{
			Array.Copy(this.hkJsWlTDRcbZHcvOsglHtOlEMIdVA, this.EKdgahUfsHeDKHIOCseYNRttkxoL, 4);
		}
		this.LUpnDBiHuXILDLxsKeUEOVJExdzh(this.EKdgahUfsHeDKHIOCseYNRttkxoL);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00017CE0 File Offset: 0x00015EE0
	private bool nUpBCZGuJpSENqNSHimdEDvZPTbg()
	{
		bool[] array = this.hkJsWlTDRcbZHcvOsglHtOlEMIdVA;
		lock (array)
		{
			for (int i = 0; i < 4; i++)
			{
				if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[i] != null)
				{
					this.hkJsWlTDRcbZHcvOsglHtOlEMIdVA[i] = this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].KaXmNweRydvesMbVXBIYrKvqHRcB(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG.Synchronous);
				}
			}
		}
		return true;
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00017D40 File Offset: 0x00015F40
	private bool[] bNmiyxZNAdUVPgycDpiTZnzmVMUk()
	{
		for (int i = 0; i < 4; i++)
		{
			this.EKdgahUfsHeDKHIOCseYNRttkxoL[i] = this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].KaXmNweRydvesMbVXBIYrKvqHRcB(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG.Synchronous);
		}
		return this.EKdgahUfsHeDKHIOCseYNRttkxoL;
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x00017D78 File Offset: 0x00015F78
	private void LUpnDBiHuXILDLxsKeUEOVJExdzh(bool[] A_1)
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[i] != null && this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].rEJFfsBpVdSJATxCvAKedUxbuRQp)
			{
				bool flag = A_1[i];
				this.yxLOUcgvbGVJcfoExkgtYXriASAI[i].NlulwyPWBntgHFxsgQvFhIqboqRf(flag);
				if (!flag)
				{
					this.qTgfqstOHykmuAJBmjBHyLnSiaaEA(this.yxLOUcgvbGVJcfoExkgtYXriASAI[i], false);
				}
			}
		}
		for (int j = 0; j < 4; j++)
		{
			if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[j] != null && !this.yxLOUcgvbGVJcfoExkgtYXriASAI[j].rEJFfsBpVdSJATxCvAKedUxbuRQp)
			{
				bool flag2 = A_1[j];
				this.yxLOUcgvbGVJcfoExkgtYXriASAI[j].NlulwyPWBntgHFxsgQvFhIqboqRf(flag2);
				if (flag2 && !this.qTgfqstOHykmuAJBmjBHyLnSiaaEA(this.yxLOUcgvbGVJcfoExkgtYXriASAI[j], true))
				{
					num |= ((j == 0) ? 1 : (1 << j));
				}
			}
		}
		for (int k = 0; k < 4; k++)
		{
			if (this.yxLOUcgvbGVJcfoExkgtYXriASAI[k] != null)
			{
				int num2 = ((k == 0) ? 1 : (1 << k));
				if ((num & num2) != 1 << k)
				{
					this.yxLOUcgvbGVJcfoExkgtYXriASAI[k].QeEdDhaNOHAYjeAkUooPnVvXTwFd(A_1[k]);
				}
			}
		}
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00017E78 File Offset: 0x00016078
	private bool qTgfqstOHykmuAJBmjBHyLnSiaaEA(rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz A_1, bool A_2)
	{
		if (A_2)
		{
			A_1.fSYGboJqgUeZYWWwHEtsDYpGtLrtA();
			if (!A_1.XPreFomKiedepJAGQSrYDnErVKwaA)
			{
				return false;
			}
			int num = this.jlbyHxwLnqBDKJWmJLUYHzdETztX.gZZDzaWmcMwoOdkZfVKBOSThGJwq(A_1.bbNUgWVWABvuGZEmYnScDskFlkOf, false);
			if (num >= 0)
			{
				A_1.rewiredId = this.jlbyHxwLnqBDKJWmJLUYHzdETztX.JwYCBMeJjWpezHyIEgtMnfgdxMdiD(num);
				this.jlbyHxwLnqBDKJWmJLUYHzdETztX.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(num, A_1, true);
			}
			else
			{
				A_1.rewiredId = this.xcTaXXCfLnyJMShHyXhtBSfbRnlq.Invoke();
				this.jlbyHxwLnqBDKJWmJLUYHzdETztX.cTQbVYvFauMYGPqSflkMcOJryQV(A_1, true);
			}
			if (this._UpdateControllerInfoEvent != null)
			{
				this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(A_1));
			}
			BridgedController bridgedController = A_1.ToBridgedController();
			if (this._DeviceConnectedEvent != null)
			{
				this._DeviceConnectedEvent.Invoke(bridgedController);
			}
		}
		else
		{
			int num2 = this.jlbyHxwLnqBDKJWmJLUYHzdETztX.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1.rewiredId, A_1.bbNUgWVWABvuGZEmYnScDskFlkOf, true);
			if (num2 >= 0)
			{
				this.jlbyHxwLnqBDKJWmJLUYHzdETztX.mPYmNChMsUlGnUYlVGjLORzfDcOk(num2, false);
			}
			ControllerDisconnectedEventArgs controllerDisconnectedEventArgs = A_1.ToControllerDisconnectedEventArgs();
			A_1.GkzcmpFhQhMwHffHQXhdagUVZtgs();
			if (this._DeviceDisconnectedEvent != null)
			{
				this._DeviceDisconnectedEvent.Invoke(controllerDisconnectedEventArgs);
			}
		}
		return true;
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00017FD4 File Offset: 0x000161D4
	public static bool OuMnrIfRskxFzLLWBbCsxdXofkgy(string A_0, string A_1, string A_2, Guid A_3)
	{
		if (ArrayTools.Contains<Guid>(rStRdHptVddpnzaWcosOFINXXsfo.rjTJzKaqpEthXGLWixfJYPFNmiVN, A_3))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(A_1))
		{
			for (int i = 0; i < rStRdHptVddpnzaWcosOFINXXsfo.FJVHeBGsICrOYrpDPWfecTjDionK.Length; i++)
			{
				if (A_1.Equals(rStRdHptVddpnzaWcosOFINXXsfo.FJVHeBGsICrOYrpDPWfecTjDionK[i], 5))
				{
					return true;
				}
			}
		}
		if (!string.IsNullOrEmpty(A_2))
		{
			for (int j = 0; j < rStRdHptVddpnzaWcosOFINXXsfo.HDRetoXWLNawJpeAnufCAYEtCVFT.Length; j++)
			{
				if (Regex.IsMatch(A_2, rStRdHptVddpnzaWcosOFINXXsfo.HDRetoXWLNawJpeAnufCAYEtCVFT[j], 1))
				{
					return true;
				}
			}
		}
		A_0 = A_0.ToLower();
		int num = A_0.IndexOf("vid_");
		return num >= 0 && A_0.IndexOf("ig_") >= num;
	}

	// Token: 0x04000159 RID: 345
	public const int XagMsJbGflgxtbOraOSqsOqIXmrlA = 4;

	// Token: 0x0400015A RID: 346
	public const int tWvpjlHoNsqdFBmdhmegyYrvGBVo = 32768;

	// Token: 0x0400015B RID: 347
	public const int uTSfDkgpeKriUoJmlDzDzdnPpdqpA = -32768;

	// Token: 0x0400015C RID: 348
	public const int cZAmHRNNpxHVkAhwXiWPwRmhzQmz = 255;

	// Token: 0x0400015D RID: 349
	public const int NkYXEVnaopyMaJIPzGQFCdIJroduA = 0;

	// Token: 0x0400015E RID: 350
	public const int UMAAICeasSlGujieYpQcBNkVVEaI = 18;

	// Token: 0x0400015F RID: 351
	public const int nqByAJJDWepCKzCoQbSEEcqCHbZWA = 14;

	// Token: 0x04000160 RID: 352
	public const int SbDXHzDeeYyQYMNkAopBbEhQFFyT = 6;

	// Token: 0x04000161 RID: 353
	public const int phnmpvdBfNDnqgiqfOqBVggzuZsuA = 15;

	// Token: 0x04000162 RID: 354
	private rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz[] yxLOUcgvbGVJcfoExkgtYXriASAI;

	// Token: 0x04000163 RID: 355
	private bool ZirgPUZDWzqzqnekeCOYpArOEzDh;

	// Token: 0x04000164 RID: 356
	private rStRdHptVddpnzaWcosOFINXXsfo.AkhlRjGOzcFDNJukcgdEMRWmTmkl ddZIKtCPHJxQTWkFxZTdoPRCcRIAA;

	// Token: 0x04000165 RID: 357
	private rStRdHptVddpnzaWcosOFINXXsfo.xpvlQJTdZwMJtUiTIQBexAWhdkCK jlbyHxwLnqBDKJWmJLUYHzdETztX;

	// Token: 0x04000166 RID: 358
	private OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool> vjnGWkPTyyuSROLeXgGRquFPbkMn;

	// Token: 0x04000167 RID: 359
	private bool[] hkJsWlTDRcbZHcvOsglHtOlEMIdVA;

	// Token: 0x04000168 RID: 360
	private bool[] EKdgahUfsHeDKHIOCseYNRttkxoL;

	// Token: 0x04000169 RID: 361
	private bool zUkJaCIFgjbjEfdUdqirlWtJCabe;

	// Token: 0x0400016A RID: 362
	private readonly bool LpwLTpJrrRXMpEuflNZnwLLLKCWh;

	// Token: 0x0400016B RID: 363
	private readonly UpdateLoopSetting RDDGsKhPGRxSGrzskkdSrcDyivNJA;

	// Token: 0x0400016C RID: 364
	private UpdateLoopType eOIusQpLSeegcetjARsSboNJzeyRA;

	// Token: 0x0400016D RID: 365
	private UpdateLoopType IFsjIqpKfXUKwRxCHqYyrOyfPTZq;

	// Token: 0x0400016E RID: 366
	private Action<int, ControllerDataUpdater> BEygXQBvOAjKWDVvJHFwhTPApeGv;

	// Token: 0x0400016F RID: 367
	private bool MpuFqIxzZStYbNDfsgjWBlArobUS;

	// Token: 0x04000170 RID: 368
	private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

	// Token: 0x04000171 RID: 369
	private Func<int> xcTaXXCfLnyJMShHyXhtBSfbRnlq;

	// Token: 0x04000172 RID: 370
	private Func<PidVid, bool> mGTtCKfbVLKPwzPxBemfCmGBXofh;

	// Token: 0x04000173 RID: 371
	private static Guid[] rjTJzKaqpEthXGLWixfJYPFNmiVN = new Guid[]
	{
		new Guid("72100955-0000-0000-0000-504944564944"),
		new Guid("02e0045e-0000-0000-0000-504944564944")
	};

	// Token: 0x04000174 RID: 372
	private static string[] FJVHeBGsICrOYrpDPWfecTjDionK = new string[] { "Xbox Bluetooth Gamepad" };

	// Token: 0x04000175 RID: 373
	private static string[] HDRetoXWLNawJpeAnufCAYEtCVFT = new string[] { "Xbox Wireless Controller.*" };

	// Token: 0x0200002B RID: 43
	private class qnLvwzHsmuBiRdyzXRPjYLAWGmAz : IInputManagerJoystick, IInputManagerJoystickPublic, IDisposable
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00018074 File Offset: 0x00016274
		public string lencmqNyuCJYFrMuzyaZnULlFWvf
		{
			get
			{
				string text = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
				if (text == string.Empty)
				{
					return string.Empty;
				}
				return text + " " + this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb.ToString();
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000362B File Offset: 0x0000182B
		public string BUkVGCVLFWiSjoGtUnQCMNTpOQUm
		{
			get
			{
				if (!this.koSWpYKtPEUQiynterRcPOcbAUJFA)
				{
					return string.Empty;
				}
				return this.bbNUgWVWABvuGZEmYnScDskFlkOf.ToString();
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000364C File Offset: 0x0000184C
		public bool koSWpYKtPEUQiynterRcPOcbAUJFA
		{
			get
			{
				if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA == null || !this.XPreFomKiedepJAGQSrYDnErVKwaA)
				{
					return false;
				}
				if (this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ && !this.JPOlFSCpjECvEDOpfbRldZKXKgkIA(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG.Asynchronous))
				{
					this.xHDkvBmhAlWanbGIVKVqBVcnrTxI();
				}
				return this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000367D File Offset: 0x0000187D
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00003685 File Offset: 0x00001885
		[CustomObfuscation(rename = false)]
		public int rewiredId
		{
			get
			{
				return this.WMKCnXERvzDnEvOcgjagIFpCogBW;
			}
			set
			{
				this.WMKCnXERvzDnEvOcgjagIFpCogBW = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000368E File Offset: 0x0000188E
		[CustomObfuscation(rename = false)]
		public int inputManagerId
		{
			get
			{
				return this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001CF RID: 463 RVA: 0x000180B4 File Offset: 0x000162B4
		[CustomObfuscation(rename = false)]
		public string name
		{
			get
			{
				if (this.zUkJaCIFgjbjEfdUdqirlWtJCabe)
				{
					return this.bbNUgWVWABvuGZEmYnScDskFlkOf.ToString() + " " + (this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb + 1).ToString();
				}
				return "XInput " + this.bbNUgWVWABvuGZEmYnScDskFlkOf.ToString() + " " + (this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb + 1).ToString();
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00003696 File Offset: 0x00001896
		[CustomObfuscation(rename = false)]
		public long? systemId
		{
			get
			{
				return new long?((long)this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00002AC4 File Offset: 0x00000CC4
		[CustomObfuscation(rename = false)]
		public int unityId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00002989 File Offset: 0x00000B89
		[CustomObfuscation(rename = false)]
		public Controller.Extension extension
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000036A4 File Offset: 0x000018A4
		[CustomObfuscation(rename = false)]
		public Guid instanceGuid
		{
			get
			{
				return this.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000036AC File Offset: 0x000018AC
		[CustomObfuscation(rename = false)]
		public Guid persistentGuid
		{
			get
			{
				return this.instanceGuid;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000036B4 File Offset: 0x000018B4
		[CustomObfuscation(rename = false)]
		public void SetVibration(float amount, int motorIndex)
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.vvdcSqUTHAhXvlKWfHpvBINTDtQIA(amount, motorIndex);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000036C3 File Offset: 0x000018C3
		[CustomObfuscation(rename = false)]
		public void StopVibration()
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.yUJKoebjlETuxAzdtHdKeIGHUnQo();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00018128 File Offset: 0x00016328
		public qnLvwzHsmuBiRdyzXRPjYLAWGmAz(int A_1, bool A_2, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp A_3, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_4, Action A_5)
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA = A_3;
			this.zUkJaCIFgjbjEfdUdqirlWtJCabe = A_2;
			this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb = A_1;
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_4;
			this.wCvisaAYQKqJTKupEqoJffMLGWUEb = A_5;
			this.WMKCnXERvzDnEvOcgjagIFpCogBW = -1;
			this.SDjJdagqrhCgNtNyFiiKkVyHggeY = 6;
			this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA = 15;
			this.eKPGFOcFPlOtHErqouZhkojiFTgT = this.SDjJdagqrhCgNtNyFiiKkVyHggeY;
			this.vLaaBgaKFLQczokgcihjAkbcGHeaA = this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA;
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv = new float[this.SDjJdagqrhCgNtNyFiiKkVyHggeY];
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL = new bool[this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA];
			this.SyOjelaHkFPvJzJtHbIDGJuGHbRPA();
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000181B8 File Offset: 0x000163B8
		[CustomObfuscation(rename = false)]
		public void Update()
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.HOCTOnJCEBwbAFHAZCrpWwdoPHpT();
			bool[] array = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.MpzEAQZZCWSpuxlHyZGXVeatChUh;
			this.FYQGHQTzShsfzcxmrQDHTatNLkCA(array, ref this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.qtpOEjByiGkRDQJzlCFIiQzFjRIm);
			this.kPgCAIisZCleKjytYcMeUvQgXrdL(array, ref this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.qtpOEjByiGkRDQJzlCFIiQzFjRIm);
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.hEryEwIVTamTfyRLtNPHKsRXUgIH();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000036D0 File Offset: 0x000018D0
		public void QeEdDhaNOHAYjeAkUooPnVvXTwFd(bool A_1)
		{
			if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA == null)
			{
				return;
			}
			this.rEJFfsBpVdSJATxCvAKedUxbuRQp = A_1;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000036E2 File Offset: 0x000018E2
		public bool JPOlFSCpjECvEDOpfbRldZKXKgkIA(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG A_1)
		{
			this.NlulwyPWBntgHFxsgQvFhIqboqRf(this.KaXmNweRydvesMbVXBIYrKvqHRcB(A_1));
			return this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000036F7 File Offset: 0x000018F7
		public bool KaXmNweRydvesMbVXBIYrKvqHRcB(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG A_1)
		{
			return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA != null && this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.KaXmNweRydvesMbVXBIYrKvqHRcB(A_1);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000370F File Offset: 0x0000190F
		public void NlulwyPWBntgHFxsgQvFhIqboqRf(bool A_1)
		{
			this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = A_1;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00003718 File Offset: 0x00001918
		public void fSYGboJqgUeZYWWwHEtsDYpGtLrtA()
		{
			if (!this.XPreFomKiedepJAGQSrYDnErVKwaA || this.cYjDcfEfnuXExWnhCXlFancUQVTdb())
			{
				this.SyOjelaHkFPvJzJtHbIDGJuGHbRPA();
			}
			if (this.XPreFomKiedepJAGQSrYDnErVKwaA && this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ)
			{
				this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.TEwYjEDbzZjYZDEuYEctwKefaomS();
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001820C File Offset: 0x0001640C
		public void GkzcmpFhQhMwHffHQXhdagUVZtgs()
		{
			this.WMKCnXERvzDnEvOcgjagIFpCogBW = -1;
			this.XPreFomKiedepJAGQSrYDnErVKwaA = false;
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.wejweBCEoVkOgYVBTTdMeFDvITGZ();
			Array.Clear(this.AVYDYKpOclvlYpRHMUhMqUPLvHBv, 0, this.AVYDYKpOclvlYpRHMUhMqUPLvHBv.Length);
			Array.Clear(this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL, 0, this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL.Length);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0001825C File Offset: 0x0001645C
		[CustomObfuscation(rename = false)]
		public void FillData(ControllerDataUpdater dataUpdater)
		{
			if (this.SDjJdagqrhCgNtNyFiiKkVyHggeY != dataUpdater.axisCount || this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA != dataUpdater.buttonCount)
			{
				throw new Exception("This controller signature does not match the data object!");
			}
			for (int i = 0; i < this.SDjJdagqrhCgNtNyFiiKkVyHggeY; i++)
			{
				dataUpdater.axisValues[i] = this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[i];
			}
			for (int j = 0; j < this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA; j++)
			{
				dataUpdater.buttonValues[j] = this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[j];
			}
			if (this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && !dataUpdater.hasReceivedInput)
			{
				dataUpdater.hasReceivedInput = true;
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000182EC File Offset: 0x000164EC
		public BridgedControllerHWInfo AlOBaihKsgEooBEKIMoHBerMcLbiA()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedControllerHWInfo);
			return bridgedControllerHWInfo;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00018308 File Offset: 0x00016508
		[CustomObfuscation(rename = false)]
		public BridgedController ToBridgedController()
		{
			BridgedController bridgedController = new BridgedController();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedController);
			return bridgedController;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000374B File Offset: 0x0000194B
		[CustomObfuscation(rename = false)]
		public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
		{
			return new ControllerDisconnectedEventArgs(this.WMKCnXERvzDnEvOcgjagIFpCogBW);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00018324 File Offset: 0x00016524
		private void SyOjelaHkFPvJzJtHbIDGJuGHbRPA()
		{
			if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA == null || !this.JPOlFSCpjECvEDOpfbRldZKXKgkIA(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG.Synchronous))
			{
				return;
			}
			try
			{
				this.AAlBZCENtoEqBKPeooKyBzzHNbNTb();
				SdUcCeSdifcKFFlteZBykDnejovw sdUcCeSdifcKFFlteZBykDnejovw = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.viNgfDsAcUptYiEmprOGGjYDOxgK.RcthrFuzavOdzLDqOsZKXizYNoVP(djpqxhhCVoOebLAMdJjqZnEUInV.Any);
				this.HOIhUzTSAxzHWIqZfuPFGGKVJvWj = sdUcCeSdifcKFFlteZBykDnejovw.OZZapMhlhfJRtEcokvdNbCQiScWH;
				this.bbNUgWVWABvuGZEmYnScDskFlkOf = (XInputDeviceSubType)sdUcCeSdifcKFFlteZBykDnejovw.ImufyBanTsNUNdmTRrZVsyksTjLR;
				GPikqRHurNFSpmbObcSFpjTxnpYA gpikqRHurNFSpmbObcSFpjTxnpYA = default(GPikqRHurNFSpmbObcSFpjTxnpYA);
				if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.viNgfDsAcUptYiEmprOGGjYDOxgK.vvdcSqUTHAhXvlKWfHpvBINTDtQIA(gpikqRHurNFSpmbObcSFpjTxnpYA).ncAZFVDhAVJCyXaVlcmeKhWizFJgA)
				{
					this.bniZbaELVQduPyLUUMiwkSPtGTcc = true;
				}
				this.wbqioQcdquuiSoNhvNRSWzZSClCx = (sdUcCeSdifcKFFlteZBykDnejovw.sBylmCYTeXpjPeYiZCknlbGuAZIM & mpTjwHRRHbCUGRsaUErZrrMfbqoS.VoiceSupported) == mpTjwHRRHbCUGRsaUErZrrMfbqoS.VoiceSupported;
				this.GOFgEzQGyWTfRFJLutEjeqRbSBXk();
				this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.hardwareMapIdentifier.guid;
				this.AkLADYodXJnJGGPNhOSasrseqMjB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.controllerName;
				this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.TEwYjEDbzZjYZDEuYEctwKefaomS();
				this.dHeWNIXRKSucVWHohbWBFhiWPCuWA = MiscTools.CreateGuidHashSHA1(this.HOIhUzTSAxzHWIqZfuPFGGKVJvWj + this.bbNUgWVWABvuGZEmYnScDskFlkOf + this.AbmQogCkCsfxtaUFfPUeXAsKhWSCb);
				this.XPreFomKiedepJAGQSrYDnErVKwaA = true;
			}
			catch (Exception)
			{
				this.XPreFomKiedepJAGQSrYDnErVKwaA = false;
				this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = false;
				this.dHeWNIXRKSucVWHohbWBFhiWPCuWA = Guid.Empty;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00018450 File Offset: 0x00016650
		private bool cYjDcfEfnuXExWnhCXlFancUQVTdb()
		{
			try
			{
				if (this.bbNUgWVWABvuGZEmYnScDskFlkOf != (XInputDeviceSubType)this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.viNgfDsAcUptYiEmprOGGjYDOxgK.RcthrFuzavOdzLDqOsZKXizYNoVP(djpqxhhCVoOebLAMdJjqZnEUInV.Any).ImufyBanTsNUNdmTRrZVsyksTjLR)
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00003758 File Offset: 0x00001958
		private void AAlBZCENtoEqBKPeooKyBzzHNbNTb()
		{
			this.wbqioQcdquuiSoNhvNRSWzZSClCx = false;
			this.bniZbaELVQduPyLUUMiwkSPtGTcc = false;
			this.rEJFfsBpVdSJATxCvAKedUxbuRQp = false;
			this.XPreFomKiedepJAGQSrYDnErVKwaA = false;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00003776 File Offset: 0x00001976
		private void xHDkvBmhAlWanbGIVKVqBVcnrTxI()
		{
			if (this.wCvisaAYQKqJTKupEqoJffMLGWUEb != null)
			{
				this.wCvisaAYQKqJTKupEqoJffMLGWUEb.Invoke();
			}
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.wejweBCEoVkOgYVBTTdMeFDvITGZ();
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00018498 File Offset: 0x00016698
		private void FYQGHQTzShsfzcxmrQDHTatNLkCA(bool[] A_1, ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_2)
		{
			HardwareJoystickMap.Platform_XInput_Base.Axis[] axes_orig = ((HardwareJoystickMap.Platform_XInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Axes_orig;
			if (axes_orig == null)
			{
				return;
			}
			for (int i = 0; i < axes_orig.Length; i++)
			{
				if (i >= this.SDjJdagqrhCgNtNyFiiKkVyHggeY)
				{
					throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
				}
				this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[i] = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(axes_orig[i], A_1, ref A_2);
				if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[i] != 0f)
				{
					this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
				}
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00018514 File Offset: 0x00016714
		private void kPgCAIisZCleKjytYcMeUvQgXrdL(bool[] A_1, ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_2)
		{
			HardwareJoystickMap.Platform_XInput_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_XInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
			if (buttons_orig == null)
			{
				return;
			}
			for (int i = 0; i < buttons_orig.Length; i++)
			{
				if (i >= this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA)
				{
					throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
				}
				this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[i] = this.lgCFpiFitAfPcatEBYUAIngRrzckA(buttons_orig[i], A_1, ref A_2);
				if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[i])
				{
					this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
				}
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001858C File Offset: 0x0001678C
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(HardwareJoystickMap.Platform_XInput_Base.Axis A_1, bool[] A_2, ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_3)
		{
			if (A_1.sourceType == HardwareElementSourceType.Axis)
			{
				if (A_1.sourceAxis == XInputAxis.None)
				{
					return 0f;
				}
				return this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1.sourceAxis, ref A_3);
			}
			else
			{
				if (A_1.sourceType != HardwareElementSourceType.Button)
				{
					return 0f;
				}
				if (A_1.sourceButton == XInputButton.None)
				{
					return 0f;
				}
				if (!this.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1.sourceButton, A_2))
				{
					return 0f;
				}
				float num;
				if (A_1.buttonAxisContribution == Pole.Positive)
				{
					num = 1f;
				}
				else
				{
					num = -1f;
				}
				return num;
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00018608 File Offset: 0x00016808
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(XInputAxis A_1, ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_2)
		{
			float num;
			switch (A_1)
			{
			case XInputAxis.LeftThumbX:
				num = rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_2.rjjaCAhECBSMOiQEtNDAkXvdyrAaA);
				break;
			case XInputAxis.LeftThumbY:
				num = rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_2.VcXbUTHATqifnKmrMsCtiVFFnVSfb);
				break;
			case XInputAxis.RightThumbX:
				num = rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_2.DYVousuYaiQfAnamMRaoBziBxPec);
				break;
			case XInputAxis.RightThumbY:
				num = rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_2.xLyzrYwgVDkPviPMPGTTEqdXsoXB);
				break;
			case XInputAxis.LeftTrigger:
				num = rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.lnjiBHpYCgHMZHWZRZFHCGrAfNTk((int)A_2.NjfbxqmQAVTWiGxRLAPZGrswtZFA);
				break;
			case XInputAxis.RightTrigger:
				num = rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.lnjiBHpYCgHMZHWZRZFHCGrAfNTk((int)A_2.xahzUdbtPEVSKHiUylEvoDobqUon);
				break;
			default:
				return 0f;
			}
			return num;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00018694 File Offset: 0x00016894
		private bool lgCFpiFitAfPcatEBYUAIngRrzckA(HardwareJoystickMap.Platform_XInput_Base.Button A_1, bool[] A_2, ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_3)
		{
			if (A_1.sourceType == HardwareElementSourceType.Button)
			{
				return A_1.sourceButton != XInputButton.None && this.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1.sourceButton, A_2);
			}
			if (A_1.sourceType != HardwareElementSourceType.Axis)
			{
				return false;
			}
			if (A_1.sourceAxis == XInputAxis.None)
			{
				return false;
			}
			float num = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1.sourceAxis, ref A_3);
			if (MathTools.Abs(num) <= A_1.axisDeadZone)
			{
				return false;
			}
			if (A_1.sourceAxisPole == Pole.Positive)
			{
				if (num < 0f)
				{
					return false;
				}
			}
			else if (num > 0f)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00018714 File Offset: 0x00016914
		private bool lgCFpiFitAfPcatEBYUAIngRrzckA(XInputButton A_1, bool[] A_2)
		{
			switch (A_1)
			{
			case XInputButton.A:
				return A_2[11];
			case XInputButton.B:
				return A_2[12];
			case XInputButton.X:
				return A_2[13];
			case XInputButton.Y:
				return A_2[14];
			case XInputButton.LeftShoulder:
				return A_2[8];
			case XInputButton.RightShoulder:
				return A_2[9];
			case XInputButton.LeftThumb:
				return A_2[6];
			case XInputButton.RightThumb:
				return A_2[7];
			case XInputButton.Start:
				return A_2[4];
			case XInputButton.Back:
				return A_2[5];
			case XInputButton.DPadUp:
				return A_2[0];
			case XInputButton.DPadRight:
				return A_2[3];
			case XInputButton.DPadDown:
				return A_2[1];
			case XInputButton.DPadLeft:
				return A_2[2];
			case XInputButton.Guide:
				return A_2[10];
			default:
				return false;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000187AC File Offset: 0x000169AC
		private void GOFgEzQGyWTfRFJLutEjeqRbSBXk()
		{
			this.QiNygOJBEjbBXxznTpjUYtxFsOQg = this.egibkHgSBZlHtPvNtzLpfQHgEjTe.Invoke(this.AlOBaihKsgEooBEKIMoHBerMcLbiA());
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg == null)
			{
				Logger.LogError("Default hardware map not found!");
				return;
			}
			this.SDjJdagqrhCgNtNyFiiKkVyHggeY = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.axisCount;
			this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.buttonCount;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00003796 File Offset: 0x00001996
		private bool KkwYIWRQXebHjFHolMNFFIarsxoP(ref GPikqRHurNFSpmbObcSFpjTxnpYA A_1)
		{
			return A_1.QmLQxhSHLmEactTRgnlMEtjysmjB > 0 || A_1.FJVMklBkUZBomFjyHAylwgeUUMNN > 0;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000037AD File Offset: 0x000019AD
		private void nfWSDUVSUoJvekyJRjAUeGrGJKEY(ref GPikqRHurNFSpmbObcSFpjTxnpYA A_1)
		{
			A_1.QmLQxhSHLmEactTRgnlMEtjysmjB = 0;
			A_1.FJVMklBkUZBomFjyHAylwgeUUMNN = 0;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000037BD File Offset: 0x000019BD
		private void rXbRmHvcMWykzQpEdjdgONGuCcCJA(ref GPikqRHurNFSpmbObcSFpjTxnpYA A_1, ref GPikqRHurNFSpmbObcSFpjTxnpYA A_2)
		{
			A_2.QmLQxhSHLmEactTRgnlMEtjysmjB = A_1.QmLQxhSHLmEactTRgnlMEtjysmjB;
			A_2.FJVMklBkUZBomFjyHAylwgeUUMNN = A_1.FJVMklBkUZBomFjyHAylwgeUUMNN;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00018808 File Offset: 0x00016A08
		private string QXWIMydqfPoPYXywmoCBCoWEMtWP()
		{
			return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}", new object[]
			{
				ReInput.currentPlatform.ToString(),
				InputSource.XInput.ToString(),
				this.HOIhUzTSAxzHWIqZfuPFGGKVJvWj.ToString(),
				this.bbNUgWVWABvuGZEmYnScDskFlkOf.ToString()
			}));
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0001887C File Offset: 0x00016A7C
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedControllerHWInfo A_1)
		{
			A_1.inputManagerSource = InputSource.XInput;
			A_1.inputSource = A_1.inputManagerSource;
			A_1.deviceType = ControlDeviceType.Unknown;
			A_1.hardwareIdentifier = this.QXWIMydqfPoPYXywmoCBCoWEMtWP();
			A_1.hardwareAxisCount = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			A_1.hardwareButtonCount = this.vLaaBgaKFLQczokgcihjAkbcGHeaA;
			A_1.hardwareHatCount = 0;
			A_1.hw_productName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.hw_supportsVoice = this.wbqioQcdquuiSoNhvNRSWzZSClCx;
			A_1.hw_supportsVibration = this.bniZbaELVQduPyLUUMiwkSPtGTcc;
			A_1.hw_localVibrationMotorCount = (this.bniZbaELVQduPyLUUMiwkSPtGTcc ? 2 : 0);
			A_1.hw_xInputSubType = this.bbNUgWVWABvuGZEmYnScDskFlkOf;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00018914 File Offset: 0x00016B14
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedController A_1)
		{
			this.vIewZzrcPREcvengqHwdEUJoPygr(A_1);
			A_1.sourceJoystick = this;
			A_1.gameHardwareMap = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.ToGameHardwareControllerMap();
			A_1.instanceName = "XInput " + this.lencmqNyuCJYFrMuzyaZnULlFWvf;
			A_1.productName = "XInput " + this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.isXInputDevice = true;
			A_1.axisCount = this.SDjJdagqrhCgNtNyFiiKkVyHggeY;
			A_1.buttonCount = this.HMCjECmJwUrZfpiLrAJUoBZdEGkIA;
			A_1.controllerTypeGuid = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB;
			A_1.controllerExtension = this.extension;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000037D7 File Offset: 0x000019D7
		public void Dispose()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000189A4 File Offset: 0x00016BA4
		protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
		{
			try
			{
				this.GrwGosUQDXkAAFogxIRNahwqTVnCA(false);
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000037E6 File Offset: 0x000019E6
		protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			if (A_1)
			{
				if (this.koSWpYKtPEUQiynterRcPOcbAUJFA)
				{
					this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BuLZJPfOiLuGPUTKFnMmFQEIdNdBA();
				}
				if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA != null)
				{
					this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.Dispose();
				}
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x04000176 RID: 374
		private bool zUkJaCIFgjbjEfdUdqirlWtJCabe;

		// Token: 0x04000177 RID: 375
		private int WMKCnXERvzDnEvOcgjagIFpCogBW;

		// Token: 0x04000178 RID: 376
		private readonly int AbmQogCkCsfxtaUFfPUeXAsKhWSCb;

		// Token: 0x04000179 RID: 377
		public Guid YMNDyCEsDGiNVaBSKkbCILSlwmRiB;

		// Token: 0x0400017A RID: 378
		public string AkLADYodXJnJGGPNhOSasrseqMjB;

		// Token: 0x0400017B RID: 379
		public Guid dHeWNIXRKSucVWHohbWBFhiWPCuWA;

		// Token: 0x0400017C RID: 380
		public DeviceType HOIhUzTSAxzHWIqZfuPFGGKVJvWj;

		// Token: 0x0400017D RID: 381
		public XInputDeviceSubType bbNUgWVWABvuGZEmYnScDskFlkOf;

		// Token: 0x0400017E RID: 382
		public bool bniZbaELVQduPyLUUMiwkSPtGTcc;

		// Token: 0x0400017F RID: 383
		public bool wbqioQcdquuiSoNhvNRSWzZSClCx;

		// Token: 0x04000180 RID: 384
		public bool rEJFfsBpVdSJATxCvAKedUxbuRQp;

		// Token: 0x04000181 RID: 385
		public bool XPreFomKiedepJAGQSrYDnErVKwaA;

		// Token: 0x04000182 RID: 386
		private int SDjJdagqrhCgNtNyFiiKkVyHggeY;

		// Token: 0x04000183 RID: 387
		private int HMCjECmJwUrZfpiLrAJUoBZdEGkIA;

		// Token: 0x04000184 RID: 388
		private int eKPGFOcFPlOtHErqouZhkojiFTgT;

		// Token: 0x04000185 RID: 389
		private int vLaaBgaKFLQczokgcihjAkbcGHeaA;

		// Token: 0x04000186 RID: 390
		private readonly float[] AVYDYKpOclvlYpRHMUhMqUPLvHBv;

		// Token: 0x04000187 RID: 391
		private readonly bool[] oJiNpnWIKkgvVZbYcgkQpfhdCdVL;

		// Token: 0x04000188 RID: 392
		private HardwareJoystickMap_InputManager QiNygOJBEjbBXxznTpjUYtxFsOQg;

		// Token: 0x04000189 RID: 393
		public readonly rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp jzOOmXPtIeNEQBbpIhhgBcAdWihCA;

		// Token: 0x0400018A RID: 394
		private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

		// Token: 0x0400018B RID: 395
		private Action wCvisaAYQKqJTKupEqoJffMLGWUEb;

		// Token: 0x0400018C RID: 396
		private bool gGCyjJlgIsFFjHZVdpqOSAOSSUNZ;

		// Token: 0x0400018D RID: 397
		private bool ILBfBmhpjbWbHVkbDhreDSFmGHJd;

		// Token: 0x0400018E RID: 398
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
	}

	// Token: 0x0200002C RID: 44
	private class xpvlQJTdZwMJtUiTIQBexAWhdkCK
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x00003821 File Offset: 0x00001A21
		public xpvlQJTdZwMJtUiTIQBexAWhdkCK()
		{
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv = new List<rStRdHptVddpnzaWcosOFINXXsfo.xpvlQJTdZwMJtUiTIQBexAWhdkCK.EhwuMXeWYFNhTAEvmEPbEHJDThBsA>();
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000189D4 File Offset: 0x00016BD4
		public void cTQbVYvFauMYGPqSflkMcOJryQV(rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz A_1, bool A_2)
		{
			if (this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1.rewiredId, A_1.bbNUgWVWABvuGZEmYnScDskFlkOf, true) >= 0)
			{
				return;
			}
			rStRdHptVddpnzaWcosOFINXXsfo.xpvlQJTdZwMJtUiTIQBexAWhdkCK.EhwuMXeWYFNhTAEvmEPbEHJDThBsA ehwuMXeWYFNhTAEvmEPbEHJDThBsA = new rStRdHptVddpnzaWcosOFINXXsfo.xpvlQJTdZwMJtUiTIQBexAWhdkCK.EhwuMXeWYFNhTAEvmEPbEHJDThBsA(A_1.rewiredId, A_1.bbNUgWVWABvuGZEmYnScDskFlkOf);
			ehwuMXeWYFNhTAEvmEPbEHJDThBsA.mxNvEriZlDMbbjjAUCHTDqQNBWUCb = A_2;
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Add(ehwuMXeWYFNhTAEvmEPbEHJDThBsA);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00003834 File Offset: 0x00001A34
		public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(int A_1, rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz A_2, bool A_3)
		{
			if (A_1 < 0 || A_1 >= this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count)
			{
				return;
			}
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[A_1].LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_2, A_3);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00018A20 File Offset: 0x00016C20
		public int gZZDzaWmcMwoOdkZfVKBOSThGJwq(XInputDeviceSubType A_1, bool A_2)
		{
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			for (int i = 0; i < count; i++)
			{
				if ((A_2 || !this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].mxNvEriZlDMbbjjAUCHTDqQNBWUCb) && this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].bbNUgWVWABvuGZEmYnScDskFlkOf == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00018A74 File Offset: 0x00016C74
		public int JjiPoMMoHdJlaTXIWDNnGddsKSiT(int A_1, XInputDeviceSubType A_2, bool A_3)
		{
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			for (int i = 0; i < count; i++)
			{
				if ((A_3 || !this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].mxNvEriZlDMbbjjAUCHTDqQNBWUCb) && this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].JtAZiexNuNvGtSRbRsrHsBDmWBhy == A_1 && this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].bbNUgWVWABvuGZEmYnScDskFlkOf == A_2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000385C File Offset: 0x00001A5C
		public int JwYCBMeJjWpezHyIEgtMnfgdxMdiD(int A_1)
		{
			if (A_1 < 0 || A_1 >= this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[A_1].JtAZiexNuNvGtSRbRsrHsBDmWBhy;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00003887 File Offset: 0x00001A87
		public void mPYmNChMsUlGnUYlVGjLORzfDcOk(int A_1, bool A_2)
		{
			if (A_1 < 0 || A_1 >= this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count)
			{
				return;
			}
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[A_1].mxNvEriZlDMbbjjAUCHTDqQNBWUCb = A_2;
		}

		// Token: 0x0400018F RID: 399
		private List<rStRdHptVddpnzaWcosOFINXXsfo.xpvlQJTdZwMJtUiTIQBexAWhdkCK.EhwuMXeWYFNhTAEvmEPbEHJDThBsA> iUogYRKpfbnGgyfEvrbFxOXCXmrv;

		// Token: 0x0200002D RID: 45
		private class EhwuMXeWYFNhTAEvmEPbEHJDThBsA
		{
			// Token: 0x060001FE RID: 510 RVA: 0x000038AE File Offset: 0x00001AAE
			public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(rStRdHptVddpnzaWcosOFINXXsfo.qnLvwzHsmuBiRdyzXRPjYLAWGmAz A_1, bool A_2)
			{
				this.mxNvEriZlDMbbjjAUCHTDqQNBWUCb = A_2;
				this.JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId;
				this.bbNUgWVWABvuGZEmYnScDskFlkOf = A_1.bbNUgWVWABvuGZEmYnScDskFlkOf;
			}

			// Token: 0x060001FF RID: 511 RVA: 0x000038CF File Offset: 0x00001ACF
			public EhwuMXeWYFNhTAEvmEPbEHJDThBsA(int A_1, XInputDeviceSubType A_2)
			{
				this.JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1;
				this.bbNUgWVWABvuGZEmYnScDskFlkOf = A_2;
			}

			// Token: 0x04000190 RID: 400
			public bool mxNvEriZlDMbbjjAUCHTDqQNBWUCb;

			// Token: 0x04000191 RID: 401
			public int JtAZiexNuNvGtSRbRsrHsBDmWBhy;

			// Token: 0x04000192 RID: 402
			public XInputDeviceSubType bbNUgWVWABvuGZEmYnScDskFlkOf;
		}
	}

	// Token: 0x0200002E RID: 46
	private class AkhlRjGOzcFDNJukcgdEMRWmTmkl
	{
		// Token: 0x06000200 RID: 512 RVA: 0x00002746 File Offset: 0x00000946
		public AkhlRjGOzcFDNJukcgdEMRWmTmkl()
		{
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000038E5 File Offset: 0x00001AE5
		public AkhlRjGOzcFDNJukcgdEMRWmTmkl(float A_1)
		{
			this.rAmAelRdcLYqicdyAGSjJRaEtevJ = A_1;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000038F4 File Offset: 0x00001AF4
		public void OkaeftqtroQqeGfdpLGwAvXCdUiy()
		{
			this.JdzffagcpmQqytJPKGRyuGDMaURj = true;
			this.NigfNMHXjmaZmBHmFQwYBJcHMHKIB = (double)this.rAmAelRdcLYqicdyAGSjJRaEtevJ + ReInput.unscaledTime;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00003910 File Offset: 0x00001B10
		public void OkaeftqtroQqeGfdpLGwAvXCdUiy(float A_1)
		{
			this.JdzffagcpmQqytJPKGRyuGDMaURj = true;
			this.rAmAelRdcLYqicdyAGSjJRaEtevJ = A_1;
			this.NigfNMHXjmaZmBHmFQwYBJcHMHKIB = (double)this.rAmAelRdcLYqicdyAGSjJRaEtevJ + ReInput.unscaledTime;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00003933 File Offset: 0x00001B33
		public bool LJSeGEHKcCCCHrhWyKeIaqGIuFSmA()
		{
			if (!this.JdzffagcpmQqytJPKGRyuGDMaURj)
			{
				return false;
			}
			if (ReInput.unscaledTime >= this.NigfNMHXjmaZmBHmFQwYBJcHMHKIB)
			{
				this.JdzffagcpmQqytJPKGRyuGDMaURj = false;
				return true;
			}
			return false;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00003956 File Offset: 0x00001B56
		public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
		{
			this.JdzffagcpmQqytJPKGRyuGDMaURj = false;
			this.NigfNMHXjmaZmBHmFQwYBJcHMHKIB = 0.0;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000396E File Offset: 0x00001B6E
		public void BmCwnszANYgGKYPTChRlcbFOpAnsA(float A_1)
		{
			this.rAmAelRdcLYqicdyAGSjJRaEtevJ = A_1;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00003977 File Offset: 0x00001B77
		public rStRdHptVddpnzaWcosOFINXXsfo.AkhlRjGOzcFDNJukcgdEMRWmTmkl JPzwQMKjjZUEywqrqcrSBzcCsCjhA()
		{
			return (rStRdHptVddpnzaWcosOFINXXsfo.AkhlRjGOzcFDNJukcgdEMRWmTmkl)base.MemberwiseClone();
		}

		// Token: 0x04000193 RID: 403
		public bool JdzffagcpmQqytJPKGRyuGDMaURj;

		// Token: 0x04000194 RID: 404
		private double NigfNMHXjmaZmBHmFQwYBJcHMHKIB;

		// Token: 0x04000195 RID: 405
		public float rAmAelRdcLYqicdyAGSjJRaEtevJ;
	}

	// Token: 0x0200002F RID: 47
	public class OtEmiDWKGCUVyQNninyRJjSaflzp : IDisposable
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00003984 File Offset: 0x00001B84
		public bool[] MpzEAQZZCWSpuxlHyZGXVeatChUh
		{
			get
			{
				return this.wFpiqDFGscollAItHNVQnpVhrAiYD.Current.effectiveValue;
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00018ADC File Offset: 0x00016CDC
		public OtEmiDWKGCUVyQNninyRJjSaflzp(int A_1, UpdateLoopSetting A_2)
		{
			this.viNgfDsAcUptYiEmprOGGjYDOxgK = new hbQlAcQyzQdCJuPDVAxcQioEgZBp((ToGhwifxIypHxojyehycJtXIPvBJ)A_1);
			this.wFpiqDFGscollAItHNVQnpVhrAiYD = new ButtonLoopSet(A_2, 15);
			this.XyszFQmrKbCisSnvXBWvqTBDYvbQ = new object();
			this.kQwSDFscxiMrrgEuTdQsSSxWzKio = new DualThreadLowLevelInputEventQueue((int)((float)GrmYzpkdXgSvvtqhhHohmwkdjyLG.spnXcmuQnvBgDHQwWdBOXZaiGATs * 0.25f), 15, 6, 0);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00003996 File Offset: 0x00001B96
		public void HOCTOnJCEBwbAFHAZCrpWwdoPHpT()
		{
			this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetUpdateLoop(ReInput.currentUpdateLoop);
			this.TPMGxqQldlrYiprhiltUEkZBpjVB(ref this.qtpOEjByiGkRDQJzlCFIiQzFjRIm);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000039B4 File Offset: 0x00001BB4
		public void hEryEwIVTamTfyRLtNPHKsRXUgIH()
		{
			this.mJxzDNyOGLZcABqSTbpWBfcVFQse();
			this.wFpiqDFGscollAItHNVQnpVhrAiYD.Current.ClearWasTrueThisFrame();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000039CC File Offset: 0x00001BCC
		public void TEwYjEDbzZjYZDEuYEctwKefaomS()
		{
			this.ZtLTlZNAYObJlCwmqjskduFGqOadb();
			this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = true;
			this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU = this.viNgfDsAcUptYiEmprOGGjYDOxgK.kUbbKDBZgGGeBbqdLoARkBvNrJDi;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000039EC File Offset: 0x00001BEC
		public void wejweBCEoVkOgYVBTTdMeFDvITGZ()
		{
			this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = false;
			this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU = false;
			this.ZtLTlZNAYObJlCwmqjskduFGqOadb();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00018B60 File Offset: 0x00016D60
		public bool KaXmNweRydvesMbVXBIYrKvqHRcB(rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG A_1)
		{
			if (A_1 == rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG.Synchronous)
			{
				return this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU = this.viNgfDsAcUptYiEmprOGGjYDOxgK.kUbbKDBZgGGeBbqdLoARkBvNrJDi;
			}
			if (A_1 == rStRdHptVddpnzaWcosOFINXXsfo.fRYGNaJIbCHIWgypASyZsEiFrtxG.Asynchronous)
			{
				return this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU;
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00018B98 File Offset: 0x00016D98
		public void vvdcSqUTHAhXvlKWfHpvBINTDtQIA(float A_1, int A_2)
		{
			if (A_2 == 0)
			{
				this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.QmLQxhSHLmEactTRgnlMEtjysmjB = (ushort)(MathTools.Clamp01(A_1) * 65535f);
			}
			else if (A_2 == 1)
			{
				this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.FJVMklBkUZBomFjyHAylwgeUUMNN = (ushort)(MathTools.Clamp01(A_1) * 65535f);
			}
			this.xQGuGhxKAqoxUOSumSMoPxHizAHg();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00003A02 File Offset: 0x00001C02
		public void yUJKoebjlETuxAzdtHdKeIGHUnQo()
		{
			this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.QmLQxhSHLmEactTRgnlMEtjysmjB = 0;
			this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.FJVMklBkUZBomFjyHAylwgeUUMNN = 0;
			this.xQGuGhxKAqoxUOSumSMoPxHizAHg();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00018BE4 File Offset: 0x00016DE4
		public void BuLZJPfOiLuGPUTKFnMmFQEIdNdBA()
		{
			this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.QmLQxhSHLmEactTRgnlMEtjysmjB = 0;
			this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.FJVMklBkUZBomFjyHAylwgeUUMNN = 0;
			object obj = this.uBiSweumKXrbbPblrLNiUiSQbGNT;
			lock (obj)
			{
				object obj2 = this.tOXNZJduFGcqkCIjilqGMteJAOcP;
				lock (obj2)
				{
					this.JAIcXBDQZLltqgilEyxGBwWRIZPh.Clear();
					this.BlPFrVqreHbVjeUqvkNMXikYwPbo.Clear();
					rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.OWehJjIJxqPzPVnuSbQWNVWETHAs(this.viNgfDsAcUptYiEmprOGGjYDOxgK, this.ADjoEOKMKJfihiGYgHnRuayMhwEcA, ref this.wXDKHpomGbLuGLCvJpXkvhLHnPFG);
				}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00018C7C File Offset: 0x00016E7C
		public void EwmlTaqWoGVfqTakyNVBvShRhRvJ()
		{
			if (!this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ)
			{
				return;
			}
			if (!this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU)
			{
				return;
			}
			PvzUAgACjYpIVgZJWTHwKfoJeuxq pvzUAgACjYpIVgZJWTHwKfoJeuxq;
			double realTime;
			try
			{
				if (!this.viNgfDsAcUptYiEmprOGGjYDOxgK.pdvIzCHHNLaPqdRdTIcDHIfuXARA(out pvzUAgACjYpIVgZJWTHwKfoJeuxq))
				{
					this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU = false;
					return;
				}
				realTime = ReInput.realTime;
			}
			catch
			{
				this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU = false;
				return;
			}
			object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
			lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
			{
				if (!rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.WktpBGavqlAQaSAGfPCteOmQVGsM(pvzUAgACjYpIVgZJWTHwKfoJeuxq.qNNzToNUiMizWxoaFVopqUXUFMDg, this.YbnJsqwqOOzBtAfpTYFAwKUvFqMJ))
				{
					using (DualThreadLowLevelInputEventQueue.INewEventWrapper newEventWrapper = this.kQwSDFscxiMrrgEuTdQsSSxWzKio.T_CreateEvent())
					{
						this.CQZDSZDVIznmssqhXAqywuTsVzSHA(ref pvzUAgACjYpIVgZJWTHwKfoJeuxq.qNNzToNUiMizWxoaFVopqUXUFMDg, realTime, newEventWrapper.Event);
					}
					this.YbnJsqwqOOzBtAfpTYFAwKUvFqMJ = pvzUAgACjYpIVgZJWTHwKfoJeuxq.qNNzToNUiMizWxoaFVopqUXUFMDg;
				}
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00018D50 File Offset: 0x00016F50
		public void bFxjTzKropwkiAzoKCoTFdMuvMRN()
		{
			if (!this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ)
			{
				return;
			}
			if (!this.YOwUkPeSVvsRBOAvYEvfGXbpLRtU)
			{
				return;
			}
			if (ReInput.realTime < this.wXDKHpomGbLuGLCvJpXkvhLHnPFG + 0.009999999776482582)
			{
				return;
			}
			object obj = this.uBiSweumKXrbbPblrLNiUiSQbGNT;
			lock (obj)
			{
				object obj2 = this.tOXNZJduFGcqkCIjilqGMteJAOcP;
				lock (obj2)
				{
					MiscTools.Swap<RingBuffer<GPikqRHurNFSpmbObcSFpjTxnpYA>>(ref this.JAIcXBDQZLltqgilEyxGBwWRIZPh, ref this.BlPFrVqreHbVjeUqvkNMXikYwPbo);
				}
				rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.eTZFxDOBdvFBrdLcCCFDgAQXGJlJ(this.BlPFrVqreHbVjeUqvkNMXikYwPbo, this.viNgfDsAcUptYiEmprOGGjYDOxgK, ref this.wXDKHpomGbLuGLCvJpXkvhLHnPFG);
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00003A22 File Offset: 0x00001C22
		private void mJxzDNyOGLZcABqSTbpWBfcVFQse()
		{
			this.NRFruPbvhmgWwVJNiJLzZBiGsjfF();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00018DF8 File Offset: 0x00016FF8
		private void NRFruPbvhmgWwVJNiJLzZBiGsjfF()
		{
			if (ReInput.realTime < this.wXDKHpomGbLuGLCvJpXkvhLHnPFG + 1.5)
			{
				return;
			}
			if (Mathf.Approximately((float)this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.QmLQxhSHLmEactTRgnlMEtjysmjB, 0f) && Mathf.Approximately((float)this.ADjoEOKMKJfihiGYgHnRuayMhwEcA.FJVMklBkUZBomFjyHAylwgeUUMNN, 0f))
			{
				return;
			}
			this.xQGuGhxKAqoxUOSumSMoPxHizAHg();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00018E54 File Offset: 0x00017054
		private void xQGuGhxKAqoxUOSumSMoPxHizAHg()
		{
			object obj = this.tOXNZJduFGcqkCIjilqGMteJAOcP;
			lock (obj)
			{
				this.JAIcXBDQZLltqgilEyxGBwWRIZPh.Enqueue(this.ADjoEOKMKJfihiGYgHnRuayMhwEcA);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00003A2A File Offset: 0x00001C2A
		private static void eTZFxDOBdvFBrdLcCCFDgAQXGJlJ(RingBuffer<GPikqRHurNFSpmbObcSFpjTxnpYA> A_0, hbQlAcQyzQdCJuPDVAxcQioEgZBp A_1, ref double A_2)
		{
			if (A_0.Count > 0)
			{
				rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.OWehJjIJxqPzPVnuSbQWNVWETHAs(A_1, A_0[A_0.Count - 1], ref A_2);
				A_0.Clear();
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00018E98 File Offset: 0x00017098
		private static void OWehJjIJxqPzPVnuSbQWNVWETHAs(hbQlAcQyzQdCJuPDVAxcQioEgZBp A_0, GPikqRHurNFSpmbObcSFpjTxnpYA A_1, ref double A_2)
		{
			try
			{
				A_0.vvdcSqUTHAhXvlKWfHpvBINTDtQIA(A_1);
			}
			catch
			{
			}
			A_2 = ReInput.realTime;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00018ECC File Offset: 0x000170CC
		private void TPMGxqQldlrYiprhiltUEkZBpjVB(ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_1)
		{
			while (this.kQwSDFscxiMrrgEuTdQsSSxWzKio.ProcessNewEvents())
			{
				this.zfhrKlTYfbnnxblPPWzyECMPNJoi(ref A_1, ref this.kQwSDFscxiMrrgEuTdQsSSxWzKio.currentEvent);
				for (int i = 0; i < 15; i++)
				{
					this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(i, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.lgCFpiFitAfPcatEBYUAIngRrzckA((int)A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM, i), this.kQwSDFscxiMrrgEuTdQsSSxWzKio.currentEvent.GetTimestamp());
				}
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00018F30 File Offset: 0x00017130
		private void CQZDSZDVIznmssqhXAqywuTsVzSHA(ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_1, double A_2, LowLevelInputEvent A_3)
		{
			A_3.SetTimestamp(A_2);
			int lvUKwXgAzNmdSRejgNvhWgcAhxQM = (int)A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM;
			A_3.SetButtonsBitMask((lvUKwXgAzNmdSRejgNvhWgcAhxQM & 2047) | ((lvUKwXgAzNmdSRejgNvhWgcAhxQM & (lvUKwXgAzNmdSRejgNvhWgcAhxQM & -4096)) >> 1), 0);
			A_3.SetAxisValue(0, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_1.rjjaCAhECBSMOiQEtNDAkXvdyrAaA));
			A_3.SetAxisValue(1, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_1.VcXbUTHATqifnKmrMsCtiVFFnVSfb));
			A_3.SetAxisValue(2, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_1.DYVousuYaiQfAnamMRaoBziBxPec));
			A_3.SetAxisValue(3, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.iILoKzyfhxJaZWuDKwVFNgksEBfbA((int)A_1.xLyzrYwgVDkPviPMPGTTEqdXsoXB));
			A_3.SetAxisValue(4, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.lnjiBHpYCgHMZHWZRZFHCGrAfNTk((int)A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA));
			A_3.SetAxisValue(5, rStRdHptVddpnzaWcosOFINXXsfo.OtEmiDWKGCUVyQNninyRJjSaflzp.lnjiBHpYCgHMZHWZRZFHCGrAfNTk((int)A_1.xahzUdbtPEVSKHiUylEvoDobqUon));
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00018FDC File Offset: 0x000171DC
		private void zfhrKlTYfbnnxblPPWzyECMPNJoi(ref zyYsIcZLNkVLOGzKFAMOYnScpDbl A_1, ref LowLevelInputEvent A_2)
		{
			int buttonsBitMask = A_2.GetButtonsBitMask(0);
			A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM = (mSGgZnNHieesgKixFpsHyxwpQiEA)((buttonsBitMask & 2047) | ((buttonsBitMask & (buttonsBitMask & -2048)) << 1));
			A_1.rjjaCAhECBSMOiQEtNDAkXvdyrAaA = (short)(A_2.GetAxisValue(0) * 32768f);
			A_1.VcXbUTHATqifnKmrMsCtiVFFnVSfb = (short)(A_2.GetAxisValue(1) * 32768f);
			A_1.DYVousuYaiQfAnamMRaoBziBxPec = (short)(A_2.GetAxisValue(2) * 32768f);
			A_1.xLyzrYwgVDkPviPMPGTTEqdXsoXB = (short)(A_2.GetAxisValue(3) * 32768f);
			A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA = (byte)(A_2.GetAxisValue(4) * 255f);
			A_1.xahzUdbtPEVSKHiUylEvoDobqUon = (byte)(A_2.GetAxisValue(5) * 255f);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00003A50 File Offset: 0x00001C50
		private static bool lgCFpiFitAfPcatEBYUAIngRrzckA(int A_0, int A_1)
		{
			if (A_1 > 10)
			{
				A_1++;
			}
			return (A_0 & (1 << A_1)) != 0;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00019084 File Offset: 0x00017284
		private void ZtLTlZNAYObJlCwmqjskduFGqOadb()
		{
			object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
			lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
			{
				this.qtpOEjByiGkRDQJzlCFIiQzFjRIm = default(zyYsIcZLNkVLOGzKFAMOYnScpDbl);
				this.YbnJsqwqOOzBtAfpTYFAwKUvFqMJ = default(zyYsIcZLNkVLOGzKFAMOYnScpDbl);
				this.wFpiqDFGscollAItHNVQnpVhrAiYD.Clear();
				this.kQwSDFscxiMrrgEuTdQsSSxWzKio.Clear();
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00003A67 File Offset: 0x00001C67
		public void Dispose()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000190E8 File Offset: 0x000172E8
		protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
		{
			try
			{
				this.GrwGosUQDXkAAFogxIRNahwqTVnCA(false);
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00003A76 File Offset: 0x00001C76
		protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			if (A_1)
			{
				this.kQwSDFscxiMrrgEuTdQsSSxWzKio.Dispose();
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00003A96 File Offset: 0x00001C96
		public static float iILoKzyfhxJaZWuDKwVFNgksEBfbA(int A_0)
		{
			if (A_0 == 0)
			{
				return 0f;
			}
			return MathTools.Clamp((float)MathTools.Abs(A_0) / 32768f * (float)MathTools.Sign(A_0), -1f, 1f);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00003AC5 File Offset: 0x00001CC5
		public static float lnjiBHpYCgHMZHWZRZFHCGrAfNTk(int A_0)
		{
			if (A_0 == 0)
			{
				return 0f;
			}
			return MathTools.Clamp((float)MathTools.Abs(A_0) / 255f * (float)MathTools.Sign(A_0), -1f, 1f);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00019118 File Offset: 0x00017318
		private static bool WktpBGavqlAQaSAGfPCteOmQVGsM(zyYsIcZLNkVLOGzKFAMOYnScpDbl A_0, zyYsIcZLNkVLOGzKFAMOYnScpDbl A_1)
		{
			return A_0.LvUKwXgAzNmdSRejgNvhWgcAhxQM == A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM && A_0.NjfbxqmQAVTWiGxRLAPZGrswtZFA == A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA && A_0.xahzUdbtPEVSKHiUylEvoDobqUon == A_1.xahzUdbtPEVSKHiUylEvoDobqUon && A_0.rjjaCAhECBSMOiQEtNDAkXvdyrAaA == A_1.rjjaCAhECBSMOiQEtNDAkXvdyrAaA && A_0.VcXbUTHATqifnKmrMsCtiVFFnVSfb == A_1.VcXbUTHATqifnKmrMsCtiVFFnVSfb && A_0.DYVousuYaiQfAnamMRaoBziBxPec == A_1.DYVousuYaiQfAnamMRaoBziBxPec && A_0.xLyzrYwgVDkPviPMPGTTEqdXsoXB == A_1.xLyzrYwgVDkPviPMPGTTEqdXsoXB;
		}

		// Token: 0x04000196 RID: 406
		public readonly hbQlAcQyzQdCJuPDVAxcQioEgZBp viNgfDsAcUptYiEmprOGGjYDOxgK;

		// Token: 0x04000197 RID: 407
		public zyYsIcZLNkVLOGzKFAMOYnScpDbl qtpOEjByiGkRDQJzlCFIiQzFjRIm;

		// Token: 0x04000198 RID: 408
		private bool gGCyjJlgIsFFjHZVdpqOSAOSSUNZ;

		// Token: 0x04000199 RID: 409
		private readonly ButtonLoopSet wFpiqDFGscollAItHNVQnpVhrAiYD;

		// Token: 0x0400019A RID: 410
		private zyYsIcZLNkVLOGzKFAMOYnScpDbl YbnJsqwqOOzBtAfpTYFAwKUvFqMJ;

		// Token: 0x0400019B RID: 411
		private bool YOwUkPeSVvsRBOAvYEvfGXbpLRtU;

		// Token: 0x0400019C RID: 412
		private DualThreadLowLevelInputEventQueue kQwSDFscxiMrrgEuTdQsSSxWzKio;

		// Token: 0x0400019D RID: 413
		private readonly object XyszFQmrKbCisSnvXBWvqTBDYvbQ;

		// Token: 0x0400019E RID: 414
		private RingBuffer<GPikqRHurNFSpmbObcSFpjTxnpYA> JAIcXBDQZLltqgilEyxGBwWRIZPh = new RingBuffer<GPikqRHurNFSpmbObcSFpjTxnpYA>(5);

		// Token: 0x0400019F RID: 415
		private RingBuffer<GPikqRHurNFSpmbObcSFpjTxnpYA> BlPFrVqreHbVjeUqvkNMXikYwPbo = new RingBuffer<GPikqRHurNFSpmbObcSFpjTxnpYA>(5);

		// Token: 0x040001A0 RID: 416
		private readonly object tOXNZJduFGcqkCIjilqGMteJAOcP = new object();

		// Token: 0x040001A1 RID: 417
		private readonly object uBiSweumKXrbbPblrLNiUiSQbGNT = new object();

		// Token: 0x040001A2 RID: 418
		private GPikqRHurNFSpmbObcSFpjTxnpYA ADjoEOKMKJfihiGYgHnRuayMhwEcA;

		// Token: 0x040001A3 RID: 419
		private double wXDKHpomGbLuGLCvJpXkvhLHnPFG;

		// Token: 0x040001A4 RID: 420
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
	}

	// Token: 0x02000030 RID: 48
	public enum fRYGNaJIbCHIWgypASyZsEiFrtxG
	{
		// Token: 0x040001A6 RID: 422
		Synchronous,
		// Token: 0x040001A7 RID: 423
		Asynchronous
	}
}
