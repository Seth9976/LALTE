using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000143 RID: 323
	public struct ControllerDigitalActionData_t
	{
		// Token: 0x040005E8 RID: 1512
		[MarshalAs(UnmanagedType.I1)]
		public bool bState;

		// Token: 0x040005E9 RID: 1513
		[MarshalAs(UnmanagedType.I1)]
		public bool bActive;
	}
}
