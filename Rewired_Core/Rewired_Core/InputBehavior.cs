using System;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000134 RID: 308
	[Serializable]
	public sealed class InputBehavior
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0001AF06 File Offset: 0x00019106
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x0001AF0E File Offset: 0x0001910E
		public int id
		{
			get
			{
				return this._id;
			}
			internal set
			{
				this._id = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x0001AF17 File Offset: 0x00019117
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x0001AF1F File Offset: 0x0001911F
		public string name
		{
			get
			{
				return this._name;
			}
			internal set
			{
				this._name = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0001AF28 File Offset: 0x00019128
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x0001AF30 File Offset: 0x00019130
		public float joystickAxisSensitivity
		{
			get
			{
				return this._joystickAxisSensitivity;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._joystickAxisSensitivity = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x0001AF4B File Offset: 0x0001914B
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x0001AF53 File Offset: 0x00019153
		public bool digitalAxisSimulation
		{
			get
			{
				return this._digitalAxisSimulation;
			}
			set
			{
				this._digitalAxisSimulation = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0001AF5C File Offset: 0x0001915C
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x0001AF64 File Offset: 0x00019164
		public bool digitalAxisSnap
		{
			get
			{
				return this._digitalAxisSnap;
			}
			set
			{
				this._digitalAxisSnap = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0001AF6D File Offset: 0x0001916D
		// (set) Token: 0x06000CE4 RID: 3300 RVA: 0x0001AF75 File Offset: 0x00019175
		public bool digitalAxisInstantReverse
		{
			get
			{
				return this._digitalAxisInstantReverse;
			}
			set
			{
				this._digitalAxisInstantReverse = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0001AF7E File Offset: 0x0001917E
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x0001AF86 File Offset: 0x00019186
		public float digitalAxisGravity
		{
			get
			{
				return this._digitalAxisGravity;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._digitalAxisGravity = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0001AFA1 File Offset: 0x000191A1
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x0001AFA9 File Offset: 0x000191A9
		public float digitalAxisSensitivity
		{
			get
			{
				return this._digitalAxisSensitivity;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._digitalAxisSensitivity = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x0001AFC4 File Offset: 0x000191C4
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x0001AFCC File Offset: 0x000191CC
		public MouseXYAxisMode mouseXYAxisMode
		{
			get
			{
				return this._mouseXYAxisMode;
			}
			set
			{
				this._mouseXYAxisMode = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x0001AFD5 File Offset: 0x000191D5
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x0001AFDD File Offset: 0x000191DD
		public MouseOtherAxisMode mouseOtherAxisMode
		{
			get
			{
				return this._mouseOtherAxisMode;
			}
			set
			{
				this._mouseOtherAxisMode = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x0001AFE6 File Offset: 0x000191E6
		// (set) Token: 0x06000CEE RID: 3310 RVA: 0x0001AFEE File Offset: 0x000191EE
		public float mouseXYAxisSensitivity
		{
			get
			{
				return this._mouseXYAxisSensitivity;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._mouseXYAxisSensitivity = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x0001B009 File Offset: 0x00019209
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x0001B011 File Offset: 0x00019211
		public MouseXYAxisDeltaCalc mouseXYAxisDeltaCalc
		{
			get
			{
				return this._mouseXYAxisDeltaCalc;
			}
			set
			{
				this._mouseXYAxisDeltaCalc = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0001B01A File Offset: 0x0001921A
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x0001B022 File Offset: 0x00019222
		public float mouseOtherAxisSensitivity
		{
			get
			{
				return this._mouseOtherAxisSensitivity;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._mouseOtherAxisSensitivity = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0001B03D File Offset: 0x0001923D
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x0001B045 File Offset: 0x00019245
		public float customControllerAxisSensitivity
		{
			get
			{
				return this._customControllerAxisSensitivity;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._customControllerAxisSensitivity = value;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x0001B060 File Offset: 0x00019260
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x0001B068 File Offset: 0x00019268
		public float buttonDoublePressSpeed
		{
			get
			{
				return this._buttonDoublePressSpeed;
			}
			set
			{
				value = MathTools.Clamp(value, 0.01f, 10f);
				this._buttonDoublePressSpeed = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x0001B083 File Offset: 0x00019283
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x0001B08B File Offset: 0x0001928B
		public float buttonShortPressTime
		{
			get
			{
				return this._buttonShortPressTime;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.MaxValue);
				this._buttonShortPressTime = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x0001B0A6 File Offset: 0x000192A6
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x0001B0AE File Offset: 0x000192AE
		public float buttonShortPressExpiresIn
		{
			get
			{
				return this._buttonShortPressExpiresIn;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.MaxValue);
				this._buttonShortPressExpiresIn = value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x0001B0C9 File Offset: 0x000192C9
		// (set) Token: 0x06000CFC RID: 3324 RVA: 0x0001B0D1 File Offset: 0x000192D1
		public float buttonLongPressTime
		{
			get
			{
				return this._buttonLongPressTime;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.MaxValue);
				this._buttonLongPressTime = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x0001B0EC File Offset: 0x000192EC
		// (set) Token: 0x06000CFE RID: 3326 RVA: 0x0001B0F4 File Offset: 0x000192F4
		public float buttonLongPressExpiresIn
		{
			get
			{
				return this._buttonLongPressExpiresIn;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.MaxValue);
				this._buttonLongPressExpiresIn = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x0001B10F File Offset: 0x0001930F
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x0001B117 File Offset: 0x00019317
		public float buttonDeadZone
		{
			get
			{
				return this._buttonDeadZone;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, 1f);
				this._buttonDeadZone = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x0001B132 File Offset: 0x00019332
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x0001B13A File Offset: 0x0001933A
		public float buttonDownBuffer
		{
			get
			{
				return this._buttonDownBuffer;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, float.PositiveInfinity);
				this._buttonDownBuffer = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x0001B155 File Offset: 0x00019355
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x0001B15D File Offset: 0x0001935D
		public float buttonRepeatRate
		{
			get
			{
				return this._buttonRepeatRate;
			}
			set
			{
				value = MathTools.Max(0.001f, value);
				this._buttonRepeatRate = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x0001B173 File Offset: 0x00019373
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x0001B17B File Offset: 0x0001937B
		public float buttonRepeatDelay
		{
			get
			{
				return this._buttonRepeatDelay;
			}
			set
			{
				value = MathTools.Max(0f, value);
				this._buttonRepeatDelay = value;
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0005B988 File Offset: 0x00059B88
		public InputBehavior()
		{
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0001B191 File Offset: 0x00019391
		public InputBehavior(InputBehavior A_1)
			: this()
		{
			InputBehavior.zPnKbrAuNSKLoYpeZKZMnUInQZdq(A_1, this, true);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0005B9DC File Offset: 0x00059BDC
		public string ToXmlString()
		{
			try
			{
				return this.rLimWiGZCDKRTVbHiPXCoiRUQzfq().ToXmlString(true);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing InputBehavior to XML. " + ex.Message);
			}
			return string.Empty;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0005BA28 File Offset: 0x00059C28
		public bool ImportXmlString(string xmlString)
		{
			bool flag;
			try
			{
				this.MAKHruUSHOCMJiFapEPZiybAMfgD(SerializedObject.FromXml(base.GetType(), xmlString));
				flag = true;
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error reading InputBehavior from XML. " + ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0005BA78 File Offset: 0x00059C78
		public string ToJsonString()
		{
			try
			{
				return this.rLimWiGZCDKRTVbHiPXCoiRUQzfq().ToJsonString();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing InputBehavior to JSON. " + ex.Message);
			}
			return string.Empty;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0005BAC4 File Offset: 0x00059CC4
		public bool ImportJsonString(string jsonString)
		{
			bool flag;
			try
			{
				this.MAKHruUSHOCMJiFapEPZiybAMfgD(SerializedObject.FromJson(base.GetType(), jsonString));
				flag = true;
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error reading InputBehavior from JSON. " + ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0001B1A1 File Offset: 0x000193A1
		public bool ImportData(InputBehavior inputBehavior)
		{
			if (inputBehavior == null)
			{
				return false;
			}
			InputBehavior.zPnKbrAuNSKLoYpeZKZMnUInQZdq(inputBehavior, this, false);
			return true;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0001B1B1 File Offset: 0x000193B1
		public InputBehavior Clone()
		{
			return new InputBehavior(this);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0005BB14 File Offset: 0x00059D14
		public void Reset()
		{
			InputBehavior inputBehavior = ReInput.mapping.zgPtjuVBfMuvTzfcUpXfcFsQKyOk(this._id);
			if (inputBehavior == null)
			{
				return;
			}
			InputBehavior.zPnKbrAuNSKLoYpeZKZMnUInQZdq(inputBehavior, this, true);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0005BB40 File Offset: 0x00059D40
		internal SerializedObject rLimWiGZCDKRTVbHiPXCoiRUQzfq()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			serializedObject.Add<int>("dataVersion", 5, SerializedObject.FieldOptions.ExculdeFromXml);
			serializedObject.xmlInfo = new SerializedObject.XmlInfo();
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "dataVersion",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = 5.ToString()
			});
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "id",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = this._id.ToString()
			});
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xmlns",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "xsi",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = "http://www.w3.org/2001/XMLSchema-instance"
			});
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xsi",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "schemaLocation",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = string.Format("{0} {1}{2}{3}{4}{5}", new object[]
				{
					"http://guavaman.com/rewired",
					"http://guavaman.com/schemas/rewired/",
					"1.4",
					"/",
					base.GetType().Name,
					".xsd"
				})
			});
			serializedObject.Add<int>("id", this._id, SerializedObject.FieldOptions.None);
			serializedObject.Add<string>("name", this._name, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("joystickAxisSensitivity", this._joystickAxisSensitivity, SerializedObject.FieldOptions.None);
			serializedObject.Add<bool>("digitalAxisSimulation", this._digitalAxisSimulation, SerializedObject.FieldOptions.None);
			serializedObject.Add<bool>("digitalAxisSnap", this._digitalAxisSnap, SerializedObject.FieldOptions.None);
			serializedObject.Add<bool>("digitalAxisInstantReverse", this._digitalAxisInstantReverse, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("digitalAxisGravity", this._digitalAxisGravity, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("digitalAxisSensitivity", this._digitalAxisSensitivity, SerializedObject.FieldOptions.None);
			serializedObject.Add<MouseXYAxisMode>("mouseXYAxisMode", this._mouseXYAxisMode, SerializedObject.FieldOptions.None);
			serializedObject.Add<MouseOtherAxisMode>("mouseOtherAxisMode", this._mouseOtherAxisMode, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("mouseXYAxisSensitivity", this._mouseXYAxisSensitivity, SerializedObject.FieldOptions.None);
			serializedObject.Add<MouseXYAxisDeltaCalc>("mouseXYAxisDeltaCalc", this._mouseXYAxisDeltaCalc, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("mouseOtherAxisSensitivity", this._mouseOtherAxisSensitivity, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("customControllerAxisSensitivity", this._customControllerAxisSensitivity, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonDoublePressSpeed", this._buttonDoublePressSpeed, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonShortPressTime", this._buttonShortPressTime, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonShortPressExpiresIn", this._buttonShortPressExpiresIn, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonLongPressTime", this._buttonLongPressTime, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonLongPressExpiresIn", this._buttonLongPressExpiresIn, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonDeadZone", this._buttonDeadZone, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonDownBuffer", this._buttonDownBuffer, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonRepeatRate", this._buttonRepeatRate, SerializedObject.FieldOptions.None);
			serializedObject.Add<float>("buttonRepeatDelay", this._buttonRepeatDelay, SerializedObject.FieldOptions.None);
			return serializedObject;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0005BE30 File Offset: 0x0005A030
		internal void MAKHruUSHOCMJiFapEPZiybAMfgD(SerializedObject A_1)
		{
			this.Reset();
			A_1.TryGetDeserializedValueByRef<float>("joystickAxisSensitivity", ref this._joystickAxisSensitivity);
			A_1.TryGetDeserializedValueByRef<bool>("digitalAxisSimulation", ref this._digitalAxisSimulation);
			A_1.TryGetDeserializedValueByRef<bool>("digitalAxisSnap", ref this._digitalAxisSnap);
			A_1.TryGetDeserializedValueByRef<bool>("digitalAxisInstantReverse", ref this._digitalAxisInstantReverse);
			A_1.TryGetDeserializedValueByRef<float>("digitalAxisGravity", ref this._digitalAxisGravity);
			A_1.TryGetDeserializedValueByRef<float>("digitalAxisSensitivity", ref this._digitalAxisSensitivity);
			A_1.TryGetDeserializedValueByRef<MouseXYAxisMode>("mouseXYAxisMode", ref this._mouseXYAxisMode);
			A_1.TryGetDeserializedValueByRef<MouseOtherAxisMode>("mouseOtherAxisMode", ref this._mouseOtherAxisMode);
			A_1.TryGetDeserializedValueByRef<float>("mouseXYAxisSensitivity", ref this._mouseXYAxisSensitivity);
			A_1.TryGetDeserializedValueByRef<MouseXYAxisDeltaCalc>("mouseXYAxisDeltaCalc", ref this._mouseXYAxisDeltaCalc);
			A_1.TryGetDeserializedValueByRef<float>("mouseOtherAxisSensitivity", ref this._mouseOtherAxisSensitivity);
			A_1.TryGetDeserializedValueByRef<float>("customControllerAxisSensitivity", ref this._customControllerAxisSensitivity);
			A_1.TryGetDeserializedValueByRef<float>("buttonDoublePressSpeed", ref this._buttonDoublePressSpeed);
			A_1.TryGetDeserializedValueByRef<float>("buttonShortPressTime", ref this._buttonShortPressTime);
			A_1.TryGetDeserializedValueByRef<float>("buttonShortPressExpiresIn", ref this._buttonShortPressExpiresIn);
			A_1.TryGetDeserializedValueByRef<float>("buttonLongPressTime", ref this._buttonLongPressTime);
			A_1.TryGetDeserializedValueByRef<float>("buttonLongPressExpiresIn", ref this._buttonLongPressExpiresIn);
			A_1.TryGetDeserializedValueByRef<float>("buttonDeadZone", ref this._buttonDeadZone);
			A_1.TryGetDeserializedValueByRef<float>("buttonDownBuffer", ref this._buttonDownBuffer);
			A_1.TryGetDeserializedValueByRef<float>("buttonRepeatRate", ref this._buttonRepeatRate);
			A_1.TryGetDeserializedValueByRef<float>("buttonRepeatDelay", ref this._buttonRepeatDelay);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0005BFC0 File Offset: 0x0005A1C0
		private static void zPnKbrAuNSKLoYpeZKZMnUInQZdq(InputBehavior A_0, InputBehavior A_1, bool A_2)
		{
			if (A_2)
			{
				A_1._id = A_0._id;
			}
			A_1._name = A_0._name;
			A_1._joystickAxisSensitivity = A_0._joystickAxisSensitivity;
			A_1._digitalAxisSimulation = A_0._digitalAxisSimulation;
			A_1._digitalAxisSnap = A_0._digitalAxisSnap;
			A_1._digitalAxisInstantReverse = A_0._digitalAxisInstantReverse;
			A_1._digitalAxisGravity = A_0._digitalAxisGravity;
			A_1._digitalAxisSensitivity = A_0._digitalAxisSensitivity;
			A_1._mouseXYAxisMode = A_0._mouseXYAxisMode;
			A_1._mouseOtherAxisMode = A_0._mouseOtherAxisMode;
			A_1._mouseXYAxisSensitivity = A_0._mouseXYAxisSensitivity;
			A_1._mouseOtherAxisSensitivity = A_0._mouseOtherAxisSensitivity;
			A_1._mouseXYAxisDeltaCalc = A_0._mouseXYAxisDeltaCalc;
			A_1._customControllerAxisSensitivity = A_0._customControllerAxisSensitivity;
			A_1._buttonDoublePressSpeed = A_0._buttonDoublePressSpeed;
			A_1._buttonShortPressTime = A_0._buttonShortPressTime;
			A_1._buttonShortPressExpiresIn = A_0._buttonShortPressExpiresIn;
			A_1._buttonLongPressTime = A_0._buttonLongPressTime;
			A_1._buttonLongPressExpiresIn = A_0._buttonLongPressExpiresIn;
			A_1._buttonDeadZone = A_0._buttonDeadZone;
			A_1._buttonDownBuffer = A_0._buttonDownBuffer;
			A_1._buttonRepeatRate = A_0._buttonRepeatRate;
			A_1._buttonRepeatDelay = A_0._buttonRepeatDelay;
		}

		// Token: 0x0400083A RID: 2106
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int _id;

		// Token: 0x0400083B RID: 2107
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _name;

		// Token: 0x0400083C RID: 2108
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _joystickAxisSensitivity = 1f;

		// Token: 0x0400083D RID: 2109
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _digitalAxisSimulation = true;

		// Token: 0x0400083E RID: 2110
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _digitalAxisSnap;

		// Token: 0x0400083F RID: 2111
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _digitalAxisInstantReverse;

		// Token: 0x04000840 RID: 2112
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _digitalAxisGravity;

		// Token: 0x04000841 RID: 2113
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _digitalAxisSensitivity;

		// Token: 0x04000842 RID: 2114
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private MouseXYAxisMode _mouseXYAxisMode;

		// Token: 0x04000843 RID: 2115
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private MouseOtherAxisMode _mouseOtherAxisMode;

		// Token: 0x04000844 RID: 2116
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _mouseXYAxisSensitivity;

		// Token: 0x04000845 RID: 2117
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private MouseXYAxisDeltaCalc _mouseXYAxisDeltaCalc;

		// Token: 0x04000846 RID: 2118
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _mouseOtherAxisSensitivity;

		// Token: 0x04000847 RID: 2119
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _customControllerAxisSensitivity = 1f;

		// Token: 0x04000848 RID: 2120
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _buttonDoublePressSpeed;

		// Token: 0x04000849 RID: 2121
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _buttonShortPressTime = 0.25f;

		// Token: 0x0400084A RID: 2122
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _buttonShortPressExpiresIn;

		// Token: 0x0400084B RID: 2123
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _buttonLongPressTime = 1f;

		// Token: 0x0400084C RID: 2124
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _buttonLongPressExpiresIn;

		// Token: 0x0400084D RID: 2125
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _buttonDeadZone;

		// Token: 0x0400084E RID: 2126
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _buttonDownBuffer;

		// Token: 0x0400084F RID: 2127
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _buttonRepeatRate = 30f;

		// Token: 0x04000850 RID: 2128
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _buttonRepeatDelay;
	}
}
