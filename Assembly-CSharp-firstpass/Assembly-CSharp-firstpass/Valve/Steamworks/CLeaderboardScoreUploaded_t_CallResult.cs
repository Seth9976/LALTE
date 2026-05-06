using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200006B RID: 107
	public class CLeaderboardScoreUploaded_t_CallResult
	{
		// Token: 0x06000682 RID: 1666 RVA: 0x00007B88 File Offset: 0x00005D88
		~CLeaderboardScoreUploaded_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardScoreUploaded_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardScoreUploaded_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardScoreUploaded_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLeaderboardScoreUploaded_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000068 RID: 104
		private ulong m_Handle;
	}
}
