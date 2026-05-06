using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000077 RID: 119
	public class CRemoteStorageSetUserPublishedFileActionResult_t_CallResult
	{
		// Token: 0x060006A6 RID: 1702 RVA: 0x00008068 File Offset: 0x00006268
		~CRemoteStorageSetUserPublishedFileActionResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageSetUserPublishedFileActionResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000080A4 File Offset: 0x000062A4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageSetUserPublishedFileActionResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageSetUserPublishedFileActionResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageSetUserPublishedFileActionResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000074 RID: 116
		private ulong m_Handle;
	}
}
