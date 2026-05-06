using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200006A RID: 106
	public class CComputeNewPlayerCompatibilityResult_t_CallResult
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x00007B20 File Offset: 0x00005D20
		~CComputeNewPlayerCompatibilityResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CComputeNewPlayerCompatibilityResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00007B5C File Offset: 0x00005D5C
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_ComputeNewPlayerCompatibilityResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CComputeNewPlayerCompatibilityResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CComputeNewPlayerCompatibilityResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000067 RID: 103
		private ulong m_Handle;
	}
}
