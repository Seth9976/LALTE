using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000145 RID: 325
	public struct SteamUGCDetails_t
	{
		// Token: 0x040005F4 RID: 1524
		public ulong m_nPublishedFileId;

		// Token: 0x040005F5 RID: 1525
		public EResult m_eResult;

		// Token: 0x040005F6 RID: 1526
		public EWorkshopFileType m_eFileType;

		// Token: 0x040005F7 RID: 1527
		public uint m_nCreatorAppID;

		// Token: 0x040005F8 RID: 1528
		public uint m_nConsumerAppID;

		// Token: 0x040005F9 RID: 1529
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
		public string m_rgchTitle;

		// Token: 0x040005FA RID: 1530
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8000)]
		public string m_rgchDescription;

		// Token: 0x040005FB RID: 1531
		public ulong m_ulSteamIDOwner;

		// Token: 0x040005FC RID: 1532
		public uint m_rtimeCreated;

		// Token: 0x040005FD RID: 1533
		public uint m_rtimeUpdated;

		// Token: 0x040005FE RID: 1534
		public uint m_rtimeAddedToUserList;

		// Token: 0x040005FF RID: 1535
		public ERemoteStoragePublishedFileVisibility m_eVisibility;

		// Token: 0x04000600 RID: 1536
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x04000601 RID: 1537
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAcceptedForUse;

		// Token: 0x04000602 RID: 1538
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bTagsTruncated;

		// Token: 0x04000603 RID: 1539
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1025)]
		public string m_rgchTags;

		// Token: 0x04000604 RID: 1540
		public ulong m_hFile;

		// Token: 0x04000605 RID: 1541
		public ulong m_hPreviewFile;

		// Token: 0x04000606 RID: 1542
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_pchFileName;

		// Token: 0x04000607 RID: 1543
		public int m_nFileSize;

		// Token: 0x04000608 RID: 1544
		public int m_nPreviewFileSize;

		// Token: 0x04000609 RID: 1545
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchURL;

		// Token: 0x0400060A RID: 1546
		public uint m_unVotesUp;

		// Token: 0x0400060B RID: 1547
		public uint m_unVotesDown;

		// Token: 0x0400060C RID: 1548
		public float m_flScore;

		// Token: 0x0400060D RID: 1549
		public uint m_unNumChildren;
	}
}
