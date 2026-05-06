using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200010E RID: 270
	public struct RemoteStorageAppSyncProgress_t
	{
		// Token: 0x04000528 RID: 1320
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_rgchCurrentFile;

		// Token: 0x04000529 RID: 1321
		public uint m_nAppID;

		// Token: 0x0400052A RID: 1322
		public uint m_uBytesTransferredThisChunk;

		// Token: 0x0400052B RID: 1323
		public double m_dAppPercentComplete;

		// Token: 0x0400052C RID: 1324
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUploading;
	}
}
