using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000159 RID: 345
	public struct HTML_StartRequest_t
	{
		// Token: 0x0400064C RID: 1612
		public uint unBrowserHandle;

		// Token: 0x0400064D RID: 1613
		public IntPtr pchURL;

		// Token: 0x0400064E RID: 1614
		public IntPtr pchTarget;

		// Token: 0x0400064F RID: 1615
		public IntPtr pchPostData;

		// Token: 0x04000650 RID: 1616
		[MarshalAs(UnmanagedType.I1)]
		public bool bIsRedirect;
	}
}
