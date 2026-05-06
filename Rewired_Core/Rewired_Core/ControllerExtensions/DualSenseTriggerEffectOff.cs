using System;
using Rewired.Utils.Attributes;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003BA RID: 954
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectOff : IDualSenseTriggerEffect
	{
		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x00012B63 File Offset: 0x00010D63
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.Off;
			}
		}
	}
}
