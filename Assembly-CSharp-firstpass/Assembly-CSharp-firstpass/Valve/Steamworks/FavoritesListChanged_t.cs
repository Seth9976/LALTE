using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000FF RID: 255
	public struct FavoritesListChanged_t
	{
		// Token: 0x040004FA RID: 1274
		public uint m_nIP;

		// Token: 0x040004FB RID: 1275
		public uint m_nQueryPort;

		// Token: 0x040004FC RID: 1276
		public uint m_nConnPort;

		// Token: 0x040004FD RID: 1277
		public uint m_nAppID;

		// Token: 0x040004FE RID: 1278
		public uint m_nFlags;

		// Token: 0x040004FF RID: 1279
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAdd;

		// Token: 0x04000500 RID: 1280
		public uint m_unAccountId;
	}
}
