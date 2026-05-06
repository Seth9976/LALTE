using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000214 RID: 532
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	public interface IControllerVibrator
	{
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001935 RID: 6453
		int vibrationMotorCount { get; }

		// Token: 0x06001936 RID: 6454
		void SetVibration(int motorIndex, float motorLevel);

		// Token: 0x06001937 RID: 6455
		void SetVibration(int motorIndex, float motorLevel, float duration);

		// Token: 0x06001938 RID: 6456
		void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors);

		// Token: 0x06001939 RID: 6457
		void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors);

		// Token: 0x0600193A RID: 6458
		float GetVibration(int motorIndex);

		// Token: 0x0600193B RID: 6459
		void StopVibration();
	}
}
