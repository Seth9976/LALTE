using System;

namespace Valve.Steamworks
{
	// Token: 0x020000A4 RID: 164
	public enum ESteamAPICallFailure
	{
		// Token: 0x04000215 RID: 533
		k_ESteamAPICallFailureNone = -1,
		// Token: 0x04000216 RID: 534
		k_ESteamAPICallFailureSteamGone,
		// Token: 0x04000217 RID: 535
		k_ESteamAPICallFailureNetworkFailure,
		// Token: 0x04000218 RID: 536
		k_ESteamAPICallFailureInvalidHandle,
		// Token: 0x04000219 RID: 537
		k_ESteamAPICallFailureMismatchedCallback
	}
}
