using System;

// Token: 0x02000065 RID: 101
internal class vvPLCcJjamRTKsmCxBuCNGoDEcPKA : IEquatable<vvPLCcJjamRTKsmCxBuCNGoDEcPKA>
{
	// Token: 0x17000071 RID: 113
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x00004186 File Offset: 0x00002386
	public IntPtr XgFPRsCpmytdcrGPbYuLYNronJrt
	{
		get
		{
			return this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000418E File Offset: 0x0000238E
	public bool mfzThJBopfpfZsHnazMrDDYERenR
	{
		get
		{
			return this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA != IntPtr.Zero;
		}
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x000041A0 File Offset: 0x000023A0
	public vvPLCcJjamRTKsmCxBuCNGoDEcPKA(IntPtr A_1)
	{
		if (A_1 == IntPtr.Zero)
		{
			throw new ArgumentException("srcPtr cannot be IntPtr.Zero");
		}
		this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = A_1;
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x000041C7 File Offset: 0x000023C7
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1 is vvPLCcJjamRTKsmCxBuCNGoDEcPKA && ((vvPLCcJjamRTKsmCxBuCNGoDEcPKA)A_1).BDyIeLcoPpmBpQmzWFOjCujhbkgVA == this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x000041EE File Offset: 0x000023EE
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return base.GetHashCode();
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x000041F6 File Offset: 0x000023F6
	public bool Equals(vvPLCcJjamRTKsmCxBuCNGoDEcPKA other)
	{
		return other != null && this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA == other.BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x0000420E File Offset: 0x0000240E
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(vvPLCcJjamRTKsmCxBuCNGoDEcPKA A_0, vvPLCcJjamRTKsmCxBuCNGoDEcPKA A_1)
	{
		return (A_0 == null && A_1 == null) || (A_0 != null && A_1 != null && A_0.Equals(A_1));
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00004227 File Offset: 0x00002427
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(vvPLCcJjamRTKsmCxBuCNGoDEcPKA A_0, vvPLCcJjamRTKsmCxBuCNGoDEcPKA A_1)
	{
		return (A_0 != null || A_1 != null) && (A_0 == null || A_1 == null || !A_0.Equals(A_1));
	}

	// Token: 0x040004D0 RID: 1232
	private IntPtr BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
}
