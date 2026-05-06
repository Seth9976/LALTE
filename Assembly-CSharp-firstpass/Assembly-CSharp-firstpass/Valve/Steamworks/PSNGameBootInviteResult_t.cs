using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000109 RID: 265
	public struct PSNGameBootInviteResult_t
	{
		// Token: 0x0400051D RID: 1309
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bGameBootInviteExists;

		// Token: 0x0400051E RID: 1310
		public ulong m_steamIDLobby;
	}
}
