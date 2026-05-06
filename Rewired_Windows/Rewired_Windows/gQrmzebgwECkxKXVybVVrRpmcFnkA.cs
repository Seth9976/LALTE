using System;

// Token: 0x02000100 RID: 256
internal struct gQrmzebgwECkxKXVybVVrRpmcFnkA : IEquatable<gQrmzebgwECkxKXVybVVrRpmcFnkA>
{
	// Token: 0x06000997 RID: 2455 RVA: 0x00008473 File Offset: 0x00006673
	public gQrmzebgwECkxKXVybVVrRpmcFnkA(float A_1, float A_2)
	{
		this.VWyphEjdIEbTCGqqwzSOugpxvXRy = A_1;
		this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD = A_2;
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x00008483 File Offset: 0x00006683
	public bool Equals(gQrmzebgwECkxKXVybVVrRpmcFnkA other)
	{
		return other.VWyphEjdIEbTCGqqwzSOugpxvXRy == this.VWyphEjdIEbTCGqqwzSOugpxvXRy && other.bwmFRYhFQWBHVDRoYnzOsDCmmDpD == this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD;
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x000084A3 File Offset: 0x000066A3
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1.GetType() == typeof(gQrmzebgwECkxKXVybVVrRpmcFnkA) && this.Equals((gQrmzebgwECkxKXVybVVrRpmcFnkA)A_1);
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x000084CA File Offset: 0x000066CA
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return (this.VWyphEjdIEbTCGqqwzSOugpxvXRy.GetHashCode() * 397) ^ this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD.GetHashCode();
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x000084E9 File Offset: 0x000066E9
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(gQrmzebgwECkxKXVybVVrRpmcFnkA A_0, gQrmzebgwECkxKXVybVVrRpmcFnkA A_1)
	{
		return A_0.Equals(A_1);
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x000084F3 File Offset: 0x000066F3
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(gQrmzebgwECkxKXVybVVrRpmcFnkA A_0, gQrmzebgwECkxKXVybVVrRpmcFnkA A_1)
	{
		return !A_0.Equals(A_1);
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x00008500 File Offset: 0x00006700
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format("({0},{1})", this.VWyphEjdIEbTCGqqwzSOugpxvXRy, this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD);
	}

	// Token: 0x04000877 RID: 2167
	public static readonly gQrmzebgwECkxKXVybVVrRpmcFnkA yKLREKoyCGmaHsLahjyNbiscbjfGb = new gQrmzebgwECkxKXVybVVrRpmcFnkA(0f, 0f);

	// Token: 0x04000878 RID: 2168
	public static readonly gQrmzebgwECkxKXVybVVrRpmcFnkA BrOeWLfumdoGsfgkiXyTMZDkagae = gQrmzebgwECkxKXVybVVrRpmcFnkA.yKLREKoyCGmaHsLahjyNbiscbjfGb;

	// Token: 0x04000879 RID: 2169
	public float VWyphEjdIEbTCGqqwzSOugpxvXRy;

	// Token: 0x0400087A RID: 2170
	public float bwmFRYhFQWBHVDRoYnzOsDCmmDpD;
}
