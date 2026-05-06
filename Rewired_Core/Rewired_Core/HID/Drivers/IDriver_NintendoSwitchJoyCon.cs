using System;
using Rewired.ControllerExtensions;
using Rewired.Interfaces;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000206 RID: 518
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IDriver_NintendoSwitchJoyCon : IControllerDriver, IDriver_NintendoSwitchController, IAxisCalibrationIndexMap, IHIDControllerExtension
	{
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060018FD RID: 6397
		NintendoSwitchJoyConType joyConType { get; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060018FE RID: 6398
		// (set) Token: 0x060018FF RID: 6399
		NintendoSwitchJoyConGripStyle joyConGripStyle { get; set; }
	}
}
