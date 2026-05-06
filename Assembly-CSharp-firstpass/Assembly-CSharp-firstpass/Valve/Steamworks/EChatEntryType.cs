using System;

namespace Valve.Steamworks
{
	// Token: 0x02000095 RID: 149
	public enum EChatEntryType
	{
		// Token: 0x04000173 RID: 371
		k_EChatEntryTypeInvalid,
		// Token: 0x04000174 RID: 372
		k_EChatEntryTypeChatMsg,
		// Token: 0x04000175 RID: 373
		k_EChatEntryTypeTyping,
		// Token: 0x04000176 RID: 374
		k_EChatEntryTypeInviteGame,
		// Token: 0x04000177 RID: 375
		k_EChatEntryTypeEmote,
		// Token: 0x04000178 RID: 376
		k_EChatEntryTypeLeftConversation = 6,
		// Token: 0x04000179 RID: 377
		k_EChatEntryTypeEntered,
		// Token: 0x0400017A RID: 378
		k_EChatEntryTypeWasKicked,
		// Token: 0x0400017B RID: 379
		k_EChatEntryTypeWasBanned,
		// Token: 0x0400017C RID: 380
		k_EChatEntryTypeDisconnected,
		// Token: 0x0400017D RID: 381
		k_EChatEntryTypeHistoricalChat,
		// Token: 0x0400017E RID: 382
		k_EChatEntryTypeLinkBlocked = 14
	}
}
