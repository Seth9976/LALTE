using System;
using System.Runtime.InteropServices;

namespace Rewired
{
	// Token: 0x020000DC RID: 220
	[AttributeUsage(32767, AllowMultiple = false, Inherited = false)]
	[ComVisible(false)]
	internal sealed class CustomObfuscation : Attribute
	{
		// Token: 0x040005EA RID: 1514
		public bool rename;
	}
}
