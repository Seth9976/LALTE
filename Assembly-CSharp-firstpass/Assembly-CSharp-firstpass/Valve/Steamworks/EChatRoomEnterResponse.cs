using System;

namespace Valve.Steamworks
{
	// Token: 0x02000096 RID: 150
	public enum EChatRoomEnterResponse
	{
		// Token: 0x04000180 RID: 384
		k_EChatRoomEnterResponseSuccess = 1,
		// Token: 0x04000181 RID: 385
		k_EChatRoomEnterResponseDoesntExist,
		// Token: 0x04000182 RID: 386
		k_EChatRoomEnterResponseNotAllowed,
		// Token: 0x04000183 RID: 387
		k_EChatRoomEnterResponseFull,
		// Token: 0x04000184 RID: 388
		k_EChatRoomEnterResponseError,
		// Token: 0x04000185 RID: 389
		k_EChatRoomEnterResponseBanned,
		// Token: 0x04000186 RID: 390
		k_EChatRoomEnterResponseLimited,
		// Token: 0x04000187 RID: 391
		k_EChatRoomEnterResponseClanDisabled,
		// Token: 0x04000188 RID: 392
		k_EChatRoomEnterResponseCommunityBan,
		// Token: 0x04000189 RID: 393
		k_EChatRoomEnterResponseMemberBlockedYou,
		// Token: 0x0400018A RID: 394
		k_EChatRoomEnterResponseYouBlockedMember,
		// Token: 0x0400018B RID: 395
		k_EChatRoomEnterResponseRatelimitExceeded = 15
	}
}
