using System;

namespace Valve.Steamworks
{
	// Token: 0x02000127 RID: 295
	public struct RemoteStorageFileReadAsyncComplete_t
	{
		// Token: 0x0400058D RID: 1421
		public ulong m_hFileReadAsync;

		// Token: 0x0400058E RID: 1422
		public EResult m_eResult;

		// Token: 0x0400058F RID: 1423
		public uint m_nOffset;

		// Token: 0x04000590 RID: 1424
		public uint m_cubRead;
	}
}
