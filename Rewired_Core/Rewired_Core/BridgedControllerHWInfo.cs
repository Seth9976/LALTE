using System;
using Rewired.Platforms;

namespace Rewired
{
	// Token: 0x020000D8 RID: 216
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal class BridgedControllerHWInfo
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x0001212C File Offset: 0x0001032C
		public BridgedControllerHWInfo()
		{
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00016EF6 File Offset: 0x000150F6
		public BridgedControllerHWInfo(BridgedControllerHWInfo A_1)
		{
			A_1.HRBflrmCUubHhjlzZqVqAEsvoTOB(this);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00047114 File Offset: 0x00045314
		private void HRBflrmCUubHhjlzZqVqAEsvoTOB(BridgedControllerHWInfo A_1)
		{
			A_1.isMock = this.isMock;
			A_1.inputManagerSource = this.inputManagerSource;
			A_1.inputSource = this.inputSource;
			A_1.deviceType = this.deviceType;
			A_1.hardwareIdentifier = this.hardwareIdentifier;
			A_1.hardwareAxisCount = this.hardwareAxisCount;
			A_1.hardwareButtonCount = this.hardwareButtonCount;
			A_1.hardwareHatCount = this.hardwareHatCount;
			A_1.hw_productName = this.hw_productName;
			A_1.hw_pidVid = this.hw_pidVid;
			A_1.hw_deviceGuid = this.hw_deviceGuid;
			A_1.hw_productId = this.hw_productId;
			A_1.hw_bluetoothDeviceName = this.hw_bluetoothDeviceName;
			A_1.hw_isBluetoothDevice = this.hw_isBluetoothDevice;
			A_1.hw_supportsVoice = this.hw_supportsVoice;
			A_1.hw_supportsVibration = this.hw_supportsVibration;
			A_1.hw_xInputSubType = this.hw_xInputSubType;
			A_1.hw_manufacturer = this.hw_manufacturer;
			A_1.hw_serialNumber = this.hw_serialNumber;
			A_1.hw_vendorId = this.hw_vendorId;
			A_1.hw_version = this.hw_version;
			A_1.hw_isSDL2Gamepad = this.hw_isSDL2Gamepad;
			A_1.webGL_webBrowserType = this.webGL_webBrowserType;
			A_1.webGL_osType = this.webGL_osType;
			A_1.webGL_mappingType = this.webGL_mappingType;
			A_1.hw_localVibrationMotorCount = this.hw_localVibrationMotorCount;
			A_1.definitionMatchTag = this.definitionMatchTag;
		}

		// Token: 0x040005AD RID: 1453
		public bool isMock;

		// Token: 0x040005AE RID: 1454
		public InputSource inputManagerSource;

		// Token: 0x040005AF RID: 1455
		public InputSource inputSource;

		// Token: 0x040005B0 RID: 1456
		public ControlDeviceType deviceType;

		// Token: 0x040005B1 RID: 1457
		public string hardwareIdentifier;

		// Token: 0x040005B2 RID: 1458
		public int hardwareAxisCount;

		// Token: 0x040005B3 RID: 1459
		public int hardwareButtonCount;

		// Token: 0x040005B4 RID: 1460
		public int hardwareHatCount;

		// Token: 0x040005B5 RID: 1461
		public string hw_productName;

		// Token: 0x040005B6 RID: 1462
		public PidVid hw_pidVid;

		// Token: 0x040005B7 RID: 1463
		public Guid hw_deviceGuid;

		// Token: 0x040005B8 RID: 1464
		public int hw_productId;

		// Token: 0x040005B9 RID: 1465
		public string hw_bluetoothDeviceName;

		// Token: 0x040005BA RID: 1466
		public bool hw_isBluetoothDevice;

		// Token: 0x040005BB RID: 1467
		public bool hw_supportsVoice;

		// Token: 0x040005BC RID: 1468
		public bool hw_supportsVibration;

		// Token: 0x040005BD RID: 1469
		public XInputDeviceSubType hw_xInputSubType;

		// Token: 0x040005BE RID: 1470
		public string hw_manufacturer;

		// Token: 0x040005BF RID: 1471
		public string hw_serialNumber;

		// Token: 0x040005C0 RID: 1472
		public int hw_vendorId;

		// Token: 0x040005C1 RID: 1473
		public int hw_version;

		// Token: 0x040005C2 RID: 1474
		public string hw_systemDeviceName;

		// Token: 0x040005C3 RID: 1475
		public bool hw_isSDL2Gamepad;

		// Token: 0x040005C4 RID: 1476
		public WebGLWebBrowserType webGL_webBrowserType;

		// Token: 0x040005C5 RID: 1477
		public WebGLOSType webGL_osType;

		// Token: 0x040005C6 RID: 1478
		public WebGLGamepadMappingType webGL_mappingType;

		// Token: 0x040005C7 RID: 1479
		public string[] webGL_webBrowserVersionSplit;

		// Token: 0x040005C8 RID: 1480
		public string[] webGL_osVersionSplit;

		// Token: 0x040005C9 RID: 1481
		public int hw_localVibrationMotorCount;

		// Token: 0x040005CA RID: 1482
		public string definitionMatchTag;
	}
}
