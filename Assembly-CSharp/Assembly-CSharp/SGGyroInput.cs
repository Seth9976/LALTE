using System;
using System.Collections.Generic;
using Rewired;
using Rewired.ControllerExtensions;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class SGGyroInput
{
	// Token: 0x06000252 RID: 594 RVA: 0x00012F53 File Offset: 0x00011153
	public bool HasDualSensorSupport()
	{
		return this.m_bHasDualSensorSupport;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00012F5B File Offset: 0x0001115B
	public bool SetInvertX(bool bValue)
	{
		if (this.m_bInvertX != bValue)
		{
			this.m_bInvertX = bValue;
			return true;
		}
		return false;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00012F70 File Offset: 0x00011170
	public bool SetInvertY(bool bValue)
	{
		if (this.m_bInvertY != bValue)
		{
			this.m_bInvertY = bValue;
			return true;
		}
		return false;
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00012F88 File Offset: 0x00011188
	public SGGyroInput.GyroInputHandle GetGyroInputHandle(SGGyroInput.GyroSensor nGyroSensor)
	{
		SGGyroInput.GyroInputHandle gyroInputHandle = new SGGyroInput.GyroInputHandle(nGyroSensor, this);
		this.m_hInputHandles.Add(gyroInputHandle);
		return gyroInputHandle;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00012FAA File Offset: 0x000111AA
	public void ReleaseGyroHandle(SGGyroInput.GyroInputHandle hInputHandle)
	{
		this.m_hInputHandles.Remove(hInputHandle);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00012FBC File Offset: 0x000111BC
	public void SetJoystick(Joystick hJoyStick)
	{
		this.m_hJoystickInst = hJoyStick;
		this.m_nCurrentExtension = SGGyroInput.JoystickExtension.Invalid;
		if (this.m_hJoystickInst != null && SGGameInput.GetControllerExtension<IDualShock4Extension>(this.m_hJoystickInst, out this.m_hDS4Extension))
		{
			this.m_nCurrentExtension = SGGyroInput.JoystickExtension.DS4;
			this.m_bHasDualSensorSupport = false;
		}
		int i = 0;
		int count = this.m_hInputHandles.Count;
		while (i < count)
		{
			this.m_hInputHandles[i].Update(true);
			i++;
		}
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0001302A File Offset: 0x0001122A
	public void ResetOrientation(SGGyroInput.GyroSensor nSensor)
	{
		this.GetOrientation(nSensor, out this.m_qBaseQuaternions[(int)nSensor]);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0001303F File Offset: 0x0001123F
	public void GetOrientationRelative(SGGyroInput.GyroSensor nSensor, out Quaternion qOrientationOut)
	{
		this.GetOrientation(nSensor, out qOrientationOut);
		qOrientationOut = Quaternion.Inverse(this.m_qBaseQuaternions[(int)nSensor]) * qOrientationOut;
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0001306C File Offset: 0x0001126C
	public void GetOrientationRelativeEuler(SGGyroInput.GyroSensor nSensor, out Vector3 vEulerGyro)
	{
		Quaternion quaternion;
		this.GetOrientationRelative(nSensor, out quaternion);
		vEulerGyro = quaternion.eulerAngles;
		SGAngleHelpers.CleanupRelativeEulerAngle(ref vEulerGyro);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00013098 File Offset: 0x00011298
	public void GetOrientation(SGGyroInput.GyroSensor nSensor, out Quaternion qOrientationOut)
	{
		qOrientationOut = Quaternion.identity;
		if (this.m_nCurrentExtension == SGGyroInput.JoystickExtension.DS4)
		{
			qOrientationOut = this.m_hDS4Extension.GetOrientation();
		}
		if (qOrientationOut.x == 0f && qOrientationOut.y == 0f && qOrientationOut.z == 0f && qOrientationOut.w == 0f)
		{
			qOrientationOut = Quaternion.identity;
		}
		if (this.m_bInvertX)
		{
			qOrientationOut.y *= -1f;
			qOrientationOut.z *= -1f;
			qOrientationOut.w *= -1f;
		}
		if (this.m_bInvertY)
		{
			qOrientationOut.x *= -1f;
			qOrientationOut.z *= -1f;
			qOrientationOut.w *= -1f;
		}
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00013174 File Offset: 0x00011374
	public void Update()
	{
		int i = 0;
		int count = this.m_hInputHandles.Count;
		while (i < count)
		{
			this.m_hInputHandles[i].Update(false);
			i++;
		}
	}

	// Token: 0x040004D2 RID: 1234
	private List<SGGyroInput.GyroInputHandle> m_hInputHandles = new List<SGGyroInput.GyroInputHandle>(4);

	// Token: 0x040004D3 RID: 1235
	private Joystick m_hJoystickInst;

	// Token: 0x040004D4 RID: 1236
	private IDualShock4Extension m_hDS4Extension;

	// Token: 0x040004D5 RID: 1237
	private SGGyroInput.JoystickExtension m_nCurrentExtension;

	// Token: 0x040004D6 RID: 1238
	private bool m_bHasDualSensorSupport;

	// Token: 0x040004D7 RID: 1239
	private bool m_bInvertX;

	// Token: 0x040004D8 RID: 1240
	private bool m_bInvertY;

	// Token: 0x040004D9 RID: 1241
	private Quaternion[] m_qBaseQuaternions = new Quaternion[]
	{
		Quaternion.identity,
		Quaternion.identity
	};

	// Token: 0x02000217 RID: 535
	public class GyroInputHandle
	{
		// Token: 0x06001A9F RID: 6815 RVA: 0x000DF8B1 File Offset: 0x000DDAB1
		public GyroInputHandle(SGGyroInput.GyroSensor nGyroSensor, SGGyroInput hGyroInput)
		{
			this.m_hGyroInput = hGyroInput;
			this.m_nGyroSensor = nGyroSensor;
			this.Update(true);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x000DF8CE File Offset: 0x000DDACE
		public void Release()
		{
			this.m_hGyroInput.ReleaseGyroHandle(this);
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x000DF8DC File Offset: 0x000DDADC
		public void SetSensor(SGGyroInput.GyroSensor nGyroSensor)
		{
			if (this.m_nGyroSensor != nGyroSensor)
			{
				this.m_nGyroSensor = nGyroSensor;
				this.Update(true);
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000DF8F8 File Offset: 0x000DDAF8
		public void Update(bool bReset)
		{
			this.m_qPreviousOrientation = this.m_qCurrentOrientation;
			Quaternion quaternion;
			this.m_hGyroInput.GetOrientation(this.m_nGyroSensor, out quaternion);
			if (bReset)
			{
				this.m_qPreviousOrientation = (this.m_qCurrentOrientation = quaternion);
				this.ResetRelativeOrientation();
				return;
			}
			this.m_qCurrentOrientation = Quaternion.Slerp(this.m_qCurrentOrientation, quaternion, 0.8f);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000DF955 File Offset: 0x000DDB55
		public void ResetRelativeOrientation()
		{
			this.m_qRelativeOrientationBase = Quaternion.Inverse(this.m_qCurrentOrientation);
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000DF968 File Offset: 0x000DDB68
		public Quaternion GetOrientation()
		{
			return this.m_qCurrentOrientation;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000DF970 File Offset: 0x000DDB70
		public Quaternion GetOrientationDelta()
		{
			return Quaternion.Inverse(this.m_qPreviousOrientation) * this.m_qCurrentOrientation;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000DF988 File Offset: 0x000DDB88
		public Vector3 GetOrientationDeltaEuler()
		{
			Vector3 eulerAngles = this.GetOrientationDelta().eulerAngles;
			SGAngleHelpers.CleanupRelativeEulerAngle(ref eulerAngles);
			return eulerAngles;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000DF9AC File Offset: 0x000DDBAC
		public Quaternion GetOrientationRelative()
		{
			return this.m_qRelativeOrientationBase * this.m_qCurrentOrientation;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x000DF9C0 File Offset: 0x000DDBC0
		public Vector3 GetOrientationRelativeEuler()
		{
			Vector3 eulerAngles = this.GetOrientationRelative().eulerAngles;
			SGAngleHelpers.CleanupRelativeEulerAngle(ref eulerAngles);
			return eulerAngles;
		}

		// Token: 0x04002059 RID: 8281
		private SGGyroInput m_hGyroInput;

		// Token: 0x0400205A RID: 8282
		private SGGyroInput.GyroSensor m_nGyroSensor;

		// Token: 0x0400205B RID: 8283
		private Quaternion m_qCurrentOrientation;

		// Token: 0x0400205C RID: 8284
		private Quaternion m_qPreviousOrientation;

		// Token: 0x0400205D RID: 8285
		private Quaternion m_qRelativeOrientationBase;
	}

	// Token: 0x02000218 RID: 536
	public enum GyroSensor
	{
		// Token: 0x0400205F RID: 8287
		Left,
		// Token: 0x04002060 RID: 8288
		Right
	}

	// Token: 0x02000219 RID: 537
	private enum JoystickExtension
	{
		// Token: 0x04002062 RID: 8290
		Invalid,
		// Token: 0x04002063 RID: 8291
		DS4
	}
}
