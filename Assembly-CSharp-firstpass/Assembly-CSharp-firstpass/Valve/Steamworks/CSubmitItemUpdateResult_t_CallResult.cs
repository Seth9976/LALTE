using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200005F RID: 95
	public class CSubmitItemUpdateResult_t_CallResult
	{
		// Token: 0x0600065E RID: 1630 RVA: 0x000076A8 File Offset: 0x000058A8
		~CSubmitItemUpdateResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSubmitItemUpdateResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000076E4 File Offset: 0x000058E4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SubmitItemUpdateResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSubmitItemUpdateResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSubmitItemUpdateResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400005C RID: 92
		private ulong m_Handle;
	}
}
