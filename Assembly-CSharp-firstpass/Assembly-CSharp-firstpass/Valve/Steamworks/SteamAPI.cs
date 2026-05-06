using System;

namespace Valve.Steamworks
{
	// Token: 0x02000185 RID: 389
	public class SteamAPI
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x0000874F File Offset: 0x0000694F
		public static bool Init(uint appId)
		{
			return !SteamAPIInterop.SteamAPI_RestartAppIfNecessary(appId) && SteamAPIInterop.SteamAPI_Init();
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00008760 File Offset: 0x00006960
		public static void Shutdown()
		{
			SteamAPIInterop.SteamAPI_Shutdown();
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00008768 File Offset: 0x00006968
		public static int SteamAPI_GetHSteamUser()
		{
			return SteamAPIInterop.SteamAPI_GetHSteamUser();
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0000876F File Offset: 0x0000696F
		public static int SteamAPI_GetHSteamPipe()
		{
			return SteamAPIInterop.SteamAPI_GetHSteamPipe();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00008776 File Offset: 0x00006976
		public static void RunCallbacks()
		{
			SteamAPIInterop.SteamAPI_RunCallbacks();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0000877D File Offset: 0x0000697D
		public static void RegisterCallback(IntPtr pCallback, int iCallback)
		{
			SteamAPIInterop.SteamAPI_RegisterCallback(pCallback, iCallback);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00008786 File Offset: 0x00006986
		public static void UnregisterCallback(IntPtr pCallback)
		{
			SteamAPIInterop.SteamAPI_UnregisterCallback(pCallback);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0000878E File Offset: 0x0000698E
		public static void SteamAPI_RegisterCallResult(IntPtr pCallback, ulong nHandle)
		{
			SteamAPIInterop.SteamAPI_RegisterCallResult(pCallback, nHandle);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00008797 File Offset: 0x00006997
		public static void SteamAPI_UnregisterCallResult(IntPtr pCallback, ulong nHandle)
		{
			SteamAPIInterop.SteamAPI_UnregisterCallResult(pCallback, nHandle);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000087A0 File Offset: 0x000069A0
		public static ISteamClient SteamClient()
		{
			return new CSteamClient(SteamAPIInterop.SteamClient());
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000087AC File Offset: 0x000069AC
		public static ISteamUser SteamUser()
		{
			return new CSteamUser(SteamAPIInterop.SteamUser());
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000087B8 File Offset: 0x000069B8
		public static ISteamFriends SteamFriends()
		{
			return new CSteamFriends(SteamAPIInterop.SteamFriends());
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000087C4 File Offset: 0x000069C4
		public static ISteamUtils SteamUtils()
		{
			return new CSteamUtils(SteamAPIInterop.SteamUtils());
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000087D0 File Offset: 0x000069D0
		public static ISteamMatchmaking SteamMatchmaking()
		{
			return new CSteamMatchmaking(SteamAPIInterop.SteamMatchmaking());
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000087DC File Offset: 0x000069DC
		public static ISteamMatchmakingServerListResponse SteamMatchmakingServerListResponse()
		{
			return new CSteamMatchmakingServerListResponse(SteamAPIInterop.SteamMatchmakingServerListResponse());
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000087E8 File Offset: 0x000069E8
		public static ISteamMatchmakingPingResponse SteamMatchmakingPingResponse()
		{
			return new CSteamMatchmakingPingResponse(SteamAPIInterop.SteamMatchmakingPingResponse());
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000087F4 File Offset: 0x000069F4
		public static ISteamMatchmakingPlayersResponse SteamMatchmakingPlayersResponse()
		{
			return new CSteamMatchmakingPlayersResponse(SteamAPIInterop.SteamMatchmakingPlayersResponse());
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00008800 File Offset: 0x00006A00
		public static ISteamMatchmakingRulesResponse SteamMatchmakingRulesResponse()
		{
			return new CSteamMatchmakingRulesResponse(SteamAPIInterop.SteamMatchmakingRulesResponse());
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0000880C File Offset: 0x00006A0C
		public static ISteamMatchmakingServers SteamMatchmakingServers()
		{
			return new CSteamMatchmakingServers(SteamAPIInterop.SteamMatchmakingServers());
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00008818 File Offset: 0x00006A18
		public static ISteamRemoteStorage SteamRemoteStorage()
		{
			return new CSteamRemoteStorage(SteamAPIInterop.SteamRemoteStorage());
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00008824 File Offset: 0x00006A24
		public static ISteamUserStats SteamUserStats()
		{
			return new CSteamUserStats(SteamAPIInterop.SteamUserStats());
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00008830 File Offset: 0x00006A30
		public static ISteamApps SteamApps()
		{
			return new CSteamApps(SteamAPIInterop.SteamApps());
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0000883C File Offset: 0x00006A3C
		public static ISteamNetworking SteamNetworking()
		{
			return new CSteamNetworking(SteamAPIInterop.SteamNetworking());
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00008848 File Offset: 0x00006A48
		public static ISteamScreenshots SteamScreenshots()
		{
			return new CSteamScreenshots(SteamAPIInterop.SteamScreenshots());
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00008854 File Offset: 0x00006A54
		public static ISteamMusic SteamMusic()
		{
			return new CSteamMusic(SteamAPIInterop.SteamMusic());
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00008860 File Offset: 0x00006A60
		public static ISteamMusicRemote SteamMusicRemote()
		{
			return new CSteamMusicRemote(SteamAPIInterop.SteamMusicRemote());
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0000886C File Offset: 0x00006A6C
		public static ISteamHTTP SteamHTTP()
		{
			return new CSteamHTTP(SteamAPIInterop.SteamHTTP());
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00008878 File Offset: 0x00006A78
		public static ISteamController SteamController()
		{
			return new CSteamController(SteamAPIInterop.SteamController());
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00008884 File Offset: 0x00006A84
		public static ISteamUGC SteamUGC()
		{
			return new CSteamUGC(SteamAPIInterop.SteamUGC());
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00008890 File Offset: 0x00006A90
		public static ISteamAppList SteamAppList()
		{
			return new CSteamAppList(SteamAPIInterop.SteamAppList());
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0000889C File Offset: 0x00006A9C
		public static ISteamHTMLSurface SteamHTMLSurface()
		{
			return new CSteamHTMLSurface(SteamAPIInterop.SteamHTMLSurface());
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x000088A8 File Offset: 0x00006AA8
		public static ISteamInventory SteamInventory()
		{
			return new CSteamInventory(SteamAPIInterop.SteamInventory());
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000088B4 File Offset: 0x00006AB4
		public static ISteamVideo SteamVideo()
		{
			return new CSteamVideo(SteamAPIInterop.SteamVideo());
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000088C0 File Offset: 0x00006AC0
		public static ISteamParentalSettings SteamParentalSettings()
		{
			return new CSteamParentalSettings(SteamAPIInterop.SteamParentalSettings());
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000088CC File Offset: 0x00006ACC
		public static ISteamGameServer SteamGameServer()
		{
			return new CSteamGameServer(SteamAPIInterop.SteamGameServer());
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000088D8 File Offset: 0x00006AD8
		public static ISteamGameServerStats SteamGameServerStats()
		{
			return new CSteamGameServerStats(SteamAPIInterop.SteamGameServerStats());
		}

		// Token: 0x040006E1 RID: 1761
		public const int k_iSteamUserCallbacks = 100;

		// Token: 0x040006E2 RID: 1762
		public const int k_iSteamGameServerCallbacks = 200;

		// Token: 0x040006E3 RID: 1763
		public const int k_iSteamFriendsCallbacks = 300;

		// Token: 0x040006E4 RID: 1764
		public const int k_iSteamBillingCallbacks = 400;

		// Token: 0x040006E5 RID: 1765
		public const int k_iSteamMatchmakingCallbacks = 500;

		// Token: 0x040006E6 RID: 1766
		public const int k_iSteamContentServerCallbacks = 600;

		// Token: 0x040006E7 RID: 1767
		public const int k_iSteamUtilsCallbacks = 700;

		// Token: 0x040006E8 RID: 1768
		public const int k_iClientFriendsCallbacks = 800;

		// Token: 0x040006E9 RID: 1769
		public const int k_iClientUserCallbacks = 900;

		// Token: 0x040006EA RID: 1770
		public const int k_iSteamAppsCallbacks = 1000;

		// Token: 0x040006EB RID: 1771
		public const int k_iSteamUserStatsCallbacks = 1100;

		// Token: 0x040006EC RID: 1772
		public const int k_iSteamNetworkingCallbacks = 1200;

		// Token: 0x040006ED RID: 1773
		public const int k_iClientRemoteStorageCallbacks = 1300;

		// Token: 0x040006EE RID: 1774
		public const int k_iClientDepotBuilderCallbacks = 1400;

		// Token: 0x040006EF RID: 1775
		public const int k_iSteamGameServerItemsCallbacks = 1500;

		// Token: 0x040006F0 RID: 1776
		public const int k_iClientUtilsCallbacks = 1600;

		// Token: 0x040006F1 RID: 1777
		public const int k_iSteamGameCoordinatorCallbacks = 1700;

		// Token: 0x040006F2 RID: 1778
		public const int k_iSteamGameServerStatsCallbacks = 1800;

		// Token: 0x040006F3 RID: 1779
		public const int k_iSteam2AsyncCallbacks = 1900;

		// Token: 0x040006F4 RID: 1780
		public const int k_iSteamGameStatsCallbacks = 2000;

		// Token: 0x040006F5 RID: 1781
		public const int k_iClientHTTPCallbacks = 2100;

		// Token: 0x040006F6 RID: 1782
		public const int k_iClientScreenshotsCallbacks = 2200;

		// Token: 0x040006F7 RID: 1783
		public const int k_iSteamScreenshotsCallbacks = 2300;

		// Token: 0x040006F8 RID: 1784
		public const int k_iClientAudioCallbacks = 2400;

		// Token: 0x040006F9 RID: 1785
		public const int k_iClientUnifiedMessagesCallbacks = 2500;

		// Token: 0x040006FA RID: 1786
		public const int k_iSteamStreamLauncherCallbacks = 2600;

		// Token: 0x040006FB RID: 1787
		public const int k_iClientControllerCallbacks = 2700;

		// Token: 0x040006FC RID: 1788
		public const int k_iSteamControllerCallbacks = 2800;

		// Token: 0x040006FD RID: 1789
		public const int k_iClientParentalSettingsCallbacks = 2900;

		// Token: 0x040006FE RID: 1790
		public const int k_iClientDeviceAuthCallbacks = 3000;

		// Token: 0x040006FF RID: 1791
		public const int k_iClientNetworkDeviceManagerCallbacks = 3100;

		// Token: 0x04000700 RID: 1792
		public const int k_iClientMusicCallbacks = 3200;

		// Token: 0x04000701 RID: 1793
		public const int k_iClientRemoteClientManagerCallbacks = 3300;

		// Token: 0x04000702 RID: 1794
		public const int k_iClientUGCCallbacks = 3400;

		// Token: 0x04000703 RID: 1795
		public const int k_iSteamStreamClientCallbacks = 3500;

		// Token: 0x04000704 RID: 1796
		public const int k_IClientProductBuilderCallbacks = 3600;

		// Token: 0x04000705 RID: 1797
		public const int k_iClientShortcutsCallbacks = 3700;

		// Token: 0x04000706 RID: 1798
		public const int k_iClientRemoteControlManagerCallbacks = 3800;

		// Token: 0x04000707 RID: 1799
		public const int k_iSteamAppListCallbacks = 3900;

		// Token: 0x04000708 RID: 1800
		public const int k_iSteamMusicCallbacks = 4000;

		// Token: 0x04000709 RID: 1801
		public const int k_iSteamMusicRemoteCallbacks = 4100;

		// Token: 0x0400070A RID: 1802
		public const int k_iClientVRCallbacks = 4200;

		// Token: 0x0400070B RID: 1803
		public const int k_iClientGameNotificationCallbacks = 4300;

		// Token: 0x0400070C RID: 1804
		public const int k_iSteamGameNotificationCallbacks = 4400;

		// Token: 0x0400070D RID: 1805
		public const int k_iSteamHTMLSurfaceCallbacks = 4500;

		// Token: 0x0400070E RID: 1806
		public const int k_iClientVideoCallbacks = 4600;

		// Token: 0x0400070F RID: 1807
		public const int k_iClientInventoryCallbacks = 4700;

		// Token: 0x04000710 RID: 1808
		public const int k_iClientBluetoothManagerCallbacks = 4800;

		// Token: 0x04000711 RID: 1809
		public const int k_iClientSharedConnectionCallbacks = 4900;

		// Token: 0x04000712 RID: 1810
		public const int k_ISteamParentalSettingsCallbacks = 5000;

		// Token: 0x04000713 RID: 1811
		public const int k_iClientShaderCallbacks = 5100;

		// Token: 0x04000714 RID: 1812
		public const int k_cchPersonaNameMax = 128;

		// Token: 0x04000715 RID: 1813
		public const int k_cwchPersonaNameMax = 32;

		// Token: 0x04000716 RID: 1814
		public const int k_cchMaxRichPresenceKeys = 20;

		// Token: 0x04000717 RID: 1815
		public const int k_cchMaxRichPresenceKeyLength = 64;

		// Token: 0x04000718 RID: 1816
		public const int k_cchMaxRichPresenceValueLength = 256;

		// Token: 0x04000719 RID: 1817
		public const int k_cchStatNameMax = 128;

		// Token: 0x0400071A RID: 1818
		public const int k_cchLeaderboardNameMax = 128;

		// Token: 0x0400071B RID: 1819
		public const int k_cLeaderboardDetailsMax = 64;

		// Token: 0x0400071C RID: 1820
		public const ulong k_SteamItemInstanceIDInvalid = 18446744073709551615UL;

		// Token: 0x0400071D RID: 1821
		public const int k_SteamInventoryResultInvalid = -1;
	}
}
