using System;

namespace Valve.Steamworks
{
	// Token: 0x02000020 RID: 32
	public abstract class ISteamApps
	{
		// Token: 0x06000185 RID: 389
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000186 RID: 390
		public abstract bool BIsSubscribed();

		// Token: 0x06000187 RID: 391
		public abstract bool BIsLowViolence();

		// Token: 0x06000188 RID: 392
		public abstract bool BIsCybercafe();

		// Token: 0x06000189 RID: 393
		public abstract bool BIsVACBanned();

		// Token: 0x0600018A RID: 394
		public abstract string GetCurrentGameLanguage();

		// Token: 0x0600018B RID: 395
		public abstract string GetAvailableGameLanguages();

		// Token: 0x0600018C RID: 396
		public abstract bool BIsSubscribedApp(uint appID);

		// Token: 0x0600018D RID: 397
		public abstract bool BIsDlcInstalled(uint appID);

		// Token: 0x0600018E RID: 398
		public abstract uint GetEarliestPurchaseUnixTime(uint nAppID);

		// Token: 0x0600018F RID: 399
		public abstract bool BIsSubscribedFromFreeWeekend();

		// Token: 0x06000190 RID: 400
		public abstract int GetDLCCount();

		// Token: 0x06000191 RID: 401
		public abstract bool BGetDLCDataByIndex(int iDLC, ref uint pAppID, ref bool pbAvailable, string pchName, int cchNameBufferSize);

		// Token: 0x06000192 RID: 402
		public abstract void InstallDLC(uint nAppID);

		// Token: 0x06000193 RID: 403
		public abstract void UninstallDLC(uint nAppID);

		// Token: 0x06000194 RID: 404
		public abstract void RequestAppProofOfPurchaseKey(uint nAppID);

		// Token: 0x06000195 RID: 405
		public abstract bool GetCurrentBetaName(string pchName, int cchNameBufferSize);

		// Token: 0x06000196 RID: 406
		public abstract bool MarkContentCorrupt(bool bMissingFilesOnly);

		// Token: 0x06000197 RID: 407
		public abstract uint GetInstalledDepots(uint appID, ref uint pvecDepots, uint cMaxDepots);

		// Token: 0x06000198 RID: 408
		public abstract uint GetAppInstallDir(uint appID, string pchFolder, uint cchFolderBufferSize);

		// Token: 0x06000199 RID: 409
		public abstract bool BIsAppInstalled(uint appID);

		// Token: 0x0600019A RID: 410
		public abstract ulong GetAppOwner();

		// Token: 0x0600019B RID: 411
		public abstract string GetLaunchQueryParam(string pchKey);

		// Token: 0x0600019C RID: 412
		public abstract bool GetDlcDownloadProgress(uint nAppID, ref ulong punBytesDownloaded, ref ulong punBytesTotal);

		// Token: 0x0600019D RID: 413
		public abstract int GetAppBuildId();

		// Token: 0x0600019E RID: 414
		public abstract void RequestAllProofOfPurchaseKeys();

		// Token: 0x0600019F RID: 415
		public abstract ulong GetFileDetails(string pszFileName);
	}
}
