using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000115 RID: 277
	public struct RemoteStorageEnumerateUserSubscribedFilesResult_t
	{
		// Token: 0x0400053D RID: 1341
		public EResult m_eResult;

		// Token: 0x0400053E RID: 1342
		public int m_nResultsReturned;

		// Token: 0x0400053F RID: 1343
		public int m_nTotalResultCount;

		// Token: 0x04000540 RID: 1344
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U8)]
		public ulong[] m_rgPublishedFileId;

		// Token: 0x04000541 RID: 1345
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U4)]
		public uint[] m_rgRTimeSubscribed;
	}
}
