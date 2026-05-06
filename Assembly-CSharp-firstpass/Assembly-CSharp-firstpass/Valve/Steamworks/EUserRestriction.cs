using System;

namespace Valve.Steamworks
{
	// Token: 0x020000A1 RID: 161
	public enum EUserRestriction
	{
		// Token: 0x040001F9 RID: 505
		k_nUserRestrictionNone,
		// Token: 0x040001FA RID: 506
		k_nUserRestrictionUnknown,
		// Token: 0x040001FB RID: 507
		k_nUserRestrictionAnyChat,
		// Token: 0x040001FC RID: 508
		k_nUserRestrictionVoiceChat = 4,
		// Token: 0x040001FD RID: 509
		k_nUserRestrictionGroupChat = 8,
		// Token: 0x040001FE RID: 510
		k_nUserRestrictionRating = 16,
		// Token: 0x040001FF RID: 511
		k_nUserRestrictionGameInvites = 32,
		// Token: 0x04000200 RID: 512
		k_nUserRestrictionTrading = 64
	}
}
