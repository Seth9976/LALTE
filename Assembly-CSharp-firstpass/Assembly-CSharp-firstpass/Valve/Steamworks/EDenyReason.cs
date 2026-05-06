using System;

namespace Valve.Steamworks
{
	// Token: 0x0200008C RID: 140
	public enum EDenyReason
	{
		// Token: 0x04000108 RID: 264
		k_EDenyInvalid,
		// Token: 0x04000109 RID: 265
		k_EDenyInvalidVersion,
		// Token: 0x0400010A RID: 266
		k_EDenyGeneric,
		// Token: 0x0400010B RID: 267
		k_EDenyNotLoggedOn,
		// Token: 0x0400010C RID: 268
		k_EDenyNoLicense,
		// Token: 0x0400010D RID: 269
		k_EDenyCheater,
		// Token: 0x0400010E RID: 270
		k_EDenyLoggedInElseWhere,
		// Token: 0x0400010F RID: 271
		k_EDenyUnknownText,
		// Token: 0x04000110 RID: 272
		k_EDenyIncompatibleAnticheat,
		// Token: 0x04000111 RID: 273
		k_EDenyMemoryCorruption,
		// Token: 0x04000112 RID: 274
		k_EDenyIncompatibleSoftware,
		// Token: 0x04000113 RID: 275
		k_EDenySteamConnectionLost,
		// Token: 0x04000114 RID: 276
		k_EDenySteamConnectionError,
		// Token: 0x04000115 RID: 277
		k_EDenySteamResponseTimedOut,
		// Token: 0x04000116 RID: 278
		k_EDenySteamValidationStalled,
		// Token: 0x04000117 RID: 279
		k_EDenySteamOwnerLeftGuestUser
	}
}
