using System;

namespace Rewired.Interfaces
{
	// Token: 0x0200021B RID: 539
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal interface IAndroidFallbackPlatformHelper
	{
		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06001966 RID: 6502
		// (remove) Token: 0x06001967 RID: 6503
		event Action DeviceChangedEvent;

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001968 RID: 6504
		IAndroidFallbackDS4Helper ds4Helper { get; }

		// Token: 0x06001969 RID: 6505
		string GetUniqueDeviceIdentifier(string unityJoystickName, int unityArrayIndex);
	}
}
