using System;
using Rewired.HID.Drivers;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003B2 RID: 946
	public sealed class DualSenseExtension : Controller.Extension, IControllerVibrator, IDualSenseExtension, IDualShock4Extension, IHIDControllerExtension
	{
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002543 RID: 9539 RVA: 0x00023228 File Offset: 0x00021428
		private Joystick nUOYpiiUKIotbOtcaxBnfOogqSbW
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x0009EF38 File Offset: 0x0009D138
		internal DualSenseExtension(IDriver_DualSense A_1)
			: base(new DualSenseExtension.sJxbNZTGSeROrzsaCUqoIKWBsOEL(A_1, A_1.VibrationMotorCount > 0, A_1.VibrationMotorCount))
		{
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb = new TimerAbs[A_1.VibrationMotorCount];
			ArrayTools.Populate<TimerAbs>(this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb, 0, this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb.Length);
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x0009EF88 File Offset: 0x0009D188
		private DualSenseExtension(DualSenseExtension A_1)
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

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x0002980E File Offset: 0x00027A0E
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

		// Token: 0x06002547 RID: 9543 RVA: 0x00029840 File Offset: 0x00027A40
		public void SetVibration(int motorIndex, float motorLevel)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, false);
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x00029850 File Offset: 0x00027A50
		public void SetVibration(int motorIndex, float motorLevel, float duration)
		{
			this.SetVibration(motorIndex, motorLevel, duration, false);
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x0002985C File Offset: 0x00027A5C
		public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x0009EFE4 File Offset: 0x0009D1E4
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

		// Token: 0x0600254B RID: 9547 RVA: 0x0009F054 File Offset: 0x0009D254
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

		// Token: 0x0600254C RID: 9548 RVA: 0x0009F0DC File Offset: 0x0009D2DC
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

		// Token: 0x0600254D RID: 9549 RVA: 0x0009F158 File Offset: 0x0009D358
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

		// Token: 0x0600254E RID: 9550 RVA: 0x0002986C File Offset: 0x00027A6C
		public void SetVibration(DualShock4MotorType motor, float motorLevel)
		{
			this.SetVibration(motor, motorLevel, 0f, false);
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x0002987C File Offset: 0x00027A7C
		public void SetVibration(DualShock4MotorType motor, float motorLevel, float duration)
		{
			this.SetVibration(motor, motorLevel, duration, false);
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x00029888 File Offset: 0x00027A88
		public void SetVibration(DualShock4MotorType motor, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motor, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x0009F1E0 File Offset: 0x0009D3E0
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

		// Token: 0x06002552 RID: 9554 RVA: 0x00029898 File Offset: 0x00027A98
		public void SetVibration(float leftMotorLevel, float rightMotorLevel)
		{
			this.SetVibration(leftMotorLevel, rightMotorLevel, 0f, 0f);
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x0009F2A8 File Offset: 0x0009D4A8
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

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002554 RID: 9556 RVA: 0x0009F330 File Offset: 0x0009D530
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x000298AC File Offset: 0x00027AAC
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

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x0009F384 File Offset: 0x0009D584
		// (set) Token: 0x06002557 RID: 9559 RVA: 0x000298C8 File Offset: 0x00027AC8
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

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x0009F3D8 File Offset: 0x0009D5D8
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x000298E4 File Offset: 0x00027AE4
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

		// Token: 0x0600255A RID: 9562 RVA: 0x0009F42C File Offset: 0x0009D62C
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

		// Token: 0x0600255B RID: 9563 RVA: 0x0009F4A8 File Offset: 0x0009D6A8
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

		// Token: 0x0600255C RID: 9564 RVA: 0x00029900 File Offset: 0x00027B00
		public void SetLightColor(float red, float green, float blue)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			this.SetLightColor(red, green, blue, 1f);
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x0009F538 File Offset: 0x0009D738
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

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x0002992A File Offset: 0x00027B2A
		// (set) Token: 0x0600255F RID: 9567 RVA: 0x00029969 File Offset: 0x00027B69
		public DualSenseMicrophoneLightMode microphoneLightMode
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return DualSenseMicrophoneLightMode.Off;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
				{
					return DualSenseMicrophoneLightMode.Off;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.microphoneLightMode;
			}
			set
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
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.microphoneLightMode = value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x000299A7 File Offset: 0x00027BA7
		// (set) Token: 0x06002561 RID: 9569 RVA: 0x000299E6 File Offset: 0x00027BE6
		public DualSenseOtherLightBrightness otherLightBrightness
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return DualSenseOtherLightBrightness.High;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
				{
					return DualSenseOtherLightBrightness.High;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.otherLightBrightness;
			}
			set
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
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.otherLightBrightness = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002562 RID: 9570 RVA: 0x00029A24 File Offset: 0x00027C24
		// (set) Token: 0x06002563 RID: 9571 RVA: 0x00029A63 File Offset: 0x00027C63
		public DualSensePlayerLightFlags playerLights
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return DualSensePlayerLightFlags.None;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
				{
					return DualSensePlayerLightFlags.None;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.playerLights;
			}
			set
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
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.playerLights = value;
			}
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0009F5AC File Offset: 0x0009D7AC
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

		// Token: 0x06002565 RID: 9573 RVA: 0x0009F608 File Offset: 0x0009D808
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

		// Token: 0x06002566 RID: 9574 RVA: 0x0009F664 File Offset: 0x0009D864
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

		// Token: 0x06002567 RID: 9575 RVA: 0x0009F6C0 File Offset: 0x0009D8C0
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

		// Token: 0x06002568 RID: 9576 RVA: 0x0009F71C File Offset: 0x0009D91C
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

		// Token: 0x06002569 RID: 9577 RVA: 0x0009F778 File Offset: 0x0009D978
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

		// Token: 0x0600256A RID: 9578 RVA: 0x0009F7D4 File Offset: 0x0009D9D4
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

		// Token: 0x0600256B RID: 9579 RVA: 0x00029AA1 File Offset: 0x00027CA1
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

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x0600256C RID: 9580 RVA: 0x00029AD6 File Offset: 0x00027CD6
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

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x00029B0D File Offset: 0x00027D0D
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

		// Token: 0x0600256E RID: 9582 RVA: 0x0009F834 File Offset: 0x0009DA34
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

		// Token: 0x0600256F RID: 9583 RVA: 0x0009F888 File Offset: 0x0009DA88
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

		// Token: 0x06002570 RID: 9584 RVA: 0x0009F8F4 File Offset: 0x0009DAF4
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

		// Token: 0x06002571 RID: 9585 RVA: 0x0009F960 File Offset: 0x0009DB60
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

		// Token: 0x06002572 RID: 9586 RVA: 0x0009F9DC File Offset: 0x0009DBDC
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

		// Token: 0x06002573 RID: 9587 RVA: 0x0009FA58 File Offset: 0x0009DC58
		public bool IsTouching(int index)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO && base.enabled && ReInput.IsInputAllowed(ControllerType.Joystick) && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.IsTouchingAtIndex(index);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x0009FAAC File Offset: 0x0009DCAC
		public bool IsTouchingByTouchId(int touchId)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO && base.enabled && ReInput.IsInputAllowed(ControllerType.Joystick) && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.IsTouchingAtTouchId(touchId);
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06002575 RID: 9589 RVA: 0x00029B3A File Offset: 0x00027D3A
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

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002576 RID: 9590 RVA: 0x00029B79 File Offset: 0x00027D79
		public bool batteryCharging
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return false;
				}
				return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.BatteryCharging;
			}
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00029BB0 File Offset: 0x00027DB0
		public bool SetTriggerEffect(DualSenseTriggerType trigger, IDualSenseTriggerEffect effect)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.SetTriggerEffect(trigger, effect);
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x0009FB00 File Offset: 0x0009DD00
		public DualSenseTriggerEffectStates GetTriggerEffectStates()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return default(DualSenseTriggerEffectStates);
			}
			return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetTriggerEffectStates();
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x00029BDF File Offset: 0x00027DDF
		Vector3 IDualShock4Extension.GetGyroscopeValue()
		{
			return this.GetGyroscopeValue();
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x00029BE7 File Offset: 0x00027DE7
		Vector3 IDualShock4Extension.GetGyroscopeValueRaw()
		{
			return this.GetGyroscopeValueRaw();
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x00029BEF File Offset: 0x00027DEF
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

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600257C RID: 9596 RVA: 0x00029C1C File Offset: 0x00027E1C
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

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x00029C49 File Offset: 0x00027E49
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

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x0600257E RID: 9598 RVA: 0x00029C7A File Offset: 0x00027E7A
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

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x00029CAB File Offset: 0x00027EAB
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

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x00029CD8 File Offset: 0x00027ED8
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

		// Token: 0x06002581 RID: 9601 RVA: 0x00029D05 File Offset: 0x00027F05
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.AaNDqQfehEhcyVbkpbAQgCokgDTAc();
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x00029D1E File Offset: 0x00027F1E
		internal override void ZWRQOykhQoLMdeppwupQTTdHkAAM(IControllerExtensionSource A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_1 as DualSenseExtension.sJxbNZTGSeROrzsaCUqoIKWBsOEL;
			this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO = this.hMLncridNvodxaJbGlkcSYRGdtgb != null && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA != null;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x00029D4B File Offset: 0x00027F4B
		internal override Controller.Extension sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return new DualSenseExtension(this);
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x0009FB40 File Offset: 0x0009DD40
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

		// Token: 0x06002585 RID: 9605 RVA: 0x0009FB98 File Offset: 0x0009DD98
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

		// Token: 0x04001744 RID: 5956
		private DualSenseExtension.sJxbNZTGSeROrzsaCUqoIKWBsOEL hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x04001745 RID: 5957
		private bool DqWoyzIwBMtIYTOxEaWpZvaxBqqO;

		// Token: 0x04001746 RID: 5958
		private TimerAbs[] RlxwHhCiKWhMhbzCrsCAmHZHBLCb;

		// Token: 0x020003B3 RID: 947
		private class sJxbNZTGSeROrzsaCUqoIKWBsOEL : IControllerExtensionSource
		{
			// Token: 0x06002586 RID: 9606 RVA: 0x00029D53 File Offset: 0x00027F53
			public sJxbNZTGSeROrzsaCUqoIKWBsOEL(IDriver_DualSense A_1, bool A_2, int A_3)
			{
				this.LiFptmsSiiAUKHDPBqyAaeiFanHjA = A_1;
				this.GzeYHHhqJNVYMsMYvRwMWRcFLmVi = A_2;
				this.JjyYZxEmBMlrNGnbVBDMcREoRquh = A_3;
			}

			// Token: 0x04001747 RID: 5959
			public readonly IDriver_DualSense LiFptmsSiiAUKHDPBqyAaeiFanHjA;

			// Token: 0x04001748 RID: 5960
			public readonly bool GzeYHHhqJNVYMsMYvRwMWRcFLmVi;

			// Token: 0x04001749 RID: 5961
			public readonly int JjyYZxEmBMlrNGnbVBDMcREoRquh;
		}
	}
}
