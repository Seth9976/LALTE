using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000119 RID: 281
	public struct RemoteStorageGetPublishedFileDetailsResult_t
	{
		// Token: 0x0400054D RID: 1357
		public EResult m_eResult;

		// Token: 0x0400054E RID: 1358
		public ulong m_nPublishedFileId;

		// Token: 0x0400054F RID: 1359
		public uint m_nCreatorAppID;

		// Token: 0x04000550 RID: 1360
		public uint m_nConsumerAppID;

		// Token: 0x04000551 RID: 1361
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
		public string m_rgchTitle;

		// Token: 0x04000552 RID: 1362
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8000)]
		public string m_rgchDescription;

		// Token: 0x04000553 RID: 1363
		public ulong m_hFile;

		// Token: 0x04000554 RID: 1364
		public ulong m_hPreviewFile;

		// Token: 0x04000555 RID: 1365
		public ulong m_ulSteamIDOwner;

		// Token: 0x04000556 RID: 1366
		public uint m_rtimeCreated;

		// Token: 0x04000557 RID: 1367
		public uint m_rtimeUpdated;

		// Token: 0x04000558 RID: 1368
		public ERemoteStoragePublishedFileVisibility m_eVisibility;

		// Token: 0x04000559 RID: 1369
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x0400055A RID: 1370
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1025)]
		public string m_rgchTags;

		// Token: 0x0400055B RID: 1371
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bTagsTruncated;

		// Token: 0x0400055C RID: 1372
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_pchFileName;

		// Token: 0x0400055D RID: 1373
		public int m_nFileSize;

		// Token: 0x0400055E RID: 1374
		public int m_nPreviewFileSize;

		// Token: 0x0400055F RID: 1375
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchURL;

		// Token: 0x04000560 RID: 1376
		public EWorkshopFileType m_eFileType;

		// Token: 0x04000561 RID: 1377
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAcceptedForUse;
	}
}
