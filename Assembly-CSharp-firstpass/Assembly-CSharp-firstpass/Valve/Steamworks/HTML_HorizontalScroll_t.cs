using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000161 RID: 353
	public struct HTML_HorizontalScroll_t
	{
		// Token: 0x04000665 RID: 1637
		public uint unBrowserHandle;

		// Token: 0x04000666 RID: 1638
		public uint unScrollMax;

		// Token: 0x04000667 RID: 1639
		public uint unScrollCurrent;

		// Token: 0x04000668 RID: 1640
		public float flPageScale;

		// Token: 0x04000669 RID: 1641
		[MarshalAs(UnmanagedType.I1)]
		public bool bVisible;

		// Token: 0x0400066A RID: 1642
		public uint unPageSize;
	}
}
