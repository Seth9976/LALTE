using System;
using System.Threading;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200048B RID: 1163
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal struct Locker : IDisposable
	{
		// Token: 0x06002EEE RID: 12014 RVA: 0x000321EF File Offset: 0x000303EF
		public Locker(object A_1)
		{
			this.VZYIYEXtxwuCcbyIvjnMiefmaupr = A_1;
			if (A_1 != null)
			{
				Monitor.Enter(A_1);
			}
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x00032201 File Offset: 0x00030401
		public void Dispose()
		{
			if (this.VZYIYEXtxwuCcbyIvjnMiefmaupr == null)
			{
				return;
			}
			Monitor.Exit(this.VZYIYEXtxwuCcbyIvjnMiefmaupr);
			this.VZYIYEXtxwuCcbyIvjnMiefmaupr = null;
		}

		// Token: 0x04001BAF RID: 7087
		private object VZYIYEXtxwuCcbyIvjnMiefmaupr;
	}
}
