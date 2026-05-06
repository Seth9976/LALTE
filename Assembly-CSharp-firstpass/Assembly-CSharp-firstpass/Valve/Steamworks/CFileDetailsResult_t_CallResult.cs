using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200004E RID: 78
	public class CFileDetailsResult_t_CallResult
	{
		// Token: 0x0600062B RID: 1579 RVA: 0x00006FC0 File Offset: 0x000051C0
		~CFileDetailsResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFileDetailsResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00006FFC File Offset: 0x000051FC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_FileDetailsResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CFileDetailsResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CFileDetailsResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400004B RID: 75
		private ulong m_Handle;
	}
}
