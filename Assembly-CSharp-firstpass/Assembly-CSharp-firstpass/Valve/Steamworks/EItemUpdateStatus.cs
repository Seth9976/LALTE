using System;

namespace Valve.Steamworks
{
	// Token: 0x020000CC RID: 204
	public enum EItemUpdateStatus
	{
		// Token: 0x04000418 RID: 1048
		k_EItemUpdateStatusInvalid,
		// Token: 0x04000419 RID: 1049
		k_EItemUpdateStatusPreparingConfig,
		// Token: 0x0400041A RID: 1050
		k_EItemUpdateStatusPreparingContent,
		// Token: 0x0400041B RID: 1051
		k_EItemUpdateStatusUploadingContent,
		// Token: 0x0400041C RID: 1052
		k_EItemUpdateStatusUploadingPreviewFile,
		// Token: 0x0400041D RID: 1053
		k_EItemUpdateStatusCommittingChanges
	}
}
