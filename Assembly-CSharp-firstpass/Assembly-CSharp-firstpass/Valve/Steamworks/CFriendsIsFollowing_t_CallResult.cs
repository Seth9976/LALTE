using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000052 RID: 82
	public class CFriendsIsFollowing_t_CallResult
	{
		// Token: 0x06000637 RID: 1591 RVA: 0x00007160 File Offset: 0x00005360
		~CFriendsIsFollowing_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFriendsIsFollowing_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0000719C File Offset: 0x0000539C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_FriendsIsFollowing_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFriendsIsFollowing_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CFriendsIsFollowing_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400004F RID: 79
		private ulong m_Handle;
	}
}
