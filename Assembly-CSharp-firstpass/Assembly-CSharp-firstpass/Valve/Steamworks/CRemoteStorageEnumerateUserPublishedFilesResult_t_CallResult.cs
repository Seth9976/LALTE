using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000079 RID: 121
	public class CRemoteStorageEnumerateUserPublishedFilesResult_t_CallResult
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x00008138 File Offset: 0x00006338
		~CRemoteStorageEnumerateUserPublishedFilesResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumerateUserPublishedFilesResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00008174 File Offset: 0x00006374
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumerateUserPublishedFilesResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumerateUserPublishedFilesResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageEnumerateUserPublishedFilesResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000076 RID: 118
		private ulong m_Handle;
	}
}
