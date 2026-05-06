using System;

namespace Rewired.Interfaces
{
	// Token: 0x0200021A RID: 538
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal interface IAndroidFallbackDS4Helper
	{
		// Token: 0x06001964 RID: 6500
		bool IsDS4KeyMapped(int unityJoystickArrayIndex);

		// Token: 0x06001965 RID: 6501
		bool IsDS4(string name);
	}
}
