using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200014D RID: 333
	public struct GetUserItemVoteResult_t
	{
		// Token: 0x04000624 RID: 1572
		public ulong m_nPublishedFileId;

		// Token: 0x04000625 RID: 1573
		public EResult m_eResult;

		// Token: 0x04000626 RID: 1574
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVotedUp;

		// Token: 0x04000627 RID: 1575
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVotedDown;

		// Token: 0x04000628 RID: 1576
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVoteSkipped;
	}
}
