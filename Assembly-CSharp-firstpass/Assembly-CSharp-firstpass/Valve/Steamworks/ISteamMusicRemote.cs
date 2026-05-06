using System;

namespace Valve.Steamworks
{
	// Token: 0x02000024 RID: 36
	public abstract class ISteamMusicRemote
	{
		// Token: 0x060001CF RID: 463
		public abstract IntPtr GetIntPtr();

		// Token: 0x060001D0 RID: 464
		public abstract bool RegisterSteamMusicRemote(string pchName);

		// Token: 0x060001D1 RID: 465
		public abstract bool DeregisterSteamMusicRemote();

		// Token: 0x060001D2 RID: 466
		public abstract bool BIsCurrentMusicRemote();

		// Token: 0x060001D3 RID: 467
		public abstract bool BActivationSuccess(bool bValue);

		// Token: 0x060001D4 RID: 468
		public abstract bool SetDisplayName(string pchDisplayName);

		// Token: 0x060001D5 RID: 469
		public abstract bool SetPNGIcon_64x64(IntPtr pvBuffer, uint cbBufferLength);

		// Token: 0x060001D6 RID: 470
		public abstract bool EnablePlayPrevious(bool bValue);

		// Token: 0x060001D7 RID: 471
		public abstract bool EnablePlayNext(bool bValue);

		// Token: 0x060001D8 RID: 472
		public abstract bool EnableShuffled(bool bValue);

		// Token: 0x060001D9 RID: 473
		public abstract bool EnableLooped(bool bValue);

		// Token: 0x060001DA RID: 474
		public abstract bool EnableQueue(bool bValue);

		// Token: 0x060001DB RID: 475
		public abstract bool EnablePlaylists(bool bValue);

		// Token: 0x060001DC RID: 476
		public abstract bool UpdatePlaybackStatus(int nStatus);

		// Token: 0x060001DD RID: 477
		public abstract bool UpdateShuffled(bool bValue);

		// Token: 0x060001DE RID: 478
		public abstract bool UpdateLooped(bool bValue);

		// Token: 0x060001DF RID: 479
		public abstract bool UpdateVolume(float flValue);

		// Token: 0x060001E0 RID: 480
		public abstract bool CurrentEntryWillChange();

		// Token: 0x060001E1 RID: 481
		public abstract bool CurrentEntryIsAvailable(bool bAvailable);

		// Token: 0x060001E2 RID: 482
		public abstract bool UpdateCurrentEntryText(string pchText);

		// Token: 0x060001E3 RID: 483
		public abstract bool UpdateCurrentEntryElapsedSeconds(int nValue);

		// Token: 0x060001E4 RID: 484
		public abstract bool UpdateCurrentEntryCoverArt(IntPtr pvBuffer, uint cbBufferLength);

		// Token: 0x060001E5 RID: 485
		public abstract bool CurrentEntryDidChange();

		// Token: 0x060001E6 RID: 486
		public abstract bool QueueWillChange();

		// Token: 0x060001E7 RID: 487
		public abstract bool ResetQueueEntries();

		// Token: 0x060001E8 RID: 488
		public abstract bool SetQueueEntry(int nID, int nPosition, string pchEntryText);

		// Token: 0x060001E9 RID: 489
		public abstract bool SetCurrentQueueEntry(int nID);

		// Token: 0x060001EA RID: 490
		public abstract bool QueueDidChange();

		// Token: 0x060001EB RID: 491
		public abstract bool PlaylistWillChange();

		// Token: 0x060001EC RID: 492
		public abstract bool ResetPlaylistEntries();

		// Token: 0x060001ED RID: 493
		public abstract bool SetPlaylistEntry(int nID, int nPosition, string pchEntryText);

		// Token: 0x060001EE RID: 494
		public abstract bool SetCurrentPlaylistEntry(int nID);

		// Token: 0x060001EF RID: 495
		public abstract bool PlaylistDidChange();
	}
}
