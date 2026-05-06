using System;

namespace Rewired.Platforms.Windows.WindowsGamingInput
{
	// Token: 0x0200007F RID: 127
	[Flags]
	internal enum GamepadButtons : uint
	{
		// Token: 0x04000559 RID: 1369
		None = 0U,
		// Token: 0x0400055A RID: 1370
		Menu = 1U,
		// Token: 0x0400055B RID: 1371
		View = 2U,
		// Token: 0x0400055C RID: 1372
		A = 4U,
		// Token: 0x0400055D RID: 1373
		B = 8U,
		// Token: 0x0400055E RID: 1374
		X = 16U,
		// Token: 0x0400055F RID: 1375
		Y = 32U,
		// Token: 0x04000560 RID: 1376
		DPadUp = 64U,
		// Token: 0x04000561 RID: 1377
		DPadDown = 128U,
		// Token: 0x04000562 RID: 1378
		DPadLeft = 256U,
		// Token: 0x04000563 RID: 1379
		DPadRight = 512U,
		// Token: 0x04000564 RID: 1380
		LeftShoulder = 1024U,
		// Token: 0x04000565 RID: 1381
		RightShoulder = 2048U,
		// Token: 0x04000566 RID: 1382
		LeftThumbstick = 4096U,
		// Token: 0x04000567 RID: 1383
		RightThumbstick = 8192U
	}
}
