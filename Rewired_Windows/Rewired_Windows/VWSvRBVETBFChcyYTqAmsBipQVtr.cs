using System;

// Token: 0x02000064 RID: 100
internal struct VWSvRBVETBFChcyYTqAmsBipQVtr : IEquatable<VWSvRBVETBFChcyYTqAmsBipQVtr>
{
	// Token: 0x17000070 RID: 112
	// (get) Token: 0x060003A7 RID: 935 RVA: 0x000040CA File Offset: 0x000022CA
	public bool mfzThJBopfpfZsHnazMrDDYERenR
	{
		get
		{
			return this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA != IntPtr.Zero;
		}
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x000040DC File Offset: 0x000022DC
	public VWSvRBVETBFChcyYTqAmsBipQVtr(IntPtr A_1)
	{
		this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = A_1;
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x000040E5 File Offset: 0x000022E5
	public VWSvRBVETBFChcyYTqAmsBipQVtr(GaVaGwTMGdBIOTNdATPsOUUJzykF A_1)
	{
		this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = A_1.jIJHdlOWEfMvWTZjVrgwuQZUQhpv;
	}

	// Token: 0x060003AA RID: 938 RVA: 0x000040F4 File Offset: 0x000022F4
	public void GoEtwSwqvLfbMLPnJNtuwbpkDMmbA()
	{
		if (this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA == IntPtr.Zero)
		{
			return;
		}
		voQROvGbZRpIvlYRkiCRvIVgwTWi.fLYWqDlkAQBiahsgqEYpqkaDwaZUA(this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA);
		this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = IntPtr.Zero;
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00004120 File Offset: 0x00002320
	public static IntPtr WfGEyvRiPjxUePHmWkSVlGagAHSW(VWSvRBVETBFChcyYTqAmsBipQVtr A_0)
	{
		return A_0.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00004128 File Offset: 0x00002328
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 is VWSvRBVETBFChcyYTqAmsBipQVtr && ((VWSvRBVETBFChcyYTqAmsBipQVtr)A_1).BDyIeLcoPpmBpQmzWFOjCujhbkgVA == this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x0000414A File Offset: 0x0000234A
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return base.GetHashCode();
	}

	// Token: 0x060003AE RID: 942 RVA: 0x0000415C File Offset: 0x0000235C
	public bool Equals(VWSvRBVETBFChcyYTqAmsBipQVtr other)
	{
		return this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA == other.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x0000416F File Offset: 0x0000236F
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(VWSvRBVETBFChcyYTqAmsBipQVtr A_0, VWSvRBVETBFChcyYTqAmsBipQVtr A_1)
	{
		return A_0.Equals(A_1);
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x00004179 File Offset: 0x00002379
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(VWSvRBVETBFChcyYTqAmsBipQVtr A_0, VWSvRBVETBFChcyYTqAmsBipQVtr A_1)
	{
		return !A_0.Equals(A_1);
	}

	// Token: 0x040004CF RID: 1231
	public IntPtr BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
}
