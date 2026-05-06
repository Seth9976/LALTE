using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000160 RID: 352
	public struct HTML_CanGoBackAndForward_t
	{
		// Token: 0x04000662 RID: 1634
		public uint unBrowserHandle;

		// Token: 0x04000663 RID: 1635
		[MarshalAs(UnmanagedType.I1)]
		public bool bCanGoBack;

		// Token: 0x04000664 RID: 1636
		[MarshalAs(UnmanagedType.I1)]
		public bool bCanGoForward;
	}
}
