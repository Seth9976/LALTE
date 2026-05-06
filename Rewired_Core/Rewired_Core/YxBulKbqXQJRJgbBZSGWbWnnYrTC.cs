using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Rewired;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

// Token: 0x020000FE RID: 254
internal class YxBulKbqXQJRJgbBZSGWbWnnYrTC : PlatformInputManager
{
	// Token: 0x060008E5 RID: 2277 RVA: 0x0004D9AC File Offset: 0x0004BBAC
	public YxBulKbqXQJRJgbBZSGWbWnnYrTC(UpdateLoopSetting A_1)
	{
		this.cXEkpRTOpvcdAAiKYFUsbsMRCNJk = this;
		this.gqJZvmdgBdEnYUNPeZdPZYfGLmqv = new UnityUnifiedKeyboardSource();
		this.GwLiDfSQiligxoCAGWWuizRTyzaD = new UnityUnifiedMouseSource();
		using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
		{
			List<UpdateLoopType> list = tlist.list;
			EnumConverter.ToUpdateLoopTypes(A_1, list);
			int num = 0;
			if (num < list.Count)
			{
				this.xSyWNOAjtCZsWZxJuOXEZCUHJWFO = list[num];
			}
		}
		this.oHpFBUiSVIUjBSusmILldZtiAphYA = new string[0];
		this.gLewQicHKRzcwLVguIMGNytgzUOL = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00018525 File Offset: 0x00016725
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			return this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x060008E7 RID: 2279 RVA: 0x0001852D File Offset: 0x0001672D
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this.cXEkpRTOpvcdAAiKYFUsbsMRCNJk;
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0001534B File Offset: 0x0001354B
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return null;
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0001756E File Offset: 0x0001576E
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			return InputSource.Fallback;
		}
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x0004DA4C File Offset: 0x0004BC4C
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		if (UnityTools.isAndroidPlatform && UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS != null)
		{
			UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS.DeviceChangedEvent += new Action(this.qNrduDdGEabDAWwtLPmwmweTkbLjA);
		}
		this.RjKNrPzxCrKThbOvoeWzAgWgnjeoA = new TimerAbs(1.0);
		this.fBGufrXFKkbPovkbWTiJhyOVUpxJ = new YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS();
		this.eEQZFvdEwxCDgpPhghaIdNFXpejWA();
		this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		this.RjKNrPzxCrKThbOvoeWzAgWgnjeoA.Start();
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x00018535 File Offset: 0x00016735
	[CustomObfuscation(rename = false)]
	public override void Update(UpdateLoopType updateLoop)
	{
		this.HIKEzoEdGpNEQfkipkxcWkjdmhcN = updateLoop;
		this.kWYQyLgNGfaWRQCCYpKOTqMHzlud();
		if (this.bbMcCABNdPULEUjKOCipSBSTBOyAA)
		{
			this.eYlvPYGBBYzYcJyRJGhkgMayBFux();
		}
		this.TMxNiWkzBSieGplKtHKuLlHryDuE(updateLoop);
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x0004DAB4 File Offset: 0x0004BCB4
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		if (UnityTools.isAndroidPlatform && UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS != null)
		{
			UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS.DeviceChangedEvent -= new Action(this.qNrduDdGEabDAWwtLPmwmweTkbLjA);
		}
		(this.gqJZvmdgBdEnYUNPeZdPZYfGLmqv as IDisposable).Dispose();
		(this.GwLiDfSQiligxoCAGWWuizRTyzaD as IDisposable).Dispose();
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x00018559 File Offset: 0x00016759
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.gLewQicHKRzcwLVguIMGNytgzUOL;
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x0004DB08 File Offset: 0x0004BD08
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int assignedControllerId, ControllerDataUpdater data)
	{
		for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].inputManagerId == assignedControllerId)
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].FillData(data);
				return;
			}
		}
		Logger.LogError("Invalid joystick Id " + assignedControllerId.ToString() + "!");
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x00018561 File Offset: 0x00016761
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
		this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		if (this._SystemDeviceConnectedEvent != null)
		{
			this._SystemDeviceConnectedEvent.Invoke();
		}
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0001857D File Offset: 0x0001677D
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
		this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		if (this._SystemDeviceDisconnectedEvent != null)
		{
			this._SystemDeviceDisconnectedEvent.Invoke();
		}
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x00018599 File Offset: 0x00016799
	private void qNrduDdGEabDAWwtLPmwmweTkbLjA()
	{
		this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		this.pmtaKsuEVgfnsiRupPFKWKhFiANab = true;
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0004DB68 File Offset: 0x0004BD68
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
		for (int i = 0; i < this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count; i++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].unityId == unityJoystickId)
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].cMgGcvQsNeTopbrErKqlrQcJTqdm();
			}
		}
		for (int j = 0; j < this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count; j++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j].rewiredId == joystickId)
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j].TXbyHqUPGeRTynbmYmFqqWyEasOj(unityJoystickId);
				return;
			}
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x000185A9 File Offset: 0x000167A9
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		return this.GwLiDfSQiligxoCAGWWuizRTyzaD;
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x000185B1 File Offset: 0x000167B1
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		return this.gqJZvmdgBdEnYUNPeZdPZYfGLmqv;
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x000185B9 File Offset: 0x000167B9
	private void eEQZFvdEwxCDgpPhghaIdNFXpejWA()
	{
		this.eEQZFvdEwxCDgpPhghaIdNFXpejWA(Input.GetJoystickNames());
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0004DBF0 File Offset: 0x0004BDF0
	private void eEQZFvdEwxCDgpPhghaIdNFXpejWA(string[] A_1)
	{
		int num = 0;
		List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> list = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV;
		int dvQFvJCEeJLWmaxBypKjhwiIrqhfb = this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
		this.iSTjeGCfVygFUgOZOXyTsxQPTSiV = new List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ>();
		for (int i = 0; i < A_1.Length; i++)
		{
			string text = StringTools.SanitizeDeviceString(A_1[i]);
			if (UnityTools.IsValidUnityJoystickName(text))
			{
				YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ = new YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ();
				zggiFkBQJFqeiFJZznNTGIETOIgQ.xFriKGGAzFSCBgnOcNRldoiBuQKhB = text;
				zggiFkBQJFqeiFJZznNTGIETOIgQ.WGMoUQwEKmtFfBeTGgVJFBzIlZvk = text;
				zggiFkBQJFqeiFJZznNTGIETOIgQ.xghAGHfzxoBUnEfHHbvanpQUMJmiA = i;
				zggiFkBQJFqeiFJZznNTGIETOIgQ.unityId = i + 1;
				if (UnityTools.isAndroidPlatform && UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS != null)
				{
					zggiFkBQJFqeiFJZznNTGIETOIgQ.QYtYwZENIByDpeqZtcqMNaFMSqj = UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS.GetUniqueDeviceIdentifier(text, i);
				}
				zggiFkBQJFqeiFJZznNTGIETOIgQ.CekXrqooVHBsNZKJTZmcznqylLfJ();
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Add(zggiFkBQJFqeiFJZznNTGIETOIgQ);
				num++;
			}
		}
		this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb = num;
		this.cDLGDxfahLaMxbDRGKhOQlELxjHsA(dvQFvJCEeJLWmaxBypKjhwiIrqhfb, num, list, this.iSTjeGCfVygFUgOZOXyTsxQPTSiV);
		for (int j = 0; j < num; j++)
		{
			if (this._UpdateControllerInfoEvent != null)
			{
				this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j]));
			}
		}
		this.xpQsVkEffxIEPbBxqkpkwmNZmUow(list, this.iSTjeGCfVygFUgOZOXyTsxQPTSiV, false);
		this.xpQsVkEffxIEPbBxqkpkwmNZmUow(this.iSTjeGCfVygFUgOZOXyTsxQPTSiV, list, true);
		this.oHpFBUiSVIUjBSusmILldZtiAphYA = A_1;
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0004DD10 File Offset: 0x0004BF10
	private void TMxNiWkzBSieGplKtHKuLlHryDuE(UpdateLoopType A_1)
	{
		int count = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i] != null)
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].Update();
			}
		}
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0004DD54 File Offset: 0x0004BF54
	private void cDLGDxfahLaMxbDRGKhOQlELxjHsA(int A_1, int A_2, List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_3, List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_4)
	{
		if (A_2 > 0)
		{
			A_4.Sort(new Comparison<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ>(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ.MhjeugaoEYgMBvmhKgHxEMEDyEchb));
		}
		if (A_1 > 0 && A_2 > 0)
		{
			this.egPkQaUvIFqjLaeADBTiUnnDCojp(A_2, A_4, A_1, A_3, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Exact);
			this.egPkQaUvIFqjLaeADBTiUnnDCojp(A_2, A_4, A_1, A_3, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Approximate);
		}
		this.mtRtYVyWzojkCMOqybQcgPlQxzyn(A_2, A_4, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Exact);
		this.mtRtYVyWzojkCMOqybQcgPlQxzyn(A_2, A_4, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Approximate);
		for (int i = 0; i < A_2; i++)
		{
			YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ = A_4[i];
			if (zggiFkBQJFqeiFJZznNTGIETOIgQ != null && zggiFkBQJFqeiFJZznNTGIETOIgQ.inputManagerId < 0)
			{
				zggiFkBQJFqeiFJZznNTGIETOIgQ.inputManagerId = this.FPtRPdpElsjxWHjfIsrZwHGsIEXEA(A_4);
				zggiFkBQJFqeiFJZznNTGIETOIgQ.rewiredId = ReInput.GetNewJoystickId();
				this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(zggiFkBQJFqeiFJZznNTGIETOIgQ);
			}
		}
		A_4.Sort(new Comparison<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ>(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ.SAhwPrHbaVdrdadYHZINsBelzcxx));
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0004DE0C File Offset: 0x0004C00C
	private void ZJmKzYAcBWFLbnUOkfAaIcxiDSRKA(List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_1, int A_2, int A_3)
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

	// Token: 0x060008FA RID: 2298 RVA: 0x0004DE58 File Offset: 0x0004C058
	private bool BABUsasDLArOPNfCHssPFaxvSONk(List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_1, int A_2)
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

	// Token: 0x060008FB RID: 2299 RVA: 0x0004DE94 File Offset: 0x0004C094
	private int FPtRPdpElsjxWHjfIsrZwHGsIEXEA(List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_1)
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

	// Token: 0x060008FC RID: 2300 RVA: 0x0004DEE0 File Offset: 0x0004C0E0
	private bool HBUSdMvhHdLRWhnxObuTBxwzYTeY(List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_1, int A_2)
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

	// Token: 0x060008FD RID: 2301 RVA: 0x0004DF18 File Offset: 0x0004C118
	private void egPkQaUvIFqjLaeADBTiUnnDCojp(int A_1, List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_2, int A_3, List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_4, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA A_5)
	{
		int num = ((A_5 == YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Exact) ? 2 : 1);
		for (int i = 0; i < A_1; i++)
		{
			YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ = A_2[i];
			if (zggiFkBQJFqeiFJZznNTGIETOIgQ != null && zggiFkBQJFqeiFJZznNTGIETOIgQ.inputManagerId < 0)
			{
				for (int j = 0; j < A_3; j++)
				{
					YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ2 = A_4[j];
					if (zggiFkBQJFqeiFJZznNTGIETOIgQ2 != null && !this.HBUSdMvhHdLRWhnxObuTBxwzYTeY(A_2, zggiFkBQJFqeiFJZznNTGIETOIgQ2.rewiredId) && zggiFkBQJFqeiFJZznNTGIETOIgQ.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(zggiFkBQJFqeiFJZznNTGIETOIgQ2) >= num)
					{
						zggiFkBQJFqeiFJZznNTGIETOIgQ.inputManagerId = zggiFkBQJFqeiFJZznNTGIETOIgQ2.inputManagerId;
						zggiFkBQJFqeiFJZznNTGIETOIgQ.rewiredId = zggiFkBQJFqeiFJZznNTGIETOIgQ2.rewiredId;
						if (ReInput.isWindowsStandaloneWebplayerOrEditorPlatform && !UnityTools.windowsJoystickNamesReturnsEmptyStringsIfJoystickNull)
						{
							zggiFkBQJFqeiFJZznNTGIETOIgQ.unityId = zggiFkBQJFqeiFJZznNTGIETOIgQ2.unityId;
						}
						this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(zggiFkBQJFqeiFJZznNTGIETOIgQ);
					}
				}
			}
		}
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x0004DFCC File Offset: 0x0004C1CC
	private void mtRtYVyWzojkCMOqybQcgPlQxzyn(int A_1, List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_2, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA A_3)
	{
		for (int i = 0; i < A_1; i++)
		{
			YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ = A_2[i];
			if (zggiFkBQJFqeiFJZznNTGIETOIgQ != null && zggiFkBQJFqeiFJZznNTGIETOIgQ.inputManagerId < 0)
			{
				YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN kuppmkbjvcntRvadRXErJkJzMoPN = null;
				foreach (YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN kuppmkbjvcntRvadRXErJkJzMoPN2 in this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.EwuVocvtFhGmFmtGkdWPubhJEtWi(zggiFkBQJFqeiFJZznNTGIETOIgQ, A_3))
				{
					if (!this.HBUSdMvhHdLRWhnxObuTBxwzYTeY(A_2, kuppmkbjvcntRvadRXErJkJzMoPN2.gxOjfQMnwQucXEtioEavKZpGQMfv) && kuppmkbjvcntRvadRXErJkJzMoPN2.imPLhtjrmTZjBwVizOAOtvxnHHyA >= 0)
					{
						kuppmkbjvcntRvadRXErJkJzMoPN = kuppmkbjvcntRvadRXErJkJzMoPN2;
						break;
					}
				}
				if (kuppmkbjvcntRvadRXErJkJzMoPN != null)
				{
					int num = kuppmkbjvcntRvadRXErJkJzMoPN.imPLhtjrmTZjBwVizOAOtvxnHHyA;
					if (!this.BABUsasDLArOPNfCHssPFaxvSONk(A_2, num))
					{
						num = this.FPtRPdpElsjxWHjfIsrZwHGsIEXEA(A_2);
						kuppmkbjvcntRvadRXErJkJzMoPN.imPLhtjrmTZjBwVizOAOtvxnHHyA = num;
					}
					zggiFkBQJFqeiFJZznNTGIETOIgQ.inputManagerId = num;
					zggiFkBQJFqeiFJZznNTGIETOIgQ.rewiredId = kuppmkbjvcntRvadRXErJkJzMoPN.gxOjfQMnwQucXEtioEavKZpGQMfv;
					this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(zggiFkBQJFqeiFJZznNTGIETOIgQ);
				}
			}
		}
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x0004E0B0 File Offset: 0x0004C2B0
	private void eYlvPYGBBYzYcJyRJGhkgMayBFux()
	{
		string[] joystickNames = Input.GetJoystickNames();
		if (this.pmtaKsuEVgfnsiRupPFKWKhFiANab || this.FvRTDiDvPgdrEIwCTpErxHrvfdmC(joystickNames))
		{
			this.eEQZFvdEwxCDgpPhghaIdNFXpejWA(joystickNames);
		}
		this.bbMcCABNdPULEUjKOCipSBSTBOyAA = false;
		if (this.pmtaKsuEVgfnsiRupPFKWKhFiANab)
		{
			this.pmtaKsuEVgfnsiRupPFKWKhFiANab = false;
		}
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0004E0F4 File Offset: 0x0004C2F4
	private bool FvRTDiDvPgdrEIwCTpErxHrvfdmC(string[] A_1)
	{
		if (A_1.Length != this.oHpFBUiSVIUjBSusmILldZtiAphYA.Length)
		{
			return true;
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			if (!string.Equals(A_1[i], this.oHpFBUiSVIUjBSusmILldZtiAphYA[i], 4))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x0004E134 File Offset: 0x0004C334
	private void xpQsVkEffxIEPbBxqkpkwmNZmUow(List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_1, List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> A_2, bool A_3)
	{
		if (A_1 == null)
		{
			return;
		}
		int num = ((A_1 != null) ? A_1.Count : 0);
		int num2 = ((A_2 != null) ? A_2.Count : 0);
		for (int i = 0; i < num; i++)
		{
			YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ = A_1[i];
			if (zggiFkBQJFqeiFJZznNTGIETOIgQ != null)
			{
				bool flag = false;
				if (A_2 != null)
				{
					for (int j = 0; j < num2; j++)
					{
						YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ zggiFkBQJFqeiFJZznNTGIETOIgQ2 = A_2[j];
						if (zggiFkBQJFqeiFJZznNTGIETOIgQ2 != null && zggiFkBQJFqeiFJZznNTGIETOIgQ.rewiredId == zggiFkBQJFqeiFJZznNTGIETOIgQ2.rewiredId)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this.TFeSlEUbTlXAQYHKPWUvKpNoDnsM(A_1[i], A_3);
				}
			}
		}
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x000185C6 File Offset: 0x000167C6
	private void TFeSlEUbTlXAQYHKPWUvKpNoDnsM(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1, bool A_2)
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

	// Token: 0x06000903 RID: 2307 RVA: 0x000185FE File Offset: 0x000167FE
	private void kWYQyLgNGfaWRQCCYpKOTqMHzlud()
	{
		if (this.HIKEzoEdGpNEQfkipkxcWkjdmhcN != this.xSyWNOAjtCZsWZxJuOXEZCUHJWFO)
		{
			return;
		}
		if (this.RjKNrPzxCrKThbOvoeWzAgWgnjeoA.Update())
		{
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
			this.RjKNrPzxCrKThbOvoeWzAgWgnjeoA.Start();
		}
	}

	// Token: 0x040006C3 RID: 1731
	private List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ> iSTjeGCfVygFUgOZOXyTsxQPTSiV;

	// Token: 0x040006C4 RID: 1732
	private int DvQFvJCEeJLWmaxBypKjhwiIrqhfb;

	// Token: 0x040006C5 RID: 1733
	private YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS fBGufrXFKkbPovkbWTiJhyOVUpxJ;

	// Token: 0x040006C6 RID: 1734
	private bool bbMcCABNdPULEUjKOCipSBSTBOyAA;

	// Token: 0x040006C7 RID: 1735
	private bool pmtaKsuEVgfnsiRupPFKWKhFiANab;

	// Token: 0x040006C8 RID: 1736
	private UpdateLoopType HIKEzoEdGpNEQfkipkxcWkjdmhcN;

	// Token: 0x040006C9 RID: 1737
	private UpdateLoopType xSyWNOAjtCZsWZxJuOXEZCUHJWFO;

	// Token: 0x040006CA RID: 1738
	private TimerAbs RjKNrPzxCrKThbOvoeWzAgWgnjeoA;

	// Token: 0x040006CB RID: 1739
	private Action<int, ControllerDataUpdater> gLewQicHKRzcwLVguIMGNytgzUOL;

	// Token: 0x040006CC RID: 1740
	private PlatformInputManager cXEkpRTOpvcdAAiKYFUsbsMRCNJk;

	// Token: 0x040006CD RID: 1741
	private readonly IUnifiedKeyboardSource gqJZvmdgBdEnYUNPeZdPZYfGLmqv;

	// Token: 0x040006CE RID: 1742
	private readonly IUnifiedMouseSource GwLiDfSQiligxoCAGWWuizRTyzaD;

	// Token: 0x040006CF RID: 1743
	private bool UHArpcmZHhBKDmZdgKxhzSuKZveB;

	// Token: 0x040006D0 RID: 1744
	private string[] oHpFBUiSVIUjBSusmILldZtiAphYA;

	// Token: 0x020000FF RID: 255
	private class ZGgiFkBQJFqeiFJZznNTGIETOIgQ : IInputManagerJoystick, IInputManagerJoystickPublic
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0001862E File Offset: 0x0001682E
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x00018636 File Offset: 0x00016836
		[CustomObfuscation(rename = false)]
		public int rewiredId
		{
			get
			{
				return this.jZYwilpkjmPeixqrDbqOmITkArVs;
			}
			set
			{
				this.jZYwilpkjmPeixqrDbqOmITkArVs = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0001863F File Offset: 0x0001683F
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x00018647 File Offset: 0x00016847
		[CustomObfuscation(rename = false)]
		public int inputManagerId
		{
			get
			{
				return this.sKhvTTZIufEdoDZboFYwalzeSdncA;
			}
			set
			{
				this.sKhvTTZIufEdoDZboFYwalzeSdncA = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x00018650 File Offset: 0x00016850
		[CustomObfuscation(rename = false)]
		public string name
		{
			get
			{
				if (!(this.WGMoUQwEKmtFfBeTGgVJFBzIlZvk != "Unknown Controller"))
				{
					return this.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
				}
				return this.WGMoUQwEKmtFfBeTGgVJFBzIlZvk;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0004E1C0 File Offset: 0x0004C3C0
		[CustomObfuscation(rename = false)]
		public long? systemId
		{
			get
			{
				if (this.oymfhKIAXGXvWtCjgDEBTdNTyWbH < 1)
				{
					return default(long?);
				}
				return new long?((long)this.oymfhKIAXGXvWtCjgDEBTdNTyWbH);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00018671 File Offset: 0x00016871
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x00018679 File Offset: 0x00016879
		[CustomObfuscation(rename = false)]
		public int unityId
		{
			get
			{
				return this.oymfhKIAXGXvWtCjgDEBTdNTyWbH;
			}
			set
			{
				this.oymfhKIAXGXvWtCjgDEBTdNTyWbH = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0004E1EC File Offset: 0x0004C3EC
		[CustomObfuscation(rename = false)]
		public Guid instanceGuid
		{
			get
			{
				if ((ReInput.isWindowsStandaloneWebplayerOrEditorPlatform && !UnityTools.windowsJoystickNamesReturnsEmptyStringsIfJoystickNull) || UnityTools.effectivePlatform == Platform.OSX)
				{
					return MiscTools.CreateGuidHashSHA1(this.name);
				}
				if (UnityTools.isIOSPlatform)
				{
					return MiscTools.CreateGuidHashSHA1(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB);
				}
				return MiscTools.CreateGuidHashSHA1(this.name + "_" + this.oymfhKIAXGXvWtCjgDEBTdNTyWbH.ToString());
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00018682 File Offset: 0x00016882
		[CustomObfuscation(rename = false)]
		public Guid persistentGuid
		{
			get
			{
				return this.instanceGuid;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0001534B File Offset: 0x0001354B
		[CustomObfuscation(rename = false)]
		public Controller.Extension extension
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		public void SetVibration(float amount, int motorIndex)
		{
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		public void StopVibration()
		{
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0001868A File Offset: 0x0001688A
		public ZGgiFkBQJFqeiFJZznNTGIETOIgQ()
		{
			this.sKhvTTZIufEdoDZboFYwalzeSdncA = -1;
			this.jZYwilpkjmPeixqrDbqOmITkArVs = -1;
			this.oymfhKIAXGXvWtCjgDEBTdNTyWbH = 0;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0004E250 File Offset: 0x0004C450
		public void CekXrqooVHBsNZKJTZmcznqylLfJ()
		{
			this.jFLbtXlruTSdjJGSPomDWDfHSBJs();
			this.jhJNxiBmRBJvbXNXBgisvfmMZrBP = this.jFRrwseBEkEHprWciuqausBhNhMQ.hardwareMapIdentifier.guid;
			this.WGMoUQwEKmtFfBeTGgVJFBzIlZvk = this.jFRrwseBEkEHprWciuqausBhNhMQ.controllerName;
			this.dHMTFwIpueAPudQStdmgbEdpOMTuA = new float[this.zZjWwYZInyqUlrargVncKPWdDpefA];
			this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA = new bool[this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb];
			this.pVLmUweUxLKHZiiRmemYFWxaQCqrA = new bool[this.zZjWwYZInyqUlrargVncKPWdDpefA];
			this.HWyJzfrCeCWAavPUtQPISvHpQbIc = new bool[29];
			this.mLXEGHDUfzIXhhIEIAifHaAOytkH = new float[29];
			this.Update();
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x000186B7 File Offset: 0x000168B7
		[CustomObfuscation(rename = false)]
		public void Update()
		{
			if (this.oymfhKIAXGXvWtCjgDEBTdNTyWbH <= 0)
			{
				return;
			}
			this.CPtoiNNwbQRlPCOyFjZvsniKrMwk();
			this.sfKBwtebnTKqNcSqLPmtrdYBGwkm();
			this.RTcZLuNiNXGOovzixFVWmhqOQbjJ();
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0004E2E0 File Offset: 0x0004C4E0
		public int kDrsWkMmAXAdaUqGRIoDPUeKTcGO(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1)
		{
			if ((!string.IsNullOrEmpty(this.QYtYwZENIByDpeqZtcqMNaFMSqj) || !string.IsNullOrEmpty(A_1.QYtYwZENIByDpeqZtcqMNaFMSqj)) && !string.Equals(this.QYtYwZENIByDpeqZtcqMNaFMSqj, A_1.QYtYwZENIByDpeqZtcqMNaFMSqj, 4))
			{
				return 0;
			}
			if (A_1.xFriKGGAzFSCBgnOcNRldoiBuQKhB == this.xFriKGGAzFSCBgnOcNRldoiBuQKhB && A_1.xghAGHfzxoBUnEfHHbvanpQUMJmiA == this.xghAGHfzxoBUnEfHHbvanpQUMJmiA)
			{
				return 2;
			}
			if (A_1.xFriKGGAzFSCBgnOcNRldoiBuQKhB == this.xFriKGGAzFSCBgnOcNRldoiBuQKhB)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0004E358 File Offset: 0x0004C558
		private void KBygSLQpPSoGRcLtXqzDwknEfVyl(BridgedControllerHWInfo A_1)
		{
			A_1.inputManagerSource = InputSource.Fallback;
			A_1.inputSource = this.dSMHxglRBfxovjCyuaCaDVbnQSiYA();
			A_1.hardwareIdentifier = this.xUCYJUUSvSfxyPydZpPbcqesNwIM();
			A_1.hardwareAxisCount = 0;
			A_1.hardwareButtonCount = 0;
			A_1.hardwareHatCount = 0;
			A_1.hw_productName = this.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0004E3A8 File Offset: 0x0004C5A8
		private void KBygSLQpPSoGRcLtXqzDwknEfVyl(BridgedController A_1)
		{
			this.KBygSLQpPSoGRcLtXqzDwknEfVyl(A_1);
			A_1.sourceJoystick = this;
			A_1.gameHardwareMap = this.jFRrwseBEkEHprWciuqausBhNhMQ.ToGameHardwareControllerMap();
			A_1.instanceName = this.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
			A_1.productName = this.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
			A_1.isXInputDevice = false;
			A_1.axisCount = this.zZjWwYZInyqUlrargVncKPWdDpefA;
			A_1.buttonCount = this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb;
			A_1.controllerTypeGuid = this.jhJNxiBmRBJvbXNXBgisvfmMZrBP;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0004E418 File Offset: 0x0004C618
		[CustomObfuscation(rename = false)]
		public void FillData(ControllerDataUpdater dataUpdater)
		{
			if (this.zZjWwYZInyqUlrargVncKPWdDpefA != dataUpdater.axisCount || this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb != dataUpdater.buttonCount)
			{
				throw new Exception("This controller signature does not match the data object!");
			}
			float[] axisValues = dataUpdater.axisValues;
			bool[] axisHasBeenPressedOSXLinux = dataUpdater.axisHasBeenPressedOSXLinux;
			for (int i = 0; i < this.zZjWwYZInyqUlrargVncKPWdDpefA; i++)
			{
				if (axisValues[i] != this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i])
				{
					axisValues[i] = this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i];
					if (axisHasBeenPressedOSXLinux[i] != this.pVLmUweUxLKHZiiRmemYFWxaQCqrA[i])
					{
						axisHasBeenPressedOSXLinux[i] = this.pVLmUweUxLKHZiiRmemYFWxaQCqrA[i];
					}
				}
			}
			bool[] buttonValues = dataUpdater.buttonValues;
			for (int j = 0; j < this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb; j++)
			{
				if (buttonValues[j] != this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[j])
				{
					buttonValues[j] = this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[j];
				}
			}
			if (this.lXFeftKlnwmQRDmrieJBndoYLgDk && !dataUpdater.hasReceivedInput)
			{
				dataUpdater.hasReceivedInput = true;
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x000186D5 File Offset: 0x000168D5
		public void TXbyHqUPGeRTynbmYmFqqWyEasOj(int A_1)
		{
			if (A_1 < 1 || A_1 > 16)
			{
				return;
			}
			this.unityId = A_1;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x000186E8 File Offset: 0x000168E8
		public void cMgGcvQsNeTopbrErKqlrQcJTqdm()
		{
			this.oymfhKIAXGXvWtCjgDEBTdNTyWbH = 0;
			this.ZTWiBzcCEkIzMSuBbhWrvmIpBkuAA();
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0004E4EC File Offset: 0x0004C6EC
		public BridgedControllerHWInfo rYGrUGWkwnACWXhDrlkpjkLeMNll()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
			this.KBygSLQpPSoGRcLtXqzDwknEfVyl(bridgedControllerHWInfo);
			return bridgedControllerHWInfo;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0004E508 File Offset: 0x0004C708
		[CustomObfuscation(rename = false)]
		public BridgedController ToBridgedController()
		{
			BridgedController bridgedController = new BridgedController();
			this.KBygSLQpPSoGRcLtXqzDwknEfVyl(bridgedController);
			return bridgedController;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x000186F7 File Offset: 0x000168F7
		[CustomObfuscation(rename = false)]
		public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
		{
			return new ControllerDisconnectedEventArgs(this.jZYwilpkjmPeixqrDbqOmITkArVs);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0004E524 File Offset: 0x0004C724
		private void CPtoiNNwbQRlPCOyFjZvsniKrMwk()
		{
			for (int i = 0; i < 29; i++)
			{
				float joystickAxisValueByJoystickId = UnityInputHelper.GetJoystickAxisValueByJoystickId(this.oymfhKIAXGXvWtCjgDEBTdNTyWbH, i);
				if (this.mLXEGHDUfzIXhhIEIAifHaAOytkH[i] != joystickAxisValueByJoystickId)
				{
					this.mLXEGHDUfzIXhhIEIAifHaAOytkH[i] = joystickAxisValueByJoystickId;
					if (!this.HWyJzfrCeCWAavPUtQPISvHpQbIc[i] && joystickAxisValueByJoystickId != 0f)
					{
						this.HWyJzfrCeCWAavPUtQPISvHpQbIc[i] = true;
					}
				}
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0004E57C File Offset: 0x0004C77C
		private void sfKBwtebnTKqNcSqLPmtrdYBGwkm()
		{
			HardwareJoystickMap.Platform_Fallback_Base.Axis[] axes_orig = ((HardwareJoystickMap.Platform_Fallback_Base)this.jFRrwseBEkEHprWciuqausBhNhMQ.map).Axes_orig;
			if (axes_orig == null)
			{
				return;
			}
			for (int i = 0; i < axes_orig.Length; i++)
			{
				if (axes_orig[i] != null)
				{
					if (i >= this.zZjWwYZInyqUlrargVncKPWdDpefA)
					{
						throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
					}
					float num = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(axes_orig[i]);
					if (this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i] != num)
					{
						this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i] = num;
						if (!this.pVLmUweUxLKHZiiRmemYFWxaQCqrA[i])
						{
							if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis)
							{
								float num2 = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(axes_orig[i].sourceAxis);
								this.pVLmUweUxLKHZiiRmemYFWxaQCqrA[i] = num2 != 0f;
							}
							else
							{
								this.pVLmUweUxLKHZiiRmemYFWxaQCqrA[i] = true;
							}
						}
						if (!this.lXFeftKlnwmQRDmrieJBndoYLgDk && this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i] != 0f)
						{
							this.lXFeftKlnwmQRDmrieJBndoYLgDk = true;
						}
					}
				}
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0004E654 File Offset: 0x0004C854
		private void RTcZLuNiNXGOovzixFVWmhqOQbjJ()
		{
			HardwareJoystickMap.Platform_Fallback_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_Fallback_Base)this.jFRrwseBEkEHprWciuqausBhNhMQ.map).Buttons_orig;
			if (buttons_orig == null)
			{
				return;
			}
			for (int i = 0; i < buttons_orig.Length; i++)
			{
				if (i >= this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb)
				{
					throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
				}
				bool flag = this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(buttons_orig[i]);
				if (this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i] != flag)
				{
					this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i] = flag;
					if (!this.lXFeftKlnwmQRDmrieJBndoYLgDk && this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i])
					{
						this.lXFeftKlnwmQRDmrieJBndoYLgDk = true;
					}
				}
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0004E6D4 File Offset: 0x0004C8D4
		private bool WVQtuQyuxFzOOleDuDTkRIEzEuydA(HardwareJoystickMap.Platform_Fallback_Base.Button A_1)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				if (A_1.ignoreIfButtonsActive)
				{
					for (int i = 0; i < A_1.ignoreIfButtonsActiveButtons.Length; i++)
					{
						if (this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.ignoreIfButtonsActiveButtons[i]))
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
						if (!this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.requiredButtons[j]))
						{
							return false;
						}
						flag = true;
					}
					return flag;
				}
				return A_1.sourceButton != UnityButton.None && this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.sourceButton);
			}
			else
			{
				if (A_1.sourceType != HardwareElementSourceTypeWithHat.Axis)
				{
					if (A_1.sourceType == HardwareElementSourceTypeWithHat.Hat)
					{
						if (A_1.unityHat_sourceAxis1 == UnityAxis.None || A_1.unityHat_sourceAxis2 == UnityAxis.None)
						{
							return false;
						}
						UnityAxis unityHat_sourceAxis = A_1.unityHat_sourceAxis1;
						UnityAxis unityHat_sourceAxis2 = A_1.unityHat_sourceAxis2;
						float num = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(unityHat_sourceAxis);
						float num2 = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(unityHat_sourceAxis2);
						float num3;
						float num4;
						if (A_1.unityHat_checkNeverPressed)
						{
							if (this.NPkRjznOrJNuOspAOcAFjsXPrYco(unityHat_sourceAxis) || this.NPkRjznOrJNuOspAOcAFjsXPrYco(unityHat_sourceAxis2))
							{
								num3 = A_1.unityHat_zeroValues.x;
								num4 = A_1.unityHat_zeroValues.y;
							}
							else
							{
								num3 = A_1.unityHat_neverPressedZeroValues.x;
								num4 = A_1.unityHat_neverPressedZeroValues.y;
							}
						}
						else
						{
							num3 = A_1.unityHat_zeroValues.x;
							num4 = A_1.unityHat_zeroValues.y;
						}
						if (MathTools.Approximately(num, num3) && MathTools.Approximately(num2, num4))
						{
							return false;
						}
						if (this.rJIGtsipFwlNiTlFzUKAYyMGJzZi(A_1.unityHat_isActiveAxisValues1.x, num) && this.rJIGtsipFwlNiTlFzUKAYyMGJzZi(A_1.unityHat_isActiveAxisValues1.y, num2))
						{
							return true;
						}
						if (this.rJIGtsipFwlNiTlFzUKAYyMGJzZi(A_1.unityHat_isActiveAxisValues2.x, num) && this.rJIGtsipFwlNiTlFzUKAYyMGJzZi(A_1.unityHat_isActiveAxisValues2.y, num2))
						{
							return true;
						}
						if (this.rJIGtsipFwlNiTlFzUKAYyMGJzZi(A_1.unityHat_isActiveAxisValues3.x, num) && this.rJIGtsipFwlNiTlFzUKAYyMGJzZi(A_1.unityHat_isActiveAxisValues3.y, num2))
						{
							return true;
						}
					}
					else
					{
						if (A_1.sourceType == HardwareElementSourceTypeWithHat.Key)
						{
							return A_1.sourceKeyCode != KeyCode.None && Input.GetKey(A_1.sourceKeyCode);
						}
						if (A_1.sourceType == HardwareElementSourceTypeWithHat.Custom)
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
							HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData[] customCalculationSourceData = A_1.customCalculationSourceData;
							if (customCalculationSourceData == null)
							{
								return false;
							}
							for (int k = 0; k < customCalculationSourceData.Length; k++)
							{
								if (customCalculationSourceData[k] != null)
								{
									switch (customCalculationSourceData[k].sourceType)
									{
									case 0:
									{
										bool flag2;
										if (this.ZOPHhNaclYjvKKRSmMARPsPYOkHQ(customCalculationSourceData[k], out flag2))
										{
											customCalculation.AddData(flag2 ? 1f : 0f);
										}
										break;
									}
									case 1:
									{
										float num5;
										if (this.gMQAXUFHGqwpGIyaZCGANhbCsvuxA(customCalculationSourceData[k], out num5))
										{
											customCalculation.AddData((num5 != 0f) ? 1f : 0f);
										}
										break;
									}
									case 3:
									{
										bool flag3;
										if (this.HKDkvwOPFwgnNSRIKmhNkBfaUgYm(customCalculationSourceData[k], out flag3))
										{
											customCalculation.AddData(flag3 ? 1f : 0f);
										}
										break;
									}
									}
								}
							}
							return customCalculation.Process() && customCalculation.Result.type == TypeWrapper.DataType.Single && customCalculation.Result != 0f;
						}
					}
					return false;
				}
				if (A_1.sourceAxis == UnityAxis.None)
				{
					return false;
				}
				float num6 = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(A_1.sourceAxis);
				return MathTools.Abs(num6) > A_1.axisDeadZone && (A_1.sourceAxisPole != Pole.Positive || num6 >= 0f) && (A_1.sourceAxisPole != Pole.Negative || num6 <= 0f);
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00018704 File Offset: 0x00016904
		private bool rJIGtsipFwlNiTlFzUKAYyMGJzZi(float A_1, float A_2)
		{
			return MathTools.IsNear(A_2, A_1, 0.1f);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0004EA68 File Offset: 0x0004CC68
		private float cxXCmhMcdojLErRUUhYxgIQZuqfj(HardwareJoystickMap.Platform_Fallback_Base.Axis A_1)
		{
			HardwareElementSourceTypeWithHat sourceType = A_1.sourceType;
			switch (sourceType)
			{
			case HardwareElementSourceTypeWithHat.Button:
			{
				if (A_1.sourceButton == UnityButton.None)
				{
					return 0f;
				}
				if (!this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.sourceButton))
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
			case HardwareElementSourceTypeWithHat.Axis:
				if (A_1.sourceAxis == UnityAxis.None)
				{
					return 0f;
				}
				if (!this.NPkRjznOrJNuOspAOcAFjsXPrYco(A_1.sourceAxis))
				{
					return 0f;
				}
				return this.cxXCmhMcdojLErRUUhYxgIQZuqfj(A_1.sourceAxis);
			case HardwareElementSourceTypeWithHat.Hat:
				break;
			case HardwareElementSourceTypeWithHat.Key:
			{
				if (A_1.sourceKeyCode == KeyCode.None)
				{
					return 0f;
				}
				if (!Input.GetKey(A_1.sourceKeyCode))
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
			default:
				if (sourceType == HardwareElementSourceTypeWithHat.Custom)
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
					HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData[] customCalculationSourceData = A_1.customCalculationSourceData;
					if (customCalculationSourceData == null)
					{
						return 0f;
					}
					for (int i = 0; i < customCalculationSourceData.Length; i++)
					{
						float num3;
						if (customCalculationSourceData[i] != null && customCalculationSourceData[i].sourceType == 1 && this.gMQAXUFHGqwpGIyaZCGANhbCsvuxA(customCalculationSourceData[i], out num3))
						{
							customCalculation.AddData(num3);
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
				break;
			}
			return 0f;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0004EBEC File Offset: 0x0004CDEC
		private float cxXCmhMcdojLErRUUhYxgIQZuqfj(UnityAxis A_1)
		{
			if (A_1 == UnityAxis.None)
			{
				return 0f;
			}
			int num = A_1 - UnityAxis.Axis0;
			return this.mLXEGHDUfzIXhhIEIAifHaAOytkH[num];
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0004EC10 File Offset: 0x0004CE10
		private bool WVQtuQyuxFzOOleDuDTkRIEzEuydA(UnityButton A_1)
		{
			int num = A_1 - UnityButton.Button0;
			return UnityInputHelper.GetJoystickButtonValueByJoystickId(this.oymfhKIAXGXvWtCjgDEBTdNTyWbH, num);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0004EC30 File Offset: 0x0004CE30
		private bool ZOPHhNaclYjvKKRSmMARPsPYOkHQ(HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData A_1, out bool A_2)
		{
			A_2 = false;
			if (A_1.sourceType != 0)
			{
				return false;
			}
			UnityButton sourceElement = (UnityButton)A_1.sourceElement;
			if (sourceElement == UnityButton.None)
			{
				return false;
			}
			A_2 = this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(sourceElement);
			return true;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0004EC60 File Offset: 0x0004CE60
		private bool HKDkvwOPFwgnNSRIKmhNkBfaUgYm(HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData A_1, out bool A_2)
		{
			A_2 = false;
			if (A_1.sourceType != 3)
			{
				return false;
			}
			KeyCode sourceElement = (KeyCode)A_1.sourceElement;
			if (sourceElement == KeyCode.None)
			{
				return false;
			}
			A_2 = Input.GetKey(sourceElement);
			return true;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0004EC90 File Offset: 0x0004CE90
		private bool gMQAXUFHGqwpGIyaZCGANhbCsvuxA(HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData A_1, out float A_2)
		{
			A_2 = 0f;
			if (A_1.sourceType != 1)
			{
				return false;
			}
			UnityAxis sourceElement = (UnityAxis)A_1.sourceElement;
			if (sourceElement == UnityAxis.None)
			{
				return false;
			}
			A_2 = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(sourceElement);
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
			if (A_1.deadzone > 0f && MathTools.Abs(A_2) <= A_1.deadzone)
			{
				A_2 = 0f;
			}
			if (A_1.invert)
			{
				A_2 *= -1f;
			}
			return true;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0004ED2C File Offset: 0x0004CF2C
		private bool NPkRjznOrJNuOspAOcAFjsXPrYco(UnityAxis A_1)
		{
			int num = A_1 - UnityAxis.Axis0;
			return this.HWyJzfrCeCWAavPUtQPISvHpQbIc[num];
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0004ED48 File Offset: 0x0004CF48
		private void jFLbtXlruTSdjJGSPomDWDfHSBJs()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = this.rYGrUGWkwnACWXhDrlkpjkLeMNll();
			if (UnityTools.isAndroidPlatform)
			{
				if (Regex.IsMatch(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB, "Xbox Wireless Controller.*"))
				{
					List<int> list;
					List<int> list2;
					UnityTools.externalTools.GetDeviceVIDPIDs(out list, out list2);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i] == 1118 && list2[i] == 736)
						{
							bridgedControllerHWInfo.definitionMatchTag = "[FW1]";
							break;
						}
					}
				}
				else if (UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS != null)
				{
					IAndroidFallbackDS4Helper ds4Helper = UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS.ds4Helper;
					if (ds4Helper != null && ds4Helper.IsDS4(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB))
					{
						if (ds4Helper.IsDS4KeyMapped(this.xghAGHfzxoBUnEfHHbvanpQUMJmiA))
						{
							bridgedControllerHWInfo.definitionMatchTag = "[KEYMAP]";
						}
						else
						{
							bridgedControllerHWInfo.definitionMatchTag = "[NOKEYMAP]";
						}
					}
				}
			}
			this.jFRrwseBEkEHprWciuqausBhNhMQ = ReInput.GetHardwareJoystickMap_InputManager(bridgedControllerHWInfo);
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ == null)
			{
				Logger.LogError("Default hardware map not found!");
				return;
			}
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ.useSystemName && !string.IsNullOrEmpty(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB))
			{
				string text = Regex.Replace(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB, "\\s+", " ");
				text = text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					this.jFRrwseBEkEHprWciuqausBhNhMQ.controllerName = text;
				}
			}
			if (UnityTools.isIOSPlatform && this.jFRrwseBEkEHprWciuqausBhNhMQ.hardwareMapIdentifier.guid == Consts.joystickGuid_appleMFiController)
			{
				string text2 = YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ.uPAxbEchCzoWlFGsTDMfoxNoeBdG(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB);
				if (!string.IsNullOrEmpty(text2))
				{
					this.jFRrwseBEkEHprWciuqausBhNhMQ.controllerName = text2;
				}
			}
			this.zZjWwYZInyqUlrargVncKPWdDpefA = this.jFRrwseBEkEHprWciuqausBhNhMQ.axisCount;
			this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb = this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonCount;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00018712 File Offset: 0x00016912
		private void ZTWiBzcCEkIzMSuBbhWrvmIpBkuAA()
		{
			Array.Clear(this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA, 0, this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA.Length);
			Array.Clear(this.dHMTFwIpueAPudQStdmgbEdpOMTuA, 0, this.dHMTFwIpueAPudQStdmgbEdpOMTuA.Length);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0004EEE8 File Offset: 0x0004D0E8
		private string xUCYJUUSvSfxyPydZpPbcqesNwIM()
		{
			if (ReInput.currentPlatform == Platform.Webplayer)
			{
				return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}", new object[]
				{
					ReInput.currentPlatform.ToString(),
					ReInput.webplayerPlatform.ToString(),
					this.dSMHxglRBfxovjCyuaCaDVbnQSiYA().ToString(),
					this.xFriKGGAzFSCBgnOcNRldoiBuQKhB
				}));
			}
			if (UnityTools.isIOSPlatform)
			{
				string text = Regex.Replace(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB, "joystick [0-9]+ by ", "");
				return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}", ReInput.currentPlatform.ToString(), this.dSMHxglRBfxovjCyuaCaDVbnQSiYA().ToString(), text));
			}
			return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}", ReInput.currentPlatform.ToString(), this.dSMHxglRBfxovjCyuaCaDVbnQSiYA().ToString(), this.xFriKGGAzFSCBgnOcNRldoiBuQKhB));
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0001873C File Offset: 0x0001693C
		private InputSource dSMHxglRBfxovjCyuaCaDVbnQSiYA()
		{
			if (UnityTools.platform == Platform.Linux && UnityTools.externalTools.LinuxInput_IsJoystickPreconfigured(this.xFriKGGAzFSCBgnOcNRldoiBuQKhB))
			{
				return InputSource.Fallback_PreConfigured;
			}
			return InputSource.Fallback;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0001875B File Offset: 0x0001695B
		public static int SAhwPrHbaVdrdadYHZINsBelzcxx(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_0, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1)
		{
			if (A_0.inputManagerId < A_1.inputManagerId)
			{
				return -1;
			}
			if (A_0.inputManagerId > A_1.inputManagerId)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0001877E File Offset: 0x0001697E
		public static int MhjeugaoEYgMBvmhKgHxEMEDyEchb(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_0, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1)
		{
			if (A_0.unityId < A_1.unityId)
			{
				return -1;
			}
			if (A_0.unityId > A_1.unityId)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0004EFF4 File Offset: 0x0004D1F4
		private static string uPAxbEchCzoWlFGsTDMfoxNoeBdG(string A_0)
		{
			string text = Regex.Replace(A_0, "\\[.*\\] joystick [0-9]+ by ", "");
			text = Regex.Replace(text, "\\s+", " ");
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			return text;
		}

		// Token: 0x040006D1 RID: 1745
		private int jZYwilpkjmPeixqrDbqOmITkArVs;

		// Token: 0x040006D2 RID: 1746
		private int sKhvTTZIufEdoDZboFYwalzeSdncA;

		// Token: 0x040006D3 RID: 1747
		private int oymfhKIAXGXvWtCjgDEBTdNTyWbH;

		// Token: 0x040006D4 RID: 1748
		public Guid jhJNxiBmRBJvbXNXBgisvfmMZrBP;

		// Token: 0x040006D5 RID: 1749
		public string WGMoUQwEKmtFfBeTGgVJFBzIlZvk;

		// Token: 0x040006D6 RID: 1750
		public int xghAGHfzxoBUnEfHHbvanpQUMJmiA;

		// Token: 0x040006D7 RID: 1751
		public string xFriKGGAzFSCBgnOcNRldoiBuQKhB;

		// Token: 0x040006D8 RID: 1752
		public string QYtYwZENIByDpeqZtcqMNaFMSqj;

		// Token: 0x040006D9 RID: 1753
		private int zZjWwYZInyqUlrargVncKPWdDpefA = 29;

		// Token: 0x040006DA RID: 1754
		private int iDYAHgITsXYbPFbMGjEmOEpRCJqCb = 20;

		// Token: 0x040006DB RID: 1755
		private float[] dHMTFwIpueAPudQStdmgbEdpOMTuA;

		// Token: 0x040006DC RID: 1756
		private bool[] XzeBQDpDOtEQzGBDRxriHJPDpBDYA;

		// Token: 0x040006DD RID: 1757
		private bool[] pVLmUweUxLKHZiiRmemYFWxaQCqrA;

		// Token: 0x040006DE RID: 1758
		private float[] mLXEGHDUfzIXhhIEIAifHaAOytkH;

		// Token: 0x040006DF RID: 1759
		private bool[] HWyJzfrCeCWAavPUtQPISvHpQbIc;

		// Token: 0x040006E0 RID: 1760
		private HardwareJoystickMap_InputManager jFRrwseBEkEHprWciuqausBhNhMQ;

		// Token: 0x040006E1 RID: 1761
		private bool lXFeftKlnwmQRDmrieJBndoYLgDk;
	}

	// Token: 0x02000100 RID: 256
	private class ISjIKXPPPapxRpvuMGPFgLLUjjtS
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x000187A1 File Offset: 0x000169A1
		public ISjIKXPPPapxRpvuMGPFgLLUjjtS()
		{
			this.HLqYFnrOrcGyIqtNUbujVtjuCbbY = new List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN>();
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000187B4 File Offset: 0x000169B4
		public int wgnAONpkIEXkoTKPvuHuqNIPoOEL
		{
			get
			{
				return this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0004F034 File Offset: 0x0004D234
		public void XDkWtdIRpYmqsRLMnYYZFeZOYzGh(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Exact))
				{
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].gxOjfQMnwQucXEtioEavKZpGQMfv = A_1.rewiredId;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].iUUIJuQriZlcfaqsuHUjuDtbEqjJ = A_1.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].xghAGHfzxoBUnEfHHbvanpQUMJmiA = A_1.xghAGHfzxoBUnEfHHbvanpQUMJmiA;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].imPLhtjrmTZjBwVizOAOtvxnHHyA = A_1.inputManagerId;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].QYtYwZENIByDpeqZtcqMNaFMSqj = A_1.QYtYwZENIByDpeqZtcqMNaFMSqj;
					this.jceCPGakghWzhNGryBCwgNPcNqsTA(A_1.rewiredId, i);
					return;
				}
			}
			this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Add(new YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN
			{
				gxOjfQMnwQucXEtioEavKZpGQMfv = A_1.rewiredId,
				iUUIJuQriZlcfaqsuHUjuDtbEqjJ = A_1.xFriKGGAzFSCBgnOcNRldoiBuQKhB,
				xghAGHfzxoBUnEfHHbvanpQUMJmiA = A_1.xghAGHfzxoBUnEfHHbvanpQUMJmiA,
				imPLhtjrmTZjBwVizOAOtvxnHHyA = A_1.inputManagerId,
				QYtYwZENIByDpeqZtcqMNaFMSqj = A_1.QYtYwZENIByDpeqZtcqMNaFMSqj
			});
			this.jceCPGakghWzhNGryBCwgNPcNqsTA(A_1.rewiredId, this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count - 1);
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0004F164 File Offset: 0x0004D364
		public bool oirkpidGrGGBVBwILhlOiBoRmAJx(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA A_2)
		{
			int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, A_2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000187C1 File Offset: 0x000169C1
		public IEnumerable<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN> EwuVocvtFhGmFmtGkdWPubhJEtWi(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA A_2)
		{
			int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, A_2))
				{
					yield return this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0004F1A4 File Offset: 0x0004D3A4
		public int oduEuuzBeozCZJTpbQBXwPaWLmhB(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN A_1)
		{
			int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i] == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0004F1DC File Offset: 0x0004D3DC
		private void jceCPGakghWzhNGryBCwgNPcNqsTA(int A_1, int A_2)
		{
			for (int i = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count - 1; i >= 0; i--)
			{
				if (i != A_2 && this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].gxOjfQMnwQucXEtioEavKZpGQMfv == A_1)
				{
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.RemoveAt(i);
				}
			}
		}

		// Token: 0x040006E2 RID: 1762
		private List<YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.KUPPMKBJVcntRvadRXErJkJzMoPN> HLqYFnrOrcGyIqtNUbujVtjuCbbY;

		// Token: 0x02000101 RID: 257
		public enum dpyelWbjZRjaPjndFkLNtGcCMaqeA
		{
			// Token: 0x040006E4 RID: 1764
			Exact,
			// Token: 0x040006E5 RID: 1765
			Approximate
		}

		// Token: 0x02000102 RID: 258
		public class KUPPMKBJVcntRvadRXErJkJzMoPN
		{
			// Token: 0x06000937 RID: 2359 RVA: 0x0004F228 File Offset: 0x0004D428
			public bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(YxBulKbqXQJRJgbBZSGWbWnnYrTC.ZGgiFkBQJFqeiFJZznNTGIETOIgQ A_1, YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA A_2)
			{
				if (A_1.rewiredId == this.gxOjfQMnwQucXEtioEavKZpGQMfv)
				{
					return true;
				}
				if ((!string.IsNullOrEmpty(this.QYtYwZENIByDpeqZtcqMNaFMSqj) || !string.IsNullOrEmpty(A_1.QYtYwZENIByDpeqZtcqMNaFMSqj)) && !string.Equals(this.QYtYwZENIByDpeqZtcqMNaFMSqj, A_1.QYtYwZENIByDpeqZtcqMNaFMSqj, 4))
				{
					return false;
				}
				if (A_2 == YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Exact)
				{
					return this.xghAGHfzxoBUnEfHHbvanpQUMJmiA == A_1.xghAGHfzxoBUnEfHHbvanpQUMJmiA && this.iUUIJuQriZlcfaqsuHUjuDtbEqjJ == A_1.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
				}
				if (A_2 == YxBulKbqXQJRJgbBZSGWbWnnYrTC.ISjIKXPPPapxRpvuMGPFgLLUjjtS.dpyelWbjZRjaPjndFkLNtGcCMaqeA.Approximate)
				{
					return this.iUUIJuQriZlcfaqsuHUjuDtbEqjJ == A_1.xFriKGGAzFSCBgnOcNRldoiBuQKhB;
				}
				throw new NotImplementedException();
			}

			// Token: 0x040006E6 RID: 1766
			public int gxOjfQMnwQucXEtioEavKZpGQMfv;

			// Token: 0x040006E7 RID: 1767
			public int xghAGHfzxoBUnEfHHbvanpQUMJmiA;

			// Token: 0x040006E8 RID: 1768
			public string iUUIJuQriZlcfaqsuHUjuDtbEqjJ;

			// Token: 0x040006E9 RID: 1769
			public int imPLhtjrmTZjBwVizOAOtvxnHHyA;

			// Token: 0x040006EA RID: 1770
			public string QYtYwZENIByDpeqZtcqMNaFMSqj;
		}
	}
}
