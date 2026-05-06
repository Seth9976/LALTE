using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000068 RID: 104
	public class CSetUserItemVoteResult_t_CallResult
	{
		// Token: 0x06000679 RID: 1657 RVA: 0x00007A50 File Offset: 0x00005C50
		~CSetUserItemVoteResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSetUserItemVoteResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00007A8C File Offset: 0x00005C8C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SetUserItemVoteResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSetUserItemVoteResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSetUserItemVoteResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000065 RID: 101
		private ulong m_Handle;
	}
}
