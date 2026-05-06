using System;

namespace Valve.Steamworks
{
	// Token: 0x02000103 RID: 259
	public struct LobbyChatUpdate_t
	{
		// Token: 0x0400050B RID: 1291
		public ulong m_ulSteamIDLobby;

		// Token: 0x0400050C RID: 1292
		public ulong m_ulSteamIDUserChanged;

		// Token: 0x0400050D RID: 1293
		public ulong m_ulSteamIDMakingChange;

		// Token: 0x0400050E RID: 1294
		public uint m_rgfChatMemberStateChange;
	}
}
