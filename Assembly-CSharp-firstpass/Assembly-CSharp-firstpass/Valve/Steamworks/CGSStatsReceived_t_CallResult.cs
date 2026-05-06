using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000061 RID: 97
	public class CGSStatsReceived_t_CallResult
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x00007778 File Offset: 0x00005978
		~CGSStatsReceived_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGSStatsReceived_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000077B4 File Offset: 0x000059B4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GSStatsReceived_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGSStatsReceived_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGSStatsReceived_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400005E RID: 94
		private ulong m_Handle;
	}
}
