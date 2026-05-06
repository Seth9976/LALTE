using System;

namespace Rewired.Platforms.XboxOne
{
	// Token: 0x02000239 RID: 569
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IXboxOneInputSource
	{
		// Token: 0x0600196E RID: 6510
		int GetXboxOneUserIdFromUnityJoystick(int unityJoystickId);

		// Token: 0x0600196F RID: 6511
		bool SetXboxOneVibration(ulong xboxOneJoystickId, FpRZdZCsBpNarRmGlItKPJsVMwqG vibration);

		// Token: 0x06001970 RID: 6512
		void PulseVibrateMotor(ulong xboxOneJoystickId, XboxOneGamepadMotorType motor, float startLevel, float endLevel, float duration);
	}
}
