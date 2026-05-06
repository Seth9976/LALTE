using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200017E RID: 382
	public struct GSClientGroupStatus_t
	{
		// Token: 0x040006CB RID: 1739
		public ulong m_SteamIDUser;

		// Token: 0x040006CC RID: 1740
		public ulong m_SteamIDGroup;

		// Token: 0x040006CD RID: 1741
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bMember;

		// Token: 0x040006CE RID: 1742
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bOfficer;
	}
}
