using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000058 RID: 88
	public class CRemoteStorageDeletePublishedFileResult_t_CallResult
	{
		// Token: 0x06000649 RID: 1609 RVA: 0x000073D0 File Offset: 0x000055D0
		~CRemoteStorageDeletePublishedFileResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageDeletePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0000740C File Offset: 0x0000560C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageDeletePublishedFileResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageDeletePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageDeletePublishedFileResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000055 RID: 85
		private ulong m_Handle;
	}
}
