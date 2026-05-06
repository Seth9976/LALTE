using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000064 RID: 100
	public class CRemoteStorageUpdateUserPublishedItemVoteResult_t_CallResult
	{
		// Token: 0x0600066D RID: 1645 RVA: 0x000078B0 File Offset: 0x00005AB0
		~CRemoteStorageUpdateUserPublishedItemVoteResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageUpdateUserPublishedItemVoteResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000078EC File Offset: 0x00005AEC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageUpdateUserPublishedItemVoteResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageUpdateUserPublishedItemVoteResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageUpdateUserPublishedItemVoteResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000061 RID: 97
		private ulong m_Handle;
	}
}
