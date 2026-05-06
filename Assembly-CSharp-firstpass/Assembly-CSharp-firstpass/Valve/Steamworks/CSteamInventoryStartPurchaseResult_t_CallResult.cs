using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200004B RID: 75
	public class CSteamInventoryStartPurchaseResult_t_CallResult
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x00006E88 File Offset: 0x00005088
		~CSteamInventoryStartPurchaseResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamInventoryStartPurchaseResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00006EC4 File Offset: 0x000050C4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamInventoryStartPurchaseResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamInventoryStartPurchaseResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSteamInventoryStartPurchaseResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000048 RID: 72
		private ulong m_Handle;
	}
}
