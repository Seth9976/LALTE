using System;
using Rewired.ControllerExtensions;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000207 RID: 519
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IDriver_NintendoSwitchProController : IControllerDriver, IDriver_NintendoSwitchController, IHIDControllerExtension
	{
	}
}
