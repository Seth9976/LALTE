using System;

// Token: 0x020000FF RID: 255
internal struct LanaEBTnNcfAtEvXowWwCmuJdIdHA : IEquatable<LanaEBTnNcfAtEvXowWwCmuJdIdHA>
{
	// Token: 0x0600098F RID: 2447 RVA: 0x000083B6 File Offset: 0x000065B6
	public LanaEBTnNcfAtEvXowWwCmuJdIdHA(int A_1, int A_2)
	{
		this.VWyphEjdIEbTCGqqwzSOugpxvXRy = A_1;
		this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD = A_2;
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x000083C6 File Offset: 0x000065C6
	public bool Equals(LanaEBTnNcfAtEvXowWwCmuJdIdHA other)
	{
		return other.VWyphEjdIEbTCGqqwzSOugpxvXRy == this.VWyphEjdIEbTCGqqwzSOugpxvXRy && other.bwmFRYhFQWBHVDRoYnzOsDCmmDpD == this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD;
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x000083E6 File Offset: 0x000065E6
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1.GetType() == typeof(LanaEBTnNcfAtEvXowWwCmuJdIdHA) && this.Equals((LanaEBTnNcfAtEvXowWwCmuJdIdHA)A_1);
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x0000840D File Offset: 0x0000660D
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return (this.VWyphEjdIEbTCGqqwzSOugpxvXRy * 397) ^ this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD;
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x00008422 File Offset: 0x00006622
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(LanaEBTnNcfAtEvXowWwCmuJdIdHA A_0, LanaEBTnNcfAtEvXowWwCmuJdIdHA A_1)
	{
		return A_0.Equals(A_1);
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x0000842C File Offset: 0x0000662C
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(LanaEBTnNcfAtEvXowWwCmuJdIdHA A_0, LanaEBTnNcfAtEvXowWwCmuJdIdHA A_1)
	{
		return !A_0.Equals(A_1);
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x00008439 File Offset: 0x00006639
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format("({0},{1})", this.VWyphEjdIEbTCGqqwzSOugpxvXRy, this.bwmFRYhFQWBHVDRoYnzOsDCmmDpD);
	}

	// Token: 0x04000873 RID: 2163
	public static readonly LanaEBTnNcfAtEvXowWwCmuJdIdHA yKLREKoyCGmaHsLahjyNbiscbjfGb = new LanaEBTnNcfAtEvXowWwCmuJdIdHA(0, 0);

	// Token: 0x04000874 RID: 2164
	public static readonly LanaEBTnNcfAtEvXowWwCmuJdIdHA BrOeWLfumdoGsfgkiXyTMZDkagae = LanaEBTnNcfAtEvXowWwCmuJdIdHA.yKLREKoyCGmaHsLahjyNbiscbjfGb;

	// Token: 0x04000875 RID: 2165
	public int VWyphEjdIEbTCGqqwzSOugpxvXRy;

	// Token: 0x04000876 RID: 2166
	public int bwmFRYhFQWBHVDRoYnzOsDCmmDpD;
}
