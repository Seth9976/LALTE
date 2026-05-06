using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Rewired;
using Rewired.Config;
using Rewired.Data;
using Rewired.HID.Drivers;
using Rewired.Interfaces;
using Rewired.Internal;
using Rewired.Libraries.SharpDX.RawInput;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

// Token: 0x020000B4 RID: 180
internal class eJLbozSUjecfeEeeEwSjQuOTaORT : IInputSource, IDisposable
{
	// Token: 0x1700011D RID: 285
	// (get) Token: 0x060005DF RID: 1503 RVA: 0x0002144C File Offset: 0x0001F64C
	public static GUIText dDVeqpLTjZhItbGCGYPzJtolLUNZA
	{
		get
		{
			if (eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM != null)
			{
				return eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM;
			}
			GameObject gameObject = GameObject.Find("DebugScreenLog");
			if (gameObject != null)
			{
				eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM = gameObject.GetComponent<GUIText>();
			}
			else
			{
				eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM = new GameObject("DebugScreenLog")
				{
					transform = 
					{
						position = Vector3.zero
					}
				}.AddComponent<GUIText>();
				eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM.anchor = TextAnchor.LowerLeft;
				eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM.alignment = TextAlignment.Left;
				eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM.pixelOffset = new Vector2(1200f, 0f);
			}
			return eJLbozSUjecfeEeeEwSjQuOTaORT.KNDGNGuJXqfHnFtqImgOSTRdhraM;
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00005704 File Offset: 0x00003904
	// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0000570C File Offset: 0x0000390C
	public pdZbsYKWMsxxUIWtRSmSPbWHFntHA HPEOeMbeoGjcISJugXDLrfCQIpfAA
	{
		get
		{
			return this.aRiTpHxBTgqXBIXpCOVsrKllNmhW;
		}
		set
		{
			this.HPEOeMbeoGjcISJugXDLrfCQIpfAA = value;
		}
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x000214E8 File Offset: 0x0001F6E8
	public eJLbozSUjecfeEeeEwSjQuOTaORT(ConfigVars A_1, pdZbsYKWMsxxUIWtRSmSPbWHFntHA A_2, bool A_3, bool A_4, XlDbIWgUXgqDRSuHQDpnIuRGdOpqA A_5, VQvGcBjDSdVWoktUIprMVbQYkYRI A_6)
	{
		try
		{
			this.XoKiUyOJrYMrSRlwqdtsqzfETmmv = A_1;
			this.aRiTpHxBTgqXBIXpCOVsrKllNmhW = A_2;
			this.RDDGsKhPGRxSGrzskkdSrcDyivNJA = A_1.updateLoop;
			this.NlOOStJrexRJoibBKNHhwhVXRZMP = new ValueWatcher<IntPtr>(aPTFhcKXsMugbpYfeQRRuaRnxIuN.CVRRqZjKLPohIzNJwImCGKQvUmKOA(), new Func<IntPtr>(aPTFhcKXsMugbpYfeQRRuaRnxIuN.CVRRqZjKLPohIzNJwImCGKQvUmKOA), true);
			this.NlOOStJrexRJoibBKNHhwhVXRZMP.ChangedEvent += new Action<IntPtr>(this.ZYrxfEUZwVnTviToFAMFFMksaRyV);
			this.heEFtkbQoiWSXDCvGQUzoGvaNklX = new ValueWatcher[] { this.NlOOStJrexRJoibBKNHhwhVXRZMP };
			this.kNIjfmGvmswfkWdEdwQlmPdmouSQ = A_3;
			this.sDAKJEhaaNTRejznDHadanHJFIti = A_4;
			this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ = A_5;
			this.UUwyasApnacbPSWfrWNWgkgezDMF = A_6;
			this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo = A_5 != null;
			this.ndhSIGtTLIdXWuiCguWboAnYdioGA = A_6 != null;
			this.tcEizyfTCmLkbasnSIhhoUspgEaU = ReInput.applicationIsPaused;
			this.sOFHnLiympOLENMuHmzeTfNfePoS = ReInput.applicationIsFocused;
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.qePFUcyJKoPiCZeCCbetoeohVQJg = new zFDfCEEkrjMfUqWblOVSMQzrEeGd<bool>(this.ccHTYOzgJOWnMSCACctfeeoOoWLP);
			this.YzkvHLofUTApvbOXOOCYXkExcyvH = ReInput.isEditor;
			this.TMPacopRPvzTkyQfhbffOcmnHToI = new List<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
			this.oBqoTyVaflLVfWQOKHnvKAAfBnzbA = new ReadOnlyCollection<tVSaMDynmJvIIodDFfUwdLkXbzqo>(this.TMPacopRPvzTkyQfhbffOcmnHToI);
			this.mPyVZvHymTopHyyjQTmiYbDlxlBu = new List<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
			eJLbozSUjecfeEeeEwSjQuOTaORT.ryzzCeKPmxZkyhqerjjBsIXrgtHG = new ueweWnhGxOpDrBjDzjIpdDZUlbDn.WRMnQVLrSjmBgrvrgguNHiXwOGqA
			{
				PqeOMoJlLIZcAsJfGaQFEAdFRxVX = (uint)Marshal.SizeOf(typeof(ueweWnhGxOpDrBjDzjIpdDZUlbDn.WRMnQVLrSjmBgrvrgguNHiXwOGqA)),
				JSsUzgpfqxCrDfMwbbLUvcMSGSyf = true,
				MjrmYAfQQDJdQTpLnvRzeuDfDPjq = true,
				yfLOdvdYGjXPyfGmkjDsryunFqJA = false,
				PevnYozykdTYvhsNMaNKfrqNGJgl = true,
				xLTqcgesPJNggIyNgQYuOdBokBNG = IntPtr.Zero
			};
			this.DTapRWBJBlInbXUXkNFslVSILiFJ = ueweWnhGxOpDrBjDzjIpdDZUlbDn.anLgYFBxrjUOqfENEnBGiQEpfYcbA.VNNcBoKZvmKbehrGpHtUFbetnrNnA();
			this.qhgIZLKOwXuADZffnBsTIpDYrfZD = new NativeBuffer((int)this.DTapRWBJBlInbXUXkNFslVSILiFJ.PqeOMoJlLIZcAsJfGaQFEAdFRxVX);
			this.qhgIZLKOwXuADZffnBsTIpDYrfZD.Write(this.DTapRWBJBlInbXUXkNFslVSILiFJ.PqeOMoJlLIZcAsJfGaQFEAdFRxVX, 0);
			if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
			{
				this.iGDPIUDZtfpHnEBCDZIEtdtViHlR(new ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA(this.ESFcxnwoyMmMvvBvqJTFZUhMoaxu));
				this.AyIHoXJznFThKvlbIcSWRFwmCMLdA();
			}
			if (A_3)
			{
				try
				{
					this.AfuQvzouuMRDFiSKQhavkiZuIyqEb();
					eJLbozSUjecfeEeeEwSjQuOTaORT.GEUePClBtdwRmORhOTGlxhlKnLqi(ref this.TMPacopRPvzTkyQfhbffOcmnHToI, this.rvhQQALoDOccFoFeVfzzKMSPwoDP(true));
				}
				catch (Exception ex)
				{
					if (ex.Data != null && ex.Data.Contains(1) && ex.Data[1] as string == "sandbox")
					{
						Logger.LogWarning("Detected possible sandbox. Raw Input does not work correctly in a sandbox with default security settings.");
					}
					throw;
				}
			}
			this.ltPQxObqzerNFYgDCXTFJjCXHUgHA();
			ReInput.ApplicationIsFullScreenChangedEvent += new Action<bool>(this.AievsWkdryIwEcZZAaAiWyoBFUKs);
			ReInput.ApplicationFullScreenModeChangedEvent += new Action<FullScreenMode>(this.OZdUlbIOIRLJfUBCsOBdcIySjhlp);
			ReInput.ApplicationFocusChangedEvent += new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
			ReInput.ApplicationPauseChangedEvent += new Action<bool>(this.eaHyULMeaffDXOTVqnhqnuxrTGrG);
		}
		catch (Exception)
		{
			this.Dispose();
			throw;
		}
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x00002987 File Offset: 0x00000B87
	public void AfuQvzouuMRDFiSKQhavkiZuIyqEb()
	{
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x000217AC File Offset: 0x0001F9AC
	public void hBckdbOauxfIqKzVEyrCQIcfianw()
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			object obj = this.zTHJHucLGfkXNvJbWrpECOwgaIFCA;
			lock (obj)
			{
				eJLbozSUjecfeEeeEwSjQuOTaORT.GEUePClBtdwRmORhOTGlxhlKnLqi(ref this.TMPacopRPvzTkyQfhbffOcmnHToI, this.mPyVZvHymTopHyyjQTmiYbDlxlBu);
				this.mPyVZvHymTopHyyjQTmiYbDlxlBu.Clear();
			}
		}
		if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			this.bHhQGaPKYRxaiMBOXitCbzbJJIze();
		}
		this.nMFcpZtCejAuefCbEfCfEztZlnJdb = false;
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x00021818 File Offset: 0x0001FA18
	public bool LSxIuUxcXBfRacBfoOLyghUPOEpz()
	{
		object obj = this.zTHJHucLGfkXNvJbWrpECOwgaIFCA;
		bool flag;
		lock (obj)
		{
			if (this.XvPLDTCIhIXCiacHZNrAPpgSQIKQ())
			{
				Thread.Sleep(250);
			}
			this.mPyVZvHymTopHyyjQTmiYbDlxlBu = this.rvhQQALoDOccFoFeVfzzKMSPwoDP(false);
			flag = true;
		}
		return flag;
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x00021870 File Offset: 0x0001FA70
	public bool lkLKBgZkneKbSuwmSAgqfeMluNXP()
	{
		int num = this.DOPuMFjdWNkjgpwUDFRyXbMZTQnN();
		if (num == this.SxabZfvXxZDIppcFZRMIrhKYHNTq)
		{
			return false;
		}
		this.SxabZfvXxZDIppcFZRMIrhKYHNTq = num;
		return true;
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00021898 File Offset: 0x0001FA98
	public bool XvPLDTCIhIXCiacHZNrAPpgSQIKQ()
	{
		try
		{
			return hgzekWQVyKgEgvpgmFoybUWIvOxqA.XvPLDTCIhIXCiacHZNrAPpgSQIKQ();
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x00005715 File Offset: 0x00003915
	public bool VSuokCWCVocPxpDjIerQfSSeAcDFb(bool A_1)
	{
		bool flag = this.lXdcmUUEkelyjmdYnQGZAjrAdyCcA;
		if (A_1)
		{
			this.lXdcmUUEkelyjmdYnQGZAjrAdyCcA = false;
		}
		return flag;
	}

	// Token: 0x14000018 RID: 24
	// (add) Token: 0x060005E9 RID: 1513 RVA: 0x00004CC5 File Offset: 0x00002EC5
	// (remove) Token: 0x060005EA RID: 1514 RVA: 0x00004CC5 File Offset: 0x00002EC5
	public event Action VFGmIrNuqompFHeIZVWCKyAQhQlR
	{
		add
		{
			throw new NotImplementedException();
		}
		remove
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00005727 File Offset: 0x00003927
	public void SystemDeviceDisconnected()
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			this.nMFcpZtCejAuefCbEfCfEztZlnJdb = true;
		}
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x00005727 File Offset: 0x00003927
	public void SystemDeviceConnected()
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			this.nMFcpZtCejAuefCbEfCfEztZlnJdb = true;
		}
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x000218C4 File Offset: 0x0001FAC4
	public void Update()
	{
		for (int i = 0; i < this.heEFtkbQoiWSXDCvGQUzoGvaNklX.Length; i++)
		{
			this.heEFtkbQoiWSXDCvGQUzoGvaNklX[i].Update();
		}
		if (this.cPFFewFlYDmLXhIcpwlDbasPTHeO >= 0)
		{
			this.hkYbBAmsDuHnHYqYnGxnCnjxKPJB();
		}
		if (this.YzkvHLofUTApvbOXOOCYXkExcyvH)
		{
			if (this.cPFFewFlYDmLXhIcpwlDbasPTHeO < 0 && (this.ndhSIGtTLIdXWuiCguWboAnYdioGA || this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo))
			{
				this.ODOaaGKjbXQAfnhagJowvQNuPpCfb();
				return;
			}
		}
		else if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA || this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			this.uRokXBgubpEelPQRMjOxekXONgzl();
		}
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00021940 File Offset: 0x0001FB40
	public void UpdateDevices(UpdateLoopType updateLoop)
	{
		if (!this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			return;
		}
		int count = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
		for (int i = 0; i < count; i++)
		{
			uiXektCXvanvmoMBfYivkPWWXhLTA uiXektCXvanvmoMBfYivkPWWXhLTA = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
			if (uiXektCXvanvmoMBfYivkPWWXhLTA != null)
			{
				uiXektCXvanvmoMBfYivkPWWXhLTA.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(updateLoop);
			}
		}
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00021988 File Offset: 0x0001FB88
	public void UpdateFinished()
	{
		if (!this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			return;
		}
		int count = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
		for (int i = 0; i < count; i++)
		{
			uiXektCXvanvmoMBfYivkPWWXhLTA uiXektCXvanvmoMBfYivkPWWXhLTA = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
			if (uiXektCXvanvmoMBfYivkPWWXhLTA != null)
			{
				uiXektCXvanvmoMBfYivkPWWXhLTA.UpdateFinished();
			}
		}
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00005738 File Offset: 0x00003938
	public IList<T> GetJoysticks<T>() where T : class
	{
		return this.oBqoTyVaflLVfWQOKHnvKAAfBnzbA as IList<T>;
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x000219CC File Offset: 0x0001FBCC
	private List<tVSaMDynmJvIIodDFfUwdLkXbzqo> rvhQQALoDOccFoFeVfzzKMSPwoDP(bool A_1)
	{
		eJLbozSUjecfeEeeEwSjQuOTaORT.QQIGPQEBNbzobvgTXTPtMCTRqIvF qqigpqebnbzobvgTXTPtMCTRqIvF = new eJLbozSUjecfeEeeEwSjQuOTaORT.QQIGPQEBNbzobvgTXTPtMCTRqIvF();
		if (!this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			return new List<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
		}
		this.ZkAWfuaJYwTHQxOXDtTzCKBReyuB();
		List<yWCnZnneuZkKUzDUjsHQjFsWrlWo> list = null;
		List<tVSaMDynmJvIIodDFfUwdLkXbzqo> list2 = new List<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
		this.SxabZfvXxZDIppcFZRMIrhKYHNTq = this.OInKPcdWHpVvCEbDGdXFgPPJtsItA();
		if (!false)
		{
			list = GmZAOGisaqHHCIVMzjpEiKjIQGePA.cCyHCEgxzSJStpYXFUOpalwHDACIA(A_1);
		}
		if (list == null)
		{
			list = new List<yWCnZnneuZkKUzDUjsHQjFsWrlWo>();
		}
		try
		{
			qqigpqebnbzobvgTXTPtMCTRqIvF.CAPbbgddQoTFYNQKOpsxDwiYUIHl = hgzekWQVyKgEgvpgmFoybUWIvOxqA.FkdDzsOGbBzePIehYHbdHdTXsUGgA();
		}
		catch (Exception ex)
		{
			qqigpqebnbzobvgTXTPtMCTRqIvF.CAPbbgddQoTFYNQKOpsxDwiYUIHl = new List<hgzekWQVyKgEgvpgmFoybUWIvOxqA.vFsMjNJQtSFtzJDSEibanYSxsNCH>();
			string text = "Exception getting HID device list.\n";
			Exception ex2 = ex;
			Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
		}
		List<string> list3 = new List<string>();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			try
			{
				yWCnZnneuZkKUzDUjsHQjFsWrlWo yWCnZnneuZkKUzDUjsHQjFsWrlWo = list[i];
				if (list[i] != null)
				{
					if (yWCnZnneuZkKUzDUjsHQjFsWrlWo.teyBQKuyxvhgrLRLyowVylsUQcVx == EgRWeCVasRpTcTvRwTtBvdQeSdyN.HumanInputDevice)
					{
						iDYBBIsDfbAtJFfdXMvqXKlqBRL iDYBBIsDfbAtJFfdXMvqXKlqBRL = yWCnZnneuZkKUzDUjsHQjFsWrlWo as iDYBBIsDfbAtJFfdXMvqXKlqBRL;
						if (iDYBBIsDfbAtJFfdXMvqXKlqBRL != null)
						{
							tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = this.cWRpfkvBGGAiFBFVOpHoZZnNhyaf(yWCnZnneuZkKUzDUjsHQjFsWrlWo.HLiXAwJEIBYOGPMBpGibhSBXbvLuA, iDYBBIsDfbAtJFfdXMvqXKlqBRL, qqigpqebnbzobvgTXTPtMCTRqIvF.CAPbbgddQoTFYNQKOpsxDwiYUIHl, list3, num);
							if (tVSaMDynmJvIIodDFfUwdLkXbzqo != null)
							{
								list2.Add(tVSaMDynmJvIIodDFfUwdLkXbzqo);
								num++;
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				Logger.LogError("An exception occurred while initializing HID device! This device will be non-functional.\n" + ex3.Message);
			}
		}
		if (this.HPEOeMbeoGjcISJugXDLrfCQIpfAA == null || (this.HPEOeMbeoGjcISJugXDLrfCQIpfAA.HYPRSHpfPMQsctOXgJzmkUeNvaRx != FtihauKxvHeWtTboNlOCJnMibaEF.XInput && this.HPEOeMbeoGjcISJugXDLrfCQIpfAA.HYPRSHpfPMQsctOXgJzmkUeNvaRx != FtihauKxvHeWtTboNlOCJnMibaEF.WindowsGamingInput))
		{
			qqigpqebnbzobvgTXTPtMCTRqIvF.DxRTRZNvuZlJcUlBDEitMnpyOGjb = 0;
			while (qqigpqebnbzobvgTXTPtMCTRqIvF.DxRTRZNvuZlJcUlBDEitMnpyOGjb < qqigpqebnbzobvgTXTPtMCTRqIvF.CAPbbgddQoTFYNQKOpsxDwiYUIHl.Count)
			{
				try
				{
					List<string> list4 = list3;
					Predicate<string> predicate;
					if ((predicate = qqigpqebnbzobvgTXTPtMCTRqIvF.qUcgevItsoRWlMUiujkliPshEqOHA) == null)
					{
						predicate = (qqigpqebnbzobvgTXTPtMCTRqIvF.qUcgevItsoRWlMUiujkliPshEqOHA = new Predicate<string>(qqigpqebnbzobvgTXTPtMCTRqIvF.jcryTRAkgeIHrHwRoukHLAsoYfhW));
					}
					if (string.IsNullOrEmpty(list4.Find(predicate)))
					{
						tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo2 = this.IjYUcrYtnmCStYvWohflQObXIfXaA(qqigpqebnbzobvgTXTPtMCTRqIvF.CAPbbgddQoTFYNQKOpsxDwiYUIHl[qqigpqebnbzobvgTXTPtMCTRqIvF.DxRTRZNvuZlJcUlBDEitMnpyOGjb], num);
						if (tVSaMDynmJvIIodDFfUwdLkXbzqo2 != null)
						{
							list2.Add(tVSaMDynmJvIIodDFfUwdLkXbzqo2);
							num++;
						}
					}
				}
				catch (Exception ex4)
				{
					Logger.LogError("An exception occurred while initializing HID device! This device will be non-functional.\n" + ex4.Message);
				}
				int dxRTRZNvuZlJcUlBDEitMnpyOGjb = qqigpqebnbzobvgTXTPtMCTRqIvF.DxRTRZNvuZlJcUlBDEitMnpyOGjb;
				qqigpqebnbzobvgTXTPtMCTRqIvF.DxRTRZNvuZlJcUlBDEitMnpyOGjb = dxRTRZNvuZlJcUlBDEitMnpyOGjb + 1;
			}
		}
		return list2;
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x00021BFC File Offset: 0x0001FDFC
	private static void GEUePClBtdwRmORhOTGlxhlKnLqi(ref List<tVSaMDynmJvIIodDFfUwdLkXbzqo> A_0, List<tVSaMDynmJvIIodDFfUwdLkXbzqo> A_1)
	{
		if (A_0 == null)
		{
			A_0 = new List<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
		}
		if (A_1 == null)
		{
			A_1 = new List<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
		}
		if (A_1.Count == 0)
		{
			A_0.ForEach(new Action<tVSaMDynmJvIIodDFfUwdLkXbzqo>(eJLbozSUjecfeEeeEwSjQuOTaORT.MhVaaudTxISKOQlrGMovAiuIkPvJb.<>9.iaRBSXvItYwxtFsJrKbVgPABwmqM));
			A_0.Clear();
			return;
		}
		int count = A_1.Count;
		int count2 = A_0.Count;
		tVSaMDynmJvIIodDFfUwdLkXbzqo[] array = A_1.ToArray();
		if (array.Length != 0)
		{
			Array.Sort<tVSaMDynmJvIIodDFfUwdLkXbzqo>(array, new Comparison<tVSaMDynmJvIIodDFfUwdLkXbzqo>(eJLbozSUjecfeEeeEwSjQuOTaORT.GLdvvJATGAjMWXfWRprSsfqgmuKu));
		}
		for (int i = 0; i < count2; i++)
		{
			eJLbozSUjecfeEeeEwSjQuOTaORT.ntimgmeacGwUezcjMPrjLlmQDfrv ntimgmeacGwUezcjMPrjLlmQDfrv = new eJLbozSUjecfeEeeEwSjQuOTaORT.ntimgmeacGwUezcjMPrjLlmQDfrv();
			ntimgmeacGwUezcjMPrjLlmQDfrv.LlczZvNSJshyrnyhwAISUEurIkeu = A_0[i];
			if (ntimgmeacGwUezcjMPrjLlmQDfrv.LlczZvNSJshyrnyhwAISUEurIkeu != null && Array.Find<tVSaMDynmJvIIodDFfUwdLkXbzqo>(array, new Predicate<tVSaMDynmJvIIodDFfUwdLkXbzqo>(ntimgmeacGwUezcjMPrjLlmQDfrv.fWqYQNUEmTHpqCBQlcYFCIigpKtsb)) == null)
			{
				ntimgmeacGwUezcjMPrjLlmQDfrv.LlczZvNSJshyrnyhwAISUEurIkeu.Dispose();
			}
		}
		A_0.Clear();
		for (int j = 0; j < count; j++)
		{
			if (array[j] != null)
			{
				array[j].tVBGYfikWdGracsZSpHMFojhzlqsB(j);
				A_0.Add(array[j]);
			}
		}
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00021D00 File Offset: 0x0001FF00
	private List<yWCnZnneuZkKUzDUjsHQjFsWrlWo> lwUhCpTxIXEURqFjnHjLYfKjDkskA()
	{
		List<yWCnZnneuZkKUzDUjsHQjFsWrlWo> list = new List<yWCnZnneuZkKUzDUjsHQjFsWrlWo>();
		try
		{
			foreach (aOHWZfdKkImSiOoDYWsieVbLXKZd aOHWZfdKkImSiOoDYWsieVbLXKZd in hgzekWQVyKgEgvpgmFoybUWIvOxqA.UQNRMtGmbrsxEvyNSPFCbDafEHuK())
			{
				try
				{
					list.Add(new iDYBBIsDfbAtJFfdXMvqXKlqBRL
					{
						kJWCGRzaWUSLdZpYdnWkykyqmnRj = MYFnQmfMcmbWWRjcEvOsFLxSBBES.nryAWYHZxTRsZaZSypEzOxDZurRLA(aOHWZfdKkImSiOoDYWsieVbLXKZd.KgsvvAzMqRZFFqbgTXZycJzcYMGB),
						teyBQKuyxvhgrLRLyowVylsUQcVx = EgRWeCVasRpTcTvRwTtBvdQeSdyN.HumanInputDevice,
						HLiXAwJEIBYOGPMBpGibhSBXbvLuA = IntPtr.Zero,
						MBPZXWqVFFCkMsOIPtanBEDElLBY = aOHWZfdKkImSiOoDYWsieVbLXKZd.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.MBPZXWqVFFCkMsOIPtanBEDElLBY,
						CjdcgwHeocGcDSePfNNxzYBvFqapA = aOHWZfdKkImSiOoDYWsieVbLXKZd.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.CjdcgwHeocGcDSePfNNxzYBvFqapA,
						oJiVLgfZGXPrQxSEclsSgkUcUxMG = aOHWZfdKkImSiOoDYWsieVbLXKZd.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.mNTKHsaEQPqNKtSDWvvrdSyMNRBI,
						ZTAGFhJoZuNNthNBKlmMlKYMYTVtA = (qqrWEnelmhgiXkRAptFxbCUxUwjcA)aOHWZfdKkImSiOoDYWsieVbLXKZd.XZfzKHaEUWDGejPVqVBtAGugtiqUA.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA,
						BsIsfLLtygZMbUfpINbgotYPqqrD = (NhAcLnAszqChMDNHZsAKhagabmVgA)aOHWZfdKkImSiOoDYWsieVbLXKZd.XZfzKHaEUWDGejPVqVBtAGugtiqUA.BsIsfLLtygZMbUfpINbgotYPqqrD
					});
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x00021DF8 File Offset: 0x0001FFF8
	private tVSaMDynmJvIIodDFfUwdLkXbzqo cWRpfkvBGGAiFBFVOpHoZZnNhyaf(IntPtr A_1, iDYBBIsDfbAtJFfdXMvqXKlqBRL A_2, IList<hgzekWQVyKgEgvpgmFoybUWIvOxqA.vFsMjNJQtSFtzJDSEibanYSxsNCH> A_3, List<string> A_4, int A_5)
	{
		ushort num = (ushort)A_2.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA;
		ushort num2 = (ushort)A_2.BsIsfLLtygZMbUfpINbgotYPqqrD;
		string text = A_2.kJWCGRzaWUSLdZpYdnWkykyqmnRj;
		if (!this.cHNdBKYENDtGPFZRLAgPzOkZDKgf(num, num2))
		{
			return null;
		}
		string text2 = MYFnQmfMcmbWWRjcEvOsFLxSBBES.nryAWYHZxTRsZaZSypEzOxDZurRLA(text);
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		A_4.Add(text2);
		EnPlZuNUbWGypVMlrTwSxQkgKoxI enPlZuNUbWGypVMlrTwSxQkgKoxI = hgzekWQVyKgEgvpgmFoybUWIvOxqA.viGZUOCEOrVLhBIhoHrYELLYhuHGb(A_3, text2, 5);
		if (enPlZuNUbWGypVMlrTwSxQkgKoxI == null)
		{
			enPlZuNUbWGypVMlrTwSxQkgKoxI = eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY.soDMfaDbLPOxwGrhVmWPidMqDbzR(A_1, text);
		}
		if (zxuFylshEAOnIzBbUlZApOVRqrrB.TYSDEpSUpnGFAUPWHgrtDJQcJRScA(InputSource.RawInput, (ushort)A_2.CjdcgwHeocGcDSePfNNxzYBvFqapA, (ushort)A_2.MBPZXWqVFFCkMsOIPtanBEDElLBY, enPlZuNUbWGypVMlrTwSxQkgKoxI.vcZuztSPdZUEcboSZeJAgUBCRaBqA ? zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB.Bluetooth : zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB.USB))
		{
			return null;
		}
		if (num == 1 && (num2 == 4 || num2 == 5))
		{
			string text3 = enPlZuNUbWGypVMlrTwSxQkgKoxI.wTruTfNxLjSSNQtvShdKqYKqjTjw();
			string text4 = enPlZuNUbWGypVMlrTwSxQkgKoxI.TrCusDKGGhQuVZJIEObrBtXOmBRN;
			if (zxuFylshEAOnIzBbUlZApOVRqrrB.OdybFyvOrGTMaZomdoFTMjAedhlm(MiscTools.CreateHIDProductGuid(enPlZuNUbWGypVMlrTwSxQkgKoxI.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.CjdcgwHeocGcDSePfNNxzYBvFqapA, enPlZuNUbWGypVMlrTwSxQkgKoxI.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.MBPZXWqVFFCkMsOIPtanBEDElLBY), text3, text4))
			{
				A_4.RemoveAt(A_4.Count - 1);
				return null;
			}
		}
		return this.dpCSjOqyuPKOOamzHIHGPxTlbeUP(TWmGTENBRsPJpPGGgCVZkiEvzIqT.RawInput, enPlZuNUbWGypVMlrTwSxQkgKoxI, A_1, num, num2, A_5);
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x00021EE4 File Offset: 0x000200E4
	private tVSaMDynmJvIIodDFfUwdLkXbzqo IjYUcrYtnmCStYvWohflQObXIfXaA(hgzekWQVyKgEgvpgmFoybUWIvOxqA.vFsMjNJQtSFtzJDSEibanYSxsNCH A_1, int A_2)
	{
		aOHWZfdKkImSiOoDYWsieVbLXKZd aOHWZfdKkImSiOoDYWsieVbLXKZd = hgzekWQVyKgEgvpgmFoybUWIvOxqA.jkRAZdbfIfJkQELphTBKZcHDPdCGc(A_1);
		if (aOHWZfdKkImSiOoDYWsieVbLXKZd == null)
		{
			return null;
		}
		ushort num = (ushort)aOHWZfdKkImSiOoDYWsieVbLXKZd.XZfzKHaEUWDGejPVqVBtAGugtiqUA.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA;
		ushort num2 = (ushort)aOHWZfdKkImSiOoDYWsieVbLXKZd.XZfzKHaEUWDGejPVqVBtAGugtiqUA.BsIsfLLtygZMbUfpINbgotYPqqrD;
		if (!this.cHNdBKYENDtGPFZRLAgPzOkZDKgf(num, num2))
		{
			return null;
		}
		bool flag = false;
		if (num == 1 && (num2 == 4 || num2 == 5))
		{
			flag = zxuFylshEAOnIzBbUlZApOVRqrrB.OdybFyvOrGTMaZomdoFTMjAedhlm(MiscTools.CreateHIDProductGuid(aOHWZfdKkImSiOoDYWsieVbLXKZd.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.CjdcgwHeocGcDSePfNNxzYBvFqapA, aOHWZfdKkImSiOoDYWsieVbLXKZd.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.MBPZXWqVFFCkMsOIPtanBEDElLBY), aOHWZfdKkImSiOoDYWsieVbLXKZd.wTruTfNxLjSSNQtvShdKqYKqjTjw(), aOHWZfdKkImSiOoDYWsieVbLXKZd.TrCusDKGGhQuVZJIEObrBtXOmBRN);
		}
		if (!flag)
		{
			return null;
		}
		return this.dpCSjOqyuPKOOamzHIHGPxTlbeUP(TWmGTENBRsPJpPGGgCVZkiEvzIqT.ManualHID, aOHWZfdKkImSiOoDYWsieVbLXKZd, IntPtr.Zero, num, num2, A_2);
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00021F74 File Offset: 0x00020174
	private tVSaMDynmJvIIodDFfUwdLkXbzqo dpCSjOqyuPKOOamzHIHGPxTlbeUP(TWmGTENBRsPJpPGGgCVZkiEvzIqT A_1, EnPlZuNUbWGypVMlrTwSxQkgKoxI A_2, IntPtr A_3, ushort A_4, ushort A_5, int A_6)
	{
		bool flag = A_4 != 1 || !FskmlIPxWFDjzLnRzdsoWLukfZJK.HMDogFbOZDsyCYNpJDphmfIqOnlR.FpXjWyUspqRALmAvXlEXWGbBMBgV(A_5);
		if (this.aRiTpHxBTgqXBIXpCOVsrKllNmhW != null && A_4 == 1 && (A_5 == 4 || A_5 == 5) && this.aRiTpHxBTgqXBIXpCOVsrKllNmhW.LHUGYQzDCATMdiJnEBLQPfLsaErHA(A_2.KgsvvAzMqRZFFqbgTXZycJzcYMGB, A_2.wTruTfNxLjSSNQtvShdKqYKqjTjw(), A_2.TrCusDKGGhQuVZJIEObrBtXOmBRN, new PidVid((ushort)A_2.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.MBPZXWqVFFCkMsOIPtanBEDElLBY, (ushort)A_2.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.CjdcgwHeocGcDSePfNNxzYBvFqapA)))
		{
			return null;
		}
		tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = this.SzGDbKFKuJoCWjWOomVmFTMKbiMZB(A_1, A_3, A_6, A_2, this.TMPacopRPvzTkyQfhbffOcmnHToI, flag);
		if (tVSaMDynmJvIIodDFfUwdLkXbzqo == null || !tVSaMDynmJvIIodDFfUwdLkXbzqo.GkOosIHYmjzeudByIvryHWuAIyYi)
		{
			if (tVSaMDynmJvIIodDFfUwdLkXbzqo != null && !tVSaMDynmJvIIodDFfUwdLkXbzqo.GkOosIHYmjzeudByIvryHWuAIyYi)
			{
				tVSaMDynmJvIIodDFfUwdLkXbzqo.Dispose();
			}
			return null;
		}
		return tVSaMDynmJvIIodDFfUwdLkXbzqo;
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x0002201C File Offset: 0x0002021C
	private bool cHNdBKYENDtGPFZRLAgPzOkZDKgf(ushort A_1, ushort A_2)
	{
		for (int i = 0; i < eJLbozSUjecfeEeeEwSjQuOTaORT.uOJwKVTndLYcYhNTKuFmWdcZSlCo.Length; i++)
		{
			if (eJLbozSUjecfeEeeEwSjQuOTaORT.uOJwKVTndLYcYhNTKuFmWdcZSlCo[i].WITadWeIoLAguhKNTBrEvzYoeZrCb == A_1 && eJLbozSUjecfeEeeEwSjQuOTaORT.uOJwKVTndLYcYhNTKuFmWdcZSlCo[i].LWEWoJapGmDOSEJtbNHsUevetFojA == A_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x0002205C File Offset: 0x0002025C
	private int OInKPcdWHpVvCEbDGdXFgPPJtsItA()
	{
		int num;
		try
		{
			num = hgzekWQVyKgEgvpgmFoybUWIvOxqA.AmVyzlCdgYaPecewnHUDtXJgOMUFA();
		}
		catch
		{
			num = 0;
		}
		return num;
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x00022088 File Offset: 0x00020288
	private int DOPuMFjdWNkjgpwUDFRyXbMZTQnN()
	{
		int num;
		try
		{
			num = hgzekWQVyKgEgvpgmFoybUWIvOxqA.AmVyzlCdgYaPecewnHUDtXJgOMUFA(ref eJLbozSUjecfeEeeEwSjQuOTaORT.ryzzCeKPmxZkyhqerjjBsIXrgtHG, this.qhgIZLKOwXuADZffnBsTIpDYrfZD);
		}
		catch (Exception)
		{
			num = 0;
		}
		return num;
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x000220C0 File Offset: 0x000202C0
	private tVSaMDynmJvIIodDFfUwdLkXbzqo SzGDbKFKuJoCWjWOomVmFTMKbiMZB(TWmGTENBRsPJpPGGgCVZkiEvzIqT A_1, IntPtr A_2, int A_3, EnPlZuNUbWGypVMlrTwSxQkgKoxI A_4, List<tVSaMDynmJvIIodDFfUwdLkXbzqo> A_5, bool A_6)
	{
		if (A_6 && !this.sDAKJEhaaNTRejznDHadanHJFIti)
		{
			return null;
		}
		try
		{
			if (this.sDAKJEhaaNTRejznDHadanHJFIti)
			{
				if (A_5 != null)
				{
					for (int i = 0; i < A_5.Count; i++)
					{
						kYBbQNcbGpJdwNbDvEUOiRkuFXGI kYBbQNcbGpJdwNbDvEUOiRkuFXGI = A_5[i] as kYBbQNcbGpJdwNbDvEUOiRkuFXGI;
						if (kYBbQNcbGpJdwNbDvEUOiRkuFXGI != null && kYBbQNcbGpJdwNbDvEUOiRkuFXGI.QIDnJWjxdMeMWbfOHHbciTrpwUXbA != null && !(A_4.IOaDmxASwqsUTbfnOnONTraGAZMdb != kYBbQNcbGpJdwNbDvEUOiRkuFXGI.WlfXrLoaKlfpKMVWKugHIHSMCuCl.IOaDmxASwqsUTbfnOnONTraGAZMdb))
						{
							kYBbQNcbGpJdwNbDvEUOiRkuFXGI.tVBGYfikWdGracsZSpHMFojhzlqsB(A_3);
							return kYBbQNcbGpJdwNbDvEUOiRkuFXGI;
						}
					}
				}
				HIDDeviceDriver.DriverType driverType = HIDDeviceDriver.FindDriverId(A_4.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.CjdcgwHeocGcDSePfNNxzYBvFqapA, A_4.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.MBPZXWqVFFCkMsOIPtanBEDElLBY);
				if (driverType != HIDDeviceDriver.DriverType.None)
				{
					yXonMRXmKyaJhwvafYRXFUEaJgGD yXonMRXmKyaJhwvafYRXFUEaJgGD = yXonMRXmKyaJhwvafYRXFUEaJgGD.Overlapped;
					yXonMRXmKyaJhwvafYRXFUEaJgGD yXonMRXmKyaJhwvafYRXFUEaJgGD2 = yXonMRXmKyaJhwvafYRXFUEaJgGD.Overlapped;
					reEgzrvftgFMZYOJQSOZQiXJTuAm reEgzrvftgFMZYOJQSOZQiXJTuAm = reEgzrvftgFMZYOJQSOZQiXJTuAm.ShareRead | reEgzrvftgFMZYOJQSOZQiXJTuAm.ShareWrite;
					if (driverType == HIDDeviceDriver.DriverType.DualShock4 && A_4.vcZuztSPdZUEcboSZeJAgUBCRaBqA)
					{
						yXonMRXmKyaJhwvafYRXFUEaJgGD = yXonMRXmKyaJhwvafYRXFUEaJgGD.NonOverlapped;
						yXonMRXmKyaJhwvafYRXFUEaJgGD2 = yXonMRXmKyaJhwvafYRXFUEaJgGD.NonOverlapped;
					}
					A_4.xLhPAMrbvBbsfkQmLymZOnDDOQQrA(true, yXonMRXmKyaJhwvafYRXFUEaJgGD, true, yXonMRXmKyaJhwvafYRXFUEaJgGD2, reEgzrvftgFMZYOJQSOZQiXJTuAm);
					if (!A_4.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
					{
						throw new Exception();
					}
					nfwQqLzEHemTcmWcaxtgOnnVbCqj nfwQqLzEHemTcmWcaxtgOnnVbCqj = new nfwQqLzEHemTcmWcaxtgOnnVbCqj(new nfwQqLzEHemTcmWcaxtgOnnVbCqj.iVKRcFJEmtMMBcVTFiQjcCOJDLSH(A_4.XRUpiIwOYIDNLHGUvKnYinLCIbfBA));
					HIDDeviceDriver driver = HIDDeviceDriver.GetDriver(driverType, new HIDDeviceDriver.InitArgs(this.RDDGsKhPGRxSGrzskkdSrcDyivNJA, A_4.vcZuztSPdZUEcboSZeJAgUBCRaBqA ? iregGygLtpZBitDqAAhPTKPmXKsu.Bluetooth : iregGygLtpZBitDqAAhPTKPmXKsu.USB, 65535, -65535, -1, 4500, new eJLbozSUjecfeEeeEwSjQuOTaORT.MmpRdehXGdPFcRCvRRuqRlzuQoKA(A_4, nfwQqLzEHemTcmWcaxtgOnnVbCqj)));
					if (driver != null)
					{
						return new kYBbQNcbGpJdwNbDvEUOiRkuFXGI(A_3, A_1, A_2, A_4, driver, nfwQqLzEHemTcmWcaxtgOnnVbCqj, yXonMRXmKyaJhwvafYRXFUEaJgGD, yXonMRXmKyaJhwvafYRXFUEaJgGD2, reEgzrvftgFMZYOJQSOZQiXJTuAm);
					}
					A_4.YUBjLtgjnYkcWsCAIErnvTgEbhCY();
				}
				if (A_6)
				{
					return null;
				}
			}
		}
		catch
		{
			Logger.LogWarning("Exception creating custom driver joystick. Will fall back to normal HID joystick.");
			A_4.YUBjLtgjnYkcWsCAIErnvTgEbhCY();
		}
		tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo;
		try
		{
			if (A_5 != null)
			{
				for (int j = 0; j < A_5.Count; j++)
				{
					OFuZLnIcJGHiDChvqpmdikHiOOjWA ofuZLnIcJGHiDChvqpmdikHiOOjWA = A_5[j] as OFuZLnIcJGHiDChvqpmdikHiOOjWA;
					if (ofuZLnIcJGHiDChvqpmdikHiOOjWA != null && !(A_4.IOaDmxASwqsUTbfnOnONTraGAZMdb != ofuZLnIcJGHiDChvqpmdikHiOOjWA.WlfXrLoaKlfpKMVWKugHIHSMCuCl.IOaDmxASwqsUTbfnOnONTraGAZMdb))
					{
						ofuZLnIcJGHiDChvqpmdikHiOOjWA.tVBGYfikWdGracsZSpHMFojhzlqsB(A_3);
						return ofuZLnIcJGHiDChvqpmdikHiOOjWA;
					}
				}
			}
			tVSaMDynmJvIIodDFfUwdLkXbzqo = new OFuZLnIcJGHiDChvqpmdikHiOOjWA(A_3, A_1, A_2, A_4);
		}
		catch
		{
			tVSaMDynmJvIIodDFfUwdLkXbzqo = null;
		}
		return tVSaMDynmJvIIodDFfUwdLkXbzqo;
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x000222CC File Offset: 0x000204CC
	private tVSaMDynmJvIIodDFfUwdLkXbzqo zOclovKadhOmKgOeJrWTttAGuqbH(TWmGTENBRsPJpPGGgCVZkiEvzIqT A_1, IntPtr A_2)
	{
		if (this.TMPacopRPvzTkyQfhbffOcmnHToI == null)
		{
			return null;
		}
		for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
		{
			tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
			if (tVSaMDynmJvIIodDFfUwdLkXbzqo.tyqAIKxQEOUCrafarDzsckkTZLaG == A_1 && !(tVSaMDynmJvIIodDFfUwdLkXbzqo.ZxdiLQpDKhDFAZVyNKlAKOKCsbLX != A_2))
			{
				return tVSaMDynmJvIIodDFfUwdLkXbzqo;
			}
		}
		return null;
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00022320 File Offset: 0x00020520
	private unsafe tVSaMDynmJvIIodDFfUwdLkXbzqo kFNCLmhovLoFpYzNExlceCSsrOHcA(IntPtr A_1)
	{
		uint num;
		aPTFhcKXsMugbpYfeQRRuaRnxIuN.YrfZCATOATyKyzUvjvrslVSCURXH(A_1, 536870919U, IntPtr.Zero, out num);
		if (num <= 0U)
		{
			return null;
		}
		char* ptr;
		checked
		{
			ptr = stackalloc char[unchecked((UIntPtr)num) * 2];
			aPTFhcKXsMugbpYfeQRRuaRnxIuN.YrfZCATOATyKyzUvjvrslVSCURXH(A_1, 536870919U, new IntPtr((void*)ptr), out num);
		}
		int num2 = (int)((num > 0U) ? (num - 1U) : 0U);
		string text = new string(ptr, 0, num2);
		if (text.Length == 0)
		{
			text = string.Empty;
		}
		if (this.TMPacopRPvzTkyQfhbffOcmnHToI == null)
		{
			return null;
		}
		text = MYFnQmfMcmbWWRjcEvOsFLxSBBES.nryAWYHZxTRsZaZSypEzOxDZurRLA(text);
		for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
		{
			tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
			if (tVSaMDynmJvIIodDFfUwdLkXbzqo.tyqAIKxQEOUCrafarDzsckkTZLaG == TWmGTENBRsPJpPGGgCVZkiEvzIqT.RawInput && tVSaMDynmJvIIodDFfUwdLkXbzqo.WlfXrLoaKlfpKMVWKugHIHSMCuCl.RHFNaCzkGrJSJOCJCBCSahbAbKBO.Equals(text, 5))
			{
				tVSaMDynmJvIIodDFfUwdLkXbzqo.LZOfhjnPTVkvGmLsKaVgCHlnSBVY(A_1);
				return tVSaMDynmJvIIodDFfUwdLkXbzqo;
			}
		}
		return null;
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x000223E8 File Offset: 0x000205E8
	private static int GLdvvJATGAjMWXfWRprSsfqgmuKu(tVSaMDynmJvIIodDFfUwdLkXbzqo A_0, tVSaMDynmJvIIodDFfUwdLkXbzqo A_1)
	{
		if (!A_0.WlfXrLoaKlfpKMVWKugHIHSMCuCl.DsXAXnnCfyxctDzVZhkDcNoyDPGI)
		{
			return 1;
		}
		if (!A_1.WlfXrLoaKlfpKMVWKugHIHSMCuCl.DsXAXnnCfyxctDzVZhkDcNoyDPGI)
		{
			return -1;
		}
		int num = A_0.WlfXrLoaKlfpKMVWKugHIHSMCuCl.uVvpFXlEesgKigxcGWTXAWcmmQpH;
		int num2 = A_1.WlfXrLoaKlfpKMVWKugHIHSMCuCl.uVvpFXlEesgKigxcGWTXAWcmmQpH;
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		int num3 = A_0.WlfXrLoaKlfpKMVWKugHIHSMCuCl.YrkbCsYzUFblNQPcrfHEJQkccKZab;
		int num4 = A_1.WlfXrLoaKlfpKMVWKugHIHSMCuCl.YrkbCsYzUFblNQPcrfHEJQkccKZab;
		if (num3 < num4)
		{
			return -1;
		}
		if (num3 > num4)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0002245C File Offset: 0x0002065C
	private void ZkAWfuaJYwTHQxOXDtTzCKBReyuB()
	{
		eJLbozSUjecfeEeeEwSjQuOTaORT.IoUmwOPqWVunhUiOFmlXAnEMsinG ioUmwOPqWVunhUiOFmlXAnEMsinG = new eJLbozSUjecfeEeeEwSjQuOTaORT.IoUmwOPqWVunhUiOFmlXAnEMsinG();
		ioUmwOPqWVunhUiOFmlXAnEMsinG.baQQfoFeDWHwLVRgGsoljqIAnaiC = this;
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		ioUmwOPqWVunhUiOFmlXAnEMsinG.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
		this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(ioUmwOPqWVunhUiOFmlXAnEMsinG.xqRGZVcHSoclIAZdMFEKihNJlloxb), true);
		if (ioUmwOPqWVunhUiOFmlXAnEMsinG.RgWBEDnjUsDJMcGazPZQDCgKunFA)
		{
			Logger.LogError("Failed to register HID devices.", true);
		}
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x000224AC File Offset: 0x000206AC
	private void TUDfabxRBYrixyaWaYcmknSHfSHU()
	{
		eJLbozSUjecfeEeeEwSjQuOTaORT.IpwiCTNRygDEckBtADjnDxlpgfCo ipwiCTNRygDEckBtADjnDxlpgfCo = new eJLbozSUjecfeEeeEwSjQuOTaORT.IpwiCTNRygDEckBtADjnDxlpgfCo();
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		ipwiCTNRygDEckBtADjnDxlpgfCo.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
		this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(ipwiCTNRygDEckBtADjnDxlpgfCo.APninLCXhTVsTPzmhPgLpxKhZUQl), true);
		if (ipwiCTNRygDEckBtADjnDxlpgfCo.RgWBEDnjUsDJMcGazPZQDCgKunFA)
		{
			Logger.LogError("Failed to unregister HID devices.", true);
		}
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x000224F8 File Offset: 0x000206F8
	private void ODOaaGKjbXQAfnhagJowvQNuPpCfb()
	{
		if (ReInput.isAllowedEditorWindowFocused)
		{
			if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
			{
				uint num;
				eJLbozSUjecfeEeeEwSjQuOTaORT.wqUUfuVsSiFYnxKinqnqAUkbpLkK(this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, out num);
				if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
				{
					IntPtr howNQclrKBeFGAqDLqWRPCUyNFpcA;
					bool flag = !this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Mouse, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out howNQclrKBeFGAqDLqWRPCUyNFpcA);
					if (!this.BLeDeMtnjpQIgEACNrMMsBDyUCuo || !flag)
					{
						if (howNQclrKBeFGAqDLqWRPCUyNFpcA == IntPtr.Zero)
						{
							howNQclrKBeFGAqDLqWRPCUyNFpcA = this.HowNQclrKBeFGAqDLqWRPCUyNFpcA;
						}
						this.suPEFfewusqMNmMadenODDSWZLsSA(howNQclrKBeFGAqDLqWRPCUyNFpcA);
					}
				}
				if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
				{
					IntPtr vdeHoBDtZipciaLzgAGYQXhlczppA;
					bool flag2 = !this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Keyboard, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out vdeHoBDtZipciaLzgAGYQXhlczppA);
					if (!this.njomCBMcEEljPfnRjWDeJsUCfjkX || !flag2)
					{
						if (vdeHoBDtZipciaLzgAGYQXhlczppA == IntPtr.Zero)
						{
							vdeHoBDtZipciaLzgAGYQXhlczppA = this.VdeHoBDtZipciaLzgAGYQXhlczppA;
						}
						this.DgyIvbucXBKkRgQZaYWobAKfXQqd(vdeHoBDtZipciaLzgAGYQXhlczppA);
						return;
					}
				}
			}
			else
			{
				if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo && !this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
				{
					this.hDzFygPNpMiJzLNtSodyZxQRATzK();
				}
				if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA && !this.njomCBMcEEljPfnRjWDeJsUCfjkX)
				{
					this.bHhQGaPKYRxaiMBOXitCbzbJJIze();
					return;
				}
			}
		}
		else
		{
			if (this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
			{
				this.RMBcdragQHuanGwvixTAbGDmxQCn();
			}
			if (this.njomCBMcEEljPfnRjWDeJsUCfjkX)
			{
				this.cWwOFEMijbWTjCKvYrgGCNfJMmBh();
			}
		}
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x000225FC File Offset: 0x000207FC
	private void uRokXBgubpEelPQRMjOxekXONgzl()
	{
		double realTime = ReInput.realTime;
		if (realTime < this.tNEKAAZILPcrrfPTPigFZnOpCenN + 1.0)
		{
			return;
		}
		this.tNEKAAZILPcrrfPTPigFZnOpCenN = realTime;
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			uint num;
			eJLbozSUjecfeEeeEwSjQuOTaORT.wqUUfuVsSiFYnxKinqnqAUkbpLkK(this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, out num);
			if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
			{
				IntPtr howNQclrKBeFGAqDLqWRPCUyNFpcA;
				bool flag = !this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Mouse, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out howNQclrKBeFGAqDLqWRPCUyNFpcA);
				if (!this.BLeDeMtnjpQIgEACNrMMsBDyUCuo || !flag)
				{
					if (howNQclrKBeFGAqDLqWRPCUyNFpcA == IntPtr.Zero)
					{
						howNQclrKBeFGAqDLqWRPCUyNFpcA = this.HowNQclrKBeFGAqDLqWRPCUyNFpcA;
					}
					this.VlqVdVtCkAHRcqhPfUybEguRiZCe();
				}
			}
			if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
			{
				IntPtr vdeHoBDtZipciaLzgAGYQXhlczppA;
				bool flag2 = !this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Keyboard, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out vdeHoBDtZipciaLzgAGYQXhlczppA);
				if (!this.njomCBMcEEljPfnRjWDeJsUCfjkX || !flag2)
				{
					if (vdeHoBDtZipciaLzgAGYQXhlczppA == IntPtr.Zero)
					{
						vdeHoBDtZipciaLzgAGYQXhlczppA = this.VdeHoBDtZipciaLzgAGYQXhlczppA;
					}
					this.gugszXGsGEvkniMusKAedmownthf();
					return;
				}
			}
		}
		else
		{
			if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo && !this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
			{
				this.hDzFygPNpMiJzLNtSodyZxQRATzK();
			}
			if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA && !this.njomCBMcEEljPfnRjWDeJsUCfjkX)
			{
				this.bHhQGaPKYRxaiMBOXitCbzbJJIze();
			}
		}
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x000226F8 File Offset: 0x000208F8
	private void HPPNTOQkYLTdgyaUmIvNgCDwqLMO()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			uint num;
			eJLbozSUjecfeEeeEwSjQuOTaORT.wqUUfuVsSiFYnxKinqnqAUkbpLkK(this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, out num);
			IntPtr intPtr;
			if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo && this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Mouse, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out intPtr))
			{
				if (this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
				{
					this.BLeDeMtnjpQIgEACNrMMsBDyUCuo = false;
					this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ.ivrkdtcXThMHIgCHbatqmqkEjqrE(false);
				}
				this.VlqVdVtCkAHRcqhPfUybEguRiZCe();
				return;
			}
		}
		else if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo && !this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
		{
			this.hDzFygPNpMiJzLNtSodyZxQRATzK();
		}
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x00005745 File Offset: 0x00003945
	private void RMBcdragQHuanGwvixTAbGDmxQCn()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			DRMyjnPJlUbUgOjiMNCaFBmiaiwX.xBHceaCGMHhacHJjBKnBukntooIAb(false);
			this.OGZECkAHfxMvPMWOCmELWVQrnRgs();
		}
		this.BLeDeMtnjpQIgEACNrMMsBDyUCuo = false;
		this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ.ivrkdtcXThMHIgCHbatqmqkEjqrE(false);
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x00022770 File Offset: 0x00020970
	private void OGZECkAHfxMvPMWOCmELWVQrnRgs()
	{
		if (!this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo || this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		IntPtr intPtr2;
		if (this.YzkvHLofUTApvbOXOOCYXkExcyvH)
		{
			uint num;
			eJLbozSUjecfeEeeEwSjQuOTaORT.wqUUfuVsSiFYnxKinqnqAUkbpLkK(this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, out num);
			IntPtr intPtr;
			if (this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Mouse, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out intPtr))
			{
				this.HowNQclrKBeFGAqDLqWRPCUyNFpcA = intPtr;
			}
			intPtr2 = this.HowNQclrKBeFGAqDLqWRPCUyNFpcA;
		}
		else
		{
			intPtr2 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.CVRRqZjKLPohIzNJwImCGKQvUmKOA();
		}
		if (intPtr2 != IntPtr.Zero)
		{
			bool flag = false;
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)2, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink, intPtr2);
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				Logger.LogError("Failed to unregister mouse.", true);
				return;
			}
		}
		else if (this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
		{
			eJLbozSUjecfeEeeEwSjQuOTaORT.pvTozOBCVCdMCGrclzfjqRlpGJUP pvTozOBCVCdMCGrclzfjqRlpGJUP = new eJLbozSUjecfeEeeEwSjQuOTaORT.pvTozOBCVCdMCGrclzfjqRlpGJUP();
			pvTozOBCVCdMCGrclzfjqRlpGJUP.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
			this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(pvTozOBCVCdMCGrclzfjqRlpGJUP.BMlguigJHkFfyNwhJLKaCqRGoEzD), true);
			if (pvTozOBCVCdMCGrclzfjqRlpGJUP.RgWBEDnjUsDJMcGazPZQDCgKunFA)
			{
				Logger.LogError("Failed to unregister mouse.", true);
				return;
			}
		}
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x00022850 File Offset: 0x00020A50
	private void suPEFfewusqMNmMadenODDSWZLsSA(IntPtr A_1)
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		this.hDzFygPNpMiJzLNtSodyZxQRATzK();
		if (A_1 != IntPtr.Zero && A_1 != this.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA)
		{
			this.HowNQclrKBeFGAqDLqWRPCUyNFpcA = A_1;
			DRMyjnPJlUbUgOjiMNCaFBmiaiwX.HdQFnisIaQIokAEfoVbGPoXdhUcPA(this.HowNQclrKBeFGAqDLqWRPCUyNFpcA, true);
		}
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x0000576E File Offset: 0x0000396E
	private void VlqVdVtCkAHRcqhPfUybEguRiZCe()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		this.hDzFygPNpMiJzLNtSodyZxQRATzK();
		DRMyjnPJlUbUgOjiMNCaFBmiaiwX.HdQFnisIaQIokAEfoVbGPoXdhUcPA(this.NlOOStJrexRJoibBKNHhwhVXRZMP.value, true);
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x000228A0 File Offset: 0x00020AA0
	private void hDzFygPNpMiJzLNtSodyZxQRATzK()
	{
		eJLbozSUjecfeEeeEwSjQuOTaORT.OebDnzjHoatPOuPaIAKkMmrJcrHFb oebDnzjHoatPOuPaIAKkMmrJcrHFb = new eJLbozSUjecfeEeeEwSjQuOTaORT.OebDnzjHoatPOuPaIAKkMmrJcrHFb();
		oebDnzjHoatPOuPaIAKkMmrJcrHFb.baQQfoFeDWHwLVRgGsoljqIAnaiC = this;
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			oebDnzjHoatPOuPaIAKkMmrJcrHFb.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
			this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(oebDnzjHoatPOuPaIAKkMmrJcrHFb.tZGnCSmIcnmpDepnrCBgbtcLWRhj), true);
			if (oebDnzjHoatPOuPaIAKkMmrJcrHFb.RgWBEDnjUsDJMcGazPZQDCgKunFA)
			{
				Logger.LogError("Failed to register mouse.", true);
				this.BLeDeMtnjpQIgEACNrMMsBDyUCuo = false;
				this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ.ivrkdtcXThMHIgCHbatqmqkEjqrE(false);
				return;
			}
		}
		if (!this.BLeDeMtnjpQIgEACNrMMsBDyUCuo)
		{
			this.BLeDeMtnjpQIgEACNrMMsBDyUCuo = true;
			this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ.ivrkdtcXThMHIgCHbatqmqkEjqrE(true);
		}
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x00022920 File Offset: 0x00020B20
	public static bool wqUUfuVsSiFYnxKinqnqAUkbpLkK(nxPACtGcQhJkOVdOUKcKydScAatjb A_0, out uint A_1)
	{
		A_1 = 0U;
		if (A_0 == null)
		{
			return false;
		}
		uint num = (uint)A_0.ZScFGyDLShjGxAmVQalTMoXrPZtPA;
		A_1 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.wqUUfuVsSiFYnxKinqnqAUkbpLkK(A_0, ref num, (uint)A_0.pYLOzZWBKHPDrFOUwTfIFWAaAVuP);
		return A_1 > 0U;
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x00022958 File Offset: 0x00020B58
	private unsafe bool odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType A_1, nxPACtGcQhJkOVdOUKcKydScAatjb A_2, uint A_3, out IntPtr A_4)
	{
		A_4 = IntPtr.Zero;
		if (A_2 == null)
		{
			return false;
		}
		int num = 0;
		while ((long)num < (long)((ulong)A_3))
		{
			BRHpHsVHfIOVKxeRUlhBDxsaZKMe* ptr = (BRHpHsVHfIOVKxeRUlhBDxsaZKMe*)(void*)A_2.GetPointer(num * A_2.pYLOzZWBKHPDrFOUwTfIFWAaAVuP);
			if (A_1 != ControllerType.Keyboard)
			{
				if (A_1 == ControllerType.Mouse)
				{
					if (ptr->ZTAGFhJoZuNNthNBKlmMlKYMYTVtA == 1 && ptr->BsIsfLLtygZMbUfpINbgotYPqqrD == 2 && ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr != IntPtr.Zero && ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr != this.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA)
					{
						A_4 = ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr;
						return true;
					}
				}
			}
			else if (ptr->ZTAGFhJoZuNNthNBKlmMlKYMYTVtA == 1 && ptr->BsIsfLLtygZMbUfpINbgotYPqqrD == 6 && ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr != IntPtr.Zero && ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr != this.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA)
			{
				A_4 = ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr;
				return true;
			}
			num++;
		}
		return false;
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x00022A38 File Offset: 0x00020C38
	private unsafe IntPtr dFOAPVJXEHZYStoJWqcqlEHUTInsA()
	{
		nxPACtGcQhJkOVdOUKcKydScAatjb nxPACtGcQhJkOVdOUKcKydScAatjb = null;
		IntPtr intPtr;
		try
		{
			nxPACtGcQhJkOVdOUKcKydScAatjb = new nxPACtGcQhJkOVdOUKcKydScAatjb(BRHpHsVHfIOVKxeRUlhBDxsaZKMe.GEMzPPYFeXEHigrohdQnflLEADyjb, 100);
			uint num = (uint)nxPACtGcQhJkOVdOUKcKydScAatjb.ZScFGyDLShjGxAmVQalTMoXrPZtPA;
			uint num2 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.wqUUfuVsSiFYnxKinqnqAUkbpLkK(nxPACtGcQhJkOVdOUKcKydScAatjb, ref num, (uint)nxPACtGcQhJkOVdOUKcKydScAatjb.pYLOzZWBKHPDrFOUwTfIFWAaAVuP);
			if (num2 == 0U)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				int num3 = 0;
				while ((long)num3 < (long)((ulong)num2))
				{
					BRHpHsVHfIOVKxeRUlhBDxsaZKMe* ptr = (BRHpHsVHfIOVKxeRUlhBDxsaZKMe*)(void*)nxPACtGcQhJkOVdOUKcKydScAatjb.GetPointer(num3 * nxPACtGcQhJkOVdOUKcKydScAatjb.pYLOzZWBKHPDrFOUwTfIFWAaAVuP);
					Logger.Log("RI DEVICE " + num3.ToString());
					Logger.Log("usage = " + ptr->BsIsfLLtygZMbUfpINbgotYPqqrD.ToString());
					Logger.Log("usagePage = " + ptr->ZTAGFhJoZuNNthNBKlmMlKYMYTVtA.ToString());
					Logger.Log("flags = " + ptr->sBylmCYTeXpjPeYiZCknlbGuAZIM.ToString());
					Logger.Log("target = " + ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr.ToString());
					if (ptr->ZTAGFhJoZuNNthNBKlmMlKYMYTVtA == 1 && ptr->BsIsfLLtygZMbUfpINbgotYPqqrD == 2 && ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr != IntPtr.Zero && ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr != this.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA)
					{
						return ptr->BFVBPCueQGQmsYFFFVASZXEuUFWr;
					}
					num3++;
				}
				intPtr = IntPtr.Zero;
			}
		}
		catch
		{
			intPtr = IntPtr.Zero;
		}
		finally
		{
			if (nxPACtGcQhJkOVdOUKcKydScAatjb != null)
			{
				nxPACtGcQhJkOVdOUKcKydScAatjb.Dispose();
			}
		}
		return intPtr;
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00005790 File Offset: 0x00003990
	private void DgyIvbucXBKkRgQZaYWobAKfXQqd(IntPtr A_1)
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		this.bHhQGaPKYRxaiMBOXitCbzbJJIze();
		if (A_1 != IntPtr.Zero && A_1 != this.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA)
		{
			this.VdeHoBDtZipciaLzgAGYQXhlczppA = A_1;
		}
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x000057C8 File Offset: 0x000039C8
	private void gugszXGsGEvkniMusKAedmownthf()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		this.bHhQGaPKYRxaiMBOXitCbzbJJIze();
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x00022BC8 File Offset: 0x00020DC8
	private void bHhQGaPKYRxaiMBOXitCbzbJJIze()
	{
		eJLbozSUjecfeEeeEwSjQuOTaORT.DAhBYEyOmFkGzNWtiGoLElFCMvlp dahBYEyOmFkGzNWtiGoLElFCMvlp = new eJLbozSUjecfeEeeEwSjQuOTaORT.DAhBYEyOmFkGzNWtiGoLElFCMvlp();
		dahBYEyOmFkGzNWtiGoLElFCMvlp.baQQfoFeDWHwLVRgGsoljqIAnaiC = this;
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			dahBYEyOmFkGzNWtiGoLElFCMvlp.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
			this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(dahBYEyOmFkGzNWtiGoLElFCMvlp.ejykdWxtpVFFDxExllPKeJpJfiLj), true);
			if (dahBYEyOmFkGzNWtiGoLElFCMvlp.RgWBEDnjUsDJMcGazPZQDCgKunFA)
			{
				Logger.LogError("Failed to register keyboard.", true);
				this.njomCBMcEEljPfnRjWDeJsUCfjkX = false;
				this.UUwyasApnacbPSWfrWNWgkgezDMF.ivrkdtcXThMHIgCHbatqmqkEjqrE(false);
				return;
			}
		}
		if (!this.njomCBMcEEljPfnRjWDeJsUCfjkX)
		{
			this.njomCBMcEEljPfnRjWDeJsUCfjkX = true;
			this.UUwyasApnacbPSWfrWNWgkgezDMF.ivrkdtcXThMHIgCHbatqmqkEjqrE(true);
		}
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x000057D9 File Offset: 0x000039D9
	private void cWwOFEMijbWTjCKvYrgGCNfJMmBh()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			this.uUkltRBerWaiRbnNujncxISleIdHb();
		}
		this.njomCBMcEEljPfnRjWDeJsUCfjkX = false;
		this.UUwyasApnacbPSWfrWNWgkgezDMF.ivrkdtcXThMHIgCHbatqmqkEjqrE(false);
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x00022C48 File Offset: 0x00020E48
	private void uUkltRBerWaiRbnNujncxISleIdHb()
	{
		if (!this.ndhSIGtTLIdXWuiCguWboAnYdioGA || this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		IntPtr intPtr2;
		if (this.YzkvHLofUTApvbOXOOCYXkExcyvH)
		{
			uint num;
			eJLbozSUjecfeEeeEwSjQuOTaORT.wqUUfuVsSiFYnxKinqnqAUkbpLkK(this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, out num);
			IntPtr intPtr;
			if (this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Keyboard, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out intPtr))
			{
				this.VdeHoBDtZipciaLzgAGYQXhlczppA = intPtr;
			}
			intPtr2 = this.VdeHoBDtZipciaLzgAGYQXhlczppA;
		}
		else
		{
			intPtr2 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.CVRRqZjKLPohIzNJwImCGKQvUmKOA();
		}
		if (intPtr2 != IntPtr.Zero)
		{
			bool flag = false;
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)6, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink, intPtr2);
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				Logger.LogError("Failed to unregister keyboard.", true);
				return;
			}
		}
		else if (this.njomCBMcEEljPfnRjWDeJsUCfjkX)
		{
			eJLbozSUjecfeEeeEwSjQuOTaORT.hMHDjLfRhREeaHhjsQzktBAlooxdA hMHDjLfRhREeaHhjsQzktBAlooxdA = new eJLbozSUjecfeEeeEwSjQuOTaORT.hMHDjLfRhREeaHhjsQzktBAlooxdA();
			hMHDjLfRhREeaHhjsQzktBAlooxdA.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
			this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(hMHDjLfRhREeaHhjsQzktBAlooxdA.NbVJHFmKSCyyudGuxLGusqscDNCaA), true);
			if (hMHDjLfRhREeaHhjsQzktBAlooxdA.RgWBEDnjUsDJMcGazPZQDCgKunFA)
			{
				Logger.LogError("Failed to unregister keyboard.", true);
				return;
			}
		}
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x000057FC File Offset: 0x000039FC
	private void ZbkRbmdHZKLzXazBRdKZmbMBBNlf()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl == CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
			{
				this.RMBcdragQHuanGwvixTAbGDmxQCn();
			}
			this.TUDfabxRBYrixyaWaYcmknSHfSHU();
			if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
			{
				this.cWwOFEMijbWTjCKvYrgGCNfJMmBh();
				return;
			}
		}
		else if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			this.RMBcdragQHuanGwvixTAbGDmxQCn();
		}
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00022D28 File Offset: 0x00020F28
	private void ltPQxObqzerNFYgDCXTFJjCXHUgHA()
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.ftrGWfruesEGZIjuXoJWsmIrCzNeA += new Action<vUzspoGhfzaRwDSrwJgxxpDhaljD, double>(this.ITMHogcIbRusgOhPjQstGqriFsac);
		}
		if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqZKAONjxtNWZUfjdqgYDajfjFAX += new Action<BSLiCifORfpYBZptsBGOvNTxmajK, double>(this.WyJFJDwSSBDZlHCUHcccNvPBbJVZ);
		}
		if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.EIbJDtDmWiMhlTmDTClsHwTLEEey += new Action<wbzlWaTomwCgyateiddkdaspFWIt, double>(this.mknKGACCJKEwgYcJciTMcWmKzANpA);
		}
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ || this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo || this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.lAYbYcekpOPjgjepPKpthFCkyNSD += new Action<IntPtr>(this.csIsWZmxomiZGUpPuJVRiEhdrsoy);
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.qXSRwpUhhUGSogTGcbEHsYqdpOrL += new Action(this.fDmhnBBMzRDMLVDBdaCRSLjBedMCb);
		}
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x00022DBC File Offset: 0x00020FBC
	private void ERcftGZJJPCOTJtDseAPOafTlZYN()
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.ftrGWfruesEGZIjuXoJWsmIrCzNeA -= new Action<vUzspoGhfzaRwDSrwJgxxpDhaljD, double>(this.ITMHogcIbRusgOhPjQstGqriFsac);
		}
		if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqZKAONjxtNWZUfjdqgYDajfjFAX -= new Action<BSLiCifORfpYBZptsBGOvNTxmajK, double>(this.WyJFJDwSSBDZlHCUHcccNvPBbJVZ);
		}
		if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.EIbJDtDmWiMhlTmDTClsHwTLEEey -= new Action<wbzlWaTomwCgyateiddkdaspFWIt, double>(this.mknKGACCJKEwgYcJciTMcWmKzANpA);
		}
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ || this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo || this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.lAYbYcekpOPjgjepPKpthFCkyNSD -= new Action<IntPtr>(this.csIsWZmxomiZGUpPuJVRiEhdrsoy);
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.qXSRwpUhhUGSogTGcbEHsYqdpOrL -= new Action(this.fDmhnBBMzRDMLVDBdaCRSLjBedMCb);
		}
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x00022E50 File Offset: 0x00021050
	private void iGDPIUDZtfpHnEBCDZIEtdtViHlR(ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA A_1)
	{
		eJLbozSUjecfeEeeEwSjQuOTaORT.EKyDHWqayGyXZAdJArOYAkbeSGxO ekyDHWqayGyXZAdJArOYAkbeSGxO = new eJLbozSUjecfeEeeEwSjQuOTaORT.EKyDHWqayGyXZAdJArOYAkbeSGxO();
		ekyDHWqayGyXZAdJArOYAkbeSGxO.baQQfoFeDWHwLVRgGsoljqIAnaiC = this;
		ekyDHWqayGyXZAdJArOYAkbeSGxO.ePirtxdwoaTDmirZVyQuYUpbFkrE = A_1;
		ekyDHWqayGyXZAdJArOYAkbeSGxO.RgWBEDnjUsDJMcGazPZQDCgKunFA = false;
		this.wZQwopEKtNOfehkHfcFAAyUJvjyAA(new Action(ekyDHWqayGyXZAdJArOYAkbeSGxO.qVobBjctXSiMbHLBQleZJiKwbaBn), true);
		if (ekyDHWqayGyXZAdJArOYAkbeSGxO.RgWBEDnjUsDJMcGazPZQDCgKunFA)
		{
			throw new Exception("Error creating message window.");
		}
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x00022EA0 File Offset: 0x000210A0
	private static ZMKdFKHBBDFVdqwGNIEshZzXTVKHA dipyBnCRalAJMqxCHUdZrqQMnqXU(ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA A_0)
	{
		ZMKdFKHBBDFVdqwGNIEshZzXTVKHA zmkdFKHBBDFVdqwGNIEshZzXTVKHA = new ZMKdFKHBBDFVdqwGNIEshZzXTVKHA("RewiredMesssageWindow", true, A_0);
		if (zmkdFKHBBDFVdqwGNIEshZzXTVKHA.HLiXAwJEIBYOGPMBpGibhSBXbvLuA == IntPtr.Zero)
		{
			zmkdFKHBBDFVdqwGNIEshZzXTVKHA.Dispose();
			return null;
		}
		return zmkdFKHBBDFVdqwGNIEshZzXTVKHA;
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x00022ED8 File Offset: 0x000210D8
	private void AyIHoXJznFThKvlbIcSWRFwmCMLdA()
	{
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		DRMyjnPJlUbUgOjiMNCaFBmiaiwX.FawREQQHeBgfMkLmZBzCTsBvUlss();
		DRMyjnPJlUbUgOjiMNCaFBmiaiwX.IkQekZoGCLvyuPdvUcrCghejkHIZA(new ForwardRawInputEventsToUnityDelegate(UnityTools.externalTools.WindowsStandalone_ForwardRawInput));
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			this.ZkAWfuaJYwTHQxOXDtTzCKBReyuB();
		}
		if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo || this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			this.yARAQJWaAcJwyzdeOzpoqhJuYIpy = new nxPACtGcQhJkOVdOUKcKydScAatjb(BRHpHsVHfIOVKxeRUlhBDxsaZKMe.GEMzPPYFeXEHigrohdQnflLEADyjb, 100);
			if (this.YzkvHLofUTApvbOXOOCYXkExcyvH)
			{
				this.cPFFewFlYDmLXhIcpwlDbasPTHeO = 1;
			}
			else
			{
				if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
				{
					this.VlqVdVtCkAHRcqhPfUybEguRiZCe();
				}
				if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
				{
					this.gugszXGsGEvkniMusKAedmownthf();
				}
			}
		}
		this.TIuBdNtxYodRVUuUbHuUcGvjdljv = DRMyjnPJlUbUgOjiMNCaFBmiaiwX.moZBhwJRmNdVNlqqHylNRnKfWdxbA();
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00022F74 File Offset: 0x00021174
	private void hkYbBAmsDuHnHYqYnGxnCnjxKPJB()
	{
		if (!this.YzkvHLofUTApvbOXOOCYXkExcyvH)
		{
			return;
		}
		if (this.lKohAbDUhCRiXGZNEijGukglXrnl != CqcKfjodijJrUVaiebfBybUMWTIc.SharpDX)
		{
			return;
		}
		if (this.cPFFewFlYDmLXhIcpwlDbasPTHeO > 0)
		{
			this.cPFFewFlYDmLXhIcpwlDbasPTHeO--;
			return;
		}
		uint num;
		eJLbozSUjecfeEeeEwSjQuOTaORT.wqUUfuVsSiFYnxKinqnqAUkbpLkK(this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, out num);
		if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			IntPtr intPtr;
			this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Mouse, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out intPtr);
			this.suPEFfewusqMNmMadenODDSWZLsSA(intPtr);
		}
		if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			IntPtr intPtr2;
			this.odHuxDVsXKFOiHFouQEhaCljQzBe(ControllerType.Keyboard, this.yARAQJWaAcJwyzdeOzpoqhJuYIpy, num, out intPtr2);
			this.DgyIvbucXBKkRgQZaYWobAKfXQqd(intPtr2);
		}
		this.cPFFewFlYDmLXhIcpwlDbasPTHeO = -1;
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00005837 File Offset: 0x00003A37
	private void AievsWkdryIwEcZZAaAiWyoBFUKs(bool A_1)
	{
		if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			this.VlqVdVtCkAHRcqhPfUybEguRiZCe();
		}
		if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
		{
			this.bHhQGaPKYRxaiMBOXitCbzbJJIze();
		}
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00005855 File Offset: 0x00003A55
	private void ZHxStfhfThLzwRstGUREUQeubwbDA(bool A_1)
	{
		this.sOFHnLiympOLENMuHmzeTfNfePoS = A_1;
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x0000585E File Offset: 0x00003A5E
	private void eaHyULMeaffDXOTVqnhqnuxrTGrG(bool A_1)
	{
		this.tcEizyfTCmLkbasnSIhhoUspgEaU = A_1;
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x00005867 File Offset: 0x00003A67
	private void OZdUlbIOIRLJfUBCsOBdcIySjhlp(FullScreenMode A_1)
	{
		if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
		{
			this.HPPNTOQkYLTdgyaUmIvNgCDwqLMO();
		}
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x00005877 File Offset: 0x00003A77
	private void ZYrxfEUZwVnTviToFAMFFMksaRyV(IntPtr A_1)
	{
		if (!this.YzkvHLofUTApvbOXOOCYXkExcyvH)
		{
			if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo)
			{
				this.VlqVdVtCkAHRcqhPfUybEguRiZCe();
			}
			if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA)
			{
				this.gugszXGsGEvkniMusKAedmownthf();
			}
		}
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0000589D File Offset: 0x00003A9D
	private IntPtr ESFcxnwoyMmMvvBvqJTFZUhMoaxu(IntPtr A_1, uint A_2, IntPtr A_3, IntPtr A_4)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return IntPtr.Zero;
		}
		if (this.TIuBdNtxYodRVUuUbHuUcGvjdljv != null)
		{
			this.TIuBdNtxYodRVUuUbHuUcGvjdljv(A_1, A_2, A_3, A_4);
		}
		return IntPtr.Zero;
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x000058CB File Offset: 0x00003ACB
	private void wZQwopEKtNOfehkHfcFAAyUJvjyAA(Action A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		A_1.Invoke();
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x00023000 File Offset: 0x00021200
	private void ITMHogcIbRusgOhPjQstGqriFsac(vUzspoGhfzaRwDSrwJgxxpDhaljD A_1, double A_2)
	{
		try
		{
			tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = this.zOclovKadhOmKgOeJrWTttAGuqbH(TWmGTENBRsPJpPGGgCVZkiEvzIqT.RawInput, A_1.GxGoTcruYpNTnHAnldDgcedNguivA);
			if (tVSaMDynmJvIIodDFfUwdLkXbzqo != null)
			{
				tVSaMDynmJvIIodDFfUwdLkXbzqo.CwNzGKiwukgOrPrCcBDTwrHkfBDu(A_1.EwDuFkfVOuURtNVWGOLWZWeVJXQg, A_1.moMDVoRVOLbjyXgyKaFXBxCYVhIh, A_1.ZsdBUlOfQXivIHVYWEnGKnsjevCO, A_1.ydzpriziaDiFQAxdCiVVqkWaBBnjA, A_2);
			}
		}
		catch
		{
		}
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x00023058 File Offset: 0x00021258
	private void rYNJmwpxyfGvCWWJQofvsKWjJBzS(yWNAzHcndhWcjByRevLlupYQHCfFA A_1)
	{
		try
		{
			tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = this.zOclovKadhOmKgOeJrWTttAGuqbH(TWmGTENBRsPJpPGGgCVZkiEvzIqT.RawInput, A_1.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA);
			if (tVSaMDynmJvIIodDFfUwdLkXbzqo != null)
			{
				tVSaMDynmJvIIodDFfUwdLkXbzqo.CwNzGKiwukgOrPrCcBDTwrHkfBDu(A_1.NRjJFrkGlEDXiaOItmYBjqIVTONH, A_1.hVugmLQpiyRtOUYqTETElfbplUKN, A_1.QPLfLvhXZNVwTOmvJBjDIwGpvXEt, A_1.JqkCCtlnTMMeHFgWaTvhQbofEHbq, A_1.fxiNCQSNLTvMXAnhHpTPzBbybAUu);
			}
		}
		catch
		{
		}
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x000058D7 File Offset: 0x00003AD7
	private void WyJFJDwSSBDZlHCUHcccNvPBbJVZ(BSLiCifORfpYBZptsBGOvNTxmajK A_1, double A_2)
	{
		this.luBIofGjYKdVnQRhpPQgeQdglARh.GHpuuGISMHESeUDEkjgsCqmQSWwHA(ref A_1);
		this.ehZpHTgGbhVlXalIOMRgwUNgPAuh(this.luBIofGjYKdVnQRhpPQgeQdglARh, A_2);
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x000230B4 File Offset: 0x000212B4
	private void ehZpHTgGbhVlXalIOMRgwUNgPAuh(rPDDfZEXeEvRLKSqHIHdTafsYFpcA A_1, double A_2)
	{
		try
		{
			this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ.tXsZHajUCQutjPkcjovksHiejjwU(A_1);
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x000058F3 File Offset: 0x00003AF3
	private void mknKGACCJKEwgYcJciTMcWmKzANpA(wbzlWaTomwCgyateiddkdaspFWIt A_1, double A_2)
	{
		this.qwwLzUrABVNYJvtfZeWtXwVGLbVW.GHpuuGISMHESeUDEkjgsCqmQSWwHA(ref A_1);
		this.pvAJxjNTdyrmTSWkRfKCGHWskaPI(this.qwwLzUrABVNYJvtfZeWtXwVGLbVW, A_2);
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x000230E4 File Offset: 0x000212E4
	private void pvAJxjNTdyrmTSWkRfKCGHWskaPI(CKZCiIFuQIXofbNLmpgaxQOfMZtCb A_1, double A_2)
	{
		try
		{
			this.UUwyasApnacbPSWfrWNWgkgezDMF.tXsZHajUCQutjPkcjovksHiejjwU(A_1);
		}
		catch
		{
		}
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x0000590F File Offset: 0x00003B0F
	private void csIsWZmxomiZGUpPuJVRiEhdrsoy(IntPtr A_1)
	{
		this.lXdcmUUEkelyjmdYnQGZAjrAdyCcA = true;
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x0000590F File Offset: 0x00003B0F
	private void fDmhnBBMzRDMLVDBdaCRSLjBedMCb()
	{
		this.lXdcmUUEkelyjmdYnQGZAjrAdyCcA = true;
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x00005918 File Offset: 0x00003B18
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x00023114 File Offset: 0x00021314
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

	// Token: 0x06000628 RID: 1576 RVA: 0x00023144 File Offset: 0x00021344
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.ERcftGZJJPCOTJtDseAPOafTlZYN();
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.qePFUcyJKoPiCZeCCbetoeohVQJg = null;
		ReInput.ApplicationIsFullScreenChangedEvent -= new Action<bool>(this.AievsWkdryIwEcZZAaAiWyoBFUKs);
		ReInput.ApplicationFullScreenModeChangedEvent -= new Action<FullScreenMode>(this.OZdUlbIOIRLJfUBCsOBdcIySjhlp);
		ReInput.ApplicationFocusChangedEvent -= new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		ReInput.ApplicationPauseChangedEvent -= new Action<bool>(this.eaHyULMeaffDXOTVqnhqnuxrTGrG);
		object obj = this.zTHJHucLGfkXNvJbWrpECOwgaIFCA;
		lock (obj)
		{
			if (A_1 && this.TMPacopRPvzTkyQfhbffOcmnHToI != null)
			{
				for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
				{
					if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i] != null)
					{
						this.TMPacopRPvzTkyQfhbffOcmnHToI[i].Unacquire();
						this.TMPacopRPvzTkyQfhbffOcmnHToI[i].Dispose();
					}
				}
			}
			this.ZbkRbmdHZKLzXazBRdKZmbMBBNlf();
			if (this.PKlTOyUSSReFroOdNvPXQaHIRszO != null)
			{
				this.PKlTOyUSSReFroOdNvPXQaHIRszO.Dispose();
				this.PKlTOyUSSReFroOdNvPXQaHIRszO = null;
			}
			if (this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo && this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ != null)
			{
				this.zNIbDQurwKQFnZqzuCmsOBwsrWlQ.Dispose();
			}
			if (this.ndhSIGtTLIdXWuiCguWboAnYdioGA && this.UUwyasApnacbPSWfrWNWgkgezDMF != null)
			{
				this.UUwyasApnacbPSWfrWNWgkgezDMF.Dispose();
			}
			DRMyjnPJlUbUgOjiMNCaFBmiaiwX.GrwGosUQDXkAAFogxIRNahwqTVnCA();
		}
		if (this.yARAQJWaAcJwyzdeOzpoqhJuYIpy != null)
		{
			this.yARAQJWaAcJwyzdeOzpoqhJuYIpy.Dispose();
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x00023298 File Offset: 0x00021498
	public unsafe static bool bsViXCQDtPrlniDmkgZadgyuwBffA(EgRWeCVasRpTcTvRwTtBvdQeSdyN A_0, out int A_1)
	{
		A_1 = 0;
		uint num = 0U;
		aPTFhcKXsMugbpYfeQRRuaRnxIuN.GwmWsJyeJhrdDHNrYMNbMKpQWHMs(IntPtr.Zero, ref num, (uint)Marshal.SizeOf(typeof(CAwdMwtCthcKjXmEmlLjcJodQBjy)));
		if (num == 0U)
		{
			return false;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		CAwdMwtCthcKjXmEmlLjcJodQBjy* ptr;
		int num5;
		checked
		{
			ptr = stackalloc CAwdMwtCthcKjXmEmlLjcJodQBjy[unchecked((UIntPtr)num) * (UIntPtr)sizeof(CAwdMwtCthcKjXmEmlLjcJodQBjy)];
			aPTFhcKXsMugbpYfeQRRuaRnxIuN.GwmWsJyeJhrdDHNrYMNbMKpQWHMs((IntPtr)((void*)ptr), ref num, (uint)Marshal.SizeOf(typeof(CAwdMwtCthcKjXmEmlLjcJodQBjy)));
			num5 = 0;
		}
		while ((long)num5 < (long)((ulong)num))
		{
			IntPtr gxGoTcruYpNTnHAnldDgcedNguivA = ptr[num5].GxGoTcruYpNTnHAnldDgcedNguivA;
			int num6 = 0;
			nHRCTryDxeEECDZHObRlyyeetwXF.wCdMyBvgOfffZabbdEkPuJQvapYE(gxGoTcruYpNTnHAnldDgcedNguivA, empOJMBJYuhnKfpixhymctZPvFIp.DeviceInfo, IntPtr.Zero, ref num6);
			if (num6 == 0)
			{
				num4++;
			}
			else
			{
				num3++;
				byte* ptr2 = stackalloc byte[(UIntPtr)num6];
				*(int*)ptr2 = num6;
				if (nHRCTryDxeEECDZHObRlyyeetwXF.wCdMyBvgOfffZabbdEkPuJQvapYE(gxGoTcruYpNTnHAnldDgcedNguivA, empOJMBJYuhnKfpixhymctZPvFIp.DeviceInfo, (IntPtr)((void*)ptr2), ref num6) >= 0 && ((wYZNdpyFQowFShOlxivBQRDzAdbC*)ptr2)->OZZapMhlhfJRtEcokvdNbCQiScWH == A_0)
				{
					num2++;
				}
			}
			num5++;
		}
		if (num4 > 0 && num3 == 0)
		{
			return false;
		}
		A_1 = num2;
		return true;
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x0000595D File Offset: 0x00003B5D
	[CompilerGenerated]
	private bool ccHTYOzgJOWnMSCACctfeeoOoWLP()
	{
		return !this.sOFHnLiympOLENMuHmzeTfNfePoS || this.tcEizyfTCmLkbasnSIhhoUspgEaU;
	}

	// Token: 0x04000730 RID: 1840
	private const float dhiTujNzWDvwCXRAztzpBAnuPVxi = 0.25f;

	// Token: 0x04000731 RID: 1841
	private const float HpPpqUraNcmOpsRJqWpGHczaikCW = 1f;

	// Token: 0x04000732 RID: 1842
	private List<tVSaMDynmJvIIodDFfUwdLkXbzqo> TMPacopRPvzTkyQfhbffOcmnHToI;

	// Token: 0x04000733 RID: 1843
	private List<tVSaMDynmJvIIodDFfUwdLkXbzqo> mPyVZvHymTopHyyjQTmiYbDlxlBu;

	// Token: 0x04000734 RID: 1844
	private ReadOnlyCollection<tVSaMDynmJvIIodDFfUwdLkXbzqo> oBqoTyVaflLVfWQOKHnvKAAfBnzbA;

	// Token: 0x04000735 RID: 1845
	private XlDbIWgUXgqDRSuHQDpnIuRGdOpqA zNIbDQurwKQFnZqzuCmsOBwsrWlQ;

	// Token: 0x04000736 RID: 1846
	private VQvGcBjDSdVWoktUIprMVbQYkYRI UUwyasApnacbPSWfrWNWgkgezDMF;

	// Token: 0x04000737 RID: 1847
	private ConfigVars XoKiUyOJrYMrSRlwqdtsqzfETmmv;

	// Token: 0x04000738 RID: 1848
	private pdZbsYKWMsxxUIWtRSmSPbWHFntHA aRiTpHxBTgqXBIXpCOVsrKllNmhW;

	// Token: 0x04000739 RID: 1849
	private UpdateLoopSetting RDDGsKhPGRxSGrzskkdSrcDyivNJA;

	// Token: 0x0400073A RID: 1850
	private readonly bool YzkvHLofUTApvbOXOOCYXkExcyvH;

	// Token: 0x0400073B RID: 1851
	private readonly bool kNIjfmGvmswfkWdEdwQlmPdmouSQ;

	// Token: 0x0400073C RID: 1852
	private readonly bool MlKFqEkKgdUwXvUsXNhVwNKcHpNo;

	// Token: 0x0400073D RID: 1853
	private readonly bool ndhSIGtTLIdXWuiCguWboAnYdioGA;

	// Token: 0x0400073E RID: 1854
	private readonly bool sDAKJEhaaNTRejznDHadanHJFIti;

	// Token: 0x0400073F RID: 1855
	private bool BLeDeMtnjpQIgEACNrMMsBDyUCuo;

	// Token: 0x04000740 RID: 1856
	private bool njomCBMcEEljPfnRjWDeJsUCfjkX;

	// Token: 0x04000741 RID: 1857
	private bool nMFcpZtCejAuefCbEfCfEztZlnJdb;

	// Token: 0x04000742 RID: 1858
	private bool lXdcmUUEkelyjmdYnQGZAjrAdyCcA;

	// Token: 0x04000743 RID: 1859
	private int SxabZfvXxZDIppcFZRMIrhKYHNTq;

	// Token: 0x04000744 RID: 1860
	private readonly object zTHJHucLGfkXNvJbWrpECOwgaIFCA = new object();

	// Token: 0x04000745 RID: 1861
	private readonly CqcKfjodijJrUVaiebfBybUMWTIc lKohAbDUhCRiXGZNEijGukglXrnl;

	// Token: 0x04000746 RID: 1862
	private int cPFFewFlYDmLXhIcpwlDbasPTHeO = -1;

	// Token: 0x04000747 RID: 1863
	private bool sOFHnLiympOLENMuHmzeTfNfePoS;

	// Token: 0x04000748 RID: 1864
	private bool tcEizyfTCmLkbasnSIhhoUspgEaU;

	// Token: 0x04000749 RID: 1865
	private nxPACtGcQhJkOVdOUKcKydScAatjb yARAQJWaAcJwyzdeOzpoqhJuYIpy;

	// Token: 0x0400074A RID: 1866
	private IntPtr HowNQclrKBeFGAqDLqWRPCUyNFpcA;

	// Token: 0x0400074B RID: 1867
	private IntPtr VdeHoBDtZipciaLzgAGYQXhlczppA;

	// Token: 0x0400074C RID: 1868
	private ValueWatcher<IntPtr> NlOOStJrexRJoibBKNHhwhVXRZMP;

	// Token: 0x0400074D RID: 1869
	private ValueWatcher[] heEFtkbQoiWSXDCvGQUzoGvaNklX;

	// Token: 0x0400074E RID: 1870
	private double tNEKAAZILPcrrfPTPigFZnOpCenN;

	// Token: 0x0400074F RID: 1871
	private ZMKdFKHBBDFVdqwGNIEshZzXTVKHA PKlTOyUSSReFroOdNvPXQaHIRszO;

	// Token: 0x04000750 RID: 1872
	private ABkXHCeoYzTHfvCJYCNlaOaYldjcb TIuBdNtxYodRVUuUbHuUcGvjdljv;

	// Token: 0x04000751 RID: 1873
	private static ueweWnhGxOpDrBjDzjIpdDZUlbDn.WRMnQVLrSjmBgrvrgguNHiXwOGqA ryzzCeKPmxZkyhqerjjBsIXrgtHG;

	// Token: 0x04000752 RID: 1874
	private ueweWnhGxOpDrBjDzjIpdDZUlbDn.anLgYFBxrjUOqfENEnBGiQEpfYcbA DTapRWBJBlInbXUXkNFslVSILiFJ;

	// Token: 0x04000753 RID: 1875
	private NativeBuffer qhgIZLKOwXuADZffnBsTIpDYrfZD;

	// Token: 0x04000754 RID: 1876
	private static GUIText KNDGNGuJXqfHnFtqImgOSTRdhraM;

	// Token: 0x04000755 RID: 1877
	private static eJLbozSUjecfeEeeEwSjQuOTaORT.NLrthNMDVpKWGeHdwtOepnqQIiVJ[] uOJwKVTndLYcYhNTKuFmWdcZSlCo = new eJLbozSUjecfeEeeEwSjQuOTaORT.NLrthNMDVpKWGeHdwtOepnqQIiVJ[]
	{
		new eJLbozSUjecfeEeeEwSjQuOTaORT.NLrthNMDVpKWGeHdwtOepnqQIiVJ(1, 4),
		new eJLbozSUjecfeEeeEwSjQuOTaORT.NLrthNMDVpKWGeHdwtOepnqQIiVJ(1, 5),
		new eJLbozSUjecfeEeeEwSjQuOTaORT.NLrthNMDVpKWGeHdwtOepnqQIiVJ(1, 8),
		new eJLbozSUjecfeEeeEwSjQuOTaORT.NLrthNMDVpKWGeHdwtOepnqQIiVJ(12, 1)
	};

	// Token: 0x04000756 RID: 1878
	private readonly rPDDfZEXeEvRLKSqHIHdTafsYFpcA luBIofGjYKdVnQRhpPQgeQdglARh = new rPDDfZEXeEvRLKSqHIHdTafsYFpcA();

	// Token: 0x04000757 RID: 1879
	private readonly CKZCiIFuQIXofbNLmpgaxQOfMZtCb qwwLzUrABVNYJvtfZeWtXwVGLbVW = new CKZCiIFuQIXofbNLmpgaxQOfMZtCb();

	// Token: 0x04000758 RID: 1880
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x020000B5 RID: 181
	private class NLrthNMDVpKWGeHdwtOepnqQIiVJ
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x0000596F File Offset: 0x00003B6F
		public NLrthNMDVpKWGeHdwtOepnqQIiVJ(ushort A_1, ushort A_2)
		{
			this.WITadWeIoLAguhKNTBrEvzYoeZrCb = A_1;
			this.LWEWoJapGmDOSEJtbNHsUevetFojA = A_2;
		}

		// Token: 0x04000759 RID: 1881
		public ushort WITadWeIoLAguhKNTBrEvzYoeZrCb;

		// Token: 0x0400075A RID: 1882
		public ushort LWEWoJapGmDOSEJtbNHsUevetFojA;
	}

	// Token: 0x020000B6 RID: 182
	internal class liCzjDwbnniOKdiSQJVEBpjcwmPY : IDisposable, EnPlZuNUbWGypVMlrTwSxQkgKoxI
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x0002338C File Offset: 0x0002158C
		public static eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY soDMfaDbLPOxwGrhVmWPidMqDbzR(IntPtr A_0, string A_1)
		{
			return new eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY(A_0, A_1, A_1, "", "", 0, 0, false, "");
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000233B4 File Offset: 0x000215B4
		public liCzjDwbnniOKdiSQJVEBpjcwmPY(IntPtr A_1, string A_2, string A_3, string A_4, string A_5, int A_6, int A_7, bool A_8, string A_9)
		{
			this.gHhfrWOjDsSDgKrQUpChCqllVSfw = A_1;
			try
			{
				this.hGqWdViqwTwgZUqImcyNFXktCTecA = A_2;
				this.buIwQOmPazojdQAkMyNzNObGLTGd = MYFnQmfMcmbWWRjcEvOsFLxSBBES.nryAWYHZxTRsZaZSypEzOxDZurRLA(A_2);
				this.FRCpHbArLjGMOEobbQQhkjXejRgl = A_3;
				this.vORXmOWSdcecLKdnEvLRPiaUlRnh = StringTools.SanitizeDeviceString(A_4);
				this.HiLPOrFBacKqpirmWFXOVSNolyAh = StringTools.SanitizeDeviceString(A_5);
				this.faJcBuLlTSUIuGdByIeTkzgkisFcA = A_6;
				this.uUaJvjgAQwAVgMtJHbJknpIDFTOZ = A_7;
				this.dTTstTcqMprpcGaJPBGjVYgShjSm = A_8;
				this.XwkoinFyDRZlwqWBOzYRpfeLlzCg = StringTools.SanitizeDeviceString(A_9);
				if (!this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
				{
					this.lXUobpgIqEbhbHvaxQLFwXANtXCqA = true;
					this.FYfYSLloCiJoGmSionWiPARNOocK = A_1;
					this.nTzzRqZMhkPXTeBcIGJluuiKCvEW = true;
				}
				IntPtr fyfYSLloCiJoGmSionWiPARNOocK = this.FYfYSLloCiJoGmSionWiPARNOocK;
				this.zNJiilyXNQPubHCldZqKFcLUcxJeA = aOHWZfdKkImSiOoDYWsieVbLXKZd.opmPNNJIcdCKKxFJhCpWhKKeiIqdb(fyfYSLloCiJoGmSionWiPARNOocK);
				this.UIaZYjUIuqvMaAdJQBjlPiPhwgnD = aOHWZfdKkImSiOoDYWsieVbLXKZd.uVASELTFUyAnAMrqxqQLLwuJjuOL(fyfYSLloCiJoGmSionWiPARNOocK);
				this.WWGRguiLYpPIEDiDahDuGkRoqlPaA = aOHWZfdKkImSiOoDYWsieVbLXKZd.opmPNNJIcdCKKxFJhCpWhKKeiIqdb(fyfYSLloCiJoGmSionWiPARNOocK);
				this.IhaxbpTRaOOGiwxFhLKoZEQtbaIP = aOHWZfdKkImSiOoDYWsieVbLXKZd.WNvjAgtCIDeLRAfQuIkRriFaBLwYA(fyfYSLloCiJoGmSionWiPARNOocK, 0, this.WWGRguiLYpPIEDiDahDuGkRoqlPaA.vbzoappfMZOlALzndMLzlOkOTbHh);
				this.WukzROWAgTJLMogeNsEhXdWGVHfD = aOHWZfdKkImSiOoDYWsieVbLXKZd.bVCuwZkqYDpPbkgoJxsnkgJSCeqq(fyfYSLloCiJoGmSionWiPARNOocK, 0, this.WWGRguiLYpPIEDiDahDuGkRoqlPaA.lixGLXDdibywzhbSrrJTIxJEnFbJA);
				hBNjNdblXouSSgFGsShkwfXSYsvqA uiaZYjUIuqvMaAdJQBjlPiPhwgnD = this.UIaZYjUIuqvMaAdJQBjlPiPhwgnD;
				LChGMgfgSadyxtMUKidDJJrTsmSmA wwgrguiLYpPIEDiDahDuGkRoqlPaA = this.WWGRguiLYpPIEDiDahDuGkRoqlPaA;
				yYBAnXCKebsyvEbAbZUWmKLvlfZeB[] ihaxbpTRaOOGiwxFhLKoZEQtbaIP = this.IhaxbpTRaOOGiwxFhLKoZEQtbaIP;
				NLRHmowrBqwrKyogroLJQleAGaaZ[] wukzROWAgTJLMogeNsEhXdWGVHfD = this.WukzROWAgTJLMogeNsEhXdWGVHfD;
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Error querying HID device \"{0}\" at location {1}.\nException Message: {2}\nStack Trace: {3}", new object[] { A_2, this.FYfYSLloCiJoGmSionWiPARNOocK, ex.Message, ex.StackTrace }), ex);
			}
			finally
			{
				try
				{
					this.YUBjLtgjnYkcWsCAIErnvTgEbhCY();
				}
				catch
				{
				}
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600062F RID: 1583 RVA: 0x0002355C File Offset: 0x0002175C
		// (remove) Token: 0x06000630 RID: 1584 RVA: 0x00023594 File Offset: 0x00021794
		public event FzUIFjPrGIOKhZFRrcnUzRyEquVw wiUTVgXOgYlogQFGkHRrAZnzeHmY;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000631 RID: 1585 RVA: 0x000235CC File Offset: 0x000217CC
		// (remove) Token: 0x06000632 RID: 1586 RVA: 0x00023604 File Offset: 0x00021804
		public event KrkrAjaGHHORIdbcITlXqzuJrSXt GjFmblWTWTJtRZkxgZYnVqDHItVP;

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00005985 File Offset: 0x00003B85
		public IntPtr IOXdXOJmgQOCQMNjehJHqkIeHTijA
		{
			get
			{
				return this.FYfYSLloCiJoGmSionWiPARNOocK;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0000598D File Offset: 0x00003B8D
		public IntPtr gShQshZLEclDMscsAMnfqsCCXEWj
		{
			get
			{
				return IntPtr.Zero;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00005994 File Offset: 0x00003B94
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0000599C File Offset: 0x00003B9C
		public bool nTzzRqZMhkPXTeBcIGJluuiKCvEW { get; private set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x000028E8 File Offset: 0x00000AE8
		public bool kUbbKDBZgGGeBbqdLoARkBvNrJDi
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x000059A5 File Offset: 0x00003BA5
		public string bhclgWnJnKpDQluZruVGIeYKBWwH
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x000059AC File Offset: 0x00003BAC
		public LChGMgfgSadyxtMUKidDJJrTsmSmA XZfzKHaEUWDGejPVqVBtAGugtiqUA
		{
			get
			{
				return this.zNJiilyXNQPubHCldZqKFcLUcxJeA;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000059B4 File Offset: 0x00003BB4
		public hBNjNdblXouSSgFGsShkwfXSYsvqA PvKNKzNPmQdpzdLnVSKzdTxVNXlTA
		{
			get
			{
				return this.UIaZYjUIuqvMaAdJQBjlPiPhwgnD;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x000059BC File Offset: 0x00003BBC
		public string KgsvvAzMqRZFFqbgTXZycJzcYMGB
		{
			get
			{
				return this.hGqWdViqwTwgZUqImcyNFXktCTecA;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00002AC4 File Offset: 0x00000CC4
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00002987 File Offset: 0x00000B87
		public bool xfiigTjQksNisQKQlJLuBOktDMwgA
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0002363C File Offset: 0x0002183C
		public bool xLhPAMrbvBbsfkQmLymZOnDDOQQrA(bool A_1, yXonMRXmKyaJhwvafYRXFUEaJgGD A_2, bool A_3, yXonMRXmKyaJhwvafYRXFUEaJgGD A_4, reEgzrvftgFMZYOJQSOZQiXJTuAm A_5)
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				this.nTzzRqZMhkPXTeBcIGJluuiKCvEW = true;
				return true;
			}
			this.DUSbfJHMQmCLVdXmeJCWLesastaLb = A_2;
			this.QgcPVoYktOQnOeELBRISjxLDxUDQ = A_4;
			this.dPHGoHeKhmdSmFWzfvbkDUTdXpOzb = A_5;
			if (!A_1 && !A_3)
			{
				this.YUBjLtgjnYkcWsCAIErnvTgEbhCY();
				return false;
			}
			if (this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
			{
				return true;
			}
			if (A_1)
			{
				try
				{
					this.FYfYSLloCiJoGmSionWiPARNOocK = aOHWZfdKkImSiOoDYWsieVbLXKZd.FfQoJSJntSjzgYwTIrfLbKqmyyd(this.hGqWdViqwTwgZUqImcyNFXktCTecA, A_2, 2147483648U, A_5);
					if (this.FYfYSLloCiJoGmSionWiPARNOocK.ToInt32() == -1)
					{
						this.FYfYSLloCiJoGmSionWiPARNOocK = IntPtr.Zero;
						throw new Exception();
					}
				}
				catch (Exception ex)
				{
					this.nTzzRqZMhkPXTeBcIGJluuiKCvEW = false;
					throw new Exception("Error opening HID device.", ex);
				}
			}
			this.nTzzRqZMhkPXTeBcIGJluuiKCvEW = this.FYfYSLloCiJoGmSionWiPARNOocK != IntPtr.Zero;
			return this.nTzzRqZMhkPXTeBcIGJluuiKCvEW;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00023708 File Offset: 0x00021908
		public void YUBjLtgjnYkcWsCAIErnvTgEbhCY()
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				this.nTzzRqZMhkPXTeBcIGJluuiKCvEW = false;
				return;
			}
			if (!this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
			{
				return;
			}
			if (this.FYfYSLloCiJoGmSionWiPARNOocK != IntPtr.Zero)
			{
				aOHWZfdKkImSiOoDYWsieVbLXKZd.MvUhrgegibNMqGEWuSQYTKRdFHPI(this.FYfYSLloCiJoGmSionWiPARNOocK);
			}
			this.nTzzRqZMhkPXTeBcIGJluuiKCvEW = false;
			this.FYfYSLloCiJoGmSionWiPARNOocK = IntPtr.Zero;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00002989 File Offset: 0x00000B89
		public YFxDxOIAtLErHfsysFsezKXUaYJG GXiGCGCpRiqnkYPaBTGmAjPBzgur()
		{
			return null;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00002989 File Offset: 0x00000B89
		public YFxDxOIAtLErHfsysFsezKXUaYJG GXiGCGCpRiqnkYPaBTGmAjPBzgur(int A_1)
		{
			return null;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public bool GXiGCGCpRiqnkYPaBTGmAjPBzgur(YFxDxOIAtLErHfsysFsezKXUaYJG A_1, int A_2)
		{
			return false;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00023760 File Offset: 0x00021960
		public bool qlDaSUaXdpllAOyerqQyQTLWbIjmA(out byte[] A_1, int A_2, byte A_3 = 0)
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				A_1 = null;
				return false;
			}
			if (A_2 <= 0)
			{
				A_1 = new byte[0];
				return false;
			}
			A_1 = new byte[A_2];
			byte[] array = eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY.vNIWlEmiBfcDjDBhTjnhdxSzEORr(A_2);
			array[0] = A_3;
			IntPtr intPtr = IntPtr.Zero;
			bool flag = false;
			try
			{
				if (this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
				{
					intPtr = this.FYfYSLloCiJoGmSionWiPARNOocK;
				}
				else
				{
					intPtr = aOHWZfdKkImSiOoDYWsieVbLXKZd.FfQoJSJntSjzgYwTIrfLbKqmyyd(this.hGqWdViqwTwgZUqImcyNFXktCTecA, this.DUSbfJHMQmCLVdXmeJCWLesastaLb, 0U, this.dPHGoHeKhmdSmFWzfvbkDUTdXpOzb);
					if (intPtr.ToInt32() == -1)
					{
						return false;
					}
				}
				flag = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.BYZwdgSZZWnzAcwhlEuzGsdvkRtg(intPtr, array, array.Length);
				if (flag)
				{
					Array.Copy(array, 0, A_1, 0, Math.Min(A_1.Length, A_2));
				}
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Error accessing HID device '{0}'.", this.hGqWdViqwTwgZUqImcyNFXktCTecA), ex);
			}
			finally
			{
				if (!this.nTzzRqZMhkPXTeBcIGJluuiKCvEW && intPtr.ToInt32() != -1)
				{
					aOHWZfdKkImSiOoDYWsieVbLXKZd.MvUhrgegibNMqGEWuSQYTKRdFHPI(intPtr);
				}
			}
			return flag;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00023854 File Offset: 0x00021A54
		public string wTruTfNxLjSSNQtvShdKqYKqjTjw()
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				return string.Empty;
			}
			string text;
			try
			{
				byte[] array;
				if (!this.wTruTfNxLjSSNQtvShdKqYKqjTjw(out array))
				{
					text = string.Empty;
				}
				else
				{
					text = StringTools.SanitizeDeviceString(StringTools.GetNullTerminatedUnicodeString(array));
				}
			}
			catch (Exception)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000238AC File Offset: 0x00021AAC
		public unsafe bool wTruTfNxLjSSNQtvShdKqYKqjTjw(out byte[] A_1)
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				A_1 = null;
				return false;
			}
			A_1 = new byte[255];
			IntPtr intPtr = IntPtr.Zero;
			bool flag = false;
			try
			{
				if (this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
				{
					intPtr = this.FYfYSLloCiJoGmSionWiPARNOocK;
				}
				else
				{
					intPtr = aOHWZfdKkImSiOoDYWsieVbLXKZd.FfQoJSJntSjzgYwTIrfLbKqmyyd(this.hGqWdViqwTwgZUqImcyNFXktCTecA, this.DUSbfJHMQmCLVdXmeJCWLesastaLb, 0U, this.dPHGoHeKhmdSmFWzfvbkDUTdXpOzb);
					if (intPtr.ToInt32() == -1)
					{
						return false;
					}
				}
				try
				{
					byte[] array;
					void* ptr;
					if ((array = A_1) == null || array.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = (void*)(&array[0]);
					}
					flag = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.QiReHCjJXtRiuRATTWlaczUCRlDB(intPtr, (IntPtr)ptr, A_1.Length);
				}
				finally
				{
					byte[] array = null;
				}
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Error accessing HID device '{0}'.", this.hGqWdViqwTwgZUqImcyNFXktCTecA), ex);
			}
			finally
			{
				if (!this.nTzzRqZMhkPXTeBcIGJluuiKCvEW && intPtr.ToInt32() != -1)
				{
					aOHWZfdKkImSiOoDYWsieVbLXKZd.MvUhrgegibNMqGEWuSQYTKRdFHPI(intPtr);
				}
			}
			return flag;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000239A8 File Offset: 0x00021BA8
		public string qFnMLHpKdKaDHDFxXhYeqFhUHSeg()
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				return string.Empty;
			}
			byte[] array;
			this.qFnMLHpKdKaDHDFxXhYeqFhUHSeg(out array);
			return StringTools.SanitizeDeviceString(StringTools.GetNullTerminatedUnicodeString(array));
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000239D8 File Offset: 0x00021BD8
		public bool qFnMLHpKdKaDHDFxXhYeqFhUHSeg(out byte[] A_1)
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				A_1 = null;
				return false;
			}
			A_1 = new byte[255];
			IntPtr intPtr = IntPtr.Zero;
			bool flag = false;
			try
			{
				if (this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
				{
					intPtr = this.FYfYSLloCiJoGmSionWiPARNOocK;
				}
				else
				{
					intPtr = aOHWZfdKkImSiOoDYWsieVbLXKZd.FfQoJSJntSjzgYwTIrfLbKqmyyd(this.hGqWdViqwTwgZUqImcyNFXktCTecA, this.DUSbfJHMQmCLVdXmeJCWLesastaLb, 0U, this.dPHGoHeKhmdSmFWzfvbkDUTdXpOzb);
					if (intPtr.ToInt32() == -1)
					{
						return false;
					}
				}
				GCHandle gchandle = GCHandle.Alloc(A_1, 3);
				flag = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.URqKahIRrorRsdtbtfvuxpHDFxBm(intPtr, gchandle.AddrOfPinnedObject(), A_1.Length);
				GC.KeepAlive(gchandle);
				gchandle.Free();
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Error accessing HID device '{0}'.", this.hGqWdViqwTwgZUqImcyNFXktCTecA), ex);
			}
			finally
			{
				if (!this.nTzzRqZMhkPXTeBcIGJluuiKCvEW && intPtr.ToInt32() != -1)
				{
					aOHWZfdKkImSiOoDYWsieVbLXKZd.MvUhrgegibNMqGEWuSQYTKRdFHPI(intPtr);
				}
			}
			return flag;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00023AC0 File Offset: 0x00021CC0
		public string HXmnlYGrzkZnXtOoDqEinGBWfolN()
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				return string.Empty;
			}
			byte[] array;
			this.HXmnlYGrzkZnXtOoDqEinGBWfolN(out array);
			return StringTools.SanitizeDeviceString(StringTools.GetNullTerminatedUnicodeString(array));
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00023AF0 File Offset: 0x00021CF0
		public bool HXmnlYGrzkZnXtOoDqEinGBWfolN(out byte[] A_1)
		{
			if (this.lXUobpgIqEbhbHvaxQLFwXANtXCqA)
			{
				A_1 = null;
				return false;
			}
			IntPtr intPtr = IntPtr.Zero;
			bool flag = false;
			try
			{
				if (this.nTzzRqZMhkPXTeBcIGJluuiKCvEW)
				{
					intPtr = this.FYfYSLloCiJoGmSionWiPARNOocK;
				}
				else
				{
					intPtr = aOHWZfdKkImSiOoDYWsieVbLXKZd.FfQoJSJntSjzgYwTIrfLbKqmyyd(this.hGqWdViqwTwgZUqImcyNFXktCTecA, this.DUSbfJHMQmCLVdXmeJCWLesastaLb, 0U, this.dPHGoHeKhmdSmFWzfvbkDUTdXpOzb);
					if (intPtr.ToInt32() == -1)
					{
						A_1 = null;
						return false;
					}
				}
				flag = aOHWZfdKkImSiOoDYWsieVbLXKZd.HXmnlYGrzkZnXtOoDqEinGBWfolN(intPtr, out A_1);
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Error accessing HID device '{0}'.", this.hGqWdViqwTwgZUqImcyNFXktCTecA), ex);
			}
			finally
			{
				if (!this.nTzzRqZMhkPXTeBcIGJluuiKCvEW && intPtr.ToInt32() != -1)
				{
					aOHWZfdKkImSiOoDYWsieVbLXKZd.MvUhrgegibNMqGEWuSQYTKRdFHPI(intPtr);
				}
			}
			return flag;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000059A5 File Offset: 0x00003BA5
		public string ZCOUZNezYuDeULlbroPPcuLNizan()
		{
			return "";
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000059C4 File Offset: 0x00003BC4
		public bool ZCOUZNezYuDeULlbroPPcuLNizan(out byte[] A_1)
		{
			A_1 = null;
			return false;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public bool nwgYbISDqWDditzpTSFUMDUHtvJr(byte[] A_1)
		{
			return false;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public bool nwgYbISDqWDditzpTSFUMDUHtvJr(byte[] A_1, int A_2)
		{
			return false;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00002989 File Offset: 0x00000B89
		public bjvgsJjFKKGYwgHQbVmTrWWdncZNA BJVQcExNJTYWKdREQUCBOqntNZRL()
		{
			return null;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public bool WMjXdXRwlSxwGesYmCVHgTaXJyrj(byte[] A_1, int A_2)
		{
			return false;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000059CA File Offset: 0x00003BCA
		public yYBAnXCKebsyvEbAbZUWmKLvlfZeB[] tCAdMigQRVDJTigPUTtLBDwWodgY
		{
			get
			{
				return this.IhaxbpTRaOOGiwxFhLKoZEQtbaIP;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x000059D2 File Offset: 0x00003BD2
		public NLRHmowrBqwrKyogroLJQleAGaaZ[] RtQTSJAqvKeYKDwerDUPwrFinpCLA
		{
			get
			{
				return this.WukzROWAgTJLMogeNsEhXdWGVHfD;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x000059DA File Offset: 0x00003BDA
		public string RHFNaCzkGrJSJOCJCBCSahbAbKBO
		{
			get
			{
				return this.buIwQOmPazojdQAkMyNzNObGLTGd;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x000059E2 File Offset: 0x00003BE2
		public string IOaDmxASwqsUTbfnOnONTraGAZMdb
		{
			get
			{
				return this.FRCpHbArLjGMOEobbQQhkjXejRgl;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x000059EA File Offset: 0x00003BEA
		public string EIdAMTkNcryTIFLRNtlXlkFKoESo
		{
			get
			{
				return this.HiLPOrFBacKqpirmWFXOVSNolyAh;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x000059F2 File Offset: 0x00003BF2
		public int uVvpFXlEesgKigxcGWTXAWcmmQpH
		{
			get
			{
				return this.faJcBuLlTSUIuGdByIeTkzgkisFcA;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x000059FA File Offset: 0x00003BFA
		public int YrkbCsYzUFblNQPcrfHEJQkccKZab
		{
			get
			{
				return this.uUaJvjgAQwAVgMtJHbJknpIDFTOZ;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00005A02 File Offset: 0x00003C02
		public bool vcZuztSPdZUEcboSZeJAgUBCRaBqA
		{
			get
			{
				return this.dTTstTcqMprpcGaJPBGjVYgShjSm;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00005A0A File Offset: 0x00003C0A
		public string TrCusDKGGhQuVZJIEObrBtXOmBRN
		{
			get
			{
				return this.XwkoinFyDRZlwqWBOzYRpfeLlzCg;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public bool DsXAXnnCfyxctDzVZhkDcNoyDPGI
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00002987 File Offset: 0x00000B87
		public void Dispose()
		{
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public bool XRUpiIwOYIDNLHGUvKnYinLCIbfBA(YiAVkYfVaWwdVWmgPHVsvhMHnzrB A_1, int A_2)
		{
			return false;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00005A12 File Offset: 0x00003C12
		private byte[] yyGvyvnzCYaAJstsbJzSmcXTyvtf()
		{
			return eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY.GqpSLivOJXGdcFAPMuGnlUzZHuvx((int)(this.XZfzKHaEUWDGejPVqVBtAGugtiqUA.wnUCbNEEfXJgMMsacOTuAwROUjIY - 1));
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00005A26 File Offset: 0x00003C26
		private byte[] PydpMzvXfgnJOoqXMHFCXJQHhpZj()
		{
			return eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY.GqpSLivOJXGdcFAPMuGnlUzZHuvx((int)(this.XZfzKHaEUWDGejPVqVBtAGugtiqUA.zFqFqHqNlrWeqpLtHizSLtoCnjQh - 1));
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00005A3A File Offset: 0x00003C3A
		private static byte[] vNIWlEmiBfcDjDBhTjnhdxSzEORr(int A_0)
		{
			return eJLbozSUjecfeEeeEwSjQuOTaORT.liCzjDwbnniOKdiSQJVEBpjcwmPY.GqpSLivOJXGdcFAPMuGnlUzZHuvx(A_0 - 1);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00023BA8 File Offset: 0x00021DA8
		private static byte[] GqpSLivOJXGdcFAPMuGnlUzZHuvx(int A_0)
		{
			byte[] array = null;
			Array.Resize<byte>(ref array, A_0 + 1);
			return array;
		}

		// Token: 0x0400075B RID: 1883
		public const int ZLNeABesamFuBBfgXgRJaDkYARVnA = 255;

		// Token: 0x0400075C RID: 1884
		private IntPtr gHhfrWOjDsSDgKrQUpChCqllVSfw;

		// Token: 0x0400075D RID: 1885
		private IntPtr FYfYSLloCiJoGmSionWiPARNOocK;

		// Token: 0x0400075E RID: 1886
		private LChGMgfgSadyxtMUKidDJJrTsmSmA zNJiilyXNQPubHCldZqKFcLUcxJeA;

		// Token: 0x0400075F RID: 1887
		private readonly string vORXmOWSdcecLKdnEvLRPiaUlRnh;

		// Token: 0x04000760 RID: 1888
		private readonly string hGqWdViqwTwgZUqImcyNFXktCTecA;

		// Token: 0x04000761 RID: 1889
		private readonly string buIwQOmPazojdQAkMyNzNObGLTGd;

		// Token: 0x04000762 RID: 1890
		private readonly string FRCpHbArLjGMOEobbQQhkjXejRgl;

		// Token: 0x04000763 RID: 1891
		private readonly hBNjNdblXouSSgFGsShkwfXSYsvqA UIaZYjUIuqvMaAdJQBjlPiPhwgnD;

		// Token: 0x04000764 RID: 1892
		private readonly string HiLPOrFBacKqpirmWFXOVSNolyAh;

		// Token: 0x04000765 RID: 1893
		private readonly int faJcBuLlTSUIuGdByIeTkzgkisFcA;

		// Token: 0x04000766 RID: 1894
		private readonly int uUaJvjgAQwAVgMtJHbJknpIDFTOZ;

		// Token: 0x04000767 RID: 1895
		private readonly bool dTTstTcqMprpcGaJPBGjVYgShjSm;

		// Token: 0x04000768 RID: 1896
		private readonly string XwkoinFyDRZlwqWBOzYRpfeLlzCg;

		// Token: 0x04000769 RID: 1897
		private readonly bool lXUobpgIqEbhbHvaxQLFwXANtXCqA;

		// Token: 0x0400076A RID: 1898
		private readonly LChGMgfgSadyxtMUKidDJJrTsmSmA WWGRguiLYpPIEDiDahDuGkRoqlPaA;

		// Token: 0x0400076B RID: 1899
		private readonly yYBAnXCKebsyvEbAbZUWmKLvlfZeB[] IhaxbpTRaOOGiwxFhLKoZEQtbaIP;

		// Token: 0x0400076C RID: 1900
		private readonly NLRHmowrBqwrKyogroLJQleAGaaZ[] WukzROWAgTJLMogeNsEhXdWGVHfD;

		// Token: 0x0400076D RID: 1901
		private yXonMRXmKyaJhwvafYRXFUEaJgGD DUSbfJHMQmCLVdXmeJCWLesastaLb;

		// Token: 0x0400076E RID: 1902
		private yXonMRXmKyaJhwvafYRXFUEaJgGD QgcPVoYktOQnOeELBRISjxLDxUDQ;

		// Token: 0x0400076F RID: 1903
		private reEgzrvftgFMZYOJQSOZQiXJTuAm dPHGoHeKhmdSmFWzfvbkDUTdXpOzb = reEgzrvftgFMZYOJQSOZQiXJTuAm.ShareRead;

		// Token: 0x04000772 RID: 1906
		[CompilerGenerated]
		private bool PnOrFkZuNdoRvGHJxkfDbUOotgnG;
	}

	// Token: 0x020000B7 RID: 183
	internal class MmpRdehXGdPFcRCvRRuqRlzuQoKA : HIDDeviceDriver.IHIDDevice
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00005A44 File Offset: 0x00003C44
		public HIDDeviceDriver.HIDProperties properties
		{
			get
			{
				return this.MraWFXRXJpkUwIiIpVziPfNKqGDX;
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00023BC4 File Offset: 0x00021DC4
		public MmpRdehXGdPFcRCvRRuqRlzuQoKA(EnPlZuNUbWGypVMlrTwSxQkgKoxI A_1, nfwQqLzEHemTcmWcaxtgOnnVbCqj A_2)
		{
			this.iuzhZXVciVCdTYFgjQLFpFFhNilq = A_1;
			this.MraWFXRXJpkUwIiIpVziPfNKqGDX = new HIDDeviceDriver.HIDProperties((ushort)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.CjdcgwHeocGcDSePfNNxzYBvFqapA, (ushort)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.PvKNKzNPmQdpzdLnVSKzdTxVNXlTA.MBPZXWqVFFCkMsOIPtanBEDElLBY, this.iuzhZXVciVCdTYFgjQLFpFFhNilq.wTruTfNxLjSSNQtvShdKqYKqjTjw(), this.iuzhZXVciVCdTYFgjQLFpFFhNilq.EIdAMTkNcryTIFLRNtlXlkFKoESo, (ushort)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.XZfzKHaEUWDGejPVqVBtAGugtiqUA.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA, (ushort)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.XZfzKHaEUWDGejPVqVBtAGugtiqUA.BsIsfLLtygZMbUfpINbgotYPqqrD, (int)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.XZfzKHaEUWDGejPVqVBtAGugtiqUA.wnUCbNEEfXJgMMsacOTuAwROUjIY, (int)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.XZfzKHaEUWDGejPVqVBtAGugtiqUA.zFqFqHqNlrWeqpLtHizSLtoCnjQh, (int)this.iuzhZXVciVCdTYFgjQLFpFFhNilq.XZfzKHaEUWDGejPVqVBtAGugtiqUA.XvckorKcIOzJFmrJSMhqVTYzTtXr);
			this.WFGjJODreqThaGjJgJEGacLfkAbob = A_2;
			this.iPIXTtUthjFqJLFiOLGPGhVsiDcC = new YFxDxOIAtLErHfsysFsezKXUaYJG(this.MraWFXRXJpkUwIiIpVziPfNKqGDX.maxInputReportLength);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00023C90 File Offset: 0x00021E90
		public byte[] GetHidFeatureData(byte reportId, int reportLength, int timeoutMs, int retryCount)
		{
			double num = ReInput.realTime + (double)timeoutMs * 0.001;
			for (;;)
			{
				byte[] array;
				bool flag = this.iuzhZXVciVCdTYFgjQLFpFFhNilq.qlDaSUaXdpllAOyerqQyQTLWbIjmA(out array, reportLength, reportId);
				retryCount--;
				if (timeoutMs > 0 && !flag && ReInput.realTime >= num)
				{
					break;
				}
				if (flag || retryCount < 0)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00005A4C File Offset: 0x00003C4C
		public bool ReadSync(IntPtr buffer, int bytesToRead, int timeoutMs)
		{
			bool flag = this.iuzhZXVciVCdTYFgjQLFpFFhNilq.GXiGCGCpRiqnkYPaBTGmAjPBzgur(this.iPIXTtUthjFqJLFiOLGPGhVsiDcC, timeoutMs);
			Marshal.Copy(this.iPIXTtUthjFqJLFiOLGPGhVsiDcC.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc, 0, buffer, Mathf.Min(this.iPIXTtUthjFqJLFiOLGPGhVsiDcC.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.Length, bytesToRead));
			return flag;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00005A85 File Offset: 0x00003C85
		public void WriteAsync(YiAVkYfVaWwdVWmgPHVsvhMHnzrB outputReport, int timeoutMs)
		{
			this.WFGjJODreqThaGjJgJEGacLfkAbob.hJZBRIghaVILEsSganWXGTWTxWch(outputReport, timeoutMs);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00005A94 File Offset: 0x00003C94
		public bool WriteSync(YiAVkYfVaWwdVWmgPHVsvhMHnzrB outputReport, int timeoutMs)
		{
			return this.iuzhZXVciVCdTYFgjQLFpFFhNilq.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(outputReport, timeoutMs);
		}

		// Token: 0x04000773 RID: 1907
		private EnPlZuNUbWGypVMlrTwSxQkgKoxI iuzhZXVciVCdTYFgjQLFpFFhNilq;

		// Token: 0x04000774 RID: 1908
		private HIDDeviceDriver.HIDProperties MraWFXRXJpkUwIiIpVziPfNKqGDX;

		// Token: 0x04000775 RID: 1909
		private nfwQqLzEHemTcmWcaxtgOnnVbCqj WFGjJODreqThaGjJgJEGacLfkAbob;

		// Token: 0x04000776 RID: 1910
		private YFxDxOIAtLErHfsysFsezKXUaYJG iPIXTtUthjFqJLFiOLGPGhVsiDcC;
	}

	// Token: 0x020000B8 RID: 184
	[CompilerGenerated]
	[Serializable]
	private sealed class MhVaaudTxISKOQlrGMovAiuIkPvJb
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x00005AAF File Offset: 0x00003CAF
		internal void iaRBSXvItYwxtFsJrKbVgPABwmqM(tVSaMDynmJvIIodDFfUwdLkXbzqo A_1)
		{
			A_1.Dispose();
		}

		// Token: 0x04000777 RID: 1911
		public static readonly eJLbozSUjecfeEeeEwSjQuOTaORT.MhVaaudTxISKOQlrGMovAiuIkPvJb <>9 = new eJLbozSUjecfeEeeEwSjQuOTaORT.MhVaaudTxISKOQlrGMovAiuIkPvJb();

		// Token: 0x04000778 RID: 1912
		public static Action<tVSaMDynmJvIIodDFfUwdLkXbzqo> <>9__61_0;
	}

	// Token: 0x020000B9 RID: 185
	[CompilerGenerated]
	private sealed class QQIGPQEBNbzobvgTXTPtMCTRqIvF
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x00005AB7 File Offset: 0x00003CB7
		internal bool jcryTRAkgeIHrHwRoukHLAsoYfhW(string A_1)
		{
			return A_1.Equals(this.CAPbbgddQoTFYNQKOpsxDwiYUIHl[this.DxRTRZNvuZlJcUlBDEitMnpyOGjb].NQsdUluOHCJCWmJYTkQdefNiOTyo, 5);
		}

		// Token: 0x04000779 RID: 1913
		public IList<hgzekWQVyKgEgvpgmFoybUWIvOxqA.vFsMjNJQtSFtzJDSEibanYSxsNCH> CAPbbgddQoTFYNQKOpsxDwiYUIHl;

		// Token: 0x0400077A RID: 1914
		public int DxRTRZNvuZlJcUlBDEitMnpyOGjb;

		// Token: 0x0400077B RID: 1915
		public Predicate<string> qUcgevItsoRWlMUiujkliPshEqOHA;
	}

	// Token: 0x020000BA RID: 186
	[CompilerGenerated]
	private sealed class ntimgmeacGwUezcjMPrjLlmQDfrv
	{
		// Token: 0x0600066C RID: 1644 RVA: 0x00005AD6 File Offset: 0x00003CD6
		internal bool fWqYQNUEmTHpqCBQlcYFCIigpKtsb(tVSaMDynmJvIIodDFfUwdLkXbzqo A_1)
		{
			return A_1.bqtgEgdBrJZwTjmTbLNqxzFWmJNO == this.LlczZvNSJshyrnyhwAISUEurIkeu.bqtgEgdBrJZwTjmTbLNqxzFWmJNO;
		}

		// Token: 0x0400077C RID: 1916
		public tVSaMDynmJvIIodDFfUwdLkXbzqo LlczZvNSJshyrnyhwAISUEurIkeu;
	}

	// Token: 0x020000BB RID: 187
	[CompilerGenerated]
	private sealed class IoUmwOPqWVunhUiOFmlXAnEMsinG
	{
		// Token: 0x0600066E RID: 1646 RVA: 0x00023CE4 File Offset: 0x00021EE4
		internal void xqRGZVcHSoclIAZdMFEKihNJlloxb()
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)4, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink | cgegTujQgDkFVjapiDppOYluDkGIc.DeviceNotify, this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)5, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink | cgegTujQgDkFVjapiDppOYluDkGIc.DeviceNotify, this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)8, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink | cgegTujQgDkFVjapiDppOYluDkGIc.DeviceNotify, this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)12, (NhAcLnAszqChMDNHZsAKhagabmVgA)1, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink | cgegTujQgDkFVjapiDppOYluDkGIc.DeviceNotify, this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA);
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x0400077D RID: 1917
		public eJLbozSUjecfeEeeEwSjQuOTaORT baQQfoFeDWHwLVRgGsoljqIAnaiC;

		// Token: 0x0400077E RID: 1918
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}

	// Token: 0x020000BC RID: 188
	[CompilerGenerated]
	private sealed class IpwiCTNRygDEckBtADjnDxlpgfCo
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x00023D80 File Offset: 0x00021F80
		internal void APninLCXhTVsTPzmhPgLpxKhZUQl()
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.arHASKbOQIYPHyidhqdjVUOijtyi((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)4);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.arHASKbOQIYPHyidhqdjVUOijtyi((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)5);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.arHASKbOQIYPHyidhqdjVUOijtyi((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)8);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.arHASKbOQIYPHyidhqdjVUOijtyi((qqrWEnelmhgiXkRAptFxbCUxUwjcA)12, (NhAcLnAszqChMDNHZsAKhagabmVgA)1);
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x0400077F RID: 1919
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}

	// Token: 0x020000BD RID: 189
	[CompilerGenerated]
	private sealed class pvTozOBCVCdMCGrclzfjqRlpGJUP
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x00023DC8 File Offset: 0x00021FC8
		internal void BMlguigJHkFfyNwhJLKaCqRGoEzD()
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.arHASKbOQIYPHyidhqdjVUOijtyi((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)2);
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x04000780 RID: 1920
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}

	// Token: 0x020000BE RID: 190
	[CompilerGenerated]
	private sealed class OebDnzjHoatPOuPaIAKkMmrJcrHFb
	{
		// Token: 0x06000674 RID: 1652 RVA: 0x00023DF8 File Offset: 0x00021FF8
		internal void tZGnCSmIcnmpDepnrCBgbtcLWRhj()
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)2, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink, this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA);
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x04000781 RID: 1921
		public eJLbozSUjecfeEeeEwSjQuOTaORT baQQfoFeDWHwLVRgGsoljqIAnaiC;

		// Token: 0x04000782 RID: 1922
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}

	// Token: 0x020000BF RID: 191
	[CompilerGenerated]
	private sealed class DAhBYEyOmFkGzNWtiGoLElFCMvlp
	{
		// Token: 0x06000676 RID: 1654 RVA: 0x00023E40 File Offset: 0x00022040
		internal void ejykdWxtpVFFDxExllPKeJpJfiLj()
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HVrFJAFdEkVGCTJMXveqYszXdDrK((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)6, cgegTujQgDkFVjapiDppOYluDkGIc.InputSink, this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO.HLiXAwJEIBYOGPMBpGibhSBXbvLuA);
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x04000783 RID: 1923
		public eJLbozSUjecfeEeeEwSjQuOTaORT baQQfoFeDWHwLVRgGsoljqIAnaiC;

		// Token: 0x04000784 RID: 1924
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}

	// Token: 0x020000C0 RID: 192
	[CompilerGenerated]
	private sealed class hMHDjLfRhREeaHhjsQzktBAlooxdA
	{
		// Token: 0x06000678 RID: 1656 RVA: 0x00023E88 File Offset: 0x00022088
		internal void NbVJHFmKSCyyudGuxLGusqscDNCaA()
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.arHASKbOQIYPHyidhqdjVUOijtyi((qqrWEnelmhgiXkRAptFxbCUxUwjcA)1, (NhAcLnAszqChMDNHZsAKhagabmVgA)6);
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x04000785 RID: 1925
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}

	// Token: 0x020000C1 RID: 193
	[CompilerGenerated]
	private sealed class EKyDHWqayGyXZAdJArOYAkbeSGxO
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x00023EB8 File Offset: 0x000220B8
		internal void qVobBjctXSiMbHLBQleZJiKwbaBn()
		{
			try
			{
				this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO = eJLbozSUjecfeEeeEwSjQuOTaORT.dipyBnCRalAJMqxCHUdZrqQMnqXU(this.ePirtxdwoaTDmirZVyQuYUpbFkrE);
				if (this.baQQfoFeDWHwLVRgGsoljqIAnaiC.PKlTOyUSSReFroOdNvPXQaHIRszO == null)
				{
					throw new Exception();
				}
			}
			catch
			{
				this.RgWBEDnjUsDJMcGazPZQDCgKunFA = true;
			}
		}

		// Token: 0x04000786 RID: 1926
		public eJLbozSUjecfeEeeEwSjQuOTaORT baQQfoFeDWHwLVRgGsoljqIAnaiC;

		// Token: 0x04000787 RID: 1927
		public ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA ePirtxdwoaTDmirZVyQuYUpbFkrE;

		// Token: 0x04000788 RID: 1928
		public bool RgWBEDnjUsDJMcGazPZQDCgKunFA;
	}
}
