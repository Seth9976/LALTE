using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000085 RID: 133
	public class CSteamInventoryEligiblePromoItemDefIDs_t_CallResult
	{
		// Token: 0x060006D0 RID: 1744 RVA: 0x00008618 File Offset: 0x00006818
		~CSteamInventoryEligiblePromoItemDefIDs_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamInventoryEligiblePromoItemDefIDs_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00008654 File Offset: 0x00006854
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamInventoryEligiblePromoItemDefIDs_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamInventoryEligiblePromoItemDefIDs_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSteamInventoryEligiblePromoItemDefIDs_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000082 RID: 130
		private ulong m_Handle;
	}
}
