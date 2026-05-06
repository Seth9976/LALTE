using System;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003B5 RID: 949
	public enum DualSenseTriggerEffectState
	{
		// Token: 0x04001753 RID: 5971
		Unknown = -1,
		// Token: 0x04001754 RID: 5972
		Off,
		// Token: 0x04001755 RID: 5973
		FeedbackIdle,
		// Token: 0x04001756 RID: 5974
		FeedbackApplyingForce,
		// Token: 0x04001757 RID: 5975
		WeaponIdle,
		// Token: 0x04001758 RID: 5976
		WeaponFiring,
		// Token: 0x04001759 RID: 5977
		WeaponFired,
		// Token: 0x0400175A RID: 5978
		VibrationIdle,
		// Token: 0x0400175B RID: 5979
		VibrationVibrating
	}
}
