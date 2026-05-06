using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000069 RID: 105
	public class CSteamInventoryRequestPricesResult_t_CallResult
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x00007AB8 File Offset: 0x00005CB8
		~CSteamInventoryRequestPricesResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamInventoryRequestPricesResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00007AF4 File Offset: 0x00005CF4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_SteamInventoryRequestPricesResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CSteamInventoryRequestPricesResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CSteamInventoryRequestPricesResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000066 RID: 102
		private ulong m_Handle;
	}
}
