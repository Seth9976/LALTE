using System;

namespace Valve.Steamworks
{
	// Token: 0x02000018 RID: 24
	public abstract class ISteamMatchmaking
	{
		// Token: 0x060000D1 RID: 209
		public abstract IntPtr GetIntPtr();

		// Token: 0x060000D2 RID: 210
		public abstract int GetFavoriteGameCount();

		// Token: 0x060000D3 RID: 211
		public abstract bool GetFavoriteGame(int iGame, ref uint pnAppID, ref uint pnIP, ref char pnConnPort, ref char pnQueryPort, ref uint punFlags, ref uint pRTime32LastPlayedOnServer);

		// Token: 0x060000D4 RID: 212
		public abstract int AddFavoriteGame(uint nAppID, uint nIP, char nConnPort, char nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer);

		// Token: 0x060000D5 RID: 213
		public abstract bool RemoveFavoriteGame(uint nAppID, uint nIP, char nConnPort, char nQueryPort, uint unFlags);

		// Token: 0x060000D6 RID: 214
		public abstract ulong RequestLobbyList();

		// Token: 0x060000D7 RID: 215
		public abstract void AddRequestLobbyListStringFilter(string pchKeyToMatch, string pchValueToMatch, uint eComparisonType);

		// Token: 0x060000D8 RID: 216
		public abstract void AddRequestLobbyListNumericalFilter(string pchKeyToMatch, int nValueToMatch, uint eComparisonType);

		// Token: 0x060000D9 RID: 217
		public abstract void AddRequestLobbyListNearValueFilter(string pchKeyToMatch, int nValueToBeCloseTo);

		// Token: 0x060000DA RID: 218
		public abstract void AddRequestLobbyListFilterSlotsAvailable(int nSlotsAvailable);

		// Token: 0x060000DB RID: 219
		public abstract void AddRequestLobbyListDistanceFilter(uint eLobbyDistanceFilter);

		// Token: 0x060000DC RID: 220
		public abstract void AddRequestLobbyListResultCountFilter(int cMaxResults);

		// Token: 0x060000DD RID: 221
		public abstract void AddRequestLobbyListCompatibleMembersFilter(ulong steamIDLobby);

		// Token: 0x060000DE RID: 222
		public abstract ulong GetLobbyByIndex(int iLobby);

		// Token: 0x060000DF RID: 223
		public abstract ulong CreateLobby(uint eLobbyType, int cMaxMembers);

		// Token: 0x060000E0 RID: 224
		public abstract ulong JoinLobby(ulong steamIDLobby);

		// Token: 0x060000E1 RID: 225
		public abstract void LeaveLobby(ulong steamIDLobby);

		// Token: 0x060000E2 RID: 226
		public abstract bool InviteUserToLobby(ulong steamIDLobby, ulong steamIDInvitee);

		// Token: 0x060000E3 RID: 227
		public abstract int GetNumLobbyMembers(ulong steamIDLobby);

		// Token: 0x060000E4 RID: 228
		public abstract ulong GetLobbyMemberByIndex(ulong steamIDLobby, int iMember);

		// Token: 0x060000E5 RID: 229
		public abstract string GetLobbyData(ulong steamIDLobby, string pchKey);

		// Token: 0x060000E6 RID: 230
		public abstract bool SetLobbyData(ulong steamIDLobby, string pchKey, string pchValue);

		// Token: 0x060000E7 RID: 231
		public abstract int GetLobbyDataCount(ulong steamIDLobby);

		// Token: 0x060000E8 RID: 232
		public abstract bool GetLobbyDataByIndex(ulong steamIDLobby, int iLobbyData, string pchKey, int cchKeyBufferSize, string pchValue, int cchValueBufferSize);

		// Token: 0x060000E9 RID: 233
		public abstract bool DeleteLobbyData(ulong steamIDLobby, string pchKey);

		// Token: 0x060000EA RID: 234
		public abstract string GetLobbyMemberData(ulong steamIDLobby, ulong steamIDUser, string pchKey);

		// Token: 0x060000EB RID: 235
		public abstract void SetLobbyMemberData(ulong steamIDLobby, string pchKey, string pchValue);

		// Token: 0x060000EC RID: 236
		public abstract bool SendLobbyChatMsg(ulong steamIDLobby, IntPtr pvMsgBody, int cubMsgBody);

		// Token: 0x060000ED RID: 237
		public abstract int GetLobbyChatEntry(ulong steamIDLobby, int iChatID, out CSteamID pSteamIDUser, IntPtr pvData, int cubData, ref uint peChatEntryType);

		// Token: 0x060000EE RID: 238
		public abstract bool RequestLobbyData(ulong steamIDLobby);

		// Token: 0x060000EF RID: 239
		public abstract void SetLobbyGameServer(ulong steamIDLobby, uint unGameServerIP, char unGameServerPort, ulong steamIDGameServer);

		// Token: 0x060000F0 RID: 240
		public abstract bool GetLobbyGameServer(ulong steamIDLobby, ref uint punGameServerIP, ref char punGameServerPort, out CSteamID psteamIDGameServer);

		// Token: 0x060000F1 RID: 241
		public abstract bool SetLobbyMemberLimit(ulong steamIDLobby, int cMaxMembers);

		// Token: 0x060000F2 RID: 242
		public abstract int GetLobbyMemberLimit(ulong steamIDLobby);

		// Token: 0x060000F3 RID: 243
		public abstract bool SetLobbyType(ulong steamIDLobby, uint eLobbyType);

		// Token: 0x060000F4 RID: 244
		public abstract bool SetLobbyJoinable(ulong steamIDLobby, bool bLobbyJoinable);

		// Token: 0x060000F5 RID: 245
		public abstract ulong GetLobbyOwner(ulong steamIDLobby);

		// Token: 0x060000F6 RID: 246
		public abstract bool SetLobbyOwner(ulong steamIDLobby, ulong steamIDNewOwner);

		// Token: 0x060000F7 RID: 247
		public abstract bool SetLinkedLobby(ulong steamIDLobby, ulong steamIDLobbyDependent);
	}
}
