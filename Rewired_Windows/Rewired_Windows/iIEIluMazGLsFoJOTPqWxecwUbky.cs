using System;
using System.Runtime.InteropServices;

// Token: 0x020000E2 RID: 226
[StructLayout(0, Size = 4)]
internal struct iIEIluMazGLsFoJOTPqWxecwUbky : IEquatable<iIEIluMazGLsFoJOTPqWxecwUbky>
{
	// Token: 0x06000834 RID: 2100 RVA: 0x0000712A File Offset: 0x0000532A
	public iIEIluMazGLsFoJOTPqWxecwUbky(bool A_1)
	{
		this.XBXADdrEGweLPBxWANliZtTlcEuI = (A_1 ? 1 : 0);
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00007139 File Offset: 0x00005339
	public bool Equals(iIEIluMazGLsFoJOTPqWxecwUbky other)
	{
		return this.XBXADdrEGweLPBxWANliZtTlcEuI == other.XBXADdrEGweLPBxWANliZtTlcEuI;
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x00007149 File Offset: 0x00005349
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1 is iIEIluMazGLsFoJOTPqWxecwUbky && this.Equals((iIEIluMazGLsFoJOTPqWxecwUbky)A_1);
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x00007166 File Offset: 0x00005366
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return this.XBXADdrEGweLPBxWANliZtTlcEuI;
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x0000716E File Offset: 0x0000536E
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(iIEIluMazGLsFoJOTPqWxecwUbky A_0, iIEIluMazGLsFoJOTPqWxecwUbky A_1)
	{
		return A_0.Equals(A_1);
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00007178 File Offset: 0x00005378
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(iIEIluMazGLsFoJOTPqWxecwUbky A_0, iIEIluMazGLsFoJOTPqWxecwUbky A_1)
	{
		return !A_0.Equals(A_1);
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00007185 File Offset: 0x00005385
	public static bool WfGEyvRiPjxUePHmWkSVlGagAHSW(iIEIluMazGLsFoJOTPqWxecwUbky A_0)
	{
		return A_0.XBXADdrEGweLPBxWANliZtTlcEuI != 0;
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00007190 File Offset: 0x00005390
	public static iIEIluMazGLsFoJOTPqWxecwUbky WfGEyvRiPjxUePHmWkSVlGagAHSW(bool A_0)
	{
		return new iIEIluMazGLsFoJOTPqWxecwUbky(A_0);
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00007198 File Offset: 0x00005398
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format("{0}", this.XBXADdrEGweLPBxWANliZtTlcEuI != 0);
	}

	// Token: 0x0400082C RID: 2092
	private int XBXADdrEGweLPBxWANliZtTlcEuI;
}
