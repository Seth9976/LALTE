using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200003C RID: 60
	public class CSteamNetworking : ISteamNetworking
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x00004BD3 File Offset: 0x00002DD3
		public CSteamNetworking(IntPtr SteamNetworking)
		{
			this.m_pSteamNetworking = SteamNetworking;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00004BE2 File Offset: 0x00002DE2
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamNetworking;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00004BEA File Offset: 0x00002DEA
		private void CheckIfUsable()
		{
			if (this.m_pSteamNetworking == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00004C09 File Offset: 0x00002E09
		public override bool SendP2PPacket(ulong steamIDRemote, IntPtr pubData, uint cubData, uint eP2PSendType, int nChannel)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_SendP2PPacket(this.m_pSteamNetworking, steamIDRemote, pubData, cubData, eP2PSendType, nChannel);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00004C23 File Offset: 0x00002E23
		public override bool IsP2PPacketAvailable(ref uint pcubMsgSize, int nChannel)
		{
			this.CheckIfUsable();
			pcubMsgSize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamNetworking_IsP2PPacketAvailable(this.m_pSteamNetworking, ref pcubMsgSize, nChannel);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00004C3B File Offset: 0x00002E3B
		public override bool ReadP2PPacket(IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref CSteamID psteamIDRemote, int nChannel)
		{
			this.CheckIfUsable();
			pcubMsgSize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamNetworking_ReadP2PPacket(this.m_pSteamNetworking, pubDest, cubDest, ref pcubMsgSize, ref psteamIDRemote, nChannel);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00004C58 File Offset: 0x00002E58
		public override bool AcceptP2PSessionWithUser(ulong steamIDRemote)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_AcceptP2PSessionWithUser(this.m_pSteamNetworking, steamIDRemote);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00004C6C File Offset: 0x00002E6C
		public override bool CloseP2PSessionWithUser(ulong steamIDRemote)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_CloseP2PSessionWithUser(this.m_pSteamNetworking, steamIDRemote);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00004C80 File Offset: 0x00002E80
		public override bool CloseP2PChannelWithUser(ulong steamIDRemote, int nChannel)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_CloseP2PChannelWithUser(this.m_pSteamNetworking, steamIDRemote, nChannel);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00004C95 File Offset: 0x00002E95
		public override bool GetP2PSessionState(ulong steamIDRemote, ref P2PSessionState_t pConnectionState)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_GetP2PSessionState(this.m_pSteamNetworking, steamIDRemote, ref pConnectionState);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00004CAA File Offset: 0x00002EAA
		public override bool AllowP2PPacketRelay(bool bAllow)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_AllowP2PPacketRelay(this.m_pSteamNetworking, bAllow);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00004CBE File Offset: 0x00002EBE
		public override uint CreateListenSocket(int nVirtualP2PPort, uint nIP, char nPort, bool bAllowUseOfPacketRelay)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_CreateListenSocket(this.m_pSteamNetworking, nVirtualP2PPort, nIP, nPort, bAllowUseOfPacketRelay);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00004CD6 File Offset: 0x00002ED6
		public override uint CreateP2PConnectionSocket(ulong steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_CreateP2PConnectionSocket(this.m_pSteamNetworking, steamIDTarget, nVirtualPort, nTimeoutSec, bAllowUseOfPacketRelay);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00004CEE File Offset: 0x00002EEE
		public override uint CreateConnectionSocket(uint nIP, char nPort, int nTimeoutSec)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_CreateConnectionSocket(this.m_pSteamNetworking, nIP, nPort, nTimeoutSec);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00004D04 File Offset: 0x00002F04
		public override bool DestroySocket(uint hSocket, bool bNotifyRemoteEnd)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_DestroySocket(this.m_pSteamNetworking, hSocket, bNotifyRemoteEnd);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00004D19 File Offset: 0x00002F19
		public override bool DestroyListenSocket(uint hSocket, bool bNotifyRemoteEnd)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_DestroyListenSocket(this.m_pSteamNetworking, hSocket, bNotifyRemoteEnd);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00004D2E File Offset: 0x00002F2E
		public override bool SendDataOnSocket(uint hSocket, IntPtr pubData, uint cubData, bool bReliable)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_SendDataOnSocket(this.m_pSteamNetworking, hSocket, pubData, cubData, bReliable);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00004D46 File Offset: 0x00002F46
		public override bool IsDataAvailableOnSocket(uint hSocket, ref uint pcubMsgSize)
		{
			this.CheckIfUsable();
			pcubMsgSize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamNetworking_IsDataAvailableOnSocket(this.m_pSteamNetworking, hSocket, ref pcubMsgSize);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00004D5E File Offset: 0x00002F5E
		public override bool RetrieveDataFromSocket(uint hSocket, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize)
		{
			this.CheckIfUsable();
			pcubMsgSize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamNetworking_RetrieveDataFromSocket(this.m_pSteamNetworking, hSocket, pubDest, cubDest, ref pcubMsgSize);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00004D7A File Offset: 0x00002F7A
		public override bool IsDataAvailable(uint hListenSocket, ref uint pcubMsgSize, ref uint phSocket)
		{
			this.CheckIfUsable();
			pcubMsgSize = 0U;
			phSocket = 0U;
			return NativeEntrypoints.SteamAPI_ISteamNetworking_IsDataAvailable(this.m_pSteamNetworking, hListenSocket, ref pcubMsgSize, ref phSocket);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00004D96 File Offset: 0x00002F96
		public override bool RetrieveData(uint hListenSocket, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref uint phSocket)
		{
			this.CheckIfUsable();
			pcubMsgSize = 0U;
			phSocket = 0U;
			return NativeEntrypoints.SteamAPI_ISteamNetworking_RetrieveData(this.m_pSteamNetworking, hListenSocket, pubDest, cubDest, ref pcubMsgSize, ref phSocket);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00004DB8 File Offset: 0x00002FB8
		public override bool GetSocketInfo(uint hSocket, ref CSteamID pSteamIDRemote, ref int peSocketStatus, ref uint punIPRemote, ref char punPortRemote)
		{
			this.CheckIfUsable();
			peSocketStatus = 0;
			punIPRemote = 0U;
			punPortRemote = '\0';
			return NativeEntrypoints.SteamAPI_ISteamNetworking_GetSocketInfo(this.m_pSteamNetworking, hSocket, ref pSteamIDRemote, ref peSocketStatus, ref punIPRemote, ref punPortRemote);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00004DDD File Offset: 0x00002FDD
		public override bool GetListenSocketInfo(uint hListenSocket, ref uint pnIP, ref char pnPort)
		{
			this.CheckIfUsable();
			pnIP = 0U;
			pnPort = '\0';
			return NativeEntrypoints.SteamAPI_ISteamNetworking_GetListenSocketInfo(this.m_pSteamNetworking, hListenSocket, ref pnIP, ref pnPort);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00004DF9 File Offset: 0x00002FF9
		public override uint GetSocketConnectionType(uint hSocket)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_GetSocketConnectionType(this.m_pSteamNetworking, hSocket);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00004E0D File Offset: 0x0000300D
		public override int GetMaxPacketSize(uint hSocket)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamNetworking_GetMaxPacketSize(this.m_pSteamNetworking, hSocket);
		}

		// Token: 0x04000039 RID: 57
		private IntPtr m_pSteamNetworking;
	}
}
