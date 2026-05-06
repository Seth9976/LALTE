using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200007B RID: 123
	public class CRemoteStorageSubscribePublishedFileResult_t_CallResult
	{
		// Token: 0x060006B2 RID: 1714 RVA: 0x00008208 File Offset: 0x00006408
		~CRemoteStorageSubscribePublishedFileResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageSubscribePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00008244 File Offset: 0x00006444
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageSubscribePublishedFileResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageSubscribePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageSubscribePublishedFileResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000078 RID: 120
		private ulong m_Handle;
	}
}
