using System;

namespace Valve.Steamworks
{
	// Token: 0x0200012E RID: 302
	public struct LeaderboardScoreUploaded_t
	{
		// Token: 0x040005A7 RID: 1447
		public byte m_bSuccess;

		// Token: 0x040005A8 RID: 1448
		public ulong m_hSteamLeaderboard;

		// Token: 0x040005A9 RID: 1449
		public int m_nScore;

		// Token: 0x040005AA RID: 1450
		public byte m_bScoreChanged;

		// Token: 0x040005AB RID: 1451
		public int m_nGlobalRankNew;

		// Token: 0x040005AC RID: 1452
		public int m_nGlobalRankPrevious;
	}
}
