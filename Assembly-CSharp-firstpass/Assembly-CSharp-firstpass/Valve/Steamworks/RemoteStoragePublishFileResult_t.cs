using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000111 RID: 273
	public struct RemoteStoragePublishFileResult_t
	{
		// Token: 0x04000532 RID: 1330
		public EResult m_eResult;

		// Token: 0x04000533 RID: 1331
		public ulong m_nPublishedFileId;

		// Token: 0x04000534 RID: 1332
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
