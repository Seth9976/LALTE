using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200006E RID: 110
	public class CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_CallResult
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x00007CC0 File Offset: 0x00005EC0
		~CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00007CFC File Offset: 0x00005EFC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumeratePublishedFilesByUserActionResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageEnumeratePublishedFilesByUserActionResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400006B RID: 107
		private ulong m_Handle;
	}
}
