using System;

namespace Valve.Steamworks
{
	// Token: 0x0200008B RID: 139
	public enum EVoiceResult
	{
		// Token: 0x040000FD RID: 253
		k_EVoiceResultOK,
		// Token: 0x040000FE RID: 254
		k_EVoiceResultNotInitialized,
		// Token: 0x040000FF RID: 255
		k_EVoiceResultNotRecording,
		// Token: 0x04000100 RID: 256
		k_EVoiceResultNoData,
		// Token: 0x04000101 RID: 257
		k_EVoiceResultBufferTooSmall,
		// Token: 0x04000102 RID: 258
		k_EVoiceResultDataCorrupted,
		// Token: 0x04000103 RID: 259
		k_EVoiceResultRestricted,
		// Token: 0x04000104 RID: 260
		k_EVoiceResultUnsupportedCodec,
		// Token: 0x04000105 RID: 261
		k_EVoiceResultReceiverOutOfDate,
		// Token: 0x04000106 RID: 262
		k_EVoiceResultReceiverDidNotAnswer
	}
}
