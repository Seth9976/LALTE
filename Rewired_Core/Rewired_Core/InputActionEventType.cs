using System;

namespace Rewired
{
	// Token: 0x020000CC RID: 204
	public enum InputActionEventType
	{
		// Token: 0x040004EE RID: 1262
		Update,
		// Token: 0x040004EF RID: 1263
		ButtonPressed,
		// Token: 0x040004F0 RID: 1264
		ButtonUnpressed,
		// Token: 0x040004F1 RID: 1265
		ButtonJustPressed,
		// Token: 0x040004F2 RID: 1266
		ButtonJustReleased,
		// Token: 0x040004F3 RID: 1267
		ButtonDoublePressed,
		// Token: 0x040004F4 RID: 1268
		ButtonJustDoublePressed,
		// Token: 0x040004F5 RID: 1269
		ButtonPressedForTime,
		// Token: 0x040004F6 RID: 1270
		ButtonJustPressedForTime,
		// Token: 0x040004F7 RID: 1271
		ButtonPressedForTimeJustReleased,
		// Token: 0x040004F8 RID: 1272
		ButtonShortPressed,
		// Token: 0x040004F9 RID: 1273
		ButtonJustShortPressed,
		// Token: 0x040004FA RID: 1274
		ButtonShortPressJustReleased,
		// Token: 0x040004FB RID: 1275
		ButtonLongPressed,
		// Token: 0x040004FC RID: 1276
		ButtonJustLongPressed,
		// Token: 0x040004FD RID: 1277
		ButtonLongPressJustReleased,
		// Token: 0x040004FE RID: 1278
		ButtonRepeating,
		// Token: 0x040004FF RID: 1279
		NegativeButtonPressed,
		// Token: 0x04000500 RID: 1280
		NegativeButtonUnpressed,
		// Token: 0x04000501 RID: 1281
		NegativeButtonJustPressed,
		// Token: 0x04000502 RID: 1282
		NegativeButtonJustReleased,
		// Token: 0x04000503 RID: 1283
		NegativeButtonDoublePressed,
		// Token: 0x04000504 RID: 1284
		NegativeButtonJustDoublePressed,
		// Token: 0x04000505 RID: 1285
		NegativeButtonPressedForTime,
		// Token: 0x04000506 RID: 1286
		NegativeButtonJustPressedForTime,
		// Token: 0x04000507 RID: 1287
		NegativeButtonPressedForTimeJustReleased,
		// Token: 0x04000508 RID: 1288
		NegativeButtonShortPressed,
		// Token: 0x04000509 RID: 1289
		NegativeButtonJustShortPressed,
		// Token: 0x0400050A RID: 1290
		NegativeButtonShortPressJustReleased,
		// Token: 0x0400050B RID: 1291
		NegativeButtonLongPressed,
		// Token: 0x0400050C RID: 1292
		NegativeButtonJustLongPressed,
		// Token: 0x0400050D RID: 1293
		NegativeButtonLongPressJustReleased,
		// Token: 0x0400050E RID: 1294
		NegativeButtonRepeating,
		// Token: 0x0400050F RID: 1295
		AxisActive,
		// Token: 0x04000510 RID: 1296
		AxisInactive,
		// Token: 0x04000511 RID: 1297
		AxisRawActive,
		// Token: 0x04000512 RID: 1298
		AxisRawInactive,
		// Token: 0x04000513 RID: 1299
		AxisActiveOrJustInactive,
		// Token: 0x04000514 RID: 1300
		AxisRawActiveOrJustInactive,
		// Token: 0x04000515 RID: 1301
		ButtonDoublePressJustReleased = 100,
		// Token: 0x04000516 RID: 1302
		ButtonSinglePressed,
		// Token: 0x04000517 RID: 1303
		ButtonJustSinglePressed,
		// Token: 0x04000518 RID: 1304
		ButtonSinglePressJustReleased,
		// Token: 0x04000519 RID: 1305
		NegativeButtonDoublePressJustReleased = 150,
		// Token: 0x0400051A RID: 1306
		NegativeButtonSinglePressed,
		// Token: 0x0400051B RID: 1307
		NegativeButtonJustSinglePressed,
		// Token: 0x0400051C RID: 1308
		NegativeButtonSinglePressJustReleased
	}
}
