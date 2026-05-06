using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

// Token: 0x020000C5 RID: 197
internal class XlDbIWgUXgqDRSuHQDpnIuRGdOpqA : IUnifiedMouseSource, IDisposable, IGetSetEnabled
{
	// Token: 0x0600069F RID: 1695 RVA: 0x00025390 File Offset: 0x00023590
	public XlDbIWgUXgqDRSuHQDpnIuRGdOpqA(UpdateLoopSetting A_1)
	{
		this.PsKFNpUfbWdmwQOQZvBNFfwJbIMU();
		this.UupeINkDLwFNfUAxmCAFeCHcbnGEc = new XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.kpVyfxlyfdVKsqmDwkrYzAdkTudy(true, 2f);
		this.jhISVPTgdhCnEiZRCgBRAAkxqCujA = new UpdateLoopDataSet<XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA>(A_1);
		using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
		{
			List<UpdateLoopType> list = tlist.list;
			EnumConverter.ToUpdateLoopTypes(A_1, list);
			for (int i = 0; i < list.Count; i++)
			{
				this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[i] = new XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA(this.UupeINkDLwFNfUAxmCAFeCHcbnGEc, list[i]);
			}
		}
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Mouse);
		ReInput.ApplicationFocusChangedEvent += new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		this.enabled = true;
		ReInput.EditorPauseChangedEvent += new Action<bool>(this.KrVBaDPAKZkOfIWOUpxFdnWrJwcE);
		ReInput.TimeScalePauseChangedEvent += new Action<bool>(this.aTTpQDXSxLgNQzBVcdADFKmGnyqL);
		ReInput.UpdateEndedEvent += new Action<UpdateLoopType>(this.vsjvQKReFBvDlbJfZUdCwarobjPHA);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x00005C2E File Offset: 0x00003E2E
	public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
	{
		this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.SetUpdateLoop(A_1);
		this.UupeINkDLwFNfUAxmCAFeCHcbnGEc.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA();
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Mouse);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0002548C File Offset: 0x0002368C
	public void tXsZHajUCQutjPkcjovksHiejjwU(rPDDfZEXeEvRLKSqHIHdTafsYFpcA A_1)
	{
		if (!this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			return;
		}
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			int count = this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Count;
			for (int i = 0; i < count; i++)
			{
				this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[i].CIcyxRsfRhEsSUbepogGEXhKlahQ(A_1);
			}
		}
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x00005C53 File Offset: 0x00003E53
	public void ivrkdtcXThMHIgCHbatqmqkEjqrE(bool A_1)
	{
		this.wNHnNwGLcGsmojokdERngJxIGLfd();
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x00005C5B File Offset: 0x00003E5B
	public void JGAWxWLxAxCkqUPIuZqhlMBeBzIX(bool A_1)
	{
		if (this.PsKFNpUfbWdmwQOQZvBNFfwJbIMU() < 0)
		{
			this.wNHnNwGLcGsmojokdERngJxIGLfd();
		}
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x000254F4 File Offset: 0x000236F4
	private int PsKFNpUfbWdmwQOQZvBNFfwJbIMU()
	{
		int num = this.yjyRsCzLVJzxUgFJBZgWTlfPYVaG;
		int num2;
		if (eJLbozSUjecfeEeeEwSjQuOTaORT.bsViXCQDtPrlniDmkgZadgyuwBffA(EgRWeCVasRpTcTvRwTtBvdQeSdyN.Mouse, out num2))
		{
			this.yjyRsCzLVJzxUgFJBZgWTlfPYVaG = num2;
		}
		else
		{
			this.yjyRsCzLVJzxUgFJBZgWTlfPYVaG = ((aPTFhcKXsMugbpYfeQRRuaRnxIuN.rVELXnTcVcgHbTBUMqPcVmgGcsUz(MlneTZGjmuEZLRifKMuVPzCOUbYU.fXxVDNAlEwiUGVrwPBrevJNzgnlB) == 0) ? 0 : 1);
		}
		return this.yjyRsCzLVJzxUgFJBZgWTlfPYVaG - num;
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x00005C6C File Offset: 0x00003E6C
	private void ZHxStfhfThLzwRstGUREUQeubwbDA(bool A_1)
	{
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Mouse);
		if (!A_1 && !this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			this.wNHnNwGLcGsmojokdERngJxIGLfd();
		}
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00002987 File Offset: 0x00000B87
	private void KrVBaDPAKZkOfIWOUpxFdnWrJwcE(bool A_1)
	{
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0002553C File Offset: 0x0002373C
	private void aTTpQDXSxLgNQzBVcdADFKmGnyqL(bool A_1)
	{
		if ((ReInput.configVars.updateLoop & UpdateLoopSetting.FixedUpdate) == UpdateLoopSetting.None)
		{
			return;
		}
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Mouse);
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.fixedUpdateSetIndex].QkHCRqBrQVepfHQwTifqCrAekfUU();
		}
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x000255A8 File Offset: 0x000237A8
	private void vsjvQKReFBvDlbJfZUdCwarobjPHA(UpdateLoopType A_1)
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Get(A_1).hEryEwIVTamTfyRLtNPHKsRXUgIH();
		}
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x000255EC File Offset: 0x000237EC
	private void wNHnNwGLcGsmojokdERngJxIGLfd()
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			int count = this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Count;
			for (int i = 0; i < count; i++)
			{
				this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[i].ZtLTlZNAYObJlCwmqjskduFGqOadb();
			}
		}
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x060006AA RID: 1706 RVA: 0x00005C8B File Offset: 0x00003E8B
	// (set) Token: 0x060006AB RID: 1707 RVA: 0x00005C93 File Offset: 0x00003E93
	public bool enabled
	{
		get
		{
			return this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA;
		}
		set
		{
			if (this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA == value)
			{
				return;
			}
			this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA = value;
			this.Clear();
			ThreadSafeUnityInput.mouse.Monitor(value);
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x060006AC RID: 1708 RVA: 0x00002E59 File Offset: 0x00001059
	public InputSource inputSource
	{
		get
		{
			return InputSource.RawInput;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x060006AD RID: 1709 RVA: 0x00005CB7 File Offset: 0x00003EB7
	public HardwareControllerMap_Game hardwareMap
	{
		get
		{
			if (this.nBJmYCPfeZCyulmXtTHjAacPoYxQ == null)
			{
				this.nBJmYCPfeZCyulmXtTHjAacPoYxQ = this.pRatqAZIkedvOKCHgJbocgLUgZHT();
			}
			return this.nBJmYCPfeZCyulmXtTHjAacPoYxQ;
		}
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060006AE RID: 1710 RVA: 0x00002E59 File Offset: 0x00001059
	public int buttonCount
	{
		get
		{
			return 5;
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060006AF RID: 1711 RVA: 0x0000428A File Offset: 0x0000248A
	public int axisCount
	{
		get
		{
			return 4;
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00025648 File Offset: 0x00023848
	public Vector2 mousePosition
	{
		get
		{
			if (!this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA)
			{
				return default(Vector2);
			}
			return ThreadSafeUnityInput.mouse.mousePosition;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00002989 File Offset: 0x00000B89
	public Controller.Extension controllerExtension
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x00005CD3 File Offset: 0x00003ED3
	public void UpdateInputData(ControllerDataUpdater dataUpdater)
	{
		this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Current.NXXGKMepRGlKBpNvLJnvzBuubsmbb(dataUpdater);
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x00005C53 File Offset: 0x00003E53
	public void Clear()
	{
		this.wNHnNwGLcGsmojokdERngJxIGLfd();
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x00025678 File Offset: 0x00023878
	private HardwareControllerMap_Game pRatqAZIkedvOKCHgJbocgLUgZHT()
	{
		ControllerElementIdentifier[] array = new ControllerElementIdentifier[Consts.rawInputUnifiedMouseElementIdentifiers.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new ControllerElementIdentifier(Consts.rawInputUnifiedMouseElementIdentifiers[i]);
		}
		int[] array2 = new int[5];
		int[] array3 = new int[4];
		int num = 0;
		int num2 = 0;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].elementType == ControllerElementType.Axis)
			{
				array3[num2++] = array[j].id;
			}
			else if (array[j].elementType == ControllerElementType.Button)
			{
				array2[num++] = array[j].id;
			}
		}
		AxisCalibrationData[] array4 = new AxisCalibrationData[4];
		AxisRange[] array5 = new AxisRange[4];
		HardwareAxisInfo[] array6 = new HardwareAxisInfo[4];
		HardwareButtonInfo[] array7 = new HardwareButtonInfo[5];
		for (int k = 0; k < 4; k++)
		{
			array4[k] = AxisCalibrationData.Raw;
			array5[k] = AxisRange.Full;
			float num3;
			if (k <= 1)
			{
				num3 = 100f;
			}
			else
			{
				num3 = 2f;
			}
			array6[k] = new HardwareAxisInfo(AxisCoordinateMode.Relative, false, num3, SpecialAxisType.None);
		}
		for (int l = 0; l < 5; l++)
		{
			array7[l] = new HardwareButtonInfo();
		}
		return new HardwareControllerMap_Game("Mouse", default(HardwareControllerMapIdentifier), array, array2, array3, array4, array5, array6, array7, null);
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x00005CE6 File Offset: 0x00003EE6
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x000257C0 File Offset: 0x000239C0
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

	// Token: 0x060006B7 RID: 1719 RVA: 0x000257F0 File Offset: 0x000239F0
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		ReInput.ApplicationFocusChangedEvent -= new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		ReInput.EditorPauseChangedEvent -= new Action<bool>(this.KrVBaDPAKZkOfIWOUpxFdnWrJwcE);
		ReInput.TimeScalePauseChangedEvent -= new Action<bool>(this.aTTpQDXSxLgNQzBVcdADFKmGnyqL);
		ReInput.UpdateEndedEvent -= new Action<UpdateLoopType>(this.vsjvQKReFBvDlbJfZUdCwarobjPHA);
		if (A_1 && this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA)
		{
			ThreadSafeUnityInput.mouse.Monitor(false);
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x040007A5 RID: 1957
	private const int jVqJLsYShZYVfJhTCNvOVFZJFOuG = 5;

	// Token: 0x040007A6 RID: 1958
	private const int hRfOgpRAcitOHDFDeNIzEipQNZmi = 4;

	// Token: 0x040007A7 RID: 1959
	private readonly object XyszFQmrKbCisSnvXBWvqTBDYvbQ = new object();

	// Token: 0x040007A8 RID: 1960
	private UpdateLoopDataSet<XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA> jhISVPTgdhCnEiZRCgBRAAkxqCujA;

	// Token: 0x040007A9 RID: 1961
	private HardwareControllerMap_Game nBJmYCPfeZCyulmXtTHjAacPoYxQ;

	// Token: 0x040007AA RID: 1962
	private XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.kpVyfxlyfdVKsqmDwkrYzAdkTudy UupeINkDLwFNfUAxmCAFeCHcbnGEc;

	// Token: 0x040007AB RID: 1963
	private bool UGoaLrFAgwGtphQvWfRWCSwxpizLA;

	// Token: 0x040007AC RID: 1964
	private int yjyRsCzLVJzxUgFJBZgWTlfPYVaG;

	// Token: 0x040007AD RID: 1965
	private bool WjhbyFgoCyHHOBzPeJukqdrTiNfzA;

	// Token: 0x040007AE RID: 1966
	private const bool fWepTDzcRAAEwBlFgdmYcCyYaXHEb = true;

	// Token: 0x040007AF RID: 1967
	private const float FucsJExCeFjxwBHhZGlZKPWoPfyT = 2f;

	// Token: 0x040007B0 RID: 1968
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x020000C6 RID: 198
	private class uocRQQsNeRgqDesAWbfiFXdSybhDA
	{
		// Token: 0x060006B8 RID: 1720 RVA: 0x00005CF5 File Offset: 0x00003EF5
		public uocRQQsNeRgqDesAWbfiFXdSybhDA(XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.kpVyfxlyfdVKsqmDwkrYzAdkTudy A_1, UpdateLoopType A_2)
		{
			this.UupeINkDLwFNfUAxmCAFeCHcbnGEc = A_1;
			this.nrmYRgijMmnQxtAPugSqyjKUdiWL = A_2;
			this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy = new bool[5];
			this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA = new bool[5];
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00025868 File Offset: 0x00023A68
		public void CIcyxRsfRhEsSUbepogGEXhKlahQ(rPDDfZEXeEvRLKSqHIHdTafsYFpcA A_1)
		{
			cQcukPOjijbMzfsfzcQtpFgDRhFT cQcukPOjijbMzfsfzcQtpFgDRhFT = A_1.OIMkRRdpgDOCRHbJNFXNAJuiXYTi;
			if (cQcukPOjijbMzfsfzcQtpFgDRhFT != cQcukPOjijbMzfsfzcQtpFgDRhFT.None)
			{
				if ((cQcukPOjijbMzfsfzcQtpFgDRhFT & cQcukPOjijbMzfsfzcQtpFgDRhFT.LeftButtonDown) != cQcukPOjijbMzfsfzcQtpFgDRhFT.None || (cQcukPOjijbMzfsfzcQtpFgDRhFT & cQcukPOjijbMzfsfzcQtpFgDRhFT.RightButtonDown) != cQcukPOjijbMzfsfzcQtpFgDRhFT.None)
				{
					IntPtr intPtr = aPTFhcKXsMugbpYfeQRRuaRnxIuN.CVRRqZjKLPohIzNJwImCGKQvUmKOA();
					if (aPTFhcKXsMugbpYfeQRRuaRnxIuN.XkASuBJHHrHhvHeEFDkHsZwVLQgtA() == intPtr && XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.ZXknHjsmPWdfHqdJvpGXNmPtJtZs(intPtr))
					{
						cQcukPOjijbMzfsfzcQtpFgDRhFT &= ~cQcukPOjijbMzfsfzcQtpFgDRhFT.LeftButtonDown;
						cQcukPOjijbMzfsfzcQtpFgDRhFT &= ~cQcukPOjijbMzfsfzcQtpFgDRhFT.RightButtonDown;
					}
				}
				int num = (int)cQcukPOjijbMzfsfzcQtpFgDRhFT;
				if (this.UupeINkDLwFNfUAxmCAFeCHcbnGEc.SXrzVtyOQFesUJnfzjKOmGFwDLWc && this.UupeINkDLwFNfUAxmCAFeCHcbnGEc.nCRZniVmErcDqkqrdIaxDRLANVxK)
				{
					this.HGiTiFXrZuRSvROTwXlkRyZhEozg(1, num, 1, 2);
					this.HGiTiFXrZuRSvROTwXlkRyZhEozg(0, num, 4, 8);
				}
				else
				{
					this.HGiTiFXrZuRSvROTwXlkRyZhEozg(0, num, 1, 2);
					this.HGiTiFXrZuRSvROTwXlkRyZhEozg(1, num, 4, 8);
				}
				this.HGiTiFXrZuRSvROTwXlkRyZhEozg(2, num, 16, 32);
				this.HGiTiFXrZuRSvROTwXlkRyZhEozg(3, num, 64, 128);
				this.HGiTiFXrZuRSvROTwXlkRyZhEozg(4, num, 256, 512);
			}
			this.VaSAMvOcVyaszjPrYrmoUsNdXUcg = A_1.VaSAMvOcVyaszjPrYrmoUsNdXUcg;
			this.yWqCzNLDYRqfgOwtbnspdgdiJqUt = A_1.yWqCzNLDYRqfgOwtbnspdgdiJqUt;
			rUXIHWdmPehkkEGTUeyZdVmgiCRIA atqerTJOfNtQcdajNtbrTVAaVERjA = this.ATqerTJOfNtQcdajNtbrTVAaVERjA;
			this.ATqerTJOfNtQcdajNtbrTVAaVERjA = A_1.ATqerTJOfNtQcdajNtbrTVAaVERjA;
			if (this.ATqerTJOfNtQcdajNtbrTVAaVERjA != atqerTJOfNtQcdajNtbrTVAaVERjA)
			{
				this.WIVDHNTdPlVULUlIwnWPlOcIKMlb = false;
			}
			if (this.ATqerTJOfNtQcdajNtbrTVAaVERjA == rUXIHWdmPehkkEGTUeyZdVmgiCRIA.MoveRelative)
			{
				this.ozxaWfjedwepkuKlROLUuvqKtSeb += (float)A_1.ozxaWfjedwepkuKlROLUuvqKtSeb * 0.5f;
				this.EiiDZMXxxBnfQFESGeobcMwSHSWo += (float)A_1.EiiDZMXxxBnfQFESGeobcMwSHSWo * 0.5f * -1f;
			}
			else if ((this.ATqerTJOfNtQcdajNtbrTVAaVERjA & rUXIHWdmPehkkEGTUeyZdVmgiCRIA.MoveAbsolute) != rUXIHWdmPehkkEGTUeyZdVmgiCRIA.MoveRelative)
			{
				bool flag = (this.ATqerTJOfNtQcdajNtbrTVAaVERjA & rUXIHWdmPehkkEGTUeyZdVmgiCRIA.VirtualDesktop) > rUXIHWdmPehkkEGTUeyZdVmgiCRIA.MoveRelative;
				int num2 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.rVELXnTcVcgHbTBUMqPcVmgGcsUz(flag ? MlneTZGjmuEZLRifKMuVPzCOUbYU.KcwisgaIuXWZJOFxfxNuGTouAIAg : MlneTZGjmuEZLRifKMuVPzCOUbYU.KSQrxprwiiJtfkVyeUiThPvDiqrL);
				int num3 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.rVELXnTcVcgHbTBUMqPcVmgGcsUz(flag ? MlneTZGjmuEZLRifKMuVPzCOUbYU.UvttuxKrFDFztSiMoMKiMFXfBrEo : MlneTZGjmuEZLRifKMuVPzCOUbYU.iupDUGBntpLhJInEEkzndqjCyweIC);
				int num4 = (int)((float)A_1.ozxaWfjedwepkuKlROLUuvqKtSeb / 65535f * (float)num2);
				int num5 = (int)((65535f - (float)A_1.EiiDZMXxxBnfQFESGeobcMwSHSWo) / 65535f * (float)num3);
				if (!this.WIVDHNTdPlVULUlIwnWPlOcIKMlb)
				{
					this.mIympwabqzfxXiCWzWDRGAegbSQi = num4;
					this.mvDuujduilrNzrYavrvvvHcGjQGj = num5;
					this.WIVDHNTdPlVULUlIwnWPlOcIKMlb = true;
				}
				this.ozxaWfjedwepkuKlROLUuvqKtSeb += (float)(num4 - this.mIympwabqzfxXiCWzWDRGAegbSQi);
				this.EiiDZMXxxBnfQFESGeobcMwSHSWo += (float)(num5 - this.mvDuujduilrNzrYavrvvvHcGjQGj);
				this.mIympwabqzfxXiCWzWDRGAegbSQi = num4;
				this.mvDuujduilrNzrYavrvvvHcGjQGj = num5;
			}
			else
			{
				this.ozxaWfjedwepkuKlROLUuvqKtSeb = (float)A_1.ozxaWfjedwepkuKlROLUuvqKtSeb;
				this.EiiDZMXxxBnfQFESGeobcMwSHSWo = (float)A_1.EiiDZMXxxBnfQFESGeobcMwSHSWo;
			}
			if (A_1.mELKmBEwkbmvmoRMrQUMQOqWZbBI != 0)
			{
				int num6 = ((MathTools.Abs(A_1.mELKmBEwkbmvmoRMrQUMQOqWZbBI) < 120) ? MathTools.Sign(A_1.mELKmBEwkbmvmoRMrQUMQOqWZbBI) : (A_1.mELKmBEwkbmvmoRMrQUMQOqWZbBI / 120));
				if ((cQcukPOjijbMzfsfzcQtpFgDRhFT & cQcukPOjijbMzfsfzcQtpFgDRhFT.MouseWheel) != cQcukPOjijbMzfsfzcQtpFgDRhFT.None)
				{
					this.cXaIZjkYaTwlYSEDRoYbqkbmieKg += (float)num6;
					return;
				}
				if ((cQcukPOjijbMzfsfzcQtpFgDRhFT & (cQcukPOjijbMzfsfzcQtpFgDRhFT)2048) != cQcukPOjijbMzfsfzcQtpFgDRhFT.None)
				{
					this.PexdrFsZlACxzlDMEWrElyBFobSe += (float)num6;
				}
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00025AF4 File Offset: 0x00023CF4
		public void NXXGKMepRGlKBpNvLJnvzBuubsmbb(ControllerDataUpdater A_1)
		{
			float[] axisValues = A_1.axisValues;
			axisValues[0] = this.ozxaWfjedwepkuKlROLUuvqKtSeb;
			axisValues[1] = this.EiiDZMXxxBnfQFESGeobcMwSHSWo;
			axisValues[2] = this.cXaIZjkYaTwlYSEDRoYbqkbmieKg;
			axisValues[3] = this.PexdrFsZlACxzlDMEWrElyBFobSe;
			bool[] buttonValues = A_1.buttonValues;
			for (int i = 0; i < 5; i++)
			{
				buttonValues[i] = this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[i] || this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA[i];
			}
			this.cxCGrtkpcZgdvUuYoMrvaNjBvqQK();
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00005D23 File Offset: 0x00003F23
		public void hEryEwIVTamTfyRLtNPHKsRXUgIH()
		{
			this.cxCGrtkpcZgdvUuYoMrvaNjBvqQK();
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00005D2B File Offset: 0x00003F2B
		private void cxCGrtkpcZgdvUuYoMrvaNjBvqQK()
		{
			if (this.cnCiMTLHjQqEugAGtcLeOecnwmTE == ReInput.absFrame)
			{
				return;
			}
			this.QkHCRqBrQVepfHQwTifqCrAekfUU();
			this.cnCiMTLHjQqEugAGtcLeOecnwmTE = ReInput.absFrame;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00025B5C File Offset: 0x00023D5C
		public void ZtLTlZNAYObJlCwmqjskduFGqOadb()
		{
			this.ozxaWfjedwepkuKlROLUuvqKtSeb = 0f;
			this.EiiDZMXxxBnfQFESGeobcMwSHSWo = 0f;
			this.yWqCzNLDYRqfgOwtbnspdgdiJqUt = 0U;
			this.ATqerTJOfNtQcdajNtbrTVAaVERjA = rUXIHWdmPehkkEGTUeyZdVmgiCRIA.MoveRelative;
			this.cXaIZjkYaTwlYSEDRoYbqkbmieKg = 0f;
			this.PexdrFsZlACxzlDMEWrElyBFobSe = 0f;
			Array.Clear(this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy, 0, 5);
			Array.Clear(this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA, 0, 5);
			this.WIVDHNTdPlVULUlIwnWPlOcIKMlb = false;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00005D4C File Offset: 0x00003F4C
		public void QkHCRqBrQVepfHQwTifqCrAekfUU()
		{
			this.ozxaWfjedwepkuKlROLUuvqKtSeb = 0f;
			this.EiiDZMXxxBnfQFESGeobcMwSHSWo = 0f;
			this.cXaIZjkYaTwlYSEDRoYbqkbmieKg = 0f;
			this.PexdrFsZlACxzlDMEWrElyBFobSe = 0f;
			Array.Clear(this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA, 0, 5);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00005D87 File Offset: 0x00003F87
		private bool lgCFpiFitAfPcatEBYUAIngRrzckA(int A_1, int A_2, int A_3)
		{
			return (A_1 & A_2) == A_2 && (A_1 & A_3) != A_3;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00005D98 File Offset: 0x00003F98
		private XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq knoyGajTxTuXSQQOfNLyoGewTGPx(int A_1, int A_2, int A_3)
		{
			if ((A_1 & A_2) == A_2)
			{
				if ((A_1 & A_3) == A_3)
				{
					return XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.None;
				}
				return XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.Down;
			}
			else
			{
				if ((A_1 & A_3) == A_3)
				{
					return XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.Up;
				}
				return XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.None;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00025BC4 File Offset: 0x00023DC4
		private void HGiTiFXrZuRSvROTwXlkRyZhEozg(int A_1, int A_2, int A_3, int A_4)
		{
			XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq yjzjOQmISaQTeeZHTUExprLEsRRq = this.knoyGajTxTuXSQQOfNLyoGewTGPx(A_2, A_3, A_4);
			if (this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[A_1])
			{
				if (yjzjOQmISaQTeeZHTUExprLEsRRq == XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.Up)
				{
					this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[A_1] = false;
				}
			}
			else if (yjzjOQmISaQTeeZHTUExprLEsRRq == XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.Down)
			{
				this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[A_1] = true;
			}
			if (yjzjOQmISaQTeeZHTUExprLEsRRq == XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.uocRQQsNeRgqDesAWbfiFXdSybhDA.YJZjOQmISaQTeeZHTUExprLEsRRq.Down)
			{
				this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA[A_1] = true;
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00025C10 File Offset: 0x00023E10
		private static bool ZXknHjsmPWdfHqdJvpGXNmPtJtZs(IntPtr A_0)
		{
			if (aPTFhcKXsMugbpYfeQRRuaRnxIuN.BnVfkuVnPSIqSACsZEfHcPOHapNL(0U, false, 0U) == IntPtr.Zero)
			{
				return false;
			}
			ILdEYdzoMxqwWNORGjyxjjyMGeNH ldEYdzoMxqwWNORGjyxjjyMGeNH;
			if (!aPTFhcKXsMugbpYfeQRRuaRnxIuN.QeZUquwjDASnTNEbUxfmgSaUdGGN(A_0, out ldEYdzoMxqwWNORGjyxjjyMGeNH))
			{
				return false;
			}
			ILdEYdzoMxqwWNORGjyxjjyMGeNH ldEYdzoMxqwWNORGjyxjjyMGeNH2;
			if (!aPTFhcKXsMugbpYfeQRRuaRnxIuN.KFVKsMzypIBAgyypWCXDVbRauYzt(out ldEYdzoMxqwWNORGjyxjjyMGeNH2))
			{
				return false;
			}
			RGsdXwGPQpmKrKTKbtWIsnXwUigv rgsdXwGPQpmKrKTKbtWIsnXwUigv;
			if (!aPTFhcKXsMugbpYfeQRRuaRnxIuN.jzFxOIJKjNqOQaAFXfVOFotmENVBb(A_0, out rgsdXwGPQpmKrKTKbtWIsnXwUigv))
			{
				return false;
			}
			int num = ldEYdzoMxqwWNORGjyxjjyMGeNH2.ozxaWfjedwepkuKlROLUuvqKtSeb - ldEYdzoMxqwWNORGjyxjjyMGeNH.ozxaWfjedwepkuKlROLUuvqKtSeb;
			int num2 = ldEYdzoMxqwWNORGjyxjjyMGeNH2.EiiDZMXxxBnfQFESGeobcMwSHSWo - ldEYdzoMxqwWNORGjyxjjyMGeNH.EiiDZMXxxBnfQFESGeobcMwSHSWo;
			RGsdXwGPQpmKrKTKbtWIsnXwUigv rgsdXwGPQpmKrKTKbtWIsnXwUigv2;
			return (num < 0 || num2 < 0 || num > rgsdXwGPQpmKrKTKbtWIsnXwUigv.kScSNPrkWrUeiughsXwrFeiUUyLP || num2 > rgsdXwGPQpmKrKTKbtWIsnXwUigv.iLJYXvYcALqSDtycbtFNBFCOuFCs) && aPTFhcKXsMugbpYfeQRRuaRnxIuN.FnlWgjcHCpPIjHHQwaGsbqhtoKQp(A_0, out rgsdXwGPQpmKrKTKbtWIsnXwUigv2) && (ldEYdzoMxqwWNORGjyxjjyMGeNH2.ozxaWfjedwepkuKlROLUuvqKtSeb >= rgsdXwGPQpmKrKTKbtWIsnXwUigv2.rxjYQonYIxiVcLKtCrEerGifXUp && ldEYdzoMxqwWNORGjyxjjyMGeNH2.ozxaWfjedwepkuKlROLUuvqKtSeb <= rgsdXwGPQpmKrKTKbtWIsnXwUigv2.kScSNPrkWrUeiughsXwrFeiUUyLP && ldEYdzoMxqwWNORGjyxjjyMGeNH2.EiiDZMXxxBnfQFESGeobcMwSHSWo >= rgsdXwGPQpmKrKTKbtWIsnXwUigv2.lncrjmhZJEVbphKdcfEzsPyFoEwP) && ldEYdzoMxqwWNORGjyxjjyMGeNH2.EiiDZMXxxBnfQFESGeobcMwSHSWo <= rgsdXwGPQpmKrKTKbtWIsnXwUigv2.iLJYXvYcALqSDtycbtFNBFCOuFCs;
		}

		// Token: 0x040007B1 RID: 1969
		private const int rGeETUKMArgetnJcvFEEAfTFukcxB = 120;

		// Token: 0x040007B2 RID: 1970
		private const int BxuzUtGeejKMEYSyffwDYypbjQpl = 2048;

		// Token: 0x040007B3 RID: 1971
		public readonly UpdateLoopType nrmYRgijMmnQxtAPugSqyjKUdiWL;

		// Token: 0x040007B4 RID: 1972
		public uint VaSAMvOcVyaszjPrYrmoUsNdXUcg;

		// Token: 0x040007B5 RID: 1973
		public uint yWqCzNLDYRqfgOwtbnspdgdiJqUt;

		// Token: 0x040007B6 RID: 1974
		public rUXIHWdmPehkkEGTUeyZdVmgiCRIA ATqerTJOfNtQcdajNtbrTVAaVERjA;

		// Token: 0x040007B7 RID: 1975
		public float ozxaWfjedwepkuKlROLUuvqKtSeb;

		// Token: 0x040007B8 RID: 1976
		public float EiiDZMXxxBnfQFESGeobcMwSHSWo;

		// Token: 0x040007B9 RID: 1977
		public float cXaIZjkYaTwlYSEDRoYbqkbmieKg;

		// Token: 0x040007BA RID: 1978
		public float PexdrFsZlACxzlDMEWrElyBFobSe;

		// Token: 0x040007BB RID: 1979
		private bool[] kPkGPWjjZoaTjnhHMyRaUqQQSUHy;

		// Token: 0x040007BC RID: 1980
		private bool[] XuuSKysdQPCGKkDDmiOgIfGNrRNdA;

		// Token: 0x040007BD RID: 1981
		private XlDbIWgUXgqDRSuHQDpnIuRGdOpqA.kpVyfxlyfdVKsqmDwkrYzAdkTudy UupeINkDLwFNfUAxmCAFeCHcbnGEc;

		// Token: 0x040007BE RID: 1982
		private uint cnCiMTLHjQqEugAGtcLeOecnwmTE;

		// Token: 0x040007BF RID: 1983
		private int mIympwabqzfxXiCWzWDRGAegbSQi;

		// Token: 0x040007C0 RID: 1984
		private int mvDuujduilrNzrYavrvvvHcGjQGj;

		// Token: 0x040007C1 RID: 1985
		private bool WIVDHNTdPlVULUlIwnWPlOcIKMlb;

		// Token: 0x020000C7 RID: 199
		private enum YJZjOQmISaQTeeZHTUExprLEsRRq
		{
			// Token: 0x040007C3 RID: 1987
			None,
			// Token: 0x040007C4 RID: 1988
			Down,
			// Token: 0x040007C5 RID: 1989
			Up
		}
	}

	// Token: 0x020000C8 RID: 200
	private class kpVyfxlyfdVKsqmDwkrYzAdkTudy
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00005DB3 File Offset: 0x00003FB3
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00005DBB File Offset: 0x00003FBB
		public bool SXrzVtyOQFesUJnfzjKOmGFwDLWc
		{
			get
			{
				return this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA;
			}
			set
			{
				if (value == this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA)
				{
					return;
				}
				this.GdMxirHgGxKmKmmitasYIqleiRBU(true);
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00005DCE File Offset: 0x00003FCE
		public bool nCRZniVmErcDqkqrdIaxDRLANVxK
		{
			get
			{
				return this.ztxAhYebBaQBBhpwkzYXkRLrRboQB;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00005DD6 File Offset: 0x00003FD6
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00005DDE File Offset: 0x00003FDE
		public bool MXLbgERouDSOZHrkZEhKXypRROlx
		{
			get
			{
				return this.eTtVHoOdxsljfpSMFmqbtaFJUaJA;
			}
			set
			{
				if (this.eTtVHoOdxsljfpSMFmqbtaFJUaJA == value)
				{
					return;
				}
				this.eTtVHoOdxsljfpSMFmqbtaFJUaJA = value;
				this.GdMxirHgGxKmKmmitasYIqleiRBU(true);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00005DF8 File Offset: 0x00003FF8
		public int aQCerregPgaXZlozlViDuiIFxlQq
		{
			get
			{
				return this.CZNAHsBisPDxsMEQCFrOblqbRsNGc;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00005E00 File Offset: 0x00004000
		public kpVyfxlyfdVKsqmDwkrYzAdkTudy(bool A_1, float A_2)
		{
			this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA = A_1;
			this.BPeKIsblGCtdpmsmhMmwkOFZGnvhA = A_2;
			this.GdMxirHgGxKmKmmitasYIqleiRBU(false);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00005E25 File Offset: 0x00004025
		public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA()
		{
			if (!this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA)
			{
				return;
			}
			if (ReInput.realTime < this.YeCFRxzFPVOsSoDQzbOKwhMdyUdA)
			{
				return;
			}
			this.GdMxirHgGxKmKmmitasYIqleiRBU(true);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00025CE8 File Offset: 0x00023EE8
		private void GdMxirHgGxKmKmmitasYIqleiRBU(bool A_1)
		{
			if (this.eTtVHoOdxsljfpSMFmqbtaFJUaJA)
			{
				aPTFhcKXsMugbpYfeQRRuaRnxIuN.crxqoiiGZzPXTaYljMZCGDHLjiVE(112U, 0U, ref this.CZNAHsBisPDxsMEQCFrOblqbRsNGc, 0U);
			}
			this.ztxAhYebBaQBBhpwkzYXkRLrRboQB = aPTFhcKXsMugbpYfeQRRuaRnxIuN.rVELXnTcVcgHbTBUMqPcVmgGcsUz(MlneTZGjmuEZLRifKMuVPzCOUbYU.DJfhMmmUBuMGRAOmZbMoemdFRTTK) > 0;
			if (A_1)
			{
				this.YeCFRxzFPVOsSoDQzbOKwhMdyUdA = ReInput.realTime + (double)this.BPeKIsblGCtdpmsmhMmwkOFZGnvhA;
			}
		}

		// Token: 0x040007C6 RID: 1990
		private bool WjhbyFgoCyHHOBzPeJukqdrTiNfzA;

		// Token: 0x040007C7 RID: 1991
		private bool ztxAhYebBaQBBhpwkzYXkRLrRboQB;

		// Token: 0x040007C8 RID: 1992
		private bool eTtVHoOdxsljfpSMFmqbtaFJUaJA;

		// Token: 0x040007C9 RID: 1993
		private int CZNAHsBisPDxsMEQCFrOblqbRsNGc = 10;

		// Token: 0x040007CA RID: 1994
		private readonly float BPeKIsblGCtdpmsmhMmwkOFZGnvhA;

		// Token: 0x040007CB RID: 1995
		private double YeCFRxzFPVOsSoDQzbOKwhMdyUdA;
	}
}
