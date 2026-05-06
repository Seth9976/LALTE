using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000113 RID: 275
	public struct RemoteStorageEnumerateUserPublishedFilesResult_t
	{
		// Token: 0x04000537 RID: 1335
		public EResult m_eResult;

		// Token: 0x04000538 RID: 1336
		public int m_nResultsReturned;

		// Token: 0x04000539 RID: 1337
		public int m_nTotalResultCount;

		// Token: 0x0400053A RID: 1338
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U8)]
		public ulong[] m_rgPublishedFileId;
	}
}
