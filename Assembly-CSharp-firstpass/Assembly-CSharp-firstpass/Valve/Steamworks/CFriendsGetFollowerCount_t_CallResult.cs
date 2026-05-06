using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000051 RID: 81
	public class CFriendsGetFollowerCount_t_CallResult
	{
		// Token: 0x06000634 RID: 1588 RVA: 0x000070F8 File Offset: 0x000052F8
		~CFriendsGetFollowerCount_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFriendsGetFollowerCount_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00007134 File Offset: 0x00005334
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_FriendsGetFollowerCount_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFriendsGetFollowerCount_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CFriendsGetFollowerCount_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400004E RID: 78
		private ulong m_Handle;
	}
}
