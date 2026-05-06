using System;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Internal
{
	// Token: 0x0200043A RID: 1082
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	[Serializable]
	internal sealed class StandaloneAxis2D
	{
		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x0002F3C6 File Offset: 0x0002D5C6
		public Axis2DCalibration calibration
		{
			get
			{
				return this._calibration;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06002AF7 RID: 10999 RVA: 0x0002F3CE File Offset: 0x0002D5CE
		public StandaloneAxis xAxis
		{
			get
			{
				return this._xAxis;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x0002F3D6 File Offset: 0x0002D5D6
		public StandaloneAxis yAxis
		{
			get
			{
				return this._yAxis;
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x0002F3DE File Offset: 0x0002D5DE
		public Vector2 value
		{
			get
			{
				return this.GetCalibratedValue(this._xAxis, this._yAxis);
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x0002F3F2 File Offset: 0x0002D5F2
		public Vector2 valuePrev
		{
			get
			{
				return this.GetCalibratedValuePrev(this._xAxis, this._yAxis);
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x0002F406 File Offset: 0x0002D606
		public Vector2 valueDelta
		{
			get
			{
				return this.value - this.valuePrev;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x0002F419 File Offset: 0x0002D619
		public Vector2 rawValue
		{
			get
			{
				return new Vector2((this._xAxis != null) ? this._xAxis.value : 0f, (this._yAxis != null) ? this._yAxis.value : 0f);
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x0002F454 File Offset: 0x0002D654
		public Vector2 rawValuePrev
		{
			get
			{
				return new Vector2((this._xAxis != null) ? this._xAxis.valuePrev : 0f, (this._yAxis != null) ? this._yAxis.valuePrev : 0f);
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x0002F48F File Offset: 0x0002D68F
		public Vector2 rawValueDelta
		{
			get
			{
				return this.rawValue - this.rawValuePrev;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06002AFF RID: 11007 RVA: 0x0002F4A2 File Offset: 0x0002D6A2
		internal Vector2 rawZero
		{
			get
			{
				return new Vector2((this._xAxis != null) ? this._xAxis.rawZero : 0f, (this._yAxis != null) ? this._yAxis.rawZero : 0f);
			}
		}

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06002B00 RID: 11008 RVA: 0x000A8A80 File Offset: 0x000A6C80
		// (remove) Token: 0x06002B01 RID: 11009 RVA: 0x000A8AB8 File Offset: 0x000A6CB8
		private event StandaloneAxis2D.ValueChangedEventHandler _ValueChangedEvent;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06002B02 RID: 11010 RVA: 0x0002F4DD File Offset: 0x0002D6DD
		// (remove) Token: 0x06002B03 RID: 11011 RVA: 0x0002F4E6 File Offset: 0x0002D6E6
		public event StandaloneAxis2D.ValueChangedEventHandler ValueChangedEvent
		{
			add
			{
				this._ValueChangedEvent += value;
			}
			remove
			{
				this._ValueChangedEvent -= value;
			}
		}

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06002B04 RID: 11012 RVA: 0x000A8AF0 File Offset: 0x000A6CF0
		// (remove) Token: 0x06002B05 RID: 11013 RVA: 0x000A8B28 File Offset: 0x000A6D28
		private event StandaloneAxis2D.ValueChangedEventHandler _RawValueChangedEvent;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06002B06 RID: 11014 RVA: 0x0002F4EF File Offset: 0x0002D6EF
		// (remove) Token: 0x06002B07 RID: 11015 RVA: 0x0002F4F8 File Offset: 0x0002D6F8
		public event StandaloneAxis2D.ValueChangedEventHandler RawValueChangedEvent
		{
			add
			{
				this._RawValueChangedEvent += value;
			}
			remove
			{
				this._RawValueChangedEvent -= value;
			}
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x0002F501 File Offset: 0x0002D701
		internal StandaloneAxis2D()
		{
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x0002F531 File Offset: 0x0002D731
		internal StandaloneAxis2D(StandaloneAxis A_1, StandaloneAxis A_2)
		{
			this._xAxis = A_1;
			this._yAxis = A_2;
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000A8B60 File Offset: 0x000A6D60
		public void SetRawValue(float x, float y)
		{
			bool allowEvents = this._allowEvents;
			this._allowEvents = false;
			if (this._xAxis != null)
			{
				this._xAxis.SetRawValue(x);
			}
			if (this._yAxis != null)
			{
				this._yAxis.SetRawValue(y);
			}
			this._allowEvents = allowEvents;
			this.EvalAndSendValueChangeEvents();
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x0002F56F File Offset: 0x0002D76F
		public void SetRawValue(Vector2 value)
		{
			this.SetRawValue(value.x, value.y);
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000A8BB0 File Offset: 0x000A6DB0
		public void Clear()
		{
			bool allowEvents = this._allowEvents;
			this._allowEvents = false;
			if (this._xAxis != null)
			{
				this._xAxis.Clear();
			}
			if (this._yAxis != null)
			{
				this._yAxis.Clear();
			}
			this._allowEvents = allowEvents;
			this.EvalAndSendValueChangeEvents();
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x0002F583 File Offset: 0x0002D783
		internal void Initialize()
		{
			this.Subscribe();
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x0002F58B File Offset: 0x0002D78B
		internal void Deinitialize()
		{
			this.Unsubscribe();
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000A8C00 File Offset: 0x000A6E00
		private void EvalAndSendValueChangeEvents()
		{
			if (this._allowEvents)
			{
				return;
			}
			Vector2 rawValueDelta = this.rawValueDelta;
			if (!MathTools.ApproximatelyZero(rawValueDelta.x) && !MathTools.ApproximatelyZero(rawValueDelta.y) && this._RawValueChangedEvent != null)
			{
				this._RawValueChangedEvent(this.rawValue);
			}
			Vector2 valueDelta = this.valueDelta;
			if (!MathTools.ApproximatelyZero(valueDelta.x) && !MathTools.ApproximatelyZero(valueDelta.y) && this._ValueChangedEvent != null)
			{
				this._ValueChangedEvent(this.value);
			}
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000A8C8C File Offset: 0x000A6E8C
		private void Subscribe()
		{
			this.Unsubscribe();
			if (this._xAxis != null)
			{
				this._xAxis.AxisValueChangedEvent += this.OnAxisValueChanged;
				this._xAxis.RawAxisValueChangedEvent += this.OnAxisRawValueChanged;
			}
			if (this._yAxis != null)
			{
				this._yAxis.AxisValueChangedEvent += this.OnAxisValueChanged;
				this._yAxis.RawAxisValueChangedEvent += this.OnAxisRawValueChanged;
			}
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000A8D0C File Offset: 0x000A6F0C
		private void Unsubscribe()
		{
			if (this._xAxis != null)
			{
				this._xAxis.AxisValueChangedEvent -= this.OnAxisValueChanged;
				this._xAxis.RawAxisValueChangedEvent -= this.OnAxisRawValueChanged;
			}
			if (this._yAxis != null)
			{
				this._yAxis.AxisValueChangedEvent -= this.OnAxisValueChanged;
				this._yAxis.RawAxisValueChangedEvent -= this.OnAxisRawValueChanged;
			}
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000A8D88 File Offset: 0x000A6F88
		private Vector2 GetCalibratedValue(StandaloneAxis xAxis, StandaloneAxis yAxis)
		{
			if (this._calibration == null)
			{
				return Vector2.zero;
			}
			AxisCalibration axisCalibration;
			float num;
			if (xAxis != null)
			{
				axisCalibration = xAxis.calibration;
				num = xAxis.valueRaw;
			}
			else
			{
				axisCalibration = null;
				num = 0f;
			}
			AxisCalibration axisCalibration2;
			float num2;
			if (yAxis != null)
			{
				axisCalibration2 = yAxis.calibration;
				num2 = yAxis.valueRaw;
			}
			else
			{
				axisCalibration2 = null;
				num2 = 0f;
			}
			return this._calibration.GetCalibrated2DValue(num, num2, axisCalibration, axisCalibration2);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000A8DE8 File Offset: 0x000A6FE8
		private Vector2 GetCalibratedValuePrev(StandaloneAxis xAxis, StandaloneAxis yAxis)
		{
			if (this._calibration == null)
			{
				return Vector2.zero;
			}
			AxisCalibration axisCalibration;
			float num;
			if (xAxis != null)
			{
				axisCalibration = xAxis.calibration;
				num = xAxis.valueRawPrev;
			}
			else
			{
				axisCalibration = null;
				num = 0f;
			}
			AxisCalibration axisCalibration2;
			float num2;
			if (yAxis != null)
			{
				axisCalibration2 = yAxis.calibration;
				num2 = yAxis.valueRawPrev;
			}
			else
			{
				axisCalibration2 = null;
				num2 = 0f;
			}
			return this._calibration.GetCalibrated2DValue(num, num2, axisCalibration, axisCalibration2);
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x0002F593 File Offset: 0x0002D793
		private void OnAxisValueChanged(float value)
		{
			if (this._allowEvents)
			{
				return;
			}
			if (this._ValueChangedEvent != null)
			{
				this._ValueChangedEvent(this.value);
			}
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x0002F5B7 File Offset: 0x0002D7B7
		private void OnAxisRawValueChanged(float value)
		{
			if (this._allowEvents)
			{
				return;
			}
			if (this._RawValueChangedEvent != null)
			{
				this._RawValueChangedEvent(this.rawValue);
			}
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x0002F5DB File Offset: 0x0002D7DB
		internal static StandaloneAxis2D CreateRelative()
		{
			return new StandaloneAxis2D(StandaloneAxis.CreateRelative(), StandaloneAxis.CreateRelative())
			{
				calibration = 
				{
					deadZoneType = DeadZone2DType.Radial,
					sensitivityType = AxisSensitivity2DType.Radial
				}
			};
		}

		// Token: 0x04001A5A RID: 6746
		[CustomObfuscation(rename = false)]
		[Tooltip("Contains calibration settings for the 2D axis.")]
		[SerializeField]
		private Axis2DCalibration _calibration = new Axis2DCalibration();

		// Token: 0x04001A5B RID: 6747
		[Tooltip("The X axis.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private StandaloneAxis _xAxis = new StandaloneAxis();

		// Token: 0x04001A5C RID: 6748
		[Tooltip("The Y axis.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private StandaloneAxis _yAxis = new StandaloneAxis();

		// Token: 0x04001A5D RID: 6749
		private bool _allowEvents = true;

		// Token: 0x0200043B RID: 1083
		// (Invoke) Token: 0x06002B18 RID: 11032
		[CustomObfuscation(rename = false)]
		public delegate void ValueChangedEventHandler(Vector2 value);
	}
}
