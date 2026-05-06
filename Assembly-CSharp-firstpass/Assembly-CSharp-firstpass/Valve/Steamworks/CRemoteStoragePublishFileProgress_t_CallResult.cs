using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000070 RID: 112
	public class CRemoteStoragePublishFileProgress_t_CallResult
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x00007D90 File Offset: 0x00005F90
		~CRemoteStoragePublishFileProgress_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStoragePublishFileProgress_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00007DCC File Offset: 0x00005FCC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStoragePublishFileProgress_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStoragePublishFileProgress_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStoragePublishFileProgress_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400006D RID: 109
		private ulong m_Handle;
	}
}
