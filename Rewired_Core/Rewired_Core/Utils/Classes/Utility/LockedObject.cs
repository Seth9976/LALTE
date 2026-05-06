using System;
using System.Threading;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200048C RID: 1164
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class LockedObject<T> : IDisposable
	{
		// Token: 0x06002EF0 RID: 12016 RVA: 0x0003221E File Offset: 0x0003041E
		public LockedObject()
		{
			this.yswjYuHRGyQUWUOcuoXNKxrfNedO = new object();
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x00032231 File Offset: 0x00030431
		public LockedObject(object A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("lockObject");
			}
			this.yswjYuHRGyQUWUOcuoXNKxrfNedO = A_1;
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x0003224E File Offset: 0x0003044E
		public void Lock()
		{
			if (this.bjijsexRPfyElxYUfScxsKeJXsbv)
			{
				throw new Exception("Already locked. Dispose must be called before Lock can be called again.");
			}
			Monitor.Enter(this.yswjYuHRGyQUWUOcuoXNKxrfNedO);
			this.bjijsexRPfyElxYUfScxsKeJXsbv = true;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x00032275 File Offset: 0x00030475
		public void Unlock()
		{
			if (!this.bjijsexRPfyElxYUfScxsKeJXsbv)
			{
				throw new Exception("Not locked. Lock must be called before Dispose.");
			}
			Monitor.Exit(this.yswjYuHRGyQUWUOcuoXNKxrfNedO);
			this.bjijsexRPfyElxYUfScxsKeJXsbv = false;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x0003229C File Offset: 0x0003049C
		void IDisposable.Dispose()
		{
			this.Unlock();
		}

		// Token: 0x04001BB0 RID: 7088
		public T item;

		// Token: 0x04001BB1 RID: 7089
		private readonly object yswjYuHRGyQUWUOcuoXNKxrfNedO;

		// Token: 0x04001BB2 RID: 7090
		private bool bjijsexRPfyElxYUfScxsKeJXsbv;
	}
}
