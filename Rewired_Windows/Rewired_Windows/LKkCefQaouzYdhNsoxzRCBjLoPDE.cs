using System;
using System.Runtime.InteropServices;

// Token: 0x0200017B RID: 379
internal struct LKkCefQaouzYdhNsoxzRCBjLoPDE
{
	// Token: 0x06000B5F RID: 2911 RVA: 0x000092D4 File Offset: 0x000074D4
	internal void hvmNEzBKDufQkPiFbbcooHzEIAls(ref LKkCefQaouzYdhNsoxzRCBjLoPDE.THVRNIQaNVPqbXLmtRcqogAtlnGC A_1)
	{
		A_1.hvmNEzBKDufQkPiFbbcooHzEIAls();
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x0002DE34 File Offset: 0x0002C034
	internal void FsYSqEKqERQmhZpjslSRUTvNMvOP(ref LKkCefQaouzYdhNsoxzRCBjLoPDE.THVRNIQaNVPqbXLmtRcqogAtlnGC A_1)
	{
		this.uuauIZaVyjtUOPkuEUasBTziGYSd = ((A_1.uuauIZaVyjtUOPkuEUasBTziGYSd == IntPtr.Zero) ? null : Marshal.PtrToStringAnsi(A_1.uuauIZaVyjtUOPkuEUasBTziGYSd));
		this.GZGnIWNBFutKztxiKWLoONnJTPqx = ((A_1.GZGnIWNBFutKztxiKWLoONnJTPqx == IntPtr.Zero) ? null : Marshal.PtrToStringAnsi(A_1.GZGnIWNBFutKztxiKWLoONnJTPqx));
	}

	// Token: 0x040017B3 RID: 6067
	public string uuauIZaVyjtUOPkuEUasBTziGYSd;

	// Token: 0x040017B4 RID: 6068
	public string GZGnIWNBFutKztxiKWLoONnJTPqx;

	// Token: 0x0200017C RID: 380
	internal struct THVRNIQaNVPqbXLmtRcqogAtlnGC
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x000092DC File Offset: 0x000074DC
		internal void hvmNEzBKDufQkPiFbbcooHzEIAls()
		{
			if (this.uuauIZaVyjtUOPkuEUasBTziGYSd != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.uuauIZaVyjtUOPkuEUasBTziGYSd);
			}
			if (this.GZGnIWNBFutKztxiKWLoONnJTPqx != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.GZGnIWNBFutKztxiKWLoONnJTPqx);
			}
		}

		// Token: 0x040017B5 RID: 6069
		public IntPtr uuauIZaVyjtUOPkuEUasBTziGYSd;

		// Token: 0x040017B6 RID: 6070
		public IntPtr GZGnIWNBFutKztxiKWLoONnJTPqx;
	}
}
