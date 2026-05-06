using System;

namespace Valve.Steamworks
{
	// Token: 0x02000022 RID: 34
	public abstract class ISteamScreenshots
	{
		// Token: 0x060001B9 RID: 441
		public abstract IntPtr GetIntPtr();

		// Token: 0x060001BA RID: 442
		public abstract uint WriteScreenshot(IntPtr pubRGB, uint cubRGB, int nWidth, int nHeight);

		// Token: 0x060001BB RID: 443
		public abstract uint AddScreenshotToLibrary(string pchFilename, string pchThumbnailFilename, int nWidth, int nHeight);

		// Token: 0x060001BC RID: 444
		public abstract void TriggerScreenshot();

		// Token: 0x060001BD RID: 445
		public abstract void HookScreenshots(bool bHook);

		// Token: 0x060001BE RID: 446
		public abstract bool SetLocation(uint hScreenshot, string pchLocation);

		// Token: 0x060001BF RID: 447
		public abstract bool TagUser(uint hScreenshot, ulong steamID);

		// Token: 0x060001C0 RID: 448
		public abstract bool TagPublishedFile(uint hScreenshot, ulong unPublishedFileID);

		// Token: 0x060001C1 RID: 449
		public abstract bool IsScreenshotsHooked();

		// Token: 0x060001C2 RID: 450
		public abstract uint AddVRScreenshotToLibrary(uint eType, string pchFilename, string pchVRFilename);
	}
}
