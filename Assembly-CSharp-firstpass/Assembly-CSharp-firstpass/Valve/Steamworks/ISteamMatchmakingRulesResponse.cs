using System;

namespace Valve.Steamworks
{
	// Token: 0x0200001C RID: 28
	public abstract class ISteamMatchmakingRulesResponse
	{
		// Token: 0x06000107 RID: 263
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000108 RID: 264
		public abstract void RulesResponded(string pchRule, string pchValue);

		// Token: 0x06000109 RID: 265
		public abstract void RulesFailedToRespond();

		// Token: 0x0600010A RID: 266
		public abstract void RulesRefreshComplete();
	}
}
