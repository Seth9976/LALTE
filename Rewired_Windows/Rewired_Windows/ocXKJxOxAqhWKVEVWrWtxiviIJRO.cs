using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;

// Token: 0x020001A6 RID: 422
internal class ocXKJxOxAqhWKVEVWrWtxiviIJRO
{
	// Token: 0x06000CCF RID: 3279 RVA: 0x00009EA8 File Offset: 0x000080A8
	public ocXKJxOxAqhWKVEVWrWtxiviIJRO()
	{
		this.nAlktvKnOdUBWGQLNINBACMNUfDN = new ocXKJxOxAqhWKVEVWrWtxiviIJRO.kpOypMCsjMKbnrupthSNgqaFFQKE(ocXKJxOxAqhWKVEVWrWtxiviIJRO.BKdOZlRyYBuCdxNJNWKJgVavxdvD);
		this.hIAPWzAJWixKnVqWnLlNGUAnoXLc = Marshal.GetFunctionPointerForDelegate(this.nAlktvKnOdUBWGQLNINBACMNUfDN);
		this.HAbGnbQXGQCsufWjqCXLoCxXhhSd = new List<dmFmUhnOBPlNzWSYSjLqOJqOKUQi>();
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00009EDE File Offset: 0x000080DE
	public IntPtr lAZLwWFlntmBotgaWznQtlHJlPXv
	{
		get
		{
			return this.hIAPWzAJWixKnVqWnLlNGUAnoXLc;
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00009EE6 File Offset: 0x000080E6
	// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x00009EEE File Offset: 0x000080EE
	public List<dmFmUhnOBPlNzWSYSjLqOJqOKUQi> HAbGnbQXGQCsufWjqCXLoCxXhhSd { get; private set; }

	// Token: 0x06000CD3 RID: 3283 RVA: 0x000305C8 File Offset: 0x0002E7C8
	[MonoPInvokeCallback(typeof(ocXKJxOxAqhWKVEVWrWtxiviIJRO.kpOypMCsjMKbnrupthSNgqaFFQKE))]
	private unsafe static int BKdOZlRyYBuCdxNJNWKJgVavxdvD(void* A_0, IntPtr A_1)
	{
		uint num = (uint)A_1.ToInt32();
		ocXKJxOxAqhWKVEVWrWtxiviIJRO ocXKJxOxAqhWKVEVWrWtxiviIJRO;
		if (!ObjectInstanceTracker.Default.TryGetInstance<ocXKJxOxAqhWKVEVWrWtxiviIJRO>(num, out ocXKJxOxAqhWKVEVWrWtxiviIJRO))
		{
			return 1;
		}
		dmFmUhnOBPlNzWSYSjLqOJqOKUQi dmFmUhnOBPlNzWSYSjLqOJqOKUQi = new dmFmUhnOBPlNzWSYSjLqOJqOKUQi();
		dmFmUhnOBPlNzWSYSjLqOJqOKUQi.FsYSqEKqERQmhZpjslSRUTvNMvOP(ref *(dmFmUhnOBPlNzWSYSjLqOJqOKUQi.DzzudlgUnDvyDLrPlIHsfcpEdRSy*)A_0);
		ocXKJxOxAqhWKVEVWrWtxiviIJRO.HAbGnbQXGQCsufWjqCXLoCxXhhSd.Add(dmFmUhnOBPlNzWSYSjLqOJqOKUQi);
		return 1;
	}

	// Token: 0x04001D90 RID: 7568
	private readonly IntPtr hIAPWzAJWixKnVqWnLlNGUAnoXLc;

	// Token: 0x04001D91 RID: 7569
	private readonly ocXKJxOxAqhWKVEVWrWtxiviIJRO.kpOypMCsjMKbnrupthSNgqaFFQKE nAlktvKnOdUBWGQLNINBACMNUfDN;

	// Token: 0x04001D92 RID: 7570
	[CompilerGenerated]
	private List<dmFmUhnOBPlNzWSYSjLqOJqOKUQi> JBYBlzPPhNIwnOrfCCgakPbLgyOd;

	// Token: 0x020001A7 RID: 423
	// (Invoke) Token: 0x06000CD5 RID: 3285
	[UnmanagedFunctionPointer(3)]
	private unsafe delegate int kpOypMCsjMKbnrupthSNgqaFFQKE(void* deviceInstance, IntPtr data);
}
