using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Internal
{
	// Token: 0x02000435 RID: 1077
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	internal sealed class StandaloneAxis
	{
		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002AAF RID: 10927 RVA: 0x0002F10A File Offset: 0x0002D30A
		// (set) Token: 0x06002AB0 RID: 10928 RVA: 0x0002F112 File Offset: 0x0002D312
		public float buttonActivationThreshold
		{
			get
			{
				return this._buttonActivationThreshold;
			}
			set
			{
				if (value == this._buttonActivationThreshold)
				{
					return;
				}
				this._buttonActivationThreshold = MathTools.Abs(value);
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x0002F12A File Offset: 0x0002D32A
		// (set) Token: 0x06002AB2 RID: 10930 RVA: 0x0002F132 File Offset: 0x0002D332
		public AxisCalibration calibration
		{
			get
			{
				return this._calibration;
			}
			private set
			{
				if (value == this._calibration)
				{
					return;
				}
				this._calibration = value;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x0002F145 File Offset: 0x0002D345
		// (set) Token: 0x06002AB4 RID: 10932 RVA: 0x0002F14D File Offset: 0x0002D34D
		public float valueRaw
		{
			get
			{
				return this._valueRaw;
			}
			private set
			{
				if (value == this._valueRaw)
				{
					return;
				}
				this._valueRaw = value;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x0002F160 File Offset: 0x0002D360
		// (set) Token: 0x06002AB6 RID: 10934 RVA: 0x0002F168 File Offset: 0x0002D368
		public float valueRawPrev
		{
			get
			{
				return this._valueRawPrev;
			}
			private set
			{
				if (value == this._valueRawPrev)
				{
					return;
				}
				this._valueRawPrev = value;
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x0002F17B File Offset: 0x0002D37B
		public float valueRawDelta
		{
			get
			{
				return this._valueRaw - this._valueRawPrev;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002AB8 RID: 10936 RVA: 0x0002F18A File Offset: 0x0002D38A
		public float value
		{
			get
			{
				if (this._calibration == null)
				{
					return this._valueRaw;
				}
				return this._calibration.GetCalibratedValue(this._valueRaw);
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002AB9 RID: 10937 RVA: 0x0002F1AC File Offset: 0x0002D3AC
		public float valuePrev
		{
			get
			{
				if (this._calibration == null)
				{
					return this._valueRawPrev;
				}
				return this._calibration.GetCalibratedValue(this._valueRawPrev);
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002ABA RID: 10938 RVA: 0x0002F1CE File Offset: 0x0002D3CE
		public float valueDelta
		{
			get
			{
				if (this._calibration == null)
				{
					return this.valueRawDelta;
				}
				return this._calibration.GetCalibratedValue(this._valueRaw) - this._calibration.GetCalibratedValue(this._valueRawPrev);
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002ABB RID: 10939 RVA: 0x0002F202 File Offset: 0x0002D402
		public bool rawButtonValue
		{
			get
			{
				return this._valueRaw >= this._buttonActivationThreshold;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002ABC RID: 10940 RVA: 0x0002F215 File Offset: 0x0002D415
		public bool rawButtonValuePrev
		{
			get
			{
				return this._valueRawPrev >= this._buttonActivationThreshold;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06002ABD RID: 10941 RVA: 0x0002F228 File Offset: 0x0002D428
		public bool buttonValue
		{
			get
			{
				return MathTools.Abs(this._calibration.GetCalibratedValue(this.value)) >= this._buttonActivationThreshold;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002ABE RID: 10942 RVA: 0x0002F24B File Offset: 0x0002D44B
		public bool buttonValuePrev
		{
			get
			{
				return MathTools.Abs(this._calibration.GetCalibratedValue(this.valuePrev)) >= this._buttonActivationThreshold;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x0002F26E File Offset: 0x0002D46E
		internal float rawMin
		{
			get
			{
				if (this._calibration == null)
				{
					return -1f;
				}
				if (!this._calibration.applyRangeCalibration)
				{
					return float.NegativeInfinity;
				}
				return this._calibration.calibratedMin;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06002AC0 RID: 10944 RVA: 0x0002F29C File Offset: 0x0002D49C
		internal float rawMax
		{
			get
			{
				if (this._calibration == null)
				{
					return 1f;
				}
				if (!this._calibration.applyRangeCalibration)
				{
					return float.PositiveInfinity;
				}
				return this._calibration.calibratedMax;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x0002F2CA File Offset: 0x0002D4CA
		internal float rawZero
		{
			get
			{
				if (this._calibration == null)
				{
					return 0f;
				}
				if (!this._calibration.applyRangeCalibration)
				{
					return 0f;
				}
				return this._calibration.calibratedZero;
			}
		}

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06002AC2 RID: 10946 RVA: 0x000A85B4 File Offset: 0x000A67B4
		// (remove) Token: 0x06002AC3 RID: 10947 RVA: 0x000A85EC File Offset: 0x000A67EC
		private event StandaloneAxis.AxisValueChangedEventHandler _AxisValueChangedEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler = this.RXZJOYONoCaeNzwfnmXwbZNPafkj;
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler2;
				do
				{
					axisValueChangedEventHandler2 = axisValueChangedEventHandler;
					StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler3 = (StandaloneAxis.AxisValueChangedEventHandler)Delegate.Combine(axisValueChangedEventHandler2, value);
					axisValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.AxisValueChangedEventHandler>(ref this.RXZJOYONoCaeNzwfnmXwbZNPafkj, axisValueChangedEventHandler3, axisValueChangedEventHandler2);
				}
				while (axisValueChangedEventHandler != axisValueChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler = this.RXZJOYONoCaeNzwfnmXwbZNPafkj;
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler2;
				do
				{
					axisValueChangedEventHandler2 = axisValueChangedEventHandler;
					StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler3 = (StandaloneAxis.AxisValueChangedEventHandler)Delegate.Remove(axisValueChangedEventHandler2, value);
					axisValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.AxisValueChangedEventHandler>(ref this.RXZJOYONoCaeNzwfnmXwbZNPafkj, axisValueChangedEventHandler3, axisValueChangedEventHandler2);
				}
				while (axisValueChangedEventHandler != axisValueChangedEventHandler2);
			}
		}

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06002AC4 RID: 10948 RVA: 0x0002F2F8 File Offset: 0x0002D4F8
		// (remove) Token: 0x06002AC5 RID: 10949 RVA: 0x0002F301 File Offset: 0x0002D501
		public event StandaloneAxis.AxisValueChangedEventHandler AxisValueChangedEvent
		{
			add
			{
				this._AxisValueChangedEvent += value;
			}
			remove
			{
				this._AxisValueChangedEvent -= value;
			}
		}

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06002AC6 RID: 10950 RVA: 0x000A8624 File Offset: 0x000A6824
		// (remove) Token: 0x06002AC7 RID: 10951 RVA: 0x000A865C File Offset: 0x000A685C
		private event StandaloneAxis.AxisValueChangedEventHandler _RawAxisValueChangedEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler = this.vmDPamvHaxuJykbxVMlyUCMgAHVc;
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler2;
				do
				{
					axisValueChangedEventHandler2 = axisValueChangedEventHandler;
					StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler3 = (StandaloneAxis.AxisValueChangedEventHandler)Delegate.Combine(axisValueChangedEventHandler2, value);
					axisValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.AxisValueChangedEventHandler>(ref this.vmDPamvHaxuJykbxVMlyUCMgAHVc, axisValueChangedEventHandler3, axisValueChangedEventHandler2);
				}
				while (axisValueChangedEventHandler != axisValueChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler = this.vmDPamvHaxuJykbxVMlyUCMgAHVc;
				StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler2;
				do
				{
					axisValueChangedEventHandler2 = axisValueChangedEventHandler;
					StandaloneAxis.AxisValueChangedEventHandler axisValueChangedEventHandler3 = (StandaloneAxis.AxisValueChangedEventHandler)Delegate.Remove(axisValueChangedEventHandler2, value);
					axisValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.AxisValueChangedEventHandler>(ref this.vmDPamvHaxuJykbxVMlyUCMgAHVc, axisValueChangedEventHandler3, axisValueChangedEventHandler2);
				}
				while (axisValueChangedEventHandler != axisValueChangedEventHandler2);
			}
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06002AC8 RID: 10952 RVA: 0x0002F30A File Offset: 0x0002D50A
		// (remove) Token: 0x06002AC9 RID: 10953 RVA: 0x0002F313 File Offset: 0x0002D513
		public event StandaloneAxis.AxisValueChangedEventHandler RawAxisValueChangedEvent
		{
			add
			{
				this._RawAxisValueChangedEvent += value;
			}
			remove
			{
				this._RawAxisValueChangedEvent -= value;
			}
		}

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06002ACA RID: 10954 RVA: 0x000A8694 File Offset: 0x000A6894
		// (remove) Token: 0x06002ACB RID: 10955 RVA: 0x000A86CC File Offset: 0x000A68CC
		private event StandaloneAxis.ButtonDownEventHandler _ButtonDownEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler = this.kirpwxGtKouBlqgNmxWhkjPCutgU;
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler2;
				do
				{
					buttonDownEventHandler2 = buttonDownEventHandler;
					StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler3 = (StandaloneAxis.ButtonDownEventHandler)Delegate.Combine(buttonDownEventHandler2, value);
					buttonDownEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonDownEventHandler>(ref this.kirpwxGtKouBlqgNmxWhkjPCutgU, buttonDownEventHandler3, buttonDownEventHandler2);
				}
				while (buttonDownEventHandler != buttonDownEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler = this.kirpwxGtKouBlqgNmxWhkjPCutgU;
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler2;
				do
				{
					buttonDownEventHandler2 = buttonDownEventHandler;
					StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler3 = (StandaloneAxis.ButtonDownEventHandler)Delegate.Remove(buttonDownEventHandler2, value);
					buttonDownEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonDownEventHandler>(ref this.kirpwxGtKouBlqgNmxWhkjPCutgU, buttonDownEventHandler3, buttonDownEventHandler2);
				}
				while (buttonDownEventHandler != buttonDownEventHandler2);
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06002ACC RID: 10956 RVA: 0x0002F31C File Offset: 0x0002D51C
		// (remove) Token: 0x06002ACD RID: 10957 RVA: 0x0002F325 File Offset: 0x0002D525
		public event StandaloneAxis.ButtonDownEventHandler ButtonDownEvent
		{
			add
			{
				this._ButtonDownEvent += value;
			}
			remove
			{
				this._ButtonDownEvent -= value;
			}
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06002ACE RID: 10958 RVA: 0x000A8704 File Offset: 0x000A6904
		// (remove) Token: 0x06002ACF RID: 10959 RVA: 0x000A873C File Offset: 0x000A693C
		private event StandaloneAxis.ButtonUpEventHandler _ButtonUpEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler = this.SpQouqnJgkkszudPTzWZuQFwuRSm;
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler2;
				do
				{
					buttonUpEventHandler2 = buttonUpEventHandler;
					StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler3 = (StandaloneAxis.ButtonUpEventHandler)Delegate.Combine(buttonUpEventHandler2, value);
					buttonUpEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonUpEventHandler>(ref this.SpQouqnJgkkszudPTzWZuQFwuRSm, buttonUpEventHandler3, buttonUpEventHandler2);
				}
				while (buttonUpEventHandler != buttonUpEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler = this.SpQouqnJgkkszudPTzWZuQFwuRSm;
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler2;
				do
				{
					buttonUpEventHandler2 = buttonUpEventHandler;
					StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler3 = (StandaloneAxis.ButtonUpEventHandler)Delegate.Remove(buttonUpEventHandler2, value);
					buttonUpEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonUpEventHandler>(ref this.SpQouqnJgkkszudPTzWZuQFwuRSm, buttonUpEventHandler3, buttonUpEventHandler2);
				}
				while (buttonUpEventHandler != buttonUpEventHandler2);
			}
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06002AD0 RID: 10960 RVA: 0x0002F32E File Offset: 0x0002D52E
		// (remove) Token: 0x06002AD1 RID: 10961 RVA: 0x0002F337 File Offset: 0x0002D537
		public event StandaloneAxis.ButtonUpEventHandler ButtonUpEvent
		{
			add
			{
				this._ButtonUpEvent += value;
			}
			remove
			{
				this._ButtonUpEvent -= value;
			}
		}

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06002AD2 RID: 10962 RVA: 0x000A8774 File Offset: 0x000A6974
		// (remove) Token: 0x06002AD3 RID: 10963 RVA: 0x000A87AC File Offset: 0x000A69AC
		private event StandaloneAxis.ButtonValueChangedEventHandler _ButtonValueChangedEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler = this.QfsGNpaJOgwrUlTAvKocnjpFJHHA;
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler2;
				do
				{
					buttonValueChangedEventHandler2 = buttonValueChangedEventHandler;
					StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler3 = (StandaloneAxis.ButtonValueChangedEventHandler)Delegate.Combine(buttonValueChangedEventHandler2, value);
					buttonValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonValueChangedEventHandler>(ref this.QfsGNpaJOgwrUlTAvKocnjpFJHHA, buttonValueChangedEventHandler3, buttonValueChangedEventHandler2);
				}
				while (buttonValueChangedEventHandler != buttonValueChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler = this.QfsGNpaJOgwrUlTAvKocnjpFJHHA;
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler2;
				do
				{
					buttonValueChangedEventHandler2 = buttonValueChangedEventHandler;
					StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler3 = (StandaloneAxis.ButtonValueChangedEventHandler)Delegate.Remove(buttonValueChangedEventHandler2, value);
					buttonValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonValueChangedEventHandler>(ref this.QfsGNpaJOgwrUlTAvKocnjpFJHHA, buttonValueChangedEventHandler3, buttonValueChangedEventHandler2);
				}
				while (buttonValueChangedEventHandler != buttonValueChangedEventHandler2);
			}
		}

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06002AD4 RID: 10964 RVA: 0x0002F340 File Offset: 0x0002D540
		// (remove) Token: 0x06002AD5 RID: 10965 RVA: 0x0002F349 File Offset: 0x0002D549
		public event StandaloneAxis.ButtonValueChangedEventHandler ButtonValueChangedEvent
		{
			add
			{
				this._ButtonValueChangedEvent += value;
			}
			remove
			{
				this._ButtonValueChangedEvent -= value;
			}
		}

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06002AD6 RID: 10966 RVA: 0x000A87E4 File Offset: 0x000A69E4
		// (remove) Token: 0x06002AD7 RID: 10967 RVA: 0x000A881C File Offset: 0x000A6A1C
		private event StandaloneAxis.ButtonDownEventHandler _RawButtonDownEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler = this.IkfABHbiMuULMtqxvCiYHodgRenC;
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler2;
				do
				{
					buttonDownEventHandler2 = buttonDownEventHandler;
					StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler3 = (StandaloneAxis.ButtonDownEventHandler)Delegate.Combine(buttonDownEventHandler2, value);
					buttonDownEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonDownEventHandler>(ref this.IkfABHbiMuULMtqxvCiYHodgRenC, buttonDownEventHandler3, buttonDownEventHandler2);
				}
				while (buttonDownEventHandler != buttonDownEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler = this.IkfABHbiMuULMtqxvCiYHodgRenC;
				StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler2;
				do
				{
					buttonDownEventHandler2 = buttonDownEventHandler;
					StandaloneAxis.ButtonDownEventHandler buttonDownEventHandler3 = (StandaloneAxis.ButtonDownEventHandler)Delegate.Remove(buttonDownEventHandler2, value);
					buttonDownEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonDownEventHandler>(ref this.IkfABHbiMuULMtqxvCiYHodgRenC, buttonDownEventHandler3, buttonDownEventHandler2);
				}
				while (buttonDownEventHandler != buttonDownEventHandler2);
			}
		}

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06002AD8 RID: 10968 RVA: 0x0002F352 File Offset: 0x0002D552
		// (remove) Token: 0x06002AD9 RID: 10969 RVA: 0x0002F35B File Offset: 0x0002D55B
		public event StandaloneAxis.ButtonDownEventHandler RawButtonDownEvent
		{
			add
			{
				this._RawButtonDownEvent += value;
			}
			remove
			{
				this._RawButtonDownEvent -= value;
			}
		}

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06002ADA RID: 10970 RVA: 0x000A8854 File Offset: 0x000A6A54
		// (remove) Token: 0x06002ADB RID: 10971 RVA: 0x000A888C File Offset: 0x000A6A8C
		private event StandaloneAxis.ButtonUpEventHandler _RawButtonUpEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler = this.HZqCULbDRXBLKmyfTYGvrmRqOSlzA;
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler2;
				do
				{
					buttonUpEventHandler2 = buttonUpEventHandler;
					StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler3 = (StandaloneAxis.ButtonUpEventHandler)Delegate.Combine(buttonUpEventHandler2, value);
					buttonUpEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonUpEventHandler>(ref this.HZqCULbDRXBLKmyfTYGvrmRqOSlzA, buttonUpEventHandler3, buttonUpEventHandler2);
				}
				while (buttonUpEventHandler != buttonUpEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler = this.HZqCULbDRXBLKmyfTYGvrmRqOSlzA;
				StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler2;
				do
				{
					buttonUpEventHandler2 = buttonUpEventHandler;
					StandaloneAxis.ButtonUpEventHandler buttonUpEventHandler3 = (StandaloneAxis.ButtonUpEventHandler)Delegate.Remove(buttonUpEventHandler2, value);
					buttonUpEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonUpEventHandler>(ref this.HZqCULbDRXBLKmyfTYGvrmRqOSlzA, buttonUpEventHandler3, buttonUpEventHandler2);
				}
				while (buttonUpEventHandler != buttonUpEventHandler2);
			}
		}

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06002ADC RID: 10972 RVA: 0x0002F364 File Offset: 0x0002D564
		// (remove) Token: 0x06002ADD RID: 10973 RVA: 0x0002F36D File Offset: 0x0002D56D
		public event StandaloneAxis.ButtonUpEventHandler RawButtonUpEvent
		{
			add
			{
				this._RawButtonUpEvent += value;
			}
			remove
			{
				this._RawButtonUpEvent -= value;
			}
		}

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x06002ADE RID: 10974 RVA: 0x000A88C4 File Offset: 0x000A6AC4
		// (remove) Token: 0x06002ADF RID: 10975 RVA: 0x000A88FC File Offset: 0x000A6AFC
		private event StandaloneAxis.ButtonValueChangedEventHandler _RawButtonValueChangedEvent
		{
			[CompilerGenerated]
			add
			{
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler = this.TDcKnTTUfEssuObULZoIAIWLGlwA;
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler2;
				do
				{
					buttonValueChangedEventHandler2 = buttonValueChangedEventHandler;
					StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler3 = (StandaloneAxis.ButtonValueChangedEventHandler)Delegate.Combine(buttonValueChangedEventHandler2, value);
					buttonValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonValueChangedEventHandler>(ref this.TDcKnTTUfEssuObULZoIAIWLGlwA, buttonValueChangedEventHandler3, buttonValueChangedEventHandler2);
				}
				while (buttonValueChangedEventHandler != buttonValueChangedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler = this.TDcKnTTUfEssuObULZoIAIWLGlwA;
				StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler2;
				do
				{
					buttonValueChangedEventHandler2 = buttonValueChangedEventHandler;
					StandaloneAxis.ButtonValueChangedEventHandler buttonValueChangedEventHandler3 = (StandaloneAxis.ButtonValueChangedEventHandler)Delegate.Remove(buttonValueChangedEventHandler2, value);
					buttonValueChangedEventHandler = Interlocked.CompareExchange<StandaloneAxis.ButtonValueChangedEventHandler>(ref this.TDcKnTTUfEssuObULZoIAIWLGlwA, buttonValueChangedEventHandler3, buttonValueChangedEventHandler2);
				}
				while (buttonValueChangedEventHandler != buttonValueChangedEventHandler2);
			}
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06002AE0 RID: 10976 RVA: 0x0002F376 File Offset: 0x0002D576
		// (remove) Token: 0x06002AE1 RID: 10977 RVA: 0x0002F37F File Offset: 0x0002D57F
		public event StandaloneAxis.ButtonValueChangedEventHandler RawButtonValueChangedEvent
		{
			add
			{
				this._RawButtonValueChangedEvent += value;
			}
			remove
			{
				this._RawButtonValueChangedEvent -= value;
			}
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x0002F388 File Offset: 0x0002D588
		internal StandaloneAxis()
		{
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x000A8934 File Offset: 0x000A6B34
		public void SetRawValue(float value)
		{
			this._valueRawPrev = this._valueRaw;
			this._valueRaw = value;
			if (value == this._valueRawPrev)
			{
				return;
			}
			if (this.vmDPamvHaxuJykbxVMlyUCMgAHVc != null && this._valueRaw != this._valueRawPrev)
			{
				this.vmDPamvHaxuJykbxVMlyUCMgAHVc(this._valueRaw);
			}
			if (this.RXZJOYONoCaeNzwfnmXwbZNPafkj != null)
			{
				float value2 = this.value;
				if (value2 != this.valuePrev)
				{
					this.RXZJOYONoCaeNzwfnmXwbZNPafkj(value2);
				}
			}
			if (this.TDcKnTTUfEssuObULZoIAIWLGlwA != null)
			{
				bool rawButtonValue = this.rawButtonValue;
				if (rawButtonValue != this.rawButtonValuePrev)
				{
					this.TDcKnTTUfEssuObULZoIAIWLGlwA(rawButtonValue);
				}
			}
			if (this.IkfABHbiMuULMtqxvCiYHodgRenC != null && this.rawButtonValue && !this.rawButtonValuePrev)
			{
				this.IkfABHbiMuULMtqxvCiYHodgRenC();
			}
			if (this.HZqCULbDRXBLKmyfTYGvrmRqOSlzA != null && !this.rawButtonValue && this.rawButtonValuePrev)
			{
				this.HZqCULbDRXBLKmyfTYGvrmRqOSlzA();
			}
			if (this.QfsGNpaJOgwrUlTAvKocnjpFJHHA != null)
			{
				bool buttonValue = this.buttonValue;
				if (buttonValue != this.buttonValuePrev)
				{
					this.QfsGNpaJOgwrUlTAvKocnjpFJHHA(buttonValue);
				}
			}
			if (this.kirpwxGtKouBlqgNmxWhkjPCutgU != null && this.buttonValue && !this.buttonValuePrev)
			{
				this.kirpwxGtKouBlqgNmxWhkjPCutgU();
			}
			if (this.SpQouqnJgkkszudPTzWZuQFwuRSm != null && !this.buttonValue && this.buttonValuePrev)
			{
				this.SpQouqnJgkkszudPTzWZuQFwuRSm();
			}
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x0002F3A6 File Offset: 0x0002D5A6
		public void Clear()
		{
			this.SetRawValue(this.rawZero);
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x0002F3B4 File Offset: 0x0002D5B4
		[CustomObfuscation(rename = false)]
		internal static StandaloneAxis CreateRelative()
		{
			return new StandaloneAxis
			{
				_calibration = AxisCalibration.CreateRelative()
			};
		}

		// Token: 0x04001A4E RID: 6734
		[CustomObfuscation(rename = false)]
		[Range(0f, 1f)]
		[SerializeField]
		[Tooltip("The axis value at or above which the buttonValue property will return True. This will also return true for negative values below the inverse of this threshold.")]
		private float _buttonActivationThreshold = 0.5f;

		// Token: 0x04001A4F RID: 6735
		[CustomObfuscation(rename = false)]
		[Tooltip("Contains calibration settings for the axis.")]
		[SerializeField]
		private AxisCalibration _calibration = new AxisCalibration();

		// Token: 0x04001A50 RID: 6736
		[CustomObfuscation(rename = false)]
		private float _valueRaw;

		// Token: 0x04001A51 RID: 6737
		[CustomObfuscation(rename = false)]
		private float _valueRawPrev;

		// Token: 0x04001A52 RID: 6738
		[CompilerGenerated]
		private StandaloneAxis.AxisValueChangedEventHandler RXZJOYONoCaeNzwfnmXwbZNPafkj;

		// Token: 0x04001A53 RID: 6739
		[CompilerGenerated]
		private StandaloneAxis.AxisValueChangedEventHandler vmDPamvHaxuJykbxVMlyUCMgAHVc;

		// Token: 0x04001A54 RID: 6740
		[CompilerGenerated]
		private StandaloneAxis.ButtonDownEventHandler kirpwxGtKouBlqgNmxWhkjPCutgU;

		// Token: 0x04001A55 RID: 6741
		[CompilerGenerated]
		private StandaloneAxis.ButtonUpEventHandler SpQouqnJgkkszudPTzWZuQFwuRSm;

		// Token: 0x04001A56 RID: 6742
		[CompilerGenerated]
		private StandaloneAxis.ButtonValueChangedEventHandler QfsGNpaJOgwrUlTAvKocnjpFJHHA;

		// Token: 0x04001A57 RID: 6743
		[CompilerGenerated]
		private StandaloneAxis.ButtonDownEventHandler IkfABHbiMuULMtqxvCiYHodgRenC;

		// Token: 0x04001A58 RID: 6744
		[CompilerGenerated]
		private StandaloneAxis.ButtonUpEventHandler HZqCULbDRXBLKmyfTYGvrmRqOSlzA;

		// Token: 0x04001A59 RID: 6745
		[CompilerGenerated]
		private StandaloneAxis.ButtonValueChangedEventHandler TDcKnTTUfEssuObULZoIAIWLGlwA;

		// Token: 0x02000436 RID: 1078
		// (Invoke) Token: 0x06002AE7 RID: 10983
		[CustomObfuscation(rename = false)]
		public delegate void AxisValueChangedEventHandler(float value);

		// Token: 0x02000437 RID: 1079
		// (Invoke) Token: 0x06002AEB RID: 10987
		[CustomObfuscation(rename = false)]
		public delegate void ButtonValueChangedEventHandler(bool value);

		// Token: 0x02000438 RID: 1080
		// (Invoke) Token: 0x06002AEF RID: 10991
		[CustomObfuscation(rename = false)]
		public delegate void ButtonDownEventHandler();

		// Token: 0x02000439 RID: 1081
		// (Invoke) Token: 0x06002AF3 RID: 10995
		[CustomObfuscation(rename = false)]
		public delegate void ButtonUpEventHandler();
	}
}
