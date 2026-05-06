using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000060 RID: 96
	public class CNumberOfCurrentPlayers_t_CallResult
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x00007710 File Offset: 0x00005910
		~CNumberOfCurrentPlayers_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CNumberOfCurrentPlayers_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0000774C File Offset: 0x0000594C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_NumberOfCurrentPlayers_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CNumberOfCurrentPlayers_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CNumberOfCurrentPlayers_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400005D RID: 93
		private ulong m_Handle;
	}
}
