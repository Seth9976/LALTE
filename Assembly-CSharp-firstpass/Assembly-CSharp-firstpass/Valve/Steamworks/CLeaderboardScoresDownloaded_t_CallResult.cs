using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000063 RID: 99
	public class CLeaderboardScoresDownloaded_t_CallResult
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x00007848 File Offset: 0x00005A48
		~CLeaderboardScoresDownloaded_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardScoresDownloaded_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00007884 File Offset: 0x00005A84
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LeaderboardScoresDownloaded_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLeaderboardScoresDownloaded_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLeaderboardScoresDownloaded_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000060 RID: 96
		private ulong m_Handle;
	}
}
