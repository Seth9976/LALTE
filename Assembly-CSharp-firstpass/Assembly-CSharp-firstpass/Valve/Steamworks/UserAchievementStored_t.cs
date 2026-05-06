using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x0200012B RID: 299
	public struct UserAchievementStored_t
	{
		// Token: 0x0400059C RID: 1436
		public ulong m_nGameID;

		// Token: 0x0400059D RID: 1437
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bGroupAchievement;

		// Token: 0x0400059E RID: 1438
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_rgchAchievementName;

		// Token: 0x0400059F RID: 1439
		public uint m_nCurProgress;

		// Token: 0x040005A0 RID: 1440
		public uint m_nMaxProgress;

		// Token: 0x040005A1 RID: 1441
		public const int k_iCallback = 1103;
	}
}
