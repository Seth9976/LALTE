using System;

namespace Valve.Steamworks
{
	// Token: 0x02000021 RID: 33
	public abstract class ISteamNetworking
	{
		// Token: 0x060001A1 RID: 417
		public abstract IntPtr GetIntPtr();

		// Token: 0x060001A2 RID: 418
		public abstract bool SendP2PPacket(ulong steamIDRemote, IntPtr pubData, uint cubData, uint eP2PSendType, int nChannel);

		// Token: 0x060001A3 RID: 419
		public abstract bool IsP2PPacketAvailable(ref uint pcubMsgSize, int nChannel);

		// Token: 0x060001A4 RID: 420
		public abstract bool ReadP2PPacket(IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref CSteamID psteamIDRemote, int nChannel);

		// Token: 0x060001A5 RID: 421
		public abstract bool AcceptP2PSessionWithUser(ulong steamIDRemote);

		// Token: 0x060001A6 RID: 422
		public abstract bool CloseP2PSessionWithUser(ulong steamIDRemote);

		// Token: 0x060001A7 RID: 423
		public abstract bool CloseP2PChannelWithUser(ulong steamIDRemote, int nChannel);

		// Token: 0x060001A8 RID: 424
		public abstract bool GetP2PSessionState(ulong steamIDRemote, ref P2PSessionState_t pConnectionState);

		// Token: 0x060001A9 RID: 425
		public abstract bool AllowP2PPacketRelay(bool bAllow);

		// Token: 0x060001AA RID: 426
		public abstract uint CreateListenSocket(int nVirtualP2PPort, uint nIP, char nPort, bool bAllowUseOfPacketRelay);

		// Token: 0x060001AB RID: 427
		public abstract uint CreateP2PConnectionSocket(ulong steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay);

		// Token: 0x060001AC RID: 428
		public abstract uint CreateConnectionSocket(uint nIP, char nPort, int nTimeoutSec);

		// Token: 0x060001AD RID: 429
		public abstract bool DestroySocket(uint hSocket, bool bNotifyRemoteEnd);

		// Token: 0x060001AE RID: 430
		public abstract bool DestroyListenSocket(uint hSocket, bool bNotifyRemoteEnd);

		// Token: 0x060001AF RID: 431
		public abstract bool SendDataOnSocket(uint hSocket, IntPtr pubData, uint cubData, bool bReliable);

		// Token: 0x060001B0 RID: 432
		public abstract bool IsDataAvailableOnSocket(uint hSocket, ref uint pcubMsgSize);

		// Token: 0x060001B1 RID: 433
		public abstract bool RetrieveDataFromSocket(uint hSocket, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize);

		// Token: 0x060001B2 RID: 434
		public abstract bool IsDataAvailable(uint hListenSocket, ref uint pcubMsgSize, ref uint phSocket);

		// Token: 0x060001B3 RID: 435
		public abstract bool RetrieveData(uint hListenSocket, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref uint phSocket);

		// Token: 0x060001B4 RID: 436
		public abstract bool GetSocketInfo(uint hSocket, ref CSteamID pSteamIDRemote, ref int peSocketStatus, ref uint punIPRemote, ref char punPortRemote);

		// Token: 0x060001B5 RID: 437
		public abstract bool GetListenSocketInfo(uint hListenSocket, ref uint pnIP, ref char pnPort);

		// Token: 0x060001B6 RID: 438
		public abstract uint GetSocketConnectionType(uint hSocket);

		// Token: 0x060001B7 RID: 439
		public abstract int GetMaxPacketSize(uint hSocket);
	}
}
