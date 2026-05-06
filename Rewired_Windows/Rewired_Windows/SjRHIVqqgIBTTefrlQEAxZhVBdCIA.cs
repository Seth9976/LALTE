using System;

// Token: 0x020000F6 RID: 246
internal struct SjRHIVqqgIBTTefrlQEAxZhVBdCIA : IEquatable<SjRHIVqqgIBTTefrlQEAxZhVBdCIA>
{
	// Token: 0x060008C2 RID: 2242 RVA: 0x00007650 File Offset: 0x00005850
	public SjRHIVqqgIBTTefrlQEAxZhVBdCIA(int A_1, int A_2)
	{
		this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_1;
		this.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_2;
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x00007660 File Offset: 0x00005860
	public bool Equals(SjRHIVqqgIBTTefrlQEAxZhVBdCIA other)
	{
		return other.cLtYDLlFQWPUbhuqeJpqePaFXfqV == this.cLtYDLlFQWPUbhuqeJpqePaFXfqV && other.UydCBCEBwmBRSokMcVkvzNzVaAXH == this.UydCBCEBwmBRSokMcVkvzNzVaAXH;
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x00007680 File Offset: 0x00005880
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1.GetType() == typeof(SjRHIVqqgIBTTefrlQEAxZhVBdCIA) && this.Equals((SjRHIVqqgIBTTefrlQEAxZhVBdCIA)A_1);
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x000076A7 File Offset: 0x000058A7
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return (this.cLtYDLlFQWPUbhuqeJpqePaFXfqV * 397) ^ this.UydCBCEBwmBRSokMcVkvzNzVaAXH;
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x000076BC File Offset: 0x000058BC
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(SjRHIVqqgIBTTefrlQEAxZhVBdCIA A_0, SjRHIVqqgIBTTefrlQEAxZhVBdCIA A_1)
	{
		return A_0.Equals(A_1);
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x000076C6 File Offset: 0x000058C6
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(SjRHIVqqgIBTTefrlQEAxZhVBdCIA A_0, SjRHIVqqgIBTTefrlQEAxZhVBdCIA A_1)
	{
		return !A_0.Equals(A_1);
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x000076D3 File Offset: 0x000058D3
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format("({0},{1})", this.cLtYDLlFQWPUbhuqeJpqePaFXfqV, this.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x04000845 RID: 2117
	public static readonly SjRHIVqqgIBTTefrlQEAxZhVBdCIA yKLREKoyCGmaHsLahjyNbiscbjfGb = new SjRHIVqqgIBTTefrlQEAxZhVBdCIA(0, 0);

	// Token: 0x04000846 RID: 2118
	public int cLtYDLlFQWPUbhuqeJpqePaFXfqV;

	// Token: 0x04000847 RID: 2119
	public int UydCBCEBwmBRSokMcVkvzNzVaAXH;
}
