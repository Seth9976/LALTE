using System;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003C1 RID: 961
	public interface IDualShock4Extension : IControllerVibrator
	{
		// Token: 0x060025BB RID: 9659
		Vector3 GetAccelerometerValue();

		// Token: 0x060025BC RID: 9660
		Vector3 GetAccelerometerValueRaw();

		// Token: 0x060025BD RID: 9661
		Vector3 GetGyroscopeValueRaw();

		// Token: 0x060025BE RID: 9662
		Vector3 GetGyroscopeValue();

		// Token: 0x060025BF RID: 9663
		Quaternion GetOrientation();

		// Token: 0x060025C0 RID: 9664
		void ResetOrientation();

		// Token: 0x060025C1 RID: 9665
		void SetLightColor(Color color);

		// Token: 0x060025C2 RID: 9666
		void SetLightColor(float red, float green, float blue);

		// Token: 0x060025C3 RID: 9667
		void SetLightColor(float red, float green, float blue, float intensity);

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x060025C4 RID: 9668
		int maxTouches { get; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060025C5 RID: 9669
		int touchCount { get; }

		// Token: 0x060025C6 RID: 9670
		int GetTouchId(int index);

		// Token: 0x060025C7 RID: 9671
		bool GetTouchPosition(int index, out Vector2 position);

		// Token: 0x060025C8 RID: 9672
		bool GetTouchPositionByTouchId(int touchId, out Vector2 position);

		// Token: 0x060025C9 RID: 9673
		bool IsTouching(int index);

		// Token: 0x060025CA RID: 9674
		bool IsTouchingByTouchId(int touchId);

		// Token: 0x060025CB RID: 9675
		void SetVibration(float leftMotorLevel, float rightMotorLevel);

		// Token: 0x060025CC RID: 9676
		void SetVibration(float leftMotorLevel, float rightMotorLevel, float leftMotorDuration, float rightMotorDuration);
	}
}
