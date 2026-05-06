using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000080 RID: 128
	public class CGetAppDependenciesResult_t_CallResult
	{
		// Token: 0x060006C1 RID: 1729 RVA: 0x00008410 File Offset: 0x00006610
		~CGetAppDependenciesResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGetAppDependenciesResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0000844C File Offset: 0x0000664C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GetAppDependenciesResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGetAppDependenciesResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGetAppDependenciesResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400007D RID: 125
		private ulong m_Handle;
	}
}
