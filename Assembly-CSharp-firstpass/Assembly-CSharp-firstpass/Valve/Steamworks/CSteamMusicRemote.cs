using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200003F RID: 63
	public class CSteamMusicRemote : ISteamMusicRemote
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x00004FF8 File Offset: 0x000031F8
		public CSteamMusicRemote(IntPtr SteamMusicRemote)
		{
			this.m_pSteamMusicRemote = SteamMusicRemote;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00005007 File Offset: 0x00003207
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMusicRemote;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000500F File Offset: 0x0000320F
		private void CheckIfUsable()
		{
			if (this.m_pSteamMusicRemote == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000502E File Offset: 0x0000322E
		public override bool RegisterSteamMusicRemote(string pchName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_RegisterSteamMusicRemote(this.m_pSteamMusicRemote, pchName);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00005042 File Offset: 0x00003242
		public override bool DeregisterSteamMusicRemote()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_DeregisterSteamMusicRemote(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00005055 File Offset: 0x00003255
		public override bool BIsCurrentMusicRemote()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_BIsCurrentMusicRemote(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00005068 File Offset: 0x00003268
		public override bool BActivationSuccess(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_BActivationSuccess(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000507C File Offset: 0x0000327C
		public override bool SetDisplayName(string pchDisplayName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_SetDisplayName(this.m_pSteamMusicRemote, pchDisplayName);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00005090 File Offset: 0x00003290
		public override bool SetPNGIcon_64x64(IntPtr pvBuffer, uint cbBufferLength)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_SetPNGIcon_64x64(this.m_pSteamMusicRemote, pvBuffer, cbBufferLength);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000050A5 File Offset: 0x000032A5
		public override bool EnablePlayPrevious(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_EnablePlayPrevious(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000050B9 File Offset: 0x000032B9
		public override bool EnablePlayNext(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_EnablePlayNext(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000050CD File Offset: 0x000032CD
		public override bool EnableShuffled(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_EnableShuffled(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000050E1 File Offset: 0x000032E1
		public override bool EnableLooped(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_EnableLooped(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000050F5 File Offset: 0x000032F5
		public override bool EnableQueue(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_EnableQueue(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00005109 File Offset: 0x00003309
		public override bool EnablePlaylists(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_EnablePlaylists(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000511D File Offset: 0x0000331D
		public override bool UpdatePlaybackStatus(int nStatus)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdatePlaybackStatus(this.m_pSteamMusicRemote, nStatus);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00005131 File Offset: 0x00003331
		public override bool UpdateShuffled(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdateShuffled(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00005145 File Offset: 0x00003345
		public override bool UpdateLooped(bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdateLooped(this.m_pSteamMusicRemote, bValue);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00005159 File Offset: 0x00003359
		public override bool UpdateVolume(float flValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdateVolume(this.m_pSteamMusicRemote, flValue);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000516D File Offset: 0x0000336D
		public override bool CurrentEntryWillChange()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_CurrentEntryWillChange(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00005180 File Offset: 0x00003380
		public override bool CurrentEntryIsAvailable(bool bAvailable)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_CurrentEntryIsAvailable(this.m_pSteamMusicRemote, bAvailable);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00005194 File Offset: 0x00003394
		public override bool UpdateCurrentEntryText(string pchText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdateCurrentEntryText(this.m_pSteamMusicRemote, pchText);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000051A8 File Offset: 0x000033A8
		public override bool UpdateCurrentEntryElapsedSeconds(int nValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds(this.m_pSteamMusicRemote, nValue);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000051BC File Offset: 0x000033BC
		public override bool UpdateCurrentEntryCoverArt(IntPtr pvBuffer, uint cbBufferLength)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_UpdateCurrentEntryCoverArt(this.m_pSteamMusicRemote, pvBuffer, cbBufferLength);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000051D1 File Offset: 0x000033D1
		public override bool CurrentEntryDidChange()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_CurrentEntryDidChange(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000051E4 File Offset: 0x000033E4
		public override bool QueueWillChange()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_QueueWillChange(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000051F7 File Offset: 0x000033F7
		public override bool ResetQueueEntries()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_ResetQueueEntries(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0000520A File Offset: 0x0000340A
		public override bool SetQueueEntry(int nID, int nPosition, string pchEntryText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_SetQueueEntry(this.m_pSteamMusicRemote, nID, nPosition, pchEntryText);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00005220 File Offset: 0x00003420
		public override bool SetCurrentQueueEntry(int nID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_SetCurrentQueueEntry(this.m_pSteamMusicRemote, nID);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00005234 File Offset: 0x00003434
		public override bool QueueDidChange()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_QueueDidChange(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00005247 File Offset: 0x00003447
		public override bool PlaylistWillChange()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_PlaylistWillChange(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000525A File Offset: 0x0000345A
		public override bool ResetPlaylistEntries()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_ResetPlaylistEntries(this.m_pSteamMusicRemote);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000526D File Offset: 0x0000346D
		public override bool SetPlaylistEntry(int nID, int nPosition, string pchEntryText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_SetPlaylistEntry(this.m_pSteamMusicRemote, nID, nPosition, pchEntryText);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00005283 File Offset: 0x00003483
		public override bool SetCurrentPlaylistEntry(int nID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_SetCurrentPlaylistEntry(this.m_pSteamMusicRemote, nID);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00005297 File Offset: 0x00003497
		public override bool PlaylistDidChange()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusicRemote_PlaylistDidChange(this.m_pSteamMusicRemote);
		}

		// Token: 0x0400003C RID: 60
		private IntPtr m_pSteamMusicRemote;
	}
}
