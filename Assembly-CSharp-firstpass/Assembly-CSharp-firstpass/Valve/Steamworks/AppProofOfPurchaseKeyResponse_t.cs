using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000138 RID: 312
	public struct AppProofOfPurchaseKeyResponse_t
	{
		// Token: 0x040005C0 RID: 1472
		public EResult m_eResult;

		// Token: 0x040005C1 RID: 1473
		public uint m_nAppID;

		// Token: 0x040005C2 RID: 1474
		public uint m_cchKeyLength;

		// Token: 0x040005C3 RID: 1475
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 240)]
		public string m_rgchKey;
	}
}
