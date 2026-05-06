using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200007C RID: 124
	public class CGetUserItemVoteResult_t_CallResult
	{
		// Token: 0x060006B5 RID: 1717 RVA: 0x00008270 File Offset: 0x00006470
		~CGetUserItemVoteResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGetUserItemVoteResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000082AC File Offset: 0x000064AC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GetUserItemVoteResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGetUserItemVoteResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGetUserItemVoteResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000079 RID: 121
		private ulong m_Handle;
	}
}
