using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000F0 RID: 240
	public struct GameConnectedChatLeave_t
	{
		// Token: 0x040004C6 RID: 1222
		public ulong m_steamIDClanChat;

		// Token: 0x040004C7 RID: 1223
		public ulong m_steamIDUser;

		// Token: 0x040004C8 RID: 1224
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bKicked;

		// Token: 0x040004C9 RID: 1225
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bDropped;
	}
}
