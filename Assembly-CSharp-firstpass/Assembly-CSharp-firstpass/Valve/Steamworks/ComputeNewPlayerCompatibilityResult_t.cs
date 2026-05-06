using System;

namespace Valve.Steamworks
{
	// Token: 0x02000181 RID: 385
	public struct ComputeNewPlayerCompatibilityResult_t
	{
		// Token: 0x040006D7 RID: 1751
		public EResult m_eResult;

		// Token: 0x040006D8 RID: 1752
		public int m_cPlayersThatDontLikeCandidate;

		// Token: 0x040006D9 RID: 1753
		public int m_cPlayersThatCandidateDoesntLike;

		// Token: 0x040006DA RID: 1754
		public int m_cClanPlayersThatDontLikeCandidate;

		// Token: 0x040006DB RID: 1755
		public ulong m_SteamIDCandidate;
	}
}
