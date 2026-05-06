using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200017F RID: 383
	public struct GSReputation_t
	{
		// Token: 0x040006CF RID: 1743
		public EResult m_eResult;

		// Token: 0x040006D0 RID: 1744
		public uint m_unReputationScore;

		// Token: 0x040006D1 RID: 1745
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x040006D2 RID: 1746
		public uint m_unBannedIP;

		// Token: 0x040006D3 RID: 1747
		public char m_usBannedPort;

		// Token: 0x040006D4 RID: 1748
		public ulong m_ulBannedGameID;

		// Token: 0x040006D5 RID: 1749
		public uint m_unBanExpires;
	}
}
