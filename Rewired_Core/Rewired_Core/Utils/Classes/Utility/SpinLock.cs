using System;
using System.Threading;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200048D RID: 1165
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class SpinLock : IDisposable
	{
		// Token: 0x06002EF6 RID: 12022 RVA: 0x000322A4 File Offset: 0x000304A4
		void IDisposable.Dispose()
		{
			this.nBupRNwnrsseHQnhZPZrBYhDGxCg();
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x000322AC File Offset: 0x000304AC
		private void ZoIcDGAobDaeSdiAJJDwtNlpZUvFA()
		{
			while (Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 1) != 0)
			{
				Thread.SpinWait(1);
			}
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000322C4 File Offset: 0x000304C4
		private void nBupRNwnrsseHQnhZPZrBYhDGxCg()
		{
			Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 0);
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000322D3 File Offset: 0x000304D3
		public SpinLock Lock()
		{
			this.ZoIcDGAobDaeSdiAJJDwtNlpZUvFA();
			return this;
		}

		// Token: 0x04001BB3 RID: 7091
		private const int tgJgGmaXpleQzBJxEERBGRvOQZgrA = 1;

		// Token: 0x04001BB4 RID: 7092
		private const int JwOLYgVNyWHNNmLWxDNVJXPbiToRA = 0;

		// Token: 0x04001BB5 RID: 7093
		private int pVOpCQXtlCAUHUQuVpNshENFWEYX;
	}
}
