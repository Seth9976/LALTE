using System;
using Rewired.HID.Drivers;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003C2 RID: 962
	public sealed class DualShock4Extension : Controller.Extension, IControllerVibrator, IDualShock4Extension, IHIDControllerExtension
	{
		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x00023228 File Offset: 0x00021428
		private Joystick nUOYpiiUKIotbOtcaxBnfOogqSbW
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x0009FEE4 File Offset: 0x0009E0E4
		internal DualShock4Extension(IDriver_DualShock4 A_1)
			: base(new DualShock4Extension.iURqDqnKVlQNJFwmzHJUkBDUEivJA(A_1, A_1.VibrationMotorCount > 0, A_1.VibrationMotorCount))
		{
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb = new TimerAbs[A_1.VibrationMotorCount];
			ArrayTools.Populate<TimerAbs>(this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb, 0, this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb.Length);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0009FF34 File Offset: 0x0009E134
		private DualShock4Extension(DualShock4Extension A_1)
			: base(A_1)
		{
			try
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb = new TimerAbs[A_1.vibrationMotorCount];
			}
			catch
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb = new TimerAbs[0];
			}
			ArrayTools.Populate<TimerAbs>(this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb, 0, this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb.Length);
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x00029FA4 File Offset: 0x000281A4
		public int vibrationMotorCount
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.JjyYZxEmBMlrNGnbVBDMcREoRquh;
			}
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x00029FD6 File Offset: 0x000281D6
		public void SetVibration(int motorIndex, float motorLevel)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, false);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x00029FE6 File Offset: 0x000281E6
		public void SetVibration(int motorIndex, float motorLevel, float duration)
		{
			this.SetVibration(motorIndex, motorLevel, duration, false);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x00029FF2 File Offset: 0x000281F2
		public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0009FF90 File Offset: 0x0009E190
		public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			if (motorIndex < 0 || motorIndex >= this.hMLncridNvodxaJbGlkcSYRGdtgb.JjyYZxEmBMlrNGnbVBDMcREoRquh)
			{
				return;
			}
			DualShock4MotorType dualShock4MotorType;
			if (motorIndex != 0)
			{
				if (motorIndex != 1)
				{
					throw new NotImplementedException();
				}
				dualShock4MotorType = DualShock4MotorType.RightMotor;
			}
			else
			{
				dualShock4MotorType = DualShock4MotorType.LeftMotor;
			}
			this.SetVibration(dualShock4MotorType, motorLevel, duration, stopOtherMotors);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000A0000 File Offset: 0x0009E200
		public float GetVibration(int motorIndex)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0f;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return 0f;
			}
			if (!this.hMLncridNvodxaJbGlkcSYRGdtgb.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return 0f;
			}
			if (motorIndex == 0)
			{
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LeftMotor;
			}
			if (motorIndex != 1)
			{
				return 0f;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.RightMotor;
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000A0088 File Offset: 0x0009E288
		public void StopVibration()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			if (!this.hMLncridNvodxaJbGlkcSYRGdtgb.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			for (int i = 0; i < this.hMLncridNvodxaJbGlkcSYRGdtgb.JjyYZxEmBMlrNGnbVBDMcREoRquh; i++)
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Clear();
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.StopVibration();
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000A0104 File Offset: 0x0009E304
		public float GetVibration(DualShock4MotorType motor)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0f;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return 0f;
			}
			if (!this.hMLncridNvodxaJbGlkcSYRGdtgb.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return 0f;
			}
			if (motor == DualShock4MotorType.LeftMotor)
			{
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LeftMotor;
			}
			if (motor != DualShock4MotorType.RightMotor)
			{
				throw new NotImplementedException();
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.RightMotor;
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0002A002 File Offset: 0x00028202
		public void SetVibration(DualShock4MotorType motor, float motorLevel)
		{
			this.SetVibration(motor, motorLevel, 0f, false);
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0002A012 File Offset: 0x00028212
		public void SetVibration(DualShock4MotorType motor, float motorLevel, float duration)
		{
			this.SetVibration(motor, motorLevel, duration, false);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0002A01E File Offset: 0x0002821E
		public void SetVibration(DualShock4MotorType motor, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motor, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000A018C File Offset: 0x0009E38C
		public void SetVibration(DualShock4MotorType motor, float motorLevel, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			if (!this.hMLncridNvodxaJbGlkcSYRGdtgb.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			if (stopOtherMotors)
			{
				for (int i = 0; i < this.hMLncridNvodxaJbGlkcSYRGdtgb.JjyYZxEmBMlrNGnbVBDMcREoRquh; i++)
				{
					this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Clear();
				}
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.StopVibration();
			}
			motorLevel = MathTools.Clamp01(motorLevel);
			if (motor != DualShock4MotorType.LeftMotor)
			{
				if (motor != DualShock4MotorType.RightMotor)
				{
					throw new NotImplementedException();
				}
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.RightMotor = motorLevel;
			}
			else
			{
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LeftMotor = motorLevel;
			}
			this.xhncOfpZKJwaIewWmoVXhKVNHQUK(motor, motorLevel, duration);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x0002A02E File Offset: 0x0002822E
		public void SetVibration(float leftMotorLevel, float rightMotorLevel)
		{
			this.SetVibration(leftMotorLevel, rightMotorLevel, 0f, 0f);
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000A0254 File Offset: 0x0009E454
		public void SetVibration(float leftMotorLevel, float rightMotorLevel, float leftMotorDuration, float rightMotorDuration)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			if (!this.hMLncridNvodxaJbGlkcSYRGdtgb.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LeftMotor = MathTools.Clamp01(leftMotorLevel);
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.RightMotor = MathTools.Clamp01(rightMotorLevel);
			this.xhncOfpZKJwaIewWmoVXhKVNHQUK(DualShock4MotorType.LeftMotor, leftMotorLevel, leftMotorDuration);
			this.xhncOfpZKJwaIewWmoVXhKVNHQUK(DualShock4MotorType.RightMotor, rightMotorLevel, rightMotorDuration);
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x060025DE RID: 9694 RVA: 0x000A02DC File Offset: 0x0009E4DC
		// (set) Token: 0x060025DF RID: 9695 RVA: 0x0002A042 File Offset: 0x00028242
		public float lightColorRed
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0f;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
				{
					return 0f;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorR;
			}
			set
			{
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return;
				}
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorR = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x060025E0 RID: 9696 RVA: 0x000A0330 File Offset: 0x0009E530
		// (set) Token: 0x060025E1 RID: 9697 RVA: 0x0002A05E File Offset: 0x0002825E
		public float lightColorGreen
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0f;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
				{
					return 0f;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorG;
			}
			set
			{
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return;
				}
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorG = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x000A0384 File Offset: 0x0009E584
		// (set) Token: 0x060025E3 RID: 9699 RVA: 0x0002A07A File Offset: 0x0002827A
		public float lightColorBlue
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0f;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
				{
					return 0f;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorB;
			}
			set
			{
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return;
				}
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorB = value;
			}
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x000A03D8 File Offset: 0x0009E5D8
		public Color GetLightColor()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return default(Color);
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
			{
				return default(Color);
			}
			return new Color(this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorR, this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorG, this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorB, 1f);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x000A0454 File Offset: 0x0009E654
		public void SetLightColor(Color color)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorR = color.r * color.a;
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorG = color.g * color.a;
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorB = color.b * color.a;
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x0002A096 File Offset: 0x00028296
		public void SetLightColor(float red, float green, float blue)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			this.SetLightColor(red, green, blue, 1f);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000A04E4 File Offset: 0x0009E6E4
		public void SetLightColor(float red, float green, float blue, float intensity)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorR = red * intensity;
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorG = green * intensity;
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightColorB = blue * intensity;
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x000A0558 File Offset: 0x0009E758
		public void SetLightFlash(float onDuration, float offDuration)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightFlashOnDuration = onDuration;
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LightFlashOffDuration = offDuration;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x0002A0C0 File Offset: 0x000282C0
		public void StopLightFlash()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.StopLightFlash();
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000A05B4 File Offset: 0x0009E7B4
		public Vector3 GetAccelerometerValueRaw()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector3.zero;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return Vector3.zero;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.AccelerometerValueRaw;
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x000A0610 File Offset: 0x0009E810
		public Vector3 GetAccelerometerValue()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector3.zero;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return Vector3.zero;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.AccelerometerValue;
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x000A066C File Offset: 0x0009E86C
		public Vector3 GetLastGyroscopeValueRaw()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector3.zero;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return Vector3.zero;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LastGyroscopeValueRaw;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000A06C8 File Offset: 0x0009E8C8
		public Vector3 GetLastGyroscopeValue()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector3.zero;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return Vector3.zero;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.LastGyroscopeValue;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x000A0724 File Offset: 0x0009E924
		public Vector3 GetGyroscopeValueRaw()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector3.zero;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return Vector3.zero;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GyroscopeValueRaw;
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000A0780 File Offset: 0x0009E980
		public Vector3 GetGyroscopeValue()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector3.zero;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return Vector3.zero;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GyroscopeValue;
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000A07DC File Offset: 0x0009E9DC
		public Quaternion GetOrientation()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Quaternion.identity;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return default(Quaternion);
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.Orientation;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0002A0FD File Offset: 0x000282FD
		public void ResetOrientation()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.ResetOrientation();
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x0002A132 File Offset: 0x00028332
		public int maxTouches
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.MaxTouches;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x0002A169 File Offset: 0x00028369
		public int touchCount
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTouchCount();
			}
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000A083C File Offset: 0x0009EA3C
		public int GetTouchId(int index)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return -1;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				return -1;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTouchIdAtIndex(index);
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000A0890 File Offset: 0x0009EA90
		public bool GetTouchPosition(int index, out Vector2 position)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				position = Vector2.zero;
				return false;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				position = Vector2.zero;
				return false;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTouchPositionByIndex(index, out position);
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000A08FC File Offset: 0x0009EAFC
		public bool GetTouchPositionByTouchId(int touchId, out Vector2 position)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				position = Vector2.zero;
				return false;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				position = Vector2.zero;
				return false;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTouchPositionByTouchId(touchId, out position);
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000A0968 File Offset: 0x0009EB68
		public bool GetTouchPositionAbsolute(int index, out Vector2 position)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				position = Vector2.zero;
				return false;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				position = Vector2.zero;
				return false;
			}
			int num;
			int num2;
			bool touchPositionAbsoluteByIndex = this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTouchPositionAbsoluteByIndex(index, out num, out num2);
			position = new Vector2((float)num, (float)num2);
			return touchPositionAbsoluteByIndex;
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000A09E4 File Offset: 0x0009EBE4
		public bool GetTouchPositionAbsoluteByTouchId(int touchId, out Vector2 position)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				position = Vector2.zero;
				return false;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled || !ReInput.IsInputAllowed(ControllerType.Joystick))
			{
				position = Vector2.zero;
				return false;
			}
			int num;
			int num2;
			bool touchPositionAbsoluteByTouchId = this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTouchPositionAbsoluteByTouchId(touchId, out num, out num2);
			position = new Vector2((float)num, (float)num2);
			return touchPositionAbsoluteByTouchId;
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x000A0A60 File Offset: 0x0009EC60
		public bool IsTouching(int index)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO && base.enabled && ReInput.IsInputAllowed(ControllerType.Joystick) && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.IsTouchingAtIndex(index);
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x000A0AB4 File Offset: 0x0009ECB4
		public bool IsTouchingByTouchId(int touchId)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO && base.enabled && ReInput.IsInputAllowed(ControllerType.Joystick) && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.IsTouchingAtTouchId(touchId);
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x0002A196 File Offset: 0x00028396
		public float batteryLevel
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0f;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return 0f;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.BatteryLevel;
			}
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0002A1D5 File Offset: 0x000283D5
		Vector3 IDualShock4Extension.GetGyroscopeValue()
		{
			return this.GetGyroscopeValue();
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0002A1DD File Offset: 0x000283DD
		Vector3 IDualShock4Extension.GetGyroscopeValueRaw()
		{
			return this.GetGyroscopeValueRaw();
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x0002A1E5 File Offset: 0x000283E5
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.vendorId;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x060025FF RID: 9727 RVA: 0x0002A212 File Offset: 0x00028412
		ushort IHIDControllerExtension.productId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.productId;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002600 RID: 9728 RVA: 0x0002A23F File Offset: 0x0002843F
		string IHIDControllerExtension.productName
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.productName;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002601 RID: 9729 RVA: 0x0002A270 File Offset: 0x00028470
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.manufacturer;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x0002A2A1 File Offset: 0x000284A1
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.usagePage;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x0002A2CE File Offset: 0x000284CE
		ushort IHIDControllerExtension.usage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.usage;
			}
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x0002A2FB File Offset: 0x000284FB
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.AaNDqQfehEhcyVbkpbAQgCokgDTAc();
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x0002A314 File Offset: 0x00028514
		internal override void ZWRQOykhQoLMdeppwupQTTdHkAAM(IControllerExtensionSource A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_1 as DualShock4Extension.iURqDqnKVlQNJFwmzHJUkBDUEivJA;
			this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO = this.hMLncridNvodxaJbGlkcSYRGdtgb != null && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA != null;
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x0002A341 File Offset: 0x00028541
		internal override Controller.Extension sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return new DualShock4Extension(this);
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x000A0B08 File Offset: 0x0009ED08
		private void AaNDqQfehEhcyVbkpbAQgCokgDTAc()
		{
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
			{
				return;
			}
			if (!this.hMLncridNvodxaJbGlkcSYRGdtgb.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			for (int i = 0; i < this.hMLncridNvodxaJbGlkcSYRGdtgb.JjyYZxEmBMlrNGnbVBDMcREoRquh; i++)
			{
				if (this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Update())
				{
					this.SetVibration(i, 0f, false);
				}
			}
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x000A0B60 File Offset: 0x0009ED60
		private void xhncOfpZKJwaIewWmoVXhKVNHQUK(DualShock4MotorType A_1, float A_2, float A_3)
		{
			int num;
			if (A_1 != DualShock4MotorType.LeftMotor)
			{
				if (A_1 != DualShock4MotorType.RightMotor)
				{
					throw new NotImplementedException();
				}
				num = 1;
			}
			else
			{
				num = 0;
			}
			if (A_2 <= 0f || A_3 <= 0f)
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[num].Clear();
				return;
			}
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[num].Start((double)A_3);
		}

		// Token: 0x04001781 RID: 6017
		private DualShock4Extension.iURqDqnKVlQNJFwmzHJUkBDUEivJA hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x04001782 RID: 6018
		private bool DqWoyzIwBMtIYTOxEaWpZvaxBqqO;

		// Token: 0x04001783 RID: 6019
		private TimerAbs[] RlxwHhCiKWhMhbzCrsCAmHZHBLCb;

		// Token: 0x020003C3 RID: 963
		private class iURqDqnKVlQNJFwmzHJUkBDUEivJA : IControllerExtensionSource
		{
			// Token: 0x06002609 RID: 9737 RVA: 0x0002A349 File Offset: 0x00028549
			public iURqDqnKVlQNJFwmzHJUkBDUEivJA(IDriver_DualShock4 A_1, bool A_2, int A_3)
			{
				this.LiFptmsSiiAUKHDPBqyAaeiFanHjA = A_1;
				this.GzeYHHhqJNVYMsMYvRwMWRcFLmVi = A_2;
				this.JjyYZxEmBMlrNGnbVBDMcREoRquh = A_3;
			}

			// Token: 0x04001784 RID: 6020
			public readonly IDriver_DualShock4 LiFptmsSiiAUKHDPBqyAaeiFanHjA;

			// Token: 0x04001785 RID: 6021
			public readonly bool GzeYHHhqJNVYMsMYvRwMWRcFLmVi;

			// Token: 0x04001786 RID: 6022
			public readonly int JjyYZxEmBMlrNGnbVBDMcREoRquh;
		}
	}
}
