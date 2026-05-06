using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000053 RID: 83
	public class CLobbyMatchList_t_CallResult
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x000071C8 File Offset: 0x000053C8
		~CLobbyMatchList_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLobbyMatchList_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00007204 File Offset: 0x00005404
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LobbyMatchList_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLobbyMatchList_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLobbyMatchList_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000050 RID: 80
		private ulong m_Handle;
	}
}
