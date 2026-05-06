using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200015B RID: 347
	public struct HTML_URLChanged_t
	{
		// Token: 0x04000652 RID: 1618
		public uint unBrowserHandle;

		// Token: 0x04000653 RID: 1619
		public IntPtr pchURL;

		// Token: 0x04000654 RID: 1620
		public IntPtr pchPostData;

		// Token: 0x04000655 RID: 1621
		[MarshalAs(UnmanagedType.I1)]
		public bool bIsRedirect;

		// Token: 0x04000656 RID: 1622
		public IntPtr pchPageTitle;

		// Token: 0x04000657 RID: 1623
		[MarshalAs(UnmanagedType.I1)]
		public bool bNewNavigation;
	}
}
