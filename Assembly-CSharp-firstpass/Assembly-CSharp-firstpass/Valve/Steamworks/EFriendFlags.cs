using System;

namespace Valve.Steamworks
{
	// Token: 0x020000A0 RID: 160
	public enum EFriendFlags
	{
		// Token: 0x040001EC RID: 492
		k_EFriendFlagNone,
		// Token: 0x040001ED RID: 493
		k_EFriendFlagBlocked,
		// Token: 0x040001EE RID: 494
		k_EFriendFlagFriendshipRequested,
		// Token: 0x040001EF RID: 495
		k_EFriendFlagImmediate = 4,
		// Token: 0x040001F0 RID: 496
		k_EFriendFlagClanMember = 8,
		// Token: 0x040001F1 RID: 497
		k_EFriendFlagOnGameServer = 16,
		// Token: 0x040001F2 RID: 498
		k_EFriendFlagRequestingFriendship = 128,
		// Token: 0x040001F3 RID: 499
		k_EFriendFlagRequestingInfo = 256,
		// Token: 0x040001F4 RID: 500
		k_EFriendFlagIgnored = 512,
		// Token: 0x040001F5 RID: 501
		k_EFriendFlagIgnoredFriend = 1024,
		// Token: 0x040001F6 RID: 502
		k_EFriendFlagChatMember = 4096,
		// Token: 0x040001F7 RID: 503
		k_EFriendFlagAll = 65535
	}
}
