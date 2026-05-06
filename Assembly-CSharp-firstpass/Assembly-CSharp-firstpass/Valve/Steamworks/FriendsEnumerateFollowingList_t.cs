using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000F6 RID: 246
	public struct FriendsEnumerateFollowingList_t
	{
		// Token: 0x040004D5 RID: 1237
		public EResult m_eResult;

		// Token: 0x040004D6 RID: 1238
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50, ArraySubType = UnmanagedType.U8)]
		public CSteamID[] m_rgSteamID;

		// Token: 0x040004D7 RID: 1239
		public int m_nResultsReturned;

		// Token: 0x040004D8 RID: 1240
		public int m_nTotalResultCount;
	}
}
