using System;

namespace Valve.Steamworks
{
	// Token: 0x0200013A RID: 314
	public struct P2PSessionState_t
	{
		// Token: 0x040005C8 RID: 1480
		public byte m_bConnectionActive;

		// Token: 0x040005C9 RID: 1481
		public byte m_bConnecting;

		// Token: 0x040005CA RID: 1482
		public byte m_eP2PSessionError;

		// Token: 0x040005CB RID: 1483
		public byte m_bUsingRelay;

		// Token: 0x040005CC RID: 1484
		public int m_nBytesQueuedForSend;

		// Token: 0x040005CD RID: 1485
		public int m_nPacketsQueuedForSend;

		// Token: 0x040005CE RID: 1486
		public uint m_nRemoteIP;

		// Token: 0x040005CF RID: 1487
		public char m_nRemotePort;
	}
}
