using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000065 RID: 101
	public class CRemoteStorageEnumerateUserSubscribedFilesResult_t_CallResult
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x00007918 File Offset: 0x00005B18
		~CRemoteStorageEnumerateUserSubscribedFilesResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumerateUserSubscribedFilesResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00007954 File Offset: 0x00005B54
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumerateUserSubscribedFilesResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumerateUserSubscribedFilesResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageEnumerateUserSubscribedFilesResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000062 RID: 98
		private ulong m_Handle;
	}
}
