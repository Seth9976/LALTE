using System;
using Rewired.Interfaces;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003AD RID: 941
	public interface IDualSenseExtension : IControllerVibrator, IDualShock4Extension
	{
		// Token: 0x06002541 RID: 9537
		bool SetTriggerEffect(DualSenseTriggerType trigger, IDualSenseTriggerEffect effect);

		// Token: 0x06002542 RID: 9538
		DualSenseTriggerEffectStates GetTriggerEffectStates();
	}
}
