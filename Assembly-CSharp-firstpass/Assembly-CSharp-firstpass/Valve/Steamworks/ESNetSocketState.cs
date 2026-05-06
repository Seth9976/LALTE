using System;

namespace Valve.Steamworks
{
	// Token: 0x020000BC RID: 188
	public enum ESNetSocketState
	{
		// Token: 0x0400029C RID: 668
		k_ESNetSocketStateInvalid,
		// Token: 0x0400029D RID: 669
		k_ESNetSocketStateConnected,
		// Token: 0x0400029E RID: 670
		k_ESNetSocketStateInitiated = 10,
		// Token: 0x0400029F RID: 671
		k_ESNetSocketStateLocalCandidatesFound,
		// Token: 0x040002A0 RID: 672
		k_ESNetSocketStateReceivedRemoteCandidates,
		// Token: 0x040002A1 RID: 673
		k_ESNetSocketStateChallengeHandshake = 15,
		// Token: 0x040002A2 RID: 674
		k_ESNetSocketStateDisconnecting = 21,
		// Token: 0x040002A3 RID: 675
		k_ESNetSocketStateLocalDisconnect,
		// Token: 0x040002A4 RID: 676
		k_ESNetSocketStateTimeoutDuringConnect,
		// Token: 0x040002A5 RID: 677
		k_ESNetSocketStateRemoteEndDisconnected,
		// Token: 0x040002A6 RID: 678
		k_ESNetSocketStateConnectionBroken
	}
}
