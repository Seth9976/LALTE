using System;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003C0 RID: 960
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectMultiplePositionVibration : IDualSenseTriggerEffect
	{
		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x00029F6B File Offset: 0x0002816B
		// (set) Token: 0x060025B7 RID: 9655 RVA: 0x00029F73 File Offset: 0x00028173
		public byte frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = DualSenseTriggerEffect.Clamp(value, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x00029F87 File Offset: 0x00028187
		// (set) Token: 0x060025B9 RID: 9657 RVA: 0x00029F8F File Offset: 0x0002818F
		public DualSenseTriggerEffectPositionValueSet amplitude
		{
			get
			{
				return this._amplitude;
			}
			set
			{
				value.PNqNuJPYlrlUlNduhySNIRbZSpaN(0, 8);
				this._amplitude = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00029FA1 File Offset: 0x000281A1
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.MultiplePositionVibration;
			}
		}

		// Token: 0x0400177F RID: 6015
		[SerializeField]
		private byte _frequency;

		// Token: 0x04001780 RID: 6016
		[SerializeField]
		private DualSenseTriggerEffectPositionValueSet _amplitude;
	}
}
