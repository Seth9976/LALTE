using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000076 RID: 118
	public class CEncryptedAppTicketResponse_t_CallResult
	{
		// Token: 0x060006A3 RID: 1699 RVA: 0x00008000 File Offset: 0x00006200
		~CEncryptedAppTicketResponse_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CEncryptedAppTicketResponse_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0000803C File Offset: 0x0000623C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_EncryptedAppTicketResponse_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CEncryptedAppTicketResponse_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CEncryptedAppTicketResponse_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000073 RID: 115
		private ulong m_Handle;
	}
}
