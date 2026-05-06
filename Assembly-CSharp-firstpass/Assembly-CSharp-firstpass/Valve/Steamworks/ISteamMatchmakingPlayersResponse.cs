using System;

namespace Valve.Steamworks
{
	// Token: 0x0200001B RID: 27
	public abstract class ISteamMatchmakingPlayersResponse
	{
		// Token: 0x06000102 RID: 258
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000103 RID: 259
		public abstract void AddPlayerToList(string pchName, int nScore, float flTimePlayed);

		// Token: 0x06000104 RID: 260
		public abstract void PlayersFailedToRespond();

		// Token: 0x06000105 RID: 261
		public abstract void PlayersRefreshComplete();
	}
}
