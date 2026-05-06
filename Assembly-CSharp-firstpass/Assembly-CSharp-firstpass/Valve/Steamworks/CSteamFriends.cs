using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000031 RID: 49
	public class CSteamFriends : ISteamFriends
	{
		// Token: 0x06000358 RID: 856 RVA: 0x00002FDF File Offset: 0x000011DF
		public CSteamFriends(IntPtr SteamFriends)
		{
			this.m_pSteamFriends = SteamFriends;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00002FEE File Offset: 0x000011EE
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamFriends;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00002FF6 File Offset: 0x000011F6
		private void CheckIfUsable()
		{
			if (this.m_pSteamFriends == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00003015 File Offset: 0x00001215
		public override string GetPersonaName()
		{
			this.CheckIfUsable();
			return SGInteropHelpers.IntPtrToUTF8String(NativeEntrypoints.SteamAPI_ISteamFriends_GetPersonaName(this.m_pSteamFriends));
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000302D File Offset: 0x0000122D
		public override ulong SetPersonaName(string pchPersonaName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_SetPersonaName(this.m_pSteamFriends, pchPersonaName);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00003041 File Offset: 0x00001241
		public override uint GetPersonaState()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetPersonaState(this.m_pSteamFriends);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00003054 File Offset: 0x00001254
		public override int GetFriendCount(int iFriendFlags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendCount(this.m_pSteamFriends, iFriendFlags);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00003068 File Offset: 0x00001268
		public override ulong GetFriendByIndex(int iFriend, int iFriendFlags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendByIndex(this.m_pSteamFriends, iFriend, iFriendFlags);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000307D File Offset: 0x0000127D
		public override uint GetFriendRelationship(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendRelationship(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00003091 File Offset: 0x00001291
		public override uint GetFriendPersonaState(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendPersonaState(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000030A5 File Offset: 0x000012A5
		public override string GetFriendPersonaName(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendPersonaName(this.m_pSteamFriends, steamIDFriend));
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000030BE File Offset: 0x000012BE
		public override bool GetFriendGamePlayed(ulong steamIDFriend, out FriendGameInfo_t pFriendGameInfo)
		{
			this.CheckIfUsable();
			pFriendGameInfo = default(FriendGameInfo_t);
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendGamePlayed(this.m_pSteamFriends, steamIDFriend, ref pFriendGameInfo);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000030DA File Offset: 0x000012DA
		public override string GetFriendPersonaNameHistory(ulong steamIDFriend, int iPersonaName)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendPersonaNameHistory(this.m_pSteamFriends, steamIDFriend, iPersonaName));
		}

		// Token: 0x06000365 RID: 869 RVA: 0x000030F4 File Offset: 0x000012F4
		public override int GetFriendSteamLevel(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendSteamLevel(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00003108 File Offset: 0x00001308
		public override string GetPlayerNickname(ulong steamIDPlayer)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetPlayerNickname(this.m_pSteamFriends, steamIDPlayer));
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00003121 File Offset: 0x00001321
		public override int GetFriendsGroupCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendsGroupCount(this.m_pSteamFriends);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00003134 File Offset: 0x00001334
		public override char GetFriendsGroupIDByIndex(int iFG)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendsGroupIDByIndex(this.m_pSteamFriends, iFG);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00003148 File Offset: 0x00001348
		public override string GetFriendsGroupName(char friendsGroupID)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendsGroupName(this.m_pSteamFriends, friendsGroupID));
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00003161 File Offset: 0x00001361
		public override int GetFriendsGroupMembersCount(char friendsGroupID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendsGroupMembersCount(this.m_pSteamFriends, friendsGroupID);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00003178 File Offset: 0x00001378
		public override void GetFriendsGroupMembersList(char friendsGroupID, out CSteamID[] pOutSteamIDMembers)
		{
			this.CheckIfUsable();
			int friendsGroupMembersCount = this.GetFriendsGroupMembersCount(friendsGroupID);
			pOutSteamIDMembers = new CSteamID[friendsGroupMembersCount];
			NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendsGroupMembersList(this.m_pSteamFriends, friendsGroupID, pOutSteamIDMembers, friendsGroupMembersCount);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x000031AA File Offset: 0x000013AA
		public override bool HasFriend(ulong steamIDFriend, int iFriendFlags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_HasFriend(this.m_pSteamFriends, steamIDFriend, iFriendFlags);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000031BF File Offset: 0x000013BF
		public override int GetClanCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanCount(this.m_pSteamFriends);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000031D2 File Offset: 0x000013D2
		public override ulong GetClanByIndex(int iClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanByIndex(this.m_pSteamFriends, iClan);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000031E6 File Offset: 0x000013E6
		public override string GetClanName(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetClanName(this.m_pSteamFriends, steamIDClan));
		}

		// Token: 0x06000370 RID: 880 RVA: 0x000031FF File Offset: 0x000013FF
		public override string GetClanTag(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetClanTag(this.m_pSteamFriends, steamIDClan));
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00003218 File Offset: 0x00001418
		public override bool GetClanActivityCounts(ulong steamIDClan, ref int pnOnline, ref int pnInGame, ref int pnChatting)
		{
			this.CheckIfUsable();
			pnOnline = 0;
			pnInGame = 0;
			pnChatting = 0;
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanActivityCounts(this.m_pSteamFriends, steamIDClan, ref pnOnline, ref pnInGame, ref pnChatting);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000323A File Offset: 0x0000143A
		public override ulong DownloadClanActivityCounts(CSteamID[] psteamIDClans)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_DownloadClanActivityCounts(this.m_pSteamFriends, psteamIDClans, psteamIDClans.Length);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00003251 File Offset: 0x00001451
		public override int GetFriendCountFromSource(ulong steamIDSource)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendCountFromSource(this.m_pSteamFriends, steamIDSource);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00003265 File Offset: 0x00001465
		public override ulong GetFriendFromSourceByIndex(ulong steamIDSource, int iFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendFromSourceByIndex(this.m_pSteamFriends, steamIDSource, iFriend);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000327A File Offset: 0x0000147A
		public override bool IsUserInSource(ulong steamIDUser, ulong steamIDSource)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_IsUserInSource(this.m_pSteamFriends, steamIDUser, steamIDSource);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000328F File Offset: 0x0000148F
		public override void SetInGameVoiceSpeaking(ulong steamIDUser, bool bSpeaking)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_SetInGameVoiceSpeaking(this.m_pSteamFriends, steamIDUser, bSpeaking);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000032A4 File Offset: 0x000014A4
		public override void ActivateGameOverlay(string pchDialog)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_ActivateGameOverlay(this.m_pSteamFriends, pchDialog);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000032B8 File Offset: 0x000014B8
		public override void ActivateGameOverlayToUser(string pchDialog, ulong steamID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_ActivateGameOverlayToUser(this.m_pSteamFriends, pchDialog, steamID);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000032CD File Offset: 0x000014CD
		public override void ActivateGameOverlayToWebPage(string pchURL)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_ActivateGameOverlayToWebPage(this.m_pSteamFriends, pchURL);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000032E1 File Offset: 0x000014E1
		public override void ActivateGameOverlayToStore(uint nAppID, char eFlag)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_ActivateGameOverlayToStore(this.m_pSteamFriends, nAppID, eFlag);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000032F6 File Offset: 0x000014F6
		public override void SetPlayedWith(ulong steamIDUserPlayedWith)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_SetPlayedWith(this.m_pSteamFriends, steamIDUserPlayedWith);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000330A File Offset: 0x0000150A
		public override void ActivateGameOverlayInviteDialog(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialog(this.m_pSteamFriends, steamIDLobby);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000331E File Offset: 0x0000151E
		public override int GetSmallFriendAvatar(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetSmallFriendAvatar(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00003332 File Offset: 0x00001532
		public override int GetMediumFriendAvatar(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetMediumFriendAvatar(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00003346 File Offset: 0x00001546
		public override int GetLargeFriendAvatar(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetLargeFriendAvatar(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000335A File Offset: 0x0000155A
		public override bool RequestUserInformation(ulong steamIDUser, bool bRequireNameOnly)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_RequestUserInformation(this.m_pSteamFriends, steamIDUser, bRequireNameOnly);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000336F File Offset: 0x0000156F
		public override ulong RequestClanOfficerList(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_RequestClanOfficerList(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00003383 File Offset: 0x00001583
		public override ulong GetClanOwner(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanOwner(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00003397 File Offset: 0x00001597
		public override int GetClanOfficerCount(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanOfficerCount(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000033AB File Offset: 0x000015AB
		public override ulong GetClanOfficerByIndex(ulong steamIDClan, int iOfficer)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanOfficerByIndex(this.m_pSteamFriends, steamIDClan, iOfficer);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000033C0 File Offset: 0x000015C0
		public override uint GetUserRestrictions()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetUserRestrictions(this.m_pSteamFriends);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000033D3 File Offset: 0x000015D3
		public override bool SetRichPresence(string pchKey, string pchValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_SetRichPresence(this.m_pSteamFriends, pchKey, pchValue);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000033E8 File Offset: 0x000015E8
		public override void ClearRichPresence()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_ClearRichPresence(this.m_pSteamFriends);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000033FB File Offset: 0x000015FB
		public override string GetFriendRichPresence(ulong steamIDFriend, string pchKey)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendRichPresence(this.m_pSteamFriends, steamIDFriend, pchKey));
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00003415 File Offset: 0x00001615
		public override int GetFriendRichPresenceKeyCount(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendRichPresenceKeyCount(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00003429 File Offset: 0x00001629
		public override string GetFriendRichPresenceKeyByIndex(ulong steamIDFriend, int iKey)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendRichPresenceKeyByIndex(this.m_pSteamFriends, steamIDFriend, iKey));
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00003443 File Offset: 0x00001643
		public override void RequestFriendRichPresence(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamFriends_RequestFriendRichPresence(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00003457 File Offset: 0x00001657
		public override bool InviteUserToGame(ulong steamIDFriend, string pchConnectString)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_InviteUserToGame(this.m_pSteamFriends, steamIDFriend, pchConnectString);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000346C File Offset: 0x0000166C
		public override int GetCoplayFriendCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetCoplayFriendCount(this.m_pSteamFriends);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000347F File Offset: 0x0000167F
		public override ulong GetCoplayFriend(int iCoplayFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetCoplayFriend(this.m_pSteamFriends, iCoplayFriend);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00003493 File Offset: 0x00001693
		public override int GetFriendCoplayTime(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendCoplayTime(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000034A7 File Offset: 0x000016A7
		public override uint GetFriendCoplayGame(ulong steamIDFriend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendCoplayGame(this.m_pSteamFriends, steamIDFriend);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000034BB File Offset: 0x000016BB
		public override ulong JoinClanChatRoom(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_JoinClanChatRoom(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000034CF File Offset: 0x000016CF
		public override bool LeaveClanChatRoom(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_LeaveClanChatRoom(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000034E3 File Offset: 0x000016E3
		public override int GetClanChatMemberCount(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanChatMemberCount(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000034F7 File Offset: 0x000016F7
		public override ulong GetChatMemberByIndex(ulong steamIDClan, int iUser)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetChatMemberByIndex(this.m_pSteamFriends, steamIDClan, iUser);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000350C File Offset: 0x0000170C
		public override bool SendClanChatMessage(ulong steamIDClanChat, string pchText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_SendClanChatMessage(this.m_pSteamFriends, steamIDClanChat, pchText);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00003521 File Offset: 0x00001721
		public override int GetClanChatMessage(ulong steamIDClanChat, int iMessage, IntPtr prgchText, int cchTextMax, ref uint peChatEntryType, out CSteamID psteamidChatter)
		{
			this.CheckIfUsable();
			peChatEntryType = 0U;
			psteamidChatter = default(CSteamID);
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetClanChatMessage(this.m_pSteamFriends, steamIDClanChat, iMessage, prgchText, cchTextMax, ref peChatEntryType, ref psteamidChatter);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00003549 File Offset: 0x00001749
		public override bool IsClanChatAdmin(ulong steamIDClanChat, ulong steamIDUser)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_IsClanChatAdmin(this.m_pSteamFriends, steamIDClanChat, steamIDUser);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000355E File Offset: 0x0000175E
		public override bool IsClanChatWindowOpenInSteam(ulong steamIDClanChat)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_IsClanChatWindowOpenInSteam(this.m_pSteamFriends, steamIDClanChat);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00003572 File Offset: 0x00001772
		public override bool OpenClanChatWindowInSteam(ulong steamIDClanChat)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_OpenClanChatWindowInSteam(this.m_pSteamFriends, steamIDClanChat);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00003586 File Offset: 0x00001786
		public override bool CloseClanChatWindowInSteam(ulong steamIDClanChat)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_CloseClanChatWindowInSteam(this.m_pSteamFriends, steamIDClanChat);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000359A File Offset: 0x0000179A
		public override bool SetListenForFriendsMessages(bool bInterceptEnabled)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_SetListenForFriendsMessages(this.m_pSteamFriends, bInterceptEnabled);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000035AE File Offset: 0x000017AE
		public override bool ReplyToFriendMessage(ulong steamIDFriend, string pchMsgToSend)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_ReplyToFriendMessage(this.m_pSteamFriends, steamIDFriend, pchMsgToSend);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000035C3 File Offset: 0x000017C3
		public override int GetFriendMessage(ulong steamIDFriend, int iMessageID, IntPtr pvData, int cubData, ref uint peChatEntryType)
		{
			this.CheckIfUsable();
			peChatEntryType = 0U;
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFriendMessage(this.m_pSteamFriends, steamIDFriend, iMessageID, pvData, cubData, ref peChatEntryType);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000035E1 File Offset: 0x000017E1
		public override ulong GetFollowerCount(ulong steamID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_GetFollowerCount(this.m_pSteamFriends, steamID);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000035F5 File Offset: 0x000017F5
		public override ulong IsFollowing(ulong steamID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_IsFollowing(this.m_pSteamFriends, steamID);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00003609 File Offset: 0x00001809
		public override ulong EnumerateFollowingList(uint unStartIndex)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_EnumerateFollowingList(this.m_pSteamFriends, unStartIndex);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000361D File Offset: 0x0000181D
		public override bool IsClanPublic(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_IsClanPublic(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00003631 File Offset: 0x00001831
		public override bool IsClanOfficialGameGroup(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamFriends_IsClanOfficialGameGroup(this.m_pSteamFriends, steamIDClan);
		}

		// Token: 0x0400002E RID: 46
		private IntPtr m_pSteamFriends;
	}
}
