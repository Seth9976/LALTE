using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000049 RID: 73
	public class CSteamGameServerStats : ISteamGameServerStats
	{
		// Token: 0x06000611 RID: 1553 RVA: 0x00006CFA File Offset: 0x00004EFA
		public CSteamGameServerStats(IntPtr SteamGameServerStats)
		{
			this.m_pSteamGameServerStats = SteamGameServerStats;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00006D09 File Offset: 0x00004F09
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamGameServerStats;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00006D11 File Offset: 0x00004F11
		private void CheckIfUsable()
		{
			if (this.m_pSteamGameServerStats == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00006D30 File Offset: 0x00004F30
		public override ulong RequestUserStats(ulong steamIDUser)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_RequestUserStats(this.m_pSteamGameServerStats, steamIDUser);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00006D44 File Offset: 0x00004F44
		public override bool GetUserStat(ulong steamIDUser, string pchName, ref int pData)
		{
			this.CheckIfUsable();
			pData = 0;
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_GetUserStat(this.m_pSteamGameServerStats, steamIDUser, pchName, ref pData);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00006D5D File Offset: 0x00004F5D
		public override bool GetUserStat0(ulong steamIDUser, string pchName, ref float pData)
		{
			this.CheckIfUsable();
			pData = 0f;
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_GetUserStat0(this.m_pSteamGameServerStats, steamIDUser, pchName, ref pData);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00006D7A File Offset: 0x00004F7A
		public override bool GetUserAchievement(ulong steamIDUser, string pchName, ref bool pbAchieved)
		{
			this.CheckIfUsable();
			pbAchieved = false;
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_GetUserAchievement(this.m_pSteamGameServerStats, steamIDUser, pchName, ref pbAchieved);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00006D93 File Offset: 0x00004F93
		public override bool SetUserStat(ulong steamIDUser, string pchName, int nData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_SetUserStat(this.m_pSteamGameServerStats, steamIDUser, pchName, nData);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00006DA9 File Offset: 0x00004FA9
		public override bool SetUserStat0(ulong steamIDUser, string pchName, float fData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_SetUserStat0(this.m_pSteamGameServerStats, steamIDUser, pchName, fData);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00006DBF File Offset: 0x00004FBF
		public override bool UpdateUserAvgRateStat(ulong steamIDUser, string pchName, float flCountThisSession, double dSessionLength)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_UpdateUserAvgRateStat(this.m_pSteamGameServerStats, steamIDUser, pchName, flCountThisSession, dSessionLength);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00006DD7 File Offset: 0x00004FD7
		public override bool SetUserAchievement(ulong steamIDUser, string pchName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_SetUserAchievement(this.m_pSteamGameServerStats, steamIDUser, pchName);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00006DEC File Offset: 0x00004FEC
		public override bool ClearUserAchievement(ulong steamIDUser, string pchName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_ClearUserAchievement(this.m_pSteamGameServerStats, steamIDUser, pchName);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00006E01 File Offset: 0x00005001
		public override ulong StoreUserStats(ulong steamIDUser)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServerStats_StoreUserStats(this.m_pSteamGameServerStats, steamIDUser);
		}

		// Token: 0x04000046 RID: 70
		private IntPtr m_pSteamGameServerStats;
	}
}
