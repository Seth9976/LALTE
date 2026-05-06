using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200004C RID: 76
	public class CRemoteStorageFileReadAsyncComplete_t_CallResult
	{
		// Token: 0x06000625 RID: 1573 RVA: 0x00006EF0 File Offset: 0x000050F0
		~CRemoteStorageFileReadAsyncComplete_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageFileReadAsyncComplete_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00006F2C File Offset: 0x0000512C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageFileReadAsyncComplete_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageFileReadAsyncComplete_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageFileReadAsyncComplete_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000049 RID: 73
		private ulong m_Handle;
	}
}
