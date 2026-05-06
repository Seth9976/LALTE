using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;

// Token: 0x020001A8 RID: 424
internal class zjDFwZcDygFbsWEGhMprmeoZBnUq
{
	// Token: 0x06000CD8 RID: 3288 RVA: 0x00009EF7 File Offset: 0x000080F7
	public zjDFwZcDygFbsWEGhMprmeoZBnUq()
	{
		this.nAlktvKnOdUBWGQLNINBACMNUfDN = new zjDFwZcDygFbsWEGhMprmeoZBnUq.eoMaDClRNWxnkGQqLdUhQnLGPFSq(zjDFwZcDygFbsWEGhMprmeoZBnUq.hDyVbqZNqAFCbRRZTebvsLDgRjal);
		this.hIAPWzAJWixKnVqWnLlNGUAnoXLc = Marshal.GetFunctionPointerForDelegate(this.nAlktvKnOdUBWGQLNINBACMNUfDN);
		this.hPMFhorXBSREuDWrYQrwespNBwaF = new List<FNtRhiSCirDcdfOZTMTcvKPZAaFl>();
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00009F2D File Offset: 0x0000812D
	public IntPtr lAZLwWFlntmBotgaWznQtlHJlPXv
	{
		get
		{
			return this.hIAPWzAJWixKnVqWnLlNGUAnoXLc;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000CDA RID: 3290 RVA: 0x00009F35 File Offset: 0x00008135
	// (set) Token: 0x06000CDB RID: 3291 RVA: 0x00009F3D File Offset: 0x0000813D
	public List<FNtRhiSCirDcdfOZTMTcvKPZAaFl> hPMFhorXBSREuDWrYQrwespNBwaF { get; private set; }

	// Token: 0x06000CDC RID: 3292 RVA: 0x00030608 File Offset: 0x0002E808
	[MonoPInvokeCallback(typeof(zjDFwZcDygFbsWEGhMprmeoZBnUq.eoMaDClRNWxnkGQqLdUhQnLGPFSq))]
	private unsafe static int hDyVbqZNqAFCbRRZTebvsLDgRjal(void* A_0, IntPtr A_1)
	{
		uint num = (uint)A_1.ToInt32();
		zjDFwZcDygFbsWEGhMprmeoZBnUq zjDFwZcDygFbsWEGhMprmeoZBnUq;
		if (!ObjectInstanceTracker.Default.TryGetInstance<zjDFwZcDygFbsWEGhMprmeoZBnUq>(num, out zjDFwZcDygFbsWEGhMprmeoZBnUq))
		{
			return 1;
		}
		FNtRhiSCirDcdfOZTMTcvKPZAaFl fntRhiSCirDcdfOZTMTcvKPZAaFl = new FNtRhiSCirDcdfOZTMTcvKPZAaFl();
		fntRhiSCirDcdfOZTMTcvKPZAaFl.FsYSqEKqERQmhZpjslSRUTvNMvOP(ref *(FNtRhiSCirDcdfOZTMTcvKPZAaFl.FOcudPKAMTQmihOepinKWMzKGPaeA*)A_0);
		zjDFwZcDygFbsWEGhMprmeoZBnUq.hPMFhorXBSREuDWrYQrwespNBwaF.Add(fntRhiSCirDcdfOZTMTcvKPZAaFl);
		return 1;
	}

	// Token: 0x04001D93 RID: 7571
	private readonly IntPtr hIAPWzAJWixKnVqWnLlNGUAnoXLc;

	// Token: 0x04001D94 RID: 7572
	private readonly zjDFwZcDygFbsWEGhMprmeoZBnUq.eoMaDClRNWxnkGQqLdUhQnLGPFSq nAlktvKnOdUBWGQLNINBACMNUfDN;

	// Token: 0x04001D95 RID: 7573
	[CompilerGenerated]
	private List<FNtRhiSCirDcdfOZTMTcvKPZAaFl> ejHDsisYYFtQKAzNoGFyjBUmfPOm;

	// Token: 0x020001A9 RID: 425
	// (Invoke) Token: 0x06000CDE RID: 3294
	[UnmanagedFunctionPointer(3)]
	private unsafe delegate int eoMaDClRNWxnkGQqLdUhQnLGPFSq(void* deviceInstance, IntPtr data);
}
