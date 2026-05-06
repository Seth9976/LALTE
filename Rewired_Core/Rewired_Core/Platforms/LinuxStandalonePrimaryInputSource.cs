using System;
using System.ComponentModel;

namespace Rewired.Platforms
{
	// Token: 0x02000224 RID: 548
	[EditorBrowsable(1)]
	public enum LinuxStandalonePrimaryInputSource
	{
		// Token: 0x04000F91 RID: 3985
		Native,
		// Token: 0x04000F92 RID: 3986
		SDL2 = 10,
		// Token: 0x04000F93 RID: 3987
		Unity = 100
	}
}
