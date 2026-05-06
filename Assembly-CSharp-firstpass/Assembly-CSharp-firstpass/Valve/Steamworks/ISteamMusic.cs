using System;

namespace Valve.Steamworks
{
	// Token: 0x02000023 RID: 35
	public abstract class ISteamMusic
	{
		// Token: 0x060001C4 RID: 452
		public abstract IntPtr GetIntPtr();

		// Token: 0x060001C5 RID: 453
		public abstract bool BIsEnabled();

		// Token: 0x060001C6 RID: 454
		public abstract bool BIsPlaying();

		// Token: 0x060001C7 RID: 455
		public abstract int GetPlaybackStatus();

		// Token: 0x060001C8 RID: 456
		public abstract void Play();

		// Token: 0x060001C9 RID: 457
		public abstract void Pause();

		// Token: 0x060001CA RID: 458
		public abstract void PlayPrevious();

		// Token: 0x060001CB RID: 459
		public abstract void PlayNext();

		// Token: 0x060001CC RID: 460
		public abstract void SetVolume(float flVolume);

		// Token: 0x060001CD RID: 461
		public abstract float GetVolume();
	}
}
