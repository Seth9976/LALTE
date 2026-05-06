using System;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003BE RID: 958
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectMultiplePositionFeedback : IDualSenseTriggerEffect
	{
		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x00029EEF File Offset: 0x000280EF
		// (set) Token: 0x060025AB RID: 9643 RVA: 0x00029EF7 File Offset: 0x000280F7
		public DualSenseTriggerEffectPositionValueSet strength
		{
			get
			{
				return this._strength;
			}
			set
			{
				value.PNqNuJPYlrlUlNduhySNIRbZSpaN(0, 8);
				this._strength = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x0001756E File Offset: 0x0001576E
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.MultiplePositionFeedback;
			}
		}

		// Token: 0x0400177A RID: 6010
		[SerializeField]
		private DualSenseTriggerEffectPositionValueSet _strength;
	}
}
