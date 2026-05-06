using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000073 RID: 115
	public class CGSReputation_t_CallResult
	{
		// Token: 0x0600069A RID: 1690 RVA: 0x00007EC8 File Offset: 0x000060C8
		~CGSReputation_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGSReputation_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00007F04 File Offset: 0x00006104
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GSReputation_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGSReputation_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGSReputation_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000070 RID: 112
		private ulong m_Handle;
	}
}
