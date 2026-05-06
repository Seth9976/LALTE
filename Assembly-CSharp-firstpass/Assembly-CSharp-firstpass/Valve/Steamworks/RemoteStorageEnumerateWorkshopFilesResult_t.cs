using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200011A RID: 282
	public struct RemoteStorageEnumerateWorkshopFilesResult_t
	{
		// Token: 0x04000562 RID: 1378
		public EResult m_eResult;

		// Token: 0x04000563 RID: 1379
		public int m_nResultsReturned;

		// Token: 0x04000564 RID: 1380
		public int m_nTotalResultCount;

		// Token: 0x04000565 RID: 1381
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U8)]
		public ulong[] m_rgPublishedFileId;

		// Token: 0x04000566 RID: 1382
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.R4)]
		public float[] m_rgScore;

		// Token: 0x04000567 RID: 1383
		public uint m_nAppId;

		// Token: 0x04000568 RID: 1384
		public uint m_unStartIndex;
	}
}
