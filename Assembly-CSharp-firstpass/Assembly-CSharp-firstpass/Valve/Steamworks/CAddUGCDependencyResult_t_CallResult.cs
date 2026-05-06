using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200005A RID: 90
	public class CAddUGCDependencyResult_t_CallResult
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x000074A0 File Offset: 0x000056A0
		~CAddUGCDependencyResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CAddUGCDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x000074DC File Offset: 0x000056DC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_AddUGCDependencyResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CAddUGCDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CAddUGCDependencyResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000057 RID: 87
		private ulong m_Handle;
	}
}
