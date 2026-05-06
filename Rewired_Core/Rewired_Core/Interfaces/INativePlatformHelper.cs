using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000208 RID: 520
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface INativePlatformHelper
	{
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001900 RID: 6400
		bool isApplicationFocused { get; }
	}
}
