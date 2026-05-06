using System;

namespace Valve.Steamworks
{
	// Token: 0x0200001A RID: 26
	public abstract class ISteamMatchmakingPingResponse
	{
		// Token: 0x060000FE RID: 254
		public abstract IntPtr GetIntPtr();

		// Token: 0x060000FF RID: 255
		public abstract void ServerResponded(IntPtr server);

		// Token: 0x06000100 RID: 256
		public abstract void ServerFailedToRespond();
	}
}
