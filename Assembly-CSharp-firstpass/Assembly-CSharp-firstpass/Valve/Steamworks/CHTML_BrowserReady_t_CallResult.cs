using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000062 RID: 98
	public class CHTML_BrowserReady_t_CallResult
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x000077E0 File Offset: 0x000059E0
		~CHTML_BrowserReady_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CHTML_BrowserReady_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0000781C File Offset: 0x00005A1C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_HTML_BrowserReady_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CHTML_BrowserReady_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CHTML_BrowserReady_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400005F RID: 95
		private ulong m_Handle;
	}
}
