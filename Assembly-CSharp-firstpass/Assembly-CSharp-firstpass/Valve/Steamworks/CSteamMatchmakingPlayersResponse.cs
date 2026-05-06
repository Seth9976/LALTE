using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000036 RID: 54
	public class CSteamMatchmakingPlayersResponse : ISteamMatchmakingPlayersResponse
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x00003D5E File Offset: 0x00001F5E
		public CSteamMatchmakingPlayersResponse(IntPtr SteamMatchmakingPlayersResponse)
		{
			this.m_pSteamMatchmakingPlayersResponse = SteamMatchmakingPlayersResponse;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00003D6D File Offset: 0x00001F6D
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMatchmakingPlayersResponse;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00003D75 File Offset: 0x00001F75
		private void CheckIfUsable()
		{
			if (this.m_pSteamMatchmakingPlayersResponse == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00003D94 File Offset: 0x00001F94
		public override void AddPlayerToList(string pchName, int nScore, float flTimePlayed)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingPlayersResponse_AddPlayerToList(this.m_pSteamMatchmakingPlayersResponse, pchName, nScore, flTimePlayed);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00003DAA File Offset: 0x00001FAA
		public override void PlayersFailedToRespond()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingPlayersResponse_PlayersFailedToRespond(this.m_pSteamMatchmakingPlayersResponse);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00003DBD File Offset: 0x00001FBD
		public override void PlayersRefreshComplete()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingPlayersResponse_PlayersRefreshComplete(this.m_pSteamMatchmakingPlayersResponse);
		}

		// Token: 0x04000033 RID: 51
		private IntPtr m_pSteamMatchmakingPlayersResponse;
	}
}
