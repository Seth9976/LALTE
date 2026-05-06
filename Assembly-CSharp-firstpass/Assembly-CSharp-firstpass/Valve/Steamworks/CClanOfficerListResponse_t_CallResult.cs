using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200006F RID: 111
	public class CClanOfficerListResponse_t_CallResult
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x00007D28 File Offset: 0x00005F28
		~CClanOfficerListResponse_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CClanOfficerListResponse_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00007D64 File Offset: 0x00005F64
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_ClanOfficerListResponse_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CClanOfficerListResponse_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CClanOfficerListResponse_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400006C RID: 108
		private ulong m_Handle;
	}
}
