using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000142 RID: 322
	public struct ControllerAnalogActionData_t
	{
		// Token: 0x040005E4 RID: 1508
		public EControllerSourceMode eMode;

		// Token: 0x040005E5 RID: 1509
		public float x;

		// Token: 0x040005E6 RID: 1510
		public float y;

		// Token: 0x040005E7 RID: 1511
		[MarshalAs(UnmanagedType.I1)]
		public bool bActive;
	}
}
