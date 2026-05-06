using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000075 RID: 117
	public class CAddAppDependencyResult_t_CallResult
	{
		// Token: 0x060006A0 RID: 1696 RVA: 0x00007F98 File Offset: 0x00006198
		~CAddAppDependencyResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CAddAppDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00007FD4 File Offset: 0x000061D4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_AddAppDependencyResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CAddAppDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CAddAppDependencyResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000072 RID: 114
		private ulong m_Handle;
	}
}
