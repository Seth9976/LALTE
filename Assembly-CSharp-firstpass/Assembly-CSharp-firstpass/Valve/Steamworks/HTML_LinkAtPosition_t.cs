using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000163 RID: 355
	public struct HTML_LinkAtPosition_t
	{
		// Token: 0x04000671 RID: 1649
		public uint unBrowserHandle;

		// Token: 0x04000672 RID: 1650
		public uint x;

		// Token: 0x04000673 RID: 1651
		public uint y;

		// Token: 0x04000674 RID: 1652
		public IntPtr pchURL;

		// Token: 0x04000675 RID: 1653
		[MarshalAs(UnmanagedType.I1)]
		public bool bInput;

		// Token: 0x04000676 RID: 1654
		[MarshalAs(UnmanagedType.I1)]
		public bool bLiveLink;
	}
}
