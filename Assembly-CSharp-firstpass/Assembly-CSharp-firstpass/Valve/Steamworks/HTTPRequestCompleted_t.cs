using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200013F RID: 319
	public struct HTTPRequestCompleted_t
	{
		// Token: 0x040005D9 RID: 1497
		public uint m_hRequest;

		// Token: 0x040005DA RID: 1498
		public ulong m_ulContextValue;

		// Token: 0x040005DB RID: 1499
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bRequestSuccessful;

		// Token: 0x040005DC RID: 1500
		public EHTTPStatusCode m_eStatusCode;

		// Token: 0x040005DD RID: 1501
		public uint m_unBodySize;
	}
}
