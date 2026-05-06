using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000150 RID: 336
internal class KHDCiXlGIjeVtCMdROaykXhQvRLnA
{
	// Token: 0x06000B29 RID: 2857 RVA: 0x000090BC File Offset: 0x000072BC
	public KHDCiXlGIjeVtCMdROaykXhQvRLnA(DateTime A_1, xRSFcOYqLzmzvmXISHBmhUcJHeaH A_2, string A_3)
	{
		this.rUheNfwFsrPoNHfTuGCNbcoqskMfA = A_1;
		this.KZjXumfGlxSvwcURfYkWvkwfecyJ = new WeakReference(A_2, true);
		this.nsLwqXowxvElrWaNnOUYhTupTgsr = A_3;
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000B2A RID: 2858 RVA: 0x000090DF File Offset: 0x000072DF
	// (set) Token: 0x06000B2B RID: 2859 RVA: 0x000090E7 File Offset: 0x000072E7
	public DateTime rUheNfwFsrPoNHfTuGCNbcoqskMfA { get; private set; }

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000B2C RID: 2860 RVA: 0x000090F0 File Offset: 0x000072F0
	// (set) Token: 0x06000B2D RID: 2861 RVA: 0x000090F8 File Offset: 0x000072F8
	public WeakReference KZjXumfGlxSvwcURfYkWvkwfecyJ { get; private set; }

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00009101 File Offset: 0x00007301
	// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00009109 File Offset: 0x00007309
	public string nsLwqXowxvElrWaNnOUYhTupTgsr { get; private set; }

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00009112 File Offset: 0x00007312
	public bool UReiRUpCUXHXrdywBNCAICJviVsO
	{
		get
		{
			return this.KZjXumfGlxSvwcURfYkWvkwfecyJ.IsAlive;
		}
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x0002D5E4 File Offset: 0x0002B7E4
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		xRSFcOYqLzmzvmXISHBmhUcJHeaH xRSFcOYqLzmzvmXISHBmhUcJHeaH = this.KZjXumfGlxSvwcURfYkWvkwfecyJ.Target as xRSFcOYqLzmzvmXISHBmhUcJHeaH;
		if (xRSFcOYqLzmzvmXISHBmhUcJHeaH == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Active COM Object: [0x{0:X}] Class: [{1}] Time [{2}] Stack:\r\n{3}", new object[]
		{
			xRSFcOYqLzmzvmXISHBmhUcJHeaH.lAZLwWFlntmBotgaWznQtlHJlPXv.ToInt64(),
			xRSFcOYqLzmzvmXISHBmhUcJHeaH.GetType().FullName,
			this.rUheNfwFsrPoNHfTuGCNbcoqskMfA,
			this.nsLwqXowxvElrWaNnOUYhTupTgsr
		}).AppendLine();
		return stringBuilder.ToString();
	}

	// Token: 0x040009FC RID: 2556
	[CompilerGenerated]
	private DateTime ypYuVSgGxKJIDXpJnjuxfIshakxJA;

	// Token: 0x040009FD RID: 2557
	[CompilerGenerated]
	private WeakReference SMZdBPUpiJEGHmEnApXrpdGoKcjQ;

	// Token: 0x040009FE RID: 2558
	[CompilerGenerated]
	private string xDzkFeFCrjIWAGoQEUxDxrCzcOjM;
}
