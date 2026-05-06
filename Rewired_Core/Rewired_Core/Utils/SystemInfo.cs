using System;

namespace Rewired.Utils
{
	// Token: 0x02000451 RID: 1105
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal static class SystemInfo
	{
		// Token: 0x04001A86 RID: 6790
		public static readonly bool is64Bit = IntPtr.Size == 8;
	}
}
