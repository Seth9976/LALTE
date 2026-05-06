using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000173 RID: 371
	public struct SteamInventoryRequestPricesResult_t
	{
		// Token: 0x0400069E RID: 1694
		public EResult m_result;

		// Token: 0x0400069F RID: 1695
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
		public string m_rgchCurrency;
	}
}
