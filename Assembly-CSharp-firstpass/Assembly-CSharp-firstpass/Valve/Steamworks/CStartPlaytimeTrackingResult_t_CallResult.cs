using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000050 RID: 80
	public class CStartPlaytimeTrackingResult_t_CallResult
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x00007090 File Offset: 0x00005290
		~CStartPlaytimeTrackingResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CStartPlaytimeTrackingResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000070CC File Offset: 0x000052CC
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_StartPlaytimeTrackingResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CStartPlaytimeTrackingResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CStartPlaytimeTrackingResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400004D RID: 77
		private ulong m_Handle;
	}
}
