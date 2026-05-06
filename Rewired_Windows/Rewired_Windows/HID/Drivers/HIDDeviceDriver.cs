using System;
using Rewired.Config;
using Rewired.Platforms;
using Rewired.Utils;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002C8 RID: 712
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal abstract class HIDDeviceDriver : IDisposable, IControllerDriver
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x0000D704 File Offset: 0x0000B904
		public int AxisCount
		{
			get
			{
				if (this.axes == null)
				{
					return 0;
				}
				return this.axes.Length;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0000D718 File Offset: 0x0000B918
		public int ButtonCount
		{
			get
			{
				if (this.buttons == null)
				{
					return 0;
				}
				return this.buttons.Length;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0000D72C File Offset: 0x0000B92C
		public int HatCount
		{
			get
			{
				if (this.hats == null)
				{
					return 0;
				}
				return this.hats.Length;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0000D740 File Offset: 0x0000B940
		public int AccelerometerCount
		{
			get
			{
				if (this.accelerometers == null)
				{
					return 0;
				}
				return this.accelerometers.Length;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x0000D754 File Offset: 0x0000B954
		public int GyroscopeCount
		{
			get
			{
				if (this.gyroscopes == null)
				{
					return 0;
				}
				return this.gyroscopes.Length;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x0000D768 File Offset: 0x0000B968
		public int TouchpadCount
		{
			get
			{
				if (this.touchpads == null)
				{
					return 0;
				}
				return this.touchpads.Length;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0000D77C File Offset: 0x0000B97C
		public int LightCount
		{
			get
			{
				if (this.lights == null)
				{
					return 0;
				}
				return this.lights.Length;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x0000D790 File Offset: 0x0000B990
		public int VibrationMotorCount
		{
			get
			{
				if (this.vibrationMotors == null)
				{
					return 0;
				}
				return this.vibrationMotors.Length;
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x00002746 File Offset: 0x00000946
		public HIDDeviceDriver()
		{
		}

		// Token: 0x06001510 RID: 5392
		public abstract void Update(UpdateLoopType updateLoop);

		// Token: 0x06001511 RID: 5393
		public abstract bool ParseInputReport(IntPtr inputReportPtr, int inputReportLength, double timestamp);

		// Token: 0x06001512 RID: 5394
		public abstract Controller.Extension CreateControllerExtension();

		// Token: 0x06001513 RID: 5395 RVA: 0x0003D664 File Offset: 0x0003B864
		public static HIDDeviceDriver GetDriver(HIDDeviceDriver.DriverType driverId, HIDDeviceDriver.InitArgs hidDriverInitArgs)
		{
			if (hidDriverInitArgs == null)
			{
				return null;
			}
			switch (driverId)
			{
			case HIDDeviceDriver.DriverType.DualShock4:
				if (UnityTools.effectivePlatform == Platform.Linux)
				{
					return null;
				}
				return new DualShock4Driver(hidDriverInitArgs);
			case HIDDeviceDriver.DriverType.DualSense:
				return new DualSenseDriver(hidDriverInitArgs);
			case HIDDeviceDriver.DriverType.RailDriver:
				return new RailDriverDriver(hidDriverInitArgs);
			case HIDDeviceDriver.DriverType.SwitchJoyConLeft:
				return new NintendoSwitchJoyConLeftDriver(hidDriverInitArgs);
			case HIDDeviceDriver.DriverType.SwitchJoyConRight:
				return new SwitchJoyConRightDriver(hidDriverInitArgs);
			case HIDDeviceDriver.DriverType.SwitchProController:
				if (hidDriverInitArgs.connectionType != iregGygLtpZBitDqAAhPTKPmXKsu.Bluetooth)
				{
					return null;
				}
				return new NintendoSwitchProControllerDriver(hidDriverInitArgs);
			default:
				return null;
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0003D6D8 File Offset: 0x0003B8D8
		public static HIDDeviceDriver.DriverType FindDriverId(int vendorId, int productId)
		{
			if (DualShock4Driver.Matches(vendorId, productId))
			{
				return HIDDeviceDriver.DriverType.DualShock4;
			}
			if (DualSenseDriver.Matches(vendorId, productId))
			{
				return HIDDeviceDriver.DriverType.DualSense;
			}
			if (RailDriverDriver.Matches(vendorId, productId))
			{
				return HIDDeviceDriver.DriverType.RailDriver;
			}
			if (NintendoSwitchJoyConLeftDriver.Matches(vendorId, productId))
			{
				return HIDDeviceDriver.DriverType.SwitchJoyConLeft;
			}
			if (SwitchJoyConRightDriver.Matches(vendorId, productId))
			{
				return HIDDeviceDriver.DriverType.SwitchJoyConRight;
			}
			if (NintendoSwitchProControllerDriver.Matches(vendorId, productId))
			{
				return HIDDeviceDriver.DriverType.SwitchProController;
			}
			return HIDDeviceDriver.DriverType.None;
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x0000D7A4 File Offset: 0x0000B9A4
		protected bool disposed
		{
			get
			{
				return this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
			}
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x0000D7AC File Offset: 0x0000B9AC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0003D728 File Offset: 0x0003B928
		~HIDDeviceDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0000D7BB File Offset: 0x0000B9BB
		protected virtual void Dispose(bool disposing)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x04002F9B RID: 12187
		public GSGocHntCvWIJrRQErqtaZTnJWMU[] axes;

		// Token: 0x04002F9C RID: 12188
		public nLOPZBhaSIJrpeFrhJLpgMohlJfT[] buttons;

		// Token: 0x04002F9D RID: 12189
		public uYXDnmNSNLBSiGNDzXYWOdrfiRUlA[] hats;

		// Token: 0x04002F9E RID: 12190
		public XcjBQwIlyPTuQIOPZtvlAYXewrobA[] accelerometers;

		// Token: 0x04002F9F RID: 12191
		public PrqLKSduhKYilvtruHzpeKfPsVCE[] gyroscopes;

		// Token: 0x04002FA0 RID: 12192
		public liTsYutoFOvrpNKmHVndAdhSDnQZ[] touchpads;

		// Token: 0x04002FA1 RID: 12193
		public OnisXuOTGALBUYOBwJPGlZiUYLki[] vibrationMotors;

		// Token: 0x04002FA2 RID: 12194
		public JQchiSsEhdSQoTlTTOdbSMSObyhL[] lights;

		// Token: 0x04002FA3 RID: 12195
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

		// Token: 0x020002C9 RID: 713
		[CustomObfuscation(rename = false)]
		public enum DriverType
		{
			// Token: 0x04002FA5 RID: 12197
			None,
			// Token: 0x04002FA6 RID: 12198
			DualShock4,
			// Token: 0x04002FA7 RID: 12199
			DualSense,
			// Token: 0x04002FA8 RID: 12200
			RailDriver,
			// Token: 0x04002FA9 RID: 12201
			SwitchJoyConLeft,
			// Token: 0x04002FAA RID: 12202
			SwitchJoyConRight,
			// Token: 0x04002FAB RID: 12203
			SwitchProController
		}

		// Token: 0x020002CA RID: 714
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		internal struct HIDProperties
		{
			// Token: 0x06001519 RID: 5401 RVA: 0x0003D758 File Offset: 0x0003B958
			public HIDProperties(ushort A_1, ushort A_2, string A_3, string A_4, ushort A_5, ushort A_6, int A_7, int A_8, int A_9)
			{
				this.vendorId = A_1;
				this.productId = A_2;
				this.productName = A_3;
				this.manufacturer = A_4;
				this.usagePage = A_5;
				this.usage = A_6;
				this.maxInputReportLength = A_7;
				this.maxOutputReportLength = A_8;
				this.maxFeatureReportLength = A_9;
			}

			// Token: 0x04002FAC RID: 12204
			public ushort vendorId;

			// Token: 0x04002FAD RID: 12205
			public ushort productId;

			// Token: 0x04002FAE RID: 12206
			public string productName;

			// Token: 0x04002FAF RID: 12207
			public string manufacturer;

			// Token: 0x04002FB0 RID: 12208
			public ushort usagePage;

			// Token: 0x04002FB1 RID: 12209
			public ushort usage;

			// Token: 0x04002FB2 RID: 12210
			public int maxInputReportLength;

			// Token: 0x04002FB3 RID: 12211
			public int maxOutputReportLength;

			// Token: 0x04002FB4 RID: 12212
			public int maxFeatureReportLength;
		}

		// Token: 0x020002CB RID: 715
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		internal interface IHIDDevice
		{
			// Token: 0x17000360 RID: 864
			// (get) Token: 0x0600151A RID: 5402
			HIDDeviceDriver.HIDProperties properties { get; }

			// Token: 0x0600151B RID: 5403
			bool WriteSync(YiAVkYfVaWwdVWmgPHVsvhMHnzrB outputReport, int timeoutMs);

			// Token: 0x0600151C RID: 5404
			void WriteAsync(YiAVkYfVaWwdVWmgPHVsvhMHnzrB outputReport, int timeoutMs);

			// Token: 0x0600151D RID: 5405
			bool ReadSync(IntPtr buffer, int bytesToRead, int timeoutMs);

			// Token: 0x0600151E RID: 5406
			byte[] GetHidFeatureData(byte reportId, int reportLength, int timeoutMs, int retryCount);
		}

		// Token: 0x020002CC RID: 716
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		internal class InitArgs
		{
			// Token: 0x0600151F RID: 5407 RVA: 0x0000D7CF File Offset: 0x0000B9CF
			public InitArgs(UpdateLoopSetting A_1, iregGygLtpZBitDqAAhPTKPmXKsu A_2, int A_3, int A_4, int A_5, int A_6, HIDDeviceDriver.IHIDDevice A_7)
			{
				this.updateLoopSetting = A_1;
				this.connectionType = A_2;
				this.minAxisValue = A_3;
				this.maxAxisValue = A_4;
				this.hatZeroValue = A_5;
				this.hatSpan = A_6;
				this.hidDevice = A_7;
			}

			// Token: 0x04002FB5 RID: 12213
			public readonly UpdateLoopSetting updateLoopSetting;

			// Token: 0x04002FB6 RID: 12214
			public readonly iregGygLtpZBitDqAAhPTKPmXKsu connectionType;

			// Token: 0x04002FB7 RID: 12215
			public readonly int minAxisValue;

			// Token: 0x04002FB8 RID: 12216
			public readonly int maxAxisValue;

			// Token: 0x04002FB9 RID: 12217
			public readonly int hatZeroValue;

			// Token: 0x04002FBA RID: 12218
			public readonly int hatSpan;

			// Token: 0x04002FBB RID: 12219
			public readonly HIDDeviceDriver.IHIDDevice hidDevice;
		}
	}
}
