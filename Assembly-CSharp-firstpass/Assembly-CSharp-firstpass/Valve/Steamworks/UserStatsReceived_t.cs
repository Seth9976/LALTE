using System;

namespace Valve.Steamworks
{
	// Token: 0x02000129 RID: 297
	public struct UserStatsReceived_t
	{
		// Token: 0x04000596 RID: 1430
		public const int k_iCallback = 1101;

		// Token: 0x04000597 RID: 1431
		public ulong m_nGameID;

		// Token: 0x04000598 RID: 1432
		public EResult m_eResult;

		// Token: 0x04000599 RID: 1433
		public ulong m_steamIDUser;
	}
}
