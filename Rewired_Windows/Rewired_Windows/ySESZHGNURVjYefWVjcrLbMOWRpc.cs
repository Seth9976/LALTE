using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000FA RID: 250
internal struct ySESZHGNURVjYefWVjcrLbMOWRpc : IEquatable<ySESZHGNURVjYefWVjcrLbMOWRpc>
{
	// Token: 0x0600094C RID: 2380 RVA: 0x00008060 File Offset: 0x00006260
	public ySESZHGNURVjYefWVjcrLbMOWRpc(int A_1)
	{
		this.gqzajhCKHxzFKhqrfgOPbsyNMtMW = A_1;
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x00008060 File Offset: 0x00006260
	public ySESZHGNURVjYefWVjcrLbMOWRpc(uint A_1)
	{
		this.gqzajhCKHxzFKhqrfgOPbsyNMtMW = (int)A_1;
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x0600094E RID: 2382 RVA: 0x00008069 File Offset: 0x00006269
	public int vQvQUjvzShpIyPMRivMtxMJhdFvCA
	{
		get
		{
			return this.gqzajhCKHxzFKhqrfgOPbsyNMtMW;
		}
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x0600094F RID: 2383 RVA: 0x00008071 File Offset: 0x00006271
	public bool ncAZFVDhAVJCyXaVlcmeKhWizFJgA
	{
		get
		{
			return this.vQvQUjvzShpIyPMRivMtxMJhdFvCA >= 0;
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000950 RID: 2384 RVA: 0x0000807F File Offset: 0x0000627F
	public bool uJJLFkmdraaKKtSZDgUpOUktqmf
	{
		get
		{
			return this.vQvQUjvzShpIyPMRivMtxMJhdFvCA < 0;
		}
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x0000808A File Offset: 0x0000628A
	public static int xrwoEjppaivTnqxFdfIxzJHtMAlx(ySESZHGNURVjYefWVjcrLbMOWRpc A_0)
	{
		return A_0.vQvQUjvzShpIyPMRivMtxMJhdFvCA;
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x0000808A File Offset: 0x0000628A
	public static uint xrwoEjppaivTnqxFdfIxzJHtMAlx(ySESZHGNURVjYefWVjcrLbMOWRpc A_0)
	{
		return (uint)A_0.vQvQUjvzShpIyPMRivMtxMJhdFvCA;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x00008093 File Offset: 0x00006293
	public static ySESZHGNURVjYefWVjcrLbMOWRpc WfGEyvRiPjxUePHmWkSVlGagAHSW(int A_0)
	{
		return new ySESZHGNURVjYefWVjcrLbMOWRpc(A_0);
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x0000809B File Offset: 0x0000629B
	public static ySESZHGNURVjYefWVjcrLbMOWRpc WfGEyvRiPjxUePHmWkSVlGagAHSW(uint A_0)
	{
		return new ySESZHGNURVjYefWVjcrLbMOWRpc(A_0);
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x000080A3 File Offset: 0x000062A3
	public bool Equals(ySESZHGNURVjYefWVjcrLbMOWRpc other)
	{
		return this.vQvQUjvzShpIyPMRivMtxMJhdFvCA == other.vQvQUjvzShpIyPMRivMtxMJhdFvCA;
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x000080B4 File Offset: 0x000062B4
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 is ySESZHGNURVjYefWVjcrLbMOWRpc && this.Equals((ySESZHGNURVjYefWVjcrLbMOWRpc)A_1);
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x000080CC File Offset: 0x000062CC
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return this.vQvQUjvzShpIyPMRivMtxMJhdFvCA;
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x000080D4 File Offset: 0x000062D4
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(ySESZHGNURVjYefWVjcrLbMOWRpc A_0, ySESZHGNURVjYefWVjcrLbMOWRpc A_1)
	{
		return A_0.vQvQUjvzShpIyPMRivMtxMJhdFvCA == A_1.vQvQUjvzShpIyPMRivMtxMJhdFvCA;
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x000080E6 File Offset: 0x000062E6
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(ySESZHGNURVjYefWVjcrLbMOWRpc A_0, ySESZHGNURVjYefWVjcrLbMOWRpc A_1)
	{
		return A_0.vQvQUjvzShpIyPMRivMtxMJhdFvCA != A_1.vQvQUjvzShpIyPMRivMtxMJhdFvCA;
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x000080FB File Offset: 0x000062FB
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format(CultureInfo.InvariantCulture, "HRESULT = 0x{0:X}", new object[] { this.gqzajhCKHxzFKhqrfgOPbsyNMtMW });
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x00008120 File Offset: 0x00006320
	public void lKvdBGYJmzBxDdqcMdtvHUQHOXAw()
	{
		if (this.gqzajhCKHxzFKhqrfgOPbsyNMtMW < 0)
		{
			throw new GAcSomFvBnmeBDikMmghopBuChgEA(this);
		}
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x00008137 File Offset: 0x00006337
	public static ySESZHGNURVjYefWVjcrLbMOWRpc qxSbvXJVsPtIpeueBGmCADQqlAaM(Exception A_0)
	{
		return new ySESZHGNURVjYefWVjcrLbMOWRpc(Marshal.GetHRForException(A_0));
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x00008144 File Offset: 0x00006344
	public static ySESZHGNURVjYefWVjcrLbMOWRpc NkFdGEGfraejXFUWACpHFGgxcbSBb(int A_0)
	{
		return ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW((A_0 <= 0) ? A_0 : ((int)((long)((A_0 & 65535) | 458752) | (long)((ulong)int.MinValue))));
	}

	// Token: 0x04000855 RID: 2133
	private int gqzajhCKHxzFKhqrfgOPbsyNMtMW;

	// Token: 0x04000856 RID: 2134
	public static readonly ySESZHGNURVjYefWVjcrLbMOWRpc FwKmkLsmPHXGvNxytNSkxjoRePVkA = new ySESZHGNURVjYefWVjcrLbMOWRpc(0);

	// Token: 0x04000857 RID: 2135
	public static readonly ySESZHGNURVjYefWVjcrLbMOWRpc LdrfAlLhLgsiyHSzcuhcChSQSRjx = new ySESZHGNURVjYefWVjcrLbMOWRpc(1);

	// Token: 0x04000858 RID: 2136
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE oLuCleVqWJhSvvqFeLEIThffPJTn = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147467260), "General", "E_ABORT", "Operation aborted", null);

	// Token: 0x04000859 RID: 2137
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE nNoiLPOwYKpKLJlSiYNbRecaeoSb = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147024891), "General", "E_ACCESSDENIED", "General access denied error", null);

	// Token: 0x0400085A RID: 2138
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE hPcIjAOCbKcoDqqnUsNHhhxIvUUf = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147467259), "General", "E_FAIL", "Unspecified error", null);

	// Token: 0x0400085B RID: 2139
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE HLiXAwJEIBYOGPMBpGibhSBXbvLuA = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147024890), "General", "E_HANDLE", "Invalid handle", null);

	// Token: 0x0400085C RID: 2140
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE tIozHWuYbbNPIiALAqgpEMbISEnH = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147024809), "General", "E_INVALIDARG", "Invalid Arguments", null);

	// Token: 0x0400085D RID: 2141
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE biDyERNgcQckwgdnMlVZAmnjVlQRA = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147467262), "General", "E_NOINTERFACE", "No such interface supported", null);

	// Token: 0x0400085E RID: 2142
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE adXjQgtlrybAgmbSNkwmBUWGPWmo = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147467263), "General", "E_NOTIMPL", "Not implemented", null);

	// Token: 0x0400085F RID: 2143
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE svwYssAzHHhHrkgUIghpBLqxAAOgb = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147024882), "General", "E_OUTOFMEMORY", "Out of memory", null);

	// Token: 0x04000860 RID: 2144
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE iNPasdHKyeIxIUGaScCzjljMVvctA = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147467261), "General", "E_POINTER", "Invalid pointer", null);

	// Token: 0x04000861 RID: 2145
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE nLGdBkfQumSyrutQUQHQNJziwGYz = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(-2147418113), "General", "E_UNEXPECTED", "Catastrophic failure", null);

	// Token: 0x04000862 RID: 2146
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE TaSDiuqigazFIqWULcgqpCujJpnl = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(128), "General", "WAIT_ABANDONED", "WaitAbandoned", null);

	// Token: 0x04000863 RID: 2147
	public static readonly fpgOPxkYgDmjfcLfSLTCZKroiZyE UkgvVpRfPKYrbghudCNDETSXLIOA = new fpgOPxkYgDmjfcLfSLTCZKroiZyE(ySESZHGNURVjYefWVjcrLbMOWRpc.WfGEyvRiPjxUePHmWkSVlGagAHSW(258), "General", "WAIT_TIMEOUT", "WaitTimeout", null);
}
