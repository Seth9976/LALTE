using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200004F RID: 79
	public class CGSStatsStored_t_CallResult
	{
		// Token: 0x0600062E RID: 1582 RVA: 0x00007028 File Offset: 0x00005228
		~CGSStatsStored_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGSStatsStored_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00007064 File Offset: 0x00005264
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GSStatsStored_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGSStatsStored_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGSStatsStored_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400004C RID: 76
		private ulong m_Handle;
	}
}
