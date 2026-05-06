using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200006D RID: 109
	public class CGlobalStatsReceived_t_CallResult
	{
		// Token: 0x06000688 RID: 1672 RVA: 0x00007C58 File Offset: 0x00005E58
		~CGlobalStatsReceived_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGlobalStatsReceived_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00007C94 File Offset: 0x00005E94
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GlobalStatsReceived_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGlobalStatsReceived_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGlobalStatsReceived_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400006A RID: 106
		private ulong m_Handle;
	}
}
