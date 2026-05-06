using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000087 RID: 135
	public class CLeaderboardFindResult_t_CallResult
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x000086E8 File Offset: 0x000068E8
		~CLeaderboardFindResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardFindResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00008724 File Offset: 0x00006924
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardFindResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardFindResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLeaderboardFindResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000084 RID: 132
		private ulong m_Handle;
	}
}
