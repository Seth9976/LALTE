using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000037 RID: 55
	public class CSteamMatchmakingRulesResponse : ISteamMatchmakingRulesResponse
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x00003DD0 File Offset: 0x00001FD0
		public CSteamMatchmakingRulesResponse(IntPtr SteamMatchmakingRulesResponse)
		{
			this.m_pSteamMatchmakingRulesResponse = SteamMatchmakingRulesResponse;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00003DDF File Offset: 0x00001FDF
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMatchmakingRulesResponse;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00003DE7 File Offset: 0x00001FE7
		private void CheckIfUsable()
		{
			if (this.m_pSteamMatchmakingRulesResponse == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00003E06 File Offset: 0x00002006
		public override void RulesResponded(string pchRule, string pchValue)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingRulesResponse_RulesResponded(this.m_pSteamMatchmakingRulesResponse, pchRule, pchValue);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00003E1B File Offset: 0x0000201B
		public override void RulesFailedToRespond()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingRulesResponse_RulesFailedToRespond(this.m_pSteamMatchmakingRulesResponse);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00003E2E File Offset: 0x0000202E
		public override void RulesRefreshComplete()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmakingRulesResponse_RulesRefreshComplete(this.m_pSteamMatchmakingRulesResponse);
		}

		// Token: 0x04000034 RID: 52
		private IntPtr m_pSteamMatchmakingRulesResponse;
	}
}
