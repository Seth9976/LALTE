using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Config;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Platforms.Windows.RawInput;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;

// Token: 0x02000018 RID: 24
internal class MNCrGftDaJbtLRQPWFHofBGXnUpSA : PlatformInputManager, zrrUgJsvQeUpqndBlqRhgskitusP
{
	// Token: 0x1700001B RID: 27
	// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002E24 File Offset: 0x00001024
	// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002E2C File Offset: 0x0000102C
	public pdZbsYKWMsxxUIWtRSmSPbWHFntHA HPEOeMbeoGjcISJugXDLrfCQIpfAA
	{
		get
		{
			return this.aRiTpHxBTgqXBIXpCOVsrKllNmhW;
		}
		set
		{
			this.HPEOeMbeoGjcISJugXDLrfCQIpfAA = value;
			this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.HPEOeMbeoGjcISJugXDLrfCQIpfAA = value;
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00013C90 File Offset: 0x00011E90
	public MNCrGftDaJbtLRQPWFHofBGXnUpSA(ConfigVars A_1, pdZbsYKWMsxxUIWtRSmSPbWHFntHA A_2, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_3, Func<int> A_4, bool A_5, bool A_6, bool A_7, bool A_8)
	{
		try
		{
			this.qXTlVJLGzNNeDZzxybrScSjLmhCy = A_1;
			this.aRiTpHxBTgqXBIXpCOVsrKllNmhW = A_2;
			this.pBeCewEVUcTivUHdopqSJuQwqiQL = A_3;
			this.iitJmsqlXdRMkBDOcCJLKQwOlrMab = A_4;
			this.mXLKxaCcmLwAWmEuMJOMParmsldV = A_5;
			this.rflTwmbPbsZzLRXoSNCTYFAuIgWD = A_6;
			this.nnwwCPRTMzvKOhvhknOTBhlGNmIK = A_7;
			this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA = this;
			UpdateLoopSetting updateLoop = A_1.updateLoop;
			if (A_7)
			{
				this.cXiOFRBrRQDNaDvpawSmFzZmeDlN = new VQvGcBjDSdVWoktUIprMVbQYkYRI(updateLoop);
			}
			if (A_6)
			{
				this.NSNxMYlOmjyaUIOcObPWJZMdkAAf = new XlDbIWgUXgqDRSuHQDpnIuRGdOpqA(updateLoop);
			}
			this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS = new eJLbozSUjecfeEeeEwSjQuOTaORT(A_1, A_2, A_5, A_8, this.NSNxMYlOmjyaUIOcObPWJZMdkAAf, this.cXiOFRBrRQDNaDvpawSmFzZmeDlN);
			this.PtVReJqmBbAMbkqrNxYqnvFihZWv = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
			this.PVuWVjuGJgwhwummaHsJKoeftwxJ = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool>(true, new Func<bool>(this.UMnIwLAUwluCPWblIMGZjkURpJLU));
			this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool>(true, new Func<bool>(this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.LSxIuUxcXBfRacBfoOLyghUPOEpz));
		}
		catch (Exception)
		{
			this.OnDestroy();
			throw;
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002E41 File Offset: 0x00001041
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			return this.UamqZFZazuqShftAmtzsKjjeKZsl;
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x060000E8 RID: 232 RVA: 0x00002E49 File Offset: 0x00001049
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA;
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002E51 File Offset: 0x00001051
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS;
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x060000EA RID: 234 RVA: 0x00002E59 File Offset: 0x00001059
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			return InputSource.RawInput;
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00002E5C File Offset: 0x0000105C
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			this.lvxXNkOmhIYKvqjhktKGTVNCwTQV = new MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW();
			this.anGDhjcCmVEeKXFPRDznbgkDrTAqB = new TimerRealTime(1.0);
			this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.Start();
			this.FrAUSTMyhkdMWzobHdegbKvjdKrl();
		}
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00013D88 File Offset: 0x00011F88
	[CustomObfuscation(rename = false)]
	public override void Update(UpdateLoopType updateLoop)
	{
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			this.RqzLvjSqaVGCQXekuNHXcTOCoBRg();
		}
		if (this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS != null)
		{
			this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.Update();
		}
		this.ySitkylUsrGQwAoXTrysDAGeGTj();
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			if (this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS != null)
			{
				this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.UpdateDevices(updateLoop);
			}
			this.iSdEBANbbLcWyvhkMCWudwTDlfqq();
			if (this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS != null)
			{
				this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.UpdateFinished();
			}
		}
		if (this.rflTwmbPbsZzLRXoSNCTYFAuIgWD)
		{
			this.NSNxMYlOmjyaUIOcObPWJZMdkAAf.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(updateLoop);
		}
		if (this.nnwwCPRTMzvKOhvhknOTBhlGNmIK)
		{
			this.cXiOFRBrRQDNaDvpawSmFzZmeDlN.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(updateLoop);
		}
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00013E1C File Offset: 0x0001201C
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		if (this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb != null)
		{
			this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb.GrwGosUQDXkAAFogxIRNahwqTVnCA();
		}
		if (this.PVuWVjuGJgwhwummaHsJKoeftwxJ != null)
		{
			this.PVuWVjuGJgwhwummaHsJKoeftwxJ.GrwGosUQDXkAAFogxIRNahwqTVnCA();
		}
		if (this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA != null)
		{
			int count = this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i] != null)
				{
					this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i].GrwGosUQDXkAAFogxIRNahwqTVnCA();
				}
			}
		}
		if (this.cXiOFRBrRQDNaDvpawSmFzZmeDlN != null)
		{
			this.cXiOFRBrRQDNaDvpawSmFzZmeDlN.Dispose();
		}
		if (this.NSNxMYlOmjyaUIOcObPWJZMdkAAf != null)
		{
			this.NSNxMYlOmjyaUIOcObPWJZMdkAAf.Dispose();
		}
		if (this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS != null)
		{
			this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.Dispose();
		}
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00002E96 File Offset: 0x00001096
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.PtVReJqmBbAMbkqrNxYqnvFihZWv;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00013EC8 File Offset: 0x000120C8
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int inputManagerId, ControllerDataUpdater data)
	{
		if (!this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			return;
		}
		for (int i = 0; i < this.UamqZFZazuqShftAmtzsKjjeKZsl; i++)
		{
			if (this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i].inputManagerId == inputManagerId)
			{
				this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i].FillData(data);
				return;
			}
		}
		Logger.LogError("Invalid joystick Id " + inputManagerId.ToString() + "!");
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00013F34 File Offset: 0x00012134
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
		this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.SystemDeviceConnected();
		this.aUDJONuVvDpwiyyJWcOAPDHlBuhj = true;
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.Start();
		}
		if (this.nnwwCPRTMzvKOhvhknOTBhlGNmIK)
		{
			this.cXiOFRBrRQDNaDvpawSmFzZmeDlN.JGAWxWLxAxCkqUPIuZqhlMBeBzIX(true);
		}
		if (this.rflTwmbPbsZzLRXoSNCTYFAuIgWD)
		{
			this.NSNxMYlOmjyaUIOcObPWJZMdkAAf.JGAWxWLxAxCkqUPIuZqhlMBeBzIX(true);
		}
		if (this._SystemDeviceConnectedEvent != null)
		{
			this._SystemDeviceConnectedEvent.Invoke();
		}
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00013FA4 File Offset: 0x000121A4
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
		this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.SystemDeviceDisconnected();
		this.aUDJONuVvDpwiyyJWcOAPDHlBuhj = true;
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.Start();
		}
		if (this.nnwwCPRTMzvKOhvhknOTBhlGNmIK)
		{
			this.cXiOFRBrRQDNaDvpawSmFzZmeDlN.JGAWxWLxAxCkqUPIuZqhlMBeBzIX(false);
		}
		if (this.rflTwmbPbsZzLRXoSNCTYFAuIgWD)
		{
			this.NSNxMYlOmjyaUIOcObPWJZMdkAAf.JGAWxWLxAxCkqUPIuZqhlMBeBzIX(false);
		}
		if (this._SystemDeviceDisconnectedEvent != null)
		{
			this._SystemDeviceDisconnectedEvent.Invoke();
		}
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002E9E File Offset: 0x0000109E
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
		bool flag = this.mXLKxaCcmLwAWmEuMJOMParmsldV;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002EA7 File Offset: 0x000010A7
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		return this.NSNxMYlOmjyaUIOcObPWJZMdkAAf;
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002EAF File Offset: 0x000010AF
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		return this.cXiOFRBrRQDNaDvpawSmFzZmeDlN;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002EB7 File Offset: 0x000010B7
	public void YYbcBLbFSdxJcRnpBrNKPJvTXpcRA(nrupltSYssJgFMapTkUwNsLRhXQV A_1, TBRHMshpFVYbRNaDhpWizgDcUBPSA A_2)
	{
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00014014 File Offset: 0x00012214
	private void RqzLvjSqaVGCQXekuNHXcTOCoBRg()
	{
		if (this.PVuWVjuGJgwhwummaHsJKoeftwxJ.gzIIkMaidHPMuPBlPQsddPfxxIuE)
		{
			if (!this.PVuWVjuGJgwhwummaHsJKoeftwxJ.sCJPasdRFrnpnyaagiOrgFhXeJCIA())
			{
				return;
			}
			if (this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.running || this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb.gzIIkMaidHPMuPBlPQsddPfxxIuE)
			{
				return;
			}
			if (this.PVuWVjuGJgwhwummaHsJKoeftwxJ.NBVgnobfqBhwNsXzcCxgJUycoAVE)
			{
				this.aUDJONuVvDpwiyyJWcOAPDHlBuhj = true;
			}
			this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.Start();
			return;
		}
		else
		{
			if (!this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.running)
			{
				this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.Start();
				return;
			}
			if (this.anGDhjcCmVEeKXFPRDznbgkDrTAqB.Update())
			{
				this.PVuWVjuGJgwhwummaHsJKoeftwxJ.VfwQnlbFhenbWmsaMZNkbKAbsjJe();
			}
			return;
		}
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00002EBB File Offset: 0x000010BB
	private void FrAUSTMyhkdMWzobHdegbKvjdKrl()
	{
		this.FrAUSTMyhkdMWzobHdegbKvjdKrl(this.OUIFOOXDIXMUHDHoLxEluXmejZWc());
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000140AC File Offset: 0x000122AC
	private void FrAUSTMyhkdMWzobHdegbKvjdKrl(IList<tVSaMDynmJvIIodDFfUwdLkXbzqo> A_1)
	{
		int num = 0;
		List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> zxSjUlJBeBTSNnaUOavrngoYGGtcA = this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA;
		int num2 = this.UamqZFZazuqShftAmtzsKjjeKZsl;
		this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA = new List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb>();
		this.ftovVCwvIrsNvZVfAxyERUEmVIym = 0;
		List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> list = new List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb>();
		for (int i = num2 - 1; i >= 0; i--)
		{
			if (zxSjUlJBeBTSNnaUOavrngoYGGtcA[i] != null && !zxSjUlJBeBTSNnaUOavrngoYGGtcA[i].mfzThJBopfpfZsHnazMrDDYERenR)
			{
				list.Add(zxSjUlJBeBTSNnaUOavrngoYGGtcA[i]);
				zxSjUlJBeBTSNnaUOavrngoYGGtcA.RemoveAt(i);
			}
		}
		num2 = ((zxSjUlJBeBTSNnaUOavrngoYGGtcA != null) ? zxSjUlJBeBTSNnaUOavrngoYGGtcA.Count : 0);
		int count = A_1.Count;
		for (int j = 0; j < count; j++)
		{
			if (A_1[j] != null)
			{
				tVSaMDynmJvIIodDFfUwdLkXbzqo tVSaMDynmJvIIodDFfUwdLkXbzqo = A_1[j];
				if (tVSaMDynmJvIIodDFfUwdLkXbzqo != null)
				{
					MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb = new MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb(tVSaMDynmJvIIodDFfUwdLkXbzqo, tVSaMDynmJvIIodDFfUwdLkXbzqo.teyBQKuyxvhgrLRLyowVylsUQcVx, this.pBeCewEVUcTivUHdopqSJuQwqiQL);
					sffECDiHUjKZZsbmwrGUWOxcCFddb.dHeWNIXRKSucVWHohbWBFhiWPCuWA = tVSaMDynmJvIIodDFfUwdLkXbzqo.bqtgEgdBrJZwTjmTbLNqxzFWmJNO;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.lencmqNyuCJYFrMuzyaZnULlFWvf = tVSaMDynmJvIIodDFfUwdLkXbzqo.VdMGFabTykCobQiZWcidgCWddSkNA;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.BUkVGCVLFWiSjoGtUnQCMNTpOQUm = tVSaMDynmJvIIodDFfUwdLkXbzqo.VdMGFabTykCobQiZWcidgCWddSkNA;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA = tVSaMDynmJvIIodDFfUwdLkXbzqo.abTrfCCKHfVNZPmhsASGYIQPGgoC;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.cpDCzwNsSdBNnbYZSbnrnaDmjfMZ = tVSaMDynmJvIIodDFfUwdLkXbzqo.MBPZXWqVFFCkMsOIPtanBEDElLBY;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.GnhimHdHCdjfRmNNYEmUFFgApqouA = tVSaMDynmJvIIodDFfUwdLkXbzqo.CjdcgwHeocGcDSePfNNxzYBvFqapA;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.dqAAZfnZoPQnUJuWZpjQzprAAANkA = tVSaMDynmJvIIodDFfUwdLkXbzqo.ktZXXPvdLDOAToJFoNWkhPbeIqgu;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.eKPGFOcFPlOtHErqouZhkojiFTgT = tVSaMDynmJvIIodDFfUwdLkXbzqo.bZptguBEbEaHKDPNPpQgpjseflTl;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.vLaaBgaKFLQczokgcihjAkbcGHeaA = tVSaMDynmJvIIodDFfUwdLkXbzqo.mDqitlJAISucWInEhPjQZCbJEMooA;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.CBmhutjnHvvvUjSRESwYPSFtEPZp = tVSaMDynmJvIIodDFfUwdLkXbzqo.KnqkGYdZaCqLUoEEpfgLTIZyCvmc;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.qGEboQjQFiJcezsXeJrjfiMjoQpR = false;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.OWOREksjiZQapHLmjAapSbSeGvez = tVSaMDynmJvIIodDFfUwdLkXbzqo.vcZuztSPdZUEcboSZeJAgUBCRaBqA;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.WpaazENZVHWalpkzhWgiXJTzORnh = tVSaMDynmJvIIodDFfUwdLkXbzqo.TrCusDKGGhQuVZJIEObrBtXOmBRN;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.bniZbaELVQduPyLUUMiwkSPtGTcc = tVSaMDynmJvIIodDFfUwdLkXbzqo.vZsCFMzIQdCYrzpMHTZFDDnFjjqfA;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.yWwRPLfZDVNArIcTqOdiSuBCOaqF = tVSaMDynmJvIIodDFfUwdLkXbzqo.LivLFXmWygpJjzwKpGYiUVAeaupP;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.extension = tVSaMDynmJvIIodDFfUwdLkXbzqo.xAmxwxqwbeISYvcZLoKtvcirflqi;
					tVSaMDynmJvIIodDFfUwdLkXbzqo.Acquire();
					sffECDiHUjKZZsbmwrGUWOxcCFddb.fieCUlZBQKvtmHWwvUUyRKYFilMA();
					this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA.Add(sffECDiHUjKZZsbmwrGUWOxcCFddb);
					num++;
					if (sffECDiHUjKZZsbmwrGUWOxcCFddb.OWOREksjiZQapHLmjAapSbSeGvez)
					{
						this.ftovVCwvIrsNvZVfAxyERUEmVIym++;
					}
				}
			}
		}
		this.UamqZFZazuqShftAmtzsKjjeKZsl = num;
		this.BJFxYFIqjEFqJZkOrcggRMqjmkTX(num2, num, zxSjUlJBeBTSNnaUOavrngoYGGtcA, this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA);
		for (int k = 0; k < num; k++)
		{
			if (this._UpdateControllerInfoEvent != null)
			{
				this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[k]));
			}
		}
		list.ForEach(new Action<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb>(this.FUKDCEhvMqxxfnZmVsKkieaKkxaPA));
		this.CYObuOfhOsefxxeuXgKOSdptNxkF(zxSjUlJBeBTSNnaUOavrngoYGGtcA, this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA, false);
		this.CYObuOfhOsefxxeuXgKOSdptNxkF(this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA, zxSjUlJBeBTSNnaUOavrngoYGGtcA, true);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x0001430C File Offset: 0x0001250C
	private void iSdEBANbbLcWyvhkMCWudwTDlfqq()
	{
		for (int i = 0; i < this.UamqZFZazuqShftAmtzsKjjeKZsl; i++)
		{
			MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb = this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i];
			if (sffECDiHUjKZZsbmwrGUWOxcCFddb != null && (this.aRiTpHxBTgqXBIXpCOVsrKllNmhW == null || !sffECDiHUjKZZsbmwrGUWOxcCFddb.qGEboQjQFiJcezsXeJrjfiMjoQpR))
			{
				sffECDiHUjKZZsbmwrGUWOxcCFddb.Update();
			}
		}
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00014350 File Offset: 0x00012550
	private bool ZiHiPccmUjQzufVFUpHhtBijLAo(OFuZLnIcJGHiDChvqpmdikHiOOjWA A_1)
	{
		bool flag;
		try
		{
			flag = A_1.IsAttached();
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00002EC9 File Offset: 0x000010C9
	private IList<tVSaMDynmJvIIodDFfUwdLkXbzqo> OUIFOOXDIXMUHDHoLxEluXmejZWc()
	{
		return this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.GetJoysticks<tVSaMDynmJvIIodDFfUwdLkXbzqo>();
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0001437C File Offset: 0x0001257C
	private void BJFxYFIqjEFqJZkOrcggRMqjmkTX(int A_1, int A_2, List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_3, List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_4)
	{
		if (A_2 > 0)
		{
			A_4.Sort(new Comparison<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb>(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb.DeaTGqzDysDKFhSJPGeeeGlzWsNuA));
		}
		if (A_1 > 0 && A_2 > 0)
		{
			this.ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(A_2, A_4, A_1, A_3, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel.Exact);
		}
		this.PmDFFbNAzduYaUAbZrFKQvNaCqgp(A_2, A_4, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel.Exact);
		for (int i = 0; i < A_2; i++)
		{
			MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb = A_4[i];
			if (sffECDiHUjKZZsbmwrGUWOxcCFddb != null && sffECDiHUjKZZsbmwrGUWOxcCFddb.inputManagerId < 0)
			{
				sffECDiHUjKZZsbmwrGUWOxcCFddb.inputManagerId = this.cIpYNLYhqlDUiVgzbiDzIsxORFSc(A_4);
				sffECDiHUjKZZsbmwrGUWOxcCFddb.rewiredId = this.iitJmsqlXdRMkBDOcCJLKQwOlrMab.Invoke();
				this.lvxXNkOmhIYKvqjhktKGTVNCwTQV.komNLSdnoDSAkJNcIZlntxZqTEgc(sffECDiHUjKZZsbmwrGUWOxcCFddb);
			}
		}
		A_4.Sort(new Comparison<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb>(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb.NeMfAISFcAFgxopxAoPGigsgzkkR));
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00014424 File Offset: 0x00012624
	private void aweVsuniXFqzZnEZPqRAsBXQsTTS(List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_1, int A_2, int A_3)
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

	// Token: 0x060000FE RID: 254 RVA: 0x00014470 File Offset: 0x00012670
	private bool oXLLQYRzBFTwtPGRclprncDTZKBI(List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_1, int A_2)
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

	// Token: 0x060000FF RID: 255 RVA: 0x000144AC File Offset: 0x000126AC
	private int cIpYNLYhqlDUiVgzbiDzIsxORFSc(List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_1)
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

	// Token: 0x06000100 RID: 256 RVA: 0x000144F8 File Offset: 0x000126F8
	private bool mNUFewIILoEjgRnezKrhuvWTUQurA(List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_1, int A_2)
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

	// Token: 0x06000101 RID: 257 RVA: 0x00014530 File Offset: 0x00012730
	private void ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(int A_1, List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_2, int A_3, List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_4, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel A_5)
	{
		int num = ((A_5 == MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel.Exact) ? 2 : 1);
		for (int i = 0; i < A_1; i++)
		{
			MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb = A_2[i];
			if (sffECDiHUjKZZsbmwrGUWOxcCFddb != null && sffECDiHUjKZZsbmwrGUWOxcCFddb.inputManagerId < 0)
			{
				for (int j = 0; j < A_3; j++)
				{
					MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb2 = A_4[j];
					if (sffECDiHUjKZZsbmwrGUWOxcCFddb2 != null && !this.mNUFewIILoEjgRnezKrhuvWTUQurA(A_2, sffECDiHUjKZZsbmwrGUWOxcCFddb2.rewiredId) && sffECDiHUjKZZsbmwrGUWOxcCFddb.LrvgZEEhMQoBSdAXkctlUzMpepINb(sffECDiHUjKZZsbmwrGUWOxcCFddb2) >= num)
					{
						sffECDiHUjKZZsbmwrGUWOxcCFddb.pMIIUYfsWNathqBSSRPzYKUyZDkk(sffECDiHUjKZZsbmwrGUWOxcCFddb2);
						this.lvxXNkOmhIYKvqjhktKGTVNCwTQV.komNLSdnoDSAkJNcIZlntxZqTEgc(sffECDiHUjKZZsbmwrGUWOxcCFddb);
					}
				}
			}
		}
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000145B0 File Offset: 0x000127B0
	private void PmDFFbNAzduYaUAbZrFKQvNaCqgp(int A_1, List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_2, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel A_3)
	{
		for (int i = 0; i < A_1; i++)
		{
			MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb = A_2[i];
			if (sffECDiHUjKZZsbmwrGUWOxcCFddb != null && sffECDiHUjKZZsbmwrGUWOxcCFddb.inputManagerId < 0)
			{
				MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GBjaORtzbMdoDwQIAOSFilXeLmEN gbjaORtzbMdoDwQIAOSFilXeLmEN = null;
				foreach (MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GBjaORtzbMdoDwQIAOSFilXeLmEN gbjaORtzbMdoDwQIAOSFilXeLmEN2 in this.lvxXNkOmhIYKvqjhktKGTVNCwTQV.rYiCClMHfoydDwNAFkHxSVytTbWC(sffECDiHUjKZZsbmwrGUWOxcCFddb, A_3))
				{
					if (!this.mNUFewIILoEjgRnezKrhuvWTUQurA(A_2, gbjaORtzbMdoDwQIAOSFilXeLmEN2.JtAZiexNuNvGtSRbRsrHsBDmWBhy) && gbjaORtzbMdoDwQIAOSFilXeLmEN2.PfwKbTEpbdxoXszOPVZgLCTFCVVh >= 0)
					{
						gbjaORtzbMdoDwQIAOSFilXeLmEN = gbjaORtzbMdoDwQIAOSFilXeLmEN2;
						break;
					}
				}
				if (gbjaORtzbMdoDwQIAOSFilXeLmEN != null)
				{
					int num = gbjaORtzbMdoDwQIAOSFilXeLmEN.PfwKbTEpbdxoXszOPVZgLCTFCVVh;
					if (!this.oXLLQYRzBFTwtPGRclprncDTZKBI(A_2, num))
					{
						num = this.cIpYNLYhqlDUiVgzbiDzIsxORFSc(A_2);
						gbjaORtzbMdoDwQIAOSFilXeLmEN.PfwKbTEpbdxoXszOPVZgLCTFCVVh = num;
					}
					sffECDiHUjKZZsbmwrGUWOxcCFddb.inputManagerId = num;
					sffECDiHUjKZZsbmwrGUWOxcCFddb.rewiredId = gbjaORtzbMdoDwQIAOSFilXeLmEN.JtAZiexNuNvGtSRbRsrHsBDmWBhy;
					this.lvxXNkOmhIYKvqjhktKGTVNCwTQV.komNLSdnoDSAkJNcIZlntxZqTEgc(sffECDiHUjKZZsbmwrGUWOxcCFddb);
				}
			}
		}
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00014694 File Offset: 0x00012894
	private void ySitkylUsrGQwAoXTrysDAGeGTj()
	{
		if (this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.VSuokCWCVocPxpDjIerQfSSeAcDFb(true))
		{
			this.aUDJONuVvDpwiyyJWcOAPDHlBuhj = true;
		}
		if (this.aUDJONuVvDpwiyyJWcOAPDHlBuhj)
		{
			this.yHXMKVXVEHMpLlmyWBdlHthSseKEA();
		}
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV && this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb.gzIIkMaidHPMuPBlPQsddPfxxIuE && this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb.sCJPasdRFrnpnyaagiOrgFhXeJCIA())
		{
			this.LzIAbOSochCsEcBgusKUvfVAtbZi();
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00002ED6 File Offset: 0x000010D6
	private void yHXMKVXVEHMpLlmyWBdlHthSseKEA()
	{
		this.aUDJONuVvDpwiyyJWcOAPDHlBuhj = false;
		if (this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb.gzIIkMaidHPMuPBlPQsddPfxxIuE)
		{
			return;
		}
		this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.AfuQvzouuMRDFiSKQhavkiZuIyqEb();
		this.zgsbbFhwgZIaGNLAkMlEmkauDKOAb.VfwQnlbFhenbWmsaMZNkbKAbsjJe();
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000146EC File Offset: 0x000128EC
	private void LzIAbOSochCsEcBgusKUvfVAtbZi()
	{
		this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.hBckdbOauxfIqKzVEyrCQIcfianw();
		if (this.mXLKxaCcmLwAWmEuMJOMParmsldV)
		{
			IList<tVSaMDynmJvIIodDFfUwdLkXbzqo> list = this.OUIFOOXDIXMUHDHoLxEluXmejZWc();
			if (this.ocLYVpcTbvDiTKYhwsGHPmxJaHai(list))
			{
				this.FrAUSTMyhkdMWzobHdegbKvjdKrl(list);
			}
		}
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00014724 File Offset: 0x00012924
	private bool ocLYVpcTbvDiTKYhwsGHPmxJaHai(IList<tVSaMDynmJvIIodDFfUwdLkXbzqo> A_1)
	{
		for (int i = 0; i < this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA.Count; i++)
		{
			if (this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i] != null && !this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i].mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return true;
			}
		}
		int count = A_1.Count;
		for (int j = 0; j < count; j++)
		{
			if (A_1[j] != null && !this.hrkEdmEgeLpglGLqjHWDLKmupsVv(A_1[j].bqtgEgdBrJZwTjmTbLNqxzFWmJNO))
			{
				return true;
			}
		}
		int count2 = this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA.Count;
		for (int k = 0; k < count2; k++)
		{
			if (this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[k] != null && !this.OdcWVXOgGzrJFmlLSaLtVrCWwuij(A_1, this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[k].instanceGuid))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x000147E8 File Offset: 0x000129E8
	private bool hrkEdmEgeLpglGLqjHWDLKmupsVv(Guid A_1)
	{
		int count = this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i] != null && this.ZxSjUlJBeBTSNnaUOavrngoYGGtcA[i].instanceGuid == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00014838 File Offset: 0x00012A38
	private bool OdcWVXOgGzrJFmlLSaLtVrCWwuij(IList<tVSaMDynmJvIIodDFfUwdLkXbzqo> A_1, Guid A_2)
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

	// Token: 0x06000109 RID: 265 RVA: 0x00014878 File Offset: 0x00012A78
	private void CYObuOfhOsefxxeuXgKOSdptNxkF(List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_1, List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> A_2, bool A_3)
	{
		if (A_1 == null)
		{
			return;
		}
		int num = ((A_1 != null) ? A_1.Count : 0);
		int num2 = ((A_2 != null) ? A_2.Count : 0);
		for (int i = 0; i < num; i++)
		{
			MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb = A_1[i];
			if (sffECDiHUjKZZsbmwrGUWOxcCFddb != null)
			{
				bool flag = false;
				if (A_2 != null)
				{
					for (int j = 0; j < num2; j++)
					{
						MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb sffECDiHUjKZZsbmwrGUWOxcCFddb2 = A_2[j];
						if (sffECDiHUjKZZsbmwrGUWOxcCFddb2 != null && sffECDiHUjKZZsbmwrGUWOxcCFddb.instanceGuid == sffECDiHUjKZZsbmwrGUWOxcCFddb2.instanceGuid)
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

	// Token: 0x0600010A RID: 266 RVA: 0x00002F04 File Offset: 0x00001104
	private void qTgfqstOHykmuAJBmjBHyLnSiaaEA(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1, bool A_2)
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

	// Token: 0x0600010B RID: 267 RVA: 0x0001490C File Offset: 0x00012B0C
	private bool UMnIwLAUwluCPWblIMGZjkURpJLU()
	{
		try
		{
			int num = 0;
			nHRCTryDxeEECDZHObRlyyeetwXF.GwmWsJyeJhrdDHNrYMNbMKpQWHMs(null, ref num, ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<CAwdMwtCthcKjXmEmlLjcJodQBjy>());
			if (this.xaCEVRLcTUOQCACGhFHhJrkhABxIA != num)
			{
				this.xaCEVRLcTUOQCACGhFHhJrkhABxIA = num;
				return true;
			}
		}
		catch (Exception ex)
		{
			string text = "Exception getting Raw Input Device List.\n";
			Exception ex2 = ex;
			Logger.Log(text + ((ex2 != null) ? ex2.ToString() : null));
		}
		return this.ftovVCwvIrsNvZVfAxyERUEmVIym > 0 && this.tOxtYWsMlLcAGTRYrHXNPkFrnhtS.lkLKBgZkneKbSuwmSAgqfeMluNXP();
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00002A55 File Offset: 0x00000C55
	[Conditional("DEBUGTHIS")]
	private void QBxeitclIYuqknwktdKCrdTOQCPJA(string A_1)
	{
		Logger.Log(A_1);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00002F3C File Offset: 0x0000113C
	[CompilerGenerated]
	private void FUKDCEhvMqxxfnZmVsKkieaKkxaPA(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1)
	{
		this.qTgfqstOHykmuAJBmjBHyLnSiaaEA(A_1, false);
	}

	// Token: 0x040000C9 RID: 201
	private eJLbozSUjecfeEeeEwSjQuOTaORT tOxtYWsMlLcAGTRYrHXNPkFrnhtS;

	// Token: 0x040000CA RID: 202
	private List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb> ZxSjUlJBeBTSNnaUOavrngoYGGtcA;

	// Token: 0x040000CB RID: 203
	private int UamqZFZazuqShftAmtzsKjjeKZsl;

	// Token: 0x040000CC RID: 204
	private MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW lvxXNkOmhIYKvqjhktKGTVNCwTQV;

	// Token: 0x040000CD RID: 205
	private bool aUDJONuVvDpwiyyJWcOAPDHlBuhj;

	// Token: 0x040000CE RID: 206
	private TimerRealTime anGDhjcCmVEeKXFPRDznbgkDrTAqB;

	// Token: 0x040000CF RID: 207
	private OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool> PVuWVjuGJgwhwummaHsJKoeftwxJ;

	// Token: 0x040000D0 RID: 208
	private OIdhVqgnqKAGkyMQixLtMZRmyovQA<bool> zgsbbFhwgZIaGNLAkMlEmkauDKOAb;

	// Token: 0x040000D1 RID: 209
	private int ftovVCwvIrsNvZVfAxyERUEmVIym;

	// Token: 0x040000D2 RID: 210
	private int xaCEVRLcTUOQCACGhFHhJrkhABxIA;

	// Token: 0x040000D3 RID: 211
	private ConfigVars qXTlVJLGzNNeDZzxybrScSjLmhCy;

	// Token: 0x040000D4 RID: 212
	private pdZbsYKWMsxxUIWtRSmSPbWHFntHA aRiTpHxBTgqXBIXpCOVsrKllNmhW;

	// Token: 0x040000D5 RID: 213
	private Action<int, ControllerDataUpdater> PtVReJqmBbAMbkqrNxYqnvFihZWv;

	// Token: 0x040000D6 RID: 214
	private PlatformInputManager TnWAvlkrAgGUuQqXdFQMVnshCFLhA;

	// Token: 0x040000D7 RID: 215
	private readonly XlDbIWgUXgqDRSuHQDpnIuRGdOpqA NSNxMYlOmjyaUIOcObPWJZMdkAAf;

	// Token: 0x040000D8 RID: 216
	private readonly VQvGcBjDSdVWoktUIprMVbQYkYRI cXiOFRBrRQDNaDvpawSmFzZmeDlN;

	// Token: 0x040000D9 RID: 217
	private readonly bool mXLKxaCcmLwAWmEuMJOMParmsldV;

	// Token: 0x040000DA RID: 218
	private readonly bool rflTwmbPbsZzLRXoSNCTYFAuIgWD;

	// Token: 0x040000DB RID: 219
	private readonly bool nnwwCPRTMzvKOhvhknOTBhlGNmIK;

	// Token: 0x040000DC RID: 220
	private readonly Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> pBeCewEVUcTivUHdopqSJuQwqiQL;

	// Token: 0x040000DD RID: 221
	private readonly Func<int> iitJmsqlXdRMkBDOcCJLKQwOlrMab;

	// Token: 0x02000019 RID: 25
	private class SffECDiHUjKZZsbmwrGUWOxcCFddb : IInputManagerJoystick, IInputManagerJoystickPublic
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00002F46 File Offset: 0x00001146
		public bool DnTamkzhzUIttXOhMGBlcgeFDBCyA
		{
			get
			{
				return this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null && this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.QIDnJWjxdMeMWbfOHHbciTrpwUXbA != null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00002F60 File Offset: 0x00001160
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00002F68 File Offset: 0x00001168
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002F71 File Offset: 0x00001171
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00002F79 File Offset: 0x00001179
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00002F82 File Offset: 0x00001182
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0001498C File Offset: 0x00012B8C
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00002AC4 File Offset: 0x00000CC4
		[CustomObfuscation(rename = false)]
		public int unityId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00002FBF File Offset: 0x000011BF
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00002FC7 File Offset: 0x000011C7
		[CustomObfuscation(rename = false)]
		public Controller.Extension extension { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00002FD0 File Offset: 0x000011D0
		[CustomObfuscation(rename = false)]
		public Guid instanceGuid
		{
			get
			{
				return this.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00002FD8 File Offset: 0x000011D8
		[CustomObfuscation(rename = false)]
		public Guid persistentGuid
		{
			get
			{
				return this.instanceGuid;
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002FE0 File Offset: 0x000011E0
		[CustomObfuscation(rename = false)]
		public void SetVibration(float amount, int motorIndex)
		{
			this.mfzThJBopfpfZsHnazMrDDYERenR;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002FE0 File Offset: 0x000011E0
		[CustomObfuscation(rename = false)]
		public void StopVibration()
		{
			this.mfzThJBopfpfZsHnazMrDDYERenR;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00002FE9 File Offset: 0x000011E9
		public bool mfzThJBopfpfZsHnazMrDDYERenR
		{
			get
			{
				return !this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA && this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null && this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.mfzThJBopfpfZsHnazMrDDYERenR;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00003008 File Offset: 0x00001208
		public SffECDiHUjKZZsbmwrGUWOxcCFddb(tVSaMDynmJvIIodDFfUwdLkXbzqo A_1, DeviceType A_2, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_3)
		{
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = A_1;
			this.WKRLqJcRhqakfOibmpZtzeKDoWoS = A_2;
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_3;
			this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM = -1;
			this.WMKCnXERvzDnEvOcgjagIFpCogBW = -1;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000149B8 File Offset: 0x00012BB8
		public void fieCUlZBQKvtmHWwvUUyRKYFilMA()
		{
			if (!this.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return;
			}
			string text = ((!string.IsNullOrEmpty(this.WpaazENZVHWalpkzhWgiXJTzORnh)) ? this.WpaazENZVHWalpkzhWgiXJTzORnh : this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm);
			Guid guid = this.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA;
			this.DmlvSedybaMfEvHfhDtNeQAqAEPGb = MiscTools.CreateGuidHashSHA1(text + guid.ToString());
			this.tpebtbBxFLdcINgrNNuqButCThFL = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			this.ykztSRapGmpeVgLamZAuBXKRdFCT = this.vLaaBgaKFLQczokgcihjAkbcGHeaA + this.CBmhutjnHvvvUjSRESwYPSFtEPZp * 8;
			this.GOFgEzQGyWTfRFJLutEjeqRbSBXk();
			this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.hardwareMapIdentifier.guid;
			this.AkLADYodXJnJGGPNhOSasrseqMjB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.controllerName;
			this.xRXanawxgBfxcpWcTGUgoEqgkUbA = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB == Guid.Empty;
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv = new float[this.tpebtbBxFLdcINgrNNuqButCThFL];
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL = new float[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			this.tDvOsHBLgruzPCsYBusePXvJeHlp = new bool[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg != null && this.ykztSRapGmpeVgLamZAuBXKRdFCT > 0)
			{
				InputPlatform platform = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map.platform;
				if (platform == InputPlatform.WindowsRawInput)
				{
					HardwareJoystickMap.Platform_RawInput_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_RawInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
					if (buttons_orig != null)
					{
						for (int i = 0; i < buttons_orig.Length; i++)
						{
							this.tDvOsHBLgruzPCsYBusePXvJeHlp[i] = buttons_orig[i].buttonInfo.isPressureSensitive;
						}
					}
				}
				else if (platform == InputPlatform.WindowsDirectInput)
				{
					HardwareJoystickMap.Platform_DirectInput_Base.Button[] buttons_orig2 = ((HardwareJoystickMap.Platform_DirectInput_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
					if (buttons_orig2 != null)
					{
						for (int j = 0; j < buttons_orig2.Length; j++)
						{
							this.tDvOsHBLgruzPCsYBusePXvJeHlp[j] = buttons_orig2[j].buttonInfo.isPressureSensitive;
						}
					}
				}
			}
			this.EpOZRSQTDGcEzKOQPltavMAoDpDo = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.vrCCzgFZdKLPSuSxApYIZEeulJSdb;
			this.Update();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00014B78 File Offset: 0x00012D78
		public void pMIIUYfsWNathqBSSRPzYKUyZDkk(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1)
		{
			if (!this.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return;
			}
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
			for (int j = 0; j < MathTools.Min(this.tDvOsHBLgruzPCsYBusePXvJeHlp.Length, A_1.tDvOsHBLgruzPCsYBusePXvJeHlp.Length); j++)
			{
				this.tDvOsHBLgruzPCsYBusePXvJeHlp[j] = A_1.tDvOsHBLgruzPCsYBusePXvJeHlp[j];
			}
			for (int k = 0; k < MathTools.Min(this.AVYDYKpOclvlYpRHMUhMqUPLvHBv.Length, A_1.AVYDYKpOclvlYpRHMUhMqUPLvHBv.Length); k++)
			{
				this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[k] = A_1.AVYDYKpOclvlYpRHMUhMqUPLvHBv[k];
			}
			this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = A_1.ILBfBmhpjbWbHVkbDhreDSFmGHJd;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00014C48 File Offset: 0x00012E48
		[CustomObfuscation(rename = false)]
		public void Update()
		{
			if (!this.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return;
			}
			bool[] array = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.LvUKwXgAzNmdSRejgNvhWgcAhxQM;
			int[] array2 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.xODtnWxOkKdpjjUPbqKVcVQoKHvJ;
			this.FYQGHQTzShsfzcxmrQDHTatNLkCA(array, array2);
			this.kPgCAIisZCleKjytYcMeUvQgXrdL(array, array2);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00014C88 File Offset: 0x00012E88
		[CustomObfuscation(rename = false)]
		public void FillData(ControllerDataUpdater dataUpdater)
		{
			if (!this.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return;
			}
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
				if (this.tDvOsHBLgruzPCsYBusePXvJeHlp[j])
				{
					dataUpdater.buttonPressureValues[j] = this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[j];
				}
				else
				{
					dataUpdater.buttonValues[j] = ((this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[j] > 0f) ? true : false);
				}
			}
			if (this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && !dataUpdater.hasReceivedInput)
			{
				dataUpdater.hasReceivedInput = true;
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00014D48 File Offset: 0x00012F48
		public int LrvgZEEhMQoBSdAXkctlUzMpepINb(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1)
		{
			if (!this.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return 0;
			}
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
			if (this.DnTamkzhzUIttXOhMGBlcgeFDBCyA != A_1.DnTamkzhzUIttXOhMGBlcgeFDBCyA)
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

		// Token: 0x06000123 RID: 291 RVA: 0x00014DDC File Offset: 0x00012FDC
		private BridgedControllerHWInfo AlOBaihKsgEooBEKIMoHBerMcLbiA()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedControllerHWInfo);
			return bridgedControllerHWInfo;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00014DF8 File Offset: 0x00012FF8
		[CustomObfuscation(rename = false)]
		public BridgedController ToBridgedController()
		{
			if (!this.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return null;
			}
			BridgedController bridgedController = new BridgedController();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedController);
			return bridgedController;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00003033 File Offset: 0x00001233
		[CustomObfuscation(rename = false)]
		public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
		{
			return new ControllerDisconnectedEventArgs(this.WMKCnXERvzDnEvOcgjagIFpCogBW);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00014E20 File Offset: 0x00013020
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
			else if (platform == InputPlatform.WindowsDirectInput)
			{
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
			else
			{
				if (platform != InputPlatform.InternalDriver)
				{
					return;
				}
				HardwareJoystickMap.Platform_InternalDriver_Base.Axis[] axes_orig3 = ((HardwareJoystickMap.Platform_InternalDriver_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Axes_orig;
				if (axes_orig3 == null)
				{
					return;
				}
				for (int k = 0; k < axes_orig3.Length; k++)
				{
					this.YfwNYIZFAgBLbLVFsYbXRdCqHfCc(axes_orig3[k], k, A_1, A_2);
				}
				return;
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00014F04 File Offset: 0x00013104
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
			else if (platform == InputPlatform.WindowsDirectInput)
			{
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
			else
			{
				if (platform != InputPlatform.InternalDriver)
				{
					return;
				}
				HardwareJoystickMap.Platform_InternalDriver_Base.Button[] buttons_orig3 = ((HardwareJoystickMap.Platform_InternalDriver_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
				if (buttons_orig3 == null)
				{
					return;
				}
				for (int k = 0; k < buttons_orig3.Length; k++)
				{
					this.bCBEfaROHMUzljrxZuckClbjeTRH(buttons_orig3[k], k, A_1, A_2);
				}
				return;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00014FE8 File Offset: 0x000131E8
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

		// Token: 0x06000129 RID: 297 RVA: 0x0001503C File Offset: 0x0001323C
		private void QALJPEjAgGHkIANhTsObisGUXEfqA(HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base A_1, int A_2, bool[] A_3, int[] A_4)
		{
			if (A_2 >= this.ykztSRapGmpeVgLamZAuBXKRdFCT)
			{
				throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
			}
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] = this.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1, A_3, A_4);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] != 0f)
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00015090 File Offset: 0x00013290
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base A_1, bool[] A_2, int[] A_3)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Axis)
			{
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis == 0)
				{
					return 0f;
				}
				int num;
				if (sourceAxis >= 1 && sourceAxis <= 11)
				{
					num = 0;
				}
				else
				{
					if (sourceAxis != 1000)
					{
						return 0f;
					}
					HardwareJoystickMap.Platform_RawInput_Base.Axis axis = A_1 as HardwareJoystickMap.Platform_RawInput_Base.Axis;
					if (axis == null)
					{
						return 0f;
					}
					num = axis.sourceOtherAxis;
				}
				return this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((RawInputAxis)sourceAxis, num);
			}
			else if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				int sourceButton = A_1.sourceButton;
				if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 256)
				{
					return 0f;
				}
				if (!A_2[sourceButton])
				{
					return 0f;
				}
				float num2;
				if (A_1.buttonAxisContribution == Pole.Positive)
				{
					num2 = 1f;
				}
				else
				{
					num2 = -1f;
				}
				return num2;
			}
			else if (A_1.sourceType == HardwareElementSourceTypeWithHat.Hat)
			{
				int sourceHat = A_1.sourceHat;
				if (sourceHat < 0 || sourceHat >= this.CBmhutjnHvvvUjSRESwYPSFtEPZp || sourceHat >= 4)
				{
					return 0f;
				}
				int num3 = A_3[sourceHat];
				if (num3 < 0)
				{
					return 0f;
				}
				float num4;
				if (A_1.sourceHatDirection == AxisDirection.Horizontal)
				{
					num4 = this.aCPOgyoPsSJNEEZHvicokaKpGhJQ(num3, AxisDirection.Horizontal);
					if (A_1.sourceHatRange != AxisRange.Full)
					{
						if (A_1.sourceHatRange == AxisRange.Positive)
						{
							if (num4 < 0f)
							{
								return 0f;
							}
						}
						else if (num4 > 0f)
						{
							return 0f;
						}
					}
				}
				else
				{
					num4 = this.aCPOgyoPsSJNEEZHvicokaKpGhJQ(num3, AxisDirection.Vertical);
					if (A_1.sourceHatRange != AxisRange.Full)
					{
						if (A_1.sourceHatRange == AxisRange.Positive)
						{
							if (num4 < 0f)
							{
								return 0f;
							}
						}
						else if (num4 > 0f)
						{
							return 0f;
						}
					}
				}
				if (A_1.invert)
				{
					num4 *= -1f;
				}
				return num4;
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
					float num5;
					if (customCalculationSourceData[i] != null && customCalculationSourceData[i].sourceType == 1 && this.BPUMEkmSOzkNusGbotLiJwJwPoaP(customCalculationSourceData[i], out num5))
					{
						customCalculation.AddData(num5);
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

		// Token: 0x0600012B RID: 299 RVA: 0x00003040 File Offset: 0x00001240
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(RawInputAxis A_1, int A_2)
		{
			return this.iILoKzyfhxJaZWuDKwVFNgksEBfbA((this.EpOZRSQTDGcEzKOQPltavMAoDpDo as YbFyJnIzDZsqRDTQxJjulkKsEtjcA).RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1, A_2));
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000152D4 File Offset: 0x000134D4
		private float lgCFpiFitAfPcatEBYUAIngRrzckA(HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base A_1, bool[] A_2, int[] A_3)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				if (A_1.ignoreIfButtonsActive)
				{
					for (int i = 0; i < A_1.ignoreIfButtonsActiveButtons.Length; i++)
					{
						if (A_2[A_1.ignoreIfButtonsActiveButtons[i]])
						{
							return 0f;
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
							return 0f;
						}
						flag = true;
					}
					if (flag)
					{
						return 1f;
					}
					return 0f;
				}
				else
				{
					int sourceButton = A_1.sourceButton;
					if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 256)
					{
						return 0f;
					}
					if (!A_2[sourceButton])
					{
						return 0f;
					}
					return 1f;
				}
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
							return 0f;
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
						if (!customCalculation.Process())
						{
							return 0f;
						}
						if (customCalculation.Result.type != TypeWrapper.DataType.Single)
						{
							return 0f;
						}
						if (customCalculation.Result == 0f)
						{
							return 0f;
						}
						return 1f;
					}
					return 0f;
				}
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis == 0)
				{
					return 0f;
				}
				int num2;
				if (sourceAxis >= 1 && sourceAxis <= 11)
				{
					num2 = 0;
				}
				else
				{
					if (sourceAxis != 1000)
					{
						return 0f;
					}
					HardwareJoystickMap.Platform_RawInput_Base.Button button = A_1 as HardwareJoystickMap.Platform_RawInput_Base.Button;
					if (button == null)
					{
						return 0f;
					}
					num2 = button.sourceOtherAxis;
				}
				float num3 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((RawInputAxis)sourceAxis, num2);
				float num4 = MathTools.Abs(num3);
				if (num4 <= A_1.axisDeadZone)
				{
					return 0f;
				}
				if (A_1.sourceAxisPole == Pole.Positive)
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
				return num4;
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00002702 File Offset: 0x00000902
		private float iILoKzyfhxJaZWuDKwVFNgksEBfbA(int A_1)
		{
			if (A_1 == 0)
			{
				return 0f;
			}
			return MathTools.Clamp((float)MathTools.Abs(A_1) / 65535f * (float)MathTools.Sign(A_1), -1f, 1f);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00015640 File Offset: 0x00013840
		private float rJLgZkZRcQEsRHXDuaPLCbRJszxHc(int A_1, int A_2, HatType A_3)
		{
			if (A_1 < 0)
			{
				return 0f;
			}
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg.isUnknownController && !InputTools.HandleForced4WayHatsOnUnknownControllers(A_2, ref A_3))
			{
				return 0f;
			}
			int num = 4500 * A_2;
			if (A_3 == HatType.EightWay && A_1 != num)
			{
				return 0f;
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
			if (A_1 < num + num3 && A_1 > num - num3)
			{
				return 1f;
			}
			return 0f;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00011788 File Offset: 0x0000F988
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

		// Token: 0x06000130 RID: 304 RVA: 0x000156D0 File Offset: 0x000138D0
		private bool ijPAWbRpgLDswADEXFyxdxmyxHsc(HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData A_1, bool[] A_2, out bool A_3)
		{
			A_3 = false;
			if (A_1.sourceType != 0)
			{
				return false;
			}
			int sourceButton = A_1.sourceButton;
			if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 256)
			{
				return false;
			}
			A_3 = A_2[sourceButton];
			return true;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00015710 File Offset: 0x00013910
		private bool BPUMEkmSOzkNusGbotLiJwJwPoaP(HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData A_1, out float A_2)
		{
			A_2 = 0f;
			if (A_1.sourceType != 1)
			{
				return false;
			}
			if (A_1.sourceAxis == 0)
			{
				return false;
			}
			A_2 = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO((RawInputAxis)A_1.sourceAxis, A_1.sourceOtherAxis);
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

		// Token: 0x06000132 RID: 306 RVA: 0x0000305A File Offset: 0x0000125A
		private ControlDeviceType xpmHhCXKiZhnkdeffGwjKlJWgOoHA(DeviceType A_1)
		{
			if (A_1 == DeviceType.Keyboard)
			{
				return ControlDeviceType.Keyboard;
			}
			if (A_1 == DeviceType.Joystick)
			{
				return ControlDeviceType.Joystick;
			}
			if (A_1 == DeviceType.Gamepad)
			{
				return ControlDeviceType.Gamepad;
			}
			if (A_1 == DeviceType.Mouse)
			{
				return ControlDeviceType.Mouse;
			}
			if (A_1 == DeviceType.MultiAxisController)
			{
				return ControlDeviceType.Joystick;
			}
			return ControlDeviceType.Unknown;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001581C File Offset: 0x00013A1C
		private void YfwNYIZFAgBLbLVFsYbXRdCqHfCc(HardwareJoystickMap.Platform_InternalDriver_Base.Axis A_1, int A_2, bool[] A_3, int[] A_4)
		{
			if (A_2 >= this.tpebtbBxFLdcINgrNNuqButCThFL)
			{
				throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
			}
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[A_2] = this.tWlrWJQmIetFpkkgcHChRqszlKYq(A_1, A_3, A_4);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[A_2] != 0f)
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00015870 File Offset: 0x00013A70
		private void bCBEfaROHMUzljrxZuckClbjeTRH(HardwareJoystickMap.Platform_InternalDriver_Base.Button A_1, int A_2, bool[] A_3, int[] A_4)
		{
			if (A_2 >= this.ykztSRapGmpeVgLamZAuBXKRdFCT)
			{
				throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
			}
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] = this.JxGEFnZPectnrpKLilzkquuNNCAt(A_1, A_3, A_4);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] != 0f)
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000158C4 File Offset: 0x00013AC4
		private float tWlrWJQmIetFpkkgcHChRqszlKYq(HardwareJoystickMap.Platform_InternalDriver_Base.Axis A_1, bool[] A_2, int[] A_3)
		{
			if (A_1.sourceType == 1)
			{
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis < 0 || sourceAxis >= this.eKPGFOcFPlOtHErqouZhkojiFTgT || sourceAxis >= 56)
				{
					return 0f;
				}
				return this.tWlrWJQmIetFpkkgcHChRqszlKYq(sourceAxis);
			}
			else if (A_1.sourceType == 0)
			{
				int sourceButton = A_1.sourceButton;
				if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 256)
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
			else
			{
				if (A_1.sourceType != 2)
				{
					return 0f;
				}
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
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000307B File Offset: 0x0000127B
		private float tWlrWJQmIetFpkkgcHChRqszlKYq(int A_1)
		{
			return (this.EpOZRSQTDGcEzKOQPltavMAoDpDo as RPvPKJsKVrSRHegDNaIXNZVgazQJ).RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00015A20 File Offset: 0x00013C20
		private float JxGEFnZPectnrpKLilzkquuNNCAt(HardwareJoystickMap.Platform_InternalDriver_Base.Button A_1, bool[] A_2, int[] A_3)
		{
			if (A_1.sourceType == 0)
			{
				int sourceButton = A_1.sourceButton;
				if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 256)
				{
					return 0f;
				}
				if (!A_2[sourceButton])
				{
					return 0f;
				}
				return 1f;
			}
			else
			{
				if (A_1.sourceType != 1)
				{
					if (A_1.sourceType == 2)
					{
						int sourceHat = A_1.sourceHat;
						if (sourceHat < 0 || sourceHat >= this.CBmhutjnHvvvUjSRESwYPSFtEPZp || sourceHat >= 4)
						{
							return 0f;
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
					return 0f;
				}
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis < 0 || sourceAxis >= this.eKPGFOcFPlOtHErqouZhkojiFTgT || sourceAxis >= 56)
				{
					return 0f;
				}
				float num = this.tWlrWJQmIetFpkkgcHChRqszlKYq(sourceAxis);
				if (MathTools.Abs(num) <= A_1.axisDeadZone)
				{
					return 0f;
				}
				if (A_1.sourceAxisPole == Pole.Positive)
				{
					if (num < 0f)
					{
						return 0f;
					}
				}
				else if (num > 0f)
				{
					return 0f;
				}
				return 1f;
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00015BC4 File Offset: 0x00013DC4
		private bool ZnSfXFFulIyazQbSsRsmNTYxdMicA(int A_1, int A_2, HatType A_3)
		{
			if (A_1 < 0)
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

		// Token: 0x06000139 RID: 313 RVA: 0x00011788 File Offset: 0x0000F988
		private float QZcxehdAWxOXAkeGkdEvdprpLYyQA(int A_1, AxisDirection A_2)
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

		// Token: 0x0600013A RID: 314 RVA: 0x00015C28 File Offset: 0x00013E28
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

		// Token: 0x0600013B RID: 315 RVA: 0x00015C84 File Offset: 0x00013E84
		private string QXWIMydqfPoPYXywmoCBCoWEMtWP()
		{
			return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}{4}", new object[]
			{
				ReInput.currentPlatform.ToString(),
				this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.huxsjaSBfGNmgwDxfAXUgwSOGEkEA,
				(this.OWOREksjiZQapHLmjAapSbSeGvez && !string.IsNullOrEmpty(this.WpaazENZVHWalpkzhWgiXJTzORnh)) ? this.WpaazENZVHWalpkzhWgiXJTzORnh : this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm,
				this.cpDCzwNsSdBNnbYZSbnrnaDmjfMZ.ToString("X4"),
				this.GnhimHdHCdjfRmNNYEmUFFgApqouA.ToString("X4")
			}));
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00015D1C File Offset: 0x00013F1C
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedControllerHWInfo A_1)
		{
			A_1.inputManagerSource = InputSource.RawInput;
			A_1.inputSource = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.huxsjaSBfGNmgwDxfAXUgwSOGEkEA;
			A_1.deviceType = this.xpmHhCXKiZhnkdeffGwjKlJWgOoHA(this.WKRLqJcRhqakfOibmpZtzeKDoWoS);
			A_1.hardwareIdentifier = this.QXWIMydqfPoPYXywmoCBCoWEMtWP();
			A_1.hardwareAxisCount = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			A_1.hardwareButtonCount = this.vLaaBgaKFLQczokgcihjAkbcGHeaA;
			A_1.hardwareHatCount = this.CBmhutjnHvvvUjSRESwYPSFtEPZp;
			A_1.hw_productName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.hw_deviceGuid = this.instanceGuid;
			A_1.hw_vendorId = this.GnhimHdHCdjfRmNNYEmUFFgApqouA;
			A_1.hw_productId = this.cpDCzwNsSdBNnbYZSbnrnaDmjfMZ;
			A_1.hw_pidVid = new PidVid(this.zAwiDgjZxSrjgVRnYuQKHWBoVsqDA);
			A_1.hw_isBluetoothDevice = this.OWOREksjiZQapHLmjAapSbSeGvez;
			A_1.hw_bluetoothDeviceName = this.WpaazENZVHWalpkzhWgiXJTzORnh;
			A_1.hw_supportsVibration = this.bniZbaELVQduPyLUUMiwkSPtGTcc;
			A_1.hw_localVibrationMotorCount = this.yWwRPLfZDVNArIcTqOdiSuBCOaqF;
			A_1.definitionMatchTag = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.xLrraabjLxBOQKXHshjdZYnIsyYL;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00015E08 File Offset: 0x00014008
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
			A_1.isButtonPressureSensitive = new bool[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			Array.Copy(this.tDvOsHBLgruzPCsYBusePXvJeHlp, A_1.isButtonPressureSensitive, this.ykztSRapGmpeVgLamZAuBXKRdFCT);
			A_1.unknownControllerHats = this.QtOQRKBKaFXnkHAkfNgIMAbwKKGi();
			A_1.controllerTypeGuid = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB;
			A_1.controllerExtension = this.extension;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00015EBC File Offset: 0x000140BC
		private void DFoImOGCwCFojdzaOGfqQBCATJfdA()
		{
			for (int i = 0; i < this.ykztSRapGmpeVgLamZAuBXKRdFCT; i++)
			{
				this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[i] = 0f;
			}
			for (int j = 0; j < this.tpebtbBxFLdcINgrNNuqButCThFL; j++)
			{
				this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[j] = 0f;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00015F08 File Offset: 0x00014108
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

		// Token: 0x06000140 RID: 320 RVA: 0x0000308E File Offset: 0x0000128E
		public void GrwGosUQDXkAAFogxIRNahwqTVnCA()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00015F80 File Offset: 0x00014180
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

		// Token: 0x06000142 RID: 322 RVA: 0x0000309D File Offset: 0x0000129D
		protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000030B1 File Offset: 0x000012B1
		public static int NeMfAISFcAFgxopxAoPGigsgzkkR(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_0, MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1)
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

		// Token: 0x06000144 RID: 324 RVA: 0x000030D4 File Offset: 0x000012D4
		public static int DeaTGqzDysDKFhSJPGeeeGlzWsNuA(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_0, MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1)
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

		// Token: 0x040000DE RID: 222
		private int WMKCnXERvzDnEvOcgjagIFpCogBW;

		// Token: 0x040000DF RID: 223
		private int ZEbHYxeYaqDBCLJkXFRWHXPQqujM;

		// Token: 0x040000E0 RID: 224
		public Guid YMNDyCEsDGiNVaBSKkbCILSlwmRiB;

		// Token: 0x040000E1 RID: 225
		public string AkLADYodXJnJGGPNhOSasrseqMjB;

		// Token: 0x040000E2 RID: 226
		private readonly tVSaMDynmJvIIodDFfUwdLkXbzqo GYKIuQTjKNfHXEPpHFSFfXSEdPrdb;

		// Token: 0x040000E3 RID: 227
		private readonly DeviceType WKRLqJcRhqakfOibmpZtzeKDoWoS;

		// Token: 0x040000E4 RID: 228
		public string lencmqNyuCJYFrMuzyaZnULlFWvf;

		// Token: 0x040000E5 RID: 229
		public string BUkVGCVLFWiSjoGtUnQCMNTpOQUm;

		// Token: 0x040000E6 RID: 230
		public string WpaazENZVHWalpkzhWgiXJTzORnh;

		// Token: 0x040000E7 RID: 231
		public int cpDCzwNsSdBNnbYZSbnrnaDmjfMZ;

		// Token: 0x040000E8 RID: 232
		public int GnhimHdHCdjfRmNNYEmUFFgApqouA;

		// Token: 0x040000E9 RID: 233
		public Guid dHeWNIXRKSucVWHohbWBFhiWPCuWA;

		// Token: 0x040000EA RID: 234
		public Guid zAwiDgjZxSrjgVRnYuQKHWBoVsqDA;

		// Token: 0x040000EB RID: 235
		public Guid DmlvSedybaMfEvHfhDtNeQAqAEPGb;

		// Token: 0x040000EC RID: 236
		public int dqAAZfnZoPQnUJuWZpjQzprAAANkA;

		// Token: 0x040000ED RID: 237
		public int tpebtbBxFLdcINgrNNuqButCThFL;

		// Token: 0x040000EE RID: 238
		public int ykztSRapGmpeVgLamZAuBXKRdFCT;

		// Token: 0x040000EF RID: 239
		public int eKPGFOcFPlOtHErqouZhkojiFTgT;

		// Token: 0x040000F0 RID: 240
		public int vLaaBgaKFLQczokgcihjAkbcGHeaA;

		// Token: 0x040000F1 RID: 241
		public int CBmhutjnHvvvUjSRESwYPSFtEPZp;

		// Token: 0x040000F2 RID: 242
		public bool qGEboQjQFiJcezsXeJrjfiMjoQpR;

		// Token: 0x040000F3 RID: 243
		public bool OWOREksjiZQapHLmjAapSbSeGvez;

		// Token: 0x040000F4 RID: 244
		public bool bniZbaELVQduPyLUUMiwkSPtGTcc;

		// Token: 0x040000F5 RID: 245
		public int yWwRPLfZDVNArIcTqOdiSuBCOaqF;

		// Token: 0x040000F6 RID: 246
		private float[] AVYDYKpOclvlYpRHMUhMqUPLvHBv;

		// Token: 0x040000F7 RID: 247
		private float[] oJiNpnWIKkgvVZbYcgkQpfhdCdVL;

		// Token: 0x040000F8 RID: 248
		private bool[] tDvOsHBLgruzPCsYBusePXvJeHlp;

		// Token: 0x040000F9 RID: 249
		private HardwareJoystickMap_InputManager QiNygOJBEjbBXxznTpjUYtxFsOQg;

		// Token: 0x040000FA RID: 250
		private bpUBssujIQEmBvpnBdumwnjFQXdl EpOZRSQTDGcEzKOQPltavMAoDpDo;

		// Token: 0x040000FB RID: 251
		private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

		// Token: 0x040000FC RID: 252
		private bool xRXanawxgBfxcpWcTGUgoEqgkUbA;

		// Token: 0x040000FD RID: 253
		private bool ILBfBmhpjbWbHVkbDhreDSFmGHJd;

		// Token: 0x040000FE RID: 254
		[CompilerGenerated]
		private Controller.Extension ZIxesxaqOtXDUqrUkbjPgvQYeWKh;

		// Token: 0x040000FF RID: 255
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
	}

	// Token: 0x0200001A RID: 26
	private class aUbWTNGBSmQZQTCjLFEpUnWbarZW
	{
		// Token: 0x06000145 RID: 325 RVA: 0x000030F7 File Offset: 0x000012F7
		public aUbWTNGBSmQZQTCjLFEpUnWbarZW()
		{
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv = new List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GBjaORtzbMdoDwQIAOSFilXeLmEN>();
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00015FB0 File Offset: 0x000141B0
		public void komNLSdnoDSAkJNcIZlntxZqTEgc(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].LrvgZEEhMQoBSdAXkctlUzMpepINb(A_1, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel.Exact))
				{
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PFyanYtrzgcmMLattEZlanmVpfPkA = A_1.instanceGuid;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].DmlvSedybaMfEvHfhDtNeQAqAEPGb = A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PfwKbTEpbdxoXszOPVZgLCTFCVVh = A_1.inputManagerId;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].eKPGFOcFPlOtHErqouZhkojiFTgT = A_1.eKPGFOcFPlOtHErqouZhkojiFTgT;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].vLaaBgaKFLQczokgcihjAkbcGHeaA = A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].CBmhutjnHvvvUjSRESwYPSFtEPZp = A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].ykztSRapGmpeVgLamZAuBXKRdFCT = A_1.ykztSRapGmpeVgLamZAuBXKRdFCT;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].tpebtbBxFLdcINgrNNuqButCThFL = A_1.tpebtbBxFLdcINgrNNuqButCThFL;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].DnTamkzhzUIttXOhMGBlcgeFDBCyA = A_1.DnTamkzhzUIttXOhMGBlcgeFDBCyA;
					this.WwkYxkTekmJaVXuOVZaEjAzSzAom(A_1.rewiredId, A_1.instanceGuid, i);
					return;
				}
			}
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Add(new MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GBjaORtzbMdoDwQIAOSFilXeLmEN
			{
				JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId,
				PFyanYtrzgcmMLattEZlanmVpfPkA = A_1.instanceGuid,
				DmlvSedybaMfEvHfhDtNeQAqAEPGb = A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb,
				PfwKbTEpbdxoXszOPVZgLCTFCVVh = A_1.inputManagerId,
				eKPGFOcFPlOtHErqouZhkojiFTgT = A_1.eKPGFOcFPlOtHErqouZhkojiFTgT,
				vLaaBgaKFLQczokgcihjAkbcGHeaA = A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA,
				CBmhutjnHvvvUjSRESwYPSFtEPZp = A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp,
				ykztSRapGmpeVgLamZAuBXKRdFCT = A_1.ykztSRapGmpeVgLamZAuBXKRdFCT,
				tpebtbBxFLdcINgrNNuqButCThFL = A_1.tpebtbBxFLdcINgrNNuqButCThFL,
				DnTamkzhzUIttXOhMGBlcgeFDBCyA = A_1.DnTamkzhzUIttXOhMGBlcgeFDBCyA
			});
			this.WwkYxkTekmJaVXuOVZaEjAzSzAom(A_1.rewiredId, A_1.instanceGuid, this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count - 1);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00016198 File Offset: 0x00014398
		public bool XKnrPQKtiXdQfPVUskkaQSSbLMZC(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel A_2)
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

		// Token: 0x06000148 RID: 328 RVA: 0x0000310A File Offset: 0x0000130A
		public IEnumerable<MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GBjaORtzbMdoDwQIAOSFilXeLmEN> rYiCClMHfoydDwNAFkHxSVytTbWC(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel A_2)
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

		// Token: 0x06000149 RID: 329 RVA: 0x000161D8 File Offset: 0x000143D8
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

		// Token: 0x0600014A RID: 330 RVA: 0x0001623C File Offset: 0x0001443C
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

		// Token: 0x04000100 RID: 256
		private List<MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GBjaORtzbMdoDwQIAOSFilXeLmEN> iUogYRKpfbnGgyfEvrbFxOXCXmrv;

		// Token: 0x0200001B RID: 27
		public enum GWmIkJmDyfjoqDjkHfHfDLFrsAel
		{
			// Token: 0x04000102 RID: 258
			Exact,
			// Token: 0x04000103 RID: 259
			Approximate
		}

		// Token: 0x0200001C RID: 28
		public class GBjaORtzbMdoDwQIAOSFilXeLmEN
		{
			// Token: 0x0600014B RID: 331 RVA: 0x000162C0 File Offset: 0x000144C0
			public bool LrvgZEEhMQoBSdAXkctlUzMpepINb(MNCrGftDaJbtLRQPWFHofBGXnUpSA.SffECDiHUjKZZsbmwrGUWOxcCFddb A_1, MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel A_2)
			{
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
				if (this.ykztSRapGmpeVgLamZAuBXKRdFCT != A_1.ykztSRapGmpeVgLamZAuBXKRdFCT)
				{
					return false;
				}
				if (this.tpebtbBxFLdcINgrNNuqButCThFL != A_1.tpebtbBxFLdcINgrNNuqButCThFL)
				{
					return false;
				}
				if (this.DnTamkzhzUIttXOhMGBlcgeFDBCyA != A_1.DnTamkzhzUIttXOhMGBlcgeFDBCyA)
				{
					return false;
				}
				if (A_1.rewiredId == this.JtAZiexNuNvGtSRbRsrHsBDmWBhy)
				{
					return true;
				}
				if (A_2 == MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel.Exact)
				{
					return this.PFyanYtrzgcmMLattEZlanmVpfPkA == A_1.instanceGuid;
				}
				if (A_2 == MNCrGftDaJbtLRQPWFHofBGXnUpSA.aUbWTNGBSmQZQTCjLFEpUnWbarZW.GWmIkJmDyfjoqDjkHfHfDLFrsAel.Approximate)
				{
					return this.DmlvSedybaMfEvHfhDtNeQAqAEPGb == A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
				}
				throw new NotImplementedException();
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00016370 File Offset: 0x00014570
			public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
			{
				string text = "" + "rewiredId = " + this.JtAZiexNuNvGtSRbRsrHsBDmWBhy.ToString() + "\n";
				string text2 = "instanceGuid = ";
				Guid guid = this.PFyanYtrzgcmMLattEZlanmVpfPkA;
				string text3 = text + text2 + guid.ToString() + "\n";
				string text4 = "typeIdentifierGuid = ";
				guid = this.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
				return text3 + text4 + guid.ToString() + "\n" + "lastInputManagerId = " + this.PfwKbTEpbdxoXszOPVZgLCTFCVVh.ToString() + "\n" + "hardwareAxisCount = " + this.eKPGFOcFPlOtHErqouZhkojiFTgT.ToString() + "\n" + "hardwareButtonCount = " + this.vLaaBgaKFLQczokgcihjAkbcGHeaA.ToString() + "\n" + "hardwareHatCount = " + this.CBmhutjnHvvvUjSRESwYPSFtEPZp.ToString() + "\n" + "gameButtonCount = " + this.ykztSRapGmpeVgLamZAuBXKRdFCT.ToString() + "\n" + "gameAxisCount = " + this.tpebtbBxFLdcINgrNNuqButCThFL.ToString() + "\n" + "hasDriver = " + this.DnTamkzhzUIttXOhMGBlcgeFDBCyA.ToString() + "\n";
			}

			// Token: 0x04000104 RID: 260
			public int JtAZiexNuNvGtSRbRsrHsBDmWBhy;

			// Token: 0x04000105 RID: 261
			public Guid PFyanYtrzgcmMLattEZlanmVpfPkA;

			// Token: 0x04000106 RID: 262
			public Guid DmlvSedybaMfEvHfhDtNeQAqAEPGb;

			// Token: 0x04000107 RID: 263
			public int PfwKbTEpbdxoXszOPVZgLCTFCVVh;

			// Token: 0x04000108 RID: 264
			public int eKPGFOcFPlOtHErqouZhkojiFTgT;

			// Token: 0x04000109 RID: 265
			public int vLaaBgaKFLQczokgcihjAkbcGHeaA;

			// Token: 0x0400010A RID: 266
			public int CBmhutjnHvvvUjSRESwYPSFtEPZp;

			// Token: 0x0400010B RID: 267
			public int ykztSRapGmpeVgLamZAuBXKRdFCT;

			// Token: 0x0400010C RID: 268
			public int tpebtbBxFLdcINgrNNuqButCThFL;

			// Token: 0x0400010D RID: 269
			public bool DnTamkzhzUIttXOhMGBlcgeFDBCyA;
		}
	}
}
