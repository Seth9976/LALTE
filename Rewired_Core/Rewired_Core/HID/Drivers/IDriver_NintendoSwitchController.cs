using System;
using Rewired.ControllerExtensions;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000205 RID: 517
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IDriver_NintendoSwitchController : IControllerDriver, IHIDControllerExtension
	{
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060018F5 RID: 6389
		int vibrationMotorCount { get; }

		// Token: 0x060018F6 RID: 6390
		void GetVibration(int motorIndex, out float amplitudeLow, out float frequencyLow, out float amplitudeHigh, out float frequencyHigh);

		// Token: 0x060018F7 RID: 6391
		void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh);

		// Token: 0x060018F8 RID: 6392
		void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, bool stopOtherMotors);

		// Token: 0x060018F9 RID: 6393
		void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, float duration);

		// Token: 0x060018FA RID: 6394
		void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, float duration, bool stopOtherMotors);

		// Token: 0x060018FB RID: 6395
		void StopVibration(int motorIndex);

		// Token: 0x060018FC RID: 6396
		void StopVibration();
	}
}
