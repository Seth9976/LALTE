using System;

namespace Valve.Steamworks
{
	// Token: 0x02000014 RID: 20
	public abstract class ISteamClient
	{
		// Token: 0x06000027 RID: 39
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000028 RID: 40
		public abstract uint CreateSteamPipe();

		// Token: 0x06000029 RID: 41
		public abstract bool BReleaseSteamPipe(uint hSteamPipe);

		// Token: 0x0600002A RID: 42
		public abstract uint ConnectToGlobalUser(uint hSteamPipe);

		// Token: 0x0600002B RID: 43
		public abstract uint CreateLocalUser(ref uint phSteamPipe, uint eAccountType);

		// Token: 0x0600002C RID: 44
		public abstract void ReleaseUser(uint hSteamPipe, uint hUser);

		// Token: 0x0600002D RID: 45
		public abstract ISteamUser GetISteamUser(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600002E RID: 46
		public abstract ISteamGameServer GetISteamGameServer(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600002F RID: 47
		public abstract void SetLocalIPBinding(uint unIP, char usPort);

		// Token: 0x06000030 RID: 48
		public abstract ISteamFriends GetISteamFriends(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000031 RID: 49
		public abstract ISteamUtils GetISteamUtils(uint hSteamPipe, string pchVersion);

		// Token: 0x06000032 RID: 50
		public abstract ISteamMatchmaking GetISteamMatchmaking(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000033 RID: 51
		public abstract ISteamMatchmakingServers GetISteamMatchmakingServers(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000034 RID: 52
		public abstract IntPtr GetISteamGenericInterface(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000035 RID: 53
		public abstract ISteamUserStats GetISteamUserStats(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000036 RID: 54
		public abstract ISteamGameServerStats GetISteamGameServerStats(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000037 RID: 55
		public abstract ISteamApps GetISteamApps(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000038 RID: 56
		public abstract ISteamNetworking GetISteamNetworking(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000039 RID: 57
		public abstract ISteamRemoteStorage GetISteamRemoteStorage(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600003A RID: 58
		public abstract ISteamScreenshots GetISteamScreenshots(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600003B RID: 59
		public abstract uint GetIPCCallCount();

		// Token: 0x0600003C RID: 60
		public abstract void SetWarningMessageHook(IntPtr pFunction);

		// Token: 0x0600003D RID: 61
		public abstract bool BShutdownIfAllPipesClosed();

		// Token: 0x0600003E RID: 62
		public abstract ISteamHTTP GetISteamHTTP(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x0600003F RID: 63
		public abstract ISteamController GetISteamController(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000040 RID: 64
		public abstract ISteamUGC GetISteamUGC(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000041 RID: 65
		public abstract ISteamAppList GetISteamAppList(uint hSteamUser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000042 RID: 66
		public abstract ISteamMusic GetISteamMusic(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000043 RID: 67
		public abstract ISteamMusicRemote GetISteamMusicRemote(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000044 RID: 68
		public abstract ISteamHTMLSurface GetISteamHTMLSurface(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000045 RID: 69
		public abstract ISteamInventory GetISteamInventory(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000046 RID: 70
		public abstract ISteamVideo GetISteamVideo(uint hSteamuser, uint hSteamPipe, string pchVersion);

		// Token: 0x06000047 RID: 71
		public abstract ISteamParentalSettings GetISteamParentalSettings(uint hSteamuser, uint hSteamPipe, string pchVersion);
	}
}
