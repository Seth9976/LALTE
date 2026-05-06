using System;

namespace Valve.Steamworks
{
	// Token: 0x0200011B RID: 283
	public struct RemoteStorageGetPublishedItemVoteDetailsResult_t
	{
		// Token: 0x04000569 RID: 1385
		public EResult m_eResult;

		// Token: 0x0400056A RID: 1386
		public ulong m_unPublishedFileId;

		// Token: 0x0400056B RID: 1387
		public int m_nVotesFor;

		// Token: 0x0400056C RID: 1388
		public int m_nVotesAgainst;

		// Token: 0x0400056D RID: 1389
		public int m_nReports;

		// Token: 0x0400056E RID: 1390
		public float m_fScore;
	}
}
