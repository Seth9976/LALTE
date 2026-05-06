using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000081 RID: 129
	public class CRemoteStorageUnsubscribePublishedFileResult_t_CallResult
	{
		// Token: 0x060006C4 RID: 1732 RVA: 0x00008478 File Offset: 0x00006678
		~CRemoteStorageUnsubscribePublishedFileResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageUnsubscribePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x000084B4 File Offset: 0x000066B4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageUnsubscribePublishedFileResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageUnsubscribePublishedFileResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageUnsubscribePublishedFileResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400007E RID: 126
		private ulong m_Handle;
	}
}
