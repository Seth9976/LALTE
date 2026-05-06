using System;

namespace Valve.Steamworks
{
	// Token: 0x02000104 RID: 260
	public struct LobbyChatMsg_t
	{
		// Token: 0x0400050F RID: 1295
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000510 RID: 1296
		public ulong m_ulSteamIDUser;

		// Token: 0x04000511 RID: 1297
		public byte m_eChatEntryType;

		// Token: 0x04000512 RID: 1298
		public uint m_iChatID;
	}
}
