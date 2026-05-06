using System;

namespace Valve.Steamworks
{
	// Token: 0x020000DD RID: 221
	public struct ClientGameServerDeny_t
	{
		// Token: 0x04000497 RID: 1175
		public uint m_uAppID;

		// Token: 0x04000498 RID: 1176
		public uint m_unGameServerIP;

		// Token: 0x04000499 RID: 1177
		public char m_usGameServerPort;

		// Token: 0x0400049A RID: 1178
		public char m_bSecure;

		// Token: 0x0400049B RID: 1179
		public uint m_uReason;
	}
}
