using System;
using System.Runtime.InteropServices;

// Token: 0x0200012B RID: 299
internal class oCVgjbpDldeCzUzhdSWSRxeJaSNJ : IDisposable
{
	// Token: 0x06000AB3 RID: 2739 RVA: 0x0002C490 File Offset: 0x0002A690
	public oCVgjbpDldeCzUzhdSWSRxeJaSNJ(uint A_1)
	{
		if (A_1 == 0U)
		{
			throw new Exception("size must be > 0!");
		}
		this.obMmHiIkNKZgcBKYqCrkfyVvPSwbA = A_1;
		this.jLubKNLsGVGkgRFELqtQXuQAonn = 0;
		try
		{
			this.NATaqIzpkqprdygIkjebGYTSiUUk = Marshal.AllocHGlobal((int)A_1);
			if (this.NATaqIzpkqprdygIkjebGYTSiUUk == IntPtr.Zero)
			{
				throw new Exception("Could not allocate native memory.");
			}
		}
		catch
		{
			throw;
		}
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0002C500 File Offset: 0x0002A700
	public unsafe IntPtr cYNdcYIKkhRNrLhcVGWXnPGqABrWA(uint A_1, void* A_2)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return IntPtr.Zero;
		}
		if (A_1 == 0U)
		{
			return IntPtr.Zero;
		}
		if (A_1 > this.obMmHiIkNKZgcBKYqCrkfyVvPSwbA)
		{
			return IntPtr.Zero;
		}
		if ((long)this.jLubKNLsGVGkgRFELqtQXuQAonn + (long)((ulong)A_1) >= (long)((ulong)this.obMmHiIkNKZgcBKYqCrkfyVvPSwbA))
		{
			this.jLubKNLsGVGkgRFELqtQXuQAonn = 0;
		}
		IntPtr intPtr = new IntPtr(this.NATaqIzpkqprdygIkjebGYTSiUUk.ToInt64() + (long)this.jLubKNLsGVGkgRFELqtQXuQAonn);
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek(intPtr, (IntPtr)A_2, (int)A_1);
		this.jLubKNLsGVGkgRFELqtQXuQAonn += (int)A_1;
		return intPtr;
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x00008CDE File Offset: 0x00006EDE
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x0002C584 File Offset: 0x0002A784
	protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
	{
		try
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00008CED File Offset: 0x00006EED
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		if (this.NATaqIzpkqprdygIkjebGYTSiUUk != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(this.NATaqIzpkqprdygIkjebGYTSiUUk);
		}
	}

	// Token: 0x04000937 RID: 2359
	private int jLubKNLsGVGkgRFELqtQXuQAonn;

	// Token: 0x04000938 RID: 2360
	private uint obMmHiIkNKZgcBKYqCrkfyVvPSwbA;

	// Token: 0x04000939 RID: 2361
	private IntPtr NATaqIzpkqprdygIkjebGYTSiUUk;

	// Token: 0x0400093A RID: 2362
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}
