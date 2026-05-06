using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200003B RID: 59
	public class CSteamApps : ISteamApps
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x00004973 File Offset: 0x00002B73
		public CSteamApps(IntPtr SteamApps)
		{
			this.m_pSteamApps = SteamApps;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00004982 File Offset: 0x00002B82
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamApps;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000498A File Offset: 0x00002B8A
		private void CheckIfUsable()
		{
			if (this.m_pSteamApps == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000049A9 File Offset: 0x00002BA9
		public override bool BIsSubscribed()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsSubscribed(this.m_pSteamApps);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000049BC File Offset: 0x00002BBC
		public override bool BIsLowViolence()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsLowViolence(this.m_pSteamApps);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000049CF File Offset: 0x00002BCF
		public override bool BIsCybercafe()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsCybercafe(this.m_pSteamApps);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000049E2 File Offset: 0x00002BE2
		public override bool BIsVACBanned()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsVACBanned(this.m_pSteamApps);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000049F5 File Offset: 0x00002BF5
		public override string GetCurrentGameLanguage()
		{
			this.CheckIfUsable();
			return SGInteropHelpers.IntPtrToUTF8String(NativeEntrypoints.SteamAPI_ISteamApps_GetCurrentGameLanguage(this.m_pSteamApps));
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00004A0D File Offset: 0x00002C0D
		public override string GetAvailableGameLanguages()
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamApps_GetAvailableGameLanguages(this.m_pSteamApps));
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00004A25 File Offset: 0x00002C25
		public override bool BIsSubscribedApp(uint appID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsSubscribedApp(this.m_pSteamApps, appID);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00004A39 File Offset: 0x00002C39
		public override bool BIsDlcInstalled(uint appID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsDlcInstalled(this.m_pSteamApps, appID);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00004A4D File Offset: 0x00002C4D
		public override uint GetEarliestPurchaseUnixTime(uint nAppID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetEarliestPurchaseUnixTime(this.m_pSteamApps, nAppID);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00004A61 File Offset: 0x00002C61
		public override bool BIsSubscribedFromFreeWeekend()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsSubscribedFromFreeWeekend(this.m_pSteamApps);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00004A74 File Offset: 0x00002C74
		public override int GetDLCCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetDLCCount(this.m_pSteamApps);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00004A87 File Offset: 0x00002C87
		public override bool BGetDLCDataByIndex(int iDLC, ref uint pAppID, ref bool pbAvailable, string pchName, int cchNameBufferSize)
		{
			this.CheckIfUsable();
			pAppID = 0U;
			pbAvailable = false;
			return NativeEntrypoints.SteamAPI_ISteamApps_BGetDLCDataByIndex(this.m_pSteamApps, iDLC, ref pAppID, ref pbAvailable, pchName, cchNameBufferSize);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00004AA7 File Offset: 0x00002CA7
		public override void InstallDLC(uint nAppID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamApps_InstallDLC(this.m_pSteamApps, nAppID);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00004ABB File Offset: 0x00002CBB
		public override void UninstallDLC(uint nAppID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamApps_UninstallDLC(this.m_pSteamApps, nAppID);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00004ACF File Offset: 0x00002CCF
		public override void RequestAppProofOfPurchaseKey(uint nAppID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamApps_RequestAppProofOfPurchaseKey(this.m_pSteamApps, nAppID);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00004AE3 File Offset: 0x00002CE3
		public override bool GetCurrentBetaName(string pchName, int cchNameBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetCurrentBetaName(this.m_pSteamApps, pchName, cchNameBufferSize);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00004AF8 File Offset: 0x00002CF8
		public override bool MarkContentCorrupt(bool bMissingFilesOnly)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_MarkContentCorrupt(this.m_pSteamApps, bMissingFilesOnly);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00004B0C File Offset: 0x00002D0C
		public override uint GetInstalledDepots(uint appID, ref uint pvecDepots, uint cMaxDepots)
		{
			this.CheckIfUsable();
			pvecDepots = 0U;
			return NativeEntrypoints.SteamAPI_ISteamApps_GetInstalledDepots(this.m_pSteamApps, appID, ref pvecDepots, cMaxDepots);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00004B25 File Offset: 0x00002D25
		public override uint GetAppInstallDir(uint appID, string pchFolder, uint cchFolderBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetAppInstallDir(this.m_pSteamApps, appID, pchFolder, cchFolderBufferSize);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00004B3B File Offset: 0x00002D3B
		public override bool BIsAppInstalled(uint appID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_BIsAppInstalled(this.m_pSteamApps, appID);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00004B4F File Offset: 0x00002D4F
		public override ulong GetAppOwner()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetAppOwner(this.m_pSteamApps);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00004B62 File Offset: 0x00002D62
		public override string GetLaunchQueryParam(string pchKey)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamApps_GetLaunchQueryParam(this.m_pSteamApps, pchKey));
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00004B7B File Offset: 0x00002D7B
		public override bool GetDlcDownloadProgress(uint nAppID, ref ulong punBytesDownloaded, ref ulong punBytesTotal)
		{
			this.CheckIfUsable();
			punBytesDownloaded = 0UL;
			punBytesTotal = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamApps_GetDlcDownloadProgress(this.m_pSteamApps, nAppID, ref punBytesDownloaded, ref punBytesTotal);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00004B99 File Offset: 0x00002D99
		public override int GetAppBuildId()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetAppBuildId(this.m_pSteamApps);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00004BAC File Offset: 0x00002DAC
		public override void RequestAllProofOfPurchaseKeys()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamApps_RequestAllProofOfPurchaseKeys(this.m_pSteamApps);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00004BBF File Offset: 0x00002DBF
		public override ulong GetFileDetails(string pszFileName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamApps_GetFileDetails(this.m_pSteamApps, pszFileName);
		}

		// Token: 0x04000038 RID: 56
		private IntPtr m_pSteamApps;
	}
}
