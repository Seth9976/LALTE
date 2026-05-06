using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200004D RID: 77
	public class CRemoteStorageGetPublishedItemVoteDetailsResult_t_CallResult
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x00006F58 File Offset: 0x00005158
		~CRemoteStorageGetPublishedItemVoteDetailsResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageGetPublishedItemVoteDetailsResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00006F94 File Offset: 0x00005194
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageGetPublishedItemVoteDetailsResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageGetPublishedItemVoteDetailsResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageGetPublishedItemVoteDetailsResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400004A RID: 74
		private ulong m_Handle;
	}
}
