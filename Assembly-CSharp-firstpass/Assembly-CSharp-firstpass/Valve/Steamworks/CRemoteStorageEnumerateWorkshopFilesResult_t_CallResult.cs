using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000071 RID: 113
	public class CRemoteStorageEnumerateWorkshopFilesResult_t_CallResult
	{
		// Token: 0x06000694 RID: 1684 RVA: 0x00007DF8 File Offset: 0x00005FF8
		~CRemoteStorageEnumerateWorkshopFilesResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumerateWorkshopFilesResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00007E34 File Offset: 0x00006034
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_RemoteStorageEnumerateWorkshopFilesResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CRemoteStorageEnumerateWorkshopFilesResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CRemoteStorageEnumerateWorkshopFilesResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400006E RID: 110
		private ulong m_Handle;
	}
}
