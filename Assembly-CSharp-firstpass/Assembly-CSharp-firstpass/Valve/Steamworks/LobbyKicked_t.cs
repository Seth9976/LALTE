using System;

namespace Valve.Steamworks
{
	// Token: 0x02000107 RID: 263
	public struct LobbyKicked_t
	{
		// Token: 0x04000518 RID: 1304
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000519 RID: 1305
		public ulong m_ulSteamIDAdmin;

		// Token: 0x0400051A RID: 1306
		public byte m_bKickedDueToDisconnect;
	}
}
