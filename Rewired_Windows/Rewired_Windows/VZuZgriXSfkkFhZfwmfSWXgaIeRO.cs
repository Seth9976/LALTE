using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

// Token: 0x02000152 RID: 338
internal static class VZuZgriXSfkkFhZfwmfSWXgaIeRO
{
	// Token: 0x14000022 RID: 34
	// (add) Token: 0x06000B33 RID: 2867 RVA: 0x0002D670 File Offset: 0x0002B870
	// (remove) Token: 0x06000B34 RID: 2868 RVA: 0x0002D6A4 File Offset: 0x0002B8A4
	public static event EventHandler<woZBVAbgNUORnbMbuXWdtwMzBjEdb> IobcnTcoCZOwMSmfrDmyFqXUTkByA;

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06000B35 RID: 2869 RVA: 0x0002D6D8 File Offset: 0x0002B8D8
	// (remove) Token: 0x06000B36 RID: 2870 RVA: 0x0002D70C File Offset: 0x0002B90C
	public static event EventHandler<woZBVAbgNUORnbMbuXWdtwMzBjEdb> RUMckIhhsUJvmEdpXtQYKyJgAGgR;

	// Token: 0x06000B37 RID: 2871 RVA: 0x0000912E File Offset: 0x0000732E
	static VZuZgriXSfkkFhZfwmfSWXgaIeRO()
	{
		AppDomain.CurrentDomain.DomainUnload += new EventHandler(VZuZgriXSfkkFhZfwmfSWXgaIeRO.jkbwpSbtLZFGNLcrmfWufgnBmiTgb);
		AppDomain.CurrentDomain.ProcessExit += new EventHandler(VZuZgriXSfkkFhZfwmfSWXgaIeRO.jkbwpSbtLZFGNLcrmfWufgnBmiTgb);
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x0002D740 File Offset: 0x0002B940
	private static void jkbwpSbtLZFGNLcrmfWufgnBmiTgb(object A_0, EventArgs A_1)
	{
		if (BUaZHBsMWcOmzPrjiAKKRvMeTPTh.LGyNvRfnrTsNplOvYQbSZdgGGsYn)
		{
			string text = VZuZgriXSfkkFhZfwmfSWXgaIeRO.XgjHzwFibWggnGeXJjhnLbWsPZEo();
			if (!string.IsNullOrEmpty(text))
			{
				Console.WriteLine(text);
			}
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0002D768 File Offset: 0x0002B968
	private static Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> gxrGYECAfnErQYSNEXEpBvKQWNAE
	{
		get
		{
			Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> lzMaReFdPTvpVfFSFrmkoZPYeXcz;
			if (BUaZHBsMWcOmzPrjiAKKRvMeTPTh.FQnXRxmCwFiUOfyDeohjyRIbIQlQ)
			{
				if (VZuZgriXSfkkFhZfwmfSWXgaIeRO.msPlWObaMCTSdPVGnWKtXwLPRFAe == null)
				{
					VZuZgriXSfkkFhZfwmfSWXgaIeRO.msPlWObaMCTSdPVGnWKtXwLPRFAe = new Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>>(ubGbhGvVEdXksGSDvqiSgsqOIQjy.HETRzqiOwxkoEFJmXIahXYNbkYpi);
				}
				lzMaReFdPTvpVfFSFrmkoZPYeXcz = VZuZgriXSfkkFhZfwmfSWXgaIeRO.msPlWObaMCTSdPVGnWKtXwLPRFAe;
			}
			else
			{
				if (VZuZgriXSfkkFhZfwmfSWXgaIeRO.LzMaReFdPTvpVfFSFrmkoZPYeXcz == null)
				{
					VZuZgriXSfkkFhZfwmfSWXgaIeRO.LzMaReFdPTvpVfFSFrmkoZPYeXcz = new Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>>(ubGbhGvVEdXksGSDvqiSgsqOIQjy.HETRzqiOwxkoEFJmXIahXYNbkYpi);
				}
				lzMaReFdPTvpVfFSFrmkoZPYeXcz = VZuZgriXSfkkFhZfwmfSWXgaIeRO.LzMaReFdPTvpVfFSFrmkoZPYeXcz;
			}
			return lzMaReFdPTvpVfFSFrmkoZPYeXcz;
		}
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x0002D7B8 File Offset: 0x0002B9B8
	public static void JSymMrzvKDDmTafdXTFsefFtLSxX(xRSFcOYqLzmzvmXISHBmhUcJHeaH A_0)
	{
		if (A_0 == null || A_0.lAZLwWFlntmBotgaWznQtlHJlPXv == IntPtr.Zero)
		{
			return;
		}
		Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> dictionary = VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE;
		lock (dictionary)
		{
			List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> list;
			if (!VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.TryGetValue(A_0.lAZLwWFlntmBotgaWznQtlHJlPXv, ref list))
			{
				list = new List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>();
				VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.Add(A_0.lAZLwWFlntmBotgaWznQtlHJlPXv, list);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (StackFrame stackFrame in new StackTrace(3, true).GetFrames())
			{
				if (stackFrame.GetFileLineNumber() != 0)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\t{0}({1},{2}) : {3}", new object[]
					{
						stackFrame.GetFileName(),
						stackFrame.GetFileLineNumber(),
						stackFrame.GetFileColumnNumber(),
						stackFrame.GetMethod()
					}).AppendLine();
				}
			}
			list.Add(new KHDCiXlGIjeVtCMdROaykXhQvRLnA(DateTime.Now, A_0, stringBuilder.ToString()));
			VZuZgriXSfkkFhZfwmfSWXgaIeRO.IbSqjduyOwWaPQMeDrRkWAbxNZmG(A_0);
		}
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x0002D8CC File Offset: 0x0002BACC
	public static List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> BAcvsxIPVIcURcefFRzbxuezLexdA(IntPtr A_0)
	{
		Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> dictionary = VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE;
		lock (dictionary)
		{
			List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> list;
			if (VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.TryGetValue(A_0, ref list))
			{
				return new List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>(list);
			}
		}
		return new List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>();
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x0002D920 File Offset: 0x0002BB20
	public static KHDCiXlGIjeVtCMdROaykXhQvRLnA BAcvsxIPVIcURcefFRzbxuezLexdA(xRSFcOYqLzmzvmXISHBmhUcJHeaH A_0)
	{
		Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> dictionary = VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE;
		lock (dictionary)
		{
			List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> list;
			if (VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.TryGetValue(A_0.lAZLwWFlntmBotgaWznQtlHJlPXv, ref list))
			{
				foreach (KHDCiXlGIjeVtCMdROaykXhQvRLnA khdciXlGIjeVtCMdROaykXhQvRLnA in list)
				{
					if (khdciXlGIjeVtCMdROaykXhQvRLnA.KZjXumfGlxSvwcURfYkWvkwfecyJ.Target == A_0)
					{
						return khdciXlGIjeVtCMdROaykXhQvRLnA;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x0002D9B4 File Offset: 0x0002BBB4
	public static void SFOSIoyXPQVibqItUmhrFmKNSVLT(xRSFcOYqLzmzvmXISHBmhUcJHeaH A_0)
	{
		if (A_0 == null || A_0.lAZLwWFlntmBotgaWznQtlHJlPXv == IntPtr.Zero)
		{
			return;
		}
		Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> dictionary = VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE;
		lock (dictionary)
		{
			List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> list;
			if (VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.TryGetValue(A_0.lAZLwWFlntmBotgaWznQtlHJlPXv, ref list))
			{
				for (int i = list.Count - 1; i >= 0; i--)
				{
					KHDCiXlGIjeVtCMdROaykXhQvRLnA khdciXlGIjeVtCMdROaykXhQvRLnA = list[i];
					if (khdciXlGIjeVtCMdROaykXhQvRLnA.KZjXumfGlxSvwcURfYkWvkwfecyJ.Target == A_0)
					{
						list.RemoveAt(i);
					}
					else if (!khdciXlGIjeVtCMdROaykXhQvRLnA.UReiRUpCUXHXrdywBNCAICJviVsO)
					{
						list.RemoveAt(i);
					}
				}
				if (list.Count == 0)
				{
					VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.Remove(A_0.lAZLwWFlntmBotgaWznQtlHJlPXv);
				}
				VZuZgriXSfkkFhZfwmfSWXgaIeRO.OZjCTKzLcKnacEewzkPdwBCvmKin(A_0);
			}
		}
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x0002DA70 File Offset: 0x0002BC70
	public static List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> QInFdvTeTtWDNEBsGNJzfpZDowWV()
	{
		List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> list = new List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>();
		Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> dictionary = VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE;
		lock (dictionary)
		{
			foreach (List<KHDCiXlGIjeVtCMdROaykXhQvRLnA> list2 in VZuZgriXSfkkFhZfwmfSWXgaIeRO.gxrGYECAfnErQYSNEXEpBvKQWNAE.Values)
			{
				foreach (KHDCiXlGIjeVtCMdROaykXhQvRLnA khdciXlGIjeVtCMdROaykXhQvRLnA in list2)
				{
					if (khdciXlGIjeVtCMdROaykXhQvRLnA.UReiRUpCUXHXrdywBNCAICJviVsO)
					{
						list.Add(khdciXlGIjeVtCMdROaykXhQvRLnA);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x0002DB2C File Offset: 0x0002BD2C
	public static string XgjHzwFibWggnGeXJjhnLbWsPZEo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KHDCiXlGIjeVtCMdROaykXhQvRLnA khdciXlGIjeVtCMdROaykXhQvRLnA in VZuZgriXSfkkFhZfwmfSWXgaIeRO.QInFdvTeTtWDNEBsGNJzfpZDowWV())
		{
			string text = khdciXlGIjeVtCMdROaykXhQvRLnA.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.AppendFormat("[{0}]: {1}", num, text);
				object target = khdciXlGIjeVtCMdROaykXhQvRLnA.KZjXumfGlxSvwcURfYkWvkwfecyJ.Target;
				if (target != null)
				{
					string name = target.GetType().Name;
					int num2;
					if (!dictionary.TryGetValue(name, ref num2))
					{
						dictionary[name] = 0;
					}
					dictionary[name] = num2 + 1;
				}
			}
			num++;
		}
		List<string> list = new List<string>(dictionary.Keys);
		list.Sort();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("Count per Type:");
		foreach (string text2 in list)
		{
			stringBuilder.AppendFormat("{0} : {1}", text2, dictionary[text2]);
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0002DC74 File Offset: 0x0002BE74
	private static void IbSqjduyOwWaPQMeDrRkWAbxNZmG(xRSFcOYqLzmzvmXISHBmhUcJHeaH A_0)
	{
		EventHandler<woZBVAbgNUORnbMbuXWdtwMzBjEdb> iobcnTcoCZOwMSmfrDmyFqXUTkByA = VZuZgriXSfkkFhZfwmfSWXgaIeRO.IobcnTcoCZOwMSmfrDmyFqXUTkByA;
		if (iobcnTcoCZOwMSmfrDmyFqXUTkByA != null)
		{
			iobcnTcoCZOwMSmfrDmyFqXUTkByA.Invoke(null, new woZBVAbgNUORnbMbuXWdtwMzBjEdb(A_0));
		}
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x0002DC98 File Offset: 0x0002BE98
	private static void OZjCTKzLcKnacEewzkPdwBCvmKin(xRSFcOYqLzmzvmXISHBmhUcJHeaH A_0)
	{
		EventHandler<woZBVAbgNUORnbMbuXWdtwMzBjEdb> rumckIhhsUJvmEdpXtQYKyJgAGgR = VZuZgriXSfkkFhZfwmfSWXgaIeRO.RUMckIhhsUJvmEdpXtQYKyJgAGgR;
		if (rumckIhhsUJvmEdpXtQYKyJgAGgR != null)
		{
			rumckIhhsUJvmEdpXtQYKyJgAGgR.Invoke(null, new woZBVAbgNUORnbMbuXWdtwMzBjEdb(A_0));
		}
	}

	// Token: 0x04000A00 RID: 2560
	private static Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> LzMaReFdPTvpVfFSFrmkoZPYeXcz;

	// Token: 0x04000A01 RID: 2561
	[ThreadStatic]
	private static Dictionary<IntPtr, List<KHDCiXlGIjeVtCMdROaykXhQvRLnA>> msPlWObaMCTSdPVGnWKtXwLPRFAe;
}
