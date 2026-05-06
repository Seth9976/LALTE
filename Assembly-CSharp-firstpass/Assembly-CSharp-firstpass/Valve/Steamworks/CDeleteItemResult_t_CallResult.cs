using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000067 RID: 103
	public class CDeleteItemResult_t_CallResult
	{
		// Token: 0x06000676 RID: 1654 RVA: 0x000079E8 File Offset: 0x00005BE8
		~CDeleteItemResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CDeleteItemResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00007A24 File Offset: 0x00005C24
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_DeleteItemResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CDeleteItemResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CDeleteItemResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000064 RID: 100
		private ulong m_Handle;
	}
}
