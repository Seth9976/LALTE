using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;

// Token: 0x02000270 RID: 624
internal class aKJZbBDcViMOHnaEFMqVhUKONuwX
{
	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06001062 RID: 4194 RVA: 0x0000B3F6 File Offset: 0x000095F6
	public static bool cTWxiBPmxuyVsKpmXxuZvBDsqbXh
	{
		get
		{
			return (aKJZbBDcViMOHnaEFMqVhUKONuwX.EuXbrMpTNnExlhLQxfnJEBdGeKvnc || aKJZbBDcViMOHnaEFMqVhUKONuwX.FawREQQHeBgfMkLmZBzCTsBvUlss()) && aKJZbBDcViMOHnaEFMqVhUKONuwX.QbmLvVjkcdDFQpzRhoeVBGBrbmSY;
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06001063 RID: 4195 RVA: 0x0000B40D File Offset: 0x0000960D
	public static bool fKrYvkJpmGFxHLdcyLaRZQEzngFO
	{
		get
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.EuXbrMpTNnExlhLQxfnJEBdGeKvnc;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06001064 RID: 4196 RVA: 0x0000B414 File Offset: 0x00009614
	internal static nfyGiLyfjFfHTPngVCMRKQNqXiOt GgbCtyIxIbQtKrSwpepjCAaqgGSVA
	{
		get
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06001065 RID: 4197 RVA: 0x000376C8 File Offset: 0x000358C8
	private static bool QbmLvVjkcdDFQpzRhoeVBGBrbmSY
	{
		get
		{
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.dDzoucibRcHwdGOHimNPkutBeZeT)
			{
				return false;
			}
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.RSLtdmYbHBVyggmCCFQjwFTAMWpS)
			{
				return true;
			}
			try
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.RSLtdmYbHBVyggmCCFQjwFTAMWpS = aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.cpfGTVKviCnWqEiruPlLyYVTIzjZ();
				bool rsltdmYbHBVyggmCCFQjwFTAMWpS = aKJZbBDcViMOHnaEFMqVhUKONuwX.RSLtdmYbHBVyggmCCFQjwFTAMWpS;
			}
			catch
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.dDzoucibRcHwdGOHimNPkutBeZeT = true;
			}
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.RSLtdmYbHBVyggmCCFQjwFTAMWpS;
		}
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x00037720 File Offset: 0x00035920
	public static bool FawREQQHeBgfMkLmZBzCTsBvUlss()
	{
		if (aKJZbBDcViMOHnaEFMqVhUKONuwX.EuXbrMpTNnExlhLQxfnJEBdGeKvnc)
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.QbmLvVjkcdDFQpzRhoeVBGBrbmSY;
		}
		bool flag;
		try
		{
			if (!aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.FawREQQHeBgfMkLmZBzCTsBvUlss())
			{
				throw new Exception("Steam handler could not be initialized");
			}
			if (!aKJZbBDcViMOHnaEFMqVhUKONuwX.QbmLvVjkcdDFQpzRhoeVBGBrbmSY)
			{
				throw new Exception("Steam is not running");
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.BGTKGJQVSulGtMIINrcjEFElEQuw();
			if (!aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.fkuIWKGgkyrjekkPugKpqpLgnGCB())
			{
				throw new Exception("SteamAPI.Init() failed.");
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.EuXbrMpTNnExlhLQxfnJEBdGeKvnc = true;
			List<ValueWatcher> list = new List<ValueWatcher>();
			list.Add(aKJZbBDcViMOHnaEFMqVhUKONuwX.jFyLHPfObZoWueCHQMflscZzJDHK = new ValueWatcher<bool>(false, new Func<bool>(aKJZbBDcViMOHnaEFMqVhUKONuwX.DUTxgQFjxoweDblbuaGRcMpmmgCWA.<>9.wbyRAnoeFgAOTQsYhHfxvZDKJlyD), true));
			aKJZbBDcViMOHnaEFMqVhUKONuwX.YWGpffwesojodTbnPECTcoIoLNbE = list.ToArray();
			flag = true;
		}
		catch (Exception)
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.RSLtdmYbHBVyggmCCFQjwFTAMWpS = false;
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x000377E4 File Offset: 0x000359E4
	public static void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_0)
	{
		if (!aKJZbBDcViMOHnaEFMqVhUKONuwX.EuXbrMpTNnExlhLQxfnJEBdGeKvnc || !aKJZbBDcViMOHnaEFMqVhUKONuwX.QbmLvVjkcdDFQpzRhoeVBGBrbmSY)
		{
			return;
		}
		for (int i = 0; i < aKJZbBDcViMOHnaEFMqVhUKONuwX.YWGpffwesojodTbnPECTcoIoLNbE.Length; i++)
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.YWGpffwesojodTbnPECTcoIoLNbE[i].Update();
		}
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x00037820 File Offset: 0x00035A20
	public static void deuHWHvFhzwbsPVKhKVwPZaKrZpP()
	{
		if (!aKJZbBDcViMOHnaEFMqVhUKONuwX.EuXbrMpTNnExlhLQxfnJEBdGeKvnc)
		{
			return;
		}
		try
		{
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp != null)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.PwsdmStgxaOnhVjCAdjbjPHJkrny();
				aKJZbBDcViMOHnaEFMqVhUKONuwX.GpPbXxAtaymNvIYDczRPnLcqJslK.Free();
			}
		}
		catch
		{
		}
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x00037868 File Offset: 0x00035A68
	public static bool gyLWIDqpGCZMYwXfTpmUKLBadsGX(ulong A_0)
	{
		aKJZbBDcViMOHnaEFMqVhUKONuwX.PHnmdWvYuzrbnyLGxBqtDuzpWJEOA();
		for (int i = 0; i < aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx; i++)
		{
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.XTWmrgNIPyACkbJRWztrbOfbrXAAA[i] == A_0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x00037898 File Offset: 0x00035A98
	public static List<dDzVAOoVELOJGMDTiEQQAXwGygDfA> HyKpeXjVLArPUXVzoEDwTiIFwRGD()
	{
		aKJZbBDcViMOHnaEFMqVhUKONuwX.PHnmdWvYuzrbnyLGxBqtDuzpWJEOA();
		if (aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx == 0)
		{
			return new List<dDzVAOoVELOJGMDTiEQQAXwGygDfA>();
		}
		List<dDzVAOoVELOJGMDTiEQQAXwGygDfA> list = new List<dDzVAOoVELOJGMDTiEQQAXwGygDfA>(aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx);
		for (int i = 0; i < aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx; i++)
		{
			list.Add(new dDzVAOoVELOJGMDTiEQQAXwGygDfA(aKJZbBDcViMOHnaEFMqVhUKONuwX.XTWmrgNIPyACkbJRWztrbOfbrXAAA[i]));
		}
		return list;
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x000378E8 File Offset: 0x00035AE8
	private static void PHnmdWvYuzrbnyLGxBqtDuzpWJEOA()
	{
		int num = aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx;
		for (int i = 0; i < aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx; i++)
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.TuSiWQoJdqWLWjDRqoeQASpKPlzw[i] = aKJZbBDcViMOHnaEFMqVhUKONuwX.XTWmrgNIPyACkbJRWztrbOfbrXAAA[i];
		}
		aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx = aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.rULyEwPnACxSpbMuNErpIsHcyFxdA(aKJZbBDcViMOHnaEFMqVhUKONuwX.GpPbXxAtaymNvIYDczRPnLcqJslK.AddrOfPinnedObject());
		for (int j = 0; j < aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx; j++)
		{
		}
		if (aKJZbBDcViMOHnaEFMqVhUKONuwX.VKTlHLlkhwDgrsSqWBuBGBEqMieeb(aKJZbBDcViMOHnaEFMqVhUKONuwX.zRXudlssyPgxyhLBXwrEsCWdPnIx, num, aKJZbBDcViMOHnaEFMqVhUKONuwX.XTWmrgNIPyACkbJRWztrbOfbrXAAA, aKJZbBDcViMOHnaEFMqVhUKONuwX.TuSiWQoJdqWLWjDRqoeQASpKPlzw))
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.QRwzYghEcMvdreYhbWsUxqRhOmAI();
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x00037960 File Offset: 0x00035B60
	public static void azSagwZdefVpTHmqbTzKmXIEQBOs()
	{
		try
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.tRbtRkrjgHrzOgaFKNOecNXuJXNQ = aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.JMqbQrCwzjhyRXwqQPbkhQpUEIzl;
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.tRbtRkrjgHrzOgaFKNOecNXuJXNQ == null || aKJZbBDcViMOHnaEFMqVhUKONuwX.tRbtRkrjgHrzOgaFKNOecNXuJXNQ.ZxUixBKVbMoKSNNisopjPHMydaDQ() == IntPtr.Zero)
			{
				throw new Exception();
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.ellQqFecVZSXamuOtCJAdfRbBhyA = aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.WDisjeQkePHtSAWHIQSNQrWGMgwf;
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.ellQqFecVZSXamuOtCJAdfRbBhyA == null || aKJZbBDcViMOHnaEFMqVhUKONuwX.ellQqFecVZSXamuOtCJAdfRbBhyA.ZxUixBKVbMoKSNNisopjPHMydaDQ() == IntPtr.Zero)
			{
				throw new Exception();
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp = aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.xbQFubdsJPhRFxAkppiLjGOGuWDib;
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp == null || aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.ZxUixBKVbMoKSNNisopjPHMydaDQ() == IntPtr.Zero)
			{
				throw new Exception();
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.fkuIWKGgkyrjekkPugKpqpLgnGCB();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.ICDZjGvWXkDremcHHAlkuqttdxDL();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.XTWmrgNIPyACkbJRWztrbOfbrXAAA = new ulong[16L];
			aKJZbBDcViMOHnaEFMqVhUKONuwX.GpPbXxAtaymNvIYDczRPnLcqJslK = GCHandle.Alloc(aKJZbBDcViMOHnaEFMqVhUKONuwX.XTWmrgNIPyACkbJRWztrbOfbrXAAA, 3);
			aKJZbBDcViMOHnaEFMqVhUKONuwX.TuSiWQoJdqWLWjDRqoeQASpKPlzw = new ulong[16L];
			aKJZbBDcViMOHnaEFMqVhUKONuwX.QRwzYghEcMvdreYhbWsUxqRhOmAI();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x00037A50 File Offset: 0x00035C50
	private static bool VKTlHLlkhwDgrsSqWBuBGBEqMieeb(int A_0, int A_1, ulong[] A_2, ulong[] A_3)
	{
		if (A_1 != A_0)
		{
			return true;
		}
		for (int i = 0; i < A_0; i++)
		{
			if (A_2[i] != A_3[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00037A7C File Offset: 0x00035C7C
	private static void QRwzYghEcMvdreYhbWsUxqRhOmAI()
	{
		if (aKJZbBDcViMOHnaEFMqVhUKONuwX.sbbpBmkWJVupCcgcatvrRyIYsMiJ)
		{
			return;
		}
		if (aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp == null)
		{
			return;
		}
		try
		{
			string[] array = new string[] { "InGameControls", "MenuControls" };
			Dictionary<string, ulong> dictionary = new Dictionary<string, ulong>();
			for (int i = 0; i < array.Length; i++)
			{
				ulong num = aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.loekDSJeFCManmQwKAgBXXwOoNTd(array[i]);
				if (num != 0UL && !dictionary.ContainsKey(array[i]))
				{
					dictionary.Add(array[i], num);
				}
			}
			dDzVAOoVELOJGMDTiEQQAXwGygDfA.BozqYqKxwiQuLxEKAhfDTzTJEiAU(dictionary);
			string[] array2 = new string[] { "Move", "Camera", "Throttle" };
			string[] array3 = new string[] { "fire", "Jump", "pause_menu", "menu_up", "menu_down", "menu_left", "menu_right", "menu_select", "menu_cancel" };
			Dictionary<string, ulong> dictionary2 = new Dictionary<string, ulong>();
			for (int j = 0; j < array2.Length; j++)
			{
				ulong num2 = aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.paytdFaZcrnqZreLbbTVNEGngXVo(array2[j]);
				if (num2 != 0UL && !dictionary2.ContainsKey(array2[j]))
				{
					dictionary2.Add(array2[j], num2);
				}
			}
			dDzVAOoVELOJGMDTiEQQAXwGygDfA.qnMsEuogwohQfezUNHslfOeISkKw(dictionary2);
			Dictionary<string, ulong> dictionary3 = new Dictionary<string, ulong>();
			for (int k = 0; k < array3.Length; k++)
			{
				ulong num3 = aKJZbBDcViMOHnaEFMqVhUKONuwX.mwBIebUYZQaRqNcZllYkHRbSdVCp.paytdFaZcrnqZreLbbTVNEGngXVo(array3[k]);
				if (num3 != 0UL && !dictionary3.ContainsKey(array3[k]))
				{
					dictionary3.Add(array3[k], num3);
				}
			}
			dDzVAOoVELOJGMDTiEQQAXwGygDfA.WmyTpLXnHMLsVCBzhrCdQweGxZub(dictionary3);
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sbbpBmkWJVupCcgcatvrRyIYsMiJ = dictionary.Count > 0 || dictionary2.Count > 0 || dictionary3.Count > 0;
		}
		catch
		{
		}
	}

	// Token: 0x04002B4A RID: 11082
	private static bool RSLtdmYbHBVyggmCCFQjwFTAMWpS;

	// Token: 0x04002B4B RID: 11083
	private static bool EuXbrMpTNnExlhLQxfnJEBdGeKvnc;

	// Token: 0x04002B4C RID: 11084
	private static hWLcYNmOCEXZgRPauaLoVzzAKljF tRbtRkrjgHrzOgaFKNOecNXuJXNQ;

	// Token: 0x04002B4D RID: 11085
	private static wOnmKqNhTdOABcUzlKeDRbpqEGeHA ellQqFecVZSXamuOtCJAdfRbBhyA;

	// Token: 0x04002B4E RID: 11086
	private static nfyGiLyfjFfHTPngVCMRKQNqXiOt mwBIebUYZQaRqNcZllYkHRbSdVCp;

	// Token: 0x04002B4F RID: 11087
	private static ulong[] XTWmrgNIPyACkbJRWztrbOfbrXAAA;

	// Token: 0x04002B50 RID: 11088
	private static ulong[] TuSiWQoJdqWLWjDRqoeQASpKPlzw;

	// Token: 0x04002B51 RID: 11089
	private static GCHandle GpPbXxAtaymNvIYDczRPnLcqJslK;

	// Token: 0x04002B52 RID: 11090
	private static int zRXudlssyPgxyhLBXwrEsCWdPnIx;

	// Token: 0x04002B53 RID: 11091
	private static bool sbbpBmkWJVupCcgcatvrRyIYsMiJ;

	// Token: 0x04002B54 RID: 11092
	private static bool dDzoucibRcHwdGOHimNPkutBeZeT;

	// Token: 0x04002B55 RID: 11093
	private static ValueWatcher[] YWGpffwesojodTbnPECTcoIoLNbE = new ValueWatcher[0];

	// Token: 0x04002B56 RID: 11094
	private static ValueWatcher<bool> jFyLHPfObZoWueCHQMflscZzJDHK;

	// Token: 0x02000271 RID: 625
	private static class FVCPbPEpnSdnVJMlavCbqkESdoZV
	{
		// Token: 0x06001071 RID: 4209 RVA: 0x00037C4C File Offset: 0x00035E4C
		public static bool FawREQQHeBgfMkLmZBzCTsBvUlss()
		{
			if (aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.EuXbrMpTNnExlhLQxfnJEBdGeKvnc)
			{
				return true;
			}
			bool flag = SystemInfo.is64Bit && aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.goiamoSBUGyJyHmkJioTkCrgvRXV();
			if (!flag && !aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.HiWVIFVpgHKdHGJMxAVHPOjiXqcw())
			{
				return false;
			}
			try
			{
				if (flag)
				{
					aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.FxTyPrDNyyBNfafwhSKyjgJsbjYr();
				}
				else
				{
					aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.chdsRWLGmTqeMbRnwwFckrGmOjJi();
				}
				aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.EuXbrMpTNnExlhLQxfnJEBdGeKvnc = true;
			}
			catch
			{
			}
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.EuXbrMpTNnExlhLQxfnJEBdGeKvnc;
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0000B428 File Offset: 0x00009628
		private static bool HiWVIFVpgHKdHGJMxAVHPOjiXqcw()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.cdIPDBAqcyXInFhPBWzRpTqrOUJs();
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0000B42F File Offset: 0x0000962F
		private static bool cdIPDBAqcyXInFhPBWzRpTqrOUJs()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.azSagwZdefVpTHmqbTzKmXIEQBOs();
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0000B436 File Offset: 0x00009636
		private static bool goiamoSBUGyJyHmkJioTkCrgvRXV()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.cvQdshufeeThIkqbLZtUXmdWSTEO();
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0000B43D File Offset: 0x0000963D
		private static bool cvQdshufeeThIkqbLZtUXmdWSTEO()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.azSagwZdefVpTHmqbTzKmXIEQBOs();
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0000B444 File Offset: 0x00009644
		private static void chdsRWLGmTqeMbRnwwFckrGmOjJi()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.MmVAjSNTNKxYbaCHHqpNddfMIVaEA();
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0000B44B File Offset: 0x0000964B
		private static void MmVAjSNTNKxYbaCHHqpNddfMIVaEA()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc = new aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR();
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0000B457 File Offset: 0x00009657
		private static void FxTyPrDNyyBNfafwhSKyjgJsbjYr()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.QKPtvLuuUeinvefZBmpVLEXdbiNV();
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0000B45E File Offset: 0x0000965E
		private static void QKPtvLuuUeinvefZBmpVLEXdbiNV()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc = new aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk();
		}

		// Token: 0x04002B57 RID: 11095
		public static aKJZbBDcViMOHnaEFMqVhUKONuwX.phSSQFOieMYyVSRWDSwgAKMiUQlM qLcfyhHRIRlWcaqDARFghfnoswAHc;

		// Token: 0x04002B58 RID: 11096
		private static bool EuXbrMpTNnExlhLQxfnJEBdGeKvnc;
	}

	// Token: 0x02000272 RID: 626
	private abstract class phSSQFOieMYyVSRWDSwgAKMiUQlM
	{
		// Token: 0x0600107A RID: 4218
		public abstract IntPtr qsoaKViaVAiyArJrztIRQxeDXJzoA();

		// Token: 0x0600107B RID: 4219
		public abstract IntPtr ERvgtdTluABjrLtyqxCHeuXJQfit();

		// Token: 0x0600107C RID: 4220
		public abstract bool cpfGTVKviCnWqEiruPlLyYVTIzjZ();

		// Token: 0x0600107D RID: 4221
		public abstract void ZessRuKVnBvpzxvaKlBzOhMzfiJC(uint);

		// Token: 0x0600107E RID: 4222
		public abstract void BGTKGJQVSulGtMIINrcjEFElEQuw();

		// Token: 0x0600107F RID: 4223
		public abstract void YHxdrFnBniXUFMiMaolWmqyxTeWS();

		// Token: 0x06001080 RID: 4224
		public abstract void wTQVHUpLvhLvapbFzUzfuOHqpZJn(IntPtr, int);

		// Token: 0x06001081 RID: 4225
		public abstract void aevKuoimIlKiPWfNytsMXHuPewMU(IntPtr);

		// Token: 0x06001082 RID: 4226
		public abstract uint FYHEkOxEyOACcschFtnjILxBRxck();

		// Token: 0x06001083 RID: 4227
		public abstract uint ZwVZkTAGxoPfZVkYnbZzsOmAUaDt();

		// Token: 0x06001084 RID: 4228
		public abstract uint iLMnYhYAJvGEwJDCuzZvJroxZjBUA(IntPtr);

		// Token: 0x06001085 RID: 4229
		public abstract bool FOjlwliCeouwWqdKYasnkLpeqOZv(IntPtr, uint);

		// Token: 0x06001086 RID: 4230
		public abstract uint SGxQkuSfVCAcDDghJyBJNyKCCZBFb(IntPtr, uint);

		// Token: 0x06001087 RID: 4231
		public abstract uint CQzRetkDEAEwxHvFLErXuSfbtWiBA(IntPtr, ref uint, uint);

		// Token: 0x06001088 RID: 4232
		public abstract void imIoxsuTFAzaqIwsBgnVdwMSJmtD(IntPtr, uint, uint);

		// Token: 0x06001089 RID: 4233
		public abstract IntPtr MRTpvcpeNAeuAvhislpSHqiAagvr(IntPtr, uint, uint, string);

		// Token: 0x0600108A RID: 4234
		public abstract IntPtr iyVpbbZGVbthdRPBadQutJIAPBvv(IntPtr, uint, uint, string);

		// Token: 0x0600108B RID: 4235
		public abstract void mbXOLGnnqQAjNEqitndQRweAFbghA(IntPtr, uint, char);

		// Token: 0x0600108C RID: 4236
		public abstract IntPtr zDSXwpxuxWetteRLDrhMNXsIDGsC(IntPtr, uint, uint, string);

		// Token: 0x0600108D RID: 4237
		public abstract IntPtr SoZfWGDyXVBVoqRTexSGMnJCkdmW(IntPtr, uint, string);

		// Token: 0x0600108E RID: 4238
		public abstract IntPtr JqqDLFDWXarzcugtdeMCQcuDrMKT(IntPtr, uint, uint, string);

		// Token: 0x0600108F RID: 4239
		public abstract IntPtr gXOMGjWtYGxDWDWBuhaIIAMpElKg(IntPtr, uint, uint, string);

		// Token: 0x06001090 RID: 4240
		public abstract IntPtr lDCdZxiBLywSptnsiRnDNWxlbHdCb(IntPtr, uint, uint, string);

		// Token: 0x06001091 RID: 4241
		public abstract IntPtr OvomlpTNmldwpgYIDeEdUcAyWYcs(IntPtr, uint, uint, string);

		// Token: 0x06001092 RID: 4242
		public abstract IntPtr OgpZVgcCHCrUXcUWQHsEwdXzxCru(IntPtr, uint, uint, string);

		// Token: 0x06001093 RID: 4243
		public abstract IntPtr ZngmUzVkPeHvrgjIrWcVtoOhfLAfA(IntPtr, uint, uint, string);

		// Token: 0x06001094 RID: 4244
		public abstract IntPtr BxBlaSTzfGjdUSRfPaAKSDuanSdp(IntPtr, uint, uint, string);

		// Token: 0x06001095 RID: 4245
		public abstract IntPtr lvaGbjYxyJueDNTowEQZLqpkeRfAA(IntPtr, uint, uint, string);

		// Token: 0x06001096 RID: 4246
		public abstract IntPtr vhWIpgIxSGbwBMYnaRISjolVxpSV(IntPtr, uint, uint, string);

		// Token: 0x06001097 RID: 4247
		public abstract uint pDtliptQJodTUHisbXfUpoLUIimP(IntPtr);

		// Token: 0x06001098 RID: 4248
		public abstract void BBAYlAOiaakXFrUSFwBVlCmfxjxJ(IntPtr, IntPtr);

		// Token: 0x06001099 RID: 4249
		public abstract bool YaViDUNRPLKosWWagQxmjBwssmFG(IntPtr);

		// Token: 0x0600109A RID: 4250
		public abstract IntPtr jlYfybdnIbcOQYmJDGKqifneouqk(IntPtr, uint, uint, string);

		// Token: 0x0600109B RID: 4251
		public abstract IntPtr fkwWFkWRMcNAMOkdJnjOtBVagTijA(IntPtr, uint, uint, string);

		// Token: 0x0600109C RID: 4252
		public abstract IntPtr EqYzXIskxJLfOUPClzQaacsqvaDx(IntPtr, uint, uint, string);

		// Token: 0x0600109D RID: 4253
		public abstract IntPtr dXSrZZceCwORgNRILYoChBUOGRgr(IntPtr, uint, uint, string);

		// Token: 0x0600109E RID: 4254
		public abstract IntPtr HtqtcawUVvhseJRPWeNJxcHoEkmAA(IntPtr, uint, uint, string);

		// Token: 0x0600109F RID: 4255
		public abstract IntPtr nnkFFugxIQQaQPtxmqPLdkqNfoOr(IntPtr, uint, uint, string);

		// Token: 0x060010A0 RID: 4256
		public abstract IntPtr RBEUkoZVoTgWKKiLKXMloEtuegmf(IntPtr, uint, uint, string);

		// Token: 0x060010A1 RID: 4257
		public abstract IntPtr BfPXhIjOmslWvdLmiCJjzpsIugnU(IntPtr, uint, uint, string);

		// Token: 0x060010A2 RID: 4258
		public abstract IntPtr SAoBRomFDaiCgiXvdzpTBVTHbenEb(IntPtr, uint, uint, string);

		// Token: 0x060010A3 RID: 4259
		public abstract IntPtr HqOLlaZkTTEnoJmjxKdrYydIKhjd(IntPtr, uint, uint, string);

		// Token: 0x060010A4 RID: 4260
		public abstract bool lREMlJnHJjhqTOrBpqArgWhfHjFg(IntPtr);

		// Token: 0x060010A5 RID: 4261
		public abstract bool hgZrootfPRznUWEAGBHcViOrdcRk(IntPtr);

		// Token: 0x060010A6 RID: 4262
		public abstract bool qXmQWilNvlTGXIfWcIOTyuJBacqx(IntPtr);

		// Token: 0x060010A7 RID: 4263
		public abstract int iouZThGMwXYQrCTbfjkvwoaIBqjf(IntPtr, ulong[]);

		// Token: 0x060010A8 RID: 4264
		public abstract int iouZThGMwXYQrCTbfjkvwoaIBqjf(IntPtr, IntPtr);

		// Token: 0x060010A9 RID: 4265
		public abstract bool iHNHzUETsanHMlDqqsMHclsbCyYx(IntPtr, ulong);

		// Token: 0x060010AA RID: 4266
		public abstract ulong kifVdkqdlFRFizQgOucwlwZZbGQx(IntPtr, string);

		// Token: 0x060010AB RID: 4267
		public abstract void rutoslhdBseuUbXCXVYdtVyOqXOUA(IntPtr, ulong, ulong);

		// Token: 0x060010AC RID: 4268
		public abstract ulong iOnvAAUHqMbedHIwcbENQHyCzZiN(IntPtr, ulong);

		// Token: 0x060010AD RID: 4269
		public abstract ulong BIVjjAskLxnUFdMxfWIWbkvkDbWH(IntPtr, string);

		// Token: 0x060010AE RID: 4270
		public abstract PPgMDetHwTRWvDBIryVGLOZscnYx lYzHGRQLXvNHWyIYabLgAUIQVllEA(IntPtr, ulong, ulong);

		// Token: 0x060010AF RID: 4271
		public abstract int jHivUHLgPliRzEFETqebjCnYjNbl(IntPtr, ulong, ulong, ulong, ref uint);

		// Token: 0x060010B0 RID: 4272
		public abstract int jHivUHLgPliRzEFETqebjCnYjNbl(IntPtr, ulong, ulong, ulong, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[]);

		// Token: 0x060010B1 RID: 4273
		public abstract ulong eyVrrLdbpOElnksRCckZvnZSRidJA(IntPtr, string);

		// Token: 0x060010B2 RID: 4274
		public abstract wIFHtfnqnmUTZyJRXHCZPpFEVNIB YovpYmbbjPVdMXEhOQzmNtcCcRpJ(IntPtr, ulong, ulong);

		// Token: 0x060010B3 RID: 4275
		public abstract int EhfwxURStzkTgCKTmFbyKQRiLpzQ(IntPtr, ulong, ulong, ulong, ref uint);

		// Token: 0x060010B4 RID: 4276
		public abstract int EhfwxURStzkTgCKTmFbyKQRiLpzQ(IntPtr, ulong, ulong, ulong, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[]);

		// Token: 0x060010B5 RID: 4277
		public abstract void tZMgDAenaHFQHjwqoZNVXHsjfujfA(IntPtr, ulong, ulong);

		// Token: 0x060010B6 RID: 4278
		public abstract void ggZLfUQBRGhWuthRVdxPuddLGiOHA(IntPtr, ulong, uint, ushort);

		// Token: 0x060010B7 RID: 4279
		public abstract uint LnLHAWpavDuATFOMEEgXmOGCnhkh(IntPtr);

		// Token: 0x060010B8 RID: 4280
		public abstract bool pUPuDPqDRJXnwYfuTNYKFXrXsplS(IntPtr);

		// Token: 0x060010B9 RID: 4281
		public abstract ulong ygtfiQJIwadJpbkmQHPsGUMXGvit(IntPtr);

		// Token: 0x060010BA RID: 4282
		public abstract int QWJUgpEajfxcCfcGLIzuTcQYEgde(IntPtr, IntPtr, int, ulong, uint, char, bool);

		// Token: 0x060010BB RID: 4283
		public abstract void CBfTEWvyhqlhabHAvuiwIRmUcTmM(IntPtr, uint, char);

		// Token: 0x060010BC RID: 4284
		public abstract void CXUcALRvMlwWXXSyOlBmIGfQFGUZ(IntPtr, ulong, int, string);

		// Token: 0x060010BD RID: 4285
		public abstract bool BfGSQApihWPjbUAmcwsyewoKitHC(IntPtr, string, int);

		// Token: 0x060010BE RID: 4286
		public abstract void VenmLxCApjKgImYoXpCcnLUvFgVu(IntPtr);

		// Token: 0x060010BF RID: 4287
		public abstract void FFvSvaIliIavwOuJdHwTfNvmFiBmA(IntPtr);

		// Token: 0x060010C0 RID: 4288
		public abstract uint fSEzuYUoqjFYMpoHgNapnuhDADOS(IntPtr, ref uint, ref uint, uint);

		// Token: 0x060010C1 RID: 4289
		public abstract uint dsxYGQgbKkYocJhjoaDQjAEIiEpHb(IntPtr, bool, IntPtr, uint, ref uint, bool, IntPtr, uint, ref uint, uint);

		// Token: 0x060010C2 RID: 4290
		public abstract uint cPpgeKHXTikVlnlZeoIktuGEysaAA(IntPtr, IntPtr, uint, IntPtr, uint, ref uint, uint);

		// Token: 0x060010C3 RID: 4291
		public abstract uint tUiXCJEmTEKsAtdLPVKUoiAYLyWH(IntPtr);

		// Token: 0x060010C4 RID: 4292
		public abstract uint ulYOrkWVEccVuXtxnLqDdJBnmxH(IntPtr, IntPtr, int, ref uint);

		// Token: 0x060010C5 RID: 4293
		public abstract uint uLxGTGKdcrXvciiKbTKBIKkeVhqJ(IntPtr, IntPtr, int, ulong);

		// Token: 0x060010C6 RID: 4294
		public abstract void qncbiHVOymdLWbpEHdRKDdEKNEdO(IntPtr, ulong);

		// Token: 0x060010C7 RID: 4295
		public abstract void gukYqnwaXcUETPnelgZCsWnqdTUi(IntPtr, uint);

		// Token: 0x060010C8 RID: 4296
		public abstract uint riZeyCRZARirrzolOsfiaQzzAokaA(IntPtr, ulong, uint);

		// Token: 0x060010C9 RID: 4297
		public abstract bool tFHnHRSorSKfIBrMBefpwJoZFMGD(IntPtr);

		// Token: 0x060010CA RID: 4298
		public abstract void AyuFBuaLSDFeDfWmBBFuiQszWbbE(IntPtr, ulong, uint, char);

		// Token: 0x060010CB RID: 4299
		public abstract ulong QgcKIITDhnLZJXoyqnHgEOnDuGuG(IntPtr, IntPtr, int);

		// Token: 0x060010CC RID: 4300
		public abstract bool ccTIWfecuXSWUPXKHewzpIGtLBHxA(IntPtr, IntPtr, int, ref uint);

		// Token: 0x060010CD RID: 4301
		public abstract int dYTdnvliRYdblyyGdxjliHKuiHNC(IntPtr, int, bool);

		// Token: 0x060010CE RID: 4302
		public abstract int BvFVlGsYZNcNbvPfYRngXejYwnhA(IntPtr);

		// Token: 0x060010CF RID: 4303
		public abstract ulong cJvUhgHiTbtSbFLTmXfYKxxPDuOW(IntPtr, string);

		// Token: 0x060010D0 RID: 4304
		public abstract uint SoNgPXarALbiPWbwLIenuRotpyBL(IntPtr);

		// Token: 0x060010D1 RID: 4305
		public abstract uint WfVDetEqTdHLYRgauhncwUvTUOOU(IntPtr);

		// Token: 0x060010D2 RID: 4306
		public abstract int QOMNrFgrOuvXnbXuxCREwaMKCaejA(IntPtr);

		// Token: 0x060010D3 RID: 4307
		public abstract uint OACcFNlouBbWIDpQFnnqKUdhQLzP(IntPtr);

		// Token: 0x060010D4 RID: 4308
		public abstract IntPtr uJteMkHPAuzzbjhviPbiZARsNXdH(IntPtr);

		// Token: 0x060010D5 RID: 4309
		public abstract bool czjbVAvdvmGqkHanywpNJDmBRmll(IntPtr, int, ref uint, ref uint);

		// Token: 0x060010D6 RID: 4310
		public abstract bool UtvAgJZLgCydAAerDEQomHgOEyUHA(IntPtr, int, IntPtr, int);

		// Token: 0x060010D7 RID: 4311
		public abstract bool DXzclxfsUnujomQqXqtaSvltlfAPA(IntPtr, ref uint, ref char);

		// Token: 0x060010D8 RID: 4312
		public abstract byte mfgBcWJPIgbnPmrcXAoBLDWifrxuA(IntPtr);

		// Token: 0x060010D9 RID: 4313
		public abstract uint qLmwQqYPTMDRYnVINVIrTRdjbeYR(IntPtr);

		// Token: 0x060010DA RID: 4314
		public abstract void gbHWttwihmykmBORMviaJSmJNAhA(IntPtr, uint);

		// Token: 0x060010DB RID: 4315
		public abstract bool YWTGzKOYsuzyUPBGWWNOyfkPxUNH(IntPtr, ulong, ref bool);

		// Token: 0x060010DC RID: 4316
		public abstract int GOFgQiaxFARxMebtyLaMXnJLjfeF(IntPtr, ulong);

		// Token: 0x060010DD RID: 4317
		public abstract bool ObUePYhJwQYriIoFoyEDQBCSCsbSA(IntPtr, ulong, IntPtr, int, int, ref bool);

		// Token: 0x060010DE RID: 4318
		public abstract uint DvicblCkkwozOrLeIdIcRlFQoZKGb(IntPtr);

		// Token: 0x060010DF RID: 4319
		public abstract void NZxpZuEYWotbWZdHSNasiEXCTwFM(IntPtr, IntPtr);

		// Token: 0x060010E0 RID: 4320
		public abstract bool LLFWkEBcgxkFeobhcQMXOsHHnzqI(IntPtr);

		// Token: 0x060010E1 RID: 4321
		public abstract bool ZgIzPxwiiNboIaKaHkaphCqmYGIX(IntPtr);

		// Token: 0x060010E2 RID: 4322
		public abstract ulong nKHLwqQedbxAwtXGCcpdxpKxHBwk(IntPtr, string);

		// Token: 0x060010E3 RID: 4323
		public abstract bool lXPtNOUxRtIMXKbUoDPrziHIMxvV(IntPtr, int, int, string, uint, string);

		// Token: 0x060010E4 RID: 4324
		public abstract uint vdWVgJDmbdDCfnHdfDMQfZvvhKdiA(IntPtr);

		// Token: 0x060010E5 RID: 4325
		public abstract bool AfGOznPkNycGKJcesrbAwsNUCzRI(IntPtr, string, uint);

		// Token: 0x060010E6 RID: 4326
		public abstract IntPtr NymZgknMByIYgEBRtUbxnPxlGwqUA(IntPtr);

		// Token: 0x060010E7 RID: 4327
		public abstract bool tmZqQxmaCVqflQVfDGNFYMnewkQP(IntPtr);

		// Token: 0x060010E8 RID: 4328
		public abstract void xhEFsfigwETrqvIonYYswZQEKBPR(IntPtr, int, int);

		// Token: 0x060010E9 RID: 4329
		public abstract bool hRTCVrTextTVzsLWTcbhglVaqlTjA(IntPtr);

		// Token: 0x060010EA RID: 4330
		public abstract void PiiXDcihsVdHdhNYBGuvYaOewwqi(IntPtr);

		// Token: 0x060010EB RID: 4331
		public abstract bool oLNnrHYUmlLgKaOzFVKXwWACKIAl(IntPtr);

		// Token: 0x060010EC RID: 4332
		public abstract void JhDLNoYAxMsiHkwIxiJVddRIveFw(IntPtr, bool);
	}

	// Token: 0x02000273 RID: 627
	private class pwCbPmWdAwNaOMmpycZwtOrjDlex
	{
		// Token: 0x060010EE RID: 4334 RVA: 0x0000B46A File Offset: 0x0000966A
		public static bool azSagwZdefVpTHmqbTzKmXIEQBOs()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.azSagwZdefVpTHmqbTzKmXIEQBOs();
		}

		// Token: 0x04002B59 RID: 11097
		public const string TGWtfQPkNgDmRLJCtmWGodtWTFGE = "steam_api";

		// Token: 0x02000274 RID: 628
		internal class jkgrUGpFPzlXtrDFbhXmNjxcRpsR : aKJZbBDcViMOHnaEFMqVhUKONuwX.phSSQFOieMYyVSRWDSwgAKMiUQlM
		{
			// Token: 0x060010F0 RID: 4336 RVA: 0x00037CB0 File Offset: 0x00035EB0
			public static bool azSagwZdefVpTHmqbTzKmXIEQBOs()
			{
				bool flag;
				try
				{
					aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.OyKsqrkDmXzhniKiIosacqPJYhSw();
					flag = true;
				}
				catch
				{
					flag = false;
				}
				return flag;
			}

			// Token: 0x060010F1 RID: 4337
			[DllImport("steam_api", EntryPoint = "SteamClient")]
			private static extern IntPtr lcdANgfkGZSrCJBZbCLmRbHylUjjA();

			// Token: 0x060010F2 RID: 4338 RVA: 0x0000B471 File Offset: 0x00009671
			public override IntPtr qsoaKViaVAiyArJrztIRQxeDXJzoA()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.lcdANgfkGZSrCJBZbCLmRbHylUjjA();
			}

			// Token: 0x060010F3 RID: 4339
			[DllImport("steam_api", EntryPoint = "SteamController")]
			private static extern IntPtr RsWuQKkYbmAQgZGIggMtqYULWwG();

			// Token: 0x060010F4 RID: 4340 RVA: 0x0000B478 File Offset: 0x00009678
			public override IntPtr ERvgtdTluABjrLtyqxCHeuXJQfit()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.RsWuQKkYbmAQgZGIggMtqYULWwG();
			}

			// Token: 0x060010F5 RID: 4341
			[DllImport("steam_api", EntryPoint = "SteamAPI_IsSteamRunning")]
			private static extern bool OyKsqrkDmXzhniKiIosacqPJYhSw();

			// Token: 0x060010F6 RID: 4342 RVA: 0x0000B47F File Offset: 0x0000967F
			public override bool cpfGTVKviCnWqEiruPlLyYVTIzjZ()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.OyKsqrkDmXzhniKiIosacqPJYhSw();
			}

			// Token: 0x060010F7 RID: 4343
			[DllImport("steam_api", EntryPoint = "SteamAPI_RestartAppIfNecessary")]
			private static extern void iiVFcrxDLyqhFmxOdpqEDERmqgVn(uint);

			// Token: 0x060010F8 RID: 4344 RVA: 0x0000B486 File Offset: 0x00009686
			public override void ZessRuKVnBvpzxvaKlBzOhMzfiJC(uint A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.iiVFcrxDLyqhFmxOdpqEDERmqgVn(A_1);
			}

			// Token: 0x060010F9 RID: 4345
			[DllImport("steam_api", EntryPoint = "SteamAPI_Init")]
			private static extern void GygIyWqDCbeSTQXXIPLeMiLzwzUg();

			// Token: 0x060010FA RID: 4346 RVA: 0x0000B48E File Offset: 0x0000968E
			public override void BGTKGJQVSulGtMIINrcjEFElEQuw()
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.GygIyWqDCbeSTQXXIPLeMiLzwzUg();
			}

			// Token: 0x060010FB RID: 4347
			[DllImport("steam_api", EntryPoint = "SteamAPI_RunCallbacks")]
			private static extern void utEEmwVEYsMCAucbbhDaxoMfFQoc();

			// Token: 0x060010FC RID: 4348 RVA: 0x0000B495 File Offset: 0x00009695
			public override void YHxdrFnBniXUFMiMaolWmqyxTeWS()
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.utEEmwVEYsMCAucbbhDaxoMfFQoc();
			}

			// Token: 0x060010FD RID: 4349
			[DllImport("steam_api", EntryPoint = "SteamAPI_RegisterCallback")]
			private static extern void eOCeFzhlcyCDSmexqaewwvWCtXbTA(IntPtr, int);

			// Token: 0x060010FE RID: 4350 RVA: 0x0000B49C File Offset: 0x0000969C
			public override void wTQVHUpLvhLvapbFzUzfuOHqpZJn(IntPtr A_1, int A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.eOCeFzhlcyCDSmexqaewwvWCtXbTA(A_1, A_2);
			}

			// Token: 0x060010FF RID: 4351
			[DllImport("steam_api", EntryPoint = "SteamAPI_UnregisterCallback")]
			private static extern void AyDnIAoUrxsLodBhukLBDDiMDpcl(IntPtr);

			// Token: 0x06001100 RID: 4352 RVA: 0x0000B4A5 File Offset: 0x000096A5
			public override void aevKuoimIlKiPWfNytsMXHuPewMU(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.AyDnIAoUrxsLodBhukLBDDiMDpcl(A_1);
			}

			// Token: 0x06001101 RID: 4353
			[DllImport("steam_api", EntryPoint = "SteamAPI_GetHSteamPipe")]
			private static extern uint pLbDqhYeMnEDQCPWjhyjYdKnxJfZ();

			// Token: 0x06001102 RID: 4354 RVA: 0x0000B4AD File Offset: 0x000096AD
			public override uint FYHEkOxEyOACcschFtnjILxBRxck()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.pLbDqhYeMnEDQCPWjhyjYdKnxJfZ();
			}

			// Token: 0x06001103 RID: 4355
			[DllImport("steam_api", EntryPoint = "SteamAPI_GetHSteamUser")]
			private static extern uint XQXuRTSNBDhHBwGKGtNQvDswfrdw();

			// Token: 0x06001104 RID: 4356 RVA: 0x0000B4B4 File Offset: 0x000096B4
			public override uint ZwVZkTAGxoPfZVkYnbZzsOmAUaDt()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.XQXuRTSNBDhHBwGKGtNQvDswfrdw();
			}

			// Token: 0x06001105 RID: 4357
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_CreateSteamPipe")]
			private static extern uint TBSqKZrEmwwsfTDjgBTEbekSFFfX(IntPtr);

			// Token: 0x06001106 RID: 4358 RVA: 0x0000B4BB File Offset: 0x000096BB
			public override uint iLMnYhYAJvGEwJDCuzZvJroxZjBUA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.TBSqKZrEmwwsfTDjgBTEbekSFFfX(A_1);
			}

			// Token: 0x06001107 RID: 4359
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_BReleaseSteamPipe")]
			private static extern bool XVvHIkWpylAAMnPDEEmUJSpxCsvA(IntPtr, uint);

			// Token: 0x06001108 RID: 4360 RVA: 0x0000B4C3 File Offset: 0x000096C3
			public override bool FOjlwliCeouwWqdKYasnkLpeqOZv(IntPtr A_1, uint A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.XVvHIkWpylAAMnPDEEmUJSpxCsvA(A_1, A_2);
			}

			// Token: 0x06001109 RID: 4361
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_ConnectToGlobalUser")]
			private static extern uint FEpmmOsJNycThsqvwiluwsjQcMAy(IntPtr, uint);

			// Token: 0x0600110A RID: 4362 RVA: 0x0000B4CC File Offset: 0x000096CC
			public override uint SGxQkuSfVCAcDDghJyBJNyKCCZBFb(IntPtr A_1, uint A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.FEpmmOsJNycThsqvwiluwsjQcMAy(A_1, A_2);
			}

			// Token: 0x0600110B RID: 4363
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_CreateLocalUser")]
			private static extern uint TFUbYFEgqbKxMNsnHOzeYHbAWuvKA(IntPtr, ref uint, uint);

			// Token: 0x0600110C RID: 4364 RVA: 0x0000B4D5 File Offset: 0x000096D5
			public override uint CQzRetkDEAEwxHvFLErXuSfbtWiBA(IntPtr A_1, ref uint A_2, uint A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.TFUbYFEgqbKxMNsnHOzeYHbAWuvKA(A_1, ref A_2, A_3);
			}

			// Token: 0x0600110D RID: 4365
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_ReleaseUser")]
			private static extern void fDQidFjSDeWDYKeuErhKVCdULwCG(IntPtr, uint, uint);

			// Token: 0x0600110E RID: 4366 RVA: 0x0000B4DF File Offset: 0x000096DF
			public override void imIoxsuTFAzaqIwsBgnVdwMSJmtD(IntPtr A_1, uint A_2, uint A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.fDQidFjSDeWDYKeuErhKVCdULwCG(A_1, A_2, A_3);
			}

			// Token: 0x0600110F RID: 4367
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamUser")]
			private static extern IntPtr GRmGOQAwLhjkTYICMsDYENetUQCO(IntPtr, uint, uint, string);

			// Token: 0x06001110 RID: 4368 RVA: 0x0000B4E9 File Offset: 0x000096E9
			public override IntPtr MRTpvcpeNAeuAvhislpSHqiAagvr(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.GRmGOQAwLhjkTYICMsDYENetUQCO(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001111 RID: 4369
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamGameServer")]
			private static extern IntPtr wnQcJLyKhtXDkwozxtPrOOmDkCuW(IntPtr, uint, uint, string);

			// Token: 0x06001112 RID: 4370 RVA: 0x0000B4F5 File Offset: 0x000096F5
			public override IntPtr iyVpbbZGVbthdRPBadQutJIAPBvv(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.wnQcJLyKhtXDkwozxtPrOOmDkCuW(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001113 RID: 4371
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_SetLocalIPBinding")]
			private static extern void BxMPiMCAInhnZfBBFdMhtFuIBgUy(IntPtr, uint, char);

			// Token: 0x06001114 RID: 4372 RVA: 0x0000B501 File Offset: 0x00009701
			public override void mbXOLGnnqQAjNEqitndQRweAFbghA(IntPtr A_1, uint A_2, char A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.BxMPiMCAInhnZfBBFdMhtFuIBgUy(A_1, A_2, A_3);
			}

			// Token: 0x06001115 RID: 4373
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamFriends")]
			private static extern IntPtr IGGjMItNCUhhiElCTccjWbPCKRjl(IntPtr, uint, uint, string);

			// Token: 0x06001116 RID: 4374 RVA: 0x0000B50B File Offset: 0x0000970B
			public override IntPtr zDSXwpxuxWetteRLDrhMNXsIDGsC(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.IGGjMItNCUhhiElCTccjWbPCKRjl(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001117 RID: 4375
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamUtils")]
			private static extern IntPtr HgdsWCCuKoXPBiGcoCIbqFaCzymp(IntPtr, uint, string);

			// Token: 0x06001118 RID: 4376 RVA: 0x0000B517 File Offset: 0x00009717
			public override IntPtr SoZfWGDyXVBVoqRTexSGMnJCkdmW(IntPtr A_1, uint A_2, string A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.HgdsWCCuKoXPBiGcoCIbqFaCzymp(A_1, A_2, A_3);
			}

			// Token: 0x06001119 RID: 4377
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamMatchmaking")]
			private static extern IntPtr XusCIWvCBVxaChiPgdvMQIoOScwj(IntPtr, uint, uint, string);

			// Token: 0x0600111A RID: 4378 RVA: 0x0000B521 File Offset: 0x00009721
			public override IntPtr JqqDLFDWXarzcugtdeMCQcuDrMKT(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.XusCIWvCBVxaChiPgdvMQIoOScwj(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600111B RID: 4379
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamMatchmakingServers")]
			private static extern IntPtr MgIdeycoZCWbavrwjSeNmomWIoHfA(IntPtr, uint, uint, string);

			// Token: 0x0600111C RID: 4380 RVA: 0x0000B52D File Offset: 0x0000972D
			public override IntPtr gXOMGjWtYGxDWDWBuhaIIAMpElKg(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.MgIdeycoZCWbavrwjSeNmomWIoHfA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600111D RID: 4381
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamGenericInterface")]
			private static extern IntPtr jMhnskFHDBlcmPCFxCNURAGTBKsW(IntPtr, uint, uint, string);

			// Token: 0x0600111E RID: 4382 RVA: 0x0000B539 File Offset: 0x00009739
			public override IntPtr lDCdZxiBLywSptnsiRnDNWxlbHdCb(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.jMhnskFHDBlcmPCFxCNURAGTBKsW(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600111F RID: 4383
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamUserStats")]
			private static extern IntPtr ZenUOqgnqFzPHSZCfSORpOkSTzCM(IntPtr, uint, uint, string);

			// Token: 0x06001120 RID: 4384 RVA: 0x0000B545 File Offset: 0x00009745
			public override IntPtr OvomlpTNmldwpgYIDeEdUcAyWYcs(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.ZenUOqgnqFzPHSZCfSORpOkSTzCM(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001121 RID: 4385
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamGameServerStats")]
			private static extern IntPtr cZgSBjuSmcDmQwSxTHAyUHqqbsjJA(IntPtr, uint, uint, string);

			// Token: 0x06001122 RID: 4386 RVA: 0x0000B551 File Offset: 0x00009751
			public override IntPtr OgpZVgcCHCrUXcUWQHsEwdXzxCru(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.cZgSBjuSmcDmQwSxTHAyUHqqbsjJA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001123 RID: 4387
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamApps")]
			private static extern IntPtr uMLmotbJBvEpNEhpSDnodoaqrqGx(IntPtr, uint, uint, string);

			// Token: 0x06001124 RID: 4388 RVA: 0x0000B55D File Offset: 0x0000975D
			public override IntPtr ZngmUzVkPeHvrgjIrWcVtoOhfLAfA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.uMLmotbJBvEpNEhpSDnodoaqrqGx(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001125 RID: 4389
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamNetworking")]
			private static extern IntPtr HOVdKLhxPAtRPwjGyVSokyvMYUUo(IntPtr, uint, uint, string);

			// Token: 0x06001126 RID: 4390 RVA: 0x0000B569 File Offset: 0x00009769
			public override IntPtr BxBlaSTzfGjdUSRfPaAKSDuanSdp(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.HOVdKLhxPAtRPwjGyVSokyvMYUUo(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001127 RID: 4391
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamRemoteStorage")]
			private static extern IntPtr UHFgVlvdLIkdrXUzUMwRoJdEiQHA(IntPtr, uint, uint, string);

			// Token: 0x06001128 RID: 4392 RVA: 0x0000B575 File Offset: 0x00009775
			public override IntPtr lvaGbjYxyJueDNTowEQZLqpkeRfAA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.UHFgVlvdLIkdrXUzUMwRoJdEiQHA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001129 RID: 4393
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamScreenshots")]
			private static extern IntPtr RhaDrIKsKWVoesWxHYgZIUgWUqjPA(IntPtr, uint, uint, string);

			// Token: 0x0600112A RID: 4394 RVA: 0x0000B581 File Offset: 0x00009781
			public override IntPtr vhWIpgIxSGbwBMYnaRISjolVxpSV(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.RhaDrIKsKWVoesWxHYgZIUgWUqjPA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600112B RID: 4395
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetIPCCallCount")]
			private static extern uint qsCNlwSurhNZvGHyeXsKeiCUoAc(IntPtr);

			// Token: 0x0600112C RID: 4396 RVA: 0x0000B58D File Offset: 0x0000978D
			public override uint pDtliptQJodTUHisbXfUpoLUIimP(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.qsCNlwSurhNZvGHyeXsKeiCUoAc(A_1);
			}

			// Token: 0x0600112D RID: 4397
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_SetWarningMessageHook")]
			private static extern void bCnLUIcDggRjpfKLNhfftbBTQQl(IntPtr, IntPtr);

			// Token: 0x0600112E RID: 4398 RVA: 0x0000B595 File Offset: 0x00009795
			public override void BBAYlAOiaakXFrUSFwBVlCmfxjxJ(IntPtr A_1, IntPtr A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.bCnLUIcDggRjpfKLNhfftbBTQQl(A_1, A_2);
			}

			// Token: 0x0600112F RID: 4399
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_BShutdownIfAllPipesClosed")]
			private static extern bool rGOjcPSDTfBVgAUeJFmrCRNIahQcc(IntPtr);

			// Token: 0x06001130 RID: 4400 RVA: 0x0000B59E File Offset: 0x0000979E
			public override bool YaViDUNRPLKosWWagQxmjBwssmFG(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.rGOjcPSDTfBVgAUeJFmrCRNIahQcc(A_1);
			}

			// Token: 0x06001131 RID: 4401
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamHTTP")]
			private static extern IntPtr ndYpqCjVpsgIQJBZAQRHvLAkfwie(IntPtr, uint, uint, string);

			// Token: 0x06001132 RID: 4402 RVA: 0x0000B5A6 File Offset: 0x000097A6
			public override IntPtr jlYfybdnIbcOQYmJDGKqifneouqk(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.ndYpqCjVpsgIQJBZAQRHvLAkfwie(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001133 RID: 4403
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamController")]
			private static extern IntPtr LwhBGgbLUdDMQRQrJWVWTRBAcQTwA(IntPtr, uint, uint, string);

			// Token: 0x06001134 RID: 4404 RVA: 0x0000B5B2 File Offset: 0x000097B2
			public override IntPtr fkwWFkWRMcNAMOkdJnjOtBVagTijA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.LwhBGgbLUdDMQRQrJWVWTRBAcQTwA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001135 RID: 4405
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamUGC")]
			private static extern IntPtr LqhDfDJRDnxsoKDtLeOmByDwwHQW(IntPtr, uint, uint, string);

			// Token: 0x06001136 RID: 4406 RVA: 0x0000B5BE File Offset: 0x000097BE
			public override IntPtr EqYzXIskxJLfOUPClzQaacsqvaDx(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.LqhDfDJRDnxsoKDtLeOmByDwwHQW(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001137 RID: 4407
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamAppList")]
			private static extern IntPtr XgbfreHdRSYdDTGFpsBObXDAsdLaA(IntPtr, uint, uint, string);

			// Token: 0x06001138 RID: 4408 RVA: 0x0000B5CA File Offset: 0x000097CA
			public override IntPtr dXSrZZceCwORgNRILYoChBUOGRgr(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.XgbfreHdRSYdDTGFpsBObXDAsdLaA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001139 RID: 4409
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamMusic")]
			private static extern IntPtr IKIgeAQEoXoxHZylFQwfwfTgsLdc(IntPtr, uint, uint, string);

			// Token: 0x0600113A RID: 4410 RVA: 0x0000B5D6 File Offset: 0x000097D6
			public override IntPtr HtqtcawUVvhseJRPWeNJxcHoEkmAA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.IKIgeAQEoXoxHZylFQwfwfTgsLdc(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600113B RID: 4411
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamMusicRemote")]
			private static extern IntPtr DOQRdiZlahXozIhEOMZjaokfmgVl(IntPtr, uint, uint, string);

			// Token: 0x0600113C RID: 4412 RVA: 0x0000B5E2 File Offset: 0x000097E2
			public override IntPtr nnkFFugxIQQaQPtxmqPLdkqNfoOr(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.DOQRdiZlahXozIhEOMZjaokfmgVl(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600113D RID: 4413
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamHTMLSurface")]
			private static extern IntPtr RDqyFWMPsDbXugOfGVOaSkSakvSX(IntPtr, uint, uint, string);

			// Token: 0x0600113E RID: 4414 RVA: 0x0000B5EE File Offset: 0x000097EE
			public override IntPtr RBEUkoZVoTgWKKiLKXMloEtuegmf(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.RDqyFWMPsDbXugOfGVOaSkSakvSX(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600113F RID: 4415
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamInventory")]
			private static extern IntPtr OFLIhpVBDvsUtAfJJBwKMIuiZHrP(IntPtr, uint, uint, string);

			// Token: 0x06001140 RID: 4416 RVA: 0x0000B5FA File Offset: 0x000097FA
			public override IntPtr BfPXhIjOmslWvdLmiCJjzpsIugnU(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.OFLIhpVBDvsUtAfJJBwKMIuiZHrP(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001141 RID: 4417
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamVideo")]
			private static extern IntPtr cRIPHGsgbPufMxcSoKwUhGqWbEMR(IntPtr, uint, uint, string);

			// Token: 0x06001142 RID: 4418 RVA: 0x0000B606 File Offset: 0x00009806
			public override IntPtr SAoBRomFDaiCgiXvdzpTBVTHbenEb(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.cRIPHGsgbPufMxcSoKwUhGqWbEMR(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001143 RID: 4419
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamClient_GetISteamParentalSettings")]
			private static extern IntPtr WatbGPcVUybdZpayWEkoLnoUHpSwA(IntPtr, uint, uint, string);

			// Token: 0x06001144 RID: 4420 RVA: 0x0000B612 File Offset: 0x00009812
			public override IntPtr HqOLlaZkTTEnoJmjxKdrYydIKhjd(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.WatbGPcVUybdZpayWEkoLnoUHpSwA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001145 RID: 4421
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_Init")]
			private static extern bool vDzjptKnhMxEMmTWbcFugYoEDZnVB(IntPtr);

			// Token: 0x06001146 RID: 4422 RVA: 0x0000B61E File Offset: 0x0000981E
			public override bool lREMlJnHJjhqTOrBpqArgWhfHjFg(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.vDzjptKnhMxEMmTWbcFugYoEDZnVB(A_1);
			}

			// Token: 0x06001147 RID: 4423
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_Shutdown")]
			private static extern bool knnMnObmbftCvAbjlebqMmtcugnP(IntPtr);

			// Token: 0x06001148 RID: 4424 RVA: 0x0000B626 File Offset: 0x00009826
			public override bool hgZrootfPRznUWEAGBHcViOrdcRk(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.knnMnObmbftCvAbjlebqMmtcugnP(A_1);
			}

			// Token: 0x06001149 RID: 4425
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_RunFrame")]
			private static extern bool FeVVSzrsRlheugBadOKOewptPrxl(IntPtr);

			// Token: 0x0600114A RID: 4426 RVA: 0x0000B62E File Offset: 0x0000982E
			public override bool qXmQWilNvlTGXIfWcIOTyuJBacqx(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.FeVVSzrsRlheugBadOKOewptPrxl(A_1);
			}

			// Token: 0x0600114B RID: 4427
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetConnectedControllers")]
			private static extern int aTbPWabgnTByBKzwChDesjlwTikH(IntPtr, [In] [Out] ulong[]);

			// Token: 0x0600114C RID: 4428 RVA: 0x0000B636 File Offset: 0x00009836
			public override int iouZThGMwXYQrCTbfjkvwoaIBqjf(IntPtr A_1, ulong[] A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.aTbPWabgnTByBKzwChDesjlwTikH(A_1, A_2);
			}

			// Token: 0x0600114D RID: 4429
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetConnectedControllers")]
			private static extern int aTbPWabgnTByBKzwChDesjlwTikH(IntPtr, IntPtr);

			// Token: 0x0600114E RID: 4430 RVA: 0x0000B63F File Offset: 0x0000983F
			public override int iouZThGMwXYQrCTbfjkvwoaIBqjf(IntPtr A_1, IntPtr A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.aTbPWabgnTByBKzwChDesjlwTikH(A_1, A_2);
			}

			// Token: 0x0600114F RID: 4431
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_ShowBindingPanel")]
			private static extern bool hVcvSrZiXXRlvSYnbQxyElUEKUMe(IntPtr, ulong);

			// Token: 0x06001150 RID: 4432 RVA: 0x0000B648 File Offset: 0x00009848
			public override bool iHNHzUETsanHMlDqqsMHclsbCyYx(IntPtr A_1, ulong A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.hVcvSrZiXXRlvSYnbQxyElUEKUMe(A_1, A_2);
			}

			// Token: 0x06001151 RID: 4433
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetActionSetHandle")]
			private static extern ulong eixQrTRfmSEYFeqlDnrepeitmlvGA(IntPtr, string);

			// Token: 0x06001152 RID: 4434 RVA: 0x0000B651 File Offset: 0x00009851
			public override ulong kifVdkqdlFRFizQgOucwlwZZbGQx(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.eixQrTRfmSEYFeqlDnrepeitmlvGA(A_1, A_2);
			}

			// Token: 0x06001153 RID: 4435
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_ActivateActionSet")]
			private static extern void RNeVZguuULqGtrCyhSBGFycCaQzs(IntPtr, ulong, ulong);

			// Token: 0x06001154 RID: 4436 RVA: 0x0000B65A File Offset: 0x0000985A
			public override void rutoslhdBseuUbXCXVYdtVyOqXOUA(IntPtr A_1, ulong A_2, ulong A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.RNeVZguuULqGtrCyhSBGFycCaQzs(A_1, A_2, A_3);
			}

			// Token: 0x06001155 RID: 4437
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetCurrentActionSet")]
			private static extern ulong FEBceYcxESgGOShxsXDFeHpdAkXoA(IntPtr, ulong);

			// Token: 0x06001156 RID: 4438 RVA: 0x0000B664 File Offset: 0x00009864
			public override ulong iOnvAAUHqMbedHIwcbENQHyCzZiN(IntPtr A_1, ulong A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.FEBceYcxESgGOShxsXDFeHpdAkXoA(A_1, A_2);
			}

			// Token: 0x06001157 RID: 4439
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionHandle")]
			private static extern ulong cdBuevvomhfbihirPDSxIIpnXMGf(IntPtr, string);

			// Token: 0x06001158 RID: 4440 RVA: 0x0000B66D File Offset: 0x0000986D
			public override ulong BIVjjAskLxnUFdMxfWIWbkvkDbWH(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.cdBuevvomhfbihirPDSxIIpnXMGf(A_1, A_2);
			}

			// Token: 0x06001159 RID: 4441
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionData")]
			private static extern PPgMDetHwTRWvDBIryVGLOZscnYx MUgEdreNRbZRfBdreoYAEfhhuyVhA(IntPtr, ulong, ulong);

			// Token: 0x0600115A RID: 4442 RVA: 0x0000B676 File Offset: 0x00009876
			public override PPgMDetHwTRWvDBIryVGLOZscnYx lYzHGRQLXvNHWyIYabLgAUIQVllEA(IntPtr A_1, ulong A_2, ulong A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.MUgEdreNRbZRfBdreoYAEfhhuyVhA(A_1, A_2, A_3);
			}

			// Token: 0x0600115B RID: 4443
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionOrigins")]
			private static extern int zKBaFFSQtaJaqwFesiKoHvvrxlJnA(IntPtr, ulong, ulong, ulong, ref uint);

			// Token: 0x0600115C RID: 4444 RVA: 0x0000B680 File Offset: 0x00009880
			public override int jHivUHLgPliRzEFETqebjCnYjNbl(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, ref uint A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.zKBaFFSQtaJaqwFesiKoHvvrxlJnA(A_1, A_2, A_3, A_4, ref A_5);
			}

			// Token: 0x0600115D RID: 4445
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionOrigins")]
			private static extern int zKBaFFSQtaJaqwFesiKoHvvrxlJnA(IntPtr, ulong, ulong, ulong, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[]);

			// Token: 0x0600115E RID: 4446 RVA: 0x0000B68E File Offset: 0x0000988E
			public override int jHivUHLgPliRzEFETqebjCnYjNbl(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.zKBaFFSQtaJaqwFesiKoHvvrxlJnA(A_1, A_2, A_3, A_4, A_5);
			}

			// Token: 0x0600115F RID: 4447
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionHandle")]
			private static extern ulong BOZgodBLKMtjyDlZKzdkeCFEHAe(IntPtr, string);

			// Token: 0x06001160 RID: 4448 RVA: 0x0000B69C File Offset: 0x0000989C
			public override ulong eyVrrLdbpOElnksRCckZvnZSRidJA(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.BOZgodBLKMtjyDlZKzdkeCFEHAe(A_1, A_2);
			}

			// Token: 0x06001161 RID: 4449
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionData")]
			private static extern wIFHtfnqnmUTZyJRXHCZPpFEVNIB BbhhVAqgquksICxvhirYEigMchvw(IntPtr, ulong, ulong);

			// Token: 0x06001162 RID: 4450 RVA: 0x0000B6A5 File Offset: 0x000098A5
			public override wIFHtfnqnmUTZyJRXHCZPpFEVNIB YovpYmbbjPVdMXEhOQzmNtcCcRpJ(IntPtr A_1, ulong A_2, ulong A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.BbhhVAqgquksICxvhirYEigMchvw(A_1, A_2, A_3);
			}

			// Token: 0x06001163 RID: 4451
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionOrigins")]
			private static extern int UTykmePmUcjnCdkMyUqbuVrjRJoU(IntPtr, ulong, ulong, ulong, ref uint);

			// Token: 0x06001164 RID: 4452 RVA: 0x0000B6AF File Offset: 0x000098AF
			public override int EhfwxURStzkTgCKTmFbyKQRiLpzQ(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, ref uint A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.UTykmePmUcjnCdkMyUqbuVrjRJoU(A_1, A_2, A_3, A_4, ref A_5);
			}

			// Token: 0x06001165 RID: 4453
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionOrigins")]
			private static extern int UTykmePmUcjnCdkMyUqbuVrjRJoU(IntPtr, ulong, ulong, ulong, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[]);

			// Token: 0x06001166 RID: 4454 RVA: 0x0000B6BD File Offset: 0x000098BD
			public override int EhfwxURStzkTgCKTmFbyKQRiLpzQ(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.UTykmePmUcjnCdkMyUqbuVrjRJoU(A_1, A_2, A_3, A_4, A_5);
			}

			// Token: 0x06001167 RID: 4455
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_StopAnalogActionMomentum")]
			private static extern void mPgAeMGRYiJulSppvzCJeeaNbLyjb(IntPtr, ulong, ulong);

			// Token: 0x06001168 RID: 4456 RVA: 0x0000B6CB File Offset: 0x000098CB
			public override void tZMgDAenaHFQHjwqoZNVXHsjfujfA(IntPtr A_1, ulong A_2, ulong A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.mPgAeMGRYiJulSppvzCJeeaNbLyjb(A_1, A_2, A_3);
			}

			// Token: 0x06001169 RID: 4457
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamController_TriggerHapticPulse")]
			private static extern void vdfwGNBhdObbcPPpUdxEdPAcSHZfA(IntPtr, ulong, uint, ushort);

			// Token: 0x0600116A RID: 4458 RVA: 0x0000B6D5 File Offset: 0x000098D5
			public override void ggZLfUQBRGhWuthRVdxPuddLGiOHA(IntPtr A_1, ulong A_2, uint A_3, ushort A_4)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.vdfwGNBhdObbcPPpUdxEdPAcSHZfA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600116B RID: 4459
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetHSteamUser")]
			private static extern uint TtcxEuCdshdUtBvcalcPvcVYAeNY(IntPtr);

			// Token: 0x0600116C RID: 4460 RVA: 0x0000B6E1 File Offset: 0x000098E1
			public override uint LnLHAWpavDuATFOMEEgXmOGCnhkh(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.TtcxEuCdshdUtBvcalcPvcVYAeNY(A_1);
			}

			// Token: 0x0600116D RID: 4461
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_BLoggedOn")]
			private static extern bool kPnFVakqRPVCxickYCgLlieXGAnbA(IntPtr);

			// Token: 0x0600116E RID: 4462 RVA: 0x0000B6E9 File Offset: 0x000098E9
			public override bool pUPuDPqDRJXnwYfuTNYKFXrXsplS(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.kPnFVakqRPVCxickYCgLlieXGAnbA(A_1);
			}

			// Token: 0x0600116F RID: 4463
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetSteamID")]
			private static extern ulong dwgXMSvEEXkZardfawEICcbimhuc(IntPtr);

			// Token: 0x06001170 RID: 4464 RVA: 0x0000B6F1 File Offset: 0x000098F1
			public override ulong ygtfiQJIwadJpbkmQHPsGUMXGvit(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.dwgXMSvEEXkZardfawEICcbimhuc(A_1);
			}

			// Token: 0x06001171 RID: 4465
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_InitiateGameConnection")]
			private static extern int tJfzqAfLfYxrjSgKLIKXBgZnlkZQA(IntPtr, IntPtr, int, ulong, uint, char, bool);

			// Token: 0x06001172 RID: 4466 RVA: 0x0000B6F9 File Offset: 0x000098F9
			public override int QWJUgpEajfxcCfcGLIzuTcQYEgde(IntPtr A_1, IntPtr A_2, int A_3, ulong A_4, uint A_5, char A_6, bool A_7)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.tJfzqAfLfYxrjSgKLIKXBgZnlkZQA(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
			}

			// Token: 0x06001173 RID: 4467
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_TerminateGameConnection")]
			private static extern void BDktQERNzRfJmAtgkWSbrxvopmyD(IntPtr, uint, char);

			// Token: 0x06001174 RID: 4468 RVA: 0x0000B70B File Offset: 0x0000990B
			public override void CBfTEWvyhqlhabHAvuiwIRmUcTmM(IntPtr A_1, uint A_2, char A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.BDktQERNzRfJmAtgkWSbrxvopmyD(A_1, A_2, A_3);
			}

			// Token: 0x06001175 RID: 4469
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_TrackAppUsageEvent")]
			private static extern void yDsXkjSGfgJYzVWGTMzErvNapQOM(IntPtr, ulong, int, string);

			// Token: 0x06001176 RID: 4470 RVA: 0x0000B715 File Offset: 0x00009915
			public override void CXUcALRvMlwWXXSyOlBmIGfQFGUZ(IntPtr A_1, ulong A_2, int A_3, string A_4)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.yDsXkjSGfgJYzVWGTMzErvNapQOM(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001177 RID: 4471
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetUserDataFolder")]
			private static extern bool AqscsDEYoPubxoQsfplUZfaxAdKpA(IntPtr, string, int);

			// Token: 0x06001178 RID: 4472 RVA: 0x0000B721 File Offset: 0x00009921
			public override bool BfGSQApihWPjbUAmcwsyewoKitHC(IntPtr A_1, string A_2, int A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.AqscsDEYoPubxoQsfplUZfaxAdKpA(A_1, A_2, A_3);
			}

			// Token: 0x06001179 RID: 4473
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_StartVoiceRecording")]
			private static extern void LDiDqKLZIqOLgvUgHsGMZiyTrlHV(IntPtr);

			// Token: 0x0600117A RID: 4474 RVA: 0x0000B72B File Offset: 0x0000992B
			public override void VenmLxCApjKgImYoXpCcnLUvFgVu(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.LDiDqKLZIqOLgvUgHsGMZiyTrlHV(A_1);
			}

			// Token: 0x0600117B RID: 4475
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_StopVoiceRecording")]
			private static extern void GyLWHkcDyTArJetwnNDNODQXGYeI(IntPtr);

			// Token: 0x0600117C RID: 4476 RVA: 0x0000B733 File Offset: 0x00009933
			public override void FFvSvaIliIavwOuJdHwTfNvmFiBmA(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.GyLWHkcDyTArJetwnNDNODQXGYeI(A_1);
			}

			// Token: 0x0600117D RID: 4477
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetAvailableVoice")]
			private static extern uint RlREqjSDTFPSMxgsJbfWJuwdnefR(IntPtr, ref uint, ref uint, uint);

			// Token: 0x0600117E RID: 4478 RVA: 0x0000B73B File Offset: 0x0000993B
			public override uint fSEzuYUoqjFYMpoHgNapnuhDADOS(IntPtr A_1, ref uint A_2, ref uint A_3, uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.RlREqjSDTFPSMxgsJbfWJuwdnefR(A_1, ref A_2, ref A_3, A_4);
			}

			// Token: 0x0600117F RID: 4479
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetVoice")]
			private static extern uint zfBDJFSwWBTSpFcAYxmCKcrbifnN(IntPtr, bool, IntPtr, uint, ref uint, bool, IntPtr, uint, ref uint, uint);

			// Token: 0x06001180 RID: 4480 RVA: 0x00037CE0 File Offset: 0x00035EE0
			public override uint dsxYGQgbKkYocJhjoaDQjAEIiEpHb(IntPtr A_1, bool A_2, IntPtr A_3, uint A_4, ref uint A_5, bool A_6, IntPtr A_7, uint A_8, ref uint A_9, uint A_10)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.zfBDJFSwWBTSpFcAYxmCKcrbifnN(A_1, A_2, A_3, A_4, ref A_5, A_6, A_7, A_8, ref A_9, A_10);
			}

			// Token: 0x06001181 RID: 4481
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_DecompressVoice")]
			private static extern uint ygWHfqIKhaiaFPatmzSyFGeLGjuI(IntPtr, IntPtr, uint, IntPtr, uint, ref uint, uint);

			// Token: 0x06001182 RID: 4482 RVA: 0x0000B747 File Offset: 0x00009947
			public override uint cPpgeKHXTikVlnlZeoIktuGEysaAA(IntPtr A_1, IntPtr A_2, uint A_3, IntPtr A_4, uint A_5, ref uint A_6, uint A_7)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.ygWHfqIKhaiaFPatmzSyFGeLGjuI(A_1, A_2, A_3, A_4, A_5, ref A_6, A_7);
			}

			// Token: 0x06001183 RID: 4483
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetVoiceOptimalSampleRate")]
			private static extern uint IkLBCjZnVBPvmrjhspmHaiDzggyj(IntPtr);

			// Token: 0x06001184 RID: 4484 RVA: 0x0000B759 File Offset: 0x00009959
			public override uint tUiXCJEmTEKsAtdLPVKUoiAYLyWH(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.IkLBCjZnVBPvmrjhspmHaiDzggyj(A_1);
			}

			// Token: 0x06001185 RID: 4485
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetAuthSessionTicket")]
			private static extern uint tOPbdEIElFWnwdQgXtveyDCzQfPf(IntPtr, IntPtr, int, ref uint);

			// Token: 0x06001186 RID: 4486 RVA: 0x0000B761 File Offset: 0x00009961
			public override uint ulYOrkWVEccVuXtxnLqDdJBnmxH(IntPtr A_1, IntPtr A_2, int A_3, ref uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.tOPbdEIElFWnwdQgXtveyDCzQfPf(A_1, A_2, A_3, ref A_4);
			}

			// Token: 0x06001187 RID: 4487
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_BeginAuthSession")]
			private static extern uint IUsEsGCPSesxuqvMKDjtMJruPCpIA(IntPtr, IntPtr, int, ulong);

			// Token: 0x06001188 RID: 4488 RVA: 0x0000B76D File Offset: 0x0000996D
			public override uint uLxGTGKdcrXvciiKbTKBIKkeVhqJ(IntPtr A_1, IntPtr A_2, int A_3, ulong A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.IUsEsGCPSesxuqvMKDjtMJruPCpIA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001189 RID: 4489
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_EndAuthSession")]
			private static extern void DaBFSdauMeeSUufKExbEqDLZGTHS(IntPtr, ulong);

			// Token: 0x0600118A RID: 4490 RVA: 0x0000B779 File Offset: 0x00009979
			public override void qncbiHVOymdLWbpEHdRKDdEKNEdO(IntPtr A_1, ulong A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.DaBFSdauMeeSUufKExbEqDLZGTHS(A_1, A_2);
			}

			// Token: 0x0600118B RID: 4491
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_CancelAuthTicket")]
			private static extern void cEwkQcurdRaEdpSmTTGTygKuBjWfA(IntPtr, uint);

			// Token: 0x0600118C RID: 4492 RVA: 0x0000B782 File Offset: 0x00009982
			public override void gukYqnwaXcUETPnelgZCsWnqdTUi(IntPtr A_1, uint A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.cEwkQcurdRaEdpSmTTGTygKuBjWfA(A_1, A_2);
			}

			// Token: 0x0600118D RID: 4493
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_UserHasLicenseForApp")]
			private static extern uint UbpLMBGoCXsuaSRIIPoTwBXUtaiM(IntPtr, ulong, uint);

			// Token: 0x0600118E RID: 4494 RVA: 0x0000B78B File Offset: 0x0000998B
			public override uint riZeyCRZARirrzolOsfiaQzzAokaA(IntPtr A_1, ulong A_2, uint A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.UbpLMBGoCXsuaSRIIPoTwBXUtaiM(A_1, A_2, A_3);
			}

			// Token: 0x0600118F RID: 4495
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_BIsBehindNAT")]
			private static extern bool usLwMNrwnHSUzTClvzBvBbxKyXnN(IntPtr);

			// Token: 0x06001190 RID: 4496 RVA: 0x0000B795 File Offset: 0x00009995
			public override bool tFHnHRSorSKfIBrMBefpwJoZFMGD(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.usLwMNrwnHSUzTClvzBvBbxKyXnN(A_1);
			}

			// Token: 0x06001191 RID: 4497
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_AdvertiseGame")]
			private static extern void GbWaKPhqqJJjLdluOQIwkmLUzutQ(IntPtr, ulong, uint, char);

			// Token: 0x06001192 RID: 4498 RVA: 0x0000B79D File Offset: 0x0000999D
			public override void AyuFBuaLSDFeDfWmBBFuiQszWbbE(IntPtr A_1, ulong A_2, uint A_3, char A_4)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.GbWaKPhqqJJjLdluOQIwkmLUzutQ(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001193 RID: 4499
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_RequestEncryptedAppTicket")]
			private static extern ulong KnWbdvCvbQiJOdmvrATHligETUQy(IntPtr, IntPtr, int);

			// Token: 0x06001194 RID: 4500 RVA: 0x0000B7A9 File Offset: 0x000099A9
			public override ulong QgcKIITDhnLZJXoyqnHgEOnDuGuG(IntPtr A_1, IntPtr A_2, int A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.KnWbdvCvbQiJOdmvrATHligETUQy(A_1, A_2, A_3);
			}

			// Token: 0x06001195 RID: 4501
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetEncryptedAppTicket")]
			private static extern bool XLxfQTYQkBupdyIdlNtwIXWnNfHm(IntPtr, IntPtr, int, ref uint);

			// Token: 0x06001196 RID: 4502 RVA: 0x0000B7B3 File Offset: 0x000099B3
			public override bool ccTIWfecuXSWUPXKHewzpIGtLBHxA(IntPtr A_1, IntPtr A_2, int A_3, ref uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.XLxfQTYQkBupdyIdlNtwIXWnNfHm(A_1, A_2, A_3, ref A_4);
			}

			// Token: 0x06001197 RID: 4503
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetGameBadgeLevel")]
			private static extern int ZvhiqshtqYDsWdAKcCHWtmQChCYJA(IntPtr, int, bool);

			// Token: 0x06001198 RID: 4504 RVA: 0x0000B7BF File Offset: 0x000099BF
			public override int dYTdnvliRYdblyyGdxjliHKuiHNC(IntPtr A_1, int A_2, bool A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.ZvhiqshtqYDsWdAKcCHWtmQChCYJA(A_1, A_2, A_3);
			}

			// Token: 0x06001199 RID: 4505
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_GetPlayerSteamLevel")]
			private static extern int IMThgZAkZiOgWWExQnLjhQoqGcBD(IntPtr);

			// Token: 0x0600119A RID: 4506 RVA: 0x0000B7C9 File Offset: 0x000099C9
			public override int BvFVlGsYZNcNbvPfYRngXejYwnhA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.IMThgZAkZiOgWWExQnLjhQoqGcBD(A_1);
			}

			// Token: 0x0600119B RID: 4507
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUser_RequestStoreAuthURL")]
			private static extern ulong reTkyDxgKtwViTmaWAVvTgsJJPcS(IntPtr, string);

			// Token: 0x0600119C RID: 4508 RVA: 0x0000B7D1 File Offset: 0x000099D1
			public override ulong cJvUhgHiTbtSbFLTmXfYKxxPDuOW(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.reTkyDxgKtwViTmaWAVvTgsJJPcS(A_1, A_2);
			}

			// Token: 0x0600119D RID: 4509
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetSecondsSinceAppActive")]
			private static extern uint SRDdVgZrVvTFSKxjhLPGHpPXmmKH(IntPtr);

			// Token: 0x0600119E RID: 4510 RVA: 0x0000B7DA File Offset: 0x000099DA
			public override uint SoNgPXarALbiPWbwLIenuRotpyBL(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.SRDdVgZrVvTFSKxjhLPGHpPXmmKH(A_1);
			}

			// Token: 0x0600119F RID: 4511
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetSecondsSinceComputerActive")]
			private static extern uint PJONVcGLXZetLpHAOHyKPrwzEIZk(IntPtr);

			// Token: 0x060011A0 RID: 4512 RVA: 0x0000B7E2 File Offset: 0x000099E2
			public override uint WfVDetEqTdHLYRgauhncwUvTUOOU(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.PJONVcGLXZetLpHAOHyKPrwzEIZk(A_1);
			}

			// Token: 0x060011A1 RID: 4513
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetConnectedUniverse")]
			private static extern int sJWnXfsMKpuSMZOGGTCNTXjdRNJJ(IntPtr);

			// Token: 0x060011A2 RID: 4514 RVA: 0x0000B7EA File Offset: 0x000099EA
			public override int QOMNrFgrOuvXnbXuxCREwaMKCaejA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.sJWnXfsMKpuSMZOGGTCNTXjdRNJJ(A_1);
			}

			// Token: 0x060011A3 RID: 4515
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetServerRealTime")]
			private static extern uint DuTZfmOfNttkgBqphPWNojpVvuJk(IntPtr);

			// Token: 0x060011A4 RID: 4516 RVA: 0x0000B7F2 File Offset: 0x000099F2
			public override uint OACcFNlouBbWIDpQFnnqKUdhQLzP(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.DuTZfmOfNttkgBqphPWNojpVvuJk(A_1);
			}

			// Token: 0x060011A5 RID: 4517
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetIPCountry")]
			private static extern IntPtr WNLUKHvWqEDPoPIqJQQChvaakJLj(IntPtr);

			// Token: 0x060011A6 RID: 4518 RVA: 0x0000B7FA File Offset: 0x000099FA
			public override IntPtr uJteMkHPAuzzbjhviPbiZARsNXdH(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.WNLUKHvWqEDPoPIqJQQChvaakJLj(A_1);
			}

			// Token: 0x060011A7 RID: 4519
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetImageSize")]
			private static extern bool ssnbyhVfnkOuLZcnaaIUDfrbdAcgA(IntPtr, int, ref uint, ref uint);

			// Token: 0x060011A8 RID: 4520 RVA: 0x0000B802 File Offset: 0x00009A02
			public override bool czjbVAvdvmGqkHanywpNJDmBRmll(IntPtr A_1, int A_2, ref uint A_3, ref uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.ssnbyhVfnkOuLZcnaaIUDfrbdAcgA(A_1, A_2, ref A_3, ref A_4);
			}

			// Token: 0x060011A9 RID: 4521
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetImageRGBA")]
			private static extern bool kQQTwwQNSnrXZABTRaToYSnAgXGdA(IntPtr, int, IntPtr, int);

			// Token: 0x060011AA RID: 4522 RVA: 0x0000B80E File Offset: 0x00009A0E
			public override bool UtvAgJZLgCydAAerDEQomHgOEyUHA(IntPtr A_1, int A_2, IntPtr A_3, int A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.kQQTwwQNSnrXZABTRaToYSnAgXGdA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x060011AB RID: 4523
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetCSERIPPort")]
			private static extern bool OCCZZDLZEYMBDwEtagCgHRxZhPIGb(IntPtr, ref uint, ref char);

			// Token: 0x060011AC RID: 4524 RVA: 0x0000B81A File Offset: 0x00009A1A
			public override bool DXzclxfsUnujomQqXqtaSvltlfAPA(IntPtr A_1, ref uint A_2, ref char A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.OCCZZDLZEYMBDwEtagCgHRxZhPIGb(A_1, ref A_2, ref A_3);
			}

			// Token: 0x060011AD RID: 4525
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetCurrentBatteryPower")]
			private static extern byte RozSXHSJRreusukgiARngvFsuCTt(IntPtr);

			// Token: 0x060011AE RID: 4526 RVA: 0x0000B824 File Offset: 0x00009A24
			public override byte mfgBcWJPIgbnPmrcXAoBLDWifrxuA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.RozSXHSJRreusukgiARngvFsuCTt(A_1);
			}

			// Token: 0x060011AF RID: 4527
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetAppID")]
			private static extern uint rAoHsrCVvqzGpNyjiWFcwAvdZzxj(IntPtr);

			// Token: 0x060011B0 RID: 4528 RVA: 0x0000B82C File Offset: 0x00009A2C
			public override uint qLmwQqYPTMDRYnVINVIrTRdjbeYR(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.rAoHsrCVvqzGpNyjiWFcwAvdZzxj(A_1);
			}

			// Token: 0x060011B1 RID: 4529
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_SetOverlayNotificationPosition")]
			private static extern void eDmUJukJqmTIGDgArQEyUerKbmDh(IntPtr, uint);

			// Token: 0x060011B2 RID: 4530 RVA: 0x0000B834 File Offset: 0x00009A34
			public override void gbHWttwihmykmBORMviaJSmJNAhA(IntPtr A_1, uint A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.eDmUJukJqmTIGDgArQEyUerKbmDh(A_1, A_2);
			}

			// Token: 0x060011B3 RID: 4531
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_IsAPICallCompleted")]
			private static extern bool gpzRTVsDsUKunUArFyYKExsjUiaq(IntPtr, ulong, ref bool);

			// Token: 0x060011B4 RID: 4532 RVA: 0x0000B83D File Offset: 0x00009A3D
			public override bool YWTGzKOYsuzyUPBGWWNOyfkPxUNH(IntPtr A_1, ulong A_2, ref bool A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.gpzRTVsDsUKunUArFyYKExsjUiaq(A_1, A_2, ref A_3);
			}

			// Token: 0x060011B5 RID: 4533
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetAPICallFailureReason")]
			private static extern int queSDbbyExnveUrirUbyDHFGNgcs(IntPtr, ulong);

			// Token: 0x060011B6 RID: 4534 RVA: 0x0000B847 File Offset: 0x00009A47
			public override int GOFgQiaxFARxMebtyLaMXnJLjfeF(IntPtr A_1, ulong A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.queSDbbyExnveUrirUbyDHFGNgcs(A_1, A_2);
			}

			// Token: 0x060011B7 RID: 4535
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetAPICallResult")]
			private static extern bool uxOaJApAicMUXzBlWHUcSoFwkAiG(IntPtr, ulong, IntPtr, int, int, ref bool);

			// Token: 0x060011B8 RID: 4536 RVA: 0x0000B850 File Offset: 0x00009A50
			public override bool ObUePYhJwQYriIoFoyEDQBCSCsbSA(IntPtr A_1, ulong A_2, IntPtr A_3, int A_4, int A_5, ref bool A_6)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.uxOaJApAicMUXzBlWHUcSoFwkAiG(A_1, A_2, A_3, A_4, A_5, ref A_6);
			}

			// Token: 0x060011B9 RID: 4537
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetIPCCallCount")]
			private static extern uint CswRRVJTAEprTaGHvLKGsiGCGtFk(IntPtr);

			// Token: 0x060011BA RID: 4538 RVA: 0x0000B860 File Offset: 0x00009A60
			public override uint DvicblCkkwozOrLeIdIcRlFQoZKGb(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.CswRRVJTAEprTaGHvLKGsiGCGtFk(A_1);
			}

			// Token: 0x060011BB RID: 4539
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_SetWarningMessageHook")]
			private static extern void FPnHrJjppIpvRAOsdFkyvRdFGnlBA(IntPtr, IntPtr);

			// Token: 0x060011BC RID: 4540 RVA: 0x0000B868 File Offset: 0x00009A68
			public override void NZxpZuEYWotbWZdHSNasiEXCTwFM(IntPtr A_1, IntPtr A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.FPnHrJjppIpvRAOsdFkyvRdFGnlBA(A_1, A_2);
			}

			// Token: 0x060011BD RID: 4541
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_IsOverlayEnabled")]
			private static extern bool DmfJvYbLpbNXdEtQRomuAJnyvTAt(IntPtr);

			// Token: 0x060011BE RID: 4542 RVA: 0x0000B871 File Offset: 0x00009A71
			public override bool LLFWkEBcgxkFeobhcQMXOsHHnzqI(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.DmfJvYbLpbNXdEtQRomuAJnyvTAt(A_1);
			}

			// Token: 0x060011BF RID: 4543
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_BOverlayNeedsPresent")]
			private static extern bool YjTzryljUVFBsaNaiOAwcFeGQQowA(IntPtr);

			// Token: 0x060011C0 RID: 4544 RVA: 0x0000B879 File Offset: 0x00009A79
			public override bool ZgIzPxwiiNboIaKaHkaphCqmYGIX(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.YjTzryljUVFBsaNaiOAwcFeGQQowA(A_1);
			}

			// Token: 0x060011C1 RID: 4545
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_CheckFileSignature")]
			private static extern ulong QPwydaGpzauIPIlgTJIIEyCorwbs(IntPtr, string);

			// Token: 0x060011C2 RID: 4546 RVA: 0x0000B881 File Offset: 0x00009A81
			public override ulong nKHLwqQedbxAwtXGCcpdxpKxHBwk(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.QPwydaGpzauIPIlgTJIIEyCorwbs(A_1, A_2);
			}

			// Token: 0x060011C3 RID: 4547
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_ShowGamepadTextInput")]
			private static extern bool skvUmHeNghwVEWqYBoqwQimMtfpr(IntPtr, int, int, string, uint, string);

			// Token: 0x060011C4 RID: 4548 RVA: 0x0000B88A File Offset: 0x00009A8A
			public override bool lXPtNOUxRtIMXKbUoDPrziHIMxvV(IntPtr A_1, int A_2, int A_3, string A_4, uint A_5, string A_6)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.skvUmHeNghwVEWqYBoqwQimMtfpr(A_1, A_2, A_3, A_4, A_5, A_6);
			}

			// Token: 0x060011C5 RID: 4549
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetEnteredGamepadTextLength")]
			private static extern uint zqeEWYAmrJlPlGNQtFrsxwAvXDFQA(IntPtr);

			// Token: 0x060011C6 RID: 4550 RVA: 0x0000B89A File Offset: 0x00009A9A
			public override uint vdWVgJDmbdDCfnHdfDMQfZvvhKdiA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.zqeEWYAmrJlPlGNQtFrsxwAvXDFQA(A_1);
			}

			// Token: 0x060011C7 RID: 4551
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetEnteredGamepadTextInput")]
			private static extern bool rztvRoAafRTBaqlrDiMuQcDzgRPg(IntPtr, string, uint);

			// Token: 0x060011C8 RID: 4552 RVA: 0x0000B8A2 File Offset: 0x00009AA2
			public override bool AfGOznPkNycGKJcesrbAwsNUCzRI(IntPtr A_1, string A_2, uint A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.rztvRoAafRTBaqlrDiMuQcDzgRPg(A_1, A_2, A_3);
			}

			// Token: 0x060011C9 RID: 4553
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_GetSteamUILanguage")]
			private static extern IntPtr nbORGhsZsYcGtBnsciMtEULQOsFF(IntPtr);

			// Token: 0x060011CA RID: 4554 RVA: 0x0000B8AC File Offset: 0x00009AAC
			public override IntPtr NymZgknMByIYgEBRtUbxnPxlGwqUA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.nbORGhsZsYcGtBnsciMtEULQOsFF(A_1);
			}

			// Token: 0x060011CB RID: 4555
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_IsSteamRunningInVR")]
			private static extern bool jFBGxfTPOMxkBrhJNqMGQfnnCJZv(IntPtr);

			// Token: 0x060011CC RID: 4556 RVA: 0x0000B8B4 File Offset: 0x00009AB4
			public override bool tmZqQxmaCVqflQVfDGNFYMnewkQP(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.jFBGxfTPOMxkBrhJNqMGQfnnCJZv(A_1);
			}

			// Token: 0x060011CD RID: 4557
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_SetOverlayNotificationInset")]
			private static extern void WRLzKmpelmTyrGwIHELqanMQYUFj(IntPtr, int, int);

			// Token: 0x060011CE RID: 4558 RVA: 0x0000B8BC File Offset: 0x00009ABC
			public override void xhEFsfigwETrqvIonYYswZQEKBPR(IntPtr A_1, int A_2, int A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.WRLzKmpelmTyrGwIHELqanMQYUFj(A_1, A_2, A_3);
			}

			// Token: 0x060011CF RID: 4559
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_IsSteamInBigPictureMode")]
			private static extern bool ZJVfQOjKBSRrqdrdNgfrdQnBEHsdA(IntPtr);

			// Token: 0x060011D0 RID: 4560 RVA: 0x0000B8C6 File Offset: 0x00009AC6
			public override bool hRTCVrTextTVzsLWTcbhglVaqlTjA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.ZJVfQOjKBSRrqdrdNgfrdQnBEHsdA(A_1);
			}

			// Token: 0x060011D1 RID: 4561
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_StartVRDashboard")]
			private static extern void EfwjlaCopFAsQZzWhsxebOIIgnOL(IntPtr);

			// Token: 0x060011D2 RID: 4562 RVA: 0x0000B8CE File Offset: 0x00009ACE
			public override void PiiXDcihsVdHdhNYBGuvYaOewwqi(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.EfwjlaCopFAsQZzWhsxebOIIgnOL(A_1);
			}

			// Token: 0x060011D3 RID: 4563
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled")]
			private static extern bool rACZbrkTKVVBLUNFwZAvUpymhEUm(IntPtr);

			// Token: 0x060011D4 RID: 4564 RVA: 0x0000B8D6 File Offset: 0x00009AD6
			public override bool oLNnrHYUmlLgKaOzFVKXwWACKIAl(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.rACZbrkTKVVBLUNFwZAvUpymhEUm(A_1);
			}

			// Token: 0x060011D5 RID: 4565
			[DllImport("steam_api", EntryPoint = "SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled")]
			private static extern void PbwNQxcUOrcfTWdqscoJYlzrbUSW(IntPtr, bool);

			// Token: 0x060011D6 RID: 4566 RVA: 0x0000B8DE File Offset: 0x00009ADE
			public override void JhDLNoYAxMsiHkwIxiJVddRIveFw(IntPtr A_1, bool A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.pwCbPmWdAwNaOMmpycZwtOrjDlex.jkgrUGpFPzlXtrDFbhXmNjxcRpsR.PbwNQxcUOrcfTWdqscoJYlzrbUSW(A_1, A_2);
			}
		}
	}

	// Token: 0x02000275 RID: 629
	private class EfTSZyeJjdLWKutMbjbZlKNUhpcDA
	{
		// Token: 0x060011D8 RID: 4568 RVA: 0x0000B8EF File Offset: 0x00009AEF
		public static bool azSagwZdefVpTHmqbTzKmXIEQBOs()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.azSagwZdefVpTHmqbTzKmXIEQBOs();
		}

		// Token: 0x04002B5A RID: 11098
		public const string TGWtfQPkNgDmRLJCtmWGodtWTFGE = "steam_api64";

		// Token: 0x02000276 RID: 630
		internal class YRQrZCyCocdpcIAuETdoaKNNBckk : aKJZbBDcViMOHnaEFMqVhUKONuwX.phSSQFOieMYyVSRWDSwgAKMiUQlM
		{
			// Token: 0x060011DA RID: 4570 RVA: 0x00037D04 File Offset: 0x00035F04
			public static bool azSagwZdefVpTHmqbTzKmXIEQBOs()
			{
				bool flag;
				try
				{
					aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.OyKsqrkDmXzhniKiIosacqPJYhSw();
					flag = true;
				}
				catch
				{
					flag = false;
				}
				return flag;
			}

			// Token: 0x060011DB RID: 4571
			[DllImport("steam_api64", EntryPoint = "SteamClient")]
			private static extern IntPtr lcdANgfkGZSrCJBZbCLmRbHylUjjA();

			// Token: 0x060011DC RID: 4572 RVA: 0x0000B8F6 File Offset: 0x00009AF6
			public override IntPtr qsoaKViaVAiyArJrztIRQxeDXJzoA()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.lcdANgfkGZSrCJBZbCLmRbHylUjjA();
			}

			// Token: 0x060011DD RID: 4573
			[DllImport("steam_api64", EntryPoint = "SteamController")]
			private static extern IntPtr RsWuQKkYbmAQgZGIggMtqYULWwG();

			// Token: 0x060011DE RID: 4574 RVA: 0x0000B8FD File Offset: 0x00009AFD
			public override IntPtr ERvgtdTluABjrLtyqxCHeuXJQfit()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.RsWuQKkYbmAQgZGIggMtqYULWwG();
			}

			// Token: 0x060011DF RID: 4575
			[DllImport("steam_api64", EntryPoint = "SteamAPI_IsSteamRunning")]
			private static extern bool OyKsqrkDmXzhniKiIosacqPJYhSw();

			// Token: 0x060011E0 RID: 4576 RVA: 0x0000B904 File Offset: 0x00009B04
			public override bool cpfGTVKviCnWqEiruPlLyYVTIzjZ()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.OyKsqrkDmXzhniKiIosacqPJYhSw();
			}

			// Token: 0x060011E1 RID: 4577
			[DllImport("steam_api64", EntryPoint = "SteamAPI_RestartAppIfNecessary")]
			private static extern void iiVFcrxDLyqhFmxOdpqEDERmqgVn(uint);

			// Token: 0x060011E2 RID: 4578 RVA: 0x0000B90B File Offset: 0x00009B0B
			public override void ZessRuKVnBvpzxvaKlBzOhMzfiJC(uint A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.iiVFcrxDLyqhFmxOdpqEDERmqgVn(A_1);
			}

			// Token: 0x060011E3 RID: 4579
			[DllImport("steam_api64", EntryPoint = "SteamAPI_Init")]
			private static extern void GygIyWqDCbeSTQXXIPLeMiLzwzUg();

			// Token: 0x060011E4 RID: 4580 RVA: 0x0000B913 File Offset: 0x00009B13
			public override void BGTKGJQVSulGtMIINrcjEFElEQuw()
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.GygIyWqDCbeSTQXXIPLeMiLzwzUg();
			}

			// Token: 0x060011E5 RID: 4581
			[DllImport("steam_api64", EntryPoint = "SteamAPI_RunCallbacks")]
			private static extern void utEEmwVEYsMCAucbbhDaxoMfFQoc();

			// Token: 0x060011E6 RID: 4582 RVA: 0x0000B91A File Offset: 0x00009B1A
			public override void YHxdrFnBniXUFMiMaolWmqyxTeWS()
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.utEEmwVEYsMCAucbbhDaxoMfFQoc();
			}

			// Token: 0x060011E7 RID: 4583
			[DllImport("steam_api64", EntryPoint = "SteamAPI_RegisterCallback")]
			private static extern void eOCeFzhlcyCDSmexqaewwvWCtXbTA(IntPtr, int);

			// Token: 0x060011E8 RID: 4584 RVA: 0x0000B921 File Offset: 0x00009B21
			public override void wTQVHUpLvhLvapbFzUzfuOHqpZJn(IntPtr A_1, int A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.eOCeFzhlcyCDSmexqaewwvWCtXbTA(A_1, A_2);
			}

			// Token: 0x060011E9 RID: 4585
			[DllImport("steam_api64", EntryPoint = "SteamAPI_UnregisterCallback")]
			private static extern void AyDnIAoUrxsLodBhukLBDDiMDpcl(IntPtr);

			// Token: 0x060011EA RID: 4586 RVA: 0x0000B92A File Offset: 0x00009B2A
			public override void aevKuoimIlKiPWfNytsMXHuPewMU(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.AyDnIAoUrxsLodBhukLBDDiMDpcl(A_1);
			}

			// Token: 0x060011EB RID: 4587
			[DllImport("steam_api64", EntryPoint = "SteamAPI_GetHSteamPipe")]
			private static extern uint pLbDqhYeMnEDQCPWjhyjYdKnxJfZ();

			// Token: 0x060011EC RID: 4588 RVA: 0x0000B932 File Offset: 0x00009B32
			public override uint FYHEkOxEyOACcschFtnjILxBRxck()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.pLbDqhYeMnEDQCPWjhyjYdKnxJfZ();
			}

			// Token: 0x060011ED RID: 4589
			[DllImport("steam_api64", EntryPoint = "SteamAPI_GetHSteamUser")]
			private static extern uint XQXuRTSNBDhHBwGKGtNQvDswfrdw();

			// Token: 0x060011EE RID: 4590 RVA: 0x0000B939 File Offset: 0x00009B39
			public override uint ZwVZkTAGxoPfZVkYnbZzsOmAUaDt()
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.XQXuRTSNBDhHBwGKGtNQvDswfrdw();
			}

			// Token: 0x060011EF RID: 4591
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_CreateSteamPipe")]
			private static extern uint TBSqKZrEmwwsfTDjgBTEbekSFFfX(IntPtr);

			// Token: 0x060011F0 RID: 4592 RVA: 0x0000B940 File Offset: 0x00009B40
			public override uint iLMnYhYAJvGEwJDCuzZvJroxZjBUA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.TBSqKZrEmwwsfTDjgBTEbekSFFfX(A_1);
			}

			// Token: 0x060011F1 RID: 4593
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_BReleaseSteamPipe")]
			private static extern bool XVvHIkWpylAAMnPDEEmUJSpxCsvA(IntPtr, uint);

			// Token: 0x060011F2 RID: 4594 RVA: 0x0000B948 File Offset: 0x00009B48
			public override bool FOjlwliCeouwWqdKYasnkLpeqOZv(IntPtr A_1, uint A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.XVvHIkWpylAAMnPDEEmUJSpxCsvA(A_1, A_2);
			}

			// Token: 0x060011F3 RID: 4595
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_ConnectToGlobalUser")]
			private static extern uint FEpmmOsJNycThsqvwiluwsjQcMAy(IntPtr, uint);

			// Token: 0x060011F4 RID: 4596 RVA: 0x0000B951 File Offset: 0x00009B51
			public override uint SGxQkuSfVCAcDDghJyBJNyKCCZBFb(IntPtr A_1, uint A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.FEpmmOsJNycThsqvwiluwsjQcMAy(A_1, A_2);
			}

			// Token: 0x060011F5 RID: 4597
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_CreateLocalUser")]
			private static extern uint TFUbYFEgqbKxMNsnHOzeYHbAWuvKA(IntPtr, ref uint, uint);

			// Token: 0x060011F6 RID: 4598 RVA: 0x0000B95A File Offset: 0x00009B5A
			public override uint CQzRetkDEAEwxHvFLErXuSfbtWiBA(IntPtr A_1, ref uint A_2, uint A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.TFUbYFEgqbKxMNsnHOzeYHbAWuvKA(A_1, ref A_2, A_3);
			}

			// Token: 0x060011F7 RID: 4599
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_ReleaseUser")]
			private static extern void fDQidFjSDeWDYKeuErhKVCdULwCG(IntPtr, uint, uint);

			// Token: 0x060011F8 RID: 4600 RVA: 0x0000B964 File Offset: 0x00009B64
			public override void imIoxsuTFAzaqIwsBgnVdwMSJmtD(IntPtr A_1, uint A_2, uint A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.fDQidFjSDeWDYKeuErhKVCdULwCG(A_1, A_2, A_3);
			}

			// Token: 0x060011F9 RID: 4601
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamUser")]
			private static extern IntPtr GRmGOQAwLhjkTYICMsDYENetUQCO(IntPtr, uint, uint, string);

			// Token: 0x060011FA RID: 4602 RVA: 0x0000B96E File Offset: 0x00009B6E
			public override IntPtr MRTpvcpeNAeuAvhislpSHqiAagvr(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.GRmGOQAwLhjkTYICMsDYENetUQCO(A_1, A_2, A_3, A_4);
			}

			// Token: 0x060011FB RID: 4603
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamGameServer")]
			private static extern IntPtr wnQcJLyKhtXDkwozxtPrOOmDkCuW(IntPtr, uint, uint, string);

			// Token: 0x060011FC RID: 4604 RVA: 0x0000B97A File Offset: 0x00009B7A
			public override IntPtr iyVpbbZGVbthdRPBadQutJIAPBvv(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.wnQcJLyKhtXDkwozxtPrOOmDkCuW(A_1, A_2, A_3, A_4);
			}

			// Token: 0x060011FD RID: 4605
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_SetLocalIPBinding")]
			private static extern void BxMPiMCAInhnZfBBFdMhtFuIBgUy(IntPtr, uint, char);

			// Token: 0x060011FE RID: 4606 RVA: 0x0000B986 File Offset: 0x00009B86
			public override void mbXOLGnnqQAjNEqitndQRweAFbghA(IntPtr A_1, uint A_2, char A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.BxMPiMCAInhnZfBBFdMhtFuIBgUy(A_1, A_2, A_3);
			}

			// Token: 0x060011FF RID: 4607
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamFriends")]
			private static extern IntPtr IGGjMItNCUhhiElCTccjWbPCKRjl(IntPtr, uint, uint, string);

			// Token: 0x06001200 RID: 4608 RVA: 0x0000B990 File Offset: 0x00009B90
			public override IntPtr zDSXwpxuxWetteRLDrhMNXsIDGsC(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.IGGjMItNCUhhiElCTccjWbPCKRjl(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001201 RID: 4609
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamUtils")]
			private static extern IntPtr HgdsWCCuKoXPBiGcoCIbqFaCzymp(IntPtr, uint, string);

			// Token: 0x06001202 RID: 4610 RVA: 0x0000B99C File Offset: 0x00009B9C
			public override IntPtr SoZfWGDyXVBVoqRTexSGMnJCkdmW(IntPtr A_1, uint A_2, string A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.HgdsWCCuKoXPBiGcoCIbqFaCzymp(A_1, A_2, A_3);
			}

			// Token: 0x06001203 RID: 4611
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamMatchmaking")]
			private static extern IntPtr XusCIWvCBVxaChiPgdvMQIoOScwj(IntPtr, uint, uint, string);

			// Token: 0x06001204 RID: 4612 RVA: 0x0000B9A6 File Offset: 0x00009BA6
			public override IntPtr JqqDLFDWXarzcugtdeMCQcuDrMKT(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.XusCIWvCBVxaChiPgdvMQIoOScwj(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001205 RID: 4613
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamMatchmakingServers")]
			private static extern IntPtr MgIdeycoZCWbavrwjSeNmomWIoHfA(IntPtr, uint, uint, string);

			// Token: 0x06001206 RID: 4614 RVA: 0x0000B9B2 File Offset: 0x00009BB2
			public override IntPtr gXOMGjWtYGxDWDWBuhaIIAMpElKg(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.MgIdeycoZCWbavrwjSeNmomWIoHfA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001207 RID: 4615
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamGenericInterface")]
			private static extern IntPtr jMhnskFHDBlcmPCFxCNURAGTBKsW(IntPtr, uint, uint, string);

			// Token: 0x06001208 RID: 4616 RVA: 0x0000B9BE File Offset: 0x00009BBE
			public override IntPtr lDCdZxiBLywSptnsiRnDNWxlbHdCb(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.jMhnskFHDBlcmPCFxCNURAGTBKsW(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001209 RID: 4617
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamUserStats")]
			private static extern IntPtr ZenUOqgnqFzPHSZCfSORpOkSTzCM(IntPtr, uint, uint, string);

			// Token: 0x0600120A RID: 4618 RVA: 0x0000B9CA File Offset: 0x00009BCA
			public override IntPtr OvomlpTNmldwpgYIDeEdUcAyWYcs(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.ZenUOqgnqFzPHSZCfSORpOkSTzCM(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600120B RID: 4619
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamGameServerStats")]
			private static extern IntPtr cZgSBjuSmcDmQwSxTHAyUHqqbsjJA(IntPtr, uint, uint, string);

			// Token: 0x0600120C RID: 4620 RVA: 0x0000B9D6 File Offset: 0x00009BD6
			public override IntPtr OgpZVgcCHCrUXcUWQHsEwdXzxCru(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.cZgSBjuSmcDmQwSxTHAyUHqqbsjJA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600120D RID: 4621
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamApps")]
			private static extern IntPtr uMLmotbJBvEpNEhpSDnodoaqrqGx(IntPtr, uint, uint, string);

			// Token: 0x0600120E RID: 4622 RVA: 0x0000B9E2 File Offset: 0x00009BE2
			public override IntPtr ZngmUzVkPeHvrgjIrWcVtoOhfLAfA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.uMLmotbJBvEpNEhpSDnodoaqrqGx(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600120F RID: 4623
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamNetworking")]
			private static extern IntPtr HOVdKLhxPAtRPwjGyVSokyvMYUUo(IntPtr, uint, uint, string);

			// Token: 0x06001210 RID: 4624 RVA: 0x0000B9EE File Offset: 0x00009BEE
			public override IntPtr BxBlaSTzfGjdUSRfPaAKSDuanSdp(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.HOVdKLhxPAtRPwjGyVSokyvMYUUo(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001211 RID: 4625
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamRemoteStorage")]
			private static extern IntPtr UHFgVlvdLIkdrXUzUMwRoJdEiQHA(IntPtr, uint, uint, string);

			// Token: 0x06001212 RID: 4626 RVA: 0x0000B9FA File Offset: 0x00009BFA
			public override IntPtr lvaGbjYxyJueDNTowEQZLqpkeRfAA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.UHFgVlvdLIkdrXUzUMwRoJdEiQHA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001213 RID: 4627
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamScreenshots")]
			private static extern IntPtr RhaDrIKsKWVoesWxHYgZIUgWUqjPA(IntPtr, uint, uint, string);

			// Token: 0x06001214 RID: 4628 RVA: 0x0000BA06 File Offset: 0x00009C06
			public override IntPtr vhWIpgIxSGbwBMYnaRISjolVxpSV(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.RhaDrIKsKWVoesWxHYgZIUgWUqjPA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001215 RID: 4629
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetIPCCallCount")]
			private static extern uint qsCNlwSurhNZvGHyeXsKeiCUoAc(IntPtr);

			// Token: 0x06001216 RID: 4630 RVA: 0x0000BA12 File Offset: 0x00009C12
			public override uint pDtliptQJodTUHisbXfUpoLUIimP(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.qsCNlwSurhNZvGHyeXsKeiCUoAc(A_1);
			}

			// Token: 0x06001217 RID: 4631
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_SetWarningMessageHook")]
			private static extern void bCnLUIcDggRjpfKLNhfftbBTQQl(IntPtr, IntPtr);

			// Token: 0x06001218 RID: 4632 RVA: 0x0000BA1A File Offset: 0x00009C1A
			public override void BBAYlAOiaakXFrUSFwBVlCmfxjxJ(IntPtr A_1, IntPtr A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.bCnLUIcDggRjpfKLNhfftbBTQQl(A_1, A_2);
			}

			// Token: 0x06001219 RID: 4633
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_BShutdownIfAllPipesClosed")]
			private static extern bool rGOjcPSDTfBVgAUeJFmrCRNIahQcc(IntPtr);

			// Token: 0x0600121A RID: 4634 RVA: 0x0000BA23 File Offset: 0x00009C23
			public override bool YaViDUNRPLKosWWagQxmjBwssmFG(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.rGOjcPSDTfBVgAUeJFmrCRNIahQcc(A_1);
			}

			// Token: 0x0600121B RID: 4635
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamHTTP")]
			private static extern IntPtr ndYpqCjVpsgIQJBZAQRHvLAkfwie(IntPtr, uint, uint, string);

			// Token: 0x0600121C RID: 4636 RVA: 0x0000BA2B File Offset: 0x00009C2B
			public override IntPtr jlYfybdnIbcOQYmJDGKqifneouqk(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.ndYpqCjVpsgIQJBZAQRHvLAkfwie(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600121D RID: 4637
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamController")]
			private static extern IntPtr LwhBGgbLUdDMQRQrJWVWTRBAcQTwA(IntPtr, uint, uint, string);

			// Token: 0x0600121E RID: 4638 RVA: 0x0000BA37 File Offset: 0x00009C37
			public override IntPtr fkwWFkWRMcNAMOkdJnjOtBVagTijA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.LwhBGgbLUdDMQRQrJWVWTRBAcQTwA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600121F RID: 4639
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamUGC")]
			private static extern IntPtr LqhDfDJRDnxsoKDtLeOmByDwwHQW(IntPtr, uint, uint, string);

			// Token: 0x06001220 RID: 4640 RVA: 0x0000BA43 File Offset: 0x00009C43
			public override IntPtr EqYzXIskxJLfOUPClzQaacsqvaDx(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.LqhDfDJRDnxsoKDtLeOmByDwwHQW(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001221 RID: 4641
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamAppList")]
			private static extern IntPtr XgbfreHdRSYdDTGFpsBObXDAsdLaA(IntPtr, uint, uint, string);

			// Token: 0x06001222 RID: 4642 RVA: 0x0000BA4F File Offset: 0x00009C4F
			public override IntPtr dXSrZZceCwORgNRILYoChBUOGRgr(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.XgbfreHdRSYdDTGFpsBObXDAsdLaA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001223 RID: 4643
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamMusic")]
			private static extern IntPtr IKIgeAQEoXoxHZylFQwfwfTgsLdc(IntPtr, uint, uint, string);

			// Token: 0x06001224 RID: 4644 RVA: 0x0000BA5B File Offset: 0x00009C5B
			public override IntPtr HtqtcawUVvhseJRPWeNJxcHoEkmAA(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.IKIgeAQEoXoxHZylFQwfwfTgsLdc(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001225 RID: 4645
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamMusicRemote")]
			private static extern IntPtr DOQRdiZlahXozIhEOMZjaokfmgVl(IntPtr, uint, uint, string);

			// Token: 0x06001226 RID: 4646 RVA: 0x0000BA67 File Offset: 0x00009C67
			public override IntPtr nnkFFugxIQQaQPtxmqPLdkqNfoOr(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.DOQRdiZlahXozIhEOMZjaokfmgVl(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001227 RID: 4647
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamHTMLSurface")]
			private static extern IntPtr RDqyFWMPsDbXugOfGVOaSkSakvSX(IntPtr, uint, uint, string);

			// Token: 0x06001228 RID: 4648 RVA: 0x0000BA73 File Offset: 0x00009C73
			public override IntPtr RBEUkoZVoTgWKKiLKXMloEtuegmf(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.RDqyFWMPsDbXugOfGVOaSkSakvSX(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001229 RID: 4649
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamInventory")]
			private static extern IntPtr OFLIhpVBDvsUtAfJJBwKMIuiZHrP(IntPtr, uint, uint, string);

			// Token: 0x0600122A RID: 4650 RVA: 0x0000BA7F File Offset: 0x00009C7F
			public override IntPtr BfPXhIjOmslWvdLmiCJjzpsIugnU(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.OFLIhpVBDvsUtAfJJBwKMIuiZHrP(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600122B RID: 4651
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamVideo")]
			private static extern IntPtr cRIPHGsgbPufMxcSoKwUhGqWbEMR(IntPtr, uint, uint, string);

			// Token: 0x0600122C RID: 4652 RVA: 0x0000BA8B File Offset: 0x00009C8B
			public override IntPtr SAoBRomFDaiCgiXvdzpTBVTHbenEb(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.cRIPHGsgbPufMxcSoKwUhGqWbEMR(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600122D RID: 4653
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamClient_GetISteamParentalSettings")]
			private static extern IntPtr WatbGPcVUybdZpayWEkoLnoUHpSwA(IntPtr, uint, uint, string);

			// Token: 0x0600122E RID: 4654 RVA: 0x0000BA97 File Offset: 0x00009C97
			public override IntPtr HqOLlaZkTTEnoJmjxKdrYydIKhjd(IntPtr A_1, uint A_2, uint A_3, string A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.WatbGPcVUybdZpayWEkoLnoUHpSwA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600122F RID: 4655
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_Init")]
			private static extern bool vDzjptKnhMxEMmTWbcFugYoEDZnVB(IntPtr);

			// Token: 0x06001230 RID: 4656 RVA: 0x0000BAA3 File Offset: 0x00009CA3
			public override bool lREMlJnHJjhqTOrBpqArgWhfHjFg(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.vDzjptKnhMxEMmTWbcFugYoEDZnVB(A_1);
			}

			// Token: 0x06001231 RID: 4657
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_Shutdown")]
			private static extern bool knnMnObmbftCvAbjlebqMmtcugnP(IntPtr);

			// Token: 0x06001232 RID: 4658 RVA: 0x0000BAAB File Offset: 0x00009CAB
			public override bool hgZrootfPRznUWEAGBHcViOrdcRk(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.knnMnObmbftCvAbjlebqMmtcugnP(A_1);
			}

			// Token: 0x06001233 RID: 4659
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_RunFrame")]
			private static extern bool FeVVSzrsRlheugBadOKOewptPrxl(IntPtr);

			// Token: 0x06001234 RID: 4660 RVA: 0x0000BAB3 File Offset: 0x00009CB3
			public override bool qXmQWilNvlTGXIfWcIOTyuJBacqx(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.FeVVSzrsRlheugBadOKOewptPrxl(A_1);
			}

			// Token: 0x06001235 RID: 4661
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetConnectedControllers")]
			private static extern int aTbPWabgnTByBKzwChDesjlwTikH(IntPtr, [In] [Out] ulong[]);

			// Token: 0x06001236 RID: 4662 RVA: 0x0000BABB File Offset: 0x00009CBB
			public override int iouZThGMwXYQrCTbfjkvwoaIBqjf(IntPtr A_1, ulong[] A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.aTbPWabgnTByBKzwChDesjlwTikH(A_1, A_2);
			}

			// Token: 0x06001237 RID: 4663
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetConnectedControllers")]
			private static extern int aTbPWabgnTByBKzwChDesjlwTikH(IntPtr, IntPtr);

			// Token: 0x06001238 RID: 4664 RVA: 0x0000BAC4 File Offset: 0x00009CC4
			public override int iouZThGMwXYQrCTbfjkvwoaIBqjf(IntPtr A_1, IntPtr A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.aTbPWabgnTByBKzwChDesjlwTikH(A_1, A_2);
			}

			// Token: 0x06001239 RID: 4665
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_ShowBindingPanel")]
			private static extern bool hVcvSrZiXXRlvSYnbQxyElUEKUMe(IntPtr, ulong);

			// Token: 0x0600123A RID: 4666 RVA: 0x0000BACD File Offset: 0x00009CCD
			public override bool iHNHzUETsanHMlDqqsMHclsbCyYx(IntPtr A_1, ulong A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.hVcvSrZiXXRlvSYnbQxyElUEKUMe(A_1, A_2);
			}

			// Token: 0x0600123B RID: 4667
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetActionSetHandle")]
			private static extern ulong eixQrTRfmSEYFeqlDnrepeitmlvGA(IntPtr, string);

			// Token: 0x0600123C RID: 4668 RVA: 0x0000BAD6 File Offset: 0x00009CD6
			public override ulong kifVdkqdlFRFizQgOucwlwZZbGQx(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.eixQrTRfmSEYFeqlDnrepeitmlvGA(A_1, A_2);
			}

			// Token: 0x0600123D RID: 4669
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_ActivateActionSet")]
			private static extern void RNeVZguuULqGtrCyhSBGFycCaQzs(IntPtr, ulong, ulong);

			// Token: 0x0600123E RID: 4670 RVA: 0x0000BADF File Offset: 0x00009CDF
			public override void rutoslhdBseuUbXCXVYdtVyOqXOUA(IntPtr A_1, ulong A_2, ulong A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.RNeVZguuULqGtrCyhSBGFycCaQzs(A_1, A_2, A_3);
			}

			// Token: 0x0600123F RID: 4671
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetCurrentActionSet")]
			private static extern ulong FEBceYcxESgGOShxsXDFeHpdAkXoA(IntPtr, ulong);

			// Token: 0x06001240 RID: 4672 RVA: 0x0000BAE9 File Offset: 0x00009CE9
			public override ulong iOnvAAUHqMbedHIwcbENQHyCzZiN(IntPtr A_1, ulong A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.FEBceYcxESgGOShxsXDFeHpdAkXoA(A_1, A_2);
			}

			// Token: 0x06001241 RID: 4673
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionHandle")]
			private static extern ulong cdBuevvomhfbihirPDSxIIpnXMGf(IntPtr, string);

			// Token: 0x06001242 RID: 4674 RVA: 0x0000BAF2 File Offset: 0x00009CF2
			public override ulong BIVjjAskLxnUFdMxfWIWbkvkDbWH(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.cdBuevvomhfbihirPDSxIIpnXMGf(A_1, A_2);
			}

			// Token: 0x06001243 RID: 4675
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionData")]
			private static extern PPgMDetHwTRWvDBIryVGLOZscnYx MUgEdreNRbZRfBdreoYAEfhhuyVhA(IntPtr, ulong, ulong);

			// Token: 0x06001244 RID: 4676 RVA: 0x0000BAFB File Offset: 0x00009CFB
			public override PPgMDetHwTRWvDBIryVGLOZscnYx lYzHGRQLXvNHWyIYabLgAUIQVllEA(IntPtr A_1, ulong A_2, ulong A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.MUgEdreNRbZRfBdreoYAEfhhuyVhA(A_1, A_2, A_3);
			}

			// Token: 0x06001245 RID: 4677
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionOrigins")]
			private static extern int zKBaFFSQtaJaqwFesiKoHvvrxlJnA(IntPtr, ulong, ulong, ulong, ref uint);

			// Token: 0x06001246 RID: 4678 RVA: 0x0000BB05 File Offset: 0x00009D05
			public override int jHivUHLgPliRzEFETqebjCnYjNbl(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, ref uint A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.zKBaFFSQtaJaqwFesiKoHvvrxlJnA(A_1, A_2, A_3, A_4, ref A_5);
			}

			// Token: 0x06001247 RID: 4679
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetDigitalActionOrigins")]
			private static extern int zKBaFFSQtaJaqwFesiKoHvvrxlJnA(IntPtr, ulong, ulong, ulong, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[]);

			// Token: 0x06001248 RID: 4680 RVA: 0x0000BB13 File Offset: 0x00009D13
			public override int jHivUHLgPliRzEFETqebjCnYjNbl(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.zKBaFFSQtaJaqwFesiKoHvvrxlJnA(A_1, A_2, A_3, A_4, A_5);
			}

			// Token: 0x06001249 RID: 4681
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionHandle")]
			private static extern ulong BOZgodBLKMtjyDlZKzdkeCFEHAe(IntPtr, string);

			// Token: 0x0600124A RID: 4682 RVA: 0x0000BB21 File Offset: 0x00009D21
			public override ulong eyVrrLdbpOElnksRCckZvnZSRidJA(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.BOZgodBLKMtjyDlZKzdkeCFEHAe(A_1, A_2);
			}

			// Token: 0x0600124B RID: 4683
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionData")]
			private static extern wIFHtfnqnmUTZyJRXHCZPpFEVNIB BbhhVAqgquksICxvhirYEigMchvw(IntPtr, ulong, ulong);

			// Token: 0x0600124C RID: 4684 RVA: 0x0000BB2A File Offset: 0x00009D2A
			public override wIFHtfnqnmUTZyJRXHCZPpFEVNIB YovpYmbbjPVdMXEhOQzmNtcCcRpJ(IntPtr A_1, ulong A_2, ulong A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.BbhhVAqgquksICxvhirYEigMchvw(A_1, A_2, A_3);
			}

			// Token: 0x0600124D RID: 4685
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionOrigins")]
			private static extern int UTykmePmUcjnCdkMyUqbuVrjRJoU(IntPtr, ulong, ulong, ulong, ref uint);

			// Token: 0x0600124E RID: 4686 RVA: 0x0000BB34 File Offset: 0x00009D34
			public override int EhfwxURStzkTgCKTmFbyKQRiLpzQ(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, ref uint A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.UTykmePmUcjnCdkMyUqbuVrjRJoU(A_1, A_2, A_3, A_4, ref A_5);
			}

			// Token: 0x0600124F RID: 4687
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_GetAnalogActionOrigins")]
			private static extern int UTykmePmUcjnCdkMyUqbuVrjRJoU(IntPtr, ulong, ulong, ulong, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[]);

			// Token: 0x06001250 RID: 4688 RVA: 0x0000BB42 File Offset: 0x00009D42
			public override int EhfwxURStzkTgCKTmFbyKQRiLpzQ(IntPtr A_1, ulong A_2, ulong A_3, ulong A_4, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] A_5)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.UTykmePmUcjnCdkMyUqbuVrjRJoU(A_1, A_2, A_3, A_4, A_5);
			}

			// Token: 0x06001251 RID: 4689
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_StopAnalogActionMomentum")]
			private static extern void mPgAeMGRYiJulSppvzCJeeaNbLyjb(IntPtr, ulong, ulong);

			// Token: 0x06001252 RID: 4690 RVA: 0x0000BB50 File Offset: 0x00009D50
			public override void tZMgDAenaHFQHjwqoZNVXHsjfujfA(IntPtr A_1, ulong A_2, ulong A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.mPgAeMGRYiJulSppvzCJeeaNbLyjb(A_1, A_2, A_3);
			}

			// Token: 0x06001253 RID: 4691
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamController_TriggerHapticPulse")]
			private static extern void vdfwGNBhdObbcPPpUdxEdPAcSHZfA(IntPtr, ulong, uint, ushort);

			// Token: 0x06001254 RID: 4692 RVA: 0x0000BB5A File Offset: 0x00009D5A
			public override void ggZLfUQBRGhWuthRVdxPuddLGiOHA(IntPtr A_1, ulong A_2, uint A_3, ushort A_4)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.vdfwGNBhdObbcPPpUdxEdPAcSHZfA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001255 RID: 4693
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetHSteamUser")]
			private static extern uint TtcxEuCdshdUtBvcalcPvcVYAeNY(IntPtr);

			// Token: 0x06001256 RID: 4694 RVA: 0x0000BB66 File Offset: 0x00009D66
			public override uint LnLHAWpavDuATFOMEEgXmOGCnhkh(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.TtcxEuCdshdUtBvcalcPvcVYAeNY(A_1);
			}

			// Token: 0x06001257 RID: 4695
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_BLoggedOn")]
			private static extern bool kPnFVakqRPVCxickYCgLlieXGAnbA(IntPtr);

			// Token: 0x06001258 RID: 4696 RVA: 0x0000BB6E File Offset: 0x00009D6E
			public override bool pUPuDPqDRJXnwYfuTNYKFXrXsplS(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.kPnFVakqRPVCxickYCgLlieXGAnbA(A_1);
			}

			// Token: 0x06001259 RID: 4697
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetSteamID")]
			private static extern ulong dwgXMSvEEXkZardfawEICcbimhuc(IntPtr);

			// Token: 0x0600125A RID: 4698 RVA: 0x0000BB76 File Offset: 0x00009D76
			public override ulong ygtfiQJIwadJpbkmQHPsGUMXGvit(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.dwgXMSvEEXkZardfawEICcbimhuc(A_1);
			}

			// Token: 0x0600125B RID: 4699
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_InitiateGameConnection")]
			private static extern int tJfzqAfLfYxrjSgKLIKXBgZnlkZQA(IntPtr, IntPtr, int, ulong, uint, char, bool);

			// Token: 0x0600125C RID: 4700 RVA: 0x0000BB7E File Offset: 0x00009D7E
			public override int QWJUgpEajfxcCfcGLIzuTcQYEgde(IntPtr A_1, IntPtr A_2, int A_3, ulong A_4, uint A_5, char A_6, bool A_7)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.tJfzqAfLfYxrjSgKLIKXBgZnlkZQA(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
			}

			// Token: 0x0600125D RID: 4701
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_TerminateGameConnection")]
			private static extern void BDktQERNzRfJmAtgkWSbrxvopmyD(IntPtr, uint, char);

			// Token: 0x0600125E RID: 4702 RVA: 0x0000BB90 File Offset: 0x00009D90
			public override void CBfTEWvyhqlhabHAvuiwIRmUcTmM(IntPtr A_1, uint A_2, char A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.BDktQERNzRfJmAtgkWSbrxvopmyD(A_1, A_2, A_3);
			}

			// Token: 0x0600125F RID: 4703
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_TrackAppUsageEvent")]
			private static extern void yDsXkjSGfgJYzVWGTMzErvNapQOM(IntPtr, ulong, int, string);

			// Token: 0x06001260 RID: 4704 RVA: 0x0000BB9A File Offset: 0x00009D9A
			public override void CXUcALRvMlwWXXSyOlBmIGfQFGUZ(IntPtr A_1, ulong A_2, int A_3, string A_4)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.yDsXkjSGfgJYzVWGTMzErvNapQOM(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001261 RID: 4705
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetUserDataFolder")]
			private static extern bool AqscsDEYoPubxoQsfplUZfaxAdKpA(IntPtr, string, int);

			// Token: 0x06001262 RID: 4706 RVA: 0x0000BBA6 File Offset: 0x00009DA6
			public override bool BfGSQApihWPjbUAmcwsyewoKitHC(IntPtr A_1, string A_2, int A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.AqscsDEYoPubxoQsfplUZfaxAdKpA(A_1, A_2, A_3);
			}

			// Token: 0x06001263 RID: 4707
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_StartVoiceRecording")]
			private static extern void LDiDqKLZIqOLgvUgHsGMZiyTrlHV(IntPtr);

			// Token: 0x06001264 RID: 4708 RVA: 0x0000BBB0 File Offset: 0x00009DB0
			public override void VenmLxCApjKgImYoXpCcnLUvFgVu(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.LDiDqKLZIqOLgvUgHsGMZiyTrlHV(A_1);
			}

			// Token: 0x06001265 RID: 4709
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_StopVoiceRecording")]
			private static extern void GyLWHkcDyTArJetwnNDNODQXGYeI(IntPtr);

			// Token: 0x06001266 RID: 4710 RVA: 0x0000BBB8 File Offset: 0x00009DB8
			public override void FFvSvaIliIavwOuJdHwTfNvmFiBmA(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.GyLWHkcDyTArJetwnNDNODQXGYeI(A_1);
			}

			// Token: 0x06001267 RID: 4711
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetAvailableVoice")]
			private static extern uint RlREqjSDTFPSMxgsJbfWJuwdnefR(IntPtr, ref uint, ref uint, uint);

			// Token: 0x06001268 RID: 4712 RVA: 0x0000BBC0 File Offset: 0x00009DC0
			public override uint fSEzuYUoqjFYMpoHgNapnuhDADOS(IntPtr A_1, ref uint A_2, ref uint A_3, uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.RlREqjSDTFPSMxgsJbfWJuwdnefR(A_1, ref A_2, ref A_3, A_4);
			}

			// Token: 0x06001269 RID: 4713
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetVoice")]
			private static extern uint zfBDJFSwWBTSpFcAYxmCKcrbifnN(IntPtr, bool, IntPtr, uint, ref uint, bool, IntPtr, uint, ref uint, uint);

			// Token: 0x0600126A RID: 4714 RVA: 0x00037D34 File Offset: 0x00035F34
			public override uint dsxYGQgbKkYocJhjoaDQjAEIiEpHb(IntPtr A_1, bool A_2, IntPtr A_3, uint A_4, ref uint A_5, bool A_6, IntPtr A_7, uint A_8, ref uint A_9, uint A_10)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.zfBDJFSwWBTSpFcAYxmCKcrbifnN(A_1, A_2, A_3, A_4, ref A_5, A_6, A_7, A_8, ref A_9, A_10);
			}

			// Token: 0x0600126B RID: 4715
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_DecompressVoice")]
			private static extern uint ygWHfqIKhaiaFPatmzSyFGeLGjuI(IntPtr, IntPtr, uint, IntPtr, uint, ref uint, uint);

			// Token: 0x0600126C RID: 4716 RVA: 0x0000BBCC File Offset: 0x00009DCC
			public override uint cPpgeKHXTikVlnlZeoIktuGEysaAA(IntPtr A_1, IntPtr A_2, uint A_3, IntPtr A_4, uint A_5, ref uint A_6, uint A_7)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.ygWHfqIKhaiaFPatmzSyFGeLGjuI(A_1, A_2, A_3, A_4, A_5, ref A_6, A_7);
			}

			// Token: 0x0600126D RID: 4717
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetVoiceOptimalSampleRate")]
			private static extern uint IkLBCjZnVBPvmrjhspmHaiDzggyj(IntPtr);

			// Token: 0x0600126E RID: 4718 RVA: 0x0000BBDE File Offset: 0x00009DDE
			public override uint tUiXCJEmTEKsAtdLPVKUoiAYLyWH(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.IkLBCjZnVBPvmrjhspmHaiDzggyj(A_1);
			}

			// Token: 0x0600126F RID: 4719
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetAuthSessionTicket")]
			private static extern uint tOPbdEIElFWnwdQgXtveyDCzQfPf(IntPtr, IntPtr, int, ref uint);

			// Token: 0x06001270 RID: 4720 RVA: 0x0000BBE6 File Offset: 0x00009DE6
			public override uint ulYOrkWVEccVuXtxnLqDdJBnmxH(IntPtr A_1, IntPtr A_2, int A_3, ref uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.tOPbdEIElFWnwdQgXtveyDCzQfPf(A_1, A_2, A_3, ref A_4);
			}

			// Token: 0x06001271 RID: 4721
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_BeginAuthSession")]
			private static extern uint IUsEsGCPSesxuqvMKDjtMJruPCpIA(IntPtr, IntPtr, int, ulong);

			// Token: 0x06001272 RID: 4722 RVA: 0x0000BBF2 File Offset: 0x00009DF2
			public override uint uLxGTGKdcrXvciiKbTKBIKkeVhqJ(IntPtr A_1, IntPtr A_2, int A_3, ulong A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.IUsEsGCPSesxuqvMKDjtMJruPCpIA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001273 RID: 4723
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_EndAuthSession")]
			private static extern void DaBFSdauMeeSUufKExbEqDLZGTHS(IntPtr, ulong);

			// Token: 0x06001274 RID: 4724 RVA: 0x0000BBFE File Offset: 0x00009DFE
			public override void qncbiHVOymdLWbpEHdRKDdEKNEdO(IntPtr A_1, ulong A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.DaBFSdauMeeSUufKExbEqDLZGTHS(A_1, A_2);
			}

			// Token: 0x06001275 RID: 4725
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_CancelAuthTicket")]
			private static extern void cEwkQcurdRaEdpSmTTGTygKuBjWfA(IntPtr, uint);

			// Token: 0x06001276 RID: 4726 RVA: 0x0000BC07 File Offset: 0x00009E07
			public override void gukYqnwaXcUETPnelgZCsWnqdTUi(IntPtr A_1, uint A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.cEwkQcurdRaEdpSmTTGTygKuBjWfA(A_1, A_2);
			}

			// Token: 0x06001277 RID: 4727
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_UserHasLicenseForApp")]
			private static extern uint UbpLMBGoCXsuaSRIIPoTwBXUtaiM(IntPtr, ulong, uint);

			// Token: 0x06001278 RID: 4728 RVA: 0x0000BC10 File Offset: 0x00009E10
			public override uint riZeyCRZARirrzolOsfiaQzzAokaA(IntPtr A_1, ulong A_2, uint A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.UbpLMBGoCXsuaSRIIPoTwBXUtaiM(A_1, A_2, A_3);
			}

			// Token: 0x06001279 RID: 4729
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_BIsBehindNAT")]
			private static extern bool usLwMNrwnHSUzTClvzBvBbxKyXnN(IntPtr);

			// Token: 0x0600127A RID: 4730 RVA: 0x0000BC1A File Offset: 0x00009E1A
			public override bool tFHnHRSorSKfIBrMBefpwJoZFMGD(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.usLwMNrwnHSUzTClvzBvBbxKyXnN(A_1);
			}

			// Token: 0x0600127B RID: 4731
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_AdvertiseGame")]
			private static extern void GbWaKPhqqJJjLdluOQIwkmLUzutQ(IntPtr, ulong, uint, char);

			// Token: 0x0600127C RID: 4732 RVA: 0x0000BC22 File Offset: 0x00009E22
			public override void AyuFBuaLSDFeDfWmBBFuiQszWbbE(IntPtr A_1, ulong A_2, uint A_3, char A_4)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.GbWaKPhqqJJjLdluOQIwkmLUzutQ(A_1, A_2, A_3, A_4);
			}

			// Token: 0x0600127D RID: 4733
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_RequestEncryptedAppTicket")]
			private static extern ulong KnWbdvCvbQiJOdmvrATHligETUQy(IntPtr, IntPtr, int);

			// Token: 0x0600127E RID: 4734 RVA: 0x0000BC2E File Offset: 0x00009E2E
			public override ulong QgcKIITDhnLZJXoyqnHgEOnDuGuG(IntPtr A_1, IntPtr A_2, int A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.KnWbdvCvbQiJOdmvrATHligETUQy(A_1, A_2, A_3);
			}

			// Token: 0x0600127F RID: 4735
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetEncryptedAppTicket")]
			private static extern bool XLxfQTYQkBupdyIdlNtwIXWnNfHm(IntPtr, IntPtr, int, ref uint);

			// Token: 0x06001280 RID: 4736 RVA: 0x0000BC38 File Offset: 0x00009E38
			public override bool ccTIWfecuXSWUPXKHewzpIGtLBHxA(IntPtr A_1, IntPtr A_2, int A_3, ref uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.XLxfQTYQkBupdyIdlNtwIXWnNfHm(A_1, A_2, A_3, ref A_4);
			}

			// Token: 0x06001281 RID: 4737
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetGameBadgeLevel")]
			private static extern int ZvhiqshtqYDsWdAKcCHWtmQChCYJA(IntPtr, int, bool);

			// Token: 0x06001282 RID: 4738 RVA: 0x0000BC44 File Offset: 0x00009E44
			public override int dYTdnvliRYdblyyGdxjliHKuiHNC(IntPtr A_1, int A_2, bool A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.ZvhiqshtqYDsWdAKcCHWtmQChCYJA(A_1, A_2, A_3);
			}

			// Token: 0x06001283 RID: 4739
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_GetPlayerSteamLevel")]
			private static extern int IMThgZAkZiOgWWExQnLjhQoqGcBD(IntPtr);

			// Token: 0x06001284 RID: 4740 RVA: 0x0000BC4E File Offset: 0x00009E4E
			public override int BvFVlGsYZNcNbvPfYRngXejYwnhA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.IMThgZAkZiOgWWExQnLjhQoqGcBD(A_1);
			}

			// Token: 0x06001285 RID: 4741
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUser_RequestStoreAuthURL")]
			private static extern ulong reTkyDxgKtwViTmaWAVvTgsJJPcS(IntPtr, string);

			// Token: 0x06001286 RID: 4742 RVA: 0x0000BC56 File Offset: 0x00009E56
			public override ulong cJvUhgHiTbtSbFLTmXfYKxxPDuOW(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.reTkyDxgKtwViTmaWAVvTgsJJPcS(A_1, A_2);
			}

			// Token: 0x06001287 RID: 4743
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetSecondsSinceAppActive")]
			private static extern uint SRDdVgZrVvTFSKxjhLPGHpPXmmKH(IntPtr);

			// Token: 0x06001288 RID: 4744 RVA: 0x0000BC5F File Offset: 0x00009E5F
			public override uint SoNgPXarALbiPWbwLIenuRotpyBL(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.SRDdVgZrVvTFSKxjhLPGHpPXmmKH(A_1);
			}

			// Token: 0x06001289 RID: 4745
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetSecondsSinceComputerActive")]
			private static extern uint PJONVcGLXZetLpHAOHyKPrwzEIZk(IntPtr);

			// Token: 0x0600128A RID: 4746 RVA: 0x0000BC67 File Offset: 0x00009E67
			public override uint WfVDetEqTdHLYRgauhncwUvTUOOU(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.PJONVcGLXZetLpHAOHyKPrwzEIZk(A_1);
			}

			// Token: 0x0600128B RID: 4747
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetConnectedUniverse")]
			private static extern int sJWnXfsMKpuSMZOGGTCNTXjdRNJJ(IntPtr);

			// Token: 0x0600128C RID: 4748 RVA: 0x0000BC6F File Offset: 0x00009E6F
			public override int QOMNrFgrOuvXnbXuxCREwaMKCaejA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.sJWnXfsMKpuSMZOGGTCNTXjdRNJJ(A_1);
			}

			// Token: 0x0600128D RID: 4749
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetServerRealTime")]
			private static extern uint DuTZfmOfNttkgBqphPWNojpVvuJk(IntPtr);

			// Token: 0x0600128E RID: 4750 RVA: 0x0000BC77 File Offset: 0x00009E77
			public override uint OACcFNlouBbWIDpQFnnqKUdhQLzP(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.DuTZfmOfNttkgBqphPWNojpVvuJk(A_1);
			}

			// Token: 0x0600128F RID: 4751
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetIPCountry")]
			private static extern IntPtr WNLUKHvWqEDPoPIqJQQChvaakJLj(IntPtr);

			// Token: 0x06001290 RID: 4752 RVA: 0x0000BC7F File Offset: 0x00009E7F
			public override IntPtr uJteMkHPAuzzbjhviPbiZARsNXdH(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.WNLUKHvWqEDPoPIqJQQChvaakJLj(A_1);
			}

			// Token: 0x06001291 RID: 4753
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetImageSize")]
			private static extern bool ssnbyhVfnkOuLZcnaaIUDfrbdAcgA(IntPtr, int, ref uint, ref uint);

			// Token: 0x06001292 RID: 4754 RVA: 0x0000BC87 File Offset: 0x00009E87
			public override bool czjbVAvdvmGqkHanywpNJDmBRmll(IntPtr A_1, int A_2, ref uint A_3, ref uint A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.ssnbyhVfnkOuLZcnaaIUDfrbdAcgA(A_1, A_2, ref A_3, ref A_4);
			}

			// Token: 0x06001293 RID: 4755
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetImageRGBA")]
			private static extern bool kQQTwwQNSnrXZABTRaToYSnAgXGdA(IntPtr, int, IntPtr, int);

			// Token: 0x06001294 RID: 4756 RVA: 0x0000BC93 File Offset: 0x00009E93
			public override bool UtvAgJZLgCydAAerDEQomHgOEyUHA(IntPtr A_1, int A_2, IntPtr A_3, int A_4)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.kQQTwwQNSnrXZABTRaToYSnAgXGdA(A_1, A_2, A_3, A_4);
			}

			// Token: 0x06001295 RID: 4757
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetCSERIPPort")]
			private static extern bool OCCZZDLZEYMBDwEtagCgHRxZhPIGb(IntPtr, ref uint, ref char);

			// Token: 0x06001296 RID: 4758 RVA: 0x0000BC9F File Offset: 0x00009E9F
			public override bool DXzclxfsUnujomQqXqtaSvltlfAPA(IntPtr A_1, ref uint A_2, ref char A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.OCCZZDLZEYMBDwEtagCgHRxZhPIGb(A_1, ref A_2, ref A_3);
			}

			// Token: 0x06001297 RID: 4759
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetCurrentBatteryPower")]
			private static extern byte RozSXHSJRreusukgiARngvFsuCTt(IntPtr);

			// Token: 0x06001298 RID: 4760 RVA: 0x0000BCA9 File Offset: 0x00009EA9
			public override byte mfgBcWJPIgbnPmrcXAoBLDWifrxuA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.RozSXHSJRreusukgiARngvFsuCTt(A_1);
			}

			// Token: 0x06001299 RID: 4761
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetAppID")]
			private static extern uint rAoHsrCVvqzGpNyjiWFcwAvdZzxj(IntPtr);

			// Token: 0x0600129A RID: 4762 RVA: 0x0000BCB1 File Offset: 0x00009EB1
			public override uint qLmwQqYPTMDRYnVINVIrTRdjbeYR(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.rAoHsrCVvqzGpNyjiWFcwAvdZzxj(A_1);
			}

			// Token: 0x0600129B RID: 4763
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_SetOverlayNotificationPosition")]
			private static extern void eDmUJukJqmTIGDgArQEyUerKbmDh(IntPtr, uint);

			// Token: 0x0600129C RID: 4764 RVA: 0x0000BCB9 File Offset: 0x00009EB9
			public override void gbHWttwihmykmBORMviaJSmJNAhA(IntPtr A_1, uint A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.eDmUJukJqmTIGDgArQEyUerKbmDh(A_1, A_2);
			}

			// Token: 0x0600129D RID: 4765
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_IsAPICallCompleted")]
			private static extern bool gpzRTVsDsUKunUArFyYKExsjUiaq(IntPtr, ulong, ref bool);

			// Token: 0x0600129E RID: 4766 RVA: 0x0000BCC2 File Offset: 0x00009EC2
			public override bool YWTGzKOYsuzyUPBGWWNOyfkPxUNH(IntPtr A_1, ulong A_2, ref bool A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.gpzRTVsDsUKunUArFyYKExsjUiaq(A_1, A_2, ref A_3);
			}

			// Token: 0x0600129F RID: 4767
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetAPICallFailureReason")]
			private static extern int queSDbbyExnveUrirUbyDHFGNgcs(IntPtr, ulong);

			// Token: 0x060012A0 RID: 4768 RVA: 0x0000BCCC File Offset: 0x00009ECC
			public override int GOFgQiaxFARxMebtyLaMXnJLjfeF(IntPtr A_1, ulong A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.queSDbbyExnveUrirUbyDHFGNgcs(A_1, A_2);
			}

			// Token: 0x060012A1 RID: 4769
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetAPICallResult")]
			private static extern bool uxOaJApAicMUXzBlWHUcSoFwkAiG(IntPtr, ulong, IntPtr, int, int, ref bool);

			// Token: 0x060012A2 RID: 4770 RVA: 0x0000BCD5 File Offset: 0x00009ED5
			public override bool ObUePYhJwQYriIoFoyEDQBCSCsbSA(IntPtr A_1, ulong A_2, IntPtr A_3, int A_4, int A_5, ref bool A_6)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.uxOaJApAicMUXzBlWHUcSoFwkAiG(A_1, A_2, A_3, A_4, A_5, ref A_6);
			}

			// Token: 0x060012A3 RID: 4771
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetIPCCallCount")]
			private static extern uint CswRRVJTAEprTaGHvLKGsiGCGtFk(IntPtr);

			// Token: 0x060012A4 RID: 4772 RVA: 0x0000BCE5 File Offset: 0x00009EE5
			public override uint DvicblCkkwozOrLeIdIcRlFQoZKGb(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.CswRRVJTAEprTaGHvLKGsiGCGtFk(A_1);
			}

			// Token: 0x060012A5 RID: 4773
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_SetWarningMessageHook")]
			private static extern void FPnHrJjppIpvRAOsdFkyvRdFGnlBA(IntPtr, IntPtr);

			// Token: 0x060012A6 RID: 4774 RVA: 0x0000BCED File Offset: 0x00009EED
			public override void NZxpZuEYWotbWZdHSNasiEXCTwFM(IntPtr A_1, IntPtr A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.FPnHrJjppIpvRAOsdFkyvRdFGnlBA(A_1, A_2);
			}

			// Token: 0x060012A7 RID: 4775
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_IsOverlayEnabled")]
			private static extern bool DmfJvYbLpbNXdEtQRomuAJnyvTAt(IntPtr);

			// Token: 0x060012A8 RID: 4776 RVA: 0x0000BCF6 File Offset: 0x00009EF6
			public override bool LLFWkEBcgxkFeobhcQMXOsHHnzqI(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.DmfJvYbLpbNXdEtQRomuAJnyvTAt(A_1);
			}

			// Token: 0x060012A9 RID: 4777
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_BOverlayNeedsPresent")]
			private static extern bool YjTzryljUVFBsaNaiOAwcFeGQQowA(IntPtr);

			// Token: 0x060012AA RID: 4778 RVA: 0x0000BCFE File Offset: 0x00009EFE
			public override bool ZgIzPxwiiNboIaKaHkaphCqmYGIX(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.YjTzryljUVFBsaNaiOAwcFeGQQowA(A_1);
			}

			// Token: 0x060012AB RID: 4779
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_CheckFileSignature")]
			private static extern ulong QPwydaGpzauIPIlgTJIIEyCorwbs(IntPtr, string);

			// Token: 0x060012AC RID: 4780 RVA: 0x0000BD06 File Offset: 0x00009F06
			public override ulong nKHLwqQedbxAwtXGCcpdxpKxHBwk(IntPtr A_1, string A_2)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.QPwydaGpzauIPIlgTJIIEyCorwbs(A_1, A_2);
			}

			// Token: 0x060012AD RID: 4781
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_ShowGamepadTextInput")]
			private static extern bool skvUmHeNghwVEWqYBoqwQimMtfpr(IntPtr, int, int, string, uint, string);

			// Token: 0x060012AE RID: 4782 RVA: 0x0000BD0F File Offset: 0x00009F0F
			public override bool lXPtNOUxRtIMXKbUoDPrziHIMxvV(IntPtr A_1, int A_2, int A_3, string A_4, uint A_5, string A_6)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.skvUmHeNghwVEWqYBoqwQimMtfpr(A_1, A_2, A_3, A_4, A_5, A_6);
			}

			// Token: 0x060012AF RID: 4783
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetEnteredGamepadTextLength")]
			private static extern uint zqeEWYAmrJlPlGNQtFrsxwAvXDFQA(IntPtr);

			// Token: 0x060012B0 RID: 4784 RVA: 0x0000BD1F File Offset: 0x00009F1F
			public override uint vdWVgJDmbdDCfnHdfDMQfZvvhKdiA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.zqeEWYAmrJlPlGNQtFrsxwAvXDFQA(A_1);
			}

			// Token: 0x060012B1 RID: 4785
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetEnteredGamepadTextInput")]
			private static extern bool rztvRoAafRTBaqlrDiMuQcDzgRPg(IntPtr, string, uint);

			// Token: 0x060012B2 RID: 4786 RVA: 0x0000BD27 File Offset: 0x00009F27
			public override bool AfGOznPkNycGKJcesrbAwsNUCzRI(IntPtr A_1, string A_2, uint A_3)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.rztvRoAafRTBaqlrDiMuQcDzgRPg(A_1, A_2, A_3);
			}

			// Token: 0x060012B3 RID: 4787
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_GetSteamUILanguage")]
			private static extern IntPtr nbORGhsZsYcGtBnsciMtEULQOsFF(IntPtr);

			// Token: 0x060012B4 RID: 4788 RVA: 0x0000BD31 File Offset: 0x00009F31
			public override IntPtr NymZgknMByIYgEBRtUbxnPxlGwqUA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.nbORGhsZsYcGtBnsciMtEULQOsFF(A_1);
			}

			// Token: 0x060012B5 RID: 4789
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_IsSteamRunningInVR")]
			private static extern bool jFBGxfTPOMxkBrhJNqMGQfnnCJZv(IntPtr);

			// Token: 0x060012B6 RID: 4790 RVA: 0x0000BD39 File Offset: 0x00009F39
			public override bool tmZqQxmaCVqflQVfDGNFYMnewkQP(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.jFBGxfTPOMxkBrhJNqMGQfnnCJZv(A_1);
			}

			// Token: 0x060012B7 RID: 4791
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_SetOverlayNotificationInset")]
			private static extern void WRLzKmpelmTyrGwIHELqanMQYUFj(IntPtr, int, int);

			// Token: 0x060012B8 RID: 4792 RVA: 0x0000BD41 File Offset: 0x00009F41
			public override void xhEFsfigwETrqvIonYYswZQEKBPR(IntPtr A_1, int A_2, int A_3)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.WRLzKmpelmTyrGwIHELqanMQYUFj(A_1, A_2, A_3);
			}

			// Token: 0x060012B9 RID: 4793
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_IsSteamInBigPictureMode")]
			private static extern bool ZJVfQOjKBSRrqdrdNgfrdQnBEHsdA(IntPtr);

			// Token: 0x060012BA RID: 4794 RVA: 0x0000BD4B File Offset: 0x00009F4B
			public override bool hRTCVrTextTVzsLWTcbhglVaqlTjA(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.ZJVfQOjKBSRrqdrdNgfrdQnBEHsdA(A_1);
			}

			// Token: 0x060012BB RID: 4795
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_StartVRDashboard")]
			private static extern void EfwjlaCopFAsQZzWhsxebOIIgnOL(IntPtr);

			// Token: 0x060012BC RID: 4796 RVA: 0x0000BD53 File Offset: 0x00009F53
			public override void PiiXDcihsVdHdhNYBGuvYaOewwqi(IntPtr A_1)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.EfwjlaCopFAsQZzWhsxebOIIgnOL(A_1);
			}

			// Token: 0x060012BD RID: 4797
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled")]
			private static extern bool rACZbrkTKVVBLUNFwZAvUpymhEUm(IntPtr);

			// Token: 0x060012BE RID: 4798 RVA: 0x0000BD5B File Offset: 0x00009F5B
			public override bool oLNnrHYUmlLgKaOzFVKXwWACKIAl(IntPtr A_1)
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.rACZbrkTKVVBLUNFwZAvUpymhEUm(A_1);
			}

			// Token: 0x060012BF RID: 4799
			[DllImport("steam_api64", EntryPoint = "SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled")]
			private static extern void PbwNQxcUOrcfTWdqscoJYlzrbUSW(IntPtr, bool);

			// Token: 0x060012C0 RID: 4800 RVA: 0x0000BD63 File Offset: 0x00009F63
			public override void JhDLNoYAxMsiHkwIxiJVddRIveFw(IntPtr A_1, bool A_2)
			{
				aKJZbBDcViMOHnaEFMqVhUKONuwX.EfTSZyeJjdLWKutMbjbZlKNUhpcDA.YRQrZCyCocdpcIAuETdoaKNNBckk.PbwNQxcUOrcfTWdqscoJYlzrbUSW(A_1, A_2);
			}
		}
	}

	// Token: 0x02000277 RID: 631
	private class sFwJdyVvIkAAtPTAsGawoZEZKqob
	{
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x0000BD6C File Offset: 0x00009F6C
		public static hWLcYNmOCEXZgRPauaLoVzzAKljF JMqbQrCwzjhyRXwqQPbkhQpUEIzl
		{
			get
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.crsApQYyeXBBAoeJIrUfbKtQAgpD;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0000BD73 File Offset: 0x00009F73
		public static wOnmKqNhTdOABcUzlKeDRbpqEGeHA WDisjeQkePHtSAWHIQSNQrWGMgwf
		{
			get
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.wySmQSwuYVcxvdhUxcETqDoWBXEn;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x0000BD7A File Offset: 0x00009F7A
		public static LajbLlpjaPuNkqRmOjjKrgSYBhVq ZXWAhJKDFhopuLDYYCWCHOratGfR
		{
			get
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.DpIRQHIuUhHSUGmDXcsLcYrkfOQFA;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0000BD81 File Offset: 0x00009F81
		public static nfyGiLyfjFfHTPngVCMRKQNqXiOt xbQFubdsJPhRFxAkppiLjGOGuWDib
		{
			get
			{
				return aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.cikrXVkHzgrmAqAvSmVvClWIHFIW;
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0000BD88 File Offset: 0x00009F88
		private static void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.crsApQYyeXBBAoeJIrUfbKtQAgpD = null;
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.wySmQSwuYVcxvdhUxcETqDoWBXEn = null;
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.DpIRQHIuUhHSUGmDXcsLcYrkfOQFA = null;
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.cikrXVkHzgrmAqAvSmVvClWIHFIW = null;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00037D58 File Offset: 0x00035F58
		public static bool fkuIWKGgkyrjekkPugKpqpLgnGCB()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
			uint num = aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.FYHEkOxEyOACcschFtnjILxBRxck();
			if (num == 0U)
			{
				return false;
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.ItPrXunTXnmkUhRTRDpeatTgetYF = new aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC(num);
			IntPtr intPtr = aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.qsoaKViaVAiyArJrztIRQxeDXJzoA();
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.crsApQYyeXBBAoeJIrUfbKtQAgpD = new aKJZbBDcViMOHnaEFMqVhUKONuwX.teQNihZNcyItVpwJnZGQDWbIALNl(intPtr);
			uint num2 = aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ZwVZkTAGxoPfZVkYnbZzsOmAUaDt();
			if (num2 == 0U)
			{
				return false;
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.wySmQSwuYVcxvdhUxcETqDoWBXEn = new aKJZbBDcViMOHnaEFMqVhUKONuwX.zdlQccnTsTjjWChrIjJjnEIOueiR(new IntPtr((int)num2));
			IntPtr intPtr2 = aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.SoZfWGDyXVBVoqRTexSGMnJCkdmW(aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.crsApQYyeXBBAoeJIrUfbKtQAgpD.ZxUixBKVbMoKSNNisopjPHMydaDQ(), aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC.xrwoEjppaivTnqxFdfIxzJHtMAlx(aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.ItPrXunTXnmkUhRTRDpeatTgetYF), "SteamUtils009");
			if (intPtr2 == IntPtr.Zero)
			{
				return false;
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.DpIRQHIuUhHSUGmDXcsLcYrkfOQFA = new aKJZbBDcViMOHnaEFMqVhUKONuwX.JfRWuBNVMOsuWFeykpPKmExRMdyf(intPtr2);
			IntPtr intPtr3 = aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.fkwWFkWRMcNAMOkdJnjOtBVagTijA(aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.crsApQYyeXBBAoeJIrUfbKtQAgpD.ZxUixBKVbMoKSNNisopjPHMydaDQ(), (uint)(int)aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.wySmQSwuYVcxvdhUxcETqDoWBXEn.ZxUixBKVbMoKSNNisopjPHMydaDQ(), aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC.xrwoEjppaivTnqxFdfIxzJHtMAlx(aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.ItPrXunTXnmkUhRTRDpeatTgetYF), "SteamController006");
			if (intPtr3 == IntPtr.Zero)
			{
				return false;
			}
			aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.cikrXVkHzgrmAqAvSmVvClWIHFIW = new aKJZbBDcViMOHnaEFMqVhUKONuwX.OjnAgcoLnDXwxvkyjbACvQPUtcgw(intPtr3);
			return true;
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0000BDA2 File Offset: 0x00009FA2
		public static void HslZCTgNtqjicXLMTlVkBglIOhMn()
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.YHxdrFnBniXUFMiMaolWmqyxTeWS();
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0000BDAE File Offset: 0x00009FAE
		public static void aCGgZeZjRSHGlrsKahceHpbLMUSP(IntPtr A_0, int A_1)
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.wTQVHUpLvhLvapbFzUzfuOHqpZJn(A_0, A_1);
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0000BDBC File Offset: 0x00009FBC
		public static void JoUpqlkIqXASUEXnEqTWkMcISYKxA(IntPtr A_0)
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.aevKuoimIlKiPWfNytsMXHuPewMU(A_0);
		}

		// Token: 0x04002B5B RID: 11099
		public const int oBbHbptrcjmcjOJntpVdvGcHfjBY = 100;

		// Token: 0x04002B5C RID: 11100
		public const int kwNuHJimjodaiWkOxBwPgCQEfIVSA = 200;

		// Token: 0x04002B5D RID: 11101
		public const int pCigdCrHVCEzYCyJuMvIznDeOcwf = 300;

		// Token: 0x04002B5E RID: 11102
		public const int tnMTmUAqsYeNPLSHCZvgjefxzObt = 400;

		// Token: 0x04002B5F RID: 11103
		public const int SjbJxpBJTuBuzNHLrjenLPRJbIgo = 500;

		// Token: 0x04002B60 RID: 11104
		public const int ZJZdsXIrLdfzdXgRsrwRZlLXAHDK = 600;

		// Token: 0x04002B61 RID: 11105
		public const int ptLfZlhRIAjcVfIpeszjJKsaGuQZB = 700;

		// Token: 0x04002B62 RID: 11106
		public const int bGpmqRSeywOEvwnYQuDrReANGYBHA = 800;

		// Token: 0x04002B63 RID: 11107
		public const int eKKgiBUgfPUBuMMVhNnxgLCDJgNy = 900;

		// Token: 0x04002B64 RID: 11108
		public const int BtdYEQEFPwHlQtUEeFMwohhyORQD = 1000;

		// Token: 0x04002B65 RID: 11109
		public const int kfDbHOHDGtOpfdvBdhRprbdKepzvb = 1100;

		// Token: 0x04002B66 RID: 11110
		public const int TEzakLRspcLlWuprYAkqOjlSQxLM = 1200;

		// Token: 0x04002B67 RID: 11111
		public const int XhkaNwxseWSVDEkMtVjsflCLRHFQ = 1300;

		// Token: 0x04002B68 RID: 11112
		public const int KTgYWgepGhyCiCGooicxqreIjnsP = 1400;

		// Token: 0x04002B69 RID: 11113
		public const int mJEonltempKRWWBFObGeWDXrbcEFA = 1500;

		// Token: 0x04002B6A RID: 11114
		public const int gNShycnrytTfLJquqVykMpYzkpWb = 1600;

		// Token: 0x04002B6B RID: 11115
		public const int wHuCOHfyUhMhVOvzFujIqEfdKRZuA = 1700;

		// Token: 0x04002B6C RID: 11116
		public const int fjwAvAgckdnqSlAjOgpgpetlSTEfA = 1800;

		// Token: 0x04002B6D RID: 11117
		public const int PFDDEwBJAlCRrhcLAYbmLDItfrTo = 1900;

		// Token: 0x04002B6E RID: 11118
		public const int ADonPIXyCvbirWueyFTyZQGdvVEE = 2000;

		// Token: 0x04002B6F RID: 11119
		public const int rTBtLQMfgaOdzftOcPtwXDDBFhDgA = 2100;

		// Token: 0x04002B70 RID: 11120
		public const int JnxVQtQNYKNMVdRHvDMnoPweVSIj = 2200;

		// Token: 0x04002B71 RID: 11121
		public const int TIgGFifUXfXpouxKyCmVBdEeOSlS = 2300;

		// Token: 0x04002B72 RID: 11122
		public const int VFIFopMboODeRqEOxuibHsMeYsAl = 2400;

		// Token: 0x04002B73 RID: 11123
		public const int AFTKfETDMePPPyYRisbuavfFfLMo = 2500;

		// Token: 0x04002B74 RID: 11124
		public const int ThsTIVCXRPptxGKAfarXaURmaWEZA = 2600;

		// Token: 0x04002B75 RID: 11125
		public const int mwsbSEzUYSchzOxYicstGUiycLtib = 2700;

		// Token: 0x04002B76 RID: 11126
		public const int bNttsWSHyvPsCMenpcvxOAhBNQYv = 2800;

		// Token: 0x04002B77 RID: 11127
		public const int IxDlaQDkENeWeTwwMXODqfqwvwne = 2900;

		// Token: 0x04002B78 RID: 11128
		public const int pCQwqxDrpgiPJzliyjAUatCbwMMGA = 3000;

		// Token: 0x04002B79 RID: 11129
		public const int mcyLWVJYbSFezcvCLETwIajfZgjQ = 3100;

		// Token: 0x04002B7A RID: 11130
		public const int muWUcIRYdbmeGUMDMTuOprKUrwbC = 3200;

		// Token: 0x04002B7B RID: 11131
		public const int mAVsaGdwaxOULrxPFtmVLiHSCtsm = 3300;

		// Token: 0x04002B7C RID: 11132
		public const int UAamHdmTarPAXvEwWCzMFJZRczoo = 3400;

		// Token: 0x04002B7D RID: 11133
		public const int dOjznthEyCZfkwIvGYPEalSNtifn = 3500;

		// Token: 0x04002B7E RID: 11134
		public const int YoYHDoVCJFBzYWfcQfVEPwOnHMVr = 3600;

		// Token: 0x04002B7F RID: 11135
		public const int WeGlfCWfKTIfHFZLHbcnBcUCnJejB = 3700;

		// Token: 0x04002B80 RID: 11136
		public const int RddvuXPfcCePivRPDEZYJcASGydj = 3800;

		// Token: 0x04002B81 RID: 11137
		public const int fnWtFBhhfKfWFLSCTIaYhqCBgxDUA = 3900;

		// Token: 0x04002B82 RID: 11138
		public const int phVHRFOBifAmgTYFyFWYwHcoMIJk = 4000;

		// Token: 0x04002B83 RID: 11139
		public const int jbbgXTuAylCUiPfIIEMaYLTNpXkl = 4100;

		// Token: 0x04002B84 RID: 11140
		public const int xXbEcfGANCbNPLMPAbRIBkmvCnPrA = 4200;

		// Token: 0x04002B85 RID: 11141
		public const int pZNugSKpFFKviCdgxDfMpLcSIXIf = 4300;

		// Token: 0x04002B86 RID: 11142
		public const int vkiecvgqBVpxqZrNfZeHOorKIkvdA = 4400;

		// Token: 0x04002B87 RID: 11143
		public const int yRVNNnZYFnSDRDdsqwjyFTYSfoSd = 4500;

		// Token: 0x04002B88 RID: 11144
		public const int kfWDVjOPAsjimjAyxEMlBJZeySKCc = 4600;

		// Token: 0x04002B89 RID: 11145
		public const int ifrwzLwktzByPajjikrQEejoGAdG = 4700;

		// Token: 0x04002B8A RID: 11146
		public const int dFEiqekYUTclclQzxDDtZwzYcxnd = 4800;

		// Token: 0x04002B8B RID: 11147
		public const int zQGNqwVPpFNCrwsfIAJozrZgUGEx = 4900;

		// Token: 0x04002B8C RID: 11148
		public const int GutGYkgTIPMiBHLJafAHQPkiwcMG = 5000;

		// Token: 0x04002B8D RID: 11149
		public const int KCZluHEtctBzQaGHxcmarLTldPLD = 5100;

		// Token: 0x04002B8E RID: 11150
		public const int TJjSSiuMDgpNbfGFznfAVAoOZnuI = 128;

		// Token: 0x04002B8F RID: 11151
		public const int vKCrbFqHCwKHhvzMmqXnZsgTbpDb = 32;

		// Token: 0x04002B90 RID: 11152
		public const int sTkbSvvlDulMrnHRyUmJQqVzGRmCA = 20;

		// Token: 0x04002B91 RID: 11153
		public const int emlQhGHoSyaQtePZmYeexPiJfrDAb = 64;

		// Token: 0x04002B92 RID: 11154
		public const int MhYafEGOJNQKteDPpeHFxINLmeBVA = 256;

		// Token: 0x04002B93 RID: 11155
		public const int YLcnHMwIafzcIDVMqkZbxLBDiJLL = 128;

		// Token: 0x04002B94 RID: 11156
		public const int bFIQTYdKBoBJWzaqZoDZHiNKEymH = 128;

		// Token: 0x04002B95 RID: 11157
		public const int dhKaBGWPNiHUROKDlIuiseJnqRes = 64;

		// Token: 0x04002B96 RID: 11158
		public const ulong ELQINOZxiXyvATEIyxcwfLkzXiGL = 18446744073709551615UL;

		// Token: 0x04002B97 RID: 11159
		public const int pIEatusvnyplMQAhYhWUfHKSArLKA = -1;

		// Token: 0x04002B98 RID: 11160
		private static aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC ItPrXunTXnmkUhRTRDpeatTgetYF;

		// Token: 0x04002B99 RID: 11161
		private static hWLcYNmOCEXZgRPauaLoVzzAKljF crsApQYyeXBBAoeJIrUfbKtQAgpD;

		// Token: 0x04002B9A RID: 11162
		private static wOnmKqNhTdOABcUzlKeDRbpqEGeHA wySmQSwuYVcxvdhUxcETqDoWBXEn;

		// Token: 0x04002B9B RID: 11163
		private static LajbLlpjaPuNkqRmOjjKrgSYBhVq DpIRQHIuUhHSUGmDXcsLcYrkfOQFA;

		// Token: 0x04002B9C RID: 11164
		private static nfyGiLyfjFfHTPngVCMRKQNqXiOt cikrXVkHzgrmAqAvSmVvClWIHFIW;
	}

	// Token: 0x02000278 RID: 632
	private class teQNihZNcyItVpwJnZGQDWbIALNl : hWLcYNmOCEXZgRPauaLoVzzAKljF
	{
		// Token: 0x060012CC RID: 4812 RVA: 0x0000BDC9 File Offset: 0x00009FC9
		public teQNihZNcyItVpwJnZGQDWbIALNl(IntPtr A_1)
		{
			this.ySxNUXkmASxVdBbQZUZJEZhJeuvL = A_1;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		public override IntPtr ZxUixBKVbMoKSNNisopjPHMydaDQ()
		{
			return this.ySxNUXkmASxVdBbQZUZJEZhJeuvL;
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		private void QCKWpQnALIfIzodOUNtJiQisdISl()
		{
			if (this.ySxNUXkmASxVdBbQZUZJEZhJeuvL == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0000BDFF File Offset: 0x00009FFF
		public override uint YQpmikNNqlvHnCVJcHGxRYbZlUJo()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.iLMnYhYAJvGEwJDCuzZvJroxZjBUA(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0000BE17 File Offset: 0x0000A017
		public override bool oGuNgGwjROmcDWBXxgjDWmyMfScGA(uint A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.FOjlwliCeouwWqdKYasnkLpeqOZv(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, A_1);
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0000BE30 File Offset: 0x0000A030
		public override uint UpbfmeOcXgKKnmynVIXtcDcsMKPs(uint A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.SGxQkuSfVCAcDDghJyBJNyKCCZBFb(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, A_1);
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0000BE49 File Offset: 0x0000A049
		public override uint lqiBQOzVavYWrPOEoHVqkiInKrYW(ref uint A_1, uint A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_1 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.CQzRetkDEAEwxHvFLErXuSfbtWiBA(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, ref A_1, A_2);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0000BE66 File Offset: 0x0000A066
		public override void pnXOqfZWHXtXAcAwGPpCgJxzXkkO(uint A_1, uint A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.imIoxsuTFAzaqIwsBgnVdwMSJmtD(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, A_1, A_2);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0000BE80 File Offset: 0x0000A080
		public override wOnmKqNhTdOABcUzlKeDRbpqEGeHA AoiClMrvTfSLJHwBmETEqIBeXIIm(uint A_1, uint A_2, string A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return new aKJZbBDcViMOHnaEFMqVhUKONuwX.zdlQccnTsTjjWChrIjJjnEIOueiR(aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.MRTpvcpeNAeuAvhislpSHqiAagvr(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, A_1, A_2, A_3));
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		public override LajbLlpjaPuNkqRmOjjKrgSYBhVq kSMdURgpaaozvWLLCziXbldrwamD(uint A_1, string A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return new aKJZbBDcViMOHnaEFMqVhUKONuwX.JfRWuBNVMOsuWFeykpPKmExRMdyf(aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.SoZfWGDyXVBVoqRTexSGMnJCkdmW(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, A_1, A_2));
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0000BEBF File Offset: 0x0000A0BF
		public override nfyGiLyfjFfHTPngVCMRKQNqXiOt dEZRIItnWrpkLGJwVVVDoAigwstE(uint A_1, uint A_2, string A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return new aKJZbBDcViMOHnaEFMqVhUKONuwX.OjnAgcoLnDXwxvkyjbACvQPUtcgw(aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.fkwWFkWRMcNAMOkdJnjOtBVagTijA(this.ySxNUXkmASxVdBbQZUZJEZhJeuvL, A_1, A_2, A_3));
		}

		// Token: 0x04002B9D RID: 11165
		private IntPtr ySxNUXkmASxVdBbQZUZJEZhJeuvL;
	}

	// Token: 0x02000279 RID: 633
	private class zdlQccnTsTjjWChrIjJjnEIOueiR : wOnmKqNhTdOABcUzlKeDRbpqEGeHA
	{
		// Token: 0x060012D7 RID: 4823 RVA: 0x0000BEDF File Offset: 0x0000A0DF
		public zdlQccnTsTjjWChrIjJjnEIOueiR(IntPtr A_1)
		{
			this.VQIgFOissTHRuqEglhNZwNpAuzCiA = A_1;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0000BEEE File Offset: 0x0000A0EE
		public override IntPtr ZxUixBKVbMoKSNNisopjPHMydaDQ()
		{
			return this.VQIgFOissTHRuqEglhNZwNpAuzCiA;
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0000BEF6 File Offset: 0x0000A0F6
		private void QCKWpQnALIfIzodOUNtJiQisdISl()
		{
			if (this.VQIgFOissTHRuqEglhNZwNpAuzCiA == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0000BF15 File Offset: 0x0000A115
		public override uint kgjDeAyoAJdTSfRTLwqKHLIUcGrsA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.LnLHAWpavDuATFOMEEgXmOGCnhkh(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0000BF2D File Offset: 0x0000A12D
		public override bool JWgkHWoJIgRGONEhCslzUcWOveqb()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.pUPuDPqDRJXnwYfuTNYKFXrXsplS(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0000BF45 File Offset: 0x0000A145
		public override ulong KbVFCzuaNYFsklytmNqzjBcCgIKV()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ygtfiQJIwadJpbkmQHPsGUMXGvit(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0000BF5D File Offset: 0x0000A15D
		public override int OwUdOzcRxHvNXAvTqjsNUqsPnhWQA(IntPtr A_1, int A_2, ulong A_3, uint A_4, char A_5, bool A_6)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.QWJUgpEajfxcCfcGLIzuTcQYEgde(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, A_3, A_4, A_5, A_6);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0000BF7E File Offset: 0x0000A17E
		public override void XfhQvEJsxLwAxtWqyADuAJZLkJAP(uint A_1, char A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.CBfTEWvyhqlhabHAvuiwIRmUcTmM(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x0000BF98 File Offset: 0x0000A198
		public override void CDLJMiFdKodZFiaXpHheoROdaEdFA(ulong A_1, int A_2, string A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.CXUcALRvMlwWXXSyOlBmIGfQFGUZ(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, A_3);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0000BFB3 File Offset: 0x0000A1B3
		public override bool PjhfHbOLjBRaIfWRQFeusLzPfRWn(string A_1, int A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.BfGSQApihWPjbUAmcwsyewoKitHC(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0000BFCD File Offset: 0x0000A1CD
		public override void mpepReydwsXamVTmwXcCgvHcRFZD()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.VenmLxCApjKgImYoXpCcnLUvFgVu(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0000BFE5 File Offset: 0x0000A1E5
		public override void psMhJQRWkiaHieNJpPMWLfBgmGRr()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.FFvSvaIliIavwOuJdHwTfNvmFiBmA(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0000BFFD File Offset: 0x0000A1FD
		public override uint PargvXcxTISzDymAduNRiPPxCaBAA(ref uint A_1, ref uint A_2, uint A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_1 = 0U;
			A_2 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.fSEzuYUoqjFYMpoHgNapnuhDADOS(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, ref A_1, ref A_2, A_3);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00037E5C File Offset: 0x0003605C
		public override uint IEnmVutvwlNUWboYWbBHHXoXbgmYA(bool A_1, IntPtr A_2, uint A_3, ref uint A_4, bool A_5, IntPtr A_6, uint A_7, ref uint A_8, uint A_9)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_4 = 0U;
			A_8 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.dsxYGQgbKkYocJhjoaDQjAEIiEpHb(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, A_3, ref A_4, A_5, A_6, A_7, ref A_8, A_9);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0000C01E File Offset: 0x0000A21E
		public override uint bsxEirHUNNaNgArkCxFoaNQBcZenc(IntPtr A_1, uint A_2, IntPtr A_3, uint A_4, ref uint A_5, uint A_6)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_5 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.cPpgeKHXTikVlnlZeoIktuGEysaAA(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, A_3, A_4, ref A_5, A_6);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0000C043 File Offset: 0x0000A243
		public override uint cvMnhGKDiXYYkswJUVoVaYzpAscg()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.tUiXCJEmTEKsAtdLPVKUoiAYLyWH(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0000C05B File Offset: 0x0000A25B
		public override uint ypaBgAfGBphEoXnGlNDLMBeADgKC(IntPtr A_1, int A_2, ref uint A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_3 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ulYOrkWVEccVuXtxnLqDdJBnmxH(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, ref A_3);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0000C079 File Offset: 0x0000A279
		public override uint mCPVyFyQTpCsDZooSnCTFYtvNzVQ(IntPtr A_1, int A_2, ulong A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.uLxGTGKdcrXvciiKbTKBIKkeVhqJ(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, A_3);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0000C094 File Offset: 0x0000A294
		public override void SGbRjNhhUsfmYHPEKWsViaWScMQg(ulong A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.qncbiHVOymdLWbpEHdRKDdEKNEdO(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1);
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0000C0AD File Offset: 0x0000A2AD
		public override void HMbItFWzyCtbvgqfQdFAcstPeKyK(uint A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.gukYqnwaXcUETPnelgZCsWnqdTUi(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0000C0C6 File Offset: 0x0000A2C6
		public override uint UYHjGtQAUxoYOcncPmfhxHWhCEcb(ulong A_1, uint A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.riZeyCRZARirrzolOsfiaQzzAokaA(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2);
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		public override bool WpJbDsDJwVSJKCAGtNRoktqQOiWhb()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.tFHnHRSorSKfIBrMBefpwJoZFMGD(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public override void pIZURljpkstqsKjFvZEzgBuXFVeFA(ulong A_1, uint A_2, char A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.AyuFBuaLSDFeDfWmBBFuiQszWbbE(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, A_3);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0000C113 File Offset: 0x0000A313
		public override ulong OHgoiEZCuvDnPJTrxpptPNLkndDv(IntPtr A_1, int A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.QgcKIITDhnLZJXoyqnHgEOnDuGuG(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0000C12D File Offset: 0x0000A32D
		public override bool sIYdOhaiPQxhQPFwmuwfrbuPlWj(IntPtr A_1, int A_2, ref uint A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_3 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ccTIWfecuXSWUPXKHewzpIGtLBHxA(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2, ref A_3);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0000C14B File Offset: 0x0000A34B
		public override int FwawLlqbBZbJAklkQpqMeRYemJBAA(int A_1, bool A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.dYTdnvliRYdblyyGdxjliHKuiHNC(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1, A_2);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0000C165 File Offset: 0x0000A365
		public override int rMWTERHaqnipUAhGaAePhAoozzFh()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.BvFVlGsYZNcNbvPfYRngXejYwnhA(this.VQIgFOissTHRuqEglhNZwNpAuzCiA);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0000C17D File Offset: 0x0000A37D
		public override ulong WsMmtXWbcaEtZAIowWKyYYnIVDYy(string A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.cJvUhgHiTbtSbFLTmXfYKxxPDuOW(this.VQIgFOissTHRuqEglhNZwNpAuzCiA, A_1);
		}

		// Token: 0x04002B9E RID: 11166
		private IntPtr VQIgFOissTHRuqEglhNZwNpAuzCiA;
	}

	// Token: 0x0200027A RID: 634
	private class OjnAgcoLnDXwxvkyjbACvQPUtcgw : nfyGiLyfjFfHTPngVCMRKQNqXiOt
	{
		// Token: 0x060012F3 RID: 4851 RVA: 0x0000C196 File Offset: 0x0000A396
		public OjnAgcoLnDXwxvkyjbACvQPUtcgw(IntPtr A_1)
		{
			this.KAspZiRRnOOtmiAhIysExPOyIuOv = A_1;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0000C1A5 File Offset: 0x0000A3A5
		public override IntPtr ZxUixBKVbMoKSNNisopjPHMydaDQ()
		{
			return this.KAspZiRRnOOtmiAhIysExPOyIuOv;
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0000C1AD File Offset: 0x0000A3AD
		private void QCKWpQnALIfIzodOUNtJiQisdISl()
		{
			if (this.KAspZiRRnOOtmiAhIysExPOyIuOv == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0000C1CC File Offset: 0x0000A3CC
		public override bool fkuIWKGgkyrjekkPugKpqpLgnGCB()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.lREMlJnHJjhqTOrBpqArgWhfHjFg(this.KAspZiRRnOOtmiAhIysExPOyIuOv);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
		public override bool PwsdmStgxaOnhVjCAdjbjPHJkrny()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.hgZrootfPRznUWEAGBHcViOrdcRk(this.KAspZiRRnOOtmiAhIysExPOyIuOv);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0000C1FC File Offset: 0x0000A3FC
		public override void ICDZjGvWXkDremcHHAlkuqttdxDL()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.qXmQWilNvlTGXIfWcIOTyuJBacqx(this.KAspZiRRnOOtmiAhIysExPOyIuOv);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0000C215 File Offset: 0x0000A415
		public override int rULyEwPnACxSpbMuNErpIsHcyFxdA(ulong[] A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.iouZThGMwXYQrCTbfjkvwoaIBqjf(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0000C22E File Offset: 0x0000A42E
		public override int rULyEwPnACxSpbMuNErpIsHcyFxdA(IntPtr A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.iouZThGMwXYQrCTbfjkvwoaIBqjf(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0000C247 File Offset: 0x0000A447
		public override bool wiFptzZKonAlJjmxrmIkTwPTePM(ulong A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.iHNHzUETsanHMlDqqsMHclsbCyYx(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0000C260 File Offset: 0x0000A460
		public override ulong loekDSJeFCManmQwKAgBXXwOoNTd(string A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.kifVdkqdlFRFizQgOucwlwZZbGQx(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0000C279 File Offset: 0x0000A479
		public override void TsMSpaNkVYmqkJluxMxBGNOyiDEC(ulong A_1, ulong A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.rutoslhdBseuUbXCXVYdtVyOqXOUA(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0000C293 File Offset: 0x0000A493
		public override ulong yFUbMhECRDhueAZuafIcjigVbBspA(ulong A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.iOnvAAUHqMbedHIwcbENQHyCzZiN(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0000C2AC File Offset: 0x0000A4AC
		public override ulong adkneezaWyWwHHLEIGOxSMNHmUqB(string A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.BIVjjAskLxnUFdMxfWIWbkvkDbWH(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0000C2C5 File Offset: 0x0000A4C5
		public override PPgMDetHwTRWvDBIryVGLOZscnYx WSwfKDeNjRYUqNPfZCHUPFcJaMvd(ulong A_1, ulong A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.lYzHGRQLXvNHWyIYabLgAUIQVllEA(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0000C2DF File Offset: 0x0000A4DF
		public override int VOhnQstDiOuDCVSjDFZuFFgCdgBeb(ulong A_1, ulong A_2, ulong A_3, ref uint A_4)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_4 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.jHivUHLgPliRzEFETqebjCnYjNbl(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2, A_3, ref A_4);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x0000C300 File Offset: 0x0000A500
		public override int VOhnQstDiOuDCVSjDFZuFFgCdgBeb(ulong A_1, ulong A_2, ulong A_3, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] A_4)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.jHivUHLgPliRzEFETqebjCnYjNbl(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2, A_3, A_4);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x0000C31D File Offset: 0x0000A51D
		public override ulong paytdFaZcrnqZreLbbTVNEGngXVo(string A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.eyVrrLdbpOElnksRCckZvnZSRidJA(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0000C336 File Offset: 0x0000A536
		public override wIFHtfnqnmUTZyJRXHCZPpFEVNIB oRfkcBnhnuwtViFvOBOaLQZBGKzV(ulong A_1, ulong A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.YovpYmbbjPVdMXEhOQzmNtcCcRpJ(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2);
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x0000C350 File Offset: 0x0000A550
		public override int TJMuIOpQWlUedqvNKcKJeBYxaMkA(ulong A_1, ulong A_2, ulong A_3, ref uint A_4)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_4 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.EhfwxURStzkTgCKTmFbyKQRiLpzQ(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2, A_3, ref A_4);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0000C371 File Offset: 0x0000A571
		public override int TJMuIOpQWlUedqvNKcKJeBYxaMkA(ulong A_1, ulong A_2, ulong A_3, fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] A_4)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.EhfwxURStzkTgCKTmFbyKQRiLpzQ(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2, A_3, A_4);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0000C38E File Offset: 0x0000A58E
		public override void UEXHMQkmvyffWFFxLAQPSJPamfJiA(ulong A_1, ulong A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.tZMgDAenaHFQHjwqoZNVXHsjfujfA(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2);
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		public override void twifHDimCpAcyOyAPGGUydWvfIdBA(ulong A_1, uint A_2, ushort A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ggZLfUQBRGhWuthRVdxPuddLGiOHA(this.KAspZiRRnOOtmiAhIysExPOyIuOv, A_1, A_2, A_3);
		}

		// Token: 0x04002B9F RID: 11167
		private IntPtr KAspZiRRnOOtmiAhIysExPOyIuOv;
	}

	// Token: 0x0200027B RID: 635
	private class JfRWuBNVMOsuWFeykpPKmExRMdyf : LajbLlpjaPuNkqRmOjjKrgSYBhVq
	{
		// Token: 0x06001309 RID: 4873 RVA: 0x0000C3C3 File Offset: 0x0000A5C3
		public JfRWuBNVMOsuWFeykpPKmExRMdyf(IntPtr A_1)
		{
			this.MFePeKhRkTvNZLMCxlzcfzaUJZmU = A_1;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0000C3D2 File Offset: 0x0000A5D2
		public override IntPtr ZxUixBKVbMoKSNNisopjPHMydaDQ()
		{
			return this.MFePeKhRkTvNZLMCxlzcfzaUJZmU;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0000C3DA File Offset: 0x0000A5DA
		private void QCKWpQnALIfIzodOUNtJiQisdISl()
		{
			if (this.MFePeKhRkTvNZLMCxlzcfzaUJZmU == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x0000C3F9 File Offset: 0x0000A5F9
		public override uint sXNxQuhSRJfXkrEjgpHuytYNGwOc()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.SoNgPXarALbiPWbwLIenuRotpyBL(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x0000C411 File Offset: 0x0000A611
		public override uint PLfwkWqIgneJKJXkPhDVPjaeyLnqA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.WfVDetEqTdHLYRgauhncwUvTUOOU(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0000C429 File Offset: 0x0000A629
		public override int JafZECLGFlABpnOjqCeJjpwbwoQp()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.QOMNrFgrOuvXnbXuxCREwaMKCaejA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x0000C441 File Offset: 0x0000A641
		public override uint THfnSxRPKNWtydLscrIVzVkneEMX()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.OACcFNlouBbWIDpQFnnqKUdhQLzP(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0000C459 File Offset: 0x0000A659
		public override string PezhrNodIanwQFjgkFvhPbiScivIA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return Marshal.PtrToStringAnsi(aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.uJteMkHPAuzzbjhviPbiZARsNXdH(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU));
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0000C476 File Offset: 0x0000A676
		public override bool NOppxjMsZhfPWcLhUXCULsPbbFWr(int A_1, ref uint A_2, ref uint A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_2 = 0U;
			A_3 = 0U;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.czjbVAvdvmGqkHanywpNJDmBRmll(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, ref A_2, ref A_3);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0000C497 File Offset: 0x0000A697
		public override bool UIzeJfBQSXLvWCujACPGPNCplUoT(int A_1, IntPtr A_2, int A_3)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.UtvAgJZLgCydAAerDEQomHgOEyUHA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, A_2, A_3);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0000C4B2 File Offset: 0x0000A6B2
		public override bool iqJmvsxUimwnaOwmwIMTQxZjDguL(ref uint A_1, ref char A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_1 = 0U;
			A_2 = '\0';
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.DXzclxfsUnujomQqXqtaSvltlfAPA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, ref A_1, ref A_2);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0000C4D2 File Offset: 0x0000A6D2
		public override byte HnBGGcDxkeboyapkumSPxkTkklrRA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.mfgBcWJPIgbnPmrcXAoBLDWifrxuA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0000C4EA File Offset: 0x0000A6EA
		public override uint jyeZEcepnPPTZUhwPfHcJUwtWkPbA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.qLmwQqYPTMDRYnVINVIrTRdjbeYR(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0000C502 File Offset: 0x0000A702
		public override void ZcneJzvIETPSWFbuKYfQNdSHUeOP(uint A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.gbHWttwihmykmBORMviaJSmJNAhA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0000C51B File Offset: 0x0000A71B
		public override bool VvCZIjdeZJywrQRrOcpnLWNbUNaG(ulong A_1, ref bool A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_2 = false;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.YWTGzKOYsuzyUPBGWWNOyfkPxUNH(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, ref A_2);
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0000C538 File Offset: 0x0000A738
		public override int PLLPtBBWUAFeITXEdrpoYBAaOIgK(ulong A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.GOFgQiaxFARxMebtyLaMXnJLjfeF(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0000C551 File Offset: 0x0000A751
		public override bool HcGQaeKlGRtoNPNUeWXtaZezErzn(ulong A_1, IntPtr A_2, int A_3, int A_4, ref bool A_5)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			A_5 = false;
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ObUePYhJwQYriIoFoyEDQBCSCsbSA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, A_2, A_3, A_4, ref A_5);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0000C574 File Offset: 0x0000A774
		public override uint ZlHWPPETpcDahmwPUfnsuCIDUBfA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.DvicblCkkwozOrLeIdIcRlFQoZKGb(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0000C58C File Offset: 0x0000A78C
		public override void JQkGtzyMwEiOtcgvopdSXaekYoTI(IntPtr A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.NZxpZuEYWotbWZdHSNasiEXCTwFM(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1);
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0000C5A5 File Offset: 0x0000A7A5
		public override bool mlkYjMtYKlheyMnKVYOjzLsqhEGI()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.LLFWkEBcgxkFeobhcQMXOsHHnzqI(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0000C5BD File Offset: 0x0000A7BD
		public override bool isqfpkcrEZvbDHKhjZjUVDmDGOjZ()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.ZgIzPxwiiNboIaKaHkaphCqmYGIX(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0000C5D5 File Offset: 0x0000A7D5
		public override ulong xjFqEVVlcqOPJTQHqKlPdPiYfDTP(string A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.nKHLwqQedbxAwtXGCcpdxpKxHBwk(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0000C5EE File Offset: 0x0000A7EE
		public override bool GrjESMfZYpBQjCHJEItgBKJxapco(int A_1, int A_2, string A_3, uint A_4, string A_5)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.lXPtNOUxRtIMXKbUoDPrziHIMxvV(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, A_2, A_3, A_4, A_5);
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0000C60D File Offset: 0x0000A80D
		public override uint pJJpuWnqAdShPhVaZdvzPpWcDzxgA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.vdWVgJDmbdDCfnHdfDMQfZvvhKdiA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0000C625 File Offset: 0x0000A825
		public override bool joVaTsOLsPCWMXdgTXYtvJtWdQgA(string A_1, uint A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.AfGOznPkNycGKJcesrbAwsNUCzRI(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, A_2);
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0000C63F File Offset: 0x0000A83F
		public override string giSVFtekkGvlRKQNmLWEfNEsIFwr()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return Marshal.PtrToStringAnsi(aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.NymZgknMByIYgEBRtUbxnPxlGwqUA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU));
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0000C65C File Offset: 0x0000A85C
		public override bool SsTYnDWaANoRdkayKThgBWOEdMLD()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.tmZqQxmaCVqflQVfDGNFYMnewkQP(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0000C674 File Offset: 0x0000A874
		public override void CCTPJQhJGXBJIHywVKPYcLquQSFO(int A_1, int A_2)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.xhEFsfigwETrqvIonYYswZQEKBPR(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1, A_2);
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0000C68E File Offset: 0x0000A88E
		public override bool zRflfmSHgfdXrwSwPBTOEMasCDgrA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.hRTCVrTextTVzsLWTcbhglVaqlTjA(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0000C6A6 File Offset: 0x0000A8A6
		public override void GyuULZVwdgOzffGFguLKXqYBMPhQ()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.PiiXDcihsVdHdhNYBGuvYaOewwqi(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0000C6BE File Offset: 0x0000A8BE
		public override bool JWSgkcDVldBohgvWluUrCaUPEyMA()
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.oLNnrHYUmlLgKaOzFVKXwWACKIAl(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0000C6D6 File Offset: 0x0000A8D6
		public override void fNdWOapKcmqIzcAQidDThmYodjWf(bool A_1)
		{
			this.QCKWpQnALIfIzodOUNtJiQisdISl();
			aKJZbBDcViMOHnaEFMqVhUKONuwX.FVCPbPEpnSdnVJMlavCbqkESdoZV.qLcfyhHRIRlWcaqDARFghfnoswAHc.JhDLNoYAxMsiHkwIxiJVddRIveFw(this.MFePeKhRkTvNZLMCxlzcfzaUJZmU, A_1);
		}

		// Token: 0x04002BA0 RID: 11168
		private IntPtr MFePeKhRkTvNZLMCxlzcfzaUJZmU;
	}

	// Token: 0x0200027C RID: 636
	[Serializable]
	public struct UXrQBMEiRcwNkqkWfQzuSmrnpygC : IEquatable<aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC>, IComparable<aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC>
	{
		// Token: 0x06001329 RID: 4905 RVA: 0x0000C6EF File Offset: 0x0000A8EF
		public UXrQBMEiRcwNkqkWfQzuSmrnpygC(uint A_1)
		{
			this.m_HSteamPipe = A_1;
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0000C6F8 File Offset: 0x0000A8F8
		public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
		{
			return this.m_HSteamPipe.ToString();
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x0000C705 File Offset: 0x0000A905
		public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
		{
			return A_1 is aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC && aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC.nHoBdOFLukwYbbbnKZvUEofQVGxRA(this, (aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC)A_1);
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0000C722 File Offset: 0x0000A922
		public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
		{
			return this.m_HSteamPipe.GetHashCode();
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0000C72F File Offset: 0x0000A92F
		public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC A_0, aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC A_1)
		{
			return A_0.m_HSteamPipe == A_1.m_HSteamPipe;
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0000C73F File Offset: 0x0000A93F
		public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC A_0, aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC A_1)
		{
			return !aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_0, A_1);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x0000C74B File Offset: 0x0000A94B
		public static aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC xrwoEjppaivTnqxFdfIxzJHtMAlx(uint A_0)
		{
			return new aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC(A_0);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x0000C753 File Offset: 0x0000A953
		public static uint xrwoEjppaivTnqxFdfIxzJHtMAlx(aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC A_0)
		{
			return A_0.m_HSteamPipe;
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0000C72F File Offset: 0x0000A92F
		public bool Equals(aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC other)
		{
			return this.m_HSteamPipe == other.m_HSteamPipe;
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0000C75B File Offset: 0x0000A95B
		public int CompareTo(aKJZbBDcViMOHnaEFMqVhUKONuwX.UXrQBMEiRcwNkqkWfQzuSmrnpygC other)
		{
			return this.m_HSteamPipe.CompareTo(other.m_HSteamPipe);
		}

		// Token: 0x04002BA1 RID: 11169
		public uint m_HSteamPipe;
	}

	// Token: 0x0200027D RID: 637
	[CompilerGenerated]
	[Serializable]
	private sealed class DUTxgQFjxoweDblbuaGRcMpmmgCWA
	{
		// Token: 0x06001335 RID: 4917 RVA: 0x0000C77A File Offset: 0x0000A97A
		internal bool wbyRAnoeFgAOTQsYhHfxvZDKJlyD()
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.sFwJdyVvIkAAtPTAsGawoZEZKqob.ZXWAhJKDFhopuLDYYCWCHOratGfR.mlkYjMtYKlheyMnKVYOjzLsqhEGI();
		}

		// Token: 0x04002BA2 RID: 11170
		public static readonly aKJZbBDcViMOHnaEFMqVhUKONuwX.DUTxgQFjxoweDblbuaGRcMpmmgCWA <>9 = new aKJZbBDcViMOHnaEFMqVhUKONuwX.DUTxgQFjxoweDblbuaGRcMpmmgCWA();

		// Token: 0x04002BA3 RID: 11171
		public static Func<bool> <>9__21_0;
	}
}
