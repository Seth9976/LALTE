using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000209 RID: 521
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	internal interface IInputManagerJoystick : IInputManagerJoystickPublic
	{
		// Token: 0x06001901 RID: 6401
		void Update();

		// Token: 0x06001902 RID: 6402
		void FillData(ControllerDataUpdater dataUpdater);

		// Token: 0x06001903 RID: 6403
		BridgedController ToBridgedController();

		// Token: 0x06001904 RID: 6404
		ControllerDisconnectedEventArgs ToControllerDisconnectedEventArgs();
	}
}
