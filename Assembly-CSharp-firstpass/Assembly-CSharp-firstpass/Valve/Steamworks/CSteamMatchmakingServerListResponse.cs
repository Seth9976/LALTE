using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000034 RID: 52
	public class CSteamMatchmakingServerListResponse : ISteamMatchmakingServerListResponse
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x00003C8C File Offset: 0x00001E8C
		public CSteamMatchmakingServerListResponse(IntPtr SteamMatchmakingServerListResponse)
		{
			this.m_pSteamMatchmakingServerListResponse = SteamMatchmakingServerListResponse;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00003C9B File Offset: 0x00001E9B
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMatchmakingServerListResponse;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00003CA3 File Offset: 0x00001EA3
		private void CheckIfUsable()
		{
			if (this.m_pSteamMatchmakingServerListResponse == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00003CC2 File Offset: 0x00001EC2
		public override void ServerResponded(uint hRequest, int iServer)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServerListResponse_ServerResponded(this.m_pSteamMatchmakingServerListResponse, hRequest, iServer);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00003CD7 File Offset: 0x00001ED7
		public override void ServerFailedToRespond(uint hRequest, int iServer)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServerListResponse_ServerFailedToRespond(this.m_pSteamMatchmakingServerListResponse, hRequest, iServer);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00003CEC File Offset: 0x00001EEC
		public override void RefreshComplete(uint hRequest, uint response)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingServerListResponse_RefreshComplete(this.m_pSteamMatchmakingServerListResponse, hRequest, response);
		}

		// Token: 0x04000031 RID: 49
		private IntPtr m_pSteamMatchmakingServerListResponse;
	}
}
