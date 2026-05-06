using System;
using System.Runtime.InteropServices;

// Token: 0x020000DF RID: 223
internal class OvADMGKjQGZyukYbBgfLLjfEkMno<\u0001> : IDisposable where \u0001 : struct
{
	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000816 RID: 2070 RVA: 0x00006F94 File Offset: 0x00005194
	public dduBHlJXUiGMCRwcBCxrhdRsxrypA IpiMDGasLbPHcsMbAkTPSVizsBiw
	{
		get
		{
			return this.YjadBOIlTiEaBVPOJePjmMblCvBY;
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000817 RID: 2071 RVA: 0x00006F9C File Offset: 0x0000519C
	public bool abluVSeMWbdfLuMBgHfoficAazyeb
	{
		get
		{
			return this.YjadBOIlTiEaBVPOJePjmMblCvBY != null && this.YjadBOIlTiEaBVPOJePjmMblCvBY.XgFPRsCpmytdcrGPbYuLYNronJrt != IntPtr.Zero;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000818 RID: 2072 RVA: 0x00006FBD File Offset: 0x000051BD
	// (set) Token: 0x06000819 RID: 2073 RVA: 0x000293A8 File Offset: 0x000275A8
	public unsafe \u0001 YrgAYpAZDOaABbrREYaBPPjtMBtBA
	{
		get
		{
			this.fsGuCNHttJbTvRnwCyFfeADohGeZ();
			return *(\u0001*)(void*)this.YjadBOIlTiEaBVPOJePjmMblCvBY.XgFPRsCpmytdcrGPbYuLYNronJrt;
		}
		set
		{
			this.fsGuCNHttJbTvRnwCyFfeADohGeZ();
			\u0001* ptr = &value;
			this.YjadBOIlTiEaBVPOJePjmMblCvBY.bxlaxIYLzMyGWhySzArSlnoYwYwg((IntPtr)((void*)ptr), OvADMGKjQGZyukYbBgfLLjfEkMno<\u0001>.UImLgfqeMmHqXlBmMnJNmWvLlcNV, OvADMGKjQGZyukYbBgfLLjfEkMno<\u0001>.UImLgfqeMmHqXlBmMnJNmWvLlcNV, 0, 0);
		}
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x00006FDA File Offset: 0x000051DA
	public OvADMGKjQGZyukYbBgfLLjfEkMno()
	{
		this.YjadBOIlTiEaBVPOJePjmMblCvBY = new dduBHlJXUiGMCRwcBCxrhdRsxrypA(OvADMGKjQGZyukYbBgfLLjfEkMno<\u0001>.UImLgfqeMmHqXlBmMnJNmWvLlcNV);
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00006FF2 File Offset: 0x000051F2
	private void NHybGFNXhzITVveHRybYWRkJSNZh()
	{
		if (this.YjadBOIlTiEaBVPOJePjmMblCvBY == null)
		{
			this.YjadBOIlTiEaBVPOJePjmMblCvBY.Dispose();
			this.YjadBOIlTiEaBVPOJePjmMblCvBY = null;
		}
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0000700E File Offset: 0x0000520E
	private void fsGuCNHttJbTvRnwCyFfeADohGeZ()
	{
		if (!this.abluVSeMWbdfLuMBgHfoficAazyeb)
		{
			throw new Exception("Memory not allocated.");
		}
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x00007023 File Offset: 0x00005223
	private void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (!this.LDjqokJOJrhElAAoIoTueElKaIfD)
		{
			if (A_1)
			{
				this.NHybGFNXhzITVveHRybYWRkJSNZh();
			}
			this.LDjqokJOJrhElAAoIoTueElKaIfD = true;
		}
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0000703D File Offset: 0x0000523D
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x04000829 RID: 2089
	private static readonly int UImLgfqeMmHqXlBmMnJNmWvLlcNV = Marshal.SizeOf(typeof(\u0001));

	// Token: 0x0400082A RID: 2090
	private dduBHlJXUiGMCRwcBCxrhdRsxrypA YjadBOIlTiEaBVPOJePjmMblCvBY;

	// Token: 0x0400082B RID: 2091
	private bool LDjqokJOJrhElAAoIoTueElKaIfD;
}
