using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200003A RID: 58
	public class CSteamUserStats : ISteamUserStats
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00004539 File Offset: 0x00002739
		public CSteamUserStats(IntPtr SteamUserStats)
		{
			this.m_pSteamUserStats = SteamUserStats;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00004548 File Offset: 0x00002748
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamUserStats;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00004550 File Offset: 0x00002750
		private void CheckIfUsable()
		{
			if (this.m_pSteamUserStats == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000456F File Offset: 0x0000276F
		public override bool RequestCurrentStats()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_RequestCurrentStats(this.m_pSteamUserStats);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00004582 File Offset: 0x00002782
		public override bool GetStat(string pchName, ref int pData)
		{
			this.CheckIfUsable();
			pData = 0;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetStat(this.m_pSteamUserStats, pchName, ref pData);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000459A File Offset: 0x0000279A
		public override bool GetStat0(string pchName, ref float pData)
		{
			this.CheckIfUsable();
			pData = 0f;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetStat0(this.m_pSteamUserStats, pchName, ref pData);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000045B6 File Offset: 0x000027B6
		public override bool SetStat(string pchName, int nData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_SetStat(this.m_pSteamUserStats, pchName, nData);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000045CB File Offset: 0x000027CB
		public override bool SetStat0(string pchName, float fData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_SetStat0(this.m_pSteamUserStats, pchName, fData);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000045E0 File Offset: 0x000027E0
		public override bool UpdateAvgRateStat(string pchName, float flCountThisSession, double dSessionLength)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_UpdateAvgRateStat(this.m_pSteamUserStats, pchName, flCountThisSession, dSessionLength);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000045F6 File Offset: 0x000027F6
		public override bool GetAchievement(string pchName, ref bool pbAchieved)
		{
			this.CheckIfUsable();
			pbAchieved = false;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetAchievement(this.m_pSteamUserStats, pchName, ref pbAchieved);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000460E File Offset: 0x0000280E
		public override bool SetAchievement(string pchName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_SetAchievement(this.m_pSteamUserStats, pchName);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00004622 File Offset: 0x00002822
		public override bool ClearAchievement(string pchName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_ClearAchievement(this.m_pSteamUserStats, pchName);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00004636 File Offset: 0x00002836
		public override bool GetAchievementAndUnlockTime(string pchName, ref bool pbAchieved, ref uint punUnlockTime)
		{
			this.CheckIfUsable();
			pbAchieved = false;
			punUnlockTime = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetAchievementAndUnlockTime(this.m_pSteamUserStats, pchName, ref pbAchieved, ref punUnlockTime);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00004652 File Offset: 0x00002852
		public override bool StoreStats()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_StoreStats(this.m_pSteamUserStats);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00004665 File Offset: 0x00002865
		public override int GetAchievementIcon(string pchName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetAchievementIcon(this.m_pSteamUserStats, pchName);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00004679 File Offset: 0x00002879
		public override string GetAchievementDisplayAttribute(string pchName, string pchKey)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamUserStats_GetAchievementDisplayAttribute(this.m_pSteamUserStats, pchName, pchKey));
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00004693 File Offset: 0x00002893
		public override bool IndicateAchievementProgress(string pchName, uint nCurProgress, uint nMaxProgress)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_IndicateAchievementProgress(this.m_pSteamUserStats, pchName, nCurProgress, nMaxProgress);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000046A9 File Offset: 0x000028A9
		public override uint GetNumAchievements()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetNumAchievements(this.m_pSteamUserStats);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x000046BC File Offset: 0x000028BC
		public override string GetAchievementName(uint iAchievement)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamUserStats_GetAchievementName(this.m_pSteamUserStats, iAchievement));
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000046D5 File Offset: 0x000028D5
		public override ulong RequestUserStats(ulong steamIDUser)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_RequestUserStats(this.m_pSteamUserStats, steamIDUser);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000046E9 File Offset: 0x000028E9
		public override bool GetUserStat(ulong steamIDUser, string pchName, ref int pData)
		{
			this.CheckIfUsable();
			pData = 0;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetUserStat(this.m_pSteamUserStats, steamIDUser, pchName, ref pData);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00004702 File Offset: 0x00002902
		public override bool GetUserStat0(ulong steamIDUser, string pchName, ref float pData)
		{
			this.CheckIfUsable();
			pData = 0f;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetUserStat0(this.m_pSteamUserStats, steamIDUser, pchName, ref pData);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0000471F File Offset: 0x0000291F
		public override bool GetUserAchievement(ulong steamIDUser, string pchName, ref bool pbAchieved)
		{
			this.CheckIfUsable();
			pbAchieved = false;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetUserAchievement(this.m_pSteamUserStats, steamIDUser, pchName, ref pbAchieved);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00004738 File Offset: 0x00002938
		public override bool GetUserAchievementAndUnlockTime(ulong steamIDUser, string pchName, ref bool pbAchieved, ref uint punUnlockTime)
		{
			this.CheckIfUsable();
			pbAchieved = false;
			punUnlockTime = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetUserAchievementAndUnlockTime(this.m_pSteamUserStats, steamIDUser, pchName, ref pbAchieved, ref punUnlockTime);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00004757 File Offset: 0x00002957
		public override bool ResetAllStats(bool bAchievementsToo)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_ResetAllStats(this.m_pSteamUserStats, bAchievementsToo);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000476B File Offset: 0x0000296B
		public override ulong FindOrCreateLeaderboard(string pchLeaderboardName, uint eLeaderboardSortMethod, uint eLeaderboardDisplayType)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_FindOrCreateLeaderboard(this.m_pSteamUserStats, pchLeaderboardName, eLeaderboardSortMethod, eLeaderboardDisplayType);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00004781 File Offset: 0x00002981
		public override ulong FindLeaderboard(string pchLeaderboardName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_FindLeaderboard(this.m_pSteamUserStats, pchLeaderboardName);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00004795 File Offset: 0x00002995
		public override string GetLeaderboardName(ulong hSteamLeaderboard)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamUserStats_GetLeaderboardName(this.m_pSteamUserStats, hSteamLeaderboard));
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000047AE File Offset: 0x000029AE
		public override int GetLeaderboardEntryCount(ulong hSteamLeaderboard)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetLeaderboardEntryCount(this.m_pSteamUserStats, hSteamLeaderboard);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000047C2 File Offset: 0x000029C2
		public override uint GetLeaderboardSortMethod(ulong hSteamLeaderboard)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetLeaderboardSortMethod(this.m_pSteamUserStats, hSteamLeaderboard);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000047D6 File Offset: 0x000029D6
		public override uint GetLeaderboardDisplayType(ulong hSteamLeaderboard)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetLeaderboardDisplayType(this.m_pSteamUserStats, hSteamLeaderboard);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000047EA File Offset: 0x000029EA
		public override ulong DownloadLeaderboardEntries(ulong hSteamLeaderboard, uint eLeaderboardDataRequest, int nRangeStart, int nRangeEnd)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_DownloadLeaderboardEntries(this.m_pSteamUserStats, hSteamLeaderboard, eLeaderboardDataRequest, nRangeStart, nRangeEnd);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00004802 File Offset: 0x00002A02
		public override ulong DownloadLeaderboardEntriesForUsers(ulong hSteamLeaderboard, CSteamID[] prgUsers)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_DownloadLeaderboardEntriesForUsers(this.m_pSteamUserStats, hSteamLeaderboard, prgUsers, prgUsers.Length);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000481A File Offset: 0x00002A1A
		public override bool GetDownloadedLeaderboardEntry(ulong hSteamLeaderboardEntries, int index, ref LeaderboardEntry_t pLeaderboardEntry, ref int pDetails, int cDetailsMax)
		{
			this.CheckIfUsable();
			pDetails = 0;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetDownloadedLeaderboardEntry(this.m_pSteamUserStats, hSteamLeaderboardEntries, index, ref pLeaderboardEntry, ref pDetails, cDetailsMax);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00004838 File Offset: 0x00002A38
		public override ulong UploadLeaderboardScore(ulong hSteamLeaderboard, uint eLeaderboardUploadScoreMethod, int nScore, ref int pScoreDetails, int cScoreDetailsCount)
		{
			this.CheckIfUsable();
			pScoreDetails = 0;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_UploadLeaderboardScore(this.m_pSteamUserStats, hSteamLeaderboard, eLeaderboardUploadScoreMethod, nScore, ref pScoreDetails, cScoreDetailsCount);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00004856 File Offset: 0x00002A56
		public override ulong AttachLeaderboardUGC(ulong hSteamLeaderboard, ulong hUGC)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_AttachLeaderboardUGC(this.m_pSteamUserStats, hSteamLeaderboard, hUGC);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0000486B File Offset: 0x00002A6B
		public override ulong GetNumberOfCurrentPlayers()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetNumberOfCurrentPlayers(this.m_pSteamUserStats);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0000487E File Offset: 0x00002A7E
		public override ulong RequestGlobalAchievementPercentages()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_RequestGlobalAchievementPercentages(this.m_pSteamUserStats);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00004891 File Offset: 0x00002A91
		public override int GetMostAchievedAchievementInfo(string pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved)
		{
			this.CheckIfUsable();
			pflPercent = 0f;
			pbAchieved = false;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetMostAchievedAchievementInfo(this.m_pSteamUserStats, pchName, unNameBufLen, ref pflPercent, ref pbAchieved);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000048B4 File Offset: 0x00002AB4
		public override int GetNextMostAchievedAchievementInfo(int iIteratorPrevious, string pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved)
		{
			this.CheckIfUsable();
			pflPercent = 0f;
			pbAchieved = false;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetNextMostAchievedAchievementInfo(this.m_pSteamUserStats, iIteratorPrevious, pchName, unNameBufLen, ref pflPercent, ref pbAchieved);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000048DA File Offset: 0x00002ADA
		public override bool GetAchievementAchievedPercent(string pchName, ref float pflPercent)
		{
			this.CheckIfUsable();
			pflPercent = 0f;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetAchievementAchievedPercent(this.m_pSteamUserStats, pchName, ref pflPercent);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000048F6 File Offset: 0x00002AF6
		public override ulong RequestGlobalStats(int nHistoryDays)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_RequestGlobalStats(this.m_pSteamUserStats, nHistoryDays);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000490A File Offset: 0x00002B0A
		public override bool GetGlobalStat(string pchStatName, ref long pData)
		{
			this.CheckIfUsable();
			pData = 0L;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetGlobalStat(this.m_pSteamUserStats, pchStatName, ref pData);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00004923 File Offset: 0x00002B23
		public override bool GetGlobalStat0(string pchStatName, ref double pData)
		{
			this.CheckIfUsable();
			pData = 0.0;
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetGlobalStat0(this.m_pSteamUserStats, pchStatName, ref pData);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00004943 File Offset: 0x00002B43
		public override int GetGlobalStatHistory(string pchStatName, long[] pData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetGlobalStatHistory(this.m_pSteamUserStats, pchStatName, pData, (uint)pData.Length);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000495B File Offset: 0x00002B5B
		public override int GetGlobalStatHistory0(string pchStatName, double[] pData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUserStats_GetGlobalStatHistory0(this.m_pSteamUserStats, pchStatName, pData, (uint)pData.Length);
		}

		// Token: 0x04000037 RID: 55
		private IntPtr m_pSteamUserStats;
	}
}
