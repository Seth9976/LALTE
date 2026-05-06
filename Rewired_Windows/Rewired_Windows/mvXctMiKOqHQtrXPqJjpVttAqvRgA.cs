using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x02000075 RID: 117
[DefaultMember("Item")]
internal sealed class mvXctMiKOqHQtrXPqJjpVttAqvRgA<\u0001> : IEnumerable<\u0001>, brdMZIkLgqroEAmFCjvANlpjTiNb<\u0001>, FCFFSYHQmfFFNzcppFiTvZKcbZYGA<\u0001>, IEnumerable
{
	// Token: 0x06000462 RID: 1122 RVA: 0x000048AD File Offset: 0x00002AAD
	public mvXctMiKOqHQtrXPqJjpVttAqvRgA()
	{
		this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb = new List<\u0001>();
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x000048C0 File Offset: 0x00002AC0
	public mvXctMiKOqHQtrXPqJjpVttAqvRgA(int A_1)
	{
		this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb = new List<\u0001>(A_1);
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x000048D4 File Offset: 0x00002AD4
	public mvXctMiKOqHQtrXPqJjpVttAqvRgA(ICollection<\u0001> A_1)
	{
		this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb = new List<\u0001>(A_1);
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000465 RID: 1125 RVA: 0x000048E8 File Offset: 0x00002AE8
	public \u0001 HujgurddDZHvQmQJKkPMdiUfbjXIb
	{
		get
		{
			return this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb[A_1];
		}
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x000048F6 File Offset: 0x00002AF6
	public IEnumerator<\u0001> GetEnumerator()
	{
		return this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb.GetEnumerator();
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x000048F6 File Offset: 0x00002AF6
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb.GetEnumerator();
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06000468 RID: 1128 RVA: 0x00004908 File Offset: 0x00002B08
	public int ZsdBUlOfQXivIHVYWEnGKnsjevCO
	{
		get
		{
			return this.LbwZIJKgIWBoyVCYLAppDpXDCFfhb.Count;
		}
	}

	// Token: 0x04000541 RID: 1345
	private readonly List<\u0001> LbwZIJKgIWBoyVCYLAppDpXDCFfhb;
}
