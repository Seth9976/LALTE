using System;
using System.Runtime.InteropServices;

// Token: 0x02000228 RID: 552
internal class nmBvlRKujZylyJOlqzJLNaEIFVud
{
	// Token: 0x06000DF4 RID: 3572 RVA: 0x00002746 File Offset: 0x00000946
	protected nmBvlRKujZylyJOlqzJLNaEIFVud()
	{
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0000A619 File Offset: 0x00008819
	internal nmBvlRKujZylyJOlqzJLNaEIFVud(int A_1, IntPtr A_2)
	{
		this.fkuIWKGgkyrjekkPugKpqpLgnGCB(A_1, A_2);
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x00032AB8 File Offset: 0x00030CB8
	private unsafe void fkuIWKGgkyrjekkPugKpqpLgnGCB(int A_1, IntPtr A_2)
	{
		this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA = A_1;
		if (this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA > 0 && A_2 != IntPtr.Zero)
		{
			this.YjadBOIlTiEaBVPOJePjmMblCvBY = new byte[A_1];
			byte[] array;
			byte* ptr;
			if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek((IntPtr)((void*)ptr), A_2, this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA);
			array = null;
		}
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0000A629 File Offset: 0x00008829
	protected virtual nmBvlRKujZylyJOlqzJLNaEIFVud muxciiESWqVcwNzvpaHwPiApbRGV(int A_1, IntPtr A_2)
	{
		this.fkuIWKGgkyrjekkPugKpqpLgnGCB(A_1, A_2);
		return this;
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0000A634 File Offset: 0x00008834
	internal virtual void UzuwDNhCjiifwMHSdJoeoZyNoIRv(IntPtr A_1)
	{
		if (A_1 != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(A_1);
		}
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x00032B20 File Offset: 0x00030D20
	internal unsafe virtual IntPtr dLsDqYFJohrCVZolZhvESvwFZlgx()
	{
		IntPtr intPtr = IntPtr.Zero;
		if (this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA > 0 && this.YjadBOIlTiEaBVPOJePjmMblCvBY != null)
		{
			intPtr = Marshal.AllocHGlobal(this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA);
			byte[] array;
			byte* ptr;
			if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek(intPtr, (IntPtr)((void*)ptr), this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA);
			array = null;
		}
		return intPtr;
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x00032B84 File Offset: 0x00030D84
	public unsafe \u0001 BeBHApDeHDhtmGvdDaIpItOCYRInA<\u0001>() where \u0001 : nmBvlRKujZylyJOlqzJLNaEIFVud, new()
	{
		if (base.GetType() == typeof(\u0001))
		{
			return (\u0001)((object)this);
		}
		if (base.GetType() == typeof(nmBvlRKujZylyJOlqzJLNaEIFVud))
		{
			byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
			void* ptr;
			if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = (void*)(&yjadBOIlTiEaBVPOJePjmMblCvBY[0]);
			}
			return (\u0001)((object)new \u0001().muxciiESWqVcwNzvpaHwPiApbRGV(this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA, (IntPtr)ptr));
		}
		return default(\u0001);
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0000A649 File Offset: 0x00008849
	public virtual int VFolonXzZkMvggjtauVfqdJZNzOT
	{
		get
		{
			return this.PVxreOHfLOwDWnmdtCCmdHmAqHQWA;
		}
	}

	// Token: 0x040028CF RID: 10447
	private int PVxreOHfLOwDWnmdtCCmdHmAqHQWA;

	// Token: 0x040028D0 RID: 10448
	private byte[] YjadBOIlTiEaBVPOJePjmMblCvBY;
}
