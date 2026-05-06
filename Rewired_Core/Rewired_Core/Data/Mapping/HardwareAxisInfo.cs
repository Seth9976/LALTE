using System;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003A2 RID: 930
	[Serializable]
	public class HardwareAxisInfo : IDeepCloneable
	{
		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x00029557 File Offset: 0x00027757
		public AxisCoordinateMode dataFormat
		{
			get
			{
				return this._dataFormat;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x0002955F File Offset: 0x0002775F
		public bool excludeFromPolling
		{
			get
			{
				return this._excludeFromPolling;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060024F3 RID: 9459 RVA: 0x00029567 File Offset: 0x00027767
		public SpecialAxisType specialAxisType
		{
			get
			{
				return this._specialAxisType;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x0002956F File Offset: 0x0002776F
		public float pollingDeadZone
		{
			get
			{
				return this._pollingDeadZone;
			}
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x00029577 File Offset: 0x00027777
		public HardwareAxisInfo()
		{
			this._dataFormat = AxisCoordinateMode.Absolute;
			this._excludeFromPolling = false;
			this._specialAxisType = SpecialAxisType.None;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x0002959F File Offset: 0x0002779F
		[CustomObfuscation(rename = false)]
		internal HardwareAxisInfo(AxisCoordinateMode A_1, bool A_2, float A_3, SpecialAxisType A_4)
		{
			this._dataFormat = A_1;
			this._excludeFromPolling = A_2;
			this._pollingDeadZone = A_3;
			this._specialAxisType = A_4;
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x000295CF File Offset: 0x000277CF
		[CustomObfuscation(rename = false)]
		internal static HardwareAxisInfo Default
		{
			get
			{
				return new HardwareAxisInfo(AxisCoordinateMode.Absolute, false, -1f, SpecialAxisType.None);
			}
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000295DE File Offset: 0x000277DE
		public object DeepClone()
		{
			return new HardwareAxisInfo(this._dataFormat, this._excludeFromPolling, this._pollingDeadZone, this._specialAxisType);
		}

		// Token: 0x04001717 RID: 5911
		[SerializeField]
		internal AxisCoordinateMode _dataFormat;

		// Token: 0x04001718 RID: 5912
		[SerializeField]
		internal bool _excludeFromPolling;

		// Token: 0x04001719 RID: 5913
		[SerializeField]
		internal SpecialAxisType _specialAxisType;

		// Token: 0x0400171A RID: 5914
		[SerializeField]
		internal float _pollingDeadZone = -1f;
	}
}
