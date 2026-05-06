using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000038 RID: 56
	public class CSteamMatchmakingServers : ISteamMatchmakingServers
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x00003E41 File Offset: 0x00002041
		public CSteamMatchmakingServers(IntPtr SteamMatchmakingServers)
		{
			this.m_pSteamMatchmakingServers = SteamMatchmakingServers;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00003E50 File Offset: 0x00002050
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMatchmakingServers;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00003E58 File Offset: 0x00002058
		private void CheckIfUsable()
		{
			if (this.m_pSteamMatchmakingServers == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00003E77 File Offset: 0x00002077
		public override uint RequestInternetServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RequestInternetServerList(this.m_pSteamMatchmakingServers, iApp, ppchFilters, (uint)ppchFilters.Length, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00003E95 File Offset: 0x00002095
		public override uint RequestLANServerList(uint iApp, ISteamMatchmakingServerListResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RequestLANServerList(this.m_pSteamMatchmakingServers, iApp, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00003EAF File Offset: 0x000020AF
		public override uint RequestFriendsServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RequestFriendsServerList(this.m_pSteamMatchmakingServers, iApp, ppchFilters, (uint)ppchFilters.Length, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00003ECD File Offset: 0x000020CD
		public override uint RequestFavoritesServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RequestFavoritesServerList(this.m_pSteamMatchmakingServers, iApp, ppchFilters, (uint)ppchFilters.Length, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00003EEB File Offset: 0x000020EB
		public override uint RequestHistoryServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RequestHistoryServerList(this.m_pSteamMatchmakingServers, iApp, ppchFilters, (uint)ppchFilters.Length, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00003F09 File Offset: 0x00002109
		public override uint RequestSpectatorServerList(uint iApp, IntPtr[] ppchFilters, ISteamMatchmakingServerListResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RequestSpectatorServerList(this.m_pSteamMatchmakingServers, iApp, ppchFilters, (uint)ppchFilters.Length, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00003F27 File Offset: 0x00002127
		public override void ReleaseRequest(uint hServerListRequest)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_ReleaseRequest(this.m_pSteamMatchmakingServers, hServerListRequest);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00003F3B File Offset: 0x0000213B
		public override gameserveritem_t GetServerDetails(uint hRequest, int iServer)
		{
			this.CheckIfUsable();
			return (gameserveritem_t)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_GetServerDetails(this.m_pSteamMatchmakingServers, hRequest, iServer), typeof(gameserveritem_t));
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00003F64 File Offset: 0x00002164
		public override void CancelQuery(uint hRequest)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_CancelQuery(this.m_pSteamMatchmakingServers, hRequest);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00003F78 File Offset: 0x00002178
		public override void RefreshQuery(uint hRequest)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RefreshQuery(this.m_pSteamMatchmakingServers, hRequest);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00003F8C File Offset: 0x0000218C
		public override bool IsRefreshing(uint hRequest)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_IsRefreshing(this.m_pSteamMatchmakingServers, hRequest);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00003FA0 File Offset: 0x000021A0
		public override int GetServerCount(uint hRequest)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_GetServerCount(this.m_pSteamMatchmakingServers, hRequest);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00003FB4 File Offset: 0x000021B4
		public override void RefreshServer(uint hRequest, int iServer)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_RefreshServer(this.m_pSteamMatchmakingServers, hRequest, iServer);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00003FC9 File Offset: 0x000021C9
		public override uint PingServer(uint unIP, char usPort, ISteamMatchmakingPingResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_PingServer(this.m_pSteamMatchmakingServers, unIP, usPort, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00003FE4 File Offset: 0x000021E4
		public override uint PlayerDetails(uint unIP, char usPort, ISteamMatchmakingPlayersResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_PlayerDetails(this.m_pSteamMatchmakingServers, unIP, usPort, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00003FFF File Offset: 0x000021FF
		public override uint ServerRules(uint unIP, char usPort, ISteamMatchmakingRulesResponse pRequestServersResponse)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_ServerRules(this.m_pSteamMatchmakingServers, unIP, usPort, pRequestServersResponse.GetIntPtr());
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000401A File Offset: 0x0000221A
		public override void CancelServerQuery(uint hServerQuery)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServers_CancelServerQuery(this.m_pSteamMatchmakingServers, hServerQuery);
		}

		// Token: 0x04000035 RID: 53
		private IntPtr m_pSteamMatchmakingServers;
	}
}
