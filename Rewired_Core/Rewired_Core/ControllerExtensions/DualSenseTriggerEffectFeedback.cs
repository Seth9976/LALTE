using System;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003BB RID: 955
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectFeedback : IDualSenseTriggerEffect
	{
		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x00029E28 File Offset: 0x00028028
		// (set) Token: 0x06002598 RID: 9624 RVA: 0x00029E30 File Offset: 0x00028030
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

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x00029E41 File Offset: 0x00028041
		// (set) Token: 0x0600259A RID: 9626 RVA: 0x00029E49 File Offset: 0x00028049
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

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x0001301E File Offset: 0x0001121E
		DualSenseTriggerEffectType IDualSenseTriggerEffect.triggerEffectType
		{
			get
			{
				return DualSenseTriggerEffectType.Feedback;
			}
		}

		// Token: 0x04001772 RID: 6002
		[SerializeField]
		private byte _position;

		// Token: 0x04001773 RID: 6003
		[SerializeField]
		private byte _strength;
	}
}
