using System;

namespace Valve.Steamworks
{
	// Token: 0x020000DA RID: 218
	public struct CallbackMsg_t
	{
		// Token: 0x04000490 RID: 1168
		public uint m_hSteamUser;

		// Token: 0x04000491 RID: 1169
		public int m_iCallback;

		// Token: 0x04000492 RID: 1170
		public IntPtr m_pubParam;

		// Token: 0x04000493 RID: 1171
		public int m_cubParam;
	}
}
