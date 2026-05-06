using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200014B RID: 331
	public struct UserFavoriteItemsListChanged_t
	{
		// Token: 0x0400061E RID: 1566
		public ulong m_nPublishedFileId;

		// Token: 0x0400061F RID: 1567
		public EResult m_eResult;

		// Token: 0x04000620 RID: 1568
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bWasAddRequest;
	}
}
