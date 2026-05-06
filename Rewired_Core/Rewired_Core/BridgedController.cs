using System;
using Rewired.Interfaces;
using Rewired.Platforms.Custom;

namespace Rewired
{
	// Token: 0x020000D9 RID: 217
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal class BridgedController : BridgedControllerHWInfo
	{
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00016F05 File Offset: 0x00015105
		public bool isUnknownController
		{
			get
			{
				return this.controllerTypeGuid == Guid.Empty;
			}
		}

		// Token: 0x040005CB RID: 1483
		public IInputManagerJoystickPublic sourceJoystick;

		// Token: 0x040005CC RID: 1484
		public HardwareControllerMap_Game gameHardwareMap;

		// Token: 0x040005CD RID: 1485
		public Guid controllerTypeGuid;

		// Token: 0x040005CE RID: 1486
		public Controller.Extension controllerExtension;

		// Token: 0x040005CF RID: 1487
		public string instanceName;

		// Token: 0x040005D0 RID: 1488
		public string productName;

		// Token: 0x040005D1 RID: 1489
		public bool isXInputDevice;

		// Token: 0x040005D2 RID: 1490
		public int axisCount;

		// Token: 0x040005D3 RID: 1491
		public int buttonCount;

		// Token: 0x040005D4 RID: 1492
		public bool[] isButtonPressureSensitive;

		// Token: 0x040005D5 RID: 1493
		public UnknownControllerHat[] unknownControllerHats;

		// Token: 0x040005D6 RID: 1494
		public CustomInputSource customInputSource;
	}
}
