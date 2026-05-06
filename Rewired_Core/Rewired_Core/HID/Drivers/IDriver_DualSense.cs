using System;
using Rewired.ControllerExtensions;
using UnityEngine;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000203 RID: 515
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal interface IDriver_DualSense : IControllerDriver, IHIDControllerExtension
	{
		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060018C6 RID: 6342
		float BatteryLevel { get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060018C7 RID: 6343
		bool BatteryCharging { get; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060018C8 RID: 6344
		// (set) Token: 0x060018C9 RID: 6345
		float LeftMotor { get; set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060018CA RID: 6346
		// (set) Token: 0x060018CB RID: 6347
		float RightMotor { get; set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060018CC RID: 6348
		// (set) Token: 0x060018CD RID: 6349
		float LightColorR { get; set; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060018CE RID: 6350
		// (set) Token: 0x060018CF RID: 6351
		float LightColorG { get; set; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060018D0 RID: 6352
		// (set) Token: 0x060018D1 RID: 6353
		float LightColorB { get; set; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060018D2 RID: 6354
		// (set) Token: 0x060018D3 RID: 6355
		float LightFlashOnDuration { get; set; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060018D4 RID: 6356
		// (set) Token: 0x060018D5 RID: 6357
		float LightFlashOffDuration { get; set; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060018D6 RID: 6358
		// (set) Token: 0x060018D7 RID: 6359
		DualSenseMicrophoneLightMode microphoneLightMode { get; set; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060018D8 RID: 6360
		// (set) Token: 0x060018D9 RID: 6361
		DualSenseOtherLightBrightness otherLightBrightness { get; set; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060018DA RID: 6362
		// (set) Token: 0x060018DB RID: 6363
		DualSensePlayerLightFlags playerLights { get; set; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060018DC RID: 6364
		Vector3 AccelerometerValue { get; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060018DD RID: 6365
		Vector3 AccelerometerValueRaw { get; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060018DE RID: 6366
		Vector3 GyroscopeValue { get; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060018DF RID: 6367
		Vector3 GyroscopeValueRaw { get; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060018E0 RID: 6368
		Vector3 LastGyroscopeValue { get; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060018E1 RID: 6369
		Vector3 LastGyroscopeValueRaw { get; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060018E2 RID: 6370
		Quaternion Orientation { get; }

		// Token: 0x060018E3 RID: 6371
		void ResetOrientation();

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060018E4 RID: 6372
		int MaxTouches { get; }

		// Token: 0x060018E5 RID: 6373
		int GetTouchCount();

		// Token: 0x060018E6 RID: 6374
		bool IsTouchingAtTouchId(int touchId);

		// Token: 0x060018E7 RID: 6375
		bool IsTouchingAtIndex(int index);

		// Token: 0x060018E8 RID: 6376
		int GetTouchIdAtIndex(int index);

		// Token: 0x060018E9 RID: 6377
		bool GetTouchPositionByIndex(int index, out Vector2 position);

		// Token: 0x060018EA RID: 6378
		bool GetTouchPositionByTouchId(int touchId, out Vector2 position);

		// Token: 0x060018EB RID: 6379
		bool GetTouchPositionAbsoluteByIndex(int index, out int positionX, out int positionY);

		// Token: 0x060018EC RID: 6380
		bool GetTouchPositionAbsoluteByTouchId(int touchId, out int positionX, out int positionY);

		// Token: 0x060018ED RID: 6381
		void StopLightFlash();

		// Token: 0x060018EE RID: 6382
		void StopVibration();

		// Token: 0x060018EF RID: 6383
		bool SetTriggerEffect(DualSenseTriggerType trigger, IDualSenseTriggerEffect effect);

		// Token: 0x060018F0 RID: 6384
		DualSenseTriggerEffectStates GetTriggerEffectStates();
	}
}
