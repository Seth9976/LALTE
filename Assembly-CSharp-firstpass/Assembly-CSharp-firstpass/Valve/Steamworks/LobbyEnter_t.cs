using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000101 RID: 257
	public struct LobbyEnter_t
	{
		// Token: 0x04000504 RID: 1284
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000505 RID: 1285
		public uint m_rgfChatPermissions;

		// Token: 0x04000506 RID: 1286
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLocked;

		// Token: 0x04000507 RID: 1287
		public uint m_EChatRoomEnterResponse;
	}
}
