using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000078 RID: 120
	public class CStopPlaytimeTrackingResult_t_CallResult
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x000080D0 File Offset: 0x000062D0
		~CStopPlaytimeTrackingResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CStopPlaytimeTrackingResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0000810C File Offset: 0x0000630C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_StopPlaytimeTrackingResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CStopPlaytimeTrackingResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CStopPlaytimeTrackingResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000075 RID: 117
		private ulong m_Handle;
	}
}
