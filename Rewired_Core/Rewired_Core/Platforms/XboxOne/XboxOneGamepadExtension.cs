using System;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;

namespace Rewired.Platforms.XboxOne
{
	// Token: 0x0200023A RID: 570
	public sealed class XboxOneGamepadExtension : Controller.Extension, IControllerVibrator
	{
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x00023228 File Offset: 0x00021428
		private Joystick nUOYpiiUKIotbOtcaxBnfOogqSbW
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0007CDAC File Offset: 0x0007AFAC
		public int xboxOneUserId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return -1;
				}
				if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ZPWuihcZSayAfWnLHryFrPIAidfI == null || this.nUOYpiiUKIotbOtcaxBnfOogqSbW == null)
				{
					return -1;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ZPWuihcZSayAfWnLHryFrPIAidfI.GetXboxOneUserIdFromUnityJoystick(this.nUOYpiiUKIotbOtcaxBnfOogqSbW.unityId);
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x0007CE08 File Offset: 0x0007B008
		public ulong xboxOneJoystickId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0UL;
				}
				if (this.nUOYpiiUKIotbOtcaxBnfOogqSbW == null)
				{
					return 0UL;
				}
				long? systemId = this.nUOYpiiUKIotbOtcaxBnfOogqSbW.systemId;
				if (systemId == null)
				{
					return 0UL;
				}
				return (ulong)systemId.Value;
			}
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x0007CE5C File Offset: 0x0007B05C
		internal XboxOneGamepadExtension(bool A_1, IXboxOneInputSource A_2)
			: base(new XboxOneGamepadExtension.yWitfyeSjAGerqtqqsDVFTRrtFHe(A_1, A_2, default(FpRZdZCsBpNarRmGlItKPJsVMwqG)))
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("xboxOneInputSource");
			}
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb = new TimerAbs[4];
			ArrayTools.Populate<TimerAbs>(this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb, 0, this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb.Length);
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x00023230 File Offset: 0x00021430
		private XboxOneGamepadExtension(XboxOneGamepadExtension A_1)
			: base(A_1)
		{
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb = new TimerAbs[4];
			ArrayTools.Populate<TimerAbs>(this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb, 0, this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb.Length);
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x00023259 File Offset: 0x00021459
		public int vibrationMotorCount
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return 4;
			}
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00023277 File Offset: 0x00021477
		public void SetVibration(int motorIndex, float motorLevel)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, false);
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x00023287 File Offset: 0x00021487
		public void SetVibration(int motorIndex, float motorLevel, float duration)
		{
			this.SetVibration(motorIndex, motorLevel, duration, false);
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x00023293 File Offset: 0x00021493
		public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x0007CEB0 File Offset: 0x0007B0B0
		public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (motorIndex < 0 || motorIndex >= 4)
			{
				return;
			}
			XboxOneGamepadMotorType xboxOneGamepadMotorType;
			switch (motorIndex)
			{
			case 0:
				xboxOneGamepadMotorType = XboxOneGamepadMotorType.LeftMotor;
				break;
			case 1:
				xboxOneGamepadMotorType = XboxOneGamepadMotorType.RightMotor;
				break;
			case 2:
				xboxOneGamepadMotorType = XboxOneGamepadMotorType.LeftTriggerMotor;
				break;
			case 3:
				xboxOneGamepadMotorType = XboxOneGamepadMotorType.RightTriggerMotor;
				break;
			default:
				throw new NotImplementedException();
			}
			this.SetVibration(xboxOneGamepadMotorType, motorLevel, duration, stopOtherMotors);
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0007CF1C File Offset: 0x0007B11C
		public float GetVibration(int motorIndex)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0f;
			}
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return 0f;
			}
			switch (motorIndex)
			{
			case 0:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fLZGgirgVxTXfdnUOoomcipRHALD;
			case 1:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fiTvtPgHYEggqfpuDEBDikVcDYDZA;
			case 2:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fisBgrJKNJZIfIXPxxnluYMfPGjQA;
			case 3:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.ydpgydWoIAplgTTDECQEyaVceQNN;
			default:
				return 0f;
			}
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x0007CFBC File Offset: 0x0007B1BC
		public float GetVibration(XboxOneGamepadMotorType motor)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0f;
			}
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return 0f;
			}
			switch (motor)
			{
			case XboxOneGamepadMotorType.LeftMotor:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fLZGgirgVxTXfdnUOoomcipRHALD;
			case XboxOneGamepadMotorType.RightMotor:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fiTvtPgHYEggqfpuDEBDikVcDYDZA;
			case XboxOneGamepadMotorType.LeftTriggerMotor:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fisBgrJKNJZIfIXPxxnluYMfPGjQA;
			case XboxOneGamepadMotorType.RightTriggerMotor:
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.ydpgydWoIAplgTTDECQEyaVceQNN;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x0007D05C File Offset: 0x0007B25C
		public void StopVibration()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.BjHHvXpZprwBObxHMODqGHmgDTfB();
			for (int i = 0; i < 4; i++)
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Clear();
			}
			this.dqWeiDVRpdzJxQraOdQLlxWGAGTN();
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000232A3 File Offset: 0x000214A3
		public void SetVibration(XboxOneGamepadMotorType motor, float motorLevel)
		{
			this.SetVibration(motor, motorLevel, 0f, false);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000232B3 File Offset: 0x000214B3
		public void SetVibration(XboxOneGamepadMotorType motor, float motorLevel, float duration)
		{
			this.SetVibration(motor, motorLevel, duration, false);
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x000232BF File Offset: 0x000214BF
		public void SetVibration(XboxOneGamepadMotorType motor, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motor, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0007D0C0 File Offset: 0x0007B2C0
		public void SetVibration(XboxOneGamepadMotorType motor, float motorLevel, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			if (stopOtherMotors)
			{
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.BjHHvXpZprwBObxHMODqGHmgDTfB();
				for (int i = 0; i < 4; i++)
				{
					this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Clear();
				}
			}
			motorLevel = MathTools.Clamp01(motorLevel);
			switch (motor)
			{
			case XboxOneGamepadMotorType.LeftMotor:
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fLZGgirgVxTXfdnUOoomcipRHALD = motorLevel;
				break;
			case XboxOneGamepadMotorType.RightMotor:
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fiTvtPgHYEggqfpuDEBDikVcDYDZA = motorLevel;
				break;
			case XboxOneGamepadMotorType.LeftTriggerMotor:
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fisBgrJKNJZIfIXPxxnluYMfPGjQA = motorLevel;
				break;
			case XboxOneGamepadMotorType.RightTriggerMotor:
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.ydpgydWoIAplgTTDECQEyaVceQNN = motorLevel;
				break;
			default:
				throw new NotImplementedException();
			}
			this.xhncOfpZKJwaIewWmoVXhKVNHQUK(motor, motorLevel, duration);
			this.dqWeiDVRpdzJxQraOdQLlxWGAGTN();
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x000232CF File Offset: 0x000214CF
		public void SetVibration(float leftMotorLevel, float rightMotorLevel)
		{
			this.SetVibration(leftMotorLevel, rightMotorLevel, false);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0007D1A4 File Offset: 0x0007B3A4
		public void SetVibration(float leftMotorLevel, float rightMotorLevel, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			if (stopOtherMotors)
			{
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.BjHHvXpZprwBObxHMODqGHmgDTfB();
				for (int i = 0; i < 4; i++)
				{
					this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Clear();
				}
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.ZfRBXmEhJvPoTeflGyuoDkHQmITkc = this.xboxOneJoystickId;
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fLZGgirgVxTXfdnUOoomcipRHALD = MathTools.Clamp01(leftMotorLevel);
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fiTvtPgHYEggqfpuDEBDikVcDYDZA = MathTools.Clamp01(rightMotorLevel);
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[0].Clear();
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[1].Clear();
			this.dqWeiDVRpdzJxQraOdQLlxWGAGTN();
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0007D268 File Offset: 0x0007B468
		public void SetVibration(float leftMotorLevel, float rightMotorLevel, float leftTriggerLevel, float rightTriggerLevel)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.ZfRBXmEhJvPoTeflGyuoDkHQmITkc = this.xboxOneJoystickId;
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fLZGgirgVxTXfdnUOoomcipRHALD = MathTools.Clamp01(leftMotorLevel);
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fiTvtPgHYEggqfpuDEBDikVcDYDZA = MathTools.Clamp01(rightMotorLevel);
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.fisBgrJKNJZIfIXPxxnluYMfPGjQA = MathTools.Clamp01(leftTriggerLevel);
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb.ydpgydWoIAplgTTDECQEyaVceQNN = MathTools.Clamp01(rightTriggerLevel);
			for (int i = 0; i < 4; i++)
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Clear();
			}
			this.dqWeiDVRpdzJxQraOdQLlxWGAGTN();
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x0007D32C File Offset: 0x0007B52C
		public void PulseVibrateMotor(XboxOneGamepadMotorType motor, float startLevel, float endLevel, float duration)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!base.isJoystickConnected || !this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			this.xhncOfpZKJwaIewWmoVXhKVNHQUK(motor, 0f, 0f);
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ZPWuihcZSayAfWnLHryFrPIAidfI.PulseVibrateMotor(this.xboxOneJoystickId, motor, startLevel, endLevel, duration);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x000232DA File Offset: 0x000214DA
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			this.AaNDqQfehEhcyVbkpbAQgCokgDTAc();
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x000232E2 File Offset: 0x000214E2
		internal override void ZWRQOykhQoLMdeppwupQTTdHkAAM(IControllerExtensionSource A_1)
		{
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA = A_1 as XboxOneGamepadExtension.yWitfyeSjAGerqtqqsDVFTRrtFHe;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x000232F0 File Offset: 0x000214F0
		internal override Controller.Extension sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return new XboxOneGamepadExtension(this);
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x0007D398 File Offset: 0x0007B598
		private void AaNDqQfehEhcyVbkpbAQgCokgDTAc()
		{
			if (!this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GzeYHHhqJNVYMsMYvRwMWRcFLmVi)
			{
				return;
			}
			for (int i = 0; i < 4; i++)
			{
				if (this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[i].Update())
				{
					this.SetVibration(i, 0f, false);
				}
			}
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x0007D3DC File Offset: 0x0007B5DC
		private void xhncOfpZKJwaIewWmoVXhKVNHQUK(XboxOneGamepadMotorType A_1, float A_2, float A_3)
		{
			int num;
			switch (A_1)
			{
			case XboxOneGamepadMotorType.LeftMotor:
				num = 0;
				break;
			case XboxOneGamepadMotorType.RightMotor:
				num = 1;
				break;
			case XboxOneGamepadMotorType.LeftTriggerMotor:
				num = 2;
				break;
			case XboxOneGamepadMotorType.RightTriggerMotor:
				num = 3;
				break;
			default:
				throw new NotImplementedException();
			}
			if (A_2 <= 0f || A_3 <= 0f)
			{
				this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[num].Clear();
				return;
			}
			this.RlxwHhCiKWhMhbzCrsCAmHZHBLCb[num].Start((double)A_3);
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x000232F8 File Offset: 0x000214F8
		private void dqWeiDVRpdzJxQraOdQLlxWGAGTN()
		{
			if (!base.isJoystickConnected)
			{
				return;
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ZPWuihcZSayAfWnLHryFrPIAidfI.SetXboxOneVibration(this.xboxOneJoystickId, this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.dAVHTTFzDlCZClnDLPjpaCjjZCenb);
		}

		// Token: 0x0400104B RID: 4171
		private XboxOneGamepadExtension.yWitfyeSjAGerqtqqsDVFTRrtFHe uzgwjpLnNgibHHMgpFXRrWZLSxeDA;

		// Token: 0x0400104C RID: 4172
		private TimerAbs[] RlxwHhCiKWhMhbzCrsCAmHZHBLCb;

		// Token: 0x0200023B RID: 571
		private class yWitfyeSjAGerqtqqsDVFTRrtFHe : IControllerExtensionSource
		{
			// Token: 0x0600198C RID: 6540 RVA: 0x00023325 File Offset: 0x00021525
			public yWitfyeSjAGerqtqqsDVFTRrtFHe(bool A_1, IXboxOneInputSource A_2, FpRZdZCsBpNarRmGlItKPJsVMwqG A_3)
			{
				this.dAVHTTFzDlCZClnDLPjpaCjjZCenb = A_3;
				this.ZPWuihcZSayAfWnLHryFrPIAidfI = A_2;
				this.GzeYHHhqJNVYMsMYvRwMWRcFLmVi = A_1;
			}

			// Token: 0x0400104D RID: 4173
			public const int JjyYZxEmBMlrNGnbVBDMcREoRquh = 4;

			// Token: 0x0400104E RID: 4174
			public FpRZdZCsBpNarRmGlItKPJsVMwqG dAVHTTFzDlCZClnDLPjpaCjjZCenb;

			// Token: 0x0400104F RID: 4175
			public readonly IXboxOneInputSource ZPWuihcZSayAfWnLHryFrPIAidfI;

			// Token: 0x04001050 RID: 4176
			public readonly bool GzeYHHhqJNVYMsMYvRwMWRcFLmVi;
		}
	}
}
