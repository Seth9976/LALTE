using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200007A RID: 122
	public class CFriendsEnumerateFollowingList_t_CallResult
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x000081A0 File Offset: 0x000063A0
		~CFriendsEnumerateFollowingList_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFriendsEnumerateFollowingList_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000081DC File Offset: 0x000063DC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_FriendsEnumerateFollowingList_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFriendsEnumerateFollowingList_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CFriendsEnumerateFollowingList_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000077 RID: 119
		private ulong m_Handle;
	}
}
