using System;

namespace Valve.Steamworks
{
	// Token: 0x02000105 RID: 261
	public struct LobbyGameCreated_t
	{
		// Token: 0x04000513 RID: 1299
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000514 RID: 1300
		public ulong m_ulSteamIDGameServer;

		// Token: 0x04000515 RID: 1301
		public uint m_unIP;

		// Token: 0x04000516 RID: 1302
		public char m_usPort;
	}
}
