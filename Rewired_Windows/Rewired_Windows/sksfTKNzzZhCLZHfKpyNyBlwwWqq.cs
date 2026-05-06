using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;

// Token: 0x020001A2 RID: 418
internal class sksfTKNzzZhCLZHfKpyNyBlwwWqq
{
	// Token: 0x06000CBD RID: 3261 RVA: 0x00009E0A File Offset: 0x0000800A
	public sksfTKNzzZhCLZHfKpyNyBlwwWqq()
	{
		this.nAlktvKnOdUBWGQLNINBACMNUfDN = new sksfTKNzzZhCLZHfKpyNyBlwwWqq.BOLoENKvHYivbaLDEpMufghtBCuf(sksfTKNzzZhCLZHfKpyNyBlwwWqq.aTtsfBcEwqRBGnNsXUKbhfXwukSF);
		this.hIAPWzAJWixKnVqWnLlNGUAnoXLc = Marshal.GetFunctionPointerForDelegate(this.nAlktvKnOdUBWGQLNINBACMNUfDN);
		this.WNtIxIvUztAYJzWRfEkvsfczInZaA = new List<yddwGWVyTZQqbsEZnaSatmDgbWDi>();
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00009E40 File Offset: 0x00008040
	public IntPtr lAZLwWFlntmBotgaWznQtlHJlPXv
	{
		get
		{
			return this.hIAPWzAJWixKnVqWnLlNGUAnoXLc;
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00009E48 File Offset: 0x00008048
	// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x00009E50 File Offset: 0x00008050
	public List<yddwGWVyTZQqbsEZnaSatmDgbWDi> WNtIxIvUztAYJzWRfEkvsfczInZaA { get; private set; }

	// Token: 0x06000CC1 RID: 3265 RVA: 0x00030548 File Offset: 0x0002E748
	[MonoPInvokeCallback(typeof(sksfTKNzzZhCLZHfKpyNyBlwwWqq.BOLoENKvHYivbaLDEpMufghtBCuf))]
	private unsafe static int aTtsfBcEwqRBGnNsXUKbhfXwukSF(void* A_0, IntPtr A_1)
	{
		uint num = (uint)A_1.ToInt32();
		sksfTKNzzZhCLZHfKpyNyBlwwWqq sksfTKNzzZhCLZHfKpyNyBlwwWqq;
		if (!ObjectInstanceTracker.Default.TryGetInstance<sksfTKNzzZhCLZHfKpyNyBlwwWqq>(num, out sksfTKNzzZhCLZHfKpyNyBlwwWqq))
		{
			return 1;
		}
		yddwGWVyTZQqbsEZnaSatmDgbWDi yddwGWVyTZQqbsEZnaSatmDgbWDi = new yddwGWVyTZQqbsEZnaSatmDgbWDi();
		yddwGWVyTZQqbsEZnaSatmDgbWDi.FsYSqEKqERQmhZpjslSRUTvNMvOP(ref *(yddwGWVyTZQqbsEZnaSatmDgbWDi.vyZGQYBaVeFpUgzSfyMacGfnXMiZ*)A_0);
		sksfTKNzzZhCLZHfKpyNyBlwwWqq.WNtIxIvUztAYJzWRfEkvsfczInZaA.Add(yddwGWVyTZQqbsEZnaSatmDgbWDi);
		return 1;
	}

	// Token: 0x04001D8A RID: 7562
	private readonly IntPtr hIAPWzAJWixKnVqWnLlNGUAnoXLc;

	// Token: 0x04001D8B RID: 7563
	private readonly sksfTKNzzZhCLZHfKpyNyBlwwWqq.BOLoENKvHYivbaLDEpMufghtBCuf nAlktvKnOdUBWGQLNINBACMNUfDN;

	// Token: 0x04001D8C RID: 7564
	[CompilerGenerated]
	private List<yddwGWVyTZQqbsEZnaSatmDgbWDi> rKTNjIvubBDcRNmeccBeBaWdgCNq;

	// Token: 0x020001A3 RID: 419
	// (Invoke) Token: 0x06000CC3 RID: 3267
	[UnmanagedFunctionPointer(3)]
	private unsafe delegate int BOLoENKvHYivbaLDEpMufghtBCuf(void* deviceInstance, IntPtr data);
}
