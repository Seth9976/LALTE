using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200005D RID: 93
	public class CRemoteStorageFileShareResult_t_CallResult
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x000075D8 File Offset: 0x000057D8
		~CRemoteStorageFileShareResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageFileShareResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00007614 File Offset: 0x00005814
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageFileShareResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageFileShareResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageFileShareResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400005A RID: 90
		private ulong m_Handle;
	}
}
