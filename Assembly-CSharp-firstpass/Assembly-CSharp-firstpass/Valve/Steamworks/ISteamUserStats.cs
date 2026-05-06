using System;

namespace Valve.Steamworks
{
	// Token: 0x0200001F RID: 31
	public abstract class ISteamUserStats
	{
		// Token: 0x06000158 RID: 344
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000159 RID: 345
		public abstract bool RequestCurrentStats();

		// Token: 0x0600015A RID: 346
		public abstract bool GetStat(string pchName, ref int pData);

		// Token: 0x0600015B RID: 347
		public abstract bool GetStat0(string pchName, ref float pData);

		// Token: 0x0600015C RID: 348
		public abstract bool SetStat(string pchName, int nData);

		// Token: 0x0600015D RID: 349
		public abstract bool SetStat0(string pchName, float fData);

		// Token: 0x0600015E RID: 350
		public abstract bool UpdateAvgRateStat(string pchName, float flCountThisSession, double dSessionLength);

		// Token: 0x0600015F RID: 351
		public abstract bool GetAchievement(string pchName, ref bool pbAchieved);

		// Token: 0x06000160 RID: 352
		public abstract bool SetAchievement(string pchName);

		// Token: 0x06000161 RID: 353
		public abstract bool ClearAchievement(string pchName);

		// Token: 0x06000162 RID: 354
		public abstract bool GetAchievementAndUnlockTime(string pchName, ref bool pbAchieved, ref uint punUnlockTime);

		// Token: 0x06000163 RID: 355
		public abstract bool StoreStats();

		// Token: 0x06000164 RID: 356
		public abstract int GetAchievementIcon(string pchName);

		// Token: 0x06000165 RID: 357
		public abstract string GetAchievementDisplayAttribute(string pchName, string pchKey);

		// Token: 0x06000166 RID: 358
		public abstract bool IndicateAchievementProgress(string pchName, uint nCurProgress, uint nMaxProgress);

		// Token: 0x06000167 RID: 359
		public abstract uint GetNumAchievements();

		// Token: 0x06000168 RID: 360
		public abstract string GetAchievementName(uint iAchievement);

		// Token: 0x06000169 RID: 361
		public abstract ulong RequestUserStats(ulong steamIDUser);

		// Token: 0x0600016A RID: 362
		public abstract bool GetUserStat(ulong steamIDUser, string pchName, ref int pData);

		// Token: 0x0600016B RID: 363
		public abstract bool GetUserStat0(ulong steamIDUser, string pchName, ref float pData);

		// Token: 0x0600016C RID: 364
		public abstract bool GetUserAchievement(ulong steamIDUser, string pchName, ref bool pbAchieved);

		// Token: 0x0600016D RID: 365
		public abstract bool GetUserAchievementAndUnlockTime(ulong steamIDUser, string pchName, ref bool pbAchieved, ref uint punUnlockTime);

		// Token: 0x0600016E RID: 366
		public abstract bool ResetAllStats(bool bAchievementsToo);

		// Token: 0x0600016F RID: 367
		public abstract ulong FindOrCreateLeaderboard(string pchLeaderboardName, uint eLeaderboardSortMethod, uint eLeaderboardDisplayType);

		// Token: 0x06000170 RID: 368
		public abstract ulong FindLeaderboard(string pchLeaderboardName);

		// Token: 0x06000171 RID: 369
		public abstract string GetLeaderboardName(ulong hSteamLeaderboard);

		// Token: 0x06000172 RID: 370
		public abstract int GetLeaderboardEntryCount(ulong hSteamLeaderboard);

		// Token: 0x06000173 RID: 371
		public abstract uint GetLeaderboardSortMethod(ulong hSteamLeaderboard);

		// Token: 0x06000174 RID: 372
		public abstract uint GetLeaderboardDisplayType(ulong hSteamLeaderboard);

		// Token: 0x06000175 RID: 373
		public abstract ulong DownloadLeaderboardEntries(ulong hSteamLeaderboard, uint eLeaderboardDataRequest, int nRangeStart, int nRangeEnd);

		// Token: 0x06000176 RID: 374
		public abstract ulong DownloadLeaderboardEntriesForUsers(ulong hSteamLeaderboard, CSteamID[] prgUsers);

		// Token: 0x06000177 RID: 375
		public abstract bool GetDownloadedLeaderboardEntry(ulong hSteamLeaderboardEntries, int index, ref LeaderboardEntry_t pLeaderboardEntry, ref int pDetails, int cDetailsMax);

		// Token: 0x06000178 RID: 376
		public abstract ulong UploadLeaderboardScore(ulong hSteamLeaderboard, uint eLeaderboardUploadScoreMethod, int nScore, ref int pScoreDetails, int cScoreDetailsCount);

		// Token: 0x06000179 RID: 377
		public abstract ulong AttachLeaderboardUGC(ulong hSteamLeaderboard, ulong hUGC);

		// Token: 0x0600017A RID: 378
		public abstract ulong GetNumberOfCurrentPlayers();

		// Token: 0x0600017B RID: 379
		public abstract ulong RequestGlobalAchievementPercentages();

		// Token: 0x0600017C RID: 380
		public abstract int GetMostAchievedAchievementInfo(string pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved);

		// Token: 0x0600017D RID: 381
		public abstract int GetNextMostAchievedAchievementInfo(int iIteratorPrevious, string pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved);

		// Token: 0x0600017E RID: 382
		public abstract bool GetAchievementAchievedPercent(string pchName, ref float pflPercent);

		// Token: 0x0600017F RID: 383
		public abstract ulong RequestGlobalStats(int nHistoryDays);

		// Token: 0x06000180 RID: 384
		public abstract bool GetGlobalStat(string pchStatName, ref long pData);

		// Token: 0x06000181 RID: 385
		public abstract bool GetGlobalStat0(string pchStatName, ref double pData);

		// Token: 0x06000182 RID: 386
		public abstract int GetGlobalStatHistory(string pchStatName, long[] pData);

		// Token: 0x06000183 RID: 387
		public abstract int GetGlobalStatHistory0(string pchStatName, double[] pData);
	}
}
