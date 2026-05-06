using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000056 RID: 86
	public class CLobbyCreated_t_CallResult
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x00007300 File Offset: 0x00005500
		~CLobbyCreated_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLobbyCreated_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0000733C File Offset: 0x0000553C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_LobbyCreated_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CLobbyCreated_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CLobbyCreated_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000053 RID: 83
		private ulong m_Handle;
	}
}
