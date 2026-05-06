using System;

// Token: 0x02000050 RID: 80
internal static class MYFnQmfMcmbWWRjcEvOsFLxSBBES
{
	// Token: 0x060002E0 RID: 736 RVA: 0x0001A3F8 File Offset: 0x000185F8
	public static string nryAWYHZxTRsZaZSypEzOxDZurRLA(string A_0)
	{
		if (A_0 == null || A_0 == string.Empty)
		{
			return string.Empty;
		}
		int num = A_0.LastIndexOf('\\');
		if (num < 0 || num >= A_0.Length - 1)
		{
			return A_0;
		}
		return A_0.Substring(num + 1);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00003E83 File Offset: 0x00002083
	public static TBRHMshpFVYbRNaDhpWizgDcUBPSA ORzIqqRiSxRBeSFeIGaxRtFFplLN(uint A_0)
	{
		if (A_0 == 7U)
		{
			return TBRHMshpFVYbRNaDhpWizgDcUBPSA.GainedFocus;
		}
		if (A_0 == 8U)
		{
			return TBRHMshpFVYbRNaDhpWizgDcUBPSA.LostFocus;
		}
		return TBRHMshpFVYbRNaDhpWizgDcUBPSA.None;
	}
}
