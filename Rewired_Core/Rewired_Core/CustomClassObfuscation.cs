using System;
using System.Runtime.InteropServices;

namespace Rewired
{
	// Token: 0x020000DD RID: 221
	[AttributeUsage(1036, AllowMultiple = false, Inherited = false)]
	[ComVisible(false)]
	internal sealed class CustomClassObfuscation : Attribute
	{
		// Token: 0x040005EB RID: 1515
		public bool renamePubIntMembers;

		// Token: 0x040005EC RID: 1516
		public bool renamePrivateMembers = true;
	}
}
