using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000171 RID: 369
	public struct SteamInventoryEligiblePromoItemDefIDs_t
	{
		// Token: 0x04000697 RID: 1687
		public EResult m_result;

		// Token: 0x04000698 RID: 1688
		public ulong m_steamID;

		// Token: 0x04000699 RID: 1689
		public int m_numEligiblePromoItemDefs;

		// Token: 0x0400069A RID: 1690
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
