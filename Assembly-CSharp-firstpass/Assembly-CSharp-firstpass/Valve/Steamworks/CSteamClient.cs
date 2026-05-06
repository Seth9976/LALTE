using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200002F RID: 47
	public class CSteamClient : ISteamClient
	{
		// Token: 0x06000315 RID: 789 RVA: 0x00002894 File Offset: 0x00000A94
		public CSteamClient(IntPtr SteamClient)
		{
			this.m_pSteamClient = SteamClient;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000028A3 File Offset: 0x00000AA3
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamClient;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000028AB File Offset: 0x00000AAB
		private void CheckIfUsable()
		{
			if (this.m_pSteamClient == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000028CA File Offset: 0x00000ACA
		public override uint CreateSteamPipe()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamClient_CreateSteamPipe(this.m_pSteamClient);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000028DD File Offset: 0x00000ADD
		public override bool BReleaseSteamPipe(uint hSteamPipe)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamClient_BReleaseSteamPipe(this.m_pSteamClient, hSteamPipe);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000028F1 File Offset: 0x00000AF1
		public override uint ConnectToGlobalUser(uint hSteamPipe)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamClient_ConnectToGlobalUser(this.m_pSteamClient, hSteamPipe);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00002905 File Offset: 0x00000B05
		public override uint CreateLocalUser(ref uint phSteamPipe, uint eAccountType)
		{
			this.CheckIfUsable();
			phSteamPipe = 0U;
			return NativeEntrypoints.SteamAPI_ISteamClient_CreateLocalUser(this.m_pSteamClient, ref phSteamPipe, eAccountType);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000291D File Offset: 0x00000B1D
		public override void ReleaseUser(uint hSteamPipe, uint hUser)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamClient_ReleaseUser(this.m_pSteamClient, hSteamPipe, hUser);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00002932 File Offset: 0x00000B32
		public override ISteamUser GetISteamUser(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return new CSteamUser(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamUser(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion));
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000294D File Offset: 0x00000B4D
		public override ISteamGameServer GetISteamGameServer(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamGameServer)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamGameServer(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(ISteamGameServer));
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002977 File Offset: 0x00000B77
		public override void SetLocalIPBinding(uint unIP, char usPort)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamClient_SetLocalIPBinding(this.m_pSteamClient, unIP, usPort);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000298C File Offset: 0x00000B8C
		public override ISteamFriends GetISteamFriends(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return new CSteamFriends(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamFriends(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion));
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000029A7 File Offset: 0x00000BA7
		public override ISteamUtils GetISteamUtils(uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return new CSteamUtils(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamUtils(this.m_pSteamClient, hSteamPipe, pchVersion));
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000029C1 File Offset: 0x00000BC1
		public override ISteamMatchmaking GetISteamMatchmaking(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamMatchmaking)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamMatchmaking(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(ISteamMatchmaking));
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000029EB File Offset: 0x00000BEB
		public override ISteamMatchmakingServers GetISteamMatchmakingServers(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamMatchmakingServers)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamMatchmakingServers(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(ISteamMatchmakingServers));
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00002A15 File Offset: 0x00000C15
		public override IntPtr GetISteamGenericInterface(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (IntPtr)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamGenericInterface(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(IntPtr));
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00002A3F File Offset: 0x00000C3F
		public override ISteamUserStats GetISteamUserStats(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return new CSteamUserStats(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamUserStats(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion));
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00002A5A File Offset: 0x00000C5A
		public override ISteamGameServerStats GetISteamGameServerStats(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamGameServerStats)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamGameServerStats(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamGameServerStats));
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00002A84 File Offset: 0x00000C84
		public override ISteamApps GetISteamApps(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return new CSteamApps(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamApps(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion));
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00002A9F File Offset: 0x00000C9F
		public override ISteamNetworking GetISteamNetworking(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamNetworking)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamNetworking(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(ISteamNetworking));
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00002AC9 File Offset: 0x00000CC9
		public override ISteamRemoteStorage GetISteamRemoteStorage(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamRemoteStorage)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamRemoteStorage(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamRemoteStorage));
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00002AF3 File Offset: 0x00000CF3
		public override ISteamScreenshots GetISteamScreenshots(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamScreenshots)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamScreenshots(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamScreenshots));
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00002B1D File Offset: 0x00000D1D
		public override uint GetIPCCallCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamClient_GetIPCCallCount(this.m_pSteamClient);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00002B30 File Offset: 0x00000D30
		public override void SetWarningMessageHook(IntPtr pFunction)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamClient_SetWarningMessageHook(this.m_pSteamClient, pFunction);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00002B44 File Offset: 0x00000D44
		public override bool BShutdownIfAllPipesClosed()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamClient_BShutdownIfAllPipesClosed(this.m_pSteamClient);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00002B57 File Offset: 0x00000D57
		public override ISteamHTTP GetISteamHTTP(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamHTTP)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamHTTP(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamHTTP));
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00002B81 File Offset: 0x00000D81
		public override ISteamController GetISteamController(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return new CSteamController(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamController(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion));
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00002B9C File Offset: 0x00000D9C
		public override ISteamUGC GetISteamUGC(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamUGC)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamUGC(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(ISteamUGC));
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00002BC6 File Offset: 0x00000DC6
		public override ISteamAppList GetISteamAppList(uint hSteamUser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamAppList)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamAppList(this.m_pSteamClient, hSteamUser, hSteamPipe, pchVersion), typeof(ISteamAppList));
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00002BF0 File Offset: 0x00000DF0
		public override ISteamMusic GetISteamMusic(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamMusic)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamMusic(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamMusic));
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002C1A File Offset: 0x00000E1A
		public override ISteamMusicRemote GetISteamMusicRemote(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamMusicRemote)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamMusicRemote(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamMusicRemote));
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002C44 File Offset: 0x00000E44
		public override ISteamHTMLSurface GetISteamHTMLSurface(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamHTMLSurface)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamHTMLSurface(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamHTMLSurface));
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002C6E File Offset: 0x00000E6E
		public override ISteamInventory GetISteamInventory(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamInventory)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamInventory(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamInventory));
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00002C98 File Offset: 0x00000E98
		public override ISteamVideo GetISteamVideo(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamVideo)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamVideo(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamVideo));
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00002CC2 File Offset: 0x00000EC2
		public override ISteamParentalSettings GetISteamParentalSettings(uint hSteamuser, uint hSteamPipe, string pchVersion)
		{
			this.CheckIfUsable();
			return (ISteamParentalSettings)Marshal.PtrToStructure(NativeEntrypoints.SteamAPI_ISteamClient_GetISteamParentalSettings(this.m_pSteamClient, hSteamuser, hSteamPipe, pchVersion), typeof(ISteamParentalSettings));
		}

		// Token: 0x0400002C RID: 44
		private IntPtr m_pSteamClient;
	}
}
