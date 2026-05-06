using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;

// Token: 0x020001A0 RID: 416
internal class lyVqfnCLHMMsjuWmsuHOvDWOCpSX
{
	// Token: 0x06000CB4 RID: 3252 RVA: 0x00009DBB File Offset: 0x00007FBB
	public lyVqfnCLHMMsjuWmsuHOvDWOCpSX()
	{
		this.nAlktvKnOdUBWGQLNINBACMNUfDN = new lyVqfnCLHMMsjuWmsuHOvDWOCpSX.mssFsZkXKkOQxdLjwIpWMpKcTCpl(lyVqfnCLHMMsjuWmsuHOvDWOCpSX.tkkzxtddinDgCiMnAECqbpzKScoK);
		this.hIAPWzAJWixKnVqWnLlNGUAnoXLc = Marshal.GetFunctionPointerForDelegate(this.nAlktvKnOdUBWGQLNINBACMNUfDN);
		this.TmHkDduWcdTdTolTrozYRHVDebXM = new List<sSfAUCQyPLEpnZegDeWYynqrLhyT>();
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x00009DF1 File Offset: 0x00007FF1
	public IntPtr lAZLwWFlntmBotgaWznQtlHJlPXv
	{
		get
		{
			return this.hIAPWzAJWixKnVqWnLlNGUAnoXLc;
		}
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00009DF9 File Offset: 0x00007FF9
	// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x00009E01 File Offset: 0x00008001
	public List<sSfAUCQyPLEpnZegDeWYynqrLhyT> TmHkDduWcdTdTolTrozYRHVDebXM { get; private set; }

	// Token: 0x06000CB8 RID: 3256 RVA: 0x00030508 File Offset: 0x0002E708
	[MonoPInvokeCallback(typeof(lyVqfnCLHMMsjuWmsuHOvDWOCpSX.mssFsZkXKkOQxdLjwIpWMpKcTCpl))]
	private unsafe static int tkkzxtddinDgCiMnAECqbpzKScoK(void* A_0, IntPtr A_1)
	{
		uint num = (uint)A_1.ToInt32();
		lyVqfnCLHMMsjuWmsuHOvDWOCpSX lyVqfnCLHMMsjuWmsuHOvDWOCpSX;
		if (!ObjectInstanceTracker.Default.TryGetInstance<lyVqfnCLHMMsjuWmsuHOvDWOCpSX>(num, out lyVqfnCLHMMsjuWmsuHOvDWOCpSX))
		{
			return 1;
		}
		sSfAUCQyPLEpnZegDeWYynqrLhyT sSfAUCQyPLEpnZegDeWYynqrLhyT = new sSfAUCQyPLEpnZegDeWYynqrLhyT((IntPtr)A_0);
		lyVqfnCLHMMsjuWmsuHOvDWOCpSX.TmHkDduWcdTdTolTrozYRHVDebXM.Add(sSfAUCQyPLEpnZegDeWYynqrLhyT);
		return 1;
	}

	// Token: 0x04001D87 RID: 7559
	private readonly IntPtr hIAPWzAJWixKnVqWnLlNGUAnoXLc;

	// Token: 0x04001D88 RID: 7560
	private readonly lyVqfnCLHMMsjuWmsuHOvDWOCpSX.mssFsZkXKkOQxdLjwIpWMpKcTCpl nAlktvKnOdUBWGQLNINBACMNUfDN;

	// Token: 0x04001D89 RID: 7561
	[CompilerGenerated]
	private List<sSfAUCQyPLEpnZegDeWYynqrLhyT> GzAccBUkJOeerrjCdIYmHoLDlTofA;

	// Token: 0x020001A1 RID: 417
	// (Invoke) Token: 0x06000CBA RID: 3258
	[UnmanagedFunctionPointer(3)]
	private unsafe delegate int mssFsZkXKkOQxdLjwIpWMpKcTCpl(void* deviceInstance, IntPtr data);
}
