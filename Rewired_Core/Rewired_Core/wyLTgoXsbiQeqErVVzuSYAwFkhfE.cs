using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired;
using Rewired.Config;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

// Token: 0x020000F9 RID: 249
internal sealed class wyLTgoXsbiQeqErVVzuSYAwFkhfE : IDisposable
{
	// Token: 0x14000010 RID: 16
	// (add) Token: 0x0600084F RID: 2127 RVA: 0x00017FA7 File Offset: 0x000161A7
	// (remove) Token: 0x06000850 RID: 2128 RVA: 0x00017FC0 File Offset: 0x000161C0
	public event Action<ControllerStatusChangedEventArgs> nDUgCiygniesORxUbOGfGyEHkOno
	{
		add
		{
			this.jvpafTeLNyFsBthfCcapuCRZDoGp = (Action<ControllerStatusChangedEventArgs>)Delegate.Combine(this.jvpafTeLNyFsBthfCcapuCRZDoGp, value);
		}
		remove
		{
			this.jvpafTeLNyFsBthfCcapuCRZDoGp = (Action<ControllerStatusChangedEventArgs>)Delegate.Remove(this.jvpafTeLNyFsBthfCcapuCRZDoGp, value);
		}
	}

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000851 RID: 2129 RVA: 0x00017FD9 File Offset: 0x000161D9
	// (remove) Token: 0x06000852 RID: 2130 RVA: 0x00017FF2 File Offset: 0x000161F2
	public event Action<ControllerType, int> nTMlLKeNbSuExznepXzAIYDBTiKP
	{
		add
		{
			this.exZvASuffetenZioALpevfzqGatz = (Action<ControllerType, int>)Delegate.Combine(this.exZvASuffetenZioALpevfzqGatz, value);
		}
		remove
		{
			this.exZvASuffetenZioALpevfzqGatz = (Action<ControllerType, int>)Delegate.Remove(this.exZvASuffetenZioALpevfzqGatz, value);
		}
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0004B4E0 File Offset: 0x000496E0
	public wyLTgoXsbiQeqErVVzuSYAwFkhfE(ConfigVars A_1, PlatformInputManager A_2)
	{
		this.kBIVBAnptZIPqZxdFccWYxPmgbeY = A_1;
		this.qggeEDHEfcdUmFLQqvdTjccUxwvKA = 0;
		this.zmdYUvXZbOhmejnkFGZMhPDevtHsA = UnityTools.isAndroidPlatform;
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv = new List<Controller>(10);
		this.soQyWeORvkDiYDnLDvUPqJyWwcTU = new ReadOnlyCollection<Controller>(this.ixYiWbunVQAoVHVBtDDrkTakdTgv);
		IUnifiedKeyboardSource unifiedKeyboardSource = A_2.GetUnifiedKeyboardSource();
		if (unifiedKeyboardSource == null)
		{
			unifiedKeyboardSource = new UnityUnifiedKeyboardSource();
			this.aLFXmUdtFbjYGREJHqVnsozZyaf = unifiedKeyboardSource;
		}
		this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA = new Keyboard("Keyboard", unifiedKeyboardSource);
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Add(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		IUnifiedMouseSource unifiedMouseSource = A_2.GetUnifiedMouseSource();
		if (unifiedMouseSource == null)
		{
			unifiedMouseSource = new UnityUnifiedMouseSource();
			this.HQasHKJDOHIDEBDlGMxyuvxZhNKUA = unifiedMouseSource;
		}
		this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq = new Mouse("Mouse", unifiedMouseSource);
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Add(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		this.cRgLBNQhzywKOgjWtKpnGZWfBoNg = new NkTDOhsgLEZTrfKweAKBwpHoqAJ(A_1.updateLoop, this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.QKBdAtQikbcPVrOpFRViliafFLbG += new Action<bool>(this.BRjQAosKfQIcOBlFXDrAYdnULYvJA);
		this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.enabled = !A_1.GetPlatformVar_disableKeyboard();
		this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.enabled = !A_1.GetPlatformVar_disableMouse();
		hPCMdqNysxGmTqHnhsoweeYEmpIv.uaQAiMSRTNHttQZtFveCeMbunbih();
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj = new kLQfphIbxIBSaSqoaiVCURcwkqlsA(UnityTools.externalTools.GetControllerTemplateTypes(), UnityTools.externalTools.GetControllerTemplateInterfaceTypes());
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		ReInput.ApplicationFocusChangedEvent += new Action<bool>(this.yuxFwDYZDuwBWZsetVEiiRAABbtN);
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06000854 RID: 2132 RVA: 0x0001800B File Offset: 0x0001620B
	public IList<Joystick> KzsxSebUcCAUbHhhqdXZLkaPIRsE
	{
		get
		{
			return this.JKAQanffeYfBkMyHEHxFCvivmqAI;
		}
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06000855 RID: 2133 RVA: 0x00018013 File Offset: 0x00016213
	public List<Joystick> YqAVwmCapkUTBOiskLWqFiWDoQIe
	{
		get
		{
			return this.JMOUxigrrYfimLHzkBZlIAnzjgLGA;
		}
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06000856 RID: 2134 RVA: 0x0001801B File Offset: 0x0001621B
	public int DvQFvJCEeJLWmaxBypKjhwiIrqhfb
	{
		get
		{
			return this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06000857 RID: 2135 RVA: 0x00018028 File Offset: 0x00016228
	public Mouse yQBdwufzHtAbKxVlCqkxHvqBTfpA
	{
		get
		{
			return this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq;
		}
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06000858 RID: 2136 RVA: 0x00018030 File Offset: 0x00016230
	public Keyboard JHZZMWLFCfcovoLyOlyeqMGjZxfE
	{
		get
		{
			return this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA;
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x06000859 RID: 2137 RVA: 0x00018038 File Offset: 0x00016238
	public IList<CustomController> YZvhRZVatZAytBtqiUnJhFFvMRKtA
	{
		get
		{
			return this.LQSETzfOnYhRmiOXzcLwVyikGIyMA;
		}
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x0600085A RID: 2138 RVA: 0x00018040 File Offset: 0x00016240
	public List<CustomController> DruwZkTpOwEKxYzGJmgRJEWqcjZiA
	{
		get
		{
			return this.khlTXTlioLQGreRDTjlMfkzPbpgbA;
		}
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x0600085B RID: 2139 RVA: 0x00018048 File Offset: 0x00016248
	public int JmyqSaCPdcepzOqChfOsHRHIaspm
	{
		get
		{
			return this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		}
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x00018055 File Offset: 0x00016255
	public void ghcFXaeluEzFoqotslqiBdlfTausB(Action<int, ControllerDataUpdater> A_1, List<InputBehavior> A_2)
	{
		this.srgtqjZpMjnCddvnTmFSYdwXdetHA = A_1;
		this.ghcFXaeluEzFoqotslqiBdlfTausB(A_2);
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x0004B64C File Offset: 0x0004984C
	public void mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType A_1)
	{
		hPCMdqNysxGmTqHnhsoweeYEmpIv.eUGBMJqXCSQCsLcDuXaPuUXEUxjK(A_1);
		if (this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.enabled)
		{
			this.cRgLBNQhzywKOgjWtKpnGZWfBoNg.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_1);
		}
		this.apCDowKoiZjGPIawBkFKhegMKtYS(A_1);
		this.BwXqwYMmcJsGRAaatubSSIDXbHAiA(A_1);
		hPCMdqNysxGmTqHnhsoweeYEmpIv.SrbtuAtVbbQMJkIrOIPporBjBCCF(A_1, ReInput.currentFrame);
		if (this.uCRByBCSLMdOzEIZrmcRjfdPICokA)
		{
			this.JRQeZxmvdYhEEuPzHlHBepBnJvoT();
		}
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0004B6A0 File Offset: 0x000498A0
	public HHUgoGscljksMCrhxeFKtowFweVp JEdakdoSbCJjGeJrpLmDFeOscsmi(int A_1, string A_2, bool A_3)
	{
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2, A_3);
		if (num < 0)
		{
			return null;
		}
		if (A_1 == 9999999)
		{
			return this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[num];
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return null;
		}
		return this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, num];
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x0004B6F0 File Offset: 0x000498F0
	public HHUgoGscljksMCrhxeFKtowFweVp JEdakdoSbCJjGeJrpLmDFeOscsmi(int A_1, int A_2, bool A_3)
	{
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_2, A_3);
		if (num < 0)
		{
			return null;
		}
		if (A_1 == 9999999)
		{
			return this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[num];
		}
		return this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, num];
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x0004B730 File Offset: 0x00049930
	public void eRJLtFznPCcZihIAvNytutRMYYQSA(UpdateControllerInfoEventArgs A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_1.sourceJoystick == null)
		{
			return;
		}
		wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA uyEpXrnpnackUzHKtaERFKrhLdNgA = wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected;
		int num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1.sourceJoystick.rewiredId, uyEpXrnpnackUzHKtaERFKrhLdNgA);
		if (num < 0)
		{
			uyEpXrnpnackUzHKtaERFKrhLdNgA = wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Disconnected;
			num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1.sourceJoystick.rewiredId, uyEpXrnpnackUzHKtaERFKrhLdNgA);
		}
		if (num < 0)
		{
			return;
		}
		((uyEpXrnpnackUzHKtaERFKrhLdNgA == wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected) ? this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[num] : this.ylweIVJmoikCtBzXBnqePNjqQfCnA[num]).ZOMzHADTucMddUPYqsoOVjLyKPyh(A_1);
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x00018065 File Offset: 0x00016265
	public bool BOHcloJbgHNGXLKynDDjjuxxaMCY(int A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA A_2)
	{
		return this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1, A_2) >= 0;
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x0004B7A0 File Offset: 0x000499A0
	public int oslAFGispoCFlqojyEhwcKTgtGqCB(int A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA A_2)
	{
		if (A_2 == wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected)
		{
			int count = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i].id == A_1)
				{
					return i;
				}
			}
		}
		else if (A_2 == wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Disconnected)
		{
			int count2 = this.ylweIVJmoikCtBzXBnqePNjqQfCnA.Count;
			for (int j = 0; j < count2; j++)
			{
				if (this.ylweIVJmoikCtBzXBnqePNjqQfCnA[j].id == A_1)
				{
					return j;
				}
			}
		}
		return -1;
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x0004B814 File Offset: 0x00049A14
	public int oslAFGispoCFlqojyEhwcKTgtGqCB(Guid A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA A_2)
	{
		if (A_2 == wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected)
		{
			int count = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i].deviceInstanceGuid == A_1)
				{
					return i;
				}
			}
		}
		else if (A_2 == wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Disconnected)
		{
			int count2 = this.ylweIVJmoikCtBzXBnqePNjqQfCnA.Count;
			for (int j = 0; j < count2; j++)
			{
				if (this.ylweIVJmoikCtBzXBnqePNjqQfCnA[j].deviceInstanceGuid == A_1)
				{
					return j;
				}
			}
		}
		return -1;
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x00018075 File Offset: 0x00016275
	public bool BLhZTfgzwsQaaOMGEgRbdmWDuIgp(int A_1)
	{
		return this.IWWYEcowSuMkMClLqXpEVIEUAXUdA(A_1) >= 0;
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x0004B894 File Offset: 0x00049A94
	public int IWWYEcowSuMkMClLqXpEVIEUAXUdA(int A_1)
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].id == A_1)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x0004B8D0 File Offset: 0x00049AD0
	public int IWWYEcowSuMkMClLqXpEVIEUAXUdA(Guid A_1)
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].deviceInstanceGuid == A_1)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x00018084 File Offset: 0x00016284
	public void stSsemqmUqyoPwovgrqdxaBZFCFD(BridgedController A_1)
	{
		this.YlIjygAkYUkrINeinaKEgBiqWkveA(A_1);
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x0004B914 File Offset: 0x00049B14
	public void AFpgcrEYBIEAzxJKOKGSvJqgLNniA(int A_1)
	{
		int num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected);
		this.RNFtoXpCwtquzSjpXnMPFVaztCKA(num);
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x0004B934 File Offset: 0x00049B34
	public int suxaWTnCaBUmWXlXayNTIALJzReR()
	{
		int num = this.qggeEDHEfcdUmFLQqvdTjccUxwvKA;
		this.qggeEDHEfcdUmFLQqvdTjccUxwvKA = num + 1;
		return num;
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x0001808D File Offset: 0x0001628D
	public IList<InputBehavior> kfGhdrCuyLPWiTXLPJsjAPkrsbh(int A_1)
	{
		if (!this.yVYDhtWPohtWsFAXqpeCGZLKwUlS.ContainsKey(A_1))
		{
			return new List<InputBehavior>();
		}
		return this.yVYDhtWPohtWsFAXqpeCGZLKwUlS[A_1].YQvkVsOAXAGLluERjDixytKImMAd;
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x0004B954 File Offset: 0x00049B54
	public InputBehavior vkQUTSuPxCEYuvmQKoFyRGWlCxMF(int A_1, string A_2)
	{
		if (A_2 == null || A_2 == string.Empty)
		{
			return null;
		}
		int inputBehaviorId = ReInput.mapping.GetInputBehaviorId(A_2);
		return this.vkQUTSuPxCEYuvmQKoFyRGWlCxMF(A_1, inputBehaviorId);
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x0004B988 File Offset: 0x00049B88
	public InputBehavior vkQUTSuPxCEYuvmQKoFyRGWlCxMF(int A_1, int A_2)
	{
		if (!this.yVYDhtWPohtWsFAXqpeCGZLKwUlS.ContainsKey(A_1))
		{
			return null;
		}
		IList<InputBehavior> yqvkVsOAXAGLluERjDixytKImMAd = this.yVYDhtWPohtWsFAXqpeCGZLKwUlS[A_1].YQvkVsOAXAGLluERjDixytKImMAd;
		for (int i = 0; i < yqvkVsOAXAGLluERjDixytKImMAd.Count; i++)
		{
			if (yqvkVsOAXAGLluERjDixytKImMAd[i].id == A_2)
			{
				return yqvkVsOAXAGLluERjDixytKImMAd[i];
			}
		}
		return null;
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x0004B9E0 File Offset: 0x00049BE0
	public Joystick xaNbLHhPrIgbDbzHqhmcmSEDTQnN(int A_1, bool A_2 = false)
	{
		int num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected);
		if (num >= 0)
		{
			return this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[num];
		}
		if (A_2)
		{
			num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Disconnected);
			if (num >= 0)
			{
				return this.ylweIVJmoikCtBzXBnqePNjqQfCnA[num];
			}
		}
		return null;
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x0004BA28 File Offset: 0x00049C28
	public Joystick xaNbLHhPrIgbDbzHqhmcmSEDTQnN(Guid A_1, bool A_2 = false)
	{
		int num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected);
		if (num >= 0)
		{
			return this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[num];
		}
		if (A_2)
		{
			num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Disconnected);
			if (num >= 0)
			{
				return this.ylweIVJmoikCtBzXBnqePNjqQfCnA[num];
			}
		}
		return null;
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x0004BA70 File Offset: 0x00049C70
	public Joystick[] WWSOZFmOGhlftozPgkbvGadcfWcC()
	{
		int count = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
		if (count == 0)
		{
			return EmptyObjects<Joystick>.array;
		}
		Joystick[] array = new Joystick[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i];
		}
		return array;
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x0004BAB8 File Offset: 0x00049CB8
	public string[] rIdaBoCHecDukatiDWezrEYHceNLB()
	{
		int count = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
		if (count == 0)
		{
			return EmptyObjects<string>.array;
		}
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i].name;
		}
		return array;
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0004BB04 File Offset: 0x00049D04
	public CustomController BspgkFqmjvIzpbvUMHulmvwjGcucA(int A_1)
	{
		int num = this.IWWYEcowSuMkMClLqXpEVIEUAXUdA(A_1);
		if (num < 0)
		{
			return null;
		}
		return this.khlTXTlioLQGreRDTjlMfkzPbpgbA[num];
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0004BB2C File Offset: 0x00049D2C
	public CustomController BspgkFqmjvIzpbvUMHulmvwjGcucA(Guid A_1)
	{
		int num = this.IWWYEcowSuMkMClLqXpEVIEUAXUdA(A_1);
		if (num < 0)
		{
			return null;
		}
		return this.khlTXTlioLQGreRDTjlMfkzPbpgbA[num];
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x0004BB54 File Offset: 0x00049D54
	public CustomController[] wDSJqFuFGRrVPgZlXZTjQjuCBKtC()
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		if (count == 0)
		{
			return EmptyObjects<CustomController>.array;
		}
		CustomController[] array = new CustomController[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i];
		}
		return array;
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x0004BB9C File Offset: 0x00049D9C
	public string[] guWBOQAGwvzQGfNMPihSGmUkqVadA()
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		if (count == 0)
		{
			return EmptyObjects<string>.array;
		}
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].name;
		}
		return array;
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x0004BBE8 File Offset: 0x00049DE8
	public CustomController iVWctTldefefEyMgfQbAFrzOguLn(int A_1)
	{
		CustomController_Editor customControllerById = ReInput.UserData.GetCustomControllerById(A_1);
		if (customControllerById == null)
		{
			return null;
		}
		int num = this.UbxiUFhYqBHyibeIbZJNKHpyANAK;
		CustomController customController = new CustomController(new EpgoJaWugqhNVEYCCEKrGmNfysEM
		{
			uzgwjpLnNgibHHMgpFXRrWZLSxeDA = InputSource.Custom,
			kqjEkJdaqxhmLXfgvhCDSpogjCLaA = customControllerById.descriptiveName,
			SWjSFwEuRASmfzFqKlQzgqCrnQMV = customControllerById.name,
			zZjWwYZInyqUlrargVncKPWdDpefA = customControllerById.axisCount,
			iDYAHgITsXYbPFbMGjEmOEpRCJqCb = customControllerById.buttonCount,
			gxOjfQMnwQucXEtioEavKZpGQMfv = num,
			TXHmZHqOLmHTmunZLMoRWGjvTGkh = customControllerById.id,
			PNZeqVgjmpiUSerouHWtYXaFcOPG = customControllerById.typeGuid,
			ZCKjiHICccXBPTnedVMQmgXCRMfZ = customControllerById.id.ToString(),
			nOBLLujywYFYyeGwTTpzygrUFZGf = customControllerById.CreateGameHardwareMap()
		});
		this.hOMczTHDZDbLGUnXKQZBIzUngiIvA(customController);
		return customController;
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x000180B4 File Offset: 0x000162B4
	public bool gspnnPNSXbkTAmqDlfFLTzVGohzM(CustomController A_1)
	{
		return A_1 != null && this.zgUCnjxSJFTGmPWWGrCwitvxtgad(A_1);
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0004BC98 File Offset: 0x00049E98
	public CustomController nObJFBBaUnnFGhmQvZNHASofVJtD(int A_1)
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].sourceControllerId == A_1)
			{
				return this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i];
			}
		}
		return null;
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0004BCE0 File Offset: 0x00049EE0
	public CustomController iqfUvrkPPnGDgUrREyFUovaqWElJ(string A_1)
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].tag.Equals(A_1, 5))
			{
				return this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i];
			}
		}
		return null;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x000180C2 File Offset: 0x000162C2
	public IEnumerable<CustomController> jWvyXzJsYOJvelUDnnnVzkWWAJKGA(int A_1)
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		int num;
		for (int i = 0; i < count; i = num + 1)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].sourceControllerId == A_1)
			{
				yield return this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i];
			}
			num = i;
		}
		yield break;
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x000180D9 File Offset: 0x000162D9
	public IEnumerable<CustomController> RMMiKjqwPkvvBBOfKcDhrMGzkuuH(string A_1)
	{
		int count = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		int num;
		for (int i = 0; i < count; i = num + 1)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i].tag.Equals(A_1, 5))
			{
				yield return this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i];
			}
			num = i;
		}
		yield break;
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x0600087B RID: 2171 RVA: 0x000180F0 File Offset: 0x000162F0
	public IList<Controller> YIApGEBLSQmNrlBBwFKXfLBvzQuMA
	{
		get
		{
			return this.soQyWeORvkDiYDnLDvUPqJyWwcTU;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x0600087C RID: 2172 RVA: 0x000180F8 File Offset: 0x000162F8
	public int OKBEwFDtwUKLUvkKaHyofOaTjgSqA
	{
		get
		{
			return this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Count;
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x00018105 File Offset: 0x00016305
	public Controller RlEkxOznXejsVEaEPDBrHSAOjDAV(ControllerType A_1, int A_2, bool A_3 = false)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA;
		case ControllerType.Mouse:
			return this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq;
		case ControllerType.Joystick:
			return this.xaNbLHhPrIgbDbzHqhmcmSEDTQnN(A_2, A_3);
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.BspgkFqmjvIzpbvUMHulmvwjGcucA(A_2);
		}
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x0004BD30 File Offset: 0x00049F30
	public Controller RlEkxOznXejsVEaEPDBrHSAOjDAV(ControllerIdentifier A_1, bool A_2 = false)
	{
		if (A_1.deviceInstanceGuid != Guid.Empty)
		{
			return this.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1.deviceInstanceGuid, false);
		}
		if (A_1.controllerId >= 0)
		{
			return this.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1.controllerType, A_1.controllerId, A_2);
		}
		return null;
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x0004BD80 File Offset: 0x00049F80
	public Controller RlEkxOznXejsVEaEPDBrHSAOjDAV(Guid A_1, bool A_2 = false)
	{
		if (A_1 == Guid.Empty)
		{
			return null;
		}
		if (this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.deviceInstanceGuid == A_1)
		{
			return this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA;
		}
		if (this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.deviceInstanceGuid == A_1)
		{
			return this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq;
		}
		Controller controller;
		if ((controller = this.xaNbLHhPrIgbDbzHqhmcmSEDTQnN(A_1, A_2)) != null)
		{
			return controller;
		}
		if ((controller = this.BspgkFqmjvIzpbvUMHulmvwjGcucA(A_1)) != null)
		{
			return controller;
		}
		return null;
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x0004BDEC File Offset: 0x00049FEC
	public Controller[] imeWKABokrqXBlGPRqISZKtPTWxk(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return new Controller[] { this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA };
		case ControllerType.Mouse:
			return new Controller[] { this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq };
		case ControllerType.Joystick:
			return this.WWSOZFmOGhlftozPgkbvGadcfWcC();
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.wDSJqFuFGRrVPgZlXZTjQjuCBKtC();
		}
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x0004BE4C File Offset: 0x0004A04C
	public string[] VtjVgtuUWPteRSgJrmeCnZvgJIP(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return new string[] { this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.name };
		case ControllerType.Mouse:
			return new string[] { this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.name };
		case ControllerType.Joystick:
			return this.rIdaBoCHecDukatiDWezrEYHceNLB();
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.guWBOQAGwvzQGfNMPihSGmUkqVadA();
		}
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x0004BEB0 File Offset: 0x0004A0B0
	public void oiXRnNvwHFOTaYXLGbETWZXLivAj(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3)
	{
		if (!this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			this.eZTaOuCCwygQxqSfFoRZcRczAvNf = true;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.OOfzIWcAQLfUxDTsomjCKRPYGigF(A_2, A_3, InputActionEventType.Update, null);
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x0004BEE4 File Offset: 0x0004A0E4
	public void oiXRnNvwHFOTaYXLGbETWZXLivAj(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, int A_4)
	{
		if (!this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			this.eZTaOuCCwygQxqSfFoRZcRczAvNf = true;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.OOfzIWcAQLfUxDTsomjCKRPYGigF(A_2, A_3, InputActionEventType.Update, A_4, null);
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0004BF18 File Offset: 0x0004A118
	public void oiXRnNvwHFOTaYXLGbETWZXLivAj(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, string A_4)
	{
		if (!this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			this.eZTaOuCCwygQxqSfFoRZcRczAvNf = true;
		}
		int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_4, false);
		if (num < 0)
		{
			return;
		}
		this.oiXRnNvwHFOTaYXLGbETWZXLivAj(A_1, A_2, A_3, num);
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x0004BF54 File Offset: 0x0004A154
	public void oiXRnNvwHFOTaYXLGbETWZXLivAj(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, InputActionEventType A_4, object[] A_5)
	{
		if (!this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			this.eZTaOuCCwygQxqSfFoRZcRczAvNf = true;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.OOfzIWcAQLfUxDTsomjCKRPYGigF(A_2, A_3, A_4, A_5);
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0004BF88 File Offset: 0x0004A188
	public void oiXRnNvwHFOTaYXLGbETWZXLivAj(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, InputActionEventType A_4, int A_5, object[] A_6)
	{
		if (!this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			this.eZTaOuCCwygQxqSfFoRZcRczAvNf = true;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.OOfzIWcAQLfUxDTsomjCKRPYGigF(A_2, A_3, A_4, A_5, A_6);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0004BFC0 File Offset: 0x0004A1C0
	public void oiXRnNvwHFOTaYXLGbETWZXLivAj(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, InputActionEventType A_4, string A_5, object[] A_6)
	{
		if (!this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			this.eZTaOuCCwygQxqSfFoRZcRczAvNf = true;
		}
		int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_5, false);
		if (num < 0)
		{
			return;
		}
		this.oiXRnNvwHFOTaYXLGbETWZXLivAj(A_1, A_2, A_3, A_4, num, A_6);
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0004C000 File Offset: 0x0004A200
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2);
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0004C020 File Offset: 0x0004A220
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, int A_3)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3);
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0004C044 File Offset: 0x0004A244
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, string A_3)
	{
		int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_3, false);
		if (num < 0)
		{
			return;
		}
		this.nEsgfTCjBJQfHDfmHkfWSQhqJqin(A_1, A_2, num);
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0004C06C File Offset: 0x0004A26C
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3);
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x0004C090 File Offset: 0x0004A290
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, InputActionEventType A_3)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3);
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0004C0B4 File Offset: 0x0004A2B4
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, int A_4)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3, A_4);
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0004C0D8 File Offset: 0x0004A2D8
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, string A_4)
	{
		int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_4, false);
		if (num < 0)
		{
			return;
		}
		this.nEsgfTCjBJQfHDfmHkfWSQhqJqin(A_1, A_2, A_3, num);
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x0004C104 File Offset: 0x0004A304
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, InputActionEventType A_3, int A_4)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3, A_4);
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0004C128 File Offset: 0x0004A328
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, InputActionEventType A_3, string A_4)
	{
		int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_4, false);
		if (num < 0)
		{
			return;
		}
		this.nEsgfTCjBJQfHDfmHkfWSQhqJqin(A_1, A_2, A_3, num);
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0004C154 File Offset: 0x0004A354
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, InputActionEventType A_4)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3, A_4);
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0004C178 File Offset: 0x0004A378
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, InputActionEventType A_4, int A_5)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.lnPqGQTqcqaULhQZyHHBRVbypAoW(A_2, A_3, A_4, A_5);
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0004C1A0 File Offset: 0x0004A3A0
	public void nEsgfTCjBJQfHDfmHkfWSQhqJqin(int A_1, Action<InputActionEventData> A_2, UpdateLoopType A_3, InputActionEventType A_4, string A_5)
	{
		int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(A_5, false);
		if (num < 0)
		{
			return;
		}
		this.nEsgfTCjBJQfHDfmHkfWSQhqJqin(A_1, A_2, A_3, A_4, num);
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0004C1CC File Offset: 0x0004A3CC
	public void mXtxOHSMazjWuCLRtVPZkkIyLHapA(int A_1)
	{
		hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WjwzuMegJiXKQJpUTWCxQaYqWHtI(A_1);
		if (hFWoKPhQJAaINXsaWmSsRlOchUNU == null)
		{
			return;
		}
		hFWoKPhQJAaINXsaWmSsRlOchUNU.XAirnyQMgVEOfKycQSuOAyFtPbzG();
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0004C1EC File Offset: 0x0004A3EC
	public bool ZDoTLxYJpsXYkZFajDaTrbphBams(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].JYmwhgxlSjlKPbMsEQpymLWRbnxJ())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].JYmwhgxlSjlKPbMsEQpymLWRbnxJ())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0004C268 File Offset: 0x0004A468
	public bool NIBeAkKiiYcFuXGsipHiVKwqzBDM(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].QPXYQMTUZxAqmJSZFrkGuPimduWG())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].QPXYQMTUZxAqmJSZFrkGuPimduWG())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0004C2E4 File Offset: 0x0004A4E4
	public bool ExAXJoErFaUwpuCpVHlNaUDkilBUA(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].wvZASSfHxtfQjeUplRKNTQBafDQj())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].wvZASSfHxtfQjeUplRKNTQBafDQj())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0004C360 File Offset: 0x0004A560
	public bool ZGbDiMcdcmGgAsacgeXNFtKwLjHmA(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].BgnjuXqmnVvyAKHsfvYDJZOaVlKC())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].BgnjuXqmnVvyAKHsfvYDJZOaVlKC())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0004C3DC File Offset: 0x0004A5DC
	public bool zqbZyFWUqnhmgqrkJVMyalTnDZie(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].mSYaCBXxrxcmCpuUVXrnmsIEBwYH())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].mSYaCBXxrxcmCpuUVXrnmsIEBwYH())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0004C458 File Offset: 0x0004A658
	public bool lVyHxzSxrgtKwifdoYEgvKVTBwGG(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].yUwAFVHVaxyGWcbVslevtEvPLOZcA())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].yUwAFVHVaxyGWcbVslevtEvPLOZcA())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0004C4D4 File Offset: 0x0004A6D4
	public bool WlfZtCjyLpjssqenCdLqAewddeIJ(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].lRDMvuIThLAXmeslsfRMKYLRaGAj())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].lRDMvuIThLAXmeslsfRMKYLRaGAj())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0004C550 File Offset: 0x0004A750
	public bool EwrfsLTrDHzyJrdTaFMrVpxzCvIbA(int A_1)
	{
		if (A_1 == 9999999)
		{
			for (int i = 0; i < this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA.Length; i++)
			{
				if (this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[i].vhcdnwdpZeqPGHfXJDlbpHrmrUkj())
				{
					return true;
				}
			}
			return false;
		}
		if (A_1 < 0 || A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return false;
		}
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		for (int j = 0; j < num; j++)
		{
			if (this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_1, j].vhcdnwdpZeqPGHfXJDlbpHrmrUkj())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x00018144 File Offset: 0x00016344
	public bool YTcfqJBBigBoJKMokNVopWzWOPvx()
	{
		return this.YTcfqJBBigBoJKMokNVopWzWOPvx(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq) || this.YTcfqJBBigBoJKMokNVopWzWOPvx<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA) || this.YTcfqJBBigBoJKMokNVopWzWOPvx(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA) || this.YTcfqJBBigBoJKMokNVopWzWOPvx<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x0004C5CC File Offset: 0x0004A7CC
	public bool YTcfqJBBigBoJKMokNVopWzWOPvx(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.YTcfqJBBigBoJKMokNVopWzWOPvx(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		case ControllerType.Mouse:
			return this.YTcfqJBBigBoJKMokNVopWzWOPvx(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		case ControllerType.Joystick:
			return this.YTcfqJBBigBoJKMokNVopWzWOPvx<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA);
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.YTcfqJBBigBoJKMokNVopWzWOPvx<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
		}
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0001817E File Offset: 0x0001637E
	public bool IHvaHaltLNMngJhSMzFsDlvngRACA()
	{
		return this.IHvaHaltLNMngJhSMzFsDlvngRACA(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq) || this.IHvaHaltLNMngJhSMzFsDlvngRACA<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA) || this.IHvaHaltLNMngJhSMzFsDlvngRACA(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA) || this.IHvaHaltLNMngJhSMzFsDlvngRACA<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0004C62C File Offset: 0x0004A82C
	public bool IHvaHaltLNMngJhSMzFsDlvngRACA(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.IHvaHaltLNMngJhSMzFsDlvngRACA(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		case ControllerType.Mouse:
			return this.IHvaHaltLNMngJhSMzFsDlvngRACA(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		case ControllerType.Joystick:
			return this.IHvaHaltLNMngJhSMzFsDlvngRACA<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA);
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.IHvaHaltLNMngJhSMzFsDlvngRACA<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
		}
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x000181B8 File Offset: 0x000163B8
	public bool oewDqZGoqaCrBhDIPZVmuGEHTGR()
	{
		return this.oewDqZGoqaCrBhDIPZVmuGEHTGR(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq) || this.oewDqZGoqaCrBhDIPZVmuGEHTGR<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA) || this.oewDqZGoqaCrBhDIPZVmuGEHTGR(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA) || this.oewDqZGoqaCrBhDIPZVmuGEHTGR<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0004C68C File Offset: 0x0004A88C
	public bool oewDqZGoqaCrBhDIPZVmuGEHTGR(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.oewDqZGoqaCrBhDIPZVmuGEHTGR(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		case ControllerType.Mouse:
			return this.oewDqZGoqaCrBhDIPZVmuGEHTGR(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		case ControllerType.Joystick:
			return this.oewDqZGoqaCrBhDIPZVmuGEHTGR<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA);
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.oewDqZGoqaCrBhDIPZVmuGEHTGR<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
		}
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x000181F2 File Offset: 0x000163F2
	public bool rKmZWnMmgBnIbwThAVPcqXQKfqAY()
	{
		return this.rKmZWnMmgBnIbwThAVPcqXQKfqAY(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq) || this.rKmZWnMmgBnIbwThAVPcqXQKfqAY<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA) || this.rKmZWnMmgBnIbwThAVPcqXQKfqAY(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA) || this.rKmZWnMmgBnIbwThAVPcqXQKfqAY<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0004C6EC File Offset: 0x0004A8EC
	public bool rKmZWnMmgBnIbwThAVPcqXQKfqAY(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.rKmZWnMmgBnIbwThAVPcqXQKfqAY(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		case ControllerType.Mouse:
			return this.rKmZWnMmgBnIbwThAVPcqXQKfqAY(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		case ControllerType.Joystick:
			return this.rKmZWnMmgBnIbwThAVPcqXQKfqAY<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA);
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.rKmZWnMmgBnIbwThAVPcqXQKfqAY<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
		}
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x0001822C File Offset: 0x0001642C
	public bool quupTjAeuueFNJBgBlTHSFcVolNU()
	{
		return this.quupTjAeuueFNJBgBlTHSFcVolNU(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq) || this.quupTjAeuueFNJBgBlTHSFcVolNU<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA) || this.quupTjAeuueFNJBgBlTHSFcVolNU(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA) || this.quupTjAeuueFNJBgBlTHSFcVolNU<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x0004C74C File Offset: 0x0004A94C
	public bool quupTjAeuueFNJBgBlTHSFcVolNU(ControllerType A_1)
	{
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.quupTjAeuueFNJBgBlTHSFcVolNU(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA);
		case ControllerType.Mouse:
			return this.quupTjAeuueFNJBgBlTHSFcVolNU(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq);
		case ControllerType.Joystick:
			return this.quupTjAeuueFNJBgBlTHSFcVolNU<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA);
		default:
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			return this.quupTjAeuueFNJBgBlTHSFcVolNU<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
		}
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0004C7AC File Offset: 0x0004A9AC
	private bool YTcfqJBBigBoJKMokNVopWzWOPvx<\u0001>(IList<\u0001> A_1) where \u0001 : Controller
	{
		if (A_1 == null)
		{
			return false;
		}
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = A_1[i];
			if (u != null && u.GetAnyButton())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00018266 File Offset: 0x00016466
	private bool YTcfqJBBigBoJKMokNVopWzWOPvx(Controller A_1)
	{
		return A_1 != null && A_1.GetAnyButton();
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x0004C7F4 File Offset: 0x0004A9F4
	private bool IHvaHaltLNMngJhSMzFsDlvngRACA<\u0001>(IList<\u0001> A_1) where \u0001 : Controller
	{
		if (A_1 == null)
		{
			return false;
		}
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = A_1[i];
			if (u != null && u.GetAnyButtonDown())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00018273 File Offset: 0x00016473
	private bool IHvaHaltLNMngJhSMzFsDlvngRACA(Controller A_1)
	{
		return A_1 != null && A_1.GetAnyButtonDown();
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x0004C83C File Offset: 0x0004AA3C
	private bool oewDqZGoqaCrBhDIPZVmuGEHTGR<\u0001>(IList<\u0001> A_1) where \u0001 : Controller
	{
		if (A_1 == null)
		{
			return false;
		}
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = A_1[i];
			if (u != null && u.GetAnyButtonUp())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x00018280 File Offset: 0x00016480
	private bool oewDqZGoqaCrBhDIPZVmuGEHTGR(Controller A_1)
	{
		return A_1 != null && A_1.GetAnyButtonUp();
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0004C884 File Offset: 0x0004AA84
	private bool rKmZWnMmgBnIbwThAVPcqXQKfqAY<\u0001>(IList<\u0001> A_1) where \u0001 : Controller
	{
		if (A_1 == null)
		{
			return false;
		}
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = A_1[i];
			if (u != null && u.GetAnyButtonChanged())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0001828D File Offset: 0x0001648D
	private bool rKmZWnMmgBnIbwThAVPcqXQKfqAY(Controller A_1)
	{
		return A_1 != null && A_1.GetAnyButtonChanged();
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0004C8CC File Offset: 0x0004AACC
	private bool quupTjAeuueFNJBgBlTHSFcVolNU<\u0001>(IList<\u0001> A_1) where \u0001 : Controller
	{
		if (A_1 == null)
		{
			return false;
		}
		int count = A_1.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = A_1[i];
			if (u != null && u.GetAnyButtonPrev())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0001829A File Offset: 0x0001649A
	private bool quupTjAeuueFNJBgBlTHSFcVolNU(Controller A_1)
	{
		return A_1 != null && A_1.GetAnyButtonPrev();
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0004C914 File Offset: 0x0004AB14
	public Controller oJArOzstQdPTiUOhYFZGPKnrooZh()
	{
		Controller controller = null;
		double num = 0.0;
		InputTools.CompareLastActiveController(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq, ref controller, ref num);
		InputTools.CompareLastActiveController(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA, ref controller, ref num);
		IList<Joystick> jmouxigrrYfimLHzkBZlIAnzjgLGA = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA;
		for (int i = 0; i < this.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
		{
			InputTools.CompareLastActiveController(jmouxigrrYfimLHzkBZlIAnzjgLGA[i], ref controller, ref num);
		}
		IList<CustomController> list = this.khlTXTlioLQGreRDTjlMfkzPbpgbA;
		for (int j = 0; j < this.JmyqSaCPdcepzOqChfOsHRHIaspm; j++)
		{
			InputTools.CompareLastActiveController(list[j], ref controller, ref num);
		}
		if (controller == null)
		{
			controller = this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA;
		}
		return controller;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0004C9B0 File Offset: 0x0004ABB0
	public Controller oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType A_1)
	{
		Controller controller = null;
		double num = 0.0;
		switch (A_1)
		{
		case ControllerType.Keyboard:
			return this.JHZZMWLFCfcovoLyOlyeqMGjZxfE;
		case ControllerType.Mouse:
			return this.yQBdwufzHtAbKxVlCqkxHvqBTfpA;
		case ControllerType.Joystick:
		{
			int num2 = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
			for (int i = 0; i < num2; i++)
			{
				InputTools.CompareLastActiveController(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i], ref controller, ref num);
			}
			break;
		}
		default:
		{
			if (A_1 != ControllerType.Custom)
			{
				throw new NotImplementedException();
			}
			int num2 = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
			for (int j = 0; j < num2; j++)
			{
				InputTools.CompareLastActiveController(this.khlTXTlioLQGreRDTjlMfkzPbpgbA[j], ref controller, ref num);
			}
			break;
		}
		}
		return controller;
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x0004CA5C File Offset: 0x0004AC5C
	public \u0001 oJArOzstQdPTiUOhYFZGPKnrooZh<\u0001>() where \u0001 : Controller
	{
		Type typeFromHandle = typeof(\u0001);
		if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Joystick)))
		{
			return this.oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType.Joystick) as \u0001;
		}
		if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Keyboard)))
		{
			return this.oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType.Keyboard) as \u0001;
		}
		if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(CustomController)))
		{
			return this.oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType.Custom) as \u0001;
		}
		if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Mouse)))
		{
			return this.oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType.Mouse) as \u0001;
		}
		throw new NotImplementedException();
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0004CB0C File Offset: 0x0004AD0C
	public ControllerType sflFlIKIGzMVMAMsQYKjCngZroriA()
	{
		Controller controller = this.oJArOzstQdPTiUOhYFZGPKnrooZh();
		if (controller != null)
		{
			return controller.type;
		}
		return ControllerType.Keyboard;
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x000182A7 File Offset: 0x000164A7
	public void yqPlEUJmqHJxdCajCGPHBjPfqiVN(ActiveControllerChangedDelegate A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		this.uCRByBCSLMdOzEIZrmcRjfdPICokA = true;
		this.sIjmaEkNkQQzXHQLigveialZBdYT.wznEvMCKWVodbdWBxueAKJNxjCldA(A_1);
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x000182C0 File Offset: 0x000164C0
	public void yqPlEUJmqHJxdCajCGPHBjPfqiVN(ActiveControllerChangedDelegate A_1, ControllerType A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		this.uCRByBCSLMdOzEIZrmcRjfdPICokA = true;
		this.sIjmaEkNkQQzXHQLigveialZBdYT.wznEvMCKWVodbdWBxueAKJNxjCldA(A_1, A_2);
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x000182DA File Offset: 0x000164DA
	public void wsoQuPtgcJyYWbLiKiRMPNnQiaio(ActiveControllerChangedDelegate A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		this.sIjmaEkNkQQzXHQLigveialZBdYT.NNbHAgIqxtbQYqtcidSSvFCrppOU(A_1);
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x000182EC File Offset: 0x000164EC
	public void BYMYdKZuEPbvLFMBJbJfkTcfqZyXA(ActiveControllerChangedDelegate A_1, ControllerType A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		this.sIjmaEkNkQQzXHQLigveialZBdYT.NNbHAgIqxtbQYqtcidSSvFCrppOU(A_1, A_2);
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x000182FF File Offset: 0x000164FF
	public void HysGtQfXXsaUdojGCZdmfUgtcFJT()
	{
		this.sIjmaEkNkQQzXHQLigveialZBdYT.XAirnyQMgVEOfKycQSuOAyFtPbzG();
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x0001830C File Offset: 0x0001650C
	public void yqPlEUJmqHJxdCajCGPHBjPfqiVN(int A_1, PlayerActiveControllerChangedDelegate A_2)
	{
		if (A_2 == null)
		{
			return;
		}
		if (A_1 == 9999999)
		{
			this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.wznEvMCKWVodbdWBxueAKJNxjCldA(A_2);
		}
		else
		{
			if (A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
			{
				return;
			}
			this.sscNGjhfoJafLCaCooSMeKTzGqqd[A_1].wznEvMCKWVodbdWBxueAKJNxjCldA(A_2);
		}
		this.uCRByBCSLMdOzEIZrmcRjfdPICokA = true;
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00018347 File Offset: 0x00016547
	public void yqPlEUJmqHJxdCajCGPHBjPfqiVN(int A_1, PlayerActiveControllerChangedDelegate A_2, ControllerType A_3)
	{
		if (A_2 == null)
		{
			return;
		}
		if (A_1 == 9999999)
		{
			this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.wznEvMCKWVodbdWBxueAKJNxjCldA(A_2, A_3);
		}
		else
		{
			if (A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
			{
				return;
			}
			this.sscNGjhfoJafLCaCooSMeKTzGqqd[A_1].wznEvMCKWVodbdWBxueAKJNxjCldA(A_2, A_3);
		}
		this.uCRByBCSLMdOzEIZrmcRjfdPICokA = true;
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x00018384 File Offset: 0x00016584
	public void wsoQuPtgcJyYWbLiKiRMPNnQiaio(int A_1, PlayerActiveControllerChangedDelegate A_2)
	{
		if (A_2 == null)
		{
			return;
		}
		if (A_1 == 9999999)
		{
			this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.NNbHAgIqxtbQYqtcidSSvFCrppOU(A_2);
			return;
		}
		if (A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return;
		}
		this.sscNGjhfoJafLCaCooSMeKTzGqqd[A_1].NNbHAgIqxtbQYqtcidSSvFCrppOU(A_2);
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x000183B7 File Offset: 0x000165B7
	public void wsoQuPtgcJyYWbLiKiRMPNnQiaio(int A_1, PlayerActiveControllerChangedDelegate A_2, ControllerType A_3)
	{
		if (A_2 == null)
		{
			return;
		}
		if (A_1 == 9999999)
		{
			this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.NNbHAgIqxtbQYqtcidSSvFCrppOU(A_2, A_3);
			return;
		}
		if (A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return;
		}
		this.sscNGjhfoJafLCaCooSMeKTzGqqd[A_1].NNbHAgIqxtbQYqtcidSSvFCrppOU(A_2, A_3);
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x000183EC File Offset: 0x000165EC
	public void HysGtQfXXsaUdojGCZdmfUgtcFJT(int A_1)
	{
		if (A_1 == 9999999)
		{
			this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			return;
		}
		if (A_1 >= this.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return;
		}
		this.sscNGjhfoJafLCaCooSMeKTzGqqd[A_1].XAirnyQMgVEOfKycQSuOAyFtPbzG();
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0004CB2C File Offset: 0x0004AD2C
	private void JRQeZxmvdYhEEuPzHlHBepBnJvoT()
	{
		if (this.sIjmaEkNkQQzXHQLigveialZBdYT.qnZFbdSrFMhQrxFAVZHDkSLzcaQBA > 0)
		{
			this.sIjmaEkNkQQzXHQLigveialZBdYT.viefUZudrPdJHqCiDGcmizNMEyGDA(-1, this.oJArOzstQdPTiUOhYFZGPKnrooZh(), this.oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType.Joystick), this.oJArOzstQdPTiUOhYFZGPKnrooZh(ControllerType.Custom));
		}
		if (this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.qnZFbdSrFMhQrxFAVZHDkSLzcaQBA > 0)
		{
			Player.ControllerHelper controllers = this.qBkPIrBdKABUjFQZiZiirjqogVQgb.eyprSwbnyMpwhnDTrJvaSChKfteiA().controllers;
			this.sxWPNRLuXCvydPOsqPUfUbfelbmJ.viefUZudrPdJHqCiDGcmizNMEyGDA(9999999, controllers.GetLastActiveController(), controllers.GetLastActiveController(ControllerType.Joystick), controllers.GetLastActiveController(ControllerType.Custom));
		}
		for (int i = 0; i < this.ZbacbiJJOBjPXALlLmOiZCMZjPxC; i++)
		{
			if (this.sscNGjhfoJafLCaCooSMeKTzGqqd[i].qnZFbdSrFMhQrxFAVZHDkSLzcaQBA != 0)
			{
				Player.ControllerHelper controllers2 = this.qBkPIrBdKABUjFQZiZiirjqogVQgb.WFyVDctbLoKUpSGbjPjNqYjHYdsE[i].controllers;
				this.sscNGjhfoJafLCaCooSMeKTzGqqd[i].viefUZudrPdJHqCiDGcmizNMEyGDA(i, controllers2.GetLastActiveController(), controllers2.GetLastActiveController(ControllerType.Joystick), controllers2.GetLastActiveController(ControllerType.Custom));
			}
		}
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x0004CC04 File Offset: 0x0004AE04
	public void gdKIGMQDFZvAmOtvxiMDfwyBiJmR(ThrottleCalibrationMode A_1)
	{
		for (int i = 0; i < this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count; i++)
		{
			if (this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i] != null)
			{
				this.gdKIGMQDFZvAmOtvxiMDfwyBiJmR(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i], A_1);
			}
		}
		for (int j = 0; j < this.ylweIVJmoikCtBzXBnqePNjqQfCnA.Count; j++)
		{
			if (this.ylweIVJmoikCtBzXBnqePNjqQfCnA[j] != null)
			{
				this.gdKIGMQDFZvAmOtvxiMDfwyBiJmR(this.ylweIVJmoikCtBzXBnqePNjqQfCnA[j], A_1);
			}
		}
		for (int k = 0; k < this.JmyqSaCPdcepzOqChfOsHRHIaspm; k++)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[k] != null)
			{
				this.gdKIGMQDFZvAmOtvxiMDfwyBiJmR(this.khlTXTlioLQGreRDTjlMfkzPbpgbA[k], A_1);
			}
		}
		this.gdKIGMQDFZvAmOtvxiMDfwyBiJmR(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq, A_1);
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0004CCC0 File Offset: 0x0004AEC0
	private void gdKIGMQDFZvAmOtvxiMDfwyBiJmR(ControllerWithAxes A_1, ThrottleCalibrationMode A_2)
	{
		IList<Controller.Axis> axes = A_1.Axes;
		for (int i = 0; i < A_1.axisCount; i++)
		{
			if (axes[i].LvfJqOLIbTPMOoCLtuLbRVmWCilB._specialAxisType == SpecialAxisType.Throttle)
			{
				A_1.calibrationMap.Axes[i].calibrationMode = EnumConverter.ToAlternateAxisCalibrationType(A_2);
			}
		}
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x00018419 File Offset: 0x00016619
	public IList<\u0001> lVAuxYaHyfSzvhUkdUWzvIQBNAMd<\u0001>() where \u0001 : IControllerTemplate
	{
		return this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xeaaMXRduwbNwHwykabZMzHxfShH<\u0001>();
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00018426 File Offset: 0x00016626
	private int UbxiUFhYqBHyibeIbZJNKHpyANAK
	{
		get
		{
			int dlklzonjEnuonlSflLqMgvKxFMmO = this.DLKlzonjEnuonlSflLqMgvKxFMmO;
			this.DLKlzonjEnuonlSflLqMgvKxFMmO++;
			if (this.DLKlzonjEnuonlSflLqMgvKxFMmO >= 2147483647)
			{
				this.DLKlzonjEnuonlSflLqMgvKxFMmO = 0;
			}
			return dlklzonjEnuonlSflLqMgvKxFMmO;
		}
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0004CD18 File Offset: 0x0004AF18
	private void ghcFXaeluEzFoqotslqiBdlfTausB(List<InputBehavior> A_1)
	{
		this.ZoOYVYXyKWEXDsGoVwPqOHfygLal = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal;
		this.qBkPIrBdKABUjFQZiZiirjqogVQgb = ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb;
		this.JMOUxigrrYfimLHzkBZlIAnzjgLGA = new List<Joystick>();
		this.ylweIVJmoikCtBzXBnqePNjqQfCnA = new List<Joystick>();
		this.khlTXTlioLQGreRDTjlMfkzPbpgbA = new List<CustomController>();
		this.tbbeFAaejACKtiQpBciUSBzLlIkuA = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.tbbeFAaejACKtiQpBciUSBzLlIkuA;
		this.ZbacbiJJOBjPXALlLmOiZCMZjPxC = this.qBkPIrBdKABUjFQZiZiirjqogVQgb.ZbacbiJJOBjPXALlLmOiZCMZjPxC;
		this.sjaaDrmasuvqrMdRTsTgmfEiaUCGA = new Action<bool, int, int>(this.lULNxUoTaMAMokXAjxaYoCxuWtio);
		this.DLKlzonjEnuonlSflLqMgvKxFMmO = 0;
		this.yVYDhtWPohtWsFAXqpeCGZLKwUlS = new ADictionary<int, wyLTgoXsbiQeqErVVzuSYAwFkhfE.gZmoVfSQpkOlCNsmBfpdKvmxKecQA>();
		this.yVYDhtWPohtWsFAXqpeCGZLKwUlS.Add(ReInput.players.GetSystemPlayer().id, new wyLTgoXsbiQeqErVVzuSYAwFkhfE.gZmoVfSQpkOlCNsmBfpdKvmxKecQA(A_1));
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			this.yVYDhtWPohtWsFAXqpeCGZLKwUlS.Add(players[i].id, new wyLTgoXsbiQeqErVVzuSYAwFkhfE.gZmoVfSQpkOlCNsmBfpdKvmxKecQA(A_1));
		}
		this.JKAQanffeYfBkMyHEHxFCvivmqAI = new ReadOnlyCollection<Joystick>(this.JMOUxigrrYfimLHzkBZlIAnzjgLGA);
		this.LQSETzfOnYhRmiOXzcLwVyikGIyMA = new ReadOnlyCollection<CustomController>(this.khlTXTlioLQGreRDTjlMfkzPbpgbA);
		HHUgoGscljksMCrhxeFKtowFweVp.BxFsoUOyNVwLDLLbLjzUbBsunfss(this.kBIVBAnptZIPqZxdFccWYxPmgbeY);
		this.hPuuCwRKcFHuanoJiLkQXQGXNtwt = new HHUgoGscljksMCrhxeFKtowFweVp[(this.ZbacbiJJOBjPXALlLmOiZCMZjPxC + 1) * this.tbbeFAaejACKtiQpBciUSBzLlIkuA];
		int num = 0;
		this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA = new HHUgoGscljksMCrhxeFKtowFweVp[this.tbbeFAaejACKtiQpBciUSBzLlIkuA];
		for (int j = 0; j < this.tbbeFAaejACKtiQpBciUSBzLlIkuA; j++)
		{
			InputAction inputAction = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.hvhvqAplyNBnAjEIweuSVzcCIAlx(j);
			InputBehavior inputBehavior = this.yVYDhtWPohtWsFAXqpeCGZLKwUlS[9999999].yhVvxUHazZleHvDySyubjInzMiaH(inputAction.behaviorId);
			HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = new HHUgoGscljksMCrhxeFKtowFweVp(9999999, inputAction, inputBehavior, this.kBIVBAnptZIPqZxdFccWYxPmgbeY);
			this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[j] = hhugoGscljksMCrhxeFKtowFweVp;
			this.hPuuCwRKcFHuanoJiLkQXQGXNtwt[num] = hhugoGscljksMCrhxeFKtowFweVp;
			num++;
		}
		this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp = new HHUgoGscljksMCrhxeFKtowFweVp[this.ZbacbiJJOBjPXALlLmOiZCMZjPxC, this.tbbeFAaejACKtiQpBciUSBzLlIkuA];
		for (int k = 0; k < this.ZbacbiJJOBjPXALlLmOiZCMZjPxC; k++)
		{
			for (int l = 0; l < this.tbbeFAaejACKtiQpBciUSBzLlIkuA; l++)
			{
				InputAction inputAction2 = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.hvhvqAplyNBnAjEIweuSVzcCIAlx(l);
				InputBehavior inputBehavior2 = this.yVYDhtWPohtWsFAXqpeCGZLKwUlS[players[k].id].yhVvxUHazZleHvDySyubjInzMiaH(inputAction2.behaviorId);
				HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp2 = new HHUgoGscljksMCrhxeFKtowFweVp(k, inputAction2, inputBehavior2, this.kBIVBAnptZIPqZxdFccWYxPmgbeY);
				this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[k, l] = hhugoGscljksMCrhxeFKtowFweVp2;
				this.hPuuCwRKcFHuanoJiLkQXQGXNtwt[num] = hhugoGscljksMCrhxeFKtowFweVp2;
				num++;
			}
		}
		IList<Player_Editor> list = ReInput.UserData.TRvUaLrMncncNICwNGjxXhhpJuuS;
		if (list == null)
		{
			throw new ArgumentNullException("Players cannot be null!");
		}
		for (int m = 0; m < list.Count; m++)
		{
			List<Player_Editor.CreateControllerInfo> startingCustomControllers = list[m].startingCustomControllers;
			if (startingCustomControllers != null)
			{
				for (int n = 0; n < startingCustomControllers.Count; n++)
				{
					CustomController customController = this.iVWctTldefefEyMgfQbAFrzOguLn(startingCustomControllers[n].sourceId);
					if (customController != null)
					{
						customController.tag = startingCustomControllers[n].tag;
						int num2 = ((m == 0) ? 9999999 : (m - 1));
						Player player = this.qBkPIrBdKABUjFQZiZiirjqogVQgb.rdwEyZeVoKvhVdTZCGBTblnkIBfJc(num2);
						if (player != null)
						{
							player.controllers.hOMczTHDZDbLGUnXKQZBIzUngiIvA(customController, false);
						}
					}
				}
			}
		}
		this.TwoilSLDzXSVjOTNaUSkTHYxFJxo = new hFWoKPhQJAaINXsaWmSsRlOchUNU();
		this.WTsEGVgnYKHKlDniECyUPJEHtJspB = new hFWoKPhQJAaINXsaWmSsRlOchUNU[this.ZbacbiJJOBjPXALlLmOiZCMZjPxC];
		for (int num3 = 0; num3 < this.ZbacbiJJOBjPXALlLmOiZCMZjPxC; num3++)
		{
			this.WTsEGVgnYKHKlDniECyUPJEHtJspB[num3] = new hFWoKPhQJAaINXsaWmSsRlOchUNU();
		}
		this.sIjmaEkNkQQzXHQLigveialZBdYT = new NKhXQUAnWLXoRzqcCFrqQczaQAYi<ActiveControllerChangedDelegate>();
		this.sxWPNRLuXCvydPOsqPUfUbfelbmJ = new NKhXQUAnWLXoRzqcCFrqQczaQAYi<PlayerActiveControllerChangedDelegate>();
		this.sscNGjhfoJafLCaCooSMeKTzGqqd = new NKhXQUAnWLXoRzqcCFrqQczaQAYi<PlayerActiveControllerChangedDelegate>[this.qBkPIrBdKABUjFQZiZiirjqogVQgb.ZbacbiJJOBjPXALlLmOiZCMZjPxC];
		ArrayTools.Populate<NKhXQUAnWLXoRzqcCFrqQczaQAYi<PlayerActiveControllerChangedDelegate>>(this.sscNGjhfoJafLCaCooSMeKTzGqqd);
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0004D0AC File Offset: 0x0004B2AC
	private void apCDowKoiZjGPIawBkFKhegMKtYS(UpdateLoopType A_1)
	{
		int count = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count;
		for (int i = 0; i < count; i++)
		{
			Joystick joystick = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i];
			if (joystick.enabled)
			{
				this.srgtqjZpMjnCddvnTmFSYdwXdetHA.Invoke(joystick.qSXCWVoXWQZQsnAFoOQWvjzfVfIH, joystick.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
				joystick.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
			}
		}
		if (this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.enabled)
		{
			this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
		}
		else if (this.zmdYUvXZbOhmejnkFGZMhPDevtHsA)
		{
			this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.EGStzejXDkbVTyWoCNasjJUYidVX(A_1);
		}
		if (this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.enabled)
		{
			this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
		}
		int count2 = this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count;
		for (int j = 0; j < count2; j++)
		{
			CustomController customController = this.khlTXTlioLQGreRDTjlMfkzPbpgbA[j];
			if (customController.enabled)
			{
				customController.cEzCKRaUWCRFMQEVBqKbJmLAQyVUB();
				customController.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
			}
		}
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0004D190 File Offset: 0x0004B390
	private void BwXqwYMmcJsGRAaatubSSIDXbHAiA(UpdateLoopType A_1)
	{
		HHUgoGscljksMCrhxeFKtowFweVp.KugBbCRUzbhILBSSnPeCTNFOZwzsA(A_1);
		Player[] array = this.qBkPIrBdKABUjFQZiZiirjqogVQgb.AtAUGWstXfsGNuWkiTxEUHtLbZzm;
		int num = array.Length;
		bool enabled = this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.enabled;
		if (enabled)
		{
			for (int i = 0; i < num; i++)
			{
				IList<KeyboardMap> maps = array[i].controllers.maps.GetMaps<KeyboardMap>(0);
				int count = maps.Count;
				for (int j = 0; j < count; j++)
				{
					if (maps[j].enabled)
					{
						this.cRgLBNQhzywKOgjWtKpnGZWfBoNg.YGUBJJJwfGyTAfXmgJucAtMlEjQCb(maps[j]);
					}
				}
			}
		}
		bool enabled2 = this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.enabled;
		for (int k = 0; k < num; k++)
		{
			Player.ControllerHelper controllers = array[k].controllers;
			controllers.LXYblxgxQVnogcZcZsIKVXDycyeW(this.sjaaDrmasuvqrMdRTsTgmfEiaUCGA);
			if (enabled || this.zmdYUvXZbOhmejnkFGZMhPDevtHsA)
			{
				controllers.uVtoRNzIwkoFXINGbsjpeluDfmWAA(this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA, this.cRgLBNQhzywKOgjWtKpnGZWfBoNg, this.sjaaDrmasuvqrMdRTsTgmfEiaUCGA);
			}
			if (enabled2)
			{
				controllers.xBJUqSdmMYGJvFhGWNtvAbYLinIDb(this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq, this.sjaaDrmasuvqrMdRTsTgmfEiaUCGA);
			}
			controllers.JVZFuZpXFwlRmPWZfsVQIATcNgRV(this.sjaaDrmasuvqrMdRTsTgmfEiaUCGA);
		}
		for (int l = 0; l < this.hPuuCwRKcFHuanoJiLkQXQGXNtwt.Length; l++)
		{
			if (this.hPuuCwRKcFHuanoJiLkQXQGXNtwt[l].nchliSkmnuQcHAffQxKaOShLRaRr != HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled)
			{
				this.hPuuCwRKcFHuanoJiLkQXQGXNtwt[l].FztljzEGqeBIAsXyoDCmvwnVAMYQ();
			}
		}
		HHUgoGscljksMCrhxeFKtowFweVp.LTBRsVAEJqOGhsfXJfmRrQTJeuDu();
		if (this.eZTaOuCCwygQxqSfFoRZcRczAvNf)
		{
			if (this.TwoilSLDzXSVjOTNaUSkTHYxFJxo.SIHEHdNYMvWpwyCgEemCPEXpbDliA > 0)
			{
				for (int m = 0; m < this.tbbeFAaejACKtiQpBciUSBzLlIkuA; m++)
				{
					HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp = this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[m];
					if (hhugoGscljksMCrhxeFKtowFweVp.nchliSkmnuQcHAffQxKaOShLRaRr != HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled)
					{
						this.TwoilSLDzXSVjOTNaUSkTHYxFJxo.zowiMSzlnnOimQzyiLEsnWWBhXx(hhugoGscljksMCrhxeFKtowFweVp, A_1);
					}
				}
			}
			for (int n = 0; n < this.ZbacbiJJOBjPXALlLmOiZCMZjPxC; n++)
			{
				hFWoKPhQJAaINXsaWmSsRlOchUNU hFWoKPhQJAaINXsaWmSsRlOchUNU = this.WTsEGVgnYKHKlDniECyUPJEHtJspB[n];
				if (hFWoKPhQJAaINXsaWmSsRlOchUNU.SIHEHdNYMvWpwyCgEemCPEXpbDliA != 0)
				{
					for (int num2 = 0; num2 < this.tbbeFAaejACKtiQpBciUSBzLlIkuA; num2++)
					{
						HHUgoGscljksMCrhxeFKtowFweVp hhugoGscljksMCrhxeFKtowFweVp2 = this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[n, num2];
						if (hhugoGscljksMCrhxeFKtowFweVp2.nchliSkmnuQcHAffQxKaOShLRaRr != HHUgoGscljksMCrhxeFKtowFweVp.oRVNUgkBnLmQQxGWbDGJHWGxmBhQA.Disabled)
						{
							hFWoKPhQJAaINXsaWmSsRlOchUNU.zowiMSzlnnOimQzyiLEsnWWBhXx(hhugoGscljksMCrhxeFKtowFweVp2, A_1);
						}
					}
				}
			}
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0004D390 File Offset: 0x0004B590
	private void lULNxUoTaMAMokXAjxaYoCxuWtio(bool A_1, int A_2, int A_3)
	{
		int num = this.ZoOYVYXyKWEXDsGoVwPqOHfygLal.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_3, false);
		if (num < 0)
		{
			return;
		}
		if (A_2 == 9999999)
		{
			this.mRfFjxpbLoiEadZfIzZvAFLUaNIwA[num].QNrsXfXawxgYvBJEPfineuVIkaGw(A_1);
			return;
		}
		this.ZkmavqMYSyGGtkUZjdAUaMkAOlLp[A_2, num].QNrsXfXawxgYvBJEPfineuVIkaGw(A_1);
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x0004D3DC File Offset: 0x0004B5DC
	private void YlIjygAkYUkrINeinaKEgBiqWkveA(BridgedController A_1)
	{
		int num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1.sourceJoystick.rewiredId, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Connected);
		if (num >= 0)
		{
			Logger.LogError("Controller was already in connected list!");
			return;
		}
		num = this.oslAFGispoCFlqojyEhwcKTgtGqCB(A_1.sourceJoystick.rewiredId, wyLTgoXsbiQeqErVVzuSYAwFkhfE.UyEpXrnpnackUzHKtaERFKrhLdNgA.Disconnected);
		Joystick joystick;
		if (num >= 0)
		{
			joystick = this.ylweIVJmoikCtBzXBnqePNjqQfCnA[num];
			this.ylweIVJmoikCtBzXBnqePNjqQfCnA.RemoveAt(num);
			joystick.ZOMzHADTucMddUPYqsoOVjLyKPyh(A_1);
			joystick.isConnected = true;
		}
		else
		{
			joystick = new Joystick(A_1);
		}
		this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Add(joystick);
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Add(joystick);
		this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Sort(new Comparison<Joystick>(Joystick.IXlIlbCnfhEOAKuNXHNXfXFHtApo));
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(joystick);
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0004D490 File Offset: 0x0004B690
	private void RNFtoXpCwtquzSjpXnMPFVaztCKA(int A_1)
	{
		if (A_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (A_1 >= this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count)
		{
			Logger.LogError("Device was not in connected list! Cannot remove!");
			return;
		}
		Joystick joystick = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[A_1];
		joystick.isConnected = false;
		if (this.jvpafTeLNyFsBthfCcapuCRZDoGp != null)
		{
			this.jvpafTeLNyFsBthfCcapuCRZDoGp.Invoke(new ControllerStatusChangedEventArgs(joystick.name, joystick.id, joystick.type));
		}
		if (this.exZvASuffetenZioALpevfzqGatz != null)
		{
			this.exZvASuffetenZioALpevfzqGatz.Invoke(joystick.type, joystick.id);
		}
		this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.RemoveAt(A_1);
		this.ylweIVJmoikCtBzXBnqePNjqQfCnA.Add(joystick);
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Remove(joystick);
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(joystick);
		joystick.XAirnyQMgVEOfKycQSuOAyFtPbzG();
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0004D554 File Offset: 0x0004B754
	private void cVBmSLQwDCIQQrUSApReSidUYZGM()
	{
		for (int i = this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count - 1; i >= 0; i--)
		{
			this.RNFtoXpCwtquzSjpXnMPFVaztCKA(i);
		}
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0004D580 File Offset: 0x0004B780
	private bool hOMczTHDZDbLGUnXKQZBIzUngiIvA(CustomController A_1)
	{
		if (A_1 == null)
		{
			return false;
		}
		for (int i = 0; i < this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count; i++)
		{
			if (this.khlTXTlioLQGreRDTjlMfkzPbpgbA[i] == A_1)
			{
				return true;
			}
		}
		this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Add(A_1);
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Add(A_1);
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.xFktdDKxyAvLPKkcFFjasedljYGB(A_1);
		return true;
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00018450 File Offset: 0x00016650
	private bool zgUCnjxSJFTGmPWWGrCwitvxtgad(CustomController A_1)
	{
		if (A_1 == null)
		{
			return false;
		}
		this.lAKlPKkcRxYxHIQmHWKnSzujuKkj.OPMxMSwYLOJSYSrrSqsyllVdkTHr(A_1);
		this.ixYiWbunVQAoVHVBtDDrkTakdTgv.Remove(A_1);
		return this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Remove(A_1);
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0001847C File Offset: 0x0001667C
	private hFWoKPhQJAaINXsaWmSsRlOchUNU WjwzuMegJiXKQJpUTWCxQaYqWHtI(int A_1)
	{
		if (A_1 == 9999999)
		{
			return this.TwoilSLDzXSVjOTNaUSkTHYxFJxo;
		}
		if (A_1 < 0 || A_1 >= ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.ZbacbiJJOBjPXALlLmOiZCMZjPxC)
		{
			return null;
		}
		return this.WTsEGVgnYKHKlDniECyUPJEHtJspB[A_1];
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x000184A8 File Offset: 0x000166A8
	private void BRjQAosKfQIcOBlFXDrAYdnULYvJA(bool A_1)
	{
		if (!A_1)
		{
			this.cRgLBNQhzywKOgjWtKpnGZWfBoNg.OZVDaFRsVlRllGdttvUMFdoyvTvs();
		}
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0004D5E0 File Offset: 0x0004B7E0
	private void yuxFwDYZDuwBWZsetVEiiRAABbtN(bool A_1)
	{
		this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.yuxFwDYZDuwBWZsetVEiiRAABbtN(A_1);
		this.sQGVNWqEKOzPPpMRFKnDQkpoGYdq.yuxFwDYZDuwBWZsetVEiiRAABbtN(A_1);
		for (int i = 0; i < this.JMOUxigrrYfimLHzkBZlIAnzjgLGA.Count; i++)
		{
			this.JMOUxigrrYfimLHzkBZlIAnzjgLGA[i].yuxFwDYZDuwBWZsetVEiiRAABbtN(A_1);
		}
		for (int j = 0; j < this.khlTXTlioLQGreRDTjlMfkzPbpgbA.Count; j++)
		{
			this.khlTXTlioLQGreRDTjlMfkzPbpgbA[j].yuxFwDYZDuwBWZsetVEiiRAABbtN(A_1);
		}
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x000184B8 File Offset: 0x000166B8
	public void Dispose()
	{
		this.tGqzjExzBSlccHBnMfWxhJMKNAxAA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0004D658 File Offset: 0x0004B858
	protected override void vXMaErbskEnccyUWyRSfWJsZOxCB()
	{
		try
		{
			this.tGqzjExzBSlccHBnMfWxhJMKNAxAA(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0004D688 File Offset: 0x0004B888
	private void tGqzjExzBSlccHBnMfWxhJMKNAxAA(bool A_1)
	{
		if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
		{
			return;
		}
		if (A_1)
		{
			if (this.aLFXmUdtFbjYGREJHqVnsozZyaf is IDisposable)
			{
				(this.aLFXmUdtFbjYGREJHqVnsozZyaf as IDisposable).Dispose();
			}
			if (this.HQasHKJDOHIDEBDlGMxyuvxZhNKUA is IDisposable)
			{
				(this.HQasHKJDOHIDEBDlGMxyuvxZhNKUA as IDisposable).Dispose();
			}
		}
		this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
	}

	// Token: 0x04000688 RID: 1672
	private List<Joystick> JMOUxigrrYfimLHzkBZlIAnzjgLGA;

	// Token: 0x04000689 RID: 1673
	private List<Joystick> ylweIVJmoikCtBzXBnqePNjqQfCnA;

	// Token: 0x0400068A RID: 1674
	private List<CustomController> khlTXTlioLQGreRDTjlMfkzPbpgbA;

	// Token: 0x0400068B RID: 1675
	private List<Controller> ixYiWbunVQAoVHVBtDDrkTakdTgv;

	// Token: 0x0400068C RID: 1676
	private ReadOnlyCollection<Controller> soQyWeORvkDiYDnLDvUPqJyWwcTU;

	// Token: 0x0400068D RID: 1677
	private Keyboard TaGVvMqBzHDfauNfVaJTKAOQpSBmA;

	// Token: 0x0400068E RID: 1678
	private Mouse sQGVNWqEKOzPPpMRFKnDQkpoGYdq;

	// Token: 0x0400068F RID: 1679
	private ConfigVars kBIVBAnptZIPqZxdFccWYxPmgbeY;

	// Token: 0x04000690 RID: 1680
	private HHUgoGscljksMCrhxeFKtowFweVp[] hPuuCwRKcFHuanoJiLkQXQGXNtwt;

	// Token: 0x04000691 RID: 1681
	private HHUgoGscljksMCrhxeFKtowFweVp[] mRfFjxpbLoiEadZfIzZvAFLUaNIwA;

	// Token: 0x04000692 RID: 1682
	private HHUgoGscljksMCrhxeFKtowFweVp[,] ZkmavqMYSyGGtkUZjdAUaMkAOlLp;

	// Token: 0x04000693 RID: 1683
	private NkTDOhsgLEZTrfKweAKBwpHoqAJ cRgLBNQhzywKOgjWtKpnGZWfBoNg;

	// Token: 0x04000694 RID: 1684
	private hFWoKPhQJAaINXsaWmSsRlOchUNU TwoilSLDzXSVjOTNaUSkTHYxFJxo;

	// Token: 0x04000695 RID: 1685
	private hFWoKPhQJAaINXsaWmSsRlOchUNU[] WTsEGVgnYKHKlDniECyUPJEHtJspB;

	// Token: 0x04000696 RID: 1686
	private NKhXQUAnWLXoRzqcCFrqQczaQAYi<ActiveControllerChangedDelegate> sIjmaEkNkQQzXHQLigveialZBdYT;

	// Token: 0x04000697 RID: 1687
	private NKhXQUAnWLXoRzqcCFrqQczaQAYi<PlayerActiveControllerChangedDelegate> sxWPNRLuXCvydPOsqPUfUbfelbmJ;

	// Token: 0x04000698 RID: 1688
	private NKhXQUAnWLXoRzqcCFrqQczaQAYi<PlayerActiveControllerChangedDelegate>[] sscNGjhfoJafLCaCooSMeKTzGqqd;

	// Token: 0x04000699 RID: 1689
	private ADictionary<int, wyLTgoXsbiQeqErVVzuSYAwFkhfE.gZmoVfSQpkOlCNsmBfpdKvmxKecQA> yVYDhtWPohtWsFAXqpeCGZLKwUlS;

	// Token: 0x0400069A RID: 1690
	private readonly kLQfphIbxIBSaSqoaiVCURcwkqlsA lAKlPKkcRxYxHIQmHWKnSzujuKkj;

	// Token: 0x0400069B RID: 1691
	private IList<Joystick> JKAQanffeYfBkMyHEHxFCvivmqAI;

	// Token: 0x0400069C RID: 1692
	private IList<CustomController> LQSETzfOnYhRmiOXzcLwVyikGIyMA;

	// Token: 0x0400069D RID: 1693
	private int qggeEDHEfcdUmFLQqvdTjccUxwvKA;

	// Token: 0x0400069E RID: 1694
	private bool zmdYUvXZbOhmejnkFGZMhPDevtHsA;

	// Token: 0x0400069F RID: 1695
	private bool eZTaOuCCwygQxqSfFoRZcRczAvNf;

	// Token: 0x040006A0 RID: 1696
	private bool uCRByBCSLMdOzEIZrmcRjfdPICokA;

	// Token: 0x040006A1 RID: 1697
	private IUnifiedKeyboardSource aLFXmUdtFbjYGREJHqVnsozZyaf;

	// Token: 0x040006A2 RID: 1698
	private IUnifiedMouseSource HQasHKJDOHIDEBDlGMxyuvxZhNKUA;

	// Token: 0x040006A3 RID: 1699
	private int DLKlzonjEnuonlSflLqMgvKxFMmO;

	// Token: 0x040006A4 RID: 1700
	private uIiJLReLZJIlHDRwwLzsafbVqpPw ZoOYVYXyKWEXDsGoVwPqOHfygLal;

	// Token: 0x040006A5 RID: 1701
	private CpKwoXBKnpRrpulFVawerszWEyfEA qBkPIrBdKABUjFQZiZiirjqogVQgb;

	// Token: 0x040006A6 RID: 1702
	private int ZbacbiJJOBjPXALlLmOiZCMZjPxC;

	// Token: 0x040006A7 RID: 1703
	private int tbbeFAaejACKtiQpBciUSBzLlIkuA;

	// Token: 0x040006A8 RID: 1704
	private Action<int, ControllerDataUpdater> srgtqjZpMjnCddvnTmFSYdwXdetHA;

	// Token: 0x040006A9 RID: 1705
	private Action<bool, int, int> sjaaDrmasuvqrMdRTsTgmfEiaUCGA;

	// Token: 0x040006AA RID: 1706
	private Action<ControllerStatusChangedEventArgs> jvpafTeLNyFsBthfCcapuCRZDoGp;

	// Token: 0x040006AB RID: 1707
	private Action<ControllerType, int> exZvASuffetenZioALpevfzqGatz;

	// Token: 0x040006AC RID: 1708
	private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

	// Token: 0x020000FA RID: 250
	public enum UyEpXrnpnackUzHKtaERFKrhLdNgA
	{
		// Token: 0x040006AE RID: 1710
		Connected,
		// Token: 0x040006AF RID: 1711
		Disconnected
	}

	// Token: 0x020000FB RID: 251
	private class gZmoVfSQpkOlCNsmBfpdKvmxKecQA
	{
		// Token: 0x060008D3 RID: 2259 RVA: 0x0004D6E4 File Offset: 0x0004B8E4
		public gZmoVfSQpkOlCNsmBfpdKvmxKecQA(List<InputBehavior> A_1)
		{
			this.BzeankOCgnDrqjmGiuWjFZneQUaH = new List<InputBehavior>(A_1.Count);
			this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = new ADictionary<int, InputBehavior>();
			int num = 0;
			for (int i = 0; i < A_1.Count; i++)
			{
				InputBehavior inputBehavior = A_1[i].Clone();
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Add(A_1[i].id, inputBehavior);
				this.BzeankOCgnDrqjmGiuWjFZneQUaH.Add(inputBehavior);
				num++;
			}
			this.YQvkVsOAXAGLluERjDixytKImMAd = new ReadOnlyCollection<InputBehavior>(this.BzeankOCgnDrqjmGiuWjFZneQUaH);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0004D76C File Offset: 0x0004B96C
		public InputBehavior yhVvxUHazZleHvDySyubjInzMiaH(int A_1)
		{
			if (this.BzeankOCgnDrqjmGiuWjFZneQUaH.Count == 0)
			{
				return null;
			}
			InputBehavior inputBehavior;
			this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.TryGetValue(A_1, out inputBehavior);
			if (inputBehavior == null)
			{
				return this.BzeankOCgnDrqjmGiuWjFZneQUaH[0];
			}
			return inputBehavior;
		}

		// Token: 0x040006B0 RID: 1712
		public ADictionary<int, InputBehavior> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

		// Token: 0x040006B1 RID: 1713
		public List<InputBehavior> BzeankOCgnDrqjmGiuWjFZneQUaH;

		// Token: 0x040006B2 RID: 1714
		public IList<InputBehavior> YQvkVsOAXAGLluERjDixytKImMAd;
	}
}
