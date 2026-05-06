using System;

namespace Valve.Steamworks
{
	// Token: 0x0200013D RID: 317
	public struct SocketStatusCallback_t
	{
		// Token: 0x040005D3 RID: 1491
		public uint m_hSocket;

		// Token: 0x040005D4 RID: 1492
		public uint m_hListenSocket;

		// Token: 0x040005D5 RID: 1493
		public ulong m_steamIDRemote;

		// Token: 0x040005D6 RID: 1494
		public int m_eSNetSocketState;
	}
}
