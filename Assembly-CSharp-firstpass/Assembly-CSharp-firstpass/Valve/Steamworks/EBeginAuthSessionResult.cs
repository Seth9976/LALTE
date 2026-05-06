using System;

namespace Valve.Steamworks
{
	// Token: 0x0200008D RID: 141
	public enum EBeginAuthSessionResult
	{
		// Token: 0x04000119 RID: 281
		k_EBeginAuthSessionResultOK,
		// Token: 0x0400011A RID: 282
		k_EBeginAuthSessionResultInvalidTicket,
		// Token: 0x0400011B RID: 283
		k_EBeginAuthSessionResultDuplicateRequest,
		// Token: 0x0400011C RID: 284
		k_EBeginAuthSessionResultInvalidVersion,
		// Token: 0x0400011D RID: 285
		k_EBeginAuthSessionResultGameMismatch,
		// Token: 0x0400011E RID: 286
		k_EBeginAuthSessionResultExpiredTicket
	}
}
