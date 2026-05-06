using System;

namespace Valve.Steamworks
{
	// Token: 0x0200008E RID: 142
	public enum EAuthSessionResponse
	{
		// Token: 0x04000120 RID: 288
		k_EAuthSessionResponseOK,
		// Token: 0x04000121 RID: 289
		k_EAuthSessionResponseUserNotConnectedToSteam,
		// Token: 0x04000122 RID: 290
		k_EAuthSessionResponseNoLicenseOrExpired,
		// Token: 0x04000123 RID: 291
		k_EAuthSessionResponseVACBanned,
		// Token: 0x04000124 RID: 292
		k_EAuthSessionResponseLoggedInElseWhere,
		// Token: 0x04000125 RID: 293
		k_EAuthSessionResponseVACCheckTimedOut,
		// Token: 0x04000126 RID: 294
		k_EAuthSessionResponseAuthTicketCanceled,
		// Token: 0x04000127 RID: 295
		k_EAuthSessionResponseAuthTicketInvalidAlreadyUsed,
		// Token: 0x04000128 RID: 296
		k_EAuthSessionResponseAuthTicketInvalid,
		// Token: 0x04000129 RID: 297
		k_EAuthSessionResponsePublisherIssuedBan
	}
}
