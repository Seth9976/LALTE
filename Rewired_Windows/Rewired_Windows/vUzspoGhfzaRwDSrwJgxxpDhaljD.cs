using System;

// Token: 0x02000146 RID: 326
internal struct vUzspoGhfzaRwDSrwJgxxpDhaljD
{
	// Token: 0x06000B06 RID: 2822 RVA: 0x0002D31C File Offset: 0x0002B51C
	internal unsafe vUzspoGhfzaRwDSrwJgxxpDhaljD(ref yFgBvddnftZHGlAoIfCrwdJMTGiR A_1, oCVgjbpDldeCzUzhdSWSRxeJaSNJ A_2)
	{
		this.GxGoTcruYpNTnHAnldDgcedNguivA = A_1.vRHQmedZLGkkgFWaowbbLgpPTfwh.GxGoTcruYpNTnHAnldDgcedNguivA;
		this.ZsdBUlOfQXivIHVYWEnGKnsjevCO = A_1.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.VJarVWmSSTNSipkIxvegcZuzAqvc.ZsdBUlOfQXivIHVYWEnGKnsjevCO;
		this.ydzpriziaDiFQAxdCiVVqkWaBBnjA = A_1.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.VJarVWmSSTNSipkIxvegcZuzAqvc.FeGNrEinIenDryepMYQRZKUDRGpm;
		this.bveufpypVTVPcvKHuBnNAvploMKGb = this.ZsdBUlOfQXivIHVYWEnGKnsjevCO * this.ydzpriziaDiFQAxdCiVVqkWaBBnjA;
		if (this.bveufpypVTVPcvKHuBnNAvploMKGb > 0)
		{
			fixed (int* ptr = &A_1.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.VJarVWmSSTNSipkIxvegcZuzAqvc.mNMgBDYQcedILjGZvqjjbjmRUhKh)
			{
				void* ptr2 = (void*)ptr;
				this.cQlBsYfKfrPfSmhvEAmVWrDfchrd = A_2.cYNdcYIKkhRNrLhcVGWXnPGqABrWA((uint)this.bveufpypVTVPcvKHuBnNAvploMKGb, ptr2);
			}
			return;
		}
		this.cQlBsYfKfrPfSmhvEAmVWrDfchrd = IntPtr.Zero;
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00008FB3 File Offset: 0x000071B3
	internal bool mfzThJBopfpfZsHnazMrDDYERenR
	{
		get
		{
			return this.bveufpypVTVPcvKHuBnNAvploMKGb > 0 && this.cQlBsYfKfrPfSmhvEAmVWrDfchrd != IntPtr.Zero;
		}
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00008FD0 File Offset: 0x000071D0
	public IntPtr EwDuFkfVOuURtNVWGOLWZWeVJXQg
	{
		get
		{
			return this.cQlBsYfKfrPfSmhvEAmVWrDfchrd;
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00008FD8 File Offset: 0x000071D8
	public int moMDVoRVOLbjyXgyKaFXBxCYVhIh
	{
		get
		{
			return this.bveufpypVTVPcvKHuBnNAvploMKGb;
		}
	}

	// Token: 0x040009D1 RID: 2513
	public IntPtr GxGoTcruYpNTnHAnldDgcedNguivA;

	// Token: 0x040009D2 RID: 2514
	private IntPtr cQlBsYfKfrPfSmhvEAmVWrDfchrd;

	// Token: 0x040009D3 RID: 2515
	private int bveufpypVTVPcvKHuBnNAvploMKGb;

	// Token: 0x040009D4 RID: 2516
	public int ZsdBUlOfQXivIHVYWEnGKnsjevCO;

	// Token: 0x040009D5 RID: 2517
	public int ydzpriziaDiFQAxdCiVVqkWaBBnjA;
}
