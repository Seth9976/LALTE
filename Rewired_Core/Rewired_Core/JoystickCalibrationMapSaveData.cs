using System;

namespace Rewired
{
	// Token: 0x02000107 RID: 263
	public sealed class JoystickCalibrationMapSaveData : CalibrationMapSaveData
	{
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00018CC8 File Offset: 0x00016EC8
		public Guid joystickHardwareTypeGuid
		{
			get
			{
				return this.YeNlQnHADALpzrjsHmIdrjspsXZj;
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00018CD0 File Offset: 0x00016ED0
		public JoystickCalibrationMapSaveData(CalibrationMap A_1, ControllerType A_2, string A_3, Guid A_4)
			: base(A_1, A_2, A_3)
		{
			this.YeNlQnHADALpzrjsHmIdrjspsXZj = A_4;
		}

		// Token: 0x04000716 RID: 1814
		private Guid YeNlQnHADALpzrjsHmIdrjspsXZj;
	}
}
