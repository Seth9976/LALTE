using System;

namespace Rewired
{
	// Token: 0x020000CF RID: 207
	[CustomObfuscation(rename = false)]
	internal enum InputSource
	{
		// Token: 0x04000544 RID: 1348
		None,
		// Token: 0x04000545 RID: 1349
		DirectInput,
		// Token: 0x04000546 RID: 1350
		XInput,
		// Token: 0x04000547 RID: 1351
		OSX,
		// Token: 0x04000548 RID: 1352
		Fallback,
		// Token: 0x04000549 RID: 1353
		RawInput,
		// Token: 0x0400054A RID: 1354
		Fallback_PreConfigured,
		// Token: 0x0400054B RID: 1355
		Linux,
		// Token: 0x0400054C RID: 1356
		WindowsUWP,
		// Token: 0x0400054D RID: 1357
		WebGL,
		// Token: 0x0400054E RID: 1358
		Steam = 18,
		// Token: 0x0400054F RID: 1359
		SDL2,
		// Token: 0x04000550 RID: 1360
		Ouya,
		// Token: 0x04000551 RID: 1361
		XboxOne,
		// Token: 0x04000552 RID: 1362
		PS4,
		// Token: 0x04000553 RID: 1363
		NintendoSwitch = 24,
		// Token: 0x04000554 RID: 1364
		Stadia,
		// Token: 0x04000555 RID: 1365
		GameCoreXboxOne,
		// Token: 0x04000556 RID: 1366
		GameCoreScarlett,
		// Token: 0x04000557 RID: 1367
		PS5,
		// Token: 0x04000558 RID: 1368
		AppleGameController,
		// Token: 0x04000559 RID: 1369
		WindowsGamingInput,
		// Token: 0x0400055A RID: 1370
		InternalDriver = 49,
		// Token: 0x0400055B RID: 1371
		UnityKeyboardAndMouse,
		// Token: 0x0400055C RID: 1372
		Custom = 100
	}
}
