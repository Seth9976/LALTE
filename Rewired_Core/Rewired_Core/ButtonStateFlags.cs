using System;

namespace Rewired
{
	// Token: 0x020000D4 RID: 212
	[Flags]
	[CustomObfuscation(rename = false)]
	internal enum ButtonStateFlags
	{
		// Token: 0x040005A3 RID: 1443
		Off = 0,
		// Token: 0x040005A4 RID: 1444
		On = 1,
		// Token: 0x040005A5 RID: 1445
		Down = 2,
		// Token: 0x040005A6 RID: 1446
		Up = 4
	}
}
