using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000148 RID: 328
	public struct CreateItemResult_t
	{
		// Token: 0x04000615 RID: 1557
		public EResult m_eResult;

		// Token: 0x04000616 RID: 1558
		public ulong m_nPublishedFileId;

		// Token: 0x04000617 RID: 1559
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
