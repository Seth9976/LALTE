using System;
using Rewired.Interfaces;

namespace Rewired
{
	// Token: 0x020000DE RID: 222
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal class UpdateControllerInfoEventArgs : EventArgs
	{
		// Token: 0x0600071E RID: 1822 RVA: 0x00016F36 File Offset: 0x00015136
		public UpdateControllerInfoEventArgs(IInputManagerJoystickPublic A_1)
		{
			this.sourceJoystick = A_1;
		}

		// Token: 0x040005ED RID: 1517
		public readonly IInputManagerJoystickPublic sourceJoystick;
	}
}
