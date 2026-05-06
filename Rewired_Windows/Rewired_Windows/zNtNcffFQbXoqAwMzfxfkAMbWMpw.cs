using System;
using System.Collections.Generic;

// Token: 0x02000095 RID: 149
internal struct zNtNcffFQbXoqAwMzfxfkAMbWMpw<\u0001> : IDisposable
{
	// Token: 0x170000BD RID: 189
	// (get) Token: 0x06000504 RID: 1284 RVA: 0x00004FE6 File Offset: 0x000031E6
	public nSAliEIOzVFWVEljAzFfyxziyisO OAEVlgkcAcEzrNuJmVmGQjLiRQgy
	{
		get
		{
			return this.bbAGCpiWUqkpplauAnyKeaeNMapn;
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x06000505 RID: 1285 RVA: 0x00004FEE File Offset: 0x000031EE
	public \u0001 NBVgnobfqBhwNsXzcCxgJUycoAVE
	{
		get
		{
			return this.sMazgpWkAjyejGxsGoEtlwvUvlud;
		}
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x00004FF6 File Offset: 0x000031F6
	public zNtNcffFQbXoqAwMzfxfkAMbWMpw(IEnumerable<TXWfljDbaAgxquhZqPolgGdyKKjwA<\u0001>> A_1)
	{
		this.bbAGCpiWUqkpplauAnyKeaeNMapn = nSAliEIOzVFWVEljAzFfyxziyisO.Idle;
		this.sMazgpWkAjyejGxsGoEtlwvUvlud = default(\u0001);
		this.FZVdOAFPnDRJXILlEnrEkAOktEeC = A_1.GetEnumerator();
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = false;
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x0001EC48 File Offset: 0x0001CE48
	public bool sCJPasdRFrnpnyaagiOrgFhXeJCIA()
	{
		if (!this.FZVdOAFPnDRJXILlEnrEkAOktEeC.MoveNext())
		{
			return true;
		}
		TXWfljDbaAgxquhZqPolgGdyKKjwA<\u0001> txwfljDbaAgxquhZqPolgGdyKKjwA = this.FZVdOAFPnDRJXILlEnrEkAOktEeC.Current;
		this.bbAGCpiWUqkpplauAnyKeaeNMapn = txwfljDbaAgxquhZqPolgGdyKKjwA.OAEVlgkcAcEzrNuJmVmGQjLiRQgy;
		this.sMazgpWkAjyejGxsGoEtlwvUvlud = txwfljDbaAgxquhZqPolgGdyKKjwA.NBVgnobfqBhwNsXzcCxgJUycoAVE;
		return false;
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x0000501E File Offset: 0x0000321E
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00005037 File Offset: 0x00003237
	private void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x04000693 RID: 1683
	private nSAliEIOzVFWVEljAzFfyxziyisO bbAGCpiWUqkpplauAnyKeaeNMapn;

	// Token: 0x04000694 RID: 1684
	private \u0001 sMazgpWkAjyejGxsGoEtlwvUvlud;

	// Token: 0x04000695 RID: 1685
	private IEnumerator<TXWfljDbaAgxquhZqPolgGdyKKjwA<\u0001>> FZVdOAFPnDRJXILlEnrEkAOktEeC;

	// Token: 0x04000696 RID: 1686
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}
