using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000084 RID: 132
	public class CUserStatsReceived_t_CallResult
	{
		// Token: 0x060006CD RID: 1741 RVA: 0x000085B0 File Offset: 0x000067B0
		~CUserStatsReceived_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CUserStatsReceived_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x000085EC File Offset: 0x000067EC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_UserStatsReceived_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CUserStatsReceived_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CUserStatsReceived_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000081 RID: 129
		private ulong m_Handle;
	}
}
