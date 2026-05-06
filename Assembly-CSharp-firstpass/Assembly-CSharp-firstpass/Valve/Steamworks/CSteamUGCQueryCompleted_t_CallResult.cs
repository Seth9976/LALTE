using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200005C RID: 92
	public class CSteamUGCQueryCompleted_t_CallResult
	{
		// Token: 0x06000655 RID: 1621 RVA: 0x00007570 File Offset: 0x00005770
		~CSteamUGCQueryCompleted_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamUGCQueryCompleted_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x000075AC File Offset: 0x000057AC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamUGCQueryCompleted_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamUGCQueryCompleted_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSteamUGCQueryCompleted_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000059 RID: 89
		private ulong m_Handle;
	}
}
