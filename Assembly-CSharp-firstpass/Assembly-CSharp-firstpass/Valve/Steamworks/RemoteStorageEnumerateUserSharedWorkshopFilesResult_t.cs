using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000121 RID: 289
	public struct RemoteStorageEnumerateUserSharedWorkshopFilesResult_t
	{
		// Token: 0x0400057A RID: 1402
		public EResult m_eResult;

		// Token: 0x0400057B RID: 1403
		public int m_nResultsReturned;

		// Token: 0x0400057C RID: 1404
		public int m_nTotalResultCount;

		// Token: 0x0400057D RID: 1405
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U8)]
		public ulong[] m_rgPublishedFileId;
	}
}
