using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000F7 RID: 247
	public struct SetPersonaNameResponse_t
	{
		// Token: 0x040004D9 RID: 1241
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSuccess;

		// Token: 0x040004DA RID: 1242
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLocalSuccess;

		// Token: 0x040004DB RID: 1243
		public EResult m_result;
	}
}
