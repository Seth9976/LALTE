using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000088 RID: 136
	public class SteamAPIInterop
	{
		// Token: 0x060006D8 RID: 1752
		[DllImport("Steam_api")]
		public static extern int SteamAPI_GetHSteamUser();

		// Token: 0x060006D9 RID: 1753
		[DllImport("Steam_api")]
		public static extern int SteamAPI_GetHSteamPipe();

		// Token: 0x060006DA RID: 1754
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_RestartAppIfNecessary(uint unOwnAppID);

		// Token: 0x060006DB RID: 1755
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_Init();

		// Token: 0x060006DC RID: 1756
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_Shutdown();

		// Token: 0x060006DD RID: 1757
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_RunCallbacks();

		// Token: 0x060006DE RID: 1758
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_RegisterCallback(IntPtr pCallback, int iCallback);

		// Token: 0x060006DF RID: 1759
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_UnregisterCallback(IntPtr pCallback);

		// Token: 0x060006E0 RID: 1760
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_RegisterCallResult(IntPtr pCallback, ulong nHandle);

		// Token: 0x060006E1 RID: 1761
		[DllImport("Steam_api", EntryPoint = "SteamAPI_UnregisterCallback")]
		internal static extern void SteamAPI_UnregisterCallResult(IntPtr pCallback, ulong nHandle);

		// Token: 0x060006E2 RID: 1762
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamClient();

		// Token: 0x060006E3 RID: 1763
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamUser();

		// Token: 0x060006E4 RID: 1764
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamFriends();

		// Token: 0x060006E5 RID: 1765
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamUtils();

		// Token: 0x060006E6 RID: 1766
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMatchmaking();

		// Token: 0x060006E7 RID: 1767
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMatchmakingServerListResponse();

		// Token: 0x060006E8 RID: 1768
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMatchmakingPingResponse();

		// Token: 0x060006E9 RID: 1769
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMatchmakingPlayersResponse();

		// Token: 0x060006EA RID: 1770
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMatchmakingRulesResponse();

		// Token: 0x060006EB RID: 1771
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMatchmakingServers();

		// Token: 0x060006EC RID: 1772
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamRemoteStorage();

		// Token: 0x060006ED RID: 1773
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamUserStats();

		// Token: 0x060006EE RID: 1774
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamApps();

		// Token: 0x060006EF RID: 1775
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamNetworking();

		// Token: 0x060006F0 RID: 1776
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamScreenshots();

		// Token: 0x060006F1 RID: 1777
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMusic();

		// Token: 0x060006F2 RID: 1778
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamMusicRemote();

		// Token: 0x060006F3 RID: 1779
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamHTTP();

		// Token: 0x060006F4 RID: 1780
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamController();

		// Token: 0x060006F5 RID: 1781
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamUGC();

		// Token: 0x060006F6 RID: 1782
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAppList();

		// Token: 0x060006F7 RID: 1783
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamHTMLSurface();

		// Token: 0x060006F8 RID: 1784
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamInventory();

		// Token: 0x060006F9 RID: 1785
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamVideo();

		// Token: 0x060006FA RID: 1786
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamParentalSettings();

		// Token: 0x060006FB RID: 1787
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamGameServer();

		// Token: 0x060006FC RID: 1788
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamGameServerStats();
	}
}
