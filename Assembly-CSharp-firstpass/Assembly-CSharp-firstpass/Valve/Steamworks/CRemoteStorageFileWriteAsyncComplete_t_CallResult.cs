using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000057 RID: 87
	public class CRemoteStorageFileWriteAsyncComplete_t_CallResult
	{
		// Token: 0x06000646 RID: 1606 RVA: 0x00007368 File Offset: 0x00005568
		~CRemoteStorageFileWriteAsyncComplete_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageFileWriteAsyncComplete_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000073A4 File Offset: 0x000055A4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageFileWriteAsyncComplete_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageFileWriteAsyncComplete_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageFileWriteAsyncComplete_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000054 RID: 84
		private ulong m_Handle;
	}
}
