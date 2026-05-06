using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000082 RID: 130
	public class CSetPersonaNameResponse_t_CallResult
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x000084E0 File Offset: 0x000066E0
		~CSetPersonaNameResponse_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSetPersonaNameResponse_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0000851C File Offset: 0x0000671C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SetPersonaNameResponse_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSetPersonaNameResponse_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSetPersonaNameResponse_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400007F RID: 127
		private ulong m_Handle;
	}
}
