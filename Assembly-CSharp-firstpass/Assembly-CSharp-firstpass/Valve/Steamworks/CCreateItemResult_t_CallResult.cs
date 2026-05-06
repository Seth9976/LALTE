using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000066 RID: 102
	public class CCreateItemResult_t_CallResult
	{
		// Token: 0x06000673 RID: 1651 RVA: 0x00007980 File Offset: 0x00005B80
		~CCreateItemResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CCreateItemResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000079BC File Offset: 0x00005BBC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_CreateItemResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CCreateItemResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CCreateItemResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000063 RID: 99
		private ulong m_Handle;
	}
}
