using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000117 RID: 279
	public struct RemoteStorageUpdatePublishedFileResult_t
	{
		// Token: 0x04000544 RID: 1348
		public EResult m_eResult;

		// Token: 0x04000545 RID: 1349
		public ulong m_nPublishedFileId;

		// Token: 0x04000546 RID: 1350
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
