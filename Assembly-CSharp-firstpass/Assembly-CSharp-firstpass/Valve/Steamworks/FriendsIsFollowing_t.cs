using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000F5 RID: 245
	public struct FriendsIsFollowing_t
	{
		// Token: 0x040004D2 RID: 1234
		public EResult m_eResult;

		// Token: 0x040004D3 RID: 1235
		public ulong m_steamID;

		// Token: 0x040004D4 RID: 1236
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bIsFollowing;
	}
}
