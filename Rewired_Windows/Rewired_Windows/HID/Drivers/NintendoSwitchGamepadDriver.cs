using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Rewired.ControllerExtensions;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002CD RID: 717
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal abstract class NintendoSwitchGamepadDriver : HIDDeviceDriver, IDisposable, IHIDControllerExtension, IControllerDriver, IDriver_NintendoSwitchController
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x0000D80C File Offset: 0x0000BA0C
		public int vibrationMotorCount
		{
			get
			{
				return this._vibrationMotorCount;
			}
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0003D7AC File Offset: 0x0003B9AC
		public void GetVibration(int motorIndex, out float amplitudeLow, out float frequencyLow, out float amplitudeHigh, out float frequencyHigh)
		{
			if (motorIndex < 0 || motorIndex >= this._vibrationMotorCount)
			{
				amplitudeLow = 0f;
				frequencyLow = 0f;
				amplitudeHigh = 0f;
				frequencyHigh = 0f;
				return;
			}
			NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm ovoilFAQLWQXuHhFanMvgpwctWQm = this.uwMLtQgyPDjLCetOtMCrpewDVxhM[motorIndex].KbYdIAImdrNaZpgFRqVVjYbiibTn;
			amplitudeLow = ovoilFAQLWQXuHhFanMvgpwctWQm.uxhFPNDgXqSkDdIkinAqsCxygnHe;
			frequencyLow = ovoilFAQLWQXuHhFanMvgpwctWQm.ZfQglNFTczoJtzfyDArNuGnscrZI;
			amplitudeHigh = ovoilFAQLWQXuHhFanMvgpwctWQm.PQJVxwgNHcNQdQFvFbhLiKPsfHsf;
			frequencyHigh = ovoilFAQLWQXuHhFanMvgpwctWQm.hxQHJiOeAGCDNHCgcrhUcKEgoGFMA;
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x0000D814 File Offset: 0x0000BA14
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh)
		{
			this.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, 0f, false);
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0000D829 File Offset: 0x0000BA29
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, 0f, stopOtherMotors);
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x0000D83F File Offset: 0x0000BA3F
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, float duration)
		{
			this.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, duration, false);
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0000D851 File Offset: 0x0000BA51
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, float duration, bool stopOtherMotors)
		{
			if (motorIndex < 0 || motorIndex >= this._vibrationMotorCount)
			{
				return;
			}
			if (stopOtherMotors)
			{
				this.fLDerCZGlnKrDlXcgfhQNJnuVGrA(motorIndex);
			}
			this.uwMLtQgyPDjLCetOtMCrpewDVxhM[motorIndex].axwYOWvrJIKuWrAclhSbZIxoLtoJ(amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, duration);
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0000D881 File Offset: 0x0000BA81
		public void StopVibration(int motorIndex)
		{
			if (motorIndex < 0 || motorIndex >= this._vibrationMotorCount)
			{
				return;
			}
			this.uwMLtQgyPDjLCetOtMCrpewDVxhM[motorIndex].XbZgrinPFLxJpZMzrnmlnzlrmCek();
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0003D818 File Offset: 0x0003BA18
		public void StopVibration()
		{
			for (int i = 0; i < this._vibrationMotorCount; i++)
			{
				this.uwMLtQgyPDjLCetOtMCrpewDVxhM[i].XbZgrinPFLxJpZMzrnmlnzlrmCek();
			}
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0003D844 File Offset: 0x0003BA44
		private void fLDerCZGlnKrDlXcgfhQNJnuVGrA(int A_1)
		{
			for (int i = 0; i < this.uwMLtQgyPDjLCetOtMCrpewDVxhM.Length; i++)
			{
				if (i != A_1)
				{
					this.uwMLtQgyPDjLCetOtMCrpewDVxhM[i].XbZgrinPFLxJpZMzrnmlnzlrmCek();
				}
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0000D89E File Offset: 0x0000BA9E
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.vendorId;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x0000D8AB File Offset: 0x0000BAAB
		ushort IHIDControllerExtension.productId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productId;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		string IHIDControllerExtension.productName
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productName;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x0000D8C5 File Offset: 0x0000BAC5
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.manufacturer;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x0000D8D2 File Offset: 0x0000BAD2
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usagePage;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x0000D8DF File Offset: 0x0000BADF
		ushort IHIDControllerExtension.usage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usage;
			}
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0003D878 File Offset: 0x0003BA78
		protected NintendoSwitchGamepadDriver(HIDDeviceDriver.InitArgs A_1, NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX A_2, int A_3, int A_4, int A_5)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("initArgs");
			}
			this._controllerType = A_2;
			this._buttonCount = A_3;
			this._axisCount = A_4;
			this._vibrationMotorCount = A_5;
			this.iuzhZXVciVCdTYFgjQLFpFFhNilq = A_1.hidDevice;
			this.XUhdQQyVbUkxgURHXODvbNskDGgK = A_1.hidDevice.properties;
			this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ = A_1.connectionType == iregGygLtpZBitDqAAhPTKPmXKsu.Bluetooth;
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp = new NativeBuffer(this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxInputReportLength);
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb = new NativeBuffer(this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength);
			this.ZlAzuLUWiYhfDthAYhqpKTkuHcJDA = new NativeBuffer(32);
			this.WqpDlsxCvZtriRhmnXEBKvJsBqGv = new byte[this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxInputReportLength];
			this.PzQyKHWVvGKctSSrCbGthPqZDLtA = new NativeBuffer(this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength);
			this.TRiaDRfFfjQnvolmqecrOEnulnFsA = new NativeBuffer(49);
			if (this.XUhdQQyVbUkxgURHXODvbNskDGgK.maxOutputReportLength < 2)
			{
				throw new ArgumentException("Output report buffer is too small.");
			}
			this.nyanlHpXCMYyVICbSYEGOwBJyjOA = new YiAVkYfVaWwdVWmgPHVsvhMHnzrB(this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Pointer, this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Length, this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Length);
			this.IAZvudsHaiwANurLntZLyMppCVhC = !this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ && UnityTools.effectivePlatform == Platform.Windows;
			ReInput.ApplicationPauseChangedEvent += new Action<bool>(this.eaHyULMeaffDXOTVqnhqnuxrTGrG);
			this.buttons = new nLOPZBhaSIJrpeFrhJLpgMohlJfT[A_3];
			for (int i = 0; i < A_3; i++)
			{
				this.buttons[i] = new nLOPZBhaSIJrpeFrhJLpgMohlJfT(33, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 9,
					usage = (ushort)i
				});
			}
			this.AHDYgbOpTDUvMmNaZVlwCgHeaont = new NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF[this._axisCount];
			this.vibrationMotors = new OnisXuOTGALBUYOBwJPGlZiUYLki[A_5];
			for (int j = 0; j < this.vibrationMotors.Length; j++)
			{
				this.vibrationMotors[j] = new OnisXuOTGALBUYOBwJPGlZiUYLki(0, 255);
			}
			this.uwMLtQgyPDjLCetOtMCrpewDVxhM = new NintendoSwitchGamepadDriver.CGwCJbLwmKkaBHZUuqnKTXlAeDeV[A_5];
			for (int k = 0; k < this.uwMLtQgyPDjLCetOtMCrpewDVxhM.Length; k++)
			{
				this.uwMLtQgyPDjLCetOtMCrpewDVxhM[k] = new NintendoSwitchGamepadDriver.CGwCJbLwmKkaBHZUuqnKTXlAeDeV(this.vibrationMotors[k]);
			}
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0003DA7C File Offset: 0x0003BC7C
		protected void Initialize()
		{
			this.EuXbrMpTNnExlhLQxfnJEBdGeKvnc = false;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Clear();
			if (!this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ)
			{
				NativeBuffer nativeBuffer = this.eZzbmajcLAtAnwXkPOduLbglPAHFb;
				nativeBuffer[0] = 128;
				nativeBuffer[1] = 1;
				if (!this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous))
				{
					Logger.LogError("Failed to write output report to device: USB connection status.", true);
					throw new Exception();
				}
				nativeBuffer[0] = 128;
				nativeBuffer[1] = 2;
				if (!this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous))
				{
					Logger.LogError("Failed to write output report to device: USB handshake 1.", true);
					throw new Exception();
				}
				nativeBuffer[0] = 128;
				nativeBuffer[1] = 3;
				if (!this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous))
				{
					Logger.LogError("Failed to write output report to device: USB set baudrate.", true);
					throw new Exception();
				}
				nativeBuffer[0] = 128;
				nativeBuffer[1] = 2;
				if (!this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous))
				{
					Logger.LogError("Failed to write output report to device: USB handshake 2.", true);
					throw new Exception();
				}
				nativeBuffer[0] = 128;
				nativeBuffer[1] = 4;
				if (!this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous))
				{
					Logger.LogError("Failed to write output report to device: USB prevent hid timeout.", true);
					throw new Exception();
				}
			}
			if (!this.LnfVwOIRipKUxohnOCmAvLnMGecb(new NintendoSwitchGamepadDriver.hyRcnNszCILGiyTTOrENaBNxzRpM(72, new byte[] { 1 }, 1), this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
			{
				throw new Exception();
			}
			if (!this.LnfVwOIRipKUxohnOCmAvLnMGecb(new NintendoSwitchGamepadDriver.hyRcnNszCILGiyTTOrENaBNxzRpM(3, new byte[] { 48 }, 1), this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
			{
				throw new Exception();
			}
			this.ynrPPjlXmULJaIxViosPpumRtffY();
			if (!this.yRUHnJoacOdPwEKjnMcGgFeMBjrkA())
			{
				throw new Exception();
			}
			if (this.IAZvudsHaiwANurLntZLyMppCVhC)
			{
				this.zhGcDmrpIsMeaYieXAOnDcjiUmBv = ReInput.realTime;
			}
			this.EuXbrMpTNnExlhLQxfnJEBdGeKvnc = true;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0003DC0C File Offset: 0x0003BE0C
		public override void Update(UpdateLoopType updateLoop)
		{
			double realTime = ReInput.realTime;
			if (this.IAZvudsHaiwANurLntZLyMppCVhC && realTime >= this.zhGcDmrpIsMeaYieXAOnDcjiUmBv + 1.0)
			{
				try
				{
					this.Initialize();
				}
				catch
				{
					Logger.LogWarning("Error re-initializing Nintendo Switch Pro Controller. Will retry.");
					this.zhGcDmrpIsMeaYieXAOnDcjiUmBv = realTime;
				}
			}
			for (int i = 0; i < this.uwMLtQgyPDjLCetOtMCrpewDVxhM.Length; i++)
			{
				this.uwMLtQgyPDjLCetOtMCrpewDVxhM[i].LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(realTime);
			}
			if (realTime >= this.JTadImjAfIMSeXxNUbcACYfdkVFvB + 0.01515151560306549)
			{
				this.JTadImjAfIMSeXxNUbcACYfdkVFvB = realTime;
				this.JrLVaaqDiBAutDDDisZjHanfzsEIA(this.eZzbmajcLAtAnwXkPOduLbglPAHFb);
				this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Asynchronous);
			}
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0003DCB8 File Offset: 0x0003BEB8
		public override bool ParseInputReport(IntPtr inputReportPtr, int inputReportLength, double timestamp)
		{
			if (!this.EuXbrMpTNnExlhLQxfnJEBdGeKvnc)
			{
				return false;
			}
			if (inputReportPtr == IntPtr.Zero)
			{
				return false;
			}
			if (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Length < 49)
			{
				return false;
			}
			if (Marshal.ReadByte(inputReportPtr, 0) != 33)
			{
				return false;
			}
			if (this.IAZvudsHaiwANurLntZLyMppCVhC)
			{
				this.zhGcDmrpIsMeaYieXAOnDcjiUmBv = ReInput.realTime;
			}
			int num = Math.Min(inputReportLength, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Length);
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Write(inputReportPtr, inputReportLength, num, 0, 0);
			this.UpdateButtons(this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			naSilbgWWWNxaYcuzKEMBztgnQAf[] axes = this.axes;
			this.UpdateElements(axes, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			return true;
		}

		// Token: 0x06001533 RID: 5427
		protected abstract void UpdateButtons(NativeBuffer inputReport, double timestamp);

		// Token: 0x06001534 RID: 5428
		protected abstract void UpdateElements(naSilbgWWWNxaYcuzKEMBztgnQAf[] elements, NativeBuffer inputReport, double timestamp);

		// Token: 0x06001535 RID: 5429 RVA: 0x0003DD54 File Offset: 0x0003BF54
		private bool LnfVwOIRipKUxohnOCmAvLnMGecb(NintendoSwitchGamepadDriver.hyRcnNszCILGiyTTOrENaBNxzRpM A_1, byte[] A_2)
		{
			bool flag;
			try
			{
				if (A_1.rHSroKgZXYclWmVyRsRFKeNwCapH.Length + 11 > this.PzQyKHWVvGKctSSrCbGthPqZDLtA.Length)
				{
					flag = false;
				}
				else
				{
					this.JrLVaaqDiBAutDDDisZjHanfzsEIA(this.PzQyKHWVvGKctSSrCbGthPqZDLtA);
					this.PzQyKHWVvGKctSSrCbGthPqZDLtA[10] = A_1.OVIcDFIXGIDsXCozjyEvsXCGSVKCB;
					this.PzQyKHWVvGKctSSrCbGthPqZDLtA.TryWriteBytes(A_1.rHSroKgZXYclWmVyRsRFKeNwCapH, A_1.mRrqsmeXZinsMXiLsgQQtbhoIDYIA, 11, 0);
					int num = 2;
					bool flag2 = false;
					int num2 = 0;
					while (this.iuzhZXVciVCdTYFgjQLFpFFhNilq.ReadSync(this.TRiaDRfFfjQnvolmqecrOEnulnFsA, this.TRiaDRfFfjQnvolmqecrOEnulnFsA.Length, 1))
					{
					}
					for (int i = 0; i < num; i++)
					{
						Array.Clear(A_2, 0, A_2.Length);
						this.TRiaDRfFfjQnvolmqecrOEnulnFsA.Clear();
						this.TFmjsjJZFgBnkSSNyqmpDCjIbgNoc(this.PzQyKHWVvGKctSSrCbGthPqZDLtA, A_1.OVIcDFIXGIDsXCozjyEvsXCGSVKCB);
						double realTime = ReInput.realTime;
						if (i == 0)
						{
							double realTime2 = ReInput.realTime;
						}
						int num3 = 0;
						while (ReInput.realTime < realTime + 0.5)
						{
							if (this.iuzhZXVciVCdTYFgjQLFpFFhNilq.ReadSync(this.TRiaDRfFfjQnvolmqecrOEnulnFsA, this.TRiaDRfFfjQnvolmqecrOEnulnFsA.Length, 200) && this.TRiaDRfFfjQnvolmqecrOEnulnFsA[0] == 33)
							{
								if (this.TRiaDRfFfjQnvolmqecrOEnulnFsA[14] == A_1.OVIcDFIXGIDsXCozjyEvsXCGSVKCB)
								{
									flag2 = true;
									double realTime3 = ReInput.realTime;
									break;
								}
								num3++;
								num2++;
							}
						}
						if (flag2)
						{
							break;
						}
					}
					if (flag2)
					{
						this.TRiaDRfFfjQnvolmqecrOEnulnFsA.Read(A_2, this.TRiaDRfFfjQnvolmqecrOEnulnFsA.Length, 0, 0);
					}
					flag = flag2;
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0000D8EC File Offset: 0x0000BAEC
		private bool TFmjsjJZFgBnkSSNyqmpDCjIbgNoc(NativeBuffer A_1, byte A_2)
		{
			return this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteSync(new YiAVkYfVaWwdVWmgPHVsvhMHnzrB(A_1, A_1.Length, A_1.Length), 1000);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0003DF00 File Offset: 0x0003C100
		private void iBUUGEoFzhVNgbAQrknTLXtymSDn(byte A_1)
		{
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Clear();
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 128;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = 146;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[2] = 0;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[3] = 49;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[8] = A_1;
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0000D91A File Offset: 0x0000BB1A
		private void xBKekioRfDMTlEBXkhPRxXnWYxzk(byte A_1, NativeBuffer A_2, int A_3, bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_4)
		{
			this.iBUUGEoFzhVNgbAQrknTLXtymSDn(A_1);
			if (A_3 > 0)
			{
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Write(A_2, A_3, 9, 0, 0);
			}
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0000D93D File Offset: 0x0000BB3D
		private void JrLVaaqDiBAutDDDisZjHanfzsEIA(NativeBuffer A_1)
		{
			A_1.Clear();
			A_1[0] = 1;
			A_1[1] = this.RxwsjKpapymSjxjCkWBKSnPLuYSm();
			this.WngIAjiTZhhVGzmagQjwYlBzGSJfA(A_1, 2);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0003DF64 File Offset: 0x0003C164
		private void WngIAjiTZhhVGzmagQjwYlBzGSJfA(NativeBuffer A_1, int A_2)
		{
			if (this._controllerType == NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConRight)
			{
				A_2 += 4;
			}
			for (int i = 0; i < this.uwMLtQgyPDjLCetOtMCrpewDVxhM.Length; i++)
			{
				NintendoSwitchGamepadDriver.EwKjyYRFVaSwmBnfTaxuHsrbSCVx(A_1, A_2, this.uwMLtQgyPDjLCetOtMCrpewDVxhM[i].KbYdIAImdrNaZpgFRqVVjYbiibTn);
				A_2 += 4;
			}
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0003DFAC File Offset: 0x0003C1AC
		private static void EwKjyYRFVaSwmBnfTaxuHsrbSCVx(NativeBuffer A_0, int A_1, NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm A_2)
		{
			if (A_2.uxhFPNDgXqSkDdIkinAqsCxygnHe == 0f && A_2.PQJVxwgNHcNQdQFvFbhLiKPsfHsf == 0f)
			{
				A_0[A_1] = 0;
				A_0[1 + A_1] = 1;
				A_0[2 + A_1] = 64;
				A_0[3 + A_1] = 64;
				return;
			}
			ushort num = (ushort)((Math.Round(32.0 * Math.Log((double)(A_2.hxQHJiOeAGCDNHCgcrhUcKEgoGFMA * 0.1f), 2.0)) - 96.0) * 4.0);
			byte b = (byte)(Math.Round(32.0 * Math.Log((double)(A_2.ZfQglNFTczoJtzfyDArNuGnscrZI * 0.1f), 2.0)) - 64.0);
			byte b2 = NintendoSwitchGamepadDriver.QiVnfDNCmKHSHPqIRqTXcMNxchzp(A_2.PQJVxwgNHcNQdQFvFbhLiKPsfHsf);
			ushort num2 = (ushort)(Math.Round((double)NintendoSwitchGamepadDriver.QiVnfDNCmKHSHPqIRqTXcMNxchzp(A_2.uxhFPNDgXqSkDdIkinAqsCxygnHe)) * 0.5);
			byte b3 = (byte)(num2 % 2);
			if (b3 > 0)
			{
				num2 -= 1;
			}
			num2 = (ushort)(num2 >> 1);
			num2 += 64;
			if (b3 > 0)
			{
				num2 |= 32768;
			}
			b2 -= b2 % 2;
			A_0[A_1] = (byte)(num & 255);
			A_0[1 + A_1] = (byte)(((num >> 8) & 255) + (int)b2);
			A_0[2 + A_1] = (byte)(((num2 >> 8) & 255) + (int)b);
			A_0[3 + A_1] = (byte)(num2 & 255);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0003E110 File Offset: 0x0003C310
		private static byte QiVnfDNCmKHSHPqIRqTXcMNxchzp(float A_0)
		{
			byte b;
			if (A_0 < 0.01f)
			{
				b = 0;
			}
			else if ((double)A_0 < 0.117)
			{
				b = (byte)((Math.Log((double)(A_0 * 1000f), 2.0) * 32.0 - 96.0) / (5.0 - Math.Pow((double)A_0, 2.0)) - 1.0);
			}
			else if ((double)A_0 < 0.23)
			{
				b = (byte)(Math.Log((double)(A_0 * 1000f), 2.0) * 32.0 - 96.0 - 92.0);
			}
			else
			{
				b = (byte)((Math.Log((double)(A_0 * 1000f), 2.0) * 32.0 - 96.0) * 2.0 - 246.0);
			}
			return b;
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0003E218 File Offset: 0x0003C418
		private void OOjNDtLmUWMsdaDmNfowBlJbGeuiA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			NativeBuffer zlAzuLUWiYhfDthAYhqpKTkuHcJDA = this.ZlAzuLUWiYhfDthAYhqpKTkuHcJDA;
			zlAzuLUWiYhfDthAYhqpKTkuHcJDA[0] = this.RxwsjKpapymSjxjCkWBKSnPLuYSm();
			this.WngIAjiTZhhVGzmagQjwYlBzGSJfA(zlAzuLUWiYhfDthAYhqpKTkuHcJDA, 1);
			this.xBKekioRfDMTlEBXkhPRxXnWYxzk(16, zlAzuLUWiYhfDthAYhqpKTkuHcJDA, 9, A_1);
			this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(A_1);
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0003E258 File Offset: 0x0003C458
		private bool ynrPPjlXmULJaIxViosPpumRtffY()
		{
			byte[] array = new byte[25];
			ArrayTools.Fill<byte>(array, byte.MaxValue);
			array[0] = 24;
			array[1] = 1;
			return this.LnfVwOIRipKUxohnOCmAvLnMGecb(new NintendoSwitchGamepadDriver.hyRcnNszCILGiyTTOrENaBNxzRpM(56, array, 25), this.WqpDlsxCvZtriRhmnXEBKvJsBqGv);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x0003E298 File Offset: 0x0003C498
		private bool FnkmDhuVHdenkohrBfKJOooQpfAF(bool A_1)
		{
			byte[] array = new byte[25];
			ArrayTools.Fill<byte>(array, byte.MaxValue);
			if (A_1)
			{
				array[0] = 31;
				array[1] = 240;
			}
			else
			{
				array[0] = 16;
				array[1] = 1;
			}
			return this.LnfVwOIRipKUxohnOCmAvLnMGecb(new NintendoSwitchGamepadDriver.hyRcnNszCILGiyTTOrENaBNxzRpM(56, array, 25), this.WqpDlsxCvZtriRhmnXEBKvJsBqGv);
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0003E2EC File Offset: 0x0003C4EC
		private bool sgYCnbdlodFgHPYbGOIRZhitcuDZ(byte A_1, byte A_2, byte A_3, byte[] A_4)
		{
			byte[] array = new byte[]
			{
				A_2,
				A_1,
				default(byte),
				default(byte),
				A_3
			};
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				if (this.LnfVwOIRipKUxohnOCmAvLnMGecb(new NintendoSwitchGamepadDriver.hyRcnNszCILGiyTTOrENaBNxzRpM(16, array, array.Length), A_4) && A_4[15] == A_2 && A_4[16] == A_1)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
			Array.Copy(A_4, 20, A_4, 0, (int)A_3);
			ArrayTools.Fill<byte>(A_4, 0, (int)A_3, A_4.Length - (int)A_3);
			return true;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0000D962 File Offset: 0x0000BB62
		private bool XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			if (A_1 == bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous)
			{
				return this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteSync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 0);
			}
			if (A_1 == bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Asynchronous)
			{
				this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteAsync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 1000);
				return true;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0000D99B File Offset: 0x0000BB9B
		private byte RxwsjKpapymSjxjCkWBKSnPLuYSm()
		{
			if (this.CZsGwUtHYdbunGsjtSgFAjDAKpQxA == 15)
			{
				this.CZsGwUtHYdbunGsjtSgFAjDAKpQxA = 0;
			}
			else
			{
				this.CZsGwUtHYdbunGsjtSgFAjDAKpQxA += 1;
			}
			return this.CZsGwUtHYdbunGsjtSgFAjDAKpQxA;
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0003E368 File Offset: 0x0003C568
		private bool yRUHnJoacOdPwEKjnMcGgFeMBjrkA()
		{
			bool flag = this._controllerType == NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConLeft || this._controllerType == NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.ProController;
			Array.Clear(this.AHDYgbOpTDUvMmNaZVlwCgHeaont, 0, this.AHDYgbOpTDUvMmNaZVlwCgHeaont.Length);
			bool flag2 = false;
			if (this.sgYCnbdlodFgHPYbGOIRZhitcuDZ(128, flag ? 18 : 29, 9, this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
			{
				for (int i = 0; i < 9; i++)
				{
					if (this.WqpDlsxCvZtriRhmnXEBKvJsBqGv[i] != 255)
					{
						flag2 = true;
					}
				}
			}
			if (!flag2 && this.sgYCnbdlodFgHPYbGOIRZhitcuDZ(96, flag ? 61 : 70, 9, this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
			{
				flag2 = true;
			}
			bool flag3;
			if (flag2)
			{
				NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF zKScHNxgdcKUoqnJAsReHQTvKRuF = new NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF();
				NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF zKScHNxgdcKUoqnJAsReHQTvKRuF2 = new NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF();
				NintendoSwitchGamepadDriver.ZuXlRVBqtlDoYoPAoFkJHTLnFmPDb(this.WqpDlsxCvZtriRhmnXEBKvJsBqGv, zKScHNxgdcKUoqnJAsReHQTvKRuF, zKScHNxgdcKUoqnJAsReHQTvKRuF2, flag);
				this.AHDYgbOpTDUvMmNaZVlwCgHeaont[0] = zKScHNxgdcKUoqnJAsReHQTvKRuF;
				this.AHDYgbOpTDUvMmNaZVlwCgHeaont[1] = zKScHNxgdcKUoqnJAsReHQTvKRuF2;
				flag3 = true;
				if (this.sgYCnbdlodFgHPYbGOIRZhitcuDZ(96, flag ? 134 : 152, 16, this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
				{
					NintendoSwitchGamepadDriver.IHZMVErxQfnLAyGTCmRcIqFtVbKO(this.WqpDlsxCvZtriRhmnXEBKvJsBqGv, zKScHNxgdcKUoqnJAsReHQTvKRuF, zKScHNxgdcKUoqnJAsReHQTvKRuF2);
				}
			}
			else
			{
				flag3 = false;
			}
			if (this._controllerType == NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.ProController)
			{
				bool flag4 = false;
				if (this.sgYCnbdlodFgHPYbGOIRZhitcuDZ(128, (!flag) ? 18 : 29, 9, this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
				{
					for (int j = 0; j < 9; j++)
					{
						if (this.WqpDlsxCvZtriRhmnXEBKvJsBqGv[j] != 255)
						{
							flag4 = true;
						}
					}
				}
				if (!flag4 && this.sgYCnbdlodFgHPYbGOIRZhitcuDZ(96, (!flag) ? 61 : 70, 9, this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
				{
					flag4 = true;
				}
				if (flag4)
				{
					NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF zKScHNxgdcKUoqnJAsReHQTvKRuF3 = new NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF();
					NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF zKScHNxgdcKUoqnJAsReHQTvKRuF4 = new NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF();
					NintendoSwitchGamepadDriver.ZuXlRVBqtlDoYoPAoFkJHTLnFmPDb(this.WqpDlsxCvZtriRhmnXEBKvJsBqGv, zKScHNxgdcKUoqnJAsReHQTvKRuF3, zKScHNxgdcKUoqnJAsReHQTvKRuF4, !flag);
					this.AHDYgbOpTDUvMmNaZVlwCgHeaont[2] = zKScHNxgdcKUoqnJAsReHQTvKRuF3;
					this.AHDYgbOpTDUvMmNaZVlwCgHeaont[3] = zKScHNxgdcKUoqnJAsReHQTvKRuF4;
					flag3 = true;
					if (this.sgYCnbdlodFgHPYbGOIRZhitcuDZ(96, (!flag) ? 134 : 152, 16, this.WqpDlsxCvZtriRhmnXEBKvJsBqGv))
					{
						NintendoSwitchGamepadDriver.IHZMVErxQfnLAyGTCmRcIqFtVbKO(this.WqpDlsxCvZtriRhmnXEBKvJsBqGv, zKScHNxgdcKUoqnJAsReHQTvKRuF3, zKScHNxgdcKUoqnJAsReHQTvKRuF4);
					}
				}
				else
				{
					flag3 = false;
				}
			}
			return flag3;
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0003E554 File Offset: 0x0003C754
		private static void ZuXlRVBqtlDoYoPAoFkJHTLnFmPDb(byte[] A_0, NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF A_1, NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF A_2, bool A_3)
		{
			ushort num = (ushort)((((int)A_0[1] << 8) & 3840) | (int)A_0[0]);
			ushort num2 = (ushort)(((int)A_0[2] << 4) | (A_0[1] >> 4));
			ushort num3 = (ushort)((((int)A_0[4] << 8) & 3840) | (int)A_0[3]);
			ushort num4 = (ushort)(((int)A_0[5] << 4) | (A_0[4] >> 4));
			ushort num5 = (ushort)((((int)A_0[7] << 8) & 3840) | (int)A_0[6]);
			ushort num6 = (ushort)(((int)A_0[8] << 4) | (A_0[7] >> 4));
			if (A_3)
			{
				A_1.opAUTOcIKqHxOKRmUyPMWBdIzFXB = num;
				A_2.opAUTOcIKqHxOKRmUyPMWBdIzFXB = num2;
				A_1.zXbQWMAtgsphPozGqSAGlPtYGovY = num3;
				A_2.zXbQWMAtgsphPozGqSAGlPtYGovY = num4;
				A_1.VgvltHZULlHIVPuxarAHrlOYRiQw = num5;
				A_2.VgvltHZULlHIVPuxarAHrlOYRiQw = num6;
				return;
			}
			A_1.zXbQWMAtgsphPozGqSAGlPtYGovY = num;
			A_2.zXbQWMAtgsphPozGqSAGlPtYGovY = num2;
			A_1.VgvltHZULlHIVPuxarAHrlOYRiQw = num3;
			A_2.VgvltHZULlHIVPuxarAHrlOYRiQw = num4;
			A_1.opAUTOcIKqHxOKRmUyPMWBdIzFXB = num5;
			A_2.opAUTOcIKqHxOKRmUyPMWBdIzFXB = num6;
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0000D9C5 File Offset: 0x0000BBC5
		private static void IHZMVErxQfnLAyGTCmRcIqFtVbKO(byte[] A_0, NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF A_1, NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF A_2)
		{
			A_1.SPRjNerUEwvsZckkYFtehNqYuGic = (ushort)((((int)A_0[4] << 8) & 3840) | (int)A_0[3]);
			A_2.SPRjNerUEwvsZckkYFtehNqYuGic = A_1.SPRjNerUEwvsZckkYFtehNqYuGic;
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x0003E61C File Offset: 0x0003C81C
		protected bool GetCalibratedStickValue(ushort valueX, ushort valueY, NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF calX, NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF calY, out ushort calibratedX, out ushort calibratedY)
		{
			calibratedX = 32767;
			calibratedY = 32767;
			if (calX == null || calY == null)
			{
				return false;
			}
			ushort sprjNerUEwvsZckkYFtehNqYuGic = calX.SPRjNerUEwvsZckkYFtehNqYuGic;
			float num = (float)(valueX - calX.zXbQWMAtgsphPozGqSAGlPtYGovY);
			float num2 = (float)(valueY - calY.zXbQWMAtgsphPozGqSAGlPtYGovY);
			if (Math.Abs(num * num + num2 * num2) < (float)(sprjNerUEwvsZckkYFtehNqYuGic * sprjNerUEwvsZckkYFtehNqYuGic))
			{
				return false;
			}
			calibratedX = (ushort)MathTools.ValueInNewRange(MathTools.Clamp(num / (float)((num > 0f) ? calX.opAUTOcIKqHxOKRmUyPMWBdIzFXB : calX.VgvltHZULlHIVPuxarAHrlOYRiQw), -0.95f, 0.95f), -0.95f, 0.95f, 0f, 65535f);
			calibratedY = (ushort)MathTools.ValueInNewRange(MathTools.Clamp(num2 / (float)((num2 > 0f) ? calY.opAUTOcIKqHxOKRmUyPMWBdIzFXB : calY.VgvltHZULlHIVPuxarAHrlOYRiQw), -0.95f, 0.95f), -0.95f, 0.95f, 0f, 65535f);
			return true;
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x0000D9E9 File Offset: 0x0000BBE9
		protected NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF GetAxisCalibration(int index)
		{
			return this.AHDYgbOpTDUvMmNaZVlwCgHeaont[index];
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x0000D9F3 File Offset: 0x0000BBF3
		private void eaHyULMeaffDXOTVqnhqnuxrTGrG(bool A_1)
		{
			if (this.IAZvudsHaiwANurLntZLyMppCVhC && !A_1)
			{
				this.zhGcDmrpIsMeaYieXAOnDcjiUmBv = ReInput.realTime;
			}
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0003B5B0 File Offset: 0x000397B0
		~NintendoSwitchGamepadDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0003E700 File Offset: 0x0003C900
		protected override void Dispose(bool disposing)
		{
			if (base.disposed)
			{
				return;
			}
			if (disposing)
			{
				ReInput.ApplicationPauseChangedEvent -= new Action<bool>(this.eaHyULMeaffDXOTVqnhqnuxrTGrG);
				if (!this.JxoscOuSZBRZwaBrMCwPpZzAFRJQ && this.eZzbmajcLAtAnwXkPOduLbglPAHFb != null)
				{
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Clear();
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 128;
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = 5;
					try
					{
						this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteSync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 0);
					}
					catch
					{
					}
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Clear();
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb[0] = 128;
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = 6;
					try
					{
						this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteSync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 0);
					}
					catch
					{
					}
				}
				if (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp != null)
				{
					this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Dispose();
				}
				if (this.eZzbmajcLAtAnwXkPOduLbglPAHFb != null)
				{
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Dispose();
				}
				if (this.PzQyKHWVvGKctSSrCbGthPqZDLtA != null)
				{
					this.PzQyKHWVvGKctSSrCbGthPqZDLtA.Dispose();
				}
				if (this.TRiaDRfFfjQnvolmqecrOEnulnFsA != null)
				{
					this.TRiaDRfFfjQnvolmqecrOEnulnFsA.Dispose();
				}
				if (this.ZlAzuLUWiYhfDthAYhqpKTkuHcJDA == null)
				{
					this.ZlAzuLUWiYhfDthAYhqpKTkuHcJDA.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0000DA0B File Offset: 0x0000BC0B
		private static void qyHdNczJpkEjgDpmhelXthCZiJpe(NativeBuffer A_0, int A_1)
		{
			A_0.TryWriteBytes(NintendoSwitchGamepadDriver.FSZwslQCmuuYRsiyOMgXdBRDJsZp, NintendoSwitchGamepadDriver.FSZwslQCmuuYRsiyOMgXdBRDJsZp.Length, A_1, 0);
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0000DA22 File Offset: 0x0000BC22
		private static void qyHdNczJpkEjgDpmhelXthCZiJpe(byte[] A_0, int A_1)
		{
			Array.Copy(NintendoSwitchGamepadDriver.FSZwslQCmuuYRsiyOMgXdBRDJsZp, 0, A_0, A_1, NintendoSwitchGamepadDriver.FSZwslQCmuuYRsiyOMgXdBRDJsZp.Length);
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0000DA38 File Offset: 0x0000BC38
		[Conditional("DEBUG_THIS")]
		protected static void DLog(object msg)
		{
			if (msg == null)
			{
				return;
			}
			Logger.Log("SwitchGamepadDriverBase: " + ((msg != null) ? msg.ToString() : null));
		}

		// Token: 0x04002FBC RID: 12220
		protected const byte INPUT_REPORT_ID = 33;

		// Token: 0x04002FBD RID: 12221
		protected const byte OUTPUT_REPORT_COMMAND_GET_INPUT = 31;

		// Token: 0x04002FBE RID: 12222
		protected const byte OUTPUT_RUMBLE_AND_SUBCMD = 1;

		// Token: 0x04002FBF RID: 12223
		protected const byte OUTPUT_FW_UPDATE_PKT = 3;

		// Token: 0x04002FC0 RID: 12224
		protected const byte OUTPUT_RUMBLE_ONLY = 16;

		// Token: 0x04002FC1 RID: 12225
		protected const byte OUTPUT_MCU_DATA = 17;

		// Token: 0x04002FC2 RID: 12226
		protected const byte OUTPUT_USB_CMD = 128;

		// Token: 0x04002FC3 RID: 12227
		protected const byte SUBCMD_STATE = 0;

		// Token: 0x04002FC4 RID: 12228
		protected const byte SUBCMD_MANUAL_BT_PAIRING = 1;

		// Token: 0x04002FC5 RID: 12229
		protected const byte SUBCMD_REQ_DEV_INFO = 2;

		// Token: 0x04002FC6 RID: 12230
		protected const byte SUBCMD_SET_REPORT_MODE = 3;

		// Token: 0x04002FC7 RID: 12231
		protected const byte SUBCMD_TRIGGERS_ELAPSED = 4;

		// Token: 0x04002FC8 RID: 12232
		protected const byte SUBCMD_GET_PAGE_LIST_STATE = 5;

		// Token: 0x04002FC9 RID: 12233
		protected const byte SUBCMD_SET_HCI_STATE = 6;

		// Token: 0x04002FCA RID: 12234
		protected const byte SUBCMD_RESET_PAIRING_INFO = 7;

		// Token: 0x04002FCB RID: 12235
		protected const byte SUBCMD_LOW_POWER_MODE = 8;

		// Token: 0x04002FCC RID: 12236
		protected const byte SUBCMD_SPI_FLASH_READ = 16;

		// Token: 0x04002FCD RID: 12237
		protected const byte SUBCMD_SPI_FLASH_WRITE = 17;

		// Token: 0x04002FCE RID: 12238
		protected const byte SUBCMD_RESET_MCU = 32;

		// Token: 0x04002FCF RID: 12239
		protected const byte SUBCMD_SET_MCU_CONFIG = 33;

		// Token: 0x04002FD0 RID: 12240
		protected const byte SUBCMD_SET_MCU_STATE = 34;

		// Token: 0x04002FD1 RID: 12241
		protected const byte SUBCMD_SET_PLAYER_LIGHTS = 48;

		// Token: 0x04002FD2 RID: 12242
		protected const byte SUBCMD_GET_PLAYER_LIGHTS = 49;

		// Token: 0x04002FD3 RID: 12243
		protected const byte SUBCMD_SET_HOME_LIGHT = 56;

		// Token: 0x04002FD4 RID: 12244
		protected const byte SUBCMD_ENABLE_IMU = 64;

		// Token: 0x04002FD5 RID: 12245
		protected const byte SUBCMD_SET_IMU_SENSITIVITY = 65;

		// Token: 0x04002FD6 RID: 12246
		protected const byte SUBCMD_WRITE_IMU_REG = 66;

		// Token: 0x04002FD7 RID: 12247
		protected const byte SUBCMD_READ_IMU_REG = 67;

		// Token: 0x04002FD8 RID: 12248
		protected const byte SUBCMD_ENABLE_VIBRATION = 72;

		// Token: 0x04002FD9 RID: 12249
		protected const byte SUBCMD_GET_REGULATED_VOLTAGE = 80;

		// Token: 0x04002FDA RID: 12250
		protected const byte INPUT_BUTTON_EVENT = 63;

		// Token: 0x04002FDB RID: 12251
		protected const byte INPUT_SUBCMD_REPLY = 33;

		// Token: 0x04002FDC RID: 12252
		protected const byte INPUT_IMU_DATA = 48;

		// Token: 0x04002FDD RID: 12253
		protected const byte INPUT_MCU_DATA = 49;

		// Token: 0x04002FDE RID: 12254
		protected const byte INPUT_USB_RESPONSE = 129;

		// Token: 0x04002FDF RID: 12255
		protected const byte FEATURE_LAST_SUBCMD = 2;

		// Token: 0x04002FE0 RID: 12256
		protected const byte FEATURE_OTA_FW_UPGRADE = 112;

		// Token: 0x04002FE1 RID: 12257
		protected const byte FEATURE_SETUP_MEM_READ = 113;

		// Token: 0x04002FE2 RID: 12258
		protected const byte FEATURE_MEM_READ = 114;

		// Token: 0x04002FE3 RID: 12259
		protected const byte FEATURE_ERASE_MEM_SECTOR = 115;

		// Token: 0x04002FE4 RID: 12260
		protected const byte FEATURE_MEM_WRITE = 116;

		// Token: 0x04002FE5 RID: 12261
		protected const byte FEATURE_LAUNCH = 117;

		// Token: 0x04002FE6 RID: 12262
		protected const byte USB_CMD_CONN_STATUS = 1;

		// Token: 0x04002FE7 RID: 12263
		protected const byte USB_CMD_HANDSHAKE = 2;

		// Token: 0x04002FE8 RID: 12264
		protected const byte USB_CMD_BAUDRATE_3M = 3;

		// Token: 0x04002FE9 RID: 12265
		protected const byte USB_CMD_NO_TIMEOUT = 4;

		// Token: 0x04002FEA RID: 12266
		protected const byte USB_CMD_EN_TIMEOUT = 5;

		// Token: 0x04002FEB RID: 12267
		protected const byte USB_RESET = 6;

		// Token: 0x04002FEC RID: 12268
		protected const byte USB_PRE_HANDSHAKE = 145;

		// Token: 0x04002FED RID: 12269
		protected const byte USB_SEND_UART = 146;

		// Token: 0x04002FEE RID: 12270
		protected const ushort CAL_DATA_START = 24637;

		// Token: 0x04002FEF RID: 12271
		protected const ushort CAL_DATA_END = 24654;

		// Token: 0x04002FF0 RID: 12272
		protected const ushort CAL_DATA_SIZE = 18;

		// Token: 0x04002FF1 RID: 12273
		protected const int MIN_INPUT_REPORT_SIZE = 49;

		// Token: 0x04002FF2 RID: 12274
		protected const int SUBCOMMAND_INPUT_REPORT_SIZE = 49;

		// Token: 0x04002FF3 RID: 12275
		protected const float VIBRATION_FREQUENCY_LOW_MIN = 40.875885f;

		// Token: 0x04002FF4 RID: 12276
		protected const float VIBRATION_FREQUENCY_LOW_MAX = 626.28613f;

		// Token: 0x04002FF5 RID: 12277
		protected const float VIBRATION_FREQUENCY_HIGH_MIN = 81.75177f;

		// Token: 0x04002FF6 RID: 12278
		protected const float VIBRATION_FREQUENCY_HIGH_MAX = 1252.5723f;

		// Token: 0x04002FF7 RID: 12279
		protected const float NOINPUTREPORT_REINIT_HACK_TIMEOUT_SEC = 1f;

		// Token: 0x04002FF8 RID: 12280
		protected const int DEVICE_POLL_RATE_HZ = 66;

		// Token: 0x04002FF9 RID: 12281
		protected const int HID_AXIS_MIN_VALUE = 0;

		// Token: 0x04002FFA RID: 12282
		protected const int HID_AXIS_MAX_VALUE = 65535;

		// Token: 0x04002FFB RID: 12283
		protected const int HID_AXIS_ZERO_VALUE = 32767;

		// Token: 0x04002FFC RID: 12284
		protected const int HID_AXIS_BITS = 16;

		// Token: 0x04002FFD RID: 12285
		protected const int HID_AXIS_BYTES = 2;

		// Token: 0x04002FFE RID: 12286
		protected readonly NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX _controllerType;

		// Token: 0x04002FFF RID: 12287
		protected readonly int _buttonCount;

		// Token: 0x04003000 RID: 12288
		protected readonly int _axisCount;

		// Token: 0x04003001 RID: 12289
		protected readonly int _vibrationMotorCount;

		// Token: 0x04003002 RID: 12290
		private readonly HIDDeviceDriver.IHIDDevice iuzhZXVciVCdTYFgjQLFpFFhNilq;

		// Token: 0x04003003 RID: 12291
		private readonly HIDDeviceDriver.HIDProperties XUhdQQyVbUkxgURHXODvbNskDGgK;

		// Token: 0x04003004 RID: 12292
		private readonly bool JxoscOuSZBRZwaBrMCwPpZzAFRJQ;

		// Token: 0x04003005 RID: 12293
		private readonly NativeBuffer zUAjwYyBztAZZkoXXqqoxqMuaUUp;

		// Token: 0x04003006 RID: 12294
		private readonly NativeBuffer eZzbmajcLAtAnwXkPOduLbglPAHFb;

		// Token: 0x04003007 RID: 12295
		private readonly NativeBuffer ZlAzuLUWiYhfDthAYhqpKTkuHcJDA;

		// Token: 0x04003008 RID: 12296
		private readonly byte[] WqpDlsxCvZtriRhmnXEBKvJsBqGv;

		// Token: 0x04003009 RID: 12297
		private readonly NativeBuffer PzQyKHWVvGKctSSrCbGthPqZDLtA;

		// Token: 0x0400300A RID: 12298
		private readonly NativeBuffer TRiaDRfFfjQnvolmqecrOEnulnFsA;

		// Token: 0x0400300B RID: 12299
		private YiAVkYfVaWwdVWmgPHVsvhMHnzrB nyanlHpXCMYyVICbSYEGOwBJyjOA;

		// Token: 0x0400300C RID: 12300
		private double JTadImjAfIMSeXxNUbcACYfdkVFvB;

		// Token: 0x0400300D RID: 12301
		private byte CZsGwUtHYdbunGsjtSgFAjDAKpQxA;

		// Token: 0x0400300E RID: 12302
		private double zhGcDmrpIsMeaYieXAOnDcjiUmBv;

		// Token: 0x0400300F RID: 12303
		private bool IAZvudsHaiwANurLntZLyMppCVhC;

		// Token: 0x04003010 RID: 12304
		private bool EuXbrMpTNnExlhLQxfnJEBdGeKvnc;

		// Token: 0x04003011 RID: 12305
		private NintendoSwitchGamepadDriver.CGwCJbLwmKkaBHZUuqnKTXlAeDeV[] uwMLtQgyPDjLCetOtMCrpewDVxhM;

		// Token: 0x04003012 RID: 12306
		private NintendoSwitchGamepadDriver.zKScHNxgdcKUoqnJAsReHQTvKRuF[] AHDYgbOpTDUvMmNaZVlwCgHeaont;

		// Token: 0x04003013 RID: 12307
		private static readonly byte[] FSZwslQCmuuYRsiyOMgXdBRDJsZp = new byte[] { 0, 1, 64, 64, 0, 1, 64, 64 };

		// Token: 0x020002CE RID: 718
		protected enum gtbwdcPsjRwxxJLTqcoyOiDhrnRX
		{
			// Token: 0x04003015 RID: 12309
			ProController,
			// Token: 0x04003016 RID: 12310
			JoyConLeft,
			// Token: 0x04003017 RID: 12311
			JoyConRight
		}

		// Token: 0x020002CF RID: 719
		protected class CGwCJbLwmKkaBHZUuqnKTXlAeDeV
		{
			// Token: 0x17000368 RID: 872
			// (get) Token: 0x0600154F RID: 5455 RVA: 0x0000DA71 File Offset: 0x0000BC71
			public NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm KbYdIAImdrNaZpgFRqVVjYbiibTn
			{
				get
				{
					return this.lzqgSQytldLTLaIAgGywHWrwGKUi;
				}
			}

			// Token: 0x06001550 RID: 5456 RVA: 0x0000DA79 File Offset: 0x0000BC79
			public CGwCJbLwmKkaBHZUuqnKTXlAeDeV(OnisXuOTGALBUYOBwJPGlZiUYLki A_1)
			{
				this.oJUdjURUwidCNemOBnGplmwCaLqwA = A_1;
				this.TwWNlkfsBCbIPENOkwUuUfiAogeL();
			}

			// Token: 0x06001551 RID: 5457 RVA: 0x0003E848 File Offset: 0x0003CA48
			public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(float A_1, float A_2, float A_3, float A_4, float A_5)
			{
				if (A_5 < 0f)
				{
					A_5 = 0f;
				}
				this.RFntuojinlFlPThwtKAJmdYboarK = A_5;
				this.lzqgSQytldLTLaIAgGywHWrwGKUi.uxhFPNDgXqSkDdIkinAqsCxygnHe = MathTools.Clamp01(A_1);
				this.lzqgSQytldLTLaIAgGywHWrwGKUi.ZfQglNFTczoJtzfyDArNuGnscrZI = MathTools.Clamp(A_2, 40.875885f, 626.28613f);
				this.lzqgSQytldLTLaIAgGywHWrwGKUi.PQJVxwgNHcNQdQFvFbhLiKPsfHsf = MathTools.Clamp01(A_3);
				this.lzqgSQytldLTLaIAgGywHWrwGKUi.hxQHJiOeAGCDNHCgcrhUcKEgoGFMA = MathTools.Clamp(A_4, 81.75177f, 1252.5723f);
				this.oJUdjURUwidCNemOBnGplmwCaLqwA.dpDctmUGVNXkFOaLSKQoOHLGroeG = Math.Max(this.lzqgSQytldLTLaIAgGywHWrwGKUi.uxhFPNDgXqSkDdIkinAqsCxygnHe, this.lzqgSQytldLTLaIAgGywHWrwGKUi.PQJVxwgNHcNQdQFvFbhLiKPsfHsf);
			}

			// Token: 0x06001552 RID: 5458 RVA: 0x0003E8EC File Offset: 0x0003CAEC
			public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(double A_1)
			{
				if ((this.lzqgSQytldLTLaIAgGywHWrwGKUi.uxhFPNDgXqSkDdIkinAqsCxygnHe > 0f || this.lzqgSQytldLTLaIAgGywHWrwGKUi.PQJVxwgNHcNQdQFvFbhLiKPsfHsf > 0f) && this.RFntuojinlFlPThwtKAJmdYboarK > 0f && A_1 >= this.uyaBFaCcIBoQTrTbcMdoRFvsTEfH + (double)this.RFntuojinlFlPThwtKAJmdYboarK)
				{
					this.XbZgrinPFLxJpZMzrnmlnzlrmCek();
				}
			}

			// Token: 0x06001553 RID: 5459 RVA: 0x0000DA8E File Offset: 0x0000BC8E
			public void XbZgrinPFLxJpZMzrnmlnzlrmCek()
			{
				this.lzqgSQytldLTLaIAgGywHWrwGKUi.PQJVxwgNHcNQdQFvFbhLiKPsfHsf = 0f;
				this.lzqgSQytldLTLaIAgGywHWrwGKUi.uxhFPNDgXqSkDdIkinAqsCxygnHe = 0f;
				this.oJUdjURUwidCNemOBnGplmwCaLqwA.bixaqUKvUdJEoeZestXAdanMNdddb = 0;
				this.RFntuojinlFlPThwtKAJmdYboarK = 0f;
			}

			// Token: 0x06001554 RID: 5460 RVA: 0x0000DAC7 File Offset: 0x0000BCC7
			public void TwWNlkfsBCbIPENOkwUuUfiAogeL()
			{
				this.lzqgSQytldLTLaIAgGywHWrwGKUi = NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm.VNNcBoKZvmKbehrGpHtUFbetnrNnA();
				this.oJUdjURUwidCNemOBnGplmwCaLqwA.bixaqUKvUdJEoeZestXAdanMNdddb = 0;
				this.RFntuojinlFlPThwtKAJmdYboarK = 0f;
				this.uyaBFaCcIBoQTrTbcMdoRFvsTEfH = 0.0;
			}

			// Token: 0x04003018 RID: 12312
			private OnisXuOTGALBUYOBwJPGlZiUYLki oJUdjURUwidCNemOBnGplmwCaLqwA;

			// Token: 0x04003019 RID: 12313
			private NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm lzqgSQytldLTLaIAgGywHWrwGKUi;

			// Token: 0x0400301A RID: 12314
			private float RFntuojinlFlPThwtKAJmdYboarK;

			// Token: 0x0400301B RID: 12315
			private double uyaBFaCcIBoQTrTbcMdoRFvsTEfH;
		}

		// Token: 0x020002D0 RID: 720
		protected struct OVOIlFAQLWQXuHhFanMvgpwctWQm
		{
			// Token: 0x06001555 RID: 5461 RVA: 0x0003E948 File Offset: 0x0003CB48
			internal OVOIlFAQLWQXuHhFanMvgpwctWQm(float A_1, float A_2, float A_3, float A_4)
			{
				if (A_1 < 0f)
				{
					A_1 = 0f;
				}
				if (A_1 > 1f)
				{
					A_1 = 1f;
				}
				if (A_2 < 0f)
				{
					A_2 = 0f;
				}
				if (A_3 < 0f)
				{
					A_3 = 0f;
				}
				if (A_3 > 1f)
				{
					A_3 = 1f;
				}
				if (A_4 < 0f)
				{
					A_4 = 0f;
				}
				this.uxhFPNDgXqSkDdIkinAqsCxygnHe = A_1;
				this.ZfQglNFTczoJtzfyDArNuGnscrZI = A_2;
				this.PQJVxwgNHcNQdQFvFbhLiKPsfHsf = A_3;
				this.hxQHJiOeAGCDNHCgcrhUcKEgoGFMA = A_4;
			}

			// Token: 0x06001556 RID: 5462 RVA: 0x0000DAFA File Offset: 0x0000BCFA
			public static NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm VNNcBoKZvmKbehrGpHtUFbetnrNnA()
			{
				return new NintendoSwitchGamepadDriver.OVOIlFAQLWQXuHhFanMvgpwctWQm(0f, 160f, 0f, 320f);
			}

			// Token: 0x06001557 RID: 5463 RVA: 0x0003E9D0 File Offset: 0x0003CBD0
			public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
			{
				return string.Concat(new string[]
				{
					"amplitudeLow: ",
					this.uxhFPNDgXqSkDdIkinAqsCxygnHe.ToString(),
					", frequencyLow: ",
					this.ZfQglNFTczoJtzfyDArNuGnscrZI.ToString(),
					", amplitudeHigh: ",
					this.PQJVxwgNHcNQdQFvFbhLiKPsfHsf.ToString(),
					", frequencyHigh: ",
					this.hxQHJiOeAGCDNHCgcrhUcKEgoGFMA.ToString()
				});
			}

			// Token: 0x0400301C RID: 12316
			public const int qsahKHNzdIrXOOuXNCjIasHIgEHy = 160;

			// Token: 0x0400301D RID: 12317
			public const int AhDysPpbhGLNMYvEIvuCPimYONzX = 320;

			// Token: 0x0400301E RID: 12318
			public float uxhFPNDgXqSkDdIkinAqsCxygnHe;

			// Token: 0x0400301F RID: 12319
			public float ZfQglNFTczoJtzfyDArNuGnscrZI;

			// Token: 0x04003020 RID: 12320
			public float PQJVxwgNHcNQdQFvFbhLiKPsfHsf;

			// Token: 0x04003021 RID: 12321
			public float hxQHJiOeAGCDNHCgcrhUcKEgoGFMA;
		}

		// Token: 0x020002D1 RID: 721
		private struct hyRcnNszCILGiyTTOrENaBNxzRpM
		{
			// Token: 0x06001558 RID: 5464 RVA: 0x0000DB15 File Offset: 0x0000BD15
			public hyRcnNszCILGiyTTOrENaBNxzRpM(byte A_1, byte[] A_2, int A_3)
			{
				this.OVIcDFIXGIDsXCozjyEvsXCGSVKCB = A_1;
				this.rHSroKgZXYclWmVyRsRFKeNwCapH = A_2;
				this.mRrqsmeXZinsMXiLsgQQtbhoIDYIA = A_3;
			}

			// Token: 0x04003022 RID: 12322
			public byte OVIcDFIXGIDsXCozjyEvsXCGSVKCB;

			// Token: 0x04003023 RID: 12323
			public byte[] rHSroKgZXYclWmVyRsRFKeNwCapH;

			// Token: 0x04003024 RID: 12324
			public int mRrqsmeXZinsMXiLsgQQtbhoIDYIA;
		}

		// Token: 0x020002D2 RID: 722
		protected class zKScHNxgdcKUoqnJAsReHQTvKRuF
		{
			// Token: 0x06001559 RID: 5465 RVA: 0x0003EA40 File Offset: 0x0003CC40
			public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
			{
				return string.Concat(new string[]
				{
					"min: ",
					this.VgvltHZULlHIVPuxarAHrlOYRiQw.ToString(),
					", max: ",
					this.opAUTOcIKqHxOKRmUyPMWBdIzFXB.ToString(),
					", zero: ",
					this.zXbQWMAtgsphPozGqSAGlPtYGovY.ToString(),
					", deadzone: ",
					this.SPRjNerUEwvsZckkYFtehNqYuGic.ToString()
				});
			}

			// Token: 0x04003025 RID: 12325
			public ushort VgvltHZULlHIVPuxarAHrlOYRiQw;

			// Token: 0x04003026 RID: 12326
			public ushort opAUTOcIKqHxOKRmUyPMWBdIzFXB;

			// Token: 0x04003027 RID: 12327
			public ushort zXbQWMAtgsphPozGqSAGlPtYGovY;

			// Token: 0x04003028 RID: 12328
			public ushort SPRjNerUEwvsZckkYFtehNqYuGic;
		}
	}
}
