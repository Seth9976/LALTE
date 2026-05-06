using System;
using System.Threading;

// Token: 0x02000241 RID: 577
internal class BSEFYtdQzsDTsaRgLTmWouJbjqYdA
{
	// Token: 0x14000026 RID: 38
	// (add) Token: 0x06000EF7 RID: 3831 RVA: 0x000354E8 File Offset: 0x000336E8
	// (remove) Token: 0x06000EF8 RID: 3832 RVA: 0x00035520 File Offset: 0x00033720
	public event BSEFYtdQzsDTsaRgLTmWouJbjqYdA.CsTHNEOdtabADCJfDbcUeUREhpdnc wiUTVgXOgYlogQFGkHRrAZnzeHmY;

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x06000EF9 RID: 3833 RVA: 0x00035558 File Offset: 0x00033758
	// (remove) Token: 0x06000EFA RID: 3834 RVA: 0x00035590 File Offset: 0x00033790
	public event BSEFYtdQzsDTsaRgLTmWouJbjqYdA.onbAktGFsbMznGkBBGAIhiFRoNZhA GjFmblWTWTJtRZkxgZYnVqDHItVP;

	// Token: 0x06000EFB RID: 3835 RVA: 0x0000AD8A File Offset: 0x00008F8A
	public BSEFYtdQzsDTsaRgLTmWouJbjqYdA(aOHWZfdKkImSiOoDYWsieVbLXKZd A_1)
	{
		this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA = A_1;
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x000355C8 File Offset: 0x000337C8
	public void fkuIWKGgkyrjekkPugKpqpLgnGCB()
	{
		Action action = new Action(this.EaFSifIapsGHzZYkolTYBQsURPtc);
		action.BeginInvoke(new AsyncCallback(BSEFYtdQzsDTsaRgLTmWouJbjqYdA.gkJkXXZTsKTtZWRTaXJJsiKyczXp), action);
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x000355F8 File Offset: 0x000337F8
	private void EaFSifIapsGHzZYkolTYBQsURPtc()
	{
		bool flag = this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA.kUbbKDBZgGGeBbqdLoARkBvNrJDi;
		if (flag != this.jAeqTdiaitepMGkydJDEhwTTqtxj)
		{
			if (flag && this.wiUTVgXOgYlogQFGkHRrAZnzeHmY != null)
			{
				this.wiUTVgXOgYlogQFGkHRrAZnzeHmY();
			}
			else if (!flag && this.GjFmblWTWTJtRZkxgZYnVqDHItVP != null)
			{
				this.GjFmblWTWTJtRZkxgZYnVqDHItVP();
			}
			this.jAeqTdiaitepMGkydJDEhwTTqtxj = flag;
		}
		Thread.Sleep(500);
		if (this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA.xfiigTjQksNisQKQlJLuBOktDMwgA)
		{
			this.fkuIWKGgkyrjekkPugKpqpLgnGCB();
		}
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x0000AD99 File Offset: 0x00008F99
	private static void gkJkXXZTsKTtZWRTaXJJsiKyczXp(IAsyncResult A_0)
	{
		((Action)A_0.AsyncState).EndInvoke(A_0);
	}

	// Token: 0x04002A23 RID: 10787
	private readonly aOHWZfdKkImSiOoDYWsieVbLXKZd VvNVJwwcSEbGMetQNfdVgqMBSKtjA;

	// Token: 0x04002A24 RID: 10788
	private bool jAeqTdiaitepMGkydJDEhwTTqtxj;

	// Token: 0x02000242 RID: 578
	// (Invoke) Token: 0x06000F00 RID: 3840
	public delegate void CsTHNEOdtabADCJfDbcUeUREhpdnc();

	// Token: 0x02000243 RID: 579
	// (Invoke) Token: 0x06000F04 RID: 3844
	public delegate void onbAktGFsbMznGkBBGAIhiFRoNZhA();
}
