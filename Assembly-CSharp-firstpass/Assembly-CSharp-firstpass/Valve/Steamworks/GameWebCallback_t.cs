using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000E2 RID: 226
	public struct GameWebCallback_t
	{
		// Token: 0x040004A5 RID: 1189
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_szURL;
	}
}
