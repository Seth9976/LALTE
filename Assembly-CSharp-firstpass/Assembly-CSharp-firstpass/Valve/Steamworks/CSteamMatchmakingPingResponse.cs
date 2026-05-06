using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000035 RID: 53
	public class CSteamMatchmakingPingResponse : ISteamMatchmakingPingResponse
	{
		// Token: 0x060003F2 RID: 1010 RVA: 0x00003D01 File Offset: 0x00001F01
		public CSteamMatchmakingPingResponse(IntPtr SteamMatchmakingPingResponse)
		{
			this.m_pSteamMatchmakingPingResponse = SteamMatchmakingPingResponse;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00003D10 File Offset: 0x00001F10
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMatchmakingPingResponse;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00003D18 File Offset: 0x00001F18
		private void CheckIfUsable()
		{
			if (this.m_pSteamMatchmakingPingResponse == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00003D37 File Offset: 0x00001F37
		public override void ServerResponded(IntPtr server)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingPingResponse_ServerResponded(this.m_pSteamMatchmakingPingResponse, server);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00003D4B File Offset: 0x00001F4B
		public override void ServerFailedToRespond()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingPingResponse_ServerFailedToRespond(this.m_pSteamMatchmakingPingResponse);
		}

		// Token: 0x04000032 RID: 50
		private IntPtr m_pSteamMatchmakingPingResponse;
	}
}
