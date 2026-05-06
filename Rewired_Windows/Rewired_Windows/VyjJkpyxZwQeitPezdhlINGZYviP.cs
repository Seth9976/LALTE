using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x02000192 RID: 402
[StructLayout(0, Size = 4)]
internal struct VyjJkpyxZwQeitPezdhlINGZYviP
{
	// Token: 0x06000C23 RID: 3107 RVA: 0x000098F3 File Offset: 0x00007AF3
	public VyjJkpyxZwQeitPezdhlINGZYviP(bYGAsIhhdkEOmCNYshlDnykqFKwf A_1, int A_2)
	{
		this = default(VyjJkpyxZwQeitPezdhlINGZYviP);
		this.tRuqlfrKlTsKUHJjKvNBMczFZhxH = (int)((A_1 & ~bYGAsIhhdkEOmCNYshlDnykqFKwf.AnyInstance) | (bYGAsIhhdkEOmCNYshlDnykqFKwf)(((A_2 < 0) | (A_2 > 65534)) ? 0 : ((A_2 & 65535) << 8)));
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00009925 File Offset: 0x00007B25
	public bYGAsIhhdkEOmCNYshlDnykqFKwf sBylmCYTeXpjPeYiZCknlbGuAZIM
	{
		get
		{
			return (bYGAsIhhdkEOmCNYshlDnykqFKwf)(this.tRuqlfrKlTsKUHJjKvNBMczFZhxH & -16776961);
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00009933 File Offset: 0x00007B33
	public int LIcdkVfpfkkLEPZvJNqUBHQJBSNiA
	{
		get
		{
			return (this.tRuqlfrKlTsKUHJjKvNBMczFZhxH >> 8) & 65535;
		}
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x00009943 File Offset: 0x00007B43
	public static int xrwoEjppaivTnqxFdfIxzJHtMAlx(VyjJkpyxZwQeitPezdhlINGZYviP A_0)
	{
		return A_0.tRuqlfrKlTsKUHJjKvNBMczFZhxH;
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x0000994B File Offset: 0x00007B4B
	public bool yWYtDZhABSkYOjJVZboiuvlmCIkG(VyjJkpyxZwQeitPezdhlINGZYviP A_1)
	{
		return A_1.tRuqlfrKlTsKUHJjKvNBMczFZhxH == this.tRuqlfrKlTsKUHJjKvNBMczFZhxH;
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x0000995B File Offset: 0x00007B5B
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1.GetType() == typeof(VyjJkpyxZwQeitPezdhlINGZYviP) && this.yWYtDZhABSkYOjJVZboiuvlmCIkG((VyjJkpyxZwQeitPezdhlINGZYviP)A_1);
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x00009943 File Offset: 0x00007B43
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return this.tRuqlfrKlTsKUHJjKvNBMczFZhxH;
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x0002F7B8 File Offset: 0x0002D9B8
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format(CultureInfo.InvariantCulture, "Flags: {0} InstanceNumber: {1} RawId: 0x{2:X8}", new object[] { this.sBylmCYTeXpjPeYiZCknlbGuAZIM, this.LIcdkVfpfkkLEPZvJNqUBHQJBSNiA, this.tRuqlfrKlTsKUHJjKvNBMczFZhxH });
	}

	// Token: 0x04001A25 RID: 6693
	private int tRuqlfrKlTsKUHJjKvNBMczFZhxH;

	// Token: 0x04001A26 RID: 6694
	private const int nPtcjRBGzkMcYycSoKZpuImPkwDC = 65534;

	// Token: 0x04001A27 RID: 6695
	private const int MIQnjzYTZqDckyFVieMfpETdKJWJ = 16776960;
}
