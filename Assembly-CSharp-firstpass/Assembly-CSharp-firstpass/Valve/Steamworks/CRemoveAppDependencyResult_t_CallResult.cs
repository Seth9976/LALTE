using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000083 RID: 131
	public class CRemoveAppDependencyResult_t_CallResult
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x00008548 File Offset: 0x00006748
		~CRemoveAppDependencyResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoveAppDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00008584 File Offset: 0x00006784
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoveAppDependencyResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoveAppDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoveAppDependencyResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000080 RID: 128
		private ulong m_Handle;
	}
}
