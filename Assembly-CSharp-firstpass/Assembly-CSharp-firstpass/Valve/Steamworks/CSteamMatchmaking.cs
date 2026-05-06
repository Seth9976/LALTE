using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000033 RID: 51
	public class CSteamMatchmaking : ISteamMatchmaking
	{
		// Token: 0x060003C3 RID: 963 RVA: 0x000038E0 File Offset: 0x00001AE0
		public CSteamMatchmaking(IntPtr SteamMatchmaking)
		{
			this.m_pSteamMatchmaking = SteamMatchmaking;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x000038EF File Offset: 0x00001AEF
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMatchmaking;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000038F7 File Offset: 0x00001AF7
		private void CheckIfUsable()
		{
			if (this.m_pSteamMatchmaking == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00003916 File Offset: 0x00001B16
		public override int GetFavoriteGameCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetFavoriteGameCount(this.m_pSteamMatchmaking);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00003929 File Offset: 0x00001B29
		public override bool GetFavoriteGame(int iGame, ref uint pnAppID, ref uint pnIP, ref char pnConnPort, ref char pnQueryPort, ref uint punFlags, ref uint pRTime32LastPlayedOnServer)
		{
			this.CheckIfUsable();
			pnAppID = 0U;
			pnIP = 0U;
			pnConnPort = '\0';
			pnQueryPort = '\0';
			punFlags = 0U;
			pRTime32LastPlayedOnServer = 0U;
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetFavoriteGame(this.m_pSteamMatchmaking, iGame, ref pnAppID, ref pnIP, ref pnConnPort, ref pnQueryPort, ref punFlags, ref pRTime32LastPlayedOnServer);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000395D File Offset: 0x00001B5D
		public override int AddFavoriteGame(uint nAppID, uint nIP, char nConnPort, char nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddFavoriteGame(this.m_pSteamMatchmaking, nAppID, nIP, nConnPort, nQueryPort, unFlags, rTime32LastPlayedOnServer);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00003979 File Offset: 0x00001B79
		public override bool RemoveFavoriteGame(uint nAppID, uint nIP, char nConnPort, char nQueryPort, uint unFlags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_RemoveFavoriteGame(this.m_pSteamMatchmaking, nAppID, nIP, nConnPort, nQueryPort, unFlags);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00003993 File Offset: 0x00001B93
		public override ulong RequestLobbyList()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_RequestLobbyList(this.m_pSteamMatchmaking);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000039A6 File Offset: 0x00001BA6
		public override void AddRequestLobbyListStringFilter(string pchKeyToMatch, string pchValueToMatch, uint eComparisonType)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListStringFilter(this.m_pSteamMatchmaking, pchKeyToMatch, pchValueToMatch, eComparisonType);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000039BC File Offset: 0x00001BBC
		public override void AddRequestLobbyListNumericalFilter(string pchKeyToMatch, int nValueToMatch, uint eComparisonType)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListNumericalFilter(this.m_pSteamMatchmaking, pchKeyToMatch, nValueToMatch, eComparisonType);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000039D2 File Offset: 0x00001BD2
		public override void AddRequestLobbyListNearValueFilter(string pchKeyToMatch, int nValueToBeCloseTo)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListNearValueFilter(this.m_pSteamMatchmaking, pchKeyToMatch, nValueToBeCloseTo);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000039E7 File Offset: 0x00001BE7
		public override void AddRequestLobbyListFilterSlotsAvailable(int nSlotsAvailable)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable(this.m_pSteamMatchmaking, nSlotsAvailable);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000039FB File Offset: 0x00001BFB
		public override void AddRequestLobbyListDistanceFilter(uint eLobbyDistanceFilter)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListDistanceFilter(this.m_pSteamMatchmaking, eLobbyDistanceFilter);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00003A0F File Offset: 0x00001C0F
		public override void AddRequestLobbyListResultCountFilter(int cMaxResults)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListResultCountFilter(this.m_pSteamMatchmaking, cMaxResults);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00003A23 File Offset: 0x00001C23
		public override void AddRequestLobbyListCompatibleMembersFilter(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00003A37 File Offset: 0x00001C37
		public override ulong GetLobbyByIndex(int iLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyByIndex(this.m_pSteamMatchmaking, iLobby);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00003A4B File Offset: 0x00001C4B
		public override ulong CreateLobby(uint eLobbyType, int cMaxMembers)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_CreateLobby(this.m_pSteamMatchmaking, eLobbyType, cMaxMembers);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00003A60 File Offset: 0x00001C60
		public override ulong JoinLobby(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_JoinLobby(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00003A74 File Offset: 0x00001C74
		public override void LeaveLobby(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_LeaveLobby(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00003A88 File Offset: 0x00001C88
		public override bool InviteUserToLobby(ulong steamIDLobby, ulong steamIDInvitee)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_InviteUserToLobby(this.m_pSteamMatchmaking, steamIDLobby, steamIDInvitee);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00003A9D File Offset: 0x00001C9D
		public override int GetNumLobbyMembers(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetNumLobbyMembers(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00003AB1 File Offset: 0x00001CB1
		public override ulong GetLobbyMemberByIndex(ulong steamIDLobby, int iMember)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyMemberByIndex(this.m_pSteamMatchmaking, steamIDLobby, iMember);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00003AC6 File Offset: 0x00001CC6
		public override string GetLobbyData(ulong steamIDLobby, string pchKey)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyData(this.m_pSteamMatchmaking, steamIDLobby, pchKey));
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00003AE0 File Offset: 0x00001CE0
		public override bool SetLobbyData(ulong steamIDLobby, string pchKey, string pchValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyData(this.m_pSteamMatchmaking, steamIDLobby, pchKey, pchValue);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00003AF6 File Offset: 0x00001CF6
		public override int GetLobbyDataCount(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyDataCount(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00003B0A File Offset: 0x00001D0A
		public override bool GetLobbyDataByIndex(ulong steamIDLobby, int iLobbyData, string pchKey, int cchKeyBufferSize, string pchValue, int cchValueBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyDataByIndex(this.m_pSteamMatchmaking, steamIDLobby, iLobbyData, pchKey, cchKeyBufferSize, pchValue, cchValueBufferSize);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00003B26 File Offset: 0x00001D26
		public override bool DeleteLobbyData(ulong steamIDLobby, string pchKey)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_DeleteLobbyData(this.m_pSteamMatchmaking, steamIDLobby, pchKey);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00003B3B File Offset: 0x00001D3B
		public override string GetLobbyMemberData(ulong steamIDLobby, ulong steamIDUser, string pchKey)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyMemberData(this.m_pSteamMatchmaking, steamIDLobby, steamIDUser, pchKey));
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00003B56 File Offset: 0x00001D56
		public override void SetLobbyMemberData(ulong steamIDLobby, string pchKey, string pchValue)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyMemberData(this.m_pSteamMatchmaking, steamIDLobby, pchKey, pchValue);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00003B6C File Offset: 0x00001D6C
		public override bool SendLobbyChatMsg(ulong steamIDLobby, IntPtr pvMsgBody, int cubMsgBody)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SendLobbyChatMsg(this.m_pSteamMatchmaking, steamIDLobby, pvMsgBody, cubMsgBody);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00003B82 File Offset: 0x00001D82
		public override int GetLobbyChatEntry(ulong steamIDLobby, int iChatID, out CSteamID pSteamIDUser, IntPtr pvData, int cubData, ref uint peChatEntryType)
		{
			this.CheckIfUsable();
			pSteamIDUser = default(CSteamID);
			peChatEntryType = 0U;
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyChatEntry(this.m_pSteamMatchmaking, steamIDLobby, iChatID, ref pSteamIDUser, pvData, cubData, ref peChatEntryType);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00003BA9 File Offset: 0x00001DA9
		public override bool RequestLobbyData(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_RequestLobbyData(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00003BBD File Offset: 0x00001DBD
		public override void SetLobbyGameServer(ulong steamIDLobby, uint unGameServerIP, char unGameServerPort, ulong steamIDGameServer)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyGameServer(this.m_pSteamMatchmaking, steamIDLobby, unGameServerIP, unGameServerPort, steamIDGameServer);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00003BD5 File Offset: 0x00001DD5
		public override bool GetLobbyGameServer(ulong steamIDLobby, ref uint punGameServerIP, ref char punGameServerPort, out CSteamID psteamIDGameServer)
		{
			this.CheckIfUsable();
			punGameServerIP = 0U;
			punGameServerPort = '\0';
			psteamIDGameServer = default(CSteamID);
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyGameServer(this.m_pSteamMatchmaking, steamIDLobby, ref punGameServerIP, ref punGameServerPort, ref psteamIDGameServer);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00003BFB File Offset: 0x00001DFB
		public override bool SetLobbyMemberLimit(ulong steamIDLobby, int cMaxMembers)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyMemberLimit(this.m_pSteamMatchmaking, steamIDLobby, cMaxMembers);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00003C10 File Offset: 0x00001E10
		public override int GetLobbyMemberLimit(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyMemberLimit(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00003C24 File Offset: 0x00001E24
		public override bool SetLobbyType(ulong steamIDLobby, uint eLobbyType)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyType(this.m_pSteamMatchmaking, steamIDLobby, eLobbyType);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00003C39 File Offset: 0x00001E39
		public override bool SetLobbyJoinable(ulong steamIDLobby, bool bLobbyJoinable)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyJoinable(this.m_pSteamMatchmaking, steamIDLobby, bLobbyJoinable);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00003C4E File Offset: 0x00001E4E
		public override ulong GetLobbyOwner(ulong steamIDLobby)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_GetLobbyOwner(this.m_pSteamMatchmaking, steamIDLobby);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00003C62 File Offset: 0x00001E62
		public override bool SetLobbyOwner(ulong steamIDLobby, ulong steamIDNewOwner)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLobbyOwner(this.m_pSteamMatchmaking, steamIDLobby, steamIDNewOwner);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00003C77 File Offset: 0x00001E77
		public override bool SetLinkedLobby(ulong steamIDLobby, ulong steamIDLobbyDependent)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMatchmaking_SetLinkedLobby(this.m_pSteamMatchmaking, steamIDLobby, steamIDLobbyDependent);
		}

		// Token: 0x04000030 RID: 48
		private IntPtr m_pSteamMatchmaking;
	}
}
