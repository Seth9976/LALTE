using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200006C RID: 108
	public class CGlobalAchievementPercentagesReady_t_CallResult
	{
		// Token: 0x06000685 RID: 1669 RVA: 0x00007BF0 File Offset: 0x00005DF0
		~CGlobalAchievementPercentagesReady_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGlobalAchievementPercentagesReady_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00007C2C File Offset: 0x00005E2C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_GlobalAchievementPercentagesReady_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CGlobalAchievementPercentagesReady_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CGlobalAchievementPercentagesReady_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000069 RID: 105
		private ulong m_Handle;
	}
}
