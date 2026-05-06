using System;

namespace Valve.Steamworks
{
	// Token: 0x0200002E RID: 46
	public abstract class ISteamGameServerStats
	{
		// Token: 0x06000309 RID: 777
		public abstract IntPtr GetIntPtr();

		// Token: 0x0600030A RID: 778
		public abstract ulong RequestUserStats(ulong steamIDUser);

		// Token: 0x0600030B RID: 779
		public abstract bool GetUserStat(ulong steamIDUser, string pchName, ref int pData);

		// Token: 0x0600030C RID: 780
		public abstract bool GetUserStat0(ulong steamIDUser, string pchName, ref float pData);

		// Token: 0x0600030D RID: 781
		public abstract bool GetUserAchievement(ulong steamIDUser, string pchName, ref bool pbAchieved);

		// Token: 0x0600030E RID: 782
		public abstract bool SetUserStat(ulong steamIDUser, string pchName, int nData);

		// Token: 0x0600030F RID: 783
		public abstract bool SetUserStat0(ulong steamIDUser, string pchName, float fData);

		// Token: 0x06000310 RID: 784
		public abstract bool UpdateUserAvgRateStat(ulong steamIDUser, string pchName, float flCountThisSession, double dSessionLength);

		// Token: 0x06000311 RID: 785
		public abstract bool SetUserAchievement(ulong steamIDUser, string pchName);

		// Token: 0x06000312 RID: 786
		public abstract bool ClearUserAchievement(ulong steamIDUser, string pchName);

		// Token: 0x06000313 RID: 787
		public abstract ulong StoreUserStats(ulong steamIDUser);
	}
}
