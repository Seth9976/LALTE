using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Rewired;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.InputSources.SDL2;
using Rewired.Interfaces;
using Rewired.Utils;

// Token: 0x020001EA RID: 490
internal class lDwGIfkASjrbBwtjZMMAtUPuNQdgA : PlatformInputManager
{
	// Token: 0x06001771 RID: 6001 RVA: 0x0007946C File Offset: 0x0007766C
	public lDwGIfkASjrbBwtjZMMAtUPuNQdgA(ConfigVars A_1, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_2, Func<int> A_3, bool A_4, bool A_5, bool A_6)
	{
		try
		{
			this.VnmmjYFpKKNjbFQmYemlTCcWNYVg = A_2;
			this.UlVKSjvJNewvqEIUVMoLrWDFiTpL = A_3;
			this.BDAcyKxskvXXMYQVCgFDISVQMfEN = A_4;
			this.lrItnqRouibOxdvhipkvMioKfiBCA = A_5;
			this.APfgLufUXZxhyvcFDpXTaQTccxmEb = A_6;
			this.cXEkpRTOpvcdAAiKYFUsbsMRCNJk = this;
			this.lbgElRDstpGLBfPKnzuDSMRuLeIbA = new SDL2InputSource(A_1.updateLoop, A_4, A_4, A_5, A_6);
			this.gLewQicHKRzcwLVguIMGNytgzUOL = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
			this.lbgElRDstpGLBfPKnzuDSMRuLeIbA.DeviceChangedEvent += new Action(this.dIbAZcdvhWMVPuCbLRJXuzYzHLbx);
		}
		catch (Exception)
		{
			this.OnDestroy();
			throw;
		}
	}

	// Token: 0x17000515 RID: 1301
	// (get) Token: 0x06001772 RID: 6002 RVA: 0x000227A3 File Offset: 0x000209A3
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			return this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
		}
	}

	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x06001773 RID: 6003 RVA: 0x000227AB File Offset: 0x000209AB
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this.cXEkpRTOpvcdAAiKYFUsbsMRCNJk;
		}
	}

	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x06001774 RID: 6004 RVA: 0x000227B3 File Offset: 0x000209B3
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return this.lbgElRDstpGLBfPKnzuDSMRuLeIbA;
		}
	}

	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x06001775 RID: 6005 RVA: 0x000227BB File Offset: 0x000209BB
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			return InputSource.SDL2;
		}
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x000227BF File Offset: 0x000209BF
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
		{
			this.fBGufrXFKkbPovkbWTiJhyOVUpxJ = new lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ();
			this.eEQZFvdEwxCDgpPhghaIdNFXpejWA();
		}
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x0007950C File Offset: 0x0007770C
	[CustomObfuscation(rename = false)]
	public override void Update(UpdateLoopType updateLoop)
	{
		if (this.lbgElRDstpGLBfPKnzuDSMRuLeIbA != null)
		{
			this.lbgElRDstpGLBfPKnzuDSMRuLeIbA.Update();
		}
		if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
		{
			if (this.bbMcCABNdPULEUjKOCipSBSTBOyAA)
			{
				this.eYlvPYGBBYzYcJyRJGhkgMayBFux();
			}
			if (this.lbgElRDstpGLBfPKnzuDSMRuLeIbA != null)
			{
				for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
				{
					lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i];
					if (lfYQixYhkPpSNZdsahrvPwsDYhxg != null)
					{
						lfYQixYhkPpSNZdsahrvPwsDYhxg.nUOYpiiUKIotbOtcaxBnfOogqSbW.Update(updateLoop);
					}
				}
				this.lbgElRDstpGLBfPKnzuDSMRuLeIbA.UpdateDevices(updateLoop);
			}
			this.TMxNiWkzBSieGplKtHKuLlHryDuE();
			if (this.lbgElRDstpGLBfPKnzuDSMRuLeIbA != null)
			{
				this.lbgElRDstpGLBfPKnzuDSMRuLeIbA.UpdateFinished();
				for (int j = 0; j < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; j++)
				{
					lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg2 = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j];
					if (lfYQixYhkPpSNZdsahrvPwsDYhxg2 != null)
					{
						lfYQixYhkPpSNZdsahrvPwsDYhxg2.nUOYpiiUKIotbOtcaxBnfOogqSbW.UpdateFinished();
					}
				}
			}
		}
		bool flag = this.lrItnqRouibOxdvhipkvMioKfiBCA;
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x000795D4 File Offset: 0x000777D4
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV != null)
		{
			int count = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i] != null)
				{
					BxzEMjMPxoNSUJBHkRKZnLtSFddQ nUOYpiiUKIotbOtcaxBnfOogqSbW = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].nUOYpiiUKIotbOtcaxBnfOogqSbW;
					if (nUOYpiiUKIotbOtcaxBnfOogqSbW != null)
					{
						nUOYpiiUKIotbOtcaxBnfOogqSbW.xnQjItBjnJvoNuOmcElmpwqeKadr();
					}
				}
			}
		}
		if (this.lbgElRDstpGLBfPKnzuDSMRuLeIbA != null)
		{
			this.lbgElRDstpGLBfPKnzuDSMRuLeIbA.Dispose();
		}
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x000227DA File Offset: 0x000209DA
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.gLewQicHKRzcwLVguIMGNytgzUOL;
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x00079640 File Offset: 0x00077840
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int inputManagerId, ControllerDataUpdater data)
	{
		if (!this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
		{
			return;
		}
		for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].inputManagerId == inputManagerId)
			{
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].FillData(data);
				return;
			}
		}
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x000227E2 File Offset: 0x000209E2
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
		if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
		{
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		}
		if (this._SystemDeviceConnectedEvent != null)
		{
			this._SystemDeviceConnectedEvent.Invoke();
		}
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x00022806 File Offset: 0x00020A06
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
		if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
		{
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		}
		if (this._SystemDeviceDisconnectedEvent != null)
		{
			this._SystemDeviceDisconnectedEvent.Invoke();
		}
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0002282A File Offset: 0x00020A2A
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
		bool bdacyKxskvXXMYQVCgFDISVQMfEN = this.BDAcyKxskvXXMYQVCgFDISVQMfEN;
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x0001534B File Offset: 0x0001354B
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		return null;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x0001534B File Offset: 0x0001354B
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		return null;
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x00022833 File Offset: 0x00020A33
	private void eEQZFvdEwxCDgpPhghaIdNFXpejWA()
	{
		this.eEQZFvdEwxCDgpPhghaIdNFXpejWA(this.rLSAMwunNEHolDTGmFuNNOlSnwFy());
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x00079690 File Offset: 0x00077890
	private void eEQZFvdEwxCDgpPhghaIdNFXpejWA(IList<BxzEMjMPxoNSUJBHkRKZnLtSFddQ> A_1)
	{
		int num = 0;
		List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> list = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV;
		int dvQFvJCEeJLWmaxBypKjhwiIrqhfb = this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
		this.iSTjeGCfVygFUgOZOXyTsxQPTSiV = new List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg>();
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (A_1[i] != null)
			{
				BxzEMjMPxoNSUJBHkRKZnLtSFddQ bxzEMjMPxoNSUJBHkRKZnLtSFddQ = A_1[i];
				lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = new lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg(this.VnmmjYFpKKNjbFQmYemlTCcWNYVg);
				lfYQixYhkPpSNZdsahrvPwsDYhxg.nUOYpiiUKIotbOtcaxBnfOogqSbW = bxzEMjMPxoNSUJBHkRKZnLtSFddQ;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.WkcgIkutYFBExYvfENXfFgIcuRys = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.OcpwBSAbdCvKpxKECzEKFBtunGPS;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.bILGELgzWAcHrqgpiSemOWkYEYgGA = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.aIWgnQTQbbGoxECSKHbcLqinLgZk;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.cYlSikivReuEbpwKiXNaSazvYBVe = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.naGFsbILprWrhqPDjVlXyeUvYTEg;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.jSInFgIqAEzryjkNVxBboZYUAWHm = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.DnPArWkhTlntjcfIkXbebNiejeGvB;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.LRHglKcJIkjcRnZGpubRXPvWqLOH = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.fmJkQyTePSdMyJeFeBlXGzxGqALOB;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.fglzmfEOoyPgfuHMnpMozEEojdev = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.dVjLpKNUypHEvogEQCWFianFcbonA;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.aRMoELaYPkFIyAeMShirkDsnKcIl = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.QxcBjkVdzwOZDZSpJbifIbKyvPZL;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.WDAEpZIFeALCeNnHgeYcDKJmJSHh = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.FxRKQrUqHGDknsUORbTIHTXSPfehA;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.LHBxYsXBLidFtkItFCQHFIRiEKohB = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.GWluVYiDjHIWaNzUilcUZQMYFgDV;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.AvoSnKXNIKIhHipZNqbPoBVMMcse = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.FouqaXbPMLmGivWDAvgiaVPvsZqm;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.trqvbPOQZiaNurSCpwvqndxZUAZO = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.xSubzsGMLBCSbeTBOejxbasWJVtw;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.vSKFHYiNcCmARqVpQSnTOyoSNowoA = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.MPZfcVAdhGjaAgfLkcYmIonukbFWb;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.GzeYHHhqJNVYMsMYvRwMWRcFLmVi = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.ONaPEsEGQuuMZfsLmKEnnjNpemsy;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.JjyYZxEmBMlrNGnbVBDMcREoRquh = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.wXrBYrNVuzCzBtTNIeRMDowSydhz;
				lfYQixYhkPpSNZdsahrvPwsDYhxg.extension = bxzEMjMPxoNSUJBHkRKZnLtSFddQ.CfqeGZZhvleBydCMwhPRJdEFouaF;
				bxzEMjMPxoNSUJBHkRKZnLtSFddQ.wjeWXzstyksmApabdBSDgCktNyvUA();
				lfYQixYhkPpSNZdsahrvPwsDYhxg.CekXrqooVHBsNZKJTZmcznqylLfJ();
				this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Add(lfYQixYhkPpSNZdsahrvPwsDYhxg);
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
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x0007985C File Offset: 0x00077A5C
	private void TMxNiWkzBSieGplKtHKuLlHryDuE()
	{
		for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
		{
			lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i];
			if (lfYQixYhkPpSNZdsahrvPwsDYhxg != null)
			{
				lfYQixYhkPpSNZdsahrvPwsDYhxg.Update();
			}
		}
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x00079890 File Offset: 0x00077A90
	private bool emgCbjBNoDsOHoKSkqlfVDdCiEAT(nUdBqtJyPoWLYaUJYegHOzNtKdED A_1)
	{
		bool flag;
		try
		{
			flag = A_1.XTONHzsBgNGmPYNPAbozfyuvzXCsA();
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x00022841 File Offset: 0x00020A41
	private IList<BxzEMjMPxoNSUJBHkRKZnLtSFddQ> rLSAMwunNEHolDTGmFuNNOlSnwFy()
	{
		return this.lbgElRDstpGLBfPKnzuDSMRuLeIbA.GetJoysticks<BxzEMjMPxoNSUJBHkRKZnLtSFddQ>();
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x000798BC File Offset: 0x00077ABC
	private void cDLGDxfahLaMxbDRGKhOQlELxjHsA(int A_1, int A_2, List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_3, List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_4)
	{
		if (A_2 > 0)
		{
			A_4.Sort(new Comparison<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg>(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg.wRuQrEScVnoTvbEPoxAYeTQRlDTg));
		}
		if (A_1 > 0 && A_2 > 0)
		{
			this.egPkQaUvIFqjLaeADBTiUnnDCojp(A_2, A_4, A_1, A_3, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Exact);
			this.egPkQaUvIFqjLaeADBTiUnnDCojp(A_2, A_4, A_1, A_3, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Approximate);
		}
		this.mtRtYVyWzojkCMOqybQcgPlQxzyn(A_2, A_4, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Exact);
		this.mtRtYVyWzojkCMOqybQcgPlQxzyn(A_2, A_4, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Approximate);
		for (int i = 0; i < A_2; i++)
		{
			lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = A_4[i];
			if (lfYQixYhkPpSNZdsahrvPwsDYhxg != null && lfYQixYhkPpSNZdsahrvPwsDYhxg.inputManagerId < 0)
			{
				lfYQixYhkPpSNZdsahrvPwsDYhxg.inputManagerId = this.FPtRPdpElsjxWHjfIsrZwHGsIEXEA(A_4);
				lfYQixYhkPpSNZdsahrvPwsDYhxg.rewiredId = this.UlVKSjvJNewvqEIUVMoLrWDFiTpL.Invoke();
				this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(lfYQixYhkPpSNZdsahrvPwsDYhxg);
			}
		}
		A_4.Sort(new Comparison<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg>(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg.aOKemUfgfVUPIogjrSqwOAQQdmGB));
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x00079978 File Offset: 0x00077B78
	private void ZJmKzYAcBWFLbnUOkfAaIcxiDSRKA(List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_1, int A_2, int A_3)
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

	// Token: 0x06001787 RID: 6023 RVA: 0x000799C4 File Offset: 0x00077BC4
	private bool BABUsasDLArOPNfCHssPFaxvSONk(List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_1, int A_2)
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

	// Token: 0x06001788 RID: 6024 RVA: 0x00079A00 File Offset: 0x00077C00
	private int FPtRPdpElsjxWHjfIsrZwHGsIEXEA(List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_1)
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

	// Token: 0x06001789 RID: 6025 RVA: 0x00079A4C File Offset: 0x00077C4C
	private bool HBUSdMvhHdLRWhnxObuTBxwzYTeY(List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_1, int A_2)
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

	// Token: 0x0600178A RID: 6026 RVA: 0x00079A84 File Offset: 0x00077C84
	private void egPkQaUvIFqjLaeADBTiUnnDCojp(int A_1, List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_2, int A_3, List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_4, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB A_5)
	{
		int num = ((A_5 == lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Exact) ? 2 : 1);
		for (int i = 0; i < A_1; i++)
		{
			lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = A_2[i];
			if (lfYQixYhkPpSNZdsahrvPwsDYhxg != null && lfYQixYhkPpSNZdsahrvPwsDYhxg.inputManagerId < 0)
			{
				for (int j = 0; j < A_3; j++)
				{
					lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg2 = A_4[j];
					if (lfYQixYhkPpSNZdsahrvPwsDYhxg2 != null && !this.HBUSdMvhHdLRWhnxObuTBxwzYTeY(A_2, lfYQixYhkPpSNZdsahrvPwsDYhxg2.rewiredId) && lfYQixYhkPpSNZdsahrvPwsDYhxg.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(lfYQixYhkPpSNZdsahrvPwsDYhxg2) >= num)
					{
						lfYQixYhkPpSNZdsahrvPwsDYhxg.MAKHruUSHOCMJiFapEPZiybAMfgD(lfYQixYhkPpSNZdsahrvPwsDYhxg2);
						this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(lfYQixYhkPpSNZdsahrvPwsDYhxg);
					}
				}
			}
		}
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x00079B04 File Offset: 0x00077D04
	private void mtRtYVyWzojkCMOqybQcgPlQxzyn(int A_1, List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_2, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB A_3)
	{
		for (int i = 0; i < A_1; i++)
		{
			lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = A_2[i];
			if (lfYQixYhkPpSNZdsahrvPwsDYhxg != null && lfYQixYhkPpSNZdsahrvPwsDYhxg.inputManagerId < 0)
			{
				lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.egPptTVJUpRPIawJhwYFHTaCPiAW egPptTVJUpRPIawJhwYFHTaCPiAW = null;
				foreach (lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.egPptTVJUpRPIawJhwYFHTaCPiAW egPptTVJUpRPIawJhwYFHTaCPiAW2 in this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.EwuVocvtFhGmFmtGkdWPubhJEtWi(lfYQixYhkPpSNZdsahrvPwsDYhxg, A_3))
				{
					if (!this.HBUSdMvhHdLRWhnxObuTBxwzYTeY(A_2, egPptTVJUpRPIawJhwYFHTaCPiAW2.gxOjfQMnwQucXEtioEavKZpGQMfv) && egPptTVJUpRPIawJhwYFHTaCPiAW2.imPLhtjrmTZjBwVizOAOtvxnHHyA >= 0)
					{
						egPptTVJUpRPIawJhwYFHTaCPiAW = egPptTVJUpRPIawJhwYFHTaCPiAW2;
						break;
					}
				}
				if (egPptTVJUpRPIawJhwYFHTaCPiAW != null)
				{
					int num = egPptTVJUpRPIawJhwYFHTaCPiAW.imPLhtjrmTZjBwVizOAOtvxnHHyA;
					if (!this.BABUsasDLArOPNfCHssPFaxvSONk(A_2, num))
					{
						num = this.FPtRPdpElsjxWHjfIsrZwHGsIEXEA(A_2);
						egPptTVJUpRPIawJhwYFHTaCPiAW.imPLhtjrmTZjBwVizOAOtvxnHHyA = num;
					}
					lfYQixYhkPpSNZdsahrvPwsDYhxg.inputManagerId = num;
					lfYQixYhkPpSNZdsahrvPwsDYhxg.rewiredId = egPptTVJUpRPIawJhwYFHTaCPiAW.gxOjfQMnwQucXEtioEavKZpGQMfv;
					this.fBGufrXFKkbPovkbWTiJhyOVUpxJ.XDkWtdIRpYmqsRLMnYYZFeZOYzGh(lfYQixYhkPpSNZdsahrvPwsDYhxg);
				}
			}
		}
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x00079BE8 File Offset: 0x00077DE8
	private void eYlvPYGBBYzYcJyRJGhkgMayBFux()
	{
		IList<BxzEMjMPxoNSUJBHkRKZnLtSFddQ> list = this.rLSAMwunNEHolDTGmFuNNOlSnwFy();
		this.eEQZFvdEwxCDgpPhghaIdNFXpejWA(list);
		this.bbMcCABNdPULEUjKOCipSBSTBOyAA = false;
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x00079C0C File Offset: 0x00077E0C
	private bool FvRTDiDvPgdrEIwCTpErxHrvfdmC(IList<BxzEMjMPxoNSUJBHkRKZnLtSFddQ> A_1)
	{
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (A_1[i] != null && !this.UoiugGpIqCdSZbUzOcPlApYbKvDdB(A_1[i].OcpwBSAbdCvKpxKECzEKFBtunGPS))
			{
				return true;
			}
		}
		int count2 = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count;
		for (int j = 0; j < count2; j++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j] != null && !this.johTbsjOsnZrEuMarnPnjgjkxEiE(A_1, this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[j].WkcgIkutYFBExYvfENXfFgIcuRys))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x00079C90 File Offset: 0x00077E90
	private bool UoiugGpIqCdSZbUzOcPlApYbKvDdB(Guid A_1)
	{
		int count = this.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i] != null && this.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i].WkcgIkutYFBExYvfENXfFgIcuRys == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x00079CE0 File Offset: 0x00077EE0
	private bool johTbsjOsnZrEuMarnPnjgjkxEiE(IList<BxzEMjMPxoNSUJBHkRKZnLtSFddQ> A_1, Guid A_2)
	{
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			if (A_1[i] != null && A_1[i].OcpwBSAbdCvKpxKECzEKFBtunGPS == A_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x00079D20 File Offset: 0x00077F20
	private void xpQsVkEffxIEPbBxqkpkwmNZmUow(List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_1, List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> A_2, bool A_3)
	{
		if (A_1 == null)
		{
			return;
		}
		int num = ((A_1 != null) ? A_1.Count : 0);
		int num2 = ((A_2 != null) ? A_2.Count : 0);
		for (int i = 0; i < num; i++)
		{
			lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg = A_1[i];
			if (lfYQixYhkPpSNZdsahrvPwsDYhxg != null)
			{
				bool flag = false;
				if (A_2 != null)
				{
					for (int j = 0; j < num2; j++)
					{
						lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg lfYQixYhkPpSNZdsahrvPwsDYhxg2 = A_2[j];
						if (lfYQixYhkPpSNZdsahrvPwsDYhxg2 != null && lfYQixYhkPpSNZdsahrvPwsDYhxg.WkcgIkutYFBExYvfENXfFgIcuRys == lfYQixYhkPpSNZdsahrvPwsDYhxg2.WkcgIkutYFBExYvfENXfFgIcuRys)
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

	// Token: 0x06001791 RID: 6033 RVA: 0x0002284E File Offset: 0x00020A4E
	private void TFeSlEUbTlXAQYHKPWUvKpNoDnsM(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1, bool A_2)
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

	// Token: 0x06001792 RID: 6034 RVA: 0x00022886 File Offset: 0x00020A86
	private void dIbAZcdvhWMVPuCbLRJXuzYzHLbx()
	{
		if (this.BDAcyKxskvXXMYQVCgFDISVQMfEN)
		{
			this.bbMcCABNdPULEUjKOCipSBSTBOyAA = true;
		}
		this.SystemDeviceConnected();
	}

	// Token: 0x04000EB4 RID: 3764
	internal const bool QEWnHCfXKbWCeTnFnouFzkvnlpDD = true;

	// Token: 0x04000EB5 RID: 3765
	private IInputSource lbgElRDstpGLBfPKnzuDSMRuLeIbA;

	// Token: 0x04000EB6 RID: 3766
	private List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg> iSTjeGCfVygFUgOZOXyTsxQPTSiV;

	// Token: 0x04000EB7 RID: 3767
	private int DvQFvJCEeJLWmaxBypKjhwiIrqhfb;

	// Token: 0x04000EB8 RID: 3768
	private lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ fBGufrXFKkbPovkbWTiJhyOVUpxJ;

	// Token: 0x04000EB9 RID: 3769
	private bool bbMcCABNdPULEUjKOCipSBSTBOyAA;

	// Token: 0x04000EBA RID: 3770
	private Action<int, ControllerDataUpdater> gLewQicHKRzcwLVguIMGNytgzUOL;

	// Token: 0x04000EBB RID: 3771
	private PlatformInputManager cXEkpRTOpvcdAAiKYFUsbsMRCNJk;

	// Token: 0x04000EBC RID: 3772
	private readonly bool BDAcyKxskvXXMYQVCgFDISVQMfEN;

	// Token: 0x04000EBD RID: 3773
	private readonly bool lrItnqRouibOxdvhipkvMioKfiBCA;

	// Token: 0x04000EBE RID: 3774
	private readonly bool APfgLufUXZxhyvcFDpXTaQTccxmEb;

	// Token: 0x04000EBF RID: 3775
	private readonly Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> VnmmjYFpKKNjbFQmYemlTCcWNYVg;

	// Token: 0x04000EC0 RID: 3776
	private readonly Func<int> UlVKSjvJNewvqEIUVMoLrWDFiTpL;

	// Token: 0x020001EB RID: 491
	private class LfYQixYhkPpSNZdsahrvPwsDYhxg : IInputManagerJoystick, IInputManagerJoystickPublic
	{
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x0002289D File Offset: 0x00020A9D
		// (set) Token: 0x06001794 RID: 6036 RVA: 0x000228A5 File Offset: 0x00020AA5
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

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x000228AE File Offset: 0x00020AAE
		// (set) Token: 0x06001796 RID: 6038 RVA: 0x000228B6 File Offset: 0x00020AB6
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

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x000228BF File Offset: 0x00020ABF
		[CustomObfuscation(rename = false)]
		public string name
		{
			get
			{
				return this.dbVLpqPzpIPMrEAWCDPeEIBOFnKp;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x00079DB4 File Offset: 0x00077FB4
		[CustomObfuscation(rename = false)]
		public long? systemId
		{
			get
			{
				if (this.sKhvTTZIufEdoDZboFYwalzeSdncA < 0)
				{
					return default(long?);
				}
				return new long?((long)this.sKhvTTZIufEdoDZboFYwalzeSdncA);
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x00012B63 File Offset: 0x00010D63
		[CustomObfuscation(rename = false)]
		public int unityId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600179A RID: 6042 RVA: 0x000228C7 File Offset: 0x00020AC7
		[CustomObfuscation(rename = false)]
		public Guid instanceGuid
		{
			get
			{
				return this.WkcgIkutYFBExYvfENXfFgIcuRys;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x000228CF File Offset: 0x00020ACF
		[CustomObfuscation(rename = false)]
		public Guid persistentGuid
		{
			get
			{
				return this.instanceGuid;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x0600179C RID: 6044 RVA: 0x000228D7 File Offset: 0x00020AD7
		// (set) Token: 0x0600179D RID: 6045 RVA: 0x000228DF File Offset: 0x00020ADF
		[CustomObfuscation(rename = false)]
		public Controller.Extension extension { get; set; }

		// Token: 0x0600179E RID: 6046 RVA: 0x000228E8 File Offset: 0x00020AE8
		[CustomObfuscation(rename = false)]
		public void SetVibration(float amount, int motorIndex)
		{
			this.nUOYpiiUKIotbOtcaxBnfOogqSbW.WoxVSWfAVFvbZxLTAsGXvBfvIsUs(motorIndex, amount, false);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00011D31 File Offset: 0x0000FF31
		[CustomObfuscation(rename = false)]
		public void StopVibration()
		{
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x000228F8 File Offset: 0x00020AF8
		public LfYQixYhkPpSNZdsahrvPwsDYhxg(Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_1)
		{
			this.VnmmjYFpKKNjbFQmYemlTCcWNYVg = A_1;
			this.sKhvTTZIufEdoDZboFYwalzeSdncA = -1;
			this.jZYwilpkjmPeixqrDbqOmITkArVs = -1;
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00079DE0 File Offset: 0x00077FE0
		public void CekXrqooVHBsNZKJTZmcznqylLfJ()
		{
			this.mgxhPQIZdhjHgxvaCSatamoSUDZX = MiscTools.CreateGuidHashSHA1(this.bILGELgzWAcHrqgpiSemOWkYEYgGA + this.jSInFgIqAEzryjkNVxBboZYUAWHm.ToProductGuid().ToString());
			this.MlmugNmcfQfNyJngcwGIdVNofMBr = this.LHBxYsXBLidFtkItFCQHFIRiEKohB;
			this.TnvfZpHCWtDGxizxJORUtzkdmKYN = this.AvoSnKXNIKIhHipZNqbPoBVMMcse + this.trqvbPOQZiaNurSCpwvqndxZUAZO * 8;
			this.jFLbtXlruTSdjJGSPomDWDfHSBJs();
			this.jhJNxiBmRBJvbXNXBgisvfmMZrBP = this.jFRrwseBEkEHprWciuqausBhNhMQ.hardwareMapIdentifier.guid;
			this.dbVLpqPzpIPMrEAWCDPeEIBOFnKp = this.jFRrwseBEkEHprWciuqausBhNhMQ.controllerName;
			this.CHDvcVLKnpVBDmGTZiLgGqqWgdYP = this.jhJNxiBmRBJvbXNXBgisvfmMZrBP == Guid.Empty;
			this.dHMTFwIpueAPudQStdmgbEdpOMTuA = new float[this.MlmugNmcfQfNyJngcwGIdVNofMBr];
			this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA = new bool[this.TnvfZpHCWtDGxizxJORUtzkdmKYN];
			this.Update();
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00079EB0 File Offset: 0x000780B0
		public void MAKHruUSHOCMJiFapEPZiybAMfgD(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.sKhvTTZIufEdoDZboFYwalzeSdncA = A_1.sKhvTTZIufEdoDZboFYwalzeSdncA;
			this.jZYwilpkjmPeixqrDbqOmITkArVs = A_1.jZYwilpkjmPeixqrDbqOmITkArVs;
			for (int i = 0; i < MathTools.Min(this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA.Length, A_1.XzeBQDpDOtEQzGBDRxriHJPDpBDYA.Length); i++)
			{
				this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i] = A_1.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i];
			}
			for (int j = 0; j < MathTools.Min(this.dHMTFwIpueAPudQStdmgbEdpOMTuA.Length, A_1.dHMTFwIpueAPudQStdmgbEdpOMTuA.Length); j++)
			{
				this.dHMTFwIpueAPudQStdmgbEdpOMTuA[j] = A_1.dHMTFwIpueAPudQStdmgbEdpOMTuA[j];
			}
			this.lXFeftKlnwmQRDmrieJBndoYLgDk = A_1.lXFeftKlnwmQRDmrieJBndoYLgDk;
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00022915 File Offset: 0x00020B15
		[CustomObfuscation(rename = false)]
		public void Update()
		{
			this.sfKBwtebnTKqNcSqLPmtrdYBGwkm();
			this.RTcZLuNiNXGOovzixFVWmhqOQbjJ();
			if (!this.lXFeftKlnwmQRDmrieJBndoYLgDk && this.nUOYpiiUKIotbOtcaxBnfOogqSbW.XRTbTtKmlopWApGOZpqvoWcCPepNA)
			{
				this.lXFeftKlnwmQRDmrieJBndoYLgDk = true;
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00079F48 File Offset: 0x00078148
		[CustomObfuscation(rename = false)]
		public void FillData(ControllerDataUpdater dataUpdater)
		{
			if (this.MlmugNmcfQfNyJngcwGIdVNofMBr != dataUpdater.axisCount || this.TnvfZpHCWtDGxizxJORUtzkdmKYN != dataUpdater.buttonCount)
			{
				throw new Exception("This controller signature does not match the data object!");
			}
			for (int i = 0; i < this.MlmugNmcfQfNyJngcwGIdVNofMBr; i++)
			{
				dataUpdater.axisValues[i] = this.dHMTFwIpueAPudQStdmgbEdpOMTuA[i];
			}
			for (int j = 0; j < this.TnvfZpHCWtDGxizxJORUtzkdmKYN; j++)
			{
				dataUpdater.buttonValues[j] = this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[j];
			}
			if (this.lXFeftKlnwmQRDmrieJBndoYLgDk && !dataUpdater.hasReceivedInput)
			{
				dataUpdater.hasReceivedInput = true;
			}
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00079FD8 File Offset: 0x000781D8
		public int kDrsWkMmAXAdaUqGRIoDPUeKTcGO(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1)
		{
			if (A_1.jZYwilpkjmPeixqrDbqOmITkArVs == this.jZYwilpkjmPeixqrDbqOmITkArVs)
			{
				return 2;
			}
			if (this.LHBxYsXBLidFtkItFCQHFIRiEKohB != A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB)
			{
				return 0;
			}
			if (this.AvoSnKXNIKIhHipZNqbPoBVMMcse != A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse)
			{
				return 0;
			}
			if (this.trqvbPOQZiaNurSCpwvqndxZUAZO != A_1.trqvbPOQZiaNurSCpwvqndxZUAZO)
			{
				return 0;
			}
			if (A_1.WkcgIkutYFBExYvfENXfFgIcuRys == this.WkcgIkutYFBExYvfENXfFgIcuRys)
			{
				return 2;
			}
			if (A_1.mgxhPQIZdhjHgxvaCSatamoSUDZX == this.mgxhPQIZdhjHgxvaCSatamoSUDZX)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0007A050 File Offset: 0x00078250
		private BridgedControllerHWInfo rYGrUGWkwnACWXhDrlkpjkLeMNll()
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo();
			this.KBygSLQpPSoGRcLtXqzDwknEfVyl(bridgedControllerHWInfo);
			return bridgedControllerHWInfo;
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0007A06C File Offset: 0x0007826C
		[CustomObfuscation(rename = false)]
		public BridgedController ToBridgedController()
		{
			BridgedController bridgedController = new BridgedController();
			this.KBygSLQpPSoGRcLtXqzDwknEfVyl(bridgedController);
			return bridgedController;
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0002293F File Offset: 0x00020B3F
		[CustomObfuscation(rename = false)]
		public ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs()
		{
			return new ControllerDisconnectedEventArgs(this.jZYwilpkjmPeixqrDbqOmITkArVs);
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0007A088 File Offset: 0x00078288
		private void sfKBwtebnTKqNcSqLPmtrdYBGwkm()
		{
			if (this.MlmugNmcfQfNyJngcwGIdVNofMBr <= 0)
			{
				return;
			}
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ.map.platform != InputPlatform.SDL2)
			{
				return;
			}
			HardwareJoystickMap.Platform_SDL2_Base.Axis[] axes_orig = ((HardwareJoystickMap.Platform_SDL2_Base)this.jFRrwseBEkEHprWciuqausBhNhMQ.map).Axes_orig;
			if (axes_orig == null)
			{
				return;
			}
			for (int i = 0; i < axes_orig.Length; i++)
			{
				this.nBItQHHUtwNzNgzKTsfnEZrVjunk(axes_orig[i], i);
			}
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0007A0E8 File Offset: 0x000782E8
		private void RTcZLuNiNXGOovzixFVWmhqOQbjJ()
		{
			if (this.TnvfZpHCWtDGxizxJORUtzkdmKYN <= 0)
			{
				return;
			}
			HardwareJoystickMap.Platform_SDL2_Base.Button[] buttons_orig = ((HardwareJoystickMap.Platform_SDL2_Base)this.jFRrwseBEkEHprWciuqausBhNhMQ.map).Buttons_orig;
			if (buttons_orig == null)
			{
				return;
			}
			for (int i = 0; i < buttons_orig.Length; i++)
			{
				this.fyRvUsIPaJdAoJPqcqBDGhcqnHzM(buttons_orig[i], i);
			}
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0002294C File Offset: 0x00020B4C
		private void nBItQHHUtwNzNgzKTsfnEZrVjunk(HardwareJoystickMap.Platform_SDL2_Base.Axis A_1, int A_2)
		{
			if (A_2 >= this.MlmugNmcfQfNyJngcwGIdVNofMBr)
			{
				throw new Exception("Number of axes in hardware map does not match number of axes found in controller!");
			}
			this.dHMTFwIpueAPudQStdmgbEdpOMTuA[A_2] = this.cxXCmhMcdojLErRUUhYxgIQZuqfj(A_1);
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x00022971 File Offset: 0x00020B71
		private void fyRvUsIPaJdAoJPqcqBDGhcqnHzM(HardwareJoystickMap.Platform_SDL2_Base.Button A_1, int A_2)
		{
			if (A_2 >= this.TnvfZpHCWtDGxizxJORUtzkdmKYN)
			{
				throw new Exception("Number of buttons in hardware map does not match number of buttons found in controller!");
			}
			this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[A_2] = this.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0007A134 File Offset: 0x00078334
		private float cxXCmhMcdojLErRUUhYxgIQZuqfj(HardwareJoystickMap.Platform_SDL2_Base.Axis A_1)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Axis)
			{
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis < 0 || sourceAxis >= this.LHBxYsXBLidFtkItFCQHFIRiEKohB || sourceAxis >= 56)
				{
					return 0f;
				}
				return this.nUOYpiiUKIotbOtcaxBnfOogqSbW.cxXCmhMcdojLErRUUhYxgIQZuqfj(sourceAxis);
			}
			else if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				int sourceButton = A_1.sourceButton;
				if (sourceButton < 0 || sourceButton >= this.AvoSnKXNIKIhHipZNqbPoBVMMcse || sourceButton >= 256)
				{
					return 0f;
				}
				if (!this.nUOYpiiUKIotbOtcaxBnfOogqSbW.WVQtuQyuxFzOOleDuDTkRIEzEuydA(sourceButton))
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
				if (A_1.sourceType != HardwareElementSourceTypeWithHat.Hat)
				{
					return 0f;
				}
				int sourceHat = A_1.sourceHat;
				if (sourceHat < 0 || sourceHat >= this.trqvbPOQZiaNurSCpwvqndxZUAZO || sourceHat >= 4)
				{
					return 0f;
				}
				int num2 = this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat);
				if (num2 < 0)
				{
					return 0f;
				}
				float num3;
				if (A_1.sourceHatDirection == AxisDirection.Horizontal)
				{
					num3 = this.RfPTAaTivNfydECwWtGeSqpXeXVB(num2, AxisDirection.Horizontal);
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
					num3 = this.RfPTAaTivNfydECwWtGeSqpXeXVB(num2, AxisDirection.Vertical);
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

		// Token: 0x060017AE RID: 6062 RVA: 0x0007A2A8 File Offset: 0x000784A8
		private bool WVQtuQyuxFzOOleDuDTkRIEzEuydA(HardwareJoystickMap.Platform_SDL2_Base.Button A_1)
		{
			if (A_1.sourceType == HardwareElementSourceTypeWithHat.Button)
			{
				if (A_1.ignoreIfButtonsActive)
				{
					for (int i = 0; i < A_1.ignoreIfButtonsActiveButtons.Length; i++)
					{
						if (this.nUOYpiiUKIotbOtcaxBnfOogqSbW.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.ignoreIfButtonsActiveButtons[i]))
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
						if (!this.nUOYpiiUKIotbOtcaxBnfOogqSbW.WVQtuQyuxFzOOleDuDTkRIEzEuydA(A_1.requiredButtons[j]))
						{
							return false;
						}
						flag = true;
					}
					return flag;
				}
				int sourceButton = A_1.sourceButton;
				return sourceButton >= 0 && sourceButton < this.AvoSnKXNIKIhHipZNqbPoBVMMcse && sourceButton < 256 && this.nUOYpiiUKIotbOtcaxBnfOogqSbW.WVQtuQyuxFzOOleDuDTkRIEzEuydA(sourceButton);
			}
			else
			{
				if (A_1.sourceType != HardwareElementSourceTypeWithHat.Axis)
				{
					if (A_1.sourceType == HardwareElementSourceTypeWithHat.Hat)
					{
						int sourceHat = A_1.sourceHat;
						if (sourceHat < 0 || sourceHat >= this.trqvbPOQZiaNurSCpwvqndxZUAZO || sourceHat >= 4)
						{
							return false;
						}
						switch (A_1.sourceHatDirection)
						{
						case HatDirection.Up:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 0, A_1.sourceHatType);
						case HatDirection.Right:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 2, A_1.sourceHatType);
						case HatDirection.Down:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 4, A_1.sourceHatType);
						case HatDirection.Left:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 6, A_1.sourceHatType);
						case HatDirection.UpRight:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 1, A_1.sourceHatType);
						case HatDirection.DownRight:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 3, A_1.sourceHatType);
						case HatDirection.DownLeft:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 5, A_1.sourceHatType);
						case HatDirection.UpLeft:
							return this.OSJNEMeVqNPMbZDWVeYhbPjYSwplA(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.xpvNKgZoqDYGRpRgGReXawEOFzfn(sourceHat), 7, A_1.sourceHatType);
						}
					}
					return false;
				}
				int sourceAxis = A_1.sourceAxis;
				if (sourceAxis <= 0 || sourceAxis >= this.LHBxYsXBLidFtkItFCQHFIRiEKohB || sourceAxis >= 56)
				{
					return false;
				}
				float num = this.nUOYpiiUKIotbOtcaxBnfOogqSbW.cxXCmhMcdojLErRUUhYxgIQZuqfj(sourceAxis);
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
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0007A4FC File Offset: 0x000786FC
		private bool OSJNEMeVqNPMbZDWVeYhbPjYSwplA(int A_1, int A_2, HatType A_3)
		{
			if (A_1 < 0)
			{
				return false;
			}
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ.isUnknownController && !InputTools.HandleForced4WayHatsOnUnknownControllers(A_2, ref A_3))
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

		// Token: 0x060017B0 RID: 6064 RVA: 0x0007A578 File Offset: 0x00078778
		private float RfPTAaTivNfydECwWtGeSqpXeXVB(int A_1, AxisDirection A_2)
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

		// Token: 0x060017B1 RID: 6065 RVA: 0x00022996 File Offset: 0x00020B96
		private ControlDeviceType qaGydZUnqWfZTnLikLXupmbIBdRL(rMVUiZPYshHLCbOmVTUOpFNCRPQf A_1)
		{
			if (A_1 == rMVUiZPYshHLCbOmVTUOpFNCRPQf.Joystick)
			{
				return ControlDeviceType.Joystick;
			}
			if (A_1 == rMVUiZPYshHLCbOmVTUOpFNCRPQf.Gamepad)
			{
				return ControlDeviceType.Gamepad;
			}
			if (A_1 == rMVUiZPYshHLCbOmVTUOpFNCRPQf.Keyboard)
			{
				return ControlDeviceType.Keyboard;
			}
			if (A_1 == rMVUiZPYshHLCbOmVTUOpFNCRPQf.Mouse)
			{
				return ControlDeviceType.Mouse;
			}
			return ControlDeviceType.Unknown;
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0007A5EC File Offset: 0x000787EC
		private void jFLbtXlruTSdjJGSPomDWDfHSBJs()
		{
			this.jFRrwseBEkEHprWciuqausBhNhMQ = this.VnmmjYFpKKNjbFQmYemlTCcWNYVg.Invoke(this.rYGrUGWkwnACWXhDrlkpjkLeMNll());
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ == null)
			{
				Logger.LogError("Default hardware map not found!");
				return;
			}
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ.useSystemName && !string.IsNullOrEmpty(this.cYlSikivReuEbpwKiXNaSazvYBVe))
			{
				string text = Regex.Replace(this.cYlSikivReuEbpwKiXNaSazvYBVe, "\\s+", " ");
				text = text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					this.jFRrwseBEkEHprWciuqausBhNhMQ.controllerName = text;
				}
			}
			this.MlmugNmcfQfNyJngcwGIdVNofMBr = this.jFRrwseBEkEHprWciuqausBhNhMQ.axisCount;
			this.TnvfZpHCWtDGxizxJORUtzkdmKYN = this.jFRrwseBEkEHprWciuqausBhNhMQ.buttonCount;
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0007A690 File Offset: 0x00078890
		private string vDGMrghiVDXEazmMkPklbFKlvTfp()
		{
			return InputTools.FormatHardwareIdentifierString(string.Format("{0}{1}{2}{3}{4}", new object[]
			{
				ReInput.currentPlatform.ToString(),
				this.nUOYpiiUKIotbOtcaxBnfOogqSbW.EdpfcSbnrDESWHucCzSeuAoooFolA,
				this.bILGELgzWAcHrqgpiSemOWkYEYgGA,
				this.LRHglKcJIkjcRnZGpubRXPvWqLOH,
				this.jSInFgIqAEzryjkNVxBboZYUAWHm.ToProductGuid()
			}));
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0007A708 File Offset: 0x00078908
		private void KBygSLQpPSoGRcLtXqzDwknEfVyl(BridgedControllerHWInfo A_1)
		{
			A_1.inputManagerSource = InputSource.SDL2;
			A_1.inputSource = this.nUOYpiiUKIotbOtcaxBnfOogqSbW.EdpfcSbnrDESWHucCzSeuAoooFolA;
			A_1.deviceType = this.qaGydZUnqWfZTnLikLXupmbIBdRL(this.aRMoELaYPkFIyAeMShirkDsnKcIl);
			A_1.hardwareIdentifier = this.vDGMrghiVDXEazmMkPklbFKlvTfp();
			A_1.hardwareAxisCount = this.LHBxYsXBLidFtkItFCQHFIRiEKohB;
			A_1.hardwareButtonCount = this.AvoSnKXNIKIhHipZNqbPoBVMMcse;
			A_1.hardwareHatCount = this.trqvbPOQZiaNurSCpwvqndxZUAZO;
			A_1.hw_productName = this.bILGELgzWAcHrqgpiSemOWkYEYgGA;
			A_1.hw_deviceGuid = this.WkcgIkutYFBExYvfENXfFgIcuRys;
			A_1.hw_productId = this.LRHglKcJIkjcRnZGpubRXPvWqLOH;
			A_1.hw_pidVid = this.jSInFgIqAEzryjkNVxBboZYUAWHm;
			A_1.hw_isBluetoothDevice = this.vSKFHYiNcCmARqVpQSnTOyoSNowoA;
			A_1.hw_bluetoothDeviceName = this.bILGELgzWAcHrqgpiSemOWkYEYgGA;
			A_1.hw_systemDeviceName = this.bILGELgzWAcHrqgpiSemOWkYEYgGA;
			A_1.hw_supportsVibration = this.GzeYHHhqJNVYMsMYvRwMWRcFLmVi;
			A_1.hw_isSDL2Gamepad = this.nUOYpiiUKIotbOtcaxBnfOogqSbW.QxcBjkVdzwOZDZSpJbifIbKyvPZL == rMVUiZPYshHLCbOmVTUOpFNCRPQf.Gamepad;
			A_1.hw_localVibrationMotorCount = this.JjyYZxEmBMlrNGnbVBDMcREoRquh;
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0007A7F0 File Offset: 0x000789F0
		private void KBygSLQpPSoGRcLtXqzDwknEfVyl(BridgedController A_1)
		{
			this.KBygSLQpPSoGRcLtXqzDwknEfVyl(A_1);
			A_1.sourceJoystick = this;
			A_1.gameHardwareMap = this.jFRrwseBEkEHprWciuqausBhNhMQ.ToGameHardwareControllerMap();
			A_1.instanceName = this.bILGELgzWAcHrqgpiSemOWkYEYgGA;
			A_1.productName = this.bILGELgzWAcHrqgpiSemOWkYEYgGA;
			A_1.axisCount = this.MlmugNmcfQfNyJngcwGIdVNofMBr;
			A_1.buttonCount = this.TnvfZpHCWtDGxizxJORUtzkdmKYN;
			A_1.unknownControllerHats = this.jGCJHcuDGMafYJQDSqMgkxLOAXWO();
			A_1.controllerTypeGuid = this.jhJNxiBmRBJvbXNXBgisvfmMZrBP;
			A_1.controllerExtension = this.extension;
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0007A870 File Offset: 0x00078A70
		private void ctmwtcbvaTWVXpFprimExlsmrOjN()
		{
			for (int i = 0; i < this.TnvfZpHCWtDGxizxJORUtzkdmKYN; i++)
			{
				this.XzeBQDpDOtEQzGBDRxriHJPDpBDYA[i] = false;
			}
			for (int j = 0; j < this.MlmugNmcfQfNyJngcwGIdVNofMBr; j++)
			{
				this.dHMTFwIpueAPudQStdmgbEdpOMTuA[j] = 0f;
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x0007A8B8 File Offset: 0x00078AB8
		private UnknownControllerHat[] jGCJHcuDGMafYJQDSqMgkxLOAXWO()
		{
			if (!this.CHDvcVLKnpVBDmGTZiLgGqqWgdYP)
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

		// Token: 0x060017B8 RID: 6072 RVA: 0x000229B1 File Offset: 0x00020BB1
		public static int aOKemUfgfVUPIogjrSqwOAQQdmGB(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_0, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1)
		{
			if (A_0.sKhvTTZIufEdoDZboFYwalzeSdncA < A_1.sKhvTTZIufEdoDZboFYwalzeSdncA)
			{
				return -1;
			}
			if (A_0.sKhvTTZIufEdoDZboFYwalzeSdncA > A_1.sKhvTTZIufEdoDZboFYwalzeSdncA)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000229D4 File Offset: 0x00020BD4
		public static int wRuQrEScVnoTvbEPoxAYeTQRlDTg(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_0, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1)
		{
			if (A_0.WDAEpZIFeALCeNnHgeYcDKJmJSHh < A_1.WDAEpZIFeALCeNnHgeYcDKJmJSHh)
			{
				return -1;
			}
			if (A_0.WDAEpZIFeALCeNnHgeYcDKJmJSHh > A_1.WDAEpZIFeALCeNnHgeYcDKJmJSHh)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04000EC1 RID: 3777
		private int jZYwilpkjmPeixqrDbqOmITkArVs;

		// Token: 0x04000EC2 RID: 3778
		private int sKhvTTZIufEdoDZboFYwalzeSdncA;

		// Token: 0x04000EC3 RID: 3779
		public Guid jhJNxiBmRBJvbXNXBgisvfmMZrBP;

		// Token: 0x04000EC4 RID: 3780
		public string dbVLpqPzpIPMrEAWCDPeEIBOFnKp;

		// Token: 0x04000EC5 RID: 3781
		public BxzEMjMPxoNSUJBHkRKZnLtSFddQ nUOYpiiUKIotbOtcaxBnfOogqSbW;

		// Token: 0x04000EC6 RID: 3782
		public rMVUiZPYshHLCbOmVTUOpFNCRPQf aRMoELaYPkFIyAeMShirkDsnKcIl;

		// Token: 0x04000EC7 RID: 3783
		public string bILGELgzWAcHrqgpiSemOWkYEYgGA;

		// Token: 0x04000EC8 RID: 3784
		public string cYlSikivReuEbpwKiXNaSazvYBVe;

		// Token: 0x04000EC9 RID: 3785
		public int LRHglKcJIkjcRnZGpubRXPvWqLOH;

		// Token: 0x04000ECA RID: 3786
		public int fglzmfEOoyPgfuHMnpMozEEojdev;

		// Token: 0x04000ECB RID: 3787
		public Guid WkcgIkutYFBExYvfENXfFgIcuRys;

		// Token: 0x04000ECC RID: 3788
		public PidVid jSInFgIqAEzryjkNVxBboZYUAWHm;

		// Token: 0x04000ECD RID: 3789
		public Guid mgxhPQIZdhjHgxvaCSatamoSUDZX;

		// Token: 0x04000ECE RID: 3790
		public int WDAEpZIFeALCeNnHgeYcDKJmJSHh;

		// Token: 0x04000ECF RID: 3791
		public int MlmugNmcfQfNyJngcwGIdVNofMBr;

		// Token: 0x04000ED0 RID: 3792
		public int TnvfZpHCWtDGxizxJORUtzkdmKYN;

		// Token: 0x04000ED1 RID: 3793
		public int LHBxYsXBLidFtkItFCQHFIRiEKohB;

		// Token: 0x04000ED2 RID: 3794
		public int AvoSnKXNIKIhHipZNqbPoBVMMcse;

		// Token: 0x04000ED3 RID: 3795
		public int trqvbPOQZiaNurSCpwvqndxZUAZO;

		// Token: 0x04000ED4 RID: 3796
		public bool vSKFHYiNcCmARqVpQSnTOyoSNowoA;

		// Token: 0x04000ED5 RID: 3797
		public bool GzeYHHhqJNVYMsMYvRwMWRcFLmVi;

		// Token: 0x04000ED6 RID: 3798
		public int JjyYZxEmBMlrNGnbVBDMcREoRquh;

		// Token: 0x04000ED7 RID: 3799
		private float[] dHMTFwIpueAPudQStdmgbEdpOMTuA;

		// Token: 0x04000ED8 RID: 3800
		private bool[] XzeBQDpDOtEQzGBDRxriHJPDpBDYA;

		// Token: 0x04000ED9 RID: 3801
		private HardwareJoystickMap_InputManager jFRrwseBEkEHprWciuqausBhNhMQ;

		// Token: 0x04000EDA RID: 3802
		private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> VnmmjYFpKKNjbFQmYemlTCcWNYVg;

		// Token: 0x04000EDB RID: 3803
		private bool CHDvcVLKnpVBDmGTZiLgGqqWgdYP;

		// Token: 0x04000EDC RID: 3804
		private bool lXFeftKlnwmQRDmrieJBndoYLgDk;

		// Token: 0x04000EDD RID: 3805
		[CompilerGenerated]
		private Controller.Extension sWzbfTZQQwzlycVOFsTtQqxwhSIe;
	}

	// Token: 0x020001EC RID: 492
	private class CYVHPemSuJgQJPEKDRXVjOyHGAIJ
	{
		// Token: 0x060017BA RID: 6074 RVA: 0x000229F7 File Offset: 0x00020BF7
		public CYVHPemSuJgQJPEKDRXVjOyHGAIJ()
		{
			this.HLqYFnrOrcGyIqtNUbujVtjuCbbY = new List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.egPptTVJUpRPIawJhwYFHTaCPiAW>();
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0007A930 File Offset: 0x00078B30
		public void XDkWtdIRpYmqsRLMnYYZFeZOYzGh(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			int count = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Exact))
				{
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].gxOjfQMnwQucXEtioEavKZpGQMfv = A_1.rewiredId;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].aIaaDwCipdQbuRCqWJQJHaCbJoLFA = A_1.WkcgIkutYFBExYvfENXfFgIcuRys;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].mgxhPQIZdhjHgxvaCSatamoSUDZX = A_1.mgxhPQIZdhjHgxvaCSatamoSUDZX;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].imPLhtjrmTZjBwVizOAOtvxnHHyA = A_1.inputManagerId;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].LHBxYsXBLidFtkItFCQHFIRiEKohB = A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].AvoSnKXNIKIhHipZNqbPoBVMMcse = A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse;
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].trqvbPOQZiaNurSCpwvqndxZUAZO = A_1.trqvbPOQZiaNurSCpwvqndxZUAZO;
					this.jceCPGakghWzhNGryBCwgNPcNqsTA(A_1.rewiredId, A_1.WkcgIkutYFBExYvfENXfFgIcuRys, i);
					return;
				}
			}
			this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Add(new lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.egPptTVJUpRPIawJhwYFHTaCPiAW
			{
				gxOjfQMnwQucXEtioEavKZpGQMfv = A_1.rewiredId,
				aIaaDwCipdQbuRCqWJQJHaCbJoLFA = A_1.WkcgIkutYFBExYvfENXfFgIcuRys,
				mgxhPQIZdhjHgxvaCSatamoSUDZX = A_1.mgxhPQIZdhjHgxvaCSatamoSUDZX,
				imPLhtjrmTZjBwVizOAOtvxnHHyA = A_1.inputManagerId,
				LHBxYsXBLidFtkItFCQHFIRiEKohB = A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB,
				AvoSnKXNIKIhHipZNqbPoBVMMcse = A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse,
				trqvbPOQZiaNurSCpwvqndxZUAZO = A_1.trqvbPOQZiaNurSCpwvqndxZUAZO
			});
			this.jceCPGakghWzhNGryBCwgNPcNqsTA(A_1.rewiredId, A_1.WkcgIkutYFBExYvfENXfFgIcuRys, this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count - 1);
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x0007AAB0 File Offset: 0x00078CB0
		public bool oirkpidGrGGBVBwILhlOiBoRmAJx(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB A_2)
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

		// Token: 0x060017BD RID: 6077 RVA: 0x00022A0A File Offset: 0x00020C0A
		public IEnumerable<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.egPptTVJUpRPIawJhwYFHTaCPiAW> EwuVocvtFhGmFmtGkdWPubhJEtWi(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB A_2)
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

		// Token: 0x060017BE RID: 6078 RVA: 0x0007AAF0 File Offset: 0x00078CF0
		private void jceCPGakghWzhNGryBCwgNPcNqsTA(int A_1, Guid A_2, int A_3)
		{
			for (int i = this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.Count - 1; i >= 0; i--)
			{
				if (i != A_3 && (this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].gxOjfQMnwQucXEtioEavKZpGQMfv == A_1 || this.HLqYFnrOrcGyIqtNUbujVtjuCbbY[i].aIaaDwCipdQbuRCqWJQJHaCbJoLFA == A_2))
				{
					this.HLqYFnrOrcGyIqtNUbujVtjuCbbY.RemoveAt(i);
				}
			}
		}

		// Token: 0x04000EDE RID: 3806
		private List<lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.egPptTVJUpRPIawJhwYFHTaCPiAW> HLqYFnrOrcGyIqtNUbujVtjuCbbY;

		// Token: 0x020001ED RID: 493
		public enum pwFFPFXJANNlXkQVRCCDENfJbFjB
		{
			// Token: 0x04000EE0 RID: 3808
			Exact,
			// Token: 0x04000EE1 RID: 3809
			Approximate
		}

		// Token: 0x020001EE RID: 494
		public class egPptTVJUpRPIawJhwYFHTaCPiAW
		{
			// Token: 0x060017BF RID: 6079 RVA: 0x0007AB54 File Offset: 0x00078D54
			public bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(lDwGIfkASjrbBwtjZMMAtUPuNQdgA.LfYQixYhkPpSNZdsahrvPwsDYhxg A_1, lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB A_2)
			{
				if (A_1.rewiredId == this.gxOjfQMnwQucXEtioEavKZpGQMfv)
				{
					return true;
				}
				if (this.LHBxYsXBLidFtkItFCQHFIRiEKohB != A_1.LHBxYsXBLidFtkItFCQHFIRiEKohB)
				{
					return false;
				}
				if (this.AvoSnKXNIKIhHipZNqbPoBVMMcse != A_1.AvoSnKXNIKIhHipZNqbPoBVMMcse)
				{
					return false;
				}
				if (this.trqvbPOQZiaNurSCpwvqndxZUAZO != A_1.trqvbPOQZiaNurSCpwvqndxZUAZO)
				{
					return false;
				}
				if (A_2 == lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Exact)
				{
					return this.aIaaDwCipdQbuRCqWJQJHaCbJoLFA == A_1.WkcgIkutYFBExYvfENXfFgIcuRys;
				}
				if (A_2 == lDwGIfkASjrbBwtjZMMAtUPuNQdgA.CYVHPemSuJgQJPEKDRXVjOyHGAIJ.pwFFPFXJANNlXkQVRCCDENfJbFjB.Approximate)
				{
					return this.mgxhPQIZdhjHgxvaCSatamoSUDZX == A_1.mgxhPQIZdhjHgxvaCSatamoSUDZX;
				}
				throw new NotImplementedException();
			}

			// Token: 0x04000EE2 RID: 3810
			public int gxOjfQMnwQucXEtioEavKZpGQMfv;

			// Token: 0x04000EE3 RID: 3811
			public Guid aIaaDwCipdQbuRCqWJQJHaCbJoLFA;

			// Token: 0x04000EE4 RID: 3812
			public Guid mgxhPQIZdhjHgxvaCSatamoSUDZX;

			// Token: 0x04000EE5 RID: 3813
			public int imPLhtjrmTZjBwVizOAOtvxnHHyA;

			// Token: 0x04000EE6 RID: 3814
			public int LHBxYsXBLidFtkItFCQHFIRiEKohB;

			// Token: 0x04000EE7 RID: 3815
			public int AvoSnKXNIKIhHipZNqbPoBVMMcse;

			// Token: 0x04000EE8 RID: 3816
			public int trqvbPOQZiaNurSCpwvqndxZUAZO;
		}
	}
}
