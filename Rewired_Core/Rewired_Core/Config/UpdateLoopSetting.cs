using System;

namespace Rewired.Config
{
	// Token: 0x020003D5 RID: 981
	[Flags]
	public enum UpdateLoopSetting
	{
		// Token: 0x0400186F RID: 6255
		None = 0,
		// Token: 0x04001870 RID: 6256
		Update = 1,
		// Token: 0x04001871 RID: 6257
		FixedUpdate = 2,
		// Token: 0x04001872 RID: 6258
		OnGUI = 4
	}
}
