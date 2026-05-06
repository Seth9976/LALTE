using System;
using System.Runtime.CompilerServices;

// Token: 0x020000F0 RID: 240
internal abstract class hnHxAgUmUvfrDXFWzgBzzIvvlAIv : IDisposable
{
	// Token: 0x1400001B RID: 27
	// (add) Token: 0x0600088A RID: 2186 RVA: 0x0002A054 File Offset: 0x00028254
	// (remove) Token: 0x0600088B RID: 2187 RVA: 0x0002A08C File Offset: 0x0002828C
	public event EventHandler<EventArgs> nPoyKQtakaIHgaggobrpFFGJEpOk;

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x0600088C RID: 2188 RVA: 0x0002A0C4 File Offset: 0x000282C4
	// (remove) Token: 0x0600088D RID: 2189 RVA: 0x0002A0FC File Offset: 0x000282FC
	public event EventHandler<EventArgs> IGBaGGEaFKAMeKJForbvKSSTIgbB;

	// Token: 0x0600088E RID: 2190 RVA: 0x0002A134 File Offset: 0x00028334
	protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
	{
		try
		{
			this.GPDWgyvVscTSSGSoPVBBPmoTKkKT(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x0600088F RID: 2191 RVA: 0x000073F7 File Offset: 0x000055F7
	// (set) Token: 0x06000890 RID: 2192 RVA: 0x000073FF File Offset: 0x000055FF
	public bool okrlJXbIhhistXLTvrwTZxYFbycM { get; private set; }

	// Token: 0x06000891 RID: 2193 RVA: 0x00007408 File Offset: 0x00005608
	public void Dispose()
	{
		this.GPDWgyvVscTSSGSoPVBBPmoTKkKT(true);
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0002A164 File Offset: 0x00028364
	private void GPDWgyvVscTSSGSoPVBBPmoTKkKT(bool A_1)
	{
		if (!this.okrlJXbIhhistXLTvrwTZxYFbycM)
		{
			EventHandler<EventArgs> eventHandler = this.nPoyKQtakaIHgaggobrpFFGJEpOk;
			if (eventHandler != null)
			{
				eventHandler.Invoke(this, EventArgs.Empty);
			}
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(A_1);
			GC.SuppressFinalize(this);
			this.okrlJXbIhhistXLTvrwTZxYFbycM = true;
			EventHandler<EventArgs> igbaGGEaFKAMeKJForbvKSSTIgbB = this.IGBaGGEaFKAMeKJForbvKSSTIgbB;
			if (igbaGGEaFKAMeKJForbvKSSTIgbB != null)
			{
				igbaGGEaFKAMeKJForbvKSSTIgbB.Invoke(this, EventArgs.Empty);
			}
		}
	}

	// Token: 0x06000893 RID: 2195
	protected abstract void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool);

	// Token: 0x0400083E RID: 2110
	[CompilerGenerated]
	private bool ByTcWjFGGOhYUvAVRPugWMXFITuKA;
}
