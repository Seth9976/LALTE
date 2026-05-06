using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200007E RID: 126
	public class CLeaderboardUGCSet_t_CallResult
	{
		// Token: 0x060006BB RID: 1723 RVA: 0x00008340 File Offset: 0x00006540
		~CLeaderboardUGCSet_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardUGCSet_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0000837C File Offset: 0x0000657C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardUGCSet_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardUGCSet_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLeaderboardUGCSet_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400007B RID: 123
		private ulong m_Handle;
	}
}
