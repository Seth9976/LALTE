using System;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000201 RID: 513
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IControllerDriver
	{
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600189C RID: 6300
		int AxisCount { get; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600189D RID: 6301
		int ButtonCount { get; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x0600189E RID: 6302
		int HatCount { get; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x0600189F RID: 6303
		int AccelerometerCount { get; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060018A0 RID: 6304
		int GyroscopeCount { get; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060018A1 RID: 6305
		int TouchpadCount { get; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060018A2 RID: 6306
		int LightCount { get; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060018A3 RID: 6307
		int VibrationMotorCount { get; }
	}
}
