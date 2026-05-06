using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000059 RID: 89
	public class CRemoteStorageGetPublishedFileDetailsResult_t_CallResult
	{
		// Token: 0x0600064C RID: 1612 RVA: 0x00007438 File Offset: 0x00005638
		~CRemoteStorageGetPublishedFileDetailsResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageGetPublishedFileDetailsResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00007474 File Offset: 0x00005674
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageGetPublishedFileDetailsResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageGetPublishedFileDetailsResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageGetPublishedFileDetailsResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000056 RID: 86
		private ulong m_Handle;
	}
}
