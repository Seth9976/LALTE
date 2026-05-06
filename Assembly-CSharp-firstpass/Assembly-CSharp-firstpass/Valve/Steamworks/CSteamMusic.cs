using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200003E RID: 62
	public class CSteamMusic : ISteamMusic
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x00004F16 File Offset: 0x00003116
		public CSteamMusic(IntPtr SteamMusic)
		{
			this.m_pSteamMusic = SteamMusic;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00004F25 File Offset: 0x00003125
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamMusic;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00004F2D File Offset: 0x0000312D
		private void CheckIfUsable()
		{
			if (this.m_pSteamMusic == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00004F4C File Offset: 0x0000314C
		public override bool BIsEnabled()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusic_BIsEnabled(this.m_pSteamMusic);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00004F5F File Offset: 0x0000315F
		public override bool BIsPlaying()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusic_BIsPlaying(this.m_pSteamMusic);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00004F72 File Offset: 0x00003172
		public override int GetPlaybackStatus()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusic_GetPlaybackStatus(this.m_pSteamMusic);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00004F85 File Offset: 0x00003185
		public override void Play()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMusic_Play(this.m_pSteamMusic);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00004F98 File Offset: 0x00003198
		public override void Pause()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMusic_Pause(this.m_pSteamMusic);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00004FAB File Offset: 0x000031AB
		public override void PlayPrevious()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMusic_PlayPrevious(this.m_pSteamMusic);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00004FBE File Offset: 0x000031BE
		public override void PlayNext()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMusic_PlayNext(this.m_pSteamMusic);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00004FD1 File Offset: 0x000031D1
		public override void SetVolume(float flVolume)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamMusic_SetVolume(this.m_pSteamMusic, flVolume);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00004FE5 File Offset: 0x000031E5
		public override float GetVolume()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamMusic_GetVolume(this.m_pSteamMusic);
		}

		// Token: 0x0400003B RID: 59
		private IntPtr m_pSteamMusic;
	}
}
