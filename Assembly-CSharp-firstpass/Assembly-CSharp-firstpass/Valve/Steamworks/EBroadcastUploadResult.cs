using System;

namespace Valve.Steamworks
{
	// Token: 0x0200009A RID: 154
	public enum EBroadcastUploadResult
	{
		// Token: 0x0400019E RID: 414
		k_EBroadcastUploadResultNone,
		// Token: 0x0400019F RID: 415
		k_EBroadcastUploadResultOK,
		// Token: 0x040001A0 RID: 416
		k_EBroadcastUploadResultInitFailed,
		// Token: 0x040001A1 RID: 417
		k_EBroadcastUploadResultFrameFailed,
		// Token: 0x040001A2 RID: 418
		k_EBroadcastUploadResultTimeout,
		// Token: 0x040001A3 RID: 419
		k_EBroadcastUploadResultBandwidthExceeded,
		// Token: 0x040001A4 RID: 420
		k_EBroadcastUploadResultLowFPS,
		// Token: 0x040001A5 RID: 421
		k_EBroadcastUploadResultMissingKeyFrames,
		// Token: 0x040001A6 RID: 422
		k_EBroadcastUploadResultNoConnection,
		// Token: 0x040001A7 RID: 423
		k_EBroadcastUploadResultRelayFailed,
		// Token: 0x040001A8 RID: 424
		k_EBroadcastUploadResultSettingsChanged,
		// Token: 0x040001A9 RID: 425
		k_EBroadcastUploadResultMissingAudio,
		// Token: 0x040001AA RID: 426
		k_EBroadcastUploadResultTooFarBehind,
		// Token: 0x040001AB RID: 427
		k_EBroadcastUploadResultTranscodeBehind
	}
}
