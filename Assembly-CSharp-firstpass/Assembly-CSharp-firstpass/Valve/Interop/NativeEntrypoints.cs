using System;
using System.Runtime.InteropServices;
using System.Text;
using Valve.Steamworks;

namespace Valve.Interop
{
	// Token: 0x02000186 RID: 390
	public class NativeEntrypoints
	{
		// Token: 0x06000723 RID: 1827
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamClient_CreateSteamPipe(IntPtr instancePtr);

		// Token: 0x06000724 RID: 1828
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamClient_BReleaseSteamPipe(IntPtr instancePtr, uint hSteamPipe);

		// Token: 0x06000725 RID: 1829
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamClient_ConnectToGlobalUser(IntPtr instancePtr, uint hSteamPipe);

		// Token: 0x06000726 RID: 1830
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamClient_CreateLocalUser(IntPtr instancePtr, ref uint phSteamPipe, uint eAccountType);

		// Token: 0x06000727 RID: 1831
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamClient_ReleaseUser(IntPtr instancePtr, uint hSteamPipe, uint hUser);

		// Token: 0x06000728 RID: 1832
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamUser(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000729 RID: 1833
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamGameServer(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600072A RID: 1834
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamClient_SetLocalIPBinding(IntPtr instancePtr, uint unIP, char usPort);

		// Token: 0x0600072B RID: 1835
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamFriends(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600072C RID: 1836
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamUtils(IntPtr instancePtr, uint hSteamPipe, string pchVersion);

		// Token: 0x0600072D RID: 1837
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamMatchmaking(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600072E RID: 1838
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamMatchmakingServers(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600072F RID: 1839
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamGenericInterface(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000730 RID: 1840
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamUserStats(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000731 RID: 1841
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamGameServerStats(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000732 RID: 1842
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamApps(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000733 RID: 1843
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamNetworking(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000734 RID: 1844
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamRemoteStorage(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000735 RID: 1845
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamScreenshots(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000736 RID: 1846
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamClient_GetIPCCallCount(IntPtr instancePtr);

		// Token: 0x06000737 RID: 1847
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamClient_SetWarningMessageHook(IntPtr instancePtr, IntPtr pFunction);

		// Token: 0x06000738 RID: 1848
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamClient_BShutdownIfAllPipesClosed(IntPtr instancePtr);

		// Token: 0x06000739 RID: 1849
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamHTTP(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600073A RID: 1850
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamController(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600073B RID: 1851
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamUGC(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600073C RID: 1852
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamAppList(IntPtr instancePtr, uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600073D RID: 1853
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamMusic(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600073E RID: 1854
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamMusicRemote(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600073F RID: 1855
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamHTMLSurface(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000740 RID: 1856
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamInventory(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000741 RID: 1857
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamVideo(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000742 RID: 1858
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamClient_GetISteamParentalSettings(IntPtr instancePtr, uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000743 RID: 1859
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_GetHSteamUser(IntPtr instancePtr);

		// Token: 0x06000744 RID: 1860
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_BLoggedOn(IntPtr instancePtr);

		// Token: 0x06000745 RID: 1861
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUser_GetSteamID(IntPtr instancePtr);

		// Token: 0x06000746 RID: 1862
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUser_InitiateGameConnection(IntPtr instancePtr, IntPtr pAuthBlob, int cbMaxAuthBlob, ulong steamIDGameServer, uint unIPServer, char usPortServer, bool bSecure);

		// Token: 0x06000747 RID: 1863
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_TerminateGameConnection(IntPtr instancePtr, uint unIPServer, char usPortServer);

		// Token: 0x06000748 RID: 1864
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_TrackAppUsageEvent(IntPtr instancePtr, ulong gameID, int eAppUsageEvent, string pchExtraInfo);

		// Token: 0x06000749 RID: 1865
		[DllImport("Steam_api", CharSet = CharSet.Ansi)]
		internal static extern bool SteamAPI_ISteamUser_GetUserDataFolder(IntPtr instancePtr, IntPtr pchBuffer, int cubBuffer);

		// Token: 0x0600074A RID: 1866
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_StartVoiceRecording(IntPtr instancePtr);

		// Token: 0x0600074B RID: 1867
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_StopVoiceRecording(IntPtr instancePtr);

		// Token: 0x0600074C RID: 1868
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_GetAvailableVoice(IntPtr instancePtr, ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated);

		// Token: 0x0600074D RID: 1869
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_GetVoice(IntPtr instancePtr, bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated);

		// Token: 0x0600074E RID: 1870
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_DecompressVoice(IntPtr instancePtr, IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate);

		// Token: 0x0600074F RID: 1871
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_GetVoiceOptimalSampleRate(IntPtr instancePtr);

		// Token: 0x06000750 RID: 1872
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_GetAuthSessionTicket(IntPtr instancePtr, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);

		// Token: 0x06000751 RID: 1873
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_BeginAuthSession(IntPtr instancePtr, IntPtr pAuthTicket, int cbAuthTicket, ulong steamID);

		// Token: 0x06000752 RID: 1874
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_EndAuthSession(IntPtr instancePtr, ulong steamID);

		// Token: 0x06000753 RID: 1875
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_CancelAuthTicket(IntPtr instancePtr, uint hAuthTicket);

		// Token: 0x06000754 RID: 1876
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUser_UserHasLicenseForApp(IntPtr instancePtr, ulong steamID, uint appID);

		// Token: 0x06000755 RID: 1877
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_BIsBehindNAT(IntPtr instancePtr);

		// Token: 0x06000756 RID: 1878
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUser_AdvertiseGame(IntPtr instancePtr, ulong steamIDGameServer, uint unIPServer, char usPortServer);

		// Token: 0x06000757 RID: 1879
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUser_RequestEncryptedAppTicket(IntPtr instancePtr, IntPtr pDataToInclude, int cbDataToInclude);

		// Token: 0x06000758 RID: 1880
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_GetEncryptedAppTicket(IntPtr instancePtr, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);

		// Token: 0x06000759 RID: 1881
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUser_GetGameBadgeLevel(IntPtr instancePtr, int nSeries, bool bFoil);

		// Token: 0x0600075A RID: 1882
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUser_GetPlayerSteamLevel(IntPtr instancePtr);

		// Token: 0x0600075B RID: 1883
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUser_RequestStoreAuthURL(IntPtr instancePtr, string pchRedirectURL);

		// Token: 0x0600075C RID: 1884
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_BIsPhoneVerified(IntPtr instancePtr);

		// Token: 0x0600075D RID: 1885
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_BIsTwoFactorEnabled(IntPtr instancePtr);

		// Token: 0x0600075E RID: 1886
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_BIsPhoneIdentifying(IntPtr instancePtr);

		// Token: 0x0600075F RID: 1887
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUser_BIsPhoneRequiringVerification(IntPtr instancePtr);

		// Token: 0x06000760 RID: 1888
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetPersonaName(IntPtr instancePtr);

		// Token: 0x06000761 RID: 1889
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_SetPersonaName(IntPtr instancePtr, string pchPersonaName);

		// Token: 0x06000762 RID: 1890
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamFriends_GetPersonaState(IntPtr instancePtr);

		// Token: 0x06000763 RID: 1891
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendCount(IntPtr instancePtr, int iFriendFlags);

		// Token: 0x06000764 RID: 1892
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetFriendByIndex(IntPtr instancePtr, int iFriend, int iFriendFlags);

		// Token: 0x06000765 RID: 1893
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamFriends_GetFriendRelationship(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000766 RID: 1894
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamFriends_GetFriendPersonaState(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000767 RID: 1895
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetFriendPersonaName(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000768 RID: 1896
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_GetFriendGamePlayed(IntPtr instancePtr, ulong steamIDFriend, ref FriendGameInfo_t pFriendGameInfo);

		// Token: 0x06000769 RID: 1897
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetFriendPersonaNameHistory(IntPtr instancePtr, ulong steamIDFriend, int iPersonaName);

		// Token: 0x0600076A RID: 1898
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendSteamLevel(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x0600076B RID: 1899
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetPlayerNickname(IntPtr instancePtr, ulong steamIDPlayer);

		// Token: 0x0600076C RID: 1900
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendsGroupCount(IntPtr instancePtr);

		// Token: 0x0600076D RID: 1901
		[DllImport("Steam_api")]
		internal static extern char SteamAPI_ISteamFriends_GetFriendsGroupIDByIndex(IntPtr instancePtr, int iFG);

		// Token: 0x0600076E RID: 1902
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetFriendsGroupName(IntPtr instancePtr, char friendsGroupID);

		// Token: 0x0600076F RID: 1903
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendsGroupMembersCount(IntPtr instancePtr, char friendsGroupID);

		// Token: 0x06000770 RID: 1904
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_GetFriendsGroupMembersList(IntPtr instancePtr, char friendsGroupID, [In] [Out] CSteamID[] pOutSteamIDMembers, int nMembersCount);

		// Token: 0x06000771 RID: 1905
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_HasFriend(IntPtr instancePtr, ulong steamIDFriend, int iFriendFlags);

		// Token: 0x06000772 RID: 1906
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetClanCount(IntPtr instancePtr);

		// Token: 0x06000773 RID: 1907
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetClanByIndex(IntPtr instancePtr, int iClan);

		// Token: 0x06000774 RID: 1908
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetClanName(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000775 RID: 1909
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetClanTag(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000776 RID: 1910
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_GetClanActivityCounts(IntPtr instancePtr, ulong steamIDClan, ref int pnOnline, ref int pnInGame, ref int pnChatting);

		// Token: 0x06000777 RID: 1911
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_DownloadClanActivityCounts(IntPtr instancePtr, [In] [Out] CSteamID[] psteamIDClans, int cClansToRequest);

		// Token: 0x06000778 RID: 1912
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendCountFromSource(IntPtr instancePtr, ulong steamIDSource);

		// Token: 0x06000779 RID: 1913
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetFriendFromSourceByIndex(IntPtr instancePtr, ulong steamIDSource, int iFriend);

		// Token: 0x0600077A RID: 1914
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_IsUserInSource(IntPtr instancePtr, ulong steamIDUser, ulong steamIDSource);

		// Token: 0x0600077B RID: 1915
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_SetInGameVoiceSpeaking(IntPtr instancePtr, ulong steamIDUser, bool bSpeaking);

		// Token: 0x0600077C RID: 1916
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_ActivateGameOverlay(IntPtr instancePtr, string pchDialog);

		// Token: 0x0600077D RID: 1917
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_ActivateGameOverlayToUser(IntPtr instancePtr, string pchDialog, ulong steamID);

		// Token: 0x0600077E RID: 1918
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_ActivateGameOverlayToWebPage(IntPtr instancePtr, string pchURL);

		// Token: 0x0600077F RID: 1919
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_ActivateGameOverlayToStore(IntPtr instancePtr, uint nAppID, char eFlag);

		// Token: 0x06000780 RID: 1920
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_SetPlayedWith(IntPtr instancePtr, ulong steamIDUserPlayedWith);

		// Token: 0x06000781 RID: 1921
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialog(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x06000782 RID: 1922
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetSmallFriendAvatar(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000783 RID: 1923
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetMediumFriendAvatar(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000784 RID: 1924
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetLargeFriendAvatar(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000785 RID: 1925
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_RequestUserInformation(IntPtr instancePtr, ulong steamIDUser, bool bRequireNameOnly);

		// Token: 0x06000786 RID: 1926
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_RequestClanOfficerList(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000787 RID: 1927
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetClanOwner(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000788 RID: 1928
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetClanOfficerCount(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000789 RID: 1929
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetClanOfficerByIndex(IntPtr instancePtr, ulong steamIDClan, int iOfficer);

		// Token: 0x0600078A RID: 1930
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamFriends_GetUserRestrictions(IntPtr instancePtr);

		// Token: 0x0600078B RID: 1931
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_SetRichPresence(IntPtr instancePtr, string pchKey, string pchValue);

		// Token: 0x0600078C RID: 1932
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_ClearRichPresence(IntPtr instancePtr);

		// Token: 0x0600078D RID: 1933
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetFriendRichPresence(IntPtr instancePtr, ulong steamIDFriend, string pchKey);

		// Token: 0x0600078E RID: 1934
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendRichPresenceKeyCount(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x0600078F RID: 1935
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamFriends_GetFriendRichPresenceKeyByIndex(IntPtr instancePtr, ulong steamIDFriend, int iKey);

		// Token: 0x06000790 RID: 1936
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamFriends_RequestFriendRichPresence(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000791 RID: 1937
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_InviteUserToGame(IntPtr instancePtr, ulong steamIDFriend, string pchConnectString);

		// Token: 0x06000792 RID: 1938
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetCoplayFriendCount(IntPtr instancePtr);

		// Token: 0x06000793 RID: 1939
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetCoplayFriend(IntPtr instancePtr, int iCoplayFriend);

		// Token: 0x06000794 RID: 1940
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendCoplayTime(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000795 RID: 1941
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamFriends_GetFriendCoplayGame(IntPtr instancePtr, ulong steamIDFriend);

		// Token: 0x06000796 RID: 1942
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_JoinClanChatRoom(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000797 RID: 1943
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_LeaveClanChatRoom(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000798 RID: 1944
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetClanChatMemberCount(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x06000799 RID: 1945
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetChatMemberByIndex(IntPtr instancePtr, ulong steamIDClan, int iUser);

		// Token: 0x0600079A RID: 1946
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_SendClanChatMessage(IntPtr instancePtr, ulong steamIDClanChat, string pchText);

		// Token: 0x0600079B RID: 1947
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetClanChatMessage(IntPtr instancePtr, ulong steamIDClanChat, int iMessage, IntPtr prgchText, int cchTextMax, ref uint peChatEntryType, ref CSteamID psteamidChatter);

		// Token: 0x0600079C RID: 1948
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_IsClanChatAdmin(IntPtr instancePtr, ulong steamIDClanChat, ulong steamIDUser);

		// Token: 0x0600079D RID: 1949
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_IsClanChatWindowOpenInSteam(IntPtr instancePtr, ulong steamIDClanChat);

		// Token: 0x0600079E RID: 1950
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_OpenClanChatWindowInSteam(IntPtr instancePtr, ulong steamIDClanChat);

		// Token: 0x0600079F RID: 1951
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_CloseClanChatWindowInSteam(IntPtr instancePtr, ulong steamIDClanChat);

		// Token: 0x060007A0 RID: 1952
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_SetListenForFriendsMessages(IntPtr instancePtr, bool bInterceptEnabled);

		// Token: 0x060007A1 RID: 1953
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_ReplyToFriendMessage(IntPtr instancePtr, ulong steamIDFriend, string pchMsgToSend);

		// Token: 0x060007A2 RID: 1954
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamFriends_GetFriendMessage(IntPtr instancePtr, ulong steamIDFriend, int iMessageID, IntPtr pvData, int cubData, ref uint peChatEntryType);

		// Token: 0x060007A3 RID: 1955
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_GetFollowerCount(IntPtr instancePtr, ulong steamID);

		// Token: 0x060007A4 RID: 1956
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_IsFollowing(IntPtr instancePtr, ulong steamID);

		// Token: 0x060007A5 RID: 1957
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamFriends_EnumerateFollowingList(IntPtr instancePtr, uint unStartIndex);

		// Token: 0x060007A6 RID: 1958
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_IsClanPublic(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x060007A7 RID: 1959
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamFriends_IsClanOfficialGameGroup(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x060007A8 RID: 1960
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUtils_GetSecondsSinceAppActive(IntPtr instancePtr);

		// Token: 0x060007A9 RID: 1961
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUtils_GetSecondsSinceComputerActive(IntPtr instancePtr);

		// Token: 0x060007AA RID: 1962
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUtils_GetConnectedUniverse(IntPtr instancePtr);

		// Token: 0x060007AB RID: 1963
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUtils_GetServerRealTime(IntPtr instancePtr);

		// Token: 0x060007AC RID: 1964
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamUtils_GetIPCountry(IntPtr instancePtr);

		// Token: 0x060007AD RID: 1965
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_GetImageSize(IntPtr instancePtr, int iImage, ref uint pnWidth, ref uint pnHeight);

		// Token: 0x060007AE RID: 1966
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_GetImageRGBA(IntPtr instancePtr, int iImage, IntPtr pubDest, int nDestBufferSize);

		// Token: 0x060007AF RID: 1967
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_GetCSERIPPort(IntPtr instancePtr, ref uint unIP, ref char usPort);

		// Token: 0x060007B0 RID: 1968
		[DllImport("Steam_api")]
		internal static extern byte SteamAPI_ISteamUtils_GetCurrentBatteryPower(IntPtr instancePtr);

		// Token: 0x060007B1 RID: 1969
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUtils_GetAppID(IntPtr instancePtr);

		// Token: 0x060007B2 RID: 1970
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUtils_SetOverlayNotificationPosition(IntPtr instancePtr, uint eNotificationPosition);

		// Token: 0x060007B3 RID: 1971
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_IsAPICallCompleted(IntPtr instancePtr, ulong hSteamAPICall, ref bool pbFailed);

		// Token: 0x060007B4 RID: 1972
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUtils_GetAPICallFailureReason(IntPtr instancePtr, ulong hSteamAPICall);

		// Token: 0x060007B5 RID: 1973
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_GetAPICallResult(IntPtr instancePtr, ulong hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, ref bool pbFailed);

		// Token: 0x060007B6 RID: 1974
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUtils_GetIPCCallCount(IntPtr instancePtr);

		// Token: 0x060007B7 RID: 1975
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUtils_SetWarningMessageHook(IntPtr instancePtr, IntPtr pFunction);

		// Token: 0x060007B8 RID: 1976
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_IsOverlayEnabled(IntPtr instancePtr);

		// Token: 0x060007B9 RID: 1977
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_BOverlayNeedsPresent(IntPtr instancePtr);

		// Token: 0x060007BA RID: 1978
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUtils_CheckFileSignature(IntPtr instancePtr, string szFileName);

		// Token: 0x060007BB RID: 1979
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_ShowGamepadTextInput(IntPtr instancePtr, int eInputMode, int eLineInputMode, string pchDescription, uint unCharMax, string pchExistingText);

		// Token: 0x060007BC RID: 1980
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUtils_GetEnteredGamepadTextLength(IntPtr instancePtr);

		// Token: 0x060007BD RID: 1981
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_GetEnteredGamepadTextInput(IntPtr instancePtr, string pchText, uint cchText);

		// Token: 0x060007BE RID: 1982
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamUtils_GetSteamUILanguage(IntPtr instancePtr);

		// Token: 0x060007BF RID: 1983
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_IsSteamRunningInVR(IntPtr instancePtr);

		// Token: 0x060007C0 RID: 1984
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUtils_SetOverlayNotificationInset(IntPtr instancePtr, int nHorizontalInset, int nVerticalInset);

		// Token: 0x060007C1 RID: 1985
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_IsSteamInBigPictureMode(IntPtr instancePtr);

		// Token: 0x060007C2 RID: 1986
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUtils_StartVRDashboard(IntPtr instancePtr);

		// Token: 0x060007C3 RID: 1987
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled(IntPtr instancePtr);

		// Token: 0x060007C4 RID: 1988
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled(IntPtr instancePtr, bool bEnabled);

		// Token: 0x060007C5 RID: 1989
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmaking_GetFavoriteGameCount(IntPtr instancePtr);

		// Token: 0x060007C6 RID: 1990
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_GetFavoriteGame(IntPtr instancePtr, int iGame, ref uint pnAppID, ref uint pnIP, ref char pnConnPort, ref char pnQueryPort, ref uint punFlags, ref uint pRTime32LastPlayedOnServer);

		// Token: 0x060007C7 RID: 1991
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmaking_AddFavoriteGame(IntPtr instancePtr, uint nAppID, uint nIP, char nConnPort, char nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer);

		// Token: 0x060007C8 RID: 1992
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_RemoveFavoriteGame(IntPtr instancePtr, uint nAppID, uint nIP, char nConnPort, char nQueryPort, uint unFlags);

		// Token: 0x060007C9 RID: 1993
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamMatchmaking_RequestLobbyList(IntPtr instancePtr);

		// Token: 0x060007CA RID: 1994
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListStringFilter(IntPtr instancePtr, string pchKeyToMatch, string pchValueToMatch, uint eComparisonType);

		// Token: 0x060007CB RID: 1995
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListNumericalFilter(IntPtr instancePtr, string pchKeyToMatch, int nValueToMatch, uint eComparisonType);

		// Token: 0x060007CC RID: 1996
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListNearValueFilter(IntPtr instancePtr, string pchKeyToMatch, int nValueToBeCloseTo);

		// Token: 0x060007CD RID: 1997
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable(IntPtr instancePtr, int nSlotsAvailable);

		// Token: 0x060007CE RID: 1998
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListDistanceFilter(IntPtr instancePtr, uint eLobbyDistanceFilter);

		// Token: 0x060007CF RID: 1999
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListResultCountFilter(IntPtr instancePtr, int cMaxResults);

		// Token: 0x060007D0 RID: 2000
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007D1 RID: 2001
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamMatchmaking_GetLobbyByIndex(IntPtr instancePtr, int iLobby);

		// Token: 0x060007D2 RID: 2002
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamMatchmaking_CreateLobby(IntPtr instancePtr, uint eLobbyType, int cMaxMembers);

		// Token: 0x060007D3 RID: 2003
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamMatchmaking_JoinLobby(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007D4 RID: 2004
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_LeaveLobby(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007D5 RID: 2005
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_InviteUserToLobby(IntPtr instancePtr, ulong steamIDLobby, ulong steamIDInvitee);

		// Token: 0x060007D6 RID: 2006
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmaking_GetNumLobbyMembers(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007D7 RID: 2007
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamMatchmaking_GetLobbyMemberByIndex(IntPtr instancePtr, ulong steamIDLobby, int iMember);

		// Token: 0x060007D8 RID: 2008
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamMatchmaking_GetLobbyData(IntPtr instancePtr, ulong steamIDLobby, string pchKey);

		// Token: 0x060007D9 RID: 2009
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SetLobbyData(IntPtr instancePtr, ulong steamIDLobby, string pchKey, string pchValue);

		// Token: 0x060007DA RID: 2010
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmaking_GetLobbyDataCount(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007DB RID: 2011
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_GetLobbyDataByIndex(IntPtr instancePtr, ulong steamIDLobby, int iLobbyData, string pchKey, int cchKeyBufferSize, string pchValue, int cchValueBufferSize);

		// Token: 0x060007DC RID: 2012
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_DeleteLobbyData(IntPtr instancePtr, ulong steamIDLobby, string pchKey);

		// Token: 0x060007DD RID: 2013
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamMatchmaking_GetLobbyMemberData(IntPtr instancePtr, ulong steamIDLobby, ulong steamIDUser, string pchKey);

		// Token: 0x060007DE RID: 2014
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_SetLobbyMemberData(IntPtr instancePtr, ulong steamIDLobby, string pchKey, string pchValue);

		// Token: 0x060007DF RID: 2015
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SendLobbyChatMsg(IntPtr instancePtr, ulong steamIDLobby, IntPtr pvMsgBody, int cubMsgBody);

		// Token: 0x060007E0 RID: 2016
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmaking_GetLobbyChatEntry(IntPtr instancePtr, ulong steamIDLobby, int iChatID, ref CSteamID pSteamIDUser, IntPtr pvData, int cubData, ref uint peChatEntryType);

		// Token: 0x060007E1 RID: 2017
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_RequestLobbyData(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007E2 RID: 2018
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmaking_SetLobbyGameServer(IntPtr instancePtr, ulong steamIDLobby, uint unGameServerIP, char unGameServerPort, ulong steamIDGameServer);

		// Token: 0x060007E3 RID: 2019
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_GetLobbyGameServer(IntPtr instancePtr, ulong steamIDLobby, ref uint punGameServerIP, ref char punGameServerPort, ref CSteamID psteamIDGameServer);

		// Token: 0x060007E4 RID: 2020
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SetLobbyMemberLimit(IntPtr instancePtr, ulong steamIDLobby, int cMaxMembers);

		// Token: 0x060007E5 RID: 2021
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmaking_GetLobbyMemberLimit(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007E6 RID: 2022
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SetLobbyType(IntPtr instancePtr, ulong steamIDLobby, uint eLobbyType);

		// Token: 0x060007E7 RID: 2023
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SetLobbyJoinable(IntPtr instancePtr, ulong steamIDLobby, bool bLobbyJoinable);

		// Token: 0x060007E8 RID: 2024
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamMatchmaking_GetLobbyOwner(IntPtr instancePtr, ulong steamIDLobby);

		// Token: 0x060007E9 RID: 2025
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SetLobbyOwner(IntPtr instancePtr, ulong steamIDLobby, ulong steamIDNewOwner);

		// Token: 0x060007EA RID: 2026
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmaking_SetLinkedLobby(IntPtr instancePtr, ulong steamIDLobby, ulong steamIDLobbyDependent);

		// Token: 0x060007EB RID: 2027
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServerListResponse_ServerResponded(IntPtr instancePtr, uint hRequest, int iServer);

		// Token: 0x060007EC RID: 2028
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServerListResponse_ServerFailedToRespond(IntPtr instancePtr, uint hRequest, int iServer);

		// Token: 0x060007ED RID: 2029
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServerListResponse_RefreshComplete(IntPtr instancePtr, uint hRequest, uint response);

		// Token: 0x060007EE RID: 2030
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingPingResponse_ServerResponded(IntPtr instancePtr, IntPtr server);

		// Token: 0x060007EF RID: 2031
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingPingResponse_ServerFailedToRespond(IntPtr instancePtr);

		// Token: 0x060007F0 RID: 2032
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingPlayersResponse_AddPlayerToList(IntPtr instancePtr, string pchName, int nScore, float flTimePlayed);

		// Token: 0x060007F1 RID: 2033
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingPlayersResponse_PlayersFailedToRespond(IntPtr instancePtr);

		// Token: 0x060007F2 RID: 2034
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingPlayersResponse_PlayersRefreshComplete(IntPtr instancePtr);

		// Token: 0x060007F3 RID: 2035
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingRulesResponse_RulesResponded(IntPtr instancePtr, string pchRule, string pchValue);

		// Token: 0x060007F4 RID: 2036
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingRulesResponse_RulesFailedToRespond(IntPtr instancePtr);

		// Token: 0x060007F5 RID: 2037
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingRulesResponse_RulesRefreshComplete(IntPtr instancePtr);

		// Token: 0x060007F6 RID: 2038
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_RequestInternetServerList(IntPtr instancePtr, uint iApp, [In] [Out] IntPtr[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);

		// Token: 0x060007F7 RID: 2039
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_RequestLANServerList(IntPtr instancePtr, uint iApp, IntPtr pRequestServersResponse);

		// Token: 0x060007F8 RID: 2040
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_RequestFriendsServerList(IntPtr instancePtr, uint iApp, [In] [Out] IntPtr[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);

		// Token: 0x060007F9 RID: 2041
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_RequestFavoritesServerList(IntPtr instancePtr, uint iApp, [In] [Out] IntPtr[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);

		// Token: 0x060007FA RID: 2042
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_RequestHistoryServerList(IntPtr instancePtr, uint iApp, [In] [Out] IntPtr[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);

		// Token: 0x060007FB RID: 2043
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_RequestSpectatorServerList(IntPtr instancePtr, uint iApp, [In] [Out] IntPtr[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);

		// Token: 0x060007FC RID: 2044
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServers_ReleaseRequest(IntPtr instancePtr, uint hServerListRequest);

		// Token: 0x060007FD RID: 2045
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamMatchmakingServers_GetServerDetails(IntPtr instancePtr, uint hRequest, int iServer);

		// Token: 0x060007FE RID: 2046
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServers_CancelQuery(IntPtr instancePtr, uint hRequest);

		// Token: 0x060007FF RID: 2047
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServers_RefreshQuery(IntPtr instancePtr, uint hRequest);

		// Token: 0x06000800 RID: 2048
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMatchmakingServers_IsRefreshing(IntPtr instancePtr, uint hRequest);

		// Token: 0x06000801 RID: 2049
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMatchmakingServers_GetServerCount(IntPtr instancePtr, uint hRequest);

		// Token: 0x06000802 RID: 2050
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServers_RefreshServer(IntPtr instancePtr, uint hRequest, int iServer);

		// Token: 0x06000803 RID: 2051
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_PingServer(IntPtr instancePtr, uint unIP, char usPort, IntPtr pRequestServersResponse);

		// Token: 0x06000804 RID: 2052
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_PlayerDetails(IntPtr instancePtr, uint unIP, char usPort, IntPtr pRequestServersResponse);

		// Token: 0x06000805 RID: 2053
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamMatchmakingServers_ServerRules(IntPtr instancePtr, uint unIP, char usPort, IntPtr pRequestServersResponse);

		// Token: 0x06000806 RID: 2054
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMatchmakingServers_CancelServerQuery(IntPtr instancePtr, uint hServerQuery);

		// Token: 0x06000807 RID: 2055
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileWrite(IntPtr instancePtr, string pchFile, IntPtr pvData, int cubData);

		// Token: 0x06000808 RID: 2056
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamRemoteStorage_FileRead(IntPtr instancePtr, string pchFile, IntPtr pvData, int cubDataToRead);

		// Token: 0x06000809 RID: 2057
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_FileWriteAsync(IntPtr instancePtr, string pchFile, IntPtr pvData, uint cubData);

		// Token: 0x0600080A RID: 2058
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_FileReadAsync(IntPtr instancePtr, string pchFile, uint nOffset, uint cubToRead);

		// Token: 0x0600080B RID: 2059
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileReadAsyncComplete(IntPtr instancePtr, ulong hReadCall, IntPtr pvBuffer, uint cubToRead);

		// Token: 0x0600080C RID: 2060
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileForget(IntPtr instancePtr, string pchFile);

		// Token: 0x0600080D RID: 2061
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileDelete(IntPtr instancePtr, string pchFile);

		// Token: 0x0600080E RID: 2062
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_FileShare(IntPtr instancePtr, string pchFile);

		// Token: 0x0600080F RID: 2063
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_SetSyncPlatforms(IntPtr instancePtr, string pchFile, uint eRemoteStoragePlatform);

		// Token: 0x06000810 RID: 2064
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_FileWriteStreamOpen(IntPtr instancePtr, string pchFile);

		// Token: 0x06000811 RID: 2065
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileWriteStreamWriteChunk(IntPtr instancePtr, ulong writeHandle, IntPtr pvData, int cubData);

		// Token: 0x06000812 RID: 2066
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileWriteStreamClose(IntPtr instancePtr, ulong writeHandle);

		// Token: 0x06000813 RID: 2067
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileWriteStreamCancel(IntPtr instancePtr, ulong writeHandle);

		// Token: 0x06000814 RID: 2068
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FileExists(IntPtr instancePtr, string pchFile);

		// Token: 0x06000815 RID: 2069
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_FilePersisted(IntPtr instancePtr, string pchFile);

		// Token: 0x06000816 RID: 2070
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamRemoteStorage_GetFileSize(IntPtr instancePtr, string pchFile);

		// Token: 0x06000817 RID: 2071
		[DllImport("Steam_api")]
		internal static extern long SteamAPI_ISteamRemoteStorage_GetFileTimestamp(IntPtr instancePtr, string pchFile);

		// Token: 0x06000818 RID: 2072
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamRemoteStorage_GetSyncPlatforms(IntPtr instancePtr, string pchFile);

		// Token: 0x06000819 RID: 2073
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamRemoteStorage_GetFileCount(IntPtr instancePtr);

		// Token: 0x0600081A RID: 2074
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamRemoteStorage_GetFileNameAndSize(IntPtr instancePtr, int iFile, ref int pnFileSizeInBytes);

		// Token: 0x0600081B RID: 2075
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_GetQuota(IntPtr instancePtr, ref ulong pnTotalBytes, ref ulong puAvailableBytes);

		// Token: 0x0600081C RID: 2076
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_IsCloudEnabledForAccount(IntPtr instancePtr);

		// Token: 0x0600081D RID: 2077
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_IsCloudEnabledForApp(IntPtr instancePtr);

		// Token: 0x0600081E RID: 2078
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamRemoteStorage_SetCloudEnabledForApp(IntPtr instancePtr, bool bEnabled);

		// Token: 0x0600081F RID: 2079
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_UGCDownload(IntPtr instancePtr, ulong hContent, uint unPriority);

		// Token: 0x06000820 RID: 2080
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_GetUGCDownloadProgress(IntPtr instancePtr, ulong hContent, ref int pnBytesDownloaded, ref int pnBytesExpected);

		// Token: 0x06000821 RID: 2081
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_GetUGCDetails(IntPtr instancePtr, ulong hContent, ref uint pnAppID, StringBuilder ppchName, ref int pnFileSizeInBytes, ref CSteamID pSteamIDOwner);

		// Token: 0x06000822 RID: 2082
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamRemoteStorage_UGCRead(IntPtr instancePtr, ulong hContent, IntPtr pvData, int cubDataToRead, uint cOffset, uint eAction);

		// Token: 0x06000823 RID: 2083
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamRemoteStorage_GetCachedUGCCount(IntPtr instancePtr);

		// Token: 0x06000824 RID: 2084
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_GetCachedUGCHandle(IntPtr instancePtr, int iCachedContent);

		// Token: 0x06000825 RID: 2085
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_PublishWorkshopFile(IntPtr instancePtr, string pchFile, string pchPreviewFile, uint nConsumerAppId, string pchTitle, string pchDescription, uint eVisibility, ref SteamParamStringArray_t pTags, uint eWorkshopFileType);

		// Token: 0x06000826 RID: 2086
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_CreatePublishedFileUpdateRequest(IntPtr instancePtr, ulong unPublishedFileId);

		// Token: 0x06000827 RID: 2087
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFileFile(IntPtr instancePtr, ulong updateHandle, string pchFile);

		// Token: 0x06000828 RID: 2088
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFilePreviewFile(IntPtr instancePtr, ulong updateHandle, string pchPreviewFile);

		// Token: 0x06000829 RID: 2089
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTitle(IntPtr instancePtr, ulong updateHandle, string pchTitle);

		// Token: 0x0600082A RID: 2090
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFileDescription(IntPtr instancePtr, ulong updateHandle, string pchDescription);

		// Token: 0x0600082B RID: 2091
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFileVisibility(IntPtr instancePtr, ulong updateHandle, uint eVisibility);

		// Token: 0x0600082C RID: 2092
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTags(IntPtr instancePtr, ulong updateHandle, ref SteamParamStringArray_t pTags);

		// Token: 0x0600082D RID: 2093
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_CommitPublishedFileUpdate(IntPtr instancePtr, ulong updateHandle);

		// Token: 0x0600082E RID: 2094
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_GetPublishedFileDetails(IntPtr instancePtr, ulong unPublishedFileId, uint unMaxSecondsOld);

		// Token: 0x0600082F RID: 2095
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_DeletePublishedFile(IntPtr instancePtr, ulong unPublishedFileId);

		// Token: 0x06000830 RID: 2096
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_EnumerateUserPublishedFiles(IntPtr instancePtr, uint unStartIndex);

		// Token: 0x06000831 RID: 2097
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_SubscribePublishedFile(IntPtr instancePtr, ulong unPublishedFileId);

		// Token: 0x06000832 RID: 2098
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_EnumerateUserSubscribedFiles(IntPtr instancePtr, uint unStartIndex);

		// Token: 0x06000833 RID: 2099
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_UnsubscribePublishedFile(IntPtr instancePtr, ulong unPublishedFileId);

		// Token: 0x06000834 RID: 2100
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription(IntPtr instancePtr, ulong updateHandle, string pchChangeDescription);

		// Token: 0x06000835 RID: 2101
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_GetPublishedItemVoteDetails(IntPtr instancePtr, ulong unPublishedFileId);

		// Token: 0x06000836 RID: 2102
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_UpdateUserPublishedItemVote(IntPtr instancePtr, ulong unPublishedFileId, bool bVoteUp);

		// Token: 0x06000837 RID: 2103
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_GetUserPublishedItemVoteDetails(IntPtr instancePtr, ulong unPublishedFileId);

		// Token: 0x06000838 RID: 2104
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles(IntPtr instancePtr, ulong steamId, uint unStartIndex, ref SteamParamStringArray_t pRequiredTags, ref SteamParamStringArray_t pExcludedTags);

		// Token: 0x06000839 RID: 2105
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_PublishVideo(IntPtr instancePtr, uint eVideoProvider, string pchVideoAccount, string pchVideoIdentifier, string pchPreviewFile, uint nConsumerAppId, string pchTitle, string pchDescription, uint eVisibility, ref SteamParamStringArray_t pTags);

		// Token: 0x0600083A RID: 2106
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_SetUserPublishedFileAction(IntPtr instancePtr, ulong unPublishedFileId, uint eAction);

		// Token: 0x0600083B RID: 2107
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_EnumeratePublishedFilesByUserAction(IntPtr instancePtr, uint eAction, uint unStartIndex);

		// Token: 0x0600083C RID: 2108
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_EnumeratePublishedWorkshopFiles(IntPtr instancePtr, uint eEnumerationType, uint unStartIndex, uint unCount, uint unDays, ref SteamParamStringArray_t pTags, ref SteamParamStringArray_t pUserTags);

		// Token: 0x0600083D RID: 2109
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamRemoteStorage_UGCDownloadToLocation(IntPtr instancePtr, ulong hContent, string pchLocation, uint unPriority);

		// Token: 0x0600083E RID: 2110
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_RequestCurrentStats(IntPtr instancePtr);

		// Token: 0x0600083F RID: 2111
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetStat(IntPtr instancePtr, string pchName, ref int pData);

		// Token: 0x06000840 RID: 2112
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetStat0(IntPtr instancePtr, string pchName, ref float pData);

		// Token: 0x06000841 RID: 2113
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_SetStat(IntPtr instancePtr, string pchName, int nData);

		// Token: 0x06000842 RID: 2114
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_SetStat0(IntPtr instancePtr, string pchName, float fData);

		// Token: 0x06000843 RID: 2115
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_UpdateAvgRateStat(IntPtr instancePtr, string pchName, float flCountThisSession, double dSessionLength);

		// Token: 0x06000844 RID: 2116
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetAchievement(IntPtr instancePtr, string pchName, ref bool pbAchieved);

		// Token: 0x06000845 RID: 2117
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_SetAchievement(IntPtr instancePtr, string pchName);

		// Token: 0x06000846 RID: 2118
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_ClearAchievement(IntPtr instancePtr, string pchName);

		// Token: 0x06000847 RID: 2119
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetAchievementAndUnlockTime(IntPtr instancePtr, string pchName, ref bool pbAchieved, ref uint punUnlockTime);

		// Token: 0x06000848 RID: 2120
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_StoreStats(IntPtr instancePtr);

		// Token: 0x06000849 RID: 2121
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUserStats_GetAchievementIcon(IntPtr instancePtr, string pchName);

		// Token: 0x0600084A RID: 2122
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamUserStats_GetAchievementDisplayAttribute(IntPtr instancePtr, string pchName, string pchKey);

		// Token: 0x0600084B RID: 2123
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_IndicateAchievementProgress(IntPtr instancePtr, string pchName, uint nCurProgress, uint nMaxProgress);

		// Token: 0x0600084C RID: 2124
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUserStats_GetNumAchievements(IntPtr instancePtr);

		// Token: 0x0600084D RID: 2125
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamUserStats_GetAchievementName(IntPtr instancePtr, uint iAchievement);

		// Token: 0x0600084E RID: 2126
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_RequestUserStats(IntPtr instancePtr, ulong steamIDUser);

		// Token: 0x0600084F RID: 2127
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetUserStat(IntPtr instancePtr, ulong steamIDUser, string pchName, ref int pData);

		// Token: 0x06000850 RID: 2128
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetUserStat0(IntPtr instancePtr, ulong steamIDUser, string pchName, ref float pData);

		// Token: 0x06000851 RID: 2129
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetUserAchievement(IntPtr instancePtr, ulong steamIDUser, string pchName, ref bool pbAchieved);

		// Token: 0x06000852 RID: 2130
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetUserAchievementAndUnlockTime(IntPtr instancePtr, ulong steamIDUser, string pchName, ref bool pbAchieved, ref uint punUnlockTime);

		// Token: 0x06000853 RID: 2131
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_ResetAllStats(IntPtr instancePtr, bool bAchievementsToo);

		// Token: 0x06000854 RID: 2132
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_FindOrCreateLeaderboard(IntPtr instancePtr, string pchLeaderboardName, uint eLeaderboardSortMethod, uint eLeaderboardDisplayType);

		// Token: 0x06000855 RID: 2133
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_FindLeaderboard(IntPtr instancePtr, string pchLeaderboardName);

		// Token: 0x06000856 RID: 2134
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamUserStats_GetLeaderboardName(IntPtr instancePtr, ulong hSteamLeaderboard);

		// Token: 0x06000857 RID: 2135
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUserStats_GetLeaderboardEntryCount(IntPtr instancePtr, ulong hSteamLeaderboard);

		// Token: 0x06000858 RID: 2136
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUserStats_GetLeaderboardSortMethod(IntPtr instancePtr, ulong hSteamLeaderboard);

		// Token: 0x06000859 RID: 2137
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUserStats_GetLeaderboardDisplayType(IntPtr instancePtr, ulong hSteamLeaderboard);

		// Token: 0x0600085A RID: 2138
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_DownloadLeaderboardEntries(IntPtr instancePtr, ulong hSteamLeaderboard, uint eLeaderboardDataRequest, int nRangeStart, int nRangeEnd);

		// Token: 0x0600085B RID: 2139
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_DownloadLeaderboardEntriesForUsers(IntPtr instancePtr, ulong hSteamLeaderboard, [In] [Out] CSteamID[] prgUsers, int cUsers);

		// Token: 0x0600085C RID: 2140
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetDownloadedLeaderboardEntry(IntPtr instancePtr, ulong hSteamLeaderboardEntries, int index, ref LeaderboardEntry_t pLeaderboardEntry, ref int pDetails, int cDetailsMax);

		// Token: 0x0600085D RID: 2141
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_UploadLeaderboardScore(IntPtr instancePtr, ulong hSteamLeaderboard, uint eLeaderboardUploadScoreMethod, int nScore, ref int pScoreDetails, int cScoreDetailsCount);

		// Token: 0x0600085E RID: 2142
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_AttachLeaderboardUGC(IntPtr instancePtr, ulong hSteamLeaderboard, ulong hUGC);

		// Token: 0x0600085F RID: 2143
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_GetNumberOfCurrentPlayers(IntPtr instancePtr);

		// Token: 0x06000860 RID: 2144
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_RequestGlobalAchievementPercentages(IntPtr instancePtr);

		// Token: 0x06000861 RID: 2145
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUserStats_GetMostAchievedAchievementInfo(IntPtr instancePtr, string pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved);

		// Token: 0x06000862 RID: 2146
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUserStats_GetNextMostAchievedAchievementInfo(IntPtr instancePtr, int iIteratorPrevious, string pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved);

		// Token: 0x06000863 RID: 2147
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetAchievementAchievedPercent(IntPtr instancePtr, string pchName, ref float pflPercent);

		// Token: 0x06000864 RID: 2148
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUserStats_RequestGlobalStats(IntPtr instancePtr, int nHistoryDays);

		// Token: 0x06000865 RID: 2149
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetGlobalStat(IntPtr instancePtr, string pchStatName, ref long pData);

		// Token: 0x06000866 RID: 2150
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUserStats_GetGlobalStat0(IntPtr instancePtr, string pchStatName, ref double pData);

		// Token: 0x06000867 RID: 2151
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUserStats_GetGlobalStatHistory(IntPtr instancePtr, string pchStatName, [In] [Out] long[] pData, uint cubData);

		// Token: 0x06000868 RID: 2152
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamUserStats_GetGlobalStatHistory0(IntPtr instancePtr, string pchStatName, [In] [Out] double[] pData, uint cubData);

		// Token: 0x06000869 RID: 2153
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsSubscribed(IntPtr instancePtr);

		// Token: 0x0600086A RID: 2154
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsLowViolence(IntPtr instancePtr);

		// Token: 0x0600086B RID: 2155
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsCybercafe(IntPtr instancePtr);

		// Token: 0x0600086C RID: 2156
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsVACBanned(IntPtr instancePtr);

		// Token: 0x0600086D RID: 2157
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamApps_GetCurrentGameLanguage(IntPtr instancePtr);

		// Token: 0x0600086E RID: 2158
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamApps_GetAvailableGameLanguages(IntPtr instancePtr);

		// Token: 0x0600086F RID: 2159
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsSubscribedApp(IntPtr instancePtr, uint appID);

		// Token: 0x06000870 RID: 2160
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsDlcInstalled(IntPtr instancePtr, uint appID);

		// Token: 0x06000871 RID: 2161
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamApps_GetEarliestPurchaseUnixTime(IntPtr instancePtr, uint nAppID);

		// Token: 0x06000872 RID: 2162
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsSubscribedFromFreeWeekend(IntPtr instancePtr);

		// Token: 0x06000873 RID: 2163
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamApps_GetDLCCount(IntPtr instancePtr);

		// Token: 0x06000874 RID: 2164
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BGetDLCDataByIndex(IntPtr instancePtr, int iDLC, ref uint pAppID, ref bool pbAvailable, string pchName, int cchNameBufferSize);

		// Token: 0x06000875 RID: 2165
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamApps_InstallDLC(IntPtr instancePtr, uint nAppID);

		// Token: 0x06000876 RID: 2166
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamApps_UninstallDLC(IntPtr instancePtr, uint nAppID);

		// Token: 0x06000877 RID: 2167
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamApps_RequestAppProofOfPurchaseKey(IntPtr instancePtr, uint nAppID);

		// Token: 0x06000878 RID: 2168
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_GetCurrentBetaName(IntPtr instancePtr, string pchName, int cchNameBufferSize);

		// Token: 0x06000879 RID: 2169
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_MarkContentCorrupt(IntPtr instancePtr, bool bMissingFilesOnly);

		// Token: 0x0600087A RID: 2170
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamApps_GetInstalledDepots(IntPtr instancePtr, uint appID, ref uint pvecDepots, uint cMaxDepots);

		// Token: 0x0600087B RID: 2171
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamApps_GetAppInstallDir(IntPtr instancePtr, uint appID, string pchFolder, uint cchFolderBufferSize);

		// Token: 0x0600087C RID: 2172
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_BIsAppInstalled(IntPtr instancePtr, uint appID);

		// Token: 0x0600087D RID: 2173
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamApps_GetAppOwner(IntPtr instancePtr);

		// Token: 0x0600087E RID: 2174
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamApps_GetLaunchQueryParam(IntPtr instancePtr, string pchKey);

		// Token: 0x0600087F RID: 2175
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamApps_GetDlcDownloadProgress(IntPtr instancePtr, uint nAppID, ref ulong punBytesDownloaded, ref ulong punBytesTotal);

		// Token: 0x06000880 RID: 2176
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamApps_GetAppBuildId(IntPtr instancePtr);

		// Token: 0x06000881 RID: 2177
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamApps_RequestAllProofOfPurchaseKeys(IntPtr instancePtr);

		// Token: 0x06000882 RID: 2178
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamApps_GetFileDetails(IntPtr instancePtr, string pszFileName);

		// Token: 0x06000883 RID: 2179
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_SendP2PPacket(IntPtr instancePtr, ulong steamIDRemote, IntPtr pubData, uint cubData, uint eP2PSendType, int nChannel);

		// Token: 0x06000884 RID: 2180
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_IsP2PPacketAvailable(IntPtr instancePtr, ref uint pcubMsgSize, int nChannel);

		// Token: 0x06000885 RID: 2181
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_ReadP2PPacket(IntPtr instancePtr, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref CSteamID psteamIDRemote, int nChannel);

		// Token: 0x06000886 RID: 2182
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_AcceptP2PSessionWithUser(IntPtr instancePtr, ulong steamIDRemote);

		// Token: 0x06000887 RID: 2183
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_CloseP2PSessionWithUser(IntPtr instancePtr, ulong steamIDRemote);

		// Token: 0x06000888 RID: 2184
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_CloseP2PChannelWithUser(IntPtr instancePtr, ulong steamIDRemote, int nChannel);

		// Token: 0x06000889 RID: 2185
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_GetP2PSessionState(IntPtr instancePtr, ulong steamIDRemote, ref P2PSessionState_t pConnectionState);

		// Token: 0x0600088A RID: 2186
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_AllowP2PPacketRelay(IntPtr instancePtr, bool bAllow);

		// Token: 0x0600088B RID: 2187
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamNetworking_CreateListenSocket(IntPtr instancePtr, int nVirtualP2PPort, uint nIP, char nPort, bool bAllowUseOfPacketRelay);

		// Token: 0x0600088C RID: 2188
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamNetworking_CreateP2PConnectionSocket(IntPtr instancePtr, ulong steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay);

		// Token: 0x0600088D RID: 2189
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamNetworking_CreateConnectionSocket(IntPtr instancePtr, uint nIP, char nPort, int nTimeoutSec);

		// Token: 0x0600088E RID: 2190
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_DestroySocket(IntPtr instancePtr, uint hSocket, bool bNotifyRemoteEnd);

		// Token: 0x0600088F RID: 2191
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_DestroyListenSocket(IntPtr instancePtr, uint hSocket, bool bNotifyRemoteEnd);

		// Token: 0x06000890 RID: 2192
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_SendDataOnSocket(IntPtr instancePtr, uint hSocket, IntPtr pubData, uint cubData, bool bReliable);

		// Token: 0x06000891 RID: 2193
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_IsDataAvailableOnSocket(IntPtr instancePtr, uint hSocket, ref uint pcubMsgSize);

		// Token: 0x06000892 RID: 2194
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_RetrieveDataFromSocket(IntPtr instancePtr, uint hSocket, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize);

		// Token: 0x06000893 RID: 2195
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_IsDataAvailable(IntPtr instancePtr, uint hListenSocket, ref uint pcubMsgSize, ref uint phSocket);

		// Token: 0x06000894 RID: 2196
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_RetrieveData(IntPtr instancePtr, uint hListenSocket, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref uint phSocket);

		// Token: 0x06000895 RID: 2197
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_GetSocketInfo(IntPtr instancePtr, uint hSocket, ref CSteamID pSteamIDRemote, ref int peSocketStatus, ref uint punIPRemote, ref char punPortRemote);

		// Token: 0x06000896 RID: 2198
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamNetworking_GetListenSocketInfo(IntPtr instancePtr, uint hListenSocket, ref uint pnIP, ref char pnPort);

		// Token: 0x06000897 RID: 2199
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamNetworking_GetSocketConnectionType(IntPtr instancePtr, uint hSocket);

		// Token: 0x06000898 RID: 2200
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamNetworking_GetMaxPacketSize(IntPtr instancePtr, uint hSocket);

		// Token: 0x06000899 RID: 2201
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamScreenshots_WriteScreenshot(IntPtr instancePtr, IntPtr pubRGB, uint cubRGB, int nWidth, int nHeight);

		// Token: 0x0600089A RID: 2202
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamScreenshots_AddScreenshotToLibrary(IntPtr instancePtr, string pchFilename, string pchThumbnailFilename, int nWidth, int nHeight);

		// Token: 0x0600089B RID: 2203
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamScreenshots_TriggerScreenshot(IntPtr instancePtr);

		// Token: 0x0600089C RID: 2204
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamScreenshots_HookScreenshots(IntPtr instancePtr, bool bHook);

		// Token: 0x0600089D RID: 2205
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamScreenshots_SetLocation(IntPtr instancePtr, uint hScreenshot, string pchLocation);

		// Token: 0x0600089E RID: 2206
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamScreenshots_TagUser(IntPtr instancePtr, uint hScreenshot, ulong steamID);

		// Token: 0x0600089F RID: 2207
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamScreenshots_TagPublishedFile(IntPtr instancePtr, uint hScreenshot, ulong unPublishedFileID);

		// Token: 0x060008A0 RID: 2208
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamScreenshots_IsScreenshotsHooked(IntPtr instancePtr);

		// Token: 0x060008A1 RID: 2209
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamScreenshots_AddVRScreenshotToLibrary(IntPtr instancePtr, uint eType, string pchFilename, string pchVRFilename);

		// Token: 0x060008A2 RID: 2210
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusic_BIsEnabled(IntPtr instancePtr);

		// Token: 0x060008A3 RID: 2211
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusic_BIsPlaying(IntPtr instancePtr);

		// Token: 0x060008A4 RID: 2212
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamMusic_GetPlaybackStatus(IntPtr instancePtr);

		// Token: 0x060008A5 RID: 2213
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMusic_Play(IntPtr instancePtr);

		// Token: 0x060008A6 RID: 2214
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMusic_Pause(IntPtr instancePtr);

		// Token: 0x060008A7 RID: 2215
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMusic_PlayPrevious(IntPtr instancePtr);

		// Token: 0x060008A8 RID: 2216
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMusic_PlayNext(IntPtr instancePtr);

		// Token: 0x060008A9 RID: 2217
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamMusic_SetVolume(IntPtr instancePtr, float flVolume);

		// Token: 0x060008AA RID: 2218
		[DllImport("Steam_api")]
		internal static extern float SteamAPI_ISteamMusic_GetVolume(IntPtr instancePtr);

		// Token: 0x060008AB RID: 2219
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_RegisterSteamMusicRemote(IntPtr instancePtr, string pchName);

		// Token: 0x060008AC RID: 2220
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_DeregisterSteamMusicRemote(IntPtr instancePtr);

		// Token: 0x060008AD RID: 2221
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_BIsCurrentMusicRemote(IntPtr instancePtr);

		// Token: 0x060008AE RID: 2222
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_BActivationSuccess(IntPtr instancePtr, bool bValue);

		// Token: 0x060008AF RID: 2223
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_SetDisplayName(IntPtr instancePtr, string pchDisplayName);

		// Token: 0x060008B0 RID: 2224
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_SetPNGIcon_64x64(IntPtr instancePtr, IntPtr pvBuffer, uint cbBufferLength);

		// Token: 0x060008B1 RID: 2225
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_EnablePlayPrevious(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B2 RID: 2226
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_EnablePlayNext(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B3 RID: 2227
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_EnableShuffled(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B4 RID: 2228
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_EnableLooped(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B5 RID: 2229
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_EnableQueue(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B6 RID: 2230
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_EnablePlaylists(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B7 RID: 2231
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdatePlaybackStatus(IntPtr instancePtr, int nStatus);

		// Token: 0x060008B8 RID: 2232
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdateShuffled(IntPtr instancePtr, bool bValue);

		// Token: 0x060008B9 RID: 2233
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdateLooped(IntPtr instancePtr, bool bValue);

		// Token: 0x060008BA RID: 2234
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdateVolume(IntPtr instancePtr, float flValue);

		// Token: 0x060008BB RID: 2235
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_CurrentEntryWillChange(IntPtr instancePtr);

		// Token: 0x060008BC RID: 2236
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_CurrentEntryIsAvailable(IntPtr instancePtr, bool bAvailable);

		// Token: 0x060008BD RID: 2237
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdateCurrentEntryText(IntPtr instancePtr, string pchText);

		// Token: 0x060008BE RID: 2238
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds(IntPtr instancePtr, int nValue);

		// Token: 0x060008BF RID: 2239
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_UpdateCurrentEntryCoverArt(IntPtr instancePtr, IntPtr pvBuffer, uint cbBufferLength);

		// Token: 0x060008C0 RID: 2240
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_CurrentEntryDidChange(IntPtr instancePtr);

		// Token: 0x060008C1 RID: 2241
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_QueueWillChange(IntPtr instancePtr);

		// Token: 0x060008C2 RID: 2242
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_ResetQueueEntries(IntPtr instancePtr);

		// Token: 0x060008C3 RID: 2243
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_SetQueueEntry(IntPtr instancePtr, int nID, int nPosition, string pchEntryText);

		// Token: 0x060008C4 RID: 2244
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_SetCurrentQueueEntry(IntPtr instancePtr, int nID);

		// Token: 0x060008C5 RID: 2245
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_QueueDidChange(IntPtr instancePtr);

		// Token: 0x060008C6 RID: 2246
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_PlaylistWillChange(IntPtr instancePtr);

		// Token: 0x060008C7 RID: 2247
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_ResetPlaylistEntries(IntPtr instancePtr);

		// Token: 0x060008C8 RID: 2248
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_SetPlaylistEntry(IntPtr instancePtr, int nID, int nPosition, string pchEntryText);

		// Token: 0x060008C9 RID: 2249
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_SetCurrentPlaylistEntry(IntPtr instancePtr, int nID);

		// Token: 0x060008CA RID: 2250
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamMusicRemote_PlaylistDidChange(IntPtr instancePtr);

		// Token: 0x060008CB RID: 2251
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamHTTP_CreateHTTPRequest(IntPtr instancePtr, uint eHTTPRequestMethod, string pchAbsoluteURL);

		// Token: 0x060008CC RID: 2252
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestContextValue(IntPtr instancePtr, uint hRequest, ulong ulContextValue);

		// Token: 0x060008CD RID: 2253
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestNetworkActivityTimeout(IntPtr instancePtr, uint hRequest, uint unTimeoutSeconds);

		// Token: 0x060008CE RID: 2254
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestHeaderValue(IntPtr instancePtr, uint hRequest, string pchHeaderName, string pchHeaderValue);

		// Token: 0x060008CF RID: 2255
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestGetOrPostParameter(IntPtr instancePtr, uint hRequest, string pchParamName, string pchParamValue);

		// Token: 0x060008D0 RID: 2256
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SendHTTPRequest(IntPtr instancePtr, uint hRequest, ref ulong pCallHandle);

		// Token: 0x060008D1 RID: 2257
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SendHTTPRequestAndStreamResponse(IntPtr instancePtr, uint hRequest, ref ulong pCallHandle);

		// Token: 0x060008D2 RID: 2258
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_DeferHTTPRequest(IntPtr instancePtr, uint hRequest);

		// Token: 0x060008D3 RID: 2259
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_PrioritizeHTTPRequest(IntPtr instancePtr, uint hRequest);

		// Token: 0x060008D4 RID: 2260
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPResponseHeaderSize(IntPtr instancePtr, uint hRequest, string pchHeaderName, ref uint unResponseHeaderSize);

		// Token: 0x060008D5 RID: 2261
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPResponseHeaderValue(IntPtr instancePtr, uint hRequest, string pchHeaderName, IntPtr pHeaderValueBuffer, uint unBufferSize);

		// Token: 0x060008D6 RID: 2262
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPResponseBodySize(IntPtr instancePtr, uint hRequest, ref uint unBodySize);

		// Token: 0x060008D7 RID: 2263
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPResponseBodyData(IntPtr instancePtr, uint hRequest, IntPtr pBodyDataBuffer, uint unBufferSize);

		// Token: 0x060008D8 RID: 2264
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPStreamingResponseBodyData(IntPtr instancePtr, uint hRequest, uint cOffset, IntPtr pBodyDataBuffer, uint unBufferSize);

		// Token: 0x060008D9 RID: 2265
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_ReleaseHTTPRequest(IntPtr instancePtr, uint hRequest);

		// Token: 0x060008DA RID: 2266
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPDownloadProgressPct(IntPtr instancePtr, uint hRequest, ref float pflPercentOut);

		// Token: 0x060008DB RID: 2267
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestRawPostBody(IntPtr instancePtr, uint hRequest, string pchContentType, IntPtr pubBody, uint unBodyLen);

		// Token: 0x060008DC RID: 2268
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamHTTP_CreateCookieContainer(IntPtr instancePtr, bool bAllowResponsesToModify);

		// Token: 0x060008DD RID: 2269
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_ReleaseCookieContainer(IntPtr instancePtr, uint hCookieContainer);

		// Token: 0x060008DE RID: 2270
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetCookie(IntPtr instancePtr, uint hCookieContainer, string pchHost, string pchUrl, string pchCookie);

		// Token: 0x060008DF RID: 2271
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestCookieContainer(IntPtr instancePtr, uint hRequest, uint hCookieContainer);

		// Token: 0x060008E0 RID: 2272
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestUserAgentInfo(IntPtr instancePtr, uint hRequest, string pchUserAgentInfo);

		// Token: 0x060008E1 RID: 2273
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate(IntPtr instancePtr, uint hRequest, bool bRequireVerifiedCertificate);

		// Token: 0x060008E2 RID: 2274
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS(IntPtr instancePtr, uint hRequest, uint unMilliseconds);

		// Token: 0x060008E3 RID: 2275
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTTP_GetHTTPRequestWasTimedOut(IntPtr instancePtr, uint hRequest, ref bool pbWasTimedOut);

		// Token: 0x060008E4 RID: 2276
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamController_Init(IntPtr instancePtr);

		// Token: 0x060008E5 RID: 2277
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamController_Shutdown(IntPtr instancePtr);

		// Token: 0x060008E6 RID: 2278
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_RunFrame(IntPtr instancePtr);

		// Token: 0x060008E7 RID: 2279
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamController_GetConnectedControllers(IntPtr instancePtr, ref ulong handlesOut);

		// Token: 0x060008E8 RID: 2280
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamController_ShowBindingPanel(IntPtr instancePtr, ulong controllerHandle);

		// Token: 0x060008E9 RID: 2281
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamController_GetActionSetHandle(IntPtr instancePtr, string pszActionSetName);

		// Token: 0x060008EA RID: 2282
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_ActivateActionSet(IntPtr instancePtr, ulong controllerHandle, ulong actionSetHandle);

		// Token: 0x060008EB RID: 2283
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamController_GetCurrentActionSet(IntPtr instancePtr, ulong controllerHandle);

		// Token: 0x060008EC RID: 2284
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_ActivateActionSetLayer(IntPtr instancePtr, ulong controllerHandle, ulong actionSetLayerHandle);

		// Token: 0x060008ED RID: 2285
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_DeactivateActionSetLayer(IntPtr instancePtr, ulong controllerHandle, ulong actionSetLayerHandle);

		// Token: 0x060008EE RID: 2286
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_DeactivateAllActionSetLayers(IntPtr instancePtr, ulong controllerHandle);

		// Token: 0x060008EF RID: 2287
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamController_GetActiveActionSetLayers(IntPtr instancePtr, ulong controllerHandle, ref ulong handlesOut);

		// Token: 0x060008F0 RID: 2288
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamController_GetDigitalActionHandle(IntPtr instancePtr, string pszActionName);

		// Token: 0x060008F1 RID: 2289
		[DllImport("Steam_api")]
		internal static extern ControllerDigitalActionData_t SteamAPI_ISteamController_GetDigitalActionData(IntPtr instancePtr, ulong controllerHandle, ulong digitalActionHandle);

		// Token: 0x060008F2 RID: 2290
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamController_GetDigitalActionOrigins(IntPtr instancePtr, ulong controllerHandle, ulong actionSetHandle, ulong digitalActionHandle, ref uint originsOut);

		// Token: 0x060008F3 RID: 2291
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamController_GetAnalogActionHandle(IntPtr instancePtr, string pszActionName);

		// Token: 0x060008F4 RID: 2292
		[DllImport("Steam_api")]
		internal static extern ControllerAnalogActionData_t SteamAPI_ISteamController_GetAnalogActionData(IntPtr instancePtr, ulong controllerHandle, ulong analogActionHandle);

		// Token: 0x060008F5 RID: 2293
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamController_GetAnalogActionOrigins(IntPtr instancePtr, ulong controllerHandle, ulong actionSetHandle, ulong analogActionHandle, ref uint originsOut);

		// Token: 0x060008F6 RID: 2294
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_StopAnalogActionMomentum(IntPtr instancePtr, ulong controllerHandle, ulong eAction);

		// Token: 0x060008F7 RID: 2295
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_TriggerHapticPulse(IntPtr instancePtr, ulong controllerHandle, uint eTargetPad, char usDurationMicroSec);

		// Token: 0x060008F8 RID: 2296
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_TriggerRepeatedHapticPulse(IntPtr instancePtr, ulong controllerHandle, uint eTargetPad, char usDurationMicroSec, char usOffMicroSec, char unRepeat, uint nFlags);

		// Token: 0x060008F9 RID: 2297
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_TriggerVibration(IntPtr instancePtr, ulong controllerHandle, char usLeftSpeed, char usRightSpeed);

		// Token: 0x060008FA RID: 2298
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamController_SetLEDColor(IntPtr instancePtr, ulong controllerHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags);

		// Token: 0x060008FB RID: 2299
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamController_GetGamepadIndexForController(IntPtr instancePtr, ulong ulControllerHandle);

		// Token: 0x060008FC RID: 2300
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamController_GetControllerForGamepadIndex(IntPtr instancePtr, int nIndex);

		// Token: 0x060008FD RID: 2301
		[DllImport("Steam_api")]
		internal static extern ControllerMotionData_t SteamAPI_ISteamController_GetMotionData(IntPtr instancePtr, ulong controllerHandle);

		// Token: 0x060008FE RID: 2302
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamController_ShowDigitalActionOrigins(IntPtr instancePtr, ulong controllerHandle, ulong digitalActionHandle, float flScale, float flXPosition, float flYPosition);

		// Token: 0x060008FF RID: 2303
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamController_ShowAnalogActionOrigins(IntPtr instancePtr, ulong controllerHandle, ulong analogActionHandle, float flScale, float flXPosition, float flYPosition);

		// Token: 0x06000900 RID: 2304
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamController_GetStringForActionOrigin(IntPtr instancePtr, uint eOrigin);

		// Token: 0x06000901 RID: 2305
		[DllImport("Steam_api")]
		internal static extern IntPtr SteamAPI_ISteamController_GetGlyphForActionOrigin(IntPtr instancePtr, uint eOrigin);

		// Token: 0x06000902 RID: 2306
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamController_GetInputTypeForHandle(IntPtr instancePtr, ulong controllerHandle);

		// Token: 0x06000903 RID: 2307
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_CreateQueryUserUGCRequest(IntPtr instancePtr, uint unAccountID, uint eListType, uint eMatchingUGCType, uint eSortOrder, uint nCreatorAppID, uint nConsumerAppID, uint unPage);

		// Token: 0x06000904 RID: 2308
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_CreateQueryAllUGCRequest(IntPtr instancePtr, uint eQueryType, uint eMatchingeMatchingUGCTypeFileType, uint nCreatorAppID, uint nConsumerAppID, uint unPage);

		// Token: 0x06000905 RID: 2309
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_CreateQueryUGCDetailsRequest(IntPtr instancePtr, ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs);

		// Token: 0x06000906 RID: 2310
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_SendQueryUGCRequest(IntPtr instancePtr, ulong handle);

		// Token: 0x06000907 RID: 2311
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCResult(IntPtr instancePtr, ulong handle, uint index, ref SteamUGCDetails_t pDetails);

		// Token: 0x06000908 RID: 2312
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCPreviewURL(IntPtr instancePtr, ulong handle, uint index, StringBuilder pchURL, uint cchURLSize);

		// Token: 0x06000909 RID: 2313
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCMetadata(IntPtr instancePtr, ulong handle, uint index, StringBuilder pchMetadata, uint cchMetadatasize);

		// Token: 0x0600090A RID: 2314
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCChildren(IntPtr instancePtr, ulong handle, uint index, ref ulong pvecPublishedFileID, uint cMaxEntries);

		// Token: 0x0600090B RID: 2315
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCStatistic(IntPtr instancePtr, ulong handle, uint index, uint eStatType, ref ulong pStatValue);

		// Token: 0x0600090C RID: 2316
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUGC_GetQueryUGCNumAdditionalPreviews(IntPtr instancePtr, ulong handle, uint index);

		// Token: 0x0600090D RID: 2317
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCAdditionalPreview(IntPtr instancePtr, ulong handle, uint index, uint previewIndex, StringBuilder pchURLOrVideoID, uint cchURLSize, StringBuilder pchOriginalFileName, uint cchOriginalFileNameSize, ref uint pPreviewType);

		// Token: 0x0600090E RID: 2318
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUGC_GetQueryUGCNumKeyValueTags(IntPtr instancePtr, ulong handle, uint index);

		// Token: 0x0600090F RID: 2319
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetQueryUGCKeyValueTag(IntPtr instancePtr, ulong handle, uint index, uint keyValueTagIndex, StringBuilder pchKey, uint cchKeySize, StringBuilder pchValue, uint cchValueSize);

		// Token: 0x06000910 RID: 2320
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_ReleaseQueryUGCRequest(IntPtr instancePtr, ulong handle);

		// Token: 0x06000911 RID: 2321
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_AddRequiredTag(IntPtr instancePtr, ulong handle, string pTagName);

		// Token: 0x06000912 RID: 2322
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_AddExcludedTag(IntPtr instancePtr, ulong handle, string pTagName);

		// Token: 0x06000913 RID: 2323
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnOnlyIDs(IntPtr instancePtr, ulong handle, bool bReturnOnlyIDs);

		// Token: 0x06000914 RID: 2324
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnKeyValueTags(IntPtr instancePtr, ulong handle, bool bReturnKeyValueTags);

		// Token: 0x06000915 RID: 2325
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnLongDescription(IntPtr instancePtr, ulong handle, bool bReturnLongDescription);

		// Token: 0x06000916 RID: 2326
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnMetadata(IntPtr instancePtr, ulong handle, bool bReturnMetadata);

		// Token: 0x06000917 RID: 2327
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnChildren(IntPtr instancePtr, ulong handle, bool bReturnChildren);

		// Token: 0x06000918 RID: 2328
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnAdditionalPreviews(IntPtr instancePtr, ulong handle, bool bReturnAdditionalPreviews);

		// Token: 0x06000919 RID: 2329
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnTotalOnly(IntPtr instancePtr, ulong handle, bool bReturnTotalOnly);

		// Token: 0x0600091A RID: 2330
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetReturnPlaytimeStats(IntPtr instancePtr, ulong handle, uint unDays);

		// Token: 0x0600091B RID: 2331
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetLanguage(IntPtr instancePtr, ulong handle, string pchLanguage);

		// Token: 0x0600091C RID: 2332
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetAllowCachedResponse(IntPtr instancePtr, ulong handle, uint unMaxAgeSeconds);

		// Token: 0x0600091D RID: 2333
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetCloudFileNameFilter(IntPtr instancePtr, ulong handle, string pMatchCloudFileName);

		// Token: 0x0600091E RID: 2334
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetMatchAnyTag(IntPtr instancePtr, ulong handle, bool bMatchAnyTag);

		// Token: 0x0600091F RID: 2335
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetSearchText(IntPtr instancePtr, ulong handle, string pSearchText);

		// Token: 0x06000920 RID: 2336
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetRankedByTrendDays(IntPtr instancePtr, ulong handle, uint unDays);

		// Token: 0x06000921 RID: 2337
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_AddRequiredKeyValueTag(IntPtr instancePtr, ulong handle, string pKey, string pValue);

		// Token: 0x06000922 RID: 2338
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_RequestUGCDetails(IntPtr instancePtr, ulong nPublishedFileID, uint unMaxAgeSeconds);

		// Token: 0x06000923 RID: 2339
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_CreateItem(IntPtr instancePtr, uint nConsumerAppId, uint eFileType);

		// Token: 0x06000924 RID: 2340
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_StartItemUpdate(IntPtr instancePtr, uint nConsumerAppId, ulong nPublishedFileID);

		// Token: 0x06000925 RID: 2341
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemTitle(IntPtr instancePtr, ulong handle, string pchTitle);

		// Token: 0x06000926 RID: 2342
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemDescription(IntPtr instancePtr, ulong handle, string pchDescription);

		// Token: 0x06000927 RID: 2343
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemUpdateLanguage(IntPtr instancePtr, ulong handle, string pchLanguage);

		// Token: 0x06000928 RID: 2344
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemMetadata(IntPtr instancePtr, ulong handle, string pchMetaData);

		// Token: 0x06000929 RID: 2345
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemVisibility(IntPtr instancePtr, ulong handle, uint eVisibility);

		// Token: 0x0600092A RID: 2346
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemTags(IntPtr instancePtr, ulong updateHandle, ref SteamParamStringArray_t pTags);

		// Token: 0x0600092B RID: 2347
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemContent(IntPtr instancePtr, ulong handle, string pszContentFolder);

		// Token: 0x0600092C RID: 2348
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_SetItemPreview(IntPtr instancePtr, ulong handle, string pszPreviewFile);

		// Token: 0x0600092D RID: 2349
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_RemoveItemKeyValueTags(IntPtr instancePtr, ulong handle, string pchKey);

		// Token: 0x0600092E RID: 2350
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_AddItemKeyValueTag(IntPtr instancePtr, ulong handle, string pchKey, string pchValue);

		// Token: 0x0600092F RID: 2351
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_AddItemPreviewFile(IntPtr instancePtr, ulong handle, string pszPreviewFile, uint type);

		// Token: 0x06000930 RID: 2352
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_AddItemPreviewVideo(IntPtr instancePtr, ulong handle, string pszVideoID);

		// Token: 0x06000931 RID: 2353
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_UpdateItemPreviewFile(IntPtr instancePtr, ulong handle, uint index, string pszPreviewFile);

		// Token: 0x06000932 RID: 2354
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_UpdateItemPreviewVideo(IntPtr instancePtr, ulong handle, uint index, string pszVideoID);

		// Token: 0x06000933 RID: 2355
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_RemoveItemPreview(IntPtr instancePtr, ulong handle, uint index);

		// Token: 0x06000934 RID: 2356
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_SubmitItemUpdate(IntPtr instancePtr, ulong handle, string pchChangeNote);

		// Token: 0x06000935 RID: 2357
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUGC_GetItemUpdateProgress(IntPtr instancePtr, ulong handle, ref ulong punBytesProcessed, ref ulong punBytesTotal);

		// Token: 0x06000936 RID: 2358
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_SetUserItemVote(IntPtr instancePtr, ulong nPublishedFileID, bool bVoteUp);

		// Token: 0x06000937 RID: 2359
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_GetUserItemVote(IntPtr instancePtr, ulong nPublishedFileID);

		// Token: 0x06000938 RID: 2360
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_AddItemToFavorites(IntPtr instancePtr, uint nAppId, ulong nPublishedFileID);

		// Token: 0x06000939 RID: 2361
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_RemoveItemFromFavorites(IntPtr instancePtr, uint nAppId, ulong nPublishedFileID);

		// Token: 0x0600093A RID: 2362
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_SubscribeItem(IntPtr instancePtr, ulong nPublishedFileID);

		// Token: 0x0600093B RID: 2363
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_UnsubscribeItem(IntPtr instancePtr, ulong nPublishedFileID);

		// Token: 0x0600093C RID: 2364
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUGC_GetNumSubscribedItems(IntPtr instancePtr);

		// Token: 0x0600093D RID: 2365
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUGC_GetSubscribedItems(IntPtr instancePtr, ref ulong pvecPublishedFileID, uint cMaxEntries);

		// Token: 0x0600093E RID: 2366
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamUGC_GetItemState(IntPtr instancePtr, ulong nPublishedFileID);

		// Token: 0x0600093F RID: 2367
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetItemInstallInfo(IntPtr instancePtr, ulong nPublishedFileID, ref ulong punSizeOnDisk, StringBuilder pchFolder, uint cchFolderSize, ref uint punTimeStamp);

		// Token: 0x06000940 RID: 2368
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_GetItemDownloadInfo(IntPtr instancePtr, ulong nPublishedFileID, ref ulong punBytesDownloaded, ref ulong punBytesTotal);

		// Token: 0x06000941 RID: 2369
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_DownloadItem(IntPtr instancePtr, ulong nPublishedFileID, bool bHighPriority);

		// Token: 0x06000942 RID: 2370
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamUGC_BInitWorkshopForGameServer(IntPtr instancePtr, uint unWorkshopDepotID, string pszFolder);

		// Token: 0x06000943 RID: 2371
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamUGC_SuspendDownloads(IntPtr instancePtr, bool bSuspend);

		// Token: 0x06000944 RID: 2372
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_StartPlaytimeTracking(IntPtr instancePtr, ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs);

		// Token: 0x06000945 RID: 2373
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_StopPlaytimeTracking(IntPtr instancePtr, ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs);

		// Token: 0x06000946 RID: 2374
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_StopPlaytimeTrackingForAllItems(IntPtr instancePtr);

		// Token: 0x06000947 RID: 2375
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_AddDependency(IntPtr instancePtr, ulong nParentPublishedFileID, ulong nChildPublishedFileID);

		// Token: 0x06000948 RID: 2376
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_RemoveDependency(IntPtr instancePtr, ulong nParentPublishedFileID, ulong nChildPublishedFileID);

		// Token: 0x06000949 RID: 2377
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_AddAppDependency(IntPtr instancePtr, ulong nPublishedFileID, uint nAppID);

		// Token: 0x0600094A RID: 2378
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_RemoveAppDependency(IntPtr instancePtr, ulong nPublishedFileID, uint nAppID);

		// Token: 0x0600094B RID: 2379
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_GetAppDependencies(IntPtr instancePtr, ulong nPublishedFileID);

		// Token: 0x0600094C RID: 2380
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamUGC_DeleteItem(IntPtr instancePtr, ulong nPublishedFileID);

		// Token: 0x0600094D RID: 2381
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamAppList_GetNumInstalledApps(IntPtr instancePtr);

		// Token: 0x0600094E RID: 2382
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamAppList_GetInstalledApps(IntPtr instancePtr, ref uint pvecAppID, uint unMaxAppIDs);

		// Token: 0x0600094F RID: 2383
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamAppList_GetAppName(IntPtr instancePtr, uint nAppID, StringBuilder pchName, int cchNameMax);

		// Token: 0x06000950 RID: 2384
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamAppList_GetAppInstallDir(IntPtr instancePtr, uint nAppID, string pchDirectory, int cchNameMax);

		// Token: 0x06000951 RID: 2385
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamAppList_GetAppBuildId(IntPtr instancePtr, uint nAppID);

		// Token: 0x06000952 RID: 2386
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_DestructISteamHTMLSurface(IntPtr instancePtr);

		// Token: 0x06000953 RID: 2387
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTMLSurface_Init(IntPtr instancePtr);

		// Token: 0x06000954 RID: 2388
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamHTMLSurface_Shutdown(IntPtr instancePtr);

		// Token: 0x06000955 RID: 2389
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamHTMLSurface_CreateBrowser(IntPtr instancePtr, string pchUserAgent, string pchUserCSS);

		// Token: 0x06000956 RID: 2390
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_RemoveBrowser(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x06000957 RID: 2391
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_LoadURL(IntPtr instancePtr, uint unBrowserHandle, string pchURL, string pchPostData);

		// Token: 0x06000958 RID: 2392
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetSize(IntPtr instancePtr, uint unBrowserHandle, uint unWidth, uint unHeight);

		// Token: 0x06000959 RID: 2393
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_StopLoad(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600095A RID: 2394
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_Reload(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600095B RID: 2395
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_GoBack(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600095C RID: 2396
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_GoForward(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600095D RID: 2397
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_AddHeader(IntPtr instancePtr, uint unBrowserHandle, string pchKey, string pchValue);

		// Token: 0x0600095E RID: 2398
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_ExecuteJavascript(IntPtr instancePtr, uint unBrowserHandle, string pchScript);

		// Token: 0x0600095F RID: 2399
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_MouseUp(IntPtr instancePtr, uint unBrowserHandle, uint eMouseButton);

		// Token: 0x06000960 RID: 2400
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_MouseDown(IntPtr instancePtr, uint unBrowserHandle, uint eMouseButton);

		// Token: 0x06000961 RID: 2401
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_MouseDoubleClick(IntPtr instancePtr, uint unBrowserHandle, uint eMouseButton);

		// Token: 0x06000962 RID: 2402
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_MouseMove(IntPtr instancePtr, uint unBrowserHandle, int x, int y);

		// Token: 0x06000963 RID: 2403
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_MouseWheel(IntPtr instancePtr, uint unBrowserHandle, int nDelta);

		// Token: 0x06000964 RID: 2404
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_KeyDown(IntPtr instancePtr, uint unBrowserHandle, uint nNativeKeyCode, uint eHTMLKeyModifiers);

		// Token: 0x06000965 RID: 2405
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_KeyUp(IntPtr instancePtr, uint unBrowserHandle, uint nNativeKeyCode, uint eHTMLKeyModifiers);

		// Token: 0x06000966 RID: 2406
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_KeyChar(IntPtr instancePtr, uint unBrowserHandle, uint cUnicodeChar, uint eHTMLKeyModifiers);

		// Token: 0x06000967 RID: 2407
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetHorizontalScroll(IntPtr instancePtr, uint unBrowserHandle, uint nAbsolutePixelScroll);

		// Token: 0x06000968 RID: 2408
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetVerticalScroll(IntPtr instancePtr, uint unBrowserHandle, uint nAbsolutePixelScroll);

		// Token: 0x06000969 RID: 2409
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetKeyFocus(IntPtr instancePtr, uint unBrowserHandle, bool bHasKeyFocus);

		// Token: 0x0600096A RID: 2410
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_ViewSource(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600096B RID: 2411
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_CopyToClipboard(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600096C RID: 2412
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_PasteFromClipboard(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600096D RID: 2413
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_Find(IntPtr instancePtr, uint unBrowserHandle, string pchSearchStr, bool bCurrentlyInFind, bool bReverse);

		// Token: 0x0600096E RID: 2414
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_StopFind(IntPtr instancePtr, uint unBrowserHandle);

		// Token: 0x0600096F RID: 2415
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_GetLinkAtPosition(IntPtr instancePtr, uint unBrowserHandle, int x, int y);

		// Token: 0x06000970 RID: 2416
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetCookie(IntPtr instancePtr, string pchHostname, string pchKey, string pchValue, string pchPath, ulong nExpires, bool bSecure, bool bHTTPOnly);

		// Token: 0x06000971 RID: 2417
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetPageScaleFactor(IntPtr instancePtr, uint unBrowserHandle, float flZoom, int nPointX, int nPointY);

		// Token: 0x06000972 RID: 2418
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetBackgroundMode(IntPtr instancePtr, uint unBrowserHandle, bool bBackgroundMode);

		// Token: 0x06000973 RID: 2419
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_SetDPIScalingFactor(IntPtr instancePtr, uint unBrowserHandle, float flDPIScaling);

		// Token: 0x06000974 RID: 2420
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_AllowStartRequest(IntPtr instancePtr, uint unBrowserHandle, bool bAllowed);

		// Token: 0x06000975 RID: 2421
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamHTMLSurface_JSDialogResponse(IntPtr instancePtr, uint unBrowserHandle, bool bResult);

		// Token: 0x06000976 RID: 2422
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamInventory_GetResultStatus(IntPtr instancePtr, int resultHandle);

		// Token: 0x06000977 RID: 2423
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetResultItems(IntPtr instancePtr, int resultHandle, [In] [Out] SteamItemDetails_t[] pOutItemsArray, ref uint punOutItemsArraySize);

		// Token: 0x06000978 RID: 2424
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetResultItemProperty(IntPtr instancePtr, int resultHandle, uint unItemIndex, string pchPropertyName, StringBuilder pchValueBuffer, ref uint punValueBufferSizeOut);

		// Token: 0x06000979 RID: 2425
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamInventory_GetResultTimestamp(IntPtr instancePtr, int resultHandle);

		// Token: 0x0600097A RID: 2426
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_CheckResultSteamID(IntPtr instancePtr, int resultHandle, ulong steamIDExpected);

		// Token: 0x0600097B RID: 2427
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamInventory_DestroyResult(IntPtr instancePtr, int resultHandle);

		// Token: 0x0600097C RID: 2428
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetAllItems(IntPtr instancePtr, ref int pResultHandle);

		// Token: 0x0600097D RID: 2429
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetItemsByID(IntPtr instancePtr, ref int pResultHandle, [In] [Out] ulong[] pInstanceIDs, uint unCountInstanceIDs);

		// Token: 0x0600097E RID: 2430
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_SerializeResult(IntPtr instancePtr, int resultHandle, IntPtr pOutBuffer, ref uint punOutBufferSize);

		// Token: 0x0600097F RID: 2431
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_DeserializeResult(IntPtr instancePtr, ref int pOutResultHandle, IntPtr pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE);

		// Token: 0x06000980 RID: 2432
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GenerateItems(IntPtr instancePtr, ref int pResultHandle, [In] [Out] int[] pArrayItemDefs, [In] [Out] uint[] punArrayQuantity, uint unArrayLength);

		// Token: 0x06000981 RID: 2433
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GrantPromoItems(IntPtr instancePtr, ref int pResultHandle);

		// Token: 0x06000982 RID: 2434
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_AddPromoItem(IntPtr instancePtr, ref int pResultHandle, int itemDef);

		// Token: 0x06000983 RID: 2435
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_AddPromoItems(IntPtr instancePtr, ref int pResultHandle, [In] [Out] int[] pArrayItemDefs, uint unArrayLength);

		// Token: 0x06000984 RID: 2436
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_ConsumeItem(IntPtr instancePtr, ref int pResultHandle, ulong itemConsume, uint unQuantity);

		// Token: 0x06000985 RID: 2437
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_ExchangeItems(IntPtr instancePtr, ref int pResultHandle, [In] [Out] int[] pArrayGenerate, [In] [Out] uint[] punArrayGenerateQuantity, uint unArrayGenerateLength, [In] [Out] ulong[] pArrayDestroy, [In] [Out] uint[] punArrayDestroyQuantity, uint unArrayDestroyLength);

		// Token: 0x06000986 RID: 2438
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_TransferItemQuantity(IntPtr instancePtr, ref int pResultHandle, ulong itemIdSource, uint unQuantity, ulong itemIdDest);

		// Token: 0x06000987 RID: 2439
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamInventory_SendItemDropHeartbeat(IntPtr instancePtr);

		// Token: 0x06000988 RID: 2440
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_TriggerItemDrop(IntPtr instancePtr, ref int pResultHandle, int dropListDefinition);

		// Token: 0x06000989 RID: 2441
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_TradeItems(IntPtr instancePtr, ref int pResultHandle, ulong steamIDTradePartner, [In] [Out] ulong[] pArrayGive, [In] [Out] uint[] pArrayGiveQuantity, uint nArrayGiveLength, [In] [Out] ulong[] pArrayGet, [In] [Out] uint[] pArrayGetQuantity, uint nArrayGetLength);

		// Token: 0x0600098A RID: 2442
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_LoadItemDefinitions(IntPtr instancePtr);

		// Token: 0x0600098B RID: 2443
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetItemDefinitionIDs(IntPtr instancePtr, [In] [Out] int[] pItemDefIDs, ref uint punItemDefIDsArraySize);

		// Token: 0x0600098C RID: 2444
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetItemDefinitionProperty(IntPtr instancePtr, int iDefinition, string pchPropertyName, StringBuilder pchValueBuffer, ref uint punValueBufferSizeOut);

		// Token: 0x0600098D RID: 2445
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamInventory_RequestEligiblePromoItemDefinitionsIDs(IntPtr instancePtr, ulong steamID);

		// Token: 0x0600098E RID: 2446
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetEligiblePromoItemDefinitionIDs(IntPtr instancePtr, ulong steamID, [In] [Out] int[] pItemDefIDs, ref uint punItemDefIDsArraySize);

		// Token: 0x0600098F RID: 2447
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamInventory_StartPurchase(IntPtr instancePtr, [In] [Out] int[] pArrayItemDefs, [In] [Out] uint[] punArrayQuantity, uint unArrayLength);

		// Token: 0x06000990 RID: 2448
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamInventory_RequestPrices(IntPtr instancePtr);

		// Token: 0x06000991 RID: 2449
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamInventory_GetNumItemsWithPrices(IntPtr instancePtr);

		// Token: 0x06000992 RID: 2450
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetItemsWithPrices(IntPtr instancePtr, [In] [Out] int[] pArrayItemDefs, [In] [Out] ulong[] pPrices, uint unArrayLength);

		// Token: 0x06000993 RID: 2451
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_GetItemPrice(IntPtr instancePtr, int iDefinition, ref ulong pPrice);

		// Token: 0x06000994 RID: 2452
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamInventory_StartUpdateProperties(IntPtr instancePtr);

		// Token: 0x06000995 RID: 2453
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_RemoveProperty(IntPtr instancePtr, ulong handle, ulong nItemID, string pchPropertyName);

		// Token: 0x06000996 RID: 2454
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_SetProperty(IntPtr instancePtr, ulong handle, ulong nItemID, string pchPropertyName, string pchPropertyValue);

		// Token: 0x06000997 RID: 2455
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_SetProperty0(IntPtr instancePtr, ulong handle, ulong nItemID, string pchPropertyName, bool bValue);

		// Token: 0x06000998 RID: 2456
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_SetProperty1(IntPtr instancePtr, ulong handle, ulong nItemID, string pchPropertyName, long nValue);

		// Token: 0x06000999 RID: 2457
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_SetProperty2(IntPtr instancePtr, ulong handle, ulong nItemID, string pchPropertyName, float flValue);

		// Token: 0x0600099A RID: 2458
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamInventory_SubmitUpdateProperties(IntPtr instancePtr, ulong handle, ref int pResultHandle);

		// Token: 0x0600099B RID: 2459
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamVideo_GetVideoURL(IntPtr instancePtr, uint unVideoAppID);

		// Token: 0x0600099C RID: 2460
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamVideo_IsBroadcasting(IntPtr instancePtr, ref int pnNumViewers);

		// Token: 0x0600099D RID: 2461
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamVideo_GetOPFSettings(IntPtr instancePtr, uint unVideoAppID);

		// Token: 0x0600099E RID: 2462
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamVideo_GetOPFStringForApp(IntPtr instancePtr, uint unVideoAppID, string pchBuffer, ref int pnBufferSize);

		// Token: 0x0600099F RID: 2463
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamParentalSettings_BIsParentalLockEnabled(IntPtr instancePtr);

		// Token: 0x060009A0 RID: 2464
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamParentalSettings_BIsParentalLockLocked(IntPtr instancePtr);

		// Token: 0x060009A1 RID: 2465
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamParentalSettings_BIsAppBlocked(IntPtr instancePtr, uint nAppID);

		// Token: 0x060009A2 RID: 2466
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamParentalSettings_BIsAppInBlockList(IntPtr instancePtr, uint nAppID);

		// Token: 0x060009A3 RID: 2467
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamParentalSettings_BIsFeatureBlocked(IntPtr instancePtr, uint eFeature);

		// Token: 0x060009A4 RID: 2468
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamParentalSettings_BIsFeatureInBlockList(IntPtr instancePtr, uint eFeature);

		// Token: 0x060009A5 RID: 2469
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_InitGameServer(IntPtr instancePtr, uint unIP, char usGamePort, char usQueryPort, uint unFlags, uint nGameAppId, string pchVersionString);

		// Token: 0x060009A6 RID: 2470
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetProduct(IntPtr instancePtr, string pszProduct);

		// Token: 0x060009A7 RID: 2471
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetGameDescription(IntPtr instancePtr, string pszGameDescription);

		// Token: 0x060009A8 RID: 2472
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetModDir(IntPtr instancePtr, string pszModDir);

		// Token: 0x060009A9 RID: 2473
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetDedicatedServer(IntPtr instancePtr, bool bDedicated);

		// Token: 0x060009AA RID: 2474
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_LogOn(IntPtr instancePtr, string pszToken);

		// Token: 0x060009AB RID: 2475
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_LogOnAnonymous(IntPtr instancePtr);

		// Token: 0x060009AC RID: 2476
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_LogOff(IntPtr instancePtr);

		// Token: 0x060009AD RID: 2477
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_BLoggedOn(IntPtr instancePtr);

		// Token: 0x060009AE RID: 2478
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_BSecure(IntPtr instancePtr);

		// Token: 0x060009AF RID: 2479
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServer_GetSteamID(IntPtr instancePtr);

		// Token: 0x060009B0 RID: 2480
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_WasRestartRequested(IntPtr instancePtr);

		// Token: 0x060009B1 RID: 2481
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetMaxPlayerCount(IntPtr instancePtr, int cPlayersMax);

		// Token: 0x060009B2 RID: 2482
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetBotPlayerCount(IntPtr instancePtr, int cBotplayers);

		// Token: 0x060009B3 RID: 2483
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetServerName(IntPtr instancePtr, string pszServerName);

		// Token: 0x060009B4 RID: 2484
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetMapName(IntPtr instancePtr, string pszMapName);

		// Token: 0x060009B5 RID: 2485
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetPasswordProtected(IntPtr instancePtr, bool bPasswordProtected);

		// Token: 0x060009B6 RID: 2486
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetSpectatorPort(IntPtr instancePtr, char unSpectatorPort);

		// Token: 0x060009B7 RID: 2487
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetSpectatorServerName(IntPtr instancePtr, string pszSpectatorServerName);

		// Token: 0x060009B8 RID: 2488
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_ClearAllKeyValues(IntPtr instancePtr);

		// Token: 0x060009B9 RID: 2489
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetKeyValue(IntPtr instancePtr, string pKey, string pValue);

		// Token: 0x060009BA RID: 2490
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetGameTags(IntPtr instancePtr, string pchGameTags);

		// Token: 0x060009BB RID: 2491
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetGameData(IntPtr instancePtr, string pchGameData);

		// Token: 0x060009BC RID: 2492
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetRegion(IntPtr instancePtr, string pszRegion);

		// Token: 0x060009BD RID: 2493
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_SendUserConnectAndAuthenticate(IntPtr instancePtr, uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref CSteamID pSteamIDUser);

		// Token: 0x060009BE RID: 2494
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServer_CreateUnauthenticatedUserConnection(IntPtr instancePtr);

		// Token: 0x060009BF RID: 2495
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SendUserDisconnect(IntPtr instancePtr, ulong steamIDUser);

		// Token: 0x060009C0 RID: 2496
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_BUpdateUserData(IntPtr instancePtr, ulong steamIDUser, string pchPlayerName, uint uScore);

		// Token: 0x060009C1 RID: 2497
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamGameServer_GetAuthSessionTicket(IntPtr instancePtr, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);

		// Token: 0x060009C2 RID: 2498
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamGameServer_BeginAuthSession(IntPtr instancePtr, IntPtr pAuthTicket, int cbAuthTicket, ulong steamID);

		// Token: 0x060009C3 RID: 2499
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_EndAuthSession(IntPtr instancePtr, ulong steamID);

		// Token: 0x060009C4 RID: 2500
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_CancelAuthTicket(IntPtr instancePtr, uint hAuthTicket);

		// Token: 0x060009C5 RID: 2501
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamGameServer_UserHasLicenseForApp(IntPtr instancePtr, ulong steamID, uint appID);

		// Token: 0x060009C6 RID: 2502
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_RequestUserGroupStatus(IntPtr instancePtr, ulong steamIDUser, ulong steamIDGroup);

		// Token: 0x060009C7 RID: 2503
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_GetGameplayStats(IntPtr instancePtr);

		// Token: 0x060009C8 RID: 2504
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServer_GetServerReputation(IntPtr instancePtr);

		// Token: 0x060009C9 RID: 2505
		[DllImport("Steam_api")]
		internal static extern uint SteamAPI_ISteamGameServer_GetPublicIP(IntPtr instancePtr);

		// Token: 0x060009CA RID: 2506
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServer_HandleIncomingPacket(IntPtr instancePtr, IntPtr pData, int cbData, uint srcIP, char srcPort);

		// Token: 0x060009CB RID: 2507
		[DllImport("Steam_api")]
		internal static extern int SteamAPI_ISteamGameServer_GetNextOutgoingPacket(IntPtr instancePtr, IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref char pPort);

		// Token: 0x060009CC RID: 2508
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_EnableHeartbeats(IntPtr instancePtr, bool bActive);

		// Token: 0x060009CD RID: 2509
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_SetHeartbeatInterval(IntPtr instancePtr, int iHeartbeatInterval);

		// Token: 0x060009CE RID: 2510
		[DllImport("Steam_api")]
		internal static extern void SteamAPI_ISteamGameServer_ForceHeartbeat(IntPtr instancePtr);

		// Token: 0x060009CF RID: 2511
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServer_AssociateWithClan(IntPtr instancePtr, ulong steamIDClan);

		// Token: 0x060009D0 RID: 2512
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServer_ComputeNewPlayerCompatibility(IntPtr instancePtr, ulong steamIDNewPlayer);

		// Token: 0x060009D1 RID: 2513
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServerStats_RequestUserStats(IntPtr instancePtr, ulong steamIDUser);

		// Token: 0x060009D2 RID: 2514
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_GetUserStat(IntPtr instancePtr, ulong steamIDUser, string pchName, ref int pData);

		// Token: 0x060009D3 RID: 2515
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_GetUserStat0(IntPtr instancePtr, ulong steamIDUser, string pchName, ref float pData);

		// Token: 0x060009D4 RID: 2516
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_GetUserAchievement(IntPtr instancePtr, ulong steamIDUser, string pchName, ref bool pbAchieved);

		// Token: 0x060009D5 RID: 2517
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_SetUserStat(IntPtr instancePtr, ulong steamIDUser, string pchName, int nData);

		// Token: 0x060009D6 RID: 2518
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_SetUserStat0(IntPtr instancePtr, ulong steamIDUser, string pchName, float fData);

		// Token: 0x060009D7 RID: 2519
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_UpdateUserAvgRateStat(IntPtr instancePtr, ulong steamIDUser, string pchName, float flCountThisSession, double dSessionLength);

		// Token: 0x060009D8 RID: 2520
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_SetUserAchievement(IntPtr instancePtr, ulong steamIDUser, string pchName);

		// Token: 0x060009D9 RID: 2521
		[DllImport("Steam_api")]
		internal static extern bool SteamAPI_ISteamGameServerStats_ClearUserAchievement(IntPtr instancePtr, ulong steamIDUser, string pchName);

		// Token: 0x060009DA RID: 2522
		[DllImport("Steam_api")]
		internal static extern ulong SteamAPI_ISteamGameServerStats_StoreUserStats(IntPtr instancePtr, ulong steamIDUser);

		// Token: 0x060009DB RID: 2523
		[DllImport("Steam_api")]
		public static extern ulong CUserStatsReceived_t_SetCallback(NativeEntrypoints.SteamAPI_UserStatsReceived_t_Callback func);

		// Token: 0x060009DC RID: 2524
		[DllImport("Steam_api")]
		public static extern ulong CUserStatsReceived_t_RemoveCallback(ulong handle);

		// Token: 0x060009DD RID: 2525
		[DllImport("Steam_api")]
		public static extern ulong CSteamInventoryStartPurchaseResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamInventoryStartPurchaseResult_t_CallResult func);

		// Token: 0x060009DE RID: 2526
		[DllImport("Steam_api")]
		public static extern ulong CSteamInventoryStartPurchaseResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009DF RID: 2527
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageFileReadAsyncComplete_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageFileReadAsyncComplete_t_CallResult func);

		// Token: 0x060009E0 RID: 2528
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageFileReadAsyncComplete_t_RemoveCallResult(ulong handle);

		// Token: 0x060009E1 RID: 2529
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageGetPublishedItemVoteDetailsResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageGetPublishedItemVoteDetailsResult_t_CallResult func);

		// Token: 0x060009E2 RID: 2530
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageGetPublishedItemVoteDetailsResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009E3 RID: 2531
		[DllImport("Steam_api")]
		public static extern ulong CFileDetailsResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_FileDetailsResult_t_CallResult func);

		// Token: 0x060009E4 RID: 2532
		[DllImport("Steam_api")]
		public static extern ulong CFileDetailsResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009E5 RID: 2533
		[DllImport("Steam_api")]
		public static extern ulong CGSStatsStored_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GSStatsStored_t_CallResult func);

		// Token: 0x060009E6 RID: 2534
		[DllImport("Steam_api")]
		public static extern ulong CGSStatsStored_t_RemoveCallResult(ulong handle);

		// Token: 0x060009E7 RID: 2535
		[DllImport("Steam_api")]
		public static extern ulong CStartPlaytimeTrackingResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_StartPlaytimeTrackingResult_t_CallResult func);

		// Token: 0x060009E8 RID: 2536
		[DllImport("Steam_api")]
		public static extern ulong CStartPlaytimeTrackingResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009E9 RID: 2537
		[DllImport("Steam_api")]
		public static extern ulong CFriendsGetFollowerCount_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_FriendsGetFollowerCount_t_CallResult func);

		// Token: 0x060009EA RID: 2538
		[DllImport("Steam_api")]
		public static extern ulong CFriendsGetFollowerCount_t_RemoveCallResult(ulong handle);

		// Token: 0x060009EB RID: 2539
		[DllImport("Steam_api")]
		public static extern ulong CFriendsIsFollowing_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_FriendsIsFollowing_t_CallResult func);

		// Token: 0x060009EC RID: 2540
		[DllImport("Steam_api")]
		public static extern ulong CFriendsIsFollowing_t_RemoveCallResult(ulong handle);

		// Token: 0x060009ED RID: 2541
		[DllImport("Steam_api")]
		public static extern ulong CLobbyMatchList_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LobbyMatchList_t_CallResult func);

		// Token: 0x060009EE RID: 2542
		[DllImport("Steam_api")]
		public static extern ulong CLobbyMatchList_t_RemoveCallResult(ulong handle);

		// Token: 0x060009EF RID: 2543
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageUpdatePublishedFileResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageUpdatePublishedFileResult_t_CallResult func);

		// Token: 0x060009F0 RID: 2544
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageUpdatePublishedFileResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009F1 RID: 2545
		[DllImport("Steam_api")]
		public static extern ulong CStoreAuthURLResponse_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_StoreAuthURLResponse_t_CallResult func);

		// Token: 0x060009F2 RID: 2546
		[DllImport("Steam_api")]
		public static extern ulong CStoreAuthURLResponse_t_RemoveCallResult(ulong handle);

		// Token: 0x060009F3 RID: 2547
		[DllImport("Steam_api")]
		public static extern ulong CLobbyCreated_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LobbyCreated_t_CallResult func);

		// Token: 0x060009F4 RID: 2548
		[DllImport("Steam_api")]
		public static extern ulong CLobbyCreated_t_RemoveCallResult(ulong handle);

		// Token: 0x060009F5 RID: 2549
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageFileWriteAsyncComplete_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageFileWriteAsyncComplete_t_CallResult func);

		// Token: 0x060009F6 RID: 2550
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageFileWriteAsyncComplete_t_RemoveCallResult(ulong handle);

		// Token: 0x060009F7 RID: 2551
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageDeletePublishedFileResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageDeletePublishedFileResult_t_CallResult func);

		// Token: 0x060009F8 RID: 2552
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageDeletePublishedFileResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009F9 RID: 2553
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageGetPublishedFileDetailsResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageGetPublishedFileDetailsResult_t_CallResult func);

		// Token: 0x060009FA RID: 2554
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageGetPublishedFileDetailsResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009FB RID: 2555
		[DllImport("Steam_api")]
		public static extern ulong CAddUGCDependencyResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_AddUGCDependencyResult_t_CallResult func);

		// Token: 0x060009FC RID: 2556
		[DllImport("Steam_api")]
		public static extern ulong CAddUGCDependencyResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009FD RID: 2557
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageDownloadUGCResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageDownloadUGCResult_t_CallResult func);

		// Token: 0x060009FE RID: 2558
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageDownloadUGCResult_t_RemoveCallResult(ulong handle);

		// Token: 0x060009FF RID: 2559
		[DllImport("Steam_api")]
		public static extern ulong CSteamUGCQueryCompleted_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamUGCQueryCompleted_t_CallResult func);

		// Token: 0x06000A00 RID: 2560
		[DllImport("Steam_api")]
		public static extern ulong CSteamUGCQueryCompleted_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A01 RID: 2561
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageFileShareResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageFileShareResult_t_CallResult func);

		// Token: 0x06000A02 RID: 2562
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageFileShareResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A03 RID: 2563
		[DllImport("Steam_api")]
		public static extern ulong CLobbyEnter_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LobbyEnter_t_CallResult func);

		// Token: 0x06000A04 RID: 2564
		[DllImport("Steam_api")]
		public static extern ulong CLobbyEnter_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A05 RID: 2565
		[DllImport("Steam_api")]
		public static extern ulong CSubmitItemUpdateResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SubmitItemUpdateResult_t_CallResult func);

		// Token: 0x06000A06 RID: 2566
		[DllImport("Steam_api")]
		public static extern ulong CSubmitItemUpdateResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A07 RID: 2567
		[DllImport("Steam_api")]
		public static extern ulong CNumberOfCurrentPlayers_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_NumberOfCurrentPlayers_t_CallResult func);

		// Token: 0x06000A08 RID: 2568
		[DllImport("Steam_api")]
		public static extern ulong CNumberOfCurrentPlayers_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A09 RID: 2569
		[DllImport("Steam_api")]
		public static extern ulong CGSStatsReceived_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GSStatsReceived_t_CallResult func);

		// Token: 0x06000A0A RID: 2570
		[DllImport("Steam_api")]
		public static extern ulong CGSStatsReceived_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A0B RID: 2571
		[DllImport("Steam_api")]
		public static extern ulong CHTML_BrowserReady_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_HTML_BrowserReady_t_CallResult func);

		// Token: 0x06000A0C RID: 2572
		[DllImport("Steam_api")]
		public static extern ulong CHTML_BrowserReady_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A0D RID: 2573
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardScoresDownloaded_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardScoresDownloaded_t_CallResult func);

		// Token: 0x06000A0E RID: 2574
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardScoresDownloaded_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A0F RID: 2575
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageUpdateUserPublishedItemVoteResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageUpdateUserPublishedItemVoteResult_t_CallResult func);

		// Token: 0x06000A10 RID: 2576
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageUpdateUserPublishedItemVoteResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A11 RID: 2577
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumerateUserSubscribedFilesResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumerateUserSubscribedFilesResult_t_CallResult func);

		// Token: 0x06000A12 RID: 2578
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumerateUserSubscribedFilesResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A13 RID: 2579
		[DllImport("Steam_api")]
		public static extern ulong CCreateItemResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_CreateItemResult_t_CallResult func);

		// Token: 0x06000A14 RID: 2580
		[DllImport("Steam_api")]
		public static extern ulong CCreateItemResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A15 RID: 2581
		[DllImport("Steam_api")]
		public static extern ulong CDeleteItemResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_DeleteItemResult_t_CallResult func);

		// Token: 0x06000A16 RID: 2582
		[DllImport("Steam_api")]
		public static extern ulong CDeleteItemResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A17 RID: 2583
		[DllImport("Steam_api")]
		public static extern ulong CSetUserItemVoteResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SetUserItemVoteResult_t_CallResult func);

		// Token: 0x06000A18 RID: 2584
		[DllImport("Steam_api")]
		public static extern ulong CSetUserItemVoteResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A19 RID: 2585
		[DllImport("Steam_api")]
		public static extern ulong CSteamInventoryRequestPricesResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamInventoryRequestPricesResult_t_CallResult func);

		// Token: 0x06000A1A RID: 2586
		[DllImport("Steam_api")]
		public static extern ulong CSteamInventoryRequestPricesResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A1B RID: 2587
		[DllImport("Steam_api")]
		public static extern ulong CComputeNewPlayerCompatibilityResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_ComputeNewPlayerCompatibilityResult_t_CallResult func);

		// Token: 0x06000A1C RID: 2588
		[DllImport("Steam_api")]
		public static extern ulong CComputeNewPlayerCompatibilityResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A1D RID: 2589
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardScoreUploaded_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardScoreUploaded_t_CallResult func);

		// Token: 0x06000A1E RID: 2590
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardScoreUploaded_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A1F RID: 2591
		[DllImport("Steam_api")]
		public static extern ulong CGlobalAchievementPercentagesReady_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GlobalAchievementPercentagesReady_t_CallResult func);

		// Token: 0x06000A20 RID: 2592
		[DllImport("Steam_api")]
		public static extern ulong CGlobalAchievementPercentagesReady_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A21 RID: 2593
		[DllImport("Steam_api")]
		public static extern ulong CGlobalStatsReceived_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GlobalStatsReceived_t_CallResult func);

		// Token: 0x06000A22 RID: 2594
		[DllImport("Steam_api")]
		public static extern ulong CGlobalStatsReceived_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A23 RID: 2595
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumeratePublishedFilesByUserActionResult_t_CallResult func);

		// Token: 0x06000A24 RID: 2596
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A25 RID: 2597
		[DllImport("Steam_api")]
		public static extern ulong CClanOfficerListResponse_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_ClanOfficerListResponse_t_CallResult func);

		// Token: 0x06000A26 RID: 2598
		[DllImport("Steam_api")]
		public static extern ulong CClanOfficerListResponse_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A27 RID: 2599
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStoragePublishFileProgress_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStoragePublishFileProgress_t_CallResult func);

		// Token: 0x06000A28 RID: 2600
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStoragePublishFileProgress_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A29 RID: 2601
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumerateWorkshopFilesResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumerateWorkshopFilesResult_t_CallResult func);

		// Token: 0x06000A2A RID: 2602
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumerateWorkshopFilesResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A2B RID: 2603
		[DllImport("Steam_api")]
		public static extern ulong CRemoveUGCDependencyResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoveUGCDependencyResult_t_CallResult func);

		// Token: 0x06000A2C RID: 2604
		[DllImport("Steam_api")]
		public static extern ulong CRemoveUGCDependencyResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A2D RID: 2605
		[DllImport("Steam_api")]
		public static extern ulong CGSReputation_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GSReputation_t_CallResult func);

		// Token: 0x06000A2E RID: 2606
		[DllImport("Steam_api")]
		public static extern ulong CGSReputation_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A2F RID: 2607
		[DllImport("Steam_api")]
		public static extern ulong CUserFavoriteItemsListChanged_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_UserFavoriteItemsListChanged_t_CallResult func);

		// Token: 0x06000A30 RID: 2608
		[DllImport("Steam_api")]
		public static extern ulong CUserFavoriteItemsListChanged_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A31 RID: 2609
		[DllImport("Steam_api")]
		public static extern ulong CAddAppDependencyResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_AddAppDependencyResult_t_CallResult func);

		// Token: 0x06000A32 RID: 2610
		[DllImport("Steam_api")]
		public static extern ulong CAddAppDependencyResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A33 RID: 2611
		[DllImport("Steam_api")]
		public static extern ulong CEncryptedAppTicketResponse_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_EncryptedAppTicketResponse_t_CallResult func);

		// Token: 0x06000A34 RID: 2612
		[DllImport("Steam_api")]
		public static extern ulong CEncryptedAppTicketResponse_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A35 RID: 2613
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageSetUserPublishedFileActionResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageSetUserPublishedFileActionResult_t_CallResult func);

		// Token: 0x06000A36 RID: 2614
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageSetUserPublishedFileActionResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A37 RID: 2615
		[DllImport("Steam_api")]
		public static extern ulong CStopPlaytimeTrackingResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_StopPlaytimeTrackingResult_t_CallResult func);

		// Token: 0x06000A38 RID: 2616
		[DllImport("Steam_api")]
		public static extern ulong CStopPlaytimeTrackingResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A39 RID: 2617
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumerateUserPublishedFilesResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumerateUserPublishedFilesResult_t_CallResult func);

		// Token: 0x06000A3A RID: 2618
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageEnumerateUserPublishedFilesResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A3B RID: 2619
		[DllImport("Steam_api")]
		public static extern ulong CFriendsEnumerateFollowingList_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_FriendsEnumerateFollowingList_t_CallResult func);

		// Token: 0x06000A3C RID: 2620
		[DllImport("Steam_api")]
		public static extern ulong CFriendsEnumerateFollowingList_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A3D RID: 2621
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageSubscribePublishedFileResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageSubscribePublishedFileResult_t_CallResult func);

		// Token: 0x06000A3E RID: 2622
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageSubscribePublishedFileResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A3F RID: 2623
		[DllImport("Steam_api")]
		public static extern ulong CGetUserItemVoteResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GetUserItemVoteResult_t_CallResult func);

		// Token: 0x06000A40 RID: 2624
		[DllImport("Steam_api")]
		public static extern ulong CGetUserItemVoteResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A41 RID: 2625
		[DllImport("Steam_api")]
		public static extern ulong CAssociateWithClanResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_AssociateWithClanResult_t_CallResult func);

		// Token: 0x06000A42 RID: 2626
		[DllImport("Steam_api")]
		public static extern ulong CAssociateWithClanResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A43 RID: 2627
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardUGCSet_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardUGCSet_t_CallResult func);

		// Token: 0x06000A44 RID: 2628
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardUGCSet_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A45 RID: 2629
		[DllImport("Steam_api")]
		public static extern ulong CCheckFileSignature_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_CheckFileSignature_t_CallResult func);

		// Token: 0x06000A46 RID: 2630
		[DllImport("Steam_api")]
		public static extern ulong CCheckFileSignature_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A47 RID: 2631
		[DllImport("Steam_api")]
		public static extern ulong CGetAppDependenciesResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_GetAppDependenciesResult_t_CallResult func);

		// Token: 0x06000A48 RID: 2632
		[DllImport("Steam_api")]
		public static extern ulong CGetAppDependenciesResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A49 RID: 2633
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageUnsubscribePublishedFileResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageUnsubscribePublishedFileResult_t_CallResult func);

		// Token: 0x06000A4A RID: 2634
		[DllImport("Steam_api")]
		public static extern ulong CRemoteStorageUnsubscribePublishedFileResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A4B RID: 2635
		[DllImport("Steam_api")]
		public static extern ulong CSetPersonaNameResponse_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SetPersonaNameResponse_t_CallResult func);

		// Token: 0x06000A4C RID: 2636
		[DllImport("Steam_api")]
		public static extern ulong CSetPersonaNameResponse_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A4D RID: 2637
		[DllImport("Steam_api")]
		public static extern ulong CRemoveAppDependencyResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoveAppDependencyResult_t_CallResult func);

		// Token: 0x06000A4E RID: 2638
		[DllImport("Steam_api")]
		public static extern ulong CRemoveAppDependencyResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A4F RID: 2639
		[DllImport("Steam_api")]
		public static extern ulong CUserStatsReceived_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_UserStatsReceived_t_CallResult func);

		// Token: 0x06000A50 RID: 2640
		[DllImport("Steam_api")]
		public static extern ulong CUserStatsReceived_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A51 RID: 2641
		[DllImport("Steam_api")]
		public static extern ulong CSteamInventoryEligiblePromoItemDefIDs_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamInventoryEligiblePromoItemDefIDs_t_CallResult func);

		// Token: 0x06000A52 RID: 2642
		[DllImport("Steam_api")]
		public static extern ulong CSteamInventoryEligiblePromoItemDefIDs_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A53 RID: 2643
		[DllImport("Steam_api")]
		public static extern ulong CJoinClanChatRoomCompletionResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_JoinClanChatRoomCompletionResult_t_CallResult func);

		// Token: 0x06000A54 RID: 2644
		[DllImport("Steam_api")]
		public static extern ulong CJoinClanChatRoomCompletionResult_t_RemoveCallResult(ulong handle);

		// Token: 0x06000A55 RID: 2645
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardFindResult_t_SetCallResult(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardFindResult_t_CallResult func);

		// Token: 0x06000A56 RID: 2646
		[DllImport("Steam_api")]
		public static extern ulong CLeaderboardFindResult_t_RemoveCallResult(ulong handle);

		// Token: 0x02000221 RID: 545
		// (Invoke) Token: 0x0600108E RID: 4238
		public delegate void SteamAPI_UserStatsReceived_t_Callback(UserStatsReceived_t pUserStatsReceived_t);

		// Token: 0x02000222 RID: 546
		// (Invoke) Token: 0x06001092 RID: 4242
		public delegate void SteamAPI_SteamInventoryStartPurchaseResult_t_CallResult(SteamInventoryStartPurchaseResult_t pSteamInventoryStartPurchaseResult_t, bool bIOFailure);

		// Token: 0x02000223 RID: 547
		// (Invoke) Token: 0x06001096 RID: 4246
		public delegate void SteamAPI_RemoteStorageFileReadAsyncComplete_t_CallResult(RemoteStorageFileReadAsyncComplete_t pRemoteStorageFileReadAsyncComplete_t, bool bIOFailure);

		// Token: 0x02000224 RID: 548
		// (Invoke) Token: 0x0600109A RID: 4250
		public delegate void SteamAPI_RemoteStorageGetPublishedItemVoteDetailsResult_t_CallResult(RemoteStorageGetPublishedItemVoteDetailsResult_t pRemoteStorageGetPublishedItemVoteDetailsResult_t, bool bIOFailure);

		// Token: 0x02000225 RID: 549
		// (Invoke) Token: 0x0600109E RID: 4254
		public delegate void SteamAPI_FileDetailsResult_t_CallResult(FileDetailsResult_t pFileDetailsResult_t, bool bIOFailure);

		// Token: 0x02000226 RID: 550
		// (Invoke) Token: 0x060010A2 RID: 4258
		public delegate void SteamAPI_GSStatsStored_t_CallResult(GSStatsStored_t pGSStatsStored_t, bool bIOFailure);

		// Token: 0x02000227 RID: 551
		// (Invoke) Token: 0x060010A6 RID: 4262
		public delegate void SteamAPI_StartPlaytimeTrackingResult_t_CallResult(StartPlaytimeTrackingResult_t pStartPlaytimeTrackingResult_t, bool bIOFailure);

		// Token: 0x02000228 RID: 552
		// (Invoke) Token: 0x060010AA RID: 4266
		public delegate void SteamAPI_FriendsGetFollowerCount_t_CallResult(FriendsGetFollowerCount_t pFriendsGetFollowerCount_t, bool bIOFailure);

		// Token: 0x02000229 RID: 553
		// (Invoke) Token: 0x060010AE RID: 4270
		public delegate void SteamAPI_FriendsIsFollowing_t_CallResult(FriendsIsFollowing_t pFriendsIsFollowing_t, bool bIOFailure);

		// Token: 0x0200022A RID: 554
		// (Invoke) Token: 0x060010B2 RID: 4274
		public delegate void SteamAPI_LobbyMatchList_t_CallResult(LobbyMatchList_t pLobbyMatchList_t, bool bIOFailure);

		// Token: 0x0200022B RID: 555
		// (Invoke) Token: 0x060010B6 RID: 4278
		public delegate void SteamAPI_RemoteStorageUpdatePublishedFileResult_t_CallResult(RemoteStorageUpdatePublishedFileResult_t pRemoteStorageUpdatePublishedFileResult_t, bool bIOFailure);

		// Token: 0x0200022C RID: 556
		// (Invoke) Token: 0x060010BA RID: 4282
		public delegate void SteamAPI_StoreAuthURLResponse_t_CallResult(StoreAuthURLResponse_t pStoreAuthURLResponse_t, bool bIOFailure);

		// Token: 0x0200022D RID: 557
		// (Invoke) Token: 0x060010BE RID: 4286
		public delegate void SteamAPI_LobbyCreated_t_CallResult(LobbyCreated_t pLobbyCreated_t, bool bIOFailure);

		// Token: 0x0200022E RID: 558
		// (Invoke) Token: 0x060010C2 RID: 4290
		public delegate void SteamAPI_RemoteStorageFileWriteAsyncComplete_t_CallResult(RemoteStorageFileWriteAsyncComplete_t pRemoteStorageFileWriteAsyncComplete_t, bool bIOFailure);

		// Token: 0x0200022F RID: 559
		// (Invoke) Token: 0x060010C6 RID: 4294
		public delegate void SteamAPI_RemoteStorageDeletePublishedFileResult_t_CallResult(RemoteStorageDeletePublishedFileResult_t pRemoteStorageDeletePublishedFileResult_t, bool bIOFailure);

		// Token: 0x02000230 RID: 560
		// (Invoke) Token: 0x060010CA RID: 4298
		public delegate void SteamAPI_RemoteStorageGetPublishedFileDetailsResult_t_CallResult(RemoteStorageGetPublishedFileDetailsResult_t pRemoteStorageGetPublishedFileDetailsResult_t, bool bIOFailure);

		// Token: 0x02000231 RID: 561
		// (Invoke) Token: 0x060010CE RID: 4302
		public delegate void SteamAPI_AddUGCDependencyResult_t_CallResult(AddUGCDependencyResult_t pAddUGCDependencyResult_t, bool bIOFailure);

		// Token: 0x02000232 RID: 562
		// (Invoke) Token: 0x060010D2 RID: 4306
		public delegate void SteamAPI_RemoteStorageDownloadUGCResult_t_CallResult(RemoteStorageDownloadUGCResult_t pRemoteStorageDownloadUGCResult_t, bool bIOFailure);

		// Token: 0x02000233 RID: 563
		// (Invoke) Token: 0x060010D6 RID: 4310
		public delegate void SteamAPI_SteamUGCQueryCompleted_t_CallResult(SteamUGCQueryCompleted_t pSteamUGCQueryCompleted_t, bool bIOFailure);

		// Token: 0x02000234 RID: 564
		// (Invoke) Token: 0x060010DA RID: 4314
		public delegate void SteamAPI_RemoteStorageFileShareResult_t_CallResult(RemoteStorageFileShareResult_t pRemoteStorageFileShareResult_t, bool bIOFailure);

		// Token: 0x02000235 RID: 565
		// (Invoke) Token: 0x060010DE RID: 4318
		public delegate void SteamAPI_LobbyEnter_t_CallResult(LobbyEnter_t pLobbyEnter_t, bool bIOFailure);

		// Token: 0x02000236 RID: 566
		// (Invoke) Token: 0x060010E2 RID: 4322
		public delegate void SteamAPI_SubmitItemUpdateResult_t_CallResult(SubmitItemUpdateResult_t pSubmitItemUpdateResult_t, bool bIOFailure);

		// Token: 0x02000237 RID: 567
		// (Invoke) Token: 0x060010E6 RID: 4326
		public delegate void SteamAPI_NumberOfCurrentPlayers_t_CallResult(NumberOfCurrentPlayers_t pNumberOfCurrentPlayers_t, bool bIOFailure);

		// Token: 0x02000238 RID: 568
		// (Invoke) Token: 0x060010EA RID: 4330
		public delegate void SteamAPI_GSStatsReceived_t_CallResult(GSStatsReceived_t pGSStatsReceived_t, bool bIOFailure);

		// Token: 0x02000239 RID: 569
		// (Invoke) Token: 0x060010EE RID: 4334
		public delegate void SteamAPI_HTML_BrowserReady_t_CallResult(HTML_BrowserReady_t pHTML_BrowserReady_t, bool bIOFailure);

		// Token: 0x0200023A RID: 570
		// (Invoke) Token: 0x060010F2 RID: 4338
		public delegate void SteamAPI_LeaderboardScoresDownloaded_t_CallResult(LeaderboardScoresDownloaded_t pLeaderboardScoresDownloaded_t, bool bIOFailure);

		// Token: 0x0200023B RID: 571
		// (Invoke) Token: 0x060010F6 RID: 4342
		public delegate void SteamAPI_RemoteStorageUpdateUserPublishedItemVoteResult_t_CallResult(RemoteStorageUpdateUserPublishedItemVoteResult_t pRemoteStorageUpdateUserPublishedItemVoteResult_t, bool bIOFailure);

		// Token: 0x0200023C RID: 572
		// (Invoke) Token: 0x060010FA RID: 4346
		public delegate void SteamAPI_RemoteStorageEnumerateUserSubscribedFilesResult_t_CallResult(RemoteStorageEnumerateUserSubscribedFilesResult_t pRemoteStorageEnumerateUserSubscribedFilesResult_t, bool bIOFailure);

		// Token: 0x0200023D RID: 573
		// (Invoke) Token: 0x060010FE RID: 4350
		public delegate void SteamAPI_CreateItemResult_t_CallResult(CreateItemResult_t pCreateItemResult_t, bool bIOFailure);

		// Token: 0x0200023E RID: 574
		// (Invoke) Token: 0x06001102 RID: 4354
		public delegate void SteamAPI_DeleteItemResult_t_CallResult(DeleteItemResult_t pDeleteItemResult_t, bool bIOFailure);

		// Token: 0x0200023F RID: 575
		// (Invoke) Token: 0x06001106 RID: 4358
		public delegate void SteamAPI_SetUserItemVoteResult_t_CallResult(SetUserItemVoteResult_t pSetUserItemVoteResult_t, bool bIOFailure);

		// Token: 0x02000240 RID: 576
		// (Invoke) Token: 0x0600110A RID: 4362
		public delegate void SteamAPI_SteamInventoryRequestPricesResult_t_CallResult(SteamInventoryRequestPricesResult_t pSteamInventoryRequestPricesResult_t, bool bIOFailure);

		// Token: 0x02000241 RID: 577
		// (Invoke) Token: 0x0600110E RID: 4366
		public delegate void SteamAPI_ComputeNewPlayerCompatibilityResult_t_CallResult(ComputeNewPlayerCompatibilityResult_t pComputeNewPlayerCompatibilityResult_t, bool bIOFailure);

		// Token: 0x02000242 RID: 578
		// (Invoke) Token: 0x06001112 RID: 4370
		public delegate void SteamAPI_LeaderboardScoreUploaded_t_CallResult(LeaderboardScoreUploaded_t pLeaderboardScoreUploaded_t, bool bIOFailure);

		// Token: 0x02000243 RID: 579
		// (Invoke) Token: 0x06001116 RID: 4374
		public delegate void SteamAPI_GlobalAchievementPercentagesReady_t_CallResult(GlobalAchievementPercentagesReady_t pGlobalAchievementPercentagesReady_t, bool bIOFailure);

		// Token: 0x02000244 RID: 580
		// (Invoke) Token: 0x0600111A RID: 4378
		public delegate void SteamAPI_GlobalStatsReceived_t_CallResult(GlobalStatsReceived_t pGlobalStatsReceived_t, bool bIOFailure);

		// Token: 0x02000245 RID: 581
		// (Invoke) Token: 0x0600111E RID: 4382
		public delegate void SteamAPI_RemoteStorageEnumeratePublishedFilesByUserActionResult_t_CallResult(RemoteStorageEnumeratePublishedFilesByUserActionResult_t pRemoteStorageEnumeratePublishedFilesByUserActionResult_t, bool bIOFailure);

		// Token: 0x02000246 RID: 582
		// (Invoke) Token: 0x06001122 RID: 4386
		public delegate void SteamAPI_ClanOfficerListResponse_t_CallResult(ClanOfficerListResponse_t pClanOfficerListResponse_t, bool bIOFailure);

		// Token: 0x02000247 RID: 583
		// (Invoke) Token: 0x06001126 RID: 4390
		public delegate void SteamAPI_RemoteStoragePublishFileProgress_t_CallResult(RemoteStoragePublishFileProgress_t pRemoteStoragePublishFileProgress_t, bool bIOFailure);

		// Token: 0x02000248 RID: 584
		// (Invoke) Token: 0x0600112A RID: 4394
		public delegate void SteamAPI_RemoteStorageEnumerateWorkshopFilesResult_t_CallResult(RemoteStorageEnumerateWorkshopFilesResult_t pRemoteStorageEnumerateWorkshopFilesResult_t, bool bIOFailure);

		// Token: 0x02000249 RID: 585
		// (Invoke) Token: 0x0600112E RID: 4398
		public delegate void SteamAPI_RemoveUGCDependencyResult_t_CallResult(RemoveUGCDependencyResult_t pRemoveUGCDependencyResult_t, bool bIOFailure);

		// Token: 0x0200024A RID: 586
		// (Invoke) Token: 0x06001132 RID: 4402
		public delegate void SteamAPI_GSReputation_t_CallResult(GSReputation_t pGSReputation_t, bool bIOFailure);

		// Token: 0x0200024B RID: 587
		// (Invoke) Token: 0x06001136 RID: 4406
		public delegate void SteamAPI_UserFavoriteItemsListChanged_t_CallResult(UserFavoriteItemsListChanged_t pUserFavoriteItemsListChanged_t, bool bIOFailure);

		// Token: 0x0200024C RID: 588
		// (Invoke) Token: 0x0600113A RID: 4410
		public delegate void SteamAPI_AddAppDependencyResult_t_CallResult(AddAppDependencyResult_t pAddAppDependencyResult_t, bool bIOFailure);

		// Token: 0x0200024D RID: 589
		// (Invoke) Token: 0x0600113E RID: 4414
		public delegate void SteamAPI_EncryptedAppTicketResponse_t_CallResult(EncryptedAppTicketResponse_t pEncryptedAppTicketResponse_t, bool bIOFailure);

		// Token: 0x0200024E RID: 590
		// (Invoke) Token: 0x06001142 RID: 4418
		public delegate void SteamAPI_RemoteStorageSetUserPublishedFileActionResult_t_CallResult(RemoteStorageSetUserPublishedFileActionResult_t pRemoteStorageSetUserPublishedFileActionResult_t, bool bIOFailure);

		// Token: 0x0200024F RID: 591
		// (Invoke) Token: 0x06001146 RID: 4422
		public delegate void SteamAPI_StopPlaytimeTrackingResult_t_CallResult(StopPlaytimeTrackingResult_t pStopPlaytimeTrackingResult_t, bool bIOFailure);

		// Token: 0x02000250 RID: 592
		// (Invoke) Token: 0x0600114A RID: 4426
		public delegate void SteamAPI_RemoteStorageEnumerateUserPublishedFilesResult_t_CallResult(RemoteStorageEnumerateUserPublishedFilesResult_t pRemoteStorageEnumerateUserPublishedFilesResult_t, bool bIOFailure);

		// Token: 0x02000251 RID: 593
		// (Invoke) Token: 0x0600114E RID: 4430
		public delegate void SteamAPI_FriendsEnumerateFollowingList_t_CallResult(FriendsEnumerateFollowingList_t pFriendsEnumerateFollowingList_t, bool bIOFailure);

		// Token: 0x02000252 RID: 594
		// (Invoke) Token: 0x06001152 RID: 4434
		public delegate void SteamAPI_RemoteStorageSubscribePublishedFileResult_t_CallResult(RemoteStorageSubscribePublishedFileResult_t pRemoteStorageSubscribePublishedFileResult_t, bool bIOFailure);

		// Token: 0x02000253 RID: 595
		// (Invoke) Token: 0x06001156 RID: 4438
		public delegate void SteamAPI_GetUserItemVoteResult_t_CallResult(GetUserItemVoteResult_t pGetUserItemVoteResult_t, bool bIOFailure);

		// Token: 0x02000254 RID: 596
		// (Invoke) Token: 0x0600115A RID: 4442
		public delegate void SteamAPI_AssociateWithClanResult_t_CallResult(AssociateWithClanResult_t pAssociateWithClanResult_t, bool bIOFailure);

		// Token: 0x02000255 RID: 597
		// (Invoke) Token: 0x0600115E RID: 4446
		public delegate void SteamAPI_LeaderboardUGCSet_t_CallResult(LeaderboardUGCSet_t pLeaderboardUGCSet_t, bool bIOFailure);

		// Token: 0x02000256 RID: 598
		// (Invoke) Token: 0x06001162 RID: 4450
		public delegate void SteamAPI_CheckFileSignature_t_CallResult(CheckFileSignature_t pCheckFileSignature_t, bool bIOFailure);

		// Token: 0x02000257 RID: 599
		// (Invoke) Token: 0x06001166 RID: 4454
		public delegate void SteamAPI_GetAppDependenciesResult_t_CallResult(GetAppDependenciesResult_t pGetAppDependenciesResult_t, bool bIOFailure);

		// Token: 0x02000258 RID: 600
		// (Invoke) Token: 0x0600116A RID: 4458
		public delegate void SteamAPI_RemoteStorageUnsubscribePublishedFileResult_t_CallResult(RemoteStorageUnsubscribePublishedFileResult_t pRemoteStorageUnsubscribePublishedFileResult_t, bool bIOFailure);

		// Token: 0x02000259 RID: 601
		// (Invoke) Token: 0x0600116E RID: 4462
		public delegate void SteamAPI_SetPersonaNameResponse_t_CallResult(SetPersonaNameResponse_t pSetPersonaNameResponse_t, bool bIOFailure);

		// Token: 0x0200025A RID: 602
		// (Invoke) Token: 0x06001172 RID: 4466
		public delegate void SteamAPI_RemoveAppDependencyResult_t_CallResult(RemoveAppDependencyResult_t pRemoveAppDependencyResult_t, bool bIOFailure);

		// Token: 0x0200025B RID: 603
		// (Invoke) Token: 0x06001176 RID: 4470
		public delegate void SteamAPI_UserStatsReceived_t_CallResult(UserStatsReceived_t pUserStatsReceived_t, bool bIOFailure);

		// Token: 0x0200025C RID: 604
		// (Invoke) Token: 0x0600117A RID: 4474
		public delegate void SteamAPI_SteamInventoryEligiblePromoItemDefIDs_t_CallResult(SteamInventoryEligiblePromoItemDefIDs_t pSteamInventoryEligiblePromoItemDefIDs_t, bool bIOFailure);

		// Token: 0x0200025D RID: 605
		// (Invoke) Token: 0x0600117E RID: 4478
		public delegate void SteamAPI_JoinClanChatRoomCompletionResult_t_CallResult(JoinClanChatRoomCompletionResult_t pJoinClanChatRoomCompletionResult_t, bool bIOFailure);

		// Token: 0x0200025E RID: 606
		// (Invoke) Token: 0x06001182 RID: 4482
		public delegate void SteamAPI_LeaderboardFindResult_t_CallResult(LeaderboardFindResult_t pLeaderboardFindResult_t, bool bIOFailure);
	}
}
