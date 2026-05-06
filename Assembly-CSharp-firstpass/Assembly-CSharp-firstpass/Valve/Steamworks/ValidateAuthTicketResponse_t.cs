using System;

namespace Valve.Steamworks
{
	// Token: 0x020000DE RID: 222
	public struct ValidateAuthTicketResponse_t
	{
		// Token: 0x0400049C RID: 1180
		public ulong m_SteamID;

		// Token: 0x0400049D RID: 1181
		public EAuthSessionResponse m_eAuthSessionResponse;

		// Token: 0x0400049E RID: 1182
		public ulong m_OwnerSteamID;
	}
}
