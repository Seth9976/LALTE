using System;

namespace Valve.Steamworks
{
	// Token: 0x020000A3 RID: 163
	public enum EPersonaChange
	{
		// Token: 0x04000206 RID: 518
		k_EPersonaChangeName = 1,
		// Token: 0x04000207 RID: 519
		k_EPersonaChangeStatus,
		// Token: 0x04000208 RID: 520
		k_EPersonaChangeComeOnline = 4,
		// Token: 0x04000209 RID: 521
		k_EPersonaChangeGoneOffline = 8,
		// Token: 0x0400020A RID: 522
		k_EPersonaChangeGamePlayed = 16,
		// Token: 0x0400020B RID: 523
		k_EPersonaChangeGameServer = 32,
		// Token: 0x0400020C RID: 524
		k_EPersonaChangeAvatar = 64,
		// Token: 0x0400020D RID: 525
		k_EPersonaChangeJoinedSource = 128,
		// Token: 0x0400020E RID: 526
		k_EPersonaChangeLeftSource = 256,
		// Token: 0x0400020F RID: 527
		k_EPersonaChangeRelationshipChanged = 512,
		// Token: 0x04000210 RID: 528
		k_EPersonaChangeNameFirstSet = 1024,
		// Token: 0x04000211 RID: 529
		k_EPersonaChangeFacebookInfo = 2048,
		// Token: 0x04000212 RID: 530
		k_EPersonaChangeNickname = 4096,
		// Token: 0x04000213 RID: 531
		k_EPersonaChangeSteamLevel = 8192
	}
}
