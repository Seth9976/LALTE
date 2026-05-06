using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000149 RID: 329
	public struct SubmitItemUpdateResult_t
	{
		// Token: 0x04000618 RID: 1560
		public EResult m_eResult;

		// Token: 0x04000619 RID: 1561
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;

		// Token: 0x0400061A RID: 1562
		public ulong m_nPublishedFileId;
	}
}
