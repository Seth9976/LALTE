using System;
using Rewired.ComponentControls.Data;
using Rewired.Internal;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003EC RID: 1004
	[AddComponentMenu("Rewired/Tilt Control")]
	[DisallowMultipleComponent]
	[Serializable]
	public sealed class TiltControl : CustomControllerControl
	{
		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002786 RID: 10118 RVA: 0x0002BCF5 File Offset: 0x00029EF5
		// (set) Token: 0x06002787 RID: 10119 RVA: 0x0002BCFD File Offset: 0x00029EFD
		public TiltControl.TiltDirection axesToUse
		{
			get
			{
				return this._allowedTiltDirections;
			}
			set
			{
				if (this._allowedTiltDirections == value)
				{
					return;
				}
				this.VvprdUXsRpoGZcyGTjtAuYGobjeO(value);
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06002788 RID: 10120 RVA: 0x0002BD16 File Offset: 0x00029F16
		public CustomControllerElementTargetSetForFloat horizontalTiltCustomControllerElement
		{
			get
			{
				return this._horizontalTiltCustomControllerElement;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06002789 RID: 10121 RVA: 0x0002BD1E File Offset: 0x00029F1E
		// (set) Token: 0x0600278A RID: 10122 RVA: 0x0002BD26 File Offset: 0x00029F26
		public float horizontalTiltLimit
		{
			get
			{
				return this._horizontalTiltLimit;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, 180f);
				if (this._horizontalTiltLimit == value)
				{
					return;
				}
				this._horizontalTiltLimit = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600278B RID: 10123 RVA: 0x0002BD51 File Offset: 0x00029F51
		// (set) Token: 0x0600278C RID: 10124 RVA: 0x0002BD59 File Offset: 0x00029F59
		public float horizontalRestAngle
		{
			get
			{
				return this._horizontalRestAngle;
			}
			set
			{
				value = MathTools.Clamp(value, -90f, 90f);
				if (this._horizontalRestAngle == value)
				{
					return;
				}
				this._horizontalRestAngle = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x0600278D RID: 10125 RVA: 0x0002BD84 File Offset: 0x00029F84
		public CustomControllerElementTargetSetForFloat forwardTiltCustomControllerElement
		{
			get
			{
				return this._forwardTiltCustomControllerElement;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x0002BD8C File Offset: 0x00029F8C
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x0002BD94 File Offset: 0x00029F94
		public float forwardTiltLimit
		{
			get
			{
				return this._forwardTiltLimit;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, 180f);
				if (this._forwardTiltLimit == value)
				{
					return;
				}
				this._forwardTiltLimit = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x0002BDBF File Offset: 0x00029FBF
		// (set) Token: 0x06002791 RID: 10129 RVA: 0x0002BDC7 File Offset: 0x00029FC7
		public float forwardRestAngle
		{
			get
			{
				return this._forwardRestAngle;
			}
			set
			{
				value = MathTools.Clamp(value, -90f, 90f);
				if (this._forwardRestAngle == value)
				{
					return;
				}
				this._forwardRestAngle = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x0002BDF2 File Offset: 0x00029FF2
		public AxisCalibration horizontalAxisCalibration
		{
			get
			{
				return this._axis2D.xAxis.calibration;
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002793 RID: 10131 RVA: 0x0002BE04 File Offset: 0x0002A004
		public AxisCalibration verticalAxisCalibration
		{
			get
			{
				return this._axis2D.yAxis.calibration;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0002BE16 File Offset: 0x0002A016
		[Obsolete("Use axis2DCalibration instead.", false)]
		public Axis2DCalibration deadZoneType
		{
			get
			{
				return this._axis2D.calibration;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002795 RID: 10133 RVA: 0x0002BE16 File Offset: 0x0002A016
		public Axis2DCalibration axis2DCalibration
		{
			get
			{
				return this._axis2D.calibration;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002796 RID: 10134 RVA: 0x0002BE23 File Offset: 0x0002A023
		internal StandaloneAxis2D TqleqsfoDfTnvAttaCArtubYFGdWA
		{
			get
			{
				return this._axis2D;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002797 RID: 10135 RVA: 0x0002BE2B File Offset: 0x0002A02B
		private Vector3 dUFvHsQoOiOXCMQGqWkBJDCvvaBu
		{
			get
			{
				if (this._getAccelerationValue == null)
				{
					return Input.acceleration;
				}
				return this._getAccelerationValue.Invoke();
			}
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000A2820 File Offset: 0x000A0A20
		[CustomObfuscation(rename = false)]
		internal TiltControl()
		{
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x0002BE46 File Offset: 0x0002A046
		public void SetAccelerationSourceCallback(Func<Vector3> callback)
		{
			this._getAccelerationValue = callback;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000A2878 File Offset: 0x000A0A78
		public void SetRestOrientation()
		{
			Vector3 vector = this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu;
			this.horizontalRestAngle = Mathf.Atan2(vector.x, -vector.y) * 57.29578f * -1f;
			this.forwardRestAngle = Mathf.Atan2(vector.z, -vector.y) * 57.29578f * -1f;
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x0002BE4F File Offset: 0x0002A04F
		[CustomObfuscation(rename = false)]
		internal override void OnValidate()
		{
			base.OnValidate();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.epDpKZRLfpHiCFSRNITjclFdmNHe();
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x0002BE66 File Offset: 0x0002A066
		internal override bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			if (!base.qDaaaoaIPjqPYtzbSvUjpVUseEGuA())
			{
				return false;
			}
			this.epDpKZRLfpHiCFSRNITjclFdmNHe();
			return true;
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x0002BE79 File Offset: 0x0002A079
		internal override void MNgFrCujKeCDBKGisUtItwvkrBAUA()
		{
			base.MNgFrCujKeCDBKGisUtItwvkrBAUA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.AHDycyYmDPFvqRbKXRTuXfCilIWp();
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000A28D4 File Offset: 0x000A0AD4
		internal override void iWpgjtHAjzPWaqRcNdtziJcgtGEPA()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			if (this._useFAxis)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._forwardTiltCustomControllerElement, this._axis2D.yAxis.value, this._axis2D.yAxis.buttonActivationThreshold);
			}
			if (this._useHAxis)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._horizontalTiltCustomControllerElement, this._axis2D.xAxis.value, this._axis2D.xAxis.buttonActivationThreshold);
			}
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000A295C File Offset: 0x000A0B5C
		public override void ClearValue()
		{
			this._axis2D.xAxis.Clear();
			this._axis2D.yAxis.Clear();
			if (this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._horizontalTiltCustomControllerElement);
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._forwardTiltCustomControllerElement);
			}
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000A29B4 File Offset: 0x000A0BB4
		private void AHDycyYmDPFvqRbKXRTuXfCilIWp()
		{
			if (this._useHAxis)
			{
				float num;
				if (this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu == Vector3.zero)
				{
					num = 0f;
				}
				else
				{
					float num2 = Mathf.Atan2(this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu.x, -this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu.y) * 57.29578f + this._horizontalRestAngle;
					num = Mathf.InverseLerp(-this._horizontalTiltLimit, this._horizontalTiltLimit, num2) * 2f - 1f;
				}
				this._axis2D.xAxis.SetRawValue(num);
			}
			if (this._useFAxis)
			{
				float num3;
				if (this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu == Vector3.zero)
				{
					num3 = 0f;
				}
				else
				{
					float num4 = Mathf.Atan2(this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu.z, -this.dUFvHsQoOiOXCMQGqWkBJDCvvaBu.y) * 57.29578f + this._forwardRestAngle;
					num3 = Mathf.InverseLerp(-this._forwardTiltLimit, this._forwardTiltLimit, num4) * 2f - 1f;
				}
				this._axis2D.yAxis.SetRawValue(-num3);
			}
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000A2ABC File Offset: 0x000A0CBC
		private void epDpKZRLfpHiCFSRNITjclFdmNHe()
		{
			this.VvprdUXsRpoGZcyGTjtAuYGobjeO(this._allowedTiltDirections);
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			if (this._useHAxis)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ValidateElements(this._horizontalTiltCustomControllerElement);
			}
			if (this._useFAxis)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ValidateElements(this._forwardTiltCustomControllerElement);
			}
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000A2B14 File Offset: 0x000A0D14
		private void VvprdUXsRpoGZcyGTjtAuYGobjeO(TiltControl.TiltDirection A_1)
		{
			bool flag = A_1 == TiltControl.TiltDirection.Both || A_1 == TiltControl.TiltDirection.Horizontal;
			if (this._useHAxis != flag)
			{
				this._useHAxis = flag;
				if (!flag && this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
				{
					base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._horizontalTiltCustomControllerElement);
				}
			}
			bool flag2 = A_1 == TiltControl.TiltDirection.Both || A_1 == TiltControl.TiltDirection.Forward;
			if (this._useFAxis != flag2)
			{
				this._useFAxis = flag2;
				if (!flag2 && this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
				{
					base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._forwardTiltCustomControllerElement);
				}
			}
			this._allowedTiltDirections = A_1;
		}

		// Token: 0x040018B5 RID: 6325
		private const float maxFullTiltAngle = 180f;

		// Token: 0x040018B6 RID: 6326
		private const float maxAngleOffset = 90f;

		// Token: 0x040018B7 RID: 6327
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The tilt directions in which movement is allowed. You can restrict movement to one or both directions.")]
		private TiltControl.TiltDirection _allowedTiltDirections;

		// Token: 0x040018B8 RID: 6328
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The Custom Controller element that will receive input values from the X axis.")]
		private CustomControllerElementTargetSetForFloat _horizontalTiltCustomControllerElement = new CustomControllerElementTargetSetForFloat();

		// Token: 0x040018B9 RID: 6329
		[CustomObfuscation(rename = false)]
		[Range(0f, 180f)]
		[Tooltip("The maximum horizontal tilt angle in degrees. When the device is tilted to this angle or further in either direction, the axis will return a value of 1/-1.")]
		[SerializeField]
		private float _horizontalTiltLimit = 25f;

		// Token: 0x040018BA RID: 6330
		[Tooltip("The offset angle from horizontal which will be considered the resting angle. This represents the angle at which the user holds the device without generating tilt.")]
		[Range(-90f, 90f)]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _horizontalRestAngle;

		// Token: 0x040018BB RID: 6331
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The Custom Controller element that will receive input values from the Y axis.")]
		private CustomControllerElementTargetSetForFloat _forwardTiltCustomControllerElement = new CustomControllerElementTargetSetForFloat();

		// Token: 0x040018BC RID: 6332
		[CustomObfuscation(rename = false)]
		[Range(0f, 180f)]
		[Tooltip("The maximum forward tilt angle in degrees. When the device is tilted to this angle or further in either direction, the axis will return a value of 1/-1.")]
		[SerializeField]
		private float _forwardTiltLimit = 25f;

		// Token: 0x040018BD RID: 6333
		[Range(-90f, 90f)]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The offset angle from vertical which will be considered the resting angle. This represents the angle at which the user holds the device without generating tilt. A typical value would be around 40 degrees.")]
		private float _forwardRestAngle = 40f;

		// Token: 0x040018BE RID: 6334
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The underlying 2D axis.")]
		private StandaloneAxis2D _axis2D = new StandaloneAxis2D();

		// Token: 0x040018BF RID: 6335
		private bool _useHAxis;

		// Token: 0x040018C0 RID: 6336
		private bool _useFAxis;

		// Token: 0x040018C1 RID: 6337
		private Func<Vector3> _getAccelerationValue;

		// Token: 0x020003ED RID: 1005
		public enum TiltDirection
		{
			// Token: 0x040018C3 RID: 6339
			Both,
			// Token: 0x040018C4 RID: 6340
			Horizontal,
			// Token: 0x040018C5 RID: 6341
			Forward
		}
	}
}
