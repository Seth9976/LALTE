using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000072 RID: 114
	public class CRemoveUGCDependencyResult_t_CallResult
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x00007E60 File Offset: 0x00006060
		~CRemoveUGCDependencyResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoveUGCDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00007E9C File Offset: 0x0000609C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoveUGCDependencyResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoveUGCDependencyResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoveUGCDependencyResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400006F RID: 111
		private ulong m_Handle;
	}
}
