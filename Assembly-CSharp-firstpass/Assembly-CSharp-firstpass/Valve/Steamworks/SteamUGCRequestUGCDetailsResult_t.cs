using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000147 RID: 327
	public struct SteamUGCRequestUGCDetailsResult_t
	{
		// Token: 0x04000613 RID: 1555
		public SteamUGCDetails_t m_details;

		// Token: 0x04000614 RID: 1556
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
