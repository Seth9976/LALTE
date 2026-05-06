using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Platforms.Windows.DirectInput;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;

// Token: 0x02000009 RID: 9
internal class EKrFWWeboKDNhytmmvYsVkYAdgxJA : PlatformInputManager, zrrUgJsvQeUpqndBlqRhgskitusP
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000048 RID: 72 RVA: 0x000028BA File Offset: 0x00000ABA
	// (set) Token: 0x06000049 RID: 73 RVA: 0x000028C2 File Offset: 0x00000AC2
	public pdZbsYKWMsxxUIWtRSmSPbWHFntHA HPEOeMbeoGjcISJugXDLrfCQIpfAA
	{
		get
		{
			return this.aRiTpHxBTgqXBIXpCOVsrKllNmhW;
		}
		set
		{
			this.aRiTpHxBTgqXBIXpCOVsrKllNmhW = value;
		}
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0000F9D8 File Offset: 0x0000DBD8
	public EKrFWWeboKDNhytmmvYsVkYAdgxJA(UpdateLoopSetting A_1, pdZbsYKWMsxxUIWtRSmSPbWHFntHA A_2, IntPtr A_3, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_4, Func<int> A_5)
	{
		try
		{
			this.URoxqGBAizqeAVczxDeikiSPTilz = A_1;
			this.aRiTpHxBTgqXBIXpCOVsrKllNmhW = A_2;
			this.tPoFIPBstEDkmEtQbWxKLjCzAetF = A_3;
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_4;
			this.xcTaXXCfLnyJMShHyXhtBSfbRnlq = A_5;
			this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA = this;
			this.cZPgaEBectqKfKPEEiBTpepwSQdC = new byvVUBNcCwiOuAjAkDeRcCOKUYisA();
			this.BEygXQBvOAjKWDVvJHFwhTPApeGv = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
			this.rNoQoUCcGeahWkmPdgzQeeYLmJKdb = new EKrFWWeboKDNhytmmvYsVkYAdgxJA.FcqJHrHPDcNruunpQMyTzBiJXwLh();
			this.IdPssBMexreeKKcNNDnWoiQvrzMZ = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool>(true, new Func<bool>(this.UMnIwLAUwluCPWblIMGZjkURpJLU));
			this.vjnGWkPTyyuSROLeXgGRquFPbkMn = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA>>(true, new Func<List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA>>(this.ZSqVVYjqigNzhwCdKsOztzYmNxvn));
			this.azSagwZdefVpTHmqbTzKmXIEQBOs();
		}
		catch (Exception)
		{
			this.OnDestroy();
			throw;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600004B RID: 75 RVA: 0x000028CB File Offset: 0x00000ACB
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			return this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600004C RID: 76 RVA: 0x000028D3 File Offset: 0x00000AD3
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600004D RID: 77 RVA: 0x000028DB File Offset: 0x00000ADB
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return new InputSourceWrapper<byvVUBNcCwiOuAjAkDeRcCOKUYisA>(this.cZPgaEBectqKfKPEEiBTpepwSQdC);
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600004E RID: 78 RVA: 0x000028E8 File Offset: 0x00000AE8
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			return InputSource.DirectInput;
		}
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000028EB File Offset: 0x00000AEB
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		this.YhGzsVicSfhNIzvszkSdZVijENzW = new EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk();
		this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf = new TimerRealTime(1.0);
		this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
		this.fMjeikYxoUFlxINkFFgQQPXrsjwg();
	}

	// Token: 0x06000050 RID: 80 RVA: 0x0000291D File Offset: 0x00000B1D
	[CustomObfuscation(rename = false)]
	public override void Update(UpdateLoopType updateLoop)
	{
		this.RqzLvjSqaVGCQXekuNHXcTOCoBRg();
		this.yYKAfeAzGmhtUEvOaCFJaOsdGTAnc();
		this.iSdEBANbbLcWyvhkMCWudwTDlfqq();
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0000FA9C File Offset: 0x0000DC9C
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn != null)
		{
			this.vjnGWkPTyyuSROLeXgGRquFPbkMn.GrwGosUQDXkAAFogxIRNahwqTVnCA();
		}
		if (this.IdPssBMexreeKKcNNDnWoiQvrzMZ != null)
		{
			this.IdPssBMexreeKKcNNDnWoiQvrzMZ.GrwGosUQDXkAAFogxIRNahwqTVnCA();
		}
		if (this.TMPacopRPvzTkyQfhbffOcmnHToI != null)
		{
			object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
			lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
			{
				for (int i = 0; i < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; i++)
				{
					if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i] != null)
					{
						this.TMPacopRPvzTkyQfhbffOcmnHToI[i].IdSBLDJadUwIrOcrBdgWsJCKNlfpA();
						this.TMPacopRPvzTkyQfhbffOcmnHToI[i].GrwGosUQDXkAAFogxIRNahwqTVnCA();
					}
				}
			}
		}
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00002931 File Offset: 0x00000B31
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.BEygXQBvOAjKWDVvJHFwhTPApeGv;
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0000FB44 File Offset: 0x0000DD44
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int inputManagerId, ControllerDataUpdater data)
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			for (int i = 0; i < this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA; i++)
			{
				if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i].inputManagerId == inputManagerId)
				{
					this.TMPacopRPvzTkyQfhbffOcmnHToI[i].FillData(data);
					return;
				}
			}
		}
		Logger.LogError("Invalid joystick Id " + inputManagerId.ToString() + "!");
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00002939 File Offset: 0x00000B39
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
		this.GnUbtusobQcueMjFbejZaeghmJuq = true;
		this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
		if (this._SystemDeviceConnectedEvent != null)
		{
			this._SystemDeviceConnectedEvent.Invoke();
		}
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00002960 File Offset: 0x00000B60
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
		this.GnUbtusobQcueMjFbejZaeghmJuq = true;
		this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
		if (this._SystemDeviceDisconnectedEvent != null)
		{
			this._SystemDeviceDisconnectedEvent.Invoke();
		}
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00002987 File Offset: 0x00000B87
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00002989 File Offset: 0x00000B89
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		return null;
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00002989 File Offset: 0x00000B89
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		return null;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x0000FBCC File Offset: 0x0000DDCC
	private void RqzLvjSqaVGCQXekuNHXcTOCoBRg()
	{
		if (this.IdPssBMexreeKKcNNDnWoiQvrzMZ.gzIIkMaidHPMuPBlPQsddPfxxIuE)
		{
			if (!this.IdPssBMexreeKKcNNDnWoiQvrzMZ.sCJPasdRFrnpnyaagiOrgFhXeJCIA())
			{
				return;
			}
			if (this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.running || this.vjnGWkPTyyuSROLeXgGRquFPbkMn.gzIIkMaidHPMuPBlPQsddPfxxIuE)
			{
				return;
			}
			if (this.IdPssBMexreeKKcNNDnWoiQvrzMZ.NBVgnobfqBhwNsXzcCxgJUycoAVE)
			{
				this.GnUbtusobQcueMjFbejZaeghmJuq = true;
			}
			this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
			return;
		}
		else
		{
			if (!this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.running)
			{
				this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Start();
				return;
			}
			if (this.QKXWSHlIjnlQTdhWDUrQkYPIgCJf.Update())
			{
				this.IdPssBMexreeKKcNNDnWoiQvrzMZ.VfwQnlbFhenbWmsaMZNkbKAbsjJe();
			}
			return;
		}
	}

	// Token: 0x0600005A RID: 90 RVA: 0x0000FC64 File Offset: 0x0000DE64
	private List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA> rSIkxHTQpYutWaHMgtSAjWKaWuCj()
	{
		List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA> list = new List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA>();
		IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> list2 = this.qfffMVltdfqRwctVOdFlhKpUoptk();
		int count = list2.Count;
		for (int i = 0; i < count; i++)
		{
			if (list2[i] != null)
			{
				try
				{
					yddwGWVyTZQqbsEZnaSatmDgbWDi yddwGWVyTZQqbsEZnaSatmDgbWDi = list2[i];
					Guid bqtgEgdBrJZwTjmTbLNqxzFWmJNO = yddwGWVyTZQqbsEZnaSatmDgbWDi.bqtgEgdBrJZwTjmTbLNqxzFWmJNO;
					aspeLCvPOqtDVhuduJDIPoEjGWlF aspeLCvPOqtDVhuduJDIPoEjGWlF = new aspeLCvPOqtDVhuduJDIPoEjGWlF(this.cZPgaEBectqKfKPEEiBTpepwSQdC, bqtgEgdBrJZwTjmTbLNqxzFWmJNO);
					RoGEiIjeiWkRKGUxwgCSaCLyMeWKA roGEiIjeiWkRKGUxwgCSaCLyMeWKA = aspeLCvPOqtDVhuduJDIPoEjGWlF.fGNOQNBKbJKUhPARQjqxvGQqyDRT;
					if (this.aRiTpHxBTgqXBIXpCOVsrKllNmhW != null)
					{
						string text = yddwGWVyTZQqbsEZnaSatmDgbWDi.abTrfCCKHfVNZPmhsASGYIQPGgoC.ToString();
						if (this.aRiTpHxBTgqXBIXpCOVsrKllNmhW.LHUGYQzDCATMdiJnEBLQPfLsaErHA(roGEiIjeiWkRKGUxwgCSaCLyMeWKA.DtwCsaSUUekiyUMIbLVnHnMtvROk, StringTools.SanitizeDeviceString(yddwGWVyTZQqbsEZnaSatmDgbWDi.VdMGFabTykCobQiZWcidgCWddSkNA), string.Empty, new PidVid(Convert.ToUInt16(text.Substring(0, 4), 16), Convert.ToUInt16(text.Substring(4, 4), 16))))
						{
							goto IL_0381;
						}
					}
					if (!zxuFylshEAOnIzBbUlZApOVRqrrB.TYSDEpSUpnGFAUPWHgrtDJQcJRScA(InputSource.DirectInput, (ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.CjdcgwHeocGcDSePfNNxzYBvFqapA, (ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.MBPZXWqVFFCkMsOIPtanBEDElLBY, (zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB)3))
					{
						Guid guid = ((!string.IsNullOrEmpty(roGEiIjeiWkRKGUxwgCSaCLyMeWKA.DtwCsaSUUekiyUMIbLVnHnMtvROk)) ? MiscTools.CreateGuidHashSHA256(roGEiIjeiWkRKGUxwgCSaCLyMeWKA.DtwCsaSUUekiyUMIbLVnHnMtvROk) : yddwGWVyTZQqbsEZnaSatmDgbWDi.bqtgEgdBrJZwTjmTbLNqxzFWmJNO);
						bool flag = false;
						object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
						lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
						{
							if (this.TMPacopRPvzTkyQfhbffOcmnHToI != null)
							{
								for (int j = 0; j < this.TMPacopRPvzTkyQfhbffOcmnHToI.Count; j++)
								{
									if (this.TMPacopRPvzTkyQfhbffOcmnHToI[j] != null && this.TMPacopRPvzTkyQfhbffOcmnHToI[j].dHeWNIXRKSucVWHohbWBFhiWPCuWA == guid)
									{
										aspeLCvPOqtDVhuduJDIPoEjGWlF = this.TMPacopRPvzTkyQfhbffOcmnHToI[j].jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
										flag = true;
										break;
									}
								}
							}
						}
						EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA = new EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA(new EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE(aspeLCvPOqtDVhuduJDIPoEjGWlF, this.URoxqGBAizqeAVczxDeikiSPTilz), this.egibkHgSBZlHtPvNtzLpfQHgEjTe);
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.xoLyYITAbyERppnTcTiDSgRKdGGIA = yddwGWVyTZQqbsEZnaSatmDgbWDi;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.lencmqNyuCJYFrMuzyaZnULlFWvf = yddwGWVyTZQqbsEZnaSatmDgbWDi.FIBJvHkgVhYfrSDmDdWmMMfCQfqC;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.dHeWNIXRKSucVWHohbWBFhiWPCuWA = guid;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.BUkVGCVLFWiSjoGtUnQCMNTpOQUm = StringTools.SanitizeDeviceString(yddwGWVyTZQqbsEZnaSatmDgbWDi.VdMGFabTykCobQiZWcidgCWddSkNA);
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA = yddwGWVyTZQqbsEZnaSatmDgbWDi.abTrfCCKHfVNZPmhsASGYIQPGgoC;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.nYvsOWvhXFgVGYSlgijfmsPaSxMm = (EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB)yddwGWVyTZQqbsEZnaSatmDgbWDi.OZZapMhlhfJRtEcokvdNbCQiScWH;
						sTAaIaspclPFilOHOBFsNhEeGEdM sTAaIaspclPFilOHOBFsNhEeGEdM = aspeLCvPOqtDVhuduJDIPoEjGWlF.XZfzKHaEUWDGejPVqVBtAGugtiqUA;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.cpDCzwNsSdBNnbYZSbnrnaDmjfMZ = roGEiIjeiWkRKGUxwgCSaCLyMeWKA.MBPZXWqVFFCkMsOIPtanBEDElLBY;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.qGEboQjQFiJcezsXeJrjfiMjoQpR = false;
						try
						{
							clBaIoApuOvKLfQgxuHSQRtxeIxHA.dqAAZfnZoPQnUJuWZpjQzprAAANkA = roGEiIjeiWkRKGUxwgCSaCLyMeWKA.ktZXXPvdLDOAToJFoNWkhPbeIqgu;
						}
						catch (Exception)
						{
							clBaIoApuOvKLfQgxuHSQRtxeIxHA.dqAAZfnZoPQnUJuWZpjQzprAAANkA = 0;
						}
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.eKPGFOcFPlOtHErqouZhkojiFTgT = sTAaIaspclPFilOHOBFsNhEeGEdM.gEsUMnGYPXDjZmCfePvHTCCmDjSj;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.vLaaBgaKFLQczokgcihjAkbcGHeaA = sTAaIaspclPFilOHOBFsNhEeGEdM.mDqitlJAISucWInEhPjQZCbJEMooA;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.CBmhutjnHvvvUjSRESwYPSFtEPZp = sTAaIaspclPFilOHOBFsNhEeGEdM.FIihGGXMHPGyYoXlfGAENcLCBegAA;
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.DXBKigFPgPdhrFuvzkDnqmxmYZtRA = new DirectInputControllerExtension(yddwGWVyTZQqbsEZnaSatmDgbWDi, aspeLCvPOqtDVhuduJDIPoEjGWlF);
						this.jvpRHXDjRjnOXBFFMnrtmozmemFE(clBaIoApuOvKLfQgxuHSQRtxeIxHA, roGEiIjeiWkRKGUxwgCSaCLyMeWKA, out clBaIoApuOvKLfQgxuHSQRtxeIxHA.bSMRHFfoFyzHVohLXSOhnQNOtwsV);
						try
						{
							string text2;
							try
							{
								text2 = roGEiIjeiWkRKGUxwgCSaCLyMeWKA.VdMGFabTykCobQiZWcidgCWddSkNA;
							}
							catch
							{
								text2 = clBaIoApuOvKLfQgxuHSQRtxeIxHA.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
							}
							int num;
							int num2;
							int num3;
							if (JXEbBAFpljatODqbFTZvluSDYcah.DfoJPmfQSYDbgqjElkKQgBmCdcMn((ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.CjdcgwHeocGcDSePfNNxzYBvFqapA, (ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.MBPZXWqVFFCkMsOIPtanBEDElLBY, text2) && JXEbBAFpljatODqbFTZvluSDYcah.ZpqQgLZIBUOagFLFAJVLnDrdSMKA((ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.CjdcgwHeocGcDSePfNNxzYBvFqapA, (ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.MBPZXWqVFFCkMsOIPtanBEDElLBY, text2, out num, out num2, out num3))
							{
								clBaIoApuOvKLfQgxuHSQRtxeIxHA.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.YNIFhgqDdGNWavxVzPIKbceaxqeG(num, num2, num3, JXEbBAFpljatODqbFTZvluSDYcah.VTuFXucuVovUObGpKcOtVSVaHYMcb((ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.CjdcgwHeocGcDSePfNNxzYBvFqapA, (ushort)roGEiIjeiWkRKGUxwgCSaCLyMeWKA.MBPZXWqVFFCkMsOIPtanBEDElLBY, text2));
							}
						}
						catch (Exception)
						{
						}
						if (!flag)
						{
							IList<FNtRhiSCirDcdfOZTMTcvKPZAaFl> list3 = aspeLCvPOqtDVhuduJDIPoEjGWlF.WJLoDdZorxvaJEFDDPrLArxnoat();
							if (list3 != null)
							{
								for (int k = 0; k < list3.Count; k++)
								{
									if ((list3[k].OUtsrsXsCVwyQGMEPHVlOoRzKIVC.sBylmCYTeXpjPeYiZCknlbGuAZIM & bYGAsIhhdkEOmCNYshlDnykqFKwf.Axis) != bYGAsIhhdkEOmCNYshlDnykqFKwf.All)
									{
										aspeLCvPOqtDVhuduJDIPoEjGWlF.fGNOQNBKbJKUhPARQjqxvGQqyDRT.jHmQeZQxXnFgMBweEXuDWAjhHfxR = new UbikDjzQYWZhEhzZarVlUzOdWBte(-65535, 65535);
									}
								}
							}
							aspeLCvPOqtDVhuduJDIPoEjGWlF.fGNOQNBKbJKUhPARQjqxvGQqyDRT.GCQeaWCNuAmCjIAripMKrpcFtiyEB = GMpNPpRghDcAIBioZLVEyudUylCD.Absolute;
							aspeLCvPOqtDVhuduJDIPoEjGWlF.gwaGtthdWKyEtkRFermvuuOEPuAb(this.tPoFIPBstEDkmEtQbWxKLjCzAetF, tovtskXnaCKTlymFyNefVPofzIev.NonExclusive | tovtskXnaCKTlymFyNefVPofzIev.Background);
							aspeLCvPOqtDVhuduJDIPoEjGWlF.HDcgSLZWcnDUahauQaVjuuSRFttBA();
						}
						list.Add(new EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA(clBaIoApuOvKLfQgxuHSQRtxeIxHA, yddwGWVyTZQqbsEZnaSatmDgbWDi));
					}
				}
				catch (Exception)
				{
				}
			}
			IL_0381:;
		}
		return list;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0000298C File Offset: 0x00000B8C
	private void fMjeikYxoUFlxINkFFgQQPXrsjwg()
	{
		this.OfUDnxZddsOZPRSWNiqttfbSEyox(this.rSIkxHTQpYutWaHMgtSAjWKaWuCj());
	}

	// Token: 0x0600005C RID: 92 RVA: 0x0001007C File Offset: 0x0000E27C
	private void OfUDnxZddsOZPRSWNiqttfbSEyox(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA> A_1)
	{
		List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> list = new List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA>();
		this.TvJLkfPEUipQWXSvqqvzDGUqdAlbA = 0;
		int num = ((A_1 != null) ? A_1.Count : 0);
		for (int i = 0; i < num; i++)
		{
			if (A_1[i] != null && A_1[i].mfzThJBopfpfZsHnazMrDDYERenR)
			{
				try
				{
					EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA gykiuQTjKNfHXEPpHFSFfXSEdPrdb = A_1[i].GYKIuQTjKNfHXEPpHFSFfXSEdPrdb;
					gykiuQTjKNfHXEPpHFSFfXSEdPrdb.fieCUlZBQKvtmHWwvUUyRKYFilMA();
					if (gykiuQTjKNfHXEPpHFSFfXSEdPrdb.OWOREksjiZQapHLmjAapSbSeGvez)
					{
						this.TvJLkfPEUipQWXSvqqvzDGUqdAlbA++;
					}
					list.Add(gykiuQTjKNfHXEPpHFSFfXSEdPrdb);
				}
				catch (Exception)
				{
				}
			}
		}
		this.rNoQoUCcGeahWkmPdgzQeeYLmJKdb.rQXDOwDZfgMjwlpJKPSSbaIubnlo(this.TvJLkfPEUipQWXSvqqvzDGUqdAlbA);
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> tmpacopRPvzTkyQfhbffOcmnHToI = this.TMPacopRPvzTkyQfhbffOcmnHToI;
			int num2 = this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA;
			int count = list.Count;
			this.BJFxYFIqjEFqJZkOrcggRMqjmkTX(num2, count, tmpacopRPvzTkyQfhbffOcmnHToI, list);
			for (int j = 0; j < count; j++)
			{
				if (this._UpdateControllerInfoEvent != null)
				{
					this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(list[j]));
				}
			}
			this.CYObuOfhOsefxxeuXgKOSdptNxkF(tmpacopRPvzTkyQfhbffOcmnHToI, list, false);
			this.CYObuOfhOsefxxeuXgKOSdptNxkF(list, tmpacopRPvzTkyQfhbffOcmnHToI, true);
			this.ApLARccMwJhISXYFDxldmdHgvWtcA(list, tmpacopRPvzTkyQfhbffOcmnHToI);
			this.TMPacopRPvzTkyQfhbffOcmnHToI = list;
			this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA = list.Count;
		}
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000101C8 File Offset: 0x0000E3C8
	private void jvpRHXDjRjnOXBFFMnrtmozmemFE(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1, RoGEiIjeiWkRKGUxwgCSaCLyMeWKA A_2, out string A_3)
	{
		A_3 = string.Empty;
		if (A_1 == null || A_2 == null)
		{
			return;
		}
		string text = MYFnQmfMcmbWWRjcEvOsFLxSBBES.nryAWYHZxTRsZaZSypEzOxDZurRLA(A_2.DtwCsaSUUekiyUMIbLVnHnMtvROk);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			aOHWZfdKkImSiOoDYWsieVbLXKZd aOHWZfdKkImSiOoDYWsieVbLXKZd = hgzekWQVyKgEgvpgmFoybUWIvOxqA.VTPxdTVYpoGSrDzamgnoegvSkxIf(text.ToLower(CultureInfo.InvariantCulture));
			if (aOHWZfdKkImSiOoDYWsieVbLXKZd != null)
			{
				A_1.OWOREksjiZQapHLmjAapSbSeGvez = aOHWZfdKkImSiOoDYWsieVbLXKZd.vcZuztSPdZUEcboSZeJAgUBCRaBqA;
				A_1.WpaazENZVHWalpkzhWgiXJTzORnh = aOHWZfdKkImSiOoDYWsieVbLXKZd.TrCusDKGGhQuVZJIEObrBtXOmBRN;
				A_3 = zxuFylshEAOnIzBbUlZApOVRqrrB.DYWeSpkkKGhLfYvTzHzwkuvAiWqFA(aOHWZfdKkImSiOoDYWsieVbLXKZd, A_1.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA, A_1.BUkVGCVLFWiSjoGtUnQCMNTpOQUm, A_1.WpaazENZVHWalpkzhWgiXJTzORnh);
				aOHWZfdKkImSiOoDYWsieVbLXKZd.Dispose();
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600005E RID: 94 RVA: 0x0001025C File Offset: 0x0000E45C
	private void iSdEBANbbLcWyvhkMCWudwTDlfqq()
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			for (int i = 0; i < this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA; i++)
			{
				try
				{
					EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
					if (clBaIoApuOvKLfQgxuHSQRtxeIxHA != null)
					{
						if (clBaIoApuOvKLfQgxuHSQRtxeIxHA.ZiHiPccmUjQzufVFUpHhtBijLAo())
						{
							if (this.HPEOeMbeoGjcISJugXDLrfCQIpfAA == null || !clBaIoApuOvKLfQgxuHSQRtxeIxHA.qGEboQjQFiJcezsXeJrjfiMjoQpR)
							{
								clBaIoApuOvKLfQgxuHSQRtxeIxHA.Update();
							}
						}
					}
				}
				catch
				{
				}
			}
		}
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000102E8 File Offset: 0x0000E4E8
	private IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> qfffMVltdfqRwctVOdFlhKpUoptk()
	{
		IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> list2;
		try
		{
			IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> list = this.cZPgaEBectqKfKPEEiBTpepwSQdC.cCyHCEgxzSJStpYXFUOpalwHDACIA(YAwIrbcXHerGohGqNHmSbWuVpsFgA.GameControl, yAKobDdHytGnTBMfVqMedHQnyyyH.AttachedOnly);
			this.ZDcnyDmZzgsJAZOIKCKkLmJjSoxQ = ((list != null) ? list.Count : 0);
			list2 = list;
		}
		catch
		{
			Logger.LogError("Error getting devices from Direct Input!");
			this.ZDcnyDmZzgsJAZOIKCKkLmJjSoxQ = 0;
			list2 = EmptyObjects<yddwGWVyTZQqbsEZnaSatmDgbWDi>.EmptyReadOnlyIListT;
		}
		return list2;
	}

	// Token: 0x06000060 RID: 96 RVA: 0x0000299A File Offset: 0x00000B9A
	private void azSagwZdefVpTHmqbTzKmXIEQBOs()
	{
		this.cZPgaEBectqKfKPEEiBTpepwSQdC.cCyHCEgxzSJStpYXFUOpalwHDACIA();
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00010344 File Offset: 0x0000E544
	private void BJFxYFIqjEFqJZkOrcggRMqjmkTX(int A_1, int A_2, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_3, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_4)
	{
		if (A_2 > 0)
		{
			A_4.Sort(new Comparison<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA>(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA.KChdCTAADjNHvfyglUEMpGFphlbR));
		}
		if (A_1 > 0 && A_2 > 0)
		{
			this.ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(A_2, A_4, A_1, A_3, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii.Exact);
		}
		this.PmDFFbNAzduYaUAbZrFKQvNaCqgp(A_2, A_4, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii.Exact);
		for (int i = 0; i < A_2; i++)
		{
			EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA = A_4[i];
			if (clBaIoApuOvKLfQgxuHSQRtxeIxHA != null && clBaIoApuOvKLfQgxuHSQRtxeIxHA.inputManagerId < 0)
			{
				clBaIoApuOvKLfQgxuHSQRtxeIxHA.inputManagerId = this.cIpYNLYhqlDUiVgzbiDzIsxORFSc(A_4);
				clBaIoApuOvKLfQgxuHSQRtxeIxHA.rewiredId = this.xcTaXXCfLnyJMShHyXhtBSfbRnlq.Invoke();
				this.YhGzsVicSfhNIzvszkSdZVijENzW.komNLSdnoDSAkJNcIZlntxZqTEgc(clBaIoApuOvKLfQgxuHSQRtxeIxHA);
			}
		}
		A_4.Sort(new Comparison<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA>(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA.vJdxDPqeACHMRkXXcDQlWOHHxbbh));
	}

	// Token: 0x06000062 RID: 98 RVA: 0x000103EC File Offset: 0x0000E5EC
	private void aweVsuniXFqzZnEZPqRAsBXQsTTS(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_1, int A_2, int A_3)
	{
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (i != A_2 && A_1[i] != null && A_1[i].inputManagerId == A_3)
			{
				A_1[i].inputManagerId = -1;
			}
		}
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00010438 File Offset: 0x0000E638
	private bool oXLLQYRzBFTwtPGRclprncDTZKBI(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_1, int A_2)
	{
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (A_1[i] != null && A_1[i].inputManagerId == A_2)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00010474 File Offset: 0x0000E674
	private int cIpYNLYhqlDUiVgzbiDzIsxORFSc(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_1)
	{
		int num = 0;
		for (;;)
		{
			bool flag = false;
			int count = A_1.Count;
			for (int i = 0; i < count; i++)
			{
				if (A_1[i] != null && A_1[i].inputManagerId == num)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			num++;
		}
		return num;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000104C0 File Offset: 0x0000E6C0
	private bool mNUFewIILoEjgRnezKrhuvWTUQurA(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_1, int A_2)
	{
		if (A_1 == null)
		{
			return false;
		}
		for (int i = 0; i < A_1.Count; i++)
		{
			if (A_1[i].rewiredId == A_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000104F8 File Offset: 0x0000E6F8
	private void ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(int A_1, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_2, int A_3, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_4, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii A_5)
	{
		int num = ((A_5 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii.Exact) ? 2 : 1);
		for (int i = 0; i < A_1; i++)
		{
			EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA = A_2[i];
			if (clBaIoApuOvKLfQgxuHSQRtxeIxHA != null && clBaIoApuOvKLfQgxuHSQRtxeIxHA.inputManagerId < 0)
			{
				for (int j = 0; j < A_3; j++)
				{
					EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA2 = A_4[j];
					if (clBaIoApuOvKLfQgxuHSQRtxeIxHA2 != null && !this.mNUFewIILoEjgRnezKrhuvWTUQurA(A_2, clBaIoApuOvKLfQgxuHSQRtxeIxHA2.rewiredId) && clBaIoApuOvKLfQgxuHSQRtxeIxHA.LrvgZEEhMQoBSdAXkctlUzMpepINb(clBaIoApuOvKLfQgxuHSQRtxeIxHA2) >= num)
					{
						clBaIoApuOvKLfQgxuHSQRtxeIxHA.pMIIUYfsWNathqBSSRPzYKUyZDkk(clBaIoApuOvKLfQgxuHSQRtxeIxHA2);
						this.YhGzsVicSfhNIzvszkSdZVijENzW.komNLSdnoDSAkJNcIZlntxZqTEgc(clBaIoApuOvKLfQgxuHSQRtxeIxHA);
					}
				}
			}
		}
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00010578 File Offset: 0x0000E778
	private void PmDFFbNAzduYaUAbZrFKQvNaCqgp(int A_1, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_2, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii A_3)
	{
		for (int i = 0; i < A_1; i++)
		{
			EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA = A_2[i];
			if (clBaIoApuOvKLfQgxuHSQRtxeIxHA != null && clBaIoApuOvKLfQgxuHSQRtxeIxHA.inputManagerId < 0)
			{
				EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.fSWyjNdSEekFgeFigaBbryWLcZjV fSWyjNdSEekFgeFigaBbryWLcZjV = null;
				foreach (EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.fSWyjNdSEekFgeFigaBbryWLcZjV fSWyjNdSEekFgeFigaBbryWLcZjV2 in this.YhGzsVicSfhNIzvszkSdZVijENzW.rYiCClMHfoydDwNAFkHxSVytTbWC(clBaIoApuOvKLfQgxuHSQRtxeIxHA, A_3))
				{
					if (!this.mNUFewIILoEjgRnezKrhuvWTUQurA(A_2, fSWyjNdSEekFgeFigaBbryWLcZjV2.JtAZiexNuNvGtSRbRsrHsBDmWBhy) && fSWyjNdSEekFgeFigaBbryWLcZjV2.PfwKbTEpbdxoXszOPVZgLCTFCVVh >= 0)
					{
						fSWyjNdSEekFgeFigaBbryWLcZjV = fSWyjNdSEekFgeFigaBbryWLcZjV2;
						break;
					}
				}
				if (fSWyjNdSEekFgeFigaBbryWLcZjV != null)
				{
					int num = fSWyjNdSEekFgeFigaBbryWLcZjV.PfwKbTEpbdxoXszOPVZgLCTFCVVh;
					if (!this.oXLLQYRzBFTwtPGRclprncDTZKBI(A_2, num))
					{
						num = this.cIpYNLYhqlDUiVgzbiDzIsxORFSc(A_2);
						fSWyjNdSEekFgeFigaBbryWLcZjV.PfwKbTEpbdxoXszOPVZgLCTFCVVh = num;
					}
					clBaIoApuOvKLfQgxuHSQRtxeIxHA.inputManagerId = num;
					clBaIoApuOvKLfQgxuHSQRtxeIxHA.rewiredId = fSWyjNdSEekFgeFigaBbryWLcZjV.JtAZiexNuNvGtSRbRsrHsBDmWBhy;
					this.YhGzsVicSfhNIzvszkSdZVijENzW.komNLSdnoDSAkJNcIZlntxZqTEgc(clBaIoApuOvKLfQgxuHSQRtxeIxHA);
				}
			}
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000029A8 File Offset: 0x00000BA8
	private void yYKAfeAzGmhtUEvOaCFJaOsdGTAnc()
	{
		if (this.GnUbtusobQcueMjFbejZaeghmJuq)
		{
			this.AdaSNRzMPcXVgKKmpWnKRuytpnin();
		}
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn.gzIIkMaidHPMuPBlPQsddPfxxIuE && this.vjnGWkPTyyuSROLeXgGRquFPbkMn.sCJPasdRFrnpnyaagiOrgFhXeJCIA())
		{
			this.LzIAbOSochCsEcBgusKUvfVAtbZi(this.vjnGWkPTyyuSROLeXgGRquFPbkMn.NBVgnobfqBhwNsXzcCxgJUycoAVE);
		}
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000029E3 File Offset: 0x00000BE3
	private void AdaSNRzMPcXVgKKmpWnKRuytpnin()
	{
		this.GnUbtusobQcueMjFbejZaeghmJuq = false;
		if (this.vjnGWkPTyyuSROLeXgGRquFPbkMn.gzIIkMaidHPMuPBlPQsddPfxxIuE)
		{
			return;
		}
		this.vjnGWkPTyyuSROLeXgGRquFPbkMn.VfwQnlbFhenbWmsaMZNkbKAbsjJe();
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00002A06 File Offset: 0x00000C06
	private void LzIAbOSochCsEcBgusKUvfVAtbZi(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA> A_1)
	{
		if (this.ocLYVpcTbvDiTKYhwsGHPmxJaHai(EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA.DShEcoLQUCBamcKpfwQUSAYXMdRrA(A_1)))
		{
			this.OfUDnxZddsOZPRSWNiqttfbSEyox(A_1);
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x0001065C File Offset: 0x0000E85C
	private bool ocLYVpcTbvDiTKYhwsGHPmxJaHai(IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> A_1)
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			int count = A_1.Count;
			for (int i = 0; i < count; i++)
			{
				if (A_1[i] != null && !this.hrkEdmEgeLpglGLqjHWDLKmupsVv(A_1[i].bqtgEgdBrJZwTjmTbLNqxzFWmJNO))
				{
					return true;
				}
			}
			int count2 = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
			for (int j = 0; j < count2; j++)
			{
				if (this.TMPacopRPvzTkyQfhbffOcmnHToI[j] != null && !this.OdcWVXOgGzrJFmlLSaLtVrCWwuij(A_1, this.TMPacopRPvzTkyQfhbffOcmnHToI[j].instanceGuid))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00010714 File Offset: 0x0000E914
	private bool hrkEdmEgeLpglGLqjHWDLKmupsVv(Guid A_1)
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			int count = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i] != null && this.TMPacopRPvzTkyQfhbffOcmnHToI[i].instanceGuid == A_1)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00010790 File Offset: 0x0000E990
	private bool OdcWVXOgGzrJFmlLSaLtVrCWwuij(IList<yddwGWVyTZQqbsEZnaSatmDgbWDi> A_1, Guid A_2)
	{
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (A_1[i] != null && A_1[i].bqtgEgdBrJZwTjmTbLNqxzFWmJNO == A_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x000107D0 File Offset: 0x0000E9D0
	private void CYObuOfhOsefxxeuXgKOSdptNxkF(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_1, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_2, bool A_3)
	{
		if (A_1 == null)
		{
			return;
		}
		int num = ((A_1 != null) ? A_1.Count : 0);
		int num2 = ((A_2 != null) ? A_2.Count : 0);
		for (int i = 0; i < num; i++)
		{
			EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA = A_1[i];
			if (clBaIoApuOvKLfQgxuHSQRtxeIxHA != null)
			{
				bool flag = false;
				if (A_2 != null)
				{
					for (int j = 0; j < num2; j++)
					{
						EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA clBaIoApuOvKLfQgxuHSQRtxeIxHA2 = A_2[j];
						if (clBaIoApuOvKLfQgxuHSQRtxeIxHA2 != null && clBaIoApuOvKLfQgxuHSQRtxeIxHA.instanceGuid == clBaIoApuOvKLfQgxuHSQRtxeIxHA2.instanceGuid)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this.qTgfqstOHykmuAJBmjBHyLnSiaaEA(A_1[i], A_3);
				}
			}
		}
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00002A1D File Offset: 0x00000C1D
	private void qTgfqstOHykmuAJBmjBHyLnSiaaEA(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1, bool A_2)
	{
		if (A_2)
		{
			if (this._DeviceConnectedEvent != null)
			{
				this._DeviceConnectedEvent.Invoke(A_1.ToBridgedController());
				return;
			}
		}
		else if (this._DeviceDisconnectedEvent != null)
		{
			this._DeviceDisconnectedEvent.Invoke(A_1.ToControllerDisconnectedEventArgs());
		}
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00010864 File Offset: 0x0000EA64
	private bool UMnIwLAUwluCPWblIMGZjkURpJLU()
	{
		int num = this.cZPgaEBectqKfKPEEiBTpepwSQdC.zQnVwiRUcQsYlRZNwQuBGAbTfqsCA(YAwIrbcXHerGohGqNHmSbWuVpsFgA.GameControl, yAKobDdHytGnTBMfVqMedHQnyyyH.AttachedOnly);
		if (this.ZDcnyDmZzgsJAZOIKCKkLmJjSoxQ != num)
		{
			this.ZDcnyDmZzgsJAZOIKCKkLmJjSoxQ = num;
			return true;
		}
		return this.TvJLkfPEUipQWXSvqqvzDGUqdAlbA > 0 && this.rNoQoUCcGeahWkmPdgzQeeYLmJKdb.BOJCdRQFGfjmqdevNmigazXMkxQG();
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000108AC File Offset: 0x0000EAAC
	private void ApLARccMwJhISXYFDxldmdHgvWtcA(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_1, List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> A_2)
	{
		if (A_2 == null)
		{
			return;
		}
		for (int i = 0; i < A_2.Count; i++)
		{
			if (A_2[i] != null && (A_1 == null || !A_1.Contains(A_2[i])))
			{
				A_2[i].GrwGosUQDXkAAFogxIRNahwqTVnCA();
			}
		}
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00002A55 File Offset: 0x00000C55
	[Conditional("DEBUGTHIS")]
	private void QBxeitclIYuqknwktdKCrdTOQCPJA(string A_1)
	{
		Logger.Log(A_1);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00002A5D File Offset: 0x00000C5D
	[CompilerGenerated]
	private List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA> ZSqVVYjqigNzhwCdKsOztzYmNxvn()
	{
		return this.rSIkxHTQpYutWaHMgtSAjWKaWuCj();
	}

	// Token: 0x04000030 RID: 48
	private const YAwIrbcXHerGohGqNHmSbWuVpsFgA uIZbitkVKJRFyqIRUjFMaOXJQihf = YAwIrbcXHerGohGqNHmSbWuVpsFgA.GameControl;

	// Token: 0x04000031 RID: 49
	private const yAKobDdHytGnTBMfVqMedHQnyyyH jtDhsVGYiPeNpwgjmwEIJZzfWiNv = yAKobDdHytGnTBMfVqMedHQnyyyH.AttachedOnly;

	// Token: 0x04000032 RID: 50
	private IntPtr tPoFIPBstEDkmEtQbWxKLjCzAetF;

	// Token: 0x04000033 RID: 51
	private byvVUBNcCwiOuAjAkDeRcCOKUYisA cZPgaEBectqKfKPEEiBTpepwSQdC;

	// Token: 0x04000034 RID: 52
	private List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA> TMPacopRPvzTkyQfhbffOcmnHToI;

	// Token: 0x04000035 RID: 53
	private int kXMRqfdmcUEwKxGEJhDHCuYobzdEA;

	// Token: 0x04000036 RID: 54
	private EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk YhGzsVicSfhNIzvszkSdZVijENzW;

	// Token: 0x04000037 RID: 55
	private bool GnUbtusobQcueMjFbejZaeghmJuq;

	// Token: 0x04000038 RID: 56
	private pdZbsYKWMsxxUIWtRSmSPbWHFntHA aRiTpHxBTgqXBIXpCOVsrKllNmhW;

	// Token: 0x04000039 RID: 57
	private UpdateLoopSetting URoxqGBAizqeAVczxDeikiSPTilz;

	// Token: 0x0400003A RID: 58
	private Action<int, ControllerDataUpdater> BEygXQBvOAjKWDVvJHFwhTPApeGv;

	// Token: 0x0400003B RID: 59
	private PlatformInputManager TnWAvlkrAgGUuQqXdFQMVnshCFLhA;

	// Token: 0x0400003C RID: 60
	private TimerRealTime QKXWSHlIjnlQTdhWDUrQkYPIgCJf;

	// Token: 0x0400003D RID: 61
	private OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool> IdPssBMexreeKKcNNDnWoiQvrzMZ;

	// Token: 0x0400003E RID: 62
	private EKrFWWeboKDNhytmmvYsVkYAdgxJA.FcqJHrHPDcNruunpQMyTzBiJXwLh rNoQoUCcGeahWkmPdgzQeeYLmJKdb;

	// Token: 0x0400003F RID: 63
	private int TvJLkfPEUipQWXSvqqvzDGUqdAlbA;

	// Token: 0x04000040 RID: 64
	private int ZDcnyDmZzgsJAZOIKCKkLmJjSoxQ;

	// Token: 0x04000041 RID: 65
	private OIdhVqgnqKAGkyMQixLtMZRmyovQA<List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA>> vjnGWkPTyyuSROLeXgGRquFPbkMn;

	// Token: 0x04000042 RID: 66
	private readonly object XyszFQmrKbCisSnvXBWvqTBDYvbQ = new object();

	// Token: 0x04000043 RID: 67
	private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

	// Token: 0x04000044 RID: 68
	private Func<int> xcTaXXCfLnyJMShHyXhtBSfbRnlq;

	// Token: 0x0200000A RID: 10
	private class ClBaIoApuOvKLfQgxuHSQRtxeIxHA : IInputManagerJoystick, IInputManagerJoystickPublic
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002A65 File Offset: 0x00000C65
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002A6D File Offset: 0x00000C6D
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002A76 File Offset: 0x00000C76
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002A7E File Offset: 0x00000C7E
		[CustomObfuscation(rename = false)]
		public int inputManagerId
		{
			get
			{
				return this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM;
			}
			set
			{
				this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002A87 File Offset: 0x00000C87
		[CustomObfuscation(rename = false)]
		public string name
		{
			get
			{
				if (this.AkLADYodXJnJGGPNhOSasrseqMjB != "Unknown Controller")
				{
					return this.AkLADYodXJnJGGPNhOSasrseqMjB;
				}
				if (this.OWOREksjiZQapHLmjAapSbSeGvez && !string.IsNullOrEmpty(this.WpaazENZVHWalpkzhWgiXJTzORnh))
				{
					return this.WpaazENZVHWalpkzhWgiXJTzORnh;
				}
				return this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000108F8 File Offset: 0x0000EAF8
		[CustomObfuscation(rename = false)]
		public long? systemId
		{
			get
			{
				if (this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM < 0)
				{
					return default(long?);
				}
				return new long?((long)this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002AC4 File Offset: 0x00000CC4
		[CustomObfuscation(rename = false)]
		public int unityId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002AC7 File Offset: 0x00000CC7
		[CustomObfuscation(rename = false)]
		public Controller.Extension extension
		{
			get
			{
				return this.DXBKigFPgPdhrFuvzkDnqmxmYZtRA;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002ACF File Offset: 0x00000CCF
		[CustomObfuscation(rename = false)]
		public Guid instanceGuid
		{
			get
			{
				return this.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00002AD7 File Offset: 0x00000CD7
		[CustomObfuscation(rename = false)]
		public Guid persistentGuid
		{
			get
			{
				return this.instanceGuid;
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002987 File Offset: 0x00000B87
		[CustomObfuscation(rename = false)]
		public void SetVibration(float amount, int motorIndex)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002987 File Offset: 0x00000B87
		[CustomObfuscation(rename = false)]
		public void StopVibration()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002ADF File Offset: 0x00000CDF
		public ClBaIoApuOvKLfQgxuHSQRtxeIxHA(EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE A_1, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_2)
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA = A_1;
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_2;
			this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM = -1;
			this.WMKCnXERvzDnEvOcgjagIFpCogBW = -1;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00010924 File Offset: 0x0000EB24
		public void fieCUlZBQKvtmHWwvUUyRKYFilMA()
		{
			string bukVGCVLFWiSjoGtUnQCMNTpOQUm = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			Guid guid = this.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA;
			this.DmlvSedybaMfEvHfhDtNeQAqAEPGb = MiscTools.CreateGuidHashSHA1(bukVGCVLFWiSjoGtUnQCMNTpOQUm + guid.ToString());
			this.tpebtbBxFLdcINgrNNuqButCThFL = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			this.ykztSRapGmpeVgLamZAuBXKRdFCT = this.vLaaBgaKFLQczokgcihjAkbcGHeaA + this.CBmhutjnHvvvUjSRESwYPSFtEPZp * 8;
			this.GOFgEzQGyWTfRFJLutEjeqRbSBXk();
			this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.hardwareMapIdentifier.guid;
			this.AkLADYodXJnJGGPNhOSasrseqMjB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.controllerName;
			this.xRXanawxgBfxcpWcTGUgoEqgkUbA = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB == Guid.Empty;
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv = new float[this.tpebtbBxFLdcINgrNNuqButCThFL];
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL = new bool[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.TEwYjEDbzZjYZDEuYEctwKefaomS();
			this.Update();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000109F8 File Offset: 0x0000EBF8
		public void pMIIUYfsWNathqBSSRPzYKUyZDkk(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM = A_1.ZEbHYxeYaqDBCLJkXFRWHXPQqujM;
			this.WMKCnXERvzDnEvOcgjagIFpCogBW = A_1.WMKCnXERvzDnEvOcgjagIFpCogBW;
			for (int i = 0; i < MathTools.Min(this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL.Length, A_1.oJiNpnWIKkgvVZbYcgkQpfhdCdVL.Length); i++)
			{
				this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[i] = A_1.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[i];
			}
			for (int j = 0; j < MathTools.Min(this.AVYDYKpOclvlYpRHMUhMqUPLvHBv.Length, A_1.AVYDYKpOclvlYpRHMUhMqUPLvHBv.Length); j++)
			{
				this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[j] = A_1.AVYDYKpOclvlYpRHMUhMqUPLvHBv[j];
			}
			this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = A_1.ILBfBmhpjbWbHVkbDhreDSFmGHJd;
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.pMIIUYfsWNathqBSSRPzYKUyZDkk(A_1.jzOOmXPtIeNEQBbpIhhgBcAdWihCA);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		[CustomObfuscation(rename = false)]
		public void Update()
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.HOCTOnJCEBwbAFHAZCrpWwdoPHpT();
			bool[] array = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.MpzEAQZZCWSpuxlHyZGXVeatChUh;
			int[] zbfNUwrpptIoAuxSXPbkLOAvdECp = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.zbfNUwrpptIoAuxSXPbkLOAvdECp;
			this.FYQGHQTzShsfzcxmrQDHTatNLkCA(array, zbfNUwrpptIoAuxSXPbkLOAvdECp);
			this.kPgCAIisZCleKjytYcMeUvQgXrdL(array, zbfNUwrpptIoAuxSXPbkLOAvdECp);
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.hEryEwIVTamTfyRLtNPHKsRXUgIH();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00010AF0 File Offset: 0x0000ECF0
		[CustomObfuscation(rename = false)]
		public void FillData(ControllerDataUpdater dataUpdater)
		{
			if (this.tpebtbBxFLdcINgrNNuqButCThFL != dataUpdater.axisCount || this.ykztSRapGmpeVgLamZAuBXKRdFCT != dataUpdater.buttonCount)
			{
				throw new Exception("This controller signature does not match the data object!");
			}
			for (int i = 0; i < this.tpebtbBxFLdcINgrNNuqButCThFL; i++)
			{
				dataUpdater.axisValues[i] = this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[i];
			}
			for (int j = 0; j < this.ykztSRapGmpeVgLamZAuBXKRdFCT; j++)
			{
				dataUpdater.buttonValues[j] = this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[j];
			}
			if (this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && !dataUpdater.hasReceivedInput)
			{
				dataUpdater.hasReceivedInput = true;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00010B80 File Offset: 0x0000ED80
		public int LrvgZEEhMQoBSdAXkctlUzMpepINb(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1)
		{
			if (A_1.WMKCnXERvzDnEvOcgjagIFpCogBW == this.WMKCnXERvzDnEvOcgjagIFpCogBW)
			{
				return 2;
			}
			if (this.eKPGFOcFPlOtHErqouZhkojiFTgT != A_1.eKPGFOcFPlOtHErqouZhkojiFTgT)
			{
				return 0;
			}
			if (this.vLaaBgaKFLQczokgcihjAkbcGHeaA != A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA)
			{
				return 0;
			}
			if (this.CBmhutjnHvvvUjSRESwYPSFtEPZp != A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp)
			{
				return 0;
			}
			if (A_1.instanceGuid == this.instanceGuid)
			{
				return 2;
			}
			if (A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb == this.DmlvSedybaMfEvHfhDtNeQAqAEPGb)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00010BF8 File Offset: 0x0000EDF8
		private BridgedControllerHWInfo AlOBaihKsgEooBEKIMoHBerMcLbiA()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedControllerHWInfo);
			return bridgedControllerHWInfo;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00010C14 File Offset: 0x0000EE14
		[CustomObfuscation(rename = false)]
		public BridgedController ToBridgedController()
		{
			BridgedController bridgedController = new BridgedController();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedController);
			return bridgedController;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002B03 File Offset: 0x00000D03
		[CustomObfuscation(rename = false)]
		public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
		{
			return new ControllerDisconnectedEventArgs(this.WMKCnXERvzDnEvOcgjagIFpCogBW);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00010C30 File Offset: 0x0000EE30
		public bool ZiHiPccmUjQzufVFUpHhtBijLAo()
		{
			bool flag;
			try
			{
				this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BDyIeLcoPpmBpQmzWFOjCujhbkgVA.klbvRaDBuadodIBhLtWLOaVNhzRcA();
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00010C68 File Offset: 0x0000EE68
		public void HDcgSLZWcnDUahauQaVjuuSRFttBA()
		{
			try
			{
				if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BDyIeLcoPpmBpQmzWFOjCujhbkgVA != null)
				{
					this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BDyIeLcoPpmBpQmzWFOjCujhbkgVA.HDcgSLZWcnDUahauQaVjuuSRFttBA();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00010CA8 File Offset: 0x0000EEA8
		public void IdSBLDJadUwIrOcrBdgWsJCKNlfpA()
		{
			try
			{
				if (this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BDyIeLcoPpmBpQmzWFOjCujhbkgVA != null)
				{
					this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.BDyIeLcoPpmBpQmzWFOjCujhbkgVA.IdSBLDJadUwIrOcrBdgWsJCKNlfpA();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00010CE8 File Offset: 0x0000EEE8
		private void FYQGHQTzShsfzcxmrQDHTatNLkCA(bool[] A_1, int[] A_2)
		{
			if (this.tpebtbBxFLdcINgrNNuqButCThFL <= 0)
			{
				return;
			}
			InputPlatform platform = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map.platform;
			if (platform == InputPlatform.WindowsRawInput)
			{
				HardwareJoystickMap.Platform_RawInput_Base.Axis[] axes_orig = ((HardwareJoystickMap.Platform_RawInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Axes_orig;
				if (axes_orig == null)
				{
					return;
				}
				for (int i = 0; i < axes_orig.Length; i++)
				{
					this.WNOGLtbkvpNVldoVJmaVqwJtxyhtB(axes_orig[i], i, A_1, A_2);
				}
				return;
			}
			else
			{
				if (platform != InputPlatform.WindowsDirectInput)
				{
					return;
				}
				HardwareJoystickMap.Platform_DirectInput_Base.Axis[] axes_orig2 = ((HardwareJoystickMap.Platform_DirectInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Axes_orig;
				if (axes_orig2 == null)
				{
					return;
				}
				for (int j = 0; j < axes_orig2.Length; j++)
				{
					this.WNOGLtbkvpNVldoVJmaVqwJtxyhtB(axes_orig2[j], j, A_1, A_2);
				}
				return;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00010D88 File Offset: 0x0000EF88
		private void kPgCAIisZCleKjytYcMeUvQgXrdL(bool[] A_1, int[] A_2)
		{
			if (this.ykztSRapGmpeVgLamZAuBXKRdFCT <= 0)
			{
				return;
			}
			InputPlatform platform = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map.platform;
			if (platform == InputPlatform.WindowsRawInput)
			{
				HardwareJoystickMap.Platform_RawInput_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_RawInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
				if (buttons_orig == null)
				{
					return;
				}
				for (int i = 0; i < buttons_orig.Length; i++)
				{
					this.QALJPEjAgGHkIANhTsObisGUXEfqA(buttons_orig[i], i, A_1, A_2);
				}
				return;
			}
			else
			{
				if (platform != InputPlatform.WindowsDirectInput)
				{
					return;
				}
				HardwareJoystickMap.Platform_DirectInput_Base.Button[] buttons_orig2 = ((HardwareJoystickMap.Platform_DirectInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
				if (buttons_orig2 == null)
				{
					return;
				}
				for (int j = 0; j < buttons_orig2.Length; j++)
				{
					this.QALJPEjAgGHkIANhTsObisGUXEfqA(buttons_orig2[j], j, A_1, A_2);
				}
				return;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00010E28 File Offset: 0x0000F028
		private void WNOGLtbkvpNVldoVJmaVqwJtxyhtB(HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base A_1, int A_2, bool[] A_3, int[] A_4)
		{
			if (A_2 >= this.tpebtbBxFLdcINgrNNuqButCThFL)
			{
				throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
			}
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[A_2] = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1, A_3, A_4);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[A_2] != 0f)
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00010E7C File Offset: 0x0000F07C
		private void QALJPEjAgGHkIANhTsObisGUXEfqA(HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base A_1, int A_2, bool[] A_3, int[] A_4)
		{
			if (A_2 >= this.ykztSRapGmpeVgLamZAuBXKRdFCT)
			{
				throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
			}
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] = this.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1, A_3, A_4);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2])
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00010EC8 File Offset: 0x0000F0C8
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base A_1, bool[] A_2, int[] A_3)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Axis)
			{
				if (A_1.sourceAxis <= 0 || A_1.sourceAxis >= 32)
				{
					return 0f;
				}
				return this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((DirectInputAxis)A_1.sourceAxis);
			}
			else if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				int sourceButton = A_1.sourceButton;
				if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 128)
				{
					return 0f;
				}
				if (!A_2[sourceButton])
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
			else if (A_1.sourceType == HardwareElementSourceTypeWithHat.Hat)
			{
				int sourceHat = A_1.sourceHat;
				if (sourceHat < 0 || sourceHat >= this.CBmhutjnHvvvUjSRESwYPSFtEPZp || sourceHat >= 4)
				{
					return 0f;
				}
				int num2 = A_3[sourceHat];
				if (num2 < 0)
				{
					return 0f;
				}
				float num3;
				if (A_1.sourceHatDirection == AxisDirection.Horizontal)
				{
					num3 = this.aCPOgyoPsSJNEEZHvicokaKpGhJQ(num2, AxisDirection.Horizontal);
					if (A_1.sourceHatRange != AxisRange.Full)
					{
						if (A_1.sourceHatRange == AxisRange.Positive)
						{
							if (num3 < 0f)
							{
								return 0f;
							}
						}
						else if (num3 > 0f)
						{
							return 0f;
						}
					}
				}
				else
				{
					num3 = this.aCPOgyoPsSJNEEZHvicokaKpGhJQ(num2, AxisDirection.Vertical);
					if (A_1.sourceHatRange != AxisRange.Full)
					{
						if (A_1.sourceHatRange == AxisRange.Positive)
						{
							if (num3 < 0f)
							{
								return 0f;
							}
						}
						else if (num3 > 0f)
						{
							return 0f;
						}
					}
				}
				if (A_1.invert)
				{
					num3 *= -1f;
				}
				return num3;
			}
			else
			{
				if (A_1.sourceType != HardwareElementSourceTypeWithHat.Custom)
				{
					return 0f;
				}
				CustomCalculation customCalculation = A_1.customCalculation;
				if (customCalculation == null)
				{
					return 0f;
				}
				if (customCalculation.ResultType != TypeWrapper.DataType.Single)
				{
					return 0f;
				}
				HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData[] customCalculationSourceData = A_1.customCalculationSourceData;
				if (customCalculationSourceData == null)
				{
					return 0f;
				}
				for (int i = 0; i < customCalculationSourceData.Length; i++)
				{
					float num4;
					if (customCalculationSourceData[i] != null && customCalculationSourceData[i].sourceType == 1 && this.BPUMEkmSOzkNusGbotLiJwJwPoaP(customCalculationSourceData[i], out num4))
					{
						customCalculation.AddData(num4);
					}
				}
				if (!customCalculation.Process())
				{
					return 0f;
				}
				if (customCalculation.Result.type != TypeWrapper.DataType.Single)
				{
					return 0f;
				}
				return customCalculation.Result;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000110D8 File Offset: 0x0000F2D8
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(DirectInputAxis A_1)
		{
			float num;
			switch (A_1)
			{
			case DirectInputAxis.X:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
				break;
			case DirectInputAxis.Y:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.UydCBCEBwmBRSokMcVkvzNzVaAXH;
				break;
			case DirectInputAxis.Z:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.KvdfQWOaLkUCanghPmNVByMCdbns;
				break;
			case DirectInputAxis.RotationX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.RQwzJAIqnMvavaAkWzOyUIjHpPtG;
				break;
			case DirectInputAxis.RotationY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.SbduPZvGMFglOxiONPlslVWuUmII;
				break;
			case DirectInputAxis.RotationZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.BPsLWCeErQuRstItdhCRnXdVqLdq;
				break;
			case DirectInputAxis.Slider0:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.pGudsGkvABDnhKnxcHrsVeeFyYkKA[0];
				break;
			case DirectInputAxis.Slider1:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.pGudsGkvABDnhKnxcHrsVeeFyYkKA[1];
				break;
			case DirectInputAxis.VelocityX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.fDpcnahYzbcRLytsLdcQUTJPQpgRA;
				break;
			case DirectInputAxis.VelocityY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.ifDBWkCWwixQixYIxFkYoAcjolWqA;
				break;
			case DirectInputAxis.VelocityZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.ZwAGjZHtRegiDOEnyzEKcGRMbGjI;
				break;
			case DirectInputAxis.AngularVelocityX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA;
				break;
			case DirectInputAxis.AngularVelocityY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.PEgZSjXIkxDOPfiChMYQaUjuzzxA;
				break;
			case DirectInputAxis.AngularVelocityZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.mDQxWFcNRwANQpEALpKKtYtscuwT;
				break;
			case DirectInputAxis.VelocitySlider0:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[0];
				break;
			case DirectInputAxis.VelocitySlider1:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[1];
				break;
			case DirectInputAxis.AccelerationX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.LnXLbkYMjrjcBSEHZUwfGwdHUHvm;
				break;
			case DirectInputAxis.AccelerationY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.psUdqHYgrcdHUjNZeYNKqvaqgXIK;
				break;
			case DirectInputAxis.AccelerationZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.QMMhxsfNBfaNBOGVbZAwpPbGLkbN;
				break;
			case DirectInputAxis.AngularAccelerationX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.TUGbZHkSgKMSUIoUcuZibBvcUbPT;
				break;
			case DirectInputAxis.AngularAccelerationY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.fzxdRKFrYFkAXpudFEdnVKQZfYcBA;
				break;
			case DirectInputAxis.AngularAccelerationZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.UYmLBxxuHRWgafmSMHrfxPvRbHTjA;
				break;
			case DirectInputAxis.AccelerationSlider0:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.EIRJCKLHfLimhdfdtoYXCldhHTDKc[0];
				break;
			case DirectInputAxis.AccelerationSlider1:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.EIRJCKLHfLimhdfdtoYXCldhHTDKc[1];
				break;
			case DirectInputAxis.ForceX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.AZXAMSysOGSMfyoBpawTexUZmmKX;
				break;
			case DirectInputAxis.ForceY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.KvyTSOnXnLdQovIwhklaXQcYjlVKA;
				break;
			case DirectInputAxis.ForceZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.XONaCMSnXMzKgPMsDEWqIzvOKkzw;
				break;
			case DirectInputAxis.TorqueX:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.MBiqncGTRaDradHVmJRugcbgqkbI;
				break;
			case DirectInputAxis.TorqueY:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.YGZLiCytEfauGidFbtGwpcOdRLdI;
				break;
			case DirectInputAxis.TorqueZ:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.xrPHsNOpktrunBmvdLxfzgYkexmU;
				break;
			case DirectInputAxis.ForceSlider0:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.GMWhroRXhVjKsvKebgiJlVMZqPzJ[0];
				break;
			case DirectInputAxis.ForceSlider1:
				num = this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.txobrQdKkoRXEETerReKfIwEkDrlc.GMWhroRXhVjKsvKebgiJlVMZqPzJ[1];
				break;
			default:
				return 0f;
			}
			return num;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00011434 File Offset: 0x0000F634
		private bool lgCFpiFitAfPcatEBYUAIngRrzckA(HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base A_1, bool[] A_2, int[] A_3)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				if (A_1.ignoreIfButtonsActive)
				{
					for (int i = 0; i < A_1.ignoreIfButtonsActiveButtons.Length; i++)
					{
						if (A_2[A_1.ignoreIfButtonsActiveButtons[i]])
						{
							return false;
						}
					}
				}
				if (A_1.requireMultipleButtons)
				{
					bool flag = false;
					for (int j = 0; j < A_1.requiredButtons.Length; j++)
					{
						if (!A_2[A_1.requiredButtons[j]])
						{
							return false;
						}
						flag = true;
					}
					return flag;
				}
				int sourceButton = A_1.sourceButton;
				return sourceButton >= 0 && sourceButton < this.vLaaBgaKFLQczokgcihjAkbcGHeaA && sourceButton < 128 && A_2[sourceButton];
			}
			else
			{
				if (A_1.sourceType != HardwareElementSourceTypeWithHat.Axis)
				{
					if (A_1.sourceType == HardwareElementSourceTypeWithHat.Hat)
					{
						int sourceHat = A_1.sourceHat;
						if (sourceHat < 0 || sourceHat >= this.CBmhutjnHvvvUjSRESwYPSFtEPZp || sourceHat >= 4)
						{
							return false;
						}
						switch (A_1.sourceHatDirection)
						{
						case HatDirection.Up:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 0, A_1.sourceHatType);
						case HatDirection.Right:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 2, A_1.sourceHatType);
						case HatDirection.Down:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 4, A_1.sourceHatType);
						case HatDirection.Left:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 6, A_1.sourceHatType);
						case HatDirection.UpRight:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 1, A_1.sourceHatType);
						case HatDirection.DownRight:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 3, A_1.sourceHatType);
						case HatDirection.DownLeft:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 5, A_1.sourceHatType);
						case HatDirection.UpLeft:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(A_3[sourceHat], 7, A_1.sourceHatType);
						}
					}
					else if (A_1.sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						CustomCalculation customCalculation = A_1.customCalculation;
						if (customCalculation == null)
						{
							return false;
						}
						if (customCalculation.ResultType != TypeWrapper.DataType.Single)
						{
							return false;
						}
						HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData[] customCalculationSourceData = A_1.customCalculationSourceData;
						if (customCalculationSourceData == null)
						{
							return false;
						}
						for (int k = 0; k < customCalculationSourceData.Length; k++)
						{
							if (customCalculationSourceData[k] != null)
							{
								HardwareElementSourceTypeWithHat sourceType = (HardwareElementSourceTypeWithHat)customCalculationSourceData[k].sourceType;
								bool flag2;
								if (sourceType != HardwareElementSourceTypeWithHat.Button)
								{
									if (sourceType == HardwareElementSourceTypeWithHat.Axis)
									{
										float num;
										if (this.BPUMEkmSOzkNusGbotLiJwJwPoaP(customCalculationSourceData[k], out num))
										{
											customCalculation.AddData((num != 0f) ? 1f : 0f);
										}
									}
								}
								else if (this.ijPAWbRpgLDswADEXFyxdxmyxHsc(customCalculationSourceData[k], A_2, out flag2))
								{
									customCalculation.AddData(flag2 ? 1f : 0f);
								}
							}
						}
						return customCalculation.Process() && customCalculation.Result.type == TypeWrapper.DataType.Single && customCalculation.Result != 0f;
					}
					return false;
				}
				if (A_1.sourceAxis <= 0 || A_1.sourceAxis > 32)
				{
					return false;
				}
				float num2 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((DirectInputAxis)A_1.sourceAxis);
				if (MathTools.Abs(num2) <= A_1.axisDeadZone)
				{
					return false;
				}
				if (A_1.sourceAxisPole == Pole.Positive)
				{
					if (num2 < 0f)
					{
						return false;
					}
				}
				else if (num2 > 0f)
				{
					return false;
				}
				return true;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0001170C File Offset: 0x0000F90C
		private bool rJLgZkZRcQEsRHXDuaPLCbRJszxHc(int A_1, int A_2, HatType A_3)
		{
			if (A_1 < 0)
			{
				return false;
			}
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg.isUnknownController && !InputTools.HandleForced4WayHatsOnUnknownControllers(A_2, ref A_3))
			{
				return false;
			}
			int num = 4500 * A_2;
			if (A_3 == HatType.EightWay && A_1 != num)
			{
				return false;
			}
			int num2;
			int num3;
			if (A_3 == HatType.EightWay)
			{
				num2 = 31500;
				num3 = 4500;
			}
			else
			{
				num2 = 27000;
				num3 = 9000;
			}
			if (A_2 == 0 && A_1 > num2)
			{
				A_1 -= 36000;
			}
			return A_1 < num + num3 && A_1 > num - num3;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00011788 File Offset: 0x0000F988
		private float aCPOgyoPsSJNEEZHvicokaKpGhJQ(int A_1, AxisDirection A_2)
		{
			if (A_1 < 0)
			{
				return 0f;
			}
			if (A_2 == AxisDirection.Vertical)
			{
				if (A_1 > 27000 || A_1 < 9000)
				{
					return 1f;
				}
				if (A_1 < 27000 && A_1 > 9000)
				{
					return -1f;
				}
				return 0f;
			}
			else
			{
				if (A_1 > 0 && A_1 < 18000)
				{
					return 1f;
				}
				if (A_1 > 18000)
				{
					return -1f;
				}
				return 0f;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000117FC File Offset: 0x0000F9FC
		private bool ijPAWbRpgLDswADEXFyxdxmyxHsc(HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData A_1, bool[] A_2, out bool A_3)
		{
			A_3 = false;
			if (A_1.sourceType != 0)
			{
				return false;
			}
			int sourceButton = A_1.sourceButton;
			if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 128)
			{
				return false;
			}
			A_3 = A_2[sourceButton];
			return true;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0001183C File Offset: 0x0000FA3C
		private bool BPUMEkmSOzkNusGbotLiJwJwPoaP(HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData A_1, out float A_2)
		{
			A_2 = 0f;
			if (A_1.sourceType != 1)
			{
				return false;
			}
			if (A_1.sourceAxis <= 0 || A_1.sourceAxis >= 32)
			{
				return false;
			}
			A_2 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((DirectInputAxis)A_1.sourceAxis);
			AxisRange sourceAxisRange = A_1.sourceAxisRange;
			if (sourceAxisRange != AxisRange.Positive)
			{
				if (sourceAxisRange == AxisRange.Negative && A_2 > 0f)
				{
					A_2 = 0f;
				}
			}
			else if (A_2 < 0f)
			{
				A_2 = 0f;
			}
			if (A_1.axisCalibrationType == AxisCalibrationType.Default)
			{
				A_2 = InputTools.GetCalibratedAxisValueClamped(A_2, A_1.axisZero, -1f, 1f, A_1.axisDeadZone, A_1.invert, false, AxisSensitivityType.Multiplier, 1f, null);
			}
			else if (A_1.axisCalibrationType == AxisCalibrationType.Custom)
			{
				A_2 = InputTools.GetCalibratedAxisValueClamped(A_2, A_1.axisZero, A_1.axisMin, A_1.axisMax, A_1.axisDeadZone, A_1.invert, false, AxisSensitivityType.Multiplier, 1f, null);
			}
			else if (A_1.axisCalibrationType == AxisCalibrationType.Uncalibrated && A_1.axisDeadZone > 0f && MathTools.Abs(A_2) <= A_1.axisDeadZone)
			{
				A_2 = 0f;
			}
			return true;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002B10 File Offset: 0x00000D10
		private ControlDeviceType qHeobSCjoQogtyKZlctgDRAFOher(EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB A_1)
		{
			if (A_1 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB.Keyboard)
			{
				return ControlDeviceType.Keyboard;
			}
			if (A_1 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB.Joystick)
			{
				return ControlDeviceType.Joystick;
			}
			if (A_1 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB.Gamepad)
			{
				return ControlDeviceType.Gamepad;
			}
			if (A_1 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB.Mouse)
			{
				return ControlDeviceType.Mouse;
			}
			if (A_1 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB.Flight)
			{
				return ControlDeviceType.Flight;
			}
			if (A_1 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB.Driving)
			{
				return ControlDeviceType.Wheel;
			}
			return ControlDeviceType.Unknown;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00011950 File Offset: 0x0000FB50
		private void GOFgEzQGyWTfRFJLutEjeqRbSBXk()
		{
			this.QiNygOJBEjbBXxznTpjUYtxFsOQg = this.egibkHgSBZlHtPvNtzLpfQHgEjTe.Invoke(this.AlOBaihKsgEooBEKIMoHBerMcLbiA());
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg == null)
			{
				Logger.LogError("Default hardware map not found!");
				return;
			}
			this.tpebtbBxFLdcINgrNNuqButCThFL = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.axisCount;
			this.ykztSRapGmpeVgLamZAuBXKRdFCT = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.buttonCount;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002987 File Offset: 0x00000B87
		private void xrIFfJHdizyiefOfzDzVqIYXHjTyA()
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000119AC File Offset: 0x0000FBAC
		private string SUOZwOAUJQkaEboBHElDHgeTDUrZ()
		{
			return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}{4}", new object[]
			{
				ReInput.currentPlatform.ToString(),
				InputSource.DirectInput,
				(this.OWOREksjiZQapHLmjAapSbSeGvez && !string.IsNullOrEmpty(this.WpaazENZVHWalpkzhWgiXJTzORnh)) ? this.WpaazENZVHWalpkzhWgiXJTzORnh : this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm,
				this.cpDCzwNsSdBNnbYZSbnrnaDmjfMZ.ToString("X4"),
				new PidVid(this.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA).vendorId.ToString("X4")
			}));
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00011A48 File Offset: 0x0000FC48
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedControllerHWInfo A_1)
		{
			A_1.inputManagerSource = InputSource.DirectInput;
			A_1.inputSource = A_1.inputManagerSource;
			A_1.deviceType = this.qHeobSCjoQogtyKZlctgDRAFOher(this.nYvsOWvhXFgVGYSlgijfmsPaSxMm);
			A_1.hardwareIdentifier = this.SUOZwOAUJQkaEboBHElDHgeTDUrZ();
			A_1.hardwareAxisCount = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			A_1.hardwareButtonCount = this.vLaaBgaKFLQczokgcihjAkbcGHeaA;
			A_1.hardwareHatCount = this.CBmhutjnHvvvUjSRESwYPSFtEPZp;
			A_1.hw_productName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.hw_deviceGuid = this.instanceGuid;
			A_1.hw_productId = this.cpDCzwNsSdBNnbYZSbnrnaDmjfMZ;
			A_1.hw_pidVid = new PidVid(this.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA);
			A_1.hw_isBluetoothDevice = this.OWOREksjiZQapHLmjAapSbSeGvez;
			A_1.hw_bluetoothDeviceName = ((!string.IsNullOrEmpty(this.WpaazENZVHWalpkzhWgiXJTzORnh)) ? this.WpaazENZVHWalpkzhWgiXJTzORnh : string.Empty);
			A_1.definitionMatchTag = this.bSMRHFfoFyzHVohLXSOhnQNOtwsV;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00011B18 File Offset: 0x0000FD18
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedController A_1)
		{
			this.vIewZzrcPREcvengqHwdEUJoPygr(A_1);
			A_1.sourceJoystick = this;
			A_1.gameHardwareMap = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.ToGameHardwareControllerMap();
			A_1.instanceName = this.lencmqNyuCJYFrMuzyaZnULlFWvf;
			A_1.productName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.isXInputDevice = this.qGEboQjQFiJcezsXeJrjfiMjoQpR;
			A_1.axisCount = this.tpebtbBxFLdcINgrNNuqButCThFL;
			A_1.buttonCount = this.ykztSRapGmpeVgLamZAuBXKRdFCT;
			A_1.unknownControllerHats = this.QtOQRKBKaFXnkHAkfNgIMAbwKKGi();
			A_1.controllerTypeGuid = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB;
			A_1.controllerExtension = this.extension;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00011BA4 File Offset: 0x0000FDA4
		private void DFoImOGCwCFojdzaOGfqQBCATJfdA()
		{
			for (int i = 0; i < this.ykztSRapGmpeVgLamZAuBXKRdFCT; i++)
			{
				this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[i] = false;
			}
			for (int j = 0; j < this.tpebtbBxFLdcINgrNNuqButCThFL; j++)
			{
				this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[j] = 0f;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00011BEC File Offset: 0x0000FDEC
		private UnknownControllerHat[] QtOQRKBKaFXnkHAkfNgIMAbwKKGi()
		{
			if (!this.xRXanawxgBfxcpWcTGUgoEqgkUbA)
			{
				return null;
			}
			UnknownControllerHat[] array = new UnknownControllerHat[2];
			for (int i = 0; i < 2; i++)
			{
				int num = 128 + i * 8;
				UnknownControllerHat.HatButtons hatButtons = new UnknownControllerHat.HatButtons(new int[]
				{
					num,
					num + 1,
					num + 2,
					num + 3,
					num + 4,
					num + 5,
					num + 6,
					num + 7
				});
				array[i] = new UnknownControllerHat(hatButtons);
			}
			return array;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002B3F File Offset: 0x00000D3F
		public void GrwGosUQDXkAAFogxIRNahwqTVnCA()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00011C64 File Offset: 0x0000FE64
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

		// Token: 0x060000A1 RID: 161 RVA: 0x00002B4E File Offset: 0x00000D4E
		protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			if (A_1 && this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA != null)
			{
				this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.Dispose();
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002B76 File Offset: 0x00000D76
		public static int vJdxDPqeACHMRkXXcDQlWOHHxbbh(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_0, EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1)
		{
			if (A_0.ZEbHYxeYaqDBCLJkXFRWHXPQqujM < A_1.ZEbHYxeYaqDBCLJkXFRWHXPQqujM)
			{
				return -1;
			}
			if (A_0.ZEbHYxeYaqDBCLJkXFRWHXPQqujM > A_1.ZEbHYxeYaqDBCLJkXFRWHXPQqujM)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002B99 File Offset: 0x00000D99
		public static int KChdCTAADjNHvfyglUEMpGFphlbR(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_0, EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1)
		{
			if (A_0.dqAAZfnZoPQnUJuWZpjQzprAAANkA < A_1.dqAAZfnZoPQnUJuWZpjQzprAAANkA)
			{
				return -1;
			}
			if (A_0.dqAAZfnZoPQnUJuWZpjQzprAAANkA > A_1.dqAAZfnZoPQnUJuWZpjQzprAAANkA)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04000045 RID: 69
		private int WMKCnXERvzDnEvOcgjagIFpCogBW;

		// Token: 0x04000046 RID: 70
		private int ZEbHYxeYaqDBCLJkXFRWHXPQqujM;

		// Token: 0x04000047 RID: 71
		public Guid YMNDyCEsDGiNVaBSKkbCILSlwmRiB;

		// Token: 0x04000048 RID: 72
		public string AkLADYodXJnJGGPNhOSasrseqMjB;

		// Token: 0x04000049 RID: 73
		public readonly EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE jzOOmXPtIeNEQBbpIhhgBcAdWihCA;

		// Token: 0x0400004A RID: 74
		public yddwGWVyTZQqbsEZnaSatmDgbWDi xoLyYITAbyERppnTcTiDSgRKdGGIA;

		// Token: 0x0400004B RID: 75
		public EKrFWWeboKDNhytmmvYsVkYAdgxJA.uDhjvItUVNxHKwSyvjuETtJDbScB nYvsOWvhXFgVGYSlgijfmsPaSxMm;

		// Token: 0x0400004C RID: 76
		public string lencmqNyuCJYFrMuzyaZnULlFWvf;

		// Token: 0x0400004D RID: 77
		public string BUkVGCVLFWiSjoGtUnQCMNTpOQUm;

		// Token: 0x0400004E RID: 78
		public int cpDCzwNsSdBNnbYZSbnrnaDmjfMZ;

		// Token: 0x0400004F RID: 79
		public Guid dHeWNIXRKSucVWHohbWBFhiWPCuWA;

		// Token: 0x04000050 RID: 80
		public Guid zAwiDgjZxSrjgVRnYuQKHWBoVsqDA;

		// Token: 0x04000051 RID: 81
		public Guid DmlvSedybaMfEvHfhDtNeQAqAEPGb;

		// Token: 0x04000052 RID: 82
		public int dqAAZfnZoPQnUJuWZpjQzprAAANkA;

		// Token: 0x04000053 RID: 83
		public bool OWOREksjiZQapHLmjAapSbSeGvez;

		// Token: 0x04000054 RID: 84
		public string WpaazENZVHWalpkzhWgiXJTzORnh;

		// Token: 0x04000055 RID: 85
		public string bSMRHFfoFyzHVohLXSOhnQNOtwsV;

		// Token: 0x04000056 RID: 86
		public int tpebtbBxFLdcINgrNNuqButCThFL;

		// Token: 0x04000057 RID: 87
		public int ykztSRapGmpeVgLamZAuBXKRdFCT;

		// Token: 0x04000058 RID: 88
		public int eKPGFOcFPlOtHErqouZhkojiFTgT;

		// Token: 0x04000059 RID: 89
		public int vLaaBgaKFLQczokgcihjAkbcGHeaA;

		// Token: 0x0400005A RID: 90
		public int CBmhutjnHvvvUjSRESwYPSFtEPZp;

		// Token: 0x0400005B RID: 91
		public bool qGEboQjQFiJcezsXeJrjfiMjoQpR;

		// Token: 0x0400005C RID: 92
		public Controller.Extension DXBKigFPgPdhrFuvzkDnqmxmYZtRA;

		// Token: 0x0400005D RID: 93
		private float[] AVYDYKpOclvlYpRHMUhMqUPLvHBv;

		// Token: 0x0400005E RID: 94
		private bool[] oJiNpnWIKkgvVZbYcgkQpfhdCdVL;

		// Token: 0x0400005F RID: 95
		private HardwareJoystickMap_InputManager QiNygOJBEjbBXxznTpjUYtxFsOQg;

		// Token: 0x04000060 RID: 96
		private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

		// Token: 0x04000061 RID: 97
		private bool xRXanawxgBfxcpWcTGUgoEqgkUbA;

		// Token: 0x04000062 RID: 98
		private bool ILBfBmhpjbWbHVkbDhreDSFmGHJd;

		// Token: 0x04000063 RID: 99
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
	}

	// Token: 0x0200000B RID: 11
	private class qvnVUwVyehAxQkDhCBrxxkweAPgE : IDisposable
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002BBC File Offset: 0x00000DBC
		public bool[] MpzEAQZZCWSpuxlHyZGXVeatChUh
		{
			get
			{
				return this.wFpiqDFGscollAItHNVQnpVhrAiYD.Current.effectiveValue;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002BCE File Offset: 0x00000DCE
		public EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.EVwUfymQXbZHAlZXUdbEjKRtapeg txobrQdKkoRXEETerReKfIwEkDrlc
		{
			get
			{
				return this.KppVvNGFHHekIANWYuOhPxXayYVhA;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00011C94 File Offset: 0x0000FE94
		public qvnVUwVyehAxQkDhCBrxxkweAPgE(aspeLCvPOqtDVhuduJDIPoEjGWlF A_1, UpdateLoopSetting A_2)
		{
			this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = A_1;
			this.amVPXyuROaTEjFaIEQneiYIRREKh = A_1.XZfzKHaEUWDGejPVqVBtAGugtiqUA.mDqitlJAISucWInEhPjQZCbJEMooA;
			this.wFpiqDFGscollAItHNVQnpVhrAiYD = new ButtonLoopSet(A_2, this.amVPXyuROaTEjFaIEQneiYIRREKh);
			this.kQwSDFscxiMrrgEuTdQsSSxWzKio = new DualThreadLowLevelInputEventQueue((int)((float)GrmYzpkdXgSvvtqhhHohmwkdjyLG.spnXcmuQnvBgDHQwWdBOXZaiGATs * 0.25f), 128, 32, 2);
			this.KppVvNGFHHekIANWYuOhPxXayYVhA = new EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.EVwUfymQXbZHAlZXUdbEjKRtapeg();
			this.BLEIKThrGlPjLSQLxAMOCjWEaSPP = new CZEaKadpDBlAwGclwgPyGgHCpZTP();
			this.MbVFXoVLmshFdGzOWomkLQvqguwaA = new CZEaKadpDBlAwGclwgPyGgHCpZTP();
			this.ieABsxelhlBAIRPvgzjFwNxiGAXm = new object();
			if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp != null)
			{
				GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp.ThreadUpdateEvent += new Action(this.IOOrdRvYiONipHUEmAvfPUYwIzPA);
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002BD6 File Offset: 0x00000DD6
		public void HOCTOnJCEBwbAFHAZCrpWwdoPHpT()
		{
			this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetUpdateLoop(ReInput.currentUpdateLoop);
			this.UrHZMbPKgijwfUSRBbswaLfNGdfx();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002BEE File Offset: 0x00000DEE
		public void hEryEwIVTamTfyRLtNPHKsRXUgIH()
		{
			this.wFpiqDFGscollAItHNVQnpVhrAiYD.Current.ClearWasTrueThisFrame();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002C00 File Offset: 0x00000E00
		public void TEwYjEDbzZjYZDEuYEctwKefaomS()
		{
			this.ZtLTlZNAYObJlCwmqjskduFGqOadb();
			this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = true;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002C0F File Offset: 0x00000E0F
		public void wejweBCEoVkOgYVBTTdMeFDvITGZ()
		{
			this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = false;
			this.ZtLTlZNAYObJlCwmqjskduFGqOadb();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00011D3C File Offset: 0x0000FF3C
		public void pMIIUYfsWNathqBSSRPzYKUyZDkk(EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			if (A_1 == this)
			{
				return;
			}
			if (A_1.amVPXyuROaTEjFaIEQneiYIRREKh != this.amVPXyuROaTEjFaIEQneiYIRREKh)
			{
				return;
			}
			double realTime = ReInput.realTime;
			object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
			lock (obj)
			{
				object obj2 = A_1.ieABsxelhlBAIRPvgzjFwNxiGAXm;
				lock (obj2)
				{
					this.wFpiqDFGscollAItHNVQnpVhrAiYD.Import(A_1.wFpiqDFGscollAItHNVQnpVhrAiYD);
					this.KppVvNGFHHekIANWYuOhPxXayYVhA.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.KppVvNGFHHekIANWYuOhPxXayYVhA);
					this.BLEIKThrGlPjLSQLxAMOCjWEaSPP.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.BLEIKThrGlPjLSQLxAMOCjWEaSPP);
					this.MbVFXoVLmshFdGzOWomkLQvqguwaA.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.MbVFXoVLmshFdGzOWomkLQvqguwaA);
					this.kQwSDFscxiMrrgEuTdQsSSxWzKio.ImportAll(A_1.kQwSDFscxiMrrgEuTdQsSSxWzKio);
					this.aXekVLErBQWnKETQwsAoFynPPOdH = EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu.GIdmedDelxeSTFAssVPCHkUbAZfBb(A_1.aXekVLErBQWnKETQwsAoFynPPOdH, this.BLEIKThrGlPjLSQLxAMOCjWEaSPP);
					this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ = A_1.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ;
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00011E28 File Offset: 0x00010028
		public void YNIFhgqDdGNWavxVzPIKbceaxqeG(int A_1, int A_2, int A_3, float A_4)
		{
			object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
			lock (obj)
			{
				this.aXekVLErBQWnKETQwsAoFynPPOdH = new EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu(this.BLEIKThrGlPjLSQLxAMOCjWEaSPP, A_1, A_2, A_3, A_4);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00011E74 File Offset: 0x00010074
		private void IOOrdRvYiONipHUEmAvfPUYwIzPA()
		{
			if (!this.gGCyjJlgIsFFjHZVdpqOSAOSSUNZ)
			{
				return;
			}
			double realTime;
			try
			{
				this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA.lTNDKJTuIDeRDBVmqeNTdhsuxNRz(this.BLEIKThrGlPjLSQLxAMOCjWEaSPP);
				realTime = ReInput.realTime;
			}
			catch
			{
				return;
			}
			object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
			lock (obj)
			{
				if (this.aXekVLErBQWnKETQwsAoFynPPOdH != null)
				{
					this.aXekVLErBQWnKETQwsAoFynPPOdH.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(realTime);
				}
				if (!this.BLEIKThrGlPjLSQLxAMOCjWEaSPP.rXSnJJypPAPAPcRgVsqcJbeayqmi(this.MbVFXoVLmshFdGzOWomkLQvqguwaA))
				{
					using (DualThreadLowLevelInputEventQueue.INewEventWrapper newEventWrapper = this.kQwSDFscxiMrrgEuTdQsSSxWzKio.T_CreateEvent())
					{
						EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.EVwUfymQXbZHAlZXUdbEjKRtapeg.vIdsMBxIWXFXxeMLZUnFGHEgnWfCA(this.BLEIKThrGlPjLSQLxAMOCjWEaSPP, realTime, newEventWrapper.Event);
					}
					this.MbVFXoVLmshFdGzOWomkLQvqguwaA.GHpuuGISMHESeUDEkjgsCqmQSWwHA(this.BLEIKThrGlPjLSQLxAMOCjWEaSPP);
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00011F48 File Offset: 0x00010148
		private void UrHZMbPKgijwfUSRBbswaLfNGdfx()
		{
			while (this.kQwSDFscxiMrrgEuTdQsSSxWzKio.ProcessNewEvents())
			{
				this.KppVvNGFHHekIANWYuOhPxXayYVhA.GHpuuGISMHESeUDEkjgsCqmQSWwHA(ref this.kQwSDFscxiMrrgEuTdQsSSxWzKio.currentEvent);
				for (int i = 0; i < this.amVPXyuROaTEjFaIEQneiYIRREKh; i++)
				{
					this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(i, this.KppVvNGFHHekIANWYuOhPxXayYVhA.LvUKwXgAzNmdSRejgNvhWgcAhxQM[i], this.kQwSDFscxiMrrgEuTdQsSSxWzKio.currentEvent.GetTimestamp());
				}
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00011FB4 File Offset: 0x000101B4
		private void ZtLTlZNAYObJlCwmqjskduFGqOadb()
		{
			this.KppVvNGFHHekIANWYuOhPxXayYVhA.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
			object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
			lock (obj)
			{
				this.BLEIKThrGlPjLSQLxAMOCjWEaSPP.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
				this.MbVFXoVLmshFdGzOWomkLQvqguwaA.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
				this.kQwSDFscxiMrrgEuTdQsSSxWzKio.Clear();
			}
			this.wFpiqDFGscollAItHNVQnpVhrAiYD.Clear();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002C1E File Offset: 0x00000E1E
		public void Dispose()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00012020 File Offset: 0x00010220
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

		// Token: 0x060000B2 RID: 178 RVA: 0x00012050 File Offset: 0x00010250
		protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			if (A_1)
			{
				this.wejweBCEoVkOgYVBTTdMeFDvITGZ();
				this.kQwSDFscxiMrrgEuTdQsSSxWzKio.Dispose();
			}
			if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp != null)
			{
				GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp.ThreadUpdateEvent -= new Action(this.IOOrdRvYiONipHUEmAvfPUYwIzPA);
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002C2D File Offset: 0x00000E2D
		private static float iILoKzyfhxJaZWuDKwVFNgksEBfbA(int A_0)
		{
			if (A_0 == 0)
			{
				return 0f;
			}
			return MathTools.Clamp((float)MathTools.Abs(A_0) / 65535f * (float)MathTools.Sign(A_0), -1f, 1f);
		}

		// Token: 0x04000064 RID: 100
		private const int HRDgMxdfzNOceZskjuTveeRAvabpA = 2;

		// Token: 0x04000065 RID: 101
		private const int jaeajqakDBsSZogWsfQGFAqnoXlgA = 2;

		// Token: 0x04000066 RID: 102
		private const int OWRYJxcakrAMzVSNUBflrQnzijfy = 128;

		// Token: 0x04000067 RID: 103
		private const int dGnUecAVivQjDHkWePmHflNFcPfR = 32;

		// Token: 0x04000068 RID: 104
		private const int THoHFpAynFqUbKxlatrytfaPcjWx = 0;

		// Token: 0x04000069 RID: 105
		private const int nqByAJJDWepCKzCoQbSEEcqCHbZWA = 264;

		// Token: 0x0400006A RID: 106
		private const int DOooBXBMOOSwEtBTgVNZdtLQGTry = 272;

		// Token: 0x0400006B RID: 107
		private readonly int amVPXyuROaTEjFaIEQneiYIRREKh;

		// Token: 0x0400006C RID: 108
		private readonly ButtonLoopSet wFpiqDFGscollAItHNVQnpVhrAiYD;

		// Token: 0x0400006D RID: 109
		private readonly DualThreadLowLevelInputEventQueue kQwSDFscxiMrrgEuTdQsSSxWzKio;

		// Token: 0x0400006E RID: 110
		private EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu aXekVLErBQWnKETQwsAoFynPPOdH;

		// Token: 0x0400006F RID: 111
		private readonly CZEaKadpDBlAwGclwgPyGgHCpZTP BLEIKThrGlPjLSQLxAMOCjWEaSPP;

		// Token: 0x04000070 RID: 112
		private readonly CZEaKadpDBlAwGclwgPyGgHCpZTP MbVFXoVLmshFdGzOWomkLQvqguwaA;

		// Token: 0x04000071 RID: 113
		private readonly object ieABsxelhlBAIRPvgzjFwNxiGAXm;

		// Token: 0x04000072 RID: 114
		private bool gGCyjJlgIsFFjHZVdpqOSAOSSUNZ;

		// Token: 0x04000073 RID: 115
		public readonly aspeLCvPOqtDVhuduJDIPoEjGWlF BDyIeLcoPpmBpQmzWFOjCujhbkgVA;

		// Token: 0x04000074 RID: 116
		private readonly EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.EVwUfymQXbZHAlZXUdbEjKRtapeg KppVvNGFHHekIANWYuOhPxXayYVhA;

		// Token: 0x04000075 RID: 117
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

		// Token: 0x0200000C RID: 12
		public class EVwUfymQXbZHAlZXUdbEjKRtapeg
		{
			// Token: 0x060000B4 RID: 180 RVA: 0x000120A0 File Offset: 0x000102A0
			public EVwUfymQXbZHAlZXUdbEjKRtapeg()
			{
				this.pGudsGkvABDnhKnxcHrsVeeFyYkKA = new float[2];
				this.zbfNUwrpptIoAuxSXPbkLOAvdECp = new int[4];
				this.LvUKwXgAzNmdSRejgNvhWgcAhxQM = new bool[128];
				this.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA = new float[2];
				this.EIRJCKLHfLimhdfdtoYXCldhHTDKc = new float[2];
				this.GMWhroRXhVjKsvKebgiJlVMZqPzJ = new float[2];
			}

			// Token: 0x060000B5 RID: 181 RVA: 0x00012100 File Offset: 0x00010300
			public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
			{
				this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = 0f;
				this.UydCBCEBwmBRSokMcVkvzNzVaAXH = 0f;
				this.KvdfQWOaLkUCanghPmNVByMCdbns = 0f;
				this.RQwzJAIqnMvavaAkWzOyUIjHpPtG = 0f;
				this.SbduPZvGMFglOxiONPlslVWuUmII = 0f;
				this.BPsLWCeErQuRstItdhCRnXdVqLdq = 0f;
				for (int i = 0; i < this.pGudsGkvABDnhKnxcHrsVeeFyYkKA.Length; i++)
				{
					this.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i] = 0f;
				}
				for (int j = 0; j < this.zbfNUwrpptIoAuxSXPbkLOAvdECp.Length; j++)
				{
					this.zbfNUwrpptIoAuxSXPbkLOAvdECp[j] = 0;
				}
				for (int k = 0; k < this.LvUKwXgAzNmdSRejgNvhWgcAhxQM.Length; k++)
				{
					this.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k] = false;
				}
				this.fDpcnahYzbcRLytsLdcQUTJPQpgRA = 0f;
				this.ifDBWkCWwixQixYIxFkYoAcjolWqA = 0f;
				this.ZwAGjZHtRegiDOEnyzEKcGRMbGjI = 0f;
				this.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA = 0f;
				this.PEgZSjXIkxDOPfiChMYQaUjuzzxA = 0f;
				this.mDQxWFcNRwANQpEALpKKtYtscuwT = 0f;
				for (int l = 0; l < this.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA.Length; l++)
				{
					this.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l] = 0f;
				}
				this.LnXLbkYMjrjcBSEHZUwfGwdHUHvm = 0f;
				this.psUdqHYgrcdHUjNZeYNKqvaqgXIK = 0f;
				this.QMMhxsfNBfaNBOGVbZAwpPbGLkbN = 0f;
				this.TUGbZHkSgKMSUIoUcuZibBvcUbPT = 0f;
				this.fzxdRKFrYFkAXpudFEdnVKQZfYcBA = 0f;
				this.UYmLBxxuHRWgafmSMHrfxPvRbHTjA = 0f;
				for (int m = 0; m < this.EIRJCKLHfLimhdfdtoYXCldhHTDKc.Length; m++)
				{
					this.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] = 0f;
				}
				this.AZXAMSysOGSMfyoBpawTexUZmmKX = 0f;
				this.KvyTSOnXnLdQovIwhklaXQcYjlVKA = 0f;
				this.XONaCMSnXMzKgPMsDEWqIzvOKkzw = 0f;
				this.MBiqncGTRaDradHVmJRugcbgqkbI = 0f;
				this.YGZLiCytEfauGidFbtGwpcOdRLdI = 0f;
				this.xrPHsNOpktrunBmvdLxfzgYkexmU = 0f;
				for (int n = 0; n < this.GMWhroRXhVjKsvKebgiJlVMZqPzJ.Length; n++)
				{
					this.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n] = 0f;
				}
			}

			// Token: 0x060000B6 RID: 182 RVA: 0x000122D8 File Offset: 0x000104D8
			public void GHpuuGISMHESeUDEkjgsCqmQSWwHA(EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.EVwUfymQXbZHAlZXUdbEjKRtapeg A_1)
			{
				this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
				this.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
				this.KvdfQWOaLkUCanghPmNVByMCdbns = A_1.KvdfQWOaLkUCanghPmNVByMCdbns;
				this.RQwzJAIqnMvavaAkWzOyUIjHpPtG = A_1.RQwzJAIqnMvavaAkWzOyUIjHpPtG;
				this.SbduPZvGMFglOxiONPlslVWuUmII = A_1.SbduPZvGMFglOxiONPlslVWuUmII;
				this.BPsLWCeErQuRstItdhCRnXdVqLdq = A_1.BPsLWCeErQuRstItdhCRnXdVqLdq;
				for (int i = 0; i < this.pGudsGkvABDnhKnxcHrsVeeFyYkKA.Length; i++)
				{
					this.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i] = A_1.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i];
				}
				for (int j = 0; j < this.zbfNUwrpptIoAuxSXPbkLOAvdECp.Length; j++)
				{
					this.zbfNUwrpptIoAuxSXPbkLOAvdECp[j] = A_1.zbfNUwrpptIoAuxSXPbkLOAvdECp[j];
				}
				for (int k = 0; k < this.LvUKwXgAzNmdSRejgNvhWgcAhxQM.Length; k++)
				{
					this.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k] = A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k];
				}
				this.fDpcnahYzbcRLytsLdcQUTJPQpgRA = A_1.fDpcnahYzbcRLytsLdcQUTJPQpgRA;
				this.ifDBWkCWwixQixYIxFkYoAcjolWqA = A_1.ifDBWkCWwixQixYIxFkYoAcjolWqA;
				this.ZwAGjZHtRegiDOEnyzEKcGRMbGjI = A_1.ZwAGjZHtRegiDOEnyzEKcGRMbGjI;
				this.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA = A_1.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA;
				this.PEgZSjXIkxDOPfiChMYQaUjuzzxA = A_1.PEgZSjXIkxDOPfiChMYQaUjuzzxA;
				this.mDQxWFcNRwANQpEALpKKtYtscuwT = A_1.mDQxWFcNRwANQpEALpKKtYtscuwT;
				for (int l = 0; l < this.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA.Length; l++)
				{
					this.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l] = A_1.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l];
				}
				this.LnXLbkYMjrjcBSEHZUwfGwdHUHvm = A_1.LnXLbkYMjrjcBSEHZUwfGwdHUHvm;
				this.psUdqHYgrcdHUjNZeYNKqvaqgXIK = A_1.psUdqHYgrcdHUjNZeYNKqvaqgXIK;
				this.QMMhxsfNBfaNBOGVbZAwpPbGLkbN = A_1.QMMhxsfNBfaNBOGVbZAwpPbGLkbN;
				this.TUGbZHkSgKMSUIoUcuZibBvcUbPT = A_1.TUGbZHkSgKMSUIoUcuZibBvcUbPT;
				this.fzxdRKFrYFkAXpudFEdnVKQZfYcBA = A_1.fzxdRKFrYFkAXpudFEdnVKQZfYcBA;
				this.UYmLBxxuHRWgafmSMHrfxPvRbHTjA = A_1.UYmLBxxuHRWgafmSMHrfxPvRbHTjA;
				for (int m = 0; m < this.EIRJCKLHfLimhdfdtoYXCldhHTDKc.Length; m++)
				{
					this.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] = A_1.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m];
				}
				this.AZXAMSysOGSMfyoBpawTexUZmmKX = A_1.AZXAMSysOGSMfyoBpawTexUZmmKX;
				this.KvyTSOnXnLdQovIwhklaXQcYjlVKA = A_1.KvyTSOnXnLdQovIwhklaXQcYjlVKA;
				this.XONaCMSnXMzKgPMsDEWqIzvOKkzw = A_1.XONaCMSnXMzKgPMsDEWqIzvOKkzw;
				this.MBiqncGTRaDradHVmJRugcbgqkbI = A_1.MBiqncGTRaDradHVmJRugcbgqkbI;
				this.YGZLiCytEfauGidFbtGwpcOdRLdI = A_1.YGZLiCytEfauGidFbtGwpcOdRLdI;
				this.xrPHsNOpktrunBmvdLxfzgYkexmU = A_1.xrPHsNOpktrunBmvdLxfzgYkexmU;
				for (int n = 0; n < this.GMWhroRXhVjKsvKebgiJlVMZqPzJ.Length; n++)
				{
					this.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n] = A_1.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n];
				}
			}

			// Token: 0x060000B7 RID: 183 RVA: 0x000124E4 File Offset: 0x000106E4
			public unsafe void GHpuuGISMHESeUDEkjgsCqmQSWwHA(ref LowLevelInputEvent A_1)
			{
				for (int i = 0; i < 4; i++)
				{
					int num = *(int*)((byte*)((byte*)(void*)A_1._buffer + A_1.byteIndex_buttonsStart) + i * 4);
					for (int j = 0; j < 32; j++)
					{
						this.LvUKwXgAzNmdSRejgNvhWgcAhxQM[i * 32 + j] = (num & (1 << j)) != 0;
					}
				}
				float* ptr = (float*)((byte*)(void*)A_1._buffer + A_1.byteIndex_axesStart);
				for (int k = 0; k < 2; k++)
				{
					this.EIRJCKLHfLimhdfdtoYXCldhHTDKc[k] = *ptr;
					ptr++;
				}
				this.LnXLbkYMjrjcBSEHZUwfGwdHUHvm = *ptr;
				ptr++;
				this.psUdqHYgrcdHUjNZeYNKqvaqgXIK = *ptr;
				ptr++;
				this.QMMhxsfNBfaNBOGVbZAwpPbGLkbN = *ptr;
				ptr++;
				this.TUGbZHkSgKMSUIoUcuZibBvcUbPT = *ptr;
				ptr++;
				this.fzxdRKFrYFkAXpudFEdnVKQZfYcBA = *ptr;
				ptr++;
				this.UYmLBxxuHRWgafmSMHrfxPvRbHTjA = *ptr;
				ptr++;
				this.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA = *ptr;
				ptr++;
				this.PEgZSjXIkxDOPfiChMYQaUjuzzxA = *ptr;
				ptr++;
				this.mDQxWFcNRwANQpEALpKKtYtscuwT = *ptr;
				ptr++;
				for (int l = 0; l < 2; l++)
				{
					this.GMWhroRXhVjKsvKebgiJlVMZqPzJ[l] = *ptr;
					ptr++;
				}
				this.AZXAMSysOGSMfyoBpawTexUZmmKX = *ptr;
				ptr++;
				this.KvyTSOnXnLdQovIwhklaXQcYjlVKA = *ptr;
				ptr++;
				this.XONaCMSnXMzKgPMsDEWqIzvOKkzw = *ptr;
				ptr++;
				this.RQwzJAIqnMvavaAkWzOyUIjHpPtG = *ptr;
				ptr++;
				this.SbduPZvGMFglOxiONPlslVWuUmII = *ptr;
				ptr++;
				this.BPsLWCeErQuRstItdhCRnXdVqLdq = *ptr;
				ptr++;
				for (int m = 0; m < 2; m++)
				{
					this.pGudsGkvABDnhKnxcHrsVeeFyYkKA[m] = *ptr;
					ptr++;
				}
				this.MBiqncGTRaDradHVmJRugcbgqkbI = *ptr;
				ptr++;
				this.YGZLiCytEfauGidFbtGwpcOdRLdI = *ptr;
				ptr++;
				this.xrPHsNOpktrunBmvdLxfzgYkexmU = *ptr;
				ptr++;
				for (int n = 0; n < 2; n++)
				{
					this.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[n] = *ptr;
					ptr++;
				}
				this.fDpcnahYzbcRLytsLdcQUTJPQpgRA = *ptr;
				ptr++;
				this.ifDBWkCWwixQixYIxFkYoAcjolWqA = *ptr;
				ptr++;
				this.ZwAGjZHtRegiDOEnyzEKcGRMbGjI = *ptr;
				ptr++;
				this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = *ptr;
				ptr++;
				this.UydCBCEBwmBRSokMcVkvzNzVaAXH = *ptr;
				ptr++;
				this.KvdfQWOaLkUCanghPmNVByMCdbns = *ptr;
				ptr++;
				int* ptr2 = (int*)((byte*)(void*)A_1._buffer + A_1.byteIndex_hatsStart);
				for (int num2 = 0; num2 < 2; num2++)
				{
					this.zbfNUwrpptIoAuxSXPbkLOAvdECp[num2] = *ptr2;
					ptr2++;
				}
			}

			// Token: 0x060000B8 RID: 184 RVA: 0x00012724 File Offset: 0x00010924
			public unsafe static void vIdsMBxIWXFXxeMLZUnFGHEgnWfCA(CZEaKadpDBlAwGclwgPyGgHCpZTP A_0, double A_1, LowLevelInputEvent A_2)
			{
				int[] array = A_0.zbfNUwrpptIoAuxSXPbkLOAvdECp;
				int[] array2 = A_0.EIRJCKLHfLimhdfdtoYXCldhHTDKc;
				int[] array3 = A_0.GMWhroRXhVjKsvKebgiJlVMZqPzJ;
				int[] array4 = A_0.pGudsGkvABDnhKnxcHrsVeeFyYkKA;
				int[] array5 = A_0.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA;
				*(double*)((byte*)(void*)A_2._buffer + 4) = A_1;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < 128; i++)
				{
					if (A_0.LvUKwXgAzNmdSRejgNvhWgcAhxQM[i])
					{
						num |= 1 << num3;
					}
					num3++;
					if (num3 == 32)
					{
						*(int*)((byte*)((byte*)(void*)A_2._buffer + A_2.byteIndex_buttonsStart) + num2 * 4) = num;
						num3 = 0;
						num = 0;
						num2++;
					}
				}
				float* ptr = (float*)((byte*)(void*)A_2._buffer + A_2.byteIndex_axesStart);
				for (int j = 0; j < 2; j++)
				{
					*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(array2[j]);
					ptr++;
				}
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.LnXLbkYMjrjcBSEHZUwfGwdHUHvm);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.psUdqHYgrcdHUjNZeYNKqvaqgXIK);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.QMMhxsfNBfaNBOGVbZAwpPbGLkbN);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.TUGbZHkSgKMSUIoUcuZibBvcUbPT);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.fzxdRKFrYFkAXpudFEdnVKQZfYcBA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.UYmLBxxuHRWgafmSMHrfxPvRbHTjA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.PEgZSjXIkxDOPfiChMYQaUjuzzxA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.mDQxWFcNRwANQpEALpKKtYtscuwT);
				ptr++;
				for (int k = 0; k < 2; k++)
				{
					*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(array3[k]);
					ptr++;
				}
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.AZXAMSysOGSMfyoBpawTexUZmmKX);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.KvyTSOnXnLdQovIwhklaXQcYjlVKA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.XONaCMSnXMzKgPMsDEWqIzvOKkzw);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.RQwzJAIqnMvavaAkWzOyUIjHpPtG);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.SbduPZvGMFglOxiONPlslVWuUmII);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.BPsLWCeErQuRstItdhCRnXdVqLdq);
				ptr++;
				for (int l = 0; l < 2; l++)
				{
					*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(array4[l]);
					ptr++;
				}
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.MBiqncGTRaDradHVmJRugcbgqkbI);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.YGZLiCytEfauGidFbtGwpcOdRLdI);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.xrPHsNOpktrunBmvdLxfzgYkexmU);
				ptr++;
				for (int m = 0; m < 2; m++)
				{
					*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(array5[m]);
					ptr++;
				}
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.fDpcnahYzbcRLytsLdcQUTJPQpgRA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.ifDBWkCWwixQixYIxFkYoAcjolWqA);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.ZwAGjZHtRegiDOEnyzEKcGRMbGjI);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH);
				ptr++;
				*ptr = EKrFWWeboKDNhytmmvYsVkYAdgxJA.qvnVUwVyehAxQkDhCBrxxkweAPgE.iILoKzyfhxJaZWuDKwVFNgksEBfbA(A_0.KvdfQWOaLkUCanghPmNVByMCdbns);
				ptr++;
				int* ptr2 = (int*)((byte*)(void*)A_2._buffer + A_2.byteIndex_hatsStart);
				for (int n = 0; n < 2; n++)
				{
					*ptr2 = array[n];
					ptr2++;
				}
			}

			// Token: 0x04000076 RID: 118
			public float cLtYDLlFQWPUbhuqeJpqePaFXfqV;

			// Token: 0x04000077 RID: 119
			public float UydCBCEBwmBRSokMcVkvzNzVaAXH;

			// Token: 0x04000078 RID: 120
			public float KvdfQWOaLkUCanghPmNVByMCdbns;

			// Token: 0x04000079 RID: 121
			public float RQwzJAIqnMvavaAkWzOyUIjHpPtG;

			// Token: 0x0400007A RID: 122
			public float SbduPZvGMFglOxiONPlslVWuUmII;

			// Token: 0x0400007B RID: 123
			public float BPsLWCeErQuRstItdhCRnXdVqLdq;

			// Token: 0x0400007C RID: 124
			public float[] pGudsGkvABDnhKnxcHrsVeeFyYkKA;

			// Token: 0x0400007D RID: 125
			public readonly int[] zbfNUwrpptIoAuxSXPbkLOAvdECp;

			// Token: 0x0400007E RID: 126
			public readonly bool[] LvUKwXgAzNmdSRejgNvhWgcAhxQM;

			// Token: 0x0400007F RID: 127
			public float fDpcnahYzbcRLytsLdcQUTJPQpgRA;

			// Token: 0x04000080 RID: 128
			public float ifDBWkCWwixQixYIxFkYoAcjolWqA;

			// Token: 0x04000081 RID: 129
			public float ZwAGjZHtRegiDOEnyzEKcGRMbGjI;

			// Token: 0x04000082 RID: 130
			public float vPWYYyvkkXuvyIJMNaJKHKXgxZQiA;

			// Token: 0x04000083 RID: 131
			public float PEgZSjXIkxDOPfiChMYQaUjuzzxA;

			// Token: 0x04000084 RID: 132
			public float mDQxWFcNRwANQpEALpKKtYtscuwT;

			// Token: 0x04000085 RID: 133
			public readonly float[] SSoGAqjxnwUfwIjqQfkVDJcRRMIIA;

			// Token: 0x04000086 RID: 134
			public float LnXLbkYMjrjcBSEHZUwfGwdHUHvm;

			// Token: 0x04000087 RID: 135
			public float psUdqHYgrcdHUjNZeYNKqvaqgXIK;

			// Token: 0x04000088 RID: 136
			public float QMMhxsfNBfaNBOGVbZAwpPbGLkbN;

			// Token: 0x04000089 RID: 137
			public float TUGbZHkSgKMSUIoUcuZibBvcUbPT;

			// Token: 0x0400008A RID: 138
			public float fzxdRKFrYFkAXpudFEdnVKQZfYcBA;

			// Token: 0x0400008B RID: 139
			public float UYmLBxxuHRWgafmSMHrfxPvRbHTjA;

			// Token: 0x0400008C RID: 140
			public readonly float[] EIRJCKLHfLimhdfdtoYXCldhHTDKc;

			// Token: 0x0400008D RID: 141
			public float AZXAMSysOGSMfyoBpawTexUZmmKX;

			// Token: 0x0400008E RID: 142
			public float KvyTSOnXnLdQovIwhklaXQcYjlVKA;

			// Token: 0x0400008F RID: 143
			public float XONaCMSnXMzKgPMsDEWqIzvOKkzw;

			// Token: 0x04000090 RID: 144
			public float MBiqncGTRaDradHVmJRugcbgqkbI;

			// Token: 0x04000091 RID: 145
			public float YGZLiCytEfauGidFbtGwpcOdRLdI;

			// Token: 0x04000092 RID: 146
			public float xrPHsNOpktrunBmvdLxfzgYkexmU;

			// Token: 0x04000093 RID: 147
			public readonly float[] GMWhroRXhVjKsvKebgiJlVMZqPzJ;
		}
	}

	// Token: 0x0200000D RID: 13
	private class XMDxGeFQVZyvIWeYGWKoiwuNKkCu
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00002C5C File Offset: 0x00000E5C
		public CZEaKadpDBlAwGclwgPyGgHCpZTP cYkQJEdJYnmWQFxNYdvPmZrzilOH
		{
			get
			{
				return this.LeDDmeDobGWUExGtGpauVrhnLJRj;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002C64 File Offset: 0x00000E64
		public static EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu GIdmedDelxeSTFAssVPCHkUbAZfBb(EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu A_0, CZEaKadpDBlAwGclwgPyGgHCpZTP A_1)
		{
			if (A_0 == null || A_1 == null)
			{
				return null;
			}
			return new EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu(A_0, A_1);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002C75 File Offset: 0x00000E75
		public XMDxGeFQVZyvIWeYGWKoiwuNKkCu(CZEaKadpDBlAwGclwgPyGgHCpZTP A_1, int A_2, int A_3, int A_4, float A_5)
			: this(A_2, A_3, A_4, A_5)
		{
			this.dbmCidLwXOfnXLPCdgkWeTuErthHA = new EKrFWWeboKDNhytmmvYsVkYAdgxJA.jQLgNDMEgXWyelAgDrRIvBskNLBW(A_1);
			this.LeDDmeDobGWUExGtGpauVrhnLJRj = new CZEaKadpDBlAwGclwgPyGgHCpZTP();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002C9A File Offset: 0x00000E9A
		private XMDxGeFQVZyvIWeYGWKoiwuNKkCu(EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu A_1, CZEaKadpDBlAwGclwgPyGgHCpZTP A_2)
			: this(A_2, A_1.JOPdtMCoexliAFDCtIjeLriWINoQA, A_1.AdYDTEIcvorUgiUSqHYSajXIkwGJc, A_1.OtHCyFZnNsYETwrvFTyrQHeEhCrn, A_1.CwmgtZeuqeukTRyvefzuHzFAHqeH)
		{
			this.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002CC2 File Offset: 0x00000EC2
		private XMDxGeFQVZyvIWeYGWKoiwuNKkCu(int A_1, int A_2, int A_3, float A_4)
		{
			this.JOPdtMCoexliAFDCtIjeLriWINoQA = A_1;
			this.AdYDTEIcvorUgiUSqHYSajXIkwGJc = A_2;
			this.OtHCyFZnNsYETwrvFTyrQHeEhCrn = A_3;
			this.CwmgtZeuqeukTRyvefzuHzFAHqeH = A_4;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00012A7C File Offset: 0x00010C7C
		public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(double A_1)
		{
			this.dbmCidLwXOfnXLPCdgkWeTuErthHA.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_1);
			if (!this.dbmCidLwXOfnXLPCdgkWeTuErthHA.zuiActdnXHMdlOszlJzsTxoWHKirA)
			{
				if (A_1 >= this.dbmCidLwXOfnXLPCdgkWeTuErthHA.VeYbrjDtCLYUVaLAWlfkUKYsDgsC + (double)this.CwmgtZeuqeukTRyvefzuHzFAHqeH)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
					return;
				}
			}
			else
			{
				CZEaKadpDBlAwGclwgPyGgHCpZTP czeaKadpDBlAwGclwgPyGgHCpZTP = this.dbmCidLwXOfnXLPCdgkWeTuErthHA.EXJdaAbDcSCNYAdKDgVnGRQwTJatb;
				CZEaKadpDBlAwGclwgPyGgHCpZTP czeaKadpDBlAwGclwgPyGgHCpZTP2 = this.dbmCidLwXOfnXLPCdgkWeTuErthHA.uhNzZVNBzIPEovrRDFmhzRInBtEK;
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.cLtYDLlFQWPUbhuqeJpqePaFXfqV = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.cLtYDLlFQWPUbhuqeJpqePaFXfqV);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.UydCBCEBwmBRSokMcVkvzNzVaAXH = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.UydCBCEBwmBRSokMcVkvzNzVaAXH);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.KvdfQWOaLkUCanghPmNVByMCdbns = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.KvdfQWOaLkUCanghPmNVByMCdbns);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.RQwzJAIqnMvavaAkWzOyUIjHpPtG = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.RQwzJAIqnMvavaAkWzOyUIjHpPtG);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.SbduPZvGMFglOxiONPlslVWuUmII = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.SbduPZvGMFglOxiONPlslVWuUmII);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.BPsLWCeErQuRstItdhCRnXdVqLdq = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.BPsLWCeErQuRstItdhCRnXdVqLdq);
				for (int i = 0; i < this.LeDDmeDobGWUExGtGpauVrhnLJRj.pGudsGkvABDnhKnxcHrsVeeFyYkKA.Length; i++)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i] = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i]);
				}
				for (int j = 0; j < this.LeDDmeDobGWUExGtGpauVrhnLJRj.zbfNUwrpptIoAuxSXPbkLOAvdECp.Length; j++)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.zbfNUwrpptIoAuxSXPbkLOAvdECp[j] = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.zbfNUwrpptIoAuxSXPbkLOAvdECp[j]);
				}
				for (int k = 0; k < this.LeDDmeDobGWUExGtGpauVrhnLJRj.LvUKwXgAzNmdSRejgNvhWgcAhxQM.Length; k++)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k] = czeaKadpDBlAwGclwgPyGgHCpZTP2.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k];
				}
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.fDpcnahYzbcRLytsLdcQUTJPQpgRA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.fDpcnahYzbcRLytsLdcQUTJPQpgRA);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.ifDBWkCWwixQixYIxFkYoAcjolWqA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.ifDBWkCWwixQixYIxFkYoAcjolWqA);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.ZwAGjZHtRegiDOEnyzEKcGRMbGjI = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.ZwAGjZHtRegiDOEnyzEKcGRMbGjI);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.PEgZSjXIkxDOPfiChMYQaUjuzzxA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.PEgZSjXIkxDOPfiChMYQaUjuzzxA);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.mDQxWFcNRwANQpEALpKKtYtscuwT = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.mDQxWFcNRwANQpEALpKKtYtscuwT);
				for (int l = 0; l < this.LeDDmeDobGWUExGtGpauVrhnLJRj.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA.Length; l++)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l] = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l]);
				}
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.LnXLbkYMjrjcBSEHZUwfGwdHUHvm = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.LnXLbkYMjrjcBSEHZUwfGwdHUHvm);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.psUdqHYgrcdHUjNZeYNKqvaqgXIK = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.psUdqHYgrcdHUjNZeYNKqvaqgXIK);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.QMMhxsfNBfaNBOGVbZAwpPbGLkbN = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.QMMhxsfNBfaNBOGVbZAwpPbGLkbN);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.TUGbZHkSgKMSUIoUcuZibBvcUbPT = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.TUGbZHkSgKMSUIoUcuZibBvcUbPT);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.fzxdRKFrYFkAXpudFEdnVKQZfYcBA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.fzxdRKFrYFkAXpudFEdnVKQZfYcBA);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.UYmLBxxuHRWgafmSMHrfxPvRbHTjA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.UYmLBxxuHRWgafmSMHrfxPvRbHTjA);
				for (int m = 0; m < this.LeDDmeDobGWUExGtGpauVrhnLJRj.EIRJCKLHfLimhdfdtoYXCldhHTDKc.Length; m++)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m]);
				}
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.AZXAMSysOGSMfyoBpawTexUZmmKX = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.AZXAMSysOGSMfyoBpawTexUZmmKX);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.KvyTSOnXnLdQovIwhklaXQcYjlVKA = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.KvyTSOnXnLdQovIwhklaXQcYjlVKA);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.XONaCMSnXMzKgPMsDEWqIzvOKkzw = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.XONaCMSnXMzKgPMsDEWqIzvOKkzw);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.MBiqncGTRaDradHVmJRugcbgqkbI = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.MBiqncGTRaDradHVmJRugcbgqkbI);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.YGZLiCytEfauGidFbtGwpcOdRLdI = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.YGZLiCytEfauGidFbtGwpcOdRLdI);
				this.LeDDmeDobGWUExGtGpauVrhnLJRj.xrPHsNOpktrunBmvdLxfzgYkexmU = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.xrPHsNOpktrunBmvdLxfzgYkexmU);
				for (int n = 0; n < this.LeDDmeDobGWUExGtGpauVrhnLJRj.GMWhroRXhVjKsvKebgiJlVMZqPzJ.Length; n++)
				{
					this.LeDDmeDobGWUExGtGpauVrhnLJRj.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n] = this.EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(czeaKadpDBlAwGclwgPyGgHCpZTP.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n]);
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00012E4C File Offset: 0x0001104C
		public void GHpuuGISMHESeUDEkjgsCqmQSWwHA(EKrFWWeboKDNhytmmvYsVkYAdgxJA.XMDxGeFQVZyvIWeYGWKoiwuNKkCu A_1)
		{
			this.LeDDmeDobGWUExGtGpauVrhnLJRj.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.LeDDmeDobGWUExGtGpauVrhnLJRj);
			this.dbmCidLwXOfnXLPCdgkWeTuErthHA.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.dbmCidLwXOfnXLPCdgkWeTuErthHA);
			this.JOPdtMCoexliAFDCtIjeLriWINoQA = A_1.JOPdtMCoexliAFDCtIjeLriWINoQA;
			this.AdYDTEIcvorUgiUSqHYSajXIkwGJc = A_1.AdYDTEIcvorUgiUSqHYSajXIkwGJc;
			this.OtHCyFZnNsYETwrvFTyrQHeEhCrn = A_1.OtHCyFZnNsYETwrvFTyrQHeEhCrn;
			this.CwmgtZeuqeukTRyvefzuHzFAHqeH = A_1.CwmgtZeuqeukTRyvefzuHzFAHqeH;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002CE7 File Offset: 0x00000EE7
		private int EgPvEHgoGTfdiAkgGlbiZEfOqbDhA(int A_1)
		{
			return MathTools.ValueInNewRange(A_1, this.JOPdtMCoexliAFDCtIjeLriWINoQA, this.AdYDTEIcvorUgiUSqHYSajXIkwGJc, -65535, 65535);
		}

		// Token: 0x04000094 RID: 148
		private CZEaKadpDBlAwGclwgPyGgHCpZTP LeDDmeDobGWUExGtGpauVrhnLJRj;

		// Token: 0x04000095 RID: 149
		private EKrFWWeboKDNhytmmvYsVkYAdgxJA.jQLgNDMEgXWyelAgDrRIvBskNLBW dbmCidLwXOfnXLPCdgkWeTuErthHA;

		// Token: 0x04000096 RID: 150
		private int JOPdtMCoexliAFDCtIjeLriWINoQA;

		// Token: 0x04000097 RID: 151
		private int AdYDTEIcvorUgiUSqHYSajXIkwGJc;

		// Token: 0x04000098 RID: 152
		private int OtHCyFZnNsYETwrvFTyrQHeEhCrn;

		// Token: 0x04000099 RID: 153
		private float CwmgtZeuqeukTRyvefzuHzFAHqeH;
	}

	// Token: 0x0200000E RID: 14
	private class jQLgNDMEgXWyelAgDrRIvBskNLBW
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00002D05 File Offset: 0x00000F05
		public CZEaKadpDBlAwGclwgPyGgHCpZTP uhNzZVNBzIPEovrRDFmhzRInBtEK
		{
			get
			{
				return this.EtoMgCBSCIQLHaifdKfEQUxKAgru;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002D0D File Offset: 0x00000F0D
		public CZEaKadpDBlAwGclwgPyGgHCpZTP EXJdaAbDcSCNYAdKDgVnGRQwTJatb
		{
			get
			{
				return this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002D15 File Offset: 0x00000F15
		public bool zuiActdnXHMdlOszlJzsTxoWHKirA
		{
			get
			{
				return this.evFcDOsYNnBBsSGaOcozgodbIgJN;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002D1D File Offset: 0x00000F1D
		public double VeYbrjDtCLYUVaLAWlfkUKYsDgsC
		{
			get
			{
				return this.iOAeXGCWRUjNPEnCrwUyUvzzfxzL;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002D25 File Offset: 0x00000F25
		public jQLgNDMEgXWyelAgDrRIvBskNLBW(CZEaKadpDBlAwGclwgPyGgHCpZTP A_1)
		{
			this.EtoMgCBSCIQLHaifdKfEQUxKAgru = A_1;
			this.XfmJybFyjzqPcWBryGUCWwXXaDLQ = new CZEaKadpDBlAwGclwgPyGgHCpZTP();
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB = new CZEaKadpDBlAwGclwgPyGgHCpZTP();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00012EAC File Offset: 0x000110AC
		public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(double A_1)
		{
			this.ndadaTUSWJhtsQhtETNQEWEFkHzK = A_1;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.cLtYDLlFQWPUbhuqeJpqePaFXfqV = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.cLtYDLlFQWPUbhuqeJpqePaFXfqV - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.UydCBCEBwmBRSokMcVkvzNzVaAXH = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.UydCBCEBwmBRSokMcVkvzNzVaAXH - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.UydCBCEBwmBRSokMcVkvzNzVaAXH;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.KvdfQWOaLkUCanghPmNVByMCdbns = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.KvdfQWOaLkUCanghPmNVByMCdbns - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.KvdfQWOaLkUCanghPmNVByMCdbns;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.RQwzJAIqnMvavaAkWzOyUIjHpPtG = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.RQwzJAIqnMvavaAkWzOyUIjHpPtG - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.RQwzJAIqnMvavaAkWzOyUIjHpPtG;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.SbduPZvGMFglOxiONPlslVWuUmII = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.SbduPZvGMFglOxiONPlslVWuUmII - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.SbduPZvGMFglOxiONPlslVWuUmII;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.BPsLWCeErQuRstItdhCRnXdVqLdq = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.BPsLWCeErQuRstItdhCRnXdVqLdq - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.BPsLWCeErQuRstItdhCRnXdVqLdq;
			for (int i = 0; i < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.pGudsGkvABDnhKnxcHrsVeeFyYkKA.Length; i++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i] - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i];
			}
			for (int j = 0; j < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.zbfNUwrpptIoAuxSXPbkLOAvdECp.Length; j++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.zbfNUwrpptIoAuxSXPbkLOAvdECp[j] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.zbfNUwrpptIoAuxSXPbkLOAvdECp[j] - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.zbfNUwrpptIoAuxSXPbkLOAvdECp[j];
			}
			for (int k = 0; k < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.LvUKwXgAzNmdSRejgNvhWgcAhxQM.Length; k++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k] != this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k];
			}
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.fDpcnahYzbcRLytsLdcQUTJPQpgRA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.fDpcnahYzbcRLytsLdcQUTJPQpgRA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.fDpcnahYzbcRLytsLdcQUTJPQpgRA;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.ifDBWkCWwixQixYIxFkYoAcjolWqA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.ifDBWkCWwixQixYIxFkYoAcjolWqA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.ifDBWkCWwixQixYIxFkYoAcjolWqA;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.ZwAGjZHtRegiDOEnyzEKcGRMbGjI = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.ZwAGjZHtRegiDOEnyzEKcGRMbGjI - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.ZwAGjZHtRegiDOEnyzEKcGRMbGjI;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.PEgZSjXIkxDOPfiChMYQaUjuzzxA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.PEgZSjXIkxDOPfiChMYQaUjuzzxA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.PEgZSjXIkxDOPfiChMYQaUjuzzxA;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.mDQxWFcNRwANQpEALpKKtYtscuwT = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.mDQxWFcNRwANQpEALpKKtYtscuwT - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.mDQxWFcNRwANQpEALpKKtYtscuwT;
			for (int l = 0; l < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA.Length; l++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l] - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l];
			}
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.LnXLbkYMjrjcBSEHZUwfGwdHUHvm = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.LnXLbkYMjrjcBSEHZUwfGwdHUHvm - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.LnXLbkYMjrjcBSEHZUwfGwdHUHvm;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.psUdqHYgrcdHUjNZeYNKqvaqgXIK = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.psUdqHYgrcdHUjNZeYNKqvaqgXIK - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.psUdqHYgrcdHUjNZeYNKqvaqgXIK;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.QMMhxsfNBfaNBOGVbZAwpPbGLkbN = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.QMMhxsfNBfaNBOGVbZAwpPbGLkbN - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.QMMhxsfNBfaNBOGVbZAwpPbGLkbN;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.TUGbZHkSgKMSUIoUcuZibBvcUbPT = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.TUGbZHkSgKMSUIoUcuZibBvcUbPT - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.TUGbZHkSgKMSUIoUcuZibBvcUbPT;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.fzxdRKFrYFkAXpudFEdnVKQZfYcBA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.fzxdRKFrYFkAXpudFEdnVKQZfYcBA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.fzxdRKFrYFkAXpudFEdnVKQZfYcBA;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.UYmLBxxuHRWgafmSMHrfxPvRbHTjA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.UYmLBxxuHRWgafmSMHrfxPvRbHTjA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.UYmLBxxuHRWgafmSMHrfxPvRbHTjA;
			for (int m = 0; m < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.EIRJCKLHfLimhdfdtoYXCldhHTDKc.Length; m++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m];
			}
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.AZXAMSysOGSMfyoBpawTexUZmmKX = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.AZXAMSysOGSMfyoBpawTexUZmmKX - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.AZXAMSysOGSMfyoBpawTexUZmmKX;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.KvyTSOnXnLdQovIwhklaXQcYjlVKA = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.KvyTSOnXnLdQovIwhklaXQcYjlVKA - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.KvyTSOnXnLdQovIwhklaXQcYjlVKA;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.XONaCMSnXMzKgPMsDEWqIzvOKkzw = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.XONaCMSnXMzKgPMsDEWqIzvOKkzw - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.XONaCMSnXMzKgPMsDEWqIzvOKkzw;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.MBiqncGTRaDradHVmJRugcbgqkbI = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.MBiqncGTRaDradHVmJRugcbgqkbI - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.MBiqncGTRaDradHVmJRugcbgqkbI;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.YGZLiCytEfauGidFbtGwpcOdRLdI = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.YGZLiCytEfauGidFbtGwpcOdRLdI - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.YGZLiCytEfauGidFbtGwpcOdRLdI;
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.xrPHsNOpktrunBmvdLxfzgYkexmU = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.xrPHsNOpktrunBmvdLxfzgYkexmU - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.xrPHsNOpktrunBmvdLxfzgYkexmU;
			for (int n = 0; n < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.GMWhroRXhVjKsvKebgiJlVMZqPzJ.Length; n++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n] - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n];
			}
			this.evFcDOsYNnBBsSGaOcozgodbIgJN = this.MoxtGBpZaDanIvuxFOIqFRufgzVT();
			if (this.evFcDOsYNnBBsSGaOcozgodbIgJN)
			{
				this.iOAeXGCWRUjNPEnCrwUyUvzzfxzL = A_1;
				this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.GHpuuGISMHESeUDEkjgsCqmQSWwHA(this.EtoMgCBSCIQLHaifdKfEQUxKAgru);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002D4A File Offset: 0x00000F4A
		public void GHpuuGISMHESeUDEkjgsCqmQSWwHA(EKrFWWeboKDNhytmmvYsVkYAdgxJA.jQLgNDMEgXWyelAgDrRIvBskNLBW A_1)
		{
			this.ndadaTUSWJhtsQhtETNQEWEFkHzK = A_1.ndadaTUSWJhtsQhtETNQEWEFkHzK;
			this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.XfmJybFyjzqPcWBryGUCWwXXaDLQ);
			this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.GHpuuGISMHESeUDEkjgsCqmQSWwHA(A_1.TyYcGmiVpQmiqsDnNpVcGANHSfvdB);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000133B0 File Offset: 0x000115B0
		private bool MoxtGBpZaDanIvuxFOIqFRufgzVT()
		{
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.UydCBCEBwmBRSokMcVkvzNzVaAXH != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.KvdfQWOaLkUCanghPmNVByMCdbns != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.RQwzJAIqnMvavaAkWzOyUIjHpPtG != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.SbduPZvGMFglOxiONPlslVWuUmII != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.BPsLWCeErQuRstItdhCRnXdVqLdq != 0)
			{
				return true;
			}
			for (int i = 0; i < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.pGudsGkvABDnhKnxcHrsVeeFyYkKA.Length; i++)
			{
				if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.pGudsGkvABDnhKnxcHrsVeeFyYkKA[i] != 0)
				{
					return true;
				}
			}
			for (int j = 0; j < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.zbfNUwrpptIoAuxSXPbkLOAvdECp.Length; j++)
			{
				if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.zbfNUwrpptIoAuxSXPbkLOAvdECp[j] != 0)
				{
					return true;
				}
			}
			for (int k = 0; k < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.LvUKwXgAzNmdSRejgNvhWgcAhxQM.Length; k++)
			{
				if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.LvUKwXgAzNmdSRejgNvhWgcAhxQM[k])
				{
					return true;
				}
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.fDpcnahYzbcRLytsLdcQUTJPQpgRA != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.ifDBWkCWwixQixYIxFkYoAcjolWqA != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.ZwAGjZHtRegiDOEnyzEKcGRMbGjI != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.vPWYYyvkkXuvyIJMNaJKHKXgxZQiA != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.PEgZSjXIkxDOPfiChMYQaUjuzzxA != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.mDQxWFcNRwANQpEALpKKtYtscuwT != 0)
			{
				return true;
			}
			for (int l = 0; l < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA.Length; l++)
			{
				if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.SSoGAqjxnwUfwIjqQfkVDJcRRMIIA[l] != 0)
				{
					return true;
				}
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.LnXLbkYMjrjcBSEHZUwfGwdHUHvm != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.psUdqHYgrcdHUjNZeYNKqvaqgXIK != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.QMMhxsfNBfaNBOGVbZAwpPbGLkbN != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.TUGbZHkSgKMSUIoUcuZibBvcUbPT != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.fzxdRKFrYFkAXpudFEdnVKQZfYcBA != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.UYmLBxxuHRWgafmSMHrfxPvRbHTjA != 0)
			{
				return true;
			}
			for (int m = 0; m < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.EIRJCKLHfLimhdfdtoYXCldhHTDKc.Length; m++)
			{
				this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] = this.EtoMgCBSCIQLHaifdKfEQUxKAgru.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m] - this.XfmJybFyjzqPcWBryGUCWwXXaDLQ.EIRJCKLHfLimhdfdtoYXCldhHTDKc[m];
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.AZXAMSysOGSMfyoBpawTexUZmmKX != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.KvyTSOnXnLdQovIwhklaXQcYjlVKA != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.XONaCMSnXMzKgPMsDEWqIzvOKkzw != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.MBiqncGTRaDradHVmJRugcbgqkbI != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.YGZLiCytEfauGidFbtGwpcOdRLdI != 0)
			{
				return true;
			}
			if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.xrPHsNOpktrunBmvdLxfzgYkexmU != 0)
			{
				return true;
			}
			for (int n = 0; n < this.EtoMgCBSCIQLHaifdKfEQUxKAgru.GMWhroRXhVjKsvKebgiJlVMZqPzJ.Length; n++)
			{
				if (this.TyYcGmiVpQmiqsDnNpVcGANHSfvdB.GMWhroRXhVjKsvKebgiJlVMZqPzJ[n] != 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400009A RID: 154
		private double ndadaTUSWJhtsQhtETNQEWEFkHzK;

		// Token: 0x0400009B RID: 155
		private CZEaKadpDBlAwGclwgPyGgHCpZTP EtoMgCBSCIQLHaifdKfEQUxKAgru;

		// Token: 0x0400009C RID: 156
		private CZEaKadpDBlAwGclwgPyGgHCpZTP XfmJybFyjzqPcWBryGUCWwXXaDLQ;

		// Token: 0x0400009D RID: 157
		private CZEaKadpDBlAwGclwgPyGgHCpZTP TyYcGmiVpQmiqsDnNpVcGANHSfvdB;

		// Token: 0x0400009E RID: 158
		private bool evFcDOsYNnBBsSGaOcozgodbIgJN;

		// Token: 0x0400009F RID: 159
		private double iOAeXGCWRUjNPEnCrwUyUvzzfxzL;
	}

	// Token: 0x0200000F RID: 15
	private class oVmhbxYpKuTHFiGyeriLLKrGqFjk
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x00002D7A File Offset: 0x00000F7A
		public oVmhbxYpKuTHFiGyeriLLKrGqFjk()
		{
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv = new List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.fSWyjNdSEekFgeFigaBbryWLcZjV>();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00013630 File Offset: 0x00011830
		public void komNLSdnoDSAkJNcIZlntxZqTEgc(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].LrvgZEEhMQoBSdAXkctlUzMpepINb(A_1, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii.Exact))
				{
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PFyanYtrzgcmMLattEZlanmVpfPkA = A_1.instanceGuid;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].DmlvSedybaMfEvHfhDtNeQAqAEPGb = A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PfwKbTEpbdxoXszOPVZgLCTFCVVh = A_1.inputManagerId;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].eKPGFOcFPlOtHErqouZhkojiFTgT = A_1.eKPGFOcFPlOtHErqouZhkojiFTgT;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].vLaaBgaKFLQczokgcihjAkbcGHeaA = A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].CBmhutjnHvvvUjSRESwYPSFtEPZp = A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp;
					this.WwkYxkTekmJaVXuOVZaEjAzSzAom(A_1.rewiredId, A_1.instanceGuid, i);
					return;
				}
			}
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Add(new EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.fSWyjNdSEekFgeFigaBbryWLcZjV
			{
				JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId,
				PFyanYtrzgcmMLattEZlanmVpfPkA = A_1.instanceGuid,
				DmlvSedybaMfEvHfhDtNeQAqAEPGb = A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb,
				PfwKbTEpbdxoXszOPVZgLCTFCVVh = A_1.inputManagerId,
				eKPGFOcFPlOtHErqouZhkojiFTgT = A_1.eKPGFOcFPlOtHErqouZhkojiFTgT,
				vLaaBgaKFLQczokgcihjAkbcGHeaA = A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA,
				CBmhutjnHvvvUjSRESwYPSFtEPZp = A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp
			});
			this.WwkYxkTekmJaVXuOVZaEjAzSzAom(A_1.rewiredId, A_1.instanceGuid, this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count - 1);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000137B0 File Offset: 0x000119B0
		public bool XKnrPQKtiXdQfPVUskkaQSSbLMZC(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii A_2)
		{
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].LrvgZEEhMQoBSdAXkctlUzMpepINb(A_1, A_2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002D8D File Offset: 0x00000F8D
		public IEnumerable<EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.fSWyjNdSEekFgeFigaBbryWLcZjV> rYiCClMHfoydDwNAFkHxSVytTbWC(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii A_2)
		{
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				if (this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].LrvgZEEhMQoBSdAXkctlUzMpepINb(A_1, A_2))
				{
					yield return this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000137F0 File Offset: 0x000119F0
		private void WwkYxkTekmJaVXuOVZaEjAzSzAom(int A_1, Guid A_2, int A_3)
		{
			for (int i = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count - 1; i >= 0; i--)
			{
				if (i != A_3 && (this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].JtAZiexNuNvGtSRbRsrHsBDmWBhy == A_1 || this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PFyanYtrzgcmMLattEZlanmVpfPkA == A_2))
				{
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.RemoveAt(i);
				}
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00013854 File Offset: 0x00011A54
		public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
		{
			string text = "";
			text = text + "Joystick records: " + this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count.ToString() + "\n";
			for (int i = 0; i < this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count; i++)
			{
				text = text + "Record " + i.ToString() + ":\n";
				text = text + this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].ToString() + "\n\n";
			}
			return text;
		}

		// Token: 0x040000A0 RID: 160
		private List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.fSWyjNdSEekFgeFigaBbryWLcZjV> iUogYRKpfbnGgyfEvrbFxOXCXmrv;

		// Token: 0x02000010 RID: 16
		public enum ImMjtVHHZyaVdhiBwrwwRWgxhmii
		{
			// Token: 0x040000A2 RID: 162
			Exact,
			// Token: 0x040000A3 RID: 163
			Approximate
		}

		// Token: 0x02000011 RID: 17
		public class fSWyjNdSEekFgeFigaBbryWLcZjV
		{
			// Token: 0x060000CF RID: 207 RVA: 0x000138D8 File Offset: 0x00011AD8
			public bool LrvgZEEhMQoBSdAXkctlUzMpepINb(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1, EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii A_2)
			{
				if (A_1.rewiredId == this.JtAZiexNuNvGtSRbRsrHsBDmWBhy)
				{
					return true;
				}
				if (this.eKPGFOcFPlOtHErqouZhkojiFTgT != A_1.eKPGFOcFPlOtHErqouZhkojiFTgT)
				{
					return false;
				}
				if (this.vLaaBgaKFLQczokgcihjAkbcGHeaA != A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA)
				{
					return false;
				}
				if (this.CBmhutjnHvvvUjSRESwYPSFtEPZp != A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp)
				{
					return false;
				}
				if (A_2 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii.Exact)
				{
					return this.PFyanYtrzgcmMLattEZlanmVpfPkA == A_1.instanceGuid;
				}
				if (A_2 == EKrFWWeboKDNhytmmvYsVkYAdgxJA.oVmhbxYpKuTHFiGyeriLLKrGqFjk.ImMjtVHHZyaVdhiBwrwwRWgxhmii.Approximate)
				{
					return this.DmlvSedybaMfEvHfhDtNeQAqAEPGb == A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
				}
				throw new NotImplementedException();
			}

			// Token: 0x060000D0 RID: 208 RVA: 0x00013958 File Offset: 0x00011B58
			public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
			{
				string text = "" + "rewiredId = " + this.JtAZiexNuNvGtSRbRsrHsBDmWBhy.ToString() + "\n";
				string text2 = "instanceGuid = ";
				Guid guid = this.PFyanYtrzgcmMLattEZlanmVpfPkA;
				string text3 = text + text2 + guid.ToString() + "\n";
				string text4 = "typeIdentifierGuid = ";
				guid = this.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
				return text3 + text4 + guid.ToString() + "\n" + "lastInputManagerId = " + this.PfwKbTEpbdxoXszOPVZgLCTFCVVh.ToString() + "\n" + "hardwareAxisCount = " + this.eKPGFOcFPlOtHErqouZhkojiFTgT.ToString() + "\n" + "hardwareButtonCount = " + this.vLaaBgaKFLQczokgcihjAkbcGHeaA.ToString() + "\n" + "hardwareHatCount = " + this.CBmhutjnHvvvUjSRESwYPSFtEPZp.ToString() + "\n";
			}

			// Token: 0x040000A4 RID: 164
			public int JtAZiexNuNvGtSRbRsrHsBDmWBhy;

			// Token: 0x040000A5 RID: 165
			public Guid PFyanYtrzgcmMLattEZlanmVpfPkA;

			// Token: 0x040000A6 RID: 166
			public Guid DmlvSedybaMfEvHfhDtNeQAqAEPGb;

			// Token: 0x040000A7 RID: 167
			public int PfwKbTEpbdxoXszOPVZgLCTFCVVh;

			// Token: 0x040000A8 RID: 168
			public int eKPGFOcFPlOtHErqouZhkojiFTgT;

			// Token: 0x040000A9 RID: 169
			public int vLaaBgaKFLQczokgcihjAkbcGHeaA;

			// Token: 0x040000AA RID: 170
			public int CBmhutjnHvvvUjSRESwYPSFtEPZp;
		}
	}

	// Token: 0x02000013 RID: 19
	private class iOMBARuvxBhHPKyuFPibfslxKDlPA
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002DE1 File Offset: 0x00000FE1
		public bool mfzThJBopfpfZsHnazMrDDYERenR
		{
			get
			{
				return this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null && this.xoLyYITAbyERppnTcTiDSgRKdGGIA != null;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002DF6 File Offset: 0x00000FF6
		public iOMBARuvxBhHPKyuFPibfslxKDlPA(EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA A_1, yddwGWVyTZQqbsEZnaSatmDgbWDi A_2)
		{
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = A_1;
			this.xoLyYITAbyERppnTcTiDSgRKdGGIA = A_2;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00013B44 File Offset: 0x00011D44
		public static List<yddwGWVyTZQqbsEZnaSatmDgbWDi> DShEcoLQUCBamcKpfwQUSAYXMdRrA(List<EKrFWWeboKDNhytmmvYsVkYAdgxJA.iOMBARuvxBhHPKyuFPibfslxKDlPA> A_0)
		{
			if (A_0 == null)
			{
				return new List<yddwGWVyTZQqbsEZnaSatmDgbWDi>();
			}
			List<yddwGWVyTZQqbsEZnaSatmDgbWDi> list = new List<yddwGWVyTZQqbsEZnaSatmDgbWDi>();
			for (int i = 0; i < A_0.Count; i++)
			{
				if (A_0[i].mfzThJBopfpfZsHnazMrDDYERenR)
				{
					list.Add(A_0[i].xoLyYITAbyERppnTcTiDSgRKdGGIA);
				}
			}
			return list;
		}

		// Token: 0x040000B5 RID: 181
		public EKrFWWeboKDNhytmmvYsVkYAdgxJA.ClBaIoApuOvKLfQgxuHSQRtxeIxHA GYKIuQTjKNfHXEPpHFSFfXSEdPrdb;

		// Token: 0x040000B6 RID: 182
		public yddwGWVyTZQqbsEZnaSatmDgbWDi xoLyYITAbyERppnTcTiDSgRKdGGIA;
	}

	// Token: 0x02000014 RID: 20
	private class vNPBTRuDlRTScOPoLBAYmtQpBsOfA
	{
		// Token: 0x060000DD RID: 221 RVA: 0x00002E0C File Offset: 0x0000100C
		public vNPBTRuDlRTScOPoLBAYmtQpBsOfA(aspeLCvPOqtDVhuduJDIPoEjGWlF A_1)
		{
			this.xipkscuSazdxDvRogCfLdJqCedXBA = A_1;
		}

		// Token: 0x040000B7 RID: 183
		public aspeLCvPOqtDVhuduJDIPoEjGWlF xipkscuSazdxDvRogCfLdJqCedXBA;
	}

	// Token: 0x02000015 RID: 21
	private class FcqJHrHPDcNruunpQMyTzBiJXwLh
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00013B94 File Offset: 0x00011D94
		public FcqJHrHPDcNruunpQMyTzBiJXwLh()
		{
			this.jiDfUDGjDtlnTzNrQfbEDJNSnQZDA = new ueweWnhGxOpDrBjDzjIpdDZUlbDn.WRMnQVLrSjmBgrvrgguNHiXwOGqA
			{
				PqeOMoJlLIZcAsJfGaQFEAdFRxVX = (uint)Marshal.SizeOf(typeof(ueweWnhGxOpDrBjDzjIpdDZUlbDn.WRMnQVLrSjmBgrvrgguNHiXwOGqA)),
				JSsUzgpfqxCrDfMwbbLUvcMSGSyf = true,
				MjrmYAfQQDJdQTpLnvRzeuDfDPjq = true,
				yfLOdvdYGjXPyfGmkjDsryunFqJA = false,
				PevnYozykdTYvhsNMaNKfrqNGJgl = true,
				xLTqcgesPJNggIyNgQYuOdBokBNG = IntPtr.Zero
			};
			this.bfeiDREVFEBBezylsNYnfSaVFLAKA = ueweWnhGxOpDrBjDzjIpdDZUlbDn.anLgYFBxrjUOqfENEnBGiQEpfYcbA.VNNcBoKZvmKbehrGpHtUFbetnrNnA();
			this.NGrovlOfxBsPAulSgBvegUBuEXPVA = new NativeBuffer((int)this.bfeiDREVFEBBezylsNYnfSaVFLAKA.PqeOMoJlLIZcAsJfGaQFEAdFRxVX);
			this.NGrovlOfxBsPAulSgBvegUBuEXPVA.Write(this.bfeiDREVFEBBezylsNYnfSaVFLAKA.PqeOMoJlLIZcAsJfGaQFEAdFRxVX, 0);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00013C30 File Offset: 0x00011E30
		public bool BOJCdRQFGfjmqdevNmigazXMkxQG()
		{
			int num = this.DOPuMFjdWNkjgpwUDFRyXbMZTQnN();
			if (num == this.UamqZFZazuqShftAmtzsKjjeKZsl)
			{
				return false;
			}
			this.UamqZFZazuqShftAmtzsKjjeKZsl = num;
			return true;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002E1B File Offset: 0x0000101B
		public void rQXDOwDZfgMjwlpJKPSSbaIubnlo(int A_1)
		{
			this.UamqZFZazuqShftAmtzsKjjeKZsl = A_1;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00013C58 File Offset: 0x00011E58
		private int DOPuMFjdWNkjgpwUDFRyXbMZTQnN()
		{
			int num;
			try
			{
				num = hgzekWQVyKgEgvpgmFoybUWIvOxqA.AmVyzlCdgYaPecewnHUDtXJgOMUFA(ref this.jiDfUDGjDtlnTzNrQfbEDJNSnQZDA, this.NGrovlOfxBsPAulSgBvegUBuEXPVA);
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x040000B8 RID: 184
		private ueweWnhGxOpDrBjDzjIpdDZUlbDn.WRMnQVLrSjmBgrvrgguNHiXwOGqA jiDfUDGjDtlnTzNrQfbEDJNSnQZDA;

		// Token: 0x040000B9 RID: 185
		private ueweWnhGxOpDrBjDzjIpdDZUlbDn.anLgYFBxrjUOqfENEnBGiQEpfYcbA bfeiDREVFEBBezylsNYnfSaVFLAKA;

		// Token: 0x040000BA RID: 186
		private NativeBuffer NGrovlOfxBsPAulSgBvegUBuEXPVA;

		// Token: 0x040000BB RID: 187
		private int UamqZFZazuqShftAmtzsKjjeKZsl;
	}

	// Token: 0x02000016 RID: 22
	private enum uDhjvItUVNxHKwSyvjuETtJDbScB
	{
		// Token: 0x040000BD RID: 189
		Device = 17,
		// Token: 0x040000BE RID: 190
		Mouse,
		// Token: 0x040000BF RID: 191
		Keyboard,
		// Token: 0x040000C0 RID: 192
		Joystick,
		// Token: 0x040000C1 RID: 193
		Gamepad,
		// Token: 0x040000C2 RID: 194
		Driving,
		// Token: 0x040000C3 RID: 195
		Flight,
		// Token: 0x040000C4 RID: 196
		FirstPerson,
		// Token: 0x040000C5 RID: 197
		ControlDevice,
		// Token: 0x040000C6 RID: 198
		ScreenPointer,
		// Token: 0x040000C7 RID: 199
		Remote,
		// Token: 0x040000C8 RID: 200
		Supplemental
	}
}
