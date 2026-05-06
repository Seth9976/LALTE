using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000123 RID: 291
	public struct RemoteStorageEnumeratePublishedFilesByUserActionResult_t
	{
		// Token: 0x04000581 RID: 1409
		public EResult m_eResult;

		// Token: 0x04000582 RID: 1410
		public EWorkshopFileAction m_eAction;

		// Token: 0x04000583 RID: 1411
		public int m_nResultsReturned;

		// Token: 0x04000584 RID: 1412
		public int m_nTotalResultCount;

		// Token: 0x04000585 RID: 1413
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U8)]
		public ulong[] m_rgPublishedFileId;

		// Token: 0x04000586 RID: 1414
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U4)]
		public uint[] m_rgRTimeUpdated;
	}
}
