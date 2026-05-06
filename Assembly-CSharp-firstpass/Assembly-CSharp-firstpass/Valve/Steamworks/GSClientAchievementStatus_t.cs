using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200017B RID: 379
	public struct GSClientAchievementStatus_t
	{
		// Token: 0x040006C3 RID: 1731
		public ulong m_SteamID;

		// Token: 0x040006C4 RID: 1732
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_pchAchievement;

		// Token: 0x040006C5 RID: 1733
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUnlocked;
	}
}
