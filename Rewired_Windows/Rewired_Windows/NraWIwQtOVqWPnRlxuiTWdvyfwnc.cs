using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired;
using Rewired.Data;
using Rewired.Interfaces;

// Token: 0x0200006E RID: 110
internal class NraWIwQtOVqWPnRlxuiTWdvyfwnc : IInputSource, IDisposable
{
	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000427 RID: 1063 RVA: 0x0001D2D8 File Offset: 0x0001B4D8
	// (remove) Token: 0x06000428 RID: 1064 RVA: 0x0001D310 File Offset: 0x0001B510
	private event Action zGBBLodqTJxnctmcrDNcfkzlLwwy;

	// Token: 0x06000429 RID: 1065 RVA: 0x0001D348 File Offset: 0x0001B548
	public NraWIwQtOVqWPnRlxuiTWdvyfwnc(ConfigVars A_1, bool A_2, bool A_3, bool A_4)
	{
		try
		{
			this.XoKiUyOJrYMrSRlwqdtsqzfETmmv = A_1;
			this.kNIjfmGvmswfkWdEdwQlmPdmouSQ = A_2;
			this.MlKFqEkKgdUwXvUsXNhVwNKcHpNo = A_3;
			this.ndhSIGtTLIdXWuiCguWboAnYdioGA = A_4;
			if (A_3)
			{
				throw new NotImplementedException("WGI mouse input not implemented.");
			}
			if (A_4)
			{
				throw new NotImplementedException("WGI keyboard input not implemented.");
			}
			try
			{
				if (!voQROvGbZRpIvlYRkiCRvIVgwTWi.LSSEcmFTTYIeWCxzjXXOwJBSebDMA())
				{
					Logger.LogWarning(NraWIwQtOVqWPnRlxuiTWdvyfwnc.ZWigUkhVEJfMIeYhkXUacyNNvJps + " Requires " + voQROvGbZRpIvlYRkiCRvIVgwTWi.uWUVniieCRDJZTtgHqeMbXwGWYdb() + " or greater.");
					throw new Exception();
				}
			}
			catch (DllNotFoundException)
			{
				Logger.LogWarning(NraWIwQtOVqWPnRlxuiTWdvyfwnc.ZWigUkhVEJfMIeYhkXUacyNNvJps + " Either Rewired_WindowsGamingInput.dll is missing or this version of Windows does not meet the minimum version requirements for Windows Gaming Input support.");
				throw new Exception();
			}
			catch
			{
				Logger.LogWarning(NraWIwQtOVqWPnRlxuiTWdvyfwnc.ZWigUkhVEJfMIeYhkXUacyNNvJps);
				throw new Exception();
			}
			this.cwqOyMYrrzfRBUCNSknznnnQYaBY = true;
			if (this.FrVOJUyKpkzvRJMVdqtLNRvRsaSG)
			{
				this.HEeZvFGzNKyPyxHmFUbjRaOZigQF = false;
			}
			if (this.cwqOyMYrrzfRBUCNSknznnnQYaBY)
			{
				NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA = new RfmlGNfEpuhBzkeUdKctPFuMmuKL(new Func<int>(this.YTATjupGuUvXYIZvwcxRXMJVJGYX));
			}
			this.TMPacopRPvzTkyQfhbffOcmnHToI = new List<LCXDCxFRiVYCKpeRaUWLhfWDglzNA>();
			this.oBqoTyVaflLVfWQOKHnvKAAfBnzbA = new ReadOnlyCollection<LCXDCxFRiVYCKpeRaUWLhfWDglzNA>(this.TMPacopRPvzTkyQfhbffOcmnHToI);
			if (this.cwqOyMYrrzfRBUCNSknznnnQYaBY)
			{
				NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA.TwjxajgpmRgKJVEgGbajFihLeaap += new Action(this.ItzwPVoTmHKAtOujbceEGcRoCGcBA);
			}
			if (A_2)
			{
				this.FrAUSTMyhkdMWzobHdegbKvjdKrl(true);
			}
			ReInput.ApplicationFocusChangedEvent += new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		}
		catch (Exception)
		{
			this.Dispose();
			throw;
		}
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00004680 File Offset: 0x00002880
	public void hBckdbOauxfIqKzVEyrCQIcfianw()
	{
		this.nMFcpZtCejAuefCbEfCfEztZlnJdb = false;
		this.FrAUSTMyhkdMWzobHdegbKvjdKrl(false);
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x00002989 File Offset: 0x00000B89
	public IUnifiedKeyboardSource JqehMWOCEdGokesYwcWyBMZeWQtJB
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x0600042C RID: 1068 RVA: 0x00002989 File Offset: 0x00000B89
	public IUnifiedMouseSource zzmGOlkluMkgPpedGcnfGGzipmCGB
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00004690 File Offset: 0x00002890
	public bool LHUGYQzDCATMdiJnEBLQPfLsaErHA(PidVid A_1)
	{
		return this.cwqOyMYrrzfRBUCNSknznnnQYaBY && dgXzEpWBmtAwcdmCeKrmlItfBabv.LGzJyPBaMnvAtykpZidwiTadweNe(A_1.vendorId, A_1.productId);
	}

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x0600042E RID: 1070 RVA: 0x000046B0 File Offset: 0x000028B0
	// (remove) Token: 0x0600042F RID: 1071 RVA: 0x000046B9 File Offset: 0x000028B9
	public event Action VFGmIrNuqompFHeIZVWCKyAQhQlR
	{
		add
		{
			this.zGBBLodqTJxnctmcrDNcfkzlLwwy += value;
		}
		remove
		{
			this.zGBBLodqTJxnctmcrDNcfkzlLwwy -= value;
		}
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x000046C2 File Offset: 0x000028C2
	public void SystemDeviceDisconnected()
	{
		this.ItzwPVoTmHKAtOujbceEGcRoCGcBA();
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x000046C2 File Offset: 0x000028C2
	public void SystemDeviceConnected()
	{
		this.ItzwPVoTmHKAtOujbceEGcRoCGcBA();
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x000046CA File Offset: 0x000028CA
	public void Update()
	{
		if (this.HRolHBwKLxKKkkfJeGBUdRDQOGUz)
		{
			this.ItzwPVoTmHKAtOujbceEGcRoCGcBA();
		}
		if (this.cwqOyMYrrzfRBUCNSknznnnQYaBY)
		{
			NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA();
		}
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x0001D4D4 File Offset: 0x0001B6D4
	public void UpdateDevices(UpdateLoopType updateLoop)
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
			{
				LCXDCxFRiVYCKpeRaUWLhfWDglzNA lcxdcxFRiVYCKpeRaUWLhfWDglzNA = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
				if (lcxdcxFRiVYCKpeRaUWLhfWDglzNA != null)
				{
					lcxdcxFRiVYCKpeRaUWLhfWDglzNA.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(updateLoop);
				}
			}
			if (this.cwqOyMYrrzfRBUCNSknznnnQYaBY)
			{
				NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA.bypntJyensySDFJuwrHTIndsfAAe();
			}
		}
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x0001D528 File Offset: 0x0001B728
	public void UpdateFinished()
	{
		for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
		{
			LCXDCxFRiVYCKpeRaUWLhfWDglzNA lcxdcxFRiVYCKpeRaUWLhfWDglzNA = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
			if (lcxdcxFRiVYCKpeRaUWLhfWDglzNA != null)
			{
				lcxdcxFRiVYCKpeRaUWLhfWDglzNA.hEryEwIVTamTfyRLtNPHKsRXUgIH();
			}
		}
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x000046EC File Offset: 0x000028EC
	public IList<T> GetJoysticks<T>() where T : class
	{
		return this.oBqoTyVaflLVfWQOKHnvKAAfBnzbA as IList<T>;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x0001D564 File Offset: 0x0001B764
	private void FrAUSTMyhkdMWzobHdegbKvjdKrl(bool A_1)
	{
		if (this.HRolHBwKLxKKkkfJeGBUdRDQOGUz)
		{
			this.HRolHBwKLxKKkkfJeGBUdRDQOGUz = false;
		}
		List<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> list = new List<LCXDCxFRiVYCKpeRaUWLhfWDglzNA>();
		int num = 0;
		if (this.cwqOyMYrrzfRBUCNSknznnnQYaBY)
		{
			IList<RTBPtxEkyRGpNUYodGHUVCtaBJYU> list2 = NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA.cCyHCEgxzSJStpYXFUOpalwHDACIA();
			for (int i = 0; i < list2.Count; i++)
			{
				RTBPtxEkyRGpNUYodGHUVCtaBJYU rtbptxEkyRGpNUYodGHUVCtaBJYU = list2[i];
				if (rtbptxEkyRGpNUYodGHUVCtaBJYU != null)
				{
					list.Add(rtbptxEkyRGpNUYodGHUVCtaBJYU);
					num++;
				}
			}
		}
		if (list.Count == 0)
		{
			this.TMPacopRPvzTkyQfhbffOcmnHToI.Clear();
			return;
		}
		int count = list.Count;
		int count2 = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
		LCXDCxFRiVYCKpeRaUWLhfWDglzNA[] array = new LCXDCxFRiVYCKpeRaUWLhfWDglzNA[count];
		for (int j = 0; j < count; j++)
		{
			bool flag = false;
			for (int k = 0; k < count2; k++)
			{
				if (list[j] != null && this.TMPacopRPvzTkyQfhbffOcmnHToI[k] != null && list[j].bqtgEgdBrJZwTjmTbLNqxzFWmJNO == this.TMPacopRPvzTkyQfhbffOcmnHToI[k].bqtgEgdBrJZwTjmTbLNqxzFWmJNO)
				{
					array[j] = this.TMPacopRPvzTkyQfhbffOcmnHToI[k];
					array[j].bULohHmWjBaCsMFjciwnoctJjkzc(list[j]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				array[j] = list[j];
			}
		}
		this.TMPacopRPvzTkyQfhbffOcmnHToI.Clear();
		for (int l = 0; l < count; l++)
		{
			if (array[l] != null)
			{
				this.TMPacopRPvzTkyQfhbffOcmnHToI.Add(array[l]);
			}
		}
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x000046F9 File Offset: 0x000028F9
	private void ItzwPVoTmHKAtOujbceEGcRoCGcBA()
	{
		if (this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			this.nMFcpZtCejAuefCbEfCfEztZlnJdb = true;
		}
		if (this.zGBBLodqTJxnctmcrDNcfkzlLwwy != null)
		{
			this.zGBBLodqTJxnctmcrDNcfkzlLwwy.Invoke();
		}
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x0000471D File Offset: 0x0000291D
	private int YTATjupGuUvXYIZvwcxRXMJVJGYX()
	{
		int hweTBjqfjlpkSDpPXXqnSoQoazrq = this.HweTBjqfjlpkSDpPXXqnSoQoazrq;
		if (this.HweTBjqfjlpkSDpPXXqnSoQoazrq == 2147483647)
		{
			this.HweTBjqfjlpkSDpPXXqnSoQoazrq = 0;
			return hweTBjqfjlpkSDpPXXqnSoQoazrq;
		}
		this.HweTBjqfjlpkSDpPXXqnSoQoazrq++;
		return hweTBjqfjlpkSDpPXXqnSoQoazrq;
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00004748 File Offset: 0x00002948
	private void ZHxStfhfThLzwRstGUREUQeubwbDA(bool A_1)
	{
		if (!this.kNIjfmGvmswfkWdEdwQlmPdmouSQ)
		{
			return;
		}
		if (A_1)
		{
			this.HRolHBwKLxKKkkfJeGBUdRDQOGUz = true;
		}
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x0000475D File Offset: 0x0000295D
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x0001D6D0 File Offset: 0x0001B8D0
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

	// Token: 0x0600043C RID: 1084 RVA: 0x0001D700 File Offset: 0x0001B900
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (A_1)
		{
			ReInput.ApplicationFocusChangedEvent -= new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
			if (NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA != null)
			{
				NraWIwQtOVqWPnRlxuiTWdvyfwnc.YDNmrBYrLeEvvPwQAnyVjzIENIWA.Dispose();
			}
			if (this.TMPacopRPvzTkyQfhbffOcmnHToI != null)
			{
				for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
				{
					if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i] != null)
					{
						this.TMPacopRPvzTkyQfhbffOcmnHToI[i].Dispose();
					}
				}
			}
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x0400051E RID: 1310
	private static RfmlGNfEpuhBzkeUdKctPFuMmuKL YDNmrBYrLeEvvPwQAnyVjzIENIWA;

	// Token: 0x0400051F RID: 1311
	private List<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> TMPacopRPvzTkyQfhbffOcmnHToI;

	// Token: 0x04000520 RID: 1312
	private ReadOnlyCollection<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> oBqoTyVaflLVfWQOKHnvKAAfBnzbA;

	// Token: 0x04000521 RID: 1313
	private ConfigVars XoKiUyOJrYMrSRlwqdtsqzfETmmv;

	// Token: 0x04000522 RID: 1314
	private readonly bool kNIjfmGvmswfkWdEdwQlmPdmouSQ;

	// Token: 0x04000523 RID: 1315
	private readonly bool MlKFqEkKgdUwXvUsXNhVwNKcHpNo;

	// Token: 0x04000524 RID: 1316
	private readonly bool ndhSIGtTLIdXWuiCguWboAnYdioGA;

	// Token: 0x04000525 RID: 1317
	private bool nMFcpZtCejAuefCbEfCfEztZlnJdb;

	// Token: 0x04000527 RID: 1319
	private readonly bool cwqOyMYrrzfRBUCNSknznnnQYaBY;

	// Token: 0x04000528 RID: 1320
	private readonly bool HEeZvFGzNKyPyxHmFUbjRaOZigQF;

	// Token: 0x04000529 RID: 1321
	private readonly bool FrVOJUyKpkzvRJMVdqtLNRvRsaSG;

	// Token: 0x0400052A RID: 1322
	private bool qqcMZdsufDtgJKNURJEeVJgOZFFw;

	// Token: 0x0400052B RID: 1323
	private double IjqNFAcgPCSgvXVaIQIynXIexIVf;

	// Token: 0x0400052C RID: 1324
	private int HweTBjqfjlpkSDpPXXqnSoQoazrq;

	// Token: 0x0400052D RID: 1325
	private bool HRolHBwKLxKKkkfJeGBUdRDQOGUz;

	// Token: 0x0400052E RID: 1326
	private static readonly string ZWigUkhVEJfMIeYhkXUacyNNvJps = "Rewired Windows Gaming Input support is not available on this system.";

	// Token: 0x0400052F RID: 1327
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}
