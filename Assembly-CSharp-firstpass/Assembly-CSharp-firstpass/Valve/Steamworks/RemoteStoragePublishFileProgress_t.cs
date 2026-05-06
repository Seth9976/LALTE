using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000124 RID: 292
	public struct RemoteStoragePublishFileProgress_t
	{
		// Token: 0x04000587 RID: 1415
		public double m_dPercentFile;

		// Token: 0x04000588 RID: 1416
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bPreview;
	}
}
