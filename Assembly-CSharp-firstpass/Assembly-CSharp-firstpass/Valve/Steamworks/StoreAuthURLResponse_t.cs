using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000E3 RID: 227
	public struct StoreAuthURLResponse_t
	{
		// Token: 0x040004A6 RID: 1190
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
		public string m_szURL;
	}
}
