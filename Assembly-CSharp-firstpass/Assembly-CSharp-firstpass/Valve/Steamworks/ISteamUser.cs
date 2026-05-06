using System;

namespace Valve.Steamworks
{
	// Token: 0x02000015 RID: 21
	public abstract class ISteamUser
	{
		// Token: 0x06000049 RID: 73
		public abstract IntPtr GetIntPtr();

		// Token: 0x0600004A RID: 74
		public abstract uint GetHSteamUser();

		// Token: 0x0600004B RID: 75
		public abstract bool BLoggedOn();

		// Token: 0x0600004C RID: 76
		public abstract ulong GetSteamID();

		// Token: 0x0600004D RID: 77
		public abstract int InitiateGameConnection(IntPtr pAuthBlob, int cbMaxAuthBlob, ulong steamIDGameServer, uint unIPServer, char usPortServer, bool bSecure);

		// Token: 0x0600004E RID: 78
		public abstract void TerminateGameConnection(uint unIPServer, char usPortServer);

		// Token: 0x0600004F RID: 79
		public abstract void TrackAppUsageEvent(ulong gameID, int eAppUsageEvent, string pchExtraInfo);

		// Token: 0x06000050 RID: 80
		public abstract bool GetUserDataFolder(out string pchBuffer, int cubBuffer);

		// Token: 0x06000051 RID: 81
		public abstract void StartVoiceRecording();

		// Token: 0x06000052 RID: 82
		public abstract void StopVoiceRecording();

		// Token: 0x06000053 RID: 83
		public abstract uint GetAvailableVoice(ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated);

		// Token: 0x06000054 RID: 84
		public abstract uint GetVoice(bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated);

		// Token: 0x06000055 RID: 85
		public abstract uint DecompressVoice(IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate);

		// Token: 0x06000056 RID: 86
		public abstract uint GetVoiceOptimalSampleRate();

		// Token: 0x06000057 RID: 87
		public abstract uint GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);

		// Token: 0x06000058 RID: 88
		public abstract uint BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, ulong steamID);

		// Token: 0x06000059 RID: 89
		public abstract void EndAuthSession(ulong steamID);

		// Token: 0x0600005A RID: 90
		public abstract void CancelAuthTicket(uint hAuthTicket);

		// Token: 0x0600005B RID: 91
		public abstract uint UserHasLicenseForApp(ulong steamID, uint appID);

		// Token: 0x0600005C RID: 92
		public abstract bool BIsBehindNAT();

		// Token: 0x0600005D RID: 93
		public abstract void AdvertiseGame(ulong steamIDGameServer, uint unIPServer, char usPortServer);

		// Token: 0x0600005E RID: 94
		public abstract ulong RequestEncryptedAppTicket(IntPtr pDataToInclude, int cbDataToInclude);

		// Token: 0x0600005F RID: 95
		public abstract bool GetEncryptedAppTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);

		// Token: 0x06000060 RID: 96
		public abstract int GetGameBadgeLevel(int nSeries, bool bFoil);

		// Token: 0x06000061 RID: 97
		public abstract int GetPlayerSteamLevel();

		// Token: 0x06000062 RID: 98
		public abstract ulong RequestStoreAuthURL(string pchRedirectURL);

		// Token: 0x06000063 RID: 99
		public abstract bool BIsPhoneVerified();

		// Token: 0x06000064 RID: 100
		public abstract bool BIsTwoFactorEnabled();

		// Token: 0x06000065 RID: 101
		public abstract bool BIsPhoneIdentifying();

		// Token: 0x06000066 RID: 102
		public abstract bool BIsPhoneRequiringVerification();
	}
}
