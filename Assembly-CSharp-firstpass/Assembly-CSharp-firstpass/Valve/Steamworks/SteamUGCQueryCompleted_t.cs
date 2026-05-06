using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000146 RID: 326
	public struct SteamUGCQueryCompleted_t
	{
		// Token: 0x0400060E RID: 1550
		public ulong m_handle;

		// Token: 0x0400060F RID: 1551
		public EResult m_eResult;

		// Token: 0x04000610 RID: 1552
		public uint m_unNumResultsReturned;

		// Token: 0x04000611 RID: 1553
		public uint m_unTotalMatchingResults;

		// Token: 0x04000612 RID: 1554
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
