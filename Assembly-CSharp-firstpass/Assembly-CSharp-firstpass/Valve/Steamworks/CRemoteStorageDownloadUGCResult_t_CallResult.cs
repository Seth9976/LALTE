using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200005B RID: 91
	public class CRemoteStorageDownloadUGCResult_t_CallResult
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00007508 File Offset: 0x00005708
		~CRemoteStorageDownloadUGCResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageDownloadUGCResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00007544 File Offset: 0x00005744
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageDownloadUGCResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageDownloadUGCResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageDownloadUGCResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000058 RID: 88
		private ulong m_Handle;
	}
}
