using System;

namespace Valve.Steamworks
{
	// Token: 0x02000016 RID: 22
	public abstract class ISteamFriends
	{
		// Token: 0x06000068 RID: 104
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000069 RID: 105
		public abstract string GetPersonaName();

		// Token: 0x0600006A RID: 106
		public abstract ulong SetPersonaName(string pchPersonaName);

		// Token: 0x0600006B RID: 107
		public abstract uint GetPersonaState();

		// Token: 0x0600006C RID: 108
		public abstract int GetFriendCount(int iFriendFlags);

		// Token: 0x0600006D RID: 109
		public abstract ulong GetFriendByIndex(int iFriend, int iFriendFlags);

		// Token: 0x0600006E RID: 110
		public abstract uint GetFriendRelationship(ulong steamIDFriend);

		// Token: 0x0600006F RID: 111
		public abstract uint GetFriendPersonaState(ulong steamIDFriend);

		// Token: 0x06000070 RID: 112
		public abstract string GetFriendPersonaName(ulong steamIDFriend);

		// Token: 0x06000071 RID: 113
		public abstract bool GetFriendGamePlayed(ulong steamIDFriend, out FriendGameInfo_t pFriendGameInfo);

		// Token: 0x06000072 RID: 114
		public abstract string GetFriendPersonaNameHistory(ulong steamIDFriend, int iPersonaName);

		// Token: 0x06000073 RID: 115
		public abstract int GetFriendSteamLevel(ulong steamIDFriend);

		// Token: 0x06000074 RID: 116
		public abstract string GetPlayerNickname(ulong steamIDPlayer);

		// Token: 0x06000075 RID: 117
		public abstract int GetFriendsGroupCount();

		// Token: 0x06000076 RID: 118
		public abstract char GetFriendsGroupIDByIndex(int iFG);

		// Token: 0x06000077 RID: 119
		public abstract string GetFriendsGroupName(char friendsGroupID);

		// Token: 0x06000078 RID: 120
		public abstract int GetFriendsGroupMembersCount(char friendsGroupID);

		// Token: 0x06000079 RID: 121
		public abstract void GetFriendsGroupMembersList(char friendsGroupID, out CSteamID[] pOutSteamIDMembers);

		// Token: 0x0600007A RID: 122
		public abstract bool HasFriend(ulong steamIDFriend, int iFriendFlags);

		// Token: 0x0600007B RID: 123
		public abstract int GetClanCount();

		// Token: 0x0600007C RID: 124
		public abstract ulong GetClanByIndex(int iClan);

		// Token: 0x0600007D RID: 125
		public abstract string GetClanName(ulong steamIDClan);

		// Token: 0x0600007E RID: 126
		public abstract string GetClanTag(ulong steamIDClan);

		// Token: 0x0600007F RID: 127
		public abstract bool GetClanActivityCounts(ulong steamIDClan, ref int pnOnline, ref int pnInGame, ref int pnChatting);

		// Token: 0x06000080 RID: 128
		public abstract ulong DownloadClanActivityCounts(CSteamID[] psteamIDClans);

		// Token: 0x06000081 RID: 129
		public abstract int GetFriendCountFromSource(ulong steamIDSource);

		// Token: 0x06000082 RID: 130
		public abstract ulong GetFriendFromSourceByIndex(ulong steamIDSource, int iFriend);

		// Token: 0x06000083 RID: 131
		public abstract bool IsUserInSource(ulong steamIDUser, ulong steamIDSource);

		// Token: 0x06000084 RID: 132
		public abstract void SetInGameVoiceSpeaking(ulong steamIDUser, bool bSpeaking);

		// Token: 0x06000085 RID: 133
		public abstract void ActivateGameOverlay(string pchDialog);

		// Token: 0x06000086 RID: 134
		public abstract void ActivateGameOverlayToUser(string pchDialog, ulong steamID);

		// Token: 0x06000087 RID: 135
		public abstract void ActivateGameOverlayToWebPage(string pchURL);

		// Token: 0x06000088 RID: 136
		public abstract void ActivateGameOverlayToStore(uint nAppID, char eFlag);

		// Token: 0x06000089 RID: 137
		public abstract void SetPlayedWith(ulong steamIDUserPlayedWith);

		// Token: 0x0600008A RID: 138
		public abstract void ActivateGameOverlayInviteDialog(ulong steamIDLobby);

		// Token: 0x0600008B RID: 139
		public abstract int GetSmallFriendAvatar(ulong steamIDFriend);

		// Token: 0x0600008C RID: 140
		public abstract int GetMediumFriendAvatar(ulong steamIDFriend);

		// Token: 0x0600008D RID: 141
		public abstract int GetLargeFriendAvatar(ulong steamIDFriend);

		// Token: 0x0600008E RID: 142
		public abstract bool RequestUserInformation(ulong steamIDUser, bool bRequireNameOnly);

		// Token: 0x0600008F RID: 143
		public abstract ulong RequestClanOfficerList(ulong steamIDClan);

		// Token: 0x06000090 RID: 144
		public abstract ulong GetClanOwner(ulong steamIDClan);

		// Token: 0x06000091 RID: 145
		public abstract int GetClanOfficerCount(ulong steamIDClan);

		// Token: 0x06000092 RID: 146
		public abstract ulong GetClanOfficerByIndex(ulong steamIDClan, int iOfficer);

		// Token: 0x06000093 RID: 147
		public abstract uint GetUserRestrictions();

		// Token: 0x06000094 RID: 148
		public abstract bool SetRichPresence(string pchKey, string pchValue);

		// Token: 0x06000095 RID: 149
		public abstract void ClearRichPresence();

		// Token: 0x06000096 RID: 150
		public abstract string GetFriendRichPresence(ulong steamIDFriend, string pchKey);

		// Token: 0x06000097 RID: 151
		public abstract int GetFriendRichPresenceKeyCount(ulong steamIDFriend);

		// Token: 0x06000098 RID: 152
		public abstract string GetFriendRichPresenceKeyByIndex(ulong steamIDFriend, int iKey);

		// Token: 0x06000099 RID: 153
		public abstract void RequestFriendRichPresence(ulong steamIDFriend);

		// Token: 0x0600009A RID: 154
		public abstract bool InviteUserToGame(ulong steamIDFriend, string pchConnectString);

		// Token: 0x0600009B RID: 155
		public abstract int GetCoplayFriendCount();

		// Token: 0x0600009C RID: 156
		public abstract ulong GetCoplayFriend(int iCoplayFriend);

		// Token: 0x0600009D RID: 157
		public abstract int GetFriendCoplayTime(ulong steamIDFriend);

		// Token: 0x0600009E RID: 158
		public abstract uint GetFriendCoplayGame(ulong steamIDFriend);

		// Token: 0x0600009F RID: 159
		public abstract ulong JoinClanChatRoom(ulong steamIDClan);

		// Token: 0x060000A0 RID: 160
		public abstract bool LeaveClanChatRoom(ulong steamIDClan);

		// Token: 0x060000A1 RID: 161
		public abstract int GetClanChatMemberCount(ulong steamIDClan);

		// Token: 0x060000A2 RID: 162
		public abstract ulong GetChatMemberByIndex(ulong steamIDClan, int iUser);

		// Token: 0x060000A3 RID: 163
		public abstract bool SendClanChatMessage(ulong steamIDClanChat, string pchText);

		// Token: 0x060000A4 RID: 164
		public abstract int GetClanChatMessage(ulong steamIDClanChat, int iMessage, IntPtr prgchText, int cchTextMax, ref uint peChatEntryType, out CSteamID psteamidChatter);

		// Token: 0x060000A5 RID: 165
		public abstract bool IsClanChatAdmin(ulong steamIDClanChat, ulong steamIDUser);

		// Token: 0x060000A6 RID: 166
		public abstract bool IsClanChatWindowOpenInSteam(ulong steamIDClanChat);

		// Token: 0x060000A7 RID: 167
		public abstract bool OpenClanChatWindowInSteam(ulong steamIDClanChat);

		// Token: 0x060000A8 RID: 168
		public abstract bool CloseClanChatWindowInSteam(ulong steamIDClanChat);

		// Token: 0x060000A9 RID: 169
		public abstract bool SetListenForFriendsMessages(bool bInterceptEnabled);

		// Token: 0x060000AA RID: 170
		public abstract bool ReplyToFriendMessage(ulong steamIDFriend, string pchMsgToSend);

		// Token: 0x060000AB RID: 171
		public abstract int GetFriendMessage(ulong steamIDFriend, int iMessageID, IntPtr pvData, int cubData, ref uint peChatEntryType);

		// Token: 0x060000AC RID: 172
		public abstract ulong GetFollowerCount(ulong steamID);

		// Token: 0x060000AD RID: 173
		public abstract ulong IsFollowing(ulong steamID);

		// Token: 0x060000AE RID: 174
		public abstract ulong EnumerateFollowingList(uint unStartIndex);

		// Token: 0x060000AF RID: 175
		public abstract bool IsClanPublic(ulong steamIDClan);

		// Token: 0x060000B0 RID: 176
		public abstract bool IsClanOfficialGameGroup(ulong steamIDClan);
	}
}
