using System;
using Rewired.ControllerExtensions;
using UnityEngine;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000202 RID: 514
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IDriver_DualShock4 : IControllerDriver, IHIDControllerExtension
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060018A4 RID: 6308
		float BatteryLevel { get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060018A5 RID: 6309
		// (set) Token: 0x060018A6 RID: 6310
		float LeftMotor { get; set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060018A7 RID: 6311
		// (set) Token: 0x060018A8 RID: 6312
		float RightMotor { get; set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060018A9 RID: 6313
		// (set) Token: 0x060018AA RID: 6314
		float LightColorR { get; set; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060018AB RID: 6315
		// (set) Token: 0x060018AC RID: 6316
		float LightColorG { get; set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060018AD RID: 6317
		// (set) Token: 0x060018AE RID: 6318
		float LightColorB { get; set; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060018AF RID: 6319
		// (set) Token: 0x060018B0 RID: 6320
		float LightFlashOnDuration { get; set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060018B1 RID: 6321
		// (set) Token: 0x060018B2 RID: 6322
		float LightFlashOffDuration { get; set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060018B3 RID: 6323
		Vector3 AccelerometerValue { get; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060018B4 RID: 6324
		Vector3 AccelerometerValueRaw { get; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060018B5 RID: 6325
		Vector3 GyroscopeValue { get; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060018B6 RID: 6326
		Vector3 GyroscopeValueRaw { get; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060018B7 RID: 6327
		Vector3 LastGyroscopeValue { get; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060018B8 RID: 6328
		Vector3 LastGyroscopeValueRaw { get; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060018B9 RID: 6329
		Quaternion Orientation { get; }

		// Token: 0x060018BA RID: 6330
		void ResetOrientation();

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060018BB RID: 6331
		int MaxTouches { get; }

		// Token: 0x060018BC RID: 6332
		int GetTouchCount();

		// Token: 0x060018BD RID: 6333
		bool IsTouchingAtTouchId(int touchId);

		// Token: 0x060018BE RID: 6334
		bool IsTouchingAtIndex(int index);

		// Token: 0x060018BF RID: 6335
		int GetTouchIdAtIndex(int index);

		// Token: 0x060018C0 RID: 6336
		bool GetTouchPositionByIndex(int index, out Vector2 position);

		// Token: 0x060018C1 RID: 6337
		bool GetTouchPositionByTouchId(int touchId, out Vector2 position);

		// Token: 0x060018C2 RID: 6338
		bool GetTouchPositionAbsoluteByIndex(int index, out int positionX, out int positionY);

		// Token: 0x060018C3 RID: 6339
		bool GetTouchPositionAbsoluteByTouchId(int touchId, out int positionX, out int positionY);

		// Token: 0x060018C4 RID: 6340
		void StopLightFlash();

		// Token: 0x060018C5 RID: 6341
		void StopVibration();
	}
}
