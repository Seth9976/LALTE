using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200004A RID: 74
	public class CUserStatsReceived_t_Callback
	{
		// Token: 0x0600061F RID: 1567 RVA: 0x00006E20 File Offset: 0x00005020
		~CUserStatsReceived_t_Callback()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CUserStatsReceived_t_RemoveCallback(this.m_Handle);
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00006E5C File Offset: 0x0000505C
		public void Set(NativeEntrypoints.SteamAPI_UserStatsReceived_t_Callback func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CUserStatsReceived_t_RemoveCallback(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CUserStatsReceived_t_SetCallback(func);
		}

		// Token: 0x04000047 RID: 71
		private ulong m_Handle;
	}
}
