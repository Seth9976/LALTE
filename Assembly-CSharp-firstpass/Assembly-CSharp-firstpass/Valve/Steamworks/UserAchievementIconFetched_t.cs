using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000131 RID: 305
	public struct UserAchievementIconFetched_t
	{
		// Token: 0x040005B0 RID: 1456
		public ulong m_nGameID;

		// Token: 0x040005B1 RID: 1457
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_rgchAchievementName;

		// Token: 0x040005B2 RID: 1458
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAchieved;

		// Token: 0x040005B3 RID: 1459
		public int m_nIconHandle;
	}
}
