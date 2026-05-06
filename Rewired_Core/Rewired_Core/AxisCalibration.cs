using System;
using System.Collections.Generic;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000109 RID: 265
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Serializable]
	public sealed class AxisCalibration
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00018D9A File Offset: 0x00016F9A
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x00018DA2 File Offset: 0x00016FA2
		public bool enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				this._enabled = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00018DAB File Offset: 0x00016FAB
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x00018DB3 File Offset: 0x00016FB3
		public float deadZone
		{
			get
			{
				return this._deadZone;
			}
			set
			{
				this._deadZone = MathTools.Abs(value);
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x00018DC1 File Offset: 0x00016FC1
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x00018DC9 File Offset: 0x00016FC9
		public float calibratedZero
		{
			get
			{
				return this._calibratedZero;
			}
			set
			{
				this._calibratedZero = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00018DD2 File Offset: 0x00016FD2
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x00018DDA File Offset: 0x00016FDA
		public float calibratedMin
		{
			get
			{
				return this._calibratedMin;
			}
			set
			{
				this._calibratedMin = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00018DE3 File Offset: 0x00016FE3
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00018DEB File Offset: 0x00016FEB
		public float calibratedMax
		{
			get
			{
				return this._calibratedMax;
			}
			set
			{
				this._calibratedMax = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00018DF4 File Offset: 0x00016FF4
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00018DFC File Offset: 0x00016FFC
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

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00018E05 File Offset: 0x00017005
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x00018E0D File Offset: 0x0001700D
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

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00018E16 File Offset: 0x00017016
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x00018E1E File Offset: 0x0001701E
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

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x00018E27 File Offset: 0x00017027
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x00018E2F File Offset: 0x0001702F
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

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00018E38 File Offset: 0x00017038
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00018E40 File Offset: 0x00017040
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

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00018E49 File Offset: 0x00017049
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00018E51 File Offset: 0x00017051
		internal AlternateAxisCalibrationType calibrationMode
		{
			get
			{
				return this._calibrationMode;
			}
			set
			{
				if (value == this._calibrationMode)
				{
					return;
				}
				this._calibrationMode = value;
				this.Reset();
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00051254 File Offset: 0x0004F454
		internal AxisCalibration()
		{
			Dictionary<int, AxisCalibrationInfo> dictionary = new Dictionary<int, AxisCalibrationInfo>();
			dictionary.Add(0, AxisCalibrationInfo.vJUdresZynVVyliebazUCNTVAkOi(AxisCalibrationData.Default));
			this._hardwareCalibrations = dictionary;
			this._enabled = true;
			this._applyRangeCalibration = true;
			base..ctor();
			this.CreateDefaultHardwareCalibration(this.GetData());
			this.Reset();
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x000512A4 File Offset: 0x0004F4A4
		internal AxisCalibration(bool A_1, Dictionary<int, AxisCalibrationInfo> A_2, float A_3, float A_4, float A_5, float A_6, bool A_7, bool A_8, AxisSensitivityType A_9, float A_10, AnimationCurve A_11)
		{
			Dictionary<int, AxisCalibrationInfo> dictionary = new Dictionary<int, AxisCalibrationInfo>();
			dictionary.Add(0, AxisCalibrationInfo.vJUdresZynVVyliebazUCNTVAkOi(AxisCalibrationData.Default));
			this._hardwareCalibrations = dictionary;
			this._enabled = true;
			this._applyRangeCalibration = true;
			base..ctor();
			this._enabled = A_1;
			this._deadZone = A_3;
			this._calibratedZero = A_4;
			this._calibratedMin = A_5;
			this._calibratedMax = A_6;
			this._invert = A_7;
			this._sensitivityType = A_9;
			this._sensitivity = A_10;
			this._sensitivityCurve = A_11;
			this._applyRangeCalibration = A_8;
			this.InitHardwareCalibrations(A_2, this.GetData());
			this.Reset();
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00051344 File Offset: 0x0004F544
		internal AxisCalibration(AxisCalibrationData A_1)
		{
			Dictionary<int, AxisCalibrationInfo> dictionary = new Dictionary<int, AxisCalibrationInfo>();
			dictionary.Add(0, AxisCalibrationInfo.vJUdresZynVVyliebazUCNTVAkOi(AxisCalibrationData.Default));
			this._hardwareCalibrations = dictionary;
			this._enabled = true;
			this._applyRangeCalibration = true;
			base..ctor();
			this._enabled = A_1.enabled;
			this.InitHardwareCalibrations(A_1.calibrations, A_1);
			this.Reset();
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x000513A0 File Offset: 0x0004F5A0
		internal void CopyFrom(AxisCalibration data, bool copyHardwareData)
		{
			if (data == null)
			{
				return;
			}
			if (copyHardwareData)
			{
				this._hardwareCalibrations = MiscTools.DeepClone<int, AxisCalibrationInfo>(data._hardwareCalibrations);
			}
			this._enabled = data._enabled;
			this._deadZone = MathTools.Abs(data._deadZone);
			this._calibratedZero = data._calibratedZero;
			this._calibratedMin = data._calibratedMin;
			this._calibratedMax = data._calibratedMax;
			this._invert = data._invert;
			this._applyRangeCalibration = data._applyRangeCalibration;
			this._sensitivityType = data._sensitivityType;
			this._sensitivity = data._sensitivity;
			this._sensitivityCurve = UnityTools.Copy(data._sensitivityCurve);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00018E6A File Offset: 0x0001706A
		public float GetCalibratedValue(float value)
		{
			return this.GetCalibratedValue(value, this._deadZone, true, true);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00051448 File Offset: 0x0004F648
		internal float GetCalibratedValue(float value, float customDeadzone, bool applySensitivity, bool applyInversion)
		{
			if (!this._enabled)
			{
				return 0f;
			}
			if (this._applyRangeCalibration)
			{
				return InputTools.GetCalibratedAxisValueClamped(value, this._calibratedZero, this._calibratedMin, this._calibratedMax, customDeadzone, applyInversion && this._invert, applySensitivity, this._sensitivityType, this._sensitivity, this._sensitivityCurve);
			}
			return InputTools.GetCalibratedAxisValue(value, customDeadzone, applyInversion && this._invert, applySensitivity, this._sensitivityType, this._sensitivity, this._sensitivityCurve);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00018E7B File Offset: 0x0001707B
		public float GetCalibratedValue(float value, AxisRange axisRange)
		{
			return this.GetCalibratedValue(value, axisRange, this._deadZone, true, true);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000514CC File Offset: 0x0004F6CC
		internal float GetCalibratedValue(float value, AxisRange axisRange, float customDeadzone, bool applySensitivity, bool applyInversion)
		{
			if (!this._enabled)
			{
				return 0f;
			}
			if (this._applyRangeCalibration)
			{
				value = InputTools.GetCalibratedAxisValueClamped(value, this._calibratedZero, this._calibratedMin, this._calibratedMax, customDeadzone, false, applySensitivity, this._sensitivityType, this._sensitivity, this._sensitivityCurve);
			}
			else
			{
				value = InputTools.GetCalibratedAxisValue(value, customDeadzone, false, applySensitivity, this._sensitivityType, this._sensitivity, this._sensitivityCurve);
			}
			if (axisRange != AxisRange.Positive)
			{
				if (axisRange == AxisRange.Negative)
				{
					if (value > 0f)
					{
						return 0f;
					}
				}
			}
			else if (value < 0f)
			{
				return 0f;
			}
			if (MathTools.Approximately(value, 0f))
			{
				return 0f;
			}
			if (applyInversion && this._invert)
			{
				value *= -1f;
			}
			return value;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00051590 File Offset: 0x0004F790
		public AxisCalibrationData GetData()
		{
			return new AxisCalibrationData(this._enabled, this._deadZone, this._calibratedZero, this._calibratedMin, this._calibratedMax, this._invert, this._applyRangeCalibration, this._sensitivityType, this._sensitivity, this._sensitivityCurve)
			{
				calibrations = MiscTools.DeepClone<int, AxisCalibrationInfo>(this._hardwareCalibrations)
			};
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000515F4 File Offset: 0x0004F7F4
		public void SetData(AxisCalibrationData data)
		{
			this._enabled = data.enabled;
			this._deadZone = MathTools.Abs(data.deadZone);
			this._calibratedZero = data.zero;
			this._calibratedMin = data.min;
			this._calibratedMax = data.max;
			this._invert = data.invert;
			this._applyRangeCalibration = data.applyRangeCalibration;
			this._sensitivityType = data.sensitivityType;
			this._sensitivity = data.sensitivity;
			this._sensitivityCurve = data.sensitivityCurve;
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00051680 File Offset: 0x0004F880
		public void Reset()
		{
			this._enabled = true;
			AxisCalibrationInfo hardwareDefault = this.GetHardwareDefault();
			if (hardwareDefault == null)
			{
				Logger.LogError("Hardware default calibration info was not found.");
				return;
			}
			this._deadZone = hardwareDefault.deadZone;
			this._calibratedZero = hardwareDefault.zero;
			this._calibratedMin = hardwareDefault.min;
			this._calibratedMax = hardwareDefault.max;
			this._invert = hardwareDefault.invert;
			this._applyRangeCalibration = hardwareDefault.applyRangeCalibration;
			this._sensitivityType = hardwareDefault.sensitivityType;
			this._sensitivity = hardwareDefault.sensitivity;
			this._sensitivityCurve = UnityTools.Copy(hardwareDefault.sensitivityCurve);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0005171C File Offset: 0x0004F91C
		internal SerializedObject ExportData()
		{
			return new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object)
			{
				{
					"enabled",
					this._enabled,
					SerializedObject.FieldOptions.None
				},
				{
					"deadZone",
					this._deadZone,
					SerializedObject.FieldOptions.None
				},
				{
					"calibratedZero",
					this._calibratedZero,
					SerializedObject.FieldOptions.None
				},
				{
					"calibratedMin",
					this._calibratedMin,
					SerializedObject.FieldOptions.None
				},
				{
					"calibratedMax",
					this._calibratedMax,
					SerializedObject.FieldOptions.None
				},
				{
					"invert",
					this._invert,
					SerializedObject.FieldOptions.None
				},
				{
					"sensitivity",
					this._sensitivity,
					SerializedObject.FieldOptions.None
				},
				{
					"applyRangeCalibration",
					this._applyRangeCalibration,
					SerializedObject.FieldOptions.None
				},
				{
					"sensitivityType",
					this._sensitivityType,
					SerializedObject.FieldOptions.None
				},
				{
					"sensitivityCurve",
					this._sensitivityCurve,
					SerializedObject.FieldOptions.None
				}
			};
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000517EC File Offset: 0x0004F9EC
		internal void Import(SerializedObject serializedObject)
		{
			if (serializedObject == null)
			{
				return;
			}
			this.Reset();
			serializedObject.TryGetDeserializedValueByRef<bool>("enabled", ref this._enabled);
			serializedObject.TryGetDeserializedValueByRef<float>("deadZone", ref this._deadZone);
			serializedObject.TryGetDeserializedValueByRef<float>("calibratedZero", ref this._calibratedZero);
			serializedObject.TryGetDeserializedValueByRef<float>("calibratedMin", ref this._calibratedMin);
			serializedObject.TryGetDeserializedValueByRef<float>("calibratedMax", ref this._calibratedMax);
			serializedObject.TryGetDeserializedValueByRef<bool>("invert", ref this._invert);
			serializedObject.TryGetDeserializedValueByRef<float>("sensitivity", ref this._sensitivity);
			serializedObject.TryGetDeserializedValueByRef<bool>("applyRangeCalibration", ref this._applyRangeCalibration);
			serializedObject.TryGetDeserializedValueByRef<AxisSensitivityType>("sensitivityType", ref this._sensitivityType);
			serializedObject.TryGetDeserializedValueByRef<AnimationCurve>("sensitivityCurve", ref this._sensitivityCurve);
			this._deadZone = MathTools.Abs(this._deadZone);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000518C8 File Offset: 0x0004FAC8
		private void InitHardwareCalibrations(Dictionary<int, AxisCalibrationInfo> hardwareCalibrations, AxisCalibrationData defaultData)
		{
			this._hardwareCalibrations.Clear();
			if (hardwareCalibrations != null)
			{
				foreach (KeyValuePair<int, AxisCalibrationInfo> keyValuePair in hardwareCalibrations)
				{
					this._hardwareCalibrations.Add(keyValuePair.Key, MiscTools.DeepClone<AxisCalibrationInfo>(keyValuePair.Value));
				}
			}
			this.CreateDefaultHardwareCalibration(defaultData);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00051944 File Offset: 0x0004FB44
		private void CreateDefaultHardwareCalibration(AxisCalibrationData defaultData)
		{
			if (!this._hardwareCalibrations.ContainsKey(0))
			{
				AxisCalibrationInfo axisCalibrationInfo = AxisCalibrationInfo.vJUdresZynVVyliebazUCNTVAkOi(defaultData);
				this._hardwareCalibrations.Add(0, axisCalibrationInfo);
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00051974 File Offset: 0x0004FB74
		private AxisCalibrationInfo GetHardwareDefault()
		{
			AxisCalibrationInfo axisCalibrationInfo = null;
			if (this._calibrationMode == AlternateAxisCalibrationType.ThrottleZeroCenter && ReInput.configVars.throttleCalibrationMode == ThrottleCalibrationMode.NegativeOneToOne && this._hardwareCalibrations.TryGetValue(1, ref axisCalibrationInfo))
			{
				return axisCalibrationInfo;
			}
			this._hardwareCalibrations.TryGetValue(0, ref axisCalibrationInfo);
			return axisCalibrationInfo;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000519BC File Offset: 0x0004FBBC
		internal static AxisCalibration CreateRelative()
		{
			AxisSensitivityType axisSensitivityType = (ReInput.isReady ? ReInput.configVars.defaultAxisSensitivityType : AxisSensitivityType.Multiplier);
			bool flag = true;
			Dictionary<int, AxisCalibrationInfo> dictionary = new Dictionary<int, AxisCalibrationInfo>();
			dictionary.Add(0, new AxisCalibrationInfo(0f, 0f, -1f, 1f, false, false, axisSensitivityType, 1f, AnimationCurve.Linear(0f, 1f, 1f, 1f)));
			return new AxisCalibration(flag, dictionary, 0f, 0f, -1f, 1f, false, false, axisSensitivityType, 1f, AnimationCurve.Linear(0f, 1f, 1f, 1f));
		}

		// Token: 0x0400071B RID: 1819
		private AlternateAxisCalibrationType _calibrationMode;

		// Token: 0x0400071C RID: 1820
		private Dictionary<int, AxisCalibrationInfo> _hardwareCalibrations;

		// Token: 0x0400071D RID: 1821
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Enables or disables the Axis. A disabled Axis always returns a value of 0.")]
		private bool _enabled;

		// Token: 0x0400071E RID: 1822
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Enables or disables the Axis. A disabled Axis always returns a value of 0.")]
		private float _deadZone;

		// Token: 0x0400071F RID: 1823
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Enables or disables the Axis. A disabled Axis always returns a value of 0.")]
		private float _calibratedZero;

		// Token: 0x04000720 RID: 1824
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Gets or sets the minimum value. This can be used to transform the value to a new range.")]
		private float _calibratedMin;

		// Token: 0x04000721 RID: 1825
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Gets or sets the maximum value. This can be used to transform the value to a new range.")]
		private float _calibratedMax;

		// Token: 0x04000722 RID: 1826
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the final value will be multiplied by -1. This can be used to correct an inverted Axis.")]
		private bool _invert;

		// Token: 0x04000723 RID: 1827
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Determines how sensitivity will be calculated.\nIf sensitivityType is set to Multiplier or Power, the sensitivity property is used to calculate the value.\nIf sensitivityType is set to Curve, the sensitivityCurve property is used to calculate the value.")]
		private AxisSensitivityType _sensitivityType;

		// Token: 0x04000724 RID: 1828
		[SerializeField]
		[Tooltip("Gets or sets the sensitivity value.")]
		[FieldRange(0f, float.PositiveInfinity)]
		[CustomObfuscation(rename = false)]
		private float _sensitivity;

		// Token: 0x04000725 RID: 1829
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Gets or sets the sensitivity curve. The curve has no effect unless sensitivityType is set to Curve.")]
		private AnimationCurve _sensitivityCurve;

		// Token: 0x04000726 RID: 1830
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If enabled, calibratedMin, calibratedMax, and calibratedZero will be used to convert the value to a new range.\nIf disabled, calibratedMin, calibratedMax, and calibratedZero will have no effect on the final value.")]
		private bool _applyRangeCalibration;
	}
}
