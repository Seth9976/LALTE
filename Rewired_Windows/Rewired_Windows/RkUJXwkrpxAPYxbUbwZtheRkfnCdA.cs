using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

// Token: 0x02000212 RID: 530
internal class RkUJXwkrpxAPYxbUbwZtheRkfnCdA : pfEkINwKGJZTmlVgLWoXJJevscQy<amBowIRTFQpnomDHUFQQcFpKYfjUA, AtBVtuejLGoDvcvaMmuUgIQLhxeM>
{
	// Token: 0x06000D8E RID: 3470 RVA: 0x0003228C File Offset: 0x0003048C
	static RkUJXwkrpxAPYxbUbwZtheRkfnCdA()
	{
		foreach (object obj in Enum.GetValues(typeof(yROcrJgrNvGcsuRuIiLFMlxWMzwUA)))
		{
			RkUJXwkrpxAPYxbUbwZtheRkfnCdA.PnuucTJQSdqkMLOyEweGFSzMdUxW.Add((yROcrJgrNvGcsuRuIiLFMlxWMzwUA)obj);
		}
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0000A2B7 File Offset: 0x000084B7
	public RkUJXwkrpxAPYxbUbwZtheRkfnCdA()
	{
		this.OnCiFuASZIZjAFAiBvcXezkntcwh = new List<yROcrJgrNvGcsuRuIiLFMlxWMzwUA>(16);
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0000A2CC File Offset: 0x000084CC
	public List<yROcrJgrNvGcsuRuIiLFMlxWMzwUA> PAdJRAGXaQWqNZiTXUJWXmxTAKqo
	{
		get
		{
			return RkUJXwkrpxAPYxbUbwZtheRkfnCdA.PnuucTJQSdqkMLOyEweGFSzMdUxW;
		}
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06000D91 RID: 3473 RVA: 0x0000A2D3 File Offset: 0x000084D3
	// (set) Token: 0x06000D92 RID: 3474 RVA: 0x0000A2DB File Offset: 0x000084DB
	public List<yROcrJgrNvGcsuRuIiLFMlxWMzwUA> OnCiFuASZIZjAFAiBvcXezkntcwh { get; private set; }

	// Token: 0x06000D93 RID: 3475 RVA: 0x0000A2E4 File Offset: 0x000084E4
	public bool XjgkbaiJeTuuQVcppLfNLFnxOBVd(yROcrJgrNvGcsuRuIiLFMlxWMzwUA A_1)
	{
		return this.OnCiFuASZIZjAFAiBvcXezkntcwh.Contains(A_1);
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x00032304 File Offset: 0x00030504
	public void Update(AtBVtuejLGoDvcvaMmuUgIQLhxeM A_1)
	{
		if (A_1.PwQWouzoMzeUmHqowzlyNnXYpnbrA == yROcrJgrNvGcsuRuIiLFMlxWMzwUA.Unknown)
		{
			return;
		}
		bool flag = this.XjgkbaiJeTuuQVcppLfNLFnxOBVd(A_1.PwQWouzoMzeUmHqowzlyNnXYpnbrA);
		if (A_1.XjgkbaiJeTuuQVcppLfNLFnxOBVd && !flag)
		{
			this.OnCiFuASZIZjAFAiBvcXezkntcwh.Add(A_1.PwQWouzoMzeUmHqowzlyNnXYpnbrA);
			return;
		}
		if (A_1.ytwbEDTvSXAiNIruxwtXFeBuBNthb && flag)
		{
			this.OnCiFuASZIZjAFAiBvcXezkntcwh.Remove(A_1.PwQWouzoMzeUmHqowzlyNnXYpnbrA);
		}
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x00032368 File Offset: 0x00030568
	public unsafe void MarshalFrom(IntPtr A_1)
	{
		this.OnCiFuASZIZjAFAiBvcXezkntcwh.Clear();
		amBowIRTFQpnomDHUFQQcFpKYfjUA* ptr = (amBowIRTFQpnomDHUFQQcFpKYfjUA*)(void*)A_1;
		AtBVtuejLGoDvcvaMmuUgIQLhxeM atBVtuejLGoDvcvaMmuUgIQLhxeM = default(AtBVtuejLGoDvcvaMmuUgIQLhxeM);
		byte* ptr2 = &ptr->PzVctHeeeyrdnVdljxqBQYSyxzfS.FmbBGUjwJSKwzLJZArFdobhqltUF;
		for (int i = 0; i < 256; i++)
		{
			atBVtuejLGoDvcvaMmuUgIQLhxeM.aTiQeuRqzZaRfkePlNPiwcJCOcvM = i;
			atBVtuejLGoDvcvaMmuUgIQLhxeM.YrgAYpAZDOaABbrREYaBPPjtMBtBA = (int)ptr2[i];
			if (atBVtuejLGoDvcvaMmuUgIQLhxeM.XjgkbaiJeTuuQVcppLfNLFnxOBVd)
			{
				this.OnCiFuASZIZjAFAiBvcXezkntcwh.Add(atBVtuejLGoDvcvaMmuUgIQLhxeM.PwQWouzoMzeUmHqowzlyNnXYpnbrA);
			}
		}
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x0000A2F2 File Offset: 0x000084F2
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format(CultureInfo.InvariantCulture, "PressedKeys: {0}", new object[] { ZiNOaFrniKUMktGdWABLCwLpDOLWA.KkhfMhigmwqOdGFoCBAsYUOMwehhB(",", this.OnCiFuASZIZjAFAiBvcXezkntcwh) });
	}

	// Token: 0x04002871 RID: 10353
	private static readonly List<yROcrJgrNvGcsuRuIiLFMlxWMzwUA> PnuucTJQSdqkMLOyEweGFSzMdUxW = new List<yROcrJgrNvGcsuRuIiLFMlxWMzwUA>(256);

	// Token: 0x04002872 RID: 10354
	[CompilerGenerated]
	private List<yROcrJgrNvGcsuRuIiLFMlxWMzwUA> fYZhCQrmPeuXRDTqoSJgKoGZcXcGA;
}
