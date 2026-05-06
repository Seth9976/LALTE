using System;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003A4 RID: 932
	[Serializable]
	public class AxisCalibrationInfo : IDeepCloneable
	{
		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x0002964C File Offset: 0x0002784C
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x00029654 File Offset: 0x00027854
		public bool applyRangeCalibration
		{
			get
			{
				return this._applyRangeCalibration;
			}
			set
			{
				this._applyRangeCalibration = value;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x0002965D File Offset: 0x0002785D
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x00029665 File Offset: 0x00027865
		public bool invert
		{
			get
			{
				return this._invert;
			}
			set
			{
				this._invert = value;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x0002966E File Offset: 0x0002786E
		// (set) Token: 0x06002503 RID: 9475 RVA: 0x00029676 File Offset: 0x00027876
		public float deadZone
		{
			get
			{
				return this._deadZone;
			}
			set
			{
				this._deadZone = value;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002504 RID: 9476 RVA: 0x0002967F File Offset: 0x0002787F
		// (set) Token: 0x06002505 RID: 9477 RVA: 0x00029687 File Offset: 0x00027887
		public float zero
		{
			get
			{
				return this._zero;
			}
			set
			{
				this._zero = value;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x00029690 File Offset: 0x00027890
		// (set) Token: 0x06002507 RID: 9479 RVA: 0x00029698 File Offset: 0x00027898
		public float min
		{
			get
			{
				return this._min;
			}
			set
			{
				this._min = value;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x000296A1 File Offset: 0x000278A1
		// (set) Token: 0x06002509 RID: 9481 RVA: 0x000296A9 File Offset: 0x000278A9
		public float max
		{
			get
			{
				return this._max;
			}
			set
			{
				this._max = value;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x000296B2 File Offset: 0x000278B2
		// (set) Token: 0x0600250B RID: 9483 RVA: 0x000296BA File Offset: 0x000278BA
		public AxisSensitivityType sensitivityType
		{
			get
			{
				return this._sensitivityType;
			}
			set
			{
				this._sensitivityType = value;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x000296C3 File Offset: 0x000278C3
		// (set) Token: 0x0600250D RID: 9485 RVA: 0x000296CB File Offset: 0x000278CB
		public float sensitivity
		{
			get
			{
				return this._sensitivity;
			}
			set
			{
				this._sensitivity = value;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x000296D4 File Offset: 0x000278D4
		// (set) Token: 0x0600250F RID: 9487 RVA: 0x000296DC File Offset: 0x000278DC
		public AnimationCurve sensitivityCurve
		{
			get
			{
				return this._sensitivityCurve;
			}
			set
			{
				this._sensitivityCurve = value;
			}
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x000296E5 File Offset: 0x000278E5
		public AxisCalibrationInfo()
		{
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x0009E638 File Offset: 0x0009C838
		[CustomObfuscation(rename = false)]
		internal AxisCalibrationInfo(float A_1, float A_2, float A_3, float A_4, bool A_5, bool A_6, AxisSensitivityType A_7, float A_8, AnimationCurve A_9)
		{
			this._deadZone = A_1;
			this._zero = A_2;
			this._min = A_3;
			this._max = A_4;
			this._invert = A_5;
			this._applyRangeCalibration = A_6;
			this._sensitivityType = A_7;
			this._sensitivity = A_8;
			this._sensitivityCurve = A_9;
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x0009E69C File Offset: 0x0009C89C
		public object DeepClone()
		{
			return new AxisCalibrationInfo(this._deadZone, this._zero, this._min, this._max, this._invert, this._applyRangeCalibration, this._sensitivityType, this._sensitivity, UnityTools.Copy(this._sensitivityCurve));
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x0009E6EC File Offset: 0x0009C8EC
		internal static AxisCalibrationData bujtssCEcZwxbclnLlvnPpDpOzGO(AxisCalibrationInfo A_0)
		{
			if (A_0 == null)
			{
				return AxisCalibrationData.Default;
			}
			return new AxisCalibrationData(true, A_0._deadZone, A_0._zero, A_0._min, A_0._max, A_0._invert, A_0._applyRangeCalibration, A_0._sensitivityType, A_0._sensitivity, UnityTools.Copy(A_0._sensitivityCurve));
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x0009E744 File Offset: 0x0009C944
		internal static AxisCalibrationInfo vJUdresZynVVyliebazUCNTVAkOi(AxisCalibrationData A_0)
		{
			return new AxisCalibrationInfo(A_0.deadZone, A_0.zero, A_0.min, A_0.max, A_0.invert, A_0.applyRangeCalibration, A_0.sensitivityType, A_0.sensitivity, A_0.sensitivityCurve);
		}

		// Token: 0x0400171D RID: 5917
		[SerializeField]
		private bool _applyRangeCalibration;

		// Token: 0x0400171E RID: 5918
		[SerializeField]
		private bool _invert;

		// Token: 0x0400171F RID: 5919
		[SerializeField]
		private float _deadZone;

		// Token: 0x04001720 RID: 5920
		[SerializeField]
		private float _zero;

		// Token: 0x04001721 RID: 5921
		[SerializeField]
		private float _min;

		// Token: 0x04001722 RID: 5922
		[SerializeField]
		private float _max;

		// Token: 0x04001723 RID: 5923
		[SerializeField]
		private AxisSensitivityType _sensitivityType;

		// Token: 0x04001724 RID: 5924
		[SerializeField]
		private float _sensitivity = 1f;

		// Token: 0x04001725 RID: 5925
		[SerializeField]
		private AnimationCurve _sensitivityCurve;
	}
}
