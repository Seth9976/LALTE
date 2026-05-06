using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000DB RID: 219
	public struct SteamServerConnectFailure_t
	{
		// Token: 0x04000494 RID: 1172
		public EResult m_eResult;

		// Token: 0x04000495 RID: 1173
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bStillRetrying;
	}
}
