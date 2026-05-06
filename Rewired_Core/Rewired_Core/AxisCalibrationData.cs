using System;
using System.Collections.Generic;
using Rewired.Data.Mapping;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200010A RID: 266
	public struct AxisCalibrationData
	{
		// Token: 0x060009E6 RID: 2534 RVA: 0x00051A60 File Offset: 0x0004FC60
		public AxisCalibrationData(bool A_1, float A_2, float A_3, float A_4, float A_5, bool A_6, bool A_7)
		{
			this.enabled = A_1;
			this.deadZone = A_2;
			this.zero = A_3;
			this.min = A_4;
			this.max = A_5;
			this.invert = A_6;
			this.applyRangeCalibration = A_7;
			this.sensitivity = 1f;
			this.sensitivityType = (ReInput.isReady ? ReInput.configVars.defaultAxisSensitivityType : AxisSensitivityType.Multiplier);
			this.sensitivityCurve = ((this.sensitivityType == AxisSensitivityType.Curve) ? AnimationCurve.Linear(-1f, 1f, 1f, 1f) : null);
			this.calibrations = null;
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00051AFC File Offset: 0x0004FCFC
		public AxisCalibrationData(bool A_1, float A_2, float A_3, float A_4, float A_5, bool A_6, bool A_7, float A_8)
		{
			this.enabled = A_1;
			this.deadZone = A_2;
			this.zero = A_3;
			this.min = A_4;
			this.max = A_5;
			this.invert = A_6;
			this.applyRangeCalibration = A_7;
			this.sensitivity = A_8;
			this.sensitivityType = (ReInput.isReady ? ReInput.configVars.defaultAxisSensitivityType : AxisSensitivityType.Multiplier);
			this.sensitivityCurve = ((this.sensitivityType == AxisSensitivityType.Curve) ? AnimationCurve.Linear(-1f, 1f, 1f, 1f) : null);
			this.calibrations = null;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00051B94 File Offset: 0x0004FD94
		public AxisCalibrationData(bool A_1, float A_2, float A_3, float A_4, float A_5, bool A_6, bool A_7, AxisSensitivityType A_8, float A_9, AnimationCurve A_10)
		{
			this.enabled = A_1;
			this.deadZone = A_2;
			this.zero = A_3;
			this.min = A_4;
			this.max = A_5;
			this.invert = A_6;
			this.applyRangeCalibration = A_7;
			this.sensitivityType = A_8;
			this.sensitivity = A_9;
			this.sensitivityCurve = A_10;
			this.calibrations = null;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00051BF8 File Offset: 0x0004FDF8
		public static AxisCalibrationData Default
		{
			get
			{
				AxisSensitivityType axisSensitivityType = (ReInput.isReady ? ReInput.configVars.defaultAxisSensitivityType : AxisSensitivityType.Multiplier);
				return new AxisCalibrationData(true, 0f, 0f, -1f, 1f, false, true, axisSensitivityType, 1f, (axisSensitivityType == AxisSensitivityType.Curve) ? AnimationCurve.Linear(-1f, 1f, 1f, 1f) : null);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x00051C5C File Offset: 0x0004FE5C
		[CustomObfuscation(rename = false)]
		internal static AxisCalibrationData Raw
		{
			get
			{
				AxisSensitivityType axisSensitivityType = (ReInput.isReady ? ReInput.configVars.defaultAxisSensitivityType : AxisSensitivityType.Multiplier);
				return new AxisCalibrationData(true, 0f, 0f, -1f, 1f, false, false, axisSensitivityType, 1f, (axisSensitivityType == AxisSensitivityType.Curve) ? AnimationCurve.Linear(-1f, 1f, 1f, 1f) : null);
			}
		}

		// Token: 0x04000727 RID: 1831
		public bool enabled;

		// Token: 0x04000728 RID: 1832
		public float deadZone;

		// Token: 0x04000729 RID: 1833
		public float zero;

		// Token: 0x0400072A RID: 1834
		public float min;

		// Token: 0x0400072B RID: 1835
		public float max;

		// Token: 0x0400072C RID: 1836
		public bool invert;

		// Token: 0x0400072D RID: 1837
		public AxisSensitivityType sensitivityType;

		// Token: 0x0400072E RID: 1838
		public float sensitivity;

		// Token: 0x0400072F RID: 1839
		public AnimationCurve sensitivityCurve;

		// Token: 0x04000730 RID: 1840
		public bool applyRangeCalibration;

		// Token: 0x04000731 RID: 1841
		[CustomObfuscation(rename = false)]
		internal Dictionary<int, AxisCalibrationInfo> calibrations;
	}
}
