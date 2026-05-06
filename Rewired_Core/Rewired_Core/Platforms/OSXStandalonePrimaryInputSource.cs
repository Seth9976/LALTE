using System;
using System.ComponentModel;

namespace Rewired.Platforms
{
	// Token: 0x02000223 RID: 547
	[EditorBrowsable(1)]
	public enum OSXStandalonePrimaryInputSource
	{
		// Token: 0x04000F8C RID: 3980
		Native,
		// Token: 0x04000F8D RID: 3981
		GameController,
		// Token: 0x04000F8E RID: 3982
		SDL2 = 10,
		// Token: 0x04000F8F RID: 3983
		Unity = 100
	}
}
