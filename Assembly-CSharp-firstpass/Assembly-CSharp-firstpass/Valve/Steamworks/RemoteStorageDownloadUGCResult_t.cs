using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000118 RID: 280
	public struct RemoteStorageDownloadUGCResult_t
	{
		// Token: 0x04000547 RID: 1351
		public EResult m_eResult;

		// Token: 0x04000548 RID: 1352
		public ulong m_hFile;

		// Token: 0x04000549 RID: 1353
		public uint m_nAppID;

		// Token: 0x0400054A RID: 1354
		public int m_nSizeInBytes;

		// Token: 0x0400054B RID: 1355
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_pchFileName;

		// Token: 0x0400054C RID: 1356
		public ulong m_ulSteamIDOwner;
	}
}
