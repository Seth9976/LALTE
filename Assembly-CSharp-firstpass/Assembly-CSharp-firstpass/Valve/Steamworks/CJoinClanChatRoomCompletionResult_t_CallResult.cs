using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000086 RID: 134
	public class CJoinClanChatRoomCompletionResult_t_CallResult
	{
		// Token: 0x060006D3 RID: 1747 RVA: 0x00008680 File Offset: 0x00006880
		~CJoinClanChatRoomCompletionResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CJoinClanChatRoomCompletionResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000086BC File Offset: 0x000068BC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_JoinClanChatRoomCompletionResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CJoinClanChatRoomCompletionResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CJoinClanChatRoomCompletionResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000083 RID: 131
		private ulong m_Handle;
	}
}
