using System;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003BC RID: 956
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectWeapon : IDualSenseTriggerEffect
	{
		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x0600259C RID: 9628 RVA: 0x00029E59 File Offset: 0x00028059
		// (set) Token: 0x0600259D RID: 9629 RVA: 0x00029E61 File Offset: 0x00028061
		public byte startPosition
		{
			get
			{
				return this._startPosition;
			}
			set
			{
				this._startPosition = DualSenseTriggerEffect.Clamp(value, 2, 7);
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x00029E71 File Offset: 0x00028071
		// (set) Token: 0x0600259F RID: 9631 RVA: 0x00029E79 File Offset: 0x00028079
		public byte endPosition
		{
			get
			{
				return this._endPosition;
			}
			set
			{
				this._endPosition = DualSenseTriggerEffect.Clamp(value, 1, 9);
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x00029E8A File Offset: 0x0002808A
		// (set) Token: 0x060025A1 RID: 9633 RVA: 0x00029E92 File Offset: 0x00028092
		public byte strength
		{
			get
			{
				return this._strength;
			}
			set
			{
				this._strength = DualSenseTriggerEffect.Clamp(value, 0, 8);
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x0001424C File Offset: 0x0001244C
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.Weapon;
			}
		}

		// Token: 0x04001774 RID: 6004
		[SerializeField]
		private byte _startPosition;

		// Token: 0x04001775 RID: 6005
		[SerializeField]
		private byte _endPosition;

		// Token: 0x04001776 RID: 6006
		[SerializeField]
		private byte _strength;
	}
}
