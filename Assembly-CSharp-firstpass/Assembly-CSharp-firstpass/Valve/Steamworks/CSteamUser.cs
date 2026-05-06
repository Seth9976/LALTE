using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000030 RID: 48
	public class CSteamUser : ISteamUser
	{
		// Token: 0x06000338 RID: 824 RVA: 0x00002CEC File Offset: 0x00000EEC
		public CSteamUser(IntPtr SteamUser)
		{
			this.m_pSteamUser = SteamUser;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00002CFB File Offset: 0x00000EFB
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamUser;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00002D03 File Offset: 0x00000F03
		private void CheckIfUsable()
		{
			if (this.m_pSteamUser == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002D22 File Offset: 0x00000F22
		public override uint GetHSteamUser()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_GetHSteamUser(this.m_pSteamUser);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002D35 File Offset: 0x00000F35
		public override bool BLoggedOn()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BLoggedOn(this.m_pSteamUser);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002D48 File Offset: 0x00000F48
		public override ulong GetSteamID()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_GetSteamID(this.m_pSteamUser);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00002D5B File Offset: 0x00000F5B
		public override int InitiateGameConnection(IntPtr pAuthBlob, int cbMaxAuthBlob, ulong steamIDGameServer, uint unIPServer, char usPortServer, bool bSecure)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_InitiateGameConnection(this.m_pSteamUser, pAuthBlob, cbMaxAuthBlob, steamIDGameServer, unIPServer, usPortServer, bSecure);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00002D77 File Offset: 0x00000F77
		public override void TerminateGameConnection(uint unIPServer, char usPortServer)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_TerminateGameConnection(this.m_pSteamUser, unIPServer, usPortServer);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00002D8C File Offset: 0x00000F8C
		public override void TrackAppUsageEvent(ulong gameID, int eAppUsageEvent, string pchExtraInfo)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_TrackAppUsageEvent(this.m_pSteamUser, gameID, eAppUsageEvent, pchExtraInfo);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00002DA4 File Offset: 0x00000FA4
		public override bool GetUserDataFolder(out string pchBuffer, int cubBuffer)
		{
			bool flag = false;
			this.CheckIfUsable();
			IntPtr intPtr = Marshal.AllocHGlobal(cubBuffer);
			if (NativeEntrypoints.SteamAPI_ISteamUser_GetUserDataFolder(this.m_pSteamUser, intPtr, cubBuffer))
			{
				flag = SGInteropHelpers.IntPtrToUTF8String(intPtr, out pchBuffer);
			}
			else
			{
				pchBuffer = string.Empty;
			}
			Marshal.FreeHGlobal(intPtr);
			return flag;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00002DE7 File Offset: 0x00000FE7
		public override void StartVoiceRecording()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_StartVoiceRecording(this.m_pSteamUser);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00002DFA File Offset: 0x00000FFA
		public override void StopVoiceRecording()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_StopVoiceRecording(this.m_pSteamUser);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002E0D File Offset: 0x0000100D
		public override uint GetAvailableVoice(ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated)
		{
			this.CheckIfUsable();
			pcbCompressed = 0U;
			pcbUncompressed_Deprecated = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUser_GetAvailableVoice(this.m_pSteamUser, ref pcbCompressed, ref pcbUncompressed_Deprecated, nUncompressedVoiceDesiredSampleRate_Deprecated);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002E2C File Offset: 0x0000102C
		public override uint GetVoice(bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated)
		{
			this.CheckIfUsable();
			nBytesWritten = 0U;
			nUncompressBytesWritten_Deprecated = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUser_GetVoice(this.m_pSteamUser, bWantCompressed, pDestBuffer, cbDestBufferSize, ref nBytesWritten, bWantUncompressed_Deprecated, pUncompressedDestBuffer_Deprecated, cbUncompressedDestBufferSize_Deprecated, ref nUncompressBytesWritten_Deprecated, nUncompressedVoiceDesiredSampleRate_Deprecated);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00002E61 File Offset: 0x00001061
		public override uint DecompressVoice(IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate)
		{
			this.CheckIfUsable();
			nBytesWritten = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUser_DecompressVoice(this.m_pSteamUser, pCompressed, cbCompressed, pDestBuffer, cbDestBufferSize, ref nBytesWritten, nDesiredSampleRate);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00002E81 File Offset: 0x00001081
		public override uint GetVoiceOptimalSampleRate()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_GetVoiceOptimalSampleRate(this.m_pSteamUser);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00002E94 File Offset: 0x00001094
		public override uint GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket)
		{
			this.CheckIfUsable();
			pcbTicket = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUser_GetAuthSessionTicket(this.m_pSteamUser, pTicket, cbMaxTicket, ref pcbTicket);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00002EAD File Offset: 0x000010AD
		public override uint BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, ulong steamID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BeginAuthSession(this.m_pSteamUser, pAuthTicket, cbAuthTicket, steamID);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002EC3 File Offset: 0x000010C3
		public override void EndAuthSession(ulong steamID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_EndAuthSession(this.m_pSteamUser, steamID);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00002ED7 File Offset: 0x000010D7
		public override void CancelAuthTicket(uint hAuthTicket)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_CancelAuthTicket(this.m_pSteamUser, hAuthTicket);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00002EEB File Offset: 0x000010EB
		public override uint UserHasLicenseForApp(ulong steamID, uint appID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_UserHasLicenseForApp(this.m_pSteamUser, steamID, appID);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00002F00 File Offset: 0x00001100
		public override bool BIsBehindNAT()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BIsBehindNAT(this.m_pSteamUser);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00002F13 File Offset: 0x00001113
		public override void AdvertiseGame(ulong steamIDGameServer, uint unIPServer, char usPortServer)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUser_AdvertiseGame(this.m_pSteamUser, steamIDGameServer, unIPServer, usPortServer);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00002F29 File Offset: 0x00001129
		public override ulong RequestEncryptedAppTicket(IntPtr pDataToInclude, int cbDataToInclude)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_RequestEncryptedAppTicket(this.m_pSteamUser, pDataToInclude, cbDataToInclude);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00002F3E File Offset: 0x0000113E
		public override bool GetEncryptedAppTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket)
		{
			this.CheckIfUsable();
			pcbTicket = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUser_GetEncryptedAppTicket(this.m_pSteamUser, pTicket, cbMaxTicket, ref pcbTicket);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00002F57 File Offset: 0x00001157
		public override int GetGameBadgeLevel(int nSeries, bool bFoil)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_GetGameBadgeLevel(this.m_pSteamUser, nSeries, bFoil);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00002F6C File Offset: 0x0000116C
		public override int GetPlayerSteamLevel()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_GetPlayerSteamLevel(this.m_pSteamUser);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00002F7F File Offset: 0x0000117F
		public override ulong RequestStoreAuthURL(string pchRedirectURL)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_RequestStoreAuthURL(this.m_pSteamUser, pchRedirectURL);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00002F93 File Offset: 0x00001193
		public override bool BIsPhoneVerified()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BIsPhoneVerified(this.m_pSteamUser);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002FA6 File Offset: 0x000011A6
		public override bool BIsTwoFactorEnabled()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BIsTwoFactorEnabled(this.m_pSteamUser);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002FB9 File Offset: 0x000011B9
		public override bool BIsPhoneIdentifying()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BIsPhoneIdentifying(this.m_pSteamUser);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002FCC File Offset: 0x000011CC
		public override bool BIsPhoneRequiringVerification()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUser_BIsPhoneRequiringVerification(this.m_pSteamUser);
		}

		// Token: 0x0400002D RID: 45
		private IntPtr m_pSteamUser;
	}
}
