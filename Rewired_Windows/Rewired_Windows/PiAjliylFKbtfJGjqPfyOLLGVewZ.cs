using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;

// Token: 0x02000068 RID: 104
internal class PiAjliylFKbtfJGjqPfyOLLGVewZ : PlatformInputManager, pdZbsYKWMsxxUIWtRSmSPbWHFntHA
{
	// Token: 0x060003CC RID: 972 RVA: 0x0001B8DC File Offset: 0x00019ADC
	public PiAjliylFKbtfJGjqPfyOLLGVewZ(ConfigVars A_1, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_2, Func<int> A_3, Func<PidVid, bool> A_4)
	{
		try
		{
			this.XoKiUyOJrYMrSRlwqdtsqzfETmmv = A_1;
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_2;
			this.xcTaXXCfLnyJMShHyXhtBSfbRnlq = A_3;
			this.mGTtCKfbVLKPwzPxBemfCmGBXofh = A_4;
			this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA = this;
			this.lHRdFRBgddUnKofQpKzRKYjpIDOL = new NraWIwQtOVqWPnRlxuiTWdvyfwnc(A_1, true, false, false);
			this.lHRdFRBgddUnKofQpKzRKYjpIDOL.VFGmIrNuqompFHeIZVWCKyAQhQlR += new Action(this.SystemDeviceConnected);
			this.BEygXQBvOAjKWDVvJHFwhTPApeGv = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
		}
		catch (Exception)
		{
			this.OnDestroy();
			throw;
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060003CD RID: 973 RVA: 0x00004398 File Offset: 0x00002598
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			return this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA;
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060003CE RID: 974 RVA: 0x000043A0 File Offset: 0x000025A0
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA;
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060003CF RID: 975 RVA: 0x000043A8 File Offset: 0x000025A8
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return this.lHRdFRBgddUnKofQpKzRKYjpIDOL;
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060003D0 RID: 976 RVA: 0x000043B0 File Offset: 0x000025B0
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			return InputSource.WindowsGamingInput;
		}
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x000043B4 File Offset: 0x000025B4
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		this.YhGzsVicSfhNIzvszkSdZVijENzW = new PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA();
		this.lHRdFRBgddUnKofQpKzRKYjpIDOL.hBckdbOauxfIqKzVEyrCQIcfianw();
		this.FrAUSTMyhkdMWzobHdegbKvjdKrl();
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x0001B968 File Offset: 0x00019B68
	[CustomObfuscation(rename = false)]
	public override void Update(UpdateLoopType updateLoop)
	{
		if (this.lHRdFRBgddUnKofQpKzRKYjpIDOL != null)
		{
			this.lHRdFRBgddUnKofQpKzRKYjpIDOL.Update();
		}
		if (this.GnUbtusobQcueMjFbejZaeghmJuq)
		{
			this.dUVNpcJbobDqzHlyXMrLwoSgKgZxA();
		}
		if (this.lHRdFRBgddUnKofQpKzRKYjpIDOL != null)
		{
			this.lHRdFRBgddUnKofQpKzRKYjpIDOL.UpdateDevices(updateLoop);
		}
		this.iSdEBANbbLcWyvhkMCWudwTDlfqq();
		if (this.lHRdFRBgddUnKofQpKzRKYjpIDOL != null)
		{
			this.lHRdFRBgddUnKofQpKzRKYjpIDOL.UpdateFinished();
		}
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x0001B9C4 File Offset: 0x00019BC4
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		if (this.TMPacopRPvzTkyQfhbffOcmnHToI != null)
		{
			int count = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i] != null)
				{
					this.TMPacopRPvzTkyQfhbffOcmnHToI[i].Dispose();
				}
			}
		}
		if (this.lHRdFRBgddUnKofQpKzRKYjpIDOL != null)
		{
			this.lHRdFRBgddUnKofQpKzRKYjpIDOL.Dispose();
		}
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x000043D2 File Offset: 0x000025D2
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.BEygXQBvOAjKWDVvJHFwhTPApeGv;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x0001BA24 File Offset: 0x00019C24
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int inputManagerId, ControllerDataUpdater data)
	{
		for (int i = 0; i < this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA; i++)
		{
			if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i].inputManagerId == inputManagerId)
			{
				this.TMPacopRPvzTkyQfhbffOcmnHToI[i].FillData(data);
				return;
			}
		}
		Logger.LogError("Invalid joystick Id " + inputManagerId.ToString() + "!");
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x000043DA File Offset: 0x000025DA
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
		this.GnUbtusobQcueMjFbejZaeghmJuq = true;
		if (this._SystemDeviceConnectedEvent != null)
		{
			this._SystemDeviceConnectedEvent.Invoke();
		}
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x000043F6 File Offset: 0x000025F6
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
		this.GnUbtusobQcueMjFbejZaeghmJuq = true;
		if (this._SystemDeviceDisconnectedEvent != null)
		{
			this._SystemDeviceDisconnectedEvent.Invoke();
		}
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00002987 File Offset: 0x00000B87
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x00004412 File Offset: 0x00002612
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		return this.lHRdFRBgddUnKofQpKzRKYjpIDOL.zzmGOlkluMkgPpedGcnfGGzipmCGB;
	}

	// Token: 0x060003DA RID: 986 RVA: 0x0000441F File Offset: 0x0000261F
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		return this.lHRdFRBgddUnKofQpKzRKYjpIDOL.JqehMWOCEdGokesYwcWyBMZeWQtJB;
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x060003DB RID: 987 RVA: 0x00003511 File Offset: 0x00001711
	FtihauKxvHeWtTboNlOCJnMibaEF pdZbsYKWMsxxUIWtRSmSPbWHFntHA.JbCTZBeeoKEMXmXxGpCrVjrKEIiD
	{
		get
		{
			return FtihauKxvHeWtTboNlOCJnMibaEF.WindowsGamingInput;
		}
	}

	// Token: 0x060003DC RID: 988 RVA: 0x0000442C File Offset: 0x0000262C
	bool pdZbsYKWMsxxUIWtRSmSPbWHFntHA.FsXgepUjPcmFBTHfLgXhGXFGxMApA(string A_1, string A_2, string A_3, PidVid A_4)
	{
		return this.mGTtCKfbVLKPwzPxBemfCmGBXofh.Invoke(A_4) || this.lHRdFRBgddUnKofQpKzRKYjpIDOL.LHUGYQzDCATMdiJnEBLQPfLsaErHA(A_4);
	}

	// Token: 0x060003DD RID: 989 RVA: 0x0000444C File Offset: 0x0000264C
	private void FrAUSTMyhkdMWzobHdegbKvjdKrl()
	{
		this.FrAUSTMyhkdMWzobHdegbKvjdKrl(this.OUIFOOXDIXMUHDHoLxEluXmejZWc());
	}

	// Token: 0x060003DE RID: 990 RVA: 0x0001BA84 File Offset: 0x00019C84
	private void FrAUSTMyhkdMWzobHdegbKvjdKrl(IList<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> A_1)
	{
		int num = 0;
		List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> tmpacopRPvzTkyQfhbffOcmnHToI = this.TMPacopRPvzTkyQfhbffOcmnHToI;
		int num2 = this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA;
		this.TMPacopRPvzTkyQfhbffOcmnHToI = new List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd>();
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (A_1[i] != null)
			{
				LCXDCxFRiVYCKpeRaUWLhfWDglzNA lcxdcxFRiVYCKpeRaUWLhfWDglzNA = A_1[i];
				PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd = new PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd(this.egibkHgSBZlHtPvNtzLpfQHgEjTe);
				yulbJLQUfQApSPAucdKksFjkmgCd.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = lcxdcxFRiVYCKpeRaUWLhfWDglzNA;
				yulbJLQUfQApSPAucdKksFjkmgCd.dHeWNIXRKSucVWHohbWBFhiWPCuWA = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.bqtgEgdBrJZwTjmTbLNqxzFWmJNO;
				yulbJLQUfQApSPAucdKksFjkmgCd.lencmqNyuCJYFrMuzyaZnULlFWvf = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.uuauIZaVyjtUOPkuEUasBTziGYSd;
				yulbJLQUfQApSPAucdKksFjkmgCd.BUkVGCVLFWiSjoGtUnQCMNTpOQUm = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.uuauIZaVyjtUOPkuEUasBTziGYSd;
				yulbJLQUfQApSPAucdKksFjkmgCd.EgYaIADtINrLSEdMehMVtUukUZJkA = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.wQTMykWFReONJreBHAmIHdGLhbWZA;
				yulbJLQUfQApSPAucdKksFjkmgCd.dqAAZfnZoPQnUJuWZpjQzprAAANkA = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.ktZXXPvdLDOAToJFoNWkhPbeIqgu;
				yulbJLQUfQApSPAucdKksFjkmgCd.eKPGFOcFPlOtHErqouZhkojiFTgT = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.bZptguBEbEaHKDPNPpQgpjseflTl;
				yulbJLQUfQApSPAucdKksFjkmgCd.vLaaBgaKFLQczokgcihjAkbcGHeaA = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.mDqitlJAISucWInEhPjQZCbJEMooA;
				yulbJLQUfQApSPAucdKksFjkmgCd.CBmhutjnHvvvUjSRESwYPSFtEPZp = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.KnqkGYdZaCqLUoEEpfgLTIZyCvmc;
				yulbJLQUfQApSPAucdKksFjkmgCd.bniZbaELVQduPyLUUMiwkSPtGTcc = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.vZsCFMzIQdCYrzpMHTZFDDnFjjqfA;
				yulbJLQUfQApSPAucdKksFjkmgCd.yWwRPLfZDVNArIcTqOdiSuBCOaqF = lcxdcxFRiVYCKpeRaUWLhfWDglzNA.LivLFXmWygpJjzwKpGYiUVAeaupP;
				yulbJLQUfQApSPAucdKksFjkmgCd.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb = lcxdcxFRiVYCKpeRaUWLhfWDglzNA;
				yulbJLQUfQApSPAucdKksFjkmgCd.fieCUlZBQKvtmHWwvUUyRKYFilMA();
				this.TMPacopRPvzTkyQfhbffOcmnHToI.Add(yulbJLQUfQApSPAucdKksFjkmgCd);
				num++;
			}
		}
		this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA = num;
		this.BJFxYFIqjEFqJZkOrcggRMqjmkTX(num2, num, tmpacopRPvzTkyQfhbffOcmnHToI, this.TMPacopRPvzTkyQfhbffOcmnHToI);
		for (int j = 0; j < num; j++)
		{
			if (this._UpdateControllerInfoEvent != null)
			{
				this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(this.TMPacopRPvzTkyQfhbffOcmnHToI[j]));
			}
		}
		this.CYObuOfhOsefxxeuXgKOSdptNxkF(tmpacopRPvzTkyQfhbffOcmnHToI, this.TMPacopRPvzTkyQfhbffOcmnHToI, false);
		this.CYObuOfhOsefxxeuXgKOSdptNxkF(this.TMPacopRPvzTkyQfhbffOcmnHToI, tmpacopRPvzTkyQfhbffOcmnHToI, true);
	}

	// Token: 0x060003DF RID: 991 RVA: 0x0001BC0C File Offset: 0x00019E0C
	private void iSdEBANbbLcWyvhkMCWudwTDlfqq()
	{
		for (int i = 0; i < this.kXMRqfdmcUEwKxGEJhDHCuYobzdEA; i++)
		{
			PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd = this.TMPacopRPvzTkyQfhbffOcmnHToI[i];
			if (yulbJLQUfQApSPAucdKksFjkmgCd != null)
			{
				yulbJLQUfQApSPAucdKksFjkmgCd.Update();
			}
		}
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x0000445A File Offset: 0x0000265A
	private IList<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> OUIFOOXDIXMUHDHoLxEluXmejZWc()
	{
		return this.lHRdFRBgddUnKofQpKzRKYjpIDOL.GetJoysticks<LCXDCxFRiVYCKpeRaUWLhfWDglzNA>();
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x0001BC40 File Offset: 0x00019E40
	private void BJFxYFIqjEFqJZkOrcggRMqjmkTX(int A_1, int A_2, List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_3, List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_4)
	{
		if (A_2 > 0)
		{
			A_4.Sort(new Comparison<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd>(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd.DeaTGqzDysDKFhSJPGeeeGlzWsNuA));
		}
		if (A_1 > 0 && A_2 > 0)
		{
			this.ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(A_2, A_4, A_1, A_3, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Exact);
			this.ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(A_2, A_4, A_1, A_3, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Approximate);
		}
		this.PmDFFbNAzduYaUAbZrFKQvNaCqgp(A_2, A_4, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Exact);
		this.PmDFFbNAzduYaUAbZrFKQvNaCqgp(A_2, A_4, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Approximate);
		for (int i = 0; i < A_2; i++)
		{
			PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd = A_4[i];
			if (yulbJLQUfQApSPAucdKksFjkmgCd != null && yulbJLQUfQApSPAucdKksFjkmgCd.inputManagerId < 0)
			{
				yulbJLQUfQApSPAucdKksFjkmgCd.inputManagerId = this.cIpYNLYhqlDUiVgzbiDzIsxORFSc(A_4);
				yulbJLQUfQApSPAucdKksFjkmgCd.rewiredId = this.xcTaXXCfLnyJMShHyXhtBSfbRnlq.Invoke();
				this.YhGzsVicSfhNIzvszkSdZVijENzW.komNLSdnoDSAkJNcIZlntxZqTEgc(yulbJLQUfQApSPAucdKksFjkmgCd);
			}
		}
		A_4.Sort(new Comparison<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd>(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd.NeMfAISFcAFgxopxAoPGigsgzkkR));
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x0001BCFC File Offset: 0x00019EFC
	private void aweVsuniXFqzZnEZPqRAsBXQsTTS(List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_1, int A_2, int A_3)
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

	// Token: 0x060003E3 RID: 995 RVA: 0x0001BD48 File Offset: 0x00019F48
	private bool oXLLQYRzBFTwtPGRclprncDTZKBI(List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_1, int A_2)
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

	// Token: 0x060003E4 RID: 996 RVA: 0x0001BD84 File Offset: 0x00019F84
	private int cIpYNLYhqlDUiVgzbiDzIsxORFSc(List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_1)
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

	// Token: 0x060003E5 RID: 997 RVA: 0x0001BDD0 File Offset: 0x00019FD0
	private bool mNUFewIILoEjgRnezKrhuvWTUQurA(List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_1, int A_2)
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

	// Token: 0x060003E6 RID: 998 RVA: 0x0001BE08 File Offset: 0x0001A008
	private void ZJRfSjlAGKUzLuBSiKQCkZEzlvHc(int A_1, List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_2, int A_3, List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_4, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK A_5)
	{
		int num = ((A_5 == PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Exact) ? 2 : 1);
		for (int i = 0; i < A_1; i++)
		{
			PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd = A_2[i];
			if (yulbJLQUfQApSPAucdKksFjkmgCd != null && yulbJLQUfQApSPAucdKksFjkmgCd.inputManagerId < 0)
			{
				for (int j = 0; j < A_3; j++)
				{
					PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd2 = A_4[j];
					if (yulbJLQUfQApSPAucdKksFjkmgCd2 != null && !this.mNUFewIILoEjgRnezKrhuvWTUQurA(A_2, yulbJLQUfQApSPAucdKksFjkmgCd2.rewiredId) && yulbJLQUfQApSPAucdKksFjkmgCd.LrvgZEEhMQoBSdAXkctlUzMpepINb(yulbJLQUfQApSPAucdKksFjkmgCd2) >= num)
					{
						yulbJLQUfQApSPAucdKksFjkmgCd.pMIIUYfsWNathqBSSRPzYKUyZDkk(yulbJLQUfQApSPAucdKksFjkmgCd2);
						this.YhGzsVicSfhNIzvszkSdZVijENzW.komNLSdnoDSAkJNcIZlntxZqTEgc(yulbJLQUfQApSPAucdKksFjkmgCd);
					}
				}
			}
		}
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x0001BE88 File Offset: 0x0001A088
	private void PmDFFbNAzduYaUAbZrFKQvNaCqgp(int A_1, List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_2, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK A_3)
	{
		for (int i = 0; i < A_1; i++)
		{
			PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd = A_2[i];
			if (yulbJLQUfQApSPAucdKksFjkmgCd != null && yulbJLQUfQApSPAucdKksFjkmgCd.inputManagerId < 0)
			{
				PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.YDXqSkdfUhAvHYDbNZumsIwNGFRj ydxqSkdfUhAvHYDbNZumsIwNGFRj = null;
				foreach (PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.YDXqSkdfUhAvHYDbNZumsIwNGFRj ydxqSkdfUhAvHYDbNZumsIwNGFRj2 in this.YhGzsVicSfhNIzvszkSdZVijENzW.rYiCClMHfoydDwNAFkHxSVytTbWC(yulbJLQUfQApSPAucdKksFjkmgCd, A_3))
				{
					if (!this.mNUFewIILoEjgRnezKrhuvWTUQurA(A_2, ydxqSkdfUhAvHYDbNZumsIwNGFRj2.JtAZiexNuNvGtSRbRsrHsBDmWBhy) && ydxqSkdfUhAvHYDbNZumsIwNGFRj2.PfwKbTEpbdxoXszOPVZgLCTFCVVh >= 0)
					{
						ydxqSkdfUhAvHYDbNZumsIwNGFRj = ydxqSkdfUhAvHYDbNZumsIwNGFRj2;
						break;
					}
				}
				if (ydxqSkdfUhAvHYDbNZumsIwNGFRj != null)
				{
					int num = ydxqSkdfUhAvHYDbNZumsIwNGFRj.PfwKbTEpbdxoXszOPVZgLCTFCVVh;
					if (!this.oXLLQYRzBFTwtPGRclprncDTZKBI(A_2, num))
					{
						num = this.cIpYNLYhqlDUiVgzbiDzIsxORFSc(A_2);
						ydxqSkdfUhAvHYDbNZumsIwNGFRj.PfwKbTEpbdxoXszOPVZgLCTFCVVh = num;
					}
					yulbJLQUfQApSPAucdKksFjkmgCd.inputManagerId = num;
					yulbJLQUfQApSPAucdKksFjkmgCd.rewiredId = ydxqSkdfUhAvHYDbNZumsIwNGFRj.JtAZiexNuNvGtSRbRsrHsBDmWBhy;
					this.YhGzsVicSfhNIzvszkSdZVijENzW.komNLSdnoDSAkJNcIZlntxZqTEgc(yulbJLQUfQApSPAucdKksFjkmgCd);
				}
			}
		}
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x0001BF6C File Offset: 0x0001A16C
	private void dUVNpcJbobDqzHlyXMrLwoSgKgZxA()
	{
		this.lHRdFRBgddUnKofQpKzRKYjpIDOL.hBckdbOauxfIqKzVEyrCQIcfianw();
		IList<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> list = this.OUIFOOXDIXMUHDHoLxEluXmejZWc();
		if (this.ocLYVpcTbvDiTKYhwsGHPmxJaHai(list))
		{
			this.FrAUSTMyhkdMWzobHdegbKvjdKrl(list);
		}
		this.GnUbtusobQcueMjFbejZaeghmJuq = false;
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x0001BFA4 File Offset: 0x0001A1A4
	private bool ocLYVpcTbvDiTKYhwsGHPmxJaHai(IList<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> A_1)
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
			if (this.TMPacopRPvzTkyQfhbffOcmnHToI[j] != null && !this.OdcWVXOgGzrJFmlLSaLtVrCWwuij(A_1, this.TMPacopRPvzTkyQfhbffOcmnHToI[j].dHeWNIXRKSucVWHohbWBFhiWPCuWA))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x0001C028 File Offset: 0x0001A228
	private bool hrkEdmEgeLpglGLqjHWDLKmupsVv(Guid A_1)
	{
		int count = this.TMPacopRPvzTkyQfhbffOcmnHToI.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.TMPacopRPvzTkyQfhbffOcmnHToI[i] != null && this.TMPacopRPvzTkyQfhbffOcmnHToI[i].dHeWNIXRKSucVWHohbWBFhiWPCuWA == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x0001C078 File Offset: 0x0001A278
	private bool OdcWVXOgGzrJFmlLSaLtVrCWwuij(IList<LCXDCxFRiVYCKpeRaUWLhfWDglzNA> A_1, Guid A_2)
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

	// Token: 0x060003EC RID: 1004 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
	private void CYObuOfhOsefxxeuXgKOSdptNxkF(List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_1, List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> A_2, bool A_3)
	{
		if (A_1 == null)
		{
			return;
		}
		int num = ((A_1 != null) ? A_1.Count : 0);
		int num2 = ((A_2 != null) ? A_2.Count : 0);
		for (int i = 0; i < num; i++)
		{
			PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd = A_1[i];
			if (yulbJLQUfQApSPAucdKksFjkmgCd != null)
			{
				bool flag = false;
				if (A_2 != null)
				{
					for (int j = 0; j < num2; j++)
					{
						PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd yulbJLQUfQApSPAucdKksFjkmgCd2 = A_2[j];
						if (yulbJLQUfQApSPAucdKksFjkmgCd2 != null && yulbJLQUfQApSPAucdKksFjkmgCd.dHeWNIXRKSucVWHohbWBFhiWPCuWA == yulbJLQUfQApSPAucdKksFjkmgCd2.dHeWNIXRKSucVWHohbWBFhiWPCuWA)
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

	// Token: 0x060003ED RID: 1005 RVA: 0x00004467 File Offset: 0x00002667
	private void qTgfqstOHykmuAJBmjBHyLnSiaaEA(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1, bool A_2)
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

	// Token: 0x040004E0 RID: 1248
	private const bool kNIjfmGvmswfkWdEdwQlmPdmouSQ = true;

	// Token: 0x040004E1 RID: 1249
	private NraWIwQtOVqWPnRlxuiTWdvyfwnc lHRdFRBgddUnKofQpKzRKYjpIDOL;

	// Token: 0x040004E2 RID: 1250
	private List<PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd> TMPacopRPvzTkyQfhbffOcmnHToI;

	// Token: 0x040004E3 RID: 1251
	private int kXMRqfdmcUEwKxGEJhDHCuYobzdEA;

	// Token: 0x040004E4 RID: 1252
	private PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA YhGzsVicSfhNIzvszkSdZVijENzW;

	// Token: 0x040004E5 RID: 1253
	private bool GnUbtusobQcueMjFbejZaeghmJuq;

	// Token: 0x040004E6 RID: 1254
	private ConfigVars XoKiUyOJrYMrSRlwqdtsqzfETmmv;

	// Token: 0x040004E7 RID: 1255
	private Action<int, ControllerDataUpdater> BEygXQBvOAjKWDVvJHFwhTPApeGv;

	// Token: 0x040004E8 RID: 1256
	private PlatformInputManager TnWAvlkrAgGUuQqXdFQMVnshCFLhA;

	// Token: 0x040004E9 RID: 1257
	private readonly Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

	// Token: 0x040004EA RID: 1258
	private readonly Func<int> xcTaXXCfLnyJMShHyXhtBSfbRnlq;

	// Token: 0x040004EB RID: 1259
	private Func<PidVid, bool> mGTtCKfbVLKPwzPxBemfCmGBXofh;

	// Token: 0x02000069 RID: 105
	private class yulbJLQUfQApSPAucdKksFjkmgCd : IInputManagerJoystick, IInputManagerJoystickPublic, IDisposable
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000449F File Offset: 0x0000269F
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x000044A7 File Offset: 0x000026A7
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000044B0 File Offset: 0x000026B0
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000044B8 File Offset: 0x000026B8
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000044C1 File Offset: 0x000026C1
		[CustomObfuscation(rename = false)]
		public string name
		{
			get
			{
				if (!(this.AkLADYodXJnJGGPNhOSasrseqMjB != "Unknown Controller"))
				{
					return this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
				}
				return this.AkLADYodXJnJGGPNhOSasrseqMjB;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001C14C File Offset: 0x0001A34C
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00002AC4 File Offset: 0x00000CC4
		[CustomObfuscation(rename = false)]
		public int unityId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x000044E2 File Offset: 0x000026E2
		[CustomObfuscation(rename = false)]
		public Guid instanceGuid
		{
			get
			{
				return this.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000044EA File Offset: 0x000026EA
		[CustomObfuscation(rename = false)]
		public Guid persistentGuid
		{
			get
			{
				if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb == null)
				{
					return Guid.Empty;
				}
				return this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.uDCasyeeWrweTewivrXkOVnmxneM;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00004505 File Offset: 0x00002705
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0000450D File Offset: 0x0000270D
		[CustomObfuscation(rename = false)]
		public Controller.Extension extension { get; set; }

		// Token: 0x060003F9 RID: 1017 RVA: 0x00004516 File Offset: 0x00002716
		[CustomObfuscation(rename = false)]
		public void SetVibration(float amount, int motorIndex)
		{
			if (!this.bniZbaELVQduPyLUUMiwkSPtGTcc)
			{
				return;
			}
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.SetVibration(motorIndex, amount, false);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000452F File Offset: 0x0000272F
		[CustomObfuscation(rename = false)]
		public void StopVibration()
		{
			if (!this.bniZbaELVQduPyLUUMiwkSPtGTcc)
			{
				return;
			}
			this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.StopVibration();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00004545 File Offset: 0x00002745
		public yulbJLQUfQApSPAucdKksFjkmgCd(Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_1)
		{
			this.egibkHgSBZlHtPvNtzLpfQHgEjTe = A_1;
			this.ZEbHYxeYaqDBCLJkXFRWHXPQqujM = -1;
			this.WMKCnXERvzDnEvOcgjagIFpCogBW = -1;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001C178 File Offset: 0x0001A378
		public void fieCUlZBQKvtmHWwvUUyRKYFilMA()
		{
			this.DmlvSedybaMfEvHfhDtNeQAqAEPGb = MiscTools.CreateGuidHashSHA1(this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm + this.EgYaIADtINrLSEdMehMVtUukUZJkA.ToProductGuid().ToString());
			this.tpebtbBxFLdcINgrNNuqButCThFL = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			this.ykztSRapGmpeVgLamZAuBXKRdFCT = this.vLaaBgaKFLQczokgcihjAkbcGHeaA + this.CBmhutjnHvvvUjSRESwYPSFtEPZp * 8;
			this.GOFgEzQGyWTfRFJLutEjeqRbSBXk();
			this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.hardwareMapIdentifier.guid;
			this.AkLADYodXJnJGGPNhOSasrseqMjB = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.controllerName;
			this.xRXanawxgBfxcpWcTGUgoEqgkUbA = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB == Guid.Empty;
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv = new float[this.tpebtbBxFLdcINgrNNuqButCThFL];
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL = new float[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			this.tDvOsHBLgruzPCsYBusePXvJeHlp = new bool[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			if (this.ykztSRapGmpeVgLamZAuBXKRdFCT > 0)
			{
				HardwareJoystickMap.Platform_WindowsWGI_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_WindowsWGI_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
				if (buttons_orig != null)
				{
					for (int i = 0; i < buttons_orig.Length; i++)
					{
						this.tDvOsHBLgruzPCsYBusePXvJeHlp[i] = buttons_orig[i].buttonInfo.isPressureSensitive;
					}
				}
			}
			this.Update();
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001C29C File Offset: 0x0001A49C
		public void pMIIUYfsWNathqBSSRPzYKUyZDkk(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1)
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

		// Token: 0x060003FE RID: 1022 RVA: 0x00004562 File Offset: 0x00002762
		[CustomObfuscation(rename = false)]
		public void Update()
		{
			this.FYQGHQTzShsfzcxmrQDHTatNLkCA();
			this.kPgCAIisZCleKjytYcMeUvQgXrdL();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001C364 File Offset: 0x0001A564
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

		// Token: 0x06000400 RID: 1024 RVA: 0x0001C418 File Offset: 0x0001A618
		public int LrvgZEEhMQoBSdAXkctlUzMpepINb(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1)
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
			if (A_1.dHeWNIXRKSucVWHohbWBFhiWPCuWA == this.dHeWNIXRKSucVWHohbWBFhiWPCuWA)
			{
				return 2;
			}
			if (A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb == this.DmlvSedybaMfEvHfhDtNeQAqAEPGb)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001C490 File Offset: 0x0001A690
		private BridgedControllerHWInfo AlOBaihKsgEooBEKIMoHBerMcLbiA()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedControllerHWInfo);
			return bridgedControllerHWInfo;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001C4AC File Offset: 0x0001A6AC
		[CustomObfuscation(rename = false)]
		public BridgedController ToBridgedController()
		{
			BridgedController bridgedController = new BridgedController();
			this.vIewZzrcPREcvengqHwdEUJoPygr(bridgedController);
			return bridgedController;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00004570 File Offset: 0x00002770
		[CustomObfuscation(rename = false)]
		public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
		{
			return new ControllerDisconnectedEventArgs(this.WMKCnXERvzDnEvOcgjagIFpCogBW);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001C4C8 File Offset: 0x0001A6C8
		private void FYQGHQTzShsfzcxmrQDHTatNLkCA()
		{
			if (this.tpebtbBxFLdcINgrNNuqButCThFL <= 0)
			{
				return;
			}
			HardwareJoystickMap.Platform_WindowsWGI_Base.Axis[] axes_orig = ((HardwareJoystickMap.Platform_WindowsWGI_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Axes_orig;
			if (axes_orig == null)
			{
				return;
			}
			for (int i = 0; i < axes_orig.Length; i++)
			{
				this.WNOGLtbkvpNVldoVJmaVqwJtxyhtB(axes_orig[i], i);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001C514 File Offset: 0x0001A714
		private void kPgCAIisZCleKjytYcMeUvQgXrdL()
		{
			if (this.ykztSRapGmpeVgLamZAuBXKRdFCT <= 0)
			{
				return;
			}
			HardwareJoystickMap.Platform_WindowsWGI_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_WindowsWGI_Base)this.QiNygOJBEjbBXxznTpjUYtxFsOQg.map).Buttons_orig;
			if (buttons_orig == null)
			{
				return;
			}
			for (int i = 0; i < buttons_orig.Length; i++)
			{
				this.QALJPEjAgGHkIANhTsObisGUXEfqA(buttons_orig[i], i);
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001C560 File Offset: 0x0001A760
		private void WNOGLtbkvpNVldoVJmaVqwJtxyhtB(HardwareJoystickMap.Platform_WindowsWGI_Base.Axis A_1, int A_2)
		{
			if (A_2 >= this.tpebtbBxFLdcINgrNNuqButCThFL)
			{
				throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
			}
			this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[A_2] = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.AVYDYKpOclvlYpRHMUhMqUPLvHBv[A_2] != 0f)
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001C5B0 File Offset: 0x0001A7B0
		private void QALJPEjAgGHkIANhTsObisGUXEfqA(HardwareJoystickMap.Platform_WindowsWGI_Base.Button A_1, int A_2)
		{
			if (A_2 >= this.ykztSRapGmpeVgLamZAuBXKRdFCT)
			{
				throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
			}
			this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] = this.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1);
			if (!this.ILBfBmhpjbWbHVkbDhreDSFmGHJd && this.oJiNpnWIKkgvVZbYcgkQpfhdCdVL[A_2] != 0f)
			{
				this.ILBfBmhpjbWbHVkbDhreDSFmGHJd = true;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0001C600 File Offset: 0x0001A800
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(HardwareJoystickMap.Platform_WindowsWGI_Base.Axis A_1)
		{
			if (A_1.sourceType == 1)
			{
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis < 0)
				{
					return 0f;
				}
				return this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(sourceAxis);
			}
			else if (A_1.sourceType == 0)
			{
				int sourceButton = A_1.sourceButton;
				if (sourceButton < 0 || sourceButton >= this.vLaaBgaKFLQczokgcihjAkbcGHeaA || sourceButton >= 256)
				{
					return 0f;
				}
				if (!this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.lgCFpiFitAfPcatEBYUAIngRrzckA(sourceButton))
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
				int num2 = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat);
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

		// Token: 0x06000409 RID: 1033 RVA: 0x0000457D File Offset: 0x0000277D
		private float RkDdVVtLxlrNafQFvKiRYwsfJzfO(int A_1)
		{
			if (A_1 < 0 || A_1 >= this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.bZptguBEbEaHKDPNPpQgpjseflTl)
			{
				return 0f;
			}
			return this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.RkDdVVtLxlrNafQFvKiRYwsfJzfO(A_1);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001C760 File Offset: 0x0001A960
		private float lgCFpiFitAfPcatEBYUAIngRrzckA(HardwareJoystickMap.Platform_WindowsWGI_Base.Button A_1)
		{
			if (A_1.sourceType == 0)
			{
				if (A_1.ignoreIfButtonsActive)
				{
					for (int i = 0; i < A_1.ignoreIfButtonsActiveButtons.Length; i++)
					{
						if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1.ignoreIfButtonsActiveButtons[i]))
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
						if (!this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.lgCFpiFitAfPcatEBYUAIngRrzckA(A_1.requiredButtons[j]))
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
					if (!this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.lgCFpiFitAfPcatEBYUAIngRrzckA(sourceButton))
					{
						return 0f;
					}
					return 1f;
				}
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
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 0, A_1.sourceHatType);
						case HatDirection.Right:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 2, A_1.sourceHatType);
						case HatDirection.Down:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 4, A_1.sourceHatType);
						case HatDirection.Left:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 6, A_1.sourceHatType);
						case HatDirection.UpRight:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 1, A_1.sourceHatType);
						case HatDirection.DownRight:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 3, A_1.sourceHatType);
						case HatDirection.DownLeft:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 5, A_1.sourceHatType);
						case HatDirection.UpLeft:
							return this.rJLgZkZRcQEsRHXDuaPLCbRJszxHc(this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.GBbDFYFcqIpwtWtpnmhpFCibeenKB(sourceHat), 7, A_1.sourceHatType);
						}
					}
					return 0f;
				}
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis < 0)
				{
					return 0f;
				}
				float num = this.RkDdVVtLxlrNafQFvKiRYwsfJzfO(sourceAxis);
				float num2 = MathTools.Abs(num);
				if (num2 <= A_1.axisDeadZone)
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
				return num2;
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0001C9DC File Offset: 0x0001ABDC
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

		// Token: 0x0600040C RID: 1036 RVA: 0x00011788 File Offset: 0x0000F988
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

		// Token: 0x0600040D RID: 1037 RVA: 0x0001CA6C File Offset: 0x0001AC6C
		private void GOFgEzQGyWTfRFJLutEjeqRbSBXk()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = this.AlOBaihKsgEooBEKIMoHBerMcLbiA();
			this.QiNygOJBEjbBXxznTpjUYtxFsOQg = this.egibkHgSBZlHtPvNtzLpfQHgEjTe.Invoke(bridgedControllerHWInfo);
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg == null || this.QiNygOJBEjbBXxznTpjUYtxFsOQg.hardwareMapIdentifier.guid == Guid.Empty)
			{
				if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.PEnHZqtRPPjyndPkmkVlggMCyVcyb)
				{
					bridgedControllerHWInfo.hw_pidVid = new PidVid(4607, 10462);
					bridgedControllerHWInfo.hw_productId = (int)bridgedControllerHWInfo.hw_pidVid.productId;
					bridgedControllerHWInfo.hw_vendorId = (int)bridgedControllerHWInfo.hw_pidVid.vendorId;
					this.QiNygOJBEjbBXxznTpjUYtxFsOQg = this.egibkHgSBZlHtPvNtzLpfQHgEjTe.Invoke(bridgedControllerHWInfo);
				}
				if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg == null || this.QiNygOJBEjbBXxznTpjUYtxFsOQg.hardwareMapIdentifier.guid == Guid.Empty)
				{
					bridgedControllerHWInfo.hw_pidVid = new PidVid(736, 1118);
					bridgedControllerHWInfo.hw_productId = (int)bridgedControllerHWInfo.hw_pidVid.productId;
					bridgedControllerHWInfo.hw_vendorId = (int)bridgedControllerHWInfo.hw_pidVid.vendorId;
					bridgedControllerHWInfo.definitionMatchTag = string.Empty;
					this.QiNygOJBEjbBXxznTpjUYtxFsOQg = this.egibkHgSBZlHtPvNtzLpfQHgEjTe.Invoke(bridgedControllerHWInfo);
				}
			}
			if (this.QiNygOJBEjbBXxznTpjUYtxFsOQg == null)
			{
				Logger.LogError("Default hardware map not found!");
				return;
			}
			this.tpebtbBxFLdcINgrNNuqButCThFL = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.axisCount;
			this.ykztSRapGmpeVgLamZAuBXKRdFCT = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.buttonCount;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001CBBC File Offset: 0x0001ADBC
		private string SUOZwOAUJQkaEboBHElDHgeTDUrZ()
		{
			return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}{4}", new object[]
			{
				ReInput.currentPlatform.ToString(),
				InputSource.WindowsGamingInput,
				this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.HOIhUzTSAxzHWIqZfuPFGGKVJvWj,
				this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm,
				this.EgYaIADtINrLSEdMehMVtUukUZJkA.ToString()
			}));
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0001CC30 File Offset: 0x0001AE30
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedControllerHWInfo A_1)
		{
			A_1.inputManagerSource = InputSource.WindowsGamingInput;
			A_1.inputSource = this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.huxsjaSBfGNmgwDxfAXUgwSOGEkEA;
			A_1.deviceType = (ControlDeviceType)this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.HOIhUzTSAxzHWIqZfuPFGGKVJvWj;
			A_1.hardwareIdentifier = this.SUOZwOAUJQkaEboBHElDHgeTDUrZ();
			A_1.hardwareAxisCount = this.eKPGFOcFPlOtHErqouZhkojiFTgT;
			A_1.hardwareButtonCount = this.vLaaBgaKFLQczokgcihjAkbcGHeaA;
			A_1.hardwareHatCount = this.CBmhutjnHvvvUjSRESwYPSFtEPZp;
			if (this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.PEnHZqtRPPjyndPkmkVlggMCyVcyb)
			{
				A_1.definitionMatchTag = "[STEAMCONFIGURED]";
			}
			A_1.hw_productName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.hw_deviceGuid = this.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
			A_1.hw_productId = (int)this.EgYaIADtINrLSEdMehMVtUukUZJkA.productId;
			A_1.hw_vendorId = (int)this.EgYaIADtINrLSEdMehMVtUukUZJkA.vendorId;
			A_1.hw_pidVid = this.EgYaIADtINrLSEdMehMVtUukUZJkA;
			A_1.hw_isBluetoothDevice = false;
			A_1.hw_bluetoothDeviceName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.hw_supportsVibration = this.bniZbaELVQduPyLUUMiwkSPtGTcc;
			A_1.hw_localVibrationMotorCount = this.yWwRPLfZDVNArIcTqOdiSuBCOaqF;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001CD20 File Offset: 0x0001AF20
		private void vIewZzrcPREcvengqHwdEUJoPygr(BridgedController A_1)
		{
			this.vIewZzrcPREcvengqHwdEUJoPygr(A_1);
			A_1.sourceJoystick = this;
			A_1.gameHardwareMap = this.QiNygOJBEjbBXxznTpjUYtxFsOQg.ToGameHardwareControllerMap();
			A_1.instanceName = this.lencmqNyuCJYFrMuzyaZnULlFWvf;
			A_1.productName = this.BUkVGCVLFWiSjoGtUnQCMNTpOQUm;
			A_1.axisCount = this.tpebtbBxFLdcINgrNNuqButCThFL;
			A_1.buttonCount = this.ykztSRapGmpeVgLamZAuBXKRdFCT;
			A_1.isButtonPressureSensitive = new bool[this.ykztSRapGmpeVgLamZAuBXKRdFCT];
			Array.Copy(this.tDvOsHBLgruzPCsYBusePXvJeHlp, A_1.isButtonPressureSensitive, this.ykztSRapGmpeVgLamZAuBXKRdFCT);
			A_1.unknownControllerHats = this.QtOQRKBKaFXnkHAkfNgIMAbwKKGi();
			A_1.controllerTypeGuid = this.YMNDyCEsDGiNVaBSKkbCILSlwmRiB;
			A_1.controllerExtension = this.extension;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001CDC8 File Offset: 0x0001AFC8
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

		// Token: 0x06000412 RID: 1042 RVA: 0x0001CE14 File Offset: 0x0001B014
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

		// Token: 0x06000413 RID: 1043 RVA: 0x000045A3 File Offset: 0x000027A3
		public void Dispose()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001CE8C File Offset: 0x0001B08C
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

		// Token: 0x06000415 RID: 1045 RVA: 0x000045B2 File Offset: 0x000027B2
		protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			if (A_1 && this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb != null)
			{
				this.GYKIuQTjKNfHXEPpHFSFfXSEdPrdb.Dispose();
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000045DA File Offset: 0x000027DA
		public static int NeMfAISFcAFgxopxAoPGigsgzkkR(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_0, PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1)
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

		// Token: 0x06000417 RID: 1047 RVA: 0x000045FD File Offset: 0x000027FD
		public static int DeaTGqzDysDKFhSJPGeeeGlzWsNuA(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_0, PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1)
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

		// Token: 0x040004EC RID: 1260
		private int WMKCnXERvzDnEvOcgjagIFpCogBW;

		// Token: 0x040004ED RID: 1261
		private int ZEbHYxeYaqDBCLJkXFRWHXPQqujM;

		// Token: 0x040004EE RID: 1262
		public Guid YMNDyCEsDGiNVaBSKkbCILSlwmRiB;

		// Token: 0x040004EF RID: 1263
		public string AkLADYodXJnJGGPNhOSasrseqMjB;

		// Token: 0x040004F0 RID: 1264
		public LCXDCxFRiVYCKpeRaUWLhfWDglzNA GYKIuQTjKNfHXEPpHFSFfXSEdPrdb;

		// Token: 0x040004F1 RID: 1265
		public string lencmqNyuCJYFrMuzyaZnULlFWvf;

		// Token: 0x040004F2 RID: 1266
		public string BUkVGCVLFWiSjoGtUnQCMNTpOQUm;

		// Token: 0x040004F3 RID: 1267
		public Guid dHeWNIXRKSucVWHohbWBFhiWPCuWA;

		// Token: 0x040004F4 RID: 1268
		public PidVid EgYaIADtINrLSEdMehMVtUukUZJkA;

		// Token: 0x040004F5 RID: 1269
		public Guid DmlvSedybaMfEvHfhDtNeQAqAEPGb;

		// Token: 0x040004F6 RID: 1270
		public int dqAAZfnZoPQnUJuWZpjQzprAAANkA;

		// Token: 0x040004F7 RID: 1271
		public int tpebtbBxFLdcINgrNNuqButCThFL;

		// Token: 0x040004F8 RID: 1272
		public int ykztSRapGmpeVgLamZAuBXKRdFCT;

		// Token: 0x040004F9 RID: 1273
		public int eKPGFOcFPlOtHErqouZhkojiFTgT;

		// Token: 0x040004FA RID: 1274
		public int vLaaBgaKFLQczokgcihjAkbcGHeaA;

		// Token: 0x040004FB RID: 1275
		public int CBmhutjnHvvvUjSRESwYPSFtEPZp;

		// Token: 0x040004FC RID: 1276
		public bool bniZbaELVQduPyLUUMiwkSPtGTcc;

		// Token: 0x040004FD RID: 1277
		public int yWwRPLfZDVNArIcTqOdiSuBCOaqF;

		// Token: 0x040004FE RID: 1278
		private float[] AVYDYKpOclvlYpRHMUhMqUPLvHBv;

		// Token: 0x040004FF RID: 1279
		private float[] oJiNpnWIKkgvVZbYcgkQpfhdCdVL;

		// Token: 0x04000500 RID: 1280
		private bool[] tDvOsHBLgruzPCsYBusePXvJeHlp;

		// Token: 0x04000501 RID: 1281
		private HardwareJoystickMap_InputManager QiNygOJBEjbBXxznTpjUYtxFsOQg;

		// Token: 0x04000502 RID: 1282
		private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> egibkHgSBZlHtPvNtzLpfQHgEjTe;

		// Token: 0x04000503 RID: 1283
		private bool xRXanawxgBfxcpWcTGUgoEqgkUbA;

		// Token: 0x04000504 RID: 1284
		private bool ILBfBmhpjbWbHVkbDhreDSFmGHJd;

		// Token: 0x04000505 RID: 1285
		[CompilerGenerated]
		private Controller.Extension ZIxesxaqOtXDUqrUkbjPgvQYeWKh;

		// Token: 0x04000506 RID: 1286
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
	}

	// Token: 0x0200006A RID: 106
	private class GNhOeQHMiDIZckklbFWRcfQQnrEUA
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x00004620 File Offset: 0x00002820
		public GNhOeQHMiDIZckklbFWRcfQQnrEUA()
		{
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv = new List<PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.YDXqSkdfUhAvHYDbNZumsIwNGFRj>();
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001CEBC File Offset: 0x0001B0BC
		public void komNLSdnoDSAkJNcIZlntxZqTEgc(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			int count = this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].LrvgZEEhMQoBSdAXkctlUzMpepINb(A_1, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Exact))
				{
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PFyanYtrzgcmMLattEZlanmVpfPkA = A_1.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].DmlvSedybaMfEvHfhDtNeQAqAEPGb = A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].PfwKbTEpbdxoXszOPVZgLCTFCVVh = A_1.inputManagerId;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].eKPGFOcFPlOtHErqouZhkojiFTgT = A_1.eKPGFOcFPlOtHErqouZhkojiFTgT;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].vLaaBgaKFLQczokgcihjAkbcGHeaA = A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].CBmhutjnHvvvUjSRESwYPSFtEPZp = A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].ykztSRapGmpeVgLamZAuBXKRdFCT = A_1.ykztSRapGmpeVgLamZAuBXKRdFCT;
					this.iUogYRKpfbnGgyfEvrbFxOXCXmrv[i].tpebtbBxFLdcINgrNNuqButCThFL = A_1.tpebtbBxFLdcINgrNNuqButCThFL;
					this.WwkYxkTekmJaVXuOVZaEjAzSzAom(A_1.rewiredId, A_1.dHeWNIXRKSucVWHohbWBFhiWPCuWA, i);
					return;
				}
			}
			this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Add(new PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.YDXqSkdfUhAvHYDbNZumsIwNGFRj
			{
				JtAZiexNuNvGtSRbRsrHsBDmWBhy = A_1.rewiredId,
				PFyanYtrzgcmMLattEZlanmVpfPkA = A_1.dHeWNIXRKSucVWHohbWBFhiWPCuWA,
				DmlvSedybaMfEvHfhDtNeQAqAEPGb = A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb,
				PfwKbTEpbdxoXszOPVZgLCTFCVVh = A_1.inputManagerId,
				eKPGFOcFPlOtHErqouZhkojiFTgT = A_1.eKPGFOcFPlOtHErqouZhkojiFTgT,
				vLaaBgaKFLQczokgcihjAkbcGHeaA = A_1.vLaaBgaKFLQczokgcihjAkbcGHeaA,
				CBmhutjnHvvvUjSRESwYPSFtEPZp = A_1.CBmhutjnHvvvUjSRESwYPSFtEPZp,
				ykztSRapGmpeVgLamZAuBXKRdFCT = A_1.ykztSRapGmpeVgLamZAuBXKRdFCT,
				tpebtbBxFLdcINgrNNuqButCThFL = A_1.tpebtbBxFLdcINgrNNuqButCThFL
			});
			this.WwkYxkTekmJaVXuOVZaEjAzSzAom(A_1.rewiredId, A_1.dHeWNIXRKSucVWHohbWBFhiWPCuWA, this.iUogYRKpfbnGgyfEvrbFxOXCXmrv.Count - 1);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001D084 File Offset: 0x0001B284
		public bool XKnrPQKtiXdQfPVUskkaQSSbLMZC(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK A_2)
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

		// Token: 0x0600041B RID: 1051 RVA: 0x00004633 File Offset: 0x00002833
		public IEnumerable<PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.YDXqSkdfUhAvHYDbNZumsIwNGFRj> rYiCClMHfoydDwNAFkHxSVytTbWC(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK A_2)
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

		// Token: 0x0600041C RID: 1052 RVA: 0x0001D0C4 File Offset: 0x0001B2C4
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

		// Token: 0x04000507 RID: 1287
		private List<PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.YDXqSkdfUhAvHYDbNZumsIwNGFRj> iUogYRKpfbnGgyfEvrbFxOXCXmrv;

		// Token: 0x0200006B RID: 107
		public enum pXurXUWYxjYxSNUaNBKGrIGecDCK
		{
			// Token: 0x04000509 RID: 1289
			Exact,
			// Token: 0x0400050A RID: 1290
			Approximate
		}

		// Token: 0x0200006C RID: 108
		public class YDXqSkdfUhAvHYDbNZumsIwNGFRj
		{
			// Token: 0x0600041D RID: 1053 RVA: 0x0001D128 File Offset: 0x0001B328
			public bool LrvgZEEhMQoBSdAXkctlUzMpepINb(PiAjliylFKbtfJGjqPfyOLLGVewZ.yulbJLQUfQApSPAucdKksFjkmgCd A_1, PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK A_2)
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
				if (A_1.rewiredId == this.JtAZiexNuNvGtSRbRsrHsBDmWBhy)
				{
					return true;
				}
				if (A_2 == PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Exact)
				{
					return this.PFyanYtrzgcmMLattEZlanmVpfPkA == A_1.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
				}
				if (A_2 == PiAjliylFKbtfJGjqPfyOLLGVewZ.GNhOeQHMiDIZckklbFWRcfQQnrEUA.pXurXUWYxjYxSNUaNBKGrIGecDCK.Approximate)
				{
					return this.DmlvSedybaMfEvHfhDtNeQAqAEPGb == A_1.DmlvSedybaMfEvHfhDtNeQAqAEPGb;
				}
				throw new NotImplementedException();
			}

			// Token: 0x0400050B RID: 1291
			public int JtAZiexNuNvGtSRbRsrHsBDmWBhy;

			// Token: 0x0400050C RID: 1292
			public Guid PFyanYtrzgcmMLattEZlanmVpfPkA;

			// Token: 0x0400050D RID: 1293
			public Guid DmlvSedybaMfEvHfhDtNeQAqAEPGb;

			// Token: 0x0400050E RID: 1294
			public int PfwKbTEpbdxoXszOPVZgLCTFCVVh;

			// Token: 0x0400050F RID: 1295
			public int eKPGFOcFPlOtHErqouZhkojiFTgT;

			// Token: 0x04000510 RID: 1296
			public int vLaaBgaKFLQczokgcihjAkbcGHeaA;

			// Token: 0x04000511 RID: 1297
			public int CBmhutjnHvvvUjSRESwYPSFtEPZp;

			// Token: 0x04000512 RID: 1298
			public int ykztSRapGmpeVgLamZAuBXKRdFCT;

			// Token: 0x04000513 RID: 1299
			public int tpebtbBxFLdcINgrNNuqButCThFL;
		}
	}
}
