using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x02000182 RID: 386
internal class bOaqhMENiDaOwUYlLtsdyojaeqckA : nmBvlRKujZylyJOlqzJLNaEIFVud
{
	// Token: 0x06000B70 RID: 2928 RVA: 0x0002DFDC File Offset: 0x0002C1DC
	protected unsafe override nmBvlRKujZylyJOlqzJLNaEIFVud muxciiESWqVcwNzvpaHwPiApbRGV(int A_1, IntPtr A_2)
	{
		if (A_1 <= 0 || A_1 % sizeof(RGTatVpVCPkiRYnUrgxBdkvyiBFCb) != 0)
		{
			return null;
		}
		int num = A_1 / sizeof(RGTatVpVCPkiRYnUrgxBdkvyiBFCb);
		this.sicLhQmphgxQdmstmCDDFAalApsU = new RGTatVpVCPkiRYnUrgxBdkvyiBFCb[num];
		RGTatVpVCPkiRYnUrgxBdkvyiBFCb[] array;
		RGTatVpVCPkiRYnUrgxBdkvyiBFCb* ptr;
		if ((array = this.sicLhQmphgxQdmstmCDDFAalApsU) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek((IntPtr)((void*)ptr), A_2, ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<RGTatVpVCPkiRYnUrgxBdkvyiBFCb>() * this.sicLhQmphgxQdmstmCDDFAalApsU.Length);
		array = null;
		return this;
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x0002E048 File Offset: 0x0002C248
	internal unsafe override IntPtr dLsDqYFJohrCVZolZhvESvwFZlgx()
	{
		if (this.VFolonXzZkMvggjtauVfqdJZNzOT == 0)
		{
			return IntPtr.Zero;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(this.VFolonXzZkMvggjtauVfqdJZNzOT);
		RGTatVpVCPkiRYnUrgxBdkvyiBFCb[] array;
		RGTatVpVCPkiRYnUrgxBdkvyiBFCb* ptr;
		if ((array = this.sicLhQmphgxQdmstmCDDFAalApsU) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek(intPtr, (IntPtr)((void*)ptr), ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<RGTatVpVCPkiRYnUrgxBdkvyiBFCb>() * this.sicLhQmphgxQdmstmCDDFAalApsU.Length);
		array = null;
		return intPtr;
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00009383 File Offset: 0x00007583
	// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0000938B File Offset: 0x0000758B
	public RGTatVpVCPkiRYnUrgxBdkvyiBFCb[] sicLhQmphgxQdmstmCDDFAalApsU { get; set; }

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00009394 File Offset: 0x00007594
	public unsafe override int VFolonXzZkMvggjtauVfqdJZNzOT
	{
		get
		{
			if (this.sicLhQmphgxQdmstmCDDFAalApsU == null)
			{
				return 0;
			}
			return this.sicLhQmphgxQdmstmCDDFAalApsU.Length * sizeof(RGTatVpVCPkiRYnUrgxBdkvyiBFCb);
		}
	}

	// Token: 0x040017CE RID: 6094
	[CompilerGenerated]
	private RGTatVpVCPkiRYnUrgxBdkvyiBFCb[] gqbLeUJAivMSHviVFcRPhtqnqrjzA;
}
