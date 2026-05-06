using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000054 RID: 84
	public class CRemoteStorageUpdatePublishedFileResult_t_CallResult
	{
		// Token: 0x0600063D RID: 1597 RVA: 0x00007230 File Offset: 0x00005430
		~CRemoteStorageUpdatePublishedFileResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageUpdatePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0000726C File Offset: 0x0000546C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageUpdatePublishedFileResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageUpdatePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageUpdatePublishedFileResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000051 RID: 81
		private ulong m_Handle;
	}
}
