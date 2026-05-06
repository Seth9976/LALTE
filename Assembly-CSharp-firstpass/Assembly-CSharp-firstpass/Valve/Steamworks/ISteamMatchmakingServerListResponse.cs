using System;

namespace Valve.Steamworks
{
	// Token: 0x02000019 RID: 25
	public abstract class ISteamMatchmakingServerListResponse
	{
		// Token: 0x060000F9 RID: 249
		public abstract IntPtr GetIntPtr();

		// Token: 0x060000FA RID: 250
		public abstract void ServerResponded(uint hRequest, int iServer);

		// Token: 0x060000FB RID: 251
		public abstract void ServerFailedToRespond(uint hRequest, int iServer);

		// Token: 0x060000FC RID: 252
		public abstract void RefreshComplete(uint hRequest, uint response);
	}
}
