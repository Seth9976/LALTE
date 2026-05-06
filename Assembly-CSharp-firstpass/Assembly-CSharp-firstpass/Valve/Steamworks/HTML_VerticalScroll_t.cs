using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000162 RID: 354
	public struct HTML_VerticalScroll_t
	{
		// Token: 0x0400066B RID: 1643
		public uint unBrowserHandle;

		// Token: 0x0400066C RID: 1644
		public uint unScrollMax;

		// Token: 0x0400066D RID: 1645
		public uint unScrollCurrent;

		// Token: 0x0400066E RID: 1646
		public float flPageScale;

		// Token: 0x0400066F RID: 1647
		[MarshalAs(UnmanagedType.I1)]
		public bool bVisible;

		// Token: 0x04000670 RID: 1648
		public uint unPageSize;
	}
}
