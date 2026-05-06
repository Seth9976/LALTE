using System;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003BD RID: 957
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectVibration : IDualSenseTriggerEffect
	{
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x00029EA2 File Offset: 0x000280A2
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x00029EAA File Offset: 0x000280AA
		public byte position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = DualSenseTriggerEffect.Clamp(value, 0, 9);
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x00029EBB File Offset: 0x000280BB
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x00029EC3 File Offset: 0x000280C3
		public byte amplitude
		{
			get
			{
				return this._amplitude;
			}
			set
			{
				this._amplitude = DualSenseTriggerEffect.Clamp(value, 0, 8);
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x00029ED3 File Offset: 0x000280D3
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x00029EDB File Offset: 0x000280DB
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

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x00026963 File Offset: 0x00024B63
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.Vibration;
			}
		}

		// Token: 0x04001777 RID: 6007
		[SerializeField]
		private byte _position;

		// Token: 0x04001778 RID: 6008
		[SerializeField]
		private byte _amplitude;

		// Token: 0x04001779 RID: 6009
		[SerializeField]
		private byte _frequency;
	}
}
