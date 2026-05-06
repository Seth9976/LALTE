using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000179 RID: 377
	public struct GSClientDeny_t
	{
		// Token: 0x040006BE RID: 1726
		public ulong m_SteamID;

		// Token: 0x040006BF RID: 1727
		public EDenyReason m_eDenyReason;

		// Token: 0x040006C0 RID: 1728
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_rgchOptionalText;
	}
}
