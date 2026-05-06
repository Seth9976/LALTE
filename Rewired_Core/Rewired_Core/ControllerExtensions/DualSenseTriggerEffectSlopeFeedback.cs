using System;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003BF RID: 959
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectSlopeFeedback : IDualSenseTriggerEffect
	{
		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x00029F09 File Offset: 0x00028109
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x00029F11 File Offset: 0x00028111
		public byte startPosition
		{
			get
			{
				return this._startPosition;
			}
			set
			{
				this._startPosition = DualSenseTriggerEffect.Clamp(value, 0, 9);
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x00029F22 File Offset: 0x00028122
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x00029F2A File Offset: 0x0002812A
		public byte endPosition
		{
			get
			{
				return this._endPosition;
			}
			set
			{
				this._endPosition = DualSenseTriggerEffect.Clamp(value, 0, 9);
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00029F3B File Offset: 0x0002813B
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x00029F43 File Offset: 0x00028143
		public byte startStrength
		{
			get
			{
				return this._startStrength;
			}
			set
			{
				this._startStrength = DualSenseTriggerEffect.Clamp(value, 1, 8);
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x00029F53 File Offset: 0x00028153
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x00029F5B File Offset: 0x0002815B
		public byte endStrength
		{
			get
			{
				return this._endStrength;
			}
			set
			{
				this._endStrength = DualSenseTriggerEffect.Clamp(value, 1, 8);
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x00027261 File Offset: 0x00025461
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.SlopeFeedback;
			}
		}

		// Token: 0x0400177B RID: 6011
		[SerializeField]
		private byte _startPosition;

		// Token: 0x0400177C RID: 6012
		[SerializeField]
		private byte _endPosition;

		// Token: 0x0400177D RID: 6013
		[SerializeField]
		private byte _startStrength;

		// Token: 0x0400177E RID: 6014
		[SerializeField]
		private byte _endStrength;
	}
}
