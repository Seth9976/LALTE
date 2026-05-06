using System;

namespace Valve.Steamworks
{
	// Token: 0x020000CD RID: 205
	public enum EItemState
	{
		// Token: 0x0400041F RID: 1055
		k_EItemStateNone,
		// Token: 0x04000420 RID: 1056
		k_EItemStateSubscribed,
		// Token: 0x04000421 RID: 1057
		k_EItemStateLegacyItem,
		// Token: 0x04000422 RID: 1058
		k_EItemStateInstalled = 4,
		// Token: 0x04000423 RID: 1059
		k_EItemStateNeedsUpdate = 8,
		// Token: 0x04000424 RID: 1060
		k_EItemStateDownloading = 16,
		// Token: 0x04000425 RID: 1061
		k_EItemStateDownloadPending = 32
	}
}
