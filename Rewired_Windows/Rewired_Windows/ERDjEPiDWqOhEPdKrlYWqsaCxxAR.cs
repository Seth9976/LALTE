using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;

// Token: 0x020001A4 RID: 420
internal class ERDjEPiDWqOhEPdKrlYWqsaCxxAR
{
	// Token: 0x06000CC6 RID: 3270 RVA: 0x00009E59 File Offset: 0x00008059
	public ERDjEPiDWqOhEPdKrlYWqsaCxxAR()
	{
		this.nAlktvKnOdUBWGQLNINBACMNUfDN = new ERDjEPiDWqOhEPdKrlYWqsaCxxAR.jnSPzxYkexfrXalICcanosdkTSss(ERDjEPiDWqOhEPdKrlYWqsaCxxAR.eaRgxbCTUFGjVOQbvtHwZJlGWnlg);
		this.hIAPWzAJWixKnVqWnLlNGUAnoXLc = Marshal.GetFunctionPointerForDelegate(this.nAlktvKnOdUBWGQLNINBACMNUfDN);
		this.NDqRIoAEaQsgGMUHNHquNagcgBPo = new List<upppUDeyKzQblcJhAwBIYmxnRoQL>();
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00009E8F File Offset: 0x0000808F
	public IntPtr lAZLwWFlntmBotgaWznQtlHJlPXv
	{
		get
		{
			return this.hIAPWzAJWixKnVqWnLlNGUAnoXLc;
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00009E97 File Offset: 0x00008097
	// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x00009E9F File Offset: 0x0000809F
	public List<upppUDeyKzQblcJhAwBIYmxnRoQL> NDqRIoAEaQsgGMUHNHquNagcgBPo { get; private set; }

	// Token: 0x06000CCA RID: 3274 RVA: 0x00030588 File Offset: 0x0002E788
	[MonoPInvokeCallback(typeof(ERDjEPiDWqOhEPdKrlYWqsaCxxAR.jnSPzxYkexfrXalICcanosdkTSss))]
	private unsafe static int eaRgxbCTUFGjVOQbvtHwZJlGWnlg(void* A_0, IntPtr A_1)
	{
		uint num = (uint)A_1.ToInt32();
		ERDjEPiDWqOhEPdKrlYWqsaCxxAR erdjEPiDWqOhEPdKrlYWqsaCxxAR;
		if (!ObjectInstanceTracker.Default.TryGetInstance<ERDjEPiDWqOhEPdKrlYWqsaCxxAR>(num, out erdjEPiDWqOhEPdKrlYWqsaCxxAR))
		{
			return 1;
		}
		upppUDeyKzQblcJhAwBIYmxnRoQL upppUDeyKzQblcJhAwBIYmxnRoQL = new upppUDeyKzQblcJhAwBIYmxnRoQL();
		upppUDeyKzQblcJhAwBIYmxnRoQL.FsYSqEKqERQmhZpjslSRUTvNMvOP(ref *(upppUDeyKzQblcJhAwBIYmxnRoQL.QNqEzgCYELXQlSlgNbtfFUqcNDUIb*)A_0);
		erdjEPiDWqOhEPdKrlYWqsaCxxAR.NDqRIoAEaQsgGMUHNHquNagcgBPo.Add(upppUDeyKzQblcJhAwBIYmxnRoQL);
		return 1;
	}

	// Token: 0x04001D8D RID: 7565
	private readonly IntPtr hIAPWzAJWixKnVqWnLlNGUAnoXLc;

	// Token: 0x04001D8E RID: 7566
	private readonly ERDjEPiDWqOhEPdKrlYWqsaCxxAR.jnSPzxYkexfrXalICcanosdkTSss nAlktvKnOdUBWGQLNINBACMNUfDN;

	// Token: 0x04001D8F RID: 7567
	[CompilerGenerated]
	private List<upppUDeyKzQblcJhAwBIYmxnRoQL> tYVnIFmTyjHNGedarwOHzfuanDWP;

	// Token: 0x020001A5 RID: 421
	// (Invoke) Token: 0x06000CCC RID: 3276
	[UnmanagedFunctionPointer(3)]
	private unsafe delegate int jnSPzxYkexfrXalICcanosdkTSss(void* deviceInstance, IntPtr data);
}
