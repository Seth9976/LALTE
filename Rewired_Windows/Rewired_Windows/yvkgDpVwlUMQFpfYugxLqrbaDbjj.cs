using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x02000185 RID: 389
internal class yvkgDpVwlUMQFpfYugxLqrbaDbjj : nmBvlRKujZylyJOlqzJLNaEIFVud
{
	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00009461 File Offset: 0x00007661
	// (set) Token: 0x06000B89 RID: 2953 RVA: 0x00009469 File Offset: 0x00007669
	public int xqaWrdFRNnfdeXfQHYQtKaOwUPYd { get; set; }

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00009472 File Offset: 0x00007672
	// (set) Token: 0x06000B8B RID: 2955 RVA: 0x0000947A File Offset: 0x0000767A
	public int QkXbkEerRqUCNbOXbcTEhkTGPwFJ { get; set; }

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00009483 File Offset: 0x00007683
	// (set) Token: 0x06000B8D RID: 2957 RVA: 0x0000948B File Offset: 0x0000768B
	public int jsLEIxIFRvyRGsVYmooFfCcibsLGB { get; set; }

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00009494 File Offset: 0x00007694
	// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0000949C File Offset: 0x0000769C
	public int[] ORBaSIlAicWmAjliTAoVSdYpntlX { get; set; }

	// Token: 0x06000B90 RID: 2960 RVA: 0x0002E798 File Offset: 0x0002C998
	protected unsafe override nmBvlRKujZylyJOlqzJLNaEIFVud muxciiESWqVcwNzvpaHwPiApbRGV(int A_1, IntPtr A_2)
	{
		if (A_1 != sizeof(SvUFtnivaDaGvujKNbcLmwCzbrrD))
		{
			return null;
		}
		this.xqaWrdFRNnfdeXfQHYQtKaOwUPYd = ((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)A_2)->nlAqNDzvSKrNwTaKzYGSFrBRTXkc;
		this.QkXbkEerRqUCNbOXbcTEhkTGPwFJ = ((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)A_2)->QkXbkEerRqUCNbOXbcTEhkTGPwFJ;
		this.jsLEIxIFRvyRGsVYmooFfCcibsLGB = ((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)A_2)->LiRiFrejkwZcUVFTSRZvIPRNpPhe;
		this.ORBaSIlAicWmAjliTAoVSdYpntlX = new int[this.jsLEIxIFRvyRGsVYmooFfCcibsLGB];
		int[] array;
		int* ptr;
		if ((array = this.ORBaSIlAicWmAjliTAoVSdYpntlX) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek((IntPtr)((void*)ptr), ((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)A_2)->lQaEOtFvVjMuADHiWuHnEMwLAabRA, this.ORBaSIlAicWmAjliTAoVSdYpntlX.Length * sizeof(SvUFtnivaDaGvujKNbcLmwCzbrrD));
		array = null;
		return this;
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x0002E83C File Offset: 0x0002CA3C
	internal unsafe override IntPtr dLsDqYFJohrCVZolZhvESvwFZlgx()
	{
		IntPtr intPtr = Marshal.AllocHGlobal(this.VFolonXzZkMvggjtauVfqdJZNzOT);
		((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)intPtr)->nlAqNDzvSKrNwTaKzYGSFrBRTXkc = this.xqaWrdFRNnfdeXfQHYQtKaOwUPYd;
		((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)intPtr)->QkXbkEerRqUCNbOXbcTEhkTGPwFJ = this.QkXbkEerRqUCNbOXbcTEhkTGPwFJ;
		((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)intPtr)->LiRiFrejkwZcUVFTSRZvIPRNpPhe = this.jsLEIxIFRvyRGsVYmooFfCcibsLGB;
		IntPtr intPtr2 = Marshal.AllocHGlobal(this.ORBaSIlAicWmAjliTAoVSdYpntlX.Length * 4);
		((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)intPtr)->lQaEOtFvVjMuADHiWuHnEMwLAabRA = intPtr2;
		int[] array;
		int* ptr;
		if ((array = this.ORBaSIlAicWmAjliTAoVSdYpntlX) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.eUZhIBQoxHVnmDpPtccEqPDGZkek(intPtr2, (IntPtr)((void*)ptr), this.ORBaSIlAicWmAjliTAoVSdYpntlX.Length * 4);
		array = null;
		return intPtr;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x000094A5 File Offset: 0x000076A5
	internal unsafe override void UzuwDNhCjiifwMHSdJoeoZyNoIRv(IntPtr A_1)
	{
		base.UzuwDNhCjiifwMHSdJoeoZyNoIRv(A_1);
		if (A_1 != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(((SvUFtnivaDaGvujKNbcLmwCzbrrD*)(void*)A_1)->lQaEOtFvVjMuADHiWuHnEMwLAabRA);
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000B93 RID: 2963 RVA: 0x000094CB File Offset: 0x000076CB
	public override int VFolonXzZkMvggjtauVfqdJZNzOT
	{
		get
		{
			return ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<SvUFtnivaDaGvujKNbcLmwCzbrrD>();
		}
	}

	// Token: 0x040017D3 RID: 6099
	[CompilerGenerated]
	private int MuFKmceSeXNdVkDUKoGlujrfofvP;

	// Token: 0x040017D4 RID: 6100
	[CompilerGenerated]
	private int vUTyCydiWRFAxRFZzSqnjfHqPCTh;

	// Token: 0x040017D5 RID: 6101
	[CompilerGenerated]
	private int HNrCGnjKIqDoxTTPwoAYMKoxrpQl;

	// Token: 0x040017D6 RID: 6102
	[CompilerGenerated]
	private int[] dNPhDqJBKVMfCqAFbPGtSQTGbqJU;
}
