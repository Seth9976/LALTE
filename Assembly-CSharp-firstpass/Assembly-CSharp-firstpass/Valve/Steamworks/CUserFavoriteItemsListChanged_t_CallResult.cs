using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000074 RID: 116
	public class CUserFavoriteItemsListChanged_t_CallResult
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x00007F30 File Offset: 0x00006130
		~CUserFavoriteItemsListChanged_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CUserFavoriteItemsListChanged_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00007F6C File Offset: 0x0000616C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_UserFavoriteItemsListChanged_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CUserFavoriteItemsListChanged_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CUserFavoriteItemsListChanged_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000071 RID: 113
		private ulong m_Handle;
	}
}
