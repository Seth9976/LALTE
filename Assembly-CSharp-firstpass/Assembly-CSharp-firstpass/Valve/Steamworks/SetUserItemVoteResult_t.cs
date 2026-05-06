using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200014C RID: 332
	public struct SetUserItemVoteResult_t
	{
		// Token: 0x04000621 RID: 1569
		public ulong m_nPublishedFileId;

		// Token: 0x04000622 RID: 1570
		public EResult m_eResult;

		// Token: 0x04000623 RID: 1571
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVoteUp;
	}
}
