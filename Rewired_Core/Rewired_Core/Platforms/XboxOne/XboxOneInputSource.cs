using System;
using System.Collections.Generic;
using Rewired.Platforms.Custom;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Platforms.XboxOne
{
	// Token: 0x0200023E RID: 574
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class XboxOneInputSource : CustomInputSource, IXboxOneInputSource
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x00023370 File Offset: 0x00021570
		public override bool isReady
		{
			get
			{
				return this.gndUKWRWorcSDOnRbQywHuwZeDut;
			}
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0007D444 File Offset: 0x0007B644
		public XboxOneInputSource()
			: base(21)
		{
			try
			{
				this.ggBrgoMYGhnCtvIJpPFnpvetDKGr = new Queue<XboxOneInputSource.VToaLOGJtGTKMaEoRWftoqITLbxjA>();
				base.useApproximateMatching = false;
				for (int i = 0; i < 8; i++)
				{
					int num = i + 1;
					XboxOneInputSource.BadConnectionReason badConnectionReason;
					bool flag = this.EnRZxQJJfYPtQadzQHvdAGRnIbqA((uint)num, true, out badConnectionReason);
					ulong num2 = (flag ? UnityTools.externalTools.XboxOneInput_GetControllerId((uint)num) : 0UL);
					base.AddJoystick(new XboxOneInputSource.xjPRqBpPFCLPDkOcxmjniAPMClsc(this, num2, num, flag)
					{
						supportsVibration = true
					});
				}
				UnityTools.externalTools.XboxOneInput_OnGamepadStateChange += new Action<uint, bool>(this.gncmFrEidMGXcFDzqLfruCzbEVoI);
				this.gndUKWRWorcSDOnRbQywHuwZeDut = true;
			}
			catch
			{
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x0007D4EC File Offset: 0x0007B6EC
		public override void Update()
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.jAVjNllQbXtFYffvSjmMmXTyMpgt();
			UnityTools.externalTools.XboxOne_Gamepad_UpdatePlugin();
			IList<CustomInputSource.Joystick> joysticks = base.GetJoysticks();
			int count = joysticks.Count;
			for (int i = 0; i < count; i++)
			{
				joysticks[i].Update();
			}
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x0007D538 File Offset: 0x0007B738
		private void gncmFrEidMGXcFDzqLfruCzbEVoI(uint A_1, bool A_2)
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (A_1 <= 0U)
			{
				Logger.LogError("Invalid unity joystick id");
				return;
			}
			if (A_2)
			{
				XboxOneInputSource.BadConnectionReason badConnectionReason;
				if (this.EnRZxQJJfYPtQadzQHvdAGRnIbqA(A_1, true, out badConnectionReason))
				{
					this.ApcRaknNwxVeWKWucquMjlXpabPHA(A_1, true);
					return;
				}
			}
			else
			{
				int num = (int)(A_1 - 1U);
				(base.GetJoysticks()[num] as XboxOneInputSource.xjPRqBpPFCLPDkOcxmjniAPMClsc).Disconnect();
				this.OnJoystickDisconnected();
			}
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x0007D598 File Offset: 0x0007B798
		private void ApcRaknNwxVeWKWucquMjlXpabPHA(uint A_1, bool A_2)
		{
			int num = (int)(A_1 - 1U);
			XboxOneInputSource.xjPRqBpPFCLPDkOcxmjniAPMClsc xjPRqBpPFCLPDkOcxmjniAPMClsc = base.GetJoysticks()[num] as XboxOneInputSource.xjPRqBpPFCLPDkOcxmjniAPMClsc;
			ulong num2 = UnityTools.externalTools.XboxOneInput_GetControllerId(A_1);
			xjPRqBpPFCLPDkOcxmjniAPMClsc.ghcFXaeluEzFoqotslqiBdlfTausB(num2);
			if (A_2)
			{
				this.OnJoystickConnected();
			}
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0007D5D8 File Offset: 0x0007B7D8
		private void jAVjNllQbXtFYffvSjmMmXTyMpgt()
		{
			int i = this.ggBrgoMYGhnCtvIJpPFnpvetDKGr.Count;
			if (i == 0)
			{
				return;
			}
			bool flag = false;
			uint currentFrame = ReInput.time.currentFrame;
			while (i > 0)
			{
				XboxOneInputSource.VToaLOGJtGTKMaEoRWftoqITLbxjA vtoaLOGJtGTKMaEoRWftoqITLbxjA = this.ggBrgoMYGhnCtvIJpPFnpvetDKGr.Dequeue();
				if (currentFrame >= vtoaLOGJtGTKMaEoRWftoqITLbxjA.fCAlVdAbClgSTeeqNNUJDstydFPGb + 1U)
				{
					XboxOneInputSource.BadConnectionReason badConnectionReason;
					if (this.EnRZxQJJfYPtQadzQHvdAGRnIbqA(vtoaLOGJtGTKMaEoRWftoqITLbxjA.QVhZuCEnAmoNpfprRwpUaZFAbOZu, true, out badConnectionReason))
					{
						this.ApcRaknNwxVeWKWucquMjlXpabPHA(vtoaLOGJtGTKMaEoRWftoqITLbxjA.QVhZuCEnAmoNpfprRwpUaZFAbOZu, false);
						flag = true;
					}
				}
				else
				{
					this.ggBrgoMYGhnCtvIJpPFnpvetDKGr.Enqueue(vtoaLOGJtGTKMaEoRWftoqITLbxjA);
				}
				i--;
			}
			if (flag)
			{
				this.OnJoystickConnected();
			}
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0007D65C File Offset: 0x0007B85C
		private bool EnRZxQJJfYPtQadzQHvdAGRnIbqA(uint A_1, bool A_2, out XboxOneInputSource.BadConnectionReason A_3)
		{
			if (!UnityTools.externalTools.XboxOneInput_IsGamepadActive(A_1))
			{
				A_3 = XboxOneInputSource.BadConnectionReason.GamepadNotActive;
				return false;
			}
			string text = UnityTools.externalTools.XboxOneInput_GetControllerType(UnityTools.externalTools.XboxOneInput_GetControllerId(A_1));
			if (string.IsNullOrEmpty(text) || text == " ")
			{
				if (A_2)
				{
					this.ggBrgoMYGhnCtvIJpPFnpvetDKGr.Enqueue(new XboxOneInputSource.VToaLOGJtGTKMaEoRWftoqITLbxjA(A_1, ReInput.time.currentFrame));
				}
				A_3 = XboxOneInputSource.BadConnectionReason.InvalidName;
				return false;
			}
			A_3 = XboxOneInputSource.BadConnectionReason.None;
			return true;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00023378 File Offset: 0x00021578
		private void QYuPjUYnYPTNtICPSGRgwsxeEOIm()
		{
			if (this.DZVfaQhmArYcFbUQyKbOHswFPQmjc)
			{
				return;
			}
			this.DZVfaQhmArYcFbUQyKbOHswFPQmjc = true;
			Logger.LogError("A required native library is missing! See documentation for Xbox One installation instructions.");
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x00023394 File Offset: 0x00021594
		public int GetXboxOneUserIdFromUnityJoystick(int unityJoystickId)
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return -1;
			}
			return UnityTools.externalTools.XboxOneInput_GetUserIdForGamepad((uint)unityJoystickId);
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x0007D6D0 File Offset: 0x0007B8D0
		public void PulseVibrateMotor(ulong xboxOneJoystickId, XboxOneGamepadMotorType motor, float startLevel, float endLevel, float duration)
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			ulong num = (ulong)(duration * 1000f);
			UnityTools.externalTools.XboxOne_Gamepad_PulseVibrateMotor(xboxOneJoystickId, (int)motor, startLevel, endLevel, num);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x000233AB File Offset: 0x000215AB
		public bool SetXboxOneVibration(ulong xboxOneJoystickId, FpRZdZCsBpNarRmGlItKPJsVMwqG vibration)
		{
			return this.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.externalTools.XboxOne_Gamepad_SetGamepadVibration(xboxOneJoystickId, vibration.fLZGgirgVxTXfdnUOoomcipRHALD, vibration.fiTvtPgHYEggqfpuDEBDikVcDYDZA, vibration.fisBgrJKNJZIfIXPxxnluYMfPGjQA, vibration.ydpgydWoIAplgTTDECQEyaVceQNN);
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x000233DA File Offset: 0x000215DA
		public override void Dispose()
		{
			base.Dispose();
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0007D700 File Offset: 0x0007B900
		~XboxOneInputSource()
		{
			this.Dispose(false);
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x000233EF File Offset: 0x000215EF
		protected override void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				UnityTools.externalTools.XboxOneInput_OnGamepadStateChange -= new Action<uint, bool>(this.gncmFrEidMGXcFDzqLfruCzbEVoI);
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x0400105B RID: 4187
		private const int kNqxznGwvmBLFAloNDZUqLYitOzK = 8;

		// Token: 0x0400105C RID: 4188
		private readonly bool gndUKWRWorcSDOnRbQywHuwZeDut;

		// Token: 0x0400105D RID: 4189
		private bool DZVfaQhmArYcFbUQyKbOHswFPQmjc;

		// Token: 0x0400105E RID: 4190
		private Queue<XboxOneInputSource.VToaLOGJtGTKMaEoRWftoqITLbxjA> ggBrgoMYGhnCtvIJpPFnpvetDKGr;

		// Token: 0x0400105F RID: 4191
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

		// Token: 0x0200023F RID: 575
		[CustomObfuscation(rename = false)]
		private enum BadConnectionReason
		{
			// Token: 0x04001061 RID: 4193
			[CustomObfuscation(rename = false)]
			None,
			// Token: 0x04001062 RID: 4194
			[CustomObfuscation(rename = false)]
			GamepadNotActive,
			// Token: 0x04001063 RID: 4195
			[CustomObfuscation(rename = false)]
			InvalidName
		}

		// Token: 0x02000240 RID: 576
		private struct VToaLOGJtGTKMaEoRWftoqITLbxjA
		{
			// Token: 0x0600199C RID: 6556 RVA: 0x0002341A File Offset: 0x0002161A
			public VToaLOGJtGTKMaEoRWftoqITLbxjA(uint A_1, uint A_2)
			{
				this.QVhZuCEnAmoNpfprRwpUaZFAbOZu = A_1;
				this.fCAlVdAbClgSTeeqNNUJDstydFPGb = A_2;
			}

			// Token: 0x04001064 RID: 4196
			public uint QVhZuCEnAmoNpfprRwpUaZFAbOZu;

			// Token: 0x04001065 RID: 4197
			public uint fCAlVdAbClgSTeeqNNUJDstydFPGb;
		}

		// Token: 0x02000241 RID: 577
		private class xjPRqBpPFCLPDkOcxmjniAPMClsc : CustomInputSource.Joystick
		{
			// Token: 0x170005AA RID: 1450
			// (get) Token: 0x0600199D RID: 6557 RVA: 0x0002342A File Offset: 0x0002162A
			public ulong lOueIdqsCBuxNScODKrtVqQGxKvX
			{
				get
				{
					return this.iRAgHOXWcYiFFQxPoWURpiCACPEV;
				}
			}

			// Token: 0x0600199E RID: 6558 RVA: 0x0007D730 File Offset: 0x0007B930
			public xjPRqBpPFCLPDkOcxmjniAPMClsc(IXboxOneInputSource A_1, ulong A_2, int A_3, bool A_4)
				: base(A_4 ? UnityTools.externalTools.XboxOneInput_GetControllerType(A_2) : "Xbox One Controller", new long?((long)A_2), A_3, 6, 14)
			{
				this.wlZLrdRieZhXTiSIujorIzkcOGmQ = A_1;
				this.xYouOoEkHHsllmSibHHcmEhXsGsu = A_3 - 1;
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA = new string[6];
				this.iDXukBpjAxJaiuqUcTxNICKRwZeP();
				base.extension = new XboxOneGamepadExtension(true, A_1);
				this._isConnected = A_4;
				if (this._isConnected)
				{
					this.ghcFXaeluEzFoqotslqiBdlfTausB(A_2);
					return;
				}
				this.iRAgHOXWcYiFFQxPoWURpiCACPEV = A_2;
			}

			// Token: 0x0600199F RID: 6559 RVA: 0x0007D7B4 File Offset: 0x0007B9B4
			public override void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
			{
				if (!this._isConnected)
				{
					return;
				}
				IList<CustomInputSource.Button> buttons = base.Buttons;
				buttons[0].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(0);
				buttons[1].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(1);
				buttons[2].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(2);
				buttons[3].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(3);
				buttons[4].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(4);
				buttons[5].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(5);
				buttons[6].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(6);
				buttons[7].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(7);
				buttons[8].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(8);
				buttons[9].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(9);
				buttons[10].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(12);
				buttons[11].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(15);
				buttons[12].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(13);
				buttons[13].value = this.JYmwhgxlSjlKPbMsEQpymLWRbnxJ(14);
				IList<CustomInputSource.Axis> axes = base.Axes;
				axes[0].value = Input.GetAxisRaw(this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[0]);
				axes[1].value = Input.GetAxisRaw(this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[1]);
				axes[2].value = Input.GetAxisRaw(this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[2]);
				axes[3].value = Input.GetAxisRaw(this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[3]);
				axes[4].value = Input.GetAxisRaw(this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[4]);
				axes[5].value = Input.GetAxisRaw(this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[5]);
			}

			// Token: 0x060019A0 RID: 6560 RVA: 0x0007D980 File Offset: 0x0007BB80
			public void ghcFXaeluEzFoqotslqiBdlfTausB(ulong A_1)
			{
				if (this._isConnected)
				{
					return;
				}
				this._isConnected = true;
				this.iRAgHOXWcYiFFQxPoWURpiCACPEV = A_1;
				base.systemId = new long?((long)A_1);
				if (UnityTools.externalTools.XboxOneInput_GetJoystickId(A_1) != (uint)base.unityId)
				{
					Logger.LogError("Unity joystick id does not match expected id!");
					this._isConnected = false;
					return;
				}
				this.NlUJYnolpzJMmGOFmTZDqQaaxRsA();
			}

			// Token: 0x060019A1 RID: 6561 RVA: 0x0007D9DC File Offset: 0x0007BBDC
			private void NlUJYnolpzJMmGOFmTZDqQaaxRsA()
			{
				if (this._isConnected)
				{
					this._deviceName = UnityTools.externalTools.XboxOneInput_GetControllerType(this.iRAgHOXWcYiFFQxPoWURpiCACPEV);
				}
				this._customName = "Controller " + base.unityId.ToString();
			}

			// Token: 0x060019A2 RID: 6562 RVA: 0x00023432 File Offset: 0x00021632
			private bool JYmwhgxlSjlKPbMsEQpymLWRbnxJ(int A_1)
			{
				return Input.GetKey(KeyCode.Joystick1Button0 + A_1 + this.xYouOoEkHHsllmSibHHcmEhXsGsu * 20);
			}

			// Token: 0x060019A3 RID: 6563 RVA: 0x0007DA28 File Offset: 0x0007BC28
			private void iDXukBpjAxJaiuqUcTxNICKRwZeP()
			{
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[0] = UnityTools.GetUnityInputAxisNameByJoystickId(base.unityId, 0);
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[1] = UnityTools.GetUnityInputAxisNameByJoystickId(base.unityId, 1);
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[2] = UnityTools.GetUnityInputAxisNameByJoystickId(base.unityId, 3);
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[3] = UnityTools.GetUnityInputAxisNameByJoystickId(base.unityId, 4);
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[4] = UnityTools.GetUnityInputAxisNameByJoystickId(base.unityId, 8);
				this.XRCEhxFLVCnsBZgjAziLOJDTexSaA[5] = UnityTools.GetUnityInputAxisNameByJoystickId(base.unityId, 9);
			}

			// Token: 0x04001066 RID: 4198
			private const int hgqYhFLxgucdgoKhjEtPwOXlDpvT = 6;

			// Token: 0x04001067 RID: 4199
			private const int BZVSKUJVRdfoDJCddaZACisreGWS = 14;

			// Token: 0x04001068 RID: 4200
			private const string GKUtLOnUMDDrpvkRjcOQlNHmddOBA = "Xbox One Controller";

			// Token: 0x04001069 RID: 4201
			private const int zGGIkmSBezaVJzOuHBtcLlMWHBpI = 0;

			// Token: 0x0400106A RID: 4202
			private const int GYxkcSlhEJaCTEYwpVzDejSLbCQEb = 1;

			// Token: 0x0400106B RID: 4203
			private const int tPnYRXJnZAllpCQKhGffEDbpyhBiA = 2;

			// Token: 0x0400106C RID: 4204
			private const int YcRvxiliZPeLbZSquocECBvbDIRo = 3;

			// Token: 0x0400106D RID: 4205
			private const int LYBmdmiZyAmdyiCIuxbrzGynuXzq = 4;

			// Token: 0x0400106E RID: 4206
			private const int ynjCZAEvOmlYXNQqHnliiFggWqSn = 5;

			// Token: 0x0400106F RID: 4207
			private const int IgYUSvSwzgqWSFhwhUNWxYkSIuut = 6;

			// Token: 0x04001070 RID: 4208
			private const int nPBDtWsBNEHXZnWIVicJvKBaiIpC = 7;

			// Token: 0x04001071 RID: 4209
			private const int ZKzadPebAWOgXyhyTmBnznVePTzPA = 8;

			// Token: 0x04001072 RID: 4210
			private const int bJIenWQXiNaMNkEyrDyfEFnGtpRx = 9;

			// Token: 0x04001073 RID: 4211
			private const int GwjSakHJySzaAFgTrfcQbUtEtlPX = 12;

			// Token: 0x04001074 RID: 4212
			private const int VSrZsTpUBmDtNJfVBpIlEueKxduF = 13;

			// Token: 0x04001075 RID: 4213
			private const int bkwFQtraYByjtBcUTgouBpKrEfqvA = 14;

			// Token: 0x04001076 RID: 4214
			private const int fnNCuHYqdSweJiOQObYnMhZmTpnh = 15;

			// Token: 0x04001077 RID: 4215
			private const int jBhgdLoMHZxuNLizqXwLwadwnsTd = 0;

			// Token: 0x04001078 RID: 4216
			private const int URSFhgKgptKZphdiqMhJtGDcgBDD = 1;

			// Token: 0x04001079 RID: 4217
			private const int NHtkfaAHInetRbMhPzlkmwBcXzCt = 3;

			// Token: 0x0400107A RID: 4218
			private const int QBafCWAouyIYrizfEjbokugyfnKWA = 4;

			// Token: 0x0400107B RID: 4219
			private const int bUAaQPbRmHcMDmFErCvgPRjtCTLnA = 8;

			// Token: 0x0400107C RID: 4220
			private const int GWFwCKXFhyaCtDYfjrNBqvZyQlJiA = 9;

			// Token: 0x0400107D RID: 4221
			private readonly IXboxOneInputSource wlZLrdRieZhXTiSIujorIzkcOGmQ;

			// Token: 0x0400107E RID: 4222
			private int xYouOoEkHHsllmSibHHcmEhXsGsu;

			// Token: 0x0400107F RID: 4223
			private ulong iRAgHOXWcYiFFQxPoWURpiCACPEV;

			// Token: 0x04001080 RID: 4224
			private string[] XRCEhxFLVCnsBZgjAziLOJDTexSaA;
		}
	}
}
