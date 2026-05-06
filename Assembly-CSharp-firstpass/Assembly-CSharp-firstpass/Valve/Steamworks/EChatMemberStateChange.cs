using System;

namespace Valve.Steamworks
{
	// Token: 0x020000AC RID: 172
	public enum EChatMemberStateChange
	{
		// Token: 0x0400023C RID: 572
		k_EChatMemberStateChangeEntered = 1,
		// Token: 0x0400023D RID: 573
		k_EChatMemberStateChangeLeft,
		// Token: 0x0400023E RID: 574
		k_EChatMemberStateChangeDisconnected = 4,
		// Token: 0x0400023F RID: 575
		k_EChatMemberStateChangeKicked = 8,
		// Token: 0x04000240 RID: 576
		k_EChatMemberStateChangeBanned = 16
	}
}
