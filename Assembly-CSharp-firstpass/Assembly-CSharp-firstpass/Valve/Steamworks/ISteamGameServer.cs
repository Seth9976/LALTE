using System;

namespace Valve.Steamworks
{
	// Token: 0x0200002D RID: 45
	public abstract class ISteamGameServer
	{
		// Token: 0x060002DB RID: 731
		public abstract IntPtr GetIntPtr();

		// Token: 0x060002DC RID: 732
		public abstract bool InitGameServer(uint unIP, char usGamePort, char usQueryPort, uint unFlags, uint nGameAppId, string pchVersionString);

		// Token: 0x060002DD RID: 733
		public abstract void SetProduct(string pszProduct);

		// Token: 0x060002DE RID: 734
		public abstract void SetGameDescription(string pszGameDescription);

		// Token: 0x060002DF RID: 735
		public abstract void SetModDir(string pszModDir);

		// Token: 0x060002E0 RID: 736
		public abstract void SetDedicatedServer(bool bDedicated);

		// Token: 0x060002E1 RID: 737
		public abstract void LogOn(string pszToken);

		// Token: 0x060002E2 RID: 738
		public abstract void LogOnAnonymous();

		// Token: 0x060002E3 RID: 739
		public abstract void LogOff();

		// Token: 0x060002E4 RID: 740
		public abstract bool BLoggedOn();

		// Token: 0x060002E5 RID: 741
		public abstract bool BSecure();

		// Token: 0x060002E6 RID: 742
		public abstract ulong GetSteamID();

		// Token: 0x060002E7 RID: 743
		public abstract bool WasRestartRequested();

		// Token: 0x060002E8 RID: 744
		public abstract void SetMaxPlayerCount(int cPlayersMax);

		// Token: 0x060002E9 RID: 745
		public abstract void SetBotPlayerCount(int cBotplayers);

		// Token: 0x060002EA RID: 746
		public abstract void SetServerName(string pszServerName);

		// Token: 0x060002EB RID: 747
		public abstract void SetMapName(string pszMapName);

		// Token: 0x060002EC RID: 748
		public abstract void SetPasswordProtected(bool bPasswordProtected);

		// Token: 0x060002ED RID: 749
		public abstract void SetSpectatorPort(char unSpectatorPort);

		// Token: 0x060002EE RID: 750
		public abstract void SetSpectatorServerName(string pszSpectatorServerName);

		// Token: 0x060002EF RID: 751
		public abstract void ClearAllKeyValues();

		// Token: 0x060002F0 RID: 752
		public abstract void SetKeyValue(string pKey, string pValue);

		// Token: 0x060002F1 RID: 753
		public abstract void SetGameTags(string pchGameTags);

		// Token: 0x060002F2 RID: 754
		public abstract void SetGameData(string pchGameData);

		// Token: 0x060002F3 RID: 755
		public abstract void SetRegion(string pszRegion);

		// Token: 0x060002F4 RID: 756
		public abstract bool SendUserConnectAndAuthenticate(uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref CSteamID pSteamIDUser);

		// Token: 0x060002F5 RID: 757
		public abstract ulong CreateUnauthenticatedUserConnection();

		// Token: 0x060002F6 RID: 758
		public abstract void SendUserDisconnect(ulong steamIDUser);

		// Token: 0x060002F7 RID: 759
		public abstract bool BUpdateUserData(ulong steamIDUser, string pchPlayerName, uint uScore);

		// Token: 0x060002F8 RID: 760
		public abstract uint GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);

		// Token: 0x060002F9 RID: 761
		public abstract uint BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, ulong steamID);

		// Token: 0x060002FA RID: 762
		public abstract void EndAuthSession(ulong steamID);

		// Token: 0x060002FB RID: 763
		public abstract void CancelAuthTicket(uint hAuthTicket);

		// Token: 0x060002FC RID: 764
		public abstract uint UserHasLicenseForApp(ulong steamID, uint appID);

		// Token: 0x060002FD RID: 765
		public abstract bool RequestUserGroupStatus(ulong steamIDUser, ulong steamIDGroup);

		// Token: 0x060002FE RID: 766
		public abstract void GetGameplayStats();

		// Token: 0x060002FF RID: 767
		public abstract ulong GetServerReputation();

		// Token: 0x06000300 RID: 768
		public abstract uint GetPublicIP();

		// Token: 0x06000301 RID: 769
		public abstract bool HandleIncomingPacket(IntPtr pData, int cbData, uint srcIP, char srcPort);

		// Token: 0x06000302 RID: 770
		public abstract int GetNextOutgoingPacket(IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref char pPort);

		// Token: 0x06000303 RID: 771
		public abstract void EnableHeartbeats(bool bActive);

		// Token: 0x06000304 RID: 772
		public abstract void SetHeartbeatInterval(int iHeartbeatInterval);

		// Token: 0x06000305 RID: 773
		public abstract void ForceHeartbeat();

		// Token: 0x06000306 RID: 774
		public abstract ulong AssociateWithClan(ulong steamIDClan);

		// Token: 0x06000307 RID: 775
		public abstract ulong ComputeNewPlayerCompatibility(ulong steamIDNewPlayer);
	}
}
