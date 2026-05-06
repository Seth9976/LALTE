using System;

namespace Valve.Steamworks
{
	// Token: 0x0200001D RID: 29
	public abstract class ISteamMatchmakingServers
	{
		// Token: 0x0600010C RID: 268
		public abstract IntPtr GetIntPtr();

		// Token: 0x0600010D RID: 269
		public abstract uint RequestInternetServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse);

		// Token: 0x0600010E RID: 270
		public abstract uint RequestLANServerList(uint iApp, ISteamMatchmakingServerListResponse pRequestServersResponse);

		// Token: 0x0600010F RID: 271
		public abstract uint RequestFriendsServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse);

		// Token: 0x06000110 RID: 272
		public abstract uint RequestFavoritesServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse);

		// Token: 0x06000111 RID: 273
		public abstract uint RequestHistoryServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse);

		// Token: 0x06000112 RID: 274
		public abstract uint RequestSpectatorServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse);

		// Token: 0x06000113 RID: 275
		public abstract void ReleaseRequest(uint hServerListRequest);

		// Token: 0x06000114 RID: 276
		public abstract gameserveritem_t GetServerDetails(uint hRequest, int iServer);

		// Token: 0x06000115 RID: 277
		public abstract void CancelQuery(uint hRequest);

		// Token: 0x06000116 RID: 278
		public abstract void RefreshQuery(uint hRequest);

		// Token: 0x06000117 RID: 279
		public abstract bool IsRefreshing(uint hRequest);

		// Token: 0x06000118 RID: 280
		public abstract int GetServerCount(uint hRequest);

		// Token: 0x06000119 RID: 281
		public abstract void RefreshServer(uint hRequest, int iServer);

		// Token: 0x0600011A RID: 282
		public abstract uint PingServer(uint unIP, char usPort, ISteamMatchmakingPingResponse pRequestServersResponse);

		// Token: 0x0600011B RID: 283
		public abstract uint PlayerDetails(uint unIP, char usPort, ISteamMatchmakingPlayersResponse pRequestServersResponse);

		// Token: 0x0600011C RID: 284
		public abstract uint ServerRules(uint unIP, char usPort, ISteamMatchmakingRulesResponse pRequestServersResponse);

		// Token: 0x0600011D RID: 285
		public abstract void CancelServerQuery(uint hServerQuery);
	}
}
