using System;
using System.ComponentModel;

namespace Rewired.Platforms
{
	// Token: 0x02000222 RID: 546
	[EditorBrowsable(1)]
	public enum WindowsStandalonePrimaryInputSource
	{
		// Token: 0x04000F85 RID: 3973
		RawInput,
		// Token: 0x04000F86 RID: 3974
		DirectInput,
		// Token: 0x04000F87 RID: 3975
		XInput,
		// Token: 0x04000F88 RID: 3976
		WindowsGamingInput,
		// Token: 0x04000F89 RID: 3977
		SDL2 = 10,
		// Token: 0x04000F8A RID: 3978
		Unity = 100
	}
}
