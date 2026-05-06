using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000048 RID: 72
	public class CSteamGameServer : ISteamGameServer
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x00006939 File Offset: 0x00004B39
		public CSteamGameServer(IntPtr SteamGameServer)
		{
			this.m_pSteamGameServer = SteamGameServer;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00006948 File Offset: 0x00004B48
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamGameServer;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00006950 File Offset: 0x00004B50
		private void CheckIfUsable()
		{
			if (this.m_pSteamGameServer == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0000696F File Offset: 0x00004B6F
		public override bool InitGameServer(uint unIP, char usGamePort, char usQueryPort, uint unFlags, uint nGameAppId, string pchVersionString)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_InitGameServer(this.m_pSteamGameServer, unIP, usGamePort, usQueryPort, unFlags, nGameAppId, pchVersionString);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0000698B File Offset: 0x00004B8B
		public override void SetProduct(string pszProduct)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetProduct(this.m_pSteamGameServer, pszProduct);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0000699F File Offset: 0x00004B9F
		public override void SetGameDescription(string pszGameDescription)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetGameDescription(this.m_pSteamGameServer, pszGameDescription);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000069B3 File Offset: 0x00004BB3
		public override void SetModDir(string pszModDir)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetModDir(this.m_pSteamGameServer, pszModDir);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000069C7 File Offset: 0x00004BC7
		public override void SetDedicatedServer(bool bDedicated)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetDedicatedServer(this.m_pSteamGameServer, bDedicated);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000069DB File Offset: 0x00004BDB
		public override void LogOn(string pszToken)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_LogOn(this.m_pSteamGameServer, pszToken);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000069EF File Offset: 0x00004BEF
		public override void LogOnAnonymous()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_LogOnAnonymous(this.m_pSteamGameServer);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00006A02 File Offset: 0x00004C02
		public override void LogOff()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_LogOff(this.m_pSteamGameServer);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00006A15 File Offset: 0x00004C15
		public override bool BLoggedOn()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_BLoggedOn(this.m_pSteamGameServer);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00006A28 File Offset: 0x00004C28
		public override bool BSecure()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_BSecure(this.m_pSteamGameServer);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00006A3B File Offset: 0x00004C3B
		public override ulong GetSteamID()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_GetSteamID(this.m_pSteamGameServer);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00006A4E File Offset: 0x00004C4E
		public override bool WasRestartRequested()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_WasRestartRequested(this.m_pSteamGameServer);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00006A61 File Offset: 0x00004C61
		public override void SetMaxPlayerCount(int cPlayersMax)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetMaxPlayerCount(this.m_pSteamGameServer, cPlayersMax);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00006A75 File Offset: 0x00004C75
		public override void SetBotPlayerCount(int cBotplayers)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetBotPlayerCount(this.m_pSteamGameServer, cBotplayers);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00006A89 File Offset: 0x00004C89
		public override void SetServerName(string pszServerName)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetServerName(this.m_pSteamGameServer, pszServerName);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00006A9D File Offset: 0x00004C9D
		public override void SetMapName(string pszMapName)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetMapName(this.m_pSteamGameServer, pszMapName);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00006AB1 File Offset: 0x00004CB1
		public override void SetPasswordProtected(bool bPasswordProtected)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetPasswordProtected(this.m_pSteamGameServer, bPasswordProtected);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00006AC5 File Offset: 0x00004CC5
		public override void SetSpectatorPort(char unSpectatorPort)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetSpectatorPort(this.m_pSteamGameServer, unSpectatorPort);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00006AD9 File Offset: 0x00004CD9
		public override void SetSpectatorServerName(string pszSpectatorServerName)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetSpectatorServerName(this.m_pSteamGameServer, pszSpectatorServerName);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00006AED File Offset: 0x00004CED
		public override void ClearAllKeyValues()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_ClearAllKeyValues(this.m_pSteamGameServer);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00006B00 File Offset: 0x00004D00
		public override void SetKeyValue(string pKey, string pValue)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetKeyValue(this.m_pSteamGameServer, pKey, pValue);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00006B15 File Offset: 0x00004D15
		public override void SetGameTags(string pchGameTags)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetGameTags(this.m_pSteamGameServer, pchGameTags);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00006B29 File Offset: 0x00004D29
		public override void SetGameData(string pchGameData)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetGameData(this.m_pSteamGameServer, pchGameData);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00006B3D File Offset: 0x00004D3D
		public override void SetRegion(string pszRegion)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetRegion(this.m_pSteamGameServer, pszRegion);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00006B51 File Offset: 0x00004D51
		public override bool SendUserConnectAndAuthenticate(uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref CSteamID pSteamIDUser)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_SendUserConnectAndAuthenticate(this.m_pSteamGameServer, unIPClient, pvAuthBlob, cubAuthBlobSize, ref pSteamIDUser);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00006B69 File Offset: 0x00004D69
		public override ulong CreateUnauthenticatedUserConnection()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_CreateUnauthenticatedUserConnection(this.m_pSteamGameServer);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00006B7C File Offset: 0x00004D7C
		public override void SendUserDisconnect(ulong steamIDUser)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SendUserDisconnect(this.m_pSteamGameServer, steamIDUser);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00006B90 File Offset: 0x00004D90
		public override bool BUpdateUserData(ulong steamIDUser, string pchPlayerName, uint uScore)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_BUpdateUserData(this.m_pSteamGameServer, steamIDUser, pchPlayerName, uScore);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00006BA6 File Offset: 0x00004DA6
		public override uint GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket)
		{
			this.CheckIfUsable();
			pcbTicket = 0U;
			return NativeEntrypoints.SteamAPI_ISteamGameServer_GetAuthSessionTicket(this.m_pSteamGameServer, pTicket, cbMaxTicket, ref pcbTicket);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00006BBF File Offset: 0x00004DBF
		public override uint BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, ulong steamID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_BeginAuthSession(this.m_pSteamGameServer, pAuthTicket, cbAuthTicket, steamID);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00006BD5 File Offset: 0x00004DD5
		public override void EndAuthSession(ulong steamID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_EndAuthSession(this.m_pSteamGameServer, steamID);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00006BE9 File Offset: 0x00004DE9
		public override void CancelAuthTicket(uint hAuthTicket)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_CancelAuthTicket(this.m_pSteamGameServer, hAuthTicket);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00006BFD File Offset: 0x00004DFD
		public override uint UserHasLicenseForApp(ulong steamID, uint appID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_UserHasLicenseForApp(this.m_pSteamGameServer, steamID, appID);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00006C12 File Offset: 0x00004E12
		public override bool RequestUserGroupStatus(ulong steamIDUser, ulong steamIDGroup)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_RequestUserGroupStatus(this.m_pSteamGameServer, steamIDUser, steamIDGroup);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00006C27 File Offset: 0x00004E27
		public override void GetGameplayStats()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_GetGameplayStats(this.m_pSteamGameServer);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00006C3A File Offset: 0x00004E3A
		public override ulong GetServerReputation()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_GetServerReputation(this.m_pSteamGameServer);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00006C4D File Offset: 0x00004E4D
		public override uint GetPublicIP()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_GetPublicIP(this.m_pSteamGameServer);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00006C60 File Offset: 0x00004E60
		public override bool HandleIncomingPacket(IntPtr pData, int cbData, uint srcIP, char srcPort)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_HandleIncomingPacket(this.m_pSteamGameServer, pData, cbData, srcIP, srcPort);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00006C78 File Offset: 0x00004E78
		public override int GetNextOutgoingPacket(IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref char pPort)
		{
			this.CheckIfUsable();
			pNetAdr = 0U;
			pPort = '\0';
			return NativeEntrypoints.SteamAPI_ISteamGameServer_GetNextOutgoingPacket(this.m_pSteamGameServer, pOut, cbMaxOut, ref pNetAdr, ref pPort);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00006C97 File Offset: 0x00004E97
		public override void EnableHeartbeats(bool bActive)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_EnableHeartbeats(this.m_pSteamGameServer, bActive);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00006CAB File Offset: 0x00004EAB
		public override void SetHeartbeatInterval(int iHeartbeatInterval)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_SetHeartbeatInterval(this.m_pSteamGameServer, iHeartbeatInterval);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00006CBF File Offset: 0x00004EBF
		public override void ForceHeartbeat()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamGameServer_ForceHeartbeat(this.m_pSteamGameServer);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00006CD2 File Offset: 0x00004ED2
		public override ulong AssociateWithClan(ulong steamIDClan)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_AssociateWithClan(this.m_pSteamGameServer, steamIDClan);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00006CE6 File Offset: 0x00004EE6
		public override ulong ComputeNewPlayerCompatibility(ulong steamIDNewPlayer)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamGameServer_ComputeNewPlayerCompatibility(this.m_pSteamGameServer, steamIDNewPlayer);
		}

		// Token: 0x04000045 RID: 69
		private IntPtr m_pSteamGameServer;
	}
}
