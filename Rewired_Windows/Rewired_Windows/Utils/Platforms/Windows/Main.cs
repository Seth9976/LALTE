using System;
using System.ComponentModel;
using Rewired.InputManagers;

namespace Rewired.Utils.Platforms.Windows
{
	// Token: 0x020000D4 RID: 212
	[Browsable(false)]
	[EditorBrowsable(1)]
	public static class Main
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x000060B1 File Offset: 0x000042B1
		public static object GetPlatformInitializer()
		{
			return Initializer.GetPlatformInitializer();
		}
	}
}
