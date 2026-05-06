using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200005E RID: 94
	public class CLobbyEnter_t_CallResult
	{
		// Token: 0x0600065B RID: 1627 RVA: 0x00007640 File Offset: 0x00005840
		~CLobbyEnter_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLobbyEnter_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0000767C File Offset: 0x0000587C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LobbyEnter_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLobbyEnter_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLobbyEnter_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400005B RID: 91
		private ulong m_Handle;
	}
}
